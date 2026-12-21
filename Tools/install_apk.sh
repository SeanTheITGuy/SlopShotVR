#!/usr/bin/env bash
# Install the SlopShotVR APK on the connected headset via ADB.
# Usage: Tools/install_apk.sh [path-to-apk]
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
# shellcheck source=common.sh
source "$SCRIPT_DIR/common.sh"

APK="${1:-$SLOPSHOT_APK}"

slopshot_check_adb

if [[ ! -f "$APK" ]]; then
    echo "ERROR: APK not found: $APK" >&2
    echo "Build it first with Tools/build_apk.sh" >&2
    exit 1
fi

echo "Installing $APK ..."
"$SLOPSHOT_ADB" install -r "$APK"
echo "Install complete."
