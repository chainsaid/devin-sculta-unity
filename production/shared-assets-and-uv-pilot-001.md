# Shared EVA Assets, Semantic Material Profiles & Native UV Pilot (001)

Date: 2026-12-26
Status: Verified locally in working tree (uncommitted per user instruction; no commit/push performed).

## Scope & Safety Boundaries

- External modeling remains **Sculta-only** (`sculta 0.4.7`, no Blender).
- Downstream preview/lookdev remains **Unity `6000.6.0f1`** + glTFast `6.22.0` + URP `17.6.0`.
- **Untouched pinned files** (`EVA_REV=09c8e545bb031ec068369f78db53167bef3a6134`): `SharedEvaHands.cs`, `EvaHandMaterials.cs`, `EvaSuitMaps.cs`, `ValidationMapMath.cs`, `eva_gloved_hand_left.sculta`, `eva_gloved_hand_right.sculta`, `ValidationRunner.cs`, `ValidationScenes.cs`.
- **Explicit source retention**:
  - `assets/sculta/pilot_station_crew.sculta` is retained because it remains part of the 33-asset common validation manifest (`validation-report.json`).
  - `assets/sculta/eva_flashlight_arm_proxy.sculta` is retained for provenance/history (no longer staged by `run_reference_same_angle.sh 06`).

## 1. Four New Shared Sculta Assets (`67 -> 71` masters)

All new `.sculta` sources carry native `unwrap(angle=45, margin=0.01)` UV0 + tangents, pass strict Sculta topology checks (`WT=ok`, `NM=0`), and use canonical units/origins matching the existing shared EVA hand suite (`(sx, sy, sz) -> Unity (-sx, sz, -sy)`):

| Asset | Key geometry / pose | Strict check | UV0 / Tangents (`audit_sculta_materials.py`) | Notes |
| --- | --- | --- | --- | --- |
| `assets/sculta/eva_gloved_hand_open_right.sculta` | Right hand (`side=+1`), relaxed open zero-G reaching pose | `WT=ok NM=0`, 0 floating/grazing/thin warnings | `81/81` UV0, `81/81` tangents (`13` slots) | Same wrist origin & 13-material palette as `eva_gloved_hand_right.sculta` |
| `assets/sculta/eva_gloved_hand_grip_right.sculta` | Right hand (`side=+1`), closed 4-finger power-grip (`r=0.021 m` cylinder at Sculta `(0, -0.140, -0.026)`) | `WT=ok NM=0`, 0 floating/grazing/thin warnings | `81/81` UV0, `81/81` tangents (`13` slots) | True mirrored counterpart of `eva_gloved_hand_left.sculta` (`SharedEvaHands.LeftRailCenter`) |
| `assets/sculta/eva_tether_carabiner.sculta` | Forged D-carabiner wrapping `r=0.022 m` safety rail, spring gate, locking sleeve, ferrule & `3.65 m` braided cord (`r=0.0095 m`) with 12 orange sleeves | `WT=ok NM=0`, 0 floating/grazing warnings | `23/23` UV0, `23/23` tangents (`9` slots) | 1 benign `THIN_WALL: tether_cord_ivory wall_proxy=0.0025 < 0.0050` (expected heuristic for slender 19 mm cable) |
| `assets/sculta/eva_datapad.sculta` | `0.162×0.020×0.224 m` rugged tablet, bumpers, hex fasteners, amber/green LEDs, bottom tether ring, front screen (`-Y` -> Unity `+Z`) | `WT=ok NM=0`, 0 floating/grazing/thin warnings | `16/16` UV0, `16/16` tangents (`13` slots) | Procedural upright amber Ghost-Ring orbital schematic UI applied in Unity (`SharedEvaTools.MountDatapad`) |

## 2. Native Sculta UV Pilot (`gf731_hull_shoulder_module.sculta`)

- Added `| unwrap(angle=45, margin=0.01)` to 17 curved shell, panel, and identity-band hero parts (`WT=ok NM=0`, 0 floating/grazing/thin warnings).
- Audit counts: `17/24` primitives carry native `TEXCOORD_0` and `TANGENT` (`11` material slots).
- **Important lookdev finding (fixed in polish pass)**: Pairing `unwrap(angle=45)` islands with a weathering texture that bakes rectangular sub-panel borders and rivets (`CreateHullArmorWeatheringSet`) caused mismatched seam orientations across curved plates. Switching `SemanticMaterialClass.PaintedMetal` in `SemanticMaterialProfiles.cs` to a **seamless non-paneled weathered paint map** (`ValidationMaterials.CreateWeatheredPaintAlbedo` + `CreateWeatheredNormal`) resolved the artifact completely, letting real Sculta plate bevels and fasteners drive structural seams.

## 3. Reusable Unity Validation Modules

