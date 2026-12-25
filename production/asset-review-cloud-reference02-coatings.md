# Reference-02 cloud lookdev: chipped coating and exposed frame finish

## Visual target and changes

The previous walkway checkpoint (`7e1bdb9`) improved geometry, support
layers and low lights. Comparison with the supplied docking-approach image
still showed overly continuous clean gray surfaces on the near hoops and
radial lining, and bright repeated abrasion strokes on the floor.

This pass is confined to the Embree material preview of the actual native
Sculta assembly. No source meshes, material assignments, dimensions,
camera settings, fixture lights, entry armor coating, suspended liner
profile, or volumetric atmosphere are changed.

- Explicit semantic material groups identify 12 occupied coated-paint
  material names and 21 exposed structural steel names, separately from
  rubber, emissive lenses, the entrance band, and the hanging damaged
  liner. The same material table/renderer API remains in use.
- Coated panels have localized nonperiodic fracture/flake clusters,
  fine edge islands and dark oxidized rims. Slightly desaturated coating
  discoloration is interrupted by exposed metallic chips with independent
  roughness and metallic response.
- Raw frame steel responds through a distinct muted abrasion and
  oxidation profile, so it is not rendered as flaking white paint or
  uniform orange rust.
- The previous floor profile's high-contrast scratches are interrupted
  by an additional local wear mask and subdued. Existing actual
  recessed geometry and low beacons remain untouched.
- All patterns are procedural world-space evaluations on native surfaces.
  No target bitmap or projected reference texture is part of the scene.

The native meshes and original geometry counts are unchanged. This is
preview lookdev, not final authored UV/textures, Unity material acceptance,
or collision/interactive validation.

## Reproduction

```bash
python tools/build_reference02_tunnel.py --no-previews
python tools/lookdev/render_reference02.py \
  --out build/reference02_tunnel/lookdev-coating-final \
  --views approach mouth --width 1350 --samples 16 --ao 5
python tools/lookdev/compare_reference02_coatings.py \
  --before build/reference02_tunnel/lookdev-walkway-final \
  --after build/reference02_tunnel/lookdev-coating-final
```

The comparison displays the actual supplied reference at a different
camera and unchanged fixed-camera baseline/new native renders. Additional
crops review the radial coating and floor abrasion separately.

## Validation

- 38/38 strict native Sculta master validations passed.
- 33/33 regression tests passed without skips, including the explicit
  disjoint profile classifications, no emission reclassification,
  and a genuine ray-traced check showing the profile contributes to
  the image. Existing checks retain the exact 180,560 triangles,
  231,480 vertices, 254 materials and 157 base lights.

- The initial high-sample run was interrupted by cloud reconnect. The
  completed 1350x928, 16-spp, 5-AO stills rendered in 55.79s (approach)
  and 21.54s (mouth). The baseline uses the same native camera at 24 spp;
  sampling difference may affect grain. The comparison labels identify
  that difference and no numerical fidelity claim is made.
- Visual inspection of all four comparisons shows distinct local darker
  coating failures on the bright upper/side radial plates, nuanced steel
  wear on the exposed cage, and removal of the visibly repeated rake-like
  floor strokes. The original still has more complex fine physical
  edges, scratches, fasteners and partially missing surfaces. Chips in
  this preview are not authored material maps, and some remain high
  contrast.
- No Blender, Unity, public remote change or reference projection.
