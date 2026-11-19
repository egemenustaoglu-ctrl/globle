// Küre üzerinde bot oyunları (oyuna dokunmaz). Kurallar Kahire prototipindeki sade kopya (kahire-hesap/Sim.cs) artı:
// - büyüme görevi: konan karoda %20 olasılıkla bir sembol grubuna "grup n kenara ulaşsın" görevi (n = bugünkü boy + 5);
// - görev ödülü: destede +4 karo; "desteli olmayan" kipte +4 puan;
// - oyun sonu: deste biter ya da küre dolar (destesiz kipte: küre dolar ya da 30 karo üst üste konamaz).
// Skor: dört ihtiyacın en düşüğü (destesiz kipte + görev puanı).
static class SphereSim
{
    const int Neutral = 0, Bolt = 5, Track = 6, E = 5;
    static readonly int[] TypeCountWeights = { 10, 50, 27, 10, 3 };
    static readonly int[] TypeWeights = { 0, 21, 21, 21, 21, 10, 6 };
    const int ArcSplit = 10, TrackMin = 1, TrackMax = 3, Balance = 50;
    const int QuestChance = 20, QuestGrow = 5, QuestReward = 4;

    public sealed class Options
    {
        public int Deck = 45;        // 0: deste yok (yalnızca küre sınırı)
        public bool Smart = true;
        public bool Tracks = true;
        public bool Quests = true;
        public bool OpenHoles;      // bütün komşuları dolu delikte hat kısıtı aranmaz
        public string Name => (Deck == 0 ? "destesiz" : $"deste {Deck}") + (Tracks ? "" : ", hat yok") + (OpenHoles ? ", delik serbest" : "") + (Quests ? "" : ", görev yok") + (Smart ? "" : ", rastgele");
    }

    public sealed class Result
    {
        public int Score, Needs, QuestPoints, Placed, Perfects, Stuck, QuestsDone, QuestsStarted, Holes, ClosedHoles;
        public bool Full;
        public double LateNeighbors, LateMatch; // son %20 konuşta ortalama dolu komşu ve uyum oranı
    }

