using MarsRomantik.Core.Grid;

namespace MarsRomantik.Core.Map
{
    /// <summary>İmlecin gösterdiği noktaya en yakın konulabilir hücreyi bulur.</summary>
    public static class FrontierPicker
    {
        /// <summary>
        /// Gezegende seçim: nokta (gezegen yüzeyinde) bir sınır hücresinin içindeyse o hücre. Değilse (dolu hücrenin
        /// üstü), merkezi <paramref name="maxDistance"/> içinde kalan sınır hücrelerinden çokgeni noktaya en yakın olana
        /// yapışılır. Eşitlikte sırada küçük hücre kazanır; sonuç haritanın iç sırasına bağlı değildir. Nokta sonlu
        /// değilse, sınır boşsa ya da eşik içinde hücre yoksa false döner.
        /// </summary>
        public static bool TryNearest(CellMap map, CellLayout layout, Vec3 point, double maxDistance, out CellCoord cell)
        {
            cell = default;
            if (map == null)
            {
                throw new System.ArgumentNullException(nameof(map));
            }
            if (!point.IsFinite || point.Length == 0.0)
            {
                return false;
            }
            if (layout.TryWorldToCell(point, out CellCoord inside) && map.IsFrontier(inside))
            {
                cell = inside;
                return true;
            }

            Vec3 onSurface = layout.SurfacePoint(point);
            bool found = false;
            double best = double.MaxValue;
            double reach = maxDistance * maxDistance;
            foreach (CellCoord candidate in map.FrontierCells)
            {
                Vec3 d = layout.CellToWorld(candidate) - onSurface;
                if (Vec3.Dot(d, d) > reach)
                {
                    continue;
                }
                double outside = layout.OutsideDistance(candidate, onSurface);
                if (!found || outside < best || (outside == best && candidate.CompareTo(cell) < 0))
                {
                    found = true;
                    best = outside;
                    cell = candidate;
                }
            }
            return found;
        }

        /// <summary>
        /// <see cref="TryNearest"/> gibi, ama şu anki hücre "yapışkan": imleç o hücrenin kenarını
        /// <paramref name="stickiness"/>'ten az aşmışsa el yerinde kalır. İki hücrenin sınırında el titreyip gidip gelmez
        /// (UX turu, 2026-12-09: "karoları havada gezdirme daha smooth olmalı").
        /// </summary>
        public static bool TryNearestSticky(CellMap map, CellLayout layout, Vec3 point, double maxDistance, bool hasCurrent,
            CellCoord current, double stickiness, out CellCoord cell)
        {
            if (!TryNearest(map, layout, point, maxDistance, out cell))
            {
                return false;
            }
            if (hasCurrent && !cell.Equals(current) && stickiness > 0.0 && map.IsFrontier(current)
                && layout.OutsideDistance(current, layout.SurfacePoint(point)) <= stickiness)
            {
                cell = current;
            }
            return true;
        }
    }
}
