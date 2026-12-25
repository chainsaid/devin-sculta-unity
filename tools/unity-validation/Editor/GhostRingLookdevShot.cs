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
            RenderSettings.ambientLight = new Color(0.140f, 0.130f, 0.128f, 1.0f);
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

            CreateEarthBackdrop(root);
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

            // Reference-like wide lateral oblique view: the camera looks mostly across the
            // spine rather than down it, so the three habitat rings separate horizontally
            // instead of collapsing into nested concentric circles.
            Vector3 heroTarget = bounds.center + new Vector3(0f, 0f, 0f);
            RenderShot(
                root,
                "ghost_ring_unity_hero.png",
                bounds.center + new Vector3(-180f, 82f, 112f),
                heroTarget,
                42f,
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

            Vector3 habitatTarget = bounds.center + new Vector3(24f, -38f, 43f);
            RenderShot(
                root,
                "ghost_ring_unity_habitat_arc.png",
                habitatTarget + new Vector3(56f, 26f, 78f),
                habitatTarget,
                32f,
                Path.Combine(outRoot, "ghost_ring_unity_habitat_arc.png"));

            Vector3 serviceTarget = bounds.center + new Vector3(27f, -47f, 47f);
            RenderShot(
                root,
                "ghost_ring_unity_service_detail.png",
                serviceTarget + new Vector3(28f, 28f, 45f),
                serviceTarget,
                30f,
                Path.Combine(outRoot, "ghost_ring_unity_service_detail.png"));

            Vector3 armorTarget = bounds.center + new Vector3(54f, 4f, 48f);
            RenderShot(
                root,
                "ghost_ring_unity_armor_detail.png",
                armorTarget + new Vector3(28f, 16f, 38f),
                armorTarget,
                30f,
                Path.Combine(outRoot, "ghost_ring_unity_armor_detail.png"));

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


        private static void CreateEarthBackdrop(GameObject root)
        {
            var earth = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            earth.name = "ghost ring validation curved earth backdrop";
            earth.transform.SetParent(root.transform, false);
            earth.transform.position = new Vector3(0f, -685f, 0f);
            earth.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            earth.transform.localScale = Vector3.one * 1200f;
            var earthCollider = earth.GetComponent<Collider>();
            if (earthCollider != null)
                UnityEngine.Object.DestroyImmediate(earthCollider);
            var earthRenderer = earth.GetComponent<MeshRenderer>();
            earthRenderer.shadowCastingMode = ShadowCastingMode.Off;
            earthRenderer.receiveShadows = false;

            Shader unlit = Shader.Find("Universal Render Pipeline/Unlit");
            if (unlit == null)
                unlit = Shader.Find("Unlit/Texture");
            var earthMaterial = new Material(unlit) { name = "ghost ring validation earth material" };
            if (earthMaterial.HasProperty("_BaseColor"))
                earthMaterial.SetColor("_BaseColor", Color.white);
            if (earthMaterial.HasProperty("_Color"))
                earthMaterial.SetColor("_Color", Color.white);
            Texture2D earthTexture = ValidationProceduralAgingUtility.CreateValidationEarthTexture();
            if (earthMaterial.HasProperty("_BaseMap"))
                earthMaterial.SetTexture("_BaseMap", earthTexture);
            if (earthMaterial.HasProperty("_MainTex"))
                earthMaterial.SetTexture("_MainTex", earthTexture);
            if (earthMaterial.HasProperty("_BaseMap_ST"))
                earthMaterial.SetVector("_BaseMap_ST", new Vector4(5.0f, 3.0f, 0.05f, 0.12f));
            if (earthMaterial.HasProperty("_MainTex_ST"))
                earthMaterial.SetVector("_MainTex_ST", new Vector4(5.0f, 3.0f, 0.05f, 0.12f));
            earthRenderer.sharedMaterial = earthMaterial;

            var atmosphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            atmosphere.name = "ghost ring validation thin atmosphere shell";
            atmosphere.transform.SetParent(root.transform, false);
            atmosphere.transform.position = earth.transform.position;
            atmosphere.transform.localScale = Vector3.one * 1260f;
            var atmosphereCollider = atmosphere.GetComponent<Collider>();
            if (atmosphereCollider != null)
                UnityEngine.Object.DestroyImmediate(atmosphereCollider);
            var atmosphereRenderer = atmosphere.GetComponent<MeshRenderer>();
            atmosphereRenderer.shadowCastingMode = ShadowCastingMode.Off;
            atmosphereRenderer.receiveShadows = false;
            atmosphereRenderer.sharedMaterial = MakeTransparentUnlitValidationMaterial(
                "ghost ring validation atmosphere material",
                new Color(0.15f, 0.45f, 1.0f, 0.115f));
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
            key.shadowStrength = 0.84f;
            keyGo.transform.rotation = Quaternion.Euler(38f, 138f, 8f);
            RenderSettings.sun = key;

            var earthshineGo = new GameObject("ghost ring earthshine uplight");
            earthshineGo.transform.SetParent(root.transform, false);
            var earthshine = earthshineGo.AddComponent<Light>();
            earthshine.type = LightType.Directional;
            earthshine.color = new Color(0.22f, 0.42f, 0.72f, 1.0f);
            earthshine.intensity = 0.55f;
            earthshine.shadows = LightShadows.None;
            earthshineGo.transform.rotation = Quaternion.Euler(-68f, 24f, -6f);

            var rimGo = new GameObject("ghost ring opposite bounce fill");
            rimGo.transform.SetParent(root.transform, false);
            var rim = rimGo.AddComponent<Light>();
            rim.type = LightType.Directional;
            rim.color = new Color(0.55f, 0.60f, 0.68f, 1.0f);
            rim.intensity = 0.90f;
            rim.shadows = LightShadows.None;
            rimGo.transform.rotation = Quaternion.Euler(38f, -42f, 8f);

            // Broad low-intensity interior practicals make the inhabited window rows contribute
            // to nearby structure without pretending that the static emissive lenses are final lights.
            int practicalIndex = 0;
            foreach (float ringZ in new[] { -43.2f, 0f, 43.2f })
            {
                for (int j = 0; j < 4; j++)
                {
                    float angle = Mathf.Deg2Rad * (45f + j * 90f);
                    float x = Mathf.Cos(angle) * 52f;
                    float y = Mathf.Sin(angle) * 52f;
                    float z = ringZ + (j % 2 == 0 ? -1.6f : 1.6f);
                    var go = new GameObject("habitat warm practical " + practicalIndex++);
                    go.transform.SetParent(root.transform, false);
                    go.transform.position = bounds.center + new Vector3(x, y, z);
                    var light = go.AddComponent<Light>();
                    light.type = LightType.Point;
                    light.color = new Color(1.0f, 0.56f, 0.25f, 1.0f);
                    light.range = 18f;
                    light.intensity = j % 2 == 0 ? 560.0f : 380.0f;
                    light.shadows = LightShadows.None;
                }
            }
        }

        private sealed class AgingTextures
        {
            public Texture2D Heavy;
            public Texture2D HeavyMr;
            public Texture2D Medium;
            public Texture2D MediumMr;
            public Texture2D Tank;
            public Texture2D TankMr;
            public Texture2D Subtle;
            public Texture2D SubtleMr;
        }

        private static void ApplyLookdevMaterials(GameObject assembly)
        {
            var renderers = assembly.GetComponentsInChildren<MeshRenderer>(true);
            var cache = new Dictionary<string, Material>();
            var agingTextures = new AgingTextures
            {
                Heavy = ValidationProceduralAgingUtility.CreateGrimeTexture("ghost ring validation heavy hull grime", 2311, 0.22f),
                HeavyMr = ValidationProceduralAgingUtility.CreateMetallicRoughnessTexture("ghost ring validation heavy hull roughness", 2311, 0.22f),
                Medium = ValidationProceduralAgingUtility.CreateGrimeTexture("ghost ring validation medium industrial grime", 7331, 0.12f),
                MediumMr = ValidationProceduralAgingUtility.CreateMetallicRoughnessTexture("ghost ring validation medium industrial roughness", 7331, 0.12f),
                Tank = ValidationProceduralAgingUtility.CreateOxidizedMetalTexture("ghost ring validation oxidized tank grime", 4217, 0.30f),
                TankMr = ValidationProceduralAgingUtility.CreateMetallicRoughnessTexture("ghost ring validation oxidized tank roughness", 4217, 0.20f),
                Subtle = ValidationProceduralAgingUtility.CreateGrimeTexture("ghost ring validation subtle metal grime", 9173, 0.08f),
                SubtleMr = ValidationProceduralAgingUtility.CreateMetallicRoughnessTexture("ghost ring validation subtle metal roughness", 9173, 0.08f)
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
                        if (TryGetAgingProfile(source[i].name, out float uvScale, out Texture2D grime, out Texture2D mrGrime, agingTextures) &&
                            material.HasProperty("baseColorTexture"))
                        {
                            float ox = StableHash01(key + "/ageox");
                            float oy = StableHash01(key + "/ageoy");
                            float tileScale = Mathf.Lerp(0.90f, 1.12f, StableHash01(key + "/agetile"));
                            material.SetTexture("baseColorTexture", grime);
                            if (material.HasProperty("metallicRoughnessTexture"))
                                material.SetTexture("metallicRoughnessTexture", mrGrime);
                            if (material.HasProperty("baseColorTexture_ST"))
                                material.SetVector("baseColorTexture_ST", new Vector4(tileScale, tileScale, ox, oy));
                            if (material.HasProperty("metallicRoughnessTexture_ST"))
                                material.SetVector("metallicRoughnessTexture_ST", new Vector4(tileScale, tileScale, ox, oy));
                        }
                        cache[key] = material;
                    }
                    tuned[i] = material;
                    tunedSlots++;
                    if (!rendererNeedsAgingMesh &&
                        TryGetAgingProfile(source[i].name, out float slotUvScale, out Texture2D _, out Texture2D _, agingTextures) &&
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
                            authoredUvMeshes++;
                        // Authored Sculta UVs prove that the export path can carry TEXCOORD_0,
                        // but their per-island texel density is still inconsistent. For this
                        // assembly-scale aging preview use world-scale planar UV clones even
                        // when authored UVs exist; otherwise the same grime texture compresses
                        // into noisy speckle on some armor tiles and broad blotches on others.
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
            Debug.Log("GhostRingLookdev tuned renderers=" + renderers.Length + " slots=" + tunedSlots + " material variants=" + cache.Count + " aged meshes=" + agedMeshes + " authored uv source meshes=" + authoredUvMeshes + " (planar aging override)");
        }

        private static bool TryGetAgingProfile(string materialName, out float uvScale, out Texture2D texture, out Texture2D mrTexture, AgingTextures textures)
        {
            string n = materialName.ToLowerInvariant();
            uvScale = 0f;
            texture = null;
            mrTexture = null;
            if (n.Contains("window") || n.Contains("light") || n.Contains("status") || n.Contains("vegetation") ||
                n.Contains("park") || n.Contains("green_glass") || n.Contains("small_window"))
                return false;
            if (n.Contains("armor") || n.Contains("ivory") || n.Contains("patch") || n.Contains("plate") || n.Contains("hull") || n.Contains("cover") || n.Contains("hoop_lap"))
            {
                uvScale = 0.12f;
                texture = textures.Heavy;
                mrTexture = textures.HeavyMr;
                return true;
            }
            if (n.Contains("tank") || n.Contains("dome") || n.Contains("collar"))
            {
                uvScale = 0.34f;
                texture = textures.Tank;
                mrTexture = textures.TankMr;
                return true;
            }
            if (n.Contains("spine") || n.Contains("casing"))
            {
                uvScale = 0.48f;
                texture = textures.Medium;
                mrTexture = textures.MediumMr;
                return true;
            }
            if (n.Contains("truss") || n.Contains("frame") || n.Contains("hoop") || n.Contains("rib") || n.Contains("facade_substrate"))
            {
                uvScale = 0.78f;
                texture = textures.Subtle;
                mrTexture = textures.SubtleMr;
                return true;
            }
            if (n.Contains("habitat") || n.Contains("terrace") || n.Contains("deck") || n.Contains("tower"))
            {
                uvScale = 0.86f;
                texture = textures.Subtle;
                mrTexture = textures.SubtleMr;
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

            bool largeArchitecturalGlow = n.Contains("facade_substrate") || n.Contains("window_backing");
            bool emissive = !largeArchitecturalGlow &&
                (n.Contains("window") || n.Contains("light") || n.Contains("status") || n.Contains("hab_row"));
            bool armor = !n.Contains("assembly_hab_") && (n.Contains("armor") || n.Contains("ivory") || n.Contains("patch") || n.Contains("plate") || n.Contains("hull") || n.Contains("cover") || n.Contains("hoop_lap"));
            bool primaryStructure = n.Contains("frame_worn") || n.Contains("frame_edge") || n.Contains("spoke_steel") ||
                n.Contains("spoke_web_bright") || n.Contains("spoke_hoop_bright") || n.Contains("bay_leg_steel") ||
                n.Contains("bay_hoop_steel") || n.Contains("bay_diag_bright") || n.Contains("open_depth_diag_bright") ||
                n.Contains("cradle_steel") || n.Contains("support_steel") || n.Contains("radiator_frame");
            bool secondaryLattice = n.Contains("open_depth_diag_dark") || n.Contains("open_hoop_dark") ||
                n.Contains("open_rib") || n.Contains("open_midrib") || n.Contains("open_rearrib") || n.Contains("open_cage_diag") ||
                n.Contains("spoke_web_dark") || n.Contains("facade_dark");
            bool darkMetal = n.Contains("dark") || n.Contains("truss") || n.Contains("frame") || n.Contains("hoop") || n.Contains("endcap") || n.Contains("spine") || n.Contains("node");
            bool copper = n.Contains("copper") || n.Contains("pipe_red") || n.Contains("cable_red");
            bool tankCap = n.Contains("ring_tank_dome") || n.Contains("ring_tank_aux_cap");
            bool tankEquipment = n.Contains("tank_ochre") || n.Contains("ring_tank_aux_ochre") ||
                n.Contains("ring_tank_micro_ochre") || n.Contains("cargo_canister_ochre") ||
                n.Contains("open_equipment_ochre") || n.Contains("tank_dome_ochre");
            bool tankHardware = n.Contains("tank_band") || n.Contains("tank_collar") ||
                n.Contains("tank_hoop") || n.Contains("tank_manifold") || n.Contains("tank_valve");
            bool habitatArchitecture = n.Contains("assembly_hab_");
            bool vegetation = n.Contains("vegetation") || n.Contains("park") || n.Contains("green_glass") || n.Contains("_veg_") || n.Contains("_garden");
            bool rubber = n.Contains("rubber") || n.Contains("black");

            float valueJitter = Mathf.Lerp(0.90f, 1.055f, hash);
            float hueWarmth = Mathf.Lerp(-0.035f, 0.035f, StableHash01(source.name + "warm" + bucket));
            Color tuned = baseColor;

            if (tankCap)
            {
                tuned = new Color(
                    Mathf.Clamp01(baseColor.r * Mathf.Lerp(0.88f, 1.04f, hash)),
                    Mathf.Clamp01(baseColor.g * Mathf.Lerp(0.86f, 1.00f, hash)),
                    Mathf.Clamp01(baseColor.b * Mathf.Lerp(0.92f, 1.06f, hash)),
                    baseColor.a);
                SetFloatIfPresent(material, "_Metallic", Mathf.Lerp(0.12f, 0.24f, hash));
                SetFloatIfPresent(material, "_Smoothness", Mathf.Lerp(0.30f, 0.44f, hash));
            }
            else if (armor)
            {
                tuned = new Color(
                    Mathf.Clamp01(baseColor.r * valueJitter * (1.00f + hueWarmth * 0.5f)),
                    Mathf.Clamp01(baseColor.g * valueJitter * (0.99f + hueWarmth * 0.2f)),
                    Mathf.Clamp01(baseColor.b * valueJitter * (0.96f - hueWarmth * 0.1f)),
                    baseColor.a);
                if (n.Contains("armor_patch"))
                {
                    Color patchMid = new Color(0.50f, 0.49f, 0.44f, baseColor.a);
                    tuned = Color.Lerp(tuned, patchMid, 0.30f);
                }
                if (n.Contains("armor_tile_edge") || n.Contains("panel_seam"))
                {
                    Color seamLift = new Color(0.38f, 0.37f, 0.32f, baseColor.a);
                    tuned = Color.Lerp(tuned, seamLift, 0.34f);
                }
                SetFloatIfPresent(material, "_Metallic", Mathf.Lerp(0.08f, 0.24f, hash));
                SetFloatIfPresent(material, "_Smoothness", Mathf.Lerp(0.26f, 0.43f, 1f - hash));
            }
            else if (habitatArchitecture)
            {
                float lift = Mathf.Lerp(0.86f, 1.06f, hash);
                tuned = new Color(
                    Mathf.Clamp01(baseColor.r * lift * (1.00f + hueWarmth * 0.20f)),
                    Mathf.Clamp01(baseColor.g * lift),
                    Mathf.Clamp01(baseColor.b * lift * (0.98f - hueWarmth * 0.10f)),
                    baseColor.a);
                SetFloatIfPresent(material, "_Metallic", Mathf.Lerp(0.14f, 0.30f, hash));
                SetFloatIfPresent(material, "_Smoothness", Mathf.Lerp(0.38f, 0.52f, hash));
            }
            else if (primaryStructure)
            {
                float lift = Mathf.Lerp(0.86f, 1.06f, hash);
                tuned = new Color(
                    Mathf.Clamp01(baseColor.r * lift * (1.00f + hueWarmth * 0.25f)),
                    Mathf.Clamp01(baseColor.g * lift),
                    Mathf.Clamp01(baseColor.b * lift * (0.98f - hueWarmth * 0.10f)),
                    baseColor.a);
                SetFloatIfPresent(material, "_Metallic", Mathf.Lerp(0.20f, 0.34f, hash));
                SetFloatIfPresent(material, "_Smoothness", Mathf.Lerp(0.32f, 0.48f, hash));
            }
            else if (secondaryLattice)
            {
                float lift = Mathf.Lerp(1.02f, 1.36f, hash);
                tuned = new Color(
                    Mathf.Clamp01(baseColor.r * lift),
                    Mathf.Clamp01(baseColor.g * lift),
                    Mathf.Clamp01(baseColor.b * lift * 1.03f),
                    baseColor.a);
                SetFloatIfPresent(material, "_Metallic", Mathf.Lerp(0.14f, 0.26f, hash));
                SetFloatIfPresent(material, "_Smoothness", Mathf.Lerp(0.30f, 0.46f, hash));
            }
            else if (tankHardware)
            {
                tuned = new Color(
                    Mathf.Clamp01(baseColor.r * Mathf.Lerp(0.90f, 1.10f, hash)),
                    Mathf.Clamp01(baseColor.g * Mathf.Lerp(0.82f, 1.00f, hash)),
                    Mathf.Clamp01(baseColor.b * Mathf.Lerp(0.58f, 0.78f, hash)),
                    baseColor.a);
                SetFloatIfPresent(material, "_Metallic", Mathf.Lerp(0.24f, 0.44f, hash));
                SetFloatIfPresent(material, "_Smoothness", Mathf.Lerp(0.26f, 0.42f, hash));
            }
            else if (darkMetal)
            {
                tuned = new Color(
                    Mathf.Clamp01(baseColor.r * Mathf.Lerp(0.88f, 1.18f, hash)),
                    Mathf.Clamp01(baseColor.g * Mathf.Lerp(0.90f, 1.19f, hash)),
                    Mathf.Clamp01(baseColor.b * Mathf.Lerp(0.94f, 1.22f, hash)),
                    baseColor.a);
                SetFloatIfPresent(material, "_Metallic", Mathf.Lerp(0.28f, 0.52f, hash));
                SetFloatIfPresent(material, "_Smoothness", Mathf.Lerp(0.22f, 0.42f, hash));
            }
            else if (tankEquipment)
            {
                tuned = new Color(
                    Mathf.Clamp01(baseColor.r * Mathf.Lerp(1.10f, 1.24f, hash)),
                    Mathf.Clamp01(baseColor.g * Mathf.Lerp(1.02f, 1.14f, hash)),
                    Mathf.Clamp01(baseColor.b * Mathf.Lerp(0.82f, 0.96f, hash)),
                    baseColor.a);
                SetFloatIfPresent(material, "_Metallic", Mathf.Lerp(0.12f, 0.24f, hash));
                SetFloatIfPresent(material, "_Smoothness", Mathf.Lerp(0.32f, 0.46f, hash));
            }
            else if (copper)
            {
                tuned = new Color(
                    Mathf.Clamp01(baseColor.r * Mathf.Lerp(0.62f, 0.88f, hash)),
                    Mathf.Clamp01(baseColor.g * Mathf.Lerp(0.58f, 0.86f, hash)),
                    Mathf.Clamp01(baseColor.b * Mathf.Lerp(0.50f, 0.76f, hash)),
                    baseColor.a);
                SetFloatIfPresent(material, "_Metallic", 0.30f);
                SetFloatIfPresent(material, "_Smoothness", Mathf.Lerp(0.24f, 0.36f, hash));
            }
            else if (vegetation)
            {
                float canopyLift = Mathf.Lerp(0.82f, 1.18f, hash);
                tuned = new Color(
                    Mathf.Clamp01(baseColor.r * 1.25f + 0.020f * canopyLift),
                    Mathf.Clamp01(baseColor.g * 1.65f + 0.050f * canopyLift),
                    Mathf.Clamp01(baseColor.b * 1.10f + 0.014f * canopyLift),
                    baseColor.a);
                SetFloatIfPresent(material, "_Metallic", 0.0f);
                SetFloatIfPresent(material, "_Smoothness", 0.30f);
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
                Color emission = material.HasProperty("_BaseColor") || material.HasProperty("baseColorFactor") ? tuned : baseColor;
                float emissionBoost = largeArchitecturalGlow
                    ? Mathf.Lerp(0.42f, 0.82f, hash)
                    : n.Contains("strip_light")
                        ? Mathf.Lerp(5.2f, 7.5f, hash)
                        : n.Contains("small_window") || n.Contains("point_window")
                            ? Mathf.Lerp(3.0f, 4.2f, hash)
                            : Mathf.Lerp(1.3f, 2.4f, hash);
                if (material.HasProperty("emissiveFactor"))
                    material.SetColor("emissiveFactor", emission * emissionBoost);
                if (material.HasProperty("_EmissionColor"))
                {
                    material.SetColor("_EmissionColor", emission * emissionBoost);
                    material.EnableKeyword("_EMISSION");
                }
            }

            SetBaseColor(material, tuned);
            return material;
        }

        private static Color GetBaseColor(Material material)
        {
            if (material.HasProperty("baseColorFactor"))
                return material.GetColor("baseColorFactor");
            if (material.HasProperty("_BaseColor"))
                return material.GetColor("_BaseColor");
            if (material.HasProperty("_Color"))
                return material.GetColor("_Color");
            return Color.gray;
        }

        private static void SetBaseColor(Material material, Color color)
        {
            if (material.HasProperty("baseColorFactor"))
                material.SetColor("baseColorFactor", color);
            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Color"))
                material.SetColor("_Color", color);
        }

        private static void SetFloatIfPresent(Material material, string property, float value)
        {
            if (material.HasProperty(property))
                material.SetFloat(property, value);
            if (property == "_Metallic" && material.HasProperty("metallicFactor"))
                material.SetFloat("metallicFactor", value);
            if (property == "_Smoothness" && material.HasProperty("roughnessFactor"))
                material.SetFloat("roughnessFactor", Mathf.Clamp01(1.0f - value));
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
            colorAdjustments.contrast.value = 14f;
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
            grain.intensity.value = 0.026f;
            grain.response.value = 0.86f;
        }

        private static void RenderShot(GameObject root, string cameraName, Vector3 position, Vector3 target, float fov, string outputPath)
        {
            var cameraGo = new GameObject(cameraName);
            cameraGo.transform.SetParent(root.transform, false);
            var camera = cameraGo.AddComponent<Camera>();
            camera.fieldOfView = fov;
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 2000f;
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
