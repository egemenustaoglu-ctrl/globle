using MarsRomantik.Core.Hex;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Tiles;

namespace MarsRomantik.Core.Play
{
    /// <summary>
    /// Skor (GDD bölüm 7–8): her element kenarı 1 üretir; bir ihtiyacın değeri o tipteki kenarların üretimleri toplamıdır;
    /// skor dört ihtiyacın en düşüğüdür. Gruplar Parça 12'den beri <c>HexMap.Groups</c> içinde hesaplanır; Şimşek'in ×2'si
    /// ve grupların skora etkisi Parça 14'te gelir. Gruplar üretimi değiştirmediği için (her kenar 1) bu hesap çarpan
    /// dışında GDD ile aynıdır.
    /// </summary>
    public static class ScoreRules
    {
        /// <summary>Dört ihtiyaç, sırasıyla Daire, Üçgen, Kare, Artı.</summary>
        public static readonly System.Collections.Generic.IReadOnlyList<EdgeType> Needs =
            new[] { EdgeType.Circle, EdgeType.Triangle, EdgeType.Square, EdgeType.Cross };

        /// <summary>Her ihtiyacın değeri (haritadaki o tipteki kenar sayısı), <see cref="Needs"/> sırasıyla.</summary>
        public static int[] NeedValues(HexMap map)
        {
            var values = new int[Needs.Count];
            foreach (HexCoord cell in map.OccupiedCells)
            {
                map.TryGetTile(cell, out Tile tile);
                for (int i = 0; i < Needs.Count; i++)
                {
                    values[i] += tile.CountOf(Needs[i]);
                }
            }
            return values;
        }

        /// <summary>Skor: dört ihtiyacın en düşüğü.</summary>
        public static int Score(HexMap map)
        {
            int[] values = NeedValues(map);
            int min = values[0];
            for (int i = 1; i < values.Length; i++)
            {
                if (values[i] < min)
                {
                    min = values[i];
                }
            }
            return min;
        }
    }
}
