using System;
using Etru.Cleaning;
using UnityEngine;

namespace Etru.Pub
{
    [CreateAssetMenu(menuName = "E.T.R.U/Pub/Pub Settings", fileName = "PubSettings")]
    public sealed class PubSettings : ScriptableObject
    {
        [Tooltip("From the cheapest to the dearest, in the order of the taps on the bar.")]
        [SerializeField] private Beer[] beers = Array.Empty<Beer>();

        [Tooltip("The size of the bladder.")]
        [SerializeField] private BladderSettings bladder;

        [Tooltip("Seconds Gordan needs for one beer. He cannot walk meanwhile.")]
        [SerializeField, Min(0.1f)] private float drinkSeconds = 3.5f;

        [Tooltip("From this fill (0-1) the bladder is ready for the next job.")]
        [SerializeField, Range(0f, 1f)] private float readyFill = 0.8f;

        [Tooltip("From this fill (0-1) he cannot drink any more.")]
        [SerializeField, Range(0f, 1f)] private float fullFill = 0.97f;

        [Header("The boss calls")]
        [Tooltip("The phone rings after this many beers.")]
        [SerializeField, Min(0)] private int beersBeforeCall = 1;

        [Tooltip("Seconds after the last beer before it rings.")]
        [SerializeField, Min(0f)] private float callDelaySeconds = 2.5f;

        [Tooltip("Chance (0-1) that his own mobile rings instead of the phone of the pub.")]
        [SerializeField, Range(0f, 1f)] private float mobileChance = 0.5f;

        [Header("Messages")]
        [Tooltip("Seconds a short message, such as 'not enough money', stays on the screen.")]
        [SerializeField, Min(0f)] private float messageSeconds = 2.2f;

        [Tooltip("Dinars in his pocket when the pub is played on its own, without a job before it.")]
        [SerializeField, Min(0)] private int testDinars = 1200;

        public Beer[] Beers => beers;
        public float CapacityMl => bladder.CapacityMl;
        public float DrinkSeconds => drinkSeconds;
        public float ReadyFill => readyFill;
        public float FullFill => fullFill;
        public int BeersBeforeCall => beersBeforeCall;
        public float CallDelaySeconds => callDelaySeconds;
        public float MobileChance => mobileChance;
        public float MessageSeconds => messageSeconds;
        public int TestDinars => testDinars;
    }
}
