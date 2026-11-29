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
        public void SeamMesh_ReachesPastTheSharedEdge_AtTileTopHeight()
        {
            var palette = ScriptableObject.CreateInstance<TilePalette>();
            try
            {
                Mesh none = SeamLayer.BuildSeamMesh(Tile.Uniform(EdgeType.Circle), 0, palette, CellShape.Regular);
                Assert.AreEqual(0, none.vertexCount, "Eşleşme yoksa köprü yok");
                Mesh one = SeamLayer.BuildSeamMesh(Tile.Uniform(EdgeType.Circle), 1, palette, CellShape.Regular);
                Assert.Greater(one.vertexCount, 0);
                float reach = 0f;
                foreach (Vector3 v in one.vertices)
                {
                    Assert.AreEqual(palette.Thickness, v.y, 1e-4f, "Üst yüz yüksekliğinde");
                    reach = Mathf.Max(reach, new Vector2(v.x, v.z).magnitude);
                }
                Assert.Greater(reach, 1f, "Ortak kenarın ötesine uzanır (kürede aradan yan yüz görünmesin)");
                // Beyaz alanda soluk çizgi (Ege, 2026-11-29); renkli alanda yok.
                Mesh white = SeamLayer.BuildSeamMesh(Tile.Uniform(EdgeType.Neutral), 1, palette, CellShape.Regular);
                CollectionAssert.Contains(SurfaceBytes(white), (byte)SeamLayer.FaintLineSurface, "Beyazda çizgi");
                CollectionAssert.DoesNotContain(SurfaceBytes(one), (byte)SeamLayer.FaintLineSurface, "Renkte çizgi yok");
                Object.DestroyImmediate(white);
                Mesh track = SeamLayer.BuildSeamMesh(Tile.Uniform(EdgeType.Track), 1, palette, CellShape.Regular);
                Assert.Greater(track.vertexCount, one.vertexCount, "Hat köprüde de sürer");
                Object.DestroyImmediate(none);
                Object.DestroyImmediate(one);
                Object.DestroyImmediate(track);
            }
            finally
            {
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
