# Unity validation 003 — production door/corridor adapter closure pass

- Date: 2026-12-23
- Validation command: `tools/unity-validation/run_validation.sh`
- Final machine-report timestamp: `2026-12-22T20:45:47Z`
- Machine report: `build/unity-validation/reports/validation-report.json`
- Screenshot directory: `build/unity-validation/screenshots/`

## Scope and current result

This third rendered Unity validation pass extends the existing `tools/unity-validation/` scaffold with the new production `airlock_door_corridor_adapter` inside the measured structural-flush pressure-door/corridor assembly. The final run imported **17 GLBs**, built **26 validation scenes**, rendered **92 PNG screenshots**, wrote **36 numerical interface measurements** and recorded **15 temporary articulation/pivot results**. All scenes completed with status `ok` and Unity exited with status `0`.

The new asset is the only added GLB since validation 002. The validated set is otherwise unchanged:

- `unity_calibration_assembly`
- `tiling_validation_assembly`
- `airlock_corridor_module`
- `airlock_corridor_connection_trim`
- `airlock_door_corridor_adapter`
- `airlock_pressure_door`
- `eva_service_platform`
- `docking_tunnel_midsection`
- `docking_tunnel_ring`
- `hull_breach_fragment_kit`
- `hull_breach_noncircular_variant`
- `gf731_wayfinding_kit`
- `gf731_curved_wayfinding_variant`
- `cryo_pod`
- `data_core_rack`
- `data_core_lock_variants`
- `recovery_drone`

Environment reported by the final run:

| Item | Value |
|---|---|
| Unity editor | `6000.6.0f1` |
| glTFast | `6.22.0` |
| Universal Render Pipeline | `17.6.0` |
| Render pipeline asset | `PC_RPAsset` |
| Color space | Linear |
| Quality level | `PC` |
| Unity project | `build/unity-validation/DeepOrbitValidation` |

All 17 assets report successful copy, SHA-256 match and editor import. There are zero missing material slots, zero missing/error shaders, zero missing scripts and zero material-slot-count mismatches. The adapter's Unity bounds match its parsed glTF bounds within tolerance. Its winding diagnostic is `41 consistent / 0 mixed / 0 inverted` unique mesh definitions.

## Adapter assembly setup

The adapter is placed with its source interface plane at the corridor positive end plane (`Unity z=1.80 m`) and rotated `180°` about Unity Y, the same installation convention as the pressure door. This maps the Sculta corridor-negative-Y side toward the corridor and the door-positive-Y side toward the pressure door while accounting for glTFast X-handedness conversion. It is not translated sideways or used as a hidden structural spacer.

Relevant final screenshots:

- `build/unity-validation/screenshots/door_corridor_context_iso.png`
- `build/unity-validation/screenshots/door_corridor_interior_approach.png`
- `build/unity-validation/screenshots/door_corridor_threshold_macro.png`
- `build/unity-validation/screenshots/door_corridor_frame_joint_macro.png`
- `build/unity-validation/screenshots/door_corridor_adapter_face_macro.png`
- `build/unity-validation/screenshots/door_corridor_adapter_reducer_detail.png`
- `build/unity-validation/screenshots/door_corridor_ceiling_axis.png`
- `build/unity-validation/screenshots/door_corridor_hardware_context.png`

## Numerical closure of the pressure-door/corridor interface

