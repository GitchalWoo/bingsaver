#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"

mkdir -p "${HOME}/.local/bin"
mkdir -p "${HOME}/.config/autostart"

cp "${SCRIPT_DIR}/bing-wallpaper.sh" "${HOME}/.local/bin/bing-wallpaper.sh"
chmod +x "${HOME}/.local/bin/bing-wallpaper.sh"

cp "${SCRIPT_DIR}/bing-wallpaper.desktop" "${HOME}/.config/autostart/bing-wallpaper.desktop"

echo "Installed to ~/.local/bin/bing-wallpaper.sh"
echo "Autostart entry added to ~/.config/autostart/"
