# Asset review 027 — reference-02 cockpit crew, console density, and tunnel-depth masters

- Date: 2026-12-23
- Authoritative sources:
  - `assets/sculta/pilot_station_crew.sculta`
  - `assets/sculta/cockpit_console_canopy.sculta`
  - `assets/sculta/docking_tunnel_service_dressing.sculta`
  - `assets/sculta/docking_gate_downstream_bay.sculta`
- Generated review artifacts: ignored `build/sculta/*.glb`, `build/sculta/*.png`, `build/sculta/*.log`
- Unity validation counterpart: `production/unity-validation-008.md`

## Scope

This is the second-phase reference-02 geometry round. It attacks the two largest remaining structural deficits rather than adding an unrelated prop:

1. the cockpit foreground now contains a physically modeled pilot station: seat, harness, faceted pressure-suit arms, segmented armored gloves and direct control-column contact;
2. the docking tunnel now contains repeating manufactured interior depth: lower walkway, process pipes, cable tray, upper duct, work lights, patch/inspection damage, and an illuminated downstream service bay beyond the far gate.

The existing cockpit console/canopy master was also densified and revised so the controls, display and foreground contact points support the new crew geometry. The result is still validation-grade rather than final cinematic art, but the foreground and tunnel no longer depend on empty console surfaces or a uniformly glowing chrome tube.

## Strict validation status

After the final `.sculta` edits, `tools/validate_sculta_assets.sh` completed with exit status `0` for all **33** masters. Every part in the four reviewed assets remains `WT=ok` and `NM=0`.

| Asset | Sculta strict result | Parts | Instances | Generated GLB size | GLB nodes / mesh nodes | Unique meshes / primitives | Materials |
|---|---:|---:|---:|---:|---:|---:|---:|
| `pilot_station_crew` | pass | 45 | 122 | 285,184 bytes | 225 / 167 | 57 / 167 | 31 |
| `cockpit_console_canopy` | pass | 118 | 281 | 906,432 bytes | 500 / 399 | 162 / 411 | 77 |
| `docking_tunnel_service_dressing` | pass | 29 | 85 | 168,584 bytes | 143 / 114 | 50 / 114 | 35 |
| `docking_gate_downstream_bay` | pass | 24 | 183 | 164,456 bytes | 233 / 207 | 49 / 207 | 32 |

Unity copy/import, winding, material-slot and axis-size evidence is in `production/unity-validation-008.md`; all four assets imported with zero missing materials/shaders/scripts, zero material-slot mismatches, zero axis-size warnings and zero mixed/inverted winding classifications.

Measured Unity/glTF sizes:

| Asset | X × Y × Z size | Interpretation |
|---|---|---|
| `pilot_station_crew` | `1.233 × 1.009 × 0.792 m` | seat width/height plus raised arms and tightened curled gloves |
| `cockpit_console_canopy` | `1.512 × 1.751 × 1.878 m` | complete console/canopy volume including roof glazing and forward console |
| `docking_tunnel_service_dressing` | `4.462 × 4.477 × 0.875 m` | one circular tunnel-sector dressing set including upper/lower service projection |
| `docking_gate_downstream_bay` | `1.435 × 2.177 × 2.718 m` | compact illuminated bay extending behind the far-end transfer gate |

## `pilot_station_crew` construction

The pilot-station master is a static hard-surface/polyhedral approximation of the foreground crew presence. It does not attempt organic skin or cloth simulation.

### Seat and harness

- rectangular pedestal, front/rear crossmembers and side rails;
- separate seat-pan shell and cushion;
- taller seat-back frame and cushion with a separate headrest pad;
- physical cushion seam strips and frame fasteners;
- four-point harness webbing represented as separate black/dark straps;
- shoulder adjusters, lap hardware, central buckle and red release button;
- harness rivets anchoring the straps to the seat structure.

Useful deterministic evidence:

- `section(seat_pan_shell, z=0.345)`: one loop, area `0.2788`, XY extent `[-0.280,0.360]..[0.280,0.860]`;
- `clearance(left_palm_shell, seat_pan_cushion)`: `CLEAR min_dist=0.3637`, confirming the raised hands are not accidentally embedded in the seat cushion.

### Pressure-suit arms

- faceted tapered upper-arm and forearm suit sweeps;
- dark elbow pads and separate fabric-fold rings;
- overlapping ivory forearm armor shells rather than a single smooth tube;
- orange pressure-suit identity bands;
- paired blue wrist pressure rings;
- wrist articulation blocks and a small cyan validation-only suit-status lens.

The armor shells intentionally overlap the soft suit and fabric-fold rings. This is modeled construction layering, not a boolean failure.

### Armored gloves and control interaction

The gloves are deliberately segmented rather than mitten silhouettes:

- fabric palm cores and darker rubber inner palm pads;
- three dorsal armor plates per hand with separate bright rivets;
- four separate curled finger tubes per hand;
- dark spherical flexible joints along the finger bends;
- small ivory armor scales over the finger segments;
- rubber fingertip caps;
- separate thumb tubes, thumb joints, armor scales and tip pads;
- faceted gauntlet cuffs bridging the blue wrist rings into the palms.

