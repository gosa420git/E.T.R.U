using UnityEngine;

namespace Etru.UI
{
    /// <summary>Colours, limits and sizes of the display that is always on the screen and of the menus.</summary>
    [CreateAssetMenu(menuName = "E.T.R.U/HUD Settings", fileName = "HudSettings")]
    public sealed class HudSettings : ScriptableObject
    {
        [Header("Bladder bar (a full bladder is good: it is his tool)")]
        [Tooltip("From this fill (0-1) the bar is green.")]
        [SerializeField, Range(0f, 1f)] private float bladderFullFill = 0.65f;
        [Tooltip("Below this fill (0-1) the bar is red and pulses.")]
        [SerializeField, Range(0f, 1f)] private float bladderEmptyFill = 0.25f;
        [SerializeField] private Color bladderFull = new(0.36f, 0.8f, 0.34f);
        [SerializeField] private Color bladderHalf = new(0.96f, 0.6f, 0.16f);
        [SerializeField] private Color bladderEmpty = new(0.9f, 0.2f, 0.17f);
        [Tooltip("Pulses per second of a nearly empty bladder.")]
        [SerializeField, Min(0f)] private float emptyPulsesPerSecond = 1.5f;
        [Tooltip("How faint the pulsing bar gets (0 = gone, 1 = no pulse).")]
        [SerializeField, Range(0f, 1f)] private float emptyLowestOpacity = 0.3f;

        [Header("Gas bar")]
        [SerializeField] private Color gas = new(0.49f, 0.78f, 0.31f);

        [Header("Money")]
        [Tooltip("How long a gain or a cost floats next to the money, in seconds.")]
        [SerializeField, Min(0.1f)] private float moneyChangeSeconds = 1.6f;
        [SerializeField] private Color moneyGain = new(0.45f, 0.9f, 0.4f);
        [SerializeField] private Color moneyCost = new(0.95f, 0.35f, 0.3f);

        [Header("Speedometer")]
        [Tooltip("The last number on the dial, in km/h.")]
        [SerializeField, Min(10f)] private float speedometerMax = 80f;
        [Tooltip("A number on the dial every this many km/h.")]
        [SerializeField, Min(5f)] private float speedometerStep = 10f;
        [Tooltip("From this speed the needle is red.")]
        [SerializeField, Min(0f)] private float speedometerRedFrom = 50f;

        [Header("Mini map")]
        [Tooltip("Metres from the middle of the map to its edge.")]
        [SerializeField, Min(10f)] private float miniMapRadiusMetres = 120f;
        [Tooltip("Seconds between two searches of the GPS route.")]
        [SerializeField, Min(0.05f)] private float routeSeconds = 0.4f;
        [SerializeField] private Color mapRoad = new(0.55f, 0.6f, 0.66f);
        [SerializeField] private Color mapRoute = new(0.27f, 0.62f, 1f);
        [SerializeField] private Color mapGoal = new(0.97f, 0.82f, 0.23f);
        [SerializeField] private Color mapLand = new(0.25f, 0.42f, 0.27f);
        [SerializeField] private Color mapHome = new(0.4f, 0.85f, 0.45f);
        [SerializeField] private Color mapPub = new(0.95f, 0.55f, 0.2f);
        [SerializeField] private Color mapWork = new(0.35f, 0.7f, 1f);

        [Header("Tutorial tips")]
        [Tooltip("How long one tip stays on the screen, in seconds of play.")]
        [SerializeField, Min(1f)] private float tipSeconds = 8f;
        [Tooltip("Pause between two tips, in seconds.")]
        [SerializeField, Min(0f)] private float tipGapSeconds = 0.6f;

        [Header("Menus")]
        [Tooltip("Colour of the title line of the menus.")]
        [SerializeField] private Color accent = new(0.97f, 0.82f, 0.23f);

        public Color GasColour => gas;
        public Color Accent => accent;
        public float EmptyPulsesPerSecond => emptyPulsesPerSecond;
        public float EmptyLowestOpacity => emptyLowestOpacity;
        public float MoneyChangeSeconds => moneyChangeSeconds;
        public Color MoneyGain => moneyGain;
        public Color MoneyCost => moneyCost;
        public float SpeedometerMax => speedometerMax;
        public float SpeedometerStep => speedometerStep;
        public float SpeedometerRedFrom => speedometerRedFrom;
        public float MiniMapRadiusMetres => miniMapRadiusMetres;
        public float RouteSeconds => routeSeconds;
        public Color MapRoad => mapRoad;
        public Color MapRoute => mapRoute;
        public Color MapGoal => mapGoal;
        public Color MapLand => mapLand;
        public Color MapHome => mapHome;
        public Color MapPub => mapPub;
        public Color MapWork => mapWork;
        public float TipSeconds => tipSeconds;
        public float TipGapSeconds => tipGapSeconds;

        public bool IsNearlyEmpty(float fill) => fill < bladderEmptyFill;

        public Color BladderColour(float fill) =>
            fill >= bladderFullFill ? bladderFull : fill >= bladderEmptyFill ? bladderHalf : bladderEmpty;
    }
}
