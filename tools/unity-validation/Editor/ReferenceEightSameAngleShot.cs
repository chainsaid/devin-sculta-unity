using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static DeepOrbitValidation.ValidationMapMath;
using static DeepOrbitValidation.ValidationSurface;

namespace DeepOrbitValidation
{
    /// <summary>
    /// Repeatable Scene 08 (Drone Upgrade — references/08-Drone-Upgrade.png)
    /// same-angle lookdev and validation harness.
    ///
    /// Sculta (sx, sy, sz) Z-up, front -Y, viewer-left -X, viewer-right +X
    ///   -> Unity (-sx, sz, -sy) Y-up, front +Z, viewer-left +X, viewer-right -X.
    ///
    /// Combines new Sculta masters (drone_workshop_bulkhead, drone_upgrade_bay_kit,
    /// eva_gloved_hand_pinch_right) with existing recovery_drone, drone_workbench_kit,
    /// ghost_ring_exterior_segment, OrbitalBackdrop, and shared validation utilities.
    /// </summary>
    public static class ReferenceEightSameAngleShot
    {
        private const int LayerDefault = 0;
        private const int LayerBackdrop = 8;
        private const int ShotWidth = 1600;
        private const int ShotHeight = 900;

        // Canonical pinch midpoint from eva_gloved_hand_pinch_right.sculta:
        //   Sculta (+0.040, -0.184, -0.031) -> Unity (-0.040, -0.031, +0.184)
        private static readonly Vector3 PinchCenter = new Vector3(-0.040f, -0.031f, 0.184f);

        private const float DroneScale = 0.63f;
        private static readonly Vector3 DronePos = new Vector3(-0.03f, 0.791f, 0.03f);
        private static readonly Quaternion DroneRot = Quaternion.Euler(0f, -26f, 0f);

        private static readonly Vector3 HeroEye = new Vector3(0.13f, 1.23f, 0.75f);
        private static readonly Vector3 HeroTarget = new Vector3(0.01f, 0.96f, -0.06f);
        private const float HeroFov = 46.5f;

        private sealed class SurfaceLibrary
        {
            public SurfaceMaterialSet PaintedIvory;
            public SurfaceMaterialSet WornSteel;
            public SurfaceMaterialSet YellowEnamel;
            public SurfaceMaterialSet Canvas;
            public SurfaceMaterialSet Rubber;
            public Texture2D ChippedIvoryAlb;
            public Texture2D ChippedIvoryNrm;
            public Texture2D WeatheredOchreAlb;
            public Texture2D CopperAlb;
            public Texture2D CopperNrm;
            public Texture2D CeramicAlb;
            public Texture2D CuttingMatAlb;
            public Texture2D CuttingMatNrm;
            public Texture2D MonitorScreenTex;
            public Texture2D HatchDiagramTex;
            public Texture2D PcbCardTex;
            public Texture2D PcbCardEmission;
            public Texture2D HalogenLensTex;
            public Texture2D MultimeterDialTex;
            public Texture2D Ut4DecalTex;
            public Texture2D PlanetEmblemTex;
        }

        public static void RenderReferenceEightSameAngle() => ReferenceShot.Run("08", Execute);

        private static void Execute(GameObject root, string screenshotDir)
        {
            ReferenceLookdev.ConfigureUrp(18f, depthBias: 0.4f, normalBias: 0.4f);
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.12f, 0.11f, 0.10f, 1f);
            RenderSettings.ambientEquatorColor = new Color(0.14f, 0.10f, 0.07f, 1f);
            RenderSettings.ambientGroundColor = new Color(0.05f, 0.045f, 0.04f, 1f);
            RenderSettings.fog = false;

            Cubemap envCube = ReferenceLookdev.ReflectionMap("reference08_workshop_env", 64, dir =>
            {
                float lampGlow = Mathf.Pow(Mathf.Clamp01(Vector3.Dot(dir, new Vector3(-0.22f, 0.48f, -0.85f).normalized)), 2.8f);
                float portCool = Mathf.Pow(Mathf.Clamp01(Vector3.Dot(dir, new Vector3(0.55f, 0.25f, -0.80f).normalized)), 2.0f);
                float roomFront = Mathf.Clamp01(dir.z * 0.55f + 0.45f);
                float floorBounce = Mathf.Clamp01(-dir.y);
                Color baseCol = new Color(0.16f, 0.145f, 0.13f);
                Color frontLift = new Color(0.24f, 0.21f, 0.18f) * (roomFront * 0.82f);
                Color warm = new Color(0.95f, 0.58f, 0.22f) * (lampGlow * 1.10f);
                Color cool = new Color(0.26f, 0.50f, 0.86f) * (portCool * 0.48f);
                Color gnd = new Color(0.10f, 0.13f, 0.11f) * (floorBounce * 0.28f);
                return baseCol + frontLift + warm + cool + gnd;
            });
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom;
            RenderSettings.customReflectionTexture = envCube;
            RenderSettings.reflectionIntensity = 0.86f;

            var lib = BuildSurfaceLibrary();
            var boxUv = new BoxProjection();

            // 1. Workbench kit seated at origin (tabletop uy = 0.785, cutting mat top uy = 0.791).
            var benchPrefab = ValidationUtility.LoadPrefab("drone_workbench_kit");
            var bench = UnityEngine.Object.Instantiate(benchPrefab, Vector3.zero, Quaternion.identity, root.transform);
            bench.name = "drone_workbench_kit";
            ArrangeWorkbench(bench.transform);

            // 2. Curved rear workshop bulkhead, porthole, monitor, caged lamp, tool organizer, canister & yellow case.
            var bulkheadPrefab = ValidationUtility.LoadPrefab("drone_workshop_bulkhead");
            var bulkhead = UnityEngine.Object.Instantiate(bulkheadPrefab, Vector3.zero, Quaternion.identity, root.transform);
            bulkhead.name = "drone_workshop_bulkhead";

            // 3. Hero recovery drone scaled to 0.63x + drone_upgrade_bay_kit mounted at local zero.
            var dronePrefab = ValidationUtility.LoadPrefab("recovery_drone");
            var drone = UnityEngine.Object.Instantiate(dronePrefab, DronePos, DroneRot, root.transform);
            drone.name = "recovery_drone_hero";
            drone.transform.localScale = Vector3.one * DroneScale;
            HideSupersededDroneParts(drone.transform);

            var bayKitPrefab = ValidationUtility.LoadPrefab("drone_upgrade_bay_kit");
            var bayKit = UnityEngine.Object.Instantiate(bayKitPrefab, drone.transform, false);
            bayKit.name = "drone_upgrade_bay_kit";
            bayKit.transform.localPosition = Vector3.zero;
            bayKit.transform.localRotation = Quaternion.identity;
            bayKit.transform.localScale = Vector3.one;

            // 4. Exterior orbital vista visible through circular rear porthole (LayerBackdrop = 8).
            BuildPortholeBackdrop(root, lib);

            // 5. Apply weathered PBR material sets & custom procedural graphics BEFORE mounting shared EVA hand.
            ApplyWorkshopMaterials(bench, lib, boxUv);
            ApplyWorkshopMaterials(bulkhead, lib, boxUv);
            ApplyWorkshopMaterials(drone, lib, boxUv);
            ApplyCuttingMatGrid(bench.transform, lib);
            ApplyMultimeterDial(bench.transform, lib);
            ApplyPortholeAndMonitor(bulkhead.transform, lib);
            ApplyLampVisuals(bulkhead.transform);
            ApplyHatchDiagram(bayKit.transform, lib);
            ApplyPcbCartridgeSurface(bayKit.transform, lib);
            AddDroneUt4Decal(drone.transform, lib);
            AddPlanetEmblems(bench.transform, bulkhead.transform, lib);
            AddDroneHeadlightCones(drone.transform, lib);

            // 6. Mount shared right EVA precision-pinch hand unmodified via SharedEvaTools.
            Vector3 pinchWorldTarget = new Vector3(-0.118f, 1.044f, 0.036f);
            Vector3 handFwd = new Vector3(0.72f, 0.56f, -0.41f).normalized;
            Vector3 handDorsal = Vector3.ProjectOnPlane(new Vector3(-0.30f, 0.84f, 0.45f), handFwd).normalized;
            Quaternion handRot = Quaternion.LookRotation(handFwd, handDorsal);
            var hand = SharedEvaTools.MountHandPose(
                "eva_gloved_hand_pinch_right",
                "RIGHT",
                root.transform,
                pinchWorldTarget,
                handRot,
                PinchCenter);

            // 7. Detach pcb_cartridge from drone bay kit and seat its copper-fin end cleanly inside the pinch jaws.
            Transform cartridgeTf = ValidationUtility.FindExactTransform(bayKit.transform, "pcb_cartridge");
            AlignCartridgeInPinch(cartridgeTf, root.transform, hand.transform, pinchWorldTarget, handRot);

            // 8. Lighting rig (1 Directional shadow caster + 1 Spot shadow caster = 0 URP atlas warnings).
            SetupLighting(root, bulkhead.transform, drone.transform, pinchWorldTarget);

            // 9. Post-processing profile (ACES, warm practical bloom, subtle film grain).
            var profile = ReferenceLookdev.CreateProfile(root, "reference08", priority: 20f,
                exposure: 0.18f, contrast: 16f, saturation: -2f);
            ReferenceLookdev.AddBloom(profile, threshold: 1.02f, intensity: 0.34f, scatter: 0.52f);
            ReferenceLookdev.AddFilm(profile, vignetteIntensity: 0.20f, vignetteSmoothness: 0.52f,
                grainIntensity: 0.048f, centerY: 0.48f, grainResponse: 0.86f);

