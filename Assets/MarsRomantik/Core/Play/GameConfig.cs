using System;
using MarsRomantik.Core.Tiles;

namespace MarsRomantik.Core.Play
{
    /// <summary>
    /// Oyunun ayarlanabilir sayıları (GDD bölüm 9; Proje Planı 3.3 "veri odaklı"). Sayıların hepsi başlangıç
    /// değeridir; M4 denge ayarında değişir. Unity'de <c>GameConfigAsset</c> varlığından kurulur.
    /// Oluşturulurken doğrulanır; geçersiz değerle kurulamaz. Değişmezdir.
    /// </summary>
    public sealed class GameConfig
    {
        /// <summary>Tip sayısı ağırlıklarının uzunluğu: 0, 1, 2, 3 tip ve "4 ve üzeri".</summary>
        public const int TypeCountBuckets = 5;

        /// <summary>Bir karoda hat dışında en az bir kenar kalmalı (GDD 9 kısıtı).</summary>
        public const int MaxTrackEdges = 5;

        /// <summary>Tek bir ağırlığın üst sınırı; toplamın taşmaması için.</summary>
        public const int MaxWeight = 10000;

        private readonly int[] _typeCountWeights;
        private readonly int[] _typeWeights;

        /// <param name="startingDeckSize">Başlangıç destesindeki karo sayısı.</param>
        /// <param name="typeCountWeights">0, 1, 2, 3 ve "4 ve üzeri" tip için ağırlıklar (5 değer).</param>
        /// <param name="typeWeights">Kenar tipi başına seçilme ağırlığı (EdgeType değeriyle indekslenir, 7 değer; Nötr 0 olmalı).</param>
        /// <param name="arcSplitPercent">Bir element yayının ikiye bölünme olasılığı (yüzde).</param>
        /// <param name="trackEdgesMin">Hat seçilen karoda en az hat kenarı.</param>
        /// <param name="trackEdgesMax">Hat seçilen karoda en çok hat kenarı.</param>
        /// <param name="freeSends">Oyun başına ücretsiz alta gönderme hakkı (GDD: 5).</param>
        public GameConfig(int startingDeckSize, int[] typeCountWeights, int[] typeWeights, int arcSplitPercent,
            int trackEdgesMin, int trackEdgesMax, int freeSends = DefaultFreeSends)
        {
            if (freeSends < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(freeSends), freeSends, "Alta gönderme hakkı negatif olamaz.");
            }
            if (startingDeckSize < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(startingDeckSize), startingDeckSize, "Deste en az 1 karo olmalı.");
            }
            _typeCountWeights = CheckWeights(typeCountWeights, TypeCountBuckets, nameof(typeCountWeights));
            _typeWeights = CheckWeights(typeWeights, EdgeTypes.Count, nameof(typeWeights));
            if (_typeWeights[(int)EdgeType.Neutral] != 0)
            {
                throw new ArgumentException("Nötr bir tip olarak seçilmez; ağırlığı 0 olmalı.", nameof(typeWeights));
            }
            if (arcSplitPercent < 0 || arcSplitPercent > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(arcSplitPercent), arcSplitPercent, "Olasılık 0 ile 100 arasında olmalı.");
            }
            if (trackEdgesMin < 1 || trackEdgesMax > MaxTrackEdges || trackEdgesMin > trackEdgesMax)
            {
                throw new ArgumentOutOfRangeException(trackEdgesMin < 1 ? nameof(trackEdgesMin) : nameof(trackEdgesMax),
                    $"Hat kenarı aralığı 1 ≤ en az ≤ en çok ≤ {MaxTrackEdges} olmalı (gelen: {trackEdgesMin}–{trackEdgesMax}).");
            }

            StartingDeckSize = startingDeckSize;
            ArcSplitPercent = arcSplitPercent;
            TrackEdgesMin = trackEdgesMin;
            TrackEdgesMax = trackEdgesMax;
            FreeSends = freeSends;
        }

        /// <summary>Ücretsiz alta gönderme hakkının başlangıç değeri (GDD).</summary>
        public const int DefaultFreeSends = 5;

        /// <summary>GDD bölüm 9'daki başlangıç değerleri.</summary>
        public static GameConfig Default { get; } = new GameConfig(
            startingDeckSize: 40,
            typeCountWeights: new[] { 10, 50, 27, 10, 3 },
            typeWeights: new[] { 0, 21, 21, 21, 21, 10, 6 },
            arcSplitPercent: 10,
            trackEdgesMin: 1,
            trackEdgesMax: 3);

        public int StartingDeckSize { get; }
        public int ArcSplitPercent { get; }
        public int TrackEdgesMin { get; }
        public int TrackEdgesMax { get; }

        /// <summary>Oyun başına ücretsiz alta gönderme hakkı (Backlog M1-7).</summary>
        public int FreeSends { get; }

        /// <summary>Tip sayısı kovasının ağırlığı (0, 1, 2, 3, 4 = "4 ve üzeri").</summary>
        public int TypeCountWeight(int bucket)
        {
            return _typeCountWeights[bucket];
        }

        /// <summary>Kenar tipinin seçilme ağırlığı.</summary>
        public int TypeWeight(EdgeType type)
        {
            EdgeTypes.Validate(type);
            return _typeWeights[(int)type];
        }

        private static int[] CheckWeights(int[] weights, int length, string name)
        {
            if (weights == null)
            {
                throw new ArgumentNullException(name);
            }
            if (weights.Length != length)
            {
                throw new ArgumentException($"{length} ağırlık gerekir; gelen: {weights.Length}.", name);
            }
            long sum = 0;
            foreach (int weight in weights)
            {
                if (weight < 0 || weight > MaxWeight)
                {
                    throw new ArgumentException($"Ağırlıklar 0 ile {MaxWeight} arasında olmalı.", name);
                }
                sum += weight;
            }
            if (sum == 0)
            {
                throw new ArgumentException("En az bir ağırlık sıfırdan büyük olmalı.", name);
            }
            return (int[])weights.Clone();
        }
    }
}
