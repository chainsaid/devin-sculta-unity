# Asset review 012 — hull-breach loose fragments, scorched edges and service anchors

Date: 2026-12-23
Validation command: `tools/validate_sculta_assets.sh`
GLB inspection command: `python3 tools/inspect_sculta_glb.py build/sculta/hull_breach_fragment_kit.glb`

## Validation result

The refined `hull_breach_fragment_kit` passes strict Sculta evaluation with `WT=ok` and `NM=0` for every exported part. The GLB was parsed as a glTF binary file to confirm hierarchy, mesh reuse, material slots and unique material names.

| Asset | Parts | Instances | GLB nodes | Mesh nodes | Mesh definitions | GLB primitives | Materials | Source-space overall size (m) | Lint warnings |
|---|---:|---:|---:|---:|---:|---:|---:|---|---:|
| `hull_breach_fragment_kit` | 44 | 137 | 199 | 181 | 61 | 192 | 36 | 3.40 × 1.03 × 2.79 (X width × Y depth × Z height) | 136 |

No duplicate glTF material names are present. The inspector reports glTF-axis size as `3.400 × 2.788 × 1.030 m`; the middle/last axes are swapped by the normal Z-up/glTF export convention. The overall envelope is unchanged from the original breach kit.

## Interpreting the lint warnings

All 136 lint items are `PART_INTERSECTION`. There are no watertightness failures, non-manifold edges, `FLOATING_SHELL` warnings, thin-wall warnings, extreme-aspect warnings, grazing micro-gap warnings or compiler clamp warnings in the final log.

The intersections are deliberate manufactured-assembly or damage-layer relationships:

- fractured caps are seated into radial frame stubs and the loose broken rib ends;
- honeycomb cells penetrate their cassette backing/frame as bonded sandwich construction;
- blackened scorch lips overlap the lower/right skin petals as heat-darkened edge layers;
- gold insulation tabs and bolted clamp bars overlap exposed sandwich-core/skin layers;
- cable clamp bars overlap the rigid upper cable bundle and underlying structure;
- original frame/rib/honeycomb/backing/service/deck construction intersections remain as documented in review 004;
- pipe/cable runs, anchors, rail sockets, tiedowns and wall panels intersect at plugged/bolted joints.

The loose-deck correction specifically removed avoidable intersections between the new fragments and cargo guide rails/tie-down hardware. The remaining fragment-internal contacts are intentional. They still require Unity close-up review for z-fighting; fixed weldments could be boolean-unioned in a simplified export, but skin petals, loose fragments, clamps, foil tabs and service hardware should remain separate hard-surface nodes/material slots.

## Refinement additions

### Controlled blackened-edge treatment

- The lower-left, bottom and lower-right outer skin petals now use a dedicated `scorched_edge_blackened` rim material slot instead of the bright fractured-metal rim used on the cleaner upper perimeter.
- Three narrow parametric scorch lips follow those same petal tear lines. Each is `40 mm` wide in radial extent and `6 mm` thick.
- The scorch-lip macro carries the same angular tear noise through all radial rows, so the outer edge is a constant offset from the matched inner tear line rather than a self-intersecting narrowed copy of the original petal.
- The result is localized blackening at the damaged lower/right perimeter while retaining bright exposed metal on less-burned fractures.

### Loose detached fragment subset

Independent pivot-ready pieces now sit in the deck/foreground area under `breach/loose_fragments`:

- one curled detached outer-skin petal, approximately `0.15–0.43 m` radial size before placement, `8 mm` thick, with a blackened rim material slot and center pivot;
- one detached honeycomb cassette with a `0.34 × 0.54 m` dark backing/frame and 12 instanced hollow hexagonal cells;
- one three-segment broken rectangular hoop-rib arc plus a separate adjacent rib end piece;
- two bright fractured cap pieces at the rib break.

The skin petal and rib pieces are posed slightly above the deck as loose zero-G debris rather than being embedded into the grating. The cassette is rotated 90° in plan so it occupies an open deck lane clear of the longitudinal cargo guide rails and tie-down bases.

### Cable and insulation anchor detail

- Five angular gold insulation tabs surround the exposed upper-right and lower-left honeycomb/core sectors. Nominal patch size is `260 × 200 mm`, `7 mm` thick, with instanced rotation/scale variation.
- Five bolted clamp bars pin those insulation tabs back to the structure.
- Three larger-scaled clamp bars tie the upper black/red/blue cable bundle to the rim.
- Clamp bars are real hard-surface assemblies: a `180 × 30 × 26 mm` steel bar with two protruding bolt cylinders rather than flat decorative strips.

## Dimensions and construction logic

