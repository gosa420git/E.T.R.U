using System;
using UnityEngine;

namespace Etru.Pub
{
    /// <summary>One kind of beer on the bar.</summary>
    [Serializable]
    public struct Beer
    {
        [Tooltip("Localization key of its name.")]
        public string nameKey;
        [Tooltip("Dinars.")]
        [Min(0)] public int price;
        [Tooltip("Millilitres it adds to the bladder. A dearer beer fills it with fewer rounds, so it saves time.")]
        [Min(0f)] public float fillMl;
    }
}
