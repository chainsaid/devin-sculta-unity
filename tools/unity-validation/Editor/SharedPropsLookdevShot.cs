using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

namespace DeepOrbitValidation
{
    /// <summary>
    /// Standalone lookdev harness for newly authored shared EVA hand poses, tether carabiner,
    /// handheld datapad, and the native-UV SemanticMaterialProfiles pilot on gf731_hull_shoulder_module.
    /// </summary>
    public static class SharedPropsLookdevShot
    {
        private const int Width = 1400;
        private const int Height = 900;

        public static void RenderSharedPropsLookdev() => ReferenceShot.RunLookdev("SharedPropsLookdev", Execute);

        private static void Execute(GameObject root, string outDir)
        {
            ReferenceLookdev.ConfigureUrp(24f);
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.14f, 0.16f, 0.20f, 1f);
            RenderSettings.fog = false;

            var profile = ReferenceLookdev.CreateProfile(root, "shared_props", priority: 20f,
                exposure: 0.25f, contrast: 10f, saturation: -4f);
            ReferenceLookdev.AddBloom(profile, threshold: 0.95f, intensity: 0.30f, scatter: 0.50f);

            var key = ValidationUtility.AddDirectionalLight(root, "props_key_sun",
                Quaternion.Euler(34f, -38f, 0f), new Color(1.0f, 0.95f, 0.88f), 2.1f,
                shadows: true, shadowStrength: 0.82f);
            RenderSettings.sun = key;
            ValidationUtility.AddDirectionalLight(root, "props_cool_fill",
                Quaternion.Euler(18f, 138f, 0f), new Color(0.45f, 0.68f, 1.0f), 0.72f);
            ValidationUtility.AddDirectionalLight(root, "props_back_rim",
                Quaternion.Euler(-12f, 180f, 0f), new Color(0.86f, 0.90f, 0.98f), 0.48f);

            var cam = ReferenceShot.CreateCamera(root, "shared_props_camera", 0.01f, 80f,
                new Color(0.035f, 0.042f, 0.055f, 1f));

            // 1. Open zero-G reaching right hand
            var openRoot = new GameObject("stage_open_right");
            openRoot.transform.SetParent(root.transform, false);
            SharedEvaTools.MountHandPose("eva_gloved_hand_open_right", "RIGHT", openRoot.transform,
                Vector3.zero, Quaternion.Euler(-16f, 24f, -14f));
            ReferenceShot.Diagnostic(cam, outDir, "shared_props_hand_open_right",
                new Vector3(-0.22f, 0.14f, -0.26f), new Vector3(0.02f, -0.01f, 0.07f), 42f, Width, Height);
            openRoot.SetActive(false);

            // 2. Closed 4-finger power-grip right hand
            var gripRoot = new GameObject("stage_grip_right");
            gripRoot.transform.SetParent(root.transform, false);
            SharedEvaTools.MountHandPose("eva_gloved_hand_grip_right", "RIGHT", gripRoot.transform,
                Vector3.zero, Quaternion.Euler(0f, -18f, 0f), SharedEvaHands.LeftRailCenter);
            // Reference bar through grip center
            var bar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            bar.name = "grip_witness_bar";
            bar.transform.SetParent(gripRoot.transform, false);
            bar.transform.position = Vector3.zero;
            bar.transform.rotation = Quaternion.Euler(0f, -18f, 90f);
            bar.transform.localScale = new Vector3(0.042f, 0.18f, 0.042f);
            bar.GetComponent<MeshRenderer>().sharedMaterial = ValidationUtility.MakeMaterial(
                "witness_yellow_bar", new Color(0.86f, 0.62f, 0.16f), 0.25f, 0.44f);
            ReferenceShot.Diagnostic(cam, outDir, "shared_props_hand_grip_right",
                new Vector3(0.24f, 0.16f, -0.28f), new Vector3(0.0f, -0.01f, -0.03f), 42f, Width, Height);
            gripRoot.SetActive(false);

            // 3. EVA safety carabiner + orange-banded braided tether line
            var tetherRoot = new GameObject("stage_tether");
            tetherRoot.transform.SetParent(root.transform, false);
            var rail = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            rail.transform.SetParent(tetherRoot.transform, false);
            rail.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
            rail.transform.localScale = new Vector3(0.044f, 0.24f, 0.044f);
            rail.GetComponent<MeshRenderer>().sharedMaterial = ValidationUtility.MakeMaterial(
                "rail_yellow", new Color(0.86f, 0.62f, 0.16f), 0.28f, 0.42f);
            SharedEvaTools.MountRailTether(tetherRoot.transform, Vector3.zero, Quaternion.identity);
            ReferenceShot.Diagnostic(cam, outDir, "shared_props_tether_carabiner",
                new Vector3(-0.34f, 0.14f, -0.32f), new Vector3(0.02f, -0.02f, 0.26f), 44f, Width, Height);
            tetherRoot.SetActive(false);

            // 4. Ruggedized handheld EVA datapad with native-UV orbital schematic
            var padRoot = new GameObject("stage_datapad");
            padRoot.transform.SetParent(root.transform, false);
            SharedEvaTools.MountDatapad(padRoot.transform, Vector3.zero, Quaternion.Euler(-8f, 162f, 0f));
            ReferenceShot.Diagnostic(cam, outDir, "shared_props_datapad",
                new Vector3(-0.08f, 0.04f, -0.38f), Vector3.zero, 42f, Width, Height);
            padRoot.SetActive(false);

            // 5. Native-UV SemanticMaterialProfiles pilot on curved gf731_hull_shoulder_module
            var pilotRoot = new GameObject("stage_semantic_uv_pilot");
            pilotRoot.transform.SetParent(root.transform, false);
            var shoulderPrefab = ValidationUtility.LoadPrefab("gf731_hull_shoulder_module");
            var shoulder = Object.Instantiate(shoulderPrefab, pilotRoot.transform, false);
            shoulder.name = "gf731_hull_shoulder_module_pilot";
            SemanticMaterialProfiles.ApplyToHierarchy(shoulder, "gf731_hull_shoulder_module", preserveAuthoredUvs: true);
            ValidationUtility.TryComputeBounds(shoulder, out Bounds b);
            ReferenceShot.Diagnostic(cam, outDir, "shared_props_semantic_uv_pilot",
                b.center + new Vector3(-2.6f, 0.55f, 4.9f), b.center, 46f, Width, Height);
        }
    }
}
