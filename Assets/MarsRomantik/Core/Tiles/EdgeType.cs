using System;

namespace MarsRomantik.Core.Tiles
{
    /// <summary>
    /// Bir karo kenarının tipi (GDD bölüm 4). Yedi tip vardır; adları kenarın üstündeki sembolden gelir.
    /// Nötr 0'dır; böylece varsayılan (default) karo altı kenarı nötr olan geçerli bir karodur.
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
    }

    /// <summary>Kenar tiplerinin sınıfları (GDD bölüm 4 tablosu).</summary>
    public static class EdgeTypes
    {
        /// <summary>Kenar tipi sayısı.</summary>
        public const int Count = 7;

        /// <summary>Tanımlı bir kenar tipi mi.</summary>
        public static bool IsDefined(EdgeType type)
        {
            return (byte)type < Count;
        }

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
