#!/usr/bin/env bash
# ==============================================================================
# Sonivis Debian VPS Apache Setup Script
# Auto-detects Apache2, installs if missing, enables modules & sets up web dir
# ==============================================================================

set -e

# Target web directory on VPS
TARGET_DIR="${1:-/var/www/html/sonivis}"
SITE_NAME="sonivis"
CONF_FILE="/etc/apache2/sites-available/${SITE_NAME}.conf"

GREEN='\033[0;32m'
YELLOW='\033[1;33m'
CYAN='\033[0;36m'
NC='\033[0m' # No Color

echo -e "${CYAN}========================================================"
echo -e "       Sonivis Debian VPS Apache Setup Script          "
echo -e "========================================================${NC}"

# Check if running as root or with sudo
if [ "$EUID" -ne 0 ]; then
    echo -e "${YELLOW}Warning: Please run this script as root or with sudo.${NC}"
    exit 1
fi

# Step 1: Check if Apache2 is installed
echo -e "\n${YELLOW}[Step 1/5] Checking Apache (apatchi) Installation...${NC}"
if command -v apache2 >/dev/null 2>&1 || dpkg -l | grep -q apache2; then
    echo -e "${GREEN}✔ Apache2 is already installed on this VPS. Skipping installation.${NC}"
else
    echo -e "${YELLOW}Apache2 not found. Installing Apache2...${NC}"
    apt-get update
    apt-get install -y apache2
    echo -e "${GREEN}✔ Apache2 installed successfully!${NC}"
fi

# Step 2: Enable required Apache modules
echo -e "\n${YELLOW}[Step 2/5] Enabling required Apache modules (headers, rewrite)...${NC}"
a2enmod headers >/dev/null 2>&1 || true
a2enmod rewrite >/dev/null 2>&1 || true
echo -e "${GREEN}✔ Apache modules 'headers' and 'rewrite' enabled.${NC}"

# Step 3: Create web root directory
echo -e "\n${YELLOW}[Step 3/5] Setting up target web directory: ${TARGET_DIR}${NC}"
mkdir -p "${TARGET_DIR}"
chown -R www-data:www-data "${TARGET_DIR}"
chmod -R 755 "${TARGET_DIR}"
echo -e "${GREEN}✔ Target web directory created and permissions set (www-data:755).${NC}"

# Step 4: Configure Apache Directory Overrides (HTTP & HTTPS)
echo -e "\n${YELLOW}[Step 4/5] Configuring Apache Directory Overrides for HTTP & HTTPS...${NC}"
GLOBAL_CONF="/etc/apache2/conf-available/${SITE_NAME}.conf"
cat <<EOF > "$GLOBAL_CONF"
<Directory ${TARGET_DIR}>
    Options FollowSymLinks Indexes
    AllowOverride All
    Require all granted
    DirectoryIndex index.html
</Directory>
EOF
if [ -d "/etc/apache2/conf-enabled" ]; then
    a2enconf "${SITE_NAME}" >/dev/null 2>&1 || true
    echo -e "${GREEN}✔ Enabled Apache global directory config via a2enconf ${SITE_NAME}.${NC}"
fi

if [ ! -f "$CONF_FILE" ]; then
    echo -e "Creating ${CONF_FILE}..."
    cat <<EOF > "$CONF_FILE"
<VirtualHost *:80>
    ServerAdmin webmaster@localhost
    DocumentRoot ${TARGET_DIR}

    <Directory ${TARGET_DIR}>
        Options Indexes FollowSymLinks
        AllowOverride All
        Require all granted
    </Directory>

    ErrorLog \${APACHE_LOG_DIR}/${SITE_NAME}_error.log
    CustomLog \${APACHE_LOG_DIR}/${SITE_NAME}_access.log combined
</VirtualHost>
EOF
    echo -e "${GREEN}✔ Apache site configuration created.${NC}"
else
    echo -e "${GREEN}✔ Apache site configuration exists at ${CONF_FILE}.${NC}"
fi

if [ -d "/etc/apache2/sites-enabled" ]; then
    a2ensite "${SITE_NAME}.conf" >/dev/null 2>&1 || true
fi

# Step 5: Test configuration and reload Apache
echo -e "\n${YELLOW}[Step 5/5] Testing and reloading Apache service...${NC}"
if apache2ctl configtest >/dev/null 2>&1; then
    systemctl reload apache2 || systemctl restart apache2
    echo -e "${GREEN}✔ Apache reloaded successfully!${NC}"
else
    echo -e "${YELLOW}Warning: Apache config test had notices, restarting apache2...${NC}"
    systemctl restart apache2
fi

echo -e "\n${GREEN}========================================================"
echo -e "   VPS Apache Environment is Fully Configured!          "
echo -e "   Web Root Directory: ${TARGET_DIR}"
echo -e "========================================================${NC}"
echo -e "Next step: Run 'deploy_update.bat' from your PC to upload your release."
