# Ghost-ring review 040 — ring-tank cradle/manifold microdetail

Date: 2026-12-25
Branch: `modeling/ghost-ring`

## Scope

This pass continues from `production/ghost-ring-review-039.md` and strengthens the large ring-mounted pressure-vessel clusters. The previous tanks already had basic cradles, hoops and manifold pipes, but close inspection still read as smooth copper/ochre capsules inside a thin rectangular frame. Reference-01 uses clustered pressure vessels as dense mechanical silhouettes with valves, collars, access hardware, pipes and visibly constructed support cages.

The work remains validation-proxy geometry and validation-side material classification. It does not claim production pressure-system design, final valve mechanics, decals, scorching or physically routed plumbing.

## Geometry changes

### Primary vessel hardware

Added reusable detail systems instanced with the nine primary ring tanks:

- positive/negative end valve necks and small outlet blocks;
- a concealed internal validation stem so the two end hardware assemblies validate as connected proxy hardware;
- cross-spoked positive-end valve handles rather than thin torus geometry;
- circular/rectangular side access plates on a shallow continuous service backing strip;
- additional uneven hoop bands near the vessel ends and mid-body;
- longitudinal hoop retaining straps.

### Cradle silhouette

The existing rectangular tank support frame now has X braces on both the inner and outer frame planes. This makes the cage construction visible at normal assembly framing instead of reading only as parallel rails.

### Auxiliary bottle clusters

Added a smaller opposite-side bottle cluster for the six auxiliary-tank positions:

- squat cylindrical bottle with compressed spherical end caps;
- two uneven collar bands;
- a small top neck;
- a curved feed pipe back toward the main cradle.

These are intentionally sparse. They increase cluster depth without turning every tank location into an identical wall of cylinders.

## Unity validation material classification

The Unity lookdev classifier was updated so the new micro-bottle material stays in the oxidized-tank family and tank valves are treated as tank hardware. The oxidized tank body color correction is warmer and less blue than before. This is only validation tuning; the body sides still become very dark when turned away from the key light.

## Validation evidence

Full Sculta validation command:

```bash
tools/validate_sculta_assets.sh
```

Result: exit status `0`; strict compile succeeded for all assets; no strict `WT` failure or nonzero `NM` count was found.

Current assembly compile:

```text
OK parts=10 insts=9659
```

Current assembly critique warnings:

```text
1  lint[WARN|CONTACT_CHECK_INCOMPLETE]
1046 lint[WARN|PART_INTERSECTION]
0  new tank-detail FLOATING_SHELL warnings
0  new tank-detail THIN_WALL warnings
```

The intersection increase comes from intentional embedded tank valves, access plates, retaining straps, cradle braces and cluster hardware. These remain validation proxies intersecting simplified vessel/cradle shells. The contact checker still reaches its pair budget once, so the exact count is not a stable quality metric.

Unity ghost-ring lookdev completed with editor exit status `0`:

```text
tuned renderers=9669 slots=12495 material variants=787 aged meshes=2217 authored uv source meshes=424 (planar aging override)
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

- primary tank end caps no longer terminate as bare smooth domes;
- the positive-end valve/faucet hardware is visible in the tank close camera;
- X-braced cage sides make the support frame read as constructed equipment rather than a thin rectangular outline;
- uneven hoop bands and retaining straps give the cylinders more segmentation;
- the additional bottle clusters increase depth at several tank locations without overwhelming the main ring silhouette;
- wide hero views now show warmer small pressure-vessel clusters at the outer ring edges.

Remaining major gaps:

1. Tank body sides still often read nearly black in shadow; lighting and oxide balance need a dedicated material/lighting pass rather than more geometry.
2. The valve handles are simple cross-shaped validation proxies and can look faucet-like at close range.
3. Access plates/backing are still sparse and mostly visible only from favorable angles.
4. Pipe routing is representational, not a credible pressure-system manifold.
5. Black cage/lattice dominance, facade depth, primitive spine ends, rear armor regularity and final material/lighting remain larger unresolved gaps.

## Recommended next pass

1. Reduce black cage/lattice dominance by selectively thinning, brightening or visually receding secondary members while preserving internal depth.
2. Break or patch selected long hoop-direction armor seams where they cross large replacement plates.
3. Add irregular cavity edge chips and interior pipe stubs around the missing armor plates.
4. Rebalance tank lighting/oxidation after the cage pass so sunlit bodies can read warm ochre without losing dirty metal variation.
