# Cloud Reference-02 lighting and material inspection

Date: 2026-12-25. This is a lighting-only validation of the integrated
Sculta model from `391e902`, not a new modeling pipeline or final
cinematic deliverable.

## Why

The five original native assembly stills established the geometry and
layout, but their uniform inspection shading did not demonstrate depth,
recesses, metallic highlights or practical illumination. This pass uses
the same camera poses and the exact exported GLB geometry, with true
ray-traced visibility to local emitters, grounded contact occlusion and
material-dependent highlights. No Blender, image projection, generated
background, geometry modification or source reference image was used.

## Reproduce

On the current Linux environment with native Sculta, Python/NumPy/Pillow/
SciPy, g++ and Embree 4 shared library `libembree4.so.4` available:

```bash
python tools/build_reference02_tunnel.py
OMP_NUM_THREADS=6 python tools/lookdev/render_reference02.py \
    --views approach gate chamber --width 1350 --samples 24 --ao 5 --compare
```

The native preview renderer is `tools/lookdev/reference02_raytrace.cpp`.
It uses the public Embree 4 scalar ray ABI with reserved hit-stack storage
and one flattened triangle acceleration mesh; actual material shading is
implemented in the small C++ preview source. The wrapper reads the native
GLB scene hierarchy and transforms existing vertices/normals correctly,
without changing or resaving the actual asset. There is no graphics
display server or GPU requirement. The preview implementation is Linux-
specific, not a replacement for the existing production engine.

Lighting and grading settings are in
`assets/assembly/reference02_lookdev.json`; outputs are generated under
`build/reference02_tunnel/lookdev/`. Each comparison JPEG shows the old
Sculta inspection still on the left, the matched ray-traced view on the
right.

## Visual changes

- 156 fixture-derived analytic emitters are positioned from the actual
  emissive mesh nodes, offset toward the open passage surface. Nine
  separately specified cinematic area-fill lights reinforce entrance,
  damaged bay and receiving-chamber visibility. The point-like emitters
  have finite radii and ranges; cool ring lights contrast with warm gate
  and chamber practicals. No arbitrary uniform global flood.
- Native base colors, metallicity, roughness, normals and emissive strength
  are read from the GLB. Deterministic world-space multi-scale wear
  provides mottled painted surfaces, small abrasion and altered roughness;
  fixture strength varies gently across the repeated tunnel sections.
- Direct GGX metallic/specular lighting and occlusion rays produce actual
  contact shadows, finite-emitter shadow softness, bright steel highlights,
  and darkness inside crevices. A low-energy ambient approximation
  and short-range hemisphere occlusion add depth. Emission is rendered
  as radiance, followed by restrained threshold bloom and ACES-style
  tone mapping.
- Final approach: readable cool-lit concentric ribs, bright damaged leaf,
  shadow under its backing, distinct amber guide strips, warm central
  gate and layered recession. Gate: alternating lights and actual metal
  response on the deck/side frame. Chamber: warmer interior with clear
  wall/vent depth, legible machinery and yellow-lit rear recess.

These are material-and-lighting review images. Global diffuse interreflection,
physically measured BRDFs, production texture/normal/decals, participating
media, final wear hand-painting and cinematic image finishing are still
unvalidated. The chamber's hard-surface silhouettes remain stylized.
This is not a full production path tracer; direct-light shading plus AO
is intentionally appropriate for iterative inspection.

## Verification

- Exact input scene: 100,480 triangles, 148,141 transformed vertices,
  164 native material slots, 165 lights, no new mesh. Input GLB SHA-256:
  `ab8bb56749fb1f85b620eeed2f42979cf16e9e337ec2da26d8d96ce42fbc164a`.
- The initial low-sample render was inspected, then the weathering,
  roughness variation, repeated fixture power, light hue and highlight
  bloom were refined. Three final 1350 px stills were visually inspected
  at 24 samples per pixel and five hemisphere occlusion rays per hit.
- Approach: 1350×928, 32.57 s; gate: 1350×964, 40.35 s;
  chamber: 1350×964, 24.14 s, measured on the cloud CPU.
- Display-luminance median (normalized sRGB luma) 0.160, 0.121, 0.199;
  near-black proportion below 0.025 is 8.8%, 15.4%, 5.5%, respectively.
  The gate is deliberately the darkest of the three without erasing its
  illuminated structural edges.
- All 21 tests pass, including two optional lighting-preview tests.
  They verify exact native triangle/vertex/material/light counts, a real
  increase in light from enabling direct emitters, finite output and
  byte-identical float render results for matching input/seed. The 19
  existing tests still validate native placement and geometry; no masters
  changed during this pass.
