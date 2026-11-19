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
        public void EveryQualityLevel_RendersAtFullScale()
        {
            // Ege (2026-11-19): WebGL "Mobile" kalite seviyesini kullanıyordu; render ölçeği 0.8 olunca 640x360'lık piksel
            // ekran 512x288 çizilip geri büyütülüyor, yazılardan piksel satırları düşüyordu. Her seviyede ölçek 1 olmalı.
            int checkedLevels = 0;
            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                UnityEngine.Rendering.RenderPipelineAsset asset = QualitySettings.GetRenderPipelineAssetAt(i);
                if (asset == null)
                {
                    continue;
                }
                System.Reflection.PropertyInfo scale = asset.GetType().GetProperty("renderScale");
                Assert.IsNotNull(scale, "URP varlığında renderScale yok: " + asset.name);
                Assert.AreEqual(1f, (float)scale.GetValue(asset), 0.0001f, QualitySettings.names[i] + " (" + asset.name + ")");
                checkedLevels++;
            }
            Assert.Greater(checkedLevels, 0);
        }

        [Test]
        public void ScreenBlocks_EqualScoreBlocks_ForEveryTile()
        {
            // D8: ekrandaki bloklar (TileMeshBuilder.Runs) ile skorun blokları (ElementGroups.ComputeBlocks) bütün
            // 7^5 karoda aynı kenar kümeleri olmalı.
            var types = new[] { EdgeType.Neutral, EdgeType.Circle, EdgeType.Triangle, EdgeType.Square, EdgeType.Cross,
                EdgeType.Bolt, EdgeType.Track };
            var edges = new EdgeType[5];
            var blocks = new int[5];
            int checkedTiles = 0;
            for (int code = 0; code < 16807; code++)
            {
                int rest = code;
                for (int i = 0; i < 5; i++)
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
                        if (blocks[(start + k) % 5] != block)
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
            Assert.AreEqual(16807, checkedTiles);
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

        // D4 hata güvenliği için: çekişte istenince hata atan kaynak.
        private sealed class FailingSource : ITileSource
        {
            private readonly ITileSource _inner;
            public bool FailNextDraw;
            public FailingSource(ITileSource inner) { _inner = inner; }
            public int Remaining => _inner.Remaining;
            public bool TryDraw(out Tile tile)
            {
                if (FailNextDraw)
                {
                    FailNextDraw = false;
                    throw new System.InvalidOperationException("Deneme hatası");
                }
                return _inner.TryDraw(out tile);
            }
            public void AddTiles(int count) => _inner.AddTiles(count);
            public bool TryPeek(int offset, out Tile tile) => _inner.TryPeek(offset, out tile);
            public TileSourceState SaveState() => _inner.SaveState();
            public void RestoreState(TileSourceState state) => _inner.RestoreState(state);
            public bool CanSendToBottom(bool paid) => _inner.CanSendToBottom(paid);
            public bool TrySendDrawnToBottom(bool paid, out Tile removed, out int newEntry) =>
                _inner.TrySendDrawnToBottom(paid, out removed, out newEntry);
            public int DrawnIndex => _inner.DrawnIndex;
        }

        [Test]
        public void PlaceFailingHalfway_LeavesTheSessionAsBefore()
        {
            // D4: hamle ortasında hata çıkarsa karo haritada kalmaz, sayaçlar ve el eski haline döner.
            var source = new FailingSource(new ListSource(TileText.Parse("NCNNN"), TileText.Parse("NCNNN"), TileText.Parse("NNNNN")));
            var session = new PlacementSession(source, quests: new QuestRules(3, chancePercent: 100));
            Tile hand = session.Hand;
            int placed = session.PlacedCount, left = session.TilesLeft;
            source.FailNextDraw = true;
            Assert.Throws<System.InvalidOperationException>(() => session.TryPlaceHand(Core.Grid.CellCoord.Origin.Neighbor(Core.Grid.CellEdge.LowerRight)));
            Assert.IsFalse(session.Map.TryGetTile(Core.Grid.CellCoord.Origin.Neighbor(Core.Grid.CellEdge.LowerRight), out _), "Karo haritadan kalktı.");
            Assert.AreEqual(placed, session.PlacedCount);
            Assert.AreEqual(left, session.TilesLeft);
            Assert.AreEqual(hand, session.Hand, "El aynı karo.");
            Assert.IsFalse(session.CanUndo, "Yarım hamle geri alma kaydı bırakmaz.");
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(Core.Grid.CellCoord.Origin.Neighbor(Core.Grid.CellEdge.LowerRight)), "Sonra normal oynanır.");
        }

        [TestCase(true, false, false, false, false, false, FlowAction.TogglePause)]
        [TestCase(true, false, false, false, true, false, FlowAction.TogglePause)]
        [TestCase(true, false, false, false, false, true, FlowAction.None)]
        [TestCase(false, true, false, false, true, false, FlowAction.EndGame)]
        [TestCase(false, true, false, false, false, false, FlowAction.None)]
        [TestCase(false, false, true, false, false, false, FlowAction.None)]
        [TestCase(false, false, true, false, true, false, FlowAction.None)]
        [TestCase(false, false, true, false, false, true, FlowAction.NewGame)]
        [TestCase(false, false, false, true, false, false, FlowAction.Undo)]
        [TestCase(false, false, false, true, true, false, FlowAction.None)]
        [TestCase(false, false, false, true, false, true, FlowAction.None)]
        public void GameFlow_ShortcutRules(bool esc, bool e, bool r, bool z, bool paused, bool over, FlowAction expected)
        {
            // D1: kısayol kuralları tek yerde; R yalnızca oyun sonunda (Ege'nin kararı).
            Assert.AreEqual(expected, GameFlow.Decide(esc, e, r, z, paused, over));
        }
        [Test]
        public void SessionVersion_IncreasesOnEveryStateChange_NotOnRotate()
        {
            // D5.
            var session = new PlacementSession(new ListSource(TileText.Parse("NCNNN"), TileText.Parse("NNNNN"),
                TileText.Parse("NNNNN"), TileText.Parse("NNNNN")));
            int v = session.Version;
            session.RotateHandClockwise();
            Assert.AreEqual(v, session.Version, "Döndürme haritayı değiştirmez.");
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(Core.Grid.CellCoord.Origin.Neighbor(Core.Grid.CellEdge.LowerRight)));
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
            var cell = new Core.Grid.CellCoord(2, 45);
            cache.Sync(1);
            cache.Set(cell, a);
            cache.Set(cell, b);
            Assert.IsTrue(a == null, "Değiştirilen mesh yok edilir.");
            cache.Set(new Core.Grid.CellCoord(2, 0), c);
            cache.PruneExcept(new HashSet<Core.Grid.CellCoord> { cell });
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