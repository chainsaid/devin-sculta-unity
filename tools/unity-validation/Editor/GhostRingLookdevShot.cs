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

            CreateStarfieldBackdrop(root);
            CreateEarthBackdrop(root);
            CreateDistantGhostFleet(root);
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

            // Reference-01-like framing from the thick -Z spine bay with stenciled GF-731 band
            // looking past all three receding rings toward the far tapering spire over Earth.
            Vector3 eye = bounds.center + new Vector3(-96f, 18f, -142f);
            Vector3 aim = bounds.center + new Vector3(0f, -4f, 14f);
            RenderShot(root, "ghost_ring_unity_ref01_framing.png", eye, aim, 48f,
                Path.Combine(outRoot, "ghost_ring_unity_ref01_framing.png"));

            // Keep all original station diagnostics intact. Test the same hand kit
            // used by other scenes against the actual Sculta platform in world space.
            AddEvaPlatform(root.transform, eye, Quaternion.LookRotation(aim - eye));
            RenderShot(root, "ghost_ring_unity_ref01_eva.png", eye, aim, 48f,
                Path.Combine(outRoot, "ghost_ring_unity_ref01_eva.png"));
            AssetDatabase.SaveAssets();
        }

        private static void AddEvaPlatform(Transform parent, Vector3 eye, Quaternion view)
        {
            const string path = "Assets/ValidationContent/GLB/eva_service_platform.glb";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null) throw new InvalidDataException("Missing " + path);
            var platform = UnityEngine.Object.Instantiate(prefab, parent);
            // Top tube in eva_service_platform.sculta, between the last two posts.
            var railPoint = new Vector3(0.948f, 1.05f, 0.615f);
            Vector3 grip = eye + view * new Vector3(-0.267f, -0.168f, 0.68f);
            Quaternion frame = view * Quaternion.Euler(-7f, 12f, -17f);
            platform.transform.SetPositionAndRotation(grip - frame * railPoint, frame);
            foreach (var renderer in platform.GetComponentsInChildren<MeshRenderer>())
            {
                if (!renderer.sharedMaterial.name.Contains("safety_rail_yellow")) continue;
                var filter = renderer.GetComponent<MeshFilter>();
                filter.sharedMesh = ValidationProceduralAgingUtility.CreatePlanarUvMesh(filter.sharedMesh, 9f);
                var paint = new Material(renderer.sharedMaterial);
                SetBaseColor(paint, new Color(0.89f, 0.64f, 0.21f));
                ApplyAgingTextureSet(paint, new AgingProfile {
                    Albedo = ValidationProceduralAgingUtility.CreateGrimeTexture("EVA rail wear", 4103, 1.3f)
                }, "safety_rail_yellow");
                renderer.sharedMaterial = paint;
            }

            // Local reflected light from the platform, confined to the foreground.
            var fill = new GameObject("EVA platform bounce").AddComponent<Light>();
            fill.transform.SetParent(platform.transform, false);
            fill.transform.position = grip + view * new Vector3(0.04f, 0.22f, -0.24f);
            fill.type = LightType.Point;
            fill.range = 0.75f;
            fill.color = new Color(0.85f, 0.91f, 1f);
            fill.intensity = 0.09f;

            var hands = new SharedEvaHands();
            // Roll the wrist around the tube without moving the contact centre.
            var hand = hands.AtGrip(EvaHand.Left, platform.transform, grip,
                frame * Quaternion.AngleAxis(-17f, Vector3.right));
            float error = Vector3.Distance(hand.transform.TransformPoint(SharedEvaHands.LeftRailCenter),
                platform.transform.TransformPoint(railPoint));
            if (error > 0.0001f)
                throw new InvalidDataException("EVA grip displaced by " + error + " m");
            Debug.Log("GhostRingLookdev platform grip center error (m)=" + error);
        }

        private static void CreateDistantGhostFleet(GameObject root)
        {
            var fleetRoot = new GameObject("ghost ring validation distant fleet");
            fleetRoot.transform.SetParent(root.transform, false);

            Shader lit = Shader.Find("Universal Render Pipeline/Lit");
            if (lit == null)
                lit = Shader.Find("Standard");
            var mat = new Material(lit) { name = "distant ghost fleet matte hull" };
            SetBaseColor(mat, new Color(0.58f, 0.61f, 0.66f, 1.0f));
            SetFloatIfPresent(mat, "_Metallic", 0.18f);
            SetFloatIfPresent(mat, "_Smoothness", 0.22f);

            BuildDistantStation(fleetRoot.transform, "distant_sister_a",
                new Vector3(-18f, 118f, 405f), Quaternion.Euler(8f, 32f, -6f), 0.28f, mat);
            BuildDistantStation(fleetRoot.transform, "distant_sister_b",
                new Vector3(-56f, 46f, 495f), Quaternion.Euler(-4f, 24f, 10f), 0.18f, mat);
        }

        private static void BuildDistantStation(
            Transform parent,
            string name,
            Vector3 position,
            Quaternion rotation,
            float scale,
            Material material)
        {
            var station = new GameObject(name);
            station.transform.SetParent(parent, false);
            station.transform.position = position;
            station.transform.rotation = rotation;
            station.transform.localScale = Vector3.one * scale;

            // Slim tapered spine.
            var spine = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            spine.name = name + "_spine";
            spine.transform.SetParent(station.transform, false);
            spine.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            spine.transform.localScale = new Vector3(9f, 112f, 9f);
            StripColliderAndAssign(spine, material);

            // Three habitat rings built from 12-segment rectangular bars + 4 radial spokes.
            float[] ringZs = { -43.2f, 0f, 43.2f };
            const int segs = 12;
            const float radius = 54f;
            float segLen = 2f * radius * Mathf.Tan(Mathf.PI / segs) * 1.03f;
            for (int ri = 0; ri < ringZs.Length; ri++)
            {
                float rz = ringZs[ri];
                for (int si = 0; si < segs; si++)
                {
                    float ang = si * (360f / segs);
                    float rad = ang * Mathf.Deg2Rad;
                    var bar = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    bar.name = name + "_r" + ri + "_s" + si;
                    bar.transform.SetParent(station.transform, false);
                    bar.transform.localPosition = new Vector3(Mathf.Cos(rad) * radius, Mathf.Sin(rad) * radius, rz);
                    bar.transform.localRotation = Quaternion.Euler(0f, 0f, ang);
                    bar.transform.localScale = new Vector3(11f, segLen, 9f);
                    StripColliderAndAssign(bar, material);
                }
                for (int sp = 0; sp < 4; sp++)
                {
                    float ang = 45f + sp * 90f;
                    var spoke = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    spoke.name = name + "_r" + ri + "_sp" + sp;
                    spoke.transform.SetParent(station.transform, false);
                    spoke.transform.localPosition = new Vector3(0f, 0f, rz);
                    spoke.transform.localRotation = Quaternion.Euler(0f, 0f, ang);
                    spoke.transform.localScale = new Vector3(radius * 2f - 4f, 1.8f, 1.8f);
                    StripColliderAndAssign(spoke, material);
                }
            }
        }

        private static void StripColliderAndAssign(GameObject go, Material material)
        {
            var col = go.GetComponent<Collider>();
            if (col != null)
                UnityEngine.Object.DestroyImmediate(col);
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = material;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
        }

        private static void CreateStarfieldBackdrop(GameObject root)
        {
            Mesh domeMesh = ValidationProceduralAgingUtility.CreateHighResSphereMesh(
                "ghost ring validation starfield dome mesh", 96, 48, 0.5f);
            var dome = new GameObject("ghost ring validation starfield dome");
            dome.transform.SetParent(root.transform, false);
            dome.transform.position = Vector3.zero;
            dome.transform.localScale = Vector3.one * 3400f;
            dome.AddComponent<MeshFilter>().sharedMesh = domeMesh;
            var domeRenderer = dome.AddComponent<MeshRenderer>();
            domeRenderer.shadowCastingMode = ShadowCastingMode.Off;
            domeRenderer.receiveShadows = false;

            Texture2D starTex = ValidationProceduralAgingUtility.CreateValidationStarfieldTexture();
            const string shaderSource = @"Shader ""Hidden/DeepOrbit/StarfieldDome""
{
    Properties
    {
        _MainTex (""Starfield"", 2D) = ""black"" {}
    }
    SubShader
    {
        Tags { ""RenderType""=""Background"" ""Queue""=""Background"" ""RenderPipeline""=""UniversalPipeline"" }
        Pass
        {
            Cull Front
            ZWrite Off
            ZTest LEqual
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include ""Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl""
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };
            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }
            half4 frag(Varyings input) : SV_Target
            {
                half3 col = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv).rgb;
                return half4(col, 1.0);
            }
            ENDHLSL
        }
    }
}";
            Shader shader = ShaderUtil.CreateShaderAsset(shaderSource);
            Material mat;
            if (shader != null && !ShaderUtil.ShaderHasError(shader) && shader.isSupported)
            {
                mat = new Material(shader) { name = "ghost ring validation starfield material" };
                mat.SetTexture("_MainTex", starTex);
                mat.renderQueue = (int)RenderQueue.Background;
                Debug.Log("GhostRingLookdev compiled starfield shader Hidden/DeepOrbit/StarfieldDome");
            }
            else
            {
                Shader fallback = Shader.Find("Universal Render Pipeline/Unlit");
                mat = new Material(fallback) { name = "ghost ring validation starfield fallback material" };
                if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", starTex);
                if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", Color.white);
                mat.renderQueue = (int)RenderQueue.Background;
                Debug.LogWarning("GhostRingLookdev starfield shader failed; using URP Unlit fallback.");
            }
            domeRenderer.sharedMaterial = mat;
        }


        private static void CreateEarthBackdrop(GameObject root)
        {
            Mesh sphereMesh = ValidationProceduralAgingUtility.CreateHighResSphereMesh(
                "ghost ring validation highres sphere mesh", 160, 80, 0.5f);

            var earth = new GameObject("ghost ring validation curved earth backdrop");
            earth.transform.SetParent(root.transform, false);
            earth.transform.position = new Vector3(0f, -685f, 0f);
            // Keep UV poles at the distant +/-Z horizon so the visible orbital cap is distortion-free.
            earth.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            earth.transform.localScale = Vector3.one * 1200f;
            var earthFilter = earth.AddComponent<MeshFilter>();
            earthFilter.sharedMesh = sphereMesh;
            var earthRenderer = earth.AddComponent<MeshRenderer>();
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
            // 2:1 equirectangular map uses equal u/v scale for isotropic clouds near the equator.
            if (earthMaterial.HasProperty("_BaseMap_ST"))
                earthMaterial.SetVector("_BaseMap_ST", new Vector4(2.8f, 2.8f, 0.18f, 0.22f));
            if (earthMaterial.HasProperty("_MainTex_ST"))
                earthMaterial.SetVector("_MainTex_ST", new Vector4(2.8f, 2.8f, 0.18f, 0.22f));
            earthRenderer.sharedMaterial = earthMaterial;

            // Inner Rayleigh horizon rim scatter (additive Back-culled shell just above surface).
            var innerAtmo = new GameObject("ghost ring validation rayleigh rim atmosphere");
            innerAtmo.transform.SetParent(root.transform, false);
            innerAtmo.transform.position = earth.transform.position;
            innerAtmo.transform.localScale = Vector3.one * 1205f;
            innerAtmo.AddComponent<MeshFilter>().sharedMesh = sphereMesh;
            var innerRenderer = innerAtmo.AddComponent<MeshRenderer>();
            innerRenderer.shadowCastingMode = ShadowCastingMode.Off;
            innerRenderer.receiveShadows = false;
            innerRenderer.sharedMaterial = CreateAtmosphereMaterial(
                "ghost ring validation rayleigh inner material",
                isOuterHalo: false,
                new Color(0.16f, 0.52f, 1.0f, 0.14f));

            // Outer space-fade halo (additive Front-culled shell fading smoothly to 0 at boundary).
            var outerAtmo = new GameObject("ghost ring validation outer atmosphere halo");
            outerAtmo.transform.SetParent(root.transform, false);
            outerAtmo.transform.position = earth.transform.position;
            outerAtmo.transform.localScale = Vector3.one * 1242f;
            outerAtmo.AddComponent<MeshFilter>().sharedMesh = sphereMesh;
            var outerRenderer = outerAtmo.AddComponent<MeshRenderer>();
            outerRenderer.shadowCastingMode = ShadowCastingMode.Off;
            outerRenderer.receiveShadows = false;
            outerRenderer.sharedMaterial = CreateAtmosphereMaterial(
                "ghost ring validation rayleigh outer halo material",
                isOuterHalo: true,
                new Color(0.14f, 0.45f, 0.98f, 0.08f));
        }

        private static Material CreateAtmosphereMaterial(string name, bool isOuterHalo, Color fallbackColor)
        {
            string shaderName = isOuterHalo
                ? "Hidden/DeepOrbit/OuterAtmosphereHalo"
                : "Hidden/DeepOrbit/InnerRayleighRim";
            string shaderSource = isOuterHalo
                ? @"Shader ""Hidden/DeepOrbit/OuterAtmosphereHalo""
{
    Properties
    {
        _InnerColor (""Inner Color"", Color) = (0.68, 0.90, 1.0, 1.0)
        _OuterColor (""Outer Color"", Color) = (0.08, 0.34, 0.95, 1.0)
        _Intensity (""Intensity"", Float) = 0.85
    }
    SubShader
    {
        Tags { ""RenderType""=""Transparent"" ""Queue""=""Transparent+10"" ""RenderPipeline""=""UniversalPipeline"" }
        Pass
        {
            Cull Front
            ZWrite Off
            ZTest LEqual
            Blend SrcAlpha One
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include ""Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl""
            CBUFFER_START(UnityPerMaterial)
                half4 _InnerColor;
                half4 _OuterColor;
                half _Intensity;
            CBUFFER_END
            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 normalWS : TEXCOORD0; float3 positionWS : TEXCOORD1; };
            Varyings vert(Attributes input)
            {
                Varyings output;
                float3 posWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionWS = posWS;
                output.positionCS = TransformWorldToHClip(posWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }
            half4 frag(Varyings input) : SV_Target
            {
                float3 N = normalize(input.normalWS);
                float3 V = GetWorldSpaceNormalizeViewDir(input.positionWS);
                float ndotv = saturate(dot(-N, V));
                float fade = smoothstep(0.0, 0.26, ndotv);
                float glow = pow(fade, 2.6) * _Intensity;
                half3 col = lerp(_OuterColor.rgb, _InnerColor.rgb, pow(fade, 1.4));
                return half4(col * glow, saturate(glow));
            }
            ENDHLSL
        }
    }
}"
                : @"Shader ""Hidden/DeepOrbit/InnerRayleighRim""
{
    Properties
    {
        _MidColor (""Mid Color"", Color) = (0.16, 0.52, 1.0, 1.0)
        _RimColor (""Rim Color"", Color) = (0.76, 0.94, 1.0, 1.0)
        _Intensity (""Intensity"", Float) = 1.10
    }
    SubShader
    {
        Tags { ""RenderType""=""Transparent"" ""Queue""=""Transparent"" ""RenderPipeline""=""UniversalPipeline"" }
        Pass
        {
            Cull Back
            ZWrite Off
            ZTest LEqual
            Blend SrcAlpha One
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include ""Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl""
            CBUFFER_START(UnityPerMaterial)
                half4 _MidColor;
                half4 _RimColor;
                half _Intensity;
            CBUFFER_END
            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 normalWS : TEXCOORD0; float3 positionWS : TEXCOORD1; };
            Varyings vert(Attributes input)
            {
                Varyings output;
                float3 posWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionWS = posWS;
                output.positionCS = TransformWorldToHClip(posWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }
            half4 frag(Varyings input) : SV_Target
            {
                float3 N = normalize(input.normalWS);
                float3 V = GetWorldSpaceNormalizeViewDir(input.positionWS);
                float rim = pow(1.0 - saturate(dot(N, V)), 4.2);
                float glow = rim * _Intensity;
                half3 col = lerp(_MidColor.rgb, _RimColor.rgb, pow(rim, 1.5));
                return half4(col * glow, saturate(glow));
            }
            ENDHLSL
        }
    }
}";

            Shader shader = ShaderUtil.CreateShaderAsset(shaderSource);
            if (shader != null && !ShaderUtil.ShaderHasError(shader) && shader.isSupported)
            {
                var mat = new Material(shader) { name = name };
                Debug.Log("GhostRingLookdev compiled atmosphere shader " + shaderName);
                return mat;
            }
            Debug.LogWarning("GhostRingLookdev atmosphere shader failed for " + shaderName + "; falling back to flat transparent unlit.");
            return MakeTransparentUnlitValidationMaterial(name, fallbackColor);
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
            key.color = new Color(1.0f, 0.955f, 0.895f, 1.0f);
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
            // to nearby structure without creating peach specular blowouts.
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
                    light.color = new Color(1.0f, 0.62f, 0.28f, 1.0f);
                    light.range = 14f;
                    light.intensity = j % 2 == 0 ? 95.0f : 68.0f;
                    light.shadows = LightShadows.None;
                }
            }

            // Subtle warm amber bounce practicals along the spine strip-light stations.
            int spinePracticalIndex = 0;
            foreach (float spineZ in new[] { -64.8f, -21.6f, 21.6f })
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    var go = new GameObject("spine amber practical " + spinePracticalIndex++);
                    go.transform.SetParent(root.transform, false);
                    go.transform.position = bounds.center + new Vector3(side * 5.8f, side * 3.2f, spineZ);
                    var light = go.AddComponent<Light>();
                    light.type = LightType.Point;
                    light.color = new Color(1.0f, 0.56f, 0.18f, 1.0f);
                    light.range = 11f;
                    light.intensity = 42.0f;
                    light.shadows = LightShadows.None;
                }
            }
        }

        private sealed class AgingTextures
        {
            public ValidationProceduralAgingUtility.ProceduralWeatheringSet ArmorPrimary;
            public ValidationProceduralAgingUtility.ProceduralWeatheringSet ArmorPatch;
            public ValidationProceduralAgingUtility.ProceduralWeatheringSet SpineHull;
            public ValidationProceduralAgingUtility.ProceduralWeatheringSet SpineIdBand;
            public Texture2D Tank;
            public Texture2D TankMr;
            public Texture2D Subtle;
            public Texture2D SubtleMr;
        }

        private struct AgingProfile
        {
            public float UvScale;
            public bool UsePolarRingUv;
            public bool UseSpineFlankUv;
            public Texture2D Albedo;
            public Texture2D MetallicRoughness;
            public Texture2D Normal;
            public float NormalScale;
            public Texture2D Occlusion;
            public float OcclusionStrength;
        }

        private static void ApplyLookdevMaterials(GameObject assembly)
        {
            var renderers = assembly.GetComponentsInChildren<MeshRenderer>(true);
            var cache = new Dictionary<string, Material>();
            var agingTextures = new AgingTextures
            {
                ArmorPrimary = ValidationProceduralAgingUtility.CreateHullArmorWeatheringSet("ghost ring validation primary hull armor", 2311, 0.54f, 0.50f, 0.72f),
                ArmorPatch = ValidationProceduralAgingUtility.CreateHullArmorWeatheringSet("ghost ring validation patch hull armor", 5179, 0.56f, 0.52f, 0.66f),
                SpineHull = ValidationProceduralAgingUtility.CreateHullArmorWeatheringSet("ghost ring validation spine hull cladding", 7331, 0.56f, 0.48f, 0.68f),
                SpineIdBand = ValidationProceduralAgingUtility.CreateSpineIdBandWeatheringSet("ghost ring validation spine gf731 band", 8641),
                Tank = ValidationProceduralAgingUtility.CreateOxidizedMetalTexture("ghost ring validation oxidized tank grime", 4217, 0.30f),
                TankMr = ValidationProceduralAgingUtility.CreateMetallicRoughnessTexture("ghost ring validation oxidized tank roughness", 4217, 0.20f),
                Subtle = ValidationProceduralAgingUtility.CreateGrimeTexture("ghost ring validation subtle metal grime", 9173, 0.08f),
                SubtleMr = ValidationProceduralAgingUtility.CreateMetallicRoughnessTexture("ghost ring validation subtle metal roughness", 9173, 0.08f)
            };
            var agedUvMeshes = new Dictionary<string, Mesh>();
            int tunedSlots = 0;
            int agedMeshes = 0;
            int polarUvMeshes = 0;
            int authoredUvMeshes = 0;
            foreach (var renderer in renderers)
            {
                Material[] source = renderer.sharedMaterials;
                if (source == null || source.Length == 0)
                    continue;
                int bucket = Mathf.FloorToInt(StableHash01(TransformPath(renderer.transform)) * 7.999f);
                Material[] tuned = new Material[source.Length];
                float rendererUvScale = 0f;
                bool rendererUsePolarUv = false;
                bool rendererUseSpineFlankUv = false;
                bool rendererNeedsAgingMesh = false;
                for (int i = 0; i < source.Length; i++)
                {
                    if (source[i] == null)
                        continue;
                    string key = source[i].name + "|" + bucket;
                    if (!cache.TryGetValue(key, out Material material))
                    {
                        material = TuneMaterial(source[i], bucket);
                        if (TryGetAgingProfile(source[i], out AgingProfile profile, agingTextures) &&
                            material.HasProperty("baseColorTexture"))
                        {
                            ApplyAgingTextureSet(material, profile, key);
                        }
                        cache[key] = material;
                    }
                    tuned[i] = material;
                    tunedSlots++;
                    if (!rendererNeedsAgingMesh &&
                        TryGetAgingProfile(source[i], out AgingProfile slotProfile, agingTextures) &&
                        source[i].HasProperty("baseColorTexture"))
                    {
                        rendererNeedsAgingMesh = true;
                        rendererUvScale = slotProfile.UvScale;
                        rendererUsePolarUv = slotProfile.UsePolarRingUv;
                        rendererUseSpineFlankUv = slotProfile.UseSpineFlankUv;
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
                        // but their per-island texel density is inconsistent. Use oriented flank
                        // UVs on GF-731 marking panels, metric polar UVs on curved ring armor,
                        // and planar world-scale UVs on spine/other geometry.
                        string meshKey;
                        if (rendererUseSpineFlankUv)
                        {
                            bool flip180 = renderer.transform.TransformDirection(Vector3.up).y < 0f;
                            meshKey = filter.sharedMesh.GetEntityId() + ":" + (flip180 ? "S1" : "S0");
                            if (!agedUvMeshes.TryGetValue(meshKey, out Mesh flankMesh))
                            {
                                flankMesh = ValidationProceduralAgingUtility.CreateSpineFlankStencilUvMesh(filter.sharedMesh, flip180);
                                agedUvMeshes[meshKey] = flankMesh;
                            }
                            filter.sharedMesh = flankMesh;
                        }
                        else
                        {
                            int scaleKey = Mathf.RoundToInt(rendererUvScale * 1000f);
                            meshKey = filter.sharedMesh.GetEntityId() + ":" + scaleKey + ":" + (rendererUsePolarUv ? "P" : "F");
                            if (!agedUvMeshes.TryGetValue(meshKey, out Mesh uvMesh))
                            {
                                uvMesh = rendererUsePolarUv
                                    ? ValidationProceduralAgingUtility.CreateRingPolarUvMesh(filter.sharedMesh, rendererUvScale)
                                    : ValidationProceduralAgingUtility.CreatePlanarUvMesh(filter.sharedMesh, rendererUvScale);
                                agedUvMeshes[meshKey] = uvMesh;
                            }
                            filter.sharedMesh = uvMesh;
                        }
                        agedMeshes++;
                        if (rendererUsePolarUv)
                            polarUvMeshes++;
                    }
                }
            }
            Debug.Log("GhostRingLookdev tuned renderers=" + renderers.Length + " slots=" + tunedSlots + " material variants=" + cache.Count + " aged meshes=" + agedMeshes + " polar uv meshes=" + polarUvMeshes + " authored uv source meshes=" + authoredUvMeshes + " (polar/planar/stencil override)");
        }

        private static void ApplyAgingTextureSet(Material material, AgingProfile profile, string key)
        {
            float ox = profile.UseSpineFlankUv ? 0f : StableHash01(key + "/ageox");
            float oy = profile.UseSpineFlankUv ? 0f : StableHash01(key + "/ageoy");
            float tileScale = profile.UseSpineFlankUv ? 1f : Mathf.Lerp(0.90f, 1.12f, StableHash01(key + "/agetile"));
            Vector4 st = new Vector4(tileScale, tileScale, ox, oy);
            Vector2 scale = new Vector2(tileScale, tileScale);
            Vector2 offset = new Vector2(ox, oy);

            // glTFast ignores *_ST vectors unless _TEXTURE_TRANSFORM is enabled.
            material.EnableKeyword("_TEXTURE_TRANSFORM");

            material.SetTexture("baseColorTexture", profile.Albedo);
            material.SetTextureScale("baseColorTexture", scale);
            material.SetTextureOffset("baseColorTexture", offset);
            if (material.HasProperty("baseColorTexture_ST"))
                material.SetVector("baseColorTexture_ST", st);

            if (profile.MetallicRoughness != null && material.HasProperty("metallicRoughnessTexture"))
            {
                material.SetTexture("metallicRoughnessTexture", profile.MetallicRoughness);
                material.SetTextureScale("metallicRoughnessTexture", scale);
                material.SetTextureOffset("metallicRoughnessTexture", offset);
                if (material.HasProperty("metallicRoughnessTexture_ST"))
                    material.SetVector("metallicRoughnessTexture_ST", st);
            }

            if (profile.Normal != null && material.HasProperty("normalTexture"))
            {
                material.SetTexture("normalTexture", profile.Normal);
                material.SetTextureScale("normalTexture", scale);
                material.SetTextureOffset("normalTexture", offset);
                if (material.HasProperty("normalTexture_ST"))
                    material.SetVector("normalTexture_ST", st);
                if (material.HasProperty("normalTexture_scale"))
                    material.SetFloat("normalTexture_scale", profile.NormalScale);
            }

            if (profile.Occlusion != null && material.HasProperty("occlusionTexture"))
            {
                material.SetTexture("occlusionTexture", profile.Occlusion);
                material.SetTextureScale("occlusionTexture", scale);
                material.SetTextureOffset("occlusionTexture", offset);
                if (material.HasProperty("occlusionTexture_ST"))
                    material.SetVector("occlusionTexture_ST", st);
                if (material.HasProperty("occlusionTexture_strength"))
                    material.SetFloat("occlusionTexture_strength", profile.OcclusionStrength);
                material.EnableKeyword("_OCCLUSION");
            }
        }

        private static void ClassifySurface(
            string lowerName,
            out bool isHab,
            out bool isSpineAny,
            out bool isSpineCladding,
            out bool isSpineIdBand,
            out bool isArmor,
            out bool isArmorEdge,
            out bool isPatchOrRepair,
            out bool isInnerRim,
            out bool isTank)
        {
            isHab = lowerName.Contains("assembly_hab_") || lowerName.Contains("terrace_");
            isSpineAny = lowerName.Contains("spine_") || lowerName.Contains("bay_core") ||
                lowerName.Contains("node_core") || lowerName.Contains("node_patch") ||
                lowerName.Contains("taper_plate") || lowerName.Contains("tip_patch");
            isSpineIdBand = lowerName.Contains("spine_id_band") && !lowerName.Contains("_edge");
            isSpineCladding = lowerName.Contains("spine_casing_ivory") || lowerName.Contains("spine_casing_worn") ||
                lowerName.Contains("spine_patch_light") || lowerName.Contains("taper_plate_light") ||
                lowerName.Contains("bay_core_worn_ivory") || lowerName.Contains("node_core_ivory") ||
                lowerName.Contains("spine_service_ivory") || lowerName.Contains("spine_taper_ivory") ||
                lowerName.Contains("spine_tile_light") || lowerName.Contains("spine_tile_mid") ||
                lowerName.Contains("spine_variant_tile_light") || lowerName.Contains("bay_core_tile_light") ||
                lowerName.Contains("bay_core_tile_mid") || lowerName.Contains("bay_core_tile_worn");
            isTank = lowerName.Contains("tank") || lowerName.Contains("dome") || lowerName.Contains("collar");
            isInnerRim = !isHab && !isSpineAny &&
                (lowerName.Contains("inner_rim") || (lowerName.Contains("inner_tile") && !lowerName.Contains("_edge")));
            isArmor = !isHab && !isSpineAny && !lowerName.Contains("seam_dark") &&
                (lowerName.Contains("armor") || lowerName.Contains("ring_front") || lowerName.Contains("ring_rear") ||
                 lowerName.Contains("outer_rim") || lowerName.Contains("outer_patch") || lowerName.Contains("repair_plate") ||
                 lowerName.Contains("oversize_plate") || lowerName.Contains("hoop_lap") || lowerName.Contains("torn_sheet") ||
                 lowerName.Contains("torn_flap") || lowerName.Contains("lifted_fragment") || lowerName.Contains("cavity_chip"));
            isArmorEdge = isArmor && (lowerName.Contains("_edge") || lowerName.Contains("panel_seam"));
            isPatchOrRepair = isArmor && !isArmorEdge &&
                (lowerName.Contains("patch") || lowerName.Contains("repair") || lowerName.Contains("oversize") || lowerName.Contains("hoop_lap"));
        }

        private static bool IsEmissiveSource(Material source, string lowerName)
        {
            if (lowerName.Contains("facade_substrate") || lowerName.Contains("window_backing") ||
                lowerName.Contains("open_habitat_green") || lowerName.Contains("window_dark") ||
                lowerName.Contains("mullion"))
                return false;
            if (source.HasProperty("emissiveFactor") && source.GetColor("emissiveFactor").maxColorComponent > 0.001f)
                return true;
            if (source.HasProperty("_EmissionColor") && source.GetColor("_EmissionColor").maxColorComponent > 0.001f)
                return true;
            return false;
        }

        private static bool TryGetAgingProfile(Material source, out AgingProfile profile, AgingTextures textures)
        {
            string n = source.name.ToLowerInvariant();
            profile = default;
            if (IsEmissiveSource(source, n) || n.Contains("vegetation") ||
                n.Contains("park") || n.Contains("green_glass") || n.Contains("_veg_") || n.Contains("_garden"))
                return false;

            ClassifySurface(n, out bool isHab, out bool isSpineAny, out bool _, out bool isSpineIdBand, out bool isArmor, out bool isArmorEdge, out bool isPatchOrRepair, out bool isInnerRim, out bool isTank);

            if (isArmorEdge)
                return false;

            if (isSpineIdBand)
            {
                profile = new AgingProfile
                {
                    UvScale = 1f,
                    UsePolarRingUv = false,
                    UseSpineFlankUv = true,
                    Albedo = textures.SpineIdBand.Albedo,
                    MetallicRoughness = textures.SpineIdBand.MetallicRoughness,
                    Normal = textures.SpineIdBand.Normal,
                    NormalScale = 0.48f,
                    Occlusion = textures.SpineIdBand.Occlusion,
                    OcclusionStrength = 0.55f
                };
                return true;
            }

            if (isInnerRim)
            {
                profile = new AgingProfile
                {
                    UvScale = 0.085f,
                    UsePolarRingUv = true,
                    Albedo = textures.ArmorPatch.Albedo,
                    MetallicRoughness = textures.ArmorPatch.MetallicRoughness,
                    Normal = textures.ArmorPatch.Normal,
                    NormalScale = 0.58f,
                    Occlusion = textures.ArmorPatch.Occlusion,
                    OcclusionStrength = 0.64f
                };
                return true;
            }
            if (isPatchOrRepair)
            {
                profile = new AgingProfile
                {
                    UvScale = 0.085f,
                    UsePolarRingUv = true,
                    Albedo = textures.ArmorPatch.Albedo,
                    MetallicRoughness = textures.ArmorPatch.MetallicRoughness,
                    Normal = textures.ArmorPatch.Normal,
                    NormalScale = 0.56f,
                    Occlusion = textures.ArmorPatch.Occlusion,
                    OcclusionStrength = 0.60f
                };
                return true;
            }
            if (isArmor)
            {
                profile = new AgingProfile
                {
                    UvScale = 0.068f,
                    UsePolarRingUv = true,
                    Albedo = textures.ArmorPrimary.Albedo,
                    MetallicRoughness = textures.ArmorPrimary.MetallicRoughness,
                    Normal = textures.ArmorPrimary.Normal,
                    NormalScale = 0.62f,
                    Occlusion = textures.ArmorPrimary.Occlusion,
                    OcclusionStrength = 0.66f
                };
                return true;
            }
            if (isTank)
            {
                profile = new AgingProfile
                {
                    UvScale = 0.34f,
                    UsePolarRingUv = false,
                    Albedo = textures.Tank,
                    MetallicRoughness = textures.TankMr
                };
                return true;
            }
            if (isSpineAny && !n.Contains("_edge") && !n.Contains("truss") && !n.Contains("frame"))
            {
                profile = new AgingProfile
                {
                    UvScale = 0.135f,
                    UsePolarRingUv = false,
                    Albedo = textures.SpineHull.Albedo,
                    MetallicRoughness = textures.SpineHull.MetallicRoughness,
                    Normal = textures.SpineHull.Normal,
                    NormalScale = 0.44f,
                    Occlusion = textures.SpineHull.Occlusion,
                    OcclusionStrength = 0.50f
                };
                return true;
            }
            if (isHab || n.Contains("deck") || n.Contains("tower"))
            {
                profile = new AgingProfile
                {
                    UvScale = 0.65f,
                    UsePolarRingUv = false,
                    Albedo = textures.Subtle,
                    MetallicRoughness = textures.SubtleMr
                };
                return true;
            }
            if (n.Contains("truss") || n.Contains("frame") || n.Contains("hoop") || n.Contains("rib") || n.Contains("facade_substrate"))
            {
                profile = new AgingProfile
                {
                    UvScale = 0.78f,
                    UsePolarRingUv = false,
                    Albedo = textures.Subtle,
                    MetallicRoughness = textures.SubtleMr
                };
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

            ClassifySurface(n, out bool habitatArchitecture, out bool isSpineAny, out bool isSpineCladding, out bool isSpineIdBand, out bool armor, out bool isArmorEdge, out bool isPatchOrRepair, out bool isInnerRim, out bool _);

            bool largeArchitecturalGlow = n.Contains("facade_substrate") || n.Contains("window_backing");
            bool emissive = IsEmissiveSource(source, n);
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
            bool vegetation = n.Contains("vegetation") || n.Contains("park") || n.Contains("green_glass") || n.Contains("_veg_") || n.Contains("_garden");
            bool rubber = n.Contains("rubber") || n.Contains("black");

            float valueJitter = Mathf.Lerp(0.91f, 1.06f, hash);
            float hueWarmth = Mathf.Lerp(-0.022f, 0.028f, StableHash01(source.name + "warm" + bucket));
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
            else if (isArmorEdge)
            {
                float edgeVal = Mathf.Lerp(0.24f, 0.32f, hash);
                tuned = new Color(edgeVal, edgeVal * 0.99f, edgeVal * 0.98f, baseColor.a);
                SetFloatIfPresent(material, "_Metallic", 0.28f);
                SetFloatIfPresent(material, "_Smoothness", 0.24f);
            }
            else if (isPatchOrRepair)
            {
                float target;
                float tr = 0.99f;
                float tg = 1.00f;
                float tb = 1.01f;
                if (n.Contains("dark"))
                {
                    target = Mathf.Lerp(0.40f, 0.50f, hash);
                    tr = 0.95f;
                    tg = 0.98f;
                    tb = 1.04f;
                }
                else if (n.Contains("warm"))
                {
                    target = Mathf.Lerp(0.66f, 0.76f, hash);
                    tr = 1.04f;
                    tg = 0.99f;
                    tb = 0.91f;
                }
                else if ((n.Contains("light") || n.Contains("pale")) && !n.Contains("shadow"))
                {
                    target = Mathf.Lerp(0.86f, 0.96f, hash);
                    tr = 1.00f;
                    tg = 0.995f;
                    tb = 0.98f;
                }
                else
                {
                    target = Mathf.Lerp(0.58f, 0.68f, hash);
                }
                tuned = new Color(
                    Mathf.Clamp01(target * tr * (1.00f + hueWarmth * 0.4f)),
                    Mathf.Clamp01(target * tg * (1.00f + hueWarmth * 0.2f)),
                    Mathf.Clamp01(target * tb * (1.00f - hueWarmth * 0.3f)),
                    baseColor.a);
                // Keep PBR factors near 1.0 so MetallicRoughness map drives chalky paint vs soot vs bare-metal chips.
                SetFloatIfPresent(material, "_Metallic", Mathf.Lerp(0.76f, 0.88f, hash));
                SetFloatIfPresent(material, "_Smoothness", Mathf.Lerp(0.02f, 0.06f, 1f - hash));
            }
            else if (armor)
            {
                // glTFast baseColorFactor is stored in sRGB (gamma); 0.70..0.88 maps to sunlit chalky off-white hull paint without clipping.
                float lum = 0.2126f * baseColor.r + 0.7152f * baseColor.g + 0.0722f * baseColor.b;
                float normLum = Mathf.InverseLerp(0.38f, 0.78f, lum);
                float target = Mathf.Clamp(Mathf.Lerp(0.70f, 0.88f, normLum) * valueJitter, 0.64f, 0.93f);
                tuned = new Color(
                    Mathf.Clamp01(target * (1.00f + hueWarmth * 0.8f)),
                    Mathf.Clamp01(target * (0.995f + hueWarmth * 0.3f)),
                    Mathf.Clamp01(target * (0.980f - hueWarmth * 0.35f)),
                    baseColor.a);
                SetFloatIfPresent(material, "_Metallic", Mathf.Lerp(0.76f, 0.88f, hash));
                SetFloatIfPresent(material, "_Smoothness", Mathf.Lerp(0.02f, 0.06f, 1f - hash));
            }
            else if (isSpineIdBand)
            {
                // Preserve exact off-white border, hazard ochre band and black GF-731 stencil albedo.
                tuned = Color.white;
                SetFloatIfPresent(material, "_Metallic", 0.80f);
                SetFloatIfPresent(material, "_Smoothness", 0.04f);
            }
            else if (n.Contains("open_scaffold_rail_ochre"))
            {
                tuned = new Color(
                    Mathf.Clamp01(0.76f * valueJitter),
                    Mathf.Clamp01(0.56f * valueJitter),
                    Mathf.Clamp01(0.18f * valueJitter),
                    baseColor.a);
                SetFloatIfPresent(material, "_Metallic", 0.24f);
                SetFloatIfPresent(material, "_Smoothness", 0.30f);
            }
            else if (n.Contains("open_scaffold_steel"))
            {
                float sv = Mathf.Lerp(0.32f, 0.42f, hash);
                tuned = new Color(sv * 0.98f, sv, sv * 1.02f, baseColor.a);
                SetFloatIfPresent(material, "_Metallic", 0.55f);
                SetFloatIfPresent(material, "_Smoothness", 0.28f);
            }
            else if (isSpineCladding)
            {
                float lum = 0.2126f * baseColor.r + 0.7152f * baseColor.g + 0.0722f * baseColor.b;
                bool isLightCladding = n.Contains("light") || n.Contains("ivory");
                float target = isLightCladding
                    ? Mathf.Clamp(Mathf.Lerp(0.70f, 0.86f, Mathf.InverseLerp(0.35f, 0.78f, lum)) * valueJitter, 0.64f, 0.91f)
                    : Mathf.Clamp(Mathf.Lerp(0.50f, 0.64f, Mathf.InverseLerp(0.20f, 0.55f, lum)) * valueJitter, 0.45f, 0.70f);
                tuned = new Color(
                    Mathf.Clamp01(target * (1.00f + hueWarmth * 0.6f)),
                    Mathf.Clamp01(target * (0.995f + hueWarmth * 0.2f)),
                    Mathf.Clamp01(target * (0.982f - hueWarmth * 0.3f)),
                    baseColor.a);
                SetFloatIfPresent(material, "_Metallic", Mathf.Lerp(0.72f, 0.84f, hash));
                SetFloatIfPresent(material, "_Smoothness", Mathf.Lerp(0.04f, 0.08f, 1f - hash));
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
            else if (isInnerRim)
            {
                float target = Mathf.Lerp(0.28f, 0.38f, hash);
                tuned = new Color(
                    Mathf.Clamp01(target * 0.96f),
                    Mathf.Clamp01(target * 0.98f),
                    Mathf.Clamp01(target * 1.02f),
                    baseColor.a);
                SetFloatIfPresent(material, "_Metallic", Mathf.Lerp(0.68f, 0.80f, hash));
                SetFloatIfPresent(material, "_Smoothness", Mathf.Lerp(0.02f, 0.06f, 1f - hash));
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
                float canopyLift = Mathf.Lerp(0.84f, 1.14f, hash);
                tuned = new Color(
                    Mathf.Clamp01((baseColor.r * 0.90f + 0.036f) * canopyLift),
                    Mathf.Clamp01((baseColor.g * 0.90f + 0.048f) * canopyLift),
                    Mathf.Clamp01((baseColor.b * 0.72f + 0.018f) * canopyLift),
                    baseColor.a);
                SetFloatIfPresent(material, "_Metallic", 0.0f);
                SetFloatIfPresent(material, "_Smoothness", 0.14f);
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
                bool isSpineStrip = n.Contains("spine_strip_light") || n.Contains("spine_core_strip_light");
                if (isSpineStrip)
                {
                    // Keep spine strip lenses saturated amber below ACES white-out threshold.
                    tuned = new Color(1.0f, 0.44f, 0.08f, baseColor.a);
                    SetFloatIfPresent(material, "_Smoothness", 0.16f);
                    Color amberEmission = new Color(1.0f, 0.34f, 0.035f, 1.0f);
                    float amberBoost = Mathf.Lerp(2.4f, 3.2f, hash);
                    if (material.HasProperty("emissiveFactor"))
                        material.SetColor("emissiveFactor", amberEmission * amberBoost);
                    if (material.HasProperty("_EmissionColor"))
                    {
                        material.SetColor("_EmissionColor", amberEmission * amberBoost);
                        material.EnableKeyword("_EMISSION");
                    }
                }
                else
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
                            ? Mathf.Lerp(2.6f, 3.6f, hash)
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
            bloom.threshold.value = 1.18f;
            bloom.intensity.value = 0.52f;
            bloom.scatter.value = 0.55f;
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
            camera.farClipPlane = 2600f;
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
