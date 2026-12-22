# Asset review 004 — hull breach structural fragment kit

Date: 2026-12-22
Validation command: `tools/validate_sculta_assets.sh`
GLB inspection command: `python3 tools/inspect_sculta_glb.py build/sculta/hull_breach_fragment_kit.glb`

## Validation result

`hull_breach_fragment_kit` passes strict Sculta evaluation with `WT=ok` and `NM=0` for every exported part. The GLB was parsed as a glTF binary file to confirm hierarchy, mesh reuse, material slots and unique material names.

| Asset | Parts | Instances | GLB nodes | Mesh nodes | Mesh definitions | GLB primitives | Materials | Source-space overall size (m) | Lint warnings |
|---|---:|---:|---:|---:|---:|---:|---:|---|---:|
| `hull_breach_fragment_kit` | 35 | 112 | 162 | 147 | 48 | 157 | 33 | 3.40 × 1.03 × 2.79 (X width × Y depth × Z height) | 83 |

No duplicate glTF material names are present. The inspector reports glTF-axis size as `3.400 × 2.788 × 1.030 m`; the middle/last axes are swapped by the glTF export convention relative to the Z-up Sculta source.

## Interpreting the lint warnings

All 83 remaining lint items are `PART_INTERSECTION`; there are no watertightness failures, non-manifold edges, floating-shell warnings, thin-wall warnings or extreme-aspect warnings. The intersections are deliberate assembly relationships rather than accidental coplanar contacts:

- fractured caps are seated into the ends of the radial frame stubs;
- hoop reinforcement ribs cross or weld into radial frame stubs and the surviving bulkhead frame;
- honeycomb backing layers overlap ribs/frame members where the sandwich construction remains bonded;
- cable/pipe anchors penetrate skin petals and service pipes terminate inside hollow anchor sockets;
- deck grating bears into support beams, rail sockets, the lower sill and inserted rail posts;
- bundled red/black/blue service lines touch each other along the upper rim;
- wall cheeks, header and sill overlap at construction joints.

These are appropriate for a modular real-time assembly made from manufactured pieces. They still need close-up Unity import review for visible unintended intersections or z-fighting; fixed weldments can be boolean-unioned later if a simplified export is needed.

## `hull_breach_fragment_kit`

Included:

- Six independent composable outer-skin petals built as parametric curved sheets, each with a different angular span, inner tear radius, curl and edge noise.
- Separate bright-metal rim material assigned to the actual sheet rim faces, avoiding fake applied strips while making the hard torn thickness visible.
- Four darker inner-liner fragments with separate cut-edge material slots.
- Two exposed sandwich-core sectors backed by dark membrane sheets.
- 22 instanced hollow hexagonal honeycomb cells in two staggered radial rows per exposed sector.
- Six instanced radial frame stubs with varied lengths plus six rotated fracture caps.
- Ten instanced faceted hoop-reinforcement rib segments forming the broken internal structural line.
- Four instanced cable-anchor lugs with real torus eye rings and four hollow pipe-anchor sockets.
- Three rigid broken pipe/cable runs at the upper rim, one lower copper pipe run and two short cable tails; flexible slack/organic tearing remains outside Sculta scope.
- Open deck grating split into frame and grid nodes, three shared under-deck support beams, cargo guide rails, four cargo tie-down bases/rings, five hollow rail sockets, three removable rail posts and two top-rail spans.
- Surviving bulkhead cheek/header context, panel seams, fasteners, practical lamp, blank hazard plate and blank data plate for later Unity decals.

## Dimensions and connection standard

