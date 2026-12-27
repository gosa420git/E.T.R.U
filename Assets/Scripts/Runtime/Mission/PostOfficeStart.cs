using UnityEngine;

namespace Etru.Mission
{
    /// <summary>Where the post office scene starts. It outlives a restart, so nobody has to walk in again.</summary>
    public static class PostOfficeStart
    {
        public enum Place
        {
            Entrance,
            Toilet
        }

        public static Place Current { get; set; }

        /// <summary>The editor can keep static values between two Play sessions.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() => Current = Place.Entrance;
    }
}
