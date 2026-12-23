# Unity validation 012 — reference-02 repetition/aging/hull/canopy/earth convergence

- Date: 2026-12-24 local validation round; machine-report timestamps remain UTC
- Validation command: `tools/unity-validation/run_validation.sh`
- Final full-validation machine-report timestamp: `2026-12-23T20:49:41Z`
- Machine report: `build/unity-validation/reports/validation-report.json`
- Screenshot directory: `build/unity-validation/screenshots/`
- Repeatable same-angle command: `tools/unity-validation/run_reference02_same_angle.sh`
- Final same-angle render: `build/unity-validation/screenshots/reference02_same_angle.png`
- Final same-angle file size after the last render: `1,147,578 bytes`, `1600 × 900`

## Scope and current result

This twelfth rendered Unity validation pass integrates the sixth-phase reference-02 work documented in `production/asset-review-031.md`:

1. validation-only procedural aging rewritten to reduce directional wood-grain/sensor-noise artifacts;
2. repeated tunnel service-dressing arrangement with staggered visibility masks, rotations, light variation and per-module value differences;
3. two authoritative but small tunnel service-occlusion cable/drop additions;
4. one authoritative GF-731 recessed panel-seam seating correction;
5. validation-only hull scale/yaw/material treatment, softer generated Earth treatment, very low-alpha canopy glazing and tighter bloom.

The final full validation run imported **33 GLBs**, built **42 validation scenes**, rendered **178 PNG screenshots**, wrote **57 numerical measurements** and recorded **15 articulation/pivot results**. All 42 scenes completed with status `ok`; Unity exited with status `0`.

The full validation runner does not leave `reference02_same_angle.png` in the screenshot directory. After the successful full run, `tools/unity-validation/run_reference02_same_angle.sh` was rerun and completed with exit status `0`, restoring the final same-angle PNG listed above.

Environment reported by the final full run:

| Item | Value |
|---|---|
| Unity editor | `6000.6.0f1` |
| glTFast | `6.22.0` |
| Universal Render Pipeline | `17.6.0` |
| Render pipeline asset | `PC_RPAsset` |
| Color space | Linear |
| Quality level | `PC` |
| Unity project | `build/unity-validation/DeepOrbitValidation` |

All 33 assets report successful copy, SHA-256 match and editor import. Totals across the batch are zero missing material slots, zero missing/error shaders, zero missing scripts, zero material-slot-count mismatches, zero mixed winding meshes and zero inverted winding meshes. All 33 exact axis-size checks pass: Unity world-space vertex bounds match source glTF dimensions within the 6 mm validation tolerance.

## Import health for reference-02 assets

| Asset | Unity/glTF-axis measured size X × Y × Z | Unity transforms | Mesh renderers | Unique meshes | Unity unique materials | Winding diagnostic consistent/mixed/inverted | Import health |
|---|---|---:|---:|---:|---:|---|---|
| `docking_mouth_armor_collar` | `6.476000 × 6.414429 × 1.276409 m` | 281 | 253 | 49 | 47 | `49/0/0` | pass |
| `gf731_hull_service_wall` | `7.360000 × 4.560000 × 0.752494 m` | 221 | 182 | 74 | 49 | `74/0/0` | pass |
| `docking_tunnel_midsection` | `5.454000 × 5.440000 × 0.980000 m` | 296 | 267 | 72 | 56 | `72/0/0` | pass |
| `docking_tunnel_service_dressing` | `4.462000 × 4.477000 × 0.875131 m` | 149 | 118 | 54 | 37 | `54/0/0` | pass |
| `cockpit_console_canopy` | `1.512000 × 1.750500 × 1.878000 m` | 538 | 435 | 173 | 77 | `173/0/0` | pass |
| `pilot_station_crew` | `1.233445 × 1.009122 × 0.789913 m` | 190 | 135 | 58 | 32 | `58/0/0` | pass |

For all six: copied byte counts match, SHA-256 hashes match, editor import succeeds, material slots exist, shaders resolve through `Shader Graphs/glTF-pbrMetallicRoughness`, no scripts are missing, and exact transform counts match glTF node counts. The manufacturing hierarchy survives into Unity.

## Reference-02 same-angle integration

The final main output remains:

- `build/unity-validation/screenshots/reference02_same_angle.png`

Final repeatable camera baseline:

