using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Etru.EditorTools
{
    /// <summary>
    /// Collects flat shapes on the ground into one mesh, so all roads of the city are drawn at once.
    /// </summary>
    internal sealed class FlatMesh
    {
        private const int DiscSides = 32;

        private readonly List<Vector3> _vertices = new();
        private readonly List<int> _triangles = new();

        /// <summary>A strip between two points.</summary>
        public void Strip(Vector2 from, Vector2 to, float halfWidth)
        {
            Vector2 way = (to - from).normalized;
            var side = new Vector2(way.y, -way.x) * halfWidth;
            Fan(from - side, to - side, to + side, from + side);
        }

        public void Disc(Vector2 centre, float radius)
        {
            var corners = new Vector2[DiscSides];
            for (int i = 0; i < DiscSides; i++)
            {
                float angle = -i * Mathf.PI * 2f / DiscSides;
                corners[i] = centre + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
            }

            Fan(corners);
        }

        /// <summary>A shape whose every corner can be seen from its middle. The corners go clockwise.</summary>
        public void Fan(params Vector2[] corners)
        {
            Vector2 centre = Vector2.zero;
            foreach (Vector2 corner in corners)
            {
                centre += corner / corners.Length;
            }

            int first = _vertices.Count;
            _vertices.Add(new Vector3(centre.x, 0f, centre.y));
            for (int i = 0; i < corners.Length; i++)
            {
                _vertices.Add(new Vector3(corners[i].x, 0f, corners[i].y));
                _triangles.Add(first);
                _triangles.Add(first + 1 + i);
                _triangles.Add(first + 1 + (i + 1) % corners.Length);
            }
        }

        public void Build(string name, Transform parent, float height, Material material)
        {
            var mesh = new Mesh { name = name };
            mesh.SetVertices(_vertices);
            mesh.SetTriangles(_triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            GameObject ground = SceneParts.Child(
                name, parent, Vector3.up * height, typeof(MeshFilter), typeof(MeshRenderer));
            ground.GetComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = ground.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
        }
    }
}
