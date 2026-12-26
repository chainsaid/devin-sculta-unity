# Scene 02 refactor and cloud-native integration (`scene02-refactor-001`)

Date: 2026-12-26

## Scope and architecture

Refactored the Unity `6000.6.0f1` Scene 02 (`references/02-Docking-Approach.png`) lookdev/validation harness onto the shared validation components, extracted the reusable orbital backdrop shaders out of `GhostRingLookdevShot.cs`, integrated the cloud-native composite docking tunnel and curved GF-731 hull shoulder, mounted the pinned shared EVA Left and Right hands, and resolved Scene 02's URP additional-light shadow-atlas overflow. No `.sculta` masters or pinned hand kit files were modified.

Authoritative file changes:

- **Created** `tools/unity-validation/Editor/OrbitalBackdrop.cs` (`335` lines): extracted `CreateStarfieldDome` (`Hidden/DeepOrbit/StarfieldDome`) and `CreateEarthWithAtmosphere` (`Hidden/DeepOrbit/InnerRayleighRim`, `Hidden/DeepOrbit/OuterAtmosphereHalo`) with dual-layer additive Rayleigh Fresnel shells and transparent-unlit fallback.
- **Updated** `tools/unity-validation/Editor/GhostRingLookdevShot.cs` (`1,056` lines, `-277` net lines): replaced inline starfield/Earth/atmosphere helpers with calls to `OrbitalBackdrop` using identical parameters.
- **Updated** `tools/unity-validation/run_reference_same_angle.sh` and `tools/unity-validation/README.md`: for `scene == 02`, the runner now executes `python3 tools/build_reference02_tunnel.py --no-previews`, copies `build/reference02_tunnel/reference02_tunnel.glb` and `build/sculta/gf731_hull_shoulder_module.glb` (guarded with `cmp -s`), and stages pinned `EVA_REV=09c8e545bb031ec068369f78db53167bef3a6134` **last** (removing the prior `scene != 02` skip). Scene 02 now prints paths for all four rendered outputs.
- **Refactored** `tools/unity-validation/Editor/ReferenceTwoSameAngleShot.cs` (`1,420 -> 768` lines): removed dead/duplicated texture, cloud-strip, atmosphere-band, stencil, primitive and `Get/SetValidation*` helpers plus the legacy 15× `docking_tunnel_midsection`/`service_dressing`/`downstream_bay` stack; now reuses `ReferenceShot`, `ReferenceLookdev`, `BoxProjection` (`ApplyLocal`), `ValidationSurface`, `OrbitalBackdrop`, `SharedEvaHands`, `ValidationProceduralAgingUtility.CreateHullArmorWeatheringSet` (with `_TEXTURE_TRANSFORM` and `_OCCLUSION` enabled), and `ValidationUtility`.

## Key fixes verified

1. **Single-window canopy framing**: hid `hud_*`, `canopy_front_mid_crossbeam`, `canopy_front_lower_seal`, and `canopy_front_upper_seal`, keeping low-alpha canopy glazing (`shadowCastingMode = Off`).
2. **Dynamic shared EVA hand binding**: replaced legacy `pilot_station_crew` gloves with pinned `SharedEvaHands` (`09c8e545bb031ec068369f78db53167bef3a6134`). Because glTFast negates Sculta X, grips are resolved dynamically by Unity `bounds.center.x` (`viewerLeft = right_column_grip`, `viewerRight = left_column_grip`) and mounted in a relaxed dorsal-facing flight-stick pose with `Left/RightStickDorsalClearance = +0.002 / +0.004 m` and `Vector3.up * -0.010 m` to keep amber triggers visible and avoid running material replacement passes over `eva_gloved_hand_*`.
3. **Cloud-native composite tunnel and right-hull shoulder continuation**:
   - Instantiated `reference02_tunnel.glb` at `(0, 1.18, 5.25)` rotated `Euler(0, 180, 0)`, verifying the torn `peeled_liner` hangs on the upper-right and the divided golden-ochre entrance armor, recessed lattice bays, side bay, far transfer gate and warm deep chamber read continuously.
   - Fixed `gf731_hull_shoulder_module` parenting (`ValidationUtility.InstantiateAsset` expects a world position; setting `localPosition = (-3.68, 0, 0)`, `localRotation = identity`, `localScale = 1` after parenting mates the curved shoulder seamlessly to `gf731_hull_service_wall` in `reference02_diag_exterior_wide.png`). Positioned `hullWall` at `(4.75, 2.02, 6.75)`, `Euler(0, -104, 0)`, `scale = 0.92`.
   - Added validation-only `HideContextBulkheadCheeks` mask (`57` boxy cheek renderers from `reference02_mouth_context`) so the circular docking collar opens cleanly onto Earth, three cargo canisters and the upper-left `ghost_ring_exterior_segment` arc on the left, and `GF-731` wall plating on the right.
