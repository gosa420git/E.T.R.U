using UnityEngine;

namespace Etru.Core
{
    /// <summary>
    /// Remembers the scene in which Gordan already stands at the toilet, so its restart key skips the walk
    /// there. Going on to another scene forgets it, so every job starts at its door the first time.
    /// </summary>
    public static class RestartPoint
    {
        private static string _toiletScene;

        public static bool IsAtToilet(string scene) => scene == _toiletScene;

        public static void ReachToilet(string scene) => _toiletScene = scene;

        public static void Forget() => _toiletScene = null;

        /// <summary>The editor can keep static values between two Play sessions.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() => Forget();
    }
}