            // 10. Hero camera & projection logs.
            var camera = ReferenceShot.CreateCamera(
                root, "reference08_hero_camera",
                near: 0.02f, far: 2500f,
                background: new Color(0.002f, 0.004f, 0.010f, 1f));
            var camData = camera.GetUniversalAdditionalCameraData();
            camData.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            camData.antialiasingQuality = AntialiasingQuality.High;
            ReferenceShot.SetPose(camera, HeroEye, HeroTarget, HeroFov);

            LogLandmark(camera, "drone_body", drone.transform.position + Vector3.up * 0.14f);
            LogLandmark(camera, "pinch_target", pinchWorldTarget);
            LogLandmark(camera, "porthole", new Vector3(0.504f, 1.24f, -0.450f));
            LogLandmark(camera, "monitor", new Vector3(0.044f, 1.24f, -0.39f));
            LogLandmark(camera, "caged_lamp", new Vector3(-0.238f, 1.27f, -0.36f));
            LogLandmark(camera, "tool_organizer", new Vector3(-0.579f, 1.23f, -0.28f));
            LogLandmark(camera, "left_canister", new Vector3(0.575f, 0.92f, 0.040f));
            LogLandmark(camera, "yellow_case", new Vector3(-0.545f, 0.85f, -0.110f));
            LogLandmark(camera, "parts_tray", new Vector3(0.365f, 0.80f, 0.225f));
            LogLandmark(camera, "multimeter", new Vector3(0.435f, 0.86f, -0.165f));
            LogLandmark(camera, "mug", new Vector3(0.255f, 0.82f, -0.220f));
            LogLandmark(camera, "hand_wrist", hand.transform.position);

            ValidationUtility.RenderPng(camera, Path.Combine(screenshotDir, "reference08_same_angle.png"), ShotWidth, ShotHeight);

            ReferenceShot.Diagnostic(
                camera, screenshotDir, "reference08_diag_bay_module",
                new Vector3(0.06f, 1.13f, 0.32f),
                new Vector3(-0.08f, 1.02f, 0.03f),
                42f, ShotWidth, ShotHeight);

            ReferenceShot.Diagnostic(
                camera, screenshotDir, "reference08_diag_porthole_bench",
                new Vector3(0.26f, 1.18f, 0.62f),
                new Vector3(0.40f, 1.14f, -0.36f),
                52f, ShotWidth, ShotHeight);

            ReferenceShot.Diagnostic(
                camera, screenshotDir, "reference08_diag_parts_tools",
                new Vector3(0.06f, 1.18f, 0.60f),
                new Vector3(0.06f, 0.94f, -0.06f),
                58f, ShotWidth, ShotHeight);
        }

        // ---------------------------------------------------------------------
        // Scene Assembly & Reposing

        private static void ArrangeWorkbench(Transform bench)
        {
            foreach (var r in bench.GetComponentsInChildren<MeshRenderer>(true))
            {
                string path = ValidationUtility.TransformPath(r.transform).ToLowerInvariant();
                if (path.Contains("drone_cradle") ||
                    path.Contains("upgrade_module") ||
                    path.Contains("inspection_lamp") ||
                    path.Contains("hand_tools") ||
                    path.Contains("loose_hardware") ||
                    path.Contains("mug_blue_mark"))
                {
                    r.enabled = false;
                }
            }

            // Repose parts_tray clearly inside the lower-left frame angled toward camera.
            Transform tray = ValidationUtility.FindExactTransform(bench, "parts_tray");
            if (tray != null)
            {
                Bounds tb = ValidationUtility.HierarchyBounds(tray);
                ReposeBranchByBoundsBottom(tray, new Vector3(0.365f, 0.786f, 0.225f), Quaternion.Euler(0f, -18f, 0f), tb);
            }

            // Stand multimeter upright on the mid-left bench facing camera-right in taller portrait aspect.
            Transform meter = ValidationUtility.FindExactTransform(bench, "multimeter");
            if (meter != null)
            {
                Bounds mb = ValidationUtility.HierarchyBounds(meter);
                var pivot = new GameObject("multimeter_reposed_pivot").transform;
                pivot.SetParent(bench, false);
                pivot.position = mb.center;
                pivot.rotation = Quaternion.identity;
                meter.SetParent(pivot, true);
                pivot.localScale = new Vector3(0.88f, 1.0f, 1.25f);
                pivot.rotation = Quaternion.Euler(70f, -24f, 0f);
                Bounds nb = ValidationUtility.HierarchyBounds(pivot);
                pivot.position += new Vector3(0.435f - nb.center.x, 0.786f - nb.min.y, -0.165f - nb.center.z);
            }

            // Position ceramic mug cleanly between multimeter and open drone bay below porthole.
            Transform mug = ValidationUtility.FindExactTransform(bench, "mug");
            if (mug != null)
            {
                Bounds mg = ValidationUtility.HierarchyBounds(mug);
                ReposeBranchByBoundsBottom(mug, new Vector3(0.255f, 0.786f, -0.220f), Quaternion.Euler(0f, 165f, 0f), mg);
            }
        }

        private static void ReposeBranchByBoundsBottom(Transform branch, Vector3 targetBottomCenter, Quaternion rotation, Bounds initialBounds)
        {
            var pivot = new GameObject(branch.name + "_reposed_pivot").transform;
            pivot.SetParent(branch.parent, false);
            pivot.position = new Vector3(initialBounds.center.x, initialBounds.min.y, initialBounds.center.z);
            pivot.rotation = Quaternion.identity;
            branch.SetParent(pivot, true);
            pivot.SetPositionAndRotation(targetBottomCenter, rotation);
        }

        private static void HideSupersededDroneParts(Transform drone)
        {
            foreach (var r in drone.GetComponentsInChildren<MeshRenderer>(true))
            {
                string path = ValidationUtility.TransformPath(r.transform).ToLowerInvariant();
                if (path.Contains("/hatch") ||
                    path.Contains("/electronics") ||
                    path.Contains("drone_id_plate"))
                {
                    r.enabled = false;
                }
            }
        }

        private static void AlignCartridgeInPinch(
            Transform cartridgeTf,
            Transform rootTransform,
            Transform handTransform,
            Vector3 pinchWorldTarget,
            Quaternion handRot)
        {
            if (cartridgeTf == null)
            {
                Debug.LogWarning("[Scene08] pcb_cartridge subgroup not found in drone_upgrade_bay_kit");
                return;
            }

            cartridgeTf.SetParent(rootTransform, true);
            cartridgeTf.localScale = Vector3.one * 0.70f;

            Bounds idxBefore = ValidationUtility.HierarchyBounds(ValidationUtility.FindExactTransform(handTransform, "index_distal_cap"));
            Bounds thmBefore = ValidationUtility.HierarchyBounds(ValidationUtility.FindExactTransform(handTransform, "thumb_distal_cap"));
            Vector3 idxPos = idxBefore.center;
            Vector3 thmPos = thmBefore.center;
            Vector3 jawMid = (idxPos + thmPos) * 0.5f;
            Vector3 jawUp = (idxPos - thmPos).normalized;

            // Lock cartridge height (local +Y) between thumb & index pads, blue PCB (+X) protruding forward-left,
            // copper heatsink (-X) tucked cleanly inside the pinch jaws, front PCB face (+Z) facing camera.
            Vector3 cUp = jawUp;
            Vector3 cX = Vector3.ProjectOnPlane(handRot * Vector3.forward, cUp).normalized;
            Vector3 cZ = Vector3.Cross(cX, cUp).normalized;
            cartridgeTf.rotation = Quaternion.LookRotation(cZ, cUp);

            Transform hsTf = ValidationUtility.FindExactTransform(cartridgeTf, "heatsink");
            Vector3 hsCenter = hsTf != null ? ValidationUtility.HierarchyBounds(hsTf).center : ValidationUtility.HierarchyBounds(cartridgeTf).center;
            Vector3 gripPt = hsCenter + cX * 0.008f;
            cartridgeTf.position += jawMid - gripPt;

            // Log fingertip-to-cartridge clearances for diagnostic precision.
            Bounds cartBounds = ValidationUtility.HierarchyBounds(cartridgeTf);
            Bounds idxBounds = ValidationUtility.HierarchyBounds(ValidationUtility.FindExactTransform(handTransform, "index_distal_cap"));
            Bounds thmBounds = ValidationUtility.HierarchyBounds(ValidationUtility.FindExactTransform(handTransform, "thumb_distal_cap"));
            Bounds midBounds = ValidationUtility.HierarchyBounds(ValidationUtility.FindExactTransform(handTransform, "middle_distal_cap"));
            float idxGap = BoundsDistance(idxBounds, cartBounds);
            float thmGap = BoundsDistance(thmBounds, cartBounds);
            float midGap = BoundsDistance(midBounds, cartBounds);
            Debug.Log(
                $"[Scene08] pcb_cartridge center={ValidationUtility.Vec(cartBounds.center)} size={ValidationUtility.Vec(cartBounds.size)} | " +
                $"jawSpan={(idxPos - thmPos).magnitude * 1000f:0.0}mm | " +
                $"indexCap={ValidationUtility.Vec(idxBounds.center)} (gap={idxGap * 1000f:0.0}mm) | " +
                $"thumbCap={ValidationUtility.Vec(thmBounds.center)} (gap={thmGap * 1000f:0.0}mm) | " +
                $"midCap={ValidationUtility.Vec(midBounds.center)} (gap={midGap * 1000f:0.0}mm)");
            _ = pinchWorldTarget;
        }

        private static float BoundsDistance(Bounds a, Bounds b)
        {
            Vector3 d = new Vector3(
                Mathf.Max(0f, Mathf.Max(a.min.x - b.max.x, b.min.x - a.max.x)),
                Mathf.Max(0f, Mathf.Max(a.min.y - b.max.y, b.min.y - a.max.y)),
                Mathf.Max(0f, Mathf.Max(a.min.z - b.max.z, b.min.z - a.max.z)));
            return d.magnitude;
        }

