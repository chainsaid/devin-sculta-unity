# Devin integration review — 2026-12-26

## Integration scope

The merge combines main at `3b8ffeb` with `modeling/ghost-ring` at `7eb1bb9`. That branch already contains the exact heads of `modeling/scene-03-crew-airlock` (`b15d3b0`), `modeling/scene-04-data-core` (`6a0bb29`) and `modeling/scene-06-cryo-archive` (`0c3053e`); merging them again would be redundant. Both parent histories and all author branches are retained. The only textual conflict was `production/continuation.md`; its history entries were deduplicated and the inventory regenerated from the actual combined sources (67 masters). The isolated cloud Reference 02 source and native lookdev remain intact. Two Markdown whitespace-only corrections were made in the imported review notes.

## Fresh checks on combined source

| Check | Result |
| --- | --- |
| Sculta 0.4.7 strict + critique, all source masters, fresh GLBs | 67/67 passed; no bad/fail watertight or nonzero non-manifold indicators reported |
| GLB integrity scan (accessor bounds, finite positions/normals, triangle indices, material IDs, scene graph reachability/cycles) | 67/67 passed; 3,901 primitives, 20,651 nodes, 526,208 unique-mesh triangles |
| Python regression | 46/46 passed, zero skips |
| Python compile and shell syntax | Passed |
| Actual fresh Reference 02 combined native build and Embree rendering | Mouth 900×619 and cinematic 900×506, both 8 spp / 3 AO, both completed |
| EVA pinned hand staging and grip check | Passed for both hands; pinned four editor files match the working version |
| Unity project staging (no Unity execution) | Fresh common manifest, 33 input GLBs and matching SHA-256 hashes; 02/03/04/06 entry points and extra asset lists present |
| Data-core hierarchy | `cartridge_body` and `cartridge_lock_plate` descend from `cartridge`; `solenoid_plunger` is separate under `lock`/`rack` |
| Git checks | No unresolved conflicts, staged diff whitespace check passes |

The common Unity staging script was exercised without Unity. The macOS template is absent on the cloud machine, and neither the Unity editor nor a C# compiler is installed there. The branch's prior author-recorded 7-runner/218-image Unity result is useful evidence for that branch, not a fresh Unity compile, render or gameplay test of this merge. No Unity player/runtime, animation clearance or interactive collision acceptance is claimed here.

## Findings and priorities

1. **Connect Reference 02 pipelines.** The cloud-native `reference02_tunnel` composition has its own newer docking modules, exterior context and camera, while `ReferenceTwoSameAngleShot.cs` still loads the older common tunnel/pilot masters. The common Unity manifest is 33 assets, not the entire 67-master inventory; the latest cloud composition and shared EVA hands are not automatically integrated into the Unity 02 scene. Keep the separate lookdev working, then explicitly stage the newer assembly and seat the shared hands without losing the existing 02 validation baseline.
2. **Materials are not production-complete.** All 3,901 GLB primitives have valid material assignments, but only 219 (5.61%) have UV0 and tangents; 3,682 lack them. The 219 belong to both EVA hands (81 each) and part of the large ring assembly (57). No exported texture slots are present. There are 84 same-name material factor conflicts across local assets; these are not automatically errors, but deduplicating by name would be unsafe. Make semantic material IDs, UV/tangent coverage and repeatable PBR texture/mask assignment a deliberate pipeline task. The Unity preview materials are not a substitute for authored production assets.
3. **Engine checks must run again on the combined main.** Verify all seven batch entry points serially, because they share one generated project; run the common validation first because it clears screenshots. Check the data-core cartridge extraction, lock-following and plunger pivot/clearance in Unity, including the new pull-handle sleeve, not only successful import or source hierarchy. Use the existing pinned EVA release for 03/04/06; confirm common texture compilation and compare decoded screenshots to the previous per-scene checkpoints. No engine runtime test was attempted in this cloud review.
4. **Scene coverage is uneven.** 01/02/03/04/06 have independent lookdev harnesses, but 05 is partly represented by the habitat ring, and 07 and 08 have reusable asset kits without equivalent assembled same-angle harnesses. Their standalone scene assembly and visual acceptance remain open. Static assets, test images and a complete playable scene are distinct deliverables.
5. **Regression breadth.** The current 46 Python tests primarily cover native 02 assembly/lookdev and material auditing. Add native structural/placement and shared-asset regressions for 01/03/04/06, plus engine-side assertions for gameplay motion/clearance and scene-specific imports. The current tests are useful but do not prove each new scene works in Unity.

## Reproduce

Run the source validation script with Sculta on PATH, then `python -m unittest discover -s tests`, `python tools/audit_sculta_materials.py build/sculta --output build/material-audit.json`, and `python tools/check_eva_grip.py build/sculta`. The isolated native Ref02 scene is built by `python tools/build_reference02_tunnel.py --no-previews` and rendered with `python tools/lookdev/render_reference02.py --views mouth docking_cinematic --width 900 --samples 8 --ao 3`. On the Unity machine, see `tools/unity-validation/README.md` for sequential common and per-scene validation; do not treat the generated project as authoritative source.
