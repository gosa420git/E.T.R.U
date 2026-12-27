using System;
using UnityEngine;

namespace Etru.Cleaning
{
    [Serializable]
    public struct ScoreRules
    {
        [Min(0)] public int pointsForFullClean;
        [Tooltip("Points lost per millilitre on the tiles.")]
        [Min(0f)] public float tilePenaltyPerMl;
        [Tooltip("Points lost per millilitre on the toilet rim.")]
        [Min(0f)] public float rimPenaltyPerMl;
        [Tooltip("Points lost per millilitre on the seat or the lid.")]
        [Min(0f)] public float coverPenaltyPerMl;

        public static ScoreRules Default => new()
        {
            pointsForFullClean = 100,
            tilePenaltyPerMl = 0.4f,
            rimPenaltyPerMl = 0.2f,
            coverPenaltyPerMl = 0.2f
        };
    }

    /// <summary>Points for one cleaning job. The total never drops below zero.</summary>
    public readonly struct CleaningScore
    {
        public CleaningScore(ScoreRules rules, float cleanedFraction, MissTracker misses)
        {
            // Rounded down, so the full points always mean that nothing is left.
            Cleaned = Mathf.FloorToInt(rules.pointsForFullClean * Mathf.Clamp01(cleanedFraction));
            // Rounded up, so even the last few drops of a dying stream cost a point.
            TilePenalty = Mathf.CeilToInt(rules.tilePenaltyPerMl * misses.TilesMl);
            RimPenalty = Mathf.CeilToInt(rules.rimPenaltyPerMl * misses.RimMl);
            CoverPenalty = Mathf.CeilToInt(rules.coverPenaltyPerMl * misses.CoverMl);
        }

        public int Cleaned { get; }
        public int TilePenalty { get; }
        public int RimPenalty { get; }
        public int CoverPenalty { get; }
        public int Total => Mathf.Max(0, Cleaned - TilePenalty - RimPenalty - CoverPenalty);
    }
}
