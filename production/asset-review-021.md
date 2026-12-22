# Asset review 021 — circular docking-tunnel/rectangular-corridor transition adapter

Date: 2026-12-23
Validation command: `tools/validate_sculta_assets.sh`
GLB inspection command: `python3 tools/inspect_sculta_glb.py build/sculta/tunnel_corridor_transition_adapter.glb`

## Validation result

`tunnel_corridor_transition_adapter` passes strict Sculta evaluation with `WT=ok` and `NM=0` for every exported part. The complete asset batch also passes `tools/validate_sculta_assets.sh`. The GLB parses cleanly, preserves the intended group/material hierarchy and has no duplicate material names.

| Asset | Parts | Instances | GLB nodes | Mesh nodes | Mesh definitions | GLB primitives | Materials | glTF-axis overall size (m) | Lint warnings |
|---|---:|---:|---:|---:|---:|---:|---:|---|---:|
| `tunnel_corridor_transition_adapter` | 47 | 78 | 154 | 125 | 61 | 125 | 32 | 5.860 × 5.860 × 1.548 | 283 |

No duplicate glTF material names are present. In source space the adapter axis is `Y`; the glTF/Unity axes reorder that axial depth into Unity/glTF `Z`. The pressure-shell solid itself is approximately `5.49 × 1.44 × 5.49 m`; the larger overall GLB envelope includes the circular identity collar/flange, external stringers, service hatch, alignment keys and rectangular-collar hardware.

The final log contains no watertight failure, non-manifold failure, floating-shell, extreme-aspect, grazing micro-gap or compiler-clamp warning. Remaining lint is `282` intentional `PART_INTERSECTION` warnings plus one `THIN_WALL` on the circular compression gasket, both interpreted below.

## Measured interface problem being solved

Unity validation 002 established that direct circular-tunnel/rectangular-corridor abutment cannot be a production solution:

- rectangular corridor clear opening: `1.24 × 2.10 m`;
- circular docking-tunnel clear inner diameter: `4.60 m`;
- circular bore area / corridor opening area: `6.3821`;
- floor-aligned installation places the tunnel center `1.134 m` above the corridor center;
- centerline-aligned installation creates the same `1.134 m` floor step;
- docking-tunnel midsections tile at `0.98 m` pitch, with structural interface planes at local axial `Y=±0.49 m`.

The asset is therefore a floor-aligned pressure-bulkhead transition, not a visual plug, black aperture, scale cheat or centerline-aligned shortcut.

## Design intent and assembly standard

Created `assets/sculta/tunnel_corridor_transition_adapter.sculta` as a production-quality morphing pressure shell. Source comments document the dimensional assumptions: meters, Z-up, adapter axis `Y`, rectangular corridor connection plane at `Y=-0.72 m`, circular tunnel connection plane at `Y=+0.72 m`, corridor center at `Z=1.15 m`, and circular center at `Z=2.284 m` for floor-aligned installation.

- Overall axial length: `1.44 m` (`±0.72 m` about the source origin).
- Rectangular end preserves the corridor aperture exactly at `1.24 × 2.10 m` while landing on a larger bolted backing frame.
- Circular end preserves the full `4.60 m` docking-tunnel bore and lands flush on the first tunnel-midsection splice plane.
- The inner section morphs from a rounded rectangular/superellipse corridor aperture to the circular tunnel bore.
- The walking surface is floor-aligned across corridor, adapter and tunnel rather than centered on either shell centerline.
- The result is intentionally asymmetric: the small rectangular collar sits low in the large circular transition, matching the measured host geometry.

## Included detail

- Morphing pressure shell with separate inner/outer loft solids and a real cut-through bore.
- Circular tunnel pressure flange, ochre GF-731 identity collar, compressible gasket and 16-bolt flange circle.
- Exact rounded-rectangular corridor backing frame, compression gasket and inner bevel frame.
- Bolted side/header/sill fishplates with captured fasteners plus independent perimeter frame bolts.
- Internal and external hoop ribs following the morphing shell stations.
- Eight external longitudinal stringers.
- Floor-aligned walkway support frame, open grating, end thresholds, toe boards and underfloor cross/longitudinal beams.
- Raised cargo/tether guide rails and individual saddles.
- Freestanding double-height handrails because the shell walls diverge away from the floor-aligned walkway.
- External copper pipe, black cable and red cable following the shell surface.
- Ceiling service conduits and junction boxes routed above the protected corridor opening.
- Four roof lamp housings/lenses following the rising inner roof line.
- Warm low-level inspection strips along the walkway edges.
- Pivot-ready exterior service hatch with backing, cover, pull, screws and status lens.
- Orientation keys and a blank data plate for later Unity-side markings.

## Dimensions and construction logic

