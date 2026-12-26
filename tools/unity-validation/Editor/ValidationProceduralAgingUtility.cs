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

        public static Mesh CreateSpineFlankStencilUvMesh(Mesh source, bool flip180)
        {
            var copy = Object.Instantiate(source);
            copy.name = source.name + (flip180 ? " validation spine flank UV flip180" : " validation spine flank UV");
            if (copy.normals == null || copy.normals.Length != copy.vertexCount)
                copy.RecalculateNormals();
            Vector3[] vertices = copy.vertices;
            var uvs = new Vector2[vertices.Length];
            if (vertices.Length == 0)
            {
                copy.uv = uvs;
                return copy;
            }

            float minZ = float.PositiveInfinity;
            float maxZ = float.NegativeInfinity;
            float minY = float.PositiveInfinity;
            float maxY = float.NegativeInfinity;
            for (int i = 0; i < vertices.Length; i++)
            {
                Vector3 p = vertices[i];
                if (p.z < minZ) minZ = p.z;
                if (p.z > maxZ) maxZ = p.z;
                if (p.y < minY) minY = p.y;
                if (p.y > maxY) maxY = p.y;
            }

            for (int i = 0; i < vertices.Length; i++)
            {
                Vector3 p = vertices[i];
                float u = flip180
                    ? Mathf.InverseLerp(minZ, maxZ, p.z)
                    : 1f - Mathf.InverseLerp(minZ, maxZ, p.z);
                float v = flip180
                    ? 1f - Mathf.InverseLerp(minY, maxY, p.y)
                    : Mathf.InverseLerp(minY, maxY, p.y);
                uvs[i] = new Vector2(u, v);
            }

            copy.uv = uvs;
            copy.RecalculateTangents();
            return copy;
        }

        public static ProceduralWeatheringSet CreateSpineIdBandWeatheringSet(string namePrefix, int seed)
        {
            const int width = 1024;
            const int height = 512;
            var albedo = CreateClampTexture(namePrefix + " albedo", width, height, false);
            var mr = CreateClampTexture(namePrefix + " mr", width, height, true);
            var normal = CreateClampTexture(namePrefix + " normal", width, height, true);
            var occlusion = CreateClampTexture(namePrefix + " ao", width, height, true);

            var albedoPx = new Color32[width * height];
            var mrPx = new Color32[width * height];
            var normalPx = new Color32[width * height];
            var aoPx = new Color32[width * height];
            var heights = new float[width * height];

            for (int y = 0; y < height; y++)
            {
                float v = y / (float)height;
                for (int x = 0; x < width; x++)
                {
                    float u = x / (float)width;

                    // Base: off-white hull trim borders, industrial hazard ochre band, thin dark pinstripes.
                    float r = 0.80f;
                    float g = 0.78f;
                    float b = 0.72f;
                    bool inBand = v >= 0.14f && v <= 0.86f;
                    bool inPin = (v >= 0.14f && v <= 0.165f) || (v >= 0.835f && v <= 0.86f);
                    if (inBand)
                    {
                        r = 0.84f;
                        g = 0.58f;
                        b = 0.16f;
                    }
                    if (inPin)
                    {
                        r = 0.14f;
                        g = 0.13f;
                        b = 0.12f;
                    }

                    // Stenciled black painted hazard warning triangle + GF-731 block lettering.
                    float stencilMask = SampleGf731StencilMask(u, v);
                    if (stencilMask > 0.001f)
                    {
                        r = Mathf.Lerp(r, 0.09f, stencilMask);
                        g = Mathf.Lerp(g, 0.088f, stencilMask);
                        b = Mathf.Lerp(b, 0.085f, stencilMask);
                    }

                    // Panel seams & rivets running across paint and stencil alike.
                    float duSeam = Mathf.Min(Mathf.Abs(u - 0.34f), Mathf.Abs(u - 0.68f));
                    float dvSeam = Mathf.Min(Mathf.Abs(v - 0.14f), Mathf.Abs(v - 0.86f));
                    float seamDist = Mathf.Min(duSeam, dvSeam);
                    float seamGroove = 1f - SmoothRange(0.0014f, 0.0038f, seamDist);
                    float seamHalo = 1f - SmoothRange(0.002f, 0.024f, seamDist);

                    float rivetBandU = 1f - SmoothRange(0.0014f, 0.0032f, Mathf.Abs(duSeam - 0.010f));
                    float rivetDotV = 1f - SmoothRange(0.06f, 0.16f, WrappedDist01(Mathf.Repeat(v * 14f, 1f), 0.5f));
                    float rivetBandV = 1f - SmoothRange(0.0014f, 0.0032f, Mathf.Abs(dvSeam - 0.018f));
                    float rivetDotU = 1f - SmoothRange(0.06f, 0.16f, WrappedDist01(Mathf.Repeat(u * 26f, 1f), 0.5f));
                    float rivetMask = Mathf.Clamp01(Mathf.Max(rivetBandU * rivetDotV, rivetBandV * rivetDotU));

                    // Domain-warped orbital grime streaks, rust runoff & paint chips over band + stencil.
                    float warpU = (Fbm01(u, v, seed + 101) - 0.5f) * 0.08f;
                    float warpV = (Fbm01(u, v, seed + 149) - 0.5f) * 0.08f;
                    float wu = u + warpU;
                    float wv = v + warpV;

                    float macroRaw = FbmLow01(wu, wv, seed) * 0.60f + Fbm01(wu, wv, seed + 13) * 0.40f;
                    float macro = SmoothRange(0.45f, 0.72f, macroRaw);
                    float streakRaw = TileableNoise(wu * 28f, wv * 4f, 28, 4, seed + 31) * 0.65f +
                        TileableNoise(wu * 48f, wv * 8f, 48, 8, seed + 53) * 0.35f;
                    float streak = SmoothRange(0.52f, 0.76f, streakRaw) *
                        Mathf.Clamp01(SmoothRange(0.40f, 0.68f, macroRaw) * 0.80f + seamHalo * 0.60f);

                    float chipNoise = TileableNoise(wu * 36f, wv * 18f, 36, 18, seed + 83) * 0.55f +
                        TileableNoise(wu * 72f, wv * 36f, 72, 36, seed + 97) * 0.45f;
                    float chipMask = SmoothRange(0.50f, 0.74f, chipNoise * (seamHalo * 0.85f + macro * 0.30f + stencilMask * 0.35f));

                    float soot = Mathf.Clamp01((macro * 0.44f + streak * 0.78f + seamHalo * 0.30f) * 0.62f);
                    float rust = Mathf.Clamp01((streak * 0.85f + seamHalo * 0.45f + rivetMask * 0.40f) *
                        Mathf.Lerp(0.30f, 1.0f, macro) * 0.48f);

                    r = Mathf.Lerp(r, 0.22f, soot * 0.78f);
                    g = Mathf.Lerp(g, 0.21f, soot * 0.78f);
                    b = Mathf.Lerp(b, 0.20f, soot * 0.78f);

                    r = Mathf.Lerp(r, 0.48f, rust * 0.68f);
                    g = Mathf.Lerp(g, 0.26f, rust * 0.68f);
                    b = Mathf.Lerp(b, 0.13f, rust * 0.68f);

                    float seamDarken = Mathf.Clamp01(seamGroove * 0.66f + rivetMask * 0.28f);
                    r = Mathf.Lerp(r, 0.14f, seamDarken);
                    g = Mathf.Lerp(g, 0.14f, seamDarken);
                    b = Mathf.Lerp(b, 0.13f, seamDarken);

                    // Chipped bare steel wearing through ochre paint and black stencil.
                    r = Mathf.Lerp(r, 0.48f, chipMask * 0.74f);
                    g = Mathf.Lerp(g, 0.49f, chipMask * 0.74f);
                    b = Mathf.Lerp(b, 0.51f, chipMask * 0.74f);

                    float microPit = TileableNoise(u * 96f, v * 48f, 96, 48, seed + 229);
                    float microShade = Mathf.Lerp(0.96f, 1.02f, microPit);
                    int idx = y * width + x;
                    albedoPx[idx] = new Color32(
                        ToByte(Mathf.Clamp01(r * microShade)),
                        ToByte(Mathf.Clamp01(g * microShade)),
                        ToByte(Mathf.Clamp01(b * microShade)),
                        255);

                    float roughness = Mathf.Lerp(Mathf.Lerp(0.66f, 0.76f, microPit), 0.93f, Mathf.Clamp01(soot + rust));
                    roughness = Mathf.Lerp(roughness, 0.36f, chipMask);
                    float metallic = Mathf.Lerp(0.10f, 0.03f, Mathf.Clamp01(soot + rust + stencilMask * 0.4f));
                    metallic = Mathf.Lerp(metallic, 0.86f, chipMask);
                    mrPx[idx] = new Color32(255, ToByte(roughness), ToByte(metallic), 255);

                    byte aoB = ToByte(Mathf.Clamp01(1f - seamGroove * 0.42f - seamHalo * 0.10f - rivetMask * 0.16f - soot * 0.12f));
                    aoPx[idx] = new Color32(aoB, aoB, aoB, 255);

                    heights[idx] = -seamGroove * 0.58f - rivetMask * 0.28f - chipMask * 0.20f - microPit * 0.012f;
                }
            }

            const float slopeScale = 1.6f;
            for (int y = 0; y < height; y++)
            {
                int ym = Mathf.Max(0, y - 1);
                int yp = Mathf.Min(height - 1, y + 1);
                for (int x = 0; x < width; x++)
                {
                    int xm = Mathf.Max(0, x - 1);
                    int xp = Mathf.Min(width - 1, x + 1);
                    float dhdu = (heights[y * width + xp] - heights[y * width + xm]) * slopeScale;
                    float dhdv = (heights[yp * width + x] - heights[ym * width + x]) * slopeScale;
                    Vector3 n = new Vector3(-dhdu, -dhdv, 1.0f).normalized;
                    normalPx[y * width + x] = new Color32(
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

        // =====================================================================
        // Shared reusable Deep Orbit material classes (EVA fabric, orange band,
        // tactile grip rubber, brushed anodized metal + glTFast PBR binder).
        // =====================================================================

        public static ProceduralWeatheringSet CreateSuitFabricWeatheringSet(
            string namePrefix,
            int seed,
            float grimeStrength = 0.55f,
            bool stitchedYoke = false)
        {
            const int size = 512;
            var albedoPx = new Color32[size * size];
            var mrPx = new Color32[size * size];
            var aoPx = new Color32[size * size];
            var heights = new float[size * size];

            for (int y = 0; y < size; y++)
            {
                float v = y / (float)size;
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;
                    float warpU = (Fbm01(u, v, seed + 41) - 0.5f) * 0.015f;
                    float warpV = (Fbm01(u, v, seed + 89) - 0.5f) * 0.015f;
                    float wu = u + warpU;
                    float wv = v + warpV;

                    // Heavy tightly-woven pressurized canvas twill + periodic ripstop grid threads.
                    const float threadFreq = 96f;
                    float cu = wu * threadFreq;
                    float cv = wv * threadFreq;
                    int cellX = Mathf.FloorToInt(cu);
                    int cellY = Mathf.FloorToInt(cv);
                    bool warpOver = ((cellX + cellY) & 1) == 0;
                    float fu = Mathf.Repeat(cu, 1f) - 0.5f;
                    float fv = Mathf.Repeat(cv, 1f) - 0.5f;
                    float threadWarp = Mathf.Clamp01(1f - fu * fu * 4.4f);
                    float threadWeft = Mathf.Clamp01(1f - fv * fv * 4.4f);
                    float weave = warpOver
                        ? threadWarp * 0.90f + threadWeft * 0.28f
                        : threadWeft * 0.90f + threadWarp * 0.28f;
                    float weaveValley = 1f - Mathf.Clamp01(weave);

                    float ripU = 1f - SmoothRange(0.06f, 0.20f, WrappedDist01(Mathf.Repeat(wu * 8f, 1f), 0.5f));
                    float ripV = 1f - SmoothRange(0.06f, 0.20f, WrappedDist01(Mathf.Repeat(wv * 8f, 1f), 0.5f));
                    float ripstop = Mathf.Max(ripU, ripV);

                    // Domain-warped orbital dust, handling oil, and faint rust smudges in cloth pores.
                    float gWarpU = (Fbm01(u, v, seed + 131) - 0.5f) * 0.14f;
                    float gWarpV = (Fbm01(u, v, seed + 173) - 0.5f) * 0.14f;
                    float macro = SmoothRange(0.38f, 0.78f, FbmLow01(u + gWarpU, v + gWarpV, seed + 7));
                    float med = SmoothRange(0.46f, 0.80f, Fbm01((u + gWarpU) * 2f, (v + gWarpV) * 2f, seed + 29));
                    float streak = SmoothRange(0.54f, 0.84f, TileableNoise((u + gWarpU) * 10f, (v + gWarpV) * 24f, 10, 24, seed + 53));
                    float grime = Mathf.Clamp01((macro * 0.52f + med * 0.34f + streak * 0.28f + weaveValley * 0.26f) * grimeStrength);
                    float dustNoise = TileableNoise(u * 48f, v * 48f, 48, 48, seed + 211);

                    // Warm stone-ivory base tinted down toward muted taupe/charcoal handling grime.
                    float r = 0.84f + ripstop * 0.025f + (dustNoise - 0.5f) * 0.04f;
                    float g = 0.82f + ripstop * 0.022f + (dustNoise - 0.5f) * 0.04f;
                    float b = 0.77f + ripstop * 0.018f + (dustNoise - 0.5f) * 0.038f;

                    r = Mathf.Lerp(r, 0.42f, grime * 0.74f);
                    g = Mathf.Lerp(g, 0.39f, grime * 0.74f);
                    b = Mathf.Lerp(b, 0.34f, grime * 0.74f);

                    float valleyShade = 1f - weaveValley * 0.10f;
                    float seamHeight = 0f;
                    float seamShade = 0f;
                    if (stitchedYoke)
                    {
                        // Millimetres from the wrist. Twin rows straddle the curved
                        // join, with a single return seam down each side of the pad.
                        float across = (u - 0.5f) * 120f;
                        float forward = v * 110f + 25f;
                        float arc = forward - 81f + 0.004f * across * across;
                        float edge = Mathf.Abs(across) - 36f - 0.12f * (forward - 81f);
                        bool sideSeam = Mathf.Abs(edge) < Mathf.Abs(arc);
                        float distance = sideSeam ? edge : arc;
                        float along = sideSeam ? forward : across;
                        float cover = 1f - SmoothRange(38f, 42f, Mathf.Abs(across));
                        cover *= 1f - SmoothRange(99f, 105f, forward);
                        if (!sideSeam) cover *= 1f - SmoothRange(35f, 36f, Mathf.Abs(across));
                        float groove = 1f - SmoothRange(0.12f, 0.95f, Mathf.Abs(distance));
                        float row = Mathf.Abs(distance - (sideSeam ? -1.45f : Mathf.Sign(distance) * 1.45f));
                        float phase = Mathf.Abs(Mathf.Repeat(along / 3.3f, 1f) - 0.5f);
                        float thread = (1f - SmoothRange(0.29f, 0.43f, phase)) *
                            (1f - SmoothRange(0.13f, 0.46f, row));
                        float hole = SmoothRange(0.33f, 0.47f, phase) * (1f - SmoothRange(0.1f, 0.55f, row));
                        seamHeight = cover * (thread * 0.72f - groove * 0.8f - hole * 0.65f);
                        seamShade = cover * (groove * 0.31f + hole * 0.44f +
                            0.16f * (1f - SmoothRange(0.5f, 2.8f, Mathf.Abs(distance))));
                        valleyShade *= 1f - seamShade + thread * cover * 0.2f;
                    }
                    int idx = y * size + x;
                    albedoPx[idx] = new Color32(
                        ToByte(Mathf.Clamp01(r * valleyShade)),
                        ToByte(Mathf.Clamp01(g * valleyShade)),
                        ToByte(Mathf.Clamp01(b * valleyShade)),
                        255);

                    float roughness = Mathf.Clamp01(Mathf.Lerp(0.84f, 0.96f, grime * 0.65f + weaveValley * 0.35f + dustNoise * 0.12f));
                    mrPx[idx] = new Color32(255, ToByte(roughness), 0, 255);

                    byte aoB = ToByte(Mathf.Clamp01(1f - weaveValley * 0.15f - grime * 0.14f - seamShade * 0.5f));
                    aoPx[idx] = new Color32(aoB, aoB, aoB, 255);

                    heights[idx] = seamHeight + weave * 0.28f + ripstop * 0.16f + (dustNoise - 0.5f) * 0.03f;
                }
            }

            return PackRepeatWeatheringSet(namePrefix, size, albedoPx, mrPx, aoPx, heights, 1.8f);
        }

        public static ProceduralWeatheringSet CreateSuitOrangeBandWeatheringSet(
            string namePrefix,
            int seed,
            float wearStrength = 0.50f,
            bool stitched = false)
        {
            const int size = 512;
            var albedoPx = new Color32[size * size];
            var mrPx = new Color32[size * size];
            var aoPx = new Color32[size * size];
            var heights = new float[size * size];

            for (int y = 0; y < size; y++)
            {
                float v = y / (float)size;
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;
                    const float threadFreq = 96f;
                    float cu = u * threadFreq;
                    float cv = v * threadFreq;
                    bool warpOver = ((Mathf.FloorToInt(cu) + Mathf.FloorToInt(cv)) & 1) == 0;
                    float fu = Mathf.Repeat(cu, 1f) - 0.5f;
                    float fv = Mathf.Repeat(cv, 1f) - 0.5f;
                    float threadWarp = Mathf.Clamp01(1f - fu * fu * 4.4f);
                    float threadWeft = Mathf.Clamp01(1f - fv * fv * 4.4f);
                    float weave = warpOver
                        ? threadWarp * 0.90f + threadWeft * 0.28f
                        : threadWeft * 0.90f + threadWarp * 0.28f;
                    float weaveValley = 1f - Mathf.Clamp01(weave);

                    float gWarpU = (Fbm01(u, v, seed + 131) - 0.5f) * 0.14f;
                    float gWarpV = (Fbm01(u, v, seed + 173) - 0.5f) * 0.14f;
                    float macro = SmoothRange(0.36f, 0.78f, FbmLow01(u + gWarpU, v + gWarpV, seed + 11));
                    float chafe = SmoothRange(0.55f, 0.85f, Fbm01((u + gWarpU) * 3f, (v + gWarpV) * 3f, seed + 37));
                    float dust = TileableNoise(u * 40f, v * 40f, 40, 40, seed + 91);
                    float grime = Mathf.Clamp01((macro * 0.55f + weaveValley * 0.25f) * wearStrength);
                    float fade = Mathf.Clamp01(chafe * 0.55f * wearStrength);

                    // Heavy dyed burnt-orange pressurized band fabric with dusty chafe and crease dirt.
                    float r = 0.76f;
                    float g = 0.29f;
                    float b = 0.10f;

                    // Subtle pale fiber chafe / orbital UV fade.
                    r = Mathf.Lerp(r, 0.78f, fade * 0.35f);
                    g = Mathf.Lerp(g, 0.44f, fade * 0.35f);
                    b = Mathf.Lerp(b, 0.26f, fade * 0.35f);

                    // Oil/grime darkening.
                    r = Mathf.Lerp(r, 0.26f, grime * 0.68f);
                    g = Mathf.Lerp(g, 0.12f, grime * 0.68f);
                    b = Mathf.Lerp(b, 0.06f, grime * 0.68f);

                    // Two recessed rows, roughly 4 mm pitch on a 34 cm cuff.
                    float relief = 0f;
                    if (stitched)
                    {
                        float edge = Mathf.Min(v, 1f - v);
                        float distance = Mathf.Abs(edge - 0.105f + (dust - 0.5f) * 0.006f);
                        float channel = 1f - SmoothRange(0.006f, 0.034f, distance);
                        float along = Mathf.Abs(Mathf.Repeat(u * 10f, 1f) - 0.5f);
                        float stitch = (1f - SmoothRange(0.29f, 0.38f, along)) *
                            (1f - SmoothRange(0.004f, 0.011f, distance));
                        float soil = 1f - 0.34f * channel - 0.24f * (1f - SmoothRange(0f, 0.16f, edge));
                        r = Mathf.Lerp(r * soil, 0.85f, stitch);
                        g = Mathf.Lerp(g * soil, 0.66f, stitch);
                        b = Mathf.Lerp(b * soil, 0.43f, stitch);
                        relief = stitch * 0.56f - channel * 0.29f;
                    }
                    float valleyShade = (1f - weaveValley * 0.11f) * Mathf.Lerp(0.96f, 1.03f, dust);
                    int idx = y * size + x;
                    albedoPx[idx] = new Color32(
                        ToByte(Mathf.Clamp01(r * valleyShade)),
                        ToByte(Mathf.Clamp01(g * valleyShade)),
                        ToByte(Mathf.Clamp01(b * valleyShade)),
                        255);

                    float roughness = Mathf.Clamp01(Mathf.Lerp(0.80f, 0.94f, grime * 0.6f + weaveValley * 0.4f));
                    mrPx[idx] = new Color32(255, ToByte(roughness), 0, 255);

                    byte aoB = ToByte(Mathf.Clamp01(1f - weaveValley * 0.16f - grime * 0.15f));
                    aoPx[idx] = new Color32(aoB, aoB, aoB, 255);

                    heights[idx] = relief + weave * 0.30f + (dust - 0.5f) * 0.04f;
                }
            }

            return PackRepeatWeatheringSet(namePrefix, size, albedoPx, mrPx, aoPx, heights, 1.9f);
        }

        public static ProceduralWeatheringSet CreateGripRubberWeatheringSet(
            string namePrefix,
            int seed,
            float scuffStrength = 0.45f)
        {
            const int size = 512;
            var albedoPx = new Color32[size * size];
            var mrPx = new Color32[size * size];
            var aoPx = new Color32[size * size];
            var heights = new float[size * size];

            const int cells = 44;
            for (int y = 0; y < size; y++)
            {
                float v = y / (float)size;
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;

                    // Tileable jittered pebble/stipple molded grip rubber cells.
                    float gx = u * cells;
                    float gy = v * cells;
                    int ix = Mathf.FloorToInt(gx);
                    int iy = Mathf.FloorToInt(gy);
                    float minDist = 10f;
                    float secondDist = 10f;
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            int cx = PositiveModulo(ix + dx, cells);
                            int cy = PositiveModulo(iy + dy, cells);
                            float jx = 0.18f + 0.64f * LatticeHash(cx, cy, seed + 13);
                            float jy = 0.18f + 0.64f * LatticeHash(cx, cy, seed + 29);
                            float px = ix + dx + jx - gx;
                            float py = iy + dy + jy - gy;
                            float d = Mathf.Sqrt(px * px + py * py);
                            if (d < minDist)
                            {
                                secondDist = minDist;
                                minDist = d;
                            }
                            else if (d < secondDist)
                            {
                                secondDist = d;
                            }
                        }
                    }

                    float pebbleCrown = 1f - SmoothRange(0.14f, 0.48f, minDist);
                    float edgeCrevice = 1f - SmoothRange(0.02f, 0.14f, secondDist - minDist);

                    float micro = TileableNoise(u * 96f, v * 96f, 96, 96, seed + 67);
                    float macroWear = SmoothRange(0.42f, 0.80f, FbmLow01(u, v, seed + 109));
                    float scuff = SmoothRange(0.54f, 0.84f, Fbm01(u * 2f, v * 2f, seed + 151)) * macroWear * scuffStrength;

                    // Deep matte charcoal rubber with subtle dusty-gray handling scuffs on pebble crowns.
                    float r = 0.140f;
                    float g = 0.155f;
                    float b = 0.175f;

                    // Abraded patches cross cell boundaries, with stronger wear on raised grains.
                    float crownHighlight = Mathf.Clamp01((0.5f + pebbleCrown) * scuff +
                        0.42f * macroWear * scuffStrength);
                    r = Mathf.Lerp(r, 0.28f, crownHighlight * 0.72f);
                    g = Mathf.Lerp(g, 0.30f, crownHighlight * 0.72f);
                    b = Mathf.Lerp(b, 0.32f, crownHighlight * 0.72f);

                    float creviceDark = 1f - edgeCrevice * 0.32f;
                    float microVar = Mathf.Lerp(0.92f, 1.06f, micro);
                    int idx = y * size + x;
                    albedoPx[idx] = new Color32(
                        ToByte(Mathf.Clamp01(r * creviceDark * microVar)),
                        ToByte(Mathf.Clamp01(g * creviceDark * microVar)),
                        ToByte(Mathf.Clamp01(b * creviceDark * microVar)),
                        255);

                    // Worn pebble tops become slightly smoother (0.62) while crevices stay dusty matte (0.86).
                    float roughness = Mathf.Clamp01(Mathf.Lerp(0.86f, 0.62f, Mathf.Clamp01(pebbleCrown * 0.45f + crownHighlight * 0.62f)));
                    mrPx[idx] = new Color32(255, ToByte(roughness), ToByte(0.02f), 255);

                    byte aoB = ToByte(Mathf.Clamp01(1f - edgeCrevice * 0.38f));
                    aoPx[idx] = new Color32(aoB, aoB, aoB, 255);

                    heights[idx] = pebbleCrown * 0.65f - edgeCrevice * 0.25f + (micro - 0.5f) * 0.06f;
                }
            }

            return PackRepeatWeatheringSet(namePrefix, size, albedoPx, mrPx, aoPx, heights, 3.2f);
        }

        public static ProceduralWeatheringSet CreateAnodizedMetalWeatheringSet(
            string namePrefix,
            int seed,
            Color baseTint,
            float chipStrength = 0.55f)
        {
            const int size = 512;
            var albedoPx = new Color32[size * size];
            var mrPx = new Color32[size * size];
            var aoPx = new Color32[size * size];
            var heights = new float[size * size];

            for (int y = 0; y < size; y++)
            {
                float v = y / (float)size;
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;

                    // Fine directional brushed machining grain.
                    float brushFine = TileableNoise(u * 12f, v * 160f, 12, 160, seed + 17);
                    float brushBroad = TileableNoise(u * 6f, v * 56f, 6, 56, seed + 31);
                    float brush = (brushFine * 0.65f + brushBroad * 0.35f) - 0.5f;

                    float warpU = (Fbm01(u, v, seed + 71) - 0.5f) * 0.12f;
                    float warpV = (Fbm01(u, v, seed + 113) - 0.5f) * 0.12f;
                    float macro = FbmLow01(u + warpU, v + warpV, seed + 3);
                    float scratchA = SmoothRange(0.84f, 0.96f, TileableNoise((u + warpU) * 64f, (v + warpV) * 8f, 64, 8, seed + 149));
                    float scratchB = SmoothRange(0.88f, 0.98f, TileableNoise((u + warpU) * 14f, (v + warpV) * 56f, 14, 56, seed + 193));
                    float wearNoise = TileableNoise((u + warpU) * 28f, (v + warpV) * 28f, 28, 28, seed + 227) * 0.58f +
                        TileableNoise((u + warpU) * 64f, (v + warpV) * 64f, 64, 64, seed + 263) * 0.42f;
                    float chipMask = Mathf.Clamp01(Mathf.Max(
                        SmoothRange(0.68f, 0.86f, wearNoise * SmoothRange(0.32f, 0.72f, macro)) * chipStrength,
                        Mathf.Max(scratchA, scratchB * 0.7f) * 0.85f * chipStrength));
                    float grime = SmoothRange(0.50f, 0.84f, macro) * 0.38f;

                    float brushShade = 1f + brush * 0.16f;
                    float r = Mathf.Clamp01(baseTint.r * brushShade);
                    float g = Mathf.Clamp01(baseTint.g * brushShade);
                    float b = Mathf.Clamp01(baseTint.b * brushShade);

                    // Dark grime inside micro-scratches / recessed anodized pores.
                    r = Mathf.Lerp(r, r * 0.42f, grime);
                    g = Mathf.Lerp(g, g * 0.44f, grime);
                    b = Mathf.Lerp(b, b * 0.46f, grime);

                    // Bright bare-silver aluminum chipped/abraded wear streaks.
                    r = Mathf.Lerp(r, 0.74f, chipMask * 0.86f);
                    g = Mathf.Lerp(g, 0.76f, chipMask * 0.86f);
                    b = Mathf.Lerp(b, 0.80f, chipMask * 0.86f);

                    int idx = y * size + x;
                    albedoPx[idx] = new Color32(ToByte(r), ToByte(g), ToByte(b), 255);

                    float anodizedRough = Mathf.Clamp01(0.36f + grime * 0.28f + brush * 0.08f);
                    float roughness = Mathf.Lerp(anodizedRough, 0.24f, chipMask);
                    float metallic = Mathf.Lerp(0.74f, 0.94f, chipMask);
                    mrPx[idx] = new Color32(255, ToByte(roughness), ToByte(metallic), 255);

                    byte aoB = ToByte(Mathf.Clamp01(1f - grime * 0.22f - chipMask * 0.08f));
                    aoPx[idx] = new Color32(aoB, aoB, aoB, 255);

                    heights[idx] = brush * 0.08f - chipMask * 0.12f;
                }
            }

            return PackRepeatWeatheringSet(namePrefix, size, albedoPx, mrPx, aoPx, heights, 1.0f);
        }

        public static void ApplyWeatheringSetToGltfMaterial(
            Material material,
            ProceduralWeatheringSet set,
            Color baseTint,
            Vector2 tiling,
            float metallicFactor,
            float roughnessFactor,
            float normalScale,
            float occlusionStrength)
        {
            if (material == null || set == null)
                return;

            if (material.HasProperty("baseColorTexture"))
            {
                material.SetTexture("baseColorTexture", set.Albedo);
                material.SetTextureScale("baseColorTexture", tiling);
            }
            if (material.HasProperty("baseColorTexture_ST"))
                material.SetVector("baseColorTexture_ST", new Vector4(tiling.x, tiling.y, 0f, 0f));

            if (material.HasProperty("baseColorFactor"))
                material.SetColor("baseColorFactor", baseTint);

            if (material.HasProperty("metallicRoughnessTexture"))
            {
                material.SetTexture("metallicRoughnessTexture", set.MetallicRoughness);
                material.SetTextureScale("metallicRoughnessTexture", tiling);
            }
            if (material.HasProperty("metallicRoughnessTexture_ST"))
                material.SetVector("metallicRoughnessTexture_ST", new Vector4(tiling.x, tiling.y, 0f, 0f));

            if (material.HasProperty("metallicFactor"))
                material.SetFloat("metallicFactor", metallicFactor);
            if (material.HasProperty("roughnessFactor"))
                material.SetFloat("roughnessFactor", roughnessFactor);

            if (material.HasProperty("normalTexture"))
            {
                material.SetTexture("normalTexture", set.Normal);
                material.SetTextureScale("normalTexture", tiling);
            }
            if (material.HasProperty("normalTexture_ST"))
                material.SetVector("normalTexture_ST", new Vector4(tiling.x, tiling.y, 0f, 0f));
            if (material.HasProperty("normalTexture_Scale"))
                material.SetFloat("normalTexture_Scale", normalScale);
            if (material.HasProperty("normalScale"))
                material.SetFloat("normalScale", normalScale);

            if (material.HasProperty("occlusionTexture"))
            {
                material.SetTexture("occlusionTexture", set.Occlusion);
                material.SetTextureScale("occlusionTexture", tiling);
                material.EnableKeyword("_OCCLUSION");
            }
            if (material.HasProperty("occlusionTexture_ST"))
                material.SetVector("occlusionTexture_ST", new Vector4(tiling.x, tiling.y, 0f, 0f));
            if (material.HasProperty("occlusionTexture_Strength"))
                material.SetFloat("occlusionTexture_Strength", occlusionStrength);

            material.EnableKeyword("_TEXTURE_TRANSFORM");
        }

        private static ProceduralWeatheringSet PackRepeatWeatheringSet(
            string namePrefix,
            int size,
            Color32[] albedoPx,
            Color32[] mrPx,
            Color32[] aoPx,
            float[] heights,
            float slopeScale)
        {
            var albedo = CreateRepeatTexture(namePrefix + " albedo", size, false);
            var mr = CreateRepeatTexture(namePrefix + " mr", size, true);
            var normal = CreateRepeatTexture(namePrefix + " normal", size, true);
            var occlusion = CreateRepeatTexture(namePrefix + " ao", size, true);
            var normalPx = new Color32[size * size];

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

        private static Texture2D CreateClampTexture(string name, int width, int height, bool linear)
        {
            return new Texture2D(width, height, TextureFormat.RGBA32, true, linear)
            {
                name = name,
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
                anisoLevel = 8
            };
        }

        private static float SampleGf731StencilMask(float u, float v)
        {
            float m = 0f;

            // Left hazard warning triangle outline + exclamation mark (u in [0.10, 0.23], v in [0.27, 0.73]).
            float triCx = 0.165f;
            float triBot = 0.27f;
            float triTop = 0.73f;
            float triHalfW = 0.065f;
            float dEdge = Mathf.Min(
                SegmentDist(u, v, triCx - triHalfW, triBot, triCx + triHalfW, triBot, 2.0f),
                Mathf.Min(
                    SegmentDist(u, v, triCx - triHalfW, triBot, triCx, triTop, 2.0f),
                    SegmentDist(u, v, triCx + triHalfW, triBot, triCx, triTop, 2.0f)));
            m = Mathf.Max(m, 1f - SmoothRange(0.011f, 0.015f, dEdge));
            // Exclamation stem and dot inside triangle.
            if (RectHit(u, v, triCx - 0.008f, triCx + 0.008f, 0.43f, 0.59f)) m = 1f;
            if (RectHit(u, v, triCx - 0.009f, triCx + 0.009f, 0.32f, 0.38f)) m = 1f;

            // Industrial block-stencil "GF-731" across u in [0.28, 0.86], v in [0.28, 0.72].
            const float vy0 = 0.28f;
            const float vy1 = 0.72f;
            const float vmid = 0.50f;
            const float su = 0.017f;
            const float sv = 0.062f;

            // 'G' : [0.28, 0.375]
            m = Mathf.Max(m, StencilG(u, v, 0.28f, 0.375f, vy0, vy1, vmid, su, sv));
            // 'F' : [0.40, 0.485]
            m = Mathf.Max(m, StencilF(u, v, 0.40f, 0.485f, vy0, vy1, vmid, su, sv));
            // '-' : [0.505, 0.555]
            if (RectHit(u, v, 0.505f, 0.555f, vmid - sv * 0.55f, vmid + sv * 0.55f)) m = 1f;
            // '7' : [0.575, 0.665]
            m = Mathf.Max(m, Stencil7(u, v, 0.575f, 0.665f, vy0, vy1, su, sv));
            // '3' : [0.69, 0.78]
            m = Mathf.Max(m, Stencil3(u, v, 0.69f, 0.78f, vy0, vy1, vmid, su, sv));
            // '1' : [0.805, 0.86]
            m = Mathf.Max(m, Stencil1(u, v, 0.805f, 0.86f, vy0, vy1, su, sv));

            // Small right-edge service bar accents [0.885, 0.935].
            if (RectHit(u, v, 0.885f, 0.935f, 0.61f, 0.66f)) m = 1f;
            if (RectHit(u, v, 0.885f, 0.920f, 0.51f, 0.56f)) m = 1f;
            if (RectHit(u, v, 0.885f, 0.935f, 0.33f, 0.43f)) m = 1f;

            return Mathf.Clamp01(m);
        }

        private static bool RectHit(float u, float v, float u0, float u1, float v0, float v1)
        {
            return u >= u0 && u <= u1 && v >= v0 && v <= v1;
        }

        private static float SegmentDist(float u, float v, float ax, float ay, float bx, float by, float xAspect)
        {
            float px = u * xAspect;
            float py = v;
            float x0 = ax * xAspect;
            float y0 = ay;
            float x1 = bx * xAspect;
            float y1 = by;
            float vx = x1 - x0;
            float vy = y1 - y0;
            float lenSq = Mathf.Max(vx * vx + vy * vy, 1e-6f);
            float t = Mathf.Clamp01(((px - x0) * vx + (py - y0) * vy) / lenSq);
            float dx = px - (x0 + vx * t);
            float dy = py - (y0 + vy * t);
            return Mathf.Sqrt(dx * dx + dy * dy);
        }

        private static float StencilG(float u, float v, float x0, float x1, float y0, float y1, float ym, float su, float sv)
        {
            if (RectHit(u, v, x0, x0 + su, y0, y1)) return 1f;
            if (RectHit(u, v, x0, x1, y1 - sv, y1)) return 1f;
            if (RectHit(u, v, x0, x1, y0, y0 + sv)) return 1f;
            if (RectHit(u, v, x1 - su, x1, y0, ym + sv * 0.2f)) return 1f;
            if (RectHit(u, v, (x0 + x1) * 0.48f, x1, ym - sv * 0.4f, ym + sv * 0.5f)) return 1f;
            return 0f;
        }

        private static float StencilF(float u, float v, float x0, float x1, float y0, float y1, float ym, float su, float sv)
        {
            if (RectHit(u, v, x0, x0 + su, y0, y1)) return 1f;
            if (RectHit(u, v, x0, x1, y1 - sv, y1)) return 1f;
            if (RectHit(u, v, x0, x1 - su * 0.6f, ym - sv * 0.5f, ym + sv * 0.5f)) return 1f;
            return 0f;
        }

        private static float Stencil7(float u, float v, float x0, float x1, float y0, float y1, float su, float sv)
        {
            if (RectHit(u, v, x0, x1, y1 - sv, y1)) return 1f;
            float d = SegmentDist(u, v, x0 + su * 1.1f, y0 + sv * 0.2f, x1 - su * 0.5f, y1 - sv * 0.4f, 2.0f);
            return 1f - SmoothRange(0.015f, 0.019f, d);
        }

        private static float Stencil3(float u, float v, float x0, float x1, float y0, float y1, float ym, float su, float sv)
        {
            if (RectHit(u, v, x0, x1, y1 - sv, y1)) return 1f;
            if (RectHit(u, v, x0 + su * 0.6f, x1, ym - sv * 0.5f, ym + sv * 0.5f)) return 1f;
            if (RectHit(u, v, x0, x1, y0, y0 + sv)) return 1f;
            if (RectHit(u, v, x1 - su, x1, y0, y1)) return 1f;
            return 0f;
        }

        private static float Stencil1(float u, float v, float x0, float x1, float y0, float y1, float su, float sv)
        {
            float cx = (x0 + x1) * 0.52f;
            if (RectHit(u, v, cx - su * 0.52f, cx + su * 0.52f, y0, y1)) return 1f;
            if (RectHit(u, v, x0, cx, y1 - sv * 1.3f, y1 - sv * 0.25f)) return 1f;
            if (RectHit(u, v, x0, x1, y0, y0 + sv * 0.85f)) return 1f;
            return 0f;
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

                    Color oceanDeep = new Color(0.012f, 0.095f, 0.340f, 1f);
                    Color oceanMid = new Color(0.030f, 0.250f, 0.560f, 1f);
                    Color shoalCyan = new Color(0.050f, 0.540f, 0.720f, 1f);
                    Color landGreen = new Color(0.140f, 0.230f, 0.170f, 1f);
                    Color landArid = new Color(0.360f, 0.320f, 0.230f, 1f);

                    Color surface = Color.Lerp(oceanDeep, oceanMid, SmoothRange(0.26f, 0.72f, oceanVar));
                    float shoalMask = SmoothRange(0.51f, 0.66f, continentNoise) * (1f - SmoothRange(0.66f, 0.74f, continentNoise));
                    surface = Color.Lerp(surface, shoalCyan, shoalMask * 0.92f);

                    float landMask = SmoothRange(0.66f, 0.71f, continentNoise);
                    float aridMix = SmoothRange(0.38f, 0.72f, Fbm01(u * 2f + warpU * 0.2f, v * 2f + warpV * 0.2f, 5209));
                    Color landColor = Color.Lerp(landGreen, landArid, aridMix);
                    surface = Color.Lerp(surface, landColor, landMask * 0.90f);
                    surface *= latitudeShade;

                    // Multi-octave billowed broken cumulus & swirling cyclone cloud bands.
                    float ridge32 = 1f - Mathf.Abs(2f * TileableNoise(cu * 32f + warpU * 3f, cv * 32f + warpV * 3f, 32, 32, 8114) - 1f);
                    float ridge64 = 1f - Mathf.Abs(2f * TileableNoise(cu * 64f, cv * 64f, 64, 64, 8115) - 1f);
                    float puff128 = 1f - Mathf.Abs(2f * TileableNoise(cu * 128f, cv * 128f, 128, 128, 8116) - 1f);
                    float puff256 = TileableNoise(cu * 256f, cv * 256f, 256, 256, 8117);

                    float cloudBase =
                        TileableNoise(cu * 4f, cv * 4f, 4, 4, 8111) * 0.16f +
                        TileableNoise(cu * 8f, cv * 8f, 8, 8, 8112) * 0.18f +
                        TileableNoise(cu * 16f, cv * 16f, 16, 16, 8113) * 0.20f +
                        ridge32 * 0.18f +
                        ridge64 * 0.14f +
                        puff128 * 0.09f +
                        puff256 * 0.05f;
                    float cloudBand = TileableNoise(cu * 5f, cv * 10f, 5, 10, 8827);
                    float cloudBillow = TileableNoise(cu * 40f + warpU * 4f, cv * 80f + warpV * 4f, 40, 80, 9101);
                    float cloudWisp = TileableNoise(cu * 128f, cv * 192f, 128, 192, 9287);

                    float cloudDensity = cloudBase * 0.80f + cloudBand * 0.20f + spiralBoost * 0.80f;
                    float cloudMask = SmoothRange(0.565f, 0.725f, cloudDensity);
                    float breakup = (cloudBillow - 0.5f) * 0.48f + (cloudWisp - 0.5f) * 0.34f;
                    cloudMask = Mathf.Clamp01(cloudMask + breakup * SmoothRange(0.04f, 0.58f, cloudMask));
                    cloudMask = SmoothRange(0.22f, 0.72f, cloudMask);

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
