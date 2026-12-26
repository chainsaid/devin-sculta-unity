using UnityEngine;
using static DeepOrbitValidation.ValidationMapMath;

namespace DeepOrbitValidation
{
    internal static class EvaSuitMaps
    {
        public sealed class ProceduralWeatheringSet
        {
            public Texture2D Albedo;
            public Texture2D MetallicRoughness;
            public Texture2D Normal;
            public Texture2D Occlusion;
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
    }
}
