# Ghost-ring review 056 — Spine strip lights, hazard ID band, starfield dome, vegetation/Bloom calibration & Reference-01 framing

Date: 2026-12-26
Branch: `modeling/ghost-ring`
Baseline commit: `68275c9` (`ghost-ring-review-055.md`)
Scope: Combined Sculta hard-surface spine addition + Unity validation lookdev pass.

## Authoritative changes

### 1. Sculta hard-surface spine additions (`assets/sculta/ghost_ring_assembly_validation.sculta`)
Appended three connected, watertight parametric assemblies (+46 instances total, `insts=10809 -> 10855`):
- **`assembly_spine_strip_light_bay`** (16 instances at `y in [-64.8, -21.6, 21.6, 64.8]`, `deg in [0, 90, 180, 270]`): recessed dark steel housing (`box(0.32, 8.80, 0.44, at=(5.22, 0, 0))`) + 4 warm amber emissive lens segments (`box(0.10, 1.75, 0.24, at=(5.36, yy, 0))`, overlapping `>0.03m`).
- **`assembly_spine_core_strip_light`** (24 instances on exposed bay cores at `y in [-32.6, -10.6, 10.6, 32.6, 53.8, 75.8]`, `deg in [45, 135, 225, 315]`): recessed housing (`box(0.28, 5.40, 0.36, at=(4.24, 0, 0))`) + 3 warm amber emissive segments (`box(0.10, 1.35, 0.20, at=(4.36, yy, 0))`).
- **`assembly_spine_id_band`** (6 curved segments at thick spine bay `y = 64.8`, `deg in [30, 90, 150, 210, 270, 330]`): `rim_panel(5.285, -28.0, 28.0, -4.60, -2.00, 0.09) | unwrap()` with weathered hazard-ochre surface (`assembly_spine_id_band_ochre`) and dark steel rim (`assembly_spine_id_band_edge`).

### 2. Procedural textures (`tools/unity-validation/Editor/ValidationProceduralAgingUtility.cs`)
Preserved all existing public method signatures used by `ReferenceTwoSameAngleShot.cs` and `ValidationRunner.cs`.
- Raised `cleanRough` in `CreateHullArmorWeatheringSet` from `0.62..0.72` to `0.68..0.78` so sunlit painted armor resists broad specular blowout.
- Refined `CreateValidationEarthTexture()`:
  - Replaced the sharp cyclone `eyeCut` pinhole with `eyeSoft = 0.58f + 0.42f * SmoothRange(0.02f, 0.26f, rNorm)` to eliminate the dark dot seen behind the front ring in review-055 `hero.png`.
  - Weighted high-frequency cloud octaves (`16..256`) slightly higher, sharpened wisps (`SmoothRange(0.555f, 0.705f, cloudDensity)`), and broadened turquoise shallow coastal shelves (`0.53..0.67`).
- Added `CreateValidationStarfieldTexture()` (`4096×2048`, `RGBA32`, `mipChain = false` so 1px pinpoint stars remain crisp instead of vanishing into lower mips, ~3000 stars with blue-white / warm-white / pale-gold temperature variation and rare ultra-faint cross halos above `lumRand > 0.992`).

### 3. Lookdev, lighting & framing (`tools/unity-validation/Editor/GhostRingLookdevShot.cs`)
- Added `isSpineIdBand` classification (`SpineHull` planar UV weathering, hazard ochre `0.78, 0.54, 0.16`, PBR factors kept near `0.70..0.82` metallic / `0.03..0.07` smoothness so `MetallicRoughness` drives paint wear).
- Expanded `isSpineCladding` to cover `spine_casing_worn`, `spine_taper_ivory`, `spine_tile_light/mid`, `spine_variant_tile_light`, and `bay_core_tile_light/mid/worn`, separating sunlit ivory/light cladding (`0.70..0.86`) from weathered mid/worn steel (`0.50..0.64`).
- Rebalanced neon lime-green vegetation to natural olive/moss/cypress greenery (`_Smoothness = 0.14f`).
- Restrained the 12 habitat point lights (`intensity 560/380 -> 95/68`, `range 18 -> 14`) to remove peach blowouts, and added 6 subtle warm amber spine practical lights (`z in [-64.8, -21.6, 21.6]`, `range = 11`, `intensity = 42`).
- Raised `Bloom` threshold from `0.72` to `1.18` (`intensity = 0.52`, `scatter = 0.55`) so sunlit off-white hull paint no longer blooms.
- Calibrated `spine_strip_light_warm` / `spine_core_strip_light_warm` emission after pass 1 caught ACES white-out at `5.2..7.5` boost: locked to saturated amber (`tuned = (1.0, 0.44, 0.08)`, `emission = (1.0, 0.34, 0.035) * 2.4..3.2`).
- Added procedural `Hidden/DeepOrbit/StarfieldDome` (`96×48` `Cull Front` sky dome, `localScale = 3400`, `farClipPlane = 2600`).
- Added 9th camera `ghost_ring_unity_ref01_framing.png` (calibrated to `bounds.center + (-92, 26, -158) -> (4, 0, 18)`, `fov = 48`) framing the thick ochre-banded spine bay, all 3 receding rings, Earth horizon, and starfield together while keeping all 8 existing cameras unchanged.

