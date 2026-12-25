# Reference-02 environment: depth, wear and atmosphere
Baseline: 63c79cd. This is a reproducible local lookdev pass, not a
new native geometry asset or final Unity scene. The actual reference
has a dark, warm, layered service corridor with localized white
fixture light; the prior preview looked clean, cool and evenly lit.
Rather than adding more identical details, this pass preserves the
native geometry, camera and material assignments.

- Neutral near-mouth fill, weaker and deliberately staggered cool
  fixture pools, and warm independent rear fill distinguish near,
  middle and farther depths. Localized warm light preserves steel
  silhouettes rather than applying a global yellow colour filter.
- Contact occlusion is stronger. Radial structural steel receives
  a distinct deterministic deposit/oxide/roughness model, with
  clustered dark patina and fine-grain modulation rather than the
  same wear profile as ivory damage, painted armor or walk plates.
- The preview integrates bounded low-density artistic dust along
  the actual visible ray (12 midpoint samples, extinction 0.038
  per metre), fading by tunnel depth and radius; contributions
  from two warm local lights use true Embree visibility checks.
  It stops at mesh hits and leaves exterior misses unmodified.
  This is an art-direction effect, not a claim about a vacuum
  atmosphere or physically exact volumetric scattering.
- Initial trial used 0.055 extinction and stronger sources; rejected
  because the gate close-up became washed out. Final reduction
  preserves visible structure while softening the remote corridor.
- Original reference crop differs in camera and framing. Before and
  after renders have the same camera, exact native GLB, 24 spp and
  5 AO rays. The approach comparison shows a visibly warmer far
  depth, less blue overall cast, darker skeletal wall structure and
  better separation of the near fixtures and service chamber. The
  gate close-up is still hazier than a documentary view, and the
  original contains much richer thin sagging wire bundles, material
  scratches, hand-painted dirt, and asymmetric surface construction.
  Full hull, cockpit and character context are not modeled in this
  isolated assembly; do not mistake it for final composition.

## Reproduction / verification

Run native assembly then:
```sh
OMP_NUM_THREADS=5 python tools/lookdev/render_reference02.py \
  --views approach mouth gate --width 1350 --samples 24 --ao 5 \
  --out build/reference02_tunnel/lookdev-atmosphere-final
```
The old mouth/gate were re-rendered using the previous commit's
renderer and same GLB; the previous approach was retained from its
matched 24-spp render. Use compare_reference02_atmosphere.py with the
previous paths and revised output directory to reproduce the strips.
Image timings on current cloud CPU: approach 48.69 s (1350×928),
mouth 19.60 s (1350×928), gate 62.12 s (1350×964), with other CPU
work during some renders; not performance benchmarks.

Geometry remains 131,028 triangles; 183,768 transformed vertices;
243 native material slots, 149 base fixture/fill lights. All 38
native masters and assembled geometry remain strict-validated.
The regression suite includes native exact geometry counts,
deterministic rendering, volume/no-volume comparison, unchanged
outer corner pixels, and the fixed native environment payload size.
No Blender, Unity, external model tool or remote push was used.
