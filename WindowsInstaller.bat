#!/usr/bin/env bash

clear

GREEN='\033[0;32m'
YELLOW='\033[1;33m'
RED='\033[0;31m'
NC='\033[0m'

echo -e "${YELLOW}NotMonk Client Installer ~ Getting Directory${NC}"

GAME_PATH=""

SEARCH_PATHS=(
    "$HOME/.steam/steam"
    "$HOME/.steam/root"
    "$HOME/.local/share/Steam"
    "/run/media/$USER"
    "/mnt"
)

# Search for Gorilla Tag
for STEAM_PATH in "${SEARCH_PATHS[@]}"; do
    if [[ -d "$STEAM_PATH" ]]; then
        FOUND_PATH=$(find "$STEAM_PATH" \
            -type d \
            -path '*/steamapps/common/Gorilla Tag' \
            -print -quit 2>/dev/null)

        if [[ -n "$FOUND_PATH" ]]; then
            GAME_PATH="$FOUND_PATH"
            break
        fi
    fi
done

if [[ -z "$GAME_PATH" ]]; then
    echo -e "${RED}Gorilla Tag directory not found.${NC}"
    echo "Make sure Gorilla Tag is installed through Steam."
    read -rp "Press Enter to exit..."
    exit 1
fi

echo -e "${GREEN}Found Gorilla Tag:${NC}"
echo "$GAME_PATH"

# Temporary download directory
TEMP_DIR=$(mktemp -d)
trap 'rm -rf "$TEMP_DIR"' EXIT

BEPINEX_URL="https://github.com/BepInEx/BepInEx/releases/download/v5.4.23.4/BepInEx_win_x64_5.4.23.4.zip"

PLUGIN_URL="https://github.com/NotMonk1/NotMonk.Client/releases/latest/download/NotMonk.Client.dll"

clear
echo -e "${YELLOW}NotMonk Client Installer ~ [***-------] Downloading BepInEx${NC}"

if command -v curl >/dev/null 2>&1; then
    curl -fL "$BEPINEX_URL" -o "$TEMP_DIR/BepInExTEMP.zip"
elif command -v wget >/dev/null 2>&1; then
    wget -O "$TEMP_DIR/BepInExTEMP.zip" "$BEPINEX_URL"
else
    echo -e "${RED}Neither curl nor wget is installed.${NC}"
    exit 1
fi

if [[ $? -ne 0 ]]; then
    echo -e "${RED}Failed to download BepInEx.${NC}"
    exit 1
fi

clear
echo -e "${YELLOW}NotMonk Client Installer ~ [****------] Extracting BepInEx${NC}"

if ! command -v unzip >/dev/null 2>&1; then
    echo -e "${RED}unzip is not installed.${NC}"
    exit 1
fi

if ! unzip -oq "$TEMP_DIR/BepInExTEMP.zip" -d "$GAME_PATH"; then
    echo -e "${RED}Failed to extract BepInEx.${NC}"
    exit 1
fi

clear
echo -e "${YELLOW}NotMonk Client Installer ~ [*****-----] Creating directories${NC}"

mkdir -p "$GAME_PATH/BepInEx/config"
mkdir -p "$GAME_PATH/BepInEx/plugins"

echo -e "${GREEN}BepInEx Installed!${NC}"

clear
echo -e "${YELLOW}NotMonk Client Installer ~ [*********-] Downloading Menu${NC}"

if command -v curl >/dev/null 2>&1; then
    curl -fL "$PLUGIN_URL" \
        -o "$GAME_PATH/BepInEx/plugins/NotMonk.Client.dll"
elif command -v wget >/dev/null 2>&1; then
    wget -O "$GAME_PATH/BepInEx/plugins/NotMonk.Client.dll" "$PLUGIN_URL"
fi

if [[ $? -ne 0 ]]; then
    echo -e "${RED}Failed to download NotMonk Client.${NC}"
    exit 1
fi

clear
echo ""
echo "NotMonk Client installed successfully!"
echo ""
echo "You may now close this window."
