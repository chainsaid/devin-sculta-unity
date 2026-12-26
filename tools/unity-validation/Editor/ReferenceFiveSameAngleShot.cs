using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static DeepOrbitValidation.ValidationMapMath;
using static DeepOrbitValidation.ValidationSurface;

namespace DeepOrbitValidation
{
    /// <summary>
    /// Repeatable Scene 05 (Habitat Ring — references/05-Habitat-Ring.png) same-angle
    /// lookdev and validation harness (Pass 2 final polish).
    /// Combines authoritative Sculta hard-surface GLBs (walkway/A-17 module, monorail
    /// viaduct/train/vault, foreground bicycle, shared EVA datapad and gloved right hand)
    /// with documented Unity-native organic substitutions (daylight sky dome, sun shafts,
    /// wet reflective puddles, translucent aerated drain water arc, tapered procedural trees,
    /// pointed emerald ivy vines, ferns, wildflowers, fallen leaves, and distant birds).
    /// Zero reference images are projected.
    /// </summary>
    public static class ReferenceFiveSameAngleShot
    {
        private const int HeroWidth = 1600;
        private const int HeroHeight = 900;

        // Graceful monumental O'Neill habitat-ring curve with gentle leftward sweep
        private const float RingFlatEnd = 22.0f;
        private const float RingRadius = 152.0f;

        // Hero pedestrian eye-level camera framing A-17, bicycle, drain, viaduct train, vault & datapad
        private static readonly Vector3 HeroCamPos = new Vector3(0.32f, 1.48f, -2.55f);
        private static readonly Vector3 HeroCamTarget = new Vector3(0.35f, 2.75f, 24.0f);
        private const float HeroCamFov = 60.0f;

        public static void RenderReferenceFiveSameAngle() => ReferenceShot.Run("05", Execute);

        private static void Execute(GameObject root, string screenshotDir)
        {
            ReferenceLookdev.ConfigureUrp(140f, depthBias: 0.025f, normalBias: 0.045f);
            ConfigureDaylightEnvironment(root);

            var matPipe = new Scene05MaterialPipeline();
            var boxUv = new BoxProjection();

            // 1. Authoritative Sculta modular architecture & foreground bicycle
            GameObject archRoot = new GameObject("habitat_ring_architecture");
            archRoot.transform.SetParent(root.transform, false);

            BuildWalkwayAndResidences(archRoot.transform, matPipe, boxUv, out GameObject heroDrainPipe);
            BuildViaductAndVault(archRoot.transform, matPipe, boxUv, out GameObject heroTrain);
            GameObject bicycle = BuildForegroundBicycle(archRoot.transform, matPipe);

            // 2. Documented Unity-native organic substitutions
            GameObject organicsRoot = new GameObject("habitat_ring_organic_substitutions");
            organicsRoot.transform.SetParent(root.transform, false);

            BuildWetPuddlesAndLeaves(organicsRoot.transform);
            BuildRightParkEmbankment(organicsRoot.transform);
            BuildDrainWaterStreamAndRipples(organicsRoot.transform, heroDrainPipe);
            BuildProceduralFloraAndTrees(organicsRoot.transform);
            BuildDistantBirdSilhouettes(organicsRoot.transform);

            // 3. Daylight lighting, volumetric sun shafts, aerial haze & ACES grading
            BuildLightingAndShafts(root);
            BuildPostProcessing(root);

            // 4. Create hero camera & place camera-space foreground datapad + gripping right hand
            var camera = ReferenceShot.CreateCamera(root, "reference05_camera", 0.02f, 480f,
                new Color(0.84f, 0.87f, 0.86f, 1f));
            ReferenceShot.SetPose(camera, HeroCamPos, HeroCamTarget, HeroCamFov);

            GameObject fgRig = MountForegroundDatapadAndHand(root.transform, camera.transform,
                out GameObject datapad, out GameObject gripHand);

            // Log viewport bounds for composition audit
            ValidationUtility.LogProjectedBounds(camera, datapad, "Reference05", "eva_datapad");
            ValidationUtility.LogProjectedBounds(camera, gripHand, "Reference05", "eva_gloved_hand_grip_right");
            ValidationUtility.LogProjectedBounds(camera, bicycle, "Reference05", "bicycle");
            if (heroTrain != null)
                ValidationUtility.LogProjectedBounds(camera, heroTrain, "Reference05", "monorail_train_hero");

            // 5. Render hero shot + 3 required diagnostics
            ValidationUtility.RenderPng(camera, Path.Combine(screenshotDir, "reference05_same_angle.png"),
                HeroWidth, HeroHeight);

            // Datapad + right-hand grip close-up from slightly above-front-right
            Vector3 padCenter = datapad.transform.position;
            Vector3 diagEye = padCenter - camera.transform.forward * 0.34f + camera.transform.right * 0.08f + camera.transform.up * 0.04f;
            ReferenceShot.Diagnostic(camera, screenshotDir, "reference05_diag_datapad_hand",
                diagEye, padCenter + camera.transform.right * 0.025f - camera.transform.up * 0.01f,
                46f, HeroWidth, HeroHeight);

            // Viaduct + twin-car train + curving glazed vault diagnostic (clear elevated sightline)
            ReferenceShot.Diagnostic(camera, screenshotDir, "reference05_diag_viaduct_vault",
                new Vector3(-0.80f, 3.60f, -3.50f), new Vector3(4.80f, 6.20f, 16.0f),
                60f, HeroWidth, HeroHeight);

            // Walkway + A-17 facade + bicycle contact + drain pipe water arc diagnostic
            ReferenceShot.Diagnostic(camera, screenshotDir, "reference05_diag_walkway_bicycle",
                new Vector3(1.25f, 1.38f, -0.60f), new Vector3(-2.10f, 1.25f, 3.20f),
                56f, HeroWidth, HeroHeight);

            Debug.Log("Reference05 Habitat Ring Pass 3 complete. fgRig=" + fgRig.name);
        }

        // =========================================================================
        // CHORD-ALIGNED O'NEILL HABITAT-RING CURVATURE
        // =========================================================================

        private static Vector3 RingPoint(float s)
        {
            if (s <= RingFlatEnd)
                return new Vector3(0f, 0f, s);
            float ds = s - RingFlatEnd;
            float theta = ds / RingRadius;
            float x = -0.0014f * ds * ds;
            float y = RingRadius * (1f - Mathf.Cos(theta));
            float z = RingFlatEnd + RingRadius * Mathf.Sin(theta);
            return new Vector3(x, y, z);
        }

        private static Quaternion RingChordRotation(float s, float chordLen, out Vector3 p0)
        {
            p0 = RingPoint(s);
            Vector3 p1 = RingPoint(s + chordLen);
            Vector3 fwd = (p1 - p0).normalized;
            // Sculta local +Y (which maps to Unity +Z after glTFast flip + 180 deg Y) runs along fwd.
            // Quaternion.LookRotation(fwd, Vector3.up) aims Unity +Z along fwd; multiplying by Euler(0,180,0)
            // cancels glTFast's X/Z inversion so Sculta (+sx, +sy, +sz) maps to chord (+right, +up, +fwd).
            return Quaternion.LookRotation(fwd, Vector3.up) * Quaternion.Euler(0f, 180f, 0f);
        }

        private static GameObject InstantiateRingChord(GameObject prefab, Transform parent, string name, float s, float chordLen)
        {
            Quaternion rot = RingChordRotation(s, chordLen, out Vector3 p0);
            var go = UnityEngine.Object.Instantiate(prefab, p0, rot, parent);
            go.name = name;
            return go;
        }

        // =========================================================================
        // SKY DOME, REFLECTION CUBEMAP & LOCAL WALKWAY PROBE
        // =========================================================================

        private static void ConfigureDaylightEnvironment(GameObject root)
        {
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.46f, 0.50f, 0.53f, 1f);
            RenderSettings.ambientEquatorColor = new Color(0.32f, 0.34f, 0.28f, 1f);
            RenderSettings.ambientGroundColor = new Color(0.15f, 0.16f, 0.12f, 1f);

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.79f, 0.79f, 0.70f, 1f);
            RenderSettings.fogDensity = 0.0068f;

            var skyDome = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            skyDome.name = "procedural_daylight_sky_dome";
            skyDome.transform.SetParent(root.transform, false);
            skyDome.transform.position = new Vector3(0f, 20f, 48f);
            skyDome.transform.localScale = Vector3.one * 460f;
            UnityEngine.Object.DestroyImmediate(skyDome.GetComponent<Collider>());

            var skyTex = CreateDaylightSkyEquirect(512, 256);
            var skyMat = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { name = "daylight_sky_dome_mat" };
            skyMat.SetTexture("_BaseMap", skyTex);
            skyMat.SetColor("_BaseColor", Color.white);
            skyMat.SetFloat("_Cull", (float)CullMode.Front);
            var skyMr = skyDome.GetComponent<MeshRenderer>();
            skyMr.sharedMaterial = skyMat;
            skyMr.shadowCastingMode = ShadowCastingMode.Off;
            skyMr.receiveShadows = false;

            Cubemap cube = ReferenceLookdev.ReflectionMap("scene05_daylight_env", 128, d =>
            {
                Color horizon = new Color(0.96f, 0.90f, 0.76f, 1f);
                Color zenith = new Color(0.78f, 0.87f, 0.93f, 1f);
                Color ground = new Color(0.18f, 0.20f, 0.14f, 1f);
                Color c = d.y >= 0f
                    ? Color.Lerp(horizon, zenith, Mathf.Pow(d.y, 0.55f))
                    : Color.Lerp(horizon * 0.45f, ground, Mathf.Clamp01(-d.y * 2.2f));
                Vector3 sunDir = new Vector3(0.42f, 0.48f, 0.76f).normalized;
                float sd = Mathf.Max(0f, Vector3.Dot(d, sunDir));
                c += new Color(3.4f, 2.8f, 1.85f, 0f) * Mathf.Pow(sd, 12f);
                if (d.x < -0.2f && d.y > -0.1f && d.y < 0.45f)
                    c = Color.Lerp(c, new Color(0.14f, 0.22f, 0.09f, 1f), 0.30f);
                return c;
            });
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom;
            RenderSettings.customReflectionTexture = cube;
            RenderSettings.reflectionIntensity = 1.08f;

