using Etru.Core;
using Etru.Driving;
using Etru.Localization;
using Etru.Mission;
using Etru.Mission.Ride;
using Etru.Route;
using Etru.Tutorial;
using UnityEngine;
using UnityEngine.UIElements;

namespace Etru.UI
{
    /// <summary>
    /// The city display: a round mini map in the lower left corner that turns with Gordan and shows the GPS route to
    /// the next goal, and while driving a speedometer with a needle in the middle of the lower edge.
    /// The keys of the van are a tutorial tip the first time he drives. M or the pause menu open the whole map.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class RouteHud : MonoBehaviour, IMapScreen
    {
        private const string HiddenClass = "hidden";
        private const float KilometresPerHour = 3.6f;
        private const int MaxRoutePoints = 128;

        /// <summary>Metres of ground left around the city on the whole map.</summary>
        private const float FullMapMargin = 30f;

        [SerializeField] private FirstPersonPlay play;
        [SerializeField] private VanRide ride;
        [SerializeField] private Van van;
        [SerializeField] private GoalMarker marker;
        [SerializeField] private RoadMap roads;
        [SerializeField] private HudSettings hud;
        [SerializeField] private Localizer localizer;

        [Header("Places on the maps")]
        [SerializeField] private Transform home;
        [SerializeField] private Transform pub;
        [SerializeField] private Transform work;

        private readonly Vector2[] _route = new Vector2[MaxRoutePoints];
        private int _routeLength;
        private float _routeAge = float.MaxValue;

        private VisualElement _screen;
        private VisualElement _map;
        private VisualElement _dashboard;
        private VisualElement _dial;
        private VisualElement _fullMap;
        private VisualElement _fullDraw;
        private Label _distance;
        private Label _speed;
        private Label _unit;
        private Label _fullTitle;
        private Label _fullHint;
        private Label _homeName;
        private Label _pubName;
        private Label _workName;
        private Button _close;
        private Label[] _numbers;
        private int _shownDistance = -1;
        private int _shownSpeed = -1;

        private Vector2 _centre;
        private float _yawRadians;

        public bool IsOpen { get; private set; }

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
            _fullMap = root.Q("full-map");
            _fullDraw = root.Q("full-map-draw");
            _fullTitle = root.Q<Label>("full-map-title");
            _fullHint = root.Q<Label>("full-map-hint");
            _homeName = root.Q<Label>("legend-home");
            _pubName = root.Q<Label>("legend-pub");
            _workName = root.Q<Label>("legend-work");
            _close = root.Q<Button>("full-map-close");
            root.Q("legend-home-dot").style.backgroundColor = hud.MapHome;
            root.Q("legend-pub-dot").style.backgroundColor = hud.MapPub;
            root.Q("legend-work-dot").style.backgroundColor = hud.MapWork;
            _map.generateVisualContent += DrawMiniMap;
            _fullDraw.generateVisualContent += DrawFullMap;
            _dial.generateVisualContent += DrawDial;
            _dial.RegisterCallback<GeometryChangedEvent>(_ => PlaceNumbers());
            _close.clicked += Close;
            BuildNumbers();
            localizer.LanguageChanged += RefreshTexts;
            RefreshTexts();
            MapScreen.Current = this;
        }

        private void OnDisable()
        {
            _map.generateVisualContent -= DrawMiniMap;
            _fullDraw.generateVisualContent -= DrawFullMap;
            _dial.generateVisualContent -= DrawDial;
            _close.clicked -= Close;
            localizer.LanguageChanged -= RefreshTexts;
            if (ReferenceEquals(MapScreen.Current, this))
            {
                MapScreen.Current = null;
            }
        }

        public void Open()
        {
            IsOpen = true;
            _fullMap.EnableInClassList(HiddenClass, false);
            _fullDraw.MarkDirtyRepaint();
        }

        public void Close()
        {
            IsOpen = false;
            _fullMap.EnableInClassList(HiddenClass, true);
        }

        private void LateUpdate()
        {
            Transform body = ride.IsInVan ? van.transform : ride.View;
            Vector3 position = body.position;
            _centre = new Vector2(position.x, position.z);
            _yawRadians = body.eulerAngles.y * Mathf.Deg2Rad;

            bool isShown = play.State == PlayState.Playing;
            _screen.EnableInClassList(HiddenClass, !isShown);
            if (!isShown)
            {
                return;
            }

            Tips.Raise(Tips.Map);
            UpdateRoute(Time.deltaTime);
            _map.MarkDirtyRepaint();

            bool isDriving = ride.State == RideState.Driving;
            _dashboard.EnableInClassList(HiddenClass, !isDriving);
            if (isDriving)
            {
                Tips.Raise(Tips.Van);
                ShowSpeed(Mathf.RoundToInt(Mathf.Abs(van.Motion.ForwardSpeed) * KilometresPerHour));
            }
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
            _unit.text = localizer.Get("drive.unit");
            _fullTitle.text = localizer.Get("map.title");
            _fullHint.text = localizer.Get("map.hint");
            _close.text = localizer.Get("map.close");
            _homeName.text = localizer.Get("map.home");
            _pubName.text = localizer.Get("map.pub");
            _workName.text = localizer.Get("map.work");
        }

