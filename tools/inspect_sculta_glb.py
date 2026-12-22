#!/usr/bin/env python3
"""Inspect Sculta-exported glTF binary scene structure without external dependencies."""

import json
import math
import struct
import sys
from pathlib import Path

COMPONENT_SIZE = {
    5120: 1,
    5121: 1,
    5122: 2,
    5123: 2,
    5125: 4,
    5126: 4,
}
TYPE_COUNT = {
    "SCALAR": 1,
    "VEC2": 2,
    "VEC3": 3,
    "VEC4": 4,
    "MAT4": 16,
}


def read_glb(path):
    data = path.read_bytes()
    if data[:4] != b"glTF":
        raise ValueError(f"{path}: not a glTF binary")
    json_chunk = None
    bin_chunk = b""
    offset = 12
    while offset < len(data):
        length, chunk_type = struct.unpack_from("<II", data, offset)
        offset += 8
        chunk = data[offset:offset + length]
        offset += length
        if chunk_type == 0x4E4F534A:
            json_chunk = json.loads(chunk.decode("utf-8"))
        elif chunk_type == 0x004E4942:
            bin_chunk = chunk
    if json_chunk is None:
        raise ValueError(f"{path}: missing JSON chunk")
    return json_chunk, bin_chunk


def mat_identity():
    return [[1.0, 0.0, 0.0, 0.0], [0.0, 1.0, 0.0, 0.0], [0.0, 0.0, 1.0, 0.0], [0.0, 0.0, 0.0, 1.0]]


def mat_mul(a, b):
    return [[sum(a[r][k] * b[k][c] for k in range(4)) for c in range(4)] for r in range(4)]


def mat_from_gltf(values):
    return [[values[col * 4 + row] for col in range(4)] for row in range(4)]


def quat_matrix(q):
    x, y, z, w = q
    xx, yy, zz = x * x, y * y, z * z
    xy, xz, yz = x * y, x * z, y * z
    wx, wy, wz = w * x, w * y, w * z
    return [
        [1 - 2 * (yy + zz), 2 * (xy - wz), 2 * (xz + wy)],
        [2 * (xy + wz), 1 - 2 * (xx + zz), 2 * (yz - wx)],
        [2 * (xz - wy), 2 * (yz + wx), 1 - 2 * (xx + yy)],
    ]


def trs_matrix(node):
    if "matrix" in node:
        return mat_from_gltf(node["matrix"])
    t = node.get("translation", [0.0, 0.0, 0.0])
    q = node.get("rotation", [0.0, 0.0, 0.0, 1.0])
    s = node.get("scale", [1.0, 1.0, 1.0])
    r = quat_matrix(q)
    return [
        [r[0][0] * s[0], r[0][1] * s[1], r[0][2] * s[2], t[0]],
        [r[1][0] * s[0], r[1][1] * s[1], r[1][2] * s[2], t[1]],
        [r[2][0] * s[0], r[2][1] * s[1], r[2][2] * s[2], t[2]],
        [0.0, 0.0, 0.0, 1.0],
    ]


def transform_point(m, p):
    return (
        m[0][0] * p[0] + m[0][1] * p[1] + m[0][2] * p[2] + m[0][3],
        m[1][0] * p[0] + m[1][1] * p[1] + m[1][2] * p[2] + m[1][3],
        m[2][0] * p[0] + m[2][1] * p[1] + m[2][2] * p[2] + m[2][3],
    )


def accessor_floats(gltf, binary, accessor_index):
    accessor = gltf["accessors"][accessor_index]
    view = gltf["bufferViews"][accessor["bufferView"]]
    component_type = accessor["componentType"]
    if component_type != 5126 or accessor["type"] != "VEC3":
        return []
    count = accessor["count"]
    stride = view.get("byteStride", 12)
    base = view.get("byteOffset", 0) + accessor.get("byteOffset", 0)
    out = []
    for i in range(count):
        out.append(struct.unpack_from("<fff", binary, base + i * stride))
    return out


def inspect(path):
    gltf, binary = read_glb(path)
    nodes = gltf.get("nodes", [])
    meshes = gltf.get("meshes", [])
    materials = gltf.get("materials", [])
    material_names = [m.get("name", f"material_{i}") for i, m in enumerate(materials)]
    duplicates = sorted({n for n in material_names if material_names.count(n) > 1})
    scene_index = gltf.get("scene", 0)
    roots = gltf.get("scenes", [{}])[scene_index].get("nodes", [])
    mesh_nodes = 0
    primitive_nodes = 0
    minp = [math.inf, math.inf, math.inf]
    maxp = [-math.inf, -math.inf, -math.inf]

    def walk(node_index, parent):
        nonlocal mesh_nodes, primitive_nodes, minp, maxp
        node = nodes[node_index]
        world = mat_mul(parent, trs_matrix(node))
        if "mesh" in node:
            mesh_nodes += 1
            for primitive in meshes[node["mesh"]].get("primitives", []):
                primitive_nodes += 1
                pos_index = primitive.get("attributes", {}).get("POSITION")
                if pos_index is not None:
                    for local in accessor_floats(gltf, binary, pos_index):
                        p = transform_point(world, local)
                        for axis in range(3):
                            minp[axis] = min(minp[axis], p[axis])
                            maxp[axis] = max(maxp[axis], p[axis])
        for child in node.get("children", []):
            walk(child, world)

    for root in roots:
        walk(root, mat_identity())

    size = [maxp[i] - minp[i] for i in range(3)] if mesh_nodes else [0.0, 0.0, 0.0]
    return {
        "path": str(path),
        "nodes": len(nodes),
        "mesh_nodes": mesh_nodes,
        "mesh_definitions": len(meshes),
        "primitive_nodes": primitive_nodes,
        "materials": len(materials),
        "duplicate_materials": duplicates,
        "bbox_min": minp if mesh_nodes else None,
        "bbox_max": maxp if mesh_nodes else None,
        "size": size,
    }


def main(argv):
    if len(argv) < 2:
        print("usage: inspect_sculta_glb.py file.glb [file.glb ...]", file=sys.stderr)
        return 2
    status = 0
    for name in argv[1:]:
        try:
            info = inspect(Path(name))
        except Exception as exc:
            print(f"{name}: ERROR {exc}")
            status = 1
            continue
        size = " × ".join(f"{v:.3f}" for v in info["size"])
        print(
            f"{Path(name).name}: nodes={info['nodes']} mesh_nodes={info['mesh_nodes']} "
            f"meshes={info['mesh_definitions']} primitives={info['primitive_nodes']} "
            f"materials={info['materials']} gltf_size_xyz={size} m"
        )
        if info["duplicate_materials"]:
            print("  duplicate materials: " + ", ".join(info["duplicate_materials"]))
            status = 1
        else:
            print("  duplicate materials: none")
    return status


if __name__ == "__main__":
    raise SystemExit(main(sys.argv))
