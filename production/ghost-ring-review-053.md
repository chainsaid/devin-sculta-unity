# Ghost-ring review 053 — terminal and front-axial inhabited clusters

Date: 2026-12-26
Branch: `modeling/ghost-ring`

## Scope

This pass continues directly from `production/ghost-ring-review-052.md`. Review 052 deepened the sparse terminal room volumes and added small secondary utility/balcony attachments, but most exposed terminal walls and large front `-Y` terrace faces still read as broad plain planes in `habitat_arc` and `openarc_close`.

The goals here were:

1. replace isolated small box additions with stepped multi-story inhabited clusters integrating planter trays, soil, organic vegetation clumps and cantilevered maintenance catwalks on exposed `±Z` terminal walls;
2. eliminate wall overhang and spatial overlap across all `skip0/skip1/skip2` cohorts against existing `terminal_room_volume`, `terminal_secondary_attachment` and `deep_bay` footprints;
3. extend the same connected architectural cluster language onto the camera-facing `-Y` front-axial terrace faces, which account for the largest remaining blank tan areas (`dot ≈ +0.76..+0.80` toward the `habitat_arc` camera).

This remains validation-proxy hard-surface geometry. It does not claim final interior rooms, doors, cloth, rigging, fabricated grating or final glazing.

## Final geometry changes

### Terminal inhabited clusters (`±Z` walls)

Finalized `terminal_inhabited_cluster` under:

```text
ghost_ring_assembly/rings/open_habitat/architecture/terrace_rows/inhabited_clusters
```

Each cluster contains:

- a stepped two-tier mass (lower worn annex + offset upper ivory annex) plus a side utility tower;
- roof cap slabs overlapped cleanly onto each tier (upper cap tightened to `y+0.74*scale` to remain solidly seated across all scales);
- protruding warm and ivory window inserts seated ahead of each tier's front face (`z+zdir*0.995*scale`, `0.755*scale`, `0.845*scale`);
- a foreground dark planter tray (`z+zdir*0.86*scale`) with soil and three organic green vegetation canopy clumps (`z+zdir*0.84/0.90/0.82*scale`) clear of the upper block overhang;
- a projecting dark maintenance catwalk deck with three posts, top rail and mid rail.

Six placements cover the negative and positive terminal walls with verified zero overhang and zero spatial overlap against existing `terminal_room_volume` and `terminal_secondary_attachment` footprints across all cohorts:

- inner negative: `(49.25, -2.32, -4.32)`, `flip=1`, `scale=0.76`, `zdir=-1`, `skip0`;
- mid negative: `(51.14, -1.04, -5.09)`, `flip=1`, `scale=0.90`, `zdir=-1`, `skip0`;
- outer negative: `(54.16, -1.36, -4.26)`, `flip=1`, `scale=0.88`, `zdir=-1`, `skip0`;
- inner positive: `(49.95, -0.32, 4.06)`, `flip=-1`, `scale=0.62`, `zdir=1`, `skip1`;
- mid positive: `(53.70, 0.14, 5.93)`, `flip=-1`, `scale=0.68`, `zdir=1`, `skip2`;
- outer positive: `(55.90, 0.32, 4.28)`, `flip=-1`, `scale=0.66`, `zdir=1`, `skip0`.

### Front-axial inhabited clusters (`-Y` faces)

Added `axial_inhabited_cluster` under:

```text
ghost_ring_assembly/rings/open_habitat/architecture/terrace_rows/axial_inhabited_clusters
```

This reuses the exact same material palette already handled by `GhostRingLookdevShot.cs` (`assembly_hab_annex_worn`, `assembly_hab_annex_ivory`, `assembly_hab_utility_worn`, `assembly_hab_annex_cap_worn`, `assembly_city_point_window_warm`, `assembly_city_point_window_ivory`, `assembly_front_planter_tray_dark`, `assembly_front_planter_soil_dark`, `assembly_front_veg_mid_base`, `assembly_front_veg_mid_light`, `assembly_hab_relief_dark`), rotated to face `-Y` with radial gravity along `+X` and deck axis along `Z`, embedded `+0.04*scale` into `+Y` and including lower gusset brackets supporting the cantilevered catwalk.

