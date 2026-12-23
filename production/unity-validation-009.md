# Unity validation 009 — reference-02 soft gloves, transfer path, material readability, and planet-limb refinement

- Date: 2026-12-23/24 local validation round; machine-report timestamps remain UTC
- Validation command: `tools/unity-validation/run_validation.sh`
- Final full-validation machine-report timestamp: `2026-12-23T17:26:00Z`
- Machine report: `build/unity-validation/reports/validation-report.json`
- Screenshot directory: `build/unity-validation/screenshots/`
- Repeatable same-angle command: `tools/unity-validation/run_reference02_same_angle.sh`
- Final same-angle render: `build/unity-validation/screenshots/reference02_same_angle.png`
- Final same-angle file size after the last render: `848,841 bytes`, `1600 × 900`

## Scope and current result

This ninth rendered Unity validation pass integrates the third-phase reference-02 refinements documented in `production/asset-review-028.md`:

1. `pilot_station_crew` — softer tapered pressure-glove fingers, fabric-colored rounded fingertips, palm/heel volume, thumb/cuff/forearm cloth-armor refinement;
2. `cockpit_console_canopy` — revised docking symbology, amber-oriented button language, darker ribbed control boots and improved foreground control readability;
3. `docking_tunnel_midsection` — bolted reinforced floor construction and an elevated transfer-deck/guide-rail path;
4. `ReferenceTwoSameAngleShot.cs` / `ValidationScenes.cs` — validation-only material, lighting, exterior, planet-limb and hero-closeup corrections.

The final full validation run imported **33 GLBs**, built **42 validation scenes**, rendered **178 PNG screenshots**, wrote **57 numerical measurements** and recorded **15 articulation/pivot results**. All 42 scenes completed with status `ok`; Unity exited with status `0`.

Environment reported by the final run:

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

## Import health for third-phase assets

Unity unique-material counts can differ from source GLB material counts because Unity reports unique imported material objects after import/deduplication. The source GLB counts are separately recorded in `production/asset-review-028.md`.

| Asset | Unity/glTF-axis measured size X × Y × Z | Unity transforms | Mesh renderers | Unique meshes | Unity unique materials | Winding diagnostic consistent/mixed/inverted | Import health |
|---|---|---:|---:|---:|---:|---|---|
| `pilot_station_crew` | `1.233445 × 1.009122 × 0.781326 m` | 223 | 167 | 59 | 34 | `59/0/0` | pass |
| `cockpit_console_canopy` | `1.512000 × 1.750500 × 1.878000 m` | 512 | 411 | 164 | 76 | `164/0/0` | pass |
| `docking_tunnel_midsection` | `5.454000 × 5.440000 × 0.980000 m` | 296 | 267 | 72 | 56 | `72/0/0` | pass |

For all three: copied byte counts match, SHA-256 hashes match, editor import succeeds, material slots exist, shaders resolve through `Shader Graphs/glTF-pbrMetallicRoughness`, no scripts are missing, and exact transform counts match glTF node counts. The manufacturing hierarchy survives into Unity.

## Hero-scene evidence

Final screenshots personally inspected include:

- `build/unity-validation/screenshots/pilot_station_crew_overview.png`
- `build/unity-validation/screenshots/pilot_station_crew_glove_contact_closeup.png`
- `build/unity-validation/screenshots/pilot_station_crew_forearm_armor_closeup.png`
- `build/unity-validation/screenshots/pilot_station_crew_seat_harness_closeup.png`
- `build/unity-validation/screenshots/cockpit_console_canopy_console_macro.png`
- `build/unity-validation/screenshots/cockpit_console_canopy_controls_closeup.png`
- `build/unity-validation/screenshots/cockpit_console_canopy_hud_combiner_closeup.png`
- `build/unity-validation/screenshots/docking_tunnel_midsection_transfer_deck_closeup.png`
- `build/unity-validation/screenshots/docking_tunnel_midsection_liner_hoop_detail.png`

Final keyword-match counts:

