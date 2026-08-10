@echo off
title Sonivis - 1-Click Debian VPS Setup ^& Linker Engine
color 0B
setlocal enabledelayedexpansion

echo ==============================================================================
echo    Sonivis 1-Click Debian VPS Setup ^& Auto-Configuration Linker
echo ==============================================================================
echo.
echo This script will:
echo  1. Prompt for your VPS credentials ^& web settings - IP, Username, Port, Path, Web URL.
echo  2. Upload ^& execute setup_vps_apache.sh to configure Apache2, permissions, ^& .htaccess.
echo  3. Save all server settings to deploy_config.json.
echo  4. Optionally run your update deployment immediately.
echo.
echo NOTE: You will manually enter your VPS password when OpenSSH prompts for it.
echo.

rem Step 1: Check OpenSSH availability
where ssh >nul 2>nul
where scp >nul 2>nul
if errorlevel 1 (
    color 0C
    echo ERROR: OpenSSH client ssh.exe and scp.exe was not found.
    echo Please enable OpenSSH Client in Windows Optional Features.
    pause
    exit /b 1
)

rem Step 2: Prompt for VPS Configuration Parameters
set /p VPS_HOST="Enter your VPS Host / IP address (e.g. 192.168.1.100 or vps.example.com): "
if "!VPS_HOST!"=="" (
    color 0C
    echo ERROR: VPS Host/IP address cannot be empty.
    pause
    exit /b 1
)

set /p VPS_USER="Enter SSH Username [default: root]: "
if "!VPS_USER!"=="" set VPS_USER=root

set /p SSH_PORT="Enter SSH Port [default: 22]: "
if "!SSH_PORT!"=="" set SSH_PORT=22

set /p VPS_PATH="Enter target web directory path on VPS [default: /var/www/html/sonivis]: "
if "!VPS_PATH!"=="" set VPS_PATH=/var/www/html/sonivis

set DEFAULT_URL=https://!VPS_HOST!/sonivis
set /p PUBLIC_URL="Enter public web URL serving this folder [default: !DEFAULT_URL!]: "
if "!PUBLIC_URL!"=="" set PUBLIC_URL=!DEFAULT_URL!

echo.
echo ==============================================================================
echo  Step 1/3: Uploading ^& Executing Apache Setup Script on VPS...
echo  Enter your VPS SSH/root password when prompted by OpenSSH below.
echo ==============================================================================
echo.

echo Uploading setup_vps_apache.sh to !VPS_USER!@!VPS_HOST!:!SSH_PORT!...
scp -P !SSH_PORT! -o StrictHostKeyChecking=accept-new "%~dp0setup_vps_apache.sh" !VPS_USER!@!VPS_HOST!:/tmp/setup_vps_apache.sh
if errorlevel 1 (
    color 0C
    echo ERROR: Failed to upload setup_vps_apache.sh via SCP. Please verify your host and password.
    pause
    exit /b 1
)

echo Executing Apache VPS setup script on Debian server...
ssh -p !SSH_PORT! -o StrictHostKeyChecking=accept-new !VPS_USER!@!VPS_HOST! "chmod +x /tmp/setup_vps_apache.sh && /tmp/setup_vps_apache.sh !VPS_PATH!"
if errorlevel 1 (
    color 0C
    echo ERROR: Execution of setup script failed on remote server.
    pause
    exit /b 1
)

echo.
echo ==============================================================================
echo  Step 2/3: Saving Configuration to deploy_config.json...
echo ==============================================================================
echo.

powershell -NoProfile -ExecutionPolicy Bypass -Command "$config = @{ VpsHost = '!VPS_HOST!'; VpsUser = '!VPS_USER!'; VpsPath = '!VPS_PATH!'; PublicUrl = '!PUBLIC_URL!'; SshPort = [int]!SSH_PORT! }; $config | ConvertTo-Json -Depth 4 | Set-Content -Path (Join-Path '%~dp0' 'deploy_config.json') -Encoding UTF8"

if exist "%~dp0deploy_config.json" (
    echo [OK] Configuration saved successfully to deploy_config.json!
) else (
    color 0C
    echo ERROR: Failed to save deploy_config.json.
    pause
    exit /b 1
)

echo.
echo ==============================================================================
echo  Step 3/3: VPS SETUP ^& LINKING COMPLETE!
echo ==============================================================================
echo.
echo VPS Host:        !VPS_HOST!
echo SSH Username:    !VPS_USER!
echo Target VPS Path: !VPS_PATH!
echo Public Web URL:  !PUBLIC_URL!
echo Configuration:   Linked in deploy_config.json
echo.
echo On all future updates, simply double-click deploy_update.bat!
echo You will only need to type your password when prompted by OpenSSH.
echo.

set /p START_DEPLOY="Do you want to build and deploy your first release to the VPS now? [Y/n, default: Y]: "
if "!START_DEPLOY!"=="" set START_DEPLOY=Y
if /i "!START_DEPLOY!"=="y" (
    echo.
    echo Launching 1-Click Auto-Deployer...
    call "%~dp0deploy_update.bat"
) else (
    echo.
    echo Setup complete! You can double-click deploy_update.bat anytime to publish release updates.
    pause
)
