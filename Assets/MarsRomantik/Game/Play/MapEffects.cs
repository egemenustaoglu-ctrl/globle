using System;
using System.Collections.Generic;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Game.View;
using UnityEngine;

namespace MarsRomantik.Game.Play
{
    /// <summary>
    /// Haritadaki karoların toplu hareketleri (Ege, 2026-11-18): görev tamamlanınca bütün karolardan geçen dalga, oyun
    /// başında başlangıç karosunun gökten inişi, oyun sonunda çöküş dalgası. Yalnızca görüntüdür: karoların yerini
    /// (yüksekliğini) kısa süre oynatır, oyun durumuna dokunmaz. Ayarlar → Animasyonlar kapalıyken ve editör testlerinde
    /// hiçbir şey yapmaz (süre 0 döner).
    /// </summary>
    public sealed class MapEffects : MonoBehaviour
    {
        /// <summary>Dalga: halka başına gecikme (saniye) ve bir karonun kıpraşma süresi.</summary>
        public const float WaveRingDelay = 0.05f;
        public const float WaveBumpSeconds = 0.5f;
        // Hareket hastalığı turu (2026-11-26): bütün haritadan geçen dalga zemin kayıyormuş gibi hissettiriyordu; yükseklik
        // yarıya (0,24 → 0,12), çöküş derinliği 0,35 → 0,2.
        public const float WaveHeight = 0.12f; // karo boyutuna oran

        /// <summary>Çöküş: daha yavaş, aşağı doğru.</summary>
        public const float CollapseRingDelay = 0.07f;
        public const float CollapseBumpSeconds = 0.7f;
        public const float CollapseDepth = 0.2f;

        /// <summary>Başlangıç karosunun inişi.</summary>
        public const float IntroDropSeconds = 0.8f;
        public const float IntroDropHeight = 6f;

        /// <summary>
        /// Yerleştirme (Ege, 2026-11-19): karo indiği an hücreden genişleyen halka ve iki halkalık küçük kıpraşma.
        /// </summary>
        public const float PlaceRingDelay = 0.06f;
        public const float PlaceBumpSeconds = 0.32f;
        public const float PlaceHeight = 0.09f;
        public const float BurstSeconds = 0.42f;
        public const float BurstGrowth = 0.95f;   // halka hücre boyunun 1 + bu kadar katına büyür
        public const float IntroBurstScale = 1.8f; // oyun başı halkası daha büyük

        /// <summary>İnişte (EaseOutBounce) karonun yere ilk değdiği an, süreye oran.</summary>
        public const float FirstBounceAt = 1f / 2.75f;

        private const float MaxSpread = 0.8f; // büyük haritada dalga bu süreden uzun yayılmaz

        private enum Kind
        {
            Wave,
            Collapse,
            Drop,
            Place,
        }

        private sealed class Burst
        {
            public CellCoord Cell;
            public float Start;
            public float Scale;
            public GameObject Object;
            public Mesh Mesh;
        }

        private readonly List<Burst> _bursts = new List<Burst>();

        /// <summary>Görünen ya da bekleyen yerleştirme halkası sayısı.</summary>
        public int BurstCount => _bursts.Count;

        /// <summary>
        /// Yerleştirme efekti: <paramref name="delay"/> sonra hücreden genişleyen, sonunda titreyerek sönen ince halka
        /// (siyah çerçeveli beyaz çizgi) ve komşu karoların iki halkalık küçük kıpraşması. Süreyi döndürür.
        /// </summary>
        public float PlayPlace(CellCoord cell, float delay, float scale = 1f)
        {
            if (!Enabled || _mapView == null || _map == null)
            {
                return 0f;
            }
            float start = Time.unscaledTime + Mathf.Max(0f, delay);
            float end = start + 2f * PlaceRingDelay + PlaceBumpSeconds;
            _effects.Add(new Effect { Kind = Kind.Place, Origin = cell, Start = start, RingDelay = PlaceRingDelay, End = end });
            AddBurst(cell, start, scale);
            return Mathf.Max(end, start + BurstSeconds) - Time.unscaledTime;
        }

        private void AddBurst(CellCoord cell, float start, float scale)
        {
            var burst = new Burst { Cell = cell, Start = start, Scale = scale };
            burst.Mesh = BuildBurstMesh(_mapView.ShapeOf(cell));
            burst.Object = new GameObject("Yerleştirme halkası");
            burst.Object.transform.SetParent(_mapView.transform, false);
            burst.Object.AddComponent<MeshFilter>().sharedMesh = burst.Mesh;
            var meshRenderer = burst.Object.AddComponent<MeshRenderer>();
            meshRenderer.sharedMaterial = _mapView.TileMaterial;
            meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            meshRenderer.receiveShadows = false;
            burst.Object.SetActive(false);
            _bursts.Add(burst);
        }

