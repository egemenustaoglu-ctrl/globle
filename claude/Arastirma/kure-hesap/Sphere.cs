// Küre üzerinde Kahire beşgenleri: N×N bölünmüş küpün "gyro" dönüşümü (snub küre ailesinin duali).
// Her kare yüz 4 beşgene ayrılır: toplam 24·N² beşgen. N=1 beşgen ikositetrahedrondur (24 yüz).
// Beşgenin köşe sırası oyundaki gibi: kenar 0 kısa taban, sonra 1..4; karşı kenar tablosu 0↔0, 1↔2, 3↔4.
// Konumlar küpten küreye tanjant bükümüyle taşınır, sonra her beşgen düzlemsel Kahire biçimine doğru gevşetilir.
using System.Globalization;
using System.Text;

sealed class SphereGrid
{
    public int N;
    public List<double[]> V = new();     // birim küre üzerindeki köşeler
    public List<int[]> P = new();        // beşgen başına 5 köşe indisi
    public int[][] Adj;                  // beşgen başına 5 komşu
    public int[][] Back;                 // komşunun bize bakan kenarı
    public int Cells => P.Count;

    public static SphereGrid Build(int n, int relaxIterations = 3000)
    {
        var g = new SphereGrid { N = n };
        var cube = new List<double[]>();                       // küp uzayında köşeler (bükümden önce)
        var index = new Dictionary<(long, long, long), int>();
        int Vert(double[] p)
        {
            var k = ((long)Math.Round(p[0] * 3000), (long)Math.Round(p[1] * 3000), (long)Math.Round(p[2] * 3000));
            if (!index.TryGetValue(k, out int i)) { i = cube.Count; cube.Add(p); index[k] = i; }
            return i;
        }
        // Yüzler: normal ve iki teğet eksen, a × b = normal (dışarıdan bakınca saat yönünün tersi).
        var faces = new (double[] nrm, double[] a, double[] b)[]
        {
            (new double[] { 1, 0, 0 }, new double[] { 0, 1, 0 }, new double[] { 0, 0, 1 }),
            (new double[] { -1, 0, 0 }, new double[] { 0, 0, 1 }, new double[] { 0, 1, 0 }),
            (new double[] { 0, 1, 0 }, new double[] { 0, 0, 1 }, new double[] { 1, 0, 0 }),
            (new double[] { 0, -1, 0 }, new double[] { 1, 0, 0 }, new double[] { 0, 0, 1 }),
            (new double[] { 0, 0, 1 }, new double[] { 1, 0, 0 }, new double[] { 0, 1, 0 }),
            (new double[] { 0, 0, -1 }, new double[] { 0, 1, 0 }, new double[] { 1, 0, 0 }),
        };
        double[] At((double[] nrm, double[] a, double[] b) f, int i, int j)
        {
            double s = -1 + 2.0 * i / n, t = -1 + 2.0 * j / n;
            return new[] { f.nrm[0] + s * f.a[0] + t * f.b[0], f.nrm[1] + s * f.a[1] + t * f.b[1], f.nrm[2] + s * f.a[2] + t * f.b[2] };
        }
        var quads = new List<int[]>();
        foreach (var f in faces)
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    quads.Add(new[] { Vert(At(f, i, j)), Vert(At(f, i + 1, j)), Vert(At(f, i + 1, j + 1)), Vert(At(f, i, j + 1)) });

        // Gyro: kenar üstü noktalar P(a,b) = a + (b−a)/3 (a'ya yakın), yüz merkezi.
        var edgePoint = new Dictionary<(int, int), int>();
        int EP(int a, int b)
        {
            if (!edgePoint.TryGetValue((a, b), out int i))
            {
                var pa = cube[a]; var pb = cube[b];
                i = Vert(new[] { pa[0] + (pb[0] - pa[0]) / 3, pa[1] + (pb[1] - pa[1]) / 3, pa[2] + (pb[2] - pa[2]) / 3 });
                edgePoint[(a, b)] = i;
            }
            return i;
        }
        foreach (var q in quads)
        {
            var c = new double[3];
            foreach (int v in q) for (int d = 0; d < 3; d++) c[d] += cube[v][d] / 4;
            int ci = Vert(c);
            for (int k = 0; k < 4; k++)
            {
                int u = q[(k + 3) % 4], v = q[k], w = q[(k + 1) % 4];
                // Kenarlar: 0 taban P(u,v)→P(v,u); 1 P(v,u)→v; 2 v→P(v,w); 3 P(v,w)→merkez; 4 merkez→P(u,v).
                g.P.Add(new[] { EP(u, v), EP(v, u), v, EP(v, w), ci });
            }
        }

        // Küpten küreye: tanjant bükümü (alanları eşitler), sonra birim boya.
        foreach (var p in cube)
        {
            var w = p.Select(x => Math.Tan(x * Math.PI / 4)).ToArray();
            g.V.Add(Norm(w));
        }

        g.BuildAdjacency();
        g.Relax(relaxIterations);
        return g;
    }

