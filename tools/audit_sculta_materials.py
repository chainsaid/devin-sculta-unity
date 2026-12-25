#!/usr/bin/env python3
"""Inventory material slots and UV/texture readiness of exported Sculta GLBs.

This is a metadata audit, not a geometry validator or a Unity material importer.
Material slots retain their local indices: identical names need not mean
identical materials.
"""

import argparse
from collections import defaultdict
import json
from pathlib import Path

from inspect_sculta_glb import read_glb


COUNT_KEYS = (
    "mesh_count",
    "primitive_count",
    "primitives_with_uv0",
    "primitives_with_tangents",
    "primitives_without_material",
    "primitives_missing_required_uv",
    "material_slot_count",
    "textured_material_slot_count",
    "texture_count",
    "image_count",
)


def material_factors(material):
    """Normalize glTF core PBR defaults for factor comparison."""
    pbr = material.get("pbrMetallicRoughness", {})
    return {
        "base_color": [float(v) for v in pbr.get("baseColorFactor", [1, 1, 1, 1])],
        "metallic": float(pbr.get("metallicFactor", 1)),
        "roughness": float(pbr.get("roughnessFactor", 1)),
        "emissive": [float(v) for v in material.get("emissiveFactor", [0, 0, 0])],
        "alpha_mode": material.get("alphaMode", "OPAQUE"),
        "alpha_cutoff": float(material.get("alphaCutoff", 0.5)),
        "double_sided": bool(material.get("doubleSided", False)),
    }


def texture_bindings(material):
    """Return declared core glTF texture references and effective UV channels."""
    pbr = material.get("pbrMetallicRoughness", {})
    bindings = {
        "base_color": pbr.get("baseColorTexture"),
        "metallic_roughness": pbr.get("metallicRoughnessTexture"),
        "normal": material.get("normalTexture"),
        "occlusion": material.get("occlusionTexture"),
        "emissive": material.get("emissiveTexture"),
    }
    result = {}
    for role, info in bindings.items():
        if info is None:
            continue
        transform = info.get("extensions", {}).get("KHR_texture_transform", {})
        uv_index = transform.get("texCoord", info.get("texCoord", 0))
        result[role] = {
            "texture_index": info["index"],
            "uv_channel": f"TEXCOORD_{uv_index}",
        }
    return result


def audit_asset(path):
    gltf, _ = read_glb(path)
    asset = path.stem
    material_slots = []
    meshes = gltf.get("meshes", [])
    texture_count = len(gltf.get("textures", []))

    for index, material in enumerate(gltf.get("materials", [])):
        bindings = texture_bindings(material)
        if any(
            not isinstance(binding["texture_index"], int)
            or not 0 <= binding["texture_index"] < texture_count
            for binding in bindings.values()
        ):
            raise ValueError(f"{path.name}: invalid texture index in material {index}")
        material_slots.append({
            "slot_id": f"{asset}#{index}",
            "index": index,
            "name": material.get("name"),
            "factors": material_factors(material),
            "textures": bindings,
            "extensions": sorted(material.get("extensions", {})),
            "primitive_count": 0,
        })

    counts = dict.fromkeys(COUNT_KEYS, 0)
    counts.update(
        mesh_count=len(meshes),
        material_slot_count=len(material_slots),
        textured_material_slot_count=sum(bool(s["textures"]) for s in material_slots),
        texture_count=texture_count,
        image_count=len(gltf.get("images", [])),
    )
    missing_required_uv = []
    for mesh_index, mesh in enumerate(meshes):
        for primitive_index, primitive in enumerate(mesh["primitives"]):
            attributes = primitive["attributes"]
            counts["primitive_count"] += 1
            counts["primitives_with_uv0"] += "TEXCOORD_0" in attributes
            counts["primitives_with_tangents"] += "TANGENT" in attributes
            if "material" not in primitive:
                counts["primitives_without_material"] += 1
                continue
            material_index = primitive["material"]
            if not isinstance(material_index, int) or not 0 <= material_index < len(material_slots):
                raise ValueError(
                    f"{path.name}: invalid material index {material_index} "
                    f"at mesh {mesh_index}, primitive {primitive_index}"
                )
            slot = material_slots[material_index]
            slot["primitive_count"] += 1
            required = {binding["uv_channel"] for binding in slot["textures"].values()}
            missing = sorted(required - attributes.keys())
            if missing:
                missing_required_uv.append({
                    "mesh_index": mesh_index,
                    "primitive_index": primitive_index,
                    "material_slot_id": slot["slot_id"],
                    "missing_channels": missing,
                })

    counts["primitives_missing_required_uv"] = len(missing_required_uv)
    return {
        "asset": asset,
        "generator": gltf.get("asset", {}).get("generator"),
        "counts": counts,
        "materials": material_slots,
        "missing_required_uv": missing_required_uv,
    }


def audit_paths(paths):
    assets = [audit_asset(path) for path in paths]
    named_slots = defaultdict(list)
    for asset in assets:
        for slot in asset["materials"]:
            if slot["name"]:
                named_slots[slot["name"]].append(slot)

    # A shared name is useful for review, but never sufficient for deduplication.
    # Texture indices are local to an asset and do not identify equivalent images;
    # compare normalized core PBR factors only in this conflict report.
    conflicts = []
    for name, slots in sorted(named_slots.items()):
        distinct_factors = {
            json.dumps(s["factors"], sort_keys=True) for s in slots
        }
        if len(distinct_factors) > 1:
            conflicts.append({
                "name": name,
                "slot_ids": [s["slot_id"] for s in slots],
                "distinct_factor_count": len(distinct_factors),
            })

    summary = {key: sum(asset["counts"][key] for asset in assets) for key in COUNT_KEYS}
    summary.update(
        asset_count=len(assets),
        distinct_material_names=len(named_slots),
        same_name_conflict_count=len(conflicts),
    )
    return {
        "schema_version": 1,
        "summary": summary,
        "assets": assets,
        "same_name_conflicts": conflicts,
    }


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("input", type=Path, help="a GLB or a directory of GLB files")
    parser.add_argument("--output", type=Path, help="write JSON here instead of stdout")
    args = parser.parse_args()
    paths = (
        sorted(args.input.glob("*.glb")) if args.input.is_dir()
        else [args.input] if args.input.is_file() and args.input.suffix.lower() == ".glb"
        else []
    )
    if not paths:
        parser.error(f"no GLB files found at {args.input}")
    try:
        report = audit_paths(paths)
        data = json.dumps(report, indent=2, ensure_ascii=False, allow_nan=False) + "\n"
        if args.output:
            args.output.write_text(data, encoding="utf-8")
        else:
            print(data, end="")
    except (KeyError, TypeError, ValueError, OSError) as error:
        parser.exit(1, f"error: {error}\n")


if __name__ == "__main__":
    main()
