using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.Rendering;

namespace DeepOrbitValidation
{
    public static class ValidationRunner
    {
        public static void RunValidation()
        {
            int exitCode = 0;
            var run = new ValidationRun();
            try
            {
                run.Execute();
            }
            catch (Exception exception)
            {
                exitCode = 1;
                Debug.LogException(exception);
                run.WriteFailure(exception);
            }
            finally
            {
                run.Dispose();
            }
            EditorApplication.Exit(exitCode);
        }
    }

    internal class ValidationRun
    {
        private readonly StringBuilder capturedLog = new StringBuilder();
        private readonly ValidationReport report = new ValidationReport();
        private string projectRoot;
        private string validationRoot;
        private string reportRoot;
        private string screenshotRoot;
        private bool subscribed;

        public void Execute()
        {
            SubscribeLog();

            projectRoot = Directory.GetParent(Application.dataPath).FullName;
            validationRoot = Directory.GetParent(projectRoot).FullName;
            reportRoot = Path.Combine(validationRoot, "reports");
            screenshotRoot = Path.Combine(validationRoot, "screenshots");
            Directory.CreateDirectory(reportRoot);
            Directory.CreateDirectory(Path.Combine(reportRoot, "hierarchy"));
            Directory.CreateDirectory(screenshotRoot);

            ConfigureProject();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            var manifest = LoadManifest();
            FillReportHeader(manifest);

            var loadedAssets = new Dictionary<string, LoadedAsset>();
            foreach (var asset in manifest.assets)
            {
                var result = ValidateAsset(asset, out GameObject prefab);
                report.assets.Add(result);
                if (prefab != null)
                {
                    loadedAssets[asset.name] = new LoadedAsset
                    {
                        manifest = asset,
                        prefab = prefab,
                        validation = result
                    };
                }
            }

            WriteImportSummary();
            ValidationScenes.BuildAll(loadedAssets, report, screenshotRoot, validationRoot);
            WriteReports();
            AssetDatabase.SaveAssets();
        }

        public void Dispose()
        {
            if (!subscribed)
                return;
            Application.logMessageReceived -= OnLogMessage;
            subscribed = false;
            TryWriteCapturedLog();
        }

        public void WriteFailure(Exception exception)
        {
            try
            {
                if (!string.IsNullOrEmpty(reportRoot))
                {
                    Directory.CreateDirectory(reportRoot);
                    File.WriteAllText(
                        Path.Combine(reportRoot, "validation-failure.txt"),
                        exception.ToString() + Environment.NewLine);
                }
                TryWriteCapturedLog();
            }
            catch
            {
                // Do not mask the original validation exception.
            }
        }

        private void SubscribeLog()
        {
            if (subscribed)
                return;
            Application.logMessageReceived += OnLogMessage;
            subscribed = true;
        }

        private void OnLogMessage(string condition, string stackTrace, LogType type)
        {
            capturedLog.Append('[').Append(type).Append("] ").AppendLine(condition);
            if (type == LogType.Error || type == LogType.Exception)
                capturedLog.AppendLine(stackTrace);
        }

        private void TryWriteCapturedLog()
        {
            if (string.IsNullOrEmpty(reportRoot))
                return;
            Directory.CreateDirectory(reportRoot);
            File.WriteAllText(Path.Combine(reportRoot, "validation-captured-editor-log.txt"), capturedLog.ToString());
        }