        // ---------------------------------------------------------------------
        // Exterior Porthole Backdrop (Starfield + Earth + Ghost Fleet Station)

        private static void BuildPortholeBackdrop(GameObject root, SurfaceLibrary lib)
        {
            OrbitalBackdrop.CreateStarfieldDome(root, "scene08_starfield_dome", diameter: 2200f, layer: LayerBackdrop);

            // Sightline through porthole center (+0.504, 1.24, -0.450) from HeroEye (+0.14, 1.19, 0.72).
            OrbitalBackdrop.CreateEarthWithAtmosphere(
                root,
                "scene08_earth_backdrop",
                new Vector3(92f, -138f, -268f),
                Quaternion.Euler(86f, 18f, 0f),
                diameter: 280f,
                sunDirection: new Vector3(0.65f, 0.55f, 0.52f).normalized,
                mapTilingOffset: new Vector4(3.4f, 3.4f, 0.12f, 0.28f),
                baseTint: new Color(0.88f, 0.94f, 1.0f, 1f),
                innerIntensity: 1.15f,
                outerIntensity: 1.05f,
                layer: LayerBackdrop);

            var fleetRoot = new GameObject("scene08_ghost_fleet_station");
            fleetRoot.transform.SetParent(root.transform, false);
            fleetRoot.transform.position = new Vector3(16.5f, 5.8f, -52.5f);
            fleetRoot.transform.rotation = Quaternion.Euler(8f, -68f, -15f);

            var ringSegPrefab = ValidationUtility.LoadPrefab("ghost_ring_exterior_segment");
            Material spineIvory = MakeLitTextured("fleet_spine_ivory", lib.PaintedIvory.Albedo, 0.26f, 0.34f);
            SetBaseColor(spineIvory, new Color(0.76f, 0.74f, 0.69f, 1f));
            Material spineOchre = ValidationUtility.MakeMaterial("fleet_spine_ochre", new Color(0.78f, 0.46f, 0.09f, 1f), 0.14f, 0.36f);
            Material spineDark = ValidationUtility.MakeMaterial("fleet_spine_dark", new Color(0.20f, 0.22f, 0.24f, 1f), 0.72f, 0.40f);
            Material warmWin = ValidationUtility.MakeMaterial("fleet_warm_window", new Color(1.0f, 0.64f, 0.20f, 1f), 0f, 0.2f);
            warmWin.EnableKeyword("_EMISSION");
            SetEmissive(warmWin, new Color(1.0f, 0.54f, 0.14f) * 2.8f);

            // Central tapering spine running along local Z.
            var spine = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            spine.name = "fleet_spine_core";
            spine.transform.SetParent(fleetRoot.transform, false);
            spine.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            spine.transform.localPosition = new Vector3(0f, 0f, 12f);
            spine.transform.localScale = new Vector3(1.15f, 22f, 1.15f);
            StripColliderAndSet(spine, spineIvory);

            var spineBand = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            spineBand.name = "fleet_spine_ochre_band";
            spineBand.transform.SetParent(fleetRoot.transform, false);
            spineBand.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            spineBand.transform.localPosition = new Vector3(0f, 0f, -2.5f);
            spineBand.transform.localScale = new Vector3(1.22f, 2.2f, 1.22f);
            StripColliderAndSet(spineBand, spineOchre);

            // 2 full hero rings constructed from 6 x 60° instances of ghost_ring_exterior_segment
            float[] heroZs = { -5.5f, 2.5f };
            float[] heroScales = { 0.42f, 0.36f };
            for (int ri = 0; ri < heroZs.Length; ri++)
            {
                var ringPivot = new GameObject("fleet_hero_ring_" + ri).transform;
                ringPivot.SetParent(fleetRoot.transform, false);
                ringPivot.localPosition = new Vector3(0f, 0f, heroZs[ri]);
                ringPivot.localScale = Vector3.one * heroScales[ri];
                for (int si = 0; si < 6; si++)
                {
                    var seg = UnityEngine.Object.Instantiate(ringSegPrefab, ringPivot, false);
                    seg.name = "seg_" + si;
                    seg.transform.localRotation = Quaternion.Euler(0f, 0f, si * 60f);
                }
            }

            // 3 smaller receding rings down the distant spine for dramatic depth perspective.
            float[] farZs = { 10.5f, 17.5f, 24.5f };
            float[] farRadii = { 1.65f, 1.25f, 0.88f };
            for (int ri = 0; ri < farZs.Length; ri++)
            {
                var ringPivot = new GameObject("fleet_far_ring_" + ri).transform;
                ringPivot.SetParent(fleetRoot.transform, false);
                ringPivot.localPosition = new Vector3(0f, 0f, farZs[ri]);
                float r = farRadii[ri];
                const int segs = 14;
                float segLen = 2f * r * Mathf.Tan(Mathf.PI / segs) * 1.08f;
                for (int si = 0; si < segs; si++)
                {
                    float a = si * (360f / segs);
                    float rad = a * Mathf.Deg2Rad;
                    var block = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    block.transform.SetParent(ringPivot, false);
                    block.transform.localPosition = new Vector3(Mathf.Cos(rad) * r, Mathf.Sin(rad) * r, 0f);
                    block.transform.localRotation = Quaternion.Euler(0f, 0f, a);
                    block.transform.localScale = new Vector3(0.28f, segLen, 0.34f);
                    StripColliderAndSet(block, si % 3 == 0 ? spineDark : spineIvory);
                }
                for (int sp = 0; sp < 4; sp++)
                {
                    var spoke = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    spoke.transform.SetParent(ringPivot, false);
                    spoke.transform.localRotation = Quaternion.Euler(0f, 0f, sp * 45f);
                    spoke.transform.localScale = new Vector3(r * 2f, 0.08f, 0.08f);
                    StripColliderAndSet(spoke, spineDark);
                }
            }

            // Tiny lit warm window specks along the foreground spine.
            for (int i = 0; i < 6; i++)
            {
                var win = GameObject.CreatePrimitive(PrimitiveType.Cube);
                win.transform.SetParent(fleetRoot.transform, false);
                win.transform.localPosition = new Vector3(-0.58f, 0.14f * ((i % 2) * 2 - 1), -4.2f + i * 2.1f);
                win.transform.localScale = new Vector3(0.08f, 0.08f, 0.22f);
                StripColliderAndSet(win, warmWin);
            }

            ValidationUtility.SetLayerRecursively(fleetRoot, LayerBackdrop);
        }

        private static void StripColliderAndSet(GameObject go, Material mat)
        {
            var col = go.GetComponent<Collider>();
            if (col != null) UnityEngine.Object.DestroyImmediate(col);
            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;
        }

        // ---------------------------------------------------------------------
        // Weathered Materials & Procedural Graphics

        private static SurfaceLibrary BuildSurfaceLibrary()
        {
            return new SurfaceLibrary
            {
                PaintedIvory = ValidationMaterials.BuildWornEnamelSet(512, chippedLocker: false),
                WornSteel = ValidationMaterials.BuildScratchedSteelSet(512, isFloor: false),
                YellowEnamel = ValidationMaterials.BuildPaintedMetalSet(256, metal: 0.12f, smooth: 0.24f),
                Canvas = ValidationMaterials.BuildFineCanvasSet(256, grimeAmp: 0.26f, smooth: 0.12f, bump: 0.85f),
                Rubber = ValidationMaterials.BuildNoiseSet(256, amp: 0.20f, metal: 0.02f, smooth: 0.16f, uvScale: 4f, bump: 0.35f),
                ChippedIvoryAlb = CreateChippedIvoryAlbedo(512),
                ChippedIvoryNrm = ValidationMaterials.CreateWeatheredNormal(512, 7213, 1.45f),
                WeatheredOchreAlb = ValidationMaterials.CreateWeatheredPaintAlbedo(512, new Color(0.68f, 0.50f, 0.18f), new Color(0.24f, 0.18f, 0.10f), 8431, 0.88f),
                CopperAlb = ValidationMaterials.CreateBrushedMetalAlbedo(256, new Color(0.95f, 0.56f, 0.30f), new Color(0.55f, 0.22f, 0.08f), 8111),
                CopperNrm = ValidationMaterials.CreateBrushedNormal(256, 8111, 0.9f),
                CeramicAlb = ValidationMaterials.CreateWeatheredPaintAlbedo(256, new Color(0.84f, 0.82f, 0.76f), new Color(0.38f, 0.27f, 0.18f), 3923, 0.65f),
                CuttingMatAlb = CreateCuttingMatAlbedo(1024, 640),
                CuttingMatNrm = ValidationMaterials.CreateWeatheredNormal(256, 6701, 0.28f),
                MonitorScreenTex = CreateMonitorSchematicTexture(640, 448),
                HatchDiagramTex = CreateHatchDiagramTexture(640, 420),
                PcbCardTex = CreatePcbCardTexture(512, 320, emissive: false),
                PcbCardEmission = CreatePcbCardTexture(512, 320, emissive: true),
                HalogenLensTex = CreateHalogenLensTexture(256),
                MultimeterDialTex = CreateMultimeterDialTexture(512, 320),
                Ut4DecalTex = CreateUt4DecalTexture(512, 320),
                PlanetEmblemTex = CreatePlanetEmblemTexture(256, 256),
            };
        }

