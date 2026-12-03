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
        /// Bukalemun karonun henüz renk almamış kenarı (Ege, 2026-12-03: "konduğu yere kusursuz uyan bir karo ... boş
        /// kenarlarına konan karolara da sonradan adapte olmalı"). Her kenarla uyar; karşısına karo gelince onun tipini alır
        /// (<see cref="Map.CellMap.IsAdaptive"/>). Ağırlıkla seçilmez; deste arada beş kenarı da böyle bir karo koyar.
        /// </summary>
        Adaptive = 7,
    }

    /// <summary>Kenar tiplerinin sınıfları (GDD bölüm 4 tablosu).</summary>
    public static class EdgeTypes
    {
        /// <summary>Destede ağırlıkla seçilen kenar tipi sayısı (Nötr–Hat); <see cref="EdgeType.Adaptive"/> dışındadır.</summary>
        public const int Count = 7;

        /// <summary>Tanımlı bir kenar tipi mi (bukalemun dahil).</summary>
        public static bool IsDefined(EdgeType type)
        {
            return type <= EdgeType.Adaptive;
        }

        /// <summary>Bukalemun karo: beş kenarı da renk bekler.</summary>
        public static Tile AdaptiveTile => Tile.Uniform(EdgeType.Adaptive);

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
