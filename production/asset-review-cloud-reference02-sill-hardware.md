# Reference-02 — local sill hardware and grazing fill

Five native shapes give the near sill face a layered socket with recessed
insert, asymmetric switch, dark indicator insert and continuous lower
metal trim. A single bounded grazing light in the mouth inspection view
reveals the previously almost-black foreground surface. This retains the
same camera, prior sill outline, other fixtures and inner corridor.

Native same-camera Embree comparison: 1350 × 928, 16 spp, 5 AO. The mean
8-bit RGB value in the lower 74 rows is 9.39 before and 17.90 afterwards;
the central crop (x=300–1049, y=100–719) mean absolute difference is
0.000125. The hardware is now visible at the lower edge without flattening
the distant ring illumination. The reference still has a richer frame,
more varied interior geometry and a different camera; not final acceptance.

```sh
python tools/build_reference02_tunnel.py --no-previews
python tools/lookdev/render_reference02.py --out build/reference02_tunnel/lookdev-sill-hardware-final --views mouth --width 1350 --samples 16 --ao 5
python tools/lookdev/compare_reference02_forecourt.py --before build/reference02_tunnel/lookdev-sill-final --after build/reference02_tunnel/lookdev-sill-hardware-final --before-label 'df9ca26 (same camera, 16 spp)' --after-label 'Layered sill controls and local fill (same camera, 16 spp)'
```

38 original Sculta strict checks and all 42 regressions passed. Assembled
native mesh: 194168 triangles, 248454 vertices, 261 materials, 183 fixture
and base fill lights; mouth-only local additional lighting is separate.
