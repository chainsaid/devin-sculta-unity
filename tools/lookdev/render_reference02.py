"""CPU ray-traced material/lighting review of the already exported Sculta GLB.

Run the native assembly builder first. This only renders the existing mesh
(including all instance transforms, normals and material assignments).
Needs NumPy, Pillow, SciPy, g++ and the Embree 4 shared library.
"""
from __future__ import annotations

import argparse
import ctypes as C
import json
import subprocess
import sys
from pathlib import Path
from time import monotonic

import numpy as np
from PIL import Image
from scipy.ndimage import gaussian_filter

ROOT = Path(__file__).resolve().parents[2]
sys.path.insert(0, str(ROOT / "tools"))
from inspect_sculta_glb import read_glb, trs_matrix

ASSEMBLY = ROOT / "build/reference02_tunnel"
SRC = ROOT / "assets/assembly"
SETTINGS = SRC / "reference02_lookdev.json"
HERE = Path(__file__).resolve().parent


def normalize(a):
    return a / np.maximum(np.linalg.norm(a, axis=-1, keepdims=True), 1e-10)


def source_point(x):
    return np.asarray([x[0], x[2], -x[1]], dtype=np.float32)


def load_accessor(gltf, buffer, i):
    a = gltf["accessors"][i]
    v = gltf["bufferViews"][a["bufferView"]]
    dtype = {5121: np.uint8, 5123: np.uint16, 5125: np.uint32, 5126: np.float32}[a["componentType"]]
    n = {"SCALAR": 1, "VEC2": 2, "VEC3": 3, "VEC4": 4}[a["type"]]
    stride = v.get("byteStride", n * np.dtype(dtype).itemsize)
    offset = v.get("byteOffset", 0) + a.get("byteOffset", 0)
    return np.ndarray((a["count"], n), dtype=dtype, buffer=buffer,
                      offset=offset, strides=(stride, np.dtype(dtype).itemsize)).copy()


# Explicit semantic groups for this assembly's painted pressure/skin panels
# and exposed hoop/stringer steel. This separates aged coatings from raw metal
# without accidentally changing rubber, fixtures or adjacent floor surfaces.
RADIAL_PAINT = frozenset({
    "lattice_pressure_ivory", "lattice_skin_ivory", "lattice_skin_gray",
    "lattice_skin_patch", "lattice_service_plate", "mid_shell_ivory",
    "peel_inner_liner_worn", "bay_inner_liner_worn",
    "bay_pressure_shell_ivory", "mouth_outer_rim_ivory",
    "mouth_outer_bumper_ivory", "mouth_service_cover_ivory",
    "context_worn_ivory", "context_worn_gray",
})
RADIAL_STEEL = frozenset({
    "cage_steel_worn", "cage_steel_oxidized", "cage_steel_dark_mount",
    "lattice_hoop_steel", "lattice_middle_hoop", "lattice_splice_steel",
    "lattice_web_steel", "lattice_cross_stay", "lattice_gusset_steel",
    "lattice_wear_cap", "mid_inner_rib_steel", "mid_stringer_steel",
    "mid_outer_stiffener_steel", "peel_rib_worn", "peel_stringer_steel",
    "peel_splice_darksteel", "mouth_backing_worn_steel",
    "mouth_front_lip_dark", "mouth_inner_wiper_steel",
    "band_trim_worn_metal", "band_edge_aged_metal",
    "context_recess_dark", "context_frame_steel",
})


