using System;
using System.Collections.Generic;
using UnityEngine;
using static DeepOrbitValidation.ValidationSurface;

namespace DeepOrbitValidation
{
    internal enum SemanticMaterialClass
    {
        Unclassified,
        PaintedMetal,
        BareMetal,
        AnodizedMetal,
        PolymerRubber,
        Fabric,
        Glass,
        Foil,
        Insulation,
        EmissiveIndicator
    }

    /// <summary>
    /// Reusable semantic material profile applicator piloted from production/material-audit-001.md.
    /// Maps explicit (assetKey, materialName) slots without mutating imported GLB materials and
    /// preserves native Sculta TEXCOORD_0 + TANGENT UVs whenever present.
    /// </summary>
    internal static class SemanticMaterialProfiles
    {
        private static readonly Dictionary<string, Dictionary<string, SemanticMaterialClass>> Registry =
            new Dictionary<string, Dictionary<string, SemanticMaterialClass>>(StringComparer.OrdinalIgnoreCase)
            {
                ["gf731_hull_shoulder_module"] = new Dictionary<string, SemanticMaterialClass>(StringComparer.OrdinalIgnoreCase)
                {
                    ["shoulder_pressure_backing_dark"] = SemanticMaterialClass.BareMetal,
                    ["shoulder_longitudinal_rib_dark"] = SemanticMaterialClass.BareMetal,
                    ["shoulder_end_rib_dark"] = SemanticMaterialClass.BareMetal,
                    ["shoulder_panel_ivory"] = SemanticMaterialClass.PaintedMetal,
                    ["shoulder_panel_warm_ivory"] = SemanticMaterialClass.PaintedMetal,
                    ["shoulder_identity_band_ochre"] = SemanticMaterialClass.PaintedMetal,
                    ["shoulder_identity_edge_dark"] = SemanticMaterialClass.PaintedMetal,
                    ["shoulder_vent_frame_dark"] = SemanticMaterialClass.AnodizedMetal,
                    ["shoulder_vent_backing_black"] = SemanticMaterialClass.BareMetal,
                    ["shoulder_vent_louvre_worn"] = SemanticMaterialClass.BareMetal,
                    ["shoulder_fastener_bright"] = SemanticMaterialClass.BareMetal,
                },
                ["eva_tether_carabiner"] = new Dictionary<string, SemanticMaterialClass>(StringComparer.OrdinalIgnoreCase)
                {
                    ["tether_carabiner_steel"] = SemanticMaterialClass.BareMetal,
                    ["tether_gate_anodized"] = SemanticMaterialClass.AnodizedMetal,
                    ["tether_fastener_steel"] = SemanticMaterialClass.BareMetal,
                    ["tether_ferrule_steel"] = SemanticMaterialClass.BareMetal,
                    ["tether_cord_ivory"] = SemanticMaterialClass.Fabric,
                    ["tether_band_orange"] = SemanticMaterialClass.Fabric,
                },
                ["eva_datapad"] = new Dictionary<string, SemanticMaterialClass>(StringComparer.OrdinalIgnoreCase)
                {
                    ["datapad_chassis_anodized"] = SemanticMaterialClass.AnodizedMetal,
                    ["datapad_bezel_dark"] = SemanticMaterialClass.AnodizedMetal,
                    ["datapad_bumper_rubber"] = SemanticMaterialClass.PolymerRubber,
                    ["datapad_fastener_steel"] = SemanticMaterialClass.BareMetal,
                    ["datapad_screen_emissive"] = SemanticMaterialClass.EmissiveIndicator,
                    ["datapad_led_amber"] = SemanticMaterialClass.EmissiveIndicator,
                    ["datapad_led_green"] = SemanticMaterialClass.EmissiveIndicator,
                },
            };

        private sealed class ProfileTextures
        {
            public Texture2D PaintedGrimeAlb;
            public Texture2D PaintedGrimeNrm;
            public Texture2D BrushedMetalAlb;
            public Texture2D BrushedMetalNrm;
            public Texture2D FabricAlb;
            public Texture2D FabricNrm;
            public Texture2D RubberAlb;
            public Texture2D RubberNrm;
            public Texture2D CrinkledFoilNrm;
        }

