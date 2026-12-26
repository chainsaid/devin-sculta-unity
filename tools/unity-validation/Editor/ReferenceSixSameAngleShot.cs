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
    public static class ReferenceSixSameAngleShot
    {
        private const int Width = 1600;
        private const int Height = 900;

        // Hall dimensions matching cryo_archive_bay.sculta
        private const float BayPitch = 2.44f;
        private const int BayCount = 7;
        private const float FirstBayZ = -2.06f; // rear at -3.28, front flush at +13.80
        private const float EndwallZ = 13.80f;
        private const float PodDeckY = 0.035f;
        private const float PodRowX = 2.06f;
        private const float PodPitch = 1.28f;
        private const float FirstPodZ = 1.95f;
        private const int PodsPerSide = 9;

        private const string BeamShaderAssetPath = "Assets/ValidationContent/Shaders/DeepOrbitVolumetricBeam.shader";

        public static void RenderReferenceSixSameAngle()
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

        private static float GlslSmoothStep(float edge0, float edge1, float x)
        {
            float denom = edge1 - edge0;
            if (Mathf.Abs(denom) < 1e-6f)
                return x >= edge1 ? 1f : 0f;
            float t = Mathf.Clamp01((x - edge0) / denom);
            return t * t * (3f - 2f * t);
        }

        private static void Execute()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("Reference06SameAngleRoot");

            // Compile custom URP Fresnel volumetric beam shader into disposable validation project.
            Shader beamShader = EnsureVolumetricBeamShader();

            // Deep brooding industrial atmosphere matching references/06-Cryogenic-Archive.png.
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.033f, 0.037f, 0.042f, 1.0f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.015f, 0.018f, 0.022f, 1.0f);
            RenderSettings.fogDensity = 0.035f;

            // Load Scene 06 & reused authoritative prefabs.
            var bayPrefab = LoadPrefab("cryo_archive_bay");
            var podPrefab = LoadPrefab("cryo_archive_pod");
            var endwallPrefab = LoadPrefab("cryo_archive_endwall");
            var flashlightPrefab = LoadPrefab("tactical_flashlight");
            var plugPrefab = LoadPrefab("cryo_umbilical_plugs");
            var armPrefab = LoadPrefab("eva_flashlight_arm_proxy");
            var corridorPrefab = LoadPrefab("airlock_corridor_module");
            var pressureDoorPrefab = LoadPrefab("airlock_pressure_door");
            var wayfindingPrefab = LoadPrefab("gf731_wayfinding_kit");

            // Shared procedural PBR materials (Pass 6 upgraded).
            var wetFloorMat = BuildWetFloorMaterial();
            var darkSteelMat = BuildWeatheredMetalMaterial("archive_dark_steel_pbr", new Color(0.060f, 0.064f, 0.066f), 0.72f, 0.30f, 1101, 0.38f, 0.24f);
            var midSteelMat = BuildWeatheredMetalMaterial("archive_mid_steel_pbr", new Color(0.108f, 0.115f, 0.118f), 0.76f, 0.34f, 2203, 0.34f, 0.28f);
            var curbYellowMat = BuildWeatheredPaintMaterial("archive_curb_yellow_pbr", new Color(0.46f, 0.31f, 0.06f), 0.08f, 0.36f, 3307, 0.46f, 0.22f);
            var quiltMat = BuildQuiltedCushionMaterial("hero_quilt_cushion_pbr", new Color(0.76f, 0.79f, 0.82f), 4409);
            var frostGlassHeroMat = BuildFrostedCanopyGlassMaterial(true);
            var frostGlassClosedMat = BuildFrostedCanopyGlassMaterial(false);
            var frostCrustMat = BuildFrostCrustMaterial("archive_frost_crust_pbr", false);
            var frostRimPbrMat = BuildFrostCrustMaterial("archive_frost_rim_encrusted_pbr", true);
            var icicleMat = BuildIcicleMaterial();
            var hoseMat = BuildCorrugatedHoseMaterial();
            var cableMat = BuildWetCableMaterial();
            var strapMat = BuildWeatheredPaintMaterial("hero_restraint_strap_pbr", new Color(0.62f, 0.58f, 0.52f), 0.02f, 0.14f, 4463, 0.22f, 0.10f);

            // -----------------------------------------------------------------
            // 1. ARCHIVE HALL BAYS + REAR BULKHEAD CAP
            // -----------------------------------------------------------------
            var hallRoot = new GameObject("ArchiveHall");
            hallRoot.transform.SetParent(root.transform, false);

            for (int i = 0; i < BayCount; i++)
            {
                float bz = FirstBayZ + i * BayPitch;
                var bay = UnityEngine.Object.Instantiate(bayPrefab, new Vector3(0f, 0f, bz), Quaternion.identity, hallRoot.transform);
                bay.name = "archive_bay_" + i;
                ApplyBayMaterials(bay, wetFloorMat, darkSteelMat, midSteelMat, curbYellowMat, i);
            }

            var rearCap = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rearCap.name = "archive_rear_bulkhead";
            rearCap.transform.SetParent(hallRoot.transform, false);
            rearCap.transform.position = new Vector3(0f, 2.15f, FirstBayZ - BayPitch * 0.5f - 0.1f);
            rearCap.transform.localScale = new Vector3(6.2f, 4.5f, 0.25f);
            rearCap.GetComponent<MeshRenderer>().sharedMaterial = darkSteelMat;

            // -----------------------------------------------------------------
            // 2. ENDWALL + OPEN DOOR LEAF + EXTENDED 8-BAY WARM CORRIDOR
            // -----------------------------------------------------------------
            var endwall = UnityEngine.Object.Instantiate(endwallPrefab, new Vector3(0f, 0f, EndwallZ), Quaternion.Euler(0f, 180f, 0f), hallRoot.transform);
            endwall.name = "cryo_archive_endwall";
            ApplyEndwallMaterialsAndOpenDoor(endwall, darkSteelMat, midSteelMat, 78f);

            // Reused CRYO compartment sign cleanly mounted on left pier well clear of doorway frame.
            var cryoSign = UnityEngine.Object.Instantiate(wayfindingPrefab, new Vector3(-2.35f, 2.02f, EndwallZ - 0.30f), Quaternion.Euler(0f, 180f, 0f), hallRoot.transform);
            cryoSign.name = "reused_cryo_wayfinding_sign";
            KeepOnlyNamedBranch(cryoSign.transform, "compartment_cryo");

            // Extended 8-module warm receding corridor so far handwheel doesn't block perspective depth.
            var corridorRoot = new GameObject("WarmBeyondCorridor");
            corridorRoot.transform.SetParent(root.transform, false);
            const int corridorModules = 8;
            for (int c = 0; c < corridorModules; c++)
            {
                float cz = EndwallZ + 0.72f + c * 1.20f;
                var mod = UnityEngine.Object.Instantiate(corridorPrefab, new Vector3(0f, -0.04f, cz), Quaternion.identity, corridorRoot.transform);
                mod.name = "reused_corridor_mod_" + c;
                TuneWarmCorridorMaterials(mod, false);
            }
            var backDoor = UnityEngine.Object.Instantiate(pressureDoorPrefab, new Vector3(0f, -0.04f, EndwallZ + 0.72f + corridorModules * 1.20f - 0.56f), Quaternion.identity, corridorRoot.transform);
            backDoor.name = "reused_far_pressure_door";
            TuneWarmCorridorMaterials(backDoor, true);

            // -----------------------------------------------------------------
            // 3. BILATERAL CRYO POD ROWS (CA-734 HERO OPEN + CA-735..751 CLOSED)
            // -----------------------------------------------------------------
            var podsRoot = new GameObject("CryoPodRows");
            podsRoot.transform.SetParent(root.transform, false);
            GameObject heroPod = null;

            for (int i = 0; i < PodsPerSide; i++)
            {
                float pz = FirstPodZ + i * PodPitch;
                bool isHero = (i == 0);
                string leftId = "CA-" + (734 + i);
                var leftPod = UnityEngine.Object.Instantiate(
                    podPrefab,
                    new Vector3(-PodRowX, PodDeckY, pz),
                    Quaternion.Euler(0f, 90f, 0f),
                    podsRoot.transform);
                leftPod.name = "pod_left_" + leftId + (isHero ? "_HERO_OPEN" : "_closed");
                if (isHero) heroPod = leftPod;

                ConfigurePod(
                    leftPod,
                    leftId,
                    isHero,
                    quiltMat,
                    isHero ? frostGlassHeroMat : frostGlassClosedMat,
                    frostRimPbrMat,
                    frostCrustMat,
                    i);

                string rightId = "CA-" + (743 + i);
                var rightPod = UnityEngine.Object.Instantiate(
                    podPrefab,
                    new Vector3(PodRowX, PodDeckY, pz + 0.25f),
                    Quaternion.Euler(0f, -90f, 0f),
                    podsRoot.transform);
                rightPod.name = "pod_right_" + rightId + "_closed";
                ConfigurePod(
                    rightPod,
                    rightId,
                    false,
                    quiltMat,
                    frostGlassClosedMat,
                    frostRimPbrMat,
                    frostCrustMat,
                    i + 100);
            }

            // -----------------------------------------------------------------
            // 4. HERO CA-734 THICK RIM FROST, 140 ICICLES, STRAPS, 0-CLIP UMBILICALS & HOSES
            // -----------------------------------------------------------------
            if (heroPod != null)
            {
                BuildHeroPodFrostAndIcicles(heroPod.transform, frostCrustMat, icicleMat);
                BuildHeroRestraintStraps(heroPod.transform, strapMat);
                BuildHeroPodUmbilicals(heroPod.transform, plugPrefab, cableMat);
                BuildHeroFloorCoolantHoses(root.transform, heroPod.transform, plugPrefab, hoseMat, midSteelMat);
                BuildSubtleClosedPodFrost(podsRoot.transform, frostCrustMat);
            }

            // -----------------------------------------------------------------
            // 5. WET BAREFOOT FOOTPRINT TRAIL (NORMAL-MAPPED, 18 STEPS)
            // -----------------------------------------------------------------
            var footprintsRoot = BuildBarefootFootprintTrail(root.transform);

            // -----------------------------------------------------------------
            // 6. RICH LAYERED LOW FLOOR CRYO-MIST + WARM DOORWAY HAZE
            // -----------------------------------------------------------------
            BuildCryoFloorMist(root.transform);

            // -----------------------------------------------------------------
            // 7. CAMERA + FOREGROUND GLOVED FLASHLIGHT RIG (CUSTOM VOLUMETRIC BEAM)
            // -----------------------------------------------------------------
            var camera = ValidationUtility.CreateCamera(root, "reference06 main camera");
            var camData = camera.GetComponent<UniversalAdditionalCameraData>();
            if (camData == null)
                camData = camera.gameObject.AddComponent<UniversalAdditionalCameraData>();
            camData.renderPostProcessing = true;
            camera.fieldOfView = 49f;
            camera.nearClipPlane = 0.015f;
            camera.farClipPlane = 60f;
            camera.backgroundColor = new Color(0.006f, 0.008f, 0.010f, 1.0f);

            // Same-angle framing matching references/06-Cryogenic-Archive.png
            Vector3 camPos = new Vector3(0.76f, 1.32f, -1.04f);
            Vector3 camTarget = new Vector3(-0.78f, 0.96f, 4.90f);
            camera.transform.position = camPos;
            camera.transform.LookAt(camTarget);

            var flashlightRig = BuildFlashlightRig(root.transform, camera.transform, flashlightPrefab, armPrefab, beamShader);

            // -----------------------------------------------------------------
            // 8. LOW-KEY CINEMA LIGHTING & URP POST-PROCESSING
            // -----------------------------------------------------------------
            SetupLighting(root, flashlightRig.transform, heroPod != null ? heroPod.transform : null);
            CreatePostVolume(root);

            if (heroPod != null)
                LogProjectedBounds(camera, heroPod, "CA-734 hero pod");
            LogProjectedBounds(camera, endwall, "endwall bulkhead");
            LogProjectedBounds(camera, footprintsRoot, "footprint trail");
            LogProjectedBounds(camera, flashlightRig, "flashlight hand rig");

            BakeHallReflectionProbe(root.transform);

            // -----------------------------------------------------------------
            // 9. RENDER SAME-ANGLE + 3 DIAGNOSTICS
            // -----------------------------------------------------------------
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string validationRoot = Directory.GetParent(projectRoot).FullName;
            string screenshotDir = Path.Combine(validationRoot, "screenshots");
            Directory.CreateDirectory(screenshotDir);

            camera.transform.position = camPos;
            camera.transform.LookAt(camTarget);
            camera.fieldOfView = 49f;
            RenderWide(camera, Path.Combine(screenshotDir, "reference06_same_angle.png"));

            // Diagnostic 1: Elevated overview
            flashlightRig.SetActive(false);
            RenderVariant(camera, screenshotDir, "reference06_overview_elevated",
                new Vector3(1.15f, 3.05f, -1.65f), new Vector3(-0.32f, 0.65f, 6.50f), 58f);

            // Diagnostic 2: Close-up on open CA-734 pod
            RenderVariant(camera, screenshotDir, "reference06_pod_closeup",
                new Vector3(-0.14f, 1.38f, 0.16f), new Vector3(-1.82f, 0.94f, 1.92f), 42f);

            // Diagnostic 3: Close-up on foreground gloved hand & tactical flashlight
            flashlightRig.SetActive(true);
            camera.transform.position = camPos;
            camera.transform.LookAt(camTarget);
            Vector3 rigWorld = flashlightRig.transform.position;
            RenderVariant(camera, screenshotDir, "reference06_flashlight_hand_closeup",
                rigWorld + camera.transform.right * -0.18f + camera.transform.up * 0.15f + camera.transform.forward * -0.24f,
                rigWorld + camera.transform.forward * 0.04f + camera.transform.right * 0.04f,
                42f);

            camera.transform.position = camPos;
            camera.transform.LookAt(camTarget);
            camera.fieldOfView = 49f;
            Directory.CreateDirectory("Assets/ValidationScenes");
            EditorSceneManager.SaveScene(scene, "Assets/ValidationScenes/Reference06SameAngle.unity");
            AssetDatabase.SaveAssets();

            Debug.Log("Reference06 Pass 15 renders completed under " + screenshotDir);
        }

        // =====================================================================
        // CUSTOM URP FRESNEL VOLUMETRIC BEAM SHADER
        // =====================================================================
        private static Shader EnsureVolumetricBeamShader()
        {
            string fullPath = Path.Combine(Directory.GetParent(Application.dataPath).FullName, BeamShaderAssetPath);
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));

            const string hlsl = @"Shader ""DeepOrbit/VolumetricBeam""
{
    Properties
    {
        _BeamColor (""Beam Color"", Color) = (1, 0.96, 0.88, 1)
        _Intensity (""Intensity"", Float) = 0.85
        _EdgePower (""Fresnel Edge Power"", Float) = 2.6
        _AxialPower (""Axial Falloff Power"", Float) = 1.6
        _NoiseMap (""Noise Map"", 2D) = ""white"" {}
        _NoiseStrength (""Noise Strength"", Range(0,1)) = 0.28
    }
    SubShader
    {
        Tags
        {
            ""RenderPipeline"" = ""UniversalPipeline""
            ""RenderType"" = ""Transparent""
            ""Queue"" = ""Transparent+25""
            ""IgnoreProjector"" = ""True""
        }
        Pass
        {
            Name ""VolumetricBeam""
            Blend One One
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include ""Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl""

            TEXTURE2D(_NoiseMap);
            SAMPLER(sampler_NoiseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BeamColor;
                float _Intensity;
                float _EdgePower;
                float _AxialPower;
                float4 _NoiseMap_ST;
                float _NoiseStrength;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                VertexPositionInputs posInputs = GetVertexPositionInputs(IN.positionOS.xyz);
                VertexNormalInputs normInputs = GetVertexNormalInputs(IN.normalOS);
                OUT.positionCS = posInputs.positionCS;
                OUT.positionWS = posInputs.positionWS;
                OUT.normalWS = normInputs.normalWS;
                OUT.uv = IN.uv;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float3 viewDir = normalize(GetWorldSpaceViewDir(IN.positionWS));
                float ndv = saturate(abs(dot(normalize(IN.normalWS), viewDir)));
                float edge = pow(ndv, _EdgePower);
                float axial = pow(saturate(1.0 - IN.uv.y), _AxialPower) * smoothstep(0.0, 0.055, IN.uv.y);
                float2 noiseUv = float2(IN.uv.x * 2.0, IN.uv.y * 1.4);
                float n = SAMPLE_TEXTURE2D(_NoiseMap, sampler_NoiseMap, noiseUv).r;
                float dust = lerp(1.0, 0.65 + 0.70 * n, _NoiseStrength);
                float glow = edge * axial * dust * _Intensity;
                return half4(_BeamColor.rgb * glow, 1.0);
            }
            ENDHLSL
        }
    }
    FallBack Off
}
";
            File.WriteAllText(fullPath, hlsl);
            AssetDatabase.ImportAsset(BeamShaderAssetPath, ImportAssetOptions.ForceSynchronousImport);
            var shader = AssetDatabase.LoadAssetAtPath<Shader>(BeamShaderAssetPath);
            if (shader == null || !shader.isSupported)
                Debug.LogWarning("Reference06 custom beam shader missing/unsupported, falling back to URP/Unlit.");
            else
                Debug.Log("Reference06 custom shader compiled cleanly: " + shader.name);
            return shader;
        }

        // =====================================================================
        // BAY / ENDWALL / CORRIDOR
        // =====================================================================
        private static void ApplyBayMaterials(GameObject bay, Material wetFloor, Material darkSteel, Material midSteel, Material curbYellow, int bayIndex)
        {
            var boxUvCache = new Dictionary<Mesh, Mesh>();
            foreach (var r in bay.GetComponentsInChildren<MeshRenderer>(true))
            {
                string n = r.name.ToLowerInvariant();
                if (n.Contains("walkway_slab"))
                {
                    AssignBoxUvMesh(r, 0.72f, boxUvCache);
                    r.sharedMaterial = wetFloor;
                }
                else if (n.Contains("hazard_stripe"))
                {
                    AssignBoxUvMesh(r, 1.2f, boxUvCache);
                    r.sharedMaterial = curbYellow;
                }
                else if (n.Contains("drain_") || n.Contains("trench_grate") || n.Contains("arch_rib") || n.Contains("haunch_beam") || n.Contains("pipe_flange") || n.Contains("pipe_hanger") || n.Contains("overhead_big_pipe") || n.Contains("wall_feeder") || n.Contains("med_clamp"))
                {
                    AssignBoxUvMesh(r, 0.55f, boxUvCache);
                    r.sharedMaterial = midSteel;
                }
                else if (n.Contains("ceiling_lamp_lens"))
                {
                    // Kill the bright dual cyan "subway station" strip lamps!
                    // Keep ONLY bay 1 & bay 3 LEFT side faintly lit cool-white; rest dead dark grilles.
                    bool onLeft = r.bounds.center.x < 0f;
                    bool keepDimlyLit = onLeft && (bayIndex == 1 || bayIndex == 3);
                    var m = new Material(r.sharedMaterial);
                    if (keepDimlyLit)
                    {
                        SetBaseColor(m, new Color(0.55f, 0.68f, 0.76f, 1f));
                        SetEmissive(m, new Color(0.42f, 0.54f, 0.64f) * (bayIndex == 1 ? 0.52f : 0.36f));
                    }
                    else
                    {
                        SetBaseColor(m, new Color(0.06f, 0.07f, 0.08f, 1f));
                        SetEmissive(m, new Color(0.02f, 0.025f, 0.03f));
                    }
                    r.sharedMaterial = m;
                }
                else if (!n.Contains("copper"))
                {
                    AssignBoxUvMesh(r, 0.48f, boxUvCache);
                    r.sharedMaterial = darkSteel;
                }
            }
        }

        private static void ApplyEndwallMaterialsAndOpenDoor(GameObject endwall, Material darkSteel, Material midSteel, float openDeg)
        {
            var boxUvCache = new Dictionary<Mesh, Mesh>();
            Transform doorLeafParent = FindRecursive(endwall.transform, "door_leaf");

            foreach (var r in endwall.GetComponentsInChildren<MeshRenderer>(true))
            {
                string n = r.name.ToLowerInvariant();
                if (n.Contains("door_leaf_hazard"))
                {
                    AssignBoxUvMesh(r, 1.5f, boxUvCache);
                    r.sharedMaterial = BuildHazardStripeMaterial();
                }
                else if (n.Contains("lintel_warm_lens"))
                {
                    var m = CloneAndScaleEmissive(r.sharedMaterial, 2.0f);
                    if (m != null) r.sharedMaterial = m;
                }
                else if (n.Contains("green_beacon_lens"))
                {
                    // Shrink beacon lens slightly into a crisp, refined industrial indicator.
                    r.transform.localScale = Vector3.Scale(r.transform.localScale, new Vector3(0.68f, 0.68f, 0.85f));
                    var m = new Material(r.sharedMaterial);
                    SetBaseColor(m, new Color(0.18f, 0.88f, 0.52f, 1f));
                    SetEmissive(m, new Color(0.12f, 0.90f, 0.48f) * 1.45f);
                    r.sharedMaterial = m;
                }
                else if (n.Contains("pressure_frame") || n.Contains("door_sill") || n.Contains("door_leaf") || n.Contains("pier_rib") || n.Contains("header_pipe") || n.Contains("riser_pipe"))
                {
                    AssignBoxUvMesh(r, 0.55f, boxUvCache);
                    r.sharedMaterial = midSteel;
                }
                else if (!n.Contains("door_leaf_pull") && !n.Contains("rivet") && !n.Contains("hinge"))
                {
                    AssignBoxUvMesh(r, 0.42f, boxUvCache);
                    r.sharedMaterial = darkSteel;
                }
            }

            if (doorLeafParent != null)
            {
                for (int i = 0; i < doorLeafParent.childCount; i++)
                {
                    var child = doorLeafParent.GetChild(i);
                    child.localRotation = Quaternion.Euler(0f, openDeg, 0f) * child.localRotation;
                }
            }
        }

        private static void TuneWarmCorridorMaterials(GameObject corridor, bool isBackDoor)
        {
            foreach (var r in corridor.GetComponentsInChildren<MeshRenderer>(true))
            {
                // Hide distracting far handwheel silhouette on back door so corridor fades mysteriously into orange depth.
                if (isBackDoor && r.name.ToLowerInvariant().Contains("wheel"))
                {
                    r.enabled = false;
                    continue;
                }
                var mats = r.sharedMaterials;
                if (mats == null) continue;
                var updated = new Material[mats.Length];
                for (int i = 0; i < mats.Length; i++)
                {
                    if (mats[i] == null) continue;
                    string mn = mats[i].name.ToLowerInvariant();
                    var mc = new Material(mats[i]);
                    if (mn.Contains("warm") || mn.Contains("lamp") || mn.Contains("amber"))
                    {
                        ScaleEmissive(mc, isBackDoor ? 0.25f : 1.55f);
                    }
                    else if (HasBaseColor(mc))
                    {
                        Color c = GetBaseColor(mc);
                        float mult = isBackDoor ? 0.14f : 0.46f;
                        SetBaseColor(mc, new Color(c.r * mult, c.g * mult * 0.80f, c.b * mult * 0.56f, c.a));
                    }
                    updated[i] = mc;
                }
                r.sharedMaterials = updated;
            }
        }

        // =====================================================================
        // POD CONFIGURATION, CANOPY ARTICULATION & FLUSH STENCIL DECALS
        // =====================================================================
        private static void ConfigurePod(
            GameObject pod,
            string podId,
            bool isOpenHero,
            Material quiltMat,
            Material glassMat,
            Material frostRimPbrMat,
            Material frostMat,
            int seedOffset)
        {
            var boxUvCache = new Dictionary<Mesh, Mesh>();
            float wearTone = Mathf.Lerp(0.84f, 1.02f, StableHash01(podId));
            var ivoryPodMat = BuildWeatheredPaintMaterial(
                "pod_ivory_" + podId,
                new Color(0.60f * wearTone, 0.56f * wearTone, 0.49f * wearTone),
                0.14f,
                isOpenHero ? 0.32f : 0.28f,
                5000 + seedOffset * 17,
                isOpenHero ? 0.34f : 0.30f,
                isOpenHero ? 0.26f : 0.22f);

            var rimSteelMat = BuildWeatheredMetalMaterial(
                "pod_rim_" + podId,
                new Color(0.22f * wearTone, 0.23f * wearTone, 0.23f * wearTone),
                0.68f,
                0.36f,
                6000 + seedOffset * 13,
                0.36f,
                0.24f);

            Material decalYellowMat = BuildPodIdPlateMaterial(podId, isOpenHero);
            Material screenMat = BuildDiagnosticScreenMaterial(podId, isOpenHero);

            // Articulate hero open canopy around its hinge-local X axis!
            Transform canopyGroup = FindRecursive(pod.transform, "canopy");
            if (isOpenHero && canopyGroup != null)
            {
                const float openAngleDeg = -74f;
                for (int i = 0; i < canopyGroup.childCount; i++)
                {
                    var node = canopyGroup.GetChild(i);
                    node.localRotation = Quaternion.Euler(openAngleDeg, 0f, 0f) * node.localRotation;
                }
            }

            if (isOpenHero)
            {
                Transform strutsGroup = FindRecursive(pod.transform, "canopy_struts");
                if (strutsGroup != null)
                {
                    for (int i = 0; i < strutsGroup.childCount; i++)
                    {
                        var st = strutsGroup.GetChild(i);
                        float sx = st.name.Contains("left") ? 0.42f : -0.42f;
                        Vector3 pBase = new Vector3(sx, 1.38f, -0.05f);
                        Vector3 pTop = new Vector3(sx, 1.88f, 0.36f);
                        st.localPosition = (pBase + pTop) * 0.5f;
                        st.localRotation = Quaternion.FromToRotation(Vector3.forward, (pTop - pBase).normalized);
                        st.localScale = new Vector3(1.15f, 1.15f, (pTop - pBase).magnitude / 0.48f);
                    }
                }
            }

            // Deterministic subtle dead/dimmed crown LED variation along far pods.
            float crownHash = StableHash01("crown_" + podId);
            bool crownDimOrOut = !isOpenHero && (podId == "CA-739" || podId == "CA-747");

            foreach (var r in pod.GetComponentsInChildren<MeshRenderer>(true))
            {
                string n = r.name.ToLowerInvariant();
                if (n.Contains("canopy_dome_glass"))
                {
                    var mf = r.GetComponent<MeshFilter>();
                    if (mf != null && mf.sharedMesh != null)
                        mf.sharedMesh = CreatePlanarUvMeshForCanopy(mf.sharedMesh);
                    r.sharedMaterials = r.sharedMaterials.Length > 1
                        ? new[] { glassMat, frostMat }
                        : new[] { glassMat };
                    r.shadowCastingMode = ShadowCastingMode.Off;
                    r.receiveShadows = false;
                }
                else if (isOpenHero && (n.Contains("tray_gasket") || n.Contains("rim_flange")))
                {
                    // Replace dark black rubber rim with continuous frost-encrusted PBR material!
                    AssignBoxUvMesh(r, 1.8f, boxUvCache);
                    r.sharedMaterial = frostRimPbrMat;
                }
                else if (n.Contains("cushion_back") || n.Contains("interior_bolster"))
                {
                    AssignBoxUvMesh(r, 1.15f, boxUvCache);
                    r.sharedMaterial = quiltMat;
                }
                else if (n.Contains("headrest_pillow"))
                {
                    AssignBoxUvMesh(r, 1.4f, boxUvCache);
                    r.sharedMaterial = BuildWeatheredPaintMaterial("pod_pillow_smooth_" + podId, new Color(0.68f, 0.71f, 0.74f), 0.0f, 0.16f, 4499 + seedOffset, 0.22f, 0.05f);
                }
                else if (n.Contains("pod_id_plate"))
                {
                    r.sharedMaterial = BuildWeatheredPaintMaterial("pod_id_base_" + podId, new Color(0.55f, 0.36f, 0.08f), 0.08f, 0.34f, 7100 + seedOffset, 0.42f, 0.26f);
                }
                else if (n.Contains("pod_display_screen"))
                {
                    r.sharedMaterial = screenMat;
                }
                else if (n.Contains("crown_beacon_lens") || n.Contains("crown_side_led"))
                {
                    var m = new Material(r.sharedMaterial);
                    if (crownDimOrOut)
                    {
                        SetBaseColor(m, new Color(0.10f, 0.14f, 0.18f, 1f));
                        SetEmissive(m, new Color(0.04f, 0.08f, 0.12f));
                    }
                    else
                    {
                        float strength = isOpenHero ? 1.25f : Mathf.Lerp(0.85f, 1.30f, crownHash);
                        SetBaseColor(m, new Color(0.62f, 0.86f, 1.0f, 1f));
                        SetEmissive(m, new Color(0.55f, 0.84f, 1.0f) * strength);
                    }
                    r.sharedMaterial = m;
                }
                else if (n.Contains("foot_status_led"))
                {
                    var m = CloneAndScaleEmissive(r.sharedMaterial, isOpenHero ? 1.45f : 0.90f);
                    if (m != null) r.sharedMaterial = m;
                }
                else if (n.Contains("foot_amber_pip"))
                {
                    var m = CloneAndScaleEmissive(r.sharedMaterial, isOpenHero ? 2.6f : 1.5f);
                    if (m != null) r.sharedMaterial = m;
                }
                else if (n.Contains("shell") || n.Contains("cheek") || n.Contains("base_skirt") || n.Contains("bumper") || n.Contains("crown_hood") || n.Contains("crown_rear_cowling") || n.Contains("rear_bulkhead"))
                {
                    AssignBoxUvMesh(r, 0.85f, boxUvCache);
                    r.sharedMaterial = ivoryPodMat;
                }
                else if (n.Contains("rim_flange") || n.Contains("coolant_manifold") || n.Contains("canopy_rail") || n.Contains("hoop") || n.Contains("crown_cap") || n.Contains("hinge_bracket"))
                {
                    AssignBoxUvMesh(r, 1.1f, boxUvCache);
                    r.sharedMaterial = rimSteelMat;
                }
            }

            // Camera-facing flush slanted ID band stencil decal matching new sloped flank_id_plates!
            Transform flankAnchor = null;
            float bestZ = float.PositiveInfinity;
            foreach (var r in pod.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (!r.name.ToLowerInvariant().Contains("pod_id_plate")) continue;
                if (r.bounds.center.z < bestZ) { bestZ = r.bounds.center.z; flankAnchor = r.transform; }
            }
            if (flankAnchor != null)
            {
                Bounds pb = flankAnchor.GetComponent<MeshRenderer>().bounds;
                var decal = GameObject.CreatePrimitive(PrimitiveType.Quad);
                decal.name = "pod_id_decal_" + podId;
                decal.transform.SetParent(pod.transform.parent, true);
                // Nudge slightly right/flush inside the trapezoid flank panel so stencil reads crisply.
                decal.transform.position = new Vector3(pb.center.x, pb.center.y, pb.min.z - 0.0025f);
                decal.transform.rotation = Quaternion.identity;
                decal.transform.localScale = new Vector3(pb.size.x * 0.98f, pb.size.y * 0.98f, 1f);
                decal.GetComponent<MeshRenderer>().sharedMaterial = decalYellowMat;
                decal.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
                UnityEngine.Object.DestroyImmediate(decal.GetComponent<Collider>());
            }

            Transform dispAnchor = null;
            float bestDispZ = float.PositiveInfinity;
            foreach (var r in pod.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (!r.name.ToLowerInvariant().Contains("pod_display_screen")) continue;
                if (r.bounds.center.z < bestDispZ) { bestDispZ = r.bounds.center.z; dispAnchor = r.transform; }
            }
            if (dispAnchor != null)
            {
                Bounds db = dispAnchor.GetComponent<MeshRenderer>().bounds;
                var dispQuad = GameObject.CreatePrimitive(PrimitiveType.Quad);
                dispQuad.name = "pod_screen_decal_" + podId;
                dispQuad.transform.SetParent(pod.transform.parent, true);
                dispQuad.transform.position = new Vector3(db.center.x, db.center.y, db.min.z - 0.003f);
                dispQuad.transform.rotation = Quaternion.identity;
                dispQuad.transform.localScale = new Vector3(0.178f, 0.238f, 1f);
                dispQuad.GetComponent<MeshRenderer>().sharedMaterial = screenMat;
                dispQuad.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
                UnityEngine.Object.DestroyImmediate(dispQuad.GetComponent<Collider>());
            }
        }

        // =====================================================================
        // CONTINUOUS RIM FROST (460 CLUSTERS) + 140 HANGING ICICLES
        // =====================================================================
        private static void BuildHeroPodFrostAndIcicles(Transform heroPod, Material frostMat, Material icicleMat)
        {
            var frostGroup = new GameObject("HeroFrostAndIcicles");
            frostGroup.transform.SetParent(heroPod.parent, false);
            var rng = new System.Random(7341);
            Mesh crystalMesh = CreateIrregularCrystalMesh(7343);
            Mesh icicleMesh = CreateTaperedIcicleMesh();

            // 1. Dense continuous hoarfrost crust spanning BOTH tray_gasket and cradle_rim_flange!
            var gasket = FindRendererByName(heroPod, "tray_gasket");
            if (gasket != null)
            {
                var pts = SampleMeshSurfacePointsAreaWeighted(gasket, 280, rng);
                foreach (var p in pts)
                    SpawnFrostCluster(frostGroup.transform, crystalMesh, frostMat, p, rng, 0.007f, 0.018f);
            }
            var rimFlange = FindRendererByName(heroPod, "rim_flange");
            if (rimFlange != null)
            {
                var pts = SampleMeshSurfacePointsAreaWeighted(rimFlange, 180, rng);
                foreach (var p in pts)
                    SpawnFrostCluster(frostGroup.transform, crystalMesh, frostMat, p, rng, 0.005f, 0.014f);
            }

            // 2. 140 sharp translucent icicles + 190 rim crystals hanging from the raised canopy edge!
            string[] rimNames = { "canopy_foot_hoop", "canopy_rail_left", "canopy_rail_right" };
            int[] icicleCounts = { 62, 39, 39 };
            int[] crystalCounts = { 80, 55, 55 };
            for (int rIdx = 0; rIdx < rimNames.Length; rIdx++)
            {
                var rr = FindRendererByName(heroPod, rimNames[rIdx]);
                if (rr == null) continue;
                var pts = SampleMeshSurfacePointsAreaWeighted(rr, icicleCounts[rIdx], rng);
                foreach (var p in pts)
                {
                    var ic = new GameObject("canopy_icicle");
                    ic.transform.SetParent(frostGroup.transform, false);
                    ic.transform.position = p + Vector3.up * 0.004f;
                    ic.transform.rotation = Quaternion.Euler((float)(rng.NextDouble() - 0.5) * 5f, (float)rng.NextDouble() * 360f, (float)(rng.NextDouble() - 0.5) * 5f);
                    float maxLen = (rIdx == 0) ? 0.155f : 0.095f;
                    float len = Mathf.Lerp(0.022f, maxLen, Mathf.Pow((float)rng.NextDouble(), 0.78f));
                    float rad = 0.0032f + (float)rng.NextDouble() * 0.0055f;
                    ic.transform.localScale = new Vector3(rad, len, rad);
                    ic.AddComponent<MeshFilter>().sharedMesh = icicleMesh;
                    var mr = ic.AddComponent<MeshRenderer>();
                    mr.sharedMaterial = icicleMat;
                    mr.shadowCastingMode = ShadowCastingMode.Off;
                }

                var rimCrystals = SampleMeshSurfacePointsAreaWeighted(rr, crystalCounts[rIdx], rng);
                foreach (var p in rimCrystals)
                    SpawnFrostCluster(frostGroup.transform, crystalMesh, frostMat, p, rng, 0.006f, 0.015f);
            }
        }

        private static void SpawnFrostCluster(Transform parent, Mesh crystalMesh, Material mat, Vector3 p, System.Random rng, float minS, float maxS)
        {
            var c = new GameObject("rim_frost_crystal");
            c.transform.SetParent(parent, false);
            c.transform.position = p + new Vector3((float)(rng.NextDouble() - 0.5) * 0.012f, (float)(rng.NextDouble() - 0.5) * 0.010f, (float)(rng.NextDouble() - 0.5) * 0.012f);
            c.transform.rotation = Quaternion.Euler((float)rng.NextDouble() * 180f, (float)rng.NextDouble() * 180f, (float)rng.NextDouble() * 180f);
            float s = Mathf.Lerp(minS, maxS, (float)rng.NextDouble());
            c.transform.localScale = new Vector3(s * (0.95f + (float)rng.NextDouble() * 0.75f), s * 0.68f, s * (0.95f + (float)rng.NextDouble() * 0.75f));
            c.AddComponent<MeshFilter>().sharedMesh = crystalMesh;
            var mr = c.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
        }

        private static List<Vector3> SampleMeshSurfacePointsAreaWeighted(MeshRenderer r, int targetCount, System.Random rng)
        {
            var result = new List<Vector3>(targetCount);
            var mf = r.GetComponent<MeshFilter>();
            if (mf == null || mf.sharedMesh == null) return result;
            Mesh mesh = mf.sharedMesh;
            Vector3[] verts = mesh.vertices;
            int[] tris = mesh.triangles;
            int triCount = tris.Length / 3;
            if (verts.Length == 0 || triCount == 0) return result;

            Transform t = r.transform;
            var worldVerts = new Vector3[verts.Length];
            for (int i = 0; i < verts.Length; i++)
                worldVerts[i] = t.TransformPoint(verts[i]);

            var cdf = new float[triCount];
            float totalArea = 0f;
            for (int i = 0; i < triCount; i++)
            {
                Vector3 a = worldVerts[tris[i * 3]];
                Vector3 b = worldVerts[tris[i * 3 + 1]];
                Vector3 c = worldVerts[tris[i * 3 + 2]];
                totalArea += 0.5f * Vector3.Cross(b - a, c - a).magnitude;
                cdf[i] = totalArea;
            }
            if (totalArea <= 1e-8f) return result;

            for (int s = 0; s < targetCount; s++)
            {
                float pick = (float)rng.NextDouble() * totalArea;
                int lo = 0, hi = triCount - 1;
                while (lo < hi)
                {
                    int mid = (lo + hi) >> 1;
                    if (cdf[mid] < pick) lo = mid + 1;
                    else hi = mid;
                }
                Vector3 a = worldVerts[tris[lo * 3]];
                Vector3 b = worldVerts[tris[lo * 3 + 1]];
                Vector3 c = worldVerts[tris[lo * 3 + 2]];
                float u = Mathf.Sqrt((float)rng.NextDouble());
                float r2 = (float)rng.NextDouble();
                result.Add(a * (1f - u) + b * (u * (1f - r2)) + c * (u * r2));
            }
            return result;
        }

        private static void BuildSubtleClosedPodFrost(Transform podsRoot, Material frostMat)
        {
            var frostGroup = new GameObject("ClosedPodRimFrost");
            frostGroup.transform.SetParent(podsRoot, false);
            var rng = new System.Random(7355);
            Mesh crystalMesh = CreateIrregularCrystalMesh(7359);
            for (int i = 1; i <= 3; i++)
            {
                string id = "CA-" + (734 + i);
                var pod = podsRoot.Find("pod_left_" + id + "_closed");
                if (pod == null) continue;
                var gasket = FindRendererByName(pod, "tray_gasket");
                if (gasket == null) continue;
                var pts = SampleMeshSurfacePointsAreaWeighted(gasket, 48, rng);
                foreach (var p in pts)
                    SpawnFrostCluster(frostGroup.transform, crystalMesh, frostMat, p, rng, 0.006f, 0.011f);
            }
        }

        // Single subtle worn pale canvas webbing restraint strap draped cleanly along right backrest.
        private static void BuildHeroRestraintStraps(Transform heroPod, Material strapMat)
        {
            var cushion = FindRendererByName(heroPod, "cushion_back");
            if (cushion == null) return;
            var group = new GameObject("HeroRestraintStraps");
            group.transform.SetParent(heroPod.parent, false);
            Vector3 frontNormal = new Vector3(0.829f, 0.559f, 0f).normalized;

            float[] zOffsets = { 0.14f };
            for (int s = 0; s < zOffsets.Length; s++)
            {
                float zOff = zOffsets[s];
                var pts = new Vector3[6];
                for (int i = 0; i < 6; i++)
                {
                    float yFrac = Mathf.Lerp(0.18f, 0.80f, i / 5f);
                    pts[i] = FindFrontmostCushionPoint(cushion, zOff, yFrac) + frontNormal * 0.036f;
                }
                CreateFlatStrapAlongPoints(group.transform, "restraint_strap_" + s, pts, 0.034f, frontNormal, strapMat);
            }
        }

        // Zero-clip frosted gunmetal umbilical hoses & dual 19-pin plugs (wide U-curve, zero crossing!).
        private static void BuildHeroPodUmbilicals(Transform heroPod, GameObject plugPrefab, Material cableMat)
        {
            var group = new GameObject("HeroUmbilicalCablesAndPlugs");
            group.transform.SetParent(heroPod.parent, false);

            var cushion = FindRendererByName(heroPod, "cushion_back");
            if (cushion == null) return;

            Vector3 frontNormal = new Vector3(0.829f, 0.559f, 0f).normalized;

            // Center-left primary plug fed by wide graceful U-curve; lower-right secondary plug kept clear of bolster!
            Vector3 p1Surf = FindFrontmostCushionPoint(cushion, -0.10f, 0.28f);
            Vector3 p2Surf = FindFrontmostCushionPoint(cushion,  0.03f, 0.20f);
            Vector3 port1 = FindFrontmostCushionPoint(cushion, -0.17f, 0.64f);
            Vector3 port2 = FindFrontmostCushionPoint(cushion,  0.11f, 0.42f);

            Vector3 p1World = p1Surf + frontNormal * 0.058f;
            Vector3 p2World = p2Surf + frontNormal * 0.058f;

            var plugs = UnityEngine.Object.Instantiate(plugPrefab, Vector3.zero, Quaternion.identity, group.transform);
            plugs.name = "hero_umbilical_plugs_instance";
            foreach (var r in plugs.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (r.name.ToLowerInvariant().Contains("coupler"))
                    r.enabled = false;
            }
            var plug1 = FindRecursive(plugs.transform, "plug_primary");
            var plug2 = FindRecursive(plugs.transform, "plug_secondary");
            if (plug1 != null)
            {
                plug1.position = p1World;
                plug1.rotation = Quaternion.Euler(22f, 52f, 36f);
                plug1.localScale = Vector3.one * 1.56f;
            }
            if (plug2 != null)
            {
                plug2.position = p2World;
                plug2.rotation = Quaternion.Euler(24f, 108f, 34f);
                plug2.localScale = Vector3.one * 1.48f;
            }

            // Wide graceful U-curve resting cleanly above the quilted cushion toward center-left 19-pin plug.
            CreateTubeAlongPoints(group.transform, "umbilical_cable_1", new[]
            {
                port1 + frontNormal * 0.024f,
                FindFrontmostCushionPoint(cushion, -0.18f, 0.45f) + frontNormal * 0.052f,
                FindFrontmostCushionPoint(cushion, -0.15f, 0.24f) + frontNormal * 0.056f,
                FindFrontmostCushionPoint(cushion, -0.02f, 0.19f) + frontNormal * 0.058f,
                p1World + new Vector3(0.01f, 0.020f, -0.022f)
            }, 0.0135f, cableMat, false);

            // Short neat lead tucked along right inner cushion to visible lower-right plug (never crosses primary!).
            CreateTubeAlongPoints(group.transform, "umbilical_cable_2", new[]
            {
                port2 + frontNormal * 0.024f,
                FindFrontmostCushionPoint(cushion, 0.10f, 0.30f) + frontNormal * 0.054f,
                p2World + new Vector3(0.01f, 0.018f, 0.022f)
            }, 0.0135f, cableMat, false);
        }

        private static Vector3 FindFrontmostCushionPoint(MeshRenderer cushion, float zRel, float yFrac)
        {
            Bounds b = cushion.bounds;
            float targetY = Mathf.Lerp(b.min.y, b.max.y, yFrac);
            float targetZ = b.center.z + zRel;
            var mf = cushion.GetComponent<MeshFilter>();
            Vector3[] verts = mf.sharedMesh.vertices;
            Transform t = cushion.transform;

            Vector3 best = new Vector3(b.center.x, targetY, targetZ);
            float bestScore = -1e9f;
            for (int i = 0; i < verts.Length; i++)
            {
                Vector3 w = t.TransformPoint(verts[i]);
                float dist = Mathf.Abs(w.y - targetY) * 1.4f + Mathf.Abs(w.z - targetZ) * 1.8f;
                float score = w.x * 2.5f - dist * 4.5f;
                if (score > bestScore)
                {
                    bestScore = score;
                    best = w;
                }
            }
            return best;
        }

        private static void BuildHeroFloorCoolantHoses(
            Transform root,
            Transform heroPod,
            GameObject plugPrefab,
            Material hoseMat,
            Material steelMat)
        {
            var group = new GameObject("HeroFloorCoolantHoses");
            group.transform.SetParent(root, false);

            float pz = heroPod.position.z;
            Vector3[] starts =
            {
                new Vector3(-1.90f, 0.25f, pz - 0.56f),
                new Vector3(-2.12f, 0.31f, pz - 0.56f),
                new Vector3(-2.26f, 0.21f, pz - 0.56f)
            };
            Vector3[] mids =
            {
                new Vector3(-1.58f, 0.09f, pz - 0.94f),
                new Vector3(-1.96f, 0.11f, pz - 1.06f),
                new Vector3(-2.30f, 0.08f, pz - 0.98f)
            };
            Vector3[] ends =
            {
                new Vector3(-1.32f, 0.048f, pz - 1.52f),
                new Vector3(-1.72f, 0.056f, pz - 1.66f),
                new Vector3(-2.10f, 0.045f, pz - 1.58f)
            };
            float[] radii = { 0.046f, 0.040f, 0.034f };

            for (int i = 0; i < 3; i++)
            {
                var pts = new[]
                {
                    starts[i],
                    Vector3.Lerp(starts[i], mids[i], 0.5f) + new Vector3(0.02f, -0.02f, 0f),
                    mids[i],
                    ends[i]
                };
                CreateTubeAlongPoints(group.transform, "floor_coolant_hose_" + i, pts, radii[i], hoseMat, true);

                if (i < 2)
                {
                    var couplerRoot = UnityEngine.Object.Instantiate(plugPrefab, Vector3.zero, Quaternion.identity, group.transform);
                    couplerRoot.name = "floor_hose_coupler_" + i;
                    foreach (var r in couplerRoot.GetComponentsInChildren<MeshRenderer>(true))
                    {
                        if (!r.name.ToLowerInvariant().Contains("coupler")) r.enabled = false;
                        else r.sharedMaterial = steelMat;
                    }
                    var coup = FindRecursive(couplerRoot.transform, "hose_coupler");
                    if (coup != null)
                    {
                        coup.position = mids[i] + new Vector3(0.02f, -0.02f, 0.05f);
                        coup.rotation = Quaternion.Euler(0f, 22f + i * 14f, 0f);
                        coup.localScale = Vector3.one * (0.95f - i * 0.12f);
                    }
                }
            }
        }

        // =====================================================================
        // NORMAL-MAPPED WET BAREFOOT FOOTPRINT TRAIL (18 STEPS IN LIGHT POOL)
        // =====================================================================
        private static GameObject BuildBarefootFootprintTrail(Transform parent)
        {
            var trail = new GameObject("WetBarefootFootprintTrail");
            trail.transform.SetParent(parent, false);

            Material leftFootMat = BuildFootprintMaterial(true);
            Material rightFootMat = BuildFootprintMaterial(false);

            const int steps = 18;
            for (int i = 0; i < steps; i++)
            {
                float t = i / (float)(steps - 1);
                // Start cleanly inside bright foreground flashlight pool (Z = 0.88..11.60).
                float z = Mathf.Lerp(0.88f, 11.60f, t);
                float centerX = Mathf.Lerp(-0.02f, 0.13f, GlslSmoothStep(0.0f, 0.45f, t)) + Mathf.Sin(t * 4.2f) * 0.025f;
                bool isLeft = (i % 2 == 0);
                float lateral = isLeft ? -0.112f : 0.112f;
                float yaw = Mathf.Lerp(4f, 0f, GlslSmoothStep(0.0f, 0.30f, t)) + (isLeft ? -5f : 5f);

                var fp = GameObject.CreatePrimitive(PrimitiveType.Quad);
                fp.name = "wet_footprint_" + i + (isLeft ? "_L" : "_R");
                fp.transform.SetParent(trail.transform, false);
                fp.transform.position = new Vector3(centerX + lateral, 0.0052f, z);
                fp.transform.rotation = Quaternion.Euler(90f, yaw, 0f);
                fp.transform.localScale = new Vector3(0.195f, 0.385f, 1f);
                var mr = fp.GetComponent<MeshRenderer>();
                mr.sharedMaterial = isLeft ? leftFootMat : rightFootMat;
                mr.shadowCastingMode = ShadowCastingMode.Off;
                mr.receiveShadows = true;
                UnityEngine.Object.DestroyImmediate(fp.GetComponent<Collider>());
            }
            return trail;
        }

        // =====================================================================
        // RICHER 4-LAYER LOW FLOOR CRYO-MIST (Z=2.4..7.8) + WARM DOORWAY HAZE
        // =====================================================================
        private static void BuildCryoFloorMist(Transform parent)
        {
            var mistRoot = new GameObject("LowFloorCryoMist");
            mistRoot.transform.SetParent(parent, false);

            var coldMistMat = BuildMistLayerMaterial("cryo_mist_cold", new Color(0.58f, 0.67f, 0.74f, 0.21f), 8811);
            var densePodMistMat = BuildMistLayerMaterial("cryo_mist_pod_billow", new Color(0.72f, 0.78f, 0.84f, 0.24f), 8821);
            var warmDoorMistMat = BuildMistLayerMaterial("cryo_mist_warm_door", new Color(0.96f, 0.56f, 0.22f, 0.20f), 8837);

            // 4 stacked low horizontal cryo-vapor sheets between Z=3.2..7.8 m (keeps foreground pool Z<2.4 clear!).
            float[] ys = { 0.14f, 0.24f, 0.35f, 0.47f, 0.50f };
            float[] zs = { 3.4f, 4.9f, 6.3f, 7.7f, 11.9f };
            float[] xs = { -0.72f, -0.22f, 0.14f, -0.08f, 0.05f };
            for (int i = 0; i < zs.Length; i++)
            {
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
                q.name = "mist_horizontal_" + i;
                q.transform.SetParent(mistRoot.transform, false);
                q.transform.position = new Vector3(xs[i], ys[i], zs[i]);
                q.transform.rotation = Quaternion.Euler(90f, i * 23f, 0f);
                q.transform.localScale = new Vector3(i == 0 ? 4.4f : 4.8f, 3.6f, 1f);
                var mr = q.GetComponent<MeshRenderer>();
                mr.sharedMaterial = i >= 4 ? warmDoorMistMat : (i <= 1 ? densePodMistMat : coldMistMat);
                mr.shadowCastingMode = ShadowCastingMode.Off;
                mr.receiveShadows = false;
                UnityEngine.Object.DestroyImmediate(q.GetComponent<Collider>());
            }

            Vector3[] wispPos =
            {
                new Vector3(-1.05f, 0.40f, 2.55f),
                new Vector3(-0.74f, 0.36f, 3.65f),
                new Vector3(-0.18f, 0.33f, 5.10f),
                new Vector3( 0.26f, 0.35f, 6.50f),
                new Vector3(-0.08f, 0.38f, 7.75f),
                new Vector3( 0.04f, 0.46f, 11.80f),
                new Vector3( 0.02f, 0.58f, 13.05f)
            };
            Vector2[] wispScale =
            {
                new Vector2(2.8f, 0.88f),
                new Vector2(3.4f, 0.86f),
                new Vector2(4.0f, 0.88f),
                new Vector2(4.2f, 0.90f),
                new Vector2(4.4f, 0.96f),
                new Vector2(4.2f, 1.15f),
                new Vector2(3.6f, 1.25f)
            };
            for (int i = 0; i < wispPos.Length; i++)
            {
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
                q.name = "mist_billow_" + i;
                q.transform.SetParent(mistRoot.transform, false);
                q.transform.position = wispPos[i];
                q.transform.rotation = Quaternion.Euler(-5f, 0f, 0f);
                q.transform.localScale = new Vector3(wispScale[i].x, wispScale[i].y, 1f);
                var mr = q.GetComponent<MeshRenderer>();
                mr.sharedMaterial = i >= 5 ? warmDoorMistMat : (i <= 1 ? densePodMistMat : coldMistMat);
                mr.shadowCastingMode = ShadowCastingMode.Off;
                mr.receiveShadows = false;
                UnityEngine.Object.DestroyImmediate(q.GetComponent<Collider>());
            }
        }

        // =====================================================================
        // FOREGROUND GLOVED HAND + FLASHLIGHT + CUSTOM FRESNEL VOLUMETRIC BEAM
        // =====================================================================
        private static GameObject BuildFlashlightRig(
            Transform root,
            Transform cameraTransform,
            GameObject flashlightPrefab,
            GameObject armPrefab,
            Shader beamShader)
        {
            var rig = new GameObject("FlashlightHandRig");
            rig.transform.SetParent(root, false);

            // Slightly rotated & angled so bright lens lip, caution yellow label, white glove,
            // slim 16-flute matte navy-cobalt collar & rust-orange sleeve stripe all frame cleanly!
            Vector3 localPos = cameraTransform.position
                + cameraTransform.right * 0.250f
                + cameraTransform.up * -0.150f
                + cameraTransform.forward * 0.68f;
            Vector3 aimWorld = new Vector3(0.02f, 0.05f, 2.55f);
            rig.transform.position = localPos;
            rig.transform.rotation = Quaternion.LookRotation((aimWorld - localPos).normalized, cameraTransform.up);

            var flash = UnityEngine.Object.Instantiate(flashlightPrefab, Vector3.zero, Quaternion.identity, rig.transform);
            flash.name = "tactical_flashlight";
            flash.transform.localPosition = Vector3.zero;
            flash.transform.localRotation = Quaternion.identity;

            var arm = UnityEngine.Object.Instantiate(armPrefab, Vector3.zero, Quaternion.identity, rig.transform);
            arm.name = "eva_flashlight_arm_proxy";
            arm.transform.localPosition = Vector3.zero;
            arm.transform.localRotation = Quaternion.identity;

            var sleeveMat = BuildSleeveLoftMaterial("eva_sleeve_loft_weave", new Color(0.52f, 0.49f, 0.44f), 9201);
            var orangeMat = BuildFabricWeaveMaterial("eva_orange_band_weave", new Color(0.61f, 0.19f, 0.040f), 9209);
            var boxUvCache = new Dictionary<Mesh, Mesh>();
            foreach (var r in arm.GetComponentsInChildren<MeshRenderer>(true))
            {
                string path = ValidationUtility.TransformPath(r.transform).ToLowerInvariant();
                string matName = r.sharedMaterial != null ? r.sharedMaterial.name.ToLowerInvariant() : "";
                if (path.Contains("orange_band") || matName.Contains("orange"))
                {
                    AssignBoxUvMesh(r, 4.5f, boxUvCache);
                    r.sharedMaterial = orangeMat;
                }
                else if (path.Contains("forearm_sleeve") || path.Contains("glove_") || path.Contains("finger_i") || path.Contains("finger_m") || path.Contains("finger_r") || path.Contains("finger_l"))
                {
                    AssignBoxUvMesh(r, 4.2f, boxUvCache);
                    r.sharedMaterial = sleeveMat;
                }
                else if (path.Contains("wrist_collar") || matName.Contains("wrist_blue"))
                {
                    var m = new Material(r.sharedMaterial);
                    SetBaseColor(m, new Color(0.025f, 0.070f, 0.16f, 1f));
                    SetMetallic(m, 0.36f);
                    SetSmoothness(m, 0.34f);
                    r.sharedMaterial = m;
                }
                r.shadowCastingMode = ShadowCastingMode.Off;
            }

            foreach (var r in flash.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (r.name.ToLowerInvariant().Contains("emitter_lens"))
                {
                    var m = new Material(r.sharedMaterial);
                    SetBaseColor(m, new Color(1f, 0.98f, 0.92f, 1f));
                    SetEmissive(m, new Color(1.0f, 0.96f, 0.88f) * 6.5f);
                    r.sharedMaterial = m;
                }
                r.shadowCastingMode = ShadowCastingMode.Off;
            }

            // Dual Fresnel-softened volumetric beam cones (longer brighter shaft across wet footprints!).
            var noiseTex = CreateBeamNoiseTexture();
            CreateVolumetricBeamCone(rig.transform, "beam_outer_scatter", beamShader, noiseTex, 0.032f, 0.48f, 3.55f, 1.85f, 0.86f, 0.88f, new Color(0.93f, 0.96f, 1.0f));
            CreateVolumetricBeamCone(rig.transform, "beam_inner_core", beamShader, noiseTex, 0.026f, 0.22f, 2.75f, 2.25f, 1.02f, 1.35f, new Color(1.0f, 0.98f, 0.92f));
            CreateBeamRibbon(rig.transform, cameraTransform, "beam_outer_soft_ribbon", 2.95f, 0.060f, 0.58f, 0.34f, new Color(0.76f, 0.84f, 0.94f));
            CreateBeamRibbon(rig.transform, cameraTransform, "beam_inner_crisp_ribbon", 2.70f, 0.040f, 0.34f, 0.78f, new Color(1.0f, 0.98f, 0.90f));

            // Refined incandescent lens muzzle glow Sprite right in front of bezel lip.
            var flare = GameObject.CreatePrimitive(PrimitiveType.Quad);
            flare.name = "flashlight_lens_flare";
            flare.transform.SetParent(rig.transform, false);
            Vector3 flarePos = rig.transform.TransformPoint(new Vector3(0f, 0f, 0.118f));
            flare.transform.position = flarePos;
            flare.transform.rotation = Quaternion.LookRotation(flarePos - cameraTransform.position, Vector3.up);
            flare.transform.localScale = new Vector3(0.19f, 0.19f, 1f);
            var flareMr = flare.GetComponent<MeshRenderer>();
            flareMr.sharedMaterial = BuildLensFlareMaterial();
            flareMr.shadowCastingMode = ShadowCastingMode.Off;
            flareMr.receiveShadows = false;
            UnityEngine.Object.DestroyImmediate(flare.GetComponent<Collider>());

            return rig;
        }

        private static void CreateBeamRibbon(
            Transform rig,
            Transform cameraTransform,
            string name,
            float len,
            float r0,
            float r1,
            float strength,
            Color color)
        {
            Vector3 axisWorld = rig.forward;
            Vector3 midWorld = rig.TransformPoint(new Vector3(0f, 0f, len * 0.5f));
            Vector3 viewWorld = (midWorld - cameraTransform.position).normalized;
            Vector3 widthWorld = Vector3.Cross(axisWorld, viewWorld);
            if (widthWorld.sqrMagnitude < 1e-5f)
                widthWorld = Vector3.Cross(axisWorld, cameraTransform.up);
            widthWorld.Normalize();
            Vector3 widthLocal = rig.InverseTransformDirection(widthWorld).normalized;

            const int stations = 24;
            var verts = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();
            for (int i = 0; i <= stations; i++)
            {
                float t = i / (float)stations;
                float z = Mathf.Lerp(0.12f, len, t);
                float radius = Mathf.Lerp(r0, r1, t);
                Vector3 center = new Vector3(0f, 0f, z);
                verts.Add(center - widthLocal * radius);
                verts.Add(center + widthLocal * radius);
                uvs.Add(new Vector2(0f, t));
                uvs.Add(new Vector2(1f, t));
            }
            for (int i = 0; i < stations; i++)
            {
                int a = i * 2, b = a + 1, c = a + 2, d = a + 3;
                tris.Add(a); tris.Add(c); tris.Add(b);
                tris.Add(b); tris.Add(c); tris.Add(d);
            }

            var mesh = new Mesh { name = name + "_mesh" };
            mesh.SetVertices(verts);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();

            var go = new GameObject(name);
            go.transform.SetParent(rig, false);
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;

            var mat = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { name = name + "_mat" };
            mat.SetTexture("_BaseMap", CreateBeamRibbonTexture());
            mat.SetColor("_BaseColor", new Color(color.r * strength, color.g * strength, color.b * strength, 1f));
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_AlphaClip", 0f);
            mat.SetInt("_SrcBlend", (int)BlendMode.One);
            mat.SetInt("_DstBlend", (int)BlendMode.One);
            mat.SetInt("_ZWrite", 0);
            mat.SetInt("_Cull", 0);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.renderQueue = (int)RenderQueue.Transparent + 23;

            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;
        }

        private static Texture2D CreateBeamRibbonTexture()
        {
            const int w = 128;
            const int h = 128;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false, true) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
            {
                float v = y / (float)(h - 1);
                float axialIn = GlslSmoothStep(0.0f, 0.035f, v);
                float axial = Mathf.Lerp(1.0f, 0.38f, v) * axialIn;
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)(w - 1);
                    float dx = (u - 0.5f) * 2f;
                    float softEdge = Mathf.Exp(-5.4f * dx * dx) * 0.64f + Mathf.Exp(-19f * dx * dx) * 0.46f;
                    float glow = softEdge * axial * GlslSmoothStep(1.0f, 0.55f, Mathf.Abs(dx));
                    byte b = (byte)Mathf.Clamp(Mathf.RoundToInt(glow * 255f), 0, 255);
                    px[y * w + x] = new Color32(b, b, b, b);
                }
            }
            tex.SetPixels32(px);
            tex.Apply();
            return tex;
        }

        private static void CreateVolumetricBeamCone(
            Transform rig,
            string name,
            Shader shader,
            Texture2D noiseTex,
            float r0,
            float r1,
            float len,
            float edgePower,
            float axialPower,
            float intensity,
            Color color)
        {
            var cone = new GameObject(name);
            cone.transform.SetParent(rig, false);
            cone.transform.localPosition = new Vector3(0f, 0f, 0.116f);
            cone.transform.localRotation = Quaternion.identity;
            cone.AddComponent<MeshFilter>().sharedMesh = CreateOpenConeMesh(r0, r1, len, 40, 20);
            var mr = cone.AddComponent<MeshRenderer>();
            Material mat;
            if (shader != null && shader.isSupported)
            {
                mat = new Material(shader) { name = name + "_mat" };
                mat.SetColor("_BeamColor", color);
                mat.SetFloat("_Intensity", intensity);
                mat.SetFloat("_EdgePower", edgePower);
                mat.SetFloat("_AxialPower", axialPower);
                mat.SetTexture("_NoiseMap", noiseTex);
                mat.SetFloat("_NoiseStrength", 0.28f);
            }
            else
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { name = name + "_fallback" };
                mat.SetColor("_BaseColor", color * (intensity * 0.25f));
                mat.SetFloat("_Surface", 1f);
                mat.SetInt("_SrcBlend", (int)BlendMode.One);
                mat.SetInt("_DstBlend", (int)BlendMode.One);
                mat.SetInt("_ZWrite", 0);
                mat.SetInt("_Cull", 0);
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                mat.renderQueue = (int)RenderQueue.Transparent + 25;
            }
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;
        }

        // =====================================================================
        // LIGHTING & URP POST-PROCESSING
        // =====================================================================
        private static void SetupLighting(GameObject root, Transform flashlightRig, Transform heroPod)
        {
            // 1. Hero crisp warm-white flashlight spot aimed directly over the nearest footprints!
            var mainSpotGo = new GameObject("FlashlightMainSpot");
            mainSpotGo.transform.SetParent(flashlightRig, false);
            mainSpotGo.transform.localPosition = new Vector3(0f, 0f, 0.125f);
            mainSpotGo.transform.localRotation = Quaternion.identity;
            var mainSpot = mainSpotGo.AddComponent<Light>();
            mainSpot.type = LightType.Spot;
            mainSpot.color = new Color(1.0f, 0.96f, 0.89f);
            mainSpot.intensity = 72.0f;
            mainSpot.range = 13.5f;
            mainSpot.spotAngle = 38f;
            mainSpot.innerSpotAngle = 12f;
            mainSpot.shadows = LightShadows.Soft;
            mainSpot.shadowStrength = 0.88f;
            mainSpot.renderMode = LightRenderMode.ForcePixel;

            // 1b. Restrained wet-floor scatter bounce lifting the oval pool right over the foreground footprints!
            var floorBounce = ValidationUtility.AddPointLight(root, "FlashlightFloorBounce",
                new Vector3(0.02f, 0.56f, 2.05f), 2.4f, 1.18f, new Color(0.94f, 0.96f, 1.0f), false);
            floorBounce.renderMode = LightRenderMode.ForcePixel;

            // 2. Soft cool-neutral spill illuminating CA-734 frosted quilted interior & rim!
            var podBounceGo = new GameObject("FlashlightPodSpill");
            podBounceGo.transform.SetParent(root.transform, false);
            podBounceGo.transform.position = new Vector3(-0.30f, 1.38f, 0.50f);
            podBounceGo.transform.LookAt(new Vector3(-1.95f, 0.96f, 1.96f));
            var podBounce = podBounceGo.AddComponent<Light>();
            podBounce.type = LightType.Spot;
            podBounce.color = new Color(0.86f, 0.91f, 0.97f);
            podBounce.intensity = 5.6f;
            podBounce.range = 5.4f;
            podBounce.spotAngle = 70f;
            podBounce.innerSpotAngle = 34f;
            podBounce.shadows = LightShadows.None;

            // 3. Soft cold side fill lightly brushing CA-735 / CA-736 yellow stencils so receding pod IDs read!
            ValidationUtility.AddPointLight(root, "Pod735SideGraze", new Vector3(-1.10f, 1.48f, 3.10f), 2.4f, 1.35f, new Color(0.76f, 0.84f, 0.94f));

            // 4. Balanced bounced fill on foreground EVA glove.
            var gloveFill = ValidationUtility.AddPointLight(root, "FlashlightGloveBounce",
                flashlightRig.position + new Vector3(-0.42f, 0.34f, -0.35f),
                2.0f, 0.95f, new Color(0.90f, 0.92f, 0.95f), false);
            gloveFill.renderMode = LightRenderMode.ForcePixel;

            // 5. Warm orange floor-grazing spotlight spilling OUT of the open doorway!
            var doorSpillGo = new GameObject("DoorwayOrangeFloorSpill");
            doorSpillGo.transform.SetParent(root.transform, false);
            doorSpillGo.transform.position = new Vector3(0.05f, 1.35f, EndwallZ + 0.55f);
            doorSpillGo.transform.LookAt(new Vector3(0.05f, 0.0f, 2.8f));
            var doorSpill = doorSpillGo.AddComponent<Light>();
            doorSpill.type = LightType.Spot;
            doorSpill.color = new Color(1.0f, 0.48f, 0.14f);
            doorSpill.intensity = 32.0f;
            doorSpill.range = 16.5f;
            doorSpill.spotAngle = 42f;
            doorSpill.innerSpotAngle = 16f;
            doorSpill.shadows = LightShadows.None;
            doorSpill.renderMode = LightRenderMode.ForcePixel;

            // 6. Layered warm amber practicals down the extended 8-module corridor (tightened ranges avoid URP 8-light culling).
            ValidationUtility.AddPointLight(root, "DoorwayLintelWarm", new Vector3(0f, 2.25f, EndwallZ - 0.15f), 4.8f, 5.2f, new Color(1.0f, 0.52f, 0.16f));
            ValidationUtility.AddPointLight(root, "CorridorWarmNear", new Vector3(0f, 1.65f, EndwallZ + 2.0f), 6.4f, 10.5f, new Color(1.0f, 0.48f, 0.14f));
            ValidationUtility.AddPointLight(root, "CorridorWarmMid", new Vector3(0f, 1.65f, EndwallZ + 5.2f), 6.2f, 9.0f, new Color(1.0f, 0.42f, 0.10f));
            ValidationUtility.AddPointLight(root, "CorridorWarmFar", new Vector3(0f, 1.65f, EndwallZ + 8.4f), 5.8f, 5.0f, new Color(1.0f, 0.36f, 0.08f));

            // 7. Tight refined emerald doorway beacons.
            ValidationUtility.AddPointLight(root, "BeaconGreenLeft", new Vector3(-1.46f, 1.66f, EndwallZ - 0.42f), 1.3f, 0.95f, new Color(0.14f, 0.92f, 0.50f));
            ValidationUtility.AddPointLight(root, "BeaconGreenRight", new Vector3(1.46f, 1.66f, EndwallZ - 0.42f), 1.3f, 0.95f, new Color(0.14f, 0.92f, 0.50f));

            // 8. Restrained cold-white overhead, hero crown/foot accents & soft right-row pod rim separation.
            if (heroPod != null)
            {
                ValidationUtility.AddPointLight(root, "HeroPodCrownIce", new Vector3(-1.75f, 2.18f, heroPod.position.z + 0.12f), 2.5f, 1.25f, new Color(0.62f, 0.84f, 1.0f));
                ValidationUtility.AddPointLight(root, "HeroPodFootGlow", new Vector3(-1.12f, 0.24f, heroPod.position.z - 0.10f), 1.0f, 0.32f, new Color(0.45f, 0.80f, 0.78f));
            }
            ValidationUtility.AddPointLight(root, "MidHallColdVault", new Vector3(-0.65f, 3.40f, 4.8f), 5.8f, 0.95f, new Color(0.58f, 0.70f, 0.82f));
            ValidationUtility.AddPointLight(root, "MidRightRimFill", new Vector3(0.75f, 1.80f, 4.8f), 5.8f, 1.55f, new Color(0.68f, 0.74f, 0.82f));
            ValidationUtility.AddPointLight(root, "UpperVaultColdWash", new Vector3(0.0f, 3.60f, 5.2f), 8.5f, 0.58f, new Color(0.58f, 0.68f, 0.78f));
        }

        private static void BakeHallReflectionProbe(Transform parent)
        {
            var probeGo = new GameObject("HallWetFloorReflectionProbe");
            probeGo.transform.SetParent(parent, false);
            probeGo.transform.position = new Vector3(0f, 1.15f, 4.5f);
            var probe = probeGo.AddComponent<ReflectionProbe>();
            probe.mode = ReflectionProbeMode.Realtime;
            probe.refreshMode = ReflectionProbeRefreshMode.ViaScripting;
            probe.timeSlicingMode = ReflectionProbeTimeSlicingMode.NoTimeSlicing;
            probe.size = new Vector3(6.5f, 5.0f, 22.0f);
            probe.resolution = 256;
            probe.intensity = 1.35f;
            probe.RenderProbe();
        }

        private static void CreatePostVolume(GameObject root)
        {
            var volumeGo = new GameObject("reference06 post volume");
            volumeGo.transform.SetParent(root.transform, false);
            var volume = volumeGo.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 20f;
            volume.weight = 1f;

            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            profile.name = "reference06 lookdev profile";
            volume.sharedProfile = profile;

            var tonemapping = profile.Add<Tonemapping>(true);
            tonemapping.mode.value = TonemappingMode.ACES;

            var colorAdjustments = profile.Add<ColorAdjustments>(true);
            colorAdjustments.postExposure.value = 0.20f;
            colorAdjustments.contrast.value = 4f;
            colorAdjustments.saturation.value = -6f;

            var liftGammaGain = profile.Add<LiftGammaGain>(true);
            liftGammaGain.lift.value = new Vector4(1f, 1f, 1f, 0.006f);
            liftGammaGain.gamma.value = new Vector4(1f, 1f, 1f, 0.10f);
            liftGammaGain.gain.value = new Vector4(1f, 1f, 1f, 0f);

            var bloom = profile.Add<Bloom>(true);
            bloom.threshold.value = 0.82f;
            bloom.intensity.value = 0.46f;
            bloom.scatter.value = 0.56f;
            bloom.highQualityFiltering.value = true;

            var vignette = profile.Add<Vignette>(true);
            vignette.center.value = new Vector2(0.50f, 0.50f);
            vignette.intensity.value = 0.24f;
            vignette.smoothness.value = 0.52f;
            vignette.rounded.value = false;

            var grain = profile.Add<FilmGrain>(true);
            grain.type.value = FilmGrainLookup.Thin1;
            grain.intensity.value = 0.055f;
            grain.response.value = 0.84f;
        }

        // =====================================================================
        // HIGH-FREQUENCY PROCEDURAL PBR TEXTURES
        // =====================================================================
        private static Material BuildWetFloorMaterial()
        {
            // 1024x1024 high-frequency damp concrete/industrial steel micro-grain + organic water film!
            const int sz = 1024;
            var albedo = new Texture2D(sz, sz, TextureFormat.RGBA32, true, false);
            var metGloss = new Texture2D(sz, sz, TextureFormat.RGBA32, true, true);
            var bump = new Texture2D(sz, sz, TextureFormat.RGBA32, true, true);

            var aPx = new Color32[sz * sz];
            var mPx = new Color32[sz * sz];
            var hField = new float[sz * sz];

            for (int y = 0; y < sz; y++)
            {
                float v = y / (float)sz;
                for (int x = 0; x < sz; x++)
                {
                    float u = x / (float)sz;
                    float wu = u + (Fbm01(u * 2f, v * 2f, 101) - 0.5f) * 0.09f;
                    float wv = v + (Fbm01(u * 2f, v * 2f, 109) - 0.5f) * 0.09f;
                    float broadWet = Fbm01(wu * 2.2f, wv * 2.2f, 127);
                    float fineGrain = TileNoise(u * 64f, v * 64f, 64, 64, 139);
                    float microPore = TileNoise(u * 128f, v * 128f, 128, 128, 163);
                    float scuff = TileNoise(wu * 24f, wv * 56f, 24, 56, 151);

                    // Dark industrial metal plate + intermittent water film; restrained micro-grain avoids concrete-like salt speckle.
                    float wetness = GlslSmoothStep(0.30f, 0.78f, broadWet * 0.72f + fineGrain * 0.28f);
                    float grit = fineGrain * 0.55f + microPore * 0.45f;
                    float edgeU = Mathf.Min(u, 1f - u);
                    float edgeV = Mathf.Min(v, 1f - v);
                    float seamU = (edgeU < 0.0048f || Mathf.Abs(u - 0.5f) < 0.0042f) ? 1f : 0f;
                    float seamV = (edgeV < 0.0048f || Mathf.Abs(v - 0.5f) < 0.0042f) ? 1f : 0f;
                    float panelSeam = Mathf.Max(seamU, seamV * 0.72f);
                    float baseVal = Mathf.Lerp(0.128f, 0.060f, wetness) + (grit - 0.5f) * 0.018f + (scuff > 0.92f ? 0.012f : 0f);
                    baseVal *= 1f - panelSeam * 0.32f;
                    aPx[y * sz + x] = new Color(baseVal * 0.92f, baseVal * 0.95f, baseVal * 1.00f, 1f);

                    float smooth = Mathf.Lerp(0.42f, 0.90f, wetness) + (grit - 0.5f) * 0.08f - panelSeam * 0.16f;
                    byte sb = (byte)Mathf.Clamp(Mathf.RoundToInt(smooth * 255f), 0, 255);
                    byte mb = (byte)Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(0.30f, 0.16f, wetness) * 255f), 0, 255);
                    mPx[y * sz + x] = new Color32(mb, mb, mb, sb);
                    hField[y * sz + x] = Mathf.Lerp(grit * 0.8f + scuff * 0.2f, 0.5f, wetness * 0.78f) - panelSeam * 0.35f;
                }
            }
            albedo.SetPixels32(aPx); albedo.Apply();
            metGloss.SetPixels32(mPx); metGloss.Apply();
            WriteNormalMap(bump, hField, sz, 2.2f);

            var mat = MakeUrpLit("archive_wet_floor_pbr", Color.white, 0.24f, 0.85f);
            mat.SetTexture("_BaseMap", albedo);
            mat.SetTexture("_MetallicGlossMap", metGloss);
            mat.SetFloat("_Smoothness", 1.0f);
            mat.SetTexture("_BumpMap", bump);
            mat.SetFloat("_BumpScale", 0.58f);
            mat.EnableKeyword("_METALLICSPECGLOSSMAP");
            mat.EnableKeyword("_NORMALMAP");
            return mat;
        }

        private static Material BuildQuiltedCushionMaterial(string name, Color tint, int seed)
        {
            const int sz = 512;
            var albedo = new Texture2D(sz, sz, TextureFormat.RGBA32, true, false);
            var bump = new Texture2D(sz, sz, TextureFormat.RGBA32, true, true);
            var aPx = new Color32[sz * sz];
            var hField = new float[sz * sz];

            for (int y = 0; y < sz; y++)
            {
                float v = y / (float)sz;
                for (int x = 0; x < sz; x++)
                {
                    float u = x / (float)sz;
                    float du = (u + v) * 6f;
                    float dv = (u - v) * 6f;
                    float fu = Mathf.Abs(du - Mathf.Floor(du) - 0.5f) * 2f;
                    float fv = Mathf.Abs(dv - Mathf.Floor(dv) - 0.5f) * 2f;
                    float seamDist = Mathf.Min(1f - fu, 1f - fv);
                    float pillow = Mathf.Pow(GlslSmoothStep(0.0f, 0.52f, seamDist), 0.38f);
                    float stitch = (seamDist < 0.022f) ? 0.82f : 1.0f;
                    float frost = Fbm01(u * 2.8f, v * 2.8f, seed);
                    float grain = TileNoise(u * 64f, v * 64f, 64, 64, seed + 19);
                    float frostDust = GlslSmoothStep(0.48f, 0.82f, frost) * 0.42f;

                    float lum = Mathf.Lerp(0.80f, 0.96f, pillow) * stitch;
                    lum = Mathf.Lerp(lum, 1.0f, frostDust);
                    lum += (grain - 0.5f) * 0.055f;
                    aPx[y * sz + x] = new Color(
                        Mathf.Clamp01(tint.r * lum * Mathf.Lerp(0.95f, 1.0f, frostDust)),
                        Mathf.Clamp01(tint.g * lum * Mathf.Lerp(0.96f, 1.0f, frostDust)),
                        Mathf.Clamp01(tint.b * lum), 1f);
                    hField[y * sz + x] = pillow * 0.82f + grain * 0.18f;
                }
            }
            albedo.SetPixels32(aPx); albedo.Apply();
            WriteNormalMap(bump, hField, sz, 1.9f);

            var mat = MakeUrpLit(name, Color.white, 0.02f, 0.22f);
            mat.SetTexture("_BaseMap", albedo);
            mat.SetTexture("_BumpMap", bump);
            mat.SetFloat("_BumpScale", 0.65f);
            mat.EnableKeyword("_NORMALMAP");
            return mat;
        }

        // High-frequency dendritic icy-white frost ring (NO blue blotches!) with clear cold-grey center!
        private static Material BuildFrostedCanopyGlassMaterial(bool heavyHeroFrost)
        {
            const int sz = 512;
            var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, true, false);
            var px = new Color32[sz * sz];

            for (int y = 0; y < sz; y++)
            {
                float v = y / (float)sz;
                for (int x = 0; x < sz; x++)
                {
                    float u = x / (float)sz;
                    float ex = (u - 0.5f) * 2f;
                    float ey = (v - 0.5f) * 2f;
                    float ellipR = Mathf.Sqrt(ex * ex * 1.05f + ey * ey * 0.98f);
                    float distFromEdge = Mathf.Clamp01(1.0f - ellipR);

                    // Multi-octave fern-like dendritic ice tendrils creeping inward from rim.
                    float n1 = Fbm01(u * 3.0f, v * 3.0f, 6011);
                    float n2 = TileNoise(u * 28f, v * 28f, 28, 28, 6029);
                    float n3 = TileNoise(u * 64f, v * 64f, 64, 64, 6043);
                    float fern = Mathf.Abs(TileNoise(u * 16f + n1 * 0.8f, v * 16f - n1 * 0.8f, 16, 16, 6073) - 0.5f) * 2f;
                    float dendritic = n1 * 0.40f + n2 * 0.25f + n3 * 0.15f + (1f - fern) * 0.20f;

                    float borderBand = heavyHeroFrost ? 0.25f : 0.06f;
                    float frostMask = GlslSmoothStep(borderBand + (heavyHeroFrost ? 0.15f : 0.10f), 0.02f, distFromEdge + (dendritic - 0.5f) * (heavyHeroFrost ? 0.32f : 0.18f));
                    float haze = heavyHeroFrost ? 0.075f : 0.060f;
                    float alpha = Mathf.Clamp01(Mathf.Lerp(haze, heavyHeroFrost ? 0.88f : 0.30f, frostMask));

                    // Pure snowy cold-white frost ring over neutral cold-grey clear glass.
                    Color col = Color.Lerp(new Color(0.15f, 0.19f, 0.23f), new Color(0.90f, 0.93f, 0.96f), frostMask);
                    col.a = alpha;
                    px[y * sz + x] = col;
                }
            }
            tex.SetPixels32(px);
            tex.Apply();
            tex.wrapMode = TextureWrapMode.Clamp;

            var mat = MakeTransparentLit("canopy_frosted_glass_" + (heavyHeroFrost ? "hero" : "closed"), Color.white, 0.0f, heavyHeroFrost ? 0.68f : 0.82f);
            mat.SetTexture("_BaseMap", tex);
            return mat;
        }

        private static Material BuildFrostCrustMaterial(string name, bool forEncrustedRim)
        {
            const int sz = 256;
            var albedo = new Texture2D(sz, sz, TextureFormat.RGBA32, true, false);
            var bump = new Texture2D(sz, sz, TextureFormat.RGBA32, true, true);
            var px = new Color32[sz * sz];
            var hField = new float[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                float v = y / (float)sz;
                for (int x = 0; x < sz; x++)
                {
                    float u = x / (float)sz;
                    float n = Fbm01(u * 4f, v * 4f, 7013) * 0.45f + TileNoise(u * 64f, v * 64f, 64, 64, 7019) * 0.55f;
                    if (forEncrustedRim)
                    {
                        float patch = GlslSmoothStep(0.28f, 0.72f, n);
                        // Soft cohesive snowy-frost lip (eliminates high-contrast granite/camo speckles!).
                        Color c = Color.Lerp(new Color(0.62f, 0.66f, 0.70f), new Color(0.88f, 0.91f, 0.94f), patch);
                        px[y * sz + x] = c;
                    }
                    else
                    {
                        float lum = Mathf.Lerp(0.74f, 0.95f, n);
                        px[y * sz + x] = new Color(lum * 0.92f, lum * 0.96f, lum, 1f);
                    }
                    hField[y * sz + x] = n;
                }
            }
            albedo.SetPixels32(px); albedo.Apply();
            WriteNormalMap(bump, hField, sz, forEncrustedRim ? 1.8f : 2.6f);

            var mat = MakeUrpLit(name, Color.white, 0.0f, forEncrustedRim ? 0.34f : 0.54f);
            mat.SetTexture("_BaseMap", albedo);
            mat.SetTexture("_BumpMap", bump);
            mat.SetFloat("_BumpScale", forEncrustedRim ? 0.55f : 0.68f);
            mat.EnableKeyword("_NORMALMAP");
            return mat;
        }

        private static Material BuildIcicleMaterial()
        {
            var mat = MakeTransparentLit("translucent_icicle_mat", new Color(0.84f, 0.91f, 0.96f, 0.78f), 0.0f, 0.92f);
            return mat;
        }

        private static Material BuildWeatheredMetalMaterial(string name, Color baseCol, float metallic, float smoothness, int seed, float grimeAmt, float dripAmt)
        {
            var tex = CreateGrimeAlbedoTexture(name + "_tex", baseCol, seed, grimeAmt, dripAmt);
            var mat = MakeUrpLit(name, Color.white, metallic, smoothness);
            mat.SetTexture("_BaseMap", tex);
            return mat;
        }

        private static Material BuildWeatheredPaintMaterial(string name, Color baseCol, float metallic, float smoothness, int seed, float grimeAmt, float dripAmt)
        {
            var tex = CreateGrimeAlbedoTexture(name + "_tex", baseCol, seed, grimeAmt, dripAmt);
            var mat = MakeUrpLit(name, Color.white, metallic, smoothness);
            mat.SetTexture("_BaseMap", tex);
            return mat;
        }

        private static Material BuildSleeveLoftMaterial(string name, Color baseCol, int seed)
        {
            // 512x512 subtle diagonal fabric folds + crisp fine weave (zero blotchy camo patches!).
            const int sz = 512;
            var albedo = new Texture2D(sz, sz, TextureFormat.RGBA32, true, false);
            var bump = new Texture2D(sz, sz, TextureFormat.RGBA32, true, true);
            var px = new Color32[sz * sz];
            var hField = new float[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                float v = y / (float)sz;
                for (int x = 0; x < sz; x++)
                {
                    float u = x / (float)sz;
                    float diagPhase = (u * 2.0f + v * 3.0f) * Mathf.PI * 2f;
                    float softFold = Mathf.Sin(diagPhase) * 0.5f + 0.5f;
                    float fineCrease = Mathf.Sin((u * 5.0f - v * 2.0f) * Mathf.PI * 2f) * 0.5f + 0.5f;
                    float wx = Mathf.Sin(u * Mathf.PI * 96f) * 0.5f + 0.5f;
                    float wy = Mathf.Sin(v * Mathf.PI * 96f) * 0.5f + 0.5f;
                    float weave = ((int)(u * 48f) + (int)(v * 48f)) % 2 == 0 ? wx : wy;
                    float microWear = TileNoise(u * 12f, v * 12f, 12, 12, seed);
                    float lum = Mathf.Lerp(0.95f, 1.01f, softFold * 0.65f + fineCrease * 0.35f)
                              * Mathf.Lerp(0.96f, 1.02f, weave)
                              * Mathf.Lerp(0.95f, 1.02f, microWear);
                    px[y * sz + x] = new Color(
                        Mathf.Clamp01(baseCol.r * lum),
                        Mathf.Clamp01(baseCol.g * lum),
                        Mathf.Clamp01(baseCol.b * lum), 1f);
                    hField[y * sz + x] = softFold * 0.25f + fineCrease * 0.15f + weave * 0.45f + microWear * 0.15f;
                }
            }
            albedo.SetPixels32(px); albedo.Apply();
            WriteNormalMap(bump, hField, sz, 0.85f);
            var mat = MakeUrpLit(name, Color.white, 0.0f, 0.12f);
            mat.SetTexture("_BaseMap", albedo);
            mat.SetTexture("_BumpMap", bump);
            mat.SetFloat("_BumpScale", 0.08f);
            mat.EnableKeyword("_NORMALMAP");
            return mat;
        }

        private static Material BuildFabricWeaveMaterial(string name, Color baseCol, int seed)
        {
            const int sz = 256;
            var albedo = new Texture2D(sz, sz, TextureFormat.RGBA32, true, false);
            var bump = new Texture2D(sz, sz, TextureFormat.RGBA32, true, true);
            var px = new Color32[sz * sz];
            var hField = new float[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                float v = y / (float)sz;
                for (int x = 0; x < sz; x++)
                {
                    float u = x / (float)sz;
                    float wx = Mathf.Sin(u * Mathf.PI * 36f) * 0.5f + 0.5f;
                    float wy = Mathf.Sin(v * Mathf.PI * 36f) * 0.5f + 0.5f;
                    float weave = ((int)(u * 18f) + (int)(v * 18f)) % 2 == 0 ? wx : wy;
                    float dirt = Fbm01(u * 2f, v * 2f, seed);
                    float lum = Mathf.Lerp(0.84f, 1.0f, weave * 0.5f + 0.5f) * Mathf.Lerp(0.76f, 1.0f, dirt);
                    px[y * sz + x] = new Color(baseCol.r * lum, baseCol.g * lum, baseCol.b * lum, 1f);
                    hField[y * sz + x] = weave * 0.6f + dirt * 0.4f;
                }
            }
            albedo.SetPixels32(px); albedo.Apply();
            WriteNormalMap(bump, hField, sz, 0.9f);
            var mat = MakeUrpLit(name, Color.white, 0.0f, 0.14f);
            mat.SetTexture("_BaseMap", albedo);
            mat.SetTexture("_BumpMap", bump);
            mat.SetFloat("_BumpScale", 0.24f);
            mat.EnableKeyword("_NORMALMAP");
            return mat;
        }

        private static Material BuildCorrugatedHoseMaterial()
        {
            const int sz = 256;
            var albedo = new Texture2D(sz, sz, TextureFormat.RGBA32, true, false);
            var bump = new Texture2D(sz, sz, TextureFormat.RGBA32, true, true);
            var px = new Color32[sz * sz];
            var hField = new float[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                float v = y / (float)sz;
                float rib = Mathf.Sin(v * Mathf.PI * 40f) * 0.5f + 0.5f;
                for (int x = 0; x < sz; x++)
                {
                    float u = x / (float)sz;
                    float frost = GlslSmoothStep(0.55f, 0.84f, Fbm01(u * 2f, v * 2f, 5501));
                    float baseV = Mathf.Lerp(0.06f, 0.18f, rib);
                    Color c = Color.Lerp(new Color(baseV, baseV * 1.03f, baseV * 1.06f), new Color(0.68f, 0.72f, 0.76f), frost * 0.48f);
                    px[y * sz + x] = c;
                    hField[y * sz + x] = rib;
                }
            }
            albedo.SetPixels32(px); albedo.Apply();
            WriteNormalMap(bump, hField, sz, 3.2f);
            var mat = MakeUrpLit("corrugated_hose_pbr", Color.white, 0.35f, 0.46f);
            mat.SetTexture("_BaseMap", albedo);
            mat.SetTexture("_BumpMap", bump);
            mat.SetFloat("_BumpScale", 1.15f);
            mat.EnableKeyword("_NORMALMAP");
            return mat;
        }

        private static Material BuildWetCableMaterial()
        {
            return BuildWeatheredMetalMaterial("frosted_gunmetal_cable", new Color(0.22f, 0.24f, 0.26f), 0.45f, 0.52f, 5603, 0.24f, 0.12f);
        }

        private static Material BuildHazardStripeMaterial()
        {
            const int sz = 256;
            var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, true, false);
            var px = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                float v = y / (float)sz;
                for (int x = 0; x < sz; x++)
                {
                    float u = x / (float)sz;
                    float s = (u + v) * 5f;
                    bool yellow = (s - Mathf.Floor(s)) < 0.5f;
                    float dirt = Mathf.Lerp(0.62f, 1.0f, Fbm01(u, v, 3109));
                    Color c = yellow
                        ? new Color(0.68f * dirt, 0.45f * dirt, 0.08f * dirt)
                        : new Color(0.06f * dirt, 0.065f * dirt, 0.07f * dirt);
                    px[y * sz + x] = c;
                }
            }
            tex.SetPixels32(px); tex.Apply();
            var mat = MakeUrpLit("door_hazard_stripe_pbr", Color.white, 0.14f, 0.36f);
            mat.SetTexture("_BaseMap", tex);
            return mat;
        }

        // Flush trapezoid-clipped ochre stencil decal matching new sloped flank_id_plates!
        private static Material BuildPodIdPlateMaterial(string podId, bool isHero)
        {
            const int w = 512;
            const int h = 256;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            var px = new Color32[w * h];
            int seed = (int)(StableHash01(podId) * 9973f) + 17;

            for (int y = 0; y < h; y++)
            {
                float v = y / (float)h;
                // Trapezoid slope matches id_band_poly(): bottom u=0..1, top u=0.23..1 (left slopes right upward).
                float uMin = Mathf.Lerp(0.0f, 0.23f, v);
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)w;
                    if (u < uMin)
                    {
                        px[y * w + x] = new Color32(0, 0, 0, 0);
                        continue;
                    }
                    float dirt = Fbm01(u * 2f, v * 2f, seed);
                    float drip = TileNoise(u * 18f, v * 3f, 18, 3, seed + 31);
                    float rustDrip = GlslSmoothStep(0.68f, 0.90f, drip) * (1f - v * 0.45f);
                    float grime = Mathf.Clamp01((dirt - 0.32f) * 0.65f + rustDrip * 0.55f);
                    Color col = Color.Lerp(new Color(0.76f, 0.53f, 0.14f), new Color(0.24f, 0.16f, 0.09f), grime * (isHero ? 0.55f : 0.44f));
                    if (x >= w - 5 || y < 5 || y >= h - 5) col *= 0.48f;
                    col.a = 1f;
                    px[y * w + x] = col;
                }
            }

            // Shift stencil slightly right so it centers inside the sloped armor band!
            DrawBitmapString(px, w, h, podId, 118, 122, 8, new Color32(18, 20, 22, 255));
            DrawWarningTriangle(px, w, h, 276, 56, 34, new Color32(18, 20, 22, 255));
            tex.SetPixels32(px); tex.Apply();

            var mat = MakeTransparentLit("pod_id_decal_" + podId, Color.white, 0.08f, 0.34f);
            mat.SetFloat("_AlphaClip", 1f);
            mat.SetFloat("_Cutoff", 0.5f);
            mat.SetTexture("_BaseMap", tex);
            return mat;
        }

        private static Material BuildDiagnosticScreenMaterial(string podId, bool isHero)
        {
            const int sz = 256;
            var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, true, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            var px = new Color32[sz * sz];
            Color bg = new Color(0.02f, 0.08f, 0.07f);
            Color fg = isHero ? new Color(0.28f, 0.94f, 0.72f) : new Color(0.18f, 0.74f, 0.54f);

            for (int y = 0; y < sz; y++)
            {
                float scan = (y % 4 == 0) ? 0.72f : 1.0f;
                for (int x = 0; x < sz; x++)
                {
                    bool frame = x < 10 || x > sz - 11 || y < 10 || y > sz - 11;
                    Color c = frame ? fg * 0.65f : bg;
                    if (y > 200 && y < 224 && x > 22 && x < 234) c = fg * 0.85f;
                    if (y > 40 && y < 185 && (y % 26 < 10) && x > 26 && x < 120 + ((x * 7 + y) % 80)) c = fg * 0.75f;
                    px[y * sz + x] = c * scan;
                }
            }
            tex.SetPixels32(px); tex.Apply();

            var mat = MakeUrpLit("pod_screen_mat_" + podId, Color.white, 0.0f, 0.85f);
            mat.SetTexture("_BaseMap", tex);
            mat.EnableKeyword("_EMISSION");
            mat.SetTexture("_EmissionMap", tex);
            mat.SetColor("_EmissionColor", Color.white * (isHero ? 1.65f : 1.05f));
            return mat;
        }

        // Solid dark wet glossy barefoot imprint WITH meniscus rim normal map & metallic-gloss map!
        private static Material BuildFootprintMaterial(bool isLeft)
        {
            const int w = 256;
            const int h = 512;
            var albedo = new Texture2D(w, h, TextureFormat.RGBA32, true, false) { wrapMode = TextureWrapMode.Clamp };
            var bump = new Texture2D(w, h, TextureFormat.RGBA32, true, true) { wrapMode = TextureWrapMode.Clamp };
            var metGloss = new Texture2D(w, h, TextureFormat.RGBA32, true, true) { wrapMode = TextureWrapMode.Clamp };

            var aPx = new Color32[w * h];
            var mPx = new Color32[w * h];
            var hField = new float[w * h];

            Vector2[] toes =
            {
                new Vector2(0.68f, 0.86f),
                new Vector2(0.51f, 0.89f),
                new Vector2(0.38f, 0.87f),
                new Vector2(0.27f, 0.83f),
                new Vector2(0.18f, 0.77f)
            };
            float[] toeRx = { 0.092f, 0.058f, 0.050f, 0.045f, 0.038f };
            float[] toeRy = { 0.075f, 0.054f, 0.048f, 0.044f, 0.038f };

            for (int y = 0; y < h; y++)
            {
                float v = y / (float)h;
                for (int x = 0; x < w; x++)
                {
                    float uRaw = x / (float)w;
                    float u = isLeft ? uRaw : (1f - uRaw);

                    float dHeel = EllipDist(u, v, 0.49f, 0.17f, 0.19f, 0.14f);
                    float dArch = EllipDist(u, v, 0.34f, 0.42f, 0.14f, 0.21f);
                    float dBall = EllipDist(u, v, 0.49f, 0.64f, 0.29f, 0.14f);
                    float dMin = Mathf.Min(dHeel, Mathf.Min(dArch, dBall));
                    for (int t = 0; t < 5; t++)
                        dMin = Mathf.Min(dMin, EllipDist(u, v, toes[t].x, toes[t].y, toeRx[t], toeRy[t]));

                    float inside = GlslSmoothStep(1.04f, 0.80f, dMin);
                    float meniscus = Mathf.Exp(-Mathf.Pow((dMin - 0.94f) / 0.10f, 2f));
                    float micro = 0.88f + 0.12f * Fbm01(u * 3.0f, v * 3.0f, isLeft ? 7717 : 7727);
                    float alpha = Mathf.Clamp01(inside * 0.96f * micro);

                    Color wetCore = new Color(0.008f, 0.010f, 0.013f);
                    Color meniscusTint = new Color(0.38f, 0.43f, 0.49f);
                    Color final = Color.Lerp(wetCore, meniscusTint, meniscus * 0.52f);
                    final.a = alpha;
                    aPx[y * w + x] = final;

                    // Subtle water meniscus bead right along footprint edge!
                    hField[y * w + x] = meniscus * 0.68f + inside * 0.12f;
                    byte sb = (byte)Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(0.45f, 0.99f, inside) * 255f), 0, 255);
                    byte mb = (byte)Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(0.10f, 0.36f, inside) * 255f), 0, 255);
                    mPx[y * w + x] = new Color32(mb, mb, mb, sb);
                }
            }
            albedo.SetPixels32(aPx); albedo.Apply();
            metGloss.SetPixels32(mPx); metGloss.Apply();
            WriteNormalMapRect(bump, hField, w, h, 2.4f);

            var mat = MakeTransparentLit("wet_footprint_" + (isLeft ? "L" : "R"), Color.white, 0.30f, 1.0f);
            mat.SetTexture("_BaseMap", albedo);
            mat.SetTexture("_MetallicGlossMap", metGloss);
            mat.SetTexture("_BumpMap", bump);
            mat.SetFloat("_BumpScale", 0.55f);
            mat.EnableKeyword("_METALLICSPECGLOSSMAP");
            mat.EnableKeyword("_NORMALMAP");
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", new Color(0.012f, 0.015f, 0.019f));
            return mat;
        }

        private static Material BuildMistLayerMaterial(string name, Color tint, int seed)
        {
            const int sz = 256;
            var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                float v = y / (float)sz;
                for (int x = 0; x < sz; x++)
                {
                    float u = x / (float)sz;
                    float dx = (u - 0.5f) * 2f;
                    float dy = (v - 0.5f) * 2f;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float radial = GlslSmoothStep(0.98f, 0.18f, r);
                    float cloud = Fbm01(u * 2.2f, v * 2.2f, seed);
                    float wisps = GlslSmoothStep(0.18f, 0.86f, cloud);
                    float a = radial * Mathf.Lerp(0.42f, 1.0f, wisps) * tint.a;
                    px[y * sz + x] = new Color(tint.r, tint.g, tint.b, a);
                }
            }
            tex.SetPixels32(px); tex.Apply();
            return MakeTransparentUnlit(name, Color.white, tex);
        }

        private static Texture2D CreateBeamNoiseTexture()
        {
            const int sz = 128;
            var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, true, true) { wrapMode = TextureWrapMode.Repeat };
            var px = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            for (int x = 0; x < sz; x++)
            {
                float n = Fbm01(x / (float)sz * 2f, y / (float)sz * 2f, 9913);
                byte b = (byte)Mathf.Clamp(Mathf.RoundToInt(n * 255f), 0, 255);
                px[y * sz + x] = new Color32(b, b, b, 255);
            }
            tex.SetPixels32(px); tex.Apply();
            return tex;
        }

        private static Material BuildLensFlareMaterial()
        {
            const int sz = 128;
            var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false, true) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                float dy = (y / (float)(sz - 1) - 0.5f) * 2f;
                for (int x = 0; x < sz; x++)
                {
                    float dx = (x / (float)(sz - 1) - 0.5f) * 2f;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float glow = (Mathf.Exp(-14f * r * r) * 0.9f + Mathf.Exp(-3.8f * r * r) * 0.35f) * GlslSmoothStep(1.0f, 0.72f, r);
                    byte b = (byte)Mathf.Clamp(Mathf.RoundToInt(glow * 255f), 0, 255);
                    px[y * sz + x] = new Color32(b, b, b, b);
                }
            }
            tex.SetPixels32(px); tex.Apply();

            var mat = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { name = "flashlight_lens_flare_mat" };
            mat.SetTexture("_BaseMap", tex);
            mat.SetColor("_BaseColor", new Color(1.10f, 1.05f, 0.96f, 1f));
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 2f);
            mat.SetFloat("_AlphaClip", 0f);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.SetInt("_SrcBlend", (int)BlendMode.One);
            mat.SetInt("_DstBlend", (int)BlendMode.One);
            mat.SetInt("_ZWrite", 0);
            mat.SetInt("_Cull", 0);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.renderQueue = (int)RenderQueue.Transparent + 30;
            return mat;
        }

        // =====================================================================
        // MESH HELPERS
        // =====================================================================
        private static Mesh CreateIrregularCrystalMesh(int seed)
        {
            var baseGo = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Mesh src = UnityEngine.Object.Instantiate(baseGo.GetComponent<MeshFilter>().sharedMesh);
            UnityEngine.Object.DestroyImmediate(baseGo);
            var verts = src.vertices;
            var rng = new System.Random(seed);
            for (int i = 0; i < verts.Length; i++)
                verts[i] *= (0.70f + (float)rng.NextDouble() * 0.65f);
            src.vertices = verts;
            src.RecalculateNormals();
            return src;
        }

        private static void CreateFlatStrapAlongPoints(Transform parent, string name, Vector3[] ctrl, float width, Vector3 normal, Material mat)
        {
            var pts = SampleCatmull(ctrl, 16);
            var verts = new List<Vector3>();
            var norms = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();
            Vector3 side = Vector3.Cross(normal, (pts[pts.Count - 1] - pts[0]).normalized).normalized * (width * 0.5f);
            for (int i = 0; i < pts.Count; i++)
            {
                verts.Add(pts[i] - side);
                verts.Add(pts[i] + side);
                norms.Add(normal);
                norms.Add(normal);
                float v = i / (float)(pts.Count - 1);
                uvs.Add(new Vector2(0f, v * 2f));
                uvs.Add(new Vector2(1f, v * 2f));
            }
            for (int i = 0; i < pts.Count - 1; i++)
            {
                int a = i * 2, b = a + 1, c = a + 2, d = a + 3;
                Vector3 faceN = Vector3.Cross(verts[c] - verts[a], verts[b] - verts[a]);
                if (Vector3.Dot(faceN, normal) >= 0f)
                {
                    tris.Add(a); tris.Add(c); tris.Add(b);
                    tris.Add(b); tris.Add(c); tris.Add(d);
                }
                else
                {
                    tris.Add(a); tris.Add(b); tris.Add(c);
                    tris.Add(b); tris.Add(d); tris.Add(c);
                }
            }
            var mesh = new Mesh { name = name + "_mesh" };
            mesh.SetVertices(verts); mesh.SetNormals(norms); mesh.SetUVs(0, uvs); mesh.SetTriangles(tris, 0);
            mesh.RecalculateTangents();
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
        }

        private static void CreateTubeAlongPoints(Transform parent, string name, Vector3[] ctrl, float radius, Material mat, bool corrugated)
        {
            var pts = SampleCatmull(ctrl, 24);
            const int rings = 14;
            var verts = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();
            float totalLen = 0f;
            var lens = new float[pts.Count];
            for (int i = 1; i < pts.Count; i++) { totalLen += Vector3.Distance(pts[i - 1], pts[i]); lens[i] = totalLen; }
            for (int i = 0; i < pts.Count; i++)
            {
                Vector3 fwd = i == 0 ? (pts[1] - pts[0]).normalized : (i == pts.Count - 1 ? (pts[i] - pts[i - 1]).normalized : (pts[i + 1] - pts[i - 1]).normalized);
                Vector3 right = Vector3.Cross(Vector3.up, fwd);
                if (right.sqrMagnitude < 1e-4f) right = Vector3.Cross(Vector3.right, fwd);
                right.Normalize();
                Vector3 up = Vector3.Cross(fwd, right).normalized;
                float rMod = corrugated ? radius * (1f + 0.14f * Mathf.Sin(lens[i] * 95f)) : radius;

                for (int j = 0; j <= rings; j++)
                {
                    float a = j * Mathf.PI * 2f / rings;
                    verts.Add(pts[i] + (Mathf.Cos(a) * right + Mathf.Sin(a) * up) * rMod);
                    uvs.Add(new Vector2(j / (float)rings, lens[i] * 1.5f));
                }
            }
            int stride = rings + 1;
            for (int i = 0; i < pts.Count - 1; i++)
            for (int j = 0; j < rings; j++)
            {
                int a = i * stride + j, b = a + 1, c = (i + 1) * stride + j, d = c + 1;
                tris.Add(a); tris.Add(c); tris.Add(b); tris.Add(b); tris.Add(c); tris.Add(d);
            }
            var mesh = new Mesh { name = name + "_mesh" };
            mesh.SetVertices(verts); mesh.SetUVs(0, uvs); mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals(); mesh.RecalculateTangents();
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
        }

        private static List<Vector3> SampleCatmull(Vector3[] p, int steps)
        {
            var res = new List<Vector3>();
            for (int s = 0; s <= steps; s++)
            {
                float t = s / (float)steps * (p.Length - 1);
                int i = Mathf.Clamp(Mathf.FloorToInt(t), 0, p.Length - 2);
                float u = t - i;
                Vector3 p0 = p[Mathf.Max(0, i - 1)], p1 = p[i], p2 = p[i + 1], p3 = p[Mathf.Min(p.Length - 1, i + 2)];
                float u2 = u * u, u3 = u2 * u;
                res.Add(0.5f * ((2f * p1) + (-p0 + p2) * u + (2f * p0 - 5f * p1 + 4f * p2 - p3) * u2 + (-p0 + 3f * p1 - 3f * p2 + p3) * u3));
            }
            return res;
        }

        private static Mesh CreateOpenConeMesh(float r0, float r1, float len, int segs, int rings)
        {
            var verts = new List<Vector3>();
            var uvs = new List<Vector2>();
            var tris = new List<int>();
            for (int i = 0; i <= rings; i++)
            {
                float v = i / (float)rings;
                float r = Mathf.Lerp(r0, r1, v);
                float z = v * len;
                for (int j = 0; j <= segs; j++)
                {
                    float u = j / (float)segs;
                    float a = u * Mathf.PI * 2f;
                    verts.Add(new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, z));
                    uvs.Add(new Vector2(u, v));
                }
            }
            int stride = segs + 1;
            for (int i = 0; i < rings; i++)
            for (int j = 0; j < segs; j++)
            {
                int a = i * stride + j, b = a + 1, c = (i + 1) * stride + j, d = c + 1;
                tris.Add(a); tris.Add(c); tris.Add(b); tris.Add(b); tris.Add(c); tris.Add(d);
            }
            var mesh = new Mesh { name = "open_beam_cone" };
            mesh.SetVertices(verts); mesh.SetUVs(0, uvs); mesh.SetTriangles(tris, 0);
            mesh.RecalculateNormals();
            return mesh;
        }

        private static Mesh CreateTaperedIcicleMesh()
        {
            const int segs = 7;
            var verts = new List<Vector3> { Vector3.down };
            for (int i = 0; i < segs; i++)
            {
                float a = i * Mathf.PI * 2f / segs;
                verts.Add(new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)));
            }
            verts.Add(Vector3.zero);
            var tris = new List<int>();
            for (int i = 0; i < segs; i++)
            {
                int a = 1 + i, b = 1 + (i + 1) % segs;
                tris.Add(0); tris.Add(b); tris.Add(a);
                tris.Add(1 + segs); tris.Add(a); tris.Add(b);
            }
            var mesh = new Mesh { name = "tapered_icicle" };
            mesh.SetVertices(verts); mesh.SetTriangles(tris, 0); mesh.RecalculateNormals();
            return mesh;
        }

        private static void AssignBoxUvMesh(MeshRenderer r, float scale, Dictionary<Mesh, Mesh> cache)
        {
            var mf = r.GetComponent<MeshFilter>();
            if (mf == null || mf.sharedMesh == null) return;
            Mesh src = mf.sharedMesh;
            if (!cache.TryGetValue(src, out Mesh uvMesh))
            {
                uvMesh = UnityEngine.Object.Instantiate(src);
                Vector3[] v = uvMesh.vertices;
                Vector3[] n = uvMesh.normals;
                var uv = new Vector2[v.Length];
                for (int i = 0; i < v.Length; i++)
                {
                    Vector3 nm = i < n.Length ? n[i] : Vector3.up;
                    float ax = Mathf.Abs(nm.x), ay = Mathf.Abs(nm.y), az = Mathf.Abs(nm.z);
                    if (ax >= ay && ax >= az) uv[i] = new Vector2(v[i].z, v[i].y) * scale;
                    else if (ay >= az) uv[i] = new Vector2(v[i].x, v[i].z) * scale;
                    else uv[i] = new Vector2(v[i].x, v[i].y) * scale;
                }
                uvMesh.uv = uv;
                uvMesh.RecalculateTangents();
                cache[src] = uvMesh;
            }
            mf.sharedMesh = uvMesh;
        }

        private static Mesh CreatePlanarUvMeshForCanopy(Mesh src)
        {
            var copy = UnityEngine.Object.Instantiate(src);
            Vector3[] v = copy.vertices;
            Bounds b = copy.bounds;
            var uv = new Vector2[v.Length];
            for (int i = 0; i < v.Length; i++)
                uv[i] = new Vector2(Mathf.InverseLerp(b.min.x, b.max.x, v[i].x), Mathf.InverseLerp(b.min.z, b.max.z, v[i].z));
            copy.uv = uv;
            copy.RecalculateTangents();
            return copy;
        }

        private static void DrawBitmapString(Color32[] px, int w, int h, string text, int x0, int y0, int scale, Color32 col)
        {
            int cursor = x0;
            foreach (char ch in text)
            {
                string[] rows = GlyphRows(ch);
                for (int r = 0; r < rows.Length; r++)
                for (int c = 0; c < rows[r].Length; c++)
                {
                    if (rows[r][c] != '1') continue;
                    for (int sy = 0; sy < scale; sy++)
                    for (int sx = 0; sx < scale; sx++)
                    {
                        int pxX = cursor + c * scale + sx;
                        int pxY = y0 + (rows.Length - 1 - r) * scale + sy;
                        if (pxX >= 0 && pxX < w && pxY >= 0 && pxY < h) px[pxY * w + pxX] = col;
                    }
                }
                cursor += 6 * scale;
            }
        }

        private static void DrawWarningTriangle(Color32[] px, int w, int h, int cx, int cy, int half, Color32 col)
        {
            for (int y = cy - half; y <= cy + half; y++)
            {
                float t = (y - (cy - half)) / (float)(half * 2);
                int span = Mathf.RoundToInt(Mathf.Lerp(half * 1.15f, 0f, t));
                for (int x = cx - span; x <= cx + span; x++)
                {
                    bool border = (y < cy - half + 6) || (Mathf.Abs(Mathf.Abs(x - cx) - span) < 6);
                    bool exclaim = (Mathf.Abs(x - cx) <= 4) && ((y >= cy - half + 18 && y <= cy + 4) || (y >= cy - half + 9 && y <= cy - half + 14));
                    if ((border || exclaim) && x >= 0 && x < w && y >= 0 && y < h) px[y * w + x] = col;
                }
            }
        }

        private static string[] GlyphRows(char c)
        {
            switch (c)
            {
                case 'C': return new[] { "01110", "10001", "10000", "10000", "10000", "10001", "01110" };
                case 'A': return new[] { "01110", "10001", "10001", "11111", "10001", "10001", "10001" };
                case '-': return new[] { "00000", "00000", "00000", "11111", "00000", "00000", "00000" };
                case '0': return new[] { "01110", "10011", "10101", "10101", "11001", "10001", "01110" };
                case '1': return new[] { "00100", "01100", "00100", "00100", "00100", "00100", "01110" };
                case '2': return new[] { "01110", "10001", "00001", "00110", "01000", "10000", "11111" };
                case '3': return new[] { "11110", "00001", "00001", "01110", "00001", "00001", "11110" };
                case '4': return new[] { "00010", "00110", "01010", "10010", "11111", "00010", "00010" };
                case '5': return new[] { "11111", "10000", "11110", "00001", "00001", "10001", "01110" };
                case '6': return new[] { "01110", "10000", "11110", "10001", "10001", "10001", "01110" };
                case '7': return new[] { "11111", "00001", "00010", "00100", "01000", "01000", "01000" };
                case '8': return new[] { "01110", "10001", "10001", "01110", "10001", "10001", "01110" };
                case '9': return new[] { "01110", "10001", "10001", "01111", "00001", "00010", "01100" };
                default: return new[] { "00000", "00000", "00000", "00000", "00000", "00000", "00000" };
            }
        }

        // Rich industrial grime + vertical condensation rust-drip weathering!
        private static Texture2D CreateGrimeAlbedoTexture(string name, Color baseCol, int seed, float amplitude, float dripAmt)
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
                    float fine = TileNoise(wu * 28f, wv * 28f, 28, 28, seed + 17);
                    float streak = TileNoise(wu * 20f, wv * 3.5f, 20, 4, seed + 53);
                    float drip = GlslSmoothStep(0.66f, 0.90f, streak) * dripAmt;
                    float dirt = GlslSmoothStep(0.28f, 0.78f, large) * 0.70f + fine * 0.30f;
                    float mult = Mathf.Clamp01(1f - amplitude * dirt - drip * 0.45f);
                    float rust = Mathf.Clamp01((large - 0.62f) * 1.4f + drip * 0.85f) * 0.34f;
                    Color c = Color.Lerp(baseCol * mult, new Color(0.22f, 0.13f, 0.07f), rust);
                    px[y * sz + x] = new Color(c.r, c.g, c.b, 1f);
                }
            }
            tex.SetPixels32(px); tex.Apply();
            return tex;
        }

        private static void WriteNormalMap(Texture2D bump, float[] h, int sz, float strength)
        {
            WriteNormalMapRect(bump, h, sz, sz, strength);
        }

        private static void WriteNormalMapRect(Texture2D bump, float[] h, int w, int hgt, float strength)
        {
            var px = new Color32[w * hgt];
            for (int y = 0; y < hgt; y++)
            {
                int ym = (y - 1 + hgt) % hgt, yp = (y + 1) % hgt;
                for (int x = 0; x < w; x++)
                {
                    int xm = (x - 1 + w) % w, xp = (x + 1) % w;
                    float dx = (h[y * w + xp] - h[y * w + xm]) * strength;
                    float dy = (h[yp * w + x] - h[ym * w + x]) * strength;
                    Vector3 n = new Vector3(-dx, -dy, 1f).normalized;
                    px[y * w + x] = new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f);
                }
            }
            bump.SetPixels32(px); bump.Apply();
        }

        private static float EllipDist(float u, float v, float cu, float cv, float rx, float ry)
        {
            float dx = (u - cu) / rx, dy = (v - cv) / ry;
            return Mathf.Sqrt(dx * dx + dy * dy);
        }

        private static float Fbm01(float u, float v, int seed) => Mathf.Clamp01(
            TileNoise(u * 4f, v * 4f, 4, 4, seed) * 0.48f +
            TileNoise(u * 8f, v * 8f, 8, 8, seed + 1) * 0.27f +
            TileNoise(u * 16f, v * 16f, 16, 16, seed + 2) * 0.16f +
            TileNoise(u * 32f, v * 32f, 32, 32, seed + 3) * 0.09f);

        private static float TileNoise(float x, float y, int px, int py, int seed)
        {
            int x0 = Mathf.FloorToInt(x), y0 = Mathf.FloorToInt(y);
            float tx = x - x0; tx = tx * tx * (3f - 2f * tx);
            float ty = y - y0; ty = ty * ty * (3f - 2f * ty);
            int xa = ((x0 % px) + px) % px, xb = ((x0 + 1) % px + px) % px;
            int ya = ((y0 % py) + py) % py, yb = ((y0 + 1) % py + py) % py;
            return Mathf.Lerp(Mathf.Lerp(Hash(xa, ya, seed), Hash(xb, ya, seed), tx),
                              Mathf.Lerp(Hash(xa, yb, seed), Hash(xb, yb, seed), tx), ty);
        }

        private static float Hash(int x, int y, int seed)
        {
            unchecked { uint h = (uint)(x * 374761393 + y * 668265263 + seed * 1442695041); h = (h ^ (h >> 13)) * 1274126177u; h ^= h >> 16; return (h & 0xffff) / 65535f; }
        }

        private static float StableHash01(string value)
        {
            unchecked { uint hash = 2166136261u; foreach (char c in value) { hash ^= c; hash *= 16777619u; } return (hash & 0x00ffffff) / 16777215f; }
        }

        private static Material MakeUrpLit(string name, Color col, float metallic, float smoothness)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = name };
            m.SetColor("_BaseColor", col); m.SetFloat("_Metallic", metallic); m.SetFloat("_Smoothness", smoothness);
            return m;
        }

        private static Material MakeTransparentLit(string name, Color col, float metallic, float smoothness)
        {
            var m = MakeUrpLit(name, col, metallic, smoothness);
            m.SetFloat("_Surface", 1f); m.SetFloat("_Blend", 0f);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.SetOverrideTag("RenderType", "Transparent"); m.renderQueue = (int)RenderQueue.Transparent;
            return m;
        }

        private static Material MakeTransparentUnlit(string name, Color col, Texture2D tex)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { name = name };
            m.SetColor("_BaseColor", col); m.SetTexture("_BaseMap", tex);
            m.SetFloat("_Surface", 1f); m.SetFloat("_Blend", 0f);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f); m.SetFloat("_Cull", 0f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.renderQueue = (int)RenderQueue.Transparent + 10;
            return m;
        }

        private static Material CloneAndScaleEmissive(Material src, float scale)
        {
            if (src == null) return null;
            var copy = new Material(src); ScaleEmissive(copy, scale); return copy;
        }

        private static void ScaleEmissive(Material m, float scale)
        {
            if (m.HasProperty("emissiveFactor")) m.SetColor("emissiveFactor", m.GetColor("emissiveFactor") * scale);
            if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", m.GetColor("_EmissionColor") * scale);
        }

        private static void SetEmissive(Material m, Color col)
        {
            if (m.HasProperty("emissiveFactor")) m.SetColor("emissiveFactor", col);
            if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", col);
        }

        private static bool HasBaseColor(Material m) => m.HasProperty("baseColorFactor") || m.HasProperty("_BaseColor");
        private static Color GetBaseColor(Material m) => m.HasProperty("baseColorFactor") ? m.GetColor("baseColorFactor") : m.GetColor("_BaseColor");
        private static void SetBaseColor(Material m, Color c) { if (m.HasProperty("baseColorFactor")) m.SetColor("baseColorFactor", c); if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c); }
        private static void SetMetallic(Material m, float v) { if (m.HasProperty("metallicFactor")) m.SetFloat("metallicFactor", v); if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", v); }
        private static void SetSmoothness(Material m, float v) { if (m.HasProperty("roughnessFactor")) m.SetFloat("roughnessFactor", 1f - v); if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", v); }

        private static GameObject LoadPrefab(string name)
        {
            string path = "Assets/ValidationContent/GLB/" + name + ".glb";
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null) throw new InvalidDataException("could not load imported GLB prefab: " + path);
            return prefab;
        }

        private static void KeepOnlyNamedBranch(Transform root, string branchName)
        {
            Transform branch = FindRecursive(root, branchName);
            if (branch == null) return;
            foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                bool inside = false; var cur = r.transform;
                while (cur != null) { if (cur == branch) { inside = true; break; } cur = cur.parent; }
                if (!inside) r.enabled = false;
            }
        }

        private static Transform FindRecursive(Transform root, string exactName)
        {
            if (root.name == exactName) return root;
            for (int i = 0; i < root.childCount; i++) { var found = FindRecursive(root.GetChild(i), exactName); if (found != null) return found; }
            return null;
        }

        private static MeshRenderer FindRendererByName(Transform root, string substring)
        {
            string key = substring.ToLowerInvariant();
            foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true))
                if (r.name.ToLowerInvariant().Contains(key)) return r;
            return null;
        }

        private static void LogProjectedBounds(Camera camera, GameObject go, string label)
        {
            if (!ValidationUtility.TryComputeBounds(go, out Bounds b)) return;
            float minX = 1e9f, minY = 1e9f, maxX = -1e9f, maxY = -1e9f;
            for (int xi = 0; xi < 2; xi++)
            for (int yi = 0; yi < 2; yi++)
            for (int zi = 0; zi < 2; zi++)
            {
                Vector3 vp = camera.WorldToViewportPoint(new Vector3(xi == 0 ? b.min.x : b.max.x, yi == 0 ? b.min.y : b.max.y, zi == 0 ? b.min.z : b.max.z));
                minX = Mathf.Min(minX, vp.x); maxX = Mathf.Max(maxX, vp.x);
                minY = Mathf.Min(minY, vp.y); maxY = Mathf.Max(maxY, vp.y);
            }
            Debug.Log($"Reference06 projection {label}: vx=[{minX:0.00},{maxX:0.00}] vy=[{minY:0.00},{maxY:0.00}]");
        }

        private static void RenderVariant(Camera camera, string dir, string name, Vector3 pos, Vector3 target, float fov)
        {
            camera.fieldOfView = fov; camera.transform.position = pos; camera.transform.LookAt(target);
            RenderWide(camera, Path.Combine(dir, name + ".png"));
        }

        private static void RenderWide(Camera camera, string outputPath)
        {
            var rt = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4, name = "reference06_same_angle_rt" };
            rt.Create();
            RenderTexture prevActive = RenderTexture.active, prevTarget = camera.targetTexture;
            try
            {
                camera.targetTexture = rt; camera.Render(); camera.Render(); RenderTexture.active = rt;
                var tex = new Texture2D(Width, Height, TextureFormat.RGB24, false, false);
                tex.ReadPixels(new Rect(0, 0, Width, Height), 0, 0); tex.Apply();
                File.WriteAllBytes(outputPath, tex.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(tex);
            }
            finally
            {
                camera.targetTexture = prevTarget; RenderTexture.active = prevActive;
                rt.Release(); UnityEngine.Object.DestroyImmediate(rt);
            }
        }
    }
}