        private void ConfigureProject()
        {
            PlayerSettings.colorSpace = ColorSpace.Linear;

            int pcQuality = Array.IndexOf(QualitySettings.names, "PC");
            if (pcQuality >= 0)
                QualitySettings.SetQualityLevel(pcQuality, true);

            var templatePipeline = AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>("Assets/SourceFiles/Settings/PC_RPAsset.asset");
            if (templatePipeline != null)
            {
                if (GraphicsSettings.defaultRenderPipeline == null)
                    GraphicsSettings.defaultRenderPipeline = templatePipeline;
                if (QualitySettings.renderPipeline == null)
                    QualitySettings.renderPipeline = templatePipeline;
            }

            report.unity_version = Application.unityVersion;
            report.project_path = projectRoot;
            report.color_space = PlayerSettings.colorSpace.ToString();
            report.quality_level = QualitySettings.names.Length > QualitySettings.GetQualityLevel()
                ? QualitySettings.names[QualitySettings.GetQualityLevel()]
                : QualitySettings.GetQualityLevel().ToString(CultureInfo.InvariantCulture);
            report.render_pipeline = GraphicsSettings.defaultRenderPipeline == null
                ? "none"
                : GraphicsSettings.defaultRenderPipeline.GetType().FullName + " (" + GraphicsSettings.defaultRenderPipeline.name + ")";

            foreach (var package in UnityEditor.PackageManager.PackageInfo.GetAllRegisteredPackages())
            {
                if (package.name == "com.unity.cloud.gltfast")
                    report.gltfast_package_version = package.version;
                else if (package.name == "com.unity.render-pipelines.universal")
                    report.urp_package_version = package.version;
            }

            if (templatePipeline == null)
                report.notes.Add("Template PC_RPAsset was not found; pipeline assignment could not be verified from extracted template assets.");
            if (report.gltfast_package_version != "6.22.0")
                report.notes.Add("Resolved glTFast version differs from requested pin 6.22.0: " + report.gltfast_package_version);
            report.notes.Add("glTFast coordinate conversion verified by calibration: glTF/Unity front is +Z and conversion inverts glTF X node positions; source Z-up becomes Unity +Y, while Sculta source -Y front becomes Unity +Z.");
        }

        private ManifestFile LoadManifest()
        {
            string path = Path.Combine(projectRoot, "validation_assets.json");
            if (!File.Exists(path))
                throw new FileNotFoundException("validation asset manifest missing", path);
            var manifest = JsonUtility.FromJson<ManifestFile>(File.ReadAllText(path));
            if (manifest == null || manifest.assets == null || manifest.assets.Length == 0)
                throw new InvalidDataException("validation asset manifest has no assets: " + path);
            return manifest;
        }

        private void FillReportHeader(ManifestFile manifest)
        {
            report.generated_utc = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
            report.validation_asset_count = manifest.assets.Length.ToString(CultureInfo.InvariantCulture);
        }

        private AssetValidation ValidateAsset(ManifestAsset asset, out GameObject prefab)
        {
            var result = new AssetValidation
            {
                name = asset.name,
                source_path = asset.source_path,
                project_asset_path = asset.project_asset_path,
                bytes_expected = asset.bytes,
                expected_size_x = asset.gltf_size_x,
                expected_size_y = asset.gltf_size_y,
                expected_size_z = asset.gltf_size_z,
                gltf_nodes = asset.gltf_nodes,
                gltf_scene_roots = asset.gltf_scene_roots,
                gltf_mesh_nodes = asset.gltf_mesh_nodes,
                gltf_mesh_definitions = asset.gltf_mesh_definitions,
                gltf_primitives = asset.gltf_primitives,
                gltf_materials = asset.gltf_materials
            };
            prefab = null;

            string projectFile = Path.Combine(projectRoot, asset.project_asset_path.Replace('/', Path.DirectorySeparatorChar));
            result.copy_success = File.Exists(projectFile);
            if (result.copy_success)
            {
                var bytes = File.ReadAllBytes(projectFile);
                result.bytes_copied = bytes.LongLength;
                result.sha256_match = Sha256Hex(bytes) == asset.sha256;
            }

            try
            {
                AssetDatabase.ImportAsset(asset.project_asset_path, ImportAssetOptions.ForceSynchronousImport);
                prefab = LoadPrefab(asset.project_asset_path);
                result.import_success = prefab != null;
                if (prefab == null)
                    result.import_error = "AssetDatabase did not return a GameObject prefab";
            }
            catch (Exception exception)
            {
                result.import_success = false;
                result.import_error = exception.Message;
            }

            if (prefab == null)
                return result;

            GameObject instance = null;
            try
            {
                instance = UnityEngine.Object.Instantiate(prefab);
                instance.name = asset.name + "__inspection";
                AnalyzeInstance(instance, asset, result);
            }
            catch (Exception exception)
            {
                result.import_error = string.IsNullOrEmpty(result.import_error)
                    ? "instantiate/analyze failed: " + exception.Message
                    : result.import_error + "; instantiate/analyze failed: " + exception.Message;
                Debug.LogException(exception);
            }
            finally
            {
                if (instance != null)
                    UnityEngine.Object.DestroyImmediate(instance);
            }

            return result;
        }

        private static GameObject LoadPrefab(string assetPath)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
            if (prefab != null)
                return prefab;

            foreach (var candidate in AssetDatabase.LoadAllAssetsAtPath(assetPath).OfType<GameObject>())
            {
                if (candidate.transform.parent == null)
                    return candidate;
            }
            return null;
        }

        private void AnalyzeInstance(GameObject instance, ManifestAsset asset, AssetValidation result)
        {
            var transforms = instance.GetComponentsInChildren<Transform>(true);
            var meshFilters = instance.GetComponentsInChildren<MeshFilter>(true);
            var renderers = instance.GetComponentsInChildren<MeshRenderer>(true);
            result.unity_transforms = transforms.Length;
            result.unity_mesh_filters = meshFilters.Length;
            result.unity_mesh_renderers = renderers.Length;

            var uniqueMeshes = new HashSet<Mesh>();
            var uniqueMaterials = new HashSet<string>();
            var uniqueShaders = new HashSet<string>();
            foreach (var filter in meshFilters)
            {
                if (filter.sharedMesh != null)
                {
                    uniqueMeshes.Add(filter.sharedMesh);
                    result.unity_submeshes_total += filter.sharedMesh.subMeshCount;
                }
            }

            foreach (var renderer in renderers)
            {
                var materials = renderer.sharedMaterials;
                result.unity_material_slots_total += materials.Length;
                int submeshCount = renderer.GetComponent<MeshFilter>() != null && renderer.GetComponent<MeshFilter>().sharedMesh != null
                    ? renderer.GetComponent<MeshFilter>().sharedMesh.subMeshCount
                    : 0;
                if (submeshCount != materials.Length)
                    result.submesh_material_slot_mismatches++;

                foreach (var material in materials)
                {
                    if (material == null)
                    {
                        result.missing_material_slots++;
                        continue;
                    }
                    uniqueMaterials.Add(material.name);
                    if (material.shader == null || material.shader.name == "Hidden/InternalErrorShader")
                        result.missing_shaders++;
                    else
                        uniqueShaders.Add(material.shader.name);
                }
            }

            result.unity_unique_meshes = uniqueMeshes.Count;
            result.unity_unique_materials = uniqueMaterials.Count;
            result.material_names = uniqueMaterials.OrderBy(x => x, StringComparer.Ordinal).ToList();
            result.shader_names = uniqueShaders.OrderBy(x => x, StringComparer.Ordinal).ToList();

            var components = instance.GetComponentsInChildren<Component>(true);
            foreach (var component in components)
            {
                if (component == null)
                    result.missing_scripts++;
            }

            foreach (var transform in transforms)
            {
                if (transform.parent != null && transform.localPosition.sqrMagnitude > 0.00000025f)
                    result.positioned_child_nodes++;
                if (transform.GetComponent<MeshFilter>() == null && transform.GetComponent<MeshRenderer>() == null)
                    result.empty_group_nodes++;
            }
            result.pivot_examples = transforms
                .Where(t => t.parent != null && t.localPosition.sqrMagnitude > 0.00000025f)
                .Take(16)
                .Select(t => t.name + " local=" + ValidationUtility.Vec(t.localPosition))
                .ToList();

            if (ValidationUtility.TryComputeBounds(instance, out Bounds bounds))
            {
                result.measured_size_x = bounds.size.x;
                result.measured_size_y = bounds.size.y;
                result.measured_size_z = bounds.size.z;
                result.size_delta_x = result.measured_size_x - result.expected_size_x;
                result.size_delta_y = result.measured_size_y - result.expected_size_y;
                result.size_delta_z = result.measured_size_z - result.expected_size_z;
                float tolerance = 0.006f;
                bool pass = Mathf.Abs(result.size_delta_x) <= tolerance &&
                            Mathf.Abs(result.size_delta_y) <= tolerance &&
                            Mathf.Abs(result.size_delta_z) <= tolerance;
                result.axis_size_check = pass
                    ? "pass: Unity bounds match glTF X/Y/Z dimensions within 6 mm"
                    : "warning: Unity bounds differ from glTF dimensions beyond 6 mm";
                result.bounds_contributors = DescribeBoundsContributors(instance);
            }

            AnalyzeMeshNormals(meshFilters, result);
            ValidatePivots(instance, result);
            WriteHierarchy(instance, result);
        }

        private void AnalyzeMeshNormals(MeshFilter[] meshFilters, AssetValidation result)
        {
            float windingDotSum = 0f;
            int windingSamples = 0;
            int windingPositive = 0;
            int radialSamples = 0;
            int radialPositive = 0;
            int unreadableMeshes = 0;

            foreach (var filter in meshFilters)
            {
                Mesh mesh = filter.sharedMesh;
                if (mesh == null)
                    continue;
                try
                {
                    var vertices = mesh.vertices;
                    var normals = mesh.normals;
                    var triangles = mesh.triangles;
                    if (vertices.Length == 0 || normals.Length != vertices.Length || triangles.Length < 3)
                        continue;

                    Vector3 centroid = Vector3.zero;
                    foreach (var vertex in vertices)
                        centroid += vertex;
                    centroid /= vertices.Length;

                    int triangleCount = triangles.Length / 3;
                    int stride = Mathf.Max(1, triangleCount / 12000);
                    for (int tri = 0; tri < triangleCount; tri += stride)
                    {
                        int i0 = triangles[tri * 3];
                        int i1 = triangles[tri * 3 + 1];
                        int i2 = triangles[tri * 3 + 2];
                        Vector3 geometric = Vector3.Cross(vertices[i1] - vertices[i0], vertices[i2] - vertices[i0]);
                        Vector3 interpolated = normals[i0] + normals[i1] + normals[i2];
                        if (geometric.sqrMagnitude > 0f && interpolated.sqrMagnitude > 0f)
                        {
                            float dot = Vector3.Dot(geometric.normalized, interpolated.normalized);
                            windingDotSum += dot;
                            windingSamples++;
                            if (dot > 0.2f)
                                windingPositive++;
                        }
                    }

                    int vertexStride = Mathf.Max(1, vertices.Length / 8000);
                    for (int i = 0; i < vertices.Length; i += vertexStride)
                    {
                        Vector3 radial = vertices[i] - centroid;
                        if (radial.sqrMagnitude > 0.0000001f && normals[i].sqrMagnitude > 0f)
                        {
                            radialSamples++;
                            if (Vector3.Dot(radial.normalized, normals[i].normalized) > 0.05f)
                                radialPositive++;
                        }
                    }
                }
                catch
                {
                    unreadableMeshes++;
                }
            }

            if (windingSamples > 0)
            {
                result.winding_normal_mean_dot = windingDotSum / windingSamples;
                result.winding_normal_positive_ratio = windingPositive / (float)windingSamples;
            }
            if (radialSamples > 0)
                result.radial_normal_positive_ratio = radialPositive / (float)radialSamples;
            result.mesh_readability_note = unreadableMeshes == 0
                ? "mesh vertex/normal data readable in editor"
                : unreadableMeshes + " mesh definitions were not readable in editor";
        }

