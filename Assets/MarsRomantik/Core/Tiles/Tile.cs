using System;
using System.Collections.Generic;
using System.Text;
using MarsRomantik.Core.Hex;

namespace MarsRomantik.Core.Tiles
{
    /// <summary>
    /// Altı bağımsız kenarı olan karo (GDD bölüm 4). Karonun kendine ait bir tipi yoktur; karoyu
    /// altı kenarının dizilişi tanımlar. Her diziliş modelde geçerlidir; altı kenarı hat olan karo
    /// yalnızca üretimde engellenir (Parça 7).
    /// <para>
    /// Değer tipidir ve değişmez: döndürme yeni bir karo döndürür, asıl karo değişmez.
    /// default(Tile) altı kenarı Nötr olan karodur.
    /// </para>
    /// <para>
    /// <b>Tile bir kimlik değildir.</b> Aynı dizilişteki iki karo eşittir. Görev iliştirme,
    /// "kusursuzluk ödülü bir kez" ve geri alma gibi durumlar karoya değil, haritadaki koordinata
    /// (HexCoord) ya da destedeki sıraya bağlanır. Tile'ı Dictionary/HashSet anahtarı yapmayın.
    /// </para>
    /// <para>
    /// <b>default(Tile) boş hücre demek değildir.</b> Haritada boşluk yalnızca TryGetValue ile sorulur;
    /// başlangıç karosu kenarlarından değil, (0, 0) koordinatından tanınır.
    /// </para>
    /// </summary>
    public readonly struct Tile : IEquatable<Tile>
    {
        private readonly EdgeType _e0;
        private readonly EdgeType _e1;
        private readonly EdgeType _e2;
        private readonly EdgeType _e3;
        private readonly EdgeType _e4;
        private readonly EdgeType _e5;

        /// <summary>Kenarları indeks sırasıyla (0 Doğu … 5 Kuzeydoğu) alır.</summary>
        public Tile(EdgeType e0, EdgeType e1, EdgeType e2, EdgeType e3, EdgeType e4, EdgeType e5)
        {
            EdgeTypes.Validate(e0);
            EdgeTypes.Validate(e1);
            EdgeTypes.Validate(e2);
            EdgeTypes.Validate(e3);
            EdgeTypes.Validate(e4);
            EdgeTypes.Validate(e5);
            _e0 = e0;
            _e1 = e1;
            _e2 = e2;
            _e3 = e3;
            _e4 = e4;
            _e5 = e5;
        }

        /// <summary>Altı kenarlık bir listeden karo kurar (indeks sırasıyla).</summary>
        public static Tile FromEdges(IReadOnlyList<EdgeType> edges)
        {
            if (edges == null)
            {
                throw new ArgumentNullException(nameof(edges));
            }
            if (edges.Count != HexDirections.Count)
            {
                throw new ArgumentException($"Karo tam {HexDirections.Count} kenar ister; gelen: {edges.Count}.", nameof(edges));
            }
            return new Tile(edges[0], edges[1], edges[2], edges[3], edges[4], edges[5]);
        }

        /// <summary>Altı kenarı da aynı tipte olan karo.</summary>
        public static Tile Uniform(EdgeType type)
        {
            return new Tile(type, type, type, type, type, type);
        }

        /// <summary>Verilen kenarın tipi.</summary>
        public EdgeType this[HexDirection direction]
        {
            get
            {
                int index = (int)direction;
                if (index < 0 || index >= HexDirections.Count)
                {
                    throw new ArgumentOutOfRangeException(nameof(direction), direction, "Geçersiz yön.");
                }
                return GetEdge(index);
            }
        }

        /// <summary>
        /// Kenarları 3'er bitlik alanlara paketleyen deterministik, çakışmasız anahtar (18 bit).
        /// Kenar i, (3·i). bitten başlar. Süreçten sürece değişmez; kayıt, tohum ve sıralama için güvenlidir.
        /// </summary>
        public int PackedKey =>
            (int)_e0 | ((int)_e1 << 3) | ((int)_e2 << 6) | ((int)_e3 << 9) | ((int)_e4 << 12) | ((int)_e5 << 15);

        /// <summary>PackedKey'den karoyu geri kurar; geçersiz anahtarda ArgumentOutOfRangeException fırlatır.</summary>
        public static Tile FromPackedKey(int key)
        {
            if (key < 0 || key >= 1 << 18)
            {
                throw new ArgumentOutOfRangeException(nameof(key), key, "Paketlenmiş anahtar 18 bit olmalı.");
            }
            return new Tile(
                (EdgeType)(key & 7),
                (EdgeType)((key >> 3) & 7),
                (EdgeType)((key >> 6) & 7),
                (EdgeType)((key >> 9) & 7),
                (EdgeType)((key >> 12) & 7),
                (EdgeType)((key >> 15) & 7));
        }

        /// <summary>İndeksteki (0–5) kenarın tipi.</summary>
        public EdgeType GetEdge(int index)
        {
            switch (index)
            {
                case 0: return _e0;
                case 1: return _e1;
                case 2: return _e2;
                case 3: return _e3;
                case 4: return _e4;
                case 5: return _e5;
                default:
                    throw new ArgumentOutOfRangeException(nameof(index), index, "Kenar indeksi 0 ile 5 arasında olmalı.");
            }
        }

        /// <summary>Kenarları indeks sırasıyla yeni bir dizide döndürür.</summary>
        public EdgeType[] ToArray()
        {
            return new[] { _e0, _e1, _e2, _e3, _e4, _e5 };
        }

        /// <summary>Verilen tipten kaç kenar var.</summary>
        public int CountOf(EdgeType type)
        {
            EdgeTypes.Validate(type);
            int count = 0;
            for (int i = 0; i < HexDirections.Count; i++)
            {
                if (GetEdge(i) == type)
                {
                    count++;
                }
            }
            return count;
        }

        /// <summary>
        /// Saat yönünde <paramref name="steps"/> adım (her adım 60°) döndürülmüş yeni karo.
        /// i indeksindeki kenar (i + adım) % 6'ya taşınır. Negatif adım saat yönünün tersidir.
        /// </summary>
        public Tile RotatedClockwise(int steps = 1)
        {
            const int n = HexDirections.Count;
            int shift = ((steps % n) + n) % n;
            if (shift == 0)
            {
                return this;
            }
            // Yeni karoda j indeksindeki kenar, eski karonun (j − kaydırma) indeksindeki kenardır.
            return new Tile(
                GetEdge((0 - shift + n) % n),
                GetEdge((1 - shift + n) % n),
                GetEdge((2 - shift + n) % n),
                GetEdge((3 - shift + n) % n),
                GetEdge((4 - shift + n) % n),
                GetEdge((5 - shift + n) % n));
        }

        public bool Equals(Tile other)
        {
            return _e0 == other._e0 && _e1 == other._e1 && _e2 == other._e2
                && _e3 == other._e3 && _e4 == other._e4 && _e5 == other._e5;
        }

        public override bool Equals(object obj) => obj is Tile other && Equals(other);

        public override int GetHashCode() => PackedKey;

        public static bool operator ==(Tile a, Tile b) => a.Equals(b);
        public static bool operator !=(Tile a, Tile b) => !a.Equals(b);

        public override string ToString()
        {
            var sb = new StringBuilder("[");
            for (int i = 0; i < HexDirections.Count; i++)
            {
                if (i > 0)
                {
                    sb.Append(", ");
                }
                sb.Append(GetEdge(i));
            }
            return sb.Append(']').ToString();
        }
    }
}
