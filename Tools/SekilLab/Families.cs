using System;
using System.Collections.Generic;
using System.Linq;

// Kahire ızgarası aileleri: herhangi bir çok yüzlünün "gyro" dönüşümü. Her n-gen yüz n beşgen verir; köşeleri
// {kenar noktası, kenar noktası, yüz köşesi, kenar noktası, yüz merkezi}. Kusursuz Kahire'ye en yakın beşgenler 4 kenarlı
// yüzlerden ve 4 yüzün buluştuğu köşelerden çıkar; geri kalan köşeler eğriliği taşır.
static class Families
{
    public sealed class Candidate
    {
        public string Name;
        public List<V[]> Faces;
    }

    // Yüzleri (dışarıdan bakınca saat yönünün tersine sıralı köşe konumları) küreye oturmuş Kahire ızgarasına çevirir.
    public static Grid FromFaces(List<V[]> faces, int iterations = 4000)
    {
        var pts = new List<V>();
        var index = new Dictionary<(long, long, long), int>();
        int Vert(V p)
        {
            var key = ((long)Math.Round(p.X * 3000), (long)Math.Round(p.Y * 3000), (long)Math.Round(p.Z * 3000));
            if (!index.TryGetValue(key, out int i)) { i = pts.Count; pts.Add(p); index.Add(key, i); }
            return i;
        }
        var polys = faces.Select(f => f.Select(Vert).ToArray()).ToList();
        var ep = new Dictionary<(int, int), int>();
        int Ep(int a, int b)
        {
            if (!ep.TryGetValue((a, b), out int i)) { i = Vert(pts[a] + (pts[b] - pts[a]) * (1.0 / 3)); ep.Add((a, b), i); }
            return i;
        }
        var cells = new List<int[]>();
        foreach (var q in polys)
        {
            int n = q.Length;
            V c = default; foreach (int x in q) c = c + pts[x];
            int ci = Vert(c * (1.0 / n));
            for (int t = 0; t < n; t++)
            {
                int u = q[(t + n - 1) % n], v = q[t], w = q[(t + 1) % n];
                cells.Add(new[] { Ep(u, v), Ep(v, u), v, Ep(v, w), ci });
            }
        }
        var verts = pts.Select(p => p.N).ToArray();
        var g = new Grid { Verts = verts, Cells = cells.ToArray(), K = 2 };
        g.RelaxPublic(iterations);
        return g;
    }

    static V Ax(int i) => i == 0 ? new V(1, 0, 0) : i == 1 ? new V(0, 1, 0) : new V(0, 0, 1);

    // a × b × c kutu: her eksende o kadar birim kare (kare kenarı 2).
    public static List<V[]> Box(int a, int b, int c)
    {
        int[] e = { a, b, c };
        var faces = new List<V[]>();
        // (normal ekseni, işaret, u ekseni, v ekseni) — u × v = dış normal.
        var sides = new (int n, int s, int u, int v)[] { (0, 1, 1, 2), (0, -1, 2, 1), (1, 1, 2, 0), (1, -1, 0, 2), (2, 1, 0, 1), (2, -1, 1, 0) };
        foreach (var (n, s, u, v) in sides)
            for (int i = 0; i < e[u]; i++)
                for (int j = 0; j < e[v]; j++)
                {
                    V At(int p, int q) => Ax(n) * (s * e[n]) + Ax(u) * (-e[u] + 2.0 * p) + Ax(v) * (-e[v] + 2.0 * q);
                    faces.Add(new[] { At(i, j), At(i + 1, j), At(i + 1, j + 1), At(i, j + 1) });
                }
        return faces;
    }

    // Catmull–Clark adımı: her n-gen n dörtgene bölünür (köşe, kenar ortası, merkez, önceki kenar ortası).
    public static List<V[]> Quadrangulate(List<V[]> faces)
    {
        var result = new List<V[]>();
        foreach (var f in faces)
        {
            int n = f.Length; V c = default; foreach (var p in f) c = c + p; c = c * (1.0 / n);
            for (int i = 0; i < n; i++)
            {
                V mNext = (f[i] + f[(i + 1) % n]) * 0.5, mPrev = (f[i] + f[(i + n - 1) % n]) * 0.5;
                result.Add(new[] { f[i], mNext, c, mPrev });
            }
        }
        return result;
    }

