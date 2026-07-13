#!/usr/bin/env pwsh
<#
.SYNOPSIS
    Starts the Origin application via .NET Aspire, after verifying prerequisites.
.DESCRIPTION
    1. Checks the .NET SDK is installed.
    2. Checks a container runtime (Docker or Podman) is installed and running - starting it
       if it isn't - since .NET Aspire needs one to provision the Postgres container.
    3. Checks the 'dotnet ef' tool is installed.
    4. Checks for pending EF Core model changes (entity changes with no matching migration -
       the most common reason 'the app starts fine but every API call throws'). If found,
       offers to scaffold a new migration before continuing.
    5. Runs 'dotnet run --project aspire/Origin.AppHost'.
#>
[CmdletBinding()]
param()

$ErrorActionPreference = "Stop"
$RepoRoot = $PSScriptRoot
$InfraProject = Join-Path $RepoRoot "src/Origin.Infrastructure"
$StartupProject = Join-Path $RepoRoot "src/Origin.API"
$AppHostProject = Join-Path $RepoRoot "aspire/Origin.AppHost"
$MigrationsOutputDir = "Persistence/Migrations"
$ContainerStartTimeoutSeconds = 90

. (Join-Path $PSScriptRoot "Scripts.Common.ps1")

# --- 1. .NET SDK ---------------------------------------------------------

Assert-DotnetInstalled

# --- 2. Container runtime (Docker or Podman) ------------------------------

function Get-ContainerTool {
    if (Get-Command docker -ErrorAction SilentlyContinue) { return "docker" }
    if (Get-Command podman -ErrorAction SilentlyContinue) { return "podman" }
    return $null
}

function Test-ContainerToolRunning {
    param([string]$Tool)
    & $Tool info *> $null
    return $LASTEXITCODE -eq 0
}

function Start-ContainerTool {
    param([string]$Tool)

    Write-Host "$Tool does not appear to be running. Attempting to start it..." -ForegroundColor Yellow

    if ($Tool -eq "docker") {
        if ($IsWindows) {
            $dockerDesktop = Join-Path ${env:ProgramFiles} "Docker\Docker\Docker Desktop.exe"
            if (Test-Path $dockerDesktop) {
                Start-Process $dockerDesktop | Out-Null
            } else {
                Write-Host "Could not locate Docker Desktop automatically - please start it yourself." -ForegroundColor Yellow
            }
        } elseif ($IsMacOS) {
            & open -a Docker
        } else {
            Write-Host "Trying 'sudo systemctl start docker' (may prompt for your password)..." -ForegroundColor Yellow
            & sudo systemctl start docker
        }
    } else {
        if ($IsWindows -or $IsMacOS) {
            & podman machine start
        } else {
            Write-Host "Trying 'sudo systemctl start podman.socket' (may prompt for your password)..." -ForegroundColor Yellow
            & sudo systemctl start podman.socket
        }
    }
}

$containerTool = Get-ContainerTool
if (-not $containerTool) {
    Write-Host "No container runtime (Docker or Podman) was found on your PATH." -ForegroundColor Red
    Write-Host "Origin uses .NET Aspire, which needs one to provision the Postgres container." -ForegroundColor Red
    Write-Host "Install Docker Desktop: https://www.docker.com/products/docker-desktop/" -ForegroundColor Yellow
    Write-Host "or Podman: https://podman.io/docs/installation" -ForegroundColor Yellow
    exit 1
}

Write-Host "Using container runtime: $containerTool" -ForegroundColor Cyan

if (-not (Test-ContainerToolRunning $containerTool)) {
    Start-ContainerTool $containerTool

    $elapsed = 0
    $pollIntervalSeconds = 3
    while (-not (Test-ContainerToolRunning $containerTool) -and $elapsed -lt $ContainerStartTimeoutSeconds) {
        Start-Sleep -Seconds $pollIntervalSeconds
        $elapsed += $pollIntervalSeconds
        Write-Host "Waiting for $containerTool to start... (${elapsed}s)" -ForegroundColor Yellow
    }

    if (-not (Test-ContainerToolRunning $containerTool)) {
        Write-Host "$containerTool did not start within $ContainerStartTimeoutSeconds seconds." -ForegroundColor Red
        Write-Host "Start it manually, then re-run this script." -ForegroundColor Red
        exit 1
    }
}

Write-Host "$containerTool is running." -ForegroundColor Green

# --- 3. dotnet ef tool -----------------------------------------------------

Assert-DotnetEfInstalled

# --- 4. Pending model changes ----------------------------------------------

Write-Host "Checking for pending EF Core model changes..." -ForegroundColor Cyan
& dotnet ef migrations has-pending-model-changes --project $InfraProject --startup-project $StartupProject *> $null
$hasPendingChanges = $LASTEXITCODE -ne 0

if ($hasPendingChanges) {
    Write-Host ""
    Write-Host "Pending model changes detected: your Domain entities have changed since the last" -ForegroundColor Yellow
    Write-Host "migration was added. Running the app now would start fine but fail on the first" -ForegroundColor Yellow
    Write-Host "API call that touches the changed table(s)." -ForegroundColor Yellow
    $answer = Read-Host "Add a new migration now? (y/N)"

    if ($answer -match '^[Yy]$') {
        $migrationName = Read-Host "Enter migration name"
        while (-not (Test-MigrationName $migrationName)) {
            Write-Host "Invalid migration name. Must start with a letter and contain only letters, digits, and underscores (no spaces)." -ForegroundColor Red
            $migrationName = Read-Host "Enter migration name"
        }

        Write-Host "Adding migration '$migrationName'..." -ForegroundColor Cyan
        & dotnet ef migrations add $migrationName `
            --project $InfraProject `
            --startup-project $StartupProject `
            --output-dir $MigrationsOutputDir

        if ($LASTEXITCODE -ne 0) {
            Write-Host "Failed to add migration. Stopping." -ForegroundColor Red
            exit 1
        }

        Write-Host "Migration '$migrationName' added." -ForegroundColor Green
    } else {
        Write-Host "Stopping without adding a migration - the app was not started." -ForegroundColor Red
        exit 1
    }
}

# --- 5. Run the app ---------------------------------------------------------

Write-Host "Starting Origin via .NET Aspire..." -ForegroundColor Cyan
& dotnet run --project $AppHostProject
exit $LASTEXITCODE
