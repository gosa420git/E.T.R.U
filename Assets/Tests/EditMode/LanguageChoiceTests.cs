using Etru.Localization;
using NUnit.Framework;

namespace Etru.Tests
{
    public sealed class LanguageChoiceTests
    {
        [Test]
        public void NothingSaved_StartsInEnglish()
        {
            Assert.That(LanguageChoice.FromSaved(null), Is.EqualTo(Language.English));
        }

        [Test]
        public void SavedChoice_IsKept()
        {
            Assert.That(LanguageChoice.FromSaved((int)Language.Serbian), Is.EqualTo(Language.Serbian));
            Assert.That(LanguageChoice.FromSaved((int)Language.English), Is.EqualTo(Language.English));
        }

        [Test]
        public void BrokenSavedValue_FallsBackToEnglish()
        {
            Assert.That(LanguageChoice.FromSaved(7), Is.EqualTo(Language.English));
        }

        [Test]
        public void Next_SwitchesBetweenTheTwoLanguages()
        {
            Assert.That(LanguageChoice.Next(Language.English), Is.EqualTo(Language.Serbian));
            Assert.That(LanguageChoice.Next(Language.Serbian), Is.EqualTo(Language.English));
        }
    }
}
