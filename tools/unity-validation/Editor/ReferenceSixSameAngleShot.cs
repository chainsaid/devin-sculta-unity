using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace DeepOrbitValidation
{
    public static class ReferenceSixSameAngleShot
    {
        private const int Width = 1600;
        private const int Height = 900;

        // Hall dimensions matching cryo_archive_bay.sculta
        private const float BayPitch = 2.44f;
        private const int BayCount = 7;
        private const float FirstBayZ = -2.06f; // rear at -3.28, front flush at +13.80
        private const float EndwallZ = 13.80f;
        private const float PodDeckY = 0.035f;
        private const float PodRowX = 2.06f;
        private const float PodPitch = 1.28f;
        private const float FirstPodZ = 1.95f;
        private const int PodsPerSide = 9;

        public static void RenderReferenceSixSameAngle()
        {
            int exitCode = 0;
            try
            {
                Execute();
            }
            catch (Exception exception)
            {
                exitCode = 1;
                Debug.LogException(exception);
            }
            EditorApplication.Exit(exitCode);
        }

        private static float GlslSmoothStep(float edge0, float edge1, float x)
        {
            float denom = edge1 - edge0;
            if (Mathf.Abs(denom) < 1e-6f)
                return x >= edge1 ? 1f : 0f;
            float t = Mathf.Clamp01((x - edge0) / denom);
            return t * t * (3f - 2f * t);
        }

        private static void Execute()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("Reference06SameAngleRoot");

            // Ultra-low-key cold archive atmosphere matching references/06-Cryogenic-Archive.png.
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.007f, 0.011f, 0.016f, 1.0f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.008f, 0.012f, 0.018f, 1.0f);
            RenderSettings.fogDensity = 0.036f;

            // Load Scene 06 & reused authoritative prefabs.
            var bayPrefab = LoadPrefab("cryo_archive_bay");
            var podPrefab = LoadPrefab("cryo_archive_pod");
            var endwallPrefab = LoadPrefab("cryo_archive_endwall");
            var flashlightPrefab = LoadPrefab("tactical_flashlight");
            var plugPrefab = LoadPrefab("cryo_umbilical_plugs");
            var armPrefab = LoadPrefab("eva_flashlight_arm_proxy");
            var corridorPrefab = LoadPrefab("airlock_corridor_module");
            var pressureDoorPrefab = LoadPrefab("airlock_pressure_door");
            var wayfindingPrefab = LoadPrefab("gf731_wayfinding_kit");

            // Shared procedural PBR textures & materials.
            var wetFloorMat = BuildWetFloorMaterial();
            var darkSteelMat = BuildWeatheredMetalMaterial("archive_dark_steel_pbr", new Color(0.075f, 0.084f, 0.090f), 0.72f, 0.34f, 1101, 0.32f);
            var midSteelMat = BuildWeatheredMetalMaterial("archive_mid_steel_pbr", new Color(0.145f, 0.160f, 0.168f), 0.78f, 0.42f, 2203, 0.28f);
            var curbYellowMat = BuildWeatheredPaintMaterial("archive_curb_yellow_pbr", new Color(0.48f, 0.32f, 0.06f), 0.08f, 0.38f, 3307, 0.42f);
            var quiltMat = BuildQuiltedCushionMaterial("hero_quilt_cushion_pbr", new Color(0.78f, 0.81f, 0.84f), 4409);
            var pillowMat = BuildQuiltedCushionMaterial("hero_pillow_cushion_pbr", new Color(0.80f, 0.83f, 0.86f), 4421);
            var frostGlassHeroMat = BuildFrostedCanopyGlassMaterial(true);
            var frostGlassClosedMat = BuildFrostedCanopyGlassMaterial(false);
            var frostCrustMat = BuildFrostCrustMaterial();
            var hoseMat = BuildCorrugatedHoseMaterial();
            var cableMat = BuildWetCableMaterial();

            // -----------------------------------------------------------------
            // 1. ARCHIVE HALL BAYS + REAR BULKHEAD CAP
            // -----------------------------------------------------------------
            var hallRoot = new GameObject("ArchiveHall");
            hallRoot.transform.SetParent(root.transform, false);

            for (int i = 0; i < BayCount; i++)
            {
                float bz = FirstBayZ + i * BayPitch;
                var bay = UnityEngine.Object.Instantiate(bayPrefab, new Vector3(0f, 0f, bz), Quaternion.identity, hallRoot.transform);
                bay.name = "archive_bay_" + i;
                ApplyBayMaterials(bay, wetFloorMat, darkSteelMat, midSteelMat, curbYellowMat, i);
            }

            var rearCap = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rearCap.name = "archive_rear_bulkhead";
            rearCap.transform.SetParent(hallRoot.transform, false);
            rearCap.transform.position = new Vector3(0f, 2.15f, FirstBayZ - BayPitch * 0.5f - 0.1f);
            rearCap.transform.localScale = new Vector3(6.2f, 4.5f, 0.25f);
            rearCap.GetComponent<MeshRenderer>().sharedMaterial = darkSteelMat;

            // -----------------------------------------------------------------
            // 2. ENDWALL + OPEN DOOR LEAF + REUSED WARM RECEDING CORRIDOR
            // -----------------------------------------------------------------
            var endwall = UnityEngine.Object.Instantiate(endwallPrefab, new Vector3(0f, 0f, EndwallZ), Quaternion.Euler(0f, 180f, 0f), hallRoot.transform);
            endwall.name = "cryo_archive_endwall";
            ApplyEndwallMaterialsAndOpenDoor(endwall, darkSteelMat, midSteelMat, curbYellowMat, 78f);

            // Reused CRYO compartment sign cleanly mounted on left pier well clear of doorway frame.
            var cryoSign = UnityEngine.Object.Instantiate(wayfindingPrefab, new Vector3(-2.35f, 2.02f, EndwallZ - 0.30f), Quaternion.Euler(0f, 180f, 0f), hallRoot.transform);
            cryoSign.name = "reused_cryo_wayfinding_sign";
            KeepOnlyNamedBranch(cryoSign.transform, "compartment_cryo");

            // Reused airlock_corridor_module chain behind the open doorway (deep warm amber perspective).
            var corridorRoot = new GameObject("WarmBeyondCorridor");
            corridorRoot.transform.SetParent(root.transform, false);
            for (int c = 0; c < 6; c++)
            {
                float cz = EndwallZ + 0.72f + c * 1.20f;
                var mod = UnityEngine.Object.Instantiate(corridorPrefab, new Vector3(0f, -0.04f, cz), Quaternion.identity, corridorRoot.transform);
                mod.name = "reused_corridor_mod_" + c;
                TuneWarmCorridorMaterials(mod);
            }
            var backDoor = UnityEngine.Object.Instantiate(pressureDoorPrefab, new Vector3(0f, -0.04f, EndwallZ + 0.72f + 6 * 1.20f - 0.56f), Quaternion.identity, corridorRoot.transform);
            backDoor.name = "reused_far_pressure_door";
            TuneWarmCorridorMaterials(backDoor, true);

            // -----------------------------------------------------------------
            // 3. BILATERAL CRYO POD ROWS (CA-734 HERO OPEN + CA-735..751 CLOSED)
            // -----------------------------------------------------------------
            var podsRoot = new GameObject("CryoPodRows");
            podsRoot.transform.SetParent(root.transform, false);
            GameObject heroPod = null;

            for (int i = 0; i < PodsPerSide; i++)
            {
                float pz = FirstPodZ + i * PodPitch;
                bool isHero = (i == 0);
                string leftId = "CA-" + (734 + i);
                var leftPod = UnityEngine.Object.Instantiate(
                    podPrefab,
                    new Vector3(-PodRowX, PodDeckY, pz),
                    Quaternion.Euler(0f, 90f, 0f),
                    podsRoot.transform);
                leftPod.name = "pod_left_" + leftId + (isHero ? "_HERO_OPEN" : "_closed");
                if (isHero) heroPod = leftPod;

                ConfigurePod(
                    leftPod,
                    leftId,
                    isHero,
                    quiltMat,
                    pillowMat,
                    isHero ? frostGlassHeroMat : frostGlassClosedMat,
                    frostCrustMat,
                    i);

                string rightId = "CA-" + (743 + i);
                var rightPod = UnityEngine.Object.Instantiate(
                    podPrefab,
                    new Vector3(PodRowX, PodDeckY, pz + 0.25f),
                    Quaternion.Euler(0f, -90f, 0f),
                    podsRoot.transform);
                rightPod.name = "pod_right_" + rightId + "_closed";
                ConfigurePod(
                    rightPod,
                    rightId,
                    false,
                    quiltMat,
                    pillowMat,
                    frostGlassClosedMat,
                    frostCrustMat,
                    i + 100);
            }

            // -----------------------------------------------------------------
            // 4. HERO CA-734 MESH-ATTACHED FROST, ICICLES, PLUGS, CABLES, HOSES
            // -----------------------------------------------------------------
            if (heroPod != null)
            {
                BuildHeroPodFrostAndIcicles(heroPod.transform, frostCrustMat);
                BuildHeroPodUmbilicals(heroPod.transform, plugPrefab, cableMat);
                BuildHeroFloorCoolantHoses(root.transform, heroPod.transform, plugPrefab, hoseMat, midSteelMat);
                BuildSubtleClosedPodFrost(podsRoot.transform, frostCrustMat);
            }

            // -----------------------------------------------------------------
            // 5. WET BAREFOOT FOOTPRINT TRAIL (HIGH-CONTRAST GLOSSY IMPRINTS)
            // -----------------------------------------------------------------
            var footprintsRoot = BuildBarefootFootprintTrail(root.transform);

            // -----------------------------------------------------------------
            // 6. LOW FLOOR CRYO-MIST LAYERS
            // -----------------------------------------------------------------
            BuildCryoFloorMist(root.transform);

            // -----------------------------------------------------------------
            // 7. CAMERA + FOREGROUND GLOVED FLASHLIGHT RIG
            // -----------------------------------------------------------------
            var camera = ValidationUtility.CreateCamera(root, "reference06 main camera");
            var camData = camera.GetComponent<UniversalAdditionalCameraData>();
            if (camData == null)
                camData = camera.gameObject.AddComponent<UniversalAdditionalCameraData>();
            camData.renderPostProcessing = true;
            camera.fieldOfView = 47f;
            camera.nearClipPlane = 0.015f;
            camera.farClipPlane = 60f;
            camera.backgroundColor = new Color(0.005f, 0.008f, 0.013f, 1.0f);

            // Framed to show FULL CA-734 stencil + hoses + open quilted lid on LEFT,
            // doorway vanishing point at vx ≈ 0.70, footprints sweeping lower-center,
            // and gloved hand + cobalt collar + orange band in lower-right!
            Vector3 camPos = new Vector3(0.76f, 1.32f, -1.04f);
            Vector3 camTarget = new Vector3(-0.78f, 0.96f, 4.90f);
            camera.transform.position = camPos;
            camera.transform.LookAt(camTarget);
            camera.fieldOfView = 49f;

            var flashlightRig = BuildFlashlightRig(root.transform, camera.transform, flashlightPrefab, armPrefab);

            // -----------------------------------------------------------------
            // 8. LOW-KEY LIGHTING & URP POST-PROCESSING
            // -----------------------------------------------------------------
            SetupLighting(root, flashlightRig.transform, heroPod != null ? heroPod.transform : null);
            CreatePostVolume(root);

            if (heroPod != null)
                LogProjectedBounds(camera, heroPod, "CA-734 hero pod");
            LogProjectedBounds(camera, endwall, "endwall bulkhead");
            LogProjectedBounds(camera, footprintsRoot, "footprint trail");
            LogProjectedBounds(camera, flashlightRig, "flashlight hand rig");

            BakeHallReflectionProbe(root.transform);

            // -----------------------------------------------------------------
            // 9. RENDER SAME-ANGLE + 3 DIAGNOSTICS
            // -----------------------------------------------------------------
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string validationRoot = Directory.GetParent(projectRoot).FullName;
            string screenshotDir = Path.Combine(validationRoot, "screenshots");
            Directory.CreateDirectory(screenshotDir);

            camera.transform.position = camPos;
            camera.transform.LookAt(camTarget);
            camera.fieldOfView = 49f;
            RenderWide(camera, Path.Combine(screenshotDir, "reference06_same_angle.png"));

            // Diagnostic 1: Elevated overview
            flashlightRig.SetActive(false);
            RenderVariant(camera, screenshotDir, "reference06_overview_elevated",
                new Vector3(1.15f, 3.05f, -1.65f), new Vector3(-0.32f, 0.65f, 6.50f), 58f);

            // Diagnostic 2: Close-up on open CA-734 pod
            RenderVariant(camera, screenshotDir, "reference06_pod_closeup",
                new Vector3(-0.14f, 1.38f, 0.16f), new Vector3(-1.82f, 0.94f, 1.92f), 42f);

            // Diagnostic 3: Close-up on foreground gloved hand & tactical flashlight
            flashlightRig.SetActive(true);
            camera.transform.position = camPos;
            camera.transform.LookAt(camTarget);
            Vector3 rigWorld = flashlightRig.transform.position;
            RenderVariant(camera, screenshotDir, "reference06_flashlight_hand_closeup",
                rigWorld + camera.transform.right * -0.18f + camera.transform.up * 0.15f + camera.transform.forward * -0.22f,
                rigWorld + camera.transform.forward * 0.03f + camera.transform.right * 0.05f,
                42f);

            camera.transform.position = camPos;
            camera.transform.LookAt(camTarget);
            camera.fieldOfView = 49f;
            Directory.CreateDirectory("Assets/ValidationScenes");
            EditorSceneManager.SaveScene(scene, "Assets/ValidationScenes/Reference06SameAngle.unity");
            AssetDatabase.SaveAssets();

            Debug.Log("Reference06 renders completed under " + screenshotDir);
        }

        // =====================================================================
        // BAY / ENDWALL / CORRIDOR
        // =====================================================================
        private static void ApplyBayMaterials(GameObject bay, Material wetFloor, Material darkSteel, Material midSteel, Material curbYellow, int bayIndex)
        {
            var boxUvCache = new Dictionary<Mesh, Mesh>();
            foreach (var r in bay.GetComponentsInChildren<MeshRenderer>(true))
            {
                string n = r.name.ToLowerInvariant();
                if (n.Contains("walkway_slab"))
                {
                    AssignBoxUvMesh(r, 0.65f, boxUvCache);
                    r.sharedMaterial = wetFloor;
                }
                else if (n.Contains("hazard_stripe"))
                {
                    AssignBoxUvMesh(r, 1.2f, boxUvCache);
                    r.sharedMaterial = curbYellow;
                }
                else if (n.Contains("drain_") || n.Contains("trench_grate") || n.Contains("arch_rib") || n.Contains("haunch_beam") || n.Contains("pipe_flange") || n.Contains("pipe_hanger") || n.Contains("overhead_big_pipe") || n.Contains("wall_feeder"))
                {
                    AssignBoxUvMesh(r, 0.55f, boxUvCache);
                    r.sharedMaterial = midSteel;
                }
                else if (n.Contains("ceiling_lamp_lens"))
                {
                    var m = CloneAndScaleEmissive(r.sharedMaterial, bayIndex % 2 == 0 ? 1.15f : 0.42f);
                    if (m != null) r.sharedMaterial = m;
                }
                else if (!n.Contains("copper"))
                {
                    AssignBoxUvMesh(r, 0.48f, boxUvCache);
                    r.sharedMaterial = darkSteel;
                }
            }
        }

        private static void ApplyEndwallMaterialsAndOpenDoor(GameObject endwall, Material darkSteel, Material midSteel, Material curbYellow, float openDeg)
        {
            var boxUvCache = new Dictionary<Mesh, Mesh>();
            Transform doorLeafParent = FindRecursive(endwall.transform, "door_leaf");

            foreach (var r in endwall.GetComponentsInChildren<MeshRenderer>(true))
            {
                string n = r.name.ToLowerInvariant();
                if (n.Contains("door_leaf_hazard"))
                {
                    AssignBoxUvMesh(r, 1.5f, boxUvCache);
                    r.sharedMaterial = BuildHazardStripeMaterial();
                }
                else if (n.Contains("lintel_warm_lens"))
                {
                    var m = CloneAndScaleEmissive(r.sharedMaterial, 2.3f);
                    if (m != null) r.sharedMaterial = m;
                }
                else if (n.Contains("green_beacon_lens"))
                {
                    var m = CloneAndScaleEmissive(r.sharedMaterial, 2.6f);
                    if (m != null) r.sharedMaterial = m;
                }
                else if (n.Contains("pressure_frame") || n.Contains("door_sill") || n.Contains("door_leaf") || n.Contains("pier_rib") || n.Contains("header_pipe") || n.Contains("riser_pipe"))
                {
                    AssignBoxUvMesh(r, 0.55f, boxUvCache);
                    r.sharedMaterial = midSteel;
                }
                else if (!n.Contains("door_leaf_pull") && !n.Contains("rivet") && !n.Contains("hinge"))
                {
                    AssignBoxUvMesh(r, 0.42f, boxUvCache);
                    r.sharedMaterial = darkSteel;
                }
            }

            if (doorLeafParent != null)
            {
                for (int i = 0; i < doorLeafParent.childCount; i++)
                {
                    var child = doorLeafParent.GetChild(i);
                    child.localRotation = Quaternion.Euler(0f, openDeg, 0f) * child.localRotation;
                }
            }
        }

        private static void TuneWarmCorridorMaterials(GameObject corridor, bool isBackDoor = false)
        {
            foreach (var r in corridor.GetComponentsInChildren<MeshRenderer>(true))
            {
                var mats = r.sharedMaterials;
                if (mats == null) continue;
                var updated = new Material[mats.Length];
                for (int i = 0; i < mats.Length; i++)
                {
                    if (mats[i] == null) continue;
                    string mn = mats[i].name.ToLowerInvariant();
                    var mc = new Material(mats[i]);
                    if (mn.Contains("warm") || mn.Contains("lamp") || mn.Contains("amber"))
                    {
                        ScaleEmissive(mc, isBackDoor ? 0.65f : 1.55f);
                    }
                    else if (HasBaseColor(mc))
                    {
                        Color c = GetBaseColor(mc);
                        float mult = isBackDoor ? 0.28f : 0.48f;
                        SetBaseColor(mc, new Color(c.r * mult, c.g * mult * 0.85f, c.b * mult * 0.65f, c.a));
                    }
                    updated[i] = mc;
                }
                r.sharedMaterials = updated;
            }
        }

        // =====================================================================
        // POD CONFIGURATION, CANOPY ARTICULATION & STENCIL DECALS
        // =====================================================================
        private static void ConfigurePod(
            GameObject pod,
            string podId,
            bool isOpenHero,
            Material quiltMat,
            Material pillowMat,
            Material glassMat,
            Material frostMat,
            int seedOffset)
        {
            var boxUvCache = new Dictionary<Mesh, Mesh>();
            float wearTone = Mathf.Lerp(0.84f, 1.02f, StableHash01(podId));
            var ivoryPodMat = BuildWeatheredPaintMaterial(
                "pod_ivory_" + podId,
                new Color(0.54f * wearTone, 0.53f * wearTone, 0.47f * wearTone),
                0.16f,
                isOpenHero ? 0.34f : 0.30f,
                5000 + seedOffset * 17,
                isOpenHero ? 0.46f : 0.36f);

            var rimSteelMat = BuildWeatheredMetalMaterial(
                "pod_rim_" + podId,
                new Color(0.22f * wearTone, 0.24f * wearTone, 0.24f * wearTone),
                0.68f,
                0.38f,
                6000 + seedOffset * 13,
                0.32f);

            Material decalYellowMat = BuildPodIdPlateMaterial(podId, isOpenHero);
            Material screenMat = BuildDiagnosticScreenMaterial(podId, isOpenHero);

            // Articulate hero open canopy around its hinge-local X axis!
            Transform canopyGroup = FindRecursive(pod.transform, "canopy");
            if (isOpenHero && canopyGroup != null)
            {
                const float openAngleDeg = -74f;
                for (int i = 0; i < canopyGroup.childCount; i++)
                {
                    var node = canopyGroup.GetChild(i);
                    node.localRotation = Quaternion.Euler(openAngleDeg, 0f, 0f) * node.localRotation;
                }
            }

            if (isOpenHero)
            {
                Transform strutsGroup = FindRecursive(pod.transform, "canopy_struts");
                if (strutsGroup != null)
                {
                    for (int i = 0; i < strutsGroup.childCount; i++)
                    {
                        var st = strutsGroup.GetChild(i);
                        float sx = st.name.Contains("left") ? 0.42f : -0.42f;
                        Vector3 pBase = new Vector3(sx, 1.38f, -0.05f);
                        Vector3 pTop = new Vector3(sx, 1.88f, 0.36f);
                        st.localPosition = (pBase + pTop) * 0.5f;
                        st.localRotation = Quaternion.FromToRotation(Vector3.forward, (pTop - pBase).normalized);
                        st.localScale = new Vector3(1.15f, 1.15f, (pTop - pBase).magnitude / 0.48f);
                    }
                }
            }

            foreach (var r in pod.GetComponentsInChildren<MeshRenderer>(true))
            {
                string n = r.name.ToLowerInvariant();
                if (n.Contains("canopy_dome_glass"))
                {
                    var mf = r.GetComponent<MeshFilter>();
                    if (mf != null && mf.sharedMesh != null)
                        mf.sharedMesh = CreatePlanarUvMeshForCanopy(mf.sharedMesh);
                    r.sharedMaterials = r.sharedMaterials.Length > 1
                        ? new[] { glassMat, frostMat }
                        : new[] { glassMat };
                    r.shadowCastingMode = ShadowCastingMode.Off;
                    r.receiveShadows = false;
                }
                else if (n.Contains("cushion_back") || n.Contains("interior_bolster"))
                {
                    AssignBoxUvMesh(r, 1.15f, boxUvCache);
                    r.sharedMaterial = quiltMat;
                }
                else if (n.Contains("headrest_pillow"))
                {
                    // Keep pillow smooth off-white (not diamond-quilted grid!)
                    AssignBoxUvMesh(r, 1.4f, boxUvCache);
                    r.sharedMaterial = BuildWeatheredPaintMaterial("pod_pillow_smooth_" + podId, new Color(0.68f, 0.72f, 0.75f), 0.0f, 0.16f, 4499 + seedOffset, 0.18f);
                }
                else if (n.Contains("pod_id_plate"))
                {
                    r.sharedMaterial = BuildWeatheredPaintMaterial("pod_id_base_" + podId, new Color(0.55f, 0.36f, 0.08f), 0.08f, 0.36f, 7100 + seedOffset, 0.38f);
                }
                else if (n.Contains("pod_display_screen"))
                {
                    r.sharedMaterial = screenMat;
                }
                else if (n.Contains("crown_beacon_lens") || n.Contains("crown_side_led"))
                {
                    var m = CloneAndScaleEmissive(r.sharedMaterial, isOpenHero ? 1.65f : 1.85f);
                    if (m != null) r.sharedMaterial = m;
                }
                else if (n.Contains("foot_status_led"))
                {
                    var m = CloneAndScaleEmissive(r.sharedMaterial, isOpenHero ? 1.85f : 1.15f);
                    if (m != null) r.sharedMaterial = m;
                }
                else if (n.Contains("shell") || n.Contains("cheek") || n.Contains("base_skirt") || n.Contains("bumper") || n.Contains("crown_hood") || n.Contains("rear_bulkhead"))
                {
                    AssignBoxUvMesh(r, 0.85f, boxUvCache);
                    r.sharedMaterial = ivoryPodMat;
                }
                else if (n.Contains("rim_flange") || n.Contains("coolant_manifold") || n.Contains("canopy_rail") || n.Contains("hoop") || n.Contains("crown_cap") || n.Contains("hinge_bracket"))
                {
                    AssignBoxUvMesh(r, 1.1f, boxUvCache);
                    r.sharedMaterial = rimSteelMat;
                }
            }

            // Camera-facing flank yellow ID stencil decal (left-to-right!).
            Transform flankAnchor = null;
            float bestZ = float.PositiveInfinity;
            foreach (var r in pod.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (!r.name.ToLowerInvariant().Contains("pod_id_plate")) continue;
                if (r.bounds.center.z < bestZ) { bestZ = r.bounds.center.z; flankAnchor = r.transform; }
            }
            if (flankAnchor != null)
            {
                Bounds plateBounds = flankAnchor.GetComponent<MeshRenderer>().bounds;
                var decal = GameObject.CreatePrimitive(PrimitiveType.Quad);
                decal.name = "pod_id_decal_" + podId;
                decal.transform.SetParent(pod.transform.parent, true);
                decal.transform.position = new Vector3(plateBounds.center.x, plateBounds.center.y, plateBounds.min.z - 0.004f);
                decal.transform.rotation = Quaternion.identity;
                decal.transform.localScale = new Vector3(0.455f, 0.295f, 1f);
                decal.GetComponent<MeshRenderer>().sharedMaterial = decalYellowMat;
                decal.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
                UnityEngine.Object.DestroyImmediate(decal.GetComponent<Collider>());
            }

            Transform dispAnchor = null;
            float bestDispZ = float.PositiveInfinity;
            foreach (var r in pod.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (!r.name.ToLowerInvariant().Contains("pod_display_screen")) continue;
                if (r.bounds.center.z < bestDispZ) { bestDispZ = r.bounds.center.z; dispAnchor = r.transform; }
            }
            if (dispAnchor != null)
            {
                Bounds db = dispAnchor.GetComponent<MeshRenderer>().bounds;
                var dispQuad = GameObject.CreatePrimitive(PrimitiveType.Quad);
                dispQuad.name = "pod_screen_decal_" + podId;
                dispQuad.transform.SetParent(pod.transform.parent, true);
                dispQuad.transform.position = new Vector3(db.center.x, db.center.y, db.min.z - 0.004f);
                dispQuad.transform.rotation = Quaternion.identity;
                dispQuad.transform.localScale = new Vector3(0.178f, 0.238f, 1f);
                dispQuad.GetComponent<MeshRenderer>().sharedMaterial = screenMat;
                dispQuad.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
                UnityEngine.Object.DestroyImmediate(dispQuad.GetComponent<Collider>());
            }
        }

        // =====================================================================
        // MESH-SAMPLED FROST CRYSTALS & HANGING ICICLES (ZERO FLOATING PIECES!)
        // =====================================================================
        private static void BuildHeroPodFrostAndIcicles(Transform heroPod, Material frostMat)
        {
            var frostGroup = new GameObject("HeroFrostAndIcicles");
            frostGroup.transform.SetParent(heroPod.parent, false);
            var rng = new System.Random(7341);
            Mesh crystalMesh = CreateIrregularCrystalMesh(7343);
            Mesh icicleMesh = CreateTaperedIcicleMesh();

            // 1. Area-weighted triangle sampling across tray_gasket so frost coats the WHOLE curved rim evenly!
            var gasket = FindRendererByName(heroPod, "tray_gasket");
            if (gasket != null)
            {
                var pts = SampleMeshSurfacePointsAreaWeighted(gasket, 320, rng);
                foreach (var p in pts)
                {
                    var c = new GameObject("rim_frost_crystal");
                    c.transform.SetParent(frostGroup.transform, false);
                    c.transform.position = p + new Vector3((float)(rng.NextDouble() - 0.5) * 0.012f, (float)(rng.NextDouble() - 0.5) * 0.010f, (float)(rng.NextDouble() - 0.5) * 0.012f);
                    c.transform.rotation = Quaternion.Euler((float)rng.NextDouble() * 180f, (float)rng.NextDouble() * 180f, (float)rng.NextDouble() * 180f);
                    float s = 0.007f + (float)rng.NextDouble() * 0.010f;
                    c.transform.localScale = new Vector3(s * (1.0f + (float)rng.NextDouble() * 0.7f), s * 0.72f, s * (1.0f + (float)rng.NextDouble() * 0.7f));
                    c.AddComponent<MeshFilter>().sharedMesh = crystalMesh;
                    var mr = c.AddComponent<MeshRenderer>();
                    mr.sharedMaterial = frostMat;
                    mr.shadowCastingMode = ShadowCastingMode.Off;
                }
            }

            // 2. Area-weighted sampling along raised open canopy frame rails (90 icicles + 160 crystals total).
            string[] rimNames = { "canopy_foot_hoop", "canopy_rail_left", "canopy_rail_right" };
            int[] icicleCounts = { 36, 27, 27 };
            int[] crystalCounts = { 64, 48, 48 };
            for (int rIdx = 0; rIdx < rimNames.Length; rIdx++)
            {
                var rr = FindRendererByName(heroPod, rimNames[rIdx]);
                if (rr == null) continue;
                var pts = SampleMeshSurfacePointsAreaWeighted(rr, icicleCounts[rIdx], rng);
                foreach (var p in pts)
                {
                    var ic = new GameObject("canopy_icicle");
                    ic.transform.SetParent(frostGroup.transform, false);
                    ic.transform.position = p + Vector3.up * 0.004f;
                    ic.transform.rotation = Quaternion.Euler((float)(rng.NextDouble() - 0.5) * 6f, (float)rng.NextDouble() * 360f, (float)(rng.NextDouble() - 0.5) * 6f);
                    float maxLen = (rIdx == 0) ? 0.145f : 0.088f;
                    float len = Mathf.Lerp(0.030f, maxLen, (float)rng.NextDouble());
                    float rad = 0.004f + (float)rng.NextDouble() * 0.0062f;
                    ic.transform.localScale = new Vector3(rad, len, rad);
                    ic.AddComponent<MeshFilter>().sharedMesh = icicleMesh;
                    var mr = ic.AddComponent<MeshRenderer>();
                    mr.sharedMaterial = frostMat;
                    mr.shadowCastingMode = ShadowCastingMode.Off;
                }

                var rimCrystals = SampleMeshSurfacePointsAreaWeighted(rr, crystalCounts[rIdx], rng);
                foreach (var p in rimCrystals)
                {
                    var c = new GameObject("canopy_rim_frost");
                    c.transform.SetParent(frostGroup.transform, false);
                    c.transform.position = p;
                    c.transform.rotation = Quaternion.Euler((float)rng.NextDouble() * 180f, (float)rng.NextDouble() * 180f, (float)rng.NextDouble() * 180f);
                    float s = 0.008f + (float)rng.NextDouble() * 0.012f;
                    c.transform.localScale = new Vector3(s, s * 0.65f, s * 1.2f);
                    c.AddComponent<MeshFilter>().sharedMesh = crystalMesh;
                    var mr = c.AddComponent<MeshRenderer>();
                    mr.sharedMaterial = frostMat;
                    mr.shadowCastingMode = ShadowCastingMode.Off;
                }
            }
        }

        private static List<Vector3> SampleMeshSurfacePointsAreaWeighted(MeshRenderer r, int targetCount, System.Random rng)
        {
            var result = new List<Vector3>(targetCount);
            var mf = r.GetComponent<MeshFilter>();
            if (mf == null || mf.sharedMesh == null) return result;
            Mesh mesh = mf.sharedMesh;
            Vector3[] verts = mesh.vertices;
            int[] tris = mesh.triangles;
            int triCount = tris.Length / 3;
            if (verts.Length == 0 || triCount == 0) return result;

            Transform t = r.transform;
            var worldVerts = new Vector3[verts.Length];
            for (int i = 0; i < verts.Length; i++)
                worldVerts[i] = t.TransformPoint(verts[i]);

            var cdf = new float[triCount];
            float totalArea = 0f;
            for (int i = 0; i < triCount; i++)
            {
                Vector3 a = worldVerts[tris[i * 3]];
                Vector3 b = worldVerts[tris[i * 3 + 1]];
                Vector3 c = worldVerts[tris[i * 3 + 2]];
                totalArea += 0.5f * Vector3.Cross(b - a, c - a).magnitude;
                cdf[i] = totalArea;
            }
            if (totalArea <= 1e-8f) return result;

            for (int s = 0; s < targetCount; s++)
            {
                float pick = (float)rng.NextDouble() * totalArea;
                int lo = 0, hi = triCount - 1;
                while (lo < hi)
                {
                    int mid = (lo + hi) >> 1;
                    if (cdf[mid] < pick) lo = mid + 1;
                    else hi = mid;
                }
                Vector3 a = worldVerts[tris[lo * 3]];
                Vector3 b = worldVerts[tris[lo * 3 + 1]];
                Vector3 c = worldVerts[tris[lo * 3 + 2]];
                float u = Mathf.Sqrt((float)rng.NextDouble());
                float r2 = (float)rng.NextDouble();
                result.Add(a * (1f - u) + b * (u * (1f - r2)) + c * (u * r2));
            }
            return result;
        }

        private static void BuildSubtleClosedPodFrost(Transform podsRoot, Material frostMat)
        {
            var frostGroup = new GameObject("ClosedPodRimFrost");
            frostGroup.transform.SetParent(podsRoot, false);
            var rng = new System.Random(7355);
            Mesh crystalMesh = CreateIrregularCrystalMesh(7359);
            for (int i = 1; i <= 3; i++)
            {
                string id = "CA-" + (734 + i);
                var pod = podsRoot.Find("pod_left_" + id + "_closed");
                if (pod == null) continue;
                var gasket = FindRendererByName(pod, "tray_gasket");
                if (gasket == null) continue;
                var pts = SampleMeshSurfacePointsAreaWeighted(gasket, 42, rng);
                foreach (var p in pts)
                {
                    var c = new GameObject("closed_frost_" + id);
                    c.transform.SetParent(frostGroup.transform, false);
                    c.transform.position = p;
                    c.transform.rotation = Quaternion.Euler((float)rng.NextDouble() * 180f, (float)rng.NextDouble() * 180f, 0f);
                    float s = 0.008f + (float)rng.NextDouble() * 0.011f;
                    c.transform.localScale = new Vector3(s, s * 0.6f, s);
                    c.AddComponent<MeshFilter>().sharedMesh = crystalMesh;
                    var mr = c.AddComponent<MeshRenderer>();
                    mr.sharedMaterial = frostMat;
                    mr.shadowCastingMode = ShadowCastingMode.Off;
                }
            }
        }

        // Sample actual front surface of reclined cushion_back so BOTH plugs & draped cables sit CLEANLY ON TOP!
        private static void BuildHeroPodUmbilicals(Transform heroPod, GameObject plugPrefab, Material cableMat)
        {
            var group = new GameObject("HeroUmbilicalCablesAndPlugs");
            group.transform.SetParent(heroPod.parent, false);

            var cushion = FindRendererByName(heroPod, "cushion_back");
            if (cushion == null) return;
            var mf = cushion.GetComponent<MeshFilter>();
            if (mf == null || mf.sharedMesh == null) return;

            // Outward front normal of pod facing walkway (+X) and up (+Y): ~56 deg incline -> (sin 56, cos 56, 0) = (0.829, 0.559, 0)
            Vector3 frontNormal = new Vector3(0.829f, 0.559f, 0f).normalized;

            Vector3 p1Surf = FindFrontmostCushionPoint(cushion, -0.08f, 0.28f);
            Vector3 p2Surf = p1Surf + new Vector3(-0.08f, 0.14f, 0.24f);
            Vector3 port1 = FindFrontmostCushionPoint(cushion, -0.14f, 0.72f);
            Vector3 port2 = port1 + new Vector3(0.0f, 0.02f, 0.28f);

            Vector3 p1World = p1Surf + frontNormal * 0.055f;
            Vector3 p2World = p2Surf + frontNormal * 0.085f;

            var plugs = UnityEngine.Object.Instantiate(plugPrefab, Vector3.zero, Quaternion.identity, group.transform);
            plugs.name = "hero_umbilical_plugs_instance";
            foreach (var r in plugs.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (r.name.ToLowerInvariant().Contains("coupler"))
                    r.enabled = false;
            }
            var plug1 = FindRecursive(plugs.transform, "plug_primary");
            var plug2 = FindRecursive(plugs.transform, "plug_secondary");
            if (plug1 != null)
            {
                plug1.position = p1World;
                plug1.rotation = Quaternion.Euler(20f, 65f, 34f);
                plug1.localScale = Vector3.one * 1.48f;
            }
            if (plug2 != null)
            {
                plug2.position = p2World;
                plug2.rotation = Quaternion.Euler(14f, 118f, 28f);
                plug2.localScale = Vector3.one * 1.45f;
            }

            // Draped curved catenary cables resting clearly ON the front quilted mattress!
            CreateTubeAlongPoints(group.transform, "umbilical_cable_1", new[]
            {
                port1 + frontNormal * 0.045f,
                Vector3.Lerp(port1, p1Surf, 0.35f) + frontNormal * 0.068f + new Vector3(0f, 0f, -0.05f),
                Vector3.Lerp(port1, p1Surf, 0.72f) + frontNormal * 0.068f + new Vector3(0f, 0f, 0.05f),
                p1World + new Vector3(0.01f, 0.03f, -0.02f)
            }, 0.012f, cableMat, false);

            CreateTubeAlongPoints(group.transform, "umbilical_cable_2", new[]
            {
                port2 + frontNormal * 0.055f,
                Vector3.Lerp(port2, p2Surf, 0.35f) + frontNormal * 0.088f + new Vector3(0f, 0f, 0.06f),
                Vector3.Lerp(port2, p2Surf, 0.72f) + frontNormal * 0.095f + new Vector3(0f, 0f, -0.04f),
                p2World + new Vector3(0.01f, 0.03f, 0.02f)
            }, 0.0115f, cableMat, false);
        }

        private static Vector3 FindFrontmostCushionPoint(MeshRenderer cushion, float zRel, float yFrac)
        {
            Bounds b = cushion.bounds;
            float targetY = Mathf.Lerp(b.min.y, b.max.y, yFrac);
            float targetZ = b.center.z + zRel;
            var mf = cushion.GetComponent<MeshFilter>();
            Vector3[] verts = mf.sharedMesh.vertices;
            Transform t = cushion.transform;

            Vector3 best = new Vector3(b.center.x, targetY, targetZ);
            float bestScore = -1e9f;
            for (int i = 0; i < verts.Length; i++)
            {
                Vector3 w = t.TransformPoint(verts[i]);
                float dist = Mathf.Abs(w.y - targetY) * 1.4f + Mathf.Abs(w.z - targetZ) * 1.2f;
                // Prefer highest X (closest to walkway front) near target (Y, Z)
                float score = w.x * 2.5f - dist * 4.0f;
                if (score > bestScore)
                {
                    bestScore = score;
                    best = w;
                }
            }
            return best;
        }

        private static void BuildHeroFloorCoolantHoses(
            Transform root,
            Transform heroPod,
            GameObject plugPrefab,
            Material hoseMat,
            Material steelMat)
        {
            var group = new GameObject("HeroFloorCoolantHoses");
            group.transform.SetParent(root, false);

            float pz = heroPod.position.z;
            Vector3[] starts =
            {
                new Vector3(-1.90f, 0.25f, pz - 0.56f),
                new Vector3(-2.12f, 0.31f, pz - 0.56f),
                new Vector3(-2.26f, 0.21f, pz - 0.56f)
            };
            Vector3[] mids =
            {
                new Vector3(-1.58f, 0.09f, pz - 0.94f),
                new Vector3(-1.96f, 0.11f, pz - 1.06f),
                new Vector3(-2.30f, 0.08f, pz - 0.98f)
            };
            Vector3[] ends =
            {
                new Vector3(-1.32f, 0.048f, pz - 1.52f),
                new Vector3(-1.72f, 0.056f, pz - 1.66f),
                new Vector3(-2.10f, 0.045f, pz - 1.58f)
            };
            float[] radii = { 0.046f, 0.040f, 0.034f };

            for (int i = 0; i < 3; i++)
            {
                var pts = new[]
                {
                    starts[i],
                    Vector3.Lerp(starts[i], mids[i], 0.5f) + new Vector3(0.02f, -0.02f, 0f),
                    mids[i],
                    ends[i]
                };
                CreateTubeAlongPoints(group.transform, "floor_coolant_hose_" + i, pts, radii[i], hoseMat, true);

                if (i < 2)
                {
                    var couplerRoot = UnityEngine.Object.Instantiate(plugPrefab, Vector3.zero, Quaternion.identity, group.transform);
                    couplerRoot.name = "floor_hose_coupler_" + i;
                    foreach (var r in couplerRoot.GetComponentsInChildren<MeshRenderer>(true))
                    {
                        if (!r.name.ToLowerInvariant().Contains("coupler")) r.enabled = false;
                        else r.sharedMaterial = steelMat;
                    }
                    var coup = FindRecursive(couplerRoot.transform, "hose_coupler");
                    if (coup != null)
                    {
                        coup.position = mids[i] + new Vector3(0.02f, -0.02f, 0.05f);
                        coup.rotation = Quaternion.Euler(0f, 22f + i * 14f, 0f);
                        coup.localScale = Vector3.one * (0.95f - i * 0.12f);
                    }
                }
            }
        }

        // =====================================================================
        // HIGH-CONTRAST GLOSSY WET BAREFOOT FOOTPRINT TRAIL
        // =====================================================================
        private static GameObject BuildBarefootFootprintTrail(Transform parent)
        {
            var trail = new GameObject("WetBarefootFootprintTrail");
            trail.transform.SetParent(parent, false);

            Material leftFootMat = BuildFootprintMaterial(true);
            Material rightFootMat = BuildFootprintMaterial(false);

            int steps = 16;
            for (int i = 0; i < steps; i++)
            {
                float t = i / (float)(steps - 1);
                float z = Mathf.Lerp(0.55f, 11.40f, t);
                // Smooth trail stepping out of CA-734 onto center walkway straight to orange doorway!
                float centerX = Mathf.Lerp(-0.18f, 0.06f, GlslSmoothStep(0.0f, 0.35f, t)) + Mathf.Sin(t * 4.2f) * 0.03f;
                bool isLeft = (i % 2 == 0);
                float lateral = isLeft ? -0.11f : 0.11f;
                float yaw = Mathf.Lerp(8f, 0f, GlslSmoothStep(0.0f, 0.30f, t)) + (isLeft ? -5f : 5f);

                var fp = GameObject.CreatePrimitive(PrimitiveType.Quad);
                fp.name = "wet_footprint_" + i + (isLeft ? "_L" : "_R");
                fp.transform.SetParent(trail.transform, false);
                fp.transform.position = new Vector3(centerX + lateral, 0.0048f, z);
                fp.transform.rotation = Quaternion.Euler(90f, yaw, 0f);
                fp.transform.localScale = new Vector3(0.165f, 0.34f, 1f);
                var mr = fp.GetComponent<MeshRenderer>();
                mr.sharedMaterial = isLeft ? leftFootMat : rightFootMat;
                mr.shadowCastingMode = ShadowCastingMode.Off;
                mr.receiveShadows = true;
                UnityEngine.Object.DestroyImmediate(fp.GetComponent<Collider>());
            }
            return trail;
        }

        // =====================================================================
        // LOW FLOOR CRYO-MIST (WISPY, DOES NOT OBSCURE FOREGROUND FOOTPRINTS)
        // =====================================================================
        private static void BuildCryoFloorMist(Transform parent)
        {
            var mistRoot = new GameObject("LowFloorCryoMist");
            mistRoot.transform.SetParent(parent, false);

            var coldMistMat = BuildMistLayerMaterial("cryo_mist_cold", new Color(0.54f, 0.66f, 0.76f, 0.15f), 8811);
            var densePodMistMat = BuildMistLayerMaterial("cryo_mist_pod_billow", new Color(0.68f, 0.78f, 0.86f, 0.24f), 8821);
            var warmDoorMistMat = BuildMistLayerMaterial("cryo_mist_warm_door", new Color(0.95f, 0.56f, 0.24f, 0.18f), 8837);

            float[] ys = { 0.11f, 0.22f, 0.34f, 0.46f };
            float[] zs = { 3.2f, 5.8f, 8.6f, 11.4f };
            for (int i = 0; i < 4; i++)
            {
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
                q.name = "mist_horizontal_" + i;
                q.transform.SetParent(mistRoot.transform, false);
                q.transform.position = new Vector3((i % 2 == 0 ? -0.35f : 0.20f), ys[i], zs[i]);
                q.transform.rotation = Quaternion.Euler(90f, i * 19f, 0f);
                q.transform.localScale = new Vector3(4.2f, 3.8f, 1f);
                var mr = q.GetComponent<MeshRenderer>();
                mr.sharedMaterial = i >= 3 ? warmDoorMistMat : (i == 0 ? densePodMistMat : coldMistMat);
                mr.shadowCastingMode = ShadowCastingMode.Off;
                mr.receiveShadows = false;
                UnityEngine.Object.DestroyImmediate(q.GetComponent<Collider>());
            }

            Vector3[] wispPos =
            {
                new Vector3(-1.12f, 0.36f, 2.25f),
                new Vector3(-0.78f, 0.30f, 3.60f),
                new Vector3( 0.12f, 0.26f, 6.40f),
                new Vector3(-0.08f, 0.34f, 9.60f),
                new Vector3( 0.05f, 0.42f, 12.10f)
            };
            Vector2[] wispScale =
            {
                new Vector2(2.4f, 0.80f),
                new Vector2(2.8f, 0.72f),
                new Vector2(3.6f, 0.80f),
                new Vector2(4.0f, 0.96f),
                new Vector2(3.8f, 1.05f)
            };
            for (int i = 0; i < wispPos.Length; i++)
            {
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
                q.name = "mist_billow_" + i;
                q.transform.SetParent(mistRoot.transform, false);
                q.transform.position = wispPos[i];
                q.transform.rotation = Quaternion.Euler(-6f, 0f, 0f);
                q.transform.localScale = new Vector3(wispScale[i].x, wispScale[i].y, 1f);
                var mr = q.GetComponent<MeshRenderer>();
                mr.sharedMaterial = i >= 4 ? warmDoorMistMat : (i <= 1 ? densePodMistMat : coldMistMat);
                mr.shadowCastingMode = ShadowCastingMode.Off;
                mr.receiveShadows = false;
                UnityEngine.Object.DestroyImmediate(q.GetComponent<Collider>());
            }
        }

        // =====================================================================
        // FOREGROUND GLOVED HAND + FLASHLIGHT (SHOWING COLLAR + ORANGE BAND!)
        // =====================================================================
        private static GameObject BuildFlashlightRig(
            Transform root,
            Transform cameraTransform,
            GameObject flashlightPrefab,
            GameObject armPrefab)
        {
            var rig = new GameObject("FlashlightHandRig");
            rig.transform.SetParent(root, false);

            // Positioned so ENTIRE gloved hand + ribbed cobalt wrist collar + woven sleeve +
            // rust-orange stripe sit cleanly inside the lower-right foreground!
            Vector3 localPos = cameraTransform.position
                + cameraTransform.right * 0.215f
                + cameraTransform.up * -0.145f
                + cameraTransform.forward * 0.65f;
            Vector3 aimWorld = new Vector3(-0.02f, 0.0f, 2.35f);
            rig.transform.position = localPos;
            rig.transform.rotation = Quaternion.LookRotation((aimWorld - localPos).normalized, cameraTransform.up);

            var flash = UnityEngine.Object.Instantiate(flashlightPrefab, Vector3.zero, Quaternion.identity, rig.transform);
            flash.name = "tactical_flashlight";
            flash.transform.localPosition = Vector3.zero;
            flash.transform.localRotation = Quaternion.identity;

            var arm = UnityEngine.Object.Instantiate(armPrefab, Vector3.zero, Quaternion.identity, rig.transform);
            arm.name = "eva_flashlight_arm_proxy";
            arm.transform.localPosition = Vector3.zero;
            arm.transform.localRotation = Quaternion.identity;

            // Balanced matte pressure-suit fabric (no overexposed pure white, no moire!).
            var sleeveMat = BuildFabricWeaveMaterial("eva_sleeve_weave", new Color(0.54f, 0.51f, 0.46f), 9201);
            var orangeMat = BuildFabricWeaveMaterial("eva_orange_band_weave", new Color(0.68f, 0.24f, 0.04f), 9209);
            var boxUvCache = new Dictionary<Mesh, Mesh>();
            foreach (var r in arm.GetComponentsInChildren<MeshRenderer>(true))
            {
                string path = ValidationUtility.TransformPath(r.transform).ToLowerInvariant();
                string matName = r.sharedMaterial != null ? r.sharedMaterial.name.ToLowerInvariant() : "";
                if (path.Contains("orange_band") || matName.Contains("orange"))
                {
                    AssignBoxUvMesh(r, 4.5f, boxUvCache);
                    r.sharedMaterial = orangeMat;
                }
                else if (path.Contains("forearm_sleeve") || path.Contains("glove_") || path.Contains("finger_i") || path.Contains("finger_m") || path.Contains("finger_r") || path.Contains("finger_l"))
                {
                    AssignBoxUvMesh(r, 4.2f, boxUvCache);
                    r.sharedMaterial = sleeveMat;
                }
                else if (path.Contains("wrist_collar") || matName.Contains("wrist_blue"))
                {
                    var m = new Material(r.sharedMaterial);
                    SetMetallic(m, 0.55f);
                    SetSmoothness(m, 0.58f);
                    r.sharedMaterial = m;
                }
                r.shadowCastingMode = ShadowCastingMode.Off;
            }

            foreach (var r in flash.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (r.name.ToLowerInvariant().Contains("emitter_lens"))
                {
                    var m = CloneAndScaleEmissive(r.sharedMaterial, 2.4f);
                    if (m != null) r.sharedMaterial = m;
                }
                r.shadowCastingMode = ShadowCastingMode.Off;
            }

            // 24 camera-facing soft radial-Gaussian glowing beam billboards marched along local +Z
            // from z = 0.08 m to z = 2.60 m — completely eliminates polygonal cone fan lines!
            var beamTex = CreateGaussianBeamTexture();
            const int sliceCount = 24;
            for (int i = 0; i < sliceCount; i++)
            {
                float t = i / (float)(sliceCount - 1);
                float z = Mathf.Lerp(0.11f, 2.60f, t);
                float radius = 0.048f + z * 0.34f;
                float sliceIntensity = 0.24f / (1f + z * 1.15f);

                var slice = GameObject.CreatePrimitive(PrimitiveType.Quad);
                slice.name = "flashlight_beam_slice_" + i;
                slice.transform.SetParent(rig.transform, false);
                Vector3 worldPos = rig.transform.TransformPoint(new Vector3(0f, 0f, z));
                slice.transform.position = worldPos;
                slice.transform.rotation = Quaternion.LookRotation(worldPos - cameraTransform.position, Vector3.up);
                slice.transform.localScale = new Vector3(radius * 2f, radius * 2f, 1f);

                var mr = slice.GetComponent<MeshRenderer>();
                mr.sharedMaterial = BuildAdditiveBeamSliceMaterial(
                    "flashlight_beam_slice_mat_" + i,
                    beamTex,
                    new Color(1.0f, 0.96f, 0.88f, 1f) * sliceIntensity);
                mr.shadowCastingMode = ShadowCastingMode.Off;
                mr.receiveShadows = false;
                UnityEngine.Object.DestroyImmediate(slice.GetComponent<Collider>());
            }

            return rig;
        }

        // =====================================================================
        // ULTRA-LOW-KEY LIGHTING & POST-PROCESSING
        // =====================================================================
        private static void SetupLighting(GameObject root, Transform flashlightRig, Transform heroPod)
        {
            // 1. Primary crisp warm-white flashlight spot aimed onto the wet barefoot footprints.
            var mainSpotGo = new GameObject("FlashlightMainSpot");
            mainSpotGo.transform.SetParent(flashlightRig, false);
            mainSpotGo.transform.localPosition = new Vector3(0f, 0f, 0.125f);
            mainSpotGo.transform.localRotation = Quaternion.identity;
            var mainSpot = mainSpotGo.AddComponent<Light>();
            mainSpot.type = LightType.Spot;
            mainSpot.color = new Color(1.0f, 0.96f, 0.89f);
            mainSpot.intensity = 58.0f;
            mainSpot.range = 16.0f;
            mainSpot.spotAngle = 48f;
            mainSpot.innerSpotAngle = 22f;
            mainSpot.shadows = LightShadows.Soft;
            mainSpot.shadowStrength = 0.88f;
            mainSpot.renderMode = LightRenderMode.ForcePixel;

            // 2. Soft cool-neutral spill illuminating CA-734 frosted quilted interior & rim!
            var podBounceGo = new GameObject("FlashlightPodSpill");
            podBounceGo.transform.SetParent(root.transform, false);
            podBounceGo.transform.position = new Vector3(-0.30f, 1.38f, 0.50f);
            podBounceGo.transform.LookAt(new Vector3(-1.95f, 0.96f, 1.96f));
            var podBounce = podBounceGo.AddComponent<Light>();
            podBounce.type = LightType.Spot;
            podBounce.color = new Color(0.84f, 0.91f, 0.98f);
            podBounce.intensity = 6.2f;
            podBounce.range = 6.0f;
            podBounce.spotAngle = 68f;
            podBounce.innerSpotAngle = 32f;
            podBounce.shadows = LightShadows.None;

            // 3. Balanced bounced fill on foreground EVA glove so weave, cobalt collar & orange stripe read clearly.
            var gloveFill = ValidationUtility.AddPointLight(root, "FlashlightGloveBounce",
                flashlightRig.position + new Vector3(-0.42f, 0.34f, -0.35f),
                2.5f, 1.25f, new Color(0.88f, 0.92f, 0.96f), false);
            gloveFill.renderMode = LightRenderMode.ForcePixel;

            // 4. Warm orange floor-grazing spotlight spilling OUT of the open doorway!
            var doorSpillGo = new GameObject("DoorwayOrangeFloorSpill");
            doorSpillGo.transform.SetParent(root.transform, false);
            doorSpillGo.transform.position = new Vector3(0.05f, 1.35f, EndwallZ + 0.55f);
            doorSpillGo.transform.LookAt(new Vector3(0.05f, 0.0f, 3.0f));
            var doorSpill = doorSpillGo.AddComponent<Light>();
            doorSpill.type = LightType.Spot;
            doorSpill.color = new Color(1.0f, 0.46f, 0.13f);
            doorSpill.intensity = 28.0f;
            doorSpill.range = 17.0f;
            doorSpill.spotAngle = 44f;
            doorSpill.innerSpotAngle = 18f;
            doorSpill.shadows = LightShadows.None;
            doorSpill.renderMode = LightRenderMode.ForcePixel;

            // 5. Warm amber practicals inside the open doorway & receding corridor (no flat blown back wall!).
            ValidationUtility.AddPointLight(root, "DoorwayLintelWarm", new Vector3(0f, 2.25f, EndwallZ - 0.15f), 5.2f, 5.2f, new Color(1.0f, 0.50f, 0.14f));
            ValidationUtility.AddPointLight(root, "CorridorWarmNear", new Vector3(0f, 1.65f, EndwallZ + 1.85f), 6.8f, 9.5f, new Color(1.0f, 0.46f, 0.12f));
            ValidationUtility.AddPointLight(root, "CorridorWarmFar", new Vector3(0f, 1.65f, EndwallZ + 4.80f), 6.5f, 6.8f, new Color(1.0f, 0.40f, 0.09f));

            // 6. Tight emerald green beacons.
            ValidationUtility.AddPointLight(root, "BeaconGreenLeft", new Vector3(-1.46f, 1.66f, EndwallZ - 0.45f), 2.0f, 1.6f, new Color(0.10f, 0.96f, 0.46f));
            ValidationUtility.AddPointLight(root, "BeaconGreenRight", new Vector3(1.46f, 1.66f, EndwallZ - 0.45f), 2.0f, 1.6f, new Color(0.10f, 0.96f, 0.46f));

            // 7. Restrained cold accents (subtle blue-steel ribs & pipes, deep brooding shadows!).
            if (heroPod != null)
            {
                ValidationUtility.AddPointLight(root, "HeroPodCrownCyan", new Vector3(-1.75f, 2.15f, heroPod.position.z + 0.12f), 3.0f, 1.8f, new Color(0.22f, 0.72f, 1.0f));
                ValidationUtility.AddPointLight(root, "HeroPodFootMint", new Vector3(-1.12f, 0.24f, heroPod.position.z - 0.10f), 1.15f, 0.35f, new Color(0.45f, 0.78f, 0.82f));
            }
            ValidationUtility.AddPointLight(root, "MidHallColdCeilingLeft", new Vector3(-0.90f, 3.35f, 4.6f), 6.2f, 1.35f, new Color(0.42f, 0.68f, 0.90f));
            ValidationUtility.AddPointLight(root, "MidHallColdCeilingRight", new Vector3(0.90f, 3.35f, 9.2f), 5.8f, 0.95f, new Color(0.42f, 0.66f, 0.88f));
        }

        private static void BakeHallReflectionProbe(Transform parent)
        {
            var probeGo = new GameObject("HallWetFloorReflectionProbe");
            probeGo.transform.SetParent(parent, false);
            probeGo.transform.position = new Vector3(0f, 1.15f, 4.5f);
            var probe = probeGo.AddComponent<ReflectionProbe>();
            probe.mode = ReflectionProbeMode.Realtime;
            probe.refreshMode = ReflectionProbeRefreshMode.ViaScripting;
            probe.timeSlicingMode = ReflectionProbeTimeSlicingMode.NoTimeSlicing;
            probe.size = new Vector3(6.5f, 5.0f, 20.0f);
            probe.resolution = 256;
            probe.intensity = 1.25f;
            probe.RenderProbe();
        }

        private static void CreatePostVolume(GameObject root)
        {
            var volumeGo = new GameObject("reference06 post volume");
            volumeGo.transform.SetParent(root.transform, false);
            var volume = volumeGo.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 20f;
            volume.weight = 1f;

            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            profile.name = "reference06 lookdev profile";
            volume.sharedProfile = profile;

            var tonemapping = profile.Add<Tonemapping>(true);
            tonemapping.mode.value = TonemappingMode.ACES;

            var colorAdjustments = profile.Add<ColorAdjustments>(true);
            colorAdjustments.postExposure.value = 0.42f;
            colorAdjustments.contrast.value = 18f;
            colorAdjustments.saturation.value = -3f;

            var bloom = profile.Add<Bloom>(true);
            bloom.threshold.value = 0.82f;
            bloom.intensity.value = 0.48f;
            bloom.scatter.value = 0.56f;
            bloom.highQualityFiltering.value = true;

            var vignette = profile.Add<Vignette>(true);
            vignette.center.value = new Vector2(0.50f, 0.50f);
            vignette.intensity.value = 0.24f;
            vignette.smoothness.value = 0.52f;
            vignette.rounded.value = false;

            var grain = profile.Add<FilmGrain>(true);
            grain.type.value = FilmGrainLookup.Thin1;
            grain.intensity.value = 0.055f;
            grain.response.value = 0.84f;
        }

        // =====================================================================
        // PROCEDURAL PBR TEXTURES
        // =====================================================================
        private static Material BuildWetFloorMaterial()
        {
            const int sz = 512;
            var albedo = new Texture2D(sz, sz, TextureFormat.RGBA32, true, false);
            var metGloss = new Texture2D(sz, sz, TextureFormat.RGBA32, true, true);
            var bump = new Texture2D(sz, sz, TextureFormat.RGBA32, true, true);

            var aPx = new Color32[sz * sz];
            var mPx = new Color32[sz * sz];
            var hField = new float[sz * sz];

            for (int y = 0; y < sz; y++)
            {
                float v = y / (float)sz;
                for (int x = 0; x < sz; x++)
                {
                    float u = x / (float)sz;
                    float wu = u + (Fbm01(u, v, 101) - 0.5f) * 0.14f;
                    float wv = v + (Fbm01(u, v, 109) - 0.5f) * 0.14f;
                    float puddle = Fbm01(wu * 1.4f, wv * 1.4f, 127);
                    float fine = TileNoise(u * 28f, v * 28f, 28, 28, 139);
                    float scuff = TileNoise(wu * 14f, wv * 34f, 14, 34, 151);

                    float wetness = GlslSmoothStep(0.36f, 0.62f, puddle);
                    float baseVal = Mathf.Lerp(0.155f, 0.068f, wetness) + (fine - 0.5f) * 0.018f + (scuff > 0.88f ? 0.024f : 0f);
                    aPx[y * sz + x] = new Color(baseVal * 0.94f, baseVal * 0.97f, baseVal * 1.04f, 1f);

                    float smooth = Mathf.Lerp(0.42f, 0.96f, wetness) + (fine - 0.5f) * 0.04f;
                    byte sb = (byte)Mathf.Clamp(Mathf.RoundToInt(smooth * 255f), 0, 255);
                    byte mb = (byte)Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(0.28f, 0.12f, wetness) * 255f), 0, 255);
                    mPx[y * sz + x] = new Color32(mb, mb, mb, sb);
                    hField[y * sz + x] = Mathf.Lerp(fine * 0.7f + scuff * 0.3f, 0.5f, wetness * 0.88f);
                }
            }
            albedo.SetPixels32(aPx); albedo.Apply();
            metGloss.SetPixels32(mPx); metGloss.Apply();
            WriteNormalMap(bump, hField, sz, 1.15f);

            var mat = MakeUrpLit("archive_wet_floor_pbr", Color.white, 0.25f, 0.85f);
            mat.SetTexture("_BaseMap", albedo);
            mat.SetTexture("_MetallicGlossMap", metGloss);
            mat.SetFloat("_Smoothness", 1.0f);
            mat.SetTexture("_BumpMap", bump);
            mat.SetFloat("_BumpScale", 0.45f);
            mat.EnableKeyword("_METALLICSPECGLOSSMAP");
            mat.EnableKeyword("_NORMALMAP");
            return mat;
        }

        // Soft puffy frosted off-white diamond-quilted fabric (NOT thick black grid lines!).
        private static Material BuildQuiltedCushionMaterial(string name, Color tint, int seed)
        {
            const int sz = 512;
            var albedo = new Texture2D(sz, sz, TextureFormat.RGBA32, true, false);
            var bump = new Texture2D(sz, sz, TextureFormat.RGBA32, true, true);
            var aPx = new Color32[sz * sz];
            var hField = new float[sz * sz];

            for (int y = 0; y < sz; y++)
            {
                float v = y / (float)sz;
                for (int x = 0; x < sz; x++)
                {
                    float u = x / (float)sz;
                    float du = (u + v) * 6f;
                    float dv = (u - v) * 6f;
                    float fu = Mathf.Abs(du - Mathf.Floor(du) - 0.5f) * 2f;
                    float fv = Mathf.Abs(dv - Mathf.Floor(dv) - 0.5f) * 2f;
                    float seamDist = Mathf.Min(1f - fu, 1f - fv);
                    float pillow = Mathf.Pow(GlslSmoothStep(0.0f, 0.48f, seamDist), 0.42f);
                    float stitch = (seamDist < 0.025f) ? 0.78f : 1.0f;
                    float frost = Fbm01(u * 2.2f, v * 2.2f, seed);
                    float grain = TileNoise(u * 48f, v * 48f, 48, 48, seed + 19);

                    float lum = Mathf.Lerp(0.76f, 0.98f, pillow) * stitch;
                    lum = Mathf.Lerp(lum, 1.0f, GlslSmoothStep(0.55f, 0.85f, frost) * 0.35f);
                    lum += (grain - 0.5f) * 0.03f;
                    aPx[y * sz + x] = new Color(
                        Mathf.Clamp01(tint.r * lum),
                        Mathf.Clamp01(tint.g * lum),
                        Mathf.Clamp01(tint.b * lum), 1f);
                    hField[y * sz + x] = pillow * 0.88f + grain * 0.12f;
                }
            }
            albedo.SetPixels32(aPx); albedo.Apply();
            WriteNormalMap(bump, hField, sz, 2.2f);

            var mat = MakeUrpLit(name, Color.white, 0.02f, 0.20f);
            mat.SetTexture("_BaseMap", albedo);
            mat.SetTexture("_BumpMap", bump);
            mat.SetFloat("_BumpScale", 0.72f);
            mat.EnableKeyword("_NORMALMAP");
            return mat;
        }

        private static Material BuildFrostedCanopyGlassMaterial(bool heavyHeroFrost)
        {
            const int sz = 512;
            var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, true, false);
            var px = new Color32[sz * sz];

            for (int y = 0; y < sz; y++)
            {
                float v = y / (float)sz;
                for (int x = 0; x < sz; x++)
                {
                    float u = x / (float)sz;
                    float edgeX = Mathf.Min(u, 1f - u) * 2f;
                    float edgeY = Mathf.Min(v, 1f - v) * 2f;
                    float distFromEdge = Mathf.Min(edgeX, edgeY);

                    float n1 = Fbm01(u * 2.5f, v * 2.5f, 6011);
                    float n2 = TileNoise(u * 24f, v * 24f, 24, 24, 6029);
                    float n3 = TileNoise(u * 56f, v * 56f, 56, 56, 6043);
                    float dendritic = n1 * 0.55f + n2 * 0.30f + n3 * 0.15f;

                    float borderBand = heavyHeroFrost ? 0.44f : 0.24f;
                    float frostMask = GlslSmoothStep(borderBand + 0.18f, 0.02f, distFromEdge + (dendritic - 0.5f) * 0.38f);
                    float haze = heavyHeroFrost ? 0.24f : 0.16f;
                    float alpha = Mathf.Clamp01(Mathf.Lerp(haze, heavyHeroFrost ? 0.90f : 0.60f, frostMask));

                    Color col = Color.Lerp(new Color(0.28f, 0.40f, 0.50f), new Color(0.84f, 0.90f, 0.95f), frostMask);
                    col.a = alpha;
                    px[y * sz + x] = col;
                }
            }
            tex.SetPixels32(px);
            tex.Apply();
            tex.wrapMode = TextureWrapMode.Clamp;

            var mat = MakeTransparentLit("canopy_frosted_glass_" + (heavyHeroFrost ? "hero" : "closed"), Color.white, 0.0f, heavyHeroFrost ? 0.60f : 0.80f);
            mat.SetTexture("_BaseMap", tex);
            return mat;
        }

        private static Material BuildFrostCrustMaterial()
        {
            const int sz = 256;
            var albedo = new Texture2D(sz, sz, TextureFormat.RGBA32, true, false);
            var bump = new Texture2D(sz, sz, TextureFormat.RGBA32, true, true);
            var px = new Color32[sz * sz];
            var hField = new float[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                float v = y / (float)sz;
                for (int x = 0; x < sz; x++)
                {
                    float u = x / (float)sz;
                    float n = Fbm01(u * 3f, v * 3f, 7013) * 0.6f + TileNoise(u * 32f, v * 32f, 32, 32, 7019) * 0.4f;
                    float lum = Mathf.Lerp(0.68f, 0.94f, n);
                    px[y * sz + x] = new Color(lum * 0.90f, lum * 0.95f, lum, 1f);
                    hField[y * sz + x] = n;
                }
            }
            albedo.SetPixels32(px); albedo.Apply();
            WriteNormalMap(bump, hField, sz, 2.4f);

            var mat = MakeUrpLit("archive_frost_crust_pbr", Color.white, 0.0f, 0.56f);
            mat.SetTexture("_BaseMap", albedo);
            mat.SetTexture("_BumpMap", bump);
            mat.SetFloat("_BumpScale", 0.7f);
            mat.EnableKeyword("_NORMALMAP");
            return mat;
        }

        private static Material BuildWeatheredMetalMaterial(string name, Color baseCol, float metallic, float smoothness, int seed, float grimeAmt)
        {
            var tex = CreateGrimeAlbedoTexture(name + "_tex", baseCol, seed, grimeAmt);
            var mat = MakeUrpLit(name, Color.white, metallic, smoothness);
            mat.SetTexture("_BaseMap", tex);
            return mat;
        }

        private static Material BuildWeatheredPaintMaterial(string name, Color baseCol, float metallic, float smoothness, int seed, float grimeAmt)
        {
            var tex = CreateGrimeAlbedoTexture(name + "_tex", baseCol, seed, grimeAmt);
            var mat = MakeUrpLit(name, Color.white, metallic, smoothness);
            mat.SetTexture("_BaseMap", tex);
            return mat;
        }

        private static Material BuildFabricWeaveMaterial(string name, Color baseCol, int seed)
        {
            const int sz = 256;
            var albedo = new Texture2D(sz, sz, TextureFormat.RGBA32, true, false);
            var bump = new Texture2D(sz, sz, TextureFormat.RGBA32, true, true);
            var px = new Color32[sz * sz];
            var hField = new float[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                float v = y / (float)sz;
                for (int x = 0; x < sz; x++)
                {
                    float u = x / (float)sz;
                    float wx = Mathf.Sin(u * Mathf.PI * 36f) * 0.5f + 0.5f;
                    float wy = Mathf.Sin(v * Mathf.PI * 36f) * 0.5f + 0.5f;
                    float weave = ((int)(u * 18f) + (int)(v * 18f)) % 2 == 0 ? wx : wy;
                    float dirt = Fbm01(u * 2f, v * 2f, seed);
                    float lum = Mathf.Lerp(0.84f, 1.0f, weave * 0.5f + 0.5f) * Mathf.Lerp(0.76f, 1.0f, dirt);
                    px[y * sz + x] = new Color(baseCol.r * lum, baseCol.g * lum, baseCol.b * lum, 1f);
                    hField[y * sz + x] = weave * 0.6f + dirt * 0.4f;
                }
            }
            albedo.SetPixels32(px); albedo.Apply();
            WriteNormalMap(bump, hField, sz, 0.9f);
            var mat = MakeUrpLit(name, Color.white, 0.0f, 0.14f);
            mat.SetTexture("_BaseMap", albedo);
            mat.SetTexture("_BumpMap", bump);
            mat.SetFloat("_BumpScale", 0.22f);
            mat.EnableKeyword("_NORMALMAP");
            return mat;
        }

        private static Material BuildCorrugatedHoseMaterial()
        {
            const int sz = 256;
            var albedo = new Texture2D(sz, sz, TextureFormat.RGBA32, true, false);
            var bump = new Texture2D(sz, sz, TextureFormat.RGBA32, true, true);
            var px = new Color32[sz * sz];
            var hField = new float[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                float v = y / (float)sz;
                float rib = Mathf.Sin(v * Mathf.PI * 40f) * 0.5f + 0.5f;
                for (int x = 0; x < sz; x++)
                {
                    float u = x / (float)sz;
                    float frost = GlslSmoothStep(0.58f, 0.85f, Fbm01(u * 2f, v * 2f, 5501));
                    float baseV = Mathf.Lerp(0.06f, 0.18f, rib);
                    Color c = Color.Lerp(new Color(baseV, baseV * 1.05f, baseV * 1.1f), new Color(0.60f, 0.66f, 0.72f), frost * 0.45f);
                    px[y * sz + x] = c;
                    hField[y * sz + x] = rib;
                }
            }
            albedo.SetPixels32(px); albedo.Apply();
            WriteNormalMap(bump, hField, sz, 3.2f);
            var mat = MakeUrpLit("corrugated_hose_pbr", Color.white, 0.35f, 0.46f);
            mat.SetTexture("_BaseMap", albedo);
            mat.SetTexture("_BumpMap", bump);
            mat.SetFloat("_BumpScale", 1.15f);
            mat.EnableKeyword("_NORMALMAP");
            return mat;
        }

        private static Material BuildWetCableMaterial()
        {
            return BuildWeatheredMetalMaterial("wet_umbilical_cable", new Color(0.07f, 0.08f, 0.09f), 0.18f, 0.68f, 5603, 0.28f);
        }

        private static Material BuildHazardStripeMaterial()
        {
            const int sz = 256;
            var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, true, false);
            var px = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                float v = y / (float)sz;
                for (int x = 0; x < sz; x++)
                {
                    float u = x / (float)sz;
                    float s = (u + v) * 5f;
                    bool yellow = (s - Mathf.Floor(s)) < 0.5f;
                    float dirt = Mathf.Lerp(0.62f, 1.0f, Fbm01(u, v, 3109));
                    Color c = yellow
                        ? new Color(0.68f * dirt, 0.45f * dirt, 0.08f * dirt)
                        : new Color(0.06f * dirt, 0.065f * dirt, 0.07f * dirt);
                    px[y * sz + x] = c;
                }
            }
            tex.SetPixels32(px); tex.Apply();
            var mat = MakeUrpLit("door_hazard_stripe_pbr", Color.white, 0.14f, 0.36f);
            mat.SetTexture("_BaseMap", tex);
            return mat;
        }

        private static Material BuildPodIdPlateMaterial(string podId, bool isHero)
        {
            const int w = 512;
            const int h = 256;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            var px = new Color32[w * h];
            int seed = (int)(StableHash01(podId) * 9973f) + 17;

            for (int y = 0; y < h; y++)
            {
                float v = y / (float)h;
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)w;
                    float dirt = Fbm01(u * 2f, v * 2f, seed);
                    float drip = TileNoise(u * 14f, v * 3f, 14, 3, seed + 31);
                    float grime = Mathf.Clamp01((dirt - 0.35f) * 0.6f + (drip > 0.72f ? 0.25f : 0f));
                    Color col = Color.Lerp(new Color(0.76f, 0.53f, 0.14f), new Color(0.26f, 0.20f, 0.11f), grime * (isHero ? 0.46f : 0.38f));
                    if (x < 6 || x >= w - 6 || y < 6 || y >= h - 6) col *= 0.45f;
                    px[y * w + x] = col;
                }
            }

            DrawBitmapString(px, w, h, podId, 52, 118, 9, new Color32(20, 22, 24, 255));
            DrawWarningTriangle(px, w, h, w / 2, 56, 36, new Color32(20, 22, 24, 255));
            tex.SetPixels32(px); tex.Apply();

            var mat = MakeUrpLit("pod_id_decal_" + podId, Color.white, 0.08f, 0.34f);
            mat.SetTexture("_BaseMap", tex);
            return mat;
        }

        private static Material BuildDiagnosticScreenMaterial(string podId, bool isHero)
        {
            const int sz = 256;
            var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, true, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            var px = new Color32[sz * sz];
            Color bg = new Color(0.02f, 0.08f, 0.07f);
            Color fg = isHero ? new Color(0.28f, 0.96f, 0.74f) : new Color(0.18f, 0.76f, 0.56f);

            for (int y = 0; y < sz; y++)
            {
                float scan = (y % 4 == 0) ? 0.72f : 1.0f;
                for (int x = 0; x < sz; x++)
                {
                    bool frame = x < 10 || x > sz - 11 || y < 10 || y > sz - 11;
                    Color c = frame ? fg * 0.65f : bg;
                    if (y > 200 && y < 224 && x > 22 && x < 234) c = fg * 0.85f;
                    if (y > 40 && y < 185 && (y % 26 < 10) && x > 26 && x < 120 + ((x * 7 + y) % 80)) c = fg * 0.75f;
                    px[y * sz + x] = c * scan;
                }
            }
            tex.SetPixels32(px); tex.Apply();

            var mat = MakeUrpLit("pod_screen_mat_" + podId, Color.white, 0.0f, 0.85f);
            mat.SetTexture("_BaseMap", tex);
            mat.EnableKeyword("_EMISSION");
            mat.SetTexture("_EmissionMap", tex);
            mat.SetColor("_EmissionColor", Color.white * (isHero ? 1.85f : 1.25f));
            return mat;
        }

        // Solid dark glossy wet barefoot imprint with crisp bright icy condensation sheen!
        private static Material BuildFootprintMaterial(bool isLeft)
        {
            const int w = 256;
            const int h = 512;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            var px = new Color32[w * h];

            Vector2[] toes =
            {
                new Vector2(0.68f, 0.86f),
                new Vector2(0.51f, 0.89f),
                new Vector2(0.38f, 0.87f),
                new Vector2(0.27f, 0.83f),
                new Vector2(0.18f, 0.77f)
            };
            float[] toeRx = { 0.092f, 0.058f, 0.050f, 0.045f, 0.038f };
            float[] toeRy = { 0.075f, 0.054f, 0.048f, 0.044f, 0.038f };

            for (int y = 0; y < h; y++)
            {
                float v = y / (float)h;
                for (int x = 0; x < w; x++)
                {
                    float uRaw = x / (float)w;
                    float u = isLeft ? uRaw : (1f - uRaw);

                    float dHeel = EllipDist(u, v, 0.49f, 0.17f, 0.19f, 0.14f);
                    float dArch = EllipDist(u, v, 0.34f, 0.42f, 0.14f, 0.21f);
                    float dBall = EllipDist(u, v, 0.49f, 0.64f, 0.29f, 0.14f);
                    float dMin = Mathf.Min(dHeel, Mathf.Min(dArch, dBall));
                    for (int t = 0; t < 5; t++)
                        dMin = Mathf.Min(dMin, EllipDist(u, v, toes[t].x, toes[t].y, toeRx[t], toeRy[t]));

                    float inside = GlslSmoothStep(1.04f, 0.80f, dMin);
                    float micro = 0.86f + 0.14f * Fbm01(u * 3.0f, v * 3.0f, isLeft ? 7717 : 7727);
                    float alpha = Mathf.Clamp01(inside * 0.90f * micro);

                    // Solid dark wet glossy puddle imprint (no white chalk outline!).
                    float softRim = GlslSmoothStep(1.04f, 0.90f, dMin) * (1f - GlslSmoothStep(0.90f, 0.72f, dMin));
                    Color wetCore = new Color(0.008f, 0.011f, 0.016f);
                    Color dampSheen = new Color(0.18f, 0.19f, 0.21f);
                    Color final = Color.Lerp(wetCore, dampSheen, softRim * 0.35f);
                    final.a = alpha;
                    px[y * w + x] = final;
                }
            }
            tex.SetPixels32(px); tex.Apply();

            var mat = MakeTransparentLit("wet_footprint_" + (isLeft ? "L" : "R"), Color.white, 0.25f, 0.98f);
            mat.SetTexture("_BaseMap", tex);
            return mat;
        }

        private static Material BuildMistLayerMaterial(string name, Color tint, int seed)
        {
            const int sz = 256;
            var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            var px = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                float v = y / (float)sz;
                for (int x = 0; x < sz; x++)
                {
                    float u = x / (float)sz;
                    float dx = (u - 0.5f) * 2f;
                    float dy = (v - 0.5f) * 2f;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float radial = GlslSmoothStep(0.95f, 0.25f, r);
                    float cloud = Fbm01(u * 2.0f, v * 2.0f, seed);
                    float a = radial * GlslSmoothStep(0.28f, 0.78f, cloud) * tint.a;
                    px[y * sz + x] = new Color(tint.r, tint.g, tint.b, a);
                }
            }
            tex.SetPixels32(px); tex.Apply();
            return MakeTransparentUnlit(name, Color.white, tex);
        }

        private static Texture2D CreateGaussianBeamTexture()
        {
            const int sz = 128;
            // Linear texture so Gaussian falloff is NOT crushed by sRGB-to-linear pow(x, 2.2)!
            var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false, true) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                float v = y / (float)(sz - 1);
                float dy = (v - 0.5f) * 2f;
                for (int x = 0; x < sz; x++)
                {
                    float u = x / (float)(sz - 1);
                    float dx = (u - 0.5f) * 2f;
                    float rNorm = Mathf.Sqrt(dx * dx + dy * dy);
                    // Guaranteed exact zero well before quad edge!
                    float gauss = Mathf.Exp(-3.6f * rNorm * rNorm) * GlslSmoothStep(1.0f, 0.68f, rNorm);
                    float dust = 0.86f + 0.14f * Fbm01(u * 2f, v * 2f, 9901);
                    float a = Mathf.Clamp01(gauss * dust);
                    byte b = (byte)Mathf.RoundToInt(a * 255f);
                    px[y * sz + x] = new Color32(b, b, b, b);
                }
            }
            tex.SetPixels32(px); tex.Apply();
            return tex;
        }

        private static Material BuildAdditiveBeamSliceMaterial(string name, Texture2D tex, Color colorScale)
        {
            var mat = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { name = name };
            mat.SetTexture("_BaseMap", tex);
            colorScale.a = 1f;
            mat.SetColor("_BaseColor", colorScale);
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 2f);
            mat.SetFloat("_AlphaClip", 0f);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.SetInt("_SrcBlend", (int)BlendMode.One);
            mat.SetInt("_DstBlend", (int)BlendMode.One);
            mat.SetInt("_SrcBlendAlpha", (int)BlendMode.One);
            mat.SetInt("_DstBlendAlpha", (int)BlendMode.One);
            mat.SetInt("_ZWrite", 0);
            mat.SetInt("_Cull", 0);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.renderQueue = (int)RenderQueue.Transparent + 20;
            return mat;
        }

        // =====================================================================
        // MESH HELPERS
        // =====================================================================
        private static Mesh CreateIrregularCrystalMesh(int seed)
        {
            var baseGo = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Mesh src = UnityEngine.Object.Instantiate(baseGo.GetComponent<MeshFilter>().sharedMesh);
            UnityEngine.Object.DestroyImmediate(baseGo);
            var verts = src.vertices;
            var rng = new System.Random(seed);
            for (int i = 0; i < verts.Length; i++)
            {
                float j = 0.72f + (float)rng.NextDouble() * 0.62f;
                verts[i] *= j;
            }
            src.vertices = verts;
            src.RecalculateNormals();
            return src;
        }

        private static void CreateTubeAlongPoints(Transform parent, string name, Vector3[] ctrl, float radius, Material mat, bool corrugated)
        {
            var pts = SampleCatmull(ctrl, 24);
            const int rings = 14;
            var verts = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();
            float totalLen = 0f;
            var lens = new float[pts.Count];
            for (int i = 1; i < pts.Count; i++) { totalLen += Vector3.Distance(pts[i - 1], pts[i]); lens[i] = totalLen; }
            for (int i = 0; i < pts.Count; i++)
            {
                Vector3 fwd = i == 0 ? (pts[1] - pts[0]).normalized : (i == pts.Count - 1 ? (pts[i] - pts[i - 1]).normalized : (pts[i + 1] - pts[i - 1]).normalized);
                Vector3 right = Vector3.Cross(Vector3.up, fwd);
                if (right.sqrMagnitude < 1e-4f) right = Vector3.Cross(Vector3.right, fwd);
                right.Normalize();
                Vector3 up = Vector3.Cross(fwd, right).normalized;
                float rMod = corrugated ? radius * (1f + 0.14f * Mathf.Sin(lens[i] * 95f)) : radius;

                for (int j = 0; j <= rings; j++)
                {
                    float a = j * Mathf.PI * 2f / rings;
                    verts.Add(pts[i] + (Mathf.Cos(a) * right + Mathf.Sin(a) * up) * rMod);
                    uvs.Add(new Vector2(j / (float)rings, lens[i] * 1.5f));
                }
            }
            int stride = rings + 1;
            for (int i = 0; i < pts.Count - 1; i++)
            for (int j = 0; j < rings; j++)
            {
                int a = i * stride + j, b = a + 1, c = (i + 1) * stride + j, d = c + 1;
                tris.Add(a); tris.Add(c); tris.Add(b); tris.Add(b); tris.Add(c); tris.Add(d);
            }
            var mesh = new Mesh { name = name + "_mesh" };
            mesh.SetVertices(verts); mesh.SetUVs(0, uvs); mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals(); mesh.RecalculateTangents();
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
        }

        private static List<Vector3> SampleCatmull(Vector3[] p, int steps)
        {
            var res = new List<Vector3>();
            for (int s = 0; s <= steps; s++)
            {
                float t = s / (float)steps * (p.Length - 1);
                int i = Mathf.Clamp(Mathf.FloorToInt(t), 0, p.Length - 2);
                float u = t - i;
                Vector3 p0 = p[Mathf.Max(0, i - 1)], p1 = p[i], p2 = p[i + 1], p3 = p[Mathf.Min(p.Length - 1, i + 2)];
                float u2 = u * u, u3 = u2 * u;
                res.Add(0.5f * ((2f * p1) + (-p0 + p2) * u + (2f * p0 - 5f * p1 + 4f * p2 - p3) * u2 + (-p0 + 3f * p1 - 3f * p2 + p3) * u3));
            }
            return res;
        }

        private static Mesh CreateOpenConeMesh(float r0, float r1, float len, int segs, int rings)
        {
            var verts = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();
            for (int i = 0; i <= rings; i++)
            {
                float v = i / (float)rings;
                float r = Mathf.Lerp(r0, r1, v);
                float z = v * len;
                for (int j = 0; j <= segs; j++)
                {
                    float u = j / (float)segs;
                    float a = u * Mathf.PI * 2f;
                    verts.Add(new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, z));
                    uvs.Add(new Vector2(u, v));
                }
            }
            int stride = segs + 1;
            for (int i = 0; i < rings; i++)
            for (int j = 0; j < segs; j++)
            {
                int a = i * stride + j, b = a + 1, c = (i + 1) * stride + j, d = c + 1;
                tris.Add(a); tris.Add(c); tris.Add(b); tris.Add(b); tris.Add(c); tris.Add(d);
            }
            var mesh = new Mesh { name = "open_beam_cone" };
            mesh.SetVertices(verts); mesh.SetUVs(0, uvs); mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            return mesh;
        }

        private static Mesh CreateTaperedIcicleMesh()
        {
            const int segs = 7;
            var verts = new List<Vector3> { Vector3.down };
            for (int i = 0; i < segs; i++)
            {
                float a = i * Mathf.PI * 2f / segs;
                verts.Add(new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)));
            }
            verts.Add(Vector3.zero);
            var tris = new List<int>();
            for (int i = 0; i < segs; i++)
            {
                int a = 1 + i, b = 1 + (i + 1) % segs;
                tris.Add(0); tris.Add(b); tris.Add(a);
                tris.Add(1 + segs); tris.Add(a); tris.Add(b);
            }
            var mesh = new Mesh { name = "tapered_icicle" };
            mesh.SetVertices(verts); mesh.SetTriangles(tris, 0); mesh.RecalculateNormals();
            return mesh;
        }

        private static void AssignBoxUvMesh(MeshRenderer r, float scale, Dictionary<Mesh, Mesh> cache)
        {
            var mf = r.GetComponent<MeshFilter>();
            if (mf == null || mf.sharedMesh == null) return;
            Mesh src = mf.sharedMesh;
            if (!cache.TryGetValue(src, out Mesh uvMesh))
            {
                uvMesh = UnityEngine.Object.Instantiate(src);
                Vector3[] v = uvMesh.vertices;
                Vector3[] n = uvMesh.normals;
                var uv = new Vector2[v.Length];
                for (int i = 0; i < v.Length; i++)
                {
                    Vector3 nm = i < n.Length ? n[i] : Vector3.up;
                    float ax = Mathf.Abs(nm.x), ay = Mathf.Abs(nm.y), az = Mathf.Abs(nm.z);
                    if (ax >= ay && ax >= az) uv[i] = new Vector2(v[i].z, v[i].y) * scale;
                    else if (ay >= az) uv[i] = new Vector2(v[i].x, v[i].z) * scale;
                    else uv[i] = new Vector2(v[i].x, v[i].y) * scale;
                }
                uvMesh.uv = uv;
                uvMesh.RecalculateTangents();
                cache[src] = uvMesh;
            }
            mf.sharedMesh = uvMesh;
        }

        private static Mesh CreatePlanarUvMeshForCanopy(Mesh src)
        {
            var copy = UnityEngine.Object.Instantiate(src);
            Vector3[] v = copy.vertices;
            Bounds b = copy.bounds;
            var uv = new Vector2[v.Length];
            for (int i = 0; i < v.Length; i++)
                uv[i] = new Vector2(Mathf.InverseLerp(b.min.x, b.max.x, v[i].x), Mathf.InverseLerp(b.min.z, b.max.z, v[i].z));
            copy.uv = uv;
            copy.RecalculateTangents();
            return copy;
        }

        private static void DrawBitmapString(Color32[] px, int w, int h, string text, int x0, int y0, int scale, Color32 col)
        {
            int cursor = x0;
            foreach (char ch in text)
            {
                string[] rows = GlyphRows(ch);
                for (int r = 0; r < rows.Length; r++)
                for (int c = 0; c < rows[r].Length; c++)
                {
                    if (rows[r][c] != '1') continue;
                    for (int sy = 0; sy < scale; sy++)
                    for (int sx = 0; sx < scale; sx++)
                    {
                        int pxX = cursor + c * scale + sx;
                        int pxY = y0 + (rows.Length - 1 - r) * scale + sy;
                        if (pxX >= 0 && pxX < w && pxY >= 0 && pxY < h) px[pxY * w + pxX] = col;
                    }
                }
                cursor += 6 * scale;
            }
        }

        private static void DrawWarningTriangle(Color32[] px, int w, int h, int cx, int cy, int half, Color32 col)
        {
            for (int y = cy - half; y <= cy + half; y++)
            {
                float t = (y - (cy - half)) / (float)(half * 2);
                int span = Mathf.RoundToInt(Mathf.Lerp(half * 1.15f, 0f, t));
                for (int x = cx - span; x <= cx + span; x++)
                {
                    bool border = (y < cy - half + 6) || (Mathf.Abs(Mathf.Abs(x - cx) - span) < 6);
                    bool exclaim = (Mathf.Abs(x - cx) <= 4) && ((y >= cy - half + 18 && y <= cy + 4) || (y >= cy - half + 9 && y <= cy - half + 14));
                    if ((border || exclaim) && x >= 0 && x < w && y >= 0 && y < h) px[y * w + x] = col;
                }
            }
        }

        private static string[] GlyphRows(char c)
        {
            switch (c)
            {
                case 'C': return new[] { "01110", "10001", "10000", "10000", "10000", "10001", "01110" };
                case 'A': return new[] { "01110", "10001", "10001", "11111", "10001", "10001", "10001" };
                case '-': return new[] { "00000", "00000", "00000", "11111", "00000", "00000", "00000" };
                case '0': return new[] { "01110", "10011", "10101", "10101", "11001", "10001", "01110" };
                case '1': return new[] { "00100", "01100", "00100", "00100", "00100", "00100", "01110" };
                case '2': return new[] { "01110", "10001", "00001", "00110", "01000", "10000", "11111" };
                case '3': return new[] { "11110", "00001", "00001", "01110", "00001", "00001", "11110" };
                case '4': return new[] { "00010", "00110", "01010", "10010", "11111", "00010", "00010" };
                case '5': return new[] { "11111", "10000", "11110", "00001", "00001", "10001", "01110" };
                case '6': return new[] { "01110", "10000", "11110", "10001", "10001", "10001", "01110" };
                case '7': return new[] { "11111", "00001", "00010", "00100", "01000", "01000", "01000" };
                case '8': return new[] { "01110", "10001", "10001", "01110", "10001", "10001", "01110" };
                case '9': return new[] { "01110", "10001", "10001", "01111", "00001", "00010", "01100" };
                default: return new[] { "00000", "00000", "00000", "00000", "00000", "00000", "00000" };
            }
        }

        private static Texture2D CreateGrimeAlbedoTexture(string name, Color baseCol, int seed, float amplitude)
        {
            const int sz = 256;
            var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, true, false) { name = name };
            var px = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                float v = y / (float)sz;
                for (int x = 0; x < sz; x++)
                {
                    float u = x / (float)sz;
                    float wu = u + (Fbm01(u, v, seed + 101) - 0.5f) * 0.14f;
                    float wv = v + (Fbm01(u, v, seed + 149) - 0.5f) * 0.14f;
                    float large = Fbm01(wu, wv, seed);
                    float fine = TileNoise(wu * 24f, wv * 24f, 24, 24, seed + 17);
                    float dirt = GlslSmoothStep(0.28f, 0.78f, large) * 0.75f + fine * 0.25f;
                    float mult = Mathf.Clamp01(1f - amplitude * dirt);
                    float rust = Mathf.Clamp01((large - 0.65f) * 1.6f) * 0.18f;
                    Color c = Color.Lerp(baseCol * mult, new Color(0.22f, 0.14f, 0.08f), rust);
                    px[y * sz + x] = new Color(c.r, c.g, c.b, 1f);
                }
            }
            tex.SetPixels32(px); tex.Apply();
            return tex;
        }

        private static void WriteNormalMap(Texture2D bump, float[] h, int sz, float strength)
        {
            var px = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                int ym = (y - 1 + sz) % sz, yp = (y + 1) % sz;
                for (int x = 0; x < sz; x++)
                {
                    int xm = (x - 1 + sz) % sz, xp = (x + 1) % sz;
                    float dx = (h[y * sz + xp] - h[y * sz + xm]) * strength;
                    float dy = (h[yp * sz + x] - h[ym * sz + x]) * strength;
                    Vector3 n = new Vector3(-dx, -dy, 1f).normalized;
                    px[y * sz + x] = new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f);
                }
            }
            bump.SetPixels32(px); bump.Apply();
        }

        private static float EllipDist(float u, float v, float cu, float cv, float rx, float ry)
        {
            float dx = (u - cu) / rx, dy = (v - cv) / ry;
            return Mathf.Sqrt(dx * dx + dy * dy);
        }

        private static float Fbm01(float u, float v, int seed) => Mathf.Clamp01(
            TileNoise(u * 4f, v * 4f, 4, 4, seed) * 0.48f +
            TileNoise(u * 8f, v * 8f, 8, 8, seed + 1) * 0.27f +
            TileNoise(u * 16f, v * 16f, 16, 16, seed + 2) * 0.16f +
            TileNoise(u * 32f, v * 32f, 32, 32, seed + 3) * 0.09f);

        private static float TileNoise(float x, float y, int px, int py, int seed)
        {
            int x0 = Mathf.FloorToInt(x), y0 = Mathf.FloorToInt(y);
            float tx = x - x0; tx = tx * tx * (3f - 2f * tx);
            float ty = y - y0; ty = ty * ty * (3f - 2f * ty);
            int xa = ((x0 % px) + px) % px, xb = ((x0 + 1) % px + px) % px;
            int ya = ((y0 % py) + py) % py, yb = ((y0 + 1) % py + py) % py;
            return Mathf.Lerp(Mathf.Lerp(Hash(xa, ya, seed), Hash(xb, ya, seed), tx),
                              Mathf.Lerp(Hash(xa, yb, seed), Hash(xb, yb, seed), tx), ty);
        }

        private static float Hash(int x, int y, int seed)
        {
            unchecked { uint h = (uint)(x * 374761393 + y * 668265263 + seed * 1442695041); h = (h ^ (h >> 13)) * 1274126177u; h ^= h >> 16; return (h & 0xffff) / 65535f; }
        }

        private static float StableHash01(string value)
        {
            unchecked { uint hash = 2166136261u; foreach (char c in value) { hash ^= c; hash *= 16777619u; } return (hash & 0x00ffffff) / 16777215f; }
        }

        private static Material MakeUrpLit(string name, Color col, float metallic, float smoothness)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = name };
            m.SetColor("_BaseColor", col); m.SetFloat("_Metallic", metallic); m.SetFloat("_Smoothness", smoothness);
            return m;
        }

        private static Material MakeTransparentLit(string name, Color col, float metallic, float smoothness)
        {
            var m = MakeUrpLit(name, col, metallic, smoothness);
            m.SetFloat("_Surface", 1f); m.SetFloat("_Blend", 0f);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.SetOverrideTag("RenderType", "Transparent"); m.renderQueue = (int)RenderQueue.Transparent;
            return m;
        }

        private static Material MakeTransparentUnlit(string name, Color col, Texture2D tex)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { name = name };
            m.SetColor("_BaseColor", col); m.SetTexture("_BaseMap", tex);
            m.SetFloat("_Surface", 1f); m.SetFloat("_Blend", 0f);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f); m.SetFloat("_Cull", 0f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.renderQueue = (int)RenderQueue.Transparent + 10;
            return m;
        }

        private static Material CloneAndScaleEmissive(Material src, float scale)
        {
            if (src == null) return null;
            var copy = new Material(src); ScaleEmissive(copy, scale); return copy;
        }

        private static void ScaleEmissive(Material m, float scale)
        {
            if (m.HasProperty("emissiveFactor")) m.SetColor("emissiveFactor", m.GetColor("emissiveFactor") * scale);
            if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", m.GetColor("_EmissionColor") * scale);
        }

        private static bool HasBaseColor(Material m) => m.HasProperty("baseColorFactor") || m.HasProperty("_BaseColor");
        private static Color GetBaseColor(Material m) => m.HasProperty("baseColorFactor") ? m.GetColor("baseColorFactor") : m.GetColor("_BaseColor");
        private static void SetBaseColor(Material m, Color c) { if (m.HasProperty("baseColorFactor")) m.SetColor("baseColorFactor", c); if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c); }
        private static void SetMetallic(Material m, float v) { if (m.HasProperty("metallicFactor")) m.SetFloat("metallicFactor", v); if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", v); }
        private static void SetSmoothness(Material m, float v) { if (m.HasProperty("roughnessFactor")) m.SetFloat("roughnessFactor", 1f - v); if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", v); }

        private static GameObject LoadPrefab(string name)
        {
            string path = "Assets/ValidationContent/GLB/" + name + ".glb";
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null) throw new InvalidDataException("could not load imported GLB prefab: " + path);
            return prefab;
        }

        private static void KeepOnlyNamedBranch(Transform root, string branchName)
        {
            Transform branch = FindRecursive(root, branchName);
            if (branch == null) return;
            foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                bool inside = false; var cur = r.transform;
                while (cur != null) { if (cur == branch) { inside = true; break; } cur = cur.parent; }
                if (!inside) r.enabled = false;
            }
        }

        private static Transform FindRecursive(Transform root, string exactName)
        {
            if (root.name == exactName) return root;
            for (int i = 0; i < root.childCount; i++) { var found = FindRecursive(root.GetChild(i), exactName); if (found != null) return found; }
            return null;
        }

        private static MeshRenderer FindRendererByName(Transform root, string substring)
        {
            string key = substring.ToLowerInvariant();
            foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true))
                if (r.name.ToLowerInvariant().Contains(key)) return r;
            return null;
        }

        private static void LogProjectedBounds(Camera camera, GameObject go, string label)
        {
            if (!ValidationUtility.TryComputeBounds(go, out Bounds b)) return;
            float minX = 1e9f, minY = 1e9f, maxX = -1e9f, maxY = -1e9f;
            for (int xi = 0; xi < 2; xi++)
            for (int yi = 0; yi < 2; yi++)
            for (int zi = 0; zi < 2; zi++)
            {
                Vector3 vp = camera.WorldToViewportPoint(new Vector3(xi == 0 ? b.min.x : b.max.x, yi == 0 ? b.min.y : b.max.y, zi == 0 ? b.min.z : b.max.z));
                minX = Mathf.Min(minX, vp.x); maxX = Mathf.Max(maxX, vp.x);
                minY = Mathf.Min(minY, vp.y); maxY = Mathf.Max(maxY, vp.y);
            }
            Debug.Log($"Reference06 projection {label}: vx=[{minX:0.00},{maxX:0.00}] vy=[{minY:0.00},{maxY:0.00}]");
        }

        private static void RenderVariant(Camera camera, string dir, string name, Vector3 pos, Vector3 target, float fov)
        {
            camera.fieldOfView = fov; camera.transform.position = pos; camera.transform.LookAt(target);
            RenderWide(camera, Path.Combine(dir, name + ".png"));
        }

        private static void RenderWide(Camera camera, string outputPath)
        {
            var rt = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4, name = "reference06_same_angle_rt" };
            rt.Create();
            RenderTexture prevActive = RenderTexture.active, prevTarget = camera.targetTexture;
            try
            {
                camera.targetTexture = rt; camera.Render(); camera.Render(); RenderTexture.active = rt;
                var tex = new Texture2D(Width, Height, TextureFormat.RGB24, false, false);
                tex.ReadPixels(new Rect(0, 0, Width, Height), 0, 0); tex.Apply();
                File.WriteAllBytes(outputPath, tex.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(tex);
            }
            finally
            {
                camera.targetTexture = prevTarget; RenderTexture.active = prevActive;
                rt.Release(); UnityEngine.Object.DestroyImmediate(rt);
            }
        }
    }
}
