using UnityEngine;

namespace Etru.Route
{
    /// <summary>Decides the next goal and where it lies, seen from the player.</summary>
    public static class RouteRules
    {
        /// <summary>
        /// Follows from where the van is, not from what happened before. A player who gets out halfway
        /// or parks somewhere else always gets the right goal again.
        /// </summary>
        public static Goal Next(bool isInVan, bool isVanThere)
        {
            if (isInVan)
            {
                return isVanThere ? Goal.GetOut : Goal.Drive;
            }

            return isVanThere ? Goal.Enter : Goal.GetIn;
        }

        /// <summary>Metres along the ground.</summary>
        public static float Distance(Vector3 from, Vector3 to)
        {
            Vector3 way = to - from;
            way.y = 0f;
            return way.magnitude;
        }

        /// <summary>Degrees the player would have to turn to face the goal. Positive is to the right.</summary>
        /// <param name="yaw">Where he looks now, in degrees around the vertical axis.</param>
        public static float Bearing(Vector3 from, float yaw, Vector3 to)
        {
            Vector3 way = to - from;
            return Mathf.DeltaAngle(yaw, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg);
        }
    }
}
