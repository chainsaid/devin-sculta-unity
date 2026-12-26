#!/usr/bin/env python3
"""Static architectural gate for Deep Orbit shared Unity & Sculta conventions."""

from __future__ import annotations

import re
import sys
from pathlib import Path

EXPECTED_EVA_REV = "09c8e545bb031ec068369f78db53167bef3a6134"
SCULTA_NAME_RE = re.compile(r"^[a-z0-9_]+\.sculta$")
SCENE_ENV_RE = re.compile(r"^scene_([0-9]{2})\.env$")
WRAPPER_RE = re.compile(r"^run_reference([0-9]{2})_same_angle\.sh$")
WORD_RE = re.compile(r"^WORD=([A-Za-z]+)\s*$", re.MULTILINE)
MESHES_RE = re.compile(r"^MESHES=\(([^)]*)\)\s*$", re.MULTILINE)
DUP_HELPER_RE = re.compile(
    r"\b(?:private|internal|public)\s+static\s+[\w<>\[\],.]+\s+"
    r"(CreateCamera|SetPose|ConfigureUrp|ApplyBoxProjection)\s*\("
)
POINT_SHADOW_RE = re.compile(r"\bAddPointLight\s*\([^;]*?\bshadows\s*:\s*true", re.DOTALL)
BLENDER_RE = re.compile(r"\bblender\b", re.IGNORECASE)
BLENDER_BAN_RE = re.compile(r"(no|not|never|don't|do not|without|forbid|ban|excl)\b.*\bblender\b", re.IGNORECASE)


