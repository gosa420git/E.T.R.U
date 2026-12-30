using System;
using UnityEngine;

namespace Etru.Route
{
    /// <summary>The roads of the city for the mini map and its GPS. The city builder writes them from CityPlan.</summary>
    public sealed class RoadMap : MonoBehaviour
    {
        [SerializeField] private Vector2[] nodes = Array.Empty<Vector2>();
        [SerializeField] private int[] edges = Array.Empty<int>();

        private RoadGraph _graph;

        public RoadGraph Graph => _graph ??= new RoadGraph(nodes, edges);

        /// <summary>Only for the city builder.</summary>
        public void Bake(Vector2[] roadNodes, int[] roadEdges)
        {
            nodes = roadNodes;
            edges = roadEdges;
            _graph = null;
        }
    }
}
