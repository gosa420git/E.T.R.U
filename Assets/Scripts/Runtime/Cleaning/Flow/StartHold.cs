using UnityEngine;

namespace Etru.Cleaning
{
    /// <summary>
    /// The challenge before the stream starts: keep the cursor inside a wandering circle.
    /// The total time inside earns a better colour, and a cursor outside at the very end costs some of it.
    /// </summary>
    public sealed class StartHold
    {
        private const float EaseInSeconds = 0.4f;
        private const float SecondSwing = 1.7f;
        private const float SecondSwingWeight = 0.35f;

        private readonly StartHoldRules _rules;
        private Vector2 _phase;
        private float _elapsed;
        private float _insideSeconds;

        public StartHold(StartHoldRules rules) => _rules = rules;

        /// <summary>Offset from the middle of the screen in shares of its height, +Y up.</summary>
        public Vector2 Circle { get; private set; }
        public Vector2 Cursor { get; private set; }
        public float CircleRadius => _rules.circleRadius;
        public bool IsInside => (Cursor - Circle).sqrMagnitude <= _rules.circleRadius * _rules.circleRadius;
        public float Progress => Mathf.Clamp01(_elapsed / _rules.seconds);

        /// <summary>The colour the player would get if the challenge ended now.</summary>
        public StartGrade Grade
        {
            get
            {
                float share = _insideSeconds / _rules.seconds;
                StartGrade earned = share >= _rules.greenShare ? StartGrade.Green
                    : share >= _rules.orangeShare ? StartGrade.Orange
                    : StartGrade.Red;
                int lost = IsInside ? 0 : _rules.outsidePenalty;
                return (StartGrade)Mathf.Max((int)StartGrade.Red, (int)earned - lost);
            }
        }

        /// <param name="phase">Two random angles in radians, so the circle never moves the same way twice.</param>
        public void Begin(Vector2 phase)
        {
            _phase = phase;
            _elapsed = 0f;
            _insideSeconds = 0f;
            Circle = Vector2.zero;
            Cursor = Vector2.zero;
        }

        /// <summary>Returns true when the time is up.</summary>
        public bool Tick(Vector2 mouseDelta, float deltaTime)
        {
            _elapsed += deltaTime;
            Circle = CircleAt(_elapsed);
            Cursor = Vector2.ClampMagnitude(Cursor + mouseDelta * _rules.cursorPerPixel, 0.45f);

            if (IsInside)
            {
                _insideSeconds += deltaTime;
            }

            return _elapsed >= _rules.seconds;
        }

        private Vector2 CircleAt(float time)
        {
            float angle = time * _rules.circleFrequency * Mathf.PI * 2f;
            float reach = _rules.circleRange * Mathf.Clamp01(time / EaseInSeconds);
            return reach * new Vector2(Swing(angle, _phase.x), Swing(angle * 0.8f, _phase.y));
        }

        private static float Swing(float angle, float phase) =>
            (1f - SecondSwingWeight) * Mathf.Sin(angle + phase)
            + SecondSwingWeight * Mathf.Sin(angle * SecondSwing + phase * 2f);
    }
}
