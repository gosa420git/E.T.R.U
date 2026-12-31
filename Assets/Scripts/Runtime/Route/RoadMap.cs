using System;
using UnityEngine;

namespace Etru.Route
{
    /// <summary>The roads of the city for the mini map and its GPS. The city builder writes them from CityPlan.</summary>
    public sealed class RoadMap : MonoBehaviour
    {
        [SerializeField] private Vector2[] nodes = Array.Empty<Vector2>();
        [SerializeField] private int[] edges = Array.Empty<int>();
        [Tooltip("The coast of the island, drawn as land on the maps.")]
        [SerializeField] private Vector2[] shore = Array.Empty<Vector2>();

        private RoadGraph _graph;

        public RoadGraph Graph => _graph ??= new RoadGraph(nodes, edges);
        public Vector2[] Shore => shore;

        /// <summary>Only for the city builder.</summary>
        public void Bake(Vector2[] roadNodes, int[] roadEdges, Vector2[] coast)
        {
            nodes = roadNodes;
            edges = roadEdges;
            shore = coast;
            _graph = null;
        }
    }
}
