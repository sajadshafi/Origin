#!/usr/bin/env pwsh
<#
.SYNOPSIS
    Adds a new EF Core migration for Origin.Infrastructure.
.PARAMETER Name
    The migration name (PascalCase recommended). Must start with a letter and contain only
    letters, digits, and underscores - no spaces.
.EXAMPLE
    ./Add-Migration.ps1 -Name AddTodoDueDate
#>
[CmdletBinding()]
param(
    [Parameter(Position = 0)]
    [string]$Name
)

$ErrorActionPreference = "Stop"
$RepoRoot = $PSScriptRoot
$InfraProject = Join-Path $RepoRoot "src/Origin.Infrastructure"
$StartupProject = Join-Path $RepoRoot "src/Origin.API"
$MigrationsOutputDir = "Persistence/Migrations"

. (Join-Path $PSScriptRoot "Scripts.Common.ps1")

Assert-DotnetInstalled
Assert-DotnetEfInstalled

if ([string]::IsNullOrWhiteSpace($Name)) {
    $Name = Read-Host "Enter migration name"
}

if (-not (Test-MigrationName $Name)) {
    Write-Host "Invalid migration name: '$Name'" -ForegroundColor Red
    Write-Host "Migration names must start with a letter and contain only letters, digits, and underscores (no spaces)." -ForegroundColor Red
    exit 1
}

Write-Host "Adding migration '$Name'..." -ForegroundColor Cyan
& dotnet ef migrations add $Name `
    --project $InfraProject `
    --startup-project $StartupProject `
    --output-dir $MigrationsOutputDir

if ($LASTEXITCODE -ne 0) {
    Write-Host "Failed to add migration." -ForegroundColor Red
    exit $LASTEXITCODE
}

Write-Host "Migration '$Name' added successfully." -ForegroundColor Green
