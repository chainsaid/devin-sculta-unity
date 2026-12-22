# Asset review 006 — airlock corridor continuation module

Date: 2026-12-22
Validation command: `tools/validate_sculta_assets.sh`
GLB inspection command: `python3 tools/inspect_sculta_glb.py build/sculta/airlock_corridor_module.glb`

## Validation result

`airlock_corridor_module` passes strict Sculta evaluation with `WT=ok` and `NM=0` for every exported part. The GLB was parsed as a glTF binary file to confirm hierarchy, mesh reuse, material slots and unique material names.

| Asset | Parts | Instances | GLB nodes | Mesh nodes | Mesh definitions | GLB primitives | Materials | Source-space overall size (m) | Lint warnings |
|---|---:|---:|---:|---:|---:|---:|---:|---|---:|
| `airlock_corridor_module` | 30 | 68 | 115 | 98 | 35 | 98 | 33 | 1.68 × 1.20 × 2.46 (X width × Y corridor-axis × Z height) | 137 |

No duplicate glTF material names are present. The inspector reports glTF-axis size as `1.680 × 2.460 × 1.200 m`; the middle axis is source-space height after the normal Z-up/glTF axis conversion, while the final `1.200 m` axis confirms the exact corridor tiling pitch.

## Interpreting the lint warnings

All 137 lint items are `PART_INTERSECTION`. There are no watertightness failures, non-manifold edges, floating-shell warnings, thin-wall warnings, extreme-aspect warnings, grazing micro-gap warnings or compiler clamp warnings in the final log.

The intersection count is high because the module is intentionally represented as assembled manufactured pieces rather than one fused shell:

- front/rear frame bolts are embedded in the rounded-square splice frames;
- rubber compression lips press into the end frames;
- wall/floor/ceiling pans and service pipes tuck behind the end frames and center hoop;
- exterior reinforcement rails are surface-mounted to the side-wall shells and interrupted visually by hoop frames;
- lamp lenses seat inside solid housings;
- grab-rail standoffs penetrate the rail tubes and padded wall as welded/fastened joints;
- the window frame corners overlap as a clamped frame, while the slightly oversized glass edge is embedded into the wall cutout as a sealed glazing unit;
- pipe clamps cross the ceiling service lines;
- floor/ceiling grate frames bear into adjacent pans, thresholds and frame structure.

These are deliberate assembly relationships suitable for a real-time modular kit. They still require close-up Unity import review for unintended visible z-fighting. If a simplified export is needed later, fixed weldments can be boolean-unioned, but bolts, lamp lenses, glazing, removable panels, rails and service hardware should remain separate nodes/material slots.

## `airlock_corridor_module`

Included:

- Exact `1.20 m` corridor tiling pitch with interface planes at `Y=±0.60 m` and no intended geometry protruding beyond those planes.
- Rounded-square structural end frames generated as true holed `extrude2d` cross-sections, with separate instanced rubber compression lips.
- A matching center hoop rib so repeated modules read as the nested rounded-frame corridor in the Crew Airlock reference.
- Separate hard side-wall shells, ceiling side decks, floor side pans and four beveled diagonal corner longerons.
- Six rigid padded wall tiles with individual fasteners; the upper-right padding is intentionally omitted around the window bay rather than intersecting it.
- Ochre horizontal identification bands, split on the window side so they terminate cleanly at the window zone.
- A real rectangular cut through the right structural wall for the inspection window, with clamping frame bars, embedded translucent blue glass and an inner retaining bar.
- Open floor walking grate split into frame/grid nodes, with black/copper/red underfloor service lines visible through the openings.
- End floor thresholds aligned to the established airlock sill height.
- Open ceiling service grate split into frame/grid nodes, with black/copper/red plenum lines and two transverse pipe clamps visible above it.
- Four warm ceiling service-light housings with separate emissive lenses flanking the ceiling grate.
- A small red emergency lamp housing/lens at the front-left upper frame, kept inside the module pitch.
- Two yellow longitudinal grab rails with four welded standoffs.
- 22 splice bolts across both end frames, plus blank data/warning plates for later GF-731 decals.
- Shallow exterior reinforcement rails that break up the container-like outer sidewalls without violating the tiling boundary.

## Dimensions and connection standard

