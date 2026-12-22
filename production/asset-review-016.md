# Asset review 016 — data-core rail bearings, connector contacts and lock-travel variants

Date: 2026-12-23
Validation command: `tools/validate_sculta_assets.sh`
GLB inspection command: `python3 tools/inspect_sculta_glb.py build/sculta/data_core_rack.glb build/sculta/data_core_lock_variants.glb`

## Validation result

Both data-core assets pass strict Sculta evaluation with `WT=ok` and `NM=0` for every exported part. The complete asset batch also passes `tools/validate_sculta_assets.sh`; no asset reports bad watertightness or nonzero non-manifold edges. Both GLB files parse cleanly, preserve shared mesh instancing and have no duplicate material names.

| Asset | Parts | Instances | GLB nodes | Mesh nodes | Mesh definitions | GLB primitives | Materials | Source-space overall size (m) | Lint warnings |
|---|---:|---:|---:|---:|---:|---:|---:|---|---:|
| `data_core_rack` | 39 | 216 | 273 | 255 | 60 | 255 | 45 | 1.16 × 0.98 × 1.55 (X width × Y depth × Z height) | 187 |
| `data_core_lock_variants` | 25 | 11 | 56 | 36 | 28 | 36 | 15 | 0.73 × 0.24 × 0.17 (X width × Y depth × Z height) | 29 |

No duplicate glTF material names are present. The inspector reports glTF-axis sizes as `1.160 × 1.550 × 0.980 m` for the rack and `0.728 × 0.166 × 0.240 m` for the lock variants; the middle/last axes are swapped by the normal Z-up/glTF export convention. The hero rack envelope is unchanged from review 014.

## `data_core_rack` refinement additions

### Telescoping-rail bearing cages

- Replaced the previous single oversized carriage roller at each carriage block with three `14 mm` diameter needle rollers.
- There are now 24 shared roller instances total: three rollers across each of the eight upper/lower carriage positions.
- Added eight thin rectangular bearing-cage retainers on the outward faces of the carriage blocks.
- The retainers are real steel frame geometry, not surface decoration: paired longitudinal rails plus end bars surround the needle-roller rows.
- During the visual/structural correction pass the cage frames were narrowed in the extraction direction to reduce unnecessary contact with rear panel edges. Their remaining contact with rollers/carriages is intentional bearing-cage contact.

### Rail end fasteners

- Added four dark washer discs and four bright hex end bolts at the exposed front ends of the telescoping rails.
- Fastener axes follow the extraction direction (`Y`), so the hex faces remain readable in front/iso close-ups.
- Bolt/washer/end-stop overlap is intentional clamped hardware contact.

### Rear blind-mate connector contacts

- Added 12 separate tapered pin-tip instances overlapping the existing cylindrical gold pins. The narrow end points toward the rack socket (`+Y`), producing a machined/chamfered contact rather than a flat cylinder end.
- Added 12 real helical gold socket-contact springs inside the front mouths of the drilled rack socket holes.
  - Approximate inner radius: `12 mm` at the scale of the original spring prototype annotation is not used here; the actual modeled contact-spring envelope is approximately `16 mm` outside diameter, `12 mm` inside diameter, `12 mm` long, with 4 turns.
  - They sit just inside the socket face while the cartridge remains partially extracted, so the pin tips and spring contacts remain visibly separated rather than falsely engaged.

### Keyway and guide-hole lead-ins

- Reworked the socket boolean cuts into stepped lead-in mouths:
  - upper rectangular keyway through-slot remains `110 × 18 mm`, with a larger `124 × 30 mm` shallow front lead-in;
  - lower rectangular keyway through-slot remains `62 × 18 mm`, with a larger `76 × 30 mm` shallow front lead-in;
  - guide-pin bore remains `24 mm` diameter, with a larger `36 mm` diameter shallow front countersink.
- These are structural socket cuts, not surface strips. They preserve the existing asymmetric polarizing-key logic from review 014.

## New `data_core_lock_variants` master

Created `assets/sculta/data_core_lock_variants.sculta` as a compact mechanism-validation master rather than disturbing the engaged hero lock in `data_core_rack`.

