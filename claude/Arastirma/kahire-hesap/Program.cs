// Kahire beşgen döşemesi Ar-Ge hesapları (oyuna dokunmaz). Altıgen ızgarayla karşılaştırma.
using System;
using System.Collections.Generic;
using System.Linq;

static class P
{
    record struct V(double X, double Y)
    {
        public static V operator +(V a, V b) => new(a.X + b.X, a.Y + b.Y);
        public static V operator -(V a, V b) => new(a.X - b.X, a.Y - b.Y);
        public static V operator *(V a, double s) => new(a.X * s, a.Y * s);
        public double Len => Math.Sqrt(X * X + Y * Y);
    }

    // İzometri: p' = R(theta) p + t
    record struct Iso(double Theta, V T)
    {
        public V Apply(V p) => new V(Math.Cos(Theta) * p.X - Math.Sin(Theta) * p.Y, Math.Sin(Theta) * p.X + Math.Cos(Theta) * p.Y) + T;
        public Iso Then(Iso after) => new Iso(after.Theta + Theta, after.Apply(T)); // önce bu, sonra after
        public static Iso RotAbout(V c, double a)
        {
            var r = new Iso(a, new V(0, 0));
            return new Iso(a, c - r.Apply(c));
        }
    }

    static V[] P0;
    static int Deg;

