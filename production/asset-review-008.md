# Asset review 008 — data-core connector, lock and circuit refinement

Date: 2026-12-22
Validation command: `tools/validate_sculta_assets.sh`
GLB inspection command: `python3 tools/inspect_sculta_glb.py build/sculta/data_core_rack.glb`

## Validation result

The refined `data_core_rack` passes strict Sculta evaluation with `WT=ok` and `NM=0` for every exported part. The GLB was parsed as a glTF binary file to confirm hierarchy, mesh reuse, material slots and unique material names.

| Asset | Parts | Instances | GLB nodes | Mesh nodes | Mesh definitions | GLB primitives | Materials | Source-space overall size (m) | Lint warnings |
|---|---:|---:|---:|---:|---:|---:|---:|---|---:|
| `data_core_rack` | 34 | 94 | 143 | 128 | 48 | 128 | 37 | 1.16 × 0.98 × 1.55 (X width × Y depth × Z height) | 106 |

No duplicate glTF material names are present. The inspector reports glTF-axis size as `1.160 × 1.550 × 0.980 m`; the middle axis is source-space height after the normal Z-up/glTF conversion. The overall envelope remains consistent with the original rack because the refinement adds close-up mechanical/electronic detail rather than increasing the extraction pose.

## Interpreting the lint warnings

All 106 lint items are `PART_INTERSECTION`. There are no watertightness failures, non-manifold edges, floating-shell warnings, thin-wall warnings, extreme-aspect warnings, grazing micro-gap warnings or compiler clamp warnings in the final log.

The increase over the original 27-warning review is expected because the rack is now a denser manufactured assembly:

- copper fins and manifold bars seat into the cartridge side and heat-pipe clamps;
- rear connector pins enter the plug body while the plug itself seats into the cartridge rear;
- the rack socket mounts into the backplane and the cable tail overlaps both as a plugged service line;
- solenoid coil, caps, plunger, mount, lock plate and wire tail overlap as a functional clamped assembly;
- rail carriage blocks, bright rollers and end stops deliberately intersect the telescoping slide rails;
- cover frame strips and screws clamp the transparent cover;
- chips, vias, edge fingers and trace strips sit on or slightly into the circuit substrate;
- pre-existing rails, heat pipes, lamps, loose bolts, rack fasteners and handle hardware retain their intentional mounted intersections.

These relationships are appropriate for a close-up real-time hero asset. They still need Unity close-up review for unintended z-fighting. Fixed brackets and weldments can be boolean-unioned later if necessary, but the cartridge, plunger, handle, cover, connector pins and service hardware should remain separate nodes/material slots.

## Refinement additions

The data-core rack now includes:

- Corrected dense copper side radiator:
  - 30 thin fin plates oriented in the X/Z plane and repeated along the extraction axis, matching the long side radiator in the reference rather than the original narrow cross-width strip;
  - upper/lower copper manifold bars running along the fin array;
  - deliberate overlap with existing heat pipes as clamped thermal hardware.
- Rear blind-mate connector system:
  - separate cartridge rear plug housing;
  - 12 instanced gold connector pins;
  - rack-side backplane;
  - socket housing with 12 real cut-through holes;
  - visible extraction gap between withdrawn pin tips and the socket face;
  - rigid black socket cable tail.
- Retracted locking solenoid assembly:
  - bolted/mounted bracket;
  - copper coil body;
  - separate steel end caps;
  - bright plunger held clear of the partially extracted cartridge;
  - cartridge-side lock plate;
  - red/black service wire tail.
- Much richer circuit layering below the transparent cover:
  - 7 orthogonal cyan trace instances in addition to the original horizontal traces;
  - 8 gold via dots;
  - 12 gold edge-connector fingers along the front board edge;
  - 3 large and 3 small raised black chip packages;
  - separate metal cover-retaining frame and 4 cover screws.
- Telescoping-rail mechanical detail:
  - 8 instanced carriage blocks tying upper/lower rails to the cartridge travel path;
  - 4 front end stops;
  - 8 bright carriage rollers.

GLB node inspection confirms 12 `rear_connector_pin` nodes, 12 `edge_connector_finger` nodes, 6 chip nodes, 8 rail-carriage blocks, 8 carriage rollers and the single holed `rack_connector_socket` node.

## Dimensions and mechanical layout

