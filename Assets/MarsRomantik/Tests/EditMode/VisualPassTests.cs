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
    /// Görsel tur (Ege, 2026-11-29: "grafikleri iyileştir, sembolleri ve görevleri daha anlaşılır kıl"): dikişsiz renk
    /// alanları, yumuşak yan yüzler, görev cümleleri ve rozetin hedef sayısı.
    /// </summary>
    public sealed class VisualPassTests
    {
        private static CellMap MapWith(Tile start, Tile neighbor, out CellCoord placed)
        {
            var map = new CellMap(Planet.Get(Planet.DefaultSize));
            placed = default;
            foreach (CellCoord cell in map.GetFrontierSorted())
            {
                if (map.TryPlace(cell, neighbor) == PlacementResult.Ok)
                {
                    placed = cell;
                    break;
                }
            }
            return map;
        }

        [Test]
        public void Seams_BridgeOnlyMatchingEdges()
        {
            // Başlangıç karosu Nötr: Nötr komşu eşleşir, kare komşu eşleşmez.
            CellMap white = MapWith(default, Tile.Uniform(EdgeType.Neutral), out CellCoord a);
            Assert.AreNotEqual(0, SeamLayer.MatchMask(white, a), "Aynı tip kenar köprülenir");
            Assert.AreNotEqual(0, SeamLayer.MatchMask(white, white.StartCell));
            CellMap mixed = MapWith(default, Tile.Uniform(EdgeType.Square), out CellCoord b);
            Assert.AreEqual(0, SeamLayer.MatchMask(mixed, b), "Farklı tip kenarda dikiş kalır");
            Assert.AreEqual(0, SeamLayer.MatchMask(mixed, mixed.StartCell));
        }

        [Test]
        public void SeamMesh_FillsMatchedAndGlowingEdges()
        {
            var palette = ScriptableObject.CreateInstance<TilePalette>();
            Mesh Build(EdgeType type, int mask, int glow) => SeamLayer.BuildSeamMesh(Tile.Uniform(type), mask, palette, CellShape.Regular, glow);
            Mesh none = Build(EdgeType.Circle, 0, 0), one = Build(EdgeType.Circle, 1, 0), white = Build(EdgeType.Neutral, 1, 0),
                track = Build(EdgeType.Track, 1, 0), glow = Build(EdgeType.Circle, 0, 1);
            try
            {
                Assert.AreEqual(0, none.vertexCount, "Komşu yoksa uzantı yok");
                Assert.AreEqual(palette.Thickness, one.bounds.max.y, 1e-4f, "Eşleşen kenar üst yüz yüksekliğinde");
                Assert.AreEqual(0f, one.bounds.min.y, 1e-4f, "Katı: yan yüzleri tabana iner");
                CollectionAssert.DoesNotContain(SurfaceBytes(one), (byte)InkSurface.Glow, "Eşleşen kenarda ışık yok");
                CollectionAssert.DoesNotContain(SurfaceBytes(one), (byte)SeamLayer.FaintLineSurface, "Renkte çizgi yok");
                CollectionAssert.Contains(SurfaceBytes(white), (byte)SeamLayer.FaintLineSurface, "Beyazda soluk çizgi");
                Assert.Greater(track.vertexCount, white.vertexCount, "Hat köprüde de sürer");
                CollectionAssert.Contains(SurfaceBytes(glow), (byte)InkSurface.Glow, "Eşleşmeyen kenarda ışık");
                Assert.AreEqual(palette.Thickness * (1f - SeamLayer.GlowDepth), glow.bounds.max.y, 1e-4f, "Işık karoların biraz altında");
            }
            finally
            {
                foreach (Mesh mesh in new[] { none, one, white, track, glow })
                {
                    Object.DestroyImmediate(mesh);
                }
                Object.DestroyImmediate(palette);
            }
        }

        [Test]
        public void Seams_AreWatertight_AndTilesNeverOverlap_OnEveryPlanet()
        {
            // Ege (2026-12-01): "glitchy bir yer görmek istemiyorum".
            var palette = ScriptableObject.CreateInstance<TilePalette>();
            var host = new GameObject("Dikiş testi");
            var view = host.AddComponent<MapView>();
            try
            {
                view.Configure(palette, null, 1f);
                foreach (int size in LevelProgress.PlanetSizes)
                {
                    view.SetPlanet(Planet.Get(size));
                    for (int index = 0; index < Planet.CellCountFor(size); index++)
                    {
                        var cell = new CellCoord(size, index);
                        CellShape body = view.ShapeOf(cell).Inset(palette.Gap);
                        for (int e = 0; e < CellEdges.Count; e++)
                        {
                            string where = "boy " + size + ", hücre " + index + ", kenar " + e;
                            CellCoord other = cell.Neighbor((CellEdge)e);
                            int back = (int)CellEdges.Opposite((CellEdge)e);
                            Vector3 a = SeamLayer.WeldPoint(view, cell, e), b = SeamLayer.WeldPoint(view, cell, (e + 1) % 5);
                            Assert.Less(Vector3.Distance(a, SeamLayer.WeldPoint(view, other, (back + 1) % 5)), 1e-3f, where + ": köşe ortak");
                            Assert.Less(Vector3.Distance(b, SeamLayer.WeldPoint(view, other, back)), 1e-3f, where + ": köşe ortak");
                            // Merkezden ve ortak kenardan geçen düzlem iki karoyu ayırır; gövde kendi yanında kalmalı.
                            Vector3 wall = Vector3.Cross(a, b).normalized;
                            if (Vector3.Dot(wall, view.CellToLocalPosition(cell)) < 0f)
                            {
                                wall = -wall;
                            }
                            foreach (Vector3 corner in new[] { body.CornerBefore(e), body.CornerAfter(e) })
                            {
                                foreach (float y in new[] { 0f, palette.Thickness })
                                {
                                    Assert.Greater(Vector3.Dot(wall, view.CellLocalToMap(cell, corner + Vector3.up * y)), 0.002f,
                                        where + ": gövde komşunun alanına girmez");
                                }
                            }
                        }
                    }
                }
            }
            finally
            {
                view.ReleaseResources();
                Object.DestroyImmediate(host);
                Object.DestroyImmediate(palette);
            }
        }

        [Test]
        public void Seams_BothTilesMeetAtTheSamePoint_OnAHalfFilledPlanet()
        {
            var palette = ScriptableObject.CreateInstance<TilePalette>();
            var host = new GameObject("Dikiş testi");
            var view = host.AddComponent<MapView>();
            try
            {
                view.Configure(palette, null, 1f);
                foreach (int seed in new[] { 1, 2, 3 })
                {
                    CellMap map = PlacementController.BuildDemoMap(GameConfig.Default, seed, 40);
                    view.Rebuild(map);
                    int shared = 0;
                    foreach (CellCoord cell in map.OccupiedCells)
                    {
                        for (int e = 0; e < CellEdges.Count; e++)
                        {
                            CellCoord other = cell.Neighbor((CellEdge)e);
                            if (!map.IsOccupied(other))
                            {
                                continue;
                            }
                            int back = (int)CellEdges.Opposite((CellEdge)e);
                            foreach (float height in new[] { 1f, 1f - SeamLayer.GlowDepth })
                            {
                                Assert.Less(Vector3.Distance(SeamLayer.SharedPoint(view, map, cell, e, false, height),
                                    SeamLayer.SharedPoint(view, map, other, back, true, height)), 1e-3f, cell + " kenar " + e);
                                shared++;
                            }
                        }
                    }
                    Assert.Greater(shared, 60);
                }
            }
            finally
            {
                view.ReleaseResources();
                Object.DestroyImmediate(host);
                Object.DestroyImmediate(palette);
            }
        }

        private static System.Collections.Generic.List<byte> SurfaceBytes(Mesh mesh)
        {
            var bytes = new System.Collections.Generic.List<byte>();
            foreach (Color32 c in mesh.colors32)
            {
                bytes.Add(c.r);
            }
            return bytes;
        }

        [Test]
        public void QuestSentence_SaysWhatToDo_InSides()
        {
            var grow = new Quest(1, QuestKind.Grow, EdgeType.Square, 9, 0, 1, default, 0);
            Assert.AreEqual("Grow this square patch to 9 sides (now 3)", HudText.QuestSentence(grow, 3));
            var line = new Quest(2, QuestKind.Track, EdgeType.Track, 6, 0, 1, default, 0);
            Assert.AreEqual("Extend this line to 6 tiles (now 2)", HudText.QuestSentence(line, 2));
            var close = new Quest(3, QuestKind.Close, EdgeType.Circle, 0, 0, 1, default, 0);
            Assert.AreEqual("Close this circle patch: 1 open side left", HudText.QuestSentence(close, 1));
            Assert.AreEqual("Close this circle patch: 4 open sides left", HudText.QuestSentence(close, 4));
            foreach (char c in HudText.QuestSentence(grow, 3) + HudText.QuestSentence(close, 4))
            {
                Assert.IsTrue(c == ' ' || PixelFont.Supports(c), "Çizimi olmayan harf: " + c);
            }
        }

        [Test]
        public void MapBadge_ShowsTheTarget_AndCloseQuestsGetAFlag()
        {
            var grow = new Quest(1, QuestKind.Grow, EdgeType.Square, 9, 0, 1, default, 0);
            Assert.AreEqual("9", QuestTags.MapText(grow, 3), "Hedef; ne kadar büyüdüğünü halka gösterir");
            var close = new Quest(3, QuestKind.Close, EdgeType.Circle, 0, 0, 1, default, 0);
            Assert.AreEqual("2", QuestTags.MapText(close, 2), "Kalan açık kenar");
            Assert.Greater(QuestTags.BadgeWidth(QuestKind.Close, "2"), QuestTags.BadgeWidth(QuestKind.Grow, "2"), "Bayrak yer kaplar");
        }

        [Test]
        public void LostQuest_IsExplained()
        {
            var grow = new Quest(1, QuestKind.Grow, EdgeType.Square, 9, 0, 1, default, 0);
            Assert.AreEqual("Quest lost: patch closed at 6/9", HudView.QuestLostText(grow, 6));
            var line = new Quest(2, QuestKind.Track, EdgeType.Track, 6, 0, 1, default, 0);
            Assert.AreEqual("Quest lost: line closed at 2/6", HudView.QuestLostText(line, 2));
        }

        [Test]
        public void SideFaces_AreADarkerToneOfTheirSlice()
        {
            Assert.AreEqual(InkSurface.CircleSide, TilePalette.SideSurfaceFor(EdgeType.Circle));
            Assert.AreEqual(InkSurface.PaperSide, TilePalette.SideSurfaceFor(EdgeType.Neutral));
            Assert.AreEqual(InkSurface.PaperSide, TilePalette.SideSurfaceFor(EdgeType.Track));
            Assert.AreEqual(InkSurface.Ink, TilePalette.SideSurfaceFor(EdgeType.Bolt));
        }
    }
}
