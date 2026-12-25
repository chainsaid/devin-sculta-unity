using UnityEngine;
using UnityEngine.Rendering;

namespace DeepOrbitValidation
{
    public static class ValidationProceduralAgingUtility
    {
        public sealed class ProceduralWeatheringSet
        {
            public Texture2D Albedo;
            public Texture2D MetallicRoughness;
            public Texture2D Normal;
            public Texture2D Occlusion;
        }

        public static Mesh CreatePlanarUvMesh(Mesh source, float uvScale)
        {
            var copy = Object.Instantiate(source);
            copy.name = source.name + " validation planar grime UV";
            if (copy.normals == null || copy.normals.Length != copy.vertexCount)
                copy.RecalculateNormals();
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
            copy.RecalculateTangents();
            return copy;
        }

        public static Mesh CreateRingPolarUvMesh(Mesh source, float uvScale)
        {
            var copy = Object.Instantiate(source);
            copy.name = source.name + " validation polar ring UV";
            if (copy.normals == null || copy.normals.Length != copy.vertexCount)
                copy.RecalculateNormals();
            Vector3[] vertices = copy.vertices;
            Vector3[] normals = copy.normals;
            var uvs = new Vector2[vertices.Length];
            if (vertices.Length == 0)
            {
                copy.uv = uvs;
                return copy;
            }

            float sumX = 0f;
            float sumY = 0f;
            float sumR = 0f;
            for (int i = 0; i < vertices.Length; i++)
            {
                Vector3 p = vertices[i];
                sumX += p.x;
                sumY += p.y;
                sumR += Mathf.Sqrt(p.x * p.x + p.y * p.y);
            }
            float meanR = sumR / vertices.Length;
            if (meanR > 25f)
            {
                float cx = sumX / vertices.Length;
                float cy = sumY / vertices.Length;
                float baseAngleDeg = Mathf.Atan2(cy, cx) * Mathf.Rad2Deg;
                for (int i = 0; i < vertices.Length; i++)
                {
                    Vector3 p = vertices[i];
                    Vector3 normal = i < normals.Length ? normals[i] : Vector3.forward;
                    float r = Mathf.Sqrt(p.x * p.x + p.y * p.y);
                    float dAngleRad = Mathf.DeltaAngle(baseAngleDeg, Mathf.Atan2(p.y, p.x) * Mathf.Rad2Deg) * Mathf.Deg2Rad;
                    float arcS = 54f * dAngleRad;
                    if (Mathf.Abs(normal.z) >= Mathf.Max(Mathf.Abs(normal.x), Mathf.Abs(normal.y)))
                        uvs[i] = new Vector2((r - 48f) * uvScale, arcS * uvScale);
                    else
                        uvs[i] = new Vector2(p.z * uvScale, arcS * uvScale);
                }
            }
            else
            {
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
            }

            copy.uv = uvs;
            copy.RecalculateTangents();
            return copy;
        }

