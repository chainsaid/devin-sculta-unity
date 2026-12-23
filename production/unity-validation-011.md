# Unity validation 011 — reference-02 validation-only lookdev convergence and mouth damage cables

- Date: 2026-12-24 local validation round; machine-report timestamps remain UTC
- Validation command: `tools/unity-validation/run_validation.sh`
- Final full-validation machine-report timestamp: `2026-12-23T19:53:24Z`
- Machine report: `build/unity-validation/reports/validation-report.json`
- Screenshot directory: `build/unity-validation/screenshots/`
- Repeatable same-angle command: `tools/unity-validation/run_reference02_same_angle.sh`
- Final same-angle render: `build/unity-validation/screenshots/reference02_same_angle.png`
- Final same-angle file size after the last render: `1,116,733 bytes`, `1600 × 900`

## Scope and current result

This eleventh rendered Unity validation pass integrates the fifth-phase reference-02 work documented in `production/asset-review-030.md`:

1. validation-only URP post-processing on the same-angle camera;
2. separated hull/mouth/tunnel/pilot/planet lighting treatment;
3. deterministic procedural preview aging using generated planar UV copies because production meshes carry no UVs;
4. generated earth surface variation and aging for exterior cargo/ring fragments;
5. one authoritative production correction to the docking mouth's hanging damage cables.

The final full validation run imported **33 GLBs**, built **42 validation scenes**, rendered **178 PNG screenshots**, wrote **57 numerical measurements** and recorded **15 articulation/pivot results**. All 42 scenes completed with status `ok`; Unity exited with status `0`.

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
| `cockpit_console_canopy` | `1.512000 × 1.750500 × 1.878000 m` | 538 | 435 | 173 | 77 | `173/0/0` | pass |
| `pilot_station_crew` | `1.233445 × 1.009122 × 0.789913 m` | 190 | 135 | 58 | 32 | `58/0/0` | pass |

For all five: copied byte counts match, SHA-256 hashes match, editor import succeeds, material slots exist, shaders resolve through `Shader Graphs/glTF-pbrMetallicRoughness`, no scripts are missing, and exact transform counts match glTF node counts. The manufacturing hierarchy survives into Unity.

## Reference-02 same-angle integration

The final main output remains:

- `build/unity-validation/screenshots/reference02_same_angle.png`

Final repeatable camera baseline:

- position `(0, 1.170, -0.900)`;
- target `(0, 1.120, 7.4)`;
- field of view `69` degrees;
- render size `1600 × 900`.

The composition continues to use the established cockpit/pilot/tunnel/mouth/hull/exterior placement. No camera or composition change was made in phase 5.

Final mouth-damage projection diagnostics:

- hanging cable world bounds `(0.5566,1.6676,4.7036)..(1.9667,3.7066,5.1745)`;
- cable center viewport `(0.6181,0.6937,5.8298)`;
- cable viewport-X `[0.5500,0.6920]`, viewport-Y `[0.5640,0.8346]`, nearest depth `5.5882`;
- hanging insulation viewport-X `[0.6303,0.6941]`, viewport-Y `[0.7059,0.8689]`, nearest depth `5.8502`.

Earlier short cable geometry projected closer to the right canopy frame and was mostly hidden. The accepted production correction swings the service-line droops inward far enough to read in the aperture while remaining attached to the damaged collar sector.

## Validation-only post-processing

The same-angle camera now enables `UniversalAdditionalCameraData.renderPostProcessing`. A global validation volume is constructed programmatically in the temporary scene and uses:

- ACES tonemapping;
- post-exposure `0.55`;
- contrast `20`;
- saturation `-5`;
- bloom threshold `0.72`, intensity `0.62`, scatter `0.62`;
- vignette intensity `0.17`, smoothness `0.48`;
- thin film grain intensity `0.065`.

This was empirically exercised in the batch/offscreen manual-render path used by `reference02_same_angle.png`. The final inspected frame does not show runaway bloom, haze, blur or severe color cast. The settings remain deliberately restrained and validation-only.

## Validation-only lighting separation

Final same-angle lighting uses separate layers and selective keys rather than uniformly brightening the scene:

- hull wall layer `11`, warm directional key intensity `2.30`, soft shadows with reduced strength;
- mouth exterior layer `12`, warm directional key intensity `2.00`, soft shadows;
- tunnel layer `10`, stronger warm/cool practical contrast and selected shadowed point lights;
- pilot layer `9`, soft lateral cloth key;
- planet layer `8`, restrained cool key/fill;
- broad exterior sun/fill excludes the dedicated hull/mouth layers to avoid double-lighting.

The result is stronger right-hull sunlight, warmer mouth exposure, better tunnel depth and dark foreground separation. It is still a simple validation rig, not final cinematic lighting.

