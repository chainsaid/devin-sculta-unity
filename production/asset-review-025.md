# Asset review 025 — reference-02 cockpit console/canopy and canopy service kit

Date: 2026-12-23
Validation command: `tools/validate_sculta_assets.sh`
GLB inspection command: `python3 tools/inspect_sculta_glb.py build/sculta/cockpit_console_canopy.glb build/sculta/cockpit_canopy_service_kit.glb`

## Scope and validation result

This pass closes the largest remaining static reference-02 gap: the seated cockpit console and angular canopy frame. It adds one hero cockpit master plus one compact companion maintenance prop:

- `assets/sculta/cockpit_console_canopy.sculta` — reference-02 cockpit tub, dense console, dual control columns, HUD hardware and segmented canopy/glazing master;
- `assets/sculta/cockpit_canopy_service_kit.sculta` — small open hard-case service kit containing a spare canopy seal, organized fasteners, warning placard and rigid seal-seat tool.

All **27** current Sculta sources pass the complete strict batch. Every part in the two new masters reports `WT=ok` and `NM=0`. There are no remaining `FLOATING_SHELL`, `THIN_WALL` or `EXTREME_ASPECT` lint classes in these assets. The only lint class is `PART_INTERSECTION`, analyzed by family below. Both GLBs parse cleanly and have no duplicate material names.

| Asset | Sculta parts | Instances | GLB nodes | Mesh nodes | Mesh definitions | Primitives | Materials | GLB size X × Y × Z | GLB bytes | Final lint |
|---|---:|---:|---:|---:|---:|---:|---:|---|---:|---:|
| `cockpit_console_canopy` | 96 | 242 | 430 | 338 | 132 | 350 | 71 | `1.512 × 1.750 × 1.560 m` | 586,392 | `327 PART_INTERSECTION` |
| `cockpit_canopy_service_kit` | 36 | 51 | 108 | 87 | 50 | 87 | 26 | `0.540 × 0.251 × 0.441 m` | 296,792 | `102 PART_INTERSECTION` |

The GLB dimensions use glTF axes. In the source files the cockpit is metric and Z-up: nose/front is source `-Y`, the pilot sits at source `+Y`, and source `Z` becomes glTF/Unity `Y`. The cockpit GLB depth/height ordering therefore differs from the source footprint ordering, but the exact vertex-bound Unity check passes.

## `cockpit_console_canopy`

### Scale, orientation and production intent

The cockpit is dimensioned as a seated first-person module rather than a miniature control panel:

- floor pan: `1.420 × 1.560 m`, `55 mm` thick, with the deterministic section at `z=0.105` reporting area `2.2148 m²`, perimeter `5.9262 m` and source XY extent `[-0.710,-0.950]..[0.710,0.610]`;
- canopy sill height: approximately `0.96–1.01 m`;
- front canopy roof/high hoop: approximately `1.78–1.83 m`;
- pilot eye reference used during layout: approximately `1.28 m`;
- control-column pivots: approximately `(±0.365,0.120,0.310)` in source coordinates;
- control-grip length: `118 mm`, directly inside the requested `0.11–0.13 m` palm-width hand-scale band;
- canopy glass thickness: `9–10 mm`; rubber seal radii are approximately `9–10.5 mm` rather than painted lines.

The asset is intentionally a static cockpit module/hero prop. It does not include hands, a pilot body, a seat cushion, gameplay collision, control laws, canopy opening kinematics, flexible hoses or projected HUD graphics. Pivot/group metadata on control columns, rotary knobs and the HUD combiner is a hierarchy affordance only.

### Construction breakdown

The master is parametric, snake_case and separated into inspectable hard-surface families:

