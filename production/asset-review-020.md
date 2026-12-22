# Asset review 020 — airlock pressure-door/corridor interface adapter

Date: 2026-12-23
Validation command: `tools/validate_sculta_assets.sh`
GLB inspection command: `python3 tools/inspect_sculta_glb.py build/sculta/airlock_door_corridor_adapter.glb`

## Validation result

`airlock_door_corridor_adapter` passes strict Sculta evaluation with `WT=ok` and `NM=0` for every exported part. The complete asset batch also passes `tools/validate_sculta_assets.sh`. The GLB parses cleanly, preserves shared instancing for fishplates, bolts, cleats, seams, hinges and retainers, and has no duplicate material names.

| Asset | Parts | Instances | GLB nodes | Mesh nodes | Mesh definitions | GLB primitives | Materials | Source-space overall size (m) | Lint warnings |
|---|---:|---:|---:|---:|---:|---:|---:|---|---:|
| `airlock_door_corridor_adapter` | 28 | 61 | 104 | 89 | 41 | 89 | 25 | 1.69 × 0.409 × 2.46 (X width × Y axial depth × Z height) | 125 |

No duplicate glTF material names are present. The inspector reports glTF-axis size as `1.690 × 2.460 × 0.409 m`; the height/depth axes are reordered by the normal Z-up/glTF export convention. The final log contains no `FLOATING_SHELL`, watertight, non-manifold, thin-wall, extreme-aspect, grazing micro-gap or compiler-clamp warnings.

## Measured interface problem being solved

Unity validation 002 established that direct structural-flush placement is geometrically correct at the main frames but not production-compatible at the walking/header interface:

- door frame to corridor end-frame axial gap: `0 m`;
- corridor end threshold into door threshold axial overlap: `17.5 mm`;
- overlap bounds region: approximately `0.88 m` wide × `0.0475 m` high;
- moving the door by `17.5 mm` would only reopen the same amount as a structural frame gap;
- corridor clear opening: `1.24 × 2.10 m`;
- pressure-door clear opening: `1.08 × 2.05 m`;
- corridor floor grate is `6 mm` above the pressure-door threshold and `16 mm` above the door-frame sill.

This adapter is therefore a clamping/transition shell across the zero-thickness structural interface, not an axial spacer and not a hidden translation of either host asset.

## Design intent and assembly standard

Created `assets/sculta/airlock_door_corridor_adapter.sculta` as a production-quality bolted threshold/header/frame adapter. Source comments document the dimensional and placement assumptions: meters, Z-up, corridor on negative Y, pressure door on positive Y, and the structural interface plane at `Y=0`.

- Corridor-side backing ring matches the corridor `1.68 × 2.46 m` outer frame standard and preserves the `1.24 × 2.10 m` corridor aperture.
- Door-side backing ring matches the pressure-door structural frame envelope while leaving the smaller `1.08 × 2.05 m` door bottleneck legible.
- Inclined side-jamb reducer sheets converge in depth from the corridor aperture toward the pressure-door frame. Their measured Unity door-end hard clear width is `1.0885 m`, so the hard adapter sheet does not narrow the `1.08 m` pressure-door bottleneck.
- Compressible continuous jamb stops sit just outside that bottleneck; measured clear width across the rubber stops is `1.086 m`.
- A sloped header reducer closes the measured `50 mm` height difference and carries a separate compression gasket/retainer.
- A removable threshold bridge laps both host thresholds and covers the `17.5 mm` axial overlap zone. It slopes down toward the pressure door by approximately `5.8 mm`, matching the measured walking-surface datum difference.
- Backing rings are deliberately separated from the interface plane by the reducer-shell depth. They clamp the shell assembly across the two host frames rather than pretending to occupy the zero-thickness structural interface.

## Included detail

- Corridor and door rounded-square backing rings with correct aperture holes.
- Two inclined side-jamb reducer sheets, outer mounting angles, compressible rubber stops and short bright-steel retainer caps.
- Sloped header reducer panel, segmented transverse seam strips, compression gasket and metal retainer.
- Removable pivot-ready threshold bridge with slope-matched raised cleats, countersunk fasteners, underside support ribs, end curbs and three hinge barrels.
- Bolted side/header fishplates with captured bolt heads in the shared prototypes.
- Independent perimeter frame bolts.
- Pivot-ready service access panel with bezel, screws, pull handle and separate cover pivot.
- Service junction box, cover, cable glands, black crossing cable and red wire routed above the clear aperture.
- Warm guide-lamp housings/lenses on both reducer cheeks.
- Ochre alignment keys, inspection plate and threshold witness strip for orientation/material zoning.

