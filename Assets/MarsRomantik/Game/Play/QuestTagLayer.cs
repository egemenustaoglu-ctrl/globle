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
    public sealed class QuestTagLayer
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
        private readonly List<(int questId, CellCoord cell, Vector2Int anchor, string text, QuestKind kind)> _tagSources =
            new List<(int, CellCoord, Vector2Int, string, QuestKind)>();
        private readonly Dictionary<int, QuestChange> _changes = new Dictionary<int, QuestChange>();
        private int _hoveredQuest = -1;
        private int _tagHovered = -1;
        private readonly List<RectInt> _tagAvoid = new List<RectInt>();
        private int _highlightVersion;
        private QuestHighlightView _questHighlight;
        // Rozet durumu: görev, tür/tip, ilerleme, hedef, çapa (x, y) ve görünüm (önizleme değişimi + kıpırtı).
        private readonly List<(int, int, int, int, int, int, int)> _tagState = new List<(int, int, int, int, int, int, int)>();
        private readonly List<(int, int, int, int, int, int, int)> _tagStateNow = new List<(int, int, int, int, int, int, int)>();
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
            bool hasPointer, Vector2Int pointer, IReadOnlyList<RectInt> avoid, bool finisher = false,
            bool breaker = false, IReadOnlyList<QuestChange> changes = null)
        {
            _session = session;
            _display = display; // ToUi bunu kullanır: QUEST FINISHER yazısından önce kurulsun
            _controller = controller;
            bool hover = viewCamera != null && controller != null && controller.HasHover;
            // Aynı hamle hem bitirip hem bozuyorsa (Ege, 2026-11-20) iki etiket alt alta, üst üste binmeden gösterilir.
            UpdateFinisher(hover && (finisher || breaker), viewCamera, breaker, finisher);
            _changes.Clear();
            if (changes != null)
            {
                foreach (QuestChange change in changes)
                {
                    _changes[change.QuestId] = change;
                }
            }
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
                        quest.Target, anchor.x, anchor.y, LookOf(quest.Id)));
                    _tagSources.Add((quest.Id, quest.Cell, anchor, null, quest.Kind));
                }
                if (_controller.HasHover && _session.HasHand && _session.Quests.TryGetHandQuest(out Quest hand))
                {
                    Vector2Int anchor = AnchorOf(viewCamera, mapView, _controller.HoverCell);
                    _tagStateNow.Add((QuestTags.HandTag, (int)hand.Kind * 16 + (int)hand.Type, hand.Id, hand.Target, anchor.x, anchor.y, 0));
                    _tagSources.Add((QuestTags.HandTag, _controller.HoverCell, anchor, null, hand.Kind));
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

            // Metinler yalnızca değişince üretilir. Önizlemede ilerlemesi artan görevin sayısı hamleden sonraki değeridir
            // (Ege, 2026-11-20: "sayıyı arttırır gibi göstersin").
            for (int i = 0; i < _tagSources.Count; i++)
            {
                (int questId, CellCoord cell, Vector2Int anchor, string _, QuestKind kind) = _tagSources[i];
                string text;
                if (questId == QuestTags.HandTag)
                {
                    text = _session.Quests.TryGetHandQuest(out Quest hand) ? QuestTags.HandText(hand) : string.Empty;
                }
                else
                {
                    Quest quest = FindQuest(questId);
                    text = _changes.TryGetValue(questId, out QuestChange change) && change.Grows
                        ? QuestTags.Text(quest, change.After)
                        : QuestTags.Text(_session, quest);
                    if (questId == hovered)
                    {
                        // Üzerine gelinen rozet ilerlemeyi yazar (en sade görünümde rozet yalnızca simgedir).
                        int progress = change.Grows ? change.After : _session.Quests.ProgressNow(_session.Map, quest);
                        text = QuestTags.ProgressText(quest, progress);
                    }
                }
                _tagSources[i] = (questId, cell, anchor, text, kind);
            }
            // Arayüz kutularının (paneller, deste, düğmeler) üstüne binen rozet gösterilmez (Ege, 2026-11-22).
            _tagAvoid.Clear();
            if (avoid != null)
            {
                _tagAvoid.AddRange(avoid);
            }
            // Üzerine gelinen rozet sayıyla genişler: önce yerleşir ki yerinde kalsın (imlecin altından kaymasın),
            // komşular ondan kaçar.
            int hoveredIndex = _tagSources.FindIndex(s => s.questId == hovered);
            if (hoveredIndex > 0)
            {
                var first = _tagSources[hoveredIndex];
                _tagSources.RemoveAt(hoveredIndex);
                _tagSources.Insert(0, first);
            }
            QuestTags.Layout(_tagSources, _tags, _tagAvoid);
            if (hoveredIndex >= 0 && !_tags.Exists(tag => tag.QuestId == hovered))
            {
                // Genişleyen rozet bir arayüz kutusuna değdiği için düştü: dar (yalnızca simge) haliyle kalsın; yoksa imleç
                // altından kaybolup bir sonraki karede geri gelir, rozet yanıp söner.
                var source = _tagSources[0];
                Quest quest = FindQuest(source.questId);
                _tagSources[0] = (source.questId, source.cell, source.anchor, QuestTags.Text(_session, quest), source.kind);
                QuestTags.Layout(_tagSources, _tags, _tagAvoid);
            }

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
                Quest quest;
                bool hand = tag.QuestId == QuestTags.HandTag;
                if (hand)
                {
                    _session.Quests.TryGetHandQuest(out quest);
                }
                else
                {
                    quest = FindQuest(tag.QuestId);
                }
                _changes.TryGetValue(tag.QuestId, out QuestChange change);
                float progress = -1f;
                if (!hand)
                {
                    int now = change.Grows ? change.After : _session.Quests.ProgressNow(_session.Map, quest);
                    progress = QuestTags.ProgressFraction(quest, now); // halka: yama ne kadar büyüdü
                }
                AddBadge(buffer, tag, quest, hand, tag.QuestId == _hoveredQuest, hand ? default : change, progress, 0);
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
            // Ekran yoksa (QA çekimi, testler) arayüz yine mantıksal 640×360'tır; kameranın hedef pikseli değil.
            bool logical = _display != null && _display.IsActive;
            int uiWidth = logical ? _display.Width : PixelDisplay.DefaultWidth;
            int uiHeight = logical ? _display.Height : PixelDisplay.DefaultHeight;
            return new Vector2Int(Mathf.RoundToInt((viewport.x - 0.5f) * uiWidth), Mathf.RoundToInt((viewport.y - 0.5f) * uiHeight));
        }



        // ---------- Rozet çizimi (Ege, 2026-11-20) ----------
        // Arayüz malzemesinde mürekkep ve kâğıt yer değiştirmiştir (BauhausPalette.ApplyUi): InkSurface.Ink kırık beyaz,
        // InkSurface.Paper kömür çizer.
        private const InkSurface Cream = InkSurface.Ink;
        private const InkSurface Charcoal = InkSurface.Paper;

        // Önizleme görünümünün durum anahtarı: değişim türü ve "+n" kıpırtısı (değişince rozet yeniden çizilir).
        private int LookOf(int questId)
        {
            if (!_changes.TryGetValue(questId, out QuestChange change))
            {
                return 0;
            }
            if (change.Breaks)
            {
                return 3;
            }
            if (change.Completes)
            {
                return 2;
            }
            return change.Grows ? 16 + BobStep() + 4 : 0;
        }

        private static int BobStep()
        {
            return Application.isPlaying && GameSettings.Current.Animations
                ? Mathf.RoundToInt(1.5f * Mathf.Sin(Time.unscaledTime * 8f)) : 0;
        }

        /// <summary>
        /// Görev rozeti: [simge][sayı].
        /// <list type="bullet">
        /// <item>Haritadaki görev kırık beyaz, kömür çerçeveli.</item>
        /// <item>Eldeki karonun yeni görevi kalın kırmızı çerçeveli: haritadaki görevlerden ayrılır.</item>
        /// <item>Üzerine gelinen kömür.</item>
        /// <item>Önizlemede: artacak hardal, tamamlanacak yeşil, bozulacak kırmızı. Artışta rozetin üstünde "+n".</item>
        /// </list>
        /// </summary>
        internal static void AddBadge(MeshBuffer buffer, QuestTag tag, Quest quest, bool hand, bool hovered, QuestChange change)
        {
            AddBadge(buffer, tag, quest, hand, hovered, change, -1f, 0);
        }

        /// <summary>
        /// Görev rozeti (2026-11-26, Ege: "questler anlaşılmadı, daha iyi sembolize et"): renkli biçim bir ilerleme
        /// halkasının içinde; halka yama büyüdükçe nane renkle dolar (hedef = tam halka). <paramref name="progress"/> 0..1,
        /// hedefsiz görevde -1 (halka yok). <paramref name="reward"/> &gt; 0 ise sağda nane "+n" karo çipi (görev sütunu).
        /// </summary>
        internal static void AddBadge(MeshBuffer buffer, QuestTag tag, Quest quest, bool hand, bool hovered, QuestChange change,
            float progress, int reward)
        {
            RectInt r = tag.Rect;
            InkSurface fill = Cream;
            InkSurface text = Charcoal;
            if (hovered)
            {
                fill = Charcoal;
                text = Cream;
            }
            if (change.Breaks)
            {
                fill = InkSurface.SquareColor;
                text = Cream;
            }
            else if (change.Completes)
            {
                fill = InkSurface.PlusColor;
                text = Cream;
            }
            else if (change.Grows)
            {
                fill = InkSurface.TriangleColor;
                text = Charcoal;
            }

            if (hand)
            {
                // Yeni görev getiren karo: kalın kırmızı çerçeve (vurgu rengi), içte ince kömür çizgi.
                PixelUi.AddRect(buffer, new RectInt(r.x - 3, r.y - 3, r.width + 6, r.height + 6), InkSurface.Accent);
                PixelUi.AddRect(buffer, new RectInt(r.x - 1, r.y - 1, r.width + 2, r.height + 2), Charcoal);
            }
            else
            {
                PixelUi.AddRect(buffer, new RectInt(r.x - 1, r.y - 1, r.width + 2, r.height + 2), Charcoal);
            }
            PixelUi.AddRect(buffer, r, fill);

            var icon = new Vector2(r.x + QuestTags.BadgePadding, r.y + (r.height - QuestTags.IconSize) * 0.5f);
            int x = r.x + QuestTags.BadgePadding;
            // İlerleme halkası: soluk tam halka, üstünde tepeden saat yönünde dolan nane yay.
            var center = new Vector2(icon.x + QuestTags.IconSize * 0.5f, icon.y + QuestTags.IconSize * 0.5f);
            float outer = QuestTags.IconSize * 0.5f + 0.5f, inner = outer - 2.4f;
            if (progress >= 0f)
            {
                // Yay görevin kendi renginde (kare görevi mercan dolar): "bu rengi büyüt" okunsun.
                InkSurface arc = quest.Kind == QuestKind.Track ? Charcoal : PixelUi.NeedColor(quest.Type);
                AddArc(buffer, center, inner, outer, 1f, fill == Charcoal ? InkSurface.Grid : InkSurface.Muted);
                AddArc(buffer, center, inner, outer, progress, change.Breaks ? Cream : arc);
            }
            else if (hand)
            {
                AddArc(buffer, center, inner, outer, 1f, InkSurface.Muted); // yeni görev: boş halka
            }
            var innerIcon = new Vector2(center.x - QuestTags.InnerIconSize * 0.5f, center.y - QuestTags.InnerIconSize * 0.5f);
            if (quest.Kind == QuestKind.Track)
            {
                PixelUi.AddRailIcon(buffer, innerIcon, QuestTags.InnerIconSize, fill == Charcoal ? Cream : Charcoal);
            }
            else
            {
                PixelUi.AddNeedIcon(buffer, quest.Type, innerIcon, QuestTags.InnerIconSize, fill);
            }
            x += QuestTags.IconSize;
            if (quest.Kind == QuestKind.Energy)
            {
                x += QuestTags.IconGap;
                AddBoltIcon(buffer, new Vector2(x, icon.y), fill == Charcoal ? Cream : Charcoal);
                x += QuestTags.IconSize;
            }
            if (!string.IsNullOrEmpty(tag.Text))
            {
                x += QuestTags.IconGap;
                int baseline = r.y + (r.height - PixelFont.GlyphHeight) / 2;
                PixelUi.AddText(buffer, tag.Text, new Vector2Int(x, baseline), 1, text);
                x += PixelFont.Measure(tag.Text);
            }
            if (reward > 0)
            {
                // Ödül çipi: nane zeminde "+6" (bitince kazanılan karo).
                string label = "+" + reward;
                int w = QuestTags.RewardChipWidth(reward) - QuestTags.IconGap;
                var chip = new RectInt(r.xMax - w - 1, r.y + 1, w, r.height - 2);
                PixelUi.AddRect(buffer, chip, InkSurface.PlusColor);
                PixelUi.AddText(buffer, label, new Vector2Int(chip.x + 3, r.y + (r.height - PixelFont.GlyphHeight) / 2), 1, Charcoal);
            }

            if (change.Grows && !change.Completes && !change.Breaks)
            {
                // "+n": rozetin sağ üstünde, hafifçe zıplayan küçük etiket (sayı artıyor).
                string plus = "+" + (change.After - change.Before);
                int w = PixelFont.Measure(plus) + 4;
                int h = PixelFont.GlyphHeight + 4;
                var p = new RectInt(r.xMax - w + 2, r.yMax + 2 + BobStep(), w, h);
                PixelUi.AddRect(buffer, new RectInt(p.x - 1, p.y - 1, p.width + 2, p.height + 2), Charcoal);
                PixelUi.AddRect(buffer, p, InkSurface.TriangleColor);
                PixelUi.AddText(buffer, plus, new Vector2Int(p.x + 2, p.y + 2), 1, Charcoal);
            }
        }

        // Halka dilimi: tepeden (saat 12) saat yönünde, oranın kadarı; dörtgen parçalarla (her biri dışbükey).
        private static void AddArc(MeshBuffer buffer, Vector2 center, float inner, float outer, float fraction, InkSurface surface)
        {
            if (fraction <= 0f)
            {
                return;
            }
            int segments = Mathf.Max(1, Mathf.CeilToInt(24 * Mathf.Clamp01(fraction)));
            float sweep = Mathf.Clamp01(fraction) * 2f * Mathf.PI;
            for (int i = 0; i < segments; i++)
            {
                float a0 = Mathf.PI * 0.5f - sweep * i / segments;
                float a1 = Mathf.PI * 0.5f - sweep * (i + 1) / segments;
                var d0 = new Vector2(Mathf.Cos(a0), Mathf.Sin(a0));
                var d1 = new Vector2(Mathf.Cos(a1), Mathf.Sin(a1));
                PixelUi.AddPolygon(buffer, new[] { center + d0 * outer, center + d1 * outer, center + d1 * inner, center + d0 * inner }, surface);
            }
        }

        // Simgeler PixelUi'de (rozet, ihtiyaç paneli ve görev paneli aynı dili kullanır).
        private static void AddShapeIcon(MeshBuffer buffer, Core.Tiles.EdgeType type, Vector2 origin, InkSurface fill)
        {
            PixelUi.AddNeedIcon(buffer, type, origin, QuestTags.IconSize, fill);
        }

        private static void AddRailIcon(MeshBuffer buffer, Vector2 origin, InkSurface color)
        {
            PixelUi.AddRailIcon(buffer, origin, QuestTags.IconSize, color);
        }

        private static void AddBoltIcon(MeshBuffer buffer, Vector2 o, InkSurface color)
        {
            PixelUi.AddBoltIcon(buffer, o, QuestTags.IconSize, color);
        }

        /// <summary>QUEST FINISHER etiketinin yazısı.</summary>
        public const string FinisherText = "QUEST FINISHER!";

        /// <summary>QUEST BREAKER etiketinin yazısı (Ege, 2026-11-20): hamle bir görevi hedefe ulaşmadan kapatıp bozacak.</summary>
        public const string BreakerText = "QUEST BREAKER!";

        /// <summary>QUEST BREAKER etiketi gösteriliyor mu (testler için).</summary>
        public bool ShowsBreaker => ShowsFinisher && _shownBreaker;

        /// <summary>QUEST FINISHER etiketi (bozucuyla birlikte de olabilir) gösteriliyor mu.</summary>
        public bool ShowsFinisherLabel => ShowsFinisher && _shownFinisher;

        /// <summary>Gösterilen etiketlerin yerleri (arayüz birimi; testler için: üst üste binmemeli).</summary>
        public IReadOnlyList<RectInt> LabelRects => _labelRects;

        /// <summary>QUEST FINISHER / BREAKER yazı ölçeği.</summary>
        public const int LabelScale = 2;

        /// <summary>İki etiket arası boşluk (çift çerçeve dışarıda 3 birim; aralarında da boşluk kalır).</summary>
        public const int LabelStackGap = 10;

        /// <summary>
        /// Etiketlerin yerleri (Ege, 2026-11-20): biri ya da ikisi. İkisi birlikteyse FINISHER üstte, BREAKER hemen altında;
        /// çift çerçeveleri dahil üst üste binmez. Her biri çapanın altında ortalanır.
        /// </summary>
        public static List<RectInt> StackLabels(Vector2Int anchor, bool finisher, bool breaker)
        {
            var rects = new List<RectInt>();
            int height = PixelUi.ButtonHeight(LabelScale);
            int y = anchor.y - 8 - height;
            if (finisher)
            {
                int width = PixelUi.ButtonWidth(FinisherText, LabelScale);
                rects.Add(new RectInt(anchor.x - width / 2, y, width, height));
                y -= height + LabelStackGap;
            }
            if (breaker)
            {
                int width = PixelUi.ButtonWidth(BreakerText, LabelScale);
                rects.Add(new RectInt(anchor.x - width / 2, y, width, height));
            }
            return rects;
        }

        private bool _shownBreaker;
        private bool _shownFinisher = true;
        private readonly List<RectInt> _labelRects = new List<RectInt>();

        /// <summary>QUEST FINISHER etiketi gösteriliyor mu (testler için).</summary>
        public bool ShowsFinisher => _finisherObject != null && _finisherObject.activeSelf;

        private GameObject _finisherObject;
        private MeshFilter _finisherFilter;
        private Mesh _finisherMesh;
        private Vector2Int _finisherShown = new Vector2Int(int.MinValue, 0);

        // QUEST FINISHER (Ege, 2026-11-18): eldeki karo bu hücreye bu dönüşle konursa görev tamamlanacaksa, karonun altında
        // büyük, ters renkli, hafifçe zıplayan bir etiket. Animasyonlar kapalıysa durur.
        private void UpdateFinisher(bool show, Camera viewCamera, bool breaker = false, bool finisher = true)
        {
            if (!show)
            {
                if (_finisherObject != null)
                {
                    _finisherObject.SetActive(false);
                }
                _finisherShown = new Vector2Int(int.MinValue, 0);
                _labelRects.Clear();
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
            if (anchor == _finisherShown && breaker == _shownBreaker && finisher == _shownFinisher && _finisherObject != null
                && _finisherObject.activeSelf)
            {
                return;
            }
            _finisherShown = anchor;
            _shownBreaker = breaker;
            _shownFinisher = finisher;
            const int scale = LabelScale;
            var buffer = new MeshBuffer();
            _labelRects.Clear();
            _labelRects.AddRange(StackLabels(anchor, finisher, breaker));
            for (int i = 0; i < _labelRects.Count; i++)
            {
                RectInt rect = _labelRects[i];
                bool isBreaker = breaker && (!finisher || i == 1);
                string label = isBreaker ? BreakerText : FinisherText;
                // Çift çerçeve (arayüz malzemesi: Ink kırık beyaz, Paper kömür). Bitirici kömür kutu, bozucu kırmızı kutu.
                PixelUi.AddRect(buffer, new RectInt(rect.x - 3, rect.y - 3, rect.width + 6, rect.height + 6), Charcoal);
                PixelUi.AddRect(buffer, new RectInt(rect.x - 2, rect.y - 2, rect.width + 4, rect.height + 4), Cream);
                PixelUi.AddRect(buffer, new RectInt(rect.x - 1, rect.y - 1, rect.width + 2, rect.height + 2), Charcoal);
                if (isBreaker)
                {
                    PixelUi.AddRect(buffer, rect, InkSurface.SquareColor);
                    PixelUi.AddCenteredText(buffer, label, rect.x + rect.width / 2,
                        rect.y + PixelUi.ButtonPadding + 1 + PixelFont.Below * scale, scale, Cream);
                }
                else
                {
                    PixelUi.AddButton(buffer, rect, label, scale, ButtonState.Hover);
                }
            }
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