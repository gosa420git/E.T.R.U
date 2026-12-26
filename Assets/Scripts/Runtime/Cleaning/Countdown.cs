using System;

namespace Etru.Cleaning
{
    /// <summary>The time limit of a level. A limit of zero means the level has none.</summary>
    public sealed class Countdown
    {
        public Countdown(float limitSeconds)
        {
            HasLimit = limitSeconds > 0f;
            RemainingSeconds = Math.Max(0f, limitSeconds);
        }

        public bool HasLimit { get; }
        public float RemainingSeconds { get; private set; }
        public bool IsOver => HasLimit && RemainingSeconds <= 0f;

        public void Tick(float deltaTime) => RemainingSeconds = Math.Max(0f, RemainingSeconds - deltaTime);
    }
}
