@echo off
REM Adds a new EF Core migration for Origin.Infrastructure.
REM Thin wrapper around Add-Migration.ps1 (Windows always ships powershell.exe, so this gives
REM cmd.exe users a native double-clickable entry point without duplicating the script logic).
REM
REM Usage:
REM   add-migration.cmd [MigrationName]

setlocal
set "SCRIPT_DIR=%~dp0"

where pwsh >nul 2>nul
if %ERRORLEVEL%==0 (
    pwsh -NoProfile -ExecutionPolicy Bypass -File "%SCRIPT_DIR%Add-Migration.ps1" %*
) else (
    powershell -NoProfile -ExecutionPolicy Bypass -File "%SCRIPT_DIR%Add-Migration.ps1" %*
)

exit /b %ERRORLEVEL%
