using System.Collections.Generic;
using UnityEngine;

namespace DeepOrbitValidation
{
    // Own one cache per scene. The same imported mesh can have multiple material scales.
    internal sealed class BoxProjection
    {
        private readonly Dictionary<(Mesh source, float scale), Mesh> localMeshes = new();

        internal void ApplyLocal(MeshRenderer renderer, float scale)
        {
            var filter = renderer.GetComponent<MeshFilter>();
            if (filter == null || filter.sharedMesh == null) return;
            var key = (filter.sharedMesh, scale);
            if (!localMeshes.TryGetValue(key, out var mesh))
            {
                mesh = Project(filter.sharedMesh, scale, null);
                localMeshes.Add(key, mesh);
            }
            filter.sharedMesh = mesh;
        }

        // Continuous grime across adjacent modules depends on the instance transform.
        // Never reuse these UVs for another renderer or edit the imported mesh.
        internal static void ApplyWorld(MeshRenderer renderer, float scale)
        {
            var filter = renderer.GetComponent<MeshFilter>();
            if (filter == null || filter.sharedMesh == null) return;
            filter.sharedMesh = Project(filter.sharedMesh, scale, renderer.transform);
        }

        private static Mesh Project(Mesh source, float scale, Transform world)
        {
            var mesh = Object.Instantiate(source);
            var vertices = mesh.vertices;
            if (world != null)
            {
                mesh.name = source.name + "_worldboxuv";
                if (!mesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.Normal))
                    mesh.RecalculateNormals();
            }
            var normals = mesh.normals;
            var uv = new Vector2[vertices.Length];
            for (int i = 0; i < vertices.Length; i++)
            {
                Vector3 p = vertices[i];
                Vector3 n = i < normals.Length ? normals[i] : Vector3.up;
                if (world != null)
                {
                    p = world.TransformPoint(p);
                    n = world.TransformDirection(n).normalized;
                }
                float x = Mathf.Abs(n.x), y = Mathf.Abs(n.y), z = Mathf.Abs(n.z);
                if (x >= y && x >= z) uv[i] = new Vector2(p.z, p.y) * scale;
                else if (y >= z) uv[i] = new Vector2(p.x, p.z) * scale;
                else uv[i] = new Vector2(p.x, p.y) * scale;
            }
            mesh.uv = uv;
            mesh.RecalculateTangents();
            return mesh;
        }
    }
}