        private static string DescribeBoundsContributors(GameObject instance)
        {
            var renderers = instance.GetComponentsInChildren<MeshRenderer>(false);
            if (renderers.Length == 0)
                return "no mesh renderers";
            MeshRenderer minX = null, maxX = null, minY = null, maxY = null, minZ = null, maxZ = null;
            foreach (var renderer in renderers)
            {
                Bounds b = renderer.bounds;
                if (minX == null || b.min.x < minX.bounds.min.x) minX = renderer;
                if (maxX == null || b.max.x > maxX.bounds.max.x) maxX = renderer;
                if (minY == null || b.min.y < minY.bounds.min.y) minY = renderer;
                if (maxY == null || b.max.y > maxY.bounds.max.y) maxY = renderer;
                if (minZ == null || b.min.z < minZ.bounds.min.z) minZ = renderer;
                if (maxZ == null || b.max.z > maxZ.bounds.max.z) maxZ = renderer;
            }
            return "xMin=" + minX.name + "@" + ValidationUtility.F(minX.bounds.min.x) +
                ", xMax=" + maxX.name + "@" + ValidationUtility.F(maxX.bounds.max.x) +
                ", yMin=" + minY.name + "@" + ValidationUtility.F(minY.bounds.min.y) +
                ", yMax=" + maxY.name + "@" + ValidationUtility.F(maxY.bounds.max.y) +
                ", zMin=" + minZ.name + "@" + ValidationUtility.F(minZ.bounds.min.z) +
                ", zMax=" + maxZ.name + "@" + ValidationUtility.F(maxZ.bounds.max.z);
        }

        private void ValidatePivots(GameObject instance, AssetValidation result)
        {
            if (result.name != "unity_calibration_assembly")
            {
                result.pivot_summary = "hierarchy preserved as imported transforms; positioned child nodes=" + result.positioned_child_nodes +
                    ", empty group nodes=" + result.empty_group_nodes +
                    ", glTF nodes=" + result.gltf_nodes + ", scene roots=" + result.gltf_scene_roots + ", Unity transforms=" + result.unity_transforms;
                return;
            }

            var checks = new[]
            {
                new KeyValuePair<string, Vector3>("calibration_cube", new Vector3(1.0f, 0f, 0f)),
                new KeyValuePair<string, Vector3>("calibration_cylinder", new Vector3(0.25f, 0f, 0f)),
                new KeyValuePair<string, Vector3>("assembly_base", new Vector3(-0.72f, 0f, 0f)),
                new KeyValuePair<string, Vector3>("assembly_pin", new Vector3(-0.72f, 0.04f, 0f)),
                new KeyValuePair<string, Vector3>("assembly_ring", new Vector3(-0.72f, 0.40f, 0f)),
                new KeyValuePair<string, Vector3>("calibration_bolt_0", new Vector3(-0.48f, 0.07f, 0.15f))
            };

            int pass = 0;
            var details = new List<string>();
            foreach (var check in checks)
            {
                var transform = FindDeepChild(instance.transform, check.Key);
                if (transform == null)
                {
                    details.Add(check.Key + "=missing");
                    continue;
                }
                float error = Vector3.Distance(transform.localPosition, check.Value);
                bool ok = error <= 0.003f;
                if (ok)
                    pass++;
                details.Add(check.Key + "=" + ValidationUtility.Vec(transform.localPosition) + (ok ? " pass" : " expected " + ValidationUtility.Vec(check.Value) + " error " + ValidationUtility.F(error)));
            }
            result.pivot_summary = "calibration glTFast-converted pivot positions passed " + pass + "/" + checks.Length + "; " + string.Join("; ", details);
        }

