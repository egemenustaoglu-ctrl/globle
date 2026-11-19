using MarsRomantik.Core.Grid;

namespace MarsRomantik.Core.Map
{
    /// <summary>İmlecin gösterdiği noktaya en yakın konulabilir hücreyi bulur.</summary>
    public static class FrontierPicker
    {
        /// <summary>
        /// Düzenli ızgarada seçim: nokta bir sınır hücresinin içindeyse o hücre. Değilse (dolu hücrenin ya da haritanın
        /// dışındaki boşluğun üstü), merkezi <paramref name="maxDistance"/> içinde kalan sınır hücrelerinden çokgeni noktaya
        /// en yakın olana yapışılır (Kahire beşgeninde merkeze en yakın hücre, noktayı içeren hücre olmayabilir). Eşitlikte
        /// sırada küçük hücre kazanır; sonuç haritanın iç sırasına bağlı değildir. Nokta sonlu değilse, sınır boşsa ya da
        /// eşik içinde hücre yoksa false döner.
        /// </summary>
        public static bool TryNearest(CellMap map, CellLayout layout, WorldPoint point, double maxDistance, out CellCoord cell)
        {
            cell = default;
            if (map == null)
            {
                throw new System.ArgumentNullException(nameof(map));
            }
            if (!point.IsFinite)
            {
                return false;
            }
            if (layout.TryWorldToCell(point, out CellCoord inside) && map.IsFrontier(inside))
            {
                cell = inside;
                return true;
            }

            bool found = false;
            double best = double.MaxValue;
            double reach = maxDistance * maxDistance;
            foreach (CellCoord candidate in map.FrontierCells)
            {
                WorldPoint center = layout.CellToWorld(candidate);
                double dx = center.X - point.X;
                double dz = center.Z - point.Z;
                if (dx * dx + dz * dz > reach)
                {
                    continue;
                }
                double outside = layout.OutsideDistance(candidate, point);
                if (!found || outside < best || (outside == best && IsBefore(candidate, cell)))
                {
                    found = true;
                    best = outside;
                    cell = candidate;
                }
            }
            return found;
        }

        /// <summary>
        /// Organik hücrelerde seçim: nokta (titretilmiş) bir sınır hücresinin içindeyse o hücre — görünen hücre seçilen
        /// hücredir. Değilse (dolu hücrenin ya da haritanın dışındaki boşluğun üstü), merkezi
        /// <paramref name="maxDistance"/> içinde kalan sınır hücrelerinden **görünen çokgeni** noktaya en yakın olana
        /// yapışılır; böylece imleç bir hücrenin çokgenine girerken el başka hücreden sıçramaz (konsey incelemesi).
        /// Eşitlikte sırada küçük hücre kazanır. Alan organik değilken (titreme ve kıvrım 0) <see cref="TryNearest"/> ile aynıdır.
        /// </summary>
        public static bool TryPick(CellMap map, OrganicField field, WorldPoint point, double maxDistance, out CellCoord cell)
        {
            if (map == null)
            {
                throw new System.ArgumentNullException(nameof(map));
            }
            if (!field.IsOrganic)
            {
                return TryNearest(map, field.Layout, point, maxDistance, out cell);
            }
            if (field.TryLocate(point, out cell) && map.IsFrontier(cell))
            {
                return true;
            }
            cell = default;
            if (!point.IsFinite)
            {
                return false;
            }

            bool found = false;
            double best = double.MaxValue;
            double reach = maxDistance * maxDistance;
            foreach (CellCoord candidate in map.FrontierCells)
            {
                WorldPoint center = field.Layout.CellToWorld(candidate);
                double dx = center.X - point.X;
                double dz = center.Z - point.Z;
                if (dx * dx + dz * dz > reach)
                {
                    continue;
                }
                double outside = field.OutsideDistance(candidate, point);
                if (!found || outside < best || (outside == best && IsBefore(candidate, cell)))
                {
                    found = true;
                    best = outside;
                    cell = candidate;
                }
            }
            return found;
        }

        private static bool IsBefore(CellCoord a, CellCoord b)
        {
            return a.CompareTo(b) < 0;
        }
    }
}
