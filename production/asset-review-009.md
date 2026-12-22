# Asset review 009 — recovery-drone limb and manipulator refinement

Date: 2026-12-22
Validation command: `tools/validate_sculta_assets.sh`
GLB inspection command: `python3 tools/inspect_sculta_glb.py build/sculta/recovery_drone.glb`

## Validation result

The refined `recovery_drone` passes strict Sculta evaluation with `WT=ok` and `NM=0` for every exported part. The GLB was parsed as a glTF binary file to confirm hierarchy, mesh reuse, material slots and unique material names.

| Asset | Parts | Instances | GLB nodes | Mesh nodes | Mesh definitions | GLB primitives | Materials | Source-space overall size (m) | Lint warnings |
|---|---:|---:|---:|---:|---:|---:|---:|---|---:|
| `recovery_drone` | 34 | 52 | 100 | 86 | 46 | 86 | 29 | 0.84 × 0.50 × 0.45 (X width × Y depth × Z height) | 142 |

No duplicate glTF material names are present. The inspector reports glTF-axis size as `0.840 × 0.454 × 0.503 m`; the middle axis is source-space height after the normal Z-up/glTF conversion. The small envelope increase comes from the rear foot pads, extended claw tips and raised hydraulic hardware.

## Interpreting the lint warnings

All 142 lint items are `PART_INTERSECTION`. There are no watertightness failures, non-manifold edges, floating-shell warnings, thin-wall warnings, extreme-aspect warnings, grazing micro-gap warnings or compiler clamp warnings in the final log.

The increase over the original 44-warning review is expected because the limbs are now layered mechanical assemblies:

- ivory armor sleeves overlap the dark structural limb tubes as clamped housings;
- pivot caps penetrate hip/knee/ankle joint spheres as bolted bearing covers;
- hydraulic barrels and rods overlap each other and the upper-arm sleeves as mounted actuator hardware;
- rear foot pads and hinge pins overlap ankle structure as functional joints;
- claw knuckles and tip blocks overlap the two-pincer tube assemblies;
- pre-existing limb tubes, joint spheres, lamp lenses, hatch liner, connector teeth, service wires and shell fasteners retain their deliberate mounted intersections.

These intersections are appropriate for a compact real-time hero drone. They still require close-up Unity review for unintended z-fighting. Fixed brackets may be boolean-unioned later, but limbs, sleeves, actuator rods, foot pads, claws, hatch and upgrade module should remain separate pivot/material nodes.

## Refinement additions

The recovery drone now includes:

- Layered ivory upper-arm and lower-arm sleeves on all four limbs, turning the original wire-like tubes into visibly segmented mechanical legs.
- Twelve instanced bright pivot-bearing caps at hips, knees and ankles.
- Four independent upper-limb hydraulic barrels and four separate bright piston rods, staged partially extended and pivot-ready.
- Two rubber rear foot pads with separate steel hinge pins.
- Six spherical claw knuckle bearings across the two front manipulators.
- Four small hardened claw-tip blocks at the pincer ends.
- Preservation of the original whole-leg pivots, plus more useful pivots on sleeve and hydraulic nodes for downstream posing.

GLB node inspection confirms 4 upper sleeves, 4 lower sleeves, 4 hydraulic barrels, 4 hydraulic rods, 12 limb pivot caps, 2 rear foot pads, 6 claw knuckles and 4 claw tips.

## Dimensions and mechanical layout

- Drone envelope remains approximately `0.84 m` wide including outstretched limbs, `0.50 m` deep including claws/foot pads, and `0.45 m` high including the open hatch.
- Original leg joint chain remains the mechanical basis: hip `(±0.185, ±0.080, 0.205)`, knee `(±0.275, ±0.135, 0.130)`, ankle `(±0.335, ±0.185, 0.045)`.
- Upper armor sleeves: `56 mm` diameter tubular housings over the central upper-arm span.
- Lower armor sleeves: `48 mm` diameter tubular housings over the central lower-arm span.
- Pivot caps: `48 mm` diameter × `20 mm` wide bearing covers.
- Hydraulic barrels: `24 mm` diameter; piston rods: `13 mm` diameter. Centerlines are raised `26 mm` from the first hidden version so they ride visibly on top of the ivory sleeves while still overlapping enough to read as mounted hardware.
- Rear foot pads: `90 mm × 78 mm × 26 mm`, with `28 mm` diameter × `70 mm` hinge pins.
- Claw knuckles: `28 mm` diameter spheres; claw tips: approximately `20 mm × 26 mm × 12 mm`.

## Visual inspection and correction pass

The pre-refinement preview was inspected against `references/08-Drone-Upgrade.png`. The original drone read as a serviceable body on thin black wire legs, while the reference calls for compact armored mechanical limbs, visible bearings and small actuators. The first correction pass added ivory limb sleeves, bearing caps, hydraulic barrel/rod pairs, rear foot pads, claw knuckles and claw tips.

The first refined 900 px iso render was then inspected. Segmentation and rear foot pads were immediately readable, but the hydraulic hardware was almost completely swallowed inside the thicker ivory sleeves. A targeted correction pass raised the barrel/rod centerlines by `26 mm`, leaving enough overlap for mounting while exposing the dark barrel and bright rod silhouettes. The final iso render was inspected again: upper/lower limb segmentation, bright pivot caps, visible actuator rods, rear foot pads/hinges and front claw knuckles are now readable at hero scale.

## Current simplifications

- Armor sleeves are smooth cylindrical tubes rather than faceted multi-panel shells; Unity bevel/normal/material wear will need to supply the final chipped-armor complexity.
- Only upper-limb hydraulic actuators are present; lower-leg secondary dampers, hoses, end fittings and flow valves are not modeled yet.
- Hydraulic tubes are rigid curved/straight Sculta sweeps without flexible slack.
- Rear foot pads are simple flat rubber blocks; no tread pattern, toe articulation or spring suspension yet.
- Front manipulators remain two-pincer assemblies; knuckles/tips improve readability but there are no independent finger links or gear sectors yet.
- No blue joint accent blocks, stenciled leg markings or heavy paint chipping yet.
- The workbench contact scene (tools, cutting mat, mug, multimeter, parts tray, glove/module pose) remains a separate composition asset/task.

## Next quality pass

1. Replace or augment cylindrical sleeves with faceted armor-panel shells and blue joint accent blocks inspired by the reference.
2. Add hydraulic end fittings, short hose loops and lower-leg secondary dampers.
3. Add tread grooves or inset rubber pads to the rear feet and articulated toe pads if needed.
4. Refine manipulators into two- or three-link fingers while preserving separate pivots.
5. Validate limb, sleeve, rod, hatch, claw and upgrade-module pivots in Unity; then build the workbench contact composition as a separate scene asset.

## Generated artifacts

Generated previews and GLB/log output are in ignored `build/sculta/`:

- `build/sculta/recovery_drone.glb`
- `build/sculta/recovery_drone.png`
- `build/sculta/recovery_drone.log`
- `build/sculta/recovery_drone_iso.png` (additional inspection render, disposable)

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

Next highest-value independent asset: cryo closed/partial-open variants, canopy seals/connectors/valves, or GF-731 wayfinding hard-surface masters.
