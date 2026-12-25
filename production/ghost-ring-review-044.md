# Ghost-ring review 044 — irregular cavity edges and internal pipe stubs

Date: 2026-12-25
Branch: `modeling/ghost-ring`

## Scope

This pass continues from `production/ghost-ring-review-043.md` and targets the missing-armor cavities created in review 037. Those cavities had real cutouts, recessed backing, ribs and a few lifted plate lips, but the opening silhouettes were still clean rectangular maintenance-vent shapes. Reference-01 armor damage is more irregular: edges are chipped/stepped, replacement plates partially cover damage, and exposed interiors contain uneven service hardware rather than orthogonal vents.

The work remains validation-proxy geometry. It does not claim production fracture meshes, debris simulation, scorching, pressure-shell thickness or final edge-wear shaders.

## Geometry changes

### Irregular cutout silhouettes

Reworked `_front_missing_tile_cutters` so each of the nine possible missing-tile cavities is no longer a single rectangular box cutter. Each cavity now uses the original central cutter plus two or three overlapping notch cutters. The notch cutters vary by radial row and angular width, producing stepped/chipped perimeter segments while remaining small enough that present armor tiles still cover the unused cutter positions.

This is an important distinction from surface-only damage: the actual front pressure-skin opening is irregular before any decorative fragment is added.

### Jagged cavity edge chips

Added a reusable `cavity_chip()` sheet helper. It creates a curved armor fragment with deterministic radial edge variation, small angular drift and slight axial unevenness. Nine long edge-chip prototypes are assigned to the same inner/mid/outer and small/wide/medium cavity families as the exposed understructure system.

The large-cavity families also receive small radial-end fragments. These end fragments use the proven `bent_ring_fragment()` helper rather than the jagged sheet helper; the first sharper jagged version self-intersected at the narrow end widths and was not retained.

### Internal pipe and cable stubs

Added a reusable `cavity_pipe_stub()` bent-tube helper. Each exposed cavity family now receives one short internal pipe stub, and the three large cavity families receive an additional thinner rubber cable stub. The pipes/cables:

- start at the recessed backing/rib depth;
- bend radially and angularly instead of following the existing orthogonal ribs;
- end closer to the armor opening after visual inspection showed the first versions were too deeply recessed;
- use dark steel, oxidized copper or rubber preview materials.

The original attempt to merge chips/pipes directly into the exposed-understructure unions produced nine new `FLOATING_SHELL` warnings because exterior chips and recessed pipes are not part of one connected shell. That approach was rejected. The final implementation uses independent single-shell prototypes instance-matched to the same cavity placement arrays, so the strict scene remains clean without fake hidden connectors.

### Placement-array refactor

The exposed-understructure instance placement arrays are now named `_front_exposed_*_ats` / `_front_exposed_*_rots` variables. The cavity chip, pipe and cable systems reuse those arrays exactly, so damage hardware appears only where the corresponding missing tile/cavity exists rather than becoming another uniform surface pattern.

## Validation evidence

Full Sculta validation command:

```bash
tools/validate_sculta_assets.sh
```

Result: exit status `0`; strict compile succeeded for all assets; no strict `WT` failure or nonzero `NM` count was found.

Current assembly compile:

```text
OK parts=10 insts=10311
```

The instance-count increase from review 043 is `+40`: independent cavity chips, end fragments, pipe stubs and cable stubs at the existing sparse cavity positions.

Current assembly critique warnings:

```text
1    lint[WARN|CONTACT_CHECK_INCOMPLETE]
1099 lint[WARN|PART_INTERSECTION]
42   lint[WARN|FLOATING_SHELL] total pre-existing warning count
1    lint[WARN|THIN_WALL] total remaining warning count
0    cavity-damage or exposed-understructure FLOATING_SHELL warnings
0    cavity-damage or exposed-understructure THIN_WALL warnings
```

The intersection count increased from `1093` to `1099` because the new damage fragments and pipe stubs intentionally overlap simplified cavity armor/backing geometry. This remains the documented embedded hard-surface proxy warning category, not final clean contact modeling. The contact checker still reaches its pair budget once, so the exact count is not a stable quality metric.

Unity ghost-ring lookdev completed with editor exit status `0`:

```text
tuned renderers=10321 slots=14427 material variants=859 aged meshes=2393 authored uv source meshes=424 (planar aging override)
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

A temporary enlarged crop of the armor-detail view was also inspected to verify cavity-edge readability. It is a generated inspection artifact only, not an authoritative validation camera.

## Visual assessment against Reference-01

Improvements:

- the visible missing-plate openings no longer have perfectly rectangular outer silhouettes;
- stepped notches are readable in the dedicated armor-detail crop even before material-level wear is applied;
- edge chips and existing lifted plate lips now overlap parts of the openings, making the damage feel less like a clean maintenance vent;
- thin internal pipe/cable witnesses are visible inside the cavities and no longer follow only the original orthogonal rib directions;
- wide and reference-axis views show no obvious unintended peppering of holes across tiles that should remain closed.

Remaining major gaps:

1. The pipes are still subdued because cavity interiors receive little fill light. This is a lighting/visibility problem as much as a geometry problem.
2. The chips are still thin validation sheets, not true fractured pressure-shell edges with thickness layers, torn honeycomb or bent fastener lines.
3. The cutter notches are stepped rectangular geometry. They read better at validation scale but are not organic fracture silhouettes.
4. Some internal structure remains too orthogonal; the pipe stubs are a first break in that order rather than a complete service-interior redesign.
5. The armor tile field itself remains too clean/repetitive, and larger tonal grouping, stains, fasteners and occasional larger missing panels are still missing.
6. Continuous terrace backing planes, primitive spine ends, final material wear, dark-structure/fill-light response and tank oxidation balance remain unresolved.

## Recommended next pass

1. Rebalance fill lighting and dark-structure response so cavity pipes, service runs and cage interiors are readable without flattening the deep-space contrast.
2. Rebalance tank ochre oxidation response after the lighting pass.
3. Reduce armor tile-field regularity with larger plate-size variation, occasional larger missing/offset panels and stronger tonal/value grouping.
4. Add sparse lap plates/cover straps over selected hoop-seam breaks.
5. Segment and radially step continuous terrace backing/lattice planes that still flatten the inhabited arcs.
