#!/usr/bin/env bash
# Generate (or regenerate) the SlopShotVR shooting-gallery scene via
# Unity batch mode. Requires the interactive Unity Editor to be closed.
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
# shellcheck source=common.sh
source "$SCRIPT_DIR/common.sh"

slopshot_check_unity
slopshot_check_no_editor

mkdir -p "$SLOPSHOT_LOG_DIR"
LOG_FILE="$SLOPSHOT_LOG_DIR/generate_scene_$(date +%Y%m%d_%H%M%S).log"

echo "Generating scene with Unity batch mode..."
echo "Log: $LOG_FILE"

"$SLOPSHOT_UNITY" -batchmode -quit -projectPath "$SLOPSHOT_ROOT" \
    -executeMethod SlopShotVR.Editor.SceneGenerator.GenerateScene \
    -logFile "$LOG_FILE"

if grep -q "error CS" "$LOG_FILE"; then
    echo "ERROR: C# compilation errors found in $LOG_FILE" >&2
    grep -n "error CS" "$LOG_FILE" >&2 || true
    exit 1
fi

echo "Scene generation complete. Log: $LOG_FILE"
