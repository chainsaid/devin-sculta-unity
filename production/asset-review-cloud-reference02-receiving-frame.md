# Cloud Reference-02 — layered distant receiving frame

Date: 2026-12-25. Static environment expansion after `e1ee22b`.

## Reference gap and geometry decision

The magnified distant original Reference-02 shows layered broad upper
service frames with warm equipment bays, asymmetric machinery silhouettes
on both sides, and further structure visible through the central passage.
The earlier assembled render instead had a largely planar dark annular
bulkhead, three isolated front-mounted equipment shapes and a central
corridor leading to two symmetrical pale rear panels. The goal of this
pass is actual layered depth and irregular environmental density, not
merely increasing lighting or decorative prop count.

Native source: `assets/assembly/reference02_endframe_facilities.sculta`.

- Three native boolean-cut openings replace blank areas of the existing
  annular gate backing: a left rectangular bay (0.86 × 1.18 m), a lower
  right bay (0.94 × 1.38 m), and a broad upper shelf opening (1.68 ×
  0.52 m). Each has actual solid return walls and its own closed rear
  surface rather than an image or black plane masquerading as depth.
  Calculated return depths are 0.65, 0.69 and 0.76 m.
- Left cabinet sits in depth with a true recessed vent and seven separate
  louvers. The differently proportioned right aperture contains a
  banded static cylinder, separate smaller case masses, thin service
  lines and low teal panel. A right lower equipment box and left narrow
  stack add unequal side silhouettes; the geometry is visual scenery,
  not functional systems or a technical pressure installation.
- The top of the gate now has a real open service shelf, a front and rear
  truss plane separated by 0.385 m, twelve uprights, cross-members and
  selected diagonal stays. The shallow secondary upper rack, six thin
  hangers and cable return express the original layered overhead
  silhouette without sealing its openings.
- Slender separate side uprights, offset braces and static cable bundles
  tie the recesses into the equipment frame. Six warm practical lenses
  at unequal heights light the sides and upper shelf; small terminal
  display/status emitters are independent.
- The final recess behind the existing gate/chamber changes from paired
  symmetrical pale plates to offset cabinet, upper case, cable and
  dark visible backing. Its original shell, portal, depth and
  rear closure are retained. No new geometry intersects the verified
  central approach passage envelope in the front gate region.

The new parts are assembly-local. The original 38 native Sculta masters,
all nine tube pitch positions, entrance ring, elevated deck, bridge, and
gate/chamber mating planes remain unchanged. Only three original front
gate components and two original terminal cladding instance sets are
excluded from this assembly because the new geometry replaces them.

## Reproduction and comparison

The receiving-frame and gate comparison baselines use the exact
`e1ee22b` assembled GLB archived before the geometry change; the
approach baseline is its previous 1350-pixel lit render. The new local
receiving-frame camera was first rendered against that original GLB.

```bash
python tools/build_reference02_tunnel.py
OMP_NUM_THREADS=6 python tools/lookdev/render_reference02.py \
    --views approach --width 1350 --samples 24 --ao 5 \
    --out build/reference02_tunnel/lookdev-endframe
OMP_NUM_THREADS=6 python tools/lookdev/render_reference02.py \
    --views endframe gate --width 1100 --samples 20 --ao 5 \
    --out build/reference02_tunnel/lookdev-endframe
python tools/lookdev/compare_reference02_endframe.py \
    --before-approach <e1ee22b approach_lit.png> \
    --before-local <e1ee22b matching endframe_lit.png and gate_lit.png directory> \
    --after build/reference02_tunnel/lookdev-endframe
```

All three final stills were visually inspected, plus the enlarged original
crop, matched before/after frame comparison and fixed-approach crop.
Only the lights from the newly modeled fixtures differ from the
previous shared lighting setup; camera/exposure and original environment
lights are unchanged. The original is explicitly a differently framed crop.

The new distant fixed view shows true recessed cabinet silhouettes,
a warmer and visibly layered top rack, asymmetric side structure and
a darker offset terminal recess. The separate local camera demonstrates
the actual pocket returns and multiple truss depths. The reference is
still considerably more intricate, fine-grained, weathered and warm-
atmospheric, and its ring/cockpit angle differs. The current industrial
style remains clean hard-surface modeling, not original-image equivalence
or final cinematic quality.

## Verification

- All 38 original strict native masters pass. All 27 tests pass, including
  two new regression checks of real pocket cut-edge vertices, return/
  backing depth, two distinct truss planes, fixture counts, terminal
  asymmetry and conservative central-passage AABB clearance.
- Assembled native strict: 305 named parts and 2,101 instances; every
  reported named mesh WT=ok, NM=0, B=0. GLB: 2,688 nodes, 2,406
  mesh nodes, 586 mesh definitions, 2,473 primitives, 241 materials,
  zero duplicate materials. Bounds 6.657 × 6.414 × 16.672 m, unchanged.
- All 1,846 included original native mesh nodes are independently
  verified by name, vertex count, translated min/max bounds; 560
  remaining nodes are assembly-local, including 115 receiving-frame
  geometry components. The excluded original components are verified
  absent. Every new receiving-frame mesh is outside the conservative
  center clearance envelope X ±0.48, Z -0.83..1.25, Y 8.55..9.95.
  This is scenery clearance validation, not gameplay or access certification.
- Actual CPU Embree input/output: 125,056 triangles, 180,703 vertices,
  241 native material slots and 149 base fixture/fill lights. Approach
  1350×928, 24 spp, 5 AO rays/hit took 40.71 s. Matched local frames
  1100×786, 20 spp, 5 AO rays/hit: endframe 25.18 s, gate 20.29 s.
  Baseline local render times 27.61 / 26.20 s; timing comparison is
  incidental, not a performance benchmark.

No Blender, Unity or external scene conversion was used. No full film,
final PBR, interactive collision, mechanical functionality or rigging
is asserted by this static scenic inspection.
