using System;

namespace Etru.Cleaning
{
    /// <summary>
    /// The lid lies on the seat, so they can only be lifted in that order.
    /// Openness goes from 0 (down) to 1 (up).
    /// </summary>
    public sealed class CoverStack
    {
        private readonly float _liftSeconds;
        private bool _isLidLifted;
        private bool _isSeatLifted;

        public CoverStack(bool lidStartsDown, bool seatStartsDown, float liftSeconds)
        {
            _liftSeconds = liftSeconds;
            _isLidLifted = !lidStartsDown;
            // A seat that is up holds the lid up too, so a closed lid always means the seat is down.
            _isSeatLifted = !seatStartsDown && _isLidLifted;
            LidOpenness = _isLidLifted ? 1f : 0f;
            SeatOpenness = _isSeatLifted ? 1f : 0f;
        }

        public float LidOpenness { get; private set; }
        public float SeatOpenness { get; private set; }

        /// <summary>The bowl is still covered by the lid.</summary>
        public bool IsLidDown => !_isLidLifted;

        /// <summary>Starts to lift the top part that is still down.</summary>
        public void LiftNext()
        {
            _isSeatLifted = _isLidLifted;
            _isLidLifted = true;
        }

        /// <summary>Returns true while something is moving.</summary>
        public bool Tick(float deltaTime)
        {
            float lid = Raise(LidOpenness, _isLidLifted, deltaTime);
            float seat = Raise(SeatOpenness, _isSeatLifted, deltaTime);
            bool moved = lid != LidOpenness || seat != SeatOpenness;
            LidOpenness = lid;
            SeatOpenness = seat;
            return moved;
        }

        private float Raise(float openness, bool isLifted, float deltaTime) =>
            isLifted ? Math.Min(1f, openness + deltaTime / _liftSeconds) : openness;
    }
}
