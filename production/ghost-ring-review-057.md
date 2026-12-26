# Ghost-ring review 057 — Stenciled `GF-731` flank band, open-arc scaffold bridges, broken-cumulus Earth, distant Ghost Fleet & ref-01 hero framing

Date: 2026-12-26
Branch: `modeling/ghost-ring`
Baseline commit: `46713d0` (`ghost-ring-review-056.md`)
Scope: Combined Sculta hard-surface refinement + Unity validation lookdev pass.

## Authoritative changes

### 1. Sculta hard-surface updates (`assets/sculta/ghost_ring_assembly_validation.sculta`)
- Reoriented `_spine_strip_bay_rots` from `[0, 90, 180, 270]` to diagonal deck-seam azimuths `[35, 145, 215, 325]` so lateral spine flanks stay clear for the `GF-731` marking panels.
- Converted `_spine_id_band_proto` into two bold longitudinal flank panels on the `y = 64.8` thick spine bay (`rim_panel(5.29, -16.5, 16.5, -4.65, 4.65, 0.09) | unwrap()`, `rot = [(0,0,0), (0,180,0)]`, 9.3 m axial × 3.05 m circumferential).
- Added 9 sparse open-arc inter-terrace scaffold catwalk bridges + vertical riser ladders (`assembly_open_terrace_scaffold_bridge`, spanning `r = 50.35..55.85` to solidly overlap inner/mid/outer open decks) with dark weathered steel (`assembly_open_scaffold_steel`) and industrial safety-ochre handrails (`assembly_open_scaffold_rail_ochre`), staggered across all 3 rings (`insts=10855 -> 10860`, net `+5`: `+9` bridges, `-4` ID band segments).

### 2. Procedural stencil PBR & Earth upgrade (`tools/unity-validation/Editor/ValidationProceduralAgingUtility.cs`)
Preserved all existing public method signatures used by `ReferenceTwoSameAngleShot.cs` and `ValidationRunner.cs`.
- Added `CreateSpineFlankStencilUvMesh(Mesh source, bool flip180)`: normalizes `(z, y)` bounds per flank with mirrored `(u, v)` sign flip for the `180°` instance so BOTH lateral flanks read **upright and left-to-right**.
- Added `CreateSpineIdBandWeatheringSet(string namePrefix, int seed)` (`1024×512` `Clamp`, `anisoLevel = 8`, `ProceduralWeatheringSet`):
  - Off-white hull trim borders, thin dark pin-stripes, industrial hazard-ochre center band `(0.84, 0.58, 0.16)`;
  - Crisp rasterized black painted **hazard warning triangle (`⚠`)** + bold block-stencil **`GF-731`** + right-edge service bar accents;
  - Panel seams, rivets, domain-warped orbital soot streaks, rust runoff, and bare-steel paint chips wearing across both ochre band and stencil lettering (with matching `MetallicRoughness`, `Normal`, and `Occlusion` maps using `SmoothRange`).
- Upgraded `CreateValidationEarthTexture()` with ridged billowed broken-cumulus octaves (`ridge32`, `ridge64`, `puff128`, `puff256`), sharper cloud breakup, richer sapphire ocean (`0.012, 0.095, 0.340` -> `0.030, 0.250, 0.560`), and broader turquoise coastal shoals (`0.050, 0.540, 0.720`).

### 3. Lookdev, distant fleet & framing (`tools/unity-validation/Editor/GhostRingLookdevShot.cs`)
- Wired `SpineIdBand` into `AgingTextures` / `ApplyAgingTextureSet` with exact identity UV transform `(1, 1, 0, 0)` and `tuned = Color.white` so borders stay off-white and `⚠ GF-731` stays centered without tiling or shifting.
- Added `open_scaffold_rail_ochre` and `open_scaffold_steel` material tuning.
- Added `CreateDistantGhostFleet(GameObject root)` with 2 simplified sister-station silhouettes (`distant_sister_a` at `(-18, 118, 405)` scale `0.28`, `distant_sister_b` at `(-56, 46, 495)` scale `0.18`; shadowless matte pale-grey URP primitives).
- Calibrated after pass 1 caught UV-pole rotation & 2:1 cloud stretching (`Euler(14,36,16)` + `ST=(2.8,1.4)` caused diagonal stripes): restored `earth.transform.rotation = Quaternion.Euler(90, 0, 0)` and isotropic `ST = (2.8, 2.8, 0.18, 0.22)` matching the `2:1` equirectangular map, relocated distant sister stations cleanly into upper-left sky of `ref01_framing`, and tuned `ghost_ring_unity_ref01_framing.png` to `(-96, 18, -142) -> (0, -4, 14)`, `fov = 48`. All 8 baseline cameras remained unchanged.

