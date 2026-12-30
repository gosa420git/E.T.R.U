using System;
using UnityEngine;

namespace Etru.Theatre
{
    /// <summary>The burrito at work: how fast the gas builds up, and how loud each way of letting it out is.</summary>
    [Serializable]
    public struct GasRules
    {
        [Header("Building up")]
        [Tooltip("Part of the gas meter (0-1) that the burrito adds every second.")]
        [Min(0f)] public float risePerSecond;
        [Tooltip("Below this there is too little gas for a fart.")]
        [Range(0f, 0.5f)] public float emptyBelow;

        [Header("Space: a short tap and a long hold")]
        [Tooltip("A press shorter than this is a short fart.")]
        [Min(0.05f)] public float tapSeconds;
        [Tooltip("Even a tap sounds this long.")]
        [Min(0.05f)] public float shortSeconds;
        [Tooltip("Gas that a short fart lets out (0-1).")]
        [Range(0f, 1f)] public float shortGas;
        [Tooltip("Decibels of a short fart. A long one starts here.")]
        [Min(0f)] public float shortDecibels;
        [Tooltip("Gas that a long fart lets out every second after the tap.")]
        [Min(0f)] public float longGasPerSecond;
        [Tooltip("How much louder a long fart gets every second it is held.")]
        [Min(0f)] public float longDecibelsPerSecond;
        [Min(0f)] public float longMaxDecibels;

        [Header("A full belly and squeezing")]
        [Tooltip("When the meter is full, the gas comes out by itself unless he squeezes. Gas it lets out (0-1).")]
        [Range(0f, 1f)] public float forcedGas;
        [Tooltip("Decibels of a fart that came out by itself without squeezing.")]
        [Min(0f)] public float forcedDecibels;
        [Tooltip("Seconds that a fart which came out by itself, or after squeezing, sounds.")]
        [Min(0.05f)] public float forcedSeconds;
        [Tooltip("Pixels the mouse has to be pulled back, with both buttons down, before it counts as squeezing.")]
        [Min(0f)] public float squeezePullPixels;
        [Tooltip("Longest squeeze. After it the fart slips out by itself.")]
        [Min(0.5f)] public float maxHoldSeconds;
        [Tooltip("From here on the display warns that it is about to slip out.")]
        [Min(0f)] public float slippingFromSeconds;
        [Tooltip("Decibels of a fart that is let go at the very start of a squeeze.")]
        [Min(0f)] public float heldStartDecibels;
        [Tooltip("Every second of squeezing makes it this much louder.")]
        [Min(0f)] public float heldDecibelsPerSecond;

        public static GasRules Default => new()
        {
            risePerSecond = 0.0045f,
            emptyBelow = 0.03f,
            tapSeconds = 0.25f,
            shortSeconds = 0.45f,
            shortGas = 0.06f,
            shortDecibels = 20f,
            longGasPerSecond = 0.12f,
            longDecibelsPerSecond = 9f,
            longMaxDecibels = 42f,
            forcedGas = 0.25f,
            forcedDecibels = 38f,
            forcedSeconds = 1.2f,
            squeezePullPixels = 40f,
            maxHoldSeconds = 10f,
            slippingFromSeconds = 7f,
            heldStartDecibels = 24f,
            heldDecibelsPerSecond = 3.2f
        };
    }
}
