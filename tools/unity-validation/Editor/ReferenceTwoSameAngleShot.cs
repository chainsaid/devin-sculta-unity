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

            // Segmented yellow pressure-vessel cladding around the docking mouth. The modular
            // tunnel assets provide the interior rings; these simple validation-only panels restore
            // the large ochre outer lip that dominates the reference composition.
            for (int i = 0; i < 32; i++)
            {
                float angle = i * Mathf.PI * 2.0f / 32.0f;
                float radius = 2.59f;
                var segment = GameObject.CreatePrimitive(PrimitiveType.Cube);
                segment.name = "docking mouth ochre cladding segment " + i;
                segment.transform.SetParent(root.transform, false);
                segment.transform.position = new Vector3(
                    Mathf.Cos(angle) * radius,
                    1.30f + Mathf.Sin(angle) * radius,
                    4.92f);
                segment.transform.rotation = Quaternion.Euler(0f, 0f, angle * Mathf.Rad2Deg - 90.0f);
                segment.transform.localScale = new Vector3(0.56f, 0.34f, 0.22f);
                Color panelColor = i % 5 == 0
                    ? new Color(0.34f, 0.32f, 0.27f, 1.0f)
                    : new Color(0.45f, 0.16f, 0.008f, 1.0f);
                segment.GetComponent<MeshRenderer>().sharedMaterial = ValidationUtility.MakeMaterial(
                    "docking mouth cladding material",
                    panelColor,
                    0.12f,
                    0.34f);
            }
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

            // Large GF-731 hull plane at frame right. It is intentionally angled toward the camera
            // rather than parallel to the view direction, matching the reference's wall-like hull plane.
            var hull = new GameObject("right GF-731 hull plane context");
            hull.transform.SetParent(root.transform, false);
            hull.transform.position = new Vector3(3.12f, 2.18f, 8.35f);
            hull.transform.rotation = Quaternion.Euler(0f, -18f, 0f);
            var hullWall = MakeBox(hull, "ivory hull pressure wall", Vector3.zero, new Vector3(0.18f, 4.9f, 12.5f), new Color(0.64f, 0.62f, 0.55f, 1f), 0.08f, 0.40f);
            hullWall.GetComponent<MeshRenderer>().sharedMaterial = MakeUnlitMaterial("sunlit ivory hull composition", new Color(0.50f, 0.49f, 0.43f, 1f));
            var hullBand = MakeBox(hull, "oxidized yellow hull identity band", new Vector3(-0.105f, 0.52f, -0.45f), new Vector3(0.035f, 0.78f, 10.4f), new Color(0.73f, 0.41f, 0.055f, 1f), 0.05f, 0.50f);
            hullBand.GetComponent<MeshRenderer>().sharedMaterial = MakeUnlitMaterial("oxidized yellow hull band composition", new Color(0.62f, 0.31f, 0.035f, 1f));
            MakeBox(hull, "lower hull longitudinal seam", new Vector3(-0.108f, -1.18f, 0.0f), new Vector3(0.028f, 0.055f, 11.7f), new Color(0.12f, 0.13f, 0.13f, 1f), 0.65f, 0.34f);
            MakeBox(hull, "upper hull longitudinal seam", new Vector3(-0.108f, 1.55f, 0.0f), new Vector3(0.028f, 0.045f, 11.7f), new Color(0.15f, 0.15f, 0.14f, 1f), 0.65f, 0.34f);
            for (int i = -2; i <= 2; i++)
            {
                MakeBox(hull, "hull vertical panel seam " + i, new Vector3(-0.109f, -0.20f, i * 2.25f), new Vector3(0.026f, 3.9f, 0.050f), new Color(0.15f, 0.15f, 0.14f, 1f), 0.65f, 0.34f);
            }

            // Large block-stencil GF-731 identification. These are shallow physical dark bars
            // in the hull plane, avoiding texture/font dependencies while preserving the reference's
            // high-level painted fleet-identifier composition.
            MakeStencilText(hull, "GF-731", new Vector3(-0.220f, 0.53f, -0.80f), 0.085f, 0.040f);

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

            // Far-end construction mass and small practical slits keep the tunnel from reading as
            // a pure black hole in the seated composition. These are simple composition blocks,
            // not new production assets.
            MakeBox(root, "far tunnel end construction mass", new Vector3(0f, 1.30f, 21.00f), new Vector3(4.6f, 4.6f, 0.12f), new Color(0.055f, 0.065f, 0.068f, 1f), 0.62f, 0.32f);
            MakeBox(root, "far tunnel amber doorway slit", new Vector3(0f, 0.62f, 20.92f), new Vector3(0.12f, 0.72f, 0.035f), new Color(1.0f, 0.34f, 0.055f, 1f), 0.0f, 0.2f).GetComponent<MeshRenderer>().sharedMaterial = MakeUnlitMaterial("far amber slit unlit", new Color(1.0f, 0.30f, 0.045f, 1f));
            MakeBox(root, "far tunnel cool service slit left", new Vector3(-1.15f, 1.88f, 20.91f), new Vector3(0.48f, 0.055f, 0.035f), new Color(0.45f, 0.75f, 1.0f, 1f), 0.0f, 0.2f).GetComponent<MeshRenderer>().sharedMaterial = MakeUnlitMaterial("far cool slit unlit", new Color(0.40f, 0.72f, 1.0f, 1f));
            MakeBox(root, "far tunnel warm service slit right", new Vector3(1.15f, 1.88f, 20.91f), new Vector3(0.48f, 0.055f, 0.035f), new Color(1.0f, 0.55f, 0.16f, 1f), 0.0f, 0.2f).GetComponent<MeshRenderer>().sharedMaterial = MakeUnlitMaterial("far warm slit unlit", new Color(1.0f, 0.48f, 0.10f, 1f));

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

            ValidationUtility.AddPointLight(root, "left console amber practical", new Vector3(-0.50f, 0.95f, 0.08f), 1.25f, 1.35f, new Color(1.0f, 0.39f, 0.08f));
            ValidationUtility.AddPointLight(root, "right console amber practical", new Vector3(0.50f, 0.95f, 0.08f), 1.25f, 1.15f, new Color(1.0f, 0.39f, 0.08f));
            ValidationUtility.AddPointLight(root, "central screen green spill", new Vector3(0f, 1.02f, 0.15f), 0.85f, 0.65f, new Color(0.05f, 0.65f, 0.28f));
            ValidationUtility.AddPointLight(root, "canopy overhead warm practical", new Vector3(0f, 1.68f, 0.10f), 1.15f, 0.70f, new Color(1.0f, 0.50f, 0.16f));

            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string validationRoot = Directory.GetParent(projectRoot).FullName;
            string screenshotDir = Path.Combine(validationRoot, "screenshots");
            Directory.CreateDirectory(screenshotDir);
            RenderCameraVariant(camera, screenshotDir, "reference02_same_angle", new Vector3(0f, 1.240f, -0.700f), new Vector3(0f, 1.150f, 7.4f), 66f);
            RenderCameraVariant(camera, screenshotDir, "reference02_test_lower_same_exterior", new Vector3(0f, 1.180f, -0.720f), new Vector3(0f, 1.120f, 7.4f), 67f);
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
