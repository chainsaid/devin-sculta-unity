# Ghost-ring review 052 — recessed rooms and secondary attachments

Date: 2026-12-25
Branch: `modeling/ghost-ring`

## Scope

This pass continues directly from `production/ghost-ring-review-051.md`. Review 051 added sparse projecting terminal room/balcony volumes, but their inhabited surfaces were still concentrated near the front plane and the surrounding terminal walls had almost no secondary construction.

The goals here were narrow:

1. make the existing volumes read more like recessed rooms rather than lit front boxes;
2. add asymmetric utility/balcony attachments around those rooms;
3. add sparse positive-terminal-wall variants so the opposite open-arc ends are not completely untreated.

This remains validation-proxy hard-surface geometry. It does not claim production interior furniture, door leaves, cloth, final rail fabrication or final glazing.

## Final geometry changes

### Recessed terminal rooms

Reworked the existing `terminal_room_volume` prototype under:

```text
ghost_ring_assembly/rings/open_habitat/architecture/terrace_rows/terminal_room_volumes
```

The shell projection increased slightly, but the important change is internal: the inhabited dark plane is no longer a front glazing sheet. It is now a full rear interior wall recessed into the connected floor/roof/side-cheek shell. Warm and ivory windows sit on that recessed rear wall, while the front of the volume is occupied only by the mullion, parapet and railing.

Depending on placement scale, the rear wall sits roughly half a metre to more than `0.8 m` behind the foremost rail/parapet plane. This is still simplified, but it is a real connected interior back plane rather than a surface-colored front face.

### Positive-terminal variants

Added three smaller positive-terminal room-volume variants:

- inner terrace positive terminal wall, scale `0.84`, skip1 cohort;
- mid terrace positive terminal wall, scale `0.82`, skip2 cohort;
- outer terrace positive terminal wall, scale `0.78`, skip0 cohort.

These are intentionally smaller than the camera-facing negative-terminal versions and use different cohorts, avoiding a mirrored kit arrangement.

### Secondary attachments

Added a new connected `terminal_secondary_attachment` prototype under:

```text
ghost_ring_assembly/rings/open_habitat/architecture/terrace_rows/terminal_secondary_attachments
```

Each assembly contains:

- an embedded vertical wall rail;
- a lower projecting utility cabinet;
- a cabinet cap;
- an upper shelf/balcony deck;
- a rear connector spine and side bracket;
- two railing posts and a top rail;
- a small warm cabinet/status light.

Three negative-terminal and three positive-terminal placements were added. Their positions are deliberately off-center from the adjacent room volumes. After the first shallow version proved visually too weak, the outer projection was increased so the rail/deck front reaches approximately `0.86 * scale` out from the terminal wall. This remains slightly subordinate to the main room volumes rather than becoming another full room.

## Diagnostic and correction notes

The first recessed-room redesign produced six new `FLOATING_SHELL` warnings, one for each room-volume system. The initial center-mullion repair was insufficient. A line-elimination compile test showed that the disconnected island was the recessed interior/window group itself: it hung inside the shell without touching the floor, roof or side cheeks. The fix was not a hidden bridge; the interior plane was enlarged into a full rear wall overlapping the room shell structurally. The total floating warning count then returned to the prior baseline of `42`.

One diagnostic iteration was invalid because it renamed materials to `assembly_diag_magenta` while preserving their dark color parameters. Following the standing project lesson, that result was discarded. The corrected diagnostic verified that `assembly_diag_magenta` bytes existed in the GLB before rendering. With the final deeper attachments, magenta exposure counts were approximately:

```text
habitat_arc   444 px
openarc_close 257 px
hero           74 px
iso           238 px
```

These counts are only visibility evidence, not aesthetic targets. Formal materials were restored afterward; no diagnostic material remains in the authoritative source or final GLB.

A strict A/B render against the review-051 HEAD was inspected. In uncropped wide views the change remains modest. In close crops the improvement is real:

- beside the central mid room, a small warm-lit utility cabinet and darker wall-mounted mass now appear where review 051 had only the plain edge of the room frame;
- in the open-arc right-side crop, the positive-terminal variant adds a visible lit cabinet/projection next to an existing inhabited wall bay;
- lower-wall attachments remain partly hidden behind service rails, which is plausible integration but limits their visual contribution.

## Validation evidence

Full Sculta validation command:

```bash
tools/validate_sculta_assets.sh
```

Result: exit status `0`; strict compile succeeded for all assets.

Current assembly compile:

```text
OK parts=10 insts=10665
```

Net instance-count change from review 051:

```text
+108 instances
+36 positive-terminal room-volume instances
+72 secondary attachment instances
```

Current assembly critique warning totals:

```text
1    lint[WARN|CONTACT_CHECK_INCOMPLETE]
1146 lint[WARN|PART_INTERSECTION]
42   lint[WARN|FLOATING_SHELL] total pre-existing warning count
1    lint[WARN|THIN_WALL] total remaining warning count
7    lint[WARN|GRAZING_GAP] total pre-existing warning count
0    room-volume/secondary-attachment FLOATING_SHELL warnings
0    room-volume/secondary-attachment THIN_WALL warnings
0    room-volume/secondary-attachment GRAZING_GAP warnings
```

The intersection count decreased slightly from `1149` to `1146` despite the added instances. The exact cause was not isolated because the recessed-room shell and attachment placements changed together. Intersections remain the documented embedded hard-surface proxy warning category. The contact checker still reaches its pair budget once, so the exact count is not a stable quality metric.

Unity ghost-ring lookdev completed with editor exit status `0`:

```text
tuned renderers=10675 slots=16565 material variants=900 aged meshes=2675 authored uv source meshes=464 (planar aging override)
```

Screenshots inspected:

- `build/unity-validation/screenshots/ghost_ring_unity_iso.png`
- `build/unity-validation/screenshots/ghost_ring_unity_hero.png`
- `build/unity-validation/screenshots/ghost_ring_unity_openarc_close.png`
- `build/unity-validation/screenshots/ghost_ring_unity_habitat_arc.png`
- `build/unity-validation/screenshots/ghost_ring_unity_service_detail.png`
- `build/unity-validation/screenshots/ghost_ring_unity_armor_detail.png`

Additional temporary A/B and close-crop composites against review 051 were inspected. They are generated inspection artifacts only, not authoritative validation cameras.

## Visual assessment against Reference-01

Improvements:

- the room volumes now have a structurally connected recessed rear interior wall rather than a front-mounted dark glazing plane;
- positive-terminal walls are no longer completely untreated;
- selected rooms now have asymmetric utility/balcony attachments with visible warm cabinet/status-light evidence;
- the attachments remain subordinate and uneven rather than forming a repeated product grid;
- partial occlusion by rails and cage structure is physically plausible and helps embed the new construction in the existing open-arc layering.

Remaining major gaps:

1. The wide-view improvement is still subtle; most broad terminal wall area remains flat and underpopulated.
2. The secondary attachments are small and often hidden by foreground service rails. They help at close inspection but do not yet transform the ring silhouette.
3. The recessed rooms still lack interiors, doors, furniture, plants, cloth and final thicknessed glazing.
4. Reference-01's open arcs have much denser multi-story architectural coverage, vegetation/scaffold depth and warm/cool light distribution.
5. The outer armor shell, final material wear/grime and cinematic lighting remain unresolved separate problems.

## Recommended next pass

1. Move beyond isolated single-room attachments: add a small number of clustered multi-story inhabited masses around the existing terminal rooms, while preserving uneven spacing.
2. Integrate planter/vegetation trays and scaffold-like maintenance walks with those clusters rather than adding more unrelated small boxes.
3. Use probe-validated placement before any additional facade-orientation expansion.
4. Keep further small armor-tile variation lower priority until architectural wall coverage is visibly stronger.
5. After architectural coverage improves, return to validation-material grime/streaking on the continuous armor shell.