It contains two side-by-side copies of the same solenoid/lock-plate mechanism on a dark validation base:

- left `ENGAGED` state:
  - `28 mm` diameter × `100 mm` long bright plunger advanced into the bored cartridge lock plate;
  - compressed `7 mm` pitch return spring;
  - independent pivot at the solenoid end of the plunger;
- right `RETRACTED` state:
  - the same plunger withdrawn approximately `60 mm` into the solenoid, leaving a visible empty gap at the lock plate;
  - longer `9 mm` pitch return-spring pose;
  - independent pivot at its retracted solenoid-end position.

Shared mechanism detail includes copper solenoid coils, dark end caps, mounting pedestals, bored lock plates, spring retainers, red wire tails and a `150 mm` yellow travel scale with 25 mm tick spacing.

Because the first iso preview made the two raw solenoid poses read almost identically, a purposeful correction pass added fixed dark witness rails and moving yellow plunger pointers. The pointers are separate pivot-ready nodes in each plunger group; their positions differ by the same travel as the plungers and make the state change readable at normal inspection distance. The correction pass also moved the `RETRACTED` label under the right-hand mechanism and eliminated an initial `FLOATING_SHELL` warning by properly overlapping the pointer stem/head geometry.

This variant master does **not** replace or regress the engaged lock in `data_core_rack`; the hero rack still carries the original engaged service-lock pose documented in review 014.

## Dimensions and mechanical layout

### Hero rack

- Overall envelope remains approximately `1.16 × 0.98 × 1.55 m`.
- Needle rollers: `14 mm` diameter × `82 mm` long, 3 per carriage position, 24 total.
- Bearing-cage retainers: `8 mm` thick outward-face frames with `52 mm` high end bars.
- Rail end bolts: `18 mm` hex diameter across the cylindrical approximation, `12 mm` long; washers `28 mm` diameter × `4 mm` thick.
- Connector pins remain `12 mm` diameter × `40 mm` long; added tapered tips are `10 mm` long and reduce to approximately `5 mm` diameter at the tip.
- Socket contact springs: approximately `16 mm` outside diameter, `12 mm` inside diameter and `12 mm` long.
- Stepped lead-in depth is approximately `10 mm` at the front mouth of the socket.

### Lock-travel variant master

- Validation base: `720 × 240 × 25 mm`.
- Solenoid coil: `90 mm` diameter × `140 mm` long.
- Lock plate: `25 mm` thick in X × `105 mm` along Y × `45 mm` high, with a `32 mm` diameter through bore.
- Plunger: `28 mm` diameter × `100 mm` long in both states.
- Engaged spring: `7 mm` pitch, 7 turns; retracted spring: `9 mm` pitch, 7 turns.
- Witness rails: `170 mm` long; yellow witness pointers: `34 mm` wide.
- Travel scale: `150 mm` long with 7 ticks at `25 mm` spacing.

## Visual inspection and correction passes

The refined rack iso, right/back/top views and enlarged detail crop were inspected. The rail ends now read as mechanical assemblies rather than plain bars: bearing-cage frames, repeated needle rollers and hex end bolts are visible in the enlarged crop. The connector detail is necessarily small and partly rear-facing in the partially extracted pose, but the extraction gap, gold pin field and socket hardware remain geometrically present for close-up inspection.

A purposeful rack correction pass narrowed the bearing-cage frames after inspection showed they were larger than needed near the rear panel edge. This reduced avoidable panel-edge contact while preserving intentional roller/cage contact. The final iso and enlarged detail crop were inspected again.

The first lock-variant iso was also inspected. It showed two almost identical solenoid silhouettes; the retracted state was not legible without zooming into the tiny lock-plate gap, and the `RETRACTED` label was too close to the centerline. A purposeful correction pass therefore:

1. added fixed witness rails and moving yellow pointers keyed to plunger travel;
2. moved the `RETRACTED` label under the right mechanism;
3. corrected the pointer stem/head overlap so the initial `FLOATING_SHELL` warning was eliminated structurally.

The final lock-variant iso was inspected again. The two poses are now distinguishable at full-scene scale by witness-pointer position, spring pitch and lock-plate engagement, while the large geometric labels remain readable.

