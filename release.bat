@echo off
title Sonivis 1-Click Easy Release Manager
color 0B
echo ========================================================
echo        Sonivis 1-Click Release ^& Deployment Engine
echo ========================================================
echo.
echo  [1] Build Release Packages Locally (exe, zip, update.json)
echo  [2] Publish Release Update to VPS Server (Deploy)
echo  [3] Publish Release to GitHub (Push Tag ^& Open Release Page)
echo  [4] Full 1-Click Master Release (Build, VPS Deploy ^& GitHub Release)
echo.
set /p choice="Select an option [1-4] (Default is 4): "

if "%choice%"=="1" goto BUILD_ONLY
if "%choice%"=="2" goto DEPLOY_ONLY
if "%choice%"=="3" goto GITHUB_ONLY
goto MASTER_RELEASE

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

:GITHUB_ONLY
echo.
echo Publishing release to GitHub...
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0publish_github.ps1"
goto END

:MASTER_RELEASE
echo.
echo Executing Master Release workflow (Build + Deploy to VPS + GitHub Release)...
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0deploy.ps1"
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0publish_github.ps1"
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