        public static ProceduralWeatheringSet CreateHullArmorWeatheringSet(
            string namePrefix,
            int seed,
            float grimeStrength,
            float rustStrength,
            float seamStrength)
        {
            const int size = 512;
            var albedo = CreateRepeatTexture(namePrefix + " albedo", size, false);
            var mr = CreateRepeatTexture(namePrefix + " mr", size, true);
            var normal = CreateRepeatTexture(namePrefix + " normal", size, true);
            var occlusion = CreateRepeatTexture(namePrefix + " ao", size, true);

            var albedoPx = new Color32[size * size];
            var mrPx = new Color32[size * size];
            var normalPx = new Color32[size * size];
            var aoPx = new Color32[size * size];
            var heights = new float[size * size];

            float[] uSeams = { 0.0f, 0.48f };
            float[][] vSeamsByBand =
            {
                new[] { 0.08f, 0.56f },
                new[] { 0.31f, 0.74f }
            };

            for (int y = 0; y < size; y++)
            {
                float v = y / (float)size;
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;

                    // Elongated aerospace hull plating layout (larger plates, hairline joints).
                    int bandIdx = 1;
                    for (int bi = 0; bi < uSeams.Length; bi++)
                    {
                        float next = bi + 1 < uSeams.Length ? uSeams[bi + 1] : 1.0f;
                        if (u >= uSeams[bi] && u < next)
                        {
                            bandIdx = bi;
                            break;
                        }
                    }

                    float duSeam = 1f;
                    for (int bi = 0; bi < uSeams.Length; bi++)
                        duSeam = Mathf.Min(duSeam, WrappedDist01(u, uSeams[bi]));

                    float[] bandV = vSeamsByBand[bandIdx];
                    float dvSeam = 1f;
                    int cellIdx = bandV.Length - 1;
                    for (int k = 0; k < bandV.Length; k++)
                    {
                        dvSeam = Mathf.Min(dvSeam, WrappedDist01(v, bandV[k]));
                        if (v >= bandV[k])
                            cellIdx = k;
                    }

                    float seamDist = Mathf.Min(duSeam, dvSeam);
                    float seamGroove = 1f - SmoothRange(0.0012f, 0.0034f, seamDist);
                    float seamHalo = 1f - SmoothRange(0.0020f, 0.026f, seamDist);
                    float cornerProx = Mathf.Clamp01(1f - Mathf.Max(duSeam, dvSeam) / 0.036f);

                    float cellHash = LatticeHash(bandIdx, cellIdx, seed + 211);
                    float cellWarmHash = LatticeHash(bandIdx + 17, cellIdx + 9, seed + 277);
                    float subPanelTone = Mathf.Lerp(0.92f, 1.04f, cellHash);
                    float subPanelWarm = Mathf.Lerp(-0.016f, 0.016f, cellWarmHash);

                    // Subtle weathered fastener dimples hugging both sides of plate joints.
                    float rivetBandU = 1f - SmoothRange(0.0011f, 0.0028f, Mathf.Abs(duSeam - 0.0085f));
                    float rivetDotV = 1f - SmoothRange(0.05f, 0.14f, WrappedDist01(Mathf.Repeat(v * 20f, 1f), 0.5f));
                    float rivetBandV = 1f - SmoothRange(0.0011f, 0.0028f, Mathf.Abs(dvSeam - 0.0085f));
                    float rivetDotU = 1f - SmoothRange(0.05f, 0.14f, WrappedDist01(Mathf.Repeat(u * 20f, 1f), 0.5f));
                    float rivetNoise = TileableNoise(u * 48f, v * 48f, 48, 48, seed + 307);
                    float rivetMask = Mathf.Clamp01(Mathf.Max(rivetBandU * rivetDotV, rivetBandV * rivetDotU)) *
                        Mathf.Lerp(0.55f, 1.0f, rivetNoise);

                    // Domain-warped multi-scale orbital weathering & directional runoff streaks.
                    float warpU = (Fbm01(u, v, seed + 101) - 0.5f) * 0.11f;
                    float warpV = (Fbm01(u, v, seed + 149) - 0.5f) * 0.11f;
                    float wu = u + warpU;
                    float wv = v + warpV;

                    float macroRaw = FbmLow01(wu, wv, seed) * 0.62f + Fbm01(wu, wv, seed + 13) * 0.38f;
                    float macro = SmoothRange(0.46f, 0.72f, macroRaw);
                    float mediumRaw = Fbm01(wu * 2f, wv * 2f, seed + 67);
                    float medium = SmoothRange(0.50f, 0.74f, mediumRaw);

                    float radialStreakRaw =
                        TileableNoise(wu * 5f, wv * 40f, 5, 40, seed + 31) * 0.58f +
                        TileableNoise(wu * 10f, wv * 64f, 10, 64, seed + 53) * 0.42f;
                    float radialStreak = SmoothRange(0.52f, 0.75f, radialStreakRaw) *
                        Mathf.Clamp01(SmoothRange(0.42f, 0.70f, macroRaw) * 0.80f + seamHalo * 0.65f);

                    float hoopStreakRaw = TileableNoise(wu * 36f, wv * 5f, 36, 5, seed + 47);
                    float hoopStreak = SmoothRange(0.54f, 0.76f, hoopStreakRaw) *
                        Mathf.Clamp01(SmoothRange(0.44f, 0.70f, mediumRaw) * 0.70f + seamHalo * 0.48f);

                    float fineChip =
                        TileableNoise(wu * 32f, wv * 32f, 32, 32, seed + 83) * 0.55f +
                        TileableNoise(wu * 64f, wv * 64f, 64, 64, seed + 97) * 0.45f;
                    float chipMask = SmoothRange(0.44f, 0.70f, fineChip * (seamHalo * 0.92f + cornerProx * 0.58f + macro * 0.20f));

                    float oilCanning = FbmLow01(u * 2f, v * 2f, seed + 193) - 0.5f;
                    float microPit = TileableNoise(u * 64f, v * 64f, 64, 64, seed + 229);

                    float sootCore = Mathf.Clamp01(macro * 0.45f + medium * 0.24f + radialStreak * 0.72f + hoopStreak * 0.40f + seamHalo * 0.26f + cornerProx * 0.32f);
                    float grimeMix = Mathf.Clamp01(sootCore * grimeStrength);
                    float rustMask = Mathf.Clamp01((radialStreak * 0.90f + hoopStreak * 0.46f + seamHalo * 0.50f + rivetMask * 0.45f) *
                        Mathf.Lerp(0.32f, 1.0f, macro) * rustStrength);

                    // Albedo in sRGB space: sun-bleached chalky off-white base, derelict charcoal soot, rust runoff, bare steel chips.
                    float baseR = Mathf.Clamp01(subPanelTone * (1.0f + subPanelWarm));
                    float baseG = Mathf.Clamp01(subPanelTone * (1.0f + subPanelWarm * 0.3f));
                    float baseB = Mathf.Clamp01(subPanelTone * (1.0f - subPanelWarm * 0.6f));

                    // Cool neutral charcoal soot/grime balanced between derelict grit and clean hull plates.
                    float r = Mathf.Lerp(baseR, 0.24f, grimeMix * 0.80f);
                    float g = Mathf.Lerp(baseG, 0.238f, grimeMix * 0.80f);
                    float b = Mathf.Lerp(baseB, 0.24f, grimeMix * 0.80f);

                    // Oxidized rust runoff staining.
                    r = Mathf.Lerp(r, 0.50f, rustMask * 0.72f);
                    g = Mathf.Lerp(g, 0.28f, rustMask * 0.72f);
                    b = Mathf.Lerp(b, 0.14f, rustMask * 0.72f);

                    // Hairline seam joint and subtle fastener bleed.
                    float seamDarken = Mathf.Clamp01((seamGroove * 0.68f + rivetMask * 0.30f) * seamStrength);
                    r = Mathf.Lerp(r, 0.15f, seamDarken);
                    g = Mathf.Lerp(g, 0.15f, seamDarken);
                    b = Mathf.Lerp(b, 0.15f, seamDarken);

                    // Chipped bare-metal plate edges.
                    r = Mathf.Lerp(r, 0.48f, chipMask * 0.76f);
                    g = Mathf.Lerp(g, 0.49f, chipMask * 0.76f);
                    b = Mathf.Lerp(b, 0.52f, chipMask * 0.76f);

                    // Subtle micro variation.
                    float microShade = Mathf.Lerp(0.97f, 1.02f, microPit);
                    r = Mathf.Clamp01(r * microShade);
                    g = Mathf.Clamp01(g * microShade);
                    b = Mathf.Clamp01(b * microShade);

                    int idx = y * size + x;
                    albedoPx[idx] = new Color32(ToByte(r), ToByte(g), ToByte(b), 255);

                    // Linear MetallicRoughness map (G=roughness, B=metallic).
                    float cleanRough = Mathf.Lerp(0.68f, 0.78f, microPit);
                    float roughness = Mathf.Lerp(cleanRough, Mathf.Lerp(0.86f, 0.96f, macro), Mathf.Clamp01(grimeMix * 1.1f + rustMask * 0.9f));
                    roughness = Mathf.Lerp(roughness, Mathf.Lerp(0.34f, 0.44f, microPit), chipMask);

                    float metallic = Mathf.Lerp(0.08f, 0.03f, Mathf.Clamp01(grimeMix + rustMask));
                    metallic = Mathf.Lerp(metallic, 0.84f, chipMask);
                    mrPx[idx] = new Color32(255, ToByte(roughness), ToByte(metallic), 255);

                    // Linear Ambient Occlusion map.
                    float ao = Mathf.Clamp01(1.0f - seamGroove * seamStrength * 0.38f - seamHalo * 0.08f - cornerProx * 0.12f - rivetMask * 0.14f - sootCore * 0.10f);
                    byte aoB = ToByte(ao);
                    aoPx[idx] = new Color32(aoB, aoB, aoB, 255);

                    // Height field for crisp hairline seams/rivets without hammered orange-peel noise.
                    heights[idx] = oilCanning * 0.032f - seamGroove * seamStrength * 0.62f - rivetMask * seamStrength * 0.28f - chipMask * 0.18f - microPit * 0.010f;
                }
            }

