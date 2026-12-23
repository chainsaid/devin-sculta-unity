# Unity validation 010 — reference-02 padded pressure gloves, sidewall subdivision, and darker validation materials

- Date: 2026-12-24 local validation round; machine-report timestamps remain UTC
- Validation command: `tools/unity-validation/run_validation.sh`
- Final full-validation machine-report timestamp: `2026-12-23T18:34:01Z`
- Machine report: `build/unity-validation/reports/validation-report.json`
- Screenshot directory: `build/unity-validation/screenshots/`
- Repeatable same-angle command: `tools/unity-validation/run_reference02_same_angle.sh`
- Final same-angle render: `build/unity-validation/screenshots/reference02_same_angle.png`
- Final same-angle file size after the last render: `846,215 bytes`, `1600 × 900`

## Scope and current result

This tenth rendered Unity validation pass integrates the fourth-phase reference-02 refinements documented in `production/asset-review-029.md`:

1. `pilot_station_crew` — padded pressure-glove/mitten-like hand masses with diagonal palm pose, broad knuckle volume, shallow finger segmentation and real full-frame grip occlusion;
2. `cockpit_console_canopy` — shallow inner sidewall service panels, perimeter seams and fasteners;
3. `ReferenceTwoSameAngleShot.cs` / `ValidationScenes.cs` — validation-only shadow, material-variation and hero-target corrections.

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

## Import health for fourth-phase assets

Unity unique-material counts can differ from source GLB material counts because Unity reports unique imported material objects after import/deduplication. The source GLB counts are separately recorded in `production/asset-review-029.md`.

| Asset | Unity/glTF-axis measured size X × Y × Z | Unity transforms | Mesh renderers | Unique meshes | Unity unique materials | Winding diagnostic consistent/mixed/inverted | Import health |
|---|---|---:|---:|---:|---:|---|---|
| `pilot_station_crew` | `1.233445 × 1.009122 × 0.789913 m` | 190 | 135 | 58 | 32 | `58/0/0` | pass |
| `cockpit_console_canopy` | `1.512000 × 1.750500 × 1.878000 m` | 538 | 435 | 173 | 77 | `173/0/0` | pass |
| `docking_tunnel_midsection` | `5.454000 × 5.440000 × 0.980000 m` | 296 | 267 | 72 | 56 | `72/0/0` | pass |

For all three: copied byte counts match, SHA-256 hashes match, editor import succeeds, material slots exist, shaders resolve through `Shader Graphs/glTF-pbrMetallicRoughness`, no scripts are missing, and exact transform counts match glTF node counts. The manufacturing hierarchy survives into Unity.

## Hero-scene evidence

Final screenshots personally inspected include:

- `build/unity-validation/screenshots/pilot_station_crew_overview.png`
- `build/unity-validation/screenshots/pilot_station_crew_glove_contact_closeup.png`
- `build/unity-validation/screenshots/pilot_station_crew_forearm_armor_closeup.png`
- `build/unity-validation/screenshots/cockpit_console_canopy_console_macro.png`
- `build/unity-validation/screenshots/cockpit_console_canopy_controls_closeup.png`
- `build/unity-validation/screenshots/docking_tunnel_midsection_transfer_deck_closeup.png`
- `build/unity-validation/screenshots/reference02_same_angle.png`

Final keyword-match counts:

| Shot | Matches |
|---|---:|
| pilot padded-glove construction closeup | 10 |
| pilot forearm armor closeup | 7 |
| cockpit console macro | 47 |
| cockpit controls closeup | 20 |
| tunnel transfer-deck closeup | 18 |

The closeups are evidence only for construction/hierarchy coverage. They are **not** the basis for accepting the hand redesign. The acceptance view is the complete `reference02_same_angle.png`, because the third-phase failure was precisely that macro detail did not translate into full-frame readability.

Visual verdicts after inspection:

- **Glove closeup:** resolves the continuous padded palm/knuckle mass, four shallowly segmented padded finger lobes, fabric creases and cuff/pressure-ring construction. It also honestly exposes the remaining simplification: the lobes are still rounded hard-surface tubes and there is no cloth compression or anatomical webbing.
- **Full-frame gloves:** in the complete seated composition, both hands now read at first glance as thick padded pressure gloves wrapped around vertical control sticks. They no longer read primarily as mechanical claws, calipers or engineering fixtures. This satisfies the phase-4 validation readability target, not final character-quality hand modeling.
- **Cockpit closeups:** console macro and controls shots continue to resolve dense buttons, labels, toggles, display symbology, column shafts, boots, ribs, triggers and fasteners.
- **Sidewalls:** the new inner service panels are visible mainly in the lower/camera-side sidewall band. They break the broad flat planes modestly, but remain clean simple validation geometry.
- **Transfer path:** the elevated manufactured center guide/runway path remains visible through the tunnel without blocking the downstream gate/bay silhouette.

## Reference-02 same-angle integration

The final main output remains:

- `build/unity-validation/screenshots/reference02_same_angle.png`

Final repeatable camera baseline:

