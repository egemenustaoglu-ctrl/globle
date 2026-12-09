using System;
using MarsRomantik.Core.Grid;
using UnityEngine;

namespace MarsRomantik.Game.View
{
    /// <summary>
    /// Bir hücrenin görünümdeki çokgeni (Kahire beşgeni). Karo yerel uzayında, hücre boyutu 1 için, merkez orijinde; köşe i
    /// kenar i'nin başıdır (<see cref="TileGeometry.CornerBefore"/> sözleşmesi). Gezegendeki hücrenin şekli kendi
    /// köşelerinden gelir (<see cref="FromCell"/>); düzenli şekil düzlemsel Kahire beşgenidir (<see cref="TileGeometry"/>).
    /// Kıvrımlı kenarlı şekil (<see cref="FromOutline"/>) eski organik görünümden kaldı; gezegende kullanılmıyor.
    /// <para>
    /// Kenar kapısı (port) kenarın hat ve komşulukla buluştuğu noktadır: kenarın orta noktası. Karolar arası boşluk
    /// <see cref="Inset"/> ile açılır: düzenli şekilde merkeze ölçekleme (bugünkü görünüm), organik şekilde kenar
    /// normalleri boyunca eşit içe öteleme. Kapı da normal boyunca içe kayar; böylece iki komşunun kapıları boşluğun
    /// iki yanında karşı karşıya kalır ve hat kesintisiz okunur.
    /// </para>
    /// </summary>
    public readonly struct CellShape
    {
        private const int N = TileGeometry.SliceCount;

        private readonly Vector3[] _corners; // null: düzenli şekil
        private readonly Vector3[] _mids;    // null: kenarlar düz; değilse kenar i'nin kıvrım noktası
        private readonly Vector3[] _ports;
        private readonly float _radius;      // düzenli şeklin ölçeği
        private readonly int _k;             // düzenli şeklin yönelimi

        private CellShape(float radius, int k)
        {
            _corners = null;
            _mids = null;
            _ports = null;
            _radius = radius;
            _k = k;
        }

        private CellShape(Vector3[] corners, Vector3[] mids, Vector3[] ports)
        {
            _corners = corners;
            _mids = mids;
            _ports = ports;
            _radius = 0f;
            _k = 0;
        }

        /// <summary>Düzenli beşgen, yönelim 0, boyut 1. <c>default(CellShape)</c> da bilerek bununla aynıdır.</summary>
        public static CellShape Regular => new CellShape(1f, 0);

        /// <summary>K yönelimli hücrenin düzenli beşgeni (boyut 1).</summary>
        public static CellShape RegularFor(int k)
        {
            if (k < 0 || k >= TileGeometry.Orientations)
            {
                throw new ArgumentOutOfRangeException(nameof(k), k, "Yönelim 0 ile 3 arasında olmalı.");
            }
            return new CellShape(1f, k);
        }

        /// <summary>Düzenli şeklin yönelimi (organik şekilde 0; köşeler zaten dünyaya göredir).</summary>
        public int Orientation => _k;


        /// <summary>
        /// Gezegendeki hücrenin şekli: köşeleri hücrenin kendi düzleminde (<see cref="CellLayout.LocalCorner"/>), karo yerel
        /// uzayında ve boyut 1'e ölçekli.
        /// </summary>
        public static CellShape FromCell(CellLayout layout, CellCoord cell)
        {
            var corners = new Vector3[N];
            for (int i = 0; i < N; i++)
            {
                var (x, z) = layout.LocalCorner(cell, i);
                corners[i] = new Vector3((float)x, 0f, (float)z);
            }
            return FromCorners(corners);
        }

        /// <summary>
        /// Hücreye en iyi oturan düzenli Kahire beşgeni (Ege, 2026-12-08): biçim her hücrede aynıdır, yalnızca hücrenin
        /// düzleminde döner ve ölçeklenir. <paramref name="scale"/> null ise hücreye sığan en büyük boy (komşusuna binmez);
        /// değilse verilen boy (gezegen ortak ölçeği, <see cref="RegularScaleFor"/>).
        /// </summary>
        public static CellShape FromCellRegular(CellLayout layout, CellCoord cell, float? scale = null)
        {
            Vector2[] c = LocalCorners(layout, cell);
            float angle = BestAngle(c);
            float size;
            Vector2 offset = Vector2.zero;
            if (scale.HasValue)
            {
                size = scale.Value;
            }
            else
            {
                // Ege (2026-12-08: "beşgenler daha uyumlu, daha az boşluk bıraksın"): karo hücrenin içinde biraz kayıp
                // dönebilir; hücreye sığan en büyük düzenli beşgen seçilir.
                FitInside(c, angle, out angle, out size, out offset);
            }
            float cs = Mathf.Cos(angle), sn = Mathf.Sin(angle);
            // Hafif büküm (Ege, 2026-12-08: "slight bend"): köşeler hücrenin gerçek köşelerine biraz yaklaşır; kalan
            // boşluk kapanır, biçim gözle düzenli kalır. Ortak ölçekte (scale verilince) büküm yok.
            float bend = scale.HasValue ? 0f : TileBend;
            var corners = new Vector3[N];
            for (int i = 0; i < N; i++)
            {
                Vector3 r = TileGeometry.CornerBefore(i, size);
                var regular = new Vector3(cs * r.x - sn * r.z + offset.x, 0f, sn * r.x + cs * r.z + offset.y);
                corners[i] = Vector3.Lerp(regular, new Vector3(c[i].x, 0f, c[i].y), bend);
            }
            return FromCorners(corners);
        }

        /// <summary>Karonun hücrenin gerçek köşelerine ne kadar büküldüğü (0 tam düzenli, 1 hücrenin kendisi).</summary>
        public static float TileBend = DefaultTileBend;

        /// <summary>Varsayılan büküm.</summary>
        public const float DefaultTileBend = 0.75f;

        /// <summary>Karonun en iyi oturuşu ararken dönebileceği en büyük açı (derece), en kareler açısından.</summary>
        public const float FitTurnDegrees = 15f;

        // Hücre çokgenine (dışbükey) sığan en büyük düzenli beşgen: her açı için ölçek ve kayma doğrusal bir problemdir.
        // Kenar j'nin dış normali n_j, uzaklığı d_j; beşgenin o yöndeki en uç köşesi s·m_j. Koşul: n_j·t + s·m_j ≤ d_j.
        // Beş koşulun üçü eşitken köşe çözümleri denenir; uygun olanların en büyük s'si alınır. Merkez karonun içinde kalır.
        private static void FitInside(Vector2[] c, float startAngle, out float bestAngle, out float bestSize, out Vector2 bestOffset)
        {
            bestAngle = startAngle;
            bestSize = InsideScale(c, startAngle);
            bestOffset = Vector2.zero;
            var normals = new Vector2[N];
            var distances = new float[N];
            for (int j = 0; j < N; j++)
            {
                Vector2 e = c[(j + 1) % N] - c[j];
                Vector2 n = new Vector2(e.y, -e.x).normalized;
                if (Vector2.Dot(n, c[j]) < 0f)
                {
                    n = -n;
                }
                normals[j] = n;
                distances[j] = Vector2.Dot(n, c[j]);
            }
            var support = new float[N];
            float limit = FitTurnDegrees * Mathf.Deg2Rad;
            for (float turn = -limit; turn <= limit + 1e-5f; turn += 0.25f * Mathf.Deg2Rad)
            {
                float angle = startAngle + turn;
                float cs = Mathf.Cos(angle), sn = Mathf.Sin(angle);
                for (int j = 0; j < N; j++)
                {
                    float most = float.MinValue;
                    for (int k = 0; k < N; k++)
                    {
                        Vector3 r = TileGeometry.CornerBefore(k, 1f);
                        most = Mathf.Max(most, normals[j].x * (cs * r.x - sn * r.z) + normals[j].y * (sn * r.x + cs * r.z));
                    }
                    support[j] = most;
                }
                for (int a = 0; a < N; a++)
                {
                    for (int b = a + 1; b < N; b++)
                    {
                        for (int d = b + 1; d < N; d++)
                        {
                            if (!Solve(normals, support, distances, a, b, d, out Vector2 t, out float s) || s <= bestSize)
                            {
                                continue;
                            }
                            bool feasible = true;
                            for (int j = 0; j < N && feasible; j++)
                            {
                                feasible = Vector2.Dot(normals[j], t) + s * support[j] <= distances[j] + 1e-5f;
                            }
                            // Hücre merkezi karonun içinde kalsın (yelpaze ve simgeler merkezden çizilir): kayma iç yarıçapın yarısından az.
                            if (feasible && t.magnitude < 0.5f * s * Mathf.Cos(Mathf.PI / N))
                            {
                                bestAngle = angle;
                                bestSize = s;
                                bestOffset = t;
                            }
                        }
                    }
                }
            }
        }

        // Üç koşulun eşitlik çözümü (t.x, t.y, s).
        private static bool Solve(Vector2[] n, float[] m, float[] d, int a, int b, int c, out Vector2 t, out float s)
        {
            float det = Det(n[a].x, n[a].y, m[a], n[b].x, n[b].y, m[b], n[c].x, n[c].y, m[c]);
            t = Vector2.zero;
            s = 0f;
            if (Mathf.Abs(det) < 1e-8f)
            {
                return false;
            }
            float x = Det(d[a], n[a].y, m[a], d[b], n[b].y, m[b], d[c], n[c].y, m[c]) / det;
            float y = Det(n[a].x, d[a], m[a], n[b].x, d[b], m[b], n[c].x, d[c], m[c]) / det;
            s = Det(n[a].x, n[a].y, d[a], n[b].x, n[b].y, d[b], n[c].x, n[c].y, d[c]) / det;
            t = new Vector2(x, y);
            return s > 0f;
        }

        private static float Det(float a, float b, float c, float d, float e, float f, float g, float h, float i) =>
            a * (e * i - f * h) - b * (d * i - f * g) + c * (d * h - e * g);

        private static readonly System.Collections.Generic.Dictionary<int, float> UniformScales =
            new System.Collections.Generic.Dictionary<int, float>();

        /// <summary>Gezegenin bütün hücrelerinde binmeden sığan ortak düzenli beşgen boyu (boy başına önbellekli).</summary>
        public static float RegularScaleFor(CellLayout layout)
        {
            int key = layout.Planet.Size;
            lock (UniformScales)
            {
                if (!UniformScales.TryGetValue(key, out float scale))
                {
                    scale = float.MaxValue;
                    for (int i = 0; i < layout.Planet.CellCount; i++)
                    {
                        Vector2[] c = LocalCorners(layout, new CellCoord(key, i));
                        scale = Mathf.Min(scale, InsideScale(c, BestAngle(c)));
                    }
                    UniformScales.Add(key, scale);
                }
                return scale;
            }
        }

        private static Vector2[] LocalCorners(CellLayout layout, CellCoord cell)
        {
            var c = new Vector2[N];
            for (int i = 0; i < N; i++)
            {
                var (x, z) = layout.LocalCorner(cell, i);
                c[i] = new Vector2((float)x, (float)z);
            }
            return c;
        }

        // Düzenli köşeleri hücre köşelerine en iyi oturtan dönüş (en küçük kareler, merkezler ortak).
        private static float BestAngle(Vector2[] c)
        {
            float dot = 0f, cross = 0f;
            for (int i = 0; i < N; i++)
            {
                Vector3 r = TileGeometry.CornerBefore(i, 1f);
                dot += r.x * c[i].x + r.z * c[i].y;
                cross += r.x * c[i].y - r.z * c[i].x;
            }
            return Mathf.Atan2(cross, dot);
        }

        // Dönmüş düzenli beşgenin hücre çokgeninin içinde kaldığı en büyük ölçek (köşeleri merkezden ışınla sınırlar).
        private static float InsideScale(Vector2[] c, float angle)
        {
            float cs = Mathf.Cos(angle), sn = Mathf.Sin(angle);
            float best = float.MaxValue;
            for (int k = 0; k < N; k++)
            {
                Vector3 r = TileGeometry.CornerBefore(k, 1f);
                var f = new Vector2(cs * r.x - sn * r.z, sn * r.x + cs * r.z);
                for (int j = 0; j < N; j++)
                {
                    Vector2 a = c[j], e = c[(j + 1) % N] - a;
                    float den = f.x * e.y - f.y * e.x;
                    if (Mathf.Abs(den) < 1e-6f)
                    {
                        continue;
                    }
                    float u = (a.x * e.y - a.y * e.x) / den;
                    float v = (a.x * f.y - a.y * f.x) / den;
                    if (u > 0f && v >= -1e-4f && v <= 1f + 1e-4f)
                    {
                        best = Mathf.Min(best, u);
                    }
                }
            }
            return best == float.MaxValue ? 1f : best;
        }

        /// <summary>
        /// Beş köşe ve beş kıvrım noktasından (kenar i: köşe i → orta i → köşe i + 1) şekil. Kenarlar iki parçalıdır;
        /// kapı orta noktadır. Şekil içbükey olabilir ama merkezden bakınca yıldız biçimli olmalı: her parça merkezi
        /// sağında bırakır (saat yönü). Değilse ArgumentException.
        /// </summary>
        public static CellShape FromOutline(Vector3[] corners, Vector3[] mids)
        {
            if (corners == null || corners.Length != N || mids == null || mids.Length != N)
            {
                throw new ArgumentException("Beş köşe ve beş orta nokta gerekir.");
            }
            var c = new Vector3[N];
            var m = new Vector3[N];
            for (int i = 0; i < N; i++)
            {
                c[i] = new Vector3(corners[i].x, 0f, corners[i].z);
                m[i] = new Vector3(mids[i].x, 0f, mids[i].z);
            }
            for (int i = 0; i < N; i++)
            {
                if (Cross(c[i], m[i]) >= 0f || Cross(m[i], c[(i + 1) % N]) >= 0f)
                {
                    throw new ArgumentException("Şekil merkezden bakınca saat yönünde yıldız biçimli olmalı (kenar " + i + ").");
                }
            }
            return new CellShape(c, m, (Vector3[])m.Clone());
        }

        /// <summary>
        /// Beş köşeden (saat yönünde, köşe i = kenar i'nin önceki köşesi) şekil. Çokgen dışbükey olmalı ve merkezi
        /// içermeli; değilse ArgumentException.
        /// </summary>
        public static CellShape FromCorners(Vector3[] corners)
        {
            if (corners == null || corners.Length != N)
            {
                throw new ArgumentException("Beş köşe gerekir.", nameof(corners));
            }
            var copy = new Vector3[N];
            var ports = new Vector3[N];
            for (int i = 0; i < N; i++)
            {
                copy[i] = new Vector3(corners[i].x, 0f, corners[i].z);
            }
            for (int i = 0; i < N; i++)
            {
                Vector3 a = copy[i];
                Vector3 b = copy[(i + 1) % N];
                Vector3 c = copy[(i + 2) % N];
                if (Cross(b - a, c - b) >= 0f)
                {
                    throw new ArgumentException("Şekil dışbükey ve saat yönünde olmalı (köşe " + (i + 1) % N + ").", nameof(corners));
                }
                if (Cross(b - a, -a) >= 0f)
                {
                    throw new ArgumentException("Merkez şeklin içinde olmalı (kenar " + i + ").", nameof(corners));
                }
                ports[i] = (a + b) * 0.5f;
            }
            return new CellShape(copy, null, ports);
        }

        /// <summary>Beş köşeyi verilen diziye yazar (köşe i = kenar i'nin önceki köşesi).</summary>
        public void CopyCorners(Vector3[] into)
        {
            if (into == null || into.Length < N)
            {
                throw new ArgumentException("En az beş elemanlı dizi gerekir.", nameof(into));
            }
            for (int i = 0; i < N; i++)
            {
                into[i] = CornerBefore(i);
            }
        }

        /// <summary>Şekil hücrenin düzenli beşgeni mi.</summary>
        public bool IsRegular => _corners == null;

        /// <summary>Kenar i'nin, bir önceki kenarla paylaştığı köşe.</summary>
        public Vector3 CornerBefore(int edgeIndex)
        {
            ValidateIndex(edgeIndex);
            return IsRegular ? TileGeometry.Rotate(TileGeometry.CornerBefore(edgeIndex, RadiusOrDefault), _k) : _corners[edgeIndex];
        }

        /// <summary>Kenar i'nin, bir sonraki kenarla paylaştığı köşe.</summary>
        public Vector3 CornerAfter(int edgeIndex)
        {
            ValidateIndex(edgeIndex);
            return IsRegular ? TileGeometry.Rotate(TileGeometry.CornerAfter(edgeIndex, RadiusOrDefault), _k) : _corners[(edgeIndex + 1) % N];
        }

        /// <summary>Kenarlar kıvrımlı mı (her kenar köşe → orta → köşe, iki parça).</summary>
        public bool IsBent => _mids != null;

        /// <summary>Bir kenarın sınır noktası sayısı: düz kenarda 2 (iki köşe), kıvrımlı kenarda 3 (köşe, orta, köşe).</summary>
        public int EdgePointCount => _mids == null ? 2 : 3;

        /// <summary>
        /// Kenar i'nin k. sınır noktası, saat yönünde: 0 önceki köşe, son nokta sonraki köşe, kıvrımlı kenarda 1 orta
        /// nokta. Çizimler kenarı ardışık noktalar arasındaki parçalarla kurar.
        /// </summary>
        public Vector3 EdgePoint(int edgeIndex, int k)
        {
            ValidateIndex(edgeIndex);
            if (k < 0 || k >= EdgePointCount)
            {
                throw new ArgumentOutOfRangeException(nameof(k), k, "Kenar noktası indeksi geçersiz.");
            }
            if (k == 0)
            {
                return CornerBefore(edgeIndex);
            }
            return k == EdgePointCount - 1 ? CornerAfter(edgeIndex) : _mids[edgeIndex];
        }

        /// <summary>Kenar i boyunca t (0 önceki köşe, 1 sonraki köşe) konumundaki nokta; kıvrımlı kenarda orta 0,5'tedir.</summary>
        public Vector3 PointAlongEdge(int edgeIndex, float t)
        {
            if (!IsBent)
            {
                return Vector3.Lerp(CornerBefore(edgeIndex), CornerAfter(edgeIndex), t);
            }
            ValidateIndex(edgeIndex);
            return t < 0.5f
                ? Vector3.Lerp(_corners[edgeIndex], _mids[edgeIndex], t * 2f)
                : Vector3.Lerp(_mids[edgeIndex], _corners[(edgeIndex + 1) % N], t * 2f - 1f);
        }

        /// <summary>Kenar i'nin kapısı: hattın kenara ulaştığı nokta.</summary>
        public Vector3 Port(int edgeIndex)
        {
            ValidateIndex(edgeIndex);
            return IsRegular
                ? TileGeometry.Rotate(TileGeometry.EdgeMid(edgeIndex, RadiusOrDefault), _k)
                : _ports[edgeIndex];
        }

        /// <summary>Merkezden kenar i'nin kapısına birim yön.</summary>
        public Vector3 PortDirection(int edgeIndex)
        {
            return Port(edgeIndex).normalized;
        }

        /// <summary>Merkezden kenar i'nin kapısına uzaklık.</summary>
        public float PortDistance(int edgeIndex)
        {
            return Port(edgeIndex).magnitude;
        }

        /// <summary>Merkezden kenar i'nin doğrusuna (dik) uzaklık.</summary>
        public float EdgeApothem(int edgeIndex)
        {
            if (IsRegular)
            {
                return TileGeometry.Apothem(edgeIndex, RadiusOrDefault);
            }
            Vector3 a = CornerBefore(edgeIndex);
            Vector3 b = CornerAfter(edgeIndex);
            if (IsBent)
            {
                // Kıvrımlı kenar: iki parçaya en kısa uzaklık (içe kıvrılan kenarda orta nokta en yakındır).
                Vector3 m = _mids[edgeIndex];
                return Mathf.Min(SegmentDistance(Vector3.zero, a, m), SegmentDistance(Vector3.zero, m, b));
            }
            Vector3 edge = b - a;
            return Mathf.Abs(Cross(edge, -a)) / edge.magnitude;
        }

        private static float SegmentDistance(Vector3 p, Vector3 a, Vector3 b)
        {
            Vector3 ab = b - a;
            float t = Mathf.Clamp01(Vector3.Dot(p - a, ab) / Vector3.Dot(ab, ab));
            return (p - (a + ab * t)).magnitude;
        }

        /// <summary>Şeklin iç teğet çemberinin (merkezli) yarıçapı: en kısa kenar uzaklığı.</summary>
        public float MinApothem
        {
            get
            {
                float min = float.MaxValue;
                for (int i = 0; i < N; i++)
                {
                    min = Mathf.Min(min, EdgeApothem(i));
                }
                return min;
            }
        }

        /// <summary>Dilim i'nin (merkez, köşe önce, köşe sonra üçgeni) iç teğet çemberinin merkezi.</summary>
        public Vector3 SliceAnchor(int edgeIndex)
        {
            if (IsRegular)
            {
                return TileGeometry.Rotate(TileGeometry.SliceAnchor(edgeIndex, RadiusOrDefault), _k);
            }
            Vector3 a = CornerBefore(edgeIndex);
            Vector3 b = CornerAfter(edgeIndex);
            float la = (b - Vector3.zero).magnitude; // a'nın karşısındaki kenar (merkez–b)
            float lb = a.magnitude;                  // b'nin karşısındaki kenar (merkez–a)
            float lo = (b - a).magnitude;            // merkezin karşısındaki kenar
            return (a * la + b * lb) / (la + lb + lo);
        }

        /// <summary>Dilim i'nin iç teğet çemberinin yarıçapı.</summary>
        public float SliceInradius(int edgeIndex)
        {
            if (IsRegular)
            {
                return TileGeometry.SliceInradius(edgeIndex, RadiusOrDefault);
            }
            Vector3 a = CornerBefore(edgeIndex);
            Vector3 b = CornerAfter(edgeIndex);
            float area2 = Mathf.Abs(Cross(a, b));
            float perimeter = a.magnitude + b.magnitude + (b - a).magnitude;
            float inradius = area2 / perimeter;
            if (IsBent)
            {
                // İçe kıvrılan kenar üçgenin dış kenarından içeri girer: çember iki parçaya da değmesin.
                Vector3 anchor = SliceAnchor(edgeIndex);
                Vector3 m = _mids[edgeIndex];
                inradius = Mathf.Min(inradius, Mathf.Min(SegmentDistance(anchor, a, m), SegmentDistance(anchor, m, b)));
            }
            return inradius;
        }

        /// <summary>
        /// Karolar arası boşluk açılmış şekil: <c>WithRadius(1 − boşluk)</c>. Düzenli şekil merkeze (1 − boşluk) ile
        /// ölçeklenir (bugünkü görünüm); organik şekilde her kenar, düzenli şekildeki karşılığıyla aynı uzaklıkta
        /// (boşluk · ortalama kenar uzaklığı) normali boyunca içe ötelenir, köşeler ötelenmiş kenarların kesişimidir. Boşluksuz (boyut 1)
        /// şekle bir kez uygulanır; art arda çağrı düzenli ve organik şekilde farklı sonuç verir. Sonuç dışbükey
        /// kalmazsa InvalidOperationException.
        /// </summary>
        public CellShape Inset(float gap)
        {
            if (float.IsNaN(gap) || gap < 0f || gap >= 0.5f)
            {
                throw new ArgumentOutOfRangeException(nameof(gap), gap, "Boşluk 0 ile 0,5 arasında olmalı.");
            }
            return WithRadius(1f - gap);
        }

        /// <summary>
        /// Düzenli beşgende "köşe yarıçapı r" ölçeklemesinin karşılığı: düzenli şekil r ile ölçeklenir; organik şekilde
        /// her kenar (1 − r) · ortalama kenar uzaklığı kadar normali boyunca ötelenir (r &lt; 1 içe, r &gt; 1 dışa). Halka, ışıldama ve enerji
        /// zikzağı bununla organik hücreye uyar. r, 0,5 ile 1,5 arasında olmalı.
        /// </summary>
        public CellShape WithRadius(float radius)
        {
            if (float.IsNaN(radius) || radius <= 0.5f || radius >= 1.5f)
            {
                throw new ArgumentOutOfRangeException(nameof(radius), radius, "Yarıçap 0,5 ile 1,5 arasında olmalı.");
            }
            if (IsRegular)
            {
                return new CellShape(RadiusOrDefault * radius, _k);
            }
            if (radius == 1f)
            {
                return this;
            }

            float distance = (1f - radius) * TileGeometry.MeanApothem; // pozitif: içe
            if (IsBent)
            {
                // Uç ayarlarda (en büyük titreme + kıvrım, dar köşe) yarım parça ötelemeye yetmeyebilir: o zaman çökmek
                // yerine kıvrımsız şekil ötelenir (konsey, Organik-3). Varsayılan ayarlarda hiç olmaz (test).
                return TryOffsetOutline(distance, out CellShape bent) ? bent : Straightened().WithRadius(radius);
            }
            var normals = new Vector3[N];
            for (int i = 0; i < N; i++)
            {
                Vector3 edge = (_corners[(i + 1) % N] - _corners[i]).normalized;
                normals[i] = new Vector3(-edge.z, 0f, edge.x); // saat yönünde çokgende dışa bakan normal
            }
            var corners = new Vector3[N];
            var ports = new Vector3[N];
            for (int i = 0; i < N; i++)
            {
                int previous = (i + N - 1) % N;
                // Köşe i, kenar i − 1 ile kenar i'nin ortak köşesi; iki ötelenmiş doğrunun kesişimi:
                // c + t, nᵢ₋₁·t = −d ve nᵢ·t = −d.
                Vector3 n1 = normals[previous];
                Vector3 n2 = normals[i];
                float det = n1.x * n2.z - n1.z * n2.x;
                float tx = (-distance * n2.z + distance * n1.z) / det;
                float tz = (-n1.x * distance + n2.x * distance) / det;
                corners[i] = _corners[i] + new Vector3(tx, 0f, tz);
                ports[i] = _ports[i] - normals[i] * distance;
            }
            for (int i = 0; i < N; i++)
            {
                Vector3 a = corners[i];
                Vector3 b = corners[(i + 1) % N];
                if (Cross(b - a, corners[(i + 2) % N] - b) >= 0f || Cross(b - a, -a) >= 0f
                    || Vector3.Dot(b - a, _corners[(i + 1) % N] - _corners[i]) <= 0f)
                {
                    throw new InvalidOperationException("Öteleme şekle göre çok büyük: ötelenen şekil bozuldu.");
                }
            }
            return new CellShape(corners, null, ports);
        }

        // Kıvrımlı şekil: 10 parçanın her biri kendi normali boyunca ötelenir. İki parçanın buluştuğu nokta
        // v − d·(n₁ + n₂)/(1 + n₁·n₂) (iki ötelenmiş doğrunun kesişimi; parçalar paralelse v − d·n).
        /// <summary>
        /// Kıvrımlı şeklin ötelemesi geri düşüşsüz denenir (testler için): ötelenen şekil bozulursa false. Kıvrımsız
        /// şekilde <see cref="WithRadius"/> ile aynıdır.
        /// </summary>
        public bool TryWithRadius(float radius, out CellShape shape)
        {
            if (!IsBent || radius == 1f)
            {
                shape = WithRadius(radius);
                return true;
            }
            if (float.IsNaN(radius) || radius <= 0.5f || radius >= 1.5f)
            {
                throw new ArgumentOutOfRangeException(nameof(radius), radius, "Yarıçap 0,5 ile 1,5 arasında olmalı.");
            }
            return TryOffsetOutline((1f - radius) * TileGeometry.MeanApothem, out shape);
        }

        // Aynı köşelerle kıvrımsız şekil (kapılar kenar ortasında).
        private CellShape Straightened()
        {
            return FromCorners(_corners);
        }

        private bool TryOffsetOutline(float distance, out CellShape result)
        {
            result = default;
            const int count = 2 * N;
            var points = new Vector3[count];
            for (int i = 0; i < N; i++)
            {
                points[2 * i] = _corners[i];
                points[2 * i + 1] = _mids[i];
            }
            var normals = new Vector3[count];
            for (int k = 0; k < count; k++)
            {
                Vector3 edge = (points[(k + 1) % count] - points[k]).normalized;
                normals[k] = new Vector3(-edge.z, 0f, edge.x); // saat yönünde çokgende dışa bakan normal
            }
            var moved = new Vector3[count];
            for (int k = 0; k < count; k++)
            {
                Vector3 n1 = normals[(k + count - 1) % count];
                Vector3 n2 = normals[k];
                moved[k] = points[k] - (n1 + n2) * (distance / (1f + Vector3.Dot(n1, n2)));
            }
            var corners = new Vector3[N];
            var mids = new Vector3[N];
            for (int k = 0; k < count; k++)
            {
                Vector3 a = moved[k];
                Vector3 b = moved[(k + 1) % count];
                if (Cross(a, b) >= 0f || Vector3.Dot(b - a, points[(k + 1) % count] - points[k]) <= 0f)
                {
                    return false; // öteleme şekle göre çok büyük
                }
                if (k % 2 == 0)
                {
                    corners[k / 2] = a;
                }
                else
                {
                    mids[k / 2] = a;
                }
            }
            result = new CellShape(corners, mids, (Vector3[])mids.Clone());
            return true;
        }

        private float RadiusOrDefault => _radius > 0f ? _radius : 1f;

        private static float Cross(Vector3 a, Vector3 b) => a.x * b.z - a.z * b.x;

        private static void ValidateIndex(int edgeIndex)
        {
            if (edgeIndex < 0 || edgeIndex >= N)
            {
                throw new ArgumentOutOfRangeException(nameof(edgeIndex), edgeIndex, "Kenar indeksi 0 ile 4 arasında olmalı.");
            }
        }
    }
}
