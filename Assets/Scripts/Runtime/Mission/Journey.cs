using Etru.Money;
using UnityEngine;

namespace Etru.Mission
{
    /// <summary>
    /// What Gordan carries from one scene to the next: his money, his bladder and where the city leads him.
    /// Each scene on foot remembers how he came in, so a restart (R) puts back what he had at the door.
    /// </summary>
    public static class Journey
    {
        /// <summary>The way that the city shows, in the order of the story.</summary>
        public enum Leg
        {
            ToPostOffice = 0,
            ToPub = 1,
            ToRaft = 2
        }

        private static bool _hasStarted;
        private static string _entryScene;
        private static int _entryDinars;
        private static float _entryBladderMl;

        public static Leg Current { get; set; }
        public static Wallet Wallet { get; private set; } = new();

        /// <summary>Millilitres in the bladder between two jobs.</summary>
        public static float BladderMl { get; set; }

        /// <summary>He has been paid for a job at least once.</summary>
        public static bool HasBeenPaid { get; private set; }

        /// <summary>
        /// Call it when a scene starts. The first scene of a game fills the bladder with startBladderMl.
        /// A restart of the same scene brings back how he came in.
        /// </summary>
        public static void EnterScene(string scene, float startBladderMl)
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
                return;
            }

            _entryScene = scene;
            _entryDinars = Wallet.Dinars;
            _entryBladderMl = BladderMl;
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
            HasBeenPaid = false;
            _hasStarted = false;
            _entryScene = null;
            _entryDinars = 0;
            _entryBladderMl = 0f;
        }
    }
}