| Shot | Matches |
|---|---:|
| pilot glove construction closeup | 8 |
| pilot forearm armor closeup | 7 |
| cockpit console macro | 47 |
| cockpit controls closeup | 20 |
| cockpit HUD combiner closeup | 19 |
| tunnel transfer-deck closeup | 18 |
| tunnel liner/hoop detail | 3 |

Visual verdicts after inspection:

- **Glove closeup:** the narrowed front/dorsal camera now frames the left hand rather than the entire seat. It resolves separate tapered curled fingers, thin crease rings, padded reinforcement, palm volume, cuff construction and blue wrist pressure hardware. Restoring small fabric-colored rounded fingertip caps was the final correction: black/dark caps read as robot ball ends, while fully uncapped sweeps exposed flat tube ends. The final tips are still simplified, but they no longer create the strongest robot-hand cue.
- **Forearm closeup:** faceted pressure-suit sleeve, overlapping armor patches, orange bands, elbow padding and shallow fabric-fold geometry are readable. The sleeve remains hard-surface and does not claim cloth simulation.
- **Cockpit closeups:** console macro and controls shots resolve dense buttons, labels, toggles, display symbology, column shafts, boots, ribs, triggers and fasteners. The amber/green balance is less toy-like than the earlier saturated rows. HUD symbology remains validation-only geometric emissive geometry.
- **Transfer-deck closeup:** the dedicated camera resolves elevated deck plates, dense cross/longitudinal grating, ochre guide rails/markers, edge lamps, diagonal supports and bolted feet. This is direct evidence that the center path is manufactured geometry rather than a lighting trick.
- **Liner/hoop detail:** the base tunnel liner/rib/light layering remains validated, but this older closeup is secondary to the transfer-deck evidence for the third phase.

## Reference-02 same-angle integration

The final main output remains:

- `build/unity-validation/screenshots/reference02_same_angle.png`

Final repeatable camera baseline:

- position `(0, 1.170, -0.900)`;
- target `(0, 1.120, 7.4)`;
- field of view `69` degrees;
- render size `1600 × 900`.

The composition uses:

- `pilot_station_crew` at `(0, 0.190, -0.060)` in the cockpit coordinate frame;
- repeated production tunnel rings/midsections with sparse service dressing;
- the production mouth collar, far-end gate, downstream bay and GF-731 hull service wall;
- three floating cargo canisters and the local ghost-ring fragment at frame left;
- the correct perspective planet-limb construction, transparent geometric atmosphere bands and layered irregular geometric cirrus strips.

Final projection/contact diagnostics from the same-angle log:

- glareshield viewport-Y interval approximately `[0.3632,0.4458]`;
- control-grip world vertical interval `0.9367..1.0633 m`, viewport-Y `[0.2066,0.3837]`;
- matched glove-part world vertical interval `0.9344..1.058 m`, viewport-Y approximately `[0.1521,0.3655]`;
- nearest glove-part depth remains in front of the glareshield.

Thus the gloves overlap the control grips vertically/depth-wise and visibly wrap them in the final render. The exact left/right names in the diagnostic inherit the established glTFast X inversion, but both sides are symmetric in the final image.

## Validation-only lighting/material treatment

The final same-angle scene uses non-authoritative tuning only inside the disposable validation composition:

- warm sun key, subdued cool fill, separate hull/pilot/tunnel/planet lights and warm downstream practicals;
- mostly warm tunnel practicals with intermittent cool pairs and low warm transfer-deck accents;
- subdued console amber/green spill;
- HSV saturation/value reduction, metallic/smoothness caps and stable hash variation across cockpit, pilot, tunnel, hull and exterior materials;
- selective luminous attenuation: green console buttons scaled lower than amber/lamp materials rather than allowing all emissive parts to dominate equally;
- per-piece copied material variants so repeated panels and fasteners do not share one perfectly flat value.

Final log summary: **378 shared materials scanned, 323 tuned, 55 luminous skipped/categorized, 4,598 piecewise variants created**. These numbers measure validation-scene material copies only; they are not production texture or material counts.

