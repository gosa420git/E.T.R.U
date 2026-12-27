using System.Collections.Generic;
using UnityEngine;

namespace Etru.EditorTools
{
    /// <summary>Grey-box island: ground, roads, sea wall, locked bridges and simple houses.</summary>
    internal static class IslandBuilder
    {
        // Everything is flat for the wheels. Only the drawing has small steps, so nothing flickers.
        private const float GroundHeight = -0.06f;
        private const float SidewalkHeight = -0.03f;
        private const float PaintHeight = 0.02f;
        private const float SeaHeight = -2.5f;

        private const float DashLength = 3f;
        private const float DashGap = 6f;
        private const float HouseGap = 5f;
        private const int HouseSeed = 7;

        public static Transform Build()
        {
            Transform island = new GameObject("Island").transform;
            BuildGround(island);
            BuildRoads(island);
            BuildSeaWall(island);
            BuildBridges(island);
            BuildHouses(island);
            return island;
        }

        public static Vector3 ToWorld(Vector2 point, float height = 0f) => new(point.x, height, point.y);

        private static void BuildGround(Transform island)
        {
            var grass = new FlatMesh();
            grass.Fan(CityPlan.Shore);
            grass.Build("Grass", island, GroundHeight, Material("Grass"));

            GameObject floor = SceneParts.Child("Floor", island, Vector3.down * 0.5f, typeof(BoxCollider));
            floor.GetComponent<BoxCollider>().size = new Vector3(1000f, 1f, 800f);

            SceneParts.Decoration(PrimitiveType.Cube, "Sea", island,
                new Vector3(0f, SeaHeight - 0.5f, 0f), new Vector3(2400f, 1f, 2400f), Material("Sea"));
        }

        private static void BuildRoads(Transform island)
        {
            var sidewalk = new FlatMesh();
            var asphalt = new FlatMesh();
            var paint = new FlatMesh();
            const float outer = CityPlan.RoadHalfWidth + CityPlan.SidewalkWidth;

            foreach (Vector2[] road in CityPlan.Roads)
            {
                foreach ((Vector2 from, Vector2 to) in CityPlan.Segments(road))
                {
                    sidewalk.Strip(from, to, outer);
                    asphalt.Strip(from, to, CityPlan.RoadHalfWidth);
                    AddDashes(paint, road, from, to);
                }

                foreach (Vector2 corner in road)
                {
                    sidewalk.Disc(corner, outer);
                    asphalt.Disc(corner, CityPlan.RoadHalfWidth);
                }
            }

            const float roundabout = CityPlan.RoundaboutRadius + CityPlan.RoadHalfWidth;
            sidewalk.Disc(CityPlan.Roundabout, roundabout + CityPlan.SidewalkWidth);
            asphalt.Disc(CityPlan.Roundabout, roundabout);

            foreach ((Vector2 start, Vector2 end) in CityPlan.Bridges)
            {
                asphalt.Strip(start, end, CityPlan.RoadHalfWidth);
            }

            sidewalk.Build("Sidewalks", island, SidewalkHeight, Material("Sidewalk"));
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

        /// <summary>Rows of boxes along the roads. The same seed always gives the same city.</summary>
        private static void BuildHouses(Transform island)
        {
            Transform houses = SceneParts.Child("Houses", island, Vector3.zero).transform;
            var random = new System.Random(HouseSeed);
            var taken = new List<(Vector2 centre, float radius)>(CityPlan.FreeLots);
            Material[] walls = { Material("HouseLight"), Material("HouseMid"), Material("HouseDark") };
            Material roof = Material("HouseRoof");

            foreach (Vector2[] road in CityPlan.Roads)
            {
                foreach ((Vector2 from, Vector2 to) in CityPlan.Segments(road))
                {
                    Vector2 way = (to - from).normalized;
                    var side = new Vector2(way.y, -way.x);
                    float length = Vector2.Distance(from, to);
                    foreach (float direction in new[] { -1f, 1f })
                    {
                        for (float at = 0f; at < length;)
                        {
                            float width = Range(random, 11f, 18f);
                            float depth = Range(random, 10f, 14f);
                            float height = Range(random, 5f, 13f);
                            Material wall = walls[random.Next(walls.Length)];
                            float edge = CityPlan.RoadHalfWidth + CityPlan.SidewalkWidth + 1f;
                            Vector2 centre = from + way * (at + width * 0.5f) + side * (direction * (edge + depth * 0.5f));
                            float radius = new Vector2(width, depth).magnitude * 0.5f;
                            if (!IsFree(centre, radius, depth, taken))
                            {
                                at += 3f;
                                continue;
                            }

                            taken.Add((centre, width * 0.5f));
                            AddHouse(houses, centre, way, new Vector3(width, height, depth), wall, roof);
                            at += width + HouseGap;
                        }
                    }
                }
            }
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
            Transform parent, Vector2 centre, Vector2 way, Vector3 size, Material wall, Material roof)
        {
            Transform house = SceneParts.Child("House", parent, ToWorld(centre)).transform;
            // The width of the house runs along the road.
            house.localRotation = Quaternion.LookRotation(new Vector3(-way.y, 0f, way.x));
            SceneParts.Primitive(PrimitiveType.Cube, "Walls", house,
                new Vector3(0f, size.y * 0.5f - 0.1f, 0f), size, wall);
            SceneParts.Decoration(PrimitiveType.Cube, "Roof", house,
                new Vector3(0f, size.y, 0f), new Vector3(size.x + 0.6f, 0.4f, size.z + 0.6f), roof);
        }

        private static float Range(System.Random random, float min, float max) =>
            Mathf.Lerp(min, max, (float)random.NextDouble());

        private static Material Material(string name) => SceneParts.Load<Material>($"Assets/Materials/{name}.mat");
    }
}
