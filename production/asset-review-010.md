# Asset review 010 — cryo pod closed/partial-open variant master

Date: 2026-12-23
Validation command: `tools/validate_sculta_assets.sh`
GLB inspection command: `python3 tools/inspect_sculta_glb.py build/sculta/cryo_pod.glb`

## Validation result

The reworked `cryo_pod` passes strict Sculta evaluation with `WT=ok` and `NM=0` for every exported part. The GLB was parsed as a glTF binary file to confirm hierarchy, mesh reuse, material slots and unique material names.

| Asset | Parts | Instances | GLB nodes | Mesh nodes | Mesh definitions | GLB primitives | Materials | Source-space overall size (m) | Lint warnings |
|---|---:|---:|---:|---:|---:|---:|---:|---|---:|
| `cryo_pod` | 15 | 156 | 207 | 171 | 68 | 173 | 39 | 2.10 × 1.97 × 1.81 (X width × Y length × Z height) | 204 |

No duplicate glTF material names are present. The inspector reports glTF-axis size as `2.101 × 1.811 × 1.969 m`; the middle/last axes are swapped by the normal Z-up/glTF export convention. The width covers both side-by-side variant pods plus side-mounted valve hardware; each individual pod remains approximately `0.82 m` wide and `1.92 m` long before exterior fittings.

## Interpreting the lint warnings

All 204 lint items are `PART_INTERSECTION`. There are no watertightness failures, non-manifold edges, `FLOATING_SHELL` warnings, thin-wall warnings, extreme-aspect warnings, grazing micro-gap warnings or compiler clamp warnings in the final log.

The previous `FLOATING_SHELL` residual came from the old canopy frame being a union of several disconnected tube pieces. The frame is now split into continuous named tube parts (side rails, head/foot hoops and two overlapping spine segments), so the warning is eliminated structurally rather than suppressed.

The remaining intersections are deliberate manufactured-assembly relationships:

- the closed canopy compresses slightly into the continuous rubber tray seal;
- canopy glass is clamped by side rails, hoops and spine segments;
- hinge shafts pass through real holed brackets and pin caps;
- hydraulic barrels/rods overlap at telescoping joints and mount through visible pin hardware;
- control displays, access panels, service seams, warning plates, rivets and text are mounted into shell/panel surfaces;
- pipe runs, connector collars, valve bodies and handwheels overlap as plugged/screwed plumbing assemblies;
- pad supports, bolster substrate, restraint anchors and the loose hero sensor lead sit into the hard occupant tray;
- feet/plinth overlap the lower shell as bolted underside hardware.

These intersections are appropriate for a close-up real-time assembly. They still require Unity close-up review for unintended z-fighting. Fixed weldments may be boolean-unioned later if a simplified export is needed, but canopy glass/frame pieces, lift rods, latches, connector plugs, valve wheels and service panels should remain separate nodes/material slots.

## Variant family and refinement additions

`cryo_pod` is now a parametric two-pod variant master rather than a single crude open service pose:

- `CA-735` closed pod at left:
  - closed tapered transparent canopy;
  - compressed continuous tray seal;
  - two foot latch claws;
  - green/blue status lenses.
- `CA-734` partial-open hero pod at right:
  - the same canopy prototype rotated to a `42°` hero pose around the physical hinge axis;
  - exposed hard occupant tray, bolster substrate, restraint anchors and loose sensor lead;
  - amber/blue status lenses.

Shared parameterized systems include:

- one-piece chamfered lower shell with a real recessed occupant tray rather than a simple box;
- tapered doubly curved canopy sheet sampled at higher resolution, with a separate frost-edge rim material slot;
- continuous tube canopy side rails following the tapered planform;
- curved head/foot hoops and split overlapping center-spine segments;
- hinge shafts, holed hinge blocks and bright end caps;
- slim hydraulic lift barrels/rods with straightened centerlines and visible base/attach pins;
- side control panel, recessed display glass and state-dependent status lenses;
- right-side service access panel, raised construction seams and shell fasteners;
- foot-end manifold, hex connector collars, externalized black pipe runs, copper valve bodies and spoked yellow handwheels;
- head-end hex service ports with dark center bores;
- geometric `CA-734` / `CA-735` stencil text, triangular hazard frames, inventory-plate rivets, foot vent slats and status light bars.

