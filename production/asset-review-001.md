# Asset review 001 — first Sculta hard-surface batch

Date: 2026-12-22
Validation command: `tools/validate_sculta_assets.sh`

## Validation result

All four current assets pass strict Sculta evaluation with `WT=ok` and `NM=0` for every exported part. Generated GLBs were additionally parsed as glTF binary files to confirm node hierarchy, mesh count and material slots.

| Asset | Parts | Instances | GLB nodes | Meshes | Materials | Overall size (m) | Lint warnings |
|---|---:|---:|---:|---:|---:|---|---:|
| `airlock_pressure_door` | 21 | 16 | 44 | 23 | 13 | 3.20 × 0.42 × 2.80 | 16 |
| `data_core_rack` | 24 | 23 | 59 | 27 | 18 | 1.16 × 0.91 × 1.55 | 27 |
| `eva_service_platform` | 13 | 14 | 34 | 14 | 14 | 2.40 × 1.24 × 1.07 | 7 |
| `unity_calibration_assembly` | 5 | 4 | 12 | 6 | 6 | 2.28 × 0.50 × 0.50 | 0 |

No duplicate glTF material names remain.

## Interpretation of lint warnings

The remaining warnings are dominated by intentional volumetric overlaps where separate manufactured pieces are mounted, welded, bolted, plugged or seated into one another: hinge straps into door/frame, rails into the rack bay, cover plates into housings, heat pipes into the cartridge shell, lamps into control plates, and conduit into the service pedestal. They are not watertightness failures and are preferable to coplanar zero-thickness contacts at this prototype stage.

They still must be reviewed during the Unity import calibration pass:

1. Confirm no visible z-fighting or unintended interpenetration in close-up shading.
2. Decide which fixed weldments should be boolean-unioned before final export.
3. Preserve moving/animated nodes as separate parts: door leaf, locking wheels, pull handles, cartridge body, pin/ring and other hardware.
4. If Unity import reveals axis/unit/hierarchy problems, correct the Sculta source rather than hand-editing only the exported GLB.

## Asset notes

### `airlock_pressure_door`

- Includes fixed wall panels, pressure frame, separate hinged door leaf, translucent inspection glass, compression seals, reinforcing ribs, paired locking wheels, pull handle, hinge instances, grab rails, status lamp, warning/data plates, threshold ribs and instanced rivets.
- Door leaf and pull/locking hardware have explicit pivots where useful for later Unity animation.
- Current simplifications: wall ends at the module boundary; no surrounding corridor ceiling/floor continuation; warning markings are blank plates pending Unity decals/text; hinge knuckles are simplified static assemblies.
- Next quality pass: corridor continuation, rubber-seal profile refinement, latch linkage, close-up fasteners, painted edge wear in Unity materials.

### `eva_service_platform`

- Includes open grating deck, perimeter beams, connected yellow safety rails, toe boards, tether anchor plate/ring, service pedestal, status lamps, guarded work light, conduit and instanced fasteners.
- Rail junctions were corrected so the rail system is a continuous welded assembly rather than disconnected segments.
- Cross-slat height was corrected to avoid protruding above the walking surface.
- Current simplifications: no ship-hull attachment truss, no folded/damaged variant, no EVA tether cable physics, grating is geometric but not yet optimized into LODs.
- Next quality pass: hull interface brackets, underside structure, damage/wear variation, cable clips, optional rail-gate section.

### `data_core_rack`

- Includes rack frame/panels, bay lip, upper/lower slide rail assemblies, partially extracted cartridge, front plate/control strip, pull handle, copper fin block, heat pipes, circuit substrate/traces, transparent blue cover, warning/ID plates, loose zero-G bolts and instanced rack fasteners.
- Cartridge is separate and pivoted for extraction animation.
- Transparent cover, emissive traces, copper fins and loose bolts are present as geometry/material slots rather than flat texture-only detail.
- Current simplifications: rack interior behind the bay is shallow; fin/heat-pipe intersections are intentionally rough; circuit detail is sparse; no connector nest or locking solenoid yet.
- Next quality pass: rear connector, extraction latch, fin-edge thickness refinement, internal board layering, close-up screw heads, cable spools/background modules as separate assets.

### `unity_calibration_assembly`

- Exact sharp 0.5 m cube, 0.3 m diameter × 0.5 m cylinder, holed base plate, loose-fit pin, separate ring and instanced bolts.
- Script emits a section query (`loops=2`) confirming the base-plate through-hole and a clearance query (`CLEAR min_dist=0.0378`) between pin and ring.
- No lint warnings. This is the first asset that must be imported into Unity 6000.6.0f1 before mass production.

## Generated artifacts

Generated previews and GLBs are in `build/sculta/` and intentionally ignored by git. Current files:

- `build/sculta/airlock_pressure_door.glb` / `.png` / `.log`
- `build/sculta/data_core_rack.glb` / `.png` / `.log`
- `build/sculta/eva_service_platform.glb` / `.png` / `.log`
- `build/sculta/unity_calibration_assembly.glb` / `.png` / `.log`