            // Compute wrapped central-difference tangent-space normal matching glTFast Normal.cginc.
            const float slopeScale = 1.6f;
            for (int y = 0; y < size; y++)
            {
                int ym = (y - 1 + size) % size;
                int yp = (y + 1) % size;
                for (int x = 0; x < size; x++)
                {
                    int xm = (x - 1 + size) % size;
                    int xp = (x + 1) % size;
                    float dhdu = (heights[y * size + xp] - heights[y * size + xm]) * slopeScale;
                    float dhdv = (heights[yp * size + x] - heights[ym * size + x]) * slopeScale;
                    Vector3 n = new Vector3(-dhdu, -dhdv, 1.0f).normalized;
                    normalPx[y * size + x] = new Color32(
                        ToByte(n.x * 0.5f + 0.5f),
                        ToByte(n.y * 0.5f + 0.5f),
                        ToByte(n.z * 0.5f + 0.5f),
                        255);
                }
            }

            albedo.SetPixels32(albedoPx);
            albedo.Apply(true, false);
            mr.SetPixels32(mrPx);
            mr.Apply(true, false);
            normal.SetPixels32(normalPx);
            normal.Apply(true, false);
            occlusion.SetPixels32(aoPx);
            occlusion.Apply(true, false);

            return new ProceduralWeatheringSet
            {
                Albedo = albedo,
                MetallicRoughness = mr,
                Normal = normal,
                Occlusion = occlusion
            };
        }

