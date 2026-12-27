using UnityEngine;

namespace Etru.Cleaning
{
    [CreateAssetMenu(menuName = "E.T.R.U/Cleaning/Look Settings", fileName = "LookSettings")]
    public sealed class LookSettings : ScriptableObject
    {
        [SerializeField] private LookRules rules = LookRules.Default;

        public LookRules Rules => rules;
    }
}
