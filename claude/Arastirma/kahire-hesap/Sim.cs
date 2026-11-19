// Kahire prototipi: altıgen ve Kahire ızgarasında aynı sadeleştirilmiş kurallarla bot oyunları (oyuna dokunmaz).
// Kurallar oyundakiyle aynı: karo üretimi (TileGenerator'ın kenar sayısına genellenmiş kopyası, deste dengesi %50),
// uyum (aynı tip), hat kısıtı, gruplar (karodaki bitişik aynı tip kenarlar bloktur; uyan kenarlar blokları birleştirir),
// Şimşek–Şimşek uyumu iki karoyu enerjiler, enerjili karoya değen grup ×2 üretir, skor dört ihtiyacın en düşüğü,
// kusursuz (bütün komşuları dolu ve uyumlu) hücre desteye +1 karo. Görevler ve alta gönderme yok.
using System;
using System.Collections.Generic;
using System.Linq;

static class Sim
{
    // Tipler: 0 Nötr, 1 Daire, 2 Üçgen, 3 Kare, 4 Artı, 5 Şimşek, 6 Hat (EdgeType sırası).
    const int Neutral = 0, Bolt = 5, Track = 6;
    static readonly int[] TypeCountWeights = { 10, 50, 27, 10, 3 };
    static readonly int[] TypeWeights = { 0, 21, 21, 21, 21, 10, 6 };
    const int ArcSplit = 10, TrackMin = 1, TrackMax = 3, Deck = 45, Balance = 50;

    public sealed class Grid
    {
        public string Name;
        public int E;
        public List<(int cell, int edge)[]> Nb; // komşu hücre ve onun bize bakan kenarı; dışarıda (-1,-1)
        public int Start;
    }

    public static Grid Hex(int radius)
    {
        var id = new Dictionary<(int, int), int>();
        for (int q = -radius; q <= radius; q++)
            for (int r = -radius; r <= radius; r++)
                if (Math.Abs(q + r) <= radius) id[(q, r)] = id.Count;
        var dirs = new[] { (1, 0), (1, -1), (0, -1), (-1, 0), (-1, 1), (0, 1) };
        var nb = new List<(int, int)[]>(new (int, int)[id.Count][]);
        foreach (var kv in id)
            nb[kv.Value] = Enumerable.Range(0, 6).Select(i =>
                id.TryGetValue((kv.Key.Item1 + dirs[i].Item1, kv.Key.Item2 + dirs[i].Item2), out int j) ? (j, (i + 3) % 6) : (-1, -1)).ToArray();
        return new Grid { Name = "Altıgen", E = 6, Nb = nb, Start = id[(0, 0)] };
    }

    public static Grid Cairo(List<int[]> adj)
    {
        var nb = new List<(int, int)[]>();
        for (int t = 0; t < adj.Count; t++)
            nb.Add(Enumerable.Range(0, 5).Select(i =>
            {
                int n = adj[t][i];
                return n < 0 ? (-1, -1) : (n, Array.IndexOf(adj[n], t));
            }).ToArray());
        return new Grid { Name = "Kahire", E = 5, Nb = nb, Start = 0 };
    }

