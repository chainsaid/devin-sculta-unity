# Unity validation 003 — production interface and articulation closure pass

- Date: 2026-12-23
- Validation command: `tools/unity-validation/run_validation.sh`
- Final machine-report timestamp: `2026-12-22T21:20:32Z`
- Machine report: `build/unity-validation/reports/validation-report.json`
- Screenshot directory: `build/unity-validation/screenshots/`

## Scope and current result

This third rendered Unity validation pass extends the reusable `tools/unity-validation/` scaffold in three production directions:

1. closes the measured pressure-door/corridor interface with `airlock_door_corridor_adapter`;
2. adds the new production `tunnel_corridor_transition_adapter` and numerically closes the circular-tunnel/rectangular-corridor interface;
3. re-tests the refined drone claw-chain and docking-clamp shear-pin pivot hierarchies.

The final run imported **18 GLBs**, built **26 validation scenes**, rendered **95 PNG screenshots**, wrote **50 numerical interface measurements** and recorded **15 articulation/pivot results**. All scenes completed with status `ok` and Unity exited with status `0`.

Validated asset set:

- `unity_calibration_assembly`
- `tiling_validation_assembly`
- `airlock_corridor_module`
- `airlock_corridor_connection_trim`
- `airlock_door_corridor_adapter`
- `tunnel_corridor_transition_adapter`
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

All 18 assets report successful copy, SHA-256 match and editor import. There are zero missing material slots, zero missing/error shaders, zero missing scripts and zero material-slot-count mismatches. No axis-size failure is reported.

## Pressure-door/corridor adapter closure

The production door adapter remains installed with its source interface plane at the corridor positive end plane (`Unity z=1.80 m`) and rotated `180°` about Unity Y. It is not translated sideways or used as a hidden structural spacer.

Relevant final screenshots:

- `build/unity-validation/screenshots/door_corridor_context_iso.png`
- `build/unity-validation/screenshots/door_corridor_interior_approach.png`
- `build/unity-validation/screenshots/door_corridor_threshold_macro.png`
- `build/unity-validation/screenshots/door_corridor_frame_joint_macro.png`
- `build/unity-validation/screenshots/door_corridor_adapter_face_macro.png`
- `build/unity-validation/screenshots/door_corridor_adapter_reducer_detail.png`
- `build/unity-validation/screenshots/door_corridor_ceiling_axis.png`
- `build/unity-validation/screenshots/door_corridor_hardware_context.png`

Final closure values:

| Measurement | Final value | Interpretation |
|---|---:|---|
| Door frame to corridor end-frame axial gap | `0 m` | host structural frames remain exactly flush |
| Corridor end threshold into door threshold axial overlap | `0.0175 m` | validation still exposes the real underlying host overlap |
| Threshold volumetric intersection | `confirmed` | production adapter is required; simple flush placement is insufficient |
| Corridor floor grate top minus door threshold top | `0.006 m` | target walking-surface datum difference |
| Adapter axial span relative to flush interface | `-0.2077 .. +0.201 m` | adapter crosses both sides of the zero-thickness interface |
| Adapter straddles zero-thickness structural interface | `yes` | clamping shell, not axial spacer |
| Adapter backing-ring axial spans | corridor `z=1.671..1.705 m`; door `z=1.896..1.928 m` | rings clamp through reducer-shell depth as designed |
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

Closure conclusion: **the pressure-door/corridor interface remains closed**. The adapter does not hide the measurement by moving either host asset; it bridges the overlap zone, lands within approximately `2 mm` of both walking-surface datums and preserves the `1.08 m` pressure-door bottleneck.

## Tunnel/corridor production transition assembly

`TunnelToCorridorTransition` now builds two stations:

- left/production station at `x=-3.30 m`: two corridor modules, the production `tunnel_corridor_transition_adapter`, and three floor-aligned docking-tunnel midsections;
- right/reference station at `x=+3.30 m`: direct centerline-aligned tunnel/corridor abutment without the adapter, retaining cyan scale witnesses and the red floor-step witness.

The production adapter center is placed at `Unity z=2.52 m` so its rectangular interface plane lands at `z=1.80 m`; it is rotated `180°` about Unity Y under the same documented installation convention as the door adapter. Tunnel midsections are then tiled from the adapter circular interface at `z=3.24 m`. Tunnel elevation is solved from measured corridor/tunnel walkway renderer bounds rather than guessed.

