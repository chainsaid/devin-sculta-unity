# Asset review 019 — airlock corridor connection trim and restrained light-out cue

Date: 2026-12-23
Validation command: `tools/validate_sculta_assets.sh`
GLB inspection command: `python3 tools/inspect_sculta_glb.py build/sculta/airlock_corridor_connection_trim.glb`

## Validation result

`airlock_corridor_connection_trim` passes strict Sculta evaluation with `WT=ok` and `NM=0` for every exported part. The complete asset batch also passes `tools/validate_sculta_assets.sh`. The GLB parses cleanly, preserves shared instancing for repeated bolts/fishplates/cleats/hinges and has no duplicate material names.

| Asset | Parts | Instances | GLB nodes | Mesh nodes | Mesh definitions | GLB primitives | Materials | Source-space overall size (m) | Lint warnings |
|---|---:|---:|---:|---:|---:|---:|---:|---|---:|
| `airlock_corridor_connection_trim` | 16 | 32 | 59 | 48 | 23 | 48 | 19 | 1.73 × 0.29 × 2.53 (X width × Y depth × Z height) | 31 |

No duplicate glTF material names are present. The inspector reports glTF-axis size as `1.730 × 2.525 × 0.288 m`; the depth/height axes are reordered by the normal Z-up/glTF export convention. The final log contains no `FLOATING_SHELL`, watertight, non-manifold, thin-wall, extreme-aspect, grazing micro-gap or compiler-clamp warnings.

## Design intent and connection standard

Created `assets/sculta/airlock_corridor_connection_trim.sculta` as an independent bolted collar that can be placed selectively at some 1.20 m corridor joints to break the otherwise uniform repeated-module cadence. It is not a replacement for `airlock_corridor_module`; it is a sparse connection/trim asset intended to be instanced only at selected interfaces.

- The trim frame uses the same rounded-square cross-section generator as the production corridor module.
- Clear opening remains `1.24 m` wide × `2.10 m` high, so the collar does not reduce the passage/door coordination standard.
- Main collar envelope is `1.68 × 2.46 m`, matching the corridor end-frame standard; the raised outer bead reaches approximately `1.73 × 2.51 m` as local surface-mounted connection hardware.
- The collar is `120 mm` deep axially and is intended to straddle the `Y=0` joint plane of two adjacent corridor modules.
- A separate `140 mm` deep rubber compression ring remains inside the frame as a replaceable seal.

## Included detail

- Holed rounded-square main splice frame, raised outer bead and separate inner rubber gasket.
- Six vertical side fishplates plus five top/bottom fishplates, each with captured bolt heads in the shared manufactured prototypes.
- Eight additional perimeter interface bolts on clear frame runs.
- Removable pivot-ready threshold bridge, `1.00 × 0.27 m`, with five raised transverse cleats and three separate hinge barrels.
- Overhead service connector cassette with three real circular socket shells and black/red/copper connector inserts.
- A short slack cable loop above the cassette.
- Separate pivot-ready connector cover plate hanging below the cassette on two enlarged hinge barrels.
- Asymmetric ochre alignment keys on clear side-frame runs.
- One warm emissive guide lamp on the left and one unlit dark lens on the right, providing a restrained light-out cadence cue without converting the whole collar into a damaged module.

## Dimensions and construction logic

- Main frame: `1.68 × 2.46 m` rounded-square envelope, `120 mm` axial depth.
- Raised outer bead: approximately `1.73 × 2.51 m`, `52 mm` axial depth.
- Inner compression gasket: `1.35 × 2.21 m` outer envelope around the unchanged `1.24 × 2.10 m` clear opening, `140 mm` axial depth.
- Side fishplate: `170 × 250 mm` face size, `26 mm` thick, with four `20 mm` diameter bolt heads in the shared prototype.
- Top/bottom fishplate: `240 × 150 mm` face size, `26 mm` thick, with four bolt heads.
- Threshold bridge: `1.00 × 0.27 m`, `38 mm` thick; cleats are `12 mm` high above the bridge surface after the correction pass.
- Connector cassette: `560 × 160 × 140 mm`; socket shells are `70 mm` outer diameter, `50 mm` inner diameter and `35 mm` deep.
- Guide lenses: `95 × 45 mm` face size; only the left lens is emissive.

