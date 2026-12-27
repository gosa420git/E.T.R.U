using System;
using UnityEngine;

namespace Etru.Driving
{
    [Serializable]
    public struct ChaseRules
    {
        [Tooltip("Degrees the camera looks down when the player leaves the mouse alone.")]
        [Range(0f, 80f)] public float restPitch;
        [Range(-10f, 80f)] public float minPitch;
        [Range(0f, 85f)] public float maxPitch;
        [Tooltip("Degrees per pixel of mouse movement.")]
        [Min(0.001f)] public float degreesPerPixel;
        [Tooltip("How quickly the camera swings behind the van. Higher is quicker.")]
        [Min(0.1f)] public float followSharpness;
        [Tooltip("Seconds without mouse movement before it goes back behind a moving van.")]
        [Min(0f)] public float returnDelay;
        [Tooltip("How quickly it goes back. Higher is quicker.")]
        [Min(0.1f)] public float returnSharpness;
        [Tooltip("Closer than this, in metres, a wall is pushing the camera into the van and it starts to rise.")]
        [Min(0.1f)] public float clearDistance;
        [Tooltip("Metres it rises when it is all the way in, so it looks over the roof.")]
        [Min(0f)] public float roofLift;

        public static ChaseRules Default => new()
        {
            restPitch = 14f,
            minPitch = 3f,
            maxPitch = 60f,
            degreesPerPixel = 0.09f,
            followSharpness = 4f,
            returnDelay = 1.2f,
            returnSharpness = 2.5f,
            clearDistance = 4.5f,
            roofLift = 2.6f
        };
    }
}
