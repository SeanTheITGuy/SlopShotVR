#!/usr/bin/env bash
# Build the Android APK (ARM64, development build) via Unity batch mode.
# Requires the interactive Unity Editor to be closed.
# Output: $SLOPSHOT_APK (default: <project>/Builds/SlopShotVR.apk)
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
# shellcheck source=common.sh
source "$SCRIPT_DIR/common.sh"

slopshot_check_unity
slopshot_check_no_editor

mkdir -p "$SLOPSHOT_LOG_DIR" "$(dirname "$SLOPSHOT_APK")"
LOG_FILE="$SLOPSHOT_LOG_DIR/build_apk_$(date +%Y%m%d_%H%M%S).log"

echo "Building Android APK with Unity batch mode..."
echo "Output: $SLOPSHOT_APK"
echo "Log: $LOG_FILE"

SLOPSHOT_APK_PATH="$SLOPSHOT_APK" "$SLOPSHOT_UNITY" -batchmode -quit \
    -projectPath "$SLOPSHOT_ROOT" \
    -executeMethod SlopShotVR.Editor.ApkBuilder.BuildAndroidApk \
    -logFile "$LOG_FILE"

if grep -q "error CS" "$LOG_FILE"; then
    echo "ERROR: C# compilation errors found in $LOG_FILE" >&2
    grep -n "error CS" "$LOG_FILE" >&2 || true
    exit 1
fi

if [[ ! -f "$SLOPSHOT_APK" ]]; then
    echo "ERROR: Build finished but APK not found at $SLOPSHOT_APK" >&2
    echo "Check the build log: $LOG_FILE" >&2
    exit 1
fi

echo "APK built successfully: $SLOPSHOT_APK"
ls -lh "$SLOPSHOT_APK"
