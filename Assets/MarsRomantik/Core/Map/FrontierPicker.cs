using MarsRomantik.Core.Hex;

namespace MarsRomantik.Core.Map
{
    /// <summary>İmlecin gösterdiği noktaya en yakın konulabilir hücreyi bulur.</summary>
    public static class FrontierPicker
    {
        /// <summary>
        /// Noktaya merkezi en yakın sınır hücresini verir; hücre merkezi noktadan
        /// <paramref name="maxDistance"/> uzaklığından ötedeyse false döner (imleç haritadan uzakta).
        /// Uzaklıklar tam eşitse küçük q, sonra küçük r kazanır; sonuç haritanın iç sırasına bağlı
        /// değildir. Nokta sonlu değilse ya da sınır boşsa false döner.
        /// </summary>
        public static bool TryNearest(HexMap map, HexLayout layout, WorldPoint point, double maxDistance, out HexCoord cell)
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

            bool found = false;
            double best = double.MaxValue;
            foreach (HexCoord candidate in map.FrontierCells)
            {
                WorldPoint center = layout.CellToWorld(candidate);
                double dx = center.X - point.X;
                double dz = center.Z - point.Z;
                double distance = dx * dx + dz * dz;

                if (!found || distance < best || (distance == best && IsBefore(candidate, cell)))
                {
                    found = true;
                    best = distance;
                    cell = candidate;
                }
            }
            if (found && best > maxDistance * maxDistance)
            {
                cell = default;
                return false;
            }
            return found;
        }

        /// <summary>
        /// Organik altıgende seçim: nokta (titretilmiş) bir sınır hücresinin içindeyse o hücre — görünen hücre seçilen
        /// hücredir. Değilse (dolu hücrenin ya da haritanın dışındaki boşluğun üstü), merkezi
        /// <paramref name="maxDistance"/> içinde kalan sınır hücrelerinden **görünen çokgeni** noktaya en yakın olana
        /// yapışılır; böylece imleç bir hücrenin çokgenine girerken el başka hücreden sıçramaz (konsey incelemesi).
        /// Eşitlikte küçük q, sonra küçük r kazanır. Alan organik değilken (titreme ve kıvrım 0) <see cref="TryNearest"/> ile aynıdır.
        /// </summary>
        public static bool TryPick(HexMap map, OrganicHexField field, WorldPoint point, double maxDistance, out HexCoord cell)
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
            foreach (HexCoord candidate in map.FrontierCells)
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

        private static bool IsBefore(HexCoord a, HexCoord b)
        {
            return a.Q != b.Q ? a.Q < b.Q : a.R < b.R;
        }
    }
}
