using UnityEngine;

namespace Lazarus
{
    /// <summary>
    /// Безопасная зона лагеря. Пока игрок внутри, зомби его не видят и не атакуют,
    /// а навигационная сетка внутри лагеря вырезана, чтобы зомби не заходили внутрь.
    /// </summary>
    public static class CampZone
    {
        /// <summary>Радиус безопасной зоны вокруг центра лагеря (покрывает палатки и костёр).</summary>
        public const float Radius = 16.5f;
        public const float NavHoleSize = Radius * 2f + 1f;

        public static Vector3 Center => WorldLayout.Camp;

        public static bool Contains(Vector3 point)
        {
            float dx = point.x - WorldLayout.Camp.x;
            float dz = point.z - WorldLayout.Camp.z;
            return dx * dx + dz * dz <= Radius * Radius;
        }

        public static float DistanceToEdge(Vector3 point)
        {
            float dx = point.x - WorldLayout.Camp.x;
            float dz = point.z - WorldLayout.Camp.z;
            return Mathf.Sqrt(dx * dx + dz * dz) - Radius;
        }

        public static bool PlayerInside => Game.Player != null && Contains(Game.Player.transform.position);

        /// <summary>Ближайшая точка снаружи лагеря (с запасом), чтобы вытолкнуть заблудившегося зомби.</summary>
        public static Vector3 ClosestOutside(Vector3 point, float margin = 2.5f)
        {
            Vector3 delta = point - WorldLayout.Camp;
            delta.y = 0f;
            if (delta.sqrMagnitude < 0.01f) delta = Vector3.forward;
            delta.Normalize();
            return WorldLayout.Camp + delta * (Radius + margin);
        }
    }
}
