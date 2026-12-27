using UnityEngine;

namespace Etru.Mission
{
    [CreateAssetMenu(menuName = "E.T.R.U/Mission/Mission Settings", fileName = "MissionSettings")]
    public sealed class MissionSettings : ScriptableObject
    {
        [Tooltip("Seconds to fade to black or back.")]
        [SerializeField, Min(0f)] private float fadeSeconds = 0.6f;
        [Tooltip("Seconds before a click can close the inspector's paper, so nobody skips it by accident.")]
        [SerializeField, Min(0f)] private float reportMinSeconds = 1.2f;

        public float FadeSeconds => fadeSeconds;
        public float ReportMinSeconds => reportMinSeconds;
    }
}
