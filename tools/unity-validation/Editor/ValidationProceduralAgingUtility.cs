using UnityEngine;

namespace DeepOrbitValidation
{
    public static class ValidationProceduralAgingUtility
    {
        public static Mesh CreatePlanarUvMesh(Mesh source, float uvScale)
        {
            var copy = Object.Instantiate(source);
            copy.name = source.name + " validation planar grime UV";
            Vector3[] vertices = copy.vertices;
            Vector3[] normals = copy.normals;
            var uvs = new Vector2[vertices.Length];
            for (int i = 0; i < vertices.Length; i++)
            {
                Vector3 normal = i < normals.Length ? normals[i] : Vector3.up;
                Vector3 a = new Vector3(Mathf.Abs(normal.x), Mathf.Abs(normal.y), Mathf.Abs(normal.z));
                Vector3 p = vertices[i];
                if (a.x >= a.y && a.x >= a.z)
                    uvs[i] = new Vector2(p.y, p.z) * uvScale;
                else if (a.y >= a.z)
                    uvs[i] = new Vector2(p.x, p.z) * uvScale;
                else
                    uvs[i] = new Vector2(p.x, p.y) * uvScale;
            }
            copy.uv = uvs;
            return copy;
        }

        public static Texture2D CreateGrimeTexture(string name, int seed, float amplitude)
        {
            const int size = 256;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, true, false)
            {
                name = name,
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear,
                anisoLevel = 4
            };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                float v = y / (float)size;
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;
                    float warpU = (Fbm01(u, v, seed + 101) - 0.5f) * 0.16f;
                    float warpV = (Fbm01(u, v, seed + 149) - 0.5f) * 0.16f;
                    float warpedU = u + warpU;
                    float warpedV = v + warpV;
                    float large = Fbm01(warpedU, warpedV, seed);
                    float medium = Fbm01(warpedU * 2f, warpedV * 2f, seed + 67);
                    float fine = TileableNoise(warpedU * 32f, warpedV * 32f, 32, 32, seed + 17);
                    float streakX = TileableNoise(warpedU * 4f, warpedV * 22f, 4, 22, seed + 31);
                    float streakY = TileableNoise(warpedU * 22f, warpedV * 4f, 22, 4, seed + 47);
                    float streakMaskX = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((streakX - 0.76f) / 0.18f));
                    float streakMaskY = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((streakY - 0.76f) / 0.18f));
                    float multidirectionalStain = (streakMaskX + streakMaskY) * 0.5f;
                    float blotch = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((large - 0.68f) / 0.22f));
                    float patch = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((medium - 0.72f) / 0.18f));
                    float dirt = Mathf.Clamp01(blotch * 0.22f + patch * 0.12f + multidirectionalStain * 0.42f + fine * 0.004f);
                    float scratch = fine > 0.988f ? 0.012f : 0.0f;
                    float value = Mathf.Clamp01(1.0f - amplitude * (dirt * 0.90f + scratch));
                    float rust = Mathf.Clamp01(multidirectionalStain * dirt * 1.35f);
                    float warm = 1.0f + (large - 0.5f) * 0.025f + rust * 0.12f;
                    byte r = (byte)Mathf.Clamp(Mathf.RoundToInt(255f * value * warm), 0, 255);
                    byte g = (byte)Mathf.Clamp(Mathf.RoundToInt(255f * value * (1.0f - rust * 0.035f)), 0, 255);
                    byte b = (byte)Mathf.Clamp(Mathf.RoundToInt(255f * value * (2.0f - warm) * (1.0f - rust * 0.16f)), 0, 255);
                    pixels[y * size + x] = new Color32(r, g, b, 255);
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(true, false);
            return texture;
        }

        public static Texture2D CreateOxidizedMetalTexture(string name, int seed, float amplitude)
        {
            const int size = 256;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, true, false)
            {
                name = name,
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear,
                anisoLevel = 4
            };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                float v = y / (float)size;
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;
                    float warpU = (Fbm01(u, v, seed + 101) - 0.5f) * 0.20f;
                    float warpV = (Fbm01(u, v, seed + 149) - 0.5f) * 0.20f;
                    float warpedU = u + warpU;
                    float warpedV = v + warpV;
                    float large = FbmLow01(warpedU, warpedV, seed);
                    float medium = FbmLow01(warpedU * 2f, warpedV * 2f, seed + 67);
                    float fine = TileableNoise(warpedU * 32f, warpedV * 32f, 32, 32, seed + 17);
                    float axialStreak = TileableNoise(warpedU * 5f, warpedV * 18f, 5, 18, seed + 31);
                    float oxidation = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((large - 0.56f) / 0.28f)) * 0.86f +
                        Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((medium - 0.70f) / 0.20f)) * 0.14f;
                    float streak = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((axialStreak - 0.72f) / 0.20f));
                    float scratch = fine > 0.992f ? 0.012f : 0.0f;
                    float value = Mathf.Clamp01(1.0f - amplitude * (oxidation * 0.42f + streak * 0.30f + scratch));
                    float redFactor = Mathf.Clamp01(1.0f - oxidation * 0.18f - streak * 0.055f);
                    float greenFactor = Mathf.Clamp01(1.0f - oxidation * 0.065f - streak * 0.018f);
                    float blueFactor = Mathf.Clamp01(1.0f + oxidation * 0.040f + streak * 0.012f);
                    byte r = (byte)Mathf.Clamp(Mathf.RoundToInt(255f * value * redFactor), 0, 255);
                    byte g = (byte)Mathf.Clamp(Mathf.RoundToInt(255f * value * greenFactor), 0, 255);
                    byte b = (byte)Mathf.Clamp(Mathf.RoundToInt(255f * value * blueFactor), 0, 255);
                    pixels[y * size + x] = new Color32(r, g, b, 255);
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(true, false);
            return texture;
        }

        public static Texture2D CreateMetallicRoughnessTexture(string name, int seed, float amplitude)
        {
            const int size = 256;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, true, true)
            {
                name = name,
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear,
                anisoLevel = 4
            };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                float v = y / (float)size;
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;
                    float warpU = (Fbm01(u, v, seed + 101) - 0.5f) * 0.16f;
                    float warpV = (Fbm01(u, v, seed + 149) - 0.5f) * 0.16f;
                    float warpedU = u + warpU;
                    float warpedV = v + warpV;
                    float large = Fbm01(warpedU, warpedV, seed);
                    float medium = Fbm01(warpedU * 2f, warpedV * 2f, seed + 67);
                    float fine = TileableNoise(warpedU * 32f, warpedV * 32f, 32, 32, seed + 17);
                    float streakX = TileableNoise(warpedU * 4f, warpedV * 22f, 4, 22, seed + 31);
                    float streakY = TileableNoise(warpedU * 22f, warpedV * 4f, 22, 4, seed + 47);
                    float multidirectionalStain = (Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((streakX - 0.76f) / 0.18f)) +
                        Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((streakY - 0.76f) / 0.18f))) * 0.5f;
                    float blotch = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((large - 0.68f) / 0.22f));
                    float patch = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((medium - 0.72f) / 0.18f));
                    float dirt = Mathf.Clamp01(blotch * 0.22f + patch * 0.12f + multidirectionalStain * 0.42f + fine * 0.004f);
                    float roughness = Mathf.Clamp01(Mathf.Lerp(0.68f, 1.0f, dirt * amplitude * 5.0f));
                    float metallic = Mathf.Clamp01(Mathf.Lerp(1.0f, 0.72f, dirt * amplitude * 4.0f));
                    byte r = 255;
                    byte g = (byte)Mathf.Clamp(Mathf.RoundToInt(255f * roughness), 0, 255);
                    byte b = (byte)Mathf.Clamp(Mathf.RoundToInt(255f * metallic), 0, 255);
                    pixels[y * size + x] = new Color32(r, g, b, 255);
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(true, false);
            return texture;
        }


        public static Texture2D CreateValidationEarthTexture()
        {
            const int width = 1024;
            const int height = 512;
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, true, false)
            {
                name = "validation procedural earth ocean cloud texture",
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear,
                anisoLevel = 4
            };
            var pixels = new Color32[width * height];
            for (int y = 0; y < height; y++)
            {
                float v = y / (float)height;
                for (int x = 0; x < width; x++)
                {
                    float u = x / (float)width;
                    float warpU = (Fbm01(u, v, 9103) - 0.5f) * 0.14f;
                    float warpV = (Fbm01(u, v, 9171) - 0.5f) * 0.10f;
                    float oceanNoise = Fbm01(u + warpU * 0.35f, v + warpV * 0.35f, 4013);
                    float cloudNoise = Fbm01(u + 0.17f + warpU, v * 0.82f + warpV, 8111);
                    float cloudBand = TileableNoise((u + warpU) * 4f, (v + warpV) * 8f, 4, 8, 8827);
                    float cloudDetail = TileableNoise((u + warpU) * 18f, (v + warpV) * 36f, 18, 36, 9101);
                    float cloudFine = TileableNoise((u + warpU) * 54f, (v + warpV) * 108f, 54, 108, 9287);
                    float cloudBase = cloudNoise * 0.70f + cloudBand * 0.30f;
                    float cloudMask = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((cloudBase - 0.45f) / 0.25f));
                    cloudMask = Mathf.Clamp01(cloudMask + (cloudDetail - 0.5f) * 0.34f * cloudMask + (cloudFine - 0.5f) * 0.18f * cloudMask);
                    float latitudeShade = Mathf.Lerp(0.80f, 1.08f, Mathf.Clamp01(1.0f - Mathf.Abs(v - 0.46f) * 1.35f));
                    Color oceanDeep = new Color(0.015f, 0.085f, 0.220f, 1f);
                    Color oceanLight = new Color(0.030f, 0.230f, 0.500f, 1f);
                    Color ocean = Color.Lerp(oceanDeep, oceanLight, oceanNoise) * latitudeShade;
                    float cloudShade = Mathf.Lerp(0.74f, 1.0f, cloudDetail);
                    Color cloud = new Color(0.74f * cloudShade, 0.84f * cloudShade, 0.94f * cloudShade, 1f);
                    Color final = Color.Lerp(ocean, cloud, cloudMask * 0.72f);
                    pixels[y * width + x] = final;
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(true, false);
            return texture;
        }

        private static float FbmLow01(float u, float v, int seed)
        {
            float sum =
                TileableNoise(u * 3f, v * 3f, 3, 3, seed) * 0.68f +
                TileableNoise(u * 6f, v * 6f, 6, 6, seed + 1) * 0.32f;
            return Mathf.Clamp01(sum);
        }

        private static float Fbm01(float u, float v, int seed)
        {
            float sum =
                TileableNoise(u * 4f, v * 4f, 4, 4, seed) * 0.48f +
                TileableNoise(u * 8f, v * 8f, 8, 8, seed + 1) * 0.27f +
                TileableNoise(u * 16f, v * 16f, 16, 16, seed + 2) * 0.16f +
                TileableNoise(u * 32f, v * 32f, 32, 32, seed + 3) * 0.09f;
            return Mathf.Clamp01(sum);
        }

        private static float TileableNoise(float x, float y, int periodX, int periodY, int seed)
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

        private static int PositiveModulo(int value, int modulus)
        {
            int result = value % modulus;
            return result < 0 ? result + modulus : result;
        }

        private static float LatticeHash(int x, int y, int seed)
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
