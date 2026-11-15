using System;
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
    /// <summary>M1-3 ve M1-4 testleri: kusursuz yerleştirme, ödül karoları, oyun sonu, skor, arayüz.</summary>
    public class GameSessionTests
    {
        private static readonly Tile Blank = Tile.Uniform(EdgeType.Neutral);
        private static readonly HexCoord O = HexCoord.Origin;
        private static readonly HexCoord E = new HexCoord(1, 0);

        /// <summary>Verilen karoları sırayla veren sonlu kaynak; ödül olarak Nötr karo ekler.</summary>
        private sealed class ListSource : ITileSource
        {
            private readonly List<Tile> _tiles;
            private int _next;

            public ListSource(params Tile[] tiles)
            {
                _tiles = new List<Tile>(tiles);
            }

            public int Added { get; private set; }

            public int Remaining => _tiles.Count - _next;

            public bool TryDraw(out Tile tile)
            {
                if (!TryPeek(0, out tile))
                {
                    return false;
                }
                _next++;
                return true;
            }

            public void AddTiles(int count)
            {
                Added += count;
                for (int i = 0; i < count; i++)
                {
                    _tiles.Add(Blank);
                }
            }

            public bool TryPeek(int offset, out Tile tile)
            {
                if (offset < 0 || offset >= Remaining)
                {
                    tile = default;
                    return false;
                }
                tile = _tiles[_next + offset];
                return true;
            }

            public TileSourceState SaveState() => new TileSourceState(_next, _tiles.Count, 1u);

            public void RestoreState(TileSourceState state)
            {
                _tiles.RemoveRange(state.Count, _tiles.Count - state.Count);
                _next = state.Next;
            }
        }

        private static Tile[] Blanks(int count)
        {
            var tiles = new Tile[count];
            for (int i = 0; i < count; i++)
            {
                tiles[i] = Blank;
            }
            return tiles;
        }

        private static void Place(PlacementSession session, params HexCoord[] cells)
        {
            foreach (HexCoord cell in cells)
            {
                Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(cell), cell.ToString());
            }
        }

        private static HexCoord[] RingAround(HexCoord center)
        {
            var ring = new HexCoord[6];
            for (int i = 0; i < 6; i++)
            {
                ring[i] = center.Neighbor((HexDirection)i);
            }
            return ring;
        }

        // ---------- Kusursuz yerleştirme ----------

        [Test]
        public void Perfect_WhenTheLastNeighborArrives_RewardsOnce()
        {
            var source = new ListSource(Blanks(10));
            var session = new PlacementSession(source);
            var reports = new List<MoveReport>();
            session.MoveCompleted += reports.Add;

            HexCoord[] ring = RingAround(O);
            Place(session, ring[0], ring[1], ring[2], ring[3], ring[4]);
            Assert.AreEqual(0, session.PerfectCount, "Beş komşu yetmez.");

            Place(session, ring[5]);
            Assert.AreEqual(1, session.PerfectCount);
            Assert.IsTrue(session.IsRewarded(O), "Kusursuz olan çoğu zaman yeni karo değil, komşusudur.");
            CollectionAssert.AreEqual(new[] { O }, reports[5].PerfectCells);
            Assert.AreEqual(1, reports[5].TilesGained);
            Assert.AreEqual(1, source.Added, "Ödül desteye +1.");

            // Sonraki hamleler aynı karoyu yeniden ödüllendirmez.
            Place(session, new HexCoord(2, 0));
            Assert.AreEqual(1, session.PerfectCount);
            Assert.AreEqual(1, session.TilesGained);
        }

        [Test]
        public void Perfect_OneMove_CanCompleteSeveralTiles()
        {
            var session = new PlacementSession(new ListSource(Blanks(12)));
            // O ve E'nin bütün komşuları, ortak komşu (0,1) hariç.
            Place(session, E, new HexCoord(-1, 1), new HexCoord(-1, 0), new HexCoord(0, -1), new HexCoord(1, -1),
                new HexCoord(2, 0), new HexCoord(1, 1), new HexCoord(2, -1));
            Assert.AreEqual(0, session.PerfectCount);

            MoveReport last = null;
            session.MoveCompleted += report => last = report;
            Place(session, new HexCoord(0, 1));

            Assert.AreEqual(2, last.TilesGained, "Her kusursuz karo ayrı ödül verir.");
            CollectionAssert.AreEquivalent(new[] { O, E }, last.PerfectCells);
        }

        [Test]
        public void Perfect_NeedsEverySideToMatch()
        {
            // Komşulardan biri Daire: o kenar uyumsuz, başlangıç karosu kusursuz olmaz.
            var tiles = Blanks(6);
            tiles[3] = Tile.Uniform(EdgeType.Circle);
            var session = new PlacementSession(new ListSource(tiles));
            Place(session, RingAround(O));
            Assert.AreEqual(0, session.PerfectCount);
            Assert.IsFalse(session.Map.IsPerfect(O));
        }

        [Test]
        public void Perfect_TheNewTileItselfCanBePerfect()
        {
            var session = new PlacementSession(new ListSource(Blanks(20)));
            // (2,0)'ın çevresini doldur, sonra ortasına koy.
            var center = new HexCoord(2, 0);
            Place(session, E, new HexCoord(2, -1), new HexCoord(3, -1), new HexCoord(3, 0), new HexCoord(2, 1), new HexCoord(1, 1));
            int before = session.PerfectCount;
            MoveReport last = null;
            session.MoveCompleted += report => last = report;
            Place(session, center);
            CollectionAssert.AreEqual(new[] { center }, last.PerfectCells);
            Assert.AreEqual(before + 1, session.PerfectCount);
        }

        [Test]
        public void IsPerfect_EmptyOrIncompleteCells_AreNot()
        {
            var map = new HexMap();
            Assert.IsFalse(map.IsPerfect(O), "Komşusu olmayan karo kusursuz değildir.");
            Assert.IsFalse(map.IsPerfect(E), "Boş hücre kusursuz değildir.");
        }

        // ---------- Oyun sonu ----------

        [Test]
        public void GameEnds_WhenDeckAndHandAreEmpty_WithTheScore()
        {
            // Dört ihtiyacın hepsi var: skor 0'dan büyük, olaya geçen skor gerçekten sınanır.
            var four = new Tile(EdgeType.Circle, EdgeType.Triangle, EdgeType.Square, EdgeType.Cross, EdgeType.Neutral, EdgeType.Neutral);
            var session = new PlacementSession(new ListSource(four, four));
            int? ended = null;
            int calls = 0;
            session.GameEnded += score => { ended = score; calls++; };
            MoveReport last = null;
            session.MoveCompleted += report => last = report;

            Place(session, E);
            Assert.IsFalse(session.IsOver);
            Place(session, new HexCoord(-1, 0));

            Assert.IsTrue(session.IsOver);
            Assert.IsFalse(session.HasHand);
            Assert.IsTrue(last.EndedGame);
            Assert.AreEqual(1, calls);
            Assert.AreEqual(2, session.Score);
            Assert.AreEqual(2, ended);
            Assert.AreEqual(PlacementResult.NoHand, session.TryPlaceHand(new HexCoord(0, 1)));
        }

        [Test]
        public void TileWonInTheSameMove_PreventsTheGameEnd()
        {
            // Altıncı (son) karo başlangıç karosunu kusursuz yapar; ödül karosu ele gelir, oyun bitmez.
            var source = new ListSource(Blanks(6));
            var session = new PlacementSession(source);
            Place(session, RingAround(O));
            Assert.IsFalse(session.IsOver, "Aynı hamlede kazanılan karo oyun sonunu önlemeli.");
            Assert.IsTrue(session.HasHand);
            Assert.AreEqual(1, session.TilesLeft);
        }

        [Test]
        public void EndGame_FromTheMenu_EndsOnce_AndFreezesTheGame()
        {
            var four = new Tile(EdgeType.Circle, EdgeType.Triangle, EdgeType.Square, EdgeType.Cross, EdgeType.Neutral, EdgeType.Neutral);
            var session = new PlacementSession(new ListSource(four, four, four));
            int calls = 0;
            int? ended = null;
            session.GameEnded += score => { calls++; ended = score; };
            Place(session, E);

            session.EndGame();
            session.EndGame();

            Assert.IsTrue(session.IsOver);
            Assert.IsFalse(session.HasHand);
            Assert.AreEqual(1, calls, "Oyun sonu bir kez bildirilir.");
            Assert.AreEqual(1, ended, "O andaki skor kaydedilir.");
            Assert.AreEqual(PlacementResult.NoHand, session.TryPlaceHand(new HexCoord(-1, 0)));
            Assert.AreEqual(2, session.Map.Count);
        }

        [Test]
        public void EndingInsideAnEvent_StillAnnouncesOnce_AndStateIsAlreadyOver()
        {
            var session = new PlacementSession(new ListSource(Blank));
            int calls = 0;
            bool overDuringMove = false;
            session.MoveCompleted += report =>
            {
                overDuringMove = session.IsOver;
                session.EndGame(); // abone bitirmeye çalışsa da olay bir kez
            };
            session.GameEnded += _ => calls++;
            Place(session, E);
            Assert.IsTrue(overDuringMove, "Son hamlenin olayında oturum zaten bitmiş görünmeli.");
            Assert.AreEqual(1, calls);
        }

        [Test]
        public void EmptyDeck_StartsAsOver()
        {
            var session = new PlacementSession(new ListSource());
            Assert.IsTrue(session.IsOver);
            Assert.IsFalse(session.HasHand);
        }

        // ---------- Skor ----------

        [Test]
        public void Score_IsTheLowestOfTheFourNeeds()
        {
            var map = new HexMap();
            map.TryPlace(E, new Tile(EdgeType.Circle, EdgeType.Circle, EdgeType.Triangle, EdgeType.Square, EdgeType.Cross, EdgeType.Neutral));
            map.TryPlace(new HexCoord(-1, 0), new Tile(EdgeType.Circle, EdgeType.Triangle, EdgeType.Square, EdgeType.Cross, EdgeType.Bolt, EdgeType.Neutral));
            CollectionAssert.AreEqual(new[] { 3, 2, 2, 2 }, ScoreRules.NeedValues(map));
            Assert.AreEqual(2, ScoreRules.Score(map));
            Assert.AreEqual(0, ScoreRules.Score(new HexMap()), "Yalnızca başlangıç karosu varken skor 0.");
        }

        // ---------- Deste ödülü ----------

        [Test]
        public void Deck_AddTiles_GrowsTheDeck_Deterministically()
        {
            var a = new TileDeck(9, GameConfig.Default);
            var b = new TileDeck(9, GameConfig.Default);
            a.AddTiles(2);
            b.AddTiles(2);
            Assert.AreEqual(42, a.Remaining);
            for (int i = 0; i < 42; i++)
            {
                a.TryDraw(out Tile x);
                b.TryDraw(out Tile y);
                Assert.AreEqual(x, y);
            }
            Assert.Throws<ArgumentOutOfRangeException>(() => a.AddTiles(-1));
        }

        // ---------- Geri alma (M1-6) ----------

        private static string Snapshot(PlacementSession session)
        {
            var cells = new List<string>();
            foreach (HexCoord cell in session.Map.OccupiedCells)
            {
                session.Map.TryGetTile(cell, out Tile tile);
                cells.Add(cell + ":" + tile.PackedKey + (session.IsRewarded(cell) ? "*" : ""));
            }
            cells.Sort(StringComparer.Ordinal);
            var frontier = new List<string>();
            foreach (HexCoord cell in session.Map.GetFrontierSorted())
            {
                frontier.Add(cell.ToString());
            }
            // Destenin tamamı (sona eklenen ödül karoları dahil).
            var next = new List<string>();
            for (int i = 0; i < 500 && session.TryPeekNext(i, out Tile tile); i++)
            {
                next.Add(tile.PackedKey.ToString());
            }
            return string.Join(";", cells) + "|" + string.Join(";", frontier) + "|" + (session.HasHand ? session.Hand.PackedKey : -1)
                + "|" + session.HandRotation + "|" + session.TilesLeft + "|" + session.PlacedCount + "|" + session.PerfectCount
                + "|" + session.TilesGained + "|" + session.Score + "|" + string.Join(",", next);
        }

        [Test]
        public void Undo_RestoresTheSessionExactly_WithTheSameRotation()
        {
            var session = new PlacementSession(new TileDeck(PlacementController.DefaultSeed, GameConfig.Default));
            Assert.IsFalse(session.CanUndo, "Hamle yokken geri alınacak bir şey yok.");
            UndoReport lastReport = null;
            session.MoveUndone += report => lastReport = report;
            for (int move = 0; move < 10; move++)
            {
                session.RotateHandClockwise();
                string before = Snapshot(session);
                HexCoord cell = FirstLegal(session);
                Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(cell));
                string after = Snapshot(session);
                Assert.IsTrue(session.TryUndo());
                Assert.AreEqual(before, Snapshot(session), "geri al(uygula(durum)) = durum");
                Assert.AreEqual(UndoKind.Place, lastReport.Kind);
                Assert.AreEqual(cell, lastReport.Cell);
                Assert.IsFalse(session.CanUndo, "Geri alma tek adımdır.");
                Assert.IsFalse(session.TryUndo());

                Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(cell));
                Assert.AreEqual(after, Snapshot(session), "Yeniden koymak aynı sonucu verir (sıradaki karolar değişmez).");
            }
        }

        private static HexCoord FirstLegal(PlacementSession session)
        {
            foreach (HexCoord cell in session.Map.GetFrontierSorted())
            {
                if (session.CheckHand(cell) == PlacementResult.Ok)
                {
                    return cell;
                }
            }
            Assert.Fail("Konacak yer yok.");
            return default;
        }

        [Test]
        public void Undo_OfAPerfectMove_TakesBackTheReward_AndRedoingGivesItAgain()
        {
            var source = new ListSource(Blanks(10));
            var session = new PlacementSession(source);
            HexCoord[] ring = RingAround(O);
            Place(session, ring[0], ring[1], ring[2], ring[3], ring[4]);
            string before = Snapshot(session);

            Place(session, ring[5]);
            Assert.AreEqual(1, session.PerfectCount);
            Assert.IsTrue(session.TryUndo());
            Assert.AreEqual(before, Snapshot(session));
            Assert.IsFalse(session.IsRewarded(O), "Ödül geri alınır.");

            Place(session, ring[5]);
            Assert.AreEqual(1, session.PerfectCount, "Yeniden konunca ödül bir kez daha verilir; iki kez değil.");
            Assert.AreEqual(1, session.TilesGained);
        }

        [Test]
        public void Undo_OfAPerfectMove_WithTheRealDeck_GivesTheSameRewardTileAgain()
        {
            // Gerçek deste, oyunun varsayılan ayarları. Kusursuz bir hamle aranır: her aday konup geri alınır (geri
            // almanın kendisi de her seferinde değişmezle denetlenir). Kusursuz bulunmayan hamlede en iyi uyan yere konur.
            GameConfig config = GameConfig.Default;
            int perfectMoves = 0;
            for (int seed = 1; seed <= 20 && perfectMoves == 0; seed++)
            {
                var deck = new TileDeck(seed, config);
                var session = new PlacementSession(deck);
                while (session.HasHand && perfectMoves == 0)
                {
                    if (session.TilesLeft <= 1)
                    {
                        break; // son karo oyunu bitirebilir; bitmiş oyun geri alınamaz, aday denemesi yapılmaz
                    }
                    bool placed = false;
                    foreach (HexCoord cell in session.Map.GetFrontierSorted())
                    {
                        for (int turn = 0; turn < 6 && !placed; turn++, session.RotateHandClockwise())
                        {
                            if (session.CheckHand(cell) != PlacementResult.Ok)
                            {
                                continue;
                            }
                            string before = Snapshot(session);
                            int gainedBefore = session.TilesGained;
                            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(cell));
                            if (session.TilesGained == gainedBefore || session.IsOver)
                            {
                                Assert.IsTrue(session.TryUndo());
                                Assert.AreEqual(before, Snapshot(session));
                                continue;
                            }

                            string after = Snapshot(session);
                            Tile reward = deck.Peek(deck.Remaining - 1);
                            Assert.IsTrue(session.TryUndo(out UndoReport report));
                            Assert.AreEqual(before, Snapshot(session), "Kusursuz hamle geri alınınca ödül ve ödül karosu gider.");
                            Assert.AreEqual(session.TilesGained, gainedBefore);
                            Assert.Greater(report.RevokedPerfectCells.Count, 0);
                            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(cell));
                            Assert.AreEqual(after, Snapshot(session), "Yeniden koymak ödülü bir kez daha, aynı karoyla verir.");
                            Assert.AreEqual(reward, deck.Peek(deck.Remaining - 1));
                            perfectMoves++;
                            placed = true;
                        }
                        if (placed)
                        {
                            break;
                        }
                    }
                    if (!placed && session.HasHand)
                    {
                        Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(BestFit(session)));
                    }
                }
            }
            Assert.Greater(perfectMoves, 0, "20 tohumda hiç kusursuz hamle bulunamadı; test hiçbir şey sınamadı.");
        }

        /// <summary>İyi oyuncu: en çok uyumlu kenar, eşitlikte en çok komşu. Eli en iyi dönüşe çevirir, hücreyi verir.</summary>
        private static HexCoord BestFit(PlacementSession session)
        {
            HexCoord best = default;
            int bestTurn = 0;
            int bestScore = -1;
            var fits = new EdgeFit[6];
            for (int turn = 0; turn < 6; turn++, session.RotateHandClockwise())
            {
                foreach (HexCoord cell in session.Map.GetFrontierSorted())
                {
                    if (session.CheckHand(cell) != PlacementResult.Ok)
                    {
                        continue;
                    }
                    session.Map.GetEdgeFits(cell, session.Hand, fits);
                    int score = 0;
                    foreach (EdgeFit fit in fits)
                    {
                        score += fit == EdgeFit.Match ? 10 : fit == EdgeFit.Open ? 0 : 1;
                    }
                    if (score > bestScore)
                    {
                        best = cell;
                        bestTurn = turn;
                        bestScore = score;
                    }
                }
            }
            Assert.GreaterOrEqual(bestScore, 0, "Konacak yer yok.");
            for (int turn = 0; turn < bestTurn; turn++)
            {
                session.RotateHandClockwise();
            }
            return best;
        }

        [Test]
        public void Undo_OfAPerfectLastTile_WhoseRewardKeptTheGameGoing()
        {
            // Son karo kusursuz olursa ödül oyunu sürdürür; o hamle geri alınabilir ve el son karoya döner.
            var source = new ListSource(Blanks(6));
            var session = new PlacementSession(source);
            HexCoord[] ring = RingAround(O);
            Place(session, ring[0], ring[1], ring[2], ring[3], ring[4], ring[5]);
            Assert.IsFalse(session.IsOver, "Ödül karosu oyun sonunu önler.");
            Assert.IsTrue(session.CanUndo);
            Assert.IsTrue(session.TryUndo());
            Assert.AreEqual(1, session.TilesLeft, "El son karoya döner; ödül karosu desteden çıkar.");
            Assert.AreEqual(0, session.PerfectCount);
        }

        [Test]
        public void Deck_RestoreState_RemovesRewardTiles_AndRewindsTheGenerator()
        {
            var deck = new TileDeck(7, GameConfig.Default);
            deck.TryDraw(out Tile _);
            TileSourceState saved = deck.SaveState();
            int remaining = deck.Remaining;
            deck.TryDraw(out Tile _);
            deck.AddTiles(2);
            Tile firstReward = deck.Peek(deck.Remaining - 2);
            deck.RestoreState(saved);
            Assert.AreEqual(remaining, deck.Remaining);
            deck.TryDraw(out Tile _);
            deck.AddTiles(2);
            Assert.AreEqual(firstReward, deck.Peek(deck.Remaining - 2), "Yeniden kazanılan ödül aynı karodur.");
            Assert.Throws<ArgumentException>(() => deck.RestoreState(new TileSourceState(0, 9999, 1u)));
            Assert.Throws<ArgumentException>(() => deck.RestoreState(new TileSourceState(30, 40, 1u)), "İleriki bir durum reddedilir.");
        }

        [Test]
        public void Undo_IsNotPossible_AfterTheGameEnds()
        {
            // Doğal oyun sonu kesindir (Ege'nin kararı).
            var natural = new PlacementSession(new ListSource(Blanks(1)));
            Place(natural, E);
            Assert.IsTrue(natural.IsOver);
            Assert.IsFalse(natural.CanUndo);
            Assert.IsFalse(natural.TryUndo());
            Assert.AreEqual(2, natural.Map.Count);

            // Menüden bitirilen oyun da geri alınamaz.
            var ended = new PlacementSession(new ListSource(Blanks(3)));
            Place(ended, E);
            ended.EndGame();
            Assert.IsFalse(ended.TryUndo());
            Assert.AreEqual(2, ended.Map.Count);
        }

        [Test]
        public void Map_TryRemove_RestoresTheFrontier_AndKeepsTheStartTile()
        {
            var map = new HexMap();
            HexCoord[] original = map.GetFrontierSorted();
            Assert.AreEqual(PlacementResult.Ok, map.TryPlace(E, Blank));
            Assert.AreEqual(PlacementResult.Ok, map.TryPlace(new HexCoord(2, 0), Blank));
            Assert.IsTrue(map.TryRemove(new HexCoord(2, 0)));
            Assert.IsTrue(map.IsFrontier(new HexCoord(2, 0)), "Boşalan hücrenin dolu komşusu var; sınıra döner.");
            Assert.IsTrue(map.TryRemove(E));
            CollectionAssert.AreEqual(original, map.GetFrontierSorted());
            Assert.IsFalse(map.TryRemove(O), "Başlangıç karosu kaldırılamaz.");
            Assert.IsFalse(map.TryRemove(E), "Boş hücre.");
            Assert.AreEqual(1, map.Count);
        }

        [Test]
        public void Peek_ShowsTheTilesThatWillComeNext()
        {
            var session = new PlacementSession(new TileDeck(3, GameConfig.Default));
            Assert.IsTrue(session.TryPeekNext(0, out Tile first));
            Assert.IsTrue(session.TryPeekNext(1, out Tile second));
            Place(session, FirstLegal(session));
            Assert.AreEqual(first, session.Hand);
            Assert.IsTrue(session.TryPeekNext(0, out Tile nowFirst));
            Assert.AreEqual(second, nowFirst);

            var last = new PlacementSession(new ListSource(Blanks(2)));
            Assert.IsTrue(last.TryPeekNext(0, out Tile _));
            Assert.IsFalse(last.TryPeekNext(1, out Tile _), "Destede o kadar karo yok.");
        }

        [Test]
        public void Controller_Undo_RemovesTheTileFromTheView()
        {
            var created = new List<UnityEngine.Object>();
            PlacementController controller = null;
            HudView hud = null;
            try
            {
                var palette = ScriptableObject.CreateInstance<TilePalette>();
                created.Add(palette);
                var host = new GameObject("Geri alma testi");
                created.Add(host);
                var mapView = host.AddComponent<MapView>();
                mapView.Configure(palette, null, 1f);
                controller = host.AddComponent<PlacementController>();
                controller.Begin(new ListSource(Blanks(4)));
                hud = host.AddComponent<HudView>();
                hud.Configure(controller, null, null);
                hud.Bind();
                Assert.IsFalse(controller.Undo());

                controller.HoverAt(mapView.Layout.CellToWorld(E));
                Assert.IsTrue(controller.PlaceAtHover());
                Assert.IsTrue(mapView.TryGetTileObject(E, out GameObject _));
                Assert.IsTrue(controller.Undo());
                Assert.IsFalse(mapView.TryGetTileObject(E, out GameObject _), "Geri alınan karo haritadan kalkmalı.");
                Assert.AreEqual(1, controller.Session.Map.Count);
                Assert.AreEqual(4, controller.Session.TilesLeft);
                StringAssert.Contains("Kalan 4", hud.ShownText, "Sayaç geri almadan sonra yenilenir.");
                Assert.IsTrue(hud.IsPreviewShowing(0) && hud.IsPreviewShowing(1));
                Assert.IsFalse(controller.Undo(), "Tek adım.");

                // Geri alma kim çağırırsa çağırsın görünüm yenilenir (ör. ileride bir düğme oturumu doğrudan çağırır).
                controller.HoverAt(mapView.Layout.CellToWorld(E));
                Assert.IsTrue(controller.PlaceAtHover());
                Assert.IsTrue(controller.Session.TryUndo());
                Assert.IsFalse(mapView.TryGetTileObject(E, out GameObject _));
                hud.Unbind();
            }
            finally
            {
                hud?.ReleaseResources();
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

        // ---------- Yazı tipi ve arayüz ----------

        [Test]
        public void PixelFont_CoversEveryHudLine_AndUsesTurkishUppercase()
        {
            // Arayüzün gerçekten ürettiği satırlar (oyun sürerken, kusursuzda, menüde, oyun sonunda) taranır.
            var session = new PlacementSession(new ListSource(Blanks(3)));
            var all = new List<string>();
            all.AddRange(HudView.Lines(session, false, 2));
            all.AddRange(HudView.Lines(session, true, 0));
            session.EndGame();
            all.AddRange(HudView.Lines(session, false, 0));
            foreach (bool paused in new[] { false, true })
            {
                foreach (PlacementSession s in new[] { new PlacementSession(new ListSource(Blanks(3))), session })
                {
                    foreach (HudButtonSlot button in HudView.Buttons(s, paused))
                    {
                        all.Add(button.Label);
                    }
                }
            }
            foreach (string line in all)
            {
                foreach (char c in line)
                {
                    Assert.IsTrue(c == ' ' || PixelFont.Supports(c), "Çizimi olmayan harf: '" + c + "' (" + line + ")");
                }
            }
            CollectionAssert.Contains(HudView.Lines(new PlacementSession(new ListSource(Blank)), false, 2), "Kusursuz +2",
                "Bildirim gerçek kazancı göstermeli.");
            Assert.AreEqual("BİTTİ", PixelFont.Upper("bitti"), "i → İ");
            Assert.AreEqual("KALAN KARO DURAKLATILDI", PixelFont.Upper("Kalan karo duraklatıldı"), "ı → I");
            Assert.AreEqual(5, PixelFont.Measure("I"));
            Assert.AreEqual(11, PixelFont.Measure("II"));
            Assert.Greater(PixelFont.Pixels("İ").Count, PixelFont.Pixels("I").Count, "İ'nin noktası var.");
        }

        [Test]
        public void PixelFont_GlyphTable_IsWellFormed()
        {
            foreach (char c in PixelFont.SupportedCharacters)
            {
                string[] rows = PixelFont.RowsOf(c);
                Assert.AreEqual(PixelFont.LineHeight, rows.Length, c + " satır sayısı");
                int width = rows[PixelFont.Above].Length;
                Assert.LessOrEqual(width, PixelFont.GlyphWidth, c + " fazla geniş");
                for (int i = 0; i < PixelFont.GlyphHeight; i++)
                {
                    Assert.AreEqual(width, rows[PixelFont.Above + i].Length, c + " gövde satırları eşit uzunlukta değil");
                }
                foreach (string row in rows)
                {
                    Assert.LessOrEqual(row.Length, PixelFont.GlyphWidth, c + " fazla geniş");
                    StringAssert.IsMatch("^[#.]*$", row, c + " geçersiz karakter");
                }
            }
        }

        [Test]
        public void PixelUi_MessagePanel_IsPixelAligned_AndCentered()
        {
            var buffer = new MeshBuffer();
            RectInt rect = PixelUi.AddMessagePanel(buffer, new[] { "Oyun bitti", "Skor 12" }, 3, 1);
            Assert.Greater(buffer.TriangleCount, 0);
            Assert.LessOrEqual(Mathf.Abs(rect.center.x), 1f);
            foreach (Vector3 vertex in buffer.Vertices)
            {
                Assert.AreEqual(Mathf.Round(vertex.x), vertex.x, 1e-5f, "Köşeler tam piksele oturmalı.");
                Assert.AreEqual(Mathf.Round(vertex.y), vertex.y, 1e-5f);
                Assert.IsTrue(rect.Contains(new Vector2Int((int)vertex.x, (int)vertex.y)) || vertex.x == rect.xMax || vertex.y == rect.yMax);
            }
            foreach (Vector3 normal in buffer.Normals)
            {
                Assert.Less(Vector3.Distance(Vector3.back, normal), 1e-4f, "Yüzler arayüz kamerasına (−Z) bakmalı.");
            }
        }

        [Test]
        public void Hud_Buttons_ReplaceTheKeyHints_AndDoTheSameJobs()
        {
            var created = new List<UnityEngine.Object>();
            HudView hud = null;
            PlacementController controller = null;
            try
            {
                var palette = ScriptableObject.CreateInstance<TilePalette>();
                created.Add(palette);
                var host = new GameObject("Düğme testi");
                created.Add(host);
                var mapView = host.AddComponent<MapView>();
                mapView.Configure(palette, null, 1f);
                controller = host.AddComponent<PlacementController>();
                controller.Begin(new ListSource(Blanks(5)));
                hud = host.AddComponent<HudView>();
                hud.Configure(controller, null, null);
                hud.Bind();
                Assert.IsNotNull(controller.PointerBlocked, "Arayüz, tıklamanın haritaya geçmesini engeller.");

                // Oyun sürerken: sol altta Menü ve Geri al; geri alınacak hamle yokken Geri al kapalı.
                Assert.IsTrue(hud.TryGetButton(HudButton.Menu, out HudButtonSlot menu) && menu.Enabled);
                Assert.IsTrue(hud.TryGetButton(HudButton.Undo, out HudButtonSlot undo));
                Assert.IsFalse(undo.Enabled, "Geri alınacak hamle yok.");
                Assert.IsFalse(hud.Press(HudButton.Undo));
                Assert.Less(menu.Rect.xMax, undo.Rect.xMin, "Yan yana, soldan sağa.");
                Assert.AreEqual(HudButton.Menu, hud.ButtonAt(menu.Rect.position + Vector2Int.one));
                Assert.AreEqual(HudButton.None, hud.ButtonAt(Vector2Int.zero), "Ekranın ortası haritadır.");
                Assert.Less(menu.Rect.yMin, -PixelDisplay.DefaultHeight / 2 + 10, "Sol alt köşede.");

                controller.HoverAt(mapView.Layout.CellToWorld(E));
                Assert.IsTrue(controller.PlaceAtHover());
                Assert.IsTrue(hud.TryGetButton(HudButton.Undo, out undo) && undo.Enabled, "Hamleden sonra açılır.");
                Assert.IsTrue(hud.Press(HudButton.Undo));
                Assert.AreEqual(1, controller.Session.Map.Count, "Geri al düğmesi Z ile aynı işi yapar.");
                Assert.IsTrue(hud.TryGetButton(HudButton.Undo, out undo) && !undo.Enabled, "Tek adım.");

                // Menü: Devam et, Oyunu bitir, Yeni oyun alt alta.
                Assert.IsTrue(hud.Press(HudButton.Menu));
                Assert.IsTrue(hud.IsPaused);
                Assert.IsFalse(hud.TryGetButton(HudButton.Menu, out _), "Menüde köşe düğmeleri yok.");
                Assert.IsTrue(hud.TryGetButton(HudButton.Resume, out HudButtonSlot resume));
                Assert.IsTrue(hud.TryGetButton(HudButton.EndGame, out HudButtonSlot endGame));
                Assert.IsTrue(hud.TryGetButton(HudButton.NewGame, out HudButtonSlot newGame));
                Assert.Greater(resume.Rect.yMin, endGame.Rect.yMax - 1, "Devam et en üstte.");
                Assert.Greater(endGame.Rect.yMin, newGame.Rect.yMax - 1);
                Assert.AreEqual(resume.Rect.width, newGame.Rect.width, "Menü düğmeleri aynı genişlikte.");
                Assert.IsTrue(hud.Press(HudButton.Resume));
                Assert.IsFalse(hud.IsPaused);
                Assert.IsTrue(controller.InputEnabled);

                Assert.IsTrue(hud.Press(HudButton.Menu));
                Assert.IsTrue(hud.Press(HudButton.EndGame));
                Assert.IsTrue(controller.Session.IsOver);
                Assert.IsTrue(hud.TryGetButton(HudButton.NewGame, out _), "Oyun sonunda Yeni oyun.");
                Assert.IsFalse(hud.TryGetButton(HudButton.Undo, out _), "Oyun sonu kesin.");
                PlacementSession ended = controller.Session;
                // Yeni oyun gerçek desteyle başlar (Begin(), R ile aynı).
                Assert.IsTrue(hud.Press(HudButton.NewGame));
                Assert.AreNotSame(ended, controller.Session);
                Assert.IsFalse(controller.Session.IsOver);
                Assert.IsTrue(hud.TryGetButton(HudButton.Menu, out _));
                hud.Unbind();
                Assert.IsNull(controller.PointerBlocked, "Ayrılınca engel kalkar.");
            }
            finally
            {
                hud?.ReleaseResources();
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

        [Test]
        public void Buttons_AreDrawnInTwoColours_OnWholePixels()
        {
            foreach (ButtonState state in new[] { ButtonState.Normal, ButtonState.Hover, ButtonState.Disabled })
            {
                var buffer = new MeshBuffer();
                var rect = new RectInt(-20, -7, PixelUi.ButtonWidth("Geri al", 1), PixelUi.ButtonHeight(1));
                PixelUi.AddButton(buffer, rect, "Geri al", 1, state);
                Assert.Greater(buffer.TriangleCount, 0);
                foreach (Vector3 vertex in buffer.Vertices)
                {
                    Assert.AreEqual(Mathf.Round(vertex.x), vertex.x, 1e-5f, state + ": köşeler tam piksele oturmalı.");
                    Assert.AreEqual(Mathf.Round(vertex.y), vertex.y, 1e-5f);
                    Assert.IsTrue(vertex.x >= rect.xMin && vertex.x <= rect.xMax && vertex.y >= rect.yMin && vertex.y <= rect.yMax,
                        state + ": düğmenin dışına taşmamalı.");
                }
            }
        }

        [Test]
        public void UiCamera_KeepsSquarePixels_WhateverTheWindowShape()
        {
            var cameraObject = new GameObject("Arayüz kamerası");
            try
            {
                var camera = cameraObject.AddComponent<Camera>();
                camera.orthographic = true;
                camera.aspect = 2.17f; // geniş bir Game penceresi
                HudView.ApplyPixelProjection(camera, 640, 360);
                Matrix4x4 projection = camera.projectionMatrix;
                // 1 birim, hedefte yatayda da dikeyde de 1 piksel: x ölçeği 2/640, y ölçeği 2/360.
                Assert.AreEqual(2f / 640f, projection.m00, 1e-6f, "Yatayda 1 birim = 1 piksel.");
                Assert.AreEqual(2f / 360f, projection.m11, 1e-6f, "Dikeyde 1 birim = 1 piksel.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(cameraObject);
            }
        }

        [Test]
        public void PreviewRotation_ShowsTheTileAtTheFieldCameraAngle()
        {
            var cameraObject = new GameObject("Oyun kamerası");
            try
            {
                cameraObject.transform.rotation = Quaternion.Euler(55f, 0f, 0f);
                Quaternion rotation = HudView.PreviewRotation(cameraObject.AddComponent<Camera>());
                // Arayüz kamerası +Z'ye bakar: ekranda x sağ, y yukarı.
                Vector3 north = rotation * Vector3.forward;
                Vector3 up = rotation * Vector3.up;
                Assert.AreEqual(Mathf.Sin(55f * Mathf.Deg2Rad), north.y, 1e-4f, "Kuzey–güney, sahadaki gibi sin(55°) kısalmalı.");
                Assert.AreEqual(0f, north.x, 1e-4f);
                Assert.AreEqual(Mathf.Cos(55f * Mathf.Deg2Rad), up.y, 1e-4f, "Karonun kalınlığı (güney yan yüzü) görünmeli.");
                Assert.Greater(north.z, 0f, "Kuzey kenar kameradan uzakta olmalı.");
                Assert.AreEqual(1f, (rotation * Vector3.right).x, 1e-4f, "Doğu–batı kısalmaz.");

                Vector3 topDown = HudView.PreviewRotation(null) * Vector3.forward;
                Assert.AreEqual(1f, topDown.y, 1e-4f, "Kamera yoksa tam tepeden bakılır.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(cameraObject);
            }
        }

        [Test]
        public void Hud_PauseBlocksInput_EndsGame_AndShowsTheScore()
        {
            var created = new List<UnityEngine.Object>();
            HudView hud = null;
            PlacementController controller = null;
            try
            {
                var palette = ScriptableObject.CreateInstance<TilePalette>();
                created.Add(palette);
                var host = new GameObject("Arayüz testi");
                created.Add(host);
                host.AddComponent<MapView>().Configure(palette, null, 1f);
                controller = host.AddComponent<PlacementController>();
                controller.Begin(new ListSource(Blanks(5)));
                hud = host.AddComponent<HudView>();
                hud.Configure(controller, null, null);
                hud.Bind();

                StringAssert.StartsWith("Kalan 5", hud.ShownText, "Oyun sürerken kalan karo.");
                StringAssert.DoesNotContain("Esc", hud.ShownText, "Tuş yazılmaz; düğmeler var.");
                Assert.IsTrue(hud.IsPreviewShowing(0) && hud.IsPreviewShowing(1), "Sıradaki iki karo görünmeli.");
                hud.TogglePause();
                Assert.IsTrue(hud.IsPaused);
                Assert.IsFalse(hud.IsPreviewShowing(0), "Menü açıkken önizleme gizlenir.");
                Assert.IsFalse(controller.InputEnabled, "Menü açıkken tıklama karo koymamalı.");
                StringAssert.Contains("DURAKLATILDI", PixelFont.Upper(hud.ShownText));

                hud.EndGameFromMenu();
                Assert.IsTrue(controller.Session.IsOver);
                Assert.IsFalse(hud.IsPaused);
                StringAssert.Contains("Skor " + controller.Session.Score, hud.ShownText);

                controller.Begin(new ListSource(Blanks(3)));
                Assert.IsTrue(controller.InputEnabled, "Yeni oyunda girdi açılır.");
                StringAssert.StartsWith("Kalan 3", hud.ShownText, "Arayüz yeni oturuma kendiliğinden bağlanmalı.");
                hud.Unbind();
            }
            finally
            {
                hud?.ReleaseResources();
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
    }
}