        private static Vector2 Ground(Transform place) => new(place.position.x, place.position.z);

        /// <summary>Round, around Gordan, turning with him: he always looks up.</summary>
        private void DrawMiniMap(MeshGenerationContext context)
        {
            Rect area = context.visualElement.contentRect;
            if (area.width <= 0f)
            {
                return;
            }

            float radius = area.width * 0.5f;
            var view = new MapView(_centre, area.center, _yawRadians, radius / hud.MiniMapRadiusMetres);
            Painter2D painter = context.painter2D;
            float reach = hud.MiniMapRadiusMetres * 1.5f;
            view.DrawLand(painter, roads.Shore, hud.MapLand);
            view.DrawRoads(painter, roads.Graph, hud.MapRoad, Mathf.Max(4f, 9f * view.PixelsPerMetre), reach);
            view.DrawRoute(painter, _route, _routeLength, hud.MapRoute, Mathf.Max(5f, 5f * view.PixelsPerMetre));
            DrawPlaces(painter, view, 13f, radius - 16f);
            if (_routeLength > 1)
            {
                MapView.DrawDot(painter, view.KeepInside(view.ToScreen(_route[_routeLength - 1]), radius - 14f), 10f, hud.MapGoal);
            }

            MapView.DrawArrow(painter, area.center, 0f, 15f);
        }

        /// <summary>The whole island, north up, with every road, the route and the marked places.</summary>
        private void DrawFullMap(MeshGenerationContext context)
        {
            Rect area = context.visualElement.contentRect;
            if (area.width <= 0f)
            {
                return;
            }

            Rect bounds = GroundBounds();
            float scale = Mathf.Min(area.width / bounds.width, area.height / bounds.height);
            var view = new MapView(bounds.center, area.center, 0f, scale);
            Painter2D painter = context.painter2D;
            view.DrawLand(painter, roads.Shore, hud.MapLand);
            view.DrawRoads(painter, roads.Graph, hud.MapRoad, Mathf.Max(4f, 10f * scale), float.MaxValue);
            view.DrawRoute(painter, _route, _routeLength, hud.MapRoute, Mathf.Max(5f, 6f * scale));
            DrawPlaces(painter, view, 18f, float.MaxValue);
            if (_routeLength > 1)
            {
                MapView.DrawDot(painter, view.ToScreen(_route[_routeLength - 1]), 12f, hud.MapGoal);
            }

            MapView.DrawArrow(painter, view.ToScreen(_centre), _yawRadians, 18f);
        }

        private void DrawPlaces(Painter2D painter, MapView view, float size, float keepInside)
        {
            DrawPlace(painter, view, home, MapPlace.Home, hud.MapHome, size, keepInside);
            DrawPlace(painter, view, pub, MapPlace.Pub, hud.MapPub, size, keepInside);
            DrawPlace(painter, view, work, MapPlace.Work, hud.MapWork, size, keepInside);
        }

        private static void DrawPlace(
            Painter2D painter, MapView view, Transform place, MapPlace kind, Color colour, float size, float keepInside)
        {
            if (place != null)
            {
                MapView.DrawPlace(painter, view.KeepInside(view.ToScreen(Ground(place)), keepInside), size, kind, colour);
            }
        }

        /// <summary>The coast and the roads, with a margin.</summary>
        private Rect GroundBounds()
        {
            Vector2 min = _centre;
            Vector2 max = _centre;
            foreach (Vector2 point in roads.Shore)
            {
                min = Vector2.Min(min, point);
                max = Vector2.Max(max, point);
            }

            RoadGraph graph = roads.Graph;
            for (int i = 0; i < graph.NodeCount; i++)
            {
                min = Vector2.Min(min, graph.Node(i));
                max = Vector2.Max(max, graph.Node(i));
            }

            Vector2 margin = Vector2.one * FullMapMargin;
            return Rect.MinMaxRect(min.x - margin.x, min.y - margin.y, max.x + margin.x, max.y + margin.y);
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
