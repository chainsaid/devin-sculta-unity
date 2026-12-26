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

        internal static GameObject CreateNightEarthWithAurora(
            GameObject root,
            string name,
            Vector3 position,
            Quaternion rotation,
            float diameter,
            Vector3 sunLimbWorldDir,
            float auroraIntensity = 1.0f,
            int layer = 0)
        {
            Mesh sphereMesh = ValidationProceduralAgingUtility.CreateHighResSphereMesh(
                name + " night sphere mesh", 160, 80, 0.5f);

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
            var earthMaterial = new Material(unlit) { name = name + " night material" };
            Texture2D nightTex = ValidationMaterials.CreateNightCityLightsTexture(2048, 1024, 7091);
            if (earthMaterial.HasProperty("_BaseColor"))
                earthMaterial.SetColor("_BaseColor", Color.white);
            if (earthMaterial.HasProperty("_BaseMap"))
                earthMaterial.SetTexture("_BaseMap", nightTex);
            if (earthMaterial.HasProperty("_MainTex"))
                earthMaterial.SetTexture("_MainTex", nightTex);
            earthRenderer.sharedMaterial = earthMaterial;

            // Reuse dual Rayleigh atmosphere shells at restrained night intensity.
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
                name + " night rayleigh inner",
                isOuterHalo: false,
                DefaultInnerIntensity * 0.72f,
                new Color(0.12f, 0.42f, 0.90f, 0.12f));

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
                name + " night rayleigh outer",
                isOuterHalo: true,
                DefaultOuterIntensity * 0.65f,
                new Color(0.08f, 0.34f, 0.85f, 0.08f));

            // Additive emerald aurora curtain shell slightly above the Rayleigh limb.
            var aurora = new GameObject(name + " orbital aurora shell");
            aurora.transform.SetParent(root.transform, false);
            aurora.transform.position = position;
            aurora.transform.rotation = rotation;
            aurora.transform.localScale = Vector3.one * (diameter * 1.014f);
            aurora.layer = layer;
            aurora.AddComponent<MeshFilter>().sharedMesh = sphereMesh;
            var auroraRenderer = aurora.AddComponent<MeshRenderer>();
            auroraRenderer.shadowCastingMode = ShadowCastingMode.Off;
            auroraRenderer.receiveShadows = false;
            auroraRenderer.sharedMaterial = CreateAuroraMaterial(name + " aurora material", auroraIntensity);

            // Optional warm sunrise limb flare quad on the sunlit horizon direction.
            if (sunLimbWorldDir.sqrMagnitude > 1e-4f)
            {
                Vector3 dir = sunLimbWorldDir.normalized;
                var flare = GameObject.CreatePrimitive(PrimitiveType.Quad);
                flare.name = name + " horizon sunrise flare";
                flare.transform.SetParent(root.transform, false);
                flare.transform.position = position + dir * (diameter * 0.505f);
                flare.transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
                flare.transform.localScale = Vector3.one * (diameter * 0.22f);
                flare.layer = layer;
                var flareRenderer = flare.GetComponent<MeshRenderer>();
                flareRenderer.sharedMaterial = ValidationVolumetrics.BuildLensFlareMaterial();
                flareRenderer.shadowCastingMode = ShadowCastingMode.Off;
                flareRenderer.receiveShadows = false;
                Object.DestroyImmediate(flare.GetComponent<Collider>());
            }

            return earth;
        }

        private static Material CreateAuroraMaterial(string name, float intensity)
        {
            const string shaderSource = @"Shader ""Hidden/DeepOrbit/OrbitalAurora""
{
    Properties
    {
        _LowColor (""Low Emerald"", Color) = (0.08, 0.96, 0.52, 1.0)
        _HighColor (""High Teal"", Color) = (0.12, 0.58, 0.92, 1.0)
        _Intensity (""Intensity"", Float) = 1.0
    }
    SubShader
    {
        Tags { ""RenderType""=""Transparent"" ""Queue""=""Transparent+20"" ""RenderPipeline""=""UniversalPipeline"" }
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
                half4 _LowColor;
                half4 _HighColor;
                half _Intensity;
            CBUFFER_END
            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 normalWS : TEXCOORD0; float3 positionWS : TEXCOORD1; float2 uv : TEXCOORD2; };
            Varyings vert(Attributes input)
            {
                Varyings output;
                float3 posWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionWS = posWS;
                output.positionCS = TransformWorldToHClip(posWS);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.uv = input.uv;
                return output;
            }
            half4 frag(Varyings input) : SV_Target
            {
                float3 N = normalize(input.normalWS);
                float3 V = GetWorldSpaceNormalizeViewDir(input.positionWS);
                float ndotv = saturate(dot(N, V));
                float limbFade = smoothstep(0.02, 0.24, ndotv) * (1.0 - smoothstep(0.32, 0.72, ndotv));
                float waveA = sin(input.uv.x * 25.1327 + sin(input.uv.y * 18.8495) * 1.4);
                float waveB = cos(input.uv.x * 43.9822 - input.uv.y * 12.5664);
                float curtain = smoothstep(0.25, 0.92, 0.5 + 0.35 * waveA + 0.25 * waveB);
                float latBand = exp(-pow((input.uv.y - 0.62) / 0.16, 2.0));
                float rays = 0.65 + 0.35 * sin(input.uv.x * 160.0 + waveA * 2.2);
                float glow = limbFade * curtain * latBand * rays * _Intensity;
                half3 col = lerp(_LowColor.rgb, _HighColor.rgb, saturate(waveB * 0.5 + 0.5));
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
                Debug.Log("OrbitalBackdrop compiled aurora shader Hidden/DeepOrbit/OrbitalAurora");
                return mat;
            }
            Debug.LogWarning("OrbitalBackdrop aurora shader failed; falling back to flat transparent unlit.");
            return ValidationSurface.MakeTransparentUnlit(name, new Color(0.08f, 0.88f, 0.48f, 0.10f * intensity));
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
            return ValidationSurface.MakeTransparentUnlit(name, fallbackColor);
        }
    }
}
