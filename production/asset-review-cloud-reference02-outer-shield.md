# Reference-02: worn outer shield and grazing light

The previous exterior was too dark; the source has sunlit ivory armor
contrasting with its graphite frame. Seven separate cream shield faceplates,
14 studs and an asymmetric exposed service rail now articulate the side cheeks.
The worn ivory and gray materials use lighter, less metallic coatings rather
than the former dark near-raw metal. All new pieces stay outside the opening;
both added grazing fills are mouth-view-only, while the two existing right
grazing fills are strengthened. No interior, camera or other asset changes.

Native same-camera comparison (1350 × 928, 16 spp, 5 AO):
left outside strip (x 0–249, y 95–819) RGB mean 23.10 → 92.79;
right strip (x 1100–1349, same rows) 43.64 → 81.64.
Central crop (x 425–924, y 230–659) mean absolute pixel delta 0.0476.
The new faceplates and fastening detail are readable, with the dark boundary
beam and ochre ring still distinct. The reference has a different camera,
richer fine radial lattice and more strongly weathered asymmetric panels:
this is not a final Unity acceptance render.

Native assembly: 195568 triangles, 250744 vertices, 261 materials,
183 base/fixture lights. All 38 native masters pass strict validation;
43 regression tests pass, no skips.

Reproduce:
```sh
python tools/build_reference02_tunnel.py --no-previews
python tools/lookdev/render_reference02.py --out build/reference02_tunnel/lookdev-outer-final --views mouth --width 1350 --samples 16 --ao 5
python tools/lookdev/compare_reference02_forecourt.py --before build/reference02_tunnel/lookdev-sill-hardware-final --after build/reference02_tunnel/lookdev-outer-final --before-label 'd2ecd32 (same camera, 16 spp)' --after-label 'Ivory outer shield and grazing light (same camera, 16 spp)'
```
