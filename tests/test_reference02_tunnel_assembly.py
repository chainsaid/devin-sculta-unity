"""Reproducibly compose actual native masters and verify every mesh transform."""
import json
import math
import re
import shutil
import subprocess
import sys
import tempfile
import unittest
from pathlib import Path

from test_hull_shoulder import mesh_points_by_name

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "tools"))
from build_reference02_tunnel import build, RECIPE, statements, ASSIGN, INSTANCE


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
            # Exclusions can name a solid declaration or an instance-set
            # declaration. Match the latter's exported mesh name prefix.
            omitted = set()
            source_text = (ROOT / "assets/sculta" / (module["asset"] + ".sculta")).read_text()
            for statement in statements(source_text):
                match = ASSIGN.match(statement)
                if not match or match[1] not in module.get("omit_parts", []):
                    continue
                if INSTANCE.match(statement):
                    name = re.search(r'\bname\s*=\s*"([^"]+)"', statement)[1]
                    omitted.update(k for k in source if k.startswith(name + "_"))
                else:
                    omitted.add(match[1])
            for name, points in source.items():
                if (subset and "transfer_" not in name) or name in omitted:
                    self.assertNotIn(module["id"] + "__" + name, self.scene)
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
        self.assertEqual(len(extra - {k for k in extra if k.startswith("context_")}), 1080)
        self.assertTrue(all(k.startswith(("bridge_", "harness_", "band_", "walk_", "endframe_", "cage_", "context_")) for k in extra))
        self.assertEqual(len(expected_names), 1770)
        self.assertNotIn("mouth__damage_hanging_black_cable", self.scene)
        self.assertNotIn("mouth__damage_hanging_red_cable", self.scene)

    def test_exterior_context_extends_mount_without_occluding_mouth(self):
        context = {k:v for k,v in self.scene.items() if k.startswith("context_")}
        self.assertGreaterEqual(len(context), 45)
        for name, points in context.items():
            self.assertTrue(all(math.hypot(v[0],v[1])>3.06 for v in points),name)
            self.assertTrue(all(-.65 < v[2] < .70 for v in points),name)
        self.assertTrue(any(math.hypot(v[0],v[1])>4.3
                            for pts in context.values() for v in pts))
        self.assertTrue(any(k.startswith("context_service_left") for k in context))
        self.assertTrue(any(k.startswith("context_service_right") for k in context))

    def test_bulkhead_cheeks_are_continuous_and_asymmetric(self):
        # Actual export must have two long outer supports and separate trim,
        # access covers, and a conduit rather than floating isolated tabs.
        for side in ("left", "right"):
            base = self.scene[f"context_bulkhead_{side}"]
            beam = self.scene[f"context_bulkhead_{side}_beam"]
            trim = self.scene[f"context_bulkhead_{side}_trim"]
            for points in (base, beam, trim):
                lo, hi = bounds(points)
                self.assertGreater(hi[1]-lo[1],6.5)
                self.assertTrue(all(math.hypot(v[0],v[1])>3.06 for v in points))
            self.assertGreater(bounds(beam)[1][0]-bounds(beam)[0][0],1.0)
        self.assertEqual(sum(k.startswith("context_bulkhead_access_") for k in self.scene),6)
        self.assertEqual(sum(k.startswith("context_bulkhead_divider_") for k in self.scene),12)
        self.assertIn("context_bulkhead_left_conduit",self.scene)

    def test_segmented_exterior_faceplates_and_recessed_service_rail(self):
        panels = [k for k in self.scene if k.startswith("context_cheek_panel_")]
        fasteners = [k for k in self.scene if k.startswith("context_cheek_stud_")]
        self.assertEqual(len(panels), 7)
        self.assertEqual(len(fasteners), 14)
        self.assertIn("context_cheek_service_rail", self.scene)
        for name in panels + fasteners + ["context_cheek_service_rail"]:
            lo, hi = bounds(self.scene[name])
            self.assertTrue(lo[0] > 3.9 or hi[0] < -3.9, name)
            self.assertTrue(all(math.hypot(v[0],v[1]) > 3.9 for v in self.scene[name]),name)
        self.assertGreater(sum(bounds(self.scene[n])[1][1] > 1 for n in panels), 1)

    def test_upper_lower_context_headers_enclose_without_occlusion(self):
        for side in ("upper", "lower"):
            beam = self.scene[f"context_header_{side}"]
            facing = self.scene[f"context_header_{side}_trim"]
            for points in (beam, facing):
                lo, hi = bounds(points)
                self.assertGreater(hi[0]-lo[0], 7.0)
                self.assertTrue(all(math.hypot(v[0],v[1]) > 3.06 for v in points))
                self.assertTrue(all(v[1] > 3.1 if side == "upper" else v[1] < -3.1
                                    for v in points))
        self.assertEqual(sum(k.startswith("context_header_fastener_") for k in self.scene), 8)
        self.assertIn("context_header_status", self.scene)
        self.assertEqual(sum(k.startswith("context_header_indicator_") for k in self.scene), 2)

    def test_mouth_lenses_follow_inner_annulus(self):
        housings = [k for k in self.scene if k.startswith("band_strip_housing_")]
        lenses = [k for k in self.scene if k.startswith("band_strip_lens_")]
        clamps = [k for k in self.scene if k.startswith("band_strip_clamp_")]
        self.assertEqual((len(housings),len(lenses),len(clamps)),(12,11,24))
        self.assertFalse(any(k.startswith("mouth__mouth_strip_light_") for k in self.scene))
        for name in lenses:
            points = self.scene[name]
            angles = [math.atan2(v[1],v[0]) for v in points]
            mid = math.atan2(sum(math.sin(a) for a in angles),sum(math.cos(a) for a in angles))
            span = max(abs((a-mid+math.pi)%(2*math.pi)-math.pi) for a in angles)
            self.assertTrue(math.radians(6.9)<span<math.radians(7.1),name)
            self.assertTrue(all(2.42<math.hypot(v[0],v[1])<2.50 for v in points),name)
            self.assertTrue(all(.835<v[2]<.865 for v in points),name)

    def test_secondary_cage_is_open_connected_and_preserves_lights(self):
        """Check the actual exported arcs, mounting radii and cosmetic-only omissions."""
        arcs = {k:v for k,v in self.scene.items() if k.startswith(("cage_major_arc_", "cage_minor_arc_", "cage_repair_arc_"))}
        ties = {k:v for k,v in self.scene.items() if k.startswith("cage_axial_tie_")}
        feet = {k:v for k,v in self.scene.items() if k.startswith("cage_radial_foot_")}
        self.assertEqual((len(arcs),len(ties),len(feet)),(58,51,24))
        def circum(points):
            angles=[math.atan2(v[1],v[0]) for v in points]
            mid=math.atan2(sum(math.sin(a) for a in angles),sum(math.cos(a) for a in angles))
            spread=max(abs((a-mid+math.pi)%(2*math.pi)-math.pi) for a in angles)
            lo,hi=bounds(points)
            return mid,spread,-hi[2],-lo[2]
        sectors={name:circum(pts) for name,pts in arcs.items()}
        for name,(a,extent,lo,hi) in sectors.items():
            self.assertTrue(math.radians(9)<extent<math.radians(32),name)
            self.assertTrue(all(2.20<math.hypot(v[0],v[1])<2.28 for v in arcs[name]),name)
            for other,(b,reach,y0,y1) in sectors.items():
                if other<=name or hi<=y0 or y1<=lo: continue
                self.assertGreater(abs((a-b+math.pi)%(2*math.pi)-math.pi),extent+reach,name)
        for name,points in ties.items():
            a,extent,lo,hi=circum(points)
            supports=[k for k,(b,reach,y0,y1) in sectors.items()
                      if lo<y1 and y0<hi and abs((a-b+math.pi)%(2*math.pi)-math.pi)<reach]
            self.assertEqual(len(supports),2,name)
        for name,points in feet.items():
            a,extent,lo,hi=circum(points)
            radii=[math.hypot(v[0],v[1]) for v in points]
            self.assertLess(min(radii),2.27,name)
            self.assertGreater(max(radii),2.49,name)
            self.assertTrue(any(lo<y1 and y0<hi and abs((a-b+math.pi)%(2*math.pi)-math.pi)<reach
                                for b,reach,y0,y1 in sectors.values()),name)
        for name,points in {**arcs,**ties,**feet}.items():
            self.assertTrue(all(not (abs(x)<.68 and -.84<z<1.26) for x,z,_ in points),name)
        # Only two cosmetic skin rows are removed. The real original pressure
        # backing, fixtures and later module's cladding are retained.
        for module in ("lattice_01", "lattice_04"):
            self.assertIn(module+"__lattice_pressure_back",self.scene)
            self.assertFalse(any(k.startswith(module+"__lattice_skin_short_") for k in self.scene))
            self.assertFalse(any(k.startswith(module+"__lattice_skin_long_") for k in self.scene))
            self.assertEqual(sum(k.startswith(module+"__lattice_arc_lens_") for k in self.scene),8)
            self.assertEqual(sum(k.startswith(module+"__lattice_skin_patch_") for k in self.scene),3)
        self.assertEqual(sum(k.startswith("lattice_07__lattice_skin_short_") for k in self.scene),13)

    def test_expanded_service_routes_are_layered_and_leave_center_clear(self):
        traces = {k: v for k,v in self.scene.items() if k.startswith("harness_fine_")}
        self.assertEqual(len(traces), 26)
        self.assertEqual(sum(k.startswith("harness_route_clip_") for k in self.scene),23)
        self.assertEqual(sum(k.startswith("harness_anchor_") for k in self.scene),23)
        # Each routed cable has its own real 3-D path, not a surface decal.
        self.assertTrue(all(len(v) > 100 for v in traces.values()))
        for name, points in traces.items():
            for x,z,minus_y in points:
                self.assertLess(math.hypot(x,z), 2.47, name)
                self.assertGreater(-minus_y,-.38, name)
                self.assertLess(-minus_y,8.82, name)
                self.assertFalse(abs(x)<.68 and -.84<z<1.26, name)
        self.assertTrue(any(max(v[2] for v in p)-min(v[2] for v in p)>3.2
                            for p in traces.values()))
        self.assertTrue(any(k.startswith("harness_fine_left_") for k in traces))
        self.assertTrue(any(k.startswith("harness_fine_right_") for k in traces))
        self.assertTrue(any(k.startswith("harness_fine_crown_") for k in traces))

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
        # New assembly-local guides preserve the old elevated top datum.
        guides=[k for k in self.scene if k.startswith("walk_edge_guide_")]
        seats=[k for k in self.scene if k.startswith("walk_guide_seat_")]
        self.assertEqual(len(guides),36)
        self.assertEqual(len(seats),36)
        for name in guides:
            self.assertAlmostEqual(bounds(self.scene[name])[1][1], -0.773, places=4)
        for name in seats:
            self.assertAlmostEqual(bounds(self.scene[name])[0][1], -0.854, places=4)
        lo, hi = bounds(self.scene["bridge_deck"])
        self.assertLess(lo[2], -10.04)
        self.assertGreater(hi[2], -8.811)
        self.assertLess(hi[2], -8.803)
        self.assertLess(lo[1], -0.96)
        self.assertAlmostEqual(hi[1], -0.854, places=3)

    def test_broad_ochre_band_has_24_divided_sectors_per_radial_row(self):
        def angular_span(vertices):
            angle=[math.atan2(v[1],v[0]) for v in vertices]
            center=math.atan2(sum(math.sin(a) for a in angle),
                              sum(math.cos(a) for a in angle))
            offset=[math.atan2(math.sin(a-center),math.cos(a-center)) for a in angle]
            return (max(offset)-min(offset))*180.0/math.pi
        for row in ("outer","inner"):
            names=[k for k in self.scene if k.startswith((f"band_{row}_panel_", f"band_{row}_repair_"))]
            self.assertEqual(len(names),24)
            spans=[angular_span(self.scene[k]) for k in names]
            self.assertTrue(all(13.9<width<14.4 for width in spans))
            self.assertAlmostEqual(sum(spans),24*14.2,places=2)
        self.assertEqual(sum(k.startswith("band_fastener_") for k in self.scene),96)
        self.assertTrue(all(not k.startswith("mouth__outer_ochre_armor_panel_") for k in self.scene))

    def test_new_wide_solid_deck_keeps_narrow_seams_and_walkway_datum(self):
        for side in ("left","right"):
            names=[k for k in self.scene if k.startswith(
                (f"walk_{side}_plate_",f"walk_{side}_dark_plate_",f"walk_{side}_repair_plate_"))]
            self.assertEqual(len(names),18)
            lengths=[]
            for name in names:
                lo,hi=bounds(self.scene[name])
                self.assertAlmostEqual(hi[1],-.854,places=4)
                lengths.append((-hi[2],-lo[2]))
            lengths.sort()
            self.assertAlmostEqual(lengths[0][0],.011,places=4)
            self.assertAlmostEqual(lengths[-1][1],8.809,places=4)
            for left,right in zip(lengths,lengths[1:]):
                self.assertAlmostEqual(right[0]-left[1],.022,places=4)
        left=bounds(self.scene["walk_border_0"])[0][0]
        right=bounds(self.scene["walk_border_18"])[1][0]
        self.assertAlmostEqual(right-left,1.356,places=4)
        for name in ("walk_entry_threshold_left_front","walk_entry_threshold_right_front",
                     "walk_entry_threshold_left_rear","walk_entry_threshold_right_rear"):
            self.assertAlmostEqual(bounds(self.scene[name])[1][1],-.854,places=4)
        entry_left=bounds(self.scene["walk_entry_threshold_left_front"])[0][0]
        entry_right=bounds(self.scene["walk_entry_threshold_right_front"])[1][0]
        self.assertAlmostEqual(entry_right-entry_left,1.58,places=4)
        # The 8 mm threshold-to-first-panel seam never produces a coplanar overlap.
        threshold_end=-bounds(self.scene["walk_entry_threshold_left_rear"])[0][2]
        self.assertAlmostEqual(.011-threshold_end,.008,places=4)

    def test_walkway_recessed_panels_and_open_side_galleries(self):
        """Inspect native GLB faces and connected outboard layers, not a decal."""
        for side, x in (("left", -.274), ("right", .274)):
            for kind, depth in (("plate", -.857), ("dark_plate", -.859)):
                names=[k for k in self.scene if k.startswith(f"walk_{side}_{kind}_")]
                self.assertTrue(names)
                for name in names:
                    self.assertTrue(any(abs(v[0]-x)<.20 and abs(v[1]-depth)<1e-5
                                        for v in self.scene[name]), name)
        caps=[k for k in self.scene if k.startswith("walk_side_cap_")]
        seats=[k for k in self.scene if k.startswith("walk_gallery_seat_")]
        rails=[k for k in self.scene if k.startswith("walk_gallery_outer_rail_")]
        covers=[k for k in self.scene if k.startswith("walk_gallery_cover_")]
        ribs=[k for k in self.scene if k.startswith("walk_gallery_rib_")]
        self.assertEqual(tuple(map(len,(caps,seats,rails,covers,ribs))), (36,36,36,18,54))
        def overlap(a,b):
            alo,ahi=bounds(self.scene[a])
            blo,bhi=bounds(self.scene[b])
            return all(ahi[i]>=blo[i]-1e-5 and bhi[i]>=alo[i]-1e-5 for i in range(3))
        for name in rails:
            self.assertTrue(any(overlap(name,k) for k in seats),name)
        for name in covers+ribs:
            self.assertTrue(any(overlap(name,k) for k in rails),name)
            self.assertTrue(any(overlap(name,k) for k in caps),name)
        bases=[k for k in self.scene if k.startswith("walk_near_beacon_base_")]
        lenses=[k for k in self.scene if k.startswith("walk_near_beacon_lens_")]
        self.assertEqual((len(bases),len(lenses)),(8,8))
        for name in bases:
            self.assertTrue(any(overlap(name,k) for k in covers+ribs),name)
        for name in lenses:
            self.assertTrue(any(overlap(name,k) for k in bases),name)
        for name in seats+rails+covers+ribs+bases+lenses:
            self.assertTrue(all(abs(v[0])>.609 for v in self.scene[name]),name)
            self.assertTrue(all(-.963<v[1]<-.820 for v in self.scene[name]),name)

    def test_foreground_deck_continues_existing_threshold(self):
        lo,hi=bounds(self.scene["walk_forecourt_bedding"])
        self.assertAlmostEqual(lo[2],.755,places=3)
        self.assertGreater(hi[2],5.55)
        self.assertLess(hi[1],-.86)
        self.assertGreater(lo[0],-1.61)
        self.assertLess(hi[0],.86)
        self.assertGreater(lo[0],-.86)
        plates=[k for k in self.scene if k.startswith("walk_forecourt_plate_")]
        self.assertEqual(len(plates),12)
        for p in plates:
            a,b=bounds(self.scene[p])
            self.assertTrue(-.90<a[1]<b[1]<-.83,p)
            self.assertGreater(a[2],.75,p)
        for side in ("left","right"):
            a,b=bounds(self.scene[f"walk_forecourt_edge_{side}"])
            self.assertGreater(b[2]-a[2],4.7)
            self.assertTrue(a[0]>.63 if side=="right" else b[0]<-.63)

    def test_forecourt_has_layered_near_sill_without_blocking_distant_view(self):
        lo,hi=bounds(self.scene["walk_forecourt_sill_center"])
        self.assertLess(lo[0],-.45)
        self.assertGreater(hi[0],.45)
        self.assertTrue(-.60<hi[1]<-.40)
        self.assertTrue(5.55<lo[2]<hi[2]<5.95)
        for side in ("left","right"):
            a,b=bounds(self.scene[f"walk_forecourt_sill_{side}"])
            self.assertLess(b[1],hi[1]+.01)
            self.assertGreater(b[0]-a[0],.65)
        self.assertEqual(sum(k.startswith("walk_forecourt_sill_bolt_") for k in self.scene),8)
        self.assertEqual(sum(k.startswith("walk_forecourt_sill_lens_") for k in self.scene),3)
        self.assertEqual(sum(k.startswith("walk_forecourt_deck_stud_") for k in self.scene),24)

    def test_sill_face_hardware_is_local_and_layered(self):
        for name in ("walk_sill_service_socket", "walk_sill_service_socket_inset",
                     "walk_sill_service_switch", "walk_sill_service_lens",
                     "walk_sill_lower_trim"):
            lo, hi = bounds(self.scene[name])
            self.assertTrue(5.80 < lo[2] < hi[2] < 5.91, name)
            self.assertTrue(-.87 < lo[1] < hi[1] < -.51, name)
        lo, hi = bounds(self.scene["walk_sill_service_socket_inset"])
        self.assertGreater(hi[2], bounds(self.scene["walk_sill_service_socket"])[1][2])

    def test_endframe_has_real_openings_and_layered_recess_depth(self):
        points=self.scene["bridge_gate_bulkhead"]
        # Each opening has real native boolean boundary vertices, not a sticker.
        for x,z in [(-1.88,-.11),(-1.02,1.07),(.96,-.91),(1.90,.47),
                    (-.84,1.46),(.84,1.98),(-.74,-1.01),(.74,1.06)]:
            self.assertTrue(any(abs(v[0]-x)<1e-4 and abs(v[1]-z)<1e-4
                                for v in points),(x,z))
        for side,minimum_depth in [("left",.64),("right",.68),("upper",.75)]:
            return_lo,return_hi=bounds(self.scene[f"endframe_{side}_return"])
            back_lo,back_hi=bounds(self.scene[f"endframe_{side}_back"])
            self.assertGreater(return_hi[2]-return_lo[2],minimum_depth)
            # Rear cladding meets the return (right side has a deliberate
            # 7.5mm joint) and never projects into the front opening.
            self.assertLess(abs(back_hi[2]-return_lo[2]),.009)
            self.assertLess(back_hi[2],-9.75)
        front=bounds(self.scene["endframe_truss_chord_0"])
        rear=bounds(self.scene["endframe_truss_chord_2"])
        self.assertAlmostEqual(front[0][2]-rear[0][2],.385,places=4)
        self.assertEqual(sum(k.startswith("endframe_truss_post_") for k in self.scene),12)
        self.assertEqual(sum(k.startswith("endframe_upper_hanger_") for k in self.scene),6)
        self.assertEqual(sum(k.startswith("endframe_side_lamp_lens_") for k in self.scene),4)
        self.assertEqual(sum(k.startswith("endframe_upper_lamp_lens_") for k in self.scene),2)

    def test_new_endframe_keeps_center_gate_passage_open(self):
        # Conservative AABB clearance for new front-frame scenery only.
        # Keep x ±0.48 and z -0.83..1.25 clear at source Y=8.55..9.95.
        assets=[k for k in self.scene if k.startswith("endframe_")]
        self.assertEqual(len(assets),115)
        for name in assets:
            lo,hi=bounds(self.scene[name])
            if hi[2]<-9.95 or lo[2]>-8.55:
                continue
            intersects=lo[0]<.48 and hi[0]>-.48 and lo[1]<1.25 and hi[1]>-.83
            self.assertFalse(intersects,name)
        # The asymmetrical furniture in the back recess leaves a visible
        # continuation along its left side rather than filling both halves.
        self.assertGreater(bounds(self.scene["endframe_terminal_cabinet"])[0][0],.33)
        self.assertNotIn("gate__gate_upper_machine_body",self.scene)
        self.assertNotIn("gate__gate_upper_machine_cover",self.scene)
        self.assertFalse(any(k.startswith("chamber__deep_backplate_") for k in self.scene))

    def test_fixed_approach_panel_has_broad_reference_silhouette(self):
        # Project the actual imported vertices using the fixed camera. This
        # catches a return to an elongated narrow panel even if world bounds
        # still fall within the same two pitch envelope.
        camera=self.recipe["cameras"]["approach"]
        def cv(p):return (p[0],p[2],-p[1])
        def sub(a,b):return tuple(x-y for x,y in zip(a,b))
        def dot(a,b):return sum(x*y for x,y in zip(a,b))
        def cross(a,b):return (a[1]*b[2]-a[2]*b[1],a[2]*b[0]-a[0]*b[2],a[0]*b[1]-a[1]*b[0])
        def unit(v):
            norm=math.sqrt(dot(v,v))
            return tuple(x/norm for x in v)
        eye=cv(camera["eye"])
        forward=unit(sub(cv(camera["target"]),eye))
        right=unit(cross(forward,cv(camera["up"])))
        up=cross(right,forward)
        h=math.tan(math.radians(camera["fov_y_degrees"])/2)
        w=h*camera["width"]/camera["height"]
        xy=[]
        for vertex in self.scene["peeled__peeled_main_leaf"]:
            delta=sub(vertex,eye)
            depth=dot(delta,forward)
            self.assertGreater(depth,0.0)
            xy.append((dot(delta,right)/(depth*w),dot(delta,up)/(depth*h)))
        xspan=max(v[0] for v in xy)-min(v[0] for v in xy)
        yspan=max(v[1] for v in xy)-min(v[1] for v in xy)
        pixel_aspect=xspan/yspan*camera["width"]/camera["height"]
        self.assertTrue(1.40 < pixel_aspect < 1.75)


if __name__ == "__main__":
    unittest.main()
