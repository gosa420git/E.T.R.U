using System;
using UnityEngine;

namespace Etru.Localization
{
    /// <summary>Gives the scene access to translated text and remembers the chosen language.</summary>
    public sealed class Localizer : MonoBehaviour
    {
        private const string LanguagePrefKey = "etru.language";

        [SerializeField] private LocalizationTable[] tables = Array.Empty<LocalizationTable>();

        public event Action LanguageChanged;

        public Language Current { get; private set; }

        private void Awake()
        {
            int? saved = PlayerPrefs.HasKey(LanguagePrefKey) ? PlayerPrefs.GetInt(LanguagePrefKey) : (int?)null;
            Current = LanguageChoice.FromSaved(saved);
        }

        public string Get(string key)
        {
            foreach (LocalizationTable table in tables)
            {
                if (table.TryGet(key, Current, out string text))
                {
                    return text;
                }
            }

            // A visible marker makes a missing translation obvious while testing.
            return $"#{key}";
        }

        public string Format(string key, params object[] args) => string.Format(Get(key), args);

        public void Toggle()
        {
            Current = LanguageChoice.Next(Current);
            PlayerPrefs.SetInt(LanguagePrefKey, (int)Current);
            LanguageChanged?.Invoke();
        }
    }
}
