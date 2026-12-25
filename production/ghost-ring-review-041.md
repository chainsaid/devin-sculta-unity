# Ghost-ring review 041 — lighter, sparser spoke and cage structure

Date: 2026-12-25
Branch: `modeling/ghost-ring`

## Scope

This pass continues from `production/ghost-ring-review-040.md` and addresses the black scaffold/cage dominance visible in the hero and open-arc close cameras. Earlier passes had already staggered the spoke webs, but the assembly still used six broad square-truss spokes per ring. In close views the overlapping radial trusses read as black construction scaffolding and occluded the inhabited ring interiors.

The work remains validation-proxy geometry and validation-side material tuning. It does not claim final structural engineering, production truss topology or final lighting.

## Geometry changes

### Spoke count and truss section

The main radial spoke system was reduced and slimmed:

- five broader spokes per ring instead of six;
- per-ring angular offsets remain staggered so the three rings do not form identical radial patterns;
- truss half-width reduced from `1.00` to `0.78` in the local spoke cross-section;
- longeron radius reduced from `0.24` to `0.17`;
- hoop radius reduced from `0.15` to `0.11`;
- diagonal web radii reduced to `0.082`/`0.088`.

The spokes remain continuous structural trusses with four longerons, hoops and staggered webs. This is not a removal of the radial support system.

### Open-arc cage/depth ties

The open-habitat depth ties and outer cage diagonal ties were moderately slimmed:

- depth-tie radius `0.095 -> 0.080`;
- cage-diagonal radius `0.105 -> 0.086`.

These members remain present to preserve internal depth and construction layering.

## Unity validation material tuning

Primary worn structure and secondary lattice validation materials were lifted and made less metallic:

- primary structure color lift increased and metallic range reduced;
- secondary lattice lift increased more strongly and metallic range reduced.

This is validation-only painted/worn-metal tuning. It is intended to keep structural members readable as gray/brown metal rather than turning every shadowed member into a pure black silhouette. It does not solve final lighting or ambient occlusion.

## Validation evidence

Full Sculta validation command:

```bash
tools/validate_sculta_assets.sh
```

Result: exit status `0`; strict compile succeeded for all assets; no strict `WT` failure or nonzero `NM` count was found.

Current assembly compile:

```text
OK parts=10 insts=9569
```

The instance-count reduction from review 040 is primarily the removal of one repeated spoke layer per ring across the 30 instanced spoke-member families.

Current assembly critique warnings:

```text
1  lint[WARN|CONTACT_CHECK_INCOMPLETE]
1046 lint[WARN|PART_INTERSECTION]
0  new spoke/cage FLOATING_SHELL warnings
0  new spoke/cage THIN_WALL warnings
```

Intersections remain in the documented embedded-proxy warning category. The contact checker still reaches its pair budget once, so the exact count is not a stable quality metric.

Unity ghost-ring lookdev completed with editor exit status `0`:

```text
tuned renderers=9579 slots=12405 material variants=787 aged meshes=2193 authored uv source meshes=424 (planar aging override)
```

Screenshots inspected:

- `build/unity-validation/screenshots/ghost_ring_unity_iso.png`
- `build/unity-validation/screenshots/ghost_ring_unity_hero.png`
- `build/unity-validation/screenshots/ghost_ring_unity_reference_axis.png`
- `build/unity-validation/screenshots/ghost_ring_unity_openarc_close.png`
- `build/unity-validation/screenshots/ghost_ring_unity_habitat_arc.png`
- `build/unity-validation/screenshots/ghost_ring_unity_service_detail.png`
- `build/unity-validation/screenshots/ghost_ring_unity_armor_detail.png`
- `build/unity-validation/screenshots/ghost_ring_unity_tank_close.png`

## Visual assessment against Reference-01

Improvements:

- open-arc close views have visibly more negative space around the radial supports;
- individual spoke trusses remain legible, but no longer form the same dense wall of parallel black scaffolding;
- the three rings have less repetitive radial alignment because the five-spoke pattern is staggered by ring;
- hero views preserve the central spine/ring structural relationship while allowing more of the inhabited terraces and service detail to remain visible;
- slimmer open-arc cage ties reduce the security-grille read without deleting the exposed construction layer.

Remaining major gaps:

1. Shadowed structural metal still reads very black in places; this needs lighting/fill/oxide treatment rather than further geometric thinning.
2. Some ring interiors now reveal how empty the negative space is; the next quality gain should come from architecture/greeble density and depth, not simply removing more structure.
3. Five spokes per ring is a validation compositional choice, not final engineering; attachment logic to bulkheads remains approximate.
4. Facade depth, primitive spine ends, rear armor regularity, cavity edge damage, hoop-direction seam regularity and final material/lighting remain unresolved.

## Recommended next pass

1. Add deeper/thicker facade relief and mid-scale inhabited-structure silhouettes inside the open arcs, now that the spokes occlude less of them.
2. Break or patch selected long hoop-direction armor seams where they cross large replacement plates.
3. Add irregular cavity edge chips and interior pipe stubs around the missing armor plates.
4. Rebalance fill lighting and dark structural-metal response so shadows stay dimensional rather than pure black.
