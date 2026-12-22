# Asset review 014 — data-core keying, solder-leg and locked-service refinement

Date: 2026-12-23
Validation command: `tools/validate_sculta_assets.sh`
GLB inspection command: `python3 tools/inspect_sculta_glb.py build/sculta/data_core_rack.glb`

## Validation result

The refined `data_core_rack` passes strict Sculta evaluation with `WT=ok` and `NM=0` for every exported part. The GLB parses cleanly, preserves shared mesh instancing and has no duplicate material names.

| Asset | Parts | Instances | GLB nodes | Mesh nodes | Mesh definitions | GLB primitives | Materials | Source-space overall size (m) | Lint warnings |
|---|---:|---:|---:|---:|---:|---:|---:|---|---:|
| `data_core_rack` | 39 | 160 | 214 | 199 | 55 | 199 | 41 | 1.16 × 0.98 × 1.55 (X width × Y depth × Z height) | 119 |

The inspector reports glTF-axis size as `1.160 × 1.550 × 0.980 m` because source-space Z height becomes the middle glTF axis. The overall envelope did not change; this pass adds close-up connector, PCB and lock mechanism detail inside the existing rack/cartridge envelope.

## Refinement additions and changes

### Rear blind-mate connector keying

- Added two asymmetric gold polarizing keys to the cartridge plug:
  - upper key: `100 mm × 45 mm × 12 mm`, offset left/high;
  - lower key: `52 mm × 45 mm × 12 mm`, offset right/low.
- Added one larger bright-steel guide pin: `18 mm` diameter × `46 mm` long.
- Cut matching asymmetric rectangular keyways through the rack socket body.
- Cut a matching `24 mm` diameter guide hole through the socket.
- In the current partially extracted service pose, keys and pins stop approximately `30 mm` in front of the socket face, so the gap and alignment features remain readable without being falsely engaged.

### PCB solder-leg layer

- Added 66 shared tin solder-leg instances under the transparent cover:
  - 42 legs around the three large chip packages, 14 per package;
  - 24 legs around the three small chip packages, 8 per package.
- Each leg is real geometry (`5 mm × 12 mm × 1.8 mm`) rather than a texture or decal.
- The GLB contains 66 `circuit_chip_leg` nodes but reuses one shared mesh definition.

### Engaged service-lock solenoid

The prior retracted solenoid is now a coherent engaged service-lock pose:

- The cartridge-side lock plate has a real cut-through bore instead of being a solid target pad.
- Lock plate dimensions are `25 mm` thick in X × `105 mm` along Y × `45 mm` high, with a `32 mm` diameter bore.
- The `28 mm` diameter × `100 mm` long bright plunger is advanced into that bore, leaving normal running clearance.
- Added a helical return spring using real thread geometry:
  - approximately `16 mm` inner radius, `22 mm` outer radius, `7 mm` pitch, 7 turns;
  - compressed along the exposed plunger between the lock-side retainer and solenoid end cap.
- Added a separate spring-retainer ring: `48 mm` outer diameter, `30 mm` inner diameter, `12 mm` wide.
- The lock train was moved `60 mm` toward the extraction/front direction (`-Y`) so it reads in front of the telescoping rails; the mounting bracket was lengthened backward so it remains attached to the rack wall/panel.
- The plunger pivot remains an independent node at the solenoid end of the shaft for a later retracted/animated pose.

## Visual inspection and correction pass

The first refined 900 px iso preview was inspected at full size and in enlarged crops. The new chip-leg rows were immediately readable through the smoked blue cover, but the spring/plunger train was still mostly hidden behind the upper telescoping-rail projection and dark solenoid hardware.

A purposeful correction pass therefore:

1. moved the complete solenoid/lock train forward along `-Y` rather than merely brightening it in place;
2. extended the mounting bracket backward so the forward move did not turn it into floating hardware;
3. brightened the plunger and spring steel materials;
4. inspected an enlarged front-view crop, where the compressed helical spring is now clearly visible beside the copper coil;
5. shortened the lock plate vertically and narrowed/shifted the solenoid support arm after lint inspection showed avoidable contact with the fin manifold, upper rail carriage and roller.

The final lint count decreased from 127 after the initial addition pass to 122 after the forward move, then to 119 after the structural clearance corrections. The final iso and enlarged circuit/lock crops were inspected again. The cover now reads as layered electronics: cyan traces, black chip bodies, dense tin solder rows, gold edge fingers and the retaining frame are all distinct. The lock mechanism reads as a copper solenoid with a steel spring/plunger train rather than as a single plain cylinder.

## Interpreting the lint warnings

All 119 lint items are `PART_INTERSECTION`. There are no watertight failures, non-manifold edges, floating shells, thin-wall warnings, extreme-aspect warnings, grazing micro-gap warnings or compiler clamp warnings in the final log.

The intersections are intentional manufactured-contact overlaps in a dense close-up assembly:

- solder legs, chips, traces, vias and edge fingers overlap as soldered/electrical connections;
- the spring surrounds and seats against the plunger/end hardware;
- solenoid coil, caps, bracket, plunger and wire tail overlap as a clamped electromechanical assembly;
- connector keys/pins seat into the cartridge plug while the plug seats into the cartridge rear;
- the rack socket and cable tail overlap the backplane as plugged service hardware;
- copper fins/manifolds, heat pipes, cartridge shell, handle, transparent cover frame, carriage blocks, rollers and slide rails retain their documented mounted overlaps.

The correction pass specifically cleared the avoidable `cartridge_lock_plate<->fin_block`, `cartridge_lock_plate<->rail_carriage_block_7` and `carriage_roller_7<->solenoid_mount` collisions. Remaining contacts should still be checked for z-fighting in Unity close-up import, but they are not unintended loose fragments.

## Current simplifications

- Connector pin tips are still simple cylinders; no chamfered pin tips, contact springs, latch shells or tapered keyway lead-ins yet.
- The solenoid is a static engaged service-lock pose. A separate retracted/unlocked variant or full linkage animation is not yet exported.
- Chip legs are simplified rectangular solder tabs rather than shaped gull-wing leads; there is no silkscreen, solder mask color variation or larger capacitor/transformer layer.
- The transparent cover remains a simple smoked blue volume without scratches or thickness variation.
- No Unity close-up material/contact-shadow validation has been performed yet.

## Next quality pass

1. Refine telescoping-rail bearing cages/end fasteners, now the highest-value remaining data-core mechanical detail.
2. Add connector pin chamfers, socket contact springs, keyway lead-in chamfers and a connector latch shell if the rear connector becomes a hero close-up.
3. Export or pose a retracted/unlocked solenoid variant if needed for interaction animation.
4. Unity 6000.6.0f1 close-up review: cover transmission, emissive bloom, copper roughness, solder-leg readability and contact shadows.
5. Consider selective boolean union only for fixed brackets/weldments; keep cartridge, plunger, connector, cover and service hardware as separate functional nodes.

## Generated artifacts

Generated previews and GLB/log output are in ignored `build/sculta/`:

- `build/sculta/data_core_rack.glb`
- `build/sculta/data_core_rack.png` when using the standard front view
- `build/sculta/data_core_rack_iso.png`
- `build/sculta/data_core_rack_front.png`
- `build/sculta/data_core_rack.log`

Additional temporary enlarged crops were used for visual inspection and are disposable.
