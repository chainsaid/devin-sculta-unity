# Cloud Reference-02 — focal suspended liner panel

Date: 2026-12-25. Native two-pitch peeled-liner master refinement
following the receiving-frame scene checkpoint `a63102a`.

## Reference comparison

The enlarged actual reference crop shows a broad, roughly rectangular pale
sheet hung diagonally from below the upper-right tunnel hoop. Its top edge
rises toward the right, its bottom edge is fractured, its surface has
uneven brown/steel oxide patches, and curved cables loop around the left
and right sides. The previous asset instead read as a long narrow strip
with straight dark joint lines and a relatively clean surface.

The primary sheet is now a gently deformed, 7-row by 8-column native
solid sheet rather than the earlier narrower 5×5 grid; there are more
irregular boundary points without a solid shell projection. It is
suspended below the roof rather than stretching up into the hoop itself.
Three finer joint lines and twelve small rivets follow the broad skin;
the jagged bottom has several distinct unequal tears. The actual
grey torn backing below the panel has three independent muted ochre
strip solids, and a dark second leaf remains behind it.

The formerly polygonal service loop and side cables now use native NURBS
paths, with two distinct slender upper suspension ties and a finer lower
loose line. The U-shaped aged reddish loop bends around the lower left
edge rather than crossing the white face. All pieces are static scenery;
no operational cables or dynamic cloth behavior are claimed.

A new material-specific CPU shader profile for the pale skin adds
localized broad paint-loss patches, elongated rust-like streaks, and
fracture/joint oxide rather than uniformly changing the whole panel.
Original geometry, reference image and light settings are not projected
as a texture. Other tunnel lighting, entrance, far gate and plated
walkway are unchanged.

## Quantified geometry and image framing

The two-pitch envelope and interface geometry are unchanged. Compared
with the preserved `a63102a` GLB, the main leaf's world X span is
1.2423 → 1.6826 m and vertical span is 1.5140 → 1.1751 m. Using the
exact fixed approach camera and actual transformed GLB vertex bounds,
the projected bounding-box width:height ratio in rendered pixels
changes from approximately 0.88 to 1.58. This specifically corrects the
unintended tall-strip silhouette. The left edge extends to X=0.3195 m
only at higher elevations; it does not enter the lower center passage.
Supporting ties reach Z=2.2796 and 2.1673 m. The panel remains clear of
the transfer deck and the standalone two-pitch splice planes remain
Y=±0.98 m, radius 2.70.

All final renders were actually inspected. The unchanged fixed camera
shows a substantially broader weathered suspended shape, comparable
to the original focal feature; the matched local close-up shows real
torn geometry, attached curved cables and dark material patches. Remaining
differences include the finer chipped paint, more diagonal exact original
panel perspective, larger striped trailing scrap visibility, atmospheric
amber illumination, density of the station interior cage and full
cockpit/hull context. This is an improvement, not pixel-level matching.

## Reproduce

```bash
python tools/build_reference02_tunnel.py
OMP_NUM_THREADS=6 python tools/lookdev/render_reference02.py \
    --views approach --width 1350 --samples 24 --ao 5 \
    --out build/reference02_tunnel/lookdev-leaf
OMP_NUM_THREADS=6 python tools/lookdev/render_reference02.py \
    --views peeled --width 1100 --samples 20 --ao 5 \
    --out build/reference02_tunnel/lookdev-leaf
python tools/lookdev/compare_reference02_leaf.py \
    --before-approach <a63102a approach_lit.png> \
    --before-detail <a63102a peeled_lit.png> \
    --after build/reference02_tunnel/lookdev-leaf
```

The prior local peel view was rendered directly from the preserved
`a63102a` assembled GLB before modification, at exactly 1100×786 and
20 spp. The same fixed approach image at 1350×928, 24 spp is preserved
from that revision. Both comparison columns therefore use identical
camera, resolution, sample level and exposure. The original image is
explicitly labeled as a different-camera crop.

## Verified

- Native strict peeled module: 26 named parts + 151 instances, 177 mesh
  nodes. Every named mesh WT=ok, NM=0, B=0; the final native critique
  has 289 part-intersection warnings, two extreme-aspect grating
  warnings and three thin-wall seam/gasket warnings. The one newly
  detected foil/liner grazing contact was adjusted and no longer appears.
  Assembly/contact validation remains distinct from mesh topology.
- All 38 masters pass native strict validation. All 28 Python tests pass;
  the new projected silhouette test verifies actual rendered-camera
  width:height ratio between 1.40 and 1.75, and the updated native tests
  check the broad panel, lower clearance, suspension geometry and
  three physical stripes.
- Assembled strict: 312 named parts + 2,102 instances. GLB 2,696 nodes,
  2,414 mesh nodes, 593 mesh definitions, 2,481 primitives, 243 materials,
  zero duplicate materials. Bounds 6.657 × 6.414 × 16.672 m, unchanged.
  The assembly regression compares 1,854 original mesh nodes after
  native instancing to their independently exported masters.
- Actual Embree GLB: 131,028 triangles, 183,768 vertices, 149 base
  fixture/fill lights, 243 materials. Final 1350×928 fixed approach
  took 32.38 s at 24 spp and five AO rays/hit; 1100×786 local peel took
  18.88 s at 20 spp and five AO rays/hit on the current cloud CPU.

No Blender, Unity, external mesh conversion, public push, or final
cinematic composition is part of this pass.