## Validation results

### Sculta strict validation
- `sculta eval --strict --critique --scene --out build/sculta/ghost_ring_assembly_validation.glb assets/sculta/ghost_ring_assembly_validation.sculta`:
  - `OK [399.64ms] parts=10 insts=10855` (`+46` instances)
  - `FLOATING_SHELL=42`, `THIN_WALL=1`, `GRAZING_GAP=7`, `PART_INTERSECTION=1160` — **0 new warnings**, **0** `spine_strip`/`spine_id_band` local warnings.
- `tools/validate_sculta_assets.sh`: exit `0`, all 45 `.sculta` assets `WT=ok`, `NM=0`.

### Unity lookdev render
- `tools/unity-validation/run_ghost_ring_lookdev.sh`: exit `0`, zero C#/shader compiler errors.
- Compiled URP shaders confirmed in log:
  - `Hidden/DeepOrbit/StarfieldDome`
  - `Hidden/DeepOrbit/InnerRayleighRim`
  - `Hidden/DeepOrbit/OuterAtmosphereHalo`
- Counts: `tuned renderers=10865 (+46) slots=18241 material variants=929 aged meshes=4161 (+46) polar uv meshes=822 authored uv source meshes=470 (+6)`.

### Quantitative A/B diff vs review-055 (`/tmp/ghost-ring-review056-baseline/`)

| Shot | Changed px (`>8`) | Mean RGB (055 -> 056) |
|---|---|---|
| `ghost_ring_unity_reference_axis.png` | `383700` (`24.0%`) | `[49.7, 55.1, 62.6]` -> `[42.2, 49.0, 57.8]` |
| `ghost_ring_unity_hero.png` | `505648` (`31.6%`) | `[65.2, 70.3, 78.1]` -> `[58.3, 64.7, 73.7]` |
| `ghost_ring_unity_iso.png` | `424567` (`26.5%`) | `[46.5, 53.8, 63.8]` -> `[40.1, 48.7, 59.8]` |
| `ghost_ring_unity_openarc_close.png` | `463721` (`29.0%`) | `[38.0, 48.7, 64.3]` -> `[34.9, 46.6, 62.7]` |
| `ghost_ring_unity_service_detail.png` | `972349` (`60.8%`) | `[130.0, 134.4, 142.6]` -> `[103.8, 109.4, 124.0]` |
| `ghost_ring_unity_armor_detail.png` | `503293` (`31.5%`) | `[92.8, 96.2, 99.0]` -> `[88.0, 92.0, 95.1]` |
| `ghost_ring_unity_tank_close.png` | `371538` (`23.2%`) | `[86.1, 87.9, 87.8]` -> `[80.2, 82.5, 82.7]` |

## Visual comparison & honest remaining gaps

Inspected against `references/01-Ghost-Fleet.png` and review-055 baseline crops:
- **Improved**: Thick spine bay now features weathered hazard-ochre ID banding and crisp amber strip-light runs matching the warm bounce light on neighboring hull casing; sunlit middle-ring outer rim Bloom glare is eliminated; vegetation now reads as natural olive/moss greenery; cyclone eye pinhole dot is gone; pinpoint `4096×2048` stars sit naturally behind the curved Rayleigh Earth limb; `ref01_framing.png` frames the full 3-ring composition cleanly.
- **Remaining gaps**:
  1. Procedural Earth clouds still lack the photographic multi-scale broken-cumulus sharpness and archipelago detail of `references/01-Ghost-Fleet.png`.
  2. Spine bay markings are color banding only; no physical `GF-731` stenciled decal/geometry sits on the thick bay yet (though `gf731_wayfinding_kit.sculta` exists in the repo for future integration).
  3. Reference-01 foreground/context elements (EVA gloved hand on yellow rail, tether cable, distant ghost-fleet silhouettes, open-arc scaffold bridges/riser ladders) remain outside this checkpoint.
  4. In `openarc_close.png`, the bright orange warm bounce point lights sit cleanly near the strip housings, though future production lighting should swap broad point lights for soft area/spot fixtures or baked emissive GI.