- structural cockpit floor pan, center floor tunnel, side rails and rear seat-mount crossmember;
- thick left/right tub sidewalls, front nose coaming and upper cap so the canopy does not float above an open frame;
- six instanced sidewall stiffeners, lower stringers, manufactured exterior seam rails, two service doors and separate sidewall/coaming/service-door fasteners;
- sloped lower-console shell and center pedestal skin, with a true underside access panel, side access panels and independent screws;
- left/right side-console decks with edge rails, screws, dark/amber buttons and four toggle base/lever pairs;
- wrapped main instrument-panel shell with center/left/right layered plates and twelve slotted panel screws;
- physical central display bezel, dark glass plate and four corner screws, deliberately blank rather than a texture cheat;
- glareshield slab, separate dust lip and five visible fasteners;
- dense cockpit controls: eight main toggle base/lever pairs, two red safety guards, eight left/right dark buttons, six amber buttons, seven green buttons, ten indicator bezels, five green and five amber lenses, three pivot-ready rotary knobs, thirteen blank physical label plates, raised `DOCK` and `GF-731` hard-surface text;
- dual control columns with bolted bases, rubber boots, curved shafts, palm-width grips, molded ribs, top triggers and side hat switches;
- physical HUD combiner: transparent green-tinted glass sheet, lower frame, side rails, hinge shaft, support struts, projector housing, lens and shroud, with no projected symbology or cheat decal;
- angular hexagonal canopy frame: three front crossbeams, two-segment A-pillars, side lower/upper rails, rear pillars/crossbeams and roof spine;
- ten cast corner joint blocks and twenty-two separate canopy fasteners across front, side and roof-spine families;
- separate thick glazing sheets for lower front, upper front, left/right side and split roof panes, using transparent/transmissive identification materials plus separate rim material;
- closed rubber seal loops following every glass boundary;
- four amber roof lamp housings/lenses;
- rigid black/red service cables, copper service pipe, six formed clamps, connector block and colored connector inserts;
- a small physical canopy service placard with red key stripe.

The 242 instances are dominated by real repeated hardware: canopy joints/bolts/lamps, control fasteners/grip ribs, panel screws, buttons, indicator lenses/bezels, toggle parts, side-deck controls, sidewall stiffeners/bolts, exterior seams and access screws.

### Deterministic validation evidence

The source contains explicit queries in addition to the strict watertight/non-manifold checks:

- `section(cockpit_floor_pan, z=0.105)`: one loop, area `2.2148`, perimeter `5.9262`, source XY extent `[-0.710,-0.950]..[0.710,0.610]`, size `[1.420,1.560]`;
- `clearance(left_column_shaft, center_pedestal_skin)`: `CLEAR min_dist=0.1112`;
- `clearance(hud_combiner_glass, display_bezel)`: `CLEAR min_dist=0.0889`.

These are not cosmetic claims: the control shaft is not accidentally embedded in the pedestal, and the transparent combiner is physically separated from the display bezel.

### Visual and structural correction loop

The asset went through multiple substantive correction passes rather than passing unchanged on its first construction:

1. The first canopy-seal implementation hit a hard `tube()` self-intersection around the upper front seal path. The front hoop was redesigned into separate lower/mid/upper frame zones, with glass sheets and seal loops following non-self-intersecting boundaries.
2. An early monolithic sidewall stiffener family produced a floating-shell warning. It was restructured as six instanced stiffeners with explicit bolts/stringers; the final batch has no `FLOATING_SHELL` warnings.
3. Long exterior seam strips were segmented, removing the intermediate extreme-aspect warnings while preserving manufactured panel breaks.
4. Text orientation was checked in rendered previews and corrected so the raised `DOCK`/`GF-731` markings face the pilot without relying on a projected decal.
5. First Unity inspection showed that the underside access panel had accidentally been built as a vertical hanging plate. It was corrected into a real thin horizontal/sloped underside panel, and its screws were changed to the matching Z-axis orientation.
6. First canopy close-up inspection showed no visible joint fastener because the “front-facing” bolts were actually seated on the rear/interior side of the corner blocks. The bolts were moved onto the true exterior/front faces; the final macro resolves a bright fastener in the cast joint.
7. Console/controls cameras were lowered and narrowed after the first renders put the lower canopy crossbeam across the densest control rows. The final shots keep the frame visible as context without hiding the switches.
8. The first low service-routing camera dropped below the validation floor and was mostly occluded. It was replaced by a pilot-side service-connector shot targeting the access panel/connector family, with cable tails visible in context.

The regenerated Sculta preview at `build/sculta/cockpit_console_canopy.png` and final Unity contact sheet were personally inspected. The final evidence resolves the transparent canopy, dense physical controls, dual columns, HUD hardware, exterior frame fastener, rubber seal/glass edge relationship and underside service layer.

## `cockpit_canopy_service_kit`

### Scale, layout and production intent

