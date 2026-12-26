using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace DeepOrbitValidation
{
    /// <summary>
    /// Repeatable Scene 02 (Docking Approach — references/02-Docking-Approach.png)
    /// same-angle lookdev and validation harness.
    /// Combines Sculta cockpit, composite reference02_tunnel, curved GF-731 hull shoulder,
    /// flat GF-731 service wall, left Ghost Ring exterior arc, cargo canisters, shared
    /// OrbitalBackdrop (starfield + Earth/Rayleigh atmosphere), and pinned shared EVA hands.
    /// </summary>
    public static class ReferenceTwoSameAngleShot
    {
        private const int LayerDefault = 0;
        private const int LayerBackdrop = 8;
        private const int LayerCockpitHands = 9;
        private const int LayerTunnel = 10;
        private const int LayerHull = 11;
        private const int LayerMouth = 12;

        private const int ShotWidth = 1600;
        private const int ShotHeight = 900;

        // Seated pilot hero pose looking through the single-window canopy down +Z.
        private static readonly Vector3 HeroEye = new Vector3(0f, 1.185f, -0.920f);
        private static readonly Vector3 HeroTarget = new Vector3(0f, 1.125f, 7.600f);
        private const float HeroFov = 70f;

        // Control stick grip radius is 27 mm vs shared hand canonical 21/19 mm cylinders.
        private const float LeftStickDorsalClearance = 0.002f;
        private const float RightStickDorsalClearance = 0.004f;

        private sealed class SurfaceSets
        {
            public ValidationProceduralAgingUtility.ProceduralWeatheringSet HeavyArmor;
            public ValidationProceduralAgingUtility.ProceduralWeatheringSet TunnelArmor;
            public ValidationProceduralAgingUtility.ProceduralWeatheringSet CockpitPanel;
            public Texture2D SubtleGrime;
        }

        public static void RenderReferenceTwoSameAngle() => ReferenceShot.Run("02", Execute);

        private static void Execute(GameObject root, string screenshotDir)
        {
            ConfigurePipeline();

            var camera = ReferenceShot.CreateCamera(
                root,
                "reference02 seated pilot camera",
                near: 0.015f,
                far: 1200f,
                background: new Color(0.002f, 0.003f, 0.008f, 1f));
            ReferenceShot.SetPose(camera, HeroEye, HeroTarget, HeroFov);
            CreatePostVolume(root);

            // 1. Cockpit foreground with single-window canopy openings and low-alpha glazing.
            var cockpitPrefab = ValidationUtility.LoadPrefab("cockpit_console_canopy");
            var cockpit = UnityEngine.Object.Instantiate(cockpitPrefab, Vector3.zero, Quaternion.identity, root.transform);
            cockpit.name = "foreground cockpit_console_canopy";
            ConfigureCanopyAndHud(cockpit.transform);
            SetLayerRecursively(cockpit, LayerCockpitHands);

            // 2. Cloud-native composite docking tunnel (mouth + lattice + peeled liner + side bay + gate + chamber).
            // Source +Y recedes into the station; glTFast maps +Y -> -Z, so yaw 180 restores +Z receding.
            var tunnelPrefab = ValidationUtility.LoadPrefab("reference02_tunnel");
            var tunnel = ValidationUtility.InstantiateAsset(
                tunnelPrefab, root, "composite reference02_tunnel", new Vector3(0f, 1.18f, 5.25f));
            tunnel.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            SetLayerRecursively(tunnel, LayerTunnel);
            AssignMouthLayer(tunnel.transform);
            HideContextBulkheadCheeks(tunnel.transform);

            // 3. Right GF-731 bulkhead wall + curved right-hand hull shoulder continuation.
            var hullWallPrefab = ValidationUtility.LoadPrefab("gf731_hull_service_wall");
            var hullWall = ValidationUtility.InstantiateAsset(
                hullWallPrefab, root, "production GF-731 right hull service wall", new Vector3(4.75f, 2.02f, 6.75f));
            hullWall.transform.rotation = Quaternion.Euler(0f, -104f, 0f);
            hullWall.transform.localScale = Vector3.one * 0.92f;
            SetLayerRecursively(hullWall, LayerHull);

            // Shoulder local origin matches service-wall source X=+3.68 m -> Unity local X=-3.68 m.
            // InstantiateAsset takes a world position, so assign localPosition explicitly after parenting.
            var shoulderPrefab = ValidationUtility.LoadPrefab("gf731_hull_shoulder_module");
            var shoulder = ValidationUtility.InstantiateAsset(
                shoulderPrefab, hullWall, "production GF-731 curved hull shoulder", Vector3.zero);
            shoulder.transform.localPosition = new Vector3(-3.68f, 0f, 0f);
            shoulder.transform.localRotation = Quaternion.identity;
            shoulder.transform.localScale = Vector3.one;
            SetLayerRecursively(shoulder, LayerHull);

            // 4. Exterior context outside left canopy: Ghost Ring arc + tumbled cargo canisters.
            var ringExteriorPrefab = ValidationUtility.LoadPrefab("ghost_ring_exterior_segment");
            var ringFragment = ValidationUtility.InstantiateAsset(
                ringExteriorPrefab, root, "upper left ghost ring fragment", new Vector3(-6.20f, 3.85f, 9.80f));
            ringFragment.transform.rotation = Quaternion.Euler(12f, 32f, -26f);
            ringFragment.transform.localScale = Vector3.one * 0.92f;

            var cargoPrefab = ValidationUtility.LoadPrefab("cargo_canister");
            PlaceCargo(cargoPrefab, root, "floating cargo near left", new Vector3(-5.65f, 2.08f, 6.20f), new Vector3(8f, 27f, 13f), 0.44f);
            PlaceCargo(cargoPrefab, root, "floating cargo far left", new Vector3(-6.85f, 2.65f, 8.95f), new Vector3(-11f, -18f, 23f), 0.36f);
            PlaceCargo(cargoPrefab, root, "floating cargo deep left", new Vector3(-5.95f, 3.20f, 11.20f), new Vector3(19f, -34f, -8f), 0.26f);

            // 5. Shared OrbitalBackdrop: starfield dome + Earth with dual-layer Rayleigh atmosphere.
            OrbitalBackdrop.CreateStarfieldDome(root, "reference02 starfield dome", diameter: 1400f, layer: LayerBackdrop);
            OrbitalBackdrop.CreateEarthWithAtmosphere(
                root,
                "reference02 curved earth backdrop",
                new Vector3(-78f, -106f, 128f),
                Quaternion.Euler(90f, 0f, 0f),
                diameter: 272f,
                sunDirection: new Vector3(0.62f, 0.56f, -0.55f).normalized,
                mapTilingOffset: new Vector4(3.2f, 3.2f, 0.14f, 0.24f),
                baseTint: new Color(0.84f, 0.92f, 1.0f, 1f),
                innerIntensity: 1.05f,
                outerIntensity: 0.95f,
                layer: LayerBackdrop);

            // 6. Apply weathered PBR surface sets before mounting shared EVA hands so hands stay untouched.
            ApplySceneMaterials(root);

            // 7. Mount pinned shared EVA Left & Right hands onto the cockpit control sticks.
            // Determine viewer-left/right dynamically by Unity bounds.center.x (glTFast negates Sculta X).
            var handsRoot = new GameObject("shared_eva_hands_root");
            handsRoot.transform.SetParent(root.transform, false);
            var hands = new SharedEvaHands();
            MountHandsOnSticks(cockpit, handsRoot.transform, hands, out Vector3 leftGripCenter, out Vector3 rightGripCenter);

            // 8. Lighting rig sized to fit URP's 2048x2048 additional shadow atlas with zero downscaling.
            SetupLighting(root);

            // Diagnostics and projection logs for visual inspection.
            LogProjectedBounds(camera, cockpit, "viewer_left_stick_grip", leftGripCenter);
            LogProjectedBounds(camera, cockpit, "viewer_right_stick_grip", rightGripCenter);
            LogKeywordProjection(camera, tunnel, "peeled_liner", new[] { "peeled" });
            LogKeywordProjection(camera, hullWall, "hull_shoulder", new[] { "shoulder_identity_band" });

            ReferenceShot.SetPose(camera, HeroEye, HeroTarget, HeroFov);
            ValidationUtility.RenderPng(camera, Path.Combine(screenshotDir, "reference02_same_angle.png"), ShotWidth, ShotHeight);

            Vector3 midGrips = (leftGripCenter + rightGripCenter) * 0.5f;
            ReferenceShot.Diagnostic(
                camera, screenshotDir, "reference02_diag_hands_controls",
                new Vector3(0f, 1.150f, -0.680f),
                midGrips + new Vector3(0f, -0.025f, 0.08f),
                62f, ShotWidth, ShotHeight);

            ReferenceShot.Diagnostic(
                camera, screenshotDir, "reference02_diag_mouth_tunnel",
                new Vector3(0f, 1.240f, 0.650f),
                new Vector3(0f, 1.200f, 10.500f),
                60f, ShotWidth, ShotHeight);

            ReferenceShot.Diagnostic(
                camera, screenshotDir, "reference02_diag_exterior_wide",
                new Vector3(-7.60f, 3.20f, 0.90f),
                new Vector3(1.60f, 1.75f, 7.20f),
                60f, ShotWidth, ShotHeight);
        }

        private static void ConfigurePipeline()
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
                urpAsset.shadowDistance = 38f;
                urpAsset.supportsHDR = true;
            }

            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.022f, 0.028f, 0.044f, 1f);
            RenderSettings.fog = false;

            Cubemap envCube = ReferenceLookdev.ReflectionMap("reference02_orbital_env", 64, dir =>
            {
                float earthMask = Mathf.Clamp01((-dir.y * 0.8f - dir.x * 0.35f) * 1.4f);
                float warmTunnel = Mathf.Clamp01(dir.z * 0.65f - Mathf.Abs(dir.x) * 0.35f);
                Color space = new Color(0.025f, 0.032f, 0.055f);
                Color earthBounce = new Color(0.09f, 0.24f, 0.50f);
                Color tunnelBounce = new Color(0.28f, 0.16f, 0.09f);
                return Color.Lerp(space, earthBounce, earthMask * 0.55f) + tunnelBounce * (warmTunnel * 0.28f);
            });
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom;
            RenderSettings.customReflectionTexture = envCube;
            RenderSettings.reflectionIntensity = 0.55f;
        }

        private static void CreatePostVolume(GameObject root)
        {
            var profile = ReferenceLookdev.CreateProfile(root, "reference02", priority: 20f,
                exposure: 0.48f, contrast: 18f, saturation: -4f);
            ReferenceLookdev.AddBloom(profile, threshold: 0.92f, intensity: 0.38f, scatter: 0.52f);
            ReferenceLookdev.AddFilm(profile, vignetteIntensity: 0.16f, vignetteSmoothness: 0.50f,
                grainIntensity: 0.052f, centerY: 0.48f, grainResponse: 0.86f);
        }

        private static void PlaceCargo(GameObject prefab, GameObject root, string name, Vector3 pos, Vector3 euler, float scale)
        {
            var cargo = ValidationUtility.InstantiateAsset(prefab, root, name, pos);
            cargo.transform.rotation = Quaternion.Euler(euler);
            cargo.transform.localScale = Vector3.one * scale;
        }

        private static void ConfigureCanopyAndHud(Transform cockpitRoot)
        {
            foreach (var renderer in cockpitRoot.GetComponentsInChildren<MeshRenderer>(true))
            {
                string path = ValidationUtility.TransformPath(renderer.transform).ToLowerInvariant();
                if (path.Contains("/cockpit/hud/") ||
                    path.Contains("hud_") ||
                    path.Contains("canopy_front_mid_crossbeam") ||
                    path.Contains("canopy_front_lower_seal") ||
                    path.Contains("canopy_front_upper_seal"))
                {
                    renderer.enabled = false;
                    continue;
                }

                if (!path.Contains("/canopy/glazing/"))
                    continue;

                bool frontPane = path.Contains("/front_lower") || path.Contains("/front_upper");
                bool sidePane = path.Contains("/side_left") || path.Contains("/side_right");
                Material[] srcMats = renderer.sharedMaterials;
                Material[] dstMats = new Material[srcMats.Length];
                for (int i = 0; i < srcMats.Length; i++)
                {
                    Material src = srcMats[i];
                    if (src == null) continue;
                    var copy = new Material(src);
                    Color c = ValidationSurface.ReadBaseColor(copy, Color.white);
                    bool edge = src.name.IndexOf("edge", StringComparison.OrdinalIgnoreCase) >= 0;
                    c.a = edge ? 0.18f : (frontPane ? 0.045f : (sidePane ? 0.068f : 0.055f));
                    SetBaseColor(copy, c);
                    SetMetallic(copy, 0f);
                    SetSmoothness(copy, edge ? 0.56f : 0.88f);
                    dstMats[i] = copy;
                }
                renderer.sharedMaterials = dstMats;
                renderer.enabled = true;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
            }
        }

        private static void AssignMouthLayer(Transform tunnelRoot)
        {
            foreach (var t in tunnelRoot.GetComponentsInChildren<Transform>(true))
            {
                string n = t.name.ToLowerInvariant();
                if (n.StartsWith("mouth__") || n.Contains("entrance_band") ||
                    n.Contains("mouth_strip") || n.Contains("context_"))
                {
                    t.gameObject.layer = LayerMouth;
                }
            }
        }

        private static void HideContextBulkheadCheeks(Transform tunnelRoot)
        {
            // Validation-only mask on the boxy side cheeks of reference02_mouth_context so the
            // circular docking collar opens onto Earth/cargo/Ghost Ring on the left and full
            // GF-731 hull plating on the right (matching Reference 02).
            int hidden = 0;
            foreach (var r in tunnelRoot.GetComponentsInChildren<MeshRenderer>(true))
            {
                string n = r.name.ToLowerInvariant();
                if (n.Contains("context_bulkhead_") ||
                    n.Contains("context_service_left") ||
                    n.Contains("context_cheek_"))
                {
                    r.enabled = false;
                    hidden++;
                }
            }
            Debug.Log("Reference02 hid context bulkhead cheek renderers=" + hidden);
        }

        private static void MountHandsOnSticks(
            GameObject cockpit,
            Transform handsRoot,
            SharedEvaHands hands,
            out Vector3 viewerLeftCenter,
            out Vector3 viewerRightCenter)
        {
            var grips = new List<MeshRenderer>();
            foreach (var r in cockpit.GetComponentsInChildren<MeshRenderer>(true))
            {
                string n = r.name.ToLowerInvariant();
                if (n.Contains("column_grip") && !n.Contains("rib"))
                    grips.Add(r);
            }
            if (grips.Count < 2)
                throw new InvalidDataException("Expected 2 control column grips in cockpit_console_canopy, found " + grips.Count);

            MeshRenderer leftRenderer = null;
            MeshRenderer rightRenderer = null;
            foreach (var r in grips)
            {
                if (r.bounds.center.x < 0f) leftRenderer = r;
                else rightRenderer = r;
            }
            if (leftRenderer == null || rightRenderer == null)
                throw new InvalidDataException("Could not separate viewer-left and viewer-right column grips by bounds.center.x");

            viewerLeftCenter = leftRenderer.bounds.center;
            viewerRightCenter = rightRenderer.bounds.center;

            // Relaxed flight-stick hold: forearms rise inward from lower-left/lower-right corners
            // so the quilted white dorsal gloves, knuckle domes and blue wrist couplings face the eye
            // while thumbs stay tucked below the amber top triggers.
            Vector3 leftForward = new Vector3(0.28f, 0.44f, 0.85f).normalized;
            Vector3 leftDorsal = Vector3.ProjectOnPlane(new Vector3(-0.34f, 0.78f, -0.52f), leftForward).normalized;
            Quaternion leftRot = Quaternion.LookRotation(leftForward, leftDorsal);
            Vector3 leftTarget = viewerLeftCenter + leftDorsal * LeftStickDorsalClearance + Vector3.up * -0.010f;
            var leftHand = hands.AtGrip(EvaHand.Left, handsRoot, leftTarget, leftRot);
            SetLayerRecursively(leftHand, LayerCockpitHands);

            Vector3 rightForward = new Vector3(-0.28f, 0.44f, 0.85f).normalized;
            Vector3 rightDorsal = Vector3.ProjectOnPlane(new Vector3(0.34f, 0.78f, -0.52f), rightForward).normalized;
            Quaternion rightRot = Quaternion.LookRotation(rightForward, rightDorsal);
            Vector3 rightTarget = viewerRightCenter + rightDorsal * RightStickDorsalClearance + Vector3.up * -0.010f;
            var rightHand = hands.AtGrip(EvaHand.Right, handsRoot, rightTarget, rightRot);
            SetLayerRecursively(rightHand, LayerCockpitHands);

            Debug.Log(
                "Reference02 mounted shared EVA hands: " +
                "viewerLeft node=" + leftRenderer.name + " grip=" + ValidationUtility.Vec(viewerLeftCenter) +
                " wrist=" + ValidationUtility.Vec(leftHand.transform.position) +
                " | viewerRight node=" + rightRenderer.name + " grip=" + ValidationUtility.Vec(viewerRightCenter) +
                " wrist=" + ValidationUtility.Vec(rightHand.transform.position));
        }

        private static void ApplySceneMaterials(GameObject root)
        {
            var sets = new SurfaceSets
            {
                HeavyArmor = ValidationProceduralAgingUtility.CreateHullArmorWeatheringSet("ref02 heavy hull armor", 2311, 0.56f, 0.50f, 0.68f),
                TunnelArmor = ValidationProceduralAgingUtility.CreateHullArmorWeatheringSet("ref02 tunnel armor", 5179, 0.52f, 0.42f, 0.58f),
                CockpitPanel = ValidationProceduralAgingUtility.CreateHullArmorWeatheringSet("ref02 cockpit panel", 7331, 0.34f, 0.16f, 0.36f),
                SubtleGrime = ValidationProceduralAgingUtility.CreateGrimeTexture("ref02 cockpit subtle grime", 9173, 0.18f)
            };

            var boxUv = new BoxProjection();
            var variantCache = new Dictionary<(Material src, string bucket), Material>();
            int tunedVariants = 0;
            int projectedRenderers = 0;
            int skippedLuminous = 0;

            foreach (var renderer in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (!renderer.enabled) continue;
                string path = ValidationUtility.TransformPath(renderer.transform).ToLowerInvariant();
                if (path.Contains("eva_gloved_hand") || path.Contains("starfield") || path.Contains("earth backdrop") ||
                    path.Contains("rayleigh") || path.Contains("outer atmosphere") || path.Contains("/canopy/glazing/"))
                    continue;

                bool mouthPart = renderer.gameObject.layer == LayerMouth || path.Contains("mouth__") ||
                    path.Contains("entrance_band") || path.Contains("context_");
                bool hullPart = path.Contains("hull service wall") || path.Contains("hull shoulder");
                bool exteriorPart = path.Contains("floating cargo") || path.Contains("ghost ring fragment");
                bool cockpitPart = path.Contains("foreground cockpit");
                bool tunnelPart = !mouthPart && (path.Contains("reference02_tunnel") || path.Contains("tunnel"));
                if (!(mouthPart || hullPart || exteriorPart || cockpitPart || tunnelPart))
                    continue;

                string bucket = hullPart ? "hull" : mouthPart ? "mouth" : exteriorPart ? "ext" : tunnelPart ? "tun" : "cockpit";
                float uvScale = hullPart ? 0.34f : mouthPart ? 0.48f : exteriorPart ? 0.52f : tunnelPart ? 0.62f : 1.75f;
                bool needsProjection = false;

                Material[] srcMats = renderer.sharedMaterials;
                Material[] dstMats = new Material[srcMats.Length];
                bool changed = false;

                for (int i = 0; i < srcMats.Length; i++)
                {
                    Material src = srcMats[i];
                    dstMats[i] = src;
                    if (src == null) continue;

                    string matName = src.name.ToLowerInvariant();
                    if (IsLuminousMaterial(src, matName))
                    {
                        skippedLuminous++;
                        if (!variantCache.TryGetValue((src, "emissive"), out Material emCopy))
                        {
                            emCopy = new Material(src);
                            TuneEmissiveMaterial(emCopy, matName);
                            variantCache[(src, "emissive")] = emCopy;
                        }
                        dstMats[i] = emCopy;
                        changed = true;
                        continue;
                    }

                    // Keep per-renderer subtle value variance using deterministic small buckets.
                    int variantBin = Mathf.FloorToInt(ValidationSurface.StableHash01(path + "/" + i) * 6f);
                    string cacheKey = bucket + "_" + variantBin;
                    if (!variantCache.TryGetValue((src, cacheKey), out Material copy))
                    {
                        copy = BuildWeatheredMaterial(src, matName, bucket, variantBin, sets);
                        variantCache[(src, cacheKey)] = copy;
                        tunedVariants++;
                    }
                    dstMats[i] = copy;
                    changed = true;
                    needsProjection = true;
                }

                if (changed)
                    renderer.sharedMaterials = dstMats;
                if (needsProjection)
                {
                    boxUv.ApplyLocal(renderer, uvScale);
                    projectedRenderers++;
                }
            }

            Debug.Log(
                "Reference02 materials: unique variants=" + tunedVariants +
                " projected renderers=" + projectedRenderers +
                " luminous=" + skippedLuminous);
        }

        private static Material BuildWeatheredMaterial(
            Material src,
            string matName,
            string bucket,
            int variantBin,
            SurfaceSets sets)
        {
            var copy = new Material(src);
            float binT = (variantBin + 0.5f) / 6f;

            float satScale = 0.72f;
            float valScale = 0.72f;
            float metalCap = 0.24f;
            float smoothCap = 0.24f;
            float normalScale = 0.65f;
            float occStrength = 0.55f;

            if (bucket == "hull")
            {
                satScale = 0.70f;
                valScale = 0.88f;
                metalCap = 0.28f;
                smoothCap = 0.30f;
                normalScale = 0.82f;
            }
            else if (bucket == "mouth")
            {
                satScale = 0.80f;
                valScale = 0.82f;
                metalCap = 0.22f;
                smoothCap = 0.30f;
                normalScale = 0.85f;
            }
            else if (bucket == "tun")
            {
                satScale = 0.72f;
                valScale = 0.74f;
                metalCap = 0.26f;
                smoothCap = 0.32f;
                normalScale = 0.70f;
            }
            else if (bucket == "ext")
            {
                satScale = 0.68f;
                valScale = 0.78f;
                metalCap = 0.26f;
                smoothCap = 0.28f;
                normalScale = 0.75f;
            }
            else // cockpit
            {
                satScale = 0.72f;
                valScale = 0.68f;
                metalCap = 0.32f;
                smoothCap = 0.26f;
                normalScale = 0.42f;
                occStrength = 0.35f;
            }

            if (matName.Contains("rubber") || matName.Contains("boot") || matName.Contains("grip") || matName.Contains("seal"))
            {
                metalCap = 0.02f;
                smoothCap = 0.16f;
                normalScale = 0.22f;
            }

            bool isOchreBand = matName.Contains("identity_band") || matName.Contains("ochre") || matName.Contains("band_");
            if (isOchreBand)
            {
                satScale = Mathf.Max(satScale, 0.88f);
                valScale = Mathf.Max(valScale, 0.94f);
                normalScale *= 0.72f;
            }

            bool isStencilText = matName.Contains("stencil") || matName.Contains("label_black") || matName.Contains("gf731");
            if (isStencilText)
            {
                valScale = 0.85f;
                normalScale = 0.20f;
            }

            Color c = ValidationSurface.ReadBaseColor(copy, Color.white);
            Color.RGBToHSV(c, out float h, out float s, out float v);
            if (isOchreBand)
                h = Mathf.Repeat(h + 0.015f, 1f);
            float vJitter = Mathf.Lerp(0.90f, 1.08f, binT);
            float sJitter = Mathf.Lerp(0.92f, 1.04f, binT);
            Color outColor = Color.HSVToRGB(h, s * satScale * sJitter, v * valScale * vJitter);
            outColor.a = c.a;
            SetBaseColor(copy, outColor);

            float metallic = Mathf.Min(GetMetallic(copy), metalCap);
            float smoothness = Mathf.Clamp(Mathf.Min(GetSmoothness(copy), smoothCap) * Mathf.Lerp(0.84f, 1.16f, binT), 0.03f, 0.42f);
            SetMetallic(copy, metallic);
            SetSmoothness(copy, smoothness);

            // Bind PBR weathering textures; glTFast requires _TEXTURE_TRANSFORM for *_ST.
            copy.EnableKeyword("_TEXTURE_TRANSFORM");
            float ox = ValidationSurface.StableHash01(src.name + "/ox/" + variantBin);
            float oy = ValidationSurface.StableHash01(src.name + "/oy/" + variantBin);
            float tile = Mathf.Lerp(0.88f, 1.14f, binT);
            Vector2 scaleVec = new Vector2(tile, tile);
            Vector2 offsetVec = new Vector2(ox, oy);
            Vector4 stVec = new Vector4(tile, tile, ox, oy);

            if (bucket == "cockpit")
            {
                BindTex(copy, "baseColorTexture", sets.SubtleGrime, scaleVec, offsetVec, stVec);
                if (!matName.Contains("rubber") && !matName.Contains("grip"))
                    BindTex(copy, "normalTexture", sets.CockpitPanel.Normal, scaleVec, offsetVec, stVec);
                SetFloatIfPresent(copy, "normalTexture_scale", normalScale);
            }
            else
            {
                var set = (bucket == "hull" || bucket == "mouth" || bucket == "ext") ? sets.HeavyArmor : sets.TunnelArmor;
                BindTex(copy, "baseColorTexture", set.Albedo, scaleVec, offsetVec, stVec);
                BindTex(copy, "metallicRoughnessTexture", set.MetallicRoughness, scaleVec, offsetVec, stVec);
                BindTex(copy, "normalTexture", set.Normal, scaleVec, offsetVec, stVec);
                SetFloatIfPresent(copy, "normalTexture_scale", normalScale);
                if (copy.HasProperty("occlusionTexture"))
                {
                    BindTex(copy, "occlusionTexture", set.Occlusion, scaleVec, offsetVec, stVec);
                    SetFloatIfPresent(copy, "occlusionTexture_strength", occStrength);
                    copy.EnableKeyword("_OCCLUSION");
                }
            }

            return copy;
        }

        private static void BindTex(Material mat, string prop, Texture2D tex, Vector2 scale, Vector2 offset, Vector4 st)
        {
            if (tex == null || !mat.HasProperty(prop)) return;
            mat.SetTexture(prop, tex);
            mat.SetTextureScale(prop, scale);
            mat.SetTextureOffset(prop, offset);
            string stProp = prop + "_ST";
            if (mat.HasProperty(stProp))
                mat.SetVector(stProp, st);
        }

        private static bool IsLuminousMaterial(Material src, string matName)
        {
            if (matName.Contains("screen_") || matName.Contains("trigger") ||
                matName.Contains("lamp") || matName.Contains("lens") ||
                matName.Contains("strip_light") || matName.Contains("button_amber") ||
                matName.Contains("button_green") || matName.Contains("indicator") ||
                matName.Contains("status") || matName.Contains("_lit"))
                return true;
            if (src.HasProperty("emissiveFactor") && src.GetColor("emissiveFactor").maxColorComponent > 0.01f)
                return true;
            if (src.HasProperty("_EmissionColor") && src.GetColor("_EmissionColor").maxColorComponent > 0.01f)
                return true;
            return false;
        }

        private static void TuneEmissiveMaterial(Material mat, string matName)
        {
            float scale = 1.0f;
            if (matName.Contains("button_green")) scale = 0.55f;
            else if (matName.Contains("button_amber")) scale = 0.78f;
            else if (matName.Contains("trigger")) scale = 1.25f;
            else if (matName.Contains("strip_light") || matName.Contains("lamp") || matName.Contains("lens")) scale = 1.05f;
            else if (matName.Contains("screen_")) scale = 0.85f;

            if (mat.HasProperty("emissiveFactor"))
                mat.SetColor("emissiveFactor", mat.GetColor("emissiveFactor") * scale);
            if (mat.HasProperty("_EmissionColor"))
                mat.SetColor("_EmissionColor", mat.GetColor("_EmissionColor") * scale);
        }

        private static void SetupLighting(GameObject root)
        {
            // Main orbital sunlight (only directional shadow caster in URP Forward).
            var sunGo = new GameObject("exterior orbital sun");
            sunGo.transform.SetParent(root.transform, false);
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1.0f, 0.88f, 0.72f, 1f);
            sun.intensity = 1.95f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.80f;
            sunGo.transform.rotation = Quaternion.Euler(32f, -46f, 8f);
            sun.cullingMask = ~(1 << LayerBackdrop);
            RenderSettings.sun = sun;

            // Cool earthshine fill from lower-left planet horizon.
            AddDirectional(root, "cool earthshine fill", new Vector3(-28f, 44f, 0f),
                new Color(0.28f, 0.50f, 0.90f), 0.34f, ~(1 << LayerBackdrop));

            // Hull readability fill matching exterior orbital bounce on the inward-angled right wall.
            AddDirectional(root, "right hull orbital bounce", new Vector3(16f, 68f, 0f),
                new Color(1.0f, 0.89f, 0.74f), 0.92f, 1 << LayerHull);

            // Cockpit / shared EVA hands subtle directional key & soft cool rim.
            AddDirectional(root, "cockpit hands soft key", new Vector3(28f, -26f, 8f),
                new Color(0.95f, 0.88f, 0.78f), 0.68f, 1 << LayerCockpitHands);
            AddDirectional(root, "cockpit hands cool rim", new Vector3(-16f, 132f, 0f),
                new Color(0.46f, 0.68f, 0.98f), 0.34f, 1 << LayerCockpitHands);
            AddDirectional(root, "cockpit bezel lift fill", new Vector3(12f, 16f, 0f),
                new Color(0.54f, 0.64f, 0.78f), 0.20f, 1 << LayerCockpitHands);

            // Tunnel interior fill (no shadows).
            AddDirectional(root, "tunnel interior fill", new Vector3(22f, -34f, 0f),
                new Color(0.92f, 0.82f, 0.70f), 0.38f, 1 << LayerTunnel);

            // Use 1 shadow-casting Spot light (1 shadow map instead of 6 cubemap faces for a Point light)
            // so URP's 2048x2048 additional shadow atlas stays at full resolution with 0 warnings.
            var mouthSpotGo = new GameObject("mouth hero shadow spot");
            mouthSpotGo.transform.SetParent(root.transform, false);
            mouthSpotGo.transform.position = new Vector3(-1.35f, 2.35f, 4.95f);
            mouthSpotGo.transform.LookAt(new Vector3(0.35f, 1.05f, 10.60f));
            var mouthSpot = mouthSpotGo.AddComponent<Light>();
            mouthSpot.type = LightType.Spot;
            mouthSpot.color = new Color(1.0f, 0.66f, 0.36f);
            mouthSpot.intensity = 2.60f;
            mouthSpot.range = 14f;
            mouthSpot.spotAngle = 96f;
            mouthSpot.innerSpotAngle = 48f;
            mouthSpot.shadows = LightShadows.Soft;
            mouthSpot.shadowStrength = 0.72f;

            for (int i = 0; i < 6; i++)
            {
                float z = 7.45f + i * 1.85f;
                bool cool = i % 3 == 1;
                Color c = cool ? new Color(0.46f, 0.68f, 1.0f) : new Color(1.0f, 0.56f, 0.24f);
                float side = i % 2 == 0 ? -1.45f : 1.45f;
                float intensity = cool ? 0.68f : 0.76f;
                ValidationUtility.AddPointLight(root, "tunnel practical " + i,
                    new Vector3(side, 2.25f, z), 4.0f, intensity, c, shadows: false);
            }

            // Deep service chamber warm amber end glow beyond the far gate.
            ValidationUtility.AddPointLight(root, "far gate amber practical",
                new Vector3(0f, 1.45f, 14.3f), 5.2f, 1.45f, new Color(1.0f, 0.52f, 0.20f), shadows: false);
            ValidationUtility.AddPointLight(root, "deep chamber warm practical",
                new Vector3(0.25f, 1.85f, 17.8f), 5.4f, 1.65f, new Color(1.0f, 0.45f, 0.16f), shadows: false);
            ValidationUtility.AddPointLight(root, "deep chamber cool accent",
                new Vector3(-0.35f, 1.15f, 19.6f), 2.8f, 0.75f, new Color(0.32f, 0.66f, 1.0f), shadows: false);

            // Subtle amber practicals inside the cockpit near the console & dual hands.
            var leftConsole = ValidationUtility.AddPointLight(root, "left console amber practical",
                new Vector3(-0.46f, 0.99f, -0.06f), 0.62f, 0.09f, new Color(1.0f, 0.52f, 0.22f));
            leftConsole.cullingMask = 1 << LayerCockpitHands;
            var rightConsole = ValidationUtility.AddPointLight(root, "right console amber practical",
                new Vector3(0.46f, 0.99f, -0.06f), 0.62f, 0.09f, new Color(1.0f, 0.52f, 0.22f));
            rightConsole.cullingMask = 1 << LayerCockpitHands;
            var overhead = ValidationUtility.AddPointLight(root, "canopy overhead warm practical",
                new Vector3(0f, 1.64f, -0.10f), 1.05f, 0.12f, new Color(1.0f, 0.58f, 0.26f));
            overhead.cullingMask = 1 << LayerCockpitHands;
        }

        private static Light AddDirectional(GameObject root, string name, Vector3 euler, Color color, float intensity, int mask)
        {
            var go = new GameObject(name);
            go.transform.SetParent(root.transform, false);
            go.transform.rotation = Quaternion.Euler(euler);
            var light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = color;
            light.intensity = intensity;
            light.shadows = LightShadows.None;
            light.cullingMask = mask;
            return light;
        }

        private static void SetLayerRecursively(GameObject root, int layer)
        {
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                t.gameObject.layer = layer;
        }

        private static void LogProjectedBounds(Camera camera, GameObject root, string label, Vector3 point)
        {
            Vector3 vp = camera.WorldToViewportPoint(point);
            Debug.Log("Reference02 projection " + label + " world=" + ValidationUtility.Vec(point) + " vp=" + ValidationUtility.Vec(vp));
        }

        private static void LogKeywordProjection(Camera camera, GameObject root, string label, string[] keywords)
        {
            if (!ValidationUtility.TryGetKeywordBounds(root, keywords, false, out Bounds bounds, out int matched))
            {
                Debug.Log("Reference02 projection " + label + ": no matching renderers");
                return;
            }
            Vector3 vp = camera.WorldToViewportPoint(bounds.center);
            Debug.Log("Reference02 projection " + label + " matched=" + matched +
                " center=" + ValidationUtility.Vec(bounds.center) + " vp=" + ValidationUtility.Vec(vp));
        }

        private static void SetBaseColor(Material m, Color c)
        {
            if (m.HasProperty("baseColorFactor")) m.SetColor("baseColorFactor", c);
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            if (m.HasProperty("_Color")) m.SetColor("_Color", c);
        }

        private static float GetMetallic(Material m)
        {
            if (m.HasProperty("metallicFactor")) return m.GetFloat("metallicFactor");
            if (m.HasProperty("_Metallic")) return m.GetFloat("_Metallic");
            return 0f;
        }

        private static void SetMetallic(Material m, float v)
        {
            if (m.HasProperty("metallicFactor")) m.SetFloat("metallicFactor", v);
            if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", v);
        }

        private static float GetSmoothness(Material m)
        {
            if (m.HasProperty("roughnessFactor")) return 1f - m.GetFloat("roughnessFactor");
            if (m.HasProperty("_Smoothness")) return m.GetFloat("_Smoothness");
            return 0f;
        }

        private static void SetSmoothness(Material m, float v)
        {
            v = Mathf.Clamp01(v);
            if (m.HasProperty("roughnessFactor")) m.SetFloat("roughnessFactor", 1f - v);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", v);
        }

        private static void SetFloatIfPresent(Material m, string prop, float v)
        {
            if (m.HasProperty(prop)) m.SetFloat(prop, v);
        }
    }
}
