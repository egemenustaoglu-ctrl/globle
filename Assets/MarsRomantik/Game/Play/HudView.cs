using System.Collections.Generic;
using MarsRomantik.Core.Play;
using MarsRomantik.Game.View;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MarsRomantik.Game.Play
{
    /// <summary>
    /// 1-bit arayüz (Backlog M1-3, M1-4, M1-5): sağ altta kalan karo sayacı ve sıradaki iki karo, kusursuz
    /// yerleştirmede kısa bir bildirim, Esc ile duraklatma menüsü (oyunu bitir), oyun sonu ekranı (skor; R ile yeni oyun).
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
        public const int PreviewCount = 2;

        // Sağ alttaki deste kutusu (piksel): sayaç solda, sıradaki iki karo sağda; ilki büyük.
        private const int DeckPanelWidth = 196;
        private const int DeckPanelHeight = 80;
        private const int DeckPanelMargin = 6;
        private static readonly int[] PreviewRadius = { 34, 27 };
        private static readonly int[] PreviewOffsetX = { 94, 161 };
        // Önizlemenin derinliği (panel z = 0'da): eğik karonun tamamı panelin önünde kalır.
        private const float PreviewDepth = -50f;
        private const float UiCameraDistance = 100f;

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
        private bool _warnedNoDisplay;
        private string _shownText;
        private string _shownPreviewKey;
        private readonly GameObject[] _previewObjects = new GameObject[PreviewCount];
        private readonly MeshFilter[] _previewFilters = new MeshFilter[PreviewCount];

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
            }
            _session = session;
            if (_session != null)
            {
                _session.MoveCompleted += OnMove;
                _session.MoveUndone += OnUndo;
                _session.GameEnded += OnGameEnded;
            }
            IsPaused = false;
            _toastUntil = 0f;
            // Yeni oturumda harita mesh'leri yeniden üretilir; önizleme eski mesh'le kalmasın diye her şey yeniden çizilir.
            _shownText = null;
            _shownPreviewKey = null;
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
            SetInput();
            Refresh();
        }

        /// <summary>Duraklatma menüsünden oyunu bitirir (E). O andaki skor kaydedilir (GDD 3).</summary>
        public void EndGameFromMenu()
        {
            if (_session == null || !IsPaused)
            {
                return;
            }
            IsPaused = false;
            _session.EndGame();
            SetInput();
            Refresh();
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

            if (_toastUntil > 0f && Time.unscaledTime >= _toastUntil)
            {
                _toastUntil = 0f;
                Refresh();
            }
        }

        private void LateUpdate()
        {
            EnsureCamera();
        }

        private void OnDestroy()
        {
            ReleaseResources();
        }

        /// <summary>Arayüz nesnelerini ve mesh'i bırakır.</summary>
        public void ReleaseResources()
        {
            ViewObjects.Destroy(_panelObject);
            ViewObjects.Destroy(_panelMesh);
            for (int i = 0; i < PreviewCount; i++)
            {
                ViewObjects.Destroy(_previewObjects[i]);
                _previewObjects[i] = null;
                _previewFilters[i] = null;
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
            if (report.TilesGained > 0 && !report.EndedGame)
            {
                _toastGained = report.TilesGained;
                _toastUntil = Time.unscaledTime + ToastSeconds;
            }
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
            List<string> lines = Lines(_session, IsPaused, _toastUntil > 0f ? _toastGained : 0);
            bool playing = _session != null && !_session.IsOver && !IsPaused;
            string text = string.Join("\n", lines);
            string previewKey = playing ? PreviewKey(_session) : string.Empty;
            if (text == _shownText && previewKey == _shownPreviewKey)
            {
                return;
            }
            _shownText = text;
            _shownPreviewKey = previewKey;

            ViewObjects.Destroy(_panelMesh);
            _panelMesh = null;

            var buffer = new MeshBuffer();
            int height = display != null ? display.Height : PixelDisplay.DefaultHeight;
            int width = display != null ? display.Width : PixelDisplay.DefaultWidth;
            HidePreviews();
            if (playing)
            {
                // Oyun sürerken: sol altta ipucu, sağ altta deste kutusu; kusursuzda üstte kısa bildirim.
                PixelUi.AddText(buffer, HintLine, new Vector2Int(-width / 2 + 6, -height / 2 + 6), 1, InkSurface.Paper);
                AddDeckPanel(buffer, width, height);
                if (_toastUntil > 0f && _toastGained > 0)
                {
                    PixelUi.AddToast(buffer, lines[lines.Count - 1], height / 2 - 8, 2); // bildirim her zaman son satır
                }
            }
            else if (lines.Count > 0)
            {
                PixelUi.AddMessagePanel(buffer, lines, 3, 1);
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

        /// <summary>Oyun sürerken köşedeki kalıcı ipucu.</summary>
        public const string HintLine = "Esc menü   Z geri al";

        /// <summary>Deste kutusundaki sayaç: oyuncunun koyabileceği karo (eldeki dahil); sınırsız destede boş.</summary>
        public static string CounterText(PlacementSession session)
        {
            int left = session.TilesLeft;
            return left == TileSources.Unlimited ? string.Empty : left.ToString();
        }

        // Sıradaki karolar değişince arayüz yeniden çizilsin diye tutulan anahtar (görünen metinden ayrı).
        private static string PreviewKey(PlacementSession session)
        {
            var key = new System.Text.StringBuilder();
            for (int i = 0; i < PreviewCount; i++)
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
            for (int i = 0; i < PreviewCount; i++)
            {
                if (!_session.TryPeekNext(i, out Core.Tiles.Tile tile))
                {
                    continue;
                }
                ShowPreview(i, mapView.GetTileMesh(tile, false),
                    new Vector3(rect.x + PreviewOffsetX[i], centerY, PreviewDepth), PreviewRadius[i]);
            }
        }

        /// <summary>
        /// Önizleme karosunun arayüz kamerasına göre dönüşü: haritadaki bir karonun oyun kamerasına göre dönüşünün aynısı
        /// (kameranın dönüşünün tersi). Böylece önizleme sahadaki karolarla aynı eğimle görünür: üst yüz aynı oranda kısalır,
        /// güney yan yüzü görünür. Kamera yoksa tam tepeden (X'te −90°) bakılır.
        /// </summary>
        public static Quaternion PreviewRotation(Camera viewCamera)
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

        // Karo mesh'i (XZ düzlemi, +Y yukarı) oyun kamerasının açısıyla döndürülür (PreviewRotation); kuzey ekranın yukarısıdır.
        private void ShowPreview(int index, Mesh mesh, Vector3 position, float radius)
        {
            if (_previewObjects[index] == null)
            {
                var previewObject = new GameObject("Sıradaki karo " + (index + 1)) { layer = UiLayer };
                previewObject.transform.SetParent(transform, false);
                _previewFilters[index] = previewObject.AddComponent<MeshFilter>();
                var meshRenderer = previewObject.AddComponent<MeshRenderer>();
                meshRenderer.sharedMaterial = material;
                meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
                meshRenderer.receiveShadows = false;
                _previewObjects[index] = previewObject;
            }
            _previewFilters[index].sharedMesh = mesh;
            Transform previewTransform = _previewObjects[index].transform;
            previewTransform.localPosition = position;
            previewTransform.localRotation = PreviewRotation(ViewCamera());
            // Her eksende aynı ölçek: kalınlık sahadaki oranında görünür. Eğik karo derinlikte ±radius kadar yer kaplar;
            // PreviewDepth ve kamera uzaklığı bunu panelin önünde ve kameranın görüş aralığında tutar.
            previewTransform.localScale = new Vector3(radius, radius, radius);
            _previewObjects[index].SetActive(true);
        }

        private void HidePreviews()
        {
            foreach (GameObject previewObject in _previewObjects)
            {
                if (previewObject != null)
                {
                    previewObject.SetActive(false);
                }
            }
        }

        /// <summary>Sıradaki karo önizlemesi görünüyor mu (testler için).</summary>
        public bool IsPreviewShowing(int index)
        {
            return _previewObjects[index] != null && _previewObjects[index].activeSelf;
        }

        /// <summary>
        /// Arayüzün satırları. Oyun sürerken: ilk satır ipucu, sonra kalan karo (sınırlı destede), varsa en sonda kusursuz
        /// bildirimi. Duraklatma ve oyun
        /// sonunda: ilk satır başlık. Dört ihtiyacın değeri de gösterilir; skorun neden düşük olduğu görünsün (GDD 8).
        /// </summary>
        public static List<string> Lines(PlacementSession session, bool paused, int toastGained)
        {
            var lines = new List<string>();
            if (session == null)
            {
                return lines;
            }
            if (session.IsOver)
            {
                lines.Add("Oyun bitti");
                lines.Add("Skor " + session.Score);
                lines.Add(NeedLine(session));
                lines.Add("Konan karo " + session.PlacedCount + "   Kusursuz " + session.PerfectCount);
                lines.Add("R  yeni oyun");
                return lines;
            }
            if (paused)
            {
                lines.Add("Duraklatıldı");
                lines.Add("Skor " + session.Score + "   Kalan karo " + session.TilesLeft);
                lines.Add(NeedLine(session));
                lines.Add("E  oyunu bitir");
                lines.Add("R  yeni oyun");
                lines.Add("Esc  devam et");
                return lines;
            }
            lines.Add(HintLine);
            string counter = CounterText(session);
            if (counter.Length > 0)
            {
                lines.Add("Kalan " + counter);
            }
            if (toastGained > 0)
            {
                lines.Add("Kusursuz +" + toastGained);
            }
            return lines;
        }

        private static string NeedLine(PlacementSession session)
        {
            int[] values = ScoreRules.NeedValues(session.Map);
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