    // ---- Karo üretimi (TileGenerator, E kenara genellenmiş) ----
    static int[] Generate(Random rng, int E, int[] needEdges)
    {
        int typeCount = PickWeighted(rng, TypeCountWeights);
        if (typeCount == 4) typeCount = 4 + rng.Next(6 - 4 + 1);
        var pool = new List<int>(); var weights = new List<int>();
        for (int t = 1; t <= 6; t++) { pool.Add(t); weights.Add(BalancedWeight(t, needEdges)); }
        var types = new List<int>();
        for (int n = 0; n < Math.Min(typeCount, pool.Count); n++)
        {
            int i = PickWeighted(rng, weights); types.Add(pool[i]); pool.RemoveAt(i); weights.RemoveAt(i);
        }
        bool hasTrack = types.Remove(Track);
        while (types.Count > E) types.RemoveAt(types.Count - 1); // E=5'te en çok 5 element (oyunda da 5)
        int trackEdges = 0;
        if (hasTrack) trackEdges = Math.Min(TrackMin + rng.Next(TrackMax - TrackMin + 1), E - types.Count);
        int capacity = E - trackEdges;
        var order = types.OrderBy(_ => rng.Next()).ToList();
        var arcs = new List<(int type, int len)>();
        int used = 0;
        for (int i = 0; i < order.Count; i++)
        {
            int still = order.Count - i - 1;
            int max = Math.Min(E, capacity - used - still);
            int len = 1 + rng.Next(max); used += len;
            if (len >= 2 && rng.Next(100) < ArcSplit) { int f = 1 + rng.Next(len - 1); arcs.Add((order[i], f)); arcs.Add((order[i], len - f)); }
            else arcs.Add((order[i], len));
        }
        var edges = new int[E];
        var free = new List<int>();
        if (arcs.Count == 0) free.AddRange(Enumerable.Range(0, E));
        else
        {
            arcs = arcs.OrderBy(_ => rng.Next()).ToList();
            int freeCount = E - arcs.Sum(a => a.len);
            bool Touch(int i) => arcs.Count > 1 && arcs[i].type == arcs[(i + 1) % arcs.Count].type;
            while (Enumerable.Range(0, arcs.Count).Count(Touch) > freeCount)
            {
                bool done = false;
                for (int i = 0; i < arcs.Count && !done; i++)
                    for (int j = i + 1; j < arcs.Count && !done; j++)
                        if (arcs[j].type == arcs[i].type) { arcs[i] = (arcs[i].type, arcs[i].len + arcs[j].len); arcs.RemoveAt(j); done = true; }
            }
            var gaps = new int[arcs.Count]; int req = 0;
            for (int i = 0; i < arcs.Count; i++) if (Touch(i)) { gaps[i] = 1; req++; }
            for (int i = req; i < freeCount; i++) gaps[rng.Next(arcs.Count)]++;
            int pos = rng.Next(E);
            for (int i = 0; i < arcs.Count; i++)
            {
                for (int k = 0; k < arcs[i].len; k++) { edges[pos] = arcs[i].type; pos = (pos + 1) % E; }
                for (int k = 0; k < gaps[i]; k++) { free.Add(pos); pos = (pos + 1) % E; }
            }
        }
        free = free.OrderBy(_ => rng.Next()).ToList();
        for (int i = 0; i < trackEdges && i < free.Count; i++) edges[free[i]] = Track;
        for (int i = 0; i < E; i++) if (edges[i] >= 1 && edges[i] <= 4) needEdges[edges[i] - 1]++;
        return edges;
    }

    static int BalancedWeight(int type, int[] needEdges)
    {
        int w = TypeWeights[type];
        if (type < 1 || type > 4) return w * 100;
        long total = needEdges.Sum(); long d = total + 24;
        long num = 100L * d + 4L * Balance * (total - 4L * needEdges[type - 1]);
        num = Math.Max(5L * d, Math.Min(400L * d, num));
        return (int)Math.Max(1L, w * 100L * num / (100L * d));
    }

    static int PickWeighted(Random rng, IReadOnlyList<int> w)
    {
        int roll = rng.Next(w.Sum());
        for (int i = 0; i < w.Count; i++) { roll -= w[i]; if (roll < 0) return i; }
        return w.Count - 1;
    }

    // ---- Oyun ----
    public sealed class Result
    {
        public int Score, Placed, Perfects, EnergizedTiles, Stuck;
        public double Matches, Neighbors;
        public int[] Needs = new int[4];
    }

