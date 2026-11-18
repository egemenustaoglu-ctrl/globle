using System.Collections.Generic;
using MarsRomantik.Core.Hex;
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
        public const float WaveHeight = 0.24f; // karo boyutuna oran

        /// <summary>Çöküş: daha yavaş, aşağı doğru.</summary>
        public const float CollapseRingDelay = 0.07f;
        public const float CollapseBumpSeconds = 0.7f;
        public const float CollapseDepth = 0.35f;

        /// <summary>Başlangıç karosunun inişi.</summary>
        public const float IntroDropSeconds = 0.8f;
        public const float IntroDropHeight = 6f;

        private const float MaxSpread = 0.8f; // büyük haritada dalga bu süreden uzun yayılmaz

        private enum Kind
        {
            Wave,
            Collapse,
            Drop,
        }

        private struct Effect
        {
            public Kind Kind;
            public HexCoord Origin;
            public float Start;
            public float RingDelay;
            public float End;
        }

        private readonly List<Effect> _effects = new List<Effect>();
        private readonly HashSet<HexCoord> _moved = new HashSet<HexCoord>();
        private readonly List<HexCoord> _cells = new List<HexCoord>();
        private MapView _mapView;
        private HexMap _map;

        /// <summary>Etkinin oynatılacağı harita (her yeni oturumda); bekleyen etkiler silinir.</summary>
        public void Bind(MapView mapView, HexMap map)
        {
            _mapView = mapView;
            _map = map;
            _effects.Clear();
            _moved.Clear();
        }

        /// <summary>Oynayan etki var mı.</summary>
        public bool IsPlaying => _effects.Count > 0;

        private static bool Enabled => Application.isPlaying && GameSettings.Current.Animations;

        /// <summary>
        /// Görev dalgası: <paramref name="origin"/>'den halka halka bütün karolara yayılan kıpraşma (yukarı, sonra az aşağı,
        /// sönerek). <paramref name="delay"/> sonra başlar. Dalganın bitmesine kalan süreyi döndürür.
        /// </summary>
        public float PlayWave(HexCoord origin, float delay)
        {
            return Add(Kind.Wave, origin, delay, WaveRingDelay, WaveBumpSeconds);
        }

        /// <summary>Oyun sonu çöküşü: son karodan yayılan, karoları aşağı çöktürüp geri getiren yavaş dalga.</summary>
        public float PlayCollapse(HexCoord origin, float delay)
        {
            return Add(Kind.Collapse, origin, delay, CollapseRingDelay, CollapseBumpSeconds);
        }

        /// <summary>Oyun başı: hücredeki karo yukarıdan sekerek iner.</summary>
        public float PlayDrop(HexCoord cell, float delay)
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

        private float Add(Kind kind, HexCoord origin, float delay, float ringDelay, float bump)
        {
            if (!Enabled || _mapView == null || _map == null)
            {
                return 0f;
            }
            int farthest = 0;
            foreach (HexCoord cell in _map.OccupiedCells)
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
            RestoreMoved();
        }

        /// <summary>İki hücre arası adım sayısı (eksenel koordinat).</summary>
        public static int Distance(HexCoord a, HexCoord b)
        {
            int dq = a.Q - b.Q;
            int dr = a.R - b.R;
            return (Mathf.Abs(dq) + Mathf.Abs(dr) + Mathf.Abs(dq + dr)) / 2;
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
            foreach (HexCoord cell in _cells)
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
                tile.transform.localPosition = _mapView.CellToLocalPosition(cell) + new Vector3(0f, offset * size, 0f);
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
                foreach (HexCoord cell in _moved)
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