        private static Transform FindDeepChild(Transform root, string exactName)
        {
            foreach (var transform in root.GetComponentsInChildren<Transform>(true))
            {
                if (transform.name == exactName)
                    return transform;
            }
            return null;
        }

        private void WriteHierarchy(GameObject instance, AssetValidation result)
        {
            string relative = Path.Combine("hierarchy", result.name + ".txt");
            string output = Path.Combine(reportRoot, relative);
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            using (var writer = new StreamWriter(output, false, Encoding.UTF8))
            {
                writer.WriteLine("depth\tpath\tlocal_position\tlocal_euler\tlocal_scale\tmesh\tsubmeshes\tmaterials");
                WriteHierarchyNode(instance.transform, 0, writer);
            }
            result.hierarchy_file = "reports/" + relative.Replace(Path.DirectorySeparatorChar, '/');
        }

        private static void WriteHierarchyNode(Transform transform, int depth, StreamWriter writer)
        {
            string path = ValidationUtility.TransformPath(transform);
            var filter = transform.GetComponent<MeshFilter>();
            var renderer = transform.GetComponent<MeshRenderer>();
            string mesh = "-";
            string submeshes = "0";
            if (filter != null && filter.sharedMesh != null)
            {
                mesh = filter.sharedMesh.name;
                submeshes = filter.sharedMesh.subMeshCount.ToString(CultureInfo.InvariantCulture);
            }
            string materials = "-";
            if (renderer != null)
            {
                materials = string.Join("|", renderer.sharedMaterials.Select(m => m == null ? "<null>" : m.name));
            }
            writer.WriteLine(string.Join("\t", new[]
            {
                depth.ToString(CultureInfo.InvariantCulture),
                path,
                ValidationUtility.Vec(transform.localPosition),
                ValidationUtility.Vec(transform.localEulerAngles),
                ValidationUtility.Vec(transform.localScale),
                mesh,
                submeshes,
                materials
            }));

            foreach (Transform child in transform)
                WriteHierarchyNode(child, depth + 1, writer);
        }

        private void WriteImportSummary()
        {
            string path = Path.Combine(reportRoot, "asset-import-summary.tsv");
            using (var writer = new StreamWriter(path, false, Encoding.UTF8))
            {
                writer.WriteLine("asset\timport\tcopy\tsha\tunity_size_xyz\texpected_gltf_size_xyz\ttransforms\tmesh_renderers\tunique_materials\tmissing_materials\tmissing_shaders\tmissing_scripts\taxis_check");
                foreach (var asset in report.assets)
                {
                    writer.WriteLine(string.Join("\t", new[]
                    {
                        asset.name,
                        asset.import_success ? "ok" : "fail",
                        asset.copy_success ? "ok" : "fail",
                        asset.sha256_match ? "ok" : "fail",
                        ValidationUtility.Vec(new Vector3(asset.measured_size_x, asset.measured_size_y, asset.measured_size_z)),
                        ValidationUtility.Vec(new Vector3(asset.expected_size_x, asset.expected_size_y, asset.expected_size_z)),
                        asset.unity_transforms.ToString(CultureInfo.InvariantCulture),
                        asset.unity_mesh_renderers.ToString(CultureInfo.InvariantCulture),
                        asset.unity_unique_materials.ToString(CultureInfo.InvariantCulture),
                        asset.missing_material_slots.ToString(CultureInfo.InvariantCulture),
                        asset.missing_shaders.ToString(CultureInfo.InvariantCulture),
                        asset.missing_scripts.ToString(CultureInfo.InvariantCulture),
                        asset.axis_size_check
                    }));
                }
            }
        }

        private void WriteReports()
        {
            File.WriteAllText(Path.Combine(reportRoot, "validation-report.json"), JsonUtility.ToJson(report, true));
            WriteImportSummary();
            TryWriteCapturedLog();
        }

        private static string Sha256Hex(byte[] bytes)
        {
            using (var sha = SHA256.Create())
                return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "").ToLowerInvariant();
        }
    }
}
