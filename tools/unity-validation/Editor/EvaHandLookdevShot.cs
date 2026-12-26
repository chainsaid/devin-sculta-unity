using System;
using static DeepOrbitValidation.SharedEvaHands;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace DeepOrbitValidation
{
    public static class EvaHandLookdevShot
    {
        private const int Width = 1600;
        private const int Height = 1000;

        public static void RenderEvaHandLookdev()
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
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("EvaHandLookdevRoot");

            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.18f, 0.20f, 0.235f, 1.0f);
            RenderSettings.fog = false;
            QualitySettings.shadowDistance = 0.9f;

            SetupLighting(root);
            CreatePostVolume(root);

            var hands = new SharedEvaHands();
            var leftHand = hands.AtGrip(EvaHand.Left, root.transform, LeftRailCenter, Quaternion.identity);
            var rightHand = hands.AtWrist(EvaHand.Right, root.transform, Vector3.zero, Quaternion.identity);

            var yellowRail = CreateWitnessYellowRail(root, LeftRailCenter, LeftRailRadius);
            var flashlight = CreateWitnessFlashlight(root, RightToolCenter, RightToolRadius);
            var earthBackdrop = CreateOrbitalEarthBackdrop(root);

            string outRoot = Path.Combine(Directory.GetParent(Application.dataPath).Parent.FullName, "screenshots");
            Directory.CreateDirectory(outRoot);

            // Shot 1: Left hand dorsal 3/4 with yellow orbital rail + Earth limb (compare vs ref_hand_01.png)
            leftHand.SetActive(true);
            leftHand.transform.position = Vector3.zero;
            yellowRail.SetActive(true);
            earthBackdrop.SetActive(true);
            rightHand.SetActive(false);
            flashlight.SetActive(false);
            RenderShot(
                root,
                "eva_hand_left_dorsal_3q",
                new Vector3(-0.21f, 0.21f, -0.20f),
                new Vector3(0.01f, 0.005f, 0.055f),
                38f,
                new Color(0.004f, 0.007f, 0.016f, 1.0f),
                Path.Combine(outRoot, "eva_hand_left_dorsal_3q.png"));

            // Shot 2: Left hand palmar 3/4 (rail hidden to reveal rubber palm, C-web, bellows & fingertip caps)
            yellowRail.SetActive(false);
            earthBackdrop.SetActive(false);
            RenderShot(
                root,
                "eva_hand_left_palmar_3q",
                new Vector3(0.22f, -0.22f, 0.22f),
                new Vector3(0.00f, -0.015f, 0.075f),
                36f,
                new Color(0.032f, 0.038f, 0.048f, 1.0f),
                Path.Combine(outRoot, "eva_hand_left_palmar_3q.png"));

            // Shot 3: Left hand wrist-ring macro (blue castellations, latch, pins, gasket, orange band)
            yellowRail.SetActive(true);
            RenderShot(
                root,
                "eva_hand_left_wrist_macro",
                new Vector3(-0.115f, 0.115f, -0.088f),
                new Vector3(0.00f, 0.010f, -0.012f),
                34f,
                new Color(0.026f, 0.032f, 0.042f, 1.0f),
                Path.Combine(outRoot, "eva_hand_left_wrist_macro.png"));

            // Shot 4: Left hand radial/thumb side profile checking exact rail wrap contact
            RenderShot(
                root,
                "eva_hand_left_side_profile",
                new Vector3(0.35f, 0.022f, 0.050f),
                new Vector3(0.00f, -0.008f, 0.050f),
                34f,
                new Color(0.032f, 0.038f, 0.048f, 1.0f),
                Path.Combine(outRoot, "eva_hand_left_side_profile.png"));

            // Shot 5: Right hand tactical tool grip with flashlight witness cylinder (compare vs ref_hand_06.png)
            leftHand.SetActive(false);
            yellowRail.SetActive(false);
            rightHand.SetActive(true);
            rightHand.transform.position = Vector3.zero;
            flashlight.SetActive(true);
            RenderShot(
                root,
                "eva_hand_right_tool_3q",
                new Vector3(-0.26f, 0.15f, -0.14f),
                new Vector3(-0.02f, -0.012f, 0.070f),
                39f,
                new Color(0.032f, 0.040f, 0.054f, 1.0f),
                Path.Combine(outRoot, "eva_hand_right_tool_3q.png"));

            // Look across the grip axis to expose thumb/index overlap hidden by the tool.
            RenderShot(root, "eva_hand_right_contact",
                new Vector3(-0.19f, 0.135f, 0.255f), new Vector3(-0.025f, -0.004f, 0.143f),
                33f, new Color(0.042f, 0.053f, 0.072f, 1f),
                Path.Combine(outRoot, "eva_hand_right_contact.png"));
            rightHand.SetActive(false);
            flashlight.SetActive(false);
            leftHand.SetActive(true);
            yellowRail.SetActive(true);
            RenderShot(root, "eva_hand_left_contact",
                new Vector3(0.15f, 0.085f, 0.32f), new Vector3(0f, -0.012f, 0.14f),
                32f, new Color(0.042f, 0.053f, 0.072f, 1f),
                Path.Combine(outRoot, "eva_hand_left_contact.png"));
            yellowRail.SetActive(false);
            rightHand.SetActive(true);

            // Pair overview — anatomically natural Left (-X) & Right (+X) facing forward (+Z)
            flashlight.SetActive(false);
            leftHand.SetActive(true);
            leftHand.transform.position = new Vector3(-0.135f, 0f, 0f);
            rightHand.SetActive(true);
            rightHand.transform.position = new Vector3(0.135f, 0f, 0f);
            RenderShot(
                root,
                "eva_hand_pair_overview",
                new Vector3(0.0f, 0.34f, -0.34f),
                new Vector3(0.0f, 0.0f, 0.02f),
                40f,
                new Color(0.036f, 0.042f, 0.054f, 1.0f),
                Path.Combine(outRoot, "eva_hand_pair_overview.png"));

            AssetDatabase.SaveAssets();
        }

        private static GameObject CreateWitnessYellowRail(GameObject root, Vector3 center, float radius)
        {
            var railRoot = new GameObject("validation witness yellow orbital rail");
            railRoot.transform.SetParent(root.transform, false);

            var armorSet = ValidationProceduralAgingUtility.CreateHullArmorWeatheringSet("witness_rail", 4103, 0.42f, 0.36f, 0.25f);
            var urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var railMat = new Material(urpLit) { name = "witness_yellow_rail_mat" };
            railMat.color = new Color(0.84f, 0.62f, 0.14f, 1f);
            if (railMat.HasProperty("_BaseColor")) railMat.SetColor("_BaseColor", new Color(0.84f, 0.62f, 0.14f, 1f));
            if (railMat.HasProperty("_BaseMap")) { railMat.SetTexture("_BaseMap", armorSet.Albedo); railMat.SetTextureScale("_BaseMap", new Vector2(2.4f, 1.2f)); }
            if (railMat.HasProperty("_BumpMap")) { railMat.SetTexture("_BumpMap", armorSet.Normal); railMat.SetFloat("_BumpScale", 0.5f); railMat.EnableKeyword("_NORMALMAP"); }
            if (railMat.HasProperty("_Metallic")) railMat.SetFloat("_Metallic", 0.34f);
            if (railMat.HasProperty("_Smoothness")) railMat.SetFloat("_Smoothness", 0.44f);

            var cyl = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            cyl.name = "witness_rail_bar";
            cyl.transform.SetParent(railRoot.transform, false);
            cyl.transform.position = center;
            cyl.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
            cyl.transform.localScale = new Vector3(radius * 2f, 0.32f, radius * 2f);
            cyl.GetComponent<MeshRenderer>().sharedMaterial = railMat;
            UnityEngine.Object.DestroyImmediate(cyl.GetComponent<Collider>());

            // End mounting brackets framing the rail like an EVA safety handrail.
            var darkMat = new Material(urpLit) { name = "witness_bracket_mat" };
            darkMat.color = new Color(0.22f, 0.24f, 0.26f, 1f);
            if (darkMat.HasProperty("_BaseColor")) darkMat.SetColor("_BaseColor", new Color(0.22f, 0.24f, 0.26f, 1f));
            if (darkMat.HasProperty("_Metallic")) darkMat.SetFloat("_Metallic", 0.78f);
            if (darkMat.HasProperty("_Smoothness")) darkMat.SetFloat("_Smoothness", 0.38f);
            for (int s = -1; s <= 1; s += 2)
            {
                var collar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                collar.transform.SetParent(railRoot.transform, false);
                collar.transform.position = center + new Vector3(s * 0.145f, 0f, 0f);
                collar.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
                collar.transform.localScale = new Vector3(radius * 2.38f, 0.016f, radius * 2.38f);
                collar.GetComponent<MeshRenderer>().sharedMaterial = darkMat;
                UnityEngine.Object.DestroyImmediate(collar.GetComponent<Collider>());
            }

            return railRoot;
        }

        private static GameObject CreateWitnessFlashlight(GameObject root, Vector3 center, float radius)
        {
            var flRoot = new GameObject("validation witness tactical flashlight");
            flRoot.transform.SetParent(root.transform, false);

            var urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var bodyMat = new Material(urpLit) { name = "witness_flashlight_body" };
            if (bodyMat.HasProperty("_BaseColor")) bodyMat.SetColor("_BaseColor", new Color(0.11f, 0.12f, 0.13f, 1f));
            if (bodyMat.HasProperty("_Metallic")) bodyMat.SetFloat("_Metallic", 0.72f);
            if (bodyMat.HasProperty("_Smoothness")) bodyMat.SetFloat("_Smoothness", 0.42f);

            var accentMat = new Material(urpLit) { name = "witness_flashlight_accent" };
            if (accentMat.HasProperty("_BaseColor")) accentMat.SetColor("_BaseColor", new Color(0.76f, 0.56f, 0.14f, 1f));
            if (accentMat.HasProperty("_Metallic")) accentMat.SetFloat("_Metallic", 0.25f);
            if (accentMat.HasProperty("_Smoothness")) accentMat.SetFloat("_Smoothness", 0.36f);

            var lensMat = new Material(urpLit) { name = "witness_flashlight_lens" };
            if (lensMat.HasProperty("_BaseColor")) lensMat.SetColor("_BaseColor", new Color(0.95f, 0.98f, 1.0f, 1f));
            if (lensMat.HasProperty("_EmissionColor"))
            {
                lensMat.EnableKeyword("_EMISSION");
                lensMat.SetColor("_EmissionColor", new Color(1.8f, 1.95f, 2.2f, 1f));
            }

            // Main barrel (Unity X-axis; lens head pointing toward -X near right thumb/index)
            var barrel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            barrel.transform.SetParent(flRoot.transform, false);
            barrel.transform.position = center + new Vector3(-0.015f, 0f, 0f);
            barrel.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
            barrel.transform.localScale = new Vector3(radius * 2f, 0.088f, radius * 2f);
            barrel.GetComponent<MeshRenderer>().sharedMaterial = bodyMat;
            UnityEngine.Object.DestroyImmediate(barrel.GetComponent<Collider>());

            var bezel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            bezel.transform.SetParent(flRoot.transform, false);
            bezel.transform.position = center + new Vector3(-0.105f, 0f, 0f);
            bezel.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
            bezel.transform.localScale = new Vector3(radius * 2.52f, 0.022f, radius * 2.52f);
            bezel.GetComponent<MeshRenderer>().sharedMaterial = bodyMat;
            UnityEngine.Object.DestroyImmediate(bezel.GetComponent<Collider>());

            var stripe = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            stripe.transform.SetParent(flRoot.transform, false);
            stripe.transform.position = center + new Vector3(-0.068f, 0f, 0f);
            stripe.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
            stripe.transform.localScale = new Vector3(radius * 2.08f, 0.010f, radius * 2.08f);
            stripe.GetComponent<MeshRenderer>().sharedMaterial = accentMat;
            UnityEngine.Object.DestroyImmediate(stripe.GetComponent<Collider>());

            var lens = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            lens.transform.SetParent(flRoot.transform, false);
            lens.transform.position = center + new Vector3(-0.126f, 0f, 0f);
            lens.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
            lens.transform.localScale = new Vector3(radius * 2.15f, 0.004f, radius * 2.15f);
            lens.GetComponent<MeshRenderer>().sharedMaterial = lensMat;
            UnityEngine.Object.DestroyImmediate(lens.GetComponent<Collider>());

            return flRoot;
        }

        private static GameObject CreateOrbitalEarthBackdrop(GameObject root)
        {
            var earthGo = new GameObject("validation earth limb backdrop");
            earthGo.transform.SetParent(root.transform, false);
            earthGo.transform.position = new Vector3(1.8f, -19.2f, 19.5f);
            earthGo.transform.rotation = Quaternion.Euler(90f, 82f, 0f);
            earthGo.transform.localScale = Vector3.one * 34f;

            var mf = earthGo.AddComponent<MeshFilter>();
            mf.sharedMesh = ValidationProceduralAgingUtility.CreateHighResSphereMesh("eva_hand_earth_sphere", 96, 48, 0.5f);
            var mr = earthGo.AddComponent<MeshRenderer>();
            var tex = ValidationProceduralAgingUtility.CreateValidationEarthTexture();
            var shader = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Texture");
            var mat = new Material(shader) { name = "eva_hand_earth_unlit" };
            if (mat.HasProperty("_BaseMap")) { mat.SetTexture("_BaseMap", tex); mat.SetTextureScale("_BaseMap", new Vector2(4.2f, 4.2f)); }
            if (mat.HasProperty("_MainTex")) { mat.SetTexture("_MainTex", tex); mat.SetTextureScale("_MainTex", new Vector2(4.2f, 4.2f)); }
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", new Color(0.56f, 0.68f, 0.84f, 1f));
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;
            return earthGo;
        }

        private static void SetupLighting(GameObject root)
        {
            // Harsh warm-white orbital key sunlight with tight macro shadow bias for 20cm subject.
            var sunGo = new GameObject("eva hand orbital sun key");
            sunGo.transform.SetParent(root.transform, false);
            sunGo.transform.rotation = Quaternion.Euler(38f, -138f, 0f);
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1.0f, 0.97f, 0.92f, 1f);
            sun.intensity = 2.3f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.78f;
            sun.shadowBias = 0.003f;
            sun.shadowNormalBias = 0.006f;
            sun.shadowResolution = LightShadowResolution.VeryHigh;

            // Cool sapphire Earthshine bounce fill from below-forward.
            var earthFillGo = new GameObject("eva hand earthshine fill");
            earthFillGo.transform.SetParent(root.transform, false);
            earthFillGo.transform.rotation = Quaternion.Euler(-48f, 34f, 0f);
            var earthFill = earthFillGo.AddComponent<Light>();
            earthFill.type = LightType.Directional;
            earthFill.color = new Color(0.46f, 0.68f, 0.98f, 1f);
            earthFill.intensity = 0.58f;
            earthFill.shadows = LightShadows.None;

            // Crisp rim highlight separating knuckles, bellows and blue anodized lugs from dark space.
            var rimGo = new GameObject("eva hand rim light");
            rimGo.transform.SetParent(root.transform, false);
            rimGo.transform.rotation = Quaternion.Euler(18f, 152f, 0f);
            var rim = rimGo.AddComponent<Light>();
            rim.type = LightType.Directional;
            rim.color = new Color(0.84f, 0.91f, 1.0f, 1f);
            rim.intensity = 0.56f;
            rim.shadows = LightShadows.None;
        }

        private static void CreatePostVolume(GameObject root)
        {
            var volumeGo = new GameObject("eva hand validation post volume");
            volumeGo.transform.SetParent(root.transform, false);
            var volume = volumeGo.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 20f;
            volume.weight = 1f;

            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            profile.name = "eva hand macro lookdev profile";
            volume.sharedProfile = profile;

            var tonemapping = profile.Add<Tonemapping>(true);
            tonemapping.mode.value = TonemappingMode.ACES;

            var colorAdj = profile.Add<ColorAdjustments>(true);
            colorAdj.postExposure.value = 0.14f;
            colorAdj.contrast.value = 10f;
            colorAdj.saturation.value = -2f;

            var bloom = profile.Add<Bloom>(true);
            bloom.threshold.value = 1.20f;
            bloom.intensity.value = 0.14f;
            bloom.scatter.value = 0.40f;
        }

        private static void RenderShot(
            GameObject root,
            string cameraName,
            Vector3 position,
            Vector3 target,
            float fov,
            Color background,
            string outputPath)
        {
            var cameraGo = new GameObject(cameraName);
            cameraGo.transform.SetParent(root.transform, false);
            var camera = cameraGo.AddComponent<Camera>();
            camera.fieldOfView = fov;
            camera.nearClipPlane = 0.01f;
            camera.farClipPlane = 60f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = background;
            camera.allowHDR = true;
            var cameraData = cameraGo.GetComponent<UniversalAdditionalCameraData>();
            if (cameraData == null)
                cameraData = cameraGo.AddComponent<UniversalAdditionalCameraData>();
            cameraData.renderPostProcessing = true;
            cameraGo.transform.position = position;
            cameraGo.transform.LookAt(target);

            var rt = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32)
            {
                antiAliasing = 4,
                name = cameraName + "_rt"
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
                Debug.Log("EvaHandLookdev wrote " + outputPath + " cam=" + Vec(position) + " target=" + Vec(target));
            }
            finally
            {
                camera.targetTexture = previousTarget;
                RenderTexture.active = previousActive;
                rt.Release();
                UnityEngine.Object.DestroyImmediate(rt);
            }
        }

        private static string Vec(Vector3 value)
        {
            return string.Format("({0:0.###},{1:0.###},{2:0.###})", value.x, value.y, value.z);
        }
    }
}
