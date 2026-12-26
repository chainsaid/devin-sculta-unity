using System;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

namespace DeepOrbitValidation
{
    /// <summary>
    /// Reusable mounts combining pinned SharedEvaHands, pose variants, and cross-scene Sculta tools.
    /// Does not modify the pinned EVA hand kit files.
    /// </summary>
    internal static class SharedEvaTools
    {
        internal static GameObject MountHandPose(
            string assetName,
            string sideLabel,
            Transform parent,
            Vector3 target,
            Quaternion rotation,
            Vector3? gripOffset = null)
        {
            if (parent != null && (parent.lossyScale - Vector3.one).sqrMagnitude > 1e-8f)
                throw new ArgumentException("Use a unit-scale parent for the EVA hand pose.", nameof(parent));

            var prefab = ValidationUtility.LoadPrefab(assetName);
            Vector3 offset = gripOffset ?? Vector3.zero;
            Vector3 wrist = target - rotation * offset;

            // Bind at identity so scene rotation never changes world-bounds UV buckets.
            var instance = UnityEngine.Object.Instantiate(prefab, Vector3.zero, Quaternion.identity);
            try
            {
                instance.name = assetName + "_instance";
                new EvaHandMaterials().Apply(instance, offset, sideLabel);
                instance.transform.SetParent(parent, false);
                instance.transform.SetPositionAndRotation(wrist, rotation);
                return instance;
            }
            catch
            {
                UnityEngine.Object.DestroyImmediate(instance);
                throw;
            }
        }

        internal static GameObject MountRailTether(
            Transform parent,
            Vector3 railClipWorldPos,
            Quaternion railFrame)
        {
            if (parent != null && (parent.lossyScale - Vector3.one).sqrMagnitude > 1e-8f)
                throw new ArgumentException("Use a unit-scale parent for the EVA tether.", nameof(parent));

            var prefab = ValidationUtility.LoadPrefab("eva_tether_carabiner");
            var instance = UnityEngine.Object.Instantiate(prefab, parent, false);
            instance.name = "eva_tether_carabiner_instance";
            instance.transform.SetPositionAndRotation(railClipWorldPos, railFrame);
            SemanticMaterialProfiles.ApplyToHierarchy(instance, "eva_tether_carabiner");
            return instance;
        }

        internal static GameObject MountDatapad(
            Transform parent,
            Vector3 worldPos,
            Quaternion worldRot)
        {
            if (parent != null && (parent.lossyScale - Vector3.one).sqrMagnitude > 1e-8f)
                throw new ArgumentException("Use a unit-scale parent for the EVA datapad.", nameof(parent));

            var prefab = ValidationUtility.LoadPrefab("eva_datapad");
            var instance = UnityEngine.Object.Instantiate(prefab, parent, false);
            instance.name = "eva_datapad_instance";
            instance.transform.SetPositionAndRotation(worldPos, worldRot);
            SemanticMaterialProfiles.ApplyToHierarchy(instance, "eva_datapad");
            ApplyDatapadSchematicScreen(instance);
            return instance;
        }

        private static void ApplyDatapadSchematicScreen(GameObject datapad)
        {
            Texture2D screenTex = CreateHabitatRingSchematicTexture(512, 720);
            foreach (var r in datapad.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (!r.name.ToLowerInvariant().Contains("screen_glass"))
                    continue;

                // Remap the front (+Z local in Unity LH, from Sculta -Y) face cleanly to [0,1]^2
                // so the orbital schematic displays upright and uncropped while keeping side edges clean.
                var filter = r.GetComponent<MeshFilter>();
                if (filter != null && filter.sharedMesh != null)
                {
                    var mesh = UnityEngine.Object.Instantiate(filter.sharedMesh);
                    mesh.name = filter.sharedMesh.name + "_screen_uv";
                    var verts = mesh.vertices;
                    var norms = mesh.normals;
                    Bounds b = mesh.bounds;
                    var uv = new Vector2[verts.Length];
                    for (int i = 0; i < verts.Length; i++)
                    {
                        Vector3 n = i < norms.Length ? norms[i] : Vector3.forward;
                        if (n.z > 0.5f)
                        {
                            float u = 1f - Mathf.InverseLerp(b.min.x, b.max.x, verts[i].x);
                            float v = Mathf.InverseLerp(b.min.y, b.max.y, verts[i].y);
                            uv[i] = new Vector2(u, v);
                        }
                        else
                        {
                            uv[i] = new Vector2(0.02f, 0.02f);
                        }
                    }
                    mesh.uv = uv;
                    filter.sharedMesh = mesh;
                }

                var mat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "datapad_screen_ui_mat" };
                mat.SetTexture("_BaseMap", screenTex);
                mat.SetColor("_BaseColor", new Color(0.18f, 0.14f, 0.08f, 1f));
                mat.SetFloat("_Metallic", 0.0f);
                mat.SetFloat("_Smoothness", 0.88f);
                mat.EnableKeyword("_EMISSION");
                mat.SetTexture("_EmissionMap", screenTex);
                mat.SetColor("_EmissionColor", new Color(1.05f, 0.72f, 0.24f, 1f));
                r.sharedMaterial = mat;
                r.shadowCastingMode = ShadowCastingMode.Off;
            }
        }

