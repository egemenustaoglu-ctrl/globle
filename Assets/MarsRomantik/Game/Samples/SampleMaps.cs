using System;
using MarsRomantik.Core.Hex;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Tiles;

namespace MarsRomantik.Game.Samples
{
    /// <summary>
    /// Görünümü denemek için elle yazılmış örnek haritalar. Oyun verisi değildir; deste gelince
    /// (Parça 7) yalnızca deneme amaçlı kalır. Karolar haritaya kendi kuralıyla (TryPlace) konur.
    /// </summary>
    public static class SampleMaps
    {
        private const EdgeType R = EdgeType.Neutral;
        private const EdgeType H = EdgeType.Circle;
        private const EdgeType F = EdgeType.Triangle;
        private const EdgeType O = EdgeType.Square;
        private const EdgeType W = EdgeType.Cross;
        private const EdgeType E = EdgeType.Bolt;
        private const EdgeType C = EdgeType.Track;

        /// <summary>Başlangıç karosu dahil vitrin haritasındaki karo sayısı.</summary>
        public const int ShowcaseTileCount = 19;

        /// <summary>
        /// Başlangıç karosunun çevresindeki iki halka: her tipten tek tipli karolar, altısı farklı bir
        /// karo, karışık karolar ve düz, kavisli, çatallı hat karoları. Hat kenarları yalnızca
        /// hat kenarına ya da boş hücreye bakar.
        /// </summary>
        public static HexMap CreateShowcase()
        {
            var map = new HexMap();

            // Birinci halka.
            Place(map, 1, 0, Tile.Uniform(H));
            Place(map, 0, 1, Tile.Uniform(F));
            Place(map, -1, 1, Tile.Uniform(O));
            Place(map, -1, 0, Tile.Uniform(W));
            Place(map, 0, -1, Tile.Uniform(E));
            Place(map, 1, -1, new Tile(H, F, O, W, E, C)); // altısı farklı; hat kuzeydoğuya çıkar

            // İkinci halka.
            Place(map, 2, -2, new Tile(R, R, C, R, R, C)); // düz hat
            Place(map, 2, -1, new Tile(H, H, H, R, R, R)); // bitişik üçlü
            Place(map, 2, 0, new Tile(C, C, F, F, F, C));  // çatallı hat
            Place(map, 1, 1, new Tile(W, W, O, O, R, R));
            Place(map, 0, 2, Tile.Uniform(R));
            Place(map, -1, 2, new Tile(E, E, R, R, W, W));
            Place(map, -2, 2, new Tile(H, C, H, C, H, H)); // kavisli hat
            Place(map, -2, 1, new Tile(O, O, O, O, R, R));
            Place(map, -2, 0, new Tile(W, R, R, R, R, W));
            Place(map, -1, -1, new Tile(E, H, H, E, R, R));
            Place(map, 0, -2, new Tile(F, R, F, R, F, R)); // aralıklı üçlü
            Place(map, 1, -2, new Tile(O, F, F, O, O, O));

            return map;
        }

        private static void Place(HexMap map, int q, int r, Tile tile)
        {
            var cell = new HexCoord(q, r);
            PlacementResult result = map.TryPlace(cell, tile);
            if (result != PlacementResult.Ok)
            {
                throw new InvalidOperationException("Örnek harita kurulamadı: " + cell + " hücresi " + result + " döndürdü.");
            }
        }
    }
}
