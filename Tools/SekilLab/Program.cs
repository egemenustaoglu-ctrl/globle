using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.IO.Compression;

// Şekil laboratuvarı: Kahire "gyro" ızgarası küre / yuvarlatılmış küp / küp üzerinde. Her hücrenin kusursuz Kahire
// beşgeninden sapması ölçülür ve çizilir.
struct V
{
    public double X, Y, Z;
    public V(double x, double y, double z) { X = x; Y = y; Z = z; }
    public static V operator +(V a, V b) => new V(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
    public static V operator -(V a, V b) => new V(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
    public static V operator *(V a, double s) => new V(a.X * s, a.Y * s, a.Z * s);
    public static double Dot(V a, V b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z;
    public static V Cross(V a, V b) => new V(a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X);
    public double Len => Math.Sqrt(X * X + Y * Y + Z * Z);
    public V N => this * (1 / Len);
}

class Grid
{
    public V[] Verts;
    public int[][] Cells;
    public double K;
    public double Flat;

    public static V Project(V p, double k)
    {
        if (k <= 2.0001) return p.N;
        double s = Math.Pow(Math.Pow(Math.Abs(p.X), k) + Math.Pow(Math.Abs(p.Y), k) + Math.Pow(Math.Abs(p.Z), k), 1 / k);
        return p * (1 / s);
    }

    public static Grid Build(int n, double k, double flat = 0)
    {
        var pts = new List<V>();
        var index = new Dictionary<(long, long, long), int>();
        int Vert(V p)
        {
            var key = ((long)Math.Round(p.X * 3000), (long)Math.Round(p.Y * 3000), (long)Math.Round(p.Z * 3000));
            if (!index.TryGetValue(key, out int i)) { i = pts.Count; pts.Add(p); index.Add(key, i); }
            return i;
        }
        var faces = new[]
        {
            (new V(1,0,0), new V(0,1,0), new V(0,0,1)), (new V(-1,0,0), new V(0,0,1), new V(0,1,0)),
            (new V(0,1,0), new V(0,0,1), new V(1,0,0)), (new V(0,-1,0), new V(1,0,0), new V(0,0,1)),
            (new V(0,0,1), new V(1,0,0), new V(0,1,0)), (new V(0,0,-1), new V(0,1,0), new V(1,0,0)),
        };
        var quads = new List<int[]>();
        foreach (var (nrm, a, b) in faces)
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                {
                    V At(int s, int t) => nrm + a * (-1 + 2.0 * s / n) + b * (-1 + 2.0 * t / n);
                    quads.Add(new[] { Vert(At(i, j)), Vert(At(i + 1, j)), Vert(At(i + 1, j + 1)), Vert(At(i, j + 1)) });
                }
        var ep = new Dictionary<(int, int), int>();
        int Ep(int a, int b)
        {
            if (!ep.TryGetValue((a, b), out int i)) { i = Vert(pts[a] + (pts[b] - pts[a]) * (1.0 / 3)); ep.Add((a, b), i); }
            return i;
        }
        var cells = new List<int[]>();
        foreach (var q in quads)
        {
            V c = default;
            foreach (int x in q) c = c + pts[x];
            int ci = Vert(c * 0.25);
            for (int t = 0; t < 4; t++)
            {
                int u = q[(t + 3) % 4], v = q[t], w = q[(t + 1) % 4];
                cells.Add(new[] { Ep(u, v), Ep(v, u), v, Ep(v, w), ci });
            }
        }
        var verts = new V[pts.Count];
        for (int i = 0; i < pts.Count; i++)
        {
            V p = pts[i];
            verts[i] = k <= 2.0001
                ? new V(Math.Tan(p.X * Math.PI / 4), Math.Tan(p.Y * Math.PI / 4), Math.Tan(p.Z * Math.PI / 4)).N
                : Project(p, k);
        }
        var g = new Grid { Verts = verts, Cells = cells.ToArray(), K = k, Flat = flat };
        g.Relax(4000);
        return g;
    }

    public static double[,] Rest()
    {
        double b = (Math.Sqrt(3) - 1) / 2, c = Math.Sqrt(3) / 2, h = c + 0.5;
        double[] x = { -b, b, c, 0, -c }, y = { 0, 0, c, h, c };
        var r = new double[5, 5];
        for (int i = 0; i < 5; i++) for (int j = 0; j < 5; j++) r[i, j] = Math.Sqrt((x[i] - x[j]) * (x[i] - x[j]) + (y[i] - y[j]) * (y[i] - y[j]));
        return r;
    }

    // Düzlemsellik yayı: her köşe hücresinin en iyi düzlemine doğru çekilir (oyundaki küçük gezegen çekişinin genel hâli).
    void Planarize(V[] acc)
    {
        foreach (var p in Cells)
        {
            V c = default; foreach (int x in p) c = c + Verts[x]; c = c * 0.2;
            V n = default; for (int i = 0; i < 5; i++) n = n + V.Cross(Verts[p[i]] - c, Verts[p[(i + 1) % 5]] - c); n = n.N;
            foreach (int x in p) acc[x] = acc[x] - n * (V.Dot(Verts[x] - c, n) * Flat * 0.5);
        }
    }

    public void RelaxPublic(int iterations) => Relax(iterations);

    void Relax(int iterations)
    {
        var rest = Rest();
        var acc = new V[Verts.Length];
        var count = new int[Verts.Length];
        for (int it = 0; it < iterations; it++)
        {
            double num = 0, den = 0;
            foreach (var p in Cells)
                for (int i = 0; i < 5; i++) for (int j = i + 1; j < 5; j++) { num += (Verts[p[i]] - Verts[p[j]]).Len * rest[i, j]; den += rest[i, j] * rest[i, j]; }
            double scale = num / den;
            Array.Clear(acc, 0, acc.Length); Array.Clear(count, 0, count.Length);
            foreach (var p in Cells)
                for (int i = 0; i < 5; i++) for (int j = i + 1; j < 5; j++)
                {
                    V d = Verts[p[j]] - Verts[p[i]]; double len = d.Len;
                    V m = d * ((len - scale * rest[i, j]) / len * 0.5);
                    acc[p[i]] = acc[p[i]] + m; acc[p[j]] = acc[p[j]] - m; count[p[i]]++; count[p[j]]++;
                }
            if (Flat > 0) Planarize(acc);
            for (int i = 0; i < Verts.Length; i++) Verts[i] = Project(Verts[i] + acc[i] * (2.0 / Math.Max(1, count[i])), K);
        }
    }

    // Hücrenin kusursuz Kahire beşgeninden sapması: 10 köşe çifti uzaklığının, hücreye en iyi oturan ölçekteki Kahire
    // uzaklıklarından en büyük göreli farkı (0 = birebir Kahire; düzlemsellik de buna dahil).
    public double Error(int cell, out double scale)
    {
        var rest = Rest(); var p = Cells[cell];
        double num = 0, den = 0;
        for (int i = 0; i < 5; i++) for (int j = i + 1; j < 5; j++) { num += (Verts[p[i]] - Verts[p[j]]).Len * rest[i, j]; den += rest[i, j] * rest[i, j]; }
        scale = num / den;
        double worst = 0;
        for (int i = 0; i < 5; i++) for (int j = i + 1; j < 5; j++) worst = Math.Max(worst, Math.Abs((Verts[p[i]] - Verts[p[j]]).Len / (scale * rest[i, j]) - 1));
        return worst;
    }

    // Komşu iki hücrenin kendi düzlemlerine yatırılmış ortak köşeleri arasındaki en büyük uzaklık, hücre boyu (altıgen
    // alanı 3√3/2 olan hücre) biriminde: karolar düz çizildiğinde köşelerde açılan aralık.
    public double CornerGap()
    {
        var planes = new (V c, V n)[Cells.Length];
        double area = 0;
        for (int t = 0; t < Cells.Length; t++)
        {
            var p = Cells[t]; V c = default; foreach (int x in p) c = c + Verts[x]; c = c * 0.2;
            V n = default; for (int i = 0; i < 5; i++) { V cr = V.Cross(Verts[p[i]] - c, Verts[p[(i + 1) % 5]] - c); n = n + cr; area += cr.Len * 0.5; }
            planes[t] = (c, n.N);
        }
        double unit = Math.Sqrt(Cells.Length * 3 * Math.Sqrt(3) / 2 / area);
        var owners = new Dictionary<int, List<int>>();
        for (int t = 0; t < Cells.Length; t++) foreach (int x in Cells[t]) { if (!owners.TryGetValue(x, out var l)) owners[x] = l = new List<int>(); l.Add(t); }
        double worst = 0;
        foreach (var kv in owners)
        {
            V v = Verts[kv.Key];
            var flat = new List<V>();
            foreach (int t in kv.Value) flat.Add(v - planes[t].n * V.Dot(v - planes[t].c, planes[t].n));
            for (int i = 0; i < flat.Count; i++) for (int j = i + 1; j < flat.Count; j++) worst = Math.Max(worst, (flat[i] - flat[j]).Len * unit);
        }
        return worst;
    }

    // Hücrenin katlanması: köşelerin, köşe ortalamasından geçen en iyi düzleme (merkez normaliyle) uzaklığı / kenar.
    public double Fold(int cell)
    {
        var p = Cells[cell]; V c = default; foreach (int x in p) c = c + Verts[x]; c = c * 0.2;
        V n = default; for (int i = 0; i < 5; i++) n = n + V.Cross(Verts[p[i]] - c, Verts[p[(i + 1) % 5]] - c); n = n.N;
        double e = (Verts[p[0]] - Verts[p[1]]).Len, w = 0;
        foreach (int x in p) w = Math.Max(w, Math.Abs(V.Dot(Verts[x] - c, n)) / e);
        return w;
    }
}

static class Program
{
    const int Panel = 460, SS = 2;

    static void Main(string[] args)
    {
        if (args.Length > 0 && args[0] == "aday")
        {
            // Seçilen adaylar uzun gevşetmeyle yeniden ölçülür ve yan yana çizilir.
            var picks = new List<(string name, List<V[]> faces)>
            {
                ("24 küp", Families.Box(1, 1, 1)),
                ("48 eşkenar dörtgen onikiyüzlü", Families.Quadrangulate(Families.Tetrahedron())),
                ("96 küp 2x2", Families.Box(2, 2, 2)),
                ("192 eşkenar dörtgen onikiyüzlü 2x2", Families.Subdivide(Families.Quadrangulate(Families.Tetrahedron()), 2)),
                ("216 küp 3x3", Families.Box(3, 3, 3)),
            };
            int W2 = Panel * picks.Count, H2 = Panel;
            var im = new double[W2 * SS, H2 * SS, 3]; var z2 = new double[W2 * SS, H2 * SS];
            for (int x = 0; x < W2 * SS; x++) for (int y = 0; y < H2 * SS; y++) { im[x, y, 0] = 0.945; im[x, y, 1] = 0.937; im[x, y, 2] = 0.965; z2[x, y] = double.MaxValue; }
            for (int i = 0; i < picks.Count; i++)
            {
                Grid g = Families.FromFaces(picks[i].faces, 12000);
                var errs = new double[g.Cells.Length]; double sum = 0, worst = 0;
                for (int t = 0; t < g.Cells.Length; t++) { errs[t] = g.Error(t, out _); sum += errs[t]; worst = Math.Max(worst, errs[t]); }
                Console.WriteLine($"{picks[i].name}: ort %{100 * sum / g.Cells.Length:0.0} kötü %{100 * worst:0.0} köşe {g.CornerGap():0.000}");
                Draw(g, errs, im, z2, i * Panel * SS, 0);
            }
            WritePng("aday.png", im, W2, H2);
            return;
        }
        if (args.Length > 0 && args[0] == "aile")
        {
            int max = args.Length > 1 ? int.Parse(args[1]) : 300;
            var rows = new System.Collections.Concurrent.ConcurrentBag<(int cells, string name, double avg, double worst, double gap)>();
            System.Threading.Tasks.Parallel.ForEach(Families.All(max), cand =>
            {
                Grid g = Families.FromFaces(cand.Faces);
                double sum = 0, worst = 0;
                for (int t = 0; t < g.Cells.Length; t++) { double e = g.Error(t, out _); sum += e; worst = Math.Max(worst, e); }
                rows.Add((g.Cells.Length, cand.Name, sum / g.Cells.Length, worst, g.CornerGap()));
            });
            foreach (var r in rows.OrderBy(r => r.cells).ThenBy(r => r.avg))
                Console.WriteLine($"{r.cells,4}  ort %{100 * r.avg,5:0.0}  kötü %{100 * r.worst,5:0.0}  köşe {r.gap:0.000}  {r.name}");
            return;
        }
        if (args.Length > 0 && args[0] == "tara")
        {
            // Her boy için yuvarlaklık (k) ve düzlemsellik çekişi taranır.
            foreach (int n in new[] { 1, 2, 3, 4 })
                foreach (double flat in new[] { 0.0 })
                    foreach (double k in new[] { 2.0, 2.25, 2.5, 2.75, 3.0, 3.5, 4.0, 5.0 })
                    {
                        Grid g = Grid.Build(n, k, flat);
                        double sum = 0, worst = 0, fold = 0; int perfect = 0;
                        for (int t = 0; t < g.Cells.Length; t++)
                        {
                            double e = g.Error(t, out _); sum += e; worst = Math.Max(worst, e); fold = Math.Max(fold, g.Fold(t));
                            if (e < 0.02) perfect++;
                        }
                        Console.WriteLine($"{g.Cells.Length,4} k={k,-4} düz={flat} ort %{100 * sum / g.Cells.Length,5:0.0} kötü %{100 * worst,5:0.0} katlanma {fold:0.000} köşe aralığı {g.CornerGap():0.000} kusursuz {perfect}");
                    }
            return;
        }
        string outDir = args.Length > 0 ? args[0] : ".";
        double[] ks = { 2, 4, 40 };
        string[] kNames = { "kure", "yuvarlak-kup", "kup" };
        int[] ns = { 1, 2, 3, 4 };
        int W = Panel * ks.Length, H = Panel * ns.Length;
        var img = new double[W * SS, H * SS, 3];
        var zb = new double[W * SS, H * SS];
        for (int x = 0; x < W * SS; x++) for (int y = 0; y < H * SS; y++) { img[x, y, 0] = 0.945; img[x, y, 1] = 0.937; img[x, y, 2] = 0.965; zb[x, y] = double.MaxValue; }
        for (int r = 0; r < ns.Length; r++)
            for (int c = 0; c < ks.Length; c++)
            {
                Grid g = Grid.Build(ns[r], ks[c]);
                int perfect = 0; double worstErr = 0, sumErr = 0, worstFold = 0;
                var errs = new double[g.Cells.Length];
                for (int t = 0; t < g.Cells.Length; t++)
                {
                    errs[t] = g.Error(t, out _); worstErr = Math.Max(worstErr, errs[t]); sumErr += errs[t];
                    worstFold = Math.Max(worstFold, g.Fold(t));
                    if (errs[t] < 0.02) perfect++;
                }
                Console.WriteLine($"{g.Cells.Length} hücre, {kNames[c]}: kusursuz(<%2) {perfect}/{g.Cells.Length}, ort. sapma %{100 * sumErr / g.Cells.Length:0.0}, en kötü %{100 * worstErr:0.0}, en büyük katlanma {worstFold:0.00} kenar");
                Draw(g, errs, img, zb, c * Panel * SS, r * Panel * SS);
            }
        WritePng(Path.Combine(outDir, "sekil-lab.png"), img, W, H);
    }

    static (double, double, double) ColorFor(double err)
    {
        // Kusursuz: nane; %5: sarı; %15 ve üstü: mercan.
        var mint = (0.65, 0.84, 0.72); var yellow = (0.97, 0.84, 0.55); var coral = (0.95, 0.60, 0.56);
        if (err < 0.02) return mint;
        double u = Math.Min(1, (err - 0.02) / 0.13);
        return u < 0.4 ? Lerp(mint, yellow, u / 0.4) : Lerp(yellow, coral, (u - 0.4) / 0.6);
    }

    static (double, double, double) Lerp((double, double, double) a, (double, double, double) b, double t) =>
        (a.Item1 + (b.Item1 - a.Item1) * t, a.Item2 + (b.Item2 - a.Item2) * t, a.Item3 + (b.Item3 - a.Item3) * t);

    static void Draw(Grid g, double[] errs, double[,,] img, double[,] zb, int ox, int oy)
    {
        // Ortografik kamera: üç yüz görünür.
        V view = new V(1.0, 0.75, 0.55).N;
        V right = V.Cross(new V(0, 1, 0), view).N;
        V up = V.Cross(view, right).N;
        V light = (view + up * 0.6 + right * -0.4).N;
        double max = 0; foreach (var v in g.Verts) max = Math.Max(max, v.Len);
        double scale = Panel * SS * 0.40 / max;
        double cx = ox + Panel * SS / 2.0, cy = oy + Panel * SS / 2.0;
        (double x, double y, double z) Proj(V p) => (cx + V.Dot(p, right) * scale, cy - V.Dot(p, up) * scale, -V.Dot(p, view));
        for (int t = 0; t < g.Cells.Length; t++)
        {
            var p = g.Cells[t];
            V c = default; foreach (int x in p) c = c + g.Verts[x]; c = c * 0.2;
            var col = ColorFor(errs[t]);
            for (int i = 0; i < 5; i++)
            {
                V a = g.Verts[p[i]], b = g.Verts[p[(i + 1) % 5]];
                V n = V.Cross(a - c, b - c).N; if (V.Dot(n, c) < 0) n = n * -1;
                if (V.Dot(n, view) <= 0) continue;
                double shade = 0.55 + 0.45 * Math.Max(0, V.Dot(n, light));
                Tri(img, zb, Proj(c), Proj(a), Proj(b), (col.Item1 * shade, col.Item2 * shade, col.Item3 * shade));
            }
        }
        // Kenarlar: koyu çizgi (yalnızca öne bakan hücrelerin).
        for (int t = 0; t < g.Cells.Length; t++)
        {
            var p = g.Cells[t];
            V c = default; foreach (int x in p) c = c + g.Verts[x]; c = c * 0.2;
            if (V.Dot(c.N, view) < 0.05) continue;
            for (int i = 0; i < 5; i++) Line(img, zb, Proj(g.Verts[p[i]]), Proj(g.Verts[p[(i + 1) % 5]]), (0.29, 0.27, 0.38), 1.6 * SS);
        }
    }

    static void Tri(double[,,] img, double[,] zb, (double x, double y, double z) a, (double x, double y, double z) b, (double x, double y, double z) c, (double r, double g, double b) col)
    {
        int minX = (int)Math.Floor(Math.Min(a.x, Math.Min(b.x, c.x))), maxX = (int)Math.Ceiling(Math.Max(a.x, Math.Max(b.x, c.x)));
        int minY = (int)Math.Floor(Math.Min(a.y, Math.Min(b.y, c.y))), maxY = (int)Math.Ceiling(Math.Max(a.y, Math.Max(b.y, c.y)));
        double area = (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
        if (Math.Abs(area) < 1e-9) return;
        for (int y = Math.Max(0, minY); y <= Math.Min(img.GetLength(1) - 1, maxY); y++)
            for (int x = Math.Max(0, minX); x <= Math.Min(img.GetLength(0) - 1, maxX); x++)
            {
                double px = x + 0.5, py = y + 0.5;
                double w0 = ((b.x - px) * (c.y - py) - (b.y - py) * (c.x - px)) / area;
                double w1 = ((c.x - px) * (a.y - py) - (c.y - py) * (a.x - px)) / area;
                double w2 = 1 - w0 - w1;
                if (w0 < -1e-6 || w1 < -1e-6 || w2 < -1e-6) continue;
                double z = w0 * a.z + w1 * b.z + w2 * c.z;
                if (z >= zb[x, y]) continue;
                zb[x, y] = z; img[x, y, 0] = col.r; img[x, y, 1] = col.g; img[x, y, 2] = col.b;
            }
    }

    static void Line(double[,,] img, double[,] zb, (double x, double y, double z) a, (double x, double y, double z) b, (double r, double g, double b) col, double width)
    {
        double len = Math.Sqrt((b.x - a.x) * (b.x - a.x) + (b.y - a.y) * (b.y - a.y));
        int steps = (int)Math.Ceiling(len * 2) + 1;
        for (int s = 0; s <= steps; s++)
        {
            double t = s / (double)steps, x = a.x + (b.x - a.x) * t, y = a.y + (b.y - a.y) * t, z = a.z + (b.z - a.z) * t;
            for (int dy = (int)-width; dy <= width; dy++) for (int dx = (int)-width; dx <= width; dx++)
                {
                    if (dx * dx + dy * dy > width * width) continue;
                    int px = (int)(x + dx), py = (int)(y + dy);
                    if (px < 0 || py < 0 || px >= img.GetLength(0) || py >= img.GetLength(1)) continue;
                    if (z > zb[px, py] + 0.02 * 1) continue;
                    img[px, py, 0] = col.r; img[px, py, 1] = col.g; img[px, py, 2] = col.b;
                }
        }
    }

    static void WritePng(string path, double[,,] img, int w, int h)
    {
        var raw = new byte[h * (w * 3 + 1)];
        for (int y = 0; y < h; y++)
        {
            raw[y * (w * 3 + 1)] = 0;
            for (int x = 0; x < w; x++)
                for (int ch = 0; ch < 3; ch++)
                {
                    double s = 0;
                    for (int sy = 0; sy < SS; sy++) for (int sx = 0; sx < SS; sx++) s += img[x * SS + sx, y * SS + sy, ch];
                    raw[y * (w * 3 + 1) + 1 + x * 3 + ch] = (byte)Math.Round(255 * Math.Clamp(s / (SS * SS), 0, 1));
                }
        }
        using var ms = new MemoryStream();
        using (var z = new ZLibStream(ms, CompressionLevel.Optimal, true)) z.Write(raw, 0, raw.Length);
        using var f = File.Create(path);
        f.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
        var ihdr = new byte[13];
        BE(ihdr, 0, w); BE(ihdr, 4, h); ihdr[8] = 8; ihdr[9] = 2;
        Chunk(f, "IHDR", ihdr); Chunk(f, "IDAT", ms.ToArray()); Chunk(f, "IEND", new byte[0]);
    }

    static void BE(byte[] b, int o, int v) { b[o] = (byte)(v >> 24); b[o + 1] = (byte)(v >> 16); b[o + 2] = (byte)(v >> 8); b[o + 3] = (byte)v; }

    static void Chunk(Stream s, string type, byte[] data)
    {
        var len = new byte[4]; BE(len, 0, data.Length); s.Write(len);
        var td = new byte[4 + data.Length];
        for (int i = 0; i < 4; i++) td[i] = (byte)type[i];
        Array.Copy(data, 0, td, 4, data.Length);
        s.Write(td);
        var crc = new byte[4]; BE(crc, 0, (int)Crc(td)); s.Write(crc);
    }

    static uint Crc(byte[] d)
    {
        uint c = 0xFFFFFFFF;
        foreach (byte b in d) { c ^= b; for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xEDB88320 ^ (c >> 1) : c >> 1; }
        return c ^ 0xFFFFFFFF;
    }
}
