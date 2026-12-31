using System;

namespace Etru.Core
{
    /// <summary>The window over the whole screen that shows the tips and asks yes-or-no questions.</summary>
    public interface IModalScreen
    {
        /// <summary>A tip or a question is on the screen and the game waits under it.</summary>
        bool IsOpen { get; }

        /// <summary>Asks a question in a window of its own. The answer is true for the first button.</summary>
        void Ask(string titleKey, string bodyKey, string yesKey, string noKey, Action<bool> answer);
    }

    /// <summary>The modal window of the scene. Every scene on foot has one; the pause menu steps aside for it.</summary>
    public static class ModalScreen
    {
        public static IModalScreen Current { get; set; }

        public static bool IsOpen => Current is { IsOpen: true };
    }
}
