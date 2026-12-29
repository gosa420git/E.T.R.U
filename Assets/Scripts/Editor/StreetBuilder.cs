using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Etru.EditorTools
{
    /// <summary>Lamps, benches, trees and clouds. The same seed always gives the same city.</summary>
    internal static class StreetBuilder
    {
        private const int Seed = 11;
        private const float LampDistance = 26f;
        private const float KerbSide = CityPlan.RoadHalfWidth + CityPlan.SidewalkWidth - 0.6f;
        private const float TreeLine = CityPlan.RoadHalfWidth + CityPlan.SidewalkWidth + 3f;
        private const float TreeSpacing = 7f;
        private const int ParkTrees = 170;

        /// <summary>How much of the screen height a thing needs to be drawn.</summary>
        private const float SmallThing = 0.03f;
        private const float Tree = 0.02f;

        private static readonly string[] SidewalkThings = { "Bench", "Bin", "Hydrant", "Bin", "Bench" };

        /// <param name="houses">Taken ground: the middle of each house and half of its diagonal.</param>
        public static void Build(Transform island, IReadOnlyList<(Vector2 centre, float radius)> houses)
        {
            Transform street = SceneParts.Child("Street", island, Vector3.zero).transform;
            var random = new System.Random(Seed);
            BuildFixedThings(street);

            var trees = new List<Vector2>();
            foreach (Vector2[] road in CityPlan.Roads)
            {
                foreach ((Vector2 from, Vector2 to) in CityPlan.Segments(road))
                {
                    LineSidewalk(street, from, to, random);
                    LineWithTrees(street, from, to, houses, trees, random);
                }
            }

            PlantParks(street, houses, trees, random);
            BuildClouds(street, random);
        }

        private static void BuildFixedThings(Transform street)
        {
            foreach (Vector2 place in CityPlan.Kiosks)
            {
                GameObject kiosk = Place("Kiosk", street, place, Quaternion.identity, SmallThing);
                TownModels.Block(kiosk, new Vector3(0f, 1.3f, 0f), new Vector3(3f, 2.6f, 2.2f));
            }

            foreach (Vector2 place in CityPlan.ToiletCabins)
            {
                GameObject cabin = Place("Toilet Cabin", street, place, Quaternion.identity, SmallThing);
                TownModels.Block(cabin, new Vector3(0f, 1.2f, 0f), new Vector3(1.2f, 2.4f, 1.2f));
            }
        }

        private static void LineSidewalk(Transform street, Vector2 from, Vector2 to, System.Random random)
        {
            Vector2 way = (to - from).normalized;
            float length = Vector2.Distance(from, to);
            foreach (float direction in new[] { -1f, 1f })
            {
                Vector2 side = new Vector2(way.y, -way.x) * direction;
                Quaternion toRoad = FacingRoad(side);
                // The lamps of the two sides take turns.
                for (float at = direction < 0f ? LampDistance * 0.5f : LampDistance; at < length; at += LampDistance)
                {
                    Vector2 lampPlace = from + way * at + side * KerbSide;
                    if (IsSidewalkFree(lampPlace))
                    {
                        GameObject lamp = Place("Street Lamp", street, lampPlace, toRoad, SmallThing);
                        TownModels.Block(lamp, new Vector3(0f, 2.5f, 0f), new Vector3(0.25f, 5f, 0.25f));
                    }

                    string name = SidewalkThings[random.Next(SidewalkThings.Length)];
                    Vector2 thingPlace = lampPlace + way * SceneRandom.Range(random, 4f, 10f);
                    if (IsSidewalkFree(thingPlace))
                    {
                        // Not solid: a van that gets stuck on a bin is no fun.
                        Place(name, street, thingPlace, toRoad, SmallThing);
                    }
                }
            }
        }

        private static void LineWithTrees(
            Transform street, Vector2 from, Vector2 to, IReadOnlyList<(Vector2 centre, float radius)> houses,
            List<Vector2> trees, System.Random random)
        {
            Vector2 way = (to - from).normalized;
            float length = Vector2.Distance(from, to);
            foreach (float direction in new[] { -1f, 1f })
            {
                Vector2 side = new Vector2(way.y, -way.x) * direction;
                for (float at = 0f; at < length; at += TreeSpacing * 0.5f)
                {
                    Plant(street, from + way * at + side * TreeLine, houses, trees, random);
                }
            }
        }

        private static void PlantParks(
            Transform street, IReadOnlyList<(Vector2 centre, float radius)> houses, List<Vector2> trees,
            System.Random random)
        {
            for (int i = 0; i < ParkTrees; i++)
            {
                var place = new Vector2(SceneRandom.Range(random, -350f, 260f), SceneRandom.Range(random, -200f, 210f));
                Plant(street, place, houses, trees, random);
            }
        }

        private static void Plant(
            Transform street, Vector2 place, IReadOnlyList<(Vector2 centre, float radius)> houses, List<Vector2> trees,
            System.Random random)
        {
            if (!CityPlan.IsOnIsland(place)
                || CityPlan.DistanceToRoad(place) < TreeLine - 0.5f
                || CityPlan.DistanceToShore(place) < 4f)
            {
                return;
            }

            foreach ((Vector2 centre, float radius) in houses)
            {
                if (Vector2.Distance(centre, place) < radius + 2.2f)
                {
                    return;
                }
            }

            foreach (Vector2 other in trees)
            {
                if (Vector2.Distance(other, place) < TreeSpacing)
                {
                    return;
                }
            }

            trees.Add(place);
            int kind = random.Next(5);
            string name = kind switch { 0 => "Bush", 1 => "Tree Tall", _ => "Tree Round" };
            GameObject tree = Place(name, street, place, Quaternion.Euler(0f, random.Next(360), 0f), Tree);
            tree.transform.localScale = Vector3.one * SceneRandom.Range(random, 0.85f, 1.25f);
            if (kind != 0)
            {
                TownModels.Block(tree, new Vector3(0f, 1.2f, 0f), new Vector3(0.45f, 2.4f, 0.45f));
            }
        }

        private static void BuildClouds(Transform street, System.Random random)
        {
            const int count = 11;
            for (int i = 0; i < count; i++)
            {
                float angle = (i + SceneRandom.Range(random, 0f, 0.7f)) * Mathf.PI * 2f / count;
                float distance = SceneRandom.Range(random, 190f, 400f);
                GameObject cloud = TownModels.Place(TownModels.Street, "Cloud", street,
                    new Vector3(Mathf.Cos(angle) * distance, SceneRandom.Range(random, 75f, 125f), Mathf.Sin(angle) * distance),
                    Quaternion.Euler(0f, random.Next(360), 0f));
                cloud.transform.localScale = Vector3.one * SceneRandom.Range(random, 1f, 2f);
                foreach (Renderer part in cloud.GetComponentsInChildren<Renderer>())
                {
                    part.shadowCastingMode = ShadowCastingMode.Off;
                }
            }
        }

        /// <summary>Turns the front of a thing to the road. side points from the road to the thing.</summary>
        public static Quaternion FacingRoad(Vector2 side) =>
            Quaternion.LookRotation(IslandBuilder.ToWorld(side));

        /// <summary>Crossings, the fronts of the offices, the post office, the pub (its bikes) and the food stand stay empty.</summary>
        private static bool IsSidewalkFree(Vector2 place)
        {
            if (CityPlan.DistanceToRoad(place) < KerbSide - 0.1f || !CityPlan.IsOnIsland(place)
                || CityPlan.DistanceToShore(place) < 3f)
            {
                return false;
            }

            if (Vector2.Distance(place, CityPlan.BigOfficeFront) < 11f || Vector2.Distance(place, CityPlan.OfficeFront) < 5f
                || Vector2.Distance(place, CityPlan.PostFront) < 14f
                || Vector2.Distance(place, CityPlan.FoodStandFront) < 4f
                || Vector2.Distance(place, CityPlan.PubFront) < 9f)
            {
                return false;
            }

            foreach (Vector2[] things in new[] { CityPlan.Kiosks, CityPlan.ToiletCabins })
            {
                foreach (Vector2 thing in things)
                {
                    if (Vector2.Distance(place, thing) < 3.5f)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        private static GameObject Place(
            string name, Transform street, Vector2 place, Quaternion rotation, float screenHeight)
        {
            GameObject thing = TownModels.Place(
                TownModels.Street, name, street, IslandBuilder.ToWorld(place, IslandBuilder.SidewalkHeight), rotation);
            TownModels.HideWhenSmall(thing, screenHeight);
            return thing;
        }
    }
}