        /// <summary>Halka: hücrenin çevresi boyunca siyah bant, ortasında ince beyaz çizgi (karo yerel uzayı, boyut 1).</summary>
        public static Mesh BuildBurstMesh(CellShape shape)
        {
            var buffer = new MeshBuffer();
            var below = new Vector3(0f, -1f, 0f);
            for (int i = 0; i < TileGeometry.SliceCount; i++)
            {
                Vector3 a = shape.CornerBefore(i), b = shape.CornerAfter(i);
                buffer.AddQuadOutward(a * 0.98f, b * 0.98f, b * 1.09f, a * 1.09f, InkSurface.Ink, below);
                Vector3 lift = new Vector3(0f, 0.004f, 0f);
                buffer.AddQuadOutward(a * 1.02f + lift, b * 1.02f + lift, b * 1.05f + lift, a * 1.05f + lift, InkSurface.Paper, below);
            }
            return buffer.ToMesh("Yerleştirme halkası");
        }

        /// <summary>Halkanın <paramref name="u"/> (0..1) anındaki büyüklüğü (hücre boyuna oran) ve görünürlüğü.</summary>
        public static (float scale, bool visible) BurstAt(float u, float scale)
        {
            if (u < 0f || u >= 1f)
            {
                return (1f, false);
            }
            float grow = 1f + BurstGrowth * scale * ViewEasing.EaseOutCubic(u);
            // 1-bit sönme: son üçte birde halka hızla yanıp söner (gri ton yok).
            bool visible = u < 0.66f || ((int)(u * 24f) & 1) == 0;
            return (grow, visible);
        }

        private void UpdateBursts()
        {
            float now = Time.unscaledTime;
            float size = _mapView != null ? _mapView.HexSize : 1f;
            for (int i = _bursts.Count - 1; i >= 0; i--)
            {
                Burst burst = _bursts[i];
                float u = (now - burst.Start) / BurstSeconds;
                if (u >= 1f || burst.Object == null || _mapView == null)
                {
                    DestroyBurst(burst);
                    _bursts.RemoveAt(i);
                    continue;
                }
                var (grow, visible) = BurstAt(u, burst.Scale);
                if (u < 0f)
                {
                    visible = false;
                }
                burst.Object.SetActive(visible);
                if (visible)
                {
                    float lift = (_mapView.Palette != null ? _mapView.Palette.Thickness : 0.25f) * size + 0.03f * size;
                    _mapView.PlaceOnCell(burst.Object.transform, burst.Cell, lift, size);
                    burst.Object.transform.localScale = new Vector3(grow * size, size, grow * size);
                }
            }
        }

        private static void DestroyBurst(Burst burst)
        {
            ViewObjects.Destroy(burst.Object);
            ViewObjects.Destroy(burst.Mesh);
        }

        private void ClearBursts()
        {
            foreach (Burst burst in _bursts)
            {
                DestroyBurst(burst);
            }
            _bursts.Clear();
        }

        private void OnDestroy()
        {
            ClearBursts();
        }

        private struct Effect
        {
            public Kind Kind;
            public CellCoord Origin;
            public float Start;
            public float RingDelay;
            public float End;
        }

        private readonly List<Effect> _effects = new List<Effect>();
        private readonly HashSet<CellCoord> _moved = new HashSet<CellCoord>();
        private readonly List<CellCoord> _cells = new List<CellCoord>();
        private MapView _mapView;
        private CellMap _map;

        /// <summary>Etkinin oynatılacağı harita (her yeni oturumda); bekleyen etkiler silinir.</summary>
        public void Bind(MapView mapView, CellMap map)
        {
            _mapView = mapView;
            _map = map;
            _effects.Clear();
            ClearBursts();
            _moved.Clear();
        }

        /// <summary>Oynayan etki var mı.</summary>
        public bool IsPlaying => _effects.Count > 0;

        private static bool Enabled => Application.isPlaying && GameSettings.Current.Animations;