        private static ProfileTextures BuildTextures()
        {
            return new ProfileTextures
            {
                // Seamless non-paneled paint wear so native Sculta bevels and seams stay authoritative.
                PaintedGrimeAlb = ValidationMaterials.CreateWeatheredPaintAlbedo(
                    512, new Color(0.95f, 0.94f, 0.92f), new Color(0.48f, 0.45f, 0.41f), 4127, 0.42f),
                PaintedGrimeNrm = ValidationMaterials.CreateWeatheredNormal(512, 4127, 0.65f),
                BrushedMetalAlb = ValidationMaterials.CreateBrushedMetalAlbedo(
                    512, new Color(0.86f, 0.88f, 0.90f), new Color(0.46f, 0.49f, 0.52f), 5107),
                BrushedMetalNrm = ValidationMaterials.CreateBrushedNormal(512, 5107, 1.0f),
                FabricAlb = ValidationMaterials.CreateWovenFabricAlbedo(
                    512, new Color(0.96f, 0.94f, 0.90f), new Color(0.68f, 0.65f, 0.60f), 6131),
                FabricNrm = ValidationMaterials.CreateWovenNormal(512, 1.1f),
                RubberAlb = ValidationProceduralAgingUtility.CreateGrimeTexture("semantic_rubber_albedo", 7109, 0.22f),
                RubberNrm = ValidationMaterials.CreateWeatheredNormal(256, 7109, 1.2f),
                CrinkledFoilNrm = ValidationMaterials.CreateCrinkledFoilNormal(512, 9133, 1.55f),
            };
        }

        internal static void RegisterAsset(string assetKey, Dictionary<string, SemanticMaterialClass> table)
        {
            if (string.IsNullOrEmpty(assetKey))
                throw new ArgumentException("Asset key cannot be empty.", nameof(assetKey));
            if (table == null)
                throw new ArgumentNullException(nameof(table));
            Registry[assetKey] = new Dictionary<string, SemanticMaterialClass>(table, StringComparer.OrdinalIgnoreCase);
        }

        internal static void ApplyToHierarchy(GameObject root, string assetKey, bool preserveAuthoredUvs = true)
        {
            if (!Registry.TryGetValue(assetKey, out var table))
            {
                Debug.LogWarning($"SemanticMaterialProfiles: no explicit slot table for asset '{assetKey}'");
                return;
            }
            ApplyWithTable(root, assetKey, table, preserveAuthoredUvs);
        }

        internal static void ApplyWithTable(
            GameObject root,
            string assetKey,
            Dictionary<string, SemanticMaterialClass> table,
            bool preserveAuthoredUvs = true)
        {
            if (table == null)
                throw new ArgumentNullException(nameof(table));

            var textures = BuildTextures();
            var cache = new Dictionary<(Material src, SemanticMaterialClass cls), Material>();
            var boxUv = new BoxProjection();
            var unclassifiedNames = new HashSet<string>();

            int classified = 0;
            int unclassified = 0;
            int authoredUvPreserved = 0;
            int boxUvFallback = 0;

            foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (!r.enabled) continue;
                var filter = r.GetComponent<MeshFilter>();
                Mesh mesh = filter != null ? filter.sharedMesh : null;
                bool hasAuthoredUv = preserveAuthoredUvs && mesh != null && HasValidUv0(mesh);

                var srcMats = r.sharedMaterials;
                var dstMats = new Material[srcMats.Length];
                bool anyReplaced = false;

                for (int i = 0; i < srcMats.Length; i++)
                {
                    Material src = srcMats[i];
                    dstMats[i] = src;
                    if (src == null) continue;

                    string slotName = CleanMaterialName(src.name);
                    if (!table.TryGetValue(slotName, out SemanticMaterialClass cls))
                    {
                        unclassified++;
                        unclassifiedNames.Add(slotName);
                        continue;
                    }

                    classified++;
                    if (cls == SemanticMaterialClass.Unclassified)
                        continue;

                    var key = (src, cls);
                    if (!cache.TryGetValue(key, out Material variant))
                    {
                        variant = BuildVariant(src, cls, textures, slotName);
                        cache[key] = variant;
                    }
                    dstMats[i] = variant;
                    anyReplaced = true;
                }

                if (anyReplaced)
                    r.sharedMaterials = dstMats;

                if (hasAuthoredUv)
                    authoredUvPreserved++;
                else if (mesh != null)
                {
                    boxUv.ApplyLocal(r, assetKey == "gf731_hull_shoulder_module" ? 0.36f : 1.8f);
                    boxUvFallback++;
                }
            }