        private static Texture2D CreateHabitatRingSchematicTexture(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, true, false)
            {
                name = "datapad_habitat_ring_schematic",
                wrapMode = TextureWrapMode.Clamp,
                anisoLevel = 4
            };
            var px = new Color32[w * h];
            Color bg = new Color(0.03f, 0.025f, 0.015f);
            Color amber = new Color(1.0f, 0.68f, 0.18f);
            Color dim = new Color(0.45f, 0.28f, 0.07f);

            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float u = x / (float)(w - 1);
                float v = y / (float)(h - 1);
                Color c = bg;

                // Fine blueprint grid.
                if (x % 32 == 0 || y % 32 == 0) c += dim * 0.22f;
                // Border & header/footer bars.
                if (x < 16 || x > w - 17 || y < 16 || y > h - 17) c = amber * 0.72f;
                else if (y > h - 72 && y < h - 66) c = amber * 0.82f;
                else if (y > 92 && y < 98) c = amber * 0.75f;
                else if (y > h - 54 && y < h - 34 && x > 32 && x < 240)
                    c = ((x / 18) % 2 == 0) ? amber * 0.85f : bg;
                else if (y > 38 && y < 74 && x > 32 && x < w - 32 && (x / 24) % 3 != 0)
                    c = dim * 0.90f;

                // Tilted double-ring orbital schematic matching references/05-Habitat-Ring.png.
                float dx = (u - 0.50f) * 2.0f;
                float dy = (v - 0.50f) * 2.0f * (h / (float)w);
                float rx = dx * 0.86f - dy * 0.51f;
                float ry = (dx * 0.51f + dy * 0.86f) * 1.48f;
                float r = Mathf.Sqrt(rx * rx + ry * ry);
                float ringOuter = Mathf.Exp(-Mathf.Pow((r - 0.72f) / 0.022f, 2f));
                float ringInner = Mathf.Exp(-Mathf.Pow((r - 0.56f) / 0.018f, 2f));
                float hub = Mathf.Exp(-Mathf.Pow((r - 0.09f) / 0.018f, 2f));
                float ang = Mathf.Atan2(ry, rx);
                float spokes = (r > 0.08f && r < 0.73f)
                    ? Mathf.Pow(Mathf.Abs(Mathf.Cos(ang * 3f)), 240f) : 0f;
                float sectorTick = (r > 0.56f && r < 0.72f)
                    ? Mathf.Pow(Mathf.Abs(Mathf.Cos(ang * 12f)), 180f) * 0.75f : 0f;
                float spine = (Mathf.Abs(ry) < 0.012f && Mathf.Abs(rx) < 0.84f) ? 0.8f : 0f;
                float line = Mathf.Clamp01(ringOuter + ringInner * 0.9f + hub + spokes * 0.85f + sectorTick + spine);
                c = Color.Lerp(c, amber, line);