    static void Main()
    {
        // Kar kare döşemesinin duali (en düzgün Kahire biçimi): açılar 120,120,90,120,90; 4 uzun kenar (1) + 1 kısa (√3−1).
        double b = (Math.Sqrt(3) - 1) / 2, c = Math.Sqrt(3) / 2, d = Math.Sqrt(3) / 2, h = d + 0.5;
        P0 = new[] { new V(-b, 0), new V(b, 0), new V(c, d), new V(0, h), new V(-c, d) };
        if (Environment.GetCommandLineArgs().Contains("lattice"))
        {
            double a0 = Area(P0), s = Math.Sqrt(3 * Math.Sqrt(3) / 2 / a0);
            Lattice.Print(P0.Select(p => new[] { p.X * s, p.Y * s }).ToArray());
            return;
        }
        Console.WriteLine("== Beşgen (kar kare duali) ==");
        for (int i = 0; i < 5; i++)
        {
            V a = P0[i], n = P0[(i + 1) % 5], p = P0[(i + 4) % 5];
            double ang = Angle(p - a, n - a);
            Console.WriteLine($"köşe {i}: açı {ang:0.0}°, kenar {i}->{(i + 1) % 5} uzunluk {(n - a).Len:0.000}");
        }

        // Komşu dönüşümleri: kenar 0 (kısa taban) ortasına göre 180°, diğerleri kenarın 90° köşesi çevresinde ±90°.
        var neighborOf = new Iso[5];
        V cen = Centroid(P0);
        for (int i = 0; i < 5; i++)
        {
            V a = P0[i], n = P0[(i + 1) % 5];
            Iso[] candidates = i == 0
                ? new[] { Iso.RotAbout((a + n) * 0.5, Math.PI) }
                : new[] { Iso.RotAbout(Is90(a) ? a : n, Math.PI / 2), Iso.RotAbout(Is90(a) ? a : n, -Math.PI / 2) };
            foreach (Iso g in candidates)
            {
                V[] img = P0.Select(g.Apply).ToArray();
                bool sharesEdge = img.Any(q => (q - a).Len < 1e-9) && img.Any(q => (q - n).Len < 1e-9);
                bool otherSide = Side(a, n, cen) * Side(a, n, Centroid(img)) < 0;
                if (sharesEdge && otherSide) { neighborOf[i] = g; break; }
            }
        }

        // BFS ile döşemeyi kur.
        var tiles = new List<Iso> { new Iso(0, new V(0, 0)) };
        var index = new Dictionary<(long, long), int> { [Key(Centroid(P0))] = 0 };
        var adj = new List<int[]>();
        var queue = new Queue<int>(); queue.Enqueue(0);
        var dist = new List<int> { 0 };
        const int MaxSteps = 40;
        while (queue.Count > 0)
        {
            int t = queue.Dequeue();
            while (adj.Count <= t) adj.Add(new int[5]);
            for (int i = 0; i < 5; i++)
            {
                Iso g = neighborOf[i].Then(tiles[t]); // komşu = g_t ∘ N_i
                V cc = g.Apply(cen);
                var k = Key(cc);
                if (!index.TryGetValue(k, out int j))
                {
                    if (dist[t] + 1 > MaxSteps) { adj[t][i] = -1; continue; }
                    j = tiles.Count; tiles.Add(g); index[k] = j; dist.Add(dist[t] + 1); queue.Enqueue(j);
                }
                adj[t][i] = j;
            }
        }
        while (adj.Count < tiles.Count) adj.Add(Enumerable.Repeat(-1, 5).ToArray());
        Console.WriteLine($"\nKurulan karo: {tiles.Count}");
        var coord = Enumerable.Range(0, 9).Select(r => dist.Count(x => x == r)).ToArray();
        Console.WriteLine("Koordinasyon dizisi (Kahire): " + string.Join(", ", coord));
        Console.WriteLine("Koordinasyon dizisi (altıgen): " + string.Join(", ", Enumerable.Range(0, 9).Select(r => r == 0 ? 1 : 6 * r)));

        // Yönelimler ve karşı kenar tablosu.
        var orient = tiles.Select(g => (int)Math.Round(((g.Theta * 180 / Math.PI) % 360 + 360) % 360) % 360).ToList();
        Console.WriteLine("\nYönelimler (derece): " + string.Join(", ", orient.Distinct().OrderBy(x => x)));
        Console.WriteLine("Yönelim → (kenar i: komşunun yönelimi / komşunun geri bakan kenarı)");
        foreach (int o in orient.Distinct().OrderBy(x => x))
        {
            int t = orient.FindIndex(x => x == o && true);
            t = Enumerable.Range(0, tiles.Count).First(x => orient[x] == o && adj[x].All(y => y >= 0));
            var parts = new List<string>();
            for (int i = 0; i < 5; i++)
            {
                int n = adj[t][i];
                int back = Array.IndexOf(adj[n], t);
                parts.Add($"{i}:{orient[n]}°/{back}");
            }
            Console.WriteLine($"  {o,3}°  " + string.Join("  ", parts));
        }

        // Köşe dereceleri.
        var vertexCount = new Dictionary<(long, long), int>();
        foreach (var (g, i) in tiles.Select((g, i) => (g, i)).Where(x => dist[x.i] <= 10))
            foreach (V p in P0) { var k = Key(g.Apply(p)); vertexCount[k] = vertexCount.GetValueOrDefault(k) + 1; }
        var inner = vertexCount.Where(kv => Math.Abs(kv.Key.Item1) < 3000 && Math.Abs(kv.Key.Item2) < 3000).Select(kv => kv.Value);
        Console.WriteLine("İç köşe dereceleri: " + string.Join(", ", inner.GroupBy(x => x).OrderBy(x => x.Key).Select(gr => $"{gr.Key}:{gr.Count()}")));

        // Dilim geometrisi: merkez (ağırlık) → kenar üçgenleri, sembol odası = üçgenin iç teğet çemberi. Altıgenle eşit alanda.
        double area = Area(P0);
        double hexSide = Math.Sqrt(2 * area / (3 * Math.Sqrt(3))); // eşit alanlı düzgün altıgen
        double hexSliceIn = SliceInradius(new V(0, 0), new V(hexSide, 0), new V(hexSide / 2, hexSide * Math.Sqrt(3) / 2));
        Console.WriteLine($"\n== Dilimler (eşit alanlı düzgün altıgene göre) ==\nAltıgen dilim iç çemberi: {hexSliceIn:0.000} (=%100)");
        for (int i = 0; i < 5; i++)
        {
            double r = SliceInradius(cen, P0[i], P0[(i + 1) % 5]);
            double a = TriArea(cen, P0[i], P0[(i + 1) % 5]);
            Console.WriteLine($"Beşgen dilim {i}: iç çember {r:0.000} (%{100 * r / hexSliceIn:0}), alan payı %{100 * a / area:0.0}, merkez→kenar {DistToLine(cen, P0[i], P0[(i + 1) % 5]):0.000}");
        }
        Console.WriteLine($"Beşgen en/boy: {P0.Max(p => p.X) - P0.Min(p => p.X):0.000} x {P0.Max(p => p.Y) - P0.Min(p => p.Y):0.000}; ağırlık merkezi ({cen.X:0.000}, {cen.Y:0.000})");

        // Büyüme benzetimi: kompakt büyüme (en çok dolu komşulu sınır hücresi) ve rastgele sınır.
        var hex = HexGraph(40, out int hexCenter);
        foreach (bool greedy in new[] { true, false })
        {
            Console.WriteLine($"\n== Büyüme: {(greedy ? "kompakt (en çok komşu)" : "rastgele sınır")} ==");
            foreach (int n in new[] { 45, 90, 150 })
            {
                var cs = Grow(adj, 0, n, greedy, 7);
                var hs = Grow(hex, hexCenter, n, greedy, 7);
                Console.WriteLine($"N={n,3}  Kahire: ort. dolu komşu {cs.avgK:0.00}, sınır {cs.frontier,3}, tam çevrili konuş %{cs.full:0}" +
                                  $"   |  Altıgen: ort. dolu komşu {hs.avgK:0.00}, sınır {hs.frontier,3}, tam çevrili konuş %{hs.full:0}");
                Console.WriteLine($"        Kahire dolu komşu dağılımı: {cs.hist}   Altıgen: {hs.hist}");
            }
        }

        Sim.Report(Sim.Hex(30), Sim.Cairo(adj), 300);

        Console.WriteLine("\n== Kusursuz olasılığı q^k (q: bir kenarın uyma olasılığı, k: dolu komşu) ==");
        foreach (double q in new[] { 0.4, 0.5, 0.6, 0.7 })
            Console.WriteLine($"q={q:0.0}: " + string.Join("  ", Enumerable.Range(2, 5).Select(k => $"k={k}: %{100 * Math.Pow(q, k):0.0}")));
    }