    // ---- Karo üretimi (Sim.cs ile aynı; TileGenerator'ın beş kenara genellenmiş kopyası) ----
    static int[] Generate(Random rng, int[] needEdges, bool tracks)
    {
        int typeCount = PickWeighted(rng, TypeCountWeights);
        if (typeCount == 4) typeCount = 4 + rng.Next(2);
        var pool = new List<int>(); var weights = new List<int>();
        for (int t = 1; t <= (tracks ? 6 : 5); t++) { pool.Add(t); weights.Add(BalancedWeight(t, needEdges)); }
        var types = new List<int>();
        for (int n = 0; n < Math.Min(typeCount, pool.Count); n++)
        {
            int i = PickWeighted(rng, weights); types.Add(pool[i]); pool.RemoveAt(i); weights.RemoveAt(i);
        }
        bool hasTrack = types.Remove(Track);
        while (types.Count > E) types.RemoveAt(types.Count - 1);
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

    // ---- Gruplar: blok = karodaki bitişik aynı tip kenarlar; uyan kenarlar blokları birleştirir ----
    sealed class Groups
    {
        readonly int[] parent, size;
        readonly int[,] blockOf; // (hücre, kenar) → blok; -1 yok
        int next;
        public Groups(int cells) { parent = new int[cells * E]; size = new int[cells * E]; blockOf = new int[cells, E]; for (int c = 0; c < cells; c++) for (int e = 0; e < E; e++) blockOf[c, e] = -1; }
        public int Find(int x) { while (parent[x] != x) x = parent[x] = parent[parent[x]]; return x; }
        public int Size(int root) => size[root];
        public int Block(int cell, int edge) => blockOf[cell, edge];
        public void AddTile(int cell, int[] t)
        {
            for (int i = 0; i < E; i++)
            {
                if (t[i] < 1 || t[i] > 5 || blockOf[cell, i] >= 0) continue;
                int b = next++; parent[b] = b; size[b] = 0;
                // Bloğu iki yöne yay.
                for (int k = 0, j = i; k < E && t[j] == t[i] && blockOf[cell, j] < 0; k++, j = (j + 1) % E) { blockOf[cell, j] = b; size[b]++; }
                for (int k = 0, j = (i + E - 1) % E; k < E && t[j] == t[i] && blockOf[cell, j] < 0; k++, j = (j + E - 1) % E) { blockOf[cell, j] = b; size[b]++; }
            }
        }
        public void Union(int a, int b) { a = Find(a); b = Find(b); if (a == b) return; parent[a] = b; size[b] += size[a]; }
    }

    public static Result Play(SphereGrid g, int seed, Options o)
    {
        var rng = new Random(seed);
        int n = g.Cells;
        var tile = new int[n][];
        int start = 0;
        tile[start] = new int[E];
        var groups = new Groups(n);
        var rewarded = new HashSet<int>();
        var energized = new HashSet<int>();
        var needEdges = new int[4];
        var frontier = new HashSet<int>(g.Adj[start]);
        var quests = new List<(int block, int target)>();
        var res = new Result();
        int left = o.Deck == 0 ? int.MaxValue : o.Deck, filled = 1, stuckRow = 0;
        var late = new List<(int nbs, int m)>();
        var hand = Generate(rng, needEdges, o.Tracks);
        var candidates = new List<(int cell, int rot, double value)>();
        while (left > 0 && filled < n)
        {
            candidates.Clear();
            var questRoots = new HashSet<int>(quests.Select(q => groups.Find(q.block)));
            foreach (int cell in frontier)
            {
                for (int rot = 0; rot < E; rot++)
                {
                    int matches = 0, neighbors = 0, bolts = 0, questHits = 0; bool ok = true;
                    bool hole = o.OpenHoles && g.Adj[cell].All(x => tile[x] != null);
                    for (int i = 0; i < E && ok; i++)
                    {
                        int nc = g.Adj[cell][i], ne = g.Back[cell][i];
                        if (tile[nc] == null) continue;
                        int mine = hand[(i - rot + E) % E], theirs = tile[nc][ne];
                        neighbors++;
                        if (mine == theirs)
                        {
                            matches++;
                            if (mine == Bolt) bolts++;
                            int b = groups.Block(nc, ne);
                            if (b >= 0 && questRoots.Contains(groups.Find(b))) questHits++;
                        }
                        else if (!hole && (mine == Track || theirs == Track)) ok = false;
                    }
                    if (!ok) continue;
                    double value = o.Smart ? matches + (matches == neighbors && neighbors == E ? 3 : 0) + 2 * bolts + 0.3 * neighbors + 1.5 * questHits : 0;
                    candidates.Add((cell, rot, value + rng.NextDouble() * 0.01));
                }
            }
            if (candidates.Count == 0)
            {
                res.Stuck++; stuckRow++;
                if (o.Deck > 0) left--;
                else if (stuckRow >= 30) break;
                if (left > 0) hand = Generate(rng, needEdges, o.Tracks);
                continue;
            }
            stuckRow = 0;
            var pick = o.Smart ? candidates.OrderByDescending(c => c.value).First() : candidates[rng.Next(candidates.Count)];
            var placed = new int[E];
            for (int i = 0; i < E; i++) placed[i] = hand[(i - pick.rot + E) % E];
            tile[pick.cell] = placed; filled++;
            frontier.Remove(pick.cell);
            groups.AddTile(pick.cell, placed);
            res.Placed++;
            if (o.Deck > 0) left--;
            int m = 0, nbs = 0;
            for (int i = 0; i < E; i++)
            {
                int nc = g.Adj[pick.cell][i], ne = g.Back[pick.cell][i];
                if (tile[nc] == null) { frontier.Add(nc); continue; }
                nbs++;
                if (tile[nc][ne] == placed[i])
                {
                    m++;
                    if (placed[i] == Bolt) { energized.Add(pick.cell); energized.Add(nc); }
                    int a = groups.Block(pick.cell, i), b = groups.Block(nc, ne);
                    if (a >= 0 && b >= 0) groups.Union(a, b);
                }
            }
            late.Add((nbs, m));
            // Kusursuz: yeni karo ve komşuları.
            foreach (int c in g.Adj[pick.cell].Prepend(pick.cell))
            {
                if (tile[c] == null || rewarded.Contains(c)) continue;
                bool perfect = true;
                for (int i = 0; i < E && perfect; i++) { int nc = g.Adj[c][i]; perfect = tile[nc] != null && tile[nc][g.Back[c][i]] == tile[c][i]; }
                if (perfect) { rewarded.Add(c); res.Perfects++; if (o.Deck > 0) left++; }
            }
            // Görevler.
            if (o.Quests)
            {
                for (int qi = quests.Count - 1; qi >= 0; qi--)
                    if (groups.Size(groups.Find(quests[qi].block)) >= quests[qi].target)
                    {
                        quests.RemoveAt(qi); res.QuestsDone++;
                        if (o.Deck > 0) left += QuestReward; else res.QuestPoints += QuestReward;
                    }
                if (rng.Next(100) < QuestChance)
                {
                    var blocks = Enumerable.Range(0, E).Where(i => placed[i] >= 1 && placed[i] <= 4).Select(i => groups.Block(pick.cell, i)).Distinct().ToList();
                    if (blocks.Count > 0)
                    {
                        int b = blocks[rng.Next(blocks.Count)];
                        quests.Add((b, groups.Size(groups.Find(b)) + QuestGrow)); res.QuestsStarted++;
                    }
                }
            }
            if (left > 0 && filled < n) hand = Generate(rng, needEdges, o.Tracks);
        }
        // İhtiyaçlar: enerjili karoya değen grup ×2.
        var needs = new int[4];
        var roots = new Dictionary<int, (int type, bool energized)>();
        for (int c = 0; c < n; c++)
        {
            if (tile[c] == null) continue;
            for (int i = 0; i < E; i++)
            {
                int b = groups.Block(c, i); if (b < 0) continue;
                int r = groups.Find(b);
                roots.TryGetValue(r, out var info);
                roots[r] = (tile[c][i], info.energized || energized.Contains(c));
            }
        }
        foreach (var kv in roots)
            if (kv.Value.type >= 1 && kv.Value.type <= 4) needs[kv.Value.type - 1] += groups.Size(kv.Key) * (kv.Value.energized ? 2 : 1);
        res.Needs = needs.Min();
        res.Score = res.Needs + res.QuestPoints;
        res.Full = filled == n;
        res.Holes = n - filled;
        res.ClosedHoles = Enumerable.Range(0, n).Count(c => tile[c] == null && g.Adj[c].All(x => tile[x] != null));
        var tail = late.Skip(late.Count * 4 / 5).ToList();
        if (tail.Count > 0) { res.LateNeighbors = tail.Average(t => t.nbs); res.LateMatch = (double)tail.Sum(t => t.m) / Math.Max(1, tail.Sum(t => t.nbs)); }
        return res;
    }

    public static void Report(Dictionary<int, SphereGrid> grids, int games)
    {
        void Row(SphereGrid g, Options o)
        {
            var rs = Enumerable.Range(1, games).Select(s => Play(g, 1000 + s, o)).ToList();
            var sc = rs.Select(r => r.Score).OrderBy(x => x).ToList();
            Console.WriteLine($"{g.Cells,4} | {o.Name,-26} | {sc.Average(),5:0.0} ({sc[games / 10],3}–{sc[games * 9 / 10],3}) | {rs.Average(r => r.QuestPoints),5:0.0} | {rs.Average(r => r.Placed),6:0.0} | %{100.0 * rs.Count(r => r.Full) / games,3:0} | {rs.Average(r => r.Holes),5:0.0} | {rs.Average(r => r.ClosedHoles),4:0.0} | {rs.Average(r => r.Stuck),4:0.0} | {rs.Average(r => r.Perfects),5:0.0} | {rs.Average(r => r.QuestsDone),4:0.0}/{rs.Average(r => r.QuestsStarted),4:0.0} | {rs.Average(r => r.LateNeighbors),4:0.0} | %{100 * rs.Average(r => r.LateMatch),2:0}");
        }
        Console.WriteLine($"\n== Bot oyunları ({games} oyun / satır) ==");
        Console.WriteLine("Hücre| Kip                        | Skor (p10–p90)  | Görev puanı | Konan | Dolu | Boş  | Kapalı delik | Takılma | Kusursuz | Görev biten/açılan | Son %20: dolu komşu | uyum");
        foreach (int n in new[] { 2, 3, 4 })
        {
            var g = grids[n];
            foreach (int deck in new[] { 45, 0 }) Row(g, new Options { Deck = deck });
            Row(g, new Options { Deck = 45, Smart = false });
            Row(g, new Options { Deck = 0, Tracks = false });
            Row(g, new Options { Deck = 0, OpenHoles = true });
            Row(g, new Options { Deck = 0, OpenHoles = true, Smart = false });
        }
        Console.WriteLine("\n-- 96 hücre: deste taraması --");
        foreach (int deck in new[] { 30, 45, 55, 65, 75 }) Row(grids[2], new Options { Deck = deck, OpenHoles = true });
        Console.WriteLine("\n-- 216 hücre: deste taraması --");
        foreach (int deck in new[] { 80, 100, 120, 140 }) Row(grids[3], new Options { Deck = deck, OpenHoles = true });
    }
}
