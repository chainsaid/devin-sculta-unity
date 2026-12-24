# Ghost-ring review 011 — open structural depth, spine mass and armor paneling

Date: 2026-12-24
Branch: `modeling/ghost-ring`
Validation command: `tools/validate_sculta_assets.sh`
Scope: Reference-01 ghost-ring/station exterior only. This review intentionally does not modify GF-731 hull, docking-tunnel, airlock/corridor, shared validation harness or summary files.

## Phase goal

The previous assembly still read too much like three smooth solid tires with small decorative openings. This phase makes a structural-level correction rather than adding more small greebles:

1. remove the hidden solid rear skin behind open habitat modules;
2. enlarge the open-module front apertures;
3. fill those apertures with layered deck/depth structure;
4. give the central spine credible pressure-hull mass;
5. break closed armor into visible manufactured panel fields.

## Assembly changes

`assets/sculta/ghost_ring_assembly_validation.sculta` now includes:

### Open-module structural depth

- Rear annular skin is now instanced only for closed/base and service-bay modules. The 12 open-habitat module positions no longer have a hidden continuous rear plate.
- The open front aperture cutter increased from approximately `7.60 × 18.40 m` to `9.00 × 22.00 m`, making the exposed structural zone much wider radially and circumferentially.
- Three cylindrical deck witnesses now occupy each open module through the ring depth:
  - inner dark deck at radius 50.45 m;
  - middle green-gray inhabited deck at radius 53.10 m;
  - outer worn deck at radius 55.75 m.
- Inner and outer axial ties connect front and rear structure through the 9.6 m ring depth.
- Existing open ribs, hoops, red/copper service lines, lit windows and green glass remain in place.

This changes the read from “decorative window in a solid torus” toward “inhabited structural cutaway built into the ring”.

### Spine mass

- Axial bay core radius increased from 1.05 m to 1.70 m.
- Four segmented armored casing sections were added around the spine bays.
- Four shorter/worn casing variants interrupt the smooth casing rhythm.
- Eight dark casing collars mark manufactured hull joints.
- The casing sections intentionally leave truss ends and equipment exposed rather than turning the spine into one continuous smooth pipe.

This addresses a major scale error in the previous proxy: the central spine was visually too thin relative to 60 m-radius rings.

### Closed armor paneling

- Closed/base and service-bay armor now uses raised panel subdivision witnesses:
  - inner and outer circumferential seam arcs;
  - radial seam strips split into inner/middle/outer bands;
  - seams follow the same irregular module map as the closed/bay rear skins.
- Open-habitat arcs do not receive these armor-only strips, avoiding impossible floating seams across exposed openings.
- The shared `_closed_bay_ats` / `_closed_bay_rots` and radial-seam transform lists keep the irregular distribution explicit but avoid duplicating long placement tables.

### Preview palette

The assembly preview palette was lightened toward aged off-white/gray. This is still only Sculta identification material, not final Unity lookdev.

## Validation

The full strict batch completed with exit status `0` after the final source refactor. The assembly evaluates as:

- strict status `0`;
- 1905 instance placements;
- 116 prototype families.

Across the strict batch:

- `WT` failure count: `0`;
- nonzero `NM` count: `0`.

Assembly critique warnings:

| Warning class | Count | Assessment |
|---|---:|---|
| `PART_INTERSECTION` | 1759 | Mostly pre-existing intentional spoke/truss crossings plus hard-surface embedding/contact overlaps in a very large proxy. |
| `CONTACT_CHECK_INCOMPLETE` | 1 | Pair budget reached; 4096 candidate pairs checked and at least 1687 skipped. Known large-assembly limitation. |
| `THIN_WALL` | 0 | none |
| `EXTREME_ASPECT` | 0 | none |
| `GRAZING_GAP` | 0 | none |

The panel seam strips initially triggered `THIN_WALL`/`EXTREME_ASPECT`; the final version uses larger hoop rods and three shorter radial seam bands, eliminating those warnings.

GLB inspection:

| Asset | GLB nodes | Mesh nodes | Unique meshes | Primitives | Materials | glTF size X × Y × Z | Duplicate materials |
|---|---:|---:|---:|---:|---:|---|---|
| `ghost_ring_assembly_validation` | 1943 | 1905 | 60 | 1965 | 53 | `129.888 × 143.120 × 165.400 m` | none |

## Actual preview inspection

Inspected images:

- `build/sculta/ghost_ring_assembly_paneled_test.png`
- `build/sculta/ghost_ring_assembly_close_crop.png`
- `build/sculta/ghost_ring_assembly_spine_close_crop.png`

Visual verdict:

- The open habitat zones now read as deep layered structure instead of a shallow hole in a solid tire.
- Contiguous open arcs still exist, but each module retains structural frames, so they do not become featureless voids.
- Closed armor is much less smooth because the circumferential/radial panel subdivision is visible at both overall and cropped distances.
- The central spine now has believable visual mass and no longer looks like a wire-thin stick supporting 60 m-radius rings.
- The casing segments are still too clean and cylindrical; they need longitudinal panel seams, attached conduits, equipment housings and asymmetric service boxes.
- The open habitat interiors are still simplified proxy layers: broad green/dark deck plates, cage-like ribs and service lines. They need denser secondary structure, recessed walkways, equipment footprints and varied occlusion before they can carry a close shot.
- Armor seams are raised geometric witnesses rather than true recessed manufactured grooves. They are appropriate for assembly proportion validation, but final detailed masters or Unity decal/trim treatment must refine them.

## Remaining gaps

1. Spine casing needs panel joints, conduits, brackets, access boxes and asymmetric equipment rather than smooth segmented cylinders.
2. Open habitat arcs need denser mid/background structure, not just three deck cylinders and front ribs.
3. Outer rim equipment still lacks convincing support frames, cable trays and plumbing connections.
4. Closed armor paneling needs material-value variation and eventual recessed/flush panel treatment rather than only raised witness strips.
5. The assembly remains a proportion/interface proxy; detailed masters must be revised to match these structural decisions.
6. Unity lighting/material validation is still required before judging final realism.

## Next executable steps

1. Add spine casing longitudinal seams, pipe runs, clamps and small asymmetric equipment boxes.
2. Add outer-rim cable trays and support frames for radiators, pallets and cargo canisters.
3. Add secondary depth ribs and partial bulkheads inside open habitat arcs.
4. Rework the detailed open habitat segment to remove its continuous rear cover consistently with this assembly decision.
5. Re-render overall and cropped assembly views and compare directly with Reference-01.
