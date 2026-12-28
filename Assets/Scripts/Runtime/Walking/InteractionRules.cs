using System;
using UnityEngine;

namespace Etru.Walking
{
    /// <summary>How easy it is to choose a thing by looking at it.</summary>
    [Serializable]
    public struct InteractionRules
    {
        [Tooltip("How far away he can reach things, in metres from his eyes.")]
        [Min(0.1f)] public float reach;
        [Tooltip("How far beside a thing he can look and still use it, in metres. Smaller than his own radius.")]
        [Range(0.01f, 0.25f)] public float aimRadius;
        [Tooltip("The thing he looks at already stays in reach for this many metres more.")]
        [Min(0f)] public float keepReach;
        [Tooltip("The thing he looks at stays chosen for this many seconds after he lost it.")]
        [Min(0f)] public float keepSeconds;

        public static InteractionRules Default => new()
        {
            reach = 2.3f, aimRadius = 0.18f, keepReach = 0.35f, keepSeconds = 0.2f
        };
    }
}