The companion prop is a hand-carried hard case rather than a second cockpit system:

- nominal case tray: `0.520 × 0.360 m`;
- open-case height including vertical lid: approximately `0.251 m`;
- exported depth including the now-exposed rear hinge line: `0.441 m` in glTF `Z`;
- foam insert: `0.458 × 0.292 m`, `24 mm` thick;
- spare seal coil outer diameter: approximately `130 mm`, tube radius `5.2 mm`;
- small fasteners and washers are millimetre-scale separate hardware.

It supplies the maintenance objects implied by the canopy master without diverting time from the cockpit itself. The brief allowed cloth only if simple; this pass deliberately uses no cloth. The soft-good role is replaced by a rigid seal-seat scraper/squeegee tool.

### Construction breakdown

The kit includes:

- polymer case floor, four wall strips, four molded corner bumpers and four rubber feet;
- vertical open lid with separate inner panel and four reinforcement ribs;
- three exposed hinge barrels, four bright pin segments and two end caps; lid/placard pieces share the static hinge pivot point but encode no motion constraint;
- two front latch bodies, pull tabs and cross pins;
- rigid U-shaped carry handle and two mounting feet;
- foam insert with molded retainers/dividers;
- continuous flat-spiral spare canopy seal with two yellow end caps;
- compartmented fastener tray containing eight spare canopy bolts, eight washers and two small cast corner-joint blocks;
- yellow hard seal-seat scraper with grip ribs, bright blade and dark cutting/seating edge;
- interior warning placard with red key stripe and raised `CANOPY`/`SEAL KIT` text;
- exterior identity plate with raised `GF-731` text;
- floor screws and lid rivets.

### Deterministic validation evidence

- `section(case_floor, z=0.030)`: one loop, area `0.1700`, perimeter `1.6800`, extent `[-0.250,-0.170]..[0.250,0.170]`;
- `clearance(spare_seal_coil, fastener_tray_base)`: `CLEAR min_dist=0.1122`;
- `clearance(seal_scraper_blade, spare_seal_coil)`: `CLEAR min_dist=0.0612`.

The coil is continuous and does not self-intersect in the final strict evaluation. It also remains clearly separated from the fastener tray and scraper blade; contact is limited to intentional storage/foam seating.

### Visual and structural correction loop

1. An early integrated coil path produced a hard `tube()` self-intersection. The final spiral point spacing and radius produce a continuous watertight tube.
2. The first rendered coil was too tightly packed and read as one thick torus. Its radial turn spacing and outer radius were increased, making the spiral readable in Unity while staying inside the foam retainer.
3. The exterior `GF-731` text initially extended beyond its plate. It was recentered; the final close-up reads on the plate.
4. The first rear close-up showed almost no hinge hardware because the barrels/pins were hidden behind the open lid/rear wall and used nearly the same black value as the shell. The hinge line, pivot metadata, barrels, pin segments and caps were moved onto the exposed rear seam and the barrel material was lifted to a lighter blackened-metal value. The final macro clearly resolves alternating barrels and bright pin segments.
5. The first latch/hinge cameras framed the whole case and failed as macros. Their keyword sets were narrowed to one latch/handle mount and the center hinge family respectively.

The regenerated Sculta preview at `build/sculta/cockpit_canopy_service_kit.png` and final Unity contact sheet were personally inspected. The final evidence resolves the spiral seal, scraper, tray compartments/contents, warning text, latch hardware and hinge pin/barrels.

## PART_INTERSECTION interpretation

The remaining intersections are intentional mechanical seating, compression, socketed construction or pivot-preserving contact. They are not open meshes, duplicate shells or watertight/non-manifold failures. Broad name-family grouping is used here; exact pairs are in the strict logs.

### `cockpit_console_canopy` — 327

