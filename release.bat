@echo off
title Sonivis 1-Click Easy Release Manager
color 0B
echo ========================================================
echo        Sonivis 1-Click Release ^& Deployment Engine
echo ========================================================
echo.
echo  [1] Build Release Packages Locally (exe, zip, update.json)
echo  [2] Publish Release Update to VPS Server (Deploy)
echo  [3] Full 1-Click Release (Build ^& Deploy to VPS)
echo.
set /p choice="Select an option [1-3] (Default is 3): "

if "%choice%"=="1" goto BUILD_ONLY
if "%choice%"=="2" goto DEPLOY_ONLY
goto FULL_RELEASE

:BUILD_ONLY
echo.
echo Compiling binaries and generating update manifest...
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0build.ps1"
goto END

:DEPLOY_ONLY
echo.
echo Uploading existing release binaries to VPS...
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0deploy.ps1"
goto END

:FULL_RELEASE
echo.
echo Executing full release workflow (Build + Deploy to VPS)...
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0deploy.ps1"
goto END

:END
if %ERRORLEVEL% NEQ 0 (
    color 0C
    echo.
    echo ========================================================
    echo   Release step encountered an error! See logs above.
    echo ========================================================
) else (
    color 0A
    echo.
    echo ========================================================
    echo   Release completed successfully!
    echo ========================================================
)
echo.
pause