    static bool Is90(V p)
    {
        int i = Array.FindIndex(P0, q => (q - p).Len < 1e-9);
        V a = P0[i], n = P0[(i + 1) % 5], pr = P0[(i + 4) % 5];
        return Math.Abs(Angle(pr - a, n - a) - 90) < 1e-6;
    }

    static (double avgK, int frontier, double full, string hist) Grow(List<int[]> g, int start, int n, bool greedy, int seed)
    {
        var rng = new Random(seed);
        double sumK = 0; int full = 0, runs = 40, frontierSum = 0;
        var histTotal = new int[7];
        for (int run = 0; run < runs; run++)
        {
            var filled = new HashSet<int> { start };
            while (filled.Count < n)
            {
                var front = filled.SelectMany(t => g[t]).Where(x => x >= 0 && !filled.Contains(x)).Distinct().ToList();
                int Count(int c) => g[c].Count(x => x >= 0 && filled.Contains(x));
                int pick;
                if (greedy)
                {
                    int best = front.Max(Count);
                    var bests = front.Where(c => Count(c) == best).ToList();
                    pick = bests[rng.Next(bests.Count)];
                }
                else pick = front[rng.Next(front.Count)];
                int k = Count(pick);
                sumK += k; histTotal[k]++;
                if (k == g[pick].Length) full++;
                filled.Add(pick);
            }
            frontierSum += filled.SelectMany(t => g[t]).Where(x => x >= 0 && !filled.Contains(x)).Distinct().Count();
        }
        int moves = runs * (n - 1);
        string hist = string.Join(" ", Enumerable.Range(1, 6).Where(k => histTotal[k] > 0).Select(k => $"{k}:%{100.0 * histTotal[k] / moves:0}"));
        return (sumK / moves, frontierSum / runs, 100.0 * full / moves, hist);
    }

    static List<int[]> HexGraph(int radius, out int center)
    {
        var id = new Dictionary<(int, int), int>();
        for (int q = -radius; q <= radius; q++)
            for (int r = -radius; r <= radius; r++)
                if (Math.Abs(q + r) <= radius) id[(q, r)] = id.Count;
        var dirs = new[] { (1, 0), (1, -1), (0, -1), (-1, 0), (-1, 1), (0, 1) };
        var g = new List<int[]>(new int[id.Count][]);
        foreach (var kv in id)
            g[kv.Value] = dirs.Select(dd => id.TryGetValue((kv.Key.Item1 + dd.Item1, kv.Key.Item2 + dd.Item2), out int j) ? j : -1).ToArray();
        center = id[(0, 0)];
        return g;
    }

    static (long, long) Key(V p) => ((long)Math.Round(p.X * 1000), (long)Math.Round(p.Y * 1000));
    static V Centroid(V[] poly) => poly.Aggregate(new V(0, 0), (s, p) => s + p) * (1.0 / poly.Length);
    static double Side(V a, V b, V p) => Math.Sign((b.X - a.X) * (p.Y - a.Y) - (b.Y - a.Y) * (p.X - a.X));
    static double Angle(V u, V v) => Math.Acos((u.X * v.X + u.Y * v.Y) / (u.Len * v.Len)) * 180 / Math.PI;
    static double TriArea(V a, V b, V c) => Math.Abs((b.X - a.X) * (c.Y - a.Y) - (c.X - a.X) * (b.Y - a.Y)) / 2;
    static double Area(V[] p) { double s = 0; for (int i = 0; i < p.Length; i++) { var a = p[i]; var b = p[(i + 1) % p.Length]; s += a.X * b.Y - b.X * a.Y; } return Math.Abs(s) / 2; }
    static double SliceInradius(V a, V b, V c) => 2 * TriArea(a, b, c) / ((b - a).Len + (c - b).Len + (a - c).Len);
    static double DistToLine(V p, V a, V b) => Math.Abs((b.X - a.X) * (p.Y - a.Y) - (b.Y - a.Y) * (p.X - a.X)) / (b - a).Len;
}