- position `(0, 1.170, -0.900)`;
- target `(0, 1.120, 7.4)`;
- field of view `69` degrees;
- render size `1600 × 900`.

The composition continues to use:

- `pilot_station_crew` at `(0, 0.190, -0.060)` in the cockpit coordinate frame;
- repeated production tunnel rings/midsections with sparse service dressing;
- the production mouth collar, far-end gate, downstream bay and GF-731 hull service wall;
- three floating cargo canisters and the local ghost-ring fragment at frame left;
- the perspective planet-limb construction, transparent geometric atmosphere bands and irregular geometric cirrus strips.

Final projection/contact diagnostics from the same-angle log:

- glareshield viewport-Y interval approximately `[0.3632,0.4458]`;
- control-grip world vertical interval `0.9367..1.0633 m`, viewport-Y `[0.2066,0.3837]`;
- left-diagnostic glove-part world vertical interval `0.9306..1.0646 m`, viewport-Y `[0.1236,0.3756]`;
- right-diagnostic glove-part interval is the mirrored equivalent;
- nearest glove-part depth `0.4828` remains in front of the glareshield and grip.

Thus the gloves overlap the control grips vertically/depth-wise and visibly wrap them in the final render. The exact left/right names in the diagnostic inherit the established glTFast X inversion.

## Validation-only lighting/material treatment

The final same-angle scene uses non-authoritative tuning only inside the disposable validation composition:

- warm sun key and subdued cool exterior fill;
- soft-shadowed pilot cloth key at a more lateral angle;
- soft-shadowed hull and tunnel validation keys;
- lower ambient floor than the third-phase final composition;
- subdued console amber/green spill and warm downstream practicals;
- HSV saturation/value reduction, metallic/smoothness caps and stable hash variation across cockpit, pilot, tunnel, hull and exterior materials;
- narrower variation for pressure-suit/glove fabric so the hand reads as one coherent soft object;
- broader but still restrained variation for hard panels so repeated manufactured pieces do not share one perfectly flat value;
- darker/desaturated cockpit sidewalls and subdued tunnel warm accents.

Final log summary: **377 shared materials scanned, 322 tuned, 55 luminous skipped/categorized, 4,590 piecewise variants created**. These numbers measure validation-scene material copies only; they are not production texture or material counts.

The treatment does reduce the plastic/toy appearance relative to the third-phase image. It does not eliminate it: the image remains much cleaner, flatter and more modular than the reference because there is still no final grime/decal/roughness-map system, cinematic occlusion, volumetric atmosphere or photoreal textile/metal shading.

## Iteration record

The fourth phase required multiple complete same-angle visual iterations:

- the first padded replacement reduced the robot-claw read but retained evenly spaced ribs, a boxy palm and weak grip occlusion;
- irregular finger spacing/radius refinement softened but did not solve the silhouette;
- a crew-placement experiment was rendered and rejected because it exposed more side structure without improving hand contact;
- a rounded vertical palm experiment read as a smooth oval/bowling-pin form rather than a hand;
- the final swept diagonal palm plus broad knuckle pad created the first acceptable full-frame pressure-glove silhouette;
- inner sidewall panels initially landed in hidden/occluded areas, then were moved into open gaps and raised into the camera-visible sidewall band before acceptance.

## Coordinate-conversion notes

The established conversion still applies: glTFast inversion flips glTF/Unity X node positions, Sculta source Z-up becomes Unity `+Y`, and Sculta source `-Y` front becomes Unity `+Z`. Mouth collar, far gate and downstream bay retain their established 180-degree yaw treatment. Tunnel modules retain exact `0.98 m` pitch. The pilot and cockpit share the same source coordinate frame apart from the small final crew placement offset.

## Articulation status

No new kinematic behavior is claimed. The 15 existing articulation records remain the earlier drone/docking pivot-chain results. Gloves, fingers, thumbs, control columns, sidewall panels, transfer-deck hardware, canopy/HUD hardware and downstream hatch remain static pivot-ready hierarchies only. No hand rig, finger articulation, control-column travel, cloth behavior or cable dynamics is encoded.

## Remaining validation gaps

- This is editor-rendered visual/import/hierarchy validation, not collision, pilot ergonomics, control kinematics, docking mechanics, physics or gameplay validation.
- The full-frame glove readability target is met at validation grade, but the gloves are not character-quality hands; anatomical topology, webbing, soft compression and cloth behavior remain absent.
- Console/HUD/screen graphics are validation-only emissive geometry, not final shaders/UI/font/glass/bloom treatment.
- Cockpit/canopy wear, scratches, dust, smudged glazing, edge wear and label/decal layering are not final.
- The tunnel remains repetitive and clean compared with the reference; it needs grime, damage variation, decals/roughness maps, occluding cable/pipe density and cinematic occlusion.
- The downstream bay remains shallow and validation-lit.
- The right GF-731 hull remains a flat service-wall slice rather than a curved fuselage.
- Exterior station/ring/debris layering is still far sparser than the reference.
- The planet/cirrus/atmosphere construction is a geometric validation approximation, not volumetric atmospheric rendering or final cloud treatment.