## Validation-only material aging and surface variation

The final same-angle log reports:

- **453** shared materials scanned;
- **385** tuned;
- **68** luminous skipped/categorized;
- **5,083** piecewise material variants;
- **4,910** procedural-aging mesh assignments.

Because the production GLB meshes have no UV coordinates, ordinary bitmap textures cannot be used meaningfully. The validation script therefore:

1. copies imported meshes in memory;
2. generates planar UVs from local positions projected along dominant normal axes;
3. creates deterministic tileable grime textures procedurally;
4. assigns those textures to per-renderer validation material clones;
5. uses different scales/strengths for hull/mouth, tunnel, cockpit and exterior fragments.

The generated textures contain broad blotches, directional streak masks and restrained fine noise/scratches. There are no external texture dependencies and no production asset mutation.

Selective reflectivity was also restored for validation copies of steel/copper/hoop/rib/liner/rail/pipe materials in the mouth/tunnel group. This is enough to create some specular cadence but does not constitute final metal shading.

The primitive Earth sphere uses normal UVs, so it receives a generated `512 × 256` ocean/cloud color texture. The coarse geometric cirrus strip overlays were reduced rather than removed.

## Iteration record

Multiple complete same-angle renders were inspected:

- post-processing proof: successful but still flat/dark;
- first aging pass: technically active but too fine/noise-like;
- mouth classification pass: initially too dark, then corrected through separate mouth scaling and selective reflectivity;
- stronger hull/mouth keys: first major reference-like exterior contrast improvement;
- cable revisions: first short, then visible only near the canopy occlusion band, then accepted after inward reprojection;
- earth/exterior pass: reduced flat blue planet color and clean exterior fragment treatment.

At least two required visual iterations were exceeded. The accepted final image is the full frame, not a macro crop.

## Objective tonal comparison

| Image | Mean luminance | p10 | p90 | Std dev |
|---|---:|---:|---:|---:|
| phase-4 final | `0.1484` | `0.0039` | `0.3059` | `0.1227` |
| phase-5 final | `0.1536` | `0.0000` | `0.4549` | `0.1821` |
| reference | `0.2546` | `0.0588` | `0.5608` | `0.1988` |

The mean remains intentionally low because the cockpit and space are dark, but highlight separation and total dynamic range improved substantially. The final image is still darker and less complex than the reference.

## Visual verdict after final inspection

The final frame has a visible material/lighting improvement, not merely a small brightness tweak:

- right hull sunlight and broad dirty surface variation are much stronger;
- mouth armor/ring separation is warmer and damage cables now read in the aperture;
- tunnel warm/cool cadence and specular small lights are deeper;
- exterior ring/cargo pieces are less pristine;
- post-processing unifies the image without obvious overexposure or haze.

It remains a validation preview. The modular repetition, low-poly hard edges, simple Earth, sparse exterior construction, flat fuselage slice and lack of production PBR texture/decal/ambient-occlusion systems are still obvious beside the reference.

## Coordinate-conversion notes

The established conversion still applies: glTFast inversion flips glTF/Unity X node positions, Sculta source Z-up becomes Unity `+Y`, and Sculta source `-Y` front becomes Unity `+Z`. Mouth collar, far gate and downstream bay retain their established 180-degree yaw treatment. Tunnel modules retain exact `0.98 m` pitch. The pilot and cockpit placements are unchanged from phase 4.

## Articulation status

No new kinematic behavior is claimed. The 15 existing articulation records remain the earlier drone/docking pivot-chain results. Mouth cables, gloves, control columns, canopy/HUD hardware and downstream hatch remain static pivot-ready hierarchies only. No cable dynamics, hand rig, finger articulation, control-column travel or cloth behavior is encoded.

## Remaining validation gaps

- This is editor-rendered visual/import/hierarchy validation, not collision, pilot ergonomics, control kinematics, docking mechanics, physics or gameplay validation.
- Procedural planar UV aging is not a production UV/texture/decal solution and can stretch or seam on complex geometry.
- Generated grime primarily affects color; it does not implement authored roughness/normal/AO/edge-wear/decal maps.
- No reflection probes, volumetrics, cinematic occlusion, ray-traced/screen-space reflections or final glass/canopy shader treatment are present.
- Tunnel geometry remains repetitive and much cleaner than the reference despite preview aging.
- Mouth cables are rigid validation geometry, not flexible simulation.
- The right GF-731 hull is still a flat service-wall slice rather than curved fuselage context.
- Exterior station/debris construction remains too sparse and Earth remains a geometric/generated-color approximation.
- Console/HUD/glass/screen graphics remain validation-only, and gloves remain simplified static pressure-glove geometry.