## Interpreting the lint warnings

### `data_core_rack` — 187 warnings

All 187 lint items are `PART_INTERSECTION`. There are no watertight failures, non-manifold edges, floating shells, thin-wall warnings, extreme-aspect warnings, grazing micro-gap warnings or compiler clamp warnings in the final log.

The increase from review 014's 119 warnings is expected because the rail system changed from 8 plain rollers to 24 needle rollers plus cages/end fasteners, and because each connector pin now has a separate overlapping tapered tip. The intersections are deliberate manufactured-contact overlaps:

- needle rollers sit inside carriage blocks and against slide rails;
- cage retainers overlap rollers/carriage blocks as bearing-cage hardware;
- rail end bolts overlap washers/end stops as clamped fasteners;
- tapered pin tips overlap their parent cylindrical pins as machined one-piece contacts;
- contact springs sit inside socket bores and may touch the socket mouth as installed spring contacts;
- the existing soldered electronics, solenoid/plunger/spring train, connector keys, socket/cable tail, copper thermal hardware, cartridge shell, transparent cover frame, carriage blocks and slide rails retain their documented mounted overlaps.

The correction pass reduced avoidable bearing-cage/panel-edge contact by narrowing the cages, but it did not eliminate functional roller/cage or fastener contact. Remaining contacts require Unity close-up z-fighting review.

### `data_core_lock_variants` — 29 warnings

All 29 lint items are `PART_INTERSECTION`; there are no floating-shell warnings in the final log. They are intentional mechanism contacts:

- coil/end-cap/plunger/support overlaps;
- plunger/spring/retainer contact;
- lock plate/retainer contact in the validation fixture;
- witness pointer/rail mounted overlaps;
- tick marks embedded into the travel scale.

No accidental disconnected shells remain after the pointer correction.

## Current simplifications

- Bearing cages are simplified rectangular retainers, not stamped sheet cages with individual roller pockets.
- Rail end fasteners are centered single bolts per end stop rather than full bolt patterns.
- Keyway lead-ins are stepped rectangular counterbores/countersinks rather than fully sloped conical or wedge chamfers.
- Connector contact springs are idealized helices inside dark bores; no individual spring-finger stamping shape or housing latch shell yet.
- The lock variant master uses support pedestals and witness hardware as validation context. Those pieces are not implied to be part of the ship's rack.
- The hero `data_core_rack` remains in the engaged pose; animation between states must drive pivot nodes downstream rather than expecting baked geometry states in one GLB.
- No Unity close-up material/contact-shadow validation has been performed yet.

## Next quality pass

1. Unity 6000.6.0f1 close-up review of `data_core_rack`: connector gap readability, bearing-cage z-fighting, cover transmission, solder-leg readability and contact shadows.
2. If the rear connector becomes a hero interaction point, replace stepped lead-ins with true sloped wedge/conical lead-in geometry and add a connector latch shell.
3. Use `data_core_lock_variants` as the dimensional reference when posing the rack's existing plunger pivot for animation; do not merge the variant base into the ship asset.
4. Consider selective boolean union only for fixed rail brackets/weldments; keep cartridge, plunger, witness/pointer parts, connector, cover and service hardware as separate functional nodes.

## Generated artifacts

Generated previews and GLB/log output are in ignored `build/sculta/`:

- `build/sculta/data_core_rack.glb`
- `build/sculta/data_core_rack.png` (standard validation render)
- `build/sculta/data_core_rack_iso.png` (inspection render, disposable)
- `build/sculta/data_core_rack_detail_crop.png` (inspection crop, disposable)
- `build/sculta/data_core_rack_back.png` (inspection render, disposable)
- `build/sculta/data_core_rack_right.png` (inspection render, disposable)
- `build/sculta/data_core_rack_top.png` (inspection render, disposable)
- `build/sculta/data_core_rack.log`
- `build/sculta/data_core_lock_variants.glb`
- `build/sculta/data_core_lock_variants.png` (standard validation render)
- `build/sculta/data_core_lock_variants_iso.png` (inspection render, disposable)
- `build/sculta/data_core_lock_variants.log`
