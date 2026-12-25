# Ghost-ring review 050 — terminal end-wall inhabited bays

Date: 2026-12-25
Branch: `modeling/ghost-ring`

## Scope

This pass continues from `production/ghost-ring-review-049.md` and targets the broad flat architectural walls visible inside the open habitat arcs. The armor field is still imperfect, but review 049 already deprioritized further small armor-tile variation because the larger remaining mismatch is the lack of architectural relief inside the arcs.

The goal was narrow: put real inhabited relief on the exposed broad terminal/end-wall faces of the terrace-row masses, without adding another layer of small maintenance decals.

This remains validation-proxy box/sheet geometry. It does not claim production balcony doors, interior rooms, railings, cloth, furniture, final glazing or final wear.

## Diagnostic corrections

Three incorrect or incomplete placement hypotheses were tested and rejected before the final geometry was kept:

1. **Internal hoop-step faces.** The first bays were placed on z-facing step planes between neighboring terrace-row blocks. Magenta visibility tests showed almost no exposed surface. Inspection of the row dimensions showed why: neighboring row blocks overlap in z, so most of those step planes are internal contact surfaces rather than visible exterior walls.
2. **Terminal faces with the wrong cohort.** Moving the bays to the outer terminal z-faces produced only weak visibility, but that test was invalid for the largest mid-terrace case: the bay was assigned to a skip cohort that excluded the camera-visible `-54.2°` module.
3. **Negative-y axial faces.** A thin-y axial facade version was then tested. It produced some visible evidence, but mostly narrow strips on the main central wall. A six-direction colored probe test (`±X`, `±Y`, `±Z`) showed that the broad central exposed wall is primarily the negative-z terminal end wall, not the negative-y axial face.

The temporary magenta/probe materials were removed completely. No diagnostic color material remains in the authoritative source.

## Final geometry changes

Added one parametric `terrace_terminal_endwall_bay` prototype family under:

```text
ghost_ring_assembly/rings/open_habitat/architecture/terrace_rows/terminal_endwall_bays
```

Each connected bay consists of:

- a dark recessed face-parallel panel;
- one warm and one ivory inhabited window insert;
- two vertical fin strips with different tones;
- a cantilevered horizontal cap/sunshade;
- a lower utility mass embedded into the recess plane.

The pieces overlap in z so each bay is one connected hard-surface assembly rather than a group of floating decorative boxes.

Six sparse placements were added:

- inner terrace negative terminal face, scale `1.22`, skip0 cohort;
- inner terrace positive terminal face, scale `0.96`, skip1 cohort;
- mid terrace negative terminal face, scale `1.48`, skip0 cohort;
- mid terrace positive terminal face, scale `0.94`, skip2 cohort;
- outer terrace negative terminal face, scale `1.20`, skip0 cohort;
- outer terrace positive terminal face, scale `0.92`, skip0 cohort.

The negative terminal faces use outward-negative z relief; the positive terminal faces mirror outward-positive. The larger mid negative placement is intentionally in the skip0 cohort containing the camera-visible `-54.2°` module.

## Validation evidence

Full Sculta validation command:

```bash
tools/validate_sculta_assets.sh
```

Result: exit status `0`; strict compile succeeded for all assets.

Current assembly compile:

```text
OK parts=10 insts=10521
```

Net instance-count change from review 049:

```text
+72 terminal end-wall bay instances
```

Current assembly critique warning totals:

```text
1    lint[WARN|CONTACT_CHECK_INCOMPLETE]
1136 lint[WARN|PART_INTERSECTION]
42   lint[WARN|FLOATING_SHELL] total pre-existing warning count
1    lint[WARN|THIN_WALL] total remaining warning count
7    lint[WARN|GRAZING_GAP] total pre-existing warning count
0    terminal-bay FLOATING_SHELL warnings
0    terminal-bay THIN_WALL warnings
0    terminal-bay GRAZING_GAP warnings
```

The intersection count increased from `1125` to `1136` because the bays intentionally overlap the simplified terrace masses and their existing service/pipe layers. This remains the documented embedded hard-surface proxy warning category. The contact checker still reaches its pair budget once, so the exact count is not a stable quality metric.

Unity ghost-ring lookdev completed with editor exit status `0`:

```text
tuned renderers=10531 slots=15629 material variants=897 aged meshes=2603 authored uv source meshes=464 (planar aging override)
```

Screenshots inspected:

- `build/unity-validation/screenshots/ghost_ring_unity_iso.png`
- `build/unity-validation/screenshots/ghost_ring_unity_hero.png`
- `build/unity-validation/screenshots/ghost_ring_unity_openarc_close.png`
- `build/unity-validation/screenshots/ghost_ring_unity_habitat_arc.png`
- `build/unity-validation/screenshots/ghost_ring_unity_service_detail.png`
- `build/unity-validation/screenshots/ghost_ring_unity_armor_detail.png`

## Visual assessment against Reference-01

Improvements:

- the broad central terminal wall in the habitat close view is no longer only a flat peach/tan plane with cables;
- dark recesses, warm/ivory windows, fins, caps and utility masses now give selected end walls an inhabited architectural scale;
- the relief is sparse and uneven rather than a repeated full-width pasted facade;
- the probe-driven placement avoids the earlier mistake of detailing hidden internal contact planes.

Remaining major gaps:

1. The bays are still subtle at wide ring scale and are partly visually competed with by existing red/copper service lines and black cage members.
2. The terminal end walls still lack true room-depth balconies, railings, door thresholds and dark interior volumes.
3. Several large broad walls remain mostly flat, especially where the camera sees a face not covered by the sparse skip cohorts.
4. The open arcs remain far below Reference-01's dense multi-story city fabrication, vegetation, scaffold layering and inhabited light distribution.
5. This pass improves end-wall relief only; it does not solve the flat outer armor shell, final material wear or cinematic lighting gaps.

## Recommended next pass

1. Convert a small number of these shallow terminal fin/cap bays into true balcony/room volumes: deeper dark recesses, projecting floor slabs, railings and side walls.
2. Add a few asymmetric secondary utility/balcony attachments around the existing terminal bays rather than increasing a uniform bay count everywhere.
3. Continue to use colored visibility probes when changing facade orientation or cohort placement; do not rely on geometric intuition alone.
4. Only after the architectural wall depth improves, return to broader material/grime treatment for the continuous armor shell.
