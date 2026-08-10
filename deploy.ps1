# ==============================================================================
# Sonivis 1-Click Automated VPS Release & Deploy Script (Apache Web Server)
# ==============================================================================
param (
    [string]$VpsHost,
    [string]$VpsUser,
    [string]$VpsPath,
    [string]$PublicUrl,
    [int]$SshPort = 22,
    [string]$SshKey,
    [string]$Changelog,
    [switch]$RunServerSetup,
    [switch]$Force
)

$ErrorActionPreference = 'Stop'
$projectRoot = $PSScriptRoot
$configFile = Join-Path $projectRoot "deploy_config.json"
$releaseDir = Join-Path $projectRoot "release"

Write-Host "========================================================" -ForegroundColor Cyan
Write-Host "    Sonivis VPS Automated Deployment Engine (Apache)    " -ForegroundColor Cyan
Write-Host "========================================================" -ForegroundColor Cyan

# 1. Load or prompt for deployment configuration
$config = @{}
if (Test-Path $configFile) {
    try {
        $rawConfig = Get-Content $configFile -Raw | ConvertFrom-Json
        $config.VpsHost = $rawConfig.VpsHost
        $config.VpsUser = $rawConfig.VpsUser
        $config.VpsPath = $rawConfig.VpsPath
        $config.PublicUrl = $rawConfig.PublicUrl
        $config.SshPort = if ($rawConfig.SshPort) { [int]$rawConfig.SshPort } else { 22 }
        $config.SshKey = $rawConfig.SshKey
    } catch {}
}

# Override with script parameters if provided
if ($VpsHost) { $config.VpsHost = $VpsHost }
if ($VpsUser) { $config.VpsUser = $VpsUser }
if ($VpsPath) { $config.VpsPath = $VpsPath }
if ($PublicUrl) { $config.PublicUrl = $PublicUrl }
if ($PSBoundParameters.ContainsKey('SshPort')) { $config.SshPort = $SshPort }
if ($SshKey) { $config.SshKey = $SshKey }

# Prompt for missing required values
if (-not $config.VpsHost) {
    Write-Host "`n[Configuration Setup]" -ForegroundColor Yellow
    $config.VpsHost = Read-Host "Enter your VPS Host / IP address (e.g. 192.168.1.100 or vps.example.com)"
}

if (-not $config.VpsUser) {
    $config.VpsUser = Read-Host "Enter your VPS SSH username [default: root]"
    if (-not $config.VpsUser) { $config.VpsUser = "root" }
}

if (-not $config.VpsPath) {
    $config.VpsPath = Read-Host "Enter target directory path on VPS [default: /var/www/html/sonivis]"
    if (-not $config.VpsPath) { $config.VpsPath = "/var/www/html/sonivis" }
}

if (-not $config.PublicUrl) {
    $defaultUrl = "http://$($config.VpsHost)/sonivis"
    $config.PublicUrl = Read-Host "Enter public web URL serving this folder [default: $defaultUrl]"
    if (-not $config.PublicUrl) { $config.PublicUrl = $defaultUrl }
}

if (-not $config.SshPort) {
    $config.SshPort = 22
}

# Save updated config for seamless 1-click future runs
$config | ConvertTo-Json -Depth 4 | Set-Content -Path $configFile -Encoding UTF8
Write-Host "`n[OK] Configuration saved to deploy_config.json" -ForegroundColor Green

# 2. Check for OpenSSH client
$scpExe = Get-Command scp -ErrorAction SilentlyContinue
$sshExe = Get-Command ssh -ErrorAction SilentlyContinue
if (-not $scpExe -or -not $sshExe) {
    throw "OpenSSH client (ssh/scp) was not found. Please ensure OpenSSH Client is installed on Windows."
}

# 3. Optional: Run remote server setup script on VPS if requested or first run
$setupScriptLocal = Join-Path $projectRoot "setup_vps_apache.sh"
if ($RunServerSetup -and (Test-Path $setupScriptLocal)) {
    Write-Host "`n[Optional Step] Uploading & executing setup_vps_apache.sh on Debian VPS..." -ForegroundColor Yellow
    $sshCmdArgs = @("-p", "$($config.SshPort)", "-o", "StrictHostKeyChecking=accept-new")
    if ($config.SshKey -and (Test-Path $config.SshKey)) { $sshCmdArgs += @("-i", $config.SshKey) }

    # Upload setup_vps_apache.sh
    $scpArgs = @("-P", "$($config.SshPort)", "-o", "StrictHostKeyChecking=accept-new")
    if ($config.SshKey -and (Test-Path $config.SshKey)) { $scpArgs += @("-i", $config.SshKey) }
    
    Push-Location $projectRoot
    try {
        & scp @scpArgs "setup_vps_apache.sh" "$($config.VpsUser)@$($config.VpsHost):/tmp/setup_vps_apache.sh"
    } finally {
        Pop-Location
    }

    # Execute setup script remotely
    & ssh @sshCmdArgs "$($config.VpsUser)@$($config.VpsHost)" "chmod +x /tmp/setup_vps_apache.sh && /tmp/setup_vps_apache.sh $($config.VpsPath)"
}

# 4. Trigger Build
Write-Host "`n[Step 1/3] Compiling Application and Packaging Releases..." -ForegroundColor Yellow
$buildScript = Join-Path $projectRoot "build.ps1"
& powershell -NoProfile -ExecutionPolicy Bypass -File $buildScript

