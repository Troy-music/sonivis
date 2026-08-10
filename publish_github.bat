@echo off
title Sonivis GitHub Release Auto-Launcher
color 0A
echo ========================================================
echo       Sonivis GitHub Automated Release Launcher
echo ========================================================
echo.
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0publish_github.ps1"
if %ERRORLEVEL% NEQ 0 (
    color 0C
    echo.
    echo ========================================================
    echo   GitHub Release encountered an error! See logs above.
    echo ========================================================
) else (
    echo.
    echo ========================================================
    echo   GitHub Release Launcher process completed!
    echo ========================================================
)
echo.
pause
