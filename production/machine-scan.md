# Machine scan — Deep Orbit production start

Date: 2026-12-22
Repository revision when scanned: `38a0cf2` (`Adapt prompt for a Sculta-only asset pipeline`)

## Actual local machine

| Item | Observed value |
|---|---|
| Host machine | macOS system, model identifier `Mac16,10` |
| OS | macOS 27.3, build `26C62` |
| CPU architecture | `arm64` |
| CPU cores | 10 logical / 10 physical |
| RAM | 17,179,869,184 bytes (16 GiB) |
| GPU | Apple M4 integrated GPU, 10 cores, Metal 4 |
| Main display | Mi Monitor, 3440×1440 physical, 100 Hz, UI scaling 1720×720 |
| Project volume | `/Volumes/SSD`, 829 GiB total, 326 GiB available at scan time |
| Node | v26.15.1 at `/opt/homebrew/bin/node` |
| Rust/Cargo | cargo 1.100.1 at `/opt/homebrew/bin/cargo` |
| Sculta CLI | `sculta 0.4.7` at `/Volumes/SSD/zhaozhenlong/.local/bin/sculta` |

## Unity/Windows target status

The Deep Orbit prompt now targets **Windows + Unity 6000.6.0f1**. Unity Hub is installed locally, with these editors present:

- `/Applications/Unity/Hub/Editor/2022.3.62f2`
- `/Applications/Unity/Hub/Editor/6000.6.0f1`

Unity `.glb` editor import requires the Unity glTFast package (`com.unity.cloud.gltfast`).

Validated on 2026-12-23 by `production/unity-validation-001.md`:

- Unity editor `6000.6.0f1` can run the validation batch in `-batchmode` without `-nographics` and exit successfully.
- The disposable validation project uses glTFast `6.22.0`, URP `17.6.0`, Linear color space, the template-derived `PC_RPAsset` and quality level `PC`.
- The reusable scaffold is `tools/unity-validation/`; generated project/render artifacts remain in ignored `build/unity-validation/`.
- License entitlement resolution succeeded. One non-fatal access-token refresh line appeared in the editor log, followed by successful license update; it did not block validation.

No Epic/UE installation was detected at the previously checked locations, but Unreal is no longer relevant to the current pipeline:

- `/Users/Shared/Epic Games`
- `/Applications/Epic Games Launcher.app`
- `~/Library/Application Support/Epic`

Consequences:

1. Unity preview, scene assembly and import calibration can be performed locally if desired.
2. Windows player/gameplay acceptance still cannot truthfully be claimed from this macOS editor alone; final Windows behavior must be checked on a Windows machine or controlled remote Windows workstation.
3. The user's current goal is modeling rather than game production, so engine validation is optional and should not block asset production.

## Non-blocking work now in progress locally

- Sculta-only hard-surface asset prototyping.
- Parametric modular construction standards.
- Reference-image shot breakdowns.
- Export/import calibration assets and measured-dimension records.
- Production continuation documentation.

## Important calibration note

The current Sculta CLI reports version `0.4.7`, while the earlier installation smoke test also reported `sculta 0.7`; treat `0.7` as the release series and `0.4.7` as the CLI-reported semantic version unless upstream documentation says otherwise. All generated meshes must still satisfy the strict contract: `WT=ok`, `NM=0`, no unexpected boundary edges.
