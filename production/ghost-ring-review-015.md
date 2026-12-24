# Ghost-ring review 015 — breached outer hull, six-spoke trusses and inhabited interior mass

Date: 2026-12-24
Branch: `modeling/ghost-ring`
Validation command: `tools/validate_sculta_assets.sh`
Scope: Reference-01 ghost-ring/station exterior only. This review intentionally does not modify GF-731 hull, docking-tunnel, airlock/corridor, shared validation harness or summary files.

## Phase goal

Review 014 improved spine mass and park terraces, but direct side-by-side comparison with `references/01-Ghost-Fleet.png` still showed a fundamental mismatch: the rings remained too much like continuous armored tires. The reference rings are predominantly opened/derelict habitat structures with only intermittent armor coverage.

This phase therefore makes a larger structural correction rather than adding more small surface detail:

1. open the cylindrical outer hull over habitat arcs;
2. breach additional selected closed/bay modules so solid armor becomes intermittent;
3. redesign spokes as six broader coherent trusses per ring instead of repeated wire bundles;
4. fill open arcs with assembly-scale habitat architecture rather than only flat deck lines;
5. extend the tapered spine ends into needle/antenna silhouettes.

## Assembly-level changes

### Outer cylindrical hull opened over habitat arcs

The continuous outer cylindrical rim is no longer instanced at all 36 module positions.

- Solid outer rim shells now exist only on the remaining solid closed/bay subset.
- Open-habitat modules receive a structural outer cage consisting of:
  - front and rear curved hoop-edge bands;
  - a narrow center hoop;
  - three deep curved mullions through the ring depth.
- Outer hoop seams, axial seams and maintenance patches are restricted to solid shell positions instead of continuing across open structure.

This is the most important visual correction so far. From exterior/iso views, the inhabited structure is now actually visible through the outer circumference instead of remaining hidden behind a continuous cylindrical tire sidewall.

### Additional breached outer hull modules

Six further closed/bay module positions, two per ring, now use the same open outer-frame treatment. Their annular front/rear skins and inner structure remain present, but the outer cylindrical armor is absent/breached.

Consequences:

- solid outer shell positions decreased from 18 to 12 across the whole assembly;
- open/breached outer-frame positions increased to 24;
- armor coverage is now intermittent and irregular without redesigning the underlying module-type map;
- the result better matches Reference-01's partial-cutaway/derelict ring construction.

Cargo support feet were extended slightly into the open frame after critique detected a `0.00059 m` unintended micro-gap. The final validation again has zero `GRAZING_GAP` warnings.

### Spoke system redesigned

The spoke layout has been restructured in all 35 spoke-related instance families.

Previous layout:

- 3 radial directions per ring;
- each direction repeated at three axial planes;
- 27 total spoke trusses across three rings;
- visually dense, harp-like bundles of fine parallel lines.

New layout:

- 6 radial directions per ring;
- axial depth alternates between three planes instead of tripling every radial direction;
- 18 total spoke trusses across three rings;
- ring-to-ring phase offsets of 0/10/20 degrees match the module seam phasing.

The truss itself is now geometrically coherent and heavier:

- longerons moved to a consistent `±1.00 m` truss envelope;
- hoops now connect the same corners as the longerons instead of floating inside them;
- web members use the same enlarged envelope;
- longeron/hoop/web radii increased;
- root plates, root connectors and ring-side plates enlarged;
- final truss ends embedded into the ring interface volume.

The result is fewer but legible structural load paths, much closer to Reference-01 than the previous dense wire fan. A small spoke/rim micro-gap warning was eliminated by embedding and slightly thickening the final z-web members.

### Habitat architecture and urban clusters

Open arcs now contain more than thin deck ribbons and garden strips.

Added assembly-scale architectural witnesses:

- six irregular small block/tower families distributed across inner, middle and outer decks;
- warm emissive window strips embedded into the inward faces of the three tower families;
- three larger contiguous urban-cluster families, one per deck level;
- each cluster unions multiple overlapping block masses into one watertight hard-surface part;
- angular positions use irregular per-module offsets rather than centered repetition.

The first mid-deck cluster produced one `FLOATING_SHELL` warning because its fourth block did not overlap the rest in axial position. The block was moved into contact; final validation has zero `FLOATING_SHELL` warnings.

These are still proxy architectural masses, not final room/building detail. Their purpose is to establish the dense multi-story inhabited fabric visible inside the Reference-01 rings.

