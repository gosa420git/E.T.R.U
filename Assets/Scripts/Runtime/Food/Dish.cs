using System;
using UnityEngine;

namespace Etru.Food
{
    /// <summary>One dish of a food stand. Each dish fills Gordan's belly with a different amount of gas.</summary>
    [Serializable]
    public struct Dish
    {
        [Tooltip("Localization key of its name.")]
        public string nameKey;
        [Tooltip("Dinars.")]
        [Min(0)] public int price;
        [Tooltip("Part of the gas meter (0-1) it fills. The theatre starts with what he carries in.")]
        [Range(0f, 1f)] public float gas;
        [Tooltip("Seconds Gordan needs to eat it. He cannot walk meanwhile.")]
        [Min(0.1f)] public float eatSeconds;
    }
}