        /// <summary>
        /// Görev dalgası: <paramref name="origin"/>'den halka halka bütün karolara yayılan kıpraşma (yukarı, sonra az aşağı,
        /// sönerek). <paramref name="delay"/> sonra başlar. Dalganın bitmesine kalan süreyi döndürür.
        /// </summary>
        public float PlayWave(CellCoord origin, float delay)
        {
            if (GameSettings.Current.ReduceMotion)
            {
                return 0f; // Reduce motion: bütün haritayı oynatan dalga yok
            }
            return Add(Kind.Wave, origin, delay, WaveRingDelay, WaveBumpSeconds);
        }

        /// <summary>Oyun sonu çöküşü: son karodan yayılan, karoları aşağı çöktürüp geri getiren yavaş dalga.</summary>
        public float PlayCollapse(CellCoord origin, float delay)
        {
            if (GameSettings.Current.ReduceMotion)
            {
                return 0f; // Reduce motion: çöküş dalgası yok
            }
            return Add(Kind.Collapse, origin, delay, CollapseRingDelay, CollapseBumpSeconds);
        }

        /// <summary>Oyun başı: hücredeki karo yukarıdan sekerek iner.</summary>
        public float PlayDrop(CellCoord cell, float delay)
        {
            if (!Enabled || _mapView == null)
            {
                return 0f;
            }
            float start = Time.unscaledTime + delay;
            _effects.Add(new Effect { Kind = Kind.Drop, Origin = cell, Start = start, End = start + IntroDropSeconds });
            Apply(); // ilk karede karo havada başlasın
            return delay + IntroDropSeconds;
        }

        private float Add(Kind kind, CellCoord origin, float delay, float ringDelay, float bump)
        {
            if (!Enabled || _mapView == null || _map == null)
            {
                return 0f;
            }
            int farthest = 0;
            foreach (CellCoord cell in _map.OccupiedCells)
            {
                farthest = Mathf.Max(farthest, Distance(origin, cell));
            }
            if (farthest > 0)
            {
                ringDelay = Mathf.Min(ringDelay, MaxSpread / farthest);
            }
            float start = Time.unscaledTime + delay;
            float end = start + farthest * ringDelay + bump;
            _effects.Add(new Effect { Kind = kind, Origin = origin, Start = start, RingDelay = ringDelay, End = end });
            return end - Time.unscaledTime;
        }

        /// <summary>Bütün etkileri durdurur, karolar yerine döner (geri alma, yeni oyun).</summary>
        public void StopAll()
        {
            _effects.Clear();
            ClearBursts();
            RestoreMoved();
        }

        /// <summary>Komşu iki hücre merkezi arası ortalama uzaklık (boyut 1); dalga halkası buna göre sayılır.</summary>
        public const float RingSpacing = 1.3f;

        // Son birkaç kaynağın komşuluk adımı uzaklıkları (dalga her karede her karo için sorar).
        private static readonly Dictionary<CellCoord, int[]> RingCache = new Dictionary<CellCoord, int[]>();

        /// <summary>İki hücre arası halka sayısı: gezegende en kısa komşuluk adımı (komşular 1, komşunun komşuları 2).</summary>
        public static int Distance(CellCoord a, CellCoord b)
        {
            if (a.PlanetSize != b.PlanetSize)
            {
                throw new ArgumentException("Hücreler aynı gezegende olmalı.");
            }
            if (!RingCache.TryGetValue(a, out int[] rings))
            {
                if (RingCache.Count >= 8)
                {
                    RingCache.Clear();
                }
                rings = Rings(a);
                RingCache.Add(a, rings);
            }
            return rings[b.Index];
        }

        private static int[] Rings(CellCoord origin)
        {
            var rings = new int[origin.Planet.CellCount];
            for (int i = 0; i < rings.Length; i++)
            {
                rings[i] = -1;
            }
            var queue = new Queue<CellCoord>();
            rings[origin.Index] = 0;
            queue.Enqueue(origin);
            while (queue.Count > 0)
            {
                CellCoord cell = queue.Dequeue();
                for (int e = 0; e < CellEdges.Count; e++)
                {
                    CellCoord next = cell.Neighbor((CellEdge)e);
                    if (rings[next.Index] < 0)
                    {
                        rings[next.Index] = rings[cell.Index] + 1;
                        queue.Enqueue(next);
                    }
                }
            }
            return rings;
        }

        /// <summary>Dalga kıpraşması (0..1 ilerleme → karo boyutuna oranla yükseklik): yukarı, az aşağı, sönerek durur.</summary>
        public static float WaveOffset(float u)
        {
            if (u <= 0f || u >= 1f)
            {
                return 0f;
            }
            return WaveHeight * Mathf.Sin(2f * Mathf.PI * u) * (1f - u) * 1.4f;
        }

