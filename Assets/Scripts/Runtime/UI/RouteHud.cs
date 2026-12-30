using Etru.Driving;
using Etru.Localization;
using Etru.Mission;
using Etru.Mission.Ride;
using Etru.Route;
using UnityEngine;
using UnityEngine.UIElements;

namespace Etru.UI
{
    /// <summary>
    /// The city display: a round mini map in the lower left corner that turns with Gordan and shows the GPS route to
    /// the next goal, and while driving a speedometer with a needle in the middle of the lower edge.
    /// The keys of the van show up the first time he drives.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class RouteHud : MonoBehaviour
    {
        private const string HiddenClass = "hidden";
        private const float KilometresPerHour = 3.6f;
        private const int MaxRoutePoints = 128;

        [SerializeField] private FirstPersonPlay play;
        [SerializeField] private VanRide ride;
        [SerializeField] private Van van;
        [SerializeField] private GoalMarker marker;
        [SerializeField] private RoadMap roads;
        [SerializeField] private HudSettings hud;
        [SerializeField] private Localizer localizer;

        /// <summary>The keys are shown once per run of the game, not in every scene.</summary>
        private static bool _hasShownKeys;

        private readonly Vector2[] _route = new Vector2[MaxRoutePoints];
        private int _routeLength;
        private float _routeAge = float.MaxValue;

        private VisualElement _screen;
        private VisualElement _map;
        private VisualElement _dashboard;
        private VisualElement _dial;
        private Label _distance;
        private Label _speed;
        private Label _unit;
        private Label _keys;
        private Label[] _numbers;
        private int _shownDistance = -1;
        private int _shownSpeed = -1;
        private float _keysLeft;

        private Vector2 _centre;
        private float _yawRadians;
        private float _pixelsPerMetre;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ForgetKeys() => _hasShownKeys = false;

        private void OnEnable()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            _screen = root.Q("route");
            _map = root.Q("map-draw");
            _distance = root.Q<Label>("distance");
            _dashboard = root.Q("dashboard");
            _dial = root.Q("speedo-dial");
            _speed = root.Q<Label>("speed");
            _unit = root.Q<Label>("speed-unit");
            _keys = root.Q<Label>("keys");
            _map.generateVisualContent += DrawMap;
            _dial.generateVisualContent += DrawDial;
            _dial.RegisterCallback<GeometryChangedEvent>(_ => PlaceNumbers());
            BuildNumbers();
            localizer.LanguageChanged += RefreshTexts;
            RefreshTexts();
        }

        private void OnDisable()
        {
            _map.generateVisualContent -= DrawMap;
            _dial.generateVisualContent -= DrawDial;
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

            Transform body = ride.IsInVan ? van.transform : ride.View;
            Vector3 position = body.position;
            _centre = new Vector2(position.x, position.z);
            _yawRadians = body.eulerAngles.y * Mathf.Deg2Rad;
            UpdateRoute(Time.deltaTime);
            _map.MarkDirtyRepaint();

            bool isDriving = ride.State == RideState.Driving;
            _dashboard.EnableInClassList(HiddenClass, !isDriving);
            if (isDriving)
            {
                ShowSpeed(Mathf.RoundToInt(Mathf.Abs(van.Motion.ForwardSpeed) * KilometresPerHour));
                if (!_hasShownKeys)
                {
                    _hasShownKeys = true;
                    _keysLeft = hud.DriveKeysSeconds;
                }
            }

            _keysLeft -= Time.deltaTime;
            _keys.EnableInClassList(HiddenClass, !isDriving || _keysLeft <= 0f);
        }

        private void UpdateRoute(float deltaTime)
        {
            _routeAge += deltaTime;
            if (_routeAge < hud.RouteSeconds)
            {
                return;
            }

            _routeAge = 0f;
            Vector3 goal = marker.Position;
            _routeLength = roads.Graph.FindRoute(_centre, new Vector2(goal.x, goal.z), _route);
            float metres = 0f;
            for (int i = 1; i < _routeLength; i++)
            {
                metres += Vector2.Distance(_route[i - 1], _route[i]);
            }

            int rounded = Mathf.RoundToInt(metres / 10f) * 10;
            if (rounded != _shownDistance)
            {
                _shownDistance = rounded;
                _distance.text = localizer.Format("drive.distance", rounded);
            }
        }

