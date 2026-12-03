using System.Collections.Generic;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;
using MarsRomantik.Game.Play;
using MarsRomantik.Game.View;
using NUnit.Framework;
using UnityEngine;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>
    /// Bukalemun karo (Ege, 2026-12-03): "konduğu yere kusursuz uyan bir karo ... boş kenarları varsa, oralara konan normal
    /// karolara da sonradan adapte olmalı, hiçbir görevi break etmemeli".
    /// </summary>
    public sealed class AdaptiveTileTests
    {
        private static readonly Tile Star = EdgeTypes.AdaptiveTile;

        private static CellCoord FreeNeighbor(CellMap map, CellCoord cell)
        {
            for (int i = 0; i < CellEdges.Count; i++)
            {
                CellCoord neighbor = cell.Neighbor((CellEdge)i);
                if (!map.IsOccupied(neighbor))
                {
                    return neighbor;
                }
            }
            Assert.Fail("Boş komşu yok");
            return default;
        }

        private static int EdgeToward(CellCoord cell, CellCoord other)
        {
            for (int i = 0; i < CellEdges.Count; i++)
            {
                if (cell.Neighbor((CellEdge)i) == other)
                {
                    return i;
                }
            }
            Assert.Fail("Komşu değil");
            return -1;
        }

        [Test]
        public void TakesItsNeighborsColors_NowAndLater_AndUndoGivesThemBack()
        {
            var map = new CellMap(Planet.Get(Planet.DefaultSize));
            CellCoord square = FreeNeighbor(map, map.StartCell);
            Assert.AreEqual(PlacementResult.Ok, map.TryPlace(square, Tile.Uniform(EdgeType.Square)));
            CellCoord star = FreeNeighbor(map, square);
            Assert.AreEqual(PlacementResult.Ok, map.TryPlace(star, Star));
            Assert.IsTrue(map.IsAdaptive(star));
            map.TryGetTile(star, out Tile now);
            Assert.AreEqual(EdgeType.Square, now.GetEdge(EdgeToward(star, square)), "Konduğu anda");

            CellCoord circle = FreeNeighbor(map, star);
            int toward = EdgeToward(star, circle);
            Assert.AreEqual(EdgeType.Adaptive, now.GetEdge(toward), "Boş kenar renk bekler");
            string before = GroupTests.Canonical(map);
            Assert.AreEqual(PlacementResult.Ok, map.TryPlace(circle, Tile.Uniform(EdgeType.Circle)));
            map.TryGetTile(star, out Tile later);
            Assert.AreEqual(EdgeType.Circle, later.GetEdge(toward), "Sonradan");
            Assert.AreEqual(EdgeFit.Match, map.GetEdgeFits(star, later)[toward]);
            Assert.IsTrue(map.Groups.TouchesGroup(star, map.Groups.BlockAt(circle, CellEdge.Base)), "Daire alanı yıldızı da içerir");

            Assert.IsTrue(map.TryRemove(circle));
            map.TryGetTile(star, out Tile undone);
            Assert.AreEqual(now, undone);
            Assert.AreEqual(before, GroupTests.Canonical(map));
            Assert.IsTrue(map.TryRemove(star));
            Assert.IsFalse(map.IsAdaptive(star));
        }

        [Test]
        public void ColorsRunThroughTheTile()
        {
            // Aynı rengin iki kenarı bitişik olmasa da tek alandır; alan boş kenarlardan büyümeye devam eder.
            var map = new CellMap(Planet.Get(Planet.DefaultSize));
            CellCoord star = FreeNeighbor(map, map.StartCell);
            map.TryPlace(star, Star);
            CellCoord first = FreeNeighbor(map, star);
            map.TryPlace(first, Tile.Uniform(EdgeType.Cross));
            Assert.IsTrue(map.Groups.TryGetGroup(first, CellEdge.Base, out ElementGroup one));
            Assert.AreEqual(6, one.Size);
            Assert.AreEqual(3, one.AdaptiveOpen, "Yıldızın üç boş kenarı da bu alana açık");
            CellCoord second = default;
            for (int i = 0; i < CellEdges.Count; i++)
            {
                if (!map.IsOccupied(star.Neighbor((CellEdge)i)))
                {
                    second = star.Neighbor((CellEdge)i); // sonuncusu
                }
            }
            map.TryPlace(second, Tile.Uniform(EdgeType.Cross));
            Assert.IsTrue(map.Groups.TryGetGroup(second, CellEdge.Base, out ElementGroup both));
            Assert.AreEqual(12, both.Size);
            Assert.AreEqual(2, both.AdaptiveOpen);
        }

        [Test]
        public void RandomGames_StayConsistent_AndTheStarNeverBreaksAQuest()
        {
            int stars = 0, rescued = 0, dropped = 0;
            GameConfig config = GameConfig.Default.WithAdaptiveEvery(4);
            for (int seed = 1; seed <= 24; seed++)
            {
                Planet planet = Planet.Get(seed % 2 + 1);
                var session = new PlacementSession(new TileDeck(seed, config),
                    quests: new QuestRules(seed, chancePercent: 100, decayPercent: 95), planet: planet);
                var dice = new SeededRandom(seed * 31);
                MoveReport report = null;
                session.MoveCompleted += r => report = r;
                for (int guard = 0; guard < 400 && session.HasHand && !session.IsOver; guard++)
                {
                    CellCoord[] cells = session.Map.GetFrontierSorted();
                    CellCoord cell = cells[dice.NextInt(cells.Length)];
                    for (int r = dice.NextInt(5); r > 0; r--)
                    {
                        session.RotateHandClockwise();
                    }
                    bool isStar = session.Hand.IsAdaptive;
                    if (session.CheckHand(cell) != PlacementResult.Ok)
                    {
                        Assert.IsFalse(isStar, "Yıldız her yere konur");
                        continue;
                    }
                    string where = "tohum " + seed + ", adım " + guard;
                    string groups = GroupTests.Canonical(session.Map), lines = ProductionTests.Lines(session.Map);
                    var openBefore = new List<Quest>(session.Quests.OpenQuests);
                    Assert.IsTrue(session.TryPreviewPlacement(cell, out PlacementPreview preview), where);
                    Assert.AreEqual(groups, GroupTests.Canonical(session.Map), where + ": önizleme iz bırakmaz");
                    Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(cell), where);
                    if (session.CanUndo)
                    {
                        Assert.IsTrue(session.TryUndo());
                        Assert.AreEqual(groups, GroupTests.Canonical(session.Map), where + ": geri alma");
                        Assert.AreEqual(lines, ProductionTests.Lines(session.Map), where + ": geri alma, hat");
                        Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(cell), where);
                    }
                    Assert.AreEqual(GroupTests.Recount(session.Map), GroupTests.Canonical(session.Map), where);
                    Assert.AreEqual(ProductionTests.RecountLines(session.Map), ProductionTests.Lines(session.Map), where);
                    CheckAdaptiveOpen(session.Map, where);
                    stars += isStar ? 1 : 0;
                    dropped += report.DroppedQuests.Count;
                    foreach (Quest quest in report.CompletedQuests)
                    {
                        bool reached = QuestBook.Progress(session.Map, quest) >= quest.Target;
                        rescued += reached ? 0 : 1;
                        Assert.IsTrue(reached || openBefore.Exists(q => q.Id == quest.Id), where + ": yeni konan görev bedava bitmez");
                    }
                    if (isStar)
                    {
                        Assert.AreEqual(0, report.DroppedQuests.Count, where + ": yıldız görev düşürmez");
                    }
                    foreach (Quest quest in report.DroppedQuests)
                    {
                        for (int i = 0; i < CellEdges.Count && quest.Cell != cell; i++)
                        {
                            CellCoord neighbor = cell.Neighbor((CellEdge)i);
                            Assert.IsFalse(session.Map.IsAdaptive(neighbor) && Touches(session.Map, neighbor, quest),
                                where + ": yıldızın son boş kenarının dolması da görev düşürmez");
                        }
                    }
                }
            }
            Assert.Greater(stars, 100);
            Assert.Greater(dropped, 0, "Öbür görevler eskisi gibi düşebilir");
            Assert.Greater(rescued, 0, "Kurtarma durumu da denenmeli");
        }

        private static bool Touches(CellMap map, CellCoord cell, Quest quest)
        {
            return quest.IsTrack
                ? map.Tracks.TryGetLine(cell, out TrackLine line) && line.Id == map.Tracks.LineOfNode(quest.Anchor).Id
                : map.Groups.TouchesGroup(cell, quest.Anchor);
        }

        // Her grubun ve hattın yıldızlardaki boş kenar sayısı, baştan sayılınca aynı.
        private static void CheckAdaptiveOpen(CellMap map, string where)
        {
            var groups = new Dictionary<int, int>();
            var lines = new Dictionary<int, int>();
            foreach (CellCoord cell in map.OccupiedCells)
            {
                if (!map.IsAdaptive(cell))
                {
                    continue;
                }
                int open = CellEdges.Count - map.OccupiedNeighborCount(cell);
                var seen = new HashSet<int>();
                for (int i = 0; i < CellEdges.Count; i++)
                {
                    if (map.Groups.TryGetGroup(cell, (CellEdge)i, out ElementGroup group) && seen.Add(group.Id))
                    {
                        groups[group.Id] = (groups.TryGetValue(group.Id, out int sum) ? sum : 0) + open;
                    }
                }
                if (map.Tracks.TryGetLine(cell, out TrackLine line))
                {
                    lines[line.Id] = (lines.TryGetValue(line.Id, out int sum) ? sum : 0) + open;
                }
            }
            foreach (ElementGroup group in map.Groups.GetGroups())
            {
                Assert.AreEqual(groups.TryGetValue(group.Id, out int sum) ? sum : 0, group.AdaptiveOpen, where + ": " + group.Type);
            }
            foreach (TrackLine line in map.Tracks.GetLines())
            {
                Assert.AreEqual(lines.TryGetValue(line.Id, out int sum) ? sum : 0, line.AdaptiveOpen, where + ": hat");
            }
        }

        [Test]
        public void Deck_HasOneStarPerBlock_AtASeededPlace()
        {
            int every = GameConfig.DefaultAdaptiveEvery;
            var firstPlaces = new HashSet<int>();
            for (int seed = 1; seed <= 60; seed++)
            {
                var deck = new TileDeck(seed, GameConfig.Default);
                for (int block = 0; block < 2; block++)
                {
                    int count = 0;
                    for (int k = block * every; k < (block + 1) * every; k++)
                    {
                        if (deck.Peek(k).IsAdaptive)
                        {
                            count++;
                            Assert.GreaterOrEqual(k % every, every / 4);
                            Assert.Less(k % every, every - every / 4);
                            if (block == 0)
                            {
                                firstPlaces.Add(k);
                            }
                        }
                    }
                    Assert.AreEqual(1, count);
                }
            }
            Assert.GreaterOrEqual(firstPlaces.Count, 4, "Yeri oyundan oyuna değişir");
            Assert.IsFalse(TileDeck.IsAdaptiveIndex(5, 3, 0), "0 kapalı");
        }

        [Test]
        public void View_RecolorsTheStar_WhenANeighborArrivesOrLeaves()
        {
            var palette = ScriptableObject.CreateInstance<TilePalette>();
            var host = new GameObject("Bukalemun testi");
            var view = host.AddComponent<MapView>();
            try
            {
                view.Configure(palette, null, 1f);
                var map = new CellMap(Planet.Get(Planet.DefaultSize));
                CellCoord star = FreeNeighbor(map, map.StartCell);
                map.TryPlace(star, Star);
                view.Rebuild(map);
                Assert.IsFalse(HasSurface(view, star, InkSurface.CircleColor));
                Assert.IsTrue(HasSurface(view, star, InkSurface.GlowSoft));
                CellCoord circle = FreeNeighbor(map, star);
                map.TryPlace(circle, Tile.Uniform(EdgeType.Circle));
                view.SyncTiles(map);
                Assert.IsTrue(HasSurface(view, star, InkSurface.CircleColor), "Dilim rengi aldı");
                map.TryRemove(circle);
                view.SyncTiles(map);
                Assert.IsFalse(HasSurface(view, star, InkSurface.CircleColor), "Geri alınca bıraktı");
            }
            finally
            {
                view.ReleaseResources();
                Object.DestroyImmediate(host);
                Object.DestroyImmediate(palette);
            }
        }

        private static bool HasSurface(MapView view, CellCoord cell, InkSurface surface)
        {
            Assert.IsTrue(view.TryGetTileObject(cell, out GameObject tile));
            foreach (Color32 c in tile.GetComponent<MeshFilter>().sharedMesh.colors32)
            {
                if (c.r == (byte)surface)
                {
                    return true;
                }
            }
            return false;
        }

        [Test]
        public void Hint_IsShownOnce_AndTheStarCarriesNoQuest()
        {
            var session = new PlacementSession(new ListSource(new[] { Star, Star }), quests: new QuestRules(1, chancePercent: 100));
            Assert.IsFalse(session.Quests.TryGetHandQuest(out _));
            string text = HintCoach.Text(HintCoach.Tip.Chameleon);
            Assert.LessOrEqual(text.Length, 40);
            foreach (char c in text)
            {
                Assert.IsTrue(c == ' ' || PixelFont.Supports(c), "Çizimi olmayan harf: " + c);
            }
            var coach = new HintCoach();
            Assert.IsTrue(coach.Update(0f, session));
            Assert.AreEqual(HintCoach.Tip.Chameleon, coach.Current(0.1f));
            Assert.IsFalse(coach.Update(100f, session) && coach.Current(100.1f) == HintCoach.Tip.Chameleon);
        }
    }
}
