using System;
using UnityEngine;

namespace Etru.Cleaning
{
    /// <summary>
    /// Colour of the water in the bowl. It turns yellow with what lands in the bowl and
    /// a little brown with the dirt that is washed into it.
    /// </summary>
    [Serializable]
    public struct WaterRules
    {
        public Color clean;
        public Color yellow;
        public Color brown;
        [Tooltip("Millilitres in the bowl until the water is as yellow as it gets.")]
        [Min(1f)] public float mlForFullYellow;
        [Tooltip("How much of the clean colour the yellow can replace (0-1).")]
        [Range(0f, 1f)] public float maxYellow;
        [Tooltip("How brown the water is when all the dirt is washed off (0-1).")]
        [Range(0f, 1f)] public float maxBrown;

        public static WaterRules Default => new()
        {
            clean = new Color(0.45f, 0.68f, 0.8f),
            yellow = new Color(0.95f, 0.78f, 0.15f),
            brown = new Color(0.36f, 0.2f, 0.08f),
            mlForFullYellow = 120f,
            maxYellow = 0.9f,
            maxBrown = 0.5f
        };

        public Color ColorFor(float bowlMl, float washedFraction)
        {
            Color water = Color.Lerp(clean, yellow, maxYellow * Mathf.Clamp01(bowlMl / mlForFullYellow));
            return Color.Lerp(water, brown, maxBrown * Mathf.Clamp01(washedFraction));
        }
    }
}
