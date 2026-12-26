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
    /// <summary>
    /// Repeatable Scene 03 (Crew Airlock — references/03-Crew-Airlock.png) same-angle
    /// lookdev and validation harness (Phase 2 realism pass).
    /// Authoritative Sculta hard-surface GLBs are combined with documented Unity-native
    /// procedural geometry/materials (painterly family photo, curled blueprint,
    /// spilled coffee stream, multi-slice shafts,
    /// PBR material classes). Zero reference images are projected or sampled.
    /// </summary>
    public static class ReferenceThreeSameAngleShot
    {
        private const int HeroWidth = 1600;
        private const int HeroHeight = 900;
        private const int DiagWidth = 1280;
        private const int DiagHeight = 720;

        // Angled orbital sun aligned to clear the 16-deg canted right viewport & corridor window openings
        // so crisp wide mullioned sunlight bars land on both foreground plates and receding corridor floors
        private static readonly Vector3 SunTravelDir = new Vector3(-0.56f, -0.815f, -0.045f).normalized;

        // Right-wall cant angle matching crew_airlock_vestibule_bay.sculta (16 deg inward)
        private const float RightWallCantDeg = 16.0f;

        // Hero floating camera matching references/03-Crew-Airlock.png framing and zero-G roll
        private static readonly Vector3 HeroCamPos = new Vector3(0.02f, 1.14f, -1.95f);
        private static readonly Vector3 HeroCamTarget = new Vector3(0.14f, 0.82f, 6.20f);
        private const float HeroCamFov = 64.0f;
        private const float HeroCamRollDeg = 20.0f; // CCW camera roll => clockwise leaning corridor

        // Scene 03 reference reads as a markedly wider crew-passage barrel than the legacy 1.24 m service-duct opening.
        // This validation-side proportional study broadens only architecture along X while leaving props at natural scale.
        private const float ArchWidthScale = 1.38f;
        private static float AX(float x) { return x * ArchWidthScale; }
        private static void ApplyArchitecturalWidthScale(GameObject go)
        {
            Vector3 ls = go.transform.localScale;
            go.transform.localScale = new Vector3(ls.x * ArchWidthScale, ls.y, ls.z);
        }

        private static readonly List<UnityEngine.Object> TempResources = new List<UnityEngine.Object>();

        public static void RenderReferenceThreeSameAngle()
        {
            int exitCode = 0;
            try
            {
                Execute();
            }
            catch (Exception ex)
            {
                exitCode = 1;
                Debug.LogException(ex);
            }
            EditorApplication.Exit(exitCode);
        }

        private static void Execute()
        {
            TempResources.Clear();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("Reference03SameAngleRoot");

            ConfigureRenderPipeline();
            var matPipe = new SceneMaterialPipeline();

            // 1. Authoritative Sculta hard-surface architecture & receding nested corridor
            GameObject vestibule = BuildAirlockArchitecture(root, matPipe, out Transform heroDoorPivot, out List<Bounds> shaftApertures);

            // 2. Apply reusable procedural PBR material classes + planar box UVs & tangents
            matPipe.ApplyToHierarchy(root);

            // 3. Disable shadow casting on glazing/coaming while keeping outer flange & mullions sharp
            ConfigureGlazingAndBeacons(root, matPipe);

            // 3b. Continuous Unity-native cloth/quilt skin over the foreground right-wall padding
            // (cloth substitution permitted by AGENTS.md; hard-surface walls/ribs remain Sculta-authored)
            BuildProceduralQuiltedWallSkin(root, matPipe);

            // 4. Authoritative hard-surface zero-G props + documented Unity-native substitutions
            BuildZeroGPropsAndSubstitutions(root, vestibule, matPipe, out Vector3 photoCenter);

            // 5. Shared read-only EVA right hand (pinned external kit): static extended-index pose,
            // positioned only as a whole rigid hand reaching toward the floating family photograph.
            var sharedEvaHands = new SharedEvaHands();
            Vector3 gloveWrist = new Vector3(0.352f, 1.018f, -1.506f);
            Vector3 reachDir = (photoCenter + new Vector3(0.01f, 0.035f, 0.02f) - gloveWrist).normalized;
            Quaternion gloveRotation = Quaternion.LookRotation(reachDir, new Vector3(0.30f, 0.88f, -0.36f));
            GameObject gloveRoot = sharedEvaHands.AtWrist(EvaHand.Right, root.transform, gloveWrist, gloveRotation);

            // 6. Lighting rig, analytical volumetric sunlight shafts, dust motes & cinema grading
            BuildLightingAndShafts(root, shaftApertures);
            CreatePostProcessingVolume(root);

            // 7. Create hero camera & render hero + diagnostics
            var camera = CreateHeroCamera(root);

            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string validationRoot = Directory.GetParent(projectRoot).FullName;
            string screenshotDir = Path.Combine(validationRoot, "screenshots");
            Directory.CreateDirectory(screenshotDir);

            SetCameraPose(camera, HeroCamPos, HeroCamTarget, HeroCamFov, HeroCamRollDeg);
            RenderToPng(camera, Path.Combine(screenshotDir, "reference03_same_angle.png"), HeroWidth, HeroHeight);
            Debug.Log("Reference03 hero rendered: " + Path.Combine(screenshotDir, "reference03_same_angle.png"));

            SetCameraPose(camera, new Vector3(0.42f, 1.18f, -1.90f), new Vector3(-0.62f, 1.24f, 0.35f), 54f, 0f);
            RenderToPng(camera, Path.Combine(screenshotDir, "reference03_diag_door_lockers.png"), DiagWidth, DiagHeight);

            SetCameraPose(camera, new Vector3(-0.62f, 1.20f, -1.95f), new Vector3(0.95f, 1.48f, -0.55f), 56f, 0f);
            RenderToPng(camera, Path.Combine(screenshotDir, "reference03_diag_viewports_props.png"), DiagWidth, DiagHeight);

            Vector3 gloveWorld = gloveRoot.transform.position;
            SetCameraPose(camera, gloveWorld + new Vector3(-0.22f, 0.08f, -0.34f), Vector3.Lerp(gloveWorld, photoCenter, 0.32f), 46f, 0f);
            RenderToPng(camera, Path.Combine(screenshotDir, "reference03_diag_glove_closeup.png"), DiagWidth, DiagHeight);

            SetCameraPose(camera, new Vector3(0.0f, 1.25f, 3.10f), new Vector3(-0.18f, 1.15f, -1.20f), 58f, 0f);
            RenderToPng(camera, Path.Combine(screenshotDir, "reference03_diag_corridor_reverse.png"), DiagWidth, DiagHeight);

            Directory.CreateDirectory("Assets/ValidationScenes");
            EditorSceneManager.SaveScene(scene, "Assets/ValidationScenes/Reference03SameAngle.unity");
            AssetDatabase.SaveAssets();
            Debug.Log("Reference03 Phase 2 complete. Hero door pivot=" + (heroDoorPivot != null ? heroDoorPivot.name : "missing"));
        }

        // =========================================================================
        // 1. RENDER PIPELINE, ENVIRONMENT CUBEMAP & HELPERS
        // =========================================================================

        private static void ConfigureRenderPipeline()
        {
            PlayerSettings.colorSpace = ColorSpace.Linear;
            int pcQuality = Array.IndexOf(QualitySettings.names, "PC");
            if (pcQuality >= 0)
                QualitySettings.SetQualityLevel(pcQuality, true);

            var urpAsset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/SourceFiles/Settings/PC_RPAsset.asset");
            if (urpAsset != null)
            {
                GraphicsSettings.defaultRenderPipeline = urpAsset;
                QualitySettings.renderPipeline = urpAsset;
                urpAsset.shadowDistance = 22f;
                urpAsset.shadowDepthBias = 0.012f;
                urpAsset.shadowNormalBias = 0.025f;
                urpAsset.supportsHDR = true;
            }

            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.175f, 0.182f, 0.190f, 1f);
            RenderSettings.ambientEquatorColor = new Color(0.132f, 0.136f, 0.140f, 1f);
            RenderSettings.ambientGroundColor = new Color(0.076f, 0.079f, 0.082f, 1f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.058f, 0.060f, 0.063f, 1f);
            RenderSettings.fogDensity = 0.036f;

            Cubemap envCube = BuildInteriorReflectionCubemap(128);
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom;
            RenderSettings.customReflectionTexture = envCube;
            RenderSettings.reflectionIntensity = 0.82f;
        }

        private static Cubemap BuildInteriorReflectionCubemap(int size)
        {
            var cube = new Cubemap(size, TextureFormat.RGBAHalf, true) { name = "scene03_interior_env_cubemap" };
            TempResources.Add(cube);

            for (int f = 0; f < 6; f++)
            {
                var cols = new Color[size * size];
                for (int y = 0; y < size; y++)
                {
                    float v = (y + 0.5f) / size * 2f - 1f;
                    for (int x = 0; x < size; x++)
                    {
                        float u = (x + 0.5f) / size * 2f - 1f;
                        Vector3 d = CubemapDir(f, u, v).normalized;

                        Color c = new Color(0.135f, 0.130f, 0.124f, 1f);
                        if (d.y < -0.25f)
                            c = Color.Lerp(c, new Color(0.055f, 0.055f, 0.058f, 1f), Smoothstep01(-0.25f, -0.8f, d.y));
                        if (d.y > 0.35f)
                            c = Color.Lerp(c, new Color(0.15f, 0.145f, 0.135f, 1f), Smoothstep01(0.35f, 0.9f, d.y));

                        // Two bright sunlit viewport bands on +X upper side
                        if (d.x > 0.5f && d.y > 0.12f && d.y < 0.68f)
                        {
                            float w1 = Mathf.Exp(-Mathf.Pow((d.z - 0.12f) / 0.24f, 2f));
                            float w2 = Mathf.Exp(-Mathf.Pow((d.z + 0.42f) / 0.22f, 2f));
                            float wy = Smoothstep01(0.10f, 0.28f, d.y) * (1f - Smoothstep01(0.52f, 0.70f, d.y));
                            c += new Color(3.2f, 3.05f, 2.8f, 0f) * Mathf.Clamp01(w1 + w2) * wy;
                        }

                        // Localized crimson beacon hotspot
                        Vector3 beaconDir = new Vector3(-0.55f, 0.45f, 0.70f).normalized;
                        float bd = Mathf.Max(0f, Vector3.Dot(d, beaconDir));
                        c += new Color(1.35f, 0.07f, 0.025f, 0f) * Mathf.Pow(bd, 20f);

                        // Warm amber glow down corridor (+Z)
                        Vector3 farDir = new Vector3(0f, 0.05f, 1f).normalized;
                        float fd = Mathf.Max(0f, Vector3.Dot(d, farDir));
                        c += new Color(0.60f, 0.44f, 0.25f, 0f) * Mathf.Pow(fd, 14f);

                        cols[y * size + x] = c;
                    }
                }
                cube.SetPixels(cols, (CubemapFace)f);
            }
            cube.Apply(true, false);
            return cube;
        }

        private static Vector3 CubemapDir(int face, float u, float v)
        {
            switch (face)
            {
                case 0: return new Vector3(1f, -v, -u);
                case 1: return new Vector3(-1f, -v, u);
                case 2: return new Vector3(u, 1f, v);
                case 3: return new Vector3(u, -1f, -v);
                case 4: return new Vector3(u, -v, 1f);
                default: return new Vector3(-u, -v, -1f);
            }
        }

        /// <summary>
        /// True GLSL smoothstep [edge0..edge1] -> [0..1]. Never use Mathf.SmoothStep(edge0, edge1, x).
        /// </summary>
        private static float Smoothstep01(float edge0, float edge1, float x)
        {
            float t = Mathf.Clamp01((x - edge0) / (edge1 - edge0));
            return t * t * (3f - 2f * t);
        }

        private static GameObject LoadPrefab(string name)
        {
            string path = "Assets/ValidationContent/GLB/" + name + ".glb";
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
                throw new InvalidDataException("Could not load imported GLB prefab: " + path);
            return prefab;
        }

        private static GameObject InstantiateSculta(GameObject prefab, Transform parent, string name, Vector3 pos)
        {
            // Quaternion.Euler(0, 180, 0) cancels glTFast's X-inversion so Sculta (sx, sy, sz) => Unity (sx, sz, sy)
            var go = UnityEngine.Object.Instantiate(prefab, pos, Quaternion.Euler(0f, 180f, 0f), parent);
            go.name = name;
            return go;
        }

        private static Transform FindChildByName(Transform root, string exactName)
        {
            if (root.name == exactName) return root;
            for (int i = 0; i < root.childCount; i++)
            {
                var found = FindChildByName(root.GetChild(i), exactName);
                if (found != null) return found;
            }
            return null;
        }

        // =========================================================================
        // 2. AIRLOCK ARCHITECTURE & RECEDING CORRIDOR ASSEMBLY
        // =========================================================================

        private static GameObject BuildAirlockArchitecture(
            GameObject root,
            SceneMaterialPipeline matPipe,
            out Transform heroDoorPivot,
            out List<Bounds> shaftApertures)
        {
            shaftApertures = new List<Bounds>();

            var vestibulePrefab = LoadPrefab("crew_airlock_vestibule_bay");
            var lockerPrefab = LoadPrefab("crew_locker_bank");
            var viewportPrefab = LoadPrefab("crew_viewport_bay_frame");
            var corridorPrefab = LoadPrefab("airlock_corridor_module");
            var plainPrefab = LoadPrefab("airlock_corridor_plain_variant");
            var damagedPrefab = LoadPrefab("airlock_corridor_damaged_variant");
            var trimPrefab = LoadPrefab("airlock_corridor_connection_trim");
            var adapterPrefab = LoadPrefab("airlock_door_corridor_adapter");
            var doorPrefab = LoadPrefab("airlock_pressure_door");
            var wayfindingPrefab = LoadPrefab("gf731_wayfinding_kit");

            // --- Foreground Crew Airlock Vestibule Bay (Z = -2.60 .. +0.60 m) ---
            var vestibule = InstantiateSculta(vestibulePrefab, root.transform, "crew_airlock_vestibule_bay", Vector3.zero);
            ApplyArchitecturalWidthScale(vestibule);

            // Mount the caged red emergency beacon visibly on the forward-left steel rib (Z = -0.74)
            Transform beaconGroup = FindChildByName(vestibule.transform, "emergency_beacon");
            if (beaconGroup != null)
            {
                beaconGroup.SetParent(root.transform, true);
                Vector3 bsc = beaconGroup.localScale;
                beaconGroup.localScale = new Vector3(bsc.x / ArchWidthScale, bsc.y, bsc.z);
                beaconGroup.position += new Vector3(0.16f, -0.38f, -1.03f);
            }

            // Swing the hero thick rounded-corner pressure door leaf open (+95 deg: leaf folds back along the left vestibule wall while keeping a readable angled thickness)
            Transform leaf = FindChildByName(vestibule.transform, "leaf");
            heroDoorPivot = null;
            if (leaf != null)
            {
                var pivotGo = new GameObject("HeroDoorHingePivot");
                pivotGo.transform.SetParent(root.transform, false);
                pivotGo.transform.position = new Vector3(AX(-0.66f), 1.15f, 0.42f);
                leaf.SetParent(pivotGo.transform, true);
                pivotGo.transform.localRotation = Quaternion.Euler(0f, 95f, 0f);
                BuildHeroDoorWearDecal(pivotGo.transform);
                heroDoorPivot = pivotGo.transform;
            }

            // --- Left-wall Crew Locker Bank (Z = -2.40 .. -0.84, flush on X = -1.08 wall) ---
            InstantiateSculta(lockerPrefab, root.transform, "crew_locker_bank", new Vector3(AX(-1.08f), 0f, -1.62f));

            // --- Right-wall Recessed Viewport Bay Frames (Bay A at Z=-1.16, Bay B at Z=-0.28) ---
            float cantRad = RightWallCantDeg * Mathf.Deg2Rad;
            float vpS = 0.44f;
            float halfW = AX(1.08f);
            float kneeZ = 1.32f;
            float wallT = 0.14f;
            float vpMidX = halfW - vpS * Mathf.Sin(cantRad) + (wallT * 0.5f) * Mathf.Cos(cantRad);
            float vpMidY = kneeZ + vpS * Mathf.Cos(cantRad) + (wallT * 0.5f) * Mathf.Sin(cantRad);
            Quaternion vpRot = Quaternion.AngleAxis(RightWallCantDeg, Vector3.forward) * Quaternion.Euler(0f, 180f, 0f);

            float[] vpZs = { -1.16f, -0.28f };
            for (int i = 0; i < vpZs.Length; i++)
            {
                var vp = UnityEngine.Object.Instantiate(viewportPrefab, new Vector3(vpMidX, vpMidY, vpZs[i]), vpRot, root.transform);
                vp.name = "crew_viewport_bay_frame_" + i;
                shaftApertures.Add(new Bounds(new Vector3(vpMidX - 0.08f, vpMidY, vpZs[i]), new Vector3(0.08f, 0.25f, 0.64f)));
            }

            // --- Wayfinding: triangular warning plate flush on the visible upper-left front bulkhead above door arch ---
            var warnSign = InstantiateSculta(wayfindingPrefab, root.transform, "wayfinding_warning_triangle_only", Vector3.zero);
            KeepOnlySubgroup(warnSign.transform, "warning_plate");
            warnSign.transform.localScale = Vector3.one * 0.64f;
            Bounds wb = ComputeVisibleBounds(warnSign);
            warnSign.transform.position += new Vector3(AX(-0.40f) - wb.center.x, 2.00f - wb.center.y, 0.426f - wb.max.z);
            // Boost warning plate legibility inside shadowed upper bulkhead with rich crimson-painted face
            var warnFaceMat = MakeLitColor("wayfinding_warning_red_face", new Color(0.78f, 0.16f, 0.11f), 0.05f, 0.30f);
            warnFaceMat.EnableKeyword("_EMISSION");
            warnFaceMat.SetColor("_EmissionColor", new Color(1.05f, 0.13f, 0.07f));
            var warnGlyphMat = MakeLitColor("wayfinding_warning_glyph", new Color(0.92f, 0.84f, 0.72f), 0.05f, 0.28f);
            warnGlyphMat.EnableKeyword("_EMISSION");
            warnGlyphMat.SetColor("_EmissionColor", new Color(0.32f, 0.22f, 0.16f));
            foreach (var r in warnSign.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (!r.enabled) continue;
                string rn = r.name.ToLowerInvariant();
                if (rn.Contains("warning_face")) r.sharedMaterial = warnFaceMat;
                else if (rn.Contains("warning_triangle") || rn.Contains("graphics")) r.sharedMaterial = warnGlyphMat;
            }

            var a07Sign = InstantiateSculta(wayfindingPrefab, root.transform, "wayfinding_a07_only", Vector3.zero);
            KeepOnlySubgroup(a07Sign.transform, "compartment_a07");
            a07Sign.transform.localScale = Vector3.one * 0.34f;
            Bounds ab = ComputeVisibleBounds(a07Sign);
            a07Sign.transform.position += new Vector3(AX(0.76f) - ab.center.x, 2.02f - ab.center.y, 0.418f - ab.max.z);

            // --- Shadow-only corridor roof blocker so orbital sunlight ONLY enters via right-side mullioned windows ---
            var sunRoof = GameObject.CreatePrimitive(PrimitiveType.Cube);
            sunRoof.name = "corridor_sun_blocker_roof";
            sunRoof.transform.SetParent(root.transform, false);
            sunRoof.transform.position = new Vector3(0f, 2.30f, 5.55f);
            sunRoof.transform.localScale = new Vector3(AX(1.68f), 0.04f, 10.2f);
            var roofMr = sunRoof.GetComponent<MeshRenderer>();
            roofMr.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
            roofMr.receiveShadows = false;

            // --- Receding Modular Corridor (8 bays, 1.20 m pitch, starting at Z = 0.60 m) ---
            float[] bayCenters = { 1.20f, 2.40f, 3.60f, 4.80f, 6.22f, 7.42f, 8.62f, 9.82f };
            GameObject[] bayPrefabs =
            {
                corridorPrefab, corridorPrefab, corridorPrefab, plainPrefab,
                corridorPrefab, damagedPrefab, corridorPrefab, plainPrefab
            };

            Material subfloorMat = matPipe.CreateCorridorSubfloorMaterial();
            for (int i = 0; i < bayCenters.Length; i++)
            {
                var bay = InstantiateSculta(bayPrefabs[i], root.transform, "corridor_bay_" + i, new Vector3(0f, 0f, bayCenters[i]));
                ApplyArchitecturalWidthScale(bay);
                SuppressCorridorEmergencyRedAndDimLamps(bay, i <= 2 ? 0.14f : (i <= 4 ? 0.28f : 0.42f));

                // Solid brushed-metal subfloor plate beneath open grating (bays 0..6) to catch bright sunlight bars!
                if (i <= 6)
                {
                    var sub = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    sub.name = "corridor_subfloor_deck_" + i;
                    sub.transform.SetParent(root.transform, false);
                    sub.transform.position = new Vector3(0f, 0.088f, bayCenters[i]);
                    sub.transform.localScale = new Vector3(AX(0.86f), 0.012f, 1.14f);
                    sub.GetComponent<MeshRenderer>().sharedMaterial = subfloorMat;
                }

                // Record corridor right-window apertures for sunlight beams (Bays 0, 1, 2, 4)
                if (i <= 2 || i == 4)
                    shaftApertures.Add(new Bounds(new Vector3(AX(0.61f), 1.58f, bayCenters[i]), new Vector3(0.06f, 0.16f, 0.44f)));
            }

            var trim0 = InstantiateSculta(trimPrefab, root.transform, "corridor_trim_0", new Vector3(0f, 0f, 1.80f));
            ApplyArchitecturalWidthScale(trim0);
            var trim1 = InstantiateSculta(trimPrefab, root.transform, "corridor_trim_1", new Vector3(0f, 0f, 4.20f));
            ApplyArchitecturalWidthScale(trim1);
            var trim2 = InstantiateSculta(trimPrefab, root.transform, "corridor_trim_2", new Vector3(0f, 0f, 6.82f));
            ApplyArchitecturalWidthScale(trim2);

            var midAdapter = InstantiateSculta(adapterPrefab, root.transform, "mid_door_adapter", new Vector3(0f, 0f, 5.40f));
            ApplyArchitecturalWidthScale(midAdapter);
            var midDoor = InstantiateSculta(doorPrefab, root.transform, "mid_pressure_door", new Vector3(0f, 0f, 5.51f));
            ApplyArchitecturalWidthScale(midDoor);
            SwingExistingPressureDoor(midDoor, root.transform, 82f);

            // Far-end illuminated doorway backdrop (vignetted atmospheric warm passage)
            var farCap = GameObject.CreatePrimitive(PrimitiveType.Cube);
            farCap.name = "corridor_far_end_cap";
            farCap.transform.SetParent(root.transform, false);
            farCap.transform.position = new Vector3(0f, 1.25f, 10.52f);
            farCap.transform.localScale = new Vector3(AX(2.4f), 2.8f, 0.16f);
            farCap.GetComponent<MeshRenderer>().sharedMaterial = MakeLitColor("far_cap_dark", new Color(0.045f, 0.046f, 0.048f), 0.25f, 0.25f);

            var farGlow = GameObject.CreatePrimitive(PrimitiveType.Quad);
            farGlow.name = "corridor_far_lit_passage";
            farGlow.transform.SetParent(root.transform, false);
            farGlow.transform.position = new Vector3(0f, 1.18f, 10.42f);
            farGlow.transform.localScale = new Vector3(AX(0.52f), 0.98f, 1f);
            var farTex = CreateFarPassageTexture(128, 192);
            var farMat = MakeLitTextured("far_passage_glow_mat", farTex, 0f, 0.15f);
            farMat.EnableKeyword("_EMISSION");
            farMat.SetTexture("_EmissionMap", farTex);
            farMat.SetColor("_EmissionColor", new Color(0.24f, 0.17f, 0.105f));
            farGlow.GetComponent<MeshRenderer>().sharedMaterial = farMat;

            return vestibule;
        }

        private static void SwingExistingPressureDoor(GameObject doorRoot, Transform sceneParent, float swingDeg)
        {
            var pivot = new GameObject("MidDoorHingePivot");
            pivot.transform.SetParent(sceneParent, false);
            pivot.transform.position = new Vector3(AX(-0.50f), 1.08f, 5.51f);
            string[] movingTokens =
            {
                "door_leaf", "window_glass", "compression_seal", "window_seal",
                "locking_wheel_front", "locking_wheel_rear", "door_pull"
            };
            var toMove = new List<Transform>();
            foreach (var r in doorRoot.GetComponentsInChildren<MeshRenderer>(true))
            {
                string n = r.name.ToLowerInvariant();
                for (int i = 0; i < movingTokens.Length; i++)
                {
                    if (n.Contains(movingTokens[i]))
                    {
                        toMove.Add(r.transform);
                        break;
                    }
                }
            }
            foreach (var t in toMove)
                t.SetParent(pivot.transform, true);
            pivot.transform.localRotation = Quaternion.Euler(0f, swingDeg, 0f);
        }

        /// <summary>
        /// Transparent procedural wear/decal layer following the rotating hero door leaf.
        /// Vertices are authored in the closed-door hinge-local frame, so the +95 deg swing
        /// carries the grime exactly with the Sculta hard-surface door instead of projecting the reference.
        /// </summary>
        private static void BuildHeroDoorWearDecal(Transform doorPivot)
        {
            const int w = 512;
            const int h = 1024;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true, false)
            {
                name = "hero_door_wear_decal_tex",
                wrapMode = TextureWrapMode.Clamp
            };
            TempResources.Add(tex);
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            {
                float v = y / (float)h;
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)w;
                    // Vertical oily rub streaks, fine horizontal scuffs and irregular paint chips
                    float column = Fbm2(u * 34f, 0.37f, 611);
                    float streak = Smoothstep01(0.58f, 0.88f, column)
                        * (0.35f + 0.65f * Fbm2(u * 11f, v * 3.2f, 613))
                        * Smoothstep01(0.02f, 0.20f, v) * (1f - Smoothstep01(0.86f, 0.99f, v));
                    float scuff = Smoothstep01(0.70f, 0.94f, Fbm2(u * 7f, v * 48f, 617)) * 0.42f;
                    float chip = Smoothstep01(0.78f, 0.93f, Fbm2(u * 42f, v * 42f, 619)) * 0.50f;
                    float edgeRub = (1f - Smoothstep01(0.0f, 0.11f, Mathf.Min(Mathf.Min(u, 1f - u), Mathf.Min(v, 1f - v)))) * 0.34f;
                    float alpha = Mathf.Clamp01(streak * 0.30f + scuff * 0.20f + chip * 0.34f + edgeRub);
                    // Feathery zero-alpha outer border keeps the decal invisible at its rectangular bounds
                    alpha *= Smoothstep01(0.0f, 0.035f, Mathf.Min(Mathf.Min(u, 1f - u), Mathf.Min(v, 1f - v)));
                    float tonal = 0.72f + 0.42f * Fbm2(u * 17f, v * 17f, 623);
                    Color col = new Color(0.15f * tonal, 0.105f * tonal, 0.072f * tonal, alpha);
                    px[y * w + x] = col;
                }
            }
            tex.SetPixels(px);
            tex.Apply(true, false);

            var mesh = new Mesh { name = "hero_door_wear_decal_mesh" };
            const int nx = 8;
            const int ny = 16;
            var verts = new Vector3[(nx + 1) * (ny + 1)];
            var uvs = new Vector2[verts.Length];
            var tris = new List<int>();
            for (int iy = 0; iy <= ny; iy++)
            {
                float v = iy / (float)ny;
                for (int ix = 0; ix <= nx; ix++)
                {
                    float u = ix / (float)nx;
                    int idx = iy * (nx + 1) + ix;
                    // Hinge-local closed-door plane: X across leaf, Y vertical, Z just outside the +Y outer face
                    verts[idx] = new Vector3(Mathf.Lerp(AX(0.09f), AX(1.18f), u), Mathf.Lerp(-0.95f, 0.95f, v), -0.034f);
                    uvs[idx] = new Vector2(u, v);
                    if (ix < nx && iy < ny)
                    {
                        int a = idx, b = idx + 1, c = idx + (nx + 1), d = c + 1;
                        tris.Add(a); tris.Add(c); tris.Add(b);
                        tris.Add(b); tris.Add(c); tris.Add(d);
                    }
                }
            }
            mesh.vertices = verts;
            mesh.uv = uvs;
            mesh.triangles = tris.ToArray();
            mesh.RecalculateNormals();
            TempResources.Add(mesh);

            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "hero_door_wear_decal_mat" };
            TempResources.Add(mat);
            mat.SetTexture("_BaseMap", tex);
            mat.SetColor("_BaseColor", Color.white);
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 0f);
            mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            mat.SetFloat("_ZWrite", 0f);
            mat.SetFloat("_Cull", 0f);
            mat.SetFloat("_Metallic", 0.05f);
            mat.SetFloat("_Smoothness", 0.20f);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = (int)RenderQueue.Transparent - 4;

            var go = new GameObject("procedural_hero_door_wear_decal");
            go.transform.SetParent(doorPivot, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = true;
        }

        private static void KeepOnlySubgroup(Transform root, string subgroupName)
        {
            Transform target = FindChildByName(root, subgroupName);
            if (target == null) return;
            foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                bool inside = false;
                Transform cur = r.transform;
                while (cur != null)
                {
                    if (cur == target) { inside = true; break; }
                    cur = cur.parent;
                }
                r.enabled = inside;
            }
        }

        private static Bounds ComputeVisibleBounds(GameObject go)
        {
            bool has = false;
            Bounds b = new Bounds(go.transform.position, Vector3.zero);
            foreach (var r in go.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (!r.enabled) continue;
                if (!has) { b = r.bounds; has = true; }
                else b.Encapsulate(r.bounds);
            }
            return b;
        }

        private static void SuppressCorridorEmergencyRedAndDimLamps(GameObject bay, float emissiveScale)
        {
            foreach (var r in bay.GetComponentsInChildren<MeshRenderer>(true))
            {
                string n = r.name.ToLowerInvariant();
                if (n.Contains("emergency_lamp_lens"))
                {
                    r.sharedMaterial = MakeLitColor("corridor_dead_em_lens", new Color(0.08f, 0.03f, 0.025f), 0.1f, 0.35f);
                    continue;
                }
                if (!n.Contains("lamp_lens")) continue;
                var m = MakeLitColor("corridor_dim_warm_lens_" + Mathf.RoundToInt(emissiveScale * 100), new Color(0.45f, 0.36f, 0.25f), 0f, 0.3f);
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", new Color(1.0f, 0.72f, 0.40f) * emissiveScale);
                r.sharedMaterial = m;
            }
        }

        private static void ConfigureGlazingAndBeacons(GameObject root, SceneMaterialPipeline matPipe)
        {
            var frostedGlassMat = matPipe.CreateBacklitFrostedGlassMaterial();
            var redBeaconMat = matPipe.CreateEmergencyBeaconMaterial();
            var warmLampMat = matPipe.CreateWarmHeaderLampMaterial();
            var unlitLampMat = MakeLitColor("vestibule_unlit_lamp_glass", new Color(0.16f, 0.15f, 0.14f), 0.15f, 0.40f);
            var dimTrimLamp = MakeLitColor("trim_dim_lamp", new Color(0.48f, 0.38f, 0.24f), 0f, 0.3f);
            dimTrimLamp.EnableKeyword("_EMISSION");
            dimTrimLamp.SetColor("_EmissionColor", new Color(0.55f, 0.36f, 0.16f));

            foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                string n = r.name.ToLowerInvariant();
                if (n.Contains("viewport_glass") || n.Contains("window_glass"))
                {
                    r.shadowCastingMode = ShadowCastingMode.Off;
                    r.receiveShadows = false;
                    r.sharedMaterial = frostedGlassMat;
                }
                else if (n.Contains("coaming_step_") || n.Contains("pressure_gasket") || n.Contains("exterior_lip") ||
                         n.Contains("outer_flange") || n.Contains("window_frame_top") || n.Contains("window_frame_bottom"))
                {
                    // Prevent thick bevel/frame self-clipping; hull wall, viewport_mullion_bar & window_retainer cast sharp window bars!
                    r.shadowCastingMode = ShadowCastingMode.Off;
                }
                else if (n.Contains("beacon_lens"))
                {
                    r.shadowCastingMode = ShadowCastingMode.Off;
                    r.sharedMaterial = redBeaconMat;
                }
                else if (n.Contains("door_header_lamp_lens"))
                {
                    r.sharedMaterial = warmLampMat;
                }
                else if (n.Contains("vestibule_lamp_lens"))
                {
                    r.sharedMaterial = unlitLampMat;
                }
                else if (n.Contains("guide_lamp_lens_left") || n.Contains("status_lamp"))
                {
                    r.sharedMaterial = dimTrimLamp;
                }
            }
        }

        /// <summary>
        /// Continuous foreground right-wall cloth insulation skin. The Sculta bay supplies the
        /// hard wall, ribs, viewport frames and strap anchors; this replaces only the visually
        /// repetitive rigid pad tiles with one wrinkled cloth surface per bay, as permitted for cloth.
        /// </summary>
        private static void BuildProceduralQuiltedWallSkin(GameObject root, SceneMaterialPipeline matPipe)
        {
            foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                string n = r.name.ToLowerInvariant();
                if (n.StartsWith("vestibule_right_lower_pad") || n.StartsWith("cant_pad_"))
                    r.enabled = false;
            }

            Material padMat = matPipe.CreateQuiltedPadSkinMaterial();
            float cantRad = RightWallCantDeg * Mathf.Deg2Rad;
            float sinC = Mathf.Sin(cantRad);
            float cosC = Mathf.Cos(cantRad);
            Vector3 cantedUp = new Vector3(-sinC, cosC, 0f).normalized;
            Vector3 cantedInward = new Vector3(-cosC, -sinC, 0f).normalized;

            float[,] zRanges = { { -2.47f, -1.73f }, { -1.57f, -0.82f }, { -0.66f, 0.25f } };
            for (int bay = 0; bay < zRanges.GetLength(0); bay++)
            {
                float z0 = zRanges[bay, 0];
                float z1 = zRanges[bay, 1];

                // Large lower vertical insulation blanket (one continuous cloth piece per structural bay)
                SpawnQuiltedPanel(root.transform, "procedural_quilted_lower_wall_bay_" + bay,
                    z0, z1, new Vector3(AX(1.018f), 0.20f, 0f), Vector3.up, 1.10f,
                    new Vector3(-1f, 0f, 0f), 0.20f, 401 + bay * 17, padMat);

                // Lower canted strip beneath the recessed viewport line
                const float sLow0 = 0.035f;
                const float sLowLen = 0.255f;
                Vector3 lowOrigin = new Vector3(AX(1.018f - sLow0 * sinC), 1.32f + sLow0 * cosC, 0f);
                SpawnQuiltedPanel(root.transform, "procedural_quilted_cant_below_bay_" + bay,
                    z0, z1, lowOrigin, cantedUp, sLowLen, cantedInward, sLow0, 461 + bay * 17, padMat);

                // Upper canted strip above the recessed viewport line
                const float sHigh0 = 0.605f;
                const float sHighLen = 0.265f;
                Vector3 highOrigin = new Vector3(AX(1.018f - sHigh0 * sinC), 1.32f + sHigh0 * cosC, 0f);
                SpawnQuiltedPanel(root.transform, "procedural_quilted_cant_above_bay_" + bay,
                    z0, z1, highOrigin, cantedUp, sHighLen, cantedInward, sHigh0, 521 + bay * 17, padMat);
            }
        }

        private static void SpawnQuiltedPanel(
            Transform parent,
            string name,
            float z0,
            float z1,
            Vector3 origin,
            Vector3 vAxis,
            float vLen,
            Vector3 inward,
            float vTex0,
            int seed,
            Material mat)
        {
            const int nu = 28;
            const int nv = 16;
            var verts = new Vector3[(nu + 1) * (nv + 1)];
            var uvs = new Vector2[verts.Length];
            var tris = new List<int>();
            for (int iv = 0; iv <= nv; iv++)
            {
                float v = iv / (float)nv;
                for (int iu = 0; iu <= nu; iu++)
                {
                    float u = iu / (float)nu;
                    float z = Mathf.Lerp(z0, z1, u);
                    Vector3 basePos = new Vector3(origin.x, origin.y, z) + vAxis * (v * vLen);

                    // Pillow quilt cells in continuous metre-space; shallow displacement avoids swallowing straps
                    float fu = z / 0.48f;
                    float fv = (vTex0 + v * vLen) / 0.46f;
                    float su = fu - Mathf.Floor(fu);
                    float sv = fv - Mathf.Floor(fv);
                    float pillow = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * su) * Mathf.Sin(Mathf.PI * sv)), 0.58f);
                    float wrinkle = Fbm2(z * 2.7f + seed * 0.013f, (vTex0 + v * vLen) * 3.3f, seed) - 0.5f;
                    float offset = 0.0020f + pillow * 0.0140f + wrinkle * 0.0042f;
                    Vector3 pos = basePos + inward * offset;

                    int idx = iv * (nu + 1) + iu;
                    verts[idx] = pos;
                    uvs[idx] = new Vector2(z * 1.04f, (vTex0 + v * vLen) * 1.04f);
                    if (iu < nu && iv < nv)
                    {
                        int a = idx;
                        int b = idx + 1;
                        int c = idx + (nu + 1);
                        int d = c + 1;
                        // Winding faces inward (-X / canted inward) for correct cloth lighting
                        tris.Add(a); tris.Add(b); tris.Add(c);
                        tris.Add(b); tris.Add(d); tris.Add(c);
                    }
                }
            }

            var mesh = new Mesh { name = name + "_mesh" };
            mesh.vertices = verts;
            mesh.uv = uvs;
            mesh.triangles = tris.ToArray();
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            TempResources.Add(mesh);

            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = true;
        }

        // =========================================================================
        // 3. ZERO-G PROPS & HONEST UNITY-NATIVE PROCEDURAL SUBSTITUTIONS
        // =========================================================================

        private static void BuildZeroGPropsAndSubstitutions(
            GameObject root,
            GameObject vestibule,
            SceneMaterialPipeline matPipe,
            out Vector3 photoCenter)
        {
            var propsPrefab = LoadPrefab("crew_zero_g_props_kit");

            // 1. Floating thermal coffee mug (upper-left, tilted toward camera-right-down)
            var mug = SpawnIsolatedProp(propsPrefab, root.transform, "prop_crew_mug", "crew_mug",
                new Vector3(-0.55f, 1.34f, -0.29f), Quaternion.Euler(22f, -20f, -108f), 1.02f);
            matPipe.ApplyToHierarchy(mug);
            OverrideMugAndDuffelDetails(mug, null);
            // Tapered organic main coffee stream + splashed droplets
            BuildSpilledCoffeeStream(root.transform, mug.transform.position, mug.transform.up);

            // 2. Floating red crew duffel bag (lower-left foreground, strapped front/patch/tag angled cleanly toward camera!)
            var duffel = SpawnIsolatedProp(propsPrefab, root.transform, "prop_crew_duffel", "crew_duffel",
                new Vector3(-0.50f, 0.88f, -0.61f), Quaternion.Euler(12f, -18f, 14f), 1.00f);
            matPipe.ApplyToHierarchy(duffel);
            OverrideMugAndDuffelDetails(null, duffel);

            // 3. Floating hexagonal yellow pencil (floats cleanly over dark grating, clear of open door edge)
            var pencil = SpawnIsolatedProp(propsPrefab, root.transform, "prop_crew_pencil", "crew_pencil",
                new Vector3(-0.12f, 0.73f, -0.39f), Quaternion.Euler(-16f, 24f, -44f), 1.15f);
            matPipe.ApplyToHierarchy(pencil);

            // 4. Drifting aluminum clipboard further down corridor (kept well clear of glove fingertips)
            var clip = SpawnIsolatedProp(propsPrefab, root.transform, "prop_crew_clipboard", "crew_clipboard",
                new Vector3(0.46f, 0.50f, 0.25f), Quaternion.Euler(28f, -40f, 36f), 0.92f);
            matPipe.ApplyToHierarchy(clip);

            // 5. Right-wall carabiner & red utility tool at compact foreground anchor D-ring
            var tool = SpawnIsolatedProp(propsPrefab, root.transform, "prop_wall_carabiner_tool", "wall_carabiner_tool",
                new Vector3(AX(0.975f), 1.08f, -1.32f), Quaternion.Euler(0f, -90f, 6f), 1.08f);
            matPipe.ApplyToHierarchy(tool);

            // Multi-part stitched canvas tool pouch on right wall
            BuildRightWallPouch(root.transform, new Vector3(AX(0.985f), 0.94f, -1.32f));

            // Seamless conformal coffee/rust leak drip stain wrapping cleanly over the 16-deg right-wall knee
            BuildRightWallConformalStainMesh(root.transform);

            // Hero floating curved family photograph (768x576 painterly warm Kodachrome portrait)
            photoCenter = new Vector3(0.22f, 1.18f, -0.37f);
            BuildCurvedFamilyPhoto(root.transform, photoCenter, Quaternion.Euler(10f, -14f, 22f), 0.415f, 0.307f);

            // Foreground lower-left curled technical ring-ship schematic sheet
            BuildCurledBlueprintSheet(root.transform, new Vector3(-0.61f, 0.50f, -0.51f),
                Quaternion.Euler(14f, 196f, 12f), 0.38f, 0.285f, true);

            // Small drifting crew note pages
            BuildCurledBlueprintSheet(root.transform, new Vector3(-0.19f, 0.68f, -0.32f),
                Quaternion.Euler(34f, -26f, 42f), 0.11f, 0.08f, false);
            BuildCurledBlueprintSheet(root.transform, new Vector3(-0.04f, 0.56f, -0.67f),
                Quaternion.Euler(-68f, 16f, 24f), 0.10f, 0.07f, false);

            // Pinned child's crayon rocket drawing (cleared cleanly above locker handle) & small card on left locker doors
            BuildPinnedLockerCard(root.transform, new Vector3(-0.742f, 1.23f, -1.50f), true);
            BuildPinnedLockerCard(root.transform, new Vector3(-0.742f, 1.48f, -1.14f), false);
        }

        private static void OverrideMugAndDuffelDetails(GameObject mug, GameObject duffel)
        {
            if (mug != null)
            {
                var mugTex = new Texture2D(128, 128, TextureFormat.RGBA32, true, false) { name = "mug_weathered_ceramic_tex" };
                TempResources.Add(mugTex);
                var mpx = new Color[128 * 128];
                for (int y = 0; y < 128; y++)
                {
                    float v = y / 128f;
                    for (int x = 0; x < 128; x++)
                    {
                        float u = x / 128f;
                        float dirt = Fbm2(u * 8f, v * 8f, 311);
                        float lipStain = Smoothstep01(0.72f, 0.96f, v) * Fbm2(u * 16f, v * 6f, 317);
                        Color c = Color.Lerp(new Color(0.84f, 0.81f, 0.75f), new Color(0.62f, 0.56f, 0.48f), dirt * 0.28f);
                        c = Color.Lerp(c, new Color(0.36f, 0.22f, 0.11f), lipStain * 0.45f);
                        mpx[y * 128 + x] = c;
                    }
                }
                mugTex.SetPixels(mpx); mugTex.Apply(true, false);
                var mugCream = MakeLitTextured("mug_weathered_ceramic_cream", mugTex, 0.08f, 0.48f);
                foreach (var mr in mug.GetComponentsInChildren<MeshRenderer>(true))
                {
                    if (mr.name.ToLowerInvariant().Contains("mug_outer"))
                        mr.sharedMaterial = mugCream;
                }
            }
            if (duffel != null)
            {
                var patchTex = new Texture2D(128, 128, TextureFormat.RGBA32, true, false) { name = "duffel_patch_tex" };
                var tagTex = new Texture2D(96, 160, TextureFormat.RGBA32, true, false) { name = "duffel_tag_tex" };
                TempResources.Add(patchTex); TempResources.Add(tagTex);
                var ppx = new Color[128 * 128];
                for (int y = 0; y < 128; y++)
                {
                    float v = y / 128f;
                    for (int x = 0; x < 128; x++)
                    {
                        float u = x / 128f;
                        float g = (Hash2D(x, y, 41) - 0.5f) * 0.05f;
                        Color c = new Color(0.70f + g, 0.65f + g, 0.56f + g, 1f);
                        bool border = u < 0.07f || u > 0.93f || v < 0.07f || v > 0.93f;
                        float tx = Mathf.Abs(u - 0.5f);
                        float tri = (v > 0.22f && v < 0.78f) ? Mathf.Abs(tx - (0.78f - v) * 0.55f) : 1f;
                        bool baseLine = v >= 0.20f && v <= 0.25f && tx < 0.31f;
                        if (border || tri < 0.035f || baseLine) c = new Color(0.24f, 0.16f, 0.14f, 1f);
                        ppx[y * 128 + x] = c;
                    }
                }
                patchTex.SetPixels(ppx); patchTex.Apply(true, false);

                var tpx = new Color[96 * 160];
                for (int y = 0; y < 160; y++)
                {
                    float v = y / 160f;
                    for (int x = 0; x < 96; x++)
                    {
                        float u = x / 96f;
                        Color c = new Color(0.76f, 0.72f, 0.64f, 1f);
                        if (u > 0.15f && u < 0.85f && ((y % 18 > 4 && y % 18 < 9 && v > 0.25f && v < 0.76f) || (v > 0.12f && v < 0.20f && x % 6 < 3)))
                            c *= 0.42f;
                        if (Vector2.Distance(new Vector2(u, v), new Vector2(0.5f, 0.88f)) < 0.09f)
                            c = new Color(0.18f, 0.16f, 0.15f, 1f);
                        tpx[y * 96 + x] = c;
                    }
                }
                tagTex.SetPixels(tpx); tagTex.Apply(true, false);

                var patchMat = MakeLitTextured("duffel_patch_printed", patchTex, 0f, 0.14f);
                var tagMat = MakeLitTextured("duffel_tag_printed", tagTex, 0f, 0.16f);
                foreach (var mr in duffel.GetComponentsInChildren<MeshRenderer>(true))
                {
                    string n = mr.name.ToLowerInvariant();
                    if (n.Contains("duffel_patch")) mr.sharedMaterial = patchMat;
                    else if (n.Contains("duffel_id_tag")) mr.sharedMaterial = tagMat;
                }
            }
        }

        /// <summary>
        /// Single seamless conformal stain mesh wrapping continuously across the 16-deg right-wall
        /// knee crease (zero split quad seams or hard straight clipping edges).
        /// </summary>
        private static void BuildRightWallConformalStainMesh(Transform parent)
        {
            const int w = 512;
            const int h = 512;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true, false) { name = "wall_coffee_rust_stain_512" };
            TempResources.Add(tex);
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            {
                float v = y / (float)h;
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)w;
                    float warp = (Fbm2(u * 5.0f, v * 5.0f, 223) - 0.5f) * 0.22f;
                    // Layered tea/coffee/rust leak puddle straddling knee (v ≈ 0.65) + vertical drip trails
                    float d1 = Vector2.Distance(new Vector2(u + warp * 0.8f, (v + warp * 0.5f) * 1.02f), new Vector2(0.50f, 0.66f));
                    float d2 = Vector2.Distance(new Vector2(u + warp * 0.7f, v + warp * 0.45f), new Vector2(0.36f, 0.52f));
                    float d3 = Vector2.Distance(new Vector2(u + warp * 0.6f, v + warp * 0.55f), new Vector2(0.64f, 0.58f));
                    float blob = Mathf.Max(
                        1f - Smoothstep01(0.15f, 0.235f, d1),
                        Mathf.Max((1f - Smoothstep01(0.12f, 0.19f, d2)) * 0.90f,
                                  (1f - Smoothstep01(0.11f, 0.17f, d3)) * 0.84f));
                    float tide = (Smoothstep01(0.20f, 0.25f, d1) * (1f - Smoothstep01(0.25f, 0.29f, d1))
                                + Smoothstep01(0.15f, 0.19f, d2) * (1f - Smoothstep01(0.19f, 0.23f, d2)) * 0.65f) * 0.30f;
                    float streakMask = Smoothstep01(0.50f, 0.80f, Fbm2(u * 18f, v * 2.1f, 241))
                        * Smoothstep01(0.06f, 0.66f, v) * (1f - Smoothstep01(0.68f, 0.88f, v))
                        * (1f - Smoothstep01(0.22f, 0.44f, Mathf.Abs(u - 0.50f)));
                    float alpha = Mathf.Clamp01(blob * 0.64f + tide * 0.72f + streakMask * 0.44f);
                    // Smooth zero-edge feather on all 4 sides
                    float edge = Smoothstep01(0.0f, 0.16f, Mathf.Min(Mathf.Min(u, 1f - u), Mathf.Min(v, 1f - v)));
                    alpha *= edge;
                    float mottling = 0.80f + 0.34f * Fbm2(u * 14f, v * 14f, 257);
                    Color col = Color.Lerp(new Color(0.55f, 0.30f, 0.12f), new Color(0.34f, 0.18f, 0.065f),
                        Mathf.Clamp01(tide * 1.8f + streakMask * 0.50f + (1f - blob) * 0.26f)) * mottling;
                    px[y * w + x] = new Color(Mathf.Clamp01(col.r), Mathf.Clamp01(col.g), Mathf.Clamp01(col.b), alpha);
                }
            }
            tex.SetPixels(px);
            tex.Apply(true, false);

            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "wall_coffee_rust_conformal_mat" };
            TempResources.Add(mat);
            mat.SetTexture("_BaseMap", tex);
            mat.SetColor("_BaseColor", Color.white);
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 0f);
            mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            mat.SetFloat("_ZWrite", 0f);
            mat.SetFloat("_Cull", 0f);
            mat.SetFloat("_Metallic", 0f);
            mat.SetFloat("_Smoothness", 0.14f);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = (int)RenderQueue.Transparent - 5;

            const int nu = 24;
            const int nv = 24;
            float cantRad = RightWallCantDeg * Mathf.Deg2Rad;
            var verts = new Vector3[(nu + 1) * (nv + 1)];
            var uvs = new Vector2[verts.Length];
            var tris = new List<int>();
            for (int iv = 0; iv <= nv; iv++)
            {
                float v = iv / (float)nv;
                float x, y;
                if (v <= 0.62f)
                {
                    float lv = v / 0.62f;
                    x = AX(0.997f);
                    y = Mathf.Lerp(0.94f, 1.32f, lv);
                }
                else
                {
                    float s = (v - 0.62f) / 0.38f * 0.28f;
                    x = AX(0.997f - s * Mathf.Sin(cantRad) - 0.012f * Mathf.Cos(cantRad));
                    y = 1.32f + s * Mathf.Cos(cantRad) - 0.012f * Mathf.Sin(cantRad);
                }
                for (int iu = 0; iu <= nu; iu++)
                {
                    float u = iu / (float)nu;
                    float z = Mathf.Lerp(-1.54f, -0.82f, u);
                    int idx = iv * (nu + 1) + iu;
                    verts[idx] = new Vector3(x, y, z);
                    uvs[idx] = new Vector2(u, v);
                    if (iu < nu && iv < nv)
                    {
                        int a = idx, b = idx + 1, cc = idx + (nu + 1), d = cc + 1;
                        tris.Add(a); tris.Add(cc); tris.Add(b);
                        tris.Add(b); tris.Add(cc); tris.Add(d);
                    }
                }
            }
            var mesh = new Mesh { name = "procedural_wall_stain_conformal_mesh" };
            mesh.vertices = verts;
            mesh.uv = uvs;
            mesh.triangles = tris.ToArray();
            mesh.RecalculateNormals();
            TempResources.Add(mesh);

            var go = new GameObject("procedural_wall_stain_conformal_bay_a");
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
        }

        private static GameObject SpawnIsolatedProp(
            GameObject prefab,
            Transform parent,
            string instanceName,
            string keepGroup,
            Vector3 worldPos,
            Quaternion worldRot,
            float scale)
        {
            var holder = new GameObject(instanceName);
            holder.transform.SetParent(parent, false);
            holder.transform.position = worldPos;
            holder.transform.localScale = Vector3.one * scale;

            var raw = UnityEngine.Object.Instantiate(prefab, holder.transform, false);
            raw.transform.localPosition = Vector3.zero;
            raw.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            raw.transform.localScale = Vector3.one;
            KeepOnlySubgroup(raw.transform, keepGroup);

            Bounds b = ComputeVisibleBounds(raw);
            raw.transform.position += (holder.transform.position - b.center);
            holder.transform.rotation = worldRot;
            return holder;
        }

        private static void BuildSpilledCoffeeStream(Transform parent, Vector3 mugCenter, Vector3 mugMouthDir)
        {
            var coffeeMat = MakeLitColor("procedural_spilled_coffee", new Color(0.11f, 0.038f, 0.010f), 0.06f, 0.98f);
            coffeeMat.EnableKeyword("_EMISSION");
            coffeeMat.SetColor("_EmissionColor", new Color(0.10f, 0.032f, 0.008f));

            var streamRoot = new GameObject("procedural_spilled_coffee_stream");
            streamRoot.transform.SetParent(parent, false);

            Vector3 dir = mugMouthDir.normalized;
            Vector3 rimStart = mugCenter + dir * 0.056f;
            Vector3 side = Vector3.Cross(dir, Vector3.forward).normalized;
            Vector3 upPerp = Vector3.Cross(side, dir).normalized;

            // Primary curved tapered liquid ribbon
            Vector3[] ribbonPts =
            {
                rimStart,
                rimStart + dir * 0.045f + upPerp * 0.016f,
                rimStart + dir * 0.092f + upPerp * 0.026f + side * 0.010f,
                rimStart + dir * 0.135f + upPerp * 0.018f - side * 0.008f,
                rimStart + dir * 0.172f + upPerp * 0.032f + side * 0.006f
            };
            float[] ribbonR = { 0.0105f, 0.0072f, 0.0048f, 0.0034f, 0.0021f };
            float[] ribbonFlat = { 0.85f, 0.92f, 0.95f, 0.96f, 0.98f };
            BuildOrganicTubeDualMat(streamRoot.transform, "coffee_main_ribbon", coffeeMat, coffeeMat,
                ribbonPts, ribbonR, ribbonFlat, 14, 18, 0.0006f, false, false);

            // Two subtle branching splash tendrils + primary curved liquid ribbon
            Vector3[] branchA =
            {
                rimStart + dir * 0.048f + upPerp * 0.015f,
                rimStart + dir * 0.088f + upPerp * 0.046f + side * 0.018f,
                rimStart + dir * 0.125f + upPerp * 0.068f + side * 0.028f
            };
            BuildOrganicTubeDualMat(streamRoot.transform, "coffee_branch_a", coffeeMat, coffeeMat,
                branchA, new[] { 0.0046f, 0.0028f, 0.0014f }, new[] { 0.90f, 0.94f, 0.98f }, 10, 10, 0.0004f, false, false);

            Vector3[] branchB =
            {
                rimStart + dir * 0.072f + upPerp * 0.022f,
                rimStart + dir * 0.118f - upPerp * 0.016f - side * 0.020f,
                rimStart + dir * 0.155f - upPerp * 0.028f - side * 0.026f
            };
            BuildOrganicTubeDualMat(streamRoot.transform, "coffee_branch_b", coffeeMat, coffeeMat,
                branchB, new[] { 0.0040f, 0.0024f, 0.0012f }, new[] { 0.90f, 0.95f, 0.98f }, 10, 10, 0.0004f, false, false);

            // Surrounding stretched droplets & fine floating beads
            var rng = new System.Random(3037);
            for (int i = 0; i < 24; i++)
            {
                float t = 0.22f + (float)rng.NextDouble() * 0.98f;
                Vector3 baseP = rimStart + dir * (t * 0.20f) + upPerp * (0.016f + (float)(rng.NextDouble() - 0.35) * 0.072f)
                    + side * ((float)(rng.NextDouble() - 0.5) * 0.062f);
                var drop = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                drop.name = "coffee_bead_" + i;
                drop.transform.SetParent(streamRoot.transform, false);
                drop.transform.position = baseP;
                float r = Mathf.Lerp(0.0085f, 0.0024f, Mathf.Clamp01(t * 0.85f)) * (0.7f + (float)rng.NextDouble() * 0.7f);
                drop.transform.localScale = new Vector3(r * 0.95f, r * 0.95f, r * (1.2f + (float)rng.NextDouble() * 0.9f));
                drop.transform.rotation = Quaternion.LookRotation((dir + upPerp * 0.25f).normalized);
                drop.GetComponent<MeshRenderer>().sharedMaterial = coffeeMat;
            }
        }

        private static void BuildRightWallPouch(Transform parent, Vector3 pos)
        {
            var group = new GameObject("procedural_right_wall_pouch");
            group.transform.SetParent(parent, false);
            group.transform.position = pos;

            var canvasTex = CreateSubtleFabricAlbedo("wall_pouch_canvas_tex", new Color(0.36f, 0.30f, 0.24f), 0.24f);
            var canvasNorm = CreateFineFabricNormal("wall_pouch_canvas_norm");
            var canvasMat = MakeLitPbr("procedural_wall_pouch_canvas", canvasTex, canvasNorm, null, 0.0f, 0.14f, 0.42f);
            var darkStrapMat = MakeLitPbr("procedural_wall_pouch_strap",
                CreateSubtleFabricAlbedo("wall_pouch_strap_tex", new Color(0.14f, 0.13f, 0.11f), 0.20f),
                canvasNorm, null, 0.04f, 0.20f, 0.30f);
            var snapMat = MakeLitColor("procedural_wall_pouch_snap", new Color(0.58f, 0.60f, 0.60f), 0.90f, 0.62f);

            // Soft sewn main body
            var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = "pouch_body";
            body.transform.SetParent(group.transform, false);
            body.transform.localScale = new Vector3(0.068f, 0.185f, 0.165f);
            body.GetComponent<MeshRenderer>().sharedMaterial = canvasMat;

            // Lower outer gusset pocket
            var pocket = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pocket.name = "pouch_front_pocket";
            pocket.transform.SetParent(group.transform, false);
            pocket.transform.localPosition = new Vector3(-0.022f, -0.025f, 0f);
            pocket.transform.localScale = new Vector3(0.042f, 0.115f, 0.138f);
            pocket.GetComponent<MeshRenderer>().sharedMaterial = canvasMat;

            // Overhanging top flap tilted slightly outward
            var flap = GameObject.CreatePrimitive(PrimitiveType.Cube);
            flap.name = "pouch_flap";
            flap.transform.SetParent(group.transform, false);
            flap.transform.localPosition = new Vector3(-0.032f, 0.052f, 0f);
            flap.transform.localRotation = Quaternion.Euler(0f, 0f, -6f);
            flap.transform.localScale = new Vector3(0.030f, 0.075f, 0.155f);
            flap.GetComponent<MeshRenderer>().sharedMaterial = canvasMat;

            // Twin vertical retention webbing straps + steel snap buttons
            for (int i = -1; i <= 1; i += 2)
            {
                var strap = GameObject.CreatePrimitive(PrimitiveType.Cube);
                strap.name = "pouch_strap_" + (i < 0 ? "l" : "r");
                strap.transform.SetParent(group.transform, false);
                strap.transform.localPosition = new Vector3(-0.046f, 0.015f, i * 0.048f);
                strap.transform.localScale = new Vector3(0.008f, 0.165f, 0.022f);
                strap.GetComponent<MeshRenderer>().sharedMaterial = darkStrapMat;

                var snap = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                snap.name = "pouch_snap_" + (i < 0 ? "l" : "r");
                snap.transform.SetParent(group.transform, false);
                snap.transform.localPosition = new Vector3(-0.051f, 0.022f, i * 0.048f);
                snap.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                snap.transform.localScale = new Vector3(0.014f, 0.003f, 0.014f);
                snap.GetComponent<MeshRenderer>().sharedMaterial = snapMat;
            }
        }

        private static Texture2D CreateFarPassageTexture(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true, false) { name = "far_passage_vignette_tex" };
            TempResources.Add(tex);
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            {
                float v = y / (float)h;
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)w;
                    float d = Vector2.Distance(new Vector2(u, v), new Vector2(0.5f, 0.62f));
                    float glow = Mathf.Exp(-d * d * 5.2f);
                    float edge = Smoothstep01(0.0f, 0.18f, Mathf.Min(Mathf.Min(u, 1f - u), Mathf.Min(v, 1f - v)));
                    float val = Mathf.Clamp01(0.18f + glow * 0.82f) * Mathf.Lerp(0.35f, 1.0f, edge);
                    px[y * w + x] = new Color(val * 0.92f, val * 0.78f, val * 0.58f, 1f);
                }
            }
            tex.SetPixels(px);
            tex.Apply(true, false);
            return tex;
        }

        private static void BuildCurvedFamilyPhoto(Transform parent, Vector3 pos, Quaternion rot, float width, float height)
        {
            const int nx = 20;
            const int ny = 16;
            var mesh = new Mesh { name = "procedural_family_photo_mesh" };
            var verts = new Vector3[(nx + 1) * (ny + 1)];
            var uvs = new Vector2[verts.Length];
            var tris = new List<int>();

            for (int iy = 0; iy <= ny; iy++)
            {
                float v = iy / (float)ny;
                for (int ix = 0; ix <= nx; ix++)
                {
                    float u = ix / (float)nx;
                    float x = (u - 0.5f) * width;
                    float y = (v - 0.5f) * height;
                    float z = Mathf.Sin(u * Mathf.PI) * 0.014f - Mathf.Cos(v * Mathf.PI) * 0.005f
                        + (u * v > 0.54f ? (u * v - 0.54f) * 0.028f : 0f);
                    int idx = iy * (nx + 1) + ix;
                    verts[idx] = new Vector3(x, y, z);
                    uvs[idx] = new Vector2(u, v);
                    if (ix < nx && iy < ny)
                    {
                        int a = idx, b = idx + 1, c = idx + (nx + 1), d = c + 1;
                        tris.Add(a); tris.Add(c); tris.Add(b);
                        tris.Add(b); tris.Add(c); tris.Add(d);
                    }
                }
            }
            mesh.vertices = verts;
            mesh.uv = uvs;
            mesh.triangles = tris.ToArray();
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            TempResources.Add(mesh);

            var go = new GameObject("procedural_floating_family_photo");
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.rotation = rot;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mat = MakeLitTextured("procedural_family_photo_mat", CreateNaturalisticFamilyPhotoTexture(768, 576), 0f, 0.34f);
            mat.SetFloat("_Cull", 0f);
            mat.EnableKeyword("_EMISSION");
            mat.SetTexture("_EmissionMap", mat.GetTexture("_BaseMap"));
            mat.SetColor("_EmissionColor", new Color(0.085f, 0.070f, 0.052f));
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
        }

        /// <summary>
        /// High-resolution (768x576) original procedural vintage Kodachrome family portrait.
        /// Soft asymmetrical silhouettes, layered strand-textured hair, subtle natural brow/eye/
        /// lip shading and golden-hour rim light — zero reference pixels sampled.
        /// </summary>
        private static Texture2D CreateNaturalisticFamilyPhotoTexture(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true, false) { name = "original_family_photo_tex_768" };
            TempResources.Add(tex);
            var px = new Color[w * h];

            for (int y = 0; y < h; y++)
            {
                float v = y / (float)h;
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)w;
                    float nFine = Fbm2(u * 28f, v * 28f, 409);
                    float nBroad = Fbm2(u * 7f, v * 7f, 411);
                    bool isBorder = u < 0.044f || u > 0.956f || v < 0.056f || v > 0.944f;
                    Color c;
                    if (isBorder)
                    {
                        float stain = Fbm2(u * 9f, v * 9f, 91);
                        float corner = Mathf.Max(0f, Vector2.Distance(new Vector2(u, v), new Vector2(0.5f, 0.5f)) - 0.54f);
                        c = Color.Lerp(new Color(0.76f, 0.69f, 0.56f), new Color(0.46f, 0.36f, 0.25f), stain * 0.58f + corner * 1.4f);
                    }
                    else
                    {
                        // Golden-hour sunlit sky with soft cloud wash and warm backlit bokeh
                        float skyT = Smoothstep01(0.30f, 0.95f, v);
                        c = Color.Lerp(new Color(0.84f, 0.71f, 0.54f), new Color(0.42f, 0.51f, 0.60f), skyT);
                        float cloud = Smoothstep01(0.45f, 0.78f, Fbm2(u * 4.5f, v * 9f, 513));
                        c = Color.Lerp(c, new Color(0.92f, 0.86f, 0.76f), cloud * 0.25f * skyT);

                        // Warm backlit horizon trees / coastal bokeh behind subjects
                        float hill = 0.42f + Mathf.Sin(u * 5.0f + 0.6f) * 0.036f + (nBroad - 0.5f) * 0.04f;
                        if (v < hill)
                            c = Color.Lerp(new Color(0.20f, 0.21f, 0.18f), new Color(0.46f, 0.38f, 0.27f), Smoothstep01(0.08f, hill, v));

                        float bokeh = Mathf.Exp(-Mathf.Pow(Vector2.Distance(new Vector2(u, v), new Vector2(0.80f, 0.76f)) / 0.28f, 2f));
                        c = Color.Lerp(c, new Color(0.96f, 0.88f, 0.70f), bokeh * 0.52f);

                        // Three close shoulder-to-shoulder natural film portraits (no black ring halos!)
                        c = BlendNaturalPortrait(c, u, v, 0.63f, 0.57f, 0.102f, 0.140f,
                            new Color(0.28f, 0.23f, 0.18f), new Color(0.76f, 0.56f, 0.43f), new Color(0.18f, 0.12f, 0.08f),
                            0.95f, false, nFine, nBroad); // father
                        c = BlendNaturalPortrait(c, u, v, 0.34f, 0.52f, 0.094f, 0.130f,
                            new Color(0.32f, 0.35f, 0.38f), new Color(0.82f, 0.62f, 0.49f), new Color(0.24f, 0.15f, 0.10f),
                            1.18f, true, nFine, nBroad);  // mother (longer softly waved hair)
                        c = BlendNaturalPortrait(c, u, v, 0.485f, 0.33f, 0.082f, 0.112f,
                            new Color(0.58f, 0.26f, 0.22f), new Color(0.86f, 0.66f, 0.53f), new Color(0.30f, 0.20f, 0.12f),
                            0.88f, false, nFine, nBroad); // child centered

                        // Diagonal sunlit crease & weathered sepia edge foxing
                        float crease = Mathf.Exp(-Mathf.Pow((u * 0.70f + v * 0.50f - 0.61f) / 0.008f, 2f));
                        c = Color.Lerp(c, new Color(0.86f, 0.79f, 0.68f), crease * 0.24f);
                        float edgeDist = Mathf.Min(Mathf.Min(u - 0.044f, 0.956f - u), Mathf.Min(v - 0.056f, 0.944f - v));
                        float wear = 1f - Smoothstep01(0.0f, 0.12f, edgeDist);
                        c = Color.Lerp(c, new Color(0.40f, 0.28f, 0.18f), wear * (0.42f + 0.35f * Fbm2(u * 7f, v * 7f, 71)));
                    }

                    // Subtle analog film grain
                    float grain = (Hash2D(x, y, 19) - 0.5f) * 0.042f;
                    px[y * w + x] = new Color(
                        Mathf.Clamp01(c.r + grain),
                        Mathf.Clamp01(c.g + grain * 0.92f),
                        Mathf.Clamp01(c.b + grain * 0.86f), 1f);
                }
            }
            tex.SetPixels(px);
            tex.Apply(true, false);
            return tex;
        }

        private static Color BlendNaturalPortrait(
            Color bg, float u, float v, float cx, float cy, float rx, float ry,
            Color jacket, Color skin, Color hair, float hairLenScale, bool longHair, float nFine, float nBroad)
        {
            Color c = bg;
            float dx = (u - cx) / rx;
            float dy = (v - cy) / ry;

            // Back hair volume behind shoulders for long hair
            if (longHair)
            {
                float bkx = (u - cx) / (rx * 1.24f);
                float bky = (v - (cy - ry * 0.35f)) / (ry * 1.48f * hairLenScale);
                float br = Mathf.Sqrt(bkx * bkx + bky * bky) + (nBroad - 0.5f) * 0.20f;
                float ba = 1f - Smoothstep01(0.75f, 1.05f, br);
                float strand = 0.78f + 0.35f * Fbm2(u * 65f, v * 12f, 211);
                c = Color.Lerp(c, hair * strand, ba * 0.88f);
            }

            // Soft feathered torso/shoulders jacket + knit collar V
            float sh = Mathf.Sqrt(Mathf.Pow((u - cx) / (rx * 2.15f), 2f) + Mathf.Pow((v - (cy - ry * 2.15f)) / (ry * 1.92f), 2f));
            if (v < cy - ry * 0.55f)
            {
                float a = 1f - Smoothstep01(0.76f, 1.06f, sh);
                float lit = 0.68f + 0.44f * Smoothstep01(-0.8f, 0.9f, dx) + (nFine - 0.5f) * 0.16f;
                Color jCol = jacket * lit;
                // Lighter knit collar highlight near neck
                float collar = Mathf.Exp(-Mathf.Pow((Mathf.Abs(dx) * 0.65f + (dy + 1.05f) * 0.85f), 2f) * 6.5f);
                jCol = Color.Lerp(jCol, jCol * 1.35f + new Color(0.10f, 0.08f, 0.06f), collar * 0.55f);
                c = Color.Lerp(c, jCol, a * 0.96f);
            }

            // Natural tapered neck
            if (dy < -0.58f && dy > -1.32f && Mathf.Abs(dx) < 0.42f)
            {
                float na = 1f - Smoothstep01(0.28f, 0.42f, Mathf.Abs(dx));
                float nShade = Smoothstep01(-0.4f, 0.5f, dx) * 0.4f + 0.45f;
                c = Color.Lerp(c, skin * nShade, na * 0.92f);
            }

            // Soft asymmetrical oval jaw/head silhouette
            float jawTaper = dy < 0f ? 1.0f + (-dy) * 0.24f : 0.96f;
            float fr = Mathf.Sqrt(Mathf.Pow(dx * 1.12f * jawTaper, 2f) + Mathf.Pow(dy * 1.02f, 2f));
            float fa = 1f - Smoothstep01(0.84f, 1.03f, fr);
            if (fa > 0.001f)
            {
                // Golden-hour side key light from upper-right
                float key = Smoothstep01(-0.90f, 0.85f, dx * 0.72f + dy * 0.28f);
                Color face = Color.Lerp(skin * 0.64f, skin * 1.15f + new Color(0.06f, 0.04f, 0.02f), key);
                // Warm rosy cheeks
                float cheekL = Mathf.Exp(-(Mathf.Pow((dx + 0.34f) / 0.24f, 2f) + Mathf.Pow((dy + 0.14f) / 0.18f, 2f)));
                float cheekR = Mathf.Exp(-(Mathf.Pow((dx - 0.34f) / 0.24f, 2f) + Mathf.Pow((dy + 0.14f) / 0.18f, 2f)));
                face = Color.Lerp(face, face + new Color(0.10f, 0.02f, 0.01f), (cheekL + cheekR) * 0.32f);
                // Natural soft brow ridges
                float browL = Mathf.Exp(-(Mathf.Pow((dx + 0.29f) / 0.18f, 2f) + Mathf.Pow((dy - 0.25f) / 0.055f, 2f)));
                float browR = Mathf.Exp(-(Mathf.Pow((dx - 0.29f) / 0.18f, 2f) + Mathf.Pow((dy - 0.25f) / 0.055f, 2f)));
                face = Color.Lerp(face, hair * 0.85f, (browL + browR) * 0.42f);
                // Gentle smiling eyes with subtle glint (no black circles!)
                float eyeL = Mathf.Exp(-(Mathf.Pow((dx + 0.28f) / 0.15f, 2f) + Mathf.Pow((dy - 0.10f) / 0.075f, 2f)));
                float eyeR = Mathf.Exp(-(Mathf.Pow((dx - 0.28f) / 0.15f, 2f) + Mathf.Pow((dy - 0.10f) / 0.075f, 2f)));
                face = Color.Lerp(face, new Color(0.20f, 0.14f, 0.12f), (eyeL + eyeR) * 0.62f);
                // Tiny sunlit eye catchlights
                float glintL = Mathf.Exp(-(Mathf.Pow((dx + 0.25f) / 0.038f, 2f) + Mathf.Pow((dy - 0.12f) / 0.032f, 2f)));
                float glintR = Mathf.Exp(-(Mathf.Pow((dx - 0.31f) / 0.038f, 2f) + Mathf.Pow((dy - 0.12f) / 0.032f, 2f)));
                face = Color.Lerp(face, new Color(0.95f, 0.90f, 0.82f), (glintL + glintR) * 0.55f);
                // Nose bridge highlight & soft tip shadow
                float noseBridge = Mathf.Exp(-(Mathf.Pow(dx / 0.085f, 2f) + Mathf.Pow((dy + 0.02f) / 0.22f, 2f)));
                face += new Color(0.08f, 0.06f, 0.04f) * noseBridge * key;
                float underNose = Mathf.Exp(-(Mathf.Pow(dx / 0.15f, 2f) + Mathf.Pow((dy + 0.20f) / 0.065f, 2f)));
                face = Color.Lerp(face, face * 0.72f, underNose * 0.58f);
                // Warm natural smiling mouth line
                float smileCurve = dy + 0.39f - dx * dx * 0.42f;
                float mouth = Mathf.Exp(-(Mathf.Pow(dx / 0.24f, 2f) + Mathf.Pow(smileCurve / 0.065f, 2f)));
                float teeth = Mathf.Exp(-(Mathf.Pow(dx / 0.16f, 2f) + Mathf.Pow(smileCurve / 0.028f, 2f)));
                face = Color.Lerp(face, new Color(0.54f, 0.28f, 0.24f), mouth * 0.55f);
                face = Color.Lerp(face, new Color(0.88f, 0.80f, 0.72f), teeth * 0.38f);
                c = Color.Lerp(c, face, fa);
            }

            // Layered soft top/side hair cap with strand noise & rim highlight (NO hard black donut ring!)
            float hTop = Mathf.Sqrt(Mathf.Pow((dx + 0.02f) * 0.96f, 2f) + Mathf.Pow((dy - 0.36f) * 1.15f, 2f)) + (nBroad - 0.5f) * 0.22f;
            float topMask = Smoothstep01(0.18f, 0.52f, dy + dx * 0.12f) * (1f - Smoothstep01(0.76f, 1.08f, hTop));
            float sideMask = Smoothstep01(0.62f, 0.96f, Mathf.Abs(dx)) * Smoothstep01(-0.35f, 0.35f, dy) * (1f - Smoothstep01(0.88f, 1.24f, Mathf.Sqrt(dx * dx + dy * dy)));
            float ha = Mathf.Clamp01((topMask + sideMask * 0.75f) * (0.78f + 0.30f * Fbm2(u * 55f, v * 16f, 307)));
            Color hairCol = Color.Lerp(hair * 0.72f, hair * 1.55f + new Color(0.22f, 0.14f, 0.07f), Smoothstep01(0.20f, 0.95f, dx + dy * 0.25f));
            c = Color.Lerp(c, hairCol, ha * 0.90f);
            return c;
        }

        private static void BuildCurledBlueprintSheet(Transform parent, Vector3 pos, Quaternion rot, float width, float height, bool isRingSchematic)
        {
            const int nx = 18;
            const int ny = 14;
            var mesh = new Mesh { name = isRingSchematic ? "procedural_ring_blueprint" : "procedural_note_page" };
            var verts = new Vector3[(nx + 1) * (ny + 1)];
            var uvs = new Vector2[verts.Length];
            var tris = new List<int>();

            for (int iy = 0; iy <= ny; iy++)
            {
                float v = iy / (float)ny;
                for (int ix = 0; ix <= nx; ix++)
                {
                    float u = ix / (float)nx;
                    float x = (u - 0.5f) * width;
                    float y = (v - 0.5f) * height;
                    float z = Mathf.Sin(u * Mathf.PI * 1.15f) * width * 0.085f - (v - 0.5f) * (v - 0.5f) * height * 0.20f;
                    int idx = iy * (nx + 1) + ix;
                    verts[idx] = new Vector3(x, y, z);
                    uvs[idx] = new Vector2(u, v);
                    if (ix < nx && iy < ny)
                    {
                        int a = idx, b = idx + 1, c = idx + (nx + 1), d = c + 1;
                        tris.Add(a); tris.Add(c); tris.Add(b);
                        tris.Add(b); tris.Add(c); tris.Add(d);
                    }
                }
            }
            mesh.vertices = verts;
            mesh.uv = uvs;
            mesh.triangles = tris.ToArray();
            mesh.RecalculateNormals();
            TempResources.Add(mesh);

            var go = new GameObject(isRingSchematic ? "procedural_ring_blueprint_sheet" : "procedural_drifting_note");
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.rotation = rot;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mat = MakeLitTextured("paper_mat_" + go.name, CreateSchematicTexture(isRingSchematic ? 512 : 256, isRingSchematic ? 512 : 256, isRingSchematic), 0f, 0.20f);
            mat.SetFloat("_Cull", 0f);
            mat.EnableKeyword("_EMISSION");
            mat.SetTexture("_EmissionMap", mat.GetTexture("_BaseMap"));
            mat.SetColor("_EmissionColor", new Color(0.07f, 0.065f, 0.055f));
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
        }

        private static Texture2D CreateSchematicTexture(int w, int h, bool ringDrawing)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true, false) { name = "procedural_schematic_tex" };
            TempResources.Add(tex);
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            {
                float v = y / (float)h;
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)w;
                    Color c = new Color(0.74f, 0.69f, 0.60f, 1f);
                    float stainDist = Vector2.Distance(new Vector2(u, v), new Vector2(0.72f, 0.24f));
                    if (stainDist < 0.24f)
                        c = Color.Lerp(c, new Color(0.46f, 0.30f, 0.16f), (1f - stainDist / 0.24f) * 0.48f);
                    if (x % 24 == 0 || y % 24 == 0) c *= 0.88f;
                    if (x % 8 == 0 && (y < 14 || y > h - 14)) c *= 0.72f;
                    if (ringDrawing)
                    {
                        // Isometric 3D-projected rotating-ring space station blueprint schematic
                        float cosT = Mathf.Cos(0.38f), sinT = Mathf.Sin(0.38f);
                        float pu = u - 0.50f, pv = v - 0.50f;
                        float ru = pu * cosT + pv * sinT;
                        float rv = (-pu * sinT + pv * cosT) * 2.15f; // foreshortened ellipse
                        float rd = Mathf.Sqrt(ru * ru + rv * rv);

                        bool outerRim = Mathf.Abs(rd - 0.36f) < 0.013f || Mathf.Abs(rd - 0.305f) < 0.010f;
                        bool backDepth = Mathf.Abs(Mathf.Sqrt(ru * ru + Mathf.Pow(rv + 0.085f, 2f)) - 0.28f) < 0.006f && rv < -0.02f;
                        bool hubCyl = (Mathf.Abs(ru) < 0.042f && Mathf.Abs(rv) < 0.14f && (Mathf.Abs(Mathf.Abs(ru) - 0.042f) < 0.007f || Mathf.Abs(Mathf.Abs(rv) - 0.14f) < 0.007f));
                        bool spoke = false;
                        for (int k = 0; k < 6; k++)
                        {
                            float a = k * Mathf.PI / 3f;
                            float proj = Mathf.Abs(ru * Mathf.Sin(a) - rv * Mathf.Cos(a));
                            float along = ru * Mathf.Cos(a) + rv * Mathf.Sin(a);
                            if (along > 0.04f && along < 0.32f && proj < 0.0075f) spoke = true;
                        }
                        bool axisLine = Mathf.Abs(ru) < 0.005f && Mathf.Abs(rv) < 0.36f && ((y / 4) % 2 == 0);
                        if (outerRim || backDepth || hubCyl || spoke || axisLine)
                            c = new Color(0.14f, 0.14f, 0.13f, 1f);
                        // Technical callout lines & title block
                        if (u > 0.66f && u < 0.92f && v > 0.06f && v < 0.22f && (Mathf.Abs(u - 0.66f) < 0.007f || Mathf.Abs(v - 0.22f) < 0.007f || (y % 12 < 2 && u > 0.68f && u < 0.90f)))
                            c *= 0.56f;
                    }
                    else if (y % 18 < 4 && u > 0.12f && u < 0.82f && v > 0.18f && v < 0.86f)
                    {
                        c *= 0.72f;
                    }
                    px[y * w + x] = c;
                }
            }
            tex.SetPixels(px);
            tex.Apply(true, false);
            return tex;
        }

        private static void BuildPinnedLockerCard(Transform parent, Vector3 pos, bool isRocketDrawing)
        {
            var holder = new GameObject(isRocketDrawing ? "procedural_locker_rocket_drawing" : "procedural_locker_photo_card");
            holder.transform.SetParent(parent, false);
            holder.transform.position = pos;
            holder.transform.rotation = Quaternion.Euler(0f, -90f, isRocketDrawing ? -4f : 4f);

            float cw = isRocketDrawing ? 0.17f : 0.16f;
            float ch = isRocketDrawing ? 0.21f : 0.125f;
            // Gently curled paper mesh sitting off the locker face
            var mesh = new Mesh { name = holder.name + "_curled_mesh" };
            const int nx = 8, ny = 8;
            var verts = new Vector3[(nx + 1) * (ny + 1)];
            var uvs = new Vector2[verts.Length];
            var tris = new List<int>();
            for (int iy = 0; iy <= ny; iy++)
            {
                float v = iy / (float)ny;
                for (int ix = 0; ix <= nx; ix++)
                {
                    float u = ix / (float)nx;
                    float x = (u - 0.5f) * cw;
                    float y = (v - 0.5f) * ch;
                    float curl = isRocketDrawing ? -Mathf.Pow(1f - v, 2.2f) * 0.012f * (0.5f + 0.5f * Mathf.Sin(u * Mathf.PI)) : 0f;
                    int idx = iy * (nx + 1) + ix;
                    verts[idx] = new Vector3(x, y, curl);
                    uvs[idx] = new Vector2(u, v);
                    if (ix < nx && iy < ny)
                    {
                        int a = idx, b = idx + 1, cc = idx + (nx + 1), d = cc + 1;
                        tris.Add(a); tris.Add(cc); tris.Add(b);
                        tris.Add(b); tris.Add(cc); tris.Add(d);
                    }
                }
            }
            mesh.vertices = verts; mesh.uv = uvs; mesh.triangles = tris.ToArray();
            mesh.RecalculateNormals();
            TempResources.Add(mesh);
            var card = new GameObject("curled_card_sheet");
            card.transform.SetParent(holder.transform, false);
            card.AddComponent<MeshFilter>().sharedMesh = mesh;
            var cardMr = card.AddComponent<MeshRenderer>();

            var tex = new Texture2D(256, 320, TextureFormat.RGBA32, true, false) { name = "locker_card_tex" };
            TempResources.Add(tex);
            var px = new Color[256 * 320];
            for (int y = 0; y < 320; y++)
            {
                float v = y / 320f;
                for (int x = 0; x < 256; x++)
                {
                    float u = x / 256f;
                    float g = (Hash2D(x, y, 61) - 0.5f) * 0.06f;
                    float fox = (1f - Smoothstep01(0.0f, 0.16f, Mathf.Min(Mathf.Min(u, 1f - u), Mathf.Min(v, 1f - v)))) * 0.16f;
                    Color c = isRocketDrawing ? new Color(0.73f, 0.67f, 0.56f) : new Color(0.46f, 0.52f, 0.56f);
                    c = Color.Lerp(c, new Color(0.48f, 0.39f, 0.28f), fox);
                    if (isRocketDrawing)
                    {
                        // Delicate hand-sketched thin red/blue crayon rocket outlines
                        float crayon = 0.55f + 0.45f * Fbm2(u * 48f, v * 48f, 701);
                        float dx = Mathf.Abs(u - 0.5f);
                        bool bodyOutline = (v > 0.30f && v < 0.70f && Mathf.Abs(dx - 0.085f) < 0.011f) || (Mathf.Abs(v - 0.30f) < 0.010f && dx < 0.092f);
                        bool noseOutline = v >= 0.70f && v < 0.85f && Mathf.Abs(dx - (0.85f - v) * 0.57f) < 0.011f;
                        bool finOutline = v > 0.23f && v < 0.39f && dx > 0.08f && (Mathf.Abs(dx - (0.175f - (v - 0.23f) * 0.58f)) < 0.010f || Mathf.Abs(v - 0.23f) < 0.010f);
                        bool port = Mathf.Abs(Vector2.Distance(new Vector2(u, v), new Vector2(0.5f, 0.56f)) - 0.042f) < 0.008f;
                        bool exhaust = v > 0.12f && v < 0.30f && Mathf.Abs(Mathf.Sin(v * 68f + u * 20f)) < 0.18f && dx < 0.065f * (v / 0.30f);
                        if (bodyOutline || noseOutline || port) c = Color.Lerp(c, new Color(0.72f, 0.20f, 0.15f), 0.80f * crayon);
                        if (finOutline) c = Color.Lerp(c, new Color(0.24f, 0.36f, 0.58f), 0.76f * crayon);
                        if (exhaust) c = Color.Lerp(c, new Color(0.84f, 0.48f, 0.14f), 0.70f * crayon);
                    }
                    else if (v < 0.42f) c = new Color(0.32f, 0.28f, 0.24f);
                    px[y * 256 + x] = new Color(Mathf.Clamp01(c.r + g), Mathf.Clamp01(c.g + g), Mathf.Clamp01(c.b + g), 1f);
                }
            }
            tex.SetPixels(px);
            tex.Apply(true, false);
            var cardMat = MakeLitTextured("locker_card_mat_" + holder.name, tex, 0f, 0.18f);
            cardMat.SetFloat("_Cull", 0f);
            cardMr.sharedMaterial = cardMat;

            // Two translucent corner masking-tape strips holding the top corners
            var tapeMat = MakeLitColor("locker_tape_strip", new Color(0.74f, 0.68f, 0.50f), 0f, 0.25f);
            for (int side = -1; side <= 1; side += 2)
            {
                var tape = GameObject.CreatePrimitive(PrimitiveType.Quad);
                tape.transform.SetParent(holder.transform, false);
                tape.transform.localPosition = new Vector3(side * (cw * 0.40f), ch * 0.48f, -0.002f);
                tape.transform.localRotation = Quaternion.Euler(0f, 0f, side * -32f);
                tape.transform.localScale = new Vector3(0.044f, 0.015f, 1f);
                tape.GetComponent<MeshRenderer>().sharedMaterial = tapeMat;
            }
        }

        private static void BuildOrganicTubeDualMat(
            Transform parent, string name, Material primaryMat, Material gripMat,
            Vector3[] ctrlPts, float[] ctrlRadii, float[] ctrlFlatY,
            int radialSegs, int lengthSegs, float pleatAmp,
            bool closedDomeTip, bool assignFingerGripSubmesh)
        {
            int ringVertCount = radialSegs + 1;
            int bodyVerts = (lengthSegs + 1) * ringVertCount;
            int totalVerts = closedDomeTip ? bodyVerts + ringVertCount + 1 : bodyVerts;
            var verts = new Vector3[totalVerts];
            var uvs = new Vector2[totalVerts];
            var primaryTris = new List<int>();
            var gripTris = new List<int>();
            int n = ctrlPts.Length;

            Vector3 endCenter = Vector3.zero;
            Vector3 endFwd = Vector3.forward;
            Vector3 endSide = Vector3.right;
            Vector3 endUp = Vector3.up;
            float endR = 0.01f;
            float endFlatY = 1.0f;

            for (int iz = 0; iz <= lengthSegs; iz++)
            {
                float t = iz / (float)lengthSegs;
                float segF = t * (n - 1);
                int s0 = Mathf.Min(Mathf.FloorToInt(segF), n - 2);
                float lt = segF - s0;
                Vector3 c = Vector3.Lerp(ctrlPts[s0], ctrlPts[s0 + 1], lt);
                Vector3 fwd = (ctrlPts[s0 + 1] - ctrlPts[s0]).normalized;
                if (iz > 0 && iz < lengthSegs && s0 < n - 2 && lt > 0.5f)
                    fwd = Vector3.Slerp(fwd, (ctrlPts[s0 + 2] - ctrlPts[s0 + 1]).normalized, lt - 0.5f);
                Vector3 up = Mathf.Abs(Vector3.Dot(fwd, Vector3.up)) < 0.9f ? Vector3.up : Vector3.right;
                Vector3 side = Vector3.Cross(up, fwd).normalized;
                up = Vector3.Cross(fwd, side).normalized;

                // Gentle accordion knuckle pleats near 34% and 67% joint zones for realistic EVA fabric look
                float pleat = Mathf.Sin(t * lengthSegs * Mathf.PI * 0.85f) * pleatAmp;
                if (assignFingerGripSubmesh)
                {
                    float j1 = Mathf.Exp(-Mathf.Pow((t - 0.34f) / 0.09f, 2f));
                    float j2 = Mathf.Exp(-Mathf.Pow((t - 0.67f) / 0.09f, 2f));
                    pleat += (j1 + j2) * Mathf.Sin(t * Mathf.PI * 10f) * 0.00038f;
                }

                float r = Mathf.Lerp(ctrlRadii[s0], ctrlRadii[s0 + 1], lt) + pleat;
                float flatY = Mathf.Lerp(ctrlFlatY[s0], ctrlFlatY[s0 + 1], lt);
                if (closedDomeTip && iz == lengthSegs)
                {
                    r *= 0.84f;
                    endCenter = c;
                    endFwd = fwd;
                    endSide = side;
                    endUp = up;
                    endR = r;
                    endFlatY = flatY;
                }

                for (int ir = 0; ir <= radialSegs; ir++)
                {
                    float u = ir / (float)radialSegs;
                    float ang = u * Mathf.PI * 2f;
                    Vector3 offset = side * (Mathf.Cos(ang) * r) + up * (Mathf.Sin(ang) * r * flatY);
                    int idx = iz * ringVertCount + ir;
                    verts[idx] = c + offset;
                    uvs[idx] = new Vector2(u, t);
                    if (iz < lengthSegs && ir < radialSegs)
                    {
                        float tMid = (iz + 0.5f) / lengthSegs;
                        float angMid = ((ir + 0.5f) / radialSegs) * Mathf.PI * 2f;
                        // Clean full-ring rubberized fingertip caps (zero jagged side-seam sawtooth on fingers!)
                        bool isGrip = assignFingerGripSubmesh && tMid > 0.78f;
                        var list = isGrip ? gripTris : primaryTris;
                        int a = idx, b = idx + 1, cc = idx + ringVertCount, d = cc + 1;
                        list.Add(a); list.Add(cc); list.Add(b);
                        list.Add(b); list.Add(cc); list.Add(d);
                    }
                }
            }

            if (closedDomeTip)
            {
                int lastRingStart = lengthSegs * ringVertCount;
                int capRingStart = bodyVerts;
                int tipIdx = bodyVerts + ringVertCount;
                Vector3 capMidCenter = endCenter + endFwd * (endR * 0.52f);
                float capMidR = endR * 0.58f;
                var capList = assignFingerGripSubmesh ? gripTris : primaryTris;
                for (int ir = 0; ir <= radialSegs; ir++)
                {
                    float u = ir / (float)radialSegs;
                    float ang = u * Mathf.PI * 2f;
                    Vector3 offset = endSide * (Mathf.Cos(ang) * capMidR) + endUp * (Mathf.Sin(ang) * capMidR * endFlatY);
                    verts[capRingStart + ir] = capMidCenter + offset;
                    uvs[capRingStart + ir] = new Vector2(u, 1.0f);
                    if (ir < radialSegs)
                    {
                        int a = lastRingStart + ir, b = a + 1, cc = capRingStart + ir, d = cc + 1;
                        capList.Add(a); capList.Add(cc); capList.Add(b);
                        capList.Add(b); capList.Add(cc); capList.Add(d);
                        capList.Add(cc); capList.Add(tipIdx); capList.Add(d);
                    }
                }
                verts[tipIdx] = endCenter + endFwd * (endR * 0.88f);
                uvs[tipIdx] = new Vector2(0.5f, 1.0f);
            }

            var mesh = new Mesh { name = name + "_mesh" };
            mesh.vertices = verts;
            mesh.uv = uvs;
            if (gripTris.Count > 0)
            {
                mesh.subMeshCount = 2;
                mesh.SetTriangles(primaryTris, 0);
                mesh.SetTriangles(gripTris, 1);
            }
            else
            {
                mesh.triangles = primaryTris.ToArray();
            }
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            TempResources.Add(mesh);

            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterials = gripTris.Count > 0
                ? new[] { primaryMat, gripMat }
                : new[] { primaryMat };
        }


        // =========================================================================
        // 5. LIGHTING, ANALYTICAL VOLUMETRIC SUN SHAFTS, DUST MOTES & GRADING
        // =========================================================================

        private static void BuildLightingAndShafts(GameObject root, List<Bounds> shaftApertures)
        {
            var sunGo = new GameObject("orbital_sun_key");
            sunGo.transform.SetParent(root.transform, false);
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1.0f, 0.975f, 0.94f, 1f);
            sun.intensity = 8.8f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.91f;
            sun.shadowResolution = LightShadowResolution.VeryHigh;
            sunGo.transform.rotation = Quaternion.LookRotation(SunTravelDir);
            RenderSettings.sun = sun;

            ValidationUtility.AddPointLight(root, "emergency_beacon_red_point",
                new Vector3(-0.58f, 1.62f, -0.71f), 0.82f, 0.46f, new Color(1.0f, 0.08f, 0.03f), true);

            // Restrained warm sunlit floor bounce so crisp mullioned floor patches don't blow out into white glare
            ValidationUtility.AddPointLight(root, "floor_bounce_bay_a",
                new Vector3(0.14f, 0.36f, -1.42f), 2.5f, 0.36f, new Color(0.98f, 0.92f, 0.84f), false);
            ValidationUtility.AddPointLight(root, "floor_bounce_bay_b",
                new Vector3(0.14f, 0.36f, -0.54f), 2.5f, 0.38f, new Color(0.98f, 0.92f, 0.84f), false);

            // Restrained exterior sky-bounce just inside right viewports
            ValidationUtility.AddPointLight(root, "viewport_bounce_a",
                new Vector3(AX(0.76f), 1.68f, -1.16f), 1.9f, 0.42f, new Color(0.86f, 0.92f, 1.0f), false);
            ValidationUtility.AddPointLight(root, "viewport_bounce_b",
                new Vector3(AX(0.76f), 1.68f, -0.28f), 1.9f, 0.46f, new Color(0.86f, 0.92f, 1.0f), false);

            // Gentle camera fill for glove weave & locker hardware legibility
            ValidationUtility.AddPointLight(root, "foreground_soft_fill",
                new Vector3(0.32f, 1.24f, -2.02f), 2.2f, 0.34f, new Color(0.92f, 0.89f, 0.84f), false);
            ValidationUtility.AddPointLight(root, "door_locker_neutral_fill",
                new Vector3(-0.18f, 1.30f, -1.55f), 3.0f, 1.22f, new Color(0.80f, 0.85f, 0.90f), false);
            ValidationUtility.AddPointLight(root, "hatch_frame_warm_fill",
                new Vector3(0.02f, 1.42f, 0.12f), 3.0f, 0.72f, new Color(1.0f, 0.76f, 0.48f), false);
            ValidationUtility.AddPointLight(root, "ceiling_plenum_soft_fill",
                new Vector3(0.05f, 2.02f, -0.55f), 3.2f, 0.86f, new Color(0.86f, 0.88f, 0.92f), false);

            // Sparse warm corridor practicals leading toward far passage
            float[] pracZ = { 1.4f, 4.2f, 7.0f, 9.6f };
            float[] pracInt = { 0.28f, 0.48f, 1.00f, 1.85f };
            for (int i = 0; i < pracZ.Length; i++)
            {
                ValidationUtility.AddPointLight(root, "corridor_practical_" + i,
                    new Vector3(0f, 1.98f, pracZ[i]), i == 3 ? 5.2f : 3.0f, pracInt[i], new Color(1.0f, 0.80f, 0.54f), false);
            }

            // Procedural 3-pane mullioned sunlight floor-bar projectors matching real corridor windows (bays 0,1,2,4)
            Texture2D mullionCookie = CreateWindowMullionCookieTexture(128, 128);
            float[] winBayZ = { 1.20f, 2.40f, 3.60f, 6.22f };
            float[] winInt = { 20.0f, 16.0f, 12.0f, 9.0f };
            for (int i = 0; i < winBayZ.Length; i++)
            {
                var spotGo = new GameObject("corridor_window_sun_projector_" + i);
                spotGo.transform.SetParent(root.transform, false);
                spotGo.transform.position = new Vector3(AX(0.56f), 1.54f, winBayZ[i]);
                spotGo.transform.rotation = Quaternion.LookRotation(new Vector3(-0.46f, -1.45f, -0.06f).normalized);
                var sp = spotGo.AddComponent<Light>();
                sp.type = LightType.Spot;
                sp.color = new Color(1.0f, 0.94f, 0.85f, 1f);
                sp.intensity = winInt[i];
                sp.range = 3.2f;
                sp.spotAngle = 20f;
                sp.innerSpotAngle = 18.5f;
                sp.cookie = mullionCookie;
                sp.shadows = LightShadows.None;
            }

            // Matching foreground vestibule viewport projectors give the hero floor readable mullioned bars
            float[] vestWinZ = { -1.16f, -0.28f };
            for (int i = 0; i < vestWinZ.Length; i++)
            {
                var spotGo = new GameObject("vestibule_window_sun_projector_" + i);
                spotGo.transform.SetParent(root.transform, false);
                spotGo.transform.position = new Vector3(AX(0.78f), 1.68f, vestWinZ[i]);
                spotGo.transform.rotation = Quaternion.LookRotation(new Vector3(-0.56f, -0.95f, 0.28f).normalized);
                var sp = spotGo.AddComponent<Light>();
                sp.type = LightType.Spot;
                sp.color = new Color(1.0f, 0.94f, 0.86f, 1f);
                sp.intensity = i == 0 ? 16.0f : 13.0f;
                sp.range = 3.4f;
                sp.spotAngle = 20f;
                sp.innerSpotAngle = 18.5f;
                sp.cookie = mullionCookie;
                sp.shadows = LightShadows.None;
            }

            var shaftMat = CreateSunShaftAdditiveMaterial();
            var dustMat = CreateDustMoteMaterial();
            var rng = new System.Random(73103);

            for (int i = 0; i < shaftApertures.Count; i++)
            {
                Bounds ap = shaftApertures[i];
                float reach = i <= 1 ? 2.15f : 1.85f;
                float alphaScale = i <= 1 ? 0.058f : 0.034f;
                BuildSunShaftSlices(root.transform, "sun_shaft_" + i, ap, reach, alphaScale, shaftMat);
                SpawnDustMotesInShaft(root.transform, "dust_motes_" + i, ap, reach, i <= 1 ? 28 : 10, dustMat, rng);
            }
        }

        private static void BuildSunShaftSlices(
            Transform parent, string name, Bounds aperture, float length, float sliceAlpha, Material baseMat)
        {
            var group = new GameObject(name);
            group.transform.SetParent(parent, false);

            Vector3 dir = SunTravelDir;
            Vector3 start = aperture.center;
            Vector3 end = start + dir * length;

            Vector3 upPerp = Vector3.Cross(dir, Vector3.forward).normalized;
            Vector3 zAxis = Vector3.Cross(upPerp, dir).normalized;

            int slices = 6;
            for (int s = 0; s < slices; s++)
            {
                float frac = (s - (slices - 1) * 0.5f) / Mathf.Max(1f, (slices - 1) * 0.5f);
                Vector3 offset = upPerp * (frac * aperture.extents.y * 0.72f);

                var mesh = new Mesh { name = name + "_slice_" + s };
                float w0 = aperture.extents.z * 0.90f;
                float w1 = w0 * 1.32f;
                mesh.vertices = new[]
                {
                    start + offset - zAxis * w0,
                    start + offset + zAxis * w0,
                    end + offset + zAxis * w1,
                    end + offset - zAxis * w1
                };
                mesh.uv = new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1) };
                mesh.triangles = new[] { 0, 1, 2, 0, 2, 3 };
                mesh.RecalculateBounds();
                TempResources.Add(mesh);

                var go = new GameObject("slice_" + s);
                go.transform.SetParent(group.transform, false);
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                var mr = go.AddComponent<MeshRenderer>();
                var m = new Material(baseMat);
                TempResources.Add(m);
                m.SetColor("_BaseColor", new Color(1.0f, 0.96f, 0.90f, sliceAlpha * (1f - Mathf.Abs(frac) * 0.42f)));
                mr.sharedMaterial = m;
                mr.shadowCastingMode = ShadowCastingMode.Off;
                mr.receiveShadows = false;
            }
        }

        private static void SpawnDustMotesInShaft(
            Transform parent, string name, Bounds aperture, float length, int count, Material mat, System.Random rng)
        {
            var g = new GameObject(name);
            g.transform.SetParent(parent, false);
            for (int i = 0; i < count; i++)
            {
                float t = (float)rng.NextDouble() * 0.86f;
                Vector3 p = aperture.center + SunTravelDir * (t * length)
                    + new Vector3(
                        (float)(rng.NextDouble() - 0.5) * aperture.size.x * 1.35f,
                        (float)(rng.NextDouble() - 0.5) * aperture.size.y * 1.50f,
                        (float)(rng.NextDouble() - 0.5) * aperture.size.z * 1.50f);
                var speck = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                speck.name = "mote_" + i;
                speck.transform.SetParent(g.transform, false);
                speck.transform.position = p;
                speck.transform.localScale = Vector3.one * (0.0020f + (float)rng.NextDouble() * 0.0032f);
                var mr = speck.GetComponent<MeshRenderer>();
                mr.sharedMaterial = mat;
                mr.shadowCastingMode = ShadowCastingMode.Off;
                mr.receiveShadows = false;
            }
        }

        private static Texture2D CreateWindowMullionCookieTexture(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false, true)
            {
                name = "corridor_window_mullion_cookie",
                wrapMode = TextureWrapMode.Clamp
            };
            TempResources.Add(tex);
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            {
                float v = y / (float)(h - 1);
                float vy = Smoothstep01(0.31f, 0.34f, v) * (1f - Smoothstep01(0.66f, 0.69f, v));
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)(w - 1);
                    float ux = Smoothstep01(0.065f, 0.085f, u) * (1f - Smoothstep01(0.915f, 0.935f, u));
                    // Twin vertical mullion bar gaps matching crew_viewport_bay_frame & corridor window retainers
                    float m1 = 1f - Mathf.Exp(-Mathf.Pow((u - 0.36f) / 0.045f, 2f));
                    float m2 = 1f - Mathf.Exp(-Mathf.Pow((u - 0.64f) / 0.045f, 2f));
                    float hBar = 1f - 0.45f * Mathf.Exp(-Mathf.Pow((v - 0.50f) / 0.030f, 2f));
                    float a = Mathf.Clamp01(ux * vy * m1 * m2 * hBar);
                    px[y * w + x] = new Color(a, a, a, a);
                }
            }
            tex.SetPixels(px);
            tex.Apply(false, false);
            return tex;
        }

        private static Material CreateSunShaftAdditiveMaterial()
        {
            const int w = 128;
            const int h = 256;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true, false) { name = "sun_shaft_beam_tex" };
            TempResources.Add(tex);
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            {
                float v = y / (float)h;
                float axial = Smoothstep01(0.0f, 0.05f, v) * Mathf.Exp(-v * 2.0f) * (1f - Smoothstep01(0.84f, 1.0f, v));
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)w;
                    float edge = Smoothstep01(0.0f, 0.22f, u) * Smoothstep01(0.0f, 0.22f, 1f - u);
                    float ray = 0.92f + 0.08f * Mathf.Sin(u * 15f + 0.3f) * Mathf.Cos(u * 7f);
                    px[y * w + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(axial * edge * ray));
                }
            }
            tex.SetPixels(px);
            tex.Apply(true, false);

            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            var m = new Material(shader) { name = "sun_shaft_additive_mat" };
            TempResources.Add(m);
            m.SetTexture("_BaseMap", tex);
            m.SetColor("_BaseColor", new Color(1f, 0.96f, 0.90f, 0.12f));
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_Blend", 2f);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)BlendMode.One);
            m.SetFloat("_ZWrite", 0f);
            m.SetFloat("_Cull", 0f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = (int)RenderQueue.Transparent + 10;
            return m;
        }

        private static Material CreateDustMoteMaterial()
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            var m = new Material(shader) { name = "dust_mote_mat" };
            TempResources.Add(m);
            m.SetColor("_BaseColor", new Color(1.0f, 0.94f, 0.84f, 0.50f));
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)BlendMode.One);
            m.SetFloat("_ZWrite", 0f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = (int)RenderQueue.Transparent + 20;
            return m;
        }

        private static void CreatePostProcessingVolume(GameObject root)
        {
            var go = new GameObject("scene03_post_volume");
            go.transform.SetParent(root.transform, false);
            var vol = go.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.priority = 30f;

            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            profile.name = "scene03_lookdev_profile";
            TempResources.Add(profile);
            vol.sharedProfile = profile;

            var tm = profile.Add<Tonemapping>(true);
            tm.mode.value = TonemappingMode.ACES;

            var ca = profile.Add<ColorAdjustments>(true);
            ca.postExposure.value = 0.48f;
            ca.contrast.value = 6f;
            ca.saturation.value = -28f;

            var st = profile.Add<SplitToning>(true);
            st.shadows.value = new Color(0.48f, 0.52f, 0.58f, 1f);
            st.highlights.value = new Color(0.52f, 0.52f, 0.49f, 1f);
            st.balance.value = -8f;

            var bloom = profile.Add<Bloom>(true);
            bloom.threshold.value = 1.15f;
            bloom.intensity.value = 0.28f;
            bloom.scatter.value = 0.56f;
            bloom.highQualityFiltering.value = true;

            var vig = profile.Add<Vignette>(true);
            vig.center.value = new Vector2(0.5f, 0.5f);
            vig.intensity.value = 0.21f;
            vig.smoothness.value = 0.54f;

            var grain = profile.Add<FilmGrain>(true);
            grain.type.value = FilmGrainLookup.Thin1;
            grain.intensity.value = 0.042f;
            grain.response.value = 0.85f;
        }

        // =========================================================================
        // 6. CAMERA & RENDERING
        // =========================================================================

        private static Camera CreateHeroCamera(GameObject root)
        {
            var cam = ValidationUtility.CreateCamera(root, "reference03_camera");
            var data = cam.GetComponent<UniversalAdditionalCameraData>();
            if (data == null) data = cam.gameObject.AddComponent<UniversalAdditionalCameraData>();
            data.renderPostProcessing = true;
            cam.nearClipPlane = 0.015f;
            cam.farClipPlane = 45f;
            cam.backgroundColor = new Color(0.01f, 0.012f, 0.018f, 1f);
            return cam;
        }

        private static void SetCameraPose(Camera cam, Vector3 pos, Vector3 target, float fov, float rollDeg)
        {
            cam.fieldOfView = fov;
            cam.transform.position = pos;
            cam.transform.LookAt(target, Vector3.up);
            if (Mathf.Abs(rollDeg) > 0.01f)
                cam.transform.Rotate(0f, 0f, rollDeg, Space.Self);
        }

        private static void RenderToPng(Camera camera, string outputPath, int w, int h)
        {
            var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4, name = "ref03_rt" };
            rt.Create();
            var prevActive = RenderTexture.active;
            var prevTarget = camera.targetTexture;
            try
            {
                camera.targetTexture = rt;
                camera.Render();
                camera.Render();
                RenderTexture.active = rt;
                var tex = new Texture2D(w, h, TextureFormat.RGB24, false, false);
                tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
                tex.Apply();
                File.WriteAllBytes(outputPath, tex.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(tex);
            }
            finally
            {
                camera.targetTexture = prevTarget;
                RenderTexture.active = prevActive;
                rt.Release();
                UnityEngine.Object.DestroyImmediate(rt);
            }
        }

        // =========================================================================
        // 7. REUSABLE MATERIAL-CLASS PBR PIPELINE (PHASE 2 REALISM UPGRADE)
        // =========================================================================

        private class MaterialSet
        {
            public Texture2D albedo;
            public Texture2D normal;
            public Texture2D metallicSmooth;
            public float uvScale;
            public float bumpScale;
            public float defaultMetallic;
            public float defaultSmoothness;
        }

        private class SceneMaterialPipeline
        {
            private readonly MaterialSet quiltedPad;
            private readonly MaterialSet floorSteel;
            private readonly MaterialSet wornEnamel;
            private readonly MaterialSet lockerEnamel;
            private readonly MaterialSet darkSteel;
            private readonly MaterialSet paintedYellow;
            private readonly MaterialSet webbingStrap;
            private readonly MaterialSet agedRubber;
            private readonly MaterialSet redCanvas;
            private readonly Dictionary<string, Material> matCache = new Dictionary<string, Material>();

            public SceneMaterialPipeline()
            {
                quiltedPad = BuildBroadQuiltedPadSet(512);
                floorSteel = BuildScratchedSteelSet(512, true);
                wornEnamel = BuildWornEnamelSet(512, false);
                lockerEnamel = BuildWornEnamelSet(512, true);
                darkSteel = BuildScratchedSteelSet(256, false);
                paintedYellow = BuildPaintedMetalSet(256, 0.24f, 0.42f);
                webbingStrap = BuildFineCanvasSet(256, 0.18f, 0.16f, 0.26f);
                agedRubber = BuildNoiseSet(256, 0.08f, 0.02f, 0.18f, 2.0f, 0.25f);
                redCanvas = BuildFineCanvasSet(256, 0.24f, 0.14f, 0.34f);
            }

            public Material CreateCorridorSubfloorMaterial()
            {
                var m = MakeLitPbr("corridor_subfloor_brushed_steel",
                    floorSteel.albedo, floorSteel.normal, floorSteel.metallicSmooth,
                    floorSteel.defaultMetallic, floorSteel.defaultSmoothness, 0.55f);
                m.SetColor("_BaseColor", new Color(0.62f, 0.64f, 0.66f, 1f));
                m.SetVector("_BaseMap_ST", new Vector4(1.2f, 1.6f, 0f, 0f));
                return m;
            }

            public Material CreateQuiltedPadSkinMaterial()
            {
                var m = MakeLitPbr("procedural_continuous_quilted_pad",
                    quiltedPad.albedo, quiltedPad.normal, quiltedPad.metallicSmooth,
                    quiltedPad.defaultMetallic, quiltedPad.defaultSmoothness, 1.35f);
                m.SetColor("_BaseColor", new Color(0.66f, 0.58f, 0.45f, 1f));
                return m;
            }

            public void ApplyToHierarchy(GameObject root)
            {
                foreach (var mr in root.GetComponentsInChildren<MeshRenderer>(true))
                {
                    if (!mr.enabled) continue;
                    string rname = mr.name.ToLowerInvariant();
                    if (rname.Contains("viewport_glass") || rname.Contains("window_glass") ||
                        rname.Contains("beacon_lens") || rname.Contains("lamp_lens") ||
                        rname.Contains("far_lit_passage") || rname.Contains("corridor_subfloor_deck") ||
                        rname.Contains("duffel_patch") || rname.Contains("duffel_id_tag") || rname.Contains("mug_outer") ||
                        rname.Contains("procedural_") || rname.Contains("slice_") || rname.Contains("mote_"))
                        continue;

                    Material[] src = mr.sharedMaterials;
                    if (src == null || src.Length == 0) continue;
                    Material[] dst = new Material[src.Length];
                    float bestScale = 1.0f;
                    bool upgraded = false;

                    for (int i = 0; i < src.Length; i++)
                    {
                        Material m = src[i];
                        if (m == null) continue;
                        string mname = m.name.ToLowerInvariant();
                        if (mname.Contains("glass") || mname.Contains("lens") || mname.Contains("emissive"))
                        {
                            dst[i] = m;
                            continue;
                        }

                        Color baseCol = ReadBaseColor(m);
                        float srcMetal = m.HasProperty("metallicFactor") ? m.GetFloat("metallicFactor")
                            : (m.HasProperty("_Metallic") ? m.GetFloat("_Metallic") : 0.2f);
                        float srcRough = m.HasProperty("roughnessFactor") ? m.GetFloat("roughnessFactor")
                            : (m.HasProperty("_Smoothness") ? 1f - m.GetFloat("_Smoothness") : 0.55f);

                        MaterialSet set = Classify(mname, rname);
                        bestScale = set.uvScale;

                        Color tint = AdjustTint(baseCol, mname);
                        string key = mname + "|" + set.uvScale.ToString("F2");
                        if (!matCache.TryGetValue(key, out Material urpMat))
                        {
                            urpMat = MakeLitPbr(m.name + "_pbr", set.albedo, set.normal, set.metallicSmooth,
                                Mathf.Clamp01(Mathf.Lerp(srcMetal, set.defaultMetallic, 0.50f)),
                                Mathf.Clamp01(Mathf.Lerp(1f - srcRough, set.defaultSmoothness, 0.50f)),
                                set.bumpScale);
                            urpMat.SetColor("_BaseColor", tint);
                            matCache[key] = urpMat;
                        }
                        dst[i] = urpMat;
                        upgraded = true;
                    }

                    if (upgraded)
                    {
                        mr.sharedMaterials = dst;
                        EnsureBoxProjectedUVs(mr, bestScale);
                    }
                }
            }

            private MaterialSet Classify(string mname, string rname)
            {
                if (mname.Contains("pad_ivory") || rname.Contains("wall_pad"))
                    return quiltedPad;
                if (mname.Contains("locker_body") || mname.Contains("locker_door"))
                    return lockerEnamel;
                if (mname.Contains("rubber") || mname.Contains("seal") || mname.Contains("gasket") || mname.Contains("pipe_black"))
                    return agedRubber;
                if (mname.Contains("canvas_red") || mname.Contains("duffel_canvas"))
                    return redCanvas;
                if (mname.Contains("strap_orange") || mname.Contains("duffel_strap") || mname.Contains("stowage_strap"))
                    return webbingStrap;
                if (mname.Contains("yellow") || mname.Contains("ochre") || mname.Contains("grab"))
                    return paintedYellow;
                if (mname.Contains("ceiling_grate"))
                    return darkSteel;
                if (mname.Contains("floor") || mname.Contains("grate") || mname.Contains("threshold"))
                    return floorSteel;
                if (mname.Contains("steel") || mname.Contains("rib") || mname.Contains("frame") || mname.Contains("jamb") ||
                    mname.Contains("bolt") || mname.Contains("hinge") || mname.Contains("latch") || mname.Contains("vent"))
                    return darkSteel;
                return wornEnamel;
            }

            private Color AdjustTint(Color c, string mname)
            {
                if (mname.Contains("pad_ivory")) return new Color(0.60f, 0.56f, 0.49f, 1f); // Dirty khaki-ivory pads
                if (mname.Contains("duffel_canvas_red")) return new Color(0.40f, 0.060f, 0.048f, 1f);
                if (mname.Contains("ceiling_grate")) return new Color(0.17f, 0.165f, 0.15f, 1f);
                if (mname.Contains("strap_orange")) return new Color(0.56f, 0.235f, 0.045f, 1f);
                if (mname.Contains("yellow") || mname.Contains("grab")) return new Color(0.66f, 0.40f, 0.045f, 1f);
                if (mname.Contains("locker_body") || mname.Contains("locker_door")) return new Color(0.50f, 0.53f, 0.54f, 1f);
                if (mname.Contains("hero_door_ivory")) return new Color(0.66f, 0.66f, 0.60f, 1f);
                if (mname.Contains("floor") || mname.Contains("grate")) return new Color(0.56f, 0.60f, 0.63f, 1f); // Worn neutral brushed deck steel
                if (mname.Contains("hero_door_rib")) return new Color(0.50f, 0.475f, 0.42f, 1f);
                if (mname.Contains("rib") || mname.Contains("frame") || mname.Contains("jamb") || mname.Contains("hoop") || mname.Contains("edge_steel"))
                    return new Color(0.40f, 0.41f, 0.40f, 1f); // Structurally dark but still readable neutral gunmetal
                if (mname.Contains("wall_ivory") || mname.Contains("bulkhead_ivory") || mname.Contains("ceiling_ivory"))
                    return new Color(0.54f, 0.55f, 0.52f, 1f);
                return new Color(Mathf.Clamp01(c.r * 1.05f + 0.025f), Mathf.Clamp01(c.g * 1.05f + 0.025f), Mathf.Clamp01(c.b * 1.05f + 0.025f), 1f);
            }

            private void EnsureBoxProjectedUVs(MeshRenderer mr, float scale)
            {
                var mf = mr.GetComponent<MeshFilter>();
                if (mf == null || mf.sharedMesh == null) return;
                Mesh src = mf.sharedMesh;

                // World-space planar projection keeps grime, scratches and quilting continuous
                // across separately instanced wall/floor modules instead of restarting per tile.
                // The mesh copy is unique per renderer because the UVs depend on its transform.
                Mesh uvMesh = UnityEngine.Object.Instantiate(src);
                uvMesh.name = src.name + "_worldboxuv";
                Vector3[] v = uvMesh.vertices;
                Vector3[] n = uvMesh.normals;
                if (n == null || n.Length != v.Length)
                {
                    uvMesh.RecalculateNormals();
                    n = uvMesh.normals;
                }
                var uv = new Vector2[v.Length];
                for (int i = 0; i < v.Length; i++)
                {
                    Vector3 wp = mr.transform.TransformPoint(v[i]);
                    Vector3 wn = mr.transform.TransformDirection(n[i]).normalized;
                    Vector3 an = new Vector3(Mathf.Abs(wn.x), Mathf.Abs(wn.y), Mathf.Abs(wn.z));
                    if (an.x >= an.y && an.x >= an.z) uv[i] = new Vector2(wp.z, wp.y) * scale;
                    else if (an.y >= an.z) uv[i] = new Vector2(wp.x, wp.z) * scale;
                    else uv[i] = new Vector2(wp.x, wp.y) * scale;
                }
                uvMesh.uv = uv;
                uvMesh.RecalculateTangents();
                TempResources.Add(uvMesh);
                mf.sharedMesh = uvMesh;
            }

            public Material CreateBacklitFrostedGlassMaterial()
            {
                const int s = 256;
                var tex = new Texture2D(s, s, TextureFormat.RGBA32, true, false) { name = "frosted_viewport_tex" };
                TempResources.Add(tex);
                var px = new Color[s * s];
                for (int y = 0; y < s; y++)
                {
                    float v = y / (float)s;
                    for (int x = 0; x < s; x++)
                    {
                        float u = x / (float)s;
                        float frost = Fbm2(u * 6f, v * 6f, 51) * 0.58f + Fbm2(u * 20f, v * 20f, 83) * 0.28f;
                        float speck = Smoothstep01(0.74f, 0.92f, Fbm2(u * 64f, v * 64f, 107)) * 0.18f;
                        float microScratch = Smoothstep01(0.82f, 0.95f, Fbm2(u * 50f, v * 4f, 113)) * 0.16f;
                        float edgeGrime = 1f - Smoothstep01(0.0f, 0.16f, Mathf.Min(Mathf.Min(u, 1f - u), Mathf.Min(v, 1f - v)));
                        float bright = Mathf.Lerp(1.0f, 0.36f, Mathf.Clamp01(edgeGrime * 0.76f + frost * 0.22f + speck + microScratch));
                        px[y * s + x] = new Color(bright * 0.96f, bright * 0.98f, bright, 1f);
                    }
                }
                tex.SetPixels(px);
                tex.Apply(true, false);

                var m = MakeLitTextured("backlit_frosted_viewport_glass", tex, 0f, 0.65f);
                m.EnableKeyword("_EMISSION");
                m.SetTexture("_EmissionMap", tex);
                m.SetColor("_EmissionColor", new Color(1.32f, 1.27f, 1.18f));
                return m;
            }

            public Material CreateEmergencyBeaconMaterial()
            {
                const int s = 128;
                var tex = new Texture2D(s, s, TextureFormat.RGBA32, true, false) { name = "beacon_rib_tex" };
                TempResources.Add(tex);
                var px = new Color[s * s];
                for (int y = 0; y < s; y++)
                    for (int x = 0; x < s; x++)
                    {
                        float rib = 0.72f + 0.28f * Mathf.Sin(x / (float)s * Mathf.PI * 24f);
                        px[y * s + x] = new Color(1f * rib, 0.08f * rib, 0.03f * rib, 1f);
                    }
                tex.SetPixels(px);
                tex.Apply(true, false);

                var m = MakeLitTextured("emergency_beacon_red_hdr", tex, 0f, 0.92f);
                m.EnableKeyword("_EMISSION");
                m.SetTexture("_EmissionMap", tex);
                m.SetColor("_EmissionColor", new Color(8.6f, 0.26f, 0.07f));
                return m;
            }

            public Material CreateWarmHeaderLampMaterial()
            {
                var m = MakeLitColor("warm_header_lamp_hdr", new Color(1f, 0.78f, 0.48f), 0f, 0.72f);
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", new Color(1.9f, 1.25f, 0.58f));
                return m;
            }

            /// <summary>
            /// Broad soft-stitched quilted insulation blanket with diagonal fabric tension folds
            /// and a prominent dark coffee/rust water-stain splash and drip streaks.
            /// </summary>
            private static MaterialSet BuildBroadQuiltedPadSet(int size)
            {
                var alb = new Texture2D(size, size, TextureFormat.RGBA32, true, false) { wrapMode = TextureWrapMode.Repeat };
                var nrm = new Texture2D(size, size, TextureFormat.RGBA32, true, true) { wrapMode = TextureWrapMode.Repeat };
                var ms = new Texture2D(size, size, TextureFormat.RGBA32, true, true) { wrapMode = TextureWrapMode.Repeat };
                TempResources.Add(alb); TempResources.Add(nrm); TempResources.Add(ms);

                var ap = new Color[size * size];
                var np = new Color[size * size];
                var mp = new Color[size * size];
                float[] hmap = new float[size * size];

                for (int y = 0; y < size; y++)
                {
                    float v = y / (float)size;
                    for (int x = 0; x < size; x++)
                    {
                        float u = x / (float)size;
                        // Broad relaxed 2x2 insulation panels (no small bathroom-tile look!)
                        float gx = Mathf.Abs(Mathf.Sin(u * Mathf.PI * 2f));
                        float gy = Mathf.Abs(Mathf.Sin(v * Mathf.PI * 2f));
                        float pillow = Mathf.Pow(gx * gy, 0.34f);
                        float diagFold = Fbm2(u * 4.5f + v * 3.0f, v * 9.0f - u * 2.0f, 14) * 0.34f;
                        float fineCrease = Fbm2(u * 16f, v * 16f, 22) * 0.12f;
                        hmap[y * size + x] = pillow * 0.34f + diagFold + fineCrease;

                        // Prominent irregular water/coffee/rust leak stain + vertical drip streaks
                        float warp = (Fbm2(u * 5f, v * 5f, 81) - 0.5f) * 0.16f;
                        float bigDist = Vector2.Distance(new Vector2((u + warp) * 1.15f, v + warp * 0.7f), new Vector2(0.56f, 0.48f));
                        float bigBlob = 1f - Smoothstep01(0.14f, 0.34f, bigDist);
                        float tideLine = Smoothstep01(0.24f, 0.29f, bigDist) * (1f - Smoothstep01(0.29f, 0.35f, bigDist));
                        float drip = Smoothstep01(0.60f, 0.86f, Fbm2(u * 16f, v * 2.4f, 89)) * Smoothstep01(0.08f, 0.58f, 1f - v);
                        float seamDirt = 1f - Smoothstep01(0.0f, 0.20f, gx * gy);

                        Color baseC = Color.Lerp(new Color(0.82f, 0.79f, 0.72f), new Color(0.43f, 0.38f, 0.30f), Mathf.Clamp01(seamDirt * 0.42f + diagFold * 0.74f));
                        float stainAmt = Mathf.Clamp01(bigBlob * 0.68f + tideLine * 0.40f + drip * 0.42f);
                        baseC = Color.Lerp(baseC, new Color(0.38f, 0.22f, 0.11f), stainAmt);
                        baseC *= 0.93f + 0.08f * pillow;
                        ap[y * size + x] = baseC;
                        mp[y * size + x] = new Color(0f, 0f, 0f, Mathf.Lerp(0.12f, 0.26f, stainAmt));
                    }
                }
                SceneMaterialPipelineBakeNormal(hmap, size, np, 4.4f);
                alb.SetPixels(ap); alb.Apply(true, false);
                nrm.SetPixels(np); nrm.Apply(true, false);
                ms.SetPixels(mp); ms.Apply(true, false);
                return new MaterialSet { albedo = alb, normal = nrm, metallicSmooth = ms, uvScale = 0.82f, bumpScale = 1.15f, defaultMetallic = 0.0f, defaultSmoothness = 0.15f };
            }

            private static MaterialSet BuildScratchedSteelSet(int size, bool isFloor)
            {
                var alb = new Texture2D(size, size, TextureFormat.RGBA32, true, false) { wrapMode = TextureWrapMode.Repeat };
                var nrm = new Texture2D(size, size, TextureFormat.RGBA32, true, true) { wrapMode = TextureWrapMode.Repeat };
                var ms = new Texture2D(size, size, TextureFormat.RGBA32, true, true) { wrapMode = TextureWrapMode.Repeat };
                TempResources.Add(alb); TempResources.Add(nrm); TempResources.Add(ms);

                var ap = new Color[size * size];
                var np = new Color[size * size];
                var mp = new Color[size * size];
                float[] hmap = new float[size * size];

                for (int y = 0; y < size; y++)
                {
                    float v = y / (float)size;
                    for (int x = 0; x < size; x++)
                    {
                        float u = x / (float)size;
                        float grime = Fbm2(u * 5f, v * 5f, isFloor ? 21 : 41);
                        float streak = Fbm2(u * 42f, v * 3.5f, isFloor ? 23 : 43);
                        float scratch = Smoothstep01(isFloor ? 0.58f : 0.72f, 0.90f, streak);
                        hmap[y * size + x] = grime * 0.40f - scratch * 0.34f;

                        // Gritty dark gunmetal deck on floors; lighter worn brushed gunmetal on structural steel ribs/bezels
                        float baseV = isFloor ? Mathf.Lerp(0.56f, 0.86f, grime) : Mathf.Lerp(0.54f, 0.76f, grime);
                        Color c = new Color(baseV * 0.98f, baseV, baseV * 1.03f, 1f);
                        c = Color.Lerp(c, new Color(0.98f, 0.98f, 0.96f), scratch * (isFloor ? 0.82f : 0.52f));
                        float rust = Smoothstep01(0.62f, 0.86f, grime) * (isFloor ? 0.30f : 0.18f);
                        c = Color.Lerp(c, new Color(0.42f, 0.26f, 0.15f), rust);
                        ap[y * size + x] = c;

                        float metal = isFloor ? 0.14f : 0.55f;
                        float smooth = isFloor ? Mathf.Lerp(0.10f, 0.24f, scratch * 0.55f + (1f - grime) * 0.45f)
                                               : Mathf.Lerp(0.24f, 0.42f, scratch * 0.6f + (1f - grime) * 0.4f);
                        mp[y * size + x] = new Color(metal, 0f, 0f, smooth);
                    }
                }
                SceneMaterialPipelineBakeNormal(hmap, size, np, 1.5f);
                alb.SetPixels(ap); alb.Apply(true, false);
                nrm.SetPixels(np); nrm.Apply(true, false);
                ms.SetPixels(mp); ms.Apply(true, false);
                return new MaterialSet { albedo = alb, normal = nrm, metallicSmooth = ms, uvScale = isFloor ? 1.35f : 1.8f, bumpScale = 0.65f, defaultMetallic = isFloor ? 0.24f : 0.58f, defaultSmoothness = isFloor ? 0.24f : 0.28f };
            }

            private static MaterialSet BuildWornEnamelSet(int size, bool chippedLocker)
            {
                var alb = new Texture2D(size, size, TextureFormat.RGBA32, true, false) { wrapMode = TextureWrapMode.Repeat };
                var nrm = new Texture2D(size, size, TextureFormat.RGBA32, true, true) { wrapMode = TextureWrapMode.Repeat };
                var ms = new Texture2D(size, size, TextureFormat.RGBA32, true, true) { wrapMode = TextureWrapMode.Repeat };
                TempResources.Add(alb); TempResources.Add(nrm); TempResources.Add(ms);

                var ap = new Color[size * size];
                var np = new Color[size * size];
                var mp = new Color[size * size];
                float[] hmap = new float[size * size];

                for (int y = 0; y < size; y++)
                {
                    float v = y / (float)size;
                    for (int x = 0; x < size; x++)
                    {
                        float u = x / (float)size;
                        float blotch = Fbm2(u * 4.5f, v * 4.5f, chippedLocker ? 63 : 61);
                        float drip = Fbm2(u * 20f, v * 2.5f, 67);
                        float chip = Smoothstep01(chippedLocker ? 0.70f : 0.78f, chippedLocker ? 0.86f : 0.91f, Fbm2(u * 18f, v * 18f, 71));
                        hmap[y * size + x] = blotch * 0.25f - chip * 0.52f;

                        Color paintHi = chippedLocker ? new Color(0.84f, 0.86f, 0.86f) : new Color(0.88f, 0.87f, 0.84f);
                        Color dirtCol = chippedLocker ? new Color(0.50f, 0.49f, 0.46f) : new Color(0.62f, 0.57f, 0.50f);
                        Color c = Color.Lerp(paintHi, dirtCol, Mathf.Clamp01(blotch * 0.88f + drip * 0.48f));
                        c = Color.Lerp(c, new Color(0.34f, 0.32f, 0.30f), chip * (chippedLocker ? 0.48f : 0.40f));
                        ap[y * size + x] = c;
                        mp[y * size + x] = new Color(Mathf.Lerp(0.18f, 0.76f, chip), 0f, 0f, Mathf.Lerp(0.36f, 0.18f, blotch));
                    }
                }
                SceneMaterialPipelineBakeNormal(hmap, size, np, 1.35f);
                alb.SetPixels(ap); alb.Apply(true, false);
                nrm.SetPixels(np); nrm.Apply(true, false);
                ms.SetPixels(mp); ms.Apply(true, false);
                return new MaterialSet { albedo = alb, normal = nrm, metallicSmooth = ms, uvScale = chippedLocker ? 1.55f : 1.25f, bumpScale = 0.58f, defaultMetallic = chippedLocker ? 0.34f : 0.22f, defaultSmoothness = 0.28f };
            }

            private static MaterialSet BuildPaintedMetalSet(int size, float metal, float smooth)
            {
                var alb = new Texture2D(size, size, TextureFormat.RGBA32, true, false) { wrapMode = TextureWrapMode.Repeat };
                var nrm = new Texture2D(size, size, TextureFormat.RGBA32, true, true) { wrapMode = TextureWrapMode.Repeat };
                var ms = new Texture2D(16, 16, TextureFormat.RGBA32, false, true);
                TempResources.Add(alb); TempResources.Add(nrm); TempResources.Add(ms);
                var ap = new Color[size * size];
                var np = new Color[size * size];
                float[] h = new float[size * size];
                for (int y = 0; y < size; y++)
                    for (int x = 0; x < size; x++)
                    {
                        float n = Fbm2(x / (float)size * 8f, y / (float)size * 8f, 131);
                        float chip = Smoothstep01(0.75f, 0.90f, Fbm2(x / (float)size * 22f, y / (float)size * 22f, 137));
                        h[y * size + x] = n * 0.15f - chip * 0.4f;
                        float v = Mathf.Lerp(0.95f, 0.62f, n * 0.45f + chip * 0.55f);
                        ap[y * size + x] = new Color(v, v, v, 1f);
                    }
                SceneMaterialPipelineBakeNormal(h, size, np, 0.9f);
                alb.SetPixels(ap); alb.Apply(true, false);
                nrm.SetPixels(np); nrm.Apply(true, false);
                var mp = new Color[256];
                for (int i = 0; i < 256; i++) mp[i] = new Color(metal, 0f, 0f, smooth);
                ms.SetPixels(mp); ms.Apply(false, false);
                return new MaterialSet { albedo = alb, normal = nrm, metallicSmooth = ms, uvScale = 2.0f, bumpScale = 0.25f, defaultMetallic = metal, defaultSmoothness = smooth };
            }

            private static MaterialSet BuildFineCanvasSet(int size, float grimeAmp, float smooth, float bump)
            {
                var alb = CreateSubtleFabricAlbedo("canvas_alb", Color.white, grimeAmp);
                var nrm = CreateFineFabricNormal("canvas_nrm");
                var ms = new Texture2D(16, 16, TextureFormat.RGBA32, false, true);
                TempResources.Add(ms);
                var mp = new Color[256];
                for (int i = 0; i < 256; i++) mp[i] = new Color(0f, 0f, 0f, smooth);
                ms.SetPixels(mp); ms.Apply(false, false);
                return new MaterialSet { albedo = alb, normal = nrm, metallicSmooth = ms, uvScale = 2.2f, bumpScale = bump, defaultMetallic = 0f, defaultSmoothness = smooth };
            }

            private static MaterialSet BuildNoiseSet(int size, float amp, float metal, float smooth, float uvScale, float bump)
            {
                var alb = new Texture2D(size, size, TextureFormat.RGBA32, true, false) { wrapMode = TextureWrapMode.Repeat };
                var nrm = new Texture2D(size, size, TextureFormat.RGBA32, true, true) { wrapMode = TextureWrapMode.Repeat };
                var ms = new Texture2D(16, 16, TextureFormat.RGBA32, false, true);
                TempResources.Add(alb); TempResources.Add(nrm); TempResources.Add(ms);
                var ap = new Color[size * size];
                var np = new Color[size * size];
                float[] h = new float[size * size];
                for (int y = 0; y < size; y++)
                    for (int x = 0; x < size; x++)
                    {
                        float n = Fbm2(x / (float)size * 8f, y / (float)size * 8f, 97);
                        h[y * size + x] = n;
                        float v = 1f - amp * n;
                        ap[y * size + x] = new Color(v, v, v, 1f);
                    }
                SceneMaterialPipelineBakeNormal(h, size, np, 1.0f);
                alb.SetPixels(ap); alb.Apply(true, false);
                nrm.SetPixels(np); nrm.Apply(true, false);
                var mp = new Color[256];
                for (int i = 0; i < 256; i++) mp[i] = new Color(metal, 0f, 0f, smooth);
                ms.SetPixels(mp); ms.Apply(false, false);
                return new MaterialSet { albedo = alb, normal = nrm, metallicSmooth = ms, uvScale = uvScale, bumpScale = bump, defaultMetallic = metal, defaultSmoothness = smooth };
            }
        }

        private static Texture2D CreateDetailedNomexAlbedo(string name, Color tint)
        {
            const int s = 512;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, true, false) { name = name, wrapMode = TextureWrapMode.Repeat };
            TempResources.Add(tex);
            var px = new Color[s * s];
            for (int y = 0; y < s; y++)
            {
                float v = y / (float)s;
                for (int x = 0; x < s; x++)
                {
                    float u = x / (float)s;
                    float micro = ((x + y) % 2 == 0 ? 0.020f : -0.020f);
                    float grime = Fbm2(u * 6f, v * 6f, 117);
                    float crease = Fbm2(u * 3f, v * 12f, 129) * 0.30f;
                    // Subtle sewn panel seam line every 0.5 UV
                    float seam = (Mathf.Abs(u - 0.5f) < 0.006f || Mathf.Abs(v - 0.5f) < 0.006f) ? 0.14f : 0f;
                    float mod = Mathf.Clamp01(1f - 0.18f * (grime * 0.65f + crease) - seam + micro);
                    px[y * s + x] = new Color(tint.r * mod, tint.g * mod * 0.99f, tint.b * mod * 0.97f, 1f);
                }
            }
            tex.SetPixels(px);
            tex.Apply(true, false);
            return tex;
        }

        private static Texture2D CreateSubtleFabricAlbedo(string name, Color tint, float contrast)
        {
            const int s = 256;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, true, false) { name = name, wrapMode = TextureWrapMode.Repeat };
            TempResources.Add(tex);
            var px = new Color[s * s];
            for (int y = 0; y < s; y++)
            {
                float v = y / (float)s;
                for (int x = 0; x < s; x++)
                {
                    float u = x / (float)s;
                    float micro = ((x + y) % 2 == 0 ? 0.024f : -0.024f);
                    float grime = Fbm2(u * 5.5f, v * 5.5f, 113);
                    float crease = Fbm2(u * 2.5f, v * 9.0f, 127) * 0.35f;
                    float mod = Mathf.Clamp01(1f - contrast * (grime * 0.65f + crease) + micro);
                    px[y * s + x] = new Color(tint.r * mod, tint.g * mod, tint.b * mod, 1f);
                }
            }
            tex.SetPixels(px);
            tex.Apply(true, false);
            return tex;
        }

        private static Texture2D CreateFineFabricNormal(string name)
        {
            const int s = 256;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, true, true) { name = name, wrapMode = TextureWrapMode.Repeat };
            TempResources.Add(tex);
            var h = new float[s * s];
            var px = new Color[s * s];
            for (int y = 0; y < s; y++)
                for (int x = 0; x < s; x++)
                    h[y * s + x] = Fbm2(x / (float)s * 12f, y / (float)s * 12f, 151) * 0.35f
                                 + (((x % 4 < 2) ^ (y % 4 < 2)) ? 0.06f : -0.06f);
            SceneMaterialPipelineBakeNormal(h, s, px, 1.0f);
            tex.SetPixels(px);
            tex.Apply(true, false);
            return tex;
        }

        private static void SceneMaterialPipelineBakeNormal(float[] hmap, int size, Color[] outPixels, float strength)
        {
            for (int y = 0; y < size; y++)
            {
                int ym = (y - 1 + size) % size;
                int yp = (y + 1) % size;
                for (int x = 0; x < size; x++)
                {
                    int xm = (x - 1 + size) % size;
                    int xp = (x + 1) % size;
                    float dx = (hmap[y * size + xp] - hmap[y * size + xm]) * strength;
                    float dy = (hmap[yp * size + x] - hmap[ym * size + x]) * strength;
                    Vector3 n = new Vector3(-dx, -dy, 1f).normalized;
                    float rx = n.x * 0.5f + 0.5f;
                    // Metal-safe UnpackNormalAG encoding: nx stored in both R and A channels!
                    outPixels[y * size + x] = new Color(rx, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, rx);
                }
            }
        }

        private static Material MakeLitColor(string name, Color color, float metallic, float smoothness)
        {
            Shader s = Shader.Find("Universal Render Pipeline/Lit");
            var m = new Material(s) { name = name };
            TempResources.Add(m);
            m.SetColor("_BaseColor", color);
            m.SetFloat("_Metallic", metallic);
            m.SetFloat("_Smoothness", smoothness);
            return m;
        }

        private static Material MakeLitTextured(string name, Texture2D albedo, float metallic, float smoothness)
        {
            Shader s = Shader.Find("Universal Render Pipeline/Lit");
            var m = new Material(s) { name = name };
            TempResources.Add(m);
            m.SetColor("_BaseColor", Color.white);
            m.SetTexture("_BaseMap", albedo);
            m.SetFloat("_Metallic", metallic);
            m.SetFloat("_Smoothness", smoothness);
            return m;
        }

        private static Material MakeLitPbr(string name, Texture2D albedo, Texture2D normal, Texture2D metallicSmooth, float metallic, float smoothness, float bumpScale)
        {
            Shader s = Shader.Find("Universal Render Pipeline/Lit");
            var m = new Material(s) { name = name };
            TempResources.Add(m);
            m.SetColor("_BaseColor", Color.white);
            if (albedo != null) m.SetTexture("_BaseMap", albedo);
            if (normal != null)
            {
                m.SetTexture("_BumpMap", normal);
                m.SetFloat("_BumpScale", bumpScale);
                m.EnableKeyword("_NORMALMAP");
            }
            if (metallicSmooth != null)
            {
                m.SetTexture("_MetallicGlossMap", metallicSmooth);
                m.SetFloat("_Smoothness", 1.0f);
                m.EnableKeyword("_METALLICSPECGLOSSMAP");
            }
            else
            {
                m.SetFloat("_Metallic", metallic);
                m.SetFloat("_Smoothness", smoothness);
            }
            return m;
        }

        private static Color ReadBaseColor(Material m)
        {
            if (m.HasProperty("baseColorFactor")) return m.GetColor("baseColorFactor");
            if (m.HasProperty("_BaseColor")) return m.GetColor("_BaseColor");
            if (m.HasProperty("_Color")) return m.GetColor("_Color");
            return new Color(0.6f, 0.6f, 0.6f, 1f);
        }

        private static float Fbm2(float x, float y, int seed)
        {
            return ValueNoise(x, y, seed) * 0.52f
                 + ValueNoise(x * 2.02f, y * 2.02f, seed + 7) * 0.28f
                 + ValueNoise(x * 4.05f, y * 4.05f, seed + 13) * 0.14f
                 + ValueNoise(x * 8.10f, y * 8.10f, seed + 19) * 0.06f;
        }

        private static float ValueNoise(float x, float y, int seed)
        {
            int ix = Mathf.FloorToInt(x);
            int iy = Mathf.FloorToInt(y);
            float fx = x - ix;
            float fy = y - iy;
            fx = fx * fx * (3f - 2f * fx);
            fy = fy * fy * (3f - 2f * fy);
            float a = Hash2D(ix, iy, seed);
            float b = Hash2D(ix + 1, iy, seed);
            float c = Hash2D(ix, iy + 1, seed);
            float d = Hash2D(ix + 1, iy + 1, seed);
            return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fy);
        }

        private static float Hash2D(int x, int y, int seed)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263 + seed * 1442695041);
                h = (h ^ (h >> 13)) * 1274126177u;
                h ^= h >> 16;
                return (h & 0xffff) / 65535f;
            }
        }
    }
}
