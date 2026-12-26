# Combined `main` Unity Validation Report — 2026-12-26

Branch / commit: `main` @ `85d281d` (`origin/main`)  
Environment: macOS, Sculta `0.4.7`, Python 3, Unity `6000.6.0f1` (`Linear`), glTFast `6.22.0`, URP `17.6.0`

## Purpose

Close Finding #3 from `production/integration-review-2026-12-26.md` by executing fresh source validation and all seven Unity `6000.6.0f1` batch runners serially on the combined `main` merge (`85d281d`), explicitly auditing the data-core cartridge extraction / lock-plate / solenoid-plunger articulation with the new 42 mm pull-handle sleeve, verifying pinned EVA hand staging, and inspecting rendered stills.

## Source & script baseline

| Check | Result | Notes |
| --- | --- | --- |
| `tools/validate_sculta_assets.sh` | **67 / 67 passed** (`exit 0`) | Zero `ERROR`, zero `WT=(bad|fail)`, zero `NM=[1-9]` in `build/main-validation/sculta.log`. |
| `python3 -m unittest discover -s tests` | **46 tests: 37 passed, 9 skipped** | The 9 skipped tests are all in `test_reference02_lookdev.py` (`Optional Sculta/Embree lighting preview dependencies unavailable` on this macOS machine). Zero failures/errors. |
| `python3 tools/check_eva_grip.py build/sculta` | **Passed** | Left tips: thumb `-0.11`, index `-0.09`, middle `-0.08`, ring `-0.08`, pinky `-0.02 mm` (min `index_intermediate_pad -0.68 mm`). Right tips: thumb `+0.14`, index `+20.38` (extended), middle `+0.01`, ring `-0.18`, pinky `-0.07 mm` (min `pinky_intermediate_pad -0.79 mm`). |

## Sequential 7-runner Unity `6000.6.0f1` results

Executed strictly serially starting with `run_validation.sh` (which clears `build/unity-validation/screenshots/`). Total elapsed: `2m51s`. Logs retained under `build/main-validation/*.log` and `build/unity-validation/logs/unity*.log`.

| Runner | Exit | Elapsed | Shots | Max mean abs RGB diff vs `build/refactor/before/` | EVA staging |
| --- | ---: | ---: | ---: | ---: | --- |
| `run_validation.sh` (`common`) | `0` | `27s` | 178 | `0.00659` (`docking_mouth_armor_collar_armor_panel_closeup.png`) | n/a |
| `run_reference_same_angle.sh 02` | `0` | `18s` | 5 | `0.00384` (`reference02_test_close_former_main.png`) | n/a (uses legacy seated pilot kit) |
| `run_reference_same_angle.sh 03` | `0` | `20s` | 5 | `0.00140` (`reference03_diag_door_lockers.png`) | Pinned `09c8e545bb031ec068369f78db53167bef3a6134` |
| `run_reference_same_angle.sh 04` | `0` | `30s` | 3 | `0.00002` (`reference04_same_angle.png`) | Pinned `09c8e545bb031ec068369f78db53167bef3a6134` |
| `run_reference_same_angle.sh 06` | `0` | `26s` | 4 | `0.00011` (`reference06_same_angle.png`) | Pinned `09c8e545bb031ec068369f78db53167bef3a6134` |
| `run_eva_hand_lookdev.sh` | `0` | `23s` | 8 | `0.0000002` (`eva_hand_pair_overview.png`) | Working tree |
| `run_ghost_ring_lookdev.sh` | `0` | `26s` | 15 | `0.00026` (`ghost_ring_unity_hero.png`) | Working tree |
| **Total** | **7/7 `0`** | **`2m51s`** | **218** | **`0.00659`** | — |

