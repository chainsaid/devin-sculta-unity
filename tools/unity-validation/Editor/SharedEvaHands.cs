using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace DeepOrbitValidation
{
    public enum EvaHand { Left, Right }

    /// <summary>One kit per scene. Both placement methods accept world-space poses in metres.</summary>
    public sealed class SharedEvaHands
    {
        // Canonical grip cylinder targets mapped from Sculta (sx, sy, sz) -> Unity (-sx, sz, -sy):
        //   Left  Sculta (0, -0.140, -0.026) r=0.021 -> Unity (0, -0.026, +0.140)
        //   Right Sculta (0, -0.142, -0.026) r=0.019 -> Unity (0, -0.026, +0.142)
        public static readonly Vector3 LeftRailCenter = new Vector3(0f, -0.026f, 0.140f);
        public const float LeftRailRadius = 0.021f;
        public static readonly Vector3 RightToolCenter = new Vector3(0f, -0.026f, 0.142f);
        public const float RightToolRadius = 0.019f;

        private readonly EvaHandMaterials materials = new EvaHandMaterials();

        public static Vector3 GripOffset(EvaHand side) => side switch
        {
            EvaHand.Left => LeftRailCenter,
            EvaHand.Right => RightToolCenter,
            _ => throw new ArgumentOutOfRangeException(nameof(side))
        };

        // Local +X runs along the cylinder. +Y is dorsal, +Z points from wrist to fingers.
        public GameObject AtGrip(EvaHand side, Transform parent, Vector3 center, Quaternion rotation)
        {
            return AtWrist(side, parent, center - rotation * GripOffset(side), rotation);
        }

        public GameObject AtWrist(EvaHand side, Transform parent, Vector3 wrist, Quaternion rotation)
        {
            Vector3 grip = GripOffset(side);
            if (parent != null && (parent.lossyScale - Vector3.one).sqrMagnitude > 1e-8f)
                throw new ArgumentException("Use a unit-scale parent for the EVA hand.", nameof(parent));

            string name = side == EvaHand.Left ? "eva_gloved_hand_left" : "eva_gloved_hand_right";
            string path = "Assets/ValidationContent/GLB/" + name + ".glb";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
                throw new InvalidDataException("Stage the shared EVA kit before rendering. Missing " + path);

            // Bind at identity so scene rotation never changes the world-bounds UV buckets.
            var instance = UnityEngine.Object.Instantiate(prefab, Vector3.zero, Quaternion.identity);
            try
            {
                instance.name = name + "_instance";
                materials.Apply(instance, grip, side == EvaHand.Left ? "LEFT" : "RIGHT");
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
    }
}