- `tools/unity-validation/Editor/SemanticMaterialProfiles.cs` — explicit `(assetKey, materialName)` slot registry across 9 semantic classes (`PaintedMetal`, `BareMetal`, `AnodizedMetal`, `PolymerRubber`, `Fabric`, `Glass`, `Foil`, `Insulation`, `EmissiveIndicator`) plus `Unclassified`. Preserves native Sculta UVs with `BoxProjection` fallback and never mutates imported GLB materials.
- `tools/unity-validation/Editor/SharedEvaTools.cs` — fixed `CS0104` `System.Object`/`UnityEngine.Object` ambiguity and extended with:
  - `MountHandPose(...)` (binds at identity with `EvaHandMaterials`, optional grip offset)
  - `MountRailTether(...)` (applies `SemanticMaterialProfiles` to `eva_tether_carabiner`)
  - `MountDatapad(...)` (applies `SemanticMaterialProfiles` + remaps front screen UVs for upright amber double-ring orbital schematic)
- `tools/unity-validation/Editor/SharedPropsLookdevShot.cs` + `tools/unity-validation/run_shared_props_lookdev.sh` — standalone 5-shot lookdev harness (`shared_props_{hand_open_right,hand_grip_right,tether_carabiner,datapad,semantic_uv_pilot}.png`).

## 4. Cross-Scene Integration

- **Scene 01 (`GhostRingLookdevShot.cs` + `run_ghost_ring_lookdev.sh`)**: Clipped `eva_tether_carabiner` onto the open yellow rail span to the left of the gloved hand (`local x=0.76f, y=1.05f, z=0.615f`, between posts at `0.55` and `1.10`) pitched `44°` down around the rail axis so the tether trails cleanly off the bottom-left frame edge instead of terminating in mid-air across the station ring. Only `ghost_ring_unity_ref01_eva.png` is affected; grip error remains `0 m`.
- **Scene 02 (`ReferenceTwoSameAngleShot.cs` + `run_reference_same_angle.sh`)**: Replaced the viewer-right tool-grip hand with `eva_gloved_hand_grip_right` (`SharedEvaHands.LeftRailCenter`), giving symmetrical closed 4-finger power grips on both flight sticks while keeping dynamic `bounds.center.x` separation (`viewerLeft = right_column_grip`, `viewerRight = left_column_grip`).
- **Scene 03 (`ReferenceThreeSameAngleShot.cs` + `run_reference_same_angle.sh`)**: Replaced the extended-index right hand with `eva_gloved_hand_open_right` reaching naturally toward the floating family photograph.

## 5. Verification Summary

- **Sculta logs**: Checked all `170` logs under `build/sculta/*.log` — zero `WT=(bad|fail)`, zero `NM=[1-9]`, zero `^ERROR:`. All 5 new/updated GLBs present and fresh under `build/sculta/`.
- **Python test suite**: `46` tests ran, `OK (skipped=9 without Embree)`.
- **Unity `6000.6.0f1` serial renders** (`shared_props`, `02`, `03`, `ghost_ring`, plus polish reruns of `shared_props` and `ghost_ring`):
  - All runners exited `0`.
  - **0** `error CS`, **0** `warning CS`, **0** `Exception`, **0** `Shader error`, **0** `Reduced additional` URP shadow-atlas warnings across all four logs.
  - **`SemanticMaterialProfiles` logs (0 unclassified slots)**:
    - `eva_tether_carabiner`: `classified=23 unclassified=0 variants=9 authoredUvPreserved=23 boxUvFallback=0`
    - `eva_datapad`: `classified=35 unclassified=0 variants=13 authoredUvPreserved=35 boxUvFallback=0`
    - `gf731_hull_shoulder_module`: `classified=64 unclassified=0 variants=11 authoredUvPreserved=17 boxUvFallback=47`
  - **Scene 01 platform grip error**: `0 m`.
  - **Scene 02 hands mounted**: `viewerLeft node=right_column_grip grip=(-0.348,1,-0.26) wrist=(-0.3955,0.953,-0.3895) | viewerRight node=left_column_grip grip=(0.348,1,-0.26) wrist=(0.3961,0.9548,-0.3902)`.
  - **`compare.py ghost_ring` vs `build/refactor/before/`**: 14 non-EVA shots `0` to `0.00058/255`; only `ghost_ring_unity_ref01_eva.png` changed (`0.29911/255`, expected from new rail carabiner + tether).
- **Visual inspection**: Inspected all 10 rendered PNGs (`shared_props_*`, `reference02_same_angle`, `reference02_diag_hands_controls`, `reference03_same_angle`, `reference03_diag_glove_closeup`, `ghost_ring_unity_ref01_eva`) plus both polished reruns (`shared_props_semantic_uv_pilot`, `ghost_ring_unity_ref01_eva`).
  - Minor non-blocking note: on `shared_props_datapad.png`, the inner corner bumper tabs slightly overlap the far corners of the amber screen margin without covering the orbital ring schematic or status bars.
