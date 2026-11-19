using System;

namespace MarsRomantik.Core.Grid
{
    /// <summary>
    /// Izgaradaki bir köşenin kanonik kimliği: köşeyi paylaşan (3 ya da 4) hücrenin köşeleri arasında
    /// <see cref="CellCoord.CompareTo"/> sırasıyla en küçük (hücre, köşe indeksi) çifti. Köşeyi paylaşan hücrelerden hangisi
    /// sorarsa sorsun aynı anahtar çıkar (<see cref="Of"/>).
    /// </summary>
    public readonly struct CornerKey : IEquatable<CornerKey>
    {
        public CornerKey(CellCoord owner, int corner)
        {
            if (corner < 0 || corner >= CellEdges.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(corner), corner, "Köşe indeksi 0 ile 4 arasında olmalı.");
            }
            Owner = owner;
            Corner = corner;
        }

        /// <summary>Köşenin kanonik sahibi.</summary>
        public CellCoord Owner { get; }

        /// <summary>Sahibin köşe indeksi (köşe i, kenar i'nin başı).</summary>
        public int Corner { get; }

        /// <summary>
        /// Hücrenin i. köşesinin kanonik anahtarı: köşenin çevresinde dolaşılır (kenar i'den komşuya geçilir; komşuda aynı
        /// köşe, karşı kenarın sonudur) ve en küçük çift seçilir.
        /// </summary>
        public static CornerKey Of(CellCoord cell, int corner)
        {
            var best = new CornerKey(cell, corner);
            CellCoord current = cell;
            int index = corner;
            for (int guard = 0; guard < 6; guard++)
            {
                var edge = (CellEdge)index; // köşe i, kenar i'nin başı: bu kenardan komşuya geç
                CellCoord next = current.Neighbor(edge);
                int back = (int)CellEdges.Opposite(edge);
                index = (back + 1) % CellEdges.Count; // komşuda aynı köşe, karşı kenarın sonu
                current = next;
                if (current == cell)
                {
                    break;
                }
                if (current.CompareTo(best.Owner) < 0)
                {
                    best = new CornerKey(current, index);
                }
            }
            return best;
        }

        public bool Equals(CornerKey other) => Owner == other.Owner && Corner == other.Corner;
        public override bool Equals(object obj) => obj is CornerKey other && Equals(other);
        public override int GetHashCode() => Owner.GetHashCode() * 5 + Corner;
        public static bool operator ==(CornerKey a, CornerKey b) => a.Equals(b);
        public static bool operator !=(CornerKey a, CornerKey b) => !a.Equals(b);
        public override string ToString() => Owner + " köşe " + Corner;
    }
}
