using UnityEngine;
using static DeepOrbitValidation.ValidationMapMath;
using static DeepOrbitValidation.ValidationSurface;

namespace DeepOrbitValidation
{
    internal sealed class SurfaceMaterialSet
    {
        internal Texture2D Albedo;
        internal Texture2D Normal;
        internal Texture2D MetallicSmooth;
        internal float UvScale;
        internal float BumpScale;
        internal float DefaultMetallic;
        internal float DefaultSmoothness;
    }

    /// <summary>
    /// Shared procedural PBR surface generators extracted verbatim from Scenes 03, 04, and 06.
    /// Does not modify ValidationMapMath.cs (shipped in the pinned EVA hand kit).
    /// </summary>
    internal static class ValidationMaterials
    {
        // =========================================================================
        // Scene 03 material-class sets (xInAlpha normal packing)
        // =========================================================================

        /// <summary>
        /// Broad soft-stitched quilted insulation blanket with diagonal fabric tension folds
        /// and a prominent dark coffee/rust water-stain splash and drip streaks.
        /// </summary>
        internal static SurfaceMaterialSet BuildBroadQuiltedPadSet(int size)
        {
            var alb = new Texture2D(size, size, TextureFormat.RGBA32, true, false) { wrapMode = TextureWrapMode.Repeat };
            var nrm = new Texture2D(size, size, TextureFormat.RGBA32, true, true) { wrapMode = TextureWrapMode.Repeat };
            var ms = new Texture2D(size, size, TextureFormat.RGBA32, true, true) { wrapMode = TextureWrapMode.Repeat };

            var ap = new Color[size * size];
            var mp = new Color[size * size];
            float[] hmap = new float[size * size];

            for (int y = 0; y < size; y++)
            {
                float v = y / (float)size;
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;
                    float gx = Mathf.Abs(Mathf.Sin(u * Mathf.PI * 2f));
                    float gy = Mathf.Abs(Mathf.Sin(v * Mathf.PI * 2f));
                    float pillow = Mathf.Pow(gx * gy, 0.34f);
                    float diagFold = Fbm2(u * 4.5f + v * 3.0f, v * 9.0f - u * 2.0f, 14) * 0.34f;
                    float fineCrease = Fbm2(u * 16f, v * 16f, 22) * 0.12f;
                    hmap[y * size + x] = pillow * 0.34f + diagFold + fineCrease;

                    float warp = (Fbm2(u * 5f, v * 5f, 81) - 0.5f) * 0.16f;
                    float bigDist = Vector2.Distance(new Vector2((u + warp) * 1.15f, v + warp * 0.7f), new Vector2(0.56f, 0.48f));
                    float bigBlob = 1f - SmoothRange(0.14f, 0.34f, bigDist);
                    float tideLine = SmoothRange(0.24f, 0.29f, bigDist) * (1f - SmoothRange(0.29f, 0.35f, bigDist));
                    float drip = SmoothRange(0.60f, 0.86f, Fbm2(u * 16f, v * 2.4f, 89)) * SmoothRange(0.08f, 0.58f, 1f - v);
                    float seamDirt = 1f - SmoothRange(0.0f, 0.20f, gx * gy);

                    Color baseC = Color.Lerp(new Color(0.82f, 0.79f, 0.72f), new Color(0.43f, 0.38f, 0.30f), Mathf.Clamp01(seamDirt * 0.42f + diagFold * 0.74f));
                    float stainAmt = Mathf.Clamp01(bigBlob * 0.68f + tideLine * 0.40f + drip * 0.42f);
                    baseC = Color.Lerp(baseC, new Color(0.38f, 0.22f, 0.11f), stainAmt);
                    baseC *= 0.93f + 0.08f * pillow;
                    ap[y * size + x] = baseC;
                    mp[y * size + x] = new Color(0f, 0f, 0f, Mathf.Lerp(0.12f, 0.26f, stainAmt));
                }
            }
            BakeNormalMap(nrm, hmap, 4.4f, xInAlpha: true);
            alb.SetPixels(ap); alb.Apply(true, false);
            ms.SetPixels(mp); ms.Apply(true, false);
            return new SurfaceMaterialSet { Albedo = alb, Normal = nrm, MetallicSmooth = ms, UvScale = 0.82f, BumpScale = 1.15f, DefaultMetallic = 0.0f, DefaultSmoothness = 0.15f };
        }

