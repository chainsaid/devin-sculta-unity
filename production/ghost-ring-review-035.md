# Ghost-ring review 035 — high-rise facade relief and tangential wall breakup

Date: 2026-12-25
Branch: `modeling/ghost-ring`

## Scope

This pass continues from `production/ghost-ring-review-034.md` and targets the remaining high-rise/terrace facade problem in the Reference-01 open arcs: large architectural walls still read as smooth extruded blocks, while repeated small lit windows were not enough to create inhabited-scale construction.

The pass remains assembly/validation scale. It does not claim production facade detailing, final decals, interior parallax or hand-authored architectural damage.

## Geometry changes

### Irregular high-rise cohorts

The high-rise detail instances now use three-module cohort rotation/position arrays rather than placing every accent on every open module. This preserves some repeated construction logic while reducing the previous identical-window-grid rhythm.

### Radial and axial service relief

Added clustered non-emissive facade relief to the larger high-rise infill masses:

- recessed dark service panels;
- small warm/ivory occupied windows;
- thin ledges and fins;
- compact utility boxes;
- short pipe runs.

An important orientation correction was made during the pass. The first positive-axial placement was mostly on the far side of the current habitat diagnostic camera. The visible side in that view is primarily the negative source-axial side after the Sculta/glTF axis conversion, so the new high-rise and terrace axial service clusters were rewritten for the camera-facing negative axial faces. Positive/near-side radial accents were retained where they still help silhouette continuity.

### Tangential terrace-wall service panels

A second important diagnosis was that several of the largest blank surfaces are not axial facade faces at all: they are tangential side/end walls of the stepped terrace blocks. Small axial windows therefore could not fill them.

New terrace tangential service clusters add:

- worn and ivory access panels;
- olive/rust muted mechanical wall panels;
- dark vent slats;
- utility boxes;
- short copper/red pipe runs.

The middle terrace band received broader overlapping panel coverage after pixel-scale inspection showed the first small panels were too sparse to affect the dominant flat walls. The panels are intentionally uneven in size and placement rather than another regular window grid.

## Validation evidence

Full Sculta validation command:

```bash
tools/validate_sculta_assets.sh
```

Result: exit status `0`; strict compile succeeded for all assets; no strict `WT` failure or nonzero `NM` count was found.

Current assembly compile:

```text
OK parts=10 insts=9621
```

Current assembly critique warnings:

```text
1  lint[WARN|CONTACT_CHECK_INCOMPLETE]
990 lint[WARN|PART_INTERSECTION]
```

The intersection count remains in the documented intentional embedded-proxy range. The service panels, pipes, vegetation and tank hardware intentionally intersect simplified host shells. The contact checker still reaches its pair budget once, so the exact total is not a stable quality metric.

Unity ghost-ring lookdev completed with editor exit status `0`:

```text
tuned renderers=9631 slots=12304 material variants=745 aged meshes=2146 authored uv source meshes=427 (planar aging override)
```

Screenshots inspected:

- `build/unity-validation/screenshots/ghost_ring_unity_iso.png`
- `build/unity-validation/screenshots/ghost_ring_unity_hero.png`
- `build/unity-validation/screenshots/ghost_ring_unity_reference_axis.png`
- `build/unity-validation/screenshots/ghost_ring_unity_openarc_close.png`
- `build/unity-validation/screenshots/ghost_ring_unity_habitat_arc.png`
- `build/unity-validation/screenshots/ghost_ring_unity_habitat_arc_crop.png`
- `build/unity-validation/screenshots/ghost_ring_unity_tank_close.png`

A temporary GLB raycast diagnostic was used during the pass to identify whether a screen sample first hit armor, lattice, terrace rows, high-rise clusters or service relief. That diagnostic was not committed; it only informed orientation and placement.

## Visual assessment against Reference-01

Improvements:

- the wide reference-axis view now reads denser and more inhabited inside the open arcs;
- high-rise/terrace detail is no longer limited to repeated emissive window points;
- service panels, vents, utility boxes and pipe fragments introduce non-emissive construction cues;
- negative-axial relief is now on the side actually visible in the habitat diagnostic view;
- tangential wall panels begin to interrupt some formerly continuous flat terrace end walls;
- irregular cohort placement reduces identical detail placement across neighboring open modules.

Remaining major gaps:

1. Close inspection still shows large smooth wall regions. The first tangential panels are too thin and too small relative to the largest terrace masses, and several remain value-close to their host walls.
2. The facade relief is still box-and-strip construction. It lacks real shutters, deep balconies, recessed openings, internal parallax, damage, signage and hand-authored wear.
3. The muted olive/rust panels are only a validation-scale value breakup. They must not become final colorful rectangular decals.
4. Window placement is still too sparse in some high-rise masses and too mechanically regular in others.
5. The service lines, armor tiles and cage silhouettes remain larger visual blockers than facade detail at wide scale.

## Recommended next pass

1. Break service lines away from perfect circular arcs with radial jogs, droops, branch pipes and larger equipment junctions.
2. Add selective missing/offset armor tiles, understructure exposure and multiple armor tile sizes.
3. Deepen the facade relief: thicker protruding panels, recessed dark openings, asymmetrical shutters and balcony shadows rather than thin surface plates.
4. Use the raycast/pixel-picking approach as a repeatable validation diagnostic if further facade work is needed.
5. Preserve the distinction between validation-only material/color breakup and final production texture/decal work.