    void BuildAdjacency()
    {
        var byEdge = new Dictionary<(int, int), List<(int cell, int edge)>>();
        for (int t = 0; t < P.Count; t++)
            for (int e = 0; e < 5; e++)
            {
                int a = P[t][e], b = P[t][(e + 1) % 5];
                var k = a < b ? (a, b) : (b, a);
                if (!byEdge.TryGetValue(k, out var l)) byEdge[k] = l = new();
                l.Add((t, e));
            }
        Adj = P.Select(_ => new int[5]).ToArray();
        Back = P.Select(_ => new int[5]).ToArray();
        foreach (var l in byEdge.Values)
        {
            if (l.Count != 2) throw new Exception($"Kenarı {l.Count} beşgen paylaşıyor");
            Adj[l[0].cell][l[0].edge] = l[1].cell; Back[l[0].cell][l[0].edge] = l[1].edge;
            Adj[l[1].cell][l[1].edge] = l[0].cell; Back[l[1].cell][l[1].edge] = l[0].edge;
        }
    }

    // Düzlemsel Kahire beşgeni (kar kare duali): açılar 120,120,90,120,90; taban/uzun = √3 − 1.
    static readonly double[][] Target = MakeTarget();
    static double[][] MakeTarget()
    {
        double b = (Math.Sqrt(3) - 1) / 2, c = Math.Sqrt(3) / 2, h = c + 0.5;
        return new[] { new[] { -b, 0.0 }, new[] { b, 0.0 }, new[] { c, c }, new[] { 0.0, h }, new[] { -c, c } };
    }

    void Relax(int iterations)
    {
        var rest = new double[5, 5];
        for (int i = 0; i < 5; i++)
            for (int j = 0; j < 5; j++)
                rest[i, j] = Math.Sqrt(Math.Pow(Target[i][0] - Target[j][0], 2) + Math.Pow(Target[i][1] - Target[j][1], 2));
        var acc = V.Select(_ => new double[3]).ToArray();
        var cnt = new int[V.Count];
        for (int it = 0; it < iterations; it++)
        {
            // Ölçek: bütün yayların en küçük kareler uyumu.
            double num = 0, den = 0;
            foreach (var p in P)
                for (int i = 0; i < 5; i++)
                    for (int j = i + 1; j < 5; j++) { num += Dist(V[p[i]], V[p[j]]) * rest[i, j]; den += rest[i, j] * rest[i, j]; }
            double s = num / den;
            foreach (var a in acc) Array.Clear(a);
            Array.Clear(cnt);
            foreach (var p in P)
                for (int i = 0; i < 5; i++)
                    for (int j = i + 1; j < 5; j++)
                    {
                        var a = V[p[i]]; var b = V[p[j]];
                        double len = Dist(a, b), want = s * rest[i, j];
                        double k = (len - want) / len * 0.5;
                        for (int d = 0; d < 3; d++)
                        {
                            double m = (b[d] - a[d]) * k;
                            acc[p[i]][d] += m; acc[p[j]][d] -= m;
                        }
                        cnt[p[i]]++; cnt[p[j]]++;
                    }
            for (int v = 0; v < V.Count; v++)
            {
                var x = V[v];
                double step = 2.0 / Math.Max(1, cnt[v]);
                V[v] = Norm(new[] { x[0] + acc[v][0] * step, x[1] + acc[v][1] * step, x[2] + acc[v][2] * step });
            }
        }
    }