def material_table(materials):
    rows = []
    for m in materials:
        p = m.get("pbrMetallicRoughness", {})
        name = m.get("name", "")
        color = p.get("baseColorFactor", [1, 1, 1, 1])[:3]
        emission = np.asarray(m.get("emissiveFactor", [0, 0, 0]), dtype=float)
        emission *= m.get("extensions", {}).get("KHR_materials_emissive_strength", {}).get("emissiveStrength", 1.0)
        wear = 0.78
        if name.startswith("band_armor_ochre"):
            wear = 1.6 # localized chipping/metal exposure profile
        elif name in ("peel_liner_leaf_ivory", "peel_secondary_leaf_aged"):
            wear = 2.7 # torn pale cladding with localized elongated corrosion
        elif name in RADIAL_PAINT:
            wear = 3.2 # chipped coated panel
        elif name in RADIAL_STEEL:
            wear = 3.6 # worn unpainted structural frame
        elif name.startswith(("walk_plate_", "walk_threshold_")):
            wear = 2.0 # directionally worn transfer-deck steel
        elif "rubber" in name or "cable" in name:
            wear = 0.25
        elif any(x in name for x in ("light", "lens", "screen", "emissive")):
            wear = 0.07
        elif any(x in name for x in ("ivory", "panel", "liner", "paint", "cladding")):
            wear = 1.0
        rows.append([*color, *emission, p.get("metallicFactor", 0),
                     p.get("roughnessFactor", .55), wear])
    return np.asarray(rows, dtype=np.float32)


# Scene-local single front opening: remove the divided-glazing midpoint
# frame and its two split-pane seals only from the opaque cinematic preview.
CINEMATIC_OMIT_NODES = frozenset(("canopy_front_mid_crossbeam",
                                "canopy_front_lower_seal", "canopy_front_upper_seal"))


def flatten(glb, settings, *, cockpit_preview=False):
    g, b = read_glb(glb)
    materials = material_table(g["materials"])
    vertices, normals, indices, matids, lights = [], [], [], [], []
    nverts = 0
    powers = settings["fixture_power"]

    def walk(k, parent):
        nonlocal nverts
        node = g["nodes"][k]
        if cockpit_preview and node.get("name") in CINEMATIC_OMIT_NODES:
            return
        world = parent @ np.asarray(trs_matrix(node), dtype=np.float64)
        if "mesh" in node:
            for p in g["meshes"][node["mesh"]]["primitives"]:
                if p.get("mode", 4) != 4:
                    raise ValueError("Only the Sculta GLB triangle geometry is supported")
                if cockpit_preview and g["materials"][p["material"]].get("name", "").startswith(("canopy_glass", "canopy_roof_glass", "hud_")):
                    continue
                xyz = load_accessor(g, b, p["attributes"]["POSITION"]) @ world[:3, :3].T + world[:3, 3]
                n = load_accessor(g, b, p["attributes"]["NORMAL"]) @ np.linalg.inv(world[:3,:3])
                tri = load_accessor(g, b, p["indices"]).reshape(-1,3)
                if np.linalg.det(world[:3,:3]) < 0:
                    tri = tri[:,[0,2,1]]
                mi = p["material"]
                vertices.append(xyz.astype(np.float32))
                normals.append(normalize(n).astype(np.float32))
                indices.append(tri.astype(np.uint32) + nverts)
                matids.append(np.full(len(tri), mi, dtype=np.uint32))
                nverts += len(xyz)
                m = materials[mi]
                if np.max(m[3:6]) <= 0:
                    continue
                matname = g["materials"][mi].get("name","")
                center = xyz.mean(axis=0)
                # Offset toward the passage/outward from the actual emitter surface.
                if matname.startswith("deep_"):
                    inward = np.asarray([0,-1,0],float) if center[1] > .6 else np.asarray([0,0,1],float)
                    power, rr, reach = powers["chamber"], .08, 2.8
                elif matname.startswith("endframe"):
                    # New fixtures face the approach from inside real side
                    # pockets and upper shelf, rather than radial wall lights.
                    inward = np.asarray([0,0,1],float)
                    power, rr, reach = powers["gate"]*.75, .035, 1.45
                elif matname.startswith("far_gate"):
                    inward = np.asarray([0,0,1],float)
                    power, rr, reach = powers["gate"], .04, 1.8
                elif "floor" in matname or "deck" in matname or "edge" in matname or "peel_lens_warm" in matname:
                    inward = np.asarray([0,1,0],float)
                    power, rr, reach = powers["deck"], .04, 1.6
                else:
                    inward = normalize(np.asarray([-center[0],-center[1],0],float))
                    power, rr, reach = powers["tunnel_ring"], .07, 2.6
                if "screen" in matname or "status" in matname:
                    power, rr, reach = powers["status"], .02, .5
                is_cool = m[5] > m[3]
                light_color = [0.90,0.95,1.0] if is_cool else [1.0,0.69,0.32]
                if is_cool and "status" not in matname:
                    # Periodic fixture wear/optics breaks identical repeating pools.
                    phase = np.sin(float(center[2])*9.1+float(center[0])*3.7+float(center[1])*6.3)
                    power *= 0.40 + 0.60*(phase+1.0)/2.0
                    # Interior recesses receive less cool light than the mouth.
                    power *= 1.0-.42*np.clip((-center[2]-3.0)/4.0,0,1)
                if matname == "mouth_strip_lens_neutral":
                    # Spread the same strip's emitted energy across its arc
                    # rather than inventing one intense pinpoint at its center.
                    # Three samples lie within the actual tangential lens span.
                    tangent = np.asarray([-center[1],center[0],0.0])
                    tangent = normalize(tangent)
                    for offset in (-.19,0.,.19):
                        lights.append([*(center+inward*(rr+.055)+offset*tangent),
                                       .95,.97,1.,power*.45,.075,reach])
                else:
                    lights.append([*(center+inward*(rr+.055)), *light_color, power, rr, reach])
        for child in node.get("children", []):
            walk(child, world)

    for root in g["scenes"][g.get("scene",0)]["nodes"]:
        walk(root, np.eye(4))
    for light in settings["fill_lights"]:
        lights.append([*source_point(light["position"]), *light["color"],
                       light["power"], light["radius"], light["range"]])
    return tuple(np.ascontiguousarray(x) for x in
                 (np.concatenate(vertices), np.concatenate(normals),
                  np.concatenate(indices), np.concatenate(matids), materials,
                  np.asarray(lights, dtype=np.float32)))


def with_cockpit(tunnel_data, cockpit_glb, settings, translation):
    """Place separately exported native cockpit for optional composition.

    Embree's opaque inspection renderer omits glazing only in this view.
    The preview also omits raised HUD hardware (the reference has a panel display)
    and the split front-window crossbeam/seals to frame a single opening.
    The source cockpit GLB retains its glass, HUD and independent materials.
    """
    verts, norms, tris, matids, mats, lights = tunnel_data
    v, n, t, ids, m, l = flatten(cockpit_glb, {**settings, "fill_lights": []},
                                    cockpit_preview=True)
    # Cockpit faces -Y in Sculta coordinates; tunnel faces +Y.
    turn = np.array([-1., 1., -1.], dtype=np.float32)
    offset = source_point(translation)
    v = v * turn + offset
    n = n * turn
    l[:, :3] = l[:, :3] * turn + offset
    l[:, 6] *= .25  # avoid cockpit practicals overwhelming tunnel lighting
    return tuple(np.ascontiguousarray(x) for x in (
        np.concatenate([verts, v]), np.concatenate([norms, n]),
        np.concatenate([tris, t + len(verts)]),
        np.concatenate([matids, ids + len(mats)]),
        np.concatenate([mats, m]), np.concatenate([lights, l])))

def with_exterior(scene_data, wall_glb, ring_glb, settings):
    """Optional cinematic-only native exterior context, beyond the collar."""
    def append(data, path, scale, turn, translation):
        v,n,t,ids,m,l = data
        a,b,c,d,e,f = flatten(path, {**settings, "fill_lights": []})
        scale=np.asarray(scale,dtype=np.float32)
        turn=np.asarray(turn,dtype=np.float32)
        offset=source_point(translation)
        a=a*scale*turn+offset
        b=normalize(b/scale*turn)
        f=f.reshape(-1,9).copy()
        f[:,:3]=f[:,:3]*scale*turn+offset
        f[:,6]*=.35
        return tuple(np.ascontiguousarray(x) for x in (
            np.concatenate([v,a]),np.concatenate([n,b]),
            np.concatenate([t,c+len(v)]),np.concatenate([ids,d+len(m)]),
            np.concatenate([m,e]),np.concatenate([l,f])))
    # Bring the wall closer to the collar shoulder for an uninterrupted armor edge.
    data=append(scene_data,wall_glb,(1.18,1.90,1),(1,1,1),(6.55,.85,.50))
    # Set the left arc deeper and partially behind the collar instead of floating clear.
    data=append(data,ring_glb,(1.18,1.18,1.0),(-1,-1,1),(-1.55,2.8,3.8))
    # Keep additional fills on the new outer surfaces, clear of the tunnel.
    fills=np.asarray([[*source_point((8.2,-2.3,2.0)),.94,.96,1.,55.,1.2,5.5],
                      [*source_point((-7.4,-.8,3.1)),.95,.91,.85,45.,1.0,5.5]],dtype=np.float32)
    return (*data[:-1], np.ascontiguousarray(np.concatenate([data[-1],fills])))


def compile_native(out):
    path = out / "reference02_raytrace.so"
    source = HERE / "reference02_raytrace.cpp"
    if not path.exists() or path.stat().st_mtime < source.stat().st_mtime:
        subprocess.run(["g++", "-std=c++17", "-O3", "-fopenmp", "-fPIC",
                        "-shared", str(source), "-l:libembree4.so.4", "-o", str(path)], check=True)
    lib = C.CDLL(str(path))
    fp = np.ctypeslib.ndpointer(dtype=np.float32, flags="C_CONTIGUOUS")
    ip = np.ctypeslib.ndpointer(dtype=np.uint32, flags="C_CONTIGUOUS")
    lib.render_reference02.argtypes = [fp,fp,C.c_int,ip,ip,C.c_int,fp,fp,C.c_int,
                                     fp,fp,C.c_int,C.c_int,C.c_int,C.c_int,fp]
    lib.render_reference02.restype = C.c_int
    lib.render_reference02_with_earth.argtypes = lib.render_reference02.argtypes
    lib.render_reference02_with_earth.restype = C.c_int
    return lib


def environment_table(settings):
    env=settings["environment"]
    data=np.asarray([*env["ambient"],env["dust_extinction"],
        *env["dust_ambient"],*[
            value for light in env["dust_lights"] for value in
            [*source_point(light["position"]),*light["color"],light["power"]]
        ]],dtype=np.float32)
    if data.shape != (21,) or not np.isfinite(data).all() or data[3]<0:
        raise ValueError("Environment requires ambient RGB, nonnegative extinction, dust RGB and exactly two finite 7-value lights")
    return data


def grade(hdr, exposure, bloom):
    # Actual rendered highlights seed a low-energy scatter; tone map to sRGB.
    rgb = np.maximum(hdr*exposure,0)
    radius=bloom["radius"]*rgb.shape[1]/1400.
    bright = np.maximum(rgb-bloom["threshold"],0)
    rgb += bloom["intensity"] * gaussian_filter(bright, (radius,radius,0))
    mapped = np.clip((rgb*(2.51*rgb+.03))/(rgb*(2.43*rgb+.59)+.14),0,1)
    srgb = np.where(mapped <= .0031308,12.92*mapped,1.055*np.power(mapped,1/2.4)-.055)
    return np.round(np.clip(srgb,0,1)*255).astype(np.uint8)