- Common machine report (`build/unity-validation/reports/validation-report.json`, `2026-12-26T08:47:07Z`): `33` assets (`bad_assets=[]`), `42` scenes (`bad_scenes=[]`), `178` shots, `57` measurements, `15` `articulation` records; zero missing material slots, shaders, or scripts, zero slot mismatches, zero winding failures, and zero axis warnings.
- Compiler / runtime diagnostics across all 7 Unity logs: **zero `error CS`**, **zero `warning CS`**, **zero `Exception`**, **zero `Shader error`**.
- Note on URP shadow atlas warnings (all non-fatal, `2048x2048` atlas):
  - `unity-reference02-same-angle.log`: reduced additional punctual light shadow resolution by `4` to fit `18` shadow maps.
  - `unity-reference03-same-angle.log`: reduced additional punctual light shadow resolution by `2` to fit `6` shadow maps.
  - `unity-reference04-same-angle.log`: reduced additional punctual light shadow resolution by `2` to fit `13` shadow maps.
- Standard headless macOS notices (`Native extension for OSXStandalone/WebGL target not found`) appeared in all 7 logs as expected.

## Data-core articulation & 42 mm pull-handle sleeve audit

Checked directly against `validation-report.json` (`articulation` array) and visual inspection of fresh renders (`articulation_data_core_context.png`, `articulation_data_core_lock_macro.png`, `data_core_rack_service_lock_closeup.png`, `reference04_detail_cartridge.png`, `reference04_same_angle.png`):

1. **`data-core cartridge extraction`** (`ValidationSceneRoot/data_core_rack_posed/core/cartridge`):
   - Test: temporary `+0.120 m` translation along rack extraction axis.
   - Result: `group translation valid; lock plate follows cartridge`.
   - Evidence: `cartridge group parent=core, cartridge delta=(0,0,0.12), lock-plate delta=(0,0,0.12)`.
2. **`data-core service lock plunger`** (`ValidationSceneRoot/data_core_rack_posed/rack/lock/solenoid_plunger`):
   - Test: mesh-end pivot audit plus temporary `0.035 m` translation along local `X`.
   - Result: `sliding pivot plausible; spring is static geometry`.
   - Evidence: `localPosition=(-0.281,1.005,0.06), localEuler=(0,0,0), parent=lock, mesh-local origin outside bounds by 0 m; return spring is a sibling fixed mesh and does not compress procedurally`.
3. **Visual check**: `articulation_data_core_context.png` shows the extracted cartridge moving cleanly along the side bearing rails with the updated silver tubular 42 mm pull-handle sleeve seated cleanly inside the front yellow handle frame; `articulation_data_core_lock_macro.png` and `data_core_rack_service_lock_closeup.png` show the rear orange keyed connector fingers, gold sockets, PCB deck, and plunger bracket clearly without clipping; `reference04_same_angle.png` confirms the pinned shared left EVA hand wraps cleanly onto the 42 mm sleeve, and `reference04_detail_cartridge.png` confirms clean manifold/copper-fin/acrylic alignment.

## Visual inspection of other key stills

- `ghost_ring_unity_ref01_eva.png`: shared left hand grips the real `eva_service_platform` yellow rail over the `⚠ GF-731` ghost ring and Earth limb; matches baseline (`diff=0.00014`).
- `eva_hand_left_dorsal_3q.png`: fine canvas weave, orange stitched band, cobalt anodized locking ring, and broken-cloud Earth framing match baseline (`diff=0`).
- `reference02_same_angle.png`: older common tunnel + seated pilot kit remain intact (`diff=0.00357`).
- `reference03_same_angle.png` & `reference06_same_angle.png`: pinned shared right hands, props, cryo pods, and flashlight volumetric beam match baseline (`diff=0.00058`, `0.00011`).

## Honest boundaries / what remains unvalidated in Unity

- The **5 cloud-native Reference-02 `.sculta` masters** added in `85d281d` (`docking_gate_deep_service_chamber`, `docking_tunnel_lattice_midsection`, `docking_tunnel_peeled_liner`, `docking_tunnel_side_bay`, `gf731_hull_shoulder_module`) compiled cleanly as GLBs via `tools/validate_sculta_assets.sh` (`67/67`), **but are not yet included in the 33-asset common Unity manifest or staged into `ReferenceTwoSameAngleShot.cs`**.
- Optional Embree ray-traced Reference-02 preview tests (`9` skipped unit tests) were not run on this macOS host.
- Standalone Unity same-angle harnesses for Scenes `05`, `07`, and `08` remain unbuilt.
- No gameplay collision, interactive animation clearance, procedural return-spring compression, or Windows-player runtime acceptance is claimed.
