# Cloud Reference 02 — secondary open tunnel cage

Baseline: `a534daf`. The original scene reads as several very slender,
interconnected metallic framing layers over visible shadowed cells. The
baseline still had large uninterrupted liner panels and repeated heavy
hoop silhouettes, even with the improved hanging service harness.

## Changes

- Kept native master scripts unmodified. Removed only two cosmetic skin
  rows from each of `lattice_01` and `lattice_04` (48 mesh instances total),
  leaving the dark original backing and patch panels, all existing hoops,
  splices, fixtures, transfer deck, later cladding and tear leaf in place.
- Added a reusable composition-local native Sculta secondary cage with 58
  separate thin annular segments, in paired interrupted rows and three
  arc-length families. Arc pairs have 51 short axial ties and 24 radial
  mounting feet; selected discontinuities open onto the original cells.
  Native radius separation and warm, weathered metal contrast read as
  finer layers rather than flat marks on the old panels. The framework
  is art-directed static scenery, not a functional engineering structure.
- The first trial revealed several touching/intersecting arc ends. Moves
  to adjacent empty sectors create real separation; mounting feet were
  deepened to reach the intact underlying backing. Added actual exported
  mesh verification of interval separation, two arc contacts per axial
  tie, feet reach and angular contact, clear center and surviving lights.

## Visual verification

Actual native Sculta assembly exported under strict mode and rendered in
existing Embree renderer, same camera and exposure as baseline; 1350x928,
24 samples and 5 AO rays, both approach and mouth views. Reviewed both
comparison stills. The near-wall structure now has thinner coaxial rows
of irregular open rectangular spaces and breaks rather than one surface
mass. The dark backing is visible between them; existing white light
fixtures and hanging leaf remain the main emphasis. The reference still
has more many-scale damage and uneven fine detail, more complex side and
floor infrastructure, and different framing. No claim of final
photorealism or match to all other scene angles. No reference raster was
used as a texture or projected into the scene.

- `build/reference02_tunnel/lookdev-cage-final/approach_cage_comparison.jpg`
- `build/reference02_tunnel/lookdev-cage-final/mouth_cage_comparison.jpg`

```bash
python tools/build_reference02_tunnel.py --no-previews
python tools/lookdev/render_reference02.py \
  --out build/reference02_tunnel/lookdev-cage-final \
  --views approach mouth --width 1350 --samples 24 --ao 5
python tools/lookdev/compare_reference02_cage.py \
  --before build/reference02_tunnel/lookdev-fine-final \
  --after build/reference02_tunnel/lookdev-cage-final
```

## Validation

- `tools/validate_sculta_assets.sh`: 38/38 masters strict passed.
- `python -m unittest discover -s tests -v`: 31/31 passed, no skips.
- Composed scene strict: 361 parts, 2,210 instances; 1,806 retained
  source meshes, 765 local adaptations. Exact rendered GLB: 173,040
  triangles, 216,384 vertices, 250 materials, 149 base lights.
- Native strict assembly and tests verify no changes to original
  boundary, gate, deck or lamp datums. Visual clearance only, not
  interactive collision verification. No Blender, Unity, or remote push.