- Rack outer size remains `1.16 m` wide × `1.55 m` high; rack/frame depth and extracted cartridge envelope remain within approximately `0.98 m` along Y.
- Cartridge remains `0.62 m × 0.48 m × 0.32 m`, partially extracted along `-Y` with its pivot preserved for animation.
- Copper fins: `45 mm` protrusion in X, `4.5 mm` thickness in Y, `205 mm` height, `11 mm` spacing, 30 plates over approximately `0.32 m` of cartridge length.
- Rear plug: `0.34 m` wide × `0.05 m` deep × `0.10 m` high.
- Connector pins: `12 mm` diameter × `40 mm` long, 6 columns × 2 rows.
- Rack socket: `0.38 m × 0.10 m × 0.14 m`, with twelve `20 mm` diameter cut holes; pin tips stop approximately `30 mm` in front of the socket face in the extracted pose.
- Solenoid coil: `90 mm` diameter × `0.14 m` long; end caps `104 mm` diameter; plunger `28 mm` diameter × `0.10 m` long.
- Solenoid plunger is staged retracted with a visible gap to the cartridge side so the current partial-extraction pose remains mechanically coherent.
- Rail carriage blocks: `70 mm × 88 mm × 42 mm`; rollers `32 mm` diameter; end stops `68 mm × 32 mm × 46 mm`.
- Cover retaining frame thickness is `12 mm`; cover screws are `14 mm` diameter.

## Visual inspection and correction pass

The pre-refinement preview was inspected against `references/04-Data-Core-Recovery.png`. The largest mismatch was not just missing connector hardware: the copper fin array was too narrow and oriented so the dense long side radiator did not read from the hero angle. The first correction pass therefore reoriented and densified the fins, added the connector/solenoid systems and substantially increased circuit layering.

The resulting 900 px iso preview was inspected again. The fin block, transparent cover frame, gold edge fingers, chips/traces and solenoid were readable, but the projecting slide rails still looked like unsupported floating bars. A second correction pass added carriage blocks and end stops. Those initially read as oversized plain cubes, so they were reduced in size and supplemented with bright roller cylinders. The final iso preview now reads much closer to the reference's telescoping rail machinery: dense copper fins, layered translucent cover electronics, solenoid/lock hardware, terminated rails, rollers, loose bolts and rack framing are all visible.

## Current simplifications

- Rear connector holes are real geometry, but pin keying, chamfered pin tips, socket contact springs and connector latch shells are simplified.
- The solenoid is a compact visual mechanism; no complete latch linkage, return spring, wiring connector or service fasteners yet.
- Chip packages lack individual leg rows and silkscreen; vias/fingers/traces are geometric but still coarse compared with real PCB density.
- Cover screws are simple cylinders without slots/hex recesses.
- Rails now have carriage/roller detail but no full telescoping multi-stage rail cross-section.
- The transparent cover remains a simple smoked blue volume without scratches, edge thickness variation or internal reflection layering.
- No hand/glove interaction, drone or background cable spools are part of this asset.

## Next quality pass

1. Add chip leg rows, connector keying chamfers and a few larger capacitors/transformers under the cover.
2. Add solenoid return spring, lock-bolt engagement detail and a fully seated/locked alternate pose.
3. Refine telescoping rail cross-sections and add rail fasteners or bearing cages visible at the ends.
4. Unity 6000.6.0f1 close-up review: copper roughness, cover transmission, emissive trace bloom, contact shadows and deliberate intersections.
5. Consider a separate background cable-spool/catwalk asset rather than expanding this hero rack beyond its interaction focus.

## Generated artifacts

Generated previews and GLB/log output are in ignored `build/sculta/`:

- `build/sculta/data_core_rack.glb`
- `build/sculta/data_core_rack.png`
- `build/sculta/data_core_rack.log`
- `build/sculta/data_core_rack_iso.png` (additional inspection render, disposable)

## Current asset inventory after this batch

- `airlock_corridor_module`
- `airlock_pressure_door`
- `cryo_pod`
- `data_core_rack`
- `docking_tunnel_midsection`
- `docking_tunnel_ring`
- `eva_service_platform`
- `hull_breach_fragment_kit`
- `recovery_drone`
- `unity_calibration_assembly`

Next highest-value independent asset: recovery-drone segmented mechanical limbs, rear foot pads, hydraulic details and claw knuckles.
