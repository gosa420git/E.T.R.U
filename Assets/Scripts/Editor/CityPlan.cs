using System.Collections.Generic;
using UnityEngine;

namespace Etru.EditorTools
{
    /// <summary>
    /// Island 1 in numbers, read from the author's sketch `Docs/Design/mapa_ostrvo1.jpg`.
    /// One pixel of the sketch is one metre. X is east, Y is north, and the origin is on the middle road.
    /// </summary>
    internal static class CityPlan
    {
        public const float RoadHalfWidth = 5.5f;
        public const float SidewalkWidth = 3f;
        /// <summary>Middle of a lane, measured from the middle of the road.</summary>
        public const float LaneOffset = RoadHalfWidth * 0.5f;

        private const float WestStreet = -70f;
        private const float EastStreet = 72f;
        private const float OfficeStreet = -80f;
        private const float SouthStreet = -124f;
        /// <summary>The short street from the south ring road down to the raft.</summary>
        private const float RaftStreet = 56f;
        private const float RaftStreetEnd = -180f;

        public static readonly Vector2[] Shore =
        {
            new(-358f, 157f), new(-283f, 165f), new(-183f, 214f), new(-83f, 184f), new(27f, 212f),
            new(77f, 177f), new(217f, 202f), new(267f, 142f), new(257f, 62f), new(240f, 0f),
            new(205f, -50f), new(175f, -118f), new(95f, -205f), new(27f, -188f), new(-83f, -195f),
            new(-163f, -178f), new(-193f, -100f), new(-265f, -35f), new(-325f, 55f), new(-345f, 110f)
        };

        /// <summary>Each road is a line of points.</summary>
        public static readonly Vector2[][] Roads =
        {
            // North street from the ring road to the roundabout.
            new Vector2[] { new(-298f, 104f), new(208f, 104f) },
            // Middle street.
            new Vector2[] { new(-240f, 0f), new(162f, 0f), new(240f, 0f) },
            new Vector2[] { new(WestStreet, 104f), new(WestStreet, -170f) },
            new Vector2[] { new(EastStreet, 104f), new(EastStreet, -170f) },
            new Vector2[] { new(WestStreet, OfficeStreet), new(EastStreet, OfficeStreet) },
            // Ring road: west side, south side, east side.
            new Vector2[]
            {
                new(-298f, 104f), new(-293f, 60f), new(-240f, 0f), new(-183f, -60f), new(-145f, -108f),
                new(WestStreet, SouthStreet), new(EastStreet, SouthStreet), new(122f, -98f), new(150f, -52f), new(162f, 0f)
            },
            // Ways to the bridges.
            new Vector2[] { new(-20f, 104f), new(-20f, 197f) },
            new Vector2[] { new(-293f, 60f), new(-327f, 60f) },
            // Down to the raft.
            new Vector2[] { new(RaftStreet, SouthStreet), new(RaftStreet, RaftStreetEnd) }
        };

        public static readonly Vector2 Roundabout = new(229f, 104f);
        public const float RoundaboutRadius = 15f;

        /// <summary>Locked bridges to the other islands: where they start and where they go.</summary>
        public static readonly (Vector2 start, Vector2 end)[] Bridges =
        {
            (new Vector2(-20f, 197f), new Vector2(-20f, 300f)),
            (new Vector2(-327f, 60f), new Vector2(-430f, 60f)),
            (new Vector2(240f, 0f), new Vector2(345f, 0f))
        };

        /// <summary>The big office. It is for sale, and Gordan buys it for his own firm in the full game.</summary>
        public static readonly Vector2 BigOfficeFront = new(-8f, OfficeStreet + RoadHalfWidth + SidewalkWidth);
        /// <summary>The boss's small office, where every day of Gordan starts. It stands on the same street.</summary>
        public static readonly Vector2 OfficeFront = new(26f, OfficeStreet + RoadHalfWidth + SidewalkWidth);
        /// <summary>
        /// Mića's food stand, on the right of the small office as seen from the street. The origin of its model
        /// (Tools/Models/etru_models/food_stand.py) is the front edge of its counter, on the line of the house fronts.
        /// </summary>
        public static readonly Vector2 FoodStandFront = new(32.5f, OfficeStreet + RoadHalfWidth + SidewalkWidth);
        /// <summary>Degrees: its counter looks a little to the west, towards the door of the office.</summary>
        public const float FoodStandTurn = 25f;
        public static readonly Vector2 PostFront = new(-94f, RoadHalfWidth + SidewalkWidth);
        public static readonly Vector2 PubFront = new(107f, RoadHalfWidth + SidewalkWidth);

        /// <summary>At the end of the street down to the raft. The frame lies along the street.</summary>
        public static readonly Vector2 RaftParking = new(RaftStreet, RaftStreetEnd + 4f);

        /// <summary>On the west street in front of the theatre. The frame lies along the street.</summary>
        public static readonly Vector2 TheatreParking = new(WestStreet - LaneOffset, -95f);

        /// <summary>
        /// The theatre (6 on the map), on the west side of the west street. Its origin is the middle of its front, on
        /// the line of the house fronts, and its front looks east, at the street and the parking place.
        /// </summary>
        public static readonly Vector2 TheatreFront = new(WestStreet - RoadHalfWidth - SidewalkWidth, -95f);
        /// <summary>Degrees: the model faces -Z, so this turns its front to the east.</summary>
        public const float TheatreTurn = -90f;

        /// <summary>Where the gangway of the raft meets the sea wall, and the way from there out to sea.</summary>
        private static readonly (Vector2 point, Vector2 outward) RaftShore = SouthShoreAt(RaftStreet);
        public static readonly Vector2 RaftGate = RaftShore.point;
        public static readonly Vector2 RaftOutward = RaftShore.outward;

