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
    /// <summary>
    /// Scene 04 (Data Core Recovery) repeatable same-angle lookdev harness.
    /// Outputs:
    ///   - build/unity-validation/screenshots/reference04_same_angle.png (1600x900)
    ///   - build/unity-validation/screenshots/reference04_detail_cartridge.png (1600x900)
    ///   - build/unity-validation/screenshots/reference04_overview.png (1600x900)
    ///
    /// Coordinate conversion note (verified against Unity glTFast 6.22.0):
    ///   Sculta (x, y, z) Z-up, front -Y, viewer's right +X
    ///   -> Unity (-x, z, -y) Y-up, front +Z, viewer's right -X, viewer's left +X.
    ///   With camera at negative-X / positive-Z looking toward (+X, +Y, -Z)? Wait:
    ///   Since Sculta +X (copper fins flank) -> Unity -X, and front -Y -> Unity +Z,
    ///   a viewer standing in front of the cartridge looking back at the bay stands
    ///   at (-X, +Y, +Z) looking toward (0, 0.90, 0.2). In that view, the copper fins
    ///   (-X flank) face right-toward-camera, and the open shaft (Sculta -X -> Unity +X)
    ///   opens on the left of the frame — matching references/04-Data-Core-Recovery.png.
    ///
    /// Honest Unity-native substitutions (documented in production/scene04-review-001.md):
    ///   - First-person EVA forearm, cobalt locking wrist ring, and gloved hand gripping pull handle
    ///   - Lower-right canvas tool pouch (holding Sculta-authored hard tools)
    ///   - Weathered stencil decals (GF-731, AVIONICS-A4, DATA CORE BAY 02, warning/barcode)
    ///   - Smoked translucent cobalt-blue cover shader & high-res procedural PCB texture
    ///   - Subtle additive Fresnel volumetric drone headlight cones
    /// </summary>
    public static class ReferenceFourSameAngleShot
    {
        private const int Width = 1600;
        private const int Height = 900;

        private enum MaterialClass
        {
            PaintedIvoryMetal,
            SafetyOchrePaint,
            BrushedCopper,
            MachinedBareMetal,
            DarkGunmetalFrame,
            SmokedCobaltPolycarbonate,
            WovenTechnicalFabric,
            EmissivePractical
        }

        private class MaterialLib
        {
            public Texture2D IvoryAlbedo;
            public Texture2D IvoryNormal;
            public Texture2D IvoryMetalGloss;
            public Texture2D OchreAlbedo;
            public Texture2D OchreNormal;
            public Texture2D CopperAlbedo;
            public Texture2D CopperNormal;
            public Texture2D SteelAlbedo;
            public Texture2D SteelNormal;
            public Texture2D GunmetalAlbedo;
            public Texture2D GunmetalNormal;
            public Texture2D FabricAlbedo;
            public Texture2D FabricNormal;
            public Texture2D PouchCanvasAlbedo;
            public Texture2D PouchCanvasNormal;
            public Texture2D PcbAlbedo;
            public Texture2D PcbEmission;
            public Texture2D WristBlueAlbedo;
            public Texture2D EvaSleeveAlbedo;
            public Texture2D CoverScratchNormal;
            public Texture2D CoverDustGloss;
            public Cubemap EnvCubemap;
            public Texture2D HazeAlpha;
        }

        public static void RenderReferenceFourSameAngle()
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
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("Reference04SameAngleRoot");

            var lib = BuildMaterialLibrary();

            // Environment lighting & custom HDR reflection cubemap matching warm bay + cold shaft.
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.17f, 0.26f, 0.40f, 1.0f);
            RenderSettings.ambientEquatorColor = new Color(0.12f, 0.18f, 0.27f, 1.0f);
            RenderSettings.ambientGroundColor = new Color(0.06f, 0.10f, 0.16f, 1.0f);
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom;
            RenderSettings.customReflectionTexture = lib.EnvCubemap;
            RenderSettings.reflectionIntensity = 1.04f;

            // Cold steel-blue atmospheric haze down the deep vertical machinery shaft.
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.110f, 0.230f, 0.370f, 1.0f);
            RenderSettings.fogDensity = 0.058f;

            // Load GLB prefabs.
            var rackPrefab = LoadPrefab("data_core_rack");
            var bulkheadPrefab = LoadPrefab("avionics_bay_bulkhead");
            var shaftKitPrefab = LoadPrefab("machinery_shaft_spool_deck");
            var abyssRingPrefab = LoadPrefab("machinery_shaft_abyss_ring");
            var serviceWallPrefab = LoadPrefab("machinery_shaft_service_wall");
            var hardwarePrefab = LoadPrefab("scene04_floating_hardware");
            var dronePrefab = LoadPrefab("recovery_drone");

            // 1. Bulkhead & Work Deck at origin.
            var bulkhead = UnityEngine.Object.Instantiate(bulkheadPrefab, Vector3.zero, Quaternion.identity, root.transform);
            bulkhead.name = "avionics_bay_bulkhead";

            // 2. Hero Data-Core Rack seated in the bay (hide outer rack columns/plates overlapped by bulkhead
            //    and hide generic loose_bolts superseded by hero threaded bolts from scene04_floating_hardware).
            var rack = UnityEngine.Object.Instantiate(rackPrefab, Vector3.zero, Quaternion.identity, root.transform);
            rack.name = "data_core_rack_hero";
            HideRackOverlaps(rack);

            // Prepare box-projected UVs + tangents and apply reusable PBR material classes.
            var uvCache = new Dictionary<Mesh, Mesh>();
            ApplyMaterialClasses(bulkhead, lib, uvCache, isCartridge: false);
            ApplyMaterialClasses(rack, lib, uvCache, isCartridge: true);
            UpgradeCartridgePcbAndCover(rack, lib);

            // Locate world-space landmarks on hero cartridge.
            Transform pullHandleTf = FindExactTransform(rack.transform, "pull_handle");
            Bounds handleBounds = ComputeHierarchyBounds(pullHandleTf);
            Bounds finBounds = ComputeKeywordBounds(rack.transform, "copper_cooling_fin");
            Bounds coverBounds = ComputeHierarchyBounds(FindExactTransform(rack.transform, "top_cover"));
            Debug.Log($"[Scene04] handleBounds center={handleBounds.center} size={handleBounds.size}");
            Debug.Log($"[Scene04] finBounds center={finBounds.center} size={finBounds.size}");
            Debug.Log($"[Scene04] coverBounds center={coverBounds.center} size={coverBounds.size}");

            // 3. Weathered Industrial Stencil Decals on Bulkhead & Cartridge Front Face (Unity-native quads).
            BuildBulkheadDecals(root.transform, lib);

            // 4. Deep Cold-Blue Vertical Machinery Shaft (spool stacks + curved abyss gallery rings + pipe banks).
            BuildMachineryShaft(root.transform, shaftKitPrefab, abyssRingPrefab, serviceWallPrefab, lib, uvCache);

            // 5. Hovering Recovery Drone clearly in open upper-left shaft abyss, clear of bulkhead corner & railings.
            var drone = BuildHoveringDrone(root.transform, dronePrefab, lib, uvCache,
                new Vector3(3.20f, 1.50f, -0.68f),
                new Vector3(0.0f, 0.90f, 0.55f));

            // 6. Floating Zero-G Hero Socket-Head Bolts & Washers (from scene04_floating_hardware.glb).
            BuildFloatingHardware(root.transform, hardwarePrefab, lib, uvCache);

            // 11. Hero Camera — positioned first so foreground pouch & decals align tightly to frustum.
            var camera = ValidationUtility.CreateCamera(root, "reference04_hero_camera");
            var camData = camera.GetComponent<UniversalAdditionalCameraData>();
            if (camData == null)
                camData = camera.gameObject.AddComponent<UniversalAdditionalCameraData>();
            camData.renderPostProcessing = true;
            camData.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            camData.antialiasingQuality = AntialiasingQuality.High;

            Vector3 camPos = new Vector3(-0.84f, 1.24f, 1.56f);
            Vector3 camTarget = new Vector3(0.14f, 0.99f, 0.10f);
            camera.fieldOfView = 59f;
            camera.nearClipPlane = 0.02f;
            camera.farClipPlane = 70f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.045f, 0.105f, 0.205f, 1.0f);
            camera.transform.position = camPos;
            camera.transform.LookAt(camTarget, Vector3.up);
            camera.transform.rotation = camera.transform.rotation * Quaternion.Euler(0f, 0f, -2.0f);

            // 7. Foreground Canvas Tool Pouch anchored in lower-right corner of the hero camera view.
            Vector3 pouchPos = camPos + camera.transform.forward * 0.60f + camera.transform.right * 0.40f - camera.transform.up * 0.26f;
            var pouch = BuildToolPouch(root.transform, hardwarePrefab, lib, uvCache, pouchPos);

            // 8. Foreground First-Person EVA Forearm, Cobalt Wrist Ring & Gloved Hand gripping pull handle.
            Vector3 gripCenter = handleBounds.size.sqrMagnitude > 0.0001f
                ? new Vector3(handleBounds.center.x + 0.032f, handleBounds.center.y, handleBounds.center.z + 0.012f)
                : new Vector3(0.055f, 0.878f, 0.975f);
            BuildEvaArmAndGlove(root.transform, lib, gripCenter, camPos);

            // 9. Warm-vs-Cool Practical Lighting Rig.
            SetupLighting(root.transform, gripCenter, coverBounds.center, finBounds.center, drone.transform);

            // 10. Post-Processing Volume (ACES, restrained bloom, crisp industrial contrast).
            CreatePostVolume(root);

            // Log viewport projections of key landmarks.
            LogViewport(camera, "handle", gripCenter);
            LogViewport(camera, "copper_fins", finBounds.center);
            LogViewport(camera, "blue_cover", coverBounds.center);
            LogViewport(camera, "drone", drone.transform.position);
            LogViewport(camera, "gf731_band", new Vector3(-0.74f, 1.57f, 0.168f));
            LogViewport(camera, "datacore_bay02", new Vector3(-0.66f, 0.72f, 0.145f));
            LogViewport(camera, "pouch", pouch.transform.position);
            LogViewport(camera, "eva_glove", gripCenter + new Vector3(0.08f, -0.02f, 0.10f));

            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string validationRoot = Directory.GetParent(projectRoot).FullName;
            string screenshotDir = Path.Combine(validationRoot, "screenshots");
            Directory.CreateDirectory(screenshotDir);

            // Render main same-angle shot.
            RenderShot(camera, Path.Combine(screenshotDir, "reference04_same_angle.png"));

            // Render cartridge detail diagnostic shot (copper fins, smoked cover, PCB, handle/glove contact).
            Vector3 oldPos = camera.transform.position;
            Quaternion oldRot = camera.transform.rotation;
            float oldFov = camera.fieldOfView;
            camera.fieldOfView = 42f;
            camera.transform.position = new Vector3(-0.66f, 1.09f, 0.88f);
            camera.transform.LookAt(new Vector3(-0.08f, 0.90f, 0.50f), Vector3.up);
            RenderShot(camera, Path.Combine(screenshotDir, "reference04_detail_cartridge.png"));

            // Render wider overview diagnostic shot.
            camera.fieldOfView = 60f;
            camera.transform.position = new Vector3(-1.35f, 1.68f, 2.55f);
            camera.transform.LookAt(new Vector3(0.35f, 0.95f, -0.25f), Vector3.up);
            RenderShot(camera, Path.Combine(screenshotDir, "reference04_overview.png"));

            // Restore hero camera before saving scene.
            camera.transform.position = oldPos;
            camera.transform.rotation = oldRot;
            camera.fieldOfView = oldFov;

            Directory.CreateDirectory("Assets/ValidationScenes");
            EditorSceneManager.SaveScene(scene, "Assets/ValidationScenes/Reference04SameAngle.unity");
            AssetDatabase.SaveAssets();
            Debug.Log("[Scene04] Rendered same-angle, detail, and overview shots to " + screenshotDir);
        }

        // -------------------------------------------------------------------------
        // Scene Builders
        // -------------------------------------------------------------------------

        private static void HideRackOverlaps(GameObject rack)
        {
            foreach (var renderer in rack.GetComponentsInChildren<MeshRenderer>(true))
            {
                string path = ValidationUtility.TransformPath(renderer.transform).ToLowerInvariant();
                // Keep bay_lip, rack/slides, rack/connector, rack/lock, bay_status_*, core/*.
                // Hide rack outer frame columns, outer flat rack/panels, rack_id_plate, rack_bolts, and generic loose_bolts.
                bool hide =
                    path.Contains("/rack/panels/") ||
                    path.Contains("/rack/loose_hardware/") ||
                    path.Contains("/rack/fasteners/") ||
                    path.Contains("rack_id_plate") ||
                    path.Contains("rack_left") ||
                    path.Contains("rack_right") ||
                    path.Contains("rack_top") ||
                    path.Contains("rack_bottom");
                if (hide)
                    renderer.enabled = false;
            }
        }

        private static void BuildMachineryShaft(
            Transform parent,
            GameObject shaftKitPrefab,
            GameObject abyssRingPrefab,
            GameObject serviceWallPrefab,
            MaterialLib lib,
            Dictionary<Mesh, Mesh> uvCache)
        {
            var shaftRoot = new GameObject("machinery_shaft_environment").transform;
            shaftRoot.SetParent(parent, false);

            // 1. Giant dual-bay cable spools marching back along the RIGHT shaft wall (hugging bulkhead return),
            //    keeping the central deep-blue abyss canyon cleanly open behind the hovering drone silhouette.
            Vector3[] spoolPositions =
            {
                // Tier 1 (right behind bulkhead opening corner)
                new Vector3(4.35f,  3.10f, -3.20f),
                new Vector3(4.35f,  0.10f, -3.20f),
                new Vector3(4.35f, -2.90f, -3.20f),
                new Vector3(4.35f, -5.90f, -3.20f),
                // Tier 2 (receding deeper along right wall)
                new Vector3(6.45f,  3.50f, -5.60f),
                new Vector3(6.45f,  0.30f, -5.60f),
                new Vector3(6.45f, -2.90f, -5.60f),
                new Vector3(6.45f, -6.10f, -5.60f),
                // Tier 3 (distant cavernous depth)
                new Vector3(8.70f,  2.80f, -8.20f),
                new Vector3(8.70f, -0.60f, -8.20f),
                new Vector3(8.70f, -4.00f, -8.20f),
                new Vector3(8.70f, -7.40f, -8.20f),
            };
            for (int i = 0; i < spoolPositions.Length; i++)
            {
                float s = i >= 8 ? 1.18f : (i >= 4 ? 1.12f : 1.06f);
                var inst = CloneShaftSubgroup(shaftKitPrefab, "cable_spool", "shaft_spool_" + i,
                    shaftRoot, spoolPositions[i], Quaternion.Euler(0f, -38f, 0f), s, lib, uvCache);
                if (inst == null)
                    Debug.LogWarning("[Scene04] missing shaft subgroup: cable_spool");
            }

            // 1b. Bolted service-wall backings behind each spool tier. The reference reads as machinery
            //     embedded into a vertical industrial wall, not free-floating spools in blue fog.
            Quaternion serviceWallRot = Quaternion.Euler(0f, -134f, 0f);
            Vector3[] serviceWallCenters =
            {
                new Vector3(4.35f, -1.35f, -3.20f),
                new Vector3(6.45f, -1.45f, -5.60f),
                new Vector3(8.70f, -1.85f, -8.20f),
            };
            for (int i = 0; i < serviceWallCenters.Length; i++)
            {
                // Offset away from the hero camera into the shaft depth so spools/cradles sit proud of the wall.
                Vector3 backingOffset = new Vector3(0.72f, 0f, -0.70f).normalized * (0.92f + i * 0.12f);
                float wallScale = 1.00f + i * 0.06f;
                var backingWall = CloneShaftSubgroup(serviceWallPrefab, "service_wall_panel", "shaft_service_wall_" + i,
                    shaftRoot, serviceWallCenters[i] + backingOffset, serviceWallRot, wallScale, lib, uvCache);
                if (backingWall != null)
                {
                    backingWall.transform.localScale = new Vector3(wallScale, wallScale, wallScale * 1.58f);
                    ApplyServiceArmorVariation(backingWall);
                }
            }

            // 1c. Additional staggered service-wall cladding fills the distant canyon with real bolted
            //     machinery detail instead of exposing the flat enclosing backstop. Small deterministic
            //     yaw/scale offsets keep the repeated modular kit from reading as a copy-pasted grid.
            Vector3[] claddingCenters =
            {
                new Vector3( 6.20f,  1.00f, -5.70f),
                new Vector3( 8.80f,  2.30f, -8.40f),
                new Vector3(11.80f, -0.50f, -11.20f),
                new Vector3(10.20f, -5.40f, -10.00f),
            };
            for (int i = 0; i < claddingCenters.Length; i++)
            {
                float yaw = -137f + (StableHash01("cladyaw" + i) - 0.5f) * 7f;
                float scale = 0.58f + i * 0.045f + StableHash01("clads" + i) * 0.05f;
                var cladding = CloneShaftSubgroup(serviceWallPrefab, "service_wall_panel", "shaft_service_cladding_" + i,
                    shaftRoot, claddingCenters[i], Quaternion.Euler(0f, yaw, 0f), scale, lib, uvCache);
                if (cladding != null)
                {
                    cladding.transform.localScale = new Vector3(scale, scale, scale * 1.38f);
                    ApplyServiceArmorVariation(cladding);
                }
            }

            // 2. Narrow yellow-railed catwalks tucked along spool lower ledges (NO rail cutting across drone silhouette!).
            Vector3[] catwalkPositions =
            {
                new Vector3(4.35f, -1.45f, -2.60f),
                new Vector3(4.50f, -4.45f, -2.82f),
                new Vector3(6.45f, -1.35f, -5.00f),
                new Vector3(6.60f, -4.55f, -5.22f),
                new Vector3(8.70f, -2.35f, -7.60f),
                new Vector3(8.90f, -5.75f, -7.90f),
            };
            for (int i = 0; i < catwalkPositions.Length; i++)
            {
                float yaw = -38f + (StableHash01("catyaw" + i) - 0.5f) * 10f;
                float scale = 0.97f + StableHash01("cats" + i) * 0.13f;
                CloneShaftSubgroup(shaftKitPrefab, "catwalk_bay", "shaft_catwalk_" + i,
                    shaftRoot, catwalkPositions[i], Quaternion.Euler(0f, yaw, 0f), scale, lib, uvCache);
            }

            // 3. Curved abyss gallery rings aligned directly along the open sightline behind the hovering drone,
            //    creating tiered glowing cyan-white horizontal bands fading down into the cold blue canyon.
            for (int r = 0; r < 5; r++)
            {
                float ry = 4.8f - r * 3.0f + (StableHash01("ringy" + r) - 0.5f) * 0.42f;
                float rx = 11.05f + (StableHash01("ringx" + r) - 0.5f) * 0.52f;
                float rz = -5.35f + (StableHash01("ringz" + r) - 0.5f) * 0.56f;
                float yaw = -56f + (StableHash01("ringyaw" + r) - 0.5f) * 10f;
                var ring = CloneShaftSubgroup(abyssRingPrefab, "abyss_gallery_ring", "shaft_abyss_ring_" + r,
                    shaftRoot, new Vector3(rx, ry, rz), Quaternion.Euler(0f, yaw, 0f), 0.94f + StableHash01("rings" + r) * 0.12f, lib, uvCache);
                if (ring != null) ApplyAbyssRingVariation(ring, r, deep: false);
            }
            for (int r = 0; r < 4; r++)
            {
                float ry = 3.9f - r * 3.4f + (StableHash01("dringy" + r) - 0.5f) * 0.42f;
                float rx = 14.05f + (StableHash01("dringx" + r) - 0.5f) * 0.62f;
                float rz = -8.05f + (StableHash01("dringz" + r) - 0.5f) * 0.70f;
                float yaw = -52f + (StableHash01("dringyaw" + r) - 0.5f) * 12f;
                var ring = CloneShaftSubgroup(abyssRingPrefab, "abyss_gallery_ring", "shaft_abyss_ring_deep_" + r,
                    shaftRoot, new Vector3(rx, ry, rz), Quaternion.Euler(0f, yaw, 0f), 1.08f + StableHash01("drings" + r) * 0.14f, lib, uvCache);
                if (ring != null) ApplyAbyssRingVariation(ring, r, deep: true);
            }

            // 3b. Sagging service-cable drops layered along the side walls, carefully kept out of the
            //     drone's clean central silhouette while breaking the repetitive horizontal ring rhythm.
            Vector3[] cableDropPositions =
            {
                new Vector3(4.90f,  3.30f, -1.90f),
                new Vector3(5.90f, -2.70f, -3.10f),
                new Vector3(7.70f,  3.00f, -5.30f),
                new Vector3(9.80f, -3.30f, -7.80f),
            };
            for (int i = 0; i < cableDropPositions.Length; i++)
            {
                float yaw = 64f + (StableHash01("cableyaw" + i) - 0.5f) * 14f;
                CloneShaftSubgroup(serviceWallPrefab, "hanging_cable_bundle", "shaft_hanging_cables_" + i,
                    shaftRoot, cableDropPositions[i], Quaternion.Euler(0f, yaw, 0f), 0.72f + StableHash01("cables" + i) * 0.18f, lib, uvCache);
            }

            // 3c. Layered soft atmospheric depth cards inside the open shaft. These are procedural
            //     validation atmosphere (not reference projection): they soften distant structure,
            //     bloom the strip lights visually, and create the humid blue canyon depth cue.
            CreateAtmosphericHazeCard(shaftRoot.transform, "shaft_haze_near",
                new Vector3(4.9f, 0.5f, -2.0f), new Vector2(9.5f, 8.5f),
                new Color(0.18f, 0.32f, 0.48f, 0.25f), lib.HazeAlpha);
            CreateAtmosphericHazeCard(shaftRoot.transform, "shaft_haze_mid",
                new Vector3(7.3f, -0.1f, -4.2f), new Vector2(11.5f, 10.0f),
                new Color(0.17f, 0.31f, 0.47f, 0.34f), lib.HazeAlpha);
            CreateAtmosphericHazeCard(shaftRoot.transform, "shaft_haze_far",
                new Vector3(10.0f, -0.8f, -6.5f), new Vector2(13.5f, 11.5f),
                new Color(0.16f, 0.30f, 0.46f, 0.44f), lib.HazeAlpha);
            CreateAtmosphericHazeCard(shaftRoot.transform, "shaft_haze_abyss",
                new Vector3(12.8f, -1.5f, -8.9f), new Vector2(15.0f, 13.0f),
                new Color(0.15f, 0.28f, 0.44f, 0.52f), lib.HazeAlpha);

            // 4. Dense vertical industrial pipe banks tucked tightly against the bulkhead return & outer left truss
            //    (kept completely clear of the drone's background sightline into the abyss canyon!).
            Vector3[] pipePositions =
            {
                new Vector3(1.55f,  1.60f, -1.05f),
                new Vector3(1.55f, -2.80f, -1.05f),
                new Vector3(2.20f,  1.90f, -2.45f),
                new Vector3(2.20f, -2.50f, -2.45f),
                new Vector3(2.75f,  1.60f, -3.55f),
                new Vector3(2.75f, -2.80f, -3.55f),
                new Vector3(7.45f,  2.00f, -0.75f),
                new Vector3(7.45f, -2.40f, -0.75f),
            };
            for (int i = 0; i < pipePositions.Length; i++)
            {
                float yaw = i < 4 ? 86f : -38f;
                CloneShaftSubgroup(abyssRingPrefab, "shaft_pipe_bank", "shaft_pipe_bank_" + i,
                    shaftRoot, pipePositions[i], Quaternion.Euler(0f, yaw, 0f), 1.00f, lib, uvCache);
            }

            // 5. Compact cantilevered curved balconies mounted on the far-left yellow truss column.
            CloneShaftSubgroup(shaftKitPrefab, "curved_balcony", "shaft_balcony_upper",
                shaftRoot, new Vector3(6.35f,  0.15f, -1.05f), Quaternion.Euler(0f, 132f, 0f), 0.80f, lib, uvCache);
            CloneShaftSubgroup(shaftKitPrefab, "curved_balcony", "shaft_balcony_lower",
                shaftRoot, new Vector3(6.65f, -2.45f, -1.55f), Quaternion.Euler(0f, 132f, 0f), 0.84f, lib, uvCache);
            CloneShaftSubgroup(shaftKitPrefab, "curved_balcony", "shaft_balcony_deep",
                shaftRoot, new Vector3(10.20f, 2.60f, -5.20f), Quaternion.Euler(0f, 132f, 0f), 0.88f, lib, uvCache);

            // 6. Tall weathered-yellow lattice truss towers anchoring the far-left & outer far edges
            //    (kept clear of the central drone silhouette & abyss canyon sightline).
            float[] trussYs = { -7.6f, -3.4f, 0.8f, 5.0f };
            for (int i = 0; i < trussYs.Length; i++)
            {
                CloneShaftSubgroup(shaftKitPrefab, "truss_column", "shaft_truss_left_" + i,
                    shaftRoot, new Vector3(5.85f, trussYs[i], -0.35f), Quaternion.Euler(0f, 32f, 0f), 1.00f, lib, uvCache);
                CloneShaftSubgroup(shaftKitPrefab, "truss_column", "shaft_truss_far_" + i,
                    shaftRoot, new Vector3(14.50f, trussYs[i] - 0.2f, -3.20f), Quaternion.Euler(0f, 44f, 0f), 1.08f, lib, uvCache);
            }

            // 7. Distant tiny practical speck beacons (cold cyan-white + warm amber) for cavernous scale.
            var cyanBeaconMat = MakeEmissiveMaterial("shaft_beacon_cyan",
                new Color(0.55f, 0.90f, 1.0f), new Color(0.42f, 0.86f, 1.0f) * 5.0f);
            var amberBeaconMat = MakeEmissiveMaterial("shaft_beacon_amber",
                new Color(1.0f, 0.68f, 0.28f), new Color(1.0f, 0.50f, 0.12f) * 4.4f);
            for (int b = 0; b < 24; b++)
            {
                float bx = Mathf.Lerp(5.4f, 13.8f, StableHash01("bcx" + b));
                float by = Mathf.Lerp(-8.2f, 4.8f, StableHash01("bcy" + b));
                float bz = Mathf.Lerp(-3.2f, -11.6f, StableHash01("bcz" + b));
                bool isAmber = (b % 3 == 0);
                var beacon = GameObject.CreatePrimitive(PrimitiveType.Cube);
                beacon.name = "shaft_beacon_" + b;
                beacon.transform.SetParent(shaftRoot, false);
                beacon.transform.position = new Vector3(bx, by, bz);
                beacon.transform.localScale = isAmber ? new Vector3(0.09f, 0.055f, 0.09f) : new Vector3(0.14f, 0.07f, 0.14f);
                var mr = beacon.GetComponent<MeshRenderer>();
                mr.sharedMaterial = isAmber ? amberBeaconMat : cyanBeaconMat;
                mr.shadowCastingMode = ShadowCastingMode.Off;
            }

            // 8. Structural shaft ribs framing the deeper edges without obstructing the central canyon.
            Vector3[] ribPositions =
            {
                new Vector3(2.85f,  2.8f, -4.30f),
                new Vector3(2.85f, -1.4f, -4.30f),
                new Vector3(2.85f, -5.6f, -4.30f),
                new Vector3(11.60f, 1.8f, -7.20f),
                new Vector3(11.60f,-2.4f, -7.20f),
                new Vector3(11.60f,-6.6f, -7.20f),
            };
            for (int i = 0; i < ribPositions.Length; i++)
            {
                CloneShaftSubgroup(shaftKitPrefab, "structural_rib", "shaft_rib_" + i,
                    shaftRoot, ribPositions[i], Quaternion.Euler(0f, 52f, 0f), 1.15f, lib, uvCache);
            }

            // 9. Pushed-back enclosing steel-blue shaft walls purely as far backstop preventing void leaks.
            var wallMat = MakeLitMaterial("shaft_enclosure_blue", new Color(0.08f, 0.17f, 0.28f), 0.24f, 0.24f);
            wallMat.SetColor("_EmissionColor", new Color(0.06f, 0.14f, 0.24f));
            wallMat.EnableKeyword("_EMISSION");

            var backWall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            backWall.name = "shaft_back_enclosure";
            backWall.transform.SetParent(shaftRoot, false);
            backWall.transform.position = new Vector3(13.5f, -1.5f, -16.0f);
            backWall.transform.rotation = Quaternion.Euler(0f, 40f, 0f);
            backWall.transform.localScale = new Vector3(44f, 48f, 0.5f);
            backWall.GetComponent<MeshRenderer>().sharedMaterial = wallMat;

            var sideWall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            sideWall.name = "shaft_left_enclosure";
            sideWall.transform.SetParent(shaftRoot, false);
            sideWall.transform.position = new Vector3(20.0f, -1.5f, -2.0f);
            sideWall.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
            sideWall.transform.localScale = new Vector3(38f, 48f, 0.5f);
            sideWall.GetComponent<MeshRenderer>().sharedMaterial = wallMat;

            var floorWall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floorWall.name = "shaft_floor_enclosure";
            floorWall.transform.SetParent(shaftRoot, false);
            floorWall.transform.position = new Vector3(10.0f, -16.0f, -6.5f);
            floorWall.transform.localScale = new Vector3(36f, 0.5f, 36f);
            floorWall.GetComponent<MeshRenderer>().sharedMaterial = wallMat;
        }

        private static void ApplyServiceArmorVariation(GameObject wallWrapper)
        {
            // URP property-block variation keeps the shared armor material cheap while making the
            // 4x8 bolted tile grid legible even in the validation rig's mostly shadowless floodlighting.
            foreach (var r in wallWrapper.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (!r.name.StartsWith("service_wall_armor_tile", StringComparison.Ordinal))
                    continue;
                float v = 0.84f + StableHash01("armorplate" + r.name) * 0.28f;
                var block = new MaterialPropertyBlock();
                r.GetPropertyBlock(block);
                block.SetColor("_BaseColor", new Color(0.42f * v, 0.46f * v, 0.50f * v));
                r.SetPropertyBlock(block);
            }
        }

        private static void ApplyAbyssRingVariation(GameObject ringWrapper, int ringIndex, bool deep)
        {
            // Break the synthetic perfectly continuous neon cage into partially maintained industrial tiers:
            // retain structure everywhere, but omit alternating strip-lens segments and some low kick rails.
            foreach (var r in ringWrapper.GetComponentsInChildren<MeshRenderer>(true))
            {
                string n = r.name;
                if ((n == "ring_kick_rail" && (deep || (ringIndex % 2) == 1)) ||
                    (n == "ring_rail_mid" && ((!deep && ringIndex % 3 == 1) || (deep && ringIndex % 2 == 0))) ||
                    (n == "ring_rail_top" && deep && ringIndex % 2 == 1))
                {
                    r.enabled = false;
                    continue;
                }
                if (!n.StartsWith("abyss_cyan_strip_top_", StringComparison.Ordinal) &&
                    !n.StartsWith("abyss_cyan_strip_low_", StringComparison.Ordinal))
                    continue;

                int underscore = n.LastIndexOf('_');
                if (underscore < 0 || !int.TryParse(n.Substring(underscore + 1), out int stripIndex))
                    continue;
                int pattern = (stripIndex * 7 + ringIndex * 3 + (deep ? 5 : 0)) % 10;
                if (pattern < 5)
                    r.enabled = false;
            }
        }

        private static GameObject CloneShaftSubgroup(
            GameObject prefab,
            string subgroupName,
            string instanceName,
            Transform parent,
            Vector3 worldPos,
            Quaternion worldRot,
            float scale,
            MaterialLib lib,
            Dictionary<Mesh, Mesh> uvCache)
        {
            var fullClone = UnityEngine.Object.Instantiate(prefab, Vector3.zero, Quaternion.identity);
            var targetSub = FindExactTransform(fullClone.transform, subgroupName);
            if (targetSub == null)
            {
                UnityEngine.Object.DestroyImmediate(fullClone);
                return null;
            }
            // Detach only the requested subgroup at identity world transform, then destroy siblings.
            targetSub.SetParent(null, true);
            UnityEngine.Object.DestroyImmediate(fullClone);
            targetSub.name = instanceName;
            Bounds b = ComputeHierarchyBounds(targetSub);
            var wrapper = new GameObject(instanceName + "_pivot");
            wrapper.transform.SetParent(parent, false);
            wrapper.transform.localPosition = worldPos;
            wrapper.transform.localRotation = worldRot;
            wrapper.transform.localScale = Vector3.one * scale;
            // worldPositionStays=false keeps targetSub's localPosition relative to wrapper directly!
            targetSub.SetParent(wrapper.transform, false);
            targetSub.localPosition = -b.center;

            ApplyMaterialClasses(wrapper, lib, uvCache, isCartridge: false);
            return wrapper;
        }

        private static GameObject BuildHoveringDrone(
            Transform parent,
            GameObject dronePrefab,
            MaterialLib lib,
            Dictionary<Mesh, Mesh> uvCache,
            Vector3 position,
            Vector3 lookTarget)
        {
            var drone = UnityEngine.Object.Instantiate(dronePrefab, parent, false);
            drone.name = "hovering_recovery_drone";
            drone.transform.position = position;
            // Source -Y front -> Unity +Z; LookAt aims local +Z straight at the target bay.
            drone.transform.LookAt(lookTarget, Vector3.up);
            // Slight banking roll for alive zero-G hover pose (sized for clean shaft separation).
            drone.transform.rotation = drone.transform.rotation * Quaternion.Euler(4f, 0f, -6f);
            drone.transform.localScale = Vector3.one * 0.96f;

            ApplyMaterialClasses(drone, lib, uvCache, isCartridge: false);

            // Close the top hatch cleanly around its hinge pivot.
            Transform openHatch = FindExactTransform(drone.transform, "open_hatch");
            Transform hatchLiner = FindExactTransform(drone.transform, "hatch_liner");
            if (openHatch != null)
                openHatch.localRotation = Quaternion.Euler(75f, 0f, 0f) * openHatch.localRotation;
            if (hatchLiner != null)
                hatchLiner.localRotation = Quaternion.Euler(75f, 0f, 0f) * hatchLiner.localRotation;

            // Slightly reach front manipulator arms forward/downward and tuck rear legs.
            Transform flLeg = FindExactTransform(drone.transform, "leg_front_left");
            Transform frLeg = FindExactTransform(drone.transform, "leg_front_right");
            if (flLeg != null) flLeg.localRotation = Quaternion.Euler(-16f, 0f, 10f) * flLeg.localRotation;
            if (frLeg != null) frLeg.localRotation = Quaternion.Euler(-16f, 0f, -10f) * frLeg.localRotation;

            // Make headlamp lenses bright cool-white/ice-blue matching reference 04.
            var coolLensMat = MakeEmissiveMaterial("drone_cool_headlamp",
                new Color(0.90f, 0.96f, 1.0f), new Color(0.82f, 0.93f, 1.0f) * 6.5f);
            foreach (var r in drone.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (r.name.Contains("headlamp_lens"))
                {
                    r.sharedMaterial = coolLensMat;
                    // Add subtle soft volumetric light cone projecting from each headlamp.
                    CreateVolumetricCone(r.transform, "headlamp_cone_" + r.name, 2.2f, 0.27f,
                        new Color(0.70f, 0.88f, 1.0f, 0.032f));
                }
            }

            // Practical spotlight aimed from the drone onto the data-core bay.
            var spotGo = new GameObject("drone_headlight_spot");
            spotGo.transform.SetParent(drone.transform, false);
            spotGo.transform.localPosition = new Vector3(0f, 0.20f, 0.22f);
            spotGo.transform.localRotation = Quaternion.identity;
            var spot = spotGo.AddComponent<Light>();
            spot.type = LightType.Spot;
            spot.color = new Color(0.80f, 0.92f, 1.0f);
            spot.intensity = 10.5f;
            spot.range = 8.5f;
            spot.spotAngle = 44f;
            spot.innerSpotAngle = 20f;
            spot.shadows = LightShadows.Soft;

            // Add subtle cool blue backlight rim right behind the hovering drone silhouette.
            AddPoint(drone.transform, "drone_back_rim", new Vector3(0f, 0.35f, -0.85f), 2.8f, 1.8f,
                new Color(0.42f, 0.72f, 1.0f), shadows: false);

            return drone;
        }

        private static GameObject BuildFloatingHardware(
            Transform parent,
            GameObject hardwarePrefab,
            MaterialLib lib,
            Dictionary<Mesh, Mesh> uvCache)
        {
            var group = new GameObject("zero_g_floating_hardware");
            group.transform.SetParent(parent, false);

            // Hero close-up bolts & washers drifting in clean negative space around the cartridge.
            var specs = new[]
            {
                ("socket_bolt_m16", new Vector3( 0.44f, 1.02f, 0.88f), new Vector3( 28f,  15f,  42f), 1.38f),
                ("socket_bolt_m16", new Vector3( 0.34f, 0.72f, 1.06f), new Vector3(-42f,  60f,  18f), 1.34f),
                ("socket_bolt_m12", new Vector3(-0.32f, 0.69f, 0.82f), new Vector3( 58f, -24f, -35f), 1.45f),
                ("socket_bolt_m16", new Vector3(-0.22f, 0.64f, 1.00f), new Vector3( 14f,  35f,  68f), 1.36f),
                ("socket_bolt_m12", new Vector3(-0.16f, 0.75f, 0.50f), new Vector3(-25f, -52f,  12f), 1.35f),
                ("socket_bolt_m12", new Vector3(-0.08f, 0.60f, 1.04f), new Vector3( 72f,  18f, -22f), 1.26f),
                ("flat_washer",     new Vector3( 0.04f, 0.69f, 0.90f), new Vector3( 62f, -15f,  25f), 1.65f),
                ("hex_nut",         new Vector3( 0.26f, 0.65f, 0.88f), new Vector3( 32f,  48f, -14f), 1.36f),
            };

            for (int i = 0; i < specs.Length; i++)
            {
                var (subgroup, pos, euler, scale) = specs[i];
                CloneShaftSubgroup(hardwarePrefab, subgroup, $"floating_{subgroup}_{i}",
                    group.transform, pos, Quaternion.Euler(euler), scale, lib, uvCache);
            }
            return group;
        }

        private static GameObject BuildToolPouch(
            Transform parent,
            GameObject hardwarePrefab,
            MaterialLib lib,
            Dictionary<Mesh, Mesh> uvCache,
            Vector3 worldPos)
        {
            var pouch = new GameObject("foreground_canvas_tool_pouch");
            pouch.transform.SetParent(parent, false);
            pouch.transform.position = worldPos;
            pouch.transform.rotation = Quaternion.Euler(22f, -34f, 14f);

            var canvasMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            canvasMat.name = "pouch_cordura_canvas";
            canvasMat.SetTexture("_BaseMap", lib.PouchCanvasAlbedo);
            canvasMat.SetColor("_BaseColor", new Color(0.58f, 0.54f, 0.46f));
            canvasMat.SetTexture("_BumpMap", lib.PouchCanvasNormal);
            canvasMat.SetFloat("_BumpScale", 1.15f);
            canvasMat.SetFloat("_Metallic", 0.0f);
            canvasMat.SetFloat("_Smoothness", 0.16f);
            canvasMat.EnableKeyword("_NORMALMAP");

            var strapMat = new Material(canvasMat) { name = "pouch_webbing_strap" };
            strapMat.SetColor("_BaseColor", new Color(0.24f, 0.22f, 0.18f));
            strapMat.SetFloat("_Smoothness", 0.12f);

            // Lofted curved open-mouth pouch body (Unity-native soft-fabric substitution).
            var body = new GameObject("pouch_body");
            body.transform.SetParent(pouch.transform, false);
            body.AddComponent<MeshFilter>().sharedMesh = CreateOpenPouchMesh(0.24f, 0.13f, 0.18f, 0.014f);
            body.AddComponent<MeshRenderer>().sharedMaterial = canvasMat;

            // Open-mouth stitched rim collar (hollow oval ring — does NOT cap the pouch!).
            var rimPts = new Vector3[29];
            var rimRads = new float[29];
            for (int i = 0; i <= 28; i++)
            {
                float a = i / 28f * Mathf.PI * 2f;
                rimPts[i] = new Vector3(Mathf.Cos(a) * 0.122f, 0.084f, Mathf.Sin(a) * 0.066f);
                rimRads[i] = 0.009f;
            }
            var rim = CreateLoftedTubeObject("pouch_rim_lip", rimPts, rimRads, 10, 28, 0f, 1f);
            rim.transform.SetParent(pouch.transform, false);
            rim.GetComponent<MeshRenderer>().sharedMaterial = strapMat;

            // Dark recessed interior floor of pouch so opening reads deep.
            var liner = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            liner.name = "pouch_inner_bottom";
            liner.transform.SetParent(pouch.transform, false);
            liner.transform.localPosition = new Vector3(0f, 0.025f, 0f);
            liner.transform.localScale = new Vector3(0.21f, 0.01f, 0.105f);
            liner.GetComponent<MeshRenderer>().sharedMaterial = MakeLitMaterial("pouch_dark_interior", new Color(0.03f, 0.03f, 0.032f), 0f, 0.05f);

            for (int s = 0; s < 3; s++)
            {
                var pocket = GameObject.CreatePrimitive(PrimitiveType.Cube);
                pocket.name = "pouch_webbing_loop_" + s;
                pocket.transform.SetParent(pouch.transform, false);
                pocket.transform.localPosition = new Vector3(-0.068f + s * 0.068f, 0.060f, -0.065f);
                pocket.transform.localScale = new Vector3(0.056f, 0.032f, 0.012f);
                pocket.GetComponent<MeshRenderer>().sharedMaterial = strapMat;
            }

            // Insert Sculta-authored hard-surface tools tucked naturally into the open pouch rim.
            CloneShaftSubgroup(hardwarePrefab, "pouch_dark_multitool", "tool_multitool",
                pouch.transform, new Vector3(-0.062f, 0.072f, 0.008f), Quaternion.Euler(12f, 18f, 14f), 0.96f, lib, uvCache);
            CloneShaftSubgroup(hardwarePrefab, "pouch_steel_ratchet", "tool_ratchet",
                pouch.transform, new Vector3(-0.008f, 0.086f, -0.006f), Quaternion.Euler(16f, -8f, -6f), 1.02f, lib, uvCache);
            CloneShaftSubgroup(hardwarePrefab, "pouch_orange_driver", "tool_orange_driver",
                pouch.transform, new Vector3(0.044f, 0.082f, 0.008f), Quaternion.Euler(14f, 22f, -15f), 1.02f, lib, uvCache);
            CloneShaftSubgroup(hardwarePrefab, "pouch_metal_probe", "tool_probe",
                pouch.transform, new Vector3(0.086f, 0.076f, -0.016f), Quaternion.Euler(20f, 6f, -20f), 0.98f, lib, uvCache);

            return pouch;
        }

        private static GameObject BuildEvaArmAndGlove(Transform parent, MaterialLib lib, Vector3 gripCenter, Vector3 camPos)
        {
            // Honest Unity-native substitution: high-res woven Nomex sleeve (1024x1024 with baked
            // double-stitched brick-orange forearm stripe & wrist compression folds), muted anodized
            // dual-ring cobalt wrist lock with latch lug blocks, flattened anatomical palm (no round
            // egg sphere), trapezoidal dorsal armor cushion, flat graphite knuckle pads, and segmented
            // thick padded fingers/thumb wrapped firmly onto the steel pull handle bar.
            var evaRoot = new GameObject("foreground_eva_arm_glove");
            evaRoot.transform.SetParent(parent, false);

            var sleeveFabricMat = MakeFabricMaterial("eva_sleeve_banded_fabric", lib.EvaSleeveAlbedo, lib.FabricNormal,
                new Color(1.0f, 0.99f, 0.97f), 0.05f, 0.24f);
            var suitFabricMat = MakeFabricMaterial("eva_suit_ivory_fabric", lib.FabricAlbedo, lib.FabricNormal,
                new Color(0.86f, 0.83f, 0.77f), 0.06f, 0.22f);
            var suitShadowMat = MakeFabricMaterial("eva_suit_seam_shadow", lib.FabricAlbedo, lib.FabricNormal,
                new Color(0.46f, 0.44f, 0.40f), 0.08f, 0.24f);
            var graphiteMat = MakeFabricMaterial("eva_graphite_grip", lib.FabricAlbedo, lib.FabricNormal,
                new Color(0.20f, 0.21f, 0.22f), 0.22f, 0.26f);
            var wristBlueMat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "eva_cobalt_wrist_ring" };
            wristBlueMat.SetTexture("_BaseMap", lib.WristBlueAlbedo);
            wristBlueMat.SetColor("_BaseColor", new Color(0.14f, 0.34f, 0.64f));
            wristBlueMat.SetTexture("_BumpMap", lib.SteelNormal);
            wristBlueMat.SetFloat("_BumpScale", 0.30f);
            wristBlueMat.SetFloat("_Metallic", 0.72f);
            wristBlueMat.SetFloat("_Smoothness", 0.54f);
            wristBlueMat.EnableKeyword("_NORMALMAP");
            var wristDarkMat = MakeLitMaterial("eva_wrist_groove_dark", new Color(0.05f, 0.08f, 0.14f), 0.65f, 0.32f);

            // Left forearm emerging cleanly from lower-left foreground straight to the pull handle.
            Vector3 pWrist = gripCenter + new Vector3(0.088f, -0.056f, 0.128f);
            Vector3 pMid = gripCenter + new Vector3(0.085f, -0.158f, 0.305f);
            Vector3 pElbow = gripCenter + new Vector3(0.068f, -0.290f, 0.505f);
            Vector3 pUpper = gripCenter + new Vector3(0.052f, -0.388f, 0.655f);

            Vector3[] sleevePts = { pUpper, pElbow, pMid, pWrist + (pMid - pWrist).normalized * 0.014f };
            float[] sleeveRadii = { 0.094f, 0.081f, 0.069f, 0.057f };
            var sleeve = CreateLoftedTubeObject("eva_sleeve", sleevePts, sleeveRadii, 44, 52, wrinkleAmp: 0.0032f, wrinkleFreq: 7f, flattenY: 0.96f, uvScaleY: 1.0f);
            sleeve.transform.SetParent(evaRoot.transform, false);
            sleeve.GetComponent<MeshRenderer>().sharedMaterial = sleeveFabricMat;

            Vector3 dir = (pWrist - pElbow).normalized;

            // Dual-ring anodized cobalt wrist lock disconnect with dark inner groove & 16 lug teeth.
            var wristRing = new GameObject("eva_wrist_lock_ring");
            wristRing.transform.SetParent(evaRoot.transform, false);
            wristRing.transform.position = pWrist;
            wristRing.transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
            var ringCore = CreateLoftedTubeObject("wrist_ring_collar",
                new[] { new Vector3(0, 0, -0.018f), new Vector3(0, 0, 0.018f) },
                new[] { 0.059f, 0.059f }, 36, 6, wrinkleAmp: 0f, wrinkleFreq: 1f);
            ringCore.transform.SetParent(wristRing.transform, false);
            ringCore.GetComponent<MeshRenderer>().sharedMaterial = wristBlueMat;

            var ringGroove = CreateLoftedTubeObject("wrist_ring_groove",
                new[] { new Vector3(0, 0, -0.004f), new Vector3(0, 0, 0.004f) },
                new[] { 0.0615f, 0.0615f }, 36, 2, wrinkleAmp: 0f, wrinkleFreq: 1f);
            ringGroove.transform.SetParent(wristRing.transform, false);
            ringGroove.GetComponent<MeshRenderer>().sharedMaterial = wristDarkMat;

            for (int i = 0; i < 16; i++)
            {
                float a = i * Mathf.PI * 2f / 16f;
                var lug = GameObject.CreatePrimitive(PrimitiveType.Cube);
                lug.name = "wrist_lug_" + i;
                lug.transform.SetParent(wristRing.transform, false);
                lug.transform.localPosition = new Vector3(Mathf.Cos(a) * 0.0615f, Mathf.Sin(a) * 0.0615f, 0f);
                lug.transform.localRotation = Quaternion.Euler(0f, 0f, a * Mathf.Rad2Deg);
                lug.transform.localScale = new Vector3(0.011f, 0.012f, 0.032f);
                lug.GetComponent<MeshRenderer>().sharedMaterial = wristBlueMat;
            }
            // Small locking latch tab on outer dorsal rim.
            var latchTab = GameObject.CreatePrimitive(PrimitiveType.Cube);
            latchTab.name = "wrist_latch_tab";
            latchTab.transform.SetParent(wristRing.transform, false);
            latchTab.transform.localPosition = new Vector3(-0.048f, 0.044f, 0f);
            latchTab.transform.localRotation = Quaternion.Euler(0f, 0f, 42f);
            latchTab.transform.localScale = new Vector3(0.024f, 0.014f, 0.026f);
            latchTab.GetComponent<MeshRenderer>().sharedMaterial = wristDarkMat;

            // Flattened anatomical padded palm bridging wrist ring into knuckle line (no egg sphere!).
            Vector3 pPalmBase = pWrist + dir * 0.026f;
            Vector3 pPalmMid = Vector3.Lerp(pPalmBase, gripCenter + new Vector3(0.008f, 0.028f, 0.030f), 0.52f);
            Vector3 pKnuckles = gripCenter + new Vector3(0.008f, 0.030f, 0.028f);
            var palm = CreateLoftedTubeObject("eva_glove_palm",
                new[] { pPalmBase, pPalmMid, pKnuckles },
                new[] { 0.056f, 0.066f, 0.058f }, 32, 20, wrinkleAmp: 0.0018f, wrinkleFreq: 5f, flattenY: 0.56f);
            palm.transform.SetParent(evaRoot.transform, false);
            palm.GetComponent<MeshRenderer>().sharedMaterial = suitFabricMat;

            // Rounded anatomical padded dorsal cushion integrated smoothly into the palm back (no boxy cube!).
            var dorsalArmor = CreateLoftedTubeObject("eva_glove_dorsal_pad",
                new[] { pPalmBase + new Vector3(0.002f, 0.011f, 0.002f), pPalmMid + new Vector3(0.002f, 0.016f, 0.004f), pKnuckles + new Vector3(0.002f, 0.012f, 0.004f) },
                new[] { 0.044f, 0.056f, 0.048f }, 28, 12, wrinkleAmp: 0.0012f, wrinkleFreq: 4f, flattenY: 0.42f);
            dorsalArmor.transform.SetParent(evaRoot.transform, false);
            dorsalArmor.GetComponent<MeshRenderer>().sharedMaterial = suitShadowMat;

            // Accordion wrist flex ribs.
            for (int r = 0; r < 3; r++)
            {
                Vector3 rp = Vector3.Lerp(pWrist + dir * 0.017f, pPalmBase + dir * 0.010f, r / 2f);
                var bellows = CreateLoftedTubeObject("wrist_bellows_" + r,
                    new[] { rp - dir * 0.0045f, rp + dir * 0.0045f },
                    new[] { 0.053f, 0.053f }, 24, 4, wrinkleAmp: 0.0008f, wrinkleFreq: 4f, flattenY: 0.68f);
                bellows.transform.SetParent(evaRoot.transform, false);
                bellows.GetComponent<MeshRenderer>().sharedMaterial = r == 1 ? suitShadowMat : suitFabricMat;
            }

            // Smooth low-profile squashed leather knuckle pads nestled right onto the metacarpal ridge.
            for (int k = 0; k < 4; k++)
            {
                float t = (k - 1.5f) * 0.025f;
                var bump = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                bump.name = "glove_knuckle_guard_" + k;
                bump.transform.SetParent(evaRoot.transform, false);
                bump.transform.position = pKnuckles + new Vector3(t, 0.014f, 0.005f);
                bump.transform.rotation = Quaternion.LookRotation((pKnuckles - pPalmBase).normalized, Vector3.up) * Quaternion.Euler(10f, 0f, 0f);
                bump.transform.localScale = new Vector3(0.023f, 0.013f, 0.025f);
                bump.GetComponent<MeshRenderer>().sharedMaterial = graphiteMat;
            }

            // Four segmented thick padded fingers curling tightly over and behind the steel handle bar.
            float[] fingerOffsets = { -0.040f, -0.014f, 0.014f, 0.038f };
            float[] fingerRadii = { 0.0152f, 0.0158f, 0.0150f, 0.0136f };
            for (int f = 0; f < 4; f++)
            {
                float ox = fingerOffsets[f];
                Vector3 f0 = pKnuckles + new Vector3(ox, 0.004f, 0.004f);
                Vector3 f1 = gripCenter + new Vector3(ox, 0.029f, -0.004f);
                Vector3 f2 = gripCenter + new Vector3(ox, 0.002f, -0.028f);
                Vector3 f3 = gripCenter + new Vector3(ox, -0.023f, -0.019f);

                // Proximal + middle phalanx segments with joint seam band.
                var segA = CreateLoftedTubeObject("glove_finger_prox_" + f, new[] { f0, f1 },
                    new[] { fingerRadii[f], fingerRadii[f] * 0.96f }, 18, 10, 0.0010f, 5f);
                segA.transform.SetParent(evaRoot.transform, false);
                segA.GetComponent<MeshRenderer>().sharedMaterial = suitFabricMat;

                var jointBand = CreateLoftedTubeObject("glove_finger_joint_" + f,
                    new[] { Vector3.Lerp(f0, f1, 0.85f), Vector3.Lerp(f1, f2, 0.15f) },
                    new[] { fingerRadii[f] * 0.98f, fingerRadii[f] * 0.97f }, 16, 4, 0.0004f, 3f);
                jointBand.transform.SetParent(evaRoot.transform, false);
                jointBand.GetComponent<MeshRenderer>().sharedMaterial = suitShadowMat;

                var segB = CreateLoftedTubeObject("glove_finger_mid_" + f, new[] { f1, f2 },
                    new[] { fingerRadii[f] * 0.95f, fingerRadii[f] * 0.89f }, 18, 10, 0.0008f, 4f);
                segB.transform.SetParent(evaRoot.transform, false);
                segB.GetComponent<MeshRenderer>().sharedMaterial = suitFabricMat;

                var tip = CreateLoftedTubeObject("glove_fingertip_" + f, new[] { f2, f3 },
                    new[] { fingerRadii[f] * 0.89f, fingerRadii[f] * 0.78f }, 16, 10, 0.0005f, 4f);
                tip.transform.SetParent(evaRoot.transform, false);
                tip.GetComponent<MeshRenderer>().sharedMaterial = graphiteMat;
            }

            // Segmented thick thumb braced firmly on top-left of the handle yoke housing.
            Vector3 t0 = pPalmBase + new Vector3(-0.036f, 0.020f, -0.012f);
            Vector3 t1 = gripCenter + new Vector3(-0.068f, 0.044f, 0.024f);
            Vector3 t2 = gripCenter + new Vector3(-0.064f, 0.030f, -0.015f);
            var thumb = CreateLoftedTubeObject("glove_thumb", new[] { t0, t1 }, new[] { 0.0188f, 0.0162f }, 18, 12, 0.0012f, 5f);
            thumb.transform.SetParent(evaRoot.transform, false);
            thumb.GetComponent<MeshRenderer>().sharedMaterial = suitFabricMat;

            var thumbJoint = CreateLoftedTubeObject("glove_thumb_joint",
                new[] { Vector3.Lerp(t0, t1, 0.84f), Vector3.Lerp(t1, t2, 0.16f) },
                new[] { 0.0166f, 0.0164f }, 16, 4, 0.0004f, 3f);
            thumbJoint.transform.SetParent(evaRoot.transform, false);
            thumbJoint.GetComponent<MeshRenderer>().sharedMaterial = suitShadowMat;

            var thumbTip = CreateLoftedTubeObject("glove_thumb_tip", new[] { t1, t2 }, new[] { 0.0162f, 0.0134f }, 16, 10, 0.0005f, 4f);
            thumbTip.transform.SetParent(evaRoot.transform, false);
            thumbTip.GetComponent<MeshRenderer>().sharedMaterial = graphiteMat;

            return evaRoot;
        }

        private static void BuildBulkheadDecals(Transform parent, MaterialLib lib)
        {
            var decalRoot = new GameObject("weathered_stencil_decals").transform;
            decalRoot.SetParent(parent, false);

            // Bulkhead front armor plate face lies near Unity Z = +0.144 m (facing +Z toward camera).
            // Remember: Unity X is flipped vs Sculta X:
            //   Sculta x=+0.94 (GF-731 yellow band) -> Unity x=-0.94
            //   Sculta x=+0.66 (AVIONICS-A4 & DATA CORE BAY 02) -> Unity x=-0.66
            float zBand = 0.148f;
            float zPanel = 0.146f;

            // [!] GF-731 on upper-right ochre-yellow identity band (heavier industrial stencil stroke).
            var gfTex = CreateStencilTexture(1024, 256, (c) =>
            {
                DrawWarningTriangle(c, 1024, 256, 150, 128, 82, new Color(0.055f, 0.050f, 0.046f, 0.92f));
                DrawVectorText(c, 1024, 256, "GF-731", 275, 58, 134, 20, new Color(0.055f, 0.050f, 0.046f, 0.92f));
                WeatherStencilAlpha(c, 1024, 256, 4091, 0.34f);
            });
            CreateDecalQuad(decalRoot, "decal_gf731", new Vector3(-0.74f, 1.57f, zBand), new Vector2(0.76f, 0.19f), gfTex);

            // AVIONICS - A4 on ivory panel directly beneath yellow band (shifted cleanly clear of aux_plate_frame).
            var avTex = CreateStencilTexture(1024, 256, (c) =>
            {
                DrawVectorText(c, 1024, 256, "AVIONICS-A4", 46, 84, 88, 13, new Color(0.075f, 0.075f, 0.080f, 0.88f));
                WeatherStencilAlpha(c, 1024, 256, 7717, 0.32f);
            });
            CreateDecalQuad(decalRoot, "decal_avionics_a4", new Vector3(-0.71f, 1.35f, zPanel), new Vector2(0.62f, 0.145f), avTex);

            // DATA CORE / BAY 02 + diagonal hazard stripes to the right of the bay opening.
            var bayTex = CreateStencilTexture(512, 320, (c) =>
            {
                DrawVectorText(c, 512, 320, "DATA CORE", 36, 195, 58, 9, new Color(0.075f, 0.075f, 0.080f, 0.86f));
                DrawVectorText(c, 512, 320, "BAY 02", 36, 118, 58, 9, new Color(0.075f, 0.075f, 0.080f, 0.86f));
                // Diagonal hazard bars ////
                for (int s = 0; s < 5; s++)
                {
                    int x0 = 40 + s * 46;
                    DrawThickLine(c, 512, 320, x0, 42, x0 + 26, 88, 14, new Color(0.10f, 0.095f, 0.09f, 0.80f));
                }
                WeatherStencilAlpha(c, 512, 320, 5501, 0.30f);
            });
            CreateDecalQuad(decalRoot, "decal_datacore_bay02", new Vector3(-0.62f, 0.78f, zPanel), new Vector2(0.32f, 0.20f), bayTex);

            // Warning triangle + barcode decal on the cartridge front face (lower right).
            var coreWarnTex = CreateStencilTexture(256, 320, (c) =>
            {
                DrawWarningTriangle(c, 256, 320, 128, 215, 68, new Color(0.08f, 0.075f, 0.07f, 0.88f));
                for (int b = 0; b < 18; b++)
                {
                    int bw = (b % 3 == 0) ? 5 : 3;
                    int bx = 56 + b * 8;
                    FillRect(c, 256, 320, bx, 52, bw, 58, new Color(0.08f, 0.075f, 0.07f, 0.82f));
                }
                WeatherStencilAlpha(c, 256, 320, 9913, 0.22f);
            });
            CreateDecalQuad(decalRoot, "decal_cartridge_warning", new Vector3(-0.145f, 0.845f, 0.897f), new Vector2(0.068f, 0.082f), coreWarnTex);
        }

        // -------------------------------------------------------------------------
        // Lighting & Post-Processing
        // -------------------------------------------------------------------------

        private static void SetupLighting(
            Transform parent,
            Vector3 gripCenter,
            Vector3 coverCenter,
            Vector3 finCenter,
            Transform drone)
        {
            // Warm amber practical glow from the tall vertical bulkhead light bar (no wall hotspot).
            AddPoint(parent, "light_bulkhead_amber_bar", new Vector3(-0.26f, 1.66f, 0.42f),
                2.0f, 0.22f, new Color(1.0f, 0.62f, 0.22f), shadows: true);

            // Warm amber bay-throat ceiling LEDs recessed deeper inside throat to eliminate pale hotspot above bay.
            AddPoint(parent, "light_bay_throat_amber", new Vector3(-0.04f, 1.04f, 0.14f),
                1.8f, 0.42f, new Color(1.0f, 0.70f, 0.36f), shadows: true);

            // Balanced neutral-warm raking highlight grazing cleanly across the 52 burnished copper cooling fins.
            AddPoint(parent, "light_copper_fin_rake", finCenter + new Vector3(-0.34f, 0.12f, 0.28f),
                1.8f, 0.85f, new Color(1.0f, 0.95f, 0.88f), shadows: false);

            // Tightened upper-left corner bulkhead amber lamp (no washed-out yellow wall hotspot).
            AddPoint(parent, "light_corner_amber", new Vector3(0.80f, 1.72f, 0.28f),
                1.25f, 0.22f, new Color(1.0f, 0.56f, 0.18f), shadows: false);

            // Cartridge front amber status lamp local bounce onto yellow handle & fingers.
            AddPoint(parent, "light_cartridge_status_amber", new Vector3(0.0f, 0.968f, 0.96f),
                0.72f, 0.46f, new Color(1.0f, 0.62f, 0.24f), shadows: false);

            // Subtle deep cobalt-blue glow directly over PCB without fogging the transparent cover surface.
            AddPoint(parent, "light_cartridge_pcb_cyan", coverCenter + new Vector3(0.0f, 0.04f, 0.02f),
                0.62f, 0.18f, new Color(0.06f, 0.28f, 1.0f), shadows: false);

            // Soft low-intensity fill lifting the lower-right canvas pouch weave & tools without flattening shadows.
            AddPoint(parent, "light_pouch_fill", new Vector3(-0.46f, 1.08f, 1.12f),
                1.2f, 0.18f, new Color(0.86f, 0.88f, 0.92f), shadows: false);

            // Subtle warm foreground key so EVA glove fabric, orange band, and tool pouch read richly.
            var fgKeyGo = new GameObject("light_foreground_warm_key");
            fgKeyGo.transform.SetParent(parent, false);
            var fgKey = fgKeyGo.AddComponent<Light>();
            fgKey.type = LightType.Directional;
            fgKey.color = new Color(1.0f, 0.92f, 0.84f);
            fgKey.intensity = 0.36f;
            fgKey.shadows = LightShadows.Soft;
            fgKey.shadowStrength = 0.78f;
            fgKeyGo.transform.rotation = Quaternion.Euler(38f, -148f, 0f);

            // Cold steel-blue shaft directional rim from deep left/rear carving silhouettes.
            var rimGo = new GameObject("light_shaft_cold_rim");
            rimGo.transform.SetParent(parent, false);
            var rim = rimGo.AddComponent<Light>();
            rim.type = LightType.Directional;
            rim.color = new Color(0.46f, 0.72f, 1.0f);
            rim.intensity = 0.95f;
            rim.shadows = LightShadows.None;
            rimGo.transform.rotation = Quaternion.Euler(22f, 128f, 0f);

            // Deep vertical machinery shaft cold-blue floodlights illuminating spools, abyss rings & canyon haze.
            AddPoint(parent, "shaft_cold_flood_near", new Vector3(4.2f, 1.6f, -1.8f), 14f, 11.0f, new Color(0.58f, 0.78f, 1.0f), false);
            AddPoint(parent, "shaft_cold_flood_mid", new Vector3(6.8f, 0.8f, -4.2f), 20f, 19.0f, new Color(0.50f, 0.75f, 1.0f), false);
            AddPoint(parent, "shaft_cold_flood_canyon_hi", new Vector3(9.8f, 3.6f, -4.8f), 24f, 23.0f, new Color(0.55f, 0.80f, 1.0f), false);
            AddPoint(parent, "shaft_cold_flood_canyon_mid", new Vector3(9.8f, -1.2f, -4.8f), 26f, 30.0f, new Color(0.45f, 0.75f, 1.0f), false);
            AddPoint(parent, "shaft_cold_flood_canyon_low", new Vector3(9.8f, -6.0f, -4.8f), 28f, 32.0f, new Color(0.40f, 0.70f, 1.0f), false);
            AddPoint(parent, "shaft_cold_flood_abyss", new Vector3(12.6f, -4.2f, -7.2f), 32f, 36.0f, new Color(0.45f, 0.75f, 1.0f), false);
            AddPoint(parent, "shaft_spool_sheen_top", new Vector3(3.8f, 3.6f, -2.5f), 12f, 12.0f, new Color(0.76f, 0.88f, 1.0f), false);
            AddPoint(parent, "shaft_amber_catwalk_1", new Vector3(4.4f, -1.2f, -2.4f), 5.5f, 3.2f, new Color(1.0f, 0.54f, 0.16f), false);
            AddPoint(parent, "shaft_amber_catwalk_2", new Vector3(6.4f, -1.1f, -4.8f), 6.0f, 4.2f, new Color(1.0f, 0.52f, 0.14f), false);
            AddPoint(parent, "shaft_amber_catwalk_3", new Vector3(8.6f, -1.3f, -7.5f), 7.0f, 4.0f, new Color(1.0f, 0.54f, 0.16f), false);
        }

        private static Light AddPoint(Transform parent, string name, Vector3 pos, float range, float intensity, Color color, bool shadows)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            var l = go.AddComponent<Light>();
            l.type = LightType.Point;
            l.range = range;
            l.intensity = intensity;
            l.color = color;
            l.shadows = shadows ? LightShadows.Soft : LightShadows.None;
            return l;
        }

        private static void CreatePostVolume(GameObject root)
        {
            var volGo = new GameObject("reference04_post_volume");
            volGo.transform.SetParent(root.transform, false);
            var vol = volGo.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.priority = 20f;
            vol.weight = 1f;

            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            profile.name = "reference04_lookdev_profile";
            vol.sharedProfile = profile;

            var tm = profile.Add<Tonemapping>(true);
            tm.mode.value = TonemappingMode.ACES;

            var ca = profile.Add<ColorAdjustments>(true);
            ca.postExposure.value = -0.50f;
            ca.contrast.value = 6f;
            ca.saturation.value = 4f;

            var lgg = profile.Add<LiftGammaGain>(true);
            lgg.lift.overrideState = true;
            // Balanced cool-blue shadow floor avoiding both crushed blacks and washed-out grey veil.
            lgg.lift.value = new Vector4(0.004f, 0.008f, 0.016f, 0.002f);
            lgg.gain.overrideState = true;
            lgg.gain.value = new Vector4(0.95f, 0.95f, 0.96f, -0.01f);

            var bloom = profile.Add<Bloom>(true);
            bloom.threshold.value = 0.88f;
            bloom.intensity.value = 0.48f;
            bloom.scatter.value = 0.62f;
            bloom.highQualityFiltering.value = true;

            var vig = profile.Add<Vignette>(true);
            vig.center.value = new Vector2(0.5f, 0.48f);
            vig.intensity.value = 0.18f;
            vig.smoothness.value = 0.50f;

            var grain = profile.Add<FilmGrain>(true);
            grain.type.value = FilmGrainLookup.Thin1;
            grain.intensity.value = 0.048f;
            grain.response.value = 0.85f;
        }

        // -------------------------------------------------------------------------
        // Material-Class Pipeline (8 classes on URP/Lit + Box-Projected UVs)
        // -------------------------------------------------------------------------

        private static void ApplyMaterialClasses(
            GameObject target,
            MaterialLib lib,
            Dictionary<Mesh, Mesh> uvCache,
            bool isCartridge)
        {
            var cache = new Dictionary<string, Material>();
            foreach (var r in target.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (!r.enabled) continue;
                var filter = r.GetComponent<MeshFilter>();
                if (filter != null && filter.sharedMesh != null)
                {
                    if (!uvCache.TryGetValue(filter.sharedMesh, out Mesh uvMesh))
                    {
                        float scale = isCartridge ? 2.30f : 1.65f;
                        uvMesh = CreateBoxProjectedUvMesh(filter.sharedMesh, scale);
                        uvCache[filter.sharedMesh] = uvMesh;
                    }
                    filter.sharedMesh = uvMesh;
                }

                var mats = r.sharedMaterials;
                var next = new Material[mats.Length];
                for (int i = 0; i < mats.Length; i++)
                {
                    var src = mats[i];
                    if (src == null) continue;
                    string key = src.name.ToLowerInvariant();
                    if (cache.TryGetValue(key, out Material cached))
                    {
                        next[i] = cached;
                        continue;
                    }

                    MaterialClass cls = ClassifyMaterial(key);
                    Material m = BuildClassMaterial(cls, src, key, lib);
                    cache[key] = m;
                    next[i] = m;
                }
                r.sharedMaterials = next;
            }
        }

        private static MaterialClass ClassifyMaterial(string name)
        {
            if (name.Contains("lens") || name.Contains("trace") || name.Contains("amber_bus") ||
                name.Contains("amber_status") || name.Contains("flood") || name.Contains("cyan_strip") ||
                name.Contains("bay_throat_led") || name.Contains("side_led"))
                return MaterialClass.EmissivePractical;
            if (name.Contains("smoked_blue_cover"))
                return MaterialClass.SmokedCobaltPolycarbonate;
            if (name.Contains("copper") || name.Contains("gold"))
                return MaterialClass.BrushedCopper;
            if (name.Contains("yellow") || name.Contains("ochre") || name.Contains("orange"))
                return MaterialClass.SafetyOchrePaint;
            if (name.Contains("ivory") || name.Contains("front_plate"))
                return MaterialClass.PaintedIvoryMetal;
            if (name.Contains("bright") || name.Contains("bearing_cage") || name.Contains("roller") ||
                name.Contains("rail") || name.Contains("bolt") || name.Contains("washer") ||
                name.Contains("clamp") || name.Contains("collar") || name.Contains("spool_cable") ||
                name.Contains("flange") || name.Contains("bare_steel") || name.Contains("machined") ||
                name.Contains("plunger") || name.Contains("spring") || name.Contains("screw") ||
                name.Contains("work_deck_grate") || name.Contains("pipe_steel") || name.Contains("trim_frame"))
                return MaterialClass.MachinedBareMetal;
            if (name.Contains("rubber") || name.Contains("cable_rubber") || name.Contains("wire_"))
                return MaterialClass.WovenTechnicalFabric;
            return MaterialClass.DarkGunmetalFrame;
        }

        private static Material BuildClassMaterial(MaterialClass cls, Material src, string name, MaterialLib lib)
        {
            Color srcColor = GetColorFallback(src, Color.gray);
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "s04_" + name };

            switch (cls)
            {
                case MaterialClass.PaintedIvoryMetal:
                    m.SetTexture("_BaseMap", lib.IvoryAlbedo);
                    m.SetColor("_BaseColor", Color.Lerp(srcColor, new Color(0.80f, 0.78f, 0.73f), 0.65f));
                    m.SetTexture("_BumpMap", lib.IvoryNormal);
                    m.SetFloat("_BumpScale", 0.55f);
                    m.SetTexture("_MetallicGlossMap", lib.IvoryMetalGloss);
                    m.SetFloat("_Metallic", 0.14f);
                    m.SetFloat("_Smoothness", 0.40f);
                    m.EnableKeyword("_NORMALMAP");
                    break;

                case MaterialClass.SafetyOchrePaint:
                    m.SetTexture("_BaseMap", lib.OchreAlbedo);
                    bool isOrange = name.Contains("orange");
                    bool isShaftSafety = name.Contains("shaft_safety_yellow");
                    // Muted weathered industrial mustard-ochre; deep-shaft safety paint is further oxidized
                    // so distant rails/trusses read as aged machinery instead of neon-green game geometry.
                    m.SetColor("_BaseColor", isOrange
                        ? new Color(0.94f, 0.46f, 0.17f)
                        : isShaftSafety
                            ? new Color(0.88f, 0.64f, 0.16f)
                            : new Color(0.80f, 0.72f, 0.50f));
                    m.SetTexture("_BumpMap", lib.OchreNormal);
                    m.SetFloat("_BumpScale", 0.45f);
                    m.SetFloat("_Metallic", isShaftSafety ? 0.10f : 0.14f);
                    m.SetFloat("_Smoothness", isShaftSafety ? 0.31f : 0.38f);
                    m.EnableKeyword("_NORMALMAP");
                    break;

                case MaterialClass.BrushedCopper:
                    m.SetTexture("_BaseMap", lib.CopperAlbedo);
                    bool isGold = name.Contains("gold");
                    // Pale burnished bronze-copper base reads authentic metallic copper under warm amber bay lights.
                    m.SetColor("_BaseColor", isGold
                        ? new Color(0.96f, 0.82f, 0.46f)
                        : new Color(0.92f, 0.76f, 0.58f));
                    m.SetTexture("_BumpMap", lib.CopperNormal);
                    m.SetFloat("_BumpScale", 0.26f);
                    m.SetFloat("_Metallic", 0.96f);
                    m.SetFloat("_Smoothness", name.Contains("heat_pipe") ? 0.86f : 0.80f);
                    m.EnableKeyword("_NORMALMAP");
                    break;

                case MaterialClass.MachinedBareMetal:
                    m.SetTexture("_BaseMap", lib.SteelAlbedo);
                    bool isGrate = name.Contains("work_deck_grate");
                    bool isSpool = name.Contains("spool_");
                    Color steelTint = isGrate
                        ? new Color(0.36f, 0.39f, 0.42f)
                        : name.Contains("spool_cable")
                            ? new Color(0.58f, 0.60f, 0.62f)
                            : name.Contains("bright") || name.Contains("bare_steel")
                                ? new Color(0.76f, 0.78f, 0.80f)
                                : name.Contains("pipe_steel")
                                    ? new Color(0.46f, 0.52f, 0.58f)
                                    : new Color(0.50f, 0.53f, 0.56f);
                    m.SetColor("_BaseColor", steelTint);
                    m.SetTexture("_BumpMap", lib.SteelNormal);
                    m.SetFloat("_BumpScale", 0.35f);
                    m.SetFloat("_Metallic", isGrate ? 0.84f : (name.Contains("spool_cable") ? 0.62f : (isSpool ? 0.72f : 0.90f)));
                    m.SetFloat("_Smoothness", isGrate ? 0.56f : (name.Contains("spool_cable") ? 0.32f : (isSpool ? 0.44f : 0.62f)));
                    m.EnableKeyword("_NORMALMAP");
                    break;

                case MaterialClass.DarkGunmetalFrame:
                    bool isVentBlack = name.Contains("cavity_black") || name.Contains("liner_dark");
                    bool isServiceArmor = name.Contains("shaft_service_armor");
                    bool isShaftSteelDark = name.Contains("shaft_steel_dark");
                    m.SetTexture("_BaseMap", isServiceArmor ? lib.SteelAlbedo : lib.GunmetalAlbedo);
                    m.SetColor("_BaseColor", isVentBlack
                        ? new Color(0.055f, 0.062f, 0.068f)
                        : isServiceArmor
                            ? new Color(0.42f, 0.46f, 0.50f)
                            : isShaftSteelDark
                                ? new Color(0.30f, 0.33f, 0.36f)
                                : new Color(0.22f, 0.24f, 0.26f));
                    m.SetTexture("_BumpMap", lib.GunmetalNormal);
                    m.SetFloat("_BumpScale", 0.45f);
                    m.SetFloat("_Metallic", isVentBlack ? 0.35f : (isServiceArmor ? 0.46f : 0.72f));
                    m.SetFloat("_Smoothness", isVentBlack ? 0.22f : (isServiceArmor ? 0.50f : 0.44f));
                    m.EnableKeyword("_NORMALMAP");
                    break;

                case MaterialClass.WovenTechnicalFabric:
                    m.SetTexture("_BaseMap", lib.FabricAlbedo);
                    m.SetColor("_BaseColor", new Color(0.11f, 0.12f, 0.13f));
                    m.SetTexture("_BumpMap", lib.FabricNormal);
                    m.SetFloat("_BumpScale", 0.50f);
                    m.SetFloat("_Metallic", 0.02f);
                    m.SetFloat("_Smoothness", 0.24f);
                    m.EnableKeyword("_NORMALMAP");
                    break;

                case MaterialClass.EmissivePractical:
                    bool isCyanStrip = name.Contains("cyan_strip");
                    bool isCyan = isCyanStrip || name.Contains("cyan") || name.Contains("trace") || name.Contains("flood");
                    Color emColor = isCyanStrip
                        ? new Color(0.32f, 0.78f, 1.0f) * 2.35f
                        : isCyan
                            ? new Color(0.18f, 0.72f, 1.0f) * (name.Contains("flood") ? 2.6f : 2.0f)
                            : new Color(1.0f, 0.50f, 0.12f) * 3.15f;
                    m.SetColor("_BaseColor", isCyan ? new Color(0.30f, 0.76f, 0.98f) : new Color(1.0f, 0.52f, 0.14f));
                    m.SetColor("_EmissionColor", emColor);
                    m.SetFloat("_Smoothness", 0.85f);
                    m.EnableKeyword("_EMISSION");
                    break;

                case MaterialClass.SmokedCobaltPolycarbonate:
                    ConfigureTransparentGlass(m, new Color(0.08f, 0.34f, 0.82f, 0.42f), 0.94f,
                        new Color(0.03f, 0.18f, 0.50f));
                    break;
            }
            return m;
        }

        private static void UpgradeCartridgePcbAndCover(GameObject rack, MaterialLib lib)
        {
            foreach (var r in rack.GetComponentsInChildren<MeshRenderer>(true))
            {
                string n = r.name.ToLowerInvariant();
                if (n == "circuit_board")
                {
                    var pcbMat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "s04_hero_pcb" };
                    pcbMat.SetTexture("_BaseMap", lib.PcbAlbedo);
                    pcbMat.SetColor("_BaseColor", Color.white);
                    pcbMat.SetTexture("_EmissionMap", lib.PcbEmission);
                    pcbMat.SetColor("_EmissionColor", Color.white * 3.2f);
                    pcbMat.SetFloat("_Metallic", 0.32f);
                    pcbMat.SetFloat("_Smoothness", 0.66f);
                    pcbMat.EnableKeyword("_EMISSION");
                    r.sharedMaterial = pcbMat;

                    // Assign clean normalized planar UVs (0..1 across top face) for crisp PCB layout.
                    var f = r.GetComponent<MeshFilter>();
                    if (f != null && f.sharedMesh != null)
                        f.sharedMesh = CreateNormalizedTopUvMesh(f.sharedMesh);
                }
                else if (n == "top_cover")
                {
                    var glass = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "s04_smoked_blue_cover" };
                    // True dielectric acrylic (metallic=0, no metallic gloss map) so PCB reads clearly underneath!
                    ConfigureTransparentGlass(glass, new Color(0.015f, 0.088f, 0.44f, 0.36f), 0.96f,
                        new Color(0.002f, 0.016f, 0.095f));
                    glass.SetFloat("_Metallic", 0.0f);
                    glass.SetTexture("_BumpMap", lib.CoverScratchNormal);
                    glass.SetFloat("_BumpScale", 0.04f);
                    glass.DisableKeyword("_METALLICGLOSSMAP");
                    glass.EnableKeyword("_NORMALMAP");
                    r.sharedMaterial = glass;
                    r.shadowCastingMode = ShadowCastingMode.Off;
                    r.receiveShadows = false;
                }
            }
        }

        private static void ConfigureTransparentGlass(Material m, Color baseColor, float smoothness, Color subtleEmission)
        {
            m.SetColor("_BaseColor", baseColor);
            m.SetColor("_EmissionColor", subtleEmission);
            m.EnableKeyword("_EMISSION");
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_Blend", 0f);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
            m.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.SetFloat("_Metallic", 0.06f);
            m.SetFloat("_Smoothness", smoothness);
            m.SetFloat("_EnvironmentReflections", 1f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.SetOverrideTag("RenderType", "Transparent");
            m.renderQueue = (int)RenderQueue.Transparent + 10;
        }

        // -------------------------------------------------------------------------
        // Procedural Texture & HDR Reflection Cubemap Synthesis
        // -------------------------------------------------------------------------

        private static MaterialLib BuildMaterialLibrary()
        {
            var lib = new MaterialLib();
            lib.IvoryAlbedo = CreateWeatheredPaintAlbedo(1024, new Color(0.74f, 0.73f, 0.70f), new Color(0.32f, 0.30f, 0.28f), 1013, 0.52f);
            lib.IvoryNormal = CreateWeatheredNormal(1024, 1013, 1.8f);
            lib.IvoryMetalGloss = CreateRoughnessMap(1024, 1013, 0.20f, 0.52f);

            lib.OchreAlbedo = CreateWeatheredPaintAlbedo(1024, new Color(0.78f, 0.61f, 0.24f), new Color(0.28f, 0.22f, 0.11f), 2027, 0.46f);
            lib.OchreNormal = CreateWeatheredNormal(512, 2027, 1.5f);

            lib.CopperAlbedo = CreateBrushedMetalAlbedo(512, new Color(0.95f, 0.78f, 0.60f), new Color(0.34f, 0.22f, 0.13f), 3037);
            lib.CopperNormal = CreateBrushedNormal(512, 3037, 1.0f);

            lib.SteelAlbedo = CreateBrushedMetalAlbedo(512, new Color(0.74f, 0.76f, 0.78f), new Color(0.30f, 0.32f, 0.35f), 4049);
            lib.SteelNormal = CreateBrushedNormal(512, 4049, 1.2f);

            lib.GunmetalAlbedo = CreateBrushedMetalAlbedo(512, new Color(0.28f, 0.30f, 0.32f), new Color(0.10f, 0.11f, 0.13f), 5059);
            lib.GunmetalNormal = CreateWeatheredNormal(512, 5059, 1.4f);

            lib.FabricAlbedo = CreateWovenFabricAlbedo(512, new Color(0.84f, 0.81f, 0.75f), new Color(0.56f, 0.52f, 0.46f), 6067);
            lib.FabricNormal = CreateWovenNormal(512, 0.65f);

            lib.PouchCanvasAlbedo = CreateWovenFabricAlbedo(512, new Color(0.46f, 0.44f, 0.36f), new Color(0.22f, 0.20f, 0.16f), 7079);
            lib.PouchCanvasNormal = CreateWovenNormal(512, 1.35f);

            lib.WristBlueAlbedo = CreateBrushedMetalAlbedo(512, new Color(0.12f, 0.30f, 0.56f), new Color(0.05f, 0.13f, 0.28f), 8087);
            lib.EvaSleeveAlbedo = CreateEvaSleeveTexture(1024, 1024, 9091);

            lib.CoverScratchNormal = CreateBrushedNormal(512, 3313, 0.45f);
            lib.CoverDustGloss = CreateRoughnessMap(512, 3391, 0.86f, 0.99f);

            CreateHeroPcbTextures(1024, 1792, out lib.PcbAlbedo, out lib.PcbEmission);
            lib.EnvCubemap = CreateBayReflectionCubemap(128);
            lib.HazeAlpha = CreateHazeAlphaTexture(256, 9173);
            return lib;
        }

        private static Cubemap CreateBayReflectionCubemap(int size)
        {
            var cube = new Cubemap(size, TextureFormat.RGBAHalf, true) { name = "s04_bay_env_cubemap" };
            CubemapFace[] faces =
            {
                CubemapFace.PositiveX, CubemapFace.NegativeX,
                CubemapFace.PositiveY, CubemapFace.NegativeY,
                CubemapFace.PositiveZ, CubemapFace.NegativeZ
            };
            foreach (var face in faces)
            {
                var cols = new Color[size * size];
                for (int y = 0; y < size; y++)
                {
                    float v = (y + 0.5f) / size * 2f - 1f;
                    for (int x = 0; x < size; x++)
                    {
                        float u = (x + 0.5f) / size * 2f - 1f;
                        Vector3 d = FaceDirection(face, u, v).normalized;

                        // Deep cold-blue shaft on +X/-Z, warm amber bulkhead on -X/+Y (kept restrained so glass stays sapphire-deep).
                        float shaftMask = GlslSmoothStep(-0.1f, 0.7f, d.x * 0.75f - d.z * 0.65f);
                        float warmMask = GlslSmoothStep(-0.2f, 0.6f, -d.x * 0.65f + d.y * 0.45f);
                        Color baseCol = new Color(0.03f, 0.05f, 0.09f);
                        Color cold = new Color(0.12f, 0.34f, 0.72f) * shaftMask * 0.9f;
                        Color warm = new Color(1.0f, 0.60f, 0.26f) * warmMask * 1.0f;

                        // Crisp practical light strips tuned so smoked blue cover catches a longitudinal cool-white highlight band.
                        float topBar = Mathf.Pow(Mathf.Max(0f, Vector3.Dot(d, new Vector3(0.20f, 0.88f, -0.32f).normalized)), 110f);
                        float topStripWarm = Mathf.Pow(Mathf.Max(0f, Vector3.Dot(d, new Vector3(-0.14f, 0.90f, -0.38f).normalized)), 120f);
                        float droneLamp = Mathf.Pow(Mathf.Max(0f, Vector3.Dot(d, new Vector3(0.65f, 0.45f, -0.60f).normalized)), 90f);
                        float amberSide = Mathf.Pow(Mathf.Max(0f, Vector3.Dot(d, new Vector3(-0.82f, 0.32f, 0.42f).normalized)), 40f);

                        Color col = baseCol + cold + warm
                            + new Color(0.92f, 0.97f, 1.0f) * topBar * 13.5f
                            + new Color(1.0f, 0.72f, 0.34f) * topStripWarm * 7.0f
                            + new Color(0.85f, 0.94f, 1.0f) * droneLamp * 12.0f
                            + new Color(1.0f, 0.56f, 0.20f) * amberSide * 3.8f;
                        col.a = 1f;
                        cols[y * size + x] = col;
                    }
                }
                cube.SetPixels(cols, face);
            }
            cube.Apply(true, false);
            return cube;
        }

        private static Vector3 FaceDirection(CubemapFace face, float u, float v)
        {
            switch (face)
            {
                case CubemapFace.PositiveX: return new Vector3(1, -v, -u);
                case CubemapFace.NegativeX: return new Vector3(-1, -v, u);
                case CubemapFace.PositiveY: return new Vector3(u, 1, v);
                case CubemapFace.NegativeY: return new Vector3(u, -1, -v);
                case CubemapFace.PositiveZ: return new Vector3(u, -v, 1);
                default: return new Vector3(-u, -v, -1);
            }
        }

        private static Texture2D CreateWeatheredPaintAlbedo(int size, Color baseCol, Color grimeCol, int seed, float grimeStrength)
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
                    float fine = TileNoise(u * 64f, v * 64f, 64, 64, seed + 7);
                    // Vertical gravity oil streaking + corner edge dirt accumulation.
                    float drip = TileNoise(wu * 34f, wv * 5f, 34, 5, seed + 41);
                    float dripMask = GlslSmoothStep(0.68f, 0.90f, drip) * (0.25f + 0.45f * (1f - v));
                    float edgeDist = Mathf.Min(Mathf.Min(u, 1f - u), Mathf.Min(v, 1f - v));
                    float edgeDirt = (1f - GlslSmoothStep(0.0f, 0.10f, edgeDist)) * 0.18f;
                    float grime = (GlslSmoothStep(0.48f, 0.84f, blotch) * 0.32f + dripMask * 0.32f + edgeDirt) * grimeStrength;
                    // Realistic fine chipped paint flecks revealing dark bare steel underneath.
                    float chipNoise = TileNoise(u * 96f, v * 96f, 96, 96, seed + 83);
                    float chip = (chipNoise > 0.982f && edgeDist < 0.16f) || fine > 0.992f ? 0.52f : 0f;
                    // Sparse hairline scratches elongated along both panel axes. Contouring a stretched
                    // value-noise field gives thin broken lines instead of broad cloudy stains.
                    float hsNoise = TileNoise(u * 5f, v * 170f, 5, 170, seed + 101);
                    float vsNoise = TileNoise(u * 170f, v * 5f, 170, 5, seed + 103);
                    float hsLine = 1f - GlslSmoothStep(0.012f, 0.040f, Mathf.Abs(hsNoise - 0.58f));
                    float vsLine = 1f - GlslSmoothStep(0.012f, 0.040f, Mathf.Abs(vsNoise - 0.58f));
                    float scratchMask = GlslSmoothStep(0.58f, 0.86f, Fbm01(u, v, seed + 109));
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

        private static Texture2D CreateWeatheredNormal(int size, int seed, float strength)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true, true) { wrapMode = TextureWrapMode.Repeat, anisoLevel = 4 };
            var h = new float[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float u = x / (float)size, v = y / (float)size;
                h[y * size + x] = Fbm01(u, v, seed) * 0.45f + TileNoise(u * 48f, v * 48f, 48, 48, seed + 7) * 0.55f;
            }
            BakeNormalMap(tex, h, size, strength);
            return tex;
        }

        private static Texture2D CreateRoughnessMap(int size, int seed, float minGloss, float maxGloss)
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

        private static Texture2D CreateBrushedMetalAlbedo(int size, Color lightCol, Color darkCol, int seed)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Repeat, anisoLevel = 8 };
            var px = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                float v = y / (float)size;
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size;
                    float brush = TileNoise(u * 8f, v * 64f, 8, 64, seed);
                    float blotch = Fbm01(u, v, seed + 19);
                    Color c = Color.Lerp(darkCol, lightCol, Mathf.Clamp01(brush * 0.45f + blotch * 0.55f));
                    px[y * size + x] = c;
                }
            }
            tex.SetPixels32(px);
            tex.Apply(true, false);
            return tex;
        }

        private static Texture2D CreateBrushedNormal(int size, int seed, float strength)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true, true) { wrapMode = TextureWrapMode.Repeat };
            var h = new float[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float u = x / (float)size, v = y / (float)size;
                h[y * size + x] = TileNoise(u * 8f, v * 64f, 8, 64, seed) * 0.7f + TileNoise(u * 32f, v * 32f, 32, 32, seed + 11) * 0.3f;
            }
            BakeNormalMap(tex, h, size, strength);
            return tex;
        }

        private static Texture2D CreateWovenFabricAlbedo(int size, Color hi, Color lo, int seed)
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

        private static Texture2D CreateWovenNormal(int size, float strength)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true, true) { wrapMode = TextureWrapMode.Repeat };
            var h = new float[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float checker = ((x / 3 + y / 3) % 2 == 0) ? Mathf.Sin(x * 1.05f) : Mathf.Sin(y * 1.05f);
                h[y * size + x] = checker * 0.5f + 0.5f;
            }
            BakeNormalMap(tex, h, size, strength);
            return tex;
        }

        private static void BakeNormalMap(Texture2D tex, float[] h, int size, float strength)
        {
            var px = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                int ym = (y - 1 + size) % size;
                int yp = (y + 1) % size;
                for (int x = 0; x < size; x++)
                {
                    int xm = (x - 1 + size) % size;
                    int xp = (x + 1) % size;
                    float dx = (h[y * size + xp] - h[y * size + xm]) * strength;
                    float dy = (h[yp * size + x] - h[ym * size + x]) * strength;
                    Vector3 n = new Vector3(-dx, -dy, 1f).normalized;
                    px[y * size + x] = new Color32(
                        (byte)Mathf.RoundToInt((n.x * 0.5f + 0.5f) * 255f),
                        (byte)Mathf.RoundToInt((n.y * 0.5f + 0.5f) * 255f),
                        (byte)Mathf.RoundToInt((n.z * 0.5f + 0.5f) * 255f),
                        255);
                }
            }
            tex.SetPixels32(px);
            tex.Apply(true, false);
        }

        private static Texture2D CreateEvaSleeveTexture(int w, int h, int seed)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Repeat, anisoLevel = 8 };
            var px = new Color32[w * h];
            Color ivoryHi = new Color(0.76f, 0.73f, 0.67f);
            Color ivoryLo = new Color(0.46f, 0.43f, 0.38f);
            // Weathered brick-orange (#B8461C) matching reference EVA band.
            Color orangeHi = new Color(0.74f, 0.30f, 0.12f);
            Color orangeLo = new Color(0.44f, 0.16f, 0.06f);
            for (int y = 0; y < h; y++)
            {
                float v = y / (float)h;
                float stripe = GlslSmoothStep(0.66f, 0.680f, v) * (1f - GlslSmoothStep(0.765f, 0.785f, v));
                // Double topstitched dark seam tracks along both band edges.
                float seam = (Mathf.Abs(v - 0.672f) < 0.005f || Mathf.Abs(v - 0.686f) < 0.003f ||
                              Mathf.Abs(v - 0.760f) < 0.003f || Mathf.Abs(v - 0.774f) < 0.005f) ? 0.48f : 0f;
                // Deeper wrist-cuff crease darkening approaching v=1.0.
                float wristShade = Mathf.Lerp(1.0f, 0.78f, GlslSmoothStep(0.84f, 0.99f, v));
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)w;
                    // Coarse twill ripstop Nomex cross-weave texture.
                    float ripstop = ((x % 16 == 0) || (y % 16 == 0)) ? -0.06f : 0f;
                    float twill = Mathf.Sin((x + y) * 1.15f) * 0.045f + Mathf.Sin((x - y) * 0.9f) * 0.025f;
                    float dirt = Fbm01(u * 2.5f, v * 2.5f, seed);
                    float cuffFold = Mathf.Sin(v * 34f + Fbm01(u, v, seed + 17) * 2.8f) * (0.06f + 0.06f * GlslSmoothStep(0.70f, 0.98f, v));
                    float t = Mathf.Clamp01(0.86f - dirt * 0.48f + twill + ripstop + cuffFold);
                    Color baseCol = Color.Lerp(ivoryLo, ivoryHi, t) * wristShade;
                    Color stripeCol = Color.Lerp(orangeLo, orangeHi, t) * wristShade;
                    Color c = Color.Lerp(baseCol, stripeCol, stripe);
                    c = Color.Lerp(c, new Color(0.14f, 0.12f, 0.10f), seam);
                    px[y * w + x] = c;
                }
            }
            tex.SetPixels32(px);
            tex.Apply(true, false);
            return tex;
        }

        private static void CreateHeroPcbTextures(int w, int h, out Texture2D albedo, out Texture2D emission)
        {
            albedo = new Texture2D(w, h, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp, anisoLevel = 8 };
            emission = new Texture2D(w, h, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp, anisoLevel = 8 };
            var a = new Color32[w * h];
            var e = new Color32[w * h];
            Color32 darkBoard = new Color32(3, 10, 26, 255);
            Color32 traceCyan = new Color32(38, 152, 255, 255);
            Color32 traceDim = new Color32(14, 72, 148, 255);
            Color32 padGold = new Color32(252, 198, 72, 255);
            Color32 busAmber = new Color32(255, 166, 48, 255);
            Color32 chipDark = new Color32(8, 14, 24, 255);
            Color32 pinSilver = new Color32(165, 182, 200, 255);
            Color32 black = new Color32(0, 0, 0, 255);

            for (int i = 0; i < a.Length; i++) { a[i] = darkBoard; e[i] = black; }

            // High-density orthogonal & bundled cyan/blue micro-traces (1024x1792).
            for (int gx = 48; gx < w - 48; gx += 36)
            {
                FillRect(a, w, h, gx, 76, 3, h - 152, traceDim);
                FillRect(e, w, h, gx, 76, 2, h - 152, new Color32(16, 86, 200, 255));
                if (gx % 72 == 0)
                {
                    FillRect(a, w, h, gx + 7, 92, 2, h - 184, traceCyan);
                    FillRect(e, w, h, gx + 7, 92, 2, h - 184, new Color32(34, 146, 255, 255));
                }
            }
            for (int gy = 110; gy < h - 110; gy += 48)
            {
                FillRect(a, w, h, 46, gy, w - 92, 3, traceCyan);
                FillRect(e, w, h, 46, gy, w - 92, 2, new Color32(28, 128, 248, 255));
            }

            // Multi-size QFP IC package footprints with dense silk-screened solder pins.
            int[] cxArr = { 260, 620, 440, 280, 680, 480 };
            int[] cyArr = { 340, 480, 820, 1180, 1260, 1480 };
            int[] szArr = { 130, 108, 168, 120, 96, 112 };
            for (int i = 0; i < cxArr.Length; i++)
            {
                int sz = szArr[i], x0 = cxArr[i] - sz / 2, y0 = cyArr[i] - sz / 2;
                FillRect(a, w, h, x0, y0, sz, sz, chipDark);
                FillRect(a, w, h, x0 + 6, y0 + 6, sz - 12, 2, new Color32(34, 120, 210, 255));
                FillRect(e, w, h, x0 + 6, y0 + 6, sz - 12, 2, new Color32(20, 92, 185, 255));
                for (int p = 8; p < sz - 8; p += 10)
                {
                    FillRect(a, w, h, x0 - 9, y0 + p, 8, 4, pinSilver);
                    FillRect(a, w, h, x0 + sz + 1, y0 + p, 8, 4, pinSilver);
                    FillRect(a, w, h, x0 + p, y0 - 9, 4, 8, pinSilver);
                    FillRect(a, w, h, x0 + p, y0 + sz + 1, 4, 8, pinSilver);
                }
            }

            // Rich scattered gold micro-vias catching subtle glints beneath smoked sapphire glass.
            for (int i = 0; i < 160; i++)
            {
                int px = 64 + (int)(StableHash01("pcbx2_" + i) * (w - 128));
                int py = 120 + (int)(StableHash01("pcby2_" + i) * (h - 240));
                FillRect(a, w, h, px - 4, py - 4, 8, 8, padGold);
                FillRect(e, w, h, px - 2, py - 2, 4, 4, new Color32(165, 114, 30, 255));
            }

            // Crisp warm-gold / amber LED capacitor arrays along front, rear & right flank.
            for (int i = 0; i < 20; i++)
            {
                int cx = 76 + i * 44;
                FillRect(a, w, h, cx, 56, 22, 28, busAmber);
                FillRect(e, w, h, cx, 56, 22, 28, padGold);
                FillRect(a, w, h, cx, h - 84, 22, 28, busAmber);
                FillRect(e, w, h, cx, h - 84, 22, 28, padGold);
            }
            for (int j = 0; j < 20; j++)
            {
                int cy = 140 + j * 76;
                FillRect(a, w, h, w - 70, cy, 18, 22, busAmber);
                FillRect(e, w, h, w - 70, cy, 18, 22, padGold);
            }
            albedo.SetPixels32(a); albedo.Apply(true, false);
            emission.SetPixels32(e); emission.Apply(true, false);
        }

        // -------------------------------------------------------------------------
        // Procedural Meshes & Vector Stencil Decals
        // -------------------------------------------------------------------------

        private static Mesh CreateLoftedTube(
            string name, Vector3[] pts, float[] radii, int radialSegs, int lengthSegs,
            float wrinkleAmp, float wrinkleFreq, float flattenY = 1.0f, float uvScaleY = 3.0f)
        {
            var go = new GameObject(name);
            var mf = go.AddComponent<MeshFilter>();
            go.AddComponent<MeshRenderer>();

            int ringCount = lengthSegs + 1;
            var verts = new Vector3[ringCount * (radialSegs + 1) + 2];
            var uvs = new Vector2[verts.Length];
            var tris = new List<int>();

            Vector3 prevUp = Vector3.up;
            for (int l = 0; l < ringCount; l++)
            {
                float t = l / (float)lengthSegs;
                Vector3 p = SamplePolyline(pts, t, out Vector3 tan);
                float r = SampleFloatArray(radii, t);
                if (Mathf.Abs(Vector3.Dot(tan, prevUp)) > 0.96f)
                    prevUp = Vector3.right;
                Vector3 right = Vector3.Cross(prevUp, tan).normalized;
                Vector3 up = Vector3.Cross(tan, right).normalized;
                prevUp = up;

                for (int s = 0; s <= radialSegs; s++)
                {
                    float u = s / (float)radialSegs;
                    float ang = u * Mathf.PI * 2f;
                    float wrinkle = Mathf.Sin(t * wrinkleFreq * Mathf.PI + ang * 2.0f) * wrinkleAmp
                                  + Mathf.Cos(t * (wrinkleFreq * 1.6f) * Mathf.PI - ang * 3.0f) * (wrinkleAmp * 0.45f);
                    float rr = r + wrinkle;
                    Vector3 dir = right * Mathf.Cos(ang) + up * (Mathf.Sin(ang) * flattenY);
                    int idx = l * (radialSegs + 1) + s;
                    verts[idx] = p + dir * rr;
                    uvs[idx] = new Vector2(u * 2f, t * uvScaleY);
                }
            }

            // Cap centers.
            int startCap = ringCount * (radialSegs + 1);
            int endCap = startCap + 1;
            verts[startCap] = pts[0];
            verts[endCap] = pts[pts.Length - 1];

            for (int l = 0; l < lengthSegs; l++)
            {
                for (int s = 0; s < radialSegs; s++)
                {
                    int a = l * (radialSegs + 1) + s;
                    int b = a + 1;
                    int c = a + radialSegs + 1;
                    int d = c + 1;
                    tris.Add(a); tris.Add(c); tris.Add(b);
                    tris.Add(b); tris.Add(c); tris.Add(d);
                }
            }
            for (int s = 0; s < radialSegs; s++)
            {
                tris.Add(startCap); tris.Add(s); tris.Add(s + 1);
                int last = lengthSegs * (radialSegs + 1);
                tris.Add(endCap); tris.Add(last + s + 1); tris.Add(last + s);
            }

            var mesh = new Mesh { name = name + "_mesh" };
            mesh.vertices = verts;
            mesh.uv = uvs;
            mesh.triangles = tris.ToArray();
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            mf.sharedMesh = mesh;
            UnityEngine.Object.DestroyImmediate(go);
            return mesh;
        }

        private static GameObject CreateLoftedTubeObject(
            string name, Vector3[] pts, float[] radii, int radialSegs, int lengthSegs,
            float wrinkleAmp, float wrinkleFreq, float flattenY = 1.0f, float uvScaleY = 3.0f)
        {
            var go = new GameObject(name);
            go.AddComponent<MeshFilter>().sharedMesh =
                CreateLoftedTube(name, pts, radii, radialSegs, lengthSegs, wrinkleAmp, wrinkleFreq, flattenY, uvScaleY);
            go.AddComponent<MeshRenderer>();
            return go;
        }

        private static Mesh CreateOpenPouchMesh(float width, float depth, float height, float wall)
        {
            // Rounded open-top canvas shell.
            var mesh = new Mesh { name = "tool_pouch_mesh" };
            int segs = 28;
            int rings = 6;
            var verts = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();

            for (int r = 0; r <= rings; r++)
            {
                float t = r / (float)rings;
                float y = (t - 0.5f) * height;
                float flare = 0.88f + 0.16f * Mathf.Sin(t * Mathf.PI * 0.7f);
                for (int s = 0; s <= segs; s++)
                {
                    float a = s / (float)segs * Mathf.PI * 2f;
                    float x = Mathf.Cos(a) * width * 0.5f * flare;
                    float z = Mathf.Sin(a) * depth * 0.5f * flare;
                    verts.Add(new Vector3(x, y, z));
                    uvs.Add(new Vector2(s / (float)segs * 2f, t));
                }
            }
            // Inner lip wall so mouth reads thick.
            int innerStart = verts.Count;
            for (int r = 0; r <= 1; r++)
            {
                float y = (0.5f - r * 0.45f) * height;
                float scale = r == 0 ? 1.0f : 0.88f;
                for (int s = 0; s <= segs; s++)
                {
                    float a = s / (float)segs * Mathf.PI * 2f;
                    verts.Add(new Vector3(Mathf.Cos(a) * (width * 0.5f - wall) * scale, y, Mathf.Sin(a) * (depth * 0.5f - wall) * scale));
                    uvs.Add(new Vector2(s / (float)segs * 2f, r));
                }
            }
            for (int r = 0; r < rings; r++)
            for (int s = 0; s < segs; s++)
            {
                int a = r * (segs + 1) + s, b = a + 1, c = a + segs + 1, d = c + 1;
                tris.Add(a); tris.Add(c); tris.Add(b);
                tris.Add(b); tris.Add(c); tris.Add(d);
            }
            for (int s = 0; s < segs; s++)
            {
                int o = rings * (segs + 1) + s;
                int i = innerStart + s;
                tris.Add(o); tris.Add(i); tris.Add(o + 1);
                tris.Add(o + 1); tris.Add(i); tris.Add(i + 1);

                int i2 = innerStart + segs + 1 + s;
                tris.Add(i); tris.Add(i2); tris.Add(i + 1);
                tris.Add(i + 1); tris.Add(i2); tris.Add(i2 + 1);
            }
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Texture2D CreateHazeAlphaTexture(int size, int seed)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true, true)
            {
                name = "s04_haze_alpha",
                wrapMode = TextureWrapMode.Clamp
            };
            var px = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float u = (x + 0.5f) / size;
                float v = (y + 0.5f) / size;
                float dx = (u - 0.5f) * 1.18f;
                float dy = (v - 0.5f) * 0.86f;
                float radius = Mathf.Sqrt(dx * dx + dy * dy) * 2f;
                float radial = 1f - GlslSmoothStep(0.18f, 0.98f, radius);
                float noise = 0.66f + 0.34f * Fbm01(u * 3.0f, v * 3.0f, seed);
                float alpha = Mathf.Pow(Mathf.Clamp01(radial * noise), 1.28f);
                px[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255f));
            }
            tex.SetPixels32(px);
            tex.Apply(true, false);
            return tex;
        }

        private static void CreateAtmosphericHazeCard(
            Transform parent,
            string name,
            Vector3 pos,
            Vector2 size,
            Color color,
            Texture2D alphaTex)
        {
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            q.name = name;
            q.transform.SetParent(parent, false);
            q.transform.position = pos;
            // Perpendicular to the hero camera shaft sightline; double-sided below.
            Vector3 heroCamPos = new Vector3(-0.84f, 1.24f, 1.56f);
            Vector3 toCam = heroCamPos - pos;
            q.transform.rotation = Quaternion.LookRotation(-toCam.normalized, Vector3.up);
            q.transform.localScale = new Vector3(size.x, size.y, 1f);
            var collider = q.GetComponent<Collider>();
            if (collider != null) UnityEngine.Object.DestroyImmediate(collider);

            var mat = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { name = name + "_mat" };
            mat.SetTexture("_BaseMap", alphaTex);
            mat.SetColor("_BaseColor", color);
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 0f);
            mat.SetFloat("_Cull", 0f);
            mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)BlendMode.One);
            mat.SetFloat("_ZWrite", 0f);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.renderQueue = (int)RenderQueue.Transparent + 5;
            var r = q.GetComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
        }

        private static void CreateVolumetricCone(Transform parent, string name, float length, float radius, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;

            int segs = 24;
            var verts = new Vector3[segs + 2];
            var cols = new Color[segs + 2];
            verts[0] = Vector3.zero;
            cols[0] = color;
            for (int i = 0; i <= segs; i++)
            {
                float a = i * Mathf.PI * 2f / segs;
                verts[i + 1] = new Vector3(Mathf.Cos(a) * radius, Mathf.Sin(a) * radius, length);
                cols[i + 1] = new Color(color.r, color.g, color.b, 0f);
            }
            var tris = new int[segs * 6];
            for (int i = 0; i < segs; i++)
            {
                tris[i * 6 + 0] = 0; tris[i * 6 + 1] = i + 1; tris[i * 6 + 2] = i + 2;
                tris[i * 6 + 3] = 0; tris[i * 6 + 4] = i + 2; tris[i * 6 + 5] = i + 1;
            }
            var mesh = new Mesh { name = name + "_mesh" };
            mesh.vertices = verts;
            mesh.colors = cols;
            mesh.triangles = tris;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;

            var shader = Shader.Find("Sprites/Default");
            var mat = new Material(shader) { name = "drone_cone_additive" };
            mat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)BlendMode.One);
            mat.SetInt("_ZWrite", 0);
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;
        }

        private static Texture2D CreateStencilTexture(int w, int h, Action<Color32[]> draw)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp, anisoLevel = 8 };
            var c = new Color32[w * h];
            draw(c);
            tex.SetPixels32(c);
            tex.Apply(true, false);
            return tex;
        }

        private static void CreateDecalQuad(Transform parent, string name, Vector3 pos, Vector2 size, Texture2D tex)
        {
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            q.name = name;
            q.transform.SetParent(parent, false);
            q.transform.position = pos;
            // Unity Quad faces -Z by default; rotate 180° around Y to face +Z toward the hero camera.
            q.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            q.transform.localScale = new Vector3(size.x, size.y, 1f);

            var mat = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { name = name + "_mat" };
            mat.SetTexture("_BaseMap", tex);
            mat.SetColor("_BaseColor", Color.white);
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 0f);
            mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            mat.SetFloat("_ZWrite", 0f);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.renderQueue = (int)RenderQueue.Transparent;
            var r = q.GetComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
        }

        private static void DrawWarningTriangle(Color32[] buf, int w, int h, int cx, int cy, int rad, Color32 col)
        {
            int x0 = cx - rad, x1 = cx + rad;
            int y0 = cy - (int)(rad * 0.78f), y1 = cy + rad;
            DrawThickLine(buf, w, h, x0, y0, x1, y0, 12, col);
            DrawThickLine(buf, w, h, x0, y0, cx, y1, 12, col);
            DrawThickLine(buf, w, h, x1, y0, cx, y1, 12, col);
            FillRect(buf, w, h, cx - 7, cy - 12, 14, 54, col);
            FillRect(buf, w, h, cx - 7, cy - 34, 14, 14, col);
        }

        private static void DrawVectorText(Color32[] buf, int w, int h, string text, int x, int y, int charH, int stroke, Color32 col)
        {
            int charW = (int)(charH * 0.62f);
            int gap = (int)(charH * 0.16f);
            foreach (char ch in text)
            {
                if (ch == ' ') { x += charW / 2; continue; }
                DrawGlyph(buf, w, h, ch, x, y, charW, charH, stroke, col);
                x += charW + gap;
            }
        }

        private static void DrawGlyph(Color32[] b, int w, int h, char ch, int x, int y, int cw, int chh, int s, Color32 c)
        {
            int mx = x + cw / 2, rx = x + cw, my = y + chh / 2, ty = y + chh;
            switch (ch)
            {
                case 'A': DrawThickLine(b, w, h, x, y, mx, ty, s, c); DrawThickLine(b, w, h, rx, y, mx, ty, s, c); DrawThickLine(b, w, h, x + cw / 5, my - chh / 8, rx - cw / 5, my - chh / 8, s, c); break;
                case 'B': DrawThickLine(b, w, h, x, y, x, ty, s, c); DrawThickLine(b, w, h, x, ty, rx - s, ty, s, c); DrawThickLine(b, w, h, x, my, rx - s, my, s, c); DrawThickLine(b, w, h, x, y, rx - s, y, s, c); DrawThickLine(b, w, h, rx, y + s, rx, my - s, s, c); DrawThickLine(b, w, h, rx, my + s, rx, ty - s, s, c); break;
                case 'C': DrawThickLine(b, w, h, x, y + s, x, ty - s, s, c); DrawThickLine(b, w, h, x + s, ty, rx, ty, s, c); DrawThickLine(b, w, h, x + s, y, rx, y, s, c); break;
                case 'D': DrawThickLine(b, w, h, x, y, x, ty, s, c); DrawThickLine(b, w, h, x, ty, rx - s, ty, s, c); DrawThickLine(b, w, h, x, y, rx - s, y, s, c); DrawThickLine(b, w, h, rx, y + s, rx, ty - s, s, c); break;
                case 'E': DrawThickLine(b, w, h, x, y, x, ty, s, c); DrawThickLine(b, w, h, x, ty, rx, ty, s, c); DrawThickLine(b, w, h, x, my, rx - cw / 5, my, s, c); DrawThickLine(b, w, h, x, y, rx, y, s, c); break;
                case 'F': DrawThickLine(b, w, h, x, y, x, ty, s, c); DrawThickLine(b, w, h, x, ty, rx, ty, s, c); DrawThickLine(b, w, h, x, my, rx - cw / 5, my, s, c); break;
                case 'G': DrawThickLine(b, w, h, x, y + s, x, ty - s, s, c); DrawThickLine(b, w, h, x + s, ty, rx, ty, s, c); DrawThickLine(b, w, h, x + s, y, rx, y, s, c); DrawThickLine(b, w, h, rx, y, rx, my, s, c); DrawThickLine(b, w, h, mx, my, rx, my, s, c); break;
                case 'I': DrawThickLine(b, w, h, mx, y, mx, ty, s, c); DrawThickLine(b, w, h, x + cw / 5, ty, rx - cw / 5, ty, s, c); DrawThickLine(b, w, h, x + cw / 5, y, rx - cw / 5, y, s, c); break;
                case 'N': DrawThickLine(b, w, h, x, y, x, ty, s, c); DrawThickLine(b, w, h, rx, y, rx, ty, s, c); DrawThickLine(b, w, h, x, ty, rx, y, s, c); break;
                case 'O': DrawThickLine(b, w, h, x, y + s, x, ty - s, s, c); DrawThickLine(b, w, h, rx, y + s, rx, ty - s, s, c); DrawThickLine(b, w, h, x + s, ty, rx - s, ty, s, c); DrawThickLine(b, w, h, x + s, y, rx - s, y, s, c); break;
                case 'R': DrawThickLine(b, w, h, x, y, x, ty, s, c); DrawThickLine(b, w, h, x, ty, rx - s, ty, s, c); DrawThickLine(b, w, h, x, my, rx - s, my, s, c); DrawThickLine(b, w, h, rx, my + s, rx, ty - s, s, c); DrawThickLine(b, w, h, mx - s / 2, my, rx, y, s, c); break;
                case 'S': DrawThickLine(b, w, h, x, ty, rx, ty, s, c); DrawThickLine(b, w, h, x, my, x, ty, s, c); DrawThickLine(b, w, h, x, my, rx, my, s, c); DrawThickLine(b, w, h, rx, y, rx, my, s, c); DrawThickLine(b, w, h, x, y, rx, y, s, c); break;
                case 'T': DrawThickLine(b, w, h, x, ty, rx, ty, s, c); DrawThickLine(b, w, h, mx, y, mx, ty, s, c); break;
                case 'V': DrawThickLine(b, w, h, x, ty, mx, y, s, c); DrawThickLine(b, w, h, rx, ty, mx, y, s, c); break;
                case 'Y': DrawThickLine(b, w, h, x, ty, mx, my, s, c); DrawThickLine(b, w, h, rx, ty, mx, my, s, c); DrawThickLine(b, w, h, mx, y, mx, my, s, c); break;
                case '-': DrawThickLine(b, w, h, x + cw / 6, my, rx - cw / 6, my, s, c); break;
                case '0': DrawThickLine(b, w, h, x, y + s, x, ty - s, s, c); DrawThickLine(b, w, h, rx, y + s, rx, ty - s, s, c); DrawThickLine(b, w, h, x + s, ty, rx - s, ty, s, c); DrawThickLine(b, w, h, x + s, y, rx - s, y, s, c); break;
                case '1': DrawThickLine(b, w, h, mx, y, mx, ty, s, c); DrawThickLine(b, w, h, x + cw / 4, ty - chh / 5, mx, ty, s, c); DrawThickLine(b, w, h, x + cw / 4, y, rx - cw / 4, y, s, c); break;
                case '2': DrawThickLine(b, w, h, x, ty, rx, ty, s, c); DrawThickLine(b, w, h, rx, my, rx, ty, s, c); DrawThickLine(b, w, h, x, my, rx, my, s, c); DrawThickLine(b, w, h, x, y, x, my, s, c); DrawThickLine(b, w, h, x, y, rx, y, s, c); break;
                case '3': DrawThickLine(b, w, h, x, ty, rx, ty, s, c); DrawThickLine(b, w, h, rx, y, rx, ty, s, c); DrawThickLine(b, w, h, x + cw / 5, my, rx, my, s, c); DrawThickLine(b, w, h, x, y, rx, y, s, c); break;
                case '4': DrawThickLine(b, w, h, x, my, x, ty, s, c); DrawThickLine(b, w, h, x, my, rx, my, s, c); DrawThickLine(b, w, h, rx - cw / 5, y, rx - cw / 5, ty, s, c); break;
                case '7': DrawThickLine(b, w, h, x, ty, rx, ty, s, c); DrawThickLine(b, w, h, rx, ty, x + cw / 3, y, s, c); break;
            }
        }

        private static void WeatherStencilAlpha(Color32[] buf, int w, int h, int seed, float strength)
        {
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                int i = y * w + x;
                if (buf[i].a == 0) continue;
                float n = Fbm01(x / (float)w * 2f, y / (float)h * 2f, seed);
                float chip = TileNoise(x / 12f, y / 12f, 32, 32, seed + 51);
                float keep = 1f - GlslSmoothStep(0.55f, 0.85f, n) * strength - (chip > 0.90f ? 0.45f : 0f);
                buf[i].a = (byte)Mathf.Clamp(Mathf.RoundToInt(buf[i].a * Mathf.Clamp01(keep)), 0, 255);
            }
        }

        private static void DrawThickLine(Color32[] b, int w, int h, int x0, int y0, int x1, int y1, int thick, Color32 c)
        {
            int steps = Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0), 1);
            int half = Mathf.Max(thick / 2, 1);
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                int px = Mathf.RoundToInt(Mathf.Lerp(x0, x1, t));
                int py = Mathf.RoundToInt(Mathf.Lerp(y0, y1, t));
                FillRect(b, w, h, px - half, py - half, thick, thick, c);
            }
        }

        private static void FillRect(Color32[] b, int w, int h, int x, int y, int rw, int rh, Color32 c)
        {
            int x0 = Mathf.Clamp(x, 0, w - 1), x1 = Mathf.Clamp(x + rw, 0, w);
            int y0 = Mathf.Clamp(y, 0, h - 1), y1 = Mathf.Clamp(y + rh, 0, h);
            for (int yy = y0; yy < y1; yy++)
            for (int xx = x0; xx < x1; xx++)
                b[yy * w + xx] = c;
        }

        // -------------------------------------------------------------------------
        // Helpers (explicit GLSL SmoothStep — NEVER call Mathf.SmoothStep)
        // -------------------------------------------------------------------------

        private static float GlslSmoothStep(float edge0, float edge1, float x)
        {
            float t = Mathf.Clamp01((x - edge0) / Mathf.Max(0.00001f, edge1 - edge0));
            return t * t * (3f - 2f * t);
        }

        private static Mesh CreateBoxProjectedUvMesh(Mesh src, float scale)
        {
            var m = UnityEngine.Object.Instantiate(src);
            var v = m.vertices;
            var n = m.normals;
            var uv = new Vector2[v.Length];
            for (int i = 0; i < v.Length; i++)
            {
                Vector3 nn = i < n.Length ? n[i] : Vector3.up;
                float ax = Mathf.Abs(nn.x), ay = Mathf.Abs(nn.y), az = Mathf.Abs(nn.z);
                if (ax >= ay && ax >= az) uv[i] = new Vector2(v[i].z, v[i].y) * scale;
                else if (ay >= az) uv[i] = new Vector2(v[i].x, v[i].z) * scale;
                else uv[i] = new Vector2(v[i].x, v[i].y) * scale;
            }
            m.uv = uv;
            m.RecalculateTangents();
            return m;
        }

        private static Mesh CreateNormalizedTopUvMesh(Mesh src)
        {
            var m = UnityEngine.Object.Instantiate(src);
            var v = m.vertices;
            Bounds b = m.bounds;
            var uv = new Vector2[v.Length];
            for (int i = 0; i < v.Length; i++)
            {
                float u = Mathf.InverseLerp(b.min.x, b.max.x, v[i].x);
                float vv = Mathf.InverseLerp(b.min.z, b.max.z, v[i].z);
                uv[i] = new Vector2(u, vv);
            }
            m.uv = uv;
            m.RecalculateTangents();
            return m;
        }

        private static Material MakeLitMaterial(string name, Color col, float metallic, float smoothness)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = name };
            m.SetColor("_BaseColor", col);
            m.SetFloat("_Metallic", metallic);
            m.SetFloat("_Smoothness", smoothness);
            return m;
        }

        private static Material MakeEmissiveMaterial(string name, Color baseCol, Color emCol)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = name };
            m.SetColor("_BaseColor", baseCol);
            m.SetColor("_EmissionColor", emCol);
            m.EnableKeyword("_EMISSION");
            m.SetFloat("_Smoothness", 0.90f);
            return m;
        }

        private static Material MakeFabricMaterial(string name, Texture2D albedo, Texture2D normal, Color tint, float smoothness, float bump)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = name };
            m.SetTexture("_BaseMap", albedo);
            m.SetColor("_BaseColor", tint);
            m.SetTexture("_BumpMap", normal);
            m.SetFloat("_BumpScale", bump);
            m.SetFloat("_Metallic", 0.0f);
            m.SetFloat("_Smoothness", smoothness);
            m.EnableKeyword("_NORMALMAP");
            return m;
        }

        private static Vector3 SamplePolyline(Vector3[] pts, float t, out Vector3 tangent)
        {
            float f = Mathf.Clamp01(t) * (pts.Length - 1);
            int i0 = Mathf.Min(Mathf.FloorToInt(f), pts.Length - 2);
            float local = f - i0;
            tangent = (pts[i0 + 1] - pts[i0]).normalized;
            return Vector3.Lerp(pts[i0], pts[i0 + 1], local);
        }

        private static float SampleFloatArray(float[] arr, float t)
        {
            float f = Mathf.Clamp01(t) * (arr.Length - 1);
            int i0 = Mathf.Min(Mathf.FloorToInt(f), arr.Length - 2);
            return Mathf.Lerp(arr[i0], arr[i0 + 1], f - i0);
        }

        private static float Fbm01(float u, float v, int seed)
        {
            return Mathf.Clamp01(
                TileNoise(u * 4f, v * 4f, 4, 4, seed) * 0.48f +
                TileNoise(u * 8f, v * 8f, 8, 8, seed + 1) * 0.27f +
                TileNoise(u * 16f, v * 16f, 16, 16, seed + 2) * 0.16f +
                TileNoise(u * 32f, v * 32f, 32, 32, seed + 3) * 0.09f);
        }

        private static float TileNoise(float x, float y, int px, int py, int seed)
        {
            int x0 = Mathf.FloorToInt(x), y0 = Mathf.FloorToInt(y);
            float tx = x - x0, ty = y - y0;
            tx = tx * tx * (3f - 2f * tx);
            ty = ty * ty * (3f - 2f * ty);
            int xa = ((x0 % px) + px) % px, xb = (((x0 + 1) % px) + px) % px;
            int ya = ((y0 % py) + py) % py, yb = (((y0 + 1) % py) + py) % py;
            return Mathf.Lerp(
                Mathf.Lerp(LatticeHash(xa, ya, seed), LatticeHash(xb, ya, seed), tx),
                Mathf.Lerp(LatticeHash(xa, yb, seed), LatticeHash(xb, yb, seed), tx), ty);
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

        private static float StableHash01(string value)
        {
            unchecked
            {
                uint h = 2166136261u;
                foreach (char c in value) { h ^= c; h *= 16777619u; }
                return (h & 0xffffff) / 16777215f;
            }
        }

        private static Color GetColorFallback(Material m, Color fallback)
        {
            if (m.HasProperty("baseColorFactor")) return m.GetColor("baseColorFactor");
            if (m.HasProperty("_BaseColor")) return m.GetColor("_BaseColor");
            if (m.HasProperty("_Color")) return m.GetColor("_Color");
            return fallback;
        }

        private static Bounds ComputeHierarchyBounds(Transform tf)
        {
            if (tf == null) return new Bounds(Vector3.zero, Vector3.zero);
            bool found = false;
            Bounds b = new Bounds(tf.position, Vector3.zero);
            foreach (var r in tf.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (!found) { b = r.bounds; found = true; }
                else b.Encapsulate(r.bounds);
            }
            return b;
        }

        private static Bounds ComputeKeywordBounds(Transform tf, string keyword)
        {
            bool found = false;
            Bounds b = new Bounds(tf.position, Vector3.zero);
            foreach (var r in tf.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (!r.name.ToLowerInvariant().Contains(keyword.ToLowerInvariant())) continue;
                if (!found) { b = r.bounds; found = true; }
                else b.Encapsulate(r.bounds);
            }
            return b;
        }

        private static Transform FindExactTransform(Transform root, string exactName)
        {
            if (root.name == exactName) return root;
            for (int i = 0; i < root.childCount; i++)
            {
                var found = FindExactTransform(root.GetChild(i), exactName);
                if (found != null) return found;
            }
            return null;
        }

        private static GameObject LoadPrefab(string name)
        {
            string path = "Assets/ValidationContent/GLB/" + name + ".glb";
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
                throw new InvalidDataException("could not load imported GLB prefab: " + path);
            return prefab;
        }

        private static void LogViewport(Camera cam, string label, Vector3 worldPos)
        {
            Vector3 vp = cam.WorldToViewportPoint(worldPos);
            Debug.Log($"[Scene04] viewport {label}: ({vp.x:0.000}, {vp.y:0.000}, z={vp.z:0.000})");
        }

        private static void RenderShot(Camera cam, string outputPath)
        {
            var rt = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
            rt.Create();
            RenderTexture prevActive = RenderTexture.active;
            RenderTexture prevTarget = cam.targetTexture;
            try
            {
                cam.targetTexture = rt;
                cam.Render();
                cam.Render();
                RenderTexture.active = rt;
                var tex = new Texture2D(Width, Height, TextureFormat.RGB24, false, false);
                tex.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
                tex.Apply();
                File.WriteAllBytes(outputPath, tex.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(tex);
            }
            finally
            {
                cam.targetTexture = prevTarget;
                RenderTexture.active = prevActive;
                rt.Release();
                UnityEngine.Object.DestroyImmediate(rt);
            }
        }
    }
}
