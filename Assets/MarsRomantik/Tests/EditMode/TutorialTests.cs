using System;
using System.Collections.Generic;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;
using NUnit.Framework;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>
    /// Tutorial = ilk oyun (Ege, 2026-11-25; claude/Arastirma/2026-11-25-tutorial-arastirma.md): dersler gerçek oyunda
    /// yeri gelince görünür, yapılınca öğrenilir; ilk eller dost karolar, ilk görev kesin gelir.
    /// </summary>
    public sealed class TutorialTests
    {
        private PlacementSession _session;
        private Tutorial _tutorial;
        private readonly List<TutorialStep> _learned = new List<TutorialStep>();

        // Küçük gezegende (Globle 1) görevli bir oyun; deste sonrası kare karolar (görev büyütülebilsin).
        private static PlacementSession Session(EdgeType filler = EdgeType.Square, int tiles = 30)
        {
            var list = new Tile[tiles];
            for (int i = 0; i < tiles; i++)
            {
                list[i] = Tile.Uniform(filler);
            }
            return new PlacementSession(new ListSource(list), quests: new QuestRules(1, chancePercent: 0, flagPercent: 0),
                planet: Planet.Get(1));
        }

        [Test]
        public void StarTile_NeverComes_WhileTheLessonsRun()
        {
            // Ege (2026-12-08): ilk oyunda anlatılmamış yıldız karo kafa karıştırıyordu.
            var list = new List<Tile>();
            for (int i = 0; i < 8; i++)
            {
                list.Add(Tile.Uniform(EdgeType.Square));
            }
            list.Add(EdgeTypes.AdaptiveTile);
            list.Add(EdgeTypes.AdaptiveTile);
            list.Add(Tile.Uniform(EdgeType.Square));
            var session = new PlacementSession(new ListSource(list.ToArray()), planet: Planet.Get(1));
            for (int i = 0; i < 8; i++)
            {
                CellCoord cell = session.Map.GetFrontierSorted()[0];
                Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(cell));
            }
            Assert.IsTrue(session.Hand.IsAdaptive, "Sırada yıldız var");
            var tutorial = new Tutorial(session);
            tutorial.PrepareHand();
            Assert.IsFalse(session.Hand.IsAdaptive, "Dersler sürerken yıldız dost karoya döner");
            Assert.IsTrue(session.TrySendHandToBottom());
            Assert.IsTrue(session.Hand.IsAdaptive, "Alta gönderince sıradaki de yıldız");
            tutorial.OnHandChanged();
            Assert.IsFalse(session.Hand.IsAdaptive, "O da döner");

            var starFirst = new PlacementSession(new ListSource(new[] { EdgeTypes.AdaptiveTile, Tile.Uniform(EdgeType.Square) }),
                planet: Planet.Get(1));
            var done = new Tutorial(starFirst, AllCoreMask());
            Assert.IsTrue(done.IsFinished);
            done.PrepareHand();
            done.OnHandChanged();
            Assert.IsTrue(starFirst.Hand.IsAdaptive, "Dersler bitince yıldız gelir");

            int left = session.TilesLeft;
            session.GrantTiles(Tutorial.FinishBonusTiles);
            Assert.AreEqual(left + Tutorial.FinishBonusTiles, session.TilesLeft, "Yedek karolar desteye eklenir");
            Assert.IsFalse(session.CanUndo, "Hediye geri alınamaz");

            // Yedek karo yalnızca deste gezegene yetmiyorsa (2026-12-09: Globle 1 12 hücre, 12 karo).
            var short96 = new PlacementSession(new ListSource(new[] { Tile.Uniform(EdgeType.Circle), Tile.Uniform(EdgeType.Circle) }), planet: Planet.Get(2));
            Assert.IsTrue(MarsRomantik.Game.Play.HudView.NeedsFinishBonus(short96), "96 hücreye 2 karo yetmez");
            var tiles12 = new Tile[12];
            for (int i = 0; i < tiles12.Length; i++)
            {
                tiles12[i] = Tile.Uniform(EdgeType.Circle);
            }
            Assert.IsFalse(MarsRomantik.Game.Play.HudView.NeedsFinishBonus(new PlacementSession(new ListSource(tiles12), planet: Planet.Get(1))), "12 karo 11 boş hücreye yeter");
        }

        private static int AllCoreMask()
        {
            int mask = 0;
            foreach (TutorialStep step in Tutorial.Core)
            {
                mask |= 1 << (int)step;
            }
            return mask;
        }

        private void Start(int mask = 0, EdgeType filler = EdgeType.Square)
        {
            _session = Session(filler);
            _tutorial = new Tutorial(_session, mask);
            _tutorial.Learned += s => _learned.Add(s);
            _learned.Clear();
            _tutorial.PrepareHand();
            _tutorial.Refresh();
        }

        // İstenen sonucu veren bir hamle arar (koyup geri alarak) ve yapar; raporu derslere verir.
        // Oyuncu gösterilen kartı okur (2026-12-09: ders ancak okunmuş kart açıkken yapılırsa sayılır).
        private void Read() => _tutorial.Acknowledge();

        private MoveReport PlaceWhere(Func<MoveReport, bool> wanted, bool required = true, bool read = true)
        {
            if (read)
            {
                Read();
            }
            MoveReport last = null;
            Action<MoveReport> capture = r => last = r;
            _session.MoveCompleted += capture;
            try
            {
                foreach (CellCoord cell in _session.Map.GetFrontierSorted())
                {
                    for (int r = 0; r < CellEdges.Count; r++)
                    {
                        if (_session.TryPlaceHand(cell) == PlacementResult.Ok)
                        {
                            if (wanted(last))
                            {
                                _tutorial.OnPlaced(last);
                                return last;
                            }
                            Assert.IsTrue(_session.TryUndo());
                        }
                        _session.RotateHandClockwise();
                    }
                }
            }
            finally
            {
                _session.MoveCompleted -= capture;
            }
            if (required)
            {
                Assert.Fail("Ders " + _tutorial.Step + " için uygun hamle bulunamadı");
            }
            return null;
        }

        private bool ColorMatch(MoveReport r)
        {
            EdgeFit[] fits = _session.Map.GetEdgeFits(r.Cell, r.Placed);
            for (int i = 0; i < CellEdges.Count; i++)
            {
                EdgeType t = r.Placed[(CellEdge)i];
                if (fits[i] == EdgeFit.Match && t != EdgeType.Neutral && t != EdgeType.Track)
                {
                    return true;
                }
            }
            return false;
        }

        [Test]
        public void Lesson_CountsOnlyWhenItsCardWasRead_AndANewLineMustBeReadAgain()
        {
            // Ege (2026-12-09): "her anlatılan cümlenin okunduğundan ve uygulandığından emin ol".
            Start();
            Assert.IsFalse(_tutorial.IsRead, "Yeni kart okunmamış");
            PlaceWhere(r => true, read: false);
            Assert.IsFalse(_tutorial.IsLearned(TutorialStep.Place), "Okunmadan konan karo dersi geçirmez");
            Assert.AreEqual(TutorialStep.Place, _tutorial.Step, "Aynı kart kalır");
            PlaceWhere(r => true);
            Assert.IsTrue(_tutorial.IsLearned(TutorialStep.Place));
            Assert.AreEqual(TutorialStep.Match, _tutorial.Step);
            Assert.IsFalse(_tutorial.IsRead, "Sonraki kart da okunmalı");

            // Başka kart açıkken yapılan şey o dersi geçirmez: Match kartı okunurken döndürmek Rotate dersini geçirmez.
            Read();
            _tutorial.OnRotated();
            Assert.IsFalse(_tutorial.IsLearned(TutorialStep.Rotate), "Match kartında döndürmek sayılmaz");
            PlaceWhere(ColorMatch);
            Assert.IsTrue(_tutorial.IsLearned(TutorialStep.Match));

            // Görev: elde okunan satır, karo haritaya konunca değişir; yeni satır yeniden okunmalı.
            Assert.AreEqual(TutorialStep.Quest, _tutorial.Step, "Üçüncü karodan sonra görev");
            Assert.AreEqual(Tutorial.QuestInHandText, _tutorial.Line1);
            PlaceWhere(r => true);
            if (_tutorial.Step == TutorialStep.Quest && _session.Quests.OpenQuests.Count > 0)
            {
                Assert.IsFalse(_tutorial.IsRead, "Görev haritada: yeni satır okunmalı");
            }
        }

        [Test]
        public void FirstGame_TeachesPlaceThenMatch_WithFriendlyHands()
        {
            Start();
            Assert.AreEqual(TutorialStep.Place, _tutorial.Step, "Oyun başında: karo koy");
            Assert.AreEqual(Tutorial.FriendlyHands[0], _session.Hand, "İlk el dost karo");
            Assert.AreEqual(TutorialControl.LeftClick, _tutorial.Control);

            PlaceWhere(r => true);
            CollectionAssert.Contains(_learned, TutorialStep.Place);
            Assert.AreEqual(TutorialStep.Match, _tutorial.Step, "Sonra: renkleri eşleştir");
            Assert.AreEqual(Tutorial.FriendlyHands[1], _session.Hand);

            PlaceWhere(ColorMatch);
            CollectionAssert.Contains(_learned, TutorialStep.Match);
        }

        [Test]
        public void Rotate_IsTaught_UntilThePlayerRotates_AndSkippedIfAlreadyDone()
        {
            Start();
            PlaceWhere(r => true);
            PlaceWhere(ColorMatch);
            Assert.AreEqual(TutorialStep.Rotate, _tutorial.Step);
            Assert.AreEqual("Q E", _tutorial.ControlKeys);
            _tutorial.OnRotated();
            Assert.IsFalse(_tutorial.IsLearned(TutorialStep.Rotate), "Kart okunmadan döndürmek sayılmaz");
            Read();
            _tutorial.OnRotated();
            CollectionAssert.Contains(_learned, TutorialStep.Rotate);
            Assert.AreNotEqual(TutorialStep.Rotate, _tutorial.Step);

            // 2026-12-09: önceden döndüren oyuncuya da döndürme dersi çıkar (her cümle okunur ve uygulanır).
            Start();
            _tutorial.OnRotated();
            PlaceWhere(r => true);
            PlaceWhere(ColorMatch);
            Assert.AreEqual(TutorialStep.Rotate, _tutorial.Step);
        }

        [Test]
        public void Turn_ComesAfterThreeTiles_AndNeedsALittleTurning()
        {
            Start();
            PlaceWhere(r => true);
            PlaceWhere(ColorMatch);
            Assert.AreEqual(TutorialStep.Rotate, _tutorial.Step);
            Read();
            _tutorial.OnRotated();
            Assert.AreEqual(TutorialStep.None, _tutorial.Step, "İki karodan sonra çevirme henüz yok");
            PlaceWhere(r => true);
            // Üçüncü karodan sonra el görevli: görev dersi öne geçer; görevsiz durumda çevirme gelirdi.
            Assert.AreEqual(TutorialStep.Quest, _tutorial.Step, "İlk görev kesin gelir ve öne geçer");
            Read();
            _tutorial.OnTurned(Tutorial.TurnSecondsNeeded * 2f);
            Assert.IsFalse(_tutorial.IsLearned(TutorialStep.Turn), "Görev kartı açıkken çevirmek sayılmaz");

            // Görev bilinirken üç karodan sonra çevirme kartı gelir.
            Start((1 << (int)TutorialStep.Place) | (1 << (int)TutorialStep.Match) | (1 << (int)TutorialStep.Rotate) | (1 << (int)TutorialStep.Quest));
            for (int i = 0; i < Tutorial.TurnAfterPlacements; i++)
            {
                PlaceWhere(r => true);
            }
            Assert.AreEqual(TutorialStep.Turn, _tutorial.Step);
            _tutorial.OnTurned(Tutorial.TurnSecondsNeeded * 2f);
            Assert.IsFalse(_tutorial.IsLearned(TutorialStep.Turn), "Okunmadan çevirmek sayılmaz");
            Read();
            _tutorial.OnTurned(Tutorial.TurnSecondsNeeded * 0.5f);
            Assert.IsFalse(_tutorial.IsLearned(TutorialStep.Turn), "Bir dokunuş yetmez");
            _tutorial.OnTurned(Tutorial.TurnSecondsNeeded);
            Assert.IsTrue(_tutorial.IsLearned(TutorialStep.Turn));
        }

        [Test]
        public void FirstQuest_IsScripted_TaughtFirst_AndFinishingItCompletesTheTutorial()
        {
            Start();
            PlaceWhere(r => true);
            PlaceWhere(ColorMatch);
            Assert.AreEqual(TutorialStep.Rotate, _tutorial.Step);
            Read();
            _tutorial.OnRotated();
            PlaceWhere(r => true);
            Assert.AreEqual(Tutorial.QuestAtPlacement, _session.PlacedCount);
            Assert.IsTrue(_session.Quests.TryGetHandQuest(out Quest quest), "Dördüncü elde görev");
            Assert.AreEqual(QuestKind.Grow, quest.Kind);
            Assert.AreEqual(TutorialStep.Quest, _tutorial.Step);
            Assert.AreEqual(Tutorial.QuestInHandText, _tutorial.Line1, "Görev elde: önce koy");
            PlaceWhere(r => true);
            if (_session.Quests.OpenQuests.Count > 0 && _tutorial.Step == TutorialStep.Quest)
            {
                StringAssert.StartsWith("Let this", _tutorial.Line1, "Görev haritada: büyüt");
            }

            for (int i = 0; i < 12 && !_tutorial.IsLearned(TutorialStep.Quest); i++)
            {
                if (PlaceWhere(r => r.CompletedQuests.Count > 0, false) == null)
                {
                    PlaceWhere(r => true);
                }
            }
            Assert.IsTrue(_tutorial.IsLearned(TutorialStep.Quest), "Görev bitince öğrenildi");
            Assert.AreEqual(TutorialStep.Turn, _tutorial.Step, "Son ders: gezegeni çevir");
            Read();
            _tutorial.OnTurned(Tutorial.TurnSecondsNeeded);
            Assert.IsTrue(_tutorial.IsFinished, "Bütün temel dersler bitti");
            Assert.AreEqual(TutorialStep.None, _tutorial.Step);
        }

        [Test]
        public void Match_ShowsARing_WhereTheHandTouchesTheSameColor()
        {
            // Oynanış turu (2026-11-26): "renkleri eşleştir" dendi ama nereye koyunca eşleşeceği görünmüyordu.
            Start();
            PlaceWhere(r => true);
            Assert.AreEqual(TutorialStep.Match, _tutorial.Step);
            Assert.IsTrue(_tutorial.HasFocus, "Eşleşme dersinde halka");
            Assert.IsTrue(Tutorial.FindColorMatch(_session, out CellCoord spot));
            Assert.AreEqual(spot, _tutorial.Focus);
            PlaceWhere(ColorMatch);
            Assert.AreNotEqual(TutorialStep.Match, _tutorial.Step);
        }

        [Test]
        public void UpcomingPreview_ShowsTheFriendlyTiles_ThatWillReallyCome()
        {
            // Oynanış turu (2026-11-26): kutu desteden gelecek karoyu gösteriyordu, ama el dost karoyla değişiyordu.
            Start();
            Assert.IsTrue(_tutorial.TryPeekUpcoming(0, out Tile next));
            Assert.AreEqual(Tutorial.FriendlyHands[1], next);
            Assert.IsTrue(_tutorial.TryPeekUpcoming(1, out Tile after));
            Assert.AreEqual(Tutorial.FriendlyHands[2], after);
            PlaceWhere(r => true);
            Assert.AreEqual(next, _session.Hand, "Kutuda görünen karo gerçekten ele geldi");

            // Dost eller bitince desteden gelen karo.
            while (_session.PlacedCount < Tutorial.FriendlyHands.Length)
            {
                PlaceWhere(r => true);
            }
            Assert.IsTrue(_tutorial.TryPeekUpcoming(0, out Tile deck));
            Assert.IsTrue(_session.TryPeekNext(0, out Tile real));
            Assert.AreEqual(real, deck);
        }

        [Test]
        public void QuestOnTheMap_NamesThePatchAndTarget_WithARing()
        {
            Start();
            _tutorial.OnRotated();
            _tutorial.OnTurned(Tutorial.TurnSecondsNeeded);
            PlaceWhere(r => true);
            PlaceWhere(ColorMatch);
            PlaceWhere(r => true);
            Assert.AreEqual(TutorialStep.Quest, _tutorial.Step);
            Assert.IsFalse(_tutorial.HasFocus, "Görev elde: halka yok");
            Assert.IsTrue(_session.Quests.TryGetHandQuest(out Quest inHand));
            Assert.AreEqual("It wants a square patch of " + inHand.Target + " sides", _tutorial.Line2);
            PlaceWhere(r => true);
            Assume.That(_session.Quests.OpenQuests.Count > 0 && _tutorial.Step == TutorialStep.Quest, "Görev ilk karoda bitmedi");
            Quest quest = _session.Quests.OpenQuests[0];
            Assert.IsTrue(_tutorial.HasFocus, "Görev haritada: halka görevin karosunda");
            Assert.AreEqual(quest.Cell, _tutorial.Focus);
            Assert.AreEqual("Let this square patch grow to " + quest.Target, _tutorial.Line1);
            int progress = _session.Quests.ProgressNow(_session.Map, quest);
            Assert.AreEqual(progress + "/" + quest.Target + " sides so far · add tiles to it", _tutorial.Line2);
        }

        [Test]
        public void QuestLines_FitTheCard_ForEveryShape()
        {
            foreach (EdgeType type in new[] { EdgeType.Circle, EdgeType.Triangle, EdgeType.Square, EdgeType.Cross })
            {
                var quest = new Quest(1, QuestKind.Grow, type, 99, 0, 1, default, 0);
                string line1 = Tutorial.QuestText(quest), line2 = Tutorial.QuestSubText(99, 99);
                Assert.LessOrEqual(line1.Length, 40, line1);
                Assert.LessOrEqual(line2.Length, 42, line2);
                foreach (char c in line1 + line2)
                {
                    Assert.IsTrue(c == ' ' || MarsRomantik.Game.View.PixelFont.Supports(c), "Çizimi olmayan harf: " + c);
                }
            }
        }

        [Test]
        public void LearnedLessons_CarryOver_ToTheNextGame()
        {
            Start();
            PlaceWhere(r => true);
            int mask = _tutorial.LearnedMask;
            Start(mask);
            Assert.IsTrue(_tutorial.IsLearned(TutorialStep.Place));
            Assert.AreEqual(TutorialStep.Match, _tutorial.Step, "Öğrenilen ders yeniden çıkmaz");
            Assert.IsFalse(_tutorial.IsFinished);
        }

        [Test]
        public void Perfect_ShowsWhenTheHandFitsAHole_WithAFocusRing()
        {
            // Küçük gezegeni Nötr karolarla neredeyse doldur: son hücre beş komşusu dolu bir delik, elde Nötr karo.
            _session = Session(EdgeType.Neutral, 40);
            while (_session.Map.Count < _session.Map.Planet.CellCount - 1 && _session.HasHand)
            {
                foreach (CellCoord cell in _session.Map.GetFrontierSorted())
                {
                    if (_session.TryPlaceHand(cell) == PlacementResult.Ok)
                    {
                        break;
                    }
                }
            }
            int mask = (1 << (int)TutorialStep.Place) | (1 << (int)TutorialStep.Match);
            _tutorial = new Tutorial(_session, mask);
            Assert.IsTrue(Tutorial.HandFitsAHole(_session, out CellCoord hole));
            Assert.AreEqual(TutorialStep.Perfect, _tutorial.Step);
            Assert.IsTrue(_tutorial.HasFocus);
            Assert.AreEqual(hole, _tutorial.Focus);
        }

        [Test]
        public void Texts_AreShort_Drawable_AndControlsMatch()
        {
            foreach (TutorialStep step in Enum.GetValues(typeof(TutorialStep)))
            {
                string text = Tutorial.Text(step), sub = Tutorial.SubText(step);
                Assert.LessOrEqual(text.Length, 40, step + ": " + text);
                Assert.LessOrEqual(sub.Length, 42, step + ": " + sub);
                foreach (char c in text + sub)
                {
                    Assert.IsTrue(c == ' ' || MarsRomantik.Game.View.PixelFont.Supports(c), "Çizimi olmayan harf: " + c);
                }
            }
            Assert.AreEqual(5, Tutorial.Core.Length, "Kusursuz isteğe bağlı");
            StringAssert.Contains("planet", Tutorial.Text(TutorialStep.Place), "İlk kart oyunun amacını söyler (2026-12-08)");
            StringAssert.Contains("free tile", Tutorial.SubText(TutorialStep.Perfect), "Karo ekonomisi sakin bir dille anlatılır (2026-12-09)");
            StringAssert.Contains("tiles", Tutorial.SubText(TutorialStep.Quest));
            foreach (string text in new[] { Tutorial.QuestInHandText, Tutorial.QuestInHandSubText, MarsRomantik.Game.Play.HudView.GuideDoneText, MarsRomantik.Game.Play.HudView.GuideDoneFillText })
            {
                Assert.LessOrEqual(text.Length, 42, text);
                foreach (char c in text)
                {
                    Assert.IsTrue(c == ' ' || MarsRomantik.Game.View.PixelFont.Supports(c), "Çizimi olmayan harf: " + c + " (" + text + ")");
                }
            }
        }

        [Test]
        public void ControlFrame_ClicksInACycle_AndLightsKeysInTurn()
        {
            var (pressed0, _, key0) = MarsRomantik.Game.Play.HudView.ControlFrame(0.1f, 4);
            var (pressed1, _, key1) = MarsRomantik.Game.Play.HudView.ControlFrame(0.9f, 4);
            Assert.IsTrue(pressed0, "Döngü başında basılı");
            Assert.IsFalse(pressed1, "Sonra bırakılır");
            Assert.AreEqual(0, key0);
            Assert.AreEqual(1, key1, "Tuşlar sırayla yanar");
            Assert.AreEqual(-1, MarsRomantik.Game.Play.HudView.ControlFrame(0.1f, 0).key, "Tuş yoksa yanan yok");
        }
    }
}