Relevant final screenshots:

- `build/unity-validation/screenshots/transition_mockup_overview.png`
- `build/unity-validation/screenshots/transition_production_adapter_context.png`
- `build/unity-validation/screenshots/transition_production_adapter_interior.png`
- `build/unity-validation/screenshots/transition_adapter_walkway_macro.png`
- `build/unity-validation/screenshots/transition_adapter_rectangular_collar_macro.png`
- `build/unity-validation/screenshots/transition_adapter_circular_flange_macro.png`
- `build/unity-validation/screenshots/transition_rectangular_opening_macro.png`
- `build/unity-validation/screenshots/transition_centerline_floor_step.png`

Final measured closure values:

| Measurement | Final value | Interpretation |
|---|---:|---|
| Floor-aligned walkway vertical mismatch | `0 m` | host walking datums align exactly in the production station |
| Floor-aligned tunnel center offset above corridor center | `1.134 m` | measured required offset reproduced |
| Centerline-aligned floor step | `1.134 m` | negative reference remains measurable |
| Tunnel circular inner diameter minus corridor clear width | `3.36 m` | large section mismatch being absorbed by the adapter |
| Tunnel circular inner diameter minus corridor clear height | `2.50 m` | large section mismatch being absorbed by the adapter |
| Circular tunnel area / corridor opening area | `6.3821` | host mismatch reproduced |
| Transition adapter overall Unity bounds | `(5.86, 5.86, 1.5485) m` | expected large circular flange/hardware envelope |
| Adapter axial span relative to corridor interface | `-0.065 .. +1.4835 m` | backing/fastener hardware straddles the rectangular joint while the shell extends to the tunnel joint |
| Adapter rectangular backing frame to corridor end-frame axial gap | `0 m` | rectangular structural interface flush |
| Adapter rectangular fishplates straddle corridor interface | `yes` | rectangular bolted clamp logic crosses the joint |
| Adapter rectangular compression gasket axial span | `1.788..1.814 m` | gasket sits at the joint plane |
| Adapter rectangular collar measured clear opening | `1.24 × 2.10 m` | corridor aperture preserved exactly |
| Adapter rectangular collar matches corridor aperture | `yes` | no unintended rectangular narrowing |
| Adapter circular flange measured clear diameter | `4.60 × 4.60 m` | tunnel bore preserved |
| Adapter circular aperture matches tunnel bore | `yes` | no circular bottleneck introduced |
| Adapter measured circular/rectangular clear-area ratio | `6.3821` | production adapter preserves the measured host ratio |
| Adapter circular center offset above corridor center | `1.134 m` | correct floor-aligned asymmetry |
| Adapter circular flange to tunnel splice axial gap | `0 m` | circular structural interface flush |
| Adapter circular flange bolts straddle tunnel interface | `yes` | circular bolted clamp logic crosses the joint |
| Adapter walkway top minus corridor grate top | `+0.002 m` | approximately flush at corridor end |
| Adapter walkway top minus tunnel grate top | `+0.002 m` | approximately flush at tunnel end |

Closure conclusion: **the circular-tunnel/rectangular-corridor interface is now closed at the visual/interface-validation level**. The production adapter preserves both clear apertures, lands flush at both structural joints, straddles both joints with bolted hardware and closes the walking surface within approximately `2 mm` at both ends.

## Tunnel/corridor visual inspection iteration

The first integrated transition renders established correct scale and orientation but were not yet sufficient evidence composition. Multiple scaffold revisions adjusted the camera targets and added close warm/cold fill lighting at the corridor interior, rectangular collar, adapter roof/walkway and deep tunnel bore. The production tunnel run was extended to three midsections so the circular end reads as a continuing tunnel rather than a shallow cap. Overview, exterior context, interior, low walkway, rectangular collar, circular flange, reverse opening and centerline-step shots were then recomposed.

The final stills were personally inspected. They show:

- correct scale contrast between the small corridor and large raised circular tunnel;
- the production adapter as a layered pressure transition rather than a black hole;
- open floor-aligned grate/threshold continuity with guide rails, toe boards and handrails;
- rectangular backing frame/gasket/fishplate layering;
- circular flange/identity-collar/hoop/stringer construction;
- the centerline-aligned reference's `1.134 m` floor-step failure mode;
- no missing material, axis inversion, broad inverted-normal lighting symptom or confirmed z-fighting.

