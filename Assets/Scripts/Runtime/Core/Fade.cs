using System;

namespace Etru.Core
{
    /// <summary>How dark the screen is, from 0 (clear) to 1 (black). A scene starts black and clears up.</summary>
    public sealed class Fade
    {
        private readonly float _seconds;
        private bool _goesDark;

        public Fade(float seconds) => _seconds = seconds;

        public float Darkness { get; private set; } = 1f;

        /// <summary>The screen went fully black after a call to <see cref="GoDark"/>.</summary>
        public bool IsDark => _goesDark && Darkness >= 1f;

        public void GoDark() => _goesDark = true;

        public void Tick(float deltaTime)
        {
            float step = _seconds > 0f ? deltaTime / _seconds : 1f;
            Darkness = Math.Clamp(Darkness + (_goesDark ? step : -step), 0f, 1f);
        }
    }
}