- position `(0, 1.170, -0.900)`;
- target `(0, 1.120, 7.4)`;
- field of view `69` degrees;
- render size `1600 × 900`.

The established cockpit/pilot/tunnel/mouth/hull/exterior placement is intact. No camera change was made in phase 6.

Final same-angle composition details relevant to this phase:

- all **15** repeated tunnel midsections remain on exact `0.98 m` pitch;
- all **15** now instantiate production service dressing, but validation-only visibility masks stagger pipes, cable trays, ducts, walkway, floor panels, patch panels and work lights;
- pipe/tray/duct groups receive small deterministic rotations around the tunnel axis;
- tunnel practical positions, radii and intensities receive deterministic jitter, with selected weakened lights;
- the production hull service wall is positioned at `(3.48, 2.10, 7.15)`, yawed `-108` degrees and validation-scaled by `1.18`;
- canopy glazing is enabled at very low alpha while the HUD combiner remains hidden;
- artificial reflection-streak overlay geometry was tested and then removed before acceptance.

These transform/material/visibility choices are validation-scene treatment only, not production asset mutation.

## Validation-only aging and material variation

The final same-angle log reports:

- **464** shared materials scanned;
- **396** tuned;
- **68** luminous skipped/categorized;
- **6,199** piecewise material variants;
- **6,026** procedural-aging mesh assignments;
- **375** tunnel lamp-lens variations.

Because production meshes still do not carry authored UV coordinates, the validation script continues to copy meshes in memory and generate dominant-normal planar UVs. The phase-6 difference is the texture construction:

- domain-warped tileable fBm coordinates;
- broad blotch dominance;
- medium-frequency patch dirt;
- mixed elongated noise in two directions rather than a single directional streak field;
- reduced fine-noise and scratch contribution;
- deterministic per-renderer texture offsets and tile scales.

This substantially reduces the prior horizontal banding/wood-grain reading. It remains preview-only multiply color variation, not a production material or texture pipeline.

## Validation-only tunnel variation

Service dressing visibility is deterministic and repeatable. Continuous pipe, tray and duct systems are interrupted in different module ranges; walkways and patch panels appear only in selected modules; work lights are mostly but not uniformly present. Diagnostic drops, temporary air-line drops and loose cable loops appear at sparse module indices.

The two latter categories correspond to authoritative production geometry added in `assets/sculta/docking_tunnel_service_dressing.sculta`:

- yellow `temporary_air_line_drop` modules `3,8,12`;
- red `loose_tray_cable_loop` modules `5,11`.

Practical lights are jittered in z/x position, radius and intensity. The left practical at index `4` and the right practical at index `6` are deliberately weakened to create partial light-out pockets. Emissive lens materials receive per-renderer intensity scaling and occasional dropouts. Tunnel module material values vary approximately between `0.90` and `1.08`.

The result visibly weakens exact repetition but does not remove the underlying concentric modular structure.

## Validation-only hull, canopy, earth and post-processing

### Hull

The right hull keeps stronger sunlit separation and broader aging. The identity band preserves more ochre/yellow saturation/value so `GF-731` remains legible. The larger validation scale and angled placement make the wall crop the frame more like a nearby ship surface, but the production asset remains a flat service wall and this limitation is still visible.

### Canopy

Canopy glazing is present only as low-alpha validation material copies:

- front panes alpha `0.060`;
- side panes alpha `0.080`;
- other panes alpha `0.065`;
- edge alpha `0.22`;
- pane smoothness `0.88`;
- metallic `0`;
- shadows disabled.

This does not produce convincing reflected environment detail. An artificial reflection-streak experiment was tried and reverted because it did not read as believable canopy glass in the full frame. The HUD combiner remains hidden. Controlled bloom keeps small console lights/practicals visible without broad haze.

### Earth/exterior

The primitive Earth sphere uses a generated `512 × 256` ocean/cloud texture. The phase-6 texture uses domain-warped cloud noise, broader soft cloud masks and reduced hard detail; UV offsetting places a less uniform cloud mass toward the camera-facing limb. Reduced geometric cirrus strips still exist. The final horizon reads less like hard-edged stickers, though it remains far from volumetric atmosphere or real cloud cover.

Exterior cargo/ring fragments continue to receive the validation aging treatment. Their density and placement were not substantially changed.

### Post-processing