        private static void ApplyWorkshopMaterials(GameObject targetRoot, SurfaceLibrary lib, BoxProjection boxUv)
        {
            var cache = new Dictionary<(Material src, string cls), Material>();
            foreach (var r in targetRoot.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (!r.enabled) continue;
                string path = ValidationUtility.TransformPath(r.transform).ToLowerInvariant();
                if (path.Contains("eva_gloved_hand") ||
                    path.Contains("porthole_glazing") ||
                    path.Contains("monitor_screen") ||
                    path.Contains("hatch_inner_diagram") ||
                    path.Contains("pcb_cartridge_board") ||
                    path.Contains("cutting_mat") ||
                    path.Contains("multimeter_screen"))
                    continue;

                var filter = r.GetComponent<MeshFilter>();
                bool hasUv0 = filter != null && filter.sharedMesh != null && HasValidUv0(filter.sharedMesh);
                bool anyReplaced = false;
                var srcMats = r.sharedMaterials;
                var dstMats = new Material[srcMats.Length];
                float projScale = path.Contains("bulkhead") ? 0.8f : path.Contains("drone") ? 2.4f : 2.0f;

                for (int i = 0; i < srcMats.Length; i++)
                {
                    Material src = srcMats[i];
                    dstMats[i] = src;
                    if (src == null) continue;
                    string mn = src.name.ToLowerInvariant();
                    if (IsEmissiveMaterial(src, 0.02f) || mn.Contains("emissive") || mn.Contains("led") || mn.Contains("headlamp") || mn.Contains("filament"))
                        continue;

                    string cls = mn.Contains("conduit_copper") ? "oxidized_bronze"
                        : mn.Contains("copper") || mn.Contains("gold") ? "copper"
                        : mn.Contains("porthole_flange") || mn.Contains("porthole_lip") ? "porthole_steel"
                        : mn.Contains("canvas") || mn.Contains("webbing") ? "canvas"
                        : mn.Contains("rubber") || mn.Contains("gasket") || mn.Contains("cable") || mn.Contains("tread") ? "rubber"
                        : mn.Contains("yellow") || mn.Contains("ochre") ? "yellow"
                        : mn.Contains("ceramic") || mn.Contains("mug") ? "ceramic"
                        : mn.Contains("ivory") ? "ivory"
                        : mn.Contains("anodized_blue") || mn.Contains("joint_accent") ? "anodized_blue"
                        : "steel";

                    var key = (src, cls);
                    if (!cache.TryGetValue(key, out Material variant))
                    {
                        variant = BuildClassMaterial(src, cls, lib);
                        cache[key] = variant;
                    }
                    dstMats[i] = variant;
                    anyReplaced = true;
                }

                if (anyReplaced)
                    r.sharedMaterials = dstMats;
                if (!hasUv0 && filter != null && filter.sharedMesh != null)
                    boxUv.ApplyLocal(r, projScale);
            }
        }

        private static Material BuildClassMaterial(Material src, string cls, SurfaceLibrary lib)
        {
            var m = new Material(src) { name = src.name + "_" + cls };
            Color col = ReadBaseColor(src, Color.white);
            Vector2 sc = Vector2.one;
            Vector4 st = new Vector4(1f, 1f, 0f, 0f);
            m.EnableKeyword("_TEXTURE_TRANSFORM");

            switch (cls)
            {
                case "ivory":
                    SetBaseColor(m, new Color(0.92f, 0.90f, 0.86f, 1f));
                    SetMetallic(m, Mathf.Min(ReadMetallic(src, 0.16f), 0.16f));
                    SetSmoothness(m, 0.22f);
                    BindGltfTexture(m, "baseColorTexture", lib.ChippedIvoryAlb, sc, Vector2.zero, st);
                    BindGltfTexture(m, "normalTexture", lib.ChippedIvoryNrm, sc, Vector2.zero, st);
                    SetFloatIfPresent(m, "normalTexture_scale", 0.88f);
                    break;
                case "steel":
                    SetBaseColor(m, new Color(Mathf.Max(col.r, 0.26f), Mathf.Max(col.g, 0.27f), Mathf.Max(col.b, 0.27f), col.a));
                    SetMetallic(m, Mathf.Clamp(ReadMetallic(src, 0.82f), 0.65f, 0.94f));
                    SetSmoothness(m, Mathf.Clamp(ReadSmoothness(src, 0.60f), 0.36f, 0.72f));
                    BindGltfTexture(m, "baseColorTexture", lib.WornSteel.Albedo, sc, Vector2.zero, st);
                    BindGltfTexture(m, "normalTexture", lib.WornSteel.Normal, sc, Vector2.zero, st);
                    SetFloatIfPresent(m, "normalTexture_scale", 0.45f);
                    break;
                case "porthole_steel":
                    SetBaseColor(m, new Color(0.36f, 0.35f, 0.33f, 1f));
                    SetMetallic(m, 0.74f);
                    SetSmoothness(m, 0.40f);
                    BindGltfTexture(m, "baseColorTexture", lib.WornSteel.Albedo, sc, Vector2.zero, st);
                    BindGltfTexture(m, "normalTexture", lib.WornSteel.Normal, sc, Vector2.zero, st);
                    SetFloatIfPresent(m, "normalTexture_scale", 0.58f);
                    break;
                case "oxidized_bronze":
                    SetBaseColor(m, new Color(0.42f, 0.30f, 0.20f, 1f));
                    SetMetallic(m, 0.68f);
                    SetSmoothness(m, 0.42f);
                    BindGltfTexture(m, "baseColorTexture", lib.WornSteel.Albedo, sc, Vector2.zero, st);
                    BindGltfTexture(m, "normalTexture", lib.CopperNrm, sc, Vector2.zero, st);
                    SetFloatIfPresent(m, "normalTexture_scale", 0.48f);
                    break;
                case "copper":
                    SetBaseColor(m, col);
                    SetMetallic(m, 0.92f);
                    SetSmoothness(m, 0.68f);
                    BindGltfTexture(m, "baseColorTexture", lib.CopperAlb, sc, Vector2.zero, st);
                    BindGltfTexture(m, "normalTexture", lib.CopperNrm, sc, Vector2.zero, st);
                    SetFloatIfPresent(m, "normalTexture_scale", 0.55f);
                    break;
                case "yellow":
                    SetBaseColor(m, Color.white);
                    SetMetallic(m, 0.08f);
                    SetSmoothness(m, 0.24f);
                    BindGltfTexture(m, "baseColorTexture", lib.WeatheredOchreAlb, sc, Vector2.zero, st);
                    BindGltfTexture(m, "normalTexture", lib.ChippedIvoryNrm, sc, Vector2.zero, st);
                    SetFloatIfPresent(m, "normalTexture_scale", 0.62f);
                    break;
                case "canvas":
                    SetBaseColor(m, col);
                    SetMetallic(m, 0f);
                    SetSmoothness(m, 0.12f);
                    Vector2 csc = new Vector2(3f, 3f);
                    BindGltfTexture(m, "baseColorTexture", lib.Canvas.Albedo, csc, Vector2.zero, new Vector4(3f, 3f, 0f, 0f));
                    BindGltfTexture(m, "normalTexture", lib.Canvas.Normal, csc, Vector2.zero, new Vector4(3f, 3f, 0f, 0f));
                    SetFloatIfPresent(m, "normalTexture_scale", 0.72f);
                    break;
                case "rubber":
                    SetBaseColor(m, col);
                    SetMetallic(m, 0.02f);
                    SetSmoothness(m, 0.16f);
                    BindGltfTexture(m, "baseColorTexture", lib.Rubber.Albedo, sc, Vector2.zero, st);
                    BindGltfTexture(m, "normalTexture", lib.Rubber.Normal, sc, Vector2.zero, st);
                    SetFloatIfPresent(m, "normalTexture_scale", 0.35f);
                    break;
                case "ceramic":
                    SetBaseColor(m, col);
                    SetMetallic(m, 0f);
                    SetSmoothness(m, 0.48f);
                    BindGltfTexture(m, "baseColorTexture", lib.CeramicAlb, sc, Vector2.zero, st);
                    break;
                case "anodized_blue":
                    SetBaseColor(m, col);
                    SetMetallic(m, 0.78f);
                    SetSmoothness(m, 0.56f);
                    BindGltfTexture(m, "normalTexture", lib.WornSteel.Normal, new Vector2(2f, 2f), Vector2.zero, new Vector4(2f, 2f, 0f, 0f));
                    SetFloatIfPresent(m, "normalTexture_scale", 0.30f);
                    break;
            }
            return m;
        }

        private static void ApplyCuttingMatGrid(Transform bench, SurfaceLibrary lib)
        {
            Transform matTf = ValidationUtility.FindExactTransform(bench, "cutting_mat");
            if (matTf == null) return;
            foreach (var r in matTf.GetComponentsInChildren<MeshRenderer>(true))
            {
                var filter = r.GetComponent<MeshFilter>();
                if (filter == null || filter.sharedMesh == null) continue;
                var mesh = UnityEngine.Object.Instantiate(filter.sharedMesh);
                var verts = mesh.vertices;
                Bounds b = mesh.bounds;
                var uv = new Vector2[verts.Length];
                for (int i = 0; i < verts.Length; i++)
                {
                    uv[i] = new Vector2(
                        Mathf.InverseLerp(b.min.x, b.max.x, verts[i].x),
                        Mathf.InverseLerp(b.min.z, b.max.z, verts[i].z));
                }
                mesh.uv = uv;
                mesh.RecalculateTangents();
                filter.sharedMesh = mesh;
                r.sharedMaterial = MakeLitPbr("cutting_mat_grid_mat", lib.CuttingMatAlb, lib.CuttingMatNrm, null, 0f, 0.22f, 0.35f);
            }
        }

        private static void ApplyMultimeterDial(Transform bench, SurfaceLibrary lib)
        {
            Transform screenTf = ValidationUtility.FindExactTransform(bench, "multimeter_screen");
            if (screenTf == null) return;
            foreach (var r in screenTf.GetComponentsInChildren<MeshRenderer>(true))
            {
                RemapTopFaceUv(r, Vector3.up);
                var mat = MakeLitTextured("multimeter_dial_face_mat", lib.MultimeterDialTex, 0f, 0.35f);
                mat.EnableKeyword("_EMISSION");
                mat.SetTexture("_EmissionMap", lib.MultimeterDialTex);
                mat.SetColor("_EmissionColor", new Color(0.18f, 0.16f, 0.12f, 1f));
                r.sharedMaterial = mat;
            }
        }

