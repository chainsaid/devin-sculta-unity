# Shared EVA gloves 004 — continuous finger panels and stitched knuckle yoke

2026-12-26 · Baseline 4fe8c29 · References 01 and 06

The segmented finger covers in 003 left a dark band across each distal joint. Each non-thumb digit now has a 1.5 mm Sculta sheet over the liner. Its cross sections follow both joint arcs from the existing pitch and length parameters. The finger pads still make contact with the same cylinders. The initial lower-resolution liner left a grazing gap at the little finger. Moving its base 1.6 mm toward the outside resolved that and separated the outer panels. The cuff-side yoke now rolls down over the finger roots. The first extension left a visible slit on the index side, so the final section wraps farther down and the fabric collars sit deeper.

The double row across the back and two side seams use wrist-space UVs with relief, occlusion and thread holes. The first pass stretched the weave on the side walls. The revised projection allows for the rolled edge. Rubber guards use a satin finish. Camera transforms, lights and exposure are unchanged from 003.

## Validation

- `tools/validate_sculta_assets.sh` passed 47 assets. Both hands have 77 parts, 35 instances, WT=ok, NM=0 and no floating, thin-wall or grazing warnings. The 312 left and 315 right part overlap notices include intentional cloth over liner, buried reinforcement, the cuff and wrist hardware. The increase over 003 comes primarily from the four new panels bedding into their respective finger segments and the common yoke. Neither hand has an index/thumb overlap warning.
- `python3 -B tools/check_eva_grip.py` passed. Nine gripping tips range from -0.18 to +0.14 mm against the ideal cylinders. The extended right index clears by 20.38 mm. Minimum pad clearances are -0.68 mm left and -0.79 mm right, as in 003.
- Both GLBs have authored UVs and tangents on all 81 primitives, with 13 materials each.
- `tools/unity-validation/run_eva_hand_lookdev.sh` exited 0. Inspected all eight cameras against 003 and the 01/06 references. Each hand has 112 renderers and 85 articulated nodes. The initial weave broke into rectangular patches across UV islands. The final Unity preview unwraps each restraint around the corresponding grip axis. The weave is continuous over both bends, with some stretching down the sides.

## Limits

The outer panels are tailored to these static poses and anchored at the proximal pivots. Regenerate them for changed finger angles. They do not deform with independent runtime joint rotations. The thumb retains its separate bellows, and palm-side seams are more visible than the new dorsal covers.