        internal static SurfaceMaterialSet BuildScratchedSteelSet(int size, bool isFloor)
        {
            var alb = new Texture2D(size, size, TextureFormat.RGBA32, true, false) { wrapMode = TextureWrapMode.Repeat };
            var nrm = new Texture2D(size, size, TextureFormat.RGBA32, true, true) { wrapMode = TextureWrapMode.Repeat };
            var ms = new Texture2D(size, size, TextureFormat.RGBA32, true, true) { wrapMode = TextureWrapMode.Repeat };

            var ap = new Color[size * size];
            var mp = new Color[size * size];
            float[] hmap = new float[size * size];

            for (int y = 0; y < size; y++)
            {
                float v = y / (float)size;
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;
                    float grime = Fbm2(u * 5f, v * 5f, isFloor ? 21 : 41);
                    float streak = Fbm2(u * 42f, v * 3.5f, isFloor ? 23 : 43);
                    float scratch = SmoothRange(isFloor ? 0.58f : 0.72f, 0.90f, streak);
                    hmap[y * size + x] = grime * 0.40f - scratch * 0.34f;

                    float baseV = isFloor ? Mathf.Lerp(0.56f, 0.86f, grime) : Mathf.Lerp(0.54f, 0.76f, grime);
                    Color c = new Color(baseV * 0.98f, baseV, baseV * 1.03f, 1f);
                    c = Color.Lerp(c, new Color(0.98f, 0.98f, 0.96f), scratch * (isFloor ? 0.82f : 0.52f));
                    float rust = SmoothRange(0.62f, 0.86f, grime) * (isFloor ? 0.30f : 0.18f);
                    c = Color.Lerp(c, new Color(0.42f, 0.26f, 0.15f), rust);
                    ap[y * size + x] = c;

                    float metal = isFloor ? 0.14f : 0.55f;
                    float smooth = isFloor ? Mathf.Lerp(0.10f, 0.24f, scratch * 0.55f + (1f - grime) * 0.45f)
                                           : Mathf.Lerp(0.24f, 0.42f, scratch * 0.6f + (1f - grime) * 0.4f);
                    mp[y * size + x] = new Color(metal, 0f, 0f, smooth);
                }
            }
            BakeNormalMap(nrm, hmap, 1.5f, xInAlpha: true);
            alb.SetPixels(ap); alb.Apply(true, false);
            ms.SetPixels(mp); ms.Apply(true, false);
            return new SurfaceMaterialSet { Albedo = alb, Normal = nrm, MetallicSmooth = ms, UvScale = isFloor ? 1.35f : 1.8f, BumpScale = 0.65f, DefaultMetallic = isFloor ? 0.24f : 0.58f, DefaultSmoothness = isFloor ? 0.24f : 0.28f };
        }

        internal static SurfaceMaterialSet BuildWornEnamelSet(int size, bool chippedLocker)
        {
            var alb = new Texture2D(size, size, TextureFormat.RGBA32, true, false) { wrapMode = TextureWrapMode.Repeat };
            var nrm = new Texture2D(size, size, TextureFormat.RGBA32, true, true) { wrapMode = TextureWrapMode.Repeat };
            var ms = new Texture2D(size, size, TextureFormat.RGBA32, true, true) { wrapMode = TextureWrapMode.Repeat };

            var ap = new Color[size * size];
            var mp = new Color[size * size];
            float[] hmap = new float[size * size];

            for (int y = 0; y < size; y++)
            {
                float v = y / (float)size;
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;
                    float blotch = Fbm2(u * 4.5f, v * 4.5f, chippedLocker ? 63 : 61);
                    float drip = Fbm2(u * 20f, v * 2.5f, 67);
                    float chip = SmoothRange(chippedLocker ? 0.70f : 0.78f, chippedLocker ? 0.86f : 0.91f, Fbm2(u * 18f, v * 18f, 71));
                    hmap[y * size + x] = blotch * 0.25f - chip * 0.52f;

                    Color paintHi = chippedLocker ? new Color(0.84f, 0.86f, 0.86f) : new Color(0.88f, 0.87f, 0.84f);
                    Color dirtCol = chippedLocker ? new Color(0.50f, 0.49f, 0.46f) : new Color(0.62f, 0.57f, 0.50f);
                    Color c = Color.Lerp(paintHi, dirtCol, Mathf.Clamp01(blotch * 0.88f + drip * 0.48f));
                    c = Color.Lerp(c, new Color(0.34f, 0.32f, 0.30f), chip * (chippedLocker ? 0.48f : 0.40f));
                    ap[y * size + x] = c;
                    mp[y * size + x] = new Color(Mathf.Lerp(0.18f, 0.76f, chip), 0f, 0f, Mathf.Lerp(0.36f, 0.18f, blotch));
                }
            }
            BakeNormalMap(nrm, hmap, 1.35f, xInAlpha: true);
            alb.SetPixels(ap); alb.Apply(true, false);
            ms.SetPixels(mp); ms.Apply(true, false);
            return new SurfaceMaterialSet { Albedo = alb, Normal = nrm, MetallicSmooth = ms, UvScale = chippedLocker ? 1.55f : 1.25f, BumpScale = 0.58f, DefaultMetallic = chippedLocker ? 0.34f : 0.22f, DefaultSmoothness = 0.28f };
        }

        internal static SurfaceMaterialSet BuildPaintedMetalSet(int size, float metal, float smooth)
        {
            var alb = new Texture2D(size, size, TextureFormat.RGBA32, true, false) { wrapMode = TextureWrapMode.Repeat };
            var nrm = new Texture2D(size, size, TextureFormat.RGBA32, true, true) { wrapMode = TextureWrapMode.Repeat };
            var ms = new Texture2D(16, 16, TextureFormat.RGBA32, false, true);
            var ap = new Color[size * size];
            float[] h = new float[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float n = Fbm2(x / (float)size * 8f, y / (float)size * 8f, 131);
                    float chip = SmoothRange(0.75f, 0.90f, Fbm2(x / (float)size * 22f, y / (float)size * 22f, 137));
                    h[y * size + x] = n * 0.15f - chip * 0.4f;
                    float v = Mathf.Lerp(0.95f, 0.62f, n * 0.45f + chip * 0.55f);
                    ap[y * size + x] = new Color(v, v, v, 1f);
                }
            BakeNormalMap(nrm, h, 0.9f, xInAlpha: true);
            alb.SetPixels(ap); alb.Apply(true, false);
            var mp = new Color[256];
            for (int i = 0; i < 256; i++) mp[i] = new Color(metal, 0f, 0f, smooth);
            ms.SetPixels(mp); ms.Apply(false, false);
            return new SurfaceMaterialSet { Albedo = alb, Normal = nrm, MetallicSmooth = ms, UvScale = 2.0f, BumpScale = 0.25f, DefaultMetallic = metal, DefaultSmoothness = smooth };
        }

        internal static SurfaceMaterialSet BuildFineCanvasSet(int size, float grimeAmp, float smooth, float bump)
        {
            var alb = CreateSubtleFabricAlbedo("canvas_alb", Color.white, grimeAmp);
            var nrm = CreateFineFabricNormal("canvas_nrm");
            var ms = new Texture2D(16, 16, TextureFormat.RGBA32, false, true);
            var mp = new Color[256];
            for (int i = 0; i < 256; i++) mp[i] = new Color(0f, 0f, 0f, smooth);
            ms.SetPixels(mp); ms.Apply(false, false);
            return new SurfaceMaterialSet { Albedo = alb, Normal = nrm, MetallicSmooth = ms, UvScale = 2.2f, BumpScale = bump, DefaultMetallic = 0f, DefaultSmoothness = smooth };
        }

        internal static SurfaceMaterialSet BuildNoiseSet(int size, float amp, float metal, float smooth, float uvScale, float bump)
        {
            var alb = new Texture2D(size, size, TextureFormat.RGBA32, true, false) { wrapMode = TextureWrapMode.Repeat };
            var nrm = new Texture2D(size, size, TextureFormat.RGBA32, true, true) { wrapMode = TextureWrapMode.Repeat };
            var ms = new Texture2D(16, 16, TextureFormat.RGBA32, false, true);
            var ap = new Color[size * size];
            float[] h = new float[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float n = Fbm2(x / (float)size * 8f, y / (float)size * 8f, 97);
                    h[y * size + x] = n;
                    float v = 1f - amp * n;
                    ap[y * size + x] = new Color(v, v, v, 1f);
                }
            BakeNormalMap(nrm, h, 1.0f, xInAlpha: true);
            alb.SetPixels(ap); alb.Apply(true, false);
            var mp = new Color[256];
            for (int i = 0; i < 256; i++) mp[i] = new Color(metal, 0f, 0f, smooth);
            ms.SetPixels(mp); ms.Apply(false, false);
            return new SurfaceMaterialSet { Albedo = alb, Normal = nrm, MetallicSmooth = ms, UvScale = uvScale, BumpScale = bump, DefaultMetallic = metal, DefaultSmoothness = smooth };
        }

        internal static Texture2D CreateSubtleFabricAlbedo(string name, Color tint, float contrast)
        {
            const int s = 256;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, true, false) { name = name, wrapMode = TextureWrapMode.Repeat };
            var px = new Color[s * s];
            for (int y = 0; y < s; y++)
            {
                float v = y / (float)s;
                for (int x = 0; x < s; x++)
                {
                    float u = x / (float)s;
                    float micro = ((x + y) % 2 == 0 ? 0.024f : -0.024f);
                    float grime = Fbm2(u * 5.5f, v * 5.5f, 113);
                    float crease = Fbm2(u * 2.5f, v * 9.0f, 127) * 0.35f;
                    float mod = Mathf.Clamp01(1f - contrast * (grime * 0.65f + crease) + micro);
                    px[y * s + x] = new Color(tint.r * mod, tint.g * mod, tint.b * mod, 1f);
                }
            }
            tex.SetPixels(px);
            tex.Apply(true, false);
            return tex;
        }

        internal static Texture2D CreateFineFabricNormal(string name)
        {
            const int s = 256;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, true, true) { name = name, wrapMode = TextureWrapMode.Repeat };
            var h = new float[s * s];
            for (int y = 0; y < s; y++)
                for (int x = 0; x < s; x++)
                    h[y * s + x] = Fbm2(x / (float)s * 12f, y / (float)s * 12f, 151) * 0.35f
                                 + (((x % 4 < 2) ^ (y % 4 < 2)) ? 0.06f : -0.06f);
            BakeNormalMap(tex, h, 1.0f, xInAlpha: true);
            return tex;
        }

        internal static float Fbm2(float x, float y, int seed)
        {
            return ValueNoise(x, y, seed) * 0.52f
                 + ValueNoise(x * 2.02f, y * 2.02f, seed + 7) * 0.28f
                 + ValueNoise(x * 4.05f, y * 4.05f, seed + 13) * 0.14f
                 + ValueNoise(x * 8.10f, y * 8.10f, seed + 19) * 0.06f;
        }

        internal static float ValueNoise(float x, float y, int seed)
        {
            int ix = Mathf.FloorToInt(x);
            int iy = Mathf.FloorToInt(y);
            float fx = x - ix;
            float fy = y - iy;
            fx = fx * fx * (3f - 2f * fx);
            fy = fy * fy * (3f - 2f * fy);
            float a = LatticeHash(ix, iy, seed);
            float b = LatticeHash(ix + 1, iy, seed);
            float c = LatticeHash(ix, iy + 1, seed);
            float d = LatticeHash(ix + 1, iy + 1, seed);
            return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fy);
        }

        // =========================================================================
        // Scene 04 weathered paint, brushed metal, roughness, and woven fabric maps
        // =========================================================================

        internal static Texture2D CreateWeatheredPaintAlbedo(int size, Color baseCol, Color grimeCol, int seed, float grimeStrength)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Repeat, anisoLevel = 8 };
            var px = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                float v = y / (float)size;
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;
                    float wu = u + (Fbm01(u, v, seed + 13) - 0.5f) * 0.045f;
                    float wv = v + (Fbm01(u, v, seed + 29) - 0.5f) * 0.045f;
                    float blotch = Fbm01(wu, wv, seed);
                    float fine = TileableNoise(u * 64f, v * 64f, 64, 64, seed + 7);
                    float drip = TileableNoise(wu * 34f, wv * 5f, 34, 5, seed + 41);
                    float dripMask = SmoothRange(0.68f, 0.90f, drip) * (0.25f + 0.45f * (1f - v));
                    float edgeDist = Mathf.Min(Mathf.Min(u, 1f - u), Mathf.Min(v, 1f - v));
                    float edgeDirt = (1f - SmoothRange(0.0f, 0.10f, edgeDist)) * 0.18f;
                    float grime = (SmoothRange(0.48f, 0.84f, blotch) * 0.32f + dripMask * 0.32f + edgeDirt) * grimeStrength;
                    float chipNoise = TileableNoise(u * 96f, v * 96f, 96, 96, seed + 83);
                    float chip = (chipNoise > 0.982f && edgeDist < 0.16f) || fine > 0.992f ? 0.52f : 0f;
                    float hsNoise = TileableNoise(u * 5f, v * 170f, 5, 170, seed + 101);
                    float vsNoise = TileableNoise(u * 170f, v * 5f, 170, 5, seed + 103);
                    float hsLine = 1f - SmoothRange(0.012f, 0.040f, Mathf.Abs(hsNoise - 0.58f));
                    float vsLine = 1f - SmoothRange(0.012f, 0.040f, Mathf.Abs(vsNoise - 0.58f));
                    float scratchMask = SmoothRange(0.58f, 0.86f, Fbm01(u, v, seed + 109));
                    float scratch = (hsLine * 0.20f + vsLine * 0.14f) * scratchMask;
                    Color c = Color.Lerp(baseCol, grimeCol, Mathf.Clamp01(grime + (fine - 0.5f) * 0.065f));
                    c = Color.Lerp(c, new Color(0.17f, 0.16f, 0.145f), scratch);
                    c = Color.Lerp(c, new Color(0.14f, 0.15f, 0.17f), chip);
                    px[y * size + x] = c;
                }
            }
            tex.SetPixels32(px);
            tex.Apply(true, false);
            return tex;
        }

        internal static Texture2D CreateWeatheredNormal(int size, int seed, float strength)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true, true) { wrapMode = TextureWrapMode.Repeat, anisoLevel = 4 };
            var h = new float[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float u = x / (float)size, v = y / (float)size;
                h[y * size + x] = Fbm01(u, v, seed) * 0.45f + TileableNoise(u * 48f, v * 48f, 48, 48, seed + 7) * 0.55f;
            }
            BakeNormalMap(tex, h, strength);
            return tex;
        }

        internal static Texture2D CreateRoughnessMap(int size, int seed, float minGloss, float maxGloss)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true, true) { wrapMode = TextureWrapMode.Repeat };
            var px = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float n = Fbm01(x / (float)size, y / (float)size, seed + 97);
                byte g = (byte)Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(minGloss, maxGloss, n) * 255f), 0, 255);
                px[y * size + x] = new Color32(42, 42, 42, g);
            }
            tex.SetPixels32(px);
            tex.Apply(true, false);
            return tex;
        }

        internal static Texture2D CreateBrushedMetalAlbedo(int size, Color lightCol, Color darkCol, int seed)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Repeat, anisoLevel = 8 };
            var px = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                float v = y / (float)size;
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;
                    float brush = TileableNoise(u * 8f, v * 64f, 8, 64, seed);
                    float blotch = Fbm01(u, v, seed + 19);
                    Color c = Color.Lerp(darkCol, lightCol, Mathf.Clamp01(brush * 0.45f + blotch * 0.55f));
                    px[y * size + x] = c;
                }
            }
            tex.SetPixels32(px);
            tex.Apply(true, false);
            return tex;
        }

        internal static Texture2D CreateBrushedNormal(int size, int seed, float strength)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true, true) { wrapMode = TextureWrapMode.Repeat };
            var h = new float[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float u = x / (float)size, v = y / (float)size;
                h[y * size + x] = TileableNoise(u * 8f, v * 64f, 8, 64, seed) * 0.7f + TileableNoise(u * 32f, v * 32f, 32, 32, seed + 11) * 0.3f;
            }
            BakeNormalMap(tex, h, strength);
            return tex;
        }

        internal static Texture2D CreateWovenFabricAlbedo(int size, Color hi, Color lo, int seed)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Repeat, anisoLevel = 8 };
            var px = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float u = x / (float)size, v = y / (float)size;
                float weave = (Mathf.Sin(x * 1.55f) * 0.5f + 0.5f) * 0.5f + (Mathf.Sin(y * 1.55f) * 0.5f + 0.5f) * 0.5f;
                float dirt = Fbm01(u, v, seed);
                Color c = Color.Lerp(lo, hi, Mathf.Clamp01(weave * 0.18f + (1f - dirt) * 0.82f));
                px[y * size + x] = c;
            }
            tex.SetPixels32(px);
            tex.Apply(true, false);
            return tex;
        }

        internal static Texture2D CreateWovenNormal(int size, float strength)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true, true) { wrapMode = TextureWrapMode.Repeat };
            var h = new float[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float checker = ((x / 3 + y / 3) % 2 == 0) ? Mathf.Sin(x * 1.05f) : Mathf.Sin(y * 1.05f);
                h[y * size + x] = checker * 0.5f + 0.5f;
            }
            BakeNormalMap(tex, h, strength);
            return tex;
        }

        // =========================================================================
        // Scene 06 grime + condensation rust-drip albedo
        // =========================================================================

        internal static Texture2D CreateGrimeDripAlbedo(string name, Color baseCol, int seed, float amplitude, float dripAmt)
        {
            const int sz = 256;
            var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, true, false) { name = name };
            var px = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                float v = y / (float)sz;
                for (int x = 0; x < sz; x++)
                {
                    float u = x / (float)sz;
                    float wu = u + (Fbm01(u, v, seed + 101) - 0.5f) * 0.14f;
                    float wv = v + (Fbm01(u, v, seed + 149) - 0.5f) * 0.12f;
                    float large = Fbm01(wu, wv, seed);
                    float fine = TileableNoise(wu * 28f, wv * 28f, 28, 28, seed + 17);
                    float streak = TileableNoise(wu * 20f, wv * 3.5f, 20, 4, seed + 53);
                    float drip = SmoothRange(0.66f, 0.90f, streak) * dripAmt;
                    float dirt = SmoothRange(0.28f, 0.78f, large) * 0.70f + fine * 0.30f;
                    float mult = Mathf.Clamp01(1f - amplitude * dirt - drip * 0.45f);
                    float rust = Mathf.Clamp01((large - 0.62f) * 1.4f + drip * 0.85f) * 0.34f;
                    Color c = Color.Lerp(baseCol * mult, new Color(0.22f, 0.13f, 0.07f), rust);
                    px[y * sz + x] = new Color(c.r, c.g, c.b, 1f);
                }
            }
            tex.SetPixels32(px);
            tex.Apply();
            return tex;
        }

        // =========================================================================
        // Shared Scene 05 / 07 lookdev maps (foil, wet concrete, night Earth)
        // =========================================================================

        internal static Texture2D CreateCrinkledFoilNormal(int size, int seed, float strength)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true, true)
            {
                name = "crinkled_foil_normal",
                wrapMode = TextureWrapMode.Repeat,
                anisoLevel = 8
            };
            var h = new float[size * size];
            for (int y = 0; y < size; y++)
            {
                float v = y / (float)size;
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;
                    // Multi-scale ridged crease facets approximating crumpled Kapton/MLI foil.
                    float n1 = Mathf.Abs(TileableNoise(u * 8f, v * 8f, 8, 8, seed) * 2f - 1f);
                    float n2 = Mathf.Abs(TileableNoise(u * 18f + 0.17f, v * 18f - 0.11f, 18, 18, seed + 19) * 2f - 1f);
                    float n3 = Mathf.Abs(TileableNoise(u * 40f - 0.23f, v * 40f + 0.31f, 40, 40, seed + 47) * 2f - 1f);
                    float ridge = (1f - n1) * 0.52f + (1f - n2) * 0.32f + (1f - n3) * 0.16f;
                    float facet = Mathf.Pow(Mathf.Clamp01(ridge), 1.35f);
                    h[y * size + x] = facet;
                }
            }
            BakeNormalMap(tex, h, strength);
            return tex;
        }

        internal static Texture2D CreateWetConcreteAlbedo(int size, Color baseCol, int seed)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true, false)
            {
                name = "wet_concrete_albedo",
                wrapMode = TextureWrapMode.Repeat,
                anisoLevel = 8
            };
            var px = new Color32[size * size];
            Color moss = new Color(0.14f, 0.21f, 0.10f);
            Color dampDark = new Color(baseCol.r * 0.42f, baseCol.g * 0.44f, baseCol.b * 0.46f);
            for (int y = 0; y < size; y++)
            {
                float v = y / (float)size;
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;
                    float wu = u + (Fbm01(u, v, seed + 11) - 0.5f) * 0.08f;
                    float wv = v + (Fbm01(u, v, seed + 23) - 0.5f) * 0.08f;
                    float macro = Fbm01(wu, wv, seed);
                    float grain = TileableNoise(u * 64f, v * 64f, 64, 64, seed + 37);
                    float streak = TileableNoise(wu * 22f, wv * 4f, 22, 4, seed + 71);
                    float damp = SmoothRange(0.46f, 0.80f, macro * 0.65f + streak * 0.35f);
                    float mossPatch = SmoothRange(0.60f, 0.88f, TileableNoise(wu * 10f, wv * 10f, 10, 10, seed + 109))
                                    * SmoothRange(0.35f, 0.80f, macro);
                    Color c = Color.Lerp(baseCol, dampDark, damp * 0.68f);
                    c = Color.Lerp(c, moss, mossPatch * 0.48f);
                    float speck = (grain - 0.5f) * 0.08f;
                    px[y * size + x] = new Color(
                        Mathf.Clamp01(c.r + speck),
                        Mathf.Clamp01(c.g + speck),
                        Mathf.Clamp01(c.b + speck),
                        1f);
                }
            }
            tex.SetPixels32(px);
            tex.Apply(true, false);
            return tex;
        }

        internal static Texture2D CreateNightCityLightsTexture(int width, int height, int seed)
        {
            var tex = new Texture2D(width, height, TextureFormat.RGBA32, true, false)
            {
                name = "night_earth_city_lights",
                wrapMode = TextureWrapMode.Repeat,
                anisoLevel = 8
            };
            var px = new Color32[width * height];
            Color ocean = new Color(0.006f, 0.015f, 0.042f);
            Color land = new Color(0.014f, 0.020f, 0.032f);
            Color cloudTint = new Color(0.030f, 0.048f, 0.088f);
            Color cityAmber = new Color(1.00f, 0.72f, 0.34f);
            Color cityCore = new Color(1.00f, 0.89f, 0.68f);
            Color airglow = new Color(0.03f, 0.14f, 0.30f);

            for (int y = 0; y < height; y++)
            {
                float v = y / (float)(height - 1);
                float latBand = Mathf.Sin(v * Mathf.PI);
                float horizonGlow = Mathf.Pow(1f - latBand, 2.4f) * 0.18f;
                for (int x = 0; x < width; x++)
                {
                    float u = x / (float)width;
                    float continent = Fbm01(u * 2f, v * 2f, seed) * 0.72f
                                    + TileableNoise(u * 12f, v * 6f, 12, 6, seed + 17) * 0.28f;
                    bool isLand = continent > 0.48f;
                    Color c = isLand ? land : ocean;

                    // Soft coastal scatter and night cloud veil.
                    float coast = 1f - SmoothRange(0.0f, 0.055f, Mathf.Abs(continent - 0.48f));
                    float clouds = SmoothRange(0.56f, 0.86f, TileableNoise(u * 16f, v * 8f, 16, 8, seed + 53));
                    if (isLand)
                    {
                        float region = Fbm01(u * 6f, v * 6f, seed + 83);
                        float hubNoise = TileableNoise(u * 48f, v * 24f, 48, 24, seed + 113);
                        float fine = TileableNoise(u * 192f, v * 96f, 192, 96, seed + 149);
                        float roads = 1f - SmoothRange(0.0f, 0.035f, Mathf.Abs(TileableNoise(u * 36f, v * 18f, 36, 18, seed + 191) - 0.50f));
                        float urbanMask = SmoothRange(0.46f, 0.78f, region) * (0.45f + 0.55f * coast);
                        float clusters = SmoothRange(0.68f, 0.94f, hubNoise) * urbanMask;
                        float pinpoints = SmoothRange(0.76f, 0.98f, fine) * (clusters * 2.2f + coast * 0.35f);
                        float filaments = roads * clusters * 0.55f;
                        float glow = Mathf.Clamp01((pinpoints * 1.45f + filaments + clusters * 0.22f) * (1f - clouds * 0.55f));
                        Color lights = Color.Lerp(cityAmber, cityCore, SmoothRange(0.45f, 0.95f, glow));
                        c += lights * glow * 1.25f;
                    }

                    c = Color.Lerp(c, cloudTint, clouds * 0.26f);
                    c += airglow * horizonGlow;
                    px[y * width + x] = new Color(Mathf.Clamp01(c.r), Mathf.Clamp01(c.g), Mathf.Clamp01(c.b), 1f);
                }
            }
            tex.SetPixels32(px);
            tex.Apply(true, false);
            return tex;
        }
    }
}
