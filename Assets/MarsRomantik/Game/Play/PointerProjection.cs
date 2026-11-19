using MarsRomantik.Core.Grid;
using UnityEngine;

namespace MarsRomantik.Game.Play
{
    /// <summary>İmleç ışınını gezegenin yüzeyine indirir.</summary>
    public static class PointerProjection
    {
        /// <summary>
        /// Işının gezegen küresine (harita nesnesinin yerel uzayında, merkez orijinde) ilk çarptığı nokta. Konulabilir
        /// hücreler boş olduğu için karoların üst yüzü değil küre (hücre köşelerinin küresi) kullanılır. Işın gezegeni
        /// ıskalarsa false.
        /// </summary>
        public static bool TryRayToMapPoint(Ray ray, Transform map, CellLayout layout, out Vec3 point)
        {
            point = default;
            if (map == null)
            {
                return false;
            }
            Vector3 origin = map.InverseTransformPoint(ray.origin);
            Vector3 direction = map.InverseTransformDirection(ray.direction);
            return layout.TryRaySphere(new Vec3(origin.x, origin.y, origin.z), new Vec3(direction.x, direction.y, direction.z), out point)
                && point.IsFinite;
        }
    }
}
