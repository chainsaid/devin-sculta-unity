# Reference-02 — tangential inner mouth lighting

The original docking approach shows elongated white lamps following the
circumference of the gray entrance lip. The previous mouth view (a5a5967)
had short radial markers across the yellow cladding, visually speaking a
different construction language. This pass replaces only those 36
assembly instances with 12 curved housings, 11 neutral luminous lenses
(one failed lamp) and 24 independent end clamps. Lens arc length and
radial placement are tested against native exported GLB vertices. Native
master files, the armor panels, pressure envelope, all other fixtures,
cameras, cable routes and material wear are retained unchanged.

The Embree preview spreads the new strip's light across three tangential
samples instead of a concentrated spherical point, with near-white
lighting and softer spread. This is real native Sculta geometry and
ray-traced light, not a reference raster or a glow-only substitute.

## Reproduction

```bash
python tools/build_reference02_tunnel.py --no-previews
python tools/lookdev/render_reference02.py --out build/reference02_tunnel/lookdev-strips-final --views mouth approach --width 1350 --samples 16 --ao 5
python tools/lookdev/compare_reference02_strips.py --before build/reference02_tunnel/lookdev-coating-final --after build/reference02_tunnel/lookdev-strips-final
```

38/38 native masters passed strict, the full native assembly passed, and
35/35 regression tests passed without skips. The assembly has 183,164
triangles, 233,112 vertices, 254 material rows and 178 light samples. The
previous and new real renders use the same resolution, camera, exposure,
samples and AO settings. The mouth view shows visibly longer luminous
arcs below the ochre cladding, closer to the reference; the gray inner
lip receives wider light and less isolated bright points. The approach
view mostly crops the outer mouth, so its changes are subtle. The
reference still has denser worn surface geometry, different perspective,
more exterior structural context and asymmetry; these are not solved by
this pass. No Unity/Blender validation, public push or source projection.
