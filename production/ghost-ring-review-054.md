# Ghost-ring review 054 — outer armor & spine weathering pipeline

Date: 2026-12-26
Branch: `modeling/ghost-ring`

## Scope

This pass continues directly from `production/ghost-ring-review-053.md` and executes its #1 prioritized item: upgrading the reusable validation-material weathering pipeline in Unity so the continuous outer ring armor shell and central spine cladding move away from flat khaki cardboard shading toward `references/01-Ghost-Fleet.png`.

This is a **validation-material and lookdev pass only**. Zero `.sculta` sources were modified, and `ReferenceTwoSameAngleShot.cs` / `ValidationRunner.cs` remain untouched and backwards-compatible.

## Technical changes

### 1. Reusable weathering API (`tools/unity-validation/Editor/ValidationProceduralAgingUtility.cs`)

All existing public methods and signatures (`CreatePlanarUvMesh`, `CreateGrimeTexture`, `CreateOxidizedMetalTexture`, `CreateMetallicRoughnessTexture`, `CreateValidationEarthTexture`) are preserved unchanged. Added:

- `ProceduralWeatheringSet` (`Albedo`, `MetallicRoughness`, `Normal`, `Occlusion`).
- `CreateRingPolarUvMesh(Mesh source, float uvScale)`: computes metric polar UVs on ring-sector meshes (`meanR > 25 m`) using wrapped delta angle around the mesh centroid (`arcS = 54f * dAngleRad`) so curved front/rear faces map `(r - 48, arcS)` and inner/outer rims map `(z, arcS)` with zero `±π` seam discontinuity; falls back to planar world-scale projection when `meanR <= 25 m`. Both `CreateRingPolarUvMesh` and `CreatePlanarUvMesh` now ensure normals exist and call `RecalculateTangents()` for tangent-space normal maps.
- `CreateHullArmorWeatheringSet(string namePrefix, int seed, float grimeStrength, float rustStrength, float seamStrength)`: generates `512 × 512` repeat-wrapped, bilinear, mipmapped, `anisoLevel = 4` `RGBA32` textures (`Albedo` sRGB; `MetallicRoughness`, `Normal`, `Occlusion` linear) combining:
  - irregular brick-staggered sub-panel seams (`uSeams = {0.0, 0.24, 0.53, 0.79}`, per-band shifted `vSeamsByBand`), soft joint halos, corner proximity, subtle fastener/rivet dimples, and mild per-panel paint tint shift;
  - domain-warped multi-scale soot/grime, radial and circumferential runoff streaks gated by macro/seam masks, and edge paint chipping;
  - glTF-packed `MetallicRoughness` (`G = roughness`, `B = metallic`): clean chalky paint `roughness ≈ 0.60–0.70, metallic ≈ 0.10`; soot/rust `roughness ≈ 0.86–0.96, metallic ≈ 0.03`; edge chips `roughness ≈ 0.32–0.42, metallic ≈ 0.86`;
  - wrapped central-difference tangent-space `Normal` matching glTFast `Includes/Normal.cginc` with restrained oil-canning (`0.045`) and minimal micro-pit (`0.015`) so plates stay machined-flat rather than orange-peel bumpy;
  - linear `Occlusion` darkening grooves, halos, corners, rivets and soot cores.
- Added private `SmoothRange(float edge0, float edge1, float x)` helper (GLSL-style `smoothstep`).

### 2. glTFast shader wiring & surface calibration (`tools/unity-validation/Editor/GhostRingLookdevShot.cs`)

- Added `AgingProfile`, `ApplyAgingTextureSet`, `ClassifySurface` and `IsEmissiveSource` helpers shared across `TryGetAgingProfile` and `TuneMaterial` so classification cannot drift.
- Activated glTFast keywords and maps when applying weathering sets:
  - `material.EnableKeyword("_TEXTURE_TRANSFORM")` so per-bucket `*_ST` scale/offset variation actually applies in `glTF-pbrMetallicRoughness`;
  - `baseColorTexture`, `metallicRoughnessTexture`, `normalTexture` (+ `normalTexture_scale`), and `occlusionTexture` (+ `occlusionTexture_strength` and `material.EnableKeyword("_OCCLUSION")`).
