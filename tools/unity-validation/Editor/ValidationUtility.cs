using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace DeepOrbitValidation
{
    public static class ValidationUtility
    {
        public const int ShotWidth = 1400;
        public const int ShotHeight = 1000;
        public const float ShotAspect = ShotWidth / (float)ShotHeight;

        public static string F(float value)
        {
            return value.ToString("0.####", CultureInfo.InvariantCulture);
        }

        public static string Vec(Vector3 value)
        {
            return string.Format(
                CultureInfo.InvariantCulture,
                "({0:0.####},{1:0.####},{2:0.####})",
                value.x,
                value.y,
                value.z);
        }

        public static string RelativePath(string root, string path)
        {
            if (path.StartsWith(root, StringComparison.Ordinal))
                return path.Substring(root.Length).TrimStart('/', '\\');
            return path;
        }

        internal static GameObject LoadPrefab(string name)
        {
            string path = "Assets/ValidationContent/GLB/" + name + ".glb";
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
                throw new InvalidDataException("Could not load imported GLB prefab: " + path);
            return prefab;
        }

        internal static Transform FindExactTransform(Transform root, string exactName)
        {
            if (root.name == exactName) return root;
            for (int i = 0; i < root.childCount; i++)
            {
                var found = FindExactTransform(root.GetChild(i), exactName);
                if (found != null) return found;
            }
            return null;
        }

        internal static void KeepOnlyBranch(Transform root, string name, bool enableSelected = false)
        {
            var branch = FindExactTransform(root, name);
            if (branch == null) return;
            foreach (var renderer in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (!renderer.transform.IsChildOf(branch)) renderer.enabled = false;
                else if (enableSelected) renderer.enabled = true;
            }
        }

        internal static Bounds HierarchyBounds(Transform root, bool enabledOnly = false, string keyword = null)
        {
            if (root == null) return default;
            TryComputeBounds(root.gameObject, out var bounds, enabledOnly, keyword);
            return bounds;
        }

        internal static void RenderPng(Camera camera, string outputPath, int width = 1600, int height = 900)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            var rt = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32)
            {
                antiAliasing = 4,
                name = "validation_shot_rt"
            };
            Texture2D texture = null;

            RenderTexture previousActive = RenderTexture.active;
            RenderTexture previousTarget = camera.targetTexture;
            try
            {
                if (!rt.Create()) throw new InvalidOperationException("Unable to allocate " + outputPath);
                camera.targetTexture = rt;
                // The first pass warms up URP before readback.
                camera.Render();
                camera.Render();
                RenderTexture.active = rt;
                texture = new Texture2D(width, height, TextureFormat.RGB24, false, false);
                texture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                texture.Apply();
                File.WriteAllBytes(outputPath, texture.EncodeToPNG());
            }
            finally
            {
                camera.targetTexture = previousTarget;
                RenderTexture.active = previousActive;
                if (texture != null) UnityEngine.Object.DestroyImmediate(texture);
                rt.Release();
                UnityEngine.Object.DestroyImmediate(rt);
            }
        }

        public static bool TryComputeBounds(GameObject root, out Bounds bounds,
            bool enabledOnly = false, string keyword = null)
        {
            var renderers = root.GetComponentsInChildren<MeshRenderer>(true);
            bool found = false;
            bounds = new Bounds(root.transform.position, Vector3.zero);
            foreach (var renderer in renderers)
            {
                if (enabledOnly && !renderer.enabled) continue;
                if (keyword != null && renderer.name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) < 0) continue;
                if (!found)
                {
                    bounds = renderer.bounds;
                    found = true;
                }
                else
                {
                    bounds.Encapsulate(renderer.bounds);
                }
            }
            return found;
        }

        public static bool TryComputeExactMeshBounds(GameObject root, out Bounds bounds)
        {
            var filters = root.GetComponentsInChildren<MeshFilter>(true);
            bool found = false;
            bounds = new Bounds(root.transform.position, Vector3.zero);
            foreach (var filter in filters)
            {
                Mesh mesh = filter.sharedMesh;
                if (mesh == null)
                    continue;
                Vector3[] vertices = mesh.vertices;
                foreach (Vector3 local in vertices)
                {
                    Vector3 world = filter.transform.TransformPoint(local);
                    if (!found)
                    {
                        bounds = new Bounds(world, Vector3.zero);
                        found = true;
                    }
                    else
                    {
                        bounds.Encapsulate(world);
                    }
                }
            }
            return found;
        }

        public static string TransformPath(Transform transform)
        {
            var parts = new List<string>();
            var current = transform;
            while (current != null)
            {
                parts.Insert(0, current.name);
                current = current.parent;
            }
            return string.Join("/", parts);
        }

        public static bool TryGetKeywordBounds(
            GameObject root,
            string[] keywords,
            bool firstRendererOnly,
            out Bounds bounds,
            out int matchedRenderers)
        {
            bounds = new Bounds(root.transform.position, Vector3.zero);
            matchedRenderers = 0;
            if (keywords == null || keywords.Length == 0)
                return false;

            foreach (var renderer in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                string path = TransformPath(renderer.transform).ToLowerInvariant();
                bool match = false;
                foreach (string keyword in keywords)
                {
                    if (!string.IsNullOrEmpty(keyword) && path.Contains(keyword.ToLowerInvariant()))
                    {
                        match = true;
                        break;
                    }
                }
                if (!match)
                    continue;

                if (matchedRenderers == 0)
                    bounds = renderer.bounds;
                else
                    bounds.Encapsulate(renderer.bounds);
                matchedRenderers++;

                if (firstRendererOnly)
                    break;
            }
            return matchedRenderers > 0;
        }

        public static Material MakeMaterial(string name, Color color, float metallic, float smoothness)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                shader = Shader.Find("Standard");
            var material = new Material(shader) { name = name };
            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Color"))
                material.SetColor("_Color", color);
            if (material.HasProperty("_Metallic"))
                material.SetFloat("_Metallic", metallic);
            if (material.HasProperty("_Smoothness"))
                material.SetFloat("_Smoothness", smoothness);
            return material;
        }

        public static void SetupEnvironment(GameObject parent, Vector3 center, float radius, bool includeFloor, float floorY = -0.025f)
        {
            radius = Mathf.Max(radius, 1.0f);

            var skybox = AssetDatabase.GetBuiltinExtraResource<Material>("Default-Skybox.mat");
            if (skybox != null)
                RenderSettings.skybox = skybox;
            RenderSettings.ambientMode = AmbientMode.Skybox;
            RenderSettings.ambientIntensity = 0.95f;
            RenderSettings.fog = false;

            if (includeFloor)
            {
                var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
                floor.name = "Validation floor";
                floor.transform.SetParent(parent.transform, false);
                float floorSize = Mathf.Max(6.0f, radius * 4.2f);
                floor.transform.localScale = new Vector3(floorSize, 0.045f, floorSize);
                floor.transform.position = new Vector3(center.x, floorY - 0.0225f, center.z);
                floor.GetComponent<MeshRenderer>().sharedMaterial = MakeMaterial(
                    "validation_floor_neutral",
                    new Color(0.155f, 0.165f, 0.170f, 1.0f),
                    0.03f,
                    0.28f);
            }

            var keyGo = new GameObject("Key directional light");
            keyGo.transform.SetParent(parent.transform, false);
            var key = keyGo.AddComponent<Light>();
            key.type = LightType.Directional;
            key.color = new Color(1.0f, 0.86f, 0.70f, 1.0f);
            key.intensity = 1.45f;
            key.shadows = LightShadows.Soft;
            key.shadowStrength = 0.82f;
            keyGo.transform.rotation = Quaternion.Euler(52f, -34f, 8f);
            RenderSettings.sun = key;

            var fillGo = new GameObject("Fill directional light");
            fillGo.transform.SetParent(parent.transform, false);
            var fill = fillGo.AddComponent<Light>();
            fill.type = LightType.Directional;
            fill.color = new Color(0.55f, 0.70f, 1.0f, 1.0f);
            fill.intensity = 0.43f;
            fill.shadows = LightShadows.None;
            fillGo.transform.rotation = Quaternion.Euler(34f, 142f, 0f);

            AddPointLight(parent, "Camera-side soft light", center + new Vector3(-0.65f, 0.72f, -0.72f) * radius, radius * 3.2f, 1.55f, new Color(1.0f, 0.73f, 0.49f));
            AddPointLight(parent, "Reverse soft light", center + new Vector3(0.72f, 0.45f, 0.68f) * radius, radius * 3.0f, 1.05f, new Color(0.48f, 0.68f, 1.0f));
        }

        public static GameObject CreateColoredBox(
            GameObject parent,
            string name,
            Vector3 center,
            Vector3 size,
            Color color,
            float metallic = 0.05f,
            float smoothness = 0.32f)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(parent.transform, false);
            box.transform.position = center;
            box.transform.localScale = size;
            box.GetComponent<MeshRenderer>().sharedMaterial = MakeMaterial(name + "_material", color, metallic, smoothness);
            return box;
        }

        public static GameObject CreateBackdropWall(
            GameObject parent,
            string name,
            Vector3 center,
            Vector2 size,
            bool verticalXyPlane)
        {
            Vector3 scale = verticalXyPlane
                ? new Vector3(size.x, size.y, 0.045f)
                : new Vector3(0.045f, size.y, size.x);
            return CreateColoredBox(
                parent,
                name,
                center,
                scale,
                new Color(0.205f, 0.215f, 0.220f, 1.0f),
                0.02f,
                0.30f);
        }

        public static Light AddPointLight(GameObject parent, string name, Vector3 position, float range, float intensity, Color color, bool shadows = false)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            go.transform.position = position;
            var light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.range = Mathf.Max(range, 0.4f);
            light.intensity = intensity;
            light.color = color;
            light.shadows = shadows ? LightShadows.Soft : LightShadows.None;
            return light;
        }

        public static Camera CreateCamera(GameObject parent, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            var camera = go.AddComponent<Camera>();
            camera.fieldOfView = 36f;
            camera.nearClipPlane = 0.005f;
            camera.farClipPlane = 120f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.105f, 0.115f, 0.125f, 1.0f);
            camera.allowHDR = true;
            return camera;
        }

        public static void FrameCamera(Camera camera, Bounds bounds, Vector3 direction, float margin, bool orthographic)
        {
            if (direction.sqrMagnitude < 0.0001f)
                direction = new Vector3(1f, 0.65f, -1f);
            direction.Normalize();

            float radius = Mathf.Max(bounds.extents.magnitude, 0.015f);
            camera.orthographic = orthographic;
            if (orthographic)
            {
                float vertical = Mathf.Max(bounds.size.y * 0.5f * margin, 0.01f);
                float horizontal = Mathf.Max(bounds.size.x * 0.5f * margin / ShotAspect, 0.01f);
                camera.orthographicSize = Mathf.Max(vertical, horizontal, radius * 0.36f);
            }

            float fov = camera.fieldOfView * Mathf.Deg2Rad;
            float distance = radius / Mathf.Sin(fov * 0.5f) * Mathf.Max(margin, 1.0f);
            distance = Mathf.Max(distance, radius * 1.7f);
            Vector3 center = bounds.center;
            camera.transform.position = center + direction * distance;
            camera.transform.LookAt(center);
            camera.nearClipPlane = Mathf.Clamp(distance / 1200f, 0.0015f, 0.045f);
            camera.farClipPlane = distance + radius * 7f + 30f;
        }

        public static void RenderCameraShot(
            ValidationReport report,
            string sceneName,
            string shotName,
            Camera camera,
            string outputPath,
            string note,
            Vector3? lookTarget = null)
        {
            RenderPng(camera, outputPath, ShotWidth, ShotHeight);
            Vector3 target = lookTarget ?? camera.transform.position + camera.transform.forward * 2f;
            report.shots.Add(new ShotRecord
            {
                scene = sceneName,
                name = shotName,
                path = outputPath,
                camera_position = Vec(camera.transform.position),
                camera_target = Vec(target),
                note = note ?? ""
            });
        }

        public static GameObject InstantiateAsset(GameObject prefab, GameObject parent, string instanceName, Vector3 position)
        {
            var instance = UnityEngine.Object.Instantiate(prefab, position, Quaternion.identity, parent.transform);
            instance.name = instanceName;
            return instance;
        }

        public static void CenterInstanceOnStage(GameObject instance, float floorY)
        {
            if (!TryComputeBounds(instance, out Bounds bounds))
                return;
            Vector3 offset = new Vector3(
                -bounds.center.x,
                floorY - bounds.min.y,
                -bounds.center.z);
            instance.transform.position += offset;
        }
    }
}
