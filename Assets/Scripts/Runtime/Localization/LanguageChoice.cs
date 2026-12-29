namespace Etru.Localization
{
    /// <summary>Decides which language the game starts in and which one the L key switches to.</summary>
    public static class LanguageChoice
    {
        /// <summary>A fresh install (or a fresh browser on itch.io) starts in English.</summary>
        public const Language Default = Language.English;

        /// <summary>Uses the saved choice when there is a valid one, otherwise the default.</summary>
        public static Language FromSaved(int? saved)
        {
            if (saved.HasValue && (saved.Value == (int)Language.Serbian || saved.Value == (int)Language.English))
            {
                return (Language)saved.Value;
            }

            return Default;
        }

        public static Language Next(Language current) =>
            current == Language.English ? Language.Serbian : Language.English;
    }
}
