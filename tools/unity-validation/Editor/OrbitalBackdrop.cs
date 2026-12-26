using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace DeepOrbitValidation
{
    /// <summary>
    /// Shared orbital skybox/planet lookdev helper extracted from GhostRingLookdevShot.
    /// Provides a procedural starfield dome and a curved Earth sphere with dual-layer
    /// Rayleigh Fresnel atmosphere shells (additive inner rim + outer space-fade halo).
    /// </summary>
    internal static class OrbitalBackdrop
    {
        private const float InnerShellRatio = 1205f / 1200f;
        private const float OuterShellRatio = 1242f / 1200f;
        private const float DefaultInnerIntensity = 1.10f;
        private const float DefaultOuterIntensity = 0.85f;

        internal static GameObject CreateStarfieldDome(
            GameObject root,
            string name,
            float diameter = 3400f,
            int layer = 0)
        {
            Mesh domeMesh = ValidationProceduralAgingUtility.CreateHighResSphereMesh(
                name + " mesh", 96, 48, 0.5f);
            var dome = new GameObject(name);
            dome.transform.SetParent(root.transform, false);
            dome.transform.position = Vector3.zero;
            dome.transform.localScale = Vector3.one * diameter;
            dome.layer = layer;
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
                mat = new Material(shader) { name = name + " material" };
                mat.SetTexture("_MainTex", starTex);
                mat.renderQueue = (int)RenderQueue.Background;
                Debug.Log("OrbitalBackdrop compiled starfield shader Hidden/DeepOrbit/StarfieldDome");
            }
            else
            {
                Shader fallback = Shader.Find("Universal Render Pipeline/Unlit");
                mat = new Material(fallback) { name = name + " fallback material" };
                if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", starTex);
                if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", Color.white);
                mat.renderQueue = (int)RenderQueue.Background;
                Debug.LogWarning("OrbitalBackdrop starfield shader failed; using URP Unlit fallback.");
            }
            domeRenderer.sharedMaterial = mat;
            return dome;
        }

        // sunDirection is retained in the shared signature for future orbital terminator grading;
        // the current pure-Fresnel Rayleigh shells render identically across sunlit limbs.
        internal static GameObject CreateEarthWithAtmosphere(
            GameObject root,
            string name,
            Vector3 position,
            Quaternion rotation,
            float diameter,
            Vector3 sunDirection,
            Vector4 mapTilingOffset,
            Color baseTint,
            float innerIntensity = 1.0f,
            float outerIntensity = 1.0f,
            int layer = 0)
        {
            _ = sunDirection;
            Mesh sphereMesh = ValidationProceduralAgingUtility.CreateHighResSphereMesh(
                name + " highres sphere mesh", 160, 80, 0.5f);

            var earth = new GameObject(name);
            earth.transform.SetParent(root.transform, false);
            earth.transform.position = position;
            earth.transform.rotation = rotation;
            earth.transform.localScale = Vector3.one * diameter;
            earth.layer = layer;
            earth.AddComponent<MeshFilter>().sharedMesh = sphereMesh;
            var earthRenderer = earth.AddComponent<MeshRenderer>();
            earthRenderer.shadowCastingMode = ShadowCastingMode.Off;
            earthRenderer.receiveShadows = false;

            Shader unlit = Shader.Find("Universal Render Pipeline/Unlit");
            if (unlit == null)
                unlit = Shader.Find("Unlit/Texture");
            var earthMaterial = new Material(unlit) { name = name + " material" };
            if (earthMaterial.HasProperty("_BaseColor"))
                earthMaterial.SetColor("_BaseColor", baseTint);
            if (earthMaterial.HasProperty("_Color"))
                earthMaterial.SetColor("_Color", baseTint);
            Texture2D earthTexture = ValidationProceduralAgingUtility.CreateValidationEarthTexture();
            if (earthMaterial.HasProperty("_BaseMap"))
                earthMaterial.SetTexture("_BaseMap", earthTexture);
            if (earthMaterial.HasProperty("_MainTex"))
                earthMaterial.SetTexture("_MainTex", earthTexture);
            if (earthMaterial.HasProperty("_BaseMap_ST"))
                earthMaterial.SetVector("_BaseMap_ST", mapTilingOffset);
            if (earthMaterial.HasProperty("_MainTex_ST"))
                earthMaterial.SetVector("_MainTex_ST", mapTilingOffset);
            earthRenderer.sharedMaterial = earthMaterial;

            // Inner Rayleigh horizon rim scatter (additive Back-culled shell just above surface).
            var innerAtmo = new GameObject(name + " rayleigh rim");
            innerAtmo.transform.SetParent(root.transform, false);
            innerAtmo.transform.position = position;
            innerAtmo.transform.localScale = Vector3.one * (diameter * InnerShellRatio);
            innerAtmo.layer = layer;
            innerAtmo.AddComponent<MeshFilter>().sharedMesh = sphereMesh;
            var innerRenderer = innerAtmo.AddComponent<MeshRenderer>();
            innerRenderer.shadowCastingMode = ShadowCastingMode.Off;
            innerRenderer.receiveShadows = false;
            innerRenderer.sharedMaterial = CreateAtmosphereMaterial(
                name + " rayleigh inner material",
                isOuterHalo: false,
                DefaultInnerIntensity * innerIntensity,
                new Color(0.16f, 0.52f, 1.0f, 0.14f));

            // Outer space-fade halo (additive Front-culled shell fading smoothly to 0 at boundary).
            var outerAtmo = new GameObject(name + " outer atmosphere halo");
            outerAtmo.transform.SetParent(root.transform, false);
            outerAtmo.transform.position = position;
            outerAtmo.transform.localScale = Vector3.one * (diameter * OuterShellRatio);
            outerAtmo.layer = layer;
            outerAtmo.AddComponent<MeshFilter>().sharedMesh = sphereMesh;
            var outerRenderer = outerAtmo.AddComponent<MeshRenderer>();
            outerRenderer.shadowCastingMode = ShadowCastingMode.Off;
            outerRenderer.receiveShadows = false;
            outerRenderer.sharedMaterial = CreateAtmosphereMaterial(
                name + " rayleigh outer halo material",
                isOuterHalo: true,
                DefaultOuterIntensity * outerIntensity,
                new Color(0.14f, 0.45f, 0.98f, 0.08f));

            return earth;
        }

        private static Material CreateAtmosphereMaterial(
            string name,
            bool isOuterHalo,
            float intensity,
            Color fallbackColor)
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
                mat.SetFloat("_Intensity", intensity);
                Debug.Log("OrbitalBackdrop compiled atmosphere shader " + shaderName);
                return mat;
            }
            Debug.LogWarning("OrbitalBackdrop atmosphere shader failed for " + shaderName + "; falling back to flat transparent unlit.");
            return MakeTransparentUnlitMaterial(name, fallbackColor);
        }

        private static Material MakeTransparentUnlitMaterial(string name, Color color)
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
    }
}