    // ---- Denetim ----
    public string Report()
    {
        var sb = new StringBuilder();
        int faces = P.Count, verts = V.Count, edges = faces * 5 / 2;
        sb.AppendLine($"N={N}: {faces} beşgen, {verts} köşe, {edges} kenar, Euler V−E+F = {verts - edges + faces}");
        // Karşı kenar tablosu: 0↔0, 1↔2, 3↔4.
        int[] opp = { 0, 2, 1, 4, 3 };
        int bad = 0;
        for (int t = 0; t < faces; t++) for (int e = 0; e < 5; e++) if (Back[t][e] != opp[e]) bad++;
        sb.AppendLine($"  Karşı kenar tablosuna uymayan: {bad}");
        var deg = new int[verts];
        foreach (var p in P) foreach (int v in p) deg[v]++;
        sb.AppendLine("  Köşe dereceleri: " + string.Join(", ", deg.GroupBy(x => x).OrderBy(x => x.Key).Select(x => $"{x.Key}:{x.Count()}")));
        // Biçim: açı sapması, taban/uzun kenar oranı, alan dağılımı, dışa bakış.
        double[] want = { 120, 120, 90, 120, 90 };
        double worstAngle = 0, sumAngle = 0; int flips = 0;
        var ratios = new List<double>(); var areas = new List<double>(); var longs = new List<double>();
        foreach (var p in P)
        {
            for (int i = 0; i < 5; i++)
            {
                var a = V[p[i]]; var prev = V[p[(i + 4) % 5]]; var next = V[p[(i + 1) % 5]];
                double ang = Angle(Sub(prev, a), Sub(next, a));
                worstAngle = Math.Max(worstAngle, Math.Abs(ang - want[i])); sumAngle += Math.Abs(ang - want[i]);
            }
            double baseLen = Dist(V[p[0]], V[p[1]]);
            var lg = Enumerable.Range(1, 4).Select(i => Dist(V[p[i]], V[p[(i + 1) % 5]])).ToList();
            ratios.Add(baseLen / lg.Average()); longs.AddRange(lg);
            var c = Centroid(p); var nrm = new double[3];
            for (int i = 0; i < 5; i++) { var a = V[p[i]]; var b = V[p[(i + 1) % 5]]; nrm[0] += (a[1] - b[1]) * (a[2] + b[2]); nrm[1] += (a[2] - b[2]) * (a[0] + b[0]); nrm[2] += (a[0] - b[0]) * (a[1] + b[1]); }
            if (Dot(nrm, c) <= 0) flips++;
            areas.Add(Math.Sqrt(Dot(nrm, nrm)) / 2);
        }
        sb.AppendLine($"  Açı sapması: ortalama {sumAngle / (faces * 5):0.0}°, en kötü {worstAngle:0.0}°");
        sb.AppendLine($"  Taban/uzun kenar: ortalama {ratios.Average():0.000} (düzlemde {Math.Sqrt(3) - 1:0.000}), aralık {ratios.Min():0.000}–{ratios.Max():0.000}");
        sb.AppendLine($"  Uzun kenar en kısa/en uzun: {longs.Min() / longs.Max():0.00}; alan en küçük/en büyük: {areas.Min() / areas.Max():0.00}");
        sb.AppendLine($"  İçe dönük beşgen: {flips}");
        return sb.ToString();
    }

    public double[] Centroid(int[] p)
    {
        var c = new double[3];
        foreach (int v in p) for (int d = 0; d < 3; d++) c[d] += V[v][d] / 5;
        return c;
    }

    public string ToJson()
    {
        var inv = CultureInfo.InvariantCulture;
        var sb = new StringBuilder();
        sb.Append("{\"n\":").Append(N).Append(",\"v\":[");
        sb.Append(string.Join(",", V.Select(v => "[" + string.Join(",", v.Select(x => x.ToString("0.#####", inv))) + "]")));
        sb.Append("],\"p\":[").Append(string.Join(",", P.Select(p => "[" + string.Join(",", p) + "]")));
        sb.Append("],\"adj\":[").Append(string.Join(",", Adj.Select(a => "[" + string.Join(",", a) + "]")));
        sb.Append("]}");
        return sb.ToString();
    }

    static double[] Norm(double[] v) { double l = Math.Sqrt(Dot(v, v)); return new[] { v[0] / l, v[1] / l, v[2] / l }; }
    static double Dot(double[] a, double[] b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2];
    static double[] Sub(double[] a, double[] b) => new[] { a[0] - b[0], a[1] - b[1], a[2] - b[2] };
    static double Dist(double[] a, double[] b) { var d = Sub(a, b); return Math.Sqrt(Dot(d, d)); }
    static double Angle(double[] u, double[] v) => Math.Acos(Math.Clamp(Dot(u, v) / Math.Sqrt(Dot(u, u) * Dot(v, v)), -1, 1)) * 180 / Math.PI;
}