    // Her dörtgeni m × m dörtgene böler (çift doğrusal).
    public static List<V[]> Subdivide(List<V[]> quads, int m)
    {
        if (m == 1) return quads;
        var result = new List<V[]>();
        foreach (var q in quads)
        {
            V At(int s, int t)
            {
                double x = s / (double)m, y = t / (double)m;
                return q[0] * ((1 - x) * (1 - y)) + q[1] * (x * (1 - y)) + q[2] * (x * y) + q[3] * ((1 - x) * y);
            }
            for (int i = 0; i < m; i++) for (int j = 0; j < m; j++) result.Add(new[] { At(i, j), At(i + 1, j), At(i + 1, j + 1), At(i, j + 1) });
        }
        return result;
    }

    // Yüzleri dışarıdan bakınca saat yönünün tersine çevirir.
    public static List<V[]> Outward(List<V[]> faces)
    {
        return faces.Select(f =>
        {
            V c = default; foreach (var p in f) c = c + p;
            V n = V.Cross(f[1] - f[0], f[2] - f[1]);
            return V.Dot(n, c) < 0 ? f.Reverse().ToArray() : f;
        }).ToList();
    }

    public static List<V[]> Prism(int n)
    {
        double h = Math.Sin(Math.PI / n); // kenarlar eşit
        V Top(int i) => new V(Math.Cos(2 * Math.PI * i / n), h, Math.Sin(2 * Math.PI * i / n));
        V Bot(int i) => new V(Math.Cos(2 * Math.PI * i / n), -h, Math.Sin(2 * Math.PI * i / n));
        var f = new List<V[]> { Enumerable.Range(0, n).Select(Top).ToArray(), Enumerable.Range(0, n).Select(Bot).ToArray() };
        for (int i = 0; i < n; i++) f.Add(new[] { Bot(i), Top(i), Top(i + 1), Bot(i + 1) });
        return Outward(f);
    }

    public static List<V[]> Antiprism(int n)
    {
        double h = 0.5;
        V Top(int i) => new V(Math.Cos(2 * Math.PI * i / n), h, Math.Sin(2 * Math.PI * i / n));
        V Bot(int i) => new V(Math.Cos(2 * Math.PI * (i + 0.5) / n), -h, Math.Sin(2 * Math.PI * (i + 0.5) / n));
        var f = new List<V[]> { Enumerable.Range(0, n).Select(Top).ToArray(), Enumerable.Range(0, n).Select(Bot).ToArray() };
        for (int i = 0; i < n; i++) { f.Add(new[] { Top(i), Top(i + 1), Bot(i) }); f.Add(new[] { Bot(i), Top(i + 1), Bot(i + 1) }); }
        return Outward(f);
    }

    // Yamuk yüzlü (trapezohedron): iki kutup, n uçurtma üstte, n altta.
    public static List<V[]> Trapezohedron(int n)
    {
        double h = 0.35;
        V Up = new V(0, 1.2, 0), Down = new V(0, -1.2, 0);
        V R1(int i) => new V(Math.Cos(2 * Math.PI * i / n), h, Math.Sin(2 * Math.PI * i / n));
        V R2(int i) => new V(Math.Cos(2 * Math.PI * (i + 0.5) / n), -h, Math.Sin(2 * Math.PI * (i + 0.5) / n));
        var f = new List<V[]>();
        for (int i = 0; i < n; i++) { f.Add(new[] { Up, R1(i + 1), R2(i), R1(i) }); f.Add(new[] { Down, R2(i - 1), R1(i), R2(i) }); }
        return Outward(f);
    }

    public static List<V[]> Tetrahedron()
    {
        V a = new V(1, 1, 1), b = new V(1, -1, -1), c = new V(-1, 1, -1), d = new V(-1, -1, 1);
        return Outward(new List<V[]> { new[] { a, b, c }, new[] { a, b, d }, new[] { a, c, d }, new[] { b, c, d } });
    }