A real preview bug was corrected in this round: URP Unlit transparent materials require the `_SURFACE_TYPE_TRANSPARENT` keyword in addition to blend properties. Before that correction the atmosphere/cirrus alpha was effectively ignored and the planet treatment read as opaque graphic shapes. The final material helper now sets alpha blend properties, disables z-write, enables the keyword and uses the transparent queue. This is still validation-only geometric transparency, not final atmospheric rendering.

## Planet-limb validation presentation

The planet remains a simple large sphere at approximately `(-16,-30,24)` with radius `32`. The visible silhouette uses the correct perspective limb plane:

- plane offset `r² / distance(camera, center)`;
- limb radius `sqrt(r² - offset²)`;
- transparent geometric bands are placed around that plane rather than incorrectly using a great circle through the sphere center.

New layered cirrus strips are irregular world-space mesh ribbons conforming to the sphere front. Paired low-alpha shells approximate a softer edge without using bitmap textures or projected decals. In the final render they break the flat blue planet surface into subtle horizontal cloud-like forms, but they remain visibly simplified hard-edged validation geometry. This is an improvement in readability, not final planet art.

## Iteration record

The third phase was iterative rather than a single validation pass:

- glove fingers were rebuilt as tapered sweeps, then refined again after the thumb and dorsal fabric silhouette still read too rigid;
- broad hero-keyword matching initially framed both arms and the seat; the glove closeup was narrowed to left-hand-specific keywords and its camera direction corrected;
- black/dark fingertip caps were removed after they read as ball ends, then reintroduced smaller and fabric-colored because fully uncapped sweeps had flat tube terminations;
- control boots were darkened/ribbed and console color language rebalanced;
- transfer-deck guide geometry was added inside the exact `0.98 m` module pitch;
- tunnel/cockpit/exterior material values, practicals and per-piece variation were repeatedly rebalanced;
- the planet limb was corrected to the perspective silhouette plane, then cirrus geometry and the URP transparent keyword were added after visual inspection showed the limb still read as a flat color region.

## Coordinate-conversion notes

The established conversion still applies: glTFast inversion flips glTF/Unity X node positions, Sculta source Z-up becomes Unity `+Y`, and Sculta source `-Y` front becomes Unity `+Z`. Mouth collar, far gate and downstream bay retain their established 180-degree yaw treatment. Tunnel modules retain exact `0.98 m` pitch. The pilot and cockpit share the same source coordinate frame apart from the small final crew placement offset.

## Articulation status

No new kinematic behavior is claimed. The 15 existing articulation records remain the earlier drone/docking pivot-chain results. Gloves, fingers, thumbs, control columns, transfer-deck hardware, canopy/HUD hardware and downstream hatch remain static pivot-ready hierarchies only. No hand rig, finger articulation, control-column travel, cloth behavior or cable dynamics is encoded.

## Remaining validation gaps

- This is editor-rendered visual/import/hierarchy validation, not collision, pilot ergonomics, control kinematics, docking mechanics, physics or gameplay validation.
- Gloves are substantially improved but remain rigid stylized hard-surface hands; final cloth deformation, anatomical finger-webbing, natural compression and character-grade materials are absent.
- Console/HUD/screen graphics are validation-only emissive geometry, not final shaders/UI/font/glass/bloom treatment.
- Cockpit/canopy wear, scratches, dust, smudged glazing, edge wear and label/decal layering are not final.
- The tunnel remains repetitive and clean compared with the reference; it needs grime, damage variation, decals/roughness maps, occluding cable/pipe density and cinematic occlusion.
- The downstream bay remains shallow and validation-lit.
- The right GF-731 hull remains a flat service-wall slice rather than a curved fuselage.
- Exterior station/ring/debris layering is still far sparser than the reference.
- The planet/cirrus/atmosphere construction is a geometric validation approximation, not volumetric atmospheric rendering or final cloud treatment.
