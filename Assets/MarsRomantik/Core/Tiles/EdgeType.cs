using System;

namespace MarsRomantik.Core.Tiles
{
    /// <summary>
    /// Bir karo kenarının tipi (GDD bölüm 4). Yedi tip vardır. Regolit 0'dır; böylece varsayılan
    /// (default) karo altı kenarı Regolit olan geçerli bir karodur.
    /// </summary>
    public enum EdgeType : byte
    {
        /// <summary>Nötr kenar; işlevi yok (Dorfromantik'te çayır).</summary>
        Regolith = 0,

        /// <summary>Barınma: nüfus ihtiyacı.</summary>
        Habitat = 1,

        /// <summary>Gıda: nüfus ihtiyacı.</summary>
        Food = 2,

        /// <summary>Oksijen: nüfus ihtiyacı.</summary>
        Oxygen = 3,

        /// <summary>Su: nüfus ihtiyacı.</summary>
        Water = 4,

        /// <summary>Elektrik: çarpan; nüfus ihtiyacı değildir.</summary>
        Electricity = 5,

        /// <summary>Yürüyen bant: hat; üretmez (Dorfromantik'te ray).</summary>
        Conveyor = 6,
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

        /// <summary>Beş elementten biri mi (Barınma, Gıda, Oksijen, Su, Elektrik).</summary>
        public static bool IsElement(EdgeType type)
        {
            Validate(type);
            return type >= EdgeType.Habitat && type <= EdgeType.Electricity;
        }

        /// <summary>Dört nüfus ihtiyacından biri mi (Barınma, Gıda, Oksijen, Su).</summary>
        public static bool IsNeed(EdgeType type)
        {
            Validate(type);
            return type >= EdgeType.Habitat && type <= EdgeType.Water;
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
