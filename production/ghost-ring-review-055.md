# Ghost-ring review 055 — Large-plate armor weathering, inner-rim/rear classification, smooth Earth limb & Rayleigh atmosphere

Date: 2026-12-26
Branch: `modeling/ghost-ring`
Baseline commit: `84db355` (`ghost-ring-review-054.md`)
Scope: Unity validation-only material, weathering, and procedural Earth/atmosphere lookdev pass (no `.sculta` source changes).

## Root causes addressed

1. **Wide-view cobblestone/brick-wall read on hull armor (`CreateHullArmorWeatheringSet`)**:
   - The review-054 4×3..4 staggered grid (`uSeams = {0.0, 0.24, 0.53, 0.79}`) with wide mortar grooves (`0.0018..0.0052`) and wide dark seam halos (`0.003..0.055`) broke wide-angle shots (`reference_axis`, `hero`, `iso`) into small dark-outlined masonry tiles instead of large sunlit aerospace hull plates.
2. **Untextured glossy tan/bronze inner-rim & rear-ring faces (`assembly_inner_rim_dark`, `assembly_inner_tile_*`, `assembly_ring_rear_worn`)**:
   - GLB inspection verified that `assembly_inner_rim_dark` (at `r=48`, visible directly behind `assembly_breached_outer_rim_frame`), `assembly_inner_tile_*`, and `assembly_ring_rear_worn` missed `ClassifySurface` / `TryGetAgingProfile` in `GhostRingLookdevShot.cs`, leaving inner bulkheads with untextured `darkMetal` specular sheen.
   - The sunlit curve of `assembly_outer_rim_ivory` on the middle ring in `hero.png` also reflected strong warm specular glare under review-054 lighting/roughness before panel relief calibration.
3. **Faceted low-res Earth backdrop & flat alpha atmosphere**:
   - `PrimitiveType.Sphere` (24 segments) produced a visibly polygonal planetary horizon in `reference_axis.png`, `hero.png`, and `iso.png`, while the flat transparent sphere (`alpha = 0.115`) lacked Rayleigh horizon scattering and left a hard outer edge against black space.

## Authoritative changes

### `tools/unity-validation/Editor/ValidationProceduralAgingUtility.cs`
- Preserved all existing public method signatures used by `ReferenceTwoSameAngleShot.cs` and `ValidationRunner.cs`.
- Updated `CreateHullArmorWeatheringSet` (still using `SmoothRange`, never `Mathf.SmoothStep`):
  - Replaced the 4-column brick grid with larger elongated aerospace plating: `uSeams = {0.0f, 0.48f}`, `vSeamsByBand = {{0.08f, 0.56f}, {0.31f, 0.74f}}`.
  - Tightened plate joints to hairline seams (`seamGroove: 0.0012..0.0034`, `seamHalo: 0.0020..0.026`, `cornerProx / 0.036`) and slimmer fastener bands (`0.0011..0.0028` at `0.0085` offset, freq `20`).
  - Left broader clean sunlit chalky off-white plate centers while concentrating soot, oxidized rust runoff, and edge paint chips near joints and directional streaks (`grimeMix` toward `(0.24, 0.238, 0.24)` at `0.80`, rust toward `(0.50, 0.28, 0.14)` at `0.72`, hairline seam darkening toward `0.15`, `slopeScale = 1.6f`).
- Added `CreateHighResSphereMesh(string name, int lonSegments, int latSegments, float radius = 0.5f)` generating smooth outward-normal UV spheres (`IndexFormat.UInt32` when >65k vertices).
- Upgraded `CreateValidationEarthTexture()` to `2048×1024` (`anisoLevel = 8`) with tileable cyclone swirl fields, deep sapphire ocean (`0.016, 0.115, 0.360` -> `0.035, 0.270, 0.580`), turquoise shoals (`0.055, 0.470, 0.660`), subtle muted coastal landmasses, cloud cast shadows, and multi-octave cumulus/wisp clouds (`4..256` periods).

### `tools/unity-validation/Editor/GhostRingLookdevShot.cs`
- Added `isInnerRim` to `ClassifySurface` matching `inner_rim` and non-edge `inner_tile`, and added `ring_rear` to `isArmor`.
- Routed `isInnerRim` to `textures.ArmorPatch` with metric polar UVs (`UvScale = 0.085`, `NormalScale = 0.58`, `OcclusionStrength = 0.64`) and matte cool-slate dark bulkhead tuning (`0.28..0.38`, `_Metallic 0.68..0.80`, `_Smoothness 0.02..0.06` so `MetallicRoughness` drives roughness).
- Tuned weathering profiles & UV scales to reduce repetition while preserving crisp derelict detail after one visual calibration pass (pass 1 was too clean/white and soft-clouded; pass 2 hit the calibrated balance):
  - `ArmorPrimary`: `(2311, 0.54, 0.50, 0.72)`, `UvScale = 0.068`, `NormalScale = 0.62`, `OcclusionStrength = 0.66`, `baseColorFactor 0.70..0.88` (clamped `0.64..0.93`).
  - `ArmorPatch`: `(5179, 0.56, 0.52, 0.66)`, `UvScale = 0.085`, `NormalScale = 0.56`, `OcclusionStrength = 0.60`.
  - `SpineHull`: `(7331, 0.56, 0.48, 0.68)`, `UvScale = 0.135`, `NormalScale = 0.44`, `OcclusionStrength = 0.50`, `baseColorFactor 0.68..0.85` (clamped `0.62..0.91`).
