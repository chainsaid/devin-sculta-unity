# Asset review 007 — docking tunnel ring clamp refinement

Date: 2026-12-22
Validation command: `tools/validate_sculta_assets.sh`
GLB inspection command: `python3 tools/inspect_sculta_glb.py build/sculta/docking_tunnel_ring.glb`

## Validation result

The refined `docking_tunnel_ring` passes strict Sculta evaluation with `WT=ok` and `NM=0` for every exported part. The GLB was parsed as a glTF binary file to confirm hierarchy, mesh reuse, material slots and unique material names.

| Asset | Parts | Instances | GLB nodes | Mesh nodes | Mesh definitions | GLB primitives | Materials | Source-space overall size (m) | Lint warnings |
|---|---:|---:|---:|---:|---:|---:|---:|---|---:|
| `docking_tunnel_ring` | 16 | 169 | 198 | 185 | 38 | 185 | 30 | 5.79 diameter cross-section × 1.19 clamp-depth along Y | 289 |

No duplicate glTF material names are present. The inspector reports glTF-axis size as `5.792 × 5.792 × 1.194 m`; as before, the final glTF axis is source-space tunnel-axis Y. The structural shell still tiles at the original `0.98 m` pitch, but the docking-mouth clamp jaws and actuator hardware protrude forward to a total source-space depth of approximately `1.19 m`.

## Interpreting the lint warnings

All 289 remaining lint items are `PART_INTERSECTION`. There are no watertightness failures, non-manifold edges, floating-shell warnings, thin-wall warnings, extreme-aspect warnings, grazing micro-gap warnings or compiler clamp warnings in the final log.

The increase over the original docking-ring review is expected because the clamp assemblies are now made from overlapping manufactured parts rather than static blocks:

- clamp jaw plates rotate around embedded shear pins and include overlapping nose pads/crank bosses;
- pin caps penetrate the hinge pins and clevis ears;
- hydraulic rods telescope into barrel cylinders;
- hydraulic base/drive pins pass through cylinder eyes, clevis ears and jaw crank bosses;
- rigid hydraulic hose tubes touch actuator/end connection volumes;
- insulation clips are surface-mounted into the inner liner;
- the pre-existing shell, liner, frames, lights, conduits, hatch, cable runs, panel seams and flange bolts retain their deliberate mounted/welded intersections.

The first refinement pass produced two `FLOATING_SHELL` warnings because positive/negative pin caps and base/drive hydraulic pins were unioned as disconnected pairs inside single prototypes. Those were split into separate instance families (`docking_clamp_pin_cap_pos/neg` and `docking_hydraulic_base/drive_pin`), eliminating the warnings while preserving efficient mesh reuse.

These intersections are appropriate for a real-time mechanical assembly but still need close-up Unity review. Fixed structural weldments can be boolean-unioned later if a simplified export is needed; jaws, rods, barrels, pins, caps, hatch pieces and service hardware should remain separate pivot/material nodes.

## Refinement additions

The docking-mouth module now includes:

- Four independent pivot-ready clamp jaw leaves, instanced at cardinal positions around the front pressure frame.
- Each jaw is a true extruded hooked X/Y profile rather than a primitive block, with:
  - a 11 mm radial clearance hole around the shear-pin bore;
  - a thickened inner contact nose pad;
  - a protruding side crank boss for the hydraulic drive pin;
  - a pivot stored at the clevis hinge center for downstream animation.
- Separate positive/negative hinge-pin cap instances, avoiding disconnected-shell lint while retaining visible retention hardware.
- Four hydraulic actuator assemblies, each split into independent barrel and bright piston-rod nodes so extension/retraction can be animated separately.
- Separate hydraulic base pins and jaw-drive pins, plus short rigid black hose tails offset tangentially from each actuator.
- Twenty hard insulation attachment clips around the inner liner at two axial stations, matching the midsection's empty-anchor approach while leaving torn foil/cloth to Unity.
- Seven new clamp/insulation material slots: jaw steel, pin-cap steel, hydraulic barrel, hydraulic rod, hydraulic pin, hose rubber and insulation-clip steel.

