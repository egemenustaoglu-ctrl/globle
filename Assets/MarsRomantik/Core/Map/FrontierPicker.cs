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

        private static bool IsBefore(HexCoord a, HexCoord b)
        {
            return a.Q != b.Q ? a.Q < b.Q : a.R < b.R;
        }
    }
}