| Measurement | Final value | Interpretation |
|---|---:|---|
| Door frame to corridor end-frame axial gap | `0 m` | host structural frames remain exactly flush |
| Corridor end threshold into door threshold axial overlap | `0.0175 m` | validation still exposes the real underlying host overlap |
| Threshold volumetric intersection | `confirmed` | bounds proxy confirms why a production adapter is needed |
| Corridor floor grate top minus door threshold top | `0.006 m` | target walking-surface datum difference |
| Adapter axial span relative to flush interface | `-0.2077 .. +0.201 m` | adapter crosses both sides of the zero-thickness interface |
| Adapter straddles zero-thickness structural interface | `yes` | clamping shell, not axial spacer |
| Adapter backing-ring axial spans | corridor `z=1.671..1.705 m`; door `z=1.896..1.928 m` | rings are separated from the interface by reducer-shell depth as designed |
| Adapter bridge/corridor-threshold axial coverage | `0.035 m` | positive lap onto corridor threshold |
| Adapter bridge/door-threshold axial coverage | `0.225 m` | positive lap onto pressure-door threshold |
| Adapter threshold bridge covers host overlap zone | `yes` | covers the measured 17.5 mm axial overlap zone with margin |
| Adapter corridor-end bridge top minus corridor grate top | `+0.0019 m` | near-flush high end |
| Adapter door-end bridge top minus door threshold top | `+0.0021 m` | near-flush low end |
| Adapter threshold bridge corridor-to-door drop | `0.0058 m` | matches the measured 6 mm walking-surface drop |
| Adapter continuous jamb-seal clear width | `1.086 m` | compressible seals remain outside the 1.08 m hard bottleneck |
| Adapter hard reducer door-end clear width | `1.0885 m` | final corrected hard-sheet width |
| Adapter preserves pressure-door bottleneck | `yes` | no unintended narrowing of the pressure-door aperture |
| Corridor measured clear opening | `1.240 × 2.100 m` | unchanged host measurement |
| Door measured clear opening | `1.080 × 2.050 m` | unchanged host measurement |
| Corridor opening minus door opening | `0.160 × 0.050 m` | reducer/header logic still required and visible |

Closure conclusion: **the pressure-door/corridor interface is closed at the visual/interface-validation level**. The adapter does not hide the measurement by moving either host asset. It bridges the overlap zone, lands within approximately `2 mm` of both walking-surface datums, preserves the `1.08 m` pressure-door bottleneck and leaves the structural frame gap at zero.

## Visual inspection and correction iteration

The first rendered adapter macros were personally inspected. They proved correct scale/placement but were not good evidence composition: the adapter-face camera looked too directly through the preserved opening and mostly framed the pressure-door wheel/window, while the reducer macro collapsed into dark vertical layers. The threshold was also underlit in the first still.

A purposeful scaffold correction pass reframed both adapter macros toward the jamb/backing-ring stack and added a close warm inspection fill at the threshold. The final stills were inspected again. They show:

- correct adapter scale relative to the corridor and pressure door;
- the layered backing-ring/jamb stack at the interface;
- threshold bridge/cleat hardware physically covering the host overlap region;
- the smaller pressure-door bottleneck remaining readable from the corridor approach;
- header reducer continuity below the corridor ceiling/grate termination;
- no missing material, broad inverted-normal lighting symptom, axis inversion or confirmed z-fighting.

The reducer is intentionally subtle in the straight interior approach because it is recessed in depth and cannot obstruct the passage. Its inclined sheet and layered edge construction are visible in the oblique/frame-joint evidence. Interactive motion remains a later validation step if this interface becomes a hero path.

## Import/render health for the new adapter

`airlock_door_corridor_adapter` imports at Unity/glTF-axis size `1.690 × 2.460 × 0.409 m`, with:

- `104/104` Unity transforms versus glTF nodes;
- `89` mesh renderers;
- `25` unique materials;
- zero missing material slots/shaders/scripts;
- size check `pass`;
- pivot/hierarchy data preserved for the service panel, junction cover and threshold bridge.

No duplicate material names were found in the independent GLB parse before import.

## Remaining validation gaps

- The tunnel-to-corridor transition adapter has not yet been added; the validation-002 circular/rectangular analysis proxy remains the current evidence for that interface.
- Articulation hierarchy refinement has not yet been performed; validation-002 drone/docking/cryo/data-core limitations remain unchanged.
- This pass is still editor-rendered visual/import/interface validation, not gameplay collision or traversability validation.
- Interactive/video grazing-angle behavior is not proven by still frames.
