using System;
using System.IO;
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
            RenderSettings.ambientLight = new Color(0.025f, 0.035f, 0.055f, 1.0f);
            RenderSettings.fog = false;

            var cockpitPrefab = LoadPrefab("cockpit_console_canopy");
            var tunnelRingPrefab = LoadPrefab("docking_tunnel_ring");
            var tunnelMidPrefab = LoadPrefab("docking_tunnel_midsection");
            var cargoPrefab = LoadPrefab("cargo_canister");
            var ringExteriorPrefab = LoadPrefab("ghost_ring_exterior_segment");
            var mouthCollarPrefab = LoadPrefab("docking_mouth_armor_collar");
            var hullWallPrefab = LoadPrefab("gf731_hull_service_wall");
            var farGatePrefab = LoadPrefab("docking_tunnel_far_end_gate");

            var cockpit = UnityEngine.Object.Instantiate(cockpitPrefab, Vector3.zero, Quaternion.identity, root.transform);
            cockpit.name = "foreground cockpit_console_canopy";
            HideCompositionGlass(cockpit.transform);

            // The source cockpit uses -Y as nose-forward. After glTF conversion that forward
            // direction is Unity +Z, so the pilot camera sits slightly behind the control columns
            // at negative Z and looks into the docking tunnel at positive Z.
            var camera = ValidationUtility.CreateCamera(root, "reference02 seated pilot camera");
            camera.fieldOfView = 62f;
            camera.nearClipPlane = 0.012f;
            camera.farClipPlane = 80f;
            camera.backgroundColor = new Color(0.002f, 0.004f, 0.009f, 1.0f);
            camera.transform.position = new Vector3(0f, 1.285f, -0.345f);
            camera.transform.LookAt(new Vector3(0f, 1.205f, 7.4f));

            // Docking mouth and receding modular tunnel. The tunnel centerline is deliberately
            // close to pilot eye height, as in the reference composition.
            var dockingRing = ValidationUtility.InstantiateAsset(tunnelRingPrefab, root, "docking mouth ring", new Vector3(0f, 1.30f, 5.90f));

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
            for (int i = 0; i < 15; i++)
            {
                ValidationUtility.InstantiateAsset(
                    tunnelMidPrefab,
                    root,
                    "receding tunnel midsection " + i,
                    new Vector3(0f, 1.30f, 6.88f + i * 0.98f));
            }

            // Practical lights inside the tunnel: alternating warm/cool small sources create the
            // receding ring cadence that the static emissive lenses only identify geometrically.
            for (int i = 0; i < 12; i++)
            {
                float z = 6.35f + i * 1.18f;
                Color color = i % 2 == 0 ? new Color(1.0f, 0.58f, 0.24f) : new Color(0.55f, 0.75f, 1.0f);
                ValidationUtility.AddPointLight(root, "tunnel practical left " + i, new Vector3(-1.45f, 2.42f, z), 3.8f, 2.6f, color);
                ValidationUtility.AddPointLight(root, "tunnel practical right " + i, new Vector3(1.45f, 2.42f, z + 0.35f), 3.8f, 2.1f, color);
            }
            ValidationUtility.AddPointLight(root, "far tunnel amber glow", new Vector3(0f, 0.75f, 19.6f), 7.5f, 4.0f, new Color(1.0f, 0.42f, 0.12f));

            // Production GF-731 service wall at frame right. In the source asset the visible
            // exterior face is -Y; after import it faces local Unity +Z. The -108 degree yaw
            // turns that detailed face inward toward the cockpit/tunnel and angles the wall
            // downstream like the large hull plane in the reference. Its length is physical
            // hull-panel geometry rather than a flat primitive backdrop.
            var hullWall = ValidationUtility.InstantiateAsset(
                hullWallPrefab,
                root,
                "production GF-731 right hull service wall",
                new Vector3(3.15f, 2.10f, 6.70f));
            hullWall.transform.rotation = Quaternion.Euler(0f, -108f, 0f);

            // Floating cargo and the local ring/spine fragment establish the exterior scale cues
            // visible through the left canopy in the reference.
            var cargoNear = ValidationUtility.InstantiateAsset(cargoPrefab, root, "floating cargo near left", new Vector3(-2.55f, 1.72f, 5.15f));
            cargoNear.transform.rotation = Quaternion.Euler(8f, 27f, 13f);
            cargoNear.transform.localScale = Vector3.one * 0.74f;
            var cargoFar = ValidationUtility.InstantiateAsset(cargoPrefab, root, "floating cargo far left", new Vector3(-3.45f, 2.55f, 8.35f));
            cargoFar.transform.rotation = Quaternion.Euler(-11f, -18f, 23f);
            cargoFar.transform.localScale = Vector3.one * 0.48f;

            var ringFragment = ValidationUtility.InstantiateAsset(ringExteriorPrefab, root, "upper left ghost ring fragment", new Vector3(-5.30f, 4.30f, 11.30f));
            ringFragment.transform.rotation = Quaternion.Euler(4f, 18f, -8f);
            ringFragment.transform.localScale = Vector3.one * 0.54f;

            // Simple Earth/horizon approximation outside the left canopy. A very large
            // sphere gives a curved planet limb instead of a flat validation backdrop.
            var earth = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            earth.name = "composition curved earth limb";
            earth.transform.SetParent(root.transform, false);
            earth.transform.position = new Vector3(-18f, -48f, 26f);
            earth.transform.localScale = Vector3.one * 100f;
            earth.GetComponent<MeshRenderer>().sharedMaterial = ValidationUtility.MakeMaterial(
                "earth blue composition material",
                new Color(0.018f, 0.15f, 0.31f, 1f),
                0.0f,
                0.18f);

            // Production far-end transfer gate. Its front face uses the same source-axis
            // conversion as the mouth collar, so it is yawed 180 degrees toward the camera.
            // The rectangular throat stays open and replaces the earlier primitive black cap.
            var farGate = ValidationUtility.InstantiateAsset(
                farGatePrefab,
                root,
                "production far-end tunnel gate",
                new Vector3(0f, 1.30f, 21.04f));
            farGate.transform.rotation = Quaternion.Euler(0f, 180f, 0f);

            // Strong exterior sun and subdued cockpit practicals. The foreground remains much darker
            // than the exterior, while amber console lights preserve the reference's warm instrument accents.
            var sunGo = new GameObject("exterior sun key");
            sunGo.transform.SetParent(root.transform, false);
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1.0f, 0.88f, 0.72f, 1.0f);
            sun.intensity = 2.05f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.78f;
            sunGo.transform.rotation = Quaternion.Euler(28f, -32f, 8f);
            RenderSettings.sun = sun;

            var fillGo = new GameObject("cool space fill");
            fillGo.transform.SetParent(root.transform, false);
            var fill = fillGo.AddComponent<Light>();
            fill.type = LightType.Directional;
            fill.color = new Color(0.34f, 0.48f, 0.78f, 1.0f);
            fill.intensity = 0.24f;
            fill.shadows = LightShadows.None;
            fillGo.transform.rotation = Quaternion.Euler(18f, 128f, 0f);

            // Soft validation-only hull key: the production wall's inward face is otherwise
            // nearly edge-on to the exterior sun. This light exists only to expose the physical
            // seams/text in the validation composition; final cinematic lighting is downstream.
            var hullFillGo = new GameObject("right hull validation soft key");
            hullFillGo.transform.SetParent(root.transform, false);
            var hullFill = hullFillGo.AddComponent<Light>();
            hullFill.type = LightType.Directional;
            hullFill.color = new Color(1.0f, 0.82f, 0.58f, 1.0f);
            hullFill.intensity = 0.48f;
            hullFill.shadows = LightShadows.None;
            hullFillGo.transform.rotation = Quaternion.Euler(14f, 72f, 0f);

            ValidationUtility.AddPointLight(root, "left console amber practical", new Vector3(-0.50f, 0.95f, 0.08f), 1.25f, 1.35f, new Color(1.0f, 0.39f, 0.08f));
            ValidationUtility.AddPointLight(root, "right console amber practical", new Vector3(0.50f, 0.95f, 0.08f), 1.25f, 1.15f, new Color(1.0f, 0.39f, 0.08f));
            ValidationUtility.AddPointLight(root, "central screen green spill", new Vector3(0f, 1.02f, 0.15f), 0.85f, 0.65f, new Color(0.05f, 0.65f, 0.28f));
            ValidationUtility.AddPointLight(root, "canopy overhead warm practical", new Vector3(0f, 1.68f, 0.10f), 1.15f, 0.70f, new Color(1.0f, 0.50f, 0.16f));

            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string validationRoot = Directory.GetParent(projectRoot).FullName;
            string screenshotDir = Path.Combine(validationRoot, "screenshots");
            Directory.CreateDirectory(screenshotDir);
            RenderCameraVariant(camera, screenshotDir, "reference02_same_angle", new Vector3(0f, 1.160f, -0.700f), new Vector3(0f, 1.130f, 7.4f), 66f);
            RenderCameraVariant(camera, screenshotDir, "reference02_test_lower_same_exterior", new Vector3(0f, 1.160f, -0.350f), new Vector3(0f, 1.130f, 7.4f), 66f);
            Debug.Log("Reference02 camera variant shots written under " + screenshotDir);

            Directory.CreateDirectory("Assets/ValidationScenes");
            EditorSceneManager.SaveScene(scene, "Assets/ValidationScenes/Reference02SameAngle.unity");
            AssetDatabase.SaveAssets();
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
