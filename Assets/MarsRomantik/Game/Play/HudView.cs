using System;
using System.Collections.Generic;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Play;
using MarsRomantik.Game.View;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MarsRomantik.Game.Play
{
    /// <summary>Arayüzdeki düğmeler.</summary>
    public enum HudButton
    {
        None = 0,
        Menu = 1,
        Undo = 2,
        Resume = 3,
        EndGame = 4,
        NewGame = 5,
        SendToBottom = 6,
        Play = 7,
        HighScores = 8,
        Settings = 9,
        Quit = 10,
        Back = 11,
        MainMenu = 12,
        ToggleFullscreen = 13,
        ToggleWheel = 14,
        ToggleAnimations = 15,
        ToggleHints = 16,
        ToggleFitLine = 17,
        ClearScores = 18,
        CycleLevel = 19,
        SoundVolume = 20,
        MusicVolume = 21,
        StartTutorial = 22,
        SkipTutorial = 23,
        TutorialNext = 24,
        ReplayTutorial = 25,

        /// <summary>Gezegen tamamlanınca açılan sıradaki gezegende oyna (Ege, 2026-11-25: tebrik ve yönlendirme).</summary>
        PlayNextLevel = 26,

        /// <summary>Tamamlanan gezegeni yeniden oyna.</summary>
        ReplayLevel = 27,

        /// <summary>Ayarlar: hareketi azalt (Ege, 2026-11-26).</summary>
        ToggleReduceMotion = 28,

        /// <summary>Ana menü: yarım kalan oyuna devam (Ege, 2026-11-29).</summary>
        Continue = 29,

        /// <summary>Ana menü: günlük gezegen (Ege, 2026-12-03).</summary>
        Daily = 30,

        /// <summary>Oyun sonu: sonucu panoya kopyala (Ege, 2026-12-07).</summary>
        Share = 31,

        /// <summary>Ana menü: gezegen zinciri (sonsuz mod, Ege 2026-12-07).</summary>
        Chain = 32,

        /// <summary>Zincirde kaplanan gezegenden sıradakine geç.</summary>
        ChainNext = 33,

        /// <summary>Rekorlar ekranından başarımlar ekranı (Ege, 2026-12-07).</summary>
        Achievements = 34,

        /// <summary>Duraklatma menüsü: kontroller kartı (QoL, Ege 2026-12-07).</summary>
        Controls = 35,

        /// <summary>Oyun içi: eldeki karoyu döndür (dokunmatikte sağ tık yok; mobil, 2026-12-07).</summary>
        RotateTile = 36,

        /// <summary>Ayarlar: hareket düzeyi Full / Reduced / Off (UX turu, 2026-12-08).</summary>
        ToggleMotion = 37,

        /// <summary>Oyun içi "?": kontroller kartı (UX turu, 2026-12-08).</summary>
        Help = 38,

        /// <summary>Oyun sonu: kutuyu gizleyip gezegene bak; bakarken sonuçlara geri dön (QoL, 2026-12-08).</summary>
        ViewPlanet = 39,

        /// <summary>Rekorlar ekranı: istatistik sayfası (QoL, 2026-12-08).</summary>
        Stats = 40,

        /// <summary>Ayarlar: oyun içi arayüz boyu Normal / Large (QoL, 2026-12-08).</summary>
        ToggleUiSize = 41,

        /// <summary>Ayarlar: kamera eğik ya da tepeden (2026-12-08).</summary>
        ToggleCamera = 42,
    }

    /// <summary>Oyunun üstündeki tam ekran menüler (ana menü, ayarlar, rekorlar); None ise oyun ya da duraklatma menüsü.</summary>
    public enum MenuScreen
    {
        None = 0,
        Main = 1,
        Settings = 2,
        HighScores = 3,
        TutorialAsk = 4,
        Achievements = 5,
        Controls = 6,
        Stats = 7,
    }

    /// <summary>Bir düğmenin kimliği, etiketi ve basılabilir olup olmadığı; çizildikten sonra ekrandaki yeri.</summary>
    public readonly struct HudButtonSlot
    {
        public HudButtonSlot(HudButton id, string label, bool enabled, RectInt rect) : this(id, label, enabled, rect, -1)
        {
        }

        /// <param name="value">Kaydırma çubuğunun değeri (0..100); düğmede −1.</param>
        public HudButtonSlot(HudButton id, string label, bool enabled, RectInt rect, int value)
        {
            Id = id;
            Label = label;
            Enabled = enabled;
            Rect = rect;
            Value = value;
        }

        /// <summary>Kaydırma çubuğunun değeri (0..100); düğmede −1.</summary>
        public int Value { get; }

        /// <summary>Kaydırma çubuğu mu (ses düzeyi).</summary>
        public bool IsSlider => Value >= 0;

        public HudButton Id { get; }
        public string Label { get; }
        public bool Enabled { get; }

        /// <summary>Arayüz pikseli (merkez 0); <see cref="HudView.Buttons"/> listesinde boştur.</summary>
        public RectInt Rect { get; }

        public HudButtonSlot WithRect(RectInt rect)
        {
            return new HudButtonSlot(Id, Label, Enabled, rect, Value);
        }
    }
    /// <summary>
    /// 1-bit arayüz (Backlog M1-3, M1-4, M1-5, M2-5, M3-1): sağ altta kalan karo sayacı ve sıradaki iki karo, sol üstte
    /// skor, dört ihtiyaç (darboğaz ters renkte; eldeki karo bir hücrenin üstündeyse değişim önizlemesi) ve görevler,
    /// kusursuz ve görev ödüllerinde kısa bir bildirim, düğmeler, duraklatma menüsü ve oyun sonu ekranı. Panel metinleri
    /// <see cref="HudText"/>'te.
    /// <para>
    /// Arayüz, oyun kamerasının yığınına eklenen ayrı bir ortografik "üst" kamerayla (URP camera stack), oyun kamerasının
    /// çizdiği düşük çözünürlüklü hedefin üstüne çizilir;
    /// 1 birim = 1 piksel, böylece yazı ve kutular keskin ve iki renklidir. Yalnızca gösterir ve oyuncunun menü
    /// komutunu oturuma iletir; kural kararı vermez.
    /// </para>
    /// </summary>

    [DisallowMultipleComponent]
    public sealed class HudView : MonoBehaviour
    {
        /// <summary>Arayüz nesnelerinin katmanı (Unity'nin yerleşik "UI" katmanı). Oyun kamerası bu katmanı çizmez.</summary>
        public const int UiLayer = 5;

        private const float ToastSeconds = 1.6f;

        /// <summary>Arayüzde gösterilen sıradaki karo sayısı (GDD 3: eldeki ve sıradaki iki karo).</summary>
        public const int UpcomingCount = 2;

        // Sağ alttaki deste kutusu (piksel): sayaç solda, sıradaki iki karo sağda; ilki büyük.
        // Ege (2026-11-24): kutu bir tık küçük; ikinci (sonraki) karo belirgin biçimde küçük, sıra okunsun.
        private const int DeckPanelWidth = 170;
        private const int DeckPanelHeight = 70;
        private const int DeckPanelMargin = 6;
        private static readonly int[] UpcomingRadius = { 30, 17 };
        private static readonly int[] UpcomingOffsetX = { 88, 144 };
        private const int DeckTrayLeft = 54; // koyu tepsinin sol kenarı (sayacın sağı)
        // Önizlemenin derinliği (panel z = 0'da): eğik karonun tamamı panelin önünde kalır.
        private const float UpcomingDepth = -50f;
        private const float UiCameraDistance = 100f;
        private const int ButtonGap = 4;
        private const int CornerMargin = 6;

        [SerializeField] private PlacementController controller;
        [SerializeField] private PixelDisplay display;
        [SerializeField] private Material material;

        private Camera _uiCamera;
        private GameObject _panelObject;
        private MeshFilter _panelFilter;
        private Mesh _panelMesh;
        private PlacementSession _session;
        private float _toastUntil;
        private int _toastGained;
        private int _toastQuests;
        // İhtiyaç önizlemesi: yalnızca eldeki karo başka hücreye geçince ya da dönünce yeniden hesaplanır.
        private bool _hoverActive;
        private CellCoord _hoverCell;
        private int _hoverRotation;
        private int _hoverPlaced;
        private int _hoverLeft;
        private bool _hasPreview;
        private bool _hasPlacement;          // kusursuz önizlemesi (UX turu)
        private PlacementPreview _placement;
        private readonly List<int> _finishing = new List<int>(); // imleçteki hamleyle tamamlanacak görevler
        private readonly List<QuestChange> _questChanges = new List<QuestChange>(); // imleçteki hamlenin görevlere etkisi (rozetler)
        private readonly List<QuestStripItem> _strip = new List<QuestStripItem>(); // sağ üstteki görev sütunu
        private Core.Map.LineBlock _blockReason; // imleçteki hücreye karo neden konamıyor (hat kısıtı)

        /// <summary>İmleçteki hücrede hat kısıtının sebebi (testler için).</summary>
        public Core.Map.LineBlock BlockReason => _hoverActive ? _blockReason : Core.Map.LineBlock.None;

        // Animasyonlar (Ege, 2026-11-18): görev sonrası sayaç zıplaması, açılışta arayüzün kayarak gelişi, oyun sonu kutusunun inişi.
        /// <summary>Sayaç zıplamasının süresi (saniye).</summary>
        public const float PulseSeconds = 0.55f;
        /// <summary>Açılışta arayüzün kenarlardan kayma süresi (saniye) ve mesafesi (piksel).</summary>
        public const float IntroSlideSeconds = 0.45f;
        public const int IntroSlidePixels = 90;
        /// <summary>Oyun sonu kutusunun iniş süresi (saniye).</summary>
        public const float GameOverDropSeconds = 0.7f;
        private float _pulseAt = -1f;
        private int _pulseTiles;
        private float _attachTime;
        private float _overAt = -1f;
        private int _shownAnimKey;
        private readonly int[] _previewNeeds = new int[ScoreRules.Needs.Count];
        private bool _warnedNoDisplay;
        private string _shownText;
        private string _shownUpcomingKey;
        private readonly GameObject[] _upcomingObjects = new GameObject[UpcomingCount];
        private readonly MeshFilter[] _upcomingFilters = new MeshFilter[UpcomingCount];
        private readonly List<HudButtonSlot> _slots = new List<HudButtonSlot>();
        private string _shownButtonsKey;
        private HudButton _hovered;
        private RectInt _deckRect;
        private bool _hasDeckRect;
        private RectInt _gapRect;
        private bool _hasGapRect;
        private RectInt _needsRect;
        private bool _hasNeedsRect;
        private RectInt _questsRect;
        private bool _hasQuestsRect;
        private int _clickFrame = -1;
        private bool _confirmNewGame;
        private bool _confirmEndGame;
        private bool _confirmMainMenu;
        private HudButton _keySelected; // klavyeyle seçili menü düğmesi (menü cilası)
        private bool _menuDemo;         // ana menünün arkasında örnek harita (oyun çalışırken hep; QA açar)

        /// <summary>Bir menü görünüyor mu (ana menü, ayarlar, rekorlar, duraklatma ya da oyun sonu).</summary>
        public bool IsMenuVisible => _screen != MenuScreen.None || IsPaused || (_session != null && _session.IsOver);

        /// <summary>Klavyeyle seçili düğme (yoksa None).</summary>
        public HudButton KeySelected => _keySelected;

        /// <summary>Ana menünün arkasında örnek harita gösterilsin mi (oyun çalışırken her zaman; QA için açılır).</summary>
        public void SetMenuDemo(bool value) => _menuDemo = value;

        /// <summary>
        /// Klavyeyle sıradaki açık düğme (menü cilası): <paramref name="delta"/> 1 aşağı, −1 yukarı; uçlarda başa sarar.
        /// Seçim yoksa aşağı ilk, yukarı son düğme.
        /// </summary>
        public static HudButton NextSelection(IReadOnlyList<HudButtonSlot> slots, HudButton current, int delta)
        {
            var enabled = new List<HudButton>();
            foreach (HudButtonSlot slot in slots)
            {
                if (slot.Enabled)
                {
                    enabled.Add(slot.Id);
                }
            }
            if (enabled.Count == 0)
            {
                return HudButton.None;
            }
            int index = enabled.IndexOf(current);
            if (index < 0)
            {
                return delta >= 0 ? enabled[0] : enabled[enabled.Count - 1];
            }
            return enabled[((index + delta) % enabled.Count + enabled.Count) % enabled.Count];
        }

        // Görünen vurgu: fare bir düğmenin üstündeyse o, değilse klavye seçimi.
        private HudButton Highlighted => _hovered != HudButton.None ? _hovered : _keySelected;
        private bool _confirmClear;
        private MenuScreen _screen;
        private MenuScreen _returnScreen; // Geri: ana menüye ya da (None) duraklatma menüsüne / oyun sonuna
        [Tooltip("Oyun açılınca ana menü gösterilsin (sahne kurulumu açar; testler kapalı başlar).")]
        [SerializeField] private bool startInMainMenu;

        /// <summary>Gösterilen tam ekran menü (ana menü, ayarlar, rekorlar); yoksa None.</summary>
        public MenuScreen Screen => _screen;

        /// <summary>Açılışta ana menü gösterilsin mi (sahne kurulumu için).</summary>
        public void SetStartInMainMenu(bool value) => startInMainMenu = value;

        /// <summary>Ana menüyü gösterir (oyun girdisi kapanır).</summary>
        public void ShowMainMenu()
        {
            _viewingPlanet = false;
            StopTutorial(); // ana menüye dönen tutorial'ı bırakır (bitmiş sayılmaz; sonraki Play yine sorar)
            IsPaused = false;
            MarkScreenChange();
            _screen = MenuScreen.Main;
            _returnScreen = MenuScreen.Main;
            ClearConfirms();
            _keySelected = controller != null && controller.HasSavedGame ? HudButton.Continue : HudButton.Play; // Enter hemen oynatır
            GameAudio.PlayMusic(Music.Menu);
            if ((Application.isPlaying || _menuDemo) && controller != null)
            {
                controller.ShowMenuDemo(); // arkada örnek koloni (menü cilası)
            }
            SetInput();
            Refresh();
        }

        // Ayarlar ya da Rekorlar ekranını açar; Geri, açıldığı yere (ana menü ya da duraklatma menüsü / oyun sonu) döner.
        private void OpenScreen(MenuScreen screen)
        {
            SetViewingPlanet(false);
            MarkScreenChange();
            _returnScreen = _screen == MenuScreen.Main ? MenuScreen.Main : MenuScreen.None;
            _screen = screen;
            ClearConfirms();
            _keySelected = HudButton.None;
            SetInput();
            Refresh();
        }

        /// <summary>Ayarlar ya da Rekorlar ekranından geri (Esc de yapar).</summary>
        public void Back()
        {
            MarkScreenChange();
            if (_screen == MenuScreen.Achievements || _screen == MenuScreen.Stats)
            {
                // başarımlar ve istatistikler rekorlar ekranından açılır, oraya döner
                _keySelected = _screen == MenuScreen.Stats ? HudButton.Stats : HudButton.Achievements;
                _screen = MenuScreen.HighScores;
                ClearConfirms();
                SetInput();
                Refresh();
                return;
            }
            if (_screen == MenuScreen.Settings || _screen == MenuScreen.HighScores || _screen == MenuScreen.Controls)
            {
                _keySelected = _screen == MenuScreen.Settings ? HudButton.Settings
                    : _screen == MenuScreen.Controls ? HudButton.Controls : HudButton.HighScores; // geldiği düğmeye döner
                _screen = _returnScreen;
                ClearConfirms();
                SetInput();
                Refresh();
            }
        }

        private void ClearConfirms()
        {
            _confirmNewGame = false;
            _confirmEndGame = false;
            _confirmMainMenu = false;
            _confirmClear = false;
            _confirmPlay = false;
            _confirmDaily = false;
            _confirmChain = false;
        }

        private bool _confirmDaily;

        private bool _confirmPlay;

        private void Awake()
        {
            // Bütün Awake'ler Start'lardan önce koşar: denetleyici ilk oturumu sessiz kursun (menü gezegeni dönsün).
            if (Application.isPlaying && startInMainMenu && controller != null)
            {
                controller.StartsInMenu = true;
            }
        }

        private void Start()
        {
            if (Application.isPlaying)
            {
                // Tarayıcıda (WebGL) tam ekran yalnızca oyuncunun tıklamasıyla açılabilir; açılışta istemek ilk tıklamada
                // sayfayı habersizce tam ekrana alırdı. Orada Ayarlar'daki düğmeyle açılır.
                if (Application.platform != RuntimePlatform.WebGLPlayer)
                {
                    UnityEngine.Screen.fullScreen = GameSettings.Current.Fullscreen;
                }
                if (startInMainMenu)
                {
                    StartInMenu();
                }
            }
        }

        /// <summary>
        /// Açılışta ana menü (Ege, 2026-11-19: ilk açılışta menü gezegeni dönmüyordu). Start'ların sırası tanımsızdır:
        /// denetleyicinin Start'ı sonra koşup oyunu başlatırsa menünün örnek gezegenini ve dönmesini siliyordu. Bu yüzden
        /// oturum burada, menüden önce ve sessizce kurulur; denetleyicinin Start'ı da artık yeniden başlatmaz.
        /// </summary>
        public void StartInMenu()
        {
            if (controller != null && controller.Session == null)
            {
                controller.Begin(false);
            }
            ShowMainMenu();
        }

        private IHighScoreTableStore TableStore => controller != null ? controller.HighScoreStoreForDisplay as IHighScoreTableStore : null;

        /// <summary>Rekorlar ekranında sırası verilen satırın indeksi (başlık ve sürüm satırından sonra); yoksa −1.</summary>
        public static int HighScoreLine(IReadOnlyList<HighScoreEntry> table, int rank)
        {
            return table != null && rank >= 1 && rank <= table.Count ? 2 + rank : -1; // başlık, gezegen, sütun adları
        }

        /// <summary>Rekor tablosunun sütun adları (satırlarla aynı genişlikte; yazı tipi eş genişlikli).</summary>
        public static readonly string HighScoreHeader = "   " + "Score".PadLeft(8) + "Tiles".PadLeft(7) + "Date".PadLeft(9);

        /// <summary>Rekor tablosunun bir satırı, sütunlar hizalı: " 1.   4210     91     Dec 3".</summary>
        public static string HighScoreRow(int rank, HighScoreEntry entry)
        {
            string placed = entry.Placed > 0 ? entry.Placed.ToString(System.Globalization.CultureInfo.InvariantCulture) : "-";
            return (rank + ".").PadLeft(3) + entry.Score.ToString(System.Globalization.CultureInfo.InvariantCulture).PadLeft(8)
                + placed.PadLeft(7) + ShortDate(entry.Date).PadLeft(9);
        }

        /// <summary>yyyy-MM-dd tarihini kısa yazar ("Dec 3"; bu yıl değilse "Dec 3 '25"); okunamazsa "-".</summary>
        public static string ShortDate(string date)
        {
            if (!DateTime.TryParseExact(date, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out DateTime day))
            {
                return "-";
            }
            string text = day.ToString("MMM d", System.Globalization.CultureInfo.InvariantCulture);
            return day.Year == DateTime.Now.Year ? text : text + " '" + (day.Year % 100).ToString("00");
        }

        /// <summary>Menü kutularının üstündeki Bauhaus üçlü şeridinin kalınlığı (arayüz birimi).</summary>
        public const int MenuBarHeight = 4;

        /// <summary>Köşe panellerinde satır simgesinin boyu ve simgeyle yazı arası.</summary>
        public const int RowIconSize = 8;
        public const int RowIconSpace = RowIconSize + 4;

        /// <summary>Köşe paneli satır simgesi (0 yok): 1 Daire, 2 Üçgen, 3 Kare, 4 Artı, 5 ray, 6 şimşek.</summary>
        public const int IconNone = 0, IconCircle = 1, IconTriangle = 2, IconSquare = 3, IconPlus = 4, IconRail = 5, IconBolt = 6;

        /// <summary>İhtiyacın satır simgesi.</summary>
        public static int IconOf(Core.Tiles.EdgeType type)
        {
            switch (type)
            {
                case Core.Tiles.EdgeType.Circle: return IconCircle;
                case Core.Tiles.EdgeType.Triangle: return IconTriangle;
                case Core.Tiles.EdgeType.Square: return IconSquare;
                case Core.Tiles.EdgeType.Cross: return IconPlus;
                default: return IconNone;
            }
        }

        /// <summary>Görevin satır simgesi: Hat ray, Enerji şimşek, ötekiler ihtiyacın biçimi.</summary>
        public static int IconOf(Quest quest)
        {
            switch (quest.Kind)
            {
                case QuestKind.Track: return IconRail;
                case QuestKind.Energy: return IconBolt;
                default: return IconOf(quest.Type);
            }
        }

        private static void AddRowIcon(MeshBuffer buffer, int icon, Vector2 origin, InkSurface background)
        {
            InkSurface ink = background == PixelUi.UiCharcoal ? PixelUi.UiCream : PixelUi.UiCharcoal;
            switch (icon)
            {
                case IconCircle: PixelUi.AddNeedIcon(buffer, Core.Tiles.EdgeType.Circle, origin, RowIconSize, background); break;
                case IconTriangle: PixelUi.AddNeedIcon(buffer, Core.Tiles.EdgeType.Triangle, origin, RowIconSize, background); break;
                case IconSquare: PixelUi.AddNeedIcon(buffer, Core.Tiles.EdgeType.Square, origin, RowIconSize, background); break;
                case IconPlus: PixelUi.AddNeedIcon(buffer, Core.Tiles.EdgeType.Cross, origin, RowIconSize, background); break;
                case IconRail: PixelUi.AddRailIcon(buffer, origin, RowIconSize, ink); break;
                case IconBolt: PixelUi.AddBoltIcon(buffer, origin, RowIconSize, ink); break;
            }
        }

        /// <summary>Sol üst panelin satır simgeleri: skor (yok), dört ihtiyaç, Line.</summary>
        public static readonly int[] NeedsPanelIcons = { IconNone, IconCircle, IconTriangle, IconSquare, IconPlus, IconRail };

        /// <summary>Sağ üstteki görev sütununun bir rozeti.</summary>
        public readonly struct QuestStripItem
        {
            public QuestStripItem(Quest quest, bool hand, string text, QuestChange change, float progress = -1f, int reward = 0)
            {
                Quest = quest;
                Hand = hand;
                Text = text;
                Change = change;
                Progress = progress;
                Reward = reward;
            }

            /// <summary>İlerleme halkasının doluluğu 0..1; hedefsiz ya da eldeki görevde -1.</summary>
            public float Progress { get; }

            /// <summary>Görev bitince kazanılacak karo (nane "+n" çipi).</summary>
            public int Reward { get; }

            public Quest Quest { get; }
            public bool Hand { get; }
            public string Text { get; }
            public QuestChange Change { get; }
        }

        /// <summary>Görev sütununda en çok kaç rozet (fazlası "+n" ile özetlenir).</summary>
        public const int QuestStripMax = 7;

        /// <summary>Sütundaki rozetler arası boşluk (arayüz birimi).</summary>
        public const int QuestStripGap = 4;

        /// <summary>
        /// Görev sütunu (Ege, 2026-11-24: "questleri sağ üstte sembolize ederek, sade"): önce eldeki karonun yeni görevi
        /// (kırmızı çerçeve, "7+"), sonra açık görevler sırasıyla; her biri [simge][ilerleme]. Önizlemede ilerleme hamleden
        /// sonraki değerdir ve rozet haritadakiyle aynı renge döner (artar sarı, tamamlanır yeşil, bozulur mercan).
        /// </summary>
        public static List<QuestStripItem> QuestStrip(PlacementSession session, IReadOnlyList<QuestChange> changes)
        {
            var items = new List<QuestStripItem>();
            if (session == null || session.Quests == null)
            {
                return items;
            }
            if (session.HasHand && session.Quests.TryGetHandQuest(out Quest hand))
            {
                // Eldeki karonun görevi (2026-11-26): "NEW", boş halka ve ödülü; hedef sayısı haritaya konunca görünür.
                items.Add(new QuestStripItem(hand, true, QuestTags.NewQuestText, default, -1f, 0));
            }
            foreach (Quest quest in session.Quests.OpenQuests)
            {
                QuestChange change = default;
                if (changes != null)
                {
                    foreach (QuestChange c in changes)
                    {
                        if (c.QuestId == quest.Id)
                        {
                            change = c;
                            break;
                        }
                    }
                }
                int progress = change.Grows ? change.After : session.Quests.ProgressNow(session.Map, quest);
                // Ödül yazmaz (Ege, 2026-11-26): her görev 5 karo verir; tamamlanınca efektle gösterilir.
                items.Add(new QuestStripItem(quest, false, QuestTags.ProgressText(quest, progress), change,
                    QuestTags.ProgressFraction(quest, progress), 0));
            }
            return items;
        }

        /// <summary>
        /// Görev sütununu sağ üst köşeye çizer: rozetler sağa yaslı, yukarıdan aşağı. <see cref="QuestStripMax"/>'tan fazlası
        /// "+n" yazısıyla özetlenir. Çizilen alan (tıklama ve rozet kaçınması için) <paramref name="rect"/>.
        /// </summary>
        public static bool AddQuestStrip(MeshBuffer buffer, IReadOnlyList<QuestStripItem> items, int width, int height, out RectInt rect,
            List<(RectInt rect, int quest)> rows = null, int hoveredQuest = -1)
        {
            rect = default;
            rows?.Clear();
            if (items == null || items.Count == 0)
            {
                return false;
            }
            int right = width / 2 - CornerMargin - 3; // kırmızı çerçeve de ekrana sığsın
            int y = height / 2 - CornerMargin - 3;
            int minX = right, minY = y;
            int shown = Mathf.Min(items.Count, QuestStripMax);
            for (int i = 0; i < shown; i++)
            {
                QuestStripItem item = items[i];
                int w = QuestTags.BadgeWidth(item.Quest.Kind, item.Text) + QuestTags.RewardChipWidth(item.Reward);
                var r = new RectInt(right - w, y - QuestTags.BadgeHeight, w, QuestTags.BadgeHeight);
                bool rowHovered = !item.Hand && item.Quest.Id == hoveredQuest;
                QuestTagLayer.AddBadge(buffer, new QuestTag(item.Hand ? QuestTags.HandTag : item.Quest.Id, r, item.Text, item.Quest.Kind),
                    item.Quest, item.Hand, rowHovered, item.Change, item.Progress, item.Reward);
                if (!item.Hand && item.Quest.IsOnMap)
                {
                    rows?.Add((r, item.Quest.Id)); // tıklanınca kamera göreve döner
                }
                minX = Mathf.Min(minX, r.x - 3);
                y = r.y - QuestStripGap - (item.Hand ? 3 : 0);
                minY = y;
            }
            if (items.Count > shown)
            {
                string more = "+" + (items.Count - shown);
                int textWidth = PixelFont.Measure(more);
                int baseline = y - PixelFont.GlyphHeight;
                PixelUi.AddText(buffer, more, new Vector2Int(right - textWidth, baseline), 1, InkSurface.Paper);
                minX = Mathf.Min(minX, right - textWidth);
                minY = baseline - 2;
            }
            rect = new RectInt(minX, minY, right + 3 - minX, height / 2 - CornerMargin - minY);
            return true;
        }

        /// <summary>
        /// Görev panelinin satır simgeleri, <see cref="HudText.QuestsPanel(PlacementSession)"/> satırlarıyla aynı sırada:
        /// başlık (yok), eldeki görev, haritadaki açık görevler; "+n more" ve "None yet" simgesiz.
        /// </summary>
        public static List<int> QuestPanelIcons(PlacementSession session)
        {
            var icons = new List<int> { IconNone };
            QuestBook quests = session?.Quests;
            if (quests == null)
            {
                return icons;
            }
            if (session.HasHand && quests.TryGetHandQuest(out Quest hand))
            {
                icons.Add(IconOf(hand));
            }
            int shown = 0;
            foreach (Quest open in quests.OpenQuests)
            {
                if (shown == HudText.MaxQuestRows)
                {
                    break;
                }
                icons.Add(IconOf(open));
                shown++;
            }
            return icons;
        }

        /// <summary>Demo uyarısının ekranda kaldığı süre (saniye).</summary>
        public const float DemoNoticeSeconds = 2.5f;

        private float _demoNoticeUntil;
        private bool _demoNotice;

        /// <summary>"Globle 2: not available in demo version" uyarısı gösteriliyor mu.</summary>
        public bool ShowsDemoNotice => _demoNotice;

        private void ShowDemoNotice()
        {
            _demoNotice = true;
            _demoNoticeUntil = Application.isPlaying ? Time.unscaledTime + DemoNoticeSeconds : 0f; // editör testinde kalır
            Refresh();
        }

        /// <summary>Ana menüdeki Bauhaus imzasının (daire, üçgen, kare) her biçiminin boyu (arayüz birimi).</summary>
        public const int BauhausMarkSize = 18;

        /// <summary>Oyunun görünen adı (Ege, 2026-11-19: "MarsRomantik" hiçbir yerde yazmasın, "Globle" yazsın).</summary>
        public const string GameTitle = "GLOBLE";

        /// <summary>Kayıt varken New game'in onay hali (ikinci basış kaydı siler, yeni oyun açar).</summary>
        public const string NewGameOverSaveText = "Lose your save? Press again";

        /// <summary>Devam düğmesi: "Continue · Globle 2 31/96".</summary>
        public static string ContinueLabel(SavedGame saved)
        {
            string name = saved.Daily != 0 ? "Daily " + DailyPlanet.Label(saved.Daily) : LevelProgress.Name(saved.Level);
            return "Continue · " + name + " " + saved.Covered + "/" + saved.CellCount;
        }

        /// <summary>
        /// Ana menünün günlük gezegen düğmesi: Globle 2 açılana kadar kapalı ("cover all of Globle 1"); bugün oynandıysa
        /// günün en iyisi, oynanmadıysa günün adı; seri sürüyorsa sonunda.
        /// </summary>
        public static HudButtonSlot DailyButton(LevelProgress progress, DailyRecord daily, int today, bool confirm, DateTime? now = null)
        {
            if (!progress.IsUnlocked(DailyPlanet.Level))
            {
                return new HudButtonSlot(HudButton.Daily, "Daily planet · cover all of " + LevelProgress.Name(DailyPlanet.Level - 1), false, default);
            }
            if (confirm)
            {
                return new HudButtonSlot(HudButton.Daily, NewGameOverSaveText, true, default);
            }
            int streak = daily.StreakOn(today);
            string tail = streak > 1 ? " · " + streak + " days" : "";
            // Bugün oynandıysa yenisine kalan süre (UX turu, 2026-12-08); saat başına yuvarlak, düğme kısa kalsın.
            string next = DailyNextShort(now ?? DateTime.UtcNow);
            return new HudButtonSlot(HudButton.Daily, daily.TryGetBest(today, out int best)
                ? "Daily planet · best " + best + tail + " · new in " + next : "Daily planet · " + DailyPlanet.Label(today) + tail, true, default);
        }

        /// <summary>Menü düğmesindeki kısa geri sayım: "5h", bir saatten azsa "42m".</summary>
        public static string DailyNextShort(DateTime utcNow)
        {
            TimeSpan left = DailyPlanet.UntilNext(utcNow);
            return left.TotalHours >= 1 ? (int)left.TotalHours + "h" : DailyPlanet.Countdown(left);
        }

        /// <summary>Günlük oyunun sonunda geri sayım satırı: "Next daily planet in 5h 12m".</summary>
        public static string DailyCountdownLine(DateTime utcNow) => "Next daily planet in " + DailyPlanet.Countdown(DailyPlanet.UntilNext(utcNow));

        /// <summary>İlk gezegen kaplanamadığında asıl düğme.</summary>
        public const string RetryLabel = "Try again";

        private static readonly string[] RetryTips =
        {
            "Tip: all 5 sides matching gives +1 tile",
            "Tip: finished quests give extra tiles",
            "Tip: rotate the tile before you place it",
        };

        /// <summary>Kaplanamayan ilk gezegenin ipucu (hamle sayısına göre döner).</summary>
        public static string RetryTip(int placed) => RetryTips[Mathf.Abs(placed) % RetryTips.Length];

        /// <summary>Biten oyun Globle 1'di, gezegen kaplanamadı ve Globle 2 henüz kapalı: "Try again" ve ipucu.</summary>
        public static bool FirstPlanetRetry(PlacementSession session, LevelProgress progress)
        {
            return session != null && session.IsOver && !session.Map.IsFull && progress != null && progress.Unlocked < 2
                && LevelProgress.LevelOf(session.Map.Planet.Size) == 1;
        }

        private int _levelDirection = 1;

        /// <summary>Gezegen düğmesine verilen yönle basar (−1 önceki, +1 sonraki); klavye ve testler.</summary>
        public bool PressLevel(int direction)
        {
            _levelDirection = direction < 0 ? -1 : 1;
            bool pressed = Press(HudButton.CycleLevel);
            _levelDirection = 1;
            return pressed;
        }

        /// <summary>Gezegen düğmesinin yazısı: iki yanda ok ("&lt; Globle 2: 96 cells &gt;").</summary>
        public static string LevelButtonLabel(int level) => "<  " + LevelProgress.Label(level) + "  >";

        // ---------- Dokunuş hissi (UX turu, Ege 2026-12-08) ----------

        /// <summary>Basılan düğmenin içeri çöktüğü süre (saniye).</summary>
        public const float PressFlashSeconds = 0.12f;

        /// <summary>Menü kutusunun açılırken kaydığı yol (arayüz pikseli) ve süre.</summary>
        public const int ScreenSlidePixels = 6;
        public const float ScreenSlideSeconds = 0.14f;

        /// <summary>Şu an içeri çökmüş görünen düğme (çizim yardımcıları için; yoksa None).</summary>
        public static HudButton PressedNow { get; private set; }

        private float _pressedUntil = -1f;
        private float _screenAt = -10f;

        // Hareket ayarı Full ise kısa geri bildirimler; Reduced ya da Off ise yok.
        private static bool FeelOn => GameSettings.Current.Animations && !GameSettings.Current.ReduceMotion;

        /// <summary>Basılan düğme bir piksel içeri çöker (çizim yeri; tıklama alanı değişmez).</summary>
        public static RectInt PressShift(RectInt rect, HudButton id) =>
            id != HudButton.None && id == PressedNow ? new RectInt(rect.x, rect.y - 1, rect.width, rect.height) : rect;

        private void FlashPress(HudButton id)
        {
            if (!FeelOn)
            {
                return;
            }
            PressedNow = id;
            _pressedUntil = Time.unscaledTime + PressFlashSeconds;
        }

        // Menü ekranı değişti (ayarlar, rekorlar, duraklatma…): kutu kısa bir kaymayla gelir.
        private void MarkScreenChange()
        {
            _screenAt = Time.unscaledTime;
        }

        /// <summary>Kutunun o anki kayması (arayüz pikseli, yukarı pozitif): başta <see cref="ScreenSlidePixels"/>, sonra 0.</summary>
        public static int ScreenSlide(float elapsed)
        {
            if (elapsed < 0f || elapsed >= ScreenSlideSeconds)
            {
                return 0;
            }
            return Mathf.RoundToInt(ScreenSlidePixels * ViewEasing.Remaining(elapsed, ScreenSlideSeconds));
        }

        /// <summary>Oyun içi yardım düğmesinin yazısı.</summary>
        public const string HelpLabel = "?";

        /// <summary>
        /// Kontroller kartının satırları. Düzen turu (Ege, 2026-12-09: "all controls menüsünü daha anlaşılır düzenle"):
        /// üç soluk başlık altında (Tile, Planet, Game), önce ne yapılacağı, sonra tuşu ("Place:  Left click · Enter").
        /// Boşluk harften dar olduğu için sütunla hizalanmaz; satırlar ortalı. Tekerlek satırı ayara göre.
        /// </summary>
        public static List<string> ControlLines(bool wheelRotates)
        {
            var rows = new List<(string action, string keys)>
            {
                (null, "Tile"),
                ("Place", "Left click · Enter"),
                ("Rotate", wheelRotates ? "Right click · Q E · Wheel" : "Right click · Q E"),
                ("Next free spot", "Tab"),
                ("Undo · Skip", "Z · X"),
                (null, "Planet"),
                ("Turn", "Drag · WASD · Arrows"),
                ("Zoom", wheelRotates ? "Shift + Wheel" : "Wheel"),
                ("Whole planet", "Home"),
                ("Last tile", "C"),
                (null, "Game"),
                ("Hints · Sound", "H · M"),
                ("Fullscreen · Menu", "F · Esc"),
                ("After game over", "R new game · V view"),
            };
            var lines = new List<string>();
            foreach ((string action, string keys) in rows)
            {
                lines.Add(action == null ? Muted(keys) : action + ":  " + keys);
            }
            return lines;
        }

        // M: ses ve müzik kapanır; ikinci basış eski düzeyleri geri getirir.
        private int _mutedSound = -1, _mutedMusic = -1;

        /// <summary>Sesi kapatır ya da (kapalıysa) eski düzeylere açar.</summary>
        public void ToggleMute()
        {
            GameSettings settings = GameSettings.Current;
            if (settings.SoundVolume > 0 || settings.MusicVolume > 0)
            {
                _mutedSound = settings.SoundVolume;
                _mutedMusic = settings.MusicVolume;
                settings.SetSoundVolume(0);
                settings.SetMusicVolume(0);
                ShowBanner("Sound off · M: on", 0f);
            }
            else
            {
                settings.SetSoundVolume(_mutedSound > 0 ? _mutedSound : 80);
                settings.SetMusicVolume(_mutedMusic > 0 ? _mutedMusic : 60);
                ShowBanner("Sound on", 0f);
            }
            Refresh();
        }

        /// <summary>Başarımlar ekranının satırı: kazanıldıysa "+ Ad: koşul", değilse "- Ad: koşul".</summary>
        public static string AchievementLine(Achievement achievement, bool earned)
        {
            return (earned ? "+ " : "- ") + Achievements.Name(achievement) + ": " + Achievements.Description(achievement);
        }

        /// <summary>
        /// Oyun sonu kutusunun yeni başarım satırı (tek satır; kutu ekrana sığsın): "Achievement: A", "Achievements: A, B"
        /// ya da üçten fazlaysa "4 new achievements".
        /// </summary>
        public static void AchievementLines(List<string> lines, IReadOnlyList<Achievement> fresh)
        {
            if (fresh.Count == 1)
            {
                lines.Add("Achievement: " + Achievements.Name(fresh[0]));
            }
            else if (fresh.Count <= 3)
            {
                var names = new List<string>();
                foreach (Achievement achievement in fresh)
                {
                    names.Add(Achievements.Name(achievement));
                }
                lines.Add("Achievements: " + string.Join(", ", names));
            }
            else
            {
                lines.Add(fresh.Count + " new achievements");
            }
        }

        /// <summary>Günlük oyunun oyun sonu başlığı: "Daily planet · Dec 3".</summary>
        public static string DailyTitle(int day) => "Daily planet · " + DailyPlanet.Label(day);

        /// <summary>Günlük oyunun sonuç satırı: "New daily best!" ya da "Today's best 4210", serisiyle.</summary>
        public static string DailyLine(DailyResult result)
        {
            string best = result.IsNewBest ? "New daily best!" : "Today's best " + result.Best;
            return best + "   Streak " + result.Streak + (result.Streak == 1 ? " day" : " days");
        }

        /// <summary>Oyunun adı metin içinde (seviye adları: "Globle 1").</summary>
        public const string GameTitleWord = "Globle";

        /// <summary>Ekranın satırları ve düğmeleri (saf; testler için). Rekorlar ekranı tabloyu, ana menü en yüksek skoru gösterir.</summary>
        public static void ScreenContent(MenuScreen screen, GameSettings settings, IReadOnlyList<HighScoreEntry> table,
            bool confirmClear, List<string> lines, List<HudButtonSlot> buttons, bool canQuit = true, LevelProgress progress = null,
            SavedGame saved = null, bool confirmPlay = false, DailyRecord daily = null, int today = 0, bool confirmDaily = false,
            int chainBest = -1, bool confirmChain = false)
        {
            lines.Clear();
            buttons.Clear();
            progress = progress ?? LevelProgress.Current;
            switch (screen)
            {
                case MenuScreen.Main:
                    lines.Add(GameTitle);
                    lines.Add(table != null && table.Count > 0 ? LevelProgress.Name(progress.Selected) + " high score " + table[0].Score : "A quiet tile-laying game");
                    // Kilit ipucu artık seviye düğmesinin açılır kutusunda (TryLevelPopupRect).
                    // Yarım kalan oyun (Ege, 2026-11-29): en üstte "Continue"; Play yeni oyun olduğunu söyler.
                    if (saved != null)
                    {
                        buttons.Add(new HudButtonSlot(HudButton.Continue, ContinueLabel(saved), true, default));
                    }
                    // Kayıt varken yeni oyun kaydı siler: ilk basış onay ister (Ege, 2026-11-29).
                    buttons.Add(new HudButtonSlot(HudButton.Play, saved == null ? "Play" : confirmPlay ? NewGameOverSaveText : "New game", true, default));
                    if (daily != null)
                    {
                        buttons.Add(DailyButton(progress, daily, today, saved != null && confirmDaily));
                    }
                    if (chainBest >= 0)
                    {
                        // Gezegen zinciri (sonsuz mod): en iyi toplam varsa yanında.
                        // Globle 1 kaplanana kadar kapalı (QA, 2026-12-07): yeni oyuncu ilk oyununu (eğitim) atlamasın.
                        bool chainOpen = progress.IsUnlocked(2);
                        buttons.Add(new HudButtonSlot(HudButton.Chain, !chainOpen ? "Planet chain · cover all of " + LevelProgress.Name(1)
                            : saved != null && confirmChain ? NewGameOverSaveText
                            : chainBest > 0 ? "Planet chain · best " + chainBest : "Planet chain", chainOpen, default));
                    }
                    // Seviye seçimi Play'in hemen altında (Ege'nin kararı, 2026-11-19); yalnızca açık seviyeler arasında döner.
                    // Demoda düğme basılabilir: Globle 2'ye geçmeye çalışana "not available in demo version" uyarısı çıkar.
                    // UX turu (2026-12-08): iki yanda ok; kilitli gezegene geçmeye çalışana nasıl açılacağı söylenir.
                    buttons.Add(new HudButtonSlot(HudButton.CycleLevel, LevelButtonLabel(progress.Selected), true, default));
                    buttons.Add(new HudButtonSlot(HudButton.HighScores, "High scores", true, default));
                    buttons.Add(new HudButtonSlot(HudButton.Settings, "Settings", true, default));
                    if (canQuit)
                    {
                        buttons.Add(new HudButtonSlot(HudButton.Quit, "Quit", true, default)); // tarayıcıda (WebGL) çıkış yok
                    }
                    break;
                case MenuScreen.Settings:
                    // UX turu (2026-12-08): açıklama satırları kalktı (düğmeler kendi işini söyler). 2026-12-09 (Ege): Motion,
                    // Match count, Game UI size ve Camera kalktı; varsayılanda kalırlar (GameSettings.IsRetired).
                    lines.Add("Settings");
                    buttons.Add(new HudButtonSlot(HudButton.ToggleFullscreen, settings.Label(GameSetting.Fullscreen), true, default));
                    buttons.Add(new HudButtonSlot(HudButton.ToggleWheel, settings.Label(GameSetting.WheelRotates), true, default));
                    buttons.Add(new HudButtonSlot(HudButton.ToggleHints, settings.Label(GameSetting.Hints), true, default));
                    // Ses düzeyleri (Ege'nin isteği, 2026-11-19): kaydırma çubuğu; fareyle sürüklenir, klavyede sol/sağ ok.
                    buttons.Add(new HudButtonSlot(HudButton.SoundVolume, GameSettings.VolumeLabel("Sound", settings.SoundVolume), true, default,
                        settings.SoundVolume));
                    buttons.Add(new HudButtonSlot(HudButton.MusicVolume, GameSettings.VolumeLabel("Music", settings.MusicVolume), true, default,
                        settings.MusicVolume));
                    buttons.Add(new HudButtonSlot(HudButton.ReplayTutorial, "Replay tutorial", true, default));
                    buttons.Add(new HudButtonSlot(HudButton.Back, "Back", true, default));
                    break;
                case MenuScreen.HighScores:
                    // Düzen turu (Ege, 2026-12-09): kısa başlık, gezegen ikinci satırda, sütunları hizalı tablo (yazı tipi eş
                    // genişlikli), okunur tarih; kural sürümü satırı kalktı (oyuncuya bir şey söylemiyordu).
                    lines.Add("High scores");
                    lines.Add(Muted(LevelProgress.Label(progress.Selected)));
                    if (table == null || table.Count == 0)
                    {
                        lines.Add("No scores yet. Play a game to set one!");
                    }
                    else
                    {
                        lines.Add(Muted(HighScoreHeader));
                        for (int i = 0; i < table.Count; i++)
                        {
                            lines.Add(HighScoreRow(i + 1, table[i]));
                        }
                    }
                    buttons.Add(new HudButtonSlot(HudButton.Achievements, "Achievements " + AchievementBook.Current.UnlockedCount + "/"
                        + Achievements.Count, true, default));
                    buttons.Add(new HudButtonSlot(HudButton.Stats, "Stats", true, default)); // toplam istatistikler (2026-12-08)
                    if (table != null && table.Count > 0)
                    {
                        buttons.Add(new HudButtonSlot(HudButton.ClearScores, confirmClear ? "Clear all? Press again" : "Clear scores", true, default));
                    }
                    buttons.Add(new HudButtonSlot(HudButton.Back, "Back", true, default));
                    break;
                case MenuScreen.Stats:
                    lines.Add("Stats");
                    lines.AddRange(PlayerStats.Current.Lines());
                    buttons.Add(new HudButtonSlot(HudButton.Back, "Back", true, default));
                    break;
                case MenuScreen.Controls:
                    lines.Add("Controls");
                    lines.AddRange(ControlLines(settings.WheelRotates));
                    buttons.Add(new HudButtonSlot(HudButton.Back, "Back", true, default));
                    break;
                case MenuScreen.Achievements:
                    lines.Add("Achievements");
                    lines.Add(AchievementBook.Current.UnlockedCount + " of " + Achievements.Count + " earned");
                    for (int i = 0; i < Achievements.Count; i++)
                    {
                        lines.Add(AchievementLine((Achievement)i, AchievementBook.Current.Has((Achievement)i)));
                    }
                    buttons.Add(new HudButtonSlot(HudButton.Back, "Back", true, default));
                    break;
            }
        }
        private float _toastStart;
        private int _shownToastSlide;

        /// <summary>Bildirimin kayarak girme ve çıkma süresi (saniye; UX turu).</summary>
        public const float ToastSlideSeconds = 0.15f;

        /// <summary>Bildirimin kayma mesafesi (arayüz pikseli): bu kadar yukarıdan, ekranın dışından girer.</summary>
        public const int ToastSlidePixels = 40;

        private QuestTagLayer _tagLayer; // görev etiketleri ve vurgu (gözden geçirme D2)

        /// <summary>Gösterilen görev etiketleri (arayüz pikselinde; testler için).</summary>
        public IReadOnlyList<QuestTag> QuestTagsShown => _tagLayer != null ? _tagLayer.Tags : (IReadOnlyList<QuestTag>)Array.Empty<QuestTag>();

        /// <summary>Üzerine gelinen etiketin görevi; yoksa −1.</summary>
        public int HoveredQuest => _tagLayer != null ? _tagLayer.HoveredQuest : -1;

        /// <summary>Duraklatma menüsü açık mı.</summary>
        public bool IsPaused { get; private set; }

        /// <summary>Şu an gösterilen metin satırları (satır sonlarıyla); testler ve hata ayıklama için.</summary>
        public string ShownText => _shownText ?? string.Empty;

        /// <summary>Bağlantıları ayarlar (sahne kurulumu ve testler için).</summary>
        public void Configure(PlacementController newController, PixelDisplay newDisplay, Material newMaterial)
        {
            controller = newController;
            display = newDisplay;
            material = newMaterial;
            ViewObjects.Destroy(_uiMaterial);
            _uiMaterial = null;
        }

        private Material _uiMaterial;

        /// <summary>
        /// Arayüz malzemesi (Bauhaus, 2026-11-20): karo malzemesinin kopyası, mürekkep ve kâğıt yer değiştirmiş
        /// (<see cref="BauhausPalette.ApplyUi"/>). Arayüz kodu "mürekkep zemin, kâğıt yazı" diye çizer; böylece paneller kırık
        /// beyaz, yazı kömür olur. Sıradaki karolar dünya renklerinde kalır (karo malzemesi).
        /// </summary>
        public Material UiMaterial
        {
            get
            {
                if (_uiMaterial == null && material != null)
                {
                    _uiMaterial = new Material(material) { name = "Arayüz malzemesi" };
                    BauhausPalette.ApplyUi(_uiMaterial);
                    _uiTheme = ChainTheme.Current;
                }
                if (_uiMaterial != null && _uiTheme != ChainTheme.Current)
                {
                    BauhausPalette.ApplyUi(_uiMaterial); // gezegen zincirinin teması değişti
                    _uiTheme = ChainTheme.Current;
                }
                return _uiMaterial;
            }
        }

        private void OnEnable()
        {
            Bind();
        }

        private void OnDisable()
        {
            Unbind();
        }

        /// <summary>Denetleyiciye bağlanır: yeni oyun başlayınca kendiliğinden yeni oturuma geçer.</summary>
        public void Bind()
        {
            if (controller == null)
            {
                return;
            }
            controller.SessionStarted -= Attach;
            controller.SessionStarted += Attach;
            controller.RewardEarned -= OnReward;
            controller.RewardEarned += OnReward;
            controller.PointerBlocked = IsPointerOverUi;
            controller.ShortcutsHandledByHud = true; // kısayolları arayüz işler (çift işlenmesin)
            CameraController cameraController = controller.ViewCamera != null ? controller.ViewCamera.GetComponent<CameraController>() : null;
            if (cameraController != null)
            {
                cameraController.InputBlocked = () => IsPaused || _screen != MenuScreen.None || TutorialAwaitingRead; // menü açıkken kamera oynamasın (gözden geçirme D1)
            }
            if (controller.Session != null)
            {
                Attach(controller.Session);
            }
        }

        /// <summary>Denetleyiciden ve oturumdan ayrılır.</summary>
        public void Unbind()
        {
            if (controller != null)
            {
                controller.SessionStarted -= Attach;
                controller.RewardEarned -= OnReward;
                controller.ShortcutsHandledByHud = false;
                CameraController cameraController = controller.ViewCamera != null ? controller.ViewCamera.GetComponent<CameraController>() : null;
                if (cameraController != null)
                {
                    cameraController.InputBlocked = null;
                }
                if (controller.PointerBlocked == (System.Func<Vector2, bool>)IsPointerOverUi)
                {
                    controller.PointerBlocked = null;
                }
            }
            Attach(null);
        }

        /// <summary>Oturuma bağlanır (yeni oyun başlayınca denetleyici çağırır).</summary>
        public void Attach(PlacementSession session)
        {
            if (_session != null)
            {
                _session.MoveCompleted -= OnMove;
                _session.MoveUndone -= OnUndo;
                _session.GameEnded -= OnGameEnded;
                _session.HandSentToBottom -= OnSent;
            }
            _session = session;
            _idleHintUntil = -1f; // takılınca ipucu eski gezegenin hücresini göstermesin
            _idleVersion = -1;
            _idleShown = false;
            _patchShown = false; // bölge etiketi de eski oyundan kalmasın
            _tipShown = false;
            _tipButton = HudButton.None;
            _patchTracking = false;
            if (_viewingPlanet)
            {
                SetViewingPlanet(false); // yeni oyun: sonuç kutusu düzenine dön
            }
            if (_tutorial != null && session != _tutorialSession)
            {
                StopTutorial(); // menüden yeni oyun: tutorial kartı yeni oyunda bir kare bile çizilmesin
            }
            _coach.Reset(); // yeni oyunda ipucu sayaçları baştan
            _coachVersion = -1;
            if (_session != null)
            {
                _session.MoveCompleted += OnMove;
                _session.MoveUndone += OnUndo;
                _session.GameEnded += OnGameEnded;
                _session.HandSentToBottom += OnSent;
            }
            IsPaused = false;
            ClearConfirms();
            _toastUntil = 0f;
            _popups.Clear();
            _questFx.Clear();
            _bannerUntil = 0f;
            _scoreFrom = _scoreTo = _session != null ? _session.Score : 0;
            _scoreAt = -100f;
            // Yeni oyunda görev kimlikleri baştan başlar: eski etiket ve vurgu kalmasın.
            _tagLayer?.Reset();
            // Yeni oturumda harita mesh'leri yeniden üretilir; önizleme eski mesh'le kalmasın diye her şey yeniden çizilir.
            _shownText = null;
            _shownUpcomingKey = null;
            _shownButtonsKey = null;
            _hovered = HudButton.None;
            _hoverActive = false;
            _hasPreview = false;
            _pulseAt = -1f;
            _overAt = -1f;
            _attachTime = Time.unscaledTime;
            SetInput();
            Refresh();
        }

        /// <summary>Eldeki karonun önizlemesini hemen yeniler (Update beklemeden; QA ve testler için).</summary>
        public void SyncHover()
        {
            if (UpdateHover())
            {
                Refresh();
            }
        }

        /// <summary>QUEST FINISHER etiketi gösteriliyor mu.</summary>
        public bool ShowsQuestFinisher => _tagLayer != null && _tagLayer.ShowsFinisherLabel;

        /// <summary>QUEST FINISHER / BREAKER etiketlerinin yerleri (arayüz birimi; birlikte çıkınca üst üste binmez).</summary>
        public IReadOnlyList<RectInt> QuestLabelRects => _tagLayer != null ? _tagLayer.LabelRects : (IReadOnlyList<RectInt>)Array.Empty<RectInt>();

        /// <summary>QUEST BREAKER uyarısı gösteriliyor mu (Ege, 2026-11-20).</summary>
        public bool ShowsQuestBreaker => _tagLayer != null && _tagLayer.ShowsBreaker;

        /// <summary>İmleçteki hamlenin görevlere etkisi (rozetler; testler için).</summary>
        public IReadOnlyList<QuestChange> QuestChanges => _questChanges;

        // Pencere ya da sekme odağı gidince (QoL, Ege 2026-12-08): oyun duraklar, ses susar; dönünce Paused kutusu bekler.
        private void OnApplicationFocus(bool hasFocus) => HandleFocus(hasFocus);

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                HandleFocus(false); // telefonda uygulama arka plana geçti
            }
        }

        /// <summary>Odak kaybında oyun kendiliğinden duraklar mı (oyun sürüyor, menü ya da başka ekran açık değil).</summary>
        public bool CanAutoPause => _session != null && !_session.IsOver && !IsPaused && _screen == MenuScreen.None;

        /// <summary>
        /// Odak değişti: giderken sürüyorsa oyun sessizce duraklar ve bütün sesler durur; dönünce sesler sürer, oyun
        /// duraklatma kutusunda bekler (oyuncu Resume'a basar).
        /// </summary>
        public void HandleFocus(bool hasFocus)
        {
            AudioListener.pause = !hasFocus;
            if (hasFocus || !CanAutoPause)
            {
                return;
            }
            IsPaused = true;
            ClearConfirms();
            _keySelected = HudButton.None;
            SetInput();
            Refresh();
        }
        /// <summary>Duraklatma menüsünü açar ya da kapatır (Esc). Bitmiş oyunda bir şey yapmaz.</summary>
        public void TogglePause()
        {
            if (_session == null || _session.IsOver)
            {
                return;
            }
            MarkScreenChange();
            IsPaused = !IsPaused;
            GameAudio.Play(IsPaused ? Sound.PauseOpen : Sound.PauseClose);
            ClearConfirms();
            _keySelected = HudButton.None;
            SetInput();
            Refresh();
        }

        /// <summary>Oyun ortasında "Yeni oyun" bir kez basıldı, onay bekliyor (Ege'nin kararı, 2026-11-17).</summary>
        public bool IsConfirmingNewGame => _confirmNewGame;

        /// <summary>Menüde "Oyunu bitir" bir kez basıldı, onay bekliyor (UX turu: geri alınamaz iş onay ister).</summary>
        public bool IsConfirmingEndGame => _confirmEndGame;

        /// <summary>
        /// "Oyunu bitir" düğmesi: ilk basış onay ister, ikincisi bitirir. Oyun bitirmek geri alınamaz (UX turu).
        /// </summary>
        public void RequestEndGame()
        {
            if (_session == null || !IsPaused)
            {
                return;
            }
            if (!_confirmEndGame)
            {
                ClearConfirms();
                _confirmEndGame = true;
                Refresh();
                return;
            }
            EndGameFromMenu();
        }

        /// <summary>Duraklatma menüsünden oyunu onaysız bitirir. O andaki skor kaydedilir (GDD 3).</summary>
        public void EndGameFromMenu()
        {
            if (_session == null || !IsPaused)
            {
                return;
            }
            IsPaused = false;
            ClearConfirms();
            _session.EndGame();
            SetInput();
            Refresh();
        }

        /// <summary>Şu an gösterilen düğmeler ve ekrandaki yerleri (arayüz pikseli, merkez 0).</summary>
        public IReadOnlyList<HudButtonSlot> ShownButtons => _slots;

        /// <summary>Gösterilen bir düğmeyi bulur.</summary>
        public bool TryGetButton(HudButton id, out HudButtonSlot slot)
        {
            foreach (HudButtonSlot candidate in _slots)
            {
                if (candidate.Id == id)
                {
                    slot = candidate;
                    return true;
                }
            }
            slot = default;
            return false;
        }

        /// <summary>Arayüz pikselindeki düğme (kapalı düğmeler dahil); yoksa None.</summary>
        /// <summary>Dokunmada düğmenin çevresinde de basılan pay (arayüz pikseli).</summary>
        public const int TouchSlop = 5;

        /// <summary>Noktadaki düğme; yoksa <paramref name="slop"/> piksel içindeki en yakın düğme (dokunmatik).</summary>
        public HudButton ButtonNear(Vector2Int pixel, int slop)
        {
            HudButton exact = ButtonAt(pixel);
            if (exact != HudButton.None || slop <= 0)
            {
                return exact;
            }
            HudButton best = HudButton.None;
            int bestDistance = int.MaxValue;
            foreach (HudButtonSlot slot in _slots)
            {
                int dx = Mathf.Max(0, Mathf.Max(slot.Rect.xMin - pixel.x, pixel.x - (slot.Rect.xMax - 1)));
                int dy = Mathf.Max(0, Mathf.Max(slot.Rect.yMin - pixel.y, pixel.y - (slot.Rect.yMax - 1)));
                int distance = Mathf.Max(dx, dy);
                if (distance <= slop && distance < bestDistance)
                {
                    best = slot.Id;
                    bestDistance = distance;
                }
            }
            return best;
        }

        public HudButton ButtonAt(Vector2Int pixel)
        {
            foreach (HudButtonSlot slot in _slots)
            {
                if (slot.Rect.Contains(pixel))
                {
                    return slot.Id;
                }
            }
            return HudButton.None;
        }

        /// <summary>
        /// Düğmeye basar: gösteriliyor ve açıksa işini yapar, true döner. Kısayol tuşları (Esc, Z; R yalnızca oyun sonunda) aynı işleri
        /// görmeye devam eder; ekranda yazılmazlar.
        /// </summary>
        public bool Press(HudButton id)
        {
            if (!TryGetButton(id, out HudButtonSlot slot) || !slot.Enabled)
            {
                return false;
            }
            FlashPress(id); // basılan düğme bir an içeri çöker (UX turu, 2026-12-08)
            // Ses: duraklatma kendi sesini çalar, geri alma ve alta gönderme denetleyicinin olayından; ayarlar "toggle", gerisi tık.
            switch (id)
            {
                case HudButton.Menu:
                case HudButton.Resume:
                case HudButton.Undo:
                case HudButton.SendToBottom:
                    break;
                case HudButton.ToggleFullscreen:
                case HudButton.ToggleWheel:
                case HudButton.ToggleAnimations:
                case HudButton.ToggleReduceMotion:
                case HudButton.ToggleMotion:
                case HudButton.ToggleHints:
                case HudButton.ToggleFitLine:
                case HudButton.SoundVolume:
                case HudButton.MusicVolume:
                    break; // çubuk sesini bırakınca çalar
                case HudButton.CycleLevel:
                    GameAudio.Play(Sound.Toggle);
                    break;
                default:
                    GameAudio.Play(Sound.Click);
                    break;
            }
            switch (id)
            {
                case HudButton.Menu:
                case HudButton.Resume:
                    TogglePause();
                    return true;
                case HudButton.Undo:
                    return controller != null && controller.Undo();
                case HudButton.SendToBottom:
                    return controller != null && controller.SendHandToBottom();
                case HudButton.EndGame:
                    RequestEndGame();
                    return true;
                case HudButton.Continue:
                    return ContinueGame();
                case HudButton.Daily:
                    return StartDaily();
                case HudButton.Share:
                    return CopyResult();
                case HudButton.Chain:
                    return StartChain();
                case HudButton.ViewPlanet:
                    SetViewingPlanet(!_viewingPlanet);
                    return true;
                case HudButton.Controls:
                case HudButton.Help:
                    OpenScreen(MenuScreen.Controls); // oyunun içinden açıldıysa Geri oyuna döner
                    return true;
                case HudButton.RotateTile:
                    controller?.RotateHand();
                    Refresh();
                    return controller != null;
                case HudButton.Stats:
                case HudButton.Achievements:
                    MarkScreenChange();
                    _screen = id == HudButton.Stats ? MenuScreen.Stats : MenuScreen.Achievements;
                    ClearConfirms();
                    _keySelected = HudButton.None;
                    SetInput();
                    Refresh();
                    return true;
                case HudButton.ChainNext:
                    if (controller == null || !controller.AdvanceChain())
                    {
                        return false;
                    }
                    ClearConfirms();
                    SetInput();
                    Refresh();
                    return true;
                case HudButton.Play:
                    if (controller == null)
                    {
                        return false;
                    }
                    bool leftDaily = controller.IsDaily;
                    controller.LeaveDaily();
                    if (_screen == MenuScreen.Main && controller.HasSavedGame)
                    {
                        if (!_confirmPlay)
                        {
                            ClearConfirms();
                            _confirmPlay = true;
                            Refresh();
                            return true;
                        }
                        controller.ClearSavedGame();
                        ClearConfirms();
                        controller.Begin(); // kayıtlı oyunun oturumu açık olabilir: her durumda temiz yeni oyun
                    }
                    // Tutorial = ilk oyun (Ege, 2026-11-25): soru ekranı yok; dersler ilk oyunun içinde gelir.
                    return StartGame(leftDaily);
                case HudButton.StartTutorial:
                case HudButton.ReplayTutorial:
                    StartTutorial();
                    return true;
                case HudButton.SkipTutorial:
                    // Dersleri kapat: bir daha gösterilmez (oyun sürer).
                    GameSettings.Current.TutorialDone = true;
                    StopTutorial();
                    Refresh();
                    return true;
                case HudButton.HighScores:
                    OpenScreen(MenuScreen.HighScores);
                    return true;
                case HudButton.Settings:
                    OpenScreen(MenuScreen.Settings);
                    return true;
                default:
                    return PressRest(id);
            }
        }

        /// <summary>Oyunu başlatır (Play; tutorial sorusundan sonra Skip).</summary>
        // Yarım kalan oyun kurulur ve oyuna geçilir (kayıt yoksa ya da artık geçersizse menü yenilenir).
        private bool ContinueGame()
        {
            if (controller == null || !controller.TryContinue())
            {
                Refresh();
                return false;
            }
            StopTutorial();
            _screen = MenuScreen.None;
            ClearConfirms();
            SetInput();
            Refresh();
            return true;
        }

        // Oyun sonunda gezegene bakma modu (QoL, Ege 2026-12-08).
        private bool _viewingPlanet;

        /// <summary>Oyun sonu düğmesinin yazısı.</summary>
        public const string ViewPlanetLabel = "View planet";

        /// <summary>Bakma modunda sonuçlara dönüş düğmesi.</summary>
        public const string ViewBackLabel = "Back to results (V)";

        /// <summary>Bakma modunda gezegenin kendi kendine dönme hızı (derece/saniye; Motion açıkken).</summary>
        public const float ViewSpinDegreesPerSecond = 8f;

        /// <summary>Oyun sonu kutusu gizli, oyuncu gezegene bakıyor.</summary>
        public bool ViewingPlanet => _viewingPlanet && _session != null && _session.IsOver && _screen == MenuScreen.None;

        /// <summary>
        /// Bakma modunu açar ya da kapatır. Açılınca kutu kalkar, gezegen bütünüyle görünür ve yavaşça döner; oyuncu
        /// sürükleyerek çevirebilir. Yalnızca oyun bitmişken ve başka ekran açık değilken açılır.
        /// </summary>
        public void SetViewingPlanet(bool on)
        {
            if (on && (_session == null || !_session.IsOver || _screen != MenuScreen.None))
            {
                return;
            }
            if (_viewingPlanet == on)
            {
                return;
            }
            _viewingPlanet = on;
            MarkScreenChange();
            _keySelected = HudButton.None;
            CameraController cameraController = controller != null && controller.ViewCamera != null
                ? controller.ViewCamera.GetComponent<CameraController>() : null;
            if (cameraController != null)
            {
                cameraController.IdleSpinDegreesPerSecond = on ? ViewSpinDegreesPerSecond : 0f;
                if (on)
                {
                    cameraController.FlyHome(); // bütün gezegen
                }
            }
            Refresh();
        }

        /// <summary>Oyun sonundaki paylaş düğmesi.</summary>
        public const string ShareLabel = "Share result";

        /// <summary>Kopyalandıktan sonra düğmenin kısa süre yazdığı.</summary>
        public const string SharedLabel = "Copied to clipboard!";

        private float _sharedUntil = -1f;

        /// <summary>Biten oyunun paylaşım metni (başlık, kareler, kaplama, görevler; günlükte seri).</summary>
        public string ShareText()
        {
            if (_session == null)
            {
                return string.Empty;
            }
            if (controller != null && controller.IsDaily)
            {
                string streak = controller.HasDailyResult ? "Streak " + controller.LastDaily.Streak + (controller.LastDaily.Streak == 1 ? " day" : " days") : null;
                return ShareCard.Text(GameTitleWord + " daily " + DailyPlanet.Label(controller.DailyDay), _session, streak);
            }
            if (controller != null && controller.IsChain)
            {
                return ShareCard.Text(GameTitleWord + " chain · planet " + controller.ChainStage, _session, null, controller.ChainTotal);
            }
            int level = LevelProgress.LevelOf(_session.Map.Planet.Size);
            return ShareCard.Text(level > 0 ? LevelProgress.Name(level) : GameTitleWord, _session);
        }

        // Sonucu panoya yazar; düğme birkaç saniye "kopyalandı" der.
        private bool CopyResult()
        {
            if (_session == null || !_session.IsOver)
            {
                return false;
            }
            Clipboard.Copy(ShareText());
            _sharedUntil = Time.unscaledTime + 2.5f;
            Refresh();
            return true;
        }

        /// <summary>Paylaş düğmesi şu an "kopyalandı" diyor mu.</summary>
        public bool ShowsCopied => _sharedUntil > 0f && (!Application.isPlaying || Time.unscaledTime < _sharedUntil);

        private bool _confirmChain;

        private int _uiTheme = -1;

        // Menüdeki zincir düğmesi için en iyi toplam (yoksa 0; düğme yine görünür).
        private int ChainBest()
        {
            IHighScoreStore store = controller != null ? controller.ChainScoreStore : null;
            if (store == null)
            {
                return 0;
            }
            HighScore best = store.Load();
            return best.HasScore ? best.Score : 0;
        }

        // Gezegen zincirini başlatır; yarım kalan bir oyun varsa ilk basış onay ister (kayıt silinir).
        private bool StartChain()
        {
            if (controller == null || !LevelProgress.Current.IsUnlocked(2))
            {
                return false;
            }
            if (_screen == MenuScreen.Main && controller.HasSavedGame)
            {
                if (!_confirmChain)
                {
                    ClearConfirms();
                    _confirmChain = true;
                    Refresh();
                    return true;
                }
                controller.ClearSavedGame();
            }
            StopTutorial();
            ClearConfirms();
            controller.BeginChain();
            _screen = MenuScreen.None;
            SetInput();
            Refresh();
            return true;
        }

        /// <summary>Zincirde kaplanan gezegenin kutusu: başlık, toplam, sıradaki gezegen ve taşınan karo.</summary>
        public static void ChainClearedLines(List<string> lines, int stage, int total, int carry)
        {
            int next = PlanetChain.LevelOf(stage + 1);
            lines[0] = "Planet " + stage + " covered!";
            lines.Insert(Mathf.Min(2, lines.Count), "Chain total " + total);
            lines.Insert(Mathf.Min(3, lines.Count), "Next: " + LevelProgress.Name(next) + " · " + PlanetChain.ThemeName(PlanetChain.ThemeOf(stage + 1))
                + " · +" + carry + (carry == 1 ? " tile" : " tiles") + " carried");
        }

        /// <summary>Zincir bittiğinde kutu: başlık, toplam skor, kaplanan gezegen ve rekor.</summary>
        public static void ChainOverLines(List<string> lines, int stage, int total, bool hasResult, HighScoreResult result)
        {
            lines[0] = "Chain over";
            if (lines.Count > 1)
            {
                lines[1] = "Score " + total;
            }
            lines.Insert(Mathf.Min(2, lines.Count), "Planets covered " + (stage - 1));
            if (hasResult)
            {
                lines.Add(!result.Previous.HasScore ? "First chain score saved"
                    : result.IsNewBest ? "New chain best!" : "Chain best " + result.Best.Score);
            }
        }

        // Günlük gezegeni başlatır; yarım kalan bir oyun varsa ilk basış onay ister (kayıt silinir).
        private bool StartDaily()
        {
            if (controller == null || !LevelProgress.Current.IsUnlocked(DailyPlanet.Level))
            {
                return false;
            }
            if (_screen == MenuScreen.Main && controller.HasSavedGame)
            {
                if (!_confirmDaily)
                {
                    ClearConfirms();
                    _confirmDaily = true;
                    Refresh();
                    return true;
                }
                controller.ClearSavedGame();
            }
            StopTutorial();
            ClearConfirms();
            controller.BeginDaily();
            _screen = MenuScreen.None;
            SetInput();
            Refresh();
            return true;
        }

        private bool StartGame(bool fresh = false)
        {
            // Açılıştaki boş oyun aynen oynanır; bitmiş ya da başlamış oyun yerine yeni oyun.
            // Seçili seviyenin gezegeni değilse de yeni oyun (2026-11-25: küçük ilk gezegen; açılıştaki oyun başka boyda kalmasın).
            if (fresh || _session == null || _session.IsOver || _session.PlacedCount > 0 || controller.IsShowingDemo
                || _session.Map.Planet.Size != LevelProgress.Current.SelectedPlanetSize)
            {
                controller.Begin();
            }
            _screen = MenuScreen.None;
            GameAudio.PlayMusic(Music.Game);
            ClearConfirms();
            SetInput();
            Refresh();
            return true;
        }

        private bool PressRest(HudButton id)
        {
            switch (id)
            {
                case HudButton.Back:
                    Back();
                    return true;
                case HudButton.Quit:
#if UNITY_EDITOR
                    UnityEditor.EditorApplication.isPlaying = false; // editörde Play'i durdurur (konsey: tıklama boşa gitmesin)
#else
                    Application.Quit();
#endif
                    return true;
                case HudButton.MainMenu:
                    // Sürmekte olan oyun kaydedilmez: önce onay (Yeni oyun gibi).
                    if (_session != null && !_session.IsOver && _session.PlacedCount > 0 && !_confirmMainMenu)
                    {
                        ClearConfirms();
                        _confirmMainMenu = true;
                        Refresh();
                        return true;
                    }
                    controller?.Begin(false); // ana menünün arkasında yeni, boş bir oyun sessizce beklesin
                    ShowMainMenu();
                    return true;
                case HudButton.ToggleFullscreen:
                    GameSettings.Current.Toggle(GameSetting.Fullscreen);
                    if (Application.isPlaying)
                    {
                        UnityEngine.Screen.fullScreen = GameSettings.Current.Fullscreen;
                    }
                    Refresh();
                    return true;
                case HudButton.ToggleWheel:
                    GameSettings.Current.Toggle(GameSetting.WheelRotates);
                    Refresh();
                    return true;
                case HudButton.ToggleAnimations:
                    GameSettings.Current.Toggle(GameSetting.Animations);
                    Refresh();
                    return true;
                case HudButton.ToggleReduceMotion:
                    GameSettings.Current.Toggle(GameSetting.ReduceMotion);
                    Refresh();
                    return true;
                case HudButton.ToggleMotion:
                    GameSettings.Current.CycleMotion();
                    Refresh();
                    return true;
                case HudButton.ToggleHints:
                    GameSettings.Current.Toggle(GameSetting.Hints);
                    Refresh();
                    return true;
                case HudButton.ToggleFitLine:
                    GameSettings.Current.Toggle(GameSetting.FitLine);
                    Refresh();
                    return true;
                case HudButton.ToggleCamera:
                    GameSettings.Current.Toggle(GameSetting.TopDownCamera);
                    Refresh();
                    return true;
                case HudButton.ToggleUiSize:
                    GameSettings.Current.Toggle(GameSetting.LargeUi);
                    Refresh();
                    return true;
                case HudButton.SoundVolume:
                case HudButton.MusicVolume:
                    return true; // Enter: değeri değiştirmez (sol/sağ ok ve fare değiştirir)
                case HudButton.CycleLevel:
                {
                    // İki yönlü (UX turu, 2026-12-08): düğmenin sol yarısı ya da sol ok önceki, sağı sonraki gezegen.
                    int direction = _levelDirection;
                    _levelDirection = 1;
                    if (!LevelProgress.Current.Step(direction))
                    {
                        // Sıradaki gezegen kilitli: nasıl açılacağını söyleyen kısa uyarı.
                        ShowDemoNotice();
                        return true;
                    }
                    if (controller != null && (_session == null || _session.PlacedCount == 0 || _session.IsOver))
                    {
                        controller.ShowMenuDemo(); // arkadaki gezegen seçilen seviyenin boyunda
                    }
                    Refresh();
                    return true;
                }
                case HudButton.ClearScores:
                    if (!_confirmClear)
                    {
                        _confirmClear = true;
                        Refresh();
                        return true;
                    }
                    TableStore?.Clear();
                    _confirmClear = false;
                    Refresh();
                    return true;
                case HudButton.NewGame:
                    if (controller == null)
                    {
                        return false;
                    }
                    // Oyun sürerken ilk basış yalnızca onay ister; yarım oyun rekora girmez (Ege'nin kararı, 2026-11-17).
                    if (_session != null && !_session.IsOver && !_confirmNewGame)
                    {
                        ClearConfirms();
                        _confirmNewGame = true;
                        Refresh();
                        return true;
                    }
                    _confirmNewGame = false;
                    controller.Begin();
                    return true;
                case HudButton.PlayNextLevel:
                    return PlayLevel(controller != null ? controller.LastUnlockedLevel : 0, true);
                case HudButton.ReplayLevel:
                    return PlayLevel(controller != null && controller.LastUnlockedLevel > 1 ? controller.LastUnlockedLevel - 1 : 0, false);
                default:
                    return false;
            }
        }

        /// <summary>
        /// İmleç bir arayüz öğesinin (düğme, deste kutusu) üstünde mi, ya da bu karede bir düğmeye basıldı mı; öyleyse
        /// denetleyici tıklamayı haritaya karo koymak için kullanmaz.
        /// </summary>
        public bool IsPointerOverUi(Vector2 screen)
        {
            if (_clickFrame == Time.frameCount || TutorialAwaitingRead || _readAckFrame == Time.frameCount)
            {
                return true;
            }
            if (!TryScreenToUi(screen, out Vector2Int pixel))
            {
                return false;
            }
            return ButtonAt(pixel) != HudButton.None || (_hasDeckRect && _deckRect.Contains(pixel))
                || (_hasGapRect && _gapRect.Contains(pixel)) || (_hasNeedsRect && _needsRect.Contains(pixel))
                || (_hasQuestsRect && _questsRect.Contains(pixel)) || (_hasCardRect && _cardRect.Contains(pixel));
            // Görev etiketleri tıklamayı engellemez: uzak görünümde boş hücreleri örter (konsey, Parça 18; Ege'ye soruldu).
        }

        /// <summary>Gösterilen deste kutusunun yeri (arayüz pikseli); oyun sürmüyorsa false.</summary>
        public bool TryGetDeckRect(out RectInt rect)
        {
            rect = _deckRect;
            return _hasDeckRect;
        }

        /// <summary>Büyük arayüzün oranı (Game UI size: Large; QoL 2026-12-08). Yalnızca oyun sürerken uygulanır: menü kutuları zaten büyük ve daha fazlası ekrana sığmaz.</summary>
        public const float LargeUiScale = 1.25f;

        private float _uiScale = 1f;

        /// <summary>Son çizimde uygulanan arayüz oranı (1 ya da <see cref="LargeUiScale"/>).</summary>
        public float AppliedUiScale => _uiScale;

        /// <summary>Arayüzün yerleşim genişliği (birim): mantıksal genişlik bölü arayüz oranı.</summary>
        public int UiWidth => Mathf.RoundToInt((display != null && display.IsActive ? display.Width : PixelDisplay.DefaultWidth) / _uiScale);

        /// <summary>Arayüzün yerleşim yüksekliği (birim).</summary>
        public int UiHeight => Mathf.RoundToInt((display != null && display.IsActive ? display.Height : PixelDisplay.DefaultHeight) / _uiScale);

        // Ekran pikselini arayüz pikseline çevirir (merkez 0, 1 birim = 1 piksel).
        private bool TryScreenToUi(Vector2 screen, out Vector2Int pixel)
        {
            pixel = default;
            // Arayüz mantıksal birimde (640×360) yerleşir; hedefin gerçek çözünürlüğü (Bauhaus: yerel) bundan bağımsızdır.
            if (display == null || !display.IsActive || !display.TryScreenToLogical(screen, out Vector2 target))
            {
                return false;
            }
            pixel = TargetToUi(target / _uiScale, UiWidth, UiHeight); // büyük arayüzde birimler büyür
            return true;
        }

        /// <summary>
        /// Ekran pikselini arayüz pikseline çevirir (saf hesap; gözden geçirme E2): piksel ekranın pencereye oturduğu
        /// dikdörtgen (<paramref name="viewRect"/>) dışındaysa false.
        /// </summary>
        public static bool ScreenToUi(Rect viewRect, int width, int height, Vector2 screen, out Vector2Int pixel)
        {
            pixel = default;
            if (!PixelMath.ScreenToTarget(viewRect, width, height, screen, out Vector2 target))
            {
                return false;
            }
            pixel = TargetToUi(target, width, height);
            return true;
        }

        private static Vector2Int TargetToUi(Vector2 target, int width, int height)
        {
            return new Vector2Int(Mathf.FloorToInt(target.x) - width / 2, Mathf.FloorToInt(target.y) - height / 2);
        }

        // ---------- Tutorial (Ege, 2026-11-24; claude/Tutorial-Tasarimi.md) ----------

        private Core.Play.Tutorial _tutorial;
        private PlacementSession _tutorialSession;
        private readonly List<MoveReport> _tutorialMoves = new List<MoveReport>();
        private int _tutorialVersion = -1;
        private int _tutorialRotation;
        private float _tutorialTurnSeen = -1f;
        private bool _tutorialTurnCounted;
        private bool _tutorialUndo;
        private bool _tutorialSent;
        private RectInt _cardRect;
        private bool _hasCardRect;
        private bool _cardCentered; // kart ortada, okunmayı bekliyor
        private float _cardReadAt = -10f; // kart onaylandığı an (oradan yerine iner)
        private string _cardLineSeen;
        private Core.Play.TutorialStep _cardStepSeen;
        private int _readAckFrame = -1;
        private string _cardShownLine;
        private string _cardPrevLine;
        private float _cardChangedAt = -10f;

        /// <summary>Geçilen adımın kartı yeşil "✓" ile bu kadar kalır (saniye).</summary>
        public const float CardDoneSeconds = 1f;

        /// <summary>Yeni kartın ekranın ortasında belirme süresi (saniye).</summary>
        public const float CardAppearSeconds = 0.4f;

        /// <summary>
        /// Kartın okunması için en az süre (saniye): bundan sonra "Click to continue" çıkar ve oyuncu onaylayabilir. Yeni
        /// kart onaylanana dek ekranın ortasında bekler, oyun girdisi kapalıdır (Ege, 2026-12-09: "her anlatılan cümlenin
        /// okunduğundan ve uygulandığından emin ol"). Satırların uzunluğuyla artar.
        /// </summary>
        public static float ReadSeconds(string line1, string line2) =>
            Mathf.Clamp(0.8f + 0.03f * ((line1 ?? string.Empty).Length + (line2 ?? string.Empty).Length), 1.2f, 2.6f);

        /// <summary>Okuma süresi dolunca kartın altında çıkan onay satırı.</summary>
        public const string ContinueText = "Click to continue";

        /// <summary>Dokunmatikte onay satırı.</summary>
        public const string TouchContinueText = "Tap to continue";

        /// <summary>Kartın ortadan alttaki yerine inme süresi (saniye).</summary>
        public const float CardMoveSeconds = 0.7f;


        /// <summary>
        /// Kartın animasyon hâli (testler için): geçilen adımın ✓ kartı mı; yeni kartın ortadan alttaki yerine ne kadar
        /// indiği (0 ortada, 1 yerinde); belirirken ne kadar aşağıda olduğu (birim). <paramref name="readFor"/>: kart
        /// onaylanalı kaç saniye oldu (okunmadıysa negatif: kart ortada bekler).
        /// </summary>
        public static (bool done, float down, float rise) CardAnimation(float since, bool hadPrevious, float readFor)
        {
            if (hadPrevious && since < CardDoneSeconds)
            {
                return (true, 1f, 0f);
            }
            float t = since - (hadPrevious ? CardDoneSeconds : 0f);
            float appear = Mathf.Clamp01(t / CardAppearSeconds);
            float rise = (1f - (1f - Mathf.Pow(1f - appear, 3f))) * 14f;
            float u = readFor < 0f ? 0f : Mathf.Clamp01(readFor / CardMoveSeconds);
            float down = u * u * (3f - 2f * u); // yumuşak başlar, yumuşak oturur
            return (false, down, rise);
        }

        /// <summary>Kartın oturduğundan beri geçen süre (saniye); henüz oturmadıysa negatif.</summary>
        private float CardSettledFor()
        {
            float read = CardReadFor();
            return read < 0f ? -1f : read - CardMoveSeconds;
        }

        // Kart onaylanalı kaç saniye oldu; okunmadıysa −1.
        private float CardReadFor() => _tutorial != null && _tutorial.IsRead ? Time.unscaledTime - _cardReadAt : -1f;

        // Yeni kartın belirdiği an (önceki dersin ✓ kartından sonra).
        private float CardShownAt => _cardChangedAt + (_cardPrevLine != null ? CardDoneSeconds : 0f);

        /// <summary>Ders kartı ortada okunmayı bekliyor: oyun girdisi kapalı, onay bekleniyor.</summary>
        public bool TutorialAwaitingRead => _tutorial != null && _tutorial.Step != Core.Play.TutorialStep.None && !_tutorial.IsRead;

        /// <summary>Okuma süresi doldu: "Click to continue" görünür, tıklama ya da tuş kartı onaylar.</summary>
        public bool TutorialCanAcknowledge => TutorialAwaitingRead && !IsPaused && _screen == MenuScreen.None
            && Time.unscaledTime - CardShownAt >= ReadSeconds(_tutorial.Line1, _tutorial.Line2);

        /// <summary>Kartı onaylar (okuma süresi dolduysa): kart yerine iner, ders gösterimi başlar, oyun girdisi açılır.</summary>
        public bool AcknowledgeTutorialCard()
        {
            if (!TutorialCanAcknowledge)
            {
                return false;
            }
            _tutorial.Acknowledge();
            _cardReadAt = Time.unscaledTime;
            _readAckFrame = Time.frameCount; // bu tıklama haritaya karo koymasın
            GameAudio.Play(Sound.Click);
            SetInput();
            Refresh();
            return true;
        }

        /// <summary>Dürtmede kartın zıplaması (birim): 1,5 sn'de bir kısa bir sekme.</summary>
        public static float NudgeBounce(float seconds)
        {
            float phase = seconds % 1.5f;
            return phase < 0.35f ? Mathf.Sin(phase / 0.35f * Mathf.PI) * 5f : 0f;
        }

        // Hedef ekranda değil ya da gezegenin arkasındaysa ekran kenarında ok: konumu ve yönü (arayüz birimi).
        private bool TryFocusArrow(int width, int height, out Vector2 position, out Vector2 direction)
        {
            position = default;
            direction = Vector2.up;
            Camera viewCamera = ViewCamera();
            MapView mapView = controller != null ? controller.MapView : null;
            if (_tutorial == null || !_tutorial.HasFocus || viewCamera == null || mapView == null)
            {
                return false;
            }
            CellCoord cell = _tutorial.Focus;
            Vector3 world = mapView.transform.TransformPoint(mapView.CellPoint(cell, 0f));
            Vector3 viewport = viewCamera.WorldToViewportPoint(world);
            var ui = new Vector2((viewport.x - 0.5f) * width, (viewport.y - 0.5f) * height);
            bool faces = QuestTagLayer.FacesCamera(viewCamera, mapView, cell);
            float marginX = width / 2f - 40f, marginY = height / 2f - 40f;
            if (faces && Mathf.Abs(ui.x) < marginX && Mathf.Abs(ui.y) < marginY)
            {
                return false; // hedef görünüyor: halka yeter
            }
            direction = ui.sqrMagnitude > 1f ? ui.normalized : Vector2.up;
            float scale = Mathf.Min(marginX / Mathf.Max(Mathf.Abs(direction.x), 1e-3f), marginY / Mathf.Max(Mathf.Abs(direction.y), 1e-3f));
            position = direction * scale;
            return true;
        }

        // Kalın koyu "✓" (iki çubuk), sol alt köşesi origin.
        private static void AddCheck(MeshBuffer buffer, Vector2 origin, float size)
        {
            float t = size * 0.18f;
            Vector2 a = origin + new Vector2(0f, size * 0.5f);
            Vector2 b = origin + new Vector2(size * 0.38f, size * 0.12f);
            Vector2 c = origin + new Vector2(size, size * 0.95f);
            AddBar(buffer, a, b, t);
            AddBar(buffer, b, c, t);
        }

        private static void AddBar(MeshBuffer buffer, Vector2 from, Vector2 to, float thickness)
        {
            Vector2 along = (to - from).normalized;
            Vector2 side = new Vector2(-along.y, along.x) * (thickness * 0.5f);
            Vector2 cap = along * (thickness * 0.5f);
            PixelUi.AddPolygon(buffer, new[] { from - cap - side, from - cap + side, to + cap + side, to + cap - side }, InkSurface.Paper);
        }

        private static void AddArrow(MeshBuffer buffer, Vector2 position, Vector2 direction)
        {
            Vector2 side = new Vector2(-direction.y, direction.x);
            Vector2 tip = position + direction * 11f;
            Vector2 back = position - direction * 6f;
            PixelUi.AddPolygon(buffer, new[] { tip + direction * 2.5f, back + side * 11f - direction * 1.5f, back - side * 11f - direction * 1.5f },
                InkSurface.Paper); // koyu çerçeve
            PixelUi.AddPolygon(buffer, new[] { tip, back + side * 8.5f, back - side * 8.5f }, InkSurface.PlusColor);
        }

        /// <summary>Tutorial kartının yeri (arayüz birimi); kart yoksa false (testler için).</summary>
        public bool TryGetTutorialCard(out RectInt rect)
        {
            rect = _cardRect;
            return _hasCardRect;
        }

        /// <summary>
        /// Ders kartı (tutorial = ilk oyun, 2026-11-25): alt ortada küçük beyaz kutu; tek satır ders (varsa altında soluk
        /// ikinci satır ya da mercan/nane renkte oyunun uyarısı); kontrol derslerinde solda fare, sağda tuşlar. İlerleme
        /// noktası, düğme yok. Yapılan ders yeşil "✓" ile kapanır, sonraki aşağıdan kayarak gelir.
        /// </summary>
        private void AddTutorialCard(MeshBuffer buffer, int height, string extra, bool warn)
        {
            const int pad = 6;
            string line1 = _tutorial.Line1;
            string line2 = extra.Length > 0 ? extra : TouchSubText(_tutorial.Step, _tutorial.Line2);
            // Kontrol dersinde solda fare çizimi, sağda tuşlar; yazı ortada kalsın diye iki yan eşit.
            Core.Play.TutorialControl control = _tutorial.Control;
            string[] keys = KeyCaps(_tutorial.ControlKeys);
            int side = Mathf.Max(control != Core.Play.TutorialControl.None ? MouseSide : 0, keys.Length > 0 ? KeysWidth(keys) + 10 : 0);
            // İlk satır sığdığı sürece iki kat büyük (Ege, 2026-12-08: dersler daha açık okunsun).
            int titleScale = CardTitleScale(line1, line2, side);
            int textWidth = Mathf.Max(PixelFont.Measure(line1) * titleScale, PixelFont.Measure(line2));
            int cardWidth = textWidth + 2 * pad + 8 + 2 * side;
            int lineHeight = PixelFont.LineHeight;
            int titleHeight = lineHeight * titleScale;
            // Okunmayı bekleyen kartta onay satırı için yer (süre dolunca "Click to continue" çıkar; kart boyu zıplamasın).
            bool awaiting = TutorialAwaitingRead;
            string continueText = PointerInput.TouchSeen ? TouchContinueText : ContinueText;
            int continueRow = awaiting ? 8 + lineHeight + 2 : 0;
            textWidth = Mathf.Max(textWidth, awaiting ? PixelFont.Measure(continueText) + 8 : 0);
            cardWidth = textWidth + 2 * pad + 8 + 2 * side;
            int textHeight = titleHeight + (line2.Length > 0 ? 4 + lineHeight : 0) + continueRow;
            int cardHeight = Mathf.Max(textHeight + 2 * pad, side > 0 ? 40 : 0);
            (bool doneCard, float down, float rise) = CardAnimation(Time.unscaledTime - _cardChangedAt, _cardPrevLine != null, CardReadFor());
            if (!GameSettings.Current.Animations)
            {
                down = down > 0f ? 1f : 0f; // durağan: ortada bekler, sonra yerine atlar
                rise = 0f;
            }
            int bottom = -height / 2 + CornerMargin;
            int x = ClampCardX(cardWidth);
            if (!doneCard && down < 1f)
            {
                // Önce ekranın ortasında okunur,
                // sonra alttaki yerine iner.
                int centerY = -cardHeight / 2 - Mathf.RoundToInt(rise);
                int centerX = -cardWidth / 2;
                bottom = Mathf.RoundToInt(Mathf.Lerp(centerY, bottom, down));
                x = Mathf.RoundToInt(Mathf.Lerp(centerX, x, down));
            }
            var card = new RectInt(x, bottom, cardWidth, cardHeight);
            _cardCentered = !doneCard && down < 1f;
            if (doneCard)
            {
                // Yapılan dersin kartı: nane zemin, koyu çerçeve, ✓ ve dersin satırı.
                string doneLine = _cardPrevLine ?? string.Empty;
                int doneWidth = PixelFont.Measure(doneLine) + 12 + 6 + 2 * pad + 8;
                card = new RectInt(ClampCardX(doneWidth), bottom, doneWidth, Mathf.Max(lineHeight + 2 * pad, 24));
                _cardRect = card;
                _hasCardRect = true;
                PixelUi.AddRect(buffer, new RectInt(card.x - 2, card.y - 2, card.width + 4, card.height + 4), InkSurface.Paper);
                PixelUi.AddRect(buffer, card, InkSurface.PlusColor);
                int checkSize = 12;
                int textW = PixelFont.Measure(doneLine);
                int startX = card.x + card.width / 2 - (checkSize + 6 + textW) / 2;
                int midY = card.y + card.height / 2;
                AddCheck(buffer, new Vector2(startX, midY - checkSize / 2), checkSize);
                PixelUi.AddText(buffer, doneLine, new Vector2Int(startX + checkSize + 6, midY - PixelFont.GlyphHeight / 2), 1, InkSurface.Paper);
                return;
            }
            if (line1.Length == 0)
            {
                return; // şu an ders yok
            }
            _cardRect = card;
            _hasCardRect = true;
            _cardShownLine = line1;

            // Kutu: koyu çerçeve, beyaz zemin (arayüz malzemesinde Paper koyu, Ink beyaz çizer).
            PixelUi.AddRect(buffer, new RectInt(card.x - 2, card.y - 2, card.width + 4, card.height + 4), warn ? InkSurface.SquareColor : InkSurface.Paper);
            PixelUi.AddRect(buffer, card, InkSurface.Ink);

            // Satırlar kutunun ortasında.
            int cx = card.x + card.width / 2;
            int y = card.y + (card.height + textHeight) / 2 - titleHeight;
            PixelUi.AddCenteredText(buffer, line1, cx, y + PixelFont.Below * titleScale, titleScale, InkSurface.Paper);
            if (line2.Length > 0)
            {
                y -= 4 + lineHeight;
                if (extra.Length > 0)
                {
                    int w = PixelFont.Measure(line2) + 8;
                    PixelUi.AddRect(buffer, new RectInt(cx - w / 2, y - 1, w, lineHeight + 2), warn ? InkSurface.SquareColor : InkSurface.PlusColor);
                }
                PixelUi.AddCenteredText(buffer, line2, cx, y + PixelFont.Below, 1, extra.Length > 0 ? InkSurface.Paper : InkSurface.MutedText);
            }
            if (awaiting && TutorialCanAcknowledge)
            {
                // Onay satırı: nane şerit üstünde koyu yazı; oyuncu tıklayınca (ya da Space / Enter) kart yerine iner.
                y -= 8 + lineHeight;
                int w = PixelFont.Measure(continueText) + 8;
                PixelUi.AddRect(buffer, new RectInt(cx - w / 2, y - 1, w, lineHeight + 2), InkSurface.PlusColor);
                PixelUi.AddCenteredText(buffer, continueText, cx, y + PixelFont.Below, 1, InkSurface.Paper);
            }

            // Fare ve tuşlar: ilgili düğme nane renkte, tıklanıyormuş gibi basılır; tuşlar sırayla yanar.
            float controlTime = Time.unscaledTime - _cardChangedAt;
            int controlY = card.y + card.height / 2;
            if (control != Core.Play.TutorialControl.None)
            {
                AddMouse(buffer, new Vector2(card.x + side / 2f + 2f, controlY), control, controlTime);
            }
            if (keys.Length > 0)
            {
                AddKeyCaps(buffer, keys, new Vector2(card.xMax - side / 2f - 2f, controlY), controlTime);
            }
        }
        // ---------- Ders gösterimi (Ege, 2026-12-09: "tutorial hamlelerinin her biri için animasyon ... animasyonlu
        // şekilde göster ne yapması gerektiğini") ----------

        /// <summary>Gösterimin bir turu (saniye): imleç karttan hedefe süzülür, tıklar, bir an bekler.</summary>
        public const float DemoCycleSeconds = 3f;

        /// <summary>Gösterim kaç tur oynar, sonra ne kadar dinlenir (saniye; sakin kalsın, ekranı hep meşgul etmesin).</summary>
        public const int DemoCycles = 2;

        public const float DemoRestSeconds = 4f;

        /// <summary>Gösterimin hâli (testler için): görünür mü, imlecin yolu (0 kartta, 1 hedefte), basılı mı, halka (0..1; yoksa −1).</summary>
        public static (bool visible, float travel, bool pressed, float ring) DemoFrame(float t)
        {
            if (t < 0f)
            {
                return (false, 0f, false, -1f);
            }
            float period = DemoCycles * DemoCycleSeconds + DemoRestSeconds;
            float inPeriod = t % period;
            if (inPeriod >= DemoCycles * DemoCycleSeconds)
            {
                return (false, 0f, false, -1f);
            }
            float c = inPeriod % DemoCycleSeconds;
            float u = Mathf.Clamp01(c / 1.2f);
            float travel = u * u * (3f - 2f * u);
            bool pressed = c >= 1.35f && c < 1.65f;
            float ring = c >= 1.35f && c < 2.3f ? (c - 1.35f) / 0.95f : -1f;
            return (true, travel, pressed, ring);
        }

        // Kart yerine oturunca dersin hareketi ekranda oynar: koyma/eşleşme/görev/delik derslerinde nane imleç karttan
        // hedef hücreye süzülüp tıklar; döndürmede hücrenin üstünde sağ tık ve dönen ok; çevirmede gezegen üstünde sürükleme.
        private void AddTutorialDemo(MeshBuffer buffer, int width, int height)
        {
            if (_tutorial == null || _tutorial.Step == Core.Play.TutorialStep.None || !_hasCardRect || _cardCentered || IsPaused)
            {
                return;
            }
            float t = CardSettledFor();
            if (!GameSettings.Current.Animations)
            {
                t = t >= 0f ? 1.5f : -1f; // durağan: imleç hedefin üstünde, basılı
            }
            (bool visible, float travel, bool pressed, float ring) = DemoFrame(t);
            if (!visible)
            {
                return;
            }
            Core.Play.TutorialStep step = _tutorial.Step;
            var start = new Vector2(_cardRect.x + _cardRect.width / 2f, _cardRect.yMax + 6f);
            if (step == Core.Play.TutorialStep.Turn)
            {
                // Gezegenin üstünde sola sağa sürükleme: fare, iki yanında oklar; basılıyken kayar.
                float sway = Mathf.Sin(t / DemoCycleSeconds * 2f * Mathf.PI);
                float reach = Mathf.Min(width, height) * 0.16f;
                var at = new Vector2(sway * reach, height * 0.04f);
                AddDragTrail(buffer, new Vector2(-reach, at.y), new Vector2(reach, at.y), sway);
                AddMouse(buffer, at, Core.Play.TutorialControl.MiddleDrag, t);
                return;
            }
            if (!TryDemoTarget(step, width, height, out Vector2 target))
            {
                return;
            }
            if (step == Core.Play.TutorialStep.Rotate)
            {
                // Hücrenin yanında sağ tık; hücrenin çevresinde dönen ok.
                AddSpinArrow(buffer, target, 26f, t);
                AddMouse(buffer, target + new Vector2(42f, -6f), Core.Play.TutorialControl.RightClick, t);
                return;
            }
            Vector2 at2 = Vector2.Lerp(start, target, travel);
            // Yol hafif yay çizer (düz çizgiden daha yumuşak).
            at2 += new Vector2(0f, Mathf.Sin(travel * Mathf.PI) * 30f);
            if (ring >= 0f)
            {
                AddRing(buffer, target, 6f + 22f * ring, Mathf.Lerp(3f, 1f, ring));
            }
            AddPointer(buffer, at2 + (pressed ? new Vector2(1f, -1f) : Vector2.zero));
        }

        // Dersin hedefi (arayüz birimi): dersin halkası varsa o hücre; görevde görevin alanına değen boş hücre; yoksa
        // kameraya bakan ve ekranın ortasına en yakın boş komşu hücre.
        private bool TryDemoTarget(Core.Play.TutorialStep step, int width, int height, out Vector2 target)
        {
            target = default;
            Camera viewCamera = ViewCamera();
            MapView mapView = controller != null ? controller.MapView : null;
            if (viewCamera == null || mapView == null || _session == null)
            {
                return false;
            }
            var candidates = new List<CellCoord>();
            if (step == Core.Play.TutorialStep.Quest && _session.Quests != null)
            {
                foreach (Quest quest in _session.Quests.OpenQuests)
                {
                    var open = new List<(CellCoord cell, CellEdge edge)>();
                    QuestBook.GetOpenEdges(_session.Map, quest, open);
                    foreach ((CellCoord cell, CellEdge edge) in open)
                    {
                        CellCoord next = cell.Neighbor(edge);
                        if (!_session.Map.IsOccupied(next))
                        {
                            candidates.Add(next);
                        }
                    }
                }
            }
            else if (_tutorial.HasFocus && !_session.Map.IsOccupied(_tutorial.Focus))
            {
                candidates.Add(_tutorial.Focus);
            }
            if (candidates.Count == 0)
            {
                candidates.AddRange(_session.Map.GetFrontierSorted());
            }
            float best = float.MaxValue;
            bool found = false;
            foreach (CellCoord cell in candidates)
            {
                if (!QuestTagLayer.FacesCamera(viewCamera, mapView, cell))
                {
                    continue;
                }
                Vector3 viewport = viewCamera.WorldToViewportPoint(mapView.transform.TransformPoint(mapView.CellPoint(cell, 0f)));
                var ui = new Vector2((viewport.x - 0.5f) * width, (viewport.y - 0.5f) * height);
                float d = ui.sqrMagnitude;
                if (d < best)
                {
                    best = d;
                    target = ui;
                    found = true;
                }
            }
            return found;
        }

        // Nane imleç (ok): uç noktası (0,0); koyu çerçeveli. İki dışbükey parça: baş üçgeni ve sap.
        private static void AddPointer(MeshBuffer buffer, Vector2 tip)
        {
            Vector2[] head = { new Vector2(0f, 0f), new Vector2(0f, -19f), new Vector2(13f, -13f) };
            Vector2[] stem = { new Vector2(5f, -13f), new Vector2(8.5f, -13f), new Vector2(12f, -21f), new Vector2(8.5f, -22.5f) };
            PixelUi.AddPolygon(buffer, Grow(head, tip, 2.2f), InkSurface.Paper);
            PixelUi.AddPolygon(buffer, Grow(stem, tip, 2.2f), InkSurface.Paper);
            PixelUi.AddPolygon(buffer, Offset(head, tip), InkSurface.PlusColor);
            PixelUi.AddPolygon(buffer, Offset(stem, tip), InkSurface.PlusColor);
        }

        private static Vector2[] Offset(Vector2[] points, Vector2 by)
        {
            var result = new Vector2[points.Length];
            for (int i = 0; i < points.Length; i++)
            {
                result[i] = points[i] + by;
            }
            return result;
        }

        // Dışbükey çokgeni ağırlık merkezinden dışa doğru büyütür (çerçeve için).
        private static Vector2[] Grow(Vector2[] points, Vector2 by, float amount)
        {
            Vector2 center = Vector2.zero;
            foreach (Vector2 p in points)
            {
                center += p;
            }
            center /= points.Length;
            var result = new Vector2[points.Length];
            for (int i = 0; i < points.Length; i++)
            {
                Vector2 away = points[i] - center;
                result[i] = points[i] + (away.sqrMagnitude > 1e-6f ? away.normalized * amount : Vector2.zero) + by;
            }
            return result;
        }

        // Tıklama halkası: hedefin çevresinde genişleyen nane çember.
        private static void AddRing(MeshBuffer buffer, Vector2 center, float radius, float thickness)
        {
            const int segments = 24;
            for (int i = 0; i < segments; i++)
            {
                float a0 = 2f * Mathf.PI * i / segments, a1 = 2f * Mathf.PI * (i + 1) / segments;
                AddSegment(buffer, center + new Vector2(Mathf.Cos(a0), Mathf.Sin(a0)) * radius,
                    center + new Vector2(Mathf.Cos(a1), Mathf.Sin(a1)) * radius, thickness, InkSurface.PlusColor);
            }
        }

        // Dönen ok: hücrenin çevresinde dörtte üç yay, ucunda üçgen; saat yönünde yavaşça döner.
        private static void AddSpinArrow(MeshBuffer buffer, Vector2 center, float radius, float t)
        {
            const int segments = 18;
            float spin = -t * 1.6f;
            float sweep = 1.5f * Mathf.PI;
            Vector2 Point(float a) => center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius;
            for (int i = 0; i < segments; i++)
            {
                float a0 = spin + sweep * i / segments, a1 = spin + sweep * (i + 1) / segments;
                AddSegment(buffer, Point(a0), Point(a1), 4.5f, InkSurface.Paper);
            }
            for (int i = 0; i < segments; i++)
            {
                float a0 = spin + sweep * i / segments, a1 = spin + sweep * (i + 1) / segments;
                AddSegment(buffer, Point(a0), Point(a1), 2.5f, InkSurface.PlusColor);
            }
            // Ok başı yayın başında, saat yönünü gösterir.
            Vector2 tip = Point(spin - 0.35f);
            Vector2 along = (tip - Point(spin)).normalized;
            Vector2 side = new Vector2(-along.y, along.x);
            Vector2 back = Point(spin);
            PixelUi.AddPolygon(buffer, new[] { tip + along * 2f, back + side * 8f, back - side * 8f }, InkSurface.Paper);
            PixelUi.AddPolygon(buffer, new[] { tip, back + side * 5.5f, back - side * 5.5f }, InkSurface.PlusColor);
        }

        // Sürükleme izi: iki uç arasında soluk çizgi, uçlarda oklar; gidilen yönün oku koyu.
        private static void AddDragTrail(MeshBuffer buffer, Vector2 left, Vector2 right, float sway)
        {
            AddSegment(buffer, left, right, 2f, InkSurface.Muted);
            for (int s = -1; s <= 1; s += 2)
            {
                Vector2 end = s < 0 ? left : right;
                var tip = end + new Vector2(s * 8f, 0f);
                InkSurface ink = sway * s > 0.2f ? InkSurface.Paper : InkSurface.Muted;
                PixelUi.AddPolygon(buffer, new[] { tip, end + new Vector2(0f, 6f), end + new Vector2(0f, -6f) }, ink);
            }
        }

        /// <summary>Dokunmatikte ders kartının ikinci satırı dokunma diliyle (fare ve tuş yerine).</summary>
        public static string TouchSubText(Core.Play.TutorialStep step, string mouseText)
        {
            if (!PointerInput.TouchSeen)
            {
                return mouseText;
            }
            switch (step)
            {
                case Core.Play.TutorialStep.Place: return "Tap a spot next to a tile twice · no rush";
                case Core.Play.TutorialStep.Rotate: return "Use the Rotate button until colors meet";
                case Core.Play.TutorialStep.Turn: return "Drag a finger to spin the planet";
                default: return mouseText;
            }
        }

        /// <summary>
        /// Ders kartının ilk satırının ölçeği: sol alttaki düğmelerle deste kutusu arasına iki kat büyük sığıyorsa 2,
        /// sığmıyorsa 1.
        /// </summary>
        private int CardTitleScale(string line1, string line2, int side)
        {
            int screenWidth = UiWidth;
            int deckWidth = _hasDeckRect ? _deckRect.width : DeckPanelWidth;
            int room = screenWidth - 2 * CornerMargin - LeftButtonsWidth() - deckWidth - 2 * DeckPanelMargin - 2 * ButtonGap;
            int wide = Mathf.Max(PixelFont.Measure(line1) * 2, PixelFont.Measure(line2)) + 12 + 8 + 2 * side;
            return wide <= room ? 2 : 1;
        }

        // Ders kartının sol kenarı: ortada; deste kutusuna binecekse sola kayar (sol alttaki düğmeleri geçmeden).
        private int ClampCardX(int width)
        {
            int x = -width / 2;
            if (_hasDeckRect && x + width > _deckRect.x - ButtonGap)
            {
                x = _deckRect.x - ButtonGap - width;
            }
            int width0 = UiWidth;
            int leftLimit = -width0 / 2 + CornerMargin + LeftButtonsWidth() + ButtonGap;
            int rightLimit = _hasDeckRect ? _deckRect.x - ButtonGap : width0 / 2 - CornerMargin;
            if (x < leftLimit)
            {
                // Sol alttaki düğmelere binmesin (QA, 2026-12-09: uzun ilk satır "?" düğmesini örtüyordu); sığmıyorsa ortada.
                x = leftLimit + width <= rightLimit ? leftLimit : Mathf.Max(x, Mathf.Min(leftLimit, -width / 2));
            }
            return x;
        }

        // Alt ortadaki şerit: ortada; deste kutusuna binecekse sola kayar; sol alttaki düğmelere de binecekse düğmelerin
        // üstüne çıkar (dar ekranda ve büyük arayüzde).
        private RectInt FitHintStrip(RectInt strip, int width, int height)
        {
            int rightLimit = _hasDeckRect ? _deckRect.x - ButtonGap : width / 2 - CornerMargin;
            int leftLimit = -width / 2 + CornerMargin + LeftButtonsWidth() + ButtonGap;
            if (strip.xMax > rightLimit)
            {
                strip.x = rightLimit - strip.width;
            }
            if (strip.x < leftLimit)
            {
                strip.y += PixelUi.ButtonHeight(1) + 2 * ButtonGap; // yan yana sığmıyor: düğmelerin üstüne
                strip.x = Mathf.Max(-width / 2 + CornerMargin, Mathf.Min(-strip.width / 2, rightLimit - strip.width));
            }
            return strip;
        }

        // Sol alttaki düğmelerin (Menü, Geri al, Döndür, ?) kapladığı genişlik.
        private int LeftButtonsWidth()
        {
            int w = 0;
            foreach (HudButtonSlot slot in _slots)
            {
                if (slot.Id == HudButton.Menu || slot.Id == HudButton.Undo || slot.Id == HudButton.RotateTile || slot.Id == HudButton.Help)
                {
                    w = Mathf.Max(w, slot.Rect.xMax - (-UiWidth / 2 + CornerMargin));
                }
            }
            return w;
        }

        // ---------- Kontrol çizimi (Ege, 2026-11-25: kontroller fareyle gösterilerek anlatılsın) ----------

        /// <summary>Fare çiziminin kartta kapladığı yan genişlik.</summary>
        private const int MouseSide = 42;

        /// <summary>Tıklama döngüsü (saniye): her döngünün başında düğme basılı.</summary>
        public const float ClickCycleSeconds = 1.4f;

        private const float ClickPressSeconds = 0.4f;
        private const float KeySeconds = 0.6f;
        private const int KeyCap = 13;
        private const int KeyGap = 2;

        /// <summary>Kontrol çiziminin <paramref name="t"/> saniyedeki hâli: düğme basılı mı, fare yana ne kadar kaydı, hangi tuş yanıyor.</summary>
        public static (bool pressed, int sway, int key) ControlFrame(float t, int keyCount)
        {
            if (!GameSettings.Current.Animations)
            {
                return (true, 0, -1); // durağan: düğme ve bütün tuşlar yanık
            }
            t = Mathf.Max(0f, t);
            bool pressed = t % ClickCycleSeconds < ClickPressSeconds;
            int sway = Mathf.RoundToInt(3f * Mathf.Sin(t / ClickCycleSeconds * 2f * Mathf.PI));
            int key = keyCount > 0 ? Mathf.FloorToInt(t / KeySeconds) % keyCount : -1;
            return (pressed, sway, key);
        }

        private static string[] KeyCaps(string keys) =>
            string.IsNullOrEmpty(keys) ? System.Array.Empty<string>() : keys.Split(' ');

        /// <summary>Tuşların genişliği: dört tuş W üstte, A S D altta; yoksa yan yana.</summary>
        private static int KeysWidth(string[] keys)
        {
            int columns = keys.Length == 4 ? 3 : keys.Length;
            return columns * KeyCap + (columns - 1) * KeyGap;
        }

        private static void AddSegment(MeshBuffer buffer, Vector2 a, Vector2 b, float width, InkSurface surface)
        {
            Vector2 n = (b - a).normalized;
            var across = new Vector2(-n.y, n.x) * (width * 0.5f);
            PixelUi.AddPolygon(buffer, new[] { a - across, b - across, b + across, a + across }, surface);
        }

        /// <summary>Kapsül (farenin gövdesi): <paramref name="r"/> yarı genişlik, <paramref name="h"/> yarı yükseklik.</summary>
        private static void AddCapsule(MeshBuffer buffer, Vector2 c, float r, float h, InkSurface surface)
        {
            const int segments = 10;
            var points = new List<Vector2>(2 * segments + 2);
            for (int i = 0; i <= segments; i++)
            {
                float a = Mathf.PI * i / segments;
                points.Add(new Vector2(c.x + r * Mathf.Cos(a), c.y + h - r + r * Mathf.Sin(a)));
            }
            for (int i = 0; i <= segments; i++)
            {
                float a = Mathf.PI + Mathf.PI * i / segments;
                points.Add(new Vector2(c.x + r * Mathf.Cos(a), c.y - h + r + r * Mathf.Sin(a)));
            }
            PixelUi.AddPolygon(buffer, points, surface);
        }

        /// <summary>Farenin sol ya da sağ düğmesinin alanı (üst yay ile ayırma çizgisi arası).</summary>
        private static void AddMouseButton(MeshBuffer buffer, Vector2 c, float r, float h, float splitY, bool left, InkSurface surface)
        {
            const int segments = 6;
            float sign = left ? -1f : 1f;
            float arcY = c.y + h - r;
            var points = new List<Vector2> { new Vector2(c.x, splitY), new Vector2(c.x + sign * r, splitY) };
            for (int i = 0; i <= segments; i++)
            {
                float a = Mathf.PI * 0.5f * i / segments; // yandan tepeye
                points.Add(new Vector2(c.x + sign * r * Mathf.Cos(a), arcY + r * Mathf.Sin(a)));
            }
            if (!left)
            {
                points.Reverse();
            }
            PixelUi.AddPolygon(buffer, points, surface);
        }

        /// <summary>
        /// Fare çizimi: koyu çerçeveli beyaz gövde, iki düğme ve tekerlek. Adımın düğmesi nane renkte; tıklanırken fare bir
        /// birim iner ve düğmenin üstünde kısa çizgiler belirir. Orta tuş sürüklemede fare iki yana kayar, yanlarında oklar.
        /// </summary>
        private static void AddMouse(MeshBuffer buffer, Vector2 center, Core.Play.TutorialControl control, float t)
        {
            const float r = 9f, h = 15f;
            (bool pressed, int sway, _) = ControlFrame(t, 0);
            bool drag = control == Core.Play.TutorialControl.MiddleDrag;
            var c = new Vector2(center.x + (drag ? sway : 0), center.y - (pressed && !drag ? 1f : 0f));
            float splitY = c.y + 1f;
            InkSurface dark = InkSurface.Paper, white = InkSurface.Ink, mint = InkSurface.PlusColor;

            AddCapsule(buffer, c, r + 1.5f, h + 1.5f, dark);
            AddCapsule(buffer, c, r, h, white);
            if (control == Core.Play.TutorialControl.LeftClick || control == Core.Play.TutorialControl.RightClick)
            {
                bool left = control == Core.Play.TutorialControl.LeftClick;
                AddMouseButton(buffer, c, r, h, splitY, left, mint);
                if (pressed)
                {
                    // Tıklama çizgileri: düğmenin dış üst köşesinden üç kısa ışın.
                    float sign = left ? -1f : 1f;
                    var origin = new Vector2(c.x + sign * (r - 1f), c.y + h + 1f);
                    for (int i = 0; i < 3; i++)
                    {
                        float a = (90f + sign * (20f + 35f * i)) * Mathf.Deg2Rad;
                        var dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                        AddSegment(buffer, origin + dir * 3f, origin + dir * 8f, 1.5f, dark);
                    }
                }
            }
            // Düğmeleri ayıran çizgiler.
            PixelUi.AddRect(buffer, new RectInt(Mathf.RoundToInt(c.x - r), Mathf.RoundToInt(splitY - 0.5f), Mathf.RoundToInt(2f * r), 1), dark);
            PixelUi.AddRect(buffer, new RectInt(Mathf.RoundToInt(c.x - 0.5f), Mathf.RoundToInt(splitY), 1, Mathf.RoundToInt(h + c.y - splitY)), dark);
            // Tekerlek: orta tuşta nane, basılıyken dolu.
            var wheel = new RectInt(Mathf.RoundToInt(c.x - 2.5f), Mathf.RoundToInt(c.y + 3f), 5, 8);
            PixelUi.AddRect(buffer, wheel, dark);
            PixelUi.AddRect(buffer, new RectInt(wheel.x + 1, wheel.y + 1, 3, 6), drag ? mint : white);
            if (drag)
            {
                // Sürükleme okları: farenin iki yanında, kayma yönünde koyu.
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = center.x + s * (r + 7f);
                    var tip = new Vector2(x + s * 3f, center.y);
                    InkSurface arrow = sway * s > 0 ? dark : InkSurface.Muted;
                    PixelUi.AddPolygon(buffer, new[] { tip, new Vector2(x - s * 1f, center.y + 4f), new Vector2(x - s * 1f, center.y - 4f) }, arrow);
                }
            }
        }

        /// <summary>Tuşlar: koyu çerçeveli kapaklar, harf ortada; sırayla biri nane renkte yanar (animasyon kapalıysa hepsi).</summary>
        private static void AddKeyCaps(MeshBuffer buffer, string[] keys, Vector2 center, float t)
        {
            (_, _, int lit) = ControlFrame(t, keys.Length);
            bool grid = keys.Length == 4; // W A S D: W üstte ortada
            int width = KeysWidth(keys);
            int height = grid ? 2 * KeyCap + KeyGap : KeyCap;
            int left = Mathf.RoundToInt(center.x - width / 2f);
            int bottom = Mathf.RoundToInt(center.y - height / 2f);
            for (int i = 0; i < keys.Length; i++)
            {
                int column = grid ? (i == 0 ? 1 : i - 1) : i;
                int row = grid && i == 0 ? 1 : 0;
                var cap = new RectInt(left + column * (KeyCap + KeyGap), bottom + row * (KeyCap + KeyGap), KeyCap, KeyCap);
                bool on = lit < 0 || lit == i;
                PixelUi.AddRect(buffer, cap, InkSurface.Paper);
                PixelUi.AddRect(buffer, new RectInt(cap.x + 1, cap.y + 1 + (on ? 0 : 1), cap.width - 2, cap.height - 2 - (on ? 0 : 1)), on ? InkSurface.PlusColor : InkSurface.Ink);
                int textW = PixelFont.Measure(keys[i]);
                PixelUi.AddText(buffer, keys[i], new Vector2Int(cap.x + (cap.width - textW) / 2 + 1, cap.y + (cap.height - PixelFont.GlyphHeight) / 2), 1, InkSurface.Paper);
            }
        }

        // ---------- Cila (Ege, 2026-11-25: efekt, ses, ödül) ----------

        /// <summary>Karonun üstünden yükselen puan yazısının süresi (saniye).</summary>
        public const float PopupSeconds = 1.3f;

        /// <summary>Puan yazısının yükseldiği yükseklik (arayüz birimi).</summary>
        public const float PopupRise = 26f;

        /// <summary>Skorun sayarak yükselme süresi (saniye).</summary>
        public const float ScoreRollSeconds = 0.6f;

        /// <summary>Gezegen eşiği ve yeni rekor şeridinin süresi (saniye).</summary>
        public const float BannerSeconds = 2.6f;

        private readonly List<(CellCoord cell, string text, float at, bool bright)> _popups = new List<(CellCoord, string, float, bool)>();
        private string _bannerText = string.Empty;
        private float _bannerAt, _bannerUntil;
        private int _scoreFrom, _scoreTo;
        private float _scoreAt = -100f;

        private bool BannerActive => Time.unscaledTime < _bannerUntil;
        private RectInt _bannerRect;
        private bool _hasBannerRect;

        /// <summary>Son ödül şeridinin yazısı (görünmüyorsa boş; testler için).</summary>
        public string BannerText => BannerActive ? _bannerText : string.Empty;

        /// <summary>Uçan puan yazıları (testler için).</summary>
        public int PopupCount => _popups.Count;

        /// <summary>
        /// Hamlenin puan yazısı: "+35", seride "+35  3 in a row". Seri puanı çarpmaz; "x3" çarpan sanılıyordu (UI turu,
        /// 2026-11-29).
        /// </summary>
        public static string PopupText(RewardEvent reward)
        {
            string text = "+" + reward.Points;
            return reward.ShowsStreak ? text + "  " + reward.Streak + " in a row" : text;
        }

        private void OnReward(RewardEvent reward)
        {
            float now = Time.unscaledTime;
            if (reward.Points > 0)
            {
                _popups.Add((reward.Cell, PopupText(reward), now + PlacementController.DropSeconds, reward.Perfect || reward.ShowsStreak));
            }
            _scoreFrom = DisplayedScore();
            _scoreTo = _session != null ? _session.Score : 0;
            _scoreAt = now + PlacementController.DropSeconds;
            if (reward.NewBest || reward.MilestonePercent > 0)
            {
                _bannerText = reward.NewBest ? RewardTracker.NewBestText : RewardTracker.MilestoneText(reward.MilestonePercent);
                _bannerAt = now + 0.3f;
                _bannerUntil = _bannerAt + BannerSeconds;
                StartConfetti(reward.NewBest ? ConfettiCount : ConfettiCount / 3);
            }
        }

        // ---------- Görev tamamlandı (Ege, 2026-11-26: efekt ve yazı, sonra karolar desteye uçar) ----------

        /// <summary>"QUEST COMPLETE!" yazısının görünme süresi (saniye).</summary>
        public const float QuestTextSeconds = 1.5f;

        /// <summary>Karoların uçuşa başlama anı (yazıdan sonra), aralarındaki gecikme ve tek uçuşun süresi (saniye).</summary>
        public const float QuestFlyStart = 0.55f;
        public const float QuestFlyStagger = 0.09f;
        public const float QuestFlySeconds = 0.75f;

        /// <summary>Görev tamamlanınca ekranda çıkan yazı.</summary>
        public const string QuestCompleteText = "QUEST COMPLETE!";

        private readonly List<(CellCoord cell, float at, int tiles, InkSurface color)> _questFx = new List<(CellCoord, float, int, InkSurface)>();

        /// <summary>Görev efekti sürüyor mu (testler için).</summary>
        public bool QuestFxActive => _questFx.Count > 0;

        /// <summary>Görev efektinin süresi (yazı ve bütün karoların uçuşu).</summary>
        public static float QuestFxSeconds(int tiles) =>
            Mathf.Max(QuestTextSeconds, QuestFlyStart + QuestFlyStagger * Mathf.Max(0, tiles - 1) + QuestFlySeconds);

        /// <summary>
        /// Uçan <paramref name="index"/>. karonun <paramref name="t"/> (görev bitişinden beri saniye) anındaki yeri: görevin
        /// yerinden desteye yukarı kavisli bir yol; henüz kalkmadıysa ya da indiyse false.
        /// </summary>
        public static bool FlyingTile(int index, float t, Vector2 from, Vector2 to, out Vector2 position, out float u)
        {
            float start = QuestFlyStart + QuestFlyStagger * index;
            u = (t - start) / QuestFlySeconds;
            position = from;
            if (u < 0f || u >= 1f)
            {
                return false;
            }
            float e = u * u * (3f - 2f * u);
            Vector2 control = (from + to) * 0.5f + new Vector2(0f, 60f + 12f * index);
            position = Vector2.Lerp(Vector2.Lerp(from, control, e), Vector2.Lerp(control, to, e), e);
            return true;
        }

        private void StartQuestFx(MoveReport report)
        {
            int tiles = report.QuestTilesGained;
            Quest quest = report.CompletedQuests.Count > 0 ? report.CompletedQuests[0] : default;
            CellCoord cell = report.CompletedQuests.Count > 0 && quest.IsOnMap ? quest.Cell : report.Cell;
            InkSurface color = report.CompletedQuests.Count > 0 && quest.Kind != QuestKind.Track ? PixelUi.NeedColor(quest.Type) : InkSurface.PlusColor;
            float at = Time.unscaledTime + PlacementController.DropSeconds;
            _questFx.Add((cell, at, tiles, color));
            // Her karo desteye inerken yükselen bir "ding"; son karo inince sayaç zıplar ve "+n" yükselir.
            for (int i = 0; i < tiles; i++)
            {
                GameAudio.PlayDelayed(Sound.Streak, PlacementController.DropSeconds + QuestFlyStart + QuestFlyStagger * i + QuestFlySeconds,
                    1f + 0.08f * i);
            }
            _pulseAt = at + QuestFlyStart + QuestFlyStagger * Mathf.Max(0, tiles - 1) + QuestFlySeconds;
            _pulseTiles = tiles;
        }

        /// <summary>QA çekimi: görev efektini <paramref name="seconds"/> saniye ilerlemiş gösterir.</summary>
        public void ShowQuestFxForQa(CellCoord cell, int tiles, float seconds)
        {
            _questFx.Clear();
            _questFx.Add((cell, Time.unscaledTime - seconds, tiles, InkSurface.SquareColor));
            _shownText = null;
            Refresh();
        }

        // Görev efekti: yazı (görevin yerinde, hafif yükselir), genişleyen halka ve parıltılar, sonra desteye uçan karolar.
        private void AddQuestFx(MeshBuffer buffer, int width, int height)
        {
            float now = Time.unscaledTime;
            _questFx.RemoveAll(fx => now - fx.at >= QuestFxSeconds(fx.tiles));
            if (_questFx.Count == 0)
            {
                return;
            }
            Camera viewCamera = ViewCamera();
            MapView mapView = controller != null ? controller.MapView : null;
            Vector2 deck = _hasDeckRect ? new Vector2(_deckRect.x + 28f, _deckRect.y + _deckRect.height * 0.55f)
                : new Vector2(width / 2f - 60f, -height / 2f + 40f);
            bool animate = GameSettings.Current.Animations;
            foreach ((CellCoord cell, float at, int tiles, InkSurface color) in _questFx)
            {
                float t = now - at;
                if (t < 0f)
                {
                    continue;
                }
                Vector2 origin = Vector2.zero;
                if (viewCamera != null && mapView != null && QuestTagLayer.FacesCamera(viewCamera, mapView, cell))
                {
                    Vector3 viewport = viewCamera.WorldToViewportPoint(mapView.transform.TransformPoint(mapView.CellPoint(cell, 0f)));
                    origin = new Vector2((viewport.x - 0.5f) * width, (viewport.y - 0.5f) * height);
                }
                // Patlama: genişleyen halka ve dört parıltı (ilk 0,5 sn).
                if (animate && t < 0.5f)
                {
                    float u = t / 0.5f;
                    float radius = 8f + 34f * (1f - (1f - u) * (1f - u));
                    float thick = 4f * (1f - u) + 0.8f;
                    QuestTagLayerArc(buffer, origin, radius - thick, radius, color);
                    for (int i = 0; i < 4; i++)
                    {
                        float a = (45f + 90f * i) * Mathf.Deg2Rad;
                        Vector2 p = origin + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (radius + 6f);
                        AddStar(buffer, p, 6f * (1f - u) + 1.5f, InkSurface.TriangleColor);
                    }
                }
                // Yazı: görevin üstünde, hafifçe yükselir; sonunda incelerek kapanır.
                if (t < QuestTextSeconds)
                {
                    float u = t / QuestTextSeconds;
                    float lift = animate ? 22f + 14f * (1f - (1f - u) * (1f - u)) : 28f;
                    int scale = 2;
                    int tw = PixelFont.Measure(QuestCompleteText) * scale;
                    int th = PixelFont.GlyphHeight * scale;
                    int shrink = u > 0.85f && animate ? Mathf.RoundToInt((u - 0.85f) / 0.15f * (th / 2f + 4)) : 0;
                    var pill = new RectInt(Mathf.RoundToInt(origin.x - tw / 2f) - 6, Mathf.RoundToInt(origin.y + lift) - 4 + shrink,
                        tw + 12, th + 8 - 2 * shrink);
                    if (pill.height > 4)
                    {
                        PixelUi.AddRect(buffer, new RectInt(pill.x - 2, pill.y - 2, pill.width + 4, pill.height + 4), InkSurface.Paper);
                        PixelUi.AddRect(buffer, pill, InkSurface.PlusColor);
                        if (shrink == 0)
                        {
                            PixelUi.AddText(buffer, QuestCompleteText, new Vector2Int(pill.x + 6, pill.y + 4), scale, InkSurface.Paper);
                        }
                    }
                }
                // Uçan karolar: küçük beşgenler, görevin renginde şeritli; desteye yaklaştıkça küçülür.
                for (int i = 0; i < tiles; i++)
                {
                    if (!animate)
                    {
                        break;
                    }
                    if (FlyingTile(i, t, origin + new Vector2(0f, 10f), deck, out Vector2 p, out float u))
                    {
                        float size = Mathf.Lerp(8f, 5f, u);
                        AddFlyingTile(buffer, p, size, color);
                    }
                }
            }
        }

        // Halka (tam): QuestTagLayer'daki yay çiziminin tam halka hâli.
        private static void QuestTagLayerArc(MeshBuffer buffer, Vector2 center, float inner, float outer, InkSurface surface)
        {
            const int segments = 28;
            for (int i = 0; i < segments; i++)
            {
                float a0 = 2f * Mathf.PI * i / segments, a1 = 2f * Mathf.PI * (i + 1) / segments;
                var d0 = new Vector2(Mathf.Cos(a0), Mathf.Sin(a0));
                var d1 = new Vector2(Mathf.Cos(a1), Mathf.Sin(a1));
                PixelUi.AddPolygon(buffer, new[] { center + d0 * outer, center + d1 * outer, center + d1 * inner, center + d0 * inner }, surface);
            }
        }

        private static void AddStar(MeshBuffer buffer, Vector2 p, float size, InkSurface surface)
        {
            float t = size * 0.3f;
            PixelUi.AddPolygon(buffer, new[] { p + new Vector2(0, size), p + new Vector2(t, 0), p + new Vector2(0, -size), p + new Vector2(-t, 0) }, surface);
            PixelUi.AddPolygon(buffer, new[] { p + new Vector2(size, 0), p + new Vector2(0, t), p + new Vector2(-size, 0), p + new Vector2(0, -t) }, surface);
        }

        // Küçük karo: koyu çerçeveli beyaz beşgen, alt yarısı görevin renginde.
        private static void AddFlyingTile(MeshBuffer buffer, Vector2 c, float size, InkSurface color)
        {
            Vector2[] Pentagon(float s)
            {
                var pts = new Vector2[5];
                for (int k = 0; k < 5; k++)
                {
                    float a = Mathf.PI * 0.5f + 2f * Mathf.PI * k / 5f;
                    pts[k] = c + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * s;
                }
                return pts;
            }
            PixelUi.AddPolygon(buffer, Pentagon(size + 1.5f), InkSurface.Paper);
            PixelUi.AddPolygon(buffer, Pentagon(size), InkSurface.Ink);
            Vector2[] p = Pentagon(size);
            PixelUi.AddPolygon(buffer, new[] { (p[1] + p[2]) * 0.5f, p[2], p[3], (p[3] + p[4]) * 0.5f }, color);
        }

        // ---------- Yeni gezegen açıldı (Ege, 2026-11-25: tebrik, geçiş ve yönlendirme) ----------

        /// <summary>Yeni gezegen açılınca oyun sonu kutusunun başlığı.</summary>
        public const string UnlockTitle = "Congratulations!";

        /// <summary>Gezegen kaplandı ama yeni gezegen açılmadıysa başlık.</summary>
        public const string CompleteTitle = "Well done!"; // alt satır zaten "Planet complete! Score x1.5"

        /// <summary>Yeni gezegenin karşılama şeridinin gecikmesi (saniye): açılış kamerası yaklaşırken belirir.</summary>
        public const float WelcomeDelay = 1.6f;

        /// <summary>Açılan gezegenin satırı: "Globle 2 unlocked: 96 cells".</summary>
        public static string UnlockLine(int level) =>
            LevelProgress.Name(level) + " unlocked: " + Planet.CellCountFor(LevelProgress.PlanetSizeOf(level)) + " cells";

        /// <summary>
        /// Kaplanamayan oyunun sonunda sıradaki hedef: "Cover all 18 cells to unlock Globle 2" (demonun son seviyesinde
        /// "... to finish the demo"); gezegen kaplandıysa, seviye dışıysa ya da sıradaki zaten açıksa boş.
        /// </summary>
        public static string UnlockGoal(PlacementSession session, LevelProgress progress)
        {
            int level = LevelProgress.LevelOf(session.Map.Planet.Size);
            int cells = session.Map.Planet.CellCount;
            if (level <= 0 || session.Map.Count >= cells || level < progress.Unlocked)
            {
                return string.Empty;
            }
            if (level < LevelProgress.PlayableLevels)
            {
                return "Cover all " + cells + " cells to unlock " + LevelProgress.Name(level + 1);
            }
            return LevelProgress.IsDemo && !progress.DemoCompleted ? "Cover all " + cells + " cells to finish the demo" : string.Empty;
        }

        /// <summary>Yeni gezegenin karşılama yazısı; Line'ın ilk çıktığı gezegende yeni kuralı da söyler (QA, 2026-12-09).</summary>
        public static string WelcomeText(int level) =>
            "Welcome to " + LevelProgress.Name(level) + (LevelProgress.HasLines(level) && !LevelProgress.HasLines(level - 1)
                ? "! New: Lines" : "!");

        /// <summary>Line dersinin alt şerit yazısı (ilk Line'lı karo eldeyken, o karo konana kadar).</summary>
        public const string LinesLessonText = "New: Lines meet only Lines or empty spots";

        /// <summary>
        /// Line dersi gösterilsin mi: oyun sürüyor, ilk oyunun dersleri bitti, Line henüz öğrenilmedi ve eldeki karoda Line var.
        /// </summary>
        public static bool ShowsLinesLesson(bool playing, PlacementSession session, GameSettings settings, bool tutorialRunning)
        {
            return playing && !tutorialRunning && session != null && !session.IsOver && session.HasHand && !settings.LinesLearned
                && session.Hand.CountOf(Core.Tiles.EdgeType.Track) > 0;
        }

        /// <summary>
        /// Oyun sonu düğmeleri, yeni gezegen açıldıysa: "New game" yerine "Play Globle 2" (ilk, büyük seçim) ve hemen altında
        /// "Replay Globle 1"; gerisi aynı.
        /// </summary>
        public static void UnlockButtons(List<HudButtonSlot> buttons, int level)
        {
            int index = buttons.FindIndex(b => b.Id == HudButton.NewGame);
            if (index < 0 || level < 2)
            {
                return;
            }
            buttons[index] = new HudButtonSlot(HudButton.PlayNextLevel, "Play " + LevelProgress.Name(level), true, default);
            buttons.Insert(index + 1, new HudButtonSlot(HudButton.ReplayLevel, "Replay " + LevelProgress.Name(level - 1), true, default));
        }

        // Seviyeyi seçip yeni oyun başlatır; yeni gezegende açılış kamerası yaklaşırken üstte karşılama şeridi.
        private bool PlayLevel(int level, bool welcome)
        {
            if (controller == null || level < 1 || !LevelProgress.Current.Select(level))
            {
                return false;
            }
            controller.LeaveDaily();
            controller.Begin();
            if (welcome)
            {
                ShowBanner(WelcomeText(level), WelcomeDelay);
            }
            return true;
        }

        /// <summary>
        /// Düşen görevin şeridi: "Quest lost: patch closed at 6/9" (Büyütme), "Quest lost: line closed at 2/6" (Hat).
        /// </summary>
        public static string QuestLostText(Quest quest, int progress)
        {
            if ((quest.Kind == QuestKind.Grow || quest.Kind == QuestKind.Track) && quest.Target > 0)
            {
                return "Quest lost: " + (quest.Kind == QuestKind.Track ? "line" : "patch") + " closed at " + progress + "/" + quest.Target;
            }
            return "Quest lost";
        }

        /// <summary>Üstte büyük şerit (ödül şeridiyle aynı): <paramref name="delay"/> saniye sonra kayarak gelir.</summary>
        public void ShowBanner(string text, float delay)
        {
            _bannerText = text;
            _bannerAt = Time.unscaledTime + delay;
            _bannerUntil = _bannerAt + BannerSeconds;
            _shownText = null;
            Refresh();
        }

        /// <summary>QA çekimi: ödülü gösterir ve yazıları <paramref name="seconds"/> saniye ilerlemiş çizer.</summary>
        public void ShowRewardForQa(RewardEvent reward, float seconds)
        {
            OnReward(reward);
            float shift = PlacementController.DropSeconds + seconds;
            for (int i = 0; i < _popups.Count; i++)
            {
                _popups[i] = (_popups[i].cell, _popups[i].text, _popups[i].at - shift, _popups[i].bright);
            }
            _bannerAt -= shift;
            _bannerUntil -= shift;
            _shownText = null;
            Refresh();
        }

        /// <summary>Panelde görünen skor: yeni puan, karo indikten sonra kısa sürede sayarak eklenir.</summary>
        private int DisplayedScore()
        {
            int score = _session != null ? _session.Score : 0;
            if (!Application.isPlaying || !GameSettings.Current.Animations || _scoreTo != score)
            {
                return score;
            }
            float u = Mathf.Clamp01((Time.unscaledTime - _scoreAt) / ScoreRollSeconds);
            return Mathf.RoundToInt(Mathf.Lerp(_scoreFrom, _scoreTo, u * u * (3f - 2f * u)));
        }

        /// <summary>Puan yazısının <paramref name="u"/> (0..1) anındaki yükselişi: hızlı çıkar, yavaşlayarak durur.</summary>
        public static float PopupLift(float u)
        {
            u = Mathf.Clamp01(u);
            return PopupRise * (1f - (1f - u) * (1f - u) * (1f - u));
        }

        private void AddPopups(MeshBuffer buffer, int width, int height)
        {
            float now = Time.unscaledTime;
            _popups.RemoveAll(p => now - p.at >= PopupSeconds);
            Camera viewCamera = ViewCamera();
            MapView mapView = controller != null ? controller.MapView : null;
            if (viewCamera == null || mapView == null)
            {
                return;
            }
            foreach ((CellCoord cell, string text, float at, bool bright) in _popups)
            {
                float u = (now - at) / PopupSeconds;
                if (u < 0f || !QuestTagLayer.FacesCamera(viewCamera, mapView, cell))
                {
                    continue; // karo henüz inmedi ya da gezegenin arkasında
                }
                Vector3 viewport = viewCamera.WorldToViewportPoint(mapView.transform.TransformPoint(mapView.CellPoint(cell, 0f)));
                float lift = GameSettings.Current.Animations ? PopupLift(u) : PopupRise * 0.5f;
                int textWidth = PixelFont.Measure(text);
                int x = Mathf.RoundToInt((viewport.x - 0.5f) * width) - textWidth / 2;
                int y = Mathf.RoundToInt((viewport.y - 0.5f) * height + 8f + lift);
                // Küçük hap: koyu çerçeve, beyaz ya da (kusursuz, seri) nane zemin; son anlarda yukarıdan kapanır gibi incelir.
                int fade = u > 0.85f ? Mathf.RoundToInt((u - 0.85f) / 0.15f * 4f) : 0;
                var pill = new RectInt(x - 3, y - 2 + fade, textWidth + 6, PixelFont.GlyphHeight + 4 - 2 * fade);
                if (pill.height <= 2)
                {
                    continue;
                }
                PixelUi.AddRect(buffer, new RectInt(pill.x - 1, pill.y - 1, pill.width + 2, pill.height + 2), InkSurface.Paper);
                PixelUi.AddRect(buffer, pill, bright ? InkSurface.PlusColor : InkSurface.Ink);
                if (fade == 0)
                {
                    PixelUi.AddText(buffer, text, new Vector2Int(x, y), 1, InkSurface.Paper);
                }
            }
        }

        /// <summary>Gezegen eşiği ya da yeni rekor: üst ortada büyük şerit (kusursuz bildirimi varsa onun altında).</summary>
        private void AddBanner(MeshBuffer buffer, int width, int height, bool toastShowing)
        {
            if (!BannerActive)
            {
                return;
            }
            float now = Time.unscaledTime;
            if (now < _bannerAt)
            {
                return;
            }
            int slide = GameSettings.Current.Animations ? ToastSlide(now - _bannerAt, _bannerUntil - now) : 0;
            int top = height / 2 - 8 - (toastShowing ? 34 : 0) + slide;
            _bannerRect = PixelUi.AddToast(buffer, _bannerText, top, BannerScale(_bannerText, width));
            _hasBannerRect = true;
        }

        /// <summary>Üst köşe panellerinin (skor solda, görevler sağda) şeritten korunan genişliği (arayüz pikseli).</summary>
        public const int BannerCornerReserve = 120;

        /// <summary>
        /// Üst şeridin yazı boyu: büyük (2) yazı köşe panellerine değiyorsa küçük (1). QA (2026-12-09): uzun kutlama yazısı
        /// skor kutusunun üstüne biniyordu.
        /// </summary>
        public static int BannerScale(string text, int screenWidth)
        {
            int wide = PixelFont.Measure(text ?? string.Empty) * 2 + 14;
            return wide <= screenWidth - 2 * BannerCornerReserve ? 2 : 1;
        }

        // ---------- Konfeti (Ege, 2026-11-25: tutorial bitince) ----------

        private float _confettiAt = -100f;

        /// <summary>Konfetinin süresi (saniye).</summary>
        public const float ConfettiSeconds = 3.2f;

        /// <summary>Konfeti parçası sayısı.</summary>
        public const int ConfettiCount = 120;

        /// <summary>Konfeti şu an görünüyor mu.</summary>
        public bool ConfettiActive => Time.unscaledTime - _confettiAt < ConfettiSeconds;

        /// <summary>Konfetiyi verilen saniyesinde gösterir (QA çekimi).</summary>
        public void ShowConfettiAt(float seconds)
        {
            _confettiAt = Time.unscaledTime - seconds;
            _shownText = null;
            Refresh();
        }

        /// <summary>Konfetiyi başlatır (tutorial sonu).</summary>
        public void StartConfetti(int pieces = ConfettiCount)
        {
            if (GameSettings.Current.Animations)
            {
                _confettiAt = Time.unscaledTime; // Animasyonlar kapalıysa yalnızca ses
                _confettiPieces = Mathf.Clamp(pieces, 1, ConfettiCount);
            }
        }

        private int _confettiPieces = ConfettiCount;

        /// <summary>
        /// Bir konfeti parçasının <paramref name="t"/> saniyedeki hâli (arayüz birimi, merkez 0): iki alt köşeden yukarı ve
        /// içe fırlar, yerçekimiyle düşer, döner. Parça sırası sabit tohumdan (her seferinde aynı gösteri).
        /// </summary>
        public static (Vector2 position, float angle, int color) ConfettiPiece(int index, float t, int width, int height)
        {
            uint h = (uint)(index * 2654435761u + 0x9E3779B9u);
            float Next()
            {
                h ^= h << 13;
                h ^= h >> 17;
                h ^= h << 5;
                return (h & 0xFFFFFF) / (float)0x1000000;
            }
            bool left = index % 2 == 0;
            float side = left ? -1f : 1f;
            var origin = new Vector2(side * (width / 2f - 16f), -height / 2f + 10f);
            float angle = Mathf.Lerp(58f, 84f, Next()) * Mathf.Deg2Rad;
            float speed = Mathf.Lerp(430f, 630f, Next());
            var velocity = new Vector2(-side * Mathf.Cos(angle), Mathf.Sin(angle)) * speed;
            float delay = Next() * 0.25f;
            float spin = Mathf.Lerp(-540f, 540f, Next());
            float u = Mathf.Max(0f, t - delay);
            // Hava direnci: hız üstel söner; yerçekimi düşüşü.
            const float drag = 1.6f, gravity = 260f;
            float decay = (1f - Mathf.Exp(-drag * u)) / drag;
            Vector2 position = origin + velocity * decay + new Vector2(0f, -gravity * (u - decay) / drag);
            return (position, spin * u + Next() * 360f, index % 4);
        }

        private void AddConfetti(MeshBuffer buffer, int width, int height)
        {
            float t = Time.unscaledTime - _confettiAt;
            if (t < 0f || t >= ConfettiSeconds)
            {
                return;
            }
            InkSurface[] colors = { InkSurface.CircleColor, InkSurface.TriangleColor, InkSurface.SquareColor, InkSurface.PlusColor };
            for (int i = 0; i < _confettiPieces; i++)
            {
                (Vector2 p, float angle, int color) = ConfettiPiece(i, t, width, height);
                if (p.y < -height / 2f - 10f)
                {
                    continue; // ekrandan düştü
                }
                float a = angle * Mathf.Deg2Rad;
                var along = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                var across = new Vector2(-along.y, along.x);
                Vector2 hw = along * 5f, hh = across * 2.8f * Mathf.Abs(Mathf.Cos(a * 2.3f)) + across * 0.5f; // döndükçe incelir
                PixelUi.AddPolygon(buffer, new[] { p - hw - hh, p + hw - hh, p + hw + hh, p - hw + hh }, colors[color]);
            }
        }

        // ---------- İlk oyunun dersleri (Ege, 2026-11-25: tutorial = ilk oyun) ----------

        /// <summary>Editör testleri ilk oyunun derslerini görsün diye (oyunda her zaman açık).</summary>
        public static bool ForceGuide;

        /// <summary>Dersler sürüyor mu (ilk oyun, dersler bitmedi).</summary>
        public bool InTutorial => _tutorial != null;

        /// <summary>Sürmekte olan dersler (testler için); yoksa null.</summary>
        public Core.Play.Tutorial Tutorial => _tutorial;

        /// <summary>Dersler bitince üstte çıkan şerit (2026-12-08: yedek karolar da verilir).</summary>
        public const string GuideDoneText = "All set! Here are 5 extra tiles"; // piksel yazıda kesme işareti yok

        /// <summary>
        /// Dersler bitince, deste gezegeni zaten kaplıyorsa çıkan şerit (2026-12-09: Globle 1 12 hücre, deste 12 karo;
        /// yedek karo anlamsız, oyuncu gezegeni doldurmaya çağrılır).
        /// </summary>
        public const string GuideDoneFillText = "All set! Now fill the whole planet";

        /// <summary>Dersler bitince yedek karo gerekir mi: kalan karolar boş hücrelerden azsa.</summary>
        public static bool NeedsFinishBonus(PlacementSession session) =>
            session.TilesLeft != TileSources.Unlimited && session.TilesLeft < session.Map.Planet.CellCount - session.Map.Count;

        /// <summary>İlk kartta karo sayacının zıplama aralığı (saniye).</summary>
        public const float GoalPulseEvery = 6f; // 2026-12-09: sakin (önce 2,4)

        private float _goalPulseAt = -100f;

        /// <summary>
        /// İlk oyunda dersler sürerken arayüz sade (Ege, 2026-12-08: "başlangıcı daha net"): Skip ve sıradaki karolar
        /// dersler bitince, görev şeridi görev dersi gelince görünür.
        /// </summary>
        public bool GuideKeepsHudSimple => _tutorial != null && !_tutorial.IsFinished;

        private PlacementSession _guideCheckedFor;
        private bool _lessonJustLearned;

        // Dersler hangi oyunda: bitmediyse, Globle 1'in gerçek oyununda (menü arkasındaki örnek koloni ya da test oyunu değil).
        private bool ShouldGuide(PlacementSession session)
        {
            return session != null && !session.IsOver && !GameSettings.Current.TutorialDone
                && (Application.isPlaying || ForceGuide) && controller != null && controller.IsRealGame && !controller.IsShowingDemo
                && !controller.IsContinued
                && LevelProgress.LevelOf(session.Map.Planet.Size) == 1;
        }

        // Her oturum için bir kez bakılır (gerçek oyun bayrağı oturum kurulduktan hemen sonra konur: bir kare sonra).
        private void TryStartGuide()
        {
            if (_tutorial != null || _session == null || _guideCheckedFor == _session)
            {
                return;
            }
            _guideCheckedFor = _session;
            if (ShouldGuide(_session))
            {
                StartGuide();
            }
        }

        private CellCoord? _tutorialFaced;

        /// <summary>Öğreticide kameranın tam karşıdan baktığı son karo (çevirme öğretilene dek; testler için).</summary>
        public CellCoord? TutorialFacedCell => _tutorialFaced;

        private void StartGuide()
        {
            StopTutorial();
            _tutorialSession = _session;
            _tutorialFaced = null;
            _tutorial = new Core.Play.Tutorial(_session, GameSettings.Current.TutorialLessons);
            _tutorial.StepChanged += OnTutorialStep;
            _tutorial.FocusChanged += ShowTutorialFocus;
            _tutorial.Learned += OnLessonLearned;
            _tutorial.PrepareHand(); // ilk el dost karo
            _tutorial.Refresh();
            controller?.RefreshScene();
            _tutorialMoves.Clear();
            _tutorialVersion = _session.Version;
            _tutorialRotation = _session.HandRotation;
            _tutorialTurnSeen = Time.unscaledTime;
            _tutorialTurnCounted = false;
            _cardPrevLine = null;
            _cardChangedAt = Time.unscaledTime - CardDoneSeconds; // ilk kart yalnızca kayarak gelir
            _shownText = null;
            Refresh();
        }

        /// <summary>
        /// Dersleri baştan başlatır (Ayarlar → "Replay tutorial"): öğrenilenler silinir, Globle 1'de yeni bir oyun açılır.
        /// </summary>
        public void StartTutorial()
        {
            if (controller == null)
            {
                return;
            }
            GameSettings.Current.TutorialDone = false;
            GameSettings.Current.TutorialLessons = 0;
            LevelProgress.Current.Select(1);
            controller.LeaveDaily();
            StopTutorial();
            _screen = MenuScreen.None;
            _returnScreen = MenuScreen.Main;
            IsPaused = false;
            ClearConfirms();
            controller.Begin();
            _guideCheckedFor = null;
            TryStartGuide();
            SetInput();
            Refresh();
        }

        // Dersler bitti: bir daha gösterilmez; oyun sürer, üstte kısa kutlama.
        private void FinishGuide()
        {
            GameSettings.Current.TutorialDone = true;
            StopTutorial();
            string banner = GuideDoneFillText;
            if (_session != null && !_session.IsOver && NeedsFinishBonus(_session))
            {
                // Yedek karolar (2026-12-08): ilk gezegen rahat kaplansın; sayaç zıplar, "+5" yükselir.
                _session.GrantTiles(Core.Play.Tutorial.FinishBonusTiles);
                _pulseAt = Time.unscaledTime;
                _pulseTiles = Core.Play.Tutorial.FinishBonusTiles;
                banner = GuideDoneText;
            }
            ShowBanner(banner, CardDoneSeconds);
            StartConfetti(ConfettiCount / 3);
            GameAudio.Play(Sound.Celebrate);
            Refresh();
        }

        private void StopTutorial()
        {
            if (_tutorial != null)
            {
                _tutorial.StepChanged -= OnTutorialStep;
                _tutorial.FocusChanged -= ShowTutorialFocus;
                _tutorial.Learned -= OnLessonLearned;
                controller?.HideTutorialFocus();
            }
            _tutorial = null;
            _tutorialSession = null;
            _tutorialMoves.Clear();
            _tutorialUndo = false;
            _tutorialSent = false;
            _guideCheckedFor = null; // aynı oyuna menüden dönülürse dersler kaldığı yerden sürer (öğrenilenler saklı)
        }

        private void OnLessonLearned(Core.Play.TutorialStep step)
        {
            if (_tutorial == null)
            {
                return;
            }
            GameSettings.Current.TutorialLessons = _tutorial.LearnedMask; // ilk oyun yarıda biterse sonraki oyun kalanlarla sürer
            if (step == Core.Play.TutorialStep.Turn)
            {
                CountTutorialTurn();
            }
            if (step == _tutorial.Step)
            {
                // Gösterilen ders yapıldı: kart yeşil "✓" ile kapanır, sonraki (varsa) aşağıdan kayarak gelir.
                _cardPrevLine = Core.Play.Tutorial.Text(step);
                _cardChangedAt = Time.unscaledTime;
                _lessonJustLearned = true;
                GameAudio.Play(Sound.Streak, 1f, 1.2f);
            }
            if (_tutorial.IsFinished)
            {
                FinishGuide();
            }
        }

        private void OnTutorialStep(Core.Play.TutorialStep step)
        {
            if (_tutorial == null)
            {
                return;
            }
            ShowTutorialFocus();
            if (!_lessonJustLearned)
            {
                _cardPrevLine = null; // ders yapılmadan değişti (ör. görev geldi): yeni kart yalnızca kayarak gelir
                _cardChangedAt = Time.unscaledTime - CardDoneSeconds;
                if (step != Core.Play.TutorialStep.None)
                {
                    GameAudio.Play(Sound.PauseOpen); // yeni ders: yumuşak blop
                }
            }
            _lessonJustLearned = false;
            _shownText = null;
            Refresh();
        }

        // Hedef hücre (eşleşme yeri, görevin alanı, kusursuz delik): yalnızca halka; kamera kendiliğinden dönmez
        // (araştırma: dikkati bölüyordu).
        private void ShowTutorialFocus()
        {
            if (_tutorial != null && _tutorial.HasFocus)
            {
                controller?.ShowTutorialFocus(_tutorial.Focus);
            }
            else
            {
                controller?.HideTutorialFocus();
            }
        }

        // Dersler gezegeni çevirmeyi öğrettiyse hatırlatma sayacının biri sayılır (toplam 3; tasarım §5).
        private void CountTutorialTurn()
        {
            if (!_tutorialTurnCounted && _tutorial != null && _tutorial.LearnedTurn)
            {
                _tutorialTurnCounted = true;
                if (GameSettings.Current.OrbitHintsShown < OrbitReminder.MaxShows)
                {
                    GameSettings.Current.CountOrbitHint();
                }
            }
        }

        // Her kare: hamleler (bir kare sonra; görünüm kendi işini bitirsin), döndürme ve gezegeni çevirme derslere verilir.
        private void UpdateTutorial()
        {
            TryStartGuide();
            if (_tutorial == null || _session == null)
            {
                return;
            }
            // İlk kart oyunun amacını söylerken karo sayacı ara ara zıplar: "karoların" nerede olduğu görünsün (2026-12-08).
            if (_tutorial.Step == Core.Play.TutorialStep.Place && PulsePhase() < 0f && Time.unscaledTime - _goalPulseAt > GoalPulseEvery)
            {
                _goalPulseAt = Time.unscaledTime;
                _pulseAt = Time.unscaledTime;
                _pulseTiles = 0; // yalnızca zıplama, "+n" yazısı yok
            }
            if (_session != _tutorialSession)
            {
                StopTutorial(); // yeni oyun ya da ana menü: dersler bu oturumda bırakıldı (öğrenilenler saklı)
                return;
            }
            // Aynı ders içinde satır değişti (görev karosu haritaya kondu): yeni satır da ortada okunur.
            if (_tutorial.Step == _cardStepSeen && _tutorial.Step != Core.Play.TutorialStep.None && _tutorial.Line1 != _cardLineSeen
                && !_tutorial.IsRead)
            {
                _cardPrevLine = null;
                _cardChangedAt = Time.unscaledTime - CardDoneSeconds;
                GameAudio.Play(Sound.PauseOpen);
            }
            _cardStepSeen = _tutorial.Step;
            _cardLineSeen = _tutorial.Line1;
            // Okunmayı bekleyen kart: süre dolunca tıklama (düğme dışında), dokunma ya da Space / Enter onaylar.
            if (TutorialCanAcknowledge && ReadAckPressed())
            {
                AcknowledgeTutorialCard();
            }
            SetInput();
            if (_tutorialMoves.Count > 0)
            {
                var moves = new List<MoveReport>(_tutorialMoves);
                _tutorialMoves.Clear();
                foreach (MoveReport move in moves)
                {
                    _tutorial?.OnPlaced(move);
                }
                controller?.RefreshScene(); // dost karo eli değiştirmiş olabilir
                if (_tutorial == null)
                {
                    return;
                }
                _tutorialVersion = _session.Version;
                _tutorialRotation = _session.HandRotation;
            }
            if (_tutorialSent || _tutorialUndo)
            {
                _tutorialSent = false;
                _tutorialUndo = false;
                _tutorial.OnHandChanged();
                _tutorialVersion = _session.Version;
                _tutorialRotation = _session.HandRotation;
            }
            if (_session.Version == _tutorialVersion && _session.HandRotation != _tutorialRotation)
            {
                _tutorial.OnRotated();
                if (_tutorial == null)
                {
                    return;
                }
            }
            _tutorialVersion = _session.Version;
            _tutorialRotation = _session.HandRotation;
            // Gezegeni çevirmek öğretilene dek kamera her konan karoya tam karşıdan (yüzeye dik) bakar: oyuncu karolarını
            // eğik görmez (Ege, 2026-12-09). İmleci izlemez: kamera dönünce imlecin altındaki hücre değişir, durmadan kayardı.
            if (!_tutorial.LearnedTurn && controller != null)
            {
                CellCoord last = _session.LastPlacedCell;
                if (!_tutorialFaced.HasValue || !_tutorialFaced.Value.Equals(last))
                {
                    _tutorialFaced = last;
                    if (_session.PlacedCount > 0)
                    {
                        controller.FocusOn(last); // başlangıç karosunda açılış uçuşu bozulmasın
                    }
                }
            }
            if (_turnCamera == null && controller != null && controller.ViewCamera != null)
            {
                _turnCamera = controller.ViewCamera.GetComponent<CameraController>();
            }
            if (_turnCamera != null && _turnCamera.LastUserTurnTime > _tutorialTurnSeen && !IsPaused)
            {
                _tutorialTurnSeen = _turnCamera.LastUserTurnTime;
                _tutorial.OnTurned(Mathf.Min(Time.unscaledDeltaTime, 0.1f));
            }
        }


        // Kartı onaylayan girdi bu karede mi geldi: düğmelerin dışına sol tık / dokunma ya da Space / Enter.
        private bool ReadAckPressed()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && (keyboard.spaceKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame
                || keyboard.numpadEnterKey.wasPressedThisFrame))
            {
                return true;
            }
            PointerFrame frame = PointerInput.Current;
            if (!frame.Has || !frame.WasPressed)
            {
                return false;
            }
            return !TryScreenToUi(frame.Position, out Vector2Int pixel) || ButtonAt(pixel) == HudButton.None;
        }
        /// <summary>Kartı verilen yaşa getirir (QA çekimleri: ortadaki kart, gösterimin bir anı).</summary>
        public void SetCardAge(float seconds, float readFor = -1f)
        {
            _cardPrevLine = null;
            _cardChangedAt = Time.unscaledTime - seconds;
            if (readFor >= 0f && _tutorial != null)
            {
                _tutorial.Acknowledge();
                _cardReadAt = Time.unscaledTime - readFor;
                SetInput();
            }
            _shownText = null;
            Refresh();
        }

        /// <summary>Kart animasyonunu bitirir: kart okunmuş sayılır ve yerine oturur (QA çekimleri ve testler).</summary>
        public void FinishCardAnimation()
        {
            _cardPrevLine = null;
            _cardChangedAt = -10f;
            _tutorial?.Acknowledge();
            _cardReadAt = -10f;
            SetInput();
            _shownText = null;
            Refresh();
        }

        /// <summary>Tutorial'ın kare işini hemen yapar (Update beklemeden; QA ve testler için).</summary>
        /// <summary>Eldeki karonun önizlemesini hemen günceller (QA ve testler; oyunda Update yapar).</summary>
        public void TickHover()
        {
            UpdateHover();
            Refresh();
        }

        public void TickTutorial()
        {
            UpdateTutorial();
            Refresh();
        }

        private readonly OrbitReminder _orbitReminder = new OrbitReminder();
        private bool _orbitShowing;
        private CameraController _turnCamera;

        /// <summary>Gezegeni çevirme hatırlatması şu an görünüyor mu (testler için).</summary>
        public bool OrbitReminderShowing => _orbitShowing;

        // Gezegeni çevirme hatırlatması (Ege, 2026-11-24): bir süre çevirmeyen oyuncuya, toplam üç kez.
        private void UpdateOrbitReminder()
        {
            bool playing = _session != null && !_session.IsOver && !IsPaused && _screen == MenuScreen.None
                && controller != null && !controller.IsShowingDemo && _tutorial == null // tutorial kendisi öğretir
                && GameSettings.Current.Hints; // ipuçları kapalıysa hatırlatma da yok (Ege, 2026-11-25)
            if (!playing)
            {
                _orbitReminder.Reset();
                _orbitShowing = false;
                return;
            }
            if (_turnCamera == null && controller.ViewCamera != null)
            {
                _turnCamera = controller.ViewCamera.GetComponent<CameraController>();
            }
            GameSettings settings = GameSettings.Current;
            _orbitShowing = _orbitReminder.Update(Time.unscaledTime, _turnCamera != null ? _turnCamera.LastUserTurnTime : -1f,
                _session.PlacedCount, settings.OrbitHintsShown, out bool started);
            if (started)
            {
                settings.CountOrbitHint();
            }
        }

        // ---------- Oyun içi ipuçları (Ege, 2026-11-25; HintCoach) ----------

        private readonly HintCoach _coach = new HintCoach();
        private HintCoach.Tip _shownTip;
        private int _coachVersion = -1;
        private int _coachRotation;
        private float _hintToggleUntil = -1f;
        private bool _shownToggleMessage;

        /// <summary>Şu an gösterilen oyun içi ipucu (testler için).</summary>
        public HintCoach.Tip CurrentTip => _coach.Current(Time.unscaledTime);

        /// <summary>İpucu sistemi (testler için).</summary>
        public HintCoach Coach => _coach;

        /// <summary>İpuçlarını açar/kapar (H tuşu; Ayarlar'daki "Hints" ile aynı ayar) ve kısa bir onay yazısı gösterir.</summary>
        public void ToggleHints()
        {
            GameSettings.Current.Toggle(GameSetting.Hints);
            _hintToggleUntil = Time.unscaledTime + 2.5f;
            Refresh();
        }

        private bool CoachPlaying => _session != null && !_session.IsOver && !IsPaused && _screen == MenuScreen.None
            && _tutorial == null && controller != null && !controller.IsShowingDemo;

        private void UpdateCoach()
        {
            if (!CoachPlaying)
            {
                return;
            }
            if (_session.Version == _coachVersion && _session.HasHand && _session.HandRotation != _coachRotation)
            {
                _coach.OnRotated();
            }
            _coachVersion = _session.Version;
            _coachRotation = _session.HasHand ? _session.HandRotation : 0;
            if (HoveredQuest >= 0)
            {
                _coach.OnBadgeHovered();
            }
            if (GameSettings.Current.Hints)
            {
                _coach.Update(Time.unscaledTime, _session);
            }
            HintCoach.Tip tip = GameSettings.Current.Hints ? _coach.Current(Time.unscaledTime) : HintCoach.Tip.None;
            bool toggleMessage = Time.unscaledTime < _hintToggleUntil;
            if (tip != _shownTip || toggleMessage != _shownToggleMessage)
            {
                _shownTip = tip;
                _shownToggleMessage = toggleMessage;
                Refresh();
            }
        }

        // Takılınca ipucu (QoL, 2026-12-08): el ve dönüş aynı kaldıkça süre işler; uygun yerin üstünde kısa bir ok.
        private float _idleSince;
        private int _idleVersion = -1, _idleRotation = -1;
        private bool _idleShown;
        private float _idleHintUntil = -1f;
        private CellCoord _idleHintCell;

        /// <summary>Takılınca ipucunun oku şu an görünüyor mu ve hangi hücrede (testler için).</summary>
        public bool TryGetIdleHint(out CellCoord cell)
        {
            cell = _idleHintCell;
            return _idleHintUntil > 0f && _session != null && !_session.IsOver;
        }

        /// <summary>
        /// Takılınca ipucunu verilen ana göre ilerletir (oyunda her kare <see cref="Time.unscaledTime"/>; testler zamanı
        /// kendisi verir). Hamle ya da döndürme süreyi sıfırlar; her el için en çok bir kez gösterilir.
        /// </summary>
        public void UpdateIdleHint(float now)
        {
            if (!CoachPlaying || !_session.HasHand)
            {
                _idleVersion = -1;
                if (_idleHintUntil > 0f)
                {
                    _idleHintUntil = -1f;
                    Refresh();
                }
                return;
            }
            if (_session.Version != _idleVersion || _session.HandRotation != _idleRotation)
            {
                bool newHand = _session.Version != _idleVersion;
                _idleVersion = _session.Version;
                _idleRotation = _session.HandRotation;
                _idleSince = now;
                _idleShown &= !newHand; // yeni elde yeniden gösterilebilir
                if (_idleHintUntil > 0f)
                {
                    _idleHintUntil = -1f; // oyuncu hareket etti: ok kalkar
                    Refresh();
                }
                return;
            }
            if (_idleHintUntil > 0f && now >= _idleHintUntil)
            {
                _idleHintUntil = -1f;
                Refresh();
                return;
            }
            if (IdleHint.IsDue(GameSettings.Current.Hints, _idleShown, _idleSince, now))
            {
                _idleShown = true;
                if (IdleHint.TryBestSpot(_session, IsCellOnScreen, out CellCoord cell, out _))
                {
                    _idleHintCell = cell;
                    _idleHintUntil = now + IdleHint.ShowSeconds;
                    Refresh();
                }
            }
        }

        // Hücre kameraya dönük ve ekranın içinde mi (kamera yoksa, ör. testlerde, hepsi sayılır).
        private bool IsCellOnScreen(CellCoord cell)
        {
            Camera viewCamera = ViewCamera();
            MapView mapView = controller != null ? controller.MapView : null;
            if (viewCamera == null || mapView == null)
            {
                return true;
            }
            if (!QuestTagLayer.FacesCamera(viewCamera, mapView, cell))
            {
                return false;
            }
            Vector3 viewport = viewCamera.WorldToViewportPoint(mapView.transform.TransformPoint(mapView.CellPoint(cell, 0f)));
            return viewport.x > 0.08f && viewport.x < 0.92f && viewport.y > 0.12f && viewport.y < 0.88f;
        }

        // Okun arayüzdeki yeri (hücrenin üstü); kamera yoksa false.
        private bool TryIdleHintAnchor(int width, int height, out Vector2 ui) => TryCellAnchor(_idleHintCell, width, height, out ui);

        // Hücre merkezinin arayüzdeki yeri; kamera yoksa ya da hücre kameranın arkasındaysa false.
        private bool TryCellAnchor(CellCoord cell, int width, int height, out Vector2 ui)
        {
            ui = default;
            Camera viewCamera = ViewCamera();
            MapView mapView = controller != null ? controller.MapView : null;
            if (viewCamera == null || mapView == null)
            {
                return false;
            }
            Vector3 viewport = viewCamera.WorldToViewportPoint(mapView.transform.TransformPoint(mapView.CellPoint(cell, 0f)));
            ui = new Vector2((viewport.x - 0.5f) * width, (viewport.y - 0.5f) * height);
            return viewport.z > 0f;
        }

        // Hücrenin ekrandaki tepesi: ortası x'te, en yüksek köşesi y'de (arayüz pikseli). Etiket karonun sembollerini
        // örtmesin diye karonun üstüne konur (okunurluk, 2026-12-09).
        private bool TryCellTop(CellCoord cell, int width, int height, out Vector2 ui)
        {
            if (!TryCellAnchor(cell, width, height, out ui))
            {
                return false;
            }
            Camera viewCamera = ViewCamera();
            MapView mapView = controller.MapView;
            CellShape shape = mapView.ShapeOf(cell);
            for (int i = 0; i < CellEdges.Count; i++)
            {
                Vector3 corner = mapView.transform.TransformPoint(mapView.CellLocalToMap(cell, shape.CornerBefore(i)));
                Vector3 viewport = viewCamera.WorldToViewportPoint(corner);
                ui.y = Mathf.Max(ui.y, (viewport.y - 0.5f) * height);
            }
            return true;
        }

        // Bölge bilgisi (QoL, Ege 2026-12-08): imleç konmuş bir karonun üstünde biraz bekleyince küçük etiket.
        private bool _patchTracking, _patchShown;
        private CellCoord _patchCell;
        private int _patchVersion = -1;
        private float _patchSince;
        private string _patchText = string.Empty;

        /// <summary>Bölge bilgisi etiketinin karonun ekrandaki tepesinden yüksekliği (arayüz pikseli).</summary>
        public const int PatchLabelGap = 4;

        /// <summary>İmleç bir karonun üstünde bu kadar saniye durunca bölge bilgisi çıkar.</summary>
        public const float PatchDwellSeconds = 0.5f;

        /// <summary>Gösterilen bölge bilgisi; yoksa boş (testler için).</summary>
        public string ShownPatchInfo => _patchShown ? _patchText : string.Empty;

        /// <summary>
        /// Hücredeki karonun en büyük renk bölgesi: "Circle patch · 12 sides · 3 open" (kapandıysa "closed"). Karonun
        /// renkli kenarı yoksa boş.
        /// </summary>
        public static string PatchInfo(Core.Map.CellMap map, CellCoord cell)
        {
            if (map == null || !map.TryGetTile(cell, out _))
            {
                return string.Empty;
            }
            bool found = false;
            Core.Map.ElementGroup best = default;
            for (int i = 0; i < CellEdges.Count; i++)
            {
                if (map.Groups.TryGetGroup(cell, (CellEdge)i, out Core.Map.ElementGroup group)
                    && group.Type >= Core.Tiles.EdgeType.Circle && group.Type <= Core.Tiles.EdgeType.Cross
                    && (!found || group.Size > best.Size))
                {
                    best = group;
                    found = true;
                }
            }
            if (!found)
            {
                return string.Empty;
            }
            return HudText.NeedName(best.Type) + " patch · " + best.Size + " sides · "
                + (best.IsSealed ? "closed" : best.OpenEdges + best.AdaptiveOpen + " open");
        }

        /// <summary>Bölge bilgisini verilen ana göre ilerletir (oyunda her kare; testler zamanı kendisi verir).</summary>
        public void UpdatePatchInfo(float now)
        {
            bool has = _session != null && !_session.IsOver && !IsPaused && _screen == MenuScreen.None && controller != null
                && controller.HasPointerTile;
            if (!has)
            {
                _patchTracking = false;
                if (_patchShown)
                {
                    _patchShown = false;
                    Refresh();
                }
                return;
            }
            CellCoord cell = controller.PointerTile;
            if (!_patchTracking || cell != _patchCell)
            {
                _patchTracking = true;
                _patchCell = cell;
                _patchSince = now;
                if (_patchShown)
                {
                    _patchShown = false; // başka karoya geçti: etiket bekleyip yeniden çıkar
                    Refresh();
                }
                return;
            }
            if (_patchShown && _patchVersion == _session.Version)
            {
                return;
            }
            if (now - _patchSince >= PatchDwellSeconds)
            {
                _patchVersion = _session.Version;
                _patchText = PatchInfo(_session.Map, cell);
                _patchShown = _patchText.Length > 0;
                Refresh();
            }
        }

        // Düğme ipucu (UX, Ege 2026-12-08): oyundaki düğmenin üstünde biraz durunca ne yaptığı ve kısayolu.
        private HudButton _tipButton = HudButton.None;
        private float _tipSince;
        private bool _tipShown;
        private bool _tipTouch;

        /// <summary>İmleç oyundaki bir düğmenin üstünde bu kadar saniye durunca ipucu çıkar.</summary>
        public const float TipDwellSeconds = 0.45f;

        /// <summary>Gösterilen düğme ipucu; yoksa boş (testler için).</summary>
        public string ShownButtonTip => _tipShown ? ButtonTip(_tipButton) : string.Empty;

        /// <summary>Oyundaki düğmenin ipucu: ne yaptığı ve kısayolu. İpucu olmayan düğmede boş.</summary>
        public static string ButtonTip(HudButton id)
        {
            switch (id)
            {
                case HudButton.Menu: return "Pause menu (Esc)";
                case HudButton.Undo: return "Take back a move (Z)";
                case HudButton.SendToBottom: return "Put this tile under the deck (X)";
                case HudButton.RotateTile: return "Turn your tile (R or right click)";
                case HudButton.Help: return "All controls";
                default: return string.Empty;
            }
        }

        /// <summary>İmleç bu düğmenin üstündeymiş gibi (testler; oyunda imleç her karede belirler).</summary>
        public void SimulateHover(HudButton id, bool touch = false)
        {
            _hovered = id;
            _tipTouch = touch;
        }

        /// <summary>Düğme ipucunu verilen ana göre ilerletir (oyunda her kare; testler zamanı kendisi verir).</summary>
        public void UpdateButtonTip(float now)
        {
            bool playing = _session != null && !_session.IsOver && !IsPaused && _screen == MenuScreen.None && !_viewingPlanet;
            HudButton over = playing && !_tipTouch && ButtonTip(_hovered).Length > 0 ? _hovered : HudButton.None;
            if (over != _tipButton)
            {
                _tipButton = over;
                _tipSince = now;
                if (_tipShown)
                {
                    _tipShown = false;
                    Refresh();
                }
                return;
            }
            if (over != HudButton.None && !_tipShown && now - _tipSince >= TipDwellSeconds)
            {
                _tipShown = true;
                Refresh();
            }
        }

        private void Update()
        {
            UpdateTutorial();
            UpdateOrbitReminder();
            UpdateCoach();
            UpdateIdleHint(Time.unscaledTime);
            UpdatePatchInfo(Time.unscaledTime);
            UpdateButtonTip(Time.unscaledTime);
            Keyboard hintKeyboard = Keyboard.current;
            if (hintKeyboard != null && hintKeyboard.hKey.wasPressedThisFrame && CoachPlaying)
            {
                ToggleHints(); // H: ipuçlarını aç/kapat
            }
            // Bütün kısayollar burada, kuralları GameFlow'da (gözden geçirme D1).
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.mKey.wasPressedThisFrame)
            {
                ToggleMute(); // M: ses (QoL, 2026-12-07)
            }
            if (keyboard != null && keyboard.fKey.wasPressedThisFrame)
            {
                GameSettings.Current.Toggle(GameSetting.Fullscreen); // F: tam ekran (her ekranda)
                if (Application.isPlaying)
                {
                    UnityEngine.Screen.fullScreen = GameSettings.Current.Fullscreen;
                }
            }
            if (keyboard != null && keyboard.xKey.wasPressedThisFrame && _screen == MenuScreen.None && !IsPaused
                && _session != null && !_session.IsOver && controller != null && controller.InputEnabled)
            {
                controller.SendHandToBottom(); // X: karoyu atla
            }
            if (keyboard != null && _screen == MenuScreen.None && _session != null && _session.IsOver
                && (keyboard.vKey.wasPressedThisFrame || (_viewingPlanet && keyboard.escapeKey.wasPressedThisFrame)))
            {
                SetViewingPlanet(!_viewingPlanet); // V: gezegene bak / sonuçlara dön
            }
            if (keyboard != null && _screen != MenuScreen.None)
            {
                // Tam ekran menüde: Esc geri (ana menüde bir şey yapmaz); oyun kısayolları çalışmaz.
                if (keyboard.escapeKey.wasPressedThisFrame)
                {
                    Back();
                }
            }
            else if (keyboard != null && _session != null)
            {
                // E menüde oyunu bitirmez (UX turu, konsey): oyun sırasında E döndürür; çift basan oyuncu menüyü açınca
                // yanlışlıkla bitirmesin. Oyunu bitirmek yalnızca düğmeyle ve onayla.
                switch (GameFlow.Decide(keyboard.escapeKey.wasPressedThisFrame, false,
                            keyboard.rKey.wasPressedThisFrame, keyboard.zKey.wasPressedThisFrame, IsPaused, _session.IsOver))
                {
                    case FlowAction.TogglePause:
                        TogglePause();
                        break;
                    case FlowAction.EndGame:
                        RequestEndGame();
                        break;
                    case FlowAction.NewGame:
                        controller?.Begin();
                        return; // yeni oturum: bu karenin geri kalanı eski duruma bakmasın
                    case FlowAction.Undo:
                        controller?.Undo();
                        break;
                }
            }

            // Düğmeler: üstüne gelince renkleri döner, sol tıkla basılır. Tıklama haritaya geçmez (IsPointerOverUi).
            Mouse mouse = Mouse.current;
            PointerFrame frame = PointerInput.Current; // fare ya da parmak (mobil, 2026-12-07)
            HudButton hovered = HudButton.None;
            bool hasListPointer = false;
            Vector2Int listPointer = default;
            if (frame.Has && TryScreenToUi(frame.Position, out Vector2Int pointer))
            {
                // Parmak fareden kalındır: dokunmada düğmenin çevresi de sayılır.
                hovered = frame.IsTouch ? ButtonNear(pointer, TouchSlop) : ButtonAt(pointer);
                hasListPointer = true;
                listPointer = pointer;
            }
            UpdateQuestList(mouse, hasListPointer, listPointer);
            _tipTouch = frame.Has && frame.IsTouch; // dokunmada ipucu yok: parmak düğmenin üstünde beklemez
            if (hovered != _hovered)
            {
                _hovered = hovered;
                if (hovered != HudButton.None)
                {
                    _keySelected = hovered; // fare ile klavye aynı seçimi paylaşır
                }
                Refresh();
            }
            if (frame.Has && frame.WasPressed && hovered != HudButton.None)
            {
                _clickFrame = Time.frameCount;
                if (hovered == HudButton.CycleLevel && hasListPointer && TryGetButton(hovered, out HudButtonSlot levelSlot))
                {
                    _levelDirection = listPointer.x < levelSlot.Rect.center.x ? -1 : 1; // sol yarı önceki gezegen
                }
                if (TryGetButton(hovered, out HudButtonSlot pressed) && pressed.IsSlider)
                {
                    _draggingSlider = hovered; // çubuk: basınca değer imlece gelir, basılı tutunca izler
                }
                else
                {
                    Press(hovered);
                }
            }
            if (_draggingSlider != HudButton.None && frame.Has)
            {
                if (TryScreenToUi(frame.Position, out Vector2Int dragPointer) && TryGetButton(_draggingSlider, out HudButtonSlot dragged))
                {
                    SetSlider(_draggingSlider, SliderValueAt(dragged.Rect, dragPointer.x), false);
                }
                if (!frame.Pressed)
                {
                    PreviewSlider(_draggingSlider);
                    _draggingSlider = HudButton.None;
                }
            }

            // Menülerde klavye (menü cilası): ok tuşları ve Tab seçer, Enter ya da Boşluk basar.
            if (keyboard != null && IsMenuVisible)
            {
                int delta = keyboard.downArrowKey.wasPressedThisFrame || (keyboard.tabKey.wasPressedThisFrame && !keyboard.shiftKey.isPressed) ? 1
                    : keyboard.upArrowKey.wasPressedThisFrame || (keyboard.tabKey.wasPressedThisFrame && keyboard.shiftKey.isPressed) ? -1 : 0;
                int side = keyboard.rightArrowKey.wasPressedThisFrame ? 1 : keyboard.leftArrowKey.wasPressedThisFrame ? -1 : 0;
                if (delta != 0)
                {
                    _keySelected = NextSelection(_slots, _keySelected, delta);
                    Refresh();
                }
                else if (side != 0 && TryGetButton(_keySelected, out HudButtonSlot slider) && slider.IsSlider)
                {
                    SetSlider(_keySelected, slider.Value + side * GameSettings.VolumeStep * 2, true);
                }
                else if (side != 0 && _keySelected == HudButton.CycleLevel)
                {
                    PressLevel(side); // sol / sağ ok önceki / sonraki gezegen
                }
                else if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame
                    || keyboard.spaceKey.wasPressedThisFrame)
                {
                    if (_keySelected != HudButton.None && TryGetButton(_keySelected, out HudButtonSlot selected) && selected.Enabled)
                    {
                        _clickFrame = Time.frameCount;
                        Press(_keySelected);
                    }
                    else
                    {
                        _keySelected = NextSelection(_slots, HudButton.None, 1); // seçim yoksa ilk Enter seçer
                        Refresh();
                    }
                }
            }

            // Önizleme: eldeki karo başka hücreye geçti ya da döndü (bellek ayırmadan karşılaştırılır).
            if (UpdateHover())
            {
                Refresh();
            }


            if (IsAnimating())
            {
                Refresh(); // animasyon karesi değişmedikçe mesh üretmez
            }

            if (_demoNoticeUntil > 0f && Time.unscaledTime >= _demoNoticeUntil)
            {
                _demoNoticeUntil = 0f;
                _demoNotice = false;
                Refresh();
            }
            if (_toastUntil > 0f && Time.unscaledTime >= _toastUntil)
            {
                _toastUntil = 0f;
                Refresh();
            }
            else if (_toastUntil > 0f)
            {
                Refresh(); // bildirim kayarken; kayma değişmedikçe mesh üretmez
            }
        }

        private void LateUpdate()
        {
            EnsureCamera();
            // Etiketler kamera hareketinden sonra (CameraController Update'te) konumlanır; bir kare geride kalmasın.
            Mouse mouse = Mouse.current;
            Vector2Int tagPointer = default;
            bool hasPointer = mouse != null && TryScreenToUi(mouse.position.ReadValue(), out tagPointer);
            UpdateQuestTags(hasPointer, tagPointer);
            int explained = ExplainedQuest;
            if (explained != _shownExplained)
            {
                _shownExplained = explained; // alt şeritteki görev cümlesi (görsel tur, 2026-11-29)
                Refresh();
            }
        }

        private int _shownExplained = -1;

        /// <summary>Alt şeritte cümlesi yazılan görev: listede ya da haritada üzerine gelinen; yoksa −1.</summary>
        public int ExplainedQuest => _stripHover >= 0 ? _stripHover : HoveredQuest;

        private void OnDestroy()
        {
            ReleaseResources();
        }

        /// <summary>
        /// Görev etiketlerini yeniler (her karede; ayrıntı <see cref="QuestTagLayer"/>). Oyun sürmüyorsa ya da piksel ekran
        /// kapalıysa etiket ve vurgu kalkar.
        /// </summary>
        /// <summary>
        /// Görev rozetlerinin binmeyeceği arayüz kutuları: köşe panelleri, deste kutusu (üstündeki Skip düğmesi ve gezegen
        /// sayacıyla) ve alt düğmeler (Ege, 2026-11-22: yakın görünümde rozet deste kutusunun üstüne biniyordu).
        /// </summary>
        public IReadOnlyList<RectInt> TagAvoidRects()
        {
            _tagAvoidRects.Clear();
            if (_hasNeedsRect)
            {
                _tagAvoidRects.Add(_needsRect);
            }
            if (_hasQuestsRect)
            {
                _tagAvoidRects.Add(_questsRect);
            }
            if (_hasDeckRect)
            {
                // Deste kutusundan gezegen sayacının üstüne dek (sayaç: Skip düğmesinin üstünde).
                int top = _deckRect.yMax - 2 + PixelUi.ButtonHeight(1) + 3 + PixelFont.LineHeight + 6;
                _tagAvoidRects.Add(new RectInt(_deckRect.x, _deckRect.y, _deckRect.width, top - _deckRect.y));
            }
            foreach (HudButtonSlot slot in _slots)
            {
                _tagAvoidRects.Add(slot.Rect);
            }
            if (_hasCardRect)
            {
                _tagAvoidRects.Add(_cardRect);
            }
            if (_hasBannerRect && BannerActive)
            {
                _tagAvoidRects.Add(_bannerRect); // ödül şeridi rozetlerin üstünde kalsın
            }
            return _tagAvoidRects;
        }

        private readonly List<RectInt> _tagAvoidRects = new List<RectInt>();

        public void UpdateQuestTags(bool hasPointer, Vector2Int pointer)
        {
            if (_tagLayer == null)
            {
                _tagLayer = new QuestTagLayer(transform, UiMaterial, UiLayer);
            }
            bool playing = _session != null && !_session.IsOver && !IsPaused && _screen == MenuScreen.None
                && (display == null || display.IsActive); // piksel ekran kapalıysa arayüz pikseli bilinmez
            bool previewing = playing && _hoverActive && _hasPlacement;
            _tagLayer.Update(_session, controller, display, playing ? ViewCamera() : null, hasPointer, pointer,
                TagAvoidRects(), previewing && _placement.FinishesQuest, previewing && _placement.BreaksQuest,
                previewing ? _questChanges : null, playing ? _stripHover : -1);
        }

        // ---------- Görev listesinden göreve git (UI turu, 2026-11-29) ----------

        private readonly List<(RectInt rect, int quest)> _stripRows = new List<(RectInt, int)>();
        private int _stripHover = -1;

        /// <summary>Görev listesinde üzerine gelinen görev; yoksa −1.</summary>
        public int ListHoveredQuest => _stripHover;

        /// <summary>Görev listesindeki satırın yeri (arayüz birimi); listede değilse false (testler için).</summary>
        public bool TryGetQuestRow(int questId, out RectInt rect)
        {
            foreach ((RectInt r, int quest) in _stripRows)
            {
                if (quest == questId)
                {
                    rect = r;
                    return true;
                }
            }
            rect = default;
            return false;
        }

        /// <summary>Listede bu noktadaki haritadaki görev; yoksa −1.</summary>
        public int QuestRowAt(Vector2Int pointer)
        {
            foreach ((RectInt r, int quest) in _stripRows)
            {
                if (r.Contains(pointer))
                {
                    return quest;
                }
            }
            return -1;
        }

        private bool TryGetOpenQuest(int questId, out Quest quest)
        {
            quest = default;
            if (questId < 0 || _session?.Quests == null)
            {
                return false;
            }
            foreach (Quest open in _session.Quests.OpenQuests)
            {
                if (open.Id == questId)
                {
                    quest = open;
                    return true;
                }
            }
            return false;
        }

        /// <summary>Görevin karosuna kamerayı yumuşakça çevirir (görev haritada değilse false).</summary>
        public bool FocusQuest(int questId)
        {
            if (_session?.Quests == null || controller == null)
            {
                return false;
            }
            foreach (Quest quest in _session.Quests.OpenQuests)
            {
                if (quest.Id == questId && quest.IsOnMap)
                {
                    controller.FocusOn(quest.Cell);
                    GameAudio.Play(Sound.Click);
                    return true;
                }
            }
            return false;
        }

        // Her kare: imleç görev listesinin bir satırındaysa o görev vurgulanır; tıklanınca kamera oraya döner.
        private void UpdateQuestList(Mouse mouse, bool hasPointer, Vector2Int pointer)
        {
            bool playing = _session != null && !_session.IsOver && !IsPaused && _screen == MenuScreen.None;
            int row = playing && hasPointer ? QuestRowAt(pointer) : -1;
            if (row != _stripHover)
            {
                _stripHover = row;
                Refresh();
            }
            if (row >= 0 && mouse != null && mouse.leftButton.wasPressedThisFrame)
            {
                FocusQuest(row);
            }
        }
        /// <summary>Arayüz nesnelerini ve mesh'i bırakır.</summary>
        public void ReleaseResources()
        {
            _tagLayer?.Release();
            ViewObjects.Destroy(_uiMaterial);
            _uiMaterial = null;
            ViewObjects.Destroy(_panelObject);
            ViewObjects.Destroy(_panelMesh);
            for (int i = 0; i < UpcomingCount; i++)
            {
                ViewObjects.Destroy(_upcomingObjects[i]);
                _upcomingObjects[i] = null;
                _upcomingFilters[i] = null;
            }
            if (_uiCamera != null)
            {
                if (display != null && display.SourceCamera != null)
                {
                    display.SourceCamera.GetUniversalAdditionalCameraData().cameraStack.Remove(_uiCamera);
                }
                ViewObjects.Destroy(_uiCamera.gameObject);
            }
            _panelObject = null;
            _panelFilter = null;
            _panelMesh = null;
            _uiCamera = null;
        }

        private void OnMove(MoveReport report)
        {
            if (_tutorial == null)
            {
                _coach.OnPlaced(_session, report);
            }
            if (report.Placed.CountOf(Core.Tiles.EdgeType.Track) > 0 && !GameSettings.Current.LinesLearned)
            {
                GameSettings.Current.LinesLearned = true; // ilk Line'lı karo kondu: Line dersi bir daha çıkmaz
            }
            if (_tutorial != null && _session == _tutorialSession)
            {
                _tutorialMoves.Add(report); // bir kare sonra işlenir (UpdateTutorial)
            }
            if (report.DroppedQuests.Count > 0 && !report.EndedGame && _session?.Quests != null)
            {
                // Görev kaybedildi (görsel tur, 2026-11-29): alan hedefe varmadan kapandı; sessizce düşmesin, oyuncu öğrensin.
                Quest lost = report.DroppedQuests[0];
                ShowBanner(QuestLostText(lost, _session.Quests.ProgressNow(_session.Map, lost)), PlacementController.DropSeconds);
            }
            if (report.QuestTilesGained > 0 && !report.EndedGame)
            {
                // Görev tamamlandı (Ege, 2026-11-26): görevin yerinde "QUEST COMPLETE!" ve patlama, ardından kazanılan karolar
                // tek tek deste kutusuna uçar; son karo inince sayaç zıplar ve "+5" yükselir.
                StartQuestFx(report);
            }
            string tilesWarning = report.DroppedQuests.Count == 0 && !report.EndedGame ? TilesWarning(_session, report) : string.Empty;
            if (tilesWarning.Length > 0)
            {
                // Son karolar (UX turu, 2026-12-08): oyun bir anda bitmiş gibi olmasın; kısa şerit ve yumuşak ses.
                ShowBanner(tilesWarning, PlacementController.DropSeconds);
                GameAudio.PlayDelayed(Sound.NewQuest, PlacementController.DropSeconds + 0.2f, 0.8f);
            }
            if (report.TilesGained > 0 && !report.EndedGame)
            {
                _toastGained = report.TilesGained;
                _toastQuests = 0; // görev ödülü üstteki bildirimde değil, uçan karolarla gösterilir
                _toastStart = Time.unscaledTime;
                _toastUntil = _toastStart + ToastSeconds;
            }
            Refresh();
        }

        private void OnSent(SendReport report)
        {
            if (_tutorial != null && _session == _tutorialSession)
            {
                _tutorialSent = true; // adımın özel karosu gitti: bir kare sonra adım yeniden kurulur
            }
            Refresh();
        }

        private void OnUndo(UndoReport report)
        {
            _coach.OnUndone();
            if (_tutorial != null && _session == _tutorialSession)
            {
                _tutorialMoves.Clear(); // geri alınan hamle artık sayılmaz
                _tutorialUndo = true;
            }
            _toastUntil = 0f; // geri alınan kusursuzun bildirimi kalmasın
            _popups.Clear();
            _questFx.Clear();
            _scoreFrom = _scoreTo = _session != null ? _session.Score : 0; // geri almada skor hemen iner
            _pulseAt = -1f;
            Refresh();
        }

        private void OnGameEnded(int score)
        {
            if (_tutorial != null)
            {
                StopTutorial(); // tutorial oyunu menüden bitirildi: kart ve hedef halkası kalkar (bitmiş sayılmaz)
            }
            // Oyun sonu kutusu çöküş dalgası bitince yukarıdan sekerek iner.
            _overAt = controller != null && controller.LastCollapseSeconds > 0f ? Time.unscaledTime + controller.LastCollapseSeconds * 0.8f : -1f;
            bool covered = _session != null && _session.Map.Count >= _session.Map.Planet.CellCount;
            if (controller != null && controller.LastUnlockedLevel > 0)
            {
                _keySelected = controller.CompletedDemo ? HudButton.None : HudButton.PlayNextLevel; // Enter doğrudan yeni gezegene
            }
            if (covered && _tutorial == null)
            {
                // Gezegen kaplandı (yeni gezegen, demo sonu ya da tekrar): kutu inerken konfeti.
                if (GameSettings.Current.Animations)
                {
                    _confettiAt = Mathf.Max(Time.unscaledTime, _overAt);
                    _confettiPieces = ConfettiCount;
                }
            }
            _pulseAt = -1f;
            IsPaused = false;
            SetInput();
            Refresh();
        }

        // Arayüz yalnızca duraklatmayı bildirir; oyun sonunda girdiyi denetleyici kendisi kapatır.
        private void SetInput()
        {
            if (controller != null)
            {
                // Tutorial'ın ilk ve son kartında oyun kapalı: ortadaki büyük düğmeye basılmadan karo konmaz (Ege, 2026-11-25).
                // Ders kartı okunmayı beklerken (ve onaylayan tıklamanın karesinde) oyun girdisi kapalı (Ege, 2026-12-09).
                controller.InputEnabled = !IsPaused && _screen == MenuScreen.None && !TutorialAwaitingRead && _readAckFrame != Time.frameCount;
            }
        }

        /// <summary>Gösterilecek satırları seçer ve mesh'i yeniden üretir.</summary>
        private void Refresh()
        {
            _ = UiMaterial; // gezegen zincirinin teması değiştiyse arayüz renkleri de değişir
            bool toast = _toastUntil > 0f;
            bool hasHighScore = controller != null && controller.HasHighScoreResult;
            List<string> lines = Lines(_session, IsPaused, toast ? _toastGained : 0, toast ? _toastQuests : 0, hasHighScore,
                hasHighScore ? controller.LastHighScore : default, hasHighScore ? controller.LastRank : 0);
            if (_session != null && _session.IsOver && controller != null && controller.LastUnlockedLevel > 0 && lines.Count > 0)
            {
                // Yeni gezegen açıldı (Ege, 2026-11-25): tebrik başlığı, açılan gezegen ve ona götüren büyük düğme.
                lines[0] = UnlockTitle;
                lines.Insert(Mathf.Min(3, lines.Count), UnlockLine(controller.LastUnlockedLevel));
            }
            else if (_session != null && _session.IsOver && lines.Count > 0 && _session.Map.Count >= _session.Map.Planet.CellCount)
            {
                lines[0] = CompleteTitle; // gezegen kaplandı ama yeni gezegen açılmadı (tekrar oynanan seviye)
            }
            else if (_session != null && _session.IsOver && lines.Count > 0 && controller != null && controller.HasHighScoreResult)
            {
                // Kaplanamadı ve sıradaki gezegen kapalı: nasıl açılacağı (QA turu, 2026-11-25: oyuncu ne yapacağını bilsin).
                string goal = UnlockGoal(_session, LevelProgress.Current);
                if (goal.Length > 0)
                {
                    lines.Insert(Mathf.Min(3, lines.Count), goal);
                }
                if (FirstPlanetRetry(_session, LevelProgress.Current))
                {
                    // İlk gezegen kaplanamadı (UX turu, 2026-12-08): ne yapacağı belli olsun, bir ipucu.
                    lines.Insert(Mathf.Min(4, lines.Count), RetryTip(_session.PlacedCount));
                }
            }
            if (_session != null && _session.IsOver && controller != null && controller.CompletedDemo && lines.Count > 0)
            {
                // Demo sonu (Ege, 2026-11-20): Globle 1'i tamamen kaplayana tebrik; başlık "End of demo".
                lines[0] = "End of demo";
                lines.Insert(Mathf.Min(2, lines.Count), "Congratulations! You covered all of " + LevelProgress.Name(LevelProgress.DemoLevels));
                lines.Insert(Mathf.Min(3, lines.Count), "Thanks for playing the Globle demo");
            }
            if (_session != null && _session.IsOver && controller != null && controller.HasDailyResult && lines.Count > 0)
            {
                lines[0] = DailyTitle(controller.DailyDay); // günlük gezegen: rekor yerine günün sonucu ve seri
                lines.Insert(Mathf.Min(2, lines.Count), DailyLine(controller.LastDaily));
                lines.Insert(Mathf.Min(3, lines.Count), DailyCountdownLine(DateTime.UtcNow)); // yenisi ne zaman (2026-12-08)
            }
            if (_session != null && _session.IsOver && controller != null && controller.IsChain && lines.Count > 1)
            {
                if (controller.ChainCleared)
                {
                    ChainClearedLines(lines, controller.ChainStage, controller.ChainTotal, _session.TilesLeft);
                }
                else
                {
                    ChainOverLines(lines, controller.ChainStage, controller.ChainTotal, controller.HasChainResult, controller.LastChainResult);
                }
            }
            if (_session != null && _session.IsOver && controller != null && controller.LastAchievements.Count > 0 && lines.Count > 1)
            {
                AchievementLines(lines, controller.LastAchievements);
            }
            if (_session != null && _session.IsOver && lines.Count > 1 && _tutorial == null)
            {
                lines.Insert(2, SwatchMark + ShareCard.Swatch(_session.Map)); // gezegenin renkleri (paylaşılan kareler)
                lines.Insert(3, SummaryLine(_session)); // oyun sonu özeti (polish, 2026-12-07)
            }
            bool playing = _session != null && !_session.IsOver && !IsPaused && _screen == MenuScreen.None;
            _uiScale = playing && GameSettings.Current.Get(GameSetting.LargeUi) ? LargeUiScale : 1f; // büyük arayüz yalnızca oyunda
            if (_tagLayer != null)
            {
                _tagLayer.UiScale = _uiScale;
            }
            List<(string text, bool bottleneck)> panel = playing
                ? HudText.NeedsPanel(_session, _hasPreview && _hoverActive ? _previewNeeds : null,
                    _hoverActive && _hasPlacement ? _placement.Points : 0)
                : new List<(string, bool)>();
            bool hovering = playing && _hoverActive && _hasPlacement;
            List<(string text, bool bottleneck)> questPanel = playing
                ? HudText.QuestsPanel(_session, hovering && _placement.FinishesQuest ? _finishing : null) : new List<(string, bool)>();
            if (StylePrototype.ScoreOnly && panel.Count > 1)
            {
                panel.RemoveRange(1, panel.Count - 1); // sadeleştirme prototipi: yalnızca skor
            }
            int shownScore = DisplayedScore();
            if (panel.Count > 0 && _session != null && shownScore != _session.Score)
            {
                // Skor sayarak yükselir (cila): önizleme eki ("+n") yoksa satır sayan skorla yeniden yazılır.
                panel[0] = (panel[0].text.Replace("Score " + _session.Score, "Score " + shownScore), panel[0].bottleneck);
            }
            if (StylePrototype.HideQuestPanel)
            {
                questPanel.Clear();
            }
            // Sağ üstte simgeli görev sütunu (Ege, 2026-11-24): yazılı panel yerine rozetler.
            _strip.Clear();
            if (playing && StylePrototype.HideQuestPanel)
            {
                // Dersler sürerken görev şeridi görev dersi gelince görünür (sade başlangıç, 2026-12-08).
                bool hideStrip = GuideKeepsHudSimple && !_tutorial.IsLearned(Core.Play.TutorialStep.Quest)
                    && _tutorial.Step != Core.Play.TutorialStep.Quest;
                if (!hideStrip)
                {
                    _strip.AddRange(QuestStrip(_session, hovering ? _questChanges : null));
                }
            }
            GameSettings settings = GameSettings.Current;
            // İlk oyunun ders kartı (2026-11-25): ders varken ya da yapılan dersin ✓ kartı sürerken alt şeridin yerini alır;
            // ipuçları kapalıysa (H) dersler de gizlenir.
            bool tutorialOn = playing && _tutorial != null && settings.Hints
                && (_tutorial.Step != Core.Play.TutorialStep.None || (_cardPrevLine != null && Time.unscaledTime - _cardChangedAt < CardDoneSeconds + 0.5f));
            string hint = playing ? HudText.Hint(_session, hovering ? _placement : (PlacementPreview?)null, settings.Hints, settings.FitLine) : string.Empty;
            // Hat kısıtı (Ege, 2026-11-24): konamayan hücrenin üstünde şerit kırmızı, sebebiyle.
            bool lineBlocked = playing && _hoverActive && !_hasPlacement && _blockReason != Core.Map.LineBlock.None;
            if (lineBlocked)
            {
                hint = HudText.BlockedLine(_blockReason);
            }
            else if (ShowsLinesLesson(playing, _session, settings, _tutorial != null))
            {
                hint = LinesLessonText; // ilk Line'lı karo: kural, ipucu ayarından bağımsız (QA, 2026-12-09)
            }
            else if (playing && TryGetOpenQuest(ExplainedQuest, out Quest explainedQuest))
            {
                // Rozetin ya da listedeki satırın üzerine gelince görev düz cümleyle (görsel tur, 2026-11-29).
                hint = HudText.QuestSentence(explainedQuest, _session.Quests.ProgressNow(_session.Map, explainedQuest));
            }
            else if (playing && Time.unscaledTime < _hintToggleUntil)
            {
                hint = settings.Hints ? "Hints on  ·  H: hide" : "Hints off  ·  H: show"; // H tuşunun onayı
            }
            else if (playing && _orbitShowing
                && !(hovering && (_placement.TilesGained > 0 || _placement.FinishesQuest || _placement.BreaksQuest)))
            {
                hint = OrbitReminder.Text; // önizlemenin önemli satırları (kusursuz, görev) önce gelir
            }
            else if (playing && settings.Hints && _tutorial == null && _coach.Current(Time.unscaledTime) != HintCoach.Tip.None
                && _coach.Current(Time.unscaledTime) != HintCoach.Tip.Lines // Line dersi ayrı (LinesLessonText)
                && !(hovering && (_placement.TilesGained > 0 || _placement.FinishesQuest || _placement.BreaksQuest)))
            {
                hint = HintCoach.Text(_coach.Current(Time.unscaledTime)); // oyun içi ipucu (tutorial'dakileri hatırlatır)
            }
            bool celebrate = hovering && (_placement.TilesGained > 0 || _placement.FinishesQuest); // kusursuz ve görev bitirme önizlemesi ters renkte
            // Tutorial kartı alt şeridin yerini alır; oyunun uyarıları ve önemli önizlemeleri kartın ikinci satırında.
            string cardExtra = string.Empty;
            bool cardWarn = false;
            if (tutorialOn)
            {
                cardWarn = lineBlocked || (hovering && _placement.BreaksQuest);
                cardExtra = cardWarn || celebrate ? hint : string.Empty;
                hint = string.Empty;
            }
            var textBuilder = new System.Text.StringBuilder(string.Join("\n", lines)).Append("\n?").Append(hint);
            if (tutorialOn)
            {
                textBuilder.Append("\nT").Append((int)_tutorial.Step).Append('|').Append(_tutorial.Line1).Append('|')
                    .Append(_tutorial.Line2).Append('|').Append(cardExtra); // "T": tutorial kartı (anahtar ve testler için)
            }
            foreach ((string row, bool bottleneck) in panel)
            {
                textBuilder.Append('\n').Append(bottleneck ? "!" : "").Append(row); // "!": darboğaz (yalnızca anahtar ve test için)
            }
            foreach ((string row, bool _) in questPanel)
            {
                textBuilder.Append("\n#").Append(row); // "#": görev paneli satırı (yalnızca anahtar ve test için)
            }
            foreach (QuestStripItem item in _strip)
            {
                // "&": görev sütunu rozeti (yalnızca anahtar ve test için): kimlik, sayı, önizleme durumu.
                textBuilder.Append("\n&").Append(item.Hand ? "H" : item.Quest.Id.ToString()).Append(' ').Append(item.Text)
                    .Append(item.Change.Breaks ? " x" : item.Change.Completes ? " v" : item.Change.Grows ? " +" : "");
            }
            textBuilder.Append("\n@").Append(_stripHover); // listede üzerine gelinen satır (yalnızca anahtar için)
            textBuilder.Append("\n%"); // görev panelinde ters renkli satırlar (QUEST FINISHER), yalnızca anahtar için
            foreach ((string _, bool marked) in questPanel)
            {
                textBuilder.Append(marked ? '*' : '.');
            }
            string text = textBuilder.ToString();
            string upcomingKey = playing ? UpcomingKey(_session) : string.Empty;
            List<HudButtonSlot> buttons = Buttons(_session, IsPaused, _confirmNewGame, _confirmEndGame, _confirmMainMenu);
            if (_session != null && _session.IsOver && _screen == MenuScreen.None && controller != null && controller.LastUnlockedLevel > 0
                && !controller.CompletedDemo)
            {
                UnlockButtons(buttons, controller.LastUnlockedLevel);
            }
            if (GuideKeepsHudSimple)
            {
                buttons.RemoveAll(b => b.Id == HudButton.SendToBottom); // Skip dersler bitince (sade başlangıç)
            }
            if (playing && PointerInput.TouchSeen)
            {
                // Dokunmatik (mobil, 2026-12-07): Geri al'ın yanında Rotate.
                int undoIndex = buttons.FindIndex(b => b.Id == HudButton.Undo);
                buttons.Insert(undoIndex >= 0 ? undoIndex + 1 : buttons.Count,
                    new HudButtonSlot(HudButton.RotateTile, "Rotate", _session != null && _session.HasHand, default));
            }
            if (playing)
            {
                // "?" (UX turu, 2026-12-08): kontroller kartı oyunun içinden de açılır (yalnızca duraklatma menüsünde değil).
                int after = buttons.FindLastIndex(b => b.Id == HudButton.Undo || b.Id == HudButton.RotateTile);
                buttons.Insert(after >= 0 ? after + 1 : buttons.Count, new HudButtonSlot(HudButton.Help, HelpLabel, true, default));
            }
            if (_sharedUntil > 0f && Application.isPlaying && Time.unscaledTime >= _sharedUntil)
            {
                _sharedUntil = -1f;
            }
            int share = buttons.FindIndex(b => b.Id == HudButton.Share);
            if (share >= 0 && ShowsCopied)
            {
                buttons[share] = new HudButtonSlot(HudButton.Share, SharedLabel, true, default);
            }
            if (_session != null && _session.IsOver && _screen == MenuScreen.None && controller != null && controller.HasHighScoreResult
                && !controller.IsChain && !controller.IsDaily && FirstPlanetRetry(_session, LevelProgress.Current))
            {
                int retry = buttons.FindIndex(b => b.Id == HudButton.NewGame);
                if (retry >= 0 && buttons[retry].Label == "New game")
                {
                    buttons[retry] = new HudButtonSlot(HudButton.NewGame, RetryLabel, true, default);
                }
            }
            if (_session != null && _session.IsOver && _screen == MenuScreen.None && controller != null && controller.IsChain)
            {
                int again = buttons.FindIndex(b => b.Id == HudButton.NewGame);
                if (again >= 0 && controller.ChainCleared)
                {
                    buttons[again] = new HudButtonSlot(HudButton.ChainNext, "Next planet", true, default);
                }
                else if (again >= 0)
                {
                    buttons[again] = new HudButtonSlot(HudButton.NewGame, "New chain", true, default);
                }
            }
            if (_session != null && _session.IsOver && _screen == MenuScreen.None && controller != null && controller.IsDaily)
            {
                int again = buttons.FindIndex(b => b.Id == HudButton.NewGame);
                if (again >= 0)
                {
                    buttons[again] = new HudButtonSlot(HudButton.NewGame, "Daily again", true, default);
                }
            }
            bool viewing = ViewingPlanet;
            if (_session != null && _session.IsOver && _screen == MenuScreen.None && !viewing)
            {
                int shareAt = buttons.FindIndex(b => b.Id == HudButton.Share);
                buttons.Insert(shareAt >= 0 ? shareAt + 1 : Mathf.Min(1, buttons.Count),
                    new HudButtonSlot(HudButton.ViewPlanet, ViewPlanetLabel, true, default));
            }
            if (viewing)
            {
                buttons = new List<HudButtonSlot> { new HudButtonSlot(HudButton.ViewPlanet, ViewBackLabel, true, default) };
                text += "\nV"; // bakma modu (yalnızca anahtar için)
            }
            int highlightLine = -1;
            if (_screen != MenuScreen.None)
            {
                List<HighScoreEntry> table = TableStore?.LoadTable();
                if (Application.isPlaying && settings.Fullscreen != UnityEngine.Screen.fullScreen)
                {
                    settings.Set(GameSetting.Fullscreen, UnityEngine.Screen.fullScreen); // Alt+Enter gibi dışarıdan değişti (konsey)
                }
                ScreenContent(_screen, settings, table, _confirmClear, lines, buttons,
                    Application.platform != RuntimePlatform.WebGLPlayer, null, controller != null ? controller.Saved : null, _confirmPlay,
                    DailyRecord.Current, controller != null && controller.DailyDayOverride != 0 ? controller.DailyDayOverride : DailyPlanet.Today,
                    _confirmDaily, ChainBest(), _confirmChain);
                if (_screen == MenuScreen.HighScores)
                {
                    // Son biten oyunun satırı ters renkte (menü cilası).
                    highlightLine = HighScoreLine(table, controller != null && controller.HasHighScoreResult ? controller.LastRank : 0);
                }
                textBuilder.Clear().Append(string.Join("\n", lines));
                text = textBuilder.ToString();
            }
            string buttonsKey = ButtonsKey(buttons, Highlighted);
            int toastSlide = toast && settings.Animations ? ToastSlide(Time.unscaledTime - _toastStart, _toastUntil - Time.unscaledTime) : 0;
            int intro = playing ? IntroSlide() : 0;
            float pulse = playing ? PulsePhase() : -1f;
            int pulseStep = pulse < 0f ? -1 : Mathf.RoundToInt(pulse * 20f);
            int overDrop = GameOverDrop(UiHeight);
            if (PressedNow != HudButton.None && (!Application.isPlaying || Time.unscaledTime >= _pressedUntil))
            {
                PressedNow = HudButton.None; // çöküş bitti
            }
            int screenSlide = FeelOn && !playing && Application.isPlaying ? ScreenSlide(Time.unscaledTime - _screenAt) : 0;
            // Kazanılan karo yazısı her karede yeniden çizilir (yumuşak yükselme; 2026-11-24).
            float rising = playing ? TilesRisePhase() : -1f;
            int riseStep = rising < 0f ? -1 : Mathf.RoundToInt(rising * 240f);
            int animKey = ((intro * 31 + pulseStep) * 4099 + overDrop) * 263 + riseStep;
            animKey = unchecked((animKey * 17 + screenSlide) * 41 + (int)PressedNow); // dokunuş hissi
            animKey = unchecked(animKey * 3 + (_uiScale > 1f ? 1 : 0)); // arayüz boyu değişince yeniden çiz
            if (_popups.Count > 0 || _questFx.Count > 0 || BannerActive || shownScore != (_session != null ? _session.Score : 0))
            {
                animKey = unchecked(animKey * 67 + Mathf.RoundToInt(Time.unscaledTime * 60f) + 3); // yazılar her karede kayar
            }
            animKey = unchecked(animKey * 5 + (_tipShown ? (int)_tipButton + 1 : 0)); // düğme ipucu
            bool patchInfo = playing && _patchShown;
            if (patchInfo)
            {
                int pw = UiWidth;
                int ph = UiHeight;
                Vector2Int pat = TryCellAnchor(_patchCell, pw, ph, out Vector2 patchKey) ? Vector2Int.RoundToInt(patchKey) : default;
                animKey = unchecked(((animKey * 23 + _patchText.GetHashCode()) * 977 + pat.x) * 31 + pat.y + 5);
            }
            bool idleHint = playing && _idleHintUntil > 0f;
            int idleBob = idleHint && FeelOn && Application.isPlaying
                ? Mathf.RoundToInt(Mathf.Abs(Mathf.Sin(Time.unscaledTime * 5f)) * 5f) : 0; // ok hafifçe zıplar
            if (idleHint)
            {
                int keyW = UiWidth;
                int keyH = UiHeight;
                Vector2Int at = TryIdleHintAnchor(keyW, keyH, out Vector2 hintKey) ? Vector2Int.RoundToInt(hintKey) : default;
                animKey = unchecked(((animKey * 29 + idleBob * 7 + _idleHintCell.Index + 11) * 977 + at.x) * 31 + at.y); // kamera dönünce ok da kayar
            }
            if (ConfettiActive)
            {
                animKey = unchecked(animKey * 61 + Mathf.RoundToInt((Time.unscaledTime - _confettiAt) * 60f) + 1); // her kare
            }
            if (tutorialOn)
            {
                // Tutorial kartı (✓, kayma, dürtme) ve kenar oku her karede değişebilir.
                (bool doneCard, float cardDown, float cardRise) = CardAnimation(Time.unscaledTime - _cardChangedAt, _cardPrevLine != null, CardReadFor());
                int cardDrop = Mathf.RoundToInt(cardDown * 1000f + cardRise * 7f) * 2 + (TutorialCanAcknowledge ? 1 : 0); // onay satırı belirince de çiz
                // Ders gösterimi (animasyonlu imleç, 2026-12-09) sürekli oynar: saniyede 30 kare.
                int demoFrame = GameSettings.Current.Animations && _tutorial.Step != Core.Play.TutorialStep.None ? Mathf.FloorToInt(Time.unscaledTime * 30f) : 0;
                const int bounceKey = 0;
                int keyWidth = UiWidth;
                int keyHeight = UiHeight;
                int arrowKey = TryFocusArrow(keyWidth, keyHeight, out Vector2 arrowPos, out _)
                    ? Mathf.RoundToInt(arrowPos.x) * 1009 + Mathf.RoundToInt(arrowPos.y) + 1 : 0;
                animKey = unchecked(((((animKey * 31 + (doneCard ? 1 : 0)) * 131 + cardDrop) * 17 + bounceKey) * 7919 + arrowKey) * 37 + demoFrame);
                // Fare tıklaması, sürükleme kayması ve yanan tuş.
                (bool ctlPressed, int ctlSway, int ctlLit) = ControlFrame(Time.unscaledTime - _cardChangedAt, KeyCaps(_tutorial.ControlKeys).Length);
                animKey = unchecked(((animKey * 3 + (ctlPressed ? 1 : 0)) * 11 + ctlSway + 5) * 7 + ctlLit + 1);
            }
            // Puan önizlemesi (polish, Ege 2026-12-07): eldeki karonun yanında "+12"; kamera dönerken etiket de kayar.
            Vector2Int pointsAnchor = default;
            bool showPoints = hovering && _placement.Points > 0 && TryPointsAnchor(out pointsAnchor);
            if (showPoints)
            {
                animKey = unchecked((animKey * 13 + pointsAnchor.x) * 977 + pointsAnchor.y + _placement.Points * 7 + 1);
            }
            if (text == _shownText && upcomingKey == _shownUpcomingKey && buttonsKey == _shownButtonsKey
                && toastSlide == _shownToastSlide && animKey == _shownAnimKey)
            {
                return;
            }
            _shownAnimKey = animKey;
            _shownToastSlide = toastSlide;
            _shownText = text;
            _shownUpcomingKey = upcomingKey;
            _shownButtonsKey = buttonsKey;
            _slots.Clear();
            ShownPointsLabel = string.Empty;
            _hasDeckRect = false;
            _hasGapRect = false;
            _hasNeedsRect = false;
            _hasQuestsRect = false;
            _hasCardRect = false;
            _hasBannerRect = false;

            ViewObjects.Destroy(_panelMesh);
            _panelMesh = null;

            var buffer = new MeshBuffer();
            int height = UiHeight;
            int width = UiWidth;
            HideUpcoming();
            if (showPoints)
            {
                AddPointsLabel(buffer, PointsLabel(_placement.Points), pointsAnchor);
            }
            if (playing)
            {
                // Oyun sürerken: sol altta düğmeler (Menü, Geri al), sağ altta deste kutusu; kusursuzda üstte bildirim.
                // Açılışta (intro > 0) üstteki kutular yukarıdan, alttakiler aşağıdan kayarak gelir: ekran boyu büyütülerek çizilir.
                int fullHeight = height;
                height += 2 * intro;
                int x = -width / 2 + CornerMargin;
                foreach (HudButtonSlot button in buttons)
                {
                    if (button.Id == HudButton.SendToBottom || button.Id == HudButton.TutorialNext || button.Id == HudButton.SkipTutorial)
                    {
                        continue; // destenin yanında ya da tutorial kartında
                    }
                    var rect = new RectInt(x, -height / 2 + CornerMargin, PixelUi.ButtonWidth(button.Label, 1),
                        PixelUi.ButtonHeight(1));
                    PixelUi.AddButton(buffer, PressShift(rect, button.Id), button.Label, 1, StateOf(button, Highlighted));
                    _slots.Add(button.WithRect(rect));
                    x += rect.width + ButtonGap;
                }
                AddDeckPanel(buffer, width, height);
                if (AddCornerPanel(buffer, panel, width, height, false, HudText.MinNeedsTextWidth, out RectInt needsRect, ScoreRowScale,
                    NeedsPanelIcons))
                {
                    _needsRect = needsRect;
                    _hasNeedsRect = true;
                }
                _stripRows.Clear();
                if (AddCornerPanel(buffer, questPanel, width, height, true, HudText.MinPanelTextWidth, out RectInt questsRect, 1,
                    QuestPanelIcons(_session)))
                {
                    _questsRect = questsRect;
                    _hasQuestsRect = true;
                }
                else if (AddQuestStrip(buffer, _strip, width, height, out RectInt stripRect, _stripRows, _stripHover))
                {
                    _questsRect = stripRect;
                    _hasQuestsRect = true;
                }
                // Alta gönder: deste kutusunun hemen üstünde, sağ kenarına hizalı (GDD: destenin yanında).
                foreach (HudButtonSlot button in buttons)
                {
                    if (button.Id != HudButton.SendToBottom)
                    {
                        continue;
                    }
                    int buttonWidth = PixelUi.ButtonWidth(button.Label, 1);
                    // Kutuya yapışık: düğmenin alt çerçevesi kutunun üst çerçevesine biner (gözden geçirme C7).
                    var rect = new RectInt(_deckRect.xMax - buttonWidth, _deckRect.yMax - 2, buttonWidth,
                        PixelUi.ButtonHeight(1));
                    PixelUi.AddButton(buffer, PressShift(rect, button.Id), button.Label, 1, StateOf(button, Highlighted));
                    _slots.Add(button.WithRect(rect));
                    // Düğmeyle kutu arasındaki boşluk da arayüzdür: oradaki tıklama haritaya geçmez.
                    _gapRect = new RectInt(rect.x, _deckRect.yMax, rect.width, ButtonGap);
                    _hasGapRect = true;
                }
                if (hint.Length > 0)
                {
                    // Alt ortada, siyah şerit üstünde: düğmelerle deste kutusunun arasında.
                    int hintWidth = PixelFont.Measure(hint);
                    // Kusursuz önizlemesinde şerit beyaz, yazı siyah: koymadan önce ödül göze çarpsın (UX turu).
                    var strip = new RectInt(-hintWidth / 2 - 4, -height / 2 + CornerMargin, hintWidth + 8, PixelFont.LineHeight + 6);
                    strip = FitHintStrip(strip, width, height); // deste kutusuna ve düğmelere binmesin (büyük arayüz, 2026-12-08)
                    // QUEST BREAKER (Ege, 2026-11-20): bozacak hamlede şerit kırmızı, yazı kırık beyaz.
                    bool warn = (hovering && _placement.BreaksQuest) || lineBlocked;
                    // Görsel QA (2026-11-26): çerçevesiz beyaz şerit beyaz karoların üstünde kayboluyordu. Her şeride koyu
                    // çerçeve ve dışında ince beyaz pay (arayüz malzemesinde Paper koyu, Ink beyaz çizer).
                    PixelUi.AddRect(buffer, new RectInt(strip.x - 3, strip.y - 3, strip.width + 6, strip.height + 6), InkSurface.Ink);
                    PixelUi.AddRect(buffer, new RectInt(strip.x - 2, strip.y - 2, strip.width + 4, strip.height + 4), InkSurface.Paper);
                    PixelUi.AddRect(buffer, strip, warn ? InkSurface.SquareColor : celebrate ? InkSurface.Paper : InkSurface.Ink);
                    PixelUi.AddCenteredText(buffer, hint, strip.x + strip.width / 2, strip.y + 3 + PixelFont.Below, 1,
                        celebrate || warn ? InkSurface.Ink : InkSurface.Paper);
                }
                _hasCardRect = false;
            _hasBannerRect = false;
                if (tutorialOn)
                {
                    AddTutorialCard(buffer, height, cardExtra, cardWarn);
                    if (TryFocusArrow(width, fullHeight, out Vector2 arrowAt, out Vector2 arrowDirection))
                    {
                        AddArrow(buffer, arrowAt, arrowDirection); // hedef ekranda değil: kenarda ok
                    }
                    else
                    {
                        AddTutorialDemo(buffer, width, fullHeight);
                    }
                }
                if (patchInfo && TryCellTop(_patchCell, width, fullHeight, out Vector2 patchAt))
                {
                    // Bölge bilgisi: karonun tepesinin hemen üstünde koyu küçük etiket (puan önizlemesi gibi); karonun
                    // sembollerini örtmez, ekrandan taşmaz.
                    int patchWidth = PixelFont.Measure(_patchText) + 8;
                    int patchX = Mathf.Clamp(Mathf.RoundToInt(patchAt.x) - patchWidth / 2, -width / 2 + 2, width / 2 - patchWidth - 2);
                    int patchY = Mathf.Min(Mathf.RoundToInt(patchAt.y) + PatchLabelGap, fullHeight / 2 - PixelFont.LineHeight - 8);
                    AddPointsLabel(buffer, _patchText, new Vector2Int(patchX, patchY) - PointsLabelOffset, false);
                }
                if (_tipShown && TryGetButton(_tipButton, out HudButtonSlot tipSlot))
                {
                    // Düğme ipucu: düğmenin hemen üstünde, ekrandan taşmadan.
                    string tip = ButtonTip(_tipButton);
                    int tipWidth = PixelFont.Measure(tip) + 10;
                    int tipX = Mathf.Clamp(tipSlot.Rect.x, -width / 2 + 2, width / 2 - tipWidth - 2);
                    AddPointsLabel(buffer, tip, new Vector2Int(tipX, tipSlot.Rect.yMax + 4) - PointsLabelOffset, false);
                }
                if (idleHint && TryIdleHintAnchor(width, fullHeight, out Vector2 hintAt))
                {
                    AddArrow(buffer, hintAt + new Vector2(0f, 20f + idleBob), Vector2.down); // takılınca ipucu: "burayı dene"
                }
                AddPopups(buffer, width, fullHeight);
                AddQuestFx(buffer, width, fullHeight);
                AddConfetti(buffer, width, fullHeight); // tutorial sonu kutlaması (bitince yeni oyunda da sürer)
                height = fullHeight;
                AddBanner(buffer, width, height, toast && (_toastGained > 0 || _toastQuests > 0));
                if (toast && (_toastGained > 0 || _toastQuests > 0))
                {
                    // Bildirim her zaman son satır; yukarıdan kayarak girer, süresi bitince yukarı kayarak çıkar.
                    PixelUi.AddToast(buffer, lines[lines.Count - 1], height / 2 - 8 + toastSlide, 2);
                }
            }
            else if (viewing)
            {
                // Gezegene bakma: kutu yok; altta ortada tek düğme (gezegen sürükleyerek çevrilir).
                HudButtonSlot back = buttons[0];
                int backWidth = PixelUi.ButtonWidth(back.Label, 1) + 16;
                var backRect = new RectInt(-backWidth / 2, -height / 2 + CornerMargin, backWidth, PixelUi.ButtonHeight(1));
                PixelUi.AddButton(buffer, PressShift(backRect, back.Id), back.Label, 1, StateOf(back, Highlighted));
                _slots.Add(back.WithRect(backRect));
            }
            else if (lines.Count > 0)
            {
                bool gameOverBox = _screen == MenuScreen.None && _session != null && _session.IsOver;
                RectInt menu = AddMenu(buffer, gameOverBox ? MuteDetails(lines) : lines, buttons, Highlighted, _slots,
                    gameOverBox ? 2 : 1, highlightLine, gameOverBox);
                if (_screen == MenuScreen.None && _session != null && _session.IsOver)
                {
                    AddConfetti(buffer, width, height); // yeni gezegen açıldı: kutunun üstünde konfeti (2026-11-25)
                }
                if (_screen == MenuScreen.Main)
                {
                    // Bauhaus imzası (2026-11-20): başlık kutusunun üstünde mavi daire, sarı üçgen, kırmızı kare.
                    PixelUi.AddBauhausMark(buffer, new Vector2(0f, menu.yMax + 2 + 6 + BauhausMarkSize * 0.5f), BauhausMarkSize);
                }
                if (_screen == MenuScreen.Main && _demoNotice)
                {
                    AddLevelPopup(buffer, LevelProgress.Current.UnlockHint, _slots, width, true); // sıradaki nasıl açılır
                }
                else if (_screen == MenuScreen.Main && Highlighted == HudButton.CycleLevel)
                {
                    string unlockHint = LevelProgress.Current.UnlockHint;
                    AddLevelPopup(buffer, unlockHint.Length > 0 ? unlockHint : ModeTip(HudButton.CycleLevel), _slots, width);
                }
                else if (_screen == MenuScreen.Main && ModeTip(Highlighted).Length > 0)
                {
                    // Mod ne? (2026-12-09): menü kutusunun altında, ortada; düğmeleri örtmez.
                    RectInt tipRect = ModeTipRect(ModeTip(Highlighted), menu, height);
                    PixelUi.AddRect(buffer, new RectInt(tipRect.x - 1, tipRect.y - 1, tipRect.width + 2, tipRect.height + 2), InkSurface.Ink);
                    PixelUi.AddRect(buffer, tipRect, InkSurface.Paper);
                    PixelUi.AddText(buffer, ModeTip(Highlighted), new Vector2Int(tipRect.x + 4, tipRect.y + 4 + PixelFont.Below), 1, InkSurface.Ink);
                }
            }

            if (buffer.TriangleCount == 0)
            {
                if (_panelObject != null)
                {
                    _panelObject.SetActive(false);
                }
                return;
            }
            _panelMesh = buffer.ToMesh("Arayüz");
            EnsurePanelObject();
            _panelObject.transform.localPosition = new Vector3(0f, overDrop + screenSlide, 0f); // oyun sonu kutusu yukarıdan iner; menü kayarak gelir
            _panelFilter.sharedMesh = _panelMesh;
            _panelObject.SetActive(true);
        }

        /// <summary>
        /// Gösterilecek düğmeler (yerleri boş). Oyun sürerken: Menü, Geri al (geri alınacak hamle yoksa kapalı) ve sınırlı
        /// destede Alta gönder (gönderilemiyorsa kapalı). Menüde: Devam et, Oyunu bitir, Yeni oyun. Oyun sonunda: Yeni oyun.
        /// </summary>
        public static List<HudButtonSlot> Buttons(PlacementSession session, bool paused)
        {
            return Buttons(session, paused, false);
        }

        /// <summary>Düğmeler; <paramref name="confirmNewGame"/> iken menüdeki "Yeni oyun" onay ister.</summary>
        public static List<HudButtonSlot> Buttons(PlacementSession session, bool paused, bool confirmNewGame)
        {
            return Buttons(session, paused, confirmNewGame, false);
        }

        /// <summary>
        /// Bildirimin dikey kayması (arayüz pikseli, yukarı pozitif): ilk <see cref="ToastSlideSeconds"/>'te
        /// <see cref="ToastSlidePixels"/>'ten 0'a iner, son <see cref="ToastSlideSeconds"/>'te yeniden çıkar.
        /// </summary>
        public static int ToastSlide(float elapsed, float remaining)
        {
            float entering = ViewEasing.Remaining(elapsed, ToastSlideSeconds);
            float leaving = remaining >= ToastSlideSeconds ? 0f : 1f - ViewEasing.EaseOutCubic(Mathf.Max(0f, remaining) / ToastSlideSeconds);
            return Mathf.RoundToInt(ToastSlidePixels * Mathf.Max(entering, leaving));
        }

        /// <summary>Düğmeler; onay bekleyen menü düğmesi "Emin misin? Tekrar bas" yazar.</summary>
        public static List<HudButtonSlot> Buttons(PlacementSession session, bool paused, bool confirmNewGame, bool confirmEndGame)
        {
            return Buttons(session, paused, confirmNewGame, confirmEndGame, false);
        }

        /// <summary>
        /// Düğmeler (ana menü dahil). Menüde: Devam et, Ayarlar, Oyunu bitir, Yeni oyun, Ana menü. Oyun sonunda: Yeni oyun,
        /// Rekorlar, Ana menü.
        /// </summary>
        public static List<HudButtonSlot> Buttons(PlacementSession session, bool paused, bool confirmNewGame, bool confirmEndGame,
            bool confirmMainMenu)
        {
            var buttons = new List<HudButtonSlot>();
            if (session == null)
            {
                return buttons;
            }
            if (session.IsOver)
            {
                buttons.Add(new HudButtonSlot(HudButton.NewGame, confirmNewGame ? NewGameConfirmLabel : "New game", true, default));
                buttons.Add(new HudButtonSlot(HudButton.Share, ShareLabel, true, default)); // paylaşılabilir sonuç (2026-12-07)
                buttons.Add(new HudButtonSlot(HudButton.HighScores, "High scores", true, default));
                buttons.Add(new HudButtonSlot(HudButton.Settings, "Settings", true, default)); // ses düzeyi oyun sonunda da
                buttons.Add(new HudButtonSlot(HudButton.MainMenu, "Main menu", true, default));
            }
            else if (paused)
            {
                buttons.Add(new HudButtonSlot(HudButton.Resume, "Resume", true, default));
                buttons.Add(new HudButtonSlot(HudButton.Settings, "Settings", true, default));
                buttons.Add(new HudButtonSlot(HudButton.Controls, "Controls", true, default));
                buttons.Add(new HudButtonSlot(HudButton.EndGame, confirmEndGame ? NewGameConfirmLabel : "End game", true, default));
                buttons.Add(new HudButtonSlot(HudButton.NewGame, confirmNewGame ? NewGameConfirmLabel : "New game", true, default));
                buttons.Add(new HudButtonSlot(HudButton.MainMenu, confirmMainMenu ? NewGameConfirmLabel : "Main menu", true, default));
            }
            else
            {
                buttons.Add(new HudButtonSlot(HudButton.Menu, "Menu", true, default));
                buttons.Add(new HudButtonSlot(HudButton.Undo, UndoLabel(session), session.CanUndo, default));
                // Ege (2026-11-20): oyun içinde doğrudan yeniden başlat ve çık (ana menüye); oyun sürüyorsa bir kez onay ister.
                if (!StylePrototype.LeanButtons)
                {
                    buttons.Add(new HudButtonSlot(HudButton.NewGame, confirmNewGame ? ConfirmShortLabel : "Restart", true, default));
                    buttons.Add(new HudButtonSlot(HudButton.MainMenu, confirmMainMenu ? ConfirmShortLabel : "Exit", true, default));
                }
                if (session.HasFiniteDeck)
                {
                    buttons.Add(new HudButtonSlot(HudButton.SendToBottom, SendLabel(session), session.CanSendToBottom, default));
                }
            }
            return buttons;
        }

        /// <summary>Undo düğmesinin yazısı: kalan geri alma hakkı ("Undo 3"), hak yoksa "Undo" (QoL, 2026-12-08).</summary>
        public static string UndoLabel(PlacementSession session) => session != null && session.UndoCount > 0 ? "Undo " + session.UndoCount : "Undo";

        /// <summary>Menüde "Yeni oyun"un onay etiketi.</summary>
        public const string NewGameConfirmLabel = "Sure? Press again";

        /// <summary>Oyun içi Restart ve Exit düğmelerinin kısa onay etiketi (sol alttaki sıra dar).</summary>
        public const string ConfirmShortLabel = "Sure?";

        /// <summary>
        /// Alta gönder düğmesinin etiketi: haklar varken kalan hak ("Alta gönder 5"), bitince bedel
        /// ("Alta gönder -1 karo").
        /// </summary>
        public static string SendLabel(PlacementSession session)
        {
            return session.SendCost > 0
                ? "Skip tile (costs " + session.SendCost + " tile)" // "-1 tile" okunmuyordu (UI turu, 2026-11-29)
                : "Skip tile (" + session.FreeSendsLeft + " free)";
        }

        private static ButtonState StateOf(HudButtonSlot button, HudButton hovered)
        {
            if (!button.Enabled)
            {
                return ButtonState.Disabled;
            }
            return button.Id == hovered || button.Id == PressedNow ? ButtonState.Hover : ButtonState.Normal; // basılan da ters renkte
        }

        private static string ButtonsKey(List<HudButtonSlot> buttons, HudButton hovered)
        {
            var key = new System.Text.StringBuilder();
            foreach (HudButtonSlot button in buttons)
            {
                key.Append((int)StateOf(button, hovered)).Append(button.Id).Append(button.Label).Append(',');
            }
            return key.ToString();
        }

        /// <summary>
        /// Ortada bir menü kutusu: satırlar (ilki büyük başlık) ve altlarında alt alta, aynı genişlikte düğmeler.
        /// Düğmelerin yerleri <paramref name="slots"/> listesine eklenir. Kutunun yerini döndürür.
        /// </summary>
        public static RectInt AddMenu(MeshBuffer buffer, IReadOnlyList<string> lines, IReadOnlyList<HudButtonSlot> buttons,
            HudButton hovered, List<HudButtonSlot> slots, int secondLineScale = 1, int highlightLine = -1, bool primaryRow = false)
        {
            const int padding = 10;
            // Oyun sonu düzeni (UX turu, 2026-12-08): ilk düğme asıl iş (koyu, tam genişlik), öbürleri altında küçük ve yan yana.
            bool split = primaryRow && buttons.Count > 1;
            List<List<HudButtonSlot>> rows = split ? SecondaryRows(buttons, SecondaryRowWidth) : null;
            const int titleTopPadding = 8; // başlık çerçeveye yaslanmasın (gözden geçirme C8)
            const int lineGap = 6;
            const int buttonsGap = 10;
            const int titleScale = 3;
            int buttonWidth = 0;
            foreach (HudButtonSlot button in buttons)
            {
                if (split && button.Id != buttons[0].Id)
                {
                    continue; // küçük düğmeler kendi genişliğinde
                }
                buttonWidth = Mathf.Max(buttonWidth, PixelUi.ButtonWidth(button.Label, 1) + 16 + (button.IsSlider ? SliderTrackWidth + 8
                    : IsSettingRow(button) ? SettingValueGap : 0));
            }
            int buttonHeight = PixelUi.ButtonHeight(1);
            if (split)
            {
                foreach (List<HudButtonSlot> row in rows)
                {
                    buttonWidth = Mathf.Max(buttonWidth, RowWidth(row));
                }
            }
            int width = buttonWidth;
            int height = 0;
            for (int i = 0; i < lines.Count; i++)
            {
                int scale = i == 0 ? titleScale : i == 1 ? secondLineScale : 1;
                string shown = Unmuted(lines[i]);
                width = Mathf.Max(width, IsSwatch(lines[i]) ? SwatchWidth : PixelFont.Measure(shown) * scale);
                height += (IsSwatch(lines[i]) ? SwatchHeight : PixelFont.LineHeight * scale) + (i > 0 ? lineGap : 0);
            }
            if (split)
            {
                height += buttonsGap + buttonHeight + 2 * ButtonGap + rows.Count * buttonHeight + (rows.Count - 1) * ButtonGap;
            }
            else if (buttons.Count > 0)
            {
                height += buttonsGap + buttons.Count * buttonHeight + (buttons.Count - 1) * ButtonGap;
                for (int i = 0; i < buttons.Count; i++)
                {
                    height += SectionGapBefore(buttons, i);
                }
            }
            height += titleTopPadding;
            var panel = new RectInt(-(width / 2) - padding, -(height / 2) - padding, width + 2 * padding, height + 2 * padding);
            // Dışta 2 piksel siyah kontur: beyaz çerçeve açık karoların üstünde (ana menünün örnek haritası) kaybolmasın.
            PixelUi.AddRect(buffer, new RectInt(panel.x - 2, panel.y - 2, panel.width + 4, panel.height + 4), InkSurface.Ink);
            PixelUi.AddPanel(buffer, panel, 2, InkSurface.Ink, InkSurface.Paper);
            // Bauhaus (2026-11-20): kutunun üst kenarında mavi-sarı-kırmızı şerit.
            PixelUi.AddTricolorBar(buffer, new RectInt(panel.x + 2, panel.yMax - 2 - MenuBarHeight, panel.width - 4, MenuBarHeight));

            int top = panel.yMax - padding - titleTopPadding;
            for (int i = 0; i < lines.Count; i++)
            {
                int scale = i == 0 ? titleScale : i == 1 ? secondLineScale : 1;
                if (IsSwatch(lines[i]))
                {
                    top -= SwatchHeight + (i > 0 ? lineGap : 0);
                    AddSwatch(buffer, lines[i].Substring(SwatchMark.Length), top + SwatchHeight);
                    continue;
                }
                top -= PixelFont.LineHeight * scale + (i > 0 ? lineGap : 0);
                if (i == highlightLine)
                {
                    // Vurgulu satır ters renkte: beyaz şerit, siyah yazı.
                    int textWidth = PixelFont.Measure(lines[i]) * scale;
                    PixelUi.AddRect(buffer, new RectInt(-(textWidth / 2) - 4, top - 2, textWidth + 8, PixelFont.LineHeight * scale + 4),
                        InkSurface.Paper);
                    PixelUi.AddCenteredText(buffer, lines[i], 0, top + PixelFont.Below * scale, scale, InkSurface.Ink);
                    continue;
                }
                // Soluk satır (ayrıntı): bir ton açık ama okunur (MutedText); asıl satırlar koyu.
                PixelUi.AddCenteredText(buffer, Unmuted(lines[i]), 0, top + PixelFont.Below * scale, scale,
                    IsMuted(lines[i]) ? InkSurface.MutedText : InkSurface.Paper);
            }
            top -= buttonsGap;
            if (split)
            {
                HudButtonSlot main = buttons[0];
                top -= buttonHeight;
                var mainRect = new RectInt(-(buttonWidth / 2), top, buttonWidth, buttonHeight);
                // Asıl düğme her zaman koyu (üzerine gelinmiş gibi); öbürleri sade.
                PixelUi.AddButton(buffer, PressShift(mainRect, main.Id), main.Label, 1, main.Enabled ? ButtonState.Hover : ButtonState.Disabled);
                slots?.Add(main.WithRect(mainRect));
                top -= 2 * ButtonGap;
                foreach (List<HudButtonSlot> row in rows)
                {
                    top -= buttonHeight;
                    int x = -(RowWidth(row) / 2);
                    foreach (HudButtonSlot small in row)
                    {
                        var rect = new RectInt(x, top, PixelUi.ButtonWidth(small.Label, 1) + 8, buttonHeight);
                        PixelUi.AddButton(buffer, PressShift(rect, small.Id), small.Label, 1, StateOf(small, hovered));
                        slots?.Add(small.WithRect(rect));
                        x += rect.width + ButtonGap;
                    }
                    top -= ButtonGap;
                }
                return panel;
            }
            for (int i = 0; i < buttons.Count; i++)
            {
                HudButtonSlot button = buttons[i];
                top -= buttonHeight + SectionGapBefore(buttons, i);
                var rect = new RectInt(-(buttonWidth / 2), top, buttonWidth, buttonHeight);
                if (button.IsSlider)
                {
                    AddSlider(buffer, rect, button.Label, button.Value, StateOf(button, hovered));
                }
                else if (IsSettingRow(button))
                {
                    AddSettingRow(buffer, PressShift(rect, button.Id), button.Label, StateOf(button, hovered));
                }
                else
                {
                    PixelUi.AddButton(buffer, PressShift(rect, button.Id), button.Label, 1, StateOf(button, hovered));
                }
                slots?.Add(button.WithRect(rect));
                top -= ButtonGap;
            }
            return panel;
        }

        /// <summary>
        /// Oyun sonu kutusunun ayrıntı satırları (özet, gezegen, karo, sıra, sonraki günlük) soluk çizilir; başlık, skor,
        /// renk kareleri ve sonuç satırı öne çıkar (UX turu, 2026-12-08). Yeni liste döner; asıl liste değişmez.
        /// </summary>
        public static List<string> MuteDetails(IReadOnlyList<string> lines)
        {
            var result = new List<string>(lines.Count);
            for (int i = 0; i < lines.Count; i++)
            {
                result.Add(i >= 2 && IsDetailLine(lines[i]) ? Muted(lines[i]) : lines[i]);
            }
            return result;
        }

        /// <summary>Oyun sonu kutusunda ikinci planda kalan bilgi satırı mı.</summary>
        public static bool IsDetailLine(string line)
        {
            if (string.IsNullOrEmpty(line) || IsSwatch(line))
            {
                return false;
            }
            return line.StartsWith("Biggest patch", StringComparison.Ordinal)
                || line.StartsWith("Longest line", StringComparison.Ordinal)
                || line.StartsWith("Tiles placed", StringComparison.Ordinal)
                || line.StartsWith("Rank ", StringComparison.Ordinal)
                || line.StartsWith("Next daily planet", StringComparison.Ordinal)
                || (line.StartsWith("Planet ", StringComparison.Ordinal) && line.Contains("/"))
                || (line.StartsWith(GameTitleWord + " ", StringComparison.Ordinal) && line.Contains(" · ") && line.Contains("/"));
        }

        /// <summary>Soluk (ayrıntı) satırının başı: oyun sonu kutusunda ikinci planda kalan bilgiler (UX turu, 2026-12-08).</summary>
        public const string MutedMark = "\u0002";

        /// <summary>Küçük düğmelerin bir sırasının en çok genişliği (arayüz pikseli).</summary>
        public const int SecondaryRowWidth = 300;

        private static bool IsMuted(string line) => line != null && line.StartsWith(MutedMark, StringComparison.Ordinal);

        private static string Unmuted(string line) => IsMuted(line) ? line.Substring(MutedMark.Length) : line;

        /// <summary>Satırı soluk işaretler (zaten soluksa ya da boşsa aynen).</summary>
        public static string Muted(string line) => string.IsNullOrEmpty(line) || IsMuted(line) ? line : MutedMark + line;

        private static int RowWidth(List<HudButtonSlot> row)
        {
            int width = 0;
            foreach (HudButtonSlot button in row)
            {
                width += PixelUi.ButtonWidth(button.Label, 1) + 8 + ButtonGap;
            }
            return Mathf.Max(0, width - ButtonGap);
        }

        // İlkinden sonraki düğmeler dengeli sıralara (2 + 2, 3 + 3 gibi): her sıra en çok maxWidth; sığan en az sıra sayısı.
        private static List<List<HudButtonSlot>> SecondaryRows(IReadOnlyList<HudButtonSlot> buttons, int maxWidth)
        {
            int count = buttons.Count - 1;
            for (int rowCount = 1; ; rowCount++)
            {
                int perRow = (count + rowCount - 1) / rowCount;
                var rows = new List<List<HudButtonSlot>>();
                bool fits = true;
                for (int start = 1; start < buttons.Count; start += perRow)
                {
                    var row = new List<HudButtonSlot>();
                    for (int i = start; i < Mathf.Min(start + perRow, buttons.Count); i++)
                    {
                        row.Add(buttons[i]);
                    }
                    fits &= row.Count == 1 || RowWidth(row) <= maxWidth;
                    rows.Add(row);
                }
                if (fits || perRow == 1)
                {
                    return rows;
                }
            }
        }

        /// <summary>Oyun sonu kutusunda renk karesi satırının başı (metin değil, <see cref="ShareCard"/> kareleri).</summary>
        public const string SwatchMark = "\u0001";

        /// <summary>Renk karesinin kenarı (arayüz pikseli).</summary>
        public const int SwatchCell = 9;

        private const int SwatchGap = 2;

        private static int SwatchWidth => ShareCard.RowLength * (SwatchCell + SwatchGap) - SwatchGap;

        private static int SwatchHeight => 2 * SwatchCell + SwatchGap;

        private static bool IsSwatch(string line) => line != null && line.StartsWith(SwatchMark, StringComparison.Ordinal);

        // Kareler iki sıra, ortada; her kare koyu çerçeveli (beyaz kareler beyaz kutuda görünsün). UI malzemesinde
        // Ink ile Paper yer değiştirir: beyaz için Ink, çerçeve için Paper.
        private static void AddSwatch(MeshBuffer buffer, string letters, int top)
        {
            int left = -(SwatchWidth / 2);
            for (int i = 0; i < letters.Length; i++)
            {
                int x = left + (i % ShareCard.RowLength) * (SwatchCell + SwatchGap);
                int y = top - (i / ShareCard.RowLength + 1) * SwatchCell - (i / ShareCard.RowLength) * SwatchGap;
                PixelUi.AddRect(buffer, new RectInt(x, y, SwatchCell, SwatchCell), InkSurface.Paper);
                PixelUi.AddRect(buffer, new RectInt(x + 1, y + 1, SwatchCell - 2, SwatchCell - 2), SwatchSurface(letters[i]));
            }
        }

        private static InkSurface SwatchSurface(char letter)
        {
            switch (letter)
            {
                case 'C': return TilePalette.SliceSurface(Core.Tiles.EdgeType.Circle);
                case 'T': return TilePalette.SliceSurface(Core.Tiles.EdgeType.Triangle);
                case 'S': return TilePalette.SliceSurface(Core.Tiles.EdgeType.Square);
                case 'P': return TilePalette.SliceSurface(Core.Tiles.EdgeType.Cross);
                case 'W': return InkSurface.Ink;
                default: return InkSurface.Paper; // boş hücre koyu (⬛); temalı gezegen rengi yeşil/maviyle karışırdı
            }
        }

        private HudButton _draggingSlider = HudButton.None;

        /// <summary>
        /// Ses düzeyi çubuğunun değerini ayarlar (0..100). <paramref name="preview"/> ise yeni düzeyde örnek ses çalar
        /// (klavye); fareyle sürüklerken örnek bırakınca çalar.
        /// </summary>
        public void SetSlider(HudButton id, int value, bool preview)
        {
            GameSettings settings = GameSettings.Current;
            int before = id == HudButton.SoundVolume ? settings.SoundVolume : settings.MusicVolume;
            if (id == HudButton.SoundVolume)
            {
                settings.SetSoundVolume(value);
            }
            else if (id == HudButton.MusicVolume)
            {
                settings.SetMusicVolume(value);
            }
            else
            {
                return;
            }
            int after = id == HudButton.SoundVolume ? settings.SoundVolume : settings.MusicVolume;
            if (after != before)
            {
                Refresh();
                if (preview)
                {
                    PreviewSlider(id);
                }
            }
        }

        // Yeni ses düzeyini duyur: efekt çubuğunda karo sesi (müzik zaten o düzeyde çalıyor).
        private static void PreviewSlider(HudButton id)
        {
            if (id == HudButton.SoundVolume)
            {
                GameAudio.Play(Sound.Place);
            }
        }

        /// <summary>
        /// Ayarlar ekranında tekerleğin iki işini açıkça söyleyen satır (Ege, 2026-11-19: "Shift + wheel does the other job"
        /// anlaşılmıyordu). Mouse wheel ayarına göre değişir.
        /// </summary>
        public static string WheelHint(bool wheelRotates) => wheelRotates
            ? "Wheel: rotate tile · Shift + wheel: zoom"
            : "Wheel: zoom · Shift + wheel: rotate tile";

        /// <summary>Kaydırma çubuğunun izinin genişliği (arayüz pikseli).</summary>
        public const int SliderTrackWidth = 64;

        /// <summary>Kaydırma çubuğu kutusunda izin yeri: sağda, dikeyde ortada.</summary>
        public static RectInt SliderTrack(RectInt rect)
        {
            int height = 5;
            return new RectInt(rect.xMax - 8 - SliderTrackWidth, rect.y + 1 + (rect.height - 1 - height) / 2, SliderTrackWidth, height);
        }

        /// <summary>Ekran noktasının (arayüz pikseli) çubukta karşılık geldiği değer: 0..100, adıma yuvarlanır.</summary>
        public static int SliderValueAt(RectInt rect, int x)
        {
            RectInt track = SliderTrack(rect);
            float u = Mathf.Clamp01((x - track.x) / (float)Mathf.Max(1, track.width - 1));
            int step = GameSettings.VolumeStep;
            return Mathf.Clamp(Mathf.RoundToInt(u * 100f / step) * step, 0, 100);
        }

        /// <summary>
        /// 1-bit kaydırma çubuğu: düğme gibi kutu (üstüne gelince renkler döner), solda yazı, sağda iz. İzin dolu kısmı değere
        /// göredir; ucunda iki piksel geniş, izden yüksek bir tutamak durur.
        /// </summary>
        /// <summary>Ayar satırında ad ile değer arasındaki en az boşluk (arayüz pikseli).</summary>
        public const int SettingValueGap = 24;

        /// <summary>Menüde bir bölümü öbüründen ayıran ek boşluk (arayüz pikseli; ayarlar: görünüm, ses, eğitim, geri).</summary>
        public const int SectionGap = 8;

        /// <summary>"Ad: değer" biçiminde açılıp kapanan ayar mı (ad solda, değer sağda çizilir; Ege, 2026-12-09).</summary>
        public static bool IsSettingRow(HudButtonSlot button)
        {
            switch (button.Id)
            {
                case HudButton.ToggleFullscreen:
                case HudButton.ToggleWheel:
                case HudButton.ToggleAnimations:
                case HudButton.ToggleHints:
                case HudButton.ToggleFitLine:
                case HudButton.ToggleReduceMotion:
                case HudButton.ToggleMotion:
                case HudButton.ToggleUiSize:
                case HudButton.ToggleCamera:
                    return button.Label != null && button.Label.IndexOf(": ", StringComparison.Ordinal) > 0;
                default:
                    return false;
            }
        }

        /// <summary>Düğmenin önündeki bölüm boşluğu: ses çubuklarından, eğitim düğmesinden, skor silmeden ve uzun listede Geri'den önce.</summary>
        public static int SectionGapBefore(IReadOnlyList<HudButtonSlot> buttons, int index)
        {
            if (index <= 0 || index >= buttons.Count)
            {
                return 0;
            }
            HudButtonSlot button = buttons[index];
            bool firstSlider = button.IsSlider && !buttons[index - 1].IsSlider;
            bool apart = button.Id == HudButton.ReplayTutorial || button.Id == HudButton.ClearScores
                || (button.Id == HudButton.Back && index >= 3);
            return firstSlider || apart ? SectionGap : 0;
        }

        /// <summary>Ayar satırı: düğme kutusu, solda ayarın adı, sağda değeri ("Fullscreen ......... On").</summary>
        public static void AddSettingRow(MeshBuffer buffer, RectInt rect, string label, ButtonState state)
        {
            int split = label.IndexOf(": ", StringComparison.Ordinal);
            string name = label.Substring(0, split);
            string value = label.Substring(split + 2);
            PixelUi.AddButton(buffer, rect, string.Empty, 1, state);
            InkSurface ink = state == ButtonState.Hover ? InkSurface.Ink : InkSurface.Paper;
            int baseline = rect.y + 1 + PixelUi.ButtonPadding + PixelFont.Below;
            PixelUi.AddText(buffer, name, new Vector2Int(rect.x + 8, baseline), 1, ink);
            PixelUi.AddText(buffer, value, new Vector2Int(rect.xMax - 8 - PixelFont.Measure(value), baseline), 1, ink);
        }

        public static void AddSlider(MeshBuffer buffer, RectInt rect, string label, int value, ButtonState state)
        {
            bool hover = state == ButtonState.Hover;
            PixelUi.AddRect(buffer, rect, InkSurface.Paper);
            if (!hover)
            {
                PixelUi.AddRect(buffer, new RectInt(rect.x + 1, rect.y + 2, rect.width - 2, rect.height - 3), InkSurface.Ink);
            }
            InkSurface ink = hover ? InkSurface.Ink : InkSurface.Paper;
            InkSurface back = hover ? InkSurface.Paper : InkSurface.Ink;
            int baseline = rect.y + 1 + PixelUi.ButtonPadding + PixelFont.Below;
            PixelUi.AddText(buffer, label, new Vector2Int(rect.x + 8, baseline), 1, ink);
            RectInt track = SliderTrack(rect);
            // İz: ince çerçeve, içi boş; dolu kısım değere göre.
            PixelUi.AddPanel(buffer, track, 1, back, ink);
            int fill = Mathf.RoundToInt((track.width - 2) * Mathf.Clamp01(value / 100f));
            PixelUi.AddRect(buffer, new RectInt(track.x + 1, track.y + 1, fill, track.height - 2), ink);
            int knobX = Mathf.Clamp(track.x + 1 + fill - 1, track.x, track.xMax - 2);
            PixelUi.AddRect(buffer, new RectInt(knobX - 1, track.y - 2, 3, track.height + 4), back);
            PixelUi.AddRect(buffer, new RectInt(knobX, track.y - 2, 1, track.height + 4), ink);
        }

        // Animasyon kareleri (Ege, 2026-11-18). Animasyonlar kapalıysa hepsi durgun.
        private bool IsAnimating()
        {
            float now = Time.unscaledTime;
            return (_pulseAt >= 0f && now < _pulseAt + Mathf.Max(PulseSeconds, TilesRiseSeconds))
                || (_overAt >= 0f && now < _overAt + GameOverDropSeconds)
                || (controller != null && controller.LastIntroSeconds > 0f && now < IntroStart() + IntroSlideSeconds)
                || ConfettiActive
                || PressedNow != HudButton.None // basılan düğme yerine dönsün (2026-12-08)
                || now < _screenAt + ScreenSlideSeconds + 0.05f // menü kutusu kayarak gelir
                || _tutorial != null; // kart animasyonu, dürtme ve kenar oku kameraya göre her karede (anahtar değişmezse çizilmez)
        }

        // Sayaç zıplamasının ilerlemesi (0..1); zıplama yoksa −1.
        private float PulsePhase()
        {
            if (_pulseAt < 0f || _session == null || !_session.HasFiniteDeck)
            {
                return -1f;
            }
            float u = (Time.unscaledTime - _pulseAt) / PulseSeconds;
            return u >= 0f && u < 1f ? u : -1f;
        }

        /// <summary>Kazanılan karo yazısının ("+6") sayaçtan yükselme süresi (Ege, 2026-11-24: daha yavaş ve yumuşak).</summary>
        public const float TilesRiseSeconds = 2.2f;

        /// <summary>Yazının yükseldiği yol (arayüz birimi).</summary>
        public const float TilesRiseDistance = 34f;

        // Kazanılan karo yazısının ilerlemesi (0..1); yoksa −1. Sayaç zıplamasıyla aynı anda başlar.
        private float TilesRisePhase()
        {
            if (_pulseAt < 0f || _session == null || !_session.HasFiniteDeck)
            {
                return -1f;
            }
            float u = (Time.unscaledTime - _pulseAt) / TilesRiseSeconds;
            return u >= 0f && u < 1f ? u : -1f;
        }

        /// <summary>
        /// "+n" yazısının hâli (testler için): yükseklik (yumuşak yavaşlayarak), ölçek (hızlı belirir, sonda küçülerek kaybolur).
        /// </summary>
        public static (float rise, float scale) TilesRise(float u)
        {
            u = Mathf.Clamp01(u);
            float eased = 1f - Mathf.Pow(1f - u, 3f);                 // yavaşlayarak yükselir
            float pop = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(u / 0.12f)); // ilk %12'de belirir
            float fade = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((1f - u) / 0.25f)); // son %25'te küçülür
            return (eased * TilesRiseDistance, 3f * pop * fade);
        }

        // Nane rengi küçük kutuda koyu "+n": sayacın üstünden yumuşakça yükselir.
        private static void AddTilesRise(MeshBuffer buffer, string text, int centerX, int startY, float u)
        {
            (float rise, float scale) = TilesRise(u);
            if (scale < 0.2f)
            {
                return;
            }
            float width = PixelFont.Measure(text) * scale;
            float height = PixelFont.GlyphHeight * scale;
            float pad = 2f * scale;
            float y = startY + rise;
            float x0 = centerX - width / 2f - pad, x1 = centerX + width / 2f + pad;
            float y0 = y - pad, y1 = y + height + pad;
            float frame = Mathf.Max(1f, scale * 0.5f);
            PixelUi.AddPolygon(buffer, new[]
            {
                new Vector2(x0 - frame, y0 - frame), new Vector2(x1 + frame, y0 - frame),
                new Vector2(x1 + frame, y1 + frame), new Vector2(x0 - frame, y1 + frame),
            }, InkSurface.Paper); // arayüz malzemesinde koyu çerçeve
            PixelUi.AddPolygon(buffer, new[]
            {
                new Vector2(x0, y0), new Vector2(x1, y0), new Vector2(x1, y1), new Vector2(x0, y1),
            }, InkSurface.PlusColor);
            VectorFont.AddText(buffer, text, new Vector2(centerX - width / 2f, y), scale, InkSurface.Paper);
        }

        private float IntroStart() => _attachTime + (controller != null ? controller.LastIntroSeconds * 0.6f : 0f);

        // Açılışta kutuların ekran dışından kalan kayması (piksel).
        private int IntroSlide()
        {
            if (controller == null || controller.LastIntroSeconds <= 0f)
            {
                return 0;
            }
            float elapsed = Time.unscaledTime - IntroStart();
            return elapsed < 0f ? IntroSlidePixels : Mathf.RoundToInt(IntroSlidePixels * ViewEasing.Remaining(elapsed, IntroSlideSeconds));
        }

        // Oyun sonu kutusunun yukarıdan inişi: kalan yükseklik (piksel); çöküş sürerken ekranın üstünde bekler.
        /// <summary>Gezegendeki en büyük renk alanının boyu (kenar; görevlerdeki "sides" ile aynı birim).</summary>
        public static int BiggestPatch(Core.Map.CellMap map)
        {
            int best = 0;
            foreach (Core.Map.ElementGroup group in map.Groups.GetGroups())
            {
                if (group.Type >= Core.Tiles.EdgeType.Circle && group.Type <= Core.Tiles.EdgeType.Cross)
                {
                    best = Mathf.Max(best, group.Size);
                }
            }
            return best;
        }

        /// <summary>Oyun sonu özeti (polish, Ege 2026-12-07): "Biggest patch 14 sides · Longest line 6 · Perfect 9".</summary>
        public static string SummaryLine(PlacementSession session)
        {
            return "Biggest patch " + BiggestPatch(session.Map) + " sides · Longest line " + ScoreRules.LongestRail(session.Map)
                + " · Perfect " + session.PerfectCount;
        }

        /// <summary>Puan önizlemesinin yazısı: "+12".</summary>
        public static string PointsLabel(int points) => "+" + points;

        /// <summary>Puan etiketinin hücreden kayması (arayüz pikseli): sağ üst, karonun sembollerini örtmesin.</summary>
        public static readonly Vector2Int PointsLabelOffset = new Vector2Int(14, 12);

        /// <summary>Son çizilen puan etiketi var mı ve yazısı (testler).</summary>
        public string ShownPointsLabel { get; private set; } = string.Empty;

        // Eldeki karonun hücresinin ekrandaki yeri (arayüz birimi, merkez 0); kamera ya da el yoksa false.
        private bool TryPointsAnchor(out Vector2Int ui)
        {
            ui = default;
            Camera viewCamera = ViewCamera();
            MapView mapView = controller != null ? controller.MapView : null;
            if (viewCamera == null || mapView == null || controller == null || !controller.HasHover)
            {
                return false;
            }
            Vector3 world = mapView.transform.TransformPoint(mapView.CellPoint(controller.HoverCell, mapView.Palette.Thickness * mapView.HexSize));
            Vector3 viewport = viewCamera.WorldToViewportPoint(world);
            if (viewport.z <= 0f)
            {
                return false;
            }
            bool logical = display != null && display.IsActive;
            int uiWidth = UiWidth;
            int uiHeight = UiHeight;
            ui = new Vector2Int(Mathf.RoundToInt((viewport.x - 0.5f) * uiWidth), Mathf.RoundToInt((viewport.y - 0.5f) * uiHeight));
            return true;
        }

        // Koyu küçük etiket, beyaz yazı (arayüz malzemesinde Paper koyu, Ink beyaz çizer).
        private void AddPointsLabel(MeshBuffer buffer, string label, Vector2Int anchor, bool isPoints = true)
        {
            if (isPoints)
            {
                ShownPointsLabel = label;
            }
            int textWidth = PixelFont.Measure(label);
            var at = anchor + PointsLabelOffset;
            PixelUi.AddRect(buffer, new RectInt(at.x - 1, at.y - 1, textWidth + 10, PixelFont.LineHeight + 6), InkSurface.Ink);
            PixelUi.AddRect(buffer, new RectInt(at.x, at.y, textWidth + 8, PixelFont.LineHeight + 4), InkSurface.Paper);
            PixelUi.AddText(buffer, label, new Vector2Int(at.x + 4, at.y + 2 + PixelFont.Below), 1, InkSurface.Ink);
        }

        /// <summary>Oyun sonu kutusu inişini atlar (QA çekimleri kutuyu yerinde görsün).</summary>
        public void SkipGameOverDrop()
        {
            _overAt = -1f;
            Refresh();
        }

        private int GameOverDrop(int screenHeight)
        {
            if (_overAt < 0f || _session == null || !_session.IsOver || _screen != MenuScreen.None)
            {
                return 0;
            }
            float u = (Time.unscaledTime - _overAt) / GameOverDropSeconds;
            if (u >= 1f)
            {
                return 0;
            }
            return Mathf.RoundToInt(screenHeight * (1f - MapEffects.EaseOutBounce(Mathf.Max(0f, u))));
        }

        /// <summary>
        /// Gezegen satırı: kaplanan hücre sayısı; gezegen tamamen kaplandıysa bonusla birlikte ("Planet complete! Score x1.5").
        /// </summary>
        public static string PlanetLine(PlacementSession session)
        {
            Core.Map.CellMap map = session.Map;
            if (map.IsFull)
            {
                int percent = session.PlanetBonusPercent;
                string factor = percent % 100 == 0 ? (percent / 100).ToString()
                    : (percent / 100) + "." + (percent % 100 % 10 == 0 ? (percent % 100 / 10).ToString() : (percent % 100).ToString("00"));
                return "Planet complete! Score x" + factor;
            }
            return "Planet " + map.Count + "/" + map.Planet.CellCount;
        }

        /// <summary>Deste kutusunun üstündeki kısa gezegen sayacı: "Globle 1 · 31/96".</summary>
        public static string PlanetCounter(PlacementSession session) => PlanetCounter(session, false);

        /// <summary>Tutorial'da seviye adı yazılmaz (QA turu, 2026-11-25: yeni oyuncu Globle 1'den önce "Globle 2" görmesin).</summary>
        public static string PlanetCounter(PlacementSession session, bool tutorial)
        {
            int level = tutorial ? 0 : LevelProgress.LevelOf(session.Map.Planet.Size);
            return (level > 0 ? LevelProgress.Name(level) + " · " : "Planet ") + session.Map.Count + "/" + session.Map.Planet.CellCount;
        }

        /// <summary>Kalan karo bu kadar ya da azsa sayaç mercan zeminde.</summary>
        public const int LowTilesAt = 5;

        /// <summary>Karo azaldı mı (sürmekte olan, sınırlı destede <see cref="LowTilesAt"/> ya da az).</summary>
        /// <summary>
        /// Son karolar uyarısı (UX turu, 2026-12-08): hamle kalan karoyu 3'e indirdiyse "3 tiles left", 1'e indirdiyse
        /// "Last tile!"; kazanılan karolar sayıyı eşiğin üstünde tuttuysa ya da deste sınırsızsa boş.
        /// </summary>
        public static string TilesWarning(PlacementSession session, MoveReport report)
        {
            if (session == null || report == null || session.IsOver || !session.HasFiniteDeck)
            {
                return string.Empty;
            }
            int left = session.TilesLeft;
            int before = left + 1 - report.TilesGained - report.QuestTilesGained;
            if (left == 1 && before > 1)
            {
                return LastTileText;
            }
            return left == FewTilesAt && before > FewTilesAt ? FewTilesAt + " tiles left" : string.Empty;
        }

        /// <summary>Uyarının ilk eşiği.</summary>
        public const int FewTilesAt = 3;

        /// <summary>Son karo uyarısı.</summary>
        public const string LastTileText = "Last tile!";

        public static bool LowOnTiles(PlacementSession session)
        {
            return session != null && !session.IsOver && session.TilesLeft != TileSources.Unlimited && session.TilesLeft <= LowTilesAt;
        }

        /// <summary>Deste kutusundaki sayaç: oyuncunun koyabileceği karo (eldeki dahil); sınırsız destede boş.</summary>
        public static string CounterText(PlacementSession session)
        {
            int left = session.TilesLeft;
            return left == TileSources.Unlimited ? string.Empty : left.ToString();
        }

        // Sıradaki karolar değişince arayüz yeniden çizilsin diye tutulan anahtar (görünen metinden ayrı).
        private string UpcomingKey(PlacementSession session)
        {
            var key = new System.Text.StringBuilder(GuideKeepsHudSimple ? "s" : "");
            for (int i = 0; i < UpcomingCount; i++)
            {
                key.Append(PeekUpcoming(session, i, out Core.Tiles.Tile tile) ? tile.PackedKey : -1).Append(',');
            }
            return key.ToString();
        }

        /// <summary>
        /// Kutuda gösterilecek sıradaki karo. Derslerde ilk eller dost karoyla değiştirildiğinden önizleme de onları
        /// gösterir (oynanış turu, 2026-11-26: kutu hiç gelmeyecek karoyu gösteriyordu).
        /// </summary>
        public bool PeekUpcoming(PlacementSession session, int offset, out Core.Tiles.Tile tile)
        {
            return _tutorial != null && session == _tutorialSession
                ? _tutorial.TryPeekUpcoming(offset, out tile)
                : session.TryPeekNext(offset, out tile);
        }

        /// <summary>Sıradaki karoların tepsisindeki küçük başlık (karo eldeki sanılmasın).</summary>
        public const string UpcomingLabel = "Next";

        /// <summary>Deste kutusu: kalan karo sayacı (KALAN) ve sıradaki iki karonun yukarıdan görünüşü.</summary>
        private void AddDeckPanel(MeshBuffer buffer, int width, int height)
        {
            // Dersler sürerken yalnızca karo sayacı (sıradaki karolar sonra; sade başlangıç, 2026-12-08).
            bool simple = GuideKeepsHudSimple;
            int panelWidth = simple ? DeckTrayLeft + 2 : DeckPanelWidth;
            var rect = new RectInt(width / 2 - DeckPanelMargin - panelWidth, -height / 2 + DeckPanelMargin,
                panelWidth, DeckPanelHeight);
            _deckRect = rect;
            _hasDeckRect = true;
            PixelUi.AddPanel(buffer, rect, 2, InkSurface.Ink, InkSurface.Paper);
            if (LowOnTiles(_session))
            {
                // Karo azaldı (UI turu, 2026-11-29): sayacın zemini mercan; oyun sonu sürpriz olmasın.
                PixelUi.AddRect(buffer, new RectInt(rect.x + 2, rect.y + 2, DeckTrayLeft - 2, rect.height - 4), InkSurface.SquareColor);
            }
            string counter = CounterText(_session);
            int counterX = rect.x + DeckTrayLeft / 2; // sayaç tepsinin solundaki alanın ortasında
            float pulse = PulsePhase();
            if (counter.Length > 0 && pulse >= 0f)
            {
                // Görev sonrası (Ege, 2026-11-18): sayaç şişip zıplar, ters renge döner; kazanılan karo üstünde yükselir.
                float swell = Mathf.Sin(Mathf.PI * pulse);
                int scale = swell > 0.3f ? 4 : 3;
                int lift = Mathf.RoundToInt(swell * 5f);
                int digitsWidth = PixelFont.Measure(counter) * scale;
                int digitsHeight = PixelFont.LineHeight * scale;
                int baseY = rect.y + 29 - (scale - 3) * PixelFont.LineHeight / 2 + lift;
                if (swell > 0.3f)
                {
                    PixelUi.AddRect(buffer, new RectInt(counterX - digitsWidth / 2 - 4, baseY - PixelFont.Below * scale - 3,
                        digitsWidth + 8, digitsHeight + 6), InkSurface.Paper);
                }
                PixelUi.AddCenteredText(buffer, counter, counterX, baseY, scale, swell > 0.3f ? InkSurface.Ink : InkSurface.Paper);
                PixelUi.AddCenteredText(buffer, "Tiles", counterX, rect.y + 12, 1, InkSurface.Paper);
            }
            else if (counter.Length > 0)
            {
                PixelUi.AddCenteredText(buffer, counter, counterX, rect.y + 29, 3, InkSurface.Paper);
                PixelUi.AddCenteredText(buffer, "Tiles", counterX, rect.y + 12, 1, InkSurface.Paper);
            }
            float rising = TilesRisePhase();
            if (counter.Length > 0 && rising >= 0f && _pulseTiles > 0)
            {
                AddTilesRise(buffer, "+" + _pulseTiles, counterX, rect.yMax + 4, rising);
            }
            if (pulse < 0f)
            {
                // Gezegen sayacı (Ege'nin kararı, 2026-11-19): kaç hücre kaplandı; deste kutusunun hemen üstünde.
                // "Globle 1 · 16/96" Skip tile düğmesiyle yan yana sığmıyor (2026-11-20): düğmenin üstüne, sağa hizalı.
                string planet = controller != null && controller.IsDaily
                    ? "Daily · " + _session.Map.Count + "/" + _session.Map.Planet.CellCount
                    : controller != null && controller.IsChain
                        ? "Chain " + controller.ChainStage + " · " + _session.Map.Count + "/" + _session.Map.Planet.CellCount
                        : PlanetCounter(_session);
                int planetWidth = PixelFont.Measure(planet);
                int planetY = rect.yMax - 2 + PixelUi.ButtonHeight(1) + 3;
                int planetX = rect.xMax - planetWidth - 8;
                PixelUi.AddRect(buffer, new RectInt(planetX - 1, planetY - 1, planetWidth + 10, PixelFont.LineHeight + 6), InkSurface.Paper);
                PixelUi.AddRect(buffer, new RectInt(planetX, planetY, planetWidth + 8, PixelFont.LineHeight + 4), InkSurface.Ink);
                PixelUi.AddText(buffer, planet, new Vector2Int(planetX + 4, planetY + 2 + PixelFont.Below), 1, InkSurface.Paper);
            }

            MapView mapView = controller != null ? controller.MapView : null;
            if (mapView == null || simple)
            {
                return;
            }
            // Sıradaki karolar gezegen renginde bir tepside durur (2026-11-22): karonun boş (kırık beyaz) bölgeleri kutunun
            // kırık beyaz zeminiyle karışıp kayboluyordu; haritadaki gibi koyu zeminde karonun biçimi okunur.
            int trayX = rect.x + DeckTrayLeft;
            PixelUi.AddRect(buffer, new RectInt(trayX, rect.y + 2, rect.xMax - 2 - trayX, rect.height - 4), InkSurface.Planet);
            int centerY = rect.y + rect.height / 2;
            // Başlık sağ üst köşede, küçük karonun üstünde (büyük karonun tepesi ortada boşluk bırakmıyor).
            PixelUi.AddCenteredText(buffer, UpcomingLabel, rect.x + UpcomingOffsetX[1], rect.yMax - 13, 1, InkSurface.Paper);
            for (int i = 0; i < UpcomingCount; i++)
            {
                if (!PeekUpcoming(_session, i, out Core.Tiles.Tile tile))
                {
                    continue;
                }
                ShowUpcoming(i, mapView.GetTileMesh(tile),
                    new Vector3(rect.x + UpcomingOffsetX[i], centerY, UpcomingDepth), UpcomingRadius[i]);
            }
        }

        /// <summary>
        /// Önizleme karosunun arayüz kamerasına göre dönüşü: haritadaki bir karonun oyun kamerasına göre dönüşünün aynısı
        /// (kameranın dönüşünün tersi). Böylece önizleme sahadaki karolarla aynı eğimle görünür: üst yüz aynı oranda kısalır,
        /// güney yan yüzü görünür. Kamera yoksa tam tepeden (X'te −90°) bakılır.
        /// </summary>
        public static Quaternion UpcomingRotation(Camera viewCamera)
        {
            // Gezegende kamera yüzeye hep karşıdan bakar: önizleme karosu da üstten, güney yan yüzü az görünecek eğimle.
            return Quaternion.Euler(-70f, 0f, 0f);
        }

        private Camera ViewCamera()
        {
            if (controller != null && controller.ViewCamera != null)
            {
                return controller.ViewCamera;
            }
            return display != null ? display.SourceCamera : null;
        }

        // Karo mesh'i (XZ düzlemi, +Y yukarı) oyun kamerasının açısıyla döndürülür (UpcomingRotation); kuzey ekranın yukarısıdır.
        private void ShowUpcoming(int index, Mesh mesh, Vector3 position, float radius)
        {
            if (_upcomingObjects[index] == null)
            {
                var upcomingObject = new GameObject("Sıradaki karo " + (index + 1)) { layer = UiLayer };
                upcomingObject.transform.SetParent(transform, false);
                _upcomingFilters[index] = upcomingObject.AddComponent<MeshFilter>();
                var meshRenderer = upcomingObject.AddComponent<MeshRenderer>();
                meshRenderer.sharedMaterial = material;
                meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
                meshRenderer.receiveShadows = false;
                _upcomingObjects[index] = upcomingObject;
            }
            _upcomingFilters[index].sharedMesh = mesh;
            Transform upcomingTransform = _upcomingObjects[index].transform;
            upcomingTransform.localPosition = position;
            upcomingTransform.localRotation = UpcomingRotation(ViewCamera());
            // Her eksende aynı ölçek: kalınlık sahadaki oranında görünür. Eğik karo derinlikte ±radius kadar yer kaplar;
            // UpcomingDepth ve kamera uzaklığı bunu panelin önünde ve kameranın görüş aralığında tutar.
            upcomingTransform.localScale = new Vector3(radius, radius, radius);
            _upcomingObjects[index].SetActive(true);
        }

        private void HideUpcoming()
        {
            foreach (GameObject upcomingObject in _upcomingObjects)
            {
                if (upcomingObject != null)
                {
                    upcomingObject.SetActive(false);
                }
            }
        }

        /// <summary>Sıradaki karo önizlemesi görünüyor mu (testler için).</summary>
        public bool IsUpcomingShowing(int index)
        {
            return _upcomingObjects[index] != null && _upcomingObjects[index].activeSelf;
        }

        /// <summary>
        /// Arayüzün satırları. Oyun sürerken: ilk satır ipucu, sonra kalan karo (sınırlı destede), varsa en sonda kusursuz
        /// bildirimi. Duraklatma ve oyun
        /// sonunda: ilk satır başlık. Dört ihtiyacın değeri de gösterilir; skorun neden düşük olduğu görünsün (GDD 8).
        /// </summary>
        public static List<string> Lines(PlacementSession session, bool paused, int toastGained, int toastQuests = 0)
        {
            return Lines(session, paused, toastGained, toastQuests, false, default);
        }

        /// <summary>
        /// Satırlar; oyun bittiyse ve rekor sonucu verildiyse en yüksek skor satırı eklenir (Backlog M4-3): "Yeni rekor!"
        /// ya da "En yüksek skor 42".
        /// </summary>
        public static List<string> Lines(PlacementSession session, bool paused, int toastGained, int toastQuests,
            bool hasHighScore, HighScoreResult highScore)
        {
            return Lines(session, paused, toastGained, toastQuests, hasHighScore, highScore, 0);
        }

        /// <summary>Satırlar; <paramref name="rank"/> &gt; 0 ise oyun sonunda rekor tablosundaki sıra da yazılır.</summary>
        public static List<string> Lines(PlacementSession session, bool paused, int toastGained, int toastQuests,
            bool hasHighScore, HighScoreResult highScore, int rank)
        {
            var lines = new List<string>();
            if (session == null)
            {
                return lines;
            }
            if (session.IsOver)
            {
                lines.Add("Game over");
                lines.Add("Score " + session.Score); // büyük yazılır (AddMenu ikinci satır ölçeği)
                // En sade görünüm (2026-11-24): oyun sonu yalnızca skor, gezegen, karo ve görev; ihtiyaç dökümü yok.
                if (!StylePrototype.ScoreOnly)
                {
                    lines.Add(NeedLine(session));
                    // Kural sürümü 11: skor ihtiyaçlardan gelmez; darboğaz yerine ray ve enerji.
                    lines.Add("Longest line " + ScoreRules.LongestRail(session.Map));
                }
                lines.Add(PlanetLine(session));
                lines.Add("Tiles placed " + session.PlacedCount + (session.Quests != null ? "   Quests " + session.Quests.CompletedCount : ""));
                if (!StylePrototype.ScoreOnly)
                {
                    lines.Add(HudText.EarnedLine(session));
                }
                if (hasHighScore)
                {
                    lines.Add(!highScore.Previous.HasScore ? "First score saved"
                        : highScore.IsNewBest ? "New high score!" : "High score " + highScore.Best.Score);
                    if (rank > 1 && !highScore.IsNewBest)
                    {
                        lines.Add("Rank " + rank + " in high scores");
                    }
                }
                return lines;
            }
            if (paused)
            {
                lines.Add("Paused");
                lines.Add("Score " + session.Score + "   Tiles left " + session.TilesLeft);
                if (!StylePrototype.ScoreOnly)
                {
                    lines.Add(NeedLine(session));
                }
                return lines;
            }
            string counter = CounterText(session);
            if (counter.Length > 0)
            {
                lines.Add("Tiles " + counter);
            }
            if (toastGained > 0 || toastQuests > 0)
            {
                // Bildirim her zaman son satır.
                string perfect = toastGained > 0 ? "Perfect +" + toastGained + (toastGained == 1 ? " tile" : " tiles") : "";
                string quest = toastQuests > 0 ? "Quest +" + toastQuests + (toastQuests == 1 ? " tile" : " tiles") : "";
                lines.Add(perfect.Length > 0 && quest.Length > 0 ? perfect + "  " + quest : perfect + quest);
            }
            return lines;
        }

        // Eldeki karonun durumu değiştiyse önizlemeyi yeniden hesaplar ve true döner.
        private bool UpdateHover()
        {
            bool active = _session != null && controller != null && controller.HasHover && _session.HasHand
                && !_session.IsOver && !IsPaused;
            if (!active)
            {
                bool changed = _hoverActive;
                _hoverActive = false;
                _hasPreview = false;
                _hasPlacement = false;
                _blockReason = Core.Map.LineBlock.None;
                _finishing.Clear();
                _questChanges.Clear();
                return changed;
            }
            CellCoord cell = controller.HoverCell;
            if (_hoverActive && cell == _hoverCell && _hoverRotation == _session.HandRotation
                && _hoverPlaced == _session.PlacedCount && _hoverLeft == _session.TilesLeft)
            {
                return false;
            }
            _hoverActive = true;
            _hoverCell = cell;
            _hoverRotation = _session.HandRotation;
            _hoverPlaced = _session.PlacedCount;
            _hoverLeft = _session.TilesLeft;
            _hasPreview = _session.TryPreviewNeeds(cell, _previewNeeds);
            _finishing.Clear();
            _questChanges.Clear();
            _hasPlacement = _session.TryPreviewPlacement(cell, out _placement, _finishing, _questChanges);
            _blockReason = _hasPlacement ? Core.Map.LineBlock.None : _session.Map.LineBlockReason(cell, _session.Hand);
            return true;
        }

        // Üst köşede (sol: ihtiyaçlar, sağ: görevler) siyah kutu; işaretli satırlar ters renkte (beyaz şerit, siyah yazı).
        /// <summary>Mod açıklamasının kutusu: menü kutusunun hemen altında, ortada (ekranın altına taşmaz).</summary>
        public static RectInt ModeTipRect(string tip, RectInt menu, int screenHeight)
        {
            const int padding = 4;
            int w = PixelFont.Measure(tip) + 2 * padding;
            int h = PixelFont.LineHeight + 2 * padding;
            int y = Mathf.Max(-screenHeight / 2 + 2, menu.yMin - h - 8);
            return new RectInt(-w / 2, y, w, h);
        }

        /// <summary>
        /// Ana menüde oyun modunun üstüne gelince (ya da klavyeyle seçince) yanında çıkan kısa açıklama (Ege, 2026-12-09:
        /// "farklı oyun modlarının üstüne gelince ne olduklarını açıkla"). Açıklaması olmayan düğmede boş.
        /// </summary>
        public static string ModeTip(HudButton id)
        {
            switch (id)
            {
                case HudButton.Play: return "Fill the chosen planet before your tiles run out";
                case HudButton.Daily: return "A new planet every day · same deck for everyone";
                case HudButton.Chain: return "Endless · fill a planet, move on to a bigger one";
                case HudButton.CycleLevel: return "Choose which planet to play";
                default: return string.Empty;
            }
        }

        /// <summary>
        /// Seviye düğmesinin açılır kutusu (Ege, 2026-11-19): kilit ipucu ("Cover all of level 1 to unlock level 2") menüde
        /// sürekli yazmaz; fare seviye düğmesinin üstüne gelince (ya da klavyeyle seçilince) düğmenin sağında küçük bir
        /// kutuda görünür. Ekrandan taşacaksa düğmenin altına iner. Gösterildiyse kutunun yerini döndürür.
        /// </summary>
        public static bool TryLevelPopupRect(string hint, IReadOnlyList<HudButtonSlot> slots, int screenWidth, out RectInt popup,
            HudButton target = HudButton.CycleLevel)
        {
            popup = default;
            if (string.IsNullOrEmpty(hint))
            {
                return false;
            }
            foreach (HudButtonSlot slot in slots)
            {
                if (slot.Id != target)
                {
                    continue;
                }
                const int padding = 4;
                int w = PixelFont.Measure(hint) + 2 * padding;
                int h = PixelFont.LineHeight + 2 * padding;
                int x = slot.Rect.xMax + 6;
                int y = slot.Rect.y + (slot.Rect.height - h) / 2;
                if (x + w > screenWidth / 2 - CornerMargin)
                {
                    x = slot.Rect.x + (slot.Rect.width - w) / 2; // sağa sığmıyor: düğmenin altına
                    y = slot.Rect.y - h - 2;
                }
                popup = new RectInt(x, y, w, h);
                return true;
            }
            return false;
        }

        private static void AddLevelPopup(MeshBuffer buffer, string hint, IReadOnlyList<HudButtonSlot> slots, int screenWidth,
            bool warning = false, HudButton target = HudButton.CycleLevel)
        {
            if (!TryLevelPopupRect(hint, slots, screenWidth, out RectInt popup, target))
            {
                return;
            }
            // Arayüz malzemesinde Ink kırık beyaz, Paper kömür: ipucu kömür kutuda kırık beyaz yazı; demo uyarısı kırmızı kutu.
            PixelUi.AddRect(buffer, new RectInt(popup.x - 1, popup.y - 1, popup.width + 2, popup.height + 2), InkSurface.Ink);
            PixelUi.AddRect(buffer, popup, warning ? InkSurface.SquareColor : InkSurface.Paper);
            PixelUi.AddText(buffer, hint, new Vector2Int(popup.x + 4, popup.y + 4 + PixelFont.Below), 1, InkSurface.Ink);
        }

        /// <summary>Sol üst paneldeki skor satırının yazı ölçeği (Ege, 2026-11-19: skor büyük, ihtiyaçlar küçük).</summary>
        public const int ScoreRowScale = 2;

        private static bool AddCornerPanel(MeshBuffer buffer, List<(string text, bool bottleneck)> rows, int width, int height,
            bool right, int minTextWidth, out RectInt rect, int firstRowScale = 1, IReadOnlyList<int> icons = null)
        {
            rect = default;
            if (rows.Count == 0)
            {
                return false;
            }
            const int padding = 5;
            // Büyük ilk satırın altındaki küçük satırlar sıkışık durur: göz önce skoru, sonra ayrıntıyı okur.
            int rowGap = firstRowScale > 1 ? 2 : 3;
            int textWidth = minTextWidth;
            int panelHeight = 2 * padding;
            for (int i = 0; i < rows.Count; i++)
            {
                int scale = i == 0 ? firstRowScale : 1;
                int iconSpace = icons != null && i < icons.Count && icons[i] != IconNone ? RowIconSpace : 0;
                textWidth = Mathf.Max(textWidth, PixelFont.Measure(rows[i].text) * scale + iconSpace);
                panelHeight += PixelFont.LineHeight * scale + (i > 0 ? rowGap : 0);
            }
            if (firstRowScale > 1 && rows.Count > 1)
            {
                panelHeight += 2; // skorun altında ince boşluk
            }
            int panelWidth = textWidth + 2 * padding;
            int x = right ? width / 2 - CornerMargin - panelWidth : -width / 2 + CornerMargin;
            rect = new RectInt(x, height / 2 - CornerMargin - panelHeight, panelWidth, panelHeight);
            PixelUi.AddPanel(buffer, rect, 2, InkSurface.Ink, InkSurface.Paper);
            int top = rect.yMax - padding;
            for (int i = 0; i < rows.Count; i++)
            {
                (string text, bool bottleneck) = rows[i];
                int scale = i == 0 ? firstRowScale : 1;
                int rowHeight = PixelFont.LineHeight * scale;
                top -= rowHeight;
                if (bottleneck)
                {
                    PixelUi.AddRect(buffer, new RectInt(rect.x + 2, top - 1, rect.width - 4, rowHeight + 2), InkSurface.Paper);
                }
                int textX = rect.x + padding;
                int icon = icons != null && i < icons.Count ? icons[i] : IconNone;
                if (icon != IconNone)
                {
                    // Bauhaus simgesi (2026-11-20): satırın tipi biçim ve renkle; yazı simgenin sağında.
                    float bodyMiddle = top + PixelFont.Below * scale + PixelFont.GlyphHeight * scale * 0.5f;
                    AddRowIcon(buffer, icon, new Vector2(textX, bodyMiddle - RowIconSize * 0.5f),
                        bottleneck ? InkSurface.Paper : InkSurface.Ink);
                    textX += RowIconSpace;
                }
                PixelUi.AddText(buffer, text, new Vector2Int(textX, top + PixelFont.Below * scale),
                    scale, bottleneck ? InkSurface.Ink : InkSurface.Paper);
                top -= rowGap + (i == 0 && firstRowScale > 1 ? 2 : 0);
            }
            return true;
        }

        private static string NeedLine(PlacementSession session)
        {
            int[] values = session.NeedValues();
            return "Circle " + values[0] + "  Triangle " + values[1] + "  Square " + values[2] + "  Plus " + values[3];
        }
        private void EnsurePanelObject()
        {
            if (_panelObject != null)
            {
                return;
            }
            _panelObject = new GameObject("Arayüz paneli") { layer = UiLayer };
            _panelObject.transform.SetParent(transform, false);
            _panelFilter = _panelObject.AddComponent<MeshFilter>();
            var meshRenderer = _panelObject.AddComponent<MeshRenderer>();
            meshRenderer.sharedMaterial = UiMaterial;
            meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
            meshRenderer.receiveShadows = false;
        }

        /// <summary>Arayüz kamerasını piksel ekranın hedefine bağlar; piksel ekran yoksa arayüz çizilmez.</summary>
        private void EnsureCamera()
        {
            if (display == null || !display.IsActive)
            {
                if (!_warnedNoDisplay && Application.isPlaying)
                {
                    _warnedNoDisplay = true;
                    Debug.LogWarning("Arayüz çizilemiyor: piksel ekran etkin değil.", this);
                }
                return;
            }
            if (_uiCamera == null)
            {
                var cameraObject = new GameObject("Arayüz kamerası");
                cameraObject.transform.SetParent(transform, false);
                cameraObject.transform.localPosition = new Vector3(0f, 0f, -UiCameraDistance);
                _uiCamera = cameraObject.AddComponent<Camera>();
                _uiCamera.orthographic = true;
                _uiCamera.cullingMask = 1 << UiLayer;
                _uiCamera.nearClipPlane = 0.1f;
                _uiCamera.farClipPlane = UiCameraDistance * 2f;
                _uiCamera.allowHDR = false;
                _uiCamera.allowMSAA = false;
                _uiCamera.GetUniversalAdditionalCameraData().renderType = CameraRenderType.Overlay;
                display.SourceCamera.GetUniversalAdditionalCameraData().cameraStack.Add(_uiCamera);
            }
            ApplyPixelProjection(_uiCamera, UiWidth, UiHeight);
        }

        /// <summary>
        /// Arayüz kamerasını piksel ekranın hedefine oturtur: 1 birim = 1 piksel, yatayda da dikeyde de. Yığındaki üst
        /// kamera en-boy oranını kendiliğinden Game penceresinden (ekrandan) alır; pencere 16:9 değilse arayüz yatayda
        /// sıkışır ya da genişler. Bu yüzden oran hedefin oranına sabitlenir.
        /// </summary>
        public static void ApplyPixelProjection(Camera camera, int width, int height)
        {
            camera.orthographicSize = height * 0.5f;
            camera.aspect = (float)width / height;
        }
    }
}