        private static void ApplyPortholeAndMonitor(Transform bulkhead, SurfaceLibrary lib)
        {
            Transform glassTf = ValidationUtility.FindExactTransform(bulkhead, "porthole_glazing_disk");
            if (glassTf != null)
            {
                foreach (var r in glassTf.GetComponentsInChildren<MeshRenderer>(true))
                {
                    var glass = MakeTransparentLit("porthole_glass_mat", new Color(0.68f, 0.84f, 0.96f, 0.08f), 0.05f, 0.94f);
                    r.sharedMaterial = glass;
                    r.shadowCastingMode = ShadowCastingMode.Off;
                    r.receiveShadows = false;
                }
            }

            Transform monTf = ValidationUtility.FindExactTransform(bulkhead, "monitor_screen_panel");
            if (monTf != null)
            {
                // Seat monitor_screen_panel cleanly proud of monitor_housing front face (r_in - 0.071)
                // while remaining recessed 4 mm inside the raised dark bezel face (r_in - 0.080).
                monTf.position += (Quaternion.Euler(0f, -1.2f, 0f) * Vector3.forward) * 0.011f;
                foreach (var r in monTf.GetComponentsInChildren<MeshRenderer>(true))
                {
                    RemapFrontFaceUv(r, r.transform.InverseTransformDirection((HeroEye - r.bounds.center).normalized));
                    var mat = MakeLitTextured("monitor_schematic_ui_mat", lib.MonitorScreenTex, 0f, 0.72f);
                    SetBaseColor(mat, new Color(0.10f, 0.16f, 0.20f, 1f));
                    mat.EnableKeyword("_EMISSION");
                    mat.SetTexture("_EmissionMap", lib.MonitorScreenTex);
                    mat.SetColor("_EmissionColor", new Color(0.85f, 1.0f, 1.10f, 1f));
                    r.sharedMaterial = mat;
                    r.shadowCastingMode = ShadowCastingMode.Off;
                }
            }
        }

        private static void ApplyLampVisuals(Transform bulkhead)
        {
            Transform emitter = ValidationUtility.FindExactTransform(bulkhead, "emitter");
            if (emitter == null) return;
            foreach (var r in emitter.GetComponentsInChildren<MeshRenderer>(true))
            {
                string n = r.name.ToLowerInvariant();
                if (n.Contains("bulb"))
                {
                    var m = ValidationUtility.MakeMaterial("caged_lamp_bulb_mat", new Color(1.0f, 0.70f, 0.30f, 1f), 0f, 0.86f);
                    m.EnableKeyword("_EMISSION");
                    SetEmissive(m, new Color(1.0f, 0.62f, 0.22f) * 2.4f);
                    r.sharedMaterial = m;
                    r.shadowCastingMode = ShadowCastingMode.Off;

                    // Soft additive halo glow billboard at bulb center.
                    var flare = GameObject.CreatePrimitive(PrimitiveType.Quad);
                    flare.name = "caged_lamp_glow_halo";
                    flare.transform.SetParent(r.transform, false);
                    flare.transform.position = r.bounds.center;
                    flare.transform.rotation = Quaternion.LookRotation(r.bounds.center - HeroEye, Vector3.up);
                    flare.transform.localScale = Vector3.one * 0.24f;
                    UnityEngine.Object.DestroyImmediate(flare.GetComponent<Collider>());
                    var fmr = flare.GetComponent<MeshRenderer>();
                    var fmat = ValidationVolumetrics.BuildLensFlareMaterial();
                    SetBaseColor(fmat, new Color(1.0f, 0.62f, 0.24f, 0.42f));
                    fmr.sharedMaterial = fmat;
                    fmr.shadowCastingMode = ShadowCastingMode.Off;
                    fmr.receiveShadows = false;
                }
                else if (n.Contains("filament"))
                {
                    var m = ValidationUtility.MakeMaterial("caged_lamp_filament_mat", new Color(1.0f, 0.96f, 0.78f, 1f), 0f, 0.9f);
                    m.EnableKeyword("_EMISSION");
                    SetEmissive(m, new Color(1.0f, 0.88f, 0.54f) * 6.5f);
                    r.sharedMaterial = m;
                    r.shadowCastingMode = ShadowCastingMode.Off;
                }
            }
        }

        private static void ApplyHatchDiagram(Transform bayKit, SurfaceLibrary lib)
        {
            Transform plate = ValidationUtility.FindExactTransform(bayKit, "hatch_inner_diagram_plate");
            if (plate == null) return;
            foreach (var r in plate.GetComponentsInChildren<MeshRenderer>(true))
            {
                RemapFrontFaceUv(r, r.transform.InverseTransformDirection((HeroEye - r.bounds.center).normalized));
                var mat = MakeLitTextured("hatch_diagram_mat", lib.HatchDiagramTex, 0.14f, 0.30f);
                r.sharedMaterial = mat;
            }
        }

        private static void ApplyPcbCartridgeSurface(Transform bayKit, SurfaceLibrary lib)
        {
            Transform board = ValidationUtility.FindExactTransform(bayKit, "pcb_cartridge_board");
            if (board == null) return;
            foreach (var r in board.GetComponentsInChildren<MeshRenderer>(true))
            {
                RemapFrontFaceUv(r, r.transform.InverseTransformDirection((HeroEye - r.bounds.center).normalized));
                var mat = MakeLitTextured("pcb_cartridge_face_mat", lib.PcbCardTex, 0.18f, 0.72f);
                mat.EnableKeyword("_EMISSION");
                mat.SetTexture("_EmissionMap", lib.PcbCardEmission);
                mat.SetColor("_EmissionColor", new Color(0.32f, 0.88f, 1.85f, 1f));
                r.sharedMaterial = mat;
            }
        }

        private static void AddDroneUt4Decal(Transform drone, SurfaceLibrary lib)
        {
            // Viewer-left side armor plate is at Sculta (-0.214, 0, 0.205) -> Unity (+0.214, 0.205, 0).
            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = "drone_ut4_stencil_decal";
            quad.transform.SetParent(drone, false);
            quad.transform.localPosition = new Vector3(0.2235f, 0.208f, 0.004f);
            quad.transform.localRotation = Quaternion.Euler(0f, -90f, 0f);
            quad.transform.localScale = new Vector3(0.185f, 0.105f, 1f);
            UnityEngine.Object.DestroyImmediate(quad.GetComponent<Collider>());
            var mat = MakeTransparentUnlit("ut4_decal_mat", Color.white, lib.Ut4DecalTex, additive: false, doubleSided: true);
            var mr = quad.GetComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = true;
        }

        private static void AddPlanetEmblems(Transform bench, Transform bulkhead, SurfaceLibrary lib)
        {
            var decalMat = MakeTransparentUnlit("planet_emblem_mat", new Color(1f, 1f, 1f, 0.90f), lib.PlanetEmblemTex, doubleSided: true);

            // Emblem on front face of coffee mug.
            Transform mug = ValidationUtility.FindExactTransform(bench, "mug");
            if (mug != null)
            {
                Bounds mb = ValidationUtility.HierarchyBounds(mug);
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
                q.name = "mug_planet_emblem";
                q.transform.SetParent(bench, false);
                Vector3 toCam = (HeroEye - mb.center);
                toCam.y = 0f;
                toCam.Normalize();
                q.transform.position = new Vector3(mb.center.x, mb.center.y - 0.002f, mb.center.z) + toCam * 0.0365f;
                q.transform.rotation = Quaternion.LookRotation(-toCam, Vector3.up);
                q.transform.localScale = new Vector3(0.036f, 0.036f, 1f);
                UnityEngine.Object.DestroyImmediate(q.GetComponent<Collider>());
                var mr = q.GetComponent<MeshRenderer>();
                mr.sharedMaterial = decalMat;
                mr.shadowCastingMode = ShadowCastingMode.Off;
            }

            // Emblem on front face of brushed-steel canister on left.
            Transform canister = ValidationUtility.FindExactTransform(bulkhead, "canister_body");
            if (canister != null)
            {
                Bounds cb = ValidationUtility.HierarchyBounds(canister);
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
                q.name = "canister_planet_emblem";
                q.transform.SetParent(bulkhead, false);
                Vector3 toCam = (HeroEye - cb.center);
                toCam.y = 0f;
                toCam.Normalize();
                q.transform.position = new Vector3(cb.center.x, cb.center.y + 0.008f, cb.center.z) + toCam * 0.0505f;
                q.transform.rotation = Quaternion.LookRotation(-toCam, Vector3.up);
                q.transform.localScale = new Vector3(0.050f, 0.050f, 1f);
                UnityEngine.Object.DestroyImmediate(q.GetComponent<Collider>());
                var mr = q.GetComponent<MeshRenderer>();
                mr.sharedMaterial = decalMat;
                mr.shadowCastingMode = ShadowCastingMode.Off;
            }
        }

