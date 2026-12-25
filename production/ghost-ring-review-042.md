# Ghost-ring review 042 — deeper inhabited bay and radial pod witnesses

Date: 2026-12-25
Branch: `modeling/ghost-ring`

## Scope

This pass continues from `production/ghost-ring-review-041.md`. After the spoke and cage structure was slimmed, the open arcs exposed a more fundamental problem: much of the inhabited ring interior still reads as flat pressure-wall/substrate with thin surface relief, while Reference-01 has inhabited masses that step toward the ring void and overlap one another in depth.

The work remains validation-proxy geometry. It does not claim final architectural layout, circulation, final balcony design or production-quality facade articulation.

## Geometry changes

### Deep axial inhabited bays

Added six cohorted deep-bay instance systems across the inner, mid and outer terrace rows. Each bay is a connected cluster containing:

- two occupied annex volumes;
- a heavier cap/sunshade mass;
- shallow dark recesses and warm/ivory slit windows;
- a utility block;
- a bent service/support line.

These bays protrude through the ring-depth direction and are distributed with the existing terrace skip-cohort rotations so they do not repeat at every identical terrace position.

### Radial inhabited pods

Added six radial-pod instance systems, now covering every open habitat module for the inner, mid and outer terrace rows. Each pod is a connected validation mass containing:

- an embedded root volume;
- a larger nose volume stepping toward the ring void;
- recessed warm/ivory slit windows;
- a cap mass;
- utility/root hardware;
- a bent support line.

The pod noses were deliberately extended farther inward after visual inspection showed that the first small versions were almost entirely swallowed by the existing urban masses.

## Direction diagnostic

A temporary red-material diagnostic was used to test whether the radial pods were actually exposed in the Unity cameras. The diagnostic was not retained. It showed that:

- negative radial protrusion is the visible direction toward the ring void;
- positive radial protrusion is almost completely embedded in the existing terrace/high-rise masses;
- small pods are mostly occluded even when correctly oriented, so the nose volume must project farther than the surrounding facade substrate;
- the close habitat crop still inspects many opposite-facing facade surfaces, so these inward-facing pods do not solve every flat wall visible there.

The production colors were restored before validation and commit.

## Validation evidence

Full Sculta validation command:

```bash
tools/validate_sculta_assets.sh
```

Result: exit status `0`; strict compile succeeded for all assets; no strict `WT` failure or nonzero `NM` count was found.

Current assembly compile:

```text
OK parts=10 insts=9749
```

The instance-count increase from review 041 is `+180`: 72 deep-bay instances and 108 radial-pod instances.

Current assembly critique warnings:

```text
1    lint[WARN|CONTACT_CHECK_INCOMPLETE]
1079 lint[WARN|PART_INTERSECTION]
42   lint[WARN|FLOATING_SHELL] total pre-existing warning count
12   lint[WARN|THIN_WALL] total pre-existing warning count
0    new deep-bay/radial-pod FLOATING_SHELL or THIN_WALL warnings
```

The intersection count increased because the new inhabited masses intentionally overlap existing terrace/high-rise/deck proxies as embedded construction. This remains the documented validation-proxy warning category, not a claim of clean final contact modeling. The contact checker still reaches its pair budget once, so the exact count is not a stable quality metric.

Unity ghost-ring lookdev completed with editor exit status `0`:

```text
tuned renderers=9759 slots=13845 material variants=827 aged meshes=2373 authored uv source meshes=424 (planar aging override)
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

- hero views now carry additional small inhabited silhouettes along the inward-facing open arcs rather than relying only on flat window backing and garden strips;
- the radial pods create some real foreground/background overlap at the inner edge of the habitat massing;
- deep axial bays add heavier occupied-volume witnesses instead of more paper-thin facade plates;
- the additions are cohorted and parametric rather than one-off pasted blocks.

Remaining major gaps:

1. The close habitat crop still contains large flat tan/orange facade fields. These are mostly opposite-facing or embedded surfaces; the inward-stepping pods do not solve them.
2. Continuous terrace backing planes and continuous lattice strips still flatten the inhabited wall. A future pass should segment/step those substrates rather than only adding objects in front of them.
3. Balcony logic is still symbolic. The current bays/pods are validation silhouettes, not credible final inhabited balconies, railings or terraces.
4. Dense black service/cage detail still competes with the architecture in close views.
5. Hoop-direction armor seams, cavity chipped edges/interior pipes, primitive spine ends, final material wear and final lighting remain unresolved.

## Recommended next pass

1. Break or patch selected long hoop-direction armor seams where they cross large replacement plates.
2. Add irregular cavity edge chips and interior pipe stubs around the missing armor plates.
3. Segment and radially step selected terrace backing/lattice strips; then add separate positive-face/opposite-face facade relief where the close habitat camera actually exposes those surfaces.
4. Rebalance fill lighting and dark structural-metal response so shadows stay dimensional rather than pure black.
