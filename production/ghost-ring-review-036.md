# Ghost-ring review 036 — irregular service routing and equipment junctions

Date: 2026-12-25
Branch: `modeling/ghost-ring`

## Scope

This pass continues from `production/ghost-ring-review-035.md` and targets the open-arc red/copper service lines. In review 034 they had been segmented and given irregular clamp spacing, but they still followed mathematically perfect ring arcs. At close range they read as circular wires rather than installed service routing.

The pass remains assembly/validation scale. It does not claim production cable sag simulation, pipe hangers, plumbed manifold logic or final decals.

## Geometry changes

### Radial jogs and axial droops

The inner red and outer copper service runs were rebuilt as explicit irregular tube control paths rather than `arc_pipe` segments. Each run now has multiple radius and axial offsets inside the open module:

- inner red runs move approximately `0.4–1.2 m` inward/outward from the nominal radius at selected bends;
- outer copper runs move approximately `0.5–1.9 m` inward/outward at selected bends;
- both families include smaller axial droops/offsets rather than remaining on one constant ring-depth plane;
- clamp/collar segments are resampled along the same irregular path instead of staying on the old perfect circular radius.

The larger offsets are intentionally concentrated at a few control angles so the lines still read as routed services rather than random spaghetti.

### Branches and equipment junctions

Added sparse branch lines, endpoint junction boxes and inline canister/valve masses:

- red service runs now include two inward branch drops with larger end junction boxes plus inline valve/canister accents;
- copper service runs now include three radial branch connections, larger endpoint boxes/canisters and one inline valve block;
- branch start points are computed from the same interpolated main-path control data so the branch connects to the parent service run rather than floating nearby;
- several clamp positions remain larger collar accents, but the new boxes/canisters now provide the primary large-joint silhouette.

### Dedicated service-detail validation view

`GhostRingLookdevShot.cs` now renders `ghost_ring_unity_service_detail.png`, a closer open-arc framing centered on the first-ring service/habitat detail. The previous open-arc close view was too wide and spine-dominated to evaluate whether the irregular service paths were actually visible.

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
1004 lint[WARN|PART_INTERSECTION]
```

The intersection count remains in the documented intentional embedded-proxy range. Service branches/junctions, facade relief, vegetation and tank hardware intentionally intersect simplified host shells. The contact checker still reaches its pair budget once, so the exact total is not a stable quality metric.

Unity ghost-ring lookdev completed with editor exit status `0`:

```text
tuned renderers=9631 slots=12376 material variants=751 aged meshes=2146 authored uv source meshes=427 (planar aging override)
```

Screenshots inspected:

- `build/unity-validation/screenshots/ghost_ring_unity_iso.png`
- `build/unity-validation/screenshots/ghost_ring_unity_hero.png`
- `build/unity-validation/screenshots/ghost_ring_unity_reference_axis.png`
- `build/unity-validation/screenshots/ghost_ring_unity_openarc_close.png`
- `build/unity-validation/screenshots/ghost_ring_unity_habitat_arc.png`
- `build/unity-validation/screenshots/ghost_ring_unity_service_detail.png`
- `build/unity-validation/screenshots/ghost_ring_unity_tank_close.png`

## Visual assessment against Reference-01

Improvements:

- the service lines are now visibly non-circular in the dedicated detail view;
- radial jogs and axial droops are readable without relying on color alone;
- branches clearly leave the parent run and terminate at larger equipment masses;
- inline boxes/canisters create the missing large-joint silhouette;
- the irregular clamp collars now follow the bent service path instead of floating on the original circular radius;
- the new service-detail shot makes this part of the assembly evaluable instead of hiding it behind the spine-dominated close view.

Remaining major gaps:

1. Some bends are still too angular for rigid pipe and closer to bent wire. The next refinement should either soften selected paths or add visible elbow collars at the sharp control points.
2. Several endpoint junction boxes still read as dark cubes hanging from the line; they need mounting straps, brackets or clearer attachment to nearby deck/cage structure.
3. The lines are mostly single runs. Reference-01 needs occasional bundled parallel pipes/cables with uneven separation.
4. The red/copper validation colors still risk reading as orange graphic wires in wide views rather than aged conduit/painted pipe.
5. Armor regularity, cage dominance, facade depth, primitive spine ends and tank microdetail remain larger unresolved gaps.

## Recommended next pass

1. Add selective missing/offset armor tiles, exposed understructure and multiple armor tile sizes.
2. Add elbow collars/support brackets at the sharpest new service bends and mount endpoint boxes to nearby structure.
3. Add a small number of parallel bundled service runs with irregular separation rather than more independent wires.
4. Continue facade-depth work only after the larger armor/cage silhouettes are improved.
