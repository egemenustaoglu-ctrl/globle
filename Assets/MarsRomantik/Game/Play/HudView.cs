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
    /// 1-bit arayüz (Backlog M1-3, M1-4): kusursuz yerleştirmede kısa bir bildirim, Esc ile duraklatma menüsü
    /// (oyunu bitir), oyun sonu ekranı (skor; R ile yeni oyun). Kalan karo sayacı ve sıradaki karolar Parça 10'da gelir.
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
                _session.GameEnded -= OnGameEnded;
            }
            _session = session;
            if (_session != null)
            {
                _session.MoveCompleted += OnMove;
                _session.GameEnded += OnGameEnded;
            }
            IsPaused = false;
            _toastUntil = 0f;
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
            string text = string.Join("\n", lines);
            if (text == _shownText)
            {
                return;
            }
            _shownText = text;

            ViewObjects.Destroy(_panelMesh);
            _panelMesh = null;

            var buffer = new MeshBuffer();
            int height = display != null ? display.Height : PixelDisplay.DefaultHeight;
            int width = display != null ? display.Width : PixelDisplay.DefaultWidth;
            if (_session != null && !_session.IsOver && !IsPaused)
            {
                // Oyun sürerken: köşede kalıcı ipucu; kusursuzda üstte kısa bildirim.
                PixelUi.AddText(buffer, HintLine, new Vector2Int(-width / 2 + 6, -height / 2 + 6), 1, InkSurface.Paper);
                if (lines.Count > 1)
                {
                    PixelUi.AddToast(buffer, lines[1], height / 2 - 8, 2);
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
        public const string HintLine = "Esc menü";

        /// <summary>
        /// Arayüzün satırları. Oyun sürerken: ilk satır ipucu, varsa ikinci satır kusursuz bildirimi. Duraklatma ve oyun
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
                cameraObject.transform.localPosition = new Vector3(0f, 0f, -10f);
                _uiCamera = cameraObject.AddComponent<Camera>();
                _uiCamera.orthographic = true;
                _uiCamera.cullingMask = 1 << UiLayer;
                _uiCamera.nearClipPlane = 0.1f;
                _uiCamera.farClipPlane = 20f;
                _uiCamera.allowHDR = false;
                _uiCamera.allowMSAA = false;
                _uiCamera.GetUniversalAdditionalCameraData().renderType = CameraRenderType.Overlay;
                display.SourceCamera.GetUniversalAdditionalCameraData().cameraStack.Add(_uiCamera);
            }
            _uiCamera.orthographicSize = display.Height * 0.5f;
        }
    }
}
