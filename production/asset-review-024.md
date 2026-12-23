# Asset review 024 — EVA tether, floating cargo, drone workbench and ring exterior breadth

Date: 2026-12-23
Validation command: `tools/validate_sculta_assets.sh`
GLB inspection command: `python3 tools/inspect_sculta_glb.py build/sculta/eva_tether_winch.glb build/sculta/cargo_canister.glb build/sculta/drone_workbench_kit.glb build/sculta/ghost_ring_exterior_segment.glb`

## Scope and validation result

This pass continues the requested asset-breadth/static-variant direction, but shifts away from additional corridor/hull variation toward core reference assets that were still missing. It adds four new reusable masters:

- `assets/sculta/eva_tether_winch.sculta` — hand-scale/deck-mount EVA tether winch for reference 07;
- `assets/sculta/cargo_canister.sculta` — medium and small floating cargo-canister variants for references 02/07;
- `assets/sculta/drone_workbench_kit.sculta` — dense static workbench prop kit for reference 08;
- `assets/sculta/ghost_ring_exterior_segment.sculta` — partial large-ring exterior/interior construction segment for reference 01.

All **25** current Sculta sources pass the complete strict batch. Every part in the new masters reports `WT=ok` and `NM=0`. No `FLOATING_SHELL`, `THIN_WALL` or `EXTREME_ASPECT` lint class remains in these four assets. The only lint class is the expected `PART_INTERSECTION` class analyzed below. All four GLBs parse cleanly and have no duplicate material names.

| Asset | Sculta parts | Instances | GLB nodes | Mesh nodes | Mesh definitions | Primitives | Materials | GLB size X × Y × Z | GLB bytes | Final lint |
|---|---:|---:|---:|---:|---:|---:|---:|---|---:|---:|
| `eva_tether_winch` | 36 | 36 | 92 | 72 | 46 | 72 | 39 | `0.462 × 0.303 × 0.620 m` | 516,424 | `54 PART_INTERSECTION` |
| `cargo_canister` | 43 | 74 | 143 | 117 | 60 | 117 | 30 | `1.201 × 0.408 × 0.403 m` | 240,324 | `159 PART_INTERSECTION` |
| `drone_workbench_kit` | 53 | 90 | 184 | 143 | 77 | 143 | 58 | `1.250 × 1.121 × 0.698 m` | 469,228 | `90 PART_INTERSECTION` |
| `ghost_ring_exterior_segment` | 21 | 119 | 170 | 140 | 36 | 164 | 32 | `6.715 × 6.622 × 1.300 m` | 194,828 | `68 PART_INTERSECTION` |

The GLB dimensions use glTF axes. For the hand props, source Z-up becomes glTF/Unity `Y`; the cargo GLB dimension is the side-by-side two-variant validation kit rather than one canister. The ring source deliberately places the ring plane in source `XZ` and the ring axial depth in source `Y`, so glTFast presents it as a vertical station-ring segment in Unity `XY` with depth in Unity `Z`.

## `eva_tether_winch`

### Scale, orientation and production intent

The winch is scaled as a plausible gloved-hand/deck-mounted recovery tool rather than a miniature toy or a fixed industrial winch:

- mounting plate: `0.420 × 0.280 m`, `24 mm` thick;
- frame/spool height without the outgoing tether: approximately `0.303 m`;
- overall exported length including the rigid outgoing tether and carabiner: approximately `0.620 m` in source front/back `Y`;
- spool core radius `52 mm`, flange radius `90 mm`, cable radius `5.2 mm`;
- front is source `-Y`, matching the outgoing tether direction and the existing front-side convention.

The plate, rubber feet and four bolts support deck/bulkhead mounting. The yellow carry handle and compact frame also allow the asset to read as the hand-held unit in reference 07. No soft cable dynamics are claimed; the cable is deliberately represented as rigid drum winding plus a short rigid outgoing segment suitable for static display or later replacement by a dynamic cable.

### Construction breakdown

The master is parametric and separates pivot-ready mechanical groups:

- bolted mounting plate, rubber feet and recessed/fastened deck holes;
- left/right cheek plates, cross ties and separate cheek bolts;
- spool core, flanges, axle, bearing housings, bright caps and eight bearing bolts;
- a 181-point helical rigid cable winding on the drum, plus an orange end-marker wrap;
- paired rubber guide rollers with bright hubs inside a unioned side-plate/tie guide frame;
- 18-tooth ratchet gear, separate pawl and pawl pin;
- curved brake band, red pivoting brake lever, rubber grip and pivot pin;
- forged crank hub/arm, separate rotating knob shaft/grip and four rib rings;
- yellow carry-handle frame with rubber grip;
- control block with green/amber lenses and red reset button;
- raised `TW-07` serial text on a dark plate;
- tether-end swivel, faceted carabiner body, gate and yellow locking sleeve.

The spool, winding, ratchet wheel, brake lever, crank hub/arm, knob and carabiner hardware carry explicit pivots/groups. These are static, inspectable pivot hierarchies only; no rotation limits, cable payout constraint or ratchet kinematics are encoded.

### Visual correction loop

The regenerated Sculta preview at `build/sculta/eva_tether_winch.png` and the final Unity close-ups were personally inspected. The asset went through a real correction loop rather than passing unchanged on first construction:

- the first cheek-plate hole/bevel combination rolled back with a self-intersecting-surface invariant, so the cheek construction was reworked before validation could proceed;
- early strict output showed the serial plate/text colliding with the frame/cheek and the control block colliding with the left cheek; those deck details were repositioned/resized until those avoidable collisions disappeared;
- early output also had the cable winding volumetrically intersecting the spool core. The winding radius/path was corrected and the final explicit query is `CLEAR` with `1.4 mm` minimum distance;
- the carry-handle/frame relationship was cleaned up so the handle no longer intersects the brake lever or cheek plates; only the intentional handle grip/frame contact remains;
- the outgoing segment still threads between and bears against the paired guide rollers intentionally, with the orange marker placed on the visible outgoing run;
- the crank knob uses separate shaft/grip/ribs so the silhouette remains readable in the close-up rather than collapsing into a smooth cylinder.

Unity review exposed composition rather than additional mesh failures: several first cameras looked from the wrong side because glTFast inversion had to be accounted for explicitly. The final corrected screenshots resolve the ratchet/pawl/spool edge, crank/knob/guide rollers, outgoing tether/carabiner hardware, control lenses and `TW-07` marking. Those camera corrections are documented in `production/unity-validation-005.md`.

## `cargo_canister`

### Scale, variants and production intent

The master contains two independent floating-cargo variants side by side for validation:

| Variant | Shell size before external hardware | Visual/functional identity |
|---|---|---|
| medium | `0.480 × 0.340 × 0.320 m` | ochre shell, twin front latches, green status lens, raised `GF-731` stencil, top tether hardpoint, two side handles |
| small | `0.320 × 0.250 × 0.240 m` | ivory shell, central front latch, amber status lens, blank manifest plate, right-side handle, left-side tether hardpoint |

These dimensions are large enough to be grabbed by the recovery drone/tether and small enough to float through the docking/hull-breach space in references 02/07. The two variants are not rescaled copies: frame color/material balance, latch count, handle layout, hardpoint location, status color and markings differ.

### Construction breakdown

Both variants share a believable cargo-container construction language:

- beveled rigid shell cores with dark recessed panel backing;
- inset front/rear/side panels with individual panel screws;
- separate rubber lid-gasket strips on all four edges;
- raised external `X/Y/Z` reinforcement rails;
- eight dark corner protectors per canister;
- latch bases, angled levers, pivot pins and catches with independent pivots;
- bent tube side handles with rubber grips and mounting bosses;
- torus tether-hardpoint rings, plates, ears/pins/bolts as appropriate to each variant;
- status bezel/lens assemblies;
- raised or blank manifest/stencil plates.

The medium canister uses raised `GF-731` geometry rather than a texture. The measured clearance between the medium hardpoint ring and shell is `5 mm`; the ring is visibly attached through its ears/pin but not accidentally embedded in the shell.

### Visual correction loop

The regenerated preview at `build/sculta/cargo_canister.png` and the final Unity close-ups were personally inspected. The correction pass pushed the assets away from smooth featureless crates and also cleaned up structural lint:

