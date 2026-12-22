# Asset review 015 — recovery-drone faceted armor, hydraulic hose and manipulator refinement

Date: 2026-12-23
Validation command: `tools/validate_sculta_assets.sh`
GLB inspection command: `python3 tools/inspect_sculta_glb.py build/sculta/recovery_drone.glb`

## Validation result

The refined `recovery_drone` passes strict Sculta evaluation with `WT=ok` and `NM=0` for every exported part. The complete asset batch also passes `tools/validate_sculta_assets.sh`; no asset reports bad watertightness or nonzero non-manifold edges. The drone GLB parses cleanly, preserves shared mesh instancing and has no duplicate material names.

| Asset | Parts | Instances | GLB nodes | Mesh nodes | Mesh definitions | GLB primitives | Materials | Source-space overall size (m) | Lint warnings |
|---|---:|---:|---:|---:|---:|---:|---:|---|---:|
| `recovery_drone` | 48 | 90 | 163 | 138 | 64 | 138 | 35 | 0.84 × 0.50 × 0.45 (X width × Y depth × Z height) | 260 |

No duplicate glTF material names are present. The inspector reports glTF-axis size as `0.840 × 0.454 × 0.503 m`; the middle/last axes are swapped by the normal Z-up/glTF export convention. The envelope is unchanged from review 009.

## Refinement additions and changes

### Faceted limb armor and fasteners

- Replaced the smooth cylindrical upper/lower armor sleeves with tapered six-sided swept shells.
- The faceted shells remain separate pivot-ready parts over the dark structural limb tubes instead of being boolean-merged into them.
- Added 16 shared hex-head sleeve screw caps, four per limb, positioned inward from the hip/knee/ankle bearing caps so they read as panel fasteners rather than accidental joint hardware.
- The screw positions were deliberately shifted during the correction pass to reduce avoidable overlap with wrist hubs and pivot caps.

### Blue joint accents

- Added 12 thin blue physical bearing rings at hips, knees and ankles.
- The rings sit on the outward faces of the existing steel pivot caps and retain separate `joint_accent_blue` material identity for later status/emissive treatment in Unity.
- Ring overlap with caps, joint spheres, claw roots and foot hardware is intentional bearing-stack contact.

### Hydraulic hoses and end fittings

- Added one independent flexible hydraulic hose per limb, routed outside the faceted armor rather than buried inside it.
- Each hose has real curved slack and is approximately `11.6 mm` in outer diameter, readable at the intended workbench/close-up scale.
- Replaced the first generic axis-aligned collar instances with direction-following body-side and actuator-side metal end fittings. There are now 8 separate fitting parts total.
- The body fittings penetrate the drone shell/side armor as plugged ports; actuator fittings overlap hose and actuator hardware as crimped connectors.

### Rear foot treads

- Added 8 independent molded tread cleats, four rows under each rear foot pad.
- Cleats are `68 mm` wide, `10 mm` along the foot and `8 mm` high, slightly embedded into the rubber pad underside as molded/bonded tread geometry.
- The rear feet remain separate pivot/hinge assemblies; front limbs still terminate in manipulators rather than feet.

### Claw/pivot hierarchy correction

- Split each formerly fused two-pincer claw into independent upper and lower pincer parts:
  - `claw_left_upper_pincer`
  - `claw_left_lower_pincer`
  - `claw_right_upper_pincer`
  - `claw_right_lower_pincer`
- Each pincer has its own pivot at the wrist/ankle point `(±0.335, -0.185, 0.045)`, so downstream posing can open/close the manipulators rather than rotating only a decorative fused claw.
- Added separate dark wrist hubs under `drone/manipulators/wrists`; existing knuckle bearings and hardened tip nodes remain independent instances.

## Dimensions and mechanical layout

- Drone envelope remains approximately `0.84 m` wide including outstretched limbs, `0.50 m` deep including claws/foot pads, and `0.45 m` high including the open hatch.
- Original mechanical joint chain is preserved: hip `(±0.185, ±0.080, 0.205)`, knee `(±0.275, ±0.135, 0.130)`, ankle/wrist `(±0.335, ±0.185, 0.045)`.
- Upper armor sleeves use a tapered six-sided swept profile over the central upper-arm span; lower sleeves use a smaller tapered six-sided profile.
- Blue bearing accent rings: approximately `54 mm` outside diameter, `12 mm` radial thickness and `8 mm` wide.
- Hydraulic hose diameter: `11.6 mm`; metal end fittings approximately `15.2 mm` diameter.
- Rear tread cleats: `68 × 10 × 8 mm`, four rows per foot.
- Claw pincer tubes remain `18 mm` diameter with separate `28 mm` knuckle bearings and hardened tip blocks.

