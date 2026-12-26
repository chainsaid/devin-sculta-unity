# Unity Validation & Lookdev Component Refactor 001

Date: 2026-12-26  
Branch: `modeling/ghost-ring` (base `897b574`)

## Goal

Consolidate duplicated GLB loading, camera/batch lifecycle, post-processing/cubemap setup, box-UV projection, material/normal baking, and shell runner logic across the merged Scenes `02`/`03`/`04`/`06`, `GhostRingLookdevShot`, and `EvaHandLookdevShot` without altering scene composition, prop placement, grading, or pinned shared EVA hand behavior.

## New shared components (`377` lines across 5 files)

| File | Lines | Responsibility |
| --- | ---: | --- |
| `tools/unity-validation/Editor/ReferenceShot.cs` | 82 | Unified batch entry (`Run` saves the scene; `RunLookdev` runs standalone previews), camera creation (`CreateCamera`), pose setup (`SetPose`), and pose-restoring `Diagnostic` capture. |
| `tools/unity-validation/Editor/ReferenceLookdev.cs` | 84 | Shared ACES `VolumeProfile` factory (`CreateProfile`), `AddBloom`, `AddFilm` (vignette + thin film grain), and procedural HDR `ReflectionMap` cubemap builder. Scene-specific grading stays in each scene script. |
| `tools/unity-validation/Editor/BoxProjection.cs` | 64 | Per-scene local UV cache keyed by `(Mesh source, float scale)` (fixes cross-scale UV collisions when shared meshes use multiple tiling scales, e.g., cryo pod variants) plus `ApplyWorld` world-space projection for continuous multi-module surfaces. |
| `tools/unity-validation/Editor/ValidationSurface.cs` | 83 | Shared `StableHash01`, `ReadBaseColor`, `MakeLitTextured`, `SetNormalMap`, `MakeLitPbr`, and periodic `BakeNormalMap` (with optional `xInAlpha` for Scene 03 airlock normal unpacking). |
| `tools/unity-validation/run_reference_same_angle.sh` | 64 | Unified same-angle batch runner invoked by thin 74-byte wrappers `run_reference0{2,3,4,6}_same_angle.sh`. Keeps per-scene extra-GLB lists minimal, preserves Scene 04's automatic strict Sculta rebuild, removes stale `eva_flashlight_arm_proxy.glb` on Scene 06, and stages pinned `EVA_REV=09c8e545bb031ec068369f78db53167bef3a6134` last so scene meshes cannot overwrite released hands. |

## Refactored files (`+573 / -2,275` across 12 modified files)

- `tools/unity-validation/Editor/ValidationUtility.cs`: added `LoadPrefab`, `FindExactTransform`, `KeepOnlyBranch`, `HierarchyBounds`, `RenderPng` (with two-pass URP warmup), and optional `enabledOnly` / `keyword` filtering on `TryComputeBounds`.
- `tools/unity-validation/Editor/ReferenceTwoSameAngleShot.cs` (`-353` net-side churn), `ReferenceThreeSameAngleShot.cs` (`-675`), `ReferenceFourSameAngleShot.cs` (`-638`), `ReferenceSixSameAngleShot.cs` (`-542`), `GhostRingLookdevShot.cs` (`-189`), and `EvaHandLookdevShot.cs` (`-107`): migrated onto the shared helpers and removed dead legacy glove/wrist texture generation and styling code in Scenes `03`, `04`, and `06`.
- `tools/unity-validation/run_reference0{2,3,4,6}_same_angle.sh`: replaced duplicated shell scripts with 2-line `exec` wrappers forwarding to `run_reference_same_angle.sh`.
- `tools/unity-validation/README.md`: documented the shared component table and unified runner usage.

Total line change across tracked + new files: **`+573 + 377 - 2,275 = -1,325` net lines**.

## Verification (`build/refactor/compare.py`)

All 7 Unity batch runners exited `0` with **zero C# compiler errors or warnings** (`build/unity-validation/logs/unity*.log`), and `git diff --check` is clean. Decoded RGB pixel comparison against the pre-refactor baseline (`build/refactor/before/`):

| Group | Shots | Max mean abs RGB diff (0–255) | Highest-diff image |
| --- | ---: | ---: | --- |
| `common` | 178 | `0.00659` | `docking_mouth_armor_collar_armor_panel_closeup.png` |
| `reference02` | 5 | `0.00384` | `reference02_test_close_former_main.png` |
| `reference03` | 5 | `0.00140` | `reference03_diag_door_lockers.png` |
| `reference04` | 3 | `0.00002` | `reference04_same_angle.png` |
| `reference06` | 4 | `0.00011` | `reference06_same_angle.png` |
| `eva_hand` | 8 | `0.0000002` | `eva_hand_pair_overview.png` |
| `ghost_ring` | 15 | `0.00053` | `ghost_ring_unity_hero.png` |
| **Total** | **218** | **`0.00659`** | — |

- Common validation report (`build/unity-validation/reports/validation-report.json`, `2026-12-26T06:28:46Z`): `33` assets, `42` scenes (`status=ok`), `178` shots, `57` measurements; zero missing material slots, shaders, or scripts, zero slot mismatches, zero winding failures, and zero axis warnings.
- Pinned hand staging confirmed in `build/refactor/reference0{3,4,6}_same_angle.log` (`Shared EVA hands staged from 09c8e545bb031ec068369f78db53167bef3a6134`) and working-tree staging confirmed in `eva_hand_lookdev.log` and `ghost_ring_lookdev.log`.
- Visually inspected `reference02_same_angle.png`, `reference03_same_angle.png`, `reference04_same_angle.png`, and `reference06_same_angle.png`; framing, materials, lighting, and shared EVA hand placement match pre-refactor outputs.

## Remaining notes / boundaries

- `ValidationRunner.cs` retains its own private `LoadPrefab` helper (`ValidationRunner.cs:268`) and `ValidationProceduralAgingUtility.cs` retains `CreatePlanarUvMesh` for existing consumers; neither was forced into this refactor to keep validation behavior strictly unchanged.
- Scene 04's existing URP additional-light shadow atlas downscaling note (`production/scene04-review-005.md`) and `eva_flashlight_arm_proxy.sculta` source retention remain unchanged.
- No `.sculta` sources were modified in this refactor (no geometry change).