- Overall envelope remains approximately `3.40 m` wide × `1.03 m` deep × `2.79 m` high.
- Scorched lips: `40 mm` radial width, `6 mm` thick.
- Loose skin petal: `8 mm` sheet thickness, `45 mm` maximum curl, center pivot.
- Loose cassette backing: `25 mm` thick; raised perimeter frame `45 mm` high.
- Loose cassette cells: `82 mm` outer diameter, `66 mm` inner diameter, `70 mm` deep, hexagonal and hollow.
- Loose rib pieces: `300 × 65 × 45 mm` beveled rectangular segments.
- Rib fracture caps: approximately `65 × 75 × 52 mm`.
- Foil tabs: `7 mm` thick faceted sheet geometry; they are hard-surface stand-ins, not cloth simulation.
- Clamp bolts: `22 mm` diameter, `20 mm` long, overlapping the bars as bolted hardware.

## Visual inspection and correction passes

The first refined 900 px iso/front/top previews were inspected before acceptance. They showed three concrete problems:

1. the blackened lips were too wide and stood off the petals like separate black flaps;
2. the new loose fragments visually and volumetrically collided with deck grating, cargo guide rails and tie-down hardware;
3. the first broken-rib union still contained disconnected shells because the rotated segments did not overlap reliably.

A targeted correction pass then:

- narrowed the scorch lips from `70 mm` to `40 mm`, moved them closer to the parent petals and replaced the narrowed-copy construction with a constant-offset `scorch_lip_sheet` macro after strict evaluation correctly rejected a self-intersecting version;
- rotated the loose honeycomb cassette 90° in plan and adjusted cell spacing/radius so it sits in a clear deck lane with readable separated cells;
- raised the loose skin petal and rib pieces slightly so they read as loose zero-G debris instead of intersecting cargo hardware;
- reworked the broken rib into chained boolean additions with closer segment spacing, eliminating the `FLOATING_SHELL` warning structurally rather than suppressing it.

The corrected 900 px iso/front/top renders were inspected again. The blackened lower/right tear edges now read as attached jagged heat-damaged rims; the gold insulation/honeycomb relationship is visible; cable clamps read as mechanical bars across the upper service bundle; the cassette, curled skin petal and broken rib are distinguishable as separate salvageable fragments. No further correction was judged necessary for this checkpoint.

## Current simplifications

- Gold insulation remains angular/faceted hard-surface sheet geometry. Shredded foil fibers, cloth-like tearing, fluttering zero-G motion and layered micron insulation remain Unity material/detail work.
- The loose skin petal and rib are statically posed fragments; no physics scatter, velocity state or debris-field layout metadata is exported.
- Blackening is a geometry/material-slot treatment only around selected lower/right edges. Soot gradation, paint blistering and heat discoloration remain shader/mask work.
- Cable clamps bridge rigid cable placeholders; they do not deform the cables or include flexible slack.
- The loose cassette is simplified as a rectangular backing/frame with exposed cells, not a fully broken sandwich cross-section with skin/liner still attached.
- The original bulkhead/deck context remains a test assembly, not a complete corridor environment.

## Next quality pass

1. Test modular reuse of the loose petal/cassette/rib nodes around a second non-circular breach shape.
2. Add a few small bolted backing/doubler plates at selected sound rim fasteners and pipe anchors.
3. Add connector collars or broken wire-end plugs to the short cable tails.
4. Unity 6000.6.0f1 close-up review: scorch-layer z-fighting, clamp/cable contact, foil scale, loose fragment pivots and material separation.
5. If a simplified export is needed, boolean-union fixed weldments while keeping skin petals, loose fragments, clamps, foil tabs and removable deck hardware independent.

## Generated artifacts

Generated previews and GLB/log output are in ignored `build/sculta/`:

- `build/sculta/hull_breach_fragment_kit.glb`
- `build/sculta/hull_breach_fragment_kit.log`
- `build/sculta/hull_breach_fragment_kit_iso.png` (inspection render, disposable)
- `build/sculta/hull_breach_fragment_kit_front.png` (inspection render, disposable)
- `build/sculta/hull_breach_fragment_kit_top.png` (inspection render, disposable)

## Current asset inventory after this batch

- `airlock_corridor_module`
- `airlock_pressure_door`
- `cryo_pod`
- `data_core_rack`
- `docking_tunnel_midsection`
- `docking_tunnel_ring`
- `eva_service_platform`
- `gf731_wayfinding_kit`
- `hull_breach_fragment_kit`
- `recovery_drone`
- `unity_calibration_assembly`

Next highest-value independent asset: small docking/airlock tiling validation assembly for the `0.98 m` tunnel and `1.20 m` corridor pitches.
