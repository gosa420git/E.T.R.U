using System;

namespace Etru.Theatre
{
    /// <summary>
    /// The gas in Gordan's belly during the play. Space lets it out on purpose: a tap is a short fart, holding makes
    /// it longer and louder. When the meter is full it comes out by itself, unless he squeezes. A squeeze holds it
    /// for a while, but the longer he holds, the louder it is when it comes, and after the longest squeeze it slips out.
    /// </summary>
    public sealed class Gas
    {
        private readonly GasRules _rules;
        private float _fartTime;
        private float _fartLength;
        private bool _isSpaceFart;

        public Gas(GasRules rules, float fill)
        {
            _rules = rules;
            Fill = Clamp01(fill);
        }

        /// <summary>The gas meter, 0-1.</summary>
        public float Fill { get; private set; }

        /// <summary>The meter is full: it wants out now.</summary>
        public bool IsUrgent => Fill >= 1f;

        /// <summary>He squeezes against a full belly.</summary>
        public bool IsHolding { get; private set; }

        public float HeldSeconds { get; private set; }

        /// <summary>The squeeze will not last much longer.</summary>
        public bool IsSlipping => IsHolding && HeldSeconds >= _rules.slippingFromSeconds;

        /// <summary>How loud the held fart would be if he let it go now.</summary>
        public float HeldDecibels => _rules.heldStartDecibels + HeldSeconds * _rules.heldDecibelsPerSecond;

        public bool IsFarting => _fartLength > 0f;

        /// <summary>Loudness of the fart that sounds now, or zero.</summary>
        public float Decibels { get; private set; }

        /// <summary>Goes up by one with every new fart, so a listener can count each one once.</summary>
        public int FartCount { get; private set; }

        /// <summary>Gas that left the belly by any way since the start.</summary>
        public float ReleasedGas { get; private set; }

        /// <param name="spacePressed">Space went down in this frame.</param>
        /// <param name="spaceHeld">Space is down.</param>
        /// <param name="squeezing">Both mouse buttons are down and the mouse was pulled back far enough.</param>
        public void Tick(bool spacePressed, bool spaceHeld, bool squeezing, float deltaTime)
        {
            Fill = Math.Min(1f, Fill + _rules.risePerSecond * deltaTime);
            TickFart(spaceHeld && !squeezing, deltaTime);

            if (!IsFarting && spacePressed && !squeezing && Fill >= _rules.emptyBelow)
            {
                StartSpaceFart();
                return;
            }

            if (IsUrgent && !IsFarting)
            {
                TickFullBelly(squeezing, deltaTime);
            }
            else
            {
                IsHolding = false;
                HeldSeconds = 0f;
            }
        }

        private void TickFullBelly(bool squeezing, float deltaTime)
        {
            if (squeezing)
            {
                IsHolding = true;
                HeldSeconds += deltaTime;
                if (HeldSeconds >= _rules.maxHoldSeconds)
                {
                    LetOut(HeldDecibels);
                }

                return;
            }

            // He let go of a squeeze, or never squeezed.
            LetOut(IsHolding ? HeldDecibels : _rules.forcedDecibels);
        }

        private void LetOut(float decibels)
        {
            IsHolding = false;
            HeldSeconds = 0f;
            Begin(_rules.forcedSeconds, false);
            Decibels = decibels;
            Release(_rules.forcedGas);
        }

        private void StartSpaceFart()
        {
            Begin(_rules.shortSeconds, true);
            Decibels = _rules.shortDecibels;
            Release(_rules.shortGas);
        }

        private void Begin(float length, bool isSpaceFart)
        {
            _fartTime = 0f;
            _fartLength = length;
            _isSpaceFart = isSpaceFart;
            FartCount++;
        }

        /// <summary>A held Space keeps a fart going past its tap, longer and louder, until the gas runs out.</summary>
        private void TickFart(bool spaceHeld, float deltaTime)
        {
            if (!IsFarting)
            {
                Decibels = 0f;
                return;
            }

            _fartTime += deltaTime;
            bool isLong = _isSpaceFart && spaceHeld && _fartTime > _rules.tapSeconds && Fill > 0f;
            if (isLong)
            {
                _fartLength = Math.Max(_fartLength, _fartTime + deltaTime);
                Release(_rules.longGasPerSecond * deltaTime);
                Decibels = Math.Min(_rules.longMaxDecibels,
                    _rules.shortDecibels + (_fartTime - _rules.tapSeconds) * _rules.longDecibelsPerSecond);
                return;
            }

            if (_fartTime >= _fartLength)
            {
                _fartLength = 0f;
                Decibels = 0f;
            }
        }

        private void Release(float gas)
        {
            float released = Math.Min(Fill, gas);
            Fill -= released;
            ReleasedGas += released;
        }

        private static float Clamp01(float value) => Math.Max(0f, Math.Min(1f, value));
    }
}
