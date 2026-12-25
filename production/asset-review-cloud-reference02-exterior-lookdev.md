# Reference-02 — exterior coated-panel look development

The 904bab7 native context established the cheeks, but the right side
was almost invisible. Extend existing semantic coated-panel and
exposed-steel profiles only to the four exterior context materials.
Add two bounded soft fills from the right for the mouth review view.
Geometry, cameras, existing fixture lights and global exposure are unchanged.

The actual 1350×928 / 16 spp / 5 AO same-camera comparison reveals the
right cheek, beam and covers, localized paint loss and abrasion. RGB
mean for the right cheek crop (1180,120)-(1320,800) increases
12.19 to 50.89 on 8-bit pixels. The inner aperture crop
(510,330)-(840,590) is pixel-identical. This is an isolation check,
not calibrated reference error; the reference camera differs.
The original still has tighter context and more detailed industrial surfaces.

Reproduce:
```sh
python tools/build_reference02_tunnel.py --no-previews
python tools/lookdev/render_reference02.py --out build/reference02_tunnel/lookdev-exterior-final --views mouth --width 1350 --samples 16 --ao 5
python tools/lookdev/compare_reference02_exterior.py --before build/reference02_tunnel/lookdev-bulkhead-final --after build/reference02_tunnel/lookdev-exterior-final
```

38/38 strict native assets and 38/38 regression passed. 189,892 triangles /
242,294 vertices / 259 materials / 178 fixture lights (view-specific fills
are not exported fixture geometry). No Unity/Blender, public push or
projected imagery. Final downstream material authoring remains separate.
