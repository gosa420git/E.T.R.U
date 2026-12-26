using UnityEngine;

namespace Etru.Cleaning
{
    /// <summary>One kind of stain. Harder levels use bigger and crustier ones.</summary>
    [CreateAssetMenu(menuName = "E.T.R.U/Cleaning/Stain Settings", fileName = "StainSettings")]
    public sealed class StainSettings : ScriptableObject
    {
        [Header("Cleaning")]
        [Tooltip("Dirt removed at the centre of the stream per millilitre. Lower is crustier.")]
        [SerializeField, Min(0.001f)] private float removedPerMl = 0.07f;
        [Tooltip("Radius the stream cleans around the point it hits, in metres.")]
        [SerializeField, Min(0.005f)] private float cleanRadius = 0.032f;

        [Header("Look")]
        [Tooltip("Distance between mesh points, in metres.")]
        [SerializeField, Range(0.002f, 0.02f)] private float resolution = 0.004f;
        [Tooltip("How ragged the edge is (0 = clean oval).")]
        [SerializeField, Range(0f, 1f)] private float raggedness = 0.55f;
        [SerializeField, Min(0f)] private float noiseScale = 45f;
        [SerializeField] private Color thinColor = new(0.45f, 0.28f, 0.12f);
        [SerializeField] private Color thickColor = new(0.23f, 0.12f, 0.04f);

        public float RemovedPerMl => removedPerMl;
        public float CleanRadius => cleanRadius;
        public float Resolution => resolution;
        public float Raggedness => raggedness;
        public float NoiseScale => noiseScale;
        public Color ThinColor => thinColor;
        public Color ThickColor => thickColor;
    }
}
