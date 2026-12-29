using Etru.Driving;
using Etru.Localization;
using Etru.Mission;
using Etru.Mission.Ride;
using Etru.Route;
using UnityEngine;
using UnityEngine.UIElements;

namespace Etru.UI
{
    /// <summary>The arrow to the next goal, the clock when Gordan has to hold it, and the speed and the keys while driving.</summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class RouteHud : MonoBehaviour
    {
        private const string HiddenClass = "hidden";
        private const string LeakingClass = "hold--leaking";
        private const float KilometresPerHour = 3.6f;

        [SerializeField] private FirstPersonPlay play;
        [SerializeField] private CityMission mission;
        [SerializeField] private VanRide ride;
        [SerializeField] private Van van;
        [SerializeField] private GoalMarker marker;
        [SerializeField] private Localizer localizer;

        private VisualElement _screen;
        private VisualElement _dashboard;
        private VisualElement _arrow;
        private Label _distance;
        private Label _speed;
        private Label _keys;
        private Label _hold;
        private int _shownDistance = -1;
        private int _shownSpeed = -1;
        private int _shownHold = -1;
        private bool _shownLeaking;

        private void OnEnable()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            _screen = root.Q("route");
            _dashboard = root.Q("dashboard");
            _arrow = root.Q("arrow");
            _distance = root.Q<Label>("distance");
            _speed = root.Q<Label>("speed");
            _keys = root.Q<Label>("keys");
            _hold = root.Q<Label>("hold");
            _arrow.generateVisualContent += DrawArrow;
            localizer.LanguageChanged += RefreshTexts;
        }

        private void Start() => RefreshTexts();

        private void OnDisable()
        {
            _arrow.generateVisualContent -= DrawArrow;
            localizer.LanguageChanged -= RefreshTexts;
        }

        private void LateUpdate()
        {
            bool isShown = play.State == PlayState.Playing;
            _screen.EnableInClassList(HiddenClass, !isShown);
            if (!isShown)
            {
                return;
            }

            Transform view = ride.View;
            float bearing = RouteRules.Bearing(view.position, view.eulerAngles.y, marker.Position);
            _arrow.style.rotate = new Rotate(Angle.Degrees(bearing));
            ShowDistance(Mathf.RoundToInt(RouteRules.Distance(view.position, marker.Position)));

            _dashboard.EnableInClassList(HiddenClass, ride.State != RideState.Driving);
            ShowSpeed(Mathf.RoundToInt(Mathf.Abs(van.Motion.ForwardSpeed) * KilometresPerHour));
            ShowHold(mission.Hold);
        }

        private void RefreshTexts()
        {
            _shownDistance = -1;
            _shownSpeed = -1;
            _shownHold = -1;
            _keys.text = localizer.Get("drive.keys");
        }

        private void ShowDistance(int metres)
        {
            if (metres != _shownDistance)
            {
                _shownDistance = metres;
                _distance.text = localizer.Format("drive.distance", metres);
            }
        }

        private void ShowSpeed(int speed)
        {
            if (speed != _shownSpeed)
            {
                _shownSpeed = speed;
                _speed.text = localizer.Format("drive.speed", speed);
            }
        }

        /// <summary>Seconds left while he holds it, and how much has escaped once it leaks.</summary>
        private void ShowHold(BladderHold hold)
        {
            _hold.EnableInClassList(HiddenClass, hold == null);
            if (hold == null)
            {
                return;
            }

            int value = hold.IsLeaking ? Mathf.CeilToInt(hold.LeakedMl) : Mathf.CeilToInt(hold.RemainingSeconds);
            if (value == _shownHold && hold.IsLeaking == _shownLeaking)
            {
                return;
            }

            _shownHold = value;
            _shownLeaking = hold.IsLeaking;
            _hold.EnableInClassList(LeakingClass, hold.IsLeaking);
            _hold.text = hold.IsLeaking
                ? localizer.Format("hold.leaking", value)
                : localizer.Format("hold.left", $"{value / 60}:{value % 60:00}");
        }

        private static void DrawArrow(MeshGenerationContext context)
        {
            Rect area = context.visualElement.contentRect;
            Painter2D painter = context.painter2D;
            painter.fillColor = context.visualElement.resolvedStyle.color;
            painter.BeginPath();
            painter.MoveTo(new Vector2(area.center.x, area.yMin));
            painter.LineTo(new Vector2(area.xMax, area.yMax));
            painter.LineTo(new Vector2(area.center.x, area.yMin + area.height * 0.72f));
            painter.LineTo(new Vector2(area.xMin, area.yMax));
            painter.ClosePath();
            painter.Fill();
        }
    }
}
