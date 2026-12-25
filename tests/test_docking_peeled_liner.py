"""Geometry checks for the irregular two-pitch docking tunnel insert."""
import shutil
import subprocess
import tempfile
import unittest
from pathlib import Path

from test_hull_shoulder import mesh_points_by_name

ROOT = Path(__file__).resolve().parents[1]


@unittest.skipUnless(shutil.which("sculta"), "Sculta CLI unavailable")
class DockingPeeledLinerTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.work = tempfile.TemporaryDirectory()
        cls.addClassCleanup(cls.work.cleanup)
        model = ROOT / "assets/sculta/docking_tunnel_peeled_liner.sculta"
        path = Path(cls.work.name) / "peeled.glb"
        subprocess.run(["sculta", "eval", "--strict", "--scene", "--out",
                        str(path), str(model)], check=True, capture_output=True, text=True)
        cls.points = mesh_points_by_name(path)

    def test_interfaces_and_transfer_deck(self):
        points = self.points
        vertices = [v for mesh in points.values() for v in mesh]
        # glTF X, source Z, minus source Y.
        self.assertAlmostEqual(min(v[2] for v in vertices), -0.98, places=4)
        self.assertAlmostEqual(max(v[2] for v in vertices), 0.98, places=4)
        for name in ("peeled_front_splice", "peeled_rear_splice"):
            ring = points[name]
            self.assertAlmostEqual(max(v[0] for v in ring), 2.70, places=4)
            self.assertAlmostEqual(min(v[0] for v in ring), -2.70, places=4)
        rail = points["peel_deck_rail_0"]
        self.assertAlmostEqual(max(v[1] for v in rail), -0.773, places=4)
        self.assertAlmostEqual(min(v[0] for v in rail), -0.435, places=4)
        self.assertEqual(sum(k.startswith("peel_deck_plate_") for k in points), 4)

    def test_liner_opening_does_not_cut_outer_backing(self):
        points = self.points
        def cut_edge(v):
            return v[0] > 0.4 and v[1] > 1.3 and abs(v[2]-0.65) < 1e-4
        self.assertTrue(any(cut_edge(v) for v in points["peeled_inner_liner"]))
        self.assertFalse(any(cut_edge(v) for v in points["peeled_shell_backing"]))
        self.assertTrue(any(k.startswith("peel_exposed_") for k in points))

    def test_damage_is_separate_geometry_and_preserves_passage(self):
        points = self.points
        main = points["peeled_main_leaf"]
        self.assertLess(min(v[1] for v in main), 0.80)
        self.assertGreater(max(v[1] for v in main), 1.90)
        self.assertLess(max(v[1] for v in main), 2.04)
        self.assertGreater(min(v[0] for v in main), 0.30)
        self.assertGreater(max(v[0] for v in main)-min(v[0] for v in main), 1.65)
        self.assertTrue(1.10 < max(v[1] for v in main)-min(v[1] for v in main) < 1.25)
        # The main panel hangs below the hoop, while separate supporting
        # ties extend above it. No left edge enters the lower passage.
        self.assertFalse(any(v[0] < .48 and v[1] < 1.25 for v in main))
        self.assertGreater(max(v[1] for v in points["peeled_upper_left_tie"]), 2.25)
        self.assertGreater(max(v[1] for v in points["peeled_upper_mid_tie"]), 2.1)
        for name in ("peeled_secondary_leaf", "peeled_foil_fringe",
                     "peeled_roof_loop", "peeled_parallel_loop",
                     "peeled_side_loop", "peeled_failed_lamp_case",
                     "peeled_foil_ochre_strip_a", "peeled_foil_ochre_strip_b",
                     "peeled_foil_ochre_strip_c", "peeled_lower_fine_drop",
                     "peeled_leaf_seam_vertical_right"):
            self.assertIn(name, points)
        self.assertEqual(sum(k.startswith("peel_light_lens_") for k in points), 8)
        self.assertLess(min(v[1] for v in points["peeled_foil_fringe"]), .50)


if __name__ == "__main__":
    unittest.main()
