using UnityEngine;

namespace Etru.Cleaning
{
    /// <summary>Layout that all splats share: one middle point and spokes with rings around it.</summary>
    internal static class SplatMesh
    {
        public const int Spokes = 18;
        public const int Rings = 5;
        public const int VertexCount = 1 + Spokes * Rings;

        public static readonly int[] Triangles = BuildTriangles();

        public static int IndexOf(int spoke, int ring) => 1 + spoke * Rings + ring;

        /// <summary>Wavy border of a blob with radius 1.</summary>
        public static float Outline(float angle) =>
            1.2f + 0.2f * Mathf.Sin(angle * 3f) + 0.12f * Mathf.Sin(angle * 7f + 1f);

        private static int[] BuildTriangles()
        {
            var triangles = new int[Spokes * (3 + (Rings - 1) * 6)];
            int next = 0;
            for (int spoke = 0; spoke < Spokes; spoke++)
            {
                int a = IndexOf(spoke, 0);
                int b = IndexOf((spoke + 1) % Spokes, 0);
                triangles[next++] = 0;
                triangles[next++] = b;
                triangles[next++] = a;

                for (int ring = 0; ring < Rings - 1; ring++)
                {
                    triangles[next++] = a + ring;
                    triangles[next++] = b + ring;
                    triangles[next++] = b + ring + 1;
                    triangles[next++] = a + ring;
                    triangles[next++] = b + ring + 1;
                    triangles[next++] = a + ring + 1;
                }
            }

            return triangles;
        }
    }
}
