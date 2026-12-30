using System;

namespace Etru.Theatre
{
    /// <summary>
    /// The people in the hall. They hear every sound from the toilet that is louder than the play: each fart once,
    /// and the stream when it goes on for a while. Each time they hiss "Psssst!", and once they have run out of
    /// warnings the next sound brings the usher.
    /// </summary>
    public sealed class Audience
    {
        private readonly HearingRules _rules;
        private int _lastHeardFart;
        private float _calm;
        private float _streamHeard;

        public Audience(HearingRules rules)
        {
            _rules = rules;
        }

        public int Warnings { get; private set; }

        public int WarningsLeft => Math.Max(0, _rules.warnings - Warnings);

        public bool HasEjected { get; private set; }

        /// <summary>Something from the toilet is louder than the hall in this frame.</summary>
        public bool CanHear { get; private set; }

        /// <param name="fartDecibels">Loudness of the fart that sounds now, or zero.</param>
        /// <param name="fartCount">Number of the fart (Gas.FartCount), so each one is heard once.</param>
        public AudienceReaction Tick(
            float fartDecibels, int fartCount, float streamDecibels, float hallDecibels, float deltaTime)
        {
            if (HasEjected)
            {
                return AudienceReaction.None;
            }

            _calm = Math.Max(0f, _calm - deltaTime);
            float limit = hallDecibels + _rules.marginDecibels;
            bool hearsFart = fartDecibels > 0f && fartDecibels > limit;
            bool hearsStream = streamDecibels > 0f && streamDecibels > limit;
            CanHear = hearsFart || hearsStream;

            _streamHeard = hearsStream ? _streamHeard + deltaTime : Math.Max(0f, _streamHeard - deltaTime);
            bool newFart = hearsFart && fartCount != _lastHeardFart;
            bool longStream = _streamHeard >= _rules.streamSeconds;
            if (_calm > 0f || !(newFart || longStream))
            {
                return AudienceReaction.None;
            }

            if (newFart)
            {
                _lastHeardFart = fartCount;
            }

            _streamHeard = 0f;
            _calm = _rules.calmSeconds;
            if (Warnings < _rules.warnings)
            {
                Warnings++;
                return AudienceReaction.Warning;
            }

            HasEjected = true;
            return AudienceReaction.Ejection;
        }
    }
}
