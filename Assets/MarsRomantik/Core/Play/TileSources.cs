using System;
using MarsRomantik.Core.Hex;
using MarsRomantik.Core.Tiles;

namespace MarsRomantik.Core.Play
{
    /// <summary>Ele gelecek karoları sırayla veren kaynak.</summary>
    public interface ITileSource
    {
        /// <summary>Sıradaki karo (döndürülmemiş haliyle).</summary>
        Tile Next();
    }

    /// <summary>
    /// M0 için geçici, tohumlu rastgele karo kaynağı (Backlog M0-5: "yeni karo ele gelir, M0'da
    /// rastgele"). Gerçek deste Parça 7'de gelir. Bant kenarı üretmez: bant kısıtı Parça 8'de
    /// eklenene kadar haritaya geçersiz bant yerleşimi girmesin diye.
    /// </summary>
    public sealed class RandomTileSource : ITileSource
    {
        private static readonly EdgeType[] Elements =
        {
            EdgeType.Habitat, EdgeType.Food, EdgeType.Oxygen, EdgeType.Water, EdgeType.Electricity,
        };

        private readonly SeededRandom _random;

        public RandomTileSource(int seed)
        {
            _random = new SeededRandom(seed);
        }

        public Tile Next()
        {
            var edges = new EdgeType[HexDirections.Count]; // hepsi Regolit

            int roll = _random.NextInt(100);
            int typeCount = roll < 10 ? 0 : roll < 60 ? 1 : roll < 90 ? 2 : 3;
            int maxArc = typeCount == 1 ? HexDirections.Count : 3;

            for (int t = 0; t < typeCount; t++)
            {
                EdgeType type = Elements[_random.NextInt(Elements.Length)];
                int start = _random.NextInt(HexDirections.Count);
                int length = 1 + _random.NextInt(maxArc);
                for (int k = 0; k < length; k++)
                {
                    int index = (start + k) % HexDirections.Count;
                    if (edges[index] == EdgeType.Regolith)
                    {
                        edges[index] = type;
                    }
                }
            }

            return Tile.FromEdges(edges);
        }
    }

    /// <summary>Verilen karoları sırayla, bitince baştan veren kaynak (test ve deneme için).</summary>
    public sealed class FixedTileSource : ITileSource
    {
        private readonly Tile[] _tiles;
        private int _next;

        public FixedTileSource(params Tile[] tiles)
        {
            if (tiles == null)
            {
                throw new ArgumentNullException(nameof(tiles));
            }
            if (tiles.Length == 0)
            {
                throw new ArgumentException("En az bir karo gerekir.", nameof(tiles));
            }
            _tiles = (Tile[])tiles.Clone();
        }

        public Tile Next()
        {
            Tile tile = _tiles[_next];
            _next = (_next + 1) % _tiles.Length;
            return tile;
        }
    }
}
