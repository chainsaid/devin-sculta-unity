#!/usr/bin/env bash
set -euo pipefail

# Creates or refreshes the disposable Unity validation project under build/.
# The generated project, Library, copied GLBs, screenshots and reports are not committed.

ROOT="$(cd "$(dirname "$0")/../.." && pwd)"
VALIDATION_ROOT="$ROOT/build/unity-validation"
PROJECT="$VALIDATION_ROOT/DeepOrbitValidation"
TEMPLATE="$HOME/Library/Application Support/UnityHub/Templates/com.unity.template.get-started-4.0.1.tgz"
CLEAN=0

for arg in "$@"; do
  case "$arg" in
    --clean) CLEAN=1 ;;
    *) echo "unknown argument: $arg" >&2; exit 2 ;;
  esac
done

mkdir -p "$VALIDATION_ROOT"

if [[ -d "$PROJECT" && "$CLEAN" == 1 ]]; then
  if [[ ! -f "$PROJECT/.deep-orbit-validation-generated" ]]; then
    echo "refusing to remove $PROJECT: generated-project marker is missing" >&2
    exit 1
  fi
  rm -rf "$PROJECT"
fi

mkdir -p \
  "$PROJECT/Assets/Editor" \
  "$PROJECT/Assets/ValidationContent/GLB" \
  "$PROJECT/Assets/ValidationScenes" \
  "$PROJECT/Packages" \
  "$PROJECT/ProjectSettings" \
  "$VALIDATION_ROOT/screenshots" \
  "$VALIDATION_ROOT/reports" \
  "$VALIDATION_ROOT/logs"

cp -f "$ROOT/tools/unity-validation/Editor/"*.cs "$PROJECT/Assets/Editor/"
cp -f "$ROOT/tools/unity-validation/packages.manifest.json" "$PROJECT/Packages/manifest.json"

cat > "$PROJECT/ProjectSettings/ProjectVersion.txt" <<'EOF'
m_EditorVersion: 6000.6.0f1
EOF

python3 - "$ROOT" "$PROJECT" "$TEMPLATE" <<'PY'
import hashlib
import importlib.util
import json
import os
import shutil
import sys
import tarfile
from pathlib import Path

root = Path(sys.argv[1])
project = Path(sys.argv[2])
template = Path(sys.argv[3]).expanduser()

# Extract only the small URP/project-settings subset of the local Unity Hub template.
# This keeps the disposable project on the exact Unity 6000.6 URP serialization version
# without importing the template's tutorial content or committing template material.
if template.exists():
    wanted_assets = {
        "Assets/SourceFiles.meta",
        "Assets/SourceFiles/Settings.meta",
        "Assets/SourceFiles/Settings/PC_RPAsset.asset",
        "Assets/SourceFiles/Settings/PC_RPAsset.asset.meta",
        "Assets/SourceFiles/Settings/PC_Renderer.asset",
        "Assets/SourceFiles/Settings/PC_Renderer.asset.meta",
        "Assets/SourceFiles/Settings/UniversalRenderPipelineGlobalSettings.asset",
        "Assets/SourceFiles/Settings/UniversalRenderPipelineGlobalSettings.asset.meta",
    }
    prefix = "package/ProjectData~/"
    with tarfile.open(template, "r:gz") as tf:
        for member in tf.getmembers():
            if not member.isfile() or not member.name.startswith(prefix):
                continue
            rel = member.name[len(prefix):]
            take = rel in wanted_assets or (rel.startswith("ProjectSettings/") and not rel.endswith("/"))
            if not take:
                continue
            data = tf.extractfile(member).read()
            if rel == "Assets/SourceFiles/Settings/PC_RPAsset.asset":
                # The template's default volume profile contains editor-test components.
                # Validation uses lighting/exposure controlled directly by the runner.
                text = data.decode("utf-8")
                text = text.replace(
                    "m_VolumeProfile: {fileID: 11400000, guid: 10fc4df2da32a41aaa32d77bc913491c, type: 2}",
                    "m_VolumeProfile: {fileID: 0}",
                )
                data = text.encode("utf-8")
            out = project / rel
            out.parent.mkdir(parents=True, exist_ok=True)
            out.write_bytes(data)
else:
    print(f"warning: Unity Hub template not found at {template}; using Unity-generated settings", file=sys.stderr)

# Copy the authoritative generated GLB artifacts into the disposable project and
# write a small manifest consumed by the editor validation runner.
inspector_path = root / "tools" / "inspect_sculta_glb.py"
spec = importlib.util.spec_from_file_location("inspect_sculta_glb", inspector_path)
inspector = importlib.util.module_from_spec(spec)
spec.loader.exec_module(inspector)

asset_names = [
    "unity_calibration_assembly",
    "tiling_validation_assembly",
    "airlock_corridor_module",
    "airlock_corridor_plain_variant",
    "airlock_corridor_damaged_variant",
    "airlock_corridor_connection_trim",
    "airlock_door_corridor_adapter",
    "tunnel_corridor_transition_adapter",
    "airlock_pressure_door",
    "eva_service_platform",
    "docking_tunnel_midsection",
    "docking_tunnel_ring",
    "docking_mouth_armor_collar",
    "docking_tunnel_far_end_gate",
    "docking_tunnel_service_dressing",
    "docking_gate_downstream_bay",
    "gf731_hull_service_wall",
    "hull_breach_fragment_kit",
    "hull_breach_noncircular_variant",
    "hull_breach_tear_presets",
    "gf731_wayfinding_kit",
    "gf731_curved_wayfinding_variant",
    "cryo_pod",
    "data_core_rack",
    "data_core_lock_variants",
    "recovery_drone",
    "eva_tether_winch",
    "cargo_canister",
    "drone_workbench_kit",
    "ghost_ring_exterior_segment",
    "cockpit_console_canopy",
    "cockpit_canopy_service_kit",
    "pilot_station_crew",
]

entries = []
missing = []
for name in asset_names:
    source = root / "build" / "sculta" / f"{name}.glb"
    if not source.exists():
        missing.append(str(source))
        continue
    dest = project / "Assets" / "ValidationContent" / "GLB" / f"{name}.glb"
    shutil.copy2(source, dest)
    info = inspector.inspect(source)
    gltf_json, _binary = inspector.read_glb(source)
    scene_roots = len(gltf_json.get("scenes", [{}])[gltf_json.get("scene", 0)].get("nodes", []))
    entries.append({
        "name": name,
        "source_path": os.path.relpath(source, root),
        "project_asset_path": "Assets/ValidationContent/GLB/" + name + ".glb",
        "bytes": source.stat().st_size,
        "sha256": hashlib.sha256(source.read_bytes()).hexdigest(),
        "gltf_size_x": info["size"][0],
        "gltf_size_y": info["size"][1],
        "gltf_size_z": info["size"][2],
        "gltf_nodes": info["nodes"],
        "gltf_scene_roots": scene_roots,
        "gltf_mesh_nodes": info["mesh_nodes"],
        "gltf_mesh_definitions": info["mesh_definitions"],
        "gltf_primitives": info["primitive_nodes"],
        "gltf_materials": info["materials"],
    })

if missing:
    raise SystemExit("missing required GLB inputs:\n" + "\n".join(missing))

manifest = {"assets": entries}
(project / "validation_assets.json").write_text(json.dumps(manifest, indent=2), encoding="utf-8")
PY

touch "$PROJECT/.deep-orbit-validation-generated"

echo "Unity validation project ready: $PROJECT"