The final revision tightened the finger centerlines around the cockpit's raised `54 mm` diameter control grips and raised the crew placement in the reference composition. In the final same-angle Unity diagnostic, the left grip vertical world interval is approximately `0.9367..1.0633 m`; the matched left-glove parts span `0.946..1.0535 m`. Their forward/back intervals also overlap, so the gloves visibly wrap the controls instead of floating below them.

Useful deterministic evidence:

- `clearance(left_middle_finger, right_middle_finger)`: `CLEAR min_dist=0.6344`, confirming the two hands remain separate;
- the glove-finger source bboxes are approximately `0.07 × 0.08 × 0.04 m`, large enough to remain readable at the seated camera distance.

Candid limitation: the gloves remain a hard-surface validation approximation. Finger proportions are chunky, the thumb/palm construction is schematic, and there is no soft-tissue deformation or true grip skin friction. This is a successful geometry pass for foreground readability, not a final character/animation asset.

### Pilot-station lint disposition

Strict watertight/manifold validation passes. The final critique output contains:

- `PART_INTERSECTION`: **446** records. These are concentrated in deliberate or accepted construction-contact families:
  - seat cushions bedded into seat shells/frames and frame bolts penetrating the members they clamp;
  - harness straps seated into adjusters, buckles and cushion/frame anchor points;
  - fabric-fold rings, orange identity bands and blue wrist rings compressed around faceted suit/arm sweeps;
  - overlapping forearm armor plates over the soft underlayer;
  - finger tubes entering flexible joint shells, armor scales, palm shells, gauntlet cuffs and fingertip pads;
  - dorsal armor plates and rivets seated into the glove backs.

  The glove intersections are intentionally left as layered construction because there is no production boolean union requirement and the separate shells must read as manufactured overlapping armor/fabric. They are not coplanar texture cheats and do not affect watertight/manifold status. The count increased after the finger curl was tightened; that tradeoff was accepted because visually disconnected fingers were a worse production defect.
- `GRAZING_GAP`: **2** records, both approximately `0.00001 m` between dorsal armor plates and rivets. These are very tight slip-fit/crevice spacing at small scale and are not visible as missing geometry in the inspected closeups.
- Three nonfatal bevel-clamp evaluator warnings remain on `seat_pan_cushion`, `seat_back_cushion` and `headrest_pad`. The bevel widths were automatically clamped to fit narrow cushion edges; the resulting parts are still watertight and manifold-clean.

## `cockpit_console_canopy` second-phase revisions

The existing cockpit master was extended rather than replaced. Important second-phase changes include:

- denser center console labeling and switch infrastructure;
- additional button/switch fasteners, bezels and micro-label geometry;
- a more legible central screen frame and validation-only green geometric symbology;
- denser control-column boots, shafts, raised cylindrical grips, rib rings and trigger hardware;
- underside service connector blocks, red/black inserts, cable tails and pipe routing;
- canopy roof/side glazing and frame alignment refinement after the roof-spine/seal revision;
- physical HUD projector/combiner hardware, while the full HUD symbology remains explicitly validation-only geometric/emissive material rather than a final shader.

Useful deterministic evidence:

- `section(cockpit_floor_pan, z=0.105)`: one loop, area `2.2148`, XY extent `[-0.710,-0.950]..[0.710,0.610]`;
- `clearance(left_column_shaft, center_pedestal_skin)`: `CLEAR min_dist=0.1178`;
- `clearance(hud_combiner_glass, display_bezel)`: `CLEAR min_dist=0.0889`.

### Cockpit lint disposition

Strict validation passes with **372** `PART_INTERSECTION` records and **4** `GRAZING_GAP` records.

The intersection records are dominated by intentional hard-surface construction:

- console panels, ribs, sidwall stiffeners and fasteners layered together;
- switch bases and levers intersecting at their mechanical pivots;
- display bezels, screen glass, symbology bars/text and screw hardware seated into the panel;
- control-column boots, shafts, grips, rib rings and trigger hardware layered around the control axes;
- canopy frames, cast corner joints, glazing, rubber seals and fasteners compressed together;
- underside cables/pipes entering clamps, connector blocks and service panels.

The four grazing gaps are canopy roof/side seal and corner-joint micro-gaps in the `0.00011–0.00027 m` range. They are extremely small manufacturing-crevice/spacing artifacts after the roof alignment pass. They are documented rather than hidden; they are not large enough to read as missing canopy material in the final composition.

## `docking_tunnel_service_dressing` construction

This new repeating tunnel-dressing set is designed to attach to a host `docking_tunnel_midsection` rather than float as random clutter.

Major construction families:

