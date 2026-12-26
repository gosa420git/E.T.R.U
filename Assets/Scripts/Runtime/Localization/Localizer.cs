using System;
using UnityEngine;

namespace Etru.Localization
{
    /// <summary>Gives the scene access to translated text and remembers the chosen language.</summary>
    public sealed class Localizer : MonoBehaviour
    {
        private const string LanguagePrefKey = "etru.language";

        [SerializeField] private LocalizationTable table;

        public event Action LanguageChanged;

        public Language Current { get; private set; }

        private void Awake()
        {
            Current = (Language)PlayerPrefs.GetInt(LanguagePrefKey, (int)Language.Serbian);
        }

        public string Get(string key) => table.Get(key, Current);

        public string Format(string key, params object[] args) => string.Format(Get(key), args);

        public void Toggle()
        {
            Current = Current == Language.Serbian ? Language.English : Language.Serbian;
            PlayerPrefs.SetInt(LanguagePrefKey, (int)Current);
            LanguageChanged?.Invoke();
        }
    }
}
