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
    /// <summary>M3-4 görev arayüzü: açık kenar ve uç sorguları, görev etiketleri, açık kenar vurgusu.</summary>
    public class QuestUiTests
    {
        private static PlacementSession PlayedSession(int seed, int moves, QuestRules quests = null) =>
            PlayFirstLegal(new PlacementSession(new TileDeck(seed, GameConfig.Default), quests: quests), moves);

        // ---------- Çekirdek sorguları ----------

        [Test]
        public void GroupOpenEdges_MatchCountAndFaceEmptyCells()
        {
            foreach (int seed in new[] { 1, 2, 3 })
            {
                PlacementSession session = PlayedSession(seed, 40);
                CellMap map = session.Map;
                var edges = new List<(CellCoord cell, CellEdge edge)>();
                int checkedGroups = 0;
                var seen = new HashSet<int>();
                foreach (CellCoord cell in map.OccupiedCells)
                {
                    for (int i = 0; i < 5; i++)
                    {
                        int block = map.Groups.BlockAt(cell, (CellEdge)i);
                        if (block < 0 || !seen.Add(map.Groups.GroupOfBlock(block).Id))
                        {
                            continue;
                        }
                        ElementGroup group = map.Groups.GroupOfBlock(block);
                        edges.Clear();
                        map.Groups.GetOpenEdges(block, edges);
                        Assert.AreEqual(group.OpenEdges, edges.Count, $"grup {group.Id}");
                        foreach ((CellCoord c, CellEdge e) in edges)
                        {
                            Assert.IsFalse(map.TryGetTile(c.Neighbor(e), out _), "açık kenar boş hücreye bakmalı");
                            Assert.AreEqual(group.Id, map.Groups.GroupOfBlock(map.Groups.BlockAt(c, e)).Id);
                        }
                        checkedGroups++;
                    }
                }
                Assert.Greater(checkedGroups, 5);
            }
        }

        [Test]
        public void TrackOpenEnds_MatchCount()
        {
            int checkedLines = 0;
            foreach (int seed in new[] { 4, 5, 6, 7 })
            {
                PlacementSession session = PlayedSession(seed, 50);
                CellMap map = session.Map;
                var ends = new List<(CellCoord cell, CellEdge edge)>();
                foreach (CellCoord cell in map.OccupiedCells)
                {
                    int node = map.Tracks.NodeAt(cell);
                    if (node < 0)
                    {
                        continue;
                    }
                    TrackLine line = map.Tracks.LineOfNode(node);
                    ends.Clear();
                    map.Tracks.GetOpenEnds(node, ends);
                    Assert.AreEqual(line.OpenEnds, ends.Count);
                    foreach ((CellCoord c, CellEdge e) in ends)
                    {
                        Assert.IsFalse(map.TryGetTile(c.Neighbor(e), out _));
                        Assert.AreEqual(EdgeType.Track, map.TryGetTile(c, out Tile tile) ? tile[e] : EdgeType.Neutral);
                        Assert.AreEqual(line.Id, map.Tracks.LineOfNode(map.Tracks.NodeAt(c)).Id, "uç aynı hatta olmalı");
                    }
                    checkedLines++;
                }
            }
            Assert.Greater(checkedLines, 0, "Test boş geçmesin: hat olmalı");
        }

        [Test]
        public void QuestOpenEdges_FollowTheQuestsGroupOrLine()
        {
            PlacementSession session = PlayedSession(11, 60, new QuestRules(11, chancePercent: 100, decayPercent: 100));
            var edges = new List<(CellCoord cell, CellEdge edge)>();
            int open = 0;
            foreach (Quest quest in session.Quests.OpenQuests)
            {
                if (!quest.IsOnMap)
                {
                    continue;
                }
                edges.Clear();
                QuestBook.GetOpenEdges(session.Map, quest, edges);
                int expected = quest.IsTrack
                    ? session.Map.Tracks.LineOfNode(quest.Anchor).OpenEnds
                    : session.Map.Groups.GroupOfBlock(quest.Anchor).OpenEdges;
                if (quest.Kind != QuestKind.Close)
                {
                    // Alan, değdiği bukalemunun boş kenarlarından da büyür: onlar da yanar.
                    expected += quest.IsTrack ? session.Map.Tracks.LineOfNode(quest.Anchor).AdaptiveOpen
                        : session.Map.Groups.GroupOfBlock(quest.Anchor).AdaptiveOpen;
                }
                Assert.AreEqual(expected, edges.Count, quest.Kind + " " + quest.Id);
                open++;
            }
            Assert.Greater(open, 0, "Test boş geçmesin: açık görev olmalı");
        }

        // ---------- Etiketler ----------

        [Test]
        public void Layout_StacksTagsOfTheSameCell_AndHitsTheTopOne()
        {
            var sources = new List<(int, CellCoord, Vector2Int, string)>
            {
                (1, new CellCoord(2, 0), new Vector2Int(10, 20), "Büyüt 3/7"),
                (2, new CellCoord(2, 0), new Vector2Int(10, 20), "Bayrak 4"),
                (3, new CellCoord(2, 31), new Vector2Int(150, 20), "Hat 2/5"), // çakışmayacak kadar uzak
            };
            var tags = new List<QuestTag>();
            QuestTags.Layout(sources, tags);
            Assert.AreEqual(3, tags.Count);
            Assert.AreEqual(20 + QuestTags.Lift, tags[0].Rect.y);
            Assert.AreEqual(tags[0].Rect.yMax + QuestTags.Gap, tags[1].Rect.y, "Aynı hücrede üst üste");
            Assert.AreEqual(tags[0].Rect.y, tags[2].Rect.y, "Başka hücre kendi yerinde");
            Assert.AreEqual(10, tags[0].Rect.center.x, 1f, "Çapanın üstünde ortalı");
            Assert.IsFalse(tags[0].Rect.Overlaps(tags[1].Rect));

            Assert.IsTrue(QuestTags.TryHit(tags, new Vector2Int(10, tags[1].Rect.y + 1), out int hit));
            Assert.AreEqual(2, hit);
            Assert.IsFalse(QuestTags.TryHit(tags, new Vector2Int(-500, -500), out _));
        }

        [Test]
        public void Layout_NeighbourTagsDoNotOverlap_AndTagsUnderThePanelAreHidden()
        {
            var sources = new List<(int, CellCoord, Vector2Int, string)>
            {
                (1, new CellCoord(2, 0), new Vector2Int(0, 0), "Büyüt Üçgen 3/7"),
                (2, new CellCoord(2, 31), new Vector2Int(20, 0), "Büyüt Artı 1/5"), // komşu: üst üste binerdi
                (3, new CellCoord(2, 59), new Vector2Int(-300, 150), "Enerji Kare"),   // panelin altında
            };
            var panel = new List<RectInt> { new RectInt(-320, 100, 120, 80) };
            var tags = new List<QuestTag>();
            QuestTags.Layout(sources, tags, panel);
            Assert.AreEqual(2, tags.Count, "Panelin altındaki etiket gösterilmez.");
            Assert.IsFalse(tags[0].Rect.Overlaps(tags[1].Rect), "Komşu etiketler çakışmaz.");
            Assert.Greater(tags[1].Rect.y, tags[0].Rect.y, "Çakışan yukarı kayar.");
        }

        [Test]
        public void TagText_ShowsTargetAndProgress()
        {
            PlacementSession session = PlayedSession(11, 60, new QuestRules(11, chancePercent: 100, decayPercent: 100));
            int seen = 0;
            foreach (Quest quest in session.Quests.OpenQuests)
            {
                if (!quest.IsOnMap)
                {
                    continue;
                }
                // Sade rozet (görsel tur, 2026-11-29): simge, ilerleme halkası ve hedef ("9"); kesir yalnızca üzerine gelince.
                Assert.AreEqual(QuestTags.MapText(quest, session.Quests.ProgressNow(session.Map, quest)), QuestTags.Text(session, quest));
                if (quest.Kind == QuestKind.Grow)
                {
                    Assert.AreEqual(quest.Target.ToString(), QuestTags.Text(session, quest));
                }
                // Üzerine gelinen rozet ilerlemeyi yazar: klasik rozetin sayısıyla aynı (Ege, 2026-11-24).
                string hoverText = QuestTags.ProgressText(quest, session.Quests.ProgressNow(session.Map, quest));
                StylePrototype.UseClassic();
                Assert.AreEqual(QuestTags.Text(session, quest), hoverText);
                try
                {
                    CheckClassicBadge(session, quest);
                }
                finally
                {
                    StylePrototype.Reset();
                }
                seen++;
            }
            Assert.Greater(seen, 0);
        }

        [Test]
        public void QuestStrip_ShowsHandFirst_ThenOpenQuests_InTheTopRightCorner()
        {
            // Ege (2026-11-24): görevler sağ üstte simgeli, sade bir sütun; yazılı panel yok.
            PlacementSession session = PlayedSession(11, 60, new QuestRules(11, chancePercent: 100, decayPercent: 100));
            List<HudView.QuestStripItem> items = HudView.QuestStrip(session, null);
            int open = session.Quests.OpenQuests.Count;
            bool hasHand = session.HasHand && session.Quests.TryGetHandQuest(out _);
            Assert.AreEqual(open + (hasHand ? 1 : 0), items.Count);
            Assert.Greater(open, 0);
            if (hasHand)
            {
                Assert.IsTrue(items[0].Hand, "Eldeki görev en üstte");
            }
            foreach (HudView.QuestStripItem item in items)
            {
                if (!item.Hand)
                {
                    Assert.AreEqual(QuestTags.ProgressText(item.Quest, session.Quests.ProgressNow(session.Map, item.Quest)), item.Text,
                        "Sütun ilerlemeyi yazar (haritadaki rozetler yalnızca simge)");
                }
            }
            var buffer = new MeshBuffer();
            Assert.IsTrue(HudView.AddQuestStrip(buffer, items, PixelDisplay.DefaultWidth, PixelDisplay.DefaultHeight, out RectInt rect));
            Assert.Greater(buffer.TriangleCount, 0);
            Assert.LessOrEqual(rect.xMax, PixelDisplay.DefaultWidth / 2, "Ekrana sığar");
            Assert.LessOrEqual(rect.yMax, PixelDisplay.DefaultHeight / 2);
            Assert.Greater(rect.x, 0, "Sağ yarıda");
            Assert.Greater(rect.y, 0, "Üst yarıda");
            Assert.IsFalse(HudView.AddQuestStrip(new MeshBuffer(), new List<HudView.QuestStripItem>(), 640, 360, out _), "Görev yoksa çizilmez");
        }

        [Test]
        public void QuestStrip_RecordsARowPerQuestOnTheMap()
        {
            PlacementSession session = PlayedSession(11, 60, new QuestRules(11, chancePercent: 100, decayPercent: 100));
            List<HudView.QuestStripItem> items = HudView.QuestStrip(session, null);
            var rows = new List<(RectInt rect, int quest)>();
            Assert.IsTrue(HudView.AddQuestStrip(new MeshBuffer(), items, PixelDisplay.DefaultWidth, PixelDisplay.DefaultHeight,
                out RectInt strip, rows, -1));
            int onMap = 0;
            for (int i = 0; i < items.Count && i < HudView.QuestStripMax; i++)
            {
                onMap += !items[i].Hand && items[i].Quest.IsOnMap ? 1 : 0;
            }
            Assert.AreEqual(onMap, rows.Count, "Haritadaki her görevin satırı (eldeki görev tıklanmaz)");
            foreach ((RectInt rect, int quest) in rows)
            {
                Assert.IsTrue(strip.Contains(rect.position) && strip.Contains(rect.max - Vector2Int.one), "Satır sütunun içinde");
                Assert.IsTrue(session.Quests.OpenQuests.Any(q => q.Id == quest));
            }
        }

        [Test]
        public void ClickingAQuestRow_TurnsTheCameraToTheQuest()
        {
            // UI turu (2026-11-29): büyük gezegende görevi aramak zordu; listeden tıklayınca kamera oraya döner.
            var palette = ScriptableObject.CreateInstance<TilePalette>();
            var cameraObject = new GameObject("Görev listesi kamerası");
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            CameraController orbit = cameraObject.AddComponent<CameraController>();
            var host = new GameObject("Görev listesi testi");
            var map = host.AddComponent<MapView>();
            map.Configure(palette, null, 1f);
            var controller = host.AddComponent<PlacementController>();
            controller.HighScores = new MemoryHighScoreStore();
            controller.Configure(camera, null, 7);
            var hud = host.AddComponent<HudView>();
            hud.Configure(controller, null, null);
            try
            {
                controller.Begin(new TileDeck(7, GameConfig.Default), GameConfig.DefaultFreeSends, GameConfig.DefaultEnergyPercent,
                    new QuestRules(7, chancePercent: 100, decayPercent: 100));
                PlacementSession session = controller.Session;
                for (int move = 0; move < 14 && session.HasHand; move++)
                {
                    foreach (CellCoord cell in session.Map.GetFrontierSorted())
                    {
                        if (session.TryPlaceHand(cell) == PlacementResult.Ok)
                        {
                            break;
                        }
                    }
                }
                hud.Bind();
                Quest quest = session.Quests.OpenQuests.First(q => q.IsOnMap);
                Assert.IsTrue(hud.TryGetQuestRow(quest.Id, out RectInt row), "Görevin listede satırı var");
                Assert.AreEqual(quest.Id, hud.QuestRowAt(new Vector2Int(row.x + row.width / 2, row.y + row.height / 2)));
                Assert.AreEqual(-1, hud.QuestRowAt(new Vector2Int(0, 0)), "Ekranın ortası satır değil");

                Vector3 normal = host.transform.TransformDirection(map.CellNormal(quest.Cell));
                orbit.Face(-normal); // görev gezegenin arkasında
                Assert.Less(Vector3.Dot(-camera.transform.forward, normal), 0f);
                Assert.IsTrue(hud.FocusQuest(quest.Id));
                Assert.Greater(Vector3.Dot(-camera.transform.forward, normal), 0.95f, "Kamera göreve bakıyor");
                Assert.IsFalse(hud.FocusQuest(-5), "Olmayan görev");
            }
            finally
            {
                hud.Unbind();
                hud.ReleaseResources();
                controller.ReleaseResources();
                map.ReleaseResources();
                Object.DestroyImmediate(host);
                Object.DestroyImmediate(cameraObject);
                Object.DestroyImmediate(palette);
            }
        }

        private static void CheckClassicBadge(PlacementSession session, Quest quest)
        {
            {
                // Rozet (Ege, 2026-11-20): yazı yok, yalnızca ilerleme sayısı; tür ve tip simgeyle gösterilir.
                string text = QuestTags.Text(session, quest);
                int progress = session.Quests.ProgressNow(session.Map, quest);
                switch (quest.Kind)
                {
                    case QuestKind.Grow:
                    case QuestKind.Track: Assert.AreEqual(progress + "/" + quest.Target, text); break;
                    case QuestKind.Energy: Assert.AreEqual(string.Empty, text); break;
                    default: Assert.AreEqual(progress.ToString(), text); break;
                }
                Assert.LessOrEqual(QuestTags.BadgeWidth(quest.Kind, text), QuestTags.BadgeWidth(QuestKind.Grow, "99/99"),
                    "Rozet küçük kalmalı");
                Assert.Less(QuestTags.BadgeWidth(QuestKind.Grow, "99/99"), PixelUi.ButtonWidth("Grow Circle 9/99", 1) / 2,
                    "Eski yazılı etiketin yarısından dar");
            }
        }

        // ---------- Vurgu ----------

        [Test]
        public void Highlight_DrawsOneMarkerPerCellWithOpenEdges_AndHides()
        {
            var palette = ScriptableObject.CreateInstance<TilePalette>();
            var host = new GameObject("Vurgu testi");
            try
            {
                var mapView = host.AddComponent<MapView>();
                mapView.Configure(palette, null, 1f);
                var highlight = host.AddComponent<QuestHighlightView>();
                PlacementSession session = PlayedSession(11, 60, new QuestRules(11, chancePercent: 100, decayPercent: 100));
                Quest target = default;
                bool found = false;
                foreach (Quest quest in session.Quests.OpenQuests)
                {
                    if (quest.IsOnMap)
                    {
                        var edges = new List<(CellCoord, CellEdge)>();
                        QuestBook.GetOpenEdges(session.Map, quest, edges);
                        if (edges.Count > 0)
                        {
                            target = quest;
                            found = true;
                            break;
                        }
                    }
                }
                Assert.IsTrue(found, "Açık kenarlı görev olmalı");

                highlight.Show(session.Map, target);
                var all = new List<(CellCoord cell, CellEdge edge)>();
                QuestBook.GetOpenEdges(session.Map, target, all);
                var cells = new HashSet<CellCoord>();
                foreach ((CellCoord cell, CellEdge _) in all)
                {
                    cells.Add(cell);
                }
                Assert.AreEqual(all.Count, highlight.HighlightedEdges);
                Assert.AreEqual(target.Id, highlight.QuestId);
                Assert.AreEqual(cells.Count, host.transform.childCount);

                highlight.Hide();
                Assert.AreEqual(0, highlight.HighlightedEdges);
                Assert.AreEqual(-1, highlight.QuestId);
            }
            finally
            {
                Object.DestroyImmediate(host);
                Object.DestroyImmediate(palette);
            }
        }

        [Test]
        public void QuestHighlightBand_HasGreyCore_UnlikeMatchGlow()
        {
            var palette = ScriptableObject.CreateInstance<TilePalette>();
            try
            {
                var fits = new[] { EdgeFit.Match, EdgeFit.Open, EdgeFit.Open, EdgeFit.Open, EdgeFit.Open };
                Mesh glow = OverlayMeshBuilder.BuildEdgeGlowMesh(palette, fits, 0.3f, CellShape.Regular);
                Mesh quest = OverlayMeshBuilder.BuildEdgeGlowMesh(palette, fits, 0.3f, CellShape.Regular, InkSurface.Checker);
                CollectionAssert.AreEqual(glow.vertices, quest.vertices, "Aynı şerit");
                CollectionAssert.AreNotEqual(glow.colors32, quest.colors32, "Çekirdek deseni farklı (yüzey köşe renginde kodlu)");
                Object.DestroyImmediate(glow);
                Object.DestroyImmediate(quest);
            }
            finally
            {
                Object.DestroyImmediate(palette);
            }
        }
    }
}
