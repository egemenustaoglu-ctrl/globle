using MarsRomantik.Core.Play;
using UnityEngine;

namespace MarsRomantik.Game.Play
{
    /// <summary>
    /// Oyunun ayarlanabilir sayılarının Unity varlığı (Backlog M1-1; GDD bölüm 9). Çekirdek Unity'ye bağlı
    /// olmadığı için değerler <see cref="ToConfig"/> ile <see cref="GameConfig"/>'e çevrilir; çeviri
    /// değerleri doğrular. Varsayılan değerler GDD'deki başlangıç değerleridir.
    /// </summary>
    [CreateAssetMenu(fileName = "GameConfig", menuName = "MarsRomantik/Oyun Ayarları")]
    public sealed class GameConfigAsset : ScriptableObject
    {
        [Header("Deste")]
        [Tooltip("Başlangıç destesindeki karo sayısı.")]
        [SerializeField, Min(1)] private int startingDeckSize = GameConfig.DefaultDeck96;
        [Tooltip("Oyun başına ücretsiz alta gönderme hakkı. Bitince her gönderim desteden 1 karo eksiltir.")]
        [SerializeField, Min(0)] private int freeSends = GameConfig.DefaultFreeSends;

        [Header("Üretim (GDD bölüm 7)")]
        [Tooltip("Enerjili grubun üretim çarpanı, yüzde: 200 = ×2, 150 = ×1,5. Kesirliyse ihtiyaç toplamı aşağı yuvarlanır.")]
        [SerializeField, Range(100, GameConfig.MaxEnergyPercent)] private int energyPercent = GameConfig.DefaultEnergyPercent;

        [Header("Görevler (GDD bölüm 10)")]
        [Tooltip("Karo başına görev olasılığı, yüzde.")]
        [SerializeField, Range(0, 100)] private int questChancePercent = GameConfig.DefaultQuestChancePercent;
        [Tooltip("Açık her görevin olasılığa çarpanı, yüzde (85 = ×0,85).")]
        [SerializeField, Range(0, 100)] private int questDecayPercent = GameConfig.DefaultQuestDecayPercent;
        [Tooltip("Büyütme hedefinin başlangıç tabanı.")]
        [SerializeField, Min(0)] private int growBase = GameConfig.DefaultGrowBase;
        [Tooltip("Taban her bu kadar yerleştirilen karoda 1 artar.")]
        [SerializeField, Min(1)] private int growBaseStep = GameConfig.DefaultGrowBaseStep;
        [Tooltip("Tamamlanan görevin ödülü (karo).")]
        [SerializeField, Min(0)] private int questReward = GameConfig.DefaultQuestReward;
        [Tooltip("Hat görevi hedefinin başlangıç tabanı.")]
        [SerializeField, Min(0)] private int trackQuestBase = GameConfig.DefaultTrackQuestBase;
        [Tooltip("Hat görevi tabanı her bu kadar yerleştirilen karoda 1 artar.")]
        [SerializeField, Min(1)] private int trackQuestBaseStep = GameConfig.DefaultTrackQuestBaseStep;
        [Tooltip("İhtiyaç bloğuna gelen görevin Enerji görevi olma olasılığı, yüzde.")]
        [SerializeField, Range(0, 100)] private int energyQuestPercent = GameConfig.DefaultEnergyQuestPercent;
        [Tooltip("Büyütme ya da Hat görevi tamamlanınca bayrak (Kapatma görevi) doğma olasılığı, yüzde.")]
        [SerializeField, Range(0, 100)] private int flagPercent = GameConfig.DefaultFlagPercent;
        [Tooltip("Bayrak (Kapatma) görevinin ödülü, karo. -1: genel görev ödülü.")]
        [SerializeField, Min(-1)] private int flagReward = GameConfig.DefaultFlagReward;
        [Tooltip("Açıkken Enerji görevi için grubun bir karosunda herhangi bir Şimşek kenarı yeter; kapalıyken aktif (başka bir Şimşekle birleşmiş) Şimşek gerekir.")]
        [SerializeField] private bool softEnergy = true;

        [Header("Karo üretimi (GDD bölüm 9)")]
        [Tooltip("Karodaki tip sayısının ağırlıkları (Nötr hariç): 0, 1, 2, 3 tip ve \"4 ve üzeri\" (4, 5 ya da 6).")]
        [SerializeField] private int[] typeCountWeights = { 10, 50, 27, 10, 3 };
        [Tooltip("Tip ağırlıkları: Daire, Üçgen, Kare, Artı, Şimşek, Hat.")]
        [SerializeField] private int circleWeight = 23;
        [SerializeField] private int triangleWeight = 23;
        [SerializeField] private int squareWeight = 23;
        [SerializeField] private int crossWeight = 23;
        [SerializeField] private int boltWeight = 0; // enerji kalktı (2026-11-20)
        [SerializeField] private int trackWeight = 6;
        [Tooltip("Bir element yayının ikiye bölünme olasılığı (yüzde).")]
        [SerializeField, Range(0, 100)] private int arcSplitPercent = 10;
        [Tooltip("Hat seçilen karodaki hat kenarı sayısı aralığı.")]
        [SerializeField, Range(1, GameConfig.MaxTrackEdges)] private int trackEdgesMin = 1;
        [SerializeField, Range(1, GameConfig.MaxTrackEdges)] private int trackEdgesMax = 3;
        [Tooltip("Deste dengesi, yüzde (denge laboratuvarı): 0 kapalı. Açıkken destede az üretilmiş ihtiyaç tipi öne alınır; tek oyunda dört ihtiyacın kenar sayıları birbirine yaklaşır.")]
        [SerializeField, Range(0, 100)] private int deckBalancePercent = GameConfig.DefaultDeckBalancePercent;

        private void OnValidate()
        {
            // Inspector'da dizi boyu bozulursa düzeltilir; en az > en çok olursa en çok yukarı çekilir.
            if (typeCountWeights == null || typeCountWeights.Length != GameConfig.TypeCountBuckets)
            {
                var fixedWeights = new int[GameConfig.TypeCountBuckets];
                for (int i = 0; i < fixedWeights.Length && typeCountWeights != null && i < typeCountWeights.Length; i++)
                {
                    fixedWeights[i] = typeCountWeights[i];
                }
                typeCountWeights = fixedWeights;
            }
            trackEdgesMax = Mathf.Max(trackEdgesMin, trackEdgesMax);
            try
            {
                ToConfig();
            }
            catch (System.ArgumentException exception)
            {
                Debug.LogWarning("Oyun ayarları geçersiz: " + exception.Message, this);
            }
        }

        /// <summary>Varlıktaki değerlerden doğrulanmış çekirdek yapılandırması kurar.</summary>
        public GameConfig ToConfig()
        {
            return new GameConfig(
                startingDeckSize,
                typeCountWeights,
                new[] { 0, circleWeight, triangleWeight, squareWeight, crossWeight, boltWeight, trackWeight },
                arcSplitPercent,
                trackEdgesMin,
                trackEdgesMax,
                freeSends,
                energyPercent,
                questChancePercent,
                questDecayPercent,
                growBase,
                growBaseStep,
                questReward,
                trackQuestBase,
                trackQuestBaseStep,
                energyQuestPercent,
                flagPercent,
                deckBalancePercent,
                new QuestVariant(flagReward: flagReward, softEnergy: softEnergy));
        }
    }
}
