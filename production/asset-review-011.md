# Asset review 011 — GF-731 wayfinding hard-surface master kit

Date: 2026-12-23
Validation command: `tools/validate_sculta_assets.sh`
GLB inspection command: `python3 tools/inspect_sculta_glb.py build/sculta/gf731_wayfinding_kit.glb`

## Validation result

The new `gf731_wayfinding_kit` passes strict Sculta evaluation with `WT=ok` and `NM=0` for every exported part. The exported GLB was parsed as a glTF binary file to confirm hierarchy, mesh reuse, material slots and unique material names.

| Asset | Parts | Instances | GLB nodes | Mesh nodes | Mesh definitions | GLB primitives | Materials | Source-space overall size (m) | Lint warnings |
|---|---:|---:|---:|---:|---:|---:|---:|---|---:|
| `gf731_wayfinding_kit` | 30 | 75 | 140 | 105 | 31 | 105 | 11 | 1.82 × 0.056 × 1.08 (X width × Y depth × Z height) | 140 |

No duplicate glTF material names are present. The inspector reports glTF-axis size as `1.820 × 1.080 × 0.056 m`; the depth/height axes are reordered by the normal Z-up/glTF export convention. The simple rectangular wall is inspection/context geometry only. Every sign family is independently grouped under `wayfinding/<sign>/backing`, `face` or `graphics`, so individual signs can be extracted or re-laid-out downstream without depending on the demo wall.

## Interpreting the lint warnings

All 140 lint items are `PART_INTERSECTION`. There are no watertightness failures, non-manifold edges, `FLOATING_SHELL` warnings, thin-wall warnings, extreme-aspect warnings, grazing micro-gap warnings or compiler clamp warnings in the final log.

The intersections are intentional layered-construction/contact relationships rather than accidental primitive stacking:

- colored face plates overlap dark backing plates like screwed sheet-metal signs;
- backing plates overlap the inspection wall slightly rather than floating in front of it;
- raised geometric text, arrows, chevrons, warning triangles, stripes and pipe-key bars penetrate their sign faces by a controlled amount;
- screw shafts/heads overlap washers and sign faces as fastened hardware;
- the 34 slotted screw instances necessarily overlap their 34 washer instances in the clamping stack.

These overlaps are suitable for a hard-surface master because the pieces represent separate manufactured layers. They still require Unity close-up review for unintended z-fighting. If a simplified static export is later needed, fixed plate/graphic stacks can be boolean-unioned, but screw/washer hardware should remain separate for close-up readability and material variation.

## Kit contents

The kit uses the GF-731 graphic language from the reference breakdown as real raised hard-surface geometry, not decal substitutes:

- large `GF-731` hull-identification sign, `1.30 × 0.36 m` backing with a `1.26 × 0.32 m` oxidized-yellow face;
- independent square warning plate using a hollow triangular frame and separate exclamation stem/dot;
- `A-07` compartment plate with raised ochre priority stripe;
- dark `AIRLOCK` direction sign with raised white arrow and geometric text;
- yellow-on-dark triple-chevron hazard/egress strip;
- `O2 LINE` maintenance plate with cyan pipe-color key;
- compact arrow-only egress plate;
- two-line data plate with `GF-731`, smaller `D-04`, and a red data/key stripe;
- 34 shared-position slotted screw and washer pairs distributed across plate corners plus two mid-span screws on the long hull sign;
- optional dark-steel demo wall with a separate top rail helper kept non-exported.

The warning-triangle frames use `extrude2d(..., holes=...)`, so the triangular opening is actual geometry rather than a black fill. Arrows and chevrons are also extruded vector shapes. Text uses true `text3d` geometry rotated into the wall plane.

## Dimensions and construction logic

