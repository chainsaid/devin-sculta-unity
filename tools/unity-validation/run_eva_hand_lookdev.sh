#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/../.." && pwd)"
VALIDATION_ROOT="$ROOT/build/unity-validation"
PROJECT="$VALIDATION_ROOT/DeepOrbitValidation"
UNITY="${UNITY_EDITOR:-/Applications/Unity/Hub/Editor/6000.6.0f1/Unity.app/Contents/MacOS/Unity}"
LOG="$VALIDATION_ROOT/logs/unity-eva-hand-lookdev.log"
LEFT_GLB="$ROOT/build/sculta/eva_gloved_hand_left.glb"
RIGHT_GLB="$ROOT/build/sculta/eva_gloved_hand_right.glb"
DEST_DIR="$PROJECT/Assets/ValidationContent/GLB"

if [[ ! -x "$UNITY" ]]; then
  echo "Unity editor not found/executable: $UNITY" >&2
  exit 1
fi
for glb in "$LEFT_GLB" "$RIGHT_GLB"; do
  if [[ ! -f "$glb" ]]; then
    echo "missing generated shared hand GLB: $glb" >&2
    echo "run tools/validate_sculta_assets.sh first" >&2
    exit 1
  fi
done

# Refresh the disposable project and authoritative editor scripts without touching
# create_project.sh or the repository-wide ValidationRunner manifest.
"$ROOT/tools/unity-validation/create_project.sh"
mkdir -p "$VALIDATION_ROOT/logs" "$VALIDATION_ROOT/screenshots" "$DEST_DIR"
cp -f "$LEFT_GLB" "$DEST_DIR/eva_gloved_hand_left.glb"
cp -f "$RIGHT_GLB" "$DEST_DIR/eva_gloved_hand_right.glb"

set +e
"$UNITY" \
  -batchmode \
  -projectPath "$PROJECT" \
  -logFile "$LOG" \
  -executeMethod DeepOrbitValidation.EvaHandLookdevShot.RenderEvaHandLookdev \
  -quit
status=$?
set -e

echo "Unity exit status: $status"
echo "Unity log: $LOG"
echo "EVA hand screenshots:"
echo "  $VALIDATION_ROOT/screenshots/eva_hand_left_dorsal_3q.png"
echo "  $VALIDATION_ROOT/screenshots/eva_hand_left_palmar_3q.png"
echo "  $VALIDATION_ROOT/screenshots/eva_hand_left_wrist_macro.png"
echo "  $VALIDATION_ROOT/screenshots/eva_hand_left_side_profile.png"
echo "  $VALIDATION_ROOT/screenshots/eva_hand_right_tool_3q.png"
echo "  $VALIDATION_ROOT/screenshots/eva_hand_pair_overview.png"
echo "  $VALIDATION_ROOT/screenshots/eva_hand_left_contact.png"
echo "  $VALIDATION_ROOT/screenshots/eva_hand_right_contact.png"
exit "$status"
