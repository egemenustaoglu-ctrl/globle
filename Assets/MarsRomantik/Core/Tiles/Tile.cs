using System;
using System.Collections.Generic;
using System.Text;
using MarsRomantik.Core.Grid;

namespace MarsRomantik.Core.Tiles
{
    /// <summary>
    /// Beş bağımsız kenarı olan karo (GDD bölüm 4; Kahire beşgeni, 2026-11-19). Karonun kendine ait bir tipi yoktur;
    /// karoyu beş kenarının dizilişi tanımlar. Her diziliş modelde geçerlidir.
    /// <para>
    /// Değer tipidir ve değişmez: döndürme yeni bir karo döndürür, asıl karo değişmez.
    /// default(Tile) beş kenarı Nötr olan karodur.
    /// </para>
    /// <para>
    /// <b>Tile bir kimlik değildir.</b> Aynı dizilişteki iki karo eşittir. Görev iliştirme,
    /// "kusursuzluk ödülü bir kez" ve geri alma gibi durumlar karoya değil, haritadaki koordinata
    /// (CellCoord) ya da destedeki sıraya bağlanır. Tile'ı Dictionary/HashSet anahtarı yapmayın.
    /// </para>
    /// <para>
    /// <b>default(Tile) boş hücre demek değildir.</b> Haritada boşluk yalnızca TryGetValue ile sorulur;
    /// başlangıç karosu kenarlarından değil, başlangıç hücresinden tanınır.
    /// </para>
    /// </summary>
    public readonly struct Tile : IEquatable<Tile>
    {
        private readonly EdgeType _e0;
        private readonly EdgeType _e1;
        private readonly EdgeType _e2;
        private readonly EdgeType _e3;
        private readonly EdgeType _e4;

        /// <summary>Kenarları indeks sırasıyla (0 taban, 1 sol alt, 2 sol üst, 3 sağ üst, 4 sağ alt) alır.</summary>
        public Tile(EdgeType e0, EdgeType e1, EdgeType e2, EdgeType e3, EdgeType e4)
        {
            EdgeTypes.Validate(e0);
            EdgeTypes.Validate(e1);
            EdgeTypes.Validate(e2);
            EdgeTypes.Validate(e3);
            EdgeTypes.Validate(e4);
            _e0 = e0;
            _e1 = e1;
            _e2 = e2;
            _e3 = e3;
            _e4 = e4;
        }

        /// <summary>Beş kenarlık bir listeden karo kurar (indeks sırasıyla).</summary>
        public static Tile FromEdges(IReadOnlyList<EdgeType> edges)
        {
            if (edges == null)
            {
                throw new ArgumentNullException(nameof(edges));
            }
            if (edges.Count != CellEdges.Count)
            {
                throw new ArgumentException($"Karo tam {CellEdges.Count} kenar ister; gelen: {edges.Count}.", nameof(edges));
            }
            return new Tile(edges[0], edges[1], edges[2], edges[3], edges[4]);
        }

        /// <summary>Beş kenarı da aynı tipte olan karo.</summary>
        public static Tile Uniform(EdgeType type)
        {
            return new Tile(type, type, type, type, type);
        }

        /// <summary>Verilen kenarın tipi.</summary>
        public EdgeType this[CellEdge direction]
        {
            get
            {
                int index = (int)direction;
                if (index < 0 || index >= CellEdges.Count)
                {
                    throw new ArgumentOutOfRangeException(nameof(direction), direction, "Geçersiz yön.");
                }
                return GetEdge(index);
            }
        }

        /// <summary>
        /// Kenarları 3'er bitlik alanlara paketleyen deterministik, çakışmasız anahtar (15 bit).
        /// Kenar i, (3·i). bitten başlar. Süreçten sürece değişmez; kayıt, tohum ve sıralama için güvenlidir.
        /// </summary>
        public int PackedKey =>
            (int)_e0 | ((int)_e1 << 3) | ((int)_e2 << 6) | ((int)_e3 << 9) | ((int)_e4 << 12);

        /// <summary>Konmamış bukalemun karo mu (beş kenarı da <see cref="EdgeType.Adaptive"/>).</summary>
        public bool IsAdaptive => PackedKey == (1 << 15) - 1;

        /// <summary>PackedKey'den karoyu geri kurar; geçersiz anahtarda ArgumentOutOfRangeException fırlatır.</summary>
        public static Tile FromPackedKey(int key)
        {
            if (key < 0 || key >= 1 << 15)
            {
                throw new ArgumentOutOfRangeException(nameof(key), key, "Paketlenmiş anahtar 15 bit olmalı.");
            }
            return new Tile(
                (EdgeType)(key & 7),
                (EdgeType)((key >> 3) & 7),
                (EdgeType)((key >> 6) & 7),
                (EdgeType)((key >> 9) & 7),
                (EdgeType)((key >> 12) & 7));
        }

        /// <summary>İndeksteki (0–4) kenarın tipi.</summary>
        public EdgeType GetEdge(int index)
        {
            switch (index)
            {
                case 0: return _e0;
                case 1: return _e1;
                case 2: return _e2;
                case 3: return _e3;
                case 4: return _e4;
                default:
                    throw new ArgumentOutOfRangeException(nameof(index), index, "Kenar indeksi 0 ile 4 arasında olmalı.");
            }
        }

        /// <summary>Kenarları indeks sırasıyla yeni bir dizide döndürür.</summary>
        public EdgeType[] ToArray()
        {
            return new[] { _e0, _e1, _e2, _e3, _e4 };
        }

        /// <summary>Verilen tipten kaç kenar var.</summary>
        public int CountOf(EdgeType type)
        {
            EdgeTypes.Validate(type);
            int count = 0;
            for (int i = 0; i < CellEdges.Count; i++)
            {
                if (GetEdge(i) == type)
                {
                    count++;
                }
            }
            return count;
        }

        /// <summary>
        /// Saat yönünde <paramref name="steps"/> adım döndürülmüş yeni karo: içerik beşgenin çevresinde kayar (beşgenin
        /// dönme simetrisi yoktur, şekil hücreninkidir). i indeksindeki kenar (i + adım) % 5'e taşınır. Negatif adım ters yöndür.
        /// </summary>
        public Tile RotatedClockwise(int steps = 1)
        {
            const int n = CellEdges.Count;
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
                GetEdge((4 - shift + n) % n));
        }

        public bool Equals(Tile other)
        {
            return _e0 == other._e0 && _e1 == other._e1 && _e2 == other._e2
                && _e3 == other._e3 && _e4 == other._e4;
        }

        public override bool Equals(object obj) => obj is Tile other && Equals(other);

        public override int GetHashCode() => PackedKey;

        public static bool operator ==(Tile a, Tile b) => a.Equals(b);
        public static bool operator !=(Tile a, Tile b) => !a.Equals(b);

        public override string ToString()
        {
            var sb = new StringBuilder("[");
            for (int i = 0; i < CellEdges.Count; i++)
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
