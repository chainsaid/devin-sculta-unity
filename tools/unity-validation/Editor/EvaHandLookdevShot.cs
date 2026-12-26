using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace DeepOrbitValidation
{
    public static class EvaHandLookdevShot
    {
        private const int Width = 1600;
        private const int Height = 1000;

        // Canonical grip cylinder targets mapped from Sculta (sx, sy, sz) -> Unity (-sx, sz, -sy):
        //   Left  Sculta (0, -0.140, -0.026) r=0.021 -> Unity (0, -0.026, +0.140)
        //   Right Sculta (0, -0.142, -0.026) r=0.019 -> Unity (0, -0.026, +0.142)
        private static readonly Vector3 LeftRailCenter = new Vector3(0f, -0.026f, 0.140f);
        private const float LeftRailRadius = 0.021f;
        private static readonly Vector3 RightToolCenter = new Vector3(0f, -0.026f, 0.142f);
        private const float RightToolRadius = 0.019f;

        private sealed class HandMaterialLibrary
        {
            public ValidationProceduralAgingUtility.ProceduralWeatheringSet SuitFabric;
            public ValidationProceduralAgingUtility.ProceduralWeatheringSet SuitShadow;
            public ValidationProceduralAgingUtility.ProceduralWeatheringSet Quilt;
            public ValidationProceduralAgingUtility.ProceduralWeatheringSet OrangeBand;
            public ValidationProceduralAgingUtility.ProceduralWeatheringSet WristBlue;
            public ValidationProceduralAgingUtility.ProceduralWeatheringSet WristDark;
            public ValidationProceduralAgingUtility.ProceduralWeatheringSet LatchSteel;
            public ValidationProceduralAgingUtility.ProceduralWeatheringSet GripRubber;
            public ValidationProceduralAgingUtility.ProceduralWeatheringSet KnuckleRubber;
            public ValidationProceduralAgingUtility.ProceduralWeatheringSet GasketRubber;
            public ValidationProceduralAgingUtility.ProceduralWeatheringSet TipRubber;
        }

        public static void RenderEvaHandLookdev()
        {
            int exitCode = 0;
            try
            {
                Execute();
            }
            catch (Exception exception)
            {
                exitCode = 1;
                Debug.LogException(exception);
            }
            EditorApplication.Exit(exitCode);
        }

        private static void Execute()
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("EvaHandLookdevRoot");

            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.18f, 0.20f, 0.235f, 1.0f);
            RenderSettings.fog = false;
            QualitySettings.shadowDistance = 0.9f;

            string leftGlb = "Assets/ValidationContent/GLB/eva_gloved_hand_left.glb";
            string rightGlb = "Assets/ValidationContent/GLB/eva_gloved_hand_right.glb";
            AssetDatabase.ImportAsset(leftGlb, ImportAssetOptions.ForceSynchronousImport);
            AssetDatabase.ImportAsset(rightGlb, ImportAssetOptions.ForceSynchronousImport);
            var leftPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(leftGlb);
            var rightPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(rightGlb);
            if (leftPrefab == null) throw new InvalidDataException("could not load " + leftGlb);
            if (rightPrefab == null) throw new InvalidDataException("could not load " + rightGlb);

            var lib = BuildMaterialLibrary();
            SetupLighting(root);
            CreatePostVolume(root);

            var leftHand = UnityEngine.Object.Instantiate(leftPrefab, Vector3.zero, Quaternion.identity, root.transform);
            leftHand.name = "eva_gloved_hand_left_instance";
            var leftStats = ApplySharedHandMaterials(leftHand, lib, LeftRailCenter);
            LogHandStats("LEFT", leftHand, leftStats);

            var rightHand = UnityEngine.Object.Instantiate(rightPrefab, Vector3.zero, Quaternion.identity, root.transform);
            rightHand.name = "eva_gloved_hand_right_instance";
            var rightStats = ApplySharedHandMaterials(rightHand, lib, RightToolCenter);
            LogHandStats("RIGHT", rightHand, rightStats);

            var yellowRail = CreateWitnessYellowRail(root, LeftRailCenter, LeftRailRadius);
            var flashlight = CreateWitnessFlashlight(root, RightToolCenter, RightToolRadius);
            var earthBackdrop = CreateOrbitalEarthBackdrop(root);

            string outRoot = Path.Combine(Directory.GetParent(Application.dataPath).Parent.FullName, "screenshots");
            Directory.CreateDirectory(outRoot);

            // Shot 1: Left hand dorsal 3/4 with yellow orbital rail + Earth limb (compare vs ref_hand_01.png)
            leftHand.SetActive(true);
            leftHand.transform.position = Vector3.zero;
            yellowRail.SetActive(true);
            earthBackdrop.SetActive(true);
            rightHand.SetActive(false);
            flashlight.SetActive(false);
            RenderShot(
                root,
                "eva_hand_left_dorsal_3q",
                new Vector3(-0.21f, 0.21f, -0.20f),
                new Vector3(0.01f, 0.005f, 0.055f),
                38f,
                new Color(0.004f, 0.007f, 0.016f, 1.0f),
                Path.Combine(outRoot, "eva_hand_left_dorsal_3q.png"));

            // Shot 2: Left hand palmar 3/4 (rail hidden to reveal rubber palm, C-web, bellows & fingertip caps)
            yellowRail.SetActive(false);
            earthBackdrop.SetActive(false);
            RenderShot(
                root,
                "eva_hand_left_palmar_3q",
                new Vector3(0.22f, -0.22f, 0.22f),
                new Vector3(0.00f, -0.015f, 0.075f),
                36f,
                new Color(0.032f, 0.038f, 0.048f, 1.0f),
                Path.Combine(outRoot, "eva_hand_left_palmar_3q.png"));

            // Shot 3: Left hand wrist-ring macro (blue castellations, latch, pins, gasket, orange band)
            yellowRail.SetActive(true);
            RenderShot(
                root,
                "eva_hand_left_wrist_macro",
                new Vector3(-0.115f, 0.115f, -0.088f),
                new Vector3(0.00f, 0.010f, -0.012f),
                34f,
                new Color(0.026f, 0.032f, 0.042f, 1.0f),
                Path.Combine(outRoot, "eva_hand_left_wrist_macro.png"));

            // Shot 4: Left hand radial/thumb side profile checking exact rail wrap contact
            RenderShot(
                root,
                "eva_hand_left_side_profile",
                new Vector3(0.35f, 0.022f, 0.050f),
                new Vector3(0.00f, -0.008f, 0.050f),
                34f,
                new Color(0.032f, 0.038f, 0.048f, 1.0f),
                Path.Combine(outRoot, "eva_hand_left_side_profile.png"));

            // Shot 5: Right hand tactical tool grip with flashlight witness cylinder (compare vs ref_hand_06.png)
            leftHand.SetActive(false);
            yellowRail.SetActive(false);
            rightHand.SetActive(true);
            rightHand.transform.position = Vector3.zero;
            flashlight.SetActive(true);
            RenderShot(
                root,
                "eva_hand_right_tool_3q",
                new Vector3(-0.26f, 0.15f, -0.14f),
                new Vector3(-0.02f, -0.012f, 0.070f),
                39f,
                new Color(0.032f, 0.040f, 0.054f, 1.0f),
                Path.Combine(outRoot, "eva_hand_right_tool_3q.png"));

            // Look across the grip axis to expose thumb/index overlap hidden by the tool.
            RenderShot(root, "eva_hand_right_contact",
                new Vector3(-0.19f, 0.135f, 0.255f), new Vector3(-0.025f, -0.004f, 0.143f),
                33f, new Color(0.042f, 0.053f, 0.072f, 1f),
                Path.Combine(outRoot, "eva_hand_right_contact.png"));
            rightHand.SetActive(false);
            flashlight.SetActive(false);
            leftHand.SetActive(true);
            yellowRail.SetActive(true);
            RenderShot(root, "eva_hand_left_contact",
                new Vector3(0.15f, 0.085f, 0.32f), new Vector3(0f, -0.012f, 0.14f),
                32f, new Color(0.042f, 0.053f, 0.072f, 1f),
                Path.Combine(outRoot, "eva_hand_left_contact.png"));
            yellowRail.SetActive(false);
            rightHand.SetActive(true);

            // Pair overview — anatomically natural Left (-X) & Right (+X) facing forward (+Z)
            flashlight.SetActive(false);
            leftHand.SetActive(true);
            leftHand.transform.position = new Vector3(-0.135f, 0f, 0f);
            rightHand.SetActive(true);
            rightHand.transform.position = new Vector3(0.135f, 0f, 0f);
            RenderShot(
                root,
                "eva_hand_pair_overview",
                new Vector3(0.0f, 0.34f, -0.34f),
                new Vector3(0.0f, 0.0f, 0.02f),
                40f,
                new Color(0.036f, 0.042f, 0.054f, 1.0f),
                Path.Combine(outRoot, "eva_hand_pair_overview.png"));

            AssetDatabase.SaveAssets();
        }

        private static HandMaterialLibrary BuildMaterialLibrary()
        {
            return new HandMaterialLibrary
            {
                SuitFabric = ValidationProceduralAgingUtility.CreateSuitFabricWeatheringSet("eva_suit_fabric", 3101, 0.74f),
                Quilt = ValidationProceduralAgingUtility.CreateSuitFabricWeatheringSet(
                    "eva_suit_quilt", 3113, 0.68f, stitchedYoke: true),
                SuitShadow = ValidationProceduralAgingUtility.CreateSuitFabricWeatheringSet("eva_suit_shadow", 3109, 0.68f),
                OrangeBand = ValidationProceduralAgingUtility.CreateSuitOrangeBandWeatheringSet("eva_suit_orange", 3121, 0.72f, stitched: true),
                WristBlue = ValidationProceduralAgingUtility.CreateAnodizedMetalWeatheringSet(
                    "eva_wrist_blue", 3137, new Color(0.11f, 0.25f, 0.44f, 1f), 0.42f),
                WristDark = ValidationProceduralAgingUtility.CreateAnodizedMetalWeatheringSet(
                    "eva_wrist_dark", 3163, new Color(0.14f, 0.16f, 0.19f, 1f), 0.34f),
                LatchSteel = ValidationProceduralAgingUtility.CreateAnodizedMetalWeatheringSet(
                    "eva_latch_steel", 3181, new Color(0.64f, 0.67f, 0.70f, 1f), 0.28f),
                GripRubber = ValidationProceduralAgingUtility.CreateGripRubberWeatheringSet("eva_palm_rubber", 3203, 0.48f),
                KnuckleRubber = ValidationProceduralAgingUtility.CreateGripRubberWeatheringSet("eva_knuckle_rubber", 3221, 0.65f),
                GasketRubber = ValidationProceduralAgingUtility.CreateGripRubberWeatheringSet("eva_gasket_rubber", 3251, 0.22f),
                TipRubber = ValidationProceduralAgingUtility.CreateGripRubberWeatheringSet("eva_tip_rubber", 3271, 0.80f),
            };
        }

        private struct ApplyStats
        {
            public int Renderers;
            public int AuthoredUvMeshes;
            public int FallbackUvMeshes;
            public int MaterialVariants;
        }

        // Match the two hems to the sleeve axis in wrist space. Split corners
        // across the angular wrap so no triangle stretches over a full turn.
        private static Mesh CreateBandMesh(MeshFilter filter, Transform wrist)
        {
            var source = filter.sharedMesh;
            var toWrist = wrist.worldToLocalMatrix * filter.transform.localToWorldMatrix;
            var indices = source.triangles;
            var positions = source.vertices;
            var normals = source.normals;
            var vertices = new Vector3[indices.Length];
            var shading = new Vector3[indices.Length];
            var uv = new Vector2[indices.Length];
            const float front = 0.026f + 0.216f * 0.16f;
            const float width = 0.216f * 0.175f;
            for (int i = 0; i < indices.Length; i++)
            {
                vertices[i] = positions[indices[i]];
                shading[i] = normals[indices[i]];
                var point = toWrist.MultiplyPoint3x4(vertices[i]);
                float turn = Mathf.Atan2(point.y / 0.9f, point.x) / (2f * Mathf.PI);
                if (i % 3 != 0) turn += Mathf.Round(uv[i - i % 3].x / 8f - turn);
                uv[i] = new Vector2(turn * 8f, (-point.z - front) / width);
                indices[i] = i;
            }
            var mesh = new Mesh { name = source.name + "_hem", vertices = vertices,
                normals = shading, uv = uv, triangles = indices };
            mesh.RecalculateTangents();
            return mesh;
        }

        // The fabric panels cross both hinges. Follow the arc around the bar
        // so the weave stays continuous across the packed Sculta UV islands.
        private static Mesh CreateFingerMesh(MeshFilter filter, Transform wrist, Vector3 grip)
        {
            var mesh = UnityEngine.Object.Instantiate(filter.sharedMesh);
            var toWrist = wrist.worldToLocalMatrix * filter.transform.localToWorldMatrix;
            var vertices = mesh.vertices;
            var uv = new Vector2[vertices.Length];
            const float clothRepeat = 0.055f;
            const float dorsalRadius = 0.041f;
            for (int i = 0; i < vertices.Length; i++)
            {
                var offset = toWrist.MultiplyPoint3x4(vertices[i]) - grip;
                float arc = Mathf.Atan2(offset.z, offset.y) * dorsalRadius;
                uv[i] = new Vector2(offset.x, arc) / clothRepeat;
            }
            mesh.uv = uv;
            mesh.RecalculateTangents();
            return mesh;
        }

        // Top projection in wrist space, 120 by 110 mm. Only the back-of-hand
        // yoke uses this map, so the sewing follows the same landmarks on both hands.
        private static Mesh CreateYokeMesh(MeshFilter filter, Transform wrist)
        {
            var mesh = UnityEngine.Object.Instantiate(filter.sharedMesh);
            var toWrist = wrist.worldToLocalMatrix * filter.transform.localToWorldMatrix;
            var vertices = mesh.vertices;
            var uv = new Vector2[vertices.Length];
            for (int i = 0; i < vertices.Length; i++)
            {
                var p = toWrist.MultiplyPoint3x4(vertices[i]);
                // Unroll the downward turn along the outer 14 mm of the yoke.
                float edge = Mathf.Max(0f, Mathf.Abs(p.x) - 0.036f);
                float arc = edge * Mathf.Clamp01((0.029f - p.y) / 0.024f) * 0.68f;
                uv[i] = new Vector2(0.5f + (p.x + Mathf.Sign(p.x) * arc) / 0.12f,
                    (p.z - 0.025f) / 0.11f);
            }
            mesh.uv = uv;
            mesh.RecalculateTangents();
            return mesh;
        }

        private static ApplyStats ApplySharedHandMaterials(GameObject handRoot, HandMaterialLibrary lib, Vector3 grip)
        {
            var stats = new ApplyStats();
            var variantCache = new Dictionary<string, Material>();
            var meshCache = new Dictionary<Mesh, Mesh>();
            var renderers = handRoot.GetComponentsInChildren<MeshRenderer>(true);
            foreach (var r in renderers)
            {
                stats.Renderers++;
                var mf = r.GetComponent<MeshFilter>();
                float diag = r.bounds.size.magnitude;
                bool hasUv = false;
                if (mf != null && mf.sharedMesh != null)
                {
                    var uvList = new List<Vector2>();
                    mf.sharedMesh.GetUVs(0, uvList);
                    hasUv = uvList.Count == mf.sharedMesh.vertexCount && mf.sharedMesh.vertexCount > 0;
                    if (hasUv)
                    {
                        stats.AuthoredUvMeshes++;
                    }
                    else
                    {
                        stats.FallbackUvMeshes++;
                        if (!meshCache.TryGetValue(mf.sharedMesh, out Mesh planar))
                        {
                            planar = ValidationProceduralAgingUtility.CreatePlanarUvMesh(mf.sharedMesh, 8.0f);
                            meshCache[mf.sharedMesh] = planar;
                        }
                        mf.sharedMesh = planar;
                    }
                }

                var mats = r.sharedMaterials;
                if (mf != null && mats.Length == 1 && mats[0] != null &&
                    mats[0].name.Contains("eva_suit_orange_band"))
                    mf.sharedMesh = CreateBandMesh(mf, handRoot.transform);
                else if (mf != null && mats.Length == 1 && mats[0] != null &&
                    mats[0].name.Contains("eva_suit_quilt"))
                    mf.sharedMesh = CreateYokeMesh(mf, handRoot.transform);
                else if (mf != null && mats.Length == 1 && mats[0] != null &&
                    mats[0].name.Contains("eva_suit_finger"))
                    mf.sharedMesh = CreateFingerMesh(mf, handRoot.transform, grip);
                var updated = new Material[mats.Length];
                for (int i = 0; i < mats.Length; i++)
                {
                    Material src = mats[i];
                    if (src == null) continue;
                    string matName = src.name ?? string.Empty;
                    // Bucket UV scale by mesh physical size so weave & pebble grain stay millimeter-uniform across parts.
                    float sizeBucket = hasUv ? Mathf.Clamp(Mathf.Round(diag * 100f) / 100f, 0.02f, 0.40f) : 0.12f;
                    string key = matName + "|" + sizeBucket.ToString("0.00");
                    if (!variantCache.TryGetValue(key, out Material clone))
                    {
                        clone = new Material(src) { name = src.name + " (lookdev " + sizeBucket.ToString("0.00") + ")" };
                        BindMaterialClass(clone, matName, lib, sizeBucket, hasUv);
                        variantCache[key] = clone;
                        stats.MaterialVariants++;
                    }
                    updated[i] = clone;
                }
                r.sharedMaterials = updated;
            }
            return stats;
        }

        private static void BindMaterialClass(Material mat, string matName, HandMaterialLibrary lib, float sizeBucket, bool hasUv)
        {
            // Scale repeat counts proportionally to mesh diagonal when using Sculta's [0,1]^2 LSCM unwrap.
            float uvFactor = hasUv ? Mathf.Max(0.45f, sizeBucket * 6.5f) : 1.0f;

            if (matName.Contains("eva_suit_orange_band"))
            {
                ValidationProceduralAgingUtility.ApplyWeatheringSetToGltfMaterial(
                    mat, lib.OrangeBand, Color.white,
                    Vector2.one,
                    0.0f, 1.0f, 0.50f, 0.65f);
            }
            else if (matName.Contains("eva_suit_quilt"))
            {
                ValidationProceduralAgingUtility.ApplyWeatheringSetToGltfMaterial(
                    mat, lib.Quilt, new Color(0.95f, 0.94f, 0.93f, 1f), Vector2.one, 0f, 1f, 0.32f, 0.74f);
            }
            else if (matName.Contains("eva_suit_finger"))
            {
                ValidationProceduralAgingUtility.ApplyWeatheringSetToGltfMaterial(
                    mat, lib.SuitFabric, new Color(0.88f, 0.87f, 0.86f, 1f),
                    Vector2.one, 0f, 1f, 0.42f, 0.78f);
            }
            else if (matName.Contains("eva_suit_fabric_fold"))
            {
                ValidationProceduralAgingUtility.ApplyWeatheringSetToGltfMaterial(
                    mat, lib.SuitShadow, new Color(0.96f, 0.94f, 0.91f, 1f),
                    Vector2.one * 1.25f, 0f, 1f, 0.36f, 0.8f);
            }
            else if (matName.Contains("eva_suit_fabric_shadow"))
            {
                ValidationProceduralAgingUtility.ApplyWeatheringSetToGltfMaterial(
                    mat, lib.SuitShadow, new Color(0.76f, 0.73f, 0.69f, 1f),
                    new Vector2(4.4f * uvFactor, 4.4f * uvFactor),
                    0.0f, 1.0f, 0.48f, 0.75f);
            }
            else if (matName.Contains("eva_suit_fabric_ivory"))
            {
                ValidationProceduralAgingUtility.ApplyWeatheringSetToGltfMaterial(
                    mat, lib.SuitFabric, Color.white,
                    new Vector2(4.0f * uvFactor, 4.0f * uvFactor),
                    0.0f, 1.0f, 0.52f, 0.68f);
            }
            else if (matName.Contains("eva_wrist_ring_blue"))
            {
                ValidationProceduralAgingUtility.ApplyWeatheringSetToGltfMaterial(
                    mat, lib.WristBlue, Color.white,
                    new Vector2(1.8f * uvFactor, 1.8f * uvFactor),
                    1.0f, 0.96f, 0.28f, 0.55f);
            }
            else if (matName.Contains("eva_wrist_ring_dark"))
            {
                ValidationProceduralAgingUtility.ApplyWeatheringSetToGltfMaterial(
                    mat, lib.WristDark, Color.white,
                    new Vector2(2.0f * uvFactor, 2.0f * uvFactor),
                    1.0f, 0.98f, 0.26f, 0.65f);
            }
            else if (matName.Contains("eva_wrist_latch_steel"))
            {
                ValidationProceduralAgingUtility.ApplyWeatheringSetToGltfMaterial(
                    mat, lib.LatchSteel, Color.white,
                    new Vector2(2.0f * uvFactor, 2.0f * uvFactor),
                    1.0f, 0.85f, 0.25f, 0.50f);
            }
            else if (matName.Contains("eva_knuckle_dome_rubber"))
            {
                ValidationProceduralAgingUtility.ApplyWeatheringSetToGltfMaterial(
                    mat, lib.KnuckleRubber, new Color(1.13f, 1.13f, 1.12f, 1f),
                    new Vector2(6.0f * uvFactor, 6.0f * uvFactor),
                    0.0f, 0.63f, 0.10f, 0.45f);
            }
            else if (matName.Contains("eva_wrist_gasket_rubber"))
            {
                ValidationProceduralAgingUtility.ApplyWeatheringSetToGltfMaterial(
                    mat, lib.GasketRubber, new Color(0.72f, 0.75f, 0.79f, 1f),
                    new Vector2(7.0f * uvFactor, 7.0f * uvFactor),
                    1.0f, 0.88f, 0.18f, 0.55f);
            }
            else if (matName.Contains("eva_fingertip_grip_rubber"))
            {
                ValidationProceduralAgingUtility.ApplyWeatheringSetToGltfMaterial(
                    mat, lib.TipRubber, new Color(0.92f, 0.95f, 0.98f, 1f),
                    new Vector2(5.2f * uvFactor, 5.2f * uvFactor),
                    1.0f, 0.86f, 0.58f, 0.68f);
            }
            else if (matName.Contains("eva_glove_palm_rubber"))
            {
                ValidationProceduralAgingUtility.ApplyWeatheringSetToGltfMaterial(
                    mat, lib.GripRubber, Color.white,
                    new Vector2(4.8f * uvFactor, 4.8f * uvFactor),
                    1.0f, 0.90f, 0.58f, 0.68f);
            }
        }

        private static GameObject CreateWitnessYellowRail(GameObject root, Vector3 center, float radius)
        {
            var railRoot = new GameObject("validation witness yellow orbital rail");
            railRoot.transform.SetParent(root.transform, false);

            var armorSet = ValidationProceduralAgingUtility.CreateHullArmorWeatheringSet("witness_rail", 4103, 0.42f, 0.36f, 0.25f);
            var urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var railMat = new Material(urpLit) { name = "witness_yellow_rail_mat" };
            railMat.color = new Color(0.84f, 0.62f, 0.14f, 1f);
            if (railMat.HasProperty("_BaseColor")) railMat.SetColor("_BaseColor", new Color(0.84f, 0.62f, 0.14f, 1f));
            if (railMat.HasProperty("_BaseMap")) { railMat.SetTexture("_BaseMap", armorSet.Albedo); railMat.SetTextureScale("_BaseMap", new Vector2(2.4f, 1.2f)); }
            if (railMat.HasProperty("_BumpMap")) { railMat.SetTexture("_BumpMap", armorSet.Normal); railMat.SetFloat("_BumpScale", 0.5f); railMat.EnableKeyword("_NORMALMAP"); }
            if (railMat.HasProperty("_Metallic")) railMat.SetFloat("_Metallic", 0.34f);
            if (railMat.HasProperty("_Smoothness")) railMat.SetFloat("_Smoothness", 0.44f);

            var cyl = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            cyl.name = "witness_rail_bar";
            cyl.transform.SetParent(railRoot.transform, false);
            cyl.transform.position = center;
            cyl.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
            cyl.transform.localScale = new Vector3(radius * 2f, 0.32f, radius * 2f);
            cyl.GetComponent<MeshRenderer>().sharedMaterial = railMat;
            UnityEngine.Object.DestroyImmediate(cyl.GetComponent<Collider>());

            // End mounting brackets framing the rail like an EVA safety handrail.
            var darkMat = new Material(urpLit) { name = "witness_bracket_mat" };
            darkMat.color = new Color(0.22f, 0.24f, 0.26f, 1f);
            if (darkMat.HasProperty("_BaseColor")) darkMat.SetColor("_BaseColor", new Color(0.22f, 0.24f, 0.26f, 1f));
            if (darkMat.HasProperty("_Metallic")) darkMat.SetFloat("_Metallic", 0.78f);
            if (darkMat.HasProperty("_Smoothness")) darkMat.SetFloat("_Smoothness", 0.38f);
            for (int s = -1; s <= 1; s += 2)
            {
                var collar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                collar.transform.SetParent(railRoot.transform, false);
                collar.transform.position = center + new Vector3(s * 0.145f, 0f, 0f);
                collar.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
                collar.transform.localScale = new Vector3(radius * 2.38f, 0.016f, radius * 2.38f);
                collar.GetComponent<MeshRenderer>().sharedMaterial = darkMat;
                UnityEngine.Object.DestroyImmediate(collar.GetComponent<Collider>());
            }

            return railRoot;
        }

        private static GameObject CreateWitnessFlashlight(GameObject root, Vector3 center, float radius)
        {
            var flRoot = new GameObject("validation witness tactical flashlight");
            flRoot.transform.SetParent(root.transform, false);

            var urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var bodyMat = new Material(urpLit) { name = "witness_flashlight_body" };
            if (bodyMat.HasProperty("_BaseColor")) bodyMat.SetColor("_BaseColor", new Color(0.11f, 0.12f, 0.13f, 1f));
            if (bodyMat.HasProperty("_Metallic")) bodyMat.SetFloat("_Metallic", 0.72f);
            if (bodyMat.HasProperty("_Smoothness")) bodyMat.SetFloat("_Smoothness", 0.42f);

            var accentMat = new Material(urpLit) { name = "witness_flashlight_accent" };
            if (accentMat.HasProperty("_BaseColor")) accentMat.SetColor("_BaseColor", new Color(0.76f, 0.56f, 0.14f, 1f));
            if (accentMat.HasProperty("_Metallic")) accentMat.SetFloat("_Metallic", 0.25f);
            if (accentMat.HasProperty("_Smoothness")) accentMat.SetFloat("_Smoothness", 0.36f);

            var lensMat = new Material(urpLit) { name = "witness_flashlight_lens" };
            if (lensMat.HasProperty("_BaseColor")) lensMat.SetColor("_BaseColor", new Color(0.95f, 0.98f, 1.0f, 1f));
            if (lensMat.HasProperty("_EmissionColor"))
            {
                lensMat.EnableKeyword("_EMISSION");
                lensMat.SetColor("_EmissionColor", new Color(1.8f, 1.95f, 2.2f, 1f));
            }

            // Main barrel (Unity X-axis; lens head pointing toward -X near right thumb/index)
            var barrel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            barrel.transform.SetParent(flRoot.transform, false);
            barrel.transform.position = center + new Vector3(-0.015f, 0f, 0f);
            barrel.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
            barrel.transform.localScale = new Vector3(radius * 2f, 0.088f, radius * 2f);
            barrel.GetComponent<MeshRenderer>().sharedMaterial = bodyMat;
            UnityEngine.Object.DestroyImmediate(barrel.GetComponent<Collider>());

            var bezel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            bezel.transform.SetParent(flRoot.transform, false);
            bezel.transform.position = center + new Vector3(-0.105f, 0f, 0f);
            bezel.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
            bezel.transform.localScale = new Vector3(radius * 2.52f, 0.022f, radius * 2.52f);
            bezel.GetComponent<MeshRenderer>().sharedMaterial = bodyMat;
            UnityEngine.Object.DestroyImmediate(bezel.GetComponent<Collider>());

            var stripe = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            stripe.transform.SetParent(flRoot.transform, false);
            stripe.transform.position = center + new Vector3(-0.068f, 0f, 0f);
            stripe.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
            stripe.transform.localScale = new Vector3(radius * 2.08f, 0.010f, radius * 2.08f);
            stripe.GetComponent<MeshRenderer>().sharedMaterial = accentMat;
            UnityEngine.Object.DestroyImmediate(stripe.GetComponent<Collider>());

            var lens = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            lens.transform.SetParent(flRoot.transform, false);
            lens.transform.position = center + new Vector3(-0.126f, 0f, 0f);
            lens.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
            lens.transform.localScale = new Vector3(radius * 2.15f, 0.004f, radius * 2.15f);
            lens.GetComponent<MeshRenderer>().sharedMaterial = lensMat;
            UnityEngine.Object.DestroyImmediate(lens.GetComponent<Collider>());

            return flRoot;
        }

        private static GameObject CreateOrbitalEarthBackdrop(GameObject root)
        {
            var earthGo = new GameObject("validation earth limb backdrop");
            earthGo.transform.SetParent(root.transform, false);
            earthGo.transform.position = new Vector3(1.8f, -19.2f, 19.5f);
            earthGo.transform.rotation = Quaternion.Euler(90f, 82f, 0f);
            earthGo.transform.localScale = Vector3.one * 34f;

            var mf = earthGo.AddComponent<MeshFilter>();
            mf.sharedMesh = ValidationProceduralAgingUtility.CreateHighResSphereMesh("eva_hand_earth_sphere", 96, 48, 0.5f);
            var mr = earthGo.AddComponent<MeshRenderer>();
            var tex = ValidationProceduralAgingUtility.CreateValidationEarthTexture();
            var shader = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Texture");
            var mat = new Material(shader) { name = "eva_hand_earth_unlit" };
            if (mat.HasProperty("_BaseMap")) { mat.SetTexture("_BaseMap", tex); mat.SetTextureScale("_BaseMap", new Vector2(4.2f, 4.2f)); }
            if (mat.HasProperty("_MainTex")) { mat.SetTexture("_MainTex", tex); mat.SetTextureScale("_MainTex", new Vector2(4.2f, 4.2f)); }
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", new Color(0.56f, 0.68f, 0.84f, 1f));
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;
            return earthGo;
        }

        private static void SetupLighting(GameObject root)
        {
            // Harsh warm-white orbital key sunlight with tight macro shadow bias for 20cm subject.
            var sunGo = new GameObject("eva hand orbital sun key");
            sunGo.transform.SetParent(root.transform, false);
            sunGo.transform.rotation = Quaternion.Euler(38f, -138f, 0f);
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1.0f, 0.97f, 0.92f, 1f);
            sun.intensity = 2.3f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.78f;
            sun.shadowBias = 0.003f;
            sun.shadowNormalBias = 0.006f;
            sun.shadowResolution = LightShadowResolution.VeryHigh;

            // Cool sapphire Earthshine bounce fill from below-forward.
            var earthFillGo = new GameObject("eva hand earthshine fill");
            earthFillGo.transform.SetParent(root.transform, false);
            earthFillGo.transform.rotation = Quaternion.Euler(-48f, 34f, 0f);
            var earthFill = earthFillGo.AddComponent<Light>();
            earthFill.type = LightType.Directional;
            earthFill.color = new Color(0.46f, 0.68f, 0.98f, 1f);
            earthFill.intensity = 0.58f;
            earthFill.shadows = LightShadows.None;

            // Crisp rim highlight separating knuckles, bellows and blue anodized lugs from dark space.
            var rimGo = new GameObject("eva hand rim light");
            rimGo.transform.SetParent(root.transform, false);
            rimGo.transform.rotation = Quaternion.Euler(18f, 152f, 0f);
            var rim = rimGo.AddComponent<Light>();
            rim.type = LightType.Directional;
            rim.color = new Color(0.84f, 0.91f, 1.0f, 1f);
            rim.intensity = 0.56f;
            rim.shadows = LightShadows.None;
        }

        private static void CreatePostVolume(GameObject root)
        {
            var volumeGo = new GameObject("eva hand validation post volume");
            volumeGo.transform.SetParent(root.transform, false);
            var volume = volumeGo.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 20f;
            volume.weight = 1f;

            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            profile.name = "eva hand macro lookdev profile";
            volume.sharedProfile = profile;

            var tonemapping = profile.Add<Tonemapping>(true);
            tonemapping.mode.value = TonemappingMode.ACES;

            var colorAdj = profile.Add<ColorAdjustments>(true);
            colorAdj.postExposure.value = 0.14f;
            colorAdj.contrast.value = 10f;
            colorAdj.saturation.value = -2f;

            var bloom = profile.Add<Bloom>(true);
            bloom.threshold.value = 1.20f;
            bloom.intensity.value = 0.14f;
            bloom.scatter.value = 0.40f;
        }

        private static void RenderShot(
            GameObject root,
            string cameraName,
            Vector3 position,
            Vector3 target,
            float fov,
            Color background,
            string outputPath)
        {
            var cameraGo = new GameObject(cameraName);
            cameraGo.transform.SetParent(root.transform, false);
            var camera = cameraGo.AddComponent<Camera>();
            camera.fieldOfView = fov;
            camera.nearClipPlane = 0.01f;
            camera.farClipPlane = 60f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = background;
            camera.allowHDR = true;
            var cameraData = cameraGo.GetComponent<UniversalAdditionalCameraData>();
            if (cameraData == null)
                cameraData = cameraGo.AddComponent<UniversalAdditionalCameraData>();
            cameraData.renderPostProcessing = true;
            cameraGo.transform.position = position;
            cameraGo.transform.LookAt(target);

            var rt = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32)
            {
                antiAliasing = 4,
                name = cameraName + "_rt"
            };
            rt.Create();
            RenderTexture previousActive = RenderTexture.active;
            RenderTexture previousTarget = camera.targetTexture;
            try
            {
                camera.targetTexture = rt;
                camera.Render();
                camera.Render();
                RenderTexture.active = rt;
                var texture = new Texture2D(Width, Height, TextureFormat.RGB24, false, false);
                texture.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
                texture.Apply();
                File.WriteAllBytes(outputPath, texture.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(texture);
                Debug.Log("EvaHandLookdev wrote " + outputPath + " cam=" + Vec(position) + " target=" + Vec(target));
            }
            finally
            {
                camera.targetTexture = previousTarget;
                RenderTexture.active = previousActive;
                rt.Release();
                UnityEngine.Object.DestroyImmediate(rt);
            }
        }

        private static void LogHandStats(string label, GameObject hand, ApplyStats stats)
        {
            bool first = true;
            Bounds bounds = new Bounds(hand.transform.position, Vector3.zero);
            foreach (var r in hand.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (first) { bounds = r.bounds; first = false; }
                else bounds.Encapsulate(r.bounds);
            }
            var jointNames = new List<string>();
            foreach (var t in hand.GetComponentsInChildren<Transform>(true))
            {
                if (t.name.Contains("finger") || t.name.Contains("proximal") || t.name.Contains("intermediate") || t.name.Contains("distal") || t.name.Contains("thumb") || t.name.Contains("wrist_ring"))
                    jointNames.Add(t.name);
            }
            Debug.Log(
                "EvaHandLookdev[" + label + "] renderers=" + stats.Renderers +
                " authoredUv=" + stats.AuthoredUvMeshes +
                " fallbackUv=" + stats.FallbackUvMeshes +
                " materialVariants=" + stats.MaterialVariants +
                " boundsCenter=" + Vec(bounds.center) +
                " boundsSize=" + Vec(bounds.size) +
                " articulatedNodes=" + jointNames.Count);
        }

        private static string Vec(Vector3 value)
        {
            return string.Format("({0:0.###},{1:0.###},{2:0.###})", value.x, value.y, value.z);
        }
    }
}
