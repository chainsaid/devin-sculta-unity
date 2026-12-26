using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace DeepOrbitValidation
{
    internal static class ReferenceShot
    {
        internal static void Run(string number, Action<GameObject, string> render) =>
            RunBatch("Reference" + number + "SameAngle", render, saveScene: true);

        internal static void RunLookdev(string name, Action<GameObject, string> render) =>
            RunBatch(name, render, saveScene: false);

        private static void RunBatch(string name, Action<GameObject, string> render, bool saveScene)
        {
            try
            {
                if (!saveScene) AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                string directory = Path.Combine(Directory.GetParent(Application.dataPath).Parent.FullName, "screenshots");
                Directory.CreateDirectory(directory);
                render(new GameObject(name + "Root"), directory);

                if (saveScene)
                {
                    Directory.CreateDirectory("Assets/ValidationScenes");
                    if (!EditorSceneManager.SaveScene(scene, "Assets/ValidationScenes/" + name + ".unity"))
                        throw new IOException("Failed to save " + name);
                }
                AssetDatabase.SaveAssets();
                Debug.Log(name + " rendered to " + directory);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                EditorApplication.Exit(1);
                return;
            }
            EditorApplication.Exit(0);
        }

        internal static Camera CreateCamera(GameObject root, string name, float near, float far, Color background)
        {
            var camera = ValidationUtility.CreateCamera(root, name);
            camera.GetUniversalAdditionalCameraData().renderPostProcessing = true;
            camera.nearClipPlane = near;
            camera.farClipPlane = far;
            camera.backgroundColor = background;
            return camera;
        }

        internal static void SetPose(Camera camera, Vector3 position, Vector3 target, float fov, float roll = 0f)
        {
            camera.fieldOfView = fov;
            camera.transform.position = position;
            camera.transform.LookAt(target, Vector3.up);
            if (roll != 0f) camera.transform.Rotate(0f, 0f, roll, Space.Self);
        }

        // Diagnostics must not change the hero pose stored with the scene.
        internal static void Diagnostic(Camera camera, string directory, string name,
            Vector3 position, Vector3 target, float fov, int width = 1600, int height = 900)
        {
            var original = new Pose(camera.transform.position, camera.transform.rotation);
            float originalFov = camera.fieldOfView;
            try
            {
                SetPose(camera, position, target, fov);
                ValidationUtility.RenderPng(camera, Path.Combine(directory, name + ".png"), width, height);
            }
            finally
            {
                camera.transform.SetPositionAndRotation(original.position, original.rotation);
                camera.fieldOfView = originalFov;
            }
        }
    }
}
