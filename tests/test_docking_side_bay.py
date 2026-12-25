"""Native geometry checks for a two-pitch tunnel side-bay replacement."""
import shutil
import subprocess
import tempfile
import unittest
from pathlib import Path

from test_hull_shoulder import mesh_points_by_name

ROOT = Path(__file__).resolve().parents[1]


@unittest.skipUnless(shutil.which("sculta"), "Sculta CLI unavailable")
class DockingSideBayTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.work = tempfile.TemporaryDirectory()
        cls.addClassCleanup(cls.work.cleanup)
        model = ROOT / "assets/sculta/docking_tunnel_side_bay.sculta"
        path = Path(cls.work.name) / "side_bay.glb"
        subprocess.run(["sculta", "eval", "--strict", "--scene",
                        "--out", str(path), str(model)],
                       check=True, capture_output=True, text=True)
        cls.points = mesh_points_by_name(path)

    def test_two_pitch_interfaces_and_guide_datums(self):
        p = self.points
        all_points = [v for mesh in p.values() for v in mesh]
        # glTF: X, source Z, minus source Y.
        self.assertAlmostEqual(min(v[2] for v in all_points), -0.98, places=4)
        self.assertAlmostEqual(max(v[2] for v in all_points), 0.98, places=4)
        for name in ("bay_front_splice", "bay_rear_splice"):
            ring = p[name]
            self.assertAlmostEqual(max(v[0] for v in ring), 2.70, places=4)
            self.assertAlmostEqual(min(v[0] for v in ring), -2.70, places=4)
        rail = p["bay_guide_rail_left"]
        self.assertAlmostEqual(max(v[1] for v in rail), -2.070, places=4)
        self.assertAlmostEqual(min(v[0] for v in rail), -0.351, places=4)

    def test_recess_is_a_real_opening_and_has_interior_depth(self):
        p = self.points
        # Both native-cut shell pieces must contain actual cut-edge vertices
        # at the rectangular opening limits, not a texture or overlay panel.
        for name in ("bay_pressure_shell", "bay_inner_liner"):
            shell = p[name]
            self.assertTrue(any(v[0] > 2.1 and abs(abs(v[2]) - 0.59) < 1e-4
                                and -0.561 <= v[1] <= 0.801 for v in shell))
            self.assertTrue(any(v[0] > 2.1 and abs(v[1] - 0.80) < 1e-4
                                and abs(v[2]) <= 0.591 for v in shell))
        backing = p["bay_enclosure_back"]
        self.assertAlmostEqual(min(v[0] for v in backing), 3.25, places=4)
        self.assertTrue(any(k.startswith("bay_service_deck_slat") for k in p))
        self.assertIn("bay_service_cabinet", p)
        self.assertIn("bay_service_cover", p)
        self.assertIn("bay_loose_service_loop", p)
        self.assertIn("bay_inspection_lens", p)
        self.assertGreater(len(p), 35)


if __name__ == "__main__":
    unittest.main()
