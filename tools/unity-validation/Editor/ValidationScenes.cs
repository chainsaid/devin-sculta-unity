using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DeepOrbitValidation
{
    public class LoadedAsset
    {
        public ManifestAsset manifest;
        public GameObject prefab;
        public AssetValidation validation;
    }

    public static class ValidationScenes
    {
        private class DetailSpec
        {
            public string suffix;
            public string[] keywords;
            public Vector3 direction;
            public float margin;
            public bool orthographic;
            public bool firstRendererOnly;
            public string note;
            public float fieldOfView;

            public DetailSpec(string suffix, string[] keywords, Vector3 direction, float margin = 1.25f, bool orthographic = false, bool firstRendererOnly = false, string note = "", float fieldOfView = 36f)
            {
                this.suffix = suffix;
                this.keywords = keywords;
                this.direction = direction;
                this.margin = margin;
                this.orthographic = orthographic;
                this.firstRendererOnly = firstRendererOnly;
                this.note = note;
                this.fieldOfView = fieldOfView;
            }
        }

        public static void BuildAll(
            Dictionary<string, LoadedAsset> assets,
            ValidationReport report,
            string screenshotRoot,
            string validationRoot)
        {
            TryBuildScene(report, "Calibration", () => BuildCalibration(assets, report, screenshotRoot));
            TryBuildScene(report, "Tiling validation assembly", () => BuildTilingAssembly(assets, report, screenshotRoot));
            TryBuildScene(report, "Production corridor and tunnel tiling", () => BuildProductionTiling(assets, report, screenshotRoot));
            TryBuildScene(report, "Corridor plain and damaged variant tiling", () => BuildCorridorVariantTiling(assets, report, screenshotRoot));
            TryBuildScene(report, "Door plus corridor assembly", () => BuildDoorPlusCorridor(assets, report, screenshotRoot));
            TryBuildScene(report, "Tunnel to corridor transition", () => BuildTunnelToCorridorTransition(assets, report, screenshotRoot));
            BuildHeroAssets(assets, report, screenshotRoot);
            BuildArticulationScenes(assets, report, screenshotRoot);
            BuildGrazingScenes(assets, report, screenshotRoot);
        }

        private static void TryBuildScene(ValidationReport report, string name, Func<string> build)
        {
            var record = new SceneRecord { name = name };
            try
            {
                string scenePath = build();
                record.status = "ok";
                record.scene_asset_path = scenePath ?? "";
            }
            catch (Exception exception)
            {
                record.status = "error";
                record.note = exception.Message;
                Debug.LogException(exception);
            }
            report.scenes.Add(record);
        }

        private static GameObject StartScene(out UnityEngine.SceneManagement.Scene scene)
        {
            scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            return new GameObject("ValidationSceneRoot");
        }

        private static string SaveScene(UnityEngine.SceneManagement.Scene scene, string name)
        {
            Directory.CreateDirectory("Assets/ValidationScenes");
            string path = "Assets/ValidationScenes/" + name + ".unity";
            EditorSceneManager.SaveScene(scene, path);
            return path;
        }

        private static void RenderFramed(
            ValidationReport report,
            string sceneName,
            string shotName,
            GameObject subject,
            Camera camera,
            string screenshotRoot,
            Vector3 direction,
            string[] keywords = null,
            bool firstRendererOnly = false,
            float margin = 1.22f,
            bool orthographic = false,
            string note = "",
            float fieldOfView = 36f)
        {
            if (!ValidationUtility.TryComputeBounds(subject, out Bounds fallbackBounds))
            {
                Debug.LogWarning("No mesh bounds available for " + subject.name);
                return;
            }

            Bounds bounds = fallbackBounds;
            string targetNote = note;
            if (keywords != null &&
                ValidationUtility.TryGetKeywordBounds(subject, keywords, firstRendererOnly, out Bounds keywordBounds, out int matched))
            {
                bounds = keywordBounds;
                targetNote += " keyword_matches=" + matched;
            }
            else if (keywords != null)
            {
                targetNote += " keyword_match=none_fallback_to_asset_bounds";
            }

            float previousFieldOfView = camera.fieldOfView;
            camera.fieldOfView = fieldOfView;
            ValidationUtility.FrameCamera(camera, bounds, direction, margin, orthographic);
            GameObject detailFill = null;
            if (keywords != null)
            {
                detailFill = new GameObject("temporary detail fill light");
                detailFill.transform.rotation = camera.transform.rotation;
                var light = detailFill.AddComponent<Light>();
                light.type = LightType.Directional;
                light.color = new Color(0.78f, 0.86f, 1.0f, 1.0f);
                light.intensity = 0.55f;
                light.shadows = LightShadows.None;
            }
            string output = Path.Combine(screenshotRoot, shotName + ".png");
            try
            {
                ValidationUtility.RenderCameraShot(report, sceneName, shotName, camera, output, targetNote, bounds.center);
            }
            finally
            {
                if (detailFill != null)
                    UnityEngine.Object.DestroyImmediate(detailFill);
                camera.fieldOfView = previousFieldOfView;
            }
        }

        private static void AddMeasurement(ValidationReport report, string scene, string name, string value, string units, string details)
        {
            report.measurements.Add(new MeasurementRecord
            {
                scene = scene,
                name = name,
                value = value,
                units = units,
                details = details ?? ""
            });
        }

        private static void AddMeasurement(ValidationReport report, string scene, string name, float value, string units, string details)
        {
            AddMeasurement(report, scene, name, ValidationUtility.F(value), units, details);
        }

        private static void AddArticulation(
            ValidationReport report,
            string scene,
            string mechanism,
            Transform node,
            string test,
            string result,
            string evidence)
        {
            report.articulation.Add(new ArticulationRecord
            {
                scene = scene,
                mechanism = mechanism,
                node = node == null ? "missing" : ValidationUtility.TransformPath(node),
                test = test,
                result = result,
                evidence = evidence ?? ""
            });
        }

        private static void RenderPerspectiveShot(
            ValidationReport report,
            string sceneName,
            string shotName,
            Camera camera,
            string screenshotRoot,
            Vector3 position,
            Vector3 target,
            float fieldOfView,
            string note,
            float nearClip = 0.012f,
            float farClip = 45f)
        {
            camera.orthographic = false;
            camera.fieldOfView = fieldOfView;
            camera.nearClipPlane = nearClip;
            camera.farClipPlane = farClip;
            camera.transform.position = position;
            camera.transform.LookAt(target);
            ValidationUtility.RenderCameraShot(report, sceneName, shotName, camera, Path.Combine(screenshotRoot, shotName + ".png"), note, target);
        }

        private static void RenderGrazingFramed(
            ValidationReport report,
            string sceneName,
            string shotName,
            GameObject subject,
            Camera camera,
            string screenshotRoot,
            Vector3 direction,
            string[] keywords,
            bool firstRendererOnly,
            float margin,
            string note)
        {
            if (!ValidationUtility.TryComputeBounds(subject, out Bounds bounds))
                return;
            if (keywords != null && ValidationUtility.TryGetKeywordBounds(subject, keywords, firstRendererOnly, out Bounds keywordBounds, out int matched))
            {
                bounds = keywordBounds;
                note += "; keyword_matches=" + matched;
            }
            else if (keywords != null)
            {
                note += "; keyword_match=none_fallback_to_asset_bounds";
            }
            camera.orthographic = false;
            camera.fieldOfView = 43f;
            ValidationUtility.FrameCamera(camera, bounds, direction, margin, false);
            camera.nearClipPlane = 0.008f;
            camera.farClipPlane = 30f;
            note += "; grazing depth stress near=0.008 far=30";
            ValidationUtility.RenderCameraShot(report, sceneName, shotName, camera, Path.Combine(screenshotRoot, shotName + ".png"), note, bounds.center);
        }

        private static Transform FindExactTransform(GameObject root, string exactName)
        {
            foreach (var transform in root.GetComponentsInChildren<Transform>(true))
            {
                if (transform.name == exactName)
                    return transform;
            }
            return null;
        }

        private static MeshRenderer FindExactMeshRenderer(GameObject root, string exactName)
        {
            foreach (var renderer in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (renderer.transform.name == exactName)
                    return renderer;
            }
            return null;
        }

        private static bool TryMeasureSlopedPlateEndHeights(
            MeshRenderer renderer,
            float endBand,
            out float lowEndTop,
            out float highEndTop,
            out string evidence)
        {
            lowEndTop = float.NegativeInfinity;
            highEndTop = float.NegativeInfinity;
            evidence = "unmeasured";
            if (renderer == null)
                return false;
            var filter = renderer.GetComponent<MeshFilter>();
            if (filter == null || filter.sharedMesh == null)
                return false;

            Vector3[] vertices;
            try
            {
                vertices = filter.sharedMesh.vertices;
            }
            catch (Exception exception)
            {
                evidence = "mesh vertices unreadable: " + exception.Message;
                return false;
            }

            float lowZ = renderer.bounds.min.z;
            float highZ = renderer.bounds.max.z;
            int lowCount = 0;
            int highCount = 0;
            foreach (Vector3 vertex in vertices)
            {
                Vector3 world = renderer.transform.TransformPoint(vertex);
                if (world.z <= lowZ + endBand)
                {
                    lowEndTop = Mathf.Max(lowEndTop, world.y);
                    lowCount++;
                }
                if (world.z >= highZ - endBand)
                {
                    highEndTop = Mathf.Max(highEndTop, world.y);
                    highCount++;
                }
            }
            evidence = "endBand=" + ValidationUtility.F(endBand) + ", lowZ vertex count=" + lowCount +
                ", highZ vertex count=" + highCount + ", plate world z=" + ValidationUtility.F(lowZ) + ".." + ValidationUtility.F(highZ);
            return lowCount > 0 && highCount > 0;
        }

        private static bool TryMeasureAxialEndInnerX(
            MeshRenderer renderer,
            bool useMaximumZ,
            bool innerIsMaximumX,
            float endBand,
            out float innerX,
            out int count)
        {
            innerX = innerIsMaximumX ? float.NegativeInfinity : float.PositiveInfinity;
            count = 0;
            if (renderer == null)
                return false;
            var filter = renderer.GetComponent<MeshFilter>();
            if (filter == null || filter.sharedMesh == null)
                return false;

            Vector3[] vertices;
            try
            {
                vertices = filter.sharedMesh.vertices;
            }
            catch (Exception)
            {
                return false;
            }

            float endZ = useMaximumZ ? renderer.bounds.max.z : renderer.bounds.min.z;
            foreach (Vector3 vertex in vertices)
            {
                Vector3 world = renderer.transform.TransformPoint(vertex);
                bool inBand = useMaximumZ
                    ? world.z >= endZ - endBand
                    : world.z <= endZ + endBand;
                if (!inBand)
                    continue;
                innerX = innerIsMaximumX ? Mathf.Max(innerX, world.x) : Mathf.Min(innerX, world.x);
                count++;
            }
            return count > 0;
        }

        private static bool TryMeasureReducerDoorEndClearWidth(
            MeshRenderer firstReducer,
            MeshRenderer secondReducer,
            float endBand,
            out float clearWidth,
            out string evidence)
        {
            clearWidth = 0f;
            evidence = "unmeasured";
            if (firstReducer == null || secondReducer == null)
                return false;

            bool firstIsNegativeX = firstReducer.bounds.center.x < secondReducer.bounds.center.x;
            float firstInnerX;
            float secondInnerX;
            int firstCount;
            int secondCount;
            bool haveFirst = TryMeasureAxialEndInnerX(firstReducer, true, firstIsNegativeX, endBand, out firstInnerX, out firstCount);
            bool haveSecond = TryMeasureAxialEndInnerX(secondReducer, true, !firstIsNegativeX, endBand, out secondInnerX, out secondCount);
            if (!haveFirst || !haveSecond)
            {
                evidence = "door-end vertex samples missing: first=" + firstCount + ", second=" + secondCount;
                return false;
            }

            float negativeInnerX = firstIsNegativeX ? firstInnerX : secondInnerX;
            float positiveInnerX = firstIsNegativeX ? secondInnerX : firstInnerX;
            clearWidth = positiveInnerX - negativeInnerX;
            evidence = "door/high-Z end vertex scan, endBand=" + ValidationUtility.F(endBand) +
                ", negative-side innerX=" + ValidationUtility.F(negativeInnerX) +
                ", positive-side innerX=" + ValidationUtility.F(positiveInnerX) +
                ", sample counts=" + (firstCount + secondCount);
            return clearWidth > 0f;
        }

        private static List<Transform> FindTransformsContaining(GameObject root, string needle)
        {
            var matches = new List<Transform>();
            string lower = needle.ToLowerInvariant();
            foreach (var transform in root.GetComponentsInChildren<Transform>(true))
            {
                if (transform.name.ToLowerInvariant().Contains(lower))
                    matches.Add(transform);
            }
            return matches;
        }

        private static bool TryGetNamedRendererBounds(GameObject root, string needle, out Bounds bounds, out int matchedRenderers)
        {
            return ValidationUtility.TryGetKeywordBounds(root, new[] { needle }, false, out bounds, out matchedRenderers);
        }

        private static MeshRenderer FindExtremeNamedRenderer(GameObject root, string needle, bool maximumZ)
        {
            MeshRenderer selected = null;
            string lower = needle.ToLowerInvariant();
            foreach (var renderer in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (!ValidationUtility.TransformPath(renderer.transform).ToLowerInvariant().Contains(lower))
                    continue;
                if (selected == null)
                {
                    selected = renderer;
                    continue;
                }
                if (maximumZ)
                {
                    if (renderer.bounds.center.z > selected.bounds.center.z)
                        selected = renderer;
                }
                else if (renderer.bounds.center.z < selected.bounds.center.z)
                {
                    selected = renderer;
                }
            }
            return selected;
        }

        private static float MeshOriginOutsideDistance(Transform transform)
        {
            if (transform == null)
                return float.PositiveInfinity;
            var filter = transform.GetComponent<MeshFilter>();
            if (filter == null || filter.sharedMesh == null)
                return float.PositiveInfinity;
            Vector3 closest = filter.sharedMesh.bounds.ClosestPoint(Vector3.zero);
            return Vector3.Distance(closest, Vector3.zero);
        }

        private static string PivotEvidence(Transform transform)
        {
            if (transform == null)
                return "node missing";
            float outside = MeshOriginOutsideDistance(transform);
            string meshState = float.IsInfinity(outside)
                ? "no direct mesh"
                : "mesh-local origin outside bounds by " + ValidationUtility.F(outside) + " m";
            return "localPosition=" + ValidationUtility.Vec(transform.localPosition) +
                ", localEuler=" + ValidationUtility.Vec(transform.localEulerAngles) +
                ", parent=" + (transform.parent == null ? "<root>" : transform.parent.name) +
                ", " + meshState;
        }

        private static Vector3 RendererCenter(Transform transform)
        {
            var renderer = transform == null ? null : transform.GetComponent<MeshRenderer>();
            return renderer == null ? Vector3.zero : renderer.bounds.center;
        }

        private static bool TryComputeKeywordCenter(GameObject root, string needle, out Vector3 center)
        {
            center = Vector3.zero;
            if (!TryGetNamedRendererBounds(root, needle, out Bounds bounds, out int matched) || matched == 0)
                return false;
            center = bounds.center;
            return true;
        }

        private static bool TryMeasureRingAperture(MeshRenderer renderer, out float width, out float height, out string evidence)
        {
            width = 0f;
            height = 0f;
            evidence = "unmeasured";
            if (renderer == null)
                return false;
            var filter = renderer.GetComponent<MeshFilter>();
            if (filter == null || filter.sharedMesh == null)
                return false;

            string widthEvidence;
            string heightEvidence;
            bool haveWidth = TryMeasureLargestPlaneGap(
                filter.sharedMesh,
                renderer.localToWorldMatrix,
                1,
                renderer.bounds.center.y,
                0,
                out width,
                out widthEvidence);
            bool haveHeight = TryMeasureLargestPlaneGap(
                filter.sharedMesh,
                renderer.localToWorldMatrix,
                0,
                renderer.bounds.center.x,
                1,
                out height,
                out heightEvidence);
            evidence = "width scan: " + widthEvidence + "; height scan: " + heightEvidence;
            return haveWidth && haveHeight;
        }

        private static bool TryMeasureLargestPlaneGap(
            Mesh mesh,
            Matrix4x4 localToWorld,
            int planeAxis,
            float planeValue,
            int sampleAxis,
            out float largestGap,
            out string evidence)
        {
            largestGap = 0f;
            evidence = "no intersections";
            Vector3[] vertices = mesh.vertices;
            var world = new Vector3[vertices.Length];
            for (int i = 0; i < vertices.Length; i++)
                world[i] = localToWorld.MultiplyPoint3x4(vertices[i]);

            var samples = new List<float>();
            const float epsilon = 0.0000001f;
            for (int submesh = 0; submesh < mesh.subMeshCount; submesh++)
            {
                int[] triangles = mesh.GetTriangles(submesh);
                for (int i = 0; i + 2 < triangles.Length; i += 3)
                {
                    for (int edge = 0; edge < 3; edge++)
                    {
                        Vector3 a = world[triangles[i + edge]];
                        Vector3 b = world[triangles[i + (edge + 1) % 3]];
                        float da = a[planeAxis] - planeValue;
                        float db = b[planeAxis] - planeValue;
                        if (Mathf.Abs(da) < epsilon && Mathf.Abs(db) < epsilon)
                            continue;
                        if (da * db > 0f)
                            continue;
                        float denominator = da - db;
                        if (Mathf.Abs(denominator) < epsilon)
                            continue;
                        float t = da / denominator;
                        if (t < -epsilon || t > 1f + epsilon)
                            continue;
                        samples.Add(Mathf.Lerp(a[sampleAxis], b[sampleAxis], Mathf.Clamp01(t)));
                    }
                }
            }

            if (samples.Count < 2)
                return false;
            samples.Sort();
            var clusters = new List<float>();
            float sum = samples[0];
            int count = 1;
            for (int i = 1; i < samples.Count; i++)
            {
                if (samples[i] - samples[i - 1] <= 0.0015f)
                {
                    sum += samples[i];
                    count++;
                }
                else
                {
                    clusters.Add(sum / count);
                    sum = samples[i];
                    count = 1;
                }
            }
            clusters.Add(sum / count);
            if (clusters.Count < 2)
            {
                evidence = "only one intersection cluster at " + ValidationUtility.F(clusters[0]);
                return false;
            }

            int best = 0;
            largestGap = clusters[1] - clusters[0];
            for (int i = 1; i + 1 < clusters.Count; i++)
            {
                float gap = clusters[i + 1] - clusters[i];
                if (gap > largestGap)
                {
                    largestGap = gap;
                    best = i;
                }
            }

            var parts = new List<string>();
            foreach (float cluster in clusters)
                parts.Add(ValidationUtility.F(cluster));
            evidence = "clusters=[" + string.Join(",", parts) + "], largest gap " +
                ValidationUtility.F(clusters[best]) + ".." + ValidationUtility.F(clusters[best + 1]);
            return largestGap > 0.001f;
        }

        private static void CreateRectangularFrameProxy(GameObject root, string name, Vector3 center, float width, float height, float depth, Color color)
        {
            const float rail = 0.018f;
            // A wire-like scale witness only: one thin rectangle at the interface plus four thin
            // corner projection rails. It deliberately does not form a solid/adapter-like throat.
            ValidationUtility.CreateColoredBox(root, name + "_interface_left", center + new Vector3(-width * 0.5f, 0f, 0f), new Vector3(rail, height, rail), color, 0.15f, 0.28f);
            ValidationUtility.CreateColoredBox(root, name + "_interface_right", center + new Vector3(width * 0.5f, 0f, 0f), new Vector3(rail, height, rail), color, 0.15f, 0.28f);
            ValidationUtility.CreateColoredBox(root, name + "_interface_top", center + new Vector3(0f, height * 0.5f, 0f), new Vector3(width, rail, rail), color, 0.15f, 0.28f);
            ValidationUtility.CreateColoredBox(root, name + "_interface_bottom", center + new Vector3(0f, -height * 0.5f, 0f), new Vector3(width, rail, rail), color, 0.15f, 0.28f);
            foreach (int sx in new[] { -1, 1 })
            {
                foreach (int sy in new[] { -1, 1 })
                {
                    ValidationUtility.CreateColoredBox(
                        root,
                        name + "_projection_" + sx + "_" + sy,
                        center + new Vector3(sx * width * 0.5f, sy * height * 0.5f, depth * 0.5f),
                        new Vector3(rail, rail, depth),
                        color,
                        0.15f,
                        0.28f);
                }
            }
        }

        private static string BuildCalibration(Dictionary<string, LoadedAsset> assets, ValidationReport report, string screenshotRoot)
        {
            var root = StartScene(out var scene);
            const string sceneName = "Calibration";
            var camera = ValidationUtility.CreateCamera(root, "Validation camera");
            ValidationUtility.SetupEnvironment(root, Vector3.zero, 1.7f, true, -0.015f);

            var instance = ValidationUtility.InstantiateAsset(assets["unity_calibration_assembly"].prefab, root, "unity_calibration_assembly", Vector3.zero);
            RenderFramed(report, sceneName, "calibration_iso", instance, camera, screenshotRoot, new Vector3(1f, 0.70f, -1f), margin: 1.28f, note: "overall calibration assembly");
            RenderFramed(report, sceneName, "calibration_front", instance, camera, screenshotRoot, new Vector3(0f, 0.10f, -1f), margin: 1.25f, orthographic: true, note: "orthographic front axis/material check");
            RenderFramed(report, sceneName, "calibration_right", instance, camera, screenshotRoot, new Vector3(1f, 0.08f, 0f), margin: 1.25f, orthographic: true, note: "orthographic right axis check");
            RenderFramed(report, sceneName, "calibration_fit_closeup", instance, camera, screenshotRoot, new Vector3(0.85f, 0.48f, -1f), new[] { "assembly_base", "assembly_pin", "assembly_ring" }, margin: 1.45f, note: "pin/hole/ring fit, winding and contact-shadow check");

            return SaveScene(scene, sceneName);
        }

        private static string BuildTilingAssembly(Dictionary<string, LoadedAsset> assets, ValidationReport report, string screenshotRoot)
        {
            var root = StartScene(out var scene);
            const string sceneName = "TilingValidationAssembly";
            var camera = ValidationUtility.CreateCamera(root, "Validation camera");
            ValidationUtility.SetupEnvironment(root, new Vector3(0f, -0.8f, 0f), 6.0f, false);
            ValidationUtility.CreateColoredBox(root, "neutral ground below simplified tiling", new Vector3(0f, -2.62f, 0.2f), new Vector3(8f, 0.045f, 9f), new Color(0.145f, 0.155f, 0.160f, 1f), 0.02f, 0.30f);
            var positiveEndWall = ValidationUtility.CreateBackdropWall(root, "positive end neutral backdrop", new Vector3(0f, -0.35f, 4.45f), new Vector2(8f, 6f), true);
            var negativeEndWall = ValidationUtility.CreateBackdropWall(root, "negative end neutral backdrop", new Vector3(0f, -0.35f, -4.45f), new Vector2(8f, 6f), true);
            ValidationUtility.AddPointLight(root, "positive backdrop soft light", new Vector3(0f, 0.3f, 3.35f), 5.5f, 1.1f, new Color(0.65f, 0.75f, 1.0f));
            ValidationUtility.AddPointLight(root, "negative backdrop soft light", new Vector3(0f, 0.3f, -3.35f), 5.5f, 0.8f, new Color(0.65f, 0.75f, 1.0f));

            var instance = ValidationUtility.InstantiateAsset(assets["tiling_validation_assembly"].prefab, root, "tiling_validation_assembly", Vector3.zero);
            positiveEndWall.SetActive(false);
            negativeEndWall.SetActive(false);
            RenderPerspectiveShot(report, sceneName, "tiling_validation_iso", camera, screenshotRoot,
                new Vector3(7.4f, 4.1f, -8.2f), new Vector3(0f, -0.85f, 0.05f), 45f,
                "dimensional validation assembly overview; validation end walls temporarily hidden only for this exterior view", 0.02f, 35f);
            positiveEndWall.SetActive(true);
            negativeEndWall.SetActive(true);

            camera.orthographic = false;
            camera.fieldOfView = 55f;
            camera.transform.position = new Vector3(-2.45f, -1.10f, -3.75f);
            camera.transform.LookAt(new Vector3(-2.45f, -1.10f, 2.8f));
            camera.nearClipPlane = 0.015f;
            camera.farClipPlane = 30f;
            ValidationUtility.RenderCameraShot(report, sceneName, "tiling_validation_corridor_axis", camera, Path.Combine(screenshotRoot, "tiling_validation_corridor_axis.png"), "inside repeated simplified corridor; checks pitch cadence and seam doubling", new Vector3(-2.45f, -1.10f, 2.8f));

            camera.transform.position = new Vector3(1.95f, -0.92f, -3.75f);
            camera.transform.LookAt(new Vector3(1.95f, -0.92f, 2.8f));
            ValidationUtility.RenderCameraShot(report, sceneName, "tiling_validation_docking_axis", camera, Path.Combine(screenshotRoot, "tiling_validation_docking_axis.png"), "inside repeated simplified docking tunnel; checks pitch cadence and ring seam doubling", new Vector3(1.95f, -0.92f, 2.8f));

            return SaveScene(scene, sceneName);
        }

        private static string BuildProductionTiling(Dictionary<string, LoadedAsset> assets, ValidationReport report, string screenshotRoot)
        {
            var root = StartScene(out var scene);
            const string sceneName = "ProductionTiling";
            var camera = ValidationUtility.CreateCamera(root, "Validation camera");
            ValidationUtility.SetupEnvironment(root, new Vector3(0f, -0.7f, 0f), 7.0f, false);

            const float corridorX = 3.0f;
            const float tunnelX = -3.0f;
            const float corridorY = -2.25f;

            for (int i = 0; i < 5; i++)
            {
                float z = (i - 2) * 1.20f;
                ValidationUtility.InstantiateAsset(
                    assets["airlock_corridor_module"].prefab,
                    root,
                    "corridor_module_" + i,
                    new Vector3(corridorX, corridorY, z));
            }

            // Sparse collar placement: only two of the four interfaces receive the trim.
            ValidationUtility.InstantiateAsset(assets["airlock_corridor_connection_trim"].prefab, root, "connection_trim_sparse_0", new Vector3(corridorX, corridorY, -0.60f));
            ValidationUtility.InstantiateAsset(assets["airlock_corridor_connection_trim"].prefab, root, "connection_trim_sparse_1", new Vector3(corridorX, corridorY, 1.80f));

            ValidationUtility.InstantiateAsset(assets["docking_tunnel_ring"].prefab, root, "docking_ring_entry", new Vector3(tunnelX, 0f, -2.94f));
            for (int i = 0; i < 5; i++)
            {
                float z = (i - 2) * 0.98f;
                ValidationUtility.InstantiateAsset(
                    assets["docking_tunnel_midsection"].prefab,
                    root,
                    "docking_midsection_" + i,
                    new Vector3(tunnelX, 0f, z));
            }

            // Interior practicals: the modeled emissive lenses identify lamp positions, but these
            // small real-time lights are what exposes contact-shadow behavior in batch renders.
            for (int i = -2; i <= 2; i++)
            {
                ValidationUtility.AddPointLight(root, "corridor interior practical " + i, new Vector3(corridorX, corridorY + 1.82f, i * 1.2f), 2.4f, 1.45f, new Color(1.0f, 0.66f, 0.38f));
                ValidationUtility.AddPointLight(root, "tunnel interior practical " + i, new Vector3(tunnelX, -0.72f, i * 0.98f), 3.2f, 1.75f, new Color(1.0f, 0.70f, 0.45f));
            }
            ValidationUtility.CreateColoredBox(root, "neutral ground below production tiling", new Vector3(0f, -2.76f, 0.25f), new Vector3(12f, 0.045f, 9.5f), new Color(0.145f, 0.155f, 0.160f, 1f), 0.02f, 0.30f);
            var positiveEndWall = ValidationUtility.CreateBackdropWall(root, "positive end neutral backdrop", new Vector3(0f, -0.45f, 4.65f), new Vector2(12f, 7f), true);
            var negativeEndWall = ValidationUtility.CreateBackdropWall(root, "negative end neutral backdrop", new Vector3(0f, -0.45f, -4.65f), new Vector2(12f, 7f), true);
            ValidationUtility.AddPointLight(root, "positive backdrop soft light", new Vector3(0f, -0.1f, 3.55f), 6.5f, 1.2f, new Color(0.65f, 0.75f, 1.0f));
            ValidationUtility.AddPointLight(root, "negative backdrop soft light", new Vector3(0f, -0.1f, -3.55f), 6.5f, 0.85f, new Color(0.65f, 0.75f, 1.0f));

            if (!ValidationUtility.TryComputeBounds(root, out Bounds allBounds))
                allBounds = new Bounds(Vector3.zero, Vector3.one);
            positiveEndWall.SetActive(false);
            negativeEndWall.SetActive(false);
            RenderPerspectiveShot(report, sceneName, "production_tiling_exterior_iso", camera, screenshotRoot,
                new Vector3(7.2f, 3.4f, -7.0f), new Vector3(0f, -1.15f, 0.0f), 45f,
                "production corridor modules and docking modules tiled side by side; sparse collar placement visible; validation end walls temporarily hidden only for this exterior view", 0.025f, 40f);
            positiveEndWall.SetActive(true);
            negativeEndWall.SetActive(true);

            camera.orthographic = false;
            camera.fieldOfView = 54f;
            camera.nearClipPlane = 0.012f;
            camera.farClipPlane = 35f;
            camera.transform.position = new Vector3(corridorX, corridorY + 1.18f, -3.65f);
            camera.transform.LookAt(new Vector3(corridorX, corridorY + 1.18f, 3.2f));
            ValidationUtility.RenderCameraShot(report, sceneName, "production_corridor_axis_tiling", camera, Path.Combine(screenshotRoot, "production_corridor_axis_tiling.png"), "inside production corridor at eye height; sparse trims at z=-0.60 and z=1.80", new Vector3(corridorX, corridorY + 1.18f, 3.2f));

            camera.transform.position = new Vector3(tunnelX, -1.05f, -3.75f);
            camera.transform.LookAt(new Vector3(tunnelX, -1.05f, 3.2f));
            ValidationUtility.RenderCameraShot(report, sceneName, "production_docking_axis_tiling", camera, Path.Combine(screenshotRoot, "production_docking_axis_tiling.png"), "inside production docking tunnel at walkway eye height; repeated 0.98 m pitch and entry ring", new Vector3(tunnelX, -1.05f, 3.2f));

            camera.fieldOfView = 38f;
            camera.transform.position = new Vector3(corridorX - 0.34f, corridorY + 1.32f, -2.55f);
            camera.transform.LookAt(new Vector3(corridorX, corridorY + 1.15f, -0.58f));
            ValidationUtility.RenderCameraShot(report, sceneName, "production_trim_joint_closeup", camera, Path.Combine(screenshotRoot, "production_trim_joint_closeup.png"), "sparse airlock connection collar at tiled interface; gasket/fishplate/contact-shadow inspection", new Vector3(corridorX, corridorY + 1.15f, -0.58f));

            camera.transform.position = new Vector3(tunnelX + 1.55f, -0.68f, -1.65f);
            camera.transform.LookAt(new Vector3(tunnelX, -1.42f, -0.98f));
            ValidationUtility.RenderCameraShot(report, sceneName, "production_docking_splice_closeup", camera, Path.Combine(screenshotRoot, "production_docking_splice_closeup.png"), "docking midsection seam closeup; splice/gasket overlap and tiling z-fighting inspection", new Vector3(tunnelX, -1.42f, -0.98f));

            return SaveScene(scene, sceneName);
        }


        private static string BuildCorridorVariantTiling(Dictionary<string, LoadedAsset> assets, ValidationReport report, string screenshotRoot)
        {
            var root = StartScene(out var scene);
            const string sceneName = "CorridorVariantTiling";
            var camera = ValidationUtility.CreateCamera(root, "Validation camera");
            ValidationUtility.SetupEnvironment(root, new Vector3(0f, -0.75f, 0f), 6.5f, false);

            const float corridorX = 0f;
            const float corridorY = -2.25f;
            string[] moduleAssets =
            {
                "airlock_corridor_module",
                "airlock_corridor_plain_variant",
                "airlock_corridor_module",
                "airlock_corridor_damaged_variant",
                "airlock_corridor_plain_variant"
            };
            GameObject plainModule = null;
            GameObject damagedModule = null;
            for (int i = 0; i < moduleAssets.Length; i++)
            {
                float z = (i - 2) * 1.20f;
                var module = ValidationUtility.InstantiateAsset(
                    assets[moduleAssets[i]].prefab,
                    root,
                    "variant_sequence_" + i + "_" + moduleAssets[i],
                    new Vector3(corridorX, corridorY, z));
                if (i == 1)
                    plainModule = module;
                if (i == 3)
                    damagedModule = module;
            }

            // Sparse collars straddle the plain/normal and damaged/plain interfaces rather than every joint.
            ValidationUtility.InstantiateAsset(assets["airlock_corridor_connection_trim"].prefab, root, "variant_trim_plain_normal_joint", new Vector3(corridorX, corridorY, -0.60f));
            ValidationUtility.InstantiateAsset(assets["airlock_corridor_connection_trim"].prefab, root, "variant_trim_damaged_plain_joint", new Vector3(corridorX, corridorY, 1.80f));

            // Practical lights are deliberately omitted inside the damaged module. Neighboring
            // normal/plain modules retain warm working light; the damaged bay receives only a dim
            // cool inspection spill so its light-out state remains readable in the axis shot.
            float[] litModuleZ = { -2.4f, -1.2f, 0f, 2.4f };
            for (int i = 0; i < litModuleZ.Length; i++)
                ValidationUtility.AddPointLight(root, "variant corridor practical " + i, new Vector3(corridorX, corridorY + 1.82f, litModuleZ[i]), 2.3f, 1.35f, new Color(1.0f, 0.66f, 0.38f));
            ValidationUtility.AddPointLight(root, "damaged module dim inspection spill", new Vector3(corridorX + 0.30f, corridorY + 1.25f, 1.20f), 2.0f, 0.20f, new Color(0.45f, 0.62f, 1.0f));

            ValidationUtility.CreateColoredBox(root, "variant corridor neutral ground", new Vector3(0f, -2.76f, 0.25f), new Vector3(6.5f, 0.045f, 9.3f), new Color(0.145f, 0.155f, 0.160f, 1f), 0.02f, 0.30f);
            var positiveEndWall = ValidationUtility.CreateBackdropWall(root, "variant positive end neutral backdrop", new Vector3(0f, -0.45f, 4.65f), new Vector2(7f, 6.5f), true);
            var negativeEndWall = ValidationUtility.CreateBackdropWall(root, "variant negative end neutral backdrop", new Vector3(0f, -0.45f, -4.65f), new Vector2(7f, 6.5f), true);
            ValidationUtility.AddPointLight(root, "variant positive backdrop soft light", new Vector3(0f, -0.1f, 3.55f), 6.0f, 1.0f, new Color(0.65f, 0.75f, 1.0f));
            ValidationUtility.AddPointLight(root, "variant negative backdrop soft light", new Vector3(0f, -0.1f, -3.55f), 6.0f, 0.8f, new Color(0.65f, 0.75f, 1.0f));

            positiveEndWall.SetActive(false);
            negativeEndWall.SetActive(false);
            RenderPerspectiveShot(report, sceneName, "corridor_variant_exterior_iso", camera, screenshotRoot,
                new Vector3(4.2f, 2.8f, -6.3f), new Vector3(0f, -1.10f, 0f), 45f,
                "five-module corridor sequence normal/plain/normal/damaged/plain at exact 1.20 m pitch; end walls hidden only for exterior view", 0.025f, 35f);
            positiveEndWall.SetActive(true);
            negativeEndWall.SetActive(true);

            camera.orthographic = false;
            camera.fieldOfView = 54f;
            camera.nearClipPlane = 0.012f;
            camera.farClipPlane = 32f;
            camera.transform.position = new Vector3(corridorX, corridorY + 1.18f, -3.62f);
            camera.transform.LookAt(new Vector3(corridorX, corridorY + 1.18f, 3.15f));
            ValidationUtility.RenderCameraShot(report, sceneName, "corridor_variant_axis_tiling", camera, Path.Combine(screenshotRoot, "corridor_variant_axis_tiling.png"), "inside mixed corridor at eye height; plain modules break repetition while damaged module remains dark but tiled", new Vector3(corridorX, corridorY + 1.18f, 3.15f));

            camera.fieldOfView = 38f;
            camera.transform.position = new Vector3(corridorX - 0.34f, corridorY + 1.32f, 0.28f);
            camera.transform.LookAt(new Vector3(corridorX, corridorY + 1.15f, 1.82f));
            ValidationUtility.RenderCameraShot(report, sceneName, "corridor_variant_damaged_plain_trim_joint", camera, Path.Combine(screenshotRoot, "corridor_variant_damaged_plain_trim_joint.png"), "sparse collar straddling damaged/plain module interface; verifies damage remains inside the 1.20 m module envelopes", new Vector3(corridorX, corridorY + 1.15f, 1.82f));

            RenderFramed(report, sceneName, "corridor_variant_plain_service_in_tiling", plainModule, camera, screenshotRoot,
                new Vector3(1f, 0.30f, -0.55f), new[] { "plain_service_access_panel", "plain_service_panel_inset", "plain_service_pull_handle" }, false, 1.42f, false,
                "plain module service plate in the tiled sequence; checks replacement value rather than a simple deleted window");
            camera.fieldOfView = 42f;
            camera.transform.position = new Vector3(corridorX - 0.30f, corridorY + 1.20f, 0.58f);
            camera.transform.LookAt(new Vector3(corridorX + 0.53f, corridorY + 0.98f, 1.18f));
            ValidationUtility.RenderCameraShot(report, sceneName, "corridor_variant_damaged_bay_in_tiling", camera, Path.Combine(screenshotRoot, "corridor_variant_damaged_bay_in_tiling.png"), "interior view across the damaged module exposed service bay while neighboring modules remain tiled; hanging cover stays inside the envelope", new Vector3(corridorX + 0.53f, corridorY + 0.98f, 1.18f));
            RenderFramed(report, sceneName, "corridor_variant_broken_window_in_tiling", damagedModule, camera, screenshotRoot,
                new Vector3(1f, 0.30f, -0.55f), new[] { "window_glass_shard", "window_retainer", "window_scorch" }, false, 1.45f, false,
                "damaged module fractured window and loose retainer evidence within an otherwise continuous corridor");

            AddMeasurement(report, sceneName, "variant sequence authored center pitch", 1.20f, "m",
                "module centers are explicitly placed at -2.40,-1.20,0,1.20,2.40 m in the mixed sequence");
            if (ValidationUtility.TryComputeBounds(damagedModule, out Bounds damagedBounds))
            {
                AddMeasurement(report, sceneName, "damaged corridor measured Unity axial size", damagedBounds.size.z, "m",
                    "renderer-bounds axial envelope of the damaged module; should remain 1.20 m so damage does not intrude into neighboring modules");
            }
            if (ValidationUtility.TryComputeBounds(plainModule, out Bounds plainBounds))
            {
                AddMeasurement(report, sceneName, "plain corridor measured Unity axial size", plainBounds.size.z, "m",
                    "renderer-bounds axial envelope of the plain module; should remain 1.20 m for direct replacement tiling");
            }

            Transform damagedFrame = FindExactTransform(damagedModule, "corridor_end_frame_0");
            var damagedFrameRenderer = damagedFrame == null ? null : damagedFrame.GetComponent<MeshRenderer>();
            if (damagedFrameRenderer != null && TryMeasureRingAperture(damagedFrameRenderer, out float damagedWidth, out float damagedHeight, out string damagedEvidence))
            {
                AddMeasurement(report, sceneName, "damaged corridor measured clear opening width", damagedWidth, "m",
                    "mesh-plane intersection measurement of damaged corridor end frame; " + damagedEvidence);
                AddMeasurement(report, sceneName, "damaged corridor measured clear opening height", damagedHeight, "m",
                    "mesh-plane intersection measurement of damaged corridor end frame; " + damagedEvidence);
            }
            Transform plainFrame = FindExactTransform(plainModule, "corridor_end_frame_0");
            var plainFrameRenderer = plainFrame == null ? null : plainFrame.GetComponent<MeshRenderer>();
            if (plainFrameRenderer != null && TryMeasureRingAperture(plainFrameRenderer, out float plainWidth, out float plainHeight, out string plainEvidence))
            {
                AddMeasurement(report, sceneName, "plain corridor measured clear opening width", plainWidth, "m",
                    "mesh-plane intersection measurement of plain corridor end frame; " + plainEvidence);
                AddMeasurement(report, sceneName, "plain corridor measured clear opening height", plainHeight, "m",
                    "mesh-plane intersection measurement of plain corridor end frame; " + plainEvidence);
            }

            return SaveScene(scene, sceneName);
        }


        private static string BuildDoorPlusCorridor(Dictionary<string, LoadedAsset> assets, ValidationReport report, string screenshotRoot)
        {
            var root = StartScene(out var scene);
            const string sceneName = "DoorPlusCorridor";
            var camera = ValidationUtility.CreateCamera(root, "Validation camera");
            ValidationUtility.SetupEnvironment(root, new Vector3(0f, 1.05f, 0.9f), 2.7f, true, -0.085f);

            var corridorA = ValidationUtility.InstantiateAsset(assets["airlock_corridor_module"].prefab, root, "corridor_module_a", new Vector3(0f, 0f, 0f));
            var corridorB = ValidationUtility.InstantiateAsset(assets["airlock_corridor_module"].prefab, root, "corridor_module_b", new Vector3(0f, 0f, 1.20f));
            var trim = ValidationUtility.InstantiateAsset(assets["airlock_corridor_connection_trim"].prefab, root, "connection_trim_module_joint", new Vector3(0f, 0f, 0.60f));
            var adapter = ValidationUtility.InstantiateAsset(assets["airlock_door_corridor_adapter"].prefab, root, "airlock_door_corridor_adapter", new Vector3(0f, 0f, 1.80f));
            adapter.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            var door = ValidationUtility.InstantiateAsset(assets["airlock_pressure_door"].prefab, root, "airlock_pressure_door_structural_flush", new Vector3(0f, 0f, 1.91f));
            door.transform.rotation = Quaternion.Euler(0f, 180f, 0f);

            // Nominal installation assumption: the nearest face of the pressure-door frame is flush
            // with the positive end face of the final corridor end frame at z=1.80 m.
            ValidationUtility.CreateColoredBox(
                root,
                "cyan interface plane witness at corridor positive end",
                new Vector3(1.02f, 1.12f, 1.80f),
                new Vector3(0.020f, 2.24f, 0.020f),
                new Color(0.05f, 0.80f, 1.0f, 1f),
                0.10f,
                0.35f);

            for (int i = 0; i < 2; i++)
            {
                ValidationUtility.AddPointLight(root, "corridor assembly practical " + i, new Vector3(0f, 1.82f, i * 1.2f), 2.2f, 1.35f, new Color(1.0f, 0.68f, 0.40f));
            }
            ValidationUtility.AddPointLight(root, "door face soft fill", new Vector3(0f, 1.35f, 0.35f), 3.0f, 0.85f, new Color(0.58f, 0.72f, 1.0f));
            ValidationUtility.AddPointLight(root, "threshold interface low fill", new Vector3(0f, 0.42f, 1.20f), 2.2f, 1.15f, new Color(0.55f, 0.70f, 1.0f));
            ValidationUtility.AddPointLight(root, "adapter interface inspection fill", new Vector3(0.22f, 0.72f, 1.62f), 1.65f, 1.35f, new Color(1.0f, 0.70f, 0.43f));

            Transform positiveFrame = FindExactTransform(corridorB, "corridor_end_frame_0");
            Transform positiveThreshold = FindExactTransform(corridorB, "corridor_floor_threshold_0");
            Transform doorFrameLeft = FindExactTransform(door, "frame_left");
            Transform doorFrameRight = FindExactTransform(door, "frame_right");
            Transform doorFrameHeader = FindExactTransform(door, "frame_header");
            Transform doorFrameSill = FindExactTransform(door, "frame_sill");
            Transform doorThreshold = FindExactTransform(door, "wall_threshold");
            Transform corridorFloorGrid = FindExactTransform(corridorB, "floor_grate_grid");
            Transform corridorCeilingGrid = FindExactTransform(corridorB, "ceiling_grate_grid");

            var positiveFrameRenderer = positiveFrame == null ? null : positiveFrame.GetComponent<MeshRenderer>();
            var positiveThresholdRenderer = positiveThreshold == null ? null : positiveThreshold.GetComponent<MeshRenderer>();
            var doorThresholdRenderer = doorThreshold == null ? null : doorThreshold.GetComponent<MeshRenderer>();
            var sillRenderer = doorFrameSill == null ? null : doorFrameSill.GetComponent<MeshRenderer>();
            var floorGridRenderer = corridorFloorGrid == null ? null : corridorFloorGrid.GetComponent<MeshRenderer>();
            var ceilingGridRenderer = corridorCeilingGrid == null ? null : corridorCeilingGrid.GetComponent<MeshRenderer>();

            Bounds doorFrameBounds;
            int doorFrameMatches;
            bool haveDoorFrame = TryGetNamedRendererBounds(door, "frame_", out doorFrameBounds, out doorFrameMatches);

            if (positiveFrameRenderer != null && haveDoorFrame)
            {
                float structuralGap = doorFrameBounds.min.z - positiveFrameRenderer.bounds.max.z;
                AddMeasurement(report, sceneName, "door frame to corridor end-frame axial gap", structuralGap, "m",
                    "positive means a gap, negative means intersection; nominal placement uses flush frame faces; corridor end maxZ=" + ValidationUtility.F(positiveFrameRenderer.bounds.max.z) +
                    ", door frame minZ=" + ValidationUtility.F(doorFrameBounds.min.z));
            }
            if (positiveThresholdRenderer != null && doorThresholdRenderer != null)
            {
                float overlap = positiveThresholdRenderer.bounds.max.z - doorThresholdRenderer.bounds.min.z;
                AddMeasurement(report, sceneName, "corridor end threshold into door threshold axial overlap", overlap, "m",
                    "positive means axial overlap; corridor threshold maxZ=" + ValidationUtility.F(positiveThresholdRenderer.bounds.max.z) +
                    ", door threshold minZ=" + ValidationUtility.F(doorThresholdRenderer.bounds.min.z));
                float xOverlap = Mathf.Min(positiveThresholdRenderer.bounds.max.x, doorThresholdRenderer.bounds.max.x) -
                    Mathf.Max(positiveThresholdRenderer.bounds.min.x, doorThresholdRenderer.bounds.min.x);
                float yOverlap = Mathf.Min(positiveThresholdRenderer.bounds.max.y, doorThresholdRenderer.bounds.max.y) -
                    Mathf.Max(positiveThresholdRenderer.bounds.min.y, doorThresholdRenderer.bounds.min.y);
                AddMeasurement(report, sceneName, "threshold overlap x-direction clearance width", xOverlap, "m",
                    "positive means the axially overlapping parts also overlap across x");
                AddMeasurement(report, sceneName, "threshold overlap vertical clearance height", yOverlap, "m",
                    "positive means the axially overlapping parts also overlap across y");
                AddMeasurement(report, sceneName, "threshold volumetric intersection", overlap > 0f && xOverlap > 0f && yOverlap > 0f ? "confirmed" : "not confirmed", "",
                    "uses renderer bounds as a conservative intersection proxy; shifting the door +" + ValidationUtility.F(Mathf.Max(0f, overlap)) +
                    " m to remove axial overlap would open the same amount as a structural frame gap");
            }
            if (floorGridRenderer != null && doorThresholdRenderer != null)
            {
                float delta = floorGridRenderer.bounds.max.y - doorThresholdRenderer.bounds.max.y;
                AddMeasurement(report, sceneName, "corridor floor grate top minus door threshold top", delta, "m",
                    "positive means corridor walking grate is higher; floor grate topY=" + ValidationUtility.F(floorGridRenderer.bounds.max.y) +
                    ", door threshold topY=" + ValidationUtility.F(doorThresholdRenderer.bounds.max.y));
            }
            if (floorGridRenderer != null && sillRenderer != null)
            {
                float delta = floorGridRenderer.bounds.max.y - sillRenderer.bounds.max.y;
                AddMeasurement(report, sceneName, "corridor floor grate top minus door frame sill top", delta, "m",
                    "positive means corridor walking grate is higher; sill topY=" + ValidationUtility.F(sillRenderer.bounds.max.y));
            }
            if (ceilingGridRenderer != null && doorFrameHeader != null)
            {
                AddMeasurement(report, sceneName, "ceiling grate lower surface reference", ceilingGridRenderer.bounds.min.y, "m",
                    "corridor ceiling-grate lower bound; compare with authored clear opening heights rather than renderer outer bounds");
            }
            if (doorFrameLeft != null && doorFrameRight != null)
            {
                var leftRenderer = doorFrameLeft.GetComponent<MeshRenderer>();
                var rightRenderer = doorFrameRight.GetComponent<MeshRenderer>();
                if (leftRenderer != null && rightRenderer != null)
                {
                    float horizontalCenterOffset = (leftRenderer.bounds.center.x + rightRenderer.bounds.center.x) * 0.5f;
                    AddMeasurement(report, sceneName, "door frame center x offset from corridor centerline", horizontalCenterOffset, "m",
                        "corridor modules are centered at x=0; renderer-center average is a symmetry check, not a clear-opening measurement");
                }
            }

            var adapterCorridorBackingRenderer = FindExactMeshRenderer(adapter, "corridor_backing_ring");
            var adapterDoorBackingRenderer = FindExactMeshRenderer(adapter, "door_backing_ring");
            var adapterBridgeRenderer = FindExactMeshRenderer(adapter, "threshold_bridge");
            var adapterReducerLeftRenderer = FindExactMeshRenderer(adapter, "jamb_reducer_left");
            var adapterReducerRightRenderer = FindExactMeshRenderer(adapter, "jamb_reducer_right");
            var adapterStopLeftRenderer = FindExactMeshRenderer(adapter, "jamb_inner_stop_left");
            var adapterStopRightRenderer = FindExactMeshRenderer(adapter, "jamb_inner_stop_right");

            Bounds adapterBounds;
            bool haveAdapterBounds = ValidationUtility.TryComputeBounds(adapter, out adapterBounds);
            if (haveAdapterBounds)
            {
                AddMeasurement(report, sceneName, "adapter axial span relative to flush interface",
                    ValidationUtility.F(adapterBounds.min.z - 1.80f) + " .. +" + ValidationUtility.F(adapterBounds.max.z - 1.80f), "m",
                    "negative side is corridor/inboard and positive side is door/outboard after the 180-degree installation rotation; adapter world z=" +
                    ValidationUtility.F(adapterBounds.min.z) + ".." + ValidationUtility.F(adapterBounds.max.z));
                AddMeasurement(report, sceneName, "adapter straddles zero-thickness structural interface",
                    adapterBounds.min.z < 1.80f && adapterBounds.max.z > 1.80f ? "yes" : "no", "",
                    "the adapter is a clamping/transition shell across the interface, not an axial spacer");
            }
            if (adapterCorridorBackingRenderer != null && adapterDoorBackingRenderer != null)
            {
                AddMeasurement(report, sceneName, "adapter backing-ring axial spans",
                    "corridor z " + ValidationUtility.F(adapterCorridorBackingRenderer.bounds.min.z) + ".." + ValidationUtility.F(adapterCorridorBackingRenderer.bounds.max.z) +
                    "; door z " + ValidationUtility.F(adapterDoorBackingRenderer.bounds.min.z) + ".." + ValidationUtility.F(adapterDoorBackingRenderer.bounds.max.z), "m",
                    "surface-mounted backing rings are deliberately separated from the zero-thickness interface by the reducer shell depth");
            }
            if (adapterBridgeRenderer != null && positiveThresholdRenderer != null)
            {
                float axialCoverage = Mathf.Min(adapterBridgeRenderer.bounds.max.z, positiveThresholdRenderer.bounds.max.z) -
                    Mathf.Max(adapterBridgeRenderer.bounds.min.z, positiveThresholdRenderer.bounds.min.z);
                AddMeasurement(report, sceneName, "adapter bridge/corridor-threshold axial coverage", axialCoverage, "m",
                    "positive means the removable bridge overlaps the corridor end threshold rather than relying on a host-asset translation");
            }
            if (adapterBridgeRenderer != null && doorThresholdRenderer != null)
            {
                float axialCoverage = Mathf.Min(adapterBridgeRenderer.bounds.max.z, doorThresholdRenderer.bounds.max.z) -
                    Mathf.Max(adapterBridgeRenderer.bounds.min.z, doorThresholdRenderer.bounds.min.z);
                AddMeasurement(report, sceneName, "adapter bridge/door-threshold axial coverage", axialCoverage, "m",
                    "positive means the removable bridge laps across the pressure-door threshold");
            }
            if (adapterBridgeRenderer != null && positiveThresholdRenderer != null && doorThresholdRenderer != null)
            {
                float overlapZoneMin = Mathf.Max(positiveThresholdRenderer.bounds.min.z, doorThresholdRenderer.bounds.min.z);
                float overlapZoneMax = Mathf.Min(positiveThresholdRenderer.bounds.max.z, doorThresholdRenderer.bounds.max.z);
                bool spansOverlapZone = adapterBridgeRenderer.bounds.min.z <= overlapZoneMin - 0.002f &&
                    adapterBridgeRenderer.bounds.max.z >= overlapZoneMax + 0.002f;
                AddMeasurement(report, sceneName, "adapter threshold bridge covers host overlap zone", spansOverlapZone ? "yes" : "no", "",
                    "the bridge must cover the measured 17.5 mm axial overlap zone, not the full length of either host threshold; bridge z=" +
                    ValidationUtility.F(adapterBridgeRenderer.bounds.min.z) + ".." + ValidationUtility.F(adapterBridgeRenderer.bounds.max.z) +
                    "; overlap zone z=" + ValidationUtility.F(overlapZoneMin) + ".." + ValidationUtility.F(overlapZoneMax));

                float corridorEndTop;
                float doorEndTop;
                string bridgeEndEvidence;
                if (TryMeasureSlopedPlateEndHeights(adapterBridgeRenderer, 0.025f, out corridorEndTop, out doorEndTop, out bridgeEndEvidence))
                {
                    if (floorGridRenderer != null)
                    {
                        AddMeasurement(report, sceneName, "adapter corridor-end bridge top minus corridor grate top", corridorEndTop - floorGridRenderer.bounds.max.y, "m",
                            "mesh-vertex end measurement; near zero means the high/corridor end lands on the corridor walking datum; " + bridgeEndEvidence);
                    }
                    AddMeasurement(report, sceneName, "adapter door-end bridge top minus door threshold top", doorEndTop - doorThresholdRenderer.bounds.max.y, "m",
                        "mesh-vertex end measurement; near zero means the low/door end lands on the pressure-door threshold datum; " + bridgeEndEvidence);
                    AddMeasurement(report, sceneName, "adapter threshold bridge corridor-to-door drop", corridorEndTop - doorEndTop, "m",
                        "positive means the bridge falls toward the pressure door; target is the measured 6 mm host walking-surface datum difference");
                }
                else
                {
                    AddMeasurement(report, sceneName, "adapter threshold end height measurement", "incomplete", "", bridgeEndEvidence);
                }
            }
            if (adapterStopLeftRenderer != null && adapterStopRightRenderer != null)
            {
                MeshRenderer negativeStop = adapterStopLeftRenderer.bounds.center.x < adapterStopRightRenderer.bounds.center.x
                    ? adapterStopLeftRenderer
                    : adapterStopRightRenderer;
                MeshRenderer positiveStop = negativeStop == adapterStopLeftRenderer ? adapterStopRightRenderer : adapterStopLeftRenderer;
                float sealClearWidth = positiveStop.bounds.min.x - negativeStop.bounds.max.x;
                AddMeasurement(report, sceneName, "adapter continuous jamb-seal clear width", sealClearWidth, "m",
                    "compressible rubber stop inner-face separation; intended to remain at or outside the 1.08 m hard pressure-door bottleneck");
            }
            float adapterReducerClearWidth;
            string adapterReducerEvidence;
            if (TryMeasureReducerDoorEndClearWidth(adapterReducerLeftRenderer, adapterReducerRightRenderer, 0.012f, out adapterReducerClearWidth, out adapterReducerEvidence))
            {
                AddMeasurement(report, sceneName, "adapter hard reducer door-end clear width", adapterReducerClearWidth, "m",
                    adapterReducerEvidence);
                AddMeasurement(report, sceneName, "adapter preserves pressure-door bottleneck", adapterReducerClearWidth >= 1.079f ? "yes" : "review", "",
                    "hard reducer sheet clear width at the door end is compared with the measured/authored 1.08 m door-frame bottleneck; rubber seals remain compressible trim");
            }
            else
            {
                AddMeasurement(report, sceneName, "adapter hard reducer door-end clear width", "incomplete", "m", adapterReducerEvidence);
            }

            float corridorClearWidth = 0f;
            float corridorClearHeight = 0f;
            string corridorApertureEvidence = "unmeasured";
            bool haveCorridorAperture = positiveFrameRenderer != null &&
                TryMeasureRingAperture(positiveFrameRenderer, out corridorClearWidth, out corridorClearHeight, out corridorApertureEvidence);
            float doorClearWidth = 0f;
            float doorClearHeight = 0f;
            bool haveDoorAperture = false;
            string doorApertureEvidence = "unmeasured";
            var doorLeftRenderer = doorFrameLeft == null ? null : doorFrameLeft.GetComponent<MeshRenderer>();
            var doorRightRenderer = doorFrameRight == null ? null : doorFrameRight.GetComponent<MeshRenderer>();
            var doorHeaderRenderer = doorFrameHeader == null ? null : doorFrameHeader.GetComponent<MeshRenderer>();
            if (doorLeftRenderer != null && doorRightRenderer != null && doorHeaderRenderer != null && sillRenderer != null)
            {
                float leftInner = doorLeftRenderer.bounds.center.x < doorRightRenderer.bounds.center.x
                    ? doorLeftRenderer.bounds.max.x
                    : doorRightRenderer.bounds.max.x;
                float rightInner = doorLeftRenderer.bounds.center.x < doorRightRenderer.bounds.center.x
                    ? doorRightRenderer.bounds.min.x
                    : doorLeftRenderer.bounds.min.x;
                doorClearWidth = rightInner - leftInner;
                doorClearHeight = doorHeaderRenderer.bounds.min.y - sillRenderer.bounds.max.y;
                haveDoorAperture = doorClearWidth > 0f && doorClearHeight > 0f;
                doorApertureEvidence = "box-frame inner faces: width " + ValidationUtility.F(leftInner) + ".." + ValidationUtility.F(rightInner) +
                    ", height " + ValidationUtility.F(sillRenderer.bounds.max.y) + ".." + ValidationUtility.F(doorHeaderRenderer.bounds.min.y);
            }

            if (haveCorridorAperture)
            {
                AddMeasurement(report, sceneName, "corridor measured clear opening width", corridorClearWidth, "m",
                    "mesh-plane intersection measurement of corridor_end_frame_0 inner aperture, not authored dimensions; " + corridorApertureEvidence);
                AddMeasurement(report, sceneName, "corridor measured clear opening height", corridorClearHeight, "m",
                    "mesh-plane intersection measurement of corridor_end_frame_0 inner aperture, not authored dimensions; " + corridorApertureEvidence);
            }
            if (haveDoorAperture)
            {
                AddMeasurement(report, sceneName, "door measured clear opening width", doorClearWidth, "m", doorApertureEvidence);
                AddMeasurement(report, sceneName, "door measured clear opening height", doorClearHeight, "m", doorApertureEvidence);
            }
            if (haveCorridorAperture && haveDoorAperture)
            {
                float widthDifference = corridorClearWidth - doorClearWidth;
                float heightDifference = corridorClearHeight - doorClearHeight;
                AddMeasurement(report, sceneName, "corridor clear opening width minus door opening width", widthDifference, "m",
                    "measured mesh/box aperture comparison; positive difference is shared approximately equally per side only because center offsets are zero");
                AddMeasurement(report, sceneName, "corridor clear opening height minus door opening height", heightDifference, "m",
                    "measured mesh/box aperture comparison; sill datums are effectively shared");
                float corridorOpeningTop = positiveFrameRenderer.bounds.center.y + corridorClearHeight * 0.5f;
                AddMeasurement(report, sceneName, "corridor ceiling grate underside versus door header underside", "requires adapter/trim review", "",
                    "measured corridor opening top=" + ValidationUtility.F(corridorOpeningTop) + ", door header underside=" + ValidationUtility.F(doorHeaderRenderer.bounds.min.y) +
                    "; corridor ceiling grate underside=" + (ceilingGridRenderer == null ? "unmeasured" : ValidationUtility.F(ceilingGridRenderer.bounds.min.y)));
            }
            else
            {
                AddMeasurement(report, sceneName, "clear-opening measurement", "incomplete", "",
                    "corridor aperture measured=" + haveCorridorAperture + ", door aperture measured=" + haveDoorAperture);
            }

            RenderPerspectiveShot(report, sceneName, "door_corridor_context_iso", camera, screenshotRoot,
                new Vector3(4.15f, 3.05f, -3.35f), new Vector3(0f, 1.0f, 0.95f), 45f,
                "context view: two production corridor modules, sparse connection trim, bolted door/corridor adapter and pressure door in structural-flush nominal alignment", 0.02f, 35f);
            RenderPerspectiveShot(report, sceneName, "door_corridor_interior_approach", camera, screenshotRoot,
                new Vector3(0f, 1.24f, -1.28f), new Vector3(0f, 1.16f, 1.90f), 54f,
                "interior approach along corridor axis through the adapter reducer; door hardware remains readable beyond the preserved bottleneck", 0.012f, 18f);
            RenderPerspectiveShot(report, sceneName, "door_corridor_threshold_macro", camera, screenshotRoot,
                new Vector3(0.38f, 0.48f, 1.16f), new Vector3(0f, 0.105f, 1.80f), 42f,
                "macro: removable adapter threshold bridge/cleats lapping the corridor and door thresholds at the shared interface", 0.008f, 8f);
            RenderPerspectiveShot(report, sceneName, "door_corridor_frame_joint_macro", camera, screenshotRoot,
                new Vector3(-0.46f, 1.38f, 0.92f), new Vector3(-0.62f, 1.18f, 1.80f), 44f,
                "macro: corridor positive end frame, adapter backing ring/jamb reducer and pressure-door frame at x-negative side", 0.010f, 9f);
            RenderPerspectiveShot(report, sceneName, "door_corridor_adapter_face_macro", camera, screenshotRoot,
                new Vector3(-0.30f, 1.38f, 0.62f), new Vector3(-0.60f, 1.28f, 1.76f), 47f,
                "macro: bolted adapter backing ring, fishplates, guide lamps, service hardware and compressed jamb/header seals", 0.008f, 8f);
            RenderPerspectiveShot(report, sceneName, "door_corridor_adapter_reducer_detail", camera, screenshotRoot,
                new Vector3(0.28f, 1.12f, 0.82f), new Vector3(0.58f, 1.18f, 1.84f), 46f,
                "macro: inclined side-jamb reducer sheet converging from corridor aperture toward the pressure-door bottleneck", 0.006f, 7f);
            RenderPerspectiveShot(report, sceneName, "door_corridor_ceiling_axis", camera, screenshotRoot,
                new Vector3(0.34f, 1.48f, -0.34f), new Vector3(0f, 2.02f, 1.72f), 48f,
                "interior high-angle context: ceiling grate cadence terminates into the adapter header reducer and lower pressure-door header", 0.012f, 12f);
            RenderPerspectiveShot(report, sceneName, "door_corridor_hardware_context", camera, screenshotRoot,
                new Vector3(0.36f, 1.34f, 0.58f), new Vector3(0f, 1.10f, 1.82f), 44f,
                "context+macro balance: pressure-door window, wheel, pull handle and hinge side inside corridor approach", 0.010f, 9f);

            _ = corridorA;
            _ = trim;
            return SaveScene(scene, sceneName);
        }


        private static string BuildTunnelToCorridorTransition(Dictionary<string, LoadedAsset> assets, ValidationReport report, string screenshotRoot)
        {
            var root = StartScene(out var scene);
            const string sceneName = "TunnelToCorridorTransition";
            var camera = ValidationUtility.CreateCamera(root, "Validation camera");
            ValidationUtility.SetupEnvironment(root, new Vector3(0f, 1.1f, 1.25f), 6.2f, false);
            ValidationUtility.CreateColoredBox(root, "transition analysis neutral ground", new Vector3(0f, -1.62f, 2.30f), new Vector3(11.5f, 0.045f, 11.2f), new Color(0.145f, 0.155f, 0.160f, 1f), 0.02f, 0.30f);
            ValidationUtility.CreateBackdropWall(root, "transition positive end neutral backdrop", new Vector3(0f, 1.2f, 7.55f), new Vector2(12f, 8.2f), true);

            const float floorAlignedX = -3.30f;
            const float centerAlignedX = 3.30f;
            const float interfaceZ = 1.80f;
            const float adapterHalfLength = 0.72f;
            const float adapterLength = 1.44f;
            var cyan = new Color(0.04f, 0.72f, 1.0f, 1f);
            var red = new Color(1.0f, 0.08f, 0.025f, 1f);

            GameObject[] BuildStation(
                float x,
                float tunnelRootY,
                string label,
                bool useProductionAdapter,
                out float corridorWalkTop,
                out float tunnelWalkTop,
                out GameObject adapter,
                out GameObject firstTunnel,
                out GameObject secondCorridor)
            {
                var objects = new List<GameObject>();
                objects.Add(ValidationUtility.InstantiateAsset(assets["airlock_corridor_module"].prefab, root, label + "_corridor_a", new Vector3(x, 0f, 0f)));
                secondCorridor = ValidationUtility.InstantiateAsset(assets["airlock_corridor_module"].prefab, root, label + "_corridor_b", new Vector3(x, 0f, 1.20f));
                objects.Add(secondCorridor);

                float tunnelOffset = useProductionAdapter ? adapterLength : 0f;
                var tunnel0 = ValidationUtility.InstantiateAsset(assets["docking_tunnel_midsection"].prefab, root, label + "_tunnel_a", new Vector3(x, 0f, interfaceZ + tunnelOffset + 0.49f));
                var tunnel1 = ValidationUtility.InstantiateAsset(assets["docking_tunnel_midsection"].prefab, root, label + "_tunnel_b", new Vector3(x, 0f, interfaceZ + tunnelOffset + 1.47f));
                var tunnel2 = ValidationUtility.InstantiateAsset(assets["docking_tunnel_midsection"].prefab, root, label + "_tunnel_c", new Vector3(x, 0f, interfaceZ + tunnelOffset + 2.45f));
                firstTunnel = tunnel0;

                var corridorGrid = FindExactTransform(secondCorridor, "floor_grate_grid");
                var tunnelGrid = FindExactTransform(tunnel0, "walkway_grating_grid");
                var corridorGridRenderer = corridorGrid == null ? null : corridorGrid.GetComponent<MeshRenderer>();
                var tunnelGridRenderer = tunnelGrid == null ? null : tunnelGrid.GetComponent<MeshRenderer>();
                corridorWalkTop = corridorGridRenderer == null ? 0.116f : corridorGridRenderer.bounds.max.y;
                float tunnelLocalWalkTop = tunnelGridRenderer == null ? -2.153f : tunnelGridRenderer.bounds.max.y;

                float finalTunnelY = tunnelRootY;
                if (tunnelRootY < -100f)
                    finalTunnelY = corridorWalkTop - tunnelLocalWalkTop;
                tunnel0.transform.position = new Vector3(x, finalTunnelY, interfaceZ + tunnelOffset + 0.49f);
                tunnel1.transform.position = new Vector3(x, finalTunnelY, interfaceZ + tunnelOffset + 1.47f);
                tunnel2.transform.position = new Vector3(x, finalTunnelY, interfaceZ + tunnelOffset + 2.45f);
                tunnelWalkTop = finalTunnelY + tunnelLocalWalkTop;
                objects.Add(tunnel0);
                objects.Add(tunnel1);
                objects.Add(tunnel2);

                adapter = null;
                if (useProductionAdapter)
                {
                    // The adapter source uses negative Y for the rectangular corridor end and
                    // positive Y for the circular tunnel end. After the same 180-degree Unity Y
                    // installation rotation as the door adapter, source Y maps onto positive Unity Z.
                    adapter = ValidationUtility.InstantiateAsset(
                        assets["tunnel_corridor_transition_adapter"].prefab,
                        root,
                        label + "_production_transition_adapter",
                        new Vector3(x, 0f, interfaceZ + adapterHalfLength));
                    adapter.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
                    objects.Add(adapter);

                    ValidationUtility.CreateColoredBox(
                        root,
                        label + "_rectangular interface cyan witness",
                        new Vector3(x + 1.08f, 1.15f, interfaceZ),
                        new Vector3(0.020f, 2.24f, 0.020f),
                        cyan,
                        0.10f,
                        0.35f);
                    ValidationUtility.CreateColoredBox(
                        root,
                        label + "_circular interface cyan witness",
                        new Vector3(x + 2.98f, 2.284f, interfaceZ + adapterLength),
                        new Vector3(0.020f, 4.75f, 0.020f),
                        cyan,
                        0.10f,
                        0.35f);
                }
                else
                {
                    // Reference station only: thin cyan rails project the corridor opening into
                    // the circular tunnel mouth. This remains a scale witness, not a design.
                    CreateRectangularFrameProxy(root, label + "_corridor_opening_projection", new Vector3(x, 1.15f, interfaceZ), 1.24f, 2.10f, 0.48f, cyan);
                }
                return objects.ToArray();
            }

            var floorStation = BuildStation(
                floorAlignedX,
                -999f,
                "production_adapter",
                true,
                out float floorCorridorTop,
                out float floorTunnelTop,
                out GameObject productionAdapter,
                out GameObject productionTunnel0,
                out GameObject productionCorridorB);
            var centerStation = BuildStation(
                centerAlignedX,
                1.15f,
                "centerline_reference",
                false,
                out float centerCorridorTop,
                out float centerTunnelTop,
                out GameObject referenceAdapter,
                out GameObject referenceTunnel0,
                out GameObject referenceCorridorB);

            float centerFloorStep = centerCorridorTop - centerTunnelTop;
            ValidationUtility.CreateColoredBox(root, "centerline floor step red measure", new Vector3(centerAlignedX + 0.88f, (centerCorridorTop + centerTunnelTop) * 0.5f, interfaceZ + 0.16f), new Vector3(0.035f, Mathf.Max(0.01f, centerFloorStep), 0.035f), red, 0.12f, 0.32f);
            ValidationUtility.CreateColoredBox(root, "corridor walk plane witness", new Vector3(centerAlignedX + 0.88f, centerCorridorTop, interfaceZ + 0.16f), new Vector3(0.32f, 0.018f, 0.035f), red, 0.12f, 0.32f);
            ValidationUtility.CreateColoredBox(root, "tunnel walk plane witness", new Vector3(centerAlignedX + 0.88f, centerTunnelTop, interfaceZ + 0.16f), new Vector3(0.32f, 0.018f, 0.035f), red, 0.12f, 0.32f);

            Transform floorTunnelShell = FindExactTransform(floorStation[2], "tunnel_shell_core");
            var floorTunnelShellRenderer = floorTunnelShell == null ? null : floorTunnelShell.GetComponent<MeshRenderer>();
            if (floorTunnelShellRenderer != null)
            {
                AddMeasurement(report, sceneName, "tunnel shell outer x/y extents", ValidationUtility.F(floorTunnelShellRenderer.bounds.size.x) + " x " + ValidationUtility.F(floorTunnelShellRenderer.bounds.size.y), "m",
                    "renderer outer extents of circular tunnel shell core; excludes alignment keys/junction boxes");
            }
            AddMeasurement(report, sceneName, "floor-aligned walkway vertical mismatch", floorCorridorTop - floorTunnelTop, "m",
                "positive means corridor walking surface is higher; this station solves tunnel root elevation from measured walkway grids");
            AddMeasurement(report, sceneName, "floor-aligned tunnel center offset above corridor center", centerFloorStep, "m",
                "exactly the measured centerline-aligned walking-surface step: raising the tunnel center by this amount aligns the two walkway surfaces");
            AddMeasurement(report, sceneName, "centerline-aligned floor step", centerFloorStep, "m",
                "corridor walkway top minus tunnel walkway top when both center axes share y=1.150 m; red witness bar in the right reference station");
            AddMeasurement(report, sceneName, "tunnel circular inner diameter minus corridor clear width", 4.600f - 1.240f, "m",
                "authored clear dimensions: tunnel inner diameter 4.600 m versus corridor clear width 1.240 m");
            AddMeasurement(report, sceneName, "tunnel circular inner diameter minus corridor clear height", 4.600f - 2.100f, "m",
                "authored clear dimensions: tunnel inner diameter 4.600 m versus corridor clear height 2.100 m");
            AddMeasurement(report, sceneName, "circular tunnel area divided by corridor opening area", (Mathf.PI * 2.3f * 2.3f) / (1.24f * 2.10f), "ratio",
                "simple clear-section ratio only; tunnel usable walking zone is much narrower than the full circular bore");

            if (productionAdapter != null)
            {
                var adapterCorridorFrameRenderer = FindExactMeshRenderer(productionAdapter, "corridor_backing_frame");
                var adapterCorridorGasketRenderer = FindExactMeshRenderer(productionAdapter, "corridor_compression_gasket");
                var adapterTunnelFlangeRenderer = FindExactMeshRenderer(productionAdapter, "tunnel_pressure_flange");
                var adapterWalkwayRenderer = FindExactMeshRenderer(productionAdapter, "walkway_grating_grid");
                var positiveFrame = FindExactTransform(productionCorridorB, "corridor_end_frame_0");
                var positiveFrameRenderer = positiveFrame == null ? null : positiveFrame.GetComponent<MeshRenderer>();

                Bounds adapterBounds;
                if (ValidationUtility.TryComputeBounds(productionAdapter, out adapterBounds))
                {
                    AddMeasurement(report, sceneName, "transition adapter overall unity bounds", ValidationUtility.Vec(adapterBounds.size), "m",
                        "Unity-axis renderer bounds of the production circular-to-rectangular pressure transition");
                    AddMeasurement(report, sceneName, "transition adapter axial span relative to corridor interface",
                        ValidationUtility.F(adapterBounds.min.z - interfaceZ) + " .. +" + ValidationUtility.F(adapterBounds.max.z - interfaceZ), "m",
                        "small negative values are compressible seals/bolted fishplates; primary pressure shell extends toward the circular tunnel");
                }

                if (positiveFrameRenderer != null && adapterCorridorFrameRenderer != null)
                {
                    AddMeasurement(report, sceneName, "adapter rectangular backing frame to corridor end-frame axial gap",
                        adapterCorridorFrameRenderer.bounds.min.z - positiveFrameRenderer.bounds.max.z, "m",
                        "zero means the adapter structural backing frame lands flush at the measured corridor end plane; compressible seals may protrude negative");
                }

                Bounds fishplateBounds;
                int fishplateMatches;
                if (TryGetNamedRendererBounds(productionAdapter, "fishplate", out fishplateBounds, out fishplateMatches))
                {
                    AddMeasurement(report, sceneName, "adapter rectangular fishplates straddle corridor interface",
                        fishplateBounds.min.z < interfaceZ && fishplateBounds.max.z > interfaceZ ? "yes" : "no", "",
                        "bolted plates must clamp across the zero-thickness rectangular interface; matches=" + fishplateMatches +
                        ", z=" + ValidationUtility.F(fishplateBounds.min.z) + ".." + ValidationUtility.F(fishplateBounds.max.z));
                }
                if (adapterCorridorGasketRenderer != null)
                {
                    AddMeasurement(report, sceneName, "adapter rectangular compression gasket axial span",
                        ValidationUtility.F(adapterCorridorGasketRenderer.bounds.min.z) + ".." + ValidationUtility.F(adapterCorridorGasketRenderer.bounds.max.z), "m",
                        "compressible gasket deliberately crosses the structural interface plane z=" + ValidationUtility.F(interfaceZ));
                }

                float rectangularWidth = 0f;
                float rectangularHeight = 0f;
                string rectangularEvidence = "unmeasured";
                bool haveRectangularAperture = adapterCorridorFrameRenderer != null &&
                    TryMeasureRingAperture(adapterCorridorFrameRenderer, out rectangularWidth, out rectangularHeight, out rectangularEvidence);
                if (haveRectangularAperture)
                {
                    AddMeasurement(report, sceneName, "adapter rectangular collar measured clear opening",
                        ValidationUtility.F(rectangularWidth) + " x " + ValidationUtility.F(rectangularHeight), "m",
                        rectangularEvidence);
                    AddMeasurement(report, sceneName, "adapter rectangular collar matches corridor aperture",
                        Mathf.Abs(rectangularWidth - 1.24f) < 0.004f && Mathf.Abs(rectangularHeight - 2.10f) < 0.004f ? "yes" : "review", "",
                        "target is the validated corridor clear opening 1.240 x 2.100 m");
                }
                else
                {
                    AddMeasurement(report, sceneName, "adapter rectangular collar measured clear opening", "incomplete", "", rectangularEvidence);
                }

                float circularWidth = 0f;
                float circularHeight = 0f;
                string circularEvidence = "unmeasured";
                bool haveCircularAperture = adapterTunnelFlangeRenderer != null &&
                    TryMeasureRingAperture(adapterTunnelFlangeRenderer, out circularWidth, out circularHeight, out circularEvidence);
                if (haveCircularAperture)
                {
                    AddMeasurement(report, sceneName, "adapter circular flange measured clear diameter",
                        ValidationUtility.F(circularWidth) + " x " + ValidationUtility.F(circularHeight), "m",
                        circularEvidence);
                    AddMeasurement(report, sceneName, "adapter circular aperture matches tunnel bore",
                        Mathf.Abs(circularWidth - 4.60f) < 0.01f && Mathf.Abs(circularHeight - 4.60f) < 0.01f ? "yes" : "review", "",
                        "target is the validated circular docking-tunnel inner diameter 4.600 m");
                    if (haveRectangularAperture)
                    {
                        AddMeasurement(report, sceneName, "adapter measured circular/rectangular clear-area ratio",
                            (Mathf.PI * circularWidth * circularHeight * 0.25f) / (rectangularWidth * rectangularHeight), "ratio",
                            "ellipse-equivalent circular scan area divided by measured rectangular collar aperture; authored target is about 6.3821");
                    }
                }
                else
                {
                    AddMeasurement(report, sceneName, "adapter circular flange measured clear diameter", "incomplete", "", circularEvidence);
                }

                if (adapterTunnelFlangeRenderer != null)
                {
                    float centerOffset = adapterTunnelFlangeRenderer.bounds.center.y - 1.15f;
                    AddMeasurement(report, sceneName, "adapter circular center offset above corridor center", centerOffset, "m",
                        "floor-aligned eccentric transition target is the validation-002 measured offset 1.134 m");
                }

                MeshRenderer nearestTunnelSplice = null;
                foreach (string spliceName in new[] { "front_splice_frame", "rear_splice_frame" })
                {
                    var candidate = FindExactMeshRenderer(productionTunnel0, spliceName);
                    if (candidate != null && (nearestTunnelSplice == null || candidate.bounds.min.z < nearestTunnelSplice.bounds.min.z))
                        nearestTunnelSplice = candidate;
                }
                if (adapterTunnelFlangeRenderer != null && nearestTunnelSplice != null)
                {
                    AddMeasurement(report, sceneName, "adapter circular flange to tunnel splice axial gap",
                        nearestTunnelSplice.bounds.min.z - adapterTunnelFlangeRenderer.bounds.max.z, "m",
                        "zero means the adapter circular pressure flange lands flush on the first tunnel module splice plane");
                }

                Bounds circularBoltBounds;
                int circularBoltMatches;
                if (TryGetNamedRendererBounds(productionAdapter, "transition_tunnel_flange_bolt", out circularBoltBounds, out circularBoltMatches))
                {
                    float circularInterfaceZ = interfaceZ + adapterLength;
                    AddMeasurement(report, sceneName, "adapter circular flange bolts straddle tunnel interface",
                        circularBoltBounds.min.z < circularInterfaceZ && circularBoltBounds.max.z > circularInterfaceZ ? "yes" : "no", "",
                        "bolted clamp logic across circular interface z=" + ValidationUtility.F(circularInterfaceZ) +
                        "; bolt aggregate z=" + ValidationUtility.F(circularBoltBounds.min.z) + ".." + ValidationUtility.F(circularBoltBounds.max.z) +
                        ", matches=" + circularBoltMatches);
                }

                var productionTunnelGrid = FindExactTransform(productionTunnel0, "walkway_grating_grid");
                var productionTunnelGridRenderer = productionTunnelGrid == null ? null : productionTunnelGrid.GetComponent<MeshRenderer>();
                var productionCorridorGrid = FindExactTransform(productionCorridorB, "floor_grate_grid");
                var productionCorridorGridRenderer = productionCorridorGrid == null ? null : productionCorridorGrid.GetComponent<MeshRenderer>();
                if (adapterWalkwayRenderer != null && productionCorridorGridRenderer != null)
                {
                    AddMeasurement(report, sceneName, "adapter walkway top minus corridor grate top",
                        adapterWalkwayRenderer.bounds.max.y - productionCorridorGridRenderer.bounds.max.y, "m",
                        "near zero means the adapter floor-aligned grate lands on the corridor walking datum");
                }
                if (adapterWalkwayRenderer != null && productionTunnelGridRenderer != null)
                {
                    AddMeasurement(report, sceneName, "adapter walkway top minus tunnel grate top",
                        adapterWalkwayRenderer.bounds.max.y - productionTunnelGridRenderer.bounds.max.y, "m",
                        "near zero means the adapter floor-aligned grate lands on the floor-aligned tunnel walking datum");
                }
            }

            ValidationUtility.AddPointLight(root, "production corridor interior fill", new Vector3(floorAlignedX, 1.5f, 0.6f), 4.5f, 1.25f, new Color(1f, 0.70f, 0.44f));
            ValidationUtility.AddPointLight(root, "center station interior fill", new Vector3(centerAlignedX, 1.5f, 0.6f), 4.5f, 1.25f, new Color(1f, 0.70f, 0.44f));
            ValidationUtility.AddPointLight(root, "production adapter roof fill", new Vector3(floorAlignedX, 3.1f, 2.55f), 6.5f, 2.05f, new Color(0.56f, 0.72f, 1f));
            ValidationUtility.AddPointLight(root, "production adapter low walkway fill", new Vector3(floorAlignedX, 0.55f, 2.20f), 3.8f, 1.50f, new Color(1f, 0.66f, 0.38f));
            ValidationUtility.AddPointLight(root, "production adapter rectangular collar fill", new Vector3(floorAlignedX, 1.42f, 1.48f), 2.4f, 1.15f, new Color(1f, 0.70f, 0.43f));
            ValidationUtility.AddPointLight(root, "production tunnel bore fill", new Vector3(floorAlignedX, 2.25f, 3.72f), 5.8f, 6.5f, new Color(0.62f, 0.76f, 1f));
            ValidationUtility.AddPointLight(root, "production tunnel far bore fill", new Vector3(floorAlignedX, 2.15f, 4.68f), 5.0f, 5.0f, new Color(1f, 0.68f, 0.42f));
            ValidationUtility.AddPointLight(root, "production tunnel deep bore fill", new Vector3(floorAlignedX, 2.10f, 5.62f), 4.8f, 4.2f, new Color(0.60f, 0.75f, 1f));
            ValidationUtility.AddPointLight(root, "center aligned tunnel bore fill", new Vector3(centerAlignedX, 1.35f, 2.45f), 4.2f, 1.35f, new Color(1f, 0.68f, 0.42f));

            RenderPerspectiveShot(report, sceneName, "transition_mockup_overview", camera, screenshotRoot,
                new Vector3(0f, 6.8f, -7.8f), new Vector3(0f, 1.05f, 2.25f), 50f,
                "left station is the production floor-aligned adapter assembly; right station remains the direct centerline-aligned reference", 0.025f, 50f);
            RenderPerspectiveShot(report, sceneName, "transition_production_adapter_context", camera, screenshotRoot,
                new Vector3(floorAlignedX + 3.35f, 3.05f, -1.85f), new Vector3(floorAlignedX, 1.80f, 2.55f), 48f,
                "production adapter exterior context between rectangular corridor and raised circular tunnel", 0.018f, 32f);
            RenderPerspectiveShot(report, sceneName, "transition_production_adapter_interior", camera, screenshotRoot,
                new Vector3(floorAlignedX, 1.30f, -0.68f), new Vector3(floorAlignedX, 1.56f, 3.05f), 55f,
                "interior corridor view through the rectangular collar, floor-aligned walkway and morphing pressure shell into the circular tunnel", 0.012f, 20f);
            RenderPerspectiveShot(report, sceneName, "transition_adapter_walkway_macro", camera, screenshotRoot,
                new Vector3(floorAlignedX + 0.34f, 0.72f, 0.70f), new Vector3(floorAlignedX - 0.02f, 0.18f, 2.78f), 52f,
                "low walkway macro: grate/threshold continuity, toe boards, guide rails and freestanding handrails", 0.010f, 12f);
            RenderPerspectiveShot(report, sceneName, "transition_adapter_rectangular_collar_macro", camera, screenshotRoot,
                new Vector3(floorAlignedX + 0.43f, 1.48f, 0.95f), new Vector3(floorAlignedX - 0.42f, 1.28f, interfaceZ + 0.01f), 46f,
                "rectangular collar macro: backing frame, compression gasket, bolted fishplates and corridor interface closure", 0.012f, 14f);
            RenderPerspectiveShot(report, sceneName, "transition_adapter_circular_flange_macro", camera, screenshotRoot,
                new Vector3(floorAlignedX + 2.80f, 3.00f, 0.90f), new Vector3(floorAlignedX + 1.35f, 2.48f, interfaceZ + adapterLength - 0.12f), 47f,
                "exterior circular-flange macro: pressure flange edge, ochre collar, shell hoops/stringers and tunnel-side closure", 0.018f, 24f);
            RenderPerspectiveShot(report, sceneName, "transition_centerline_floor_step", camera, screenshotRoot,
                new Vector3(centerAlignedX + 2.15f, 1.65f, 0.05f), new Vector3(centerAlignedX + 0.35f, 0.68f, interfaceZ + 0.10f), 45f,
                "reference-only centerline-aligned station: red bar measures why direct centerline abutment is not the production solution", 0.012f, 14f);
            RenderPerspectiveShot(report, sceneName, "transition_rectangular_opening_macro", camera, screenshotRoot,
                new Vector3(floorAlignedX, 2.28f, 4.65f), new Vector3(floorAlignedX, 1.28f, interfaceZ + 0.06f), 50f,
                "reverse production view from tunnel side: small rectangular corridor collar remains readable inside the large circular transition", 0.018f, 24f);

            _ = centerStation;
            _ = referenceAdapter;
            _ = referenceTunnel0;
            _ = referenceCorridorB;
            return SaveScene(scene, sceneName);
        }


        private static void AddLocalXRotation(Transform transform, float deltaDegrees)
        {
            if (transform != null)
                transform.localRotation = Quaternion.Euler(deltaDegrees, 0f, 0f) * transform.localRotation;
        }

        private static void BuildArticulationScenes(Dictionary<string, LoadedAsset> assets, ValidationReport report, string screenshotRoot)
        {
            TryBuildScene(report, "Articulation drone pincers", () => BuildDroneArticulation(assets, report, screenshotRoot));
            TryBuildScene(report, "Articulation docking clamp", () => BuildDockingArticulation(assets, report, screenshotRoot));
            TryBuildScene(report, "Articulation cryo canopy", () => BuildCryoArticulation(assets, report, screenshotRoot));
            TryBuildScene(report, "Articulation data core", () => BuildDataCoreArticulation(assets, report, screenshotRoot));
        }

        private static string BuildDroneArticulation(Dictionary<string, LoadedAsset> assets, ValidationReport report, string screenshotRoot)
        {
            var root = StartScene(out var scene);
            const string sceneName = "ArticulationDrone";
            var camera = ValidationUtility.CreateCamera(root, "Validation camera");
            var drone = ValidationUtility.InstantiateAsset(assets["recovery_drone"].prefab, root, "recovery_drone_posed", Vector3.zero);
            ValidationUtility.CenterInstanceOnStage(drone, 0f);
            ValidationUtility.TryComputeBounds(drone, out Bounds bounds);
            ValidationUtility.SetupEnvironment(root, bounds.center, Mathf.Max(bounds.extents.magnitude, 0.8f), true, -0.005f);

            var leftLower = FindExactTransform(drone, "claw_left_lower_pincer");
            var leftUpper = FindExactTransform(drone, "claw_left_upper_pincer");
            var rightLower = FindExactTransform(drone, "claw_right_lower_pincer");
            var rightUpper = FindExactTransform(drone, "claw_right_upper_pincer");
            var leftLowerChain = leftLower == null ? null : leftLower.parent;
            var leftUpperChain = leftUpper == null ? null : leftUpper.parent;
            var rightLowerChain = rightLower == null ? null : rightLower.parent;
            var rightUpperChain = rightUpper == null ? null : rightUpper.parent;
            var leftLowerTip = FindExactTransform(drone, "claw_left_lower_tip");
            var leftUpperTip = FindExactTransform(drone, "claw_left_upper_tip");
            var rightLowerTip = FindExactTransform(drone, "claw_right_lower_tip");
            var rightUpperTip = FindExactTransform(drone, "claw_right_upper_tip");
            Vector3 leftLowerTipBefore = RendererCenter(leftLowerTip);
            Vector3 leftUpperTipBefore = RendererCenter(leftUpperTip);
            Vector3 rightLowerTipBefore = RendererCenter(rightLowerTip);
            Vector3 rightUpperTipBefore = RendererCenter(rightUpperTip);

            AddLocalXRotation(leftUpperChain, -22f);
            AddLocalXRotation(leftLowerChain, 22f);
            AddLocalXRotation(rightUpperChain, -22f);
            AddLocalXRotation(rightLowerChain, 22f);

            foreach (var pair in new[]
            {
                new { Name = "left lower", Shell = leftLower, Chain = leftLowerChain, Tip = leftLowerTip, Before = leftLowerTipBefore, Expected = "lower_chain" },
                new { Name = "left upper", Shell = leftUpper, Chain = leftUpperChain, Tip = leftUpperTip, Before = leftUpperTipBefore, Expected = "upper_chain" },
                new { Name = "right lower", Shell = rightLower, Chain = rightLowerChain, Tip = rightLowerTip, Before = rightLowerTipBefore, Expected = "lower_chain" },
                new { Name = "right upper", Shell = rightUpper, Chain = rightUpperChain, Tip = rightUpperTip, Before = rightUpperTipBefore, Expected = "upper_chain" }
            })
            {
                float outside = MeshOriginOutsideDistance(pair.Shell);
                float tipTravel = pair.Tip == null ? 0f : Vector3.Distance(pair.Before, RendererCenter(pair.Tip));
                bool chainParented = pair.Chain != null && pair.Chain.name == pair.Expected &&
                    pair.Shell != null && pair.Shell.parent == pair.Chain &&
                    pair.Tip != null && pair.Tip.parent == pair.Chain;
                bool linked = chainParented && tipTravel > 0.008f;
                AddArticulation(report, sceneName, "drone " + pair.Name + " pincer chain", pair.Chain,
                    "rotate exported chain parent ±22 degrees about local X; moving knuckle/tip must be children and follow",
                    linked ? "pivot chain linked" : (chainParented ? "chain hierarchy present but motion response weak" : "chain hierarchy incomplete"),
                    "chain localPosition=" + (pair.Chain == null ? "missing" : ValidationUtility.Vec(pair.Chain.localPosition)) +
                    ", childCount=" + (pair.Chain == null ? "0" : pair.Chain.childCount.ToString()) +
                    ", shell parent=" + (pair.Shell == null || pair.Shell.parent == null ? "missing" : pair.Shell.parent.name) +
                    ", tip parent=" + (pair.Tip == null || pair.Tip.parent == null ? "missing" : pair.Tip.parent.name) +
                    ", tip bounds-center travel=" + ValidationUtility.F(tipTravel) + " m, shell " + PivotEvidence(pair.Shell));
            }

            var wrist0 = FindExactTransform(drone, "claw_wrist_hub_0");
            var baseKnuckle0 = FindExactTransform(drone, "claw_base_knuckle_0");
            var movingKnuckle = FindExactTransform(drone, "claw_left_upper_mid_knuckle");
            AddArticulation(report, sceneName, "drone claw fixed/moving bearing split", movingKnuckle,
                "parenting audit after chain pose",
                movingKnuckle != null && movingKnuckle.parent != null && movingKnuckle.parent.name == "upper_chain" &&
                baseKnuckle0 != null && baseKnuckle0.parent != null && baseKnuckle0.parent.name == "bearings"
                    ? "moving bearing follows chain; wrist/base bearing remains fixed clevis hardware"
                    : "bearing hierarchy incomplete",
                "moving knuckle parent=" + (movingKnuckle == null || movingKnuckle.parent == null ? "missing" : movingKnuckle.parent.name) +
                ", base knuckle parent=" + (baseKnuckle0 == null || baseKnuckle0.parent == null ? "missing" : baseKnuckle0.parent.name) +
                ", wrist hub parent=" + (wrist0 == null || wrist0.parent == null ? "missing" : wrist0.parent.name));
            AddArticulation(report, sceneName, "drone hydraulic actuator", FindExactTransform(drone, "leg_front_left_hydraulic_rod"),
                "hydraulic node audit",
                "separate rigid nodes; no validated kinematic constraint",
                PivotEvidence(FindExactTransform(drone, "leg_front_left_hydraulic_rod")) + "; hose is a separate fixed mesh");

            Vector3 focus = leftUpperChain == null || leftLowerChain == null
                ? (wrist0 == null ? bounds.center : wrist0.position)
                : (leftUpperChain.position + leftLowerChain.position) * 0.5f;
            RenderPerspectiveShot(report, sceneName, "articulation_drone_context", camera, screenshotRoot,
                bounds.center + new Vector3(1.05f, 0.72f, 1.10f), bounds.center + new Vector3(0f, 0.16f, 0.04f), 43f,
                "context: drone claw-chain parents posed open; moving mid-knuckles and tips are children of the same pivot groups", 0.012f, 12f);
            RenderPerspectiveShot(report, sceneName, "articulation_drone_pincer_macro", camera, screenshotRoot,
                focus + new Vector3(0.22f, 0.13f, 0.22f), focus, 39f,
                "macro: left wrist pivot-chain pose; pincer shell, moving knuckle and tip articulate together while base clevis hardware stays fixed", 0.006f, 5f);
            return SaveScene(scene, sceneName);
        }

        private static string BuildDockingArticulation(Dictionary<string, LoadedAsset> assets, ValidationReport report, string screenshotRoot)
        {
            var root = StartScene(out var scene);
            const string sceneName = "ArticulationDocking";
            var camera = ValidationUtility.CreateCamera(root, "Validation camera");
            ValidationUtility.SetupEnvironment(root, new Vector3(0f, 0f, 0f), 3.2f, true, -2.76f);
            var ring = ValidationUtility.InstantiateAsset(assets["docking_tunnel_ring"].prefab, root, "docking_tunnel_ring_posed", Vector3.zero);
            ValidationUtility.AddPointLight(root, "clamp macro fill", new Vector3(-2.5f, 0.8f, 1.5f), 4.5f, 1.3f, new Color(0.65f, 0.78f, 1f));

            var jawChain0 = FindExactTransform(ring, "jaw_chain_0");
            var jaw0 = FindExactTransform(ring, "docking_clamp_jaw_0");
            var barrel0 = FindExactTransform(ring, "docking_hydraulic_barrel_0");
            var rod0 = FindExactTransform(ring, "docking_hydraulic_rod_0");
            var drivePin0 = FindExactTransform(ring, "docking_hydraulic_drive_pin_0");
            var jawRenderer = jaw0 == null ? null : jaw0.GetComponent<MeshRenderer>();
            Vector3 jawCenter = jawRenderer == null ? new Vector3(-2.48f, 0.1f, 0.52f) : jawRenderer.bounds.center;
            Vector3 shearPivot = jawChain0 == null
                ? new Vector3(Mathf.Sign(jawCenter.x) * 2.52f, 0f, Mathf.Sign(jawCenter.z) * 0.43f)
                : jawChain0.position;
            Vector3 jawBefore = RendererCenter(jaw0);
            Vector3 drivePinBefore = RendererCenter(drivePin0);

            ValidationUtility.CreateColoredBox(root, "cyan clamp shear-pin pivot witness", shearPivot, new Vector3(0.07f, 0.07f, 0.07f), new Color(0.03f, 0.75f, 1f, 1f), 0.15f, 0.28f);
            if (jawChain0 != null)
                jawChain0.localRotation = Quaternion.Euler(0f, 16f, 0f) * jawChain0.localRotation;
            else
            {
                if (jaw0 != null)
                    jaw0.RotateAround(shearPivot, Vector3.up, 16f);
                if (drivePin0 != null)
                    drivePin0.RotateAround(shearPivot, Vector3.up, 16f);
            }

            foreach (var pair in new[]
            {
                new { Label = "clamp jaw 0", Node = jaw0 },
                new { Label = "hydraulic barrel 0", Node = barrel0 },
                new { Label = "hydraulic rod 0", Node = rod0 }
            })
            {
                float outside = MeshOriginOutsideDistance(pair.Node);
                AddArticulation(report, sceneName, "docking " + pair.Label, pair.Node,
                    "mesh-local pivot origin audit after exporting unique cardinal pivot nodes",
                    outside <= 0.060f ? "pivot-ready" : "pivot not encoded at node origin",
                    PivotEvidence(pair.Node) + "; exported shear-pin pivot=" + ValidationUtility.Vec(shearPivot) +
                    (pair.Node == jaw0 ? "; jaw origin may sit up to the 0.045 m shear-pin-hole radius outside solid mesh" : ""));
            }

            float jawTravel = Vector3.Distance(jawBefore, RendererCenter(jaw0));
            float drivePinTravel = Vector3.Distance(drivePinBefore, RendererCenter(drivePin0));
            bool chainLinked = jawChain0 != null && jaw0 != null && drivePin0 != null &&
                jaw0.parent == jawChain0 && drivePin0.parent == jawChain0 && jawTravel > 0.015f && drivePinTravel > 0.015f;
            AddArticulation(report, sceneName, "docking clamp jaw 0 shear-pin chain", jawChain0,
                "16 degree local-Y rotation of exported jaw_chain_0 pivot group",
                chainLinked ? "jaw and drive pin linked under shear-pin pivot group" : "shear-pin pivot group incomplete",
                "chain localPosition=" + (jawChain0 == null ? "missing" : ValidationUtility.Vec(jawChain0.localPosition)) +
                ", jaw parent=" + (jaw0 == null || jaw0.parent == null ? "missing" : jaw0.parent.name) +
                ", drive-pin parent=" + (drivePin0 == null || drivePin0.parent == null ? "missing" : drivePin0.parent.name) +
                ", jaw bounds-center travel=" + ValidationUtility.F(jawTravel) + " m" +
                ", drive-pin bounds-center travel=" + ValidationUtility.F(drivePinTravel) + " m");
            AddArticulation(report, sceneName, "docking hydraulic chain", rod0,
                "two-pivot hydraulic linkage audit",
                "barrel/rod pivot-ready; telescoping linkage constraint still not encoded",
                PivotEvidence(rod0) + "; barrel and rod are unique pivot-bearing nodes, but a production rig still needs a two-point telescoping constraint");

            Vector3 target = jawRenderer == null ? shearPivot : jawCenter;
            RenderPerspectiveShot(report, sceneName, "articulation_docking_context", camera, screenshotRoot,
                new Vector3(4.30f, 3.25f, -4.55f), new Vector3(0f, 0f, 0f), 46f,
                "context: docking ring with exported jaw_chain_0 rotated about its shear-pin pivot; cyan cube marks the encoded pivot", 0.025f, 25f);
            RenderPerspectiveShot(report, sceneName, "articulation_docking_clamp_macro", camera, screenshotRoot,
                target + new Vector3(0.95f, 0.55f, 0.85f), target, 40f,
                "macro: clamp jaw and drive pin articulate together; barrel/rod have local pivots but still need a telescoping constraint", 0.008f, 8f);
            return SaveScene(scene, sceneName);
        }

        private static string BuildCryoArticulation(Dictionary<string, LoadedAsset> assets, ValidationReport report, string screenshotRoot)
        {
            var root = StartScene(out var scene);
            const string sceneName = "ArticulationCryo";
            var camera = ValidationUtility.CreateCamera(root, "Validation camera");
            var pod = ValidationUtility.InstantiateAsset(assets["cryo_pod"].prefab, root, "cryo_pod_canopy_posed", Vector3.zero);
            ValidationUtility.CenterInstanceOnStage(pod, 0f);
            ValidationUtility.TryComputeBounds(pod, out Bounds bounds);
            ValidationUtility.SetupEnvironment(root, bounds.center, Mathf.Max(bounds.extents.magnitude, 1.0f), true, -0.005f);

            string[] heroCanopyNames =
            {
                "canopy_sheet_hero",
                "canopy_foot_hoop_hero",
                "canopy_head_hoop_hero",
                "canopy_side_rail_left_hero",
                "canopy_side_rail_right_hero",
                "canopy_spine_foot_hero",
                "canopy_spine_head_hero"
            };
            var canopyNodes = new List<Transform>();
            foreach (string nodeName in heroCanopyNames)
            {
                var node = FindExactTransform(pod, nodeName);
                if (node != null)
                    canopyNodes.Add(node);
            }
            float pivotSpread = 0f;
            if (canopyNodes.Count > 1)
            {
                Vector3 reference = canopyNodes[0].position;
                foreach (var node in canopyNodes)
                    pivotSpread = Mathf.Max(pivotSpread, Vector3.Distance(reference, node.position));
            }
            foreach (var node in canopyNodes)
                AddLocalXRotation(node, 28f);

            var sheet = FindExactTransform(pod, "canopy_sheet_hero");
            float sheetOutside = MeshOriginOutsideDistance(sheet);
            AddArticulation(report, sceneName, "cryo hero canopy sheet/frame", sheet,
                "shared hinge-pivot audit plus additional 28 degree temporary X-axis pose",
                sheetOutside <= 0.020f && pivotSpread <= 0.002f ? "pivot-ready when sheet/frame nodes are driven synchronously" : "pivot spread suspect",
                PivotEvidence(sheet) + "; synchronous canopy node count=" + canopyNodes.Count + ", pre-pose pivot spread=" + ValidationUtility.F(pivotSpread) + " m");
            var rod = FindExactTransform(pod, "lift_rod_left_hero");
            var barrel = FindExactTransform(pod, "lift_barrel_left_hero");
            AddArticulation(report, sceneName, "cryo canopy lift struts", rod,
                "lift barrel/rod hierarchy audit during canopy pose",
                "separate staged transforms; not kinematically linked",
                "rod parent=" + (rod == null || rod.parent == null ? "missing" : rod.parent.name) +
                ", barrel parent=" + (barrel == null || barrel.parent == null ? "missing" : barrel.parent.name) +
                "; rods remain at their authored 42-degree staged positions when canopy is posed farther open");

            Vector3 hinge = sheet == null ? bounds.center : sheet.position;
            RenderPerspectiveShot(report, sceneName, "articulation_cryo_context", camera, screenshotRoot,
                bounds.center + new Vector3(2.65f, 1.85f, 2.40f), bounds.center + new Vector3(0f, 0.35f, 0f), 43f,
                "context: hero canopy sheet/frame synchronously posed farther open; closed pod remains as built-in comparison", 0.015f, 15f);
            RenderPerspectiveShot(report, sceneName, "articulation_cryo_canopy_macro", camera, screenshotRoot,
                hinge + new Vector3(0.85f, 0.48f, 0.68f), hinge + new Vector3(0f, 0.05f, -0.10f), 40f,
                "macro: hinge line, shared canopy pivots and lift-strut relationship after temporary pose", 0.008f, 6f);
            return SaveScene(scene, sceneName);
        }

        private static string BuildDataCoreArticulation(Dictionary<string, LoadedAsset> assets, ValidationReport report, string screenshotRoot)
        {
            var root = StartScene(out var scene);
            const string sceneName = "ArticulationDataCore";
            var camera = ValidationUtility.CreateCamera(root, "Validation camera");
            var rack = ValidationUtility.InstantiateAsset(assets["data_core_rack"].prefab, root, "data_core_rack_posed", Vector3.zero);
            ValidationUtility.CenterInstanceOnStage(rack, 0f);
            ValidationUtility.TryComputeBounds(rack, out Bounds bounds);
            ValidationUtility.SetupEnvironment(root, bounds.center, Mathf.Max(bounds.extents.magnitude, 0.8f), true, -0.005f);

            var cartridgeBody = FindExactTransform(rack, "cartridge_body");
            Transform cartridgeGroup = cartridgeBody == null ? null : cartridgeBody.parent;
            var lockPlate = FindExactTransform(rack, "cartridge_lock_plate");
            var plunger = FindExactTransform(rack, "solenoid_plunger");
            Vector3 cartridgeBefore = cartridgeGroup == null ? Vector3.zero : cartridgeGroup.position;
            Vector3 lockBefore = lockPlate == null ? Vector3.zero : lockPlate.position;
            if (cartridgeGroup != null)
                cartridgeGroup.position += Vector3.forward * 0.12f;
            if (plunger != null)
                plunger.position += plunger.right * 0.035f;
            Vector3 cartridgeDelta = cartridgeGroup == null ? Vector3.zero : cartridgeGroup.position - cartridgeBefore;
            Vector3 lockDelta = lockPlate == null ? Vector3.zero : lockPlate.position - lockBefore;

            float plungerOutside = MeshOriginOutsideDistance(plunger);
            AddArticulation(report, sceneName, "data-core cartridge extraction", cartridgeGroup,
                "temporary +0.120 m translation along rack extraction axis",
                cartridgeDelta.magnitude > 0.10f && lockDelta.magnitude > 0.10f ? "group translation valid; lock plate follows cartridge" : "cartridge group motion incomplete",
                "cartridge group parent=" + (cartridgeGroup == null || cartridgeGroup.parent == null ? "missing" : cartridgeGroup.parent.name) +
                ", cartridge delta=" + ValidationUtility.Vec(cartridgeDelta) + ", lock-plate delta=" + ValidationUtility.Vec(lockDelta));
            AddArticulation(report, sceneName, "data-core service lock plunger", plunger,
                "mesh-end pivot audit plus temporary 0.035 m translation along local X",
                plungerOutside <= 0.020f ? "sliding pivot plausible; spring is static geometry" : "plunger pivot suspect",
                PivotEvidence(plunger) + "; return spring is a sibling fixed mesh and does not compress procedurally");

            Vector3 lockFocus = plunger == null ? bounds.center : plunger.position;
            RenderPerspectiveShot(report, sceneName, "articulation_data_core_context", camera, screenshotRoot,
                bounds.center + new Vector3(1.75f, 1.15f, 1.65f), bounds.center + new Vector3(0f, 0.35f, 0.05f), 43f,
                "context: cartridge translated outward and service-lock plunger translated in a temporary validation pose", 0.012f, 12f);
            RenderPerspectiveShot(report, sceneName, "articulation_data_core_lock_macro", camera, screenshotRoot,
                lockFocus + new Vector3(0.62f, 0.34f, 0.55f), lockFocus, 40f,
                "macro: solenoid plunger, static return spring and lock plate after temporary service pose", 0.006f, 5f);
            return SaveScene(scene, sceneName);
        }


        private static void BuildGrazingScenes(Dictionary<string, LoadedAsset> assets, ValidationReport report, string screenshotRoot)
        {
            TryBuildScene(report, "Grazing hull layering", () => BuildHullGrazing(assets, report, screenshotRoot));
            TryBuildScene(report, "Grazing trim layering", () => BuildTrimGrazing(assets, report, screenshotRoot));
            TryBuildScene(report, "Grazing wayfinding layering", () => BuildWayfindingGrazing(assets, report, screenshotRoot));
        }

        private static GameObject PrepareCenteredAssetScene(
            Dictionary<string, LoadedAsset> assets,
            string assetName,
            string instanceName,
            out UnityEngine.SceneManagement.Scene scene,
            out Camera camera,
            out Bounds bounds)
        {
            var root = StartScene(out scene);
            camera = ValidationUtility.CreateCamera(root, "Validation camera");
            var instance = ValidationUtility.InstantiateAsset(assets[assetName].prefab, root, instanceName, Vector3.zero);
            ValidationUtility.CenterInstanceOnStage(instance, 0f);
            if (!ValidationUtility.TryComputeBounds(instance, out bounds))
                bounds = new Bounds(Vector3.zero, Vector3.one);
            ValidationUtility.SetupEnvironment(root, bounds.center, Mathf.Max(bounds.extents.magnitude, 0.8f), true, -0.005f);
            return instance;
        }

        private static string BuildHullGrazing(Dictionary<string, LoadedAsset> assets, ValidationReport report, string screenshotRoot)
        {
            const string sceneName = "GrazingHull";
            var hull = PrepareCenteredAssetScene(assets, "hull_breach_fragment_kit", "hull_breach_grazing", out var scene, out var camera, out _);
            RenderGrazingFramed(report, sceneName, "grazing_hull_doubler_petal_a", hull, camera, screenshotRoot,
                new Vector3(1f, 0.07f, 0.38f), new[] { "rim_doubler_plate_0" }, true, 1.45f,
                "doubler/petal low grazing view along local X; inspect bolted doubler edge separation and curled petal contact");
            RenderGrazingFramed(report, sceneName, "grazing_hull_doubler_petal_b", hull, camera, screenshotRoot,
                new Vector3(-0.75f, 0.06f, 0.40f), new[] { "rim_doubler_plate_0" }, true, 1.45f,
                "doubler/petal reverse low grazing view; inspect washer/bolt layering and plate lift");
            RenderGrazingFramed(report, sceneName, "grazing_hull_doubler_petal_c", hull, camera, screenshotRoot,
                new Vector3(0.22f, 0.055f, 1f), new[] { "rim_doubler_plate_0" }, true, 1.45f,
                "doubler/petal axial grazing view; checks partial coplanar shimmer rather than only perpendicular readability");
            RenderGrazingFramed(report, sceneName, "grazing_hull_honeycomb_backing_a", hull, camera, screenshotRoot,
                new Vector3(1f, 0.065f, 0.36f), new[] { "honeycomb_cell_0" }, true, 1.55f,
                "honeycomb/backing low grazing view along X; inspect cell wall contact against backing");
            RenderGrazingFramed(report, sceneName, "grazing_hull_honeycomb_backing_b", hull, camera, screenshotRoot,
                new Vector3(-0.55f, 0.06f, 0.82f), new[] { "honeycomb_cell_0" }, true, 1.55f,
                "honeycomb/backing oblique reverse grazing view; inspect thin wall intersections");
            RenderGrazingFramed(report, sceneName, "grazing_hull_honeycomb_backing_c", hull, camera, screenshotRoot,
                new Vector3(0.20f, 0.055f, 1f), new[] { "honeycomb_cell_0" }, true, 1.55f,
                "honeycomb/backing axial grazing view; checks coplanar backing/cell-floor shimmer");
            return SaveScene(scene, sceneName);
        }

        private static string BuildTrimGrazing(Dictionary<string, LoadedAsset> assets, ValidationReport report, string screenshotRoot)
        {
            const string sceneName = "GrazingTrim";
            var trim = PrepareCenteredAssetScene(assets, "airlock_corridor_connection_trim", "connection_trim_grazing", out var scene, out var camera, out _);
            RenderGrazingFramed(report, sceneName, "grazing_trim_fishplate_gasket_a", trim, camera, screenshotRoot,
                new Vector3(1f, 0.12f, 0.30f), new[] { "connection_side_fishplate_0" }, false, 1.45f,
                "side fishplate/gasket low grazing view along vertical plate plane; inspect plate/frame/gasket separation");
            RenderGrazingFramed(report, sceneName, "grazing_trim_fishplate_gasket_b", trim, camera, screenshotRoot,
                new Vector3(0.22f, 1f, 0.30f), new[] { "connection_top_bottom_fishplate_0" }, false, 1.50f,
                "top fishplate/gasket grazing view along horizontal plate plane; reverse tangent direction");
            RenderGrazingFramed(report, sceneName, "grazing_trim_fishplate_gasket_c", trim, camera, screenshotRoot,
                new Vector3(-0.85f, 0.16f, 0.30f), new[] { "connection_side_fishplate_3" }, false, 1.45f,
                "opposite-side fishplate/gasket low grazing view; checks symmetric collar layering");
            RenderGrazingFramed(report, sceneName, "grazing_trim_threshold_a", trim, camera, screenshotRoot,
                new Vector3(1f, 0.20f, 0.24f), new[] { "connection_threshold_cleat_2" }, false, 1.42f,
                "threshold bridge/cleat low grazing view along width; inspect hinge/cleat/deck contact");
            RenderGrazingFramed(report, sceneName, "grazing_trim_threshold_b", trim, camera, screenshotRoot,
                new Vector3(0.24f, 0.20f, 1f), new[] { "connection_threshold_hinge_1" }, false, 1.42f,
                "threshold axial grazing view; inspect bridge plate/gasket overlap at shallow angle");
            return SaveScene(scene, sceneName);
        }

        private static string BuildWayfindingGrazing(Dictionary<string, LoadedAsset> assets, ValidationReport report, string screenshotRoot)
        {
            const string sceneName = "GrazingWayfinding";
            var kit = PrepareCenteredAssetScene(assets, "gf731_wayfinding_kit", "wayfinding_grazing", out var scene, out var camera, out _);
            string[] airlockLayers = { "direction_airlock", "wayfinding_screw_10", "wayfinding_washer_10" };
            RenderGrazingFramed(report, sceneName, "grazing_wayfinding_text_hardware_a", kit, camera, screenshotRoot,
                new Vector3(1f, 0.10f, 0.28f), airlockLayers, false, 1.40f,
                "AIRLOCK sign low grazing view along horizontal plate plane; text/backing/screw/washer layer separation");
            RenderGrazingFramed(report, sceneName, "grazing_wayfinding_text_hardware_b", kit, camera, screenshotRoot,
                new Vector3(0.14f, 1f, 0.28f), airlockLayers, false, 1.40f,
                "AIRLOCK sign low grazing view along vertical plate plane; checks text/washer shimmer at shallow angle");
            RenderGrazingFramed(report, sceneName, "grazing_wayfinding_text_hardware_c", kit, camera, screenshotRoot,
                new Vector3(-0.85f, 0.14f, 0.28f), airlockLayers, false, 1.40f,
                "AIRLOCK sign reverse grazing view; checks raised screw heads versus washers and plate backing");
            RenderGrazingFramed(report, sceneName, "grazing_wayfinding_text_hardware_d", kit, camera, screenshotRoot,
                new Vector3(0.32f, 0.85f, 0.30f), airlockLayers, false, 1.40f,
                "AIRLOCK sign downward reverse grazing view; additional angle for coplanar layer inspection");
            return SaveScene(scene, sceneName);
        }

        private static void BuildHeroAssets(Dictionary<string, LoadedAsset> assets, ValidationReport report, string screenshotRoot)
        {
            var specifications = new Dictionary<string, DetailSpec[]>
            {
                ["airlock_corridor_module"] = new[]
                {
                    new DetailSpec("window_detail", new[] { "corridor/window", "window_" }, new Vector3(1f, 0.35f, -0.70f), 1.45f, false, false, "window frame/glass material slots and wall contact")
                },
                ["airlock_corridor_plain_variant"] = new[]
                {
                    new DetailSpec("service_access_closeup", new[] { "plain_service_access_panel", "plain_service_panel_inset", "plain_service_pull_handle" }, new Vector3(1f, 0.28f, -0.55f), 1.42f, false, false, "plain-variant bolted service access plate, inset and pull handle replacing the window bay"),
                    new DetailSpec("junction_conduit_closeup", new[] { "plain_wall_junction_box", "plain_wall_junction_cover", "plain_vertical_drop_conduit" }, new Vector3(0.45f, 0.20f, 0.65f), 1.55f, false, false, "plain-variant conduit run, clamps, junction cover and vertical service drop")
                },
                ["airlock_corridor_damaged_variant"] = new[]
                {
                    new DetailSpec("broken_window_closeup", new[] { "window_glass_shard", "window_retainer", "window_scorch" }, new Vector3(1f, 0.30f, -0.55f), 1.48f, false, false, "fractured window shards, displaced retainer sections and scorched frame caps"),
                    new DetailSpec("exposed_service_bay_closeup", new[] { "exposed_service_bay", "missing_panel_bright_tear", "damaged_service_cover" }, new Vector3(-1f, 0.26f, -0.48f), 1.45f, false, false, "missing wall panel, exposed conduits, bright torn edges and hanging service cover"),
                    new DetailSpec("dead_lighting_closeup", new[] { "dead_lamp_reflector", "dead_lamp_socket_backing", "dead_lamp_contact" }, new Vector3(-0.30f, -1f, -0.20f), 1.70f, false, false, "dead light socket, reflector, contacts and fractured lens viewed from below inside the corridor"),
                    new DetailSpec("severed_ceiling_services_closeup", new[] { "ceiling_pipe_red_end_collar" }, new Vector3(-0.24f, -1f, 0.20f), 1.60f, false, false, "severed red ceiling pipe stubs and end collars with continuous black/copper services in context"),
                    new DetailSpec("displaced_grate_closeup", new[] { "displaced_grate" }, new Vector3(0.35f, 1f, -0.35f), 1.40f, false, false, "shifted floor grate segment and scored exposed floor-pan edge")
                },
                ["airlock_corridor_connection_trim"] = new[]
                {
                    new DetailSpec("service_connector_closeup", new[] { "service_connector", "service_socket" }, new Vector3(0.75f, 0.38f, 1f), 1.55f, false, false, "socket shells, inserts, cover hinge and cable contact"),
                    new DetailSpec("threshold_closeup", new[] { "threshold_bridge", "connection_threshold" }, new Vector3(0.55f, 0.22f, 1f), 1.50f, false, false, "threshold cleats/hinges and joint contact")
                },
                ["airlock_pressure_door"] = new[]
                {
                    new DetailSpec("door_hardware_closeup", new[] { "locking_wheel_front", "door_pull", "window_glass" }, new Vector3(0.62f, 0.24f, 1f), 1.62f, false, false, "pressure-door window, front locking wheel and pull hardware in context"),
                    new DetailSpec("hinge_line_closeup", new[] { "door_hinge" }, new Vector3(-0.72f, 0.20f, 0.78f), 1.38f, false, false, "hinge barrels and leaf-edge pivot line in context"),
                    new DetailSpec("threshold_closeup", new[] { "wall_threshold" }, new Vector3(0.55f, 0.20f, 0.85f), 1.35f, false, false, "sill cleats, threshold plate and floor contact"),
                    new DetailSpec("window_seal_closeup", new[] { "window_glass", "window_seal" }, new Vector3(0.58f, 0.24f, 0.90f), 1.38f, false, false, "window glass/seal seating and frame layering")
                },
                ["eva_service_platform"] = new[]
                {
                    new DetailSpec("tether_anchor_closeup", new[] { "tether_ring", "anchor_plate" }, new Vector3(0.75f, 0.35f, 1f), 1.48f, false, false, "EVA tether ring/anchor plate and bolted deck contact"),
                    new DetailSpec("pedestal_control_closeup", new[] { "pedestal_body", "pedestal_face", "status_" }, new Vector3(0.65f, 0.28f, 0.90f), 1.48f, false, false, "service pedestal control face and status lenses"),
                    new DetailSpec("deck_hardware_closeup", new[] { "deck_bolt_0" }, new Vector3(0.75f, 0.22f, 0.80f), 1.35f, false, false, "deck bolt, grating aperture and toe-board/rail context")
                },
                ["docking_tunnel_midsection"] = new[]
                {
                    new DetailSpec("liner_hoop_detail", new[] { "mid_light_housing_0", "mid_light_lens_0", "mid_outer_panel_seam_0" }, new Vector3(0.8f, 0.30f, -1f), 1.45f, false, false, "local liner/seam/light layering near the hoop; contact-shadow and material-index check"),
                    new DetailSpec("transfer_deck_closeup", new[] { "mid_transfer_deck_guide_rail", "mid_transfer_deck_cross_grate", "mid_transfer_deck_long_grate", "mid_transfer_edge_lamp", "mid_transfer_deck_support" }, new Vector3(0.22f, 0.30f, -0.92f), 1.34f, false, false, "elevated transfer-deck guide path: bolted plates, dense grating, ochre guide rails, edge lights and support framing")
                },
                ["docking_tunnel_ring"] = new[]
                {
                    new DetailSpec("docking_clamp_closeup", new[] { "docking_clamp_0", "docking_clamp_jaw_0", "docking_hydraulic_barrel_0", "docking_hydraulic_rod_0" }, new Vector3(-0.9f, 0.45f, 0.65f), 1.55f, false, false, "clamp jaw, pin and hydraulic contact-shadow inspection")
                },
                ["docking_mouth_armor_collar"] = new[]
                {
                    new DetailSpec("armor_panel_closeup", new[] { "outer_ochre_armor_panel_5", "outer_panel_center_rib_5", "mouth_armor_fastener_set_5", "mouth_strip_light_lens_8" }, new Vector3(0.28f, 0.16f, 1f), 1.75f, false, false, "one segmented ochre armor sector with raised center rib, strip-light fixture and paired screw hardware"),
                    new DetailSpec("damage_cavity_closeup", new[] { "damage_hanging_insulation_tongue", "damage_hanging_black_cable", "damage_inner_hoop_exposed", "damage_pipe_tail" }, new Vector3(0.34f, 0.20f, 1f), 1.48f, false, false, "missing cladding sector with exposed pressure hoop, hanging cables, pipe tails and torn insulation"),
                    new DetailSpec("service_port_closeup", new[] { "mouth_collar_service_port_0", "mouth_service_port_cover_0" }, new Vector3(-0.28f, 0.16f, 1f), 1.75f, false, false, "one bolted mouth service port and cover against layered inner/outer ring construction")
                },
                ["docking_tunnel_far_end_gate"] = new[]
                {
                    new DetailSpec("throat_depth_closeup", new[] { "rear_gate", "throat_floor", "far_gate_light_lens", "gate_inner_liner" }, new Vector3(0.25f, 0.14f, 1f), 1.42f, false, false, "open rectangular throat, rear frame, guide rails, inner liners and service lights"),
                    new DetailSpec("machinery_pipe_closeup", new[] { "gate_right_valve_body", "gate_right_valve_cap", "gate_upper_machine_body" }, new Vector3(0.32f, 0.18f, 1f), 1.55f, false, false, "right-side end-gate valve body/cap, upper machine housing and adjacent pipe hardware in context")
                },
                ["docking_tunnel_service_dressing"] = new[]
                {
                    new DetailSpec("walkway_closeup", new[] { "walkway_deck", "walkway_grate", "walkway_long_grate", "walkway_support" }, new Vector3(0.32f, 0.18f, 1f), 1.34f, false, false, "bolted lower service walkway grating, edge rails, radial supports and host-liner contact in one local cluster"),
                    new DetailSpec("process_pipe_closeup", new[] { "process_pipe_red", "process_pipe_copper", "process_pipe_black", "process_pipe_clamp", "process_valve" }, new Vector3(0.30f, 0.18f, 1f), 1.34f, false, false, "separate red/copper/black process services, couplers, clamps, supports and valve hardware"),
                    new DetailSpec("cable_tray_closeup", new[] { "cable_tray_bottom", "cable_tray_inner_lip", "cable_tray_outer_lip", "tray_cable", "diagnostic_drop" }, new Vector3(0.30f, 0.20f, 1f), 1.34f, false, false, "open cable tray with separate wire colors, clamps, hangers and rigid diagnostic drop"),
                    new DetailSpec("service_duct_closeup", new[] { "service_duct_body", "service_duct_seam", "service_duct_fastener" }, new Vector3(0.30f, 0.20f, 1f), 1.34f, false, false, "segmented rectangular upper service duct, sheet seams and individual fasteners"),
                    new DetailSpec("work_light_closeup", new[] { "work_lamp_housing_0", "work_lamp_lens_0", "work_lamp_cage_bar_0", "work_lamp_cage_bar_1" }, new Vector3(0.28f, 0.18f, 1f), 1.30f, false, false, "hooded validation work light with separate lens and protective cage bars"),
                    new DetailSpec("patch_inspection_closeup", new[] { "right_lower_patch_plate", "open_inspection_recess", "inspection_cable", "inspection_cover_plate" }, new Vector3(0.28f, 0.18f, 1f), 1.36f, false, false, "uneven repair plate, open inspection pocket, visible cable tails and displaced cover")
                },
                ["docking_gate_downstream_bay"] = new[]
                {
                    new DetailSpec("receding_frame_closeup", new[] { "downbay_frame_post", "downbay_frame_lintel", "downbay_lamp_lens", "downbay_guide_rail" }, new Vector3(0.28f, 0.16f, 1f), 1.55f, false, false, "receding rectangular frame hoops, floor rails, panel seams and practical-light construction"),
                    new DetailSpec("downbay_services_closeup", new[] { "left_red_pipe", "left_copper_pipe", "ceiling_cable_tray", "downbay_pipe_clamp" }, new Vector3(0.30f, 0.20f, 1f), 1.45f, false, false, "clamped side pipe runs, ceiling cable tray, straps and colored service separation"),
                    new DetailSpec("far_hatch_closeup", new[] { "far_hatch_leaf", "far_hatch_window", "far_hatch_wheel", "hatch_side_edge_light" }, new Vector3(-0.28f, 0.14f, 1f), 1.38f, false, false, "layered far pressure hatch, window, hinges, wheel, fasteners and explicitly validation-only edge glow")
                },
                ["gf731_hull_service_wall"] = new[]
                {
                    new DetailSpec("identity_band_closeup", new[] { "gf731_hull_text", "hull_warning_triangle" }, new Vector3(0.24f, 0.12f, 1f), 1.30f, false, false, "raised GF-731 hull text and warning mark against the segmented yellow identity band"),
                    new DetailSpec("service_cavity_closeup", new[] { "service_cavity", "cavity_inverter", "cavity_accumulator", "service_cover_open" }, new Vector3(0.34f, 0.16f, 1f), 1.40f, false, false, "open hinged cover, real recessed maintenance cavity, equipment, connectors and pipework"),
                    new DetailSpec("vent_pipe_closeup", new[] { "vent_left_frame", "left_vent_louver_0" }, new Vector3(0.26f, 0.14f, 1f), 1.42f, false, false, "angled vent louvers and raised frame in hull-panel context")
                },
                ["hull_breach_fragment_kit"] = new[]
                {
                    new DetailSpec("rim_doubler_closeup", new[] { "rim_doubler_plate_0" }, new Vector3(-1f, 0.18f, 0.25f), 1.65f, false, true, "bolted doubler on curled petal; z-fighting/contact inspection"),
                    new DetailSpec("copper_crimp_closeup", new[] { "cable_end_wires_lower", "cable_end_crimp_lower", "cable_end_collar_lower" }, new Vector3(0.45f, 0.24f, 1f), 1.60f, false, false, "lower cable collar/crimp/exposed copper readability"),
                    new DetailSpec("honeycomb_closeup", new[] { "honeycomb_cell_0" }, new Vector3(0.45f, 0.24f, 1f), 1.55f, false, true, "exposed honeycomb cell seating and backing contact")
                },
                ["hull_breach_noncircular_variant"] = new[]
                {
                    new DetailSpec("nc_honeycomb_doubler_closeup", new[] { "nc_honeycomb_cell_0" }, new Vector3(0.45f, 0.24f, 1f), 1.55f, false, true, "non-circular honeycomb/doubler seating"),
                    new DetailSpec("nc_copper_closeup", new[] { "nc_cable_end_wires", "nc_cable_end_crimp", "nc_cable_end_collar" }, new Vector3(0.45f, 0.24f, 1f), 1.60f, false, false, "non-circular cable crimp/copper readability")
                },
                ["hull_breach_tear_presets"] = new[]
                {
                    new DetailSpec("small_puncture_preset", new[] { "tear_presets_small" }, new Vector3(0.28f, 0.20f, 1f), 1.28f, false, false, "small service-panel puncture preset coupon with exposed-core windows and loose cover"),
                    new DetailSpec("medium_core_preset", new[] { "medium_honeycomb_cell", "medium_doubler_plate", "medium_reinforcement_rib" }, new Vector3(0.34f, 0.22f, 1f), 1.42f, false, false, "medium vertical tear honeycomb, doubler and rib density"),
                    new DetailSpec("large_services_preset", new[] { "large_pipe_end", "large_cable_end", "large_broken_pipe_run" }, new Vector3(-0.22f, 0.22f, 1f), 1.48f, false, false, "large horizontal structural rip with severed rigid pipe, hex collar and cable end")
                },
                ["gf731_wayfinding_kit"] = new[]
                {
                    new DetailSpec("airlock_small_text", new[] { "direction_airlock" }, new Vector3(0f, 0.055f, 1f), 1.38f, true, false, "orthographic small AIRLOCK text and screw/washer z-fighting check"),
                    new DetailSpec("danger_exit_text", new[] { "danger_text", "exit_left_text", "exit_left_arrow" }, new Vector3(0f, 0.055f, 1f), 1.40f, true, false, "orthographic variant text readability and segmented-font review")
                },
                ["gf731_curved_wayfinding_variant"] = new[]
                {
                    new DetailSpec("curved_insert_closeup", new[] { "exit_insert" }, new Vector3(0.25f, 0.12f, 1f), 1.38f, false, false, "curved sheet shading, insert text and fastener contact")
                },
                ["cryo_pod"] = new[]
                {
                    new DetailSpec("canopy_hinge_closeup", new[] { "ca734_partial_open/canopy/hinge" }, new Vector3(0.85f, 0.30f, 0.75f), 1.55f, false, false, "hero canopy hinge hardware and contact shadows"),
                    new DetailSpec("tray_seal_closeup", new[] { "cryo_tray_seal_0" }, new Vector3(0.65f, 0.75f, 0.55f), 1.48f, false, false, "tray seal seating and translucent canopy/material layering"),
                    new DetailSpec("manifold_gauge_closeup", new[] { "gauge_stem_closed", "manifold_gauge_body_0", "manifold_gauge_bezel_0", "manifold_gauge_face_0", "manifold_gauge_needle_0", "manifold_gauge_hub_0" }, new Vector3(0.18f, 0.14f, -1f), 2.65f, false, false, "foot-end manifold pressure gauge stem, bezel, face, needle and hub"),
                    new DetailSpec("valve_packing_closeup", new[] { "valve_packing_nut_1", "valve_packing_washer_1", "cryo_valve_stem_1", "valve_locknut_1", "cryo_valve_wheel_1" }, new Vector3(-0.75f, 0.35f, -0.35f), 2.25f, false, false, "right-side valve stem, graphite packing washer, hex nut, locknut and handwheel seating"),
                    new DetailSpec("service_connector_closeup", new[] { "service_qd_hex_collar_0", "service_qd_lockring_0", "service_qd_red_insert_0", "service_qd_retaining_tang_0" }, new Vector3(0.85f, 0.30f, -0.32f), 2.05f, false, false, "quick-disconnect hex collar, lockring, colored insert and retaining tang"),
                    new DetailSpec("latch_linkage_closeup", new[] { "latch_linkage_cross_shaft_0", "latch_linkage_bellcrank_0", "latch_link_arm_left_closed", "latch_link_arm_right_closed", "latch_link_end_clevis_0" }, new Vector3(0.65f, 0.55f, 0.70f), 1.48f, false, false, "engaged foot latch cross-shaft, bellcrank, linkage arms and end clevises")
                },
                ["data_core_rack"] = new[]
                {
                    new DetailSpec("rear_connector_closeup", new[] { "rear_connector", "rear_key", "rear_guide_pin" }, new Vector3(1f, 0.18f, -0.35f), 1.0f, false, false, "cartridge blind-mate plug, keying and pin tips", 65f),
                    new DetailSpec("rack_socket_closeup", new[] { "rack_connector_socket", "socket_contact_spring" }, new Vector3(1f, 0.15f, 0.02f), 1.0f, false, false, "rack socket/contact springs viewed edge-on through the side opening", 65f),
                    new DetailSpec("service_lock_closeup", new[] { "rack/lock" }, new Vector3(0.75f, 0.32f, 1f), 1.50f, false, false, "service solenoid, plunger, spring and lock contact"),
                    new DetailSpec("bearing_cage_closeup", new[] { "bearing_cage_retainer_0", "carriage_roller_0", "rail_carriage_block_0" }, new Vector3(1f, 0.30f, -0.45f), 1.60f, false, false, "carriage bearing cage/roller contact and z-fighting inspection")
                },
                ["data_core_lock_variants"] = new[]
                {
                    new DetailSpec("engaged_lock_closeup", new[] { "engaged_lock", "engaged_plunger", "engaged_witness" }, new Vector3(0.85f, 0.35f, 0.75f), 1.48f, false, false, "engaged plunger/plate/witness relationship"),
                    new DetailSpec("travel_scale_closeup", new[] { "travel_scale", "witness_pointer" }, new Vector3(0.30f, 0.60f, 0.75f), 1.45f, false, false, "travel scale ticks and witness pointer readability")
                },
                ["eva_tether_winch"] = new[]
                {
                    new DetailSpec("spool_ratchet_closeup", new[] { "ratchet_wheel", "ratchet_pawl", "spool_bearing_cap" }, new Vector3(0.75f, 0.38f, 0.70f), 1.55f, false, false, "spool bearing cap, toothed ratchet wheel, pawl and cable-winding edge"),
                    new DetailSpec("crank_cable_guide_closeup", new[] { "crank_arm", "crank_knob_grip", "guide_roller" }, new Vector3(-0.78f, 0.34f, 0.72f), 1.55f, false, false, "forged crank, ribbed rotating knob and paired cable-guide rollers"),
                    new DetailSpec("tether_hardware_closeup", new[] { "outgoing_tether_marker", "tether_end_swivel", "carabiner_body", "carabiner_gate", "carabiner_locking_sleeve" }, new Vector3(0.28f, 0.16f, 1f), 1.50f, false, false, "rigid outgoing tether segment, orange marker, swivel and locking carabiner"),
                    new DetailSpec("control_serial_closeup", new[] { "control_block", "control_green_lens", "control_amber_lens", "serial_text" }, new Vector3(0.00f, 0.12f, 1f), 1.82f, false, false, "status lenses, reset button and raised TW-07 serial marking")
                },
                ["cargo_canister"] = new[]
                {
                    new DetailSpec("medium_latch_stencil_closeup", new[] { "medium_latch_base", "medium_latch_lever", "medium_stencil_text", "medium_status_lens" }, new Vector3(0.35f, 0.24f, 1f), 1.45f, false, false, "medium-canister twin latches, status lens and raised GF-731 stencil on the front face"),
                    new DetailSpec("medium_hardpoint_closeup", new[] { "medium_hardpoint_ring", "medium_hardpoint_plate", "medium_hardpoint_pin", "medium_hardpoint_bolt" }, new Vector3(-0.35f, 0.85f, 0.35f), 1.55f, false, false, "top tether hardpoint ring, ears, pin, plate and bolted contact"),
                    new DetailSpec("small_variant_front_closeup", new[] { "small_center_latch", "small_status_lens", "small_blank_stencil_plate", "small_manifest_line" }, new Vector3(0.35f, 0.24f, 1f), 1.45f, false, false, "small-canister central latch, amber status lens and blank manifest plate"),
                    new DetailSpec("small_hardpoint_closeup", new[] { "small_hardpoint_ring", "small_hardpoint_plate" }, new Vector3(0.80f, 0.34f, 0.42f), 1.55f, false, false, "small-canister side tether hardpoint ring and reinforced mounting plate")
                },
                ["drone_workbench_kit"] = new[]
                {
                    new DetailSpec("upgrade_module_closeup", new[] { "upgrade_board", "upgrade_main_chip", "upgrade_connector_tooth", "cradle_rubber_pad" }, new Vector3(0.45f, 0.85f, 0.65f), 1.42f, false, false, "upgrade circuit module, connector teeth, foam pad and drone cradle organization"),
                    new DetailSpec("hand_tools_closeup", new[] { "wrench", "pliers", "screwdriver" }, new Vector3(0.35f, 0.90f, 0.70f), 1.38f, false, false, "recognizable wrench, pliers and screwdriver silhouettes on the cutting mat"),
                    new DetailSpec("multimeter_closeup", new[] { "multimeter_boot", "multimeter_face", "multimeter_dial", "probe_red_handle", "test_lead" }, new Vector3(-0.45f, 0.82f, 0.65f), 1.42f, false, false, "multimeter boot, screen, dial, input jacks, probes and rigid test leads"),
                    new DetailSpec("parts_tray_closeup", new[] { "parts_tray", "tray_bearing_ball", "tray_copper_spring", "tray_red_oring", "heat_sink_fin" }, new Vector3(-0.55f, 0.85f, 0.55f), 1.40f, false, false, "compartmented tray with bearings, springs, O-rings, washers, screws and heat sink"),
                    new DetailSpec("rear_services_closeup", new[] { "binding_post", "cable_clip" }, new Vector3(0.35f, 0.42f, 0.85f), 1.55f, false, false, "rear binding posts, hex nuts, colored caps and rigid clipped service cable")
                },
                ["ghost_ring_exterior_segment"] = new[]
                {
                    new DetailSpec("open_bay_closeup", new[] { "bay_frame_1", "interior_deck_grate_1", "bay_service_light_1", "bay_warm_window_1" }, new Vector3(0.35f, 0.25f, 1f), 1.42f, false, false, "open hull bay frame with recessed backing, interior deck grate and service lighting"),
                    new DetailSpec("spine_interface_closeup", new[] { "spine_core", "spine_center_collar", "spine_flange", "spine_flange_bolt" }, new Vector3(-0.60f, 0.25f, 1f), 1.40f, false, false, "central spine core, collar, flange rings and bolt circle"),
                    new DetailSpec("pipe_panel_closeup", new[] { "outer_pipe_clamp_3", "lit_window_outer_1", "front_access_hatch_1" }, new Vector3(0.30f, 0.20f, 1f), 1.75f, false, false, "outer service-pipe clamp, lit window and raised access hatch in panel context"),
                    new DetailSpec("rim_endcap_closeup", new[] { "end_cap_positive" }, new Vector3(0.80f, 0.15f, 0.65f), 1.42f, false, false, "segment end cap and layered inner/outer rim thickness")
                },
                ["cockpit_console_canopy"] = new[]
                {
                    new DetailSpec("console_macro", new[] { "center_panel_plate", "display_bezel", "display_glass", "toggle_switch", "indicator_lamp", "rotary_trim_knob", "amber_console_button" }, new Vector3(0.10f, 0.05f, -1f), 1.32f, false, false, "pilot-side dense console macro: layered panels, display bezel/glass, toggles, indicators, labels and fasteners"),
                    new DetailSpec("canopy_seal_frame_macro", new[] { "canopy_corner_joint_0", "canopy_frame_bolt_0" }, new Vector3(0.65f, 0.18f, 0.75f), 1.50f, false, false, "canopy lower frame/coaming macro: angular frame thickness, corner joints, rubber seal compression and fasteners"),
                    new DetailSpec("controls_closeup", new[] { "left_column_grip", "right_column_grip", "control_grip_rib", "left_grip", "right_grip", "control_column_base" }, new Vector3(0.22f, 0.18f, -0.96f), 1.36f, false, false, "dual control-column closeup: pivot-ready shafts, boots, ribbed hand grips, triggers and base fasteners"),
                    new DetailSpec("hud_combiner_closeup", new[] { "hud_combiner", "hud_projector" }, new Vector3(0.28f, 0.22f, -0.94f), 1.34f, false, false, "physical HUD combiner glass, frame rails, hinge/supports, projector hardware and explicitly validation-only geometric symbology"),
                    new DetailSpec("service_connector_closeup", new[] { "underside_access", "service_connector_block", "service_connector_black_insert", "service_connector_red_insert" }, new Vector3(0.25f, 0.18f, -0.95f), 1.35f, false, false, "pilot-side underside access panel and service-connector closeup with cable tails in context")
                },
                ["pilot_station_crew"] = new[]
                {
                    new DetailSpec("glove_contact_closeup", new[] { "left_index_finger", "left_middle_finger", "left_ring_finger", "left_little_finger", "left_palm_shell", "left_knuckle_pad", "left_palm_heel", "blue_wrist_pressure_ring_0", "left_thumb", "glove_dorsal_fabric_wrinkle_0" }, new Vector3(0.28f, 0.22f, 0.92f), 1.18f, false, false, "front/dorsal-side padded pressure-glove construction: continuous mitten-like palm volume, shallow finger segmentation, fabric creases, thumb silhouette and blue wrist pressure ring"),
                    new DetailSpec("forearm_armor_closeup", new[] { "left_forearm_armor_front", "left_forearm_armor_rear", "left_forearm_suit", "orange_pressure_suit_band_0", "orange_pressure_suit_band_1", "forearm_fabric_fold_0", "forearm_fabric_fold_1", "forearm_fabric_fold_2", "suit_elbow_pad_0" }, new Vector3(0.30f, 0.22f, 0.93f), 1.34f, false, false, "front-side faceted suit sleeve, overlapping armor shells, fabric-fold geometry, elbow pad and orange pressure-suit bands"),
                    new DetailSpec("seat_harness_closeup", new[] { "center_harness_buckle", "harness_shoulder_adjuster_0", "harness_shoulder_adjuster_1", "left_shoulder_strap", "right_shoulder_strap", "seat_back_cushion", "headrest_pad" }, new Vector3(0.20f, 0.18f, 0.96f), 1.34f, false, false, "front-side seat cushion, four-point harness webbing, adjusters, buckle and headrest construction")
                },
                ["cockpit_canopy_service_kit"] = new[]
                {
                    new DetailSpec("spare_seal_tool_closeup", new[] { "spare_seal", "scraper" }, new Vector3(0.35f, 0.88f, 0.55f), 1.34f, false, false, "coiled spare canopy seal, end caps and rigid seal-seat scraper tool in the foam insert"),
                    new DetailSpec("fastener_tray_closeup", new[] { "spare_canopy", "fastener_tray" }, new Vector3(-0.35f, 0.86f, 0.55f), 1.36f, false, false, "organized canopy bolts, washers, cast corner joints and compartment rails"),
                    new DetailSpec("lid_placard_closeup", new[] { "warning_placard", "canopy_warning_placard" }, new Vector3(0.16f, 0.16f, 1f), 1.30f, false, false, "open-lid physical warning placard, red key stripe and raised CANOPY SEAL KIT text"),
                    new DetailSpec("case_hardware_closeup", new[] { "case_latch_body_1", "case_latch_pull_tab_1", "case_latch_pin_1", "case_handle_right_mount" }, new Vector3(0.35f, 0.20f, 1f), 1.42f, false, false, "front latch body/tab/pin and adjacent carry-handle mount hardware"),
                    new DetailSpec("hinge_hardware_closeup", new[] { "case_hinge_barrel_1", "case_hinge_pin_segment_1", "case_hinge_pin_segment_2" }, new Vector3(0.18f, 0.55f, -0.82f), 1.45f, false, false, "rear segmented hinge barrels, pin segments and cap hardware in open-lid context")
                },
                ["recovery_drone"] = new[]
                {
                    new DetailSpec("left_manipulator_closeup", new[] { "claw_left", "claw_wrist_hub_0", "claw_left_upper_mid_knuckle", "claw_left_upper_tip" }, new Vector3(0.75f, 0.35f, 1f), 1.55f, false, false, "split claw pivot hierarchy, knuckles and hardened tips"),
                    new DetailSpec("hydraulic_hose_closeup", new[] { "leg_front_left_hydraulic", "hose_body_fitting_front_left", "hose_actuator_fitting_front_left" }, new Vector3(0.85f, 0.30f, -0.75f), 1.50f, false, false, "hydraulic hose slack and end-fitting contact")
                }
            };

            foreach (var pair in specifications)
            {
                string sceneName = "Hero_" + pair.Key;
                try
                {
                    BuildOneHero(pair.Key, pair.Value, assets, report, screenshotRoot, sceneName);
                }
                catch (Exception exception)
                {
                    report.scenes.Add(new SceneRecord
                    {
                        name = sceneName,
                        status = "error",
                        note = exception.Message
                    });
                    Debug.LogException(exception);
                }
            }
        }

        private static void BuildOneHero(
            string assetName,
            DetailSpec[] detailSpecs,
            Dictionary<string, LoadedAsset> assets,
            ValidationReport report,
            string screenshotRoot,
            string sceneName)
        {
            var root = StartScene(out var scene);
            var camera = ValidationUtility.CreateCamera(root, "Validation camera");
            var instance = ValidationUtility.InstantiateAsset(assets[assetName].prefab, root, assetName, Vector3.zero);
            GameObject subject = instance;
            if (assetName == "docking_tunnel_service_dressing")
            {
                var host = ValidationUtility.InstantiateAsset(assets["docking_tunnel_midsection"].prefab, root, "host docking_tunnel_midsection", Vector3.zero);
                var assembly = new GameObject(assetName + "_with_host_tunnel");
                assembly.transform.SetParent(root.transform, false);
                instance.transform.SetParent(assembly.transform, true);
                host.transform.SetParent(assembly.transform, true);
                subject = assembly;
            }
            ValidationUtility.CenterInstanceOnStage(subject, 0.0f);

            if (!ValidationUtility.TryComputeBounds(subject, out Bounds bounds))
                bounds = new Bounds(Vector3.zero, Vector3.one);
            ValidationUtility.SetupEnvironment(root, bounds.center, Mathf.Max(bounds.extents.magnitude, 0.7f), true, -0.005f);

            string overviewNote = assetName == "docking_tunnel_service_dressing"
                ? "dressing overview after centering with one host docking-tunnel midsection; host validates attachment context"
                : "asset overview after centering on validation floor";
            RenderFramed(report, sceneName, assetName + "_overview", subject, camera, screenshotRoot, new Vector3(1f, 0.62f, 1f), margin: 1.24f, note: overviewNote);
            foreach (var detail in detailSpecs)
            {
                RenderFramed(
                    report,
                    sceneName,
                    assetName + "_" + detail.suffix,
                    subject,
                    camera,
                    screenshotRoot,
                    detail.direction,
                    detail.keywords,
                    detail.firstRendererOnly,
                    detail.margin,
                    detail.orthographic,
                    detail.note,
                    detail.fieldOfView);
            }

            string path = SaveScene(scene, sceneName);
            report.scenes.Add(new SceneRecord
            {
                name = sceneName,
                status = "ok",
                scene_asset_path = path
            });
        }
    }
}
