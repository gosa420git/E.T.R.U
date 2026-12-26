using System;
using UnityEngine;

namespace Etru.Cleaning
{
    /// <summary>How the stream starts, bursts and dies down.</summary>
    [Serializable]
    public struct FlowRules
    {
        [Header("Start and stop")]
        [Tooltip("Seconds from the first drop to full strength.")]
        [Min(0.01f)] public float riseSeconds;
        [Tooltip("Seconds the stream needs to die down after the button is released.")]
        [Min(0.01f)] public float closingSeconds;
        [Tooltip("With this much left or less the stream dies down by itself, in millilitres.")]
        [Min(0f)] public float reserveMl;

        [Header("Burst after a failed start")]
        [Tooltip("Seconds until the stream listens to the player again.")]
        [Min(0.01f)] public float burstSeconds;
        [Tooltip("Smallest and largest turn to the left or right, in degrees.")]
        public Vector2 burstYaw;
        [Tooltip("Lowest and highest turn down or up, in degrees.")]
        public Vector2 burstPitch;
        [Tooltip("Weakest and strongest burst. 1 is the normal strength.")]
        public Vector2 burstPower;

        public static FlowRules Default => new()
        {
            riseSeconds = 0.25f,
            closingSeconds = 1.8f,
            reserveMl = 12f,
            burstSeconds = 1.3f,
            burstYaw = new Vector2(5f, 36f),
            burstPitch = new Vector2(-8f, 14f),
            burstPower = new Vector2(0.8f, 1.5f)
        };
    }
}
