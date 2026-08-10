# Complete Debian VPS (Apache) Deployment & Auto-Updater Guide for Sonivis

This guide teaches you step-by-step how to set up your **Debian VPS running Apache ("apatchi")** directly from your Windows PC, host Sonivis releases, serve auto-updates, and use the **1-Click Interactive Setup Script** (`setup_vps.bat`) and **1-Click Auto-Deployer** (`deploy_update.bat`).

---

## Architecture Overview

```
 +------------------------+        1-Click Auto Upload (SSH/SCP)         +-------------------------+
 | Developer PC (Windows) | -------------------------------------------> |    Debian Linux VPS     |
 | Runs setup_vps.bat    |                                              |  Apache Web Server      |
 | & deploy_update.bat    |                                              | (/var/www/html/sonivis) |
 +------------------------+                                              +-------------------------+
                                                                                      |
                                                                                      | Serves update files:
                                                                                      | - update.json
                                                                                      | - Sonivis-Setup.exe
                                                                                      | - SonivisPortable.zip
                                                                                      | - .htaccess (CORS/MIME)
                                                                                      v
                                                                         +-------------------------+
                                                                         | User Applications       |
                                                                         | Checks update.json &    |
                                                                         | auto-installs updates!  |
                                                                         +-------------------------+
```

---

## Step 1: 1-Click VPS Server Setup from Windows (`setup_vps.bat`)

We have created an interactive 1-click batch file in your project folder called **`setup_vps.bat`**.

### How to use `setup_vps.bat`:

1. **Double-click `setup_vps.bat`** on your Windows PC.
2. The script will prompt for your server details:
   - **VPS Host / IP**: (e.g. `192.168.1.100` or `vps.example.com`)
   - **SSH Username**: (Press Enter for default `root`)
   - **SSH Port**: (Press Enter for default `22`)
   - **Target VPS Directory**: (Press Enter for default `/var/www/html/sonivis`)
   - **Public Web URL**: (Press Enter for default `http://YOUR_VPS_IP/sonivis`)
3. When prompted by OpenSSH, **type your VPS SSH/root password**.
4. The script will automatically:
   - Upload & execute `setup_vps_apache.sh` on your VPS to install Apache, set permissions (`www-data:755`), and configure `.htaccess` support.
   - Save all server settings directly to `deploy_config.json`.
   - Offer to launch your first update deployment immediately!

---

## Step 2: 1-Click Auto-Deploy Updates (`deploy_update.bat`)

Whenever you make code updates or want to release a new version of Sonivis:

1. Double-click **`deploy_update.bat`** in your project folder.
2. Because `setup_vps.bat` already linked your server details in `deploy_config.json`, **`deploy_update.bat` does not ask for Host, Username, Path, or URL!** You only enter your root password when OpenSSH prompts for it.
3. It automatically:
   - Compiles `Sonivis.exe` and `Sonivis-Setup.exe`.
   - Packages `SonivisPortable.zip`.
   - Updates `update.json` version manifest and `.htaccess`.
   - Uploads all files to your VPS in 1 click!
   - Automatically compile `Sonivis.exe` and `Sonivis-Setup.exe`.
   - Package `SonivisPortable.zip`.
   - Update `update.json` version manifest and generate `.htaccess`.
   - Upload all files to your Apache VPS via SCP.
   - Automatically set remote file permissions (`www-data:www-data`).

---

## What Files & Folders Get Uploaded to Your VPS?

All release files are automatically built and uploaded to `/var/www/html/sonivis`:

| File Name | Purpose | Uploaded Automatically? |
| :--- | :--- | :---: |
| **`update.json`** | Manifest containing current version (`v1.0.1`), changelog, and installer download links. | **Yes** (via `deploy_update.bat`) |
| **`Sonivis-Setup.exe`** | Windows 1-Click Installer executable file. | **Yes** (via `deploy_update.bat`) |
| **`SonivisPortable.zip`** | Standalone portable ZIP package for users who prefer no installation. | **Yes** (via `deploy_update.bat`) |
| **`.htaccess`** | Apache configuration file defining CORS headers (`Access-Control-Allow-Origin *`) & binary MIME types (`application/octet-stream`, `application/json`, `application/zip`). | **Yes** (via `deploy_update.bat`) |

---

## Step 3: Free HTTPS SSL Setup (Certbot Apache Plugin) - Optional

If you have a domain name pointing to your Debian VPS IP, you can enable HTTPS SSL:

1. SSH into your VPS:
   ```bash
   ssh root@YOUR_VPS_IP
   ```
2. Install and run Certbot for Apache:
   ```bash
   sudo apt update
   sudo apt install -y certbot python3-certbot-apache
   sudo certbot --apache -d yourvpsdomain.com
   ```
Certbot will automatically configure Apache SSL certificates and redirect HTTP traffic to HTTPS!

---

## Step 4: Configure Sonivis Client App

1. Launch **`Sonivis.exe`**.
2. Go to **Settings -> Configure VPS Update URL...**
3. Enter your manifest URL:
   ```
   http://YOUR_VPS_IP/sonivis/update.json
   ```
   *(or `https://yourvpsdomain.com/sonivis/update.json` if using SSL)*
4. Click **Save**.

Users opening Sonivis will now check your Apache VPS for updates, view changelogs, and update with 1 click!
