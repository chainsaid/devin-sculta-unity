using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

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
            ConfigureCompositionGlass(cockpit.transform);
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
            var cameraData = camera.GetComponent<UniversalAdditionalCameraData>();
            if (cameraData == null)
                cameraData = camera.gameObject.AddComponent<UniversalAdditionalCameraData>();
            cameraData.renderPostProcessing = true;
            CreateReference02PostVolume(root);
            camera.fieldOfView = 69f;
            camera.nearClipPlane = 0.012f;
            camera.farClipPlane = 80f;
            camera.backgroundColor = new Color(0.002f, 0.004f, 0.009f, 1.0f);
            camera.transform.position = new Vector3(0f, 1.170f, -0.900f);
            camera.transform.LookAt(new Vector3(0f, 1.120f, 7.4f));

            // Docking mouth and receding modular tunnel. The tunnel centerline is deliberately
            // close to pilot eye height, as in the reference composition.
            var dockingRing = ValidationUtility.InstantiateAsset(tunnelRingPrefab, root, "docking mouth ring", new Vector3(0f, 1.30f, 5.90f));
            SetLayerRecursively(dockingRing, 12);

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
            SetLayerRecursively(mouthCollar, 12);
            LogProjectedBounds(camera, mouthCollar, "mouth hanging cables", new[] { "damage_hanging_black_cable", "damage_hanging_red_cable" });
            LogProjectedBounds(camera, mouthCollar, "mouth hanging insulation", new[] { "damage_hanging_insulation_tongue" });
            for (int i = 0; i < 15; i++)
            {
                var tunnelMidsection = ValidationUtility.InstantiateAsset(
                    tunnelMidPrefab,
                    root,
                    "receding tunnel midsection " + i,
                    new Vector3(0f, 1.30f, 6.88f + i * 0.98f));
                SetLayerRecursively(tunnelMidsection, 10);
            }

            // Construction/service dressing tiles overlay every midsection as a modular kit.
            // Validation-only visibility masks put pipes, trays, ducts, walkway sections and
            // patch panels in deliberately staggered runs so their continuous service lines
            // interrupt the otherwise exact concentric hoop cadence.
            for (int moduleIndex = 0; moduleIndex < 15; moduleIndex++)
            {
                var serviceDressing = ValidationUtility.InstantiateAsset(
                    serviceDressingPrefab,
                    root,
                    "modular tunnel service dressing " + moduleIndex,
                    new Vector3(0f, 1.30f, 6.88f + moduleIndex * 0.98f));
                SetLayerRecursively(serviceDressing, 10);
                ApplyTunnelDressingVariant(serviceDressing, moduleIndex);
            }

            // Practical lights inside the tunnel: alternating warm/cool small sources create the
            // receding ring cadence that the static emissive lenses only identify geometrically.
            for (int i = 0; i < 8; i++)
            {
                float z = 6.55f + i * 1.72f + Mathf.Lerp(-0.14f, 0.14f, StableHash01("tunnel practical z " + i));
                bool cool = i % 3 == 2;
                Color color = cool ? new Color(0.36f, 0.56f, 1.0f) : new Color(1.0f, 0.54f, 0.22f);
                float leftJitter = Mathf.Lerp(0.72f, 1.32f, StableHash01("tunnel practical left intensity " + i));
                float rightJitter = Mathf.Lerp(0.70f, 1.28f, StableHash01("tunnel practical right intensity " + i));
                if (i == 4)
                    leftJitter *= 0.48f;
                if (i == 6)
                    rightJitter *= 0.58f;
                float leftIntensity = (cool ? 0.50f : 0.34f) * leftJitter;
                float rightIntensity = (cool ? 0.40f : 0.27f) * rightJitter;
                float leftRadius = Mathf.Lerp(2.85f, 3.55f, StableHash01("tunnel practical left radius " + i));
                float rightRadius = Mathf.Lerp(2.75f, 3.45f, StableHash01("tunnel practical right radius " + i));
                float leftX = -1.45f + Mathf.Lerp(-0.09f, 0.07f, StableHash01("tunnel practical left x " + i));
                float rightX = 1.45f + Mathf.Lerp(-0.07f, 0.09f, StableHash01("tunnel practical right x " + i));
                float lightY = 2.42f + Mathf.Lerp(-0.08f, 0.08f, StableHash01("tunnel practical y " + i));
                ValidationUtility.AddPointLight(root, "tunnel practical left " + i, new Vector3(leftX, lightY, z), leftRadius, leftIntensity, color, i % 3 == 0);
                ValidationUtility.AddPointLight(root, "tunnel practical right " + i, new Vector3(rightX, lightY, z + 0.48f), rightRadius, rightIntensity, color);
            }
            ValidationUtility.AddPointLight(root, "far tunnel amber glow", new Vector3(0f, 0.75f, 19.6f), 5.8f, 1.35f, new Color(1.0f, 0.48f, 0.20f));
            for (int deckLightIndex = 0; deckLightIndex < 5; deckLightIndex++)
            {
                float deckZ = 7.65f + deckLightIndex * 2.45f;
                ValidationUtility.AddPointLight(
                    root,
                    "transfer deck warm practical " + deckLightIndex,
                    new Vector3(deckLightIndex % 2 == 0 ? -0.42f : 0.42f, 0.73f, deckZ),
                    2.35f,
                    0.24f * Mathf.Lerp(0.72f, 1.34f, StableHash01("transfer deck practical intensity " + deckLightIndex)),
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
            hullWall.transform.localScale = Vector3.one * 1.18f;
            SetLayerRecursively(hullWall, 11);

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
            var earthMaterial = ValidationUtility.MakeMaterial(
                "earth blue composition material",
                Color.white,
                0.0f,
                0.05f);
            if (earthMaterial.HasProperty("_BaseMap"))
                earthMaterial.SetTexture("_BaseMap", CreateValidationEarthTexture());
            if (earthMaterial.HasProperty("_BaseMap_ST"))
                earthMaterial.SetVector("_BaseMap_ST", new Vector4(1f, 1f, 0.47f, 0f));
            earth.GetComponent<MeshRenderer>().sharedMaterial = earthMaterial;
            LogEarthViewUv(earth);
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
            float[] atmosphereAlpha = { 0.110f, 0.045f, 0.018f };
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
                new Color(0.56f, 0.72f, 0.86f, 0.004f));
            var cloudInnerMaterial = MakeTransparentUnlitValidationMaterial(
                "earth cirrus inner validation material",
                new Color(0.76f, 0.86f, 0.94f, 0.008f));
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
            sun.cullingMask = ~((1 << 8) | (1 << 9) | (1 << 10) | (1 << 11) | (1 << 12));
            RenderSettings.sun = sun;

            var fillGo = new GameObject("cool space fill");
            fillGo.transform.SetParent(root.transform, false);
            var fill = fillGo.AddComponent<Light>();
            fill.type = LightType.Directional;
            fill.color = new Color(0.34f, 0.48f, 0.78f, 1.0f);
            fill.intensity = 0.24f;
            fill.shadows = LightShadows.None;
            fillGo.transform.rotation = Quaternion.Euler(18f, 128f, 0f);
            fill.cullingMask = ~((1 << 8) | (1 << 9) | (1 << 10) | (1 << 11) | (1 << 12));

            // Soft validation-only hull key: the production wall's inward face is otherwise
            // nearly edge-on to the exterior sun. This light exists only to expose the physical
            // seams/text in the validation composition; final cinematic lighting is downstream.
            var hullFillGo = new GameObject("right hull validation soft key");
            hullFillGo.transform.SetParent(root.transform, false);
            var hullFill = hullFillGo.AddComponent<Light>();
            hullFill.type = LightType.Directional;
            hullFill.color = new Color(1.0f, 0.88f, 0.72f, 1.0f);
            hullFill.intensity = 1.72f;
            hullFill.shadows = LightShadows.Soft;
            hullFill.shadowStrength = 0.35f;
            hullFillGo.transform.rotation = Quaternion.Euler(14f, 72f, 0f);

            hullFill.cullingMask = 1 << 11;
            var hullUpperKey = ValidationUtility.AddPointLight(root, "right hull upper validation falloff key", new Vector3(1.85f, 3.10f, 5.25f), 5.4f, 0.88f, new Color(1.0f, 0.82f, 0.60f));
            hullUpperKey.cullingMask = 1 << 11;
            var hullDownstreamKey = ValidationUtility.AddPointLight(root, "right hull downstream validation falloff key", new Vector3(2.15f, 1.55f, 9.10f), 5.8f, 0.34f, new Color(0.78f, 0.86f, 1.0f));
            hullDownstreamKey.cullingMask = 1 << 11;

            // Dedicated exterior mouth key. The collar/ring need hard sunlit contrast like the
            // reference mouth, while the tunnel interior remains on its separate warmer/cooler layer.
            var mouthKeyGo = new GameObject("docking mouth exterior validation key");
            mouthKeyGo.transform.SetParent(root.transform, false);
            var mouthKey = mouthKeyGo.AddComponent<Light>();
            mouthKey.type = LightType.Directional;
            mouthKey.color = new Color(1.0f, 0.82f, 0.58f, 1.0f);
            mouthKey.intensity = 2.00f;
            mouthKey.shadows = LightShadows.Soft;
            mouthKey.shadowStrength = 0.68f;
            mouthKeyGo.transform.rotation = Quaternion.Euler(31f, -44f, 7f);
            mouthKey.cullingMask = 1 << 12;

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
            tunnelKey.intensity = 0.52f;
            tunnelKey.shadows = LightShadows.Soft;
            tunnelKey.shadowStrength = 0.58f;
            tunnelKeyGo.transform.rotation = Quaternion.Euler(24f, -38f, 0f);
            tunnelKey.cullingMask = 1 << 10;

            var earthSunGo = new GameObject("earth limb directional validation key");
            earthSunGo.transform.SetParent(root.transform, false);
            var earthSun = earthSunGo.AddComponent<Light>();
            earthSun.type = LightType.Directional;
            earthSun.color = new Color(0.24f, 0.44f, 1.0f, 1.0f);
            earthSun.intensity = 1.40f;
            earthSun.shadows = LightShadows.None;
            earthSunGo.transform.rotation = Quaternion.LookRotation(-earthViewNormal);
            earthSun.cullingMask = 1 << 8;
            var earthKey = ValidationUtility.AddPointLight(root, "earth limb cool validation key", new Vector3(-2.2f, -3.1f, 2.5f), 30f, 1.45f, new Color(0.10f, 0.34f, 1.0f));
            earthKey.cullingMask = 1 << 8;

            ValidationUtility.AddPointLight(root, "left console amber practical", new Vector3(-0.50f, 0.95f, 0.08f), 0.58f, 0.13f, new Color(1.0f, 0.50f, 0.20f));
            ValidationUtility.AddPointLight(root, "right console amber practical", new Vector3(0.50f, 0.95f, 0.08f), 0.58f, 0.11f, new Color(1.0f, 0.50f, 0.20f));
            ValidationUtility.AddPointLight(root, "central screen green spill", new Vector3(0f, 0.94f, 0.02f), 0.30f, 0.0f, new Color(0.05f, 0.65f, 0.28f));
            ValidationUtility.AddPointLight(root, "canopy overhead warm practical", new Vector3(0f, 1.68f, 0.10f), 0.82f, 0.07f, new Color(1.0f, 0.56f, 0.24f));

            TuneValidationPreviewMaterials(root);
            ApplyTunnelLampLensVariation(root);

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

        private static void ApplyTunnelDressingVariant(GameObject dressing, int moduleIndex)
        {
            int[] pipeModules = { 0, 1, 2, 4, 5, 6, 8, 9, 11, 12, 13 };
            int[] cableTrayModules = { 1, 2, 3, 5, 6, 8, 9, 10, 12, 13 };
            int[] ductModules = { 0, 1, 3, 4, 5, 7, 8, 10, 11, 13, 14 };
            int[] walkwayModules = { 2, 3, 4, 7, 8, 11, 12 };
            int[] patchModules = { 0, 3, 5, 8, 10, 13 };
            int[] floorModules = { 0, 2, 4, 6, 8, 10, 12, 14 };
            int[] workLightModules = { 0, 1, 2, 4, 5, 7, 8, 9, 11, 12, 14 };
            int[] diagnosticDropModules = { 1, 6, 10 };
            int[] airLineDropModules = { 3, 8, 12 };
            int[] looseLoopModules = { 5, 11 };
            foreach (var renderer in dressing.GetComponentsInChildren<MeshRenderer>(true))
            {
                string path = ValidationUtility.TransformPath(renderer.transform).ToLowerInvariant();
                bool visible = true;
                if (path.Contains("/dressing/cable_tray/diagnostic_drop"))
                    visible = ModuleIn(diagnosticDropModules, moduleIndex);
                else if (path.Contains("/dressing/cable_tray/loose_loop"))
                    visible = ModuleIn(looseLoopModules, moduleIndex);
                else if (path.Contains("/dressing/cable_tray/"))
                    visible = ModuleIn(cableTrayModules, moduleIndex);
                else if (path.Contains("/dressing/service_duct/temporary_drop"))
                    visible = ModuleIn(airLineDropModules, moduleIndex);
                else if (path.Contains("/dressing/service_duct/"))
                    visible = ModuleIn(ductModules, moduleIndex);
                else if (path.Contains("/dressing/pipes/"))
                    visible = ModuleIn(pipeModules, moduleIndex);
                else if (path.Contains("/dressing/walkway/"))
                    visible = ModuleIn(walkwayModules, moduleIndex);
                else if (path.Contains("/dressing/patch_panels/"))
                    visible = ModuleIn(patchModules, moduleIndex);
                else if (path.Contains("/dressing/floor/"))
                    visible = ModuleIn(floorModules, moduleIndex);
                else if (path.Contains("/dressing/work_lights/"))
                    visible = ModuleIn(workLightModules, moduleIndex);
                renderer.enabled = visible;
            }
            RotateNamedDressingGroup(dressing, "pipes", Mathf.Lerp(-1.8f, 1.8f, StableHash01("dressing pipe rotation " + moduleIndex)));
            RotateNamedDressingGroup(dressing, "cable_tray", Mathf.Lerp(-2.2f, 2.2f, StableHash01("dressing tray rotation " + moduleIndex)));
            RotateNamedDressingGroup(dressing, "service_duct", Mathf.Lerp(-1.4f, 1.4f, StableHash01("dressing duct rotation " + moduleIndex)));
        }

        private static void RotateNamedDressingGroup(GameObject dressing, string groupName, float degrees)
        {
            foreach (var transform in dressing.GetComponentsInChildren<Transform>(true))
            {
                if (transform.name != groupName)
                    continue;
                transform.localRotation = Quaternion.Euler(0f, 0f, degrees) * transform.localRotation;
                return;
            }
        }

        private static bool ModuleIn(int[] modules, int moduleIndex)
        {
            return Array.IndexOf(modules, moduleIndex) >= 0;
        }

        private static float TunnelModuleValueScale(string path)
        {
            const string marker = "receding tunnel midsection ";
            int start = path.IndexOf(marker, StringComparison.Ordinal);
            if (start < 0)
                return 1.0f;
            start += marker.Length;
            int end = path.IndexOf('/', start);
            string token = end > start ? path.Substring(start, end - start) : path.Substring(start);
            if (!int.TryParse(token, out int moduleIndex))
                return 1.0f;
            return Mathf.Lerp(0.90f, 1.08f, StableHash01("tunnel module tint " + moduleIndex));
        }

        private static void ApplyTunnelLampLensVariation(GameObject root)
        {
            int variedLenses = 0;
            foreach (var renderer in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                string path = ValidationUtility.TransformPath(renderer.transform).ToLowerInvariant();
                if (!path.Contains("receding tunnel midsection") && !path.Contains("modular tunnel service dressing"))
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
                    bool variableLens =
                        materialName.Contains("mid_lamp_lens") ||
                        materialName.Contains("mid_inspection_strip") ||
                        materialName.Contains("mid_floor_work_lens") ||
                        materialName.Contains("mid_transfer_edge_lens") ||
                        materialName.Contains("dressing_work_lens");
                    if (!variableLens)
                        continue;
                    var copy = new Material(source);
                    float scale = Mathf.Lerp(0.58f, 1.28f, StableHash01(path + "/lens" + i));
                    if (StableHash01(path + "/lensdrop" + i) < 0.075f)
                        scale *= 0.22f;
                    ScaleValidationEmissive(copy, scale);
                    variedMaterials[i] = copy;
                    changed = true;
                    variedLenses++;
                }
                if (changed)
                    renderer.sharedMaterials = variedMaterials;
            }
            Debug.Log("Reference02 validation tunnel lamp lens variations " + variedLenses);
        }

        private static void LogEarthViewUv(GameObject earth)
        {
            var filter = earth.GetComponent<MeshFilter>();
            if (filter == null || filter.sharedMesh == null)
                return;
            Vector3 viewDirection = (new Vector3(0f, 1.170f, -0.900f) - earth.transform.position).normalized;
            Vector3[] vertices = filter.sharedMesh.vertices;
            Vector2[] uvs = filter.sharedMesh.uv;
            int best = -1;
            float bestDot = -1f;
            for (int i = 0; i < vertices.Length && i < uvs.Length; i++)
            {
                float dot = Vector3.Dot(vertices[i].normalized, viewDirection);
                if (dot > bestDot)
                {
                    bestDot = dot;
                    best = i;
                }
            }
            if (best >= 0)
                Debug.Log("Reference02 earth camera-facing uv approximately " + uvs[best] + " vertex " + vertices[best]);
        }

        private static void ConfigureCompositionGlass(Transform cockpitRoot)
        {
            foreach (var renderer in cockpitRoot.GetComponentsInChildren<MeshRenderer>(true))
            {
                string path = ValidationUtility.TransformPath(renderer.transform).ToLowerInvariant();
                if (path.Contains("hud_combiner_glass"))
                {
                    renderer.enabled = false;
                    continue;
                }
                if (!path.Contains("/canopy/glazing/"))
                    continue;
                bool frontPane = path.Contains("/front_lower") || path.Contains("/front_upper");
                bool sidePane = path.Contains("/side_left") || path.Contains("/side_right");
                Material[] sourceMaterials = renderer.sharedMaterials;
                Material[] glassMaterials = new Material[sourceMaterials.Length];
                for (int i = 0; i < sourceMaterials.Length; i++)
                {
                    Material source = sourceMaterials[i];
                    if (source == null)
                        continue;
                    var copy = new Material(source);
                    Color color = GetValidationBaseColor(copy);
                    string materialName = source.name.ToLowerInvariant();
                    if (materialName.Contains("edge"))
                    {
                        color.a = 0.22f;
                        SetValidationSmoothness(copy, 0.58f);
                    }
                    else
                    {
                        color.a = frontPane ? 0.060f : sidePane ? 0.080f : 0.065f;
                        SetValidationSmoothness(copy, 0.88f);
                    }
                    SetValidationMetallic(copy, 0.0f);
                    SetValidationBaseColor(copy, color);
                    glassMaterials[i] = copy;
                }
                renderer.sharedMaterials = glassMaterials;
                renderer.enabled = true;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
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
                bool mouthPart = path.Contains("docking mouth");
                bool tunnelPart = mouthPart || path.Contains("tunnel") || path.Contains("downstream service bay") || path.Contains("service dressing");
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
                    else if (mouthPart)
                    {
                        saturationScale = 0.76f;
                        valueScale = 0.72f;
                        metallicCap = 0.10f;
                        smoothnessCap = 0.20f;
                    }
                    else if (tunnelPart)
                    {
                        saturationScale = 0.68f;
                        valueScale = 0.56f;
                        metallicCap = 0.055f;
                        smoothnessCap = 0.14f;
                    }
                    else if (hullPart)
                    {
                        saturationScale = 0.62f;
                        valueScale = 0.82f;
                        metallicCap = 0.16f;
                        smoothnessCap = 0.20f;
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
                    bool reflectiveTunnelMetal =
                        tunnelPart &&
                        (materialName.Contains("steel") ||
                         materialName.Contains("copper") ||
                         materialName.Contains("hoop") ||
                         materialName.Contains("rib") ||
                         materialName.Contains("liner") ||
                         materialName.Contains("rail") ||
                         materialName.Contains("pipe"));
                    if (reflectiveTunnelMetal)
                        variedCap = Mathf.Max(variedCap, mouthPart ? 0.28f : 0.22f);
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
                        if (hullPart && materialName.Contains("identity_band_ochre"))
                        {
                            localSaturationScale = saturationScale * 0.90f;
                            localValueScale = 0.90f;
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
            int piecewiseVariants = ApplyPiecewiseValidationVariation(root, out int proceduralAgingMeshes);
            Debug.Log("Reference02 validation preview material tuning scanned " + scannedMaterials + " shared materials, tuned " + tunedMaterialsCount + ", skipped luminous " + luminousSkipped + ", piecewise variants " + piecewiseVariants + ", procedural aging meshes " + proceduralAgingMeshes);
        }

        private static int ApplyPiecewiseValidationVariation(GameObject root, out int proceduralAgingMeshes)
        {
            int variantCount = 0;
            proceduralAgingMeshes = 0;
            var agedUvMeshes = new Dictionary<Mesh, Mesh>();
            Texture2D heavyGrime = CreateValidationGrimeTexture("validation heavy hull grime", 2311, 0.34f);
            Texture2D mediumGrime = CreateValidationGrimeTexture("validation medium industrial grime", 7331, 0.23f);
            Texture2D subtleGrime = CreateValidationGrimeTexture("validation subtle cockpit grime", 9173, 0.14f);
            foreach (var renderer in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                string path = ValidationUtility.TransformPath(renderer.transform).ToLowerInvariant();
                bool applicable =
                    path.Contains("foreground cockpit") ||
                    path.Contains("foreground pilot") ||
                    path.Contains("hull service wall") ||
                    path.Contains("floating cargo") ||
                    path.Contains("ghost ring fragment") ||
                    path.Contains("tunnel") ||
                    path.Contains("service dressing") ||
                    path.Contains("downstream service bay");
                if (!applicable)
                    continue;

                bool hullAging = path.Contains("hull service wall");
                bool mouthAging = path.Contains("docking mouth");
                bool exteriorAging = path.Contains("floating cargo") || path.Contains("ghost ring fragment");
                bool tunnelAging = !hullAging && !mouthAging && !exteriorAging && (path.Contains("tunnel") || path.Contains("service dressing") || path.Contains("downstream service bay"));
                bool cockpitAging = !hullAging && !mouthAging && !exteriorAging && !tunnelAging && path.Contains("foreground cockpit");
                bool canUseProceduralAging = (hullAging || mouthAging || exteriorAging || tunnelAging || cockpitAging) && !path.Contains("foreground pilot");
                float agingUvScale = hullAging ? 0.38f : mouthAging ? 0.55f : exteriorAging ? 0.58f : tunnelAging ? 0.78f : 1.80f;
                Texture2D agingTexture = hullAging || mouthAging || exteriorAging ? heavyGrime : tunnelAging ? mediumGrime : subtleGrime;
                bool rendererNeedsAgingMesh = false;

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
                    valueVariation *= TunnelModuleValueScale(path);
                    float saturationVariation = pressureFabric
                        ? Mathf.Lerp(0.96f, 1.02f, StableHash01(path + "/sat" + i))
                        : Mathf.Lerp(0.84f, 1.04f, StableHash01(path + "/sat" + i));
                    Color varied = Color.HSVToRGB(hue, saturation * saturationVariation, value * valueVariation);
                    varied.a = color.a;
                    SetValidationBaseColor(copy, varied);
                    SetValidationSmoothness(copy, Mathf.Max(0.015f, GetValidationSmoothness(copy) * Mathf.Lerp(0.70f, 1.30f, StableHash01(path + "/smooth" + i))));
                    if (canUseProceduralAging && !pressureFabric)
                    {
                        if (copy.HasProperty("baseColorTexture"))
                        {
                            copy.SetTexture("baseColorTexture", agingTexture);
                            rendererNeedsAgingMesh = true;
                        }
                        if (copy.HasProperty("baseColorTexture_ST"))
                        {
                            float ox = StableHash01(path + "/ageox" + i);
                            float oy = StableHash01(path + "/ageoy" + i);
                            float tileScale = Mathf.Lerp(0.88f, 1.14f, StableHash01(path + "/agetile" + i));
                            copy.SetVector("baseColorTexture_ST", new Vector4(tileScale, tileScale, ox, oy));
                        }
                    }
                    variedMaterials[i] = copy;
                    changed = true;
                    variantCount++;
                }
                if (changed)
                    renderer.sharedMaterials = variedMaterials;
                if (rendererNeedsAgingMesh)
                {
                    var filter = renderer.GetComponent<MeshFilter>();
                    if (filter != null && filter.sharedMesh != null)
                    {
                        Mesh sourceMesh = filter.sharedMesh;
                        if (!agedUvMeshes.TryGetValue(sourceMesh, out Mesh uvMesh))
                        {
                            uvMesh = CreateValidationPlanarUvMesh(sourceMesh, agingUvScale);
                            agedUvMeshes[sourceMesh] = uvMesh;
                        }
                        filter.sharedMesh = uvMesh;
                        proceduralAgingMeshes++;
                    }
                }
            }
            return variantCount;
        }

        private static Texture2D CreateValidationEarthTexture()
        {
            const int width = 512;
            const int height = 256;
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false, false)
            {
                name = "validation procedural earth ocean cloud texture",
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear,
                anisoLevel = 4
            };
            var pixels = new Color32[width * height];
            for (int y = 0; y < height; y++)
            {
                float v = y / (float)height;
                for (int x = 0; x < width; x++)
                {
                    float u = x / (float)width;
                    float warpU = (ValidationFbm01(u, v, 9103) - 0.5f) * 0.14f;
                    float warpV = (ValidationFbm01(u, v, 9171) - 0.5f) * 0.10f;
                    float oceanNoise = ValidationFbm01(u + warpU * 0.35f, v + warpV * 0.35f, 4013);
                    float cloudNoise = ValidationFbm01(u + 0.17f + warpU, v * 0.82f + warpV, 8111);
                    float cloudBand = ValidationTileableNoise((u + warpU) * 4f, (v + warpV) * 8f, 4, 8, 8827);
                    float cloudDetail = ValidationTileableNoise((u + warpU) * 18f, (v + warpV) * 36f, 18, 36, 9101);
                    float cloudBase = cloudNoise * 0.70f + cloudBand * 0.30f;
                    float cloudMask = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((cloudBase - 0.50f) / 0.24f));
                    cloudMask = Mathf.Clamp01(cloudMask + (cloudDetail - 0.5f) * 0.24f * cloudMask);
                    float latitudeShade = Mathf.Lerp(0.80f, 1.08f, Mathf.Clamp01(1.0f - Mathf.Abs(v - 0.46f) * 1.35f));
                    Color oceanDeep = new Color(0.008f, 0.045f, 0.125f, 1f);
                    Color oceanLight = new Color(0.020f, 0.135f, 0.285f, 1f);
                    Color ocean = Color.Lerp(oceanDeep, oceanLight, oceanNoise) * latitudeShade;
                    float cloudShade = Mathf.Lerp(0.74f, 1.0f, cloudDetail);
                    Color cloud = new Color(0.58f * cloudShade, 0.70f * cloudShade, 0.82f * cloudShade, 1f);
                    Color final = Color.Lerp(ocean, cloud, cloudMask * 0.72f);
                    pixels[y * width + x] = final;
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, false);
            return texture;
        }

        private static Mesh CreateValidationPlanarUvMesh(Mesh source, float uvScale)
        {
            var copy = UnityEngine.Object.Instantiate(source);
            copy.name = source.name + " validation planar grime UV";
            Vector3[] vertices = copy.vertices;
            Vector3[] normals = copy.normals;
            var uvs = new Vector2[vertices.Length];
            for (int i = 0; i < vertices.Length; i++)
            {
                Vector3 normal = i < normals.Length ? normals[i] : Vector3.up;
                Vector3 a = new Vector3(Mathf.Abs(normal.x), Mathf.Abs(normal.y), Mathf.Abs(normal.z));
                Vector3 p = vertices[i];
                if (a.x >= a.y && a.x >= a.z)
                    uvs[i] = new Vector2(p.y, p.z) * uvScale;
                else if (a.y >= a.z)
                    uvs[i] = new Vector2(p.x, p.z) * uvScale;
                else
                    uvs[i] = new Vector2(p.x, p.y) * uvScale;
            }
            copy.uv = uvs;
            return copy;
        }

        private static Texture2D CreateValidationGrimeTexture(string name, int seed, float amplitude)
        {
            const int size = 256;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false, false)
            {
                name = name,
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear,
                anisoLevel = 4
            };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                float v = y / (float)size;
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;
                    float warpU = (ValidationFbm01(u, v, seed + 101) - 0.5f) * 0.16f;
                    float warpV = (ValidationFbm01(u, v, seed + 149) - 0.5f) * 0.16f;
                    float warpedU = u + warpU;
                    float warpedV = v + warpV;
                    float large = ValidationFbm01(warpedU, warpedV, seed);
                    float medium = ValidationFbm01(warpedU * 2f, warpedV * 2f, seed + 67);
                    float fine = ValidationTileableNoise(warpedU * 32f, warpedV * 32f, 32, 32, seed + 17);
                    float streakX = ValidationTileableNoise(warpedU * 5f, warpedV * 13f, 5, 13, seed + 31);
                    float streakY = ValidationTileableNoise(warpedU * 13f, warpedV * 5f, 13, 5, seed + 47);
                    float streakMaskX = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((streakX - 0.64f) / 0.24f));
                    float streakMaskY = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((streakY - 0.64f) / 0.24f));
                    float multidirectionalStain = (streakMaskX + streakMaskY) * 0.5f;
                    float blotch = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((large - 0.25f) / 0.55f));
                    float patch = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((medium - 0.58f) / 0.25f));
                    float dirt = blotch * 0.58f + patch * 0.25f + multidirectionalStain * 0.12f + fine * 0.05f;
                    float scratch = fine > 0.978f ? 0.025f : 0.0f;
                    float value = Mathf.Clamp01(1.0f - amplitude * (dirt * 0.90f + scratch));
                    float warm = 1.0f + (large - 0.5f) * 0.025f;
                    byte r = (byte)Mathf.Clamp(Mathf.RoundToInt(255f * value * warm), 0, 255);
                    byte g = (byte)Mathf.Clamp(Mathf.RoundToInt(255f * value), 0, 255);
                    byte b = (byte)Mathf.Clamp(Mathf.RoundToInt(255f * value * (2.0f - warm)), 0, 255);
                    pixels[y * size + x] = new Color32(r, g, b, 255);
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, false);
            return texture;
        }

        private static float ValidationFbm01(float u, float v, int seed)
        {
            float sum =
                ValidationTileableNoise(u * 4f, v * 4f, 4, 4, seed) * 0.48f +
                ValidationTileableNoise(u * 8f, v * 8f, 8, 8, seed + 1) * 0.27f +
                ValidationTileableNoise(u * 16f, v * 16f, 16, 16, seed + 2) * 0.16f +
                ValidationTileableNoise(u * 32f, v * 32f, 32, 32, seed + 3) * 0.09f;
            return Mathf.Clamp01(sum);
        }

        private static float ValidationTileableNoise(float x, float y, int periodX, int periodY, int seed)
        {
            int x0 = Mathf.FloorToInt(x);
            int y0 = Mathf.FloorToInt(y);
            float tx = x - x0;
            float ty = y - y0;
            tx = tx * tx * (3f - 2f * tx);
            ty = ty * ty * (3f - 2f * ty);
            int xa = PositiveModulo(x0, periodX);
            int xb = PositiveModulo(x0 + 1, periodX);
            int ya = PositiveModulo(y0, periodY);
            int yb = PositiveModulo(y0 + 1, periodY);
            float a = ValidationLatticeHash(xa, ya, seed);
            float b = ValidationLatticeHash(xb, ya, seed);
            float c = ValidationLatticeHash(xa, yb, seed);
            float d = ValidationLatticeHash(xb, yb, seed);
            return Mathf.Lerp(Mathf.Lerp(a, b, tx), Mathf.Lerp(c, d, tx), ty);
        }

        private static int PositiveModulo(int value, int modulus)
        {
            int result = value % modulus;
            return result < 0 ? result + modulus : result;
        }

        private static float ValidationLatticeHash(int x, int y, int seed)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263 + seed * 1442695041);
                h = (h ^ (h >> 13)) * 1274126177u;
                h ^= h >> 16;
                return (h & 0xffff) / 65535f;
            }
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

        private static void CreateReference02PostVolume(GameObject root)
        {
            var volumeGo = new GameObject("reference02 validation post volume");
            volumeGo.transform.SetParent(root.transform, false);
            var volume = volumeGo.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 20f;
            volume.weight = 1f;

            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            profile.name = "reference02 validation-only lookdev profile";
            volume.sharedProfile = profile;

            var tonemapping = profile.Add<Tonemapping>(true);
            tonemapping.mode.value = TonemappingMode.ACES;

            var colorAdjustments = profile.Add<ColorAdjustments>(true);
            colorAdjustments.postExposure.value = 0.55f;
            colorAdjustments.contrast.value = 20f;
            colorAdjustments.saturation.value = -5f;

            var bloom = profile.Add<Bloom>(true);
            bloom.threshold.value = 0.78f;
            bloom.intensity.value = 0.52f;
            bloom.scatter.value = 0.55f;
            bloom.highQualityFiltering.value = true;

            var vignette = profile.Add<Vignette>(true);
            vignette.center.value = new Vector2(0.5f, 0.48f);
            vignette.intensity.value = 0.17f;
            vignette.smoothness.value = 0.48f;
            vignette.rounded.value = false;

            var grain = profile.Add<FilmGrain>(true);
            grain.type.value = FilmGrainLookup.Thin1;
            grain.intensity.value = 0.065f;
            grain.response.value = 0.86f;

            Debug.Log("Reference02 validation post-processing enabled: ACES tonemapping, restrained bloom, contrast, vignette and thin film grain");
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
