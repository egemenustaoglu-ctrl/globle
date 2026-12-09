using System;
using System.Collections.Generic;

namespace MarsRomantik.Core.Grid
{
    /// <summary>Çekirdeğin üç boyutlu vektörü (Unity tiplerine bağlı kalmasın diye ayrı tip).</summary>
    public readonly struct Vec3
    {
        public readonly double X, Y, Z;

        public Vec3(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public static Vec3 operator +(Vec3 a, Vec3 b) => new Vec3(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        public static Vec3 operator -(Vec3 a, Vec3 b) => new Vec3(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        public static Vec3 operator *(Vec3 a, double s) => new Vec3(a.X * s, a.Y * s, a.Z * s);
        public static double Dot(Vec3 a, Vec3 b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z;
        public static Vec3 Cross(Vec3 a, Vec3 b) => new Vec3(a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X);
        public double Length => Math.Sqrt(X * X + Y * Y + Z * Z);
        public Vec3 Normalized => this * (1.0 / Length);
        public bool IsFinite => !(double.IsNaN(X) || double.IsNaN(Y) || double.IsNaN(Z) || double.IsInfinity(X) || double.IsInfinity(Y) || double.IsInfinity(Z));
        public override string ToString() => FormattableString.Invariant($"({X:0.###}, {Y:0.###}, {Z:0.###})");
    }

    /// <summary>
    /// Kahire beşgenleriyle kaplı gezegen (Ege'nin kararı, 2026-11-19; claude/Arastirma/2026-11-19-kure-prototip.md).
    /// Yüzleri N×N kareye bölünmüş bir küpün "gyro" dönüşümüdür (snub küp ailesinin duali): her kare dört beşgene
    /// ayrılır, toplam 24·N² hücre. Her hücrenin beş komşusu vardır; karşı kenar tablosu düzlemdeki Kahire'yle aynıdır
    /// (0↔0, 1↔2, 3↔4). Köşe sırası dışarıdan bakınca saat yönündedir (Unity'nin sol el düzeninde); kenar i, köşe i'den
    /// köşe i + 1'e gider; kenar 0 kısa tabandır.
    /// <para>
    /// Konumlar gezegenin yüzeyindedir (<see cref="RoundnessFor"/>: küre ile yuvarlatılmış küp arası): küpten tanjant
    /// bükümüyle taşınır, sonra her beşgen yüzeyde kalarak düzlemsel Kahire biçimine doğru gevşetilir. Hesap
    /// deterministiktir ve boy başına bir kez yapılıp önbelleğe alınır.
    /// </para>
    /// </summary>
    public sealed class Planet
    {
        /// <summary>Seçilebilen boylar (küp yüzünün bölünmesi): 2 → 96, 3 → 216, 4 → 384 hücre.</summary>
        public static readonly IReadOnlyList<int> Sizes = new[] { 2, 3, 4 };

        /// <summary>Varsayılan boy (96 hücre).</summary>
        public const int DefaultSize = 2;

        private static readonly Dictionary<int, Planet> Cache = new Dictionary<int, Planet>();
        private static readonly object CacheLock = new object();

        private readonly int[][] _adjacency;
        private readonly int[][] _corners;
        private readonly Vec3[] _vertices;
        private readonly Vec3[] _centers;

        /// <summary>Küp yüzünün bölünmesi (N).</summary>
        public int Size { get; }

        /// <summary>Hücre sayısı (24·N²; küçük gezegende 12).</summary>
        public int CellCount => _adjacency.Length;

        /// <summary>Hücre sayısını veren geçerli boy mu.</summary>
        public static bool IsValidSize(int size) => size >= 1 && size <= 6;

        /// <summary>Boyun gezegeni (önbellekten).</summary>
        public static Planet Get(int size)
        {
            if (!IsValidSize(size))
            {
                throw new ArgumentOutOfRangeException(nameof(size), size, "Gezegen boyu 1 ile 6 arasında olmalı.");
            }
            lock (CacheLock)
            {
                if (!Cache.TryGetValue(size, out Planet planet))
                {
                    planet = new Planet(size);
                    Cache.Add(size, planet);
                }
                return planet;
            }
        }

        /// <summary>Boyun hücre sayısı, gezegeni kurmadan.</summary>
        public static int CellCountFor(int size) => size == SmallSize ? SmallCellCount : 24 * size * size;

        /// <summary>Küçük gezegenin boyu (Globle 1): düzgün onikiyüzlü (dörtyüzlü tabanlı).</summary>
        public const int SmallSize = 1;

        /// <summary>Küçük gezegenin hücre sayısı (4 üçgen × 3; 12 düzgün beşgen).</summary>
        public const int SmallCellCount = 12;

        /// <summary>
        /// Boyun gezegen şekli: |x|^k + |y|^k + |z|^k = 1 yüzeyi; k = 2 küre, k büyüdükçe küpe yaklaşır (Ege, 2026-12-09:
        /// "her gezegen boyutu için ideal gezegen şekli"). Tools/SekilLab taraması (claude/Arastirma/2026-12-09-kup-kure-kahire.md):
        /// k büyüdükçe beşgenler Kahire'ye yaklaşır ama katlanır; karolar hücre düzlemine düz çizildiği için katlanma komşu
        /// karoların köşeleri arasında aralık açar. Seçim: köşe aralığı 96 hücrelik kürenin aralığını (0,065 hücre) aşmayan en
        /// köşeli şekil. Küçük gezegende her hücre bir küp kenarına değdiği için küre kalır; büyük gezegen biraz köşelenir.
        /// </summary>
        public static double RoundnessFor(int size)
        {
            switch (size)
            {
                case 3: return 2.25; // Kahire'den ortalama %7,6 (küre %8,5); köşe aralığı 0,064
                case 4: return 2.5; // %6,8 (küre %8,1); köşe aralığı 0,063
                default: return 2.0; // 12 hücre düzgün onikiyüzlü, 96 hücre %9,4
            }
        }

        /// <summary>Gezegen şeklinin üssü (<see cref="RoundnessFor"/>; 2 küre).</summary>
        public double Roundness { get; }

        /// <summary>Gezegenin merkezden en uzak köşesinin uzaklığı (birim şekilde; kürede 1).</summary>
        public double MaxRadius { get; }

        /// <summary>Hücrelerin toplam alanı (birim şekilde).</summary>
        public double SurfaceArea { get; }

        /// <summary>Yönün gezegen yüzeyindeki noktası (birim şekilde).</summary>
        public Vec3 SurfacePoint(Vec3 direction) => Project(direction, Roundness);

        // Noktayı merkezden geçen ışın boyunca |x|^k + |y|^k + |z|^k = 1 yüzeyine taşır.
        private static Vec3 Project(Vec3 p, double k)
        {
            if (k <= 2.0 + 1e-9)
            {
                return p.Normalized;
            }
            double s = Math.Pow(Math.Pow(Math.Abs(p.X), k) + Math.Pow(Math.Abs(p.Y), k) + Math.Pow(Math.Abs(p.Z), k), 1.0 / k);
            return p * (1.0 / s);
        }

        /// <summary>Hücrenin kenarının karşısındaki komşu hücrenin indeksi.</summary>
        public int Neighbor(int index, int edge) => _adjacency[index][edge];

        /// <summary>Hücrenin i. köşesinin birim küre üzerindeki konumu (köşe i, kenar i'nin başı).</summary>
        public Vec3 Corner(int index, int corner) => _vertices[_corners[index][corner]];

        /// <summary>Köşenin gezegendeki kimliği (aynı köşeyi paylaşan hücreler aynı sayıyı görür).</summary>
        public int CornerId(int index, int corner) => _corners[index][corner];

        /// <summary>Hücrenin köşelerinin ortalaması (birim kürenin biraz içinde).</summary>
        public Vec3 Center(int index) => _centers[index];

        /// <summary>Hücrenin dışa bakan birim normali (beşgenin düzleminin normali; kürede merkezin yönüne çok yakın).</summary>
        public Vec3 Normal(int index) => _normals[index];

        private readonly Vec3[] _normals;

        private Planet(int n)
        {
            Size = n;
            Roundness = RoundnessFor(n);
            var cube = new List<Vec3>();
            var index = new Dictionary<(long, long, long), int>();
            int Vert(Vec3 p)
            {
                var key = ((long)Math.Round(p.X * 3000), (long)Math.Round(p.Y * 3000), (long)Math.Round(p.Z * 3000));
                if (!index.TryGetValue(key, out int i))
                {
                    i = cube.Count;
                    cube.Add(p);
                    index.Add(key, i);
                }
                return i;
            }
            // Yüzler: normal ve iki teğet eksen, a × b = normal (sağ el matematiğinde dışarıdan saat yönünün tersi;
            // Unity'nin sol el düzeninde ekranda saat yönü).
            var faces = new[]
            {
                (new Vec3(1, 0, 0), new Vec3(0, 1, 0), new Vec3(0, 0, 1)),
                (new Vec3(-1, 0, 0), new Vec3(0, 0, 1), new Vec3(0, 1, 0)),
                (new Vec3(0, 1, 0), new Vec3(0, 0, 1), new Vec3(1, 0, 0)),
                (new Vec3(0, -1, 0), new Vec3(1, 0, 0), new Vec3(0, 0, 1)),
                (new Vec3(0, 0, 1), new Vec3(1, 0, 0), new Vec3(0, 1, 0)),
                (new Vec3(0, 0, -1), new Vec3(0, 1, 0), new Vec3(1, 0, 0)),
            };
            // Taban çokyüzlünün yüzleri, dışarıdan bakınca saat yönünün tersine (sağ el) sıralı köşeler.
            var quads = new List<int[]>();
            if (n == SmallSize)
            {
                // Küçük gezegen (Ege, 2026-12-09: "ilk gezegeni 12 yüzlüye çevir"): dörtyüzlünün gyro dönüşümü düzgün
                // onikiyüzlüdür; 4 üçgen × 3 = 12 eş düzgün beşgen, bütün köşelerde 3 beşgen buluşur, köşe aralığı yok.
                var tetra = new[] { new Vec3(1, 1, 1), new Vec3(1, -1, -1), new Vec3(-1, 1, -1), new Vec3(-1, -1, 1) };
                for (int skip = 0; skip < 4; skip++)
                {
                    var face = new List<Vec3>();
                    for (int v = 0; v < 4; v++)
                    {
                        if (v != skip)
                        {
                            face.Add(tetra[v]);
                        }
                    }
                    Vec3 mid = (face[0] + face[1] + face[2]) * (1.0 / 3.0);
                    if (Vec3.Dot(Vec3.Cross(face[1] - face[0], face[2] - face[1]), mid) < 0)
                    {
                        face.Reverse();
                    }
                    quads.Add(new[] { Vert(face[0]), Vert(face[1]), Vert(face[2]) });
                }
            }
            else
            {
                foreach (var (nrm, a, b) in faces)
                {
                    for (int i = 0; i < n; i++)
                    {
                        for (int j = 0; j < n; j++)
                        {
                            Vec3 At(int s, int t) => nrm + a * (-1 + 2.0 * s / n) + b * (-1 + 2.0 * t / n);
                            quads.Add(new[] { Vert(At(i, j)), Vert(At(i + 1, j)), Vert(At(i + 1, j + 1)), Vert(At(i, j + 1)) });
                        }
                    }
                }
            }

            // Gyro: kenar üstü noktalar P(a, b) = a + (b − a)/3 (a'ya yakın) ve yüz merkezi.
            var edgePoint = new Dictionary<(int, int), int>();
            int Ep(int a, int b)
            {
                if (!edgePoint.TryGetValue((a, b), out int i))
                {
                    i = Vert(cube[a] + (cube[b] - cube[a]) * (1.0 / 3.0));
                    edgePoint.Add((a, b), i);
                }
                return i;
            }
            var corners = new List<int[]>();
            foreach (int[] q in quads)
            {
                int m = q.Length; // kare (küp) ya da üçgen (prizma tabanı)
                Vec3 c = default;
                foreach (int corner in q)
                {
                    c = c + cube[corner];
                }
                c = c * (1.0 / m);
                int ci = Vert(c);
                for (int k = 0; k < m; k++)
                {
                    int u = q[(k + m - 1) % m], v = q[k], w = q[(k + 1) % m];
                    // Kenar 0 taban P(u,v)→P(v,u); 1 P(v,u)→v; 2 v→P(v,w); 3 P(v,w)→merkez; 4 merkez→P(u,v).
                    corners.Add(new[] { Ep(u, v), Ep(v, u), v, Ep(v, w), ci });
                }
            }
            // Küpten küreye tanjant bükümü (alanları eşitler), sonra gezegenin şekline (kürede birim boy).
            _vertices = new Vec3[cube.Count];
            for (int i = 0; i < cube.Count; i++)
            {
                Vec3 p = cube[i];
                _vertices[i] = n == SmallSize ? Project(p, Roundness) // onikiyüzlü: düz izdüşüm (büküm küpe özgü)
                    : Project(new Vec3(Math.Tan(p.X * Math.PI / 4), Math.Tan(p.Y * Math.PI / 4), Math.Tan(p.Z * Math.PI / 4)), Roundness);
            }

            // Başlangıç hücresi (indeks 0) küp köşesinden uzakta, +X yüzünün ortasına en yakın hücre olsun: küp köşelerinde
            // üç hücre buluşur ve biçim en çok orada bozulur.
            var startDirection = new Vec3(1.0, 0.13, 0.07).Normalized;
            int start = 0;
            double startDot = double.NegativeInfinity;
            for (int t = 0; t < corners.Count; t++)
            {
                Vec3 c = default;
                foreach (int v in corners[t])
                {
                    c = c + _vertices[v];
                }
                double d = Vec3.Dot(c.Normalized, startDirection);
                if (d > startDot)
                {
                    startDot = d;
                    start = t;
                }
            }
            (corners[0], corners[start]) = (corners[start], corners[0]);
            _corners = corners.ToArray();

            _adjacency = BuildAdjacency(_corners);
            Relax(_corners, _vertices, Roundness > 2.0 ? 4000 : 2000, Roundness, n == SmallSize ? RegularDistances() : TargetDistances());
            _centers = new Vec3[_corners.Length];
            _normals = new Vec3[_corners.Length];
            double area = 0;
            for (int t = 0; t < _corners.Length; t++)
            {
                Vec3 sum = default;
                foreach (int v in _corners[t])
                {
                    sum = sum + _vertices[v];
                }
                Vec3 center = sum * 0.2;
                _centers[t] = center;
                Vec3 normal = default;
                for (int e = 0; e < CellEdges.Count; e++)
                {
                    Vec3 cross = Vec3.Cross(_vertices[_corners[t][e]] - center, _vertices[_corners[t][(e + 1) % CellEdges.Count]] - center);
                    normal = normal + cross;
                    area += cross.Length * 0.5;
                }
                _normals[t] = Vec3.Dot(normal, center) < 0 ? (normal * -1.0).Normalized : normal.Normalized;
            }
            SurfaceArea = area;
            double max = 0;
            foreach (Vec3 v in _vertices)
            {
                max = Math.Max(max, v.Length);
            }
            MaxRadius = max;
        }

        private static int[][] BuildAdjacency(int[][] corners)
        {
            var byEdge = new Dictionary<(int, int), List<(int cell, int edge)>>();
            for (int t = 0; t < corners.Length; t++)
            {
                for (int e = 0; e < CellEdges.Count; e++)
                {
                    int a = corners[t][e], b = corners[t][(e + 1) % CellEdges.Count];
                    var key = a < b ? (a, b) : (b, a);
                    if (!byEdge.TryGetValue(key, out var list))
                    {
                        list = new List<(int, int)>(2);
                        byEdge.Add(key, list);
                    }
                    list.Add((t, e));
                }
            }
            var adjacency = new int[corners.Length][];
            for (int t = 0; t < corners.Length; t++)
            {
                adjacency[t] = new int[CellEdges.Count];
            }
            foreach (var list in byEdge.Values)
            {
                if (list.Count != 2 || (int)CellEdges.Opposite((CellEdge)list[0].edge) != list[1].edge)
                {
                    throw new InvalidOperationException("Gezegen ızgarası tutarsız: kenar iki hücre arasında karşı kenar tablosuna uymuyor.");
                }
                adjacency[list[0].cell][list[0].edge] = list[1].cell;
                adjacency[list[1].cell][list[1].edge] = list[0].cell;
            }
            return adjacency;
        }

        // Düzgün beşgen (onikiyüzlünün yüzü): köşeler bir çember üstünde eşit aralıklı.
        private static double[,] RegularDistances()
        {
            var rest = new double[5, 5];
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    rest[i, j] = 2.0 * Math.Sin(Math.PI * Math.Abs(i - j) / 5.0);
                }
            }
            return rest;
        }

        // Düzlemsel Kahire beşgeni (kar kare duali): açılar 120, 120, 90, 120, 90; taban/uzun kenar = √3 − 1.
        private static double[,] TargetDistances()
        {
            double b = (Math.Sqrt(3) - 1) / 2, c = Math.Sqrt(3) / 2, h = c + 0.5;
            double[] x = { -b, b, c, 0, -c };
            double[] y = { 0, 0, c, h, c };
            var rest = new double[5, 5];
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    rest[i, j] = Math.Sqrt((x[i] - x[j]) * (x[i] - x[j]) + (y[i] - y[j]) * (y[i] - y[j]));
                }
            }
            return rest;
        }

        // Her beşgenin köşe çiftleri arasında yay (kenarlar ve köşegenler): biçim düzlemsel Kahire'ye yaklaşır; köşeler
        // her adımda gezegenin yüzeyine (k üssü) geri taşınır.
        private static void Relax(int[][] cells, Vec3[] v, int iterations, double roundness, double[,] rest)
        {

            var acc = new Vec3[v.Length];
            var count = new int[v.Length];
            for (int it = 0; it < iterations; it++)
            {
                double num = 0, den = 0;
                foreach (int[] p in cells)
                {
                    for (int i = 0; i < 5; i++)
                    {
                        for (int j = i + 1; j < 5; j++)
                        {
                            num += (v[p[i]] - v[p[j]]).Length * rest[i, j];
                            den += rest[i, j] * rest[i, j];
                        }
                    }
                }
                double scale = num / den;
                Array.Clear(acc, 0, acc.Length);
                Array.Clear(count, 0, count.Length);
                foreach (int[] p in cells)
                {
                    for (int i = 0; i < 5; i++)
                    {
                        for (int j = i + 1; j < 5; j++)
                        {
                            Vec3 d = v[p[j]] - v[p[i]];
                            double len = d.Length;
                            Vec3 m = d * ((len - scale * rest[i, j]) / len * 0.5);
                            acc[p[i]] = acc[p[i]] + m;
                            acc[p[j]] = acc[p[j]] - m;
                            count[p[i]]++;
                            count[p[j]]++;
                        }
                    }
                }
                for (int i = 0; i < v.Length; i++)
                {
                    v[i] = Project(v[i] + acc[i] * (2.0 / Math.Max(1, count[i])), roundness);
                }
            }
        }
    }
}
