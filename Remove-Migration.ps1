#!/usr/bin/env pwsh
<#
.SYNOPSIS
    Removes the most recently added EF Core migration for Origin.Infrastructure, provided it
    has not already been applied to a database.
.PARAMETER Force
    Passed through to 'dotnet ef migrations remove --force', which reverts a migration that
    has already been applied to the database it's connecting to. Use with care.
.EXAMPLE
    ./Remove-Migration.ps1
    ./Remove-Migration.ps1 -Force
#>
[CmdletBinding()]
param(
    [switch]$Force
)

$ErrorActionPreference = "Stop"
$RepoRoot = $PSScriptRoot
$InfraProject = Join-Path $RepoRoot "src/Origin.Infrastructure"
$StartupProject = Join-Path $RepoRoot "src/Origin.API"

. (Join-Path $PSScriptRoot "Scripts.Common.ps1")

Assert-DotnetInstalled
Assert-DotnetEfInstalled

$removeArgs = @(
    "ef", "migrations", "remove",
    "--project", $InfraProject,
    "--startup-project", $StartupProject
)
if ($Force) {
    $removeArgs += "--force"
}

Write-Host "Removing last migration..." -ForegroundColor Cyan
& dotnet @removeArgs

if ($LASTEXITCODE -ne 0) {
    Write-Host "Failed to remove migration." -ForegroundColor Red
    exit $LASTEXITCODE
}

Write-Host "Migration removed successfully." -ForegroundColor Green
