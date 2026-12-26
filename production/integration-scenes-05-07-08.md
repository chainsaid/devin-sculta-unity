# Parallel Integration: Scenes 05, 07 & 08 + Shared Module Upgrades

Date: 2026-12-26
Base commit: `0b1ce12` (`main`)
Status: Verified locally on `main` (uncommitted; no `git commit` or `git push` performed).

## 1. Summary

All **8 Deep Orbit reference scenes (`01`–`08`)** now have repeatable Unity `6000.6.0f1` lookdev / same-angle harnesses on `main`. Scenes `05`, `07`, and `08` were authored in three strictly disjoint isolated worktrees while the Master Controller upgraded the shared Unity infrastructure and added a static architecture gate on `main`:

- **Scene 07 — Hull Breach** (`t3/scene07-hull-breach`):
  - `assets/sculta/hull_breach_corridor_shell.sculta` (`80` parts / `164` insts, `55` UV0/tangents, `WT=ok NM=0`, 0 floating/grazing/thin/aspect warnings)
  - `assets/sculta/hull_breach_debris_rig.sculta` (`21` parts / `10` insts, `16` UV0/tangents, `WT=ok NM=0`, 0 floating/grazing/thin/aspect warnings)
  - `tools/unity-validation/Editor/ReferenceSevenSameAngleShot.cs`, `tools/unity-validation/scenes/scene_07.env`, `tools/unity-validation/run_reference07_same_angle.sh`
  - Review: `production/scene07-review-001.md`
- **Scene 08 — Drone Upgrade** (`t3/scene08-drone-upgrade`):
  - `assets/sculta/drone_workshop_bulkhead.sculta` (`76` parts / `64` insts, `WT=ok NM=0`)
  - `assets/sculta/drone_upgrade_bay_kit.sculta` (`31` parts / `64` insts, `WT=ok NM=0`)
  - `assets/sculta/eva_gloved_hand_pinch_right.sculta` (`77` parts / `35` insts, `81/81` UV0/tangents, `13` unique materials matching `eva_gloved_hand_right.sculta`, `WT=ok NM=0`)
  - `tools/unity-validation/Editor/ReferenceEightSameAngleShot.cs`, `tools/unity-validation/scenes/scene_08.env`, `tools/unity-validation/run_reference08_same_angle.sh`
  - Master Controller integration polish on `main`: shifted `parts_tray` outward to `(0.365, 0.786, 0.225)` so it cleanly clears the left blue clamp jig, tightened `HeroEye` to `(0.13, 1.23, 0.75)` / `FOV = 46.5°`, and fixed the pinch-contact log format (`{gap:0.0}mm`, confirming `gap=0.0mm` on index, thumb, and middle fingertips).
  - Review: `production/scene08-review-001.md`
- **Scene 05 — Habitat Ring** (`t3/scene05-habitat-ring`):
  - `assets/sculta/habitat_ring_walkway_module.sculta` (`52` parts / `91` insts, `WT=ok NM=0`)
  - `assets/sculta/habitat_ring_monorail_viaduct.sculta` (`31` parts / `80` insts, `WT=ok NM=0`)
  - `assets/sculta/habitat_ring_foreground_props.sculta` (`38` parts / `55` insts, `WT=ok NM=0`)
  - `tools/unity-validation/Editor/ReferenceFiveSameAngleShot.cs`, `tools/unity-validation/scenes/scene_05.env`, `tools/unity-validation/run_reference05_same_angle.sh`
  - Review: `production/scene05-review-001.md`

## 2. Shared Module Upgrades on `main`

- **`tools/unity-validation/Editor/ValidationMaterials.cs`**: added `CreateCrinkledFoilNormal`, `CreateWetConcreteAlbedo`, and `CreateNightCityLightsTexture`.
- **`tools/unity-validation/Editor/SemanticMaterialProfiles.cs`**: added `RegisterAsset` and `ApplyWithTable` so new scenes can supply slot dictionaries without editing the central registry; implemented `Foil`, `Glass`, and `Insulation` profiles.
- **`tools/unity-validation/Editor/OrbitalBackdrop.cs`**: preserved `CreateStarfieldDome` and `CreateEarthWithAtmosphere` verbatim; added `CreateNightEarthWithAurora` (city-lights night Earth + dual Rayleigh shells + `Hidden/DeepOrbit/OrbitalAurora` + optional horizon sunrise flare).
- **`tools/unity-validation/scenes/scene_0{2,3,4,5,6,7,8}.env` + `run_reference_same_angle.sh`**: externalized per-scene `WORD` and `MESHES` manifests; `run_reference_same_angle.sh` now loads them dynamically and prints diagnostics for all 7 reference scenes while preserving pinned `EVA_REV=09c8e545bb031ec068369f78db53167bef3a6134` staged last.
- **`tools/check_shared_architecture.py` + `tests/test_shared_architecture.py`**: static architectural gate enforcing pinned `EVA_REV`, scene manifest/wrapper/class parity, `ReferenceShot.Run` and `ReferenceLookdev.CreateProfile` usage, no raw `UniversalRenderPipelineAsset` mutations, no duplicate shared helpers, no `shadows: true` on `AddPointLight`, zero Blender invocations in `tools/`, and lowercase snake_case `.sculta` filenames.

## 3. Main Verification

- **Architecture gate**: `ARCH_OK: scenes=7 shots=7 sculta=79 eva_rev=09c8e545bb031ec068369f78db53167bef3a6134`
- **Sculta strict validation** (`tools/validate_sculta_assets.sh`): exit `0` across all `79` masters (`WT=ok`, `NM=0`).
- **Python unit tests**: `48` tests ran, `OK (skipped=9 without Embree)`.
- **Serial Unity `6000.6.0f1` renders on `main`** (`shared_props`, `05`, `07`, `08`, `02`; `2m33s` total including Sculta build):
  - All 5 runs exited `0`.
  - **0** `error CS`, **0** `warning CS`, **0** `Shader error`, **0** `Reduced additional` shadow-atlas warnings, **0** runtime exceptions across all 5 logs.
  - `SemanticMaterialProfiles`: **0** unclassified slots (`eva_tether_carabiner=23/23`, `eva_datapad=35/35`, `gf731_hull_shoulder_module=64`).
  - Scene `08` pinch check: `jawSpan=78.7mm | indexCap (gap=0.0mm) | thumbCap (gap=0.0mm) | midCap (gap=0.0mm)`.
- **Visual inspection on `main`**: inspected `reference07_same_angle.png`, `reference08_same_angle.png`, `reference05_same_angle.png`, `reference02_same_angle.png`, and `shared_props_semantic_uv_pilot.png` — zero regressions on existing scenes, `parts_tray` now cleanly clears the blue clamp jig in Scene `08`, `△ GF-731 △` reads left-to-right with night Earth/aurora in Scene `07`, and the curving O'Neill walkway/viaduct/datapad render cleanly in Scene `05`.

## 4. Minor Follow-Ups (Non-Blocking)

- Scene `07` currently retains its visually verified private `BuildNightEarthAndAurora` helper (`// TODO(master-controller): migrate to OrbitalBackdrop.CreateNightEarthWithAurora`); migrate only after side-by-side comparison.
- Scene `08` right EVA forearm sleeve end still sits slightly inside the lower-right edge (`HeroEye=(0.13, 1.23, 0.75)`, `FOV=46.5°`).
- Scene `05` shadowed foliage/vines remain darker than reference daylight translucency, and the far-left `A` stroke in `A-17` grazes the left border in the hero shot.
- See individual reviews (`production/scene0{5,7,8}-review-001.md`) for full per-scene visual gap lists.