            var probeGo = new GameObject("walkway_reflection_probe");
            probeGo.transform.SetParent(root.transform, false);
            probeGo.transform.position = new Vector3(-0.25f, 1.25f, 4.8f);
            var probe = probeGo.AddComponent<ReflectionProbe>();
            probe.mode = ReflectionProbeMode.Baked;
            probe.refreshMode = ReflectionProbeRefreshMode.ViaScripting;
            probe.size = new Vector3(14f, 9f, 24f);
            probe.resolution = 256;
            probe.intensity = 1.25f;
            probe.customBakedTexture = cube;
        }

        private static Texture2D CreateDaylightSkyEquirect(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false, false)
            {
                name = "scene05_daylight_sky_tex",
                wrapMode = TextureWrapMode.Repeat
            };
            var px = new Color32[w * h];
            Vector3 sunDir = new Vector3(0.32f, 0.42f, 0.85f).normalized;
            for (int y = 0; y < h; y++)
            {
                float v = y / (float)(h - 1);
                float lat = (v - 0.5f) * Mathf.PI;
                float cy = Mathf.Sin(lat);
                float cr = Mathf.Cos(lat);
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)(w - 1);
                    float lon = u * Mathf.PI * 2f;
                    Vector3 d = new Vector3(cr * Mathf.Sin(lon), cy, cr * Mathf.Cos(lon));
                    float cloud = Fbm01(u * 5f, v * 3f, 401);
                    Color lower = new Color(0.76f, 0.78f, 0.68f);
                    Color mid = new Color(0.96f, 0.90f, 0.76f);
                    Color top = new Color(0.84f, 0.91f, 0.95f);
                    Color c = cy < 0f
                        ? Color.Lerp(mid, lower, Mathf.Clamp01(-cy * 2.5f))
                        : Color.Lerp(mid, top, Mathf.Clamp01(cy * 1.1f));
                    c = Color.Lerp(c, new Color(1.0f, 0.97f, 0.88f), SmoothRange(0.42f, 0.85f, cloud) * 0.30f);
                    float sd = Mathf.Max(0f, Vector3.Dot(d, sunDir));
                    c += new Color(0.46f, 0.36f, 0.20f) * Mathf.Pow(sd, 6f);
                    c += new Color(0.70f, 0.58f, 0.36f) * Mathf.Pow(sd, 32f);
                    px[y * w + x] = new Color(Mathf.Clamp01(c.r), Mathf.Clamp01(c.g), Mathf.Clamp01(c.b), 1f);
                }
            }
            tex.SetPixels32(px);
            tex.Apply(false, false);
            return tex;
        }

        // =========================================================================
        // 1. SCULTA ARCHITECTURE & PROPS ASSEMBLY
        // =========================================================================

        private static void BuildWalkwayAndResidences(
            Transform parent,
            Scene05MaterialPipeline matPipe,
            BoxProjection boxUv,
            out GameObject heroDrainPipe)
        {
            var prefab = ValidationUtility.LoadPrefab("habitat_ring_walkway_module");
            heroDrainPipe = null;

            // Flat back-extension module behind hero camera so walkway foreground never clips
            var negMod = InstantiateRingChord(prefab, parent, "walkway_module_neg1", -6.0f, 6.0f);
            DisableBranch(negMod, "a17_sign");
            DisableBranch(negMod, "drain_pipe");
            DisableBranch(negMod, "bench");
            DisableBranch(negMod, "bollard");
            matPipe.ApplyToHierarchy(negMod, boxUv, worldContinuous: true, isHeroBicycle: false);

            const int moduleCount = 22;
            for (int i = 0; i < moduleCount; i++)
            {
                float s = i * 6.0f;
                var mod = InstantiateRingChord(prefab, parent, $"walkway_module_{i:00}", s, 6.0f);

                var a17 = ValidationUtility.FindExactTransform(mod.transform, "a17_sign");
                var drain = ValidationUtility.FindExactTransform(mod.transform, "drain_pipe");
                var bench = ValidationUtility.FindExactTransform(mod.transform, "bench");
                var bollard = ValidationUtility.FindExactTransform(mod.transform, "bollard");

                if (i == 0)
                {
                    if (bench != null) bench.gameObject.SetActive(false);
                    if (drain != null) heroDrainPipe = drain.gameObject;
                    if (a17 != null) matPipe.ApplyA17StencilSign(a17.gameObject);
                }
                else
                {
                    if (a17 != null) a17.gameObject.SetActive(false);
                    if (drain != null) drain.gameObject.SetActive(false);
                    if (bench != null) bench.gameObject.SetActive(i == 1 || i == 3 || i == 5 || i == 8);
                    if (bollard != null) bollard.gameObject.SetActive(i == 1 || i == 2 || i == 4 || i == 6 || i == 9);
                }

                matPipe.ApplyToHierarchy(mod, boxUv, worldContinuous: true, isHeroBicycle: false);
            }
        }

        private static void BuildViaductAndVault(
            Transform parent,
            Scene05MaterialPipeline matPipe,
            BoxProjection boxUv,
            out GameObject heroTrain)
        {
            var prefab = ValidationUtility.LoadPrefab("habitat_ring_monorail_viaduct");
            heroTrain = null;

            const int spanCount = 17;
            for (int i = 0; i < spanCount; i++)
            {
                float s = -2.0f + i * 8.0f;
                var span = InstantiateRingChord(prefab, parent, $"viaduct_span_{i:00}", s, 8.0f);

                var train = ValidationUtility.FindExactTransform(span.transform, "train");
                var spoke = ValidationUtility.FindExactTransform(span.transform, "vault_truss_spoke");

                // Hero twin-car train emerging upper-right at s = 6..20 m; distant train on span 7
                bool showTrain = (i == 1 || i == 7);
                if (train != null)
                {
                    train.gameObject.SetActive(showTrain);
                    if (i == 1) heroTrain = train.gameObject;
                }
                if (spoke != null)
                    spoke.gameObject.SetActive(i == 6 || i == 10);

                matPipe.ApplyToHierarchy(span, boxUv, worldContinuous: true, isHeroBicycle: false);
            }
        }

        private static void DisableBranch(GameObject root, string name)
        {
            var t = ValidationUtility.FindExactTransform(root.transform, name);
            if (t != null) t.gameObject.SetActive(false);
        }

        private static GameObject BuildForegroundBicycle(Transform parent, Scene05MaterialPipeline matPipe)
        {
            var prefab = ValidationUtility.LoadPrefab("habitat_ring_foreground_props");
            // Lean against the left planter coping wall (X = -1.95 m), clear of the drain pipe at Z = 4.65 m
            var bike = UnityEngine.Object.Instantiate(prefab, new Vector3(-1.46f, 0f, 3.25f),
                Quaternion.Euler(0f, 166f, -10f), parent);
            bike.name = "habitat_ring_bicycle_hero";
            matPipe.ApplyToHierarchy(bike, null, worldContinuous: false, isHeroBicycle: true);

            if (ValidationUtility.TryComputeBounds(bike, out Bounds b))
                bike.transform.position += new Vector3(0f, -b.min.y, 0f);
            return bike;
        }

        // =========================================================================
        // 2. DOCUMENTED UNITY-NATIVE ORGANIC SUBSTITUTIONS
        // =========================================================================

        private static void BuildWetPuddlesAndLeaves(Transform parent)
        {
            var puddleAlpha = CreatePuddleAlphaTexture(512, 256, 811);
            var rippleNrm = CreateWaterRippleNormal(256, 823, 0.42f, xInAlpha: true);

            var puddleMat = MakeTransparentLit("procedural_wet_puddle_mat",
                new Color(0.28f, 0.30f, 0.27f, 0.62f), metallic: 0.28f, smoothness: 0.98f);
            puddleMat.SetTexture("_BaseMap", puddleAlpha);
            SetNormalMap(puddleMat, rippleNrm, 0.12f);

            (Vector3 pos, Vector2 size, float yaw)[] strips =
            {
                (new Vector3(-0.34f, 0.004f, 3.10f), new Vector2(1.70f, 4.80f),  2f),
                (new Vector3(-0.82f, 0.0045f, 4.65f), new Vector2(1.65f, 2.05f), -5f),
                (new Vector3(-0.26f, 0.004f, 8.60f), new Vector2(1.75f, 6.20f),  3f),
                (new Vector3(-0.22f, 0.004f, 15.8f), new Vector2(1.75f, 6.60f), -2f),
            };
            for (int i = 0; i < strips.Length; i++)
            {
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
                q.name = $"procedural_puddle_strip_{i}";
                q.transform.SetParent(parent, false);
                q.transform.position = strips[i].pos;
                q.transform.rotation = Quaternion.Euler(90f, strips[i].yaw, 0f);
                q.transform.localScale = new Vector3(strips[i].size.x, strips[i].size.y, 1f);
                UnityEngine.Object.DestroyImmediate(q.GetComponent<Collider>());
                var mr = q.GetComponent<MeshRenderer>();
                mr.sharedMaterial = puddleMat;
                mr.shadowCastingMode = ShadowCastingMode.Off;
            }

            var leafShape = CreateSingleLeafTexture(64);
            var leafColors = new[]
            {
                new Color(0.28f, 0.19f, 0.09f),
                new Color(0.36f, 0.24f, 0.10f),
                new Color(0.22f, 0.16f, 0.08f),
            };
            var leafMats = new Material[leafColors.Length];
            for (int i = 0; i < leafColors.Length; i++)
            {
                var m = MakeAlphaCutoutLit("fallen_leaf_mat_" + i, leafShape, 0.28f);
                SetBaseColor(m, leafColors[i]);
                leafMats[i] = m;
            }

            var rng = new System.Random(505);
            for (int i = 0; i < 84; i++)
            {
                float x = Mathf.Lerp(-1.82f, 1.88f, (float)rng.NextDouble());
                float z = Mathf.Lerp(0.40f, 8.80f, (float)rng.NextDouble());
                var leaf = GameObject.CreatePrimitive(PrimitiveType.Quad);
                leaf.name = $"fallen_leaf_{i}";
                leaf.transform.SetParent(parent, false);
                leaf.transform.position = new Vector3(x, 0.005f + (float)rng.NextDouble() * 0.003f, z);
                leaf.transform.rotation = Quaternion.Euler(90f, (float)rng.NextDouble() * 360f, 0f);
                float sz = 0.065f + (float)rng.NextDouble() * 0.048f;
                leaf.transform.localScale = new Vector3(sz, sz * 1.15f, 1f);
                UnityEngine.Object.DestroyImmediate(leaf.GetComponent<Collider>());
                var mr = leaf.GetComponent<MeshRenderer>();
                mr.sharedMaterial = leafMats[i % leafMats.Length];
                mr.shadowCastingMode = ShadowCastingMode.Off;
            }
        }

        private static void BuildDrainWaterStreamAndRipples(Transform parent, GameObject heroDrainPipe)
        {
            Vector3 spout = new Vector3(-1.66f, 0.48f, 4.65f);
            if (heroDrainPipe != null && ValidationUtility.TryComputeBounds(heroDrainPipe, out Bounds db))
                spout = new Vector3(db.max.x - 0.02f, db.center.y - 0.02f, db.center.z);

            Vector3 hit = new Vector3(spout.x + 0.46f, 0.006f, spout.z);

            const int segs = 16;
            const int radial = 12;
            var verts = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();
            for (int i = 0; i <= segs; i++)
            {
                float t = i / (float)segs;
                Vector3 center = new Vector3(
                    Mathf.Lerp(spout.x, hit.x, Mathf.Pow(t, 0.85f)),
                    Mathf.Lerp(spout.y, hit.y, t * t),
                    spout.z + Mathf.Sin(t * Mathf.PI) * 0.008f);
                float r = Mathf.Lerp(0.036f, 0.056f, t);
                Vector3 fwd = (i < segs)
                    ? (new Vector3(Mathf.Lerp(spout.x, hit.x, Mathf.Pow((i + 1f) / segs, 0.85f)),
                                   Mathf.Lerp(spout.y, hit.y, ((i + 1f) / segs) * ((i + 1f) / segs)),
                                   spout.z) - center).normalized
                    : Vector3.down;
                Vector3 side = Vector3.forward;
                Vector3 outN = Vector3.Cross(fwd, side).normalized;
                for (int j = 0; j <= radial; j++)
                {
                    float a = j / (float)radial * Mathf.PI * 2f;
                    verts.Add(center + (outN * Mathf.Cos(a) + side * Mathf.Sin(a)) * r);
                    uvs.Add(new Vector2(j / (float)radial, t));
                }
            }
            int stride = radial + 1;
            for (int i = 0; i < segs; i++)
            for (int j = 0; j < radial; j++)
            {
                int a = i * stride + j, b = a + 1, c = (i + 1) * stride + j, d = c + 1;
                tris.Add(a); tris.Add(c); tris.Add(b);
                tris.Add(b); tris.Add(c); tris.Add(d);
            }

            var streamMesh = new Mesh { name = "procedural_drain_water_arc" };
            streamMesh.SetVertices(verts);
            streamMesh.SetUVs(0, uvs);
            streamMesh.SetTriangles(tris, 0);
            streamMesh.RecalculateNormals();

            var streamTex = CreateAeratedWaterTexture(128, 256);
            var waterMat = MakeTransparentLit("pouring_water_mat",
                new Color(0.84f, 0.93f, 0.96f, 0.36f), metallic: 0.14f, smoothness: 0.98f);
            waterMat.SetTexture("_BaseMap", streamTex);
            waterMat.SetFloat("_Cull", 0f);
            waterMat.EnableKeyword("_EMISSION");
            waterMat.SetColor("_EmissionColor", new Color(0.10f, 0.13f, 0.14f));

            var streamGo = new GameObject("procedural_drain_water_arc");
            streamGo.transform.SetParent(parent, false);
            streamGo.AddComponent<MeshFilter>().sharedMesh = streamMesh;
            var streamMr = streamGo.AddComponent<MeshRenderer>();
            streamMr.sharedMaterial = waterMat;
            streamMr.shadowCastingMode = ShadowCastingMode.Off;

            var rippleMat = MakeTransparentUnlit("splash_ripple_mat",
                new Color(0.92f, 0.95f, 0.96f, 0.56f),
                CreateConcentricRippleTexture(256), doubleSided: true, queueOffset: 6);
            Vector3[] rippleCenters =
            {
                new Vector3(hit.x, 0.009f, hit.z),
                new Vector3(-0.34f, 0.009f, 4.55f),
                new Vector3(-0.34f, 0.009f, 1.85f),
            };
            float[] rippleSizes = { 0.96f, 0.72f, 0.58f };
            for (int i = 0; i < rippleCenters.Length; i++)
            {
                var rq = GameObject.CreatePrimitive(PrimitiveType.Quad);
                rq.name = $"splash_ripple_{i}";
                rq.transform.SetParent(parent, false);
                rq.transform.position = rippleCenters[i];
                rq.transform.rotation = Quaternion.Euler(90f, i * 37f, 0f);
                rq.transform.localScale = Vector3.one * rippleSizes[i];
                UnityEngine.Object.DestroyImmediate(rq.GetComponent<Collider>());
                var mr = rq.GetComponent<MeshRenderer>();
                mr.sharedMaterial = rippleMat;
                mr.shadowCastingMode = ShadowCastingMode.Off;
            }

            var foamMat = MakeTransparentLit("splash_foam_mat",
                new Color(0.94f, 0.98f, 1.0f, 0.62f), 0.05f, 0.92f);
            var rng = new System.Random(509);
            for (int i = 0; i < 22; i++)
            {
                float ang = (float)rng.NextDouble() * Mathf.PI * 2f;
                float dist = 0.03f + (float)rng.NextDouble() * 0.16f;
                var drop = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                drop.name = $"splash_drop_{i}";
                drop.transform.SetParent(parent, false);
                drop.transform.position = hit + new Vector3(Mathf.Cos(ang) * dist, 0.012f + (float)rng.NextDouble() * 0.11f, Mathf.Sin(ang) * dist);
                drop.transform.localScale = Vector3.one * (0.011f + (float)rng.NextDouble() * 0.015f);
                UnityEngine.Object.DestroyImmediate(drop.GetComponent<Collider>());
                var mr = drop.GetComponent<MeshRenderer>();
                mr.sharedMaterial = foamMat;
                mr.shadowCastingMode = ShadowCastingMode.Off;
            }
        }

        private static void BuildProceduralFloraAndTrees(Transform parent)
        {
            var barkMat = ValidationUtility.MakeMaterial("tree_bark_mat", new Color(0.14f, 0.11f, 0.08f), 0.0f, 0.12f);
            var barkNrm = CreateHeightNormal(256, 617, 1.2f, xInAlpha: true);
            SetNormalMap(barkMat, barkNrm, 0.65f);

            // Rich natural linear-calibrated olive/emerald sunlit foliage & deeper shadow greens
            var leafTexLight = CreateLeafSprigTexture(256, new Color(0.06f, 0.14f, 0.03f), new Color(0.28f, 0.36f, 0.08f), 701);
            var leafTexDark  = CreateLeafSprigTexture(256, new Color(0.04f, 0.10f, 0.025f), new Color(0.14f, 0.22f, 0.055f), 709);
            var fernTex      = CreateFernFrondTexture(256, new Color(0.06f, 0.15f, 0.035f), new Color(0.20f, 0.31f, 0.075f), 719);
            var vineTex      = CreateVineStripTexture(128, 256, 727);
            var salviaTex    = CreateFlowerClusterTexture(256, new Color(0.32f, 0.15f, 0.52f), spike: true, 733);
            var hydrangeaTex = CreateFlowerClusterTexture(256, new Color(0.74f, 0.34f, 0.44f), spike: false, 739);
            var daisyTex     = CreateDaisyClusterTexture(256, new Color(0.90f, 0.88f, 0.78f), 743);
            var echinaceaTex = CreateDaisyClusterTexture(256, new Color(0.74f, 0.32f, 0.47f), 751);

            var leafLightMat = MakeAlphaCutoutLit("foliage_leaf_sunlit", leafTexLight, 0.14f);
            var leafDarkMat  = MakeAlphaCutoutLit("foliage_leaf_shade", leafTexDark, 0.14f);
            var fernMat      = MakeAlphaCutoutLit("foliage_fern", fernTex, 0.16f);
            var vineMat      = MakeAlphaCutoutLit("foliage_vine", vineTex, 0.16f);
            var salviaMat    = MakeAlphaCutoutLit("flower_salvia_purple", salviaTex, 0.16f);
            var hydrangeaMat = MakeAlphaCutoutLit("flower_hydrangea_pink", hydrangeaTex, 0.16f);
            var daisyMat     = MakeAlphaCutoutLit("flower_daisy_white", daisyTex, 0.16f);
            var echinaceaMat = MakeAlphaCutoutLit("flower_echinacea_pink", echinaceaTex, 0.16f);

            var rng = new System.Random(515);

            // A. Hero Overhanging Tree rising from behind A-17 roof eyebrow framing top-left ONLY
            //    so the upper-center & upper-right curving glazed steel vault stays wide open!
            BuildGnarledTree(parent, "hero_overhanging_tree",
                new Vector3(-3.30f, 3.25f, 4.95f), barkMat, leafLightMat, leafDarkMat,
                trunkHeight: 3.1f, canopyRadius: 2.9f, leanX: 1.35f, leanZ: 0.65f, rng);

            BuildBranchCluster(parent, "hero_arch_bough_a",
                new Vector3(-2.65f, 3.65f, 4.85f), new Vector3(-0.65f, 5.05f, 5.05f),
                barkMat, leafLightMat, leafDarkMat, 0.11f, 1.3f, 18, rng);
            BuildBranchCluster(parent, "hero_arch_bough_b",
                new Vector3(-2.85f, 4.15f, 6.20f), new Vector3(-1.15f, 5.55f, 7.95f),
                barkMat, leafLightMat, leafDarkMat, 0.12f, 1.4f, 18, rng);

            // B. Midground & curving-ring park trees following the exact chord-aligned ring curve
            (float s, float xOff, float h, float r, float leanX)[] treeSpecs =
            {
                (11.5f, -4.8f, 4.2f, 2.5f,  0.6f),
                (19.0f, -4.6f, 4.0f, 2.4f,  0.5f),
                (28.0f, -4.5f, 4.4f, 2.6f,  0.5f),
                (40.0f, -4.4f, 4.6f, 2.8f,  0.4f),
                (54.0f, -4.6f, 4.8f, 3.0f,  0.3f),
                ( 9.5f,  4.8f, 3.6f, 2.0f, -0.4f),
                (18.0f,  6.2f, 4.0f, 2.3f, -0.4f),
                (28.0f,  6.4f, 4.4f, 2.6f, -0.4f),
                (40.0f,  6.6f, 4.6f, 2.8f, -0.3f),
                (54.0f,  6.4f, 4.8f, 3.0f, -0.2f),
                (68.0f,  5.8f, 5.0f, 3.2f, -0.2f),
                (24.0f,  9.8f, 5.4f, 3.4f, -0.6f),
                (38.0f,  9.6f, 5.8f, 3.6f, -0.6f),
            };
            for (int i = 0; i < treeSpecs.Length; i++)
            {
                var (s, xOff, h, r, leanX) = treeSpecs[i];
                Quaternion ringRot = RingChordRotation(s, 6.0f, out Vector3 p0);
                // Invert the 180 deg Y glTFast flip to place trees in chord-aligned Unity frame
                Quaternion worldFrame = ringRot * Quaternion.Euler(0f, 180f, 0f);
                float baseY = xOff < 0f ? 2.95f : 0.05f;
                Vector3 pos = p0 + worldFrame * new Vector3(xOff, baseY, 0f);
                BuildGnarledTree(parent, $"park_tree_{i:00}", pos, barkMat, leafLightMat, leafDarkMat,
                    h, r, leanX, 0.3f, rng);
            }

            // C. Hanging pointed deep-emerald ivy vines draping A-17 roof eyebrow, piers & train
            (Vector3 top, float w, float h, float yaw)[] vineDrops =
            {
                (new Vector3(-2.19f, 3.38f, 1.45f), 0.68f, 1.35f,  78f),
                (new Vector3(-2.19f, 3.38f, 2.75f), 0.64f, 1.10f, 102f),
                (new Vector3(-2.19f, 3.38f, 3.45f), 0.78f, 2.15f,  84f),
                (new Vector3(-2.19f, 3.38f, 5.05f), 0.85f, 1.90f,  96f),
                (new Vector3(-2.19f, 3.38f, 7.65f), 0.88f, 1.80f,  82f),
                (new Vector3(-2.19f, 3.38f, 11.4f), 0.90f, 1.95f,  94f),
                (new Vector3( 4.02f, 4.55f, 10.0f), 1.05f, 2.40f, -78f),
                (new Vector3( 4.02f, 4.55f, 18.0f), 1.08f, 2.25f, -96f),
                (new Vector3( 3.92f, 7.10f,  8.6f), 0.95f, 1.55f, -84f),
                (new Vector3( 3.92f, 7.10f, 11.8f), 1.05f, 1.70f, -96f),
                (new Vector3( 4.52f, 7.08f,  6.2f), 0.90f, 1.35f,  15f),
            };
            for (int i = 0; i < vineDrops.Length; i++)
            {
                var (top, w, h, yaw) = vineDrops[i];
                SpawnFoliageCard(parent, $"ivy_vine_{i:00}_a", vineMat,
                    top + Vector3.down * (h * 0.5f), new Vector2(w, h), Quaternion.Euler(0f, yaw, 0f), castShadow: true);
                SpawnFoliageCard(parent, $"ivy_vine_{i:00}_b", vineMat,
                    top + Vector3.down * (h * 0.44f) + new Vector3(0.06f, 0f, 0.14f),
                    new Vector2(w * 0.85f, h * 0.82f), Quaternion.Euler(0f, yaw + 24f, 0f), castShadow: false);
            }

            // D. Foreground Left Planter (Purple salvia, ferns, daisies, hydrangeas seated into soil bed)
            SpawnFloraCluster(parent, "fg_left_salvia", salviaMat,
                new Vector3(-2.22f, 0.96f, 1.65f), 9, 0.44f, 0.68f, 0.72f, rng);
            SpawnFloraCluster(parent, "fg_left_fern_low", fernMat,
                new Vector3(-1.82f, 0.24f, 1.75f), 10, 0.42f, 0.52f, 0.65f, rng);
            SpawnFloraCluster(parent, "fg_left_daisies", daisyMat,
                new Vector3(-1.74f, 0.20f, 2.15f), 9, 0.34f, 0.40f, 0.55f, rng);
            SpawnFloraCluster(parent, "fg_left_hydrangea", hydrangeaMat,
                new Vector3(-2.26f, 1.00f, 5.15f), 10, 0.56f, 0.64f, 0.70f, rng);
            SpawnFloraCluster(parent, "fg_left_planter_greenery", leafDarkMat,
                new Vector3(-2.30f, 0.94f, 3.65f), 12, 0.58f, 0.58f, 0.78f, rng);
            SpawnFloraCluster(parent, "fg_left_planter_greenery_2", leafLightMat,
                new Vector3(-2.32f, 0.98f, 6.20f), 12, 0.68f, 0.66f, 0.85f, rng);

            // E. Foreground Right Verge (Pink echinacea, white daisies, ferns, mossy boulder)
            var boulder = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            boulder.name = "fg_right_mossy_boulder";
            boulder.transform.SetParent(parent, false);
            boulder.transform.position = new Vector3(3.25f, 0.50f, 5.35f);
            boulder.transform.localScale = new Vector3(1.50f, 1.08f, 1.30f);
            UnityEngine.Object.DestroyImmediate(boulder.GetComponent<Collider>());
            var bMat = ValidationUtility.MakeMaterial("mossy_boulder_mat", new Color(0.24f, 0.26f, 0.20f), 0.0f, 0.14f);
            SetNormalMap(bMat, barkNrm, 0.68f);
            boulder.GetComponent<MeshRenderer>().sharedMaterial = bMat;

            SpawnFloraCluster(parent, "fg_right_ferns", fernMat,
                new Vector3(2.85f, 0.44f, 3.05f), 12, 0.72f, 0.68f, 0.95f, rng);
            SpawnFloraCluster(parent, "fg_right_echinacea", echinaceaMat,
                new Vector3(2.58f, 0.40f, 3.65f), 10, 0.58f, 0.54f, 0.78f, rng);
            SpawnFloraCluster(parent, "fg_right_daisies", daisyMat,
                new Vector3(2.45f, 0.30f, 3.20f), 9, 0.46f, 0.44f, 0.60f, rng);
            SpawnFloraCluster(parent, "fg_right_shrub_mid", leafDarkMat,
                new Vector3(3.45f, 0.85f, 6.80f), 14, 1.15f, 1.10f, 1.25f, rng);
            SpawnFloraCluster(parent, "fg_right_shrub_far", leafLightMat,
                new Vector3(3.65f, 0.95f, 10.2f), 14, 1.30f, 1.20f, 1.45f, rng);
        }

        private static void BuildGnarledTree(
            Transform parent, string name, Vector3 basePos,
            Material barkMat, Material leafLight, Material leafDark,
            float trunkHeight, float canopyRadius, float leanX, float leanZ,
            System.Random rng)
        {
            var tree = new GameObject(name);
            tree.transform.SetParent(parent, false);
            tree.transform.position = basePos;

            Vector3 topLocal = new Vector3(leanX, trunkHeight, leanZ);
            Vector3 midLocal = Vector3.Lerp(Vector3.zero, topLocal, 0.52f)
                + new Vector3((float)(rng.NextDouble() - 0.5) * 0.40f, 0.15f, (float)(rng.NextDouble() - 0.5) * 0.35f);

            SpawnTaperedBranch(tree.transform, Vector3.zero, midLocal, canopyRadius * 0.088f, canopyRadius * 0.062f, barkMat);
            SpawnTaperedBranch(tree.transform, midLocal, topLocal, canopyRadius * 0.062f, canopyRadius * 0.036f, barkMat);

            for (int b = 0; b < 3; b++)
            {
                float ang = b * (Mathf.PI * 2f / 3f) + (float)rng.NextDouble() * 0.6f;
                Vector3 end = topLocal + new Vector3(
                    Mathf.Cos(ang) * canopyRadius * 0.54f,
                    canopyRadius * (0.14f + (float)rng.NextDouble() * 0.22f),
                    Mathf.Sin(ang) * canopyRadius * 0.54f);
                SpawnTaperedBranch(tree.transform, topLocal, end, canopyRadius * 0.034f, canopyRadius * 0.011f, barkMat);
            }

            int cardCount = Mathf.RoundToInt(22 + canopyRadius * 6f);
            for (int i = 0; i < cardCount; i++)
            {
                float theta = (float)rng.NextDouble() * Mathf.PI * 2f;
                float phi = (float)(rng.NextDouble() - 0.35) * Mathf.PI * 0.65f;
                float dist = canopyRadius * (0.24f + 0.64f * (float)rng.NextDouble());
                Vector3 offset = new Vector3(
                    Mathf.Cos(theta) * Mathf.Cos(phi) * dist,
                    Mathf.Sin(phi) * dist * 0.62f,
                    Mathf.Sin(theta) * Mathf.Cos(phi) * dist);
                Material m = (offset.y > 0.15f || offset.x > 0.2f || i % 3 == 0) ? leafLight : leafDark;
                float cardSize = canopyRadius * (0.44f + (float)rng.NextDouble() * 0.30f);
                SpawnFoliageCard(tree.transform, $"sprig_{i:00}", m,
                    topLocal + offset,
                    new Vector2(cardSize, cardSize * 0.88f),
                    Quaternion.Euler((float)(rng.NextDouble() * 55 - 27), (float)(rng.NextDouble() * 360), (float)(rng.NextDouble() * 40 - 20)),
                    castShadow: true);
            }
        }

        private static void BuildBranchCluster(
            Transform parent, string name, Vector3 start, Vector3 end,
            Material barkMat, Material leafLight, Material leafDark,
            float radius, float spread, int cards, System.Random rng)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Vector3 mid = Vector3.Lerp(start, end, 0.5f) + new Vector3(0f, 0.35f, 0f);
            SpawnTaperedBranch(go.transform, start, mid, radius, radius * 0.66f, barkMat);
            SpawnTaperedBranch(go.transform, mid, end, radius * 0.66f, radius * 0.22f, barkMat);
            for (int i = 0; i < cards; i++)
            {
                float t = 0.25f + 0.75f * (float)rng.NextDouble();
                Vector3 p = Vector3.Lerp(start, end, t) + new Vector3(
                    (float)(rng.NextDouble() - 0.5) * spread,
                    (float)(rng.NextDouble() - 0.35) * spread * 0.58f,
                    (float)(rng.NextDouble() - 0.5) * spread);
                float sz = 0.85f + (float)rng.NextDouble() * 0.75f;
                SpawnFoliageCard(go.transform, $"leaf_{i:00}", (i % 2 == 0) ? leafLight : leafDark,
                    p, new Vector2(sz, sz * 0.85f),
                    Quaternion.Euler((float)(rng.NextDouble() * 50 - 25), (float)(rng.NextDouble() * 360), (float)(rng.NextDouble() * 40 - 20)),
                    castShadow: true);
            }
        }

        private static void SpawnTaperedBranch(Transform parent, Vector3 a, Vector3 b, float r0, float r1, Material mat)
        {
            Vector3 delta = b - a;
            float len = delta.magnitude;
            if (len < 0.05f) return;

            const int segs = 8;
            var verts = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();
            for (int ring = 0; ring <= 1; ring++)
            {
                float r = ring == 0 ? r0 : r1;
                float y = ring * len;
                for (int i = 0; i <= segs; i++)
                {
                    float ang = i / (float)segs * Mathf.PI * 2f;
                    verts.Add(new Vector3(Mathf.Cos(ang) * r, y, Mathf.Sin(ang) * r));
                    uvs.Add(new Vector2(i / (float)segs, ring));
                }
            }
            int stride = segs + 1;
            for (int i = 0; i < segs; i++)
            {
                int i0 = i, i1 = i + 1, i2 = stride + i, i3 = stride + i + 1;
                tris.Add(i0); tris.Add(i2); tris.Add(i1);
                tris.Add(i1); tris.Add(i2); tris.Add(i3);
            }
            var mesh = new Mesh { name = "tapered_branch" };
            mesh.SetVertices(verts); mesh.SetUVs(0, uvs); mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();

            var go = new GameObject("bark_seg");
            go.transform.SetParent(parent, false);
            // CRITICAL: Use localPosition/localRotation so branches stay attached to their parent tree!
            go.transform.localPosition = a;
            go.transform.localRotation = Quaternion.FromToRotation(Vector3.up, delta / len);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
        }

        private static void SpawnFloraCluster(
            Transform parent, string name, Material mat, Vector3 center,
            int count, float width, float height, float depth, System.Random rng)
        {
            var group = new GameObject(name);
            group.transform.SetParent(parent, false);
            group.transform.position = center;
            for (int i = 0; i < count; i++)
            {
                Vector3 pos = new Vector3(
                    (float)(rng.NextDouble() - 0.5) * width,
                    (float)(rng.NextDouble() - 0.5) * height * 0.25f,
                    (float)(rng.NextDouble() - 0.5) * depth);
                float cw = height * (0.68f + (float)rng.NextDouble() * 0.40f);
                float ch = height * (0.82f + (float)rng.NextDouble() * 0.35f);
                SpawnFoliageCard(group.transform, $"clump_{i}", mat, pos, new Vector2(cw, ch),
                    Quaternion.Euler((float)(rng.NextDouble() * 20 - 10), (float)(rng.NextDouble() * 360), (float)(rng.NextDouble() * 14 - 7)),
                    castShadow: false);
            }
        }

        private static void SpawnFoliageCard(
            Transform parent, string name, Material mat, Vector3 localPos, Vector2 size, Quaternion rot, bool castShadow)
        {
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            q.name = name;
            q.transform.SetParent(parent, false);
            q.transform.localPosition = localPos;
            q.transform.localRotation = rot;
            q.transform.localScale = new Vector3(size.x, size.y, 1f);
            UnityEngine.Object.DestroyImmediate(q.GetComponent<Collider>());
            var mr = q.GetComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = castShadow ? ShadowCastingMode.On : ShadowCastingMode.Off;
        }

        private static void BuildDistantBirdSilhouettes(Transform parent)
        {
            var mesh = new Mesh { name = "soaring_bird_silhouette" };
            mesh.vertices = new[]
            {
                new Vector3( 0.00f,  0.00f,  0.14f),
                new Vector3( 0.00f, -0.02f, -0.18f),
                new Vector3(-0.34f,  0.12f,  0.02f),
                new Vector3(-0.18f,  0.04f, -0.06f),
                new Vector3( 0.34f,  0.12f,  0.02f),
                new Vector3( 0.18f,  0.04f, -0.06f),
            };
            mesh.triangles = new[] { 0, 2, 3, 0, 3, 1, 0, 5, 4, 0, 1, 5 };
            mesh.RecalculateNormals();

            var mat = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { name = "bird_silhouette_mat" };
            mat.SetColor("_BaseColor", new Color(0.14f, 0.13f, 0.12f, 1f));
            mat.SetFloat("_Cull", 0f);

            var rng = new System.Random(521);
            for (int i = 0; i < 16; i++)
            {
                var bird = new GameObject($"bird_silhouette_{i:00}");
                bird.transform.SetParent(parent, false);
                bird.transform.position = new Vector3(
                    Mathf.Lerp(1.6f, 8.6f, (float)rng.NextDouble()),
                    Mathf.Lerp(9.0f, 15.8f, (float)rng.NextDouble()),
                    Mathf.Lerp(26f, 46f, (float)rng.NextDouble()));
                bird.transform.rotation = Quaternion.Euler(
                    (float)(rng.NextDouble() * 34 - 17),
                    (float)(rng.NextDouble() * 140 - 70),
                    (float)(rng.NextDouble() * 44 - 22));
                bird.transform.localScale = Vector3.one * (0.75f + (float)rng.NextDouble() * 0.90f);
                bird.AddComponent<MeshFilter>().sharedMesh = mesh;
                var mr = bird.AddComponent<MeshRenderer>();
                mr.sharedMaterial = mat;
                mr.shadowCastingMode = ShadowCastingMode.Off;
                mr.receiveShadows = false;
            }
        }

        // =========================================================================
        // 3. LIGHTING, VOLUMETRIC SUN SHAFTS, HAZE & ACES POST-PROCESSING
        // =========================================================================

        private static void BuildLightingAndShafts(GameObject root)
        {
            // Exactly 1 Directional shadow caster -> 0 URP additional-light shadow warnings!
            var sun = ValidationUtility.AddDirectionalLight(root, "habitat_ring_sun_key",
                Quaternion.LookRotation(new Vector3(-0.46f, -0.58f, -0.67f).normalized),
                new Color(1.0f, 0.93f, 0.80f), 2.35f, shadows: true, shadowStrength: 0.72f);
            RenderSettings.sun = sun;

            ValidationUtility.AddDirectionalLight(root, "habitat_ring_sky_fill",
                Quaternion.LookRotation(new Vector3(0.45f, -0.65f, 0.61f).normalized),
                new Color(0.76f, 0.86f, 0.96f), 0.48f, shadows: false);

            // Warm non-shadow practical point lights
            ValidationUtility.AddPointLight(root, "a17_sconce_light",
                new Vector3(-2.62f, 2.82f, 4.05f), 4.0f, 1.7f, new Color(1.0f, 0.64f, 0.24f), shadows: false);
            ValidationUtility.AddPointLight(root, "bollard_light_0",
                new Vector3(1.96f, 0.68f, 2.85f), 3.2f, 1.8f, new Color(1.0f, 0.62f, 0.22f), shadows: false);
            ValidationUtility.AddPointLight(root, "bollard_light_1",
                new Vector3(1.96f, 0.68f, 8.85f), 3.2f, 1.8f, new Color(1.0f, 0.62f, 0.22f), shadows: false);
            ValidationUtility.AddPointLight(root, "viaduct_underlight_0",
                new Vector3(4.15f, 4.22f, 10.00f), 8.0f, 3.8f, new Color(1.0f, 0.60f, 0.18f), shadows: false);
            ValidationUtility.AddPointLight(root, "viaduct_underlight_1",
                new Vector3(4.15f, 4.22f, 18.00f), 8.0f, 3.4f, new Color(1.0f, 0.60f, 0.18f), shadows: false);

            // Soft fill near foreground gloved hand & datapad rim
            ValidationUtility.AddPointLight(root, "fg_hand_day_fill",
                HeroCamPos + new Vector3(-0.35f, 0.45f, 0.45f), 2.5f, 0.85f, new Color(0.96f, 0.94f, 0.88f), shadows: false);

            // Warm sunlight shaft slices streaming diagonally from upper curving vault ribs
            var shaftMat = ValidationVolumetrics.CreateSunShaftAdditiveMaterial();
            Vector3 shaftDir = new Vector3(-0.56f, -0.78f, -0.26f).normalized;
            ValidationVolumetrics.BuildSunShaftSlices(root.transform, "vault_sun_shaft_0",
                new Bounds(new Vector3(5.8f, 15.8f, 26.0f), new Vector3(4.0f, 4.0f, 9.0f)),
                shaftDir, 20.0f, 0.088f, shaftMat);
            ValidationVolumetrics.BuildSunShaftSlices(root.transform, "vault_sun_shaft_1",
                new Bounds(new Vector3(7.0f, 18.2f, 40.0f), new Vector3(4.8f, 4.5f, 11.0f)),
                shaftDir, 24.0f, 0.080f, shaftMat);
            ValidationVolumetrics.BuildSunShaftSlices(root.transform, "vault_sun_shaft_2",
                new Bounds(new Vector3(4.4f, 20.4f, 54.0f), new Vector3(4.8f, 4.5f, 12.0f)),
                shaftDir, 24.0f, 0.072f, shaftMat);

            // Soft sunlit aerial haze cards softening the distant curving habitat ring
            var hazeTex = ValidationVolumetrics.CreateHazeAlphaTexture(256, 937);
            ValidationVolumetrics.CreateAtmosphericHazeCard(root.transform, "ring_haze_near",
                new Vector3(-1.2f, 7.5f, 42.0f), HeroCamPos, new Vector2(36f, 24f),
                new Color(0.95f, 0.89f, 0.72f, 0.16f), hazeTex);
            ValidationVolumetrics.CreateAtmosphericHazeCard(root.transform, "ring_haze_far",
                new Vector3(-3.0f, 14.5f, 68.0f), HeroCamPos, new Vector2(54f, 36f),
                new Color(0.98f, 0.93f, 0.80f, 0.24f), hazeTex);
        }

        private static void BuildPostProcessing(GameObject root)
        {
            var profile = ReferenceLookdev.CreateProfile(root, "scene05_habitat_ring", priority: 24f,
                exposure: 0.12f, contrast: 10f, saturation: 5f);
            ReferenceLookdev.AddBloom(profile, threshold: 1.18f, intensity: 0.22f, scatter: 0.54f);
            ReferenceLookdev.AddFilm(profile, vignetteIntensity: 0.14f, vignetteSmoothness: 0.58f, grainIntensity: 0.05f);
        }

        // =========================================================================
        // 4. FOREGROUND SHARED EVA DATAPAD & GLOVED RIGHT HAND
        // =========================================================================

        private static GameObject MountForegroundDatapadAndHand(
            Transform parent,
            Transform cam,
            out GameObject datapad,
            out GameObject gripHand)
        {
            var rig = new GameObject("foreground_datapad_hand_rig");
            rig.transform.SetParent(parent, false);
            rig.transform.position = Vector3.zero;
            rig.transform.rotation = Quaternion.identity;

            // Lower-right foreground matching references/05-Habitat-Ring.png
            Vector3 padWorldPos = cam.TransformPoint(new Vector3(0.215f, -0.135f, 0.54f));
            Quaternion padWorldRot = cam.rotation * Quaternion.Euler(5f, 162f, 9f);
            datapad = SharedEvaTools.MountDatapad(rig.transform, padWorldPos, padWorldRot);

            // Grip the datapad's RIGHT bezel/back edge so curled fingers wrap BEHIND the back
            // of the chassis (zero fingers obstructing the amber orbital schematic!).
            Vector3 padScreenOut = datapad.transform.forward;
            Vector3 padBack = -padScreenOut;
            Vector3 padRightEdge = -datapad.transform.right;
            Vector3 padUp = datapad.transform.up;

            Vector3 gripEdgeWorld = datapad.transform.TransformPoint(new Vector3(-0.084f, -0.012f, -0.026f));
            Vector3 fingerForward = (padBack * 0.74f + padUp * 0.40f - padRightEdge * 0.54f).normalized;
            Vector3 dorsalUp = (padRightEdge * 0.86f + padScreenOut * 0.42f - padUp * 0.28f).normalized;
            Quaternion handRot = Quaternion.LookRotation(fingerForward, dorsalUp);

            gripHand = SharedEvaTools.MountHandPose("eva_gloved_hand_grip_right", "RIGHT",
                rig.transform, gripEdgeWorld, handRot, SharedEvaHands.LeftRailCenter);

            return rig;
        }

        // =========================================================================
        // 5. MATERIAL PIPELINE & PROCEDURAL TEXTURE GENERATORS
        // =========================================================================

        private sealed class Scene05MaterialPipeline
        {
            private readonly Texture2D concreteAlb;
            private readonly Texture2D concreteNrm;
            private readonly Texture2D pavingAlb;
            private readonly Texture2D pavingNrm;
            private readonly Texture2D woodAlb;
            private readonly Texture2D woodNrm;
            private readonly Texture2D brushedAlb;
            private readonly Texture2D brushedNrm;
            private readonly Texture2D rustAlb;
            private readonly Texture2D rustNrm;
            private readonly Texture2D a17Tex;
            private readonly Dictionary<string, Material> cache = new Dictionary<string, Material>();

            public Scene05MaterialPipeline()
            {
                concreteAlb = ValidationMaterials.CreateWeatheredPaintAlbedo(
                    512, new Color(0.76f, 0.75f, 0.71f), new Color(0.42f, 0.41f, 0.36f), 211, 0.54f);
                concreteNrm = CreateHeightNormal(512, 211, 0.58f, xInAlpha: true);

                pavingAlb = ValidationMaterials.CreateWeatheredPaintAlbedo(
                    512, new Color(0.72f, 0.70f, 0.64f), new Color(0.36f, 0.36f, 0.28f), 223, 0.54f);
                pavingNrm = CreateHeightNormal(512, 223, 0.55f, xInAlpha: true);

                woodAlb = CreateWoodAlbedo(256, 229);
                woodNrm = CreateHeightNormal(256, 229, 0.75f, xInAlpha: true);

                brushedAlb = ValidationMaterials.CreateBrushedMetalAlbedo(
                    256, new Color(0.86f, 0.87f, 0.88f), new Color(0.46f, 0.47f, 0.46f), 233);
                brushedNrm = CreateHeightNormal(256, 233, 0.45f, xInAlpha: true);

                rustAlb = ValidationMaterials.CreateGrimeDripAlbedo(
                    "scene05_rust", new Color(0.38f, 0.28f, 0.22f), 239, 0.45f, 0.72f);
                rustNrm = CreateHeightNormal(256, 239, 0.80f, xInAlpha: true);

                a17Tex = CreateA17StencilTexture(512, 256);
            }

            public void ApplyA17StencilSign(GameObject a17Group)
            {
                foreach (var mr in a17Group.GetComponentsInChildren<MeshRenderer>(true))
                {
                    var filter = mr.GetComponent<MeshFilter>();
                    if (filter != null && filter.sharedMesh != null)
                    {
                        var mesh = UnityEngine.Object.Instantiate(filter.sharedMesh);
                        var verts = mesh.vertices;
                        var norms = mesh.normals;
                        Bounds b = mesh.bounds;
                        var uv = new Vector2[verts.Length];
                        for (int i = 0; i < verts.Length; i++)
                        {
                            Vector3 n = i < norms.Length ? norms[i] : Vector3.right;
                            if (n.x < -0.5f)
                            {
                                float u = 1f - Mathf.InverseLerp(b.min.z, b.max.z, verts[i].z);
                                float v = Mathf.InverseLerp(b.min.y, b.max.y, verts[i].y);
                                uv[i] = new Vector2(u, v);
                            }
                            else
                            {
                                uv[i] = new Vector2(0.05f, 0.05f);
                            }
                        }
                        mesh.uv = uv;
                        filter.sharedMesh = mesh;
                    }
                    var mat = MakeLitPbr("a17_sign_stencil_mat", a17Tex, concreteNrm, null, 0.05f, 0.24f, 0.22f);
                    mr.sharedMaterial = mat;
                }
            }

            public void ApplyToHierarchy(GameObject root, BoxProjection boxUv, bool worldContinuous, bool isHeroBicycle)
            {
                foreach (var mr in root.GetComponentsInChildren<MeshRenderer>(true))
                {
                    if (!mr.enabled) continue;
                    string rname = mr.name.ToLowerInvariant();
                    if (rname.Contains("a17_sign_band")) continue;

                    var srcMats = mr.sharedMaterials;
                    if (srcMats == null || srcMats.Length == 0) continue;
                    var dstMats = new Material[srcMats.Length];
                    bool isGlass = false;
                    float uvScale = 0.38f;
                    bool keepAuthoredUv = isHeroBicycle || rname.Contains("train") || rname.Contains("bench")
                        || rname.Contains("bollard") || rname.Contains("drain") || rname.Contains("sconce");

                    for (int i = 0; i < srcMats.Length; i++)
                    {
                        Material src = srcMats[i];
                        if (src == null) continue;
                        string mname = src.name.ToLowerInvariant();
                        Color baseCol = ReadBaseColor(src, new Color(0.6f, 0.6f, 0.6f));

                        if (mname.Contains("vault_glazing"))
                        {
                            isGlass = true;
                            dstMats[i] = GetCached("vault_glass", () =>
                            {
                                var m = MakeTransparentLit("vault_glazing_clear",
                                    new Color(0.95f, 0.96f, 0.90f, 0.14f), 0.02f, 0.92f);
                                m.SetFloat("_Cull", 0f);
                                return m;
                            });
                            continue;
                        }
                        if (mname.Contains("residence_window_glass") || mname.Contains("train_window_glass"))
                        {
                            isGlass = true;
                            bool isTrain = mname.Contains("train");
                            dstMats[i] = GetCached(isTrain ? "train_glass" : "res_glass", () =>
                                MakeTransparentLit(isTrain ? "train_glass" : "res_glass",
                                    isTrain ? new Color(0.08f, 0.11f, 0.14f, 0.78f) : new Color(0.14f, 0.19f, 0.22f, 0.56f),
                                    0.18f, 0.92f));
                            continue;
                        }
                        if (mname.Contains("emissive") || mname.Contains("warm") || mname.Contains("sconce_globe")
                            || mname.Contains("bollard_lamp") || mname.Contains("underlight_lens"))
                        {
                            dstMats[i] = GetCached(mname, () =>
                            {
                                var m = ValidationUtility.MakeMaterial(mname + "_hdr",
                                    new Color(1.0f, 0.72f, 0.30f), 0.0f, 0.85f);
                                m.EnableKeyword("_EMISSION");
                                m.SetColor("_EmissionColor", new Color(4.6f, 2.3f, 0.52f));
                                return m;
                            });
                            continue;
                        }

                        if (mname.Contains("slab_damp"))
                        {
                            uvScale = 0.55f;
                            dstMats[i] = GetCached("slab_damp", () =>
                                Tint(MakeLitPbr("slab_damp_pbr", pavingAlb, pavingNrm, null, 0.04f, 0.74f, 0.26f),
                                    new Color(0.54f, 0.52f, 0.47f)));
                        }
                        else if (mname.Contains("slab_mossy"))
                        {
                            uvScale = 0.55f;
                            dstMats[i] = GetCached("slab_mossy", () =>
                                Tint(MakeLitPbr("slab_mossy_pbr", pavingAlb, pavingNrm, null, 0.0f, 0.26f, 0.32f),
                                    new Color(0.42f, 0.47f, 0.31f)));
                        }
                        else if (mname.Contains("slab_dry"))
                        {
                            uvScale = 0.55f;
                            dstMats[i] = GetCached("slab_dry", () =>
                                Tint(MakeLitPbr("slab_dry_pbr", pavingAlb, pavingNrm, null, 0.0f, 0.30f, 0.28f),
                                    new Color(0.76f, 0.72f, 0.65f)));
                        }
                        else if (mname.Contains("concrete") || mname.Contains("subbase"))
                        {
                            uvScale = 0.32f;
                            Color c = mname.Contains("coping")
                                ? new Color(0.68f, 0.66f, 0.62f)
                                : mname.Contains("pier") ? new Color(0.66f, 0.64f, 0.60f)
                                : new Color(0.75f, 0.73f, 0.68f);
                            dstMats[i] = GetCached("conc_" + mname, () =>
                                Tint(MakeLitPbr("conc_" + mname, concreteAlb, concreteNrm, null, 0.0f, 0.20f, 0.28f), c));
                        }
                        else if (mname.Contains("wood"))
                        {
                            uvScale = 1.1f;
                            dstMats[i] = GetCached("wood_mat", () =>
                                Tint(MakeLitPbr("wood_mat", woodAlb, woodNrm, null, 0.0f, 0.24f, 0.42f),
                                    new Color(0.68f, 0.52f, 0.36f)));
                        }
                        else if (mname.Contains("rust") || mname.Contains("grate") || mname.Contains("basket_wire"))
                        {
                            uvScale = 1.4f;
                            dstMats[i] = GetCached("rust_" + mname, () =>
                                Tint(MakeLitPbr("rust_" + mname, rustAlb, rustNrm, null, 0.70f, 0.32f, 0.48f),
                                    mname.Contains("basket") ? new Color(0.64f, 0.58f, 0.52f) : new Color(0.56f, 0.44f, 0.36f)));
                        }
                        else if (mname.Contains("train_stripe_ochre"))
                        {
                            dstMats[i] = GetCached("train_ochre", () =>
                                Tint(MakeLitPbr("train_ochre", concreteAlb, brushedNrm, null, 0.14f, 0.42f, 0.25f),
                                    new Color(0.86f, 0.52f, 0.12f)));
                        }
                        else if (mname.Contains("train_body_ivory"))
                        {
                            dstMats[i] = GetCached("train_ivory", () =>
                                Tint(MakeLitPbr("train_ivory", concreteAlb, brushedNrm, null, 0.20f, 0.44f, 0.28f),
                                    new Color(0.82f, 0.79f, 0.72f)));
                        }
                        else if (mname.Contains("bike_frame_blue"))
                        {
                            dstMats[i] = GetCached("bike_blue", () =>
                                Tint(MakeLitPbr("bike_blue", brushedAlb, brushedNrm, null, 0.28f, 0.52f, 0.25f),
                                    new Color(0.22f, 0.42f, 0.58f)));
                        }
                        else if (mname.Contains("bike_saddle_leather"))
                        {
                            dstMats[i] = GetCached("bike_leather", () =>
                                Tint(MakeLitPbr("bike_leather", woodAlb, woodNrm, null, 0.0f, 0.32f, 0.40f),
                                    new Color(0.52f, 0.28f, 0.15f)));
                        }
                        else if (mname.Contains("vault_steel"))
                        {
                            uvScale = 0.28f;
                            bool dark = mname.Contains("dark");
                            dstMats[i] = GetCached(dark ? "vault_dark" : "vault_steel", () =>
                                Tint(MakeLitPbr(dark ? "vault_dark" : "vault_steel", brushedAlb, brushedNrm, null, 0.66f, 0.42f, 0.35f),
                                    dark ? new Color(0.42f, 0.41f, 0.38f) : new Color(0.64f, 0.61f, 0.55f)));
                        }
                        else if (mname.Contains("chrome") || mname.Contains("rail_steel"))
                        {
                            dstMats[i] = GetCached("chrome_" + mname, () =>
                                Tint(MakeLitPbr("chrome_" + mname, brushedAlb, brushedNrm, null, 0.86f, 0.68f, 0.22f),
                                    new Color(0.82f, 0.84f, 0.86f)));
                        }
                        else if (mname.Contains("tire") || mname.Contains("soil") || mname.Contains("interior"))
                        {
                            dstMats[i] = GetCached("matte_" + mname, () =>
                                ValidationUtility.MakeMaterial("matte_" + mname, baseCol, 0.02f, 0.14f));
                        }
                        else
                        {
                            dstMats[i] = GetCached("gen_" + mname, () =>
                                Tint(MakeLitPbr("gen_" + mname, brushedAlb, brushedNrm, null, 0.42f, 0.34f, 0.25f), baseCol));
                        }
                    }

                    mr.sharedMaterials = dstMats;
                    if (isGlass)
                    {
                        mr.shadowCastingMode = ShadowCastingMode.Off;
                        mr.receiveShadows = false;
                    }
                    else if (!keepAuthoredUv && worldContinuous)
                    {
                        BoxProjection.ApplyWorld(mr, uvScale);
                    }
                    else if (!keepAuthoredUv && boxUv != null)
                    {
                        boxUv.ApplyLocal(mr, uvScale);
                    }
                }
            }

            private Material GetCached(string key, Func<Material> create)
            {
                if (!cache.TryGetValue(key, out Material mat))
                {
                    mat = create();
                    cache.Add(key, mat);
                }
                return mat;
            }

            private static Material Tint(Material m, Color c)
            {
                SetBaseColor(m, c);
                return m;
            }
        }

        private static void BuildRightParkEmbankment(Transform parent)
        {
            // Continuous curving lush earth/moss ground strip under & behind the right viaduct piers
            var grassTex = ValidationMaterials.CreateWeatheredPaintAlbedo(
                512, new Color(0.14f, 0.21f, 0.08f), new Color(0.07f, 0.11f, 0.04f), 641, 0.72f);
            var grassNrm = CreateHeightNormal(256, 643, 0.9f, xInAlpha: true);
            var grassMat = MakeLitPbr("park_embankment_moss_mat", grassTex, grassNrm, null, 0.0f, 0.08f, 0.45f);
            grassMat.SetFloat("_EnvironmentReflections", 0f);
            grassMat.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF");

            const int segs = 28;
            var verts = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();
            for (int i = 0; i <= segs; i++)
            {
                float s = -6.0f + i * 4.5f;
                Quaternion rot = RingChordRotation(s, 4.5f, out Vector3 p0);
                Quaternion wf = rot * Quaternion.Euler(0f, 180f, 0f);
                Vector3 inner = p0 + wf * new Vector3(2.35f, -0.05f, 0f);
                Vector3 mid   = p0 + wf * new Vector3(6.80f, -0.10f, 0f);
                Vector3 outer = p0 + wf * new Vector3(15.5f,  2.20f, 0f);
                verts.Add(inner); verts.Add(mid); verts.Add(outer);
                float v = i * 0.4f;
                uvs.Add(new Vector2(0f, v)); uvs.Add(new Vector2(1.2f, v)); uvs.Add(new Vector2(3.2f, v));
            }
            for (int i = 0; i < segs; i++)
            {
                int r0 = i * 3, r1 = (i + 1) * 3;
                tris.Add(r0); tris.Add(r1); tris.Add(r0 + 1);
                tris.Add(r0 + 1); tris.Add(r1); tris.Add(r1 + 1);
                tris.Add(r0 + 1); tris.Add(r1 + 1); tris.Add(r0 + 2);
                tris.Add(r0 + 2); tris.Add(r1 + 1); tris.Add(r1 + 2);
            }
            var mesh = new Mesh { name = "park_embankment_ground" };
            mesh.SetVertices(verts); mesh.SetUVs(0, uvs); mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            var go = new GameObject("procedural_right_park_embankment");
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = grassMat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
        }

        private static Material MakeAlphaCutoutLit(string name, Texture2D tex, float smoothness)
        {
            var m = ValidationUtility.MakeMaterial(name, Color.white, 0.0f, Mathf.Min(smoothness, 0.04f));
            m.SetTexture("_BaseMap", tex);
            m.SetFloat("_AlphaClip", 1f);
            m.SetFloat("_Cutoff", 0.42f);
            m.SetFloat("_Cull", 0f);
            m.SetFloat("_SpecularHighlights", 0f);
            m.SetFloat("_EnvironmentReflections", 0f);
            m.EnableKeyword("_ALPHATEST_ON");
            m.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
            m.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF");
            m.renderQueue = (int)RenderQueue.AlphaTest;
            m.SetOverrideTag("RenderType", "TransparentCutout");
            return m;
        }

        private static Texture2D CreateHeightNormal(int size, int seed, float strength, bool xInAlpha)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true, true) { wrapMode = TextureWrapMode.Repeat };
            var h = new float[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float u = x / (float)size, v = y / (float)size;
                h[y * size + x] = Fbm01(u * 2f, v * 2f, seed) * 0.55f
                    + TileableNoise(u * 40f, v * 40f, 40, 40, seed + 17) * 0.45f;
            }
            BakeNormalMap(tex, h, strength, xInAlpha);
            return tex;
        }

        private static Texture2D CreateWoodAlbedo(int size, int seed)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true, false) { wrapMode = TextureWrapMode.Repeat };
            var px = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float u = x / (float)size, v = y / (float)size;
                float grain = Mathf.Sin((v * 26f + Fbm01(u * 2f, v * 2f, seed) * 4.5f) * Mathf.PI) * 0.5f + 0.5f;
                float dirt = Fbm01(u, v, seed + 9);
                Color c = Color.Lerp(new Color(0.30f, 0.20f, 0.12f), new Color(0.58f, 0.42f, 0.26f), grain * 0.65f + (1f - dirt) * 0.35f);
                px[y * size + x] = c;
            }
            tex.SetPixels32(px); tex.Apply(true, false);
            return tex;
        }

        private static Texture2D CreateSingleLeafTexture(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float u = (x / (float)(size - 1) - 0.5f) * 2f;
                float v = (y / (float)(size - 1) - 0.5f) * 2f;
                float w = Mathf.Max(0f, (1f - Mathf.Abs(v)) * 0.72f);
                float a = Mathf.Abs(u) < w && Mathf.Abs(v) < 0.92f ? 1f : 0f;
                px[y * size + x] = new Color(1f, 1f, 1f, a);
            }
            tex.SetPixels32(px); tex.Apply(true, false);
            return tex;
        }

        private static Texture2D CreateAeratedWaterTexture(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true, false) { wrapMode = TextureWrapMode.Repeat };
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float u = x / (float)(w - 1), v = y / (float)(h - 1);
                float streak = Fbm01(u * 8f, v * 1.4f, 881);
                float ripple = Mathf.Sin((u * 14f + v * 4f) * Mathf.PI) * 0.5f + 0.5f;
                float foam = SmoothRange(0.50f, 0.96f, v) * 0.30f + SmoothRange(0.58f, 0.90f, streak) * 0.42f + ripple * 0.14f;
                float a = Mathf.Clamp01(0.18f + foam * 0.54f);
                px[y * w + x] = new Color(0.86f, 0.95f, 0.99f, a);
            }
            tex.SetPixels32(px); tex.Apply(true, false);
            return tex;
        }

        private static Texture2D CreatePuddleAlphaTexture(int w, int h, int seed)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float u = x / (float)(w - 1), v = y / (float)(h - 1);
                float dx = (u - 0.5f) * 2.0f, dy = (v - 0.5f) * 2.0f;
                float n = Fbm01(u * 3.0f, v * 3.0f, seed);
                float edge = 1f - SmoothRange(0.32f, 0.96f, Mathf.Sqrt(dx * dx + dy * dy) - (n - 0.5f) * 0.52f);
                float a = Mathf.Clamp01(edge * 0.72f);
                px[y * w + x] = new Color(0.34f, 0.35f, 0.31f, a);
            }
            tex.SetPixels32(px); tex.Apply(true, false);
            return tex;
        }

        private static Texture2D CreateWaterRippleNormal(int size, int seed, float strength, bool xInAlpha)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true, true) { wrapMode = TextureWrapMode.Repeat };
            var h = new float[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float u = x / (float)size, v = y / (float)size;
                h[y * size + x] = Fbm01(u * 4f, v * 4f, seed) * 0.45f
                    + Mathf.Sin((u * 18f + v * 10f) * Mathf.PI) * 0.12f;
            }
            BakeNormalMap(tex, h, strength, xInAlpha);
            return tex;
        }

        private static Texture2D CreateConcentricRippleTexture(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = (x / (float)(size - 1) - 0.5f) * 2f;
                float dy = (y / (float)(size - 1) - 0.5f) * 2f;
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                float rings = Mathf.Pow(Mathf.Abs(Mathf.Sin(r * 22f)), 10f) * (1f - SmoothRange(0.25f, 0.96f, r));
                float core = Mathf.Exp(-r * r * 28f) * 0.85f;
                float a = Mathf.Clamp01(rings * 0.70f + core);
                px[y * size + x] = new Color(1f, 1f, 1f, a);
            }
            tex.SetPixels32(px); tex.Apply(true, false);
            return tex;
        }

        private static Texture2D CreateLeafSprigTexture(int size, Color cDark, Color cLight, int seed)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[size * size];
            var rng = new System.Random(seed);
            var leaves = new List<(Vector2 c, float rx, float ry, float ang, float shade)>();
            for (int i = 0; i < 64; i++)
            {
                float a = (float)rng.NextDouble() * Mathf.PI * 2f;
                float rad = Mathf.Sqrt((float)rng.NextDouble()) * 0.39f;
                leaves.Add((new Vector2(0.5f + Mathf.Cos(a) * rad, 0.5f + Mathf.Sin(a) * rad),
                    0.048f + (float)rng.NextDouble() * 0.044f,
                    0.022f + (float)rng.NextDouble() * 0.024f,
                    (float)rng.NextDouble() * Mathf.PI,
                    (float)rng.NextDouble()));
            }
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float u = x / (float)(size - 1), v = y / (float)(size - 1);
                float alpha = 0f;
                Color col = cDark;
                foreach (var lf in leaves)
                {
                    float dx = u - lf.c.x, dy = v - lf.c.y;
                    float ca = Mathf.Cos(lf.ang), sa = Mathf.Sin(lf.ang);
                    float lx = (dx * ca + dy * sa) / lf.rx;
                    float ly = (-dx * sa + dy * ca) / lf.ry;
                    float tipPinch = Mathf.Lerp(1.0f, 0.14f, Mathf.Abs(lx));
                    if (Mathf.Abs(lx) < 1.0f && Mathf.Abs(ly) < tipPinch)
                    {
                        alpha = 1f;
                        col = Color.Lerp(cDark, cLight, Mathf.Clamp01(lf.shade * 0.65f + (1f - Mathf.Abs(lx)) * 0.35f));
                    }
                }
                px[y * size + x] = new Color(col.r, col.g, col.b, alpha);
            }
            tex.SetPixels32(px); tex.Apply(true, false);
            return tex;
        }

        private static Texture2D CreateFernFrondTexture(int size, Color cDark, Color cLight, int seed)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float u = x / (float)(size - 1), v = y / (float)(size - 1);
                float stem = Mathf.Abs(u - 0.5f);
                float envelope = Mathf.Sin(v * Mathf.PI) * 0.42f * (1f - v * 0.35f);
                float leaflet = Mathf.Sin((v * 22f - stem * 8f) * Mathf.PI);
                float mask = (stem < envelope && leaflet > -0.15f) || (stem < 0.014f && v < 0.96f) ? 1f : 0f;
                Color c = Color.Lerp(cDark, cLight, Mathf.Clamp01(v * 0.6f + (1f - stem / Mathf.Max(0.02f, envelope)) * 0.4f));
                px[y * size + x] = new Color(c.r, c.g, c.b, mask);
            }
            tex.SetPixels32(px); tex.Apply(true, false);
            return tex;
        }

        private static Texture2D CreateVineStripTexture(int w, int h, int seed)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[w * h];
            var rng = new System.Random(seed);
            var stems = new List<(float bx, float len, float phase)>();
            var leaves = new List<(Vector2 c, float rx, float ry, float ang, float s)>();
            for (int strand = 0; strand < 4; strand++)
            {
                float bx = 0.2f + strand * 0.2f;
                float len = 0.68f + (float)rng.NextDouble() * 0.29f;
                float phase = strand * 1.4f;
                stems.Add((bx, len, phase));
                for (int k = 0; k < 28; k++)
                {
                    float t = k / 27f;
                    float py = 0.98f - t * len;
                    float pxPos = bx + Mathf.Sin(t * 9f + phase) * 0.055f + (float)(rng.NextDouble() - 0.5) * 0.065f;
                    leaves.Add((new Vector2(pxPos, py),
                        0.044f + (float)rng.NextDouble() * 0.026f,
                        0.024f + (float)rng.NextDouble() * 0.016f,
                        (float)(rng.NextDouble() * 1.6 - 0.8),
                        (float)rng.NextDouble()));
                }
            }
            Color stemCol = new Color(0.06f, 0.05f, 0.03f);
            Color cDark = new Color(0.03f, 0.11f, 0.02f), cLight = new Color(0.16f, 0.30f, 0.05f);
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float u = x / (float)(w - 1), v = y / (float)(h - 1);
                float a = 0f;
                Color c = cDark;
                foreach (var st in stems)
                {
                    float t = (0.98f - v) / st.len;
                    if (t >= 0f && t <= 1f)
                    {
                        float sx = st.bx + Mathf.Sin(t * 9f + st.phase) * 0.055f;
                        if (Mathf.Abs(u - sx) < 0.010f)
                        {
                            a = 1f;
                            c = stemCol;
                        }
                    }
                }
                foreach (var lf in leaves)
                {
                    float dx = (u - lf.c.x), dy = (v - lf.c.y) * (h / (float)w);
                    float ca = Mathf.Cos(lf.ang), sa = Mathf.Sin(lf.ang);
                    float lx = (dx * ca + dy * sa) / lf.rx;
                    float ly = (-dx * sa + dy * ca) / lf.ry;
                    float pinch = Mathf.Lerp(1.0f, 0.12f, Mathf.Abs(lx));
                    if (Mathf.Abs(lx) < 1.0f && Mathf.Abs(ly) < pinch)
                    {
                        a = 1f;
                        c = Color.Lerp(cDark, cLight, lf.s);
                    }
                }
                px[y * w + x] = new Color(c.r, c.g, c.b, a);
            }
            tex.SetPixels32(px); tex.Apply(true, false);
            return tex;
        }

        private static Texture2D CreateFlowerClusterTexture(int size, Color petalCol, bool spike, int seed)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[size * size];
            var rng = new System.Random(seed);
            var blooms = new List<(Vector2 c, float r, float s)>();
            if (spike)
            {
                for (int sp = 0; sp < 5; sp++)
                {
                    float bx = 0.22f + sp * 0.14f + (float)(rng.NextDouble() - 0.5) * 0.04f;
                    for (int k = 0; k < 14; k++)
                    {
                        float t = k / 13f;
                        blooms.Add((new Vector2(bx + (float)(rng.NextDouble() - 0.5) * 0.04f, 0.25f + t * 0.65f),
                            0.038f * (1f - t * 0.35f), t));
                    }
                }
            }
            else
            {
                for (int k = 0; k < 38; k++)
                {
                    float ang = (float)rng.NextDouble() * Mathf.PI * 2f;
                    float rad = Mathf.Sqrt((float)rng.NextDouble()) * 0.34f;
                    blooms.Add((new Vector2(0.5f + Mathf.Cos(ang) * rad, 0.55f + Mathf.Sin(ang) * rad * 0.85f),
                        0.052f + (float)rng.NextDouble() * 0.028f, (float)rng.NextDouble()));
                }
            }
            Color green = new Color(0.08f, 0.16f, 0.04f);
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float u = x / (float)(size - 1), v = y / (float)(size - 1);
                float a = 0f;
                Color c = green;
                if (v < 0.36f && Mathf.Abs(u - 0.5f) < 0.35f && Mathf.Sin(u * 40f) > 0.2f)
                {
                    a = 1f;
                    c = green * (0.85f + v);
                }
                foreach (var bl in blooms)
                {
                    float dx = u - bl.c.x, dy = v - bl.c.y;
                    if (dx * dx + dy * dy < bl.r * bl.r)
                    {
                        a = 1f;
                        c = Color.Lerp(petalCol * 0.65f, Color.Lerp(petalCol, Color.white, 0.20f), bl.s);
                    }
                }
                px[y * size + x] = new Color(c.r, c.g, c.b, a);
            }
            tex.SetPixels32(px); tex.Apply(true, false);
            return tex;
        }

        private static Texture2D CreateDaisyClusterTexture(int size, Color petalCol, int seed)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[size * size];
            var rng = new System.Random(seed);
            var centers = new List<(Vector2 c, float r)>();
            for (int i = 0; i < 9; i++)
                centers.Add((new Vector2(0.18f + (float)rng.NextDouble() * 0.64f, 0.28f + (float)rng.NextDouble() * 0.56f),
                    0.075f + (float)rng.NextDouble() * 0.032f));

            Color leaf = new Color(0.09f, 0.18f, 0.045f);
            Color gold = new Color(0.84f, 0.58f, 0.14f);
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float u = x / (float)(size - 1), v = y / (float)(size - 1);
                float a = 0f;
                Color c = leaf;
                foreach (var f in centers)
                {
                    float dx = u - f.c.x, dy = v - f.c.y;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    if (Mathf.Abs(dx) < 0.012f && v < f.c.y && v > 0.04f) { a = 1f; c = leaf; }
                    if (dist < f.r * 0.38f) { a = 1f; c = gold; }
                    else if (dist < f.r)
                    {
                        float ang = Mathf.Atan2(dy, dx);
                        if (Mathf.Abs(Mathf.Cos(ang * 5f)) > 0.35f) { a = 1f; c = petalCol; }
                    }
                }
                px[y * size + x] = new Color(c.r, c.g, c.b, a);
            }
            tex.SetPixels32(px); tex.Apply(true, false);
            return tex;
        }

        private static Texture2D CreateA17StencilTexture(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true, false) { name = "a17_ochre_stencil_tex" };
            var px = new Color32[w * h];
            Color ochre = new Color(0.70f, 0.46f, 0.14f);
            Color grime = new Color(0.32f, 0.25f, 0.17f);
            Color ink = new Color(0.12f, 0.11f, 0.10f);

            string[] glyphA = { "01110", "10001", "10001", "11111", "10001", "10001", "10001" };
            string[] glyphD = { "00000", "00000", "00000", "11111", "00000", "00000", "00000" };
            string[] glyph1 = { "00100", "01100", "00100", "00100", "00100", "00100", "01110" };
            string[] glyph7 = { "11111", "00001", "00010", "00100", "01000", "01000", "01000" };
            string[][] word = { glyphA, glyphD, glyph1, glyph7 };

            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float u = x / (float)(w - 1), v = y / (float)(h - 1);
                float n = Fbm01(u * 4f, v * 4f, 307);
                Color c = Color.Lerp(ochre, grime, SmoothRange(0.55f, 0.92f, n) * 0.56f);

                int gxStart = 96;
                int gyStart = 64;
                int cell = 16;
                int stride = 6 * cell;
                int localY = (h - 1 - y) - gyStart;
                if (localY >= 0 && localY < 7 * cell)
                {
                    int row = localY / cell;
                    int relX = x - gxStart;
                    if (relX >= 0 && relX < 4 * stride)
                    {
                        int gi = relX / stride;
                        int cx = (relX % stride) / cell;
                        if (cx < 5 && word[gi][row][cx] == '1')
                        {
                            float chip = SmoothRange(0.72f, 0.90f, TileableNoise(u * 38f, v * 38f, 38, 38, 311));
                            c = Color.Lerp(ink, c, chip * 0.35f);
                        }
                    }
                }
                px[y * w + x] = new Color(c.r, c.g, c.b, 1f);
            }
            tex.SetPixels32(px); tex.Apply(true, false);
            return tex;
        }
    }
}
