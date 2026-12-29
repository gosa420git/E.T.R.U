using System.Collections.Generic;
using UnityEngine;

namespace Etru.EditorTools
{
    /// <summary>The island: ground, roads, sea wall, locked bridges and houses along the streets.</summary>
    internal static class IslandBuilder
    {
        // Everything is flat for the wheels. Only the drawing has small steps, so nothing flickers.
        public const float GroundHeight = -0.06f;
        private const float MeadowHeight = -0.045f;
        public const float SidewalkHeight = -0.03f;
        private const float KerbHeight = -0.015f;
        private const float PaintHeight = 0.02f;
        private const float SeaHeight = -2.5f;

        private const float DashLength = 3f;
        private const float DashGap = 6f;
        private const float KerbWidth = 0.22f;
        private const float HouseGap = 5f;
        private const int HouseSeed = 7;

        public static Transform Build()
        {
            Transform island = new GameObject("Island").transform;
            BuildGround(island);
            BuildRoads(island);
            BuildSeaWall(island);
            BuildBridges(island);
            HomeStreetBuilder.Build(island);
            StreetBuilder.Build(island, BuildHouses(island));
            return island;
        }

        public static Vector3 ToWorld(Vector2 point, float height = 0f) => new(point.x, height, point.y);

        private static void BuildGround(Transform island)
        {
            var grass = new FlatMesh();
            grass.Fan(CityPlan.Shore);
            grass.Build("Grass", island, GroundHeight, Material("Grass"));

            BuildMeadows(island);

            GameObject floor = SceneParts.Child("Floor", island, Vector3.down * 0.5f, typeof(BoxCollider));
            floor.GetComponent<BoxCollider>().size = new Vector3(1000f, 1f, 800f);

            SceneParts.Decoration(PrimitiveType.Cube, "Sea", island,
                new Vector3(0f, SeaHeight - 0.5f, 0f), new Vector3(2400f, 1f, 2400f), Material("Sea"));
        }

        /// <summary>Darker spots, so that the grass is not one big flat colour.</summary>
        private static void BuildMeadows(Transform island)
        {
            var random = new System.Random(HouseSeed);
            var meadow = new FlatMesh();
            for (int i = 0; i < 220; i++)
            {
                var place = new Vector2(SceneRandom.Range(random, -340f, 250f), SceneRandom.Range(random, -190f, 200f));
                float radius = SceneRandom.Range(random, 3f, 11f);
                if (CityPlan.IsOnIsland(place) && CityPlan.DistanceToShore(place) > radius + 1f)
                {
                    meadow.Disc(place, radius);
                }
            }

            meadow.Build("Meadows", island, MeadowHeight, Material("Meadow"));
        }

        private static void BuildRoads(Transform island)
        {
            var kerb = new FlatMesh();
            var sidewalk = new FlatMesh();
            var asphalt = new FlatMesh();
            var paint = new FlatMesh();
            const float outer = CityPlan.RoadHalfWidth + CityPlan.SidewalkWidth;

            foreach (Vector2[] road in CityPlan.Roads)
            {
                foreach ((Vector2 from, Vector2 to) in CityPlan.Segments(road))
                {
                    sidewalk.Strip(from, to, outer);
                    kerb.Strip(from, to, CityPlan.RoadHalfWidth + KerbWidth);
                    asphalt.Strip(from, to, CityPlan.RoadHalfWidth);
                    AddDashes(paint, road, from, to);
                }

                foreach (Vector2 corner in road)
                {
                    sidewalk.Disc(corner, outer);
                    kerb.Disc(corner, CityPlan.RoadHalfWidth + KerbWidth);
                    asphalt.Disc(corner, CityPlan.RoadHalfWidth);
                }
            }

            const float roundabout = CityPlan.RoundaboutRadius + CityPlan.RoadHalfWidth;
            sidewalk.Disc(CityPlan.Roundabout, roundabout + CityPlan.SidewalkWidth);
            kerb.Disc(CityPlan.Roundabout, roundabout + KerbWidth);
            asphalt.Disc(CityPlan.Roundabout, roundabout);

            foreach ((Vector2 start, Vector2 end) in CityPlan.Bridges)
            {
                asphalt.Strip(start, end, CityPlan.RoadHalfWidth);
            }

            foreach ((Vector2 centre, Vector2 way) in CityPlan.Crossings)
            {
                AddCrossing(paint, centre, way);
            }

            sidewalk.Build("Sidewalks", island, SidewalkHeight, Material("Sidewalk"));
            kerb.Build("Kerbs", island, KerbHeight, Material("Kerb"));
            asphalt.Build("Roads", island, 0f, Material("Asphalt"));
            paint.Build("Road Paint", island, PaintHeight, Material("RoadPaint"));

            SceneParts.Primitive(PrimitiveType.Cylinder, "Roundabout", island,
                ToWorld(CityPlan.Roundabout, 0.25f),
                new Vector3(CityPlan.RoundaboutRadius, 0.25f, CityPlan.RoundaboutRadius), Material("Grass"));
        }

