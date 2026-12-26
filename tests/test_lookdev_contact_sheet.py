import importlib.util
import json
import tempfile
import unittest
from pathlib import Path

from PIL import Image

ROOT = Path(__file__).resolve().parents[1]
SCRIPT = ROOT / "tools" / "build_lookdev_contact_sheet.py"
SPEC = importlib.util.spec_from_file_location("build_lookdev_contact_sheet", SCRIPT)
SHEET = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(SHEET)


class LookdevContactSheetTests(unittest.TestCase):
    def test_generates_sheet_and_json_with_missing_images_handled(self) -> None:
        with tempfile.TemporaryDirectory() as tmp:
            base = Path(tmp)
            ref_dir = base / "references"
            shot_dir = base / "build" / "unity-validation" / "screenshots"
            ref_dir.mkdir(parents=True)
            shot_dir.mkdir(parents=True)

            Image.new("RGB", (160, 90), (128, 128, 128)).save(ref_dir / "01-Ghost-Fleet.png")
            Image.new("RGB", (160, 90), (64, 64, 64)).save(shot_dir / "ghost_ring_unity_ref01_eva.png")

            payload = SHEET.build_contact_sheet(base, tile_size=(160, 90))
            sheet_file = Path(payload["contact_sheet"])
            json_file = base / "build" / "unity-validation" / "reports" / "all_scenes_audit.json"

            self.assertTrue(sheet_file.is_file())
            self.assertTrue(json_file.is_file())
            self.assertEqual(payload["scene_count"], 8)
            self.assertEqual(payload["renders_present"], 1)
            self.assertEqual(payload["references_present"], 1)

            parsed = json.loads(json_file.read_text(encoding="utf-8"))
            s01 = parsed["scenes"][0]
            self.assertTrue(s01["reference_present"])
            self.assertTrue(s01["render_present"])
            self.assertAlmostEqual(s01["luminance_mean_delta"], 64 / 255 - 128 / 255, places=3)
            self.assertFalse(parsed["scenes"][1]["render_present"])


if __name__ == "__main__":
    unittest.main()
