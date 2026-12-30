using System;
using System.Globalization;

namespace Etru.Mission
{
    /// <summary>
    /// Where a saved game goes on: the scene Gordan last walked into and what he carried at its door.
    /// It turns into one line of text, so it fits into PlayerPrefs on Windows and in a browser.
    /// </summary>
    public readonly struct Checkpoint : IEquatable<Checkpoint>
    {
        private const string Version = "1";
        private const char Separator = '|';

        public Checkpoint(string scene, Journey.Leg leg, int dinars, float bladderMl, float gasFill, bool hasBeenPaid)
        {
            Scene = scene;
            Leg = leg;
            Dinars = dinars;
            BladderMl = bladderMl;
            GasFill = gasFill;
            HasBeenPaid = hasBeenPaid;
        }

        public string Scene { get; }
        public Journey.Leg Leg { get; }
        public int Dinars { get; }
        public float BladderMl { get; }
        public float GasFill { get; }
        public bool HasBeenPaid { get; }

        public string ToText() => string.Join(Separator.ToString(),
            Version,
            Scene,
            ((int)Leg).ToString(CultureInfo.InvariantCulture),
            Dinars.ToString(CultureInfo.InvariantCulture),
            BladderMl.ToString("R", CultureInfo.InvariantCulture),
            GasFill.ToString("R", CultureInfo.InvariantCulture),
            HasBeenPaid ? "1" : "0");

        /// <summary>Anything broken or from another version counts as no save at all.</summary>
        public static bool TryParse(string text, out Checkpoint checkpoint)
        {
            checkpoint = default;
            if (string.IsNullOrEmpty(text))
            {
                return false;
            }

            string[] parts = text.Split(Separator);
            if (parts.Length != 7 || parts[0] != Version || string.IsNullOrEmpty(parts[1]))
            {
                return false;
            }

            const NumberStyles number = NumberStyles.Float;
            CultureInfo culture = CultureInfo.InvariantCulture;
            if (!int.TryParse(parts[2], NumberStyles.Integer, culture, out int leg)
                || !Enum.IsDefined(typeof(Journey.Leg), leg)
                || !int.TryParse(parts[3], NumberStyles.Integer, culture, out int dinars) || dinars < 0
                || !float.TryParse(parts[4], number, culture, out float bladderMl) || bladderMl < 0f
                || !float.TryParse(parts[5], number, culture, out float gasFill) || gasFill < 0f
                || (parts[6] != "0" && parts[6] != "1"))
            {
                return false;
            }

            checkpoint = new Checkpoint(parts[1], (Journey.Leg)leg, dinars, bladderMl, gasFill, parts[6] == "1");
            return true;
        }

        public bool Equals(Checkpoint other) => Scene == other.Scene && Leg == other.Leg && Dinars == other.Dinars
            && BladderMl.Equals(other.BladderMl) && GasFill.Equals(other.GasFill) && HasBeenPaid == other.HasBeenPaid;

        public override bool Equals(object obj) => obj is Checkpoint other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(Scene, Leg, Dinars, BladderMl, GasFill, HasBeenPaid);
    }
}
