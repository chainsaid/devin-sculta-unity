# Ghost-ring review 038 — service-line ferrules, hoop standoffs and uneven bundles

Date: 2026-12-25
Branch: `modeling/ghost-ring`

## Scope

This pass continues from `production/ghost-ring-review-037.md` and refines the irregular red/copper service routing added in review 036. The bent paths were visually successful, but close inspection showed three remaining proxy artifacts: sharp elbow points had no hardware explanation, junction boxes still read as partly floating masses, and most service routing was single isolated wire/pipe rather than installed bundled utilities.

The work remains assembly/validation scale. It does not claim production pipe hangers, flexible-cable simulation, plumbed manifold logic or final decals.

## Geometry changes

### Elbow ferrules at major jogs

Added short thickened tube ferrules at the largest radial jogs rather than placing a collar at every control point:

- five red-service ferrules emphasize the strongest inner-line bends;
- six copper-service ferrules emphasize the strongest outer-line bends;
- each ferrule is a short tangent segment overlapping the parent pipe, so it reads as hardware rather than a loose decorative bead;
- ordinary clamp segments remain unchanged, preserving the smaller irregular clamp rhythm from earlier passes.

### Hoop standoffs and junction-box mounts

Added sparse support ties back to the existing front inner/outer hoop structure:

- red service supports target the front inner hoop near radius `48.43`;
- copper service supports target the front outer hoop near radius `59.62`;
- branch endpoint junction boxes receive their own short ties back to the same edge hoops;
- support feet were kept small so they do not become large spherical ornaments;
- support metal is slightly brighter than the pipe/cable material so the standoffs read as intentional mounting hardware in close views.

An initial mid-hoop support experiment produced long straight radial lines crossing the inhabited facade. That was visually too spider-like and was revised to fewer edge-hoop standoffs before this checkpoint.

### Uneven parallel service bundles

Added short companion runs beside selected red and copper services:

- two red companion sections use small radial/axial separation changes rather than constant offsets;
- two copper companion sections do the same on the outer service line;
- short cross-tie straps connect parent and companion pipes at sparse positions;
- the companions are thinner than the parent lines, so they read as secondary cable/pipe members rather than duplicated main utilities.

## Validation evidence

Full Sculta validation command:

```bash
tools/validate_sculta_assets.sh
```

Result: exit status `0`; strict compile succeeded for all assets; no strict `WT` failure or nonzero `NM` count was found.

Current assembly compile:

```text
OK parts=10 insts=9634
```

Current assembly critique warnings:

```text
1  lint[WARN|CONTACT_CHECK_INCOMPLETE]
1009 lint[WARN|PART_INTERSECTION]
2  service-line part-level FLOATING_SHELL warnings
```

The two service-line floating-shell warnings are consistent with the intentionally segmented service spans and separate equipment pieces inside each unioned prototype. They are not strict watertightness failures. The intersection count remains in the documented intentional embedded-proxy range; service supports, collars, bundles and junction hardware intentionally intersect parent pipes/hoops or simplified host structure. The contact checker still reaches its pair budget once, so the exact total is not a stable quality metric.

Unity ghost-ring lookdev completed with editor exit status `0`:

```text
tuned renderers=9644 slots=12454 material variants=778 aged meshes=2159 authored uv source meshes=424 (planar aging override)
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

- the strongest pipe bends now have visible thickened hardware instead of unexplained sharp corners;
- selected red/copper sections read as small bundled utilities rather than single graphic wires;
- bundle separation changes along the run, avoiding a perfect constant-spacing double line;
- endpoint boxes have at least a proxy physical relationship to the hoop structure;
- edge-hoop standoffs are less visually disruptive than the discarded long mid-hoop radial ties;
- the dedicated service-detail view now shows a more credible mixture of pipe, clamp, junction, support and bundle shapes.

Remaining major gaps:

1. The pipe paths still bend more sharply than rigid large-diameter pipe in several places. Some should become flexible cable, while others need larger-radius elbow assemblies.
2. The support ties are still simple straight/slightly kinked proxy rods; real hangers need saddle clamps, bolted feet and clearer attachment plates.
3. Junction boxes remain visually dark and cube-like; they need lids, cable glands, fasteners and mounting rails.
4. Parallel bundles are still short and sparse. They should occasionally dive behind deck plates or rejoin the parent line instead of running as isolated companions.
5. Long continuous radial armor seams, cage dominance, facade depth, primitive spine ends, tank microdetail and final material/lighting remain larger unresolved gaps.

## Recommended next pass

1. Break continuous radial armor seams and add a few bent/partially detached plate fragments around the new missing-tile cavities.
2. Reduce black cage/lattice dominance by selectively thinning or visually receding secondary members while preserving structural depth.
3. Continue tank cradle/manifold microdetail and larger equipment silhouettes.
4. Add small cable glands/mounting rails to service junction boxes only after the larger armor/cage silhouette work.
