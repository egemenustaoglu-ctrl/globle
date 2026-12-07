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

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>M1-3 ve M1-4 testleri: kusursuz yerleştirme, ödül karoları, oyun sonu, skor, arayüz.</summary>
    public class GameSessionTests
    {
        private static readonly Tile Blank = Tile.Uniform(EdgeType.Neutral);
        private static readonly CellCoord O = CellCoord.Origin;
        private static readonly CellCoord E = CellCoord.Origin.Neighbor(CellEdge.LowerRight);  // At(4)
        private static readonly CellCoord E2 = E.Neighbor(CellEdge.LowerLeft);                 // At(4, 1): E'nin komşusu
        private static readonly CellCoord Away = CellCoord.Origin.Neighbor(CellEdge.UpperLeft); // At(2): E'ye komşu değil

        private static Tile[] Blanks(int count)
        {
            var tiles = new Tile[count];
            for (int i = 0; i < count; i++)
            {
                tiles[i] = Blank;
            }
            return tiles;
        }

        private static void Place(PlacementSession session, params CellCoord[] cells)
        {
            foreach (CellCoord cell in cells)
            {
                Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(cell), cell.ToString());
            }
        }

        private static CellCoord[] RingAround(CellCoord center)
        {
            var ring = new CellCoord[5];
            for (int i = 0; i < 5; i++)
            {
                ring[i] = center.Neighbor((CellEdge)i);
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

            CellCoord[] ring = RingAround(O);
            Place(session, ring[0], ring[1], ring[2], ring[3]);
            Assert.AreEqual(0, session.PerfectCount, "Dört komşu yetmez.");

            Place(session, ring[4]);
            Assert.AreEqual(1, session.PerfectCount);
            Assert.IsTrue(session.IsRewarded(O), "Kusursuz olan çoğu zaman yeni karo değil, komşusudur.");
            CollectionAssert.AreEqual(new[] { O }, reports[4].PerfectCells);
            Assert.AreEqual(1, reports[4].TilesGained);
            Assert.AreEqual(1, source.Added, "Ödül desteye +1.");

            // Sonraki hamleler aynı karoyu yeniden ödüllendirmez.
            Place(session, E2);
            Assert.AreEqual(1, session.PerfectCount);
            Assert.AreEqual(1, session.TilesGained);
        }

        [Test]
        public void Perfect_OneMove_CanCompleteSeveralTiles()
        {
            var session = new PlacementSession(new ListSource(Blanks(12)));
            // O ve E'nin bütün komşuları, ortak komşu At(0) hariç.
            CellCoord common = O.Neighbor(CellEdge.Base);
            Assert.AreEqual(common, E.Neighbor(CellEdge.UpperLeft));
            Place(session, E, O.Neighbor(CellEdge.LowerLeft), O.Neighbor(CellEdge.UpperLeft), O.Neighbor(CellEdge.UpperRight),
                E.Neighbor(CellEdge.Base), E.Neighbor(CellEdge.LowerLeft), E.Neighbor(CellEdge.LowerRight));
            Assert.AreEqual(0, session.PerfectCount);

            MoveReport last = null;
            session.MoveCompleted += report => last = report;
            Place(session, common);

            Assert.AreEqual(2, last.TilesGained, "Her kusursuz karo ayrı ödül verir.");
            CollectionAssert.AreEquivalent(new[] { O, E }, last.PerfectCells);
        }

        [Test]
        public void Perfect_NeedsEverySideToMatch()
        {
            // Komşulardan biri Daire: o kenar uyumsuz, başlangıç karosu kusursuz olmaz.
            var tiles = Blanks(5);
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
            // E2'nin çevresini (başka hiçbir karo kusursuz olmadan) doldur, sonra ortasına koy.
            var center = E2;
            CellCoord q = E.Neighbor(CellEdge.Base), q3 = q.Neighbor(CellEdge.UpperRight), q33 = q3.Neighbor(CellEdge.UpperRight);
            CellCoord q332 = q33.Neighbor(CellEdge.UpperLeft), r2 = E2.Neighbor(CellEdge.LowerLeft);
            Place(session, E, q, q3, q33, q332, r2);
            CollectionAssert.AreEquivalent(new[] { E, q, q33, q332, r2 }, center.Neighbors(), "Ortanın beş komşusu dolu.");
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
            var map = new CellMap();
            Assert.IsFalse(map.IsPerfect(O), "Komşusu olmayan karo kusursuz değildir.");
            Assert.IsFalse(map.IsPerfect(E), "Boş hücre kusursuz değildir.");
        }

        // ---------- Oyun sonu ----------

        [Test]
        public void GameEnds_WhenDeckAndHandAreEmpty_WithTheScore()
        {
            // Dört ihtiyacın hepsi var: skor 0'dan büyük, olaya geçen skor gerçekten sınanır.
            var four = new Tile(EdgeType.Circle, EdgeType.Triangle, EdgeType.Square, EdgeType.Cross, EdgeType.Neutral);
            var session = new PlacementSession(new ListSource(four, four));
            int? ended = null;
            int calls = 0;
            session.GameEnded += score => { ended = score; calls++; };
            MoveReport last = null;
            session.MoveCompleted += report => last = report;

            Place(session, E);
            Assert.IsFalse(session.IsOver);
            Place(session, Away);

            Assert.IsTrue(session.IsOver);
            Assert.IsFalse(session.HasHand);
            Assert.IsTrue(last.EndedGame);
            Assert.AreEqual(1, calls);
            Assert.GreaterOrEqual(session.Score, 2 * ScoreRules.TilePoints, "Her karo taban puan verir");
            Assert.AreEqual(session.Score, ended);
            Assert.AreEqual(PlacementResult.NoHand, session.TryPlaceHand(O.Neighbor(CellEdge.Base)));
        }

        [Test]
        public void TileWonInTheSameMove_PreventsTheGameEnd()
        {
            // Beşinci (son) karo başlangıç karosunu kusursuz yapar; ödül karosu ele gelir, oyun bitmez.
            var source = new ListSource(Blanks(5));
            var session = new PlacementSession(source);
            Place(session, RingAround(O));
            Assert.IsFalse(session.IsOver, "Aynı hamlede kazanılan karo oyun sonunu önlemeli.");
            Assert.IsTrue(session.HasHand);
            Assert.AreEqual(1, session.TilesLeft);
        }

        [Test]
        public void EndGame_FromTheMenu_EndsOnce_AndFreezesTheGame()
        {
            var four = new Tile(EdgeType.Circle, EdgeType.Triangle, EdgeType.Square, EdgeType.Cross, EdgeType.Neutral);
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
            Assert.AreEqual(session.Score, ended, "O andaki skor kaydedilir.");
            Assert.Greater(session.Score, 0);
            Assert.AreEqual(PlacementResult.NoHand, session.TryPlaceHand(Away));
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
            var map = new CellMap();
            map.TryPlace(E, new Tile(EdgeType.Circle, EdgeType.Circle, EdgeType.Triangle, EdgeType.Square, EdgeType.Cross));
            map.TryPlace(Away, new Tile(EdgeType.Circle, EdgeType.Triangle, EdgeType.Square, EdgeType.Cross, EdgeType.Bolt));
            CollectionAssert.AreEqual(new[] { 3, 2, 2, 2 }, ScoreRules.NeedValues(map, GameConfig.DefaultEnergyPercent));
            Assert.AreEqual(2, ScoreRules.MinNeed(map, GameConfig.DefaultEnergyPercent));
            Assert.AreEqual(0, ScoreRules.MinNeed(new CellMap(), GameConfig.DefaultEnergyPercent), "Yalnızca başlangıç karosu varken skor 0.");
        }

        // ---------- Deste ödülü ----------

        [Test]
        public void Deck_AddTiles_GrowsTheDeck_Deterministically()
        {
            var a = new TileDeck(9, GameConfig.Default);
            var b = new TileDeck(9, GameConfig.Default);
            a.AddTiles(2);
            b.AddTiles(2);
            Assert.AreEqual(GameConfig.Default.StartingDeckSize + 2, a.Remaining);
            for (int i = 0; i < GameConfig.Default.StartingDeckSize + 2; i++)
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
            foreach (CellCoord cell in session.Map.OccupiedCells)
            {
                session.Map.TryGetTile(cell, out Tile tile);
                cells.Add(cell + ":" + tile.PackedKey + (session.IsRewarded(cell) ? "*" : ""));
            }
            cells.Sort(StringComparer.Ordinal);
            var frontier = new List<string>();
            foreach (CellCoord cell in session.Map.GetFrontierSorted())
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
                + "|" + session.TilesGained + "|" + session.Score + "|" + session.FreeSendsLeft + "|" + string.Join(",", next);
        }

        // ---------- Alta gönderme (M1-7) ----------

        private static List<Tile> DeckList(PlacementSession session)
        {
            var tiles = new List<Tile>();
            for (int i = 0; session.TryPeekNext(i, out Tile tile); i++)
            {
                tiles.Add(tile);
            }
            return tiles;
        }

        [Test]
        public void SendToBottom_Free_PutsTheHandAtTheBottom_AndKeepsTheCount()
        {
            var session = new PlacementSession(new TileDeck(PlacementController.DefaultSeed, GameConfig.Default));
            Assert.AreEqual(5, session.FreeSendsLeft, "GDD: oyun başına 5 hak.");
            Assert.AreEqual(0, session.SendCost);
            Tile hand = session.Hand;
            List<Tile> deck = DeckList(session);
            int left = session.TilesLeft;
            SendReport sent = null;
            session.HandSentToBottom += report => sent = report;

            Assert.IsTrue(session.TrySendHandToBottom());
            Assert.AreEqual(deck[0], session.Hand, "Sıradaki karo ele gelir.");
            Assert.AreEqual(left, session.TilesLeft, "Deste sayısı değişmez.");
            Assert.AreEqual(4, session.FreeSendsLeft);
            var expected = new List<Tile>(deck.GetRange(1, deck.Count - 1)) { hand };
            CollectionAssert.AreEqual(expected, DeckList(session), "Karo en alta, aynı kenarlarla.");
            Assert.IsNotNull(sent);
            Assert.IsFalse(sent.Paid);
            Assert.AreEqual(hand, sent.Sent);
            Assert.AreEqual(0, session.PlacedCount, "Alta gönderme yerleştirme değildir.");
        }

        [Test]
        public void SendToBottom_SendsTheTileAsDrawn_EvenIfTheHandWasRotated()
        {
            var session = new PlacementSession(new TileDeck(PlacementController.DefaultSeed, GameConfig.Default));
            Tile drawn = session.Hand;
            session.RotateHandClockwise();
            session.RotateHandClockwise();
            Assert.IsTrue(session.TrySendHandToBottom());
            Assert.AreEqual(0, session.HandRotation, "Yeni karo dönüşsüz gelir.");
            List<Tile> deck = DeckList(session);
            Assert.AreEqual(drawn, deck[deck.Count - 1], "Gönderilen karo destedeki haliyle (aynı kenarlar) geri gelir.");
        }

        [Test]
        public void SendToBottom_Paid_RemovesTheBottomTile_ButNeverASentOne()
        {
            var session = new PlacementSession(new TileDeck(PlacementController.DefaultSeed, GameConfig.Default), 0);
            Assert.AreEqual(1, session.SendCost, "Hak yoksa bedel 1 karo.");
            Tile hand = session.Hand;
            List<Tile> deck = DeckList(session);
            int left = session.TilesLeft;

            Assert.IsTrue(session.TrySendHandToBottom());
            Assert.AreEqual(left - 1, session.TilesLeft, "Deste sayısı 1 azalır.");
            Assert.AreEqual(deck[0], session.Hand);
            var expected = new List<Tile>(deck.GetRange(1, deck.Count - 2)) { hand };
            CollectionAssert.AreEqual(expected, DeckList(session),
                "Gönderilen karodan önceki son karo (eski en alttaki) çıkar; gönderilen karo kalır.");
            Assert.AreEqual(0, session.FreeSendsLeft);

            // İkinci ücretli gönderim (Ege'nin kararı): bedel en alttaki karo değil, çünkü o az önce saklanan karo;
            // onun önündeki, alta gönderilmemiş son karo çıkar. Saklanan karo kaybolmaz.
            Tile secondHand = session.Hand;
            List<Tile> deck2 = DeckList(session);
            SendReport report = null;
            session.HandSentToBottom += r => report = r;
            Assert.IsTrue(session.TrySendHandToBottom());
            var expected2 = new List<Tile>(deck2.GetRange(1, deck2.Count - 3)) { hand, secondHand };
            CollectionAssert.AreEqual(expected2, DeckList(session));
            Assert.IsTrue(report.Paid);
            Assert.AreEqual(deck2[deck2.Count - 2], report.Removed, "Rapor çıkan karoyu söyler.");
        }

        [Test]
        public void SendToBottom_ThenUndo_RestoresTheSessionExactly_FreeAndPaid()
        {
            foreach (int freeSends in new[] { 2, 0 })
            {
                var session = new PlacementSession(new TileDeck(PlacementController.DefaultSeed, GameConfig.Default), freeSends);
                UndoReport undone = null;
                session.MoveUndone += report => undone = report;
                // Önce bir yerleştirme: ödül ve harita da durumun parçası olsun.
                Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(FirstLegal(session)));
                for (int round = 0; round < 4; round++)
                {
                    session.RotateHandClockwise();
                    string before = Snapshot(session);
                    Assert.IsTrue(session.TrySendHandToBottom(), "freeSends " + freeSends + ", tur " + round);
                    string after = Snapshot(session);
                    Assert.AreNotEqual(before, after);
                    Assert.IsTrue(session.CanUndo);
                    Assert.IsTrue(session.TryUndo());
                    Assert.AreEqual(UndoKind.SendToBottom, undone.Kind);
                    Assert.AreEqual(before, Snapshot(session),
                        "geri al(alta gönder(durum)) = durum: el, dönüş, deste (çıkan karo dahil), hak");
                    // Geri alma üç adıma kadar (QoL, 2026-12-07): öncesindeki hamleler de geri alınabilir.
                    Assert.IsTrue(session.TrySendHandToBottom());
                    Assert.AreEqual(after, Snapshot(session), "Yeniden göndermek aynı sonucu verir.");
                }
            }
        }

        [Test]
        public void SendToBottom_TheSentTileComesBack_AfterTheTilesAheadOfIt()
        {
            Tile circle = Tile.Uniform(EdgeType.Circle);
            var session = new PlacementSession(new ListSource(circle, Blank, Blank, Blank));
            Assert.IsTrue(session.TrySendHandToBottom());
            Assert.AreEqual(Blank, session.Hand);
            Place(session, E);
            Assert.AreEqual(Blank, session.Hand);
            Place(session, E2);
            Assert.AreEqual(Blank, session.Hand);
            Place(session, Away);
            Assert.AreEqual(circle, session.Hand, "Önündeki karolar oynanınca aynı karo geri gelir.");
        }

        [Test]
        public void SendToBottom_NeedsEnoughTiles_AndIsOffWhenTheGameIsOver()
        {
            // Ücretsiz: destede eldekinden başka en az 1 karo.
            Assert.IsTrue(new PlacementSession(new ListSource(Blanks(2))).CanSendToBottom);
            var single = new PlacementSession(new ListSource(Blanks(1)));
            Assert.IsFalse(single.CanSendToBottom, "Eldeki son karo gönderilemez.");
            Assert.IsFalse(single.TrySendHandToBottom());
            // Ücretli: en az 2 karo.
            Assert.IsFalse(new PlacementSession(new ListSource(Blanks(2)), 0).CanSendToBottom);
            Assert.IsTrue(new PlacementSession(new ListSource(Blanks(3)), 0).CanSendToBottom);
            // Sınırsız kaynakta alta gönderme yoktur.
            Assert.IsFalse(new PlacementSession(new RandomTileSource(1)).CanSendToBottom);

            var ended = new PlacementSession(new ListSource(Blanks(5)));
            ended.EndGame();
            Assert.IsFalse(ended.CanSendToBottom);
            Assert.IsFalse(ended.TrySendHandToBottom());

        }

        [Test]
        public void SendToBottom_AfterTheFreeUsesRunOut_KeepsWorkingForATile()
        {
            var session = new PlacementSession(new TileDeck(7, GameConfig.Default), 1);
            Assert.IsTrue(session.TrySendHandToBottom());
            Assert.AreEqual(0, session.FreeSendsLeft);
            Assert.AreEqual(1, session.SendCost);
            int left = session.TilesLeft;
            Assert.IsTrue(session.TrySendHandToBottom(), "Haklar bitince düğme çalışmaya devam eder.");
            Assert.AreEqual(left - 1, session.TilesLeft);
        }

        [Test]
        public void SendToBottom_OnlySentTilesLeft_DisablesThePaidSend()
        {
            // 3 karoluk deste: el + 2. İki ücretsiz gönderimden sonra destedeki iki karo da saklanmış karodur; bedel
            // olabilecek karo kalmadığı için ücretli gönderim kapanır (Ege'nin kararı).
            var session = new PlacementSession(new TileDeck(5, SmallConfig(3)), 2);
            Assert.IsTrue(session.TrySendHandToBottom());
            Assert.IsTrue(session.TrySendHandToBottom());
            Assert.AreEqual(1, session.SendCost);
            Assert.IsFalse(session.CanSendToBottom, "Saklanan karolar bedel olamaz.");
            Assert.IsFalse(session.TrySendHandToBottom());
        }

        // Hat üretmeyen küçük deste: her karo her sınır hücresine konabilir.
        private static GameConfig SmallConfig(int size)
        {
            return new GameConfig(size, new[] { 10, 50, 27, 10, 3 }, new[] { 0, 21, 21, 21, 21, 10, 0 }, 10, 1, 3);
        }

        [Test]
        public void SendToBottom_Paid_TheSentTileComesBack_PastTheRemovedTile()
        {
            var session = new PlacementSession(new TileDeck(3, SmallConfig(6)), 0);
            Tile hand = session.Hand;
            Assert.IsTrue(session.TrySendHandToBottom());
            Assert.AreEqual(5, session.TilesLeft, "6 karo, bedel 1.");
            for (int i = 0; i < 4; i++)
            {
                Assert.AreNotEqual(PlacementResult.NoHand, session.CheckHand(FirstLegal(session)));
                Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(FirstLegal(session)));
            }
            Assert.AreEqual(hand, session.Hand, "Çekiliş çıkan karoyu atlar; gönderilen karo geri gelir.");
        }

        [Test]
        public void Deck_DrawingPastAPaidSend_SkipsTheRemovedTile()
        {
            var deck = new TileDeck(11, GameConfig.Default);
            Assert.IsTrue(deck.TryDraw(out Tile _));
            Assert.IsTrue(deck.TrySendDrawnToBottom(true, out Tile _, out int _));
            var peeked = new List<Tile>();
            for (int i = 0; deck.TryPeek(i, out Tile tile); i++)
            {
                peeked.Add(tile);
            }
            var drawn = new List<Tile>();
            while (deck.TryDraw(out Tile tile))
            {
                drawn.Add(tile);
            }
            CollectionAssert.AreEqual(peeked, drawn, "Çekiliş, bakışla aynı sırada; çıkan karo hiç gelmez.");
            Assert.AreEqual(0, deck.Remaining);
            Assert.IsFalse(deck.TryDraw(out Tile _));
        }

        [Test]
        public void Deck_SendWhileTheNextSlotIsAMarker_AndUndo()
        {
            var deck = new TileDeck(3, SmallConfig(6));
            var original = new List<Tile>();
            for (int i = 0; deck.TryPeek(i, out Tile tile); i++)
            {
                original.Add(tile);
            }
            Assert.IsTrue(deck.TryDraw(out Tile first));
            Assert.IsTrue(deck.TrySendDrawnToBottom(true, out Tile removed, out int _)); // 6. karo (yer 5) çıkar, 1. karo sona
            Assert.AreEqual(original[5], removed);
            for (int i = 1; i <= 4; i++)
            {
                Assert.IsTrue(deck.TryDraw(out Tile tile));
                Assert.AreEqual(original[i], tile);
            }
            // Şimdi sıradaki yer işaretli karo; eldeki 5. karo (yer 4) gönderilir.
            TileSourceState saved = deck.SaveState();
            Assert.IsTrue(deck.TrySendDrawnToBottom(false, out Tile _, out int _));
            Assert.IsTrue(deck.TryPeek(0, out Tile next));
            Assert.AreEqual(first, next, "Çıkan karo atlanır, önce saklanan karo gelir.");
            Assert.IsTrue(deck.TryPeek(1, out Tile last));
            Assert.AreEqual(original[4], last, "Eldeki karo en altta.");
            deck.RestoreState(saved);
            Assert.AreEqual(1, deck.Remaining);
            Assert.IsTrue(deck.TryPeek(0, out next));
            Assert.AreEqual(first, next);
        }

        [Test]
        public void Deck_RewardsGoBehindTheSentTile_AndRestoreUndoesEachStep()
        {
            var deck = new TileDeck(11, GameConfig.Default);
            Assert.IsTrue(deck.TryDraw(out Tile hand));
            TileSourceState beforeSend = deck.SaveState();
            List<Tile> original = PeekAll(deck);
            Assert.IsTrue(deck.TrySendDrawnToBottom(true, out Tile _, out int _));
            TileSourceState afterSend = deck.SaveState();
            List<Tile> sent = PeekAll(deck);
            deck.AddTiles(2);
            List<Tile> rewarded = PeekAll(deck);
            Assert.AreEqual(hand, rewarded[rewarded.Count - 3], "Ödül karoları gönderilen karonun arkasına gelir.");
            deck.RestoreState(afterSend);
            CollectionAssert.AreEqual(sent, PeekAll(deck), "Ödülün geri alınması gönderimi bozmaz.");
            deck.RestoreState(beforeSend);
            CollectionAssert.AreEqual(original, PeekAll(deck), "Gönderimin geri alınması çıkan karoyu yerine koyar.");
        }

        private static List<Tile> PeekAll(TileDeck deck)
        {
            var tiles = new List<Tile>();
            for (int i = 0; deck.TryPeek(i, out Tile tile); i++)
            {
                tiles.Add(tile);
            }
            return tiles;
        }

        [Test]
        public void Deck_PaidSend_IsAMarker_AndRestoreBringsTheTileBack()
        {
            var deck = new TileDeck(11, GameConfig.Default);
            Assert.IsTrue(deck.TryDraw(out Tile hand));
            var all = new List<Tile>();
            for (int i = 0; deck.TryPeek(i, out Tile tile); i++)
            {
                all.Add(tile);
            }
            TileSourceState saved = deck.SaveState();
            Assert.IsTrue(deck.TrySendDrawnToBottom(true, out Tile _, out int _));
            Assert.AreEqual(all.Count, deck.Remaining, "Bir çıktı, bir eklendi.");
            Assert.IsTrue(deck.TryPeek(all.Count - 1, out Tile bottom));
            Assert.AreEqual(hand, bottom);
            deck.AddTiles(2); // ödül karoları gönderilen karonun arkasına gelir
            deck.RestoreState(saved);
            var restored = new List<Tile>();
            for (int i = 0; deck.TryPeek(i, out Tile tile); i++)
            {
                restored.Add(tile);
            }
            CollectionAssert.AreEqual(all, restored, "Çıkan karo aynı yerine döner, eklenenler gider.");
            var fresh = new TileDeck(11, GameConfig.Default);
            Assert.IsFalse(fresh.CanSendToBottom(false), "Çekilmiş karo yokken gönderilecek bir şey yok.");
            Assert.IsTrue(fresh.TryDraw(out Tile _));
            int before = fresh.Remaining;
            Assert.IsTrue(fresh.TrySendDrawnToBottom(false, out Tile _, out int _));
            Assert.AreEqual(before + 1, fresh.Remaining, "Ücretsiz gönderim yalnızca sona ekler.");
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
                CellCoord cell = FirstLegal(session);
                Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(cell));
                string after = Snapshot(session);
                Assert.IsTrue(session.TryUndo());
                Assert.AreEqual(before, Snapshot(session), "geri al(uygula(durum)) = durum");
                Assert.AreEqual(UndoKind.Place, lastReport.Kind);
                Assert.AreEqual(cell, lastReport.Cell);
                // Geri alma üç adıma kadar (QoL, 2026-12-07); derinlik QualityOfLifeTests'te denetlenir.

                Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(cell));
                Assert.AreEqual(after, Snapshot(session), "Yeniden koymak aynı sonucu verir (sıradaki karolar değişmez).");
            }
        }

        private static CellCoord FirstLegal(PlacementSession session)
        {
            foreach (CellCoord cell in session.Map.GetFrontierSorted())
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
            CellCoord[] ring = RingAround(O);
            Place(session, ring[0], ring[1], ring[2], ring[3]);
            string before = Snapshot(session);

            Place(session, ring[4]);
            Assert.AreEqual(1, session.PerfectCount);
            Assert.IsTrue(session.TryUndo());
            Assert.AreEqual(before, Snapshot(session));
            Assert.IsFalse(session.IsRewarded(O), "Ödül geri alınır.");

            Place(session, ring[4]);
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
                    foreach (CellCoord cell in session.Map.GetFrontierSorted())
                    {
                        for (int turn = 0; turn < 5 && !placed; turn++, session.RotateHandClockwise())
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
        private static CellCoord BestFit(PlacementSession session)
        {
            CellCoord best = default;
            int bestTurn = 0;
            int bestScore = -1;
            var fits = new EdgeFit[5];
            for (int turn = 0; turn < 5; turn++, session.RotateHandClockwise())
            {
                foreach (CellCoord cell in session.Map.GetFrontierSorted())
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
            var source = new ListSource(Blanks(5));
            var session = new PlacementSession(source);
            CellCoord[] ring = RingAround(O);
            Place(session, ring[0], ring[1], ring[2], ring[3], ring[4]);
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
            var map = new CellMap();
            CellCoord[] original = map.GetFrontierSorted();
            Assert.AreEqual(PlacementResult.Ok, map.TryPlace(E, Blank));
            Assert.AreEqual(PlacementResult.Ok, map.TryPlace(E2, Blank));
            Assert.IsTrue(map.TryRemove(E2));
            Assert.IsTrue(map.IsFrontier(E2), "Boşalan hücrenin dolu komşusu var; sınıra döner.");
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
                StringAssert.Contains("Tiles 4", hud.ShownText, "Sayaç geri almadan sonra yenilenir.");
                // En sade görünüm (Ege, 2026-11-24): görev paneli yok, görevler haritadaki rozetlerde.
                StringAssert.DoesNotContain("\n#" + HudText.QuestsTitle, hud.ShownText, "Görev paneli gizli.");
                Assert.IsTrue(hud.IsUpcomingShowing(0) && hud.IsUpcomingShowing(1));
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
            CollectionAssert.Contains(HudView.Lines(new PlacementSession(new ListSource(Blank)), false, 2), "Perfect +2 tiles",
                "Bildirim gerçek kazancı göstermeli.");
            Assert.AreEqual("QUIT", PixelFont.Upper("Quit"), "i → I (oyun İngilizce)");
            Assert.AreEqual("TILES LEFT PAUSED", PixelFont.Upper("Tiles left paused"), "küçük harf → büyük");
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
            // Bauhaus (2026-11-20): yazı vektörel (köşeler tam birime oturmaz); kutu yine tam birimde, her şey kutunun içinde.
            foreach (Vector3 vertex in buffer.Vertices)
            {
                Assert.IsTrue(vertex.x >= rect.xMin - 1e-3f && vertex.x <= rect.xMax + 1e-3f
                    && vertex.y >= rect.yMin - 1e-3f && vertex.y <= rect.yMax + 1e-3f, "Kutunun dışına taşmamalı.");
            }
            Assert.AreEqual(Mathf.Round(rect.x), rect.x);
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

                // Alta gönder: destenin yanında, kalan hakkı gösterir; geri alınınca hak iade edilir.
                Assert.IsTrue(hud.TryGetButton(HudButton.SendToBottom, out HudButtonSlot send));
                Assert.AreEqual("Skip tile (5 free)", send.Label);
                Assert.IsTrue(send.Enabled);
                Assert.IsTrue(hud.TryGetDeckRect(out RectInt deckRect));
                Assert.AreEqual(deckRect.yMax - 2, send.Rect.yMin, "Deste kutusuna yapışık: çerçeveler üst üste (gözden geçirme C7).");
                Assert.AreEqual(deckRect.xMax, send.Rect.xMax, "Kutunun sağ kenarına hizalı.");
                // Görev rozetleri hiçbir arayüz kutusuna binmez (Ege, 2026-11-22): deste, Skip, gezegen sayacı, alt düğmeler.
                IReadOnlyList<RectInt> avoid = hud.TagAvoidRects();
                foreach (RectInt box in new[] { deckRect, send.Rect, menu.Rect, undo.Rect })
                {
                    Assert.IsTrue(avoid.Any(a => a.xMin <= box.xMin && a.yMin <= box.yMin && a.xMax >= box.xMax && a.yMax >= box.yMax),
                        "Rozetin kaçtığı alanlar şu kutuyu kapsar: " + box);
                }
                var counterBox = new RectInt(deckRect.xMax - 20, send.Rect.yMax + 4, 10, PixelFont.LineHeight);
                Assert.IsTrue(avoid.Any(a => a.Contains(counterBox.position) && a.Contains(counterBox.max - Vector2Int.one)),
                    "Skip düğmesinin üstündeki gezegen sayacı da kapsanır.");
                Tile handBefore = controller.Session.Hand;
                Assert.IsTrue(hud.Press(HudButton.SendToBottom));
                Assert.IsTrue(hud.TryGetButton(HudButton.SendToBottom, out send));
                Assert.AreEqual("Skip tile (4 free)", send.Label, "Etiket kalan hakla yenilenir.");
                Assert.IsTrue(hud.TryGetButton(HudButton.Undo, out undo) && undo.Enabled, "Alta gönderme geri alınabilir.");
                Assert.IsTrue(hud.Press(HudButton.Undo));
                Assert.AreEqual(5, controller.Session.FreeSendsLeft, "Geri alınca hak iade edilir.");
                Assert.AreEqual(handBefore, controller.Session.Hand);
                Assert.AreEqual("Skip tile (costs 1 tile)", HudView.SendLabel(new PlacementSession(new ListSource(Blanks(3)), 0)),
                    "Haklar bitince düğme bedeli gösterir.");
                Assert.IsFalse(HudView.Buttons(new PlacementSession(new ListSource(Blanks(1))), false)
                    .Find(b => b.Id == HudButton.SendToBottom).Enabled, "Gönderilemiyorsa düğme kapalı.");
                // Karo azalınca sayaç mercan zeminde (UI turu, 2026-11-29).
                Assert.IsTrue(HudView.LowOnTiles(new PlacementSession(new ListSource(Blanks(HudView.LowTilesAt)))));
                Assert.IsFalse(HudView.LowOnTiles(new PlacementSession(new ListSource(Blanks(HudView.LowTilesAt + 1)))));
                var over = new PlacementSession(new ListSource(Blanks(2)));
                over.EndGame();
                Assert.IsFalse(HudView.LowOnTiles(over), "Biten oyunda uyarı yok");
                // Bir hak harcanır (4); yeni oyun hakları 5'e döndürmeli (aşağıda).
                Assert.IsTrue(hud.Press(HudButton.SendToBottom));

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
                // UX turu: geri alınamaz iş onay ister; ilk basış yalnızca sorar.
                Assert.IsFalse(controller.Session.IsOver, "İlk basış oyunu bitirmez.");
                Assert.IsTrue(hud.IsConfirmingEndGame);
                Assert.IsTrue(hud.TryGetButton(HudButton.EndGame, out endGame));
                Assert.AreEqual(HudView.NewGameConfirmLabel, endGame.Label);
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
                Assert.AreEqual(GameConfig.DefaultFreeSends, controller.Session.FreeSendsLeft, "Yeni oyunda haklar sıfırlanır.");

                // Oyun ortasında Yeni oyun onay ister (Ege'nin kararı, 2026-11-17): ilk basış yalnızca etiketi değiştirir.
                var records = new MemoryHighScoreStore();
                controller.HighScores = records;
                Assert.IsTrue(hud.Press(HudButton.Menu));
                PlacementSession running = controller.Session;
                Assert.IsTrue(hud.Press(HudButton.NewGame));
                Assert.AreSame(running, controller.Session, "İlk basış oyunu silmez.");
                Assert.IsTrue(hud.IsConfirmingNewGame);
                Assert.IsTrue(hud.TryGetButton(HudButton.NewGame, out HudButtonSlot confirm));
                Assert.AreEqual(HudView.NewGameConfirmLabel, confirm.Label);
                Assert.IsTrue(hud.Press(HudButton.Resume));
                Assert.IsFalse(hud.IsConfirmingNewGame, "Menü kapanınca onay unutulur.");
                Assert.IsTrue(hud.Press(HudButton.Menu));
                Assert.IsTrue(hud.Press(HudButton.NewGame));
                Assert.IsTrue(hud.Press(HudButton.NewGame));
                Assert.AreNotSame(running, controller.Session, "İkinci basışta yeni oyun.");
                Assert.IsFalse(records.Load().HasScore, "Yarım oyun rekora girmez.");

                // Onay bekliyorken oyun bitirilirse etiket takılı kalmaz.
                Assert.IsTrue(hud.Press(HudButton.Menu));
                Assert.IsTrue(hud.Press(HudButton.NewGame));
                Assert.IsTrue(hud.Press(HudButton.EndGame));
                Assert.IsFalse(hud.IsConfirmingNewGame, "Bir onay ötekini iptal eder.");
                Assert.IsTrue(hud.Press(HudButton.EndGame));
                Assert.IsTrue(records.Load().HasScore, "Oyunu bitirmek skoru kaydeder.");
                controller.HighScores = null;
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
                // Bauhaus (2026-11-20): yazı vektörel; düğmenin dışına taşmaz.
                foreach (Vector3 vertex in buffer.Vertices)
                {
                    Assert.IsTrue(vertex.x >= rect.xMin - 1e-3f && vertex.x <= rect.xMax + 1e-3f
                        && vertex.y >= rect.yMin - 1e-3f && vertex.y <= rect.yMax + 1e-3f,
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
        public void UpcomingRotation_ShowsTheTileFromAbove_WithItsSouthSide()
        {
            var cameraObject = new GameObject("Oyun kamerası");
            try
            {
                // Gezegende kamera yüzeye hep karşıdan bakar: önizleme kameradan bağımsız, üstten ve hafif eğik.
                Quaternion rotation = HudView.UpcomingRotation(cameraObject.AddComponent<Camera>());
                Assert.AreEqual(rotation, HudView.UpcomingRotation(null));
                // Arayüz kamerası +Z'ye bakar: ekranda x sağ, y yukarı.
                Vector3 north = rotation * Vector3.forward;
                Vector3 up = rotation * Vector3.up;
                Assert.Greater(north.y, 0.9f, "Kuzey ekranın yukarısı, az kısalır.");
                Assert.AreEqual(0f, north.x, 1e-4f);
                Assert.Greater(up.y, 0.1f, "Karonun kalınlığı (güney yan yüzü) az görünmeli.");
                Assert.AreEqual(1f, (rotation * Vector3.right).x, 1e-4f, "Doğu–batı kısalmaz.");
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

                StringAssert.StartsWith("Tiles 5", hud.ShownText, "Oyun sürerken kalan karo.");
                StringAssert.DoesNotContain("Esc", hud.ShownText, "Tuş yazılmaz; düğmeler var.");
                Assert.IsTrue(hud.IsUpcomingShowing(0) && hud.IsUpcomingShowing(1), "Sıradaki iki karo görünmeli.");
                hud.TogglePause();
                Assert.IsTrue(hud.IsPaused);
                Assert.IsFalse(hud.IsUpcomingShowing(0), "Menü açıkken önizleme gizlenir.");
                Assert.IsFalse(controller.InputEnabled, "Menü açıkken tıklama karo koymamalı.");
                StringAssert.Contains("PAUSED", PixelFont.Upper(hud.ShownText));

                hud.EndGameFromMenu();
                Assert.IsTrue(controller.Session.IsOver);
                Assert.IsFalse(hud.IsPaused);
                StringAssert.Contains("Score " + controller.Session.Score, hud.ShownText);

                controller.Begin(new ListSource(Blanks(3)));
                Assert.IsTrue(controller.InputEnabled, "Yeni oyunda girdi açılır.");
                StringAssert.StartsWith("Tiles 3", hud.ShownText, "Arayüz yeni oturuma kendiliğinden bağlanmalı.");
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
