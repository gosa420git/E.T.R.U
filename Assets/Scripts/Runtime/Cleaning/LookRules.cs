using System;
using UnityEngine;

namespace Etru.Cleaning
{
    /// <summary>Limits for mouse movement, in pixels per second.</summary>
    [Serializable]
    public struct LookRules
    {
        [Tooltip("Movements up to this speed always pass.")]
        [Min(1f)] public float freeSpeed;
        [Tooltip("How many times faster than in the last frame the mouse may get.")]
        [Min(1f)] public float maxSpeedUp;
        [Tooltip("Nothing passes faster than this.")]
        [Min(1f)] public float maxSpeed;

        public static LookRules Default => new() { freeSpeed = 1200f, maxSpeedUp = 2.5f, maxSpeed = 6000f };
    }
}
