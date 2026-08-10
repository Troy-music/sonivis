# Sonivis - Developer & Architecture Guide (`DEV_README.md`)

Welcome to the **Sonivis Developer Guide**! This document explains the internal architecture, building system, Auto-Updater mechanism, and 1-click VPS deployment workflow for developers and maintainers.

---

## 🛠 Project Architecture

Sonivis is designed as a standalone, zero-dependency Windows desktop tool:

- **Target Framework**: .NET Framework 4.0 / 4.8 (Windows Forms).
- **Compiler**: Uses standard Windows .NET C# compiler (`C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe`). No Visual Studio installation is required to build the app!
- **Video Engine**: Uses `ffmpeg.exe` for rendering video files from audio and optional background images/captions.
- **Payload Embedding**: The setup installer (`Sonivis-Setup.exe`) is built by `Installer.cs` and embeds `Sonivis.exe`, `ffmpeg.exe`, and release documentation directly as internal assembly resources.

---

## 📂 Source Code & File Index

| File / Folder | Purpose / Description |
| :--- | :--- |
| **`Program.cs`** | Main application code: WinForms UI, FFmpeg render arguments, `UpdateChecker` engine, update dialogs, download manager. |
| **`Installer.cs`** | Custom WinForms setup wizard installer. Extracts embedded payload binaries to `Program Files` and creates Start Menu shortcuts. |
| **`AssemblyInfo.cs`** | Contains assembly version metadata (`AssemblyVersion`, `AssemblyFileVersion`, `AssemblyInformationalVersion`). |
| **`build.ps1`** | Core build script. Compiles `Program.cs` and `Installer.cs`, packages `SonivisPortable.zip`, and generates `release\update.json`. |
| **`deploy.ps1`** | Automated VPS release and deployment script. Handles build execution, version bumping, changelog prompts, and SSH/SCP upload. |
| **`deploy_update.bat`** | **1-Click Executable Deploy Script**. Double-click this batch file anytime you want to publish a new release update to your VPS! |
| **`setup_vps.bat`** | **1-Click Interactive VPS Setup Script**. Interactively configures server IP, username, web directory & SSH keys for Debian Apache VPS. |
| **`setup_vps_apache.sh`** | **Debian VPS Apache Shell Installer**. Bash script executed remotely on VPS to install `apache2`, set up directory permissions & `.htaccess`. |
| **`VPS_DEPLOYMENT_GUIDE.md`** | Complete guide for setting up Linux VPS hosting (Apache, Nginx, SSL HTTPS, SSH key auth). |
| **`MANUAL.md`** | User-facing documentation and GitHub repository upload guide. |
| **`README.md`** | General repository overview and feature summary. |

---

## 🔄 Auto-Updater System Deep-Dive

### How It Works

1. **URL Configuration**:
   - Built-in public fallback: `https://tune-talk.online/sonivis/update.json`.
   - Internal settings file `%APPDATA%\Sonivis\settings.json` can still override `updateUrl` for local development testing, while keeping UI clean for public end-users.

2. **Asynchronous Version Check**:
   - `UpdateChecker.CheckForUpdateAsync()` runs on a `ThreadPool` background thread using .NET TLS 1.2 `HttpWebRequest`.
   - Checks automatically run on application startup and on setup installer startup.
   - Non-blocking: UI remains smooth and responsive during update checks.

3. **Manifest Format (`update.json`)**:
   ```json
   {
       "version": "1.2.0",
       "releaseDate": "2026-08-08",
       "changelog": "Version 1.2.0 update with public auto-updater and installer checks.",
       "downloadUrl": "https://tune-talk.online/sonivis/Sonivis-Setup.exe",
       "portableUrl": "https://tune-talk.online/sonivis/SonivisPortable.zip",
       "mandatory": false
   }
   ```

4. **Automated Changelog Engine**:
   - `build.ps1` automatically parses `CHANGELOG.md` for the target release version (e.g. `1.2.0`) and embeds the release notes directly into `update.json`.

5. **Zero-Dependency JSON Parser**:
   - `UpdateChecker.ExtractJsonValue()` uses regular expressions to parse server manifests without requiring external JSON libraries like Newtonsoft.Json, allowing clean compilation with `csc.exe`.

6. **Seamless Update Flow**:
   - When the user clicks **Update Now**, `UpdateDownloadForm` downloads `Sonivis-Setup.exe` to `%TEMP%\Sonivis-Setup-Update.exe` with real-time percentage progress.
   - Once downloaded, it executes the installer process (`Process.Start`) and exits Sonivis (`Application.Exit()`), allowing the installer to update the installed application smoothly.

---

## 🚀 1-Click VPS Deployment System

The deployment system automates publishing new releases so you don't have to manually build, compress, or upload files via FTP/SFTP clients.

### Workflow:

```
Double-Click deploy_update.bat 
    └── Calls deploy.ps1
         ├── 1. Reads/Saves deploy_config.json
         ├── 2. Runs build.ps1 (compiles binaries & generates update.json)
         ├── 3. Prompts developer for changelog notes
         └── 4. Uploads files to VPS using Windows native scp/ssh
```

### Configuration File (`deploy_config.json`)
Generated automatically on first run in the root project folder:
```json
{
    "VpsHost": "yourvpsdomain.com",
    "VpsUser": "root",
    "VpsPath": "/var/www/sonivis",
    "PublicUrl": "https://yourvpsdomain.com/sonivis",
    "SshPort": 22
}
```

---

## 💻 Local Building & Testing

### 1. Build Distributables Locally
Open PowerShell in the project directory and run:
```powershell
Set-ExecutionPolicy -Scope Process Bypass
.\build.ps1
```
Outputs will be generated in `release\`:
- `release\SonivisPortable\`
- `release\SonivisPortable.zip`
- `release\Sonivis-Setup.exe`
- `release\update.json`

### 2. Test Updates Locally (Without VPS)
You can test the updater on your local machine using Python:

1. Open PowerShell in the `release\` folder and start a local HTTP server:
   ```powershell
   cd release
   python -m http.server 8080
   ```
2. Launch `Sonivis.exe`.
3. To test local update manifests, save `{"updateUrl": "http://localhost:8080/update.json"}` to `%APPDATA%\Sonivis\settings.json`.
4. Click **Check for Updates** or launch app to test update notifications.

---

## 📝 Developer Release Checklist

When publishing a new version update to your users:

1. Open `AssemblyInfo.cs` and increment the version number:
   ```csharp
   [assembly: AssemblyVersion("1.2.0.0")]
   [assembly: AssemblyFileVersion("1.2.0.0")]
   [assembly: AssemblyInformationalVersion("1.2.0")]
   ```
2. Double-click **`deploy_update.bat`**.
3. Type a short changelog note for the release when prompted (e.g. `Added new dark mode and rendering speedups`).
4. **Done!** Your VPS will now serve `v1.2.0`, and all existing Sonivis users will receive an update prompt when they launch the app!
