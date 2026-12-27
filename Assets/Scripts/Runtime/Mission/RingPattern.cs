using System;
using UnityEngine;

namespace Etru.Mission
{
    /// <summary>An old phone: rings, stays quiet, rings again.</summary>
    [Serializable]
    public struct RingPattern
    {
        [Min(0.1f)] public float ringSeconds;
        [Min(0f)] public float quietSeconds;

        public static RingPattern Default => new() { ringSeconds = 1.4f, quietSeconds = 1.1f };

        /// <param name="time">Seconds since the first ring started.</param>
        public bool IsRingingAt(float time) => time % (ringSeconds + quietSeconds) < ringSeconds;
    }
}
