using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace DeepOrbitValidation
{
    internal static class ValidationSurface
    {
        internal static float StableHash01(string value)
        {
            unchecked
            {
                uint h = 2166136261u;
                foreach (char c in value) { h ^= c; h *= 16777619u; }
                return (h & 0xffffff) / 16777215f;
            }
        }

        internal static Color ReadBaseColor(Material m, Color fallback)
        {
            if (m.HasProperty("baseColorFactor")) return m.GetColor("baseColorFactor");
            if (m.HasProperty("_BaseColor")) return m.GetColor("_BaseColor");
            if (m.HasProperty("_Color")) return m.GetColor("_Color");
            return fallback;
        }

        internal static bool HasBaseColor(Material m) =>
            m.HasProperty("baseColorFactor") || m.HasProperty("_BaseColor") || m.HasProperty("_Color");

        internal static void SetBaseColor(Material m, Color c)
        {
            if (m.HasProperty("baseColorFactor")) m.SetColor("baseColorFactor", c);
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            if (m.HasProperty("_Color")) m.SetColor("_Color", c);
        }

        internal static float ReadMetallic(Material m, float fallback = 0f)
        {
            if (m.HasProperty("metallicFactor")) return m.GetFloat("metallicFactor");
            if (m.HasProperty("_Metallic")) return m.GetFloat("_Metallic");
            return fallback;
        }

        internal static void SetMetallic(Material m, float value)
        {
            if (m.HasProperty("metallicFactor")) m.SetFloat("metallicFactor", value);
            if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", value);
        }

        internal static float ReadSmoothness(Material m, float fallback = 0f)
        {
            if (m.HasProperty("roughnessFactor")) return 1f - m.GetFloat("roughnessFactor");
            if (m.HasProperty("_Smoothness")) return m.GetFloat("_Smoothness");
            return fallback;
        }

        internal static void SetSmoothness(Material m, float value)
        {
            value = Mathf.Clamp01(value);
            if (m.HasProperty("roughnessFactor")) m.SetFloat("roughnessFactor", 1f - value);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", value);
        }

        internal static void SetFloatIfPresent(Material m, string property, float value)
        {
            if (m.HasProperty(property)) m.SetFloat(property, value);
            if (property == "_Metallic" && m.HasProperty("metallicFactor"))
                m.SetFloat("metallicFactor", value);
            if (property == "_Smoothness" && m.HasProperty("roughnessFactor"))
                m.SetFloat("roughnessFactor", Mathf.Clamp01(1f - value));
        }

        internal static bool IsEmissiveMaterial(Material m, float threshold = 0.01f)
        {
            if (m.HasProperty("emissiveFactor") && m.GetColor("emissiveFactor").maxColorComponent > threshold)
                return true;
            if (m.HasProperty("_EmissionColor") && m.GetColor("_EmissionColor").maxColorComponent > threshold)
                return true;
            return false;
        }

        internal static void SetEmissive(Material m, Color color)
        {
            if (m.HasProperty("emissiveFactor")) m.SetColor("emissiveFactor", color);
            if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", color);
        }

        internal static void ScaleEmissive(Material m, float scale)
        {
            if (m.HasProperty("emissiveFactor")) m.SetColor("emissiveFactor", m.GetColor("emissiveFactor") * scale);
            if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", m.GetColor("_EmissionColor") * scale);
        }

        internal static Material CloneAndScaleEmissive(Material src, float scale)
        {
            if (src == null) return null;
            var copy = new Material(src);
            ScaleEmissive(copy, scale);
            return copy;
        }

        internal static void BindGltfTexture(
            Material mat,
            string prop,
            Texture2D tex,
            Vector2 scale,
            Vector2 offset,
            Vector4 st)
        {
            if (tex == null || !mat.HasProperty(prop)) return;
            mat.SetTexture(prop, tex);
            mat.SetTextureScale(prop, scale);
            mat.SetTextureOffset(prop, offset);
            string stProp = prop + "_ST";
            if (mat.HasProperty(stProp))
                mat.SetVector(stProp, st);
        }

        internal static Material MakeTransparentUnlit(
            string name,
            Color color,
            Texture2D tex = null,
            bool additive = false,
            bool doubleSided = false,
            int queueOffset = 0,
            bool premultipliedOneOne = false)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null)
                shader = Shader.Find("Unlit/Transparent");
            var m = new Material(shader) { name = name };
            SetBaseColor(m, color);
            if (tex != null && m.HasProperty("_BaseMap"))
                m.SetTexture("_BaseMap", tex);
            if (m.HasProperty("_Surface")) m.SetFloat("_Surface", 1f);
            if (m.HasProperty("_Blend")) m.SetFloat("_Blend", additive ? 2f : 0f);
            if (m.HasProperty("_AlphaClip")) m.SetFloat("_AlphaClip", 0f);
            m.DisableKeyword("_ALPHATEST_ON");
            if (premultipliedOneOne)
            {
                if (m.HasProperty("_SrcBlend")) m.SetInt("_SrcBlend", (int)BlendMode.One);
                if (m.HasProperty("_DstBlend")) m.SetInt("_DstBlend", (int)BlendMode.One);
            }
            else if (additive)
            {
                if (m.HasProperty("_SrcBlend")) m.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
                if (m.HasProperty("_DstBlend")) m.SetInt("_DstBlend", (int)BlendMode.One);
            }
            else
            {
                if (m.HasProperty("_SrcBlend")) m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
                if (m.HasProperty("_DstBlend")) m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                if (m.HasProperty("_SrcBlendAlpha")) m.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
                if (m.HasProperty("_DstBlendAlpha")) m.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            }
            if (m.HasProperty("_ZWrite")) m.SetFloat("_ZWrite", 0f);
            if (m.HasProperty("_Cull")) m.SetFloat("_Cull", doubleSided ? 0f : 2f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.SetOverrideTag("RenderType", "Transparent");
            m.renderQueue = (int)RenderQueue.Transparent + queueOffset;
            return m;
        }

        internal static Material MakeTransparentLit(string name, Color color, float metallic, float smoothness)
        {
            var m = ValidationUtility.MakeMaterial(name, color, metallic, smoothness);
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_Blend", 0f);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.SetOverrideTag("RenderType", "Transparent");
            m.renderQueue = (int)RenderQueue.Transparent;
            return m;
        }

        internal static Material MakeLitTextured(string name, Texture2D albedo, float metallic, float smoothness)
        {
            var material = ValidationUtility.MakeMaterial(name, Color.white, metallic, smoothness);
            material.SetTexture("_BaseMap", albedo);
            return material;
        }

        internal static void SetNormalMap(Material material, Texture2D normal, float strength)
        {
            material.SetTexture("_BumpMap", normal);
            material.SetFloat("_BumpScale", strength);
            material.EnableKeyword("_NORMALMAP");
        }

        internal static Material MakeLitPbr(string name, Texture2D albedo, Texture2D normal,
            Texture2D metallicSmooth, float metallic, float smoothness, float bumpScale)
        {
            var material = MakeLitTextured(name, albedo, metallic, smoothness);
            if (normal != null) SetNormalMap(material, normal, bumpScale);
            if (metallicSmooth != null)
            {
                material.SetTexture("_MetallicGlossMap", metallicSmooth);
                material.SetFloat("_Smoothness", 1f);
                material.EnableKeyword("_METALLICSPECGLOSSMAP");
            }
            return material;
        }

        // Periodic central differences support square and rectangular texture maps.
        // Airlock maps also store X in alpha for their existing normal unpacking path.
        internal static void BakeNormalMap(Texture2D target, float[] heights, float strength, bool xInAlpha = false)
        {
            int width = target.width, height = target.height;
            if (heights.Length != width * height)
                throw new ArgumentException("Height field dimensions must match the target texture.", nameof(heights));

            var pixels = new Color32[heights.Length];
            for (int y = 0; y < height; y++)
            {
                int above = (y + 1) % height * width;
                int below = (y - 1 + height) % height * width;
                int row = y * width;
                for (int x = 0; x < width; x++)
                {
                    int left = (x - 1 + width) % width;
                    int right = (x + 1) % width;
                    float dx = (heights[row + right] - heights[row + left]) * strength;
                    float dy = (heights[above + x] - heights[below + x]) * strength;
                    Vector3 n = new Vector3(-dx, -dy, 1f).normalized;
                    float r = n.x * 0.5f + 0.5f;
                    pixels[row + x] = new Color(r, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, xInAlpha ? r : 1f);
                }
            }
            target.SetPixels32(pixels);
            target.Apply();
        }
    }
}