            string extra = unclassifiedNames.Count > 0
                ? " unclassified_names=[" + string.Join(",", unclassifiedNames) + "]"
                : "";
            Debug.Log(
                $"SemanticMaterialProfiles '{assetKey}': classified={classified} unclassified={unclassified} " +
                $"variants={cache.Count} authoredUvPreserved={authoredUvPreserved} boxUvFallback={boxUvFallback}{extra}");
        }

        private static Material BuildVariant(
            Material src,
            SemanticMaterialClass cls,
            ProfileTextures tex,
            string slotName)
        {
            var m = new Material(src) { name = slotName + "_" + cls };
            Color baseCol = ReadBaseColor(src, Color.white);
            Vector2 scale = Vector2.one;
            Vector2 offset = Vector2.zero;
            Vector4 st = new Vector4(1f, 1f, 0f, 0f);

            switch (cls)
            {
                case SemanticMaterialClass.PaintedMetal:
                {
                    Color.RGBToHSV(baseCol, out float h, out float s, out float v);
                    bool ochre = slotName.Contains("ochre") || slotName.Contains("identity_band");
                    Color tinted = Color.HSVToRGB(ochre ? Mathf.Repeat(h + 0.012f, 1f) : h, s * 0.88f, v * 0.94f);
                    tinted.a = baseCol.a;
                    SetBaseColor(m, tinted);
                    SetMetallic(m, Mathf.Min(ReadMetallic(src, 0.2f), 0.26f));
                    SetSmoothness(m, ochre ? 0.28f : 0.30f);
                    m.EnableKeyword("_TEXTURE_TRANSFORM");
                    BindGltfTexture(m, "baseColorTexture", tex.PaintedGrimeAlb, scale, offset, st);
                    BindGltfTexture(m, "normalTexture", tex.PaintedGrimeNrm, scale, offset, st);
                    SetFloatIfPresent(m, "normalTexture_scale", ochre ? 0.42f : 0.52f);
                    break;
                }
                case SemanticMaterialClass.BareMetal:
                {
                    SetBaseColor(m, baseCol);
                    SetMetallic(m, Mathf.Clamp(ReadMetallic(src, 0.82f), 0.72f, 0.94f));
                    SetSmoothness(m, Mathf.Clamp(ReadSmoothness(src, 0.58f), 0.36f, 0.74f));
                    m.EnableKeyword("_TEXTURE_TRANSFORM");
                    BindGltfTexture(m, "baseColorTexture", tex.BrushedMetalAlb, scale, offset, st);
                    BindGltfTexture(m, "normalTexture", tex.BrushedMetalNrm, scale, offset, st);
                    SetFloatIfPresent(m, "normalTexture_scale", 0.55f);
                    break;
                }
                case SemanticMaterialClass.AnodizedMetal:
                {
                    SetBaseColor(m, baseCol);
                    SetMetallic(m, Mathf.Clamp(ReadMetallic(src, 0.70f), 0.58f, 0.82f));
                    SetSmoothness(m, Mathf.Clamp(ReadSmoothness(src, 0.52f), 0.38f, 0.64f));
                    m.EnableKeyword("_TEXTURE_TRANSFORM");
                    BindGltfTexture(m, "baseColorTexture", tex.BrushedMetalAlb, new Vector2(2f, 2f), offset, new Vector4(2f, 2f, 0f, 0f));
                    BindGltfTexture(m, "normalTexture", tex.BrushedMetalNrm, new Vector2(2f, 2f), offset, new Vector4(2f, 2f, 0f, 0f));
                    SetFloatIfPresent(m, "normalTexture_scale", 0.35f);
                    break;
                }
                case SemanticMaterialClass.PolymerRubber:
                {
                    SetBaseColor(m, baseCol);
                    SetMetallic(m, 0.02f);
                    SetSmoothness(m, 0.16f);
                    m.EnableKeyword("_TEXTURE_TRANSFORM");
                    BindGltfTexture(m, "baseColorTexture", tex.RubberAlb, new Vector2(2f, 2f), offset, new Vector4(2f, 2f, 0f, 0f));
                    BindGltfTexture(m, "normalTexture", tex.RubberNrm, new Vector2(2f, 2f), offset, new Vector4(2f, 2f, 0f, 0f));
                    SetFloatIfPresent(m, "normalTexture_scale", 0.45f);
                    break;
                }
                case SemanticMaterialClass.Fabric:
                {
                    SetBaseColor(m, baseCol);
                    SetMetallic(m, 0.0f);
                    SetSmoothness(m, 0.12f);
                    Vector2 fs = new Vector2(4f, 4f);
                    Vector4 fst = new Vector4(4f, 4f, 0f, 0f);
                    m.EnableKeyword("_TEXTURE_TRANSFORM");
                    BindGltfTexture(m, "baseColorTexture", tex.FabricAlb, fs, offset, fst);
                    BindGltfTexture(m, "normalTexture", tex.FabricNrm, fs, offset, fst);
                    SetFloatIfPresent(m, "normalTexture_scale", 0.65f);
                    break;
                }
                case SemanticMaterialClass.EmissiveIndicator:
                {
                    // Preserve authored emissive hues and intensity.
                    break;
                }
                case SemanticMaterialClass.Glass:
                {
                    Color glassCol = new Color(baseCol.r, baseCol.g, baseCol.b, Mathf.Clamp(baseCol.a, 0.08f, 0.28f));
                    m = MakeTransparentLit(slotName + "_Glass", glassCol, 0.0f, 0.92f);
                    break;
                }
                case SemanticMaterialClass.Foil:
                {
                    SetBaseColor(m, baseCol);
                    SetMetallic(m, 0.90f);
                    SetSmoothness(m, 0.78f);
                    Vector2 foilScale = new Vector2(2.5f, 2.5f);
                    Vector4 foilSt = new Vector4(2.5f, 2.5f, 0f, 0f);
                    m.EnableKeyword("_TEXTURE_TRANSFORM");
                    BindGltfTexture(m, "normalTexture", tex.CrinkledFoilNrm, foilScale, offset, foilSt);
                    SetFloatIfPresent(m, "normalTexture_scale", 0.85f);
                    break;
                }
                case SemanticMaterialClass.Insulation:
                {
                    SetBaseColor(m, baseCol);
                    SetMetallic(m, 0.0f);
                    SetSmoothness(m, 0.10f);
                    Vector2 insScale = new Vector2(3.5f, 3.5f);
                    Vector4 insSt = new Vector4(3.5f, 3.5f, 0f, 0f);
                    m.EnableKeyword("_TEXTURE_TRANSFORM");
                    BindGltfTexture(m, "baseColorTexture", tex.FabricAlb, insScale, offset, insSt);
                    BindGltfTexture(m, "normalTexture", tex.FabricNrm, insScale, offset, insSt);
                    SetFloatIfPresent(m, "normalTexture_scale", 0.55f);
                    break;
                }
            }
            return m;
        }

        private static string CleanMaterialName(string raw)
        {
            string n = raw.Trim();
            const string suffix = " (Instance)";
            if (n.EndsWith(suffix, StringComparison.Ordinal))
                n = n.Substring(0, n.Length - suffix.Length);
            return n;
        }

        private static bool HasValidUv0(Mesh mesh)
        {
            var uvs = mesh.uv;
            if (uvs == null || uvs.Length != mesh.vertexCount) return false;
            for (int i = 0; i < uvs.Length; i++)
                if (uvs[i].sqrMagnitude > 1e-8f) return true;
            return false;
        }
    }
}
