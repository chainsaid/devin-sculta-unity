# Ghost-ring review 012 — open-arc inversion and exterior support systems

Date: 2026-12-24
Branch: `modeling/ghost-ring`
Validation command: `tools/validate_sculta_assets.sh`
Scope: Reference-01 ghost-ring/station exterior only. This review intentionally does not modify GF-731 hull, docking-tunnel, airlock/corridor, shared validation harness or summary files.

## Phase goal

Review 011 corrected the first solid-tire assumption, but direct comparison with `references/01-Ghost-Fleet.png` showed a deeper structural mismatch: the reference rings are not mostly closed annular plates with a few openings. Large portions of their inner annular zone are exposed inhabited structure, while the outer armored hoop remains continuous. This phase therefore makes a more radical assembly-level correction and also completes the first exterior-equipment support pass.

## Major structural changes

`assets/sculta/ghost_ring_assembly_validation.sculta` now uses this module distribution per ring:

| Module type | Previous count per ring | Current count per ring | Purpose |
|---|---:|---:|---|
| Closed/base armor | 5 | 4 | armored shell segments and panel fields |
| Service-bay armor | 3 | 2 | smaller local service openings |
| Structurally open habitat | 4 | 6 | large contiguous exposed inhabited arcs |

The open positions are not mechanically alternating:

- ring 0 has a four-module main open arc plus a two-module open pair;
- rings 1 and 2 each have a five-module main open arc plus one isolated open module;
- exact phases remain different per ring.

This is a deliberate inversion from a mostly-closed ring to a ring whose inner annular zone is substantially open, much closer to Reference-01.

## Open-habitat depth rework

The open arcs no longer use one front-plane cage of identical radial ribs. They now include:

- front radial ribs only near the exposed face;
- separate darker mid-depth ribs;
- rear radial ribs;
- two families of sloped depth braces crossing radially through the ring thickness;
- axial ties at inner and outer radii;
- staggered inner/mid/outer cylindrical deck spans rather than three identical shelves;
- small dark, green and ochre equipment/control masses at varied depths;
- red/copper service lines, lit windows and green glass panels retained at assembly-proxy scale.

The result is still a proxy, but the openings now contain structure through the full 9.6 m ring depth instead of a security-grille-like single layer.

## Bulkhead/frame correction

The 36 shared module-boundary end frames are now open structural frames rather than solid radial walls. A central opening is cut through each end frame, leaving inner/outer and front/rear frame material. This prevents every 30° module boundary from becoming a solid wall that blocks the open arcs.

## Armor surface variation

Closed armor now has:

- raised circumferential seam arcs;
- segmented radial seam strips;
- light patch plates;
- darker/worn patch plates.

These are still geometric witnesses rather than final recessed manufactured panels, but they break the formerly uniform gray armor fields and provide anchors for later Unity wear/decal treatment.

General lit/dark front-skin windows are now restricted to closed/base and service-bay modules. They no longer float across open habitat apertures.

## Spine and exterior-facility support pass

### Spine casing

The thickened spine casing introduced in review 011 now has:

- longitudinal dark pipes;
- darker copper service pipes;
- asymmetric access boxes;
- mid-length casing bands in addition to end collars.

The pipes and boxes are embedded into the faceted casing enough to avoid grazing-gap warnings.

### Radiators

The four large black radiator wings now have:

- outward-face perimeter frames;
- four support struts per panel connecting back toward the spine casing;
- crosswise ribs;
- longitudinal ribs.

They no longer read as unsupported flat rectangles.

### Outer-rim equipment

- Long and short antenna masts now extend back to radius 60.2 m instead of starting with a visible gap outside the ring.
- Each service pallet has four radial feet tying it into the outer rim.
- Each cargo canister has two smaller radial support feet.
- Fifteen short segmented cable-tray positions are clustered near equipment rather than forming a continuous torus line.
- Front and rear cable-tray variants use different axial offsets and dark/copper materials.

### Spoke readability

Spoke truss materials were darkened. The detailed spoke geometry remains intact, but at assembly scale it no longer visually dominates as a bright white wire nest.

## Validation

The full strict batch completed with exit status `0` after all edits in this phase. The assembly evaluates as:

- strict status `0`;
- 2199 instance placements;
- 145 prototype families.

Across the strict batch:

- `WT` failure count: `0`;
- nonzero `NM` count: `0`.

Assembly critique warnings:

| Warning class | Count | Assessment |
|---|---:|---|
| `PART_INTERSECTION` | 1531 | Primarily intentional hard-surface embedding/contact overlaps and pre-existing spoke/truss crossings. Count decreased despite the larger instance count after the open-frame correction. |
| `CONTACT_CHECK_INCOMPLETE` | 1 | Pair budget reached; 4096 candidate pairs checked and at least 1800 skipped. Known large-assembly limitation. |
| `THIN_WALL` | 0 | none |
| `EXTREME_ASPECT` | 0 | none |
| `GRAZING_GAP` | 0 | none |

GLB inspection:

| Asset | GLB nodes | Mesh nodes | Unique meshes | Primitives | Materials | glTF size X × Y × Z | Duplicate materials |
|---|---:|---:|---:|---:|---:|---|---|
| `ghost_ring_assembly_validation` | 2245 | 2199 | 79 | 2289 | 73 | `129.888 × 143.120 × 165.400 m` | none |

## Actual preview inspection

Inspected images:

- `build/sculta/ghost_ring_assembly_current.png`
- `build/sculta/ghost_ring_assembly_current_close.png`
- `build/sculta/ghost_ring_assembly_depth_quad.png`
- `build/sculta/ghost_ring_depth_front_crop.png`

Visual verdict:

- The front projection now shows large multi-module open arcs rather than isolated small windows.
- In the iso view, the ring still reads as an armored outer hoop, but the inner annular zone is much more visibly inhabited/structural.
- Armor patches and seams make the closed sections less sterile without relying on random noise.
- Radiators now read as assembled equipment instead of floating black planes.
- The open arcs are improved but still too much like shelving/cage infrastructure: broad green deck surfaces are flat, equipment is sparse, and the layered depth structure is still highly regular.
- The spoke field remains visually dense even after darkening. It may need selective simplification or thicker primary load paths at assembly scale.
- The preview remains untextured Sculta lookdev only; Reference-01's white painted metal, grime, edge wear, lighting and atmospheric scale cues are still absent.

## Remaining gaps

1. The detailed open-habitat master still needs to be brought into consistency with this assembly decision; the assembly proxy currently leads the detailed asset.
2. Open habitat decks need cutouts/grates, secondary bulkheads, denser equipment footprints and less continuous flat green surfaces.
3. Armor panels need true segmented/flush panel geometry or Unity trim/decal treatment rather than raised witness strips alone.
4. Spine ends still terminate relatively simply compared with Reference-01's long tapering superstructure.
5. Spoke trusses may need a lower-count assembly proxy with clearer primary beams.
6. No Unity lighting/material validation has been performed for this ring assembly yet.

## Next executable steps

1. Rework `ghost_ring_open_habitat_segment.sculta` so its shell/end frames/rear side match the open structural-frame logic validated here.
2. Add deck cutout/grate strips and additional secondary equipment variation to the detailed habitat insert.
3. Consider a simplified primary-spoke assembly proxy or stronger material separation between primary beams and secondary cables.
4. Add a modest tapered spine-end extension only if it does not reduce overall assembly readability.
5. Render the next assembly iteration in quad/iso and compare directly against Reference-01 again.