- reinforcement rails and corner protectors project beyond the shell instead of being flush color strips;
- lid gaskets and recessed panels create a visible seam hierarchy;
- medium and small variants received different latch/handle/hardpoint arrangements rather than duplicated hardware;
- blank manifest plates and raised stencil/text provide scale cues without requiring decal support;
- the hardpoint hardware is separated into plate/ears/pin/ring so it reads as a drone/tether attachment point;
- paired medium handle grips, latch catches, latch pivots and small manifest frame lines were initially grouped as disconnected single shells; they were split/instanced into named repeated hardware, eliminating all `FLOATING_SHELL` warnings;
- the medium hardpoint ring was brought closer to its mounted position, reducing the measured ring-to-shell clearance from `11 mm` to the final `5 mm` while preserving a clear gap.

Unity review showed that the original small-hardpoint camera looked from the wrong side after the glTFast X conversion. The final corrected screenshot clearly resolves the small side ring and reinforced plate; the medium top hardpoint, twin latches and readable `GF-731` stencil are separately covered.

## `drone_workbench_kit`

### Scale, layout and production intent

The workbench kit is a dense but organized static prop group for reference 08. It is not a room or a full drone; it is the bench-scale layer that can surround the existing recovery-drone hero asset.

- bench footprint: `1.250 × 0.680 m`;
- worktop top surface: approximately `0.785 m` above the floor;
- overall height including articulated inspection lamp: approximately `1.121 m`;
- cutting mat: `0.680 × 0.420 m`, `6 mm` thick, with recessed grid grooves;
- small hardware ranges from approximately `2–10 mm`, matching close-up hand/working scale.

The layout keeps separate functional zones: parts tray at front-left, multimeter behind it, cutting mat/drone cradle in the center, hand tools at front-right, upgrade module in the cradle, mug at rear-left, binding posts/service cable on the rear lip, and inspection lamp clamped at rear-right.

### Construction breakdown

The kit includes:

- beveled bench top, three segmented yellow front-edge strips, rear lip, four legs, lower shelf, braces and top bolts;
- green cutting mat with recessed grid cuts rather than paper-thin floating line geometry;
- drone cradle rails, rubber pads and separate front/rear end stops;
- compartmented parts tray with loose screws, washers, bearing balls, copper springs, red O-rings and a finned heat sink;
- multimeter boot/face/screen/dial/pointer/buttons/input jacks, red/black probe handles, bright tips and short rigid test leads;
- ceramic mug with open shell cavity, handle, coffee surface and blue orbital mark;
- screwdriver with ribbed handle/shaft/tip;
- open-end wrench silhouette with dark size mark;
- pliers with pivot, separate handles, jaws and angled jaw tips;
- blue upgrade circuit board on a foam pad, connector teeth, chips, capacitors, cyan traces and raised `UPG` label;
- loose screws/washers/spring on the cutting mat;
- four binding posts with hex nuts, metal shafts and red/black caps;
- segmented rigid rear service cable with three formed clips;
- clamped articulated inspection lamp with vertical post, elbow, forward arm, shade and warm lens.

The lamp arm/head, pliers, multimeter dial and upgrade board have useful pivots/groups, but no constraints or animation are encoded. Wires and leads are deliberately short rigid hard-surface segments; no cloth/cable simulation is implied.

### Visual and lint correction loop

This asset went through a substantive structural correction loop, visible in the validation history and final source:

1. The first cutting-mat grid implementation used separate paper-thin strips and triggered `THIN_WALL`/`EXTREME_ASPECT` lint. The final mat uses recessed `cut()` grooves in the solid mat. Beveling is performed before the fine cuts because beveling after those cuts produced an open-surface error.
2. Multi-shell workbench braces were unioned; cradle end stops were split into named front/rear parts; probe tips and test leads were split/instanced as separate red/black parts. All `FLOATING_SHELL` warnings are gone.
3. Long front-edge and rear-cable pieces were segmented, removing the remaining extreme-aspect warnings while preserving the same visual language.
4. The multimeter dial pointer was corrected onto the dial face after inspection showed it displaced from the instrument.
5. The upgrade board intentionally compresses/seats into the foam pad; that contact remains as a purposeful intersection and is called out by the validation query.

The final Sculta preview at `build/sculta/drone_workbench_kit.png` and Unity contact sheet were personally inspected. The final Unity shots resolve the cutting-mat grid, tool silhouettes, multimeter/probes, tray contents, upgrade-board connector/components, binding posts and clipped rear cable. The first rear-services composition looked at the occluded back side of the lip; the final camera uses the inward-facing side where the posts and clips are actually mounted.