## Visual inspection and correction pass

The first 900 px iso render was inspected before acceptance. The collar already read as a distinct bolted frame rather than another plain corridor hoop, and the connector sockets, hanging cover, alignment keys and threshold cleats were visible. However the first version had three quality issues:

1. the ochre alignment keys intersected side fishplates, creating cluttered hardware collisions rather than deliberate layered assembly;
2. the threshold cleats were extremely thin ribbons and triggered an `EXTREME_ASPECT` warning;
3. the outer bead/fishplates and connector-cover hinge barrels were too visually subdued in the unlit preview, making the collar read closer to a uniform black frame than intended.

A purposeful correction pass therefore:

- moved both alignment keys into clear frame runs, eliminating the key/fishplate collisions;
- thickened and widened the threshold cleats so they are credible raised treads and removed the extreme-aspect warning entirely;
- brightened/reduced the metallic harshness of the outer bead and fishplate material for better layer separation;
- enlarged the connector-cover hinge barrels so the hanging cover reads as attached hardware.

The corrected iso render, front render and enlarged front crop were inspected. The fishplate/bolt cadence is now clear, the alignment keys sit in clean spaces, the warm/dead guide-lamp contrast is readable, the connector cassette/cover assembly is legible and the threshold bridge reads as a removable treaded part. The collar remains dark and industrial, but no longer collapses visually into the base module's plain end hoop.

## Interpreting the lint warnings

All 31 lint items are `PART_INTERSECTION`. There are no other warning classes in the final log.

They are intentional manufactured-contact relationships:

- compression gasket and raised bead overlap the splice frame as layered collar construction;
- fishplates overlap frame/gasket surfaces where bolted on;
- bolts are embedded in their plates/frame;
- threshold cleats and hinge barrels penetrate the removable bridge as welded/fastened hardware;
- connector sockets and colored inserts penetrate their cassette shells;
- the cable loop contacts the cassette/frame at service penetrations;
- lamp lenses seat in housings;
- alignment keys bear into the rubber/frame edge.

The key/fishplate overlaps visible in the first version were not accepted; they were structurally removed by repositioning the keys. The remaining intersections should still be checked for z-fighting/contact-shadow behavior in Unity close-up, but no avoidable floating hardware is present.

## Current simplifications

- This is a trim/collar asset only; it does not include a full corridor wall volume, floor grate, ceiling services or pressure-door leaf.
- The trim is modeled centered at the joint plane for convenient placement; exact overlap with adjacent corridor modules remains an assembly/Unity validation task.
- The dead guide lamp is represented by a dark lens material, not broken glass or cracked fragments.
- Cable slack is a short rigid tube loop; no flexible harness simulation or branching connector pins yet.
- Fishplates use repeated shared prototypes; a future hero joint could add one-off mismatched repair plates for stronger damage asymmetry.
- No Unity tiling or light-bake validation has been performed yet.

## Next quality pass

1. In Unity 6000.6.0f1, instance two corridor modules with this collar at their shared interface; check clear-opening alignment, gasket z-fighting, threshold walkability and whether the outer bead conflicts with exterior module stiffeners.
2. Build a repeated corridor test using normal joints plus sparse trim joints to verify that the cadence is broken without becoming noisy.
3. If needed, add a fully damaged/light-out corridor module variant using this trim's connector/threshold hardware as shared detail language.
4. Consider selective boolean union of fixed collar weldments in simplified exports while keeping threshold bridge, connector cover and removable service hardware independent.

## Generated artifacts

Generated previews and GLB/log output are in ignored `build/sculta/`:

- `build/sculta/airlock_corridor_connection_trim.glb`
- `build/sculta/airlock_corridor_connection_trim.png` (standard validation render)
- `build/sculta/airlock_corridor_connection_trim_iso.png` (inspection render, disposable)
- `build/sculta/airlock_corridor_connection_trim_front.png` (inspection render, disposable)
- `build/sculta/airlock_corridor_connection_trim_front_crop.png` (inspection crop, disposable)
- `build/sculta/airlock_corridor_connection_trim.log`
