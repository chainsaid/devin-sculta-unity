# Asset review 030 — reference-02 validation-only visual convergence and mouth damage cable correction

- Date: 2026-12-24 local validation round; machine-report timestamps remain UTC
- Authoritative source changed this phase:
  - `assets/sculta/docking_mouth_armor_collar.sculta`
- Validation-only implementation changed this phase:
  - `tools/unity-validation/Editor/ReferenceTwoSameAngleShot.cs`
- Generated review artifacts: ignored `build/sculta/*.glb`, `build/sculta/*.png`, `build/sculta/*.log`
- Unity validation counterpart: `production/unity-validation-011.md`

## Scope

This is the fifth-phase reference-02 continuation. Phase 4 had established the full-frame padded-glove read, but the complete image still looked like a clean, flat, modular low-polygon validation assembly. This phase therefore prioritizes **validation-only visual convergence / lookdev**:

1. same-angle-only URP post-processing;
2. selective lighting separation for the right GF-731 hull, mouth collar, tunnel interior, pilot and planet;
3. deterministic procedural preview aging despite the production meshes having no UV coordinates;
4. limited high-value structural correction where the lookdev pass exposed a readability failure.

The fixed same-angle camera/composition is unchanged: position `(0, 1.170, -0.900)`, target `(0, 1.120, 7.4)`, FOV `69`, output `1600 × 900`.

Sculta remains the exclusive production modeling tool. No Blender or external texture assets were used. The `.sculta` masters remain authoritative. All lighting, post-processing, generated UVs, generated textures, material copies and per-renderer variation described here are disposable Unity validation preview treatment, **not** a production texture/decal/material phase.

## Production geometry versus validation-only treatment

### Authoritative production geometry changed

Only one production master changed:

- `assets/sculta/docking_mouth_armor_collar.sculta`

The existing black and red damaged service cables were reposed as longer inward drooping lines and slightly thickened. This was not a new prop batch: it corrected damage geometry that already existed but was too short, too dark, and mostly hidden behind the canopy frame in the established seated view.

Final cable evidence:

- black cable: `V=84 F=74 WT=ok NM=0`, bbox `[0.56,-0.85,0.37]..[1.74,-0.38,2.41]`;
- red cable: `V=60 F=50 WT=ok NM=0`, bbox `[1.00,-0.80,0.61]..[1.97,-0.42,1.97]`;
- `clearance(damage_hanging_black_cable,damage_pipe_tail_copper)`: `CLEAR min_dist=0.0159`.

The cable/insulation intersections reported by lint are treated as intentional emergence from the torn insulation/service bay. They are documented validation intersections, not watertight or manifold failures.

### Validation-only preview treatment changed

Everything below exists only inside the disposable Unity validation composition:

- URP post-processing volume and camera post-processing enablement;
- dedicated hull/mouth lighting layers and intensities;
- generated planar UV copies of imported meshes;
- deterministic procedural grime textures;
- per-renderer material clones and texture assignment;
- selective validation smoothness/metallic/value adjustment;
- generated earth ocean/cloud texture;
- reduced opacity of the coarse geometric cirrus strips.

None of that is written back into `.sculta`, GLB production materials, or a reusable production texture pipeline.

## Strict validation status

After the final `.sculta` edit, `tools/validate_sculta_assets.sh` completed with exit status `0` for all **33** masters. A scan of all generated strict logs found **zero** parts with `WT` other than `ok` or `NM` other than zero.

