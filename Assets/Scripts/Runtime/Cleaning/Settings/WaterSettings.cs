using UnityEngine;

namespace Etru.Cleaning
{
    [CreateAssetMenu(menuName = "E.T.R.U/Cleaning/Water Settings", fileName = "WaterSettings")]
    public sealed class WaterSettings : ScriptableObject
    {
        [SerializeField] private WaterRules rules = WaterRules.Default;

        public WaterRules Rules => rules;
    }
}
