$ErrorActionPreference = 'Stop'

$projectRoot = $PSScriptRoot
$distRoot = Join-Path $projectRoot 'dist'
$releaseRoot = Join-Path $projectRoot 'release'
$portableRoot = Join-Path $releaseRoot 'SonivisPortable'
$installerExe = Join-Path $releaseRoot 'Sonivis-Setup.exe'
$iconPath = Join-Path $releaseRoot 'Sonivis.ico'
$cscExe = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$systemCoreDll = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\System.Core.dll'
$systemSecurityDll = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\System.Security.dll'
$formsDll = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\System.Windows.Forms.dll'
$drawingDll = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\System.Drawing.dll'
$programPath = Join-Path $projectRoot 'Program.cs'
$installerPath = Join-Path $projectRoot 'Installer.cs'
$assemblyInfoPath = Join-Path $projectRoot 'AssemblyInfo.cs'
$readmePath = Join-Path $projectRoot 'README_Sonivis.txt'

if (-not (Test-Path -LiteralPath $cscExe)) {
    throw 'csc.exe was not found on this system.'
}

foreach ($path in @($distRoot, $releaseRoot)) {
    if (Test-Path -LiteralPath $path) {
        Remove-Item -LiteralPath $path -Recurse -Force
    }
    New-Item -ItemType Directory -Path $path -Force | Out-Null
}

Add-Type -AssemblyName System.Drawing
$bitmap = New-Object System.Drawing.Bitmap 256, 256
$graphics = [System.Drawing.Graphics]::FromImage($bitmap)
try {
    $graphics.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $graphics.Clear([System.Drawing.ColorTranslator]::FromHtml('#111827'))
    $brush = New-Object System.Drawing.SolidBrush ([System.Drawing.ColorTranslator]::FromHtml('#0ea5e9'))
    $accentBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.ColorTranslator]::FromHtml('#38bdf8'))
    $textBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::White)
    $font = New-Object System.Drawing.Font('Segoe UI', 80, [System.Drawing.FontStyle]::Bold, [System.Drawing.GraphicsUnit]::Pixel)
    $smallFont = New-Object System.Drawing.Font('Segoe UI', 28, [System.Drawing.FontStyle]::Bold, [System.Drawing.GraphicsUnit]::Pixel)
    $graphics.FillEllipse($brush, 20, 20, 216, 216)
    $graphics.FillEllipse($accentBrush, 52, 52, 152, 152)
    $graphics.DrawString('S', $font, $textBrush, 74, 58)
    $graphics.DrawString('V', $smallFont, $textBrush, 128, 130)
    $hIcon = $bitmap.GetHicon()
    $icon = [System.Drawing.Icon]::FromHandle($hIcon)
    $iconStream = [System.IO.File]::Create($iconPath)
    try {
        $icon.Save($iconStream)
    }
    finally {
        $iconStream.Dispose()
    }
}
finally {
    $graphics.Dispose()
    $bitmap.Dispose()
}

function Resolve-FfmpegBinary {
    $command = Get-Command ffmpeg -ErrorAction SilentlyContinue
    if ($command -and (Test-Path -LiteralPath $command.Source)) {
        $sourcePath = $command.Source
        $fileInfo = [System.Diagnostics.FileVersionInfo]::GetVersionInfo($sourcePath)

        if ($fileInfo.FileDescription -notlike '*Shim*') {
            return $sourcePath
        }

        $chocoRoot = Split-Path -Parent (Split-Path -Parent $sourcePath)
        $candidate = Join-Path $chocoRoot 'lib\ffmpeg\tools\ffmpeg\bin\ffmpeg.exe'
        if (Test-Path -LiteralPath $candidate) {
            return $candidate
        }
    }

    $knownCandidates = @(
        'C:\ProgramData\chocolatey\lib\ffmpeg\tools\ffmpeg\bin\ffmpeg.exe'
        'C:\ffmpeg\bin\ffmpeg.exe'
        'C:\Program Files\ffmpeg\bin\ffmpeg.exe'
    )

    foreach ($candidate in $knownCandidates) {
        if (Test-Path -LiteralPath $candidate) {
            return $candidate
        }
    }

    return $null
}

$ffmpegPath = Resolve-FfmpegBinary
if (-not $ffmpegPath) {
    throw 'ffmpeg.exe was not found on the build machine.'
}

$appExe = Join-Path $distRoot 'Sonivis.exe'
$commonReferences = @(
    ('/reference:"' + $systemCoreDll + '"')
    ('/reference:"' + $systemSecurityDll + '"')
    ('/reference:"' + $formsDll + '"')
    ('/reference:"' + $drawingDll + '"')
)

$appArguments = @(
    '/nologo'
    '/target:exe'
    '/optimize+'
    ('/win32icon:"' + $iconPath + '"')
    ('/out:"' + $appExe + '"')
) + $commonReferences + @(
    ('"' + $assemblyInfoPath + '"')
    ('"' + $programPath + '"')
)

& $cscExe @appArguments

if ($LASTEXITCODE -ne 0) {
    throw 'App compilation failed.'
}

if (-not (Test-Path -LiteralPath $appExe)) {
    throw 'The portable app EXE was not created.'
}

New-Item -ItemType Directory -Path $portableRoot -Force | Out-Null
Copy-Item -LiteralPath $appExe -Destination (Join-Path $portableRoot 'Sonivis.exe') -Force
Copy-Item -LiteralPath $ffmpegPath -Destination (Join-Path $portableRoot 'ffmpeg.exe') -Force
Copy-Item -LiteralPath $readmePath -Destination (Join-Path $portableRoot 'README_Sonivis.txt') -Force

$installerArguments = @(
    '/nologo'
    '/target:winexe'
    '/optimize+'
    ('/win32icon:"' + $iconPath + '"')
    ('/out:"' + $installerExe + '"')
) + $commonReferences + @(
    ('"' + $assemblyInfoPath + '"')
    ('/resource:"' + $appExe + '"')
    ('/resource:"' + $ffmpegPath + '"')
    ('/resource:"' + $readmePath + '"')
    ('"' + $installerPath + '"')
)

& $cscExe @installerArguments

if ($LASTEXITCODE -ne 0) {
    throw 'Installer compilation failed.'
}

if (-not (Test-Path -LiteralPath $installerExe)) {
    throw 'The installer EXE was not created.'
}

Remove-Item -LiteralPath $distRoot -Recurse -Force
Remove-Item -LiteralPath $iconPath -Force -ErrorAction SilentlyContinue

Write-Host "Portable folder: $portableRoot"
Write-Host "Installer: $installerExe"