        private void ShowSpeed(int speed)
        {
            if (speed == _shownSpeed)
            {
                return;
            }

            _shownSpeed = speed;
            _speed.text = speed.ToString();
            _speed.style.color = speed >= hud.SpeedometerRedFrom ? hud.MoneyCost : Color.white;
            _dial.MarkDirtyRepaint();
        }

        private void RefreshTexts()
        {
            _shownDistance = -1;
            _routeAge = float.MaxValue;
            _keys.text = localizer.Get("drive.keys");
            _unit.text = localizer.Get("drive.unit");
        }

        /// <summary>From the world (x, z) to the map: Gordan in the middle, looking up.</summary>
        private Vector2 ToMap(Vector2 world, Vector2 middle)
        {
            Vector2 offset = world - _centre;
            float cos = Mathf.Cos(_yawRadians);
            float sin = Mathf.Sin(_yawRadians);
            return middle + new Vector2(offset.x * cos - offset.y * sin, -(offset.x * sin + offset.y * cos)) * _pixelsPerMetre;
        }

        private void DrawMap(MeshGenerationContext context)
        {
            Rect area = context.visualElement.contentRect;
            if (area.width <= 0f)
            {
                return;
            }

            Vector2 middle = area.center;
            float radius = area.width * 0.5f;
            _pixelsPerMetre = radius / hud.MiniMapRadiusMetres;
            float reach = hud.MiniMapRadiusMetres * 1.5f;
            Painter2D painter = context.painter2D;
            painter.lineCap = LineCap.Round;
            painter.lineJoin = LineJoin.Round;

            RoadGraph graph = roads.Graph;
            painter.strokeColor = hud.MapRoad;
            painter.lineWidth = Mathf.Max(4f, 9f * _pixelsPerMetre);
            painter.BeginPath();
            for (int e = 0; e < graph.EdgeCount; e++)
            {
                (Vector2 a, Vector2 b) = graph.Edge(e);
                Vector2 near = RoadGraph.Closest(a, b, _centre);
                if ((near - _centre).sqrMagnitude > reach * reach)
                {
                    continue;
                }

                painter.MoveTo(ToMap(a, middle));
                painter.LineTo(ToMap(b, middle));
            }

            painter.Stroke();

            if (_routeLength > 1)
            {
                painter.strokeColor = hud.MapRoute;
                painter.lineWidth = Mathf.Max(5f, 5f * _pixelsPerMetre);
                painter.BeginPath();
                painter.MoveTo(ToMap(_route[0], middle));
                for (int i = 1; i < _routeLength; i++)
                {
                    painter.LineTo(ToMap(_route[i], middle));
                }

                painter.Stroke();
                DrawGoal(painter, ToMap(_route[_routeLength - 1], middle), middle, radius);
            }

            // Gordan: an arrow that always points up, because the map turns under him.
            painter.fillColor = Color.white;
            painter.strokeColor = new Color(0f, 0f, 0f, 0.7f);
            painter.lineWidth = 3f;
            painter.BeginPath();
            painter.MoveTo(middle + new Vector2(0f, -15f));
            painter.LineTo(middle + new Vector2(11f, 12f));
            painter.LineTo(middle + new Vector2(0f, 6f));
            painter.LineTo(middle + new Vector2(-11f, 12f));
            painter.ClosePath();
            painter.Fill();
            painter.Stroke();
        }

        /// <summary>A pin at the goal, kept on the rim when the goal is further than the map shows.</summary>
        private void DrawGoal(Painter2D painter, Vector2 goal, Vector2 middle, float radius)
        {
            Vector2 fromMiddle = goal - middle;
            float limit = radius - 14f;
            if (fromMiddle.magnitude > limit)
            {
                goal = middle + fromMiddle.normalized * limit;
            }

            painter.fillColor = hud.MapGoal;
            painter.strokeColor = new Color(0f, 0f, 0f, 0.8f);
            painter.lineWidth = 3f;
            painter.BeginPath();
            painter.Arc(goal, 10f, Angle.Degrees(0f), Angle.Degrees(360f));
            painter.Fill();
            painter.Stroke();
        }

