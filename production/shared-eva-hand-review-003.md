# Shared EVA gloves 003 — grip contact and flexion folds

2026-12-26 · Baseline 1ffe5aa · References 01 and 06

The previous palm view hid the rail and the dorsal views hid fingertip penetration. Two new oblique contact cameras retain the witnesses. The original right thumb crossed the extended index. Moving it outward toward the flashlight band cleared the index without changing the barrel axis. The left thumb opposes the fingers below the rail, so its pad and cap now face the opposite way. Retuned pinky roots and finger flexion keep the wrist origins and target cylinders unchanged.

Each joint uses one biased loft with two rounded folds in place of the previous union of sharp ribs. The first render exposed dark lines at the transitions. Tapering the ends, lowering the knuckle guards onto fabric cushions and balancing the light reduced them. Rubber scuffs extend across neighboring grains. The fold material has its own tint. The new lighting affects the comparison with 002.

## Repeatable checks

1. Run `tools/validate_sculta_assets.sh`. All 47 passed, WT=ok NM=0. Both hands retain 73 parts and 35 instances, with no floating, thin-wall or grazing warnings. The 261 left and 263 right part overlaps include intentional cushion bedding, close-packed glove fabric, nested pads, seals and hardware. No index/thumb pair remains in the intersection reports.
2. Run `python3 -B tools/check_eva_grip.py` after export. The check projects finger triangle edges onto the plane normal to the grip axis and measures signed clearance to ideal cylinders (left radius 21 mm, right 19 mm). Negative values indicate overlap. On 002 the minima were -4.77 and -4.91 mm. On 003 they are -0.68 and -0.79 mm at intermediate rubber pads. The nine gripping tips range from -0.18 to +0.14 mm. Right index stays extended at +20.35 mm. Local regression tolerances allow 0.5 mm at gripping tips and 1 mm compression overall. This excludes prop detail such as the raised flashlight stripe and is not a collision test.
3. Run `tools/unity-validation/run_eva_hand_lookdev.sh`. Unity exited 0. Inspected all eight views including left and right contact. Grip wrap is clearer and the folds are softer. Some dark seams remain at the distal joints, and the knuckle guards are still very regular compared with the references. Static poses only.