- Adapter axial length: `1.44 m`.
- Rectangular connection plane: source `Y=-0.72 m`; circular connection plane: source `Y=+0.72 m`.
- Corridor clear aperture: `1.24 × 2.10 m`, center `Z=1.15 m`.
- Circular bore: diameter `4.60 m`, center `Z=2.284 m`.
- Circular/rectangular center offset: `1.134 m`.
- Main shell endpoint outer sections: approximately `1.90 × 2.70 m` rounded-rectangle envelope at the corridor end and `5.52 m` circular envelope at the tunnel end before attached hardware.
- Circular pressure flange: outer radius `2.88 m`, inner radius `2.30 m`, axial thickness `0.14 m`.
- Identity collar: outer radius `2.93 m`, inner radius `2.77 m`, axial thickness `0.12 m`.
- Circular compression gasket: radial span `2.27..2.32 m`, axial thickness `0.040 m`; only this compressible rubber layer protrudes slightly inside the hard `2.30 m` bore radius.
- Rectangular backing frame: `1.90 × 2.70 m` envelope, `70 mm` thick, with the exact corridor-aperture hole.
- Walkway grate uses five longitudinal bars and nine cross bars over a separate structural support frame; it is a real open grate rather than a solid brown floor strip.
- Hoop/stringer intersections with the shell are deliberate welded/seated construction; bolt and fishplate intersections are deliberate clamped construction.

## Visual inspection and correction passes

The first Sculta multi-view render and strict critique were inspected before acceptance. The initial production assembly was already substantial, but it had correctable structural/readability problems rather than merely cosmetic lint noise:

1. several service/ceiling elements conflicted with backing frames, seals or lamp hardware;
2. a near-zero grazing gap appeared around the rectangular frame seating;
3. thin service conduits and very thin inspection strips triggered wall/aspect warnings;
4. the initial ceiling service routing crowded the roof lamps;
5. the first shell presentation risked reading as a large hollow shell unless the walkway, hoops, services and collar/flange layers were explicitly visible.

Purposeful Sculta corrections therefore:

- rerouted and widened the ceiling service conduits;
- reseated the backing frame/gasket/bevel-frame stack and removed the 1 mm grazing-gap warning;
- moved the ceiling conduits away from lamp housings/lenses;
- thickened the inspection strips to credible replaceable cassettes, eliminating the extreme-aspect warnings;
- preserved intentional mechanical intersections while removing accidental route/frame conflicts where practical;
- kept separate material groups for shell, ochre paint, flange steel, rubber, copper/black/red services, walkway steel, yellow guide/handrails and warm/cold emitters.

The final standard Sculta preview was inspected again after these corrections. The asset reads as a pressure transition with visible rectangular collar, circular flange, shell hoops/stringers, floor-aligned grate/handrails and service hardware rather than as an empty tunnel mouth.

## Unity assembly inspection and correction passes

The adapter was integrated into the reusable Unity validation scaffold as a two-station tunnel/corridor mockup:

- left/production station: corridor modules, production adapter and floor-aligned docking-tunnel midsections;
- right/reference station: direct centerline-aligned tunnel/corridor abutment without the production adapter, retaining the red floor-step witness as a negative example.

The first integrated renders established correct scale and orientation but were not sufficient evidence composition. Multiple purposeful scaffold revisions adjusted camera targets, added close interior/roof/collar/tunnel fill lights, extended the production tunnel run to three midsections and recomposed the overview/context/walkway/collar/flange shots. The final eight transition screenshots were personally inspected:

- `transition_mockup_overview.png` clearly contrasts the production floor-aligned assembly with the centerline-aligned reference;
- `transition_production_adapter_context.png` shows the raised circular shell/flange relative to the small corridor modules;
- `transition_production_adapter_interior.png` shows the corridor approach, rectangular collar, floor-aligned walkway, handrails and ceiling services;
- `transition_adapter_walkway_macro.png` shows the open grate, thresholds, guide rails, toe boards and handrail bases;
- `transition_adapter_rectangular_collar_macro.png` shows the backing frame/gasket/fishplate layer at the corridor interface;
- `transition_adapter_circular_flange_macro.png` is a close exterior detail of the hoop/stringer/flange-edge construction;
- `transition_rectangular_opening_macro.png` reverse-reads the small rectangular collar inside the large circular transition;
- `transition_centerline_floor_step.png` preserves the measured failure mode of direct centerline alignment.

The straight interior view naturally has a dark distant circular field because the bore is open and the tunnel continues away from the camera. That is not evidence of a closed wall or missing cut-through: the reverse opening view, walkway macro, bore lights and numerical aperture scans demonstrate the open circular/rectangular path. The circular-flange macro is intentionally close and abstract enough to emphasize hoop/stringer material layering rather than serve as a wide flange portrait; the overview/context images carry the wider flange composition.

No missing material, axis inversion, broad inverted-normal lighting symptom or confirmed z-fighting is visible in the final stills.

## Unity measured closure

Final measured interface values from `build/unity-validation/reports/validation-report.json`:

