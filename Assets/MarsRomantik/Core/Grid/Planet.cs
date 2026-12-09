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
    /// Konumlar birim küre üzerindedir: küpten küreye tanjant bükümüyle taşınır, sonra her beşgen düzlemsel Kahire
    /// biçimine doğru gevşetilir. Hesap deterministiktir ve boy başına bir kez yapılıp önbelleğe alınır.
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

        /// <summary>Hücre sayısı (24·N²; küçük gezegende 18).</summary>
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

        /// <summary>Küçük gezegenin boyu (Globle 1): küp değil üçgen prizma tabanlı, <see cref="SmallCellCount"/> hücre.</summary>
        public const int SmallSize = 1;

        /// <summary>Küçük gezegenin hücre sayısı (2 üçgen × 3 + 3 kare × 4; önce küp, 24 hücre).</summary>
        public const int SmallCellCount = 18;

        /// <summary>Hücrenin kenarının karşısındaki komşu hücrenin indeksi.</summary>
        public int Neighbor(int index, int edge) => _adjacency[index][edge];

        /// <summary>Hücrenin i. köşesinin birim küre üzerindeki konumu (köşe i, kenar i'nin başı).</summary>
        public Vec3 Corner(int index, int corner) => _vertices[_corners[index][corner]];

        /// <summary>Köşenin gezegendeki kimliği (aynı köşeyi paylaşan hücreler aynı sayıyı görür).</summary>
        public int CornerId(int index, int corner) => _corners[index][corner];

        /// <summary>Hücrenin köşelerinin ortalaması (birim kürenin biraz içinde).</summary>
        public Vec3 Center(int index) => _centers[index];

        /// <summary>Hücrenin dışa bakan birim normali (merkezin yönü).</summary>
        public Vec3 Normal(int index) => _centers[index].Normalized;

        private Planet(int n)
        {
            Size = n;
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
                // Küçük gezegen (Ege, 2026-12-09: "ilk gezegeni biraz küçültelim"): küp yerine eşkenar üçgen prizma; gyro
                // dönüşümü n-genden n beşgen çıkarır: 2 üçgen × 3 + 3 kare × 4 = 18 hücre. Kenar etiketleri ve karşı kenar
                // tablosu küptekiyle aynı (her beşgenin köşeleri: kenar noktaları, yüz köşesi, yüz merkezi).
                double h = Math.Sqrt(3) / 2; // kenarlar eşit: üçgen kenarı √3 = prizma boyu 2h
                var top = new int[3];
                var bottom = new int[3];
                for (int k = 0; k < 3; k++)
                {
                    double angle = Math.PI / 2 + k * 2 * Math.PI / 3;
                    top[k] = Vert(new Vec3(Math.Cos(angle), h, Math.Sin(angle)));
                    bottom[k] = Vert(new Vec3(Math.Cos(angle), -h, Math.Sin(angle)));
                }
                quads.Add(new[] { top[2], top[1], top[0] });
                quads.Add(new[] { bottom[0], bottom[1], bottom[2] });
                for (int k = 0; k < 3; k++)
                {
                    int next = (k + 1) % 3;
                    quads.Add(new[] { bottom[k], top[k], top[next], bottom[next] });
                }
                OrientOutward(quads, cube);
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
            // Küpten küreye tanjant bükümü (alanları eşitler), sonra birim boy.
            _vertices = new Vec3[cube.Count];
            for (int i = 0; i < cube.Count; i++)
            {
                Vec3 p = cube[i];
                _vertices[i] = n == SmallSize ? p.Normalized // prizma: düz izdüşüm (büküm küpe özgü)
                    : new Vec3(Math.Tan(p.X * Math.PI / 4), Math.Tan(p.Y * Math.PI / 4), Math.Tan(p.Z * Math.PI / 4)).Normalized;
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
            Relax(_corners, _vertices, 2000, n == SmallSize ? FlatPull : 0.0);
            _centers = new Vec3[_corners.Length];
            for (int t = 0; t < _corners.Length; t++)
            {
                Vec3 sum = default;
                foreach (int v in _corners[t])
                {
                    sum = sum + _vertices[v];
                }
                _centers[t] = sum * 0.2;
            }
        }

        // Yüzün köşelerini dışarıdan bakınca saat yönünün tersine (sağ el) çevirir: küp yüzleriyle aynı yön.
        private static void OrientOutward(List<int[]> faces, List<Vec3> points)
        {
            foreach (int[] face in faces)
            {
                Vec3 center = default;
                foreach (int corner in face)
                {
                    center = center + points[corner];
                }
                Vec3 normal = Vec3.Cross(points[face[1]] - points[face[0]], points[face[2]] - points[face[1]]);
                if (Vec3.Dot(normal, center) < 0)
                {
                    Array.Reverse(face);
                }
            }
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

        // Her beşgenin köşe çiftleri arasında yay (kenarlar ve köşegenler): biçim düzlemsel Kahire'ye yaklaşır.
        // Küçük gezegende düzlemsellik çekişinin ağırlığı (yaylara göre). Az hücrede kavis büyük; çekiş olmadan köşeler
        // hücre düzleminden kenarın %17'si kadar sapar ve kalın karo komşusuna biner.
        private const double FlatPull = 1.5;

        // Hücre düzlemsel olsun: köşeler hücre ekseninden aynı açıda dursun (küre üzerinde küçük çember = düzlem).
        // Eksene fazla yakın köşe dışa, uzak köşe içe itilir.
        private static void Flatten(int[][] cells, Vec3[] v, Vec3[] acc, int[] count, double weight)
        {
            foreach (int[] p in cells)
            {
                Vec3 axis = default;
                foreach (int corner in p)
                {
                    axis = axis + v[corner];
                }
                axis = axis.Normalized;
                double mean = 0;
                foreach (int corner in p)
                {
                    mean += Vec3.Dot(v[corner], axis);
                }
                mean /= p.Length;
                foreach (int corner in p)
                {
                    Vec3 inward = axis - v[corner] * Vec3.Dot(axis, v[corner]);
                    double length = inward.Length;
                    if (length < 1e-9)
                    {
                        continue;
                    }
                    double excess = Vec3.Dot(v[corner], axis) - mean;
                    acc[corner] = acc[corner] - inward * (weight * excess / (length * length));
                }
            }
        }

        private static void Relax(int[][] cells, Vec3[] v, int iterations, double flatten = 0.0)
        {
            double[,] rest = TargetDistances();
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
                if (flatten > 0.0)
                {
                    Flatten(cells, v, acc, count, flatten);
                }
                for (int i = 0; i < v.Length; i++)
                {
                    v[i] = (v[i] + acc[i] * (2.0 / Math.Max(1, count[i]))).Normalized;
                }
            }
        }
    }
}
