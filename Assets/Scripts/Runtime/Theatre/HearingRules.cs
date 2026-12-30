using System;
using UnityEngine;

namespace Etru.Theatre
{
    /// <summary>When the audience hears the toilet, and how much patience it has.</summary>
    [Serializable]
    public struct HearingRules
    {
        [Tooltip("A sound is heard when it is louder than the hall by more than this many decibels. "
            + "At 0 a short fart (20 dB) goes unheard whenever the hall is above 20 dB.")]
        public float marginDecibels;
        [Tooltip("\"Psssst!\" warnings before the usher comes. The next time he is heard he is thrown out.")]
        [Min(0)] public int warnings;
        [Tooltip("Seconds after a warning in which the audience does not complain again.")]
        [Min(0f)] public float calmSeconds;
        [Tooltip("Seconds that the stream has to be heard before somebody complains about it.")]
        [Min(0.05f)] public float streamSeconds;

        [Header("The stream")]
        [Tooltip("Decibels of a full stream into the water of the bowl. It is loud.")]
        [Min(0f)] public float waterDecibels;
        [Tooltip("Decibels of a full stream onto the porcelain. It is quiet.")]
        [Min(0f)] public float porcelainDecibels;
        [Tooltip("Decibels of a full stream onto the tiles, the seat or the lid.")]
        [Min(0f)] public float splashDecibels;
        [Tooltip("Metres from the drain that the water reaches. A hit inside the bowl this close is a hit in the water.")]
        [Min(0f)] public float waterRadius;

        public static HearingRules Default => new()
        {
            marginDecibels = 0f,
            warnings = 3,
            calmSeconds = 2.5f,
            streamSeconds = 1.2f,
            waterDecibels = 26f,
            porcelainDecibels = 9f,
            splashDecibels = 15f,
            waterRadius = 0.1f
        };
    }
}
