# Shared EVA gloves 002 — fabric fit and pressure folds

2026-12-26 · Baseline b5e794a · References 01 and 06

Both Sculta masters retain the wrist origin, native handedness, grip targets and joint pivots. Flatter matte guards, a fuller thumb saddle with a tapered proximal section, and shallow changes in finger cross-section reduce the segmented appearance. The first side render still showed a strip of blue under the raised dorsal panel. Deepening the underside and seating the piping against it reduced this gap without lifting the top surface.

The sleeve now has oblique compression folds and finer sampling along the seam. The first dense profile exceeded Sculta's macro and comprehension limits. The final 61 sleeve sections use an inline radius matching sleeve_r. Keep both expressions synchronized. The stitched orange material uses eight circumferential repeats, ten stitches per repeat and two inset rows. The Unity harness remaps only this single-material band in wrist space. Its dimensions must track the Sculta sleeve. Other meshes retain authored UVs. Lower key light and softer shadow contrast contribute to the appearance change.

## Validation

- tools/validate_sculta_assets.sh passed all 47 assets, WT=ok and NM=0. Each glove has 73 parts and 35 instances. No floating, thin-wall or grazing warnings. The 262 left and 285 right intersection notices include deliberate buried panel edges, finger pads, seals and hardware.
- tools/unity-validation/run_eva_hand_lookdev.sh on Unity 6000.6.0f1. Exit 0. Reviewed all six views against 001. The blue strip is gone in profile and both stitched rows follow the band. Each hand reports 108 renderers, 108 source UV meshes, zero planar fallbacks and 85 articulated nodes.
- Static validation poses only. The bellows still read as rigid ribs, and the cuff shadow can look angular under the macro light. No soft deformation or animated grip validation.
