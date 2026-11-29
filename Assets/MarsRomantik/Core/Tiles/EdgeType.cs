using System;

namespace MarsRomantik.Core.Tiles
{
    /// <summary>
    /// Bir karo kenarının tipi (GDD bölüm 4). Yedi tip vardır; adları kenarın üstündeki sembolden gelir.
    /// Nötr 0'dır; böylece varsayılan (default) karo beş kenarı nötr olan geçerli bir karodur.
    /// Sayısal değerler kalıcıdır (PackedKey ve tohumlar bunlara bağlı); sıra değiştirilmez.
    /// </summary>
    public enum EdgeType : byte
    {
        /// <summary>Nötr kenar; sembolü ve işlevi yok (Dorfromantik'te çayır).</summary>
        Neutral = 0,

        /// <summary>Daire (●): dört ihtiyaçtan biri.</summary>
        Circle = 1,

        /// <summary>Üçgen (▲): dört ihtiyaçtan biri.</summary>
        Triangle = 2,

        /// <summary>Kare (■): dört ihtiyaçtan biri.</summary>
        Square = 3,

        /// <summary>Artı (✚): dört ihtiyaçtan biri.</summary>
        Cross = 4,

        /// <summary>Şimşek: çarpan; ihtiyaç değildir.</summary>
        Bolt = 5,

        /// <summary>Hat: üretmez, ray gibi kısıtlıdır (Dorfromantik'te ray).</summary>
        Track = 6,

        /// <summary>
        /// Şanslı beşgen (Ege, 2026-11-29: "kesiştiği her beşgene uyumlu sayılsın"): değdiği her kenarla uyar (Hat dahil).
        /// Destede ağırlıkla seçilmez; deste her <see cref="Play.GameConfig.LuckyEvery"/> karoda bir şanslı karo koyar
        /// (beş kenarı da şanslı). Element değildir: renk alanına katılmaz, görev taşımaz.
        /// </summary>
        Lucky = 7,
    }

    /// <summary>Kenar tiplerinin sınıfları (GDD bölüm 4 tablosu).</summary>
    public static class EdgeTypes
    {
        /// <summary>Destede ağırlıkla seçilen kenar tipi sayısı (Nötr–Hat; ağırlık dizilerinin boyu). Şanslı bunun dışındadır.</summary>
        public const int Count = 7;

        /// <summary>Tanımlı bir kenar tipi mi (şanslı dahil).</summary>
        public static bool IsDefined(EdgeType type)
        {
            return (byte)type < Count || type == EdgeType.Lucky;
        }

        /// <summary>İki kenar uyar mı: aynı tip ya da biri şanslı.</summary>
        public static bool Fits(EdgeType a, EdgeType b)
        {
            return a == b || a == EdgeType.Lucky || b == EdgeType.Lucky;
        }

        /// <summary>Beş kenarı da şanslı olan karo (şanslı beşgen).</summary>
        public static Tile LuckyTile => Tile.Uniform(EdgeType.Lucky);

        /// <summary>Beş elementten biri mi (dört ihtiyaç ve Şimşek).</summary>
        public static bool IsElement(EdgeType type)
        {
            Validate(type);
            return type >= EdgeType.Circle && type <= EdgeType.Bolt;
        }

        /// <summary>Dört ihtiyaçtan biri mi (Daire, Üçgen, Kare, Artı).</summary>
        public static bool IsNeed(EdgeType type)
        {
            Validate(type);
            return type >= EdgeType.Circle && type <= EdgeType.Cross;
        }

        /// <summary>Tanımsız bir değer gelirse ArgumentOutOfRangeException fırlatır.</summary>
        public static void Validate(EdgeType type)
        {
            if (!IsDefined(type))
            {
                throw new ArgumentOutOfRangeException(nameof(type), type, "Geçersiz kenar tipi.");
            }
        }
    }
}
