using System;
using System.Collections.Generic;
using UnityEngine;

namespace Etru.Localization
{
    /// <summary>All player-facing text, one row per key.</summary>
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

        public string Get(string key, Language language)
        {
            _lookup ??= BuildLookup();

            // A visible marker makes a missing translation obvious while testing.
            if (!_lookup.TryGetValue(key, out Entry entry))
            {
                return $"#{key}";
            }

            return language == Language.Serbian ? entry.serbian : entry.english;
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
