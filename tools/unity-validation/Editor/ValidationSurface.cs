using System;
using UnityEngine;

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
