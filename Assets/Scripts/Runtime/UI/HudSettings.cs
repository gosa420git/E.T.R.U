using UnityEngine;

namespace Etru.UI
{
    /// <summary>Colours and limits of the display that is always on the screen and of the menus.</summary>
    [CreateAssetMenu(menuName = "E.T.R.U/HUD Settings", fileName = "HudSettings")]
    public sealed class HudSettings : ScriptableObject
    {
        [Header("Bladder bar")]
        [Tooltip("Below this fill (0-1) the bar has its calm colour.")]
        [SerializeField, Range(0f, 1f)] private float bladderWarnFill = 0.7f;
        [Tooltip("From this fill (0-1) the bar is red and blinks.")]
        [SerializeField, Range(0f, 1f)] private float bladderDangerFill = 0.9f;
        [SerializeField] private Color bladderCalm = new(0.97f, 0.82f, 0.23f);
        [SerializeField] private Color bladderWarn = new(0.96f, 0.55f, 0.16f);
        [SerializeField] private Color bladderDanger = new(0.9f, 0.2f, 0.17f);
        [Tooltip("Blinks per second of a nearly full bladder.")]
        [SerializeField, Min(0f)] private float dangerBlinksPerSecond = 2f;
        [Tooltip("How faint the blinking bar gets (0 = gone, 1 = no blinking).")]
        [SerializeField, Range(0f, 1f)] private float dangerLowestOpacity = 0.3f;

        [Header("Gas bar")]
        [SerializeField] private Color gas = new(0.49f, 0.78f, 0.31f);

        [Header("Menus")]
        [Tooltip("Colour of the button under the mouse and of the title line.")]
        [SerializeField] private Color accent = new(0.97f, 0.82f, 0.23f);

        public Color GasColour => gas;
        public Color Accent => accent;
        public float DangerBlinksPerSecond => dangerBlinksPerSecond;
        public float DangerLowestOpacity => dangerLowestOpacity;

        public bool IsDanger(float fill) => fill >= bladderDangerFill;

        public Color BladderColour(float fill) =>
            fill >= bladderDangerFill ? bladderDanger : fill >= bladderWarnFill ? bladderWarn : bladderCalm;
    }
}
