# Asset review 022 — drone claw and docking-clamp articulation hierarchy refinement

Date: 2026-12-23
Validation command: `tools/validate_sculta_assets.sh`
GLB inspection commands: `python3 tools/inspect_sculta_glb.py build/sculta/recovery_drone.glb` and `python3 tools/inspect_sculta_glb.py build/sculta/docking_tunnel_ring.glb`

## Scope and validation result

This pass refines the source hierarchies of two existing assets without changing their visual design:

- `assets/sculta/recovery_drone.sculta`
- `assets/sculta/docking_tunnel_ring.sculta`

Both pass strict Sculta evaluation with `WT=ok` and `NM=0` for every part. The complete asset batch passes `tools/validate_sculta_assets.sh`. Both GLBs parse cleanly, have no duplicate material names and have no mesh nodes missing materials.

| Asset | Parts | Instances | GLB nodes | Mesh nodes | Mesh definitions | Materials | GLB bytes | Final lint classes |
|---|---:|---:|---:|---:|---:|---:|---:|---|---:|
| `recovery_drone` | 56 | 82 | 163 | 138 | 71 | 35 | 310,392 | `260 PART_INTERSECTION` |
| `docking_tunnel_ring` | 32 | 153 | 202 | 185 | 50 | 30 | 255,716 | `289 PART_INTERSECTION` |

The part counts increased because selected moving parts are no longer exported only as deduplicated rotational instances. Their mesh geometry, placement and materials are intentionally unchanged; the production gain is pivot/hierarchy information.

## Problem being solved

Unity validation 002 exposed two articulation gaps:

1. Drone pincer shell nodes had useful pivots, but their knuckles and tips were siblings under `bearings`/`manipulators`. Rotating a pincer shell therefore did not carry the rest of the claw chain.
2. Docking clamp jaws and hydraulic parts were baked into tunnel-absolute shared instances. The validation-time jaw mesh-local origin was outside its geometry by `2.3117 m`, the hydraulic barrel by `2.6348 m`, and the rod by `2.5502 m`; validation could only use world-space `RotateAround` compensation rather than a production pivot hierarchy.

Cryo canopy struts and data-core spring/connector motion remain separate later rig work and were not changed in this pass.

## Drone claw-chain refinement

The drone now separates fixed clevis hardware from moving claw-chain hardware:

- static wrist hubs and base knuckle bearings remain outside the moving chains;
- left/right upper/lower pincer shells keep their existing wrist pivots;
- the moving mid-knuckles and tips are unique named parts rather than anonymous rotational instances;
- each moving mid-knuckle and tip shares the appropriate wrist pivot before grouping;
- four new rigid chain groups parent shell + moving knuckle + tip together:
  - `drone/manipulators/left/upper_chain`
  - `drone/manipulators/left/lower_chain`
  - `drone/manipulators/right/upper_chain`
  - `drone/manipulators/right/lower_chain`

The static wrist/base bearing remains fixed hardware by design. It should not rotate with either upper or lower finger because it represents the shared clevis/knuckle barrel at the wrist.

Final GLB hierarchy evidence:

- each `upper_chain`/`lower_chain` node has translation at the wrist pivot and three children;
- children are the matching pincer shell, moving mid-knuckle and tip;
- moving child mesh nodes share the chain pivot, so rotating the chain parent rotates the whole rigid finger assembly;
- base knuckles remain under `bearings`, and wrist hubs remain under `wrists`.

## Docking clamp shear-pin/hydraulic refinement

The docking ring previously used rotational instances for the moving jaw and hydraulic parts. Those instances looked correct but discarded usable local pivots after export. The source now creates four unique cardinal parts for each moving clamp component while preserving the same visual rotations:

- `docking_clamp_jaw_0..3`
- `docking_hydraulic_barrel_0..3`
- `docking_hydraulic_rod_0..3`
- `docking_hydraulic_drive_pin_0..3`

Source-space cardinal rotation helpers rotate the pivot coordinates consistently with the mesh rotations. The shear-pin pivot for cardinal angle zero is `(2.52,-0.43,0)`; the hydraulic barrel pivot is `(2.825,-0.255,0.28)`; the rod/drive pivot is `(2.529,-0.551,0.28)` before cardinal rotation.

Four new rigid shear-pin groups now exist:

- `tunnel/docking_clamps/jaw_chains/jaw_chain_0..3`

Each group parents the matching clamp jaw and hydraulic drive pin. Rotating a jaw-chain parent therefore carries the jaw leaf and drive pin together around the fixed shear pin. The clevis, shear pin, pin caps and hydraulic base pins remain fixed hardware. The hydraulic barrel and rod remain separate pivot-ready rigid nodes because a real actuator requires a two-point telescoping constraint; they are intentionally not fused into the rigid jaw group.