## Validation results

### Sculta strict validation
- `sculta eval --strict --critique --scene --out build/sculta/ghost_ring_assembly_validation.glb assets/sculta/ghost_ring_assembly_validation.sculta`:
  - `OK [405.04ms] parts=10 insts=10860`
  - `FLOATING_SHELL=42`, `THIN_WALL=1`, `GRAZING_GAP=7`, `PART_INTERSECTION=1160` — **0 new warnings**, **0** `spine_strip`/`spine_id_band`/`open_scaffold` local warnings.
- `tools/validate_sculta_assets.sh`: exit `0`, all 45 `.sculta` assets `WT=ok`, `NM=0`.

### Unity lookdev render
- First run caught duplicate `StencilF/7/3/1` definitions left by an edit-tool match in `ValidationProceduralAgingUtility.cs`; deduped cleanly and re-ran.
- Final `tools/unity-validation/run_ghost_ring_lookdev.sh`: exit `0`, zero C#/shader compiler errors; `StarfieldDome`, `InnerRayleighRim`, `OuterAtmosphereHalo` all compiled cleanly.
- Counts: `tuned renderers=10870 slots=18251 material variants=931 aged meshes=4157 polar uv meshes=822 authored uv source meshes=466`.

### Quantitative A/B diff vs review-056 (`/tmp/ghost-ring-review057-baseline/`)

| Shot | Changed px (`>8`) | Mean RGB (056 -> 057) |
|---|---|---|
| `ghost_ring_unity_ref01_framing.png` | `878830` (`54.9%`) | `[31.3, 36.7, 45.6]` -> `[29.4, 36.7, 48.4]` |
| `ghost_ring_unity_reference_axis.png` | `308262` (`19.3%`) | `[42.2, 49.0, 57.8]` -> `[35.8, 44.1, 56.3]` |
| `ghost_ring_unity_hero.png` | `392236` (`24.5%`) | `[58.3, 64.7, 73.7]` -> `[46.8, 52.5, 66.4]` |
| `ghost_ring_unity_iso.png` | `385046` (`24.1%`) | `[40.1, 48.7, 59.8]` -> `[26.5, 34.0, 51.2]` |
| `ghost_ring_unity_openarc_close.png` | `365877` (`22.9%`) | `[34.9, 46.6, 62.7]` -> `[38.9, 49.4, 67.9]` |
| `ghost_ring_unity_habitat_arc.png` | `489153` (`30.6%`) | `[73.3, 81.4, 96.2]` -> `[65.4, 75.0, 97.6]` |
| `ghost_ring_unity_service_detail.png` | `739068` (`46.2%`) | `[103.8, 109.4, 124.0]` -> `[69.3, 79.8, 112.2]` |

## Visual comparison & honest remaining gaps

Inspected against `references/01-Ghost-Fleet.png` and close-up crops (`/tmp/review057_gf731_ref01.png`, `/tmp/review057_gf731_openarc.png`, `/tmp/review057_gf731_hero.png`):
- **Verified**: `⚠ GF-731` reads **upright and left-to-right** on BOTH the `-X` flank (`ref01_framing.png`, `hero.png`) and the `+X` flank (`openarc_close.png`), framed cleanly by diagonal warm amber strip-light channels.
- **Verified**: `ref01_framing.png` now frames the thick ochre-banded `GF-731` spine bay, all 3 receding rings, both distant ghost-fleet sister stations in upper-left deep space, the curved Rayleigh Earth horizon, and pinpoint `4096×2048` stars.
- **Verified**: Restoring `Euler(90, 0, 0)` + isotropic `ST=(2.8, 2.8, 0.18, 0.22)` eliminated diagonal cloud stretching and shows crisp broken white clouds + swirling cyclone spiral in `hero.png` and `reference_axis.png`.
- **Remaining gaps**:
  1. On the `+X` flank (`openarc_close.png`), an existing spine service-module box overlaps the upper-left corner of the `⚠ GF-731` panel (minor visual occlusion; the `-X` hero flank in `ref01_framing.png` is clean except for one thin vertical seam strap between `3` and `1`).
  2. In `iso.png`, `distant_sister_a` clips slightly at the very top-right frame corner.
  3. The two distant sister stations are lightweight geometric silhouettes (no detailed spine cladding or glowing practicals).
  4. Procedural Earth clouds still read simpler than photographic ISS archipelago/cumulus imagery, and Reference-01 foreground elements (EVA gloved hand on yellow rail, tether cable) remain outside this checkpoint.