GLB node inspection confirms four copies each of `docking_clamp_jaw`, `docking_hydraulic_barrel`, `docking_hydraulic_rod` and `docking_hydraulic_hose`, plus twenty `insulation_clip` nodes.

## Dimensions and mechanical layout

- Structural tiling pitch remains exactly `0.98 m` along Y; front clamp hardware is intentionally outside the plain-module tiling envelope because this is the docking mouth.
- Forward clamp/jaw envelope reaches approximately `Y=-0.70 m`; rear structural interface remains near `Y=+0.49 m`.
- Clamp jaw prototype footprint: approximately `0.40 m` radially × `0.35 m` axially in the X/Y motion plane, with `0.11 m` base tangential thickness and a thicker `0.13 m` contact nose.
- Hinge/shear pin: `68 mm` diameter, `0.56 m` long; pin caps are `94 mm` diameter × `22 mm` thick.
- Jaw pivot bore: `90 mm` diameter around the `68 mm` pin, giving `11 mm` radial clearance for a readable mechanical fit.
- Jaw crank boss: `96 mm` diameter, `0.29 m` tangential length, offset to the actuator side.
- Hydraulic barrel: `110 mm` diameter, `0.24 m` long; piston rod: `60 mm` diameter, `0.20 m` long, staged partially extended.
- Hydraulic hose tails: `24 mm` diameter rigid polylines.
- Insulation clips: `34 mm × 45 mm × 92 mm`, mounted at radius `2.315 m` in ten angular positions at two axial stations.

## Visual inspection and correction pass

The first refined preview was inspected before acceptance. The new hooked jaws were visible, but the hydraulic actuator bodies were too dark and mostly hidden behind the clamp blocks; the first crank-boss revision also read as an oversized plain cylinder at some cardinal positions. A targeted correction pass then:

1. moved the actuator plane tangentially outward so barrel/rod silhouettes sit beside the clevis instead of being swallowed by it;
2. added the jaw crank boss as a mechanical reason for that offset actuator plane;
3. shortened the boss, thickened the bright piston rod and lightened the barrel steel;
4. split disconnected pin cap/pin unions into separate instance families to remove floating-shell warnings.

The final 4-view preview, a 900 px iso render and enlarged clamp crops were inspected. The ring still reads correctly at full scale, while cardinal clamps now show separate hooked jaw leaves, pin/cap hardware, crank bosses, compact actuator cylinders/rods and hose tails. The actuator detail is necessarily small at whole-ring scale but is present as separate close-up geometry rather than texture-level indication.

## Current simplifications

- Clamp jaws and hydraulics are static geometry in one partially closed docking pose; no animation rig, angle limits or open/closed variant poses are exported yet.
- There is no incoming vessel/mating flange target, so clamp contact clearance cannot be physically validated yet.
- Hydraulic hoses are short rigid tails without fittings, manifolds, flexible slack or branching lines.
- The actuator linkage is simplified: barrel/rod/pins/crank boss communicate the mechanism, but no detailed clevis fork geometry or seal glands yet.
- Insulation clips remain empty hard anchors; torn foil/cloth strips and their cloth/foil noise remain Unity-side work.
- Materials are still identification/preview materials only; chipped paint, grease, oxidation and worn pin edges belong in Unity.

## Next quality pass

1. Export or assemble an open/closed pose test in Unity using the stored jaw and hydraulic rod pivots.
2. Add a simple mating-flange target or docking test article to check jaw contact and axial/radial clearance.
3. Add actuator clevis forks, seal glands, hose fittings and a small hydraulic manifold block.
4. If close-up readability demands it, add alternating clamp paint/wear material slots without changing the mechanical dimensions.
5. Review all deliberate clamp intersections in Unity close-up before deciding which fixed bracket weldments should be boolean-unioned.

## Generated artifacts

Generated previews and GLB/log output are in ignored `build/sculta/`:

- `build/sculta/docking_tunnel_ring.glb`
- `build/sculta/docking_tunnel_ring.png`
- `build/sculta/docking_tunnel_ring.log`
- `build/sculta/docking_tunnel_ring_iso.png` (additional inspection render, disposable)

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

Next highest-value independent asset: data-core rear connector, locking solenoid and richer circuit layering.
