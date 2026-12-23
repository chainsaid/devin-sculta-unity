using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace DeepOrbitValidation
{
    public static class ReferenceTwoSameAngleShot
    {
        private const int Width = 1600;
        private const int Height = 900;

        public static void RenderReferenceTwoSameAngle()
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

        private static void Execute()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("Reference02SameAngleRoot");

            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.011f, 0.016f, 0.030f, 1.0f);
            RenderSettings.fog = false;

            var cockpitPrefab = LoadPrefab("cockpit_console_canopy");
            var pilotCrewPrefab = LoadPrefab("pilot_station_crew");
            var tunnelRingPrefab = LoadPrefab("docking_tunnel_ring");
            var tunnelMidPrefab = LoadPrefab("docking_tunnel_midsection");
            var cargoPrefab = LoadPrefab("cargo_canister");
            var ringExteriorPrefab = LoadPrefab("ghost_ring_exterior_segment");
            var mouthCollarPrefab = LoadPrefab("docking_mouth_armor_collar");
            var hullWallPrefab = LoadPrefab("gf731_hull_service_wall");
            var farGatePrefab = LoadPrefab("docking_tunnel_far_end_gate");
            var serviceDressingPrefab = LoadPrefab("docking_tunnel_service_dressing");
            var downstreamBayPrefab = LoadPrefab("docking_gate_downstream_bay");

            var cockpit = UnityEngine.Object.Instantiate(cockpitPrefab, Vector3.zero, Quaternion.identity, root.transform);
            cockpit.name = "foreground cockpit_console_canopy";
            HideCompositionGlass(cockpit.transform);
            HideCompositionHud(cockpit.transform);

            // Static first-person embodiment layer sharing the cockpit source coordinate frame.
            // Its armored gloves wrap the raised control-column grips; the seat/harness remains
            // physically present behind the camera even where the same-angle framing crops it.
            var pilotCrew = UnityEngine.Object.Instantiate(pilotCrewPrefab, Vector3.zero, Quaternion.identity, root.transform);
            pilotCrew.name = "foreground pilot_station_crew";
            pilotCrew.transform.position = new Vector3(0f, 0.190f, -0.060f);
            SetLayerRecursively(pilotCrew, 9);

            // The source cockpit uses -Y as nose-forward. After glTF conversion that forward
            // direction is Unity +Z, so the pilot camera sits slightly behind the control columns
            // at negative Z and looks into the docking tunnel at positive Z.
            var camera = ValidationUtility.CreateCamera(root, "reference02 seated pilot camera");
            camera.fieldOfView = 69f;
            camera.nearClipPlane = 0.012f;
            camera.farClipPlane = 80f;
            camera.backgroundColor = new Color(0.002f, 0.004f, 0.009f, 1.0f);
            camera.transform.position = new Vector3(0f, 1.170f, -0.900f);
            camera.transform.LookAt(new Vector3(0f, 1.120f, 7.4f));

            // Docking mouth and receding modular tunnel. The tunnel centerline is deliberately
            // close to pilot eye height, as in the reference composition.
            var dockingRing = ValidationUtility.InstantiateAsset(tunnelRingPrefab, root, "docking mouth ring", new Vector3(0f, 1.30f, 5.90f));
            SetLayerRecursively(dockingRing, 10);

            // Production docking-mouth armor collar. Source -Y is the exposed mouth face;
            // after the established glTF conversion that face is local Unity +Z, so the asset
            // is yawed 180 degrees to put its armored/damaged front toward the seated camera.
            // The collar is slightly ahead of the modular ring so the pressure-vessel mouth reads
            // as a layered exterior structure rather than another flush tunnel hoop.
            var mouthCollar = ValidationUtility.InstantiateAsset(
                mouthCollarPrefab,
                root,
                "production docking mouth armor collar",
                new Vector3(0f, 1.30f, 5.55f));
            mouthCollar.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            SetLayerRecursively(mouthCollar, 10);
            for (int i = 0; i < 15; i++)
            {
                var tunnelMidsection = ValidationUtility.InstantiateAsset(
                    tunnelMidPrefab,
                    root,
                    "receding tunnel midsection " + i,
                    new Vector3(0f, 1.30f, 6.88f + i * 0.98f));
                SetLayerRecursively(tunnelMidsection, 10);
            }

            // Sparse construction/service dressing tiles overlay selected plain midsections.
            // They use the same 0.98 m pitch but are deliberately not present in every module:
            // the tunnel should read as a partially fitted pressure tube, not a decorative repeat.
            int[] dressedModules = { 1, 4, 8, 12 };
            foreach (int moduleIndex in dressedModules)
            {
                var serviceDressing = ValidationUtility.InstantiateAsset(
                    serviceDressingPrefab,
                    root,
                    "sparse tunnel service dressing " + moduleIndex,
                    new Vector3(0f, 1.30f, 6.88f + moduleIndex * 0.98f));
                SetLayerRecursively(serviceDressing, 10);
            }

            // Practical lights inside the tunnel: alternating warm/cool small sources create the
            // receding ring cadence that the static emissive lenses only identify geometrically.
            for (int i = 0; i < 8; i++)
            {
                float z = 6.55f + i * 1.72f;
                bool cool = i % 3 == 2;
                Color color = cool ? new Color(0.36f, 0.56f, 1.0f) : new Color(1.0f, 0.54f, 0.22f);
                float leftIntensity = cool ? 0.42f : 0.24f;
                float rightIntensity = cool ? 0.34f : 0.19f;
                ValidationUtility.AddPointLight(root, "tunnel practical left " + i, new Vector3(-1.45f, 2.42f, z), 3.2f, leftIntensity, color);
                ValidationUtility.AddPointLight(root, "tunnel practical right " + i, new Vector3(1.45f, 2.42f, z + 0.48f), 3.2f, rightIntensity, color);
            }
            ValidationUtility.AddPointLight(root, "far tunnel amber glow", new Vector3(0f, 0.75f, 19.6f), 5.8f, 1.15f, new Color(1.0f, 0.48f, 0.20f));
            for (int deckLightIndex = 0; deckLightIndex < 5; deckLightIndex++)
            {
                float deckZ = 7.65f + deckLightIndex * 2.45f;
                ValidationUtility.AddPointLight(
                    root,
                    "transfer deck warm practical " + deckLightIndex,
                    new Vector3(deckLightIndex % 2 == 0 ? -0.42f : 0.42f, 0.73f, deckZ),
                    2.35f,
                    0.20f,
                    new Color(1.0f, 0.43f, 0.16f));
            }

            // Production GF-731 service wall at frame right. In the source asset the visible
            // exterior face is -Y; after import it faces local Unity +Z. The -108 degree yaw
            // turns that detailed face inward toward the cockpit/tunnel and angles the wall
            // downstream like the large hull plane in the reference. Its length is physical
            // hull-panel geometry rather than a flat primitive backdrop.
            var hullWall = ValidationUtility.InstantiateAsset(
                hullWallPrefab,
                root,
                "production GF-731 right hull service wall",
                new Vector3(3.48f, 2.10f, 7.15f));
            hullWall.transform.rotation = Quaternion.Euler(0f, -108f, 0f);

            // Floating cargo and the local ring/spine fragment establish the exterior scale cues
            // visible through the left canopy in the reference.
            var cargoNear = ValidationUtility.InstantiateAsset(cargoPrefab, root, "floating cargo near left", new Vector3(-4.20f, 2.05f, 5.40f));
            cargoNear.transform.rotation = Quaternion.Euler(8f, 27f, 13f);
            cargoNear.transform.localScale = Vector3.one * 0.42f;
            var cargoFar = ValidationUtility.InstantiateAsset(cargoPrefab, root, "floating cargo far left", new Vector3(-4.70f, 2.60f, 8.40f));
            cargoFar.transform.rotation = Quaternion.Euler(-11f, -18f, 23f);
            cargoFar.transform.localScale = Vector3.one * 0.32f;
            var cargoDeep = ValidationUtility.InstantiateAsset(cargoPrefab, root, "floating cargo deep left", new Vector3(-3.80f, 2.90f, 10.20f));
            cargoDeep.transform.rotation = Quaternion.Euler(19f, -34f, -8f);
            cargoDeep.transform.localScale = Vector3.one * 0.22f;

            var ringFragment = ValidationUtility.InstantiateAsset(ringExteriorPrefab, root, "upper left ghost ring fragment", new Vector3(-4.60f, 3.65f, 8.90f));
            ringFragment.transform.rotation = Quaternion.Euler(4f, 18f, -8f);
            ringFragment.transform.localScale = Vector3.one * 0.72f;

            // Simple Earth/horizon approximation outside the left canopy. A very large
            // sphere gives a curved planet limb instead of a flat validation backdrop.
            var earth = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            earth.name = "composition curved earth limb";
            earth.transform.SetParent(root.transform, false);
            earth.transform.position = new Vector3(-16f, -30f, 24f);
            earth.transform.localScale = Vector3.one * 64f;
            earth.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            earth.GetComponent<MeshRenderer>().receiveShadows = false;
            earth.layer = 8;
            earth.GetComponent<MeshRenderer>().sharedMaterial = ValidationUtility.MakeMaterial(
                "earth blue composition material",
                new Color(0.010f, 0.075f, 0.190f, 1f),
                0.0f,
                0.05f);
            Vector3 earthCenter = earth.transform.position;
            Vector3 earthToCamera = camera.transform.position - earthCenter;
            float earthCameraDistance = earthToCamera.magnitude;
            Vector3 earthViewNormal = earthToCamera / earthCameraDistance;
            // In perspective the visible silhouette is a circle in a plane offset toward
            // the camera, not a great circle through the sphere center. Place the simple
            // validation glow bands on that true limb plane so they are not hidden inside
            // the opaque planet disk.
            float earthRadius = 32.0f;
            float limbPlaneOffset = earthRadius * earthRadius / earthCameraDistance;
            float limbCircleRadius = Mathf.Sqrt(earthRadius * earthRadius - limbPlaneOffset * limbPlaneOffset);
            Vector3 limbPlaneCenter = earthCenter + earthViewNormal * limbPlaneOffset;
            float[] atmosphereInnerRadii = { limbCircleRadius - 0.015f, limbCircleRadius + 0.05f, limbCircleRadius + 0.15f };
            float[] atmosphereOuterRadii = { limbCircleRadius + 0.05f, limbCircleRadius + 0.15f, limbCircleRadius + 0.32f };
            float[] atmosphereAlpha = { 0.075f, 0.034f, 0.015f };
            for (int bandIndex = 0; bandIndex < atmosphereInnerRadii.Length; bandIndex++)
            {
                CreateAtmosphereBand(
                    root.transform,
                    "earth atmosphere geometric falloff band " + bandIndex,
                    limbPlaneCenter,
                    earthViewNormal,
                    atmosphereInnerRadii[bandIndex],
                    atmosphereOuterRadii[bandIndex],
                    128,
                    MakeTransparentUnlitValidationMaterial(
                        "earth atmosphere band validation material " + bandIndex,
                        new Color(0.20f, 0.56f, 1.0f, atmosphereAlpha[bandIndex])));
            }
            // Layered irregular cloud-strip meshes. They are deliberately simple validation
            // geometry, not bitmap decals: paired transparent shells approximate soft-edged
            // cirrus while conforming to the curved front of the planet sphere.
            var cloudOuterMaterial = MakeTransparentUnlitValidationMaterial(
                "earth cirrus outer validation material",
                new Color(0.56f, 0.72f, 0.86f, 0.042f));
            var cloudInnerMaterial = MakeTransparentUnlitValidationMaterial(
                "earth cirrus inner validation material",
                new Color(0.76f, 0.86f, 0.94f, 0.105f));
            float[] cloudCenterX = { -13.0f, -11.8f, -10.8f, -9.7f };
            float[] cloudCenterY = { 0.18f, 0.52f, -0.02f, 0.36f };
            float[] cloudLength = { 2.7f, 2.4f, 2.8f, 2.0f };
            float[] cloudWidth = { 0.20f, 0.16f, 0.22f, 0.15f };
            for (int cloudIndex = 0; cloudIndex < cloudCenterX.Length; cloudIndex++)
            {
                float phase = 0.83f + cloudIndex * 1.37f;
                CreateGeometricCloudPatch(
                    root.transform,
                    "earth cirrus outer geometric strip " + cloudIndex,
                    earthCenter,
                    earthRadius,
                    cloudCenterX[cloudIndex],
                    cloudCenterY[cloudIndex],
                    cloudLength[cloudIndex],
                    cloudWidth[cloudIndex],
                    phase,
                    1.34f,
                    cloudOuterMaterial);
                CreateGeometricCloudPatch(
                    root.transform,
                    "earth cirrus inner geometric strip " + cloudIndex,
                    earthCenter,
                    earthRadius,
                    cloudCenterX[cloudIndex],
                    cloudCenterY[cloudIndex],
                    cloudLength[cloudIndex],
                    cloudWidth[cloudIndex],
                    phase + 0.21f,
                    0.88f,
                    cloudInnerMaterial);
            }
            // Production far-end transfer gate. Its front face uses the same source-axis
            // conversion as the mouth collar, so it is yawed 180 degrees toward the camera.
            // The rectangular throat stays open and replaces the earlier primitive black cap.
            var farGate = ValidationUtility.InstantiateAsset(
                farGatePrefab,
                root,
                "production far-end tunnel gate",
                new Vector3(0f, 1.30f, 21.04f));
            farGate.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            SetLayerRecursively(farGate, 10);

            // Constructed shallow downstream service bay behind the transfer gate. In source
            // coordinates the bay recedes in +Y; with the established import inversion and the
            // same 180-degree yaw as the gate, that direction continues away from the camera.
            // Its first hoop overlaps the gate rear frame by a few centimeters as a physical
            // bedding/continuation layer rather than leaving a black void.
            var downstreamBay = ValidationUtility.InstantiateAsset(
                downstreamBayPrefab,
                root,
                "production downstream service bay beyond far gate",
                new Vector3(0f, 1.30f, 21.26f));
            downstreamBay.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            SetLayerRecursively(downstreamBay, 10);
            ValidationUtility.AddPointLight(root, "downstream bay near warm practical", new Vector3(0f, 2.20f, 22.10f), 2.6f, 0.95f, new Color(1.0f, 0.50f, 0.18f));
            ValidationUtility.AddPointLight(root, "downstream bay far warm practical", new Vector3(0f, 2.20f, 23.55f), 3.0f, 1.10f, new Color(1.0f, 0.43f, 0.13f));
            ValidationUtility.AddPointLight(root, "downstream hatch cold spill", new Vector3(0f, 1.20f, 24.25f), 1.8f, 0.48f, new Color(0.32f, 0.65f, 1.0f));

            // Strong exterior sun and subdued cockpit practicals. The foreground remains much darker
            // than the exterior, while amber console lights preserve the reference's warm instrument accents.
            var sunGo = new GameObject("exterior sun key");
            sunGo.transform.SetParent(root.transform, false);
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1.0f, 0.84f, 0.66f, 1.0f);
            sun.intensity = 1.42f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.78f;
            sunGo.transform.rotation = Quaternion.Euler(34f, -48f, 8f);
            sun.cullingMask = ~((1 << 8) | (1 << 9) | (1 << 10));
            RenderSettings.sun = sun;

            var fillGo = new GameObject("cool space fill");
            fillGo.transform.SetParent(root.transform, false);
            var fill = fillGo.AddComponent<Light>();
            fill.type = LightType.Directional;
            fill.color = new Color(0.34f, 0.48f, 0.78f, 1.0f);
            fill.intensity = 0.24f;
            fill.shadows = LightShadows.None;
            fillGo.transform.rotation = Quaternion.Euler(18f, 128f, 0f);
            fill.cullingMask = ~((1 << 8) | (1 << 9) | (1 << 10));

            // Soft validation-only hull key: the production wall's inward face is otherwise
            // nearly edge-on to the exterior sun. This light exists only to expose the physical
            // seams/text in the validation composition; final cinematic lighting is downstream.
            var hullFillGo = new GameObject("right hull validation soft key");
            hullFillGo.transform.SetParent(root.transform, false);
            var hullFill = hullFillGo.AddComponent<Light>();
            hullFill.type = LightType.Directional;
            hullFill.color = new Color(1.0f, 0.88f, 0.72f, 1.0f);
            hullFill.intensity = 0.36f;
            hullFill.shadows = LightShadows.Soft;
            hullFill.shadowStrength = 0.35f;
            hullFillGo.transform.rotation = Quaternion.Euler(14f, 72f, 0f);

            hullFill.cullingMask = ~((1 << 8) | (1 << 9) | (1 << 10));

            var pilotKeyGo = new GameObject("pilot cloth validation soft key");
            pilotKeyGo.transform.SetParent(root.transform, false);
            var pilotKey = pilotKeyGo.AddComponent<Light>();
            pilotKey.type = LightType.Directional;
            pilotKey.color = new Color(1.0f, 0.72f, 0.50f, 1.0f);
            pilotKey.intensity = 0.30f;
            pilotKey.shadows = LightShadows.Soft;
            pilotKey.shadowStrength = 0.62f;
            pilotKeyGo.transform.rotation = Quaternion.Euler(28f, -32f, 8f);
            pilotKey.cullingMask = 1 << 9;

            var tunnelKeyGo = new GameObject("tunnel non-chrome validation soft key");
            tunnelKeyGo.transform.SetParent(root.transform, false);
            var tunnelKey = tunnelKeyGo.AddComponent<Light>();
            tunnelKey.type = LightType.Directional;
            tunnelKey.color = new Color(1.0f, 0.90f, 0.75f, 1.0f);
            tunnelKey.intensity = 0.38f;
            tunnelKey.shadows = LightShadows.Soft;
            tunnelKey.shadowStrength = 0.48f;
            tunnelKeyGo.transform.rotation = Quaternion.Euler(24f, -38f, 0f);
            tunnelKey.cullingMask = 1 << 10;

            var earthSunGo = new GameObject("earth limb directional validation key");
            earthSunGo.transform.SetParent(root.transform, false);
            var earthSun = earthSunGo.AddComponent<Light>();
            earthSun.type = LightType.Directional;
            earthSun.color = new Color(0.24f, 0.44f, 1.0f, 1.0f);
            earthSun.intensity = 1.10f;
            earthSun.shadows = LightShadows.None;
            earthSunGo.transform.rotation = Quaternion.LookRotation(-earthViewNormal);
            earthSun.cullingMask = 1 << 8;
            var earthKey = ValidationUtility.AddPointLight(root, "earth limb cool validation key", new Vector3(-2.2f, -3.1f, 2.5f), 30f, 1.20f, new Color(0.10f, 0.34f, 1.0f));
            earthKey.cullingMask = 1 << 8;

            ValidationUtility.AddPointLight(root, "left console amber practical", new Vector3(-0.50f, 0.95f, 0.08f), 0.58f, 0.13f, new Color(1.0f, 0.50f, 0.20f));
            ValidationUtility.AddPointLight(root, "right console amber practical", new Vector3(0.50f, 0.95f, 0.08f), 0.58f, 0.11f, new Color(1.0f, 0.50f, 0.20f));
            ValidationUtility.AddPointLight(root, "central screen green spill", new Vector3(0f, 0.94f, 0.02f), 0.30f, 0.0f, new Color(0.05f, 0.65f, 0.28f));
            ValidationUtility.AddPointLight(root, "canopy overhead warm practical", new Vector3(0f, 1.68f, 0.10f), 0.82f, 0.07f, new Color(1.0f, 0.56f, 0.24f));

            TuneValidationPreviewMaterials(root);

            // Measure the actual projected foreground relationship before rendering variants.
            // These diagnostics are validation-only and prevent guesses about whether the gloves
            // are geometrically absent, merely occluded, or projected below the frame.
            camera.fieldOfView = 66f;
            camera.transform.position = new Vector3(0f, 1.170f, -0.900f);
            camera.transform.LookAt(new Vector3(0f, 1.120f, 7.4f));
            LogProjectedBounds(camera, cockpit, "glareshield_slab", new[] { "glareshield_slab" });
            LogProjectedBounds(camera, cockpit, "left_column_grip", new[] { "left_column_grip" });
            LogProjectedBounds(camera, pilotCrew, "left glove parts", new[] { "left_palm_shell", "left_knuckle_pad", "left_index_finger", "left_thumb" });
            LogProjectedBounds(camera, pilotCrew, "right glove parts", new[] { "right_palm_shell", "right_knuckle_pad", "right_index_finger", "right_thumb" });

            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string validationRoot = Directory.GetParent(projectRoot).FullName;
            string screenshotDir = Path.Combine(validationRoot, "screenshots");
            Directory.CreateDirectory(screenshotDir);
            RenderCameraVariant(camera, screenshotDir, "reference02_same_angle", new Vector3(0f, 1.170f, -0.900f), new Vector3(0f, 1.120f, 7.4f), 69f);
            RenderCameraVariant(camera, screenshotDir, "reference02_test_close_former_main", new Vector3(0f, 1.160f, -0.700f), new Vector3(0f, 1.130f, 7.4f), 66f);
            RenderCameraVariant(camera, screenshotDir, "reference02_test_high_eye", new Vector3(0f, 1.245f, -0.780f), new Vector3(0f, 1.145f, 7.4f), 66f);
            RenderCameraVariant(camera, screenshotDir, "reference02_test_high_forward", new Vector3(0f, 1.230f, -0.560f), new Vector3(0f, 1.135f, 7.4f), 66f);
            RenderCameraVariant(camera, screenshotDir, "reference02_test_back_wide", new Vector3(0f, 1.170f, -0.900f), new Vector3(0f, 1.120f, 7.4f), 69f);
            Debug.Log("Reference02 camera variant shots written under " + screenshotDir);

            Directory.CreateDirectory("Assets/ValidationScenes");
            EditorSceneManager.SaveScene(scene, "Assets/ValidationScenes/Reference02SameAngle.unity");
            AssetDatabase.SaveAssets();
        }

        private static void SetLayerRecursively(GameObject root, int layer)
        {
            foreach (var transform in root.GetComponentsInChildren<Transform>(true))
                transform.gameObject.layer = layer;
        }

        private static void HideCompositionGlass(Transform cockpitRoot)
        {
            foreach (var renderer in cockpitRoot.GetComponentsInChildren<MeshRenderer>(true))
            {
                string path = ValidationUtility.TransformPath(renderer.transform).ToLowerInvariant();
                if (path.Contains("/canopy/glazing/") || path.Contains("hud_combiner_glass"))
                    renderer.enabled = false;
            }
        }

        private static void HideCompositionHud(Transform cockpitRoot)
        {
            foreach (var renderer in cockpitRoot.GetComponentsInChildren<MeshRenderer>(true))
            {
                string path = ValidationUtility.TransformPath(renderer.transform).ToLowerInvariant();
                if (path.Contains("/cockpit/hud/") || path.Contains("hud_"))
                    renderer.enabled = false;
            }
        }

        private static void TuneValidationPreviewMaterials(GameObject root)
        {
            var tunedMaterials = new HashSet<Material>();
            int scannedMaterials = 0;
            int tunedMaterialsCount = 0;
            int luminousSkipped = 0;
            foreach (var renderer in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                string path = ValidationUtility.TransformPath(renderer.transform).ToLowerInvariant();
                bool tunnelPart = path.Contains("tunnel") || path.Contains("downstream service bay") || path.Contains("service dressing");
                bool cockpitPart = path.Contains("foreground cockpit");
                bool pilotPart = path.Contains("foreground pilot");
                bool hullPart = path.Contains("hull service wall");
                bool exteriorPart = path.Contains("floating cargo") || path.Contains("ghost ring fragment");
                if (!(tunnelPart || cockpitPart || pilotPart || hullPart || exteriorPart))
                    continue;

                foreach (var material in renderer.sharedMaterials)
                {
                    if (material == null || tunedMaterials.Contains(material))
                        continue;
                    tunedMaterials.Add(material);
                    scannedMaterials++;
                    string materialName = material.name.ToLowerInvariant();
                    bool luminous =
                        materialName.Contains("lens") ||
                        materialName.Contains("lamp") ||
                        materialName.Contains("status") ||
                        materialName.Contains("indicator") ||
                        materialName.Contains("_lit") ||
                        materialName.Contains("screen_") ||
                        materialName.Contains("hud_") ||
                        materialName.Contains("trigger");
                    if (luminous)
                    {
                        luminousSkipped++;
                        float emissiveScale = 1.0f;
                        if (materialName.Contains("console_button_green"))
                            emissiveScale = 0.42f;
                        else if (materialName.Contains("console_button_amber"))
                            emissiveScale = 0.68f;
                        else if (materialName.Contains("lamp") || materialName.Contains("lens"))
                            emissiveScale = 0.78f;
                        if (emissiveScale != 1.0f)
                        {
                            ScaleValidationEmissive(material, emissiveScale);
                            MuteValidationButtonBase(material, materialName);
                        }
                        continue;
                    }

                    float saturationScale = 0.74f;
                    float valueScale = 0.74f;
                    float metallicCap = 0.24f;
                    float smoothnessCap = 0.20f;
                    if (pilotPart)
                    {
                        saturationScale = 0.82f;
                        valueScale = 0.78f;
                        metallicCap = 0.025f;
                        smoothnessCap = 0.085f;
                    }
                    else if (tunnelPart)
                    {
                        saturationScale = 0.68f;
                        valueScale = 0.56f;
                        metallicCap = 0.055f;
                        smoothnessCap = 0.075f;
                    }
                    else if (hullPart)
                    {
                        saturationScale = 0.62f;
                        valueScale = 0.82f;
                        metallicCap = 0.16f;
                        smoothnessCap = 0.16f;
                    }
                    else if (exteriorPart)
                    {
                        saturationScale = 0.68f;
                        valueScale = 0.72f;
                        metallicCap = 0.10f;
                        smoothnessCap = 0.13f;
                    }
                    else if (cockpitPart)
                    {
                        saturationScale = 0.70f;
                        valueScale = 0.68f;
                        metallicCap = 0.24f;
                        smoothnessCap = 0.18f;
                    }

                    tunedMaterialsCount++;
                    SetValidationMetallic(material, Mathf.Min(GetValidationMetallic(material), metallicCap));
                    float hash = StableHash01(material.name);
                    float variedCap = smoothnessCap * Mathf.Lerp(0.55f, 1.15f, hash);
                    SetValidationSmoothness(material, Mathf.Min(GetValidationSmoothness(material), variedCap));
                    if (TryGetValidationBaseColor(material, out Color color))
                    {
                        Color.RGBToHSV(color, out float hue, out float saturation, out float value);
                        bool warmAccent = materialName.Contains("ochre") || materialName.Contains("yellow") || materialName.Contains("orange") || materialName.Contains("copper") || materialName.Contains("red");
                        bool ochrePaint = materialName.Contains("ochre") || materialName.Contains("yellow");
                        float localSaturationScale = warmAccent ? saturationScale * 0.58f : saturationScale;
                        float localValueScale = warmAccent ? Mathf.Max(valueScale, 0.50f) : valueScale;
                        if (ochrePaint)
                            hue += 0.018f;
                        if (tunnelPart && warmAccent)
                        {
                            localSaturationScale = saturationScale * 0.70f;
                            localValueScale = 0.56f;
                        }
                        bool exteriorIvory =
                            (materialName.Contains("mouth_") && materialName.Contains("ivory")) ||
                            materialName.Contains("tunnel_shell_ivory") ||
                            materialName.Contains("service_hatch_ivory");
                        if (tunnelPart && exteriorIvory)
                        {
                            localSaturationScale *= 0.82f;
                            localValueScale = 0.74f;
                        }
                        if (cockpitPart && (materialName.Contains("sidewall") || materialName.Contains("console_edge") || materialName.Contains("pedestal_skin")))
                        {
                            localSaturationScale *= 0.66f;
                            localValueScale *= 0.64f;
                        }
                        bool palePressureFabric =
                            materialName.Contains("glove_finger_fabric") ||
                            materialName.Contains("glove_palm_fabric") ||
                            materialName.Contains("glove_thumb_fabric") ||
                            materialName.Contains("glove_cuff_fabric") ||
                            materialName.Contains("glove_reinforced_fabric") ||
                            materialName.Contains("suit_fabric_ivory") ||
                            materialName.Contains("suit_armor_ivory");
                        if (palePressureFabric)
                        {
                            localSaturationScale *= 0.82f;
                            localValueScale *= 0.70f;
                        }
                        float piecelessValueVariation = Mathf.Lerp(0.94f, 1.06f, StableHash01(materialName + "/value"));
                        Color muted = Color.HSVToRGB(hue, saturation * localSaturationScale, value * localValueScale * piecelessValueVariation);
                        muted.a = color.a;
                        SetValidationBaseColor(material, muted);
                    }
                }
            }
            int piecewiseVariants = ApplyPiecewiseValidationVariation(root);
            Debug.Log("Reference02 validation preview material tuning scanned " + scannedMaterials + " shared materials, tuned " + tunedMaterialsCount + ", skipped luminous " + luminousSkipped + ", piecewise variants " + piecewiseVariants);
        }

        private static int ApplyPiecewiseValidationVariation(GameObject root)
        {
            int variantCount = 0;
            foreach (var renderer in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                string path = ValidationUtility.TransformPath(renderer.transform).ToLowerInvariant();
                bool applicable =
                    path.Contains("foreground cockpit") ||
                    path.Contains("foreground pilot") ||
                    path.Contains("hull service wall") ||
                    path.Contains("tunnel") ||
                    path.Contains("service dressing") ||
                    path.Contains("downstream service bay");
                if (!applicable)
                    continue;

                Material[] sourceMaterials = renderer.sharedMaterials;
                if (sourceMaterials == null || sourceMaterials.Length == 0)
                    continue;
                Material[] variedMaterials = new Material[sourceMaterials.Length];
                bool changed = false;
                for (int i = 0; i < sourceMaterials.Length; i++)
                {
                    Material source = sourceMaterials[i];
                    variedMaterials[i] = source;
                    if (source == null)
                        continue;
                    string materialName = source.name.ToLowerInvariant();
                    bool luminous =
                        materialName.Contains("lens") ||
                        materialName.Contains("lamp") ||
                        materialName.Contains("status") ||
                        materialName.Contains("indicator") ||
                        materialName.Contains("_lit") ||
                        materialName.Contains("screen_") ||
                        materialName.Contains("hud_") ||
                        materialName.Contains("trigger") ||
                        materialName.Contains("glass");
                    if (luminous || !HasValidationBaseColor(source))
                        continue;

                    float hash = StableHash01(path + "/" + i);
                    var copy = new Material(source);
                    Color color = GetValidationBaseColor(copy);
                    Color.RGBToHSV(color, out float hue, out float saturation, out float value);
                    bool pressureFabric =
                        materialName.Contains("glove_") ||
                        materialName.Contains("suit_fabric") ||
                        materialName.Contains("suit_armor") ||
                        materialName.Contains("wrist_");
                    float valueVariation = pressureFabric
                        ? Mathf.Lerp(0.95f, 1.045f, hash)
                        : Mathf.Lerp(0.82f, 1.10f, hash);
                    float saturationVariation = pressureFabric
                        ? Mathf.Lerp(0.96f, 1.02f, StableHash01(path + "/sat" + i))
                        : Mathf.Lerp(0.84f, 1.04f, StableHash01(path + "/sat" + i));
                    Color varied = Color.HSVToRGB(hue, saturation * saturationVariation, value * valueVariation);
                    varied.a = color.a;
                    SetValidationBaseColor(copy, varied);
                    SetValidationSmoothness(copy, Mathf.Max(0.015f, GetValidationSmoothness(copy) * Mathf.Lerp(0.70f, 1.30f, StableHash01(path + "/smooth" + i))));
                    variedMaterials[i] = copy;
                    changed = true;
                    variantCount++;
                }
                if (changed)
                    renderer.sharedMaterials = variedMaterials;
            }
            return variantCount;
        }

        private static void MuteValidationButtonBase(Material material, string materialName)
        {
            Color baseColor;
            if (material.HasProperty("baseColorFactor"))
                baseColor = material.GetColor("baseColorFactor");
            else if (material.HasProperty("_BaseColor"))
                baseColor = material.GetColor("_BaseColor");
            else if (material.HasProperty("_Color"))
                baseColor = material.GetColor("_Color");
            else
                return;
            Color.RGBToHSV(baseColor, out float hue, out float saturation, out float value);
            if (materialName.Contains("console_button_green"))
            {
                saturation *= 0.34f;
                value *= 0.48f;
            }
            else if (materialName.Contains("console_button_amber"))
            {
                saturation *= 0.48f;
                value *= 0.62f;
            }
            else if (materialName.Contains("roof_lamp_amber"))
            {
                saturation *= 0.42f;
                value *= 0.55f;
            }
            Color muted = Color.HSVToRGB(hue, saturation, value);
            muted.a = baseColor.a;
            if (material.HasProperty("baseColorFactor"))
                material.SetColor("baseColorFactor", muted);
            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", muted);
            if (material.HasProperty("_Color"))
                material.SetColor("_Color", muted);
        }

        private static void ScaleValidationEmissive(Material material, float scale)
        {
            if (material.HasProperty("emissiveFactor"))
                material.SetColor("emissiveFactor", material.GetColor("emissiveFactor") * scale);
            if (material.HasProperty("_EmissionColor"))
                material.SetColor("_EmissionColor", material.GetColor("_EmissionColor") * scale);
        }

        private static bool HasValidationBaseColor(Material material)
        {
            return material.HasProperty("baseColorFactor") || material.HasProperty("_BaseColor") || material.HasProperty("_Color");
        }

        private static bool TryGetValidationBaseColor(Material material, out Color color)
        {
            if (material.HasProperty("baseColorFactor"))
            {
                color = material.GetColor("baseColorFactor");
                return true;
            }
            if (material.HasProperty("_BaseColor"))
            {
                color = material.GetColor("_BaseColor");
                return true;
            }
            if (material.HasProperty("_Color"))
            {
                color = material.GetColor("_Color");
                return true;
            }
            color = Color.white;
            return false;
        }

        private static Color GetValidationBaseColor(Material material)
        {
            return TryGetValidationBaseColor(material, out Color color) ? color : Color.white;
        }

        private static void SetValidationBaseColor(Material material, Color color)
        {
            if (material.HasProperty("baseColorFactor"))
                material.SetColor("baseColorFactor", color);
            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Color"))
                material.SetColor("_Color", color);
        }

        private static float GetValidationMetallic(Material material)
        {
            if (material.HasProperty("metallicFactor"))
                return material.GetFloat("metallicFactor");
            if (material.HasProperty("_Metallic"))
                return material.GetFloat("_Metallic");
            return 0.0f;
        }

        private static void SetValidationMetallic(Material material, float value)
        {
            if (material.HasProperty("metallicFactor"))
                material.SetFloat("metallicFactor", value);
            if (material.HasProperty("_Metallic"))
                material.SetFloat("_Metallic", value);
        }

        private static float GetValidationSmoothness(Material material)
        {
            if (material.HasProperty("roughnessFactor"))
                return 1.0f - material.GetFloat("roughnessFactor");
            if (material.HasProperty("_Smoothness"))
                return material.GetFloat("_Smoothness");
            return 0.0f;
        }

        private static void SetValidationSmoothness(Material material, float value)
        {
            value = Mathf.Clamp01(value);
            if (material.HasProperty("roughnessFactor"))
                material.SetFloat("roughnessFactor", 1.0f - value);
            if (material.HasProperty("_Smoothness"))
                material.SetFloat("_Smoothness", value);
        }

        private static Vector3 FrontSpherePoint(Vector3 center, float radius, float x, float y)
        {
            float dx = x - center.x;
            float dy = y - center.y;
            float remaining = radius * radius - dx * dx - dy * dy;
            return new Vector3(x, y, center.z - Mathf.Sqrt(Mathf.Max(0.0f, remaining)));
        }

        private static GameObject CreateGeometricCloudPatch(
            Transform parent,
            string name,
            Vector3 sphereCenter,
            float sphereRadius,
            float centerX,
            float centerY,
            float length,
            float width,
            float phase,
            float sizeScale,
            Material material)
        {
            const int segments = 18;
            var cloud = new GameObject(name);
            cloud.transform.SetParent(parent, false);
            var filter = cloud.AddComponent<MeshFilter>();
            var renderer = cloud.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;

            var vertices = new Vector3[(segments + 1) * 2];
            var triangles = new List<int>();
            for (int i = 0; i <= segments; i++)
            {
                float u = i / (float)segments;
                float t = u * 2f - 1f;
                float taper = Mathf.Pow(Mathf.Max(Mathf.Sin(u * Mathf.PI), 0.0001f), 0.62f);
                float centerline = centerY +
                    Mathf.Sin(t * 2.1f + phase) * width * 0.22f +
                    t * width * 0.12f;
                float widthVariation = 0.82f +
                    Mathf.Sin(t * 5.3f + phase * 1.7f) * 0.16f +
                    Mathf.Sin(t * 9.1f + phase * 0.8f) * 0.07f;
                float halfWidth = Mathf.Max(0.012f, width * sizeScale * taper * widthVariation);
                float x = centerX + t * length * 0.5f + Mathf.Sin(t * 3.0f + phase) * width * 0.055f;
                float yUpper = centerline + halfWidth;
                float yLower = centerline - halfWidth * 0.72f;
                Vector3 upper = FrontSpherePoint(sphereCenter, sphereRadius, x, yUpper);
                Vector3 lower = FrontSpherePoint(sphereCenter, sphereRadius, x, yLower);
                upper += (upper - sphereCenter).normalized * 0.085f;
                lower += (lower - sphereCenter).normalized * 0.085f;
                vertices[i * 2] = upper;
                vertices[i * 2 + 1] = lower;
                if (i < segments)
                {
                    int a = i * 2;
                    int b = a + 1;
                    int c = a + 2;
                    int d = a + 3;
                    triangles.Add(a); triangles.Add(c); triangles.Add(b);
                    triangles.Add(b); triangles.Add(c); triangles.Add(d);
                    triangles.Add(a); triangles.Add(b); triangles.Add(c);
                    triangles.Add(b); triangles.Add(d); triangles.Add(c);
                }
            }
            var mesh = new Mesh { name = name + " mesh" };
            mesh.vertices = vertices;
            mesh.triangles = triangles.ToArray();
            mesh.RecalculateBounds();
            filter.sharedMesh = mesh;
            return cloud;
        }

        private static GameObject CreateAtmosphereBand(
            Transform parent,
            string name,
            Vector3 center,
            Vector3 viewNormal,
            float innerRadius,
            float outerRadius,
            int segments,
            Material material)
        {
            var band = new GameObject(name);
            band.transform.SetParent(parent, false);
            band.transform.position = center;
            var filter = band.AddComponent<MeshFilter>();
            var renderer = band.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;

            viewNormal.Normalize();
            Vector3 tangent = Vector3.Cross(Vector3.up, viewNormal);
            if (tangent.sqrMagnitude < 0.0001f)
                tangent = Vector3.Cross(Vector3.right, viewNormal);
            tangent.Normalize();
            Vector3 bitangent = Vector3.Cross(viewNormal, tangent).normalized;

            var vertices = new Vector3[(segments + 1) * 2];
            var triangles = new List<int>();
            for (int i = 0; i <= segments; i++)
            {
                float angle = Mathf.PI * 2f * i / segments;
                Vector3 direction = tangent * Mathf.Cos(angle) + bitangent * Mathf.Sin(angle);
                vertices[i * 2] = direction * innerRadius;
                vertices[i * 2 + 1] = direction * outerRadius;
                if (i < segments)
                {
                    int a = i * 2;
                    int b = a + 1;
                    int c = a + 2;
                    int d = a + 3;
                    triangles.Add(a); triangles.Add(c); triangles.Add(b);
                    triangles.Add(b); triangles.Add(c); triangles.Add(d);
                    triangles.Add(a); triangles.Add(b); triangles.Add(c);
                    triangles.Add(b); triangles.Add(d); triangles.Add(c);
                }
            }
            var mesh = new Mesh { name = name + " mesh" };
            mesh.vertices = vertices;
            mesh.triangles = triangles.ToArray();
            mesh.RecalculateBounds();
            filter.sharedMesh = mesh;
            return band;
        }

        private static float StableHash01(string value)
        {
            unchecked
            {
                uint hash = 2166136261u;
                foreach (char c in value)
                {
                    hash ^= c;
                    hash *= 16777619u;
                }
                return (hash & 0x00ffffff) / 16777215.0f;
            }
        }

        private static Material MakeTransparentUnlitValidationMaterial(string name, Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null)
                shader = Shader.Find("Unlit/Transparent");
            var material = new Material(shader) { name = name };
            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Color"))
                material.SetColor("_Color", color);
            if (material.HasProperty("_Surface"))
                material.SetFloat("_Surface", 1.0f);
            if (material.HasProperty("_Blend"))
                material.SetFloat("_Blend", 0.0f);
            if (material.HasProperty("_SrcBlend"))
                material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            if (material.HasProperty("_DstBlend"))
                material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            if (material.HasProperty("_SrcBlendAlpha"))
                material.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
            if (material.HasProperty("_DstBlendAlpha"))
                material.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            if (material.HasProperty("_ZWrite"))
                material.SetFloat("_ZWrite", 0.0f);
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.renderQueue = (int)RenderQueue.Transparent;
            return material;
        }

        private static Material MakeTransparentValidationMaterial(string name, Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                shader = Shader.Find("Standard");
            var material = new Material(shader) { name = name };
            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Color"))
                material.SetColor("_Color", color);
            if (material.HasProperty("_Surface"))
                material.SetFloat("_Surface", 1.0f);
            if (material.HasProperty("_Blend"))
                material.SetFloat("_Blend", 0.0f);
            if (material.HasProperty("_SrcBlend"))
                material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            if (material.HasProperty("_DstBlend"))
                material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            if (material.HasProperty("_ZWrite"))
                material.SetFloat("_ZWrite", 0.0f);
            if (material.HasProperty("_Metallic"))
                material.SetFloat("_Metallic", 0.0f);
            if (material.HasProperty("_Smoothness"))
                material.SetFloat("_Smoothness", 0.04f);
            material.SetOverrideTag("RenderType", "Transparent");
            material.renderQueue = (int)RenderQueue.Transparent;
            return material;
        }

        private static void LogProjectedBounds(Camera camera, GameObject root, string label, string[] keywords)
        {
            if (!ValidationUtility.TryGetKeywordBounds(root, keywords, false, out Bounds bounds, out int matched))
            {
                Debug.Log("Reference02 projection " + label + ": no matching renderers");
                return;
            }
            Vector3 min = bounds.min;
            Vector3 max = bounds.max;
            float minX = float.PositiveInfinity;
            float minY = float.PositiveInfinity;
            float maxX = float.NegativeInfinity;
            float maxY = float.NegativeInfinity;
            float nearestDepth = float.PositiveInfinity;
            for (int xi = 0; xi < 2; xi++)
            for (int yi = 0; yi < 2; yi++)
            for (int zi = 0; zi < 2; zi++)
            {
                Vector3 corner = new Vector3(xi == 0 ? min.x : max.x, yi == 0 ? min.y : max.y, zi == 0 ? min.z : max.z);
                Vector3 viewport = camera.WorldToViewportPoint(corner);
                minX = Mathf.Min(minX, viewport.x);
                maxX = Mathf.Max(maxX, viewport.x);
                minY = Mathf.Min(minY, viewport.y);
                maxY = Mathf.Max(maxY, viewport.y);
                nearestDepth = Mathf.Min(nearestDepth, viewport.z);
            }
            Vector3 centerViewport = camera.WorldToViewportPoint(bounds.center);
            Debug.Log(
                "Reference02 projection " + label +
                " matched=" + matched +
                " worldMin=" + ValidationUtility.Vec(min) +
                " worldMax=" + ValidationUtility.Vec(max) +
                " centerViewport=" + ValidationUtility.Vec(centerViewport) +
                " viewportX=[" + ValidationUtility.F(minX) + "," + ValidationUtility.F(maxX) + "]" +
                " viewportY=[" + ValidationUtility.F(minY) + "," + ValidationUtility.F(maxY) + "]" +
                " nearestDepth=" + ValidationUtility.F(nearestDepth));
        }

        private static void RenderCameraVariant(Camera camera, string screenshotDir, string name, Vector3 position, Vector3 target, float fov)
        {
            camera.fieldOfView = fov;
            camera.transform.position = position;
            camera.transform.LookAt(target);
            string output = Path.Combine(screenshotDir, name + ".png");
            RenderWide(camera, output);
            Debug.Log("Reference02 variant " + name + " camera=" + ValidationUtility.Vec(position) + " target=" + ValidationUtility.Vec(target) + " fov=" + ValidationUtility.F(fov));
        }

        private static GameObject LoadPrefab(string name)
        {
            string path = "Assets/ValidationContent/GLB/" + name + ".glb";
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
                throw new InvalidDataException("could not load imported GLB prefab: " + path);
            return prefab;
        }

        private static void KeepOnlyHullId(Transform root)
        {
            Transform hullId = FindRecursive(root, "hull_id");
            if (hullId == null)
                throw new InvalidDataException("gf731_wayfinding_kit does not contain hull_id hierarchy");
            foreach (var renderer in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (!IsSameOrDescendant(renderer.transform, hullId))
                    renderer.enabled = false;
            }
        }

        private static Transform FindRecursive(Transform root, string exactName)
        {
            if (root.name == exactName)
                return root;
            for (int i = 0; i < root.childCount; i++)
            {
                var result = FindRecursive(root.GetChild(i), exactName);
                if (result != null)
                    return result;
            }
            return null;
        }

        private static bool IsSameOrDescendant(Transform transform, Transform ancestor)
        {
            var current = transform;
            while (current != null)
            {
                if (current == ancestor)
                    return true;
                current = current.parent;
            }
            return false;
        }

        private static void MakeStencilText(GameObject parent, string text, Vector3 center, float cell, float depth)
        {
            float advance = cell * 6.0f;
            float width = advance * text.Length - cell;
            float z0 = center.z - width * 0.5f;
            var material = MakeUnlitMaterial("black stencil hull paint", new Color(0.018f, 0.021f, 0.021f, 1f));
            for (int characterIndex = 0; characterIndex < text.Length; characterIndex++)
            {
                string[] rows = StencilRows(text[characterIndex]);
                for (int row = 0; row < rows.Length; row++)
                {
                    for (int column = 0; column < rows[row].Length; column++)
                    {
                        if (rows[row][column] != '1')
                            continue;
                        var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        box.name = "GF731 stencil bar " + characterIndex + "_" + row + "_" + column;
                        box.transform.SetParent(parent.transform, false);
                        box.transform.localPosition = new Vector3(
                            center.x,
                            center.y + (3.0f - row) * cell,
                            z0 - characterIndex * advance - column * cell);
                        box.transform.localScale = new Vector3(depth, cell * 0.82f, cell * 0.82f);
                        box.GetComponent<MeshRenderer>().sharedMaterial = material;
                    }
                }
            }
        }

        private static string[] StencilRows(char character)
        {
            switch (character)
            {
                case 'G': return new[] { "01110", "10001", "10000", "10111", "10001", "10001", "01110" };
                case 'F': return new[] { "11111", "10000", "10000", "11110", "10000", "10000", "10000" };
                case '7': return new[] { "11111", "00001", "00010", "00100", "01000", "01000", "01000" };
                case '3': return new[] { "11110", "00001", "00001", "01110", "00001", "00001", "11110" };
                case '1': return new[] { "00100", "01100", "00100", "00100", "00100", "00100", "01110" };
                case '-': return new[] { "00000", "00000", "00000", "01110", "00000", "00000", "00000" };
                default: return new[] { "00000", "00000", "00000", "00000", "00000", "00000", "00000" };
            }
        }

        private static GameObject MakeBox(GameObject parent, string name, Vector3 localCenter, Vector3 size, Color color, float metallic, float smoothness)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(parent.transform, false);
            box.transform.localPosition = localCenter;
            box.transform.localScale = size;
            box.GetComponent<MeshRenderer>().sharedMaterial = ValidationUtility.MakeMaterial(name + " material", color, metallic, smoothness);
            return box;
        }

        private static Material MakeUnlitMaterial(string name, Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null)
                shader = Shader.Find("Unlit/Color");
            var material = new Material(shader) { name = name };
            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Color"))
                material.SetColor("_Color", color);
            return material;
        }

        private static void RenderWide(Camera camera, string outputPath)
        {
            var rt = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32)
            {
                antiAliasing = 4,
                name = "reference02_same_angle_rt"
            };
            rt.Create();
            RenderTexture previousActive = RenderTexture.active;
            RenderTexture previousTarget = camera.targetTexture;
            try
            {
                camera.targetTexture = rt;
                camera.Render();
                camera.Render();
                RenderTexture.active = rt;
                var texture = new Texture2D(Width, Height, TextureFormat.RGB24, false, false);
                texture.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
                texture.Apply();
                File.WriteAllBytes(outputPath, texture.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(texture);
            }
            finally
            {
                camera.targetTexture = previousTarget;
                RenderTexture.active = previousActive;
                rt.Release();
                UnityEngine.Object.DestroyImmediate(rt);
            }
        }
    }
}
