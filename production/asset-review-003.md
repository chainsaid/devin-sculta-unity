# Asset review 003 — docking tunnel ring module

Date: 2026-12-22
Validation command: `tools/validate_sculta_assets.sh`

## Validation result

`docking_tunnel_ring` passes strict Sculta evaluation with `WT=ok` and `NM=0` for every exported part. The GLB was parsed as a glTF binary file to confirm hierarchy, shared meshes, material slots and unique material names.

| Asset | Parts | Instances | GLB nodes | Meshes | Materials | Overall size (m) | Lint warnings |
|---|---:|---:|---:|---:|---:|---|---:|
| `docking_tunnel_ring` | 16 | 117 | 144 | 29 | 23 | ≈5.58 × 1.02 × 5.58 | 200 |

No duplicate glTF material names are present.

## Interpreting the warning count

All 200 remaining lint items are `PART_INTERSECTION`; there are no watertightness failures, non-manifold edges, floating-shell warnings or thin-wall warnings. The count is high because the asset deliberately uses lightweight instances for repeated construction pieces, so each physical contact is reported pairwise:

- 12 longitudinal stringers crossing/welding into 3 hoop ribs;
- 8 service conduits crossing rib planes;
- 16 front and 16 rear flange bolts seated into pressure frames;
- practical-light lenses seated inside hollow housings;
- external panel seams, cable runs, docking clamps and service hardware mounted into the shell/frame;
- grab rails and the guide track intentionally intersecting their support ribs.

These relationships are appropriate for a real-time modular assembly, not for a single boolean-welded printable solid. They still require close-up Unity import review for unintended visible intersections or z-fighting.

## `docking_tunnel_ring`

Included:

- 24-sided faceted pressure shell and separate inner liner.
- Front/rear pressure frames and ochre GF-731 identification collars.
- 0.98 m parameterized structural tiling pitch; front clamp hardware protrudes beyond the interface because this is the docking-mouth module.
- Three instanced internal hoop ribs.
- 12 instanced longitudinal structural stringers.
- 8 instanced internal service conduits.
- Open geometric cargo/crew guide-track grating with raised yellow guide rails.
- Two segmented zero-G crew grab rails.
- 16 segmented practical-light housings and emissive lenses arranged between hoop ribs.
- Cold inspection strips beside the cargo track.
- Exterior service hatch with separate frame, panel pivot and handle pivot.
- Four instanced cardinal docking-clamp clevises with separate shear/hinge pins.
- 12 rotated exterior panel-break strip instances.
- 6 external cable-run instances.
- 16 front and 16 rear instanced flange bolts.
- Amber docking status lenses and a blank replaceable module data plate for later Unity decals.

Visual inspection notes:

- The first preview read as too smooth externally, so raised axial panel-break strips and thicker cable runs were added.
- Practical lights were initially continuous cylinders crossing structural ribs; they are now short segments fitted between hoop ribs, which better matches the reference's broken tunnel lighting.
- The module data plate was moved twice: first out of the cardinal clamp volume, then angularly away from the 45-degree flange bolt.
- Repeated components were converted from boolean-unioned disconnected shells into shared instances. This preserves a cleaner hierarchy/mesh reuse path in the GLB at the cost of more granular pairwise contact warnings.
- The quad preview reads correctly as a large ring, but the small 512 px output necessarily compresses the interior detail; the full-size iso inspection shows the guide track, lamps, stringers, hatch and clamp construction clearly.

Current simplifications:

- No torn fabric/foil insulation yet; that is organic/damage detail better handled as Unity cloth/decal/detail geometry.
- No `GF-731` geometry or final stencil text on the blank data plate.
- Clamp jaws are static clevis blocks; no moving jaw leaf or hydraulic actuator yet.
- Shell wear, chipped paint, oxidation streaks and panel decals remain Unity material work.
- The module is a docking-mouth/connector hero piece. A cheaper repeated mid-tunnel variant should omit or simplify the front clamps.

Next quality pass:

1. Add a plain mid-tunnel variant without clamps, using the same shell/liner/hoop parameters.
2. Add clamp jaw leaves, hydraulic actuator cylinders and hinge lugs while preserving separate pivots.
3. Add torn-insulation attachment clips and hard anchor points around the mouth.
4. Add interior access panels, cable clamps and more varied practical-light states.
5. Test two or three tiled modules in Unity to confirm pitch, axis conversion, lighting readability and repeated-detail variety.

## Generated artifacts

Generated previews and GLB/log output are in ignored `build/sculta/`:

- `build/sculta/docking_tunnel_ring.glb`
- `build/sculta/docking_tunnel_ring.png`
- `build/sculta/docking_tunnel_ring.log`

## Current asset inventory after this batch

- `airlock_pressure_door`
- `cryo_pod`
- `data_core_rack`
- `docking_tunnel_ring`
- `eva_service_platform`
- `recovery_drone`
- `unity_calibration_assembly`

Next highest-value independent asset: hull-breach structural fragment kit or a plain mid-tunnel variant.