if ($LASTEXITCODE -ne 0) {
    throw "Build failed. Deployment aborted."
}

# Ensure .htaccess and index.html exist in release directory
$htaccessPath = Join-Path $releaseDir ".htaccess"
$htaccessContent = @(
    '# Sonivis Apache Web Server Configuration (.htaccess)',
    '<IfModule mod_headers.c>',
    '    Header set Access-Control-Allow-Origin "*"',
    '    Header set Access-Control-Allow-Methods "GET, OPTIONS"',
    '    Header set Access-Control-Allow-Headers "Content-Type"',
    '</IfModule>',
    '<IfModule mod_mime.c>',
    '    AddType application/json .json',
    '    AddType application/octet-stream .exe',
    '    AddType application/zip .zip',
    '</IfModule>',
    'DirectoryIndex index.html'
) -join "`n"

[System.IO.File]::WriteAllText($htaccessPath, $htaccessContent, (New-Object System.Text.UTF8Encoding $false))

$localIndex = Join-Path $projectRoot "index.html"
if (Test-Path $localIndex) {
    Copy-Item -LiteralPath $localIndex -Destination (Join-Path $releaseDir "index.html") -Force
}

# 5. Read generated version & update update.json with public URLs
$manifestPath = Join-Path $releaseDir "update.json"
if (-not (Test-Path $manifestPath)) {
    throw "Update manifest (update.json) not found in release directory."
}

$manifestObj = Get-Content $manifestPath -Raw | ConvertFrom-Json
$version = $manifestObj.version

if ($Changelog) {
    $manifestObj.changelog = $Changelog
} else {
    Write-Host "`nCurrent Version: v$version" -ForegroundColor Cyan
    if ($manifestObj.changelog) {
        Write-Host "Auto-detected Changelog:`n$($manifestObj.changelog)" -ForegroundColor Gray
    }
    $userLog = Read-Host "Enter custom changelog notes for v$version (Press ENTER to use auto-detected notes)"
    if ($userLog.Trim()) {
        $manifestObj.changelog = $userLog.Trim()
    }
}

$baseUrl = $config.PublicUrl.TrimEnd('/')
$manifestObj.downloadUrl = "$baseUrl/Sonivis-Setup.exe"
$manifestObj.portableUrl = "$baseUrl/SonivisPortable.zip"

$jsonString = $manifestObj | ConvertTo-Json -Depth 4
[System.IO.File]::WriteAllText($manifestPath, $jsonString, (New-Object System.Text.UTF8Encoding $false))

# 6. Upload Files to VPS via SCP
Write-Host "`n[Step 2/3] Uploading Release Binaries to Apache VPS..." -ForegroundColor Yellow
Write-Host "Target Directory: $($config.VpsUser)@$($config.VpsHost):$($config.VpsPath)" -ForegroundColor Gray

# Ensure remote directory exists via SSH
$targetDir = $config.VpsPath
Write-Host "Ensuring remote directory '$targetDir' exists..." -ForegroundColor Gray

$sshCmdArgs = @("-p", "$($config.SshPort)", "-o", "StrictHostKeyChecking=accept-new")
if ($config.SshKey -and (Test-Path $config.SshKey)) { $sshCmdArgs += @("-i", $config.SshKey) }
& ssh @sshCmdArgs "$($config.VpsUser)@$($config.VpsHost)" "mkdir -p $targetDir"

$fileNamesToUpload = @("Sonivis-Setup.exe", "SonivisPortable.zip", "update.json", "index.html", ".htaccess")

Push-Location $releaseDir
try {
    $existingRelativeFiles = $fileNamesToUpload | Where-Object { Test-Path $_ }

    if ($existingRelativeFiles.Count -gt 0) {
        Write-Host "Uploading release files in a single transfer session..." -ForegroundColor Gray
        foreach ($f in $existingRelativeFiles) {
            Write-Host "  - $f" -ForegroundColor Cyan
        }

        $scpArgs = @("-P", "$($config.SshPort)", "-o", "StrictHostKeyChecking=accept-new")
        if ($config.SshKey -and (Test-Path $config.SshKey)) {
            $scpArgs += @("-i", $config.SshKey)
        }

        $bulkScpArgs = $scpArgs + $existingRelativeFiles + @("$($config.VpsUser)@$($config.VpsHost):$targetDir/")
        & scp @bulkScpArgs

        if ($LASTEXITCODE -eq 0) {
            Write-Host " [OK] All files uploaded successfully." -ForegroundColor Green
        } else {
            throw "Failed to upload release files to VPS via SCP."
        }
    }
} finally {
    Pop-Location
}

# Set remote permissions for Apache www-data
Write-Host "Applying permissions (chown www-data:www-data) on VPS..." -ForegroundColor Gray
& ssh @sshCmdArgs "$($config.VpsUser)@$($config.VpsHost)" "chown -R www-data:www-data $targetDir && chmod -R 755 $targetDir"

Write-Host "`n[Step 3/3] Verifying Deployment Endpoints..." -ForegroundColor Yellow
Write-Host "Update Manifest URL: $baseUrl/update.json"
Write-Host "Setup Installer URL: $baseUrl/Sonivis-Setup.exe"
Write-Host "Portable ZIP URL:     $baseUrl/SonivisPortable.zip"

Write-Host "`n========================================================" -ForegroundColor Green
Write-Host "    Successfully Deployed Sonivis v$version to Apache VPS!  " -ForegroundColor Green
Write-Host "========================================================" -ForegroundColor Green

