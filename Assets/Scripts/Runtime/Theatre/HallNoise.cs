using System;

namespace Etru.Theatre
{
    /// <summary>
    /// How loud the hall is behind the wall of the toilet. The play runs through its parts and starts again;
    /// between two parts the noise glides over, and inside a part it moves a little, like a real audience.
    /// </summary>
    public sealed class HallNoise
    {
        private readonly ShowRules _rules;
        private int _index;
        private float _inSegment;
        private float _time;
        private float _fromDecibels;

        public HallNoise(ShowRules rules)
        {
            if (rules.segments == null || rules.segments.Length == 0)
            {
                throw new ArgumentException("The play needs at least one part.", nameof(rules));
            }

            _rules = rules;
            _fromDecibels = rules.segments[0].decibels;
            Decibels = _fromDecibels;
        }

        /// <summary>Noise of the hall now, in decibels.</summary>
        public float Decibels { get; private set; }

        public HallSound Sound => Current.sound;

        public HallSound NextSound => _rules.segments[(_index + 1) % _rules.segments.Length].sound;

        public float SecondsToNext => Math.Max(0f, Current.seconds - _inSegment);

        /// <summary>The next part comes soon, so the display can warn about it.</summary>
        public bool IsNextAnnounced => SecondsToNext <= _rules.announceSeconds;

        private ShowSegment Current => _rules.segments[_index];

        public void Tick(float deltaTime)
        {
            _time += deltaTime;
            _inSegment += deltaTime;
            while (_inSegment >= Current.seconds)
            {
                _inSegment -= Current.seconds;
                _fromDecibels = Current.decibels;
                _index = (_index + 1) % _rules.segments.Length;
            }

            float glide = _rules.fadeSeconds > 0f ? Math.Min(1f, _inSegment / _rules.fadeSeconds) : 1f;
            float level = _fromDecibels + (Current.decibels - _fromDecibels) * Smooth(glide);
            Decibels = Math.Max(0f, level + Wobble());
        }

        /// <summary>Two slow waves of different speed, so the noise never repeats in an obvious way.</summary>
        private float Wobble()
        {
            double phase = _time * _rules.wobbleSpeed * Math.PI * 2.0;
            return _rules.wobbleDecibels * (float)(0.65 * Math.Sin(phase) + 0.35 * Math.Sin(phase * 2.7 + 1.3));
        }

        private static float Smooth(float t) => t * t * (3f - 2f * t);
    }
}
