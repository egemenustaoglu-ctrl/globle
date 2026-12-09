using System;
using System.Collections.Generic;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;
using MarsRomantik.Game.View;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace MarsRomantik.Game.Play
{
    /// <summary>
    /// Fare girdisini yerleştirme oturumuna taşır ve sonucu çizer (Backlog M0-5). Eldeki karo imleci
    /// izler ve en yakın konulabilir hücrenin üstünde durur; sağ tık döndürür, sol tık yerleştirir, Z son
    /// yerleştirmeyi geri alır.
    /// <para>
    /// Kural kararı vermez: yerleştirmenin geçerli olup olmadığını oturum ve harita söyler. Update
    /// yalnızca girdiyi okur; oyun durumu yalnızca oyuncu tıkladığında değişir.
    /// </para>
    /// </summary>
    [RequireComponent(typeof(MapView))]
    [DisallowMultipleComponent]
    public sealed class PlacementController : MonoBehaviour
    {
        /// <summary>Destenin varsayılan tohumu.</summary>
        public const int DefaultSeed = 20261114;

        [SerializeField] private Camera viewCamera;
        [SerializeField] private FrontierHighlightView highlight;
        [Tooltip("Kamera düşük çözünürlüklü piksel ekrana çiziyorsa o ekran; imleç onun pikseline çevrilir.")]
        [SerializeField] private PixelDisplay display;
        [Tooltip("Oyunun sayıları (deste, karo üretimi). Boşsa GDD'deki varsayılanlar kullanılır.")]
        [SerializeField] private GameConfigAsset config;
        [Tooltip("Destenin tohumu; aynı tohum aynı karoları aynı sırayla verir.")]
        [SerializeField] private int seed = DefaultSeed;
        [Tooltip("Oyun çalışırken her yeni oyun yeni bir tohumla başlar (aynı desteyi ezberlemek olmasın). Kapalıysa hep yukarıdaki tohum.")]
        [SerializeField] private bool newSeedEachGame = true;
        [Tooltip("Eldeki karonun hücrenin üstünde ne kadar yüksekte durduğu (hücre boyutu 1 iken).")]
        [SerializeField, Range(0f, 1f)] private float handLift = 0.3f; // 2026-11-26: biraz daha havada (konmadığı belli olsun)
        [Tooltip("İmleç bir boş hücrenin merkezine en çok bu kadar uzaktayken el o hücreye oturur (hücre boyutu 1 iken).")]
        [SerializeField, Range(1f, 3f)] private float snapDistance = 1.25f;
        [Tooltip("Bir yerleştirmeden sonra yeni tıklamanın kabul edilmesi için imlecin kaç piksel oynaması gerektiği.")]
        [SerializeField, Min(0f)] private float rearmPixels = 6f;


        // Eldeki karo konamayacağı bir hücrenin üstündeyken küçülür; altındaki kapalı işareti (⊘) görünür kalır.
        private const float BlockedHandScale = 0.7f;

        /// <summary>
        /// Eldeki karo konabilir hücrenin üstünde biraz küçük durur ve havada hafifçe süzülür (Ege, 2026-11-26: "konmadığı
        /// belli olsun"); konunca tam boyuyla yerine iner.
        /// </summary>
        public const float FloatingHandScale = 0.86f;

        /// <summary>Süzülmenin yüksekliği (karo boyuna oranla) ve bir iniş-çıkışın süresi (saniye).</summary>
        public const float FloatBob = 0.03f;     // hareket hastalığı turu (2026-11-26): 0,045 → 0,03
        public const float FloatSeconds = 2.4f;  // 1,8 → 2,4: daha yavaş, sakin

        private Vector3 _handRest, _handNormal, _dropScale;


        private int _lastGained;
        private bool _shownHover;
        private CellCoord _shownCell;
        private int _shownHandKey = -1;

        // Uyum ışıldamasının eldeki karonun üst yüzünden yüksekliği.
        private const float GlowClearance = 0.006f;

        private readonly EdgeFit[] _fits = new EdgeFit[CellEdges.Count];
        private EdgeGlowView _glow;
        private EnergyView _energy;
        private PlanetGridView _grid;
        private QuestHighlightView _questHighlight;
        private bool _recordHighScore;
        private MapView _mapView;

        private PlacementSession _session;
        private GameObject _handObject;
        private readonly HandGlide _glide = new HandGlide();
        private Quaternion _handTargetRot = Quaternion.identity;
        private float _handTargetScale = 1f;

        /// <summary>İmleç şu anki hücrenin kenarını bu kadar (karo boyuna oranla) aşmadıkça el yerinde kalır.</summary>
        public const float HoverStickiness = 0.15f;
        private MeshFilter _handFilter;
        private bool _hasHover;
        private CellCoord _hoverCell;
        private bool _armed = true;
        private Vector2 _leftPress;
        private bool _menuZoomed;   // menü arkasında kamera bütün gezegeni gösteriyor
        private float _playSize;    // menüden önceki oyun yakınlığı
        private bool _leftDragged;
        private bool _pressOnMap; // sol tuşa haritada mı basıldı (menü/düğme basışının bırakılışı karo koymasın)
        private Vector2 _lastPlacementScreen;

        // UX turu: görüntü geçişleri (oyun durumu anında değişir; yalnızca oyun çalışırken). El dönüşü kalan açıyı
        // yumuşakça kapatır; konan karo elin yüksekliğinden yerine iner.
        /// <summary>El dönüşünün süresi (saniye).</summary>
        public const float SpinSeconds = 0.11f;
        /// <summary>Konan karonun yerine inme süresi (saniye).</summary>
        public const float DropSeconds = 0.14f;
        /// <summary>Döndürmede sembollerin kenar boyunca kayma süresi (saniye).</summary>
        public const float SlideSeconds = 0.24f; // 2026-11-26 (Ege, "baş döndürmesin"): 0,16 sn hızlı kayma yerine yumuşak (MotionFeel B)
        private int _slideSteps;      // kayan döndürme: sembollerin geldiği adım (0: kayma yok)
        private float _slideStart;
        private Mesh _slideMesh;      // kayma sürerken elin mesh'i (denetleyiciye ait)
        private float _wheelRotation; // Shift + tekerlek birikimi (RotationInput.AccumulateWheel)
        private float _spinFrom;      // derece; geçişin başındaki fark (0: dönüş yok)
        private float _spinStart;
        private GameObject _dropObject;
        private Vector3 _dropRest;
        private Vector3 _dropNormal;
        private float _dropHeight;
        private float _dropStart;

        private MapEffects _effects;
        private CellCoord _lastPlacedCell = CellCoord.Origin;

        /// <summary>Haritanın toplu hareketleri (görev dalgası, açılış, çöküş; aynı nesnede, Begin'de yoksa eklenir).</summary>
        public MapEffects Effects => _effects;

        /// <summary>Son hamlenin görev dalgasının bitmesine kalan süre (saniye; dalga yoksa 0). Arayüz sayacı ardından zıplar.</summary>
        public float LastWaveSeconds { get; private set; }

        /// <summary>Oyun sonu çöküşünün süresi (saniye; animasyon yoksa 0). Oyun sonu kutusu ardından iner.</summary>
        public float LastCollapseSeconds { get; private set; }

        /// <summary>Oyun başı açılışının süresi (saniye; animasyon yoksa 0).</summary>
        public float LastIntroSeconds { get; private set; }

        /// <summary>Görevin açık kenar vurgusu (aynı nesnede; Begin'de yoksa eklenir; arayüz etiketlerden yönetir).</summary>
        public QuestHighlightView QuestHighlight => _questHighlight;

        /// <summary>Enerjili grupların işareti (aynı nesnede; Begin'de yoksa eklenir).</summary>
        public EnergyView EnergyView => _energy;

        /// <summary>Haritanın görünümü (aynı nesnede); arayüz karo mesh'lerini buradan alır.</summary>
        public MapView MapView => _mapView != null ? _mapView : GetComponent<MapView>();

        /// <summary>Yerleştirme oturumu; <see cref="Begin()"/> çağrılmadan önce null.</summary>
        public PlacementSession Session => _session;

        /// <summary>Yeni bir oturum başladığında (arayüz yeniden bağlanır).</summary>
        public event Action<PlacementSession> SessionStarted;

        /// <summary>Hamlenin küçük ödülleri (polish, 2026-11-25): puan yazısı, seri, gezegen eşiği, yeni rekor.</summary>
        public event Action<RewardEvent> RewardEarned;

        private readonly RewardTracker _rewards = new RewardTracker();
        private PlacementSession _bestFor;
        private int _bestAtStart = -1;

        /// <summary>Bu oyun başlarken bu gezegendeki en yüksek skor; rekor yoksa ya da oyun rekora girmiyorsa -1.</summary>
        public int BestAtStart
        {
            get
            {
                if (_bestFor != _session)
                {
                    _bestFor = _session;
                    IHighScoreStore store = HighScores ?? (Application.isPlaying && _recordHighScore && _session != null
                        ? new PlayerPrefsHighScoreStore(_session.Map.Planet.Size) : null);
                    HighScore best = store != null ? store.Load() : default;
                    _bestAtStart = best.HasScore ? best.Score : -1;
                }
                return _bestAtStart;
            }
        }

        /// <summary>Kısayolları arayüz mü işliyor (HudView bağlanınca true; çift işlenmesin).</summary>
        public bool ShortcutsHandledByHud { get; set; }

        /// <summary>Fare girdisi açık mı; duraklatma menüsü kapatır. Oyun bitince fare girdisi zaten yok sayılır.</summary>
        public bool InputEnabled
        {
            get => _inputEnabled;
            set
            {
                if (_inputEnabled == value)
                {
                    return;
                }
                _inputEnabled = value;
                if (_session != null && _parked)
                {
                    RefreshHand(); // menü açılınca park eden el gizlenir, kapanınca geri gelir
                }
            }
        }

        private bool _inputEnabled = true;

        /// <summary>
        /// İmleç (ekran pikseli) bir arayüz öğesinin üstündeyse true döndüren denetim; o zaman el gizlenir ve tıklama
        /// karo koymaz ya da döndürmez. Arayüz bağlanınca ayarlar.
        /// </summary>
        public Func<Vector2, bool> PointerBlocked { get; set; }

        /// <summary>Eldeki karo bir hücrenin üstünde mi.</summary>
        public bool HasHover => _hasHover;

        /// <summary>Eldeki karonun üstünde durduğu hücre; <see cref="HasHover"/> false ise anlamsız.</summary>
        public CellCoord HoverCell => _hoverCell;

        /// <summary>Eldeki karonun sahnedeki nesnesi; el gösterilmiyorsa null ya da kapalı.</summary>
        public GameObject HandObject => _handObject;

        /// <summary>Haritaya bakan oyun kamerası (yoksa null).</summary>
        public Camera ViewCamera => viewCamera;

        /// <summary>
        /// Kamerayı, vurgu görünümünü ve tohumu ayarlar (sahne kurulumu ve testler için). Tohum verilince her oyun bu
        /// tohumla başlar (yeni tohum kapatılır).
        /// </summary>
        public void Configure(Camera newCamera, FrontierHighlightView newHighlight, int newSeed)
        {
            viewCamera = newCamera;
            highlight = newHighlight;
            seed = newSeed;
            newSeedEachGame = false;
        }

        /// <summary>Kameranın çizdiği piksel ekranı ayarlar; null ise imleç doğrudan kamera pikselidir.</summary>
        public void SetDisplay(PixelDisplay newDisplay)
        {
            display = newDisplay;
        }

        /// <summary>Oyun ayarları varlığını ayarlar (sahne kurulumu için); null ise varsayılanlar kullanılır.</summary>
        public void SetConfig(GameConfigAsset newConfig)
        {
            config = newConfig;
        }

        /// <summary>Yeni oyun tohumu: zamandan ve rastgele kimlikten; 0 değil (aynı tohum en yüksek skorla saklanır).</summary>
        public static int NewSeed()
        {
            int value = Guid.NewGuid().GetHashCode() ^ Environment.TickCount;
            return value == 0 ? DefaultSeed : value;
        }

        /// <summary>Tohumlu desteyle yeni bir oturum başlatır (oyun müziği ve açılış gösterisiyle).</summary>
        public void Begin() => Begin(true);

        /// <summary>
        /// Açılışta ana menü gösterilecek mi (HudView, Awake'te söyler). Öyleyse ilk oturum sessiz kurulur: açılış gösterisi,
        /// oyun müziği ve kamera sıfırlaması menünün dönen gezegenini bozmasın (Ege, 2026-11-19: ilk açılışta dönmüyordu).
        /// </summary>
        public bool StartsInMenu { get; set; }

        /// <summary>
        /// Tohumlu desteyle yeni bir oturum başlatır. <paramref name="playIntro"/> false ise oturum ana menünün arkasında
        /// sessizce bekler: müzik değişmez, açılış gösterisi oynamaz (Oyna, <see cref="Begin()"/> ile yenisini başlatır).
        /// </summary>
        public void Begin(bool playIntro)
        {
            if (playIntro && IsDaily)
            {
                BeginDaily(); // günlük oyunda yeniden başlat aynı günün gezegenini açar
                return;
            }
            if (playIntro && IsChain)
            {
                BeginChain(); // zincirde yeniden başlat yeni bir zincir açar
                return;
            }
            LeaveDaily();
            // Oyuncunun başlattığı her oyun yeni tohum (gözden geçirme A1); editör testleri ve QA sabit tohumla oynar.
            if (newSeedEachGame && Application.isPlaying)
            {
                seed = NewSeed();
            }
            ApplyTheme(PlanetChain.ThemeOfLevel(LevelProgress.Current.Selected)); // her seviyenin kendi rengi (2026-12-08)
            BeginLevel(LevelProgress.Current.Selected, null);
            if (playIntro)
            {
                GameAudio.PlayMusic(Music.Game);
                PlayIntro();
            }
            LogDeck();
        }

        /// <summary>Günlük gezegen oyununun günü (yyyymmdd); normal oyunda 0.</summary>
        public int DailyDay { get; private set; }

        /// <summary>Oynanan oyun günlük gezegen mi.</summary>
        public bool IsDaily => DailyDay != 0;

        /// <summary>Günlük gezegen için gün (QA ve testler sabit gün verir); 0 ise bugün (UTC).</summary>
        public int DailyDayOverride { get; set; }

        /// <summary>
        /// Günlük gezegeni başlatır (Ege, 2026-12-03): bugünün tohumuyla <see cref="DailyPlanet.Level"/>; seçili seviye
        /// değişmez. Rekor tablosuna ve kilit açmaya girmez, günün sonucu <see cref="DailyRecord"/>'a yazılır.
        /// </summary>
        public void BeginDaily()
        {
            LeaveDaily();
            DailyDay =DailyDayOverride != 0 ? DailyDayOverride : DailyPlanet.Today;
            seed = DailyPlanet.SeedFor(DailyDay);
            ApplyTheme(PlanetChain.ThemeOfLevel(DailyPlanet.Level));
            BeginLevel(DailyPlanet.Level, null);
            GameAudio.PlayMusic(Music.Ambient);
            PlayIntro();
            LogDeck();
        }

        /// <summary>Sonraki yeniden başlatma normal oyun açsın (günlük oyundan ya da zincirden çıkılıyor; tema varsayılana döner).</summary>
        public void LeaveDaily()
        {
            DailyDay = 0;
            HasDailyResult = false;
            ChainStage = 0;
            ChainCleared = false;
            HasChainResult = false;
            if (ChainTheme.Current >= 0)
            {
                ApplyTheme(-1);
            }
        }

        // ---------- Gezegen zinciri (sonsuz mod, Ege 2026-12-07) ----------

        /// <summary>Zincirin rekor deposunun gezegen kodu (normal seviyelerin boylarıyla çakışmaz).</summary>
        public const int ChainScoreCode = 90;

        /// <summary>Zincirde kaçıncı gezegen (1'den); zincir yoksa 0.</summary>
        public int ChainStage { get; private set; }

        /// <summary>Oynanan oyun gezegen zinciri mi.</summary>
        public bool IsChain => ChainStage > 0;

        /// <summary>Önceki gezegenlerden biriken skor.</summary>
        public int ChainBanked { get; private set; }

        /// <summary>Zincirin toplam skoru: biriken ve bu gezegenin skoru.</summary>
        public int ChainTotal => ChainBanked + (_session != null ? _session.Score : 0);

        /// <summary>Bu gezegen kaplandı, sıradakine geçilmeyi bekliyor.</summary>
        public bool ChainCleared { get; private set; }

        /// <summary>Bu gezegene önceki gezegenden taşınan karo.</summary>
        public int ChainCarry { get; private set; }

        /// <summary>Zincir rekorlarının deposu (testler bellek verir); verilmezse oyunda PlayerPrefs.</summary>
        public IHighScoreStore ChainScores { get; set; }

        /// <summary>Son biten zincirin rekor sonucu (<see cref="HasChainResult"/> ise).</summary>
        public HighScoreResult LastChainResult { get; private set; }

        /// <summary>Son biten oyun bir zincirdi ve rekoru yazıldı.</summary>
        public bool HasChainResult { get; private set; }

        /// <summary>Zincirin rekor deposu (menü en iyisini gösterir); editör testlerinde atanmamışsa null.</summary>
        public IHighScoreStore ChainScoreStore => ChainScores ?? (Application.isPlaying ? new PlayerPrefsHighScoreStore(ChainScoreCode) : null);

        private int _chainSeed;

        /// <summary>Yeni bir gezegen zinciri başlatır: Globle 1, ilk tema.</summary>
        public void BeginChain()
        {
            LeaveDaily();
            ChainStage = 1;
            ChainBanked = 0;
            _chainSeed = newSeedEachGame && Application.isPlaying ? NewSeed() : seed;
            StartChainStage(0);
            GameAudio.PlayMusic(Music.Ambient);
            PlayIntro();
            LogDeck();
        }

        /// <summary>Kaplanan gezegenden sıradakine geçer: kalan karolar taşınır, skor birikir, tema değişir.</summary>
        public bool AdvanceChain()
        {
            if (!IsChain || !ChainCleared || _session == null)
            {
                return false;
            }
            int carry = Mathf.Max(0, _session.TilesLeft);
            ChainBanked += _session.Score;
            ChainStage++;
            StartChainStage(carry);
            GameAudio.PlayMusic(Music.Ambient);
            PlayIntro();
            LogDeck();
            return true;
        }

        private void StartChainStage(int carry)
        {
            int level = PlanetChain.LevelOf(ChainStage);
            GameConfig stageConfig = LevelConfig(level);
            stageConfig = stageConfig.WithPlanet(stageConfig.PlanetSize, stageConfig.StartingDeckSize + carry);
            seed = PlanetChain.SeedFor(_chainSeed, ChainStage);
            ChainCleared = false;
            ChainCarry = carry;
            ApplyTheme(PlanetChain.ThemeOf(ChainStage));
            BeginWith(stageConfig, level, null);
        }

        /// <summary>Temayı uygular (−1 varsayılan): karo malzemesi, kamera zemini, ekran kenarı; arayüz kendini yeniler.</summary>
        public void ApplyTheme(int theme)
        {
            ChainTheme.Set(theme);
            if (_mapView == null)
            {
                _mapView = GetComponent<MapView>();
            }
            if (_mapView != null)
            {
                BauhausPalette.Apply(_mapView.TileMaterial);
            }
            if (viewCamera != null)
            {
                viewCamera.backgroundColor = BauhausPalette.Background;
            }
            if (display != null)
            {
                display.SetLetterbox(BauhausPalette.Background);
            }
        }

        /// <summary>Son biten günlük oyunun sonucu (<see cref="HasDailyResult"/> ise).</summary>
        public DailyResult LastDaily { get; private set; }

        /// <summary>Son biten oyun günlük gezegendi ve sonucu yazıldı.</summary>
        public bool HasDailyResult { get; private set; }

        // Seviyenin gerçek oyunu bu denetleyicinin tohumuyla; eylemler verilirse oturum kurulunca yeniden oynanır.
        private void BeginLevel(int level, IReadOnlyList<int> replay) => BeginWith(LevelConfig(level), level, replay);

        private void BeginWith(GameConfig gameConfig, int level, IReadOnlyList<int> replay)
        {
            _replay = replay;
            Begin(new TileDeck(seed, gameConfig), gameConfig.FreeSends, gameConfig.EnergyPercent, QuestRules.From(gameConfig, seed),
                Planet.Get(gameConfig.PlanetSize), gameConfig.PlanetBonusPercent, gameConfig.HoleNeighbors);
            _replay = null;
            _recordHighScore = true; // yalnızca gerçek oyun (tohumlu deste, oyunun kuralları) rekora girer
            _level = level;
            IsContinued = replay != null;
        }

        /// <summary>Seviyenin oyun ayarları (ayar varlığı geçersizse GDD'deki varsayılanlar).</summary>
        public GameConfig LevelConfig(int level)
        {
            GameConfig gameConfig = GameConfig.Default;
            if (config != null)
            {
                try
                {
                    gameConfig = config.ToConfig();
                }
                catch (ArgumentException exception)
                {
                    Debug.LogError("Oyun ayarları geçersiz; GDD'deki varsayılanlar kullanılıyor. " + exception.Message, config);
                }
            }
            // Gezegen boyu seviyeden (Ege'nin kararı, 2026-11-19: üç gezegen üç seviye); destesi boya göre.
            // İlk küçük gezegen (2026-11-25): cömert deste, Line yok (LevelProgress.ConfigFor).
            return LevelProgress.ConfigFor(gameConfig, level);
        }

        // ---------- Kayıt ve devam (Ege, 2026-11-29: "Save and Continue") ----------

        private IReadOnlyList<int> _replay;
        private int _level;
        private SavedGame _saved;
        private bool _savedChecked;

        /// <summary>
        /// Yarım kalan oyunun saklandığı yer. Atanmazsa yalnızca oyun çalışırken PlayerPrefs kullanılır; editör testleri
        /// kayıt yazmaz.
        /// </summary>
        public ISavedGameStore SavedGames { get; set; }

        private ISavedGameStore SaveStore => SavedGames ?? (Application.isPlaying ? _prefsSaves ?? (_prefsSaves = new PlayerPrefsSavedGameStore()) : null);

        private ISavedGameStore _prefsSaves;

        /// <summary>Bu oyun kayıttan devam ettirildi (dersler başlamaz).</summary>
        public bool IsContinued { get; private set; }

        /// <summary>
        /// Devam ettirilebilecek kayıt; yoksa null. İlk soruşta okunur ve denenir: kural sürümü ya da açık seviyeler
        /// uymuyorsa ya da eylemler oynanamıyorsa kayıt silinir.
        /// </summary>
        public SavedGame Saved
        {
            get
            {
                if (!_savedChecked)
                {
                    _savedChecked = true;
                    _saved = LoadValidSave();
                }
                return _saved;
            }
        }

        /// <summary>Devam ettirilebilecek bir oyun var mı.</summary>
        public bool HasSavedGame => Saved != null;

        private SavedGame LoadValidSave()
        {
            ISavedGameStore store = SaveStore;
            if (store == null)
            {
                return null;
            }
            if (!SavedGame.TryParse(store.Load(), out SavedGame saved))
            {
                return null;
            }
            bool valid = saved.RulesVersion == GameConfig.RulesVersion && LevelProgress.Current.IsUnlocked(saved.Level);
            if (valid)
            {
                PlacementSession test = PlacementSession.ForGame(LevelConfig(saved.Level), saved.Seed);
                valid = test.Replay(saved.Actions) && !test.IsOver && test.Map.Count == saved.Covered;
            }
            if (!valid)
            {
                store.Clear(); // eski kurallar ya da bozuk kayıt: sessizce bırakılır
                return null;
            }
            return saved;
        }

        /// <summary>
        /// Kaydedilmiş oyunu kurar: seviye seçilir, aynı tohumla oturum açılır ve eylemler yeniden oynanır; kamera son
        /// konan karoya bakar. Kayıt yoksa false.
        /// </summary>
        public bool TryContinue()
        {
            SavedGame saved = Saved;
            if (saved == null)
            {
                return false;
            }
            if (saved.Daily == 0)
            {
                LevelProgress.Current.Select(saved.Level); // günlük oyun seçili seviyeyi değiştirmez
            }
            DailyDay = saved.Daily;
            seed = saved.Seed;
            BeginLevel(saved.Level, saved.Actions);
            if (_session.Actions.Count != saved.Actions.Count)
            {
                ClearSavedGame(); // beklenmedik: doğrulanan kayıt oynanamadı; yeni oyun
                Begin(false);
            }
            GameAudio.PlayMusic(IsDaily ? Music.Ambient : Music.Game); // günlük oyun kendi sakin döngüsüyle sürer
            LogDeck();
            return true;
        }

        // Her eylemden sonra: gerçek, sürmekte olan ve yeniden kurulabilen oyun kaydedilir (tutorial oyunu değil).
        private void SaveProgress()
        {
            ISavedGameStore store = SaveStore;
            if (store == null || !_recordHighScore || _session == null || _session.IsOver || !_session.IsReplayable || IsChain)
            {
                return;
            }
            _saved = SavedGame.Of(_session, _level, seed, DailyDay);
            _savedChecked = true;
            store.Save(_saved.Serialize());
        }

        /// <summary>Kaydı siler (oyun bitti).</summary>
        public void ClearSavedGame()
        {
            SaveStore?.Clear();
            _saved = null;
            _savedChecked = true;
        }

        /// <summary>Verilen karo kaynağıyla yeni bir oturum başlatır ve haritayı çizer (gezegen verilmezse 96 hücre).</summary>
        public void Begin(ITileSource source, int freeSends = GameConfig.DefaultFreeSends,
            int energyPercent = GameConfig.DefaultEnergyPercent, QuestRules quests = null, Planet planet = null,
            int planetBonusPercent = GameConfig.DefaultPlanetBonusPercent, int holeNeighbors = CellMap.DefaultHoleNeighbors)
        {
            _mapView = GetComponent<MapView>();
            IsShowingDemo = false;
            // Işıldama eski sahnelerde (bileşen eklenmeden kurulmuş) da çalışsın: yoksa eklenir.
            _glow = GetComponent<EdgeGlowView>();
            if (_glow == null)
            {
                _glow = gameObject.AddComponent<EdgeGlowView>();
            }
            _energy = GetComponent<EnergyView>();
            if (_energy == null)
            {
                _energy = gameObject.AddComponent<EnergyView>();
            }
            _grid = GetComponent<PlanetGridView>();
            if (_grid == null)
            {
                _grid = gameObject.AddComponent<PlanetGridView>();
            }
            _questHighlight = GetComponent<QuestHighlightView>();
            if (_questHighlight == null)
            {
                _questHighlight = gameObject.AddComponent<QuestHighlightView>();
            }
            _questHighlight.Hide();
            _effects = GetComponent<MapEffects>();
            if (_effects == null)
            {
                _effects = gameObject.AddComponent<MapEffects>();
            }
            _effects.StopAll();
            LastWaveSeconds = 0f;
            LastCollapseSeconds = 0f;
            LastIntroSeconds = 0f;
            if (_session != null)
            {
                _session.GameEnded -= OnGameEnded;
                _session.MoveUndone -= OnMoveUndone;
                _session.MoveCompleted -= OnMoveCompleted;
                _session.HandSentToBottom -= OnHandSent;
            }
            _session = new PlacementSession(source, freeSends, energyPercent, quests, planet, planetBonusPercent, holeNeighbors);
            IsContinued = false;
            if (_replay != null)
            {
                _session.Replay(_replay); // kayıttan devam: olaylara abone olmadan (efekt ve ses çalmadan) yeniden oynanır
            }
            _lastPlacedCell = _session.LastPlacedCell;
            _session.GameEnded += OnGameEnded;
            // Haritanın görünümü yerleştirmeyi kim yaparsa yapsın olaydan yenilenir (gözden geçirme D3; geri alma gibi).
            _session.MoveCompleted += OnMoveCompleted;
            _session.HandSentToBottom += OnHandSent;
            // Görünüm, geri almayı kim çağırırsa çağırsın (tuş ya da düğme) olaydan yenilenir.
            _session.MoveUndone += OnMoveUndone;
            _lastGained = 0;
            _rewards.Reset();
            _bestFor = null;
            LastUnlockedLevel = 0;
            CompletedDemo = false;
            HasHighScoreResult = false;
            _recordHighScore = false; // özel kaynakla (test, QA, hata ayıklama) kurulan oyun rekora girmez
            _hasHover = false;
            _shownHover = true; // RefreshHand eli ve ışıldamayı mutlaka gizlesin (önceki oyunun eli açık kalmasın)
            InputEnabled = true;

            _mapView.Rebuild(_session.Map);
            _effects.Bind(_mapView, _session.Map);
            _energy.ReleaseResources(); // palet ya da boyut değiştiyse işaretler de yeniden üretilsin (MapView gibi)
            _energy.Refresh(_session.Map);
            RefreshSeams(_session.Map);
            _grid.Refresh(_session.Map);
            ShowStars();
            RefreshHighlight();
            RefreshHand();
            // Kamera gezegeni bilsin (Home bütün gezegeni gösterir) ve başlangıç karosuna karşıdan baksın.
            CameraController cameraController = viewCamera != null ? viewCamera.GetComponent<CameraController>() : null;
            if (cameraController != null)
            {
                cameraController.PlanetRadius = () => _mapView.PlanetRadius * transform.lossyScale.x;
                cameraController.LeftDragAllowed = screen => PointerBlocked == null || !PointerBlocked(screen);
                cameraController.IdleSpinDegreesPerSecond = 0f;
                if (_menuZoomed)
                {
                    viewCamera.orthographicSize = _playSize; // menünün uzak görünümünden oyun yakınlığına dön
                    _menuZoomed = false;
                }
                FitSmallPlanet(cameraController);
                cameraController.Face(transform.TransformDirection(_mapView.CellNormal(_lastPlacedCell))); // devamda son karo
                cameraController.RememberHome();
            }
            SessionStarted?.Invoke(_session);
        }

        /// <summary>Küçük gezegende açılış yakınlığı: gezegen bu kadar payla ekrana sığar (QA turu, 2026-11-25).</summary>
        public const float SmallPlanetFrame = 1.3f;

        private float _shrunkFrom; // küçük gezegen için yaklaşılmadan önceki yakınlık (büyük gezegene dönünce geri gelir)

        /// <summary>
        /// Küçük gezegen (18 hücre) oyun yakınlığında ekranın ortasında küçücük kalmasın: kamera gezegeni payıyla
        /// dolduracak kadar yaklaşır. Sonraki büyük gezegende önceki yakınlığa döner.
        /// </summary>
        private void FitSmallPlanet(CameraController cameraController)
        {
            float fit = CameraMath.PlanetFrameSize(_mapView.PlanetRadius * transform.lossyScale.x, viewCamera.aspect) * SmallPlanetFrame;
            if (_shrunkFrom > 0f && fit >= _shrunkFrom)
            {
                viewCamera.orthographicSize = _shrunkFrom;
                _shrunkFrom = 0f;
            }
            float target = Mathf.Max(cameraController.MinSize, fit);
            if (target < viewCamera.orthographicSize - 0.01f)
            {
                if (_shrunkFrom <= 0f)
                {
                    _shrunkFrom = viewCamera.orthographicSize;
                }
                viewCamera.orthographicSize = target;
            }
        }

        /// <summary>
        /// Oyun başı açılışı (Ege, 2026-11-18): kamera uzaktan başlangıç görünümüne süzülür, başlangıç karosu gökten sekerek
        /// iner; arayüz ardından kenarlardan kayarak gelir (HudView). Animasyonlar kapalıysa bir şey yapmaz.
        /// </summary>
        public void PlayIntro()
        {
            if (!Application.isPlaying || !GameSettings.Current.Animations || _effects == null)
            {
                LastIntroSeconds = 0f;
                return;
            }
            CameraController cameraController = viewCamera != null ? viewCamera.GetComponent<CameraController>() : null;
            float swoop = cameraController != null ? cameraController.PlayIntro() : 0f;
            // Bütün gezegen görünürken başlangıç karosu iner (2026-12-09); indiği an halka ve dalga yayılır, sonra kamera yaklaşır.
            float dropDelay = IntroDropDelay;
            float landed = _effects.PlayDrop(_session.Map.StartCell, dropDelay);
            GameAudio.PlayDelayed(Sound.IntroLand, dropDelay + MapEffects.IntroDropSeconds * MapEffects.FirstBounceAt);
            _effects.PlayPlace(_session.Map.StartCell, dropDelay + MapEffects.IntroDropSeconds * MapEffects.FirstBounceAt,
                MapEffects.IntroBurstScale);
            LastIntroSeconds = Mathf.Max(swoop, landed);
        }

        // Gezegenin çevresindeki yıldızlar (bir kez üretilir).
        private void ShowStars()
        {
            var stars = GetComponent<StarfieldView>();
            if (stars == null)
            {
                stars = gameObject.AddComponent<StarfieldView>();
            }
            stars.Show(_mapView.TileMaterial);
        }

        /// <summary>Başlangıç karosunun inişe başlamadan önce beklediği süre (kamera süzülürken).</summary>
        public const float IntroDropDelay = 0.35f;

        /// <summary>Ana menünün arkasında örnek harita gösteriliyor mu (Oyna yeni oyun başlatır).</summary>
        public bool IsShowingDemo { get; private set; }

        /// <summary>Ana menünün arkasındaki gezegenin dönme hızı (derece/saniye).</summary>
        public const float MenuSpinDegreesPerSecond = 2f; // hareket hastalığı turu (2026-11-26): 5 → 2

        /// <summary>Örnek haritanın tohumu ve karo sayısı (ana menü arka planı).</summary>
        public const int DemoSeed = 20261117;
        public const int DemoTiles = 60;

        /// <summary>
        /// Ana menünün arkasına örnek bir koloni çizer (menü cilası): sabit tohumlu bir deste, uyum arayan basit bir oyuncuyla
        /// <see cref="DemoTiles"/> karo oynanır. Oyun oturumu değişmez; girdi menüde zaten kapalıdır. <see cref="Begin()"/>
        /// gerçek oyunun haritasını yeniden çizer.
        /// </summary>
        public void ShowMenuDemo()
        {
            if (_mapView == null)
            {
                _mapView = GetComponent<MapView>();
            }
            // Ayarlardaki gezegen boyunda; büyük gezegende karo sayısı hücreyle orantılı (koloni aynı oranda kaplasın).
            if (!IsChain && !IsDaily)
            {
                ApplyTheme(PlanetChain.ThemeOfLevel(LevelProgress.Current.Selected)); // menüde seçilen gezegenin rengi
            }
            int size = LevelProgress.Current.SelectedPlanetSize;
            int tiles = DemoTiles * Planet.CellCountFor(size) / Planet.CellCountFor(Planet.DefaultSize);
            GameConfig demoConfig = GameConfig.Default.WithPlanet(size, tiles + 20);
            CellMap map = BuildDemoMap(LevelProgress.HasLines(LevelProgress.Current.Selected) ? demoConfig : demoConfig.WithoutLines(), DemoSeed, tiles);
            _mapView.Rebuild(map);
            if (_energy != null)
            {
                _energy.Refresh(map);
            }
            RefreshSeams(map);
            if (_grid == null)
            {
                _grid = GetComponent<PlanetGridView>();
            }
            if (_grid == null)
            {
                _grid = gameObject.AddComponent<PlanetGridView>();
            }
            _grid.Refresh(map);
            ShowStars();
            // Menünün arkasında bütün gezegen görünür ve yavaşça döner.
            CameraController menuCamera = viewCamera != null ? viewCamera.GetComponent<CameraController>() : null;
            if (menuCamera != null)
            {
                menuCamera.PlanetRadius = () => _mapView.PlanetRadius * transform.lossyScale.x;
                menuCamera.Face(transform.TransformDirection(_mapView.CellNormal(map.StartCell)) + Vector3.up * 0.6f);
                if (!_menuZoomed)
                {
                    _playSize = viewCamera.orthographicSize;
                    _menuZoomed = true;
                }
                viewCamera.orthographicSize = CameraMath.PlanetFrameSize(_mapView.PlanetRadius * transform.lossyScale.x, viewCamera.aspect) * 1.05f;
                menuCamera.ApplyOrbit(); // eğik kamerada uzaklık boyuta bağlı
                menuCamera.IdleSpinDegreesPerSecond = MenuSpinDegreesPerSecond;
            }
            if (highlight != null)
            {
                highlight.Show(map);
            }
            _hasHover = false;
            RefreshHand();
            IsShowingDemo = true;
        }

        /// <summary>Örnek harita: her karo, komşularıyla en çok kenarı uyan yere (eşitlikte ilk sıradaki) konur.</summary>
        public static CellMap BuildDemoMap(GameConfig config, int seed, int tiles)
        {
            PlacementSession demo = PlacementSession.ForGame(config, seed);
            var fits = new EdgeFit[CellEdges.Count];
            for (int move = 0; move < tiles && demo.HasHand && !demo.IsOver; move++)
            {
                CellCoord bestCell = default;
                int bestRotation = -1, bestMatches = -1;
                CellCoord[] frontier = demo.Map.GetFrontierSorted();
                for (int rotation = 0; rotation < CellEdges.Count; rotation++)
                {
                    foreach (CellCoord cell in frontier)
                    {
                        if (demo.CheckHand(cell) != PlacementResult.Ok)
                        {
                            continue;
                        }
                        demo.Map.GetEdgeFits(cell, demo.Hand, fits);
                        int matches = 0;
                        foreach (EdgeFit fit in fits)
                        {
                            matches += fit == EdgeFit.Match ? 1 : 0;
                        }
                        if (matches > bestMatches)
                        {
                            bestMatches = matches;
                            bestCell = cell;
                            bestRotation = demo.HandRotation;
                        }
                    }
                    demo.RotateHandClockwise();
                }
                if (bestRotation < 0)
                {
                    if (!demo.TrySendHandToBottom())
                    {
                        break;
                    }
                    continue;
                }
                while (demo.HandRotation != bestRotation)
                {
                    demo.RotateHandClockwise();
                }
                demo.TryPlaceHand(bestCell);
            }
            return demo.Map;
        }

        /// <summary>
        /// En yüksek skorun saklandığı yer (Backlog M4-3). Atanmazsa yalnızca oyun çalışırken PlayerPrefs kullanılır;
        /// editör testleri kayıt yazmaz.
        /// </summary>
        public IHighScoreStore HighScores { get; set; }

        /// <summary>Son biten oyunun rekor sonucu; oyun bitmeden ya da kayıt yokken HasResult false.</summary>
        public HighScoreResult LastHighScore { get; private set; }

        /// <summary>Son biten oyunun rekor tablosundaki sırası (1–10); tabloya girmediyse ya da kayıt yoksa 0.</summary>
        public int LastRank { get; private set; }

        /// <summary>Rekorların okunacağı yer: atanmışsa o, oyun çalışırken PlayerPrefs; editör testlerinde null.</summary>
        public IHighScoreStore HighScoreStoreForDisplay => HighScores ?? (Application.isPlaying ? new PlayerPrefsHighScoreStore() : null);

        /// <summary>Son biten oyunun rekor sonucu var mı.</summary>
        public bool HasHighScoreResult { get; private set; }

        /// <summary>Destenin tohumu (rekorla birlikte saklanır).</summary>
        public int Seed => seed;

        /// <summary>Son biten oyun bir seviyenin kilidini açtıysa o seviye; yoksa 0.</summary>
        public int LastUnlockedLevel { get; private set; }

        /// <summary>Son biten oyun demonun son seviyesini tamamen kapladı mı ("End of demo" ekranı).</summary>
        public bool CompletedDemo { get; private set; }

        /// <summary>Son biten oyunun yeni kazandırdığı başarımlar.</summary>
        public IReadOnlyList<Achievement> LastAchievements => _lastAchievements;

        private readonly List<Achievement> _lastAchievements = new List<Achievement>();

        private void OnGameEnded(int score)
        {
            _lastAchievements.Clear();
            HandleGameEnded(score);
            if (_recordHighScore && _session != null)
            {
                // Başarımlar (Ege, 2026-12-07): yalnızca gerçek oyunlar.
                int stars = 0;
                foreach (CellCoord cell in _session.Map.OccupiedCells)
                {
                    stars += _session.Map.IsAdaptive(cell) ? 1 : 0;
                }
                var stats = new GameStats(LevelProgress.LevelOf(_session.Map.Planet.Size), _session.Map.IsFull, score,
                    _session.Quests != null ? _session.Quests.CompletedCount : 0, _session.PerfectCount, stars,
                    ScoreRules.LongestRail(_session.Map), HasDailyResult ? LastDaily.Streak : 0,
                    IsChain ? ChainStage + (ChainCleared ? 1 : 0) : 0);
                _lastAchievements.AddRange(AchievementBook.Current.Unlock(stats));
                PlayerStats.Current.Record(stats, _session.PlacedCount, HudView.BiggestPatch(_session.Map)); // istatistik sayfası
                if (_lastAchievements.Count > 0)
                {
                    GameAudio.PlayDelayed(Sound.Milestone, DropSeconds + 0.8f);
                }
            }
        }

        private void HandleGameEnded(int score)
        {
            // Oyun sonu (Ege, 2026-11-18): son karodan yayılan çöküş dalgası; gezegen tamamen kaplandıysa onun yerine kutlama:
            // büyük halka ve bütün gezegenden geçen dalga (2026-11-19). Kamera uzaklaşıp bütün gezegeni gösterir; oyun sonu
            // kutusu ardından iner (HudView).
            bool full = _session.Map.IsFull;
            LastCollapseSeconds = _effects == null ? 0f : full
                ? Mathf.Max(_effects.PlayPlace(_lastPlacedCell, DropSeconds, MapEffects.IntroBurstScale),
                    _effects.PlayWave(_lastPlacedCell, DropSeconds))
                : _effects.PlayCollapse(_lastPlacedCell, DropSeconds);
            CameraController cameraController = viewCamera != null ? viewCamera.GetComponent<CameraController>() : null;
            if (cameraController != null && Application.isPlaying)
            {
                cameraController.FlyHome();
            }
            LastUnlockedLevel = 0;
            CompletedDemo = false;
            HasDailyResult = false;
            HasChainResult = false;
            if (_recordHighScore)
            {
                ClearSavedGame(); // biten oyun devam ettirilmez
            }
            if (IsChain && _recordHighScore)
            {
                // Gezegen zinciri: kaplandıysa sıradaki gezegen bekler; deste bittiyse zincir biter ve toplam rekora yazılır.
                HasHighScoreResult = false;
                ChainCleared = full;
                if (!full)
                {
                    IHighScoreStore chainStore = ChainScoreStore;
                    if (chainStore != null)
                    {
                        LastChainResult = HighScoreResult.Submit(chainStore, ChainTotal, _chainSeed);
                        HasChainResult = true;
                    }
                }
                GameAudio.PlayDelayed(full ? Sound.PlanetComplete : Sound.GameOver, DropSeconds + 0.1f);
                _hasHover = false;
                RefreshHighlight();
                RefreshHand();
                return;
            }
            if (IsDaily && _recordHighScore)
            {
                // Günlük gezegen: yalnızca günün kaydına yazılır; kilit açmaz, rekor tablosuna girmez.
                LastDaily = DailyRecord.Current.Submit(DailyDay, score);
                HasDailyResult = true;
                HasHighScoreResult = false;
                GameAudio.PlayDelayed(full ? Sound.PlanetComplete : Sound.GameOver, DropSeconds + 0.1f);
                _hasHover = false;
                RefreshHighlight();
                RefreshHand();
                return;
            }
            if (full && _recordHighScore)
            {
                // Seviye (Ege'nin kararı, 2026-11-19): gezegeni tamamen kaplamak sıradaki seviyenin kilidini açar. Demoda
                // (2026-11-20) son demo seviyesini kaplamak "End of demo" tebriğini getirir.
                int level = LevelProgress.LevelOf(_session.Map.Planet.Size);
                LastUnlockedLevel = LevelProgress.Current.Complete(level);
                CompletedDemo = LevelProgress.IsDemo && level == LevelProgress.DemoLevels;
            }
            GameAudio.PlayDelayed(full ? Sound.PlanetComplete : Sound.GameOver, DropSeconds + 0.1f);
            if (LastUnlockedLevel > 0 || CompletedDemo)
            {
                GameAudio.PlayDelayed(Sound.LevelUnlocked, DropSeconds + 1.3f);
            }
            IHighScoreStore store = HighScores ?? (Application.isPlaying && _recordHighScore ? new PlayerPrefsHighScoreStore(_session.Map.Planet.Size) : null);
            if (store != null)
            {
                // Tablo, en yüksek skor yazılmadan önce okunur: eski tek rekoru tabloya taşıyan depo, bu oyunun skorunu
                // "eski rekor" sanıp iki kez yazmasın (konsey, menü turu).
                var tableStore = store as IHighScoreTableStore;
                var table = tableStore?.LoadTable();
                LastHighScore = HighScoreResult.Submit(store, score, seed);
                HasHighScoreResult = true;
                LastRank = 0;
                if (tableStore != null)
                {
                    // Rekor tablosu (ana menü Rekorlar ekranı): ilk 10'a girdiyse sırası.
                    LastRank = HighScoreTable.Insert(table, new HighScoreEntry(score, seed, _session.PlacedCount,
                        DateTime.Now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)));
                    if (LastRank > 0)
                    {
                        tableStore.SaveTable(table);
                    }
                }
            }
            _hasHover = false;
            RefreshHighlight();
            RefreshHand();
            if (Application.isPlaying)
            {
                Debug.Log("Oyun bitti. Skor: " + score + ".", this);
            }
        }

        private void Start()
        {
            if (_session == null)
            {
                Begin(!StartsInMenu);
            }
            if (viewCamera == null)
            {
                Debug.LogWarning("PlacementController'a kamera atanmamış; fare girdisi okunamaz.", this);
            }
        }

        private static readonly int ShimmerId = Shader.PropertyToID("_GlobeShimmer");

        private void Update()
        {
            Shader.SetGlobalFloat(ShimmerId, GameSettings.Current.AmbientMotion ? 1f : 0f); // karolar arası ışıkta parıltı
            if (_session == null)
            {
                return;
            }

            // Kısayollar: arayüz bağlıysa onları HudView işler; değilse (arayüzsüz sahne) R ve Z burada, aynı kurallarla.
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && !ShortcutsHandledByHud)
            {
                FlowAction shortcut = GameFlow.Decide(false, false, keyboard.rKey.wasPressedThisFrame,
                    keyboard.zKey.wasPressedThisFrame, !InputEnabled, _session.IsOver);
                if (shortcut == FlowAction.NewGame)
                {
                    Begin();
                    return;
                }
                if (shortcut == FlowAction.Undo)
                {
                    Undo();
                }
            }

            Mouse mouse = Mouse.current;
            if (!InputEnabled || _session.IsOver)
            {
                ClearHover();
                _pressOnMap = false; // menü açıkken başlayan basış, menü kapanınca bırakılsa da karo koymaz
                return;
            }

            // Döndürme iki yönde (UX turu): Q saat yönünün tersine, E saat yönüne; Shift + tekerlek de döndürür
            // (tekerlek yukarı: saat yönü). Sağ tık saat yönüne döndürmeye devam eder.
            Vector2 wheel = mouse != null ? mouse.scroll.ReadValue() : Vector2.zero;
            bool shift = keyboard != null && (keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed);
            int wheelSteps = RotationInput.AccumulateWheel(ref _wheelRotation,
                !RotationInput.WheelZooms(shift, GameSettings.Current.WheelRotates), wheel.y, wheel.x);
            if (keyboard != null && keyboard.cKey.wasPressedThisFrame)
            {
                CenterOnLastTile(); // C: son karoya dön
            }
            // Klavyeyle oynama (QoL, Ege 2026-12-08): Tab / Shift+Tab sıradaki boş yere, Enter ya da Boşluk koyar.
            if (keyboard != null && keyboard.tabKey.wasPressedThisFrame)
            {
                AimWithKeyboard(shift ? -1 : 1);
                _keyboardAimMouse = mouse != null ? mouse.position.ReadValue() : Vector2.zero;
            }
            else if (keyboard != null && _keyboardAim && _hasHover && (keyboard.enterKey.wasPressedThisFrame
                || keyboard.numpadEnterKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame))
            {
                PlaceAtHover();
            }
            int turn = RotationInput.Decide(keyboard != null && keyboard.qKey.wasPressedThisFrame,
                keyboard != null && keyboard.eKey.wasPressedThisFrame, wheelSteps);
            if (turn != 0)
            {
                RotateHand(turn);
            }
            PointerFrame pointer = PointerInput.Current;
            if (pointer.IsTouch)
            {
                UpdateTouch(pointer);
                return;
            }
            if (mouse == null || !PointerInput.MouseActive)
            {
                return; // dokunmatikte fare yok sayılır: dokunuşla seçilen el yerinde kalır
            }

            Vector2 screen = mouse.position.ReadValue();
            // Klavyeyle seçilen yer, fare oynayana kadar kalır (fare her karede eli kendi hücresine çekmesin).
            bool keyboardHold = _keyboardAim && !PointerRules.HasMovedEnough(screen, _keyboardAimMouse, rearmPixels);
            _keyboardAim = keyboardHold;
            // Öğreticide kamera hücreye döndüyse el o hücrede kalır: gezegen kayarken imlecin altındaki hücre değişse de
            // karo yerinde durur, tıklayınca oraya konur. Fare oynayınca normal izlemeye döner.
            _faceHold = _faceHold && !PointerRules.HasMovedEnough(screen, _faceHoldMouse, rearmPixels);
            keyboardHold |= _faceHold;
            bool blocked = PointerBlocked != null && PointerBlocked(screen);
            if (mouse.leftButton.wasPressedThisFrame)
            {
                // Basış düğmenin üstündeyse (ör. Play) bırakış haritaya düşse de karo konmaz (QA turu, 2026-11-26).
                _pressOnMap = !blocked;
            }
            if (blocked)
            {
                if (!keyboardHold)
                {
                    ClearHover();
                }
                return;
            }
            if (keyboardHold)
            {
                // el klavyenin seçtiği yerde kalır
            }
            else if (TryScreenToMapPoint(screen, out Vec3 point))
            {
                HoverAt(point);
            }
            else
            {
                ClearHover();
            }

            // Yanlışlıkla çift yerleştirmeyi önler: yeni karo, imleç oynamadan konamaz. Süreye bağlı değildir.
            if (!_armed && PointerRules.HasMovedEnough(screen, _lastPlacementScreen, rearmPixels))
            {
                _armed = true;
            }

            // Sol tuş: bırakınca karo konur; basılıyken sürüklenirse gezegen döner (CameraController), karo konmaz.
            if (mouse.leftButton.wasPressedThisFrame)
            {
                _leftPress = screen;
                _leftDragged = false;
            }
            if (mouse.leftButton.isPressed && !PointerRules.IsClick(_leftPress, screen))
            {
                _leftDragged = true;
            }
            PointerAction action = PointerRules.Decide(mouse.rightButton.wasPressedThisFrame,
                mouse.leftButton.wasReleasedThisFrame && !_leftDragged && _pressOnMap, mouse.middleButton.isPressed, _armed);
            if (action == PointerAction.Rotate)
            {
                RotateHand();
            }
            else if (action == PointerAction.Place && PlaceAtHover())
            {
                _armed = false;
                _lastPlacementScreen = screen;
            }
            UpdateFaceHover(screen, mouse.leftButton.isPressed || mouse.rightButton.isPressed || mouse.middleButton.isPressed);
        }

        /// <summary>
        /// Öğretici açıkken true (HudView verir): fare bir boş hücrede durunca kamera o hücreye tam karşıdan döner (Ege,
        /// 2026-12-09: "koyuyor olduğum karoyu tamamen karşıdan görmeliyim"). Dokunmatikte yok: dönen gezegende ikinci
        /// dokunuş aynı hücreye denk gelmezdi.
        /// </summary>
        public bool FaceRestingHover { get; set; }

        /// <summary>Hücre bu açıdan (derece) daha az eğikse kamera dönmez: küçük kıpırtılar olmasın.</summary>
        public const float FaceSkipDegrees = 6f;

        private readonly HoverRest _hoverRest = new HoverRest();
        private bool _faceHold;
        private Vector2 _faceHoldMouse;
        private CellCoord? _facedHover;

        /// <summary>Öğreticide kameranın en son döndüğü (karonun konacağı) hücre; testler için.</summary>
        public CellCoord? FacedHoverCell => _facedHover;

        private void UpdateFaceHover(Vector2 screen, bool buttonDown)
        {
            if (!FaceRestingHover)
            {
                _faceHold = false;
                _facedHover = null;
                return;
            }
            CameraController cameraController = viewCamera != null ? viewCamera.GetComponent<CameraController>() : null;
            float turned = cameraController != null ? cameraController.LastUserTurnTime : -1f;
            if (!_hoverRest.Step(Time.unscaledTime, screen, buttonDown, turned) || !_hasHover
                || (cameraController != null && cameraController.IsPlayingIntro))
            {
                return;
            }
            FaceHoverCell(_hoverCell, screen);
        }

        /// <summary>Kamerayı elin hücresine tam karşıdan çevirir ve eli orada tutar (fare oynayana dek).</summary>
        public void FaceHoverCell(CellCoord cell, Vector2 mouse)
        {
            _facedHover = cell;
            if (viewCamera == null || _mapView == null)
            {
                return;
            }
            CameraController cameraController = viewCamera.GetComponent<CameraController>();
            if (cameraController != null
                && cameraController.DegreesFromFace(transform.TransformDirection(_mapView.CellNormal(cell))) < FaceSkipDegrees)
            {
                return;
            }
            _faceHold = true;
            _faceHoldMouse = mouse;
            FocusOn(cell);
        }

        private Vector2 _touchStart;
        private bool _touchMoved;
        private bool _touchOnMap;

        /// <summary>
        /// Dokunarak oynama (mobil, Ege 2026-12-07): ilk dokunuş karoyu hücrenin üstüne getirir (önizleme ve el görünür),
        /// aynı hücreye ikinci dokunuş koyar; başka hücreye dokunmak eli oraya taşır. Sürükleme ve iki parmak gezegeni
        /// çevirir ya da yakınlaştırır (CameraController), karo koymaz. Döndürme arayüzdeki Rotate düğmesiyle.
        /// </summary>
        public void HandleTap(Vector2 screen)
        {
            if (_session == null || !InputEnabled || _session.IsOver || !TryScreenToMapPoint(screen, out Vec3 point))
            {
                return;
            }
            bool had = _hasHover;
            CellCoord before = _hoverCell;
            HoverAt(point);
            if (had && _hasHover && _hoverCell == before && PlaceAtHover())
            {
                _armed = true; // dokunmada imleç yok: yeni karo bir sonraki dokunuşla gelir
            }
        }

        private void UpdateTouch(PointerFrame pointer)
        {
            bool blocked = PointerBlocked != null && PointerBlocked(pointer.Position);
            if (pointer.WasPressed)
            {
                _touchStart = pointer.Position;
                _touchMoved = false;
                _touchOnMap = !blocked;
            }
            if (pointer.TouchCount > 1 || (pointer.Pressed && !PointerRules.IsClick(_touchStart, pointer.Position)))
            {
                _touchMoved = true;
            }
            if (pointer.WasReleased && !_touchMoved && _touchOnMap && !blocked)
            {
                HandleTap(pointer.Position);
            }
        }

        /// <summary>
        /// Eldeki karoyu, gezegen yüzeyindeki noktaya (harita nesnesinin yerel uzayında) en yakın konulabilir hücrenin
        /// üstüne taşır.
        /// </summary>
        public void HoverAt(Vec3 mapPoint)
        {
            RequireSession();
            // Deste bitince elde karo yoktur; el gösterilmez ve tıklama karo koymaz.
            // Görünen hücre seçilir; dolu hücrenin üstünde en yakın sınır hücresine yapışılır.
            // Şu anki hücre yapışkan: iki hücrenin sınırında el gidip gelmez (UX turu, 2026-12-09).
            _hasHover = _session.HasHand && FrontierPicker.TryNearestSticky(_session.Map, _mapView.Layout, mapPoint,
                snapDistance * _mapView.HexSize, _hasHover, _hoverCell, HoverStickiness * _mapView.HexSize, out _hoverCell);
            // İmlecin tam altındaki dolu hücre (bölge bilgisi etiketi, QoL 2026-12-08).
            _hasPointerTile = _mapView.Layout.TryWorldToCell(mapPoint, out _pointerTile) && _session.Map.TryGetTile(_pointerTile, out _);
            RefreshHand();
        }

        private bool _hasPointerTile;
        private CellCoord _pointerTile;

        /// <summary>İmleç (ya da son dokunuş) konmuş bir karonun üstünde mi.</summary>
        public bool HasPointerTile => _hasPointerTile && _session != null && !_session.IsOver;

        /// <summary>İmlecin altındaki konmuş karonun hücresi (<see cref="HasPointerTile"/> doğruysa).</summary>
        public CellCoord PointerTile => _pointerTile;

        /// <summary>Eldeki karoyu hücrenin üstüne taşır (sınır hücresi değilse el gizlenir).</summary>
        public void HoverCellDirect(CellCoord cell)
        {
            RequireSession();
            _hoverCell = cell;
            _hasHover = _session.HasHand && _session.Map.IsFrontier(cell);
            RefreshHand();
        }

        /// <summary>Eldeki karoyu gizler (imleç haritayı göstermiyor).</summary>
        public void ClearHover()
        {
            _hasPointerTile = false;
            if (_hasHover)
            {
                // El hep görünsün (QoL, Ege 2026-12-07): imleç gezegenden çıkınca karo son hücrede park eder. Tıklama ve
                // önizleme yine kapalıdır (_hasHover false); park yalnızca görünüş.
                _parked = true;
                _hasHover = false;
                RefreshHand();
            }
        }

        private bool _parked;
        private bool _shownParked;

        /// <summary>El, imleç gezegende değilken son hücrede park etmiş görünüyor mu.</summary>
        public bool IsHandParked => _shownParked && _handObject != null && _handObject.activeSelf;

        /// <summary>Eldeki karoyu saat yönünde 60° döndürür.</summary>
        public void RotateHand()
        {
            RotateHand(1);
        }

        /// <summary>Eldeki karoyu döndürür: pozitif saat yönüne, negatif tersine, 60°'lik adım sayısı kadar.</summary>
        public void RotateHand(int steps)
        {
            RequireSession();
            if (steps == 0 || !_session.HasHand)
            {
                return;
            }
            for (int i = 0; i < Math.Abs(steps); i++)
            {
                if (steps > 0)
                {
                    _session.RotateHandClockwise();
                }
                else
                {
                    _session.RotateHandCounterClockwise();
                }
            }
            GameAudio.Play(Sound.Rotate);
            if (Application.isPlaying && GameSettings.Current.Animations)
            {
                // Kahire beşgeni dönmez (dönme simetrisi yok): semboller kenar boyunca yeni yerlerine kayar (Ege'nin
                // beğendiği prototip, 2026-11-19). Üst üste basışlar birikir.
                bool sliding = _slideSteps != 0 && Time.unscaledTime - _slideStart < SlideSeconds;
                _slideSteps = Mathf.Clamp((sliding ? _slideSteps : 0) + steps, -2, 2);
                _slideStart = Time.unscaledTime;
            }
            RefreshHighlight(); // kapalı hücreler dönüşe göre değişir
            RefreshHand();
        }

        // Yumuşak hareket yalnızca oyun çalışırken ve animasyonlar açıkken (testler ve "Animations off" anında görür).
        private static bool Smooth => Application.isPlaying && GameSettings.Current.Animations;

        private float CurrentSpin()
        {
            return _spinFrom * ViewEasing.Remaining(Time.unscaledTime - _spinStart, SpinSeconds);
        }

        /// <summary>Süzülen elin <paramref name="time"/> anındaki yükselişi (karo boyuna oranla, 0..2×FloatBob); animasyon kapalıysa 0.</summary>
        public static float FloatOffset(float time)
        {
            if (!Application.isPlaying || !GameSettings.Current.AmbientMotion)
            {
                return 0f; // Reduce motion: el yerinde, sallanmadan durur (yine küçük ve havada)
            }
            return FloatBob * (1f + Mathf.Sin(time * 2f * Mathf.PI / FloatSeconds));
        }

        private void LateUpdate()
        {
            UpdateSlide();
            if (_handObject != null)
            {
                float spin = _spinFrom == 0f ? 0f : CurrentSpin();
                if (spin == 0f)
                {
                    _spinFrom = 0f;
                }
                if (_handObject.activeSelf)
                {
                    // Hedef: hücrenin üstünde süzülen yer (park eden el de kendi hücresinin dönüşüyle durur).
                    Vector3 position = _handRest + _handNormal * ((_hasHover ? FloatOffset(Time.unscaledTime) : 0f) * _mapView.HexSize);
                    Quaternion rotation = _handTargetRot * Quaternion.Euler(0f, spin, 0f);
                    if (Smooth)
                    {
                        _glide.Step(position, rotation, _handTargetScale, Mathf.Min(Time.unscaledDeltaTime, 0.1f), GameSettings.Current.AmbientMotion);
                        position = _glide.Position;
                        rotation = _glide.Rotation;
                    }
                    // Döndürünce karo hafifçe nefes alır (küçülüp geri gelir): sembollerin kayması bir dokunuşla hissedilir.
                    float scale = (Smooth ? _glide.Scale : _handTargetScale) * (Smooth ? MotionFeel.BreathScale(Time.unscaledTime - _slideStart) : 1f);
                    _handObject.transform.localPosition = position;
                    _handObject.transform.localRotation = rotation;
                    _handObject.transform.localScale = new Vector3(scale, scale, scale);
                }
            }
            if (_dropObject != null)
            {
                // Düşüş ivmelenir (yerçekimi), oturunca karo hafifçe basılıp toparlanır (UX turu, 2026-12-09).
                float age = Time.unscaledTime - _dropStart;
                float left = LandFeel.FallLeft(age / DropSeconds);
                Vector2 squash = LandFeel.Squash(age - DropSeconds);
                _dropObject.transform.localPosition = _dropRest + _dropNormal * (_dropHeight * left);
                Vector3 size = Vector3.LerpUnclamped(_dropScale, _dropScale * FloatingHandScale, left); // süzülen boydan tam boya
                _dropObject.transform.localScale = new Vector3(size.x * squash.x, size.y * squash.y, size.z * squash.x);
                if (age >= DropSeconds + LandFeel.SettleSeconds)
                {
                    FinishDrop();
                }
            }
        }

        // Kayan döndürme: süre boyunca elin mesh'i her karede ara konumla yeniden üretilir (tek karo; ucuz).
        private void UpdateSlide()
        {
            if (_slideSteps == 0)
            {
                return;
            }
            float u = (Time.unscaledTime - _slideStart) / SlideSeconds;
            if (u >= 1f || (_session != null && _session.HasHand && _session.Hand.IsAdaptive) || !_hasHover || _handObject == null || !_handObject.activeSelf || _session == null || !_session.HasHand)
            {
                EndSlide();
                return;
            }
            ViewObjects.Destroy(_slideMesh);
            _slideMesh = TileMeshBuilder.BuildSlidingMesh(_session.Hand, _mapView.Palette, _mapView.ShapeOf(_hoverCell),
                _slideSteps, MotionFeel.SlideEase(1, u)); // yavaş başlar, yavaş biter
            _handFilter.sharedMesh = _slideMesh;
        }

        private void EndSlide()
        {
            if (_slideSteps == 0 && _slideMesh == null)
            {
                return;
            }
            _slideSteps = 0;
            if (_handFilter != null && _handFilter.sharedMesh == _slideMesh && _session != null && _session.HasHand && _hasHover)
            {
                _handFilter.sharedMesh = _mapView.GetTileMesh(_session.Map.AdaptedTile(_hoverCell, _session.Hand), _hoverCell);
            }
            ViewObjects.Destroy(_slideMesh);
            _slideMesh = null;
        }

        // Konan karo elin yüksekliğinden yerine iner (yalnızca oyun çalışırken; testler anında yerinde görür).
        private void StartDrop(CellCoord cell)
        {
            FinishDrop();
            if (!Application.isPlaying || !GameSettings.Current.Animations || !_mapView.TryGetTileObject(cell, out GameObject tileObject))
            {
                return;
            }
            _dropObject = tileObject;
            _dropRest = tileObject.transform.localPosition;
            _dropScale = tileObject.transform.localScale;
            tileObject.transform.localScale = _dropScale * FloatingHandScale;
            _dropNormal = _mapView.CellNormal(cell);
            _dropHeight = handLift * _mapView.HexSize;
            _dropStart = Time.unscaledTime;
            tileObject.transform.localPosition = _dropRest + _dropNormal * _dropHeight;
        }

        private void FinishDrop()
        {
            if (_dropObject != null)
            {
                _dropObject.transform.localPosition = _dropRest;
                _dropObject.transform.localScale = _dropScale;
            }
            _dropObject = null;
        }

        /// <summary>
        /// Eldeki karoyu üstünde durduğu hücreye koyar. Yerleştiyse true döner; karo çizilir, vurgular
        /// yenilenir ve yeni karo ele gelir.
        /// </summary>
        public bool PlaceAtHover()
        {
            RequireSession();
            if (!_hasHover)
            {
                return false;
            }

            CellCoord cell = _hoverCell;
            _hoverRest.Spend(); // koyduktan sonra kamera, fare kımıldamadan yeni hücreye dönmesin
            _faceHold = false;
            PlacementResult result = _session.TryPlaceHand(cell);
            if (result != PlacementResult.Ok || !_session.Map.TryGetTile(cell, out Tile placed))
            {
                if (result == PlacementResult.TrackMismatch)
                {
                    GameAudio.Play(Sound.Blocked);
                }
                if (Application.isPlaying && result == PlacementResult.TrackMismatch)
                {
                    Debug.Log("Buraya konamaz: bir hat kenarı hat olmayan bir kenara bakıyor. Karoyu döndür.", this);
                }
                return false;
            }

            // Karo ve enerji işaretleri OnMoveCompleted'te çizildi.
            if (Application.isPlaying && _session.TilesGained > _lastGained)
            {
                Debug.Log("Kusursuz! Desteye +" + (_session.TilesGained - _lastGained) + " karo.", this);
            }
            _lastGained = _session.TilesGained;
            _hasHover = false; // hücre doldu; imleç bir sonraki karede yeniden yerleşir
            RefreshHighlight();
            RefreshHand();
            LogDeck();
            return true;
        }

        /// <summary>
        /// Son yerleştirmeyi geri alır (Backlog M1-6): karo haritadan kalkar, aynı dönüşüyle ele döner. Geri
        /// alınacak bir şey yoksa false (tek adım; oyun bitince geri alınamaz).
        /// </summary>
        public bool Undo()
        {
            RequireSession();
            return _session.TryUndo();
        }

        /// <summary>
        /// Eldeki karoyu destenin altına gönderir (Backlog M1-7). Gönderilemiyorsa (deste az, oyun bitti) false.
        /// </summary>
        public bool SendHandToBottom()
        {
            RequireSession();
            return _session.TrySendHandToBottom();
        }

        private void OnHandSent(SendReport report)
        {
            SaveProgress();
            GameAudio.Play(Sound.Skip);
            EndSlide();
            _hasHover = false; // yeni karo bir sonraki karede imlecin altına yeniden yerleşir
            _armed = true;
            RefreshHighlight(); // yeni karonun hat kenarlarına göre kapalı hücreler değişir
            RefreshHand();
            if (Application.isPlaying)
            {
                Debug.Log(report.Paid
                    ? "Karo alta gönderildi; bedel olarak desteden 1 karo çıktı."
                    : "Karo alta gönderildi. Kalan ücretsiz hak: " + _session.FreeSendsLeft + ".", this);
            }
            LogDeck();
        }

        /// <summary>Yıldız karonun parlamasının ölçeği (yerleştirme halkasına göre).</summary>
        public const float StarFlashScale = 0.75f;

        /// <summary>Son hamlede renk alan yıldız karolar (testler ve QA için).</summary>
        public IReadOnlyList<CellCoord> LastStarsColored => _starsColored;

        private readonly List<CellCoord> _starsColored = new List<CellCoord>();

        /// <summary>
        /// Yıldız karo anı (polish, Ege 2026-12-07): konan karonun yanındaki yıldızlar o kenarın rengini aldı; konan karo
        /// yıldızsa dolu komşularından renk aldı. Her renk alan yıldızda küçük bir halka, hepsine bir pırıltı sesi.
        /// </summary>
        public int PlayStarMoment(CellCoord placed)
        {
            _starsColored.Clear();
            if (_session == null)
            {
                return 0;
            }
            CellMap map = _session.Map;
            bool placedStar = map.IsAdaptive(placed);
            for (int e = 0; e < CellEdges.Count; e++)
            {
                CellCoord neighbor = placed.Neighbor((CellEdge)e);
                if (!map.IsOccupied(neighbor))
                {
                    continue;
                }
                if (map.IsAdaptive(neighbor) && !_starsColored.Contains(neighbor))
                {
                    _starsColored.Add(neighbor);
                }
                else if (placedStar && !_starsColored.Contains(placed))
                {
                    _starsColored.Add(placed);
                }
            }
            if (_starsColored.Count == 0)
            {
                return 0;
            }
            foreach (CellCoord star in _starsColored)
            {
                _effects?.PlayPlace(star, DropSeconds + 0.05f, StarFlashScale);
            }
            GameAudio.PlayDelayed(Sound.Star, DropSeconds + 0.1f, 1f + 0.06f * Mathf.Min(3, _starsColored.Count - 1));
            return _starsColored.Count;
        }

        /// <summary>Son hamlede tamamen kapanan en büyük renk alanının boyu (kenar); kapanan yoksa 0.</summary>
        public int LastSealedSize { get; private set; }

        /// <summary>Kapanma tonunun perdesi: alan büyüdükçe yükselir (0,9 … 1,4).</summary>
        public static float SealPitch(int size) => 0.9f + 0.02f * Mathf.Min(25, Mathf.Max(0, size));

        /// <summary>
        /// Alan kapandı (ses turu, Ege 2026-12-07): konan karoya değen renk alanlarından biri artık hiç büyüyemiyorsa
        /// yukarı çıkan iki notalık ton; en büyük kapanan alan perdeyi belirler. Karoya değen alan ancak bu hamleyle
        /// kapanmış olabilir (önceden bu hücreye açık kenarı vardı).
        /// </summary>
        public int PlaySealTone(CellCoord placed)
        {
            LastSealedSize = 0;
            if (_session == null)
            {
                return 0;
            }
            ElementGroups groups = _session.Map.Groups;
            for (int e = 0; e < CellEdges.Count; e++)
            {
                var edge = (CellEdge)e;
                ConsiderSealed(groups, placed, edge);
                CellCoord neighbor = placed.Neighbor(edge);
                if (_session.Map.IsOccupied(neighbor))
                {
                    ConsiderSealed(groups, neighbor, CellEdges.Opposite(edge));
                }
            }
            if (LastSealedSize > 0)
            {
                GameAudio.PlayDelayed(Sound.Seal, DropSeconds + 0.18f, SealPitch(LastSealedSize));
            }
            return LastSealedSize;
        }

        private void ConsiderSealed(ElementGroups groups, CellCoord cell, CellEdge edge)
        {
            if (groups.TryGetGroup(cell, edge, out ElementGroup group) && group.IsSealed
                && group.Type >= EdgeType.Circle && group.Type <= EdgeType.Cross)
            {
                LastSealedSize = Mathf.Max(LastSealedSize, group.Size);
            }
        }

        private void OnMoveCompleted(MoveReport report)
        {
            SaveProgress();
            EndSlide();
            _mapView.SetTile(report.Cell, report.Placed); // haritadaki karo çizilir, eldeki kopya değil
            StartDrop(report.Cell);
            // Her karo (Ege, 2026-11-19): indiği an hücreden halka yayılır, komşular hafifçe zıplar.
            _effects.PlayPlace(report.Cell, DropSeconds);
            PlayStarMoment(report.Cell);
            PlaySealTone(report.Cell);
            // Ses: karo iner; kusursuz ve görev ardından (oyun sonu sesini OnGameEnded çalar).
            // Cila (2026-11-25): eşleşen kenar arttıkça iniş sesi biraz tizleşir; temiz seri "ding"i, eşik ve rekor sesleri.
            RewardEvent reward = _rewards.OnPlaced(_session, report, _recordHighScore, _recordHighScore ? BestAtStart : -1);
            GameAudio.PlayDelayed(Sound.Place, DropSeconds * 0.6f, RewardTracker.PlacePitch(reward.Matches));
            if (report.TilesGained > 0)
            {
                GameAudio.PlayDelayed(Sound.Perfect, DropSeconds + 0.08f);
            }
            else if (reward.ShowsStreak && !report.EndedGame)
            {
                GameAudio.PlayDelayed(Sound.Streak, DropSeconds + 0.06f, RewardTracker.StreakPitch(reward.Streak));
            }
            if (reward.NewBest)
            {
                GameAudio.PlayDelayed(Sound.NewBest, DropSeconds + 0.35f);
            }
            else if (reward.MilestonePercent > 0)
            {
                GameAudio.PlayDelayed(Sound.Milestone, DropSeconds + 0.35f);
            }
            RewardEarned?.Invoke(reward);
            if (report.CompletedQuests.Count > 0 && !report.EndedGame)
            {
                GameAudio.PlayDelayed(Sound.Quest, DropSeconds + 0.2f);
            }
            else if (_session.Quests != null && _session.HasHand && _session.Quests.TryGetHandQuest(out _))
            {
                GameAudio.PlayDelayed(Sound.NewQuest, DropSeconds + 0.25f); // yeni gelen karo görev getiriyor
            }
            _lastPlacedCell = report.Cell;
            // Görev tamamlandı (Ege, 2026-11-18): karo indikten sonra bütün karolardan dalga geçer.
            LastWaveSeconds = report.CompletedQuests.Count > 0 && !report.EndedGame ? _effects.PlayWave(report.Cell, DropSeconds) : 0f;
            if (_handFilter != null && _mapView.LastSetTookHandMesh)
            {
                _handFilter.sharedMesh = null; // el mesh'i karoya devredildi; geri almada karo onu yok eder
            }
            _energy.Refresh(_session.Map);
            RefreshSeams(_session.Map);
            _grid.Refresh(_session.Map);
        }

        private void OnMoveUndone(UndoReport report)
        {
            SaveProgress();
            GameAudio.Play(Sound.Undo);
            _rewards.OnUndone();
            FinishDrop(); // geri alınan karo inerken kalkabilir
            EndSlide();
            _effects.StopAll();
            LastWaveSeconds = 0f;
            _spinFrom = 0f;
            if (report.HasCell)
            {
                _mapView.RemoveTile(report.Cell);
                _energy.Refresh(_session.Map);
                RefreshSeams(_session.Map);
                _grid.Refresh(_session.Map);
            }
            _lastGained = _session.TilesGained;
            _hasHover = false; // el bir sonraki karede imlecin altına yeniden yerleşir
            _armed = true;
            RefreshHighlight();
            RefreshHand();
            LogDeck();
        }

        /// <summary>Destede kalan karoyu konsola yazar (arayüz sayacına ek olarak, hata ayıklama için).</summary>
        private void LogDeck()
        {
            if (!Application.isPlaying || _session.DeckRemaining == TileSources.Unlimited)
            {
                return;
            }
            Debug.Log(_session.HasHand
                ? "Kalan karo: " + _session.TilesLeft + " (elde 1, destede " + _session.DeckRemaining + ")"
                : "Deste bitti; elde karo kalmadı.", this);
        }

        /// <summary>Eldeki karo nesnesini bırakır. Nesne yok edilirken kendiliğinden çağrılır.</summary>
        public void ReleaseResources()
        {
            ViewObjects.Destroy(_slideMesh);
            _slideMesh = null;
            _slideSteps = 0;
            ViewObjects.Destroy(_handObject);
            _handObject = null;
            _handFilter = null;
        }

        private void OnDestroy()
        {
            if (ChainTheme.Current >= 0)
            {
                ApplyTheme(-1); // editörde karo malzemesi (varlık) temalı kalmasın
            }
            ReleaseResources();
        }

        private bool TryScreenToMapPoint(Vector2 screenPosition, out Vec3 point)
        {
            point = default;
            if (display != null && display.IsActive && !display.TryScreenToTarget(screenPosition, out screenPosition))
            {
                return false;
            }
            if (viewCamera == null || !viewCamera.pixelRect.Contains(screenPosition))
            {
                return false;
            }

            return PointerProjection.TryRayToMapPoint(viewCamera.ScreenPointToRay(screenPosition), transform, _mapView.Layout, out point);
        }

        // ---------- Tutorial (Ege, 2026-11-24) ----------

        /// <summary>
        /// Tutorial oturumu: senaryolu deste, rastgele görev yok, varsayılan gezegen. Rekora girmez (özel kaynak).
        /// </summary>
        /// <summary>Oyuncunun gerçek oyunu mu (tohumlu deste, oyunun kuralları; rekora girer). İlk oyunun dersleri yalnız burada.</summary>
        public bool IsRealGame => _recordHighScore;

        /// <summary>
        /// Tutorial sahnesi değişti (haritaya karo kondu/kalktı, el değişti): görünüm, vurgu ve el yenilenir; var olan
        /// karoların animasyonu bozulmaz.
        /// </summary>
        public void RefreshScene()
        {
            if (_session == null || _mapView == null)
            {
                return;
            }
            _mapView.SyncTiles(_session.Map); // efektler aynı haritaya bağlı kalır (Bind etkileri silerdi)
            RefreshSeams(_session.Map);
            _grid?.Refresh(_session.Map);
            RefreshHighlight();
            _shownHandKey = int.MinValue; // el karosu değişmiş olabilir: yeniden çiz
            RefreshHand();
        }

        /// <summary>Tutorial hedefini nabız gibi atan nane halkayla gösterir (hücre doluysa karonun üstünde).</summary>
        public void ShowTutorialFocus(CellCoord cell)
        {
            if (_session == null)
            {
                return;
            }
            TutorialFocusView focus = GetComponent<TutorialFocusView>();
            if (focus == null)
            {
                focus = gameObject.AddComponent<TutorialFocusView>();
            }
            focus.Show(cell, _session.Map.IsOccupied(cell));
        }

        /// <summary>Tutorial hedefini gizler.</summary>
        public void HideTutorialFocus()
        {
            GetComponent<TutorialFocusView>()?.Hide();
        }

        // Dikişsiz renk alanları (görsel tur, 2026-11-29): eşleşen kenarlardaki boşluk köprülenir.
        private void RefreshSeams(CellMap map)
        {
            _mapView?.RefreshSeams(map);
        }

        /// <summary>
        /// C tuşu (QoL, Ege 2026-12-08): kamera son konan karoya (hiç yoksa başlangıç hücresine) döner ve başlangıç
        /// yakınlığına gelir. Kamera yoksa false.
        /// </summary>
        public bool CenterOnLastTile()
        {
            CameraController cameraController = viewCamera != null ? viewCamera.GetComponent<CameraController>() : null;
            if (_session == null || cameraController == null || _mapView == null)
            {
                return false;
            }
            cameraController.FlyToFaceAtHomeZoom(transform.TransformDirection(_mapView.CellNormal(_session.LastPlacedCell)));
            return true;
        }

        private bool _keyboardAim;
        private Vector2 _keyboardAimMouse;

        /// <summary>El klavyeyle seçilen yerde mi (fare oynayınca biter).</summary>
        public bool IsKeyboardAiming => _keyboardAim;

        /// <summary>
        /// Klavyeyle yer seçme sırası: boş yerler, son konan karoya yakından uzağa (eşitlikte hücre sırası). Oyuncu
        /// çalıştığı yerin çevresinden başlar; sıra yalnızca harita değişince değişir.
        /// </summary>
        public List<CellCoord> KeyboardOrder()
        {
            var cells = new List<CellCoord>(_session.Map.GetFrontierSorted());
            Vec3 from = _mapView.Layout.CellToWorld(_session.LastPlacedCell);
            cells.Sort((a, b) =>
            {
                Vec3 da = _mapView.Layout.CellToWorld(a) - from, db = _mapView.Layout.CellToWorld(b) - from;
                int byDistance = Vec3.Dot(da, da).CompareTo(Vec3.Dot(db, db));
                return byDistance != 0 ? byDistance : a.CompareTo(b);
            });
            return cells;
        }

        /// <summary>
        /// Tab (QoL, 2026-12-08): eli sıradaki (yön −1 ise önceki) boş yere taşır; yer ekranda görünmüyorsa kamera
        /// oraya döner. Enter ya da Boşluk karoyu koyar. Taşındıysa true.
        /// </summary>
        public bool AimWithKeyboard(int direction)
        {
            if (_session == null || _session.IsOver || !_session.HasHand || !InputEnabled)
            {
                return false;
            }
            List<CellCoord> cells = KeyboardOrder();
            if (cells.Count == 0)
            {
                return false;
            }
            int at = _hasHover || _keyboardAim ? cells.IndexOf(_hoverCell) : -1;
            int next = at < 0 ? (direction >= 0 ? 0 : cells.Count - 1) : (at + (direction >= 0 ? 1 : -1) + cells.Count) % cells.Count;
            _keyboardAim = true;
            HoverCellDirect(cells[next]);
            if (viewCamera != null && _mapView != null && !IsCellInView(cells[next]))
            {
                FocusOn(cells[next]);
            }
            return true;
        }

        // Hücre kameraya dönük ve görüntünün ortasına yakın mı.
        private bool IsCellInView(CellCoord cell)
        {
            if (!QuestTagLayer.FacesCamera(viewCamera, _mapView, cell))
            {
                return false;
            }
            Vector3 viewport = viewCamera.WorldToViewportPoint(_mapView.transform.TransformPoint(_mapView.CellPoint(cell, 0f)));
            return viewport.x > 0.12f && viewport.x < 0.88f && viewport.y > 0.15f && viewport.y < 0.85f;
        }

        /// <summary>Kamerayı hücreye çevirir (tutorial odağı, görev listesi).</summary>
        public void FocusOn(CellCoord cell)
        {
            CameraController cameraController = viewCamera != null ? viewCamera.GetComponent<CameraController>() : null;
            if (cameraController != null && _mapView != null)
            {
                cameraController.FlyToFace(transform.TransformDirection(_mapView.CellNormal(cell))); // yumuşak geçiş
            }
        }

        private void RefreshHighlight()
        {
            if (highlight != null)
            {
                highlight.Show(_session.Map, _session);
            }
        }

        private void RefreshHand()
        {
            // Hover her karede çağrılır; hücre, el ve dönüş değişmediyse yeniden çizmeye gerek yok.
            int handKey = _session != null && _session.HasHand ? _session.Hand.PackedKey : -1;
            if (_hasHover)
            {
                _parked = false;
            }
            bool parked = !_hasHover && _parked && InputEnabled && _session != null && _session.HasHand && !_session.IsOver
                && _session.Map.IsFrontier(_hoverCell);
            bool show = _hasHover || parked;
            if (_hasHover == _shownHover && parked == _shownParked && (!show || (_hoverCell == _shownCell && handKey == _shownHandKey)))
            {
                return;
            }
            _shownHover = _hasHover;
            _shownParked = parked;
            _shownCell = _hoverCell;
            _shownHandKey = handKey;
            // Elin altındaki hücrenin halkası gizlenir: karonun kenar çizgileriyle üst üste binmesin (Ege, 2026-12-08).
            if (highlight != null)
            {
                highlight.HideAt(show ? _hoverCell : (CellCoord?)null);
            }

            if (!show)
            {
                if (_handObject != null)
                {
                    _handObject.SetActive(false);
                }
                if (_glow != null)
                {
                    _glow.Hide();
                }

                return;
            }

            if (_handObject == null)
            {
                _handObject = new GameObject("Eldeki karo");
                _handObject.transform.SetParent(transform, false);
                _handFilter = _handObject.AddComponent<MeshFilter>();
                var meshRenderer = _handObject.AddComponent<MeshRenderer>();
                meshRenderer.sharedMaterial = _mapView.TileMaterial;
                meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
                meshRenderer.receiveShadows = false;
            }

            float size = _mapView.HexSize;
            // Hücreye biçimlenir; bukalemun karo daha konmadan oradaki renkleri alır.
            _handFilter.sharedMesh = _mapView.GetTileMesh(_session.Map.AdaptedTile(_hoverCell, _session.Hand), _hoverCell);
            bool blocked = _session.CheckHand(_hoverCell) != PlacementResult.Ok;
            bool wasShown = _handObject.activeSelf;
            Vector3 glidePosition = _handObject.transform.localPosition;
            Quaternion glideRotation = _handObject.transform.localRotation;
            Vector3 glideScale = _handObject.transform.localScale;
            _mapView.PlaceOnCell(_handObject.transform, _hoverCell, handLift * size, blocked ? size * BlockedHandScale : size * FloatingHandScale);
            _handRest = _handObject.transform.localPosition;
            _handTargetRot = _handObject.transform.localRotation;
            _handTargetScale = _handObject.transform.localScale.x;
            _handNormal = _mapView.CellNormal(_hoverCell);
            if (!wasShown || !Smooth)
            {
                // Ele yeni gelen (ya da yeniden görünen) karo küçükten büyüyerek belirir; sonra hücreler arası kayar.
                _glide.Snap(_handRest, _handTargetRot, _handTargetScale, Smooth);
            }
            else
            {
                // Kayma LateUpdate'te sürer: bu karede el eski yerinde kalır (ışınlanmaz).
                _handObject.transform.localPosition = glidePosition;
                _handObject.transform.localRotation = glideRotation;
                _handObject.transform.localScale = glideScale;
            }
            _handObject.SetActive(true);

            // Dorfromantik'teki gibi: komşusuyla uyuşan kenarlar yanar (kapalı hücrede el küçük olduğu için yanmaz).
            if (_glow != null)
            {
                if (blocked || parked)
                {
                    _glow.Hide();
                }
                else
                {
                    _session.Map.GetEdgeFits(_hoverCell, _session.Hand, _fits);
                    _glow.Show(_hoverCell, _fits, _mapView.Palette.Thickness + handLift + GlowClearance);
                }
            }

        }

        private void RequireSession()
        {
            if (_session == null)
            {
                throw new InvalidOperationException("Oturum başlamadı; önce Begin çağrılmalı.");
            }
        }
    }
}
