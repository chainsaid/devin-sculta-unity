# Asset review 026 — reference-02 docking mouth, GF-731 hull wall, and far-end gate masters

- Date: 2026-12-23
- Authoritative sources:
  - `assets/sculta/docking_mouth_armor_collar.sculta`
  - `assets/sculta/gf731_hull_service_wall.sculta`
  - `assets/sculta/docking_tunnel_far_end_gate.sculta`
- Generated review artifacts: ignored `build/sculta/*.glb`, `build/sculta/*.png`, `build/sculta/*.log`
- Unity validation counterpart: `production/unity-validation-007.md`

## Scope

This round replaces three large primitive gaps in the reference-02 docking-approach composition with dense production hard-surface masters:

1. a segmented pressure-vessel armor collar for the docking tunnel mouth;
2. a large manufactured GF-731 hull/service wall for the right-hand hull plane;
3. a constructed far-end tunnel transfer gate so the tunnel no longer terminates in a flat black cap.

The goal is physical geometry density and scene integration, not final cinematic material fidelity. Grime, decals, glass reflections, HUD symbology, pilot hands, flexible cloth/cable dynamics and final lighting remain downstream.

## Strict validation status

`tools/validate_sculta_assets.sh` completed with exit status `0` for the full 30-master batch. Every master reported `OK`; spot inspection of the generated logs shows all parts remain `WT=ok` and `NM=0`.

| Asset | Sculta strict result | Parts | Instances | Generated GLB size | GLB nodes / mesh nodes | Unique meshes | Materials |
|---|---:|---:|---:|---:|---:|---:|---:|
| `docking_mouth_armor_collar` | pass | 27 | 226 | 299,848 bytes | 281 / 253 | 49 | 47 |
| `gf731_hull_service_wall` | pass | 56 | 126 | 317,064 bytes | 221 / 182 | 74 | 49 |
| `docking_tunnel_far_end_gate` | pass | 33 | 86 | 184,452 bytes | 139 / 119 | 46 | 31 |

GLB inspection found no duplicate material names in any of the three assets. Unity import/copy/winding evidence is in `production/unity-validation-007.md`.

Measured GLB/world sizes after conversion:

| Asset | X × Y × Z size | Interpretation |
|---|---|---|
| `docking_mouth_armor_collar` | `6.476 × 6.414 × 1.136 m` | outer collar plus damage/service protrusions; the armor body itself is about 6.3 m across |
| `gf731_hull_service_wall` | `7.360 × 4.560 × 0.752 m` | large wall plane plus the open service-cover depth |
| `docking_tunnel_far_end_gate` | `5.160 × 5.160 × 1.425 m` | circular tunnel interface plus deep rectangular throat/rear frame |

## Coordinate and interface conventions

All three sources use meters, source Z-up, and a visible approach face on source `-Y`. Under the established glTF/Unity conversion, that visible face becomes local Unity `+Z`; the reference-02 scene therefore yaws the mouth collar and far gate 180 degrees and yaws the wall approximately -108 degrees.

The mouth collar was intentionally dimensioned against the existing tunnel construction rather than as a free-floating decorative ring:

- tunnel midsection tile pitch: exactly `0.98 m`, interfaces at source `Y=±0.49`;
- existing midsection shell radii: about `2.62` outer / `2.48` inner;
- existing liner radii: about `2.46` outer / `2.38` inner;
- collar inner clear radius: `2.36`;
- collar liner interface radius: `2.48`;
- armor inner/split/outer radii: `2.52 / 2.77 / 3.06`;
- outer rim radius: `3.16`;
- main collar axial span: approximately source `Y=-0.34..0.34`, before damaged insulation/service protrusions.

This means the collar overlaps and mechanically beds into the mouth ring/tunnel construction instead of hovering in front of it. The far-end gate uses the same nominal tunnel interface radius family: a 5.12 m interface ring outside diameter and a 4.78 m compression-gasket outside diameter.

## `docking_mouth_armor_collar` construction

The collar is a layered pressure-vessel mouth assembly, not a single torus:

- continuous rear pressure collar, front backing ring, outer pressure rim and front outer lip;
- inner compression seal plus a separate metal wiper ring;
- split shadow/bedding rings that explain the radial armor stack;
- segmented inner and outer ochre armor panels with real sheet thickness and oxidized edge materials;
- radial panel seams, raised center ribs and separate panel-bedding strips;
- paired hex bolts and washers per armor sector, plus rear interface bolts;
- outer bumper blocks, rub strips, axial rim seams and intermittent rim weld beads;
- twelve physically modeled strip-light fixtures, each with dark housing, cold emissive lens and end caps;
- three warm recessed status beacons;
- four bolted service-port assemblies with recessed covers and gland/cable-entry cylinders;
- a blank physical data plate with a red key stripe, leaving later decals/stencils a real mounting surface.

Damage is constructed geometry concentrated around roughly 27–73 degrees:

- several armor sectors are omitted, exposing inner/mid/outer pressure hoops;
- radial exposed ribs remain under the missing cladding;
- empty bright studs show where panel fasteners remain after the panel loss;
- two peeled armor-edge sheets overlap the cavity;
- gold and dark torn insulation layers sit behind the armor plane;
- a thick hanging insulation tongue folds forward/downward as rigid modeled geometry;
- red and copper rigid pipe tails plus red/black hanging cable runs emerge from anchored end collars;
- separate cable-anchor brackets explain where the lines attach.

Cloth/foil dynamics are intentionally not simulated. The hanging tongue and cable curves are static production silhouettes; downstream simulation can replace or augment them later.

Useful deterministic checks in the source log:

- `section(rear_pressure_collar, z=0.000)`: two loops, area `0.2880`, XY extent `[-3.080,0.085]..[3.080,0.325]`;
- `clearance(damage_hanging_black_cable, damage_pipe_tail_copper)`: `CLEAR min_dist=0.0876`, so the black hanging cable is not buried in the copper tail.

### Mouth-collar lint disposition

Strict watertight/manifold validation passes, but the critique output intentionally retains visible construction warnings:

- `PART_INTERSECTION`: **520** records. These are overwhelmingly deliberate mechanical bedding/fastening contacts rather than accidental mesh corruption:
  - armor panels seated into continuous backing/rim rings and radial seam strips;
  - washers, bolts, studs and rear interface fasteners penetrating the layers they clamp;
  - strip-light housings, lenses and end caps socketed into the inner compression/liner construction;
  - service-port boxes, gland nuts and covers seated into the collar face;
  - torn armor/insulation layers overlapping exposed hoops in the damaged cavity.
- `THIN_WALL`: **4** records on the inner wiper ring, inner/outer panel bedding and split shadow ring. These are intentionally thin sheet/gasket/shadow layers. They are watertight and non-manifold-free, but they are not structural pressure-shell thickness.
- `FLOATING_SHELL`: **2** records. One is the grouped armor-fastener prototype containing several washer/bolt shells in a single reusable part; the other is the paired strip-light end-cap prototype. In the assembled collar those shells are not floating in space because they intersect/seat into the panel or housing layers, but the reusable prototype is intentionally multi-shell.
- `GRAZING_GAP`: **13** records. Most are repeated near-contact seams between the front outer lip and rim seam strips, plus one peeled-panel/split-ring micro-gap. They represent very tight slip-fit/crease spacing (`0.00010–0.00147 m`) rather than missing geometry. They should be revisited only if close-range rendering shows shimmer or visually unintended coplanar noise.

These warnings are documented rather than suppressed. They do not indicate non-watertight or non-manifold geometry.

## `gf731_hull_service_wall` construction

The wall is a shallow but substantial hull-service slice with a visible exterior face and a dark pressure backing. The backing plate measures approximately `7.2 × 0.16 × 4.4 m` in source axes before layered detail.

Major construction layers:

- continuous dark pressure backing;
- large replacement/original armor panels in a nonuniform grid;
- vertical and horizontal construction ribs, including end caps and bottom/top retention structure;
- segmented oxidized-yellow identity-band plates with separate narrow upper/lower seals;
- raised physical `GF-731` block lettering, warning triangle, stem and dot rather than a texture shortcut;
- two framed upper vent assemblies with dark backing cavities and angled louver slats;
- a bolted access hatch with raised frame, hinges, handle and screw hardware;
- a genuine recessed maintenance cavity: dark cavity volume, liner/frame pieces, inverter body/fins, cylindrical accumulator, connector rail, small status lenses, local pipe/cable connections and clamps;
- a hinged open service cover with thickness, inner ribs, hinge barrels/pins and a physical standoff relationship to the cavity;
- surface-mounted equipment boxes, small indicator lenses and cable connection hardware;
- long red and copper pipe runs with elbow-like routed bends and repeated clamp straps;
- an upper black cable run with separate clips;
- small physical data plates and raised micro-text bars/dots where full text would be illegible at asset scale.

Useful deterministic checks in the source log:

- `section(hull_pressure_backing, z=0.000)`: one loop, area `1.1520`, XY extent `[-3.600,-0.080]..[3.600,0.080]`;
- `clearance(cavity_accumulator, cavity_inverter_body)`: `CLEAR min_dist=0.2450`;
- `clearance(service_cover_open, main_red_pipe)`: `CLEAR min_dist=0.2340`.

The identity text was moved along the wall specifically for the reference-02 composition. In final source coordinates its X extent is approximately `1.13..3.36`, with the warning triangle around `0.60..1.04`. Because glTFast conversion inverts glTF/Unity X positions, final placement must be judged in the render rather than by source-axis intuition; the final same-angle screenshot shows the complete `GF-731` string on the visible wall.

### Hull-wall lint disposition

