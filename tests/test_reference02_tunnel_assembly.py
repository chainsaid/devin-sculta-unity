"""Reproducibly compose actual native masters and verify every mesh transform."""
import json
import shutil
import subprocess
import sys
import tempfile
import unittest
from pathlib import Path

from test_hull_shoulder import mesh_points_by_name

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "tools"))
from build_reference02_tunnel import build, RECIPE


def bounds(vertices):
    return (tuple(min(v[i] for v in vertices) for i in range(3)),
            tuple(max(v[i] for v in vertices) for i in range(3)))


@unittest.skipUnless(shutil.which("sculta"), "Sculta CLI unavailable")
class Reference02TunnelAssemblyTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.work = tempfile.TemporaryDirectory()
        cls.addClassCleanup(cls.work.cleanup)
        cls.out = Path(cls.work.name)
        cls.recipe = json.loads(RECIPE.read_text())
        build(cls.out, previews=False)
        cls.scene = mesh_points_by_name(cls.out / "reference02_tunnel.glb")
        cls.masters = {}
        for name in set(m["asset"] for m in cls.recipe["modules"]):
            src = ROOT / "assets" / "sculta" / (name + ".sculta")
            glb = cls.out / (name + ".glb")
            subprocess.run(["sculta", "eval", "--strict", "--scene", "--out",
                            str(glb), str(src)], check=True, capture_output=True, text=True)
            cls.masters[name] = mesh_points_by_name(glb)

    def test_every_source_mesh_is_present_and_translated(self):
        """Catch even a single unplaced text/fixture or duplicated shell."""
        expected_names = set()
        for module in self.recipe["modules"]:
            subset = module.get("subset")
            source = self.masters[module["asset"]]
            for name, points in source.items():
                if (subset and "transfer_" not in name) or name in module.get("omit_parts", []):
                    continue
                target = module["id"] + "__" + name
                expected_names.add(target)
                self.assertIn(target, self.scene)
                actual = self.scene[target]
                self.assertEqual(len(points), len(actual), target)
                for actual_bound, local_bound in zip(bounds(actual), bounds(points)):
                    for i, offset in enumerate((0.,0.,-module["y"])):
                        self.assertAlmostEqual(actual_bound[i], local_bound[i]+offset,
                                               places=4, msg=target)
        extra = set(self.scene) - expected_names
        self.assertEqual(len(extra), 29)
        self.assertTrue(all(k.startswith(("bridge_", "harness_")) for k in extra))
        self.assertEqual(len(expected_names), 2176)
        self.assertNotIn("mouth__damage_hanging_black_cable", self.scene)
        self.assertNotIn("mouth__damage_hanging_red_cable", self.scene)

    def test_module_splices_and_gate_alignment(self):
        # glTF coordinates: X, source Z, -source Y.
        limits = [
            ("lattice_01__lattice_front_splice", "lattice_01__lattice_rear_splice", 0.0, 0.98),
            ("peeled__peeled_front_splice", "peeled__peeled_rear_splice", 0.98, 2.94),
            ("lattice_04__lattice_front_splice", "lattice_04__lattice_rear_splice", 2.94, 3.92),
            ("bay__bay_front_splice", "bay__bay_rear_splice", 3.92, 5.88),
            ("lattice_07__lattice_front_splice", "lattice_07__lattice_rear_splice", 5.88, 6.86),
            ("plain_08__front_splice_frame", "plain_08__rear_splice_frame", 6.86, 7.84),
            ("plain_09__front_splice_frame", "plain_09__rear_splice_frame", 7.84, 8.82),
        ]
        for front, rear, y0, y1 in limits:
            self.assertAlmostEqual(bounds(self.scene[front])[1][2], -y0, places=4)
            self.assertAlmostEqual(bounds(self.scene[rear])[0][2], -y1, places=4)
        self.assertAlmostEqual(bounds(self.scene["mouth__rear_interface_flange"])[0][2],
                               0.0, places=4)
        self.assertAlmostEqual(bounds(self.scene["gate__far_interface_ring"])[1][2],
                               -8.82, places=4)
        self.assertAlmostEqual(bounds(self.scene["gate__throat_left_wall"])[0][2],
                               -9.83, places=4)
        self.assertAlmostEqual(bounds(self.scene["chamber__entry_floor"])[1][2],
                               -9.83, places=4)

    def test_deck_continuity_and_bridge(self):
        for name in ["latticedeck_01__mid_transfer_deck_guide_rail_0",
                     "latticedeck_04__mid_transfer_deck_guide_rail_0",
                     "latticedeck_07__mid_transfer_deck_guide_rail_0",
                     "peeled__peel_deck_rail_0", "baydeck_05__mid_transfer_deck_guide_rail_0",
                     "baydeck_06__mid_transfer_deck_guide_rail_0", "plain_09__mid_transfer_deck_guide_rail_0"]:
            self.assertAlmostEqual(bounds(self.scene[name])[1][1], -0.773, places=4)
        lo, hi = bounds(self.scene["bridge_deck"])
        self.assertLess(lo[2], -10.04)
        self.assertGreater(hi[2], -8.79)
        self.assertLess(lo[1], -0.96)
        self.assertGreater(hi[1], -0.86)


if __name__ == "__main__":
    unittest.main()
