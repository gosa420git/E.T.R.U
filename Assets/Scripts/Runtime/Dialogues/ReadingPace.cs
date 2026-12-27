using System;
using UnityEngine;

namespace Etru.Dialogues
{
    /// <summary>How long a subtitle stays, so a longer translation also gets more time.</summary>
    [Serializable]
    public struct ReadingPace
    {
        [Min(0f)] public float secondsPerCharacter;
        [Min(0f)] public float minSeconds;

        public static ReadingPace Default => new() { secondsPerCharacter = 0.06f, minSeconds = 1.8f };

        public float SecondsFor(string text) => Math.Max(minSeconds, text.Length * secondsPerCharacter);
    }
}