- Module pitch: exactly `1.20 m` along Y; front/rear interface planes at `Y=-0.60 m` and `Y=+0.60 m`.
- Outer rounded-square frame envelope: `1.68 m` wide × `2.46 m` high, centered vertically at `Z=1.15 m`.
- Inner clear rounded-square opening: `1.24 m` wide × `2.10 m` high; clear floor line begins at `Z=0.10 m` and clear ceiling reaches `Z=2.20 m`.
- Coordination with `airlock_pressure_door`: the corridor clear width (`1.24 m`) exceeds the door clear/leaf width of approximately `1.08 m`; the `Z=0.10 m` floor datum matches the pressure-door sill/opening base, while the corridor ceiling is slightly higher than the door clear height.
- End frames: `0.10 m` axial length centered at `Y=±0.55 m`, so adjacent modules form a complete bolted frame without crossing the tiling plane.
- Center hoop: `0.07 m` axial thickness at mid-module.
- Floor grate: approximately `0.90 m` wide framed opening, `0.78 m` clear grid width, `1.08 m` long; grid top is approximately `Z=0.11–0.12 m`, matching the sill datum within normal grating thickness.
- Ceiling grate: approximately `0.60 m` wide framed opening, `0.50 m` clear grid width, `1.08 m` long.
- Window cutout: `0.44 m` along corridor × `0.14 m` high through the right side wall; visible glass is slightly larger (`0.46 m × 0.155 m`) so its perimeter is embedded as a sealed glazing edge.
- Grab rails: `44 mm` diameter, `0.84 m` long, with `22 mm` diameter standoffs.
- Materials are preview/identification materials only; final scuffed paint, fabric padding weave, frosting, dust, oxidation and decals belong in Unity.

## Visual inspection and correction pass

The first generated preview was inspected before acceptance. It established the rounded-frame cross-section and floor/ceiling service layers, but the exterior read as a plain closed container, the upper-right padded tiles collided with the window, the right ochre band ran through the window frame, the window was surface-mounted rather than genuinely penetrating the wall, and the emergency lens slightly crossed the front tiling plane.

A targeted correction pass then:

1. moved the emergency lens fully inside the `Y=-0.60 m` interface;
2. recentered the window on the module axis and cut a real rectangular opening through the right structural wall;
3. repositioned the window frame and glass into the wall thickness instead of leaving them as floating interior appliqué;
4. removed the two upper-right padded tiles and split the right ochre band around the window bay;
5. added shallow exterior reinforcement rails so the outer sidewalls read as constructed panels rather than smooth container slabs;
6. reduced the padded-tile bevel to remove the final compiler clamp warning.

The final 4-view preview and a 900 px iso render were inspected. The module now clearly reads as a hard-surface crew-airlock continuation: nested rounded frames, rubber end seals, exposed floor/ceiling service grates, visible pipe runs, padded wall tiles, grab rails, practical/emergency lights, exterior stiffeners and a real glazed side-window bay are all readable. The exterior is necessarily simple because the asset is primarily an interior corridor volume.

## Current simplifications

- The rounded corner infill is represented by structural rings and diagonal longerons rather than fully curved sheet-metal corner panels; the seams are acceptable at gameplay distance and can be refined later.
- Padding is rigid replaceable panel geometry with no cloth weave, sagging, stains or soft wrinkles.
- No GF-731 text, warning triangles, compartment codes or stencil geometry; blank plates are present for Unity decals.
- Window glass is a simple translucent/transmission material without frost, scratches, thickness lamination or exterior visibility treatment.
- The ceiling/floor service lines are straight placeholder runs; no flexible cable slack, branching connectors or valve detail yet.
- No door leaf or active airlock mechanism is included in this continuation module; it is intended to connect to the existing pressure-door wall module.
- No multi-module tiling assembly or Unity import test has been performed yet.

## Next quality pass

1. Build a test assembly with `airlock_pressure_door` plus two or three repeated corridor modules; check door threshold alignment, frame cadence, lighting rhythm and seam continuity.
2. Create a plain no-window variant and possibly a damaged/light-out variant while preserving the exact interface dimensions.
3. Add more panel variation, access hatch seams, cable branching connectors and small valve/label hardware.
4. Refine diagonal corner infill panels if close-up inspection shows the longeron gaps too clearly.
5. Unity 6000.6.0f1 close-up review: glazing transmission, emissive-light readability, padded-panel material scale, deliberate intersections and collision simplification.

## Generated artifacts

Generated previews and GLB/log output are in ignored `build/sculta/`:

- `build/sculta/airlock_corridor_module.glb`
- `build/sculta/airlock_corridor_module.png`
- `build/sculta/airlock_corridor_module.log`
- `build/sculta/airlock_corridor_module_iso.png` (additional inspection render, disposable)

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

Next highest-value independent asset: docking-ring moving clamp refinement, followed by data-core rear connector/locking hardware and drone mechanical-limb refinement.
