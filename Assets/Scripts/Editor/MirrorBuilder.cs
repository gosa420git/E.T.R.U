using System;
using Etru.Core;
using UnityEngine;

namespace Etru.EditorTools
{
    /// <summary>
    /// Turns the glass of the mirrors in the room models into real mirrors. The models (Tools/Models) give the glass
    /// the material MirrorGlass, or PubMirror behind the bottles of the pub; it gets the material Mirror and a
    /// <see cref="PlanarMirror"/> that knows where the front of the glass is.
    /// </summary>
    internal static class MirrorBuilder
    {
        private const string MaterialPath = "Assets/Materials/Mirror.mat";
        private static readonly string[] GlassNames = { "MirrorGlass", "PubMirror" };

        public static void Fit(Transform model)
        {
            foreach (MeshRenderer renderer in model.GetComponentsInChildren<MeshRenderer>(true))
            {
                Material[] materials = renderer.sharedMaterials;
                int index = Array.FindIndex(materials, m => m != null && Array.IndexOf(GlassNames, m.name) >= 0);
                Mesh mesh = renderer.GetComponent<MeshFilter>()?.sharedMesh;
                if (index < 0 || mesh == null || index >= mesh.subMeshCount)
                {
                    continue;
                }

                // The glass is a thin slab: its thinnest side is the way it looks. It looks into the room, and the room
                // is where the origin of the model is.
                Bounds glass = SubMeshBounds(mesh, index);
                Vector3 size = glass.size;
                int axis = size.x <= size.y && size.x <= size.z ? 0 : size.y <= size.z ? 1 : 2;
                var normal = Vector3.zero;
                normal[axis] = 1f;
                Vector3 towardsRoom = renderer.transform.InverseTransformPoint(model.position) - glass.center;
                if (Vector3.Dot(towardsRoom, normal) < 0f)
                {
                    normal = -normal;
                }

                materials[index] = SceneParts.Load<Material>(MaterialPath);
                renderer.sharedMaterials = materials;
                renderer.gameObject.AddComponent<PlanarMirror>()
                    .Fit(renderer, index, glass.center + normal * (size[axis] * 0.5f), normal);
            }
        }

        private static Bounds SubMeshBounds(Mesh mesh, int index)
        {
            Vector3[] vertices = mesh.vertices;
            int[] triangles = mesh.GetIndices(index);
            var bounds = new Bounds(vertices[triangles[0]], Vector3.zero);
            foreach (int vertex in triangles)
            {
                bounds.Encapsulate(vertices[vertex]);
            }

            return bounds;
        }
    }
}
