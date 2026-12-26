using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static DeepOrbitValidation.ValidationMapMath;

namespace DeepOrbitValidation
{
    /// <summary>
    /// Repeatable Scene 07 (Hull Breach — references/07-Hull-Breach.png)
    /// same-angle lookdev and validation harness.
    /// Combines new Sculta masters (hull_breach_corridor_shell, hull_breach_debris_rig)
    /// with existing eva_tether_winch, hull_breach_fragment_kit, hull_breach_tear_presets,
    /// recovery_drone, cargo_canister, pinned shared EVA left hand, Unity-native crinkled
    /// gold MLI foil flaps, volumetric drone headlights, and a night Earth + aurora backdrop.
    /// </summary>
    public static class ReferenceSevenSameAngleShot
    {
        private const int LayerDefault = 0;
        private const int LayerBackdrop = 8;
        private const int LayerForeground = 9;
        private const int LayerCorridor = 10;
        private const int LayerExteriorRig = 11;

        private const int ShotWidth = 1600;
        private const int ShotHeight = 900;

        // First-person wide view from walkway edge looking slightly right into the blown-out breach.
        private static readonly Vector3 HeroEye = new Vector3(0.46f, 1.12f, -1.36f);
        private static readonly Vector3 HeroTarget = new Vector3(1.42f, 1.04f, 5.10f);
        private const float HeroFov = 68f;
        private const float HeroRoll = -4.0f;

        public static void RenderReferenceSevenSameAngle() => ReferenceShot.Run("07", Execute);

        private sealed class SurfaceBank
        {
            public ValidationProceduralAgingUtility.ProceduralWeatheringSet HullArmor;
            public ValidationProceduralAgingUtility.ProceduralWeatheringSet DeckGrating;
            public Texture2D BrushedAlb;
            public Texture2D BrushedNrm;
            public Texture2D RubberAlb;
            public Texture2D RubberNrm;
            public Texture2D FoilNrm;
        }

        private static void Execute(GameObject root, string screenshotDir)
        {
            ReferenceLookdev.ConfigureUrp(45f);
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.020f, 0.028f, 0.042f, 1f);
            RenderSettings.fog = false;

            Cubemap envCube = ReferenceLookdev.ReflectionMap("reference07_breach_env", 64, dir =>
            {
                float earthMask = Mathf.Clamp01((-dir.y * 0.85f + dir.x * 0.30f) * 1.4f);
                float auroraMask = Mathf.Clamp01(dir.x * 0.55f - Mathf.Abs(dir.y + 0.12f) * 2.2f);
                float corridorWarm = Mathf.Clamp01(-dir.x * 0.72f + dir.z * 0.32f);
                Color space = new Color(0.015f, 0.020f, 0.036f);
                Color earthBlue = new Color(0.08f, 0.19f, 0.44f);
                Color auroraGreen = new Color(0.04f, 0.36f, 0.22f);
                Color warmBounce = new Color(0.42f, 0.23f, 0.10f);
                return Color.Lerp(space, earthBlue, earthMask * 0.65f)
                    + auroraGreen * (auroraMask * 0.28f)
                    + warmBounce * (corridorWarm * 0.45f);
            });
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom;
            RenderSettings.customReflectionTexture = envCube;
            RenderSettings.reflectionIntensity = 0.75f;

            var camera = ReferenceShot.CreateCamera(
                root,
                "reference07 hull breach camera",
                near: 0.02f,
                far: 1200f,
                background: new Color(0.002f, 0.003f, 0.008f, 1f));
            ReferenceShot.SetPose(camera, HeroEye, HeroTarget, HeroFov, HeroRoll);
            CreatePostVolume(root);

            var bank = BuildSurfaceBank();
            var boxUv = new BoxProjection();

            // 1. Main curved GF-731 corridor shell & blown-out breach arch
            var corridorPrefab = ValidationUtility.LoadPrefab("hull_breach_corridor_shell");
            var corridor = ValidationUtility.InstantiateAsset(
                corridorPrefab, root, "hero_hull_breach_corridor_shell", Vector3.zero);
            ValidationUtility.SetLayerRecursively(corridor, LayerCorridor);
            ApplyCorridorMaterials(corridor, bank, boxUv);
            ApplyCurvedGf731BandStencil(corridor, bank);

            // 2. Selective reused breach fragments along the rim (placeholder bulkheads/decks disabled)
            var fragPrefab = ValidationUtility.LoadPrefab("hull_breach_fragment_kit");
            var fragUpper = ValidationUtility.InstantiateAsset(
                fragPrefab, root, "reused_breach_fragments_upper", new Vector3(1.18f, 1.56f, 3.65f));
            fragUpper.transform.rotation = Quaternion.Euler(14f, -66f, 18f);
            fragUpper.transform.localScale = Vector3.one * 0.78f;
            FilterBreachKitRenderers(fragUpper, keepPetals: true, keepHoneycomb: true, keepAnchors: true);
            ValidationUtility.SetLayerRecursively(fragUpper, LayerCorridor);
            ApplyGenericMetalAging(fragUpper, bank, boxUv, 0.58f);

            var tearPrefab = ValidationUtility.LoadPrefab("hull_breach_tear_presets");
            var tearLower = ValidationUtility.InstantiateAsset(
                tearPrefab, root, "reused_breach_tear_lower_right", new Vector3(1.12f, -0.26f, 2.38f));
            tearLower.transform.rotation = Quaternion.Euler(-78f, -98f, 8f);
            tearLower.transform.localScale = Vector3.one * 0.56f;
            ValidationUtility.KeepOnlyBranch(tearLower.transform, "tear_presets_large", enableSelected: true);
            HideContextBulkheadAndDeck(tearLower);
            ValidationUtility.SetLayerRecursively(tearLower, LayerCorridor);
            ApplyGenericMetalAging(tearLower, bank, boxUv, 0.62f);

            // 3. Unity-native crinkled gold MLI foil flaps anchored around torn breach lips
            BuildGoldMliFlaps(root.transform, bank.FoilNrm);

            // 4. Foreground EVA tether winch + pinned shared EVA Left hand gripping carry handle
            var winchPrefab = ValidationUtility.LoadPrefab("eva_tether_winch");
            var winch = ValidationUtility.InstantiateAsset(
                winchPrefab, root, "foreground_eva_tether_winch", new Vector3(0.28f, 0.76f, -0.78f));
            winch.transform.rotation = Quaternion.Euler(12f, 148f, -6f);
            winch.transform.localScale = Vector3.one * 0.88f;
            ValidationUtility.SetLayerRecursively(winch, LayerForeground);
            ApplyWinchMaterials(winch, bank, boxUv);

            var handsRoot = new GameObject("shared_eva_hands_root");
            handsRoot.transform.SetParent(root.transform, false);
            MountLeftHandOnWinch(winch, handsRoot.transform, out Vector3 gripCenter);

            // 5. Exterior debris rig, taut 4-leg bridle, suspended cargo crate, and hovering R-47 drone
            var rigPrefab = ValidationUtility.LoadPrefab("hull_breach_debris_rig");
            var debrisRig = ValidationUtility.InstantiateAsset(
                rigPrefab, root, "exterior_hull_breach_debris_rig", new Vector3(4.35f, 0.55f, 4.10f));
            debrisRig.transform.rotation = Quaternion.Euler(0f, -20f, 0f);
            debrisRig.transform.localScale = Vector3.one * 1.12f;
            ValidationUtility.SetLayerRecursively(debrisRig, LayerExteriorRig);
            ApplyGenericMetalAging(debrisRig, bank, boxUv, 0.56f);

            var cargoPrefab = ValidationUtility.LoadPrefab("cargo_canister");
            var cargo = MountCargoOnBridle(cargoPrefab, debrisRig.transform, bank, boxUv);

            var dronePrefab = ValidationUtility.LoadPrefab("recovery_drone");
            var drone = MountDroneOnShackle(
                dronePrefab,
                debrisRig.transform,
                root.transform,
                camera.transform,
                bank,
                boxUv,
                out Vector3 droneWorldCenter);

            // 6. Night Earth + golden city lights + emerald aurora curtains + horizon sunrise burst
            Vector3 earthPos = new Vector3(36f, -150f, 152f);
            float earthDiam = 326f;
            Vector3 sunBurstWorld = ComputeLimbPoint(earthPos, earthDiam * 0.5f, new Vector3(7.4f, 0.9f, 19.5f), 20.5f);
            BuildNightEarthAndAurora(root, earthPos, earthDiam, sunBurstWorld, camera);

            // 7. Lighting rig: 1 Directional shadow caster + 1 Spot shadow caster + non-shadow fills/practicals
            SetupLighting(root, sunBurstWorld, droneWorldCenter);

            // Log viewport projections for calibration
            LogViewport(camera, "deep_tunnel_vp", new Vector3(0f, 1.42f, 15.0f));
            LogViewport(camera, "gf731_band_left", new Vector3(-1.68f, 1.76f, 1.12f));
            LogViewport(camera, "gf731_band_right", new Vector3(-1.68f, 1.76f, 2.82f));
            LogViewport(camera, "winch_center", winch.transform.position);
            LogViewport(camera, "winch_grip", gripCenter);
            LogViewport(camera, "drone_center", droneWorldCenter);
            LogViewport(camera, "cargo_center", ValidationUtility.HierarchyBounds(cargo.transform, true).center);
            LogViewport(camera, "sunrise_burst", sunBurstWorld);

            // Render hero same-angle shot + 3 diagnostic views
            ReferenceShot.SetPose(camera, HeroEye, HeroTarget, HeroFov, HeroRoll);
            ValidationUtility.RenderPng(camera, Path.Combine(screenshotDir, "reference07_same_angle.png"), ShotWidth, ShotHeight);

            ReferenceShot.Diagnostic(
                camera, screenshotDir, "reference07_diag_winch_hand",
                winch.transform.position + new Vector3(0.32f, 0.24f, -0.46f),
                gripCenter + new Vector3(-0.04f, -0.05f, 0.02f),
                50f, ShotWidth, ShotHeight);

            ReferenceShot.Diagnostic(
                camera, screenshotDir, "reference07_diag_breach_rim",
                new Vector3(0.85f, 1.35f, 0.35f),
                new Vector3(1.10f, 1.95f, 3.60f),
                60f, ShotWidth, ShotHeight);

            Vector3 cargoCenter = ValidationUtility.HierarchyBounds(cargo.transform, true).center;
            Vector3 droneCargoMid = (droneWorldCenter + cargoCenter) * 0.5f;
            ReferenceShot.Diagnostic(
                camera, screenshotDir, "reference07_diag_drone_cargo",
                droneCargoMid + new Vector3(-1.45f, 0.22f, -3.55f),
                droneCargoMid + new Vector3(0.05f, 0.0f, 0.0f),
                50f, ShotWidth, ShotHeight);
        }