        private static Texture2D CreateRepeatTexture(string name, int size, bool linear)
        {
            return new Texture2D(size, size, TextureFormat.RGBA32, true, linear)
            {
                name = name,
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear,
                anisoLevel = 4
            };
        }

        private static float WrappedDist01(float a, float b)
        {
            float d = Mathf.Abs(a - b);
            return d > 0.5f ? 1f - d : d;
        }

        private static float SmoothRange(float edge0, float edge1, float x)
        {
            float t = Mathf.Clamp01((x - edge0) / (edge1 - edge0));
            return t * t * (3f - 2f * t);
        }

        private static byte ToByte(float value)
        {
            return (byte)Mathf.Clamp(Mathf.RoundToInt(255f * value), 0, 255);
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


        public static Mesh CreateHighResSphereMesh(string name, int lonSegments, int latSegments, float radius = 0.5f)
        {
            lonSegments = Mathf.Max(8, lonSegments);
            latSegments = Mathf.Max(4, latSegments);
            int stride = lonSegments + 1;
            int vertCount = stride * (latSegments + 1);
            var vertices = new Vector3[vertCount];
            var normals = new Vector3[vertCount];
            var uvs = new Vector2[vertCount];
            var triangles = new int[lonSegments * latSegments * 6];

            int vi = 0;
            for (int y = 0; y <= latSegments; y++)
            {
                float vFrac = y / (float)latSegments;
                float phi = vFrac * Mathf.PI;
                float sinPhi = Mathf.Sin(phi);
                float cosPhi = Mathf.Cos(phi);
                for (int x = 0; x <= lonSegments; x++)
                {
                    float uFrac = x / (float)lonSegments;
                    float theta = uFrac * Mathf.PI * 2f;
                    Vector3 n = new Vector3(
                        sinPhi * Mathf.Cos(theta),
                        cosPhi,
                        sinPhi * Mathf.Sin(theta));
                    normals[vi] = n;
                    vertices[vi] = n * radius;
                    uvs[vi] = new Vector2(uFrac, 1f - vFrac);
                    vi++;
                }
            }

            int ti = 0;
            for (int y = 0; y < latSegments; y++)
            {
                for (int x = 0; x < lonSegments; x++)
                {
                    int a = y * stride + x;
                    int b = a + 1;
                    int c = a + stride;
                    int d = c + 1;
                    triangles[ti++] = a;
                    triangles[ti++] = b;
                    triangles[ti++] = c;
                    triangles[ti++] = b;
                    triangles[ti++] = d;
                    triangles[ti++] = c;
                }
            }

            var mesh = new Mesh
            {
                name = name,
                indexFormat = vertCount > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16
            };
            mesh.vertices = vertices;
            mesh.normals = normals;
            mesh.uv = uvs;
            mesh.triangles = triangles;
            mesh.RecalculateBounds();
            return mesh;
        }

        public static Texture2D CreateValidationEarthTexture()
        {
            const int width = 2048;
            const int height = 1024;
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, true, false)
            {
                name = "validation procedural earth ocean cloud texture",
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear,
                anisoLevel = 8
            };
            var pixels = new Color32[width * height];

            float[] swirlCx = { 0.22f, 0.58f, 0.83f };
            float[] swirlCy = { 0.34f, 0.62f, 0.44f };
            float[] swirlRad = { 0.12f, 0.15f, 0.10f };
            float[] swirlStr = { 2.9f, -2.5f, 2.2f };

            for (int y = 0; y < height; y++)
            {
                float v = y / (float)height;
                for (int x = 0; x < width; x++)
                {
                    float u = x / (float)width;

                    // Subtle tileable cyclone swirl field for orbital cloud bands.
                    float su = u;
                    float sv = v;
                    float spiralBoost = 0f;
                    for (int s = 0; s < swirlCx.Length; s++)
                    {
                        float dx = su - swirlCx[s];
                        if (dx > 0.5f) dx -= 1f;
                        if (dx < -0.5f) dx += 1f;
                        float dy = (sv - swirlCy[s]) * 0.62f;
                        float dist = Mathf.Sqrt(dx * dx + dy * dy);
                        float rNorm = dist / swirlRad[s];
                        if (rNorm < 1.6f)
                        {
                            float falloff = Mathf.Exp(-rNorm * rNorm * 1.45f);
                            float angle = swirlStr[s] * falloff;
                            float ca = Mathf.Cos(angle);
                            float sa = Mathf.Sin(angle);
                            float rx = dx * ca - dy * sa;
                            float ry = dx * sa + dy * ca;
                            su += (rx - dx);
                            sv += (ry - dy) / 0.62f;
                            float eyeSoft = 0.58f + 0.42f * SmoothRange(0.02f, 0.26f, rNorm);
                            spiralBoost = Mathf.Max(spiralBoost, falloff * eyeSoft * 0.26f);
                        }
                    }

                    float warpU = (Fbm01(su, sv, 9103) - 0.5f) * 0.13f;
                    float warpV = (Fbm01(su, sv, 9171) - 0.5f) * 0.09f;
                    float cu = su + warpU;
                    float cv = sv + warpV;

                    // Deep orbital sapphire ocean with localized turquoise reefs & muted coastal islands.
                    float continentNoise = FbmLow01(u + warpU * 0.30f, v + warpV * 0.28f, 4409) * 0.65f +
                        Fbm01(u + warpU * 0.22f, v + warpV * 0.22f, 4637) * 0.35f;
                    float oceanVar = Fbm01(u + warpU * 0.25f, v + warpV * 0.25f, 4013);
                    float latitudeShade = Mathf.Lerp(0.84f, 1.08f, Mathf.Clamp01(1.0f - Mathf.Abs(v - 0.48f) * 1.30f));

                    Color oceanDeep = new Color(0.016f, 0.115f, 0.360f, 1f);
                    Color oceanMid = new Color(0.035f, 0.270f, 0.580f, 1f);
                    Color shoalCyan = new Color(0.055f, 0.470f, 0.660f, 1f);
                    Color landGreen = new Color(0.140f, 0.230f, 0.170f, 1f);
                    Color landArid = new Color(0.360f, 0.320f, 0.230f, 1f);

                    Color surface = Color.Lerp(oceanDeep, oceanMid, SmoothRange(0.26f, 0.72f, oceanVar));
                    float shoalMask = SmoothRange(0.53f, 0.67f, continentNoise) * (1f - SmoothRange(0.67f, 0.74f, continentNoise));
                    surface = Color.Lerp(surface, shoalCyan, shoalMask * 0.90f);

                    float landMask = SmoothRange(0.66f, 0.71f, continentNoise);
                    float aridMix = SmoothRange(0.38f, 0.72f, Fbm01(u * 2f + warpU * 0.2f, v * 2f + warpV * 0.2f, 5209));
                    Color landColor = Color.Lerp(landGreen, landArid, aridMix);
                    surface = Color.Lerp(surface, landColor, landMask * 0.90f);
                    surface *= latitudeShade;

                    // Multi-octave cumulus & swirling cyclone cloud deck with crisp orbital edges.
                    float cloudBase =
                        TileableNoise(cu * 4f, cv * 4f, 4, 4, 8111) * 0.16f +
                        TileableNoise(cu * 8f, cv * 8f, 8, 8, 8112) * 0.18f +
                        TileableNoise(cu * 16f, cv * 16f, 16, 16, 8113) * 0.20f +
                        TileableNoise(cu * 32f, cv * 32f, 32, 32, 8114) * 0.18f +
                        TileableNoise(cu * 64f, cv * 64f, 64, 64, 8115) * 0.14f +
                        TileableNoise(cu * 128f, cv * 128f, 128, 128, 8116) * 0.09f +
                        TileableNoise(cu * 256f, cv * 256f, 256, 256, 8117) * 0.05f;
                    float cloudBand = TileableNoise(cu * 5f, cv * 10f, 5, 10, 8827);
                    float cloudBillow = TileableNoise(cu * 36f + warpU * 4f, cv * 72f + warpV * 4f, 36, 72, 9101);
                    float cloudWisp = TileableNoise(cu * 112f, cv * 160f, 112, 160, 9287);

                    float cloudDensity = cloudBase * 0.80f + cloudBand * 0.20f + spiralBoost * 0.85f;
                    float cloudMask = SmoothRange(0.555f, 0.705f, cloudDensity);
                    cloudMask = Mathf.Clamp01(cloudMask + (cloudBillow - 0.5f) * 0.44f * SmoothRange(0.05f, 0.60f, cloudMask) + (cloudWisp - 0.5f) * 0.28f * SmoothRange(0.05f, 0.55f, cloudMask));
                    cloudMask = SmoothRange(0.20f, 0.70f, cloudMask);

                    // Subtle cloud cast shadow on underlying ocean/land for crisp orbital relief.
                    float shadowSample = TileableNoise((cu + 0.008f) * 8f, (cv - 0.006f) * 8f, 8, 8, 8112) * 0.6f +
                        TileableNoise((cu + 0.008f) * 16f, (cv - 0.006f) * 16f, 16, 16, 8113) * 0.4f;
                    float castShadow = SmoothRange(0.55f, 0.76f, shadowSample) * (1f - cloudMask) * 0.22f;
                    surface *= (1f - castShadow);

                    float cloudTop = SmoothRange(0.28f, 0.85f, cloudMask * 0.65f + cloudBillow * 0.35f);
                    Color cloudBaseColor = new Color(0.48f, 0.62f, 0.80f, 1f);
                    Color cloudTopColor = new Color(0.93f, 0.96f, 1.00f, 1f);
                    Color cloud = Color.Lerp(cloudBaseColor, cloudTopColor, cloudTop);

                    Color final = Color.Lerp(surface, cloud, cloudMask * 0.92f);
                    final.a = 1f;
                    pixels[y * width + x] = final;
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(true, false);
            return texture;
        }

        public static Texture2D CreateValidationStarfieldTexture()
        {
            const int width = 4096;
            const int height = 2048;
            // Disable mipmaps so 1px pinpoint stars remain crisp instead of blurring out.
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false, false)
            {
                name = "validation procedural deep space starfield",
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear,
                anisoLevel = 1
            };
            var pixels = new Color32[width * height];
            var bg = new Color32(0, 1, 3, 255);
            for (int i = 0; i < pixels.Length; i++)
                pixels[i] = bg;

            const int starCount = 3000;
            for (int i = 0; i < starCount; i++)
            {
                float fx = LatticeHash(i, 17, 6113);
                float fy = LatticeHash(i, 31, 6197);
                float lumRand = LatticeHash(i, 53, 6271);
                float tempRand = LatticeHash(i, 79, 6353);

                int px = Mathf.Clamp(Mathf.FloorToInt(fx * width), 0, width - 1);
                int py = Mathf.Clamp(Mathf.FloorToInt(fy * height), 0, height - 1);

                float brightness = Mathf.Lerp(0.18f, 0.85f, lumRand * lumRand * lumRand);
                Color tint;
                if (tempRand < 0.28f)
                    tint = new Color(0.76f, 0.86f, 1.00f, 1f);
                else if (tempRand > 0.78f)
                    tint = new Color(1.00f, 0.88f, 0.70f, 1f);
                else
                    tint = new Color(0.96f, 0.96f, 0.98f, 1f);

                int idx = py * width + px;
                pixels[idx] = new Color32(
                    ToByte(Mathf.Clamp01(pixels[idx].r / 255f + tint.r * brightness)),
                    ToByte(Mathf.Clamp01(pixels[idx].g / 255f + tint.g * brightness)),
                    ToByte(Mathf.Clamp01(pixels[idx].b / 255f + tint.b * brightness)),
                    255);

                // Ultra-rare brighter stars get a faint 1px cross halo.
                if (lumRand > 0.992f)
                {
                    float halo = brightness * 0.18f;
                    int[] dx = { -1, 1, 0, 0 };
                    int[] dy = { 0, 0, -1, 1 };
                    for (int k = 0; k < 4; k++)
                    {
                        int nx = (px + dx[k] + width) % width;
                        int ny = Mathf.Clamp(py + dy[k], 0, height - 1);
                        int nidx = ny * width + nx;
                        pixels[nidx] = new Color32(
                            ToByte(Mathf.Clamp01(pixels[nidx].r / 255f + tint.r * halo)),
                            ToByte(Mathf.Clamp01(pixels[nidx].g / 255f + tint.g * halo)),
                            ToByte(Mathf.Clamp01(pixels[nidx].b / 255f + tint.b * halo)),
                            255);
                    }
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply(false, false);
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