        private float NeedleDegrees(float speed) =>
            180f + 180f * Mathf.Clamp01(speed / hud.SpeedometerMax);

        private void DrawDial(MeshGenerationContext context)
        {
            Rect area = context.visualElement.contentRect;
            if (area.width <= 0f)
            {
                return;
            }

            var middle = new Vector2(area.center.x, area.yMax - 10f);
            float radius = Mathf.Min(area.width * 0.5f, area.height) - 12f;
            Painter2D painter = context.painter2D;
            painter.lineCap = LineCap.Butt;

            // The scale, white up to the limit and red after it.
            float red = NeedleDegrees(hud.SpeedometerRedFrom);
            painter.lineWidth = 10f;
            painter.strokeColor = new Color(1f, 1f, 1f, 0.85f);
            painter.BeginPath();
            painter.Arc(middle, radius, Angle.Degrees(180f), Angle.Degrees(red));
            painter.Stroke();
            painter.strokeColor = hud.MoneyCost;
            painter.BeginPath();
            painter.Arc(middle, radius, Angle.Degrees(red), Angle.Degrees(360f));
            painter.Stroke();

            // A long tick at every number and a short one between them.
            painter.lineWidth = 3f;
            painter.strokeColor = Color.white;
            float half = hud.SpeedometerStep * 0.5f;
            painter.BeginPath();
            for (float speed = 0f; speed <= hud.SpeedometerMax + 0.01f; speed += half)
            {
                bool isLong = Mathf.Approximately(Mathf.Repeat(speed, hud.SpeedometerStep), 0f);
                float radians = NeedleDegrees(speed) * Mathf.Deg2Rad;
                var direction = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
                painter.MoveTo(middle + direction * (radius - 8f));
                painter.LineTo(middle + direction * (radius - (isLong ? 26f : 16f)));
            }

            painter.Stroke();

            // The needle and its hub.
            float needle = NeedleDegrees(Mathf.Max(0, _shownSpeed)) * Mathf.Deg2Rad;
            var tip = new Vector2(Mathf.Cos(needle), Mathf.Sin(needle));
            painter.lineCap = LineCap.Round;
            painter.lineWidth = 6f;
            painter.strokeColor = new Color(1f, 0.36f, 0.2f);
            painter.BeginPath();
            painter.MoveTo(middle - tip * 14f);
            painter.LineTo(middle + tip * (radius - 20f));
            painter.Stroke();
            painter.fillColor = new Color(0.12f, 0.12f, 0.14f);
            painter.BeginPath();
            painter.Arc(middle, 14f, Angle.Degrees(0f), Angle.Degrees(360f));
            painter.Fill();
        }

        private void BuildNumbers()
        {
            int count = Mathf.FloorToInt(hud.SpeedometerMax / hud.SpeedometerStep) + 1;
            _numbers = new Label[count];
            for (int i = 0; i < count; i++)
            {
                var label = new Label(Mathf.RoundToInt(i * hud.SpeedometerStep).ToString());
                label.AddToClassList("speedo-number");
                label.pickingMode = PickingMode.Ignore;
                _dial.Add(label);
                _numbers[i] = label;
            }
        }

        private void PlaceNumbers()
        {
            Rect area = _dial.contentRect;
            var middle = new Vector2(area.center.x, area.yMax - 10f);
            float radius = Mathf.Min(area.width * 0.5f, area.height) - 12f - 48f;
            for (int i = 0; i < _numbers.Length; i++)
            {
                float radians = NeedleDegrees(i * hud.SpeedometerStep) * Mathf.Deg2Rad;
                Vector2 place = middle + new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * radius;
                _numbers[i].style.left = place.x - 20f;
                _numbers[i].style.top = place.y - 13f;
            }
        }
    }
}
