<<<<<<< HEAD
# Sonivis

Sonivis is a Windows audio-to-video tool. It scans for one audio file and an optional image, then uses `ffmpeg` to render an `.mp4`.

This project is now set up for open-source publishing on GitHub. See [`MANUAL.md`](MANUAL.md) for the usage guide and upload steps, and [`LICENSE`](LICENSE) for the project license.

## What it does

- Image only mode: puts the audio over a still image.
- Text intro mode: overlays caption text over the image for a chosen time range.
- Text only mode: creates a black video with centered text and the selected audio.

## Files

- `Program.cs` builds the portable Sonivis app.
- `Installer.cs` builds the setup wizard EXE.
- `build.ps1` builds both distributable outputs.
- `README_Sonivis.txt` is the formal release documentation included with the packaged builds.
- `MANUAL.md` is the GitHub-ready manual and upload guide.
- `LICENSE` gives the project an MIT open-source license.

## Requirements

- Windows 10 or newer.
- `ffmpeg` available on the build machine so the portable folder can bundle it.
- Creator: Troy Torres
- Email: torrestroy8@gmail.com
- Website: tune-talk.online
- The EXE metadata and installer branding also carry these details.

## Run it

1. Double-click `release\Sonivis-Setup.exe`.
2. Choose an install folder or keep the default.
3. Optionally create a desktop shortcut.
4. Optionally open the README after install.
5. Launch Sonivis from the Start Menu or desktop shortcut.

To use the portable build, open `release\SonivisPortable\Sonivis.exe`.
The portable folder also includes `README.md`.

Supported audio files include `mp3`, `wav`, `m4a`, `flac`, `aac`, and `ogg`.
Supported image files include `jpg`, `jpeg`, `png`, and `webp`.

## Compile to EXE

This repo includes a `.NET` build script so you can make both a portable folder and a Windows installer executable.

1. Open PowerShell in this folder.
2. Run:

```powershell
Set-ExecutionPolicy -Scope Process Bypass
.\build.ps1
```

3. The portable build will appear in `release\SonivisPortable\`.
4. The installer will appear in `release\Sonivis-Setup.exe`.

## Notes

- The portable folder contains only the app EXE and bundled FFmpeg when available.
- The portable folder also includes `README_Sonivis.txt`.
- The installer places Sonivis under `Program Files` and creates Start Menu shortcuts.
- The installer copies `README_Sonivis.txt` into the install folder and can open it after setup.
- The installed app is a binary-only EXE that embeds the GUI workflow and optional FFmpeg.
- Uninstall is available from the Start Menu shortcut and Add or Remove Programs.
- If you rename files, update `Program.cs`, `Installer.cs`, and `build.ps1` so the build still finds the embedded payload.
=======
# sonivis
a lightweight Windows application for converting audio files into video files while preserving the original audio quality
>>>>>>> b20c887fbbd5a2edf65d42113c1862ad99f99791