### Spine-end needle extensions

The tapered spine ends now continue beyond the terminal cones:

- 10 m central mast per end;
- 4 m terminal needle per end;
- three curved whip-antenna members per end, arranged at 120 degree intervals;
- long axial glTF dimension increased to `231.5 m`.

The end silhouettes are still simple compared with the reference superstructure, but they no longer terminate as blunt cups.

### Preview material adjustment

Primary painted hull preview materials were brightened and metallic response reduced. Sculta materials remain identification/preview materials only; final white painted metal, grime, edge wear and lighting still require Unity lookdev validation.

## Validation

Full strict batch after all edits:

- command exit status: `0`;
- strict batch `WT` failure count: `0`;
- strict batch nonzero `NM` count: `0`;
- `ghost_ring_assembly_validation`: strict `OK`, 10 direct parts + 2453 instances.

Assembly warning state:

| Warning class | Count | Assessment |
|---|---:|---|
| `PART_INTERSECTION` | 1123 | Still dominated by intentional hard-surface embedding/contact overlaps, truss/ring interface embedding and dense architectural intersections. |
| `CONTACT_CHECK_INCOMPLETE` | 1 | Assembly pair budget still exceeded; contact critique remains incomplete. |
| `THIN_WALL` | 0 | none |
| `EXTREME_ASPECT` | 0 | none |
| `GRAZING_GAP` | 0 | none |
| `FLOATING_SHELL` | 0 | none |

Assembly GLB inspection:

| Metric | Value |
|---|---:|
| glTF nodes | 2525 |
| mesh nodes | 2463 |
| unique mesh definitions | 119 |
| primitive nodes | 2655 |
| materials | 113 |
| duplicate materials | none |
| glTF size X × Y × Z | `129.888 × 143.120 × 231.500 m` |

## Actual preview inspection

Inspected images:

- `build/sculta/ghost_ring_assembly_validation.png`
- `build/sculta/ghost_ring_assembly_review015_quad.png`
- `build/sculta/ghost_ring_assembly_habcluster_test.png`
- `build/sculta/ghost_ring_spine_crop.png`
- `build/sculta/reference01_vs_current_spokewide.png`
- `references/01-Ghost-Fleet.png`

Visual verdict:

- The station no longer reads as three continuous armored tires. Large parts of the rings are now visibly open structural/inhabited arcs.
- The six-spoke layout is a clear improvement: individual trusses are legible and no longer form the previous dense harp-like wire fan.
- Broader truss chords and enlarged end plates finally give the spokes credible load-bearing mass.
- Open arcs now contain visible architectural blocks and green/park terraces rather than empty scaffolding alone.
- The structural lattice is still much more regular and clean than Reference-01.
- Habitat architecture is still sparse and low compared with the dense multi-story interior fabric in the reference.
- Outer armor panel seams remain mechanically regular despite patch offsets.
- Spine tanks still read as simple parallel orange pipes in close crop; they need rack frames, valves, end caps and asymmetric pipe routing.
- Torn panels/cables exist but remain small and sparse relative to the reference's large damaged debris/cable masses.
- The Sculta white background/flat preview exaggerates the model-kit look; final fidelity still depends heavily on Unity lighting, grime, worn paint, decals and camera perspective.

## Remaining gaps

1. Open-habitat interiors need denser architectural fill, more height variation, guardrails/path strips and stronger window rhythm.
2. Spine-mounted tank clusters need rack frames, visible domed ends, valves, plumbing and less uniform parallel spacing.
3. Outer armor needs larger irregular panel-size variation and occasional missing/torn plating, not only seam/witness patches.
4. Damage needs a small number of larger hero tear sites rather than many small uniform flaps.
5. Detailed reusable masters still do not incorporate all assembly-proxy lessons; current open/breached outer hull exists only at assembly validation level.
6. Unity material/lookdev validation is now a high-value next step because further geometric density alone will not produce Reference-01's white painted, dirty, sunlit surface quality.

## Recommended next steps

1. Add clustered rack/frame/plumbing detail around spine tanks and radiator mounts.
2. Add one or two large hero damage sites per ring with bigger torn sheets and cable bundles spanning toward spokes.
3. Increase habitat architectural density selectively in the most camera-visible open arcs rather than uniformly everywhere.
4. Consider transferring the breached/open outer-frame logic back into the detailed reusable open-habitat master.
5. Begin a limited Unity lookdev validation for painted metal/grime/lighting after the next geometric checkpoint.