| Asset | Sculta strict result | Parts | Instances | Generated GLB size | GLB nodes / mesh nodes | Unique meshes / primitives | GLB materials |
|---|---:|---:|---:|---:|---:|---:|---:|
| `docking_mouth_armor_collar` | pass | 27 | 226 | 300,040 bytes | 281 / 253 | 49 / 300 | 47 |
| `gf731_hull_service_wall` | pass, unchanged this phase | 56 | 126 | 317,064 bytes | 221 / 182 | 74 / 182 | 49 |
| `docking_tunnel_midsection` | pass, unchanged this phase | 29 | 238 | 302,480 bytes | 296 / 267 | 72 / 267 | 56 |
| `cockpit_console_canopy` | pass, unchanged this phase | 128 | 307 | 994,776 bytes | 538 / 435 | 173 / 447 | 78 |
| `pilot_station_crew` | pass, unchanged this phase | 51 | 84 | 258,616 bytes | 190 / 135 | 58 / 135 | 33 |

For the mouth collar, final lint output contains many documented `PART_INTERSECTION` records. They remain concentrated in intentional pressure-collar layering, armor panels bedding into backing structure, exposed ribs/anchors entering the damaged bay, fasteners and service hardware seating into the collar, and the damaged cables/insulation emerging through the tear. Strict watertight/non-manifold status is clean.

## Why procedural aging required generated UVs

Inspection of the imported GLB primitive attributes showed that the relevant production meshes contain `POSITION` and `NORMAL` but no UV coordinate primitives:

- `gf731_hull_service_wall`: 0 UV-bearing primitives out of 74;
- `docking_mouth_armor_collar`: zero UV-bearing primitives in direct inspection; the final batch report records 300 imported primitives after instancing;
- `docking_tunnel_midsection`: 0 out of 72 mesh definitions / 267 imported primitives;
- `cockpit_console_canopy`: 0 UV-bearing mesh primitives;
- `pilot_station_crew`: 0 UV-bearing mesh primitives.

Therefore ordinary UV-mapped bitmap textures could not meaningfully be assigned. The validation script now copies imported meshes in memory, generates planar UVs from local vertex positions projected along the dominant normal axis, and assigns deterministic generated noise textures to validation material clones. The original imported mesh assets and production GLBs are not modified.

The generated preview textures use tileable value noise at several frequencies, broad blotches, directional streak masks and sparse fine scratches. Three strengths are used:

- heavy exterior/hull/mouth grime;
- medium tunnel/service grime;
- subtle cockpit grime.

The first implementation was too fine and read like uniform sensor noise. The accepted revision broadened the exterior UV scale and reduced the high-frequency component, so the right hull now shows broad weathered patches/streaks rather than flat color or pixel noise.

## Lighting and post-processing treatment

The same-angle camera now enables URP post-processing through `UniversalAdditionalCameraData`. A global validation volume is created only in this composition and uses restrained settings:

- ACES tonemapping;
- positive but moderate post-exposure;
- increased contrast and slight saturation reduction;
- restrained bloom for practicals/emissives;
- mild vignette;
- very thin film grain.

Lighting separation now uses dedicated validation layers rather than uniformly brightening the whole frame:

- hull service wall on its own layer with a warm directional key at intensity `2.30` and reduced shadow strength;
- mouth ring/collar on a separate exterior-mouth layer with a warm directional key at intensity `2.00`;
- tunnel interior remains separately warm/cool with stronger practical contrast and selected shadowed point sources;
- pilot cloth key remains soft and lateral;
- planet lighting was restrained after an initial overly saturated blue result.

The established camera, framing and asset placement were not changed.

## Visual iteration record

The phase used multiple complete `reference02_same_angle.png` renders. Macro crops were diagnostic only; acceptance was based on the full frame.

