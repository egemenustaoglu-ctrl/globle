using System;
using System.Collections.Generic;
using System.Linq;
using MarsRomantik.Core.Hex;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;
using NUnit.Framework;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>M2-1 testleri: element blokları ve grupları (GDD bölüm 6).</summary>
    public class GroupTests
    {
        // Karo yazımı: kenar 0'dan 5'e (Doğu, Güneydoğu, Güneybatı, Batı, Kuzeybatı, Kuzeydoğu) birer harf.
        // N Nötr, C Daire, T Üçgen, S Kare, X Artı, B Şimşek, H Hat.
        private static Tile T(string edges) => TileText.Parse(edges);

        private static int[] Blocks(string edges, out int count)
        {
            var blocks = new int[6];
            count = ElementGroups.ComputeBlocks(T(edges), blocks);
            return blocks;
        }

        private static void Place(HexMap map, int q, int r, string edges)
        {
            Assert.AreEqual(PlacementResult.Ok, map.TryPlace(new HexCoord(q, r), T(edges)), edges);
        }

        private static ElementGroup GroupAt(HexMap map, int q, int r, HexDirection edge)
        {
            Assert.IsTrue(map.Groups.TryGetGroup(new HexCoord(q, r), edge, out ElementGroup group), $"({q},{r}) {edge}");
            return group;
        }

        // ---------- Bloklar ----------

        [Test]
        public void Blocks_AdjacentEdgesOfOneType_AreOneBlock_AndEdgesFiveAndZeroAreAdjacent()
        {
            int[] blocks = Blocks("CCNNNC", out int count);
            Assert.AreEqual(1, count, "5, 0 ve 1 numaralı Daire kenarları tek blok.");
            Assert.AreEqual(blocks[0], blocks[1]);
            Assert.AreEqual(blocks[0], blocks[5]);
            Assert.AreEqual(-1, blocks[2], "Nötr blok oluşturmaz.");

            blocks = Blocks("CCTTCC", out count);
            Assert.AreEqual(2, count, "4, 5, 0, 1 Daire (5–0 sarar) ve 2, 3 Üçgen.");
            Assert.AreEqual(blocks[4], blocks[1]);
            Assert.AreNotEqual(blocks[1], blocks[2]);
            Assert.AreEqual(blocks[2], blocks[3]);
        }

        [Test]
        public void Blocks_NonAdjacentEdgesOfOneType_AreSeparateBlocks()
        {
            int[] blocks = Blocks("XNXNXN", out int count);
            Assert.AreEqual(3, count, "0, 2, 4 numaralı Artı kenarları üç ayrı blok.");
            Assert.AreEqual(3, new HashSet<int> { blocks[0], blocks[2], blocks[4] }.Count);

            Blocks("CTCTCT", out count);
            Assert.AreEqual(6, count, "Sırayla değişen tipler altı ayrı blok.");
        }

        [Test]
        public void Blocks_SixEdgesOfOneElement_AreOneBlockOfSix_ForAllFiveElements()
        {
            foreach (EdgeType type in new[] { EdgeType.Circle, EdgeType.Triangle, EdgeType.Square, EdgeType.Cross, EdgeType.Bolt })
            {
                var blocks = new int[6];
                Assert.AreEqual(1, ElementGroups.ComputeBlocks(Tile.Uniform(type), blocks), type.ToString());
                CollectionAssert.AreEqual(new[] { 0, 0, 0, 0, 0, 0 }, blocks, type.ToString());
            }
            Blocks("NNNNNN", out int neutral);
            Assert.AreEqual(0, neutral, "Nötr karo blok oluşturmaz.");
            int[] track = Blocks("HHNHNN", out int trackCount);
            Assert.AreEqual(0, trackCount, "Hat blok oluşturmaz (hatlar map.Tracks'te).");
            Assert.IsTrue(track.All(b => b == -1));
            Blocks("CTSXBN", out int five);
            Assert.AreEqual(5, five, "Beş element, beş blok.");
        }

        // Bağımsız blok hesabı (uygulamaya dayanmaz): altı kenar üzerinde küçük bir birleşim; i ile i+1 (5 ile 0 dahil)
        // aynı elementse aynı blok. Sonuç kenar başına blok temsilcisi (en küçük kenar), element değilse −1.
        private static int[] OracleBlocks(Tile tile)
        {
            var parent = new[] { 0, 1, 2, 3, 4, 5 };
            int Find(int x)
            {
                while (parent[x] != x)
                {
                    x = parent[x];
                }
                return x;
            }
            for (int i = 0; i < 6; i++)
            {
                EdgeType a = tile[(HexDirection)i];
                EdgeType b = tile[(HexDirection)((i + 1) % 6)];
                if (EdgeTypes.IsElement(a) && a == b)
                {
                    int ra = Find(i);
                    int rb = Find((i + 1) % 6);
                    parent[Math.Max(ra, rb)] = Math.Min(ra, rb);
                }
            }
            var result = new int[6];
            for (int i = 0; i < 6; i++)
            {
                result[i] = EdgeTypes.IsElement(tile[(HexDirection)i]) ? Find(i) : -1;
            }
            return result;
        }

        [Test]
        public void ComputeBlocks_MatchesAnIndependentOracle_ForEveryPossibleTile()
        {
            var types = new EdgeType[6];
            var blocks = new int[6];
            int total = 1;
            for (int i = 0; i < 6; i++)
            {
                total *= EdgeTypes.Count;
            }
            for (int code = 0; code < total; code++)
            {
                int rest = code;
                for (int i = 0; i < 6; i++)
                {
                    types[i] = (EdgeType)(rest % EdgeTypes.Count);
                    rest /= EdgeTypes.Count;
                }
                Tile tile = Tile.FromEdges(types);
                int count = ElementGroups.ComputeBlocks(tile, blocks);
                int[] oracle = OracleBlocks(tile);
                // Aynı bölümleme: iki kenar uygulamada aynı bloktaysa kâhinde de aynı blokta (ve tersi).
                for (int a = 0; a < 6; a++)
                {
                    if ((blocks[a] < 0) != (oracle[a] < 0))
                    {
                        Assert.Fail(tile + ": kenar " + a);
                    }
                    for (int b = a + 1; b < 6; b++)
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
            var map = new HexMap();
            Assert.AreEqual(0, map.Groups.GroupCount, "Başlangıç karosu Nötr.");
            Place(map, 1, 0, "TTTNNN");
            Assert.AreEqual(1, map.Groups.GroupCount);
            ElementGroup group = GroupAt(map, 1, 0, HexDirection.SouthEast);
            Assert.AreEqual(EdgeType.Triangle, group.Type);
            Assert.AreEqual(3, group.Size, "Grup büyüklüğü kenar sayısıdır.");
            Assert.AreEqual(1, group.BlockCount);
            Assert.AreEqual(3, group.OpenEdges, "Üç Üçgen kenarı da boş hücreye bakıyor.");
            Assert.IsFalse(group.IsClosed);
            Assert.IsFalse(map.Groups.TryGetGroup(new HexCoord(1, 0), HexDirection.West, out _), "Nötr kenarın grubu yok.");
        }

        [Test]
        public void Group_MatchingEdgesJoinBlocks_MismatchedDoNot_NeutralNeverGroups()
        {
            var map = new HexMap();
            Place(map, 1, 0, "CNNNNN"); // Doğu kenarı Daire, (2,0)'a bakıyor
            Place(map, 2, 0, "NNNCNN"); // Batı kenarı Daire, (1,0)'a bakıyor: uyumlu
            Assert.AreEqual(1, map.Groups.GroupCount, "Uyumlu iki kenarın blokları aynı grupta.");
            ElementGroup joined = GroupAt(map, 1, 0, HexDirection.East);
            Assert.AreEqual(joined.Id, GroupAt(map, 2, 0, HexDirection.West).Id);
            Assert.AreEqual(2, joined.Size);
            Assert.AreEqual(2, joined.BlockCount);
            Assert.AreEqual(0, joined.OpenEdges);
            Assert.IsTrue(joined.IsClosed, "Açık kenarı kalmayan grup kapalı.");

            var other = new HexMap();
            Place(other, 1, 0, "CNNNNN");
            Place(other, 2, 0, "NNNTNN"); // Daire–Üçgen: uyumsuz
            Assert.AreEqual(2, other.Groups.GroupCount, "Uyumsuz kenar grupları birleştirmez.");
            Assert.AreEqual(0, GroupAt(other, 1, 0, HexDirection.East).OpenEdges, "Dolu hücreye bakan kenar açık değil.");

            var neutral = new HexMap();
            Place(neutral, 1, 0, "NNNNNN");
            Place(neutral, 2, 0, "NNNNNN");
            Assert.AreEqual(0, neutral.Groups.GroupCount, "Nötr–Nötr uyumludur ama grup oluşturmaz.");
        }

        [Test]
        public void Group_OneMoveCanJoinSeveralGroups()
        {
            var map = new HexMap();
            Place(map, 1, 0, "CNNNNN"); // Doğu kenarı (2,0)'a bakıyor
            Place(map, 1, 1, "NNNNNC"); // Kuzeydoğu kenarı (2,0)'a bakıyor
            Assert.AreEqual(2, map.Groups.GroupCount);
            Place(map, 2, 0, "NNCCNN"); // Güneybatı ve Batı (bitişik, tek blok) iki grubu birleştirir
            Assert.AreEqual(1, map.Groups.GroupCount);
            ElementGroup group = GroupAt(map, 2, 0, HexDirection.West);
            Assert.AreEqual(4, group.Size);
            Assert.AreEqual(3, group.BlockCount);
            Assert.AreEqual(0, group.OpenEdges);
            Assert.AreEqual(group.Id, GroupAt(map, 1, 1, HexDirection.NorthEast).Id);
            Assert.AreEqual(group.Id, GroupAt(map, 1, 0, HexDirection.East).Id);
        }

        [Test]
        public void Group_TwoSeparateBlocksOfOneTile_JoinedFromOutside_AreOneGroup()
        {
            var map = new HexMap();
            Place(map, 1, 0, "CCNNNN"); // Doğu (2,0)'a, Güneydoğu (1,1)'e bakar
            Place(map, 1, 1, "CNNNCC"); // Kuzeybatı (1,0) ile, Doğu (2,1) ile uyumlu; Kuzeydoğu (2,0)'a bakar
            Place(map, 2, 1, "NNNCCN"); // Batı (1,1) ile uyumlu; Kuzeybatı (2,0)'a bakar
            Assert.AreEqual(1, map.Groups.GroupCount);
            ElementGroup before = GroupAt(map, 1, 1, HexDirection.East);
            Assert.AreEqual(7, before.Size);
            Assert.AreEqual(3, before.OpenEdges, "Üçü de boş (2,0)'a bakıyor.");

            // (2,0)'daki karonun Güneydoğu ve Batı kenarları bitişik değil: iki ayrı blok, ikisi de aynı gruba katılır.
            Place(map, 2, 0, "NCNCNN");
            Assert.AreEqual(1, map.Groups.GroupCount);
            Assert.AreNotEqual(map.Groups.BlockAt(new HexCoord(2, 0), HexDirection.SouthEast),
                map.Groups.BlockAt(new HexCoord(2, 0), HexDirection.West), "Karoda iki ayrı blok.");
            ElementGroup after = GroupAt(map, 2, 0, HexDirection.SouthEast);
            Assert.AreEqual(after.Id, GroupAt(map, 2, 0, HexDirection.West).Id, "Dışarıdan birleşip tek grup.");
            Assert.AreEqual(9, after.Size);
            Assert.AreEqual(5, after.BlockCount);
            Assert.AreEqual(0, after.OpenEdges, "Kuzeydoğudaki uyumsuz kenar da (2,0) dolunca kapandı.");
            Assert.IsTrue(after.IsClosed);
        }

        [Test]
        public void Map_TryRemove_OnlyTakesBackTheLastPlacement_AndRestoresTheGroups()
        {
            var map = new HexMap();
            Place(map, 1, 0, "CNNNNN");
            string oneTile = Canonical(map);
            Place(map, 2, 0, "NNNCNN");
            Assert.IsFalse(map.TryRemove(new HexCoord(1, 0)), "Yalnızca son konan karo kaldırılabilir.");
            Assert.AreEqual(3, map.Count, "Hiçbir şey kalkmadı.");
            Assert.IsTrue(map.TryRemove(new HexCoord(2, 0)));
            Assert.AreEqual(oneTile, Canonical(map), "Gruplar yerleştirmeden önceki haline döner.");
            Assert.AreEqual(1, GroupAt(map, 1, 0, HexDirection.East).OpenEdges, "Kenar yeniden açık.");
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
                    if (!BestFit(session, out HexCoord cell, out int rotation))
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
                        var scratch = new int[6];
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
            Assert.Greater(energizedMoves, 0, "Gerçek oyunlarda enerji de baştan hesapla karşılaştırılmalı.");
        }

        // En çok uyumlu kenar veren hücre ve dönüş (birleşmeleri çoğaltmak için).
        internal static bool BestFit(PlacementSession session, out HexCoord best, out int bestRotation)
        {
            best = default;
            bestRotation = 0;
            int bestScore = -1;
            Tile hand = session.Hand;
            foreach (HexCoord cell in session.Map.GetFrontierSorted())
            {
                for (int rotation = 0; rotation < 6; rotation++)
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
        private static string Canonical(HexMap map)
        {
            var members = new Dictionary<int, List<string>>();
            var info = new Dictionary<int, ElementGroup>();
            foreach (HexCoord cell in map.OccupiedCells)
            {
                for (int i = 0; i < 6; i++)
                {
                    if (map.Groups.TryGetGroup(cell, (HexDirection)i, out ElementGroup group))
                    {
                        if (!members.TryGetValue(group.Id, out List<string> list))
                        {
                            members[group.Id] = list = new List<string>();
                            info[group.Id] = group;
                        }
                        list.Add(cell.Q + "," + cell.R + ":" + i);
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
        private static string Recount(HexMap map)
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
            var blocksOf = new Dictionary<HexCoord, int[]>();
            foreach (HexCoord cell in map.OccupiedCells)
            {
                map.TryGetTile(cell, out Tile tile);
                int[] blocks = OracleBlocks(tile); // uygulamanın blok hesabına dayanmaz
                blocksOf[cell] = blocks;
                foreach (int b in blocks.Where(b => b >= 0))
                {
                    parent[cell.Q + "," + cell.R + "#" + b] = cell.Q + "," + cell.R + "#" + b;
                }
            }
            foreach (HexCoord cell in map.OccupiedCells)
            {
                map.TryGetTile(cell, out Tile tile);
                for (int i = 0; i < 6; i++)
                {
                    var direction = (HexDirection)i;
                    HexCoord other = cell.Neighbor(direction);
                    if (blocksOf[cell][i] >= 0 && map.TryGetTile(other, out Tile neighbor)
                        && neighbor[HexDirections.Opposite(direction)] == tile[direction])
                    {
                        string a = Find(cell.Q + "," + cell.R + "#" + blocksOf[cell][i]);
                        string b = Find(other.Q + "," + other.R + "#" + blocksOf[other][(int)HexDirections.Opposite(direction)]);
                        if (a != b)
                        {
                            parent[a] = b;
                        }
                    }
                }
            }
            // Enerjili karolar: bir Şimşek kenarı komşunun Şimşek kenarıyla uyumlu.
            var energized = new HashSet<HexCoord>();
            foreach (HexCoord cell in map.OccupiedCells)
            {
                map.TryGetTile(cell, out Tile tile);
                for (int i = 0; i < 6; i++)
                {
                    var direction = (HexDirection)i;
                    if (tile[direction] == EdgeType.Bolt && map.TryGetTile(cell.Neighbor(direction), out Tile neighbor)
                        && neighbor[HexDirections.Opposite(direction)] == EdgeType.Bolt)
                    {
                        energized.Add(cell);
                    }
                }
            }
            var groups = new Dictionary<string, (List<string> members, EdgeType type, int open, HashSet<string> blocks, bool energized)>();
            foreach (HexCoord cell in map.OccupiedCells)
            {
                map.TryGetTile(cell, out Tile tile);
                for (int i = 0; i < 6; i++)
                {
                    int block = blocksOf[cell][i];
                    if (block < 0)
                    {
                        continue;
                    }
                    string node = cell.Q + "," + cell.R + "#" + block;
                    string root = Find(node);
                    if (!groups.TryGetValue(root, out var group))
                    {
                        group = (new List<string>(), tile[(HexDirection)i], 0, new HashSet<string>(), false);
                    }
                    group.members.Add(cell.Q + "," + cell.R + ":" + i);
                    group.blocks.Add(node);
                    group.energized |= energized.Contains(cell); // grubun kenarı enerjili karoda
                    if (!map.IsOccupied(cell.Neighbor((HexDirection)i)))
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