| Measurement | Final value | Closure interpretation |
|---|---:|---|
| Floor-aligned walkway vertical mismatch | `0 m` | host walking datums can be aligned exactly |
| Floor-aligned tunnel center offset above corridor center | `1.134 m` | measured required offset reproduced |
| Centerline-aligned floor step | `1.134 m` | negative reference remains visible/measurable |
| Circular tunnel area / corridor opening area | `6.3821` | host area mismatch reproduced |
| Adapter rectangular backing frame to corridor end-frame axial gap | `0 m` | rectangular structural interface lands flush |
| Adapter rectangular fishplates straddle corridor interface | `yes` | bolted clamp logic crosses the joint |
| Adapter rectangular collar measured clear opening | `1.24 × 2.10 m` | corridor aperture preserved exactly |
| Adapter rectangular collar matches corridor aperture | `yes` | no unintended rectangular narrowing |
| Adapter circular flange measured clear diameter | `4.60 × 4.60 m` | tunnel bore preserved |
| Adapter circular aperture matches tunnel bore | `yes` | no circular bottleneck introduced |
| Adapter measured circular/rectangular clear-area ratio | `6.3821` | adapter preserves the host ratio |
| Adapter circular center offset above corridor center | `1.134 m` | floor-aligned asymmetry is correct |
| Adapter circular flange to tunnel splice axial gap | `0 m` | circular pressure flange lands flush on the tunnel module |
| Adapter circular flange bolts straddle tunnel interface | `yes` | bolted clamp logic crosses the circular joint |
| Adapter walkway top minus corridor grate top | `+0.002 m` | approximately flush walking transition |
| Adapter walkway top minus tunnel grate top | `+0.002 m` | approximately flush walking transition |

The interface is numerically closed at the visual/interface-validation level: both structural joints are flush, both bolt systems straddle their interfaces, clear apertures are preserved, and the walking surface closes within approximately `2 mm` at both ends.

## Interpreting the lint warnings

The `282` `PART_INTERSECTION` warnings are deliberate manufactured-contact relationships rather than accidental floating geometry:

- flange bolts penetrate/seat into the circular pressure flange and shell;
- rectangular fishplates and captured bolts clamp the corridor collar/backing-frame stack;
- internal/external hoops, longitudinal stringers and shell ribs bite into the pressure shell as welded ribs;
- guide-rail saddles penetrate the guide rails/grate as fastened hardware;
- lamp housings/lenses, hatch backing/cover/pull/status lens and screws overlap as assembled sheet-metal/service hardware;
- handrail posts, feet and rails intersect as welded mechanical assemblies;
- underfloor beams/cross ribs and walkway support elements overlap as structural seating;
- cable/pipe routes seat against shell/flange/junction surfaces.

The single `THIN_WALL` warning is `tunnel_compression_gasket` with `wall_proxy=0.0034`. This is a deliberate compressible elastomer seal: the hard steel flange never reduces the `2.30 m` bore radius, while the thin rubber ring protrudes slightly inward and compresses in service. It should not be thickened into a hard wall because that would misrepresent the sealing function. The rectangular gasket is thicker and does not warn.

Visual corrections removed the accidental service/frame conflicts, lamp crowding, grazing gap and extreme-aspect strips rather than explaining those away. Remaining intersections should continue to be watched in interactive/grazing inspection, but they are intentional assembly overlaps.

## Current simplifications

- Gaskets are rigid geometric stand-ins for compressible seals; deformation and bolt preload are not simulated.
- Bolt threads, weld beads and gasket retention grooves are not modeled.
- The morphing pressure shell uses 32 angularly matched loft sections; it is faceted hard-surface construction consistent with the existing production language, not a perfectly smooth CFD-like transition.
- Cables/pipes are rigid tubes without slack, branching or clip spacing variation.
- The blank data plate is reserved for Unity-side markings/decals rather than Sculta microtext.
- Validation proves visual/interface closure, not pressure load, collision or traversability.

## Next quality pass

1. Interactive/video grazing-angle inspection of the circular flange gasket, rectangular fishplate stack and shell hoop/stringer seams if this becomes a hero route.
2. Optional bolted clamp lugs or segmented installation seams if the adapter needs to read as field-installable rather than factory-welded.
3. Optional Unity material pass for worn painted steel, rubber compression, gasket shadowing and grime accumulation at the walkway edges.
4. Collision/traversability validation remains separate from this visual/interface validation.

## Generated artifacts

Generated previews and GLB/log output are in ignored `build/sculta/`:

- `build/sculta/tunnel_corridor_transition_adapter.glb`
- `build/sculta/tunnel_corridor_transition_adapter.png`
- `build/sculta/tunnel_corridor_transition_adapter.log`

Final Unity evidence is in ignored `build/unity-validation/screenshots/`:

- `transition_mockup_overview.png`
- `transition_production_adapter_context.png`
- `transition_production_adapter_interior.png`
- `transition_adapter_walkway_macro.png`
- `transition_adapter_rectangular_collar_macro.png`
- `transition_adapter_circular_flange_macro.png`
- `transition_rectangular_opening_macro.png`
- `transition_centerline_floor_step.png`