1. **Post/lighting proof:** ACES, bloom, contrast, vignette and grain rendered successfully in the batch/offscreen same-angle path. The first result improved depth but remained flat and too dark on the hull/mouth.
2. **First procedural aging pass:** aging was technically active across thousands of validation mesh copies, but the noise was too fine and visually close to sensor grain. Mouth materials also were not yet classified with the tunnel/exterior treatment.
3. **Mouth/material classification pass:** including the mouth in tunnel tuning initially made it too dark. Selective reflectivity was added for steel/copper/hoop/rib/liner/rail/pipe materials.
4. **Exterior key correction:** stronger dedicated hull/mouth sun keys restored reference-like exterior contrast without changing the fixed composition. This was the first clearly substantive lighting improvement.
5. **Cable visibility correction:** the first longer cable revision still projected behind the right canopy frame. Projection diagnostics showed the cable interval at viewport-X roughly `[0.62,0.70]`; after swinging the authoritative cable geometry inward, the final interval is approximately `[0.55,0.692]`, making the damaged service lines visible in the aperture.
6. **Earth/exterior refinement:** exterior cargo/ring fragments joined the procedural aging pass; the flat planet base color was replaced with a generated ocean/cloud texture and the coarse geometric cirrus overlays were reduced.

The final image was inspected as a complete 1600×900 frame. It does not show runaway bloom, haze, blur or a strong color cast. Bloom remains localized around practical/emissive elements.

## Objective tonal comparison

Luminance statistics over the full 1600×900 frame, using simple linearized PNG luminance rather than a color-managed scene measurement:

| Image | Mean | p10 | p90 | Std dev |
|---|---:|---:|---:|---:|
| phase-4 final | `0.1484` | `0.0039` | `0.3059` | `0.1227` |
| phase-5 final | `0.1536` | `0.0000` | `0.4549` | `0.1821` |
| reference | `0.2546` | `0.0588` | `0.5608` | `0.1988` |

The important change is not mean brightness: the scene remains intentionally dark. The improvement is highlight/dynamic-range separation, visible in the p90 increase from `0.3059` to `0.4549` and the standard-deviation increase from `0.1227` to `0.1821`. The final image is still darker and less tonally rich than the reference.

Final same-angle log summary: **453 shared materials scanned, 385 tuned, 68 luminous skipped/categorized, 5,083 piecewise variants, 4,910 procedural-aging mesh assignments**. These counts measure validation-scene copies/assignments only.

## Visual result: honest judgment

The final image is materially improved over phase 4 at first glance:

- the right GF-731 hull is no longer a flat dim beige wall; it has stronger sunlight, broader dirty patches/streaks and clearer panel separation;
- the mouth ring/collar has warmer exterior contrast and more visible damaged service-line silhouettes;
- the tunnel interior has stronger warm/cool cadence, some specular separation and less perfectly clean panel color;
- the exterior ring/cargo fragments are less uniformly clean;
- the cockpit foreground remains dark but now sits in a higher-contrast frame instead of reading as the entire image's flat validation baseline;
- bloom/vignette/ACES provide modest cinematic cohesion without hiding geometry.

This is still not close to final production lookdev. The image remains visibly lower-polygon, cleaner, sharper-edged and more modular than `references/02-Docking-Approach.png`.

## Remaining gaps

- Procedural planar UVs are validation-only and can produce projection seams, stretched noise or inconsistent direction across complex parts.
- The generated grime is multiply-only color variation; it is not a real production PBR texture set with authored albedo, roughness, normal, AO, edge wear, decals or dirt masks.
- There are no reflection probes, volumetric fog/atmosphere, ray-traced/screen-space reflections, contact shadows, ambient occlusion solution or production cinematic lighting rig.
- The tunnel still repeats every `0.98 m` and remains structurally cleaner/more regular than the reference.
- The mouth cables are rigid hard-surface tubes, not simulated flexible wires; they establish silhouette only.
- The right GF-731 wall remains a flat service-wall slice rather than a curved fuselage shell.
- Earth remains a simple geometric/spherical validation approximation with generated color variation, not volumetric atmosphere or final cloud cover.
- The exterior station/ring/debris field remains much sparser than the reference.
- Cockpit console/HUD/glass remain validation geometry/materials; no final shader, scanline, smudge, reflection, label/decal or font system is present.
- Gloves were not further micro-sculpted in this phase and remain simplified validation-grade padded forms.
- No production texture/decal phase, collision validation, hand rig, cable dynamics or gameplay validation is claimed.
