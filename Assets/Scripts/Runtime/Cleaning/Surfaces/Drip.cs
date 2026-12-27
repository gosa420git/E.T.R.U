using UnityEngine;

namespace Etru.Cleaning
{
    /// <summary>One drip that crawls down a surface and leaves a thin ribbon behind it.</summary>
    internal sealed class Drip
    {
        private const int MaxPoints = 48;
        private const int VerticesPerPoint = 3;
        private const float StepLength = 0.006f;
        private const float SurfaceOffset = 0.0025f;
        private const float MinSlope = 0.5f;
        private const float MaxFall = 2f;
        private const float SlowestShare = 0.15f;

        private readonly Mesh _mesh;
        private readonly Vector3[] _vertices = new Vector3[MaxPoints * VerticesPerPoint];
        private readonly Vector3[] _normals = new Vector3[MaxPoints * VerticesPerPoint];
        private readonly LayerMask _mask;

        private Transform _source;
        private Vector3 _point;
        private Vector3 _normal;
        private Vector3 _direction;
        private float _halfWidth;
        private int _pointCount;
        private int _targetPoints;
        private float _pendingDistance;

        public Drip(Mesh mesh, LayerMask mask)
        {
            _mesh = mesh;
            _mask = mask;
            _mesh.MarkDynamic();
            _mesh.vertices = _vertices;
            _mesh.normals = _normals;
            _mesh.colors = BuildColors();
            _mesh.triangles = BuildTriangles();
        }

        public bool IsMoving { get; private set; }

        public void Begin(Transform source, Vector3 point, Vector3 normal, Vector3 flatDirection, float length, float width)
        {
            _source = source;
            _point = point;
            _normal = normal;
            _direction = flatDirection;
            _halfWidth = width * 0.5f;
            _targetPoints = Mathf.Clamp(Mathf.CeilToInt(length / StepLength), 2, MaxPoints);
            _pointCount = 0;
            _pendingDistance = 0f;
            IsMoving = true;
            TurnDownhill();
            AddPoint();
            Upload();
        }

        /// <summary>Wipes the drip away if it began on this part.</summary>
        public void RemoveFrom(Transform source)
        {
            if (_source != source)
            {
                return;
            }

            _source = null;
            IsMoving = false;
            // All corners in one point draw nothing.
            System.Array.Clear(_vertices, 0, _vertices.Length);
            Upload();
        }

        /// <summary>Moves the drip. Returns true if it fell off an edge, with the place where it landed.</summary>
        public bool Tick(float speed, float deltaTime, out RaycastHit landing)
        {
            landing = default;
            float left = 1f - _pointCount / (float)_targetPoints;
            _pendingDistance += speed * Mathf.Max(SlowestShare, left) * deltaTime;

            bool changed = false;
            bool fell = false;
            while (IsMoving && _pendingDistance >= StepLength)
            {
                _pendingDistance -= StepLength;
                if (TryStep())
                {
                    AddPoint();
                    changed = true;
                    IsMoving = _pointCount < _targetPoints;
                }
                else
                {
                    IsMoving = false;
                    fell = Cast(_point + _direction * StepLength, Vector3.down, MaxFall, out landing);
                }
            }

            if (changed)
            {
                Upload();
            }

            return fell;
        }

        private bool TryStep()
        {
            TurnDownhill();
            Vector3 next = _point + _direction * StepLength;

            // Follow the surface, or fold over its edge and carry on down the side.
            if (!Cast(next + _normal * (StepLength * 2f), -_normal, StepLength * 4f, out RaycastHit hit)
                && !Cast(next - _normal * (StepLength * 1.5f), -_direction, StepLength * 3f, out hit))
            {
                return false;
            }

            _point = hit.point;
            _normal = hit.normal;
            return true;
        }

        /// <summary>On a nearly flat top the drip keeps the direction it had until it reaches a side.</summary>
        private void TurnDownhill()
        {
            Vector3 slope = Vector3.ProjectOnPlane(Vector3.down, _normal);
            Vector3 direction = slope.magnitude > MinSlope ? slope : Vector3.ProjectOnPlane(_direction, _normal);
            _direction = direction.normalized;
        }

        private bool Cast(Vector3 origin, Vector3 direction, float distance, out RaycastHit hit) =>
            Physics.Raycast(origin, direction, out hit, distance, _mask, QueryTriggerInteraction.Ignore);

        private void AddPoint()
        {
            Vector3 side = Vector3.Cross(_normal, _direction).normalized * _halfWidth;
            Vector3 centre = _point + _normal * SurfaceOffset;
            int first = _pointCount * VerticesPerPoint;
            _vertices[first] = centre - side;
            _vertices[first + 1] = centre;
            _vertices[first + 2] = centre + side;
            _pointCount++;

            // Points that are not used yet wait on the head, where they draw nothing.
            for (int i = first + VerticesPerPoint; i < _vertices.Length; i++)
            {
                _vertices[i] = centre;
            }

            for (int i = first; i < _normals.Length; i++)
            {
                _normals[i] = _normal;
            }
        }

        private void Upload()
        {
            _mesh.vertices = _vertices;
            _mesh.normals = _normals;
            _mesh.RecalculateBounds();
        }

        private static Color[] BuildColors()
        {
            var colors = new Color[MaxPoints * VerticesPerPoint];
            for (int i = 0; i < colors.Length; i++)
            {
                colors[i] = new Color(1f, 1f, 1f, i % VerticesPerPoint == 1 ? 1f : 0f);
            }

            return colors;
        }

        private static int[] BuildTriangles()
        {
            var triangles = new int[(MaxPoints - 1) * 12];
            int next = 0;
            for (int point = 0; point < MaxPoints - 1; point++)
            {
                for (int side = 0; side < 2; side++)
                {
                    int a = point * VerticesPerPoint + side;
                    int b = a + 1;
                    int c = a + VerticesPerPoint;
                    int d = c + 1;
                    triangles[next++] = a;
                    triangles[next++] = c;
                    triangles[next++] = b;
                    triangles[next++] = b;
                    triangles[next++] = c;
                    triangles[next++] = d;
                }
            }

            return triangles;
        }
    }
}
