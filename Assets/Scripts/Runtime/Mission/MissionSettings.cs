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

        [Tooltip("Below this fill (0-1) of a carried bladder he is asked whether he really wants to start the job.")]
        [SerializeField, Range(0f, 1f)] private float lowBladderFill = 0.8f;
        [Tooltip("How long the signature on the inspector's paper has to be, in pixels of the screen.")]
        [SerializeField, Min(1f)] private float signaturePixels = 160f;

        public float FadeSeconds => fadeSeconds;
        public float LowBladderFill => lowBladderFill;
        public float SignaturePixels => signaturePixels;
        public float ReportMinSeconds => reportMinSeconds;
    }
}
