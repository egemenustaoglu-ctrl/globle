// Kahire döşemesinin kafes tablosu: hücre = (X, Y, K); K yönelim (0..3, 90° adımlarla). Oyundaki CellCoord tablosu buradan.
using System;
using System.Collections.Generic;
using System.Linq;

static class Lattice
{
    public static void Print(double[][] p0In)
    {
        var P0 = p0In.Select(v => (v[0], v[1])).ToArray();
        (double, double) Ap(double t, double x, double y, (double, double) p) => (Math.Cos(t) * p.Item1 - Math.Sin(t) * p.Item2 + x, Math.Sin(t) * p.Item1 + Math.Cos(t) * p.Item2 + y);
        var cen = (P0.Average(p => p.Item1), P0.Average(p => p.Item2));
        // Komşu dönüşümleri (Program.cs ile aynı kurgu).
        bool IsRight((double, double) v)
        {
            int i = Array.FindIndex(P0, q => Math.Abs(q.Item1 - v.Item1) + Math.Abs(q.Item2 - v.Item2) < 1e-9);
            var a = P0[(i + 4) % 5]; var n = P0[(i + 1) % 5];
            return Math.Abs((a.Item1 - v.Item1) * (n.Item1 - v.Item1) + (a.Item2 - v.Item2) * (n.Item2 - v.Item2)) < 1e-9;
        }
        var N = new (double t, double x, double y)[5];
        for (int i = 0; i < 5; i++)
        {
            var a = P0[i]; var n = P0[(i + 1) % 5];
            var cands = new List<(double, double, double)>();
            void Rot((double, double) c, double ang) { var r = Ap(ang, 0, 0, c); cands.Add((ang, c.Item1 - r.Item1, c.Item2 - r.Item2)); }
            if (i == 0) Rot(((a.Item1 + n.Item1) / 2, (a.Item2 + n.Item2) / 2), Math.PI);
            else { var v = IsRight(a) ? a : n; Rot(v, Math.PI / 2); Rot(v, -Math.PI / 2); }
            foreach (var g in cands)
            {
                var img = P0.Select(p => Ap(g.Item1, g.Item2, g.Item3, p)).ToArray();
                var ic = (img.Average(p => p.Item1), img.Average(p => p.Item2));
                double S((double, double) pp) => Math.Sign((n.Item1 - a.Item1) * (pp.Item2 - a.Item2) - (n.Item2 - a.Item2) * (pp.Item1 - a.Item1));
                bool shares = img.Any(q => Math.Abs(q.Item1 - a.Item1) + Math.Abs(q.Item2 - a.Item2) < 1e-9) && img.Any(q => Math.Abs(q.Item1 - n.Item1) + Math.Abs(q.Item2 - n.Item2) < 1e-9);
                if (shares && S(cen) * S(ic) < 0) { N[i] = g; break; }
            }
        }
        // BFS, her karonun (açı, merkez).
        var tiles = new List<(double t, double x, double y)> { (0, 0, 0) };
        var key = new Dictionary<(long, long), int>();
        (long, long) K((double, double) c) => ((long)Math.Round(c.Item1 * 1e4), (long)Math.Round(c.Item2 * 1e4));
        key[K(cen)] = 0;
        var adj = new List<int[]>(); var q = new Queue<int>(); q.Enqueue(0); var depth = new List<int> { 0 };
        while (q.Count > 0)
        {
            int t = q.Dequeue(); while (adj.Count <= t) adj.Add(new[] { -1, -1, -1, -1, -1 });
            for (int i = 0; i < 5; i++)
            {
                var g = tiles[t]; var ni = N[i];
                // komşu = g ∘ N_i
                var tr = Ap(g.t, g.x, g.y, (ni.x, ni.y));
                var ng = (g.t + ni.t, tr.Item1, tr.Item2);
                var c = Ap(ng.Item1, ng.Item2, ng.Item3, cen);
                if (!key.TryGetValue(K(c), out int j))
                {
                    if (depth[t] >= 12) continue;
                    j = tiles.Count; tiles.Add(ng); key[K(c)] = j; depth.Add(depth[t] + 1); q.Enqueue(j);
                }
                adj[t][i] = j;
            }
        }
        int Orient(int t) => (int)Math.Round(((tiles[t].t * 180 / Math.PI) % 360 + 360) % 360 / 90) % 4;
        var centers = tiles.Select(g => Ap(g.t, g.x, g.y, cen)).ToList();
        // Kafes: K=0 karoların merkez farkları arasında en kısa iki bağımsız vektör.
        var k0 = Enumerable.Range(0, tiles.Count).Where(t => Orient(t) == 0).ToList();
        var diffs = k0.Select(t => (centers[t].Item1 - centers[0].Item1, centers[t].Item2 - centers[0].Item2)).Where(d => Math.Abs(d.Item1) + Math.Abs(d.Item2) > 1e-6)
            .OrderBy(d => d.Item1 * d.Item1 + d.Item2 * d.Item2).ToList();
        var a1 = diffs[0];
        var a2 = diffs.First(d => Math.Abs(a1.Item1 * d.Item2 - a1.Item2 * d.Item1) > 1e-6);
        Console.WriteLine($"\n== Kafes ==\na1 = ({a1.Item1:R}, {a1.Item2:R})\na2 = ({a2.Item1:R}, {a2.Item2:R})");
        // Her yönelim için kafes başı merkezine göre ofset (kafes koordinatına en yakın temsilci).
        double det = a1.Item1 * a2.Item2 - a1.Item2 * a2.Item1;
        (double u, double v) ToLat(double x, double y) => ((x * a2.Item2 - y * a2.Item1) / det, (a1.Item1 * y - a1.Item2 * x) / det);
        var baseOff = new (double x, double y)[4];
        for (int k = 0; k < 4; k++)
        {
            int t = Enumerable.Range(0, tiles.Count).Where(x => Orient(x) == k).OrderBy(x => { var (u, v) = ToLat(centers[x].Item1 - centers[0].Item1, centers[x].Item2 - centers[0].Item2); return Math.Abs(u - Math.Floor(u)) + Math.Abs(v - Math.Floor(v)) + Math.Floor(u) * Math.Floor(u) + Math.Floor(v) * Math.Floor(v); }).First();
            var (uu, vv) = ToLat(centers[t].Item1 - centers[0].Item1, centers[t].Item2 - centers[0].Item2);
            double fu = uu - Math.Floor(uu), fv = vv - Math.Floor(vv);
            baseOff[k] = (fu * a1.Item1 + fv * a2.Item1, fu * a1.Item2 + fv * a2.Item2);
            Console.WriteLine($"K={k}: merkez ofseti ({baseOff[k].x:R}, {baseOff[k].y:R})  [kafes {fu:0.###}, {fv:0.###}]");
        }
        (int X, int Y, int Kk) Coord(int t)
        {
            int k = Orient(t);
            var (u, v) = ToLat(centers[t].Item1 - centers[0].Item1 - baseOff[k].x, centers[t].Item2 - centers[0].Item2 - baseOff[k].y);
            return ((int)Math.Round(u), (int)Math.Round(v), k);
        }
        Console.WriteLine("Komşu tablosu: K, kenar → (dX, dY, K', geri kenar)");
        var table = new Dictionary<(int, int), (int, int, int, int)>();
        foreach (int t in Enumerable.Range(0, tiles.Count).Where(x => depth[x] <= 6))
        {
            var c = Coord(t);
            for (int i = 0; i < 5; i++)
            {
                int n = adj[t][i]; if (n < 0) continue;
                var cn = Coord(n);
                var entry = (cn.X - c.X, cn.Y - c.Y, cn.Kk, Array.IndexOf(adj[n], t));
                if (table.TryGetValue((c.Kk, i), out var old) && old != entry) Console.WriteLine($"TUTARSIZ K={c.Kk} i={i}: {old} vs {entry}");
                table[(c.Kk, i)] = entry;
            }
        }
        for (int k = 0; k < 4; k++)
            Console.WriteLine($"K={k}: " + string.Join("  ", Enumerable.Range(0, 5).Select(i => { var e = table[(k, i)]; return $"{i}->({e.Item1},{e.Item2},{e.Item3}|{e.Item4})"; })));
        // Yerel çokgen: yönelim k için köşeler (merkez orijinde).
        for (int k = 0; k < 4; k++)
        {
            double ang = k * Math.PI / 2;
            var pts = P0.Select(p => Ap(ang, 0, 0, (p.Item1 - cen.Item1, p.Item2 - cen.Item2)));
            Console.WriteLine($"K={k} köşeler: " + string.Join(" ", pts.Select(p => $"({p.Item1:0.####},{p.Item2:0.####})")));
        }
        // Doğrulama: K=0 karosunun yönelimi gerçekten 0 mı, 4 yönelim tam 90° adımları mı.
        Console.WriteLine("Yönelim açıları: " + string.Join(",", tiles.Select(g => Math.Round(((g.t * 180 / Math.PI) % 360 + 360) % 360)).Distinct().OrderBy(x => x)));
    }
}
