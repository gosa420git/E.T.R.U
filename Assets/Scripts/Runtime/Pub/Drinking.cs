using System;

namespace Etru.Pub
{
    /// <summary>One beer on its way into the bladder. It flows in evenly while Gordan drinks.</summary>
    public sealed class Drinking
    {
        private readonly float _seconds;
        private float _poured;

        public Drinking(Beer beer, float seconds)
        {
            if (seconds <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(seconds));
            }

            Beer = beer;
            _seconds = seconds;
        }

        public Beer Beer { get; }
        public float Elapsed { get; private set; }
        public float Progress => Math.Clamp(Elapsed / _seconds, 0f, 1f);
        public bool IsDone => Elapsed >= _seconds;

        /// <summary>Returns the millilitres that reach the bladder in this step.</summary>
        public float Tick(float deltaTime)
        {
            Elapsed += Math.Max(0f, deltaTime);
            float target = Beer.fillMl * Progress;
            float step = target - _poured;
            _poured = target;
            return step;
        }
    }
}