def check_repo(root: Path) -> list[str]:
    """Return a list of architectural violations under *root* (empty means pass)."""
    errors: list[str] = []
    unity_dir = root / "tools" / "unity-validation"
    editor_dir = unity_dir / "Editor"
    scenes_dir = unity_dir / "scenes"
    sculta_dir = root / "assets" / "sculta"
    runner = unity_dir / "run_reference_same_angle.sh"

    # 1. Shared runner preserves pinned EVA_REV.
    if not runner.is_file():
        errors.append(f"missing shared runner: {runner.relative_to(root)}")
    else:
        runner_text = runner.read_text(encoding="utf-8")
        if f"EVA_REV={EXPECTED_EVA_REV}" not in runner_text:
            errors.append(f"{runner.relative_to(root)} must preserve EVA_REV={EXPECTED_EVA_REV}")

    # 2. Scene env manifests map cleanly to C# shot classes and thin wrappers.
    if not scenes_dir.is_dir():
        errors.append(f"missing scenes config directory: {scenes_dir.relative_to(root)}")
    else:
        env_files = sorted(scenes_dir.glob("scene_*.env"))
        if not env_files:
            errors.append(f"no scene_*.env manifests found in {scenes_dir.relative_to(root)}")
        for env_path in env_files:
            m = SCENE_ENV_RE.match(env_path.name)
            if not m:
                errors.append(f"invalid scene env filename: {env_path.name}")
                continue
            num = m.group(1)
            text = env_path.read_text(encoding="utf-8")
            word_m = WORD_RE.search(text)
            meshes_m = MESHES_RE.search(text)
            if not word_m:
                errors.append(f"{env_path.relative_to(root)} missing WORD=<Word>")
                continue
            if not meshes_m or not meshes_m.group(1).strip():
                errors.append(f"{env_path.relative_to(root)} missing non-empty MESHES=(...)")
                continue
            word = word_m.group(1)
            shot_file = editor_dir / f"Reference{word}SameAngleShot.cs"
            wrapper = unity_dir / f"run_reference{num}_same_angle.sh"
            if not shot_file.is_file():
                errors.append(f"{env_path.relative_to(root)} references missing shot class {shot_file.name}")
            if not wrapper.is_file():
                errors.append(f"{env_path.relative_to(root)} missing wrapper script {wrapper.name}")

    # 3. Every Reference*SameAngleShot.cs uses shared modules and avoids point-light shadow overflow.
    if editor_dir.is_dir():
        for shot_path in sorted(editor_dir.glob("Reference*SameAngleShot.cs")):
            text = shot_path.read_text(encoding="utf-8")
            rel = shot_path.relative_to(root)
            if "ReferenceShot.Run(" not in text:
                errors.append(f"{rel} must enter via ReferenceShot.Run(...)")
            if "ReferenceLookdev.CreateProfile(" not in text:
                errors.append(f"{rel} must create post profile via ReferenceLookdev.CreateProfile(...)")
            if "UniversalRenderPipelineAsset" in text:
                errors.append(
                    f"{rel} must configure URP via ReferenceLookdev.ConfigureUrp(...) rather than mutating UniversalRenderPipelineAsset directly"
                )
            for dup in DUP_HELPER_RE.finditer(text):
                errors.append(f"{rel} re-declares shared helper '{dup.group(1)}'")
            for sh in POINT_SHADOW_RE.finditer(text):
                line = text.count("\n", 0, sh.start()) + 1
                errors.append(f"{rel}:{line} enables shadows: true on AddPointLight (use Spot/Directional)")

    # 4. Zero Blender usage in tools/ scripts.
    tools_dir = root / "tools"
    if tools_dir.is_dir():
        for path in sorted(tools_dir.rglob("*")):
            if not path.is_file() or path.suffix not in {".py", ".sh", ".cs"}:
                continue
            if path.name == "check_shared_architecture.py":
                continue
            text = path.read_text(encoding="utf-8", errors="ignore")
            for idx, line in enumerate(text.splitlines(), start=1):
                if not BLENDER_RE.search(line):
                    continue
                stripped = line.lstrip()
                if stripped.startswith(("#", "//")) and BLENDER_BAN_RE.search(line):
                    continue
                if BLENDER_BAN_RE.search(line):
                    continue
                errors.append(f"{path.relative_to(root)}:{idx} contains disallowed Blender reference")

    # 5. All authoritative Sculta filenames use lowercase snake_case and stay synced with continuation.md.
    continuation = root / "production" / "continuation.md"
    continuation_text = continuation.read_text(encoding="utf-8") if continuation.is_file() else None
    if sculta_dir.is_dir():
        for sculta_path in sorted(sculta_dir.iterdir()):
            if sculta_path.suffix != ".sculta":
                continue
            if not SCULTA_NAME_RE.match(sculta_path.name):
                errors.append(f"{sculta_path.relative_to(root)} must use lowercase snake_case")
            if continuation_text is not None and f"assets/sculta/{sculta_path.name}" not in continuation_text:
                errors.append(f"{sculta_path.relative_to(root)} is missing from production/continuation.md")

    # 6. Every run_referenceXX_same_angle.sh wrapper maps to a scenes/scene_XX.env manifest.
    if unity_dir.is_dir():
        for wrapper_path in sorted(unity_dir.glob("run_reference[0-9][0-9]_same_angle.sh")):
            wm = WRAPPER_RE.match(wrapper_path.name)
            if not wm:
                continue
            env_path = scenes_dir / f"scene_{wm.group(1)}.env"
            if not env_path.is_file():
                errors.append(f"{wrapper_path.relative_to(root)} missing matching manifest {env_path.relative_to(root)}")

    return errors


def main() -> int:
    root = Path(__file__).resolve().parents[1]
    if len(sys.argv) > 1:
        root = Path(sys.argv[1]).resolve()
    errors = check_repo(root)
    if errors:
        for err in errors:
            print(f"ARCH_FAIL: {err}", file=sys.stderr)
        return 1
    env_count = len(list((root / "tools" / "unity-validation" / "scenes").glob("scene_*.env")))
    shot_count = len(list((root / "tools" / "unity-validation" / "Editor").glob("Reference*SameAngleShot.cs")))
    sculta_count = len(list((root / "assets" / "sculta").glob("*.sculta")))
    print(f"ARCH_OK: scenes={env_count} shots={shot_count} sculta={sculta_count} eva_rev={EXPECTED_EVA_REV}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
