# Cloud Reference-02 — near-continuous entrance armor and plated walkway

Date: 2026-12-25. Scene-local native Sculta structural finish pass.
The exposed-frame geometry and actual ray-traced material validation
from `59365a1` remain the basis of this revision.

## Comparison-guided choices

The actual reference tunnel crop has a near-continuous ochre entrance band,
with fine panel divisions and clustered chipped paint rather than alternate
whole orange/white plates and an oversized missing outer sector. Its visible
walking deck is a broad, divided, mostly solid steel surface. Earlier previews
instead showed a narrow dark grating, prominent continuous bright guide rails,
an exposed secondary lower track and the striped/clipped entrance.

Two scene-local replaceable native Sculta layers address these differences:

- `assets/assembly/reference02_entrance_band.sculta`: two radial rows of
  24 separately named curved solid armor sectors, each with 14.2° angular
  coverage on a 15° pitch. The measured coverage per radial row is 340.8°
  (94.7%), with genuine 0.8° seams. Twenty-one sectors are primary
  ochre and three subtly different aged repair sectors, rather than white
  alternating bands. Two narrow physical circumferential trims, 96 small
  fasteners and six irregularly placed edge rubs preserve the industrial
  construction. Existing mouth pressure vessel, compression features,
  bumpers and fixture housings remain in place; earlier face armor/facing
  remnants are omitted from this assembly only to avoid duplicate geometry.
- `assets/assembly/reference02_transfer_walkway.sculta`: broad 1.356 m
  plated deck (formerly 1.04 m base plate leaves), 18 independently divided
  steel plates per side with 22 mm row seams, narrower side borders and
  worn bronze guide strips shifted to the outer edges. The 1.58 m flared
  threshold has four fitted native panel leaves, small bolts, actual
  underlying bedding, lip and supports. The front-to-first-panel gap is
  8 mm. New plate tops retain source Z=-0.854 m, guide tops Z=-0.773 m;
  continuous guide seats connect rail bottoms to the actual deck
  surface. The previous separate upper grate and bright rails, redundant
  lower yellow rails and center markers are omitted from this assembly,
  while existing support braces, base plates and edge fixtures remain.
- `reference02_gate_deck_bridge.sculta` now widens at its junction with
  the new deck, seats the narrowing guides, and aligns bridge surface to
  the elevated deck before lowering toward the existing rear chamber.
  The original gate and chamber masters and every tunnel splice remain
  unchanged.

The lookdev renderer applies material-specific deterministic world-space
aging to new native material slots. Ochre chipping clusters vary in
density and grain size, exposing localized worn metallic material rather
than uniformly sprinkling noise or repainting whole sectors. The steel
deck has subtle broad grime, longitudinal scuffing and roughness
variation; its seams, bolts and plates are real geometry.

## Reproduce and compare

```bash
python tools/build_reference02_tunnel.py
OMP_NUM_THREADS=6 python tools/lookdev/render_reference02.py \
    --views approach mouth walkway --width 1350 --samples 24 --ao 5 \
    --out build/reference02_tunnel/lookdev-band
python tools/lookdev/compare_reference02.py \
    --before <preserved 59365a1 approach_lit.png> \
    --after build/reference02_tunnel/lookdev-band/approach_lit.png \
    --before-mouth <preserved 59365a1 mouth_lit.png> \
    --mouth build/reference02_tunnel/lookdev-band/mouth_lit.png \
    --out build/reference02_tunnel/lookdev-band
```

The before/after approach AND entrance-context poses, resolution,
lighting and exposure remain the same. The reference is explicitly a
different-camera crop. The additional walkway closeup is an inspection
angle. Final stills and detail montages were visually inspected.
The entrance band now reads as a single weathered yellow annulus and
the walkway as a continuous metal path rather than a narrow floating
mesh. The reference's rust texture, fine skeletal layering, deeper
warm atmospheric machinery, fractured shell and integrated station/cockpit
context still exceed the current scenic asset; pixel-level photorealism
is not claimed.

## Verification

- All original 38 Sculta masters remain unchanged and 38/38 strict pass;
  all 25 regression tests pass.
- Assembled native strict: 264 named parts, 2,044 instances, all reported
  named meshes WT=ok, NM=0, B=0. GLB: 2,578 nodes, 2,308 mesh nodes,
  532 mesh definitions, 2,375 primitives, 229 materials, zero duplicate
  materials. Bounds 6.657 × 6.414 × 16.672 m.
- Exact transformed mesh/name/vertex-count/bounds comparison of all
  1,863 included master mesh nodes; 445 remaining nodes are the native
  assembly adapters. All recipe exclusions, including instance sets,
  are verified absent. New tests verify angular sector count/coverage
  and fasteners, plated walkway dimensions, plate seam spacing, guide
  seating/datum, threshold seam and gate transition. The prior splice
  and gate/chamber datum tests still pass.
- Actual Embree GLB: 116,640 triangles, 171,319 vertices, 229 materials,
  141 base fixture/fill lights. Three 1350×928 24-spp, five-AO-ray stills:
  approach 31.26 s, mouth 12.87 s, walkway 29.91 s on current cloud CPU.

This scene-local static modeling/lighting checkpoint does not claim
collision, rigged functionality or final production rendering. No
Blender or external scene conversion was used.