## Visual preservation

The regenerated standard Sculta previews were personally inspected after the source edits:

- `build/sculta/recovery_drone.png`
- `build/sculta/docking_tunnel_ring.png`

They match the prior visual design: no silhouette, pose, material color, mesh placement or detail loss is visible. This is expected because the edit changes instancing/hierarchy/pivot encoding rather than the modeled shapes.

## Unity articulation validation closure

The Unity validation scaffold was updated so it tests the exported chain parents rather than repeating the old sibling/compensated-pose audit. The final Unity run rotated the production chain nodes directly and measured renderer-bounds movement of the dependent parts.

Final drone results:

| Mechanism | Result | Key evidence |
|---|---|---|
| left lower pincer chain | `pivot chain linked` | shell/tip parent `lower_chain`; tip bounds-center travel `0.0261 m` |
| left upper pincer chain | `pivot chain linked` | shell/tip parent `upper_chain`; tip bounds-center travel `0.027 m` |
| right lower pincer chain | `pivot chain linked` | shell/tip parent `lower_chain`; tip bounds-center travel `0.0261 m` |
| right upper pincer chain | `pivot chain linked` | shell/tip parent `upper_chain`; tip bounds-center travel `0.027 m` |
| fixed/moving bearing split | `moving bearing follows chain; wrist/base bearing remains fixed clevis hardware` | moving knuckle parent `upper_chain`; base knuckle parent `bearings`; wrist hub parent `wrists` |
| leg hydraulic actuator | `separate rigid nodes; no validated kinematic constraint` | unchanged limitation outside this pass |

Final docking results:

| Mechanism | Result | Key evidence |
|---|---|---|
| clamp jaw 0 | `pivot-ready` | parent `jaw_chain_0`; mesh-local origin outside bounds by `0 m` |
| hydraulic barrel 0 | `pivot-ready` | unique pivot-bearing node; mesh-local origin outside bounds by `0 m` |
| hydraulic rod 0 | `pivot-ready` | unique pivot-bearing node; mesh-local origin outside bounds by `0 m` |
| jaw 0 shear-pin chain | `jaw and drive pin linked under shear-pin pivot group` | chain local position `(-2.52,0,0.43)` after Unity/glTFast conversion; jaw travel `0.0284 m`; drive-pin travel `0.0338 m` |
| hydraulic chain | `barrel/rod pivot-ready; telescoping linkage constraint still not encoded` | correct remaining limitation |

The negative X sign in the Unity shear-pin position is the already documented glTFast X-handedness conversion, not a modeling inversion.

Final Unity screenshots personally inspected:

- `build/unity-validation/screenshots/articulation_drone_context.png`
- `build/unity-validation/screenshots/articulation_drone_pincer_macro.png`
- `build/unity-validation/screenshots/articulation_docking_context.png`
- `build/unity-validation/screenshots/articulation_docking_clamp_macro.png`

These are diagnostic close-ups rather than hero lighting. They show the posed chains at correct scale with no missing material, axis inversion or visible hierarchy-related detachment. The numerical articulation report is the primary closure evidence.

## Interpreting lint warnings

The remaining lint classes are unchanged in kind: intentional `PART_INTERSECTION` warnings already documented in earlier asset reviews. They arise from fasteners, hinges, hydraulic fittings, armor seats, clamp clevises, pins and other manufactured overlaps. This pass did not add a new warning class or introduce watertight/non-manifold failures. It intentionally traded some mesh-instance reuse for unique pivot-bearing nodes; that is a rigging/authoring improvement, not a visual or mesh-health regression.

## Current simplifications and remaining queue

- Drone leg hydraulic rods/hoses are still separate rigid nodes without a validated telescoping linkage.
- Docking hydraulic barrel/rod pivot origins are now correct, but a production animation rig still needs a two-point telescoping constraint and hose slack/attachment logic.
- Only jaw + drive pin are grouped under the docking shear-pin chain; barrel/rod are correctly not rigid children of the jaw.
- Cryo canopy lift-strut synchronization remains unresolved.
- Data-core cartridge spring/connector motion remains unresolved.
- No runtime constraints, IK, physics or animation clips are authored in Unity; this pass supplies production-ready source pivots/hierarchies for those downstream systems.

## Generated artifacts

- `build/sculta/recovery_drone.glb`
- `build/sculta/recovery_drone.png`
- `build/sculta/recovery_drone.log`
- `build/sculta/docking_tunnel_ring.glb`
- `build/sculta/docking_tunnel_ring.png`
- `build/sculta/docking_tunnel_ring.log`
