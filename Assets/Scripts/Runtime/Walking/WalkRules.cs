using System;
using UnityEngine;

namespace Etru.Walking
{
    [Serializable]
    public struct WalkRules
    {
        [Tooltip("Metres per second.")]
        [Min(0f)] public float speed;
        [Tooltip("How quickly he speeds up and stops, in metres per second squared.")]
        [Min(0.1f)] public float acceleration;
        [Tooltip("Degrees the head turns per pixel of mouse movement.")]
        [Min(0.001f)] public float degreesPerPixel;
        [Range(-89f, 0f)] public float minPitch;
        [Range(0f, 89f)] public float maxPitch;

        public static WalkRules Default => new()
        {
            speed = 2.4f,
            acceleration = 16f,
            degreesPerPixel = 0.09f,
            minPitch = -75f,
            maxPitch = 70f
        };
    }
}
