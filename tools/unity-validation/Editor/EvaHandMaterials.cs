using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

namespace DeepOrbitValidation
{
    // One texture library per validation scene. Only instance meshes/materials are replaced.
    internal sealed class EvaHandMaterials
    {
        private sealed class HandMaterialLibrary
        {
            public EvaSuitMaps.ProceduralWeatheringSet SuitFabric;
            public EvaSuitMaps.ProceduralWeatheringSet SuitShadow;
            public EvaSuitMaps.ProceduralWeatheringSet Quilt;
            public EvaSuitMaps.ProceduralWeatheringSet OrangeBand;
            public EvaSuitMaps.ProceduralWeatheringSet WristBlue;
            public EvaSuitMaps.ProceduralWeatheringSet WristDark;
            public EvaSuitMaps.ProceduralWeatheringSet LatchSteel;
            public EvaSuitMaps.ProceduralWeatheringSet GripRubber;
            public EvaSuitMaps.ProceduralWeatheringSet KnuckleRubber;
            public EvaSuitMaps.ProceduralWeatheringSet GasketRubber;
            public EvaSuitMaps.ProceduralWeatheringSet TipRubber;
        }

        private static HandMaterialLibrary BuildMaterialLibrary()
        {
            return new HandMaterialLibrary
            {
                SuitFabric = EvaSuitMaps.CreateSuitFabricWeatheringSet("eva_suit_fabric", 3101, 0.74f),
                Quilt = EvaSuitMaps.CreateSuitFabricWeatheringSet(
                    "eva_suit_quilt", 3113, 0.68f, stitchedYoke: true),
                SuitShadow = EvaSuitMaps.CreateSuitFabricWeatheringSet("eva_suit_shadow", 3109, 0.68f),
                OrangeBand = EvaSuitMaps.CreateSuitOrangeBandWeatheringSet("eva_suit_orange", 3121, 0.72f, stitched: true),
                WristBlue = EvaSuitMaps.CreateAnodizedMetalWeatheringSet(
                    "eva_wrist_blue", 3137, new Color(0.11f, 0.25f, 0.44f, 1f), 0.42f),
                WristDark = EvaSuitMaps.CreateAnodizedMetalWeatheringSet(
                    "eva_wrist_dark", 3163, new Color(0.14f, 0.16f, 0.19f, 1f), 0.34f),
                LatchSteel = EvaSuitMaps.CreateAnodizedMetalWeatheringSet(
                    "eva_latch_steel", 3181, new Color(0.64f, 0.67f, 0.70f, 1f), 0.28f),
                GripRubber = EvaSuitMaps.CreateGripRubberWeatheringSet("eva_palm_rubber", 3203, 0.48f),
                KnuckleRubber = EvaSuitMaps.CreateGripRubberWeatheringSet("eva_knuckle_rubber", 3221, 0.65f),
                GasketRubber = EvaSuitMaps.CreateGripRubberWeatheringSet("eva_gasket_rubber", 3251, 0.22f),
                TipRubber = EvaSuitMaps.CreateGripRubberWeatheringSet("eva_tip_rubber", 3271, 0.80f),
            };
        }

        private struct ApplyStats
        {
            public int Renderers;
            public int AuthoredUvMeshes;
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

        private readonly HandMaterialLibrary lib = BuildMaterialLibrary();

        internal void Apply(GameObject handRoot, Vector3 grip, string label)
        {
            var stats = new ApplyStats();
            var variantCache = new Dictionary<string, Material>();
            foreach (var r in handRoot.GetComponentsInChildren<MeshRenderer>(true))
            {
                stats.Renderers++;
                var mf = r.GetComponent<MeshFilter>();
                if (mf == null || mf.sharedMesh == null || !mf.sharedMesh.HasVertexAttribute(VertexAttribute.TexCoord0))
                    throw new InvalidDataException("Missing authored EVA mesh or UV: " + r.name);
                stats.AuthoredUvMeshes++;
                float diag = r.bounds.size.magnitude;
                var mats = r.sharedMaterials;
                if (mats.Length == 1 && mats[0] != null &&
                    mats[0].name.Contains("eva_suit_orange_band"))
                    mf.sharedMesh = CreateBandMesh(mf, handRoot.transform);
                else if (mats.Length == 1 && mats[0] != null &&
                    mats[0].name.Contains("eva_suit_quilt"))
                    mf.sharedMesh = CreateYokeMesh(mf, handRoot.transform);
                else if (mats.Length == 1 && mats[0] != null &&
                    mats[0].name.Contains("eva_suit_finger"))
                    mf.sharedMesh = CreateFingerMesh(mf, handRoot.transform, grip);
                var updated = new Material[mats.Length];
                for (int i = 0; i < mats.Length; i++)
                {
                    Material src = mats[i];
                    if (src == null || src.shader == null || !src.shader.isSupported)
                        throw new InvalidDataException("Invalid EVA material on " + r.name);
                    string matName = src.name ?? string.Empty;
                    // Bucket UV scale by mesh physical size so weave & pebble grain stay millimeter-uniform across parts.
                    float sizeBucket = Mathf.Clamp(Mathf.Round(diag * 100f) / 100f, 0.02f, 0.40f);
                    string key = matName + "|" + sizeBucket.ToString("0.00");
                    if (!variantCache.TryGetValue(key, out Material clone))
                    {
                        clone = new Material(src) { name = src.name + " (lookdev " + sizeBucket.ToString("0.00") + ")" };
                        BindMaterialClass(clone, matName, lib, sizeBucket);
                        variantCache[key] = clone;
                        stats.MaterialVariants++;
                    }
                    updated[i] = clone;
                }
                r.sharedMaterials = updated;
            }
            if (stats.Renderers == 0)
                throw new InvalidDataException("EVA prefab has no meshes: " + label);
            LogHandStats(label, handRoot, stats);
        }

