"""Native open-frame tile retains compatible splice and practical proportions."""
import shutil
import subprocess
import tempfile
import unittest
from pathlib import Path

from test_hull_shoulder import mesh_points_by_name

ROOT=Path(__file__).resolve().parents[1]


@unittest.skipUnless(shutil.which("sculta"), "Sculta CLI unavailable")
class DockingLatticeMidsectionTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.work=tempfile.TemporaryDirectory()
        cls.addClassCleanup(cls.work.cleanup)
        out=Path(cls.work.name)/"lattice.glb"
        source=ROOT/"assets/sculta/docking_tunnel_lattice_midsection.sculta"
        subprocess.run(["sculta","eval","--strict","--scene","--out",str(out),str(source)],
                       check=True,capture_output=True,text=True)
        cls.parts=mesh_points_by_name(out)

    def test_splice_planes_and_radius_match_plain_tile(self):
        for name,y in [("lattice_front_splice",.49),("lattice_rear_splice",-.49)]:
            points=self.parts[name]
            self.assertAlmostEqual(max(v[0] for v in points),2.70,places=4)
            self.assertAlmostEqual(min(v[0] for v in points),-2.70,places=4)
            end=max(v[2] for v in points) if y>0 else min(v[2] for v in points)
            self.assertAlmostEqual(end,y,places=4)
        all_points=[v for mesh in self.parts.values() for v in mesh]
        self.assertAlmostEqual(min(v[2] for v in all_points),-.49,places=4)
        self.assertAlmostEqual(max(v[2] for v in all_points),.49,places=4)

    def test_real_recesses_wide_arc_lamps_and_structural_hierarchy(self):
        p=self.parts
        self.assertIn("lattice_pressure_back",p)
        self.assertNotIn("inner_liner",p)
        self.assertEqual(sum(k.startswith("lattice_skin_") for k in p),27)
        self.assertEqual(sum(k.startswith("lattice_web_") and not k.startswith("lattice_web_cap_") for k in p),24)
        self.assertEqual(sum(k.startswith("lattice_arc_housing_") for k in p),9)
        self.assertEqual(sum(k.startswith("lattice_arc_lens_") for k in p),8)
        lens=p["lattice_arc_lens_0"]
        # Circumferential length decisively exceeds radial width.
        self.assertGreater(max(v[1] for v in lens)-min(v[1] for v in lens),.35)
        self.assertLess(max(v[0] for v in lens)-min(v[0] for v in lens),.16)
        self.assertEqual(sum(k.startswith("lattice_diag_") for k in p),9)


if __name__=="__main__":
    unittest.main()
