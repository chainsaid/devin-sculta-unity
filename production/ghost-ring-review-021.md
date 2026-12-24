# Ghost-ring review 021 — first reusable validation aging/UV pipeline experiment

Date: 2026-12-25
Branch: `modeling/ghost-ring`

## Scope

This pass begins the material/lookdev infrastructure recommended by `ghost-ring-review-020.md`. It does not change Sculta geometry. Instead it establishes a first reusable validation-side procedural aging utility and applies it to the Reference-01 ghost-ring diagnostic render.

The purpose is not final texturing. It is to determine whether a maintainable validation-side UV/procedural-grime route can make the Sculta GLB readable despite the current lack of authored UVs.

## Implementation

Added:

- `tools/unity-validation/Editor/ValidationProceduralAgingUtility.cs`

The utility currently provides two reusable operations:

1. `CreatePlanarUvMesh` — clones a mesh and creates deterministic dominant-axis planar UVs from local vertex positions/normals;
2. `CreateGrimeTexture` — creates a tileable domain-warped grayscale/warmth grime texture with large blotches, medium patches, multidirectional stains and restrained fine breakup.

`GhostRingLookdevShot.cs` now uses this utility selectively rather than applying more one-off color jitter:

- heavy low-amplitude grime for armor/hull/patch/plate materials;
- medium grime for spine casing, tanks, collars and dome-like equipment;
- subtle grime for trusses, frames, ribs, facade substrates, decks and habitat masses;
- no aging for windows, lights, vegetation or small emissive details.

The first experiment used stronger grime and immediately read as marble/camouflage on the spine and armor. It was reduced before acceptance to:

```text
heavy amplitude  0.16
medium amplitude 0.12
subtle amplitude 0.08
```

Material variants also receive deterministic texture offsets/tile variation. Mesh UVs are cloned per source mesh and quantized UV scale, so shared prototype meshes are not needlessly duplicated for every instance.

One Unity 6000 compile issue occurred: `Object.GetInstanceID()` is obsolete and treated as an error in this project. The mesh-cache key now uses `GetEntityId()` instead.

## Visual result

The inspected hero and open-arc closeups now show restrained surface mottling on:

- ring armor tiles;
- tapered spine ends;
- cylindrical spine casing;
- service panels;
- selected habitat/deck masses.

This is a meaningful improvement over flat uniform ivory/dark material. It helps especially on the closeup spine casing and end cone, which previously looked like clean primitive surfaces.

However it is still only a first diagnostic material experiment:

1. The grime affects albedo only; there is no matching roughness, normal, AO, edge-wear or rust/decal layer.
2. Dominant-axis planar UVs are approximate and can stretch on curved cylinders/cones or diagonally oriented faces.
3. Shared prototype meshes share local UV layouts, so repetition is still possible even though material instances receive offsets.
4. The pattern is non-directional and does not yet follow panel edges, fasteners, water/dust flow directions or damage history.
5. The axis view remains overly blue because lighting/rim/ambient treatment is separate from this albedo experiment.
6. The grime is intentionally restrained; it does not yet deliver the strong damaged/aged contrast of `01-Ghost-Fleet.png`.

## Validation evidence

Unity command:

```bash
tools/unity-validation/run_ghost_ring_lookdev.sh
```

Result:

```text
runner_status=0
GhostRingLookdev tuned renderers=4307 slots=5306 material variants=536 aged meshes=1660
```

Rendered outputs inspected:

- `build/unity-validation/screenshots/ghost_ring_unity_iso.png`
- `build/unity-validation/screenshots/ghost_ring_unity_hero.png`
- `build/unity-validation/screenshots/ghost_ring_unity_reference_axis.png`
- `build/unity-validation/screenshots/ghost_ring_unity_openarc_close.png`

No Sculta source changed in this pass, so no new geometry strict state is claimed here. The immediately preceding full validation baseline remains review 020:

```text
batch_status=0
WT bad count: 0
NM nonzero count: 0
assembly insts=4297
```

## Decision

Accepted as a local infrastructure checkpoint. Recommended next pass:

1. use this aging pipeline while continuing geometry work rather than adding more per-material ad-hoc color exceptions;
2. add tank cradle frames/manifolds and make the protruding vessels structurally believable;
3. reduce the black lattice dominance through selective material hierarchy and possibly lighter edge/highlight treatment;
4. investigate whether Sculta `unwrap()` can export authored UVs for future hero assets, using a small controlled test before committing to a pipeline;
5. extend validation aging later from albedo-only modulation toward roughness/mask variation, but only after the UV route is proven.
