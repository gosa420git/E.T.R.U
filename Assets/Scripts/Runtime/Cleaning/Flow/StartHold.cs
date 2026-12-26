using UnityEngine;

namespace Etru.Cleaning
{
    public enum StartHoldResult
    {
        Running = 0,
        Passed = 1,
        Failed = 2
    }

    /// <summary>
    /// The challenge before the stream starts: keep the cursor inside a wandering circle.
    /// It is passed with enough time inside and only if the cursor is inside at the very end.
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

        /// <summary>Share of the time so far that was spent inside (0-1).</summary>
        public float InsideShare => _elapsed > 0f ? _insideSeconds / _elapsed : 1f;

        /// <param name="phase">Two random angles in radians, so the circle never moves the same way twice.</param>
        public void Begin(Vector2 phase)
        {
            _phase = phase;
            _elapsed = 0f;
            _insideSeconds = 0f;
            Circle = Vector2.zero;
            Cursor = Vector2.zero;
        }

        public StartHoldResult Tick(Vector2 mouseDelta, float deltaTime)
        {
            _elapsed += deltaTime;
            Circle = CircleAt(_elapsed);
            Cursor = Vector2.ClampMagnitude(Cursor + mouseDelta * _rules.cursorPerPixel, 0.45f);

            if (IsInside)
            {
                _insideSeconds += deltaTime;
            }

            if (_elapsed < _rules.seconds)
            {
                return StartHoldResult.Running;
            }

            return IsInside && InsideShare >= _rules.requiredShare
                ? StartHoldResult.Passed
                : StartHoldResult.Failed;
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
