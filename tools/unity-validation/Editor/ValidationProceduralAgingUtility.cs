using UnityEngine;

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

            float[] uSeams = { 0.0f, 0.24f, 0.53f, 0.79f };
            float[][] vSeamsByBand =
            {
                new[] { 0.05f, 0.36f, 0.68f },
                new[] { 0.19f, 0.48f, 0.83f },
                new[] { 0.09f, 0.41f, 0.73f, 0.94f },
                new[] { 0.26f, 0.57f, 0.88f }
            };

            for (int y = 0; y < size; y++)
            {
                float v = y / (float)size;
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;

                    // Brick-staggered radial/circumferential hull sub-panel layout.
                    int bandIdx = 3;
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
                    float seamGroove = 1f - SmoothRange(0.0018f, 0.0052f, seamDist);
                    float seamHalo = 1f - SmoothRange(0.003f, 0.055f, seamDist);
                    float cornerProx = Mathf.Clamp01(1f - Mathf.Max(duSeam, dvSeam) / 0.065f);

                    float cellHash = LatticeHash(bandIdx, cellIdx, seed + 211);
                    float cellWarmHash = LatticeHash(bandIdx + 17, cellIdx + 9, seed + 277);
                    float subPanelTone = Mathf.Lerp(0.94f, 1.045f, cellHash);
                    float subPanelWarm = Mathf.Lerp(-0.018f, 0.018f, cellWarmHash);

                    // Subtle weathered fastener dimples hugging both sides of plate joints.
                    float rivetBandU = 1f - SmoothRange(0.0018f, 0.0044f, Mathf.Abs(duSeam - 0.0115f));
                    float rivetDotV = 1f - SmoothRange(0.06f, 0.16f, WrappedDist01(Mathf.Repeat(v * 22f, 1f), 0.5f));
                    float rivetBandV = 1f - SmoothRange(0.0018f, 0.0044f, Mathf.Abs(dvSeam - 0.0115f));
                    float rivetDotU = 1f - SmoothRange(0.06f, 0.16f, WrappedDist01(Mathf.Repeat(u * 22f, 1f), 0.5f));
                    float rivetNoise = TileableNoise(u * 48f, v * 48f, 48, 48, seed + 307);
                    float rivetMask = Mathf.Clamp01(Mathf.Max(rivetBandU * rivetDotV, rivetBandV * rivetDotU)) *
                        Mathf.Lerp(0.55f, 1.0f, rivetNoise);

                    // Domain-warped multi-scale orbital weathering & directional runoff streaks.
                    float warpU = (Fbm01(u, v, seed + 101) - 0.5f) * 0.11f;
                    float warpV = (Fbm01(u, v, seed + 149) - 0.5f) * 0.11f;
                    float wu = u + warpU;
                    float wv = v + warpV;

                    float macroRaw = FbmLow01(wu, wv, seed) * 0.62f + Fbm01(wu, wv, seed + 13) * 0.38f;
                    float macro = SmoothRange(0.42f, 0.66f, macroRaw);
                    float mediumRaw = Fbm01(wu * 2f, wv * 2f, seed + 67);
                    float medium = SmoothRange(0.45f, 0.68f, mediumRaw);

                    float radialStreakRaw =
                        TileableNoise(wu * 3f, wv * 28f, 3, 28, seed + 31) * 0.58f +
                        TileableNoise(wu * 6f, wv * 44f, 6, 44, seed + 53) * 0.42f;
                    float radialStreak = SmoothRange(0.50f, 0.74f, radialStreakRaw) *
                        Mathf.Clamp01(SmoothRange(0.38f, 0.66f, macroRaw) * 0.85f + seamHalo * 0.75f);

                    float hoopStreakRaw = TileableNoise(wu * 26f, wv * 4f, 26, 4, seed + 47);
                    float hoopStreak = SmoothRange(0.52f, 0.76f, hoopStreakRaw) *
                        Mathf.Clamp01(SmoothRange(0.42f, 0.68f, mediumRaw) * 0.75f + seamHalo * 0.55f);

                    float fineChip =
                        TileableNoise(wu * 32f, wv * 32f, 32, 32, seed + 83) * 0.55f +
                        TileableNoise(wu * 64f, wv * 64f, 64, 64, seed + 97) * 0.45f;
                    float chipMask = SmoothRange(0.42f, 0.68f, fineChip * (seamHalo * 0.95f + cornerProx * 0.60f + macro * 0.20f));

                    float oilCanning = FbmLow01(u * 2f, v * 2f, seed + 193) - 0.5f;
                    float microPit = TileableNoise(u * 64f, v * 64f, 64, 64, seed + 229);

                    float sootCore = Mathf.Clamp01(macro * 0.46f + medium * 0.26f + radialStreak * 0.72f + hoopStreak * 0.42f + seamHalo * 0.48f + cornerProx * 0.38f);
                    float grimeMix = Mathf.Clamp01(sootCore * grimeStrength);
                    float rustMask = Mathf.Clamp01((radialStreak * 0.85f + hoopStreak * 0.42f + seamHalo * 0.55f + rivetMask * 0.48f) *
                        Mathf.Lerp(0.28f, 1.0f, macro) * rustStrength);

                    // Albedo in sRGB space: sun-bleached chalky off-white base, charcoal soot, burnt-umber rust, bare steel chips.
                    float baseR = Mathf.Clamp01(subPanelTone * (1.0f + subPanelWarm));
                    float baseG = Mathf.Clamp01(subPanelTone * (1.0f + subPanelWarm * 0.3f));
                    float baseB = Mathf.Clamp01(subPanelTone * (1.0f - subPanelWarm * 0.6f));

                    // Cool dark charcoal soot/grime (avoids muddy pitch black crush).
                    float r = Mathf.Lerp(baseR, 0.22f, grimeMix * 0.84f);
                    float g = Mathf.Lerp(baseG, 0.215f, grimeMix * 0.84f);
                    float b = Mathf.Lerp(baseB, 0.22f, grimeMix * 0.82f);

                    // Oxidized rust runoff staining.
                    r = Mathf.Lerp(r, 0.50f, rustMask * 0.76f);
                    g = Mathf.Lerp(g, 0.28f, rustMask * 0.76f);
                    b = Mathf.Lerp(b, 0.15f, rustMask * 0.76f);

                    // Dark fastener bleed and seam groove.
                    float seamDarken = Mathf.Clamp01((seamGroove * 0.82f + rivetMask * 0.40f) * seamStrength);
                    r = Mathf.Lerp(r, 0.12f, seamDarken);
                    g = Mathf.Lerp(g, 0.115f, seamDarken);
                    b = Mathf.Lerp(b, 0.11f, seamDarken);

                    // Chipped bare-metal plate edges.
                    r = Mathf.Lerp(r, 0.45f, chipMask * 0.82f);
                    g = Mathf.Lerp(g, 0.46f, chipMask * 0.82f);
                    b = Mathf.Lerp(b, 0.49f, chipMask * 0.82f);

                    // Subtle micro variation.
                    float microShade = Mathf.Lerp(0.96f, 1.02f, microPit);
                    r = Mathf.Clamp01(r * microShade);
                    g = Mathf.Clamp01(g * microShade);
                    b = Mathf.Clamp01(b * microShade);

                    int idx = y * size + x;
                    albedoPx[idx] = new Color32(ToByte(r), ToByte(g), ToByte(b), 255);

                    // Linear MetallicRoughness map (G=roughness, B=metallic).
                    float cleanRough = Mathf.Lerp(0.60f, 0.70f, microPit);
                    float roughness = Mathf.Lerp(cleanRough, Mathf.Lerp(0.86f, 0.96f, macro), Mathf.Clamp01(grimeMix * 1.1f + rustMask * 0.9f));
                    roughness = Mathf.Lerp(roughness, Mathf.Lerp(0.32f, 0.42f, microPit), chipMask);

                    float metallic = Mathf.Lerp(0.10f, 0.03f, Mathf.Clamp01(grimeMix + rustMask));
                    metallic = Mathf.Lerp(metallic, 0.86f, chipMask);
                    mrPx[idx] = new Color32(255, ToByte(roughness), ToByte(metallic), 255);

                    // Linear Ambient Occlusion map.
                    float ao = Mathf.Clamp01(1.0f - seamGroove * seamStrength * 0.58f - seamHalo * 0.18f - cornerProx * 0.20f - rivetMask * 0.24f - sootCore * 0.14f);
                    byte aoB = ToByte(ao);
                    aoPx[idx] = new Color32(aoB, aoB, aoB, 255);

                    // Height field for crisp panel seams/rivets without hammered orange-peel noise.
                    heights[idx] = oilCanning * 0.045f - seamGroove * seamStrength * 0.85f - rivetMask * seamStrength * 0.40f - chipMask * 0.22f - microPit * 0.015f;
                }
            }

            // Compute wrapped central-difference tangent-space normal matching glTFast Normal.cginc.
            const float slopeScale = 2.0f;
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