- Demo/context wall: `1.82 m` wide × `1.08 m` high × `34 mm` thick.
- Sign-face plane: X/Z; signs face `-Y` in source space.
- Backing plates: `12 mm` thick with a visible mechanical border/spacer around the colored faces.
- Colored face plates: `10 mm` thick with small bevels.
- Raised text depth: `4.5-6 mm` depending on label size.
- `GF-731` hull text: `165 mm` high; small data code: `38 mm` high; maintenance label: `46 mm` high.
- Arrow plate symbol: `220 mm` long × `105 mm` tall before wall rotation.
- Individual chevrons: `90 mm` wide × `115 mm` tall.
- Screw heads: `16 mm` diameter × `8 mm` long with a real cut slot approximately `15 mm` wide and `3.2 mm` deep in the head face.
- Washer rings: approximately `20.2 mm` outside diameter, `3.2 mm` round section, dark rubber-like material.
- Screw slots receive varied Y rotations (`17°` increments) to avoid an artificial uniformly aligned fastener pattern.

Materials are grouped by readable hard-surface identity rather than final photorealism: ivory paint, safety yellow, dark enamel, black graphics paint, white graphics paint, cyan pipe key, red data key, dark backing steel, bright screw steel, dark washer rubber and demo-wall steel.

## Visual inspection and correction pass

The first strict export was inspected in both 900 px iso and 900 px front renders. The sign hierarchy, `GF-731` hull code, triangular warning marks, `A-07`, `O2 LINE`, `D-04`, arrows and chevrons were legible, but the fastening hardware read too flat and dark: the slotted screw heads were present geometrically yet disappeared into the plate borders at inspection distance.

A targeted correction pass therefore:

1. brightened the screw-steel material while retaining a worn metallic response;
2. widened/deepened the screw-slot cutter;
3. added separate dark washer rings using the same shared `screw_positions` list so the screw/washer stack remains aligned;
4. varied the screw rotations as before, preserving a non-uniform installed-hardware read.

The corrected 900 px front and iso renders were inspected again. Fasteners now read as small bright screw heads with dark seating rings, while the layered backing/face construction and raised graphic geometry remain clear. No further visual correction was judged necessary for this checkpoint.

## Current simplifications

- Letterforms are the built-in Sculta vector font; the blocky result is acceptable as industrial stencil geometry, but it is not a custom GF-731 typeface.
- Wear, chipped paint, grime, soot, edge abrasion and stencil overspray remain Unity material/decal work rather than modeled geometry.
- Sign backs have no modeled threaded studs or wall anchors; screws/washers are the visible front fastening system.
- The demo wall is deliberately plain and non-authoritative context. The production value is in the separate sign masters.
- There is no curved/corner variant yet; these are flat wall-mounted signs.
- The kit currently covers representative codes (`GF-731`, `A-07`, `D-04`, `AIRLOCK`, `O2 LINE`) rather than a full ship-wide signage catalog.

## Next quality pass

1. Add a small set of modular variants: `CRYO`, `B-12`, `DANGER`, left/right direction plates and curved corridor-mounted versions.
2. If Unity close-up review shows tiny raised text too dense, author simplified low-poly text variants for distant signs while retaining these hero masters.
3. Add rear threaded studs/standoffs if signs will be shown detached or in maintenance states.
4. Test the masters against corridor/docking wall materials in Unity 6000.6.0f1, especially z-fighting at the intentional layered overlaps.

## Generated artifacts

Generated previews and GLB/log output are in ignored `build/sculta/`:

- `build/sculta/gf731_wayfinding_kit.glb`
- `build/sculta/gf731_wayfinding_kit_front.png` (inspection render, disposable)
- `build/sculta/gf731_wayfinding_kit_iso.png` (inspection render, disposable)
- `build/sculta/gf731_wayfinding_kit.log`

## Current asset inventory after this batch

- `airlock_corridor_module`
- `airlock_pressure_door`
- `cryo_pod`
- `data_core_rack`
- `docking_tunnel_midsection`
- `docking_tunnel_ring`
- `eva_service_platform`
- `gf731_wayfinding_kit`
- `hull_breach_fragment_kit`
- `recovery_drone`
- `unity_calibration_assembly`

Next highest-value independent asset: hull-breach loose fragments/blackened-edge treatment and cable/insulation anchors, followed by a small tunnel/corridor tiling validation assembly.