        private static void AddDroneHeadlightCones(Transform drone, SurfaceLibrary lib)
        {
            Shader beamShader = ValidationVolumetrics.EnsureVolumetricBeamShader();
            Texture2D noise = ValidationVolumetrics.CreateBeamNoiseTexture();
            var housingMat = ValidationUtility.MakeMaterial("drone_lamp_bezel_gunmetal", new Color(0.08f, 0.085f, 0.09f, 1f), 0.78f, 0.36f);
            foreach (var r in drone.GetComponentsInChildren<MeshRenderer>(true))
            {
                string n = r.name.ToLowerInvariant();
                if (n.Contains("lamp_housing"))
                {
                    r.sharedMaterial = housingMat;
                    continue;
                }
                if (!n.Contains("headlamp_lens")) continue;

                // Recess halogen lens cleanly inside the darker gunmetal bezel ring.
                r.transform.position -= drone.forward * 0.006f;
                RemapFrontFaceUv(r, r.transform.InverseTransformDirection(drone.forward));
                var m = MakeLitTextured("drone_headlamp_halogen_mat", lib.HalogenLensTex, 0.05f, 0.88f);
                m.EnableKeyword("_EMISSION");
                m.SetTexture("_EmissionMap", lib.HalogenLensTex);
                m.SetColor("_EmissionColor", new Color(1.95f, 1.32f, 0.58f, 1f));
                r.sharedMaterial = m;
                r.shadowCastingMode = ShadowCastingMode.Off;

                var coneAnchor = new GameObject(r.name + "_beam_anchor").transform;
                coneAnchor.SetParent(r.transform, false);
                coneAnchor.position = r.bounds.center;
                coneAnchor.rotation = drone.rotation;
                ValidationVolumetrics.CreateVolumetricBeamCone(
                    coneAnchor, "headlamp_cone", beamShader, noise,
                    r0: 0.017f, r1: 0.080f, len: 0.25f,
                    edgePower: 2.5f, axialPower: 2.2f, intensity: 0.20f,
                    color: new Color(1.0f, 0.70f, 0.30f), localStartZ: 0.008f);
            }
        }

        // ---------------------------------------------------------------------
        // Lighting (0 URP additional shadow-atlas warnings)

        private static void SetupLighting(GameObject root, Transform bulkhead, Transform drone, Vector3 pinchWorld)
        {
            // 1. Exterior orbital sunlight ONLY on LayerBackdrop (no shadows).
            ValidationUtility.AddDirectionalLight(
                root, "exterior_porthole_sun",
                Quaternion.Euler(34f, -142f, 0f),
                new Color(1.0f, 0.95f, 0.86f), 2.35f,
                shadows: false, cullingMask: 1 << LayerBackdrop);

            // 2. Soft workshop directional key/fill (single directional shadow caster).
            var keyDir = ValidationUtility.AddDirectionalLight(
                root, "workshop_soft_key",
                Quaternion.Euler(46f, -32f, 0f),
                new Color(1.0f, 0.86f, 0.68f), 0.42f,
                shadows: true, shadowStrength: 0.48f, cullingMask: ~(1 << LayerBackdrop));
            RenderSettings.sun = keyDir;

            // 3. Caged bulkhead work lamp — single additional shadow-casting Spot light.
            Vector3 lampPos = new Vector3(-0.238f, 1.25f, -0.34f);
            Transform emitter = ValidationUtility.FindExactTransform(bulkhead, "emitter");
            if (emitter != null)
                lampPos = ValidationUtility.HierarchyBounds(emitter).center + new Vector3(0f, -0.02f, 0.05f);
            ValidationUtility.AddSpotLight(
                root, "caged_lamp_hero_spot",
                lampPos, drone.position + new Vector3(-0.04f, 0.14f, 0.06f),
                range: 2.8f, spotAngle: 108f, innerSpotAngle: 56f, intensity: 2.45f,
                color: new Color(1.0f, 0.66f, 0.30f), shadows: true, shadowStrength: 0.80f,
                cullingMask: ~(1 << LayerBackdrop));

            // 4. Twin drone headlight pool onto cutting mat (no shadows).
            Vector3 headOrigin = drone.TransformPoint(new Vector3(0f, 0.20f, 0.21f));
            Vector3 headAim = drone.TransformPoint(new Vector3(0f, 0.04f, 0.65f));
            ValidationUtility.AddSpotLight(
                root, "drone_headlights_spot",
                headOrigin, headAim,
                range: 1.35f, spotAngle: 78f, innerSpotAngle: 34f, intensity: 1.25f,
                color: new Color(1.0f, 0.70f, 0.32f), shadows: false,
                cullingMask: ~(1 << LayerBackdrop));

            // 5. Non-shadow Point practicals ONLY (zero additional shadow-atlas pressure).
            ValidationUtility.AddPointLight(root, "caged_lamp_wall_spill", lampPos + Vector3.forward * 0.06f, 1.25f, 0.88f, new Color(1.0f, 0.60f, 0.22f), shadows: false);
            ValidationUtility.AddPointLight(root, "porthole_earthshine_bounce", new Vector3(0.49f, 1.18f, -0.26f), 1.45f, 0.78f, new Color(0.36f, 0.64f, 1.0f), shadows: false);
            ValidationUtility.AddPointLight(root, "pcb_cartridge_blue_glow", pinchWorld + new Vector3(0.03f, -0.02f, 0.05f), 0.36f, 0.28f, new Color(0.16f, 0.62f, 1.0f), shadows: false);
            ValidationUtility.AddPointLight(root, "bay_status_green_glow", drone.TransformPoint(new Vector3(0f, 0.34f, 0.06f)), 0.13f, 0.14f, new Color(0.24f, 1.0f, 0.42f), shadows: false);
            ValidationUtility.AddPointLight(root, "eva_sleeve_warm_fill", new Vector3(-0.34f, 1.04f, 0.44f), 0.90f, 0.12f, new Color(1.0f, 0.84f, 0.66f), shadows: false);
            ValidationUtility.AddPointLight(root, "parts_tray_fill", new Vector3(0.34f, 1.02f, 0.18f), 0.85f, 0.52f, new Color(1.0f, 0.88f, 0.72f), shadows: false);
        }

        // ---------------------------------------------------------------------
        // UV Remap Helpers

        private static bool HasValidUv0(Mesh mesh)
        {
            var uvs = mesh.uv;
            if (uvs == null || uvs.Length != mesh.vertexCount) return false;
            for (int i = 0; i < uvs.Length; i++)
                if (uvs[i].sqrMagnitude > 1e-8f) return true;
            return false;
        }

        private static void RemapFrontFaceUv(MeshRenderer r, Vector3 localFaceDir)
        {
            var filter = r.GetComponent<MeshFilter>();
            if (filter == null || filter.sharedMesh == null) return;
            var mesh = UnityEngine.Object.Instantiate(filter.sharedMesh);
            var verts = mesh.vertices;
            var norms = mesh.normals;
            Bounds b = mesh.bounds;
            Vector3 d = localFaceDir.sqrMagnitude > 1e-6f ? localFaceDir.normalized : Vector3.forward;

            // Pick dominant face axis from viewer direction to map screen upright regardless of glTF transform.
            Vector3 up = Mathf.Abs(d.y) > 0.8f ? Vector3.forward : Vector3.up;
            Vector3 right = Vector3.Cross(up, d).normalized;
            up = Vector3.Cross(d, right).normalized;

            float minU = 1e9f, maxU = -1e9f, minV = 1e9f, maxV = -1e9f;
            for (int i = 0; i < verts.Length; i++)
            {
                Vector3 rel = verts[i] - b.center;
                float u = Vector3.Dot(rel, right);
                float v = Vector3.Dot(rel, up);
                minU = Mathf.Min(minU, u); maxU = Mathf.Max(maxU, u);
                minV = Mathf.Min(minV, v); maxV = Mathf.Max(maxV, v);
            }

            var uv = new Vector2[verts.Length];
            for (int i = 0; i < verts.Length; i++)
            {
                Vector3 n = i < norms.Length ? norms[i] : d;
                if (Vector3.Dot(n, d) > 0.45f)
                {
                    Vector3 rel = verts[i] - b.center;
                    uv[i] = new Vector2(
                        1f - Mathf.InverseLerp(minU, maxU, Vector3.Dot(rel, right)),
                        Mathf.InverseLerp(minV, maxV, Vector3.Dot(rel, up)));
                }
                else
                {
                    uv[i] = new Vector2(0.02f, 0.02f);
                }
            }
            mesh.uv = uv;
            mesh.RecalculateTangents();
            filter.sharedMesh = mesh;
        }

        private static void RemapTopFaceUv(MeshRenderer r, Vector3 localUpDir)
        {
            var filter = r.GetComponent<MeshFilter>();
            if (filter == null || filter.sharedMesh == null) return;
            var mesh = UnityEngine.Object.Instantiate(filter.sharedMesh);
            var verts = mesh.vertices;
            Bounds b = mesh.bounds;
            var uv = new Vector2[verts.Length];
            for (int i = 0; i < verts.Length; i++)
            {
                uv[i] = new Vector2(
                    Mathf.InverseLerp(b.min.x, b.max.x, verts[i].x),
                    Mathf.InverseLerp(b.min.z, b.max.z, verts[i].z));
            }
            mesh.uv = uv;
            mesh.RecalculateTangents();
            filter.sharedMesh = mesh;
            _ = localUpDir;
        }

        private static void LogLandmark(Camera camera, string label, Vector3 pos)
        {
            Vector3 vp = camera.WorldToViewportPoint(pos);
            Debug.Log($"[Scene08] vp {label}: world={ValidationUtility.Vec(pos)} vp={ValidationUtility.Vec(vp)}");
        }

        // ---------------------------------------------------------------------
        // Procedural Textures (Unity-native graphics, no reference projection)

        private static Texture2D CreateCuttingMatAlbedo(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true, false)
            {
                name = "cutting_mat_grid",
                wrapMode = TextureWrapMode.Clamp,
                anisoLevel = 8
            };
            var px = new Color32[w * h];
            Color baseGreen = new Color(0.11f, 0.25f, 0.20f);
            Color grimeCol = new Color(0.06f, 0.13f, 0.11f);
            Color lineCol = new Color(0.56f, 0.72f, 0.62f);

            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float u = x / (float)(w - 1);
                float v = y / (float)(h - 1);
                float wear = Fbm01(u * 4f, v * 4f, 4421);
                float centerWear = Mathf.Exp(-((u - 0.5f) * (u - 0.5f) * 6f + (v - 0.5f) * (v - 0.5f) * 8f));
                Color c = Color.Lerp(baseGreen, grimeCol, Mathf.Clamp01(wear * 0.45f + centerWear * 0.28f));