        /// <summary>A broken line in the middle of the road. Crossings stay empty.</summary>
        private static void AddDashes(FlatMesh paint, Vector2[] road, Vector2 from, Vector2 to)
        {
            Vector2 way = (to - from).normalized;
            float length = Vector2.Distance(from, to);
            for (float at = DashGap; at + DashLength < length; at += DashLength + DashGap)
            {
                Vector2 middle = from + way * (at + DashLength * 0.5f);
                if (CityPlan.DistanceToRoad(middle, ignoredRoad: road) > CityPlan.RoadHalfWidth + DashLength)
                {
                    paint.Strip(from + way * at, from + way * (at + DashLength), 0.09f);
                }
            }
        }

        private static void AddCrossing(FlatMesh paint, Vector2 centre, Vector2 way)
        {
            var side = new Vector2(way.y, -way.x);
            const float stripe = 0.3f;
            const float halfLength = 1.4f;
            for (float at = -CityPlan.RoadHalfWidth + 0.7f; at < CityPlan.RoadHalfWidth; at += stripe * 4f)
            {
                Vector2 middle = centre + side * at;
                paint.Strip(middle - way * halfLength, middle + way * halfLength, stripe);
            }
        }

        /// <summary>A wall around the island, so nobody drives into the sea. It also closes the bridges.</summary>
        private static void BuildSeaWall(Transform island)
        {
            Material material = Material("Sidewalk");
            const float top = 1f;
            const float height = top - SeaHeight;
            for (int i = 0; i < CityPlan.Shore.Length; i++)
            {
                Vector2 from = CityPlan.Shore[i];
                Vector2 to = CityPlan.Shore[(i + 1) % CityPlan.Shore.Length];
                GameObject wall = SceneParts.Primitive(PrimitiveType.Cube, "Sea Wall", island,
                    ToWorld((from + to) * 0.5f, top - height * 0.5f),
                    new Vector3(0.6f, height, Vector2.Distance(from, to) + 0.6f), material);
                wall.transform.localRotation = Quaternion.LookRotation(ToWorld(to - from));
            }
        }

        private static void BuildBridges(Transform island)
        {
            foreach ((Vector2 start, Vector2 end) in CityPlan.Bridges)
            {
                Vector2 way = (end - start).normalized;
                float length = Vector2.Distance(start, end);
                Quaternion rotation = Quaternion.LookRotation(ToWorld(way));

                GameObject deck = SceneParts.Primitive(PrimitiveType.Cube, "Bridge", island,
                    ToWorld((start + end) * 0.5f, -0.55f),
                    new Vector3(CityPlan.RoadHalfWidth * 2f + 1f, 1f, length), Material("Sidewalk"));
                deck.transform.localRotation = rotation;

                // The board stands in front of the wall and faces the island.
                Vector3 place = ToWorld(start - way * 9f);
                GameObject board = SceneParts.Primitive(PrimitiveType.Cube, "Bridge Board", island,
                    place + Vector3.up * 1.6f, new Vector3(9f, 2.4f, 0.2f), Material("DarkMetal"));
                board.transform.localRotation = rotation;
                SceneParts.Sign("SignSoon", island,
                    place + Vector3.up * 1.6f - ToWorld(way) * 0.12f, rotation.eulerAngles.y, new Vector2(8.6f, 2.15f));
            }
        }

