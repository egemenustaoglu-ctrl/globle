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
    /// <summary>Şanslı beşgen (Ege, 2026-11-29): "kesiştiği her beşgene uyumlu sayılsın".</summary>
    public sealed class LuckyTileTests
    {
        private static CellCoord PlaceNextToStart(CellMap map, Tile tile)
        {
            foreach (CellCoord cell in map.GetFrontierSorted())
            {
                if (map.TryPlace(cell, tile) == PlacementResult.Ok)
                {
                    return cell;
                }
            }
            Assert.Fail("Konamadı");
            return default;
        }

        [Test]
        public void Lucky_MatchesEveryEdgeType()
        {
            foreach (EdgeType type in new[] { EdgeType.Neutral, EdgeType.Circle, EdgeType.Triangle, EdgeType.Square, EdgeType.Cross, EdgeType.Track, EdgeType.Lucky })
            {
                Assert.IsTrue(EdgeTypes.Fits(EdgeType.Lucky, type), type.ToString());
                Assert.IsTrue(EdgeTypes.Fits(type, EdgeType.Lucky), type.ToString());
            }
            Assert.IsFalse(EdgeTypes.Fits(EdgeType.Circle, EdgeType.Square));
            Assert.IsTrue(EdgeTypes.IsDefined(EdgeType.Lucky));
            Assert.IsFalse(EdgeTypes.IsElement(EdgeType.Lucky), "Renk alanına katılmaz");
            Assert.AreEqual(EdgeTypes.LuckyTile, Tile.FromPackedKey(EdgeTypes.LuckyTile.PackedKey), "Paketlenir");
        }

        [Test]
        public void Lucky_NextToAnyTile_CountsAsMatching_OnBothSides()
        {
            var map = new CellMap(Planet.Get(Planet.DefaultSize));
            CellCoord square = PlaceNextToStart(map, Tile.Uniform(EdgeType.Square)); // başlangıç Nötr: kare uymaz
            Assert.Contains(EdgeFit.Mismatch, map.GetEdgeFits(square, Tile.Uniform(EdgeType.Square)));

            foreach (CellCoord cell in map.GetFrontierSorted())
            {
                if (map.OccupiedNeighborCount(cell) >= 2 && map.CheckPlacement(cell, EdgeTypes.LuckyTile) == PlacementResult.Ok)
                {
                    EdgeFit[] fits = map.GetEdgeFits(cell, EdgeTypes.LuckyTile);
                    foreach (EdgeFit fit in fits)
                    {
                        Assert.IsTrue(fit == EdgeFit.Match || fit == EdgeFit.Open, "Değdiği her kenar uyar");
                    }
                    Assert.AreEqual(PlacementResult.Ok, map.TryPlace(cell, EdgeTypes.LuckyTile));
                    // Komşunun bu karoya bakan kenarı da uyar (kare karo şanslıya uyar).
                    for (int e = 0; e < CellEdges.Count; e++)
                    {
                        var edge = (CellEdge)e;
                        CellCoord neighbor = cell.Neighbor(edge);
                        if (map.TryGetTile(neighbor, out Tile tile))
                        {
                            Assert.AreEqual(EdgeFit.Match, map.GetEdgeFits(neighbor, tile)[(int)CellEdges.Opposite(edge)]);
                        }
                    }
                    return;
                }
            }
            Assert.Fail("İki komşulu hücre bulunamadı");
        }

        [Test]
        public void Deck_PutsOneLuckyTilePerBlock_AtARandomButSensiblePlace()
        {
            // Ege (2026-11-29): "şanslı beşgenin yeri de mantıklı bir randomize'de olsun".
            GameConfig config = GameConfig.Default;
            int every = config.LuckyEvery;
            var firstPlaces = new System.Collections.Generic.HashSet<int>();
            for (int seed = 1; seed <= 60; seed++)
            {
                var deck = new TileDeck(seed, config);
                int previous = -1;
                for (int block = 0; block < 6; block++)
                {
                    int count = 0, place = -1;
                    for (int k = 0; k < every; k++)
                    {
                        int index = block * every + k;
                        bool lucky = TileDeck.IsLuckyIndex(seed, index, every);
                        if (index < config.StartingDeckSize)
                        {
                            Assert.AreEqual(lucky, deck.Peek(index) == EdgeTypes.LuckyTile, "Deste kuralı uyguluyor");
                        }
                        if (lucky)
                        {
                            count++;
                            place = index;
                        }
                    }
                    Assert.AreEqual(1, count, "Her dilimde tam bir şanslı karo");
                    Assert.GreaterOrEqual(place % every, every / 4, "Dilimin başında değil");
                    Assert.Less(place % every, every - every / 4, "Dilimin sonunda değil");
                    if (previous >= 0)
                    {
                        Assert.GreaterOrEqual(place - previous, every / 2, "Art arda gelmez");
                        Assert.LessOrEqual(place - previous, every * 3 / 2, "Çok uzun beklenmez");
                    }
                    else
                    {
                        firstPlaces.Add(place);
                    }
                    previous = place;
                }
            }
            Assert.GreaterOrEqual(firstPlaces.Count, 4, "Yeri oyundan oyuna değişir");
            Assert.IsFalse(TileDeck.IsLuckyIndex(5, 3, 0), "0 kapalı");
        }

        [Test]
        public void Lucky_JoinsTheColorPatchItTouches_AndKeepsItOpen()
        {
            // Ege (2026-11-29): şanslı karo değdiği renk alanına katılsın; görev alanı kapanıp düşmesin.
            var map = new CellMap(Planet.Get(Planet.DefaultSize));
            CellCoord square = PlaceNextToStart(map, Tile.Uniform(EdgeType.Square));
            Assert.IsTrue(map.Groups.TryGetGroup(square, CellEdge.Base, out ElementGroup before));
            Assert.AreEqual(5, before.Size);
            int openBefore = before.OpenEdges;

            CellCoord lucky = default;
            for (int e = 0; e < CellEdges.Count; e++)
            {
                CellCoord candidate = square.Neighbor((CellEdge)e);
                if (!map.IsOccupied(candidate) && map.TryPlace(candidate, EdgeTypes.LuckyTile) == PlacementResult.Ok)
                {
                    lucky = candidate;
                    break;
                }
            }
            Assert.IsTrue(map.IsOccupied(lucky));
            Assert.IsTrue(map.Groups.TryGetGroup(square, CellEdge.Base, out ElementGroup after));
            Assert.AreEqual(EdgeType.Square, after.Type);
            Assert.AreEqual(10, after.Size, "Şanslı karonun beş kenarı da kare alana katıldı");
            Assert.Greater(after.OpenEdges, 0, "Alan açık kaldı: şanslı karonun boşa bakan kenarlarından büyümeye devam eder");
            Assert.IsTrue(map.Groups.TryGetGroup(lucky, CellEdge.Base, out ElementGroup same));
            Assert.AreEqual(after.Id, same.Id);

            // Geri alma (son karo kalkar) alanı eski haline döndürür.
            Assert.IsTrue(map.TryRemove(lucky));
            Assert.IsTrue(map.Groups.TryGetGroup(square, CellEdge.Base, out ElementGroup undone));
            Assert.AreEqual(5, undone.Size);
            Assert.AreEqual(openBefore, undone.OpenEdges);

            // Hiçbir renge değmeyen şanslı karo alana katılmaz.
            var plain = new CellMap(Planet.Get(Planet.DefaultSize));
            CellCoord alone = PlaceNextToStart(plain, EdgeTypes.LuckyTile);
            Assert.IsFalse(plain.Groups.TryGetGroup(alone, CellEdge.Base, out _));
        }

        [Test]
        public void Lucky_ContinuesALine_ItTouches()
        {
            // Ege (2026-11-29): Line görevleri geç oyunda zordu; şanslı karo Line'ın ucuna konunca Line kapanmasın, sürsün.
            var map = new CellMap(Planet.Get(Planet.DefaultSize));
            var track = new Tile(EdgeType.Track, EdgeType.Track, EdgeType.Neutral, EdgeType.Neutral, EdgeType.Neutral);
            CellCoord trackCell = default;
            bool placed = false;
            foreach (CellCoord cell in map.GetFrontierSorted())
            {
                for (int r = 0; r < CellEdges.Count && !placed; r++)
                {
                    if (map.TryPlace(cell, track.RotatedClockwise(r)) == PlacementResult.Ok)
                    {
                        trackCell = cell;
                        placed = true;
                    }
                }
                if (placed)
                {
                    break;
                }
            }
            Assert.IsTrue(placed);
            Assert.IsTrue(map.Tracks.TryGetLine(trackCell, out TrackLine before));
            Assert.AreEqual(1, before.Length);

            map.TryGetTile(trackCell, out Tile onMap);
            CellCoord end = default;
            for (int e = 0; e < CellEdges.Count; e++)
            {
                CellCoord neighbor = trackCell.Neighbor((CellEdge)e);
                if (onMap[(CellEdge)e] == EdgeType.Track && !map.IsOccupied(neighbor))
                {
                    end = neighbor;
                    break;
                }
            }
            Assert.AreEqual(PlacementResult.Ok, map.TryPlace(end, EdgeTypes.LuckyTile));
            Assert.IsTrue(map.Tracks.TryGetLine(trackCell, out TrackLine after));
            Assert.AreEqual(2, after.Length, "Şanslı karo Line'a katıldı");
            Assert.Greater(after.OpenEnds, 0, "Line kapanmadı, şanslı karodan sürer");
        }

        [Test]
        public void LevelDecks_KeepTheDifficultyCurve()
        {
            // Şanslı beşgenle Globle 3 Globle 2'den kolaylaşıyordu; destesi 100 (lab, 2026-11-29).
            Assert.AreEqual(LevelProgress.FirstPlanetDeck, LevelProgress.ConfigFor(GameConfig.Default, 1).StartingDeckSize);
            Assert.AreEqual(GameConfig.Default.StartingDeckSize, LevelProgress.ConfigFor(GameConfig.Default, 2).StartingDeckSize);
            Assert.AreEqual(94, LevelProgress.ConfigFor(GameConfig.Default, 3).StartingDeckSize);
            Assert.AreEqual(12, GameConfig.Default.LuckyEvery);
        }

        [Test]
        public void Lucky_CarriesNoQuest_AndHasAHintAndAStar()
        {
            var session = new PlacementSession(new ListSource(new[] { EdgeTypes.LuckyTile, EdgeTypes.LuckyTile }),
                quests: new QuestRules(1, chancePercent: 100));
            Assert.IsFalse(session.Quests.TryGetHandQuest(out _), "Renk alanı yok: görev gelmez");
            Assert.IsTrue(SymbolShapes.HasSymbol(EdgeType.Lucky), "Ortada yıldız");
            StringAssert.Contains("matches every neighbor", HintCoach.Text(HintCoach.Tip.Lucky));
            Assert.LessOrEqual(HintCoach.Text(HintCoach.Tip.Lucky).Length, 40);

            var coach = new HintCoach();
            Assert.IsTrue(coach.Update(0f, session), "İlk şanslı karoda hemen");
            Assert.AreEqual(HintCoach.Tip.Lucky, coach.Current(0.1f));
        }

        [Test]
        public void LuckySlices_AreColorful_AndSeamsSkipLuckyEdges()
        {
            var surfaces = new System.Collections.Generic.HashSet<InkSurface>();
            for (int i = 0; i < 5; i++)
            {
                surfaces.Add(TileMeshBuilder.SliceAt(EdgeTypes.LuckyTile, i));
            }
            Assert.GreaterOrEqual(surfaces.Count, 4, "Her dilim başka renk");

            var map = new CellMap(Planet.Get(Planet.DefaultSize));
            CellCoord a = PlaceNextToStart(map, EdgeTypes.LuckyTile);
            Assert.AreEqual(0, SeamLayer.MatchMask(map, a), "Şanslı karo renk alanını birleştirmez");
        }
    }
}