GLB node inspection confirms shared meshes across repeated shell/canopy/plumbing families while preserving separate hinge-rotated canopy instance nodes for the two states. Because the canopy prototypes are authored in hinge-local coordinates, their instance origins are the usable hinge pivots for downstream posing.

## Dimensions and mechanical layout

- Individual pod shell: `0.82 m` wide × `1.92 m` long, with the occupant tray recessed into a real cut cavity.
- Variant-family envelope: approximately `2.10 m` wide × `1.97 m` long × `1.81 m` high including the open canopy.
- Hinge axis: `Y=-0.80 m`, `Z=0.595 m` in pod-local coordinates.
- Canopy length: `1.56 m`; nominal half-width `0.32 m`; end width taper factor `0.82`; maximum arch height `0.225 m` above the side edge line.
- Hero canopy open angle: `42°` about X at the hinge axis.
- Canopy sheet thickness: `12 mm`; frame tubes `36 mm` diameter; split spine tubes `28 mm` diameter.
- Continuous compression seal: `28 mm` diameter tube loop around the tray rim.
- Hinge shaft: `52 mm` diameter; bracket bore `64 mm` diameter, leaving `6 mm` radial clearance.
- Hydraulic barrels: `28 mm` diameter; bright rods `16 mm` diameter; end pins `32 mm` diameter.
- Pipe runs: `36 mm` diameter rigid hard-surface placeholders; manifold `104 mm` diameter.
- Valve handwheels: approximately `112 mm` outside diameter with torus rim, hub and cross spokes.
- Inventory text: `66 mm` high true `text3d` geometry, not a decal substitute.

## Visual inspection and correction passes

The first rewritten preview was inspected at 900 px iso before acceptance. It revealed three concrete problems: two helper cylinders had accidentally remained named exported parts, the hydraulic struts were visually buried in the glass/interior projection, and the side pipe runs were swallowed by the shell. A first correction pass converted helpers to `_` prototypes, moved the struts outside the canopy edge, externalized the plumbing/valves, added side seams/service ports/rim fasteners, and thickened/split slender frame pieces to remove avoidable lint.

The second inspected render still read as too rectangular and flat for a cryo canopy. A targeted pass then increased the canopy sheet sampling, tapered its width toward both ends, made the side rails follow that tapered planform, increased glass transparency and segmented the long side construction seams. A final pass straightened the hydraulic barrel/rod centerlines and added visible pin hardware. The final 900 px iso render was inspected again: closed and partial-open states are now immediately distinguishable, the open tray is readable, the canopy has a tapered hard-frame silhouette, and the service seams, access panel, connector ports, valve wheel, pipe run, inventory plates and hinge hardware are visible.

## Current simplifications

- The occupant cushion is still a hard support substrate only; quilted cloth, frost accumulation, condensation and ice crystals remain Unity material/detail-layer work.
- The canopy sheet is transparent/frost-edged but has no scratches, ice opacity variation or laminated thickness beyond the material slots.
- Pipe/cable runs are rigid Sculta tube placeholders; flexible slack, insulation wrapping and frost buildup are not modeled.
- The two pods are presented side-by-side as a variant family/validation master. Downstream use can instance one pod group at a time, but no separate single-pod export script exists yet.
- Canopy frame junctions are mechanical overlaps rather than fully welded boolean unions.
- The lift mechanism is statically posed; no animation rig or angle-limit metadata is exported.
- Text is geometric and therefore relatively heavy for tiny labels; final production may still choose Unity decals for distant pods while keeping these as hard-surface masters.

## Next quality pass

1. Add a dedicated single-pod export or assembly layout if Unity prefab extraction proves awkward.
2. Add canopy latch linkage and a fully open service pose controlled from the same hinge-local prototype.
3. Add pipe insulation sleeves, valve packing nuts and a small manifold pressure gauge.
4. Refine the occupant tray with more ergonomic head/leg support shapes while keeping cloth/frost in Unity.
5. Unity 6000.6.0f1 close-up review: canopy transparency, seal contact, hydraulic alignment, text legibility, deliberate intersections and per-pod prefab hierarchy.

## Generated artifacts

Generated previews and GLB/log output are in ignored `build/sculta/`:

- `build/sculta/cryo_pod.glb`
- `build/sculta/cryo_pod.png`
- `build/sculta/cryo_pod.log`
- `build/sculta/cryo_pod_iso.png` (additional inspection render, disposable)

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

Next highest-value independent asset: GF-731 wayfinding hard-surface masters, followed by hull-breach loose fragments/blackened-edge treatment.
