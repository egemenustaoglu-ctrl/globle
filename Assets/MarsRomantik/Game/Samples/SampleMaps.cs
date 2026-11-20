using System;
using System.Collections.Generic;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Tiles;

namespace MarsRomantik.Game.Samples
{
    /// <summary>
    /// Görünümü denemek için elle yazılmış örnek haritalar. Oyun verisi değildir; karolar haritaya kendi kuralıyla
    /// (TryPlace) konur.
    /// </summary>
    public static class SampleMaps
    {
        private const EdgeType R = EdgeType.Neutral;
        private const EdgeType H = EdgeType.Circle;
        private const EdgeType F = EdgeType.Triangle;
        private const EdgeType O = EdgeType.Square;
        private const EdgeType W = EdgeType.Cross;
        private const EdgeType C = EdgeType.Track;

        /// <summary>Başlangıç karosu dahil vitrin haritasındaki karo sayısı.</summary>
        public const int ShowcaseTileCount = 19;

        // Vitrin karoları, başlangıç karosundan genişleyen sırayla: her tipten tek tipli karolar, beşi farklı bir karo,
        // karışık karolar ve hatlı karolar.
        private static readonly Tile[] ShowcaseTiles =
        {
            Tile.Uniform(H),
            Tile.Uniform(F),
            Tile.Uniform(O),
            Tile.Uniform(W),
            Tile.Uniform(R), // enerji kalktı (2026-11-20): Şimşek yerine boş karo
            new Tile(H, F, O, W, R),
            new Tile(R, C, R, R, C),
            new Tile(H, H, H, R, R),
            new Tile(C, F, F, F, C),
            new Tile(W, W, O, O, R),
            Tile.Uniform(R),
            new Tile(F, F, R, W, W),
            new Tile(H, C, H, H, C),
            new Tile(O, O, O, R, R),
            new Tile(W, R, R, R, W),
            new Tile(O, H, H, O, R),
            new Tile(F, R, F, R, F),
            new Tile(O, F, F, O, O),
        };

        /// <summary>
        /// Başlangıç karosunun çevresinde 18 karo. Hücreler genişleyen (en yakın önce) sırayla doldurulur; hat kenarı hat
        /// olmayan bir kenara bakacaksa karo döndürülür, hiçbir dönüş uymazsa hatları komşulara uydurulmuş biçimi konur.
        /// </summary>
        public static CellMap CreateShowcase()
        {
            var map = new CellMap();
            var layout = new CellLayout(map.Planet, 1.0);
            int next = 0;
            while (next < ShowcaseTiles.Length)
            {
                var frontier = new List<CellCoord>(map.GetFrontierSorted());
                frontier.Sort((a, b) => Distance(layout, map.StartCell, a).CompareTo(Distance(layout, map.StartCell, b)));
                Place(map, frontier[0], ShowcaseTiles[next]);
                next++;
            }
            return map;
        }

        // Başlangıç hücresine yüzeydeki (yön) yakınlık; eşitlikte indeks sırası kararlıdır.
        private static double Distance(CellLayout layout, CellCoord start, CellCoord cell)
        {
            return Math.Round(1.0 - Vec3.Dot(layout.Normal(start), layout.Normal(cell)), 6) + cell.Index * 1e-9;
        }

        private static void Place(CellMap map, CellCoord cell, Tile tile)
        {
            for (int turn = 0; turn < CellEdges.Count; turn++)
            {
                if (map.TryPlace(cell, tile.RotatedClockwise(turn)) == PlacementResult.Ok)
                {
                    return;
                }
            }
            // Hiçbir dönüş uymadı: hat yalnızca komşunun hattına bakan kenarlarda kalır, diğer hat kenarları Nötr olur.
            var plain = new EdgeType[CellEdges.Count];
            for (int i = 0; i < plain.Length; i++)
            {
                var edge = (CellEdge)i;
                bool neighborTrack = map.TryGetTile(cell.Neighbor(edge), out Tile neighbor)
                    && neighbor[CellEdges.Opposite(edge)] == C;
                plain[i] = neighborTrack ? C : tile.GetEdge(i) == C ? R : tile.GetEdge(i);
            }
            PlacementResult result = map.TryPlace(cell, Tile.FromEdges(plain));
            if (result != PlacementResult.Ok)
            {
                throw new InvalidOperationException("Örnek harita kurulamadı: " + cell + " hücresi " + result + " döndürdü.");
            }
        }
    }
}
