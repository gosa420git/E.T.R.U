namespace Etru.Core
{
    /// <summary>A part of the scene that can stand still under a menu: walking or the cleaning.</summary>
    public interface IPauseSource
    {
        bool IsPaused { get; }

        /// <summary>It has the controls right now.</summary>
        bool IsPlaying { get; }

        /// <summary>Stops and gives the mouse back, as P does. A tip or a question uses it.</summary>
        void Pause();

        /// <summary>Asks for the mouse again. Play goes on once the browser gives it back.</summary>
        void Resume();
    }
}
