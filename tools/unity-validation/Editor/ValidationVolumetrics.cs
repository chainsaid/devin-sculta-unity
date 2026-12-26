using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static DeepOrbitValidation.ValidationMapMath;

namespace DeepOrbitValidation
{
    /// <summary>
    /// Shared volumetric beam shaders, cones, shafts, dust motes, haze cards,
    /// and lens flare helpers extracted verbatim from Scenes 03, 04, and 06.
    /// </summary>
    internal static class ValidationVolumetrics
    {
        private const string BeamShaderAssetPath = "Assets/ValidationContent/Shaders/DeepOrbitVolumetricBeam.shader";

        internal static Shader EnsureVolumetricBeamShader()
        {
            string fullPath = Path.Combine(Directory.GetParent(Application.dataPath).FullName, BeamShaderAssetPath);
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));

            const string hlsl = @"Shader ""DeepOrbit/VolumetricBeam""
{
    Properties
    {
        _BeamColor (""Beam Color"", Color) = (1, 0.96, 0.88, 1)
        _Intensity (""Intensity"", Float) = 0.85
        _EdgePower (""Fresnel Edge Power"", Float) = 2.6
        _AxialPower (""Axial Falloff Power"", Float) = 1.6
        _NoiseMap (""Noise Map"", 2D) = ""white"" {}
        _NoiseStrength (""Noise Strength"", Range(0,1)) = 0.28
    }
    SubShader
    {
        Tags
        {
            ""RenderPipeline"" = ""UniversalPipeline""
            ""RenderType"" = ""Transparent""
            ""Queue"" = ""Transparent+25""
            ""IgnoreProjector"" = ""True""
        }
        Pass
        {
            Name ""VolumetricBeam""
            Blend One One
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include ""Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl""

            TEXTURE2D(_NoiseMap);
            SAMPLER(sampler_NoiseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BeamColor;
                float _Intensity;
                float _EdgePower;
                float _AxialPower;
                float4 _NoiseMap_ST;
                float _NoiseStrength;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                VertexPositionInputs posInputs = GetVertexPositionInputs(IN.positionOS.xyz);
                VertexNormalInputs normInputs = GetVertexNormalInputs(IN.normalOS);
                OUT.positionCS = posInputs.positionCS;
                OUT.positionWS = posInputs.positionWS;
                OUT.normalWS = normInputs.normalWS;
                OUT.uv = IN.uv;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float3 viewDir = normalize(GetWorldSpaceViewDir(IN.positionWS));
                float ndv = saturate(abs(dot(normalize(IN.normalWS), viewDir)));
                float edge = pow(ndv, _EdgePower);
                float axial = pow(saturate(1.0 - IN.uv.y), _AxialPower) * smoothstep(0.0, 0.055, IN.uv.y);
                float2 noiseUv = float2(IN.uv.x * 2.0, IN.uv.y * 1.4);
                float n = SAMPLE_TEXTURE2D(_NoiseMap, sampler_NoiseMap, noiseUv).r;
                float dust = lerp(1.0, 0.65 + 0.70 * n, _NoiseStrength);
                float glow = edge * axial * dust * _Intensity;
                return half4(_BeamColor.rgb * glow, 1.0);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
";
            File.WriteAllText(fullPath, hlsl);
            AssetDatabase.ImportAsset(BeamShaderAssetPath, ImportAssetOptions.ForceSynchronousImport);
            var shader = AssetDatabase.LoadAssetAtPath<Shader>(BeamShaderAssetPath);
            if (shader == null || !shader.isSupported)
                Debug.LogWarning("ValidationVolumetrics custom beam shader missing/unsupported, falling back to URP/Unlit.");
            else
                Debug.Log("ValidationVolumetrics custom shader compiled cleanly: " + shader.name);
            return shader;
        }

        internal static Mesh CreateOpenConeMesh(float r0, float r1, float len, int segs, int rings)
        {
            var verts = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();
            for (int i = 0; i <= rings; i++)
            {
                float v = i / (float)rings;
                float r = Mathf.Lerp(r0, r1, v);
                float z = v * len;
                for (int j = 0; j <= segs; j++)
                {
                    float u = j / (float)segs;
                    float a = u * Mathf.PI * 2f;
                    verts.Add(new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, z));
                    uvs.Add(new Vector2(u, v));
                }
            }
            int stride = segs + 1;
            for (int i = 0; i < rings; i++)
            for (int j = 0; j < segs; j++)
            {
                int a = i * stride + j, b = a + 1, c = (i + 1) * stride + j, d = c + 1;
                tris.Add(a); tris.Add(c); tris.Add(b); tris.Add(b); tris.Add(c); tris.Add(d);
            }
            var mesh = new Mesh { name = "open_beam_cone" };
            mesh.SetVertices(verts); mesh.SetUVs(0, uvs); mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            return mesh;
        }

        internal static Texture2D CreateBeamNoiseTexture()
        {
            const int sz = 128;
            var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, true, true) { wrapMode = TextureWrapMode.Repeat };
            var px = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            for (int x = 0; x < sz; x++)
            {
                float n = Fbm01(x / (float)sz * 2f, y / (float)sz * 2f, 9913);
                byte b = (byte)Mathf.Clamp(Mathf.RoundToInt(n * 255f), 0, 255);
                px[y * sz + x] = new Color32(b, b, b, 255);
            }
            tex.SetPixels32(px); tex.Apply();
            return tex;
        }

        internal static Texture2D CreateBeamRibbonTexture()
        {
            const int w = 128;
            const int h = 128;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false, true) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
            {
                float v = y / (float)(h - 1);
                float axialIn = SmoothRange(0.0f, 0.035f, v);
                float axial = Mathf.Lerp(1.0f, 0.38f, v) * axialIn;
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)(w - 1);
                    float dx = (u - 0.5f) * 2f;
                    float softEdge = Mathf.Exp(-5.4f * dx * dx) * 0.64f + Mathf.Exp(-19f * dx * dx) * 0.46f;
                    float glow = softEdge * axial * SmoothRange(1.0f, 0.55f, Mathf.Abs(dx));
                    byte b = (byte)Mathf.Clamp(Mathf.RoundToInt(glow * 255f), 0, 255);
                    px[y * w + x] = new Color32(b, b, b, b);
                }
            }
            tex.SetPixels32(px);
            tex.Apply();
            return tex;
        }

        internal static void CreateVolumetricBeamCone(
            Transform rig,
            string name,
            Shader shader,
            Texture2D noiseTex,
            float r0,
            float r1,
            float len,
            float edgePower,
            float axialPower,
            float intensity,
            Color color,
            float localStartZ = 0.116f)
        {
            var cone = new GameObject(name);
            cone.transform.SetParent(rig, false);
            cone.transform.localPosition = new Vector3(0f, 0f, localStartZ);
            cone.transform.localRotation = Quaternion.identity;
            cone.AddComponent<MeshFilter>().sharedMesh = CreateOpenConeMesh(r0, r1, len, 40, 20);
            var mr = cone.AddComponent<MeshRenderer>();
            Material mat;
            if (shader != null && shader.isSupported)
            {
                mat = new Material(shader) { name = name + "_mat" };
                mat.SetColor("_BeamColor", color);
                mat.SetFloat("_Intensity", intensity);
                mat.SetFloat("_EdgePower", edgePower);
                mat.SetFloat("_AxialPower", axialPower);
                mat.SetTexture("_NoiseMap", noiseTex);
                mat.SetFloat("_NoiseStrength", 0.28f);
            }
            else
            {
                mat = ValidationSurface.MakeTransparentUnlit(
                    name + "_fallback",
                    color * (intensity * 0.25f),
                    doubleSided: true,
                    queueOffset: 25,
                    premultipliedOneOne: true);
            }
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;
        }

        internal static void CreateBeamRibbon(
            Transform rig,
            Transform cameraTransform,
            string name,
            float len,
            float r0,
            float r1,
            float strength,
            Color color)
        {
            Vector3 axisWorld = rig.forward;
            Vector3 midWorld = rig.TransformPoint(new Vector3(0f, 0f, len * 0.5f));
            Vector3 viewWorld = (midWorld - cameraTransform.position).normalized;
            Vector3 widthWorld = Vector3.Cross(axisWorld, viewWorld);
            if (widthWorld.sqrMagnitude < 1e-5f)
                widthWorld = Vector3.Cross(axisWorld, cameraTransform.up);
            widthWorld.Normalize();
            Vector3 widthLocal = rig.InverseTransformDirection(widthWorld).normalized;

            const int stations = 24;
            var verts = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();
            for (int i = 0; i <= stations; i++)
            {
                float t = i / (float)stations;
                float z = Mathf.Lerp(0.12f, len, t);
                float radius = Mathf.Lerp(r0, r1, t);
                Vector3 center = new Vector3(0f, 0f, z);
                verts.Add(center - widthLocal * radius);
                verts.Add(center + widthLocal * radius);
                uvs.Add(new Vector2(0f, t));
                uvs.Add(new Vector2(1f, t));
            }
            for (int i = 0; i < stations; i++)
            {
                int a = i * 2, b = a + 1, c = a + 2, d = a + 3;
                tris.Add(a); tris.Add(c); tris.Add(b);
                tris.Add(b); tris.Add(c); tris.Add(d);
            }

            var mesh = new Mesh { name = name + "_mesh" };
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();

            var go = new GameObject(name);
            go.transform.SetParent(rig, false);
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;

            var mat = ValidationSurface.MakeTransparentUnlit(
                name + "_mat",
                new Color(color.r * strength, color.g * strength, color.b * strength, 1f),
                CreateBeamRibbonTexture(),
                doubleSided: true,
                queueOffset: 23,
                premultipliedOneOne: true);

            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;
        }

        internal static Material BuildLensFlareMaterial()
        {
            const int sz = 128;
            var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false, true) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                float dy = (y / (float)(sz - 1) - 0.5f) * 2f;
                for (int x = 0; x < sz; x++)
                {
                    float dx = (x / (float)(sz - 1) - 0.5f) * 2f;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float glow = (Mathf.Exp(-14f * r * r) * 0.9f + Mathf.Exp(-3.8f * r * r) * 0.35f) * SmoothRange(1.0f, 0.72f, r);
                    byte b = (byte)Mathf.Clamp(Mathf.RoundToInt(glow * 255f), 0, 255);
                    px[y * sz + x] = new Color32(b, b, b, b);
                }
            }
            tex.SetPixels32(px); tex.Apply();

            return ValidationSurface.MakeTransparentUnlit(
                "flashlight_lens_flare_mat",
                new Color(1.10f, 1.05f, 0.96f, 1f),
                tex,
                additive: true,
                doubleSided: true,
                queueOffset: 30,
                premultipliedOneOne: true);
        }

        // =========================================================================
        // Scene 04 haze cards & additive vertex-colored cone
        // =========================================================================

        internal static Texture2D CreateHazeAlphaTexture(int size, int seed)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true, true)
            {
                name = "s04_haze_alpha",
                wrapMode = TextureWrapMode.Clamp
            };
            var px = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float u = (x + 0.5f) / size;
                float v = (y + 0.5f) / size;
                float dx = (u - 0.5f) * 1.18f;
                float dy = (v - 0.5f) * 0.86f;
                float radius = Mathf.Sqrt(dx * dx + dy * dy) * 2f;
                float radial = 1f - SmoothRange(0.18f, 0.98f, radius);
                float noise = 0.66f + 0.34f * Fbm01(u * 3.0f, v * 3.0f, seed);
                float alpha = Mathf.Pow(Mathf.Clamp01(radial * noise), 1.28f);
                px[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255f));
            }
            tex.SetPixels32(px);
            tex.Apply(true, false);
            return tex;
        }

        internal static void CreateAtmosphericHazeCard(
            Transform parent,
            string name,
            Vector3 pos,
            Vector3 lookFromPos,
            Vector2 size,
            Color color,
            Texture2D alphaTex)
        {
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            q.name = name;
            q.transform.SetParent(parent, false);
            q.transform.position = pos;
            Vector3 toCam = lookFromPos - pos;
            q.transform.rotation = Quaternion.LookRotation(-toCam.normalized, Vector3.up);
            q.transform.localScale = new Vector3(size.x, size.y, 1f);
            var collider = q.GetComponent<Collider>();
            if (collider != null) Object.DestroyImmediate(collider);

            var mat = ValidationSurface.MakeTransparentUnlit(
                name + "_mat",
                color,
                alphaTex,
                additive: true,
                doubleSided: true,
                queueOffset: 5);
            if (mat.HasProperty("_Blend")) mat.SetFloat("_Blend", 0f);
            var r = q.GetComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
        }

        internal static void CreateAdditiveCone(Transform parent, string name, float length, float radius, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;

            const int segs = 24;
            var verts = new Vector3[segs + 2];
            var cols = new Color[segs + 2];
            verts[0] = Vector3.zero;
            cols[0] = color;
            for (int i = 0; i <= segs; i++)
            {
                float a = i * Mathf.PI * 2f / segs;
                verts[i + 1] = new Vector3(Mathf.Cos(a) * radius, Mathf.Sin(a) * radius, length);
                cols[i + 1] = new Color(color.r, color.g, color.b, 0f);
            }
            var tris = new int[segs * 6];
            for (int i = 0; i < segs; i++)
            {
                tris[i * 6 + 0] = 0; tris[i * 6 + 1] = i + 1; tris[i * 6 + 2] = i + 2;
                tris[i * 6 + 3] = 0; tris[i * 6 + 4] = i + 2; tris[i * 6 + 5] = i + 1;
            }
            var mesh = new Mesh { name = name + "_mesh" };
            mesh.vertices = verts;
            mesh.colors = cols;
            mesh.triangles = tris;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;

            var shader = Shader.Find("Sprites/Default");
            var mat = new Material(shader) { name = name + "_additive" };
            mat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)BlendMode.One);
            mat.SetInt("_ZWrite", 0);
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;
        }

        // =========================================================================
        // Scene 03 sun-shaft slices & dust motes
        // =========================================================================

        internal static Material CreateSunShaftAdditiveMaterial()
        {
            const int w = 128;
            const int h = 256;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true, false) { name = "sun_shaft_beam_tex" };
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            {
                float v = y / (float)h;
                float axial = SmoothRange(0.0f, 0.05f, v) * Mathf.Exp(-v * 2.0f) * (1f - SmoothRange(0.84f, 1.0f, v));
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)w;
                    float edge = SmoothRange(0.0f, 0.22f, u) * SmoothRange(0.0f, 0.22f, 1f - u);
                    float ray = 0.92f + 0.08f * Mathf.Sin(u * 15f + 0.3f) * Mathf.Cos(u * 7f);
                    px[y * w + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(axial * edge * ray));
                }
            }
            tex.SetPixels(px);
            tex.Apply(true, false);

            return ValidationSurface.MakeTransparentUnlit(
                "sun_shaft_additive_mat",
                new Color(1f, 0.96f, 0.90f, 0.12f),
                tex,
                additive: true,
                doubleSided: true,
                queueOffset: 10);
        }

        internal static Material CreateDustMoteMaterial()
        {
            var m = ValidationSurface.MakeTransparentUnlit(
                "dust_mote_mat",
                new Color(1.0f, 0.94f, 0.84f, 0.50f),
                additive: true,
                queueOffset: 20);
            if (m.HasProperty("_Blend")) m.SetFloat("_Blend", 0f);
            return m;
        }

        internal static void BuildSunShaftSlices(
            Transform parent,
            string name,
            Bounds aperture,
            Vector3 travelDir,
            float length,
            float sliceAlpha,
            Material baseMat)
        {
            var group = new GameObject(name);
            group.transform.SetParent(parent, false);

            Vector3 start = aperture.center;
            Vector3 end = start + travelDir * length;

            Vector3 upPerp = Vector3.Cross(travelDir, Vector3.forward).normalized;
            Vector3 zAxis = Vector3.Cross(upPerp, travelDir).normalized;

            const int slices = 6;
            for (int s = 0; s < slices; s++)
            {
                float frac = (s - (slices - 1) * 0.5f) / Mathf.Max(1f, (slices - 1) * 0.5f);
                Vector3 offset = upPerp * (frac * aperture.extents.y * 0.72f);

                var mesh = new Mesh { name = name + "_slice_" + s };
                float w0 = aperture.extents.z * 0.90f;
                float w1 = w0 * 1.32f;
                mesh.vertices = new[]
                {
                    start + offset - zAxis * w0,
                    start + offset + zAxis * w0,
                    end + offset + zAxis * w1,
                    end + offset - zAxis * w1
                };
                mesh.uv = new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1) };
                mesh.triangles = new[] { 0, 1, 2, 0, 2, 3 };
                mesh.RecalculateBounds();

                var go = new GameObject("slice_" + s);
                go.transform.SetParent(group.transform, false);
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                var mr = go.AddComponent<MeshRenderer>();
                var m = new Material(baseMat);
                m.SetColor("_BaseColor", new Color(1.0f, 0.96f, 0.90f, sliceAlpha * (1f - Mathf.Abs(frac) * 0.42f)));
                mr.sharedMaterial = m;
                mr.shadowCastingMode = ShadowCastingMode.Off;
                mr.receiveShadows = false;
            }
        }

        internal static void SpawnDustMotesInShaft(
            Transform parent,
            string name,
            Bounds aperture,
            Vector3 travelDir,
            float length,
            int count,
            Material mat,
            System.Random rng)
        {
            var g = new GameObject(name);
            g.transform.SetParent(parent, false);
            for (int i = 0; i < count; i++)
            {
                float t = (float)rng.NextDouble() * 0.86f;
                Vector3 p = aperture.center + travelDir * (t * length)
                    + new Vector3(
                        (float)(rng.NextDouble() - 0.5) * aperture.size.x * 1.35f,
                        (float)(rng.NextDouble() - 0.5) * aperture.size.y * 1.50f,
                        (float)(rng.NextDouble() - 0.5) * aperture.size.z * 1.50f);
                var speck = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                speck.name = "mote_" + i;
                speck.transform.SetParent(g.transform, false);
                speck.transform.position = p;
                speck.transform.localScale = Vector3.one * (0.0020f + (float)rng.NextDouble() * 0.0032f);
                var mr = speck.GetComponent<MeshRenderer>();
                mr.sharedMaterial = mat;
                mr.shadowCastingMode = ShadowCastingMode.Off;
                mr.receiveShadows = false;
            }
        }
    }
}
