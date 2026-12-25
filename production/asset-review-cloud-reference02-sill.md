# Reference-02 — shaped foreground sill 

The preceding deck was visually overpowering. The near width is reduced from
2.20 m to 1.6792 m while keeping the original mating threshold. Twenty-four
native deck fasteners bring the panel scale into view. A shaped low transverse
sill, divided side slopes, steel trim, recessed panel, eight fasteners and
three amber lenses introduce the close framing visible in the reference. The
fixed mouth camera, interior and original assets remain unchanged.

Reproduce the native preview:
```sh
python tools/build_reference02_tunnel.py --no-previews
python tools/lookdev/render_reference02.py --out build/reference02_tunnel/lookdev-sill-final --views mouth --width 1350 --samples 16 --ao 5
python tools/lookdev/compare_reference02_forecourt.py --before build/reference02_tunnel/lookdev-forecourt-final --after build/reference02_tunnel/lookdev-sill-final --before-label 'a321062 (same camera, 16 spp)' --after-label 'Narrowed deck and near sill (same camera, 16 spp)'
```

The actual same-camera comparison improves foreground framing and reveals more
of the lower ring. The sill face is still dark and rudimentary; the reference
camera, densely textured hull and irregular internal cables differ. This is
not a final cinematic or Unity acceptance render. No reference projection.

38/38 original native strict checks and 41/41 full regression passed, no skips.
Native assembly 193788 triangles, 248006 vertices, 261 materials, 183 lights.