## Visual inspection and correction passes

The first refined 900 px iso render was inspected. The blue joint accents and split manipulators were immediately readable, but the first hose route formed high narrow black spikes that disappeared into the upper sleeves and the generic X-axis end collars did not follow the hose direction. A purposeful correction pass lowered the hose centerlines, replaced those collars with direction-following swept fittings and re-inspected the result.

A second inspection in iso/right views showed the hoses were still too buried and several sleeve screws unnecessarily overlapped bearing/wrist hardware. The hoses were then routed outside the side armor as visible slack loops, the body-side fittings were extended through the shell as plausible connector ports, and the armor screws were moved inward along the sleeves. This reduced lint from 282 to 260 while improving the mechanical read.

The final iso, right and enlarged limb-crop previews were inspected again. The limbs now read as segmented faceted armor over dark structural members, with visible bearing accents, sleeve fasteners, curved hydraulic hoses, metal end fittings, rear tread rows and independently split claw pincers. The remaining plain body shell and simple open hatch are known simplifications outside this checkpoint's limb-focused scope.

## Interpreting the lint warnings

All 260 lint items are `PART_INTERSECTION`. There are no watertight failures, non-manifold edges, floating-shell warnings, thin-wall warnings, extreme-aspect warnings, grazing micro-gap warnings or compiler clamp warnings in the final log.

The increase from review 009's 142 warnings is expected because the limbs are now much denser mechanical assemblies. The remaining intersections are deliberate manufactured-contact relationships:

- faceted armor sleeves overlap the dark structural limb tubes as clamped housings;
- sleeve screws penetrate both armor and underlying structure as fasteners;
- blue rings overlap pivot caps and joint spheres as bearing-stack accents;
- hydraulic hoses overlap their crimped end fittings and plug/actuator hardware;
- body-side fittings penetrate the shell/side armor as connector ports;
- hydraulic barrels/rods overlap at telescoping joints and mount into limb hardware;
- split pincers share wrist hubs, knuckle bearings and tip hardware;
- rear foot treads are slightly embedded into the rubber pads as molded/bonded cleats;
- pre-existing shell, hatch, lamp, connector, service-wire and fastener mounted overlaps remain as documented in review 009.

The correction pass structurally reduced avoidable hose/side-armor and sleeve-screw/bearing collisions. Remaining contacts should still be checked for z-fighting in Unity close-up import, but they are not unintended loose fragments. Fixed brackets could be boolean-unioned in a simplified export, while limbs, sleeves, actuator rods, hoses, foot pads, pincers, hatch and upgrade module should remain separate pivot/material nodes.

## Current simplifications

- Armor sleeves are faceted swept shells, not multi-piece sheet-metal panels with folded flanges; final chipped paint and edge wear remain Unity material work.
- Hydraulic hoses are rigid swept sweeps in a static slack pose; they do not deform dynamically with limb articulation.
- Hose end fittings are simplified cylindrical collars without hex crimp flats or threaded bores.
- Rear tread is a regular four-row cleat pattern; there is no asymmetric wear, toe articulation or suspension.
- Claw pincers are separate pivot-ready parts, but their knuckle bearings/tips are still instanced shared hardware rather than fully parented per-finger subassemblies.
- The central body shell, open hatch and upgrade bay were not the focus of this pass and remain comparatively plain against `references/08-Drone-Upgrade.png`.
- No Unity import/pivot validation has been performed yet.

## Next quality pass

1. Unity 6000.6.0f1 close-up review: limb pivots, pincer hierarchy, hose clearance, z-fighting at bearing stacks and tread contact shadows.
2. If articulation tests require it, split knuckle/tip instances into per-pincer parented nodes and pose upper/lower pincer open/closed variants.
3. Add body panel seams, hatch latch hardware and workbench-scale small labels in a later body-focused pass.
4. Consider faceted crimp flats or hex nuts on hose fittings if the workbench camera gets closer than the current hero distance.

## Generated artifacts

Generated previews and GLB/log output are in ignored `build/sculta/`:

- `build/sculta/recovery_drone.glb`
- `build/sculta/recovery_drone.png` (standard validation render)
- `build/sculta/recovery_drone_iso.png` (inspection render, disposable)
- `build/sculta/recovery_drone_right.png` (inspection render, disposable)
- `build/sculta/recovery_drone_limb_crop.png` (inspection crop, disposable)
- `build/sculta/recovery_drone.log`
- `build/sculta/recovery_drone_iso.log`
