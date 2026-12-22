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
            BuildHeroAssets(assets, report, screenshotRoot);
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
                light.intensity = 0.25f;
                light.shadows = LightShadows.None;
            }
            string output = Path.Combine(screenshotRoot, shotName + ".png");
            try
            {
                ValidationUtility.RenderCameraShot(report, sceneName, shotName, camera, output, targetNote);
            }
            finally
            {
                if (detailFill != null)
                    UnityEngine.Object.DestroyImmediate(detailFill);
                camera.fieldOfView = previousFieldOfView;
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

            var instance = ValidationUtility.InstantiateAsset(assets["tiling_validation_assembly"].prefab, root, "tiling_validation_assembly", Vector3.zero);
            RenderFramed(report, sceneName, "tiling_validation_iso", instance, camera, screenshotRoot, new Vector3(1f, 0.55f, -1f), margin: 1.22f, note: "dimensional validation assembly overview");

            camera.orthographic = false;
            camera.fieldOfView = 55f;
            camera.transform.position = new Vector3(-2.45f, -1.10f, -3.75f);
            camera.transform.LookAt(new Vector3(-2.45f, -1.10f, 2.8f));
            camera.nearClipPlane = 0.015f;
            camera.farClipPlane = 30f;
            ValidationUtility.RenderCameraShot(report, sceneName, "tiling_validation_corridor_axis", camera, Path.Combine(screenshotRoot, "tiling_validation_corridor_axis.png"), "inside repeated simplified corridor; checks pitch cadence and seam doubling");

            camera.transform.position = new Vector3(1.95f, -0.92f, -3.75f);
            camera.transform.LookAt(new Vector3(1.95f, -0.92f, 2.8f));
            ValidationUtility.RenderCameraShot(report, sceneName, "tiling_validation_docking_axis", camera, Path.Combine(screenshotRoot, "tiling_validation_docking_axis.png"), "inside repeated simplified docking tunnel; checks pitch cadence and ring seam doubling");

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

            if (!ValidationUtility.TryComputeBounds(root, out Bounds allBounds))
                allBounds = new Bounds(Vector3.zero, Vector3.one);
            RenderFramed(report, sceneName, "production_tiling_exterior_iso", root, camera, screenshotRoot, new Vector3(1f, 0.58f, -1f), margin: 1.25f, note: "production corridor modules and docking modules tiled side by side; sparse collar placement visible");

            camera.orthographic = false;
            camera.fieldOfView = 54f;
            camera.nearClipPlane = 0.012f;
            camera.farClipPlane = 35f;
            camera.transform.position = new Vector3(corridorX, corridorY + 1.18f, -3.65f);
            camera.transform.LookAt(new Vector3(corridorX, corridorY + 1.18f, 3.2f));
            ValidationUtility.RenderCameraShot(report, sceneName, "production_corridor_axis_tiling", camera, Path.Combine(screenshotRoot, "production_corridor_axis_tiling.png"), "inside production corridor at eye height; sparse trims at z=-0.60 and z=1.80");

            camera.transform.position = new Vector3(tunnelX, -1.05f, -3.75f);
            camera.transform.LookAt(new Vector3(tunnelX, -1.05f, 3.2f));
            ValidationUtility.RenderCameraShot(report, sceneName, "production_docking_axis_tiling", camera, Path.Combine(screenshotRoot, "production_docking_axis_tiling.png"), "inside production docking tunnel at walkway eye height; repeated 0.98 m pitch and entry ring");

            camera.fieldOfView = 38f;
            camera.transform.position = new Vector3(corridorX - 0.34f, corridorY + 1.32f, -2.55f);
            camera.transform.LookAt(new Vector3(corridorX, corridorY + 1.15f, -0.58f));
            ValidationUtility.RenderCameraShot(report, sceneName, "production_trim_joint_closeup", camera, Path.Combine(screenshotRoot, "production_trim_joint_closeup.png"), "sparse airlock connection collar at tiled interface; gasket/fishplate/contact-shadow inspection");

            camera.transform.position = new Vector3(tunnelX + 1.55f, -0.68f, -1.65f);
            camera.transform.LookAt(new Vector3(tunnelX, -1.42f, -0.98f));
            ValidationUtility.RenderCameraShot(report, sceneName, "production_docking_splice_closeup", camera, Path.Combine(screenshotRoot, "production_docking_splice_closeup.png"), "docking midsection seam closeup; splice/gasket overlap and tiling z-fighting inspection");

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
                ["airlock_corridor_connection_trim"] = new[]
                {
                    new DetailSpec("service_connector_closeup", new[] { "service_connector", "service_socket" }, new Vector3(0.75f, 0.38f, 1f), 1.55f, false, false, "socket shells, inserts, cover hinge and cable contact"),
                    new DetailSpec("threshold_closeup", new[] { "threshold_bridge", "connection_threshold" }, new Vector3(0.55f, 0.22f, 1f), 1.50f, false, false, "threshold cleats/hinges and joint contact")
                },
                ["docking_tunnel_midsection"] = new[]
                {
                    new DetailSpec("liner_hoop_detail", new[] { "mid_light_housing_0", "mid_light_lens_0", "mid_outer_panel_seam_0" }, new Vector3(0.8f, 0.30f, -1f), 1.45f, false, false, "local liner/seam/light layering near the hoop; contact-shadow and material-index check")
                },
                ["docking_tunnel_ring"] = new[]
                {
                    new DetailSpec("docking_clamp_closeup", new[] { "docking_clamp_0", "docking_clamp_jaw_0", "docking_hydraulic_barrel_0", "docking_hydraulic_rod_0" }, new Vector3(-0.9f, 0.45f, 0.65f), 1.55f, false, false, "clamp jaw, pin and hydraulic contact-shadow inspection")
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
                    new DetailSpec("tray_seal_closeup", new[] { "cryo_tray_seal_0" }, new Vector3(0.65f, 0.75f, 0.55f), 1.48f, false, false, "tray seal seating and translucent canopy/material layering")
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
                ["recovery_drone"] = new[]
                {
                    new DetailSpec("left_manipulator_closeup", new[] { "claw_left", "claw_wrist_hub_0", "claw_knuckle_0", "claw_tip_0" }, new Vector3(0.75f, 0.35f, 1f), 1.55f, false, false, "split claw pivot hierarchy, knuckles and hardened tips"),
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
            ValidationUtility.CenterInstanceOnStage(instance, 0.0f);

            if (!ValidationUtility.TryComputeBounds(instance, out Bounds bounds))
                bounds = new Bounds(Vector3.zero, Vector3.one);
            ValidationUtility.SetupEnvironment(root, bounds.center, Mathf.Max(bounds.extents.magnitude, 0.7f), true, -0.005f);

            RenderFramed(report, sceneName, assetName + "_overview", instance, camera, screenshotRoot, new Vector3(1f, 0.62f, 1f), margin: 1.24f, note: "asset overview after centering on validation floor");
            foreach (var detail in detailSpecs)
            {
                RenderFramed(
                    report,
                    sceneName,
                    assetName + "_" + detail.suffix,
                    instance,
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