- Weathering set parameters:
  - `ArmorPrimary`: `seed=2311, grimeStrength=0.62, rustStrength=0.56, seamStrength=0.88`, `UvScale=0.085`, polar UV, `NormalScale=0.65`, `OcclusionStrength=0.72`;
  - `ArmorPatch`: `seed=5179, grimeStrength=0.52, rustStrength=0.44, seamStrength=0.74`, `UvScale=0.11`, polar UV, `NormalScale=0.55`, `OcclusionStrength=0.65`;
  - `SpineHull`: `seed=7331, grimeStrength=0.56, rustStrength=0.46, seamStrength=0.78`, `UvScale=0.18`, planar UV, `NormalScale=0.50`, `OcclusionStrength=0.62`;
  - Habitat architecture (`assembly_hab_*`, `terrace_*`) explicitly separated from heavy armor grime (`Subtle`, `UvScale=0.65`), fixing the prior overlap where `assembly_hab_annex_ivory` received heavy hull grime.
  - Armor edges (`_edge`, `panel_seam`) excluded from seam/grime texturing and tuned as dark charcoal joints (`0.24–0.32` sRGB).
- Calibrated `baseColorFactor` in sRGB space (since `glTFast` `ShaderGraphMaterialGenerator.cs` stores `baseColorLinear.gamma`):
  - primary armor: `0.70–0.90` sRGB neutralized chalky off-white/cool-grey;
  - repair/patch/oversize/hoop_lap plates: `dark` `0.40–0.50`, `mid`/`shadow` `0.58–0.68`, `warm` `0.66–0.76`, `light`/`pale` `0.86–0.96`;
  - spine cladding ivory/light: `0.68–0.88` sRGB;
  - `_Metallic = 0.76–0.88` / `_Smoothness = 0.02–0.06` (`roughnessFactor = 0.94–0.98`) so `MetallicRoughness` drives the full PBR range.
- Gently neutralized orbital key sunlight from `(1.0, 0.93, 0.82)` to `(1.0, 0.955, 0.895)`.

## Bugs caught and fixed during iteration

1. **False-emissive `*_light` materials**: The prior `n.Contains("light")` check matched 20+ non-emissive painted/foliage materials (`assembly_front_repair_plate_light`, `assembly_front_oversize_plate_light`, `assembly_front_hoop_lap_light`, `assembly_armor_patch_light`, `assembly_rear_armor_patch_light`, `assembly_outer_patch_light`, `assembly_spine_patch_light`, `assembly_taper_plate_light`, `assembly_veg_*_light`, etc.) — GLB inspection confirmed every `*_light` material except `assembly_terrace_strip_light` has `emissiveFactor=[0,0,0]`. Replacing the substring test with `IsEmissiveSource` (checking actual `emissiveFactor` / `_EmissionColor` while excluding `facade_substrate`, `window_backing`, `open_habitat_green`, `window_dark`, `mullion`) eliminated glowing armor plates and increased aged/polar mesh coverage from `3408 / 560` to `3917 / 624`.
2. **Hammered/orange-peel normal noise**: First iteration used `microPit * 0.10` and `oilCanning * 0.16` (`slopeScale = 2.6`), making flat plates look bumpy. Lowering to `0.015` / `0.045` (`slopeScale = 2.0`) produced flat machined orbital panels with crisp joints and rivets.
3. **`Mathf.SmoothStep` vs GLSL `smoothstep` trap**: Unity's `Mathf.SmoothStep(from, to, t)` interpolates from `from` to `to` using `t` rather than clamping `x` between `[edge0, edge1]`. This caused `chipMask` to evaluate to `0.60–0.80` on 100% of pixels (turning the hull and spine into dark metallic chrome: `armor_detail` `bright_patch` dropped to `[65, 59, 55]`) and `seamGroove` to evaluate to `0.998` everywhere. Replacing every call with `SmoothRange(edge0, edge1, x)` (verified in Python prior to re-render: `albedo` mean `0.80`, `p05=0.45`, `p95=1.00`; `metal` median `0.09`, `p95=0.83` on edge chips; `rough` median `0.69`, `p05=0.38`, `p95=0.88`; `ao` mean `0.84`) immediately restored chalky sunlit orbital paint with localized wear.

## Validation evidence

Unity ghost-ring lookdev (`tools/unity-validation/run_ghost_ring_lookdev.sh`): exit status `0`, zero C# errors or exceptions.

