using System;
using UnityEngine;

namespace Etru.Cleaning
{
    /// <summary>Numbers of the starting challenge. Distances are shares of the screen height.</summary>
    [Serializable]
    public struct StartHoldRules
    {
        [Tooltip("How long the player has to follow the circle, in seconds.")]
        [Min(0.1f)] public float seconds;
        [Tooltip("Share of that time the cursor has to be inside the circle (0-1).")]
        [Range(0f, 1f)] public float requiredShare;
        [Min(0.005f)] public float circleRadius;
        [Tooltip("How far the circle wanders from the middle of the screen.")]
        [Min(0f)] public float circleRange;
        [Tooltip("How many swings the circle makes per second.")]
        [Min(0f)] public float circleFrequency;
        [Tooltip("How far the cursor moves per pixel of mouse movement.")]
        [Min(0f)] public float cursorPerPixel;

        public static StartHoldRules Default => new()
        {
            seconds = 2.2f,
            requiredShare = 0.5f,
            circleRadius = 0.055f,
            circleRange = 0.17f,
            circleFrequency = 0.45f,
            cursorPerPixel = 0.0013f
        };
    }
}
