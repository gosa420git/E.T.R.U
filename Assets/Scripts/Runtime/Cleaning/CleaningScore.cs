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
        [Tooltip("Points lost when the time is up before the job is done. Used where the job goes on after the time.")]
        [Min(0)] public int latePenalty;
        [Tooltip("Points lost for every \"Psssst!\" from the audience. Used where the job has to be quiet (theatre).")]
        [Min(0)] public int warningPenalty;
        [Tooltip("Points lost when the usher throws him out. The dirt that is left costs its own points on top.")]
        [Min(0)] public int ejectPenalty;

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
        /// <param name="isLate">The time ran out while the job went on.</param>
        /// <param name="noise">How the audience took it, where there is one.</param>
        public CleaningScore(
            ScoreRules rules, float cleanedFraction, MissTracker misses, bool isLate = false, NoiseRecord noise = default)
        {
            // Rounded down, so the full points always mean that nothing is left.
            Cleaned = Mathf.FloorToInt(rules.pointsForFullClean * Mathf.Clamp01(cleanedFraction));
            // Rounded up, so even the last few drops of a dying stream cost a point.
            TilePenalty = Mathf.CeilToInt(rules.tilePenaltyPerMl * misses.TilesMl);
            RimPenalty = Mathf.CeilToInt(rules.rimPenaltyPerMl * misses.RimMl);
            CoverPenalty = Mathf.CeilToInt(rules.coverPenaltyPerMl * misses.CoverMl);
            LatePenalty = isLate ? rules.latePenalty : 0;
            TracksNoise = noise.IsTracked;
            WarningPenalty = noise.Warnings * rules.warningPenalty;
            EjectPenalty = noise.IsEjected ? rules.ejectPenalty : 0;
        }

        public int Cleaned { get; }
        public int TilePenalty { get; }
        public int RimPenalty { get; }
        public int CoverPenalty { get; }
        public int LatePenalty { get; }

        /// <summary>The job had to be quiet, so the paper has lines for the warnings and the usher.</summary>
        public bool TracksNoise { get; }
        public int WarningPenalty { get; }
        public int EjectPenalty { get; }

        public int Total => Mathf.Max(0,
            Cleaned - TilePenalty - RimPenalty - CoverPenalty - LatePenalty - WarningPenalty - EjectPenalty);
    }
}
