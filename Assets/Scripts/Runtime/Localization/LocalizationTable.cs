using System;
using System.Collections.Generic;
using UnityEngine;

namespace Etru.Localization
{
    /// <summary>Player-facing text of one part of the game, one row per key.</summary>
    [CreateAssetMenu(menuName = "E.T.R.U/Localization Table", fileName = "LocalizationTable")]
    public sealed class LocalizationTable : ScriptableObject
    {
        [Serializable]
        private struct Entry
        {
            public string key;
            [TextArea] public string serbian;
            [TextArea] public string english;
        }

        [SerializeField] private Entry[] entries = Array.Empty<Entry>();

        private Dictionary<string, Entry> _lookup;

        public bool TryGet(string key, Language language, out string text)
        {
            _lookup ??= BuildLookup();
            bool found = _lookup.TryGetValue(key, out Entry entry);
            text = language == Language.Serbian ? entry.serbian : entry.english;
            return found;
        }

        private Dictionary<string, Entry> BuildLookup()
        {
            var lookup = new Dictionary<string, Entry>(entries.Length);
            foreach (Entry entry in entries)
            {
                lookup[entry.key] = entry;
            }

            return lookup;
        }

        private void OnValidate() => _lookup = null;
    }
}