- Replaced `PrimitiveType.Sphere` in `CreateEarthBackdrop` with a `160×80` high-resolution sphere mesh, set Earth `_BaseMap_ST` to `(4.0, 2.2, 0.12, 0.16)`, and added two URP HLSL additive atmosphere shells compiled via `ShaderUtil.CreateShaderAsset` (with flat-unlit fallback if unavailable):
  - `Hidden/DeepOrbit/InnerRayleighRim` (`scale = 1205`, `Cull Back`, `pow(1 - ndotv, 4.2)` cyan-white horizon scatter).
  - `Hidden/DeepOrbit/OuterAtmosphereHalo` (`scale = 1242`, `Cull Front`, `pow(smoothstep(0.0, 0.26, ndotv), 2.6)` space-fade halo reaching exact `0.0` at the outer boundary).

## Validation results

Command: `tools/unity-validation/run_ghost_ring_lookdev.sh`

- Exit status: `0`
- Zero C# errors, zero shader compiler errors.
- Compiled atmosphere shaders confirmed in log:
  - `Hidden/DeepOrbit/InnerRayleighRim`
  - `Hidden/DeepOrbit/OuterAtmosphereHalo`
- Material/mesh counts (`build/unity-validation/logs/unity-ghost-ring-lookdev.log`):
  - `tuned renderers=10819 slots=18149 material variants=921`
  - `aged meshes=4115` (review-054: `3917`, `+198`)
  - `polar uv meshes=822` (review-054: `624`, `+198`)
  - `authored uv source meshes=464`

### Quantitative A/B diff vs review-054 (`/tmp/ghost-ring-review055-baseline/`)

| Shot | Changed px (`>8`) | Mean RGB (054 -> 055) |
|---|---|---|
| `ghost_ring_unity_reference_axis.png` | `588641` (`36.8%`) | `[24.0, 28.3, 43.8]` -> `[49.7, 55.1, 62.6]` |
| `ghost_ring_unity_hero.png` | `725331` (`45.3%`) | `[28.9, 34.8, 53.5]` -> `[65.2, 70.3, 78.1]` |
| `ghost_ring_unity_iso.png` | `658098` (`41.1%`) | `[16.2, 22.8, 43.3]` -> `[46.5, 53.8, 63.8]` |
| `ghost_ring_unity_armor_detail.png` | `921987` (`57.6%`) | `[71.8, 72.7, 78.7]` -> `[92.8, 96.2, 99.0]` |
| `ghost_ring_unity_tank_close.png` | `762943` (`47.7%`) | `[66.5, 68.1, 73.2]` -> `[86.1, 87.9, 87.8]` |
| `ghost_ring_unity_habitat_arc.png` | `1033754` (`64.6%`) | `[51.4, 59.0, 82.8]` -> `[84.0, 91.2, 104.2]` |

- `armor_detail` front ROI mean RGB: `[134.5, 127.0, 118.6]` -> `[160.0, 153.1, 144.0]`
- `armor_detail` inner-rim ROI mean RGB: `[34.6, 38.6, 45.9]` -> `[43.2, 48.0, 55.5]`

## Visual comparison & honest remaining gaps

Inspected against `references/01-Ghost-Fleet.png` and review-054 baseline crops:

- **Fixed**: Wide-view masonry/cobblestone pattern is gone; hull rings now read as large chalky sunlit off-white aerospace plates with hairline seams, subtle rivets, and localized soot/rust streaks.
- **Fixed**: `assembly_inner_rim_dark` / `assembly_inner_tile_*` / `assembly_ring_rear_worn` now show weathered matte slate paneling instead of glossy untextured dark metal. The middle ring's sunlit outer rim crest in `hero.png` shows panel seams and streaking underneath rather than a smooth bronze mirror.
- **Fixed**: The polygonal 24-segment Earth horizon is completely eliminated; the dual-layer Rayleigh rim and outer space-fade halo transition smoothly into black space with zero hard edge.
- **Remaining gaps**:
  1. Procedural Earth clouds are markedly improved over review-054, but at grazing wide-view framing they still read softer/larger-scale than the crisp ISS-like cyclone/island photography of `references/01-Ghost-Fleet.png`.
  2. One cyclone `eyeCut` spot behind the front ring in `hero.png` reads slightly like a small dark dot from wide distance.
  3. The sunlit crest of the middle ring outer rim in `hero.png` still catches a strong warm specular flare under the directional key light.
  4. Reference-01 foreground/context elements (EVA gloved hand on yellow rail, tether cable, GF-731 stenciled hull section, distant ghost-fleet silhouettes, subtle starfield) remain outside this lookdev pass.
