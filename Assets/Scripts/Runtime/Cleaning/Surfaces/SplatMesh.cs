using UnityEngine;

namespace Etru.Cleaning
{
    /// <summary>
    /// Builds a flat blob of radius 1 facing +Y. Alpha fades from the centre to the edge
    /// and the DirtOverlay shader cuts it into a hard cartoon outline.
    /// </summary>
    internal static class SplatMesh
    {
        private const int Segments = 20;

        public static Mesh Create()
        {
            var vertices = new Vector3[Segments + 1];
            var normals = new Vector3[Segments + 1];
            var colors = new Color[Segments + 1];
            var triangles = new int[Segments * 3];

            normals[0] = Vector3.up;
            colors[0] = Color.white;

            for (int i = 0; i < Segments; i++)
            {
                float angle = i * Mathf.PI * 2f / Segments;
                float radius = 1.2f + 0.2f * Mathf.Sin(angle * 3f) + 0.12f * Mathf.Sin(angle * 7f + 1f);
                vertices[i + 1] = new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
                normals[i + 1] = Vector3.up;
                colors[i + 1] = new Color(1f, 1f, 1f, 0f);

                triangles[i * 3] = 0;
                triangles[i * 3 + 1] = (i + 1) % Segments + 1;
                triangles[i * 3 + 2] = i + 1;
            }

            var mesh = new Mesh { name = "Splat" };
            mesh.vertices = vertices;
            mesh.normals = normals;
            mesh.colors = colors;
            mesh.triangles = triangles;
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
