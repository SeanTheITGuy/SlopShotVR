#!/usr/bin/env bash
# Retrieve Unity runtime logs from the connected headset.
# Usage: Tools/get_logs.sh [seconds] [output-file]
#   seconds     - how long to capture (default: 30)
#   output-file - where to save the log (default: Logs/device_<timestamp>.log)
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
# shellcheck source=common.sh
source "$SCRIPT_DIR/common.sh"

DURATION="${1:-30}"
OUT_FILE="${2:-$SLOPSHOT_LOG_DIR/device_$(date +%Y%m%d_%H%M%S).log}"

slopshot_check_adb

mkdir -p "$(dirname "$OUT_FILE")"

echo "Capturing logcat for $DURATION seconds from $SLOPSHOT_PACKAGE ..."
echo "Output: $OUT_FILE"

# Clear the buffer first so the capture only contains fresh output.
"$SLOPSHOT_ADB" logcat -c || true
timeout "$DURATION" "$SLOPSHOT_ADB" logcat -v brief \
    "Unity:*" "AndroidRuntime:*" "*:S" > "$OUT_FILE" || true

echo "Log saved to $OUT_FILE"
wc -l "$OUT_FILE"