        /// <summary>
        /// The origin of the raft model (Tools/Models/etru_models/raft.py): its toilet. The gangway reaches
        /// 18 m from it to the wall, and the deck lies 1.3 m below the ground.
        /// </summary>
        public static readonly Vector2 RaftOrigin = RaftGate + RaftOutward * RaftModel.GangwayReach;

        /// <summary>The turn of the raft in degrees: its front, with the gangway, looks back at the island.</summary>
        public static readonly float RaftTurn = Mathf.Atan2(RaftOutward.x, RaftOutward.y) * Mathf.Rad2Deg;

        /// <summary>Their fronts look to the south, like the office and the post office.</summary>
        public static readonly Vector2[] Kiosks = { new(-56f, 10.4f), new(57f, OfficeStreet + 10.4f) };
        public static readonly Vector2[] ToiletCabins = { new(-20.4f, OfficeStreet + 9.4f), new(-79.7f, 9.4f) };

        /// <summary>Places without houses. The later locations of the game stand there.</summary>
        public static readonly (Vector2 centre, float radius)[] FreeLots =
        {
            (BigOfficeFront + Vector2.up * 8f, 15f),
            (OfficeFront + Vector2.up * 3f, 7f),
            (FoodStandFront + Vector2.up * 0.8f, 3f),
            (PostFront + Vector2.up * 8f, 17f),
            (new Vector2(107f, 20f), 15f),   // Pub
            (new Vector2(229f, 60f), 18f),   // House
            (TheatreFront + Vector2.left * 9f, 15f), // Theatre
            (new Vector2(RaftStreet, RaftStreetEnd - 6f), 10f), // In front of the raft
            (Kiosks[0], 3f), (Kiosks[1], 3f),
            (ToiletCabins[0], 1.5f), (ToiletCabins[1], 1.5f)
        };

        /// <summary>Zebra crossings around the corners on the way to the post office: the middle and the way of the cars.</summary>
        public static readonly (Vector2 centre, Vector2 way)[] Crossings =
        {
            (new Vector2(WestStreet, -13f), Vector2.up), (new Vector2(WestStreet, 13f), Vector2.up),
            (new Vector2(WestStreet + 13f, 0f), Vector2.right),
            (new Vector2(WestStreet, OfficeStreet + 13f), Vector2.up),
            (new Vector2(WestStreet + 13f, OfficeStreet), Vector2.right),
            (new Vector2(EastStreet, -13f), Vector2.up), (new Vector2(EastStreet, 13f), Vector2.up),
            (new Vector2(EastStreet - 13f, 0f), Vector2.right), (new Vector2(EastStreet + 13f, 0f), Vector2.right),
            (new Vector2(EastStreet - 13f, OfficeStreet), Vector2.right)
        };

        /// <summary>Distance from a point to the middle of the nearest road.</summary>
        public static float DistanceToRoad(Vector2 point, Vector2[] ignoredRoad = null)
        {
            float nearest = Mathf.Max(0f, Vector2.Distance(point, Roundabout) - RoundaboutRadius);
            foreach (Vector2[] road in Roads)
            {
                if (road == ignoredRoad)
                {
                    continue;
                }

                foreach ((Vector2 from, Vector2 to) in Segments(road))
                {
                    nearest = Mathf.Min(nearest, DistanceToSegment(point, from, to));
                }
            }

            return nearest;
        }

        public static float DistanceToShore(Vector2 point)
        {
            float nearest = float.MaxValue;
            for (int i = 0; i < Shore.Length; i++)
            {
                nearest = Mathf.Min(nearest, DistanceToSegment(point, Shore[i], Shore[(i + 1) % Shore.Length]));
            }

            return nearest;
        }

        public static bool IsOnIsland(Vector2 point)
        {
            bool isInside = false;
            for (int i = 0; i < Shore.Length; i++)
            {
                Vector2 a = Shore[i];
                Vector2 b = Shore[(i + 1) % Shore.Length];
                if (a.y > point.y != b.y > point.y && point.x < (b.x - a.x) * (point.y - a.y) / (b.y - a.y) + a.x)
                {
                    isInside = !isInside;
                }
            }

            return isInside;
        }

        /// <summary>The point of the south shore straight below x, and the way out to sea from there.</summary>
        private static (Vector2 point, Vector2 outward) SouthShoreAt(float x)
        {
            for (int i = 0; i < Shore.Length; i++)
            {
                Vector2 a = Shore[i];
                Vector2 b = Shore[(i + 1) % Shore.Length];
                if (a.y > 0f || b.y > 0f || (a.x - x) * (b.x - x) > 0f)
                {
                    continue;
                }

                Vector2 way = (b - a).normalized;
                var outward = new Vector2(way.y, -way.x);
                // The sea lies on the side away from the middle of the island.
                if (outward.y > 0f)
                {
                    outward = -outward;
                }

                return (Vector2.Lerp(a, b, (x - a.x) / (b.x - a.x)), outward);
            }

            return (new Vector2(x, RaftStreetEnd - 15f), Vector2.down);
        }

        public static IEnumerable<(Vector2 from, Vector2 to)> Segments(Vector2[] road)
        {
            for (int i = 1; i < road.Length; i++)
            {
                yield return (road[i - 1], road[i]);
            }
        }

        private static float DistanceToSegment(Vector2 point, Vector2 from, Vector2 to)
        {
            Vector2 way = to - from;
            float t = Mathf.Clamp01(Vector2.Dot(point - from, way) / way.sqrMagnitude);
            return Vector2.Distance(point, from + way * t);
        }
    }
}