    public static Result Play(Grid g, int seed, bool smart)
    {
        var rng = new Random(seed);
        int E = g.E, n = g.Nb.Count;
        var tile = new int[n][];
        tile[g.Start] = new int[E]; // başlangıç: hepsi Nötr
        var rewarded = new HashSet<int>();
        var energized = new HashSet<int>();
        var needEdges = new int[4];
        var frontier = new HashSet<int>(g.Nb[g.Start].Where(x => x.cell >= 0).Select(x => x.cell));
        var res = new Result();
        int left = Deck;
        var hand = Generate(rng, E, needEdges);
        var candidates = new List<(int cell, int rot, double value)>();
        while (left > 0)
        {
            candidates.Clear();
            foreach (int cell in frontier)
            {
                for (int rot = 0; rot < E; rot++)
                {
                    int matches = 0, neighbors = 0, bolts = 0; bool ok = true;
                    for (int i = 0; i < E && ok; i++)
                    {
                        var (nc, ne) = g.Nb[cell][i];
                        if (nc < 0 || tile[nc] == null) continue;
                        int mine = hand[(i - rot + E) % E], theirs = tile[nc][ne];
                        neighbors++;
                        if (mine == theirs) { matches++; if (mine == Bolt) bolts++; }
                        else if (mine == Track || theirs == Track) ok = false;
                    }
                    if (!ok) continue;
                    double value = smart ? matches + (matches == neighbors && neighbors == E ? 3 : 0) + 2 * bolts + 0.3 * neighbors : 0;
                    candidates.Add((cell, rot, value + rng.NextDouble() * 0.01));
                }
            }
            if (candidates.Count == 0) { res.Stuck++; left--; hand = left > 0 ? Generate(rng, E, needEdges) : null; continue; }
            var pick = smart ? candidates.OrderByDescending(c => c.value).First() : candidates[rng.Next(candidates.Count)];
            var placed = new int[E];
            for (int i = 0; i < E; i++) placed[i] = hand[(i - pick.rot + E) % E];
            tile[pick.cell] = placed;
            frontier.Remove(pick.cell);
            res.Placed++; left--;
            int m = 0, nbs = 0;
            for (int i = 0; i < E; i++)
            {
                var (nc, ne) = g.Nb[pick.cell][i];
                if (nc < 0) continue;
                if (tile[nc] == null) { frontier.Add(nc); continue; }
                nbs++;
                if (tile[nc][ne] == placed[i]) { m++; if (placed[i] == Bolt) { energized.Add(pick.cell); energized.Add(nc); } }
            }
            res.Matches += m; res.Neighbors += nbs;
            // Kusursuz: yeni karo ve komşuları.
            foreach (int c in new[] { pick.cell }.Concat(g.Nb[pick.cell].Where(x => x.cell >= 0).Select(x => x.cell)))
            {
                if (tile[c] == null || rewarded.Contains(c)) continue;
                bool perfect = true;
                for (int i = 0; i < E && perfect; i++)
                {
                    var (nc, ne) = g.Nb[c][i];
                    perfect = nc >= 0 && tile[nc] != null && tile[nc][ne] == tile[c][i];
                }
                if (perfect) { rewarded.Add(c); left++; res.Perfects++; }
            }
            if (left > 0) hand = Generate(rng, E, needEdges);
        }
        // Gruplar: blok = karodaki bitişik aynı tip element kenarları; uyan kenarlar birleştirir.
        var parent = new Dictionary<(int, int), (int, int)>();
        var size = new Dictionary<(int, int), int>();
        var blockOf = new Dictionary<(int, int), (int, int)>(); // (hücre, kenar) → (hücre, blok başı kenarı)
        (int, int) Find((int, int) x) { while (parent[x] != x) x = parent[x] = parent[parent[x]]; return x; }
        for (int c = 0; c < n; c++)
        {
            if (tile[c] == null) continue;
            int[] t = tile[c];
            for (int i = 0; i < E; i++)
            {
                if (t[i] < 1 || t[i] > 5) continue;
                int head = i;
                for (int k = 0; k < E && t[(head - 1 + E) % E] == t[i] && (head - 1 + E) % E != i; k++) head = (head - 1 + E) % E;
                if (t.All(x => x == t[i])) head = 0;
                var b = (c, head);
                if (!parent.ContainsKey(b)) { parent[b] = b; size[b] = 0; }
                size[b]++;
                blockOf[(c, i)] = b;
            }
        }
        foreach (var kv in blockOf)
        {
            var (c, i) = kv.Key;
            var (nc, ne) = g.Nb[c][i];
            if (nc >= 0 && blockOf.TryGetValue((nc, ne), out var other) && tile[nc][ne] == tile[c][i])
            {
                var a = Find(kv.Value); var bb = Find(other);
                if (a != bb) { parent[a] = bb; size[bb] += size[a]; }
            }
        }
        var energizedRoots = new HashSet<(int, int)>(blockOf.Where(kv => energized.Contains(kv.Key.Item1)).Select(kv => Find(kv.Value)));
        foreach (var root in parent.Keys.Where(b => Find(b) == b))
        {
            int type = tile[root.Item1][root.Item2];
            if (type >= 1 && type <= 4) res.Needs[type - 1] += size[root] * (energizedRoots.Contains(root) ? 2 : 1);
        }
        res.Score = res.Needs.Min();
        res.EnergizedTiles = energized.Count;
        return res;
    }

    public static void Report(Grid hex, Grid cairo, int games)
    {
        foreach (bool smart in new[] { true, false })
        {
            Console.WriteLine($"\n== Bot oyunları ({games} oyun, {(smart ? "uyum arayan bot" : "rastgele bot")}) ==");
            Console.WriteLine("Izgara   | Skor ort. (p10–p90) | Konan karo | Kusursuz | Enerjili karo | Uyan/dolu komşu | İhtiyaç farkı");
            foreach (var g in new[] { hex, cairo })
            {
                var rs = Enumerable.Range(1, games).Select(s => Play(g, 1000 + s, smart)).ToList();
                var scores = rs.Select(r => r.Score).OrderBy(x => x).ToList();
                double spread = rs.Average(r => (double)(r.Needs.Max() - r.Needs.Min()) / Math.Max(1, r.Needs.Max()));
                Console.WriteLine($"{g.Name,-8} | {scores.Average(),5:0.0} ({scores[games / 10],3}–{scores[games * 9 / 10],3})   | {rs.Average(r => r.Placed),6:0.0}     | {rs.Average(r => r.Perfects),5:0.0}    | {rs.Average(r => r.EnergizedTiles),6:0.0}        | {rs.Sum(r => r.Matches) / rs.Sum(r => r.Neighbors),5:P0}           | %{100 * spread:0}");
            }
        }
    }
}
