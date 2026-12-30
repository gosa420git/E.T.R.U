using System;
using UnityEngine;

namespace Etru.Route
{
    /// <summary>
    /// The roads of the city as points joined by straight pieces, and the shortest way along them: the GPS of the
    /// mini map. Positions are on the ground (x, z of the world). It keeps its buffers, so a search allocates nothing.
    /// </summary>
    public sealed class RoadGraph
    {
        private readonly Vector2[] _nodes;
        private readonly int[] _edges;
        private readonly int[] _firstLink;
        private readonly int[] _links;
        private readonly float[] _distance;
        private readonly int[] _previous;
        private readonly bool[] _isDone;
        private readonly int[] _reversed;

        /// <param name="nodes">Crossings, bends and ends of the roads.</param>
        /// <param name="edges">Pairs of node indices, one pair for each straight piece of road.</param>
        public RoadGraph(Vector2[] nodes, int[] edges)
        {
            if (edges.Length % 2 != 0)
            {
                throw new ArgumentException("Edges come in pairs.", nameof(edges));
            }

            _nodes = nodes;
            _edges = edges;
            int count = nodes.Length;
            var degree = new int[count];
            foreach (int node in edges)
            {
                degree[node]++;
            }

            _firstLink = new int[count + 1];
            for (int i = 0; i < count; i++)
            {
                _firstLink[i + 1] = _firstLink[i] + degree[i];
            }

            _links = new int[edges.Length];
            var filled = new int[count];
            for (int e = 0; e < edges.Length; e += 2)
            {
                int a = edges[e];
                int b = edges[e + 1];
                _links[_firstLink[a] + filled[a]++] = b;
                _links[_firstLink[b] + filled[b]++] = a;
            }

            _distance = new float[count];
            _previous = new int[count];
            _isDone = new bool[count];
            _reversed = new int[count];
        }

        public int NodeCount => _nodes.Length;
        public int EdgeCount => _edges.Length / 2;
        public Vector2 Node(int index) => _nodes[index];
        public (Vector2 from, Vector2 to) Edge(int index) => (_nodes[_edges[index * 2]], _nodes[_edges[index * 2 + 1]]);

        /// <summary>The nearest point on any road, and the piece of road it lies on.</summary>
        public Vector2 Nearest(Vector2 point, out int edge)
        {
            edge = -1;
            Vector2 best = point;
            float bestDistance = float.MaxValue;
            for (int e = 0; e < EdgeCount; e++)
            {
                (Vector2 a, Vector2 b) = Edge(e);
                Vector2 onRoad = Closest(a, b, point);
                float distance = (onRoad - point).sqrMagnitude;
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = onRoad;
                    edge = e;
                }
            }

            return best;
        }

        /// <summary>
        /// Writes the way from one point to another into <paramref name="path"/>: the start, where it meets the road,
        /// the crossings on the way, where it leaves the road and the end. Returns how many points it wrote,
        /// or 0 when the city has no roads or the buffer is too short.
        /// </summary>
        public int FindRoute(Vector2 from, Vector2 to, Vector2[] path)
        {
            Vector2 start = Nearest(from, out int startEdge);
            Vector2 end = Nearest(to, out int endEdge);
            if (startEdge < 0 || path.Length < 4)
            {
                return 0;
            }

            int count = 0;
            path[count++] = from;
            path[count++] = start;
            if (startEdge == endEdge)
            {
                path[count++] = end;
                path[count++] = to;
                return count;
            }

            Search(startEdge, start);
            int endA = _edges[endEdge * 2];
            int endB = _edges[endEdge * 2 + 1];
            float viaA = _distance[endA] + Vector2.Distance(_nodes[endA], end);
            float viaB = _distance[endB] + Vector2.Distance(_nodes[endB], end);
            int last = viaA <= viaB ? endA : endB;
            if (float.IsPositiveInfinity(Math.Min(viaA, viaB)))
            {
                path[count++] = to;
                return count;
            }

            int steps = 0;
            for (int node = last; node >= 0; node = _previous[node])
            {
                _reversed[steps++] = node;
            }

            for (int i = steps - 1; i >= 0 && count < path.Length - 2; i--)
            {
                path[count++] = _nodes[_reversed[i]];
            }

            path[count++] = end;
            path[count++] = to;
            return count;
        }

        /// <summary>Dijkstra from a point on a piece of road. A city of a few hundred points needs no heap.</summary>
        private void Search(int startEdge, Vector2 start)
        {
            for (int i = 0; i < _nodes.Length; i++)
            {
                _distance[i] = float.PositiveInfinity;
                _previous[i] = -1;
                _isDone[i] = false;
            }

            int a = _edges[startEdge * 2];
            int b = _edges[startEdge * 2 + 1];
            _distance[a] = Vector2.Distance(start, _nodes[a]);
            _distance[b] = Math.Min(_distance[b], Vector2.Distance(start, _nodes[b]));

            while (true)
            {
                int current = -1;
                float nearest = float.PositiveInfinity;
                for (int i = 0; i < _nodes.Length; i++)
                {
                    if (!_isDone[i] && _distance[i] < nearest)
                    {
                        nearest = _distance[i];
                        current = i;
                    }
                }

                if (current < 0)
                {
                    return;
                }

                _isDone[current] = true;
                for (int l = _firstLink[current]; l < _firstLink[current + 1]; l++)
                {
                    int next = _links[l];
                    float distance = nearest + Vector2.Distance(_nodes[current], _nodes[next]);
                    if (distance < _distance[next])
                    {
                        _distance[next] = distance;
                        _previous[next] = current;
                    }
                }
            }
        }

        public static Vector2 Closest(Vector2 a, Vector2 b, Vector2 point)
        {
            Vector2 along = b - a;
            float length = along.sqrMagnitude;
            if (length <= 0f)
            {
                return a;
            }

            float t = Mathf.Clamp01(Vector2.Dot(point - a, along) / length);
            return a + along * t;
        }
    }
}
