"""Check exported finger edges against the ideal X-axis grip cylinders, in mm."""
import math
import struct
import sys
from pathlib import Path

from inspect_sculta_glb import (
    accessor_floats, mat_identity, mat_mul, read_glb, transform_point, trs_matrix,
)


def edge_radius(a, b):
    dy, dz = b[0] - a[0], b[1] - a[1]
    length2 = dy * dy + dz * dz
    t = min(1, max(0, -(a[0] * dy + a[1] * dz) / length2)) if length2 else 0
    return math.hypot(a[0] + t * dy, a[1] + t * dz)


def measure(path, center_z, radius):
    gltf, binary = read_glb(path)
    gaps = {}

    def walk(index, parent):
        node = gltf["nodes"][index]
        world = mat_mul(parent, trs_matrix(node))
        for child in node.get("children", []):
            walk(child, world)
        name = node.get("name", "")
        if "mesh" not in node or not name.startswith(("index_", "middle_", "ring_", "pinky_", "thumb_")):
            return
        for prim in gltf["meshes"][node["mesh"]]["primitives"]:
            verts = accessor_floats(gltf, binary, prim["attributes"]["POSITION"])
            points = []
            for v in verts:
                _, y, z = transform_point(world, v)
                points.append((1000 * y + 26, 1000 * z - center_z))
            acc = gltf["accessors"][prim["indices"]]
            view = gltf["bufferViews"][acc["bufferView"]]
            start = view.get("byteOffset", 0) + acc.get("byteOffset", 0)
            fmt = {5121: "B", 5123: "H", 5125: "I"}[acc["componentType"]]
            indices = struct.unpack_from(f"<{acc['count']}{fmt}", binary, start)
            for i in range(0, len(indices), 3):
                a, b, c = (points[j] for j in indices[i:i + 3])
                gap = min(edge_radius(a, b), edge_radius(b, c), edge_radius(c, a)) - radius
                gaps[name] = min(gaps.get(name, math.inf), gap)

    for root in gltf["scenes"][gltf.get("scene", 0)]["nodes"]:
        walk(root, mat_identity())
    return gaps


def check(folder):
    ok = True
    for side, z, radius in (("left", 140, 21), ("right", 142, 19)):
        gaps = measure(folder / f"eva_gloved_hand_{side}.glb", z, radius)
        for digit in ("thumb", "index", "middle", "ring", "pinky"):
            gap = gaps[f"{digit}_distal_cap"]
            extended = side == "right" and digit == "index"
            print(f"{side} {digit} tip {gap:+.2f} mm" + (" (extended)" if extended else ""))
            ok &= gap > 0 if extended else abs(gap) <= 0.5
        # A small overlap represents compressed rubber on a static grip.
        worst = min(gaps, key=gaps.get)
        print(f"{side} minimum {worst} {gaps[worst]:+.2f} mm")
        ok &= gaps[worst] >= -1.0
    return ok


if __name__ == "__main__":
    folder = Path(sys.argv[1]) if len(sys.argv) > 1 else Path(__file__).resolve().parents[1] / "build/sculta"
    sys.exit(0 if check(folder) else 1)
