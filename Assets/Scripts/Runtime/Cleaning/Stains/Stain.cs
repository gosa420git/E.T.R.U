using System.Collections.Generic;
using UnityEngine;

namespace Etru.Cleaning
{
    /// <summary>
    /// A stain that is projected onto a surface when the level starts and washed off point by point.
    /// Place the object above the surface: the stain covers what lies below it, along its -Y axis.
    /// </summary>
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public sealed class Stain : MonoBehaviour
    {
        // The same value as _Threshold of the DirtOverlay shader, where dirt is half see-through.
        private const float VisibleThreshold = 0.3f;
        private const float SurfaceOffset = 0.002f;
        private const float ProjectionDistance = 1f;

        [SerializeField] private StainSettings settings;
        [SerializeField] private Collider targetSurface;
        [Tooltip("Width (X) and length (Z) in metres.")]
        [SerializeField] private Vector2 size = new(0.07f, 0.16f);
        [Tooltip("Changes the random shape of the edge.")]
        [SerializeField] private float seed;

        private DirtGrid _dirt;
        private Mesh _mesh;
        private Color[] _colors;

        public int InitialArea => _dirt.InitialArea;
        public int RemainingArea => _dirt.RemainingArea;

        private void Awake() => Build();

        private void OnDestroy() => Destroy(_mesh);

        /// <summary>Washes the stain at a world position with the given amount of liquid.</summary>
        public void Clean(Vector3 worldPoint, float ml)
        {
            Vector3 localPoint = transform.InverseTransformPoint(worldPoint);
            if (_dirt.Clean(localPoint, settings.CleanRadius, settings.RemovedPerMl * ml))
            {
                RefreshColors();
            }
        }

        public void Clear()
        {
            _dirt.Clear();
            RefreshColors();
        }

        private void Build()
        {
            int columns = Mathf.Max(2, Mathf.CeilToInt(size.x / settings.Resolution) + 1);
            int rows = Mathf.Max(2, Mathf.CeilToInt(size.y / settings.Resolution) + 1);
            int count = columns * rows;

            var points = new Vector3[count];
            var normals = new Vector3[count];
            var dirt = new float[count];
            var onSurface = new bool[count];

            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    int index = row * columns + column;
                    float u = column / (columns - 1f) * 2f - 1f;
                    float v = row / (rows - 1f) * 2f - 1f;
                    var flatPoint = new Vector3(u * size.x * 0.5f, 0f, v * size.y * 0.5f);

                    var ray = new Ray(transform.TransformPoint(flatPoint), -transform.up);
                    if (!targetSurface.Raycast(ray, out RaycastHit hit, ProjectionDistance))
                    {
                        points[index] = flatPoint;
                        continue;
                    }

                    onSurface[index] = true;
                    points[index] = transform.InverseTransformPoint(hit.point + hit.normal * SurfaceOffset);
                    normals[index] = transform.InverseTransformDirection(hit.normal);
                    dirt[index] = DirtAt(u, v, flatPoint);
                }
            }

            _dirt = new DirtGrid(points, dirt, columns, VisibleThreshold);
            _colors = new Color[count];
            _mesh = new Mesh { name = "Stain" };
            _mesh.MarkDynamic();
            _mesh.vertices = points;
            _mesh.normals = normals;
            _mesh.triangles = BuildTriangles(columns, rows, onSurface);
            _mesh.RecalculateBounds();
            GetComponent<MeshFilter>().sharedMesh = _mesh;
            RefreshColors();
        }

        /// <summary>An oval with a ragged edge: full in the middle, zero at the border.</summary>
        private float DirtAt(float u, float v, Vector3 flatPoint)
        {
            float noise = Mathf.PerlinNoise(
                flatPoint.x * settings.NoiseScale + seed + 100f,
                flatPoint.z * settings.NoiseScale + seed + 200f);
            float oval = 1f - (u * u + v * v);
            return Mathf.Clamp01(oval * 1.6f - noise * settings.Raggedness);
        }

        private static int[] BuildTriangles(int columns, int rows, bool[] onSurface)
        {
            var triangles = new List<int>((columns - 1) * (rows - 1) * 6);
            for (int row = 0; row < rows - 1; row++)
            {
                for (int column = 0; column < columns - 1; column++)
                {
                    int a = row * columns + column;
                    int b = a + 1;
                    int c = a + columns;
                    int d = c + 1;
                    if (onSurface[a] && onSurface[b] && onSurface[c] && onSurface[d])
                    {
                        triangles.AddRange(new[] { a, c, b, b, c, d });
                    }
                }
            }

            return triangles.ToArray();
        }

        private void RefreshColors()
        {
            for (int i = 0; i < _colors.Length; i++)
            {
                float dirt = _dirt[i];
                // Unity does not convert vertex colours to linear space for us.
                Color color = Color.Lerp(settings.ThinColor, settings.ThickColor, dirt).linear;
                color.a = dirt;
                _colors[i] = color;
            }

            _mesh.colors = _colors;
        }

        private void OnDrawGizmos()
        {
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.color = new Color(0.45f, 0.25f, 0.1f);
            Gizmos.DrawWireCube(Vector3.zero, new Vector3(size.x, 0f, size.y));
            Gizmos.DrawLine(Vector3.zero, Vector3.down * 0.1f);
        }
    }
}
