# Shared helper functions for the PowerShell scripts at the repo root
# (Add-Migration.ps1, Remove-Migration.ps1, Start-App.ps1). Not meant to be run
# directly - dot-sourced by those scripts.

function Assert-DotnetInstalled {
    $dotnet = Get-Command dotnet -ErrorAction SilentlyContinue
    if (-not $dotnet) {
        Write-Host "The .NET SDK was not found on your PATH." -ForegroundColor Red
        Write-Host "Install it from https://dotnet.microsoft.com/download and re-run this script." -ForegroundColor Yellow
        exit 1
    }
}

function Test-DotnetEfInstalled {
    & dotnet ef --version *> $null
    return $LASTEXITCODE -eq 0
}

function Assert-DotnetEfInstalled {
    if (Test-DotnetEfInstalled) {
        return
    }

    Write-Host "The 'dotnet ef' tool was not found. Attempting to install it globally..." -ForegroundColor Yellow
    & dotnet tool install --global dotnet-ef *> $null

    if (-not (Test-DotnetEfInstalled)) {
        Write-Host "Could not install 'dotnet ef' automatically." -ForegroundColor Red
        Write-Host "Install it yourself with: dotnet tool install --global dotnet-ef" -ForegroundColor Yellow
        Write-Host "See https://learn.microsoft.com/ef/core/cli/dotnet for details." -ForegroundColor Yellow
        exit 1
    }

    Write-Host "'dotnet ef' installed successfully." -ForegroundColor Green
}

function Test-MigrationName {
    param([string]$Name)
    return $Name -match '^[A-Za-z][A-Za-z0-9_]*$'
}
