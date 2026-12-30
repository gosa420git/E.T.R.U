using UnityEngine;

namespace Etru.Mission
{
    /// <summary>Keeps the last <see cref="Checkpoint"/> between two runs of the game (PlayerPrefs).</summary>
    public static class CheckpointStore
    {
        private const string Key = "etru.checkpoint";

        public static void Save(Checkpoint checkpoint)
        {
            PlayerPrefs.SetString(Key, checkpoint.ToText());
            // A browser only writes PlayerPrefs to its storage on Save.
            PlayerPrefs.Save();
        }

        public static bool TryLoad(out Checkpoint checkpoint) =>
            Checkpoint.TryParse(PlayerPrefs.GetString(Key, string.Empty), out checkpoint);

        public static void Clear()
        {
            PlayerPrefs.DeleteKey(Key);
            PlayerPrefs.Save();
        }
    }
}
