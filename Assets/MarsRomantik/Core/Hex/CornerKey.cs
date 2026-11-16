using System;

namespace MarsRomantik.Core.Hex
{
    /// <summary>
    /// Izgaradaki bir köşenin kanonik kimliği. Sivri uçlu ızgarada her köşe tam bir hücrenin üst (+Z) ya da alt (−Z)
    /// köşesidir; köşeyi paylaşan üç hücre hangisi sorarsa sorsun aynı anahtar çıkar.
    /// </summary>
    public readonly struct CornerKey : IEquatable<CornerKey>
    {
        public CornerKey(HexCoord owner, bool top)
        {
            Owner = owner;
            Top = top;
        }

        /// <summary>Köşenin üst ya da alt köşesi olduğu hücre.</summary>
        public HexCoord Owner { get; }

        /// <summary>Sahibin üst köşesi mi (değilse alt köşesi).</summary>
        public bool Top { get; }

        public bool Equals(CornerKey other) => Owner == other.Owner && Top == other.Top;
        public override bool Equals(object obj) => obj is CornerKey other && Equals(other);
        public override int GetHashCode() => Owner.GetHashCode() * 2 + (Top ? 1 : 0);
        public static bool operator ==(CornerKey a, CornerKey b) => a.Equals(b);
        public static bool operator !=(CornerKey a, CornerKey b) => !a.Equals(b);
        public override string ToString() => Owner + (Top ? " üst" : " alt");
    }
}
