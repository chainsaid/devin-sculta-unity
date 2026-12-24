# Ghost-ring review 010 — habitat deck variation and edge rails

Date: 2026-12-24
Branch: `modeling/ghost-ring`
Validation command: `tools/validate_sculta_assets.sh`
Scope: Reference-01 ghost-ring/station exterior only. This review intentionally does not modify GF-731 hull, docking-tunnel, airlock/corridor, shared validation harness or summary files.

## Phase goal

The habitat insert already contained three concentric deck layers, bulkheads, windows and service lines, but the decks still read as nearly uniform dark shelving. This phase adds controlled intra-module variation without breaking the reusable 30° interface envelope.

## Detailed insert changes

`assets/sculta/ghost_ring_habitat_insert.sculta` now includes:

1. **Deck material/panel variation**
   - each of the three deck families is split into standard and variant plates;
   - variant positions differ per radial deck;
   - colors shift toward dark green-gray, brown-gray and blue-gray rather than random noise;
   - all plates retain identical interface dimensions.

2. **Segmented edge rails**
   - front/rear edge rails for inner, middle and outer deck layers;
   - ten short manufactured rail segments per deck edge;
   - yellow EVA-oriented rails on selected front edges and bright steel elsewhere;
   - no continuous paper-thin circular lines.

3. **Window shutter interruptions**
   - three half-shuttered/darkened window cells;
   - these interrupt the regular warm-window rows and make the inhabited layer feel partially aged/used.

Instance count increased from 145 to 208. The insert remains a standalone reusable master; it does not duplicate the open shell.

## Validation

The full strict batch completed with exit status `0`. Across all current `.sculta` logs:

- `WT=bad/fail` count: `0`;
- nonzero `NM` count: `0`.

Habitat-insert lint classes:

| Asset | `PART_INTERSECTION` | `GRAZING_GAP` | `THIN_WALL` | `EXTREME_ASPECT` |
|---|---:|---:|---:|---:|
| `ghost_ring_habitat_insert` | 95 | 0 | 0 | 0 |

The increased intersection count is expected because edge rails intentionally seat into deck edges and variant plates occupy the same structural joints. These are hard-surface attachment/interpenetration warnings, not WT/NM failures.

The build-only open shell+insert composite was regenerated and strictly evaluated:

- strict exit status `0`;
- 18 direct parts and 241 instance placements;
- no `THIN_WALL`, `EXTREME_ASPECT` or `GRAZING_GAP` warnings;
- 169 `PART_INTERSECTION` warnings across intentional shell/insert structural embedding.

GLB inspection:

| Asset | GLB nodes | Mesh nodes | Unique meshes | Primitives | Materials | glTF size X × Y × Z | Duplicate materials |
|---|---:|---:|---:|---:|---:|---|---|
| `ghost_ring_habitat_insert` | 237 | 208 | 27 | 208 | 22 | `8.811 × 26.506 × 8.247 m` | none |
| build-only open module composite | 314 | 259 | 50 | 261 | 43 | `13.888 × 31.348 × 10.470 m` | none |

## Actual preview inspection

Inspected images:

- `build/sculta/ghost_ring_habitat_insert.png`
- `build/sculta/ghost_ring_open_module_composite.png`

Visual verdict:

- Deck layers now show visible plate-to-plate tonal variation in edge and iso views.
- Short rails clarify the deck edges and reduce the flat-shelf read.
- Window shutters add useful interruption to the regular lit rows.
- In the open-shell composite, the added detail remains visible through the exposed face but does not overwhelm the larger armor/lattice structure.
- The insert still reads darker and more block-like than Reference-01 because the preview has no final Unity lighting, glass reflection, grime or atmospheric perspective.

## Remaining gaps

1. Rails are still simple curved tubes without posts/brackets.
2. Deck surfaces could use localized grates, recessed walkways and equipment footprints.
3. Open-module composite remains build-only rather than a committed multi-part master.
4. Rim-mounted exterior equipment still needs support frames/cable trays and closeup validation.
5. Unity material/lighting validation remains necessary for final realism.

## Next executable steps

1. Add sparse rail posts/brackets at deck edges without creating long thin unsupported geometry.
2. Add a few recessed walkway/grate strips to deck plates.
3. Validate a rim-mounted equipment closeup and its support frames.
4. Continue preserving strict WT/NM health.
