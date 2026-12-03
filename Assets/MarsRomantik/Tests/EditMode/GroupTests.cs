using System;
using System.Collections.Generic;
using System.Linq;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;
using NUnit.Framework;

using static MarsRomantik.Tests.EditMode.TestKit;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>M2-1 testleri: element blokları ve grupları (GDD bölüm 6).</summary>
    public class GroupTests
    {
        // Karo yazımı: kenar 0'dan 4'e (taban, sol alt, sol üst, sağ üst, sağ alt) birer harf.
        // N Nötr, C Daire, T Üçgen, S Kare, X Artı, B Şimşek, H Hat.
        private static int[] Blocks(string edges, out int count)
        {
            var blocks = new int[5];
            count = ElementGroups.ComputeBlocks(T(edges), blocks);
            return blocks;
        }

        private static void Place(CellMap map, CellCoord cell, string edges)
        {
            Assert.AreEqual(PlacementResult.Ok, map.TryPlace(cell, T(edges)), cell + " " + edges);
        }

        private static ElementGroup GroupAt(CellMap map, CellCoord cell, int edge)
        {
            Assert.IsTrue(map.Groups.TryGetGroup(cell, (CellEdge)edge, out ElementGroup group), cell + " " + edge);
            return group;
        }

        // Halka (döngü) senaryosu için hücreler: X = At(0); X'in kenar 1'i At(4)'e, kenar 3'ü X3'e bakar.
        private static readonly CellCoord X = At(0);
        private static readonly CellCoord P = At(4);        // X'e kenar 2'siyle bakar
        private static readonly CellCoord R1 = At(4, 1);    // P'nin kenar 1 komşusu
        private static readonly CellCoord R2 = At(4, 1, 1); // R1'in kenar 1 komşusu (X'in kenar 2 komşusu)
        private static readonly CellCoord X3 = At(0, 3);    // X'in kenar 3 komşusu

        // ---------- Bloklar ----------

        [Test]
        public void Blocks_AdjacentEdgesOfOneType_AreOneBlock_AndEdgesFourAndZeroAreAdjacent()
        {
            int[] blocks = Blocks("CCNNC", out int count);
            Assert.AreEqual(1, count, "4, 0 ve 1 numaralı Daire kenarları tek blok.");
            Assert.AreEqual(blocks[0], blocks[1]);
            Assert.AreEqual(blocks[0], blocks[4]);
            Assert.AreEqual(-1, blocks[2], "Nötr blok oluşturmaz.");

            blocks = Blocks("CCTTC", out count);
            Assert.AreEqual(2, count, "4, 0, 1 Daire (4–0 sarar) ve 2, 3 Üçgen.");
            Assert.AreEqual(blocks[4], blocks[1]);
            Assert.AreNotEqual(blocks[1], blocks[2]);
            Assert.AreEqual(blocks[2], blocks[3]);
        }

        [Test]
        public void Blocks_NonAdjacentEdgesOfOneType_AreSeparateBlocks()
        {
            int[] blocks = Blocks("XNXNN", out int count);
            Assert.AreEqual(2, count, "0 ve 2 numaralı Artı kenarları iki ayrı blok.");
            Assert.AreNotEqual(blocks[0], blocks[2]);

            Blocks("CTCTX", out count);
            Assert.AreEqual(5, count, "Sırayla değişen tipler beş ayrı blok.");
        }

        [Test]
        public void Blocks_FiveEdgesOfOneElement_AreOneBlockOfFive_ForAllFiveElements()
        {
            foreach (EdgeType type in new[] { EdgeType.Circle, EdgeType.Triangle, EdgeType.Square, EdgeType.Cross, EdgeType.Bolt })
            {
                var blocks = new int[5];
                Assert.AreEqual(1, ElementGroups.ComputeBlocks(Tile.Uniform(type), blocks), type.ToString());
                CollectionAssert.AreEqual(new[] { 0, 0, 0, 0, 0 }, blocks, type.ToString());
            }
            Blocks("NNNNN", out int neutral);
            Assert.AreEqual(0, neutral, "Nötr karo blok oluşturmaz.");
            int[] track = Blocks("HHNHN", out int trackCount);
            Assert.AreEqual(0, trackCount, "Hat blok oluşturmaz (hatlar map.Tracks'te).");
            Assert.IsTrue(track.All(b => b == -1));
            Blocks("CTSXB", out int five);
            Assert.AreEqual(5, five, "Beş element, beş blok.");
        }

        // Bağımsız blok hesabı (uygulamaya dayanmaz): beş kenar üzerinde küçük bir birleşim; i ile i+1 (4 ile 0 dahil)
        // aynı elementse aynı blok. Sonuç kenar başına blok temsilcisi (en küçük kenar), element değilse −1.
        private static int[] OracleBlocks(Tile tile)
        {
            var parent = new[] { 0, 1, 2, 3, 4 };
            int Find(int x)
            {
                while (parent[x] != x)
                {
                    x = parent[x];
                }
                return x;
            }
            for (int i = 0; i < 5; i++)
            {
                EdgeType a = tile[(CellEdge)i];
                EdgeType b = tile[(CellEdge)((i + 1) % 5)];
                if (EdgeTypes.IsElement(a) && a == b)
                {
                    int ra = Find(i);
                    int rb = Find((i + 1) % 5);
                    parent[Math.Max(ra, rb)] = Math.Min(ra, rb);
                }
            }
            var result = new int[5];
            for (int i = 0; i < 5; i++)
            {
                result[i] = EdgeTypes.IsElement(tile[(CellEdge)i]) ? Find(i) : -1;
            }
            return result;
        }

        [Test]
        public void ComputeBlocks_MatchesAnIndependentOracle_ForEveryPossibleTile()
        {
            var types = new EdgeType[5];
            var blocks = new int[5];
            int total = 1;
            for (int i = 0; i < 5; i++)
            {
                total *= EdgeTypes.Count;
            }
            for (int code = 0; code < total; code++)
            {
                int rest = code;
                for (int i = 0; i < 5; i++)
                {
                    types[i] = (EdgeType)(rest % EdgeTypes.Count);
                    rest /= EdgeTypes.Count;
                }
                Tile tile = Tile.FromEdges(types);
                int count = ElementGroups.ComputeBlocks(tile, blocks);
                int[] oracle = OracleBlocks(tile);
                // Aynı bölümleme: iki kenar uygulamada aynı bloktaysa kâhinde de aynı blokta (ve tersi).
                for (int a = 0; a < 5; a++)
                {
                    if ((blocks[a] < 0) != (oracle[a] < 0))
                    {
                        Assert.Fail(tile + ": kenar " + a);
                    }
                    for (int b = a + 1; b < 5; b++)
                    {
                        if (blocks[a] >= 0 && blocks[b] >= 0 && (blocks[a] == blocks[b]) != (oracle[a] == oracle[b]))
                        {
                            Assert.Fail(tile + ": kenar " + a + " ve " + b);
                        }
                    }
                }
                int expectedCount = oracle.Where(o => o >= 0).Distinct().Count();
                if (count != expectedCount)
                {
                    Assert.Fail(tile + ": blok sayısı " + count + ", beklenen " + expectedCount);
                }
            }
        }

        // ---------- Gruplar ----------

        [Test]
        public void Group_ALoneBlock_IsAGroup_SizeIsItsEdgeCount_OpenEdgesFaceEmptyCells()
        {
            var map = new CellMap();
            Assert.AreEqual(0, map.Groups.GroupCount, "Başlangıç karosu Nötr.");
            Place(map, P, "TTTNN"); // kenar 3 başlangıca (Nötr) bakar
            Assert.AreEqual(1, map.Groups.GroupCount);
            ElementGroup group = GroupAt(map, P, 1);
            Assert.AreEqual(EdgeType.Triangle, group.Type);
            Assert.AreEqual(3, group.Size, "Grup büyüklüğü kenar sayısıdır.");
            Assert.AreEqual(1, group.BlockCount);
            Assert.AreEqual(3, group.OpenEdges, "Üç Üçgen kenarı da boş hücreye bakıyor.");
            Assert.IsFalse(group.IsClosed);
            Assert.IsFalse(map.Groups.TryGetGroup(P, CellEdge.UpperRight, out _), "Nötr kenarın grubu yok.");
        }

        [Test]
        public void Group_MatchingEdgesJoinBlocks_MismatchedDoNot_NeutralNeverGroups()
        {
            var map = new CellMap();
            Place(map, P, "NCNNN");  // kenar 1 Daire, R1'e bakıyor
            Place(map, R1, "NNCNN"); // kenar 2 Daire, P'ye bakıyor: uyumlu
            Assert.AreEqual(1, map.Groups.GroupCount, "Uyumlu iki kenarın blokları aynı grupta.");
            ElementGroup joined = GroupAt(map, P, 1);
            Assert.AreEqual(joined.Id, GroupAt(map, R1, 2).Id);
            Assert.AreEqual(2, joined.Size);
            Assert.AreEqual(2, joined.BlockCount);
            Assert.AreEqual(0, joined.OpenEdges);
            Assert.IsTrue(joined.IsClosed, "Açık kenarı kalmayan grup kapalı.");

            var other = new CellMap();
            Place(other, P, "NCNNN");
            Place(other, R1, "NNTNN"); // Daire–Üçgen: uyumsuz
            Assert.AreEqual(2, other.Groups.GroupCount, "Uyumsuz kenar grupları birleştirmez.");
            Assert.AreEqual(0, GroupAt(other, P, 1).OpenEdges, "Dolu hücreye bakan kenar açık değil.");

            var neutral = new CellMap();
            Place(neutral, P, "NNNNN");
            Place(neutral, R1, "NNNNN");
            Assert.AreEqual(0, neutral.Groups.GroupCount, "Nötr–Nötr uyumludur ama grup oluşturmaz.");
        }

        [Test]
        public void Group_OneMoveCanJoinSeveralGroups()
        {
            var map = new CellMap();
            Place(map, P, "NNCNN");     // kenar 2 X'e bakıyor
            Place(map, At(1), "NNNCN"); // kenar 3 X'e bakıyor
            Assert.AreEqual(X, At(1).Neighbor(CellEdge.UpperRight));
            Assert.AreEqual(2, map.Groups.GroupCount);
            Place(map, X, "CCNNC"); // 4, 0, 1 tek blok: P (kenar 1) ve At(1) (kenar 4) gruplarını birleştirir
            Assert.AreEqual(1, map.Groups.GroupCount);
            ElementGroup group = GroupAt(map, X, 1);
            Assert.AreEqual(5, group.Size);
            Assert.AreEqual(3, group.BlockCount);
            Assert.AreEqual(0, group.OpenEdges, "X'in kenar 0'ı da dolu başlangıca bakar.");
            Assert.AreEqual(group.Id, GroupAt(map, P, 2).Id);
            Assert.AreEqual(group.Id, GroupAt(map, At(1), 3).Id);
        }

        [Test]
        public void Group_TwoSeparateBlocksOfOneTile_JoinedFromOutside_AreOneGroup()
        {
            // Halka: P – R1 – R2 – X3 bir grup; X'in kenar 1'i P'ye, kenar 3'ü X3'e bakar.
            var map = new CellMap();
            Place(map, P, "NCCNN");
            Place(map, R1, "NCCNN");
            Place(map, R2, "CCCNN");
            Place(map, X3, "CNNNC");
            Assert.AreEqual(X, R2.Neighbor(CellEdge.LowerLeft));
            Assert.AreEqual(X, X3.Neighbor(CellEdge.LowerRight));
            Assert.AreEqual(1, map.Groups.GroupCount);
            ElementGroup before = GroupAt(map, P, 1);
            Assert.AreEqual(9, before.Size);
            Assert.AreEqual(3, before.OpenEdges, "Üçü de boş X'e bakıyor.");

            // X'teki karonun kenar 1 ve 3'ü bitişik değil: iki ayrı blok, ikisi de aynı gruba katılır.
            Place(map, X, "NCNCN");
            Assert.AreEqual(1, map.Groups.GroupCount);
            Assert.AreNotEqual(map.Groups.BlockAt(X, CellEdge.LowerLeft), map.Groups.BlockAt(X, CellEdge.UpperRight), "Karoda iki ayrı blok.");
            ElementGroup after = GroupAt(map, X, 1);
            Assert.AreEqual(after.Id, GroupAt(map, X, 3).Id, "Dışarıdan birleşip tek grup.");
            Assert.AreEqual(11, after.Size);
            Assert.AreEqual(6, after.BlockCount);
            Assert.AreEqual(0, after.OpenEdges, "R2'deki uyumsuz kenar da X dolunca kapandı.");
            Assert.IsTrue(after.IsClosed);
        }

        [Test]
        public void Map_TryRemove_OnlyTakesBackTheLastPlacement_AndRestoresTheGroups()
        {
            var map = new CellMap();
            Place(map, P, "NCNNN");
            string oneTile = Canonical(map);
            Place(map, R1, "NNCNN");
            Assert.IsFalse(map.TryRemove(P), "Yalnızca son konan karo kaldırılabilir.");
            Assert.AreEqual(3, map.Count, "Hiçbir şey kalkmadı.");
            Assert.IsTrue(map.TryRemove(R1));
            Assert.AreEqual(oneTile, Canonical(map), "Gruplar yerleştirmeden önceki haline döner.");
            Assert.AreEqual(1, GroupAt(map, P, 1).OpenEdges, "Kenar yeniden açık.");
        }
        // ---------- Artımlı güncelleme = baştan hesap ----------

        [Test]
        public void Incremental_MatchesAFullRecount_AndUndoRestoresIt_OverRealGames()
        {
            int multiMerges = 0;
            int energizedMoves = 0;
            foreach (int seed in new[] { 1, 42, 2026 })
            {
                var session = new PlacementSession(new TileDeck(seed, GameConfig.Default));
                int moves = 0;
                while (session.HasHand && moves < 60)
                {
                    if (!BestFit(session, out CellCoord cell, out int rotation))
                    {
                        if (!session.TrySendHandToBottom())
                        {
                            break; // konacak yer de gönderecek karo da yok
                        }
                        continue;
                    }
                    for (int r = 0; r < rotation; r++)
                    {
                        session.RotateHandClockwise();
                    }
                    string before = Canonical(session.Map);
                    int blocksBefore = session.Map.Groups.BlockCount;
                    int groupsBefore = session.Map.Groups.GroupCount;
                    int energizedBefore = session.Map.Groups.EnergizedTileCount;
                    Assert.AreEqual(Recount(session.Map), before, $"tohum {seed}, hamle {moves}: önce");
                    if (session.TilesLeft > 1)
                    {
                        Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(cell));
                        Assert.AreEqual(Recount(session.Map), Canonical(session.Map), $"tohum {seed}, hamle {moves}: sonra");
                        Assert.IsTrue(session.TryUndo());
                        Assert.AreEqual(before, Canonical(session.Map), $"tohum {seed}, hamle {moves}: geri alınca aynı");
                        Assert.AreEqual(blocksBefore, session.Map.Groups.BlockCount, "Geri almada bloklar atılır.");
                    }
                    int newBlocks;
                    {
                        var scratch = new int[5];
                        newBlocks = ElementGroups.ComputeBlocks(session.Hand, scratch);
                    }
                    Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(cell));
                    Assert.AreEqual(Recount(session.Map), Canonical(session.Map), $"tohum {seed}, hamle {moves}");
                    if (session.Map.Groups.EnergizedTileCount > energizedBefore)
                    {
                        energizedMoves++; // bu hamle bir Şimşek eşleşmesi kurdu
                    }
                    if (groupsBefore + newBlocks - session.Map.Groups.GroupCount >= 2)
                    {
                        multiMerges++; // tek hamlede en az iki birleşme
                    }
                    moves++;
                }
                Assert.Greater(session.Map.Groups.GroupCount, 0);
                Assert.Less(session.Map.Groups.GroupCount, session.Map.Groups.BlockCount, $"tohum {seed}: birleşme olmalı.");
            }
            Assert.Greater(multiMerges, 0, "Gerçek oyunlarda tek hamlede birden çok birleşme de denenmeli.");
            // Enerji kalktı (2026-11-20): varsayılan destede Şimşek yok; enerji artımlı hesabı birim testlerde sınanır.
        }

        // En çok uyumlu kenar veren hücre ve dönüş (birleşmeleri çoğaltmak için).
        internal static bool BestFit(PlacementSession session, out CellCoord best, out int bestRotation)
        {
            best = default;
            bestRotation = 0;
            int bestScore = -1;
            Tile hand = session.Hand;
            foreach (CellCoord cell in session.Map.GetFrontierSorted())
            {
                for (int rotation = 0; rotation < 5; rotation++)
                {
                    Tile rotated = hand.RotatedClockwise(rotation);
                    if (session.Map.CheckPlacement(cell, rotated) != PlacementResult.Ok)
                    {
                        continue;
                    }
                    int score = session.Map.GetEdgeFits(cell, rotated).Count(f => f == EdgeFit.Match);
                    if (score > bestScore)
                    {
                        bestScore = score;
                        best = cell;
                        bestRotation = rotation;
                    }
                }
            }
            return bestScore >= 0;
        }

        // Artımlı yapının grupları, karşılaştırılabilir biçimde: her grup üyeleri (hücre:kenar), tip, büyüklük, açık kenar,
        // blok sayısı; gruplar ilk üyeye göre sıralı.
        internal static string Canonical(CellMap map)
        {
            var members = new Dictionary<int, List<string>>();
            var info = new Dictionary<int, ElementGroup>();
            foreach (CellCoord cell in map.OccupiedCells)
            {
                for (int i = 0; i < 5; i++)
                {
                    if (map.Groups.TryGetGroup(cell, (CellEdge)i, out ElementGroup group))
                    {
                        if (!members.TryGetValue(group.Id, out List<string> list))
                        {
                            members[group.Id] = list = new List<string>();
                            info[group.Id] = group;
                        }
                        list.Add(cell + ":" + i);
                    }
                }
            }
            Assert.AreEqual(members.Count, map.Groups.GroupCount, "GroupCount gerçek grup sayısıyla aynı.");
            // GetGroups da aynı grupları vermeli (geri almadan sonra artık kök kalmamalı).
            List<ElementGroup> listed = map.Groups.GetGroups();
            Assert.AreEqual(members.Count, listed.Count, "GetGroups yalnızca haritadaki grupları verir.");
            foreach (ElementGroup g in listed)
            {
                Assert.IsTrue(info.TryGetValue(g.Id, out ElementGroup seen), "Haritada üyesi olmayan grup: " + g.Id);
                Assert.AreEqual(seen.Size, g.Size);
                Assert.AreEqual(seen.OpenEdges, g.OpenEdges);
                Assert.AreEqual(seen.BlockCount, g.BlockCount);
                Assert.AreEqual(seen.IsEnergized, g.IsEnergized);
            }
            return Describe(members.Select(pair =>
            {
                ElementGroup g = info[pair.Key];
                return (pair.Value, g.Type, g.Size, g.OpenEdges, g.BlockCount, g.IsEnergized);
            }));
        }

        // Aynı grupları haritanın tamamından baştan hesaplar (yalnızca test için, artımlı değil).
        internal static string Recount(CellMap map)
        {
            var parent = new Dictionary<string, string>();
            string Find(string x)
            {
                while (parent[x] != x)
                {
                    x = parent[x];
                }
                return x;
            }
            var blocksOf = new Dictionary<CellCoord, int[]>();
            foreach (CellCoord cell in map.OccupiedCells)
            {
                map.TryGetTile(cell, out Tile tile);
                int[] blocks = map.IsAdaptive(cell)
                    ? Enumerable.Range(0, 5).Select(i => tile[(CellEdge)i] >= EdgeType.Circle && tile[(CellEdge)i] <= EdgeType.Bolt
                        ? (int)tile[(CellEdge)i] : -1).ToArray() // bukalemun: aynı renk karonun içinden birleşir
                    : OracleBlocks(tile); // uygulamanın blok hesabına dayanmaz
                blocksOf[cell] = blocks;
                foreach (int b in blocks.Where(b => b >= 0))
                {
                    parent[cell + "#" + b] = cell + "#" + b;
                }
            }
            foreach (CellCoord cell in map.OccupiedCells)
            {
                map.TryGetTile(cell, out Tile tile);
                for (int i = 0; i < 5; i++)
                {
                    var direction = (CellEdge)i;
                    CellCoord other = cell.Neighbor(direction);
                    if (blocksOf[cell][i] >= 0 && map.TryGetTile(other, out Tile neighbor)
                        && neighbor[CellEdges.Opposite(direction)] == tile[direction])
                    {
                        string a = Find(cell + "#" + blocksOf[cell][i]);
                        string b = Find(other + "#" + blocksOf[other][(int)CellEdges.Opposite(direction)]);
                        if (a != b)
                        {
                            parent[a] = b;
                        }
                    }
                }
            }
            // Enerjili karolar: bir Şimşek kenarı komşunun Şimşek kenarıyla uyumlu.
            var energized = new HashSet<CellCoord>();
            foreach (CellCoord cell in map.OccupiedCells)
            {
                map.TryGetTile(cell, out Tile tile);
                for (int i = 0; i < 5; i++)
                {
                    var direction = (CellEdge)i;
                    if (tile[direction] == EdgeType.Bolt && map.TryGetTile(cell.Neighbor(direction), out Tile neighbor)
                        && neighbor[CellEdges.Opposite(direction)] == EdgeType.Bolt)
                    {
                        energized.Add(cell);
                    }
                }
            }
            var groups = new Dictionary<string, (List<string> members, EdgeType type, int open, HashSet<string> blocks, bool energized)>();
            foreach (CellCoord cell in map.OccupiedCells)
            {
                map.TryGetTile(cell, out Tile tile);
                for (int i = 0; i < 5; i++)
                {
                    int block = blocksOf[cell][i];
                    if (block < 0)
                    {
                        continue;
                    }
                    string node = cell + "#" + block;
                    string root = Find(node);
                    if (!groups.TryGetValue(root, out var group))
                    {
                        group = (new List<string>(), tile[(CellEdge)i], 0, new HashSet<string>(), false);
                    }
                    group.members.Add(cell + ":" + i);
                    group.blocks.Add(node);
                    group.energized |= energized.Contains(cell); // grubun kenarı enerjili karoda
                    if (!map.IsOccupied(cell.Neighbor((CellEdge)i)))
                    {
                        group.open++;
                    }
                    groups[root] = group;
                }
            }
            return Describe(groups.Values.Select(g => (g.members, g.type, g.members.Count, g.open, g.blocks.Count, g.energized)));
        }

        private static string Describe(IEnumerable<(List<string> members, EdgeType type, int size, int open, int blocks, bool energized)> groups)
        {
            var lines = new List<string>();
            foreach (var group in groups)
            {
                group.members.Sort(StringComparer.Ordinal);
                lines.Add(group.type + " " + group.size + " açık " + group.open + " blok " + group.blocks
                    + (group.energized ? " enerjili" : "") + " [" + string.Join(" ", group.members) + "]");
            }
            lines.Sort(StringComparer.Ordinal);
            return string.Join("\n", lines);
        }
    }
}
