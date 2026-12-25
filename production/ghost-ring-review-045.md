# Ghost-ring review 045 — fill-light, dark-metal and tank-oxide response rebalance

Date: 2026-12-25
Branch: `modeling/ghost-ring`

## Scope

This pass follows `production/ghost-ring-review-044.md` and is intentionally **validation-only**. No Sculta geometry or `.sculta` source was edited. The target was the visibility problem identified in reviews 041 and 044: shadowed dark structural metal still tended to collapse toward black, cavity/service detail was harder to read than the geometry warranted, and oxidized tank surfaces were compressed into black-brown rather than warm dirty ochre.

The work does not claim final production lighting, reflection capture, baked indirect light, production PBR textures or per-shot cinematic grading. It is a maintainability-minded correction to the existing ghost-ring Unity lookdev validation rig.

## Validation lighting changes

The previous rig used a low blue flat ambient term, a strong warm key, weak earthshine and a weak opposite fill. That preserved deep-space contrast, but it left too much of the model dependent on direct key exposure. Since the validation scene has no meaningful reflection environment or baked bounce, high-metallic preview materials became especially fragile in shadow.

The rig now uses:

- flatter, more neutral ambient light: approximately `(0.140, 0.130, 0.128)` instead of the older colder `(0.085, 0.096, 0.126)`;
- slightly reduced key shadow strength: `0.84` instead of `0.88`;
- stronger blue earthshine: intensity `0.55` instead of `0.32`;
- stronger opposite bounce/rim fill: intensity `0.90` instead of `0.42`;
- slightly reduced validation post contrast: `14` instead of `18`.

The stronger bounce values are intentionally validation proxies for reflected spacecraft/earthlight. They are not a claim that deep space has atmospheric ambient light.

## Material-response changes

The material pass did not add noise or another ad-hoc texture layer. It adjusted the response of existing validation material classes:

- primary structural metal metallic range reduced from `0.26–0.44` to `0.20–0.34`;
- secondary lattice metallic range reduced from `0.18–0.34` to `0.14–0.26`;
- dark structural metal metallic range reduced from `0.52–0.84` to `0.28–0.52`;
- dark structural metal diffuse response lifted modestly, rather than only increasing light intensity;
- copper-service metallic response reduced from `0.42` to `0.30`;
- tank hardware metallic range reduced from `0.34–0.56` to `0.24–0.44`;
- tank cap/equipment metallic ranges reduced to `0.12–0.24`;
- tank equipment color response shifted warmer and slightly lighter.

These are validation approximations for oxidized/painted metal. They deliberately move away from treating every spacecraft surface as clean high-metallic bare metal in a reflectionless test scene.

## Tank oxidation texture change

The shared procedural oxidized-metal texture remains deterministic and uses the same seed/pattern scale. Two aspects were rebalanced:

- tank-grime amplitude reduced from `0.34` to `0.30` so oxidation does not crush the underlying ochre albedo;
- oxidation color response is less blue/cyan and less red-suppressed, preserving a warmer dirty-metal read while retaining stains, streaks and fine scratches.

This is a moderate correction, not removal of the dirty variation.

## Validation evidence

Unity ghost-ring lookdev command completed with editor exit status `0`:

```text
tuned renderers=10321 slots=14427 material variants=859 aged meshes=2393 authored uv source meshes=424 (planar aging override)
```

The instance/slot counts match review 044 because no geometry was changed.

Screenshots inspected:

- `build/unity-validation/screenshots/ghost_ring_unity_iso.png`
- `build/unity-validation/screenshots/ghost_ring_unity_hero.png`
- `build/unity-validation/screenshots/ghost_ring_unity_reference_axis.png`
- `build/unity-validation/screenshots/ghost_ring_unity_openarc_close.png`
- `build/unity-validation/screenshots/ghost_ring_unity_habitat_arc.png`
- `build/unity-validation/screenshots/ghost_ring_unity_service_detail.png`
- `build/unity-validation/screenshots/ghost_ring_unity_armor_detail.png`
- `build/unity-validation/screenshots/ghost_ring_unity_tank_close.png`

A temporary enlarged armor-cavity crop was also inspected. Baseline screenshots copied before editing (`baseline044_*`) were compared against the final screenshots.

Simple generated-image mean-byte comparisons are not aesthetic proof, but they help check whether the correction is actually visible:

```text
tank close       mean 59.66 -> 63.45
armor detail     mean 66.90 -> 69.94
service detail   mean 71.33 -> 73.14
reference axis   mean 30.11 -> 30.70
```

A sampled upper-ring tank shadow region moved from approximately RGB `(55, 47, 37)` to `(70, 60, 48)`. The much smaller reference-axis change is important: the correction lifts near/detail views without globally flattening the wide deep-space composition.

## Visual assessment against Reference-01

Improvements:

- shadowed lattice and cage members retain more edge/value separation instead of becoming a single black scaffold mass;
- service runs and inhabited-arc equipment remain readable at close range;
- cavity pipes/ribs are still dark, but the nearest diagonal pipe and backing structure are now easier to distinguish in the enlarged armor crop;
- ring tank shoulders and auxiliary bottles read warmer and more ochre rather than purely black-brown;
- oxidized tank variation remains visible rather than being uniformly brightened;
- the reference-axis view still preserves strong black negative space inside the ring void.

Remaining limitations:

1. This is still a reflectionless validation scene. Metallic response is approximated by diffuse-light balancing, not by a production reflection probe, baked indirect lighting or final PBR texture set.
2. Deep cavity interiors remain very dark. That is partly correct for armor damage, but the internal pipe stubs still do not have the crisp readability of Reference-01 service hardware.
3. The opposite fill is global, so it cannot selectively reproduce local bounce inside every cavity or open arc.
4. Tank bodies still have broad smooth dark zones; oxidation is visible mostly at highlights, caps and smaller auxiliary vessels.
5. Armor tile repetition, missing lap plates, continuous terrace backing planes and opposite-face facade relief are unaffected because this pass intentionally avoided geometry edits.

## Recommended next pass

1. Reduce armor tile-field regularity with larger plate-size variation, occasional larger missing/offset panels and stronger tonal/value grouping.
2. Add sparse lap plates/cover straps over selected hoop-seam breaks.
3. Segment and radially step continuous terrace backing/lattice planes that still flatten the inhabited arcs.
4. Continue opposite-face facade relief so inward-looking pod/terrace surfaces do not remain flat embedded walls.
5. If cavity hardware remains too dark after those geometry passes, consider localized validation bounce cards or production-style reflection probes rather than further global brightening.
