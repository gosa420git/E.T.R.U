using System.Collections.Generic;
using UnityEngine;

namespace Etru.EditorTools
{
    /// <summary>
    /// Gordan's house and the round street around it, at the roundabout in the north east of island 1 (1 on the sketch).
    /// A quiet nod to a famous cul-de-sac of old games, not a copy: an old wooden house with a garage and boarded
    /// windows, bungalows around the roundabout, palm trees and lamps. The models are made by
    /// Tools/Models/etru_models/home_street.py (kuca_gordan.glb). For now it is seen only from outside.
    /// </summary>
    internal static class HomeStreetBuilder
    {
        public const string Models = "kuca_gordan";
        private const string HousePart = "Gordan House";

        private const float SidewalkEdge = CityPlan.RoundaboutRadius + CityPlan.RoadHalfWidth + CityPlan.SidewalkWidth;
        /// <summary>The front fences stand on the grass, just behind the sidewalk around the roundabout.</summary>
        private const float FenceRadius = SidewalkEdge + 0.4f;
        private const float LampRadius = SidewalkEdge - 0.6f;
        /// <summary>The top of the grass in the middle of the roundabout (IslandBuilder).</summary>
        private const float IslandTop = 0.5f;

        /// <summary>Gordan's house stands south of the roundabout and looks at it. Angles: 0 is east, 90 north.</summary>
        private const float HouseAngle = 270f;

        // Gordan's lot, measured from the origin of its model: the middle of the front fence (home_street.py).
        private const float LotHalfWidth = 9.05f;
        private const float LotDepth = 17.5f;
        private static readonly Vector3 HouseCentre = new(2.65f, 3.6f, 9.5f);
        private static readonly Vector3 HouseSize = new(11f, 7.2f, 9f);
        private static readonly Vector3 GarageCentre = new(-5.65f, 1.6f, 7f);
        private static readonly Vector3 GarageSize = new(5.6f, 3.2f, 6f);
        private static readonly Vector3 PorchCentre = new(4.25f, 0.9f, 3.95f);
        private static readonly Vector3 PorchSize = new(7.2f, 1.8f, 2.1f);
        private const float FenceHeight = 0.85f;
        /// <summary>The front fence from left to right, as seen from the street: gaps for the driveway and the path.</summary>
        private static readonly (float from, float to)[] FrontFence = { (-9.05f, -8.15f), (-3.15f, 0.85f), (2.85f, 9.05f) };
        /// <summary>Two tall palms behind the house, seen over its roof from the street.</summary>
        private static readonly (string part, Vector2 place)[] BackyardPalms =
        {
            ("Palm Tall", new Vector2(7.2f, 15.5f)), ("Palm Short", new Vector2(-2.5f, 16.2f))
        };

        // Bungalows: the middle of their walls is this far behind the fence line, and they look at the roundabout.
        private const float BungalowSetback = 8f;
        private const float BungalowRadius = 10f;
        private static readonly Vector3 BungalowSize = new(12f, 3.4f, 10f);
        private static readonly (string part, float angle)[] Bungalows =
        {
            ("Bungalow 1", 222f), ("Bungalow 2", 140f), ("Bungalow 3", 95f), ("Bungalow 4", 50f)
        };

        private static readonly (string part, float angle, float radius)[] RingPalms =
        {
            ("Palm Tall", 0f, 27f), ("Palm Short", 20f, 27.5f), ("Palm Tall", 72f, 27f), ("Palm Short", 114f, 27f),
            ("Palm Tall", 325f, 27f), ("Palm Short", 343f, 27.5f), ("Palm Tall", 241f, 27.5f)
        };

        private static readonly (string part, float angle, float scale)[] IslandPalms =
        {
            ("Palm Tall", 30f, 1f), ("Palm Short", 150f, 1.1f), ("Palm Tall", 265f, 0.9f)
        };
        private const float IslandPalmRadius = 6f;

        private static readonly float[] LampAngles = { 20f, 72f, 114f, 157f, 205f, 238f, 305f, 340f };

        /// <summary>The middle of Gordan's front fence, where his path meets the sidewalk.</summary>
        public static Vector2 HouseFront => Around(HouseAngle, FenceRadius);

        /// <summary>Ground that the houses and trees of the town have to leave free.</summary>
        public static IEnumerable<(Vector2 centre, float radius)> Lots
        {
            get
            {
                yield return (Around(HouseAngle, FenceRadius + LotDepth * 0.5f),
                    new Vector2(LotHalfWidth, LotDepth * 0.5f).magnitude);
                foreach ((string part, float angle) in Bungalows)
                {
                    yield return (Around(angle, FenceRadius + BungalowSetback), BungalowRadius);
                }

                foreach ((string part, float angle, float radius) in RingPalms)
                {
                    yield return (Around(angle, radius), 1.5f);
                }
            }
        }