## `ghost_ring_exterior_segment`

### Scale, structure and production intent

The ring segment is a local construction kit for reference 01, not an entire ship and not a smooth decorative torus. It represents a `64°` annular sector with:

- inner radius `5.20 m`, outer radius `6.20 m`;
- nominal ring axial depth `0.92 m`;
- total exported envelope `6.715 × 6.622 × 1.300 m` including the spine interface;
- central spine core diameter `0.68 m` and length `1.30 m`;
- six main radial spokes, three front and three rear, at angles `-20°/0°/+20°`;
- front/rear zigzag truss tubes and inner attachment blocks.

The kit is intended to establish scale and construction language: panelized annular skin, real thickness, end caps, spokes/trusses, open interior bays, exterior pipes, lit/unlit windows, hatches and a spine interface. It can be duplicated/reshaped later, but this pass deliberately validates one detailed sector rather than a low-detail full ring.

### Construction breakdown

The master includes:

- curved sheet front solid/bay skin panels and rear skin panels, with separate rim/cut-edge materials;
- eight inner and eight outer rim panel segments, producing visible ring thickness;
- positive/negative end caps, three raised deck-layer strips per cap and four bright radial end ribs;
- three open front bays with dark backing panels, frame rings, interior deck grates, green service lights and warm interior window strips;
- central cylindrical spine core, box collar, two annular flange rings and sixteen flange bolts;
- six radial spokes, front/rear truss zigzags and three inner attachment blocks;
- three raised access hatches;
- red/copper/black exterior arc pipes with seven clamps;
- four inner-row lit windows, four outer-row lit windows and three dark windows with size variation;
- twenty-six front panel fasteners.

The open bays are important: they prevent the segment from reading as a smooth solid ring and provide the interior deck/bracing evidence requested by the reference breakdown.

### Visual and structural correction loop

The ring required several correction passes:

1. Beveling a curved bay panel after cutting the opening produced the expected open-surface error. The final panels keep the cut construction and use material separation/rim faces rather than relying on an impossible post-cut bevel.
2. The first richer detail pass placed hatches/windows/fasteners too densely; several access hatches overlapped pipes, windows or panel fasteners, and warm bay windows intersected deck grates. Those details were repositioned/reduced, dropping the instance count from 122 to 115 and the intersection count from 65 to 44 in the pre-endcap-refinement version.
3. Thin-wall warnings on the exterior service pipes were eliminated by thickening the pipe sections.
4. GLB inspection initially found duplicate `lit_window_warm` material objects. The window prototypes were unified so the final GLB has no duplicate material names.
5. The first Unity endcap close-up exposed a large nearly blank cap surface. A final source refinement added three raised deck-layer strips per end cap plus bright radial ribs. This raised the intentional intersection count from 44 to 68 but materially improved the close-up: the cap now reads as layered interior deck/structure rather than unfinished flat sealing geometry.

The regenerated preview at `build/sculta/ghost_ring_exterior_segment.png` and final Unity contact sheet were personally inspected. The final evidence resolves the open bay/grate/lighting, spine flange/bolt circle, pipe/window/hatch panel context and layered endcap. The ring remains darker and simpler than the full cinematic reference because it is a local hard-surface construction kit, not a complete ship assembly with final Unity wear/lighting.

## PART_INTERSECTION interpretation

The remaining intersections are intentional mechanical seating, layered construction or pivot-preserving contact. They are not hidden mesh failures, and all parts remain watertight/non-manifold-free. The counts below use broad name-family grouping; exact pairs are in the strict logs.

### `eva_tether_winch` — 54

- `12` crank-family contacts: coaxial crank hub/arm/knob shaft/grip/rib seating, preserved as separate pivotable pieces;
- mounting/cheek/bearing/spool/flange/ratchet contacts: bolts, bearing caps, axle, spool flanges and ratchet hardware intentionally pass into or seat against their housings/plates;
- carabiner/tether contacts: closed gate, locking sleeve, swivel and body overlap at mechanical joints;
- guide/tether contacts: the cable is intended to bear against guide rollers;
- brake/handle/frame contacts: lever/grip/pin, handle frame/grip and structural ties seat into one another.

No unintended intersection between the cable winding and spool core remains; the explicit clearance query is `CLEAR` at `1.4 mm`.

### `cargo_canister` — 159

The high count is dominated by the external protective cage and layered panel construction:

- `48` corner-protector/frame-rail contacts and `16` corner-protector/shell contacts: protective caps intentionally overlap the rail/shell corners;
- `24` frame-rail/shell contacts: rails are surface-mounted to the shell;
- panel screws, recessed panel backing, gasket strips, manifest/stencil plates and latch plates intentionally penetrate/seat into the panel/shell layers;
- handles, latch levers/pivots/catches, hardpoint ears/pins/rings/bolts and status bezels are independent hardware pieces seated into their mounts.

These are compression/seating relationships appropriate for a rigid container. The explicit medium hardpoint-to-shell clearance query is `CLEAR` at `5 mm`, so the visible tether ring itself is not accidentally embedded in the shell.

### `drone_workbench_kit` — 90

- `23` upgrade-module contacts: connector teeth, chips, capacitors, traces, board and foam pad are seated electronic assembly layers;
- workbench/frame/mat/tray contacts: edge strips, bolts, mat/tray and cradle parts rest on or fasten into the bench;
- loose screws are shaft-plus-head assemblies, so their heads intentionally intersect their shafts;
- pliers handles/jaws/tips overlap around the shared pivot as pivot-ready hardware;
- probe handles, tips and rigid leads meet at their ends;
- binding-post shafts/hexes/caps penetrate the rear lip as mounted hardware;
- lamp post/elbow/arm/head joints interpenetrate as mechanical seats.

The `upgrade_board`/`upgrade_foam_pad` query reports `INTERSECTING` intentionally: the board is pressed into the foam pad rather than hovering above it. This is static seating, not accidental duplication.

### `ghost_ring_exterior_segment` — 68

- `16` flange-bolt/flange contacts: bolts pass through the annular spine flanges;
- `12` rim-panel/spoke/attachment contacts: spokes and attachment blocks are structurally embedded in the rim;
- `24` endcap deck/rib contacts: the final raised deck layers and radial ribs intentionally overlap the thin end-cap sheets so they project on both faces;
- `7` pipe-clamp/pipe contacts: clamps close around the exterior pipes;
- `5` truss/spoke contacts: welded truss-to-spoke joints;
- `3` bay-frame/skin-panel contacts: frames are inset through cut bay openings;
- `1` collar/spine contact: center collar is fitted around the spine core.

The spoke-to-inner-black-pipe clearance query remains `CLEAR` at approximately `0.205 m`, confirming that the visible service pipe is not accidentally passing through the central spoke.

## Bevel-clamp warnings

Strict evaluation also reports non-fatal bevel-width clamping warnings. These do not create open surfaces or watertight/non-manifold failures; they mean requested edge rolls were reduced to fit thin local geometry:

- winch: mounting plate, both cheek plates and guide side plates;
- cargo: medium/small recessed panels and stencil/manifest plates;
- workbench: cutting mat, parts-tray base/frame, multimeter face and upgrade foam pad;
- ring: access hatch prototype.

The most severe is `parts_tray_frame`, whose requested `2.5 mm` bevel clamps effectively to zero because the thin compartment ribs have no room for a rolled edge. That is an accepted sharp stamped-metal edge. All fatal bevel-after-cut open-surface errors encountered during the workbench/ring iterations were structurally fixed by reordering, removing or replacing the problematic bevels.

## Unity closure

The final rendered Unity validation pass is documented separately in `production/unity-validation-005.md`. In short: all 25 current GLBs import successfully, 34 scenes complete without scene errors, 139 screenshots are rendered, and the four new assets receive overview plus targeted close-up evidence. Personal screenshot inspection caused several camera-direction/target corrections and one real ring-endcap geometry refinement; the final shot set is readable.

## Remaining asset gaps

- The winch cable is rigid display geometry. A production tether scene still needs a dynamic or hand-authored sagging cable variant outside Sculta.
- Cargo canisters are static props; no latch-open interiors, cargo contents, collision meshes or grab constraints are included.
- The workbench kit does not include the drone itself, hands, cloth, realistic loose-wire dynamics or final Unity wear/decals.
- The ring is a detailed local segment/kit, not a continuous full ring or integrated GF-731 hull. Exterior tanks, dense interior city/deck layers, full attachment-spine continuity and final cinematic surface wear remain future work.
- Cockpit console/canopy-frame static modules remain the strongest next-round asset-breadth candidate.
