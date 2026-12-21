#!/usr/bin/env bash
# Shared configuration for SlopShotVR toolchain scripts.
# Source this file from the other scripts; do not run it directly.

# Project root = parent of this script's directory.
SLOPSHOT_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
SLOPSHOT_UNITY="${SLOPSHOT_UNITY:-/home/smurphy/Unity/Hub/Editor/6000.7.1f1/Editor/Unity}"
SLOPSHOT_ADB="${SLOPSHOT_ADB:-/home/smurphy/Android/Sdk/platform-tools/adb}"
SLOPSHOT_APK="${SLOPSHOT_APK:-$SLOPSHOT_ROOT/Builds/SlopShotVR.apk}"
SLOPSHOT_EMULATOR_APK="${SLOPSHOT_EMULATOR_APK:-$SLOPSHOT_ROOT/Builds/SlopShotVR-Emulator.apk}"
SLOPSHOT_LOG_DIR="${SLOPSHOT_LOG_DIR:-$SLOPSHOT_ROOT/Logs}"
SLOPSHOT_PACKAGE="${SLOPSHOT_PACKAGE:-com.DefaultCompany.VRTemplate}"
SLOPSHOT_EMULATOR="${SLOPSHOT_EMULATOR:-/home/smurphy/Android/Sdk/emulator/emulator}"
SLOPSHOT_AVD="${SLOPSHOT_AVD:-Medium_Phone}"

# Refuse to run batch mode while an interactive Unity Editor has this
# project open (AGENTS.md: never run a second Editor instance).
slopshot_check_no_editor() {
    if pgrep -f "Unity.*-projectPath $SLOPSHOT_ROOT" >/dev/null 2>&1 \
        || pgrep -f "Unity -createproject $SLOPSHOT_ROOT" >/dev/null 2>&1; then
        echo "ERROR: A Unity Editor instance appears to be open for this project." >&2
        echo "Close the Editor before running batch-mode commands." >&2
        exit 1
    fi
}

slopshot_check_unity() {
    if [[ ! -x "$SLOPSHOT_UNITY" ]]; then
        echo "ERROR: Unity executable not found or not executable: $SLOPSHOT_UNITY" >&2
        echo "Set SLOPSHOT_UNITY to the correct path and retry." >&2
        exit 1
    fi
}

slopshot_check_adb() {
    if [[ ! -x "$SLOPSHOT_ADB" ]]; then
        echo "ERROR: ADB not found or not executable: $SLOPSHOT_ADB" >&2
        echo "Set SLOPSHOT_ADB to the correct path and retry." >&2
        exit 1
    fi
    if ! "$SLOPSHOT_ADB" get-state 2>/dev/null | grep -q '^device$'; then
        echo "ERROR: No authorized Android device connected (adb get-state did not return 'device')." >&2
        "$SLOPSHOT_ADB" devices >&2 || true
        exit 1
    fi
}
