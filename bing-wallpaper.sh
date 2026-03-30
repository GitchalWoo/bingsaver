#!/usr/bin/env bash
set -euo pipefail

DRY_RUN=false
if [[ "${1:-}" == "--dry-run" ]]; then
    DRY_RUN=true
fi

WALLPAPER_DIR="${HOME}/.local/share/bing-wallpaper"
WALLPAPER_PATH="${WALLPAPER_DIR}/wallpaper.jpg"
LAST_UPDATE_FILE="${WALLPAPER_DIR}/.last_update"
BING_API="https://www.bing.com/HPImageArchive.aspx?format=js&idx=0&n=1&mkt=en-US"

mkdir -p "${WALLPAPER_DIR}"

today=$(date +%Y-%m-%d)
if [[ -f "${LAST_UPDATE_FILE}" ]] && [[ "$(cat "${LAST_UPDATE_FILE}")" == "${today}" ]]; then
    exit 0
fi

if ! ping -c 1 -W 3 8.8.8.8 &>/dev/null; then
    echo "No internet connection" >&2
    exit 1
fi

image_url=$(curl -sf "${BING_API}" | python3 -c "import sys,json; print('https://www.bing.com' + json.load(sys.stdin)['images'][0]['url'])")

if ${DRY_RUN}; then
    echo "${image_url}"
    exit 0
fi

curl -sf -o "${WALLPAPER_PATH}" "${image_url}"

desktop_env="${XDG_CURRENT_DESKTOP:-}"

case "${desktop_env,,}" in
    *gnome*|*unity*|*budgie*|*pantheon*)
        gsettings set org.gnome.desktop.background picture-uri "file://${WALLPAPER_PATH}"
        gsettings set org.gnome.desktop.background picture-uri-dark "file://${WALLPAPER_PATH}"
        gsettings set org.gnome.desktop.background picture-options 'zoom'
        ;;
    *kde*|*plasma*)
        qdbus org.kde.plasmashell /PlasmaShell org.kde.PlasmaShell.evaluateScript "
            var allDesktops = desktops();
            for (var i = 0; i < allDesktops.length; i++) {
                var d = allDesktops[i];
                d.wallpaperPlugin = 'org.kde.image';
                d.currentConfigGroup = ['Wallpaper','org.kde.image','General'];
                d.writeConfig('Image','file://${WALLPAPER_PATH}');
            }
        "
        ;;
    *xfce*)
        xfconf-query -c xfce4-desktop -p /backdrop/screen0/monitorVirtual1/workspace0/last-image -s "${WALLPAPER_PATH}" 2>/dev/null ||
        xfconf-query -c xfce4-desktop -p /backdrop/screen0/monitor0/workspace0/last-image -s "${WALLPAPER_PATH}"
        ;;
    *cinnamon*)
        gsettings set org.cinnamon.desktop.background picture-uri "file://${WALLPAPER_PATH}"
        ;;
    *mate*)
        gsettings set org.mate.background picture-filename "${WALLPAPER_PATH}"
        ;;
    *sway*|*hyprland*|*wlroots*)
        swaymsg output '*' bg "${WALLPAPER_PATH}" fill 2>/dev/null || true
        ;;
    *)
        if command -v feh &>/dev/null; then
            feh --bg-fill "${WALLPAPER_PATH}"
        elif command -v nitrogen &>/dev/null; then
            nitrogen --set-zoom-fill "${WALLPAPER_PATH}"
        else
            echo "Unsupported desktop: ${desktop_env}. Install feh as fallback." >&2
            exit 1
        fi
        ;;
esac

echo "${today}" > "${LAST_UPDATE_FILE}"
echo "Wallpaper updated for ${today}"
