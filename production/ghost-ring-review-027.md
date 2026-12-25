# Ghost-ring review 027 — trussed open frames, roof relief and denser garden continuity

Date: 2026-12-25
Branch: `modeling/ghost-ring`

## Scope

This pass continues directly from `production/ghost-ring-review-026.md` and remains unpolished validation/lookdev work. It targets three connected readability problems:

1. deep open-frame mullions behaved like solid black radial plates in close/oblique views;
2. tower masses still lacked enough non-emissive architectural silhouette;
3. vegetation remained a few isolated blobs rather than continuous planted terrace mass.

## Geometry changes

### Open rim frames are now trussed mullions

The deep solid mullions inside `_open_outer_rim_frame_proto` and `_open_inner_rim_frame_proto` were replaced with reusable tubular depth trusses:

- two axial longerons per mullion;
- cross rungs through the ring depth;
- alternating diagonal braces;
- three trussed mullion stations retained at the original `-9/0/+9 degree` positions.

The front/rear hoop sheets and narrow center hoop remain solid structural flanges. The open cage is intentionally still a cage, but the deep radial dividers no longer form large unbroken plate surfaces when seen obliquely.

This is an important structural-language correction: the previous version exposed interiors but used slab-like dividers that visually contradicted the lightweight lattice intent.

### Habitat roof/facade relief

Added non-emissive architectural detail to the inner/mid/outer tower families:

- dark vertical facade fins on the radial faces;
- overlapping rooftop/service box unions protruding beyond the roof datum;
- all detail instances reuse the same `_hab_*_tower_rots` arrays as the tower bodies.

These are still simple hard-surface masses. They do not make the towers architecturally convincing, but they give the validation renders additional depth cues independent of window emission.

### Secondary vegetation canopy

Added secondary offset instances of the inner/mid/outer light canopy clumps. The angular offsets alternate so the new clumps fill adjacent portions of the existing open arcs rather than simply enlarging each original clump.

Unity material classification now also treats `_garden` substrate materials as vegetation. This was a real classification bug: the long curved garden-bed strips existed in geometry but were not receiving the vegetation material response, leaving most planted area dark/gray instead of green.

## Validation evidence

Full Sculta validation command:

```bash
tools/validate_sculta_assets.sh
```

Result: exit status `0`; strict compile succeeded for all assets; no strict `WT` failure or nonzero `NM` count was found.

Current assembly compile:

```text
OK parts=10 insts=5603
```

Current assembly critique warnings:

```text
1  lint[WARN|CONTACT_CHECK_INCOMPLETE]
1382 lint[WARN|PART_INTERSECTION]
```

The warning count increased from `1357` because rooftop/service details and secondary canopy clumps intentionally intersect surrounding proxy architecture/vegetation. These remain documented assembly-scale embedded hard-surface intersections, not contact-clean production geometry.

Unity ghost-ring lookdev completed with editor exit status `0`:

```text
tuned renderers=5613 slots=6684 material variants=634 aged meshes=1968 authored uv source meshes=419 (planar aging override)
```

Screenshots inspected:

- `build/unity-validation/screenshots/ghost_ring_unity_iso.png`
- `build/unity-validation/screenshots/ghost_ring_unity_hero.png`
- `build/unity-validation/screenshots/ghost_ring_unity_reference_axis.png`
- `build/unity-validation/screenshots/ghost_ring_unity_openarc_close.png`
- `build/unity-validation/screenshots/ghost_ring_unity_tank_close.png`

## Visual assessment against Reference-01

Improvements:

- deep frame dividers now have a more credible truss language in close views;
- rooflines and tower faces have slightly more non-emissive depth;
- garden substrate now contributes visible green instead of being misclassified as generic dark material;
- small canopy clusters are more frequent in hero/axis views.

Remaining major gaps:

1. The interior still reads as black rectilinear infrastructure at wide scale. The truss conversion helps locally but does not solve the overall tonal hierarchy.
2. Vegetation is still far too sparse. Reference-01 has broad continuous layered green terraces; this model has intermittent strips and isolated canopy clumps.
3. Habitat blocks remain rectangular and flat. Roof/fins help but balconies, awnings, side windows and varied facade depth are still missing.
4. Warm service lines and practical-light pools remain oversized/too continuous in closeups.
5. The ring armor grid is too regular and noisy; Reference-01 has larger, more irregular plates with selective damage and rust.
6. Black spokes and cage members still dominate the silhouette because interior architecture does not occlude them sufficiently.
7. The Earth backdrop remains a simple saturated blue disc with broad procedural cloud streaks.

## Recommended next pass

1. Tune validation lighting/post to preserve shadow detail: lower contrast crushing and/or add controlled interior fill rather than relying on black cage silhouettes.
2. Make garden terraces broader and denser in geometry, especially continuous multi-row green masses around the inner radius.
3. Add small repeating side-window and balcony/awning relief to tower/cluster families without relying on emissive surfaces.
4. Reduce oversized continuous orange service-line reads; break them into segmented cable/pipe runs.
5. Vary armor-panel sizes and replacement patches so the exterior shell is less like a regular masonry grid.
