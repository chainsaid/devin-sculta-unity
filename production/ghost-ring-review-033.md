# Ghost-ring review 033 — pressure-vessel rack and oxidized brass convergence

Date: 2026-12-25
Branch: `modeling/ghost-ring`

## Scope

This pass continues from `production/ghost-ring-review-032.md` and targets the gold/ochre pressure-vessel clusters in Reference-01.

The prior assembly had already exposed ring-mounted tanks and enlarged spine tanks, but the spine equipment still read as orange end-to-end pipe sections. A closer crop comparison against Reference-01 showed the important shape mismatch: the reference tanks are **individual large squat capsules** with broad reinforcing bands, rounded end caps, clustered parallel rows, cradle hardware and mottled oxidized brass surfaces. They are not long chains of small capsules.

## Geometry changes

### Spine pressure-vessel racks

Rebuilt the spine tank rack layout:

- reduced each row from dense end-to-end tank pairs to **one large vessel per row per spine bay**;
- kept two close parallel rows per side with only a small axial stagger;
- enlarged the vessel body to radius `1.85` and length `7.20` in assembly units;
- restored larger rounded end caps after the chain layout was removed;
- added three slim broad reinforcing bands per vessel;
- added paired underside cradle rails and short radial struts back toward the spine casing;
- added short external longitudinal manifold pipes and cross-links tying each pair of rows together;
- kept small end valves proud of the dome caps.

The instance count decreased from `9649` in the intermediate paired-chain layout to `9585`, despite the added cradle/manifold hardware, because the incorrect dense tank chains were removed.

### Ring tank finish consistency

Ring tank and auxiliary-tank end caps were changed away from ivory/white nose-cap colors toward aged ochre/brass. Ring tank collars and hoops were retinted from near-black steel toward dark bronze so they read as pressure-vessel hardware rather than black pipe clamps.

## Unity validation material changes

The lookdev-only validation material path now has a separate tank-hardware classification for bands, collars, hoops and manifolds instead of letting all such parts fall through the generic dark-metal branch.

A new validation-only `CreateOxidizedMetalTexture` generator was added in `ValidationProceduralAgingUtility.cs`. Unlike the existing generic rust/grime texture, it deliberately reduces red-channel dominance in oxidized regions and retains more blue, producing a less orange, more aged-brass cast. Tank/dome/collar materials now use this dedicated oxidation texture at a broader UV scale while spine/casing materials continue using the medium industrial grime texture.

The tank palette was shifted away from saturated orange toward desaturated gold/brass. Quantitative crop comparison is still approximate because lighting and framing differ, but the bright tank-pixel median in the spine close-up moved to approximately `(123,98,68)` versus approximately `(130,104,85)` measured on a Reference-01 central tank crop. The remaining blue/value difference is documented below.

## Validation evidence

Full Sculta validation command:

```bash
tools/validate_sculta_assets.sh
```

Result: exit status `0`; strict compile succeeded for all assets; no strict `WT` failure or nonzero `NM` count was found.

Current assembly compile:

```text
OK parts=10 insts=9585
```

Current assembly critique warnings:

```text
1  lint[WARN|CONTACT_CHECK_INCOMPLETE]
1023 lint[WARN|PART_INTERSECTION]
```

The intersection count remains in the documented intentional embedded-proxy range. New tank cradle, band, valve and manifold geometry intentionally intersects the simplified pressure-vessel shells; the contact checker still reaches its pair budget once.

Unity ghost-ring lookdev completed with editor exit status `0`:

```text
tuned renderers=9595 slots=10864 material variants=688 aged meshes=1954 authored uv source meshes=427 (planar aging override)
```

Screenshots inspected:

- `build/unity-validation/screenshots/ghost_ring_unity_iso.png`
- `build/unity-validation/screenshots/ghost_ring_unity_hero.png`
- `build/unity-validation/screenshots/ghost_ring_unity_reference_axis.png`
- `build/unity-validation/screenshots/ghost_ring_unity_openarc_close.png`
- `build/unity-validation/screenshots/ghost_ring_unity_habitat_arc.png`
- `build/unity-validation/screenshots/ghost_ring_unity_tank_close.png`
- `build/unity-validation/screenshots/ghost_ring_unity_spine_tanks_crop.png`

Reference comparison crops used during the pass:

- `build/unity-validation/screenshots/ref_tanks_center_crop.png`
- `build/unity-validation/screenshots/ref_tanks_ring_crop.png`

## Visual assessment against Reference-01

Improvements:

- spine tanks now read as individual squat pressure vessels rather than continuous orange pipe sections;
- the parallel-row equipment layout is much clearer in the tank close-up;
- broad reinforcing bands create the correct pressure-vessel construction cue without the previous bead-chain silhouette;
- ring and spine tanks share a more consistent aged-brass family;
- tank end caps no longer read as white nose cones;
- oxidation/aging is now visible on the tank surfaces and the color is materially closer to Reference-01 than the previous copper-orange finish;
- manifold/cross-link hardware helps the vessels read as installed equipment rather than decorative capsules.

Remaining major gaps:

1. The oxidation still reads as fine speckle/dirt in the close diagnostic rather than the reference's broad wrinkled, patchy, heat-aged metal foil. Final treatment needs larger-scale masks, roughness variation, normal/wrinkle detail and hand-authored decals.
2. The tank color is closer but still slightly too amber/low-blue in bright areas.
3. Reinforcing bands still create a somewhat segmented/barrel-like rhythm in the close view, although far less severe than before.
4. The cradle/manifold system is visible but still thin and diagrammatic; Reference-01 has denser valves, support saddles, pipe bundles and small mounted equipment.
5. Ring-mounted vessels remain simpler than the spine vessels and still have very smooth silhouette continuity.
6. The spine central casing remains dark and primitive compared with the layered reference spine.
7. Armor repetition, service-line regularity, cage/interior scale and Earth backdrop simplicity remain unresolved.

## Recommended next pass

1. Coarsen the oxidation texture and reduce fine speckle so the validation preview better matches broad aged-metal patches.
2. Add sparse larger access plates/valve blocks on tank bodies rather than more hoop bands.
3. Improve ring-mounted tank support/manifold density using the clearer spine-vessel hierarchy as a reference.
4. Address high-rise blank faces and irregular service-line junctions.
5. Continue preserving the distinction between validation-only material convergence and final production texture/decal work.
