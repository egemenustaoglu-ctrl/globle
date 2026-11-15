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
            private readonly Queue<Tile> _tiles;

            public ListSource(params Tile[] tiles)
            {
                _tiles = new Queue<Tile>(tiles);
            }

            public int Added { get; private set; }

            public int Remaining => _tiles.Count;

            public bool TryDraw(out Tile tile)
            {
                if (_tiles.Count == 0)
                {
                    tile = default;
                    return false;
                }
                tile = _tiles.Dequeue();
                return true;
            }

            public void AddTiles(int count)
            {
                Added += count;
                for (int i = 0; i < count; i++)
                {
                    _tiles.Enqueue(Blank);
                }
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

                Assert.AreEqual(HudView.HintLine, hud.ShownText, "Oyun sürerken yalnızca köşedeki ipucu.");
                hud.TogglePause();
                Assert.IsTrue(hud.IsPaused);
                Assert.IsFalse(controller.InputEnabled, "Menü açıkken tıklama karo koymamalı.");
                StringAssert.Contains("DURAKLATILDI", PixelFont.Upper(hud.ShownText));

                hud.EndGameFromMenu();
                Assert.IsTrue(controller.Session.IsOver);
                Assert.IsFalse(hud.IsPaused);
                StringAssert.Contains("Skor " + controller.Session.Score, hud.ShownText);

                controller.Begin(new ListSource(Blanks(3)));
                Assert.IsTrue(controller.InputEnabled, "Yeni oyunda girdi açılır.");
                Assert.AreEqual(HudView.HintLine, hud.ShownText, "Arayüz yeni oturuma kendiliğinden bağlanmalı.");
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
