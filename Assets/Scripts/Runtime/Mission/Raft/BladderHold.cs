using System;

namespace Etru.Mission
{
    /// <summary>
    /// How long Gordan can hold it on the way to the next job. After that the bladder leaks slowly, down to a
    /// rest that is always left, so he still arrives with something to clean with. Nobody loses.
    /// </summary>
    public sealed class BladderHold
    {
        private readonly float _leakMlPerSecond;
        private readonly float _keptMl;

        /// <param name="holdSeconds">Seconds before it starts to leak.</param>
        /// <param name="leakMlPerSecond">Millilitres lost per second after that.</param>
        /// <param name="keptMl">It never leaks below this.</param>
        public BladderHold(float holdSeconds, float leakMlPerSecond, float keptMl)
        {
            RemainingSeconds = Math.Max(0f, holdSeconds);
            _leakMlPerSecond = Math.Max(0f, leakMlPerSecond);
            _keptMl = Math.Max(0f, keptMl);
        }

        public float RemainingSeconds { get; private set; }

        /// <summary>The time is up and it leaks.</summary>
        public bool IsLeaking => RemainingSeconds <= 0f;

        /// <summary>Millilitres lost so far.</summary>
        public float LeakedMl { get; private set; }

        /// <summary>Runs the clock and returns what is left in the bladder.</summary>
        public float Tick(float deltaTime, float bladderMl)
        {
            if (deltaTime <= 0f)
            {
                return bladderMl;
            }

            float leakSeconds = Math.Max(0f, deltaTime - RemainingSeconds);
            RemainingSeconds = Math.Max(0f, RemainingSeconds - deltaTime);
            if (leakSeconds <= 0f || bladderMl <= _keptMl)
            {
                return bladderMl;
            }

            float leaked = Math.Min(bladderMl - _keptMl, _leakMlPerSecond * leakSeconds);
            LeakedMl += leaked;
            return bladderMl - leaked;
        }
    }
}
