# Cloud Reference-02 asset review — irregular peeled tunnel liner

Date: 2026-12-25. Sculta modeling checkpoint.

## Scope

Reference 02's upper-right tunnel interior has a prominent fractured pale
lining hanging at an angle from the roof, exposed ribs and loose dark red
services. The existing corridor dressings and side bay do not reproduce that
silhouette. This separately replaceable two-pitch insert supplies a controlled
break in repetition rather than a repeating damage overlay.

- Source: `assets/sculta/docking_tunnel_peeled_liner.sculta`.
- Two 0.98 m pitches, with exact end planes at source Y=±0.98 m,
  outer splice radius 2.70 m and inner splice radius 2.38 m. Replace two plain
  midsections and their overlays; place the new module at the midpoint.
- Two intersecting boolean cutters open the inner liner in an asymmetric
  stepped profile while the outer shell remains intact. The dark inner bore
  and pale exterior use separate material assignments.
- Two independent curved, jagged sheet-metal leaves, defined as solids
  with 14 mm and 11 mm thickness, hang toward the tunnel interior. Attachment
  blocks, seams, rivets, an ochre fractured insulation foil and discrete core
  cells are literal geometry. The cut middle rib and three exposed stringers
  are visible behind the leaves.
- A junction case, red/black cable pair, copper-colored side service loop
  and loose terminal give a distinct irregular silhouette. Eight ring
  lights, an empty failed light casing, and four deck lamps break the pattern.
- The lower guide rail and separate elevated transfer deck retain the
  reference-02 walkway language. The elevated rail tops sit at Z=-0.773 m,
  left and right centers X=±0.41 m. The static supporting braces and
  grating are visible when approaching the insert.

Native close and approach previews confirm the damaged material silhouette,
visible backing recess and interrupted lighting. The isolated asset still
has simplified hard-surface shading and no final atmospheric light, soft
cloth/wire simulation, PBR weathering or assembled cinematic review.
These are art-directed scenery dimensions, not actual engineering data.

## Verification

Sculta 0.4.7, exact native scene output:

- 19 named parts, 150 instances. Every reported named part: WT=ok, NM=0, B=0.
- GLB: 191 nodes, 169 mesh nodes, 42 meshes, 173 primitives, 25 materials,
  no duplicate material slots. Bounds 5.400 × 5.400 × 1.960 m in glTF XYZ.
- All 36 masters passed `tools/validate_sculta_assets.sh`.
- All 13 tests passed with `python -m unittest discover -s tests -v`.
  Three new tests verify splice planes/radius, elevated guide-rail datum,
  deck plates, actual cut boundary vertices versus intact backing,
  independent leaf/foil/cable geometry and intact/failed light representation.
- Native critique: 270 part-intersection warnings, two extreme-aspect
  warnings (long grating strips), two thin-wall warnings (foil and gasket).
  Many intersections are deliberate assembly overlaps, e.g. fasteners,
  clamps, liner seats and welded-style frame contacts. Cables also cross
  near the leaf and anchoring points. No collision or gameplay acceptance
  is asserted; individual clip contacts may require refinement in context.

Ignored build previews: `build/previews/docking_tunnel_peeled_liner.png`
(quad), `build/previews/docking_tunnel_peeled_liner_close.png` (detail),
`build/previews/docking_tunnel_peeled_liner_approach.png` (axial),
and native `build/sculta/docking_tunnel_peeled_liner.glb`. The associated
camera presets are in the local ignored `build/previews` folder.
