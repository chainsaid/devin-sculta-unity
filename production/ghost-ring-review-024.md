# Ghost-ring review 024 — armor shards, visible vegetation scale, practical-light correction and spine greeble density

Date: 2026-12-25
Branch: `modeling/ghost-ring`

## Scope

This pass continues from `production/ghost-ring-review-023.md` and targets four visible mismatches against `references/01-Ghost-Fleet.png`:

1. the open cage still read as a regular scaffold with too little broken armor coverage;
2. the inhabited arcs had almost no readable park/vegetation scale at assembly distance;
3. warm practicals were either effectively invisible or, after a first correction, far too red and broad;
4. the long spine still read as a smooth pressure tube with insufficient bolted-on equipment.

## Geometry changes

### Partial armor shards

Added three families of partial curved armor shards over selected open-frame bays:

- light front-edge shards;
- mid-tone rear-edge shards;
- darker mid-depth shards.

They cover only portions of individual bays and are irregularly distributed across the three rings. The open outer rim remains an open cage; this is not a return to the rejected solid tire sidewall. The intention is to suggest missing/damaged hull plating and interrupt the repetitive rectangular cage rhythm.

Candidly, the shards are still simple curved rectangular panels. In some hero angles they can read as large pale stickers rather than broken armor. They need chipped silhouettes, edge thickness variation and grime/streaking before they can be considered production-like damage.

### Vegetation scale

The park/vegetation layer was enlarged toward physically meaningful assembly scale:

- continuous garden beds were widened tangentially and thickened;
- vegetation canopy boxes were scaled roughly toward large-shrub/tree size and spread farther along the beds;
- validation vegetation color/value was raised so the green layer does not disappear entirely in shadow.

The result is visible in closeups as small green masses, but it is still far too sparse and blocky to reproduce Reference-01's lush layered park terraces. This is a scale/readability correction, not final vegetation modeling.

### Spine pressure vessels and equipment

Spine pressure vessels were enlarged from radius `1.25 m` to `1.45 m`, with matching dome/collar size adjustments. Their validation material was shifted away from very dark copper toward worn reflective ochre/gold.

Added dense spine casing greebles:

- 24 small shallow service boxes at varied axial stations and clocking angles;
- 16 radial canister/valve forms embedded into the casing and projecting outward;
- these supplement the larger service modules added in review 023.

The spine now shows more visible bolted-on silhouette interruption in hero and close views. It still has large smooth casing runs and lacks the reference's dense pipe manifold clusters, asymmetrical equipment saddles, tank support trusses and end-stage industrial complexity.

## Lighting and material validation

### HDRP practical correction

The previous warm practical intensity values were far too low for HDRP physical light units. A first correction made them visible but flooded entire ring interiors with saturated red-orange light. The final pass therefore:

- moved practicals from the central open void into the inhabited annulus itself;
- reduced range from `34 m` to `18 m`;
- softened the color from deep orange-red toward warm amber;
- used moderate intensity values rather than the initial extreme test values.

The current lighting is a better validation balance: inhabited architectural masses and strip/window details are readable without the whole ring appearing to be on fire. It is still not final lighting; there is no physically correct sunlight occlusion strategy, bounce system or interior lighting design.

### Grime balance

Procedural validation grime was rebalanced away from large square blotch dominance and toward broader directional streaking:

- lower blotch/patch weights;
- stronger multidirectional streak contribution;
- slightly higher heavy-armor grime amplitude;
- paired metallic-roughness masks use the same revised dirt distribution.

The change is intentionally restrained. At current camera distances the armor still reads cleaner and flatter than Reference-01. The validation pipeline remains missing true panel-edge grime, directional runoff, rust/decal layers and object-specific wear masks.

## Validation evidence

Full Sculta validation command:

```bash
tools/validate_sculta_assets.sh
```

Result: exit status `0`; every asset compiled under `--strict`; the script's watertight/non-manifold guard found no `WT` failure or nonzero `NM` count.

Current assembly compile:

```text
OK parts=10 insts=5037
```

Remaining assembly critique warnings:

```text
1  lint[WARN|CONTACT_CHECK_INCOMPLETE]
1405 lint[WARN|PART_INTERSECTION]
```

The intersection count increased because larger vegetation masses and additional spine equipment intentionally embed into adjacent validation geometry. These remain documented assembly-scale hard-surface intersections, not final contact-clean production geometry.

Unity ghost-ring lookdev completed with editor exit status `0`:

```text
tuned renderers=5047 slots=6118 material variants=600 aged meshes=1501 authored uv meshes=419
```

Screenshots inspected:

- `build/unity-validation/screenshots/ghost_ring_unity_iso.png`
- `build/unity-validation/screenshots/ghost_ring_unity_hero.png`
- `build/unity-validation/screenshots/ghost_ring_unity_reference_axis.png`
- `build/unity-validation/screenshots/ghost_ring_unity_openarc_close.png`
- `build/unity-validation/screenshots/ghost_ring_unity_tank_close.png`

## Visual assessment against Reference-01

Improvements:

- open-frame bays are less uniformly empty because partial armor shards interrupt some rectangular openings;
- practical-light placement now reveals inhabited massing without the previous red flood;
- enlarged garden/vegetation geometry is at least visible in closeups;
- spine tanks read more clearly as ochre/gold pressure vessels;
- small service boxes and radial canisters reduce the smooth-tube read of the spine;
- the axis view remains the best current composition and now shows a more layered inhabited interior.

Remaining major gaps:

1. Armor still lacks Reference-01's dense directional rust/grime streaks, chipped edges and small irregular repairs. The current patch/grain language remains too rectangular and validation-like.
2. Vegetation remains sparse, dark and blocky; the inhabited arcs are still predominantly gray architecture rather than green park terraces.
3. Terrace illumination is improved but still reads as isolated strips/dots at wide scale, not continuous layered city light.
4. The cage remains too rectilinear and thick in closeups. Armor shards help, but nonuniform bay structure and heavier interior occlusion are still needed.
5. Spine equipment density improved, yet the spine is still dominated by large smooth cylindrical casing runs.
6. Tanks are more golden but remain simple repetitive cylinders/caps. They need asymmetric clusters, saddle trusses, valve clusters and more convincing aged metal.
7. End tapers and masts remain primitive-adjacent silhouettes.
8. The model still lacks small-scale scale cues: antennas, dangling cables, maintenance lights, markings, tiny platforms and local damage.

## Recommended next pass

1. Add chipped/irregular shard edges or smaller shard fragments instead of larger clean rectangles.
2. Increase architectural height variation and vegetation occupancy inside the terrace crescents without covering the strip lights.
3. Add asymmetrical pipe manifolds and tank-support truss clusters near ring/spine intersections.
4. Break up end tapers with larger mounted equipment, cable loops and asymmetric antenna clusters.
5. Introduce a validation-only directional runoff/decal layer for armor panel edges rather than relying only on noise textures.
