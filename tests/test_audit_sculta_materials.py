"""Regression tests for the exported material/UV inventory."""
import json
import struct
import shutil
import subprocess
import sys
import tempfile
import unittest
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
SCRIPT = ROOT / "tools" / "audit_sculta_materials.py"


def write_glb(path, materials, primitives, textures=None):
    """Small JSON-only GLB fixture; the audit reads metadata, not vertex data."""
    document = {
        "asset": {"version": "2.0"},
        "materials": materials,
        "meshes": [{"primitives": primitives}],
        "textures": textures or [],
    }
    data = json.dumps(document).encode("utf-8")
    data += b" " * (-len(data) % 4)
    path.write_bytes(
        struct.pack("<4sII", b"glTF", 2, 20 + len(data))
        + struct.pack("<II", len(data), 0x4E4F534A)
        + data
    )


class MaterialAuditTests(unittest.TestCase):
    def run_audit(self, path):
        result = subprocess.run(
            [sys.executable, str(SCRIPT), str(path)],
            check=True, capture_output=True, text=True,
        )
        return json.loads(result.stdout)

    def test_counts_real_slots_uvs_and_primitive_usage(self):
        with tempfile.TemporaryDirectory() as folder:
            path = Path(folder) / "asset.glb"
            write_glb(
                path,
                [{"name": "painted_panel"}, {"name": "spare"}],
                [
                    {"material": 0, "attributes": {"POSITION": 0, "NORMAL": 1}},
                    {"material": 0, "attributes": {
                        "POSITION": 0, "NORMAL": 1, "TEXCOORD_0": 2, "TANGENT": 3
                    }},
                    {"attributes": {"POSITION": 0}},
                ],
            )
            report = self.run_audit(path)
            summary = report["summary"]
            self.assertEqual(summary["asset_count"], 1)
            self.assertEqual(summary["mesh_count"], 1)
            self.assertEqual(summary["primitive_count"], 3)
            self.assertEqual(summary["primitives_with_uv0"], 1)
            self.assertEqual(summary["primitives_with_tangents"], 1)
            self.assertEqual(summary["material_slot_count"], 2)
            self.assertEqual(summary["primitives_without_material"], 1)
            material_slots = report["assets"][0]["materials"]
            self.assertEqual([m["primitive_count"] for m in material_slots], [2, 0])
            self.assertEqual([m["slot_id"] for m in material_slots], ["asset#0", "asset#1"])

    def test_texture_coordinate_override_reports_missing_channel(self):
        with tempfile.TemporaryDirectory() as folder:
            path = Path(folder) / "uv.glb"
            write_glb(
                path,
                [{"name": "painted", "pbrMetallicRoughness": {
                    "baseColorTexture": {"index": 0, "texCoord": 0,
                        "extensions": {"KHR_texture_transform": {"texCoord": 1}}}
                }, "normalTexture": {"index": 1}}],
                [{"material": 0, "attributes": {"POSITION": 0, "TEXCOORD_0": 1}}],
                textures=[{}, {}],
            )
            report = self.run_audit(path)
            self.assertEqual(report["summary"]["textured_material_slot_count"], 1)
            self.assertEqual(report["summary"]["primitives_missing_required_uv"], 1)
            self.assertEqual(
                report["assets"][0]["missing_required_uv"],
                [{"mesh_index": 0, "primitive_index": 0,
                  "material_slot_id": "uv#0", "missing_channels": ["TEXCOORD_1"]}],
            )

    def test_same_name_conflicts_do_not_merge_distinct_slot_ids(self):
        with tempfile.TemporaryDirectory() as folder:
            root = Path(folder)
            write_glb(root / "b.glb", [
                {"name": "same", "pbrMetallicRoughness": {"metallicFactor": 0.2}},
                {"name": "default", "pbrMetallicRoughness": {
                    "baseColorFactor": [1, 1, 1, 1], "roughnessFactor": 1, "metallicFactor": 1
                }},
            ], [])
            write_glb(root / "a.glb", [
                {"name": "same", "pbrMetallicRoughness": {"metallicFactor": 0.8}},
                {"name": "default"},
            ], [])
            report = self.run_audit(root)
            self.assertEqual([a["asset"] for a in report["assets"]], ["a", "b"])
            self.assertEqual(report["summary"]["distinct_material_names"], 2)
            self.assertEqual(report["summary"]["material_slot_count"], 4)
            self.assertEqual(len(report["same_name_conflicts"]), 1)
            conflict = report["same_name_conflicts"][0]
            self.assertEqual(conflict["name"], "same")
            self.assertEqual(conflict["slot_ids"], ["a#0", "b#0"])

    def test_output_file_matches_stdout_and_is_reproducible(self):
        with tempfile.TemporaryDirectory() as folder:
            root = Path(folder)
            write_glb(root / "x.glb", [{"name": "x"}], [])
            output = root / "audit.json"
            subprocess.run([
                sys.executable, str(SCRIPT), str(root), "--output", str(output)
            ], check=True, capture_output=True, text=True)
            data = output.read_bytes()
            result = subprocess.run(
                [sys.executable, str(SCRIPT), str(root)], check=True, capture_output=True
            )
            self.assertEqual(data, result.stdout)

    @unittest.skipUnless(shutil.which("sculta"), "Sculta CLI unavailable")
    def test_native_sculta_unwrap_exports_uv0_and_tangents(self):
        with tempfile.TemporaryDirectory() as folder:
            result_path = Path(folder) / "uv_probe.glb"
            subprocess.run(
                ["sculta", "eval", "--strict", "--scene",
                 "--out", str(result_path), str(ROOT / "tests" / "fixtures" / "uv_probe.sculta")],
                check=True,
                capture_output=True,
                text=True,
            )
            report = self.run_audit(result_path)
            self.assertEqual(report["summary"]["primitive_count"], 2)
            self.assertEqual(report["summary"]["primitives_with_uv0"], 1)
            self.assertEqual(report["summary"]["primitives_with_tangents"], 1)

    def test_rejects_invalid_material_index(self):
        with tempfile.TemporaryDirectory() as folder:
            path = Path(folder) / "invalid.glb"
            write_glb(path, [], [{"material": 4, "attributes": {"POSITION": 0}}])
            result = subprocess.run(
                [sys.executable, str(SCRIPT), str(path)], capture_output=True, text=True
            )
            self.assertNotEqual(result.returncode, 0)
            self.assertIn("invalid material index", result.stderr)


if __name__ == "__main__":
    unittest.main()
