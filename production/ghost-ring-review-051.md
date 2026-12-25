# Ghost-ring review 051 — terminal room volumes

Date: 2026-12-25
Branch: `modeling/ghost-ring`

## Scope

This pass continues directly from `production/ghost-ring-review-050.md`. Review 050 established probe-validated terminal end-wall bays, but most of their readable detail still lay close to the wall plane: recess panels, fins, caps and small utility masses.

The goal here was to convert a small number of those shallow architectural bays into true projecting room/balcony volumes, without filling every terminal wall with repeated identical attachments.

This remains validation-proxy hard-surface geometry. It does not claim production balcony doors, interior furniture, final glazing, cloth, rigging or final wear.

## Final geometry changes

Added one parametric `terminal_room_volume` prototype family under:

```text
ghost_ring_assembly/rings/open_habitat/architecture/terrace_rows/terminal_room_volumes
```

Each connected volume contains:

- a dark rear recess embedded into the terminal wall;
- projecting floor and roof slabs;
- left/right side cheeks with different worn/ivory tones;
- a dark front glazing plane;
- small warm and ivory inhabited window inserts;
- a front parapet;
- three railing posts and a top rail.

Three sparse placements were added:

- inner terrace negative terminal wall, scale `0.96`, skip0 cohort;
- mid terrace negative terminal wall, scale `1.28`, skip0 cohort;
- outer terrace negative terminal wall, scale `0.96`, skip2 cohort.

The mid placement is the largest and sits high on the camera-visible `-54.2°` terminal wall. The inner and outer versions remain smaller so the result reads as uneven architectural growth rather than a repeated product kit.

## Diagnostic and correction notes

A first small version was technically valid but visually weak: the mid volume projected only about `0.56 m` and sat low enough to be hidden behind the horizontal service rails/black hoops.

The shells were temporarily diagnostic-colored magenta, enlarged and moved higher on the terminal walls. The magenta test confirmed real visibility in the habitat/hero/iso cameras, after which formal worn/ivory materials were restored. No diagnostic material remains in the authoritative source.

Scaling the mid volume to `1.28` exposed one real connectivity error: the railing posts used fixed heights while their attachment positions scaled, leaving a roughly 6 mm break from the parapet and one new `FLOATING_SHELL` warning. The railing post height is now parameterized by `scale`; the warning total returned to the pre-pass baseline.

A strict A/B render against the review-050 HEAD was inspected. The candidate is not a dramatic wide-view transformation, but in the central terminal-wall crop it clearly adds a protruding framed room/balcony volume with side cheeks, cap/parapet edges, dark recess and warm interior window evidence. That was accepted as a real but still modest improvement.

## Validation evidence

Full Sculta validation command:

```bash
tools/validate_sculta_assets.sh
```

Result: exit status `0`; strict compile succeeded for all assets.

Current assembly compile:

```text
OK parts=10 insts=10557
```

Net instance-count change from review 050:

```text
+36 terminal room-volume instances
```

Current assembly critique warning totals:

```text
1    lint[WARN|CONTACT_CHECK_INCOMPLETE]
1149 lint[WARN|PART_INTERSECTION]
42   lint[WARN|FLOATING_SHELL] total pre-existing warning count
1    lint[WARN|THIN_WALL] total remaining warning count
7    lint[WARN|GRAZING_GAP] total pre-existing warning count
0    room-volume FLOATING_SHELL warnings
0    room-volume THIN_WALL warnings
0    room-volume GRAZING_GAP warnings
```

The intersection count increased from `1136` to `1149` because the room volumes intentionally embed into the simplified terrace end walls and overlap existing service/cage layers. This remains the documented embedded hard-surface proxy warning category. The contact checker still reaches its pair budget once, so the exact count is not a stable quality metric.

Unity ghost-ring lookdev completed with editor exit status `0`:

```text
tuned renderers=10567 slots=15917 material variants=899 aged meshes=2639 authored uv source meshes=464 (planar aging override)
```

Screenshots inspected:

- `build/unity-validation/screenshots/ghost_ring_unity_iso.png`
- `build/unity-validation/screenshots/ghost_ring_unity_hero.png`
- `build/unity-validation/screenshots/ghost_ring_unity_openarc_close.png`
- `build/unity-validation/screenshots/ghost_ring_unity_habitat_arc.png`
- `build/unity-validation/screenshots/ghost_ring_unity_service_detail.png`
- `build/unity-validation/screenshots/ghost_ring_unity_armor_detail.png`

Additional temporary A/B composites against review 050 were inspected. They are generated inspection artifacts only, not authoritative validation cameras.

## Visual assessment against Reference-01

Improvements:

- selected terminal walls now contain true projecting architectural volumes rather than only shallow fins and surface panels;
- the central camera-visible wall reads as inhabited construction at closer inspection: dark recess, side cheeks, cap/parapet, glazing and warm window evidence are all present;
- the volumes remain sparse and asymmetric, avoiding a uniform repeated balcony grid;
- the partial occlusion by service pipes and cage rails is physically plausible and helps integrate the volumes into the existing open-arc layering.

Remaining major gaps:

1. The improvement is still subtle in uncropped wide ring views; most broad wall area remains flat.
2. Only three terminal-wall volume families exist. Many other visible end walls still lack room-depth relief.
3. The balcony/room volumes have no interior furniture, door leaf, thicknessed glazing, cloth, plants or final rail fabrication detail.
4. Reference-01's open arcs still have far denser multi-story architectural layering, vegetation, scaffold depth and warm/cool light distribution.
5. The outer armor shell, final material wear/grime and cinematic lighting remain unresolved separate problems.

## Recommended next pass

1. Add asymmetric secondary utility/balcony attachments around the existing room volumes rather than increasing a uniform volume count everywhere.
2. Add a few larger dark interior recesses behind the warm windows so the volumes read as rooms rather than lit boxes.
3. Consider one sparse positive-terminal-wall variant so opposite open-arc ends do not remain untreated.
4. Continue probe-driven placement if additional facade orientations are attempted.
5. After the architectural depth is stronger, return to validation-material grime/streaking on the continuous armor shell.
