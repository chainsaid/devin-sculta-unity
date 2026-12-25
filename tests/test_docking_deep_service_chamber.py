"""Native geometry agreement for the alternate downstream docking chamber."""
import shutil
import subprocess
import tempfile
import unittest
from pathlib import Path

from test_hull_shoulder import mesh_points_by_name

ROOT = Path(__file__).resolve().parents[1]


@unittest.skipUnless(shutil.which("sculta"), "Sculta CLI unavailable")
class DockingDeepServiceChamberTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.work = tempfile.TemporaryDirectory()
        cls.addClassCleanup(cls.work.cleanup)
        cls.parts = {}
        for name in ("docking_tunnel_far_end_gate", "docking_gate_deep_service_chamber"):
            source = ROOT / "assets/sculta" / (name + ".sculta")
            out = Path(cls.work.name) / (name + ".glb")
            subprocess.run(["sculta", "eval", "--strict", "--scene",
                            "--out", str(out), str(source)], check=True,
                           capture_output=True, text=True)
            cls.parts[name] = mesh_points_by_name(out)
        cls.p = cls.parts["docking_gate_deep_service_chamber"]

    def test_host_throat_mating_plane_and_depth(self):
        # glTF coords: X, source Z, minus source Y.
        gate = self.parts["docking_tunnel_far_end_gate"]
        self.assertAlmostEqual(min(v[2] for v in gate["throat_left_wall"]), -0.84, places=4)
        entry = self.p["entry_floor"]
        self.assertAlmostEqual(max(v[2] for v in entry), -0.84, places=4)
        self.assertAlmostEqual(max(v[1] for v in entry), -1.005, places=4)
        all_vertices = [v for mesh in self.p.values() for v in mesh]
        self.assertAlmostEqual(max(v[2] for v in all_vertices), -0.84, places=4)
        self.assertAlmostEqual(min(v[2] for v in all_vertices), -6.75, places=4)
        self.assertAlmostEqual(max(v[0] for v in self.p["room_floor"]), 1.47, places=4)

    def test_offset_rear_opening_and_real_recess(self):
        bulkhead = self.p["rear_bulkhead"]
        self.assertTrue(any(abs(v[0] + 0.27) < 1e-4 and
                            abs(v[1] + 0.975) < 1e-4 for v in bulkhead))
        self.assertTrue(any(abs(v[0] - 0.79) < 1e-4 and
                            abs(v[1] - 0.925) < 1e-4 for v in bulkhead))
        self.assertAlmostEqual(max(v[2] for v in self.p["recess_end"]), -6.69, places=4)
        self.assertGreater(6.69 - 5.64, 1.0)

    def test_native_machinery_and_lighting(self):
        for name in ("right_access_face", "right_duct", "right_control_screen",
                     "rear_left_access", "ceiling_cable_red", "right_cylinder"):
            self.assertIn(name, self.p)
        self.assertEqual(sum(k.startswith("deep_vent_louvre_") for k in self.p), 16)
        self.assertEqual(sum(k.startswith("deep_rail_") for k in self.p), 6)
        self.assertEqual(sum(k.startswith("deep_light_cool_") for k in self.p), 2)
        self.assertEqual(sum(k.startswith("deep_light_warm_") for k in self.p), 3)


if __name__ == "__main__":
    unittest.main()