Strict watertight/manifold validation passes, with these deliberate/known critique warnings:

- `PART_INTERSECTION`: **180** records. Main families:
  - layered armor panels, replacement plates, ribs and seam strips seated into the pressure backing;
  - vent frames/backings and access-hatch frames inset into panel layers;
  - cavity liners, inverter, accumulator, connector rail and pipe stubs mechanically penetrating the cavity/backing;
  - service-cover hinges/ribs contacting the open cover and hinge mounts;
  - clamp straps wrapping or embedding into pipe/cable runs;
  - raised block lettering, warning geometry, data text and plates seated into the identity band or panels.
- `THIN_WALL`: **5** records on identity-band seals and long pipe/cable runs. These are thin sheet/rubber/service-line elements by design, not the pressure backing.
- `EXTREME_ASPECT`: **3** records on the two long identity seals and the long copper pipe. The aspect ratio is inherent to continuous hull-length strips/pipes; splitting them merely to satisfy the linter would destroy the intended continuous manufactured read.

No floating-shell warnings are present in the wall.

## `docking_tunnel_far_end_gate` construction

The far gate is a combined circular tunnel-interface and rectangular transfer-throat assembly:

- circular ivory interface ring sized to the tunnel liner family;
- rear dark splice flange and inner compression gasket;
- twelve segmented ring cover panels with separate edge materials;
- twenty front ring bolts and repeated rear/splice fasteners;
- rectangular dark gate frame: left/right posts, top lintel and bottom sill;
- inner bright liner strips on all four sides;
- corner braces and frame bolts;
- recessed/open rectangular throat with side walls, ceiling, floor, rear gate and visible depth;
- lower guide rails and small floor/wall service strips;
- warm strip/status lights at the front frame and deeper rear throat, added specifically so the distant opening does not collapse into a flat black rectangle;
- upper machine housing and service cover;
- right-side valve body/cap and local pipe connection;
- red, copper and black rigid service lines with clamp blocks;
- physical data plate/text and caution blocks.

Useful deterministic checks in the source log:

- `section(gate_post_left, z=0.000)`: one loop, area `0.1459`, XY extent `[-1.090,-0.245]..[-0.750,0.185]`;
- `clearance(throat_left_wall, far_red_pipe)`: `CLEAR min_dist=0.4817`;
- `clearance(far_red_pipe, far_copper_pipe)`: `CLEAR min_dist=2.3380`.

The final critique output has no thin-wall, floating-shell, grazing-gap or extreme-aspect warnings. Earlier thin-wall/extreme-aspect/clearance problems on the service lines and liners were corrected by thickening/rerouting the source geometry before the final validation.

### Far-gate lint disposition

The gate retains **82** `PART_INTERSECTION` records. These are intentional construction contacts:

- circular interface ring, gasket and rear splice flange layered together;
- segmented cover panels and ring bolts seated into the ring;
- rectangular posts, lintel, sill, braces, throat walls and liner strips meeting at corners;
- machine housings, light housings/lenses, data plates and caution blocks mounted into the frame;
- pipes/cables entering clamps, clips, machine bodies or wall penetrations.

They are left visible because they are the fastening/layering model. No part intersection is used to fake a boolean cutout; the throat opening is real open space framed by separate wall/post pieces.

## Visual-production assessment

The three masters substantially close the structural gap in the reference-02 composition:

- the mouth now reads as a layered pressure-vessel collar with segmented armor, fasteners, lights, service ports and constructed damage rather than primitive yellow blocks;
- the right wall now reads as a manufactured GF-731 hull/service plane with seams, vents, pipes, cavity hardware and raised identity graphics rather than a blank flat backdrop;
- the tunnel now terminates in a constructed gate/throat with frame depth, service lights and machinery rather than a featureless black cap.

The assets are still validation-grade in material terms. Colors are deliberately simple so geometry, layering and silhouettes can be inspected without texture noise.

## Remaining gaps and next work

- The mouth damage is a rigid modeled state. Hanging insulation cloth/foil and cable dynamics are not simulated.
- The wall is a flat rectangular service slice, not a curved GF-731 hull shell; it is suitable for the reference-02 wall plane but not yet a complete fuselage.
- The wall text is block geometry, not final painted type/decal wear. Later passes should decide whether to keep physical lettering, convert it to decals, or use both.
- The far gate is structurally open but still dark in the seated composition because there is no downstream illuminated room beyond it.
- Final grime, rust, edge wear, decals, soot, glass reflection, HUD projection, pilot hands, lighting color grading and atmospheric depth remain future phases.
- The collar is integrated with the modular tunnel mouth by overlap/bedding, but no unified boolean shell exists. That is intentional for manufacturing-layer readability and strict mesh health.
- Tight grazing seams and multi-shell grouped fastener prototypes in the collar remain documented lint hygiene items; they are acceptable for this validation round but should be cleaned if close-up rendering exposes artifacts.