                // Subtle CRT scanlines.
                if (y % 4 == 0) c *= 0.86f;
                px[y * w + x] = new Color(Mathf.Clamp01(c.r), Mathf.Clamp01(c.g), Mathf.Clamp01(c.b), 1f);
            }
            tex.SetPixels32(px);
            tex.Apply(true, false);
            return tex;
        }

        internal static GameObject MountTacticalFlashlight(
            Transform parent,
            Transform cameraTransform,
            Vector3 worldPos,
            Vector3 aimWorld,
            GameObject flashlightPrefab,
            Shader beamShader,
            string rigName = "tactical_flashlight_hand_rig",
            string handName = "shared_eva_right_hand_flashlight_grip")
        {
            var rig = new GameObject(rigName);
            rig.transform.SetParent(parent, false);
            rig.transform.position = worldPos;
            rig.transform.rotation = Quaternion.LookRotation((aimWorld - worldPos).normalized, cameraTransform.up);

            var flash = UnityEngine.Object.Instantiate(flashlightPrefab, Vector3.zero, Quaternion.identity, rig.transform);
            flash.name = "tactical_flashlight";
            flash.transform.localPosition = Vector3.zero;
            flash.transform.localRotation = Quaternion.identity;

            // Shared immutable EVA right hand grips the existing flashlight barrel. Hand-local
            // -X is the lens direction; only the whole-hand rigid pose is scene-specific.
            Quaternion sharedHandRotation = BuildSharedFlashlightHandRotation(rig.transform);
            Vector3 sharedGripCenter = rig.transform.position + rig.transform.forward * -0.015f;
            var sharedHand = new SharedEvaHands().AtGrip(
                EvaHand.Right,
                rig.transform,
                sharedGripCenter,
                sharedHandRotation);
            sharedHand.name = handName;

            foreach (var r in flash.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (r.name.ToLowerInvariant().Contains("emitter_lens"))
                {
                    var m = new Material(r.sharedMaterial);
                    ValidationSurface.SetBaseColor(m, new Color(1f, 0.98f, 0.92f, 1f));
                    ValidationSurface.SetEmissive(m, new Color(1.0f, 0.96f, 0.88f) * 6.5f);
                    r.sharedMaterial = m;
                }
                r.shadowCastingMode = ShadowCastingMode.Off;
            }

            // Dual Fresnel-softened volumetric beam cones + soft camera-facing ribbons.
            var noiseTex = ValidationVolumetrics.CreateBeamNoiseTexture();
            ValidationVolumetrics.CreateVolumetricBeamCone(rig.transform, "beam_outer_scatter", beamShader, noiseTex, 0.032f, 0.48f, 3.55f, 1.85f, 0.86f, 0.88f, new Color(0.93f, 0.96f, 1.0f));
            ValidationVolumetrics.CreateVolumetricBeamCone(rig.transform, "beam_inner_core", beamShader, noiseTex, 0.026f, 0.22f, 2.75f, 2.25f, 1.02f, 1.35f, new Color(1.0f, 0.98f, 0.92f));
            ValidationVolumetrics.CreateBeamRibbon(rig.transform, cameraTransform, "beam_outer_soft_ribbon", 2.95f, 0.060f, 0.58f, 0.30f, new Color(0.76f, 0.84f, 0.94f));
            ValidationVolumetrics.CreateBeamRibbon(rig.transform, cameraTransform, "beam_inner_crisp_ribbon", 2.70f, 0.040f, 0.34f, 0.62f, new Color(1.0f, 0.98f, 0.90f));

            // Incandescent lens muzzle glow quad right in front of bezel lip.
            var flare = GameObject.CreatePrimitive(PrimitiveType.Quad);
            flare.name = "flashlight_lens_flare";
            flare.transform.SetParent(rig.transform, false);
            Vector3 flarePos = rig.transform.TransformPoint(new Vector3(0f, 0f, 0.118f));
            flare.transform.position = flarePos;
            flare.transform.rotation = Quaternion.LookRotation(flarePos - cameraTransform.position, Vector3.up);
            flare.transform.localScale = new Vector3(0.19f, 0.19f, 1f);
            var flareMr = flare.GetComponent<MeshRenderer>();
            flareMr.sharedMaterial = ValidationVolumetrics.BuildLensFlareMaterial();
            flareMr.shadowCastingMode = ShadowCastingMode.Off;
            flareMr.receiveShadows = false;
            UnityEngine.Object.DestroyImmediate(flare.GetComponent<Collider>());

            return rig;
        }

        private static Quaternion BuildSharedFlashlightHandRotation(Transform rig)
        {
            // The shared right hand's grip axis is local +X and the flashlight lens must face -X.
            // Roll 140 degrees about that barrel axis so wrist-to-fingers points up/left on screen
            // while the forearm recedes down/right and the dorsal glove remains camera-visible.
            Vector3 xHand = -rig.forward;
            Vector3 zHand = rig.right * Mathf.Cos(140f * Mathf.Deg2Rad)
                          + rig.up * Mathf.Sin(140f * Mathf.Deg2Rad);
            zHand -= xHand * Vector3.Dot(zHand, xHand);
            zHand.Normalize();
            Vector3 yHand = Vector3.Cross(zHand, xHand).normalized;
            return Quaternion.LookRotation(zHand, yHand);
        }
    }
}
