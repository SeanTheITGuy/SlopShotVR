#!/usr/bin/env bash
# Launch an ARM64 Android emulator and install the ARM64 APK, then
# launch the app. Smoke test only: no OpenXR runtime, so no
# head/controller tracking or trigger input.
#
# Unity 6.7 removed x86_64 Android builds, so the x86_64 AVD
# (Medium_Phone) cannot run this APK. Use an ARM64 AVD instead, e.g.:
#   sdkmanager "system-images;android-37.0;google_apis_playstore;arm64-v8a"
#   avdmanager create avd -n SlopShotVR_ARM64 \
#       -k "system-images;android-37.0;google_apis_playstore;arm64-v8a" \
#       --device medium_phone
# Then: SLOPSHOT_AVD=SlopShotVR_ARM64 Tools/run_emulator.sh
#
# Usage: Tools/run_emulator.sh [path-to-apk]
#   Defaults to $SLOPSHOT_APK (Builds/SlopShotVR.apk).
# The emulator runs in the background; this script waits for boot,
# installs, launches, and exits. Use Tools/get_logs.sh to watch logs.
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
# shellcheck source=common.sh
source "$SCRIPT_DIR/common.sh"

APK="${1:-$SLOPSHOT_APK}"

slopshot_check_adb

if [[ ! -f "$APK" ]]; then
    echo "ERROR: APK not found: $APK" >&2
    echo "Build it first with Tools/build_emulator_apk.sh" >&2
    exit 1
fi

if [[ ! -x "$SLOPSHOT_EMULATOR" ]]; then
    echo "ERROR: Emulator binary not found or not executable: $SLOPSHOT_EMULATOR" >&2
    echo "Set SLOPSHOT_EMULATOR to the correct path and retry." >&2
    exit 1
fi

if "$SLOPSHOT_ADB" devices 2>/dev/null | grep -q "emulator-"; then
    echo "An emulator instance is already running."
else
    echo "Starting emulator '$SLOPSHOT_AVD' (background)..."
    nohup "$SLOPSHOT_EMULATOR" -avd "$SLOPSHOT_AVD" -no-snapshot-save \
        >"$SLOPSHOT_LOG_DIR/emulator_$(date +%Y%m%d_%H%M%S).log" 2>&1 &
    echo "Waiting for emulator boot..."
    "$SLOPSHOT_ADB" wait-for-device
    until [[ "$("$SLOPSHOT_ADB" shell getprop sys.boot_completed 2>/dev/null | tr -d '\r')" == "1" ]]; do
        sleep 2
    done
fi

echo "Installing $APK ..."
"$SLOPSHOT_ADB" install -r "$APK"

echo "Launching $SLOPSHOT_PACKAGE ..."
"$SLOPSHOT_ADB" shell monkey -p "$SLOPSHOT_PACKAGE" -c android.intent.category.LAUNCHER 1 >/dev/null
echo "Launched. Watch runtime logs with: Tools/get_logs.sh"
