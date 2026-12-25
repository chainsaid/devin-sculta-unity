"""Native geometric checks for the GF-731 curved shoulder module."""
import math
import shutil
import subprocess
import sys
import tempfile
import unittest
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "tools"))
from inspect_sculta_glb import read_glb, mat_identity, mat_mul, trs_matrix, accessor_floats, transform_point


def mesh_points_by_name(path):
    gltf, binary = read_glb(path)
    result = {}
    nodes = gltf["nodes"]
    meshes = gltf["meshes"]

    def walk(index, parent):
        node = nodes[index]
        matrix = mat_mul(parent, trs_matrix(node))
        if "mesh" in node:
            points = result.setdefault(node.get("name", str(index)), [])
            for primitive in meshes[node["mesh"]]["primitives"]:
                accessor_index = primitive["attributes"]["POSITION"]
                points.extend(transform_point(matrix, v)
                              for v in accessor_floats(gltf, binary, accessor_index))
        for child in node.get("children", []):
            walk(child, matrix)

    scene = gltf["scenes"][gltf.get("scene", 0)]
    for index in scene["nodes"]:
        walk(index, mat_identity())
    return result


@unittest.skipUnless(shutil.which("sculta"), "Sculta CLI unavailable")
class HullShoulderTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.work = tempfile.TemporaryDirectory()
        cls.addClassCleanup(cls.work.cleanup)
        cls.points = {}
        for name in ("gf731_hull_service_wall", "gf731_hull_shoulder_module"):
            model = ROOT / "assets" / "sculta" / (name + ".sculta")
            path = Path(cls.work.name) / (name + ".glb")
            subprocess.run(["sculta", "eval", "--strict", "--scene",
                            "--out", str(path), str(model)],
                           check=True, capture_output=True, text=True)
            cls.points[name] = mesh_points_by_name(path)

    def test_curved_shell_matches_the_existing_wall_edge(self):
        shell = self.points["gf731_hull_shoulder_module"]["shoulder_pressure_shell"]
        # glTF coordinates are X, Z-up vertical, -source Y.
        self.assertAlmostEqual(min(p[0] for p in shell), 0.0, places=5)
        self.assertAlmostEqual(min(p[1] for p in shell), -2.2, places=5)
        self.assertAlmostEqual(max(p[1] for p in shell), 2.2, places=5)
        radii = [math.hypot(p[0], 8.0+p[2]) for p in shell]
        self.assertAlmostEqual(min(radii), 7.92, places=4)
        self.assertAlmostEqual(max(radii), 8.08, places=4)
        self.assertAlmostEqual(max(p[0] for p in shell), 8.08*math.sin(math.radians(20)), places=4)
        # The previous side rib terminates at X=3.68, so the new zero plane
        # has a flush geometric mating location without changing the old wall.
        old = self.points["gf731_hull_service_wall"]["wall_right_end_rib"]
        self.assertAlmostEqual(max(p[0] for p in old), 3.68, places=4)
        self.assertAlmostEqual(min(p[1] for p in old), -2.2, places=4)
        self.assertAlmostEqual(max(p[1] for p in old), 2.2, places=4)

    def test_identity_band_and_service_recess_are_independent_geometry(self):
        points = self.points["gf731_hull_shoulder_module"]
        band = [p for name, vertices in points.items()
                if name.startswith("shoulder_identity_band_") for p in vertices]
        self.assertTrue(band)
        self.assertAlmostEqual(min(p[1] for p in band), -0.06, places=4)
        self.assertAlmostEqual(max(p[1] for p in band), 0.62, places=4)
        self.assertIn("shoulder_vent_bezel", points)
        self.assertIn("shoulder_vent_backing", points)
        self.assertGreaterEqual(sum(name.startswith("shoulder_louvre") for name in points), 4)
        self.assertTrue(any(name.startswith("shoulder_fastener") for name in points))


if __name__ == "__main__":
    unittest.main()