Six sparse placements break up blank front `-Y` terrace faces without overlapping existing `deep_bay` footprints on any cohort (note that any two of `skip0/skip1/skip2` share 2 of 6 modules per ring):

- mid `b0` outer flank: `(54.38, -2.45, -3.38)`, `flip=1`, `scale=0.96`, `skip0`;
- mid `b0` inner flank: `(50.90, -2.45, -3.42)`, `flip=-1`, `scale=0.84`, `skip0`;
- mid `b2`: `(52.65, -0.52, 1.18)`, `flip=-1`, `scale=1.06`, `skip0`;
- mid `b1`: `(51.75, -1.88, -1.05)`, `flip=1`, `scale=0.90`, `skip1`;
- outer `b0`: `(53.84, -2.54, -2.74)`, `flip=1`, `scale=0.72`, `skip0`;
- inner `b2`: `(50.45, -1.34, 1.15)`, `flip=1`, `scale=0.88`, `skip1`.

## Diagnostic and correction notes

1. **Prior interrupted draft fixes preserved**: The earlier review-053 draft removed a flat full-height rear recess backing sheet that dominated the terminal wall, brought buried window inserts proud of their annex faces, and moved the planter tray/vegetation ahead of the upper block overhang so foliage is no longer occluded from the front.
2. **Cohort overlap and overhang correction**: Because `_hab_*_terrace_rots_skip0/1/2` each contain 4 of 6 modules per ring, placing clusters solely in a different `skip*` cohort does not prevent spatial collisions. All 6 terminal placements were shifted into verified non-overlapping, non-overhanging wall bays (eliminating the prior `mid_b` overhang and `mid_a`/`outer_a`/`inner_b` overlaps with rooms/secondary attachments). Likewise, the `mid_b0` axial clusters sit on the outer and inner flanks of `mid_deep_a` rather than colliding with it.
3. **Isolated prototype check**: `axial_inhabited_cluster(0,0,0,1,1)` compiled cleanly in strict critique mode (`V=723 F=1462 WT=ok NM=0 B=0 g=5 vol=2.781`, zero warnings) and its rendered front view confirmed cleanly exposed windows, planter tray, three green canopy clumps, catwalk deck, railing and gusset brackets.
4. **No diagnostic material residue**: Both `assets/sculta/ghost_ring_assembly_validation.sculta` and the compiled `build/sculta/ghost_ring_assembly_validation.glb` contain `0` occurrences of `diag_magenta` or `assembly_diag`.

## Validation evidence

Full repository strict Sculta sweep:

```bash
tools/validate_sculta_assets.sh
```

Result: exit status `0`; all 45 `.sculta` masters passed strict mode with zero `WT=(bad|fail)` or `NM=[1-9]`.

Current assembly compile (`build/sculta/ghost_ring_assembly_validation.glb`):

```text
OK [392.93ms] parts=10 insts=10809
```

Net instance-count change from review 052 (`10665`):

```text
+144 instances
+72 terminal inhabited cluster instances
+72 front-axial inhabited cluster instances
```

Current assembly critique warning totals:

```text
1    lint[WARN|CONTACT_CHECK_INCOMPLETE]
1160 lint[WARN|PART_INTERSECTION]   (+14 vs 1146 in review 052; intentional wall/service embedding)
42   lint[WARN|FLOATING_SHELL]      (unchanged from review 052 baseline)
1    lint[WARN|THIN_WALL]           (unchanged from review 052 baseline)
7    lint[WARN|GRAZING_GAP]         (unchanged from review 052 baseline)
0    inhabited_cluster/axial_cluster FLOATING_SHELL warnings
0    inhabited_cluster/axial_cluster THIN_WALL warnings
0    inhabited_cluster/axial_cluster GRAZING_GAP warnings
```

