# Unity shared-resource consolidation (`unity-refactor-002`)

Date: 2026-12-26

## Scope and architecture

Completed the remaining Unity validation shared-resource refactoring after `e1c0d14` (`scene02-refactor-001.md`): unified glTFast/URP material property binding, transparent material builders, URP setup, procedural PBR material-class maps, volumetric beam/shaft/haze utilities, and the tactical flashlight mount helper, and eliminated URP additional-light shadow-atlas reduction warnings across Scenes `03` and `04` so all four reference scenes (`02`, `03`, `04`, `06`) run at full shadow-atlas resolution.

Untouched by design:
- Pinned EVA hand kit files staged from `09c8e545bb031ec068369f78db53167bef3a6134`: `SharedEvaHands.cs`, `EvaHandMaterials.cs`, `EvaSuitMaps.cs`, `ValidationMapMath.cs`.
- Common validation harness: `ValidationRunner.cs`, `ValidationScenes.cs`.
- All `.sculta` source masters.

### Authoritative file summary

| File | Before -> After (lines) | Summary |
| --- | ---: | --- |
| `tools/unity-validation/Editor/ValidationSurface.cs` | `83 -> 235` | Added `HasBaseColor`, `SetBaseColor`, `ReadMetallic`, `SetMetallic`, `ReadSmoothness`, `SetSmoothness`, `SetFloatIfPresent` (mirroring `_Metallic`/`_Smoothness` onto glTFast factors), `IsEmissiveMaterial`, `SetEmissive`, `ScaleEmissive`, `CloneAndScaleEmissive`, `BindGltfTexture`, `MakeTransparentUnlit`, `MakeTransparentLit` |
| `tools/unity-validation/Editor/ReferenceLookdev.cs` | `84 -> 109` | Added `ConfigureUrp(shadowDistance, depthBias, normalBias)` |
| `tools/unity-validation/Editor/ValidationUtility.cs` | `413 -> 491` | Added `AddDirectionalLight`, `AddSpotLight`, `SetLayerRecursively`, `LogProjectedBounds` |
| `tools/unity-validation/Editor/ValidationMaterials.cs` | `new -> 440` | Extracted `SurfaceMaterialSet` and verbatim procedural PBR generators from Scenes `03`, `04`, and `06` (`BuildBroadQuiltedPadSet`, `BuildScratchedSteelSet`, `BuildWornEnamelSet`, `BuildPaintedMetalSet`, `BuildFineCanvasSet`, `BuildNoiseSet`, `CreateSubtleFabricAlbedo`, `CreateFineFabricNormal`, `Fbm2`, `ValueNoise`, `CreateWeatheredPaintAlbedo`, `CreateWeatheredNormal`, `CreateRoughnessMap`, `CreateBrushedMetalAlbedo`, `CreateBrushedNormal`, `CreateWovenFabricAlbedo`, `CreateWovenNormal`, `CreateGrimeDripAlbedo`) |
| `tools/unity-validation/Editor/ValidationVolumetrics.cs` | `new -> 567` | Extracted `EnsureVolumetricBeamShader` (`DeepOrbit/VolumetricBeam`), `CreateOpenConeMesh`, `CreateBeamNoiseTexture`, `CreateBeamRibbonTexture`, `CreateVolumetricBeamCone`, `CreateBeamRibbon`, `BuildLensFlareMaterial`, `CreateHazeAlphaTexture`, `CreateAtmosphericHazeCard`, `CreateAdditiveCone`, `CreateSunShaftAdditiveMaterial`, `CreateDustMoteMaterial`, `BuildSunShaftSlices`, `SpawnDustMotesInShaft` |
| `tools/unity-validation/Editor/SharedEvaTools.cs` | `new -> 93` | Extracted `MountTacticalFlashlight` combining pinned `SharedEvaHands.AtGrip(EvaHand.Right, ...)` (`140°` barrel roll), emitter lens emission, dual Fresnel volumetric beam cones, camera-facing ribbons, and muzzle flare |
| `tools/unity-validation/Editor/OrbitalBackdrop.cs` | `335 -> 306` | Switched fallback transparent unlit helper to `ValidationSurface.MakeTransparentUnlit` |
| `tools/unity-validation/Editor/GhostRingLookdevShot.cs` | `1,056 -> 1,002` | Switched to `ValidationSurface` (`ReadBaseColor`, `SetBaseColor`, `SetFloatIfPresent`, `BindGltfTexture`) |
| `tools/unity-validation/Editor/ReferenceTwoSameAngleShot.cs` | `768 -> 661` | Switched to `ReferenceLookdev.ConfigureUrp`, `ValidationSurface.*`, `ValidationUtility.AddDirectionalLight/AddSpotLight/SetLayerRecursively` |
| `tools/unity-validation/Editor/ReferenceThreeSameAngleShot.cs` | `2,350 -> 1,963` | Switched to `ReferenceLookdev.ConfigureUrp`, `ValidationMaterials.*`, `ValidationVolumetrics.*`; cleared shadow-atlas warning |
| `tools/unity-validation/Editor/ReferenceFourSameAngleShot.cs` | `1,830 -> 1,602` | Switched to `ValidationMaterials.*`, `ValidationVolumetrics.*`; cleared shadow-atlas warning |
| `tools/unity-validation/Editor/ReferenceSixSameAngleShot.cs` | `2,238 -> 1,741` | Switched to `ValidationVolumetrics.EnsureVolumetricBeamShader`, `SharedEvaTools.MountTacticalFlashlight`, `ValidationMaterials.CreateGrimeDripAlbedo`, `ValidationSurface.*`, `ValidationUtility.LogProjectedBounds` |
| `tools/unity-validation/README.md` | updated | Documented `ValidationMaterials`, `ValidationVolumetrics`, `SharedEvaTools`, and zero shadow-atlas warnings across `02`/`03`/`04`/`06` |

