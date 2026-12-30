using Etru.Money;
using UnityEngine;

namespace Etru.Mission
{
    /// <summary>
    /// What Gordan carries from one scene to the next: his money, his bladder, the gas in his belly and where the
    /// city leads him.
    /// Each scene on foot remembers how he came in, so a restart (R) puts back what he had at the door.
    /// </summary>
    public static class Journey
    {
        /// <summary>The way that the city shows, in the order of the story.</summary>
        public enum Leg
        {
            ToPostOffice = 0,
            ToPub = 1,
            ToRaft = 2,

            /// <summary>From the office, past the food stand in front of it, to the theatre.</summary>
            ToTheatre = 3,

            /// <summary>After the raft: the night at home, then in the morning from his house to the boss's office.</summary>
            ToOffice = 4
        }

        private static bool _hasStarted;
        private static string _entryScene;
        private static int _entryDinars;
        private static float _entryBladderMl;
        private static float _entryGasFill;

        public static Leg Current { get; set; }
        public static Wallet Wallet { get; private set; } = new();

        /// <summary>Millilitres in the bladder between two jobs.</summary>
        public static float BladderMl { get; set; }

        /// <summary>
        /// Gas in the belly (0-1). Food fills it; the theatre starts with what he brings and he lets it out there.
        /// </summary>
        public static float GasFill { get; set; }

        /// <summary>
        /// He went into the pub on his own, off the story. The pub then lets him out without a call and the city
        /// goes on with the same leg.
        /// </summary>
        public static bool IsPubVisit { get; set; }

        /// <summary>He just came out of such a visit, so the city puts him and the van in front of the pub.</summary>
        public static bool IsBackFromPub { get; set; }

        /// <summary>He has been paid for a job at least once.</summary>
        public static bool HasBeenPaid { get; private set; }

        /// <summary>
        /// Call it when a scene starts. The first scene of a game fills the bladder with startBladderMl.
        /// A restart of the same scene brings back how he came in.
        /// Returns true when he walked in from somewhere else, which is the moment to save a checkpoint.
        /// </summary>
        public static bool EnterScene(string scene, float startBladderMl)
        {
            if (!_hasStarted)
            {
                _hasStarted = true;
                BladderMl = startBladderMl;
            }

            if (scene == _entryScene)
            {
                Wallet = new Wallet(_entryDinars);
                BladderMl = _entryBladderMl;
                GasFill = _entryGasFill;
                return false;
            }

            _entryScene = scene;
            _entryDinars = Wallet.Dinars;
            _entryBladderMl = BladderMl;
            _entryGasFill = GasFill;
            return true;
        }

        /// <summary>What he carries now, to be saved for the scene he just walked into.</summary>
        public static Checkpoint Snapshot(string scene) =>
            new(scene, Current, Wallet.Dinars, BladderMl, GasFill, HasBeenPaid);

        /// <summary>The main menu's Continue: he goes on with what he had at the saved door.</summary>
        public static void Resume(Checkpoint checkpoint)
        {
            Reset();
            _hasStarted = true;
            Current = checkpoint.Leg;
            Wallet = new Wallet(checkpoint.Dinars);
            BladderMl = checkpoint.BladderMl;
            GasFill = checkpoint.GasFill;
            HasBeenPaid = checkpoint.HasBeenPaid;
        }

        public static void Payday(int dinars)
        {
            Wallet.Earn(dinars);
            HasBeenPaid = true;
        }

        /// <summary>The editor can keep static values between two Play sessions.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reset()
        {
            Current = Leg.ToPostOffice;
            Wallet = new Wallet();
            BladderMl = 0f;
            GasFill = 0f;
            HasBeenPaid = false;
            IsPubVisit = false;
            IsBackFromPub = false;
            _hasStarted = false;
            _entryScene = null;
            _entryDinars = 0;
            _entryBladderMl = 0f;
            _entryGasFill = 0f;
        }

#if UNITY_EDITOR
        /// <summary>The editor menu that starts the city at a later leg writes it here before Play.</summary>
        public const string EditorLegKey = "etru.journey.startLeg";

        /// <summary>Runs after <see cref="Reset"/> and before the first scene wakes up.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void TakeLegFromEditor()
        {
            int leg = UnityEditor.SessionState.GetInt(EditorLegKey, -1);
            if (leg >= 0)
            {
                UnityEditor.SessionState.EraseInt(EditorLegKey);
                Current = (Leg)leg;
            }
        }
#endif
    }
}