- Overall source-space envelope: approximately `3.40 m` wide (X), `1.03 m` deep (Y, including deck), `2.79 m` high (Z).
- Breach center height: `1.42 m`; irregular clear opening varies roughly between `1.35–1.65 m` across because petal inner radii range from `0.66–0.84 m` plus deterministic edge modulation.
- Sandwich construction target: outer skin `9 mm`, honeycomb cell wall length/depth `105 mm`, inner liner `9 mm`, with frame/rib hardware behind.
- Honeycomb cells: `56 mm` outer radius, `47 mm` inner radius, hexagonal section, hollow and instanced.
- Radial frame stubs: nominal `0.52 m` long, `105 mm` through-thickness, `86 mm` hoop width, with scaled lengths for damage variation.
- Deck/railing connection standard: hollow rail sockets with `50 mm` outer radius / `36 mm` inner radius, `24 mm` radius rail posts, cargo tie-down rings with `52 mm` major radius.
- The kit is authored as separable petals/ribs/anchors rather than a single destroyed wall mesh, so fragments can be reused around other breach shapes.

## Visual inspection and correction pass

The first generated preview was inspected before acceptance. It read as a too-complete circular ring: the honeycomb sectors were almost entirely hidden behind continuous skin petals, and the opening looked cleaner and more regular than the hull-breach reference. A targeted correction pass then:

1. shortened the upper-right and lower-left skin petals so two substantial core sectors are actually exposed;
2. increased petal inner-edge modulation and varied petal base radii to make the opening irregular;
3. assigned a separate bright material to the sheet rim faces so the hard torn thickness reads without adding non-structural geometry;
4. split the deck into frame/grid nodes, split support beams into shared instances, split the long rail into two spans with a center post, and thickened the grate bars;
5. moved rear rail/cargo hardware forward so it no longer embedded into the lower bulkhead sill.

The final 4-view preview and a 900 px iso render were inspected. The exposed hexagonal core, separated skin/liner layers, radial frame stubs, hoop ribs, upper cable bundle, rail sockets, cargo tie-downs and open deck grating are all readable. The large skin petals are intentionally faceted/hard-edged rather than cloth- or foil-like.

## Current simplifications

- No shredded gold foil, fabric insulation, frozen dust, paint wear, soot or organic curled-metal noise; those are Unity material/detail-layer problems.
- Skin petals use coarse parametric sheet grids, so tear edges are angular rather than truly organic.
- Service pipes are rigid placeholder runs; no flexible slack, frayed wire strands or zero-G simulation poses.
- Wall cheeks/header are simplified surviving context panels, not a complete corridor module.
- Blank hazard/data plates await Unity-side GF-731 decals, warning triangles and compartment codes.
- Deck/rail context is sufficient for scale and connection tests but is not a replacement for the dedicated EVA platform asset.

## Next quality pass

1. Add small bolted backing plates around selected rim bolts and pipe anchors where the skin is still sound.
2. Add a second loose fragment subset (detached petal, detached honeycomb cassette, broken rib) arranged as a salvageable kit layout or exported as separate pivot-ready nodes.
3. Introduce controlled blackened-edge material slots near the lower/right breach perimeter for Unity scorching masks.
4. Test the GLB in Unity 6000.6.0f1 for close-up shading, z-fighting, pivot usefulness and modular reuse around a non-circular breach.
5. If intersections become visually problematic, boolean-union fixed weldments while preserving separate skin petals, removable rail posts, cargo rings and service anchor hardware.

## Generated artifacts

Generated previews and GLB/log output are in ignored `build/sculta/`:

- `build/sculta/hull_breach_fragment_kit.glb`
- `build/sculta/hull_breach_fragment_kit.png`
- `build/sculta/hull_breach_fragment_kit.log`
- `build/sculta/hull_breach_fragment_kit_iso.png` (additional inspection render, disposable)

## Current asset inventory after this batch

- `airlock_pressure_door`
- `cryo_pod`
- `data_core_rack`
- `docking_tunnel_ring`
- `eva_service_platform`
- `hull_breach_fragment_kit`
- `recovery_drone`
- `unity_calibration_assembly`

Next highest-value independent asset: plain repeated docking-tunnel midsection variant.