        /// <summary>Yerleştirme kıpraşması (0..1 → karo boyutuna oranla yükseklik): kısa bir zıplama.</summary>
        public static float PlaceOffset(float u)
        {
            if (u <= 0f || u >= 1f)
            {
                return 0f;
            }
            return PlaceHeight * Mathf.Sin(Mathf.PI * u) * (1f - u);
        }

        /// <summary>Çöküş: aşağı iner, hafif seker, yerine döner.</summary>
        public static float CollapseOffset(float u)
        {
            if (u <= 0f || u >= 1f)
            {
                return 0f;
            }
            return -CollapseDepth * Mathf.Sin(Mathf.PI * u) * (1f - 0.5f * u);
        }

        /// <summary>İniş: yukarıdan sekerek (0 → yükseklik 1, 1 → yerinde).</summary>
        public static float DropOffset(float u)
        {
            if (u >= 1f)
            {
                return 0f;
            }
            return IntroDropHeight * (1f - EaseOutBounce(Mathf.Max(0f, u)));
        }

        /// <summary>Sekme yumuşatması (0..1).</summary>
        public static float EaseOutBounce(float t)
        {
            const float n = 7.5625f;
            const float d = 2.75f;
            if (t < 1f / d) return n * t * t;
            if (t < 2f / d) { t -= 1.5f / d; return n * t * t + 0.75f; }
            if (t < 2.5f / d) { t -= 2.25f / d; return n * t * t + 0.9375f; }
            t -= 2.625f / d;
            return n * t * t + 0.984375f;
        }

        // Yerleştirme denetleyicisinin karo inişinden (LateUpdate) sonra: aynı karoyu ikisi birden oynatmaz, dalga inişten
        // sonra başlar.
        private void LateUpdate()
        {
            if (_bursts.Count > 0)
            {
                UpdateBursts();
            }
            if (_effects.Count == 0)
            {
                return;
            }
            Apply();
        }

        private void Apply()
        {
            if (_mapView == null || _map == null)
            {
                _effects.Clear();
                return;
            }
            float now = Time.unscaledTime;
            _effects.RemoveAll(e => now >= e.End);
            _cells.Clear();
            _cells.AddRange(_map.OccupiedCells);
            float size = _mapView.HexSize;
            foreach (CellCoord cell in _cells)
            {
                float offset = 0f;
                foreach (Effect effect in _effects)
                {
                    switch (effect.Kind)
                    {
                        case Kind.Wave:
                            offset += WaveOffset((now - effect.Start - Distance(effect.Origin, cell) * effect.RingDelay) / WaveBumpSeconds);
                            break;
                        case Kind.Collapse:
                            offset += CollapseOffset((now - effect.Start - Distance(effect.Origin, cell) * effect.RingDelay) / CollapseBumpSeconds);
                            break;
                        case Kind.Place:
                            int ring = Distance(effect.Origin, cell);
                            if (ring == 1 || ring == 2)
                            {
                                offset += PlaceOffset((now - effect.Start - ring * effect.RingDelay) / PlaceBumpSeconds) / ring;
                            }
                            break;
                        case Kind.Drop:
                            if (cell == effect.Origin)
                            {
                                offset += DropOffset((now - effect.Start) / IntroDropSeconds);
                            }
                            break;
                    }
                }
                bool wasMoved = _moved.Contains(cell);
                if (offset == 0f && !wasMoved)
                {
                    continue; // dokunulmaz: karo iniş animasyonu kendi yerini yönetir
                }
                if (!_mapView.TryGetTileObject(cell, out GameObject tile))
                {
                    _moved.Remove(cell);
                    continue;
                }
                tile.transform.localPosition = _mapView.CellPoint(cell, offset * size);
                if (offset == 0f)
                {
                    _moved.Remove(cell);
                }
                else
                {
                    _moved.Add(cell);
                }
            }
            if (_effects.Count == 0)
            {
                RestoreMoved();
            }
        }

        private void RestoreMoved()
        {
            if (_mapView != null)
            {
                foreach (CellCoord cell in _moved)
                {
                    if (_mapView.TryGetTileObject(cell, out GameObject tile))
                    {
                        tile.transform.localPosition = _mapView.CellToLocalPosition(cell);
                    }
                }
            }
            _moved.Clear();
        }
    }
}
