# Ghost-ring review 022 — tank cradles, facade depth, authored-UV probe and neutral shadow treatment

Date: 2026-12-25
Branch: `modeling/ghost-ring`

## Scope

This pass continues the three directions identified after review 021:

1. make the exposed ring-mounted tanks structurally believable rather than loose capsules;
2. add non-emissive inhabited facade depth instead of more glowing surfaces;
3. test whether Sculta-authored UVs can participate in the validation aging pipeline;
4. reduce the false blue shadow cast and clarify primary/secondary structure in the Unity diagnostic.

## Geometry changes

### Ring-tank cradle/manifold layer

Added a cradle/manifold layer around the nine primary ring tanks:

- two curved/bent longitudinal cradle rails per primary tank;
- two crossmembers tying the rails back toward the rim;
- additional hoop straps at forward/rear tank stations;
- a small dark manifold/valve block;
- copper and red pipe runs connecting manifold, tank and rim service points.

The six paired auxiliary tank positions also received:

- an auxiliary hoop;
- a cradle rail;
- a copper manifold link back toward the primary manifold area.

These details are intentionally intersecting hard-surface assembly-scale witnesses. They make the tank silhouettes less like isolated pills, although the hardware remains too small to read clearly in wide shots.

### Terrace balcony depth

Added two small balcony/rail assemblies to each inner/mid/outer terrace-row family. They are dark or ivory non-emissive hard-surface slabs with a thin outer rail.

Purpose:

- break the flat continuous facade substrate;
- add inhabited architectural depth without reintroducing giant emissive rectangles;
- create small shadow-casting ledges in closeups.

These are still simplified proxy balconies, not final architectural rail systems.

## Authored UV probe

A controlled probe confirmed that Sculta `unwrap()` exports both `TEXCOORD_0` and `TANGENT` into GLB. The probe output contained:

```text
TEXCOORD_0 present
TANGENT present
uv charts=6 util=64.0% stretch=1.000 inv=0
```

Following that probe, authored LSCM unwrap was added to selected major ghost-ring prototype families:

- front inner/mid/outer curved armor tile prototypes;
- rear inner/mid/outer curved armor tile prototypes;
- spine front/mid/rear cylindrical casing tile prototypes;
- main spine casing and variant casing cylinders;
- primary and auxiliary ring-tank bodies.

The assembly GLB now has 22 mesh primitives with authored UVs/tangents. `GhostRingLookdevShot.cs` is hybrid-aware:

- meshes with authored UVs keep them;
- meshes without UVs still receive validation-side dominant-axis planar UV clones.

Latest Unity count:

```text
aged planar meshes=1424
authored uv meshes=419
```

This is an important pipeline proof, but not yet a final UV solution: Sculta LSCM atlases are normalized per part, so texel density is not physically consistent across objects of different sizes.

## Unity material/lighting hierarchy

The ghost-ring diagnostic material tuner now distinguishes:

- primary worn/bright structural steel;
- secondary dark lattice/web members;
- generic dark metal;
- matte ochre tank equipment.

The false blue cast was removed and the lighting direction was rebalanced for the exterior reference composition:

- ambient changed from strongly blue to nearer-neutral dark blue-gray;
- the key sun now strikes the reference-axis-facing side of the station;
- the opposite cool fill was desaturated and weakened so it reads as rough earthshine/bounce rather than a second blue sun.

This makes the reference-axis view much closer to Reference-01's sunlit off-white armor language. The older hero view is now intentionally darker because it looks at the opposite side; that is acceptable for this diagnostic harness because the axis view is the current reference-composition camera.

A dedicated tank closeup now renders:

```text
build/unity-validation/screenshots/ghost_ring_unity_tank_close.png
```

The first bottom-ring tank camera missed the intended equipment because glTF angular placement maps differently from the original source-angle intuition. It was moved to the upper central-ring tank cluster and now frames actual exposed tanks, cradle hoops, open lattice and inhabited arcs.

## Current visual comparison

Improvements:

- axis view no longer reads as a false navy-blue armor material; the camera-facing armor is now sunlit off-white/gray, materially closer to Reference-01;
- exposed tanks are easier to inspect and have visible banding/cradle hardware;
- armor and spine surfaces retain restrained grime instead of flat plastic color;
- primary/secondary structural separation is clearer in closeups;
- small balcony slabs begin to interrupt flat terrace facades.

Candid remaining problems:

1. The tanks still read too much like polished copper pipe segments. They need a more matte oxidized ochre finish, less saturated end caps, larger manifold blocks and more visible support trusswork.
2. Lightening primary structure improves readability but also makes the rectangular scaffold more visually dominant. The correct solution is probably architectural infill and more irregular structural spacing, not simply brighter cage material.
3. The balcony slabs are useful but sparse; they do not yet create Reference-01's dense inhabited terrace language.
4. Authored UV coverage is still limited to selected prototypes and normalized per part. It is a successful proof, not a production UV layout.
5. Grime remains albedo-only. There is no physically meaningful roughness variation, rust/decal layer or edge wear.
6. The ring armor still reads as large uniform tiles in shadow; damaged patch repairs remain too localized.
7. The foreground cage and spine trusses still produce dense black noise in several framings; the interior inhabited layers also remain too dark and sparse compared with Reference-01's stacked lit terraces.
8. The axis camera now has the right broad lighting direction, but the rings are still too uniformly armored and thick-rimmed. Reference-01 has more broken open sectors, nested construction layers and irregular equipment silhouettes.

## Validation evidence

Targeted assembly strict result before full validation:

```text
OK parts=10 insts=4504
WT=ok
NM=0
```

Full repository validation:

```bash
tools/validate_sculta_assets.sh
```

Result:

```text
batch_status=0
WT bad count: 0
NM nonzero count: 0
```

Assembly warnings:

```text
1 CONTACT_CHECK_INCOMPLETE
1225 PART_INTERSECTION
```

No `THIN_WALL`, `EXTREME_ASPECT`, `GRAZING_GAP` or `FLOATING_SHELL` hits in the final targeted strict log.

Assembly GLB inspection:

- 4642 nodes;
- 4514 mesh nodes;
- 215 mesh definitions;
- 5513 primitive nodes;
- 216 materials;
- 259 mesh primitives;
- 22 mesh primitives with authored UVs/tangents;
- no duplicate material names.

Unity command:

```bash
tools/unity-validation/run_ghost_ring_lookdev.sh
```

Result:

```text
runner_status=0
GhostRingLookdev tuned renderers=4514 slots=5513 material variants=553 aged meshes=1424 authored uv meshes=419
```

Inspected outputs:

- `ghost_ring_unity_iso.png`
- `ghost_ring_unity_hero.png`
- `ghost_ring_unity_reference_axis.png`
- `ghost_ring_unity_openarc_close.png`
- `ghost_ring_unity_tank_close.png`

`production/continuation.md` has been updated with the current ghost-ring branch state and the revised ring-specific next priorities.

## Decision

Accepted as a local checkpoint. Recommended next pass:

1. make the tank finish less copper-like and add larger, more legible support/manifold silhouettes;
2. attack the open-cage problem architecturally: irregular secondary framing, partial backing plates, cable trays and denser nonuniform infill rather than global brightening;
3. expand authored UV unwrap selectively to more hero prototypes while measuring mesh/memory cost;
4. experiment with roughness/mask modulation driven by the same grime texture rather than albedo-only aging;
5. add a closer inhabited-facade camera to judge balcony/window scale before adding more geometry.
