using System;
using System.Collections.Generic;
using System.Linq;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;
using MarsRomantik.Game.Play;
using MarsRomantik.Game.View;
using NUnit.Framework;
using UnityEngine;

using static MarsRomantik.Tests.EditMode.TestKit;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>M2-2 (hat), M2-3 (Şimşek çarpanı) ve M2-4 (üretim ve skor) testleri.</summary>
    public class ProductionTests
    {
        // Kenar 0'dan 4'e (taban, sol alt, sol üst, sağ üst, sağ alt): N Nötr, C Daire, T Üçgen, S Kare, X Artı, B Şimşek, H Hat.
        // Hücreler (Kahire): P = At(4) başlangıca kenar 3'üyle bakar; R1 = P'nin kenar 1 komşusu (P'ye kenar 2'siyle bakar);
        // X = At(0) (P'ye kenar 1'iyle, başlangıca kenar 0'ıyla bakar); Q = P'nin kenar 0 komşusu (R1'e kenar 4'üyle bakar);
        // S2 = P'nin kenar 4 komşusu (P'ye kenar 3'üyle bakar); R2 = R1'in kenar 1 komşusu (X'e kenar 1'iyle bakar).
        private const int Times2 = GameConfig.DefaultEnergyPercent;
        private static readonly CellCoord P = At(4);
        private static readonly CellCoord R1 = At(4, 1);
        private static readonly CellCoord X = At(0);
        private static readonly CellCoord Q = At(4, 0);
        private static readonly CellCoord S2 = At(4, 4);
        private static readonly CellCoord R2 = At(4, 1, 1);

        private static void Place(CellMap map, CellCoord cell, string edges)
        {
            Assert.AreEqual(PlacementResult.Ok, map.TryPlace(cell, T(edges)), cell + " " + edges);
        }

        private static TrackLine LineAt(CellMap map, CellCoord cell)
        {
            Assert.IsTrue(map.Tracks.TryGetLine(cell, out TrackLine line), cell.ToString());
            return line;
        }

        private static int Need(CellMap map, EdgeType type, int percent = Times2)
        {
            return ScoreRules.NeedValues(map, percent)[ScoreRules.Needs.ToList().IndexOf(type)];
        }

        [Test]
        public void Cells_AreWhereTheTestsExpect()
        {
            Assert.AreEqual(R1, P.Neighbor(CellEdge.LowerLeft));
            Assert.AreEqual(P, R1.Neighbor(CellEdge.UpperLeft));
            Assert.AreEqual(X, P.Neighbor(CellEdge.UpperLeft));
            Assert.AreEqual(R1, Q.Neighbor(CellEdge.LowerRight));
            Assert.AreEqual(P, S2.Neighbor(CellEdge.UpperRight));
            Assert.AreEqual(X, R2.Neighbor(CellEdge.LowerLeft));
            Assert.AreEqual(X, At(1).Neighbor(CellEdge.UpperRight));
        }

        // ---------- M2-2 Hat ----------

        [Test]
        public void Track_AllTrackEdgesOfATile_AreConnected_EvenIfNotAdjacent()
        {
            var map = new CellMap();
            Place(map, P, "HNHNN"); // 0 ve 2 hat, bitişik değil
            Assert.AreEqual(1, map.Tracks.LineCount, "Hat karonun içinden geçer: tek hat.");
            TrackLine line = LineAt(map, P);
            Assert.AreEqual(1, line.Length);
            Assert.AreEqual(2, line.OpenEnds);
            Assert.IsFalse(line.IsClosed);
            Assert.AreEqual(0, map.Groups.GroupCount, "Hat element grubu oluşturmaz.");
        }

        [Test]
        public void Track_LengthIsTheTileCount_NotTheEdgeCount()
        {
            var map = new CellMap();
            Place(map, P, "NHNNN");  // kenar 1 R1'e
            Place(map, R1, "NHHNN"); // kenar 2 uyumlu, kenar 1 boşa
            Assert.AreEqual(1, map.Tracks.LineCount);
            TrackLine line = LineAt(map, R1);
            Assert.AreEqual(2, line.Length, "Üç hat kenarı, iki karo: uzunluk 2.");
            Assert.AreEqual(1, line.OpenEnds);
            Assert.AreEqual(line.Id, LineAt(map, P).Id);
        }

        [Test]
        public void Track_TwoLinesJoinInOneMove_AndAClosedLineHasNoOpenEnds_UndoSplitsThem()
        {
            var map = new CellMap();
            Place(map, P, "NHNNN"); // kenar 1 R1'e bakar
            Place(map, Q, "NNNNH"); // kenar 4 R1'e bakar
            Assert.AreEqual(2, map.Tracks.LineCount);
            Place(map, R1, "NNHHN"); // kenar 2 (P) ve 3 (Q): iki hattı birleştirir
            Assert.AreEqual(1, map.Tracks.LineCount, "İki hat tek hamlede birleşti.");
            TrackLine line = LineAt(map, R1);
            Assert.AreEqual(3, line.Length);
            Assert.AreEqual(0, line.OpenEnds);
            Assert.IsTrue(line.IsClosed, "Açık ucu kalmayan hat kapalı.");

            Assert.IsTrue(map.TryRemove(R1));
            Assert.AreEqual(2, map.Tracks.LineCount, "Geri alınca iki hat.");
            Assert.AreEqual(1, LineAt(map, P).OpenEnds);
            Assert.AreEqual(1, LineAt(map, Q).Length);
        }

        [Test]
        public void Track_ProducesNothing_AndDoesNotEnterTheScore()
        {
            var map = new CellMap();
            Place(map, P, "HHHNN");
            Place(map, R1, "NNHNN");
            CollectionAssert.AreEqual(new[] { 0, 0, 0, 0 }, ScoreRules.NeedValues(map, Times2));
            Assert.AreEqual(0, ScoreRules.MinNeed(map, Times2));
        }

        // ---------- M2-3 Şimşek çarpanı ----------

        [Test]
        public void Bolt_BecomesActiveWhenMatched_AndEnergizesBothTiles()
        {
            var map = new CellMap();
            Place(map, P, "NBNNN");
            Assert.IsFalse(map.Groups.IsEnergizedTile(P), "Eşi yokken Şimşek aktif değil.");
            Place(map, R1, "NNTNN"); // Şimşek–Üçgen: uyumsuz
            Assert.IsFalse(map.Groups.IsEnergizedTile(P));

            var other = new CellMap();
            Place(other, P, "NBNNN");
            Place(other, R1, "NNBNN");
            Assert.IsTrue(other.Groups.IsEnergizedTile(P));
            Assert.IsTrue(other.Groups.IsEnergizedTile(R1));
            Assert.AreEqual(2, other.Groups.EnergizedTileCount);
        }

        [Test]
        public void Energy_ReachesEveryGroupWithAnEdgeOnTheTile_AndSpreadsToTheWholeGroup()
        {
            var map = new CellMap();
            Place(map, P, "SBTNN");     // kenar 1 Şimşek → R1; kenar 2 Üçgen → X; kenar 0 Kare
            Place(map, X, "NTNNN");     // kenar 1 Üçgen, P ile uyumlu: 2'lik Üçgen grubu
            Place(map, At(1), "XNNNN"); // ayrı bir Artı karosu
            Assert.IsFalse(Group(map, X, 1).IsEnergized);

            Place(map, R1, "NNBNN"); // kenar 2 Şimşek, P ile uyumlu: P enerjili
            Assert.IsTrue(Group(map, P, 2).IsEnergized, "Karodaki Üçgen grubu enerjili.");
            Assert.IsTrue(Group(map, X, 1).IsEnergized, "Enerji grubun tamamına yayılır; X karosu enerjili olmasa da.");
            Assert.IsFalse(map.Groups.IsEnergizedTile(X));
            Assert.IsTrue(Group(map, P, 0).IsEnergized, "Aynı karodaki Kare grubu da.");
            Assert.IsFalse(Group(map, At(1), 0).IsEnergized, "Değmeyen grup enerjisiz.");
            Assert.AreEqual(4, Need(map, EdgeType.Triangle), "2'lik enerjili grup ×2.");
            Assert.AreEqual(2, Need(map, EdgeType.Square));
            Assert.AreEqual(1, Need(map, EdgeType.Cross));

            Assert.IsTrue(map.TryRemove(R1));
            Assert.IsFalse(Group(map, X, 1).IsEnergized, "Geri alınca enerji gider.");
            Assert.AreEqual(0, map.Groups.EnergizedTileCount);
            Assert.AreEqual(2, Need(map, EdgeType.Triangle));
        }

        [Test]
        public void Energy_OneMoveThatBothEnergizesAndJoinsGroups_AndItsUndo()
        {
            var map = new CellMap();
            Place(map, P, "NNTNN");     // kenar 2 Üçgen → X
            Place(map, R1, "NNNNN");
            Place(map, R2, "NBNNN");    // kenar 1 Şimşek → X
            Place(map, At(1), "NNNTN"); // kenar 3 Üçgen → X
            Assert.AreEqual(3, map.Groups.GroupCount, "İki Üçgen, bir Şimşek.");
            // X: kenar 2 Şimşek uyumlu (enerji); 4, 0, 1 Üçgen (tek blok) iki grubu birleştirir.
            Place(map, X, "TTBNT");
            ElementGroup joined = Group(map, P, 2);
            Assert.AreEqual(joined.Id, Group(map, At(1), 3).Id, "Tek hamlede birleşti.");
            Assert.AreEqual(5, joined.Size);
            Assert.IsTrue(joined.IsEnergized, "Aynı hamlede enerjilendi; birleşen her parça enerjili.");
            Assert.AreEqual(10, Need(map, EdgeType.Triangle));

            Assert.IsTrue(map.TryRemove(X));
            Assert.AreEqual(3, map.Groups.GroupCount, "Geri alınca üç grup.");
            Assert.IsFalse(Group(map, P, 2).IsEnergized);
            Assert.IsFalse(Group(map, At(1), 3).IsEnergized);
            Assert.AreEqual(0, map.Groups.EnergizedTileCount);
            Assert.AreEqual(2, Need(map, EdgeType.Triangle));
        }

        [Test]
        public void Energy_JoiningAnEnergizedGroup_EnergizesTheNewPart()
        {
            var map = new CellMap();
            Place(map, P, "NBTNN");
            Place(map, R1, "NNBNN"); // P enerjili; Üçgen grubu (1'lik) enerjili
            Place(map, X, "NTNNN");  // Üçgen gruba katılır
            ElementGroup group = Group(map, X, 1);
            Assert.AreEqual(2, group.Size);
            Assert.IsTrue(group.IsEnergized, "Enerjili gruba katılan kısım da enerjili.");
        }

        private static ElementGroup Group(CellMap map, CellCoord cell, int edge)
        {
            Assert.IsTrue(map.Groups.TryGetGroup(cell, (CellEdge)edge, out ElementGroup group), cell + " " + edge);
            return group;
        }

        // ---------- M2-4 Üretim ve skor ----------

        [Test]
        public void Production_ThreeAdjacentTriangles_OnALoneTile_Make3_OrEnergized6()
        {
            var map = new CellMap();
            Place(map, P, "TTTNB"); // kenar 4 Şimşek → S2
            Assert.AreEqual(3, Need(map, EdgeType.Triangle), "Komşusuz 3'lük grup 3 üretir.");
            Place(map, S2, "NNNBN"); // kenar 3 Şimşek uyumlu
            Assert.AreEqual(6, Need(map, EdgeType.Triangle), "Enerjili 3'lük grup 6 üretir.");
            Assert.AreEqual(0, ScoreRules.MinNeed(map, Times2), "Skor dört ihtiyacın en düşüğü (Daire 0).");
        }

        [Test]
        public void Production_FractionalMultiplier_RoundsOnceOnTheNeedTotal()
        {
            var map = new CellMap();
            Place(map, P, "TTTNB");
            Place(map, S2, "NNNBT"); // iki karo da enerjili; ayrı 1'lik Üçgen grubu
            Assert.AreEqual(2, map.Groups.GetGroups().Count(g => g.Type == EdgeType.Triangle && g.IsEnergized));
            Assert.AreEqual(8, Need(map, EdgeType.Triangle, 200), "(3 + 1) × 2.");
            Assert.AreEqual(6, Need(map, EdgeType.Triangle, 150),
                "3 × 1,5 + 1 × 1,5 = 6; grup başına yuvarlansa 4 + 1 = 5 olurdu.");
            Assert.AreEqual(4, Need(map, EdgeType.Triangle, 100), "×1 çarpan enerjiyi etkisiz kılar.");
        }

        [Test]
        public void Score_IsTheLowestOfTheFourNeeds_BoltAndTrackDoNotCount()
        {
            var map = new CellMap();
            Place(map, P, "XCTTS");
            Place(map, R1, "NNCBX");
            int[] needs = ScoreRules.NeedValues(map, Times2);
            CollectionAssert.AreEqual(new[] { 2, 2, 1, 2 }, needs, "Daire 2 (uyumlu), Üçgen 2, Kare 1, Artı 2.");
            Assert.AreEqual(1, ScoreRules.MinNeed(map, Times2));
        }
        [Test]
        public void Config_EnergyMultiplier_DefaultsToTimesTwo_AndCannotLowerProduction()
        {
            Assert.AreEqual(200, GameConfig.Default.EnergyPercent);
            foreach (int invalid in new[] { 99, GameConfig.MaxEnergyPercent + 1 })
            {
                Assert.Throws<ArgumentOutOfRangeException>(() => new GameConfig(40, new[] { 10, 50, 27, 10, 3 },
                    new[] { 0, 21, 21, 21, 21, 10, 6 }, 10, 1, 3, freeSends: 5, energyPercent: invalid), invalid.ToString());
                Assert.Throws<ArgumentOutOfRangeException>(() => new PlacementSession(new FixedTileSource(T("NNNNN")), 5, invalid));
                Assert.Throws<ArgumentOutOfRangeException>(() => ScoreRules.NeedValues(new CellMap(), invalid));
            }

            // Oturumun ihtiyaçları ve skoru oturumun çarpanını kullanır.
            var session = new PlacementSession(new FixedTileSource(T("TTTNB"), T("NNNBN")), 5, 150);
            Assert.AreEqual(150, session.EnergyPercent);
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(P));
            Assert.AreEqual(3, session.NeedValues()[1], "Enerjisiz 3'lük Üçgen.");
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(S2));
            Assert.AreEqual(4, session.NeedValues()[1], "3 × 1,5 = 4,5 → 4 (oturumun çarpanı, varsayılan ×2 değil).");
            Assert.AreEqual(0, session.MinNeed);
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
                        if (!GroupTests.BestFit(session, out CellCoord cell, out int rotation))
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
                // Baştan hesap hamle sırasını bilmez; şanslı beşgenin Line'a katılması konduğu andaki komşulara bağlı (ayrı test).
                var session = new PlacementSession(new TileDeck(seed, GameConfig.Default.WithLuckyEvery(0)));
                int moves = 0;
                while (session.HasHand && moves < 60)
                {
                    if (!GroupTests.BestFit(session, out CellCoord cell, out int rotation))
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

        private static string Lines(CellMap map)
        {
            var members = new Dictionary<int, List<string>>();
            var info = new Dictionary<int, TrackLine>();
            foreach (CellCoord cell in map.OccupiedCells)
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
        private static string RecountLines(CellMap map)
        {
            var seen = new HashSet<CellCoord>();
            var lines = new List<(List<string>, int, int)>();
            foreach (CellCoord start in map.OccupiedCells)
            {
                map.TryGetTile(start, out Tile startTile);
                if (seen.Contains(start) || startTile.CountOf(EdgeType.Track) == 0)
                {
                    continue;
                }
                var cells = new List<string>();
                int open = 0;
                var queue = new Queue<CellCoord>();
                queue.Enqueue(start);
                seen.Add(start);
                while (queue.Count > 0)
                {
                    CellCoord cell = queue.Dequeue();
                    cells.Add(cell.ToString());
                    map.TryGetTile(cell, out Tile tile);
                    for (int i = 0; i < 5; i++)
                    {
                        var direction = (CellEdge)i;
                        if (tile[direction] != EdgeType.Track)
                        {
                            continue;
                        }
                        CellCoord other = cell.Neighbor(direction);
                        if (!map.TryGetTile(other, out Tile neighbor))
                        {
                            open++;
                        }
                        else if (neighbor[CellEdges.Opposite(direction)] == EdgeType.Track && seen.Add(other))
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
                controller.Begin(new FixedTileSource(T("NBTNN"), T("NTNNN"), T("NNBNN")));
                Assert.IsNotNull(controller.EnergyView, "Denetleyici enerji görünümünü kendisi ekler.");

                PlaceWith(controller, mapView, P);
                PlaceWith(controller, mapView, X);
                Assert.AreEqual(0, controller.EnergyView.MarkedEdges);
                PlaceWith(controller, mapView, R1);
                // Enerjili Üçgen grubu: P ve X = 2 kenar. Şimşek grubu da enerjili ama skora girmediği için
                // işaretlenmez (Ege'nin kararı).
                Assert.AreEqual(2, controller.EnergyView.MarkedEdges);
                Assert.AreEqual(1 << 2, controller.EnergyView.MaskAt(P), "Üçgen kenarı, Şimşek kenarı değil.");
                Assert.AreEqual(0, controller.EnergyView.MaskAt(R1), "Yalnızca Şimşek taşıyan karo işaretsiz.");
                Assert.AreEqual(1 << 1, controller.EnergyView.MaskAt(X), "Grubun öbür ucu da işaretli.");

                Assert.IsTrue(controller.Undo());
                Assert.AreEqual(0, controller.EnergyView.MarkedEdges, "Geri alınca işaret kalkar.");
                Assert.AreEqual(0, controller.EnergyView.MaskAt(P));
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

        private static float MaxCorner()
        {
            float max = 0f;
            for (int i = 0; i < 5; i++)
            {
                max = Mathf.Max(max, TileGeometry.CornerBefore(i, 1f).magnitude);
            }
            return max;
        }

        private static void PlaceWith(PlacementController controller, MapView mapView, CellCoord cell)
        {
            controller.HoverAt(mapView.Layout.CellToWorld(cell));
            Assert.IsTrue(controller.HasHover && controller.HoverCell == cell, cell.ToString());
            Assert.IsTrue(controller.PlaceAtHover(), cell.ToString());
        }

        [Test]
        public void EnergyMesh_IsOneSolidColour_InsideTheTile()
        {
            var palette = ScriptableObject.CreateInstance<TilePalette>();
            try
            {
                Mesh mesh = OverlayMeshBuilder.BuildEnergyMesh(palette, 0b11111);
                try
                {
                    Assert.Greater(mesh.vertexCount, 0);
                    foreach (Vector3 vertex in mesh.vertices)
                    {
                        Assert.LessOrEqual(new Vector2(vertex.x, vertex.z).magnitude, MaxCorner() * palette.CornerRadius + 1e-4f,
                            "İşaret karonun içinde kalır (kenar çizgisindeki ışıldamaya taşmaz).");
                        Assert.Greater(vertex.y, palette.Thickness, "Karonun üst yüzünün üstünde.");
                    }
                    var surfaces = new HashSet<InkSurface>();
                    foreach (Color32 color in mesh.colors32)
                    {
                        surfaces.Add(MeshBuffer.Decode(color));
                    }
                    CollectionAssert.AreEquivalent(new[] { InkSurface.Ink }, surfaces, "Bauhaus (2026-11-20): tek renk kömür zikzak.");
                }
                finally
                {
                    UnityEngine.Object.DestroyImmediate(mesh);
                }
                Assert.Throws<ArgumentOutOfRangeException>(() => OverlayMeshBuilder.BuildEnergyMesh(palette, 32));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(palette);
            }
        }
    }
}
