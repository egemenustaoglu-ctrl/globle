using System.Collections.Generic;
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
    /// <summary>M3-4 görev arayüzü: açık kenar ve uç sorguları, görev etiketleri, açık kenar vurgusu.</summary>
    public class QuestUiTests
    {
        private static PlacementSession PlayedSession(int seed, int moves, QuestRules quests = null)
        {
            var session = new PlacementSession(new TileDeck(seed, GameConfig.Default), quests: quests);
            for (int move = 0; move < moves && session.HasHand; move++)
            {
                bool placed = false;
                foreach (HexCoord cell in session.Map.GetFrontierSorted())
                {
                    if (session.TryPlaceHand(cell) == PlacementResult.Ok)
                    {
                        placed = true;
                        break;
                    }
                }
                if (!placed)
                {
                    session.TrySendHandToBottom();
                }
            }
            return session;
        }

        // ---------- Çekirdek sorguları ----------

        [Test]
        public void GroupOpenEdges_MatchCountAndFaceEmptyCells()
        {
            foreach (int seed in new[] { 1, 2, 3 })
            {
                PlacementSession session = PlayedSession(seed, 40);
                HexMap map = session.Map;
                var edges = new List<(HexCoord cell, HexDirection edge)>();
                int checkedGroups = 0;
                var seen = new HashSet<int>();
                foreach (HexCoord cell in map.OccupiedCells)
                {
                    for (int i = 0; i < 6; i++)
                    {
                        int block = map.Groups.BlockAt(cell, (HexDirection)i);
                        if (block < 0 || !seen.Add(map.Groups.GroupOfBlock(block).Id))
                        {
                            continue;
                        }
                        ElementGroup group = map.Groups.GroupOfBlock(block);
                        edges.Clear();
                        map.Groups.GetOpenEdges(block, edges);
                        Assert.AreEqual(group.OpenEdges, edges.Count, $"grup {group.Id}");
                        foreach ((HexCoord c, HexDirection e) in edges)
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
                HexMap map = session.Map;
                var ends = new List<(HexCoord cell, HexDirection edge)>();
                foreach (HexCoord cell in map.OccupiedCells)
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
                    foreach ((HexCoord c, HexDirection e) in ends)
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
            var edges = new List<(HexCoord cell, HexDirection edge)>();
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
                Assert.AreEqual(expected, edges.Count, quest.Kind + " " + quest.Id);
                open++;
            }
            Assert.Greater(open, 0, "Test boş geçmesin: açık görev olmalı");
        }

        // ---------- Etiketler ----------

        [Test]
        public void Layout_StacksTagsOfTheSameCell_AndHitsTheTopOne()
        {
            var sources = new List<(int, HexCoord, Vector2Int, string)>
            {
                (1, new HexCoord(0, 0), new Vector2Int(10, 20), "Büyüt 3/7"),
                (2, new HexCoord(0, 0), new Vector2Int(10, 20), "Bayrak 4"),
                (3, new HexCoord(1, 0), new Vector2Int(150, 20), "Hat 2/5"), // çakışmayacak kadar uzak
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
            var sources = new List<(int, HexCoord, Vector2Int, string)>
            {
                (1, new HexCoord(0, 0), new Vector2Int(0, 0), "Büyüt Üçgen 3/7"),
                (2, new HexCoord(1, 0), new Vector2Int(20, 0), "Büyüt Artı 1/5"), // komşu: üst üste binerdi
                (3, new HexCoord(5, 0), new Vector2Int(-300, 150), "Enerji Kare"),   // panelin altında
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
                string text = QuestTags.Text(session, quest);
                int progress = QuestBook.Progress(session.Map, quest);
                switch (quest.Kind)
                {
                    case QuestKind.Grow: Assert.AreEqual("Büyüt " + HudText.NeedName(quest.Type) + " " + progress + "/" + quest.Target, text); break;
                    case QuestKind.Track: Assert.AreEqual("Hat " + progress + "/" + quest.Target, text); break;
                    case QuestKind.Energy: Assert.AreEqual("Enerji " + HudText.NeedName(quest.Type), text); break;
                    default: Assert.AreEqual("Bayrak " + HudText.NeedName(quest.Type) + " " + progress + " kaldı", text); break;
                }
                Assert.LessOrEqual(PixelFont.Measure(text), PixelFont.Measure("Büyüt Şimşek 99/99"), "Etiket kısa kalmalı");
                seen++;
            }
            Assert.Greater(seen, 0);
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
                        var edges = new List<(HexCoord, HexDirection)>();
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
                var all = new List<(HexCoord cell, HexDirection edge)>();
                QuestBook.GetOpenEdges(session.Map, target, all);
                var cells = new HashSet<HexCoord>();
                foreach ((HexCoord cell, HexDirection _) in all)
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
                var fits = new[] { EdgeFit.Match, EdgeFit.Open, EdgeFit.Open, EdgeFit.Open, EdgeFit.Open, EdgeFit.Open };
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