## Dimensions and construction logic

- Overall envelope: approximately `1.69 m` wide × `0.409 m` axial depth × `2.46 m` high.
- Structural interface plane: `Y=0`; the shell extends roughly `0.208 m` into the corridor side and `0.201 m` into the door side.
- Corridor backing ring: `1.68 × 2.46 m` envelope around the `1.24 × 2.10 m` aperture, `34 mm` thick.
- Door backing ring: `1.54 × 2.30 m` envelope around the `1.08 × 2.05 m` aperture, `34 mm` thick.
- Reducer axial progression per jamb: corridor mouth `X=±0.612 m`, mid-plane `X=±0.588 m`, door end `X=±0.550 m` before thickness; Unity measured hard inner clear width after thickness/conversion is `1.0885 m`.
- Header reducer: corridor opening top `Z=2.20 m` to pressure-door header `Z=2.15 m` over the adapter depth.
- Threshold bridge: `1.02 × 0.34 m`, `14 mm` thick, rotated approximately `1°`; end heights are matched to the measured host walking surfaces rather than guessed.
- Raised cleats: `22 mm` high section, embedded into the bridge as welded tread strips rather than surface decals.
- Service panel: approximately `220 × 300 mm`, with a separate hinge-side pivot.

## Visual inspection and correction passes

The first large Sculta iso/front/back renders were inspected before acceptance. The initial version already had the correct frame/threshold composition, but the inspection exposed several real issues:

1. the black/red service cable pair crossed the upper clear aperture;
2. the ochre alignment keys were positioned mostly inside the opening and read as floating strips;
3. the junction box and left guide lamp crowded/overlapped each other;
4. thin seam/witness/cleat strips triggered extreme-aspect warnings;
5. the right reducer sheet was difficult to read because material values collapsed into the dark backing frame.

A purposeful Sculta correction pass therefore:

- rerouted both service lines above the clear aperture;
- moved the alignment keys and data plate onto frame/jamb material;
- shifted the junction box outward and reseated its glands;
- thickened seam strips, witness strip, retainer and cleats to mechanically credible sections, removing all extreme-aspect warnings;
- lightened the reducer-sheet material and corrected bolt/cleat placement.

The corrected large iso/front/back renders were inspected again. The adapter now reads as layered bolted hardware rather than a black picture frame: the left inclined reducer wall is visible in iso, both guide lamps are legible, the header seam/gasket line is present, fishplates/fasteners are readable, and the threshold bridge/cleat stack is explicit.

After the first Unity assembly measurement, a second small geometry correction moved the hard reducer door-end sheets outward by `5 mm` per side. This changed the measured door-end hard clear width from `1.0787 m` to `1.0885 m`, eliminating the slight unintended encroachment into the `1.08 m` pressure-door bottleneck. The final 1000 px iso render was inspected after that correction.

## Unity assembly inspection and correction pass

The adapter was added to the reusable Unity validation scaffold in the measured structural-flush door/corridor assembly. The first rendered close-ups confirmed correct scale and placement, but two camera macros shot too directly through the open bottleneck and mostly framed the pressure-door hardware instead of the adapter. The threshold stack was also underlit despite being geometrically correct.

A scaffold correction pass therefore:

- reframed the adapter face and reducer detail macros toward the jamb/backing-ring stack;
- added a close warm inspection fill at the adapter threshold;
- corrected the bridge closure metric so it tests coverage of the measured `17.5 mm` overlap zone rather than requiring the bridge to span the full length of either host threshold.

The final Unity screenshots were personally inspected. The assembly context, interior approach, frame-joint macro, ceiling/header view, threshold macro and recomposed adapter macros show the adapter at correct scale with no missing material, axis inversion, broad inverted-lighting symptom or confirmed z-fighting. The reducer remains visually subtle in a straight-on corridor view because it is recessed in depth and must preserve the passage; its inclined surface and layered jamb stack are visible in the oblique/frame-joint evidence.

## Unity measured closure

Final measured interface values from `build/unity-validation/reports/validation-report.json`:

| Measurement | Final value | Closure interpretation |
|---|---:|---|
| Door frame to corridor end-frame axial gap | `0 m` | unchanged correct structural-flush datum |
| Corridor end threshold into door threshold axial overlap | `0.0175 m` | underlying host condition still measured, not hidden by translation |
| Adapter axial span relative to flush interface | `-0.2077 .. +0.201 m` | shell straddles both sides of the interface |
| Adapter straddles zero-thickness structural interface | `yes` | clamping shell, not spacer |
| Adapter bridge/corridor-threshold axial coverage | `0.035 m` | positive lap onto corridor threshold |
| Adapter bridge/door-threshold axial coverage | `0.225 m` | positive lap onto door threshold |
| Adapter threshold bridge covers host overlap zone | `yes` | covers the measured `17.5 mm` overlap zone with margin |
| Adapter corridor-end bridge top minus corridor grate top | `+0.0019 m` | approximately flush within validation tolerance |
| Adapter door-end bridge top minus door threshold top | `+0.0021 m` | approximately flush within validation tolerance |
| Adapter threshold bridge corridor-to-door drop | `0.0058 m` | matches measured `6 mm` datum difference |
| Adapter continuous jamb-seal clear width | `1.086 m` | rubber remains outside the hard door bottleneck |
| Adapter hard reducer door-end clear width | `1.0885 m` | pressure-door bottleneck preserved |
| Adapter preserves pressure-door bottleneck | `yes` | final closure state |

The interface is now closed at the validation level: the structural frames remain flush, the overlap zone is physically bridged, walking-surface height closure is approximately `2 mm` at both ends, and the door bottleneck remains legible/preserved.

## Interpreting the lint warnings

All 125 lint items are `PART_INTERSECTION`. There are no other warning classes in the final log.

They are intentional manufactured-contact relationships:

- backing rings, reducer sheets, angles, gaskets and retainers overlap as layered clamped construction;
- fishplates overlap backing rings and their captured bolt heads penetrate the plate/frame stack;
- threshold cleats, hinge barrels, support ribs, curbs and fasteners penetrate the removable bridge as welded/fastened hardware;
- service panel/bezel/screws/pull hardware overlap as assembled sheet-metal parts;
- cable glands and service tubes penetrate junction/bulkhead surfaces;
- guide-lamp lenses seat in housings;
- alignment keys and inspection plates bear into frame/jamb surfaces.

The cable/aperture conflict, floating alignment keys and lamp/junction crowding found in visual inspection were structurally removed rather than explained away. Remaining intersections should continue to be watched in interactive/grazing inspection, but they are deliberate assembly overlaps rather than accidental floating shells.

## Current simplifications

- The adapter is a hard-surface production shell; flexible gasket compression, bolt threads, seal deformation and installation fasteners inside host frames are not simulated.
- The threshold bridge is pivot-ready as a removable assembly, but no latch/lock linkage is modeled yet.
- The inclined reducer sheets are faceted sheet metal consistent with the existing corridor language, not smooth aerodynamic fairings.
- Service cables are rigid tube representations with gland hardware; no harness branching or slack simulation.
- The adapter does not remove the underlying host-threshold overlap geometry; it covers and closes it as a real interface layer. A future destructive host-interface revision could instead rework the corridor/door thresholds directly, but that is not assumed here.

## Next quality pass

1. Interactive or video grazing-angle inspection of the threshold bridge, reducer sheets and backing-ring seams if this interface becomes a hero camera path.
2. Optional latch hardware for the removable threshold bridge and a more detailed service-panel interior.
3. Optional Unity material pass for worn galvanized tread, rubber compression and painted witness markings; Sculta colors remain identification/preview materials.
4. Collision/traversability validation remains separate from this visual/interface validation.

## Generated artifacts

Generated previews and GLB/log output are in ignored `build/sculta/`:

- `build/sculta/airlock_door_corridor_adapter.glb`
- `build/sculta/airlock_door_corridor_adapter.png` (standard validation render)
- `build/sculta/airlock_adapter_iso_corrected.png` (inspection render, disposable)
- `build/sculta/airlock_adapter_front_corrected.png` (inspection render, disposable)
- `build/sculta/airlock_adapter_back_corrected.png` (inspection render, disposable)
- `build/sculta/airlock_adapter_final_iso.png` (final inspection render, disposable)
- `build/sculta/airlock_door_corridor_adapter.log`

Final Unity evidence is in ignored `build/unity-validation/screenshots/`, especially:

- `door_corridor_context_iso.png`
- `door_corridor_interior_approach.png`
- `door_corridor_threshold_macro.png`
- `door_corridor_frame_joint_macro.png`
- `door_corridor_adapter_face_macro.png`
- `door_corridor_adapter_reducer_detail.png`
- `door_corridor_ceiling_axis.png`
