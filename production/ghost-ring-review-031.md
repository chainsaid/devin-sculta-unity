# Ghost-ring review 031 — lighter lattice hierarchy and segmented service lines

Date: 2026-12-25
Branch: `modeling/ghost-ring`

## Scope

This pass continues from `production/ghost-ring-review-030.md`. It addresses two connected readability problems in the open habitat arcs:

1. black cage/spoke members still dominated several camera angles as dense graphic scaffolding;
2. the red/copper hoop services read as continuous rails rather than maintained pipe/cable runs.

The goal was not to remove the open structure. Reference-01 still depends on exposed spokes, hoops and derelict cage construction. The pass therefore uses selective thinning, lower secondary-member density and value separation rather than deleting the cages.

## Geometry changes

### Open cage and radial-spoke thinning

Reduced the visual weight of several secondary structural families:

- open-rim truss longerons, rungs and diagonal members are thinner;
- front/mid/rear open-habitat radial ribs are thinner in both cross-section dimensions;
- open depth ties and outer cage diagonal ties are thinner;
- primary radial spoke longerons, hoops and web members are moderately thinner.

### Spoke web density

The spoke web system no longer places both y-face and z-face diagonals in every radial segment. The validation assembly now uses a staggered subset:

- y-face webs in segments 0/2/4;
- z-face webs in segments 1/3.

This removes 90 repeated web instances from the assembly while retaining a legible structural rhythm. It is an assembly-scale simplification, not a statement that the final detailed spoke master should be structurally under-braced.

### Segmented service lines

The continuous inner red and outer copper service hoops were replaced with segmented arc-pipe runs:

- inner red service: four pipe segments per open module with small gaps and eight clamp collars;
- outer copper service: three longer pipe segments per open module with six clamp collars;
- pipe and clamp materials are now distinct face-level materials inside the unioned prototypes.

The copper clamp material was deliberately renamed away from `copper` so the Unity validation classifier does not incorrectly tint the clamps as copper pipe.

## Material/validation changes

- Open radial ribs, rear ribs and cage diagonals are now classified as secondary lattice rather than primary structure in `GhostRingLookdevShot.cs`.
- Spoke/open-lattice Sculta preview colors were lightened moderately and given slightly lower metallic values.
- This is still only validation-side value separation; final hierarchy must come from production materials, lighting and ambient occlusion.

## Validation evidence

Full Sculta validation command:

```bash
tools/validate_sculta_assets.sh
```

Result: exit status `0`; strict compile succeeded for all assets; no strict `WT` failure or nonzero `NM` count was found.

Current assembly compile:

```text
OK parts=10 insts=9539
```

Current assembly critique warnings:

```text
1  lint[WARN|CONTACT_CHECK_INCOMPLETE]
1016 lint[WARN|PART_INTERSECTION]
```

The intersection count remains in the documented intentional embedded-proxy range. The contact checker reaches its pair budget once; no floating-part failure was reported.

Unity ghost-ring lookdev completed with editor exit status `0`:

```text
tuned renderers=9549 slots=10656 material variants=672 aged meshes=1962 authored uv source meshes=431 (planar aging override)
```

Screenshots inspected:

- `build/unity-validation/screenshots/ghost_ring_unity_iso.png`
- `build/unity-validation/screenshots/ghost_ring_unity_hero.png`
- `build/unity-validation/screenshots/ghost_ring_unity_reference_axis.png`
- `build/unity-validation/screenshots/ghost_ring_unity_openarc_close.png`
- `build/unity-validation/screenshots/ghost_ring_unity_habitat_arc.png`
- `build/unity-validation/screenshots/ghost_ring_unity_tank_close.png`

## Visual assessment against Reference-01

Improvements:

- red/copper services now read as segmented runs with visible gaps/clamps rather than continuous rails;
- the segmentation is visible in the habitat-arc diagnostic view without relying on a shader trick;
- spoke/cage members are physically thinner and the radial spoke trusses are less uniformly dense;
- secondary lattice now has a clearer validation-material hierarchy than primary cradle/support structure;
- reference-axis and wide views retain the exposed structural skeleton while giving the inhabited ring slightly more visual room.

Remaining major gaps:

1. The improvement is directional, not sufficient: black spokes/cages still dominate the spine-dominated close view because many members overlap in near-grazing projection.
2. The validation material lightening is subtle in practice; shadowed metal still collapses toward black under the current simple lighting/reflection setup.
3. Service segmentation is still repetitive per module. Future work should vary segment lengths, clamp spacing, missing sections and local junction hardware.
4. Interior ecology remains far too weak compared with Reference-01. Green elements still read as isolated accents rather than layered inhabited terraces.
5. Large pale high-rise/terrace faces remain too blank in close view despite the new point windows.
6. Armor panel-size repetition, tank oxidation/manifold integration and Earth backdrop simplicity remain unresolved.

## Recommended next pass

1. Add stronger layered green terrace ribbons/planter strips directly on the visible open-cage terraces.
2. Vary vegetation height/edge coverage and tie it to balcony/window rows instead of leaving it as isolated canopy blobs.
3. If black spokes still dominate after the ecology pass, reduce spoke-plane count or use a dedicated validation fill/rim light rather than thinning geometry again.
4. Add irregular service junction boxes and occasional missing cable segments rather than making segmentation perfectly regular.
5. Continue tank oxidation/manifold integration after the inhabited interior reads more like Reference-01.
