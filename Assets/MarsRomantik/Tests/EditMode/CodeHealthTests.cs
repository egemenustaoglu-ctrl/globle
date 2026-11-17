using System.Collections.Generic;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;
using MarsRomantik.Game.Play;
using MarsRomantik.Game.View;
using NUnit.Framework;
using UnityEngine;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>Gözden geçirme 2026-11-17 kod sağlığı turu: D5, D8, E2, D6.</summary>
    public class CodeHealthTests
    {
        [Test]
        public void ScreenBlocks_EqualScoreBlocks_ForEveryTile()
        {
            // D8: ekrandaki bloklar (TileMeshBuilder.Runs) ile skorun blokları (ElementGroups.ComputeBlocks) bütün
            // 7^6 karoda aynı kenar kümeleri olmalı.
            var types = new[] { EdgeType.Neutral, EdgeType.Circle, EdgeType.Triangle, EdgeType.Square, EdgeType.Cross,
                EdgeType.Bolt, EdgeType.Track };
            var edges = new EdgeType[6];
            var blocks = new int[6];
            int checkedTiles = 0;
            for (int code = 0; code < 117649; code++)
            {
                int rest = code;
                for (int i = 0; i < 6; i++)
                {
                    edges[i] = types[rest % 7];
                    rest /= 7;
                }
                Tile tile = Tile.FromEdges(edges);
                int blockCount = ElementGroups.ComputeBlocks(tile, blocks);
                int elementRuns = 0;
                foreach ((int start, int length) in TileMeshBuilder.Runs(tile))
                {
                    if (!EdgeTypes.IsElement(tile.GetEdge(start)))
                    {
                        continue;
                    }
                    elementRuns++;
                    int block = blocks[start];
                    int members = 0;
                    for (int k = 0; k < length; k++)
                    {
                        if (blocks[(start + k) % 6] != block)
                        {
                            Assert.Fail("Karo " + tile + ": koşu tek blokta değil"); // mesaj yalnızca hatada kurulur
                        }
                    }
                    foreach (int b in blocks)
                    {
                        members += b == block ? 1 : 0;
                    }
                    if (members != length)
                    {
                        Assert.Fail("Karo " + tile + ": blok koşudan büyük");
                    }
                }
                if (blockCount != elementRuns)
                {
                    Assert.Fail("Karo " + tile + ": blok sayısı farklı");
                }
                checkedTiles++;
            }
            Assert.AreEqual(117649, checkedTiles);
        }

        [Test]
        public void ForGame_UsesTheWholeConfig()
        {
            // D9.
            PlacementSession session = PlacementSession.ForGame(GameConfig.Default, 42);
            Assert.AreEqual(GameConfig.Default.FreeSends, session.FreeSendsLeft);
            Assert.AreEqual(GameConfig.Default.EnergyPercent, session.EnergyPercent);
            Assert.IsNotNull(session.Quests);
            Assert.AreEqual(GameConfig.Default.QuestChancePercent, session.Quests.Rules.ChancePercent);
            Assert.AreEqual(42, session.Quests.Rules.Seed);
            Assert.AreEqual(GameConfig.Default.StartingDeckSize, session.TilesLeft);
        }

        [Test]
        public void SessionVersion_IncreasesOnEveryStateChange_NotOnRotate()
        {
            // D5.
            var session = new PlacementSession(new ListSource(TileText.Parse("CNNNNN"), TileText.Parse("NNNNNN"),
                TileText.Parse("NNNNNN"), TileText.Parse("NNNNNN")));
            int v = session.Version;
            session.RotateHandClockwise();
            Assert.AreEqual(v, session.Version, "Döndürme haritayı değiştirmez.");
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(new Core.Hex.HexCoord(1, 0)));
            Assert.Greater(session.Version, v); v = session.Version;
            Assert.IsTrue(session.TryUndo());
            Assert.Greater(session.Version, v); v = session.Version;
            Assert.IsTrue(session.TrySendHandToBottom());
            Assert.Greater(session.Version, v); v = session.Version;
            session.EndGame();
            Assert.Greater(session.Version, v);
        }

        [TestCase(1920, 1080)]
        [TestCase(1024, 768)]
        [TestCase(2560, 1080)]
        public void ScreenToUi_CenterAndCorners_InEveryAspect(int screenWidth, int screenHeight)
        {
            // E2: pencere oranı ne olursa olsun ekranın ortası arayüzün (0,0)'ı, piksel ekranın köşeleri ±yarı boyut;
            // siyah kenar (letterbox) arayüz dışıdır.
            const int width = PixelDisplay.DefaultWidth, height = PixelDisplay.DefaultHeight;
            Rect view = PixelMath.FitRect(screenWidth, screenHeight, width, height);
            Assert.IsTrue(HudView.ScreenToUi(view, width, height, view.center, out Vector2Int center));
            Assert.LessOrEqual(Mathf.Abs(center.x), 1);
            Assert.LessOrEqual(Mathf.Abs(center.y), 1);
            Assert.IsTrue(HudView.ScreenToUi(view, width, height, view.min + Vector2.one * 0.5f, out Vector2Int corner));
            Assert.AreEqual(-width / 2, corner.x);
            Assert.AreEqual(-height / 2, corner.y);
            if (view.xMin > 1f)
            {
                Assert.IsFalse(HudView.ScreenToUi(view, width, height, new Vector2(view.xMin - 1f, view.center.y), out _),
                    "Yan siyah kenar arayüz değil.");
            }
            if (view.yMin > 1f)
            {
                Assert.IsFalse(HudView.ScreenToUi(view, width, height, new Vector2(view.center.x, view.yMin - 1f), out _),
                    "Alt siyah kenar arayüz değil.");
            }
        }

        [Test]
        public void CellMeshCache_OwnsItsMeshes()
        {
            // D6.
            var cache = new CellMeshCache();
            var a = new Mesh();
            var b = new Mesh();
            var c = new Mesh();
            var cell = new Core.Hex.HexCoord(1, 2);
            cache.Sync(1);
            cache.Set(cell, a);
            cache.Set(cell, b);
            Assert.IsTrue(a == null, "Değiştirilen mesh yok edilir.");
            cache.Set(new Core.Hex.HexCoord(0, 0), c);
            cache.PruneExcept(new HashSet<Core.Hex.HexCoord> { cell });
            Assert.IsTrue(c == null, "Budanan mesh yok edilir.");
            Assert.AreEqual(1, cache.Count);
            Assert.IsFalse(cache.Sync(1));
            Assert.IsTrue(cache.Sync(2), "Sürüm değişince boşalır.");
            Assert.IsTrue(b == null);
            Assert.AreEqual(0, cache.Count);
            var d = new Mesh();
            cache.Set(cell, d);
            Assert.IsTrue(cache.Release(cell));
            Assert.IsTrue(d == null, "Bırakılan mesh yok edilir.");
            Assert.IsFalse(cache.Release(cell));
        }
    }
}