"""Optional CPU lighting validation on fresh native Sculta assembly output."""
import ctypes.util
import importlib.util
import json
import shutil
import sys
import tempfile
import unittest
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "tools"))
sys.path.insert(0, str(ROOT / "tools/lookdev"))

AVAILABLE = bool(shutil.which("sculta") and shutil.which("g++") and
                 ctypes.util.find_library("embree4") and all(
                     importlib.util.find_spec(p) is not None for p in ("numpy","PIL","scipy")))


@unittest.skipUnless(AVAILABLE, "Optional Sculta/Embree lighting preview dependencies unavailable")
class Reference02LookdevTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        from build_reference02_tunnel import build
        from render_reference02 import compile_native, flatten, read_glb, SETTINGS
        cls.work = tempfile.TemporaryDirectory()
        cls.addClassCleanup(cls.work.cleanup)
        out = Path(cls.work.name)
        build(out, previews=False)
        cls.settings = json.loads(SETTINGS.read_text())
        cls.data = flatten(out / "reference02_tunnel.glb", cls.settings)
        cls.material_names=[m.get("name","") for m in read_glb(out / "reference02_tunnel.glb")[0]["materials"]]
        cls.lib = compile_native(out)

    def test_exact_native_mesh_and_material_counts(self):
        import numpy as np
        vertices, normals, triangles, ids, materials, lights = self.data
        self.assertEqual(len(triangles), 195568)
        self.assertEqual(len(vertices), 250744)
        self.assertEqual(len(vertices), len(normals))
        self.assertEqual(len(ids), len(triangles))
        self.assertEqual(len(materials), 261)
        self.assertEqual(len(lights), 183)
        self.assertTrue(np.isfinite(vertices).all())
        self.assertTrue(np.isfinite(normals).all())
        self.assertLess(int(triangles.max()), len(vertices))
        self.assertLess(int(ids.max()), len(materials))

    def test_optional_cinematic_keeps_baseline_geometry(self):
        import numpy as np
        import subprocess
        from render_reference02 import with_cockpit, flatten, source_point, read_glb, CINEMATIC_OMIT_NODES
        out = Path(self.work.name) / "cockpit.glb"
        subprocess.run(["sculta", "eval", "--strict", "--scene", "--out", str(out),
                        str(ROOT / "assets/sculta/cockpit_console_canopy.sculta")],
                       check=True, capture_output=True)
        recipe = json.loads((ROOT / "assets/assembly/reference02_tunnel.json").read_text())
        spec = recipe["cockpit_preview"]
        joined = with_cockpit(self.data, out, self.settings, spec["translation"])
        for base, combined in zip(self.data, joined):
            np.testing.assert_array_equal(base, combined[:len(base)])
            self.assertTrue(np.isfinite(combined).all())
        cockpit = flatten(out, {**self.settings, "fill_lights": []}, cockpit_preview=True)
        v,n,t,ids,m,l = self.data
        np.testing.assert_allclose(joined[0][len(v):],
            cockpit[0]*[-1,1,-1]+source_point(spec["translation"]), atol=1e-6)
        self.assertEqual(int(joined[2][len(t):].min()), len(v))
        self.assertLess(int(joined[2].max()), len(joined[0]))
        self.assertGreater(len(joined[2]),len(t))
        self.assertNotIn("docking_cinematic", recipe["cameras"])
        g, _ = read_glb(out)
        names = {node.get("name") for node in g["nodes"]}
        self.assertTrue(CINEMATIC_OMIT_NODES <= names)
        self.assertEqual(CINEMATIC_OMIT_NODES, {
            "canopy_front_mid_crossbeam", "canopy_front_lower_seal", "canopy_front_upper_seal"})
        master = flatten(out, {**self.settings, "fill_lights": []})
        self.assertLess(len(cockpit[2]), len(master[2]))

    def test_optional_exterior_preserves_inspection_mesh(self):
        import numpy as np
        import subprocess
        from render_reference02 import with_exterior
        paths=[]
        for name in ("gf731_hull_service_wall", "ghost_ring_exterior_segment"):
            out=Path(self.work.name)/(name+".glb")
            subprocess.run(["sculta","eval","--strict","--scene","--out",str(out),
                            str(ROOT/"assets/sculta"/(name+".sculta"))],
                           check=True,capture_output=True)
            paths.append(out)
        joined=with_exterior(self.data,*paths,self.settings)
        for original, combined in zip(self.data,joined):
            np.testing.assert_array_equal(original,combined[:len(original)])
            self.assertTrue(np.isfinite(combined).all())
        v,n,t,ids,m,l=joined
        self.assertGreater(len(t),len(self.data[2]))
        self.assertGreater(len(l),len(self.data[-1]))
        self.assertLess(int(t.max()),len(v))
        self.assertLess(int(ids.max()),len(m))
        np.testing.assert_allclose(np.linalg.norm(n[len(self.data[1]):],axis=1),
                                   1.,atol=1e-5)
        self.assertLess(float(v[len(self.data[0]):,0].min()),-6.)
        self.assertGreater(float(v[len(self.data[0]):,0].max()),9.)

    def test_mouth_strip_emissions_have_distributed_sources(self):
        import numpy as np
        lights = self.data[-1]
        # Exactly eleven live strips with three distributed neutral emitters each.
        neutral = lights[np.all(np.isclose(lights[:,3:6], [.95,.97,1.]),axis=1)]
        self.assertEqual(neutral.shape,(33,9))
        for group in neutral.reshape(11,3,9):
            self.assertAlmostEqual(float(np.linalg.norm(group[0,:3]-group[2,:3])),.38,places=4)
            np.testing.assert_allclose(group[1,:3],(group[0,:3]+group[2,:3])/2,atol=1e-5)
            self.assertTrue(np.all(group[:,6]>0))

    def test_radial_material_profiles_are_explicit_and_render(self):
        import numpy as np
        from render_reference02 import RADIAL_PAINT, RADIAL_STEEL, source_point, environment_table
        vertices, normals, triangles, ids, materials, lights = self.data
        paint=np.array([n in RADIAL_PAINT for n in self.material_names])
        steel=np.array([n in RADIAL_STEEL for n in self.material_names])
        self.assertFalse(np.any(paint & steel))
        self.assertGreater(paint.sum(), 8)
        self.assertGreater(steel.sum(), 15)
        np.testing.assert_array_equal(np.isclose(materials[:,8],3.2),paint)
        np.testing.assert_array_equal(np.isclose(materials[:,8],3.6),steel)
        self.assertEqual(float(np.abs(materials[paint|steel,3:6]).max()),0.)
        # Only the semantic profiles change; turning them off must make a
        # visible difference in genuine ray-traced geometry, not in lighting
        # configuration or projection of a reference raster.
        camera=np.asarray([*source_point((0,-2.4,.17)),
                           *source_point((0,8.99,0)),
                           *source_point((0,0,1)),64],dtype=np.float32)
        env=environment_table(self.settings)
        def render(material_rows):
            out=np.zeros((82,120,3),np.float32)
            ret=self.lib.render_reference02(vertices,normals,len(vertices),triangles,ids,
                len(triangles),material_rows,lights,len(lights),camera,env,120,82,2,2,out)
            self.assertEqual(ret,0)
            self.assertTrue(np.isfinite(out).all())
            return out
        previous=materials.copy()
        previous[paint,8]=1.
        previous[steel,8]=.78
        difference=np.abs(render(materials)-render(previous))
        self.assertGreater(float(difference.mean()),.0001)
        self.assertGreater(float(np.quantile(difference,.95)),.0005)

    def test_optional_earth_changes_only_unoccluded_rays(self):
        import numpy as np
        from render_reference02 import source_point, environment_table
        v,n,t,ids,m,l=self.data
        cam=np.asarray([*source_point((-.18,-6.95,.37)),
                        *source_point((-.95,8.99,-2.3)),
                        *source_point((0,0,1)),68],dtype=np.float32)
        env=environment_table(self.settings)
        def render(fn):
            out=np.zeros((90,160,3),np.float32)
            self.assertEqual(fn(v,n,len(v),t,ids,len(t),m,l,len(l),cam,
                                 env,160,90,1,0,out),0)
            return out
        baseline=render(self.lib.render_reference02)
        planet=render(self.lib.render_reference02_with_earth)
        changed=np.any(planet!=baseline,axis=2)
        miss=np.all(np.isclose(baseline,[.003,.005,.010],atol=1e-6),axis=2)
        self.assertGreater(changed.sum(),100)
        self.assertFalse(np.any(changed & ~miss))
        self.assertTrue(np.isfinite(planet).all())
        np.testing.assert_array_equal(planet,render(self.lib.render_reference02_with_earth))

    def test_exterior_coating_and_bounded_mouth_fill(self):
        import numpy as np
        names=self.material_names
        materials=self.data[4]
        for name in ("context_worn_ivory", "context_worn_gray"):
            rows=materials[np.array([n == name for n in names])]
            self.assertTrue(len(rows))
            self.assertTrue(np.all(np.isclose(rows[:,8],3.2)))
        for name in ("context_frame_steel", "context_recess_dark"):
            rows=materials[np.array([n == name for n in names])]
            self.assertTrue(len(rows))
            self.assertTrue(np.all(np.isclose(rows[:,8],3.6)))
        # Additional grazing fills should be exterior only and never enabled
        # for the interior inspection cameras.
        extra=self.settings["views"]["mouth"]["additional_lights"][2:4]
        self.assertEqual(len(extra),2)
        for light in extra:
            self.assertGreater(light["position"][0],4.8)
            self.assertLess(light["position"][1],-1)
            self.assertLessEqual(light["range"],3.5)
            self.assertGreater(light["radius"],.65)
        sill=self.settings["views"]["mouth"]["additional_lights"][4:5]
        self.assertEqual(len(sill),1)
        self.assertLess(sill[0]["position"][1],-6.0)
        self.assertLessEqual(sill[0]["range"],1.65)
        left=self.settings["views"]["mouth"]["additional_lights"][5:]
        self.assertEqual(len(left),2)
        for light in left:
            self.assertLess(light["position"][0],-4.8)
            self.assertLess(light["position"][1],-1)
            self.assertLessEqual(light["range"],3.8)
        for view, settings in self.settings["views"].items():
            if view!="mouth":
                self.assertFalse(settings.get("additional_lights"))

    def test_environment_payload_validates_native_abi(self):
        import copy
        from render_reference02 import environment_table
        self.assertEqual(environment_table(self.settings).shape,(21,))
        invalid=copy.deepcopy(self.settings)
        invalid["environment"]["dust_lights"].pop()
        with self.assertRaises(ValueError):
            environment_table(invalid)

    def test_actual_raytraced_light_contributes_and_is_deterministic(self):
        import numpy as np
        from render_reference02 import source_point, environment_table
        vertices, normals, triangles, ids, materials, lights = self.data
        camera = np.asarray([*source_point((0,-2.4,.17)),
                             *source_point((0,8.99,0)),
                             *source_point((0,0,1)),64],dtype=np.float32)
        def render(nlights,dust=True):
            out=np.zeros((82,120,3),np.float32)
            env=environment_table(self.settings)
            if not dust: env[3]=0
            ret=self.lib.render_reference02(vertices,normals,len(vertices),triangles,ids,
                len(triangles),materials,lights,nlights,camera,env,120,82,2,2,out)
            self.assertEqual(ret,0)
            self.assertTrue(np.isfinite(out).all())
            return out
        dark = render(0,False)
        lit = render(len(lights))
        self.assertGreater(float(lit.mean()), float(dark.mean())*1.4)
        self.assertGreater(float(lit.max()), 1.0)
        np.testing.assert_array_equal(lit,render(len(lights)))
        clear=render(len(lights),False)
        self.assertGreater(float(np.abs(lit-clear).mean()),.0001)
        # Nearest outer corners should be outside the dust volume.
        np.testing.assert_array_equal(lit[:4,:4],clear[:4,:4])


if __name__ == "__main__":
    unittest.main()
