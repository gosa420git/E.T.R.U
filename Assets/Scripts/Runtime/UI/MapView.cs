using Etru.Route;
using UnityEngine;
using UnityEngine.UIElements;

namespace Etru.UI
{
    /// <summary>The kinds of places that both maps mark with their own little picture.</summary>
    public enum MapPlace
    {
        Home,
        Pub,
        Work
    }

    /// <summary>
    /// How a map turns ground positions (world x, z) into pixels, and the drawing shared by the mini map and the
    /// whole map: the coast, the roads, the GPS route, the goal, the marked places and Gordan's arrow.
    /// </summary>
    public readonly struct MapView
    {
        private readonly Vector2 _centre;
        private readonly Vector2 _middle;
        private readonly float _cos;
        private readonly float _sin;
        private readonly float _pixelsPerMetre;

        /// <param name="centre">The ground point drawn at <paramref name="middle"/>.</param>
        /// <param name="turnRadians">0 for north up; Gordan's heading for a map that turns with him.</param>
        public MapView(Vector2 centre, Vector2 middle, float turnRadians, float pixelsPerMetre)
        {
            _centre = centre;
            _middle = middle;
            _cos = Mathf.Cos(turnRadians);
            _sin = Mathf.Sin(turnRadians);
            _pixelsPerMetre = pixelsPerMetre;
        }

        public float PixelsPerMetre => _pixelsPerMetre;

        public Vector2 ToScreen(Vector2 ground)
        {
            Vector2 offset = ground - _centre;
            return _middle + new Vector2(offset.x * _cos - offset.y * _sin, -(offset.x * _sin + offset.y * _cos)) * _pixelsPerMetre;
        }

        public void DrawLand(Painter2D painter, Vector2[] shore, Color colour)
        {
            if (shore.Length < 3)
            {
                return;
            }

            painter.fillColor = colour;
            painter.BeginPath();
            painter.MoveTo(ToScreen(shore[0]));
            for (int i = 1; i < shore.Length; i++)
            {
                painter.LineTo(ToScreen(shore[i]));
            }

            painter.ClosePath();
            painter.Fill();
        }

        /// <param name="reach">Only roads nearer than this many metres to the centre are drawn.</param>
        public void DrawRoads(Painter2D painter, RoadGraph graph, Color colour, float width, float reach)
        {
            painter.lineCap = LineCap.Round;
            painter.lineJoin = LineJoin.Round;
            painter.strokeColor = colour;
            painter.lineWidth = width;
            painter.BeginPath();
            for (int e = 0; e < graph.EdgeCount; e++)
            {
                (Vector2 a, Vector2 b) = graph.Edge(e);
                if ((RoadGraph.Closest(a, b, _centre) - _centre).sqrMagnitude > reach * reach)
                {
                    continue;
                }

                painter.MoveTo(ToScreen(a));
                painter.LineTo(ToScreen(b));
            }

            painter.Stroke();
        }

        public void DrawRoute(Painter2D painter, Vector2[] route, int length, Color colour, float width)
        {
            if (length < 2)
            {
                return;
            }

            painter.strokeColor = colour;
            painter.lineWidth = width;
            painter.BeginPath();
            painter.MoveTo(ToScreen(route[0]));
            for (int i = 1; i < length; i++)
            {
                painter.LineTo(ToScreen(route[i]));
            }

            painter.Stroke();
        }

        /// <summary>Keeps a point inside a round map, on its rim when it is further away.</summary>
        public Vector2 KeepInside(Vector2 point, float radius)
        {
            Vector2 fromMiddle = point - _middle;
            return fromMiddle.magnitude > radius ? _middle + fromMiddle.normalized * radius : point;
        }

        public static void DrawDot(Painter2D painter, Vector2 at, float radius, Color colour)
        {
            painter.fillColor = colour;
            painter.strokeColor = new Color(0f, 0f, 0f, 0.8f);
            painter.lineWidth = 3f;
            painter.BeginPath();
            painter.Arc(at, radius, Angle.Degrees(0f), Angle.Degrees(360f));
            painter.Fill();
            painter.Stroke();
        }

        /// <summary>A coloured disc with a little white picture: a house, a beer mug or a briefcase.</summary>
        public static void DrawPlace(Painter2D painter, Vector2 at, float size, MapPlace place, Color colour)
        {
            DrawDot(painter, at, size, colour);
            float s = size * 0.55f;
            painter.fillColor = Color.white;
            painter.BeginPath();
            switch (place)
            {
                case MapPlace.Home:
                    painter.MoveTo(at + new Vector2(0f, -s));
                    painter.LineTo(at + new Vector2(s, -s * 0.1f));
                    painter.LineTo(at + new Vector2(s * 0.7f, -s * 0.1f));
                    painter.LineTo(at + new Vector2(s * 0.7f, s * 0.8f));
                    painter.LineTo(at + new Vector2(-s * 0.7f, s * 0.8f));
                    painter.LineTo(at + new Vector2(-s * 0.7f, -s * 0.1f));
                    painter.LineTo(at + new Vector2(-s, -s * 0.1f));
                    painter.ClosePath();
                    painter.Fill();
                    break;
                case MapPlace.Pub:
                    painter.MoveTo(at + new Vector2(-s * 0.7f, -s * 0.8f));
                    painter.LineTo(at + new Vector2(s * 0.35f, -s * 0.8f));
                    painter.LineTo(at + new Vector2(s * 0.35f, s * 0.8f));
                    painter.LineTo(at + new Vector2(-s * 0.7f, s * 0.8f));
                    painter.ClosePath();
                    painter.Fill();
                    painter.strokeColor = Color.white;
                    painter.lineWidth = Mathf.Max(2f, s * 0.25f);
                    painter.BeginPath();
                    painter.Arc(at + new Vector2(s * 0.35f, 0f), s * 0.42f, Angle.Degrees(-80f), Angle.Degrees(80f));
                    painter.Stroke();
                    break;
                case MapPlace.Work:
                    painter.MoveTo(at + new Vector2(-s, -s * 0.4f));
                    painter.LineTo(at + new Vector2(s, -s * 0.4f));
                    painter.LineTo(at + new Vector2(s, s * 0.75f));
                    painter.LineTo(at + new Vector2(-s, s * 0.75f));
                    painter.ClosePath();
                    painter.Fill();
                    painter.strokeColor = Color.white;
                    painter.lineWidth = Mathf.Max(2f, s * 0.22f);
                    painter.BeginPath();
                    painter.MoveTo(at + new Vector2(-s * 0.4f, -s * 0.4f));
                    painter.LineTo(at + new Vector2(-s * 0.4f, -s * 0.8f));
                    painter.LineTo(at + new Vector2(s * 0.4f, -s * 0.8f));
                    painter.LineTo(at + new Vector2(s * 0.4f, -s * 0.4f));
                    painter.Stroke();
                    break;
            }
        }

        /// <summary>Gordan: a white arrow turned by <paramref name="turnRadians"/> (0 = up on the screen).</summary>
        public static void DrawArrow(Painter2D painter, Vector2 at, float turnRadians, float size)
        {
            float cos = Mathf.Cos(turnRadians);
            float sin = Mathf.Sin(turnRadians);
            Vector2 Turn(float x, float y) => at + new Vector2(x * cos - y * sin, x * sin + y * cos) * size;

            painter.fillColor = Color.white;
            painter.strokeColor = new Color(0f, 0f, 0f, 0.7f);
            painter.lineWidth = 3f;
            painter.BeginPath();
            painter.MoveTo(Turn(0f, -1f));
            painter.LineTo(Turn(0.73f, 0.8f));
            painter.LineTo(Turn(0f, 0.4f));
            painter.LineTo(Turn(-0.73f, 0.8f));
            painter.ClosePath();
            painter.Fill();
            painter.Stroke();
        }
    }
}
