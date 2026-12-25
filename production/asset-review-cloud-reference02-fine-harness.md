# Cloud Reference 02 — fine routed service harness

Baseline: `25b828c`. The actual reference crop has multiple small-gauge
strands in distinct hanging groups, crossing between clips and layered
circumferential supports. The baseline had excessive emphasis on isolated
wide, bright cords, with large empty wall bays. This pass is native
assembly scenery, not an attempt to reconstruct a functional system.

## Changes

- Retained assembly-local left and right hero drapes; reduced the two
  largest visible diameters and muted the highway-yellow finish.
- Authored 26 independent smooth 3-D Sculta NURBS/tube paths, clustered
  by left-side drape and bow, low longitudinal trunks, crown raceways,
  hanging panel ties and lower drops, right side loop and lower trunks.
  Companion lines separate and converge irregularly, rather than all
  sharing a duplicated line.
- Added 23 small metal clips with 23 radial support feet contacting the
  underlying wall/frame range. Existing native meshes and their
  transforms remain unchanged. Material separation: weathered ochre,
  dark fabric, oxidized copper and a worn steel mounting finish.
- Kept the central passage clear; regression tests inspect the actual
  exported tube vertices, radial and axial envelopes, clearance of the
  middle visual passage, the number of support feet, and a multi-pitch
  trace. This is visual clearance only, not interactive collision or
  physics verification.

## Visual verification

Actual native Sculta-generated GLB rendered in existing independent
Embree tool with unchanged camera, atmosphere, lamp and exposure
settings. New 1350x928 stills, 24 samples and 5 AO rays. The approach
render took 33.24 s, mouth 15.00 s on this cloud render.

- `build/reference02_tunnel/lookdev-fine-final/approach_harness_comparison.jpg`
- `build/reference02_tunnel/lookdev-fine-final/mouth_harness_comparison.jpg`

Comparison command:

```bash
python tools/lookdev/compare_reference02_harness.py \
  --before build/reference02_tunnel/lookdev-atmosphere-final \
  --after build/reference02_tunnel/lookdev-fine-final
```

The reference crop is deliberately labeled as a different camera; old and
new native render use identical camera and illumination. The new lines
make the upper enclosure and side bays appear more interlinked and
weathered, improve the broken panel's hanging-strand context, and reduce
the heavy yellow foreground stroke. The thinner strands are visible at
full resolution and the center composition remains readable. The
original still has considerably finer structural cage layering, broken
surface patterns and more varied suspended hardware, as well as a
different camera perspective. This is a visual convergence checkpoint,
not final photorealism. No reference raster pixels are projected into
the scene.

## Validation

- `tools/validate_sculta_assets.sh`: 38/38 strict master assets, no
  watertight or non-manifold failures.
- `python -m unittest discover -s tests -v`: 30/30 passed, no skipped
  native or Embree tests.
- Full composed scene strict eval: 361 parts, 2,125 instances.
- Exact native rendered triangles: 163,812; vertices: 203,136; base
  lights: 149; materials: 247 (prior 131,028 / 183,768 / 149 / 243).
- Assembly tests verify all 1,854 retained master mesh translations and
  632 local adaptations; floor/platform/gate datum assertions pass.
- No Unity or Blender used. No remote push.
