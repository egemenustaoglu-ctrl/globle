using System;
using System.Collections.Generic;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Play;
using MarsRomantik.Game.View;
using UnityEngine;
using UnityEngine.Rendering;

namespace MarsRomantik.Game.Play
{
    /// <summary>
    /// Haritadaki görev etiketleri ve üzerine gelince açık kenar vurgusu (Backlog M3-4). HudView'dan ayrıldı (gözden
    /// geçirme D2): HudView her karede <see cref="Update"/> çağırır; etiketlerin mesh'i, yerleşimi ve vurgu burada.
    /// </summary>
    internal sealed class QuestTagLayer
    {
        private readonly Transform _parent;
        private readonly Material _material;
        private readonly int _layer;
        private PlacementSession _session;
        private PlacementController _controller;
        private PixelDisplay _display;

        // Görev etiketleri (Backlog M3-4): ayrı bir mesh; kamera kayınca ya da görevler değişince yeniden üretilir.
        private GameObject _tagObject;
        private MeshFilter _tagFilter;
        private Mesh _tagMesh;
        private readonly List<QuestTag> _tags = new List<QuestTag>();
        private readonly List<(int questId, CellCoord cell, Vector2Int anchor, string text)> _tagSources =
            new List<(int, CellCoord, Vector2Int, string)>();
        private int _hoveredQuest = -1;
        private int _tagHovered = -1;
        private readonly List<RectInt> _tagAvoid = new List<RectInt>();
        private int _highlightVersion;
        private QuestHighlightView _questHighlight;
        private readonly List<(int, int, int, int, int, int)> _tagState = new List<(int, int, int, int, int, int)>();
        private readonly List<(int, int, int, int, int, int)> _tagStateNow = new List<(int, int, int, int, int, int)>();
        private Vector3 _anchorCameraPosition;


        public QuestTagLayer(Transform parent, Material material, int layer)
        {
            _parent = parent;
            _material = material;
            _layer = layer;
        }

        /// <summary>Gösterilen etiketler (arayüz pikselinde).</summary>
        public IReadOnlyList<QuestTag> Tags => _tags;

        /// <summary>Üzerine gelinen etiketin görevi; yoksa −1.</summary>
        public int HoveredQuest => _hoveredQuest;