        private static void BindMaterialClass(Material mat, string matName, HandMaterialLibrary lib, float sizeBucket)
        {
            // Scale repeat counts proportionally to mesh diagonal when using Sculta's [0,1]^2 LSCM unwrap.
            float uvFactor = Mathf.Max(0.45f, sizeBucket * 6.5f);

            if (matName.Contains("eva_suit_orange_band"))
            {
                EvaSuitMaps.ApplyWeatheringSetToGltfMaterial(
                    mat, lib.OrangeBand, Color.white,
                    Vector2.one,
                    0.0f, 1.0f, 0.50f, 0.65f);
            }
            else if (matName.Contains("eva_suit_quilt"))
            {
                EvaSuitMaps.ApplyWeatheringSetToGltfMaterial(
                    mat, lib.Quilt, new Color(0.95f, 0.94f, 0.93f, 1f), Vector2.one, 0f, 1f, 0.32f, 0.74f);
            }
            else if (matName.Contains("eva_suit_finger"))
            {
                EvaSuitMaps.ApplyWeatheringSetToGltfMaterial(
                    mat, lib.SuitFabric, new Color(0.88f, 0.87f, 0.86f, 1f),
                    Vector2.one, 0f, 1f, 0.42f, 0.78f);
            }
            else if (matName.Contains("eva_suit_fabric_fold"))
            {
                EvaSuitMaps.ApplyWeatheringSetToGltfMaterial(
                    mat, lib.SuitShadow, new Color(0.96f, 0.94f, 0.91f, 1f),
                    Vector2.one * 1.25f, 0f, 1f, 0.36f, 0.8f);
            }
            else if (matName.Contains("eva_suit_fabric_shadow"))
            {
                EvaSuitMaps.ApplyWeatheringSetToGltfMaterial(
                    mat, lib.SuitShadow, new Color(0.76f, 0.73f, 0.69f, 1f),
                    new Vector2(4.4f * uvFactor, 4.4f * uvFactor),
                    0.0f, 1.0f, 0.48f, 0.75f);
            }
            else if (matName.Contains("eva_suit_fabric_ivory"))
            {
                EvaSuitMaps.ApplyWeatheringSetToGltfMaterial(
                    mat, lib.SuitFabric, Color.white,
                    new Vector2(4.0f * uvFactor, 4.0f * uvFactor),
                    0.0f, 1.0f, 0.52f, 0.68f);
            }
            else if (matName.Contains("eva_wrist_ring_blue"))
            {
                EvaSuitMaps.ApplyWeatheringSetToGltfMaterial(
                    mat, lib.WristBlue, Color.white,
                    new Vector2(1.8f * uvFactor, 1.8f * uvFactor),
                    1.0f, 0.96f, 0.28f, 0.55f);
            }
            else if (matName.Contains("eva_wrist_ring_dark"))
            {
                EvaSuitMaps.ApplyWeatheringSetToGltfMaterial(
                    mat, lib.WristDark, Color.white,
                    new Vector2(2.0f * uvFactor, 2.0f * uvFactor),
                    1.0f, 0.98f, 0.26f, 0.65f);
            }
            else if (matName.Contains("eva_wrist_latch_steel"))
            {
                EvaSuitMaps.ApplyWeatheringSetToGltfMaterial(
                    mat, lib.LatchSteel, Color.white,
                    new Vector2(2.0f * uvFactor, 2.0f * uvFactor),
                    1.0f, 0.85f, 0.25f, 0.50f);
            }
            else if (matName.Contains("eva_knuckle_dome_rubber"))
            {
                EvaSuitMaps.ApplyWeatheringSetToGltfMaterial(
                    mat, lib.KnuckleRubber, new Color(1.13f, 1.13f, 1.12f, 1f),
                    new Vector2(6.0f * uvFactor, 6.0f * uvFactor),
                    0.0f, 0.63f, 0.10f, 0.45f);
            }
            else if (matName.Contains("eva_wrist_gasket_rubber"))
            {
                EvaSuitMaps.ApplyWeatheringSetToGltfMaterial(
                    mat, lib.GasketRubber, new Color(0.72f, 0.75f, 0.79f, 1f),
                    new Vector2(7.0f * uvFactor, 7.0f * uvFactor),
                    1.0f, 0.88f, 0.18f, 0.55f);
            }
            else if (matName.Contains("eva_fingertip_grip_rubber"))
            {
                EvaSuitMaps.ApplyWeatheringSetToGltfMaterial(
                    mat, lib.TipRubber, new Color(0.92f, 0.95f, 0.98f, 1f),
                    new Vector2(5.2f * uvFactor, 5.2f * uvFactor),
                    1.0f, 0.86f, 0.58f, 0.68f);
            }
            else if (matName.Contains("eva_glove_palm_rubber"))
            {
                EvaSuitMaps.ApplyWeatheringSetToGltfMaterial(
                    mat, lib.GripRubber, Color.white,
                    new Vector2(4.8f * uvFactor, 4.8f * uvFactor),
                    1.0f, 0.90f, 0.58f, 0.68f);
            }
            else
                throw new InvalidDataException("Unknown EVA material: " + matName);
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