| Broad family | Count | Interpretation |
|---|---:|---|
| canopy frame/glass/seal/coaming | 139 | Cast corner joints socket over beam ends; rubber seals compress into frame/glass boundaries; bolts pass into joint/frame hardware; pillars/crossbeams meet at manufactured joints; placard/coaming layers seat into the sill. |
| console controls/panels/HUD | 77 | Toggle levers pass through bases, indicator lenses sit in bezels, buttons seat through panel plates, panel screws penetrate layered shells, display/HUD support hardware overlaps its mounts and label/text plates mount onto panels. |
| tub/floor/sidewall | 63 | Sidewall stiffeners/stringers/seams/service doors and their bolts fasten into the tub; floor fasteners pass into the floor tunnel/crossmember. These are structural mounted layers. |
| control columns/grips | 36 | Column bolts penetrate bases/boots, boots seat over shafts, rubber ribs sit around grips, triggers/hat switches mount into handgrips and shafts pass through the console shell. Pivot hierarchies are deliberately preserved as separate parts. |
| service/access | 12 | Cable clamps close around rigid cable/pipe segments, connector inserts seat in the connector block, access/service doors overlap their wall panels and the canopy service placard carries its red key stripe. |

The explicit column/pedestal and HUD/display clearance queries remain `CLEAR`, so the most important non-contact relationships are not hidden inside this lint count.

### `cockpit_canopy_service_kit` — 102

| Broad family | Count | Interpretation |
|---|---:|---|
| molded case shell/corner construction | 25 | Tray wall strips, corner bumpers, rubber feet, floor and lid/rear-wall shell pieces overlap as molded case construction. |
| hinge pin/barrel seating | 20 | Bright pin segments intentionally pass through hinge barrels; exposed hinge pieces penetrate the lid/rear wall at the pinned seam; end caps seat into the pin line. |
| lid reinforcement layering | 18 | Inner lid panel, reinforcement ribs and rivets overlap as fastened sheet/rib construction. |
| organized contents/tray/tool seating | 14 | Foam tray/dividers, spare seal end caps, scraper blade/handle/edge and compartment rails seat into one another or into the foam organizer. |
| latch/handle clamping | 12 | Latch bodies, pull tabs, cross pins, handle mounts and grip overlap as clamped hardware. |
| foam insert/retainer compression | 12 | Foam insert, molded retainers, floor screws and adjacent bumper/foam boundaries intentionally compress. |
| placard/label mounting | 1 | The red key stripe is physically embedded in the warning placard face. |

No fatal bevel, open-surface, thin-wall, floating-shell or extreme-aspect class remains in either final log.

## Unity closure

The final rendered Unity validation pass is documented separately in `production/unity-validation-006.md`. In short: all 27 current GLBs import successfully, 36 scenes complete without scene errors, 151 screenshots are rendered, and the cockpit receives overview plus console/canopy/controls/HUD/service close-up evidence while the service kit receives overview plus contents/placard/latch/hinge evidence. Personal screenshot inspection caused real source corrections to the access panel, canopy fasteners, service-kit coil, identity label and hinge hardware; the final shot set is readable.

## Reference-02 coverage

Covered substantially:

- angular/hexagonal canopy silhouette with thick segmented frame members;
- separate transparent glazing sheets, rim material and rubber sealing logic;
- visible corner joints and fasteners;
- dense layered cockpit console with physical switches, guarded toggles, buttons, knobs, indicator lamps, screws and labels;
- dual hand-scale control columns with independent pivot-ready hierarchy;
- physical HUD combiner/projector hardware without fake HUD graphics;
- glareshield/dust lip, underside/access panels and rigid service routing;
- cockpit-scale depth layers suitable for a seated first-person camera.

Still not covered by this static pass:

- gloved hands/pilot body, seat upholstery and harness;
- functioning HUD symbology or green projected display graphics;
- final scratched/oily/dusted cockpit material treatment, peeling decals and wear masks;
- canopy opening mechanism, control-column kinematics, switch animation, gameplay interaction or collision;
- integration into the GF-731 nose/hull exterior and the full docking approach scene.

## Remaining asset gaps

- The cockpit tub sidewalls are intentionally structural and somewhat boxy; a future integration pass can shape them into a specific nose/hull bulkhead rather than weakening this standalone module.
- Blank label plates are deliberate downstream decal carriers; only `DOCK` and `GF-731` are hard-surface text in this pass.
- Service cables are rigid hard-surface segments. Flexible hose sag, cloth and cable dynamics remain outside Sculta static masters.
- The service kit is a static open-case prop. Its lid/latches are pivot-ready hierarchy pieces only; no open/close constraint set is encoded.
- The next largest reference-02 scene work is contextual rather than another isolated prop: cockpit-to-hull integration, final Unity material wear/lighting and optional HUD graphics as a downstream shader/projection treatment.