        /// <summary>
        /// Görev etiketlerini yeniler: haritadaki her görev karosunun ekrandaki yerinin üstünde, eldeki görev el bir
        /// hücrenin üstündeyken orada. İmleç bir etiketin üstündeyse o görevin açık kenarları haritada vurgulanır.
        /// Her karede çağrılır; görev, ilerleme, kamera ya da üzerine gelinen etiket değişmedikçe mesh üretmez.
        /// </summary>
        public void Update(PlacementSession session, PlacementController controller, PixelDisplay display, Camera viewCamera,
            bool hasPointer, Vector2Int pointer, RectInt? avoid, RectInt? avoid2 = null, bool finisher = false)
        {
            _session = session;
            _display = display; // ToUi bunu kullanır: QUEST FINISHER yazısından önce kurulsun
            UpdateFinisher(finisher && viewCamera != null && controller != null && controller.HasHover, viewCamera);
            _controller = controller;
            if (session == null || session.Quests == null || controller == null)
            {
                viewCamera = null; // görev yok ya da oyun sürmüyor: etiket ve vurgu kalkar
            }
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
                MapView mapView = _controller.MapView;
                BeginAnchors(viewCamera);
                IReadOnlyList<Quest> open = _session.Quests.OpenQuests;
                for (int i = 0; i < open.Count; i++)
                {
                    Quest quest = open[i];
                    if (!quest.IsOnMap || !FacesCamera(viewCamera, mapView, quest.Cell))
                    {
                        continue; // gezegenin arka yüzündeki görevin etiketi gösterilmez
                    }
                    Vector2Int anchor = AnchorOf(viewCamera, mapView, quest.Cell);
                    _tagStateNow.Add((quest.Id, (int)quest.Kind * 16 + (int)quest.Type, _session.Quests.ProgressNow(_session.Map, quest),
                        quest.Target, anchor.x, anchor.y));
                    _tagSources.Add((quest.Id, quest.Cell, anchor, null));
                }
                if (_controller.HasHover && _session.HasHand && _session.Quests.TryGetHandQuest(out Quest hand))
                {
                    Vector2Int anchor = AnchorOf(viewCamera, mapView, _controller.HoverCell);
                    _tagStateNow.Add((QuestTags.HandTag, (int)hand.Kind * 16 + (int)hand.Type, hand.Id, hand.Target, anchor.x, anchor.y));
                    _tagSources.Add((QuestTags.HandTag, _controller.HoverCell, anchor, null));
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
                (int questId, CellCoord cell, Vector2Int anchor, string _) = _tagSources[i];
                string text = questId == QuestTags.HandTag
                    ? (_session.Quests.TryGetHandQuest(out Quest hand) ? QuestTags.HandText(hand) : string.Empty)
                    : QuestTags.Text(_session, FindQuest(questId));
                _tagSources[i] = (questId, cell, anchor, text);
            }
            _tagAvoid.Clear();
            if (avoid.HasValue)
            {
                _tagAvoid.Add(avoid.Value);
            }
            if (avoid2.HasValue)
            {
                _tagAvoid.Add(avoid2.Value);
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
                _tagObject = new GameObject("Görev etiketleri") { layer = _layer };
                _tagObject.transform.SetParent(_parent, false);
                _tagObject.transform.localPosition = new Vector3(0f, 0f, -1f); // panelin önünde
                _tagFilter = _tagObject.AddComponent<MeshFilter>();
                var meshRenderer = _tagObject.AddComponent<MeshRenderer>();
                meshRenderer.sharedMaterial = _material;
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
            if (_questHighlight == null && _controller != null)
            {
                _questHighlight = _controller.QuestHighlight; // denetleyici kurar (EdgeGlowView gibi)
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
            if (_display != null && _display.IsActive && viewCamera.orthographic)
            {
                viewCamera.transform.position = PixelMath.SnapToTexel(_anchorCameraPosition, viewCamera.transform.rotation,
                    PixelMath.TexelWorldSize(viewCamera.orthographicSize, _display.RenderHeight));
            }
        }

        private void EndAnchors(Camera viewCamera)
        {
            viewCamera.transform.position = _anchorCameraPosition;
        }

        /// <summary>Hücre gezegenin kameraya bakan yüzünde mi (ufka çok yakın hücreler de sayılmaz).</summary>
        public static bool FacesCamera(Camera viewCamera, MapView mapView, CellCoord cell)
        {
            Vector3 normal = mapView.transform.TransformDirection(mapView.CellNormal(cell));
            return Vector3.Dot(normal, -viewCamera.transform.forward) > 0.2f;
        }

        // Ekranda "yukarı" yönün harita nesnesindeki karşılığı (gezegende kuzey yok; etiket karonun ekranda üstünde durur).
        private static Vector3 ScreenUp(Camera viewCamera, MapView mapView)
        {
            return mapView.transform.InverseTransformDirection(viewCamera.transform.up);
        }

        // Hücrenin (karonun üst yüzünün ekranda üst ucu) oyun kamerasındaki yeri, arayüz biriminde (merkez 0). Kameranın
        // hedefi yerel çözünürlükte olabilir (Bauhaus, 2026-11-20); arayüz mantıksal 640×360 birimdir: görüş alanı oranıyla çevrilir.
        private Vector2Int AnchorOf(Camera viewCamera, MapView mapView, CellCoord cell)
        {
            // Karonun ekranda üst ucunun biraz içi: etiket karonun üst kenarında durur, ortadaki sembolleri örtmez.
            Vector3 local = mapView.CellPoint(cell, mapView.Palette.Thickness * mapView.HexSize)
                + ScreenUp(viewCamera, mapView) * (0.75f * mapView.HexSize);
            return ToUi(viewCamera, mapView.transform.TransformPoint(local));
        }

        // Dünya noktası → arayüz birimi (merkez 0).
        private Vector2Int ToUi(Camera viewCamera, Vector3 world)
        {
            Vector3 viewport = viewCamera.WorldToViewportPoint(world);
            bool logical = _display != null && _display.IsActive;
            int uiWidth = logical ? _display.Width : viewCamera.pixelWidth;
            int uiHeight = logical ? _display.Height : viewCamera.pixelHeight;
            return new Vector2Int(Mathf.RoundToInt((viewport.x - 0.5f) * uiWidth), Mathf.RoundToInt((viewport.y - 0.5f) * uiHeight));
        }



        /// <summary>QUEST FINISHER etiketinin yazısı.</summary>
        public const string FinisherText = "QUEST FINISHER!";

        /// <summary>QUEST FINISHER etiketi gösteriliyor mu (testler için).</summary>
        public bool ShowsFinisher => _finisherObject != null && _finisherObject.activeSelf;

        private GameObject _finisherObject;
        private MeshFilter _finisherFilter;
        private Mesh _finisherMesh;
        private Vector2Int _finisherShown = new Vector2Int(int.MinValue, 0);

        // QUEST FINISHER (Ege, 2026-11-18): eldeki karo bu hücreye bu dönüşle konursa görev tamamlanacaksa, karonun altında
        // büyük, ters renkli, hafifçe zıplayan bir etiket. Animasyonlar kapalıysa durur.
        private void UpdateFinisher(bool show, Camera viewCamera)
        {
            if (!show)
            {
                if (_finisherObject != null)
                {
                    _finisherObject.SetActive(false);
                }
                _finisherShown = new Vector2Int(int.MinValue, 0);
                return;
            }
            MapView mapView = _controller.MapView;
            BeginAnchors(viewCamera);
            Vector3 local = mapView.CellPoint(_controller.HoverCell, mapView.Palette.Thickness * mapView.HexSize)
                - ScreenUp(viewCamera, mapView) * (0.95f * mapView.HexSize);
            Vector2Int point = ToUi(viewCamera, mapView.transform.TransformPoint(local));
            EndAnchors(viewCamera);
            int bob = Application.isPlaying && GameSettings.Current.Animations
                ? Mathf.RoundToInt(2f * Mathf.Sin(Time.unscaledTime * 9f)) : 0;
            var anchor = new Vector2Int(point.x, point.y + bob);
            if (anchor == _finisherShown && _finisherObject != null && _finisherObject.activeSelf)
            {
                return;
            }
            _finisherShown = anchor;
            const int scale = 2;
            int width = PixelUi.ButtonWidth(FinisherText, scale);
            int height = PixelUi.ButtonHeight(scale);
            var rect = new RectInt(anchor.x - width / 2, anchor.y - 8 - height, width, height);
            var buffer = new MeshBuffer();
            // Çift çerçeve: dışta siyah, içte beyaz kutu, siyah yazı; açık karoların ve siyah zeminin üstünde seçilir.
            PixelUi.AddRect(buffer, new RectInt(rect.x - 3, rect.y - 3, rect.width + 6, rect.height + 6), InkSurface.Ink);
            PixelUi.AddRect(buffer, new RectInt(rect.x - 2, rect.y - 2, rect.width + 4, rect.height + 4), InkSurface.Paper);
            PixelUi.AddRect(buffer, new RectInt(rect.x - 1, rect.y - 1, rect.width + 2, rect.height + 2), InkSurface.Ink);
            PixelUi.AddButton(buffer, rect, FinisherText, scale, ButtonState.Hover);
            ViewObjects.Destroy(_finisherMesh);
            _finisherMesh = buffer.ToMesh("Quest finisher");
            if (_finisherObject == null)
            {
                _finisherObject = new GameObject("Quest finisher") { layer = _layer };
                _finisherObject.transform.SetParent(_parent, false);
                _finisherObject.transform.localPosition = new Vector3(0f, 0f, -2f); // etiketlerin de önünde
                _finisherFilter = _finisherObject.AddComponent<MeshFilter>();
                var meshRenderer = _finisherObject.AddComponent<MeshRenderer>();
                meshRenderer.sharedMaterial = _material;
                meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
                meshRenderer.receiveShadows = false;
            }
            _finisherFilter.sharedMesh = _finisherMesh;
            _finisherObject.SetActive(true);
        }

        /// <summary>Yeni oturumda: etiketler ve vurgu sıfırlanır (görev kimlikleri baştan başlar).</summary>
        public void Reset()
        {
            if (_tagObject != null)
            {
                _tagObject.SetActive(false); // yeni oturumda eski etiket görünmesin (Mimar)
            }
            if (_finisherObject != null)
            {
                _finisherObject.SetActive(false);
            }
            _tags.Clear();
            _tagState.Clear();
            _tagHovered = -1;
            _hoveredQuest = -1;
            if (_questHighlight != null)
            {
                _questHighlight.Hide();
            }
        }

        /// <summary>Nesneyi ve mesh'i bırakır.</summary>
        public void Release()
        {
            ViewObjects.Destroy(_finisherObject);
            ViewObjects.Destroy(_finisherMesh);
            _finisherObject = null;
            _finisherFilter = null;
            _finisherMesh = null;
            ViewObjects.Destroy(_tagObject);
            ViewObjects.Destroy(_tagMesh);
            _tagObject = null;
            _tagFilter = null;
            _tagMesh = null;
            Reset();
        }
    }
}