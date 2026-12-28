using System;

namespace Etru.Cleaning
{
    /// <summary>The ammunition: a tank that drains while the stream is on and fills up with beer.</summary>
    public sealed class Bladder
    {
        public Bladder(float capacityMl, float startMl)
        {
            if (capacityMl <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(capacityMl));
            }

            CapacityMl = capacityMl;
            CurrentMl = Math.Clamp(startMl, 0f, capacityMl);
        }

        public float CapacityMl { get; }
        public float CurrentMl { get; private set; }
        public float Fill => CurrentMl / CapacityMl;
        public bool IsEmpty => CurrentMl <= 0f;

        /// <summary>Takes up to the requested amount and returns what was really available.</summary>
        public float Drain(float requestedMl)
        {
            float drained = Math.Clamp(requestedMl, 0f, CurrentMl);
            CurrentMl -= drained;
            return drained;
        }

        /// <summary>Adds up to the requested amount and returns what still fitted in.</summary>
        public float Add(float requestedMl)
        {
            float added = Math.Clamp(requestedMl, 0f, CapacityMl - CurrentMl);
            CurrentMl += added;
            return added;
        }
    }
}
