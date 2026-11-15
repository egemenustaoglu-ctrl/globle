using System;

namespace MarsRomantik.Core.Play
{
    /// <summary>
    /// Tohumlu, deterministik sayı üreteci (xorshift32). Çalışma ortamından bağımsızdır: aynı tohum her
    /// platformda aynı diziyi verir. System.Random bu güvenceyi vermediği için kullanılmaz.
    /// Durumu okunup geri yüklenebilir (<see cref="State"/>, <see cref="FromState"/>); geri alma ve kayıt için.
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

        private SeededRandom()
        {
        }

        /// <summary>Üretecin şimdiki durumu; <see cref="FromState"/> ile aynı noktadan devam edilir.</summary>
        public uint State => _state;

        /// <summary>Kaydedilmiş bir durumdan üreteç kurar. Durum 0 olamaz (xorshift orada kilitlenir).</summary>
        public static SeededRandom FromState(uint state)
        {
            if (state == 0u)
            {
                throw new ArgumentOutOfRangeException(nameof(state), state, "Üreteç durumu 0 olamaz.");
            }
            return new SeededRandom { _state = state };
        }

        /// <summary>Üreteci kaydedilmiş bir duruma geri sarar (geri alma). Durum 0 olamaz.</summary>
        public void Restore(uint state)
        {
            if (state == 0u)
            {
                throw new ArgumentOutOfRangeException(nameof(state), state, "Üreteç durumu 0 olamaz.");
            }
            _state = state;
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

        /// <summary>
        /// [0, maxExclusive) aralığında tam sayı. maxExclusive pozitif olmalı. Değerin üst bitlerinden alınır
        /// (çarpıp kaydırma); xorshift'in zayıf alt bitlerine dayanan mod işlemi kullanılmaz.
        /// </summary>
        public int NextInt(int maxExclusive)
        {
            if (maxExclusive <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxExclusive), maxExclusive, "Üst sınır pozitif olmalı.");
            }
            return (int)(((ulong)NextUInt() * (ulong)maxExclusive) >> 32);
        }
    }
}
