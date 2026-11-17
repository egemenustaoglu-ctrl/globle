using System;
using System.Collections.Generic;
using MarsRomantik.Core.Hex;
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
    }

    /// <summary>Bir düğmenin kimliği, etiketi ve basılabilir olup olmadığı; çizildikten sonra ekrandaki yeri.</summary>
    public readonly struct HudButtonSlot
    {
        public HudButtonSlot(HudButton id, string label, bool enabled, RectInt rect)
        {
            Id = id;
            Label = label;
            Enabled = enabled;
            Rect = rect;
        }

        public HudButton Id { get; }
        public string Label { get; }
        public bool Enabled { get; }

        /// <summary>Arayüz pikseli (merkez 0); <see cref="HudView.Buttons"/> listesinde boştur.</summary>
        public RectInt Rect { get; }

        public HudButtonSlot WithRect(RectInt rect)
        {
            return new HudButtonSlot(Id, Label, Enabled, rect);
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
        private const int DeckPanelWidth = 196;
        private const int DeckPanelHeight = 80;
        private const int DeckPanelMargin = 6;
        private static readonly int[] UpcomingRadius = { 34, 27 };
        private static readonly int[] UpcomingOffsetX = { 94, 161 };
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
        private HexCoord _hoverCell;
        private int _hoverRotation;
        private int _hoverPlaced;
        private int _hoverLeft;
        private bool _hasPreview;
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
        private int _clickFrame = -1;
        private bool _confirmNewGame;

        // Görev etiketleri (Backlog M3-4): ayrı bir mesh; kamera kayınca ya da görevler değişince yeniden üretilir.
        private GameObject _tagObject;
        private MeshFilter _tagFilter;
        private Mesh _tagMesh;
        private readonly List<QuestTag> _tags = new List<QuestTag>();
        private readonly List<(int questId, HexCoord cell, Vector2Int anchor, string text)> _tagSources =
            new List<(int, HexCoord, Vector2Int, string)>();
        private int _hoveredQuest = -1;
        private int _tagHovered = -1;
        private readonly List<RectInt> _tagAvoid = new List<RectInt>();
        private int _highlightVersion;
        private QuestHighlightView _questHighlight;
        private readonly List<(int, int, int, int, int, int)> _tagState = new List<(int, int, int, int, int, int)>();
        private readonly List<(int, int, int, int, int, int)> _tagStateNow = new List<(int, int, int, int, int, int)>();
        private Vector3 _anchorCameraPosition;

        /// <summary>Gösterilen görev etiketleri (arayüz pikselinde; testler için).</summary>
        public IReadOnlyList<QuestTag> QuestTagsShown => _tags;

        /// <summary>Üzerine gelinen etiketin görevi; yoksa −1.</summary>
        public int HoveredQuest => _hoveredQuest;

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
            controller.PointerBlocked = IsPointerOverUi;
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
            if (_session != null)
            {
                _session.MoveCompleted += OnMove;
                _session.MoveUndone += OnUndo;
                _session.GameEnded += OnGameEnded;
                _session.HandSentToBottom += OnSent;
            }
            IsPaused = false;
            _confirmNewGame = false;
            _toastUntil = 0f;
            // Yeni oyunda görev kimlikleri baştan başlar: eski etiket ve vurgu kalmasın.
            _tags.Clear();
            _tagState.Clear();
            _tagHovered = -1;
            _hoveredQuest = -1;
            if (_questHighlight != null)
            {
                _questHighlight.Hide();
            }
            // Yeni oturumda harita mesh'leri yeniden üretilir; önizleme eski mesh'le kalmasın diye her şey yeniden çizilir.
            _shownText = null;
            _shownUpcomingKey = null;
            _shownButtonsKey = null;
            _hovered = HudButton.None;
            _hoverActive = false;
            _hasPreview = false;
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
            IsPaused = !IsPaused;
            _confirmNewGame = false;
            SetInput();
            Refresh();
        }

        /// <summary>Oyun ortasında "Yeni oyun" bir kez basıldı, onay bekliyor (Ege'nin kararı, 2026-11-17).</summary>
        public bool IsConfirmingNewGame => _confirmNewGame;

        /// <summary>Duraklatma menüsünden oyunu bitirir (E). O andaki skor kaydedilir (GDD 3).</summary>
        public void EndGameFromMenu()
        {
            if (_session == null || !IsPaused)
            {
                return;
            }
            IsPaused = false;
            _confirmNewGame = false;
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
        /// Düğmeye basar: gösteriliyor ve açıksa işini yapar, true döner. Kısayol tuşları (Esc, Z, E; R yalnızca oyun sonunda) aynı işleri
        /// görmeye devam eder; ekranda yazılmazlar.
        /// </summary>
        public bool Press(HudButton id)
        {
            if (!TryGetButton(id, out HudButtonSlot slot) || !slot.Enabled)
            {
                return false;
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
                    EndGameFromMenu();
                    return true;
                case HudButton.NewGame:
                    if (controller == null)
                    {
                        return false;
                    }
                    // Oyun sürerken ilk basış yalnızca onay ister; yarım oyun rekora girmez (Ege'nin kararı, 2026-11-17).
                    if (_session != null && !_session.IsOver && !_confirmNewGame)
                    {
                        _confirmNewGame = true;
                        Refresh();
                        return true;
                    }
                    _confirmNewGame = false;
                    controller.Begin();
                    return true;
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
            if (_clickFrame == Time.frameCount)
            {
                return true;
            }
            if (!TryScreenToUi(screen, out Vector2Int pixel))
            {
                return false;
            }
            return ButtonAt(pixel) != HudButton.None || (_hasDeckRect && _deckRect.Contains(pixel))
                || (_hasGapRect && _gapRect.Contains(pixel)) || (_hasNeedsRect && _needsRect.Contains(pixel));
            // Görev etiketleri tıklamayı engellemez: uzak görünümde boş hücreleri örter (konsey, Parça 18; Ege'ye soruldu).
        }

        /// <summary>Gösterilen deste kutusunun yeri (arayüz pikseli); oyun sürmüyorsa false.</summary>
        public bool TryGetDeckRect(out RectInt rect)
        {
            rect = _deckRect;
            return _hasDeckRect;
        }

        // Ekran pikselini arayüz pikseline çevirir (merkez 0, 1 birim = 1 piksel).
        private bool TryScreenToUi(Vector2 screen, out Vector2Int pixel)
        {
            pixel = default;
            if (display == null || !display.IsActive || !display.TryScreenToTarget(screen, out Vector2 target))
            {
                return false;
            }
            pixel = TargetToUi(target, display.Width, display.Height);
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

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.escapeKey.wasPressedThisFrame)
                {
                    TogglePause();
                }
                else if (IsPaused && keyboard.eKey.wasPressedThisFrame)
                {
                    EndGameFromMenu();
                }
            }

            // Düğmeler: üstüne gelince renkleri döner, sol tıkla basılır. Tıklama haritaya geçmez (IsPointerOverUi).
            Mouse mouse = Mouse.current;
            HudButton hovered = HudButton.None;
            if (mouse != null && TryScreenToUi(mouse.position.ReadValue(), out Vector2Int pointer))
            {
                hovered = ButtonAt(pointer);
            }
            if (hovered != _hovered)
            {
                _hovered = hovered;
                Refresh();
            }
            if (mouse != null && mouse.leftButton.wasPressedThisFrame && hovered != HudButton.None)
            {
                _clickFrame = Time.frameCount;
                Press(hovered);
            }

            // Önizleme: eldeki karo başka hücreye geçti ya da döndü (bellek ayırmadan karşılaştırılır).
            if (UpdateHover())
            {
                Refresh();
            }


            if (_toastUntil > 0f && Time.unscaledTime >= _toastUntil)
            {
                _toastUntil = 0f;
                Refresh();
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
        }

        private void OnDestroy()
        {
            ReleaseResources();
        }

        /// <summary>
        /// Görev etiketlerini yeniler: haritadaki her görev karosunun ekrandaki yerinin üstünde, eldeki görev el bir
        /// hücrenin üstündeyken orada. İmleç bir etiketin üstündeyse o görevin açık kenarları haritada vurgulanır.
        /// Her karede çağrılır; görev, ilerleme, kamera ya da üzerine gelinen etiket değişmedikçe mesh üretmez.
        /// </summary>
        public void UpdateQuestTags(bool hasPointer, Vector2Int pointer)
        {
            bool playing = _session != null && !_session.IsOver && !IsPaused && _session.Quests != null && controller != null
                && (display == null || display.IsActive); // piksel ekran kapalıysa arayüz pikseli bilinmez
            Camera viewCamera = playing ? ViewCamera() : null;
            int hovered = -1;
            if (hasPointer && QuestTags.TryHit(_tags, pointer, out int hit) && hit != QuestTags.HandTag)
            {
                hovered = hit;
            }

            // Önce metin üretmeden durum: görev, türü, ilerleme, hedef ve çapa (bellek ayırmadan karşılaştırılır).
            _tagSources.Clear();
            _tagStateNow.Clear();
            if (viewCamera != null)
            {
                MapView mapView = controller.MapView;
                BeginAnchors(viewCamera);
                IReadOnlyList<Quest> open = _session.Quests.OpenQuests;
                for (int i = 0; i < open.Count; i++)
                {
                    Quest quest = open[i];
                    if (!quest.IsOnMap)
                    {
                        continue;
                    }
                    Vector2Int anchor = AnchorOf(viewCamera, mapView, quest.Cell);
                    _tagStateNow.Add((quest.Id, (int)quest.Kind * 16 + (int)quest.Type, QuestBook.Progress(_session.Map, quest),
                        quest.Target, anchor.x, anchor.y));
                    _tagSources.Add((quest.Id, quest.Cell, anchor, null));
                }
                if (controller.HasHover && _session.HasHand && _session.Quests.TryGetHandQuest(out Quest hand))
                {
                    Vector2Int anchor = AnchorOf(viewCamera, mapView, controller.HoverCell);
                    _tagStateNow.Add((QuestTags.HandTag, (int)hand.Kind * 16 + (int)hand.Type, hand.Id, hand.Target, anchor.x, anchor.y));
                    _tagSources.Add((QuestTags.HandTag, controller.HoverCell, anchor, null));
                }
                EndAnchors(viewCamera);
            }

            // Vurgu yalnızca üzerine gelinen görev ya da harita (hamle, geri alma, görev sonucu) değişince yeniden kurulur;
            // kamera kayınca kurulmaz (dünya uzayında durur).
            int mapVersion = _session == null ? 0 : _session.Version; // gözden geçirme D5: tek sürüm sayacı
            if (hovered != _hoveredQuest || (hovered >= 0 && mapVersion != _highlightVersion))
            {
                _hoveredQuest = hovered;
                _highlightVersion = mapVersion;
                ShowQuestHighlight(hovered);
            }

            bool same = hovered == _tagHovered && _tagStateNow.Count == _tagState.Count && (_tagMesh != null || _tagStateNow.Count == 0);
            for (int i = 0; same && i < _tagStateNow.Count; i++)
            {
                same = _tagStateNow[i].Equals(_tagState[i]);
            }
            if (same)
            {
                return;
            }
            _tagHovered = hovered;
            _tagState.Clear();
            _tagState.AddRange(_tagStateNow);

            // Metinler yalnızca değişince üretilir.
            for (int i = 0; i < _tagSources.Count; i++)
            {
                (int questId, HexCoord cell, Vector2Int anchor, string _) = _tagSources[i];
                string text = questId == QuestTags.HandTag
                    ? (_session.Quests.TryGetHandQuest(out Quest hand) ? QuestTags.HandText(hand) : string.Empty)
                    : QuestTags.Text(_session, FindQuest(questId));
                _tagSources[i] = (questId, cell, anchor, text);
            }
            _tagAvoid.Clear();
            if (_hasNeedsRect)
            {
                _tagAvoid.Add(_needsRect);
            }
            QuestTags.Layout(_tagSources, _tags, _tagAvoid);

            ViewObjects.Destroy(_tagMesh);
            _tagMesh = null;
            if (_tags.Count == 0)
            {
                if (_tagObject != null)
                {
                    _tagObject.SetActive(false);
                }
                return;
            }
            var buffer = new MeshBuffer();
            foreach (QuestTag tag in _tags)
            {
                // 1 piksellik siyah dış çizgi: beyaz (üzerine gelinmiş) etiket açık karonun üstünde de seçilsin.
                RectInt rect = tag.Rect;
                PixelUi.AddRect(buffer, new RectInt(rect.x - 1, rect.y - 1, rect.width + 2, rect.height + 2), InkSurface.Ink);
                PixelUi.AddButton(buffer, rect, tag.Text, 1, tag.QuestId == _hoveredQuest ? ButtonState.Hover : ButtonState.Normal);
            }
            _tagMesh = buffer.ToMesh("Görev etiketleri");
            if (_tagObject == null)
            {
                _tagObject = new GameObject("Görev etiketleri") { layer = UiLayer };
                _tagObject.transform.SetParent(transform, false);
                _tagObject.transform.localPosition = new Vector3(0f, 0f, -1f); // panelin önünde
                _tagFilter = _tagObject.AddComponent<MeshFilter>();
                var meshRenderer = _tagObject.AddComponent<MeshRenderer>();
                meshRenderer.sharedMaterial = material;
                meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
                meshRenderer.receiveShadows = false;
            }
            _tagFilter.sharedMesh = _tagMesh;
            _tagObject.SetActive(true);
        }

        private Quest FindQuest(int id)
        {
            if (!TryFindQuest(id, out Quest quest))
            {
                throw new InvalidOperationException("Açık görev bulunamadı: " + id);
            }
            return quest;
        }

        private bool TryFindQuest(int id, out Quest found)
        {
            foreach (Quest quest in _session.Quests.OpenQuests)
            {
                if (quest.Id == id)
                {
                    found = quest;
                    return true;
                }
            }
            found = default;
            return false;
        }

        private void ShowQuestHighlight(int questId)
        {
            if (_questHighlight == null && controller != null)
            {
                _questHighlight = controller.QuestHighlight; // denetleyici kurar (EdgeGlowView gibi)
            }
            if (_questHighlight == null)
            {
                return;
            }
            // Görev bu arada tamamlanmış ya da düşmüş olabilir: vurgu kalkar.
            if (questId < 0 || _session == null || _session.Quests == null || !TryFindQuest(questId, out Quest quest))
            {
                _questHighlight.Hide();
                return;
            }
            _questHighlight.Show(_session.Map, quest);
        }

        // Çapalar, piksel ekranın çizimde kullandığı texel'e oturtulmuş kamera konumuyla hesaplanır; yoksa kayarken
        // etiket karoya göre bir piksel titrer (konsey, Parça 18).
        private void BeginAnchors(Camera viewCamera)
        {
            _anchorCameraPosition = viewCamera.transform.position;
            if (display != null && display.IsActive && viewCamera.orthographic)
            {
                viewCamera.transform.position = PixelMath.SnapToTexel(_anchorCameraPosition, viewCamera.transform.rotation,
                    PixelMath.TexelWorldSize(viewCamera.orthographicSize, display.Height));
            }
        }

        private void EndAnchors(Camera viewCamera)
        {
            viewCamera.transform.position = _anchorCameraPosition;
        }

        // Hücrenin (karonun üst yüzünün kuzey ucu) oyun kamerasındaki yeri, arayüz pikselinde (merkez 0). Oyun kamerası piksel ekranın
        // hedef dokusuna çizer; arayüz de aynı boyuttadır.
        private static Vector2Int AnchorOf(Camera viewCamera, MapView mapView, HexCoord cell)
        {
            // Karonun üst (kuzey) köşesinin biraz içi: etiket karonun üst kenarında durur, ortadaki sembolleri örtmez.
            Vector3 local = mapView.CellToLocalPosition(cell)
                + new Vector3(0f, mapView.Palette.Thickness * mapView.HexSize, 0.75f * mapView.HexSize);
            Vector3 screen = viewCamera.WorldToScreenPoint(mapView.transform.TransformPoint(local));
            return new Vector2Int(Mathf.RoundToInt(screen.x) - viewCamera.pixelWidth / 2,
                Mathf.RoundToInt(screen.y) - viewCamera.pixelHeight / 2);
        }


        /// <summary>Arayüz nesnelerini ve mesh'i bırakır.</summary>
        public void ReleaseResources()
        {
            ViewObjects.Destroy(_tagObject);
            ViewObjects.Destroy(_tagMesh);
            _tagObject = null;
            _tagFilter = null;
            _tagMesh = null;
            _tags.Clear();
            _tagState.Clear();
            _tagHovered = -1;
            if (_questHighlight != null)
            {
                _questHighlight.Hide();
            }
            _hoveredQuest = -1;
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
            if ((report.TilesGained > 0 || report.QuestTilesGained > 0) && !report.EndedGame)
            {
                _toastGained = report.TilesGained;
                _toastQuests = report.QuestTilesGained;
                _toastUntil = Time.unscaledTime + ToastSeconds;
            }
            Refresh();
        }

        private void OnSent(SendReport report)
        {
            Refresh();
        }

        private void OnUndo(UndoReport report)
        {
            _toastUntil = 0f; // geri alınan kusursuzun bildirimi kalmasın
            Refresh();
        }

        private void OnGameEnded(int score)
        {
            IsPaused = false;
            SetInput();
            Refresh();
        }

        // Arayüz yalnızca duraklatmayı bildirir; oyun sonunda girdiyi denetleyici kendisi kapatır.
        private void SetInput()
        {
            if (controller != null)
            {
                controller.InputEnabled = !IsPaused;
            }
        }

        /// <summary>Gösterilecek satırları seçer ve mesh'i yeniden üretir.</summary>
        private void Refresh()
        {
            bool toast = _toastUntil > 0f;
            bool hasHighScore = controller != null && controller.HasHighScoreResult;
            List<string> lines = Lines(_session, IsPaused, toast ? _toastGained : 0, toast ? _toastQuests : 0, hasHighScore,
                hasHighScore ? controller.LastHighScore : default);
            bool playing = _session != null && !_session.IsOver && !IsPaused;
            List<(string text, bool bottleneck)> panel = playing
                ? HudText.NeedsPanel(_session, _hasPreview && _hoverActive ? _previewNeeds : null)
                : new List<(string, bool)>();
            string hint = playing ? HudText.Hint(_session) : string.Empty;
            var textBuilder = new System.Text.StringBuilder(string.Join("\n", lines)).Append("\n?").Append(hint);
            foreach ((string row, bool bottleneck) in panel)
            {
                textBuilder.Append('\n').Append(bottleneck ? "!" : "").Append(row); // "!": darboğaz (yalnızca anahtar ve test için)
            }
            string text = textBuilder.ToString();
            string upcomingKey = playing ? UpcomingKey(_session) : string.Empty;
            List<HudButtonSlot> buttons = Buttons(_session, IsPaused, _confirmNewGame);
            string buttonsKey = ButtonsKey(buttons, _hovered);
            if (text == _shownText && upcomingKey == _shownUpcomingKey && buttonsKey == _shownButtonsKey)
            {
                return;
            }
            _shownText = text;
            _shownUpcomingKey = upcomingKey;
            _shownButtonsKey = buttonsKey;
            _slots.Clear();
            _hasDeckRect = false;
            _hasGapRect = false;
            _hasNeedsRect = false;

            ViewObjects.Destroy(_panelMesh);
            _panelMesh = null;

            var buffer = new MeshBuffer();
            int height = display != null ? display.Height : PixelDisplay.DefaultHeight;
            int width = display != null ? display.Width : PixelDisplay.DefaultWidth;
            HideUpcoming();
            if (playing)
            {
                // Oyun sürerken: sol altta düğmeler (Menü, Geri al), sağ altta deste kutusu; kusursuzda üstte bildirim.
                int x = -width / 2 + CornerMargin;
                foreach (HudButtonSlot button in buttons)
                {
                    if (button.Id == HudButton.SendToBottom)
                    {
                        continue; // destenin yanında, aşağıda
                    }
                    var rect = new RectInt(x, -height / 2 + CornerMargin, PixelUi.ButtonWidth(button.Label, 1),
                        PixelUi.ButtonHeight(1));
                    PixelUi.AddButton(buffer, rect, button.Label, 1, StateOf(button, _hovered));
                    _slots.Add(button.WithRect(rect));
                    x += rect.width + ButtonGap;
                }
                AddDeckPanel(buffer, width, height);
                AddNeedsPanel(buffer, panel, width, height);
                // Alta gönder: deste kutusunun hemen üstünde, sağ kenarına hizalı (GDD: destenin yanında).
                foreach (HudButtonSlot button in buttons)
                {
                    if (button.Id != HudButton.SendToBottom)
                    {
                        continue;
                    }
                    int buttonWidth = PixelUi.ButtonWidth(button.Label, 1);
                    var rect = new RectInt(_deckRect.xMax - buttonWidth, _deckRect.yMax + ButtonGap, buttonWidth,
                        PixelUi.ButtonHeight(1));
                    PixelUi.AddButton(buffer, rect, button.Label, 1, StateOf(button, _hovered));
                    _slots.Add(button.WithRect(rect));
                    // Düğmeyle kutu arasındaki boşluk da arayüzdür: oradaki tıklama haritaya geçmez.
                    _gapRect = new RectInt(rect.x, _deckRect.yMax, rect.width, ButtonGap);
                    _hasGapRect = true;
                }
                if (hint.Length > 0)
                {
                    // Alt ortada, siyah şerit üstünde: düğmelerle deste kutusunun arasında.
                    int hintWidth = PixelFont.Measure(hint);
                    PixelUi.AddRect(buffer, new RectInt(-hintWidth / 2 - 4, -height / 2 + CornerMargin, hintWidth + 8,
                        PixelFont.LineHeight + 6), InkSurface.Ink);
                    PixelUi.AddCenteredText(buffer, hint, 0, -height / 2 + CornerMargin + 3 + PixelFont.Below, 1, InkSurface.Paper);
                }
                if (toast && (_toastGained > 0 || _toastQuests > 0))
                {
                    PixelUi.AddToast(buffer, lines[lines.Count - 1], height / 2 - 8, 2); // bildirim her zaman son satır
                }
            }
            else if (lines.Count > 0)
            {
                AddMenu(buffer, lines, buttons, _hovered, _slots, _session != null && _session.IsOver ? 2 : 1);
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
            var buttons = new List<HudButtonSlot>();
            if (session == null)
            {
                return buttons;
            }
            if (session.IsOver)
            {
                buttons.Add(new HudButtonSlot(HudButton.NewGame, confirmNewGame ? NewGameConfirmLabel : "Yeni oyun", true, default));
            }
            else if (paused)
            {
                buttons.Add(new HudButtonSlot(HudButton.Resume, "Devam et", true, default));
                buttons.Add(new HudButtonSlot(HudButton.EndGame, "Oyunu bitir", true, default));
                buttons.Add(new HudButtonSlot(HudButton.NewGame, confirmNewGame ? NewGameConfirmLabel : "Yeni oyun", true, default));
            }
            else
            {
                buttons.Add(new HudButtonSlot(HudButton.Menu, "Menü", true, default));
                buttons.Add(new HudButtonSlot(HudButton.Undo, "Geri al", session.CanUndo, default));
                if (session.HasFiniteDeck)
                {
                    buttons.Add(new HudButtonSlot(HudButton.SendToBottom, SendLabel(session), session.CanSendToBottom, default));
                }
            }
            return buttons;
        }

        /// <summary>Menüde "Yeni oyun"un onay etiketi.</summary>
        public const string NewGameConfirmLabel = "Emin misin? Tekrar bas";

        /// <summary>
        /// Alta gönder düğmesinin etiketi: haklar varken kalan hak ("Alta gönder 5"), bitince bedel
        /// ("Alta gönder -1 karo").
        /// </summary>
        public static string SendLabel(PlacementSession session)
        {
            return session.SendCost > 0
                ? "Alta gönder (-" + session.SendCost + " karo)"
                : "Alta gönder (" + session.FreeSendsLeft + " hak)";
        }

        private static ButtonState StateOf(HudButtonSlot button, HudButton hovered)
        {
            if (!button.Enabled)
            {
                return ButtonState.Disabled;
            }
            return button.Id == hovered ? ButtonState.Hover : ButtonState.Normal;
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
            HudButton hovered, List<HudButtonSlot> slots, int secondLineScale = 1)
        {
            const int padding = 10;
            const int lineGap = 6;
            const int buttonsGap = 10;
            const int titleScale = 3;
            int buttonWidth = 0;
            foreach (HudButtonSlot button in buttons)
            {
                buttonWidth = Mathf.Max(buttonWidth, PixelUi.ButtonWidth(button.Label, 1) + 16);
            }
            int buttonHeight = PixelUi.ButtonHeight(1);
            int width = buttonWidth;
            int height = 0;
            for (int i = 0; i < lines.Count; i++)
            {
                int scale = i == 0 ? titleScale : i == 1 ? secondLineScale : 1;
                width = Mathf.Max(width, PixelFont.Measure(lines[i]) * scale);
                height += PixelFont.LineHeight * scale + (i > 0 ? lineGap : 0);
            }
            if (buttons.Count > 0)
            {
                height += buttonsGap + buttons.Count * buttonHeight + (buttons.Count - 1) * ButtonGap;
            }
            var panel = new RectInt(-(width / 2) - padding, -(height / 2) - padding, width + 2 * padding, height + 2 * padding);
            PixelUi.AddPanel(buffer, panel, 2, InkSurface.Ink, InkSurface.Paper);

            int top = panel.yMax - padding;
            for (int i = 0; i < lines.Count; i++)
            {
                int scale = i == 0 ? titleScale : i == 1 ? secondLineScale : 1;
                top -= PixelFont.LineHeight * scale + (i > 0 ? lineGap : 0);
                PixelUi.AddCenteredText(buffer, lines[i], 0, top + PixelFont.Below * scale, scale, InkSurface.Paper);
            }
            top -= buttonsGap;
            foreach (HudButtonSlot button in buttons)
            {
                top -= buttonHeight;
                var rect = new RectInt(-(buttonWidth / 2), top, buttonWidth, buttonHeight);
                PixelUi.AddButton(buffer, rect, button.Label, 1, StateOf(button, hovered));
                slots?.Add(button.WithRect(rect));
                top -= ButtonGap;
            }
            return panel;
        }

        /// <summary>Deste kutusundaki sayaç: oyuncunun koyabileceği karo (eldeki dahil); sınırsız destede boş.</summary>
        public static string CounterText(PlacementSession session)
        {
            int left = session.TilesLeft;
            return left == TileSources.Unlimited ? string.Empty : left.ToString();
        }

        // Sıradaki karolar değişince arayüz yeniden çizilsin diye tutulan anahtar (görünen metinden ayrı).
        private static string UpcomingKey(PlacementSession session)
        {
            var key = new System.Text.StringBuilder();
            for (int i = 0; i < UpcomingCount; i++)
            {
                key.Append(session.TryPeekNext(i, out Core.Tiles.Tile tile) ? tile.PackedKey : -1).Append(',');
            }
            return key.ToString();
        }

        /// <summary>Deste kutusu: kalan karo sayacı (KALAN) ve sıradaki iki karonun yukarıdan görünüşü.</summary>
        private void AddDeckPanel(MeshBuffer buffer, int width, int height)
        {
            var rect = new RectInt(width / 2 - DeckPanelMargin - DeckPanelWidth, -height / 2 + DeckPanelMargin,
                DeckPanelWidth, DeckPanelHeight);
            _deckRect = rect;
            _hasDeckRect = true;
            PixelUi.AddPanel(buffer, rect, 2, InkSurface.Ink, InkSurface.Paper);
            string counter = CounterText(_session);
            int counterX = rect.x + 30;
            if (counter.Length > 0)
            {
                PixelUi.AddCenteredText(buffer, counter, counterX, rect.y + 34, 3, InkSurface.Paper);
                PixelUi.AddCenteredText(buffer, "Kalan", counterX, rect.y + 16, 1, InkSurface.Paper);
            }

            MapView mapView = controller != null ? controller.MapView : null;
            if (mapView == null)
            {
                return;
            }
            int centerY = rect.y + rect.height / 2;
            for (int i = 0; i < UpcomingCount; i++)
            {
                if (!_session.TryPeekNext(i, out Core.Tiles.Tile tile))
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
            return viewCamera != null ? Quaternion.Inverse(viewCamera.transform.rotation) : Quaternion.Euler(-90f, 0f, 0f);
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
            var lines = new List<string>();
            if (session == null)
            {
                return lines;
            }
            if (session.IsOver)
            {
                lines.Add("Oyun bitti");
                lines.Add("Skor " + session.Score); // büyük yazılır (AddMenu ikinci satır ölçeği)
                lines.Add(NeedLine(session));
                lines.Add(HudText.BottleneckLine(session));
                lines.Add("Konan karo " + session.PlacedCount + (session.Quests != null ? "   Görev " + session.Quests.CompletedCount : ""));
                lines.Add(HudText.EarnedLine(session));
                if (hasHighScore)
                {
                    lines.Add(!highScore.Previous.HasScore ? "İlk skor kaydedildi"
                        : highScore.IsNewBest ? "Yeni rekor!" : "En yüksek skor " + highScore.Best.Score);
                }
                return lines;
            }
            if (paused)
            {
                lines.Add("Duraklatıldı");
                lines.Add("Skor " + session.Score + "   Kalan karo " + session.TilesLeft);
                lines.Add(NeedLine(session));
                return lines;
            }
            string counter = CounterText(session);
            if (counter.Length > 0)
            {
                lines.Add("Kalan " + counter);
            }
            if (toastGained > 0 || toastQuests > 0)
            {
                // Bildirim her zaman son satır.
                string perfect = toastGained > 0 ? "Kusursuz +" + toastGained + " karo" : "";
                string quest = toastQuests > 0 ? "Görev +" + toastQuests + " karo" : "";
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
                return changed;
            }
            HexCoord cell = controller.HoverCell;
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
            return true;
        }

        // Sol üst köşede siyah kutu; darboğaz satırları ters renkte (beyaz şerit, siyah yazı).
        private void AddNeedsPanel(MeshBuffer buffer, List<(string text, bool bottleneck)> rows, int width, int height)
        {
            if (rows.Count == 0)
            {
                return;
            }
            const int padding = 5;
            const int rowGap = 3;
            int rowHeight = PixelFont.LineHeight;
            int textWidth = HudText.MinPanelTextWidth;
            foreach ((string text, bool _) in rows)
            {
                textWidth = Mathf.Max(textWidth, PixelFont.Measure(text));
            }
            int panelHeight = rows.Count * rowHeight + (rows.Count - 1) * rowGap + 2 * padding;
            var rect = new RectInt(-width / 2 + CornerMargin, height / 2 - CornerMargin - panelHeight, textWidth + 2 * padding,
                panelHeight);
            PixelUi.AddPanel(buffer, rect, 2, InkSurface.Ink, InkSurface.Paper);
            _needsRect = rect;
            _hasNeedsRect = true;
            int top = rect.yMax - padding;
            foreach ((string text, bool bottleneck) in rows)
            {
                top -= rowHeight;
                if (bottleneck)
                {
                    PixelUi.AddRect(buffer, new RectInt(rect.x + 2, top - 1, rect.width - 4, rowHeight + 2), InkSurface.Paper);
                }
                PixelUi.AddText(buffer, text, new Vector2Int(rect.x + padding, top + PixelFont.Below),
                    1, bottleneck ? InkSurface.Ink : InkSurface.Paper);
                top -= rowGap;
            }
        }

        private static string NeedLine(PlacementSession session)
        {
            int[] values = session.NeedValues();
            return "Daire " + values[0] + "  Üçgen " + values[1] + "  Kare " + values[2] + "  Artı " + values[3];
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
            meshRenderer.sharedMaterial = material;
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
            ApplyPixelProjection(_uiCamera, display.Width, display.Height);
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
