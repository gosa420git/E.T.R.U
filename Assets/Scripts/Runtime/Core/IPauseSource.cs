namespace Etru.Core
{
    /// <summary>A part of the scene that can stand still under the pause menu: walking or the cleaning.</summary>
    public interface IPauseSource
    {
        bool IsPaused { get; }

        /// <summary>Asks for the mouse again. Play goes on once the browser gives it back.</summary>
        void Resume();
    }
}
