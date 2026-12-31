using UnityEngine;

namespace Etru.Tutorial
{
    /// <summary>
    /// The tutorial of the prologue: every part of the game calls <see cref="Raise"/> the first time something new
    /// happens, and <c>TutorialHud</c> shows the tip marked as new. A new game starts the tips again.
    /// </summary>
    public static class Tips
    {
        public const string Walk = "walk";
        public const string Tasks = "tasks";
        public const string Use = "use";
        public const string Bladder = "bladder";
        public const string Money = "money";
        public const string Map = "map";
        public const string Van = "van";
        public const string Clean = "clean";
        public const string Penalties = "penalties";
        public const string Time = "time";
        public const string Pub = "pub";
        public const string Phone = "phone";
        public const string Food = "food";
        public const string Squeeze = "squeeze";
        public const string Fart = "fart";

        /// <summary>The boss's toilet. Its tip looks like the start of a boss fight.</summary>
        public const string Boss = "boss";

        private const string PrefKey = "etru.tutorial";

        private static TutorialLog _log;

        private static TutorialLog Log => _log ??= TutorialLog.FromText(PlayerPrefs.GetString(PrefKey, string.Empty));

        public static bool HasSeen(string id) => Log.HasSeen(id);

        public static void Raise(string id)
        {
            if (Log.Raise(id))
            {
                PlayerPrefs.SetString(PrefKey, Log.ToText());
                PlayerPrefs.Save();
            }
        }

        public static bool TryNext(out string id) => Log.TryNext(out id);

        /// <summary>New game: every tip is new again.</summary>
        public static void StartOver()
        {
            Log.Clear();
            PlayerPrefs.DeleteKey(PrefKey);
            PlayerPrefs.Save();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Forget() => _log = null;
    }
}