The contact checker still reaches its pair budget once (`CONTACT_CHECK_INCOMPLETE`), so exact intersection counts remain an order-of-magnitude proxy rather than a rigid target.

Unity ghost-ring lookdev (`tools/unity-validation/run_ghost_ring_lookdev.sh`) completed with exit status `0`:

```text
GhostRingLookdev tuned renderers=10819 slots=18149 material variants=921 aged meshes=2819 authored uv source meshes=464 (planar aging override)
```

Exact deltas from review 052: `+144` renderers, `+1584` slots, `+21` material variants, `+144` aged meshes.

Full-frame pixel diffs against review-052 (`f2bf75d`) baseline renders in `/tmp/ghost-ring-review052-ab/`:

```text
habitat_arc   changed_px(>8)=6687  changed_px(>24)=5342
openarc_close changed_px(>8)=1753  changed_px(>24)=1444
```

Screenshots inspected:

- `build/unity-validation/screenshots/ghost_ring_unity_habitat_arc.png`
- `build/unity-validation/screenshots/ghost_ring_unity_openarc_close.png`
- `build/unity-validation/screenshots/ghost_ring_unity_hero.png`
- `build/unity-validation/screenshots/ghost_ring_unity_iso.png`
- `build/unity-validation/screenshots/ghost_ring_unity_service_detail.png`
- `build/unity-validation/screenshots/ghost_ring_unity_armor_detail.png`

Temporary A/B comparison crops inspected (`/tmp/review053_final_central_ab.png`, `/tmp/review053_final_openarc_ab.png`) and isolated prototype render (`/tmp/axial-cluster-proto.png`). They are local inspection artifacts only and are not committed.

## Visual assessment against Reference-01

Clear improvements:

- In `habitat_arc` and its central A/B crop, the sunlit peach `negZ` terminal wall now carries a full stepped two-tier cluster with exposed warm/ivory windows, roof caps, planter foliage and dark railing cleanly beside the recessed room volume.
- On the previously broad blank tan front `-Y` face (`mid_b0`), `mid_axial_b0_outer` is unmistakably readable directly above the service rail: dark planter tray, three green vegetation clumps behind the railing, stepped annex masses, warm/ivory windows and dark gusseted catwalk. `mid_axial_b0_inner` breaks up the upper inner flank, and `mid_axial_b2` adds depth and glowing windows into the shadowed bay further right.
- In `openarc_close`, the stepped clusters populate previously empty terrace faces on the mid-right and far open-arc bays without clipping or oversized silhouettes.
- In `service_detail`, the new foliage and architectural clusters integrate plausibly among the red/copper pipe runs and planter strips. `armor_detail` shows zero regression on the outer armor plates.

Remaining major gaps:

1. In wide framing (`hero` and `iso`), the improvement remains modest; broad spans of terrace walls and the outer armor shell still read comparatively clean and flat compared to `references/01-Ghost-Fleet.png`.
2. The outer continuous armor shell still lacks convincing low-frequency grime/streaking, rust drip paths and worn paint breakup at hero distance.
3. The clusters are still sparse, proxy hard-surface volumes without interior furnishing, doors, flexible cables/cloth, fine rail perforation or glass reflections.
4. Earth atmosphere/cloud layering and harsh cinematic directional contrast remain validation-preview approximations rather than Reference-01 lookdev.

## Recommended next pass

1. Prioritize a validation-material grime/streaking and tonal breakup pass on the continuous outer armor shell (which dominates `hero`, `iso` and `armor_detail` far more than additional small habitat props).
2. Add broader scaffold walkways or connecting bridges/vertical riser ladders spanning between neighboring terrace clusters on the remaining large open-arc wall fields.
3. Continue keeping new hard-surface geometry strictly non-overlapping across `skip0/skip1/skip2` and verified with isolated prototypes before full renders.