    public static List<V[]> Octahedron()
    {
        var f = new List<V[]>();
        foreach (int sx in new[] { 1, -1 }) foreach (int sy in new[] { 1, -1 }) foreach (int sz in new[] { 1, -1 })
                    f.Add(new[] { new V(sx, 0, 0), new V(0, sy, 0), new V(0, 0, sz) });
        return Outward(f);
    }

    public static List<V[]> Icosahedron()
    {
        double p = (1 + Math.Sqrt(5)) / 2;
        var v = new List<V>();
        foreach (int s in new[] { 1, -1 }) foreach (int t in new[] { 1, -1 })
            { v.Add(new V(0, s, t * p)); v.Add(new V(s, t * p, 0)); v.Add(new V(t * p, 0, s)); }
        var f = new List<V[]>();
        for (int i = 0; i < 12; i++) for (int j = i + 1; j < 12; j++) for (int k = j + 1; k < 12; k++)
                    if (Near(v[i], v[j]) && Near(v[j], v[k]) && Near(v[i], v[k])) f.Add(new[] { v[i], v[j], v[k] });
        return Outward(f);
        static bool Near(V a, V b) => Math.Abs((a - b).Len - 2) < 1e-6;
    }

    // İkizi (dual): her yüz merkezi bir köşe; her köşe çevresindeki yüzlerin merkezlerinden bir yüz.
    public static List<V[]> Dual(List<V[]> faces)
    {
        var centers = faces.Select(f => { V c = default; foreach (var p in f) c = c + p; return (c * (1.0 / f.Length)).N; }).ToList();
        var verts = faces.SelectMany(f => f).GroupBy(p => ((long)Math.Round(p.X * 1000), (long)Math.Round(p.Y * 1000), (long)Math.Round(p.Z * 1000))).Select(g => g.First()).ToList();
        var result = new List<V[]>();
        foreach (var v in verts)
        {
            var around = new List<V>();
            for (int i = 0; i < faces.Count; i++) if (faces[i].Any(p => (p - v).Len < 1e-6)) around.Add(centers[i]);
            V n = v.N, x = V.Cross(n, Math.Abs(n.X) < 0.9 ? new V(1, 0, 0) : new V(0, 1, 0)).N, y = V.Cross(n, x);
            result.Add(around.OrderBy(c => Math.Atan2(V.Dot(c, y), V.Dot(c, x))).ToArray());
        }
        return Outward(result);
    }

    public static IEnumerable<Candidate> All(int maxCells)
    {
        var list = new List<Candidate>();
        void Add(string name, List<V[]> faces)
        {
            int cells = faces.Sum(f => f.Length);
            if (cells <= maxCells) list.Add(new Candidate { Name = name, Faces = faces });
        }
        // Kutular (dörtgen, kenar oranı serbest).
        for (int a = 1; a <= 5; a++) for (int b = a; b <= 6; b++) for (int c = b; c <= 7; c++)
                    Add($"kutu {a}x{b}x{c}", Box(a, b, c));
        // Doğrudan gyro (yüzler olduğu gibi) ve Catmull–Clark ile dörtgenleştirilmiş + m×m bölünmüş tabanlar.
        var bases = new List<(string, List<V[]>)>
        {
            ("dörtyüzlü", Tetrahedron()), ("sekizyüzlü", Octahedron()), ("yirmiyüzlü", Icosahedron()),
            ("onikiyüzlü", Dual(Icosahedron())), ("küboktahedron", Dual(Quadrangulate(Tetrahedron()))),
        };
        for (int n = 3; n <= 8; n++) { bases.Add(($"{n}-prizma", Prism(n))); bases.Add(($"{n}-antiprizma", Antiprism(n))); }
        for (int n = 3; n <= 8; n++) bases.Add(($"{n}-yamukyüzlü", Trapezohedron(n)));
        foreach (var (name, faces) in bases)
        {
            Add(name, faces);
            bool quads = faces.All(f => f.Length == 4);
            for (int m = quads ? 2 : 1; m <= 5; m++)
                Add(quads ? $"{name} {m}x{m}" : $"{name} CC {m}x{m}", Subdivide(quads ? faces : Quadrangulate(faces), m));
        }
        return list;
    }
}