        private static void CreatePostVolume(GameObject root)
        {
            var profile = ReferenceLookdev.CreateProfile(
                root, "reference07", priority: 20f,
                exposure: 0.40f, contrast: 22f, saturation: 6f);
            ReferenceLookdev.AddBloom(profile, threshold: 1.12f, intensity: 0.26f, scatter: 0.46f);
            ReferenceLookdev.AddFilm(profile, vignetteIntensity: 0.16f, vignetteSmoothness: 0.52f,
                grainIntensity: 0.045f, centerY: 0.48f, grainResponse: 0.85f);
        }

        private static SurfaceBank BuildSurfaceBank()
        {
            return new SurfaceBank
            {
                HullArmor = ValidationProceduralAgingUtility.CreateHullArmorWeatheringSet(
                    "ref07 hull armor", 3701, 0.62f, 0.52f, 0.72f),
                DeckGrating = BuildPerforatedDeckGratingSet(512),
                BrushedAlb = ValidationMaterials.CreateBrushedMetalAlbedo(
                    512, new Color(0.76f, 0.78f, 0.79f), new Color(0.36f, 0.38f, 0.40f), 7121),
                BrushedNrm = ValidationMaterials.CreateBrushedNormal(512, 7121, 1.0f),
                RubberAlb = ValidationProceduralAgingUtility.CreateGrimeTexture("ref07 rubber grime", 8123, 0.24f),
                RubberNrm = ValidationMaterials.CreateWeatheredNormal(256, 8123, 1.1f),
                FoilNrm = BuildCrinkledFoilNormalMap(512, 9419),
            };
        }

        private static ValidationProceduralAgingUtility.ProceduralWeatheringSet BuildPerforatedDeckGratingSet(int size)
        {
            var alb = CreateRepeatTexture("ref07_deck_grate_alb", size, false);
            var mr = CreateRepeatTexture("ref07_deck_grate_mr", size, true);
            var nrm = CreateRepeatTexture("ref07_deck_grate_nrm", size, true);
            var ao = CreateRepeatTexture("ref07_deck_grate_ao", size, true);

            var albPx = new Color32[size * size];
            var mrPx = new Color32[size * size];
            var aoPx = new Color32[size * size];
            var heights = new float[size * size];

            const float cells = 12f;
            for (int y = 0; y < size; y++)
            {
                float v = y / (float)size;
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;
                    float gu = Mathf.Repeat(u * cells, 1f) - 0.5f;
                    float gv = Mathf.Repeat(v * cells, 1f) - 0.5f;
                    float dist = Mathf.Sqrt(gu * gu + gv * gv);
                    float hole = 1f - SmoothRange(0.24f, 0.31f, dist);
                    float rimBevel = (1f - SmoothRange(0.29f, 0.36f, dist)) * SmoothRange(0.24f, 0.30f, dist);

                    float edgeU = Mathf.Min(u, 1f - u);
                    float edgeV = Mathf.Min(v, 1f - v);
                    float ribFrame = 1f - SmoothRange(0.025f, 0.048f, Mathf.Min(edgeU, edgeV));

                    float grime = Fbm01(u, v, 4421);
                    float scuff = SmoothRange(0.62f, 0.90f, TileableNoise(u * 26f, v * 6f, 26, 6, 4423));
                    float rust = SmoothRange(0.64f, 0.88f, FbmLow01(u + 0.2f, v + 0.1f, 4441)) * (1f - hole);

                    Color metalBase = Color.Lerp(new Color(0.20f, 0.21f, 0.22f), new Color(0.36f, 0.37f, 0.36f), scuff * 0.65f + (1f - grime) * 0.35f);
                    metalBase = Color.Lerp(metalBase, new Color(0.32f, 0.19f, 0.09f), rust * 0.45f);
                    metalBase = Color.Lerp(metalBase, new Color(0.46f, 0.48f, 0.47f), rimBevel * 0.45f);
                    Color finalCol = Color.Lerp(metalBase, new Color(0.015f, 0.018f, 0.020f), hole * (1f - ribFrame));

                    int idx = y * size + x;
                    albPx[idx] = finalCol;
                    float rough = Mathf.Lerp(0.48f, 0.88f, Mathf.Clamp01(grime * 0.55f + hole * 0.9f + rust * 0.35f));
                    float metal = Mathf.Lerp(0.82f, 0.08f, Mathf.Clamp01(hole + rust * 0.6f));
                    mrPx[idx] = new Color32(255, ToByte(rough), ToByte(metal), 255);
                    byte aoVal = ToByte(Mathf.Lerp(1f - grime * 0.22f, 0.12f, hole * (1f - ribFrame)));
                    aoPx[idx] = new Color32(aoVal, aoVal, aoVal, 255);
                    heights[idx] = Mathf.Lerp(0.42f + rimBevel * 0.22f + ribFrame * 0.18f, 0.0f, hole * (1f - ribFrame));
                }
            }

