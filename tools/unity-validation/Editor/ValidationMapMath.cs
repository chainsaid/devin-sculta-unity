using UnityEngine;

namespace DeepOrbitValidation
{
    // Pure map helpers shared with the spacecraft materials. No scene dependencies.
    internal static class ValidationMapMath
    {
        internal static Texture2D CreateRepeatTexture(string name, int size, bool linear)
        {
            return new Texture2D(size, size, TextureFormat.RGBA32, true, linear)
            {
                name = name,
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear,
                anisoLevel = 4
            };
        }

        internal static float WrappedDist01(float a, float b)
        {
            float d = Mathf.Abs(a - b);
            return d > 0.5f ? 1f - d : d;
        }

        internal static float SmoothRange(float edge0, float edge1, float x)
        {
            float t = Mathf.Clamp01((x - edge0) / (edge1 - edge0));
            return t * t * (3f - 2f * t);
        }

        internal static byte ToByte(float value)
        {
            return (byte)Mathf.Clamp(Mathf.RoundToInt(255f * value), 0, 255);
        }

        internal static float FbmLow01(float u, float v, int seed)
        {
            float sum =
                TileableNoise(u * 3f, v * 3f, 3, 3, seed) * 0.68f +
                TileableNoise(u * 6f, v * 6f, 6, 6, seed + 1) * 0.32f;
            return Mathf.Clamp01(sum);
        }

        internal static float Fbm01(float u, float v, int seed)
        {
            float sum =
                TileableNoise(u * 4f, v * 4f, 4, 4, seed) * 0.48f +
                TileableNoise(u * 8f, v * 8f, 8, 8, seed + 1) * 0.27f +
                TileableNoise(u * 16f, v * 16f, 16, 16, seed + 2) * 0.16f +
                TileableNoise(u * 32f, v * 32f, 32, 32, seed + 3) * 0.09f;
            return Mathf.Clamp01(sum);
        }

        internal static float TileableNoise(float x, float y, int periodX, int periodY, int seed)
        {
            int x0 = Mathf.FloorToInt(x);
            int y0 = Mathf.FloorToInt(y);
            float tx = x - x0;
            float ty = y - y0;
            tx = tx * tx * (3f - 2f * tx);
            ty = ty * ty * (3f - 2f * ty);
            int xa = PositiveModulo(x0, periodX);
            int xb = PositiveModulo(x0 + 1, periodX);
            int ya = PositiveModulo(y0, periodY);
            int yb = PositiveModulo(y0 + 1, periodY);
            float a = LatticeHash(xa, ya, seed);
            float b = LatticeHash(xb, ya, seed);
            float c = LatticeHash(xa, yb, seed);
            float d = LatticeHash(xb, yb, seed);
            return Mathf.Lerp(Mathf.Lerp(a, b, tx), Mathf.Lerp(c, d, tx), ty);
        }

        internal static int PositiveModulo(int value, int modulus)
        {
            int result = value % modulus;
            return result < 0 ? result + modulus : result;
        }

        internal static float LatticeHash(int x, int y, int seed)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263 + seed * 1442695041);
                h = (h ^ (h >> 13)) * 1274126177u;
                h ^= h >> 16;
                return (h & 0xffff) / 65535f;
            }
        }
    }
}
