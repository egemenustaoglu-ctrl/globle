using System;
using MarsRomantik.Core.Tiles;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>
    /// Testlerde karoyu kısa yazmak için: kenar 0'dan 4'e (taban, sol alt, sol üst, sağ üst, sağ alt; Kahire beşgeni)
    /// birer harf. N Nötr, C Daire, T Üçgen, S Kare, X Artı, B Şimşek, H Hat.
    /// </summary>
    internal static class TileText
    {
        public static Tile Parse(string edges)
        {
            if (edges == null || edges.Length != 5)
            {
                throw new ArgumentException("Beş harf gerekir: " + edges, nameof(edges));
            }
            var types = new EdgeType[5];
            for (int i = 0; i < 5; i++)
            {
                types[i] = edges[i] switch
                {
                    'N' => EdgeType.Neutral,
                    'C' => EdgeType.Circle,
                    'T' => EdgeType.Triangle,
                    'S' => EdgeType.Square,
                    'X' => EdgeType.Cross,
                    'B' => EdgeType.Bolt,
                    'H' => EdgeType.Track,
                    _ => throw new ArgumentException("Bilinmeyen kenar harfi: " + edges[i], nameof(edges)),
                };
            }
            return Tile.FromEdges(types);
        }
    }
}
