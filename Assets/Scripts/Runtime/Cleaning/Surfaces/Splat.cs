using UnityEngine;

namespace Etru.Cleaning
{
    /// <summary>
    /// One mark of liquid. Its mesh is laid onto the surface point by point and ends where the surface
    /// ends, so it never hangs in the air. Alpha fades from the middle to the border and the
    /// DirtOverlay shader cuts it into a hard cartoon outline.
    /// </summary>
    internal sealed class Splat
    {
        private const float SurfaceOffset = 0.002f;
        private const float ProbeHeight = 0.012f;
        private const float RedrawGrowth = 1.05f;
        // The part of the splat closer to the middle than this is thick enough to be seen.
        private const float VisibleShare = 0.7f;

        private readonly Mesh _mesh;
        private readonly LayerMask _mask;
        private readonly Vector3[] _vertices = new Vector3[SplatMesh.VertexCount];
        private readonly Vector3[] _normals = new Vector3[SplatMesh.VertexCount];
        private readonly Color[] _colors = new Color[SplatMesh.VertexCount];
        private float _turn;
        private float _radius;
        private float _drawnRadius;
        private bool _hasSpilled;

        public Splat(Mesh mesh, LayerMask mask)
        {
            _mesh = mesh;
            _mask = mask;
            _mesh.MarkDynamic();
        }

        public Vector3 Point { get; private set; }
        public Vector3 Normal { get; private set; }

        /// <summary>Starts a new mark. Returns true if it runs over an edge.</summary>
        public bool Begin(Vector3 point, Vector3 normal, float radius, float turn, out SplatEdge edge)
        {
            Point = point;
            Normal = normal;
            _turn = turn;
            _radius = radius;
            _hasSpilled = false;
            return Draw(out edge);
        }

        /// <summary>Makes the mark bigger. Returns true if it now runs over an edge for the first time.</summary>
        public bool Grow(float amount, float maxRadius, out SplatEdge edge)
        {
            _radius = Mathf.Min(maxRadius, _radius + amount);
            if (_radius < _drawnRadius * RedrawGrowth)
            {
                edge = default;
                return false;
            }

            return Draw(out edge);
        }

        private bool Draw(out SplatEdge edge)
        {
            _drawnRadius = _radius;
            edge = default;
            bool foundEdge = false;
            Quaternion rotation = Quaternion.FromToRotation(Vector3.up, Normal);
            SetVertex(0, Point, Normal, 1f);

            for (int spoke = 0; spoke < SplatMesh.Spokes; spoke++)
            {
                float angle = spoke * Mathf.PI * 2f / SplatMesh.Spokes;
                Vector3 direction = rotation * new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                float reached = DrawSpoke(spoke, direction, _radius * SplatMesh.Outline(angle + _turn), out Vector3 last, out Vector3 normal);
                if (!foundEdge && reached < VisibleShare)
                {
                    foundEdge = true;
                    edge = new SplatEdge(last, normal, direction);
                }
            }

            _mesh.vertices = _vertices;
            _mesh.normals = _normals;
            _mesh.colors = _colors;
            _mesh.triangles = SplatMesh.Triangles;
            _mesh.RecalculateBounds();

            bool spills = foundEdge && !_hasSpilled;
            _hasSpilled |= foundEdge;
            return spills;
        }

        /// <summary>Walks outward until the length or the surface ends. Returns the share it reached (0-1).</summary>
        private float DrawSpoke(int spoke, Vector3 direction, float length, out Vector3 last, out Vector3 lastNormal)
        {
            last = Point;
            lastNormal = Normal;
            float reached = 0f;
            bool ended = false;

            for (int ring = 0; ring < SplatMesh.Rings; ring++)
            {
                float share = (ring + 1f) / SplatMesh.Rings;
                if (!ended && TryFindSurface(last, lastNormal, direction * (length * (share - reached)), out RaycastHit hit))
                {
                    last = hit.point;
                    lastNormal = hit.normal;
                    reached = share;
                }
                else
                {
                    ended = true;
                }

                SetVertex(SplatMesh.IndexOf(spoke, ring), last, lastNormal, 1f - reached);
            }

            return reached;
        }

        private bool TryFindSurface(Vector3 from, Vector3 normal, Vector3 step, out RaycastHit hit)
        {
            Vector3 origin = from + Vector3.ProjectOnPlane(step, normal) + normal * ProbeHeight;
            return Physics.Raycast(origin, -normal, out hit, ProbeHeight * 2f, _mask, QueryTriggerInteraction.Ignore);
        }

        private void SetVertex(int index, Vector3 point, Vector3 normal, float alpha)
        {
            _vertices[index] = point + normal * SurfaceOffset;
            _normals[index] = normal;
            _colors[index] = new Color(1f, 1f, 1f, alpha);
        }
    }
}