def render(args):
    out=args.out.resolve();out.mkdir(parents=True,exist_ok=True)
    settings=json.loads(SETTINGS.read_text())
    recipe=json.loads((SRC/"reference02_tunnel.json").read_text())
    verts,norms,tris,matids,mats,lights=flatten(args.glb.resolve(),settings)
    lib=compile_native(out)
    print(f"Exact GLB triangles: {len(tris):,}; vertices: {len(verts):,}; lights: {len(lights)}; materials: {len(mats)}",flush=True)
    for view in args.views:
        view_data = (verts,norms,tris,matids,mats,lights)
        if view == "docking_cinematic":
            view_data = with_cockpit(view_data, args.cockpit_glb.resolve(), settings,
                                     recipe["cockpit_preview"]["translation"])
            if not args.no_exterior:
                view_data = with_exterior(view_data, args.wall_glb.resolve(), args.ring_glb.resolve(), settings)
        vv,nn,tt,ii,mm,ll = view_data
        cam=recipe["cockpit_preview"]["camera"] if view == "docking_cinematic" else recipe["cameras"][view]
        width=args.width
        height=round(width*cam["height"]/cam["width"])
        camera=np.asarray([*source_point(cam["eye"]),*source_point(cam["target"]),
                           *source_point(cam["up"]),cam["fov_y_degrees"]],dtype=np.float32)
        rgb=np.zeros((height,width,3),np.float32)
        start=monotonic()
        view_settings = settings["views"]["mouth" if view == "docking_cinematic" else view]
        extra = view_settings.get("additional_lights", [])
        view_lights = ll
        if extra:
            view_lights = np.ascontiguousarray(np.concatenate([ll, np.asarray([
                [*source_point(l["position"]),*l["color"],l["power"],l["radius"],l["range"]]
                for l in extra], dtype=np.float32)]))
        native_render = lib.render_reference02_with_earth if view == "docking_cinematic" and not args.no_earth else lib.render_reference02
        result=native_render(vv,nn,len(vv),tt,ii,len(tt),
            mm,view_lights,len(view_lights),camera,environment_table(settings),width,height,args.samples,args.ao,rgb)
        if result != 0 or not np.isfinite(rgb).all() or rgb.max()<=0:
            raise RuntimeError(f"Embree failed: status={result}")
        print(f"{view}: {width}x{height}, {args.samples} spp, {args.ao} AO, {monotonic()-start:.2f}s; range {rgb.min():.4f}..{rgb.max():.4f}",flush=True)
        image=Image.fromarray(grade(rgb,view_settings["exposure"],settings["bloom"]))
        image.save(out/f"{view}_lit.png")
        if args.compare and view != "docking_cinematic":
            flat=Image.open(ASSEMBLY/f"{view}.png").convert("RGB").resize(image.size,Image.Resampling.LANCZOS)
            comparison=Image.new("RGB",(width*2,height),(12,14,18))
            comparison.paste(flat,(0,0));comparison.paste(image,(width,0));comparison.save(out/f"{view}_compare.jpg",quality=93)


if __name__ == "__main__":
    p=argparse.ArgumentParser(description=__doc__)
    p.add_argument("--glb",type=Path,default=ASSEMBLY/"reference02_tunnel.glb")
    p.add_argument("--cockpit-glb", type=Path, default=ROOT/"build/sculta/cockpit_console_canopy.glb")
    p.add_argument("--wall-glb",type=Path,default=ROOT/"build/sculta/gf731_hull_service_wall.glb")
    p.add_argument("--ring-glb",type=Path,default=ROOT/"build/sculta/ghost_ring_exterior_segment.glb")
    p.add_argument("--no-exterior",action="store_true",help="Disable optional exterior context for comparison")
    p.add_argument("--out",type=Path,default=ASSEMBLY/"lookdev")
    p.add_argument("--views",nargs="+",default=["approach","gate","chamber"])
    p.add_argument("--width",type=int,default=1250)
    p.add_argument("--samples",type=int,default=8)
    p.add_argument("--ao",type=int,default=5)
    p.add_argument("--compare",action="store_true")
    p.add_argument("--no-earth",action="store_true",help="Disable optional cinematic planet backdrop for comparison")
    render(p.parse_args())
