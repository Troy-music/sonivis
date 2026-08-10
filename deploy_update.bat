@echo off
title Sonivis Automated VPS Update Deployer
color 0A
echo ========================================================
echo   Sonivis Automated VPS Release ^& Update Deployer
echo ========================================================
echo.
echo Running 1-Click Update Script...
echo.

powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0deploy.ps1" %*

if %ERRORLEVEL% NEQ 0 (
    color 0C
    echo.
    echo ========================================================
    echo   Deployment encountered an error. See output above.
    echo ========================================================
) else (
    echo.
    echo ========================================================
    echo   Deployment finished successfully!
    echo ========================================================
)

echo.
pause
