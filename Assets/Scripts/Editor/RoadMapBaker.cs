using System.Collections.Generic;
using UnityEngine;

namespace Etru.EditorTools
{
    /// <summary>
    /// Turns the road lines of CityPlan and the roundabout into a graph for the GPS: every crossing becomes a node,
    /// and a road that stops at the edge of the roundabout is joined to its ring.
    /// </summary>
    internal static class RoadMapBaker
    {
        private const float MergeDistance = 1.5f;
        private const float JoinDistance = 10f;
        private const int RingPoints = 16;

        public static (Vector2[] nodes, int[] edges) Bake()
        {
            var lines = new List<Vector2[]>(CityPlan.Roads);
            var ring = new Vector2[RingPoints + 1];
            for (int i = 0; i <= RingPoints; i++)
            {
                float angle = i * Mathf.PI * 2f / RingPoints;
                ring[i] = CityPlan.Roundabout + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * CityPlan.RoundaboutRadius;
            }

            lines.Add(ring);

            var segments = new List<(Vector2 a, Vector2 b)>();
            foreach (Vector2[] line in lines)
            {
                for (int i = 1; i < line.Length; i++)
                {
                    segments.Add((line[i - 1], line[i]));
                }
            }

            // Where each piece of road is cut: its ends, the crossings, and where another road ends on it.
            var cuts = new List<float>[segments.Count];
            for (int i = 0; i < segments.Count; i++)
            {
                cuts[i] = new List<float> { 0f, 1f };
            }

            for (int i = 0; i < segments.Count; i++)
            {
                for (int j = i + 1; j < segments.Count; j++)
                {
                    if (Cross(segments[i], segments[j], out float t, out float u))
                    {
                        cuts[i].Add(t);
                        cuts[j].Add(u);
                    }

                    AddEndOn(segments[i], segments[j], cuts[i]);
                    AddEndOn(segments[j], segments[i], cuts[j]);
                }
            }

            var nodes = new List<Vector2>();
            var edges = new HashSet<(int, int)>();
            for (int i = 0; i < segments.Count; i++)
            {
                (Vector2 a, Vector2 b) = segments[i];
                cuts[i].Sort();
                int previous = -1;
                foreach (float t in cuts[i])
                {
                    int node = AddNode(nodes, Vector2.Lerp(a, b, t));
                    if (previous >= 0 && previous != node)
                    {
                        edges.Add(previous < node ? (previous, node) : (node, previous));
                    }

                    previous = node;
                }
            }

            JoinLooseEnds(nodes, edges);

            var flat = new int[edges.Count * 2];
            int k = 0;
            foreach ((int a, int b) in edges)
            {
                flat[k++] = a;
                flat[k++] = b;
            }

            return (nodes.ToArray(), flat);
        }

        private static int AddNode(List<Vector2> nodes, Vector2 point)
        {
            for (int i = 0; i < nodes.Count; i++)
            {
                if ((nodes[i] - point).sqrMagnitude <= MergeDistance * MergeDistance)
                {
                    return i;
                }
            }

            nodes.Add(point);
            return nodes.Count - 1;
        }

        private static bool Cross((Vector2 a, Vector2 b) first, (Vector2 a, Vector2 b) second, out float t, out float u)
        {
            Vector2 r = first.b - first.a;
            Vector2 s = second.b - second.a;
            float denominator = r.x * s.y - r.y * s.x;
            t = 0f;
            u = 0f;
            if (Mathf.Abs(denominator) < 1e-6f)
            {
                return false;
            }

            Vector2 q = second.a - first.a;
            t = (q.x * s.y - q.y * s.x) / denominator;
            u = (q.x * r.y - q.y * r.x) / denominator;
            return t > 0f && t < 1f && u > 0f && u < 1f;
        }

        /// <summary>A road that ends on another one (a T crossing) cuts it there.</summary>
        private static void AddEndOn((Vector2 a, Vector2 b) road, (Vector2 a, Vector2 b) other, List<float> cuts)
        {
            Vector2 along = road.b - road.a;
            float length = along.sqrMagnitude;
            if (length <= 0f)
            {
                return;
            }

            foreach (Vector2 end in new[] { other.a, other.b })
            {
                float t = Vector2.Dot(end - road.a, along) / length;
                if (t > 0f && t < 1f && (road.a + along * t - end).sqrMagnitude <= MergeDistance * MergeDistance)
                {
                    cuts.Add(t);
                }
            }
        }

        /// <summary>A road that stops short of another one, like the north street at the roundabout, is joined to it.</summary>
        private static void JoinLooseEnds(List<Vector2> nodes, HashSet<(int, int)> edges)
        {
            var degree = new int[nodes.Count];
            foreach ((int a, int b) in edges)
            {
                degree[a]++;
                degree[b]++;
            }

            for (int i = 0; i < nodes.Count; i++)
            {
                if (degree[i] != 1)
                {
                    continue;
                }

                int nearest = -1;
                float best = JoinDistance * JoinDistance;
                for (int j = 0; j < nodes.Count; j++)
                {
                    float distance = (nodes[j] - nodes[i]).sqrMagnitude;
                    if (j != i && distance < best && !edges.Contains(i < j ? (i, j) : (j, i)))
                    {
                        best = distance;
                        nearest = j;
                    }
                }

                if (nearest >= 0)
                {
                    edges.Add(i < nearest ? (i, nearest) : (nearest, i));
                }
            }
        }
    }
}
