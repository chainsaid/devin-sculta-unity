# Asset review 002 — recovery drone and cryo pod

Date: 2026-12-22
Validation command: `tools/validate_sculta_assets.sh`

## Validation result

Both new assets pass strict Sculta evaluation with `WT=ok` and `NM=0` for every exported part. GLBs were parsed to confirm hierarchy, mesh count, material slots and unique material names.

| Asset | Parts | Instances | GLB nodes | Meshes | Materials | Overall size (m) | Lint warnings |
|---|---:|---:|---:|---:|---:|---|---:|
| `recovery_drone` | 18 | 26 | 53 | 25 | 21 | 0.84 × 0.46 × 0.46 | 44 |
| `cryo_pod` | 18 | 12 | 39 | 21 | 16 | 0.87 × 1.93 × 1.86 | 35 |

The warning counts are high because these are assemblies with many separately movable/manufactured parts deliberately seated into one another: lamp lenses in housings, limbs in shell sockets, connector teeth in the PCB, canopy frame against glass, hinge hardware against the canopy/body, pipes into the base, and service wires against the board/module. These are not watertightness failures. They still require close-up Unity import review for unintended visible intersections.

## `recovery_drone`

Included:

- Beveled armored body shell with a real recessed upgrade cavity.
- Separate lower chassis and instanced side armor.
- Open top hatch with dark inner liner and separate hinge rod.
- Circuit substrate, separate blue upgrade module, copper edge-connector teeth and cyan emissive traces.
- Twin headlamp housings/lenses, front grille, amber status lamp and rear vent instances.
- Four independent articulated pipe/frame limbs with separate pivots.
- Two independent front manipulator claws.
- Exposed service wires, blank ID plate and instanced shell screws.

Visual inspection notes:

- The open hatch and visible blue upgrade board read correctly in the preview.
- The front ID plate was moved upward after the first pass because it overlapped the left headlamp.
- Limbs are currently smooth pipe/strut silhouettes. They are watertight and animatable as separate parts, but they need mechanical segmentation, hydraulic cylinders, joint caps and foot pads in the next quality pass.
- Rear feet currently end as simple tube tips; front claws read better than rear support feet.

Next quality pass:

1. Replace simple limb tubes with layered upper/lower armature segments while preserving pivots.
2. Add rear foot pads and front claw hinge knuckles.
3. Add shell panel seams, edge thickness, vent recesses and close-up fasteners.
4. Build the workbench contact scene separately: cutting mat, tools, parts tray, mug, multimeter and viewport bulkhead.

## `cryo_pod`

Included:

- Beveled machinery pedestal, dark plinth and instanced feet.
- Curved hard occupant/pad support shell generated with `sheet`.
- Raised side shell cheeks.
- Curved transparent canopy sheet generated with `sheet`, rotated into an open service pose.
- Connected canopy perimeter frame and center spine.
- Hinge shaft/blocks and paired hydraulic lift struts.
- Side control panel, emissive display, green/amber status lenses.
- End pipe manifold, flexible side pipe runs, blank yellow inventory plate and instanced fasteners.

Visual inspection notes:

- The open canopy reads clearly and the curved transparent sheet is visible rather than a flat cardboard lid.
- The pad support is intentionally hard-surface only. The reference's quilted frozen cushion, cloth-like wrinkles, thick frost and organic canopy ice are Unity material/detail problems, not Sculta geometry at this stage.
- The canopy is a very upright service-open pose; final archive scenes may need both a partially open hero pose and closed pod variants.

Next quality pass:

1. Closed-canopy variant using the same parameterized sheet/frame source.
2. Canopy rubber seal profile and frost-ready edge material slots.
3. Better reclining torso/leg support shapes while staying hard-surface appropriate.
4. Pipe connectors, valve wheels and service access panels.
5. Unity-side quilted cushion, frost mesh/decals, fog/volume lighting and per-pod state variation.

## Current asset inventory after this batch

- `airlock_pressure_door`
- `cryo_pod`
- `data_core_rack`
- `eva_service_platform`
- `recovery_drone`
- `unity_calibration_assembly`

Next highest-value independent asset: docking tunnel ring module or hull-breach structural fragment kit.