- bolted lower service walkway deck with separate long grate bars, crossbars, edge rails, radial support struts and feet;
- yellow/black edge striping as physical geometry/material separation, not a texture;
- red, copper and black process services routed along the lower-right liner;
- pipe couplers, clamp blocks, support feet and a small valve body/stem/wheel;
- upper open cable tray with separate red, blue, copper and black wire runs;
- tray side rails, clamps, hangers and a rigid diagnostic cable drop;
- segmented rectangular upper service duct with sheet seams and individual fasteners;
- hooded work lights with separate warm emissive lenses and protective cage bars;
- uneven patch plates, an open inspection pocket, visible cable tails and a displaced cover;
- varied mounting orientation around the circular tunnel sector so the repetition is less mechanically regular.

Useful deterministic evidence:

- `section(walkway_deck, z=-1.700)`: one loop, area `0.0577`, XY extent `[-1.374,-0.430]..[-1.306,0.430]`;
- `clearance(process_pipe_red, process_pipe_copper)`: `CLEAR min_dist=0.0736`;
- `clearance(tray_cable_black, tray_cable_red)`: `CLEAR min_dist=0.0220`.

### Service-dressing lint disposition

Strict validation passes with:

- `PART_INTERSECTION`: **107** records. The principal families are grate bars crossing/seating into rails and support struts, support feet meeting struts, lamp cages penetrating housings, lenses socketed into housings, pipe clamps wrapping service lines, duct seams/fasteners seated into duct sheets, and patch/inspection hardware overlapping liner-mounted plates.
- `EXTREME_ASPECT`: **1** record on the long yellow floor-ramp edge strip. Its length-to-thickness ratio is inherent to a continuous manufactured edge strip; splitting it only to satisfy the linter would harm the visual continuous-guide read.

There are no floating-shell, thin-wall or grazing-gap warnings in this asset.

## `docking_gate_downstream_bay` construction

This compact bay adds real depth behind the far gate instead of a black termination plane.

Major construction families:

- rear floor grate/frame and dark underfloor volume;
- left/right wall liner panels, vertical ribs and cross braces;
- far hatch leaf with inner plate, window frame/glass, hinge barrels and caution blocks;
- repeated green/amber status lenses in metal bezels;
- left machine cabinet and cover;
- right accumulator body/top and local pipe connection;
- long red/copper process pipes and black cable runs;
- overhead cable tray with red/copper/black wires;
- warm edge/status lighting that supplies the distant orange depth cue in the seated composition.

Useful deterministic evidence:

- `section(far_hatch_leaf, z=0.000)`: one loop, area `0.0644`, XY extent `[-0.360,3.145]..[0.360,3.235]`;
- `clearance(left_red_pipe, left_copper_pipe)`: `CLEAR min_dist=0.1140`;
- `clearance(floor_grate_frame, left_red_pipe)`: `CLEAR min_dist=1.3585`.

### Downstream-bay lint disposition

Strict validation passes with:

- `PART_INTERSECTION`: **301** records. These are dense but intentional contacts: hatch plates/window/frame layers, hinge barrels seated into leaves, status lenses socketed into bezels, pipes entering clamps/cabinets/accumulators, cable-tray wires seated into tray clamps, wall ribs meeting liner panels, and edge-light/caution blocks mounted into the hatch/frame.
- `FLOATING_SHELL`: **1** record on the grouped floor-grate frame prototype, which contains multiple disconnected frame shells in one reusable part. The shells are intentionally instanced as a group; they are not accidental debris.
- `EXTREME_ASPECT`: **11** records. These are continuous pipes, cables, edge lights and long frame strips whose aspect ratios are inherent to the service-bay design.
- `THIN_WALL`: **3** records. These are thin sheet/edge-light/service elements rather than the primary pressure/bay structure.

No grazing-gap warnings remain in the downstream bay.

## Production-integration consequences

The reference-02 seated composition now uses these assets as physical scene geometry:

- pilot gloves/forearms occupy the lower foreground and wrap both raised control grips;
- the console screen, buttons, labels and control hardware form a denser foreground layer;
- tunnel service dressing is instanced down multiple modules instead of relying on uniform liner repetition;
- the downstream bay is visible through the far gate as a warm recessed target;
- exterior cargo/ring placement and validation-only lighting/material tuning were adjusted in Unity, but those scene-only settings are documented in `production/unity-validation-008.md` rather than treated as authoritative asset geometry.

## Remaining gaps and next work

- The gloves remain stylized hard-surface geometry; final character quality would require better hand anatomy, more natural finger tapering, cloth deformation and possibly rigged articulation.
- Seat/harness geometry is static. Harness buckling under body weight and cloth tension are not simulated.
- The cockpit symbology is simple emissive geometry. It is not the final HUD shader, screen shader, font system or glass reflection treatment.
- Canopy roof/side seal micro-gaps remain documented hygiene items; revisit if close hero rendering exposes shimmer.
- Tunnel service dressing is still a repeating module set. More one-off variations, broken sections and panel-shape irregularity would further reduce repetition.
- The downstream bay is compact and brightly validation-lit; final cinematic lighting should make it deeper, warmer and more occluded.
- Final grime, rust, soot, decals, roughness variation, atmospheric scattering and color grading remain downstream.
- No collision, crew ergonomics, control kinematics or gameplay interaction validation is claimed.