        public static void Build(Transform island)
        {
            Transform street = SceneParts.Child("Home Street", island, Vector3.zero).transform;
            BuildGordanHouse(street);

            foreach ((string part, float angle) in Bungalows)
            {
                GameObject bungalow = Place(part, street, Around(angle, FenceRadius + BungalowSetback),
                    IslandBuilder.GroundHeight, FacingRoundabout(angle));
                TownModels.Block(bungalow, Vector3.up * (BungalowSize.y * 0.5f), BungalowSize);
            }

            foreach ((string part, float angle, float radius) in RingPalms)
            {
                Palm(part, street, Around(angle, radius), IslandBuilder.GroundHeight, angle * 3f, 1f);
            }

            foreach ((string part, float angle, float scale) in IslandPalms)
            {
                Palm(part, street, Around(angle, IslandPalmRadius), IslandTop, angle, scale);
            }

            foreach (float angle in LampAngles)
            {
                GameObject lamp = TownModels.Place(TownModels.Street, "Street Lamp", street,
                    IslandBuilder.ToWorld(Around(angle, LampRadius), IslandBuilder.SidewalkHeight), FacingRoundabout(angle));
                TownModels.Block(lamp, new Vector3(0f, 2.5f, 0f), new Vector3(0.25f, 5f, 0.25f));
                TownModels.HideWhenSmall(lamp, 0.03f);
            }
        }

        private static void BuildGordanHouse(Transform street)
        {
            GameObject house = Place(HousePart, street, HouseFront, IslandBuilder.GroundHeight, FacingRoundabout(HouseAngle));
            TownModels.Block(house, HouseCentre, HouseSize);
            TownModels.Block(house, GarageCentre, GarageSize);
            TownModels.Block(house, PorchCentre, PorchSize);
            foreach ((float from, float to) in FrontFence)
            {
                Fence(house, new Vector2(from, 0f), new Vector2(to, 0f));
            }

            Fence(house, new Vector2(-LotHalfWidth, 0f), new Vector2(-LotHalfWidth, LotDepth));
            Fence(house, new Vector2(LotHalfWidth, 0f), new Vector2(LotHalfWidth, LotDepth));
            Fence(house, new Vector2(-LotHalfWidth, LotDepth), new Vector2(LotHalfWidth, LotDepth));

            foreach ((string part, Vector2 place) in BackyardPalms)
            {
                Vector3 world = house.transform.TransformPoint(new Vector3(place.x, 0f, place.y));
                Palm(part, street, new Vector2(world.x, world.z), IslandBuilder.GroundHeight, place.x * 40f, 1f);
            }
        }

        /// <summary>A thin wall along a fence of the lot, in the space of the house model.</summary>
        private static void Fence(GameObject house, Vector2 from, Vector2 to)
        {
            Vector2 middle = (from + to) * 0.5f;
            Vector2 size = to - from;
            TownModels.Block(house, new Vector3(middle.x, FenceHeight * 0.5f, middle.y),
                new Vector3(Mathf.Max(Mathf.Abs(size.x), 0.15f), FenceHeight, Mathf.Max(Mathf.Abs(size.y), 0.15f)));
        }

        private static void Palm(string part, Transform street, Vector2 place, float height, float turn, float scale)
        {
            GameObject palm = Place(part, street, place, height, Quaternion.Euler(0f, turn, 0f));
            palm.transform.localScale = Vector3.one * scale;
            TownModels.Block(palm, new Vector3(0f, 1.5f, 0f), new Vector3(0.5f, 3f, 0.5f));
            TownModels.HideWhenSmall(palm, 0.02f);
        }

        private static GameObject Place(string part, Transform street, Vector2 place, float height, Quaternion rotation) =>
            TownModels.Place(Models, part, street, IslandBuilder.ToWorld(place, height), rotation);

        /// <summary>A point around the middle of the roundabout.</summary>
        private static Vector2 Around(float angle, float radius)
        {
            float radians = angle * Mathf.Deg2Rad;
            return CityPlan.Roundabout + new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * radius;
        }

        /// <summary>The front of a thing at this angle looks back at the middle of the roundabout.</summary>
        private static Quaternion FacingRoundabout(float angle)
        {
            float radians = angle * Mathf.Deg2Rad;
            return StreetBuilder.FacingRoad(new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)));
        }
    }
}
