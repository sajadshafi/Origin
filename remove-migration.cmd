@echo off
REM Removes the most recently added EF Core migration for Origin.Infrastructure.
REM Thin wrapper around Remove-Migration.ps1 (Windows always ships powershell.exe, so this
REM gives cmd.exe users a native double-clickable entry point without duplicating the logic).
REM
REM Usage:
REM   remove-migration.cmd
REM   remove-migration.cmd -Force

setlocal
set "SCRIPT_DIR=%~dp0"

where pwsh >nul 2>nul
if %ERRORLEVEL%==0 (
    pwsh -NoProfile -ExecutionPolicy Bypass -File "%SCRIPT_DIR%Remove-Migration.ps1" %*
) else (
    powershell -NoProfile -ExecutionPolicy Bypass -File "%SCRIPT_DIR%Remove-Migration.ps1" %*
)

exit /b %ERRORLEVEL%
