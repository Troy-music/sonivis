# ==============================================================================
# Sonivis Automated GitHub Release & Launcher Script
# ==============================================================================
param (
    [string]$Version,
    [switch]$SkipBuild
)

$ErrorActionPreference = 'Stop'
$projectRoot = $PSScriptRoot
$releaseDir = Join-Path $projectRoot "release"
$assemblyInfo = Join-Path $projectRoot "AssemblyInfo.cs"
$changelogPath = Join-Path $projectRoot "CHANGELOG.md"

Write-Host "========================================================" -ForegroundColor Cyan
Write-Host "      Sonivis GitHub Automated Release Launcher         " -ForegroundColor Cyan
Write-Host "========================================================" -ForegroundColor Cyan

# 1. Locate Git Executable
function Resolve-GitBinary {
    $cmd = Get-Command git -ErrorAction SilentlyContinue
    if ($cmd) { return $cmd.Source }
    $knownPaths = @(
        "$env:APPDATA\kimi-desktop\daimon-bundle\runtime\git\cmd\git.exe",
        "$env:LOCALAPPDATA\Programs\Git\cmd\git.exe",
        "C:\Users\torre\AppData\Roaming\kimi-desktop\daimon-bundle\runtime\git\cmd\git.exe",
        "C:\Program Files\Git\cmd\git.exe",
        "C:\Program Files (x86)\Git\cmd\git.exe"
    )
    foreach ($p in $knownPaths) {
        if (Test-Path $p) { return $p }
    }
    return $null
}

$gitExe = Resolve-GitBinary
if (-not $gitExe) {
    throw "Git executable was not found. Please install Git or add git.exe to system PATH."
}

# 2. Extract Release Version
if (-not $Version) {
    if (Test-Path $assemblyInfo) {
        $content = Get-Content $assemblyInfo -Raw
        if ($content -match 'AssemblyInformationalVersion\("([^"]+)"\)') {
            $Version = $matches[1]
        }
    }
}
if (-not $Version) { $Version = "1.3.0" }
$tag = "v$Version"

Write-Host "`nTarget Release Version: $Version (Tag: $tag)" -ForegroundColor Yellow

# 3. Extract Changelog from CHANGELOG.md
$changelogNotes = "Sonivis $tag update release."
if (Test-Path $changelogPath) {
    $clContent = Get-Content $changelogPath -Raw
    $pattern = "(?ms)##\s*\[?" + [regex]::Escape($Version) + "\]?.*?\r?\n(.*?)(?=\r?\n##\s*\[|\z)"
    if ($clContent -match $pattern) {
        $extracted = $matches[1].Trim()
        if ($extracted) { $changelogNotes = $extracted }
    }
}

# 4. Compile Binaries via build.ps1 if needed
if (-not $SkipBuild) {
    Write-Host "`n[Step 1/4] Building latest binaries with build.ps1..." -ForegroundColor Yellow
    $buildScript = Join-Path $projectRoot "build.ps1"
    & powershell -NoProfile -ExecutionPolicy Bypass -File $buildScript
    if ($LASTEXITCODE -ne 0) {
        throw "Build failed. GitHub Release aborted."
    }
}

# Verify Release Files Exist
$setupExe = Join-Path $releaseDir "Sonivis-Setup.exe"
$portableZip = Join-Path $releaseDir "SonivisPortable.zip"

if (-not (Test-Path $setupExe) -or -not (Test-Path $portableZip)) {
    throw "Release binaries (Sonivis-Setup.exe or SonivisPortable.zip) not found in '$releaseDir'."
}

# 5. Handle Git Commit & Tag
Write-Host "`n[Step 2/4] Checking Git Repository Status & Tags..." -ForegroundColor Yellow
Push-Location $projectRoot
try {
    # Check for uncommitted changes
    $status = & $gitExe status --porcelain
    if ($status) {
        Write-Host "Staging and committing working changes..." -ForegroundColor Gray
        & $gitExe add .
        & $gitExe commit -m "Release ${tag}: Update binaries and release manifests"
    }

    # Ensure tag exists
    $existingTags = & $gitExe tag -l $tag
    if (-not $existingTags) {
        Write-Host "Creating Git Tag '$tag'..." -ForegroundColor Green
        & $gitExe tag -a $tag -m "Sonivis Release $tag"
    } else {
        Write-Host "Git Tag '$tag' already exists." -ForegroundColor Gray
    }

    # 6. Push Commits & Tags to GitHub
    Write-Host "`n[Step 3/4] Pushing code & tags to GitHub (origin main)..." -ForegroundColor Yellow
    & $gitExe push origin main --tags
    if ($LASTEXITCODE -ne 0) {
        Write-Warning "git push failed or returned exit code $LASTEXITCODE. Please check your network connection or GitHub authentication."
    } else {
        Write-Host " [OK] Successfully pushed commits & tags to GitHub!" -ForegroundColor Green
    }
} finally {
    Pop-Location
}

# 7. Publish or Launch GitHub Release Interface
Write-Host "`n[Step 4/4] Launching GitHub Release..." -ForegroundColor Yellow

$ghExe = Get-Command gh -ErrorAction SilentlyContinue
if ($ghExe) {
    Write-Host "GitHub CLI (gh) detected. Publishing automated release..." -ForegroundColor Cyan
    $releaseTitle = "Sonivis $tag - Update & Performance Release"
    & gh release create $tag $setupExe $portableZip --title $releaseTitle --notes $changelogNotes
    if ($LASTEXITCODE -eq 0) {
        Write-Host "`n========================================================" -ForegroundColor Green
        Write-Host "  Successfully Published Release $tag via GitHub CLI! " -ForegroundColor Green
        Write-Host "========================================================" -ForegroundColor Green
        return
    }
    Write-Warning "gh release create failed. Falling back to Browser Release Launcher..."
}

# Browser Release Launcher (Fallback / Standard)
$fullReleaseBody = @"
# Sonivis $tag Release Notes

$changelogNotes

---

### 📦 Downloads
- **Sonivis-Setup.exe** — Recommended Windows Installer
- **SonivisPortable.zip** — Standalone Portable Zip Package

---
*Developed by Troy Torres | Website: https://tune-talk.online*
"@

# Copy release notes to Windows Clipboard for effortless pasting
Set-Clipboard -Value $fullReleaseBody
Write-Host " [OK] Copied release notes to Windows Clipboard!" -ForegroundColor Green

# Open Release folder in Windows File Explorer
explorer.exe $releaseDir
Write-Host " [OK] Opened release folder: $releaseDir" -ForegroundColor Green

# Open GitHub Release creation URL in default browser
$encodedTitle = [Uri]::EscapeDataString("Sonivis $tag - Update & Performance Release")
$releaseUrl = "https://github.com/Troy-music/sonivis/releases/new?tag=$tag&title=$encodedTitle"
Start-Process $releaseUrl

Write-Host "`n========================================================" -ForegroundColor Green
Write-Host "  GitHub Release Page Opened in Browser!               " -ForegroundColor Green
Write-Host "========================================================" -ForegroundColor Green
Write-Host " 1. Release notes are copied to your Clipboard -> Press Ctrl+V in release description box."
Write-Host " 2. Release files folder is opened -> Drag Sonivis-Setup.exe & SonivisPortable.zip into GitHub."
Write-Host " 3. Click 'Publish release'!"
