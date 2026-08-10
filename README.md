# Sonivis

Sonivis is a lightweight Windows application for converting audio files into video files while preserving original audio quality. It scans for audio files and optional images, then uses `ffmpeg` to render `.mp4` videos.

## Features

- **Image only mode**: Places audio over a static background image.
- **Text intro mode**: Overlays caption text over the image for a selected time window.
- **Text only mode**: Renders a sleek video with centered caption text on a dark backdrop.
- **Auto-Updater System**: Checks your VPS or web server for application updates, displays release notes, and updates in 1 click.
- **1-Click VPS Server Setup**: Interactive setup script (`setup_vps.bat`) to automatically install & configure Debian Apache VPS, directory permissions, and `.htaccess`.
- **1-Click VPS Deployer**: Automated deployment script (`deploy_update.bat`) to build, package, and upload updates to your VPS with zero manual effort.

## App & Developer Guides

- [`DEV_README.md`](DEV_README.md) - **Developer & Architecture Guide** (internal design, updater engine, release workflow).
- [`VPS_DEPLOYMENT_GUIDE.md`](VPS_DEPLOYMENT_GUIDE.md) - Complete tutorial on setting up VPS hosting with `setup_vps.bat`, Apache, SSL HTTPS, and SSH auto-deploy.
- `Program.cs` - Main application logic, WinForms GUI, video engine, and Auto-Updater system.
- `Installer.cs` - Setup wizard compiler and installer binary.
- `build.ps1` - Build script for standalone portable package, installer wizard, and update manifests.
- `setup_vps.bat` / `setup_vps_apache.sh` - 1-Click interactive setup script to configure your Debian Apache VPS server.
- `deploy.ps1` / `deploy_update.bat` - 1-Click executable deployment script to package & upload updates to your VPS.
- `MANUAL.md` - GitHub user guide and manual.
- `LICENSE` - Open-source MIT license.

## System Requirements

- Windows 10 or newer.
- `ffmpeg.exe` (bundled automatically in portable and installer builds).
- Developer: Troy Torres
- Website: tune-talk.online
- Email: torrestroy8@gmail.com

## Compilation & Building

To build Sonivis manually:

1. Open PowerShell in the project directory.
2. Run:
```powershell
Set-ExecutionPolicy -Scope Process Bypass
.\build.ps1
```
3. Distributables will be generated in `release\`:
   - `release\SonivisPortable\` (Portable folder)
   - `release\SonivisPortable.zip` (Portable ZIP)
   - `release\Sonivis-Setup.exe` (Installer executable)
   - `release\update.json` (Update manifest)
   - `release\setup_vps.bat` & `release\deploy_update.bat` (VPS setup & deploy tools)

## VPS Setup & 1-Click Auto-Deploy

### Initial 1-Click Server Setup:
1. Double-click **`setup_vps.bat`** on your PC.
2. Enter your Debian VPS Host / IP, username, target directory, and SSH port.
3. The script will automatically install Apache (if missing), configure `.htaccess` override support, set `www-data` permissions, and configure passwordless SSH access!

### Publish Updates in 1 Click:
1. Double-click **`deploy_update.bat`** (or run `.\deploy.ps1`).
2. On first run, enter your VPS details (saved to `deploy_config.json`).
3. Future updates build, package, and deploy automatically to your VPS in 1 click!

