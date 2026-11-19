using MarsRomantik.Core.Grid;
using UnityEngine;

namespace MarsRomantik.Game.Play
{
    /// <summary>İmleç ışınını harita düzlemine indirir.</summary>
    public static class PointerProjection
    {
        private const float MinVerticalSlope = 1e-6f;

        /// <summary>
        /// Işının y = planeY yatay düzlemini kestiği nokta. Işın düzleme paralelse ya da düzlem
        /// ışının arkasındaysa false döner.
        /// </summary>
        public static bool TryRayToHorizontalPlane(Ray ray, float planeY, out Vector3 point)
        {
            point = default;
            if (Mathf.Abs(ray.direction.y) < MinVerticalSlope)
            {
                return false;
            }

            float distance = (planeY - ray.origin.y) / ray.direction.y;
            if (distance < 0f || float.IsNaN(distance) || float.IsInfinity(distance))
            {
                return false;
            }

            point = ray.GetPoint(distance);
            return true;
        }

        /// <summary>
        /// Işının harita nesnesinin zemin düzlemini kestiği noktayı haritanın yerel (X, Z)
        /// koordinatlarında verir. Konulabilir hücreler boş olduğu için karoların üst yüzü değil
        /// zemin (halkaların düzlemi) kullanılır. Harita nesnesinin döndürülmediği varsayılır.
        /// </summary>
        public static bool TryRayToMapPoint(Ray ray, Transform map, out WorldPoint point)
        {
            point = default;
            if (map == null || !TryRayToHorizontalPlane(ray, map.position.y, out Vector3 world))
            {
                return false;
            }

            Vector3 local = map.InverseTransformPoint(world);
            point = new WorldPoint(local.x, local.z);
            return point.IsFinite;
        }
    }
}