The same-angle post stack remains validation-only:

- ACES tonemapping;
- post-exposure `0.55`;
- contrast `20`;
- saturation `-5`;
- bloom threshold `0.78`, intensity `0.52`, scatter `0.55`;
- vignette intensity `0.17`;
- thin film grain intensity `0.065`.

Compared with phase 5, bloom is tighter. The final inspected full frame does not show runaway bloom, haze, blur or severe color cast.

## Iteration record

Multiple complete same-angle renders were inspected during the phase. Important acceptance iterations included:

- direct inspection of old versus rewritten grime textures before scene integration;
- first all-module staggered service-dressing render;
- thickened production service-line silhouettes after the first pass showed they were too thin;
- hull seam-depth correction render;
- hull scale/identity-color and earth-detail iteration;
- canopy low-alpha glazing render;
- artificial reflection-streak render, followed by reversion;
- final post-revert full-frame render;
- final rerender after the complete validation suite.

At least two required full-frame visual iterations were exceeded. The accepted result is the final complete `1600 × 900` frame, not a macro crop.

## Objective tonal comparison

Approximate Rec.709 PNG luminance statistics using the same simple full-frame measurement method as the prior validation report:

| Image | Mean luminance | p10 | p90 | Std dev |
|---|---:|---:|---:|---:|
| phase-5 final | `0.1516` | `0.0000` | `0.4488` | `0.1810` |
| phase-6 final | `0.1603` | `0.0039` | `0.4539` | `0.1773` |
| reference | `0.2537` | `0.0577` | `0.5595` | `0.1987` |

The numeric difference from phase 5 is intentionally modest: phase 6 targeted artifact quality and repetition rather than another exposure/dynamic-range push. The final image remains darker and less complex than the reference.

## Visual verdict after final inspection

The final frame was inspected after the last same-angle render. It shows substantive improvement in the targeted validation problems:

- procedural aging no longer reads primarily as horizontal wood grain or uniform sensor noise;
- tunnel repetition is visibly weakened by interrupted service runs, occlusion silhouettes and nonuniform lighting;
- the right hull reads more like a large cropped ship surface while `GF-731` remains legible;
- the panel seams are more recessed/physical;
- Earth cloud masses are softer;
- bloom is controlled;
- mouth damage cables remain visible but secondary.

It remains a validation preview. The scene is still low-poly, modular, clean and less materially complex than `references/02-Docking-Approach.png`. The canopy still lacks convincing environmental reflection, and the tunnel/hull/Earth limitations remain obvious beside the reference.

## Coordinate-conversion notes

The established conversion still applies: glTFast inversion flips glTF/Unity X node positions, Sculta source Z-up becomes Unity `+Y`, and Sculta source `-Y` front becomes Unity `+Z`. Mouth collar, far gate and downstream bay retain their established 180-degree yaw treatment. Tunnel modules retain exact `0.98 m` pitch. The pilot, cockpit and same-angle camera placements are unchanged.

## Articulation status

No new kinematic behavior is claimed. The 15 existing articulation records remain the earlier drone/docking pivot-chain results. Tunnel cable loops/drops, mouth cables, gloves, control columns, canopy/HUD hardware and downstream hatch remain static pivot-ready hierarchies only. No cable dynamics, hand rig, finger articulation, control-column travel or cloth behavior is encoded.

## Remaining validation gaps

- This is editor-rendered visual/import/hierarchy validation, not collision, pilot ergonomics, control kinematics, docking mechanics, physics or gameplay validation.
- Procedural planar UV aging is not a production UV/texture/decal solution and can still stretch or seam on complex geometry.
- Generated grime primarily affects color; it does not implement authored roughness/normal/AO/edge-wear/decal maps or a triplanar/world-space production shader.
- No reflection probes, volumetrics, cinematic occlusion, ray-traced/screen-space reflections or final glass/canopy shader treatment are present.
- Tunnel geometry remains repetitive and much cleaner than the reference despite the improved arrangement.
- Tunnel service loops/drops and mouth cables are rigid validation geometry, not flexible simulation.
- The right GF-731 hull is still a flat service-wall slice rather than curved fuselage context.
- Exterior station/debris construction remains too sparse and Earth remains a geometric/generated-color approximation.
- Console/HUD/glass/screen graphics remain validation-only, and gloves remain simplified static pressure-glove geometry.
