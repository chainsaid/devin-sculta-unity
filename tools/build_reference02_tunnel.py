"""Compose native Sculta scripts without copying or modifying the masters.

The checked-in JSON is a placement recipe. A source-level namespace pass
preserves all individual solid geometry, material assignments and mesh
instances; a small assembly-local bridge adds only the missing transition.
The final Sculta file and outputs are generated under build/ on demand.
"""
from __future__ import annotations

import argparse
import json
import re
import subprocess
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
ASSETS = ROOT / "assets/sculta"
RECIPE = ROOT / "assets/assembly/reference02_tunnel.json"
DEFAULT_OUT = ROOT / "build/reference02_tunnel"

ASSIGN = re.compile(r"^([A-Za-z_]\w*)\s*=(?!=)\s*(.*)$", re.S)
FUNCTION = re.compile(r"^def\s+([A-Za-z_]\w*)\(")
TOKENS = re.compile(r'(?:"(?:[^"\\]|\\.)*"|\#.*$|[A-Za-z_]\w*)', re.M)
INSTANCE = re.compile(r"^([A-Za-z_]\w*)\s*=\s*inst\(")
# All current named solid assignments begin with one of these native calls.
SOLID_START = re.compile(r"^(?:box|cyl|cone|sphere|pipe|torus|tube|sheet|union|intersect|cut|lathe|extrude|sweep|hull|far_ring_panel|text3d|ring_panel|arc_strip|torn_ring_sheet|radial_beam|face_beacon|skin|arc_lamp)\s*\(")


def statements(text: str) -> list[str]:
    """Split statements, preserving indented pipelines and list bodies."""
    result: list[str] = []
    for line in text.splitlines():
        if not line.strip() or line.lstrip().startswith("#"):
            continue
        if not line[0].isspace() and not line.startswith(("]", ")", "}")):
            result.append(line)
        elif result:
            result[-1] += "\n" + line
        else:
            raise ValueError(f"Unexpected leading continuation: {line}")
    return result


def place_instance(statement: str, y: float) -> str:
    """Translate explicit Sculta inst at= list without altering its prototype."""
    match = re.search(r"\bat\s*=\s*", statement)
    if not match:
        raise ValueError(f"Instance has no explicit at=: {statement}")
    start = match.end()
    depth = 0
    quoted = escaped = False
    for end in range(start, len(statement)):
        char = statement[end]
        if quoted:
            if escaped:
                escaped = False
            elif char == "\\":
                escaped = True
            elif char == '"':
                quoted = False
            continue
        if char == '"':
            quoted = True
        elif char in "([{":
            depth += 1
        elif char in ")]}":
            if depth == 0:
                break
            depth -= 1
        elif char == "," and depth == 0:
            break
    else:
        raise ValueError("Unterminated inst at= expression")
    raw = statement[start:end]
    return statement[:start] + f"[(px,py+({y:.6f}),pz) for (px,py,pz) in ({raw})]" + statement[end:]


def module_source(module: dict) -> str:
    prefix, y = module["id"], float(module["y"])
    if not re.fullmatch(r"[a-z][a-z0-9_]*", prefix):
        raise ValueError(f"Invalid module id: {prefix}")
    source = ASSETS / (module["asset"] + ".sculta")
    code = statements(source.read_text())
    omitted = set(module.get("omit_parts", []))
    if omitted:
        present = {m[1] for line in code if (m := ASSIGN.match(line))}
        if not omitted <= present:
            raise ValueError(f"Unknown excluded parts in {prefix}: {omitted-present}")
        code = [line for line in code if not ((m := ASSIGN.match(line)) and m[1] in omitted)]
    if module.get("subset") == "transfer_deck":
        # Include original scalar/material definitions plus exact original
        # phase-3 deck parts, omitting all shell, liner, floor and wall geometry.
        index = next(i for i, line in enumerate(code) if line.startswith("transfer_deck_left_plate"))
        code = [line for line in code[:index]
                if (m := ASSIGN.match(line)) and
                not SOLID_START.match(m[2]) and not INSTANCE.match(line)
                and not m[1].startswith("_") and " | " not in line] + code[index:]
    elif module.get("subset") is not None:
        raise ValueError(f"Unknown subset: {module['subset']}")
    bindings = {}
    solids = []
    for statement in code:
        m = ASSIGN.match(statement)
        if m:
            original = m[1]
            # Preserve Sculta's helper hiding convention.
            renamed = ("_" if original.startswith("_") else "") + prefix + "__" + original.lstrip("_")
            bindings[original] = renamed
            if not original.startswith("_") and SOLID_START.match(m[2]):
                solids.append(renamed)
        elif (m := FUNCTION.match(statement)):
            bindings[m[1]] = prefix + "__" + m[1]
    out = [f"# ---- {prefix} / {module['asset']} / Y={y:.6f} ----"]
    for statement in code:
        if statement.startswith(("units(", "section(", "clearance(")):
            # Native source masters are separately strictly evaluated. Their
            # local diagnostics refer to local cut planes, not this assembly.
            continue
        instance = INSTANCE.match(statement)
        renamed = TOKENS.sub(lambda m: bindings.get(m[0], m[0]), statement)
        # Disambiguate every group and instance name; material names remain stable.
        renamed = re.sub(r'\bgroup(\(|=)"([^"]+)"',
                         lambda m: f'group{m[1]}"reference02/{prefix}/{m[2]}"', renamed)
        renamed = re.sub(r'\bname="([^"]+)"', lambda m: f'name="{prefix}__{m[1]}"', renamed)
        if instance:
            renamed = place_instance(renamed, y)
        out.append(renamed)
    # Translate final named solids only after resolving all local dependencies.
    # Instances were placed directly; their prototype geometry is unchanged.
    out += [f"{name} = {name} | move(0,{y:.6f},0)" for name in solids]
    return "\n".join(out)


def build(out: Path, previews: bool = True) -> Path:
    recipe = json.loads(RECIPE.read_text())
    ids = [module["id"] for module in recipe["modules"]]
    if len(set(ids)) != len(ids):
        raise ValueError("Duplicate module ids")
    out.mkdir(parents=True, exist_ok=True)
    script = out / "reference02_tunnel.sculta"
    pieces = ['units("m")'] + [module_source(module) for module in recipe["modules"]]
    for adapter in recipe.get("local_adapters", [recipe.get("local_adapter")]):
        if adapter:
            pieces.append((RECIPE.parent / adapter).read_text())
    script.write_text("\n\n".join(pieces) + "\n")
    with (out / "reference02_tunnel.log").open("w") as log:
        subprocess.run(["sculta", "eval", "--strict", "--scene", "--out",
                        str(out / "reference02_tunnel.glb"), str(script)],
                       stdout=log, stderr=subprocess.STDOUT, check=True)
    if previews:
        for name, camera in recipe["cameras"].items():
            path = out / f"{name}_camera.json"
            path.write_text(json.dumps(camera, indent=2) + "\n")
            with (out / f"{name}_render.log").open("w") as log:
                subprocess.run(["sculta", "render", "--strict", "--scene", "--camera",
                                str(path), "--out", str(out / f"{name}.png"), str(script)],
                               stdout=log, stderr=subprocess.STDOUT, check=True)
    return script


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--out", type=Path, default=DEFAULT_OUT)
    parser.add_argument("--no-previews", action="store_true")
    args = parser.parse_args()
    print(build(args.out.resolve(), not args.no_previews))


if __name__ == "__main__":
    main()