                int gx = x % 24;
                int gy = y % 24;
                int mx = x % 120;
                int my = y % 120;
                bool border = x > 28 && x < w - 28 && y > 28 && y < h - 28;
                bool onBorder = (Mathf.Abs(x - 28) <= 2 || Mathf.Abs(x - (w - 28)) <= 2) && y >= 28 && y <= h - 28
                             || (Mathf.Abs(y - 28) <= 2 || Mathf.Abs(y - (h - 28)) <= 2) && x >= 28 && x <= w - 28;
                float grid = 0f;
                if (onBorder) grid = 0.85f;
                else if (border && (mx == 0 || my == 0)) grid = 0.68f;
                else if (border && (gx == 0 || gy == 0)) grid = 0.28f;

                c = Color.Lerp(c, lineCol, grid * (1f - centerWear * 0.25f));
                px[y * w + x] = new Color(c.r, c.g, c.b, 1f);
            }
            tex.SetPixels32(px);
            tex.Apply(true, false);
            return tex;
        }

        private static Texture2D CreateChippedIvoryAlbedo(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true, false)
            {
                name = "chipped_ivory_armor",
                wrapMode = TextureWrapMode.Repeat,
                anisoLevel = 8
            };
            var px = new Color32[size * size];
            Color baseIvory = new Color(0.84f, 0.81f, 0.74f);
            Color grimeCol = new Color(0.34f, 0.28f, 0.22f);
            Color chipMetal = new Color(0.16f, 0.17f, 0.18f);
            for (int y = 0; y < size; y++)
            {
                float v = y / (float)size;
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;
                    float wu = u + (Fbm01(u * 2f, v * 2f, 7201) - 0.5f) * 0.08f;
                    float blotch = Fbm01(wu * 3f, v * 3f, 7213);
                    float streak = TileableNoise(wu * 28f, v * 4f, 28, 4, 7229);
                    float drip = SmoothRange(0.64f, 0.88f, streak) * 0.48f;
                    float fine = TileableNoise(u * 64f, v * 64f, 64, 64, 7243);
                    float edge = Mathf.Min(Mathf.Min(u, 1f - u), Mathf.Min(v, 1f - v));
                    float edgeWear = (1f - SmoothRange(0.0f, 0.14f, edge));
                    float chipNoise = TileableNoise(u * 72f, v * 72f, 72, 72, 7253);
                    float chip = ((chipNoise > 0.82f && edgeWear > 0.35f) || (chipNoise > 0.92f && fine > 0.62f)) ? 0.85f : 0f;
                    float dirt = Mathf.Clamp01(SmoothRange(0.36f, 0.82f, blotch) * 0.55f + drip + edgeWear * 0.34f);
                    Color c = Color.Lerp(baseIvory, grimeCol, dirt * 0.72f);
                    c = Color.Lerp(c, chipMetal, chip);
                    px[y * size + x] = new Color(c.r, c.g, c.b, 1f);
                }
            }
            tex.SetPixels32(px);
            tex.Apply(true, false);
            return tex;
        }

        private static Texture2D CreateHalogenLensTexture(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true, false)
            {
                name = "drone_halogen_lens",
                wrapMode = TextureWrapMode.Clamp,
                anisoLevel = 4
            };
            var px = new Color32[size * size];
            Color core = new Color(1.0f, 0.94f, 0.78f);
            Color amber = new Color(0.95f, 0.58f, 0.18f);
            Color rimDark = new Color(0.14f, 0.11f, 0.08f);
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = (x / (float)(size - 1) - 0.5f) * 2f;
                float dy = (y / (float)(size - 1) - 0.5f) * 2f;
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                float rings = 0.84f + 0.16f * Mathf.Cos(r * 26f);
                float flutes = 0.90f + 0.10f * Mathf.Cos(Mathf.Atan2(dy, dx) * 16f);
                float hot = Mathf.Exp(-r * r * 6.5f);
                float glow = Mathf.Exp(-r * r * 2.1f) * rings * flutes;
                Color c = Color.Lerp(rimDark, amber, Mathf.Clamp01(glow * 1.15f));
                c = Color.Lerp(c, core, Mathf.Clamp01(hot * 0.92f));
                if (r > 0.80f)
                    c = Color.Lerp(c, rimDark, SmoothRange(0.80f, 0.98f, r));
                px[y * size + x] = new Color(c.r, c.g, c.b, 1f);
            }
            tex.SetPixels32(px);
            tex.Apply(true, false);
            return tex;
        }

        private static Texture2D CreateMonitorSchematicTexture(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true, false)
            {
                name = "workshop_monitor_schematic",
                wrapMode = TextureWrapMode.Clamp,
                anisoLevel = 4
            };
            var px = new Color32[w * h];
            Color bg = new Color(0.025f, 0.062f, 0.088f);
            Color cyan = new Color(0.62f, 0.90f, 1.0f);
            Color dim = new Color(0.16f, 0.34f, 0.44f);
            Color amber = new Color(0.95f, 0.68f, 0.24f);

            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float u = x / (float)(w - 1);
                float v = y / (float)(h - 1);
                Color c = bg;
                if (x % 32 == 0 || y % 32 == 0) c += dim * 0.24f;
                if (x < 14 || x > w - 15 || y < 14 || y > h - 15) c = cyan * 0.65f;
                if (y > h - 54 && y < h - 50) c = cyan * 0.78f;
                if (y > h - 42 && y < h - 26 && x > 28 && x < 248 && (x / 16) % 2 == 0) c = cyan * 0.62f;
                if (y > h - 40 && y < h - 28 && x > w - 110 && x < w - 34 && ((x / 12) % 2 == 0)) c = amber * 0.75f;

                // Bottom status icon bar
                if (v > 0.08f && v < 0.14f && u > 0.06f && u < 0.94f)
                {
                    if ((x / 46) % 2 == 0 && (x % 46) < 28)
                        c = Color.Lerp(c, (x / 92) % 3 == 0 ? amber : cyan, 0.42f);
                }

                // Isometric wireframe drone chassis + open hatch + twin headlights + legs (left 58%)
                bool boxFront = ((Mathf.Abs(u - 0.15f) < 0.0055f || Mathf.Abs(u - 0.42f) < 0.0055f) && v > 0.30f && v < 0.56f)
                             || ((Mathf.Abs(v - 0.30f) < 0.0075f || Mathf.Abs(v - 0.56f) < 0.0075f) && u > 0.15f && u < 0.42f);
                float isoU = u - (v - 0.56f) * 0.36f;
                bool boxTop = ((Mathf.Abs(v - 0.66f) < 0.007f) && isoU > 0.14f && isoU < 0.41f)
                           || (v >= 0.56f && v <= 0.66f && (Mathf.Abs(isoU - 0.15f) < 0.0055f || Mathf.Abs(isoU - 0.42f) < 0.0055f));
                bool hatchUp = ((Mathf.Abs(u - 0.24f) < 0.0055f || Mathf.Abs(u - 0.46f) < 0.0055f) && v > 0.64f && v < 0.80f)
                            || ((Mathf.Abs(v - 0.80f) < 0.0075f) && u > 0.24f && u < 0.46f);
                bool eyeL = Mathf.Abs(Vector2.Distance(new Vector2(u, v * 0.7f), new Vector2(0.22f, 0.42f * 0.7f)) - 0.032f) < 0.0045f;
                bool eyeR = Mathf.Abs(Vector2.Distance(new Vector2(u, v * 0.7f), new Vector2(0.35f, 0.42f * 0.7f)) - 0.032f) < 0.0045f;
                bool legL = v > 0.22f && v < 0.34f && Mathf.Abs((u - 0.16f) + (0.34f - v) * 0.55f) < 0.006f;
                bool legR = v > 0.22f && v < 0.34f && Mathf.Abs((u - 0.41f) - (0.34f - v) * 0.55f) < 0.006f;
                if (boxFront || boxTop || hatchUp || eyeL || eyeR || legL || legR) c = cyan * 0.96f;

                // Right-side telemetry readout bars
                if (u > 0.58f && u < 0.92f)
                {
                    int row = Mathf.FloorToInt((v - 0.22f) / 0.10f);
                    float localV = (v - 0.22f) % 0.10f;
                    if (row >= 0 && row < 6 && localV > 0.025f && localV < 0.068f)
                    {
                        float barLen = 0.58f + 0.14f + 0.18f * Mathf.Abs(Mathf.Sin(row * 1.9f));
                        if (u < barLen) c = (row == 2 ? amber : cyan) * (row == 2 ? 0.90f : 0.72f);
                    }
                }

                if (y % 3 == 0) c *= 0.84f;
                px[y * w + x] = new Color(Mathf.Clamp01(c.r), Mathf.Clamp01(c.g), Mathf.Clamp01(c.b), 1f);
            }
            tex.SetPixels32(px);
            tex.Apply(true, false);
            return tex;
        }

        private static Texture2D CreateHatchDiagramTexture(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true, false)
            {
                name = "hatch_insertion_diagram",
                wrapMode = TextureWrapMode.Clamp,
                anisoLevel = 4
            };
            var px = new Color32[w * h];
            Color bg = new Color(0.045f, 0.048f, 0.052f);
            Color white = new Color(0.84f, 0.84f, 0.80f);

            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float u = x / (float)(w - 1);
                float v = y / (float)(h - 1);
                float grime = Fbm01(u * 5f, v * 5f, 1811);
                Color c = bg * Mathf.Lerp(0.80f, 1.15f, grime);
                float line = 0f;

                // Outer frame
                if (((Mathf.Abs(x - 28) < 3 || Mathf.Abs(x - (w - 28)) < 3) && y > 24 && y < h - 24)
                 || ((Mathf.Abs(y - 24) < 3 || Mathf.Abs(y - (h - 24)) < 3) && x > 28 && x < w - 28))
                    line = 0.65f;

                // Upper card rectangle (tilted parallelogram feel)
                float cardU = u + (v - 0.72f) * 0.14f;
                if (((Mathf.Abs(cardU - 0.36f) < 0.008f || Mathf.Abs(cardU - 0.64f) < 0.008f) && v > 0.64f && v < 0.82f)
                 || ((Mathf.Abs(v - 0.64f) < 0.011f || Mathf.Abs(v - 0.82f) < 0.011f) && cardU > 0.36f && cardU < 0.64f))
                    line = 1.0f;

                // Downward insertion arrow
                if (Mathf.Abs(u - 0.50f) < 0.009f && v > 0.38f && v < 0.60f) line = 1.0f;
                if (v > 0.36f && v < 0.44f && Mathf.Abs(Mathf.Abs(u - 0.50f) - (v - 0.36f) * 0.72f) < 0.010f) line = 1.0f;

                // Lower socket tray rectangle
                if (((Mathf.Abs(u - 0.28f) < 0.008f || Mathf.Abs(u - 0.72f) < 0.008f) && v > 0.18f && v < 0.34f)
                 || ((Mathf.Abs(v - 0.18f) < 0.011f || Mathf.Abs(v - 0.34f) < 0.011f) && u > 0.28f && u < 0.72f))
                    line = 0.92f;
                if (v > 0.22f && v < 0.30f && Mathf.Abs(u - 0.50f) < 0.16f && (x % 16 < 3))
                    line = 0.55f;

                float wear = SmoothRange(0.72f, 0.92f, Fbm01(u * 12f, v * 12f, 2003));
                c = Color.Lerp(c, white, line * (1f - wear * 0.45f));
                px[y * w + x] = new Color(c.r, c.g, c.b, 1f);
            }
            tex.SetPixels32(px);
            tex.Apply(true, false);
            return tex;
        }

        private static Texture2D CreatePcbCardTexture(int w, int h, bool emissive)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true, false)
            {
                name = emissive ? "pcb_card_emission" : "pcb_card_albedo",
                wrapMode = TextureWrapMode.Clamp,
                anisoLevel = 8
            };
            var px = new Color32[w * h];
            Color boardCol = emissive ? new Color(0.02f, 0.16f, 0.42f) : new Color(0.05f, 0.24f, 0.58f);
            Color traceCol = emissive ? new Color(0.28f, 0.85f, 1.0f) : new Color(0.22f, 0.76f, 1.0f);
            Color goldCol = new Color(0.92f, 0.72f, 0.26f);

            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float u = x / (float)(w - 1);
                float v = y / (float)(h - 1);
                Color c = boardCol;

                // Dense orthogonal glowing bus traces
                bool traceH = (y % 22 == 0 || y % 22 == 2) && u > 0.08f && u < 0.92f && ((x / 40 + y / 22) % 3 != 0);
                bool traceV = (x % 32 == 0 || x % 32 == 2) && v > 0.22f && v < 0.90f && ((x / 32 + y / 36) % 2 == 0);
                if (traceH || traceV) c = Color.Lerp(c, traceCol, emissive ? 0.92f : 0.78f);

                // Solder vias
                int vx = x % 48;
                int vy = y % 48;
                if ((vx - 24) * (vx - 24) + (vy - 24) * (vy - 24) < 16 && v > 0.22f && !emissive)
                    c = goldCol;

                // White barcode strip near bottom edge
                if (u > 0.14f && u < 0.62f && v > 0.07f && v < 0.19f)
                {
                    bool bar = ((x / 4) % 3 == 0) || ((x / 7) % 5 == 0);
                    c = emissive ? new Color(0.10f, 0.18f, 0.28f) : (bar ? new Color(0.08f, 0.09f, 0.11f) : new Color(0.88f, 0.89f, 0.87f));
                }

                px[y * w + x] = new Color(c.r, c.g, c.b, 1f);
            }
            tex.SetPixels32(px);
            tex.Apply(true, false);
            return tex;
        }

        private static Texture2D CreateMultimeterDialTexture(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true, false)
            {
                name = "multimeter_dial_face",
                wrapMode = TextureWrapMode.Clamp,
                anisoLevel = 4
            };
            var px = new Color32[w * h];
            Color card = new Color(0.80f, 0.76f, 0.66f);
            Color ink = new Color(0.09f, 0.09f, 0.10f);
            Color red = new Color(0.72f, 0.14f, 0.09f);
            Color green = new Color(0.14f, 0.44f, 0.24f);

            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float u = (x / (float)(w - 1) - 0.5f) * 2f;
                float v = (y / (float)(h - 1) - 0.08f) * 1.18f;
                float r = Mathf.Sqrt(u * u + v * v);
                float ang = Mathf.Atan2(v, u) * Mathf.Rad2Deg;
                float wear = Fbm01(x / (float)w * 6f, y / (float)h * 6f, 6619);
                Color c = card * Mathf.Lerp(0.88f, 1.04f, wear);

                if (ang > 28f && ang < 152f)
                {
                    if (Mathf.Abs(r - 0.84f) < 0.015f) c = ink;
                    else if (Mathf.Abs(r - 0.72f) < 0.012f) c = red;
                    else if (Mathf.Abs(r - 0.58f) < 0.011f) c = green;
                    else if (r > 0.72f && r < 0.90f && Mathf.Abs(Mathf.Sin(ang * 0.60f)) < 0.06f) c = ink;
                    else if (r > 0.58f && r < 0.72f && Mathf.Abs(Mathf.Sin(ang * 0.45f)) < 0.07f) c = red;
                }
                // Indicator needle resting at ~112 deg
                if (r > 0.06f && r < 0.86f && Mathf.Abs(ang - 112f) < 1.1f) c = red;
                if (r < 0.10f) c = ink;
                if (x < 16 || x > w - 17 || y < 16 || y > h - 17) c = ink;

                px[y * w + x] = new Color(c.r, c.g, c.b, 1f);
            }
            tex.SetPixels32(px);
            tex.Apply(true, false);
            return tex;
        }

        private static Texture2D CreateUt4DecalTexture(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true, false)
            {
                name = "drone_ut4_decal",
                wrapMode = TextureWrapMode.Clamp,
                anisoLevel = 4
            };
            var px = new Color32[w * h];
            Color dark = new Color(0.11f, 0.11f, 0.10f);
            Color yellow = new Color(0.84f, 0.56f, 0.10f);

            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float u = x / (float)(w - 1);
                float v = y / (float)(h - 1);
                float chip = SmoothRange(0.76f, 0.90f, Fbm01(u * 18f, v * 14f, 3307));
                Color c = new Color(0f, 0f, 0f, 0f);

                // Bold block stencil "UT-4" across upper half v in [0.46, 0.86]
                bool inUt4 = false;
                if (v >= 0.46f && v <= 0.86f)
                {
                    // U
                    if (u >= 0.14f && u <= 0.30f)
                        inUt4 |= u < 0.185f || u > 0.255f || v < 0.525f;
                    // T
                    if (u >= 0.35f && u <= 0.51f)
                        inUt4 |= v > 0.79f || (u > 0.408f && u < 0.452f);
                    // -
                    if (u >= 0.55f && u <= 0.63f && v > 0.635f && v < 0.69f)
                        inUt4 = true;
                    // 4
                    if (u >= 0.67f && u <= 0.85f)
                        inUt4 |= (u > 0.785f && u < 0.83f) || (v > 0.60f && v < 0.66f) || (u < 0.715f && v > 0.63f);
                }
                if (inUt4) c = new Color(dark.r, dark.g, dark.b, 0.92f * (1f - chip * 0.55f));

                // 4 ochre-yellow diagonal hazard stripes across lower half v in [0.12, 0.35]
                if (v >= 0.12f && v <= 0.35f && u >= 0.16f && u <= 0.84f)
                {
                    float diag = (u * 7.2f + v * 2.2f) % 1.0f;
                    if (diag < 0.48f)
                        c = new Color(yellow.r, yellow.g, yellow.b, 0.92f * (1f - chip * 0.45f));
                }

                px[y * w + x] = c;
            }
            tex.SetPixels32(px);
            tex.Apply(true, false);
            return tex;
        }

        private static Texture2D CreatePlanetEmblemTexture(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true, false)
            {
                name = "ringed_planet_emblem",
                wrapMode = TextureWrapMode.Clamp,
                anisoLevel = 4
            };
            var px = new Color32[w * h];
            Color blue = new Color(0.10f, 0.28f, 0.58f);

            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float dx = (x / (float)(w - 1) - 0.5f) * 2f;
                float dy = (y / (float)(h - 1) - 0.5f) * 2f;
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                float rx = dx * 0.82f + dy * 0.57f;
                float ry = (-dx * 0.57f + dy * 0.82f) * 2.8f;
                float er = Mathf.Sqrt(rx * rx + ry * ry);
                bool circle = Mathf.Abs(r - 0.46f) < 0.065f;
                bool orbit = Mathf.Abs(er - 0.72f) < 0.055f;
                float alpha = (circle || orbit) ? 0.88f : 0f;
                float wear = SmoothRange(0.75f, 0.92f, Fbm01(x / (float)w * 8f, y / (float)h * 8f, 5501));
                px[y * w + x] = new Color(blue.r, blue.g, blue.b, alpha * (1f - wear * 0.45f));
            }
            tex.SetPixels32(px);
            tex.Apply(true, false);
            return tex;
        }
    }
}
