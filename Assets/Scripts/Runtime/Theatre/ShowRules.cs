using System;
using UnityEngine;

namespace Etru.Theatre
{
    /// <summary>One part of the play, as loud as the hall is while it lasts.</summary>
    [Serializable]
    public struct ShowSegment
    {
        public HallSound sound;
        [Min(0.5f)] public float seconds;
        [Tooltip("Noise of the hall in decibels, as the toilet hears it through the wall.")]
        [Min(0f)] public float decibels;

        public ShowSegment(HallSound sound, float seconds, float decibels)
        {
            this.sound = sound;
            this.seconds = seconds;
            this.decibels = decibels;
        }
    }

    /// <summary>The play from the toilet's side: a list of loud and quiet parts that repeats.</summary>
    [Serializable]
    public struct ShowRules
    {
        [Tooltip("The play starts with applause, and after the last part it starts again from the first.")]
        public ShowSegment[] segments;
        [Tooltip("Seconds in which the noise goes over from one part to the next.")]
        [Min(0f)] public float fadeSeconds;
        [Tooltip("How much the noise goes up and down inside one part, in decibels.")]
        [Min(0f)] public float wobbleDecibels;
        [Tooltip("How fast it goes up and down, in waves per second.")]
        [Min(0f)] public float wobbleSpeed;
        [Tooltip("Seconds before the next part when the display tells what comes next.")]
        [Min(0f)] public float announceSeconds;

        public static ShowRules Default => new()
        {
            segments = new[]
            {
                new ShowSegment(HallSound.Applause, 6f, 42f),
                new ShowSegment(HallSound.Talking, 9f, 14f),
                new ShowSegment(HallSound.Laughter, 3.5f, 32f),
                new ShowSegment(HallSound.Talking, 7f, 13f),
                new ShowSegment(HallSound.Music, 10f, 27f),
                new ShowSegment(HallSound.Silence, 4f, 5f),
                new ShowSegment(HallSound.Talking, 8f, 15f),
                new ShowSegment(HallSound.Drums, 5f, 38f),
                new ShowSegment(HallSound.Talking, 6f, 12f),
                new ShowSegment(HallSound.Laughter, 4f, 34f),
                new ShowSegment(HallSound.Talking, 9f, 14f),
                new ShowSegment(HallSound.Applause, 5f, 40f)
            },
            fadeSeconds = 0.8f,
            wobbleDecibels = 2.5f,
            wobbleSpeed = 0.7f,
            announceSeconds = 3f
        };
    }
}
