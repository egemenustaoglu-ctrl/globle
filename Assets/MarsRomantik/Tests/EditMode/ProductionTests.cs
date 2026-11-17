using System;
using System.Collections.Generic;
using System.Linq;
using MarsRomantik.Core.Hex;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;
using MarsRomantik.Game.Play;
using MarsRomantik.Game.View;
using NUnit.Framework;
using UnityEngine;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>M2-2 (hat), M2-3 (Şimşek çarpanı) ve M2-4 (üretim ve skor) testleri.</summary>
    public class ProductionTests
    {
        // Kenar 0'dan 5'e (Doğu, Güneydoğu, Güneybatı, Batı, Kuzeybatı, Kuzeydoğu): N Nötr, C Daire, T Üçgen, S Kare,
        // X Artı, B Şimşek, H Hat.
        private static Tile T(string edges) => TileText.Parse(edges);

        private const int Times2 = GameConfig.DefaultEnergyPercent;

        private static void Place(HexMap map, int q, int r, string edges)
        {
            Assert.AreEqual(PlacementResult.Ok, map.TryPlace(new HexCoord(q, r), T(edges)), edges);
        }

        private static TrackLine LineAt(HexMap map, int q, int r)
        {
            Assert.IsTrue(map.Tracks.TryGetLine(new HexCoord(q, r), out TrackLine line), $"({q},{r})");
            return line;
        }

        private static int Need(HexMap map, EdgeType type, int percent = Times2)
        {
            return ScoreRules.NeedValues(map, percent)[ScoreRules.Needs.ToList().IndexOf(type)];
        }

        // ---------- M2-2 Hat ----------

        [Test]
        public void Track_AllTrackEdgesOfATile_AreConnected_EvenIfNotAdjacent()
        {
            var map = new HexMap();
            Place(map, 1, 0, "HNHNNN"); // 0 ve 2 hat, bitişik değil
            Assert.AreEqual(1, map.Tracks.LineCount, "Hat karonun içinden geçer: tek hat.");
            TrackLine line = LineAt(map, 1, 0);
            Assert.AreEqual(1, line.Length);
            Assert.AreEqual(2, line.OpenEnds);
            Assert.IsFalse(line.IsClosed);
            Assert.AreEqual(0, map.Groups.GroupCount, "Hat element grubu oluşturmaz.");
        }

        [Test]
        public void Track_LengthIsTheTileCount_NotTheEdgeCount()
        {
            var map = new HexMap();
            Place(map, 1, 0, "HNNNNN"); // Doğu (2,0)'a
            Place(map, 2, 0, "HNNHNN"); // Batı uyumlu, Doğu boşa
            Assert.AreEqual(1, map.Tracks.LineCount);
            TrackLine line = LineAt(map, 2, 0);
            Assert.AreEqual(2, line.Length, "Üç hat kenarı, iki karo: uzunluk 2.");
            Assert.AreEqual(1, line.OpenEnds);
            Assert.AreEqual(line.Id, LineAt(map, 1, 0).Id);
        }

        [Test]
        public void Track_TwoLinesJoinInOneMove_AndAClosedLineHasNoOpenEnds_UndoSplitsThem()
        {
            var map = new HexMap();
            Place(map, 1, 0, "HNNNNN");  // Doğu (2,0)'a bakar
            Place(map, 2, -1, "NHNNNN"); // Güneydoğu (2,0)'a bakar
            Assert.AreEqual(2, map.Tracks.LineCount);
            Place(map, 2, 0, "NNNHHN");  // Batı ve Kuzeybatı: iki hattı birleştirir
            Assert.AreEqual(1, map.Tracks.LineCount, "İki hat tek hamlede birleşti.");
            TrackLine line = LineAt(map, 2, 0);
            Assert.AreEqual(3, line.Length);
            Assert.AreEqual(0, line.OpenEnds);
            Assert.IsTrue(line.IsClosed, "Açık ucu kalmayan hat kapalı.");

            Assert.IsTrue(map.TryRemove(new HexCoord(2, 0)));
            Assert.AreEqual(2, map.Tracks.LineCount, "Geri alınca iki hat.");
            Assert.AreEqual(1, LineAt(map, 1, 0).OpenEnds);
            Assert.AreEqual(1, LineAt(map, 2, -1).Length);
        }

        [Test]
        public void Track_ProducesNothing_AndDoesNotEnterTheScore()
        {
            var map = new HexMap();
            Place(map, 1, 0, "HHHNNN");
            Place(map, 2, 0, "NNNHNN");
            CollectionAssert.AreEqual(new[] { 0, 0, 0, 0 }, ScoreRules.NeedValues(map, Times2));
            Assert.AreEqual(0, ScoreRules.Score(map, Times2));
        }

        // ---------- M2-3 Şimşek çarpanı ----------

        [Test]
        public void Bolt_BecomesActiveWhenMatched_AndEnergizesBothTiles()
        {
            var map = new HexMap();
            Place(map, 1, 0, "BNNNNN");
            Assert.IsFalse(map.Groups.IsEnergizedTile(new HexCoord(1, 0)), "Eşi yokken Şimşek aktif değil.");
            Place(map, 2, 0, "NNNTNN"); // Şimşek–Üçgen: uyumsuz
            Assert.IsFalse(map.Groups.IsEnergizedTile(new HexCoord(1, 0)));

            var other = new HexMap();
            Place(other, 1, 0, "BNNNNN");
            Place(other, 2, 0, "NNNBNN");
            Assert.IsTrue(other.Groups.IsEnergizedTile(new HexCoord(1, 0)));
            Assert.IsTrue(other.Groups.IsEnergizedTile(new HexCoord(2, 0)));
            Assert.AreEqual(2, other.Groups.EnergizedTileCount);
        }

        [Test]
        public void Energy_ReachesEveryGroupWithAnEdgeOnTheTile_AndSpreadsToTheWholeGroup()
        {
            var map = new HexMap();
            Place(map, 1, 0, "BTNNNS"); // Doğu Şimşek → (2,0); Güneydoğu Üçgen → (1,1); Kuzeydoğu Kare
            Place(map, 1, 1, "NNNNTN"); // Kuzeybatı Üçgen, (1,0) ile uyumlu: 2'lik Üçgen grubu
            Place(map, 0, 1, "XNNNNN"); // ayrı bir Artı karosu; Doğu (1,1)'e Nötr'e bakar
            Assert.IsFalse(Group(map, 1, 1, HexDirection.NorthWest).IsEnergized);

            Place(map, 2, 0, "NNNBNN"); // Batı Şimşek, (1,0) ile uyumlu: (1,0) enerjili
            Assert.IsTrue(Group(map, 1, 0, HexDirection.SouthEast).IsEnergized, "Karodaki Üçgen grubu enerjili.");
            Assert.IsTrue(Group(map, 1, 1, HexDirection.NorthWest).IsEnergized,
                "Enerji grubun tamamına yayılır; (1,1) karosu enerjili olmasa da.");
            Assert.IsFalse(map.Groups.IsEnergizedTile(new HexCoord(1, 1)));
            Assert.IsTrue(Group(map, 1, 0, HexDirection.NorthEast).IsEnergized, "Aynı karodaki Kare grubu da.");
            Assert.IsFalse(Group(map, 0, 1, HexDirection.East).IsEnergized, "Değmeyen grup enerjisiz.");
            Assert.AreEqual(4, Need(map, EdgeType.Triangle), "2'lik enerjili grup ×2.");
            Assert.AreEqual(2, Need(map, EdgeType.Square));
            Assert.AreEqual(1, Need(map, EdgeType.Cross));

            Assert.IsTrue(map.TryRemove(new HexCoord(2, 0)));
            Assert.IsFalse(Group(map, 1, 1, HexDirection.NorthWest).IsEnergized, "Geri alınca enerji gider.");
            Assert.AreEqual(0, map.Groups.EnergizedTileCount);
            Assert.AreEqual(2, Need(map, EdgeType.Triangle));
        }

        [Test]
        public void Energy_OneMoveThatBothEnergizesAndJoinsGroups_AndItsUndo()
        {
            var map = new HexMap();
            Place(map, 0, 1, "NNNNNT");  // Kuzeydoğu Üçgen → (1,0)
            Place(map, 1, 1, "NNNNTN");  // Kuzeybatı Üçgen → (1,0)
            Place(map, 2, 0, "NNNBNN");  // Batı Şimşek → (1,0)
            Assert.AreEqual(3, map.Groups.GroupCount, "İki Üçgen, bir Şimşek.");
            // (1,0): Doğu Şimşek uyumlu (enerji), Güneydoğu ve Güneybatı Üçgen (tek blok) iki grubu birleştirir.
            Place(map, 1, 0, "BTTNNN");
            ElementGroup joined = Group(map, 1, 1, HexDirection.NorthWest);
            Assert.AreEqual(joined.Id, Group(map, 0, 1, HexDirection.NorthEast).Id, "Tek hamlede birleşti.");
            Assert.AreEqual(4, joined.Size);
            Assert.IsTrue(joined.IsEnergized, "Aynı hamlede enerjilendi; birleşen her parça enerjili.");
            Assert.AreEqual(8, Need(map, EdgeType.Triangle));

            Assert.IsTrue(map.TryRemove(new HexCoord(1, 0)));
            Assert.AreEqual(3, map.Groups.GroupCount, "Geri alınca üç grup.");
            Assert.IsFalse(Group(map, 1, 1, HexDirection.NorthWest).IsEnergized);
            Assert.IsFalse(Group(map, 0, 1, HexDirection.NorthEast).IsEnergized);
            Assert.AreEqual(0, map.Groups.EnergizedTileCount);
            Assert.AreEqual(2, Need(map, EdgeType.Triangle));
        }

        [Test]
        public void Energy_JoiningAnEnergizedGroup_EnergizesTheNewPart()
        {
            var map = new HexMap();
            Place(map, 1, 0, "BTNNNN");
            Place(map, 2, 0, "NNNBNN"); // (1,0) enerjili; Üçgen grubu (1'lik) enerjili
            Place(map, 1, 1, "NNNNTN"); // Üçgen gruba katılır
            ElementGroup group = Group(map, 1, 1, HexDirection.NorthWest);
            Assert.AreEqual(2, group.Size);
            Assert.IsTrue(group.IsEnergized, "Enerjili gruba katılan kısım da enerjili.");
        }

        private static ElementGroup Group(HexMap map, int q, int r, HexDirection edge)
        {
            Assert.IsTrue(map.Groups.TryGetGroup(new HexCoord(q, r), edge, out ElementGroup group), $"({q},{r}) {edge}");
            return group;
        }

        // ---------- M2-4 Üretim ve skor ----------

        [Test]
        public void Production_ThreeAdjacentTriangles_OnALoneTile_Make3_OrEnergized6()
        {
            var map = new HexMap();
            Place(map, 1, 0, "TTTNBN"); // Kuzeybatı Şimşek → (1,-1)
            Assert.AreEqual(3, Need(map, EdgeType.Triangle), "Komşusuz 3'lük grup 3 üretir.");
            Place(map, 1, -1, "NBNNNN"); // Güneydoğu Şimşek uyumlu
            Assert.AreEqual(6, Need(map, EdgeType.Triangle), "Enerjili 3'lük grup 6 üretir.");
            Assert.AreEqual(0, ScoreRules.Score(map, Times2), "Skor dört ihtiyacın en düşüğü (Daire 0).");
        }

        [Test]
        public void Production_FractionalMultiplier_RoundsOnceOnTheNeedTotal()
        {
            var map = new HexMap();
            Place(map, 1, 0, "TTTNBN");
            Place(map, 1, -1, "NBNNNT"); // iki karo da enerjili; ayrı 1'lik Üçgen grubu
            Assert.AreEqual(2, map.Groups.GetGroups().Count(g => g.Type == EdgeType.Triangle && g.IsEnergized));
            Assert.AreEqual(8, Need(map, EdgeType.Triangle, 200), "(3 + 1) × 2.");
            Assert.AreEqual(6, Need(map, EdgeType.Triangle, 150),
                "3 × 1,5 + 1 × 1,5 = 6; grup başına yuvarlansa 4 + 1 = 5 olurdu.");
            Assert.AreEqual(4, Need(map, EdgeType.Triangle, 100), "×1 çarpan enerjiyi etkisiz kılar.");
        }

        [Test]
        public void Score_IsTheLowestOfTheFourNeeds_BoltAndTrackDoNotCount()
        {
            var map = new HexMap();
            Place(map, 1, 0, "CCTTSX");
            Place(map, 2, 0, "XNNCBH");
            int[] needs = ScoreRules.NeedValues(map, Times2);
            CollectionAssert.AreEqual(new[] { 3, 2, 1, 2 }, needs, "Daire 3 (2+1 uyumlu), Üçgen 2, Kare 1, Artı 2.");
            Assert.AreEqual(1, ScoreRules.Score(map, Times2));
        }

        [Test]
        public void Config_EnergyMultiplier_DefaultsToTimesTwo_AndCannotLowerProduction()
        {
            Assert.AreEqual(200, GameConfig.Default.EnergyPercent);
            foreach (int invalid in new[] { 99, GameConfig.MaxEnergyPercent + 1 })
            {
                Assert.Throws<ArgumentOutOfRangeException>(() => new GameConfig(40, new[] { 10, 50, 27, 10, 3 },
                    new[] { 0, 21, 21, 21, 21, 10, 6 }, 10, 1, 3, freeSends: 5, energyPercent: invalid), invalid.ToString());
                Assert.Throws<ArgumentOutOfRangeException>(() => new PlacementSession(new FixedTileSource(T("NNNNNN")), 5, invalid));
                Assert.Throws<ArgumentOutOfRangeException>(() => ScoreRules.NeedValues(new HexMap(), invalid));
            }

            // Oturumun ihtiyaçları ve skoru oturumun çarpanını kullanır.
            var session = new PlacementSession(new FixedTileSource(T("TTTNBN"), T("NBNNNN")), 5, 150);
            Assert.AreEqual(150, session.EnergyPercent);
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(new HexCoord(1, 0)));
            Assert.AreEqual(3, session.NeedValues()[1], "Enerjisiz 3'lük Üçgen.");
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(new HexCoord(1, -1)));
            Assert.AreEqual(4, session.NeedValues()[1], "3 × 1,5 = 4,5 → 4 (oturumun çarpanı, varsayılan ×2 değil).");
            Assert.AreEqual(0, session.Score);
        }

        [Test]
        public void NoPlacement_EverLowersANeed_OverRealGames()
        {
            foreach (int percent in new[] { 200, 150 })
            {
                foreach (int seed in new[] { 3, 17, 99, 2026 })
                {
                    var session = new PlacementSession(new TileDeck(seed, GameConfig.Default), 5, percent);
                    int[] before = session.NeedValues();
                    int moves = 0;
                    while (session.HasHand && moves < 80)
                    {
                        if (!GroupTests.BestFit(session, out HexCoord cell, out int rotation))
                        {
                            if (!session.TrySendHandToBottom())
                            {
                                break;
                            }
                            continue;
                        }
                        for (int r = 0; r < rotation; r++)
                        {
                            session.RotateHandClockwise();
                        }
                        Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(cell));
                        int[] after = session.NeedValues();
                        for (int i = 0; i < after.Length; i++)
                        {
                            Assert.GreaterOrEqual(after[i], before[i],
                                $"çarpan %{percent}, tohum {seed}, hamle {moves}: {ScoreRules.Needs[i]} düştü");
                        }
                        before = after;
                        moves++;
                    }
                }
            }
        }

        // ---------- Artımlı hatlar = baştan hesap ----------

        [Test]
        public void Tracks_Incremental_MatchesAFullRecount_AndUndoRestoresIt()
        {
            int joined = 0;
            foreach (int seed in new[] { 5, 77, 1234 })
            {
                var session = new PlacementSession(new TileDeck(seed, GameConfig.Default));
                int moves = 0;
                while (session.HasHand && moves < 60)
                {
                    if (!GroupTests.BestFit(session, out HexCoord cell, out int rotation))
                    {
                        if (!session.TrySendHandToBottom())
                        {
                            break;
                        }
                        continue;
                    }
                    for (int r = 0; r < rotation; r++)
                    {
                        session.RotateHandClockwise();
                    }
                    string before = Lines(session.Map);
                    Assert.AreEqual(RecountLines(session.Map), before, $"tohum {seed}, hamle {moves}");
                    if (session.TilesLeft > 1)
                    {
                        Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(cell));
                        Assert.AreEqual(RecountLines(session.Map), Lines(session.Map));
                        Assert.IsTrue(session.TryUndo());
                        Assert.AreEqual(before, Lines(session.Map), "Geri alınca hatlar aynı.");
                    }
                    Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(cell));
                    moves++;
                }
                Assert.Greater(session.Map.Tracks.TrackTileCount, 0, $"tohum {seed}: hat karosu gelmeli.");
                joined += session.Map.Tracks.TrackTileCount - session.Map.Tracks.LineCount;
            }
            Assert.Greater(joined, 0, "Gerçek oyunlarda hat birleşmesi de baştan hesapla karşılaştırılmalı.");
        }

        private static string Lines(HexMap map)
        {
            var members = new Dictionary<int, List<string>>();
            var info = new Dictionary<int, TrackLine>();
            foreach (HexCoord cell in map.OccupiedCells)
            {
                if (map.Tracks.TryGetLine(cell, out TrackLine line))
                {
                    if (!members.TryGetValue(line.Id, out List<string> list))
                    {
                        members[line.Id] = list = new List<string>();
                        info[line.Id] = line;
                    }
                    list.Add(cell.ToString());
                }
            }
            Assert.AreEqual(members.Count, map.Tracks.LineCount);
            Assert.AreEqual(members.Count, map.Tracks.GetLines().Count);
            return Describe(members.Select(pair => (pair.Value, info[pair.Key].Length, info[pair.Key].OpenEnds)));
        }

        // Hatları haritanın tamamından baştan hesaplar (yalnızca test için).
        private static string RecountLines(HexMap map)
        {
            var seen = new HashSet<HexCoord>();
            var lines = new List<(List<string>, int, int)>();
            foreach (HexCoord start in map.OccupiedCells)
            {
                map.TryGetTile(start, out Tile startTile);
                if (seen.Contains(start) || startTile.CountOf(EdgeType.Track) == 0)
                {
                    continue;
                }
                var cells = new List<string>();
                int open = 0;
                var queue = new Queue<HexCoord>();
                queue.Enqueue(start);
                seen.Add(start);
                while (queue.Count > 0)
                {
                    HexCoord cell = queue.Dequeue();
                    cells.Add(cell.ToString());
                    map.TryGetTile(cell, out Tile tile);
                    for (int i = 0; i < 6; i++)
                    {
                        var direction = (HexDirection)i;
                        if (tile[direction] != EdgeType.Track)
                        {
                            continue;
                        }
                        HexCoord other = cell.Neighbor(direction);
                        if (!map.TryGetTile(other, out Tile neighbor))
                        {
                            open++;
                        }
                        else if (neighbor[HexDirections.Opposite(direction)] == EdgeType.Track && seen.Add(other))
                        {
                            queue.Enqueue(other);
                        }
                    }
                }
                lines.Add((cells, cells.Count, open));
            }
            return Describe(lines);
        }

        private static string Describe(IEnumerable<(List<string> cells, int length, int open)> lines)
        {
            var result = new List<string>();
            foreach (var line in lines)
            {
                line.cells.Sort(StringComparer.Ordinal);
                result.Add(line.length + " açık " + line.open + " [" + string.Join(" ", line.cells) + "]");
            }
            result.Sort(StringComparer.Ordinal);
            return string.Join("\n", result);
        }

        // ---------- Görünüm ----------

        [Test]
        public void EnergyView_MarksEveryEdgeOfEnergizedGroups_AndClearsOnUndo()
        {
            var created = new List<UnityEngine.Object>();
            PlacementController controller = null;
            try
            {
                var palette = ScriptableObject.CreateInstance<TilePalette>();
                created.Add(palette);
                var host = new GameObject("Enerji testi");
                created.Add(host);
                var mapView = host.AddComponent<MapView>();
                mapView.Configure(palette, null, 1f);
                controller = host.AddComponent<PlacementController>();
                controller.Begin(new FixedTileSource(T("BTNNNN"), T("NNNNTN"), T("NNNBNN")));
                Assert.IsNotNull(controller.EnergyView, "Denetleyici enerji görünümünü kendisi ekler.");

                PlaceWith(controller, mapView, new HexCoord(1, 0));
                PlaceWith(controller, mapView, new HexCoord(1, 1));
                Assert.AreEqual(0, controller.EnergyView.MarkedEdges);
                PlaceWith(controller, mapView, new HexCoord(2, 0));
                // Enerjili Üçgen grubu: (1,0) ve (1,1) = 2 kenar. Şimşek grubu da enerjili ama skora girmediği için
                // işaretlenmez (Ege'nin kararı).
                Assert.AreEqual(2, controller.EnergyView.MarkedEdges);
                Assert.AreEqual(0b000010, controller.EnergyView.MaskAt(new HexCoord(1, 0)), "Üçgen kenarı, Şimşek kenarı değil.");
                Assert.AreEqual(0, controller.EnergyView.MaskAt(new HexCoord(2, 0)), "Yalnızca Şimşek taşıyan karo işaretsiz.");
                Assert.AreEqual(1 << 4, controller.EnergyView.MaskAt(new HexCoord(1, 1)), "Grubun öbür ucu da işaretli.");

                Assert.IsTrue(controller.Undo());
                Assert.AreEqual(0, controller.EnergyView.MarkedEdges, "Geri alınca işaret kalkar.");
                Assert.AreEqual(0, controller.EnergyView.MaskAt(new HexCoord(1, 0)));
            }
            finally
            {
                controller?.ReleaseResources();
                foreach (UnityEngine.Object item in created)
                {
                    if (item != null)
                    {
                        UnityEngine.Object.DestroyImmediate(item);
                    }
                }
            }
        }

        private static void PlaceWith(PlacementController controller, MapView mapView, HexCoord cell)
        {
            controller.HoverAt(mapView.Layout.CellToWorld(cell));
            Assert.IsTrue(controller.HasHover && controller.HoverCell == cell, cell.ToString());
            Assert.IsTrue(controller.PlaceAtHover(), cell.ToString());
        }

        [Test]
        public void EnergyMesh_IsDrawnInTwoColours_InsideTheTile()
        {
            var palette = ScriptableObject.CreateInstance<TilePalette>();
            try
            {
                Mesh mesh = OverlayMeshBuilder.BuildEnergyMesh(palette, 0b111111);
                try
                {
                    Assert.Greater(mesh.vertexCount, 0);
                    foreach (Vector3 vertex in mesh.vertices)
                    {
                        Assert.LessOrEqual(new Vector2(vertex.x, vertex.z).magnitude, palette.CornerRadius + 1e-4f,
                            "İşaret karonun içinde kalır (kenar çizgisindeki ışıldamaya taşmaz).");
                        Assert.Greater(vertex.y, palette.Thickness, "Karonun üst yüzünün üstünde.");
                    }
                    var surfaces = new HashSet<InkSurface>();
                    foreach (Color32 color in mesh.colors32)
                    {
                        surfaces.Add(MeshBuffer.Decode(color));
                    }
                    CollectionAssert.AreEquivalent(new[] { InkSurface.Ink, InkSurface.Paper }, surfaces, "Siyah çerçeve, beyaz zikzak.");
                }
                finally
                {
                    UnityEngine.Object.DestroyImmediate(mesh);
                }
                Assert.Throws<ArgumentOutOfRangeException>(() => OverlayMeshBuilder.BuildEnergyMesh(palette, 64));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(palette);
            }
        }
    }
}