```text
GhostRingLookdev tuned renderers=10819 slots=18149 material variants=921 aged meshes=3917 polar uv meshes=624 authored uv source meshes=464 (polar/planar weathering override)
GhostRingLookdev bounds center=(0,0,0) size=(129.888,143.12,231.5)
```

Full-frame A/B diff and armor-mask mean RGB stats against review-053 (`9ce9d7a`) baseline renders in `/tmp/ghost-ring-review054-baseline/`:

```text
reference_axis  : changed_px(>8)= 232553 (14.5%)  (>24)= 156533 (9.8%)   | armor_px base=[158.2 144.7 115.2] cand=[152.4 143.6 131.5]
hero            : changed_px(>8)= 260611 (16.3%)  (>24)= 170940 (10.7%)  | armor_px base=[163.5 148.6 118.4] cand=[148.6 139.5 125.8]
armor_detail    : changed_px(>8)= 846382 (52.9%)  (>24)= 582583 (36.4%)  | armor_px base=[177.7 160.8 125.9] cand=[158.8 149.2 136.4]
iso             : changed_px(>8)= 188029 (11.8%)  (>24)=  90549 (5.7%)   | armor_px base=[184.6 174.1 151.3] cand=[170.2 163.1 150.4]
```

Screenshots inspected:

- `build/unity-validation/screenshots/ghost_ring_unity_reference_axis.png`
- `build/unity-validation/screenshots/ghost_ring_unity_hero.png`
- `build/unity-validation/screenshots/ghost_ring_unity_iso.png`
- `build/unity-validation/screenshots/ghost_ring_unity_armor_detail.png`
- `build/unity-validation/screenshots/ghost_ring_unity_tank_close.png`
- `build/unity-validation/screenshots/ghost_ring_unity_habitat_arc.png`
- `build/unity-validation/screenshots/ghost_ring_unity_openarc_close.png`

Temporary A/B comparison composites inspected (`/tmp/review054_ab_reference_axis.png`, `/tmp/review054_ab_hero.png`, `/tmp/review054_ab_armor_detail.png`, `/tmp/review054_ab_iso.png`, `/tmp/review054_armor_zoom3.png`). They are local inspection artifacts only and are not committed.

## Visual assessment against Reference-01

Clear improvements:

- Across `reference_axis`, `hero`, `iso`, `armor_detail`, `tank_close`, `habitat_arc` and `openarc_close`, the continuous ring armor and spine cladding jumped decisively from flat khaki cardboard slabs to weathered, sun-bleached chalky off-white/cool-grey plating (`B` channel lifted cleanly relative to `R/G` across every view).
- In `armor_detail` and its `2×` zoom crop, brick-staggered polar seams, rivets, dark soot halos, burnt-umber rust drips, bare-metal glinting edge chips, recessed normal seams and AO all render cleanly with zero orange-peel noise, zero `±π` seam artifacts, and zero false-emissive `*_light` panels.
- Oxidized brass tanks, habitat clusters, planter vegetation, warm windows and dark trusses remain clean and cohesive with no unintended darkening.

Honest remaining gaps:

1. **Wide-distance contrast / cobblestone read**: At hero/axial distance (`reference_axis`, `hero`), the brick-staggered seam grooves and seam-hugging grime halos read slightly heavy and high-frequency compared to the finer, subtler weathered white plating in `references/01-Ghost-Fleet.png`.
2. **Smooth outer-rim strips**: In `hero.png`, narrow smooth tan bands remain visible on portions of the middle ring outer edge (un-textured or grazing reflection regions), creating a slight transition seam against adjacent weathered front plates.
3. **Environment & silhouette**: The procedural Earth ocean/cloud backdrop, atmosphere limb glow, deep torn battle-damage silhouettes, cinematic sun glare and bespoke painted markings (e.g. `GF-731`) remain far below Reference-01 final quality.

## Recommended next pass

1. Soften the wide-distance cobblestone read: dial back `seamHalo`/groove darkening and `grimeStrength` slightly on `ArmorPrimary`/`SpineHull`, increase panel scale slightly (or break up seam uniformity with longer macro clean patches), and verify the remaining smooth outer-rim strip material classification in `hero.png`.
2. Consider adding broader scaffold bridges/riser ladders between neighboring open-arc terrace clusters, or upgrading the validation Earth/atmosphere backdrop for `reference_axis`/`hero` comparison quality.
