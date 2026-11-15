using System;
using System.Collections.Generic;
using MarsRomantik.Core.Hex;
using MarsRomantik.Core.Tiles;

namespace MarsRomantik.Core.Play
{
    /// <summary>Ele gelecek karoları sırayla veren kaynak.</summary>
    public interface ITileSource
    {
        /// <summary>Kaynakta kalan karo sayısı; sınırsız kaynakta <see cref="TileSources.Unlimited"/>.</summary>
        int Remaining { get; }

        /// <summary>Sıradaki karoyu (döndürülmemiş haliyle) çeker; kaynak bittiyse false döner.</summary>
        bool TryDraw(out Tile tile);

        /// <summary>Ödül olarak destenin sonuna karo ekler (kusursuz +1, görev +5). Sınırsız kaynakta etkisizdir.</summary>
        void AddTiles(int count);
    }

    /// <summary>Karo kaynaklarının ortak değerleri.</summary>
    public static class TileSources
    {
        /// <summary>Sınırsız kaynağın <see cref="ITileSource.Remaining"/> değeri.</summary>
        public const int Unlimited = int.MaxValue;
    }

    /// <summary>
    /// Tohumlu deste (Backlog M1-1). Başlangıçta yapılandırmadaki sayıda karo, GDD bölüm 9'daki kurala göre
    /// üretilir; aynı tohum ve yapılandırma aynı diziyi verir. Her çekiş desteyi 1 azaltır. Deste bitince
    /// <see cref="TryDraw"/> false döner. Ödül karoları (+1, +5), alta gönderme ve geri alma sonraki
    /// parçalarda gelir (Parça 9–11).
    /// </summary>
    public sealed class TileDeck : ITileSource
    {
        private readonly List<Tile> _tiles;
        private readonly SeededRandom _random;
        private int _next;

        public TileDeck(int seed, GameConfig config)
        {
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }
            Seed = seed;
            Config = config;
            // Destenin kendi üreteci; dışarı açılmaz. Görevler gibi başka sistemler ayrı bir akış kullanmalı,
            // yoksa deste dizisi kayar. Ödül karoları (Parça 9) ve geri alma (Parça 10) bu üreteçten devam eder.
            _random = new SeededRandom(seed);
            _tiles = new List<Tile>(config.StartingDeckSize);
            for (int i = 0; i < config.StartingDeckSize; i++)
            {
                _tiles.Add(TileGenerator.Generate(_random, config));
            }
        }

        /// <summary>Destenin tohumu.</summary>
        public int Seed { get; }

        public GameConfig Config { get; }


        public int Remaining => _tiles.Count - _next;

        /// <summary>Çekilmeden sıradaki karoya bakar (arayüzdeki "sıradaki iki karo" Parça 10'da).</summary>
        public Tile Peek(int offset)
        {
            if (offset < 0 || offset >= Remaining)
            {
                throw new ArgumentOutOfRangeException(nameof(offset), offset, "Destede o kadar karo yok.");
            }
            return _tiles[_next + offset];
        }

        /// <summary>
        /// Destenin sonuna, aynı üreteçten devam ederek yeni karolar üretir (GDD 9: deste yalnızca kusursuz
        /// yerleştirme ve görevlerle büyür).
        /// </summary>
        public void AddTiles(int count)
        {
            if (count < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count), count, "Eklenecek karo sayısı negatif olamaz.");
            }
            for (int i = 0; i < count; i++)
            {
                _tiles.Add(TileGenerator.Generate(_random, Config));
            }
        }

        public bool TryDraw(out Tile tile)
        {
            if (_next >= _tiles.Count)
            {
                tile = default;
                return false;
            }
            tile = _tiles[_next];
            _next++;
            return true;
        }
    }

    /// <summary>
    /// M0'ın geçici, tohumlu, sınırsız rastgele karo kaynağı. Hat kenarı üretmez. Oyun artık
    /// <see cref="TileDeck"/> kullanır; bu kaynak testler ve deneme için kalır.
    /// </summary>
    public sealed class RandomTileSource : ITileSource
    {
        private static readonly EdgeType[] Elements =
        {
            EdgeType.Circle, EdgeType.Triangle, EdgeType.Square, EdgeType.Cross, EdgeType.Bolt,
        };

        private readonly SeededRandom _random;

        public RandomTileSource(int seed)
        {
            _random = new SeededRandom(seed);
        }

        public int Remaining => TileSources.Unlimited;

        /// <summary>Sınırsız kaynak: ödül karosu bir şey değiştirmez.</summary>
        public void AddTiles(int count)
        {
            if (count < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count), count, "Eklenecek karo sayısı negatif olamaz.");
            }
        }

        public bool TryDraw(out Tile tile)
        {
            var edges = new EdgeType[HexDirections.Count]; // hepsi Nötr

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
                    if (edges[index] == EdgeType.Neutral)
                    {
                        edges[index] = type;
                    }
                }
            }

            tile = Tile.FromEdges(edges);
            return true;
        }
    }

    /// <summary>Verilen karoları sırayla, bitince baştan veren sınırsız kaynak (test ve deneme için).</summary>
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

        public int Remaining => TileSources.Unlimited;

        /// <summary>Sınırsız kaynak: ödül karosu bir şey değiştirmez.</summary>
        public void AddTiles(int count)
        {
            if (count < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count), count, "Eklenecek karo sayısı negatif olamaz.");
            }
        }

        public bool TryDraw(out Tile tile)
        {
            tile = _tiles[_next];
            _next = (_next + 1) % _tiles.Length;
            return true;
        }
    }
}