The straight interior view naturally contains a dark distant circular field because the bore is open and the tunnel continues away from camera. It is not a closed shell or failed boolean: reverse-opening evidence, bore lights and numerical aperture scans demonstrate the through path.

## Articulation hierarchy validation

The drone and docking-ring GLBs used in this pass are the refined pivot-hierarchy versions documented in `production/asset-review-022.md`. The validation scaffold now rotates the exported chain parents directly instead of repeating the old validation-002 sibling/compensated-pose test.

Final drone results:

| Mechanism | Result | Key evidence |
|---|---|---|
| left lower pincer chain | `pivot chain linked` | shell/tip parent `lower_chain`; tip travel `0.0261 m` |
| left upper pincer chain | `pivot chain linked` | shell/tip parent `upper_chain`; tip travel `0.027 m` |
| right lower pincer chain | `pivot chain linked` | shell/tip parent `lower_chain`; tip travel `0.0261 m` |
| right upper pincer chain | `pivot chain linked` | shell/tip parent `upper_chain`; tip travel `0.027 m` |
| fixed/moving bearing split | `moving bearing follows chain; wrist/base bearing remains fixed clevis hardware` | moving knuckle under `upper_chain`; base knuckle under `bearings` |
| leg hydraulic actuator | `separate rigid nodes; no validated kinematic constraint` | remaining limitation |

Final docking results:

| Mechanism | Result | Key evidence |
|---|---|---|
| clamp jaw 0 | `pivot-ready` | mesh-local origin outside bounds by `0 m` |
| hydraulic barrel 0 | `pivot-ready` | mesh-local origin outside bounds by `0 m` |
| hydraulic rod 0 | `pivot-ready` | mesh-local origin outside bounds by `0 m` |
| jaw 0 shear-pin chain | `jaw and drive pin linked under shear-pin pivot group` | jaw travel `0.0284 m`; drive-pin travel `0.0338 m` |
| hydraulic chain | `barrel/rod pivot-ready; telescoping linkage constraint still not encoded` | correct remaining limitation |

Relevant final screenshots:

- `build/unity-validation/screenshots/articulation_drone_context.png`
- `build/unity-validation/screenshots/articulation_drone_pincer_macro.png`
- `build/unity-validation/screenshots/articulation_docking_context.png`
- `build/unity-validation/screenshots/articulation_docking_clamp_macro.png`

The articulation stills are diagnostic rather than hero lighting, but they show the posed mechanisms at correct scale with no missing material, axis inversion or visible hierarchy detachment. Numerical chain-parent motion is the primary closure evidence.

## Import/render health for new or refined assets

`tunnel_corridor_transition_adapter` imports at Unity/glTF-axis size `5.860 × 5.860 × 1.548 m` with `154/154` Unity transforms versus glTF nodes, `125` mesh renderers, `61` unique mesh definitions, `32` unique materials, zero missing material slots/shaders/scripts and winding diagnostic `61 consistent / 0 mixed / 0 inverted` unique meshes.

`recovery_drone` imports with `163/163` transforms, `138` mesh renderers, `71` unique mesh definitions, `35` materials and winding diagnostic `71/0/0`. `docking_tunnel_ring` imports with `202/202` transforms, `185` mesh renderers, `50` unique mesh definitions, `30` materials and winding diagnostic `50/0/0`.

The increased node/mesh-definition counts in drone/docking are intentional: selected moving parts are now unique pivot-bearing nodes instead of visually identical deduplicated rotational instances.

## Remaining validation gaps

- Drone leg hydraulic rods/hoses remain separate rigid nodes without a validated telescoping constraint.
- Docking hydraulic barrel/rod pivot origins are now correct, but a production rig still needs a two-point telescoping linkage and hose slack/attachment behavior.
- Cryo canopy sheets/frames still require synchronized lift-strut constraints.
- Data-core cartridge/spring/connector motion remains only partially plausible and needs a production rig.
- This pass is editor-rendered visual/import/interface/pivot validation, not gameplay collision, traversability, load-bearing or physics validation.
- Interactive/video grazing-angle behavior is not proven by still frames.
