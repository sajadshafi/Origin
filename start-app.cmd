@echo off
REM Starts the Origin application via .NET Aspire, after verifying prerequisites (dotnet,
REM a running container runtime, dotnet-ef, and no pending EF Core model changes).
REM Thin wrapper around Start-App.ps1 (Windows always ships powershell.exe, so this
REM gives cmd.exe users a native double-clickable entry point without duplicating the logic).
REM
REM Usage:
REM   start-app.cmd

setlocal
set "SCRIPT_DIR=%~dp0"

where pwsh >nul 2>nul
if %ERRORLEVEL%==0 (
    pwsh -NoProfile -ExecutionPolicy Bypass -File "%SCRIPT_DIR%Start-App.ps1" %*
) else (
    powershell -NoProfile -ExecutionPolicy Bypass -File "%SCRIPT_DIR%Start-App.ps1" %*
)

exit /b %ERRORLEVEL%
