import importlib.util
import tempfile
import unittest
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
SCRIPT = ROOT / "tools" / "check_shared_architecture.py"
SPEC = importlib.util.spec_from_file_location("check_shared_architecture", SCRIPT)
ARCH = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(ARCH)


def _seed_minimal_repo(base: Path) -> None:
    (base / "tools" / "unity-validation" / "Editor").mkdir(parents=True)
    (base / "tools" / "unity-validation" / "scenes").mkdir(parents=True)
    (base / "production").mkdir(parents=True)
    (base / "assets" / "sculta").mkdir(parents=True)
    (base / "production" / "continuation.md").write_text(
        "- `assets/sculta/sample_mesh.sculta`\n", encoding="utf-8"
    )
    (base / "tools" / "unity-validation" / "run_reference_same_angle.sh").write_text(
        f"#!/usr/bin/env bash\nEVA_REV={ARCH.EXPECTED_EVA_REV}\n", encoding="utf-8"
    )
    (base / "tools" / "unity-validation" / "scenes" / "scene_02.env").write_text(
        "WORD=Two\nMESHES=(sample_mesh)\n", encoding="utf-8"
    )
    (base / "tools" / "unity-validation" / "run_reference02_same_angle.sh").write_text(
        "#!/usr/bin/env bash\n", encoding="utf-8"
    )
    (base / "tools" / "unity-validation" / "Editor" / "ReferenceTwoSameAngleShot.cs").write_text(
        "public static class ReferenceTwoSameAngleShot {\n"
        "  public static void Render() => ReferenceShot.Run(\"02\", Execute);\n"
        "  private static void Execute() { ReferenceLookdev.ConfigureUrp(24f); ReferenceLookdev.CreateProfile(root, \"02\"); }\n"
        "}\n",
        encoding="utf-8",
    )
    (base / "assets" / "sculta" / "sample_mesh.sculta").write_text("units(\"m\")\n", encoding="utf-8")


class SharedArchitectureTests(unittest.TestCase):
    def test_current_repository_passes_architecture_gate(self) -> None:
        errors = ARCH.check_repo(ROOT)
        self.assertEqual(errors, [], "\n".join(errors))

    def test_detects_missing_eva_rev_and_point_shadow_and_duplicate_helper(self) -> None:
        with tempfile.TemporaryDirectory() as tmp:
            base = Path(tmp)
            _seed_minimal_repo(base)
            (base / "tools" / "unity-validation" / "run_reference_same_angle.sh").write_text(
                "#!/usr/bin/env bash\nEVA_REV=deadbeef\n", encoding="utf-8"
            )
            (base / "tools" / "unity-validation" / "Editor" / "ReferenceTwoSameAngleShot.cs").write_text(
                "public static class ReferenceTwoSameAngleShot {\n"
                "  private static void CreateCamera() {}\n"
                "  private static void Execute() {\n"
                "    UniversalRenderPipelineAsset urp = null;\n"
                "    ValidationUtility.AddPointLight(root, \"lamp\", Vector3.zero, 4f, 1f, Color.white, shadows: true);\n"
                "  }\n"
                "}\n",
                encoding="utf-8",
            )
            (base / "assets" / "sculta" / "BadName.sculta").write_text("units(\"m\")\n", encoding="utf-8")
            (base / "tools" / "unity-validation" / "run_reference99_same_angle.sh").write_text(
                "#!/usr/bin/env bash\n", encoding="utf-8"
            )
            (base / "tools" / "bad_tool.py").write_text("subprocess.run(['blender'])\n", encoding="utf-8")

            errors = "\n".join(ARCH.check_repo(base))
            self.assertIn("EVA_REV=", errors)
            self.assertIn("ReferenceShot.Run", errors)
            self.assertIn("ReferenceLookdev.CreateProfile", errors)
            self.assertIn("UniversalRenderPipelineAsset", errors)
            self.assertIn("re-declares shared helper 'CreateCamera'", errors)
            self.assertIn("AddPointLight", errors)
            self.assertIn("BadName.sculta", errors)
            self.assertIn("missing from production/continuation.md", errors)
            self.assertIn("run_reference99_same_angle.sh", errors)
            self.assertIn("Blender", errors)


if __name__ == "__main__":
    unittest.main()