## URP shadow-atlas warning cleanup (`2048×2048`)

- **Scene 02** (cleared in `e1c0d14`): single shadow-casting `Spot` light (`0` warnings).
- **Scene 03**: `emergency_beacon_red_point` (`0.82 m` range, `0.46` intensity red indicator) changed from `shadows: true` (`6` cubemap faces -> `2×` reduction) to `shadows: false` (`0` warnings).
- **Scene 04**: `light_bulkhead_amber_bar` (`2.0 m` range, `0.22` intensity) changed from `shadows: true` (`6` faces) to `shadows: false`, and `light_bay_throat_amber` converted from `Point` (`6` faces) to `Spot` (`1` shadow map, `115°`/`60°`, intensity `0.72`, shadowStrength `0.80`); total additional shadow maps reduced from `13` to `2` (`0` warnings).
- **Scene 06**: already `0` warnings.

## Verification results

Full 7-runner serial run on Unity `6000.6.0f1` (`run_validation.sh`, `run_reference_same_angle.sh {02,03,04,06}`, `run_eva_hand_lookdev.sh`, `run_ghost_ring_lookdev.sh`): all `7/7` exited `0` in `2m56s`.

- **Compiler / runtime / shader log scan** (`unity-editor.log`, `unity-reference0{2,3,4,6}-same-angle.log`, `unity-eva-hand-lookdev.log`, `unity-ghost-ring-lookdev.log`): **zero** `error CS`, `warning CS`, `Exception`, or `Shader error` matches.
- **Shadow-atlas check** (`unity-reference0{2,3,4,6}-same-angle.log`): **zero** `Reduced additional` matches across all 4 reference scenes.
- **Pixel parity (`python3 build/refactor/compare.py common reference03 reference04 reference06 eva_hand ghost_ring`)**:

| Group | Shots | Max mean abs RGB diff (0–255) | Highest-diff image | Notes |
| --- | ---: | ---: | --- | --- |
| `common` | `178` | `0.29013` | `airlock_corridor_damaged_variant_broken_window_closeup.png` | `33` assets, `42` scenes `ok`, report `2026-12-26T10:21:02Z`. Verified spatially: `left_wall` and `window` are bit-identical (`mean=0.0000`, `max=0`); `5,736 / 5,789` (`99.1%`) changed pixels (`>10`) lie strictly on the pre-existing coplanar frame/wall grazing strip at `x=0..100` (non-deterministic GPU depth tie-break; `ValidationRunner.cs`, `ValidationScenes.cs`, and `.sculta` sources untouched, and `create_project.sh` resets `PC_RPAsset.asset` each run). Next highest: `corridor_variant_broken_window_in_tiling.png` (`0.11544`), all other `176` shots `<= 0.01180`. |
| `reference03` | `5` | `0.03884` | `reference03_diag_door_lockers.png` | Expected tiny shift from `emergency_beacon_red_point` `shadows: false` (`reference03_same_angle.png` = `0.0146`) |
| `reference04` | `3` | `0.87061` | `reference04_detail_cartridge.png` | Expected localized shift from `light_bulkhead_amber_bar` `shadows: false` + `light_bay_throat_amber` `Spot` (`reference04_same_angle.png` = `0.40908`) |
| `reference06` | `4` | `0.00016` | `reference06_same_angle.png` | `reference06_flashlight_hand_closeup.png` = `0.0`, `reference06_pod_closeup.png` = `0.0` |
| `eva_hand` | `8` | `0.00002` | `eva_hand_pair_overview.png` | Unchanged pinned/local hand kit |
| `ghost_ring` | `15` | `0.00067` | `ghost_ring_unity_iso.png` | `ghost_ring_unity_ref01_eva.png` = `0.00049` |

- **Visual inspection**: inspected `reference02_same_angle.png`, `reference03_same_angle.png`, `reference03_diag_door_lockers.png`, `reference04_same_angle.png`, `reference04_detail_cartridge.png`, and `reference06_same_angle.png` — framing, copper cooling fins, PCB cover, volumetric flashlight beam/ribbons/flare, sun shafts/dust motes, and shared EVA hand placement are preserved with zero degradation.

## Remaining items outside this Unity refactor

All remaining shared-resource work is Sculta geometry/UV authoring rather than Unity validation code deduplication:

1. Sculta native `unwrap()` + semantic material profile pilot (`production/material-audit-001.md`).
2. Optional additional EVA hand poses (relaxed vertical joystick grip for Scene 02, open reach pose for Scene 03) on the owner branch (`modeling/ghost-ring`), plus optional cleanup/archival of legacy `pilot_station_crew.sculta` and `eva_flashlight_arm_proxy.sculta`.
3. Future shared 3D prop masters/mounts (EVA tether/carabiner staging for Scenes `01`/`07`, handheld datapad).
