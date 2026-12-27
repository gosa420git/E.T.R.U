using System;
using UnityEngine;

namespace Etru.Driving
{
    [Serializable]
    public struct VanRules
    {
        [Header("Speed, in metres per second")]
        [Min(0.1f)] public float maxSpeed;
        [Min(0f)] public float reverseSpeed;

        [Header("Changes of speed, in metres per second squared")]
        [Min(0.1f)] public float acceleration;
        [Min(0.1f)] public float braking;
        [Tooltip("How quickly it slows down when no key is held.")]
        [Min(0f)] public float rolling;

        [Header("Steering")]
        [Tooltip("How far the front wheels turn, in degrees.")]
        [Range(1f, 60f)] public float maxSteer;
        [Tooltip("How quickly the front wheels turn, in degrees per second.")]
        [Min(1f)] public float steerSpeed;
        [Tooltip("Metres between the front and the rear wheels. Longer turns wider.")]
        [Min(0.1f)] public float wheelbase;
        [Tooltip("The sharpest turn the tyres can hold, in metres per second squared. Faster means wider turns.")]
        [Min(0.1f)] public float corneringGrip;
        [Tooltip("How quickly sliding sideways stops, in metres per second squared.")]
        [Min(0f)] public float sideGrip;

        public static VanRules Default => new()
        {
            maxSpeed = 13.9f,
            reverseSpeed = 4f,
            acceleration = 5f,
            braking = 11f,
            rolling = 2.5f,
            maxSteer = 34f,
            steerSpeed = 130f,
            wheelbase = 1.8f,
            corneringGrip = 9f,
            sideGrip = 25f
        };
    }
}