        /// <summary>Rows of houses along the roads. The same seed always gives the same city.</summary>
        /// <returns>The ground that is taken now.</returns>
        private static List<(Vector2 centre, float radius)> BuildHouses(Transform island)
        {
            Transform houses = SceneParts.Child("Houses", island, Vector3.zero).transform;
            var random = new System.Random(HouseSeed);
            var taken = new List<(Vector2 centre, float radius)>(CityPlan.FreeLots);
            taken.AddRange(HomeStreetBuilder.Lots);
            int last = -1;

            foreach (Vector2[] road in CityPlan.Roads)
            {
                foreach ((Vector2 from, Vector2 to) in CityPlan.Segments(road))
                {
                    Vector2 way = (to - from).normalized;
                    float length = Vector2.Distance(from, to);
                    foreach (float direction in new[] { -1f, 1f })
                    {
                        Vector2 side = new Vector2(way.y, -way.x) * direction;
                        int kind = NextKind(random, last);
                        for (float at = 0f; at < length;)
                        {
                            TownModels.House house = TownModels.Kinds[kind];
                            float edge = CityPlan.RoadHalfWidth + CityPlan.SidewalkWidth + 1f;
                            Vector2 centre = from + way * (at + house.Size.x * 0.5f) + side * (edge + house.Size.z * 0.5f);
                            float radius = new Vector2(house.Size.x, house.Size.z).magnitude * 0.5f;
                            if (!IsFree(centre, radius, house.Size.z, taken))
                            {
                                at += 3f;
                                continue;
                            }

                            taken.Add((centre, house.Size.x * 0.5f));
                            AddHouse(houses, centre, side, house, random.Next(2) == 0 ? "A" : "B");
                            at += house.Size.x + HouseGap;
                            last = kind;
                            kind = NextKind(random, last);
                        }
                    }
                }
            }

            return taken;
        }

        /// <summary>Two neighbours never look the same.</summary>
        private static int NextKind(System.Random random, int last)
        {
            int kind = random.Next(TownModels.Kinds.Length);
            return kind == last ? (kind + 1) % TownModels.Kinds.Length : kind;
        }

        private static bool IsFree(Vector2 centre, float radius, float depth, List<(Vector2 centre, float radius)> taken)
        {
            // Its own road is as near as its front, every other road has to be at least that far.
            const float sidewalk = CityPlan.RoadHalfWidth + CityPlan.SidewalkWidth;
            if (CityPlan.DistanceToRoad(centre) < sidewalk + depth * 0.5f + 0.9f
                || CityPlan.DistanceToShore(centre) < radius + 2f)
            {
                return false;
            }

            foreach ((Vector2 other, float otherRadius) in taken)
            {
                if (Vector2.Distance(centre, other) < radius + otherRadius)
                {
                    return false;
                }
            }

            return true;
        }

        private static void AddHouse(
            Transform parent, Vector2 centre, Vector2 side, TownModels.House house, string colours)
        {
            GameObject model = TownModels.Place(TownModels.Houses, house.Name + colours, parent,
                ToWorld(centre, GroundHeight), StreetBuilder.FacingRoad(side));
            TownModels.Block(model, Vector3.up * (house.Size.y * 0.5f), house.Size);
        }

        private static Material Material(string name) => SceneParts.Load<Material>($"Assets/Materials/{name}.mat");
    }
}