            alb.SetPixels32(albPx); alb.Apply(true, false);
            mr.SetPixels32(mrPx); mr.Apply(true, false);
            ao.SetPixels32(aoPx); ao.Apply(true, false);
            ValidationSurface.BakeNormalMap(nrm, heights, 3.2f);
            return new ValidationProceduralAgingUtility.ProceduralWeatheringSet
            {
                Albedo = alb,
                MetallicRoughness = mr,
                Normal = nrm,
                Occlusion = ao
            };
        }

        private static Texture2D BuildCrinkledFoilNormalMap(int size, int seed)
        {
            var tex = CreateRepeatTexture("ref07_crinkled_foil_nrm", size, true);
            var h = new float[size * size];
            for (int y = 0; y < size; y++)
            {
                float v = y / (float)size;
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;
                    float ridge1 = Mathf.Abs(TileableNoise(u * 10f, v * 10f, 10, 10, seed) - 0.5f) * 2f;
                    float ridge2 = Mathf.Abs(TileableNoise(u * 22f + 0.3f, v * 18f, 22, 18, seed + 17) - 0.5f) * 2f;
                    float ridge3 = Mathf.Abs(TileableNoise(u * 44f, v * 44f + 0.2f, 44, 44, seed + 41) - 0.5f) * 2f;
                    h[y * size + x] = ridge1 * 0.52f + ridge2 * 0.32f + ridge3 * 0.16f;
                }
            }
            ValidationSurface.BakeNormalMap(tex, h, 4.6f);
            return tex;
        }

        private static bool HasValidUv0(Mesh mesh)
        {
            if (mesh == null) return false;
            var uv = mesh.uv;
            if (uv == null || uv.Length != mesh.vertexCount) return false;
            for (int i = 0; i < uv.Length; i++)
                if (uv[i].sqrMagnitude > 1e-8f) return true;
            return false;
        }

        private static void ApplyCorridorMaterials(GameObject corridor, SurfaceBank bank, BoxProjection boxUv)
        {
            var cache = new Dictionary<(Material src, string bucket), Material>();
            int authoredKept = 0;
            int boxApplied = 0;

            foreach (var r in corridor.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (!r.enabled) continue;
                string path = ValidationUtility.TransformPath(r.transform).ToLowerInvariant();
                if (path.Contains("gf731_ochre_band_panel")) continue;

                var filter = r.GetComponent<MeshFilter>();
                bool hasUv = HasValidUv0(filter != null ? filter.sharedMesh : null);
                var srcMats = r.sharedMaterials;
                var dstMats = new Material[srcMats.Length];
                bool anyChanged = false;
                bool isDeck = false;

                for (int i = 0; i < srcMats.Length; i++)
                {
                    Material src = srcMats[i];
                    dstMats[i] = src;
                    if (src == null) continue;
                    string mn = src.name.ToLowerInvariant();

                    if (mn.Contains("emissive") || ValidationSurface.IsEmissiveMaterial(src, 0.05f))
                    {
                        var key = (src, "em");
                        if (!cache.TryGetValue(key, out Material em))
                        {
                            em = new Material(src);
                            ValidationSurface.ScaleEmissive(em, mn.Contains("overhead") ? 1.45f : 1.35f);
                            cache[key] = em;
                        }
                        dstMats[i] = em;
                        anyChanged = true;
                        continue;
                    }

                    string bucket = mn.Contains("deck_grating") ? "deck"
                        : mn.Contains("chevron") ? "chevron"
                        : mn.Contains("honeycomb") ? "hc"
                        : mn.Contains("rubber") || mn.Contains("strap") ? "matte"
                        : mn.Contains("panel") || mn.Contains("liner") ? "hull"
                        : mn.Contains("fracture") ? "fracture"
                        : mn.Contains("scorch") ? "scorch"
                        : "steel";
                    if (bucket == "deck") isDeck = true;

                    var k = (src, bucket);
                    if (!cache.TryGetValue(k, out Material copy))
                    {
                        copy = BuildCorridorVariant(src, bucket, bank);
                        cache[k] = copy;
                    }
                    dstMats[i] = copy;
                    anyChanged = true;
                }

                if (anyChanged) r.sharedMaterials = dstMats;
                if (isDeck)
                {
                    BoxProjection.ApplyWorld(r, 0.58f);
                    boxApplied++;
                }
                else if (hasUv)
                {
                    authoredKept++;
                }
                else if (filter != null && filter.sharedMesh != null)
                {
                    boxUv.ApplyLocal(r, 0.62f);
                    boxApplied++;
                }
            }
            Debug.Log($"Reference07 corridor materials: authoredUvKept={authoredKept} boxUv={boxApplied} variants={cache.Count}");
        }

        private static Material BuildCorridorVariant(Material src, string bucket, SurfaceBank bank)
        {
            var m = new Material(src);
            Color baseCol = ValidationSurface.ReadBaseColor(m, Color.white);
            Vector2 sc = Vector2.one;
            Vector2 off = Vector2.zero;
            Vector4 st = new Vector4(1f, 1f, 0f, 0f);
            m.EnableKeyword("_TEXTURE_TRANSFORM");

            switch (bucket)
            {
                case "deck":
                    ValidationSurface.SetBaseColor(m, new Color(0.82f, 0.84f, 0.86f, 1f));
                    ValidationSurface.SetMetallic(m, 0.72f);
                    ValidationSurface.SetSmoothness(m, 0.42f);
                    ValidationSurface.BindGltfTexture(m, "baseColorTexture", bank.DeckGrating.Albedo, sc, off, st);
                    ValidationSurface.BindGltfTexture(m, "metallicRoughnessTexture", bank.DeckGrating.MetallicRoughness, sc, off, st);
                    ValidationSurface.BindGltfTexture(m, "normalTexture", bank.DeckGrating.Normal, sc, off, st);
                    ValidationSurface.SetFloatIfPresent(m, "normalTexture_scale", 1.15f);
                    if (m.HasProperty("occlusionTexture"))
                    {
                        ValidationSurface.BindGltfTexture(m, "occlusionTexture", bank.DeckGrating.Occlusion, sc, off, st);
                        ValidationSurface.SetFloatIfPresent(m, "occlusionTexture_strength", 0.85f);
                        m.EnableKeyword("_OCCLUSION");
                    }
                    break;
                case "hull":
                    ValidationSurface.SetBaseColor(m, baseCol * 0.92f);
                    ValidationSurface.SetMetallic(m, 0.24f);
                    ValidationSurface.SetSmoothness(m, 0.30f);
                    ValidationSurface.BindGltfTexture(m, "baseColorTexture", bank.HullArmor.Albedo, sc, off, st);
                    ValidationSurface.BindGltfTexture(m, "metallicRoughnessTexture", bank.HullArmor.MetallicRoughness, sc, off, st);
                    ValidationSurface.BindGltfTexture(m, "normalTexture", bank.HullArmor.Normal, sc, off, st);
                    ValidationSurface.SetFloatIfPresent(m, "normalTexture_scale", 0.85f);
                    if (m.HasProperty("occlusionTexture"))
                    {
                        ValidationSurface.BindGltfTexture(m, "occlusionTexture", bank.HullArmor.Occlusion, sc, off, st);
                        ValidationSurface.SetFloatIfPresent(m, "occlusionTexture_strength", 0.65f);
                        m.EnableKeyword("_OCCLUSION");
                    }
                    break;
                case "hc":
                case "fracture":
                    ValidationSurface.SetBaseColor(m, bucket == "hc" ? new Color(0.68f, 0.70f, 0.66f) : new Color(0.72f, 0.74f, 0.72f));
                    ValidationSurface.SetMetallic(m, 0.90f);
                    ValidationSurface.SetSmoothness(m, 0.62f);
                    ValidationSurface.BindGltfTexture(m, "baseColorTexture", bank.BrushedAlb, sc, off, st);
                    ValidationSurface.BindGltfTexture(m, "normalTexture", bank.BrushedNrm, sc, off, st);
                    ValidationSurface.SetFloatIfPresent(m, "normalTexture_scale", 0.65f);
                    break;
                case "scorch":
                    ValidationSurface.SetBaseColor(m, new Color(0.06f, 0.045f, 0.035f, 1f));
                    ValidationSurface.SetMetallic(m, 0.36f);
                    ValidationSurface.SetSmoothness(m, 0.16f);
                    ValidationSurface.BindGltfTexture(m, "normalTexture", bank.RubberNrm, sc, off, st);
                    break;
                case "matte":
                    ValidationSurface.SetMetallic(m, 0.04f);
                    ValidationSurface.SetSmoothness(m, 0.18f);
                    ValidationSurface.BindGltfTexture(m, "baseColorTexture", bank.RubberAlb, sc, off, st);
                    ValidationSurface.BindGltfTexture(m, "normalTexture", bank.RubberNrm, sc, off, st);
                    break;
                case "chevron":
                    ValidationSurface.SetBaseColor(m, new Color(0.92f, 0.90f, 0.85f, 1f));
                    ValidationSurface.SetMetallic(m, 0.08f);
                    ValidationSurface.SetSmoothness(m, 0.28f);
                    break;
                default:
                    bool isRib = src.name.IndexOf("rib", StringComparison.OrdinalIgnoreCase) >= 0;
                    ValidationSurface.SetBaseColor(m, isRib ? new Color(0.24f, 0.26f, 0.27f, 1f) : baseCol * 0.96f);
                    ValidationSurface.SetMetallic(m, Mathf.Clamp(ValidationSurface.ReadMetallic(m, 0.72f), 0.55f, 0.82f));
                    ValidationSurface.SetSmoothness(m, isRib ? 0.40f : 0.36f);
                    ValidationSurface.BindGltfTexture(m, "baseColorTexture", bank.BrushedAlb, sc, off, st);
                    ValidationSurface.BindGltfTexture(m, "normalTexture", bank.BrushedNrm, sc, off, st);
                    ValidationSurface.SetFloatIfPresent(m, "normalTexture_scale", 0.60f);
                    break;
            }
            return m;
        }

        private static void ApplyCurvedGf731BandStencil(GameObject corridor, SurfaceBank bank)
        {
            var bandTransform = ValidationUtility.FindExactTransform(corridor.transform, "gf731_ochre_band_panel");
            if (bandTransform == null)
            {
                Debug.LogWarning("Reference07: gf731_ochre_band_panel not found.");
                return;
            }
            var mr = bandTransform.GetComponent<MeshRenderer>();
            var mf = bandTransform.GetComponent<MeshFilter>();
            if (mr == null || mf == null || mf.sharedMesh == null) return;

            // Project unclamped cylindrical UVs along world Z so TextureWrapMode.Clamp holds
            // Z < 1.56 solid ochre and centers "△ GF-731 △" cleanly in the unobstructed bay (1.56..2.84 m).
            var mesh = UnityEngine.Object.Instantiate(mf.sharedMesh);
            mesh.name = "gf731_curved_band_stencil_mesh";
            var verts = mesh.vertices;
            float minA = float.PositiveInfinity, maxA = float.NegativeInfinity;
            for (int i = 0; i < verts.Length; i++)
            {
                Vector3 wp = bandTransform.TransformPoint(verts[i]);
                float ang = Mathf.Atan2(wp.y - 1.42f, -wp.x);
                if (ang < minA) minA = ang;
                if (ang > maxA) maxA = ang;
            }
            var uvs = new Vector2[verts.Length];
            for (int i = 0; i < verts.Length; i++)
            {
                Vector3 wp = bandTransform.TransformPoint(verts[i]);
                float ang = Mathf.Atan2(wp.y - 1.42f, -wp.x);
                uvs[i] = new Vector2(
                    (wp.z - 1.56f) / (2.84f - 1.56f),
                    (ang - minA) / Mathf.Max(maxA - minA, 1e-4f));
            }
            mesh.uv = uvs;
            mesh.RecalculateTangents();
            mf.sharedMesh = mesh;

            var bandSet = BuildCorridorGf731BandSet(1024, 512, 7319);
            var src = mr.sharedMaterial;
            var mat = new Material(src) { name = "corridor_gf731_band_weathered" };
            ValidationSurface.SetBaseColor(mat, Color.white);
            ValidationSurface.SetMetallic(mat, 0.14f);
            ValidationSurface.SetSmoothness(mat, 0.30f);
            mat.EnableKeyword("_TEXTURE_TRANSFORM");
            Vector4 st = new Vector4(1f, 1f, 0f, 0f);
            ValidationSurface.BindGltfTexture(mat, "baseColorTexture", bandSet.Albedo, Vector2.one, Vector2.zero, st);
            ValidationSurface.BindGltfTexture(mat, "metallicRoughnessTexture", bandSet.MetallicRoughness, Vector2.one, Vector2.zero, st);
            ValidationSurface.BindGltfTexture(mat, "normalTexture", bandSet.Normal, Vector2.one, Vector2.zero, st);
            ValidationSurface.SetFloatIfPresent(mat, "normalTexture_scale", 0.72f);
            if (mat.HasProperty("occlusionTexture"))
            {
                ValidationSurface.BindGltfTexture(mat, "occlusionTexture", bandSet.Occlusion, Vector2.one, Vector2.zero, st);
                ValidationSurface.SetFloatIfPresent(mat, "occlusionTexture_strength", 0.65f);
                mat.EnableKeyword("_OCCLUSION");
            }
            mr.sharedMaterial = mat;
            _ = bank;
        }

        private static ValidationProceduralAgingUtility.ProceduralWeatheringSet BuildCorridorGf731BandSet(int width, int height, int seed)
        {
            var albedo = new Texture2D(width, height, TextureFormat.RGBA32, true, false) { name = "ref07_gf731_band_alb", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, anisoLevel = 8 };
            var mr = new Texture2D(width, height, TextureFormat.RGBA32, true, true) { name = "ref07_gf731_band_mr", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, anisoLevel = 8 };
            var normal = new Texture2D(width, height, TextureFormat.RGBA32, true, true) { name = "ref07_gf731_band_nrm", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, anisoLevel = 8 };
            var ao = new Texture2D(width, height, TextureFormat.RGBA32, true, true) { name = "ref07_gf731_band_ao", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, anisoLevel = 8 };

            var albPx = new Color32[width * height];
            var mrPx = new Color32[width * height];
            var aoPx = new Color32[width * height];
            var heights = new float[width * height];

            for (int y = 0; y < height; y++)
            {
                float v = y / (float)height;
                for (int x = 0; x < width; x++)
                {
                    float u = x / (float)width;
                    float r = 0.80f, g = 0.78f, b = 0.72f;
                    bool inBand = v >= 0.14f && v <= 0.86f;
                    bool inPin = (v >= 0.14f && v <= 0.17f) || (v >= 0.83f && v <= 0.86f);
                    if (inBand) { r = 0.84f; g = 0.56f; b = 0.13f; }
                    if (inPin) { r = 0.12f; g = 0.11f; b = 0.10f; }

                    // Clean symmetrical "△ GF-731 △" stencil — zero overlapping service bars.
                    float ink = SampleSymmetricalGf731Mask(u, v);
                    if (ink > 0.001f)
                    {
                        r = Mathf.Lerp(r, 0.085f, ink);
                        g = Mathf.Lerp(g, 0.082f, ink);
                        b = Mathf.Lerp(b, 0.080f, ink);
                    }

                    // Keep horizontal border seams only so no vertical groove crosses any letter.
                    float seamV = Mathf.Min(Mathf.Abs(v - 0.14f), Mathf.Abs(v - 0.86f));
                    float seamDist = seamV;
                    float seamGroove = 1f - SmoothRange(0.0014f, 0.0038f, seamDist);
                    float seamHalo = 1f - SmoothRange(0.002f, 0.024f, seamDist);

                    float wu = u + (Fbm01(u, v, seed + 101) - 0.5f) * 0.06f;
                    float wv = v + (Fbm01(u, v, seed + 149) - 0.5f) * 0.06f;
                    float macro = SmoothRange(0.42f, 0.76f, FbmLow01(wu, wv, seed) * 0.65f + Fbm01(wu, wv, seed + 13) * 0.35f);
                    float streak = SmoothRange(0.54f, 0.80f, TileableNoise(wu * 30f, wv * 4f, 30, 4, seed + 31)) * (0.4f + 0.6f * (1f - v));
                    float chip = SmoothRange(0.58f, 0.82f, TileableNoise(wu * 42f, wv * 20f, 42, 20, seed + 83) * (seamHalo * 0.9f + macro * 0.35f + ink * 0.30f));

                    float soot = Mathf.Clamp01((macro * 0.42f + streak * 0.68f + seamHalo * 0.30f) * 0.60f);
                    float rust = Mathf.Clamp01((streak * 0.82f + seamHalo * 0.42f) * Mathf.Lerp(0.30f, 1.0f, macro) * 0.52f);

                    r = Mathf.Lerp(r, 0.20f, soot * 0.76f);
                    g = Mathf.Lerp(g, 0.19f, soot * 0.76f);
                    b = Mathf.Lerp(b, 0.18f, soot * 0.76f);
                    r = Mathf.Lerp(r, 0.46f, rust * 0.65f);
                    g = Mathf.Lerp(g, 0.23f, rust * 0.65f);
                    b = Mathf.Lerp(b, 0.10f, rust * 0.65f);
                    r = Mathf.Lerp(r, 0.12f, seamGroove * 0.70f);
                    g = Mathf.Lerp(g, 0.12f, seamGroove * 0.70f);
                    b = Mathf.Lerp(b, 0.12f, seamGroove * 0.70f);
                    r = Mathf.Lerp(r, 0.48f, chip * 0.70f);
                    g = Mathf.Lerp(g, 0.49f, chip * 0.70f);
                    b = Mathf.Lerp(b, 0.50f, chip * 0.70f);

                    int idx = y * width + x;
                    albPx[idx] = new Color32(ToByte(Mathf.Clamp01(r)), ToByte(Mathf.Clamp01(g)), ToByte(Mathf.Clamp01(b)), 255);
                    float rough = Mathf.Lerp(0.68f, 0.92f, Mathf.Clamp01(soot + rust));
                    rough = Mathf.Lerp(rough, 0.36f, chip);
                    float metal = Mathf.Lerp(0.08f, 0.84f, chip);
                    mrPx[idx] = new Color32(255, ToByte(rough), ToByte(metal), 255);
                    byte aoB = ToByte(Mathf.Clamp01(1f - seamGroove * 0.45f - soot * 0.16f));
                    aoPx[idx] = new Color32(aoB, aoB, aoB, 255);
                    heights[idx] = -seamGroove * 0.55f - chip * 0.18f;
                }
            }

            albedo.SetPixels32(albPx); albedo.Apply(true, false);
            mr.SetPixels32(mrPx); mr.Apply(true, false);
            ao.SetPixels32(aoPx); ao.Apply(true, false);
            ValidationSurface.BakeNormalMap(normal, heights, 1.8f);
            return new ValidationProceduralAgingUtility.ProceduralWeatheringSet
            {
                Albedo = albedo, MetallicRoughness = mr, Normal = normal, Occlusion = ao
            };
        }

        private static float SampleSymmetricalGf731Mask(float u, float v)
        {
            float m = 0f;
            m = Mathf.Max(m, SampleHazardTriangle(u, v, 0.125f, 0.060f, 0.27f, 0.73f));
            m = Mathf.Max(m, SampleHazardTriangle(u, v, 0.875f, 0.060f, 0.27f, 0.73f));

            const float y0 = 0.28f, y1 = 0.72f, ym = 0.50f, su = 0.016f, sv = 0.064f;
            // G
            if (InRect(u, v, 0.23f, 0.23f + su, y0, y1) || InRect(u, v, 0.23f, 0.32f, y1 - sv, y1) ||
                InRect(u, v, 0.23f, 0.32f, y0, y0 + sv) || InRect(u, v, 0.32f - su, 0.32f, y0, ym + sv * 0.2f) ||
                InRect(u, v, 0.275f, 0.32f, ym - sv * 0.4f, ym + sv * 0.5f)) m = 1f;
            // F
            if (InRect(u, v, 0.345f, 0.345f + su, y0, y1) || InRect(u, v, 0.345f, 0.43f, y1 - sv, y1) ||
                InRect(u, v, 0.345f, 0.415f, ym - sv * 0.5f, ym + sv * 0.5f)) m = 1f;
            // -
            if (InRect(u, v, 0.45f, 0.50f, ym - sv * 0.55f, ym + sv * 0.55f)) m = 1f;
            // 7
            if (InRect(u, v, 0.52f, 0.605f, y1 - sv, y1)) m = 1f;
            float d7 = SegDist(u, v, 0.538f, y0 + sv * 0.2f, 0.598f, y1 - sv * 0.4f, 2.0f);
            m = Mathf.Max(m, 1f - SmoothRange(0.015f, 0.019f, d7));
            // 3
            if (InRect(u, v, 0.63f, 0.715f, y1 - sv, y1) || InRect(u, v, 0.642f, 0.715f, ym - sv * 0.5f, ym + sv * 0.5f) ||
                InRect(u, v, 0.63f, 0.715f, y0, y0 + sv) || InRect(u, v, 0.715f - su, 0.715f, y0, y1)) m = 1f;
            // 1
            float cx1 = 0.768f;
            if (InRect(u, v, cx1 - su * 0.55f, cx1 + su * 0.55f, y0, y1) ||
                InRect(u, v, 0.740f, cx1, y1 - sv * 1.35f, y1 - sv * 0.25f) ||
                InRect(u, v, 0.740f, 0.796f, y0, y0 + sv * 0.85f)) m = 1f;
            return Mathf.Clamp01(m);
        }

        private static float SampleHazardTriangle(float u, float v, float cx, float halfW, float bot, float top)
        {
            float d = Mathf.Min(
                SegDist(u, v, cx - halfW, bot, cx + halfW, bot, 2.0f),
                Mathf.Min(
                    SegDist(u, v, cx - halfW, bot, cx, top, 2.0f),
                    SegDist(u, v, cx + halfW, bot, cx, top, 2.0f)));
            float m = 1f - SmoothRange(0.010f, 0.014f, d);
            if (InRect(u, v, cx - 0.007f, cx + 0.007f, 0.43f, 0.59f)) m = 1f;
            if (InRect(u, v, cx - 0.008f, cx + 0.008f, 0.32f, 0.38f)) m = 1f;
            return m;
        }

        private static bool InRect(float u, float v, float u0, float u1, float v0, float v1)
            => u >= u0 && u <= u1 && v >= v0 && v <= v1;

        private static float SegDist(float u, float v, float ax, float ay, float bx, float by, float xAspect)
        {
            float px = u * xAspect, x0 = ax * xAspect, x1 = bx * xAspect;
            float vx = x1 - x0, vy = by - ay;
            float t = Mathf.Clamp01(((px - x0) * vx + (v - ay) * vy) / Mathf.Max(vx * vx + vy * vy, 1e-6f));
            float dx = px - (x0 + vx * t), dy = v - (ay + vy * t);
            return Mathf.Sqrt(dx * dx + dy * dy);
        }

        private static void FilterBreachKitRenderers(GameObject root, bool keepPetals, bool keepHoneycomb, bool keepAnchors)
        {
            foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                string path = ValidationUtility.TransformPath(r.transform).ToLowerInvariant();
                if (path.Contains("context_bulkhead") || path.Contains("/deck/") || path.Contains("loose_fragments") || path.Contains("/trim/"))
                {
                    r.enabled = false;
                    continue;
                }
                bool keep = (keepPetals && (path.Contains("skin_petals") || path.Contains("scorched_edges")))
                         || (keepHoneycomb && path.Contains("sandwich_core"))
                         || (keepAnchors && (path.Contains("service_anchors") || path.Contains("reinforcement") || path.Contains("insulation_anchors")));
                r.enabled = keep;
            }
        }

        private static void HideContextBulkheadAndDeck(GameObject root)
        {
            foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                string path = ValidationUtility.TransformPath(r.transform).ToLowerInvariant();
                if (path.Contains("context_bulkhead") || path.Contains("deck_context") || path.Contains("fasteners"))
                    r.enabled = false;
            }
        }

        private static void ApplyGenericMetalAging(GameObject root, SurfaceBank bank, BoxProjection boxUv, float uvScale)
        {
            var cache = new Dictionary<Material, Material>();
            foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (!r.enabled) continue;
                var filter = r.GetComponent<MeshFilter>();
                bool hasUv = HasValidUv0(filter != null ? filter.sharedMesh : null);
                var srcMats = r.sharedMaterials;
                var dstMats = new Material[srcMats.Length];
                for (int i = 0; i < srcMats.Length; i++)
                {
                    Material src = srcMats[i];
                    if (src == null) continue;
                    string mn = src.name.ToLowerInvariant();
                    if (ValidationSurface.IsEmissiveMaterial(src, 0.05f))
                    {
                        dstMats[i] = src;
                        continue;
                    }
                    if (!cache.TryGetValue(src, out Material copy))
                    {
                        copy = new Material(src);
                        copy.EnableKeyword("_TEXTURE_TRANSFORM");
                        Vector4 st = new Vector4(1f, 1f, 0f, 0f);
                        if (mn.Contains("scorch"))
                        {
                            ValidationSurface.SetBaseColor(copy, new Color(0.05f, 0.04f, 0.03f));
                            ValidationSurface.SetMetallic(copy, 0.35f);
                            ValidationSurface.SetSmoothness(copy, 0.14f);
                        }
                        else if (mn.Contains("ivory") || mn.Contains("liner") || mn.Contains("skin"))
                        {
                            ValidationSurface.SetBaseColor(copy, ValidationSurface.ReadBaseColor(copy, Color.white) * 0.92f);
                            ValidationSurface.BindGltfTexture(copy, "baseColorTexture", bank.HullArmor.Albedo, Vector2.one, Vector2.zero, st);
                            ValidationSurface.BindGltfTexture(copy, "normalTexture", bank.HullArmor.Normal, Vector2.one, Vector2.zero, st);
                            ValidationSurface.SetFloatIfPresent(copy, "normalTexture_scale", 0.72f);
                        }
                        else
                        {
                            ValidationSurface.BindGltfTexture(copy, "baseColorTexture", bank.BrushedAlb, Vector2.one, Vector2.zero, st);
                            ValidationSurface.BindGltfTexture(copy, "normalTexture", bank.BrushedNrm, Vector2.one, Vector2.zero, st);
                            ValidationSurface.SetFloatIfPresent(copy, "normalTexture_scale", 0.55f);
                        }
                        cache[src] = copy;
                    }
                    dstMats[i] = copy;
                }
                r.sharedMaterials = dstMats;
                if (!hasUv && filter != null && filter.sharedMesh != null)
                    boxUv.ApplyLocal(r, uvScale);
            }
        }

        private static void BuildGoldMliFlaps(Transform parent, Texture2D foilNrm)
        {
            var group = new GameObject("gold_mli_foil_flaps");
            group.transform.SetParent(parent, false);
            group.layer = LayerCorridor;

            var foilMat = ValidationUtility.MakeMaterial("crinkled_gold_mli_mat", new Color(1.0f, 0.76f, 0.20f, 1f), 0.94f, 0.84f);
            ValidationSurface.SetNormalMap(foilMat, foilNrm, 2.15f);
            foilMat.SetFloat("_Cull", 0f);

            var specs = new (Vector3 pos, Vector3 euler, Vector2 size, int seed)[]
            {
                (new Vector3(0.45f, 2.52f, 2.85f), new Vector3(32f, -38f, 18f), new Vector2(0.56f, 0.42f), 101),
                (new Vector3(0.76f, 2.66f, 2.38f), new Vector3(48f, -18f, -24f), new Vector2(0.62f, 0.48f), 102),
                (new Vector3(1.18f, 2.28f, 4.15f), new Vector3(24f, -72f, 34f), new Vector2(0.72f, 0.52f), 103),
                (new Vector3(1.52f, 1.56f, 4.65f), new Vector3(-18f, -88f, 14f), new Vector2(0.60f, 0.44f), 104),
                (new Vector3(1.36f, 0.52f, 4.42f), new Vector3(-32f, -96f, -18f), new Vector2(0.54f, 0.42f), 105),
                (new Vector3(1.16f, 0.16f, 3.25f), new Vector3(-56f, -110f, 22f), new Vector2(0.56f, 0.40f), 106),
                (new Vector3(1.48f, 0.18f, 1.78f), new Vector3(-42f, -124f, 16f), new Vector2(0.72f, 0.52f), 107),
                (new Vector3(1.78f, 0.24f, 1.15f), new Vector3(-28f, -118f, -24f), new Vector2(0.64f, 0.48f), 108),
                (new Vector3(0.28f, 2.86f, 1.92f), new Vector3(68f, -22f, 12f), new Vector2(0.48f, 0.38f), 109),
                (new Vector3(2.08f, 0.14f, 2.15f), new Vector3(-34f, -112f, 20f), new Vector2(0.58f, 0.44f), 110),
            };

            for (int i = 0; i < specs.Length; i++)
            {
                var (pos, euler, size, seed) = specs[i];
                var go = new GameObject("mli_flap_" + i);
                go.transform.SetParent(group.transform, false);
                go.transform.position = pos;
                go.transform.rotation = Quaternion.Euler(euler);
                go.layer = LayerCorridor;
                go.AddComponent<MeshFilter>().sharedMesh = CreateCrinkledFoilMesh(size.x, size.y, 14, 10, seed);
                var mr = go.AddComponent<MeshRenderer>();
                mr.sharedMaterial = foilMat;
                mr.shadowCastingMode = ShadowCastingMode.On;
                mr.receiveShadows = true;
            }
        }

        private static Mesh CreateCrinkledFoilMesh(float width, float height, int segX, int segY, int seed)
        {
            var verts = new Vector3[(segX + 1) * (segY + 1)];
            var uvs = new Vector2[verts.Length];
            var tris = new List<int>();
            for (int y = 0; y <= segY; y++)
            {
                float vf = y / (float)segY;
                for (int x = 0; x <= segX; x++)
                {
                    float uf = x / (float)segX;
                    // Tear jagged edges organically and curl corners out from the hull seam
                    float tear = (vf > 0.35f ? 0.16f * (LatticeHash(x, y, seed) - 0.5f) : 0f);
                    float px = (uf - 0.5f) * width * (1f + tear * 1.4f);
                    float py = (vf - 0.5f) * height + tear * height * 0.65f;
                    float crinkle = (Fbm01(uf * 2.5f, vf * 2.5f, seed + 19) - 0.5f) * 0.085f
                                  + (LatticeHash(x, y, seed + 73) - 0.5f) * 0.028f;
                    float curl = (uf - 0.5f) * (uf - 0.5f) * 0.16f + vf * vf * 0.11f;
                    int idx = y * (segX + 1) + x;
                    verts[idx] = new Vector3(px, py, crinkle + curl);
                    uvs[idx] = new Vector2(uf * 1.6f, vf * 1.6f);
                }
            }
            for (int y = 0; y < segY; y++)
            for (int x = 0; x < segX; x++)
            {
                int a = y * (segX + 1) + x, b = a + 1, c = a + segX + 1, d = c + 1;
                tris.Add(a); tris.Add(c); tris.Add(b);
                tris.Add(b); tris.Add(c); tris.Add(d);
            }
            var mesh = new Mesh { name = "mli_foil_" + seed };
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            return mesh;
        }

        private static void ApplyWinchMaterials(GameObject winch, SurfaceBank bank, BoxProjection boxUv)
        {
            var winchPaintAlb = ValidationMaterials.CreateWeatheredPaintAlbedo(
                512, new Color(0.90f, 0.58f, 0.10f), new Color(0.28f, 0.22f, 0.14f), 7071, 0.42f);
            var winchPaintNrm = ValidationMaterials.CreateWeatheredNormal(512, 7071, 0.65f);
            var cache = new Dictionary<Material, Material>();
            foreach (var r in winch.GetComponentsInChildren<MeshRenderer>(true))
            {
                var srcMats = r.sharedMaterials;
                var dstMats = new Material[srcMats.Length];
                for (int i = 0; i < srcMats.Length; i++)
                {
                    Material src = srcMats[i];
                    if (src == null) continue;
                    string mn = src.name.ToLowerInvariant();
                    if (mn.Contains("status") || ValidationSurface.IsEmissiveMaterial(src, 0.05f))
                    {
                        if (!cache.TryGetValue(src, out Material em))
                        {
                            em = new Material(src);
                            ValidationSurface.ScaleEmissive(em, 1.15f);
                            cache[src] = em;
                        }
                        dstMats[i] = em;
                        continue;
                    }
                    if (!cache.TryGetValue(src, out Material copy))
                    {
                        copy = new Material(src);
                        copy.EnableKeyword("_TEXTURE_TRANSFORM");
                        Vector4 st = new Vector4(2f, 2f, 0f, 0f);
                        if (mn.Contains("yellow"))
                        {
                            ValidationSurface.SetBaseColor(copy, Color.white);
                            ValidationSurface.SetMetallic(copy, 0.24f);
                            ValidationSurface.SetSmoothness(copy, 0.32f);
                            ValidationSurface.BindGltfTexture(copy, "baseColorTexture", winchPaintAlb, new Vector2(1.5f, 1.5f), Vector2.zero, new Vector4(1.5f, 1.5f, 0f, 0f));
                            ValidationSurface.BindGltfTexture(copy, "normalTexture", winchPaintNrm, new Vector2(1.5f, 1.5f), Vector2.zero, new Vector4(1.5f, 1.5f, 0f, 0f));
                        }
                        else if (mn.Contains("rubber") || mn.Contains("cable") || mn.Contains("marker"))
                        {
                            ValidationSurface.BindGltfTexture(copy, "baseColorTexture", bank.RubberAlb, new Vector2(3f, 3f), Vector2.zero, new Vector4(3f, 3f, 0f, 0f));
                            ValidationSurface.BindGltfTexture(copy, "normalTexture", bank.RubberNrm, new Vector2(3f, 3f), Vector2.zero, new Vector4(3f, 3f, 0f, 0f));
                        }
                        else
                        {
                            ValidationSurface.BindGltfTexture(copy, "baseColorTexture", bank.BrushedAlb, new Vector2(2f, 2f), Vector2.zero, st);
                            ValidationSurface.BindGltfTexture(copy, "normalTexture", bank.BrushedNrm, new Vector2(2f, 2f), Vector2.zero, st);
                        }
                        cache[src] = copy;
                    }
                    dstMats[i] = copy;
                }
                r.sharedMaterials = dstMats;
                boxUv.ApplyLocal(r, 2.2f);
            }
        }

        private static void MountLeftHandOnWinch(GameObject winch, Transform handsRoot, out Vector3 gripCenter)
        {
            var gripTf = ValidationUtility.FindExactTransform(winch.transform, "carry_handle_grip");
            if (gripTf == null)
                throw new InvalidDataException("Missing carry_handle_grip inside eva_tether_winch.");

            var gripRenderer = gripTf.GetComponent<MeshRenderer>();
            gripCenter = gripRenderer != null ? gripRenderer.bounds.center : gripTf.position;

            // Shared hand local +X follows the horizontal handle bar; +Y is dorsal facing camera-up,
            // +Z points from wrist (lower-left offscreen) toward fingertips wrapping over the bar.
            Vector3 barAxis = winch.transform.right.normalized;
            Vector3 desiredForward = Vector3.ProjectOnPlane(new Vector3(0.76f, 0.28f, 0.58f), barAxis).normalized;
            Vector3 dorsalUp = Vector3.Cross(desiredForward, barAxis).normalized;
            if (dorsalUp.y < 0f) dorsalUp = -dorsalUp;
            Quaternion handRot = Quaternion.LookRotation(desiredForward, dorsalUp);

            var hand = new SharedEvaHands().AtGrip(EvaHand.Left, handsRoot, gripCenter, handRot);
            ValidationUtility.SetLayerRecursively(hand, LayerForeground);
            Debug.Log("Reference07 mounted EVA left hand at winch grip=" + ValidationUtility.Vec(gripCenter)
                + " wrist=" + ValidationUtility.Vec(hand.transform.position));
        }

        private static GameObject MountCargoOnBridle(GameObject cargoPrefab, Transform rigTransform, SurfaceBank bank, BoxProjection boxUv)
        {
            var cargo = UnityEngine.Object.Instantiate(cargoPrefab, rigTransform, false);
            cargo.name = "suspended_cargo_canister_medium";
            cargo.transform.localPosition = Vector3.zero;
            cargo.transform.localRotation = Quaternion.identity;
            cargo.transform.localScale = Vector3.one;
            ValidationUtility.KeepOnlyBranch(cargo.transform, "cargo_canister_medium", enableSelected: true);

            // Seat top center of medium_shell cleanly at rig local (0, 0, 0) where the 4 bridle legs attach.
            var shellBounds = ValidationUtility.HierarchyBounds(cargo.transform, enabledOnly: true, keyword: "medium_shell");
            Vector3 topCenterWorld = new Vector3(shellBounds.center.x, shellBounds.max.y, shellBounds.center.z);
            Vector3 topCenterLocal = rigTransform.InverseTransformPoint(topCenterWorld);
            cargo.transform.localPosition -= topCenterLocal;

            ValidationUtility.SetLayerRecursively(cargo, LayerExteriorRig);
            ApplyGenericMetalAging(cargo, bank, boxUv, 1.35f);
            Debug.Log("Reference07 seated cargo topCenterLocal=" + ValidationUtility.Vec(topCenterLocal)
                + " finalLocal=" + ValidationUtility.Vec(cargo.transform.localPosition));
            return cargo;
        }

        private static GameObject MountDroneOnShackle(
            GameObject dronePrefab,
            Transform rigTransform,
            Transform sceneRoot,
            Transform cameraTransform,
            SurfaceBank bank,
            BoxProjection boxUv,
            out Vector3 droneWorldCenter)
        {
            var shackleTf = ValidationUtility.FindExactTransform(rigTransform, "drone_tow_shackle");
            Vector3 shackleWorld = shackleTf != null
                ? shackleTf.position
                : rigTransform.TransformPoint(new Vector3(-1.72f, 1.52f, 0f));

            var drone = UnityEngine.Object.Instantiate(dronePrefab, Vector3.zero, Quaternion.identity, sceneRoot);
            drone.name = "hero_recovery_drone_R47";
            drone.transform.localScale = Vector3.one * 1.55f;

            // Aim drone down-left in a clear 3/4 profile so R-47 flank, legs/claws, and twin lamps pop cleanly.
            Vector3 aimDir = new Vector3(-0.88f, -0.22f, -0.42f).normalized;
            drone.transform.rotation = Quaternion.LookRotation(aimDir, Vector3.up);

            // Close the top hatch for exterior recovery flight (rotate around hinge line)
            var hatch = ValidationUtility.FindExactTransform(drone.transform, "open_hatch");
            var liner = ValidationUtility.FindExactTransform(drone.transform, "hatch_liner");
            if (hatch != null) hatch.localRotation *= Quaternion.Euler(75f, 0f, 0f);
            if (liner != null) liner.localRotation *= Quaternion.Euler(75f, 0f, 0f);

            // Snap rear-lower chassis anchor directly onto the world position of drone_tow_shackle
            var bodyTf = ValidationUtility.FindExactTransform(drone.transform, "drone_body");
            Vector3 anchorLocal = new Vector3(0f, 0.14f, -0.15f);
            Vector3 anchorWorldOffset = (bodyTf != null ? drone.transform.TransformVector(anchorLocal) : Vector3.zero);
            drone.transform.position = shackleWorld - anchorWorldOffset;

            ValidationUtility.SetLayerRecursively(drone, LayerExteriorRig);
            ApplyDroneMaterialsAndR47Stencil(drone, bank, boxUv);
            droneWorldCenter = ValidationUtility.HierarchyBounds(drone.transform, true, "drone_body").center;

            // Dual restrained translucent ice-blue volumetric headlight cones + soft ribbon + small flares
            Shader beamShader = ValidationVolumetrics.EnsureVolumetricBeamShader();
            Texture2D noiseTex = ValidationVolumetrics.CreateBeamNoiseTexture();
            Material flareMat = ValidationVolumetrics.BuildLensFlareMaterial();

            int lampIdx = 0;
            foreach (var r in drone.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (r.name.IndexOf("headlamp_lens", StringComparison.OrdinalIgnoreCase) < 0) continue;

                var lensMat = new Material(r.sharedMaterial);
                ValidationSurface.SetBaseColor(lensMat, new Color(0.95f, 0.98f, 1.0f, 1f));
                ValidationSurface.SetEmissive(lensMat, new Color(0.84f, 0.94f, 1.0f) * 3.8f);
                r.sharedMaterial = lensMat;

                var beamRig = new GameObject("drone_headlight_beam_" + lampIdx++);
                beamRig.transform.SetParent(drone.transform, false);
                beamRig.transform.position = r.bounds.center;
                beamRig.transform.rotation = Quaternion.LookRotation(drone.transform.forward, drone.transform.up);
                beamRig.layer = LayerExteriorRig;

                ValidationVolumetrics.CreateVolumetricBeamCone(
                    beamRig.transform, "outer_scatter", beamShader, noiseTex,
                    0.032f, 0.38f, 2.05f, 2.4f, 1.35f, 0.20f, new Color(0.72f, 0.88f, 1.0f), localStartZ: 0.01f);
                ValidationVolumetrics.CreateVolumetricBeamCone(
                    beamRig.transform, "inner_core", beamShader, noiseTex,
                    0.022f, 0.17f, 1.50f, 2.8f, 1.55f, 0.34f, new Color(0.90f, 0.96f, 1.0f), localStartZ: 0.01f);
                ValidationVolumetrics.CreateBeamRibbon(
                    beamRig.transform, cameraTransform, "soft_ribbon",
                    1.80f, 0.035f, 0.32f, 0.09f, new Color(0.68f, 0.84f, 1.0f));

                var flare = GameObject.CreatePrimitive(PrimitiveType.Quad);
                flare.name = "headlamp_flare";
                flare.transform.SetParent(beamRig.transform, false);
                Vector3 fp = r.bounds.center + drone.transform.forward * 0.04f;
                flare.transform.position = fp;
                flare.transform.rotation = Quaternion.LookRotation(fp - cameraTransform.position, Vector3.up);
                flare.transform.localScale = Vector3.one * 0.14f;
                var fmr = flare.GetComponent<MeshRenderer>();
                fmr.sharedMaterial = flareMat;
                fmr.shadowCastingMode = ShadowCastingMode.Off;
                fmr.receiveShadows = false;
                UnityEngine.Object.DestroyImmediate(flare.GetComponent<Collider>());
            }

            return drone;
        }

        private static void ApplyDroneMaterialsAndR47Stencil(GameObject drone, SurfaceBank bank, BoxProjection boxUv)
        {
            ApplyGenericMetalAging(drone, bank, boxUv, 2.2f);

            // Paint weathered "R-47" stencil onto the camera-facing side armor plate (local +X or -X facing viewer)
            var sidePlates = new List<MeshRenderer>();
            foreach (var r in drone.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (r.name.IndexOf("side_armor", StringComparison.OrdinalIgnoreCase) >= 0)
                    sidePlates.Add(r);
            }
            if (sidePlates.Count == 0) return;

            var r47Tex = BuildR47StencilTexture(512, 256);
            var r47Mat = ValidationUtility.MakeMaterial("drone_r47_stencil_mat", Color.white, 0.22f, 0.36f);
            r47Mat.SetTexture("_BaseMap", r47Tex);
            ValidationSurface.SetNormalMap(r47Mat, bank.HullArmor.Normal, 0.35f);

            foreach (var plate in sidePlates)
            {
                var filter = plate.GetComponent<MeshFilter>();
                if (filter == null || filter.sharedMesh == null) continue;
                var mesh = UnityEngine.Object.Instantiate(filter.sharedMesh);
                var verts = mesh.vertices;
                float minZ = float.PositiveInfinity, maxZ = float.NegativeInfinity;
                float minY = float.PositiveInfinity, maxY = float.NegativeInfinity;
                for (int i = 0; i < verts.Length; i++)
                {
                    if (verts[i].z < minZ) minZ = verts[i].z;
                    if (verts[i].z > maxZ) maxZ = verts[i].z;
                    if (verts[i].y < minY) minY = verts[i].y;
                    if (verts[i].y > maxY) maxY = verts[i].y;
                }
                var uvs = new Vector2[verts.Length];
                for (int i = 0; i < verts.Length; i++)
                {
                    uvs[i] = new Vector2(
                        Mathf.InverseLerp(maxZ, minZ, verts[i].z),
                        Mathf.InverseLerp(minY, maxY, verts[i].y));
                }
                mesh.uv = uvs;
                mesh.RecalculateTangents();
                filter.sharedMesh = mesh;
                plate.sharedMaterial = r47Mat;
            }
        }

        private static Texture2D BuildR47StencilTexture(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true, false) { name = "r47_stencil", wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
            {
                float v = y / (float)h;
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)w;
                    Color baseCol = new Color(0.76f, 0.74f, 0.68f, 1f);
                    if (u > 0.74f) baseCol = new Color(0.84f, 0.56f, 0.14f, 1f);
                    if (v < 0.08f || v > 0.92f) baseCol = new Color(0.18f, 0.19f, 0.19f, 1f);

                    float ink = SampleR47Mask(u, v);
                    baseCol = Color.Lerp(baseCol, new Color(0.08f, 0.085f, 0.09f, 1f), ink);
                    float grime = Fbm01(u * 2f, v * 2f, 4747);
                    baseCol *= Mathf.Lerp(1.0f, 0.72f, SmoothRange(0.45f, 0.85f, grime));
                    px[y * w + x] = baseCol;
                }
            }
            tex.SetPixels32(px);
            tex.Apply(true, false);
            return tex;
        }

        private static float SampleR47Mask(float u, float v)
        {
            if (v < 0.24f || v > 0.76f) return 0f;
            float ly = (v - 0.24f) / 0.52f;
            // R
            if (u >= 0.14f && u <= 0.26f)
            {
                float lx = (u - 0.14f) / 0.12f;
                if (lx < 0.22f) return 1f;
                if (ly > 0.80f && lx < 0.88f) return 1f;
                if (ly > 0.44f && ly < 0.60f && lx < 0.88f) return 1f;
                if (lx > 0.72f && ly >= 0.46f && ly <= 0.90f) return 1f;
                if (ly < 0.48f && Mathf.Abs(lx - (0.35f + (0.48f - ly) * 1.15f)) < 0.16f) return 1f;
            }
            // -
            if (u >= 0.29f && u <= 0.36f && ly > 0.42f && ly < 0.58f) return 1f;
            // 4
            if (u >= 0.39f && u <= 0.52f)
            {
                float lx = (u - 0.39f) / 0.13f;
                if (lx > 0.66f && lx < 0.90f) return 1f;
                if (ly > 0.36f && ly < 0.52f) return 1f;
                if (ly >= 0.44f && Mathf.Abs(lx - (0.72f - (ly - 0.44f) * 1.15f)) < 0.15f) return 1f;
            }
            // 7
            if (u >= 0.56f && u <= 0.69f)
            {
                float lx = (u - 0.56f) / 0.13f;
                if (ly > 0.80f) return 1f;
                if (Mathf.Abs(lx - (0.22f + ly * 0.62f)) < 0.14f) return 1f;
            }
            return 0f;
        }

        private static Vector3 ComputeLimbPoint(Vector3 earthCenter, float earthRadius, Vector3 roughTarget, float placeDistance)
        {
            Vector3 toCenter = earthCenter - HeroEye;
            Vector3 roughDir = (roughTarget - HeroEye).normalized;
            Vector3 perp = Vector3.Cross(toCenter, roughDir).normalized;
            Vector3 inPlane = Vector3.Cross(perp, toCenter).normalized;
            if (Vector3.Dot(inPlane, roughDir) < 0f) inPlane = -inPlane;
            float dist = toCenter.magnitude;
            float sinAlpha = Mathf.Clamp(earthRadius / dist, 0f, 0.999f);
            float cosAlpha = Mathf.Sqrt(1f - sinAlpha * sinAlpha);
            Vector3 limbDir = toCenter.normalized * cosAlpha + inPlane * sinAlpha;
            return HeroEye + limbDir.normalized * placeDistance;
        }

        // TODO(master-controller): migrate to OrbitalBackdrop.CreateNightEarthWithAurora
        private static void BuildNightEarthAndAurora(GameObject root, Vector3 earthPos, float earthDiam, Vector3 sunBurstWorld, Camera camera)
        {
            OrbitalBackdrop.CreateStarfieldDome(root, "reference07 starfield dome", diameter: 1400f, layer: LayerBackdrop);

            // Large curved night Earth positioned so horizon arc sweeps diagonally from mid-breach down-right
            Mesh sphereMesh = ValidationProceduralAgingUtility.CreateHighResSphereMesh(
                "ref07 night earth sphere", 160, 80, 0.5f);

            var earth = new GameObject("reference07 night earth");
            earth.transform.SetParent(root.transform, false);
            earth.transform.position = earthPos;
            earth.transform.rotation = Quaternion.Euler(78f, -18f, 12f);
            earth.transform.localScale = Vector3.one * earthDiam;
            earth.layer = LayerBackdrop;
            earth.AddComponent<MeshFilter>().sharedMesh = sphereMesh;
            var earthMr = earth.AddComponent<MeshRenderer>();
            earthMr.shadowCastingMode = ShadowCastingMode.Off;
            earthMr.receiveShadows = false;

            Shader unlit = Shader.Find("Universal Render Pipeline/Unlit");
            var earthMat = new Material(unlit) { name = "ref07_night_earth_mat" };
            Texture2D nightTex = CreateNightEarthCityLightsTexture();
            earthMat.SetTexture("_BaseMap", nightTex);
            earthMat.SetColor("_BaseColor", Color.white);
            earthMat.SetVector("_BaseMap_ST", new Vector4(2.2f, 2.2f, 0.14f, 0.26f));
            earthMr.sharedMaterial = earthMat;

            // Twilight Rayleigh inner rim + outer halo
            CreateNightAtmosphereShell(root.transform, sphereMesh, earthPos, earthDiam * 1.006f, isOuter: false, intensity: 0.95f);
            CreateNightAtmosphereShell(root.transform, sphereMesh, earthPos, earthDiam * 1.036f, isOuter: true, intensity: 0.68f);

            // Curved undulating emerald aurora borealis curtains along Earth's right limb
            BuildAuroraCurtains(root.transform, earthPos, earthDiam * 0.5f + 4.8f, camera);

            // Horizon sunrise burst right on Earth's glowing blue limb inside the breach curve
            BuildHorizonSunriseBurst(root.transform, sunBurstWorld);
        }

        private static Texture2D CreateNightEarthCityLightsTexture()
        {
            const int w = 2048;
            const int h = 1024;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true, false)
            {
                name = "ref07_night_earth_citylights",
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear,
                anisoLevel = 8
            };
            var px = new Color32[w * h];

            for (int y = 0; y < h; y++)
            {
                float v = y / (float)h;
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)w;
                    float land = FbmLow01(u * 1.6f, v * 1.6f, 5501) * 0.60f + Fbm01(u * 2.8f, v * 2.8f, 5519) * 0.40f;
                    float clouds = Fbm01(u * 4.2f, v * 3.0f, 5569);
                    float cloudMask = SmoothRange(0.60f, 0.84f, clouds);

                    // Deep midnight cobalt-indigo oceans & dark slate continents
                    Color nightOcean = new Color(0.005f, 0.016f, 0.056f, 1f);
                    Color nightLand = new Color(0.012f, 0.024f, 0.054f, 1f);
                    Color col = Color.Lerp(nightOcean, nightLand, SmoothRange(0.44f, 0.58f, land));
                    col = Color.Lerp(col, new Color(0.024f, 0.056f, 0.125f, 1f), cloudMask * 0.28f);

                    // Fine sparkling golden metropolitan constellations & crisp thin arterial light webs
                    float coast = 1f - SmoothRange(0.03f, 0.16f, Mathf.Abs(land - 0.51f));
                    float basin = SmoothRange(0.48f, 0.78f, TileableNoise(u * 16f, v * 10f, 16, 10, 6229));
                    float metroZone = Mathf.Clamp01((SmoothRange(0.44f, 0.56f, land) * 0.72f + coast * 0.85f) * basin) * (1f - cloudMask * 0.75f);

                    float web1 = 1f - Mathf.Abs(2f * TileableNoise(u * 64f, v * 36f, 64, 36, 6203) - 1f);
                    float web2 = 1f - Mathf.Abs(2f * TileableNoise(u * 128f + 0.17f, v * 72f, 128, 72, 6217) - 1f);
                    float roadNet = (Mathf.Pow(web1, 28f) * 0.75f + Mathf.Pow(web2, 34f) * 0.55f) * metroZone;

                    float star1 = SmoothRange(0.84f, 0.97f, TileableNoise(u * 224f, v * 128f, 224, 128, 6247));
                    float star2 = SmoothRange(0.88f, 0.99f, TileableNoise(u * 320f, v * 180f, 320, 180, 6263));
                    float hub = Mathf.Pow(SmoothRange(0.68f, 0.92f, TileableNoise(u * 48f, v * 28f, 48, 28, 6277)), 2.2f) * metroZone;

                    float city = Mathf.Clamp01(metroZone * (star1 * 1.45f + star2 * 1.85f) + roadNet * 0.78f + hub * 0.65f);
                    Color amberCity = new Color(1.0f, 0.64f, 0.22f, 1f);
                    Color hotCore = new Color(1.0f, 0.90f, 0.62f, 1f);
                    Color glow = Color.Lerp(amberCity, hotCore, SmoothRange(0.35f, 0.90f, city));
                    col += glow * (city * 1.25f);
                    col.a = 1f;
                    px[y * w + x] = new Color32(
                        ToByte(Mathf.Clamp01(col.r)),
                        ToByte(Mathf.Clamp01(col.g)),
                        ToByte(Mathf.Clamp01(col.b)),
                        255);
                }
            }
            tex.SetPixels32(px);
            tex.Apply(true, false);
            return tex;
        }

        private static void CreateNightAtmosphereShell(
            Transform parent, Mesh sphereMesh, Vector3 position, float diameter, bool isOuter, float intensity)
        {
            var go = new GameObject(isOuter ? "ref07_night_atmo_outer" : "ref07_night_atmo_inner");
            go.transform.SetParent(parent, false);
            go.transform.position = position;
            go.transform.localScale = Vector3.one * diameter;
            go.layer = LayerBackdrop;
            go.AddComponent<MeshFilter>().sharedMesh = sphereMesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;

            string src = isOuter
                ? @"Shader ""Hidden/DeepOrbit/NightOuterHalo""
{
    Properties { _Intensity (""Intensity"", Float) = 0.95 }
    SubShader {
        Tags { ""RenderType""=""Transparent"" ""Queue""=""Transparent+10"" ""RenderPipeline""=""UniversalPipeline"" }
        Pass {
            Cull Front ZWrite Off ZTest LEqual Blend SrcAlpha One
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include ""Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl""
            CBUFFER_START(UnityPerMaterial) half _Intensity; CBUFFER_END
            struct A { float4 p : POSITION; float3 n : NORMAL; };
            struct V { float4 c : SV_POSITION; float3 n : TEXCOORD0; float3 w : TEXCOORD1; };
            V vert(A i){ V o; o.w = TransformObjectToWorld(i.p.xyz); o.c = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(i.n); return o; }
            half4 frag(V i):SV_Target {
                float d = saturate(dot(-normalize(i.n), GetWorldSpaceNormalizeViewDir(i.w)));
                float g = pow(smoothstep(0.0, 0.28, d), 2.5) * _Intensity;
                half3 col = lerp(half3(0.06, 0.22, 0.88), half3(0.32, 0.68, 1.0), pow(smoothstep(0.0, 0.28, d), 1.4));
                return half4(col * g, saturate(g));
            }
            ENDHLSL
        }
    }
}"
                : @"Shader ""Hidden/DeepOrbit/NightInnerRim""
{
    Properties { _Intensity (""Intensity"", Float) = 1.35 }
    SubShader {
        Tags { ""RenderType""=""Transparent"" ""Queue""=""Transparent"" ""RenderPipeline""=""UniversalPipeline"" }
        Pass {
            Cull Back ZWrite Off ZTest LEqual Blend SrcAlpha One
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include ""Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl""
            CBUFFER_START(UnityPerMaterial) half _Intensity; CBUFFER_END
            struct A { float4 p : POSITION; float3 n : NORMAL; };
            struct V { float4 c : SV_POSITION; float3 n : TEXCOORD0; float3 w : TEXCOORD1; };
            V vert(A i){ V o; o.w = TransformObjectToWorld(i.p.xyz); o.c = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(i.n); return o; }
            half4 frag(V i):SV_Target {
                float r = pow(1.0 - saturate(dot(normalize(i.n), GetWorldSpaceNormalizeViewDir(i.w))), 4.5);
                float g = r * _Intensity;
                half3 col = lerp(half3(0.10, 0.42, 0.96), half3(0.76, 0.90, 1.0), pow(r, 1.5));
                return half4(col * g, saturate(g));
            }
            ENDHLSL
        }
    }
}";

            Shader sh = ShaderUtil.CreateShaderAsset(src);
            if (sh != null && !ShaderUtil.ShaderHasError(sh) && sh.isSupported)
            {
                var mat = new Material(sh) { name = go.name + "_mat" };
                mat.SetFloat("_Intensity", intensity);
                mr.sharedMaterial = mat;
            }
            else
            {
                mr.sharedMaterial = ValidationSurface.MakeTransparentUnlit(
                    go.name + "_fb", new Color(0.18f, 0.48f, 1.0f, 0.14f), additive: true);
            }
        }

        private static void BuildAuroraCurtains(Transform parent, Vector3 earthCenter, float radius, Camera camera)
        {
            const string shaderSrc = @"Shader ""Hidden/DeepOrbit/AuroraRibbon""
{
    Properties { _Intensity (""Intensity"", Float) = 1.05 }
    SubShader {
        Tags { ""RenderType""=""Transparent"" ""Queue""=""Transparent+18"" ""RenderPipeline""=""UniversalPipeline"" }
        Pass {
            Cull Off ZWrite Off ZTest LEqual Blend SrcAlpha One
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include ""Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl""
            CBUFFER_START(UnityPerMaterial) half _Intensity; CBUFFER_END
            struct A { float4 p : POSITION; float2 uv : TEXCOORD0; };
            struct V { float4 c : SV_POSITION; float2 uv : TEXCOORD0; };
            V vert(A i){ V o; o.c = TransformObjectToHClip(i.p.xyz); o.uv = i.uv; return o; }
            half4 frag(V i):SV_Target {
                float u = i.uv.x;
                float v = i.uv.y;
                float edgeU = smoothstep(0.0, 0.20, u) * smoothstep(1.0, 0.80, u);
                float baseLine = smoothstep(0.0, 0.14, v) * exp(-v * 2.45);
                float rays = 0.52 + 0.48 * sin(u * 52.0 + v * 4.5) * cos(u * 21.0 - v * 2.0);
                float alpha = edgeU * baseLine * rays * _Intensity;
                half3 emerald = half3(0.08, 0.96, 0.50);
                half3 teal = half3(0.05, 0.64, 0.58);
                half3 col = lerp(emerald, teal, smoothstep(0.22, 0.88, v));
                return half4(col * alpha, saturate(alpha));
            }
            ENDHLSL
        }
    }
}";
            Shader sh = ShaderUtil.CreateShaderAsset(shaderSrc);
            Material mat;
            if (sh != null && !ShaderUtil.ShaderHasError(sh) && sh.isSupported)
                mat = new Material(sh) { name = "aurora_ribbon_mat" };
            else
                mat = ValidationSurface.MakeTransparentUnlit("aurora_fb", new Color(0.10f, 0.92f, 0.50f, 0.35f), additive: true, doubleSided: true);

            for (int rIdx = 0; rIdx < 2; rIdx++)
            {
                const int segs = 64;
                var verts = new Vector3[(segs + 1) * 2];
                var uvs = new Vector2[(segs + 1) * 2];
                var tris = new int[segs * 6];
                float latBase = rIdx == 0 ? 1.21f : 1.15f;
                float height = rIdx == 0 ? 10.5f : 7.8f;
                for (int i = 0; i <= segs; i++)
                {
                    float t = i / (float)segs;
                    float lon = Mathf.Lerp(0.18f, 1.08f, t) + rIdx * 0.10f;
                    float lat = latBase + 0.042f * Mathf.Sin(t * 7.8f + rIdx * 1.9f);
                    Vector3 n = new Vector3(
                        Mathf.Cos(lat) * Mathf.Sin(lon),
                        Mathf.Sin(lat),
                        -Mathf.Cos(lat) * Mathf.Cos(lon)).normalized;
                    Vector3 p0 = earthCenter + n * radius;
                    Vector3 p1 = earthCenter + n * (radius + height);
                    verts[i * 2] = p0;
                    verts[i * 2 + 1] = p1;
                    uvs[i * 2] = new Vector2(t, 0f);
                    uvs[i * 2 + 1] = new Vector2(t, 1f);
                }
                for (int i = 0; i < segs; i++)
                {
                    int a = i * 2, b = a + 1, c = a + 2, d = a + 3;
                    tris[i * 6 + 0] = a; tris[i * 6 + 1] = c; tris[i * 6 + 2] = b;
                    tris[i * 6 + 3] = b; tris[i * 6 + 4] = c; tris[i * 6 + 5] = d;
                }
                var mesh = new Mesh { name = "aurora_ribbon_" + rIdx };
                mesh.vertices = verts;
                mesh.uv = uvs;
                mesh.triangles = tris;
                mesh.RecalculateBounds();
                var go = new GameObject("aurora_curtain_" + rIdx);
                go.transform.SetParent(parent, false);
                go.layer = LayerBackdrop;
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                var mr = go.AddComponent<MeshRenderer>();
                mr.sharedMaterial = mat;
                mr.shadowCastingMode = ShadowCastingMode.Off;
                mr.receiveShadows = false;
                if (rIdx == 0)
                {
                    LogViewport(camera, "aurora_start", verts[0]);
                    LogViewport(camera, "aurora_mid", verts[segs]);
                    LogViewport(camera, "aurora_end", verts[segs * 2]);
                }
            }
        }

        private static void BuildHorizonSunriseBurst(Transform parent, Vector3 burstPos)
        {
            const int sz = 256;
            var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false, true) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                float dy = (y / (float)(sz - 1) - 0.5f) * 2f;
                for (int x = 0; x < sz; x++)
                {
                    float dx = (x / (float)(sz - 1) - 0.5f) * 2f;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float core = Mathf.Exp(-95f * r * r);
                    float halo = Mathf.Exp(-9.5f * r * r) * 0.34f;
                    float anam = Mathf.Exp(-58f * dy * dy) * Mathf.Exp(-2.8f * dx * dx) * 0.42f;
                    float spikes = Mathf.Exp(-14f * r * r) * Mathf.Pow(Mathf.Abs(Mathf.Cos(Mathf.Atan2(dy, dx) * 3f)), 16f) * 0.28f;
                    float v = Mathf.Clamp01((core + halo + anam + spikes) * SmoothRange(1.0f, 0.72f, r));
                    byte b = ToByte(v);
                    px[y * sz + x] = new Color32(b, b, b, b);
                }
            }
            tex.SetPixels32(px);
            tex.Apply();

            var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            q.name = "horizon_sunrise_burst";
            q.transform.SetParent(parent, false);
            q.transform.position = burstPos;
            q.transform.rotation = Quaternion.LookRotation(burstPos - HeroEye, Vector3.up);
            q.transform.localScale = new Vector3(4.2f, 2.8f, 1f);
            q.layer = LayerBackdrop;
            var mr = q.GetComponent<MeshRenderer>();
            mr.sharedMaterial = ValidationSurface.MakeTransparentUnlit(
                "horizon_sunrise_mat",
                new Color(1.22f, 0.78f, 0.34f, 1f),
                tex,
                additive: true,
                doubleSided: true,
                queueOffset: 28,
                premultipliedOneOne: true);
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;
            UnityEngine.Object.DestroyImmediate(q.GetComponent<Collider>());
        }

        private static void SetupLighting(GameObject root, Vector3 sunPos, Vector3 dronePos)
        {
            // 1. Primary shadow-casting Directional light: warm horizon sunrise grazing through breach
            Vector3 sunDir = (Vector3.zero - sunPos).normalized;
            var sun = ValidationUtility.AddDirectionalLight(
                root, "horizon orbital sunrise sun",
                Quaternion.LookRotation(sunDir, Vector3.up),
                new Color(1.0f, 0.80f, 0.56f, 1f), 2.35f,
                shadows: true, shadowStrength: 0.84f, cullingMask: ~(1 << LayerBackdrop));
            RenderSettings.sun = sun;

            // 2. Shadow-casting Spot light illuminating left GF-731 curved wall & deck grating
            ValidationUtility.AddSpotLight(
                root, "corridor breach warm key spot",
                new Vector3(1.15f, 2.35f, 1.35f), new Vector3(-1.35f, 1.05f, 2.15f),
                range: 12f, spotAngle: 108f, innerSpotAngle: 54f, intensity: 3.10f,
                color: new Color(1.0f, 0.72f, 0.42f), shadows: true, shadowStrength: 0.74f);

            // Non-shadow fills (cool night Earth/aurora bounce + foreground glove/winch readability)
            ValidationUtility.AddDirectionalLight(
                root, "earth aurora cool bounce",
                Quaternion.Euler(-22f, -135f, 0f),
                new Color(0.24f, 0.54f, 0.82f), 0.44f,
                shadows: false, cullingMask: ~(1 << LayerBackdrop));
            ValidationUtility.AddDirectionalLight(
                root, "foreground winch hand key",
                Quaternion.Euler(34f, 18f, 0f),
                new Color(1.0f, 0.88f, 0.72f), 0.88f,
                shadows: false, cullingMask: 1 << LayerForeground);
            ValidationUtility.AddDirectionalLight(
                root, "foreground cool rim",
                Quaternion.Euler(-12f, -142f, 0f),
                new Color(0.36f, 0.68f, 0.96f), 0.42f,
                shadows: false, cullingMask: 1 << LayerForeground);

            // Dedicated non-shadow rim/fill so exterior R-47 drone, taut tether, bridle, and cargo pop cleanly
            ValidationUtility.AddDirectionalLight(
                root, "exterior rig golden sunrise rim",
                Quaternion.Euler(14f, 118f, 0f),
                new Color(1.0f, 0.78f, 0.48f), 1.45f,
                shadows: false, cullingMask: 1 << LayerExteriorRig);
            ValidationUtility.AddDirectionalLight(
                root, "exterior rig cool earth aurora fill",
                Quaternion.Euler(-32f, -58f, 0f),
                new Color(0.28f, 0.74f, 0.78f), 0.72f,
                shadows: false, cullingMask: 1 << LayerExteriorRig);

            // Non-shadow corridor practicals (zero additional shadow-atlas pressure)
            for (int i = 0; i < 6; i++)
            {
                float z = 0.85f + i * 2.10f;
                ValidationUtility.AddPointLight(
                    root, "floor practical amber " + i,
                    new Vector3(-0.78f, 0.34f, z), 3.6f, i < 3 ? 0.95f : 0.72f,
                    new Color(1.0f, 0.56f, 0.22f), shadows: false);
                ValidationUtility.AddPointLight(
                    root, "overhead practical warm " + i,
                    new Vector3(-0.62f, 2.52f, z + 0.35f), 4.2f, i < 2 ? 1.05f : 0.78f,
                    new Color(1.0f, 0.62f, 0.26f), shadows: false);
            }

            // Local cool fill in front of drone headlamps (winch green LED point light removed to eliminate neon bleed)
            ValidationUtility.AddPointLight(
                root, "drone headlamp local fill",
                dronePos + new Vector3(-0.65f, -0.15f, -0.45f), 3.5f, 1.05f,
                new Color(0.76f, 0.90f, 1.0f), shadows: false);
        }

        private static void LogViewport(Camera camera, string label, Vector3 point)
        {
            Vector3 vp = camera.WorldToViewportPoint(point);
            Debug.Log("Reference07 vp " + label + " world=" + ValidationUtility.Vec(point) + " vp=" + ValidationUtility.Vec(vp));
        }
    }
}
