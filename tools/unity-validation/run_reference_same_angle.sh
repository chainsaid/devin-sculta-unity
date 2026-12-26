#!/usr/bin/env bash
# Shared batch runner. Per-scene lists contain only meshes outside create_project.sh.
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/../.." && pwd)"
TOOLS="$ROOT/tools/unity-validation"
VALIDATION_ROOT="$ROOT/build/unity-validation"
PROJECT="$VALIDATION_ROOT/DeepOrbitValidation"
GLB="$PROJECT/Assets/ValidationContent/GLB"
UNITY="${UNITY_EDITOR:-/Applications/Unity/Hub/Editor/6000.6.0f1/Unity.app/Contents/MacOS/Unity}"
EVA_REV=09c8e545bb031ec068369f78db53167bef3a6134

scene="${1:-}"
case "$scene" in
  02) word=Two ;;
  03) word=Three
      meshes=(crew_airlock_vestibule_bay crew_locker_bank crew_viewport_bay_frame crew_zero_g_props_kit) ;;
  04) word=Four
      meshes=(avionics_bay_bulkhead machinery_shaft_spool_deck machinery_shaft_abyss_ring
              machinery_shaft_service_wall scene04_floating_hardware) ;;
  06) word=Six
      meshes=(cryo_archive_pod cryo_archive_bay cryo_archive_endwall tactical_flashlight cryo_umbilical_plugs) ;;
  *) echo "Usage: $0 {02|03|04|06}" >&2; exit 2 ;;
esac
if [[ ! -x "$UNITY" ]]; then
  echo "Unity editor not found/executable: $UNITY" >&2
  exit 1
fi

# Preserve the data-core runner's automatic rebuild.
if [[ "$scene" == 04 ]]; then
  "$ROOT/tools/validate_sculta_assets.sh"
fi
"$TOOLS/create_project.sh"
if [[ "$scene" != 02 ]]; then
  if [[ "$scene" == 06 ]]; then
    rm -f "$GLB/eva_flashlight_arm_proxy.glb"
  fi
  for name in "${meshes[@]}"; do
    src="$ROOT/build/sculta/$name.glb"
    if [[ ! -f "$src" ]]; then
      echo "Missing $src. Run tools/validate_sculta_assets.sh first." >&2
      exit 1
    fi
    if ! cmp -s "$src" "$GLB/$name.glb"; then
      cp -p "$src" "$GLB/$name.glb"
    fi
  done
  # Stage last so a scene cannot replace the released hand meshes or editor files.
  git -C "$ROOT" show "${EVA_REV}:tools/unity-validation/stage_eva_hands.sh" | bash -s -- "$ROOT" "$EVA_REV"
fi

log="$VALIDATION_ROOT/logs/unity-reference${scene}-same-angle.log"
result=0
"$UNITY" -batchmode -projectPath "$PROJECT" -logFile "$log" \
  -executeMethod "DeepOrbitValidation.Reference${word}SameAngleShot.RenderReference${word}SameAngle" \
  -quit || result=$?
echo "Unity exit status: $result"
echo "Unity log: $log"
echo "Same-angle screenshot: $VALIDATION_ROOT/screenshots/reference${scene}_same_angle.png"
if [[ "$scene" == 04 ]]; then
  echo "Cartridge detail: $VALIDATION_ROOT/screenshots/reference04_detail_cartridge.png"
  echo "Overview screenshot: $VALIDATION_ROOT/screenshots/reference04_overview.png"
fi
exit "$result"
