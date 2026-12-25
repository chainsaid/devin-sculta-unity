# Cloud Reference-02 integrated tunnel and receiving chamber

Date: 2026-12-25. Native Sculta scenic assembly, not a game level.

## Reproduce

With Sculta 0.4.7 on PATH:

```bash
python tools/build_reference02_tunnel.py
python -m unittest discover -s tests -v
tools/validate_sculta_assets.sh
```

The checked-in recipe is `assets/assembly/reference02_tunnel.json`.
The builder generates one native Sculta source and GLB under
`build/reference02_tunnel/`, plus five fixed camera PNGs. Use
`--no-previews` for geometry only or `--out DIR` for a separate output.
All original masters remain unchanged. No additional render engine is
needed. The builder namespaces native declarations and groups, translates
individual solid parts and instances, and retains original material names.
The two selected deck subsets reuse the existing midsection deck source
only; they do not insert duplicate cylindrical shells. The assembly does
not import external geometry, change source masters, or duplicate the
original Unity scenes.

## Layout (source metres, Z up, approach along +Y)

| Module | Center Y | Axial coverage |
| --- | ---: | --- |
| Plain | 0.49 | 0.00–0.98 |
| Peeled liner | 1.96 | 0.98–2.94 |
| Plain | 3.43 | 2.94–3.92 |
| Recessed maintenance bay | 4.90 | 3.92–5.88 |
| Two transfer-deck-only overlays | 4.41 and 5.39 | same bay span |
| Plain ×3 | 6.37, 7.35, 8.33 | 5.88–8.82 |
| Existing far-end gate | 8.99 | circular interface begins 8.82 |
| Deep service chamber | 8.99 | its local entry starts 0.84, world 9.83; end 15.74 |

Nine original 0.98 m tile pitches yield 8.82 m of axial tunnel.
The five plain tiles retain their native transfer deck; the peeled insert
has its own matching deck. Two additional deck plate/grate/rail subsets
bridge the maintenance bay. In the assembled context, the gate master
left a bright void around its free-standing rectangular frame. The
assembly-only native `reference02_gate_deck_bridge.sculta` introduces a
circular backing with an actual rectangular opening, a narrow header
closure, and a short sloped transition deck with narrowing guide strips.
These local adapters preserve the original gate and chamber masters and
close their large silhouette discontinuities. They are scenic geometry
rather than certified dimensions or traversability.

The five inspection views show the approach, peeled liner, side bay,
gate threshold and deep chamber. In the revised approach image, the
hanging pale panel and exposed cables form a distinct upper-right shape,
followed by the side service opening and an uninterrupted deck path.
The gate view confirms the darker enclosed end with visible illuminated
receiving chamber behind it. Native Sculta lights are emissive identifiers;
the images lack the reference's advanced weathering, cinema lighting,
volumetric effects and high-fidelity material textures. This assembly is
an inspectable geometry checkpoint, not final photorealism.

## Verification

- Generated native assembly passes strict evaluation: 284 named parts,
  1,797 instances, all reported named meshes WT=ok, NM=0, B=0.
- GLB: 2,345 nodes, 2,081 mesh nodes, 604 meshes, 2,097 primitives,
  164 materials with zero duplicate slots. Bounds 6.139 × 5.440 × 15.740 m.
- All 37 original strict native masters pass.
- All 19 regression tests pass, including the new assembly tests.
  Fresh exports are used to match the name, vertex count and translated
  bounds of every one of the 2,066 included master mesh nodes against the
  corresponding node in the composed scene. The remaining 15 meshes are
  exactly the assembly adapter components. Tests verify every tunnel
  splice plane, the circular gate interface, chamber entry plane and
  retained deck-rail datum, as well as the new deck transition coverage.
- Five native camera renders were generated; approach, peel detail,
  maintenance bay and gate were visually inspected. Individual native
  masters retain their documented assembly overlap warnings. Full
  cross-module collision, final PBR, rigging and gameplay are not accepted
  by this static geometric check.
