namespace Etru.Walking
{
    /// <summary>Keeps the last thing for a moment after it is lost, so that its prompt does not flicker.</summary>
    public sealed class FocusHold<T> where T : class
    {
        private readonly float _keepSeconds;
        private float _secondsLeft;

        public FocusHold(float keepSeconds) => _keepSeconds = keepSeconds;

        public T Current { get; private set; }

        /// <param name="seen">What he looks at in this frame, or null.</param>
        /// <param name="isCurrentUsable">A thing that cannot be used any more is dropped at once.</param>
        public T Tick(T seen, bool isCurrentUsable, float deltaTime)
        {
            if (seen != null)
            {
                Current = seen;
                _secondsLeft = _keepSeconds;
                return Current;
            }

            _secondsLeft -= deltaTime;
            if (!isCurrentUsable || _secondsLeft <= 0f)
            {
                Current = null;
            }

            return Current;
        }

        public void Forget() => Current = null;
    }
}
