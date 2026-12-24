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
    public static class GhostRingLookdevShot
    {
        private const int Width = 1600;
        private const int Height = 1000;

        public static void RenderGhostRingLookdev()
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
            var root = new GameObject("GhostRingLookdevRoot");

            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.012f, 0.014f, 0.018f, 1.0f);
            RenderSettings.fog = false;
            QualitySettings.shadowDistance = 420f;

            string glbPath = "Assets/ValidationContent/GLB/ghost_ring_assembly_validation.glb";
            AssetDatabase.ImportAsset(glbPath, ImportAssetOptions.ForceSynchronousImport);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(glbPath);
            if (prefab == null)
                throw new InvalidDataException("could not load ghost ring assembly prefab: " + glbPath);

            var assembly = UnityEngine.Object.Instantiate(prefab, Vector3.zero, Quaternion.identity, root.transform);
            assembly.name = "ghost ring assembly lookdev instance";
            ApplyLookdevMaterials(assembly);

            if (!TryComputeBounds(assembly, out Bounds bounds))
                throw new InvalidDataException("ghost ring assembly has no mesh bounds");
            Debug.Log("GhostRingLookdev bounds center=" + Vec(bounds.center) + " size=" + Vec(bounds.size));

            SetupLighting(root, bounds);
            CreatePostVolume(root);

            string outRoot = Path.Combine(Directory.GetParent(Application.dataPath).Parent.FullName, "screenshots");
            Directory.CreateDirectory(outRoot);

            RenderShot(
                root,
                "ghost_ring_unity_iso.png",
                bounds.center + new Vector3(1.05f, 0.66f, -1.10f).normalized * bounds.extents.magnitude * 1.55f,
                bounds.center,
                38f,
                Path.Combine(outRoot, "ghost_ring_unity_iso.png"));

            // Reference-like wide oblique view: the spine reads as a diagonal horizontal axis and
            // the foreground ring occludes parts of the rear rings.
            Vector3 heroTarget = bounds.center + new Vector3(0f, 0f, -8f);
            RenderShot(
                root,
                "ghost_ring_unity_hero.png",
                bounds.center + new Vector3(128f, 72f, -166f),
                heroTarget,
                43f,
                Path.Combine(outRoot, "ghost_ring_unity_hero.png"));

            // Reference-01-like axial composition: the camera looks down the long spine so
            // the three habitat rings read as concentric/recursive circular structures.
            // It remains a geometry diagnostic because the GF-731 hull, Earth backdrop and
            // EVA foreground are outside this task's scope.
            Vector3 axisTarget = bounds.center + new Vector3(0f, 0f, 8f);
            RenderShot(
                root,
                "ghost_ring_unity_reference_axis.png",
                bounds.center + new Vector3(92f, 48f, 205f),
                axisTarget,
                45f,
                Path.Combine(outRoot, "ghost_ring_unity_reference_axis.png"));

            // A closer habitat/open-arc inspection view. This is intentionally not orthographic;
            // it is a lookdev framing check rather than a geometric four-view validation.
            Vector3 closeTarget = bounds.center + new Vector3(2f, -18f, -42f);
            RenderShot(
                root,
                "ghost_ring_unity_openarc_close.png",
                closeTarget + new Vector3(62f, 42f, -72f),
                closeTarget,
                35f,
                Path.Combine(outRoot, "ghost_ring_unity_openarc_close.png"));

            Vector3 tankTarget = bounds.center + new Vector3(0f, 52f, 0f);
            RenderShot(
                root,
                "ghost_ring_unity_tank_close.png",
                tankTarget + new Vector3(24f, 43f, 55f),
                tankTarget,
                34f,
                Path.Combine(outRoot, "ghost_ring_unity_tank_close.png"));

            AssetDatabase.SaveAssets();
        }

        private static void SetupLighting(GameObject root, Bounds bounds)
        {
            float radius = Mathf.Max(bounds.extents.magnitude, 50f);

            var keyGo = new GameObject("ghost ring key sunlight");
            keyGo.transform.SetParent(root.transform, false);
            var key = keyGo.AddComponent<Light>();
            key.type = LightType.Directional;
            key.color = new Color(1.0f, 0.93f, 0.82f, 1.0f);
            key.intensity = 2.00f;
            key.shadows = LightShadows.Soft;
            key.shadowStrength = 0.88f;
            keyGo.transform.rotation = Quaternion.Euler(38f, 138f, 8f);
            RenderSettings.sun = key;

            var rimGo = new GameObject("ghost ring opposite bounce fill");
            rimGo.transform.SetParent(root.transform, false);
            var rim = rimGo.AddComponent<Light>();
            rim.type = LightType.Directional;
            rim.color = new Color(0.55f, 0.60f, 0.68f, 1.0f);
            rim.intensity = 0.42f;
            rim.shadows = LightShadows.None;
            rimGo.transform.rotation = Quaternion.Euler(38f, -42f, 8f);

            // Broad low-intensity interior practicals make the inhabited window rows contribute
            // to nearby structure without pretending that the static emissive lenses are final lights.
            for (int i = 0; i < 7; i++)
            {
                float angle = (float)i / 7f * Mathf.PI * 2f;
                float x = Mathf.Cos(angle) * 43f;
                float y = Mathf.Sin(angle) * 39f;
                float z = (i - 3) * 28f;
                var go = new GameObject("habitat warm practical " + i);
                go.transform.SetParent(root.transform, false);
                go.transform.position = bounds.center + new Vector3(x, y, z);
                var light = go.AddComponent<Light>();
                light.type = LightType.Point;
                light.color = new Color(1.0f, 0.38f, 0.12f, 1.0f);
                light.range = 24f;
                light.intensity = i % 3 == 0 ? 0.85f : 0.48f;
                light.shadows = LightShadows.None;
            }
        }

        private sealed class AgingTextures
        {
            public Texture2D Heavy;
            public Texture2D Medium;
            public Texture2D Subtle;
        }

        private static void ApplyLookdevMaterials(GameObject assembly)
        {
            var renderers = assembly.GetComponentsInChildren<MeshRenderer>(true);
            var cache = new Dictionary<string, Material>();
            var agingTextures = new AgingTextures
            {
                Heavy = ValidationProceduralAgingUtility.CreateGrimeTexture("ghost ring validation heavy hull grime", 2311, 0.16f),
                Medium = ValidationProceduralAgingUtility.CreateGrimeTexture("ghost ring validation medium industrial grime", 7331, 0.12f),
                Subtle = ValidationProceduralAgingUtility.CreateGrimeTexture("ghost ring validation subtle metal grime", 9173, 0.08f)
            };
            var agedUvMeshes = new Dictionary<string, Mesh>();
            int tunedSlots = 0;
            int agedMeshes = 0;
            int authoredUvMeshes = 0;
            foreach (var renderer in renderers)
            {
                Material[] source = renderer.sharedMaterials;
                if (source == null || source.Length == 0)
                    continue;
                int bucket = Mathf.FloorToInt(StableHash01(TransformPath(renderer.transform)) * 7.999f);
                Material[] tuned = new Material[source.Length];
                float rendererUvScale = 0f;
                bool rendererNeedsAgingMesh = false;
                for (int i = 0; i < source.Length; i++)
                {
                    if (source[i] == null)
                        continue;
                    string key = source[i].name + "|" + bucket;
                    if (!cache.TryGetValue(key, out Material material))
                    {
                        material = TuneMaterial(source[i], bucket);
                        if (TryGetAgingProfile(source[i].name, out float uvScale, out Texture2D grime, agingTextures) &&
                            material.HasProperty("baseColorTexture"))
                        {
                            float ox = StableHash01(key + "/ageox");
                            float oy = StableHash01(key + "/ageoy");
                            float tileScale = Mathf.Lerp(0.90f, 1.12f, StableHash01(key + "/agetile"));
                            material.SetTexture("baseColorTexture", grime);
                            if (material.HasProperty("baseColorTexture_ST"))
                                material.SetVector("baseColorTexture_ST", new Vector4(tileScale, tileScale, ox, oy));
                        }
                        cache[key] = material;
                    }
                    tuned[i] = material;
                    tunedSlots++;
                    if (!rendererNeedsAgingMesh &&
                        TryGetAgingProfile(source[i].name, out float slotUvScale, out Texture2D _, agingTextures) &&
                        source[i].HasProperty("baseColorTexture"))
                    {
                        rendererNeedsAgingMesh = true;
                        rendererUvScale = slotUvScale;
                    }
                }
                renderer.sharedMaterials = tuned;
                if (rendererNeedsAgingMesh)
                {
                    var filter = renderer.GetComponent<MeshFilter>();
                    if (filter != null && filter.sharedMesh != null)
                    {
                        bool hasAuthoredUv = filter.sharedMesh.uv != null && filter.sharedMesh.uv.Length == filter.sharedMesh.vertexCount;
                        if (hasAuthoredUv)
                        {
                            authoredUvMeshes++;
                        }
                        else
                        {
                            int scaleKey = Mathf.RoundToInt(rendererUvScale * 100f);
                            string meshKey = filter.sharedMesh.GetEntityId() + ":" + scaleKey;
                            if (!agedUvMeshes.TryGetValue(meshKey, out Mesh uvMesh))
                            {
                                uvMesh = ValidationProceduralAgingUtility.CreatePlanarUvMesh(filter.sharedMesh, rendererUvScale);
                                agedUvMeshes[meshKey] = uvMesh;
                            }
                            filter.sharedMesh = uvMesh;
                            agedMeshes++;
                        }
                    }
                }
            }
            Debug.Log("GhostRingLookdev tuned renderers=" + renderers.Length + " slots=" + tunedSlots + " material variants=" + cache.Count + " aged meshes=" + agedMeshes + " authored uv meshes=" + authoredUvMeshes);
        }

        private static bool TryGetAgingProfile(string materialName, out float uvScale, out Texture2D texture, AgingTextures textures)
        {
            string n = materialName.ToLowerInvariant();
            uvScale = 0f;
            texture = null;
            if (n.Contains("window") || n.Contains("light") || n.Contains("status") || n.Contains("vegetation") ||
                n.Contains("park") || n.Contains("green_glass") || n.Contains("small_window"))
                return false;
            if (n.Contains("armor") || n.Contains("ivory") || n.Contains("patch") || n.Contains("plate") || n.Contains("hull") || n.Contains("cover"))
            {
                uvScale = 0.34f;
                texture = textures.Heavy;
                return true;
            }
            if (n.Contains("spine") || n.Contains("casing") || n.Contains("tank") || n.Contains("dome") || n.Contains("collar"))
            {
                uvScale = 0.48f;
                texture = textures.Medium;
                return true;
            }
            if (n.Contains("truss") || n.Contains("frame") || n.Contains("hoop") || n.Contains("rib") || n.Contains("facade_substrate"))
            {
                uvScale = 0.78f;
                texture = textures.Subtle;
                return true;
            }
            if (n.Contains("habitat") || n.Contains("terrace") || n.Contains("deck") || n.Contains("tower"))
            {
                uvScale = 0.86f;
                texture = textures.Subtle;
                return true;
            }
            return false;
        }

        private static Material TuneMaterial(Material source, int bucket)
        {
            var material = new Material(source);
            material.name = source.name + "_lookdev_" + bucket;
            string n = source.name.ToLowerInvariant();
            float hash = (bucket + 0.5f) / 8f;
            Color baseColor = GetBaseColor(source);

            bool largeArchitecturalGlow = n.Contains("terrace") || n.Contains("backing");
            bool emissive = !largeArchitecturalGlow &&
                (n.Contains("window") || n.Contains("light") || n.Contains("status") || n.Contains("hab_row"));
            bool armor = n.Contains("armor") || n.Contains("ivory") || n.Contains("patch") || n.Contains("plate") || n.Contains("hull") || n.Contains("cover");
            bool primaryStructure = n.Contains("frame_worn") || n.Contains("frame_edge") || n.Contains("spoke_steel") ||
                n.Contains("spoke_web_bright") || n.Contains("spoke_hoop_bright") || n.Contains("bay_leg_steel") ||
                n.Contains("bay_hoop_steel") || n.Contains("bay_diag_bright") || n.Contains("open_depth_diag_bright") ||
                n.Contains("cradle_steel") || n.Contains("support_steel") || n.Contains("radiator_frame");
            bool secondaryLattice = n.Contains("open_depth_diag_dark") || n.Contains("open_hoop_dark") ||
                n.Contains("spoke_web_dark") || n.Contains("facade_dark");
            bool darkMetal = n.Contains("dark") || n.Contains("truss") || n.Contains("frame") || n.Contains("hoop") || n.Contains("endcap") || n.Contains("spine") || n.Contains("node");
            bool copper = n.Contains("copper") || n.Contains("pipe_red") || n.Contains("cable_red");
            bool tankEquipment = n.Contains("tank_ochre") || n.Contains("ring_tank_aux_ochre") ||
                n.Contains("cargo_canister_ochre") || n.Contains("open_equipment_ochre");
            bool vegetation = n.Contains("vegetation") || n.Contains("park") || n.Contains("green_glass");
            bool rubber = n.Contains("rubber") || n.Contains("black");

            float valueJitter = Mathf.Lerp(0.76f, 1.13f, hash);
            float hueWarmth = Mathf.Lerp(-0.035f, 0.035f, StableHash01(source.name + "warm" + bucket));
            Color tuned = baseColor;

            if (armor)
            {
                tuned = new Color(
                    Mathf.Clamp01(baseColor.r * valueJitter * (1.00f + hueWarmth * 0.5f)),
                    Mathf.Clamp01(baseColor.g * valueJitter * (0.99f + hueWarmth * 0.2f)),
                    Mathf.Clamp01(baseColor.b * valueJitter * (0.96f - hueWarmth * 0.1f)),
                    baseColor.a);
                SetFloatIfPresent(material, "_Metallic", Mathf.Lerp(0.08f, 0.24f, hash));
                SetFloatIfPresent(material, "_Smoothness", Mathf.Lerp(0.26f, 0.43f, 1f - hash));
            }
            else if (primaryStructure)
            {
                float lift = Mathf.Lerp(1.04f, 1.24f, hash);
                tuned = new Color(
                    Mathf.Clamp01(baseColor.r * lift * (1.00f + hueWarmth * 0.25f)),
                    Mathf.Clamp01(baseColor.g * lift),
                    Mathf.Clamp01(baseColor.b * lift * (0.98f - hueWarmth * 0.10f)),
                    baseColor.a);
                SetFloatIfPresent(material, "_Metallic", Mathf.Lerp(0.34f, 0.56f, hash));
                SetFloatIfPresent(material, "_Smoothness", Mathf.Lerp(0.30f, 0.46f, hash));
            }
            else if (secondaryLattice)
            {
                float lift = Mathf.Lerp(1.28f, 1.68f, hash);
                tuned = new Color(
                    Mathf.Clamp01(baseColor.r * lift),
                    Mathf.Clamp01(baseColor.g * lift),
                    Mathf.Clamp01(baseColor.b * lift * 1.03f),
                    baseColor.a);
                SetFloatIfPresent(material, "_Metallic", Mathf.Lerp(0.26f, 0.48f, hash));
                SetFloatIfPresent(material, "_Smoothness", Mathf.Lerp(0.28f, 0.44f, hash));
            }
            else if (darkMetal)
            {
                tuned = new Color(
                    Mathf.Clamp01(baseColor.r * Mathf.Lerp(0.72f, 1.04f, hash)),
                    Mathf.Clamp01(baseColor.g * Mathf.Lerp(0.74f, 1.05f, hash)),
                    Mathf.Clamp01(baseColor.b * Mathf.Lerp(0.78f, 1.08f, hash)),
                    baseColor.a);
                SetFloatIfPresent(material, "_Metallic", Mathf.Lerp(0.52f, 0.84f, hash));
                SetFloatIfPresent(material, "_Smoothness", Mathf.Lerp(0.22f, 0.42f, hash));
            }
            else if (tankEquipment)
            {
                tuned = new Color(
                    Mathf.Clamp01(baseColor.r * Mathf.Lerp(0.88f, 1.04f, hash)),
                    Mathf.Clamp01(baseColor.g * Mathf.Lerp(0.84f, 1.00f, hash)),
                    Mathf.Clamp01(baseColor.b * Mathf.Lerp(0.76f, 0.92f, hash)),
                    baseColor.a);
                SetFloatIfPresent(material, "_Metallic", Mathf.Lerp(0.16f, 0.30f, hash));
                SetFloatIfPresent(material, "_Smoothness", Mathf.Lerp(0.30f, 0.43f, hash));
            }
            else if (copper)
            {
                tuned = new Color(
                    Mathf.Clamp01(baseColor.r * Mathf.Lerp(0.82f, 1.18f, hash)),
                    Mathf.Clamp01(baseColor.g * Mathf.Lerp(0.68f, 1.02f, hash)),
                    Mathf.Clamp01(baseColor.b * Mathf.Lerp(0.62f, 0.95f, hash)),
                    baseColor.a);
                SetFloatIfPresent(material, "_Metallic", 0.68f);
                SetFloatIfPresent(material, "_Smoothness", Mathf.Lerp(0.30f, 0.48f, hash));
            }
            else if (vegetation)
            {
                tuned = new Color(
                    Mathf.Clamp01(baseColor.r * 0.82f),
                    Mathf.Clamp01(baseColor.g * Mathf.Lerp(0.86f, 1.20f, hash)),
                    Mathf.Clamp01(baseColor.b * 0.82f),
                    baseColor.a);
                SetFloatIfPresent(material, "_Metallic", 0.0f);
                SetFloatIfPresent(material, "_Smoothness", 0.34f);
            }
            else if (rubber)
            {
                tuned = baseColor * Mathf.Lerp(0.68f, 1.08f, hash);
                tuned.a = baseColor.a;
                SetFloatIfPresent(material, "_Metallic", 0.10f);
                SetFloatIfPresent(material, "_Smoothness", 0.24f);
            }
            else if (!emissive)
            {
                tuned = baseColor * Mathf.Lerp(0.80f, 1.10f, hash);
                tuned.a = baseColor.a;
                SetFloatIfPresent(material, "_Smoothness", Mathf.Lerp(0.28f, 0.50f, hash));
            }

            if (emissive)
            {
                tuned = new Color(
                    Mathf.Clamp01(baseColor.r * 1.15f),
                    Mathf.Clamp01(baseColor.g * 1.08f),
                    Mathf.Clamp01(baseColor.b),
                    baseColor.a);
                SetFloatIfPresent(material, "_Smoothness", 0.20f);
                if (material.HasProperty("_EmissionColor"))
                {
                    Color emission = material.HasProperty("_BaseColor") ? tuned : baseColor;
                    float emissionBoost = n.Contains("terrace") || n.Contains("backing")
                        ? Mathf.Lerp(0.42f, 0.82f, hash)
                        : Mathf.Lerp(1.3f, 2.4f, hash);
                    material.SetColor("_EmissionColor", emission * emissionBoost);
                    material.EnableKeyword("_EMISSION");
                }
            }

            SetBaseColor(material, tuned);
            return material;
        }

        private static Color GetBaseColor(Material material)
        {
            if (material.HasProperty("_BaseColor"))
                return material.GetColor("_BaseColor");
            if (material.HasProperty("_Color"))
                return material.GetColor("_Color");
            return Color.gray;
        }

        private static void SetBaseColor(Material material, Color color)
        {
            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Color"))
                material.SetColor("_Color", color);
        }

        private static void SetFloatIfPresent(Material material, string property, float value)
        {
            if (material.HasProperty(property))
                material.SetFloat(property, value);
        }

        private static void CreatePostVolume(GameObject root)
        {
            var volumeGo = new GameObject("ghost ring validation post volume");
            volumeGo.transform.SetParent(root.transform, false);
            var volume = volumeGo.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 20f;
            volume.weight = 1f;

            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            profile.name = "ghost ring validation-only lookdev profile";
            volume.sharedProfile = profile;

            var tonemapping = profile.Add<Tonemapping>(true);
            tonemapping.mode.value = TonemappingMode.ACES;

            var colorAdjustments = profile.Add<ColorAdjustments>(true);
            colorAdjustments.postExposure.value = 0.26f;
            colorAdjustments.contrast.value = 24f;
            colorAdjustments.saturation.value = -8f;

            var bloom = profile.Add<Bloom>(true);
            bloom.threshold.value = 0.72f;
            bloom.intensity.value = 0.62f;
            bloom.scatter.value = 0.58f;
            bloom.highQualityFiltering.value = true;

            var vignette = profile.Add<Vignette>(true);
            vignette.center.value = new Vector2(0.5f, 0.48f);
            vignette.intensity.value = 0.15f;
            vignette.smoothness.value = 0.50f;
            vignette.rounded.value = false;

            var grain = profile.Add<FilmGrain>(true);
            grain.type.value = FilmGrainLookup.Thin1;
            grain.intensity.value = 0.055f;
            grain.response.value = 0.86f;
        }

        private static void RenderShot(GameObject root, string cameraName, Vector3 position, Vector3 target, float fov, string outputPath)
        {
            var cameraGo = new GameObject(cameraName);
            cameraGo.transform.SetParent(root.transform, false);
            var camera = cameraGo.AddComponent<Camera>();
            camera.fieldOfView = fov;
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 900f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.0015f, 0.0025f, 0.006f, 1.0f);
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
                Debug.Log("GhostRingLookdev wrote " + outputPath + " camera=" + Vec(position) + " target=" + Vec(target));
            }
            finally
            {
                camera.targetTexture = previousTarget;
                RenderTexture.active = previousActive;
                rt.Release();
                UnityEngine.Object.DestroyImmediate(rt);
            }
        }

        private static bool TryComputeBounds(GameObject root, out Bounds bounds)
        {
            var renderers = root.GetComponentsInChildren<MeshRenderer>(true);
            bounds = new Bounds(root.transform.position, Vector3.zero);
            bool found = false;
            foreach (var renderer in renderers)
            {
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

        private static string TransformPath(Transform transform)
        {
            string path = transform.name;
            Transform current = transform.parent;
            while (current != null)
            {
                path = current.name + "/" + path;
                current = current.parent;
            }
            return path;
        }

        private static float StableHash01(string text)
        {
            unchecked
            {
                uint hash = 2166136261u;
                foreach (char c in text)
                {
                    hash ^= c;
                    hash *= 16777619u;
                }
                return (hash & 0x00ffffff) / 16777215f;
            }
        }

        private static string Vec(Vector3 value)
        {
            return string.Format("({0:0.###},{1:0.###},{2:0.###})", value.x, value.y, value.z);
        }
    }
}
