#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/../.." && pwd)"
VALIDATION_ROOT="$ROOT/build/unity-validation"
PROJECT="$VALIDATION_ROOT/DeepOrbitValidation"
UNITY="${UNITY_EDITOR:-/Applications/Unity/Hub/Editor/6000.6.0f1/Unity.app/Contents/MacOS/Unity}"
LOG="$VALIDATION_ROOT/logs/unity-ghost-ring-lookdev.log"
ASSEMBLY_GLB="$ROOT/build/sculta/ghost_ring_assembly_validation.glb"
PROJECT_GLB="$PROJECT/Assets/ValidationContent/GLB/ghost_ring_assembly_validation.glb"
TETHER_GLB="$ROOT/build/sculta/eva_tether_carabiner.glb"
PROJECT_TETHER_GLB="$PROJECT/Assets/ValidationContent/GLB/eva_tether_carabiner.glb"

if [[ ! -x "$UNITY" ]]; then
  echo "Unity editor not found/executable: $UNITY" >&2
  exit 1
fi
if [[ ! -f "$ASSEMBLY_GLB" ]]; then
  echo "missing generated assembly GLB: $ASSEMBLY_GLB" >&2
  echo "run tools/validate_sculta_assets.sh first" >&2
  exit 1
fi

# Refresh the generated disposable project and authoritative editor scripts. The ghost-ring
# assembly is intentionally copied here rather than added to the shared validation manifest:
# this runner is a reference-01 lookdev diagnostic, not part of the repository-wide asset sweep.
"$ROOT/tools/unity-validation/create_project.sh"
"$ROOT/tools/unity-validation/stage_eva_hands.sh" "$ROOT"
mkdir -p "$VALIDATION_ROOT/logs" "$VALIDATION_ROOT/screenshots" "$(dirname "$PROJECT_GLB")"
cp -f "$ASSEMBLY_GLB" "$PROJECT_GLB"
cp -f "$TETHER_GLB" "$PROJECT_TETHER_GLB"

set +e
"$UNITY" \
  -batchmode \
  -projectPath "$PROJECT" \
  -logFile "$LOG" \
  -executeMethod DeepOrbitValidation.GhostRingLookdevShot.RenderGhostRingLookdev \
  -quit
status=$?
set -e

echo "Unity exit status: $status"
echo "Unity log: $LOG"
echo "Ghost-ring screenshots:"
echo "  $VALIDATION_ROOT/screenshots/ghost_ring_unity_iso.png"
echo "  $VALIDATION_ROOT/screenshots/ghost_ring_unity_hero.png"
echo "  $VALIDATION_ROOT/screenshots/ghost_ring_unity_openarc_close.png"
echo "  $VALIDATION_ROOT/screenshots/ghost_ring_unity_ref01_eva.png"
exit "$status"