4. **URP shadow-atlas overflow eliminated**: replaced Scene 02's prior multi-caster setup (`4×` reduction on `18` shadow maps) and single shadow-casting `Point` light (`6` cubemap faces, `2×` reduction) with a single shadow-casting `Spot` light (`mouth hero shadow spot`, `1` shadow map), resulting in **zero** `"Reduced additional punctual light shadows resolution"` warnings.

## Verification results

Serial regression run on Unity `6000.6.0f1` (`run_validation.sh && run_ghost_ring_lookdev.sh && run_reference_same_angle.sh 02`, all exit `0`, total `1m17s`):

| Check | Result |
| --- | --- |
| `common` (`validation-report.json`, `2026-12-26T09:37:56Z`) | `33` assets, `42` scenes `ok`, `178` shots; all `compare.py` assertions passed; max mean abs RGB diff vs `build/refactor/before/` = `0.00659/255` (`docking_mouth_armor_collar_armor_panel_closeup.png`) |
| `ghost_ring` (`compare.py ghost_ring`) | `15` shots; max mean abs RGB diff = `0.00064/255` (`ghost_ring_unity_iso.png`), `ghost_ring_unity_ref01_eva.png` = `0.00043/255`; visually confirmed identical backdrop/Rayleigh/starfield/hand |
| `OrbitalBackdrop` shader compilation | `StarfieldDome`, `InnerRayleighRim`, and `OuterAtmosphereHalo` compiled cleanly in both Ghost Ring and Scene 02 logs |
| Compiler / runtime / shader scan | Zero `error CS`, `warning CS`, `Exception`, or `Shader error` lines across `unity-editor.log`, `unity-ghost-ring-lookdev.log`, and `unity-reference02-same-angle.log` |
| Scene 02 shadow-atlas check | Zero `Reduced additional` warnings in `unity-reference02-same-angle.log` |
| Scene 02 staging check | `Shared EVA hands staged from 09c8e545bb031ec068369f78db53167bef3a6134`; grip check passed (left tips `-0.11..-0.02 mm`, right tips thumb `+0.14`, index `+20.38` extended, others `+0.01..-0.18 mm`) |
| Scene 02 metrics | `hid context bulkhead cheek renderers=57`, `unique variants=1231`, `projected renderers=3618`, `luminous=426` |

Rendered outputs under `build/unity-validation/screenshots/`:

- `reference02_same_angle.png` (`1.5M`) — seated pilot hero composition
- `reference02_diag_hands_controls.png` (`1.3M`) — close-up of shared EVA hands, triggers, and console screen
- `reference02_diag_mouth_tunnel.png` (`1.8M`) — mouth armor, upper-right peeled liner, and tunnel depth
- `reference02_diag_exterior_wide.png` (`1.1M`) — exterior inspection of `gf731_hull_service_wall` ↔ `gf731_hull_shoulder_module` seam, Earth limb, cargo and walkway

## Honest residual gaps vs `references/02-Docking-Approach.png`

- The rigid canonical `EvaHand.Left` cylindrical power-grip (`r = 0.021 m`) sits on a vertical `27 mm` control stick at a dorsal-facing angle, leaving a slight finger-curl gap visible in `reference02_diag_hands_controls.png`. Modifying the hand mesh or pose is intentionally out of scope; the pinned master remains untouched.
- One outer horizontal collar lug on the right side of the docking mouth slightly grazes the left corner of the `△ G` stencil on `gf731_hull_service_wall`.
- In the cloud-native `reference02_tunnel` assembly, `reference02_transfer_walkway` extends beneath the cockpit glareshield; it is fully hidden from `HeroEye` in `reference02_same_angle.png` but visible spanning from mouth to cockpit in `reference02_diag_exterior_wide.png`.
- Earth cloud layering (equirectangular horizon foreshortening) and the simplified left `ghost_ring_exterior_segment` silhouette remain validation-grade approximations relative to the reference film still, and the right canopy's far-side curved hull shoulder extends just past the right frame edge (`vp.x = 1.49`).
