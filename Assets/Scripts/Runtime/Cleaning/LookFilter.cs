using UnityEngine;

namespace Etru.Cleaning
{
    /// <summary>
    /// Browsers sometimes report one huge mouse movement while the pointer is locked. A hand speeds up
    /// over several frames, so a movement much faster than the one before it is cut down.
    /// </summary>
    public sealed class LookFilter
    {
        private readonly LookRules _rules;
        private float _lastSpeed;

        public LookFilter(LookRules rules) => _rules = rules;

        /// <param name="delta">Mouse movement of this frame in pixels.</param>
        public Vector2 Apply(Vector2 delta, float deltaTime)
        {
            if (deltaTime <= 0f)
            {
                return Vector2.zero;
            }

            float limit = Mathf.Clamp(_lastSpeed * _rules.maxSpeedUp, _rules.freeSpeed, _rules.maxSpeed);
            Vector2 filtered = Vector2.ClampMagnitude(delta, limit * deltaTime);
            _lastSpeed = filtered.magnitude / deltaTime;
            return filtered;
        }
    }
}
