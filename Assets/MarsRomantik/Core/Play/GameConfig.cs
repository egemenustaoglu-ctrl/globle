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
        public const int MaxTrackEdges = 4; // beş kenarlı karoda tamamı hat olamaz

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
        /// <param name="energyPercent">Enerjili grubun üretim çarpanı, yüzde (GDD: 200 = ×2).</param>
        public GameConfig(int startingDeckSize, int[] typeCountWeights, int[] typeWeights, int arcSplitPercent,
            int trackEdgesMin, int trackEdgesMax, int freeSends = DefaultFreeSends,
            int energyPercent = DefaultEnergyPercent, int questChancePercent = DefaultQuestChancePercent,
            int questDecayPercent = DefaultQuestDecayPercent, int growBase = DefaultGrowBase,
            int growBaseStep = DefaultGrowBaseStep, int questReward = DefaultQuestReward,
            int trackQuestBase = DefaultTrackQuestBase, int trackQuestBaseStep = DefaultTrackQuestBaseStep,
            int energyQuestPercent = DefaultEnergyQuestPercent, int flagPercent = DefaultFlagPercent,
            int deckBalancePercent = DefaultDeckBalancePercent, QuestVariant questVariant = null,
            int planetSize = Grid.Planet.DefaultSize, int planetBonusPercent = DefaultPlanetBonusPercent,
            int holeNeighbors = Map.CellMap.DefaultHoleNeighbors, int adaptiveEvery = DefaultAdaptiveEvery, int maxQuests = 0)
        {
            if (maxQuests < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxQuests), maxQuests, "Görev sınırı negatif olamaz (0 sınırsız).");
            }
            MaxQuests = maxQuests;
            if (adaptiveEvery < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(adaptiveEvery), adaptiveEvery, "Bukalemun aralığı negatif olamaz (0 kapalı).");
            }
            AdaptiveEvery = adaptiveEvery;
            if (holeNeighbors < 1 || holeNeighbors > 6)
            {
                throw new ArgumentOutOfRangeException(nameof(holeNeighbors), holeNeighbors, "Delik eşiği 1 ile 6 arasında olmalı.");
            }
            HoleNeighbors = holeNeighbors;
            if (!Grid.Planet.IsValidSize(planetSize))
            {
                throw new ArgumentOutOfRangeException(nameof(planetSize), planetSize, "Gezegen boyu 1 ile 6 arasında olmalı.");
            }
            if (planetBonusPercent < 100 || planetBonusPercent > MaxEnergyPercent)
            {
                throw new ArgumentOutOfRangeException(nameof(planetBonusPercent), planetBonusPercent,
                    $"Gezegen bonusu yüzde 100 ile {MaxEnergyPercent} arasında olmalı.");
            }
            if (deckBalancePercent < 0 || deckBalancePercent > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(deckBalancePercent), deckBalancePercent, "Deste dengesi 0 ile 100 arasında olmalı.");
            }
            ValidateQuests(questChancePercent, questDecayPercent, growBase, growBaseStep, questReward);
            ValidateQuestKinds(trackQuestBase, trackQuestBaseStep, energyQuestPercent, flagPercent);
            ValidateEnergyPercent(energyPercent, nameof(energyPercent));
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
            EnergyPercent = energyPercent;
            QuestChancePercent = questChancePercent;
            QuestDecayPercent = questDecayPercent;
            GrowBase = growBase;
            GrowBaseStep = growBaseStep;
            QuestReward = questReward;
            TrackQuestBase = trackQuestBase;
            TrackQuestBaseStep = trackQuestBaseStep;
            EnergyQuestPercent = energyQuestPercent;
            FlagPercent = flagPercent;
            DeckBalancePercent = deckBalancePercent;
            QuestVariant = questVariant ?? QuestVariant.None;
            PlanetSize = planetSize;
            PlanetBonusPercent = planetBonusPercent;
        }

        /// <summary>Gezegen boyu (küp yüzünün bölünmesi): 2 → 96, 3 → 216, 4 → 384 hücre.</summary>
        public int PlanetSize { get; }

        /// <summary>Gezegen tamamen kaplanınca skorun çarpanı, yüzde (Ege'nin kararı: büyük bonus, ×1,5).</summary>
        public int PlanetBonusPercent { get; }

        /// <summary>Delik kuralının eşiği: en az bu kadar komşusu dolu hücrede hat kısıtı aranmaz.</summary>
        public int HoleNeighbors { get; }

        /// <summary>Gezegen bonusunun başlangıç değeri (yüzde 150 = ×1,5).</summary>
        public const int DefaultPlanetBonusPercent = 150;

        /// <summary>
        /// Aynı ayarlar, başka gezegen boyu ve destesiyle. Deste verilmezse boyun varsayılan destesi
        /// (<see cref="DefaultDeckFor"/>) kullanılır.
        /// </summary>
        public GameConfig WithPlanet(int planetSize, int deck = 0)
        {
            return With(deck > 0 ? deck : DefaultDeckFor(planetSize), (int[])_typeWeights.Clone(), planetSize);
        }

        /// <summary>
        /// Aynı ayarlar, Hat (Line) kenarı olmadan (Ege'nin kararı, 2026-11-25: ilk küçük gezegende Line yok). Hatlı karo
        /// üretilmez, dolayısıyla Hat görevi de doğmaz; hat kısıtı hiç devreye girmez.
        /// </summary>
        public GameConfig WithoutLines()
        {
            var weights = (int[])_typeWeights.Clone();
            weights[(int)EdgeType.Track] = 0;
            return With(StartingDeckSize, weights, PlanetSize);
        }

        /// <summary>Destenin her bu kadar karosundan biri bukalemundur (ödül karoları sayıya girer); 0 kapalı.</summary>
        public int AdaptiveEvery { get; }

        /// <summary>Bukalemun aralığının başlangıç değeri.</summary>
        public const int DefaultAdaptiveEvery = 20; // önce 12; seyrek yıldız, büyük deste: kötü giden oyun erken bitmesin (Ege, 2026-12-03)

        /// <summary>Aynı ayarlar, başka bukalemun aralığıyla (0 kapalı).</summary>
        public GameConfig WithAdaptiveEvery(int every)
        {
            return With(StartingDeckSize, (int[])_typeWeights.Clone(), PlanetSize, every);
        }

        /// <summary>
        /// Bir oyunda doğabilecek en çok görev (bayraklar dahil); 0 sınırsız. Ege, 2026-12-09: ilk gezegende "sadece 1 tane
        /// görev veren beşgen olmalı".
        /// </summary>
        public int MaxQuests { get; }

        /// <summary>Aynı ayarlar, başka görev sınırıyla (0 sınırsız).</summary>
        public GameConfig WithMaxQuests(int max)
        {
            return With(StartingDeckSize, (int[])_typeWeights.Clone(), PlanetSize, -1, max);
        }

        /// <summary>Destede Hat kenarlı karo çıkabilir mi.</summary>
        public bool HasLines => _typeWeights[(int)EdgeType.Track] > 0;

        private GameConfig With(int deck, int[] typeWeights, int planetSize, int adaptiveEvery = -1, int maxQuests = -1)
        {
            return new GameConfig(deck, (int[])_typeCountWeights.Clone(), typeWeights, ArcSplitPercent, TrackEdgesMin,
                TrackEdgesMax, FreeSends, EnergyPercent, QuestChancePercent, QuestDecayPercent, GrowBase, GrowBaseStep,
                QuestReward, TrackQuestBase, TrackQuestBaseStep, EnergyQuestPercent, FlagPercent, DeckBalancePercent,
                QuestVariant, planetSize, PlanetBonusPercent, HoleNeighbors, adaptiveEvery < 0 ? AdaptiveEvery : adaptiveEvery,
                maxQuests < 0 ? MaxQuests : maxQuests);
        }

        /// <summary>
        /// Gezegen boyunun başlangıç destesi: doldurulacak hücrelerin (başlangıç hücresi hariç) <see cref="DeckSharePercent"/>
        /// yüzdesi (Ege'nin kararı, 2026-11-19: oyuncu gezegenin ihtiyacının bir kısmıyla başlar, görevlerin çoğunu başarırsa
        /// kazandığı karolarla gezegeni tamamlar).
        /// </summary>
        public static int DefaultDeckFor(int planetSize)
        {
            int cells = Grid.Planet.CellCountFor(planetSize) - 1;
            return Math.Max(1, (cells * DeckSharePercent + 50) / 100);
        }

        /// <summary>
        /// Başlangıç destesinin gezegene oranı, yüzde. Denge laboratuvarı (2026-11-19, 96 hücre, Planlayıcı): görev ödülü 6
        /// ile görevlerin çoğunu (≥%50) başaran oyunların %70'i gezegeni kaplar, azını (&lt;%30) başaranların hiçbiri.
        /// </summary>
        public const int DeckSharePercent = 53; // 2026-12-09 (QA, lab 400 oyun): 96 hücrede 50 karo, Uyumcu %50 / Planlayıcı %75 (46: %34 / %61); Globle 1 → 2 geçişi yumuşasın. // 2026-12-03 (bukalemun 20'de bir, 400 oyun): 46 karo, Uyumcu %36 / Planlayıcı %59. // 2026-12-01 (jokersiz, lab 400 oyun): 96 hücrede 54 karo, Uyumcu %35 / Planlayıcı %53 kaplar; önce: 2026-11-26: görev ödülü 6 → 5; deste %45 → %50 (96 hücre: 43 → 48) aynı zorluk (lab: Planlayıcı %36, Uyumcu %22)

        /// <summary>96 hücrelik gezegenin destesi (95 hücrenin %45'i).</summary>
        public static readonly int DefaultDeck96 = DefaultDeckFor(2);

        /// <summary>216 hücrelik gezegenin destesi.</summary>
        public static readonly int DefaultDeck216 = DefaultDeckFor(3);

        /// <summary>384 hücrelik gezegenin destesi.</summary>
        public static readonly int DefaultDeck384 = DefaultDeckFor(4);
        /// <summary>Deste dengesinin başlangıç değeri (Paket G: %50). 0 kapalıdır (tipler yalnızca ağırlıkla seçilir).</summary>
        public const int DefaultDeckBalancePercent = 50; // Paket G: tek oyunda dört ihtiyacın kenar farkı %67 → %35

        /// <summary>
        /// Deste dengesi, yüzde (denge laboratuvarı): 0 kapalı. Açıkken karo tipleri seçilirken destede o ana kadar az
        /// üretilmiş ihtiyaç tipinin ağırlığı artar, çok üretilmişinki azalır (<see cref="TileGenerator"/>). Uzun vadede
        /// oranlar aynı kalır; tek oyundaki dört ihtiyacın kenar sayıları birbirine yaklaşır.
        /// </summary>
        public int DeckBalancePercent { get; }

        /// <summary>Görev kuralı ayarları (Enerji koşulu, türe göre ödül, azalan ödül). Varsayılan oyunda: <see cref="DefaultQuestVariant"/>.</summary>
        public QuestVariant QuestVariant { get; }

        /// <summary>Hat, Enerji ve Kapatma görevlerinin başlangıç değerleri (GDD bölüm 10).</summary>
        public const int DefaultTrackQuestBase = 2; // M4-2: 3'te hat görevi %10 tamamlanıyordu (Simulasyon-Raporu.md)
        public const int DefaultTrackQuestBaseStep = 80; // eğri paketi (Ege onayladı, 2026-11-17): geç oyunda Hat görevi %21 → %52
        public const int DefaultEnergyQuestPercent = 0; // enerji kalktı (2026-11-20): Enerji görevi doğmaz
        public const int DefaultFlagPercent = 0; // gezegen (2026-11-19): gezegen dolarken her grup kendiliğinden kapanıyor, bayrak %98 başarıyla bedava karoydu

        /// <summary>Hat, Enerji ve Kapatma görevi sayılarını denetler; geçersizse ArgumentOutOfRangeException.</summary>
        public static void ValidateQuestKinds(int trackBase, int trackBaseStep, int energyPercent, int flagPercent)
        {
            if (trackBase < 0 || trackBaseStep < 1)
            {
                throw new ArgumentOutOfRangeException(trackBase < 0 ? nameof(trackBase) : nameof(trackBaseStep),
                    "Hat görevi tabanı negatif olamaz; artış aralığı en az 1 olmalı.");
            }
            if (energyPercent < 0 || energyPercent > 100 || flagPercent < 0 || flagPercent > 100)
            {
                throw new ArgumentOutOfRangeException(energyPercent < 0 || energyPercent > 100 ? nameof(energyPercent) : nameof(flagPercent),
                    "Olasılıklar 0 ile 100 arasında olmalı.");
            }
        }

        /// <summary>
        /// Kural/denge sürümü: her kural ya da denge değişikliğinde artırılır; en yüksek skorlar sürüm başına ayrı tutulur.
        /// 3: hat hedefi kendi hattına göre, Büyütme hedefi kendi bloğunu sayar, Enerji→Büyütme, girdiye bağlı zar.
        /// 4: denge Paket G (deste 45, deste dengesi %50, görev ödülü 4, bayrak %25; claude/Denge/Denge-Analizi.md).
        /// 5: kural paketi 1 (Enerji görevi: grubun karosunda herhangi bir Şimşek kenarı yeter; bayrak ödülü 2).
        /// 6: eğri paketi (Hat görevi tabanı her 80, Büyütme tabanı her 40 karoda +1).
        /// 7: Kahire beşgeni (beş kenarlı karo, beş komşu; skor ölçeği değişti, ayarlar aynı).
        /// 8: gezegen (sınırlı hücre; dolunca oyun biter ve skor ×1,5; delik kuralı; boy başına deste).
        /// </summary>
        /// 9: gezegen denge paketi (delik eşiği 4, gezegende bayrak görevi yok, deste 52/118/215).
        /// 10: seviyeler; deste gezegenin %45'i, görev ödülü 6 (görevlerde başarılı oyuncu gezegeni tamamlar).
        public const int RulesVersion = 23; // 23: Globle 1 12 hücre (düzgün onikiyüzlü; Ege, 2026-12-09); 22: Globle 1 48 hücre (eşkenar dörtgen onikiyüzlü; Ege, 2026-12-09); 21: gezegen şekli boya göre (Globle 1 yine 24 hücre; Ege, 2026-12-09); 20: Globle 1 tek görev, yıldız karo yok (Ege, 2026-12-09); 19: Globle 1 18 hücre (prizma; Ege, 2026-12-09); 18: Globle 2 destesi 46 → 50 (QA, 2026-12-09); 17: bukalemun 20'de bir, yeni desteler; 16: bukalemun karo (Ege, 2026-12-03); 15: şanslı beşgen kaldırıldı (14 onunla oynandı; Ege, 2026-12-01); 11: skor biriken puan; 12: enerji kalktı; 13: her görev 5 karo (Ege, 2026-11-26); eski rekorlar ayrı

        /// <summary>Görev sayılarının başlangıç değerleri (GDD bölüm 10, M4-2 denge ayarıyla).</summary>
        public const int DefaultQuestChancePercent = 20; // M4-2: görevler beceri farkını açıyor (Simulasyon-Raporu.md)
        public const int DefaultQuestDecayPercent = 85;
        public const int DefaultGrowBase = 4;
        public const int DefaultGrowBaseStep = 40; // eğri paketi: Büyütme eğrisi yumuşar
        public const int DefaultQuestReward = 5; // Ege (2026-11-26): görev tamamlanınca her zaman 5 karo (önce 6; daha önce 4)

        /// <summary>Görev sayılarını denetler; geçersizse ArgumentOutOfRangeException.</summary>
        public static void ValidateQuests(int chancePercent, int decayPercent, int growBase, int growBaseStep, int reward)
        {
            if (chancePercent < 0 || chancePercent > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(chancePercent), chancePercent, "Görev olasılığı 0 ile 100 arasında olmalı.");
            }
            if (decayPercent < 0 || decayPercent > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(decayPercent), decayPercent, "Görev çarpanı 0 ile 100 arasında olmalı.");
            }
            if (growBase < 0 || growBaseStep < 1 || reward < 0)
            {
                throw new ArgumentOutOfRangeException(growBase < 0 ? nameof(growBase) : growBaseStep < 1 ? nameof(growBaseStep) : nameof(reward),
                    "Taban ve ödül negatif olamaz; taban artış aralığı en az 1 olmalı.");
            }
        }

        /// <summary>
        /// Enerji çarpanı yüzde 100 ile <see cref="MaxEnergyPercent"/> arasında olmalı: 100'ün altı enerjili grubun
        /// üretimini düşürür (GDD: hiçbir yerleştirme ihtiyacı düşürmez). Değilse ArgumentOutOfRangeException.
        /// </summary>
        public static void ValidateEnergyPercent(int energyPercent, string paramName)
        {
            if (energyPercent < 100 || energyPercent > MaxEnergyPercent)
            {
                throw new ArgumentOutOfRangeException(paramName, energyPercent,
                    $"Enerji çarpanı yüzde 100 ile {MaxEnergyPercent} arasında olmalı.");
            }
        }

        /// <summary>Enerji çarpanının başlangıç değeri, yüzde olarak (GDD: ×2).</summary>
        public const int DefaultEnergyPercent = 200;

        /// <summary>Enerji çarpanının üst sınırı (yüzde); toplamın taşmaması için.</summary>
        public const int MaxEnergyPercent = 1000;

        /// <summary>Ücretsiz alta gönderme hakkının başlangıç değeri (GDD).</summary>
        public const int DefaultFreeSends = 5;

        /// <summary>GDD bölüm 9'daki başlangıç değerleri.</summary>
        public static GameConfig Default { get; } = new GameConfig(
            startingDeckSize: DefaultDeckFor(Grid.Planet.DefaultSize), // gezegen 96 hücre (boy başına deste: DefaultDeckFor)
            typeCountWeights: new[] { 10, 50, 27, 10, 3 },
            // Enerji kalktı (Ege'nin kararı, 2026-11-20): Şimşek kenarı üretilmez; ağırlığı (10) dört ihtiyaca dağıtıldı.
            typeWeights: new[] { 0, 23, 23, 23, 23, 0, 6 },
            arcSplitPercent: 10,
            trackEdgesMin: 1,
            trackEdgesMax: 3,
            questVariant: DefaultQuestVariant);

        /// <summary>
        /// Oyunun görev kuralı ayarları: kural paketi 1 (Ege onayladı, 2026-11-17; denge laboratuvarı): yumuşak Enerji
        /// koşulu (başarı %19 → %62) ve bayrak ödülü 2 (kolay görev küçük ek ödül).
        /// </summary>
        public static QuestVariant DefaultQuestVariant => new QuestVariant(flagReward: DefaultFlagReward, softEnergy: true);

        /// <summary>Bayrak (Kapatma) görevinin ödülü, karo (kural paketi 1).</summary>
        public const int DefaultFlagReward = 5; // her görev aynı: 5 karo (2026-11-26; önce 2)

        public int StartingDeckSize { get; }
        public int ArcSplitPercent { get; }
        public int TrackEdgesMin { get; }
        public int TrackEdgesMax { get; }

        /// <summary>Oyun başına ücretsiz alta gönderme hakkı (Backlog M1-7).</summary>
        public int FreeSends { get; }

        /// <summary>
        /// Enerjili grubun üretim çarpanı, yüzde olarak (Backlog M2-3; 200 = ×2, 150 = ×1,5). Kesirli çarpanda yuvarlama
        /// tek noktada, ihtiyaç toplamında aşağı doğru yapılır.
        /// </summary>
        public int EnergyPercent { get; }

        /// <summary>Karo başına görev olasılığı, yüzde (GDD: 20; ilk değer 15).</summary>
        public int QuestChancePercent { get; }

        /// <summary>Açık her görevin olasılığa çarpanı, yüzde (GDD: 85 = ×0,85).</summary>
        public int QuestDecayPercent { get; }

        /// <summary>Büyütme hedefinin başlangıç tabanı (GDD: 4).</summary>
        public int GrowBase { get; }

        /// <summary>Taban her bu kadar yerleştirilen karoda 1 artar (GDD: 25).</summary>
        public int GrowBaseStep { get; }

        /// <summary>Tamamlanan görevin ödülü, karo (GDD: 5).</summary>
        public int QuestReward { get; }

        /// <summary>Hat görevi hedefinin başlangıç tabanı (GDD: 2; ilk değer 3).</summary>
        public int TrackQuestBase { get; }

        /// <summary>Hat görevi tabanı her bu kadar yerleştirilen karoda 1 artar (GDD: 40).</summary>
        public int TrackQuestBaseStep { get; }

        /// <summary>İhtiyaç bloğuna gelen görevin Büyütme yerine Enerji görevi olma olasılığı, yüzde (GDD: 20).</summary>
        public int EnergyQuestPercent { get; }

        /// <summary>Büyütme ya da Hat görevi tamamlanınca Kapatma görevi (bayrak) doğma olasılığı, yüzde (GDD: 50).</summary>
        public int FlagPercent { get; }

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
