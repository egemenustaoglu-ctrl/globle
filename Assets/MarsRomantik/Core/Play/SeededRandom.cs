using System;

namespace MarsRomantik.Core.Play
{
    /// <summary>
    /// Tohumlu, deterministik sayı üreteci (xorshift32). Çalışma ortamından bağımsızdır: aynı tohum
    /// her platformda aynı diziyi verir. System.Random bu güvenceyi vermediği için kullanılmaz.
    /// </summary>
    public sealed class SeededRandom
    {
        private const uint ZeroSeedReplacement = 0x9E3779B9u;

        private uint _state;

        public SeededRandom(int seed)
        {
            _state = unchecked((uint)seed);
            if (_state == 0u)
            {
                _state = ZeroSeedReplacement; // xorshift 0 durumundan çıkamaz
            }
            // İlk birkaç değer küçük tohumlarda birbirine benzer; atlanır.
            for (int i = 0; i < 8; i++)
            {
                NextUInt();
            }
        }

        /// <summary>Sıradaki 32 bitlik değer.</summary>
        public uint NextUInt()
        {
            uint x = _state;
            x ^= x << 13;
            x ^= x >> 17;
            x ^= x << 5;
            _state = x;
            return x;
        }

        /// <summary>[0, maxExclusive) aralığında tam sayı. maxExclusive pozitif olmalı.</summary>
        public int NextInt(int maxExclusive)
        {
            if (maxExclusive <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxExclusive), maxExclusive, "Üst sınır pozitif olmalı.");
            }
            return (int)(NextUInt() % (uint)maxExclusive);
        }
    }
}
