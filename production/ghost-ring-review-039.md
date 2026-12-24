# Ghost-ring review 039 — broken radial seams and lifted cavity fragments

Date: 2026-12-25
Branch: `modeling/ghost-ring`

## Scope

This pass continues from `production/ghost-ring-review-038.md` and addresses the remaining armor-surface regularity around the multi-size tile/missing-plate system from review 037. Close inspection showed that several radial seam witnesses still aligned across the three armor bands, while the new cavities had clean rectangular edges with no local damage response.

The work remains validation-proxy geometry. It does not claim production fracture meshes, debris simulation, scorching or final edge-wear shaders.

## Geometry changes

### Selective broken radial seams

The front radial seam system was regenerated instead of using identical inner/mid/outer placement arrays:

- each radial band now has a slightly different seam length;
- roughly a fifth of the possible seam witnesses are omitted per band;
- omission patterns differ by band, reducing continuous alignment across the armor width;
- remaining seams receive small row/index-dependent angular jitter;
- the extra seam witnesses are also selective instead of identical in all three bands.

Rear armor continues to use the older continuous seam source arrays. The original `_closed_bay_radial_*` variables are therefore retained for the rear system even though the front system no longer uses them directly.

### Lifted plate lips at missing-tile cavities

Added a reusable `bent_ring_fragment()` sheet helper. It remains curved in plan but lifts/twists one edge axially, producing a small bent armor lip without requiring a fracture-specific meshing workflow.

Sixteen sparse lifted fragments are instantiated at the same deterministic missing-tile positions used by the cavity system:

- three radial size/placement families match inner/mid/outer cavities;
- each fragment is offset toward one side of its opening rather than centered as a decorative tile;
- armor-colored top faces and dark edge material make the fragment read as a partly detached plate lip rather than a black seam;
- the fragments are small validation witnesses, not final debris or hinged panel mechanics.

## Validation evidence

Full Sculta validation command:

```bash
tools/validate_sculta_assets.sh
```

Result: exit status `0`; strict compile succeeded for all assets; no strict `WT` failure or nonzero `NM` count was found.

Current assembly compile:

```text
OK parts=10 insts=9617
```

Current assembly critique warnings:

```text
1  lint[WARN|CONTACT_CHECK_INCOMPLETE]
1012 lint[WARN|PART_INTERSECTION]
0  lifted-fragment FLOATING_SHELL warnings
0  lifted-fragment THIN_WALL warnings
```

The intersection count remains in the documented intentional embedded-proxy range. Lifted fragments, seams, tiles and cavity hardware intentionally intersect simplified armor/shell geometry. The contact checker still reaches its pair budget once, so the exact total is not a stable quality metric.

Unity ghost-ring lookdev completed with editor exit status `0`:

```text
tuned renderers=9627 slots=12453 material variants=783 aged meshes=2175 authored uv source meshes=424 (planar aging override)
```

Screenshots inspected:

- `build/unity-validation/screenshots/ghost_ring_unity_iso.png`
- `build/unity-validation/screenshots/ghost_ring_unity_hero.png`
- `build/unity-validation/screenshots/ghost_ring_unity_reference_axis.png`
- `build/unity-validation/screenshots/ghost_ring_unity_openarc_close.png`
- `build/unity-validation/screenshots/ghost_ring_unity_habitat_arc.png`
- `build/unity-validation/screenshots/ghost_ring_unity_service_detail.png`
- `build/unity-validation/screenshots/ghost_ring_unity_armor_detail.png`
- `build/unity-validation/screenshots/ghost_ring_unity_tank_close.png`

## Visual assessment against Reference-01

Improvements:

- radial seam witnesses now appear as shorter dashed/broken segments in close armor views instead of uninterrupted full-width construction lines;
- the seam rhythm differs across radial bands, further weakening the stamped honeycomb pattern;
- at least one missing-tile cavity in the dedicated armor view now has a clearly visible lifted plate lip;
- the fragments catch light differently from the flat armor and make the cavities feel less like clean rectangular vents;
- the improvements are local and do not disturb the wider three-ring silhouette.

Remaining major gaps:

1. The cavities are still too clean and rectangular for true battle/deconstruction damage; they need chipped edges, soot/dirt, irregular interior piping and occasional larger missing panels.
2. Some long hoop-direction seams still dominate the armor fields and should receive a separate selective breaking/patching pass.
3. The lifted fragments are small and sparse; only a few are readable at normal framing.
4. Rear armor still uses the older regular tile/seam logic.
5. Cage dominance, facade depth, primitive spine ends, tank microdetail and final material/lighting remain larger unresolved gaps.

## Recommended next pass

1. Reduce black cage/lattice dominance by selectively thinning or visually receding secondary members while preserving structural depth.
2. Continue tank cradle/manifold microdetail and larger equipment silhouettes.
3. Break or patch selected hoop-direction armor seams, especially where they cross large replacement plates.
4. Add irregular cavity edge chips and interior pipe stubs only after the larger cage/tank silhouette work.
