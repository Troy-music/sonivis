# Sonivis Manual

Sonivis is a Windows app that turns audio into video. It supports:

- Image-only videos
- Image videos with timed text
- Text-only videos

## What You Need

- Windows 10 or newer
- `ffmpeg` on the build machine if you want to rebuild the release files
- PowerShell

## How To Use Sonivis

1. Open `Sonivis.exe`.
2. Choose an audio file.
3. Choose an output folder.
4. Select a video mode.
5. Pick the text option if needed.
6. Set timing only if you use the timed text mode.
7. Render the video.

## Supported Files

- Audio: `mp3`, `wav`, `m4a`, `flac`, `aac`, `ogg`
- Images: `jpg`, `jpeg`, `png`, `webp`

## Build The App

1. Open PowerShell in this folder.
2. Run:

```powershell
Set-ExecutionPolicy -Scope Process Bypass
.\build.ps1
```

3. The portable build appears in `release\SonivisPortable\`.
4. The installer appears in `release\Sonivis-Setup.exe`.

## Setting Up VPS & Auto-Deploying Updates

1. **VPS Server Setup**: Double-click `setup_vps.bat` on your PC to configure your Debian Apache VPS server automatically.
2. **Publish Updates**: Double-click `deploy_update.bat` anytime to compile binaries, package releases, and upload updates to your VPS in 1 click!

## How To Put This On GitHub

1. Create a GitHub account if you do not have one.
2. Sign in to GitHub.
3. Click `New repository`.
4. Use a name like `sonivis`.
5. Leave `Add a README` unchecked because this project already has one.
6. Create the repository.
7. Open PowerShell in this project folder.
8. Run:

```powershell
git init
git add .
git commit -m "Initial open source release"
git branch -M main
git remote add origin https://github.com/YOUR-USERNAME/YOUR-REPOSITORY.git
git push -u origin main
```

9. Replace `YOUR-USERNAME` and `YOUR-REPOSITORY` with your GitHub details.
10. If Git asks for a password, use a GitHub personal access token instead.

## Good Next Steps

- Add a short project description on GitHub.
- Add screenshots or a demo video.
- Write a `CONTRIBUTING.md` file later if you want outside contributions.
