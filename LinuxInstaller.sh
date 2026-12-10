#!/usr/bin/env bash

clear

GREEN='\033[0;32m'
YELLOW='\033[1;33m'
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

TEMP_DIR=$(mktemp -d)
trap 'rm -rf "$TEMP_DIR"' EXIT

clear
echo -e "${YELLOW}NotMonk Client Installer ~ [***-------] Downloading BepInEx${NC}"

if command -v curl >/dev/null 2>&1; then
    curl -fL "https://github.com/BepInEx/BepInEx/releases/download/v5.4.23.4/BepInEx_win_x64_5.4.23.4.zip" -o "$TEMP_DIR/BepInExTEMP.zip"
elif command -v wget >/dev/null 2>&1; then
    wget -O "$TEMP_DIR/BepInExTEMP.zip" "https://github.com/BepInEx/BepInEx/releases/download/v5.4.23.4/BepInEx_win_x64_5.4.23.4.zip"
else
    echo -e "Neither curl nor wget is installed."
    exit 1
fi

if [[ $? -ne 0 ]]; then
    echo -e "Failed to download BepInEx."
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
    curl -fL "https://github.com/NotMonk1/NotMonk.Client/releases/latest/download/NotMonk.Client.dll" \
        -o "$GAME_PATH/BepInEx/plugins/NotMonk.Client.dll"
elif command -v wget >/dev/null 2>&1; then
    wget -O "$GAME_PATH/BepInEx/plugins/NotMonk.Client.dll" "https://github.com/NotMonk1/NotMonk.Client/releases/latest/download/NotMonk.Client.dll"
fi

if [[ $? -ne 0 ]]; then
    echo -e "Failed to download NotMonk Client."
    exit 1
fi

echo "NotMonk.Client.dll installed successfully!"
echo ""
echo "Please note this does NOT set SteamVR up, this only installs BepInEx and the menu"
echo ""
echo "You may now close this window."
