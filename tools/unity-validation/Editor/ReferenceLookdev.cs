using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace DeepOrbitValidation
{
    internal static class ReferenceLookdev
    {
        internal static UniversalRenderPipelineAsset ConfigureUrp(
            float shadowDistance,
            float? depthBias = null,
            float? normalBias = null)
        {
            PlayerSettings.colorSpace = ColorSpace.Linear;
            int pcQuality = Array.IndexOf(QualitySettings.names, "PC");
            if (pcQuality >= 0)
                QualitySettings.SetQualityLevel(pcQuality, true);

            var urpAsset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(
                "Assets/SourceFiles/Settings/PC_RPAsset.asset");
            if (urpAsset != null)
            {
                GraphicsSettings.defaultRenderPipeline = urpAsset;
                QualitySettings.renderPipeline = urpAsset;
                urpAsset.shadowDistance = shadowDistance;
                if (depthBias.HasValue) urpAsset.shadowDepthBias = depthBias.Value;
                if (normalBias.HasValue) urpAsset.shadowNormalBias = normalBias.Value;
                urpAsset.supportsHDR = true;
            }
            return urpAsset;
        }

        // Scene-specific grading (split toning, lift/gamma/gain) stays with the scene.
        internal static VolumeProfile CreateProfile(GameObject root, string name, float priority,
            float exposure, float contrast, float saturation)
        {
            var go = new GameObject(name + "_post_volume");
            go.transform.SetParent(root.transform, false);
            var volume = go.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = priority;
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            profile.name = name + "_lookdev_profile";
            volume.sharedProfile = profile;

            profile.Add<Tonemapping>(true).mode.value = TonemappingMode.ACES;
            var color = profile.Add<ColorAdjustments>(true);
            color.postExposure.value = exposure;
            color.contrast.value = contrast;
            color.saturation.value = saturation;

            return profile;
        }

        internal static void AddBloom(VolumeProfile profile, float threshold, float intensity, float scatter,
            bool highQuality = true)
        {
            var bloom = profile.Add<Bloom>(true);
            bloom.threshold.value = threshold;
            bloom.intensity.value = intensity;
            bloom.scatter.value = scatter;
            bloom.highQualityFiltering.value = highQuality;
        }

        internal static void AddFilm(VolumeProfile profile, float vignetteIntensity, float vignetteSmoothness,
            float grainIntensity, float centerY = 0.5f, float grainResponse = 0.85f)
        {
            var vignette = profile.Add<Vignette>(true);
            vignette.center.value = new Vector2(0.5f, centerY);
            vignette.intensity.value = vignetteIntensity;
            vignette.smoothness.value = vignetteSmoothness;

            var grain = profile.Add<FilmGrain>(true);
            grain.type.value = FilmGrainLookup.Thin1;
            grain.intensity.value = grainIntensity;
            grain.response.value = grainResponse;
        }

        internal static Cubemap ReflectionMap(string name, int size, Func<Vector3, Color> sample)
        {
            var cube = new Cubemap(size, TextureFormat.RGBAHalf, true) { name = name };
            var pixels = new Color[size * size];
            for (int face = 0; face < 6; face++)
            {
                for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float u = (x + 0.5f) / size * 2f - 1f;
                    float v = (y + 0.5f) / size * 2f - 1f;
                    Vector3 direction = (CubemapFace)face switch
                    {
                        CubemapFace.PositiveX => new Vector3(1, -v, -u),
                        CubemapFace.NegativeX => new Vector3(-1, -v, u),
                        CubemapFace.PositiveY => new Vector3(u, 1, v),
                        CubemapFace.NegativeY => new Vector3(u, -1, -v),
                        CubemapFace.PositiveZ => new Vector3(u, -v, 1),
                        _ => new Vector3(-u, -v, -1)
                    };
                    pixels[y * size + x] = sample(direction.normalized);
                }
                cube.SetPixels(pixels, (CubemapFace)face);
            }
            cube.Apply(true, false);
            return cube;
        }
    }
}
