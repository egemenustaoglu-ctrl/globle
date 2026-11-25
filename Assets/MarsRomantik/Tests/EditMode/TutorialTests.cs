using System;
using System.Collections.Generic;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;
using NUnit.Framework;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>Tutorial'ın adım mantığı ve sahneleri (Ege, 2026-11-24; claude/Tutorial-Tasarimi.md).</summary>
    public sealed class TutorialTests
    {
        private PlacementSession _session;
        private ScriptedTileSource _source;
        private Tutorial _tutorial;
        private readonly List<TutorialStep> _changes = new List<TutorialStep>();

        [SetUp]
        public void SetUp()
        {
            _source = new ScriptedTileSource(Tutorial.DeckSize);
            _session = new PlacementSession(_source, quests: Tutorial.Rules());
            _tutorial = new Tutorial(_session, _source);
            _tutorial.StepChanged += s => _changes.Add(s);
            _changes.Clear();
        }

        // Adımın koşulunu sağlayan bir hamle arar (koyup geri alarak) ve yapar; hamlenin raporunu tutorial'a verir.
        private MoveReport PlaceWhere(Func<MoveReport, bool> wanted)
        {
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
            Assert.Fail("Adım " + _tutorial.Step + " için uygun hamle bulunamadı");
            return null;
        }

        private bool HasMatch(MoveReport report, EdgeType type)
        {
            EdgeFit[] fits = _session.Map.GetEdgeFits(report.Cell, report.Placed);
            for (int i = 0; i < CellEdges.Count; i++)
            {
                if (fits[i] == EdgeFit.Match && report.Placed[(CellEdge)i] == type)
                {
                    return true;
                }
            }
            return false;
        }

        [Test]
        public void Tutorial_CanBePlayedThroughEveryStep()
        {
            Assert.AreEqual(TutorialStep.Intro, _tutorial.Step);
            Assert.AreEqual("Start", _tutorial.ButtonLabel);
            _tutorial.PressButton();
            Assert.AreEqual(TutorialStep.Place, _tutorial.Step);

            PlaceWhere(r => true);
            Assert.AreEqual(TutorialStep.Match, _tutorial.Step);
            Assert.AreEqual(Tile.Uniform(EdgeType.Circle), _session.Hand, "El mavi karo");
            Assert.IsTrue(_tutorial.HasFocus, "Mavi sahne karosu kuruldu");

            PlaceWhere(r => HasMatch(r, EdgeType.Circle));
            Assert.AreEqual(TutorialStep.Rotate, _tutorial.Step);

            PlaceWhere(r => HasMatch(r, EdgeType.Triangle));
            Assert.AreEqual(TutorialStep.Turn, _tutorial.Step);
            _tutorial.OnTurned(0.3f);
            Assert.AreEqual(TutorialStep.Turn, _tutorial.Step, "Kısa çevirme yetmez");
            _tutorial.OnTurned(Tutorial.TurnSecondsNeeded);
            Assert.IsTrue(_tutorial.LearnedTurn);
            Assert.AreEqual(TutorialStep.Perfect, _tutorial.Step);
            Assert.IsTrue(_tutorial.HasFocus, "Delik kuruldu");
            CellCoord hole = _tutorial.Focus;
            Assert.AreEqual(PlacementResult.Ok, _session.Map.CheckPlacement(hole, _session.Hand), "Eldeki karo deliğe uyar");

            MoveReport perfect = PlaceWhere(r => r.PerfectCells.Count > 0);
            Assert.AreEqual(1, perfect.TilesGained, "Kusursuz +1 karo");
            Assert.AreEqual(TutorialStep.Line, _tutorial.Step);
            Assert.Greater(_session.Hand.CountOf(EdgeType.Track), 0, "Elde Line karosu");

            PlaceWhere(r => HasMatch(r, EdgeType.Track));
            Assert.AreEqual(TutorialStep.Quest, _tutorial.Step);
            Assert.IsTrue(_session.Quests.TryGetHandQuest(out Quest quest), "Elde görevli karo");
            Assert.AreEqual(QuestKind.Grow, quest.Kind);
            Assert.AreEqual(EdgeType.Square, quest.Type);

            PlaceWhere(r => true); // görevli karo
            Assert.AreEqual(TutorialStep.Quest, _tutorial.Step);
            Assert.AreEqual(1, _session.Quests.OpenQuests.Count);
            MoveReport done = PlaceWhere(r => r.CompletedQuests.Count > 0);
            Assert.Greater(done.QuestTilesGained, 0, "Görev karo kazandırır");
            Assert.AreEqual(TutorialStep.Undo, _tutorial.Step);
            Assert.IsTrue(_session.Quests.TryGetHandQuest(out _), "Yeni görev getiren karo");

            _tutorial.OnUndone();
            Assert.AreEqual(TutorialStep.Undo, _tutorial.Step, "Önce karo konmalı");
            PlaceWhere(r => true);
            Assert.IsTrue(_session.TryUndo());
            _tutorial.OnUndone();
            Assert.AreEqual(TutorialStep.Done, _tutorial.Step);
            Assert.AreEqual("Start game", _tutorial.ButtonLabel);
            _tutorial.PressButton();
            Assert.IsTrue(_tutorial.IsFinished);
            Assert.IsFalse(_session.IsOver, "Tutorial'da karolar bitmez");
        }

        [Test]
        public void Step_ThatWasAlreadyLearned_IsSkipped_AndMissedPlacements_RebuildTheStep()
        {
            _tutorial.PressButton();
            _tutorial.OnTurned(5f); // gezegeni baştan çevirdi
            PlaceWhere(r => true); // Place → Match
            Assert.AreEqual(TutorialStep.Match, _tutorial.Step);
            // Mavi eşleşmeden başka yere koyar: adım sürer, el yine mavi.
            PlaceWhere(r => !HasMatch(r, EdgeType.Circle));
            Assert.AreEqual(TutorialStep.Match, _tutorial.Step);
            Assert.AreEqual(Tile.Uniform(EdgeType.Circle), _session.Hand);
            PlaceWhere(r => HasMatch(r, EdgeType.Circle));
            PlaceWhere(r => HasMatch(r, EdgeType.Triangle));
            Assert.AreEqual(TutorialStep.Perfect, _tutorial.Step, "Çevirme önceden öğrenildi: adım atlandı");
        }

        [Test]
        public void Cards_AreShort_AndShowPanelsStepByStep()
        {
            foreach (TutorialStep step in Enum.GetValues(typeof(TutorialStep)))
            {
                while (_tutorial.Step < step)
                {
                    ForceAdvance();
                }
                Assert.LessOrEqual(_tutorial.Line1.Length, 40, step + ": " + _tutorial.Line1);
                Assert.LessOrEqual(_tutorial.Line2.Length, 42, step + ": " + _tutorial.Line2);
                Assert.IsTrue(MarsRomantik.Game.View.PixelFont.Supports(_tutorial.Line1.Replace(" ", "")[0]));
            }
            Assert.AreEqual(TutorialStep.Done, _tutorial.Step);
            Assert.IsTrue(_tutorial.ShowsScore && _tutorial.ShowsDeck && _tutorial.ShowsQuests);
        }

        [Test]
        public void ControlSteps_ShowTheMouseButtonAndKeys()
        {
            var expected = new System.Collections.Generic.Dictionary<TutorialStep, (TutorialControl, string)>
            {
                { TutorialStep.Intro, (TutorialControl.None, "") },
                { TutorialStep.Place, (TutorialControl.LeftClick, "") },
                { TutorialStep.Rotate, (TutorialControl.RightClick, "Q E") },
                { TutorialStep.Turn, (TutorialControl.MiddleDrag, "W A S D") },
                { TutorialStep.Line, (TutorialControl.RightClick, "Q E") },
                { TutorialStep.Undo, (TutorialControl.None, "Z") },
                { TutorialStep.Done, (TutorialControl.None, "") },
            };
            foreach (TutorialStep step in Enum.GetValues(typeof(TutorialStep)))
            {
                while (_tutorial.Step < step)
                {
                    ForceAdvance();
                }
                if (_tutorial.Step == step && expected.TryGetValue(step, out (TutorialControl control, string keys) e))
                {
                    Assert.AreEqual(e.control, _tutorial.Control, step.ToString());
                    Assert.AreEqual(e.keys, _tutorial.ControlKeys, step.ToString());
                }
                foreach (char c in _tutorial.ControlKeys.Replace(" ", ""))
                {
                    Assert.IsTrue(MarsRomantik.Game.View.PixelFont.Supports(c), "Tuş harfi çizilebilmeli: " + c);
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

        [Test]
        public void StuckPlayer_GetsANudgeAt15s_AndAHelpLineAt30s_OrAfterTwoMisses()
        {
            _tutorial.PressButton();
            PlaceWhere(r => true); // Match
            string normal = _tutorial.Line2;
            _tutorial.Tick(Tutorial.NudgeSeconds - 1f);
            Assert.IsFalse(_tutorial.IsNudging);
            _tutorial.Tick(2f);
            Assert.IsTrue(_tutorial.IsNudging, "15 sn: dürtme");
            Assert.IsFalse(_tutorial.ShowsHelp);
            Assert.AreEqual(normal, _tutorial.Line2);
            _tutorial.Tick(Tutorial.HelpSeconds);
            Assert.IsTrue(_tutorial.ShowsHelp, "30 sn: yardım satırı");
            Assert.AreEqual(_tutorial.HelpLine, _tutorial.Line2);
            _tutorial.OnRotated();
            Assert.IsFalse(_tutorial.IsNudging, "Eylem sayacı sıfırlar");

            // İki ıskalama: yardım hemen gelir.
            PlaceWhere(r => !HasMatch(r, EdgeType.Circle));
            Assert.IsFalse(_tutorial.ShowsHelp);
            PlaceWhere(r => !HasMatch(r, EdgeType.Circle));
            Assert.IsTrue(_tutorial.ShowsHelp, "İki ıskalamadan sonra");
            PlaceWhere(r => HasMatch(r, EdgeType.Circle));
            Assert.IsFalse(_tutorial.ShowsHelp, "Yeni adımda baştan");
        }

        [Test]
        public void CardAnimation_ShowsTheCheck_ThenSlidesTheNewCardIn()
        {
            (bool done, float drop) = MarsRomantik.Game.Play.HudView.CardAnimation(0f, true, 60);
            Assert.IsTrue(done, "Önce geçilen adımın ✓ kartı");
            (done, drop) = MarsRomantik.Game.Play.HudView.CardAnimation(MarsRomantik.Game.Play.HudView.CardDoneSeconds + 0.01f, true, 60);
            Assert.IsFalse(done);
            Assert.Greater(drop, 50f, "Yeni kart aşağıdan başlar");
            (done, drop) = MarsRomantik.Game.Play.HudView.CardAnimation(5f, true, 60);
            Assert.AreEqual(0f, drop, 1e-4f, "Yerine oturur");
            (done, drop) = MarsRomantik.Game.Play.HudView.CardAnimation(0f, false, 60);
            Assert.IsFalse(done, "İlk kartta ✓ yok");
            Assert.AreEqual(0f, MarsRomantik.Game.Play.HudView.NudgeBounce(1f), 1e-4f, "Dürtme kısa sekmeler");
            Assert.Greater(MarsRomantik.Game.Play.HudView.NudgeBounce(0.17f), 3f);
            Assert.AreEqual(1f, MarsRomantik.Game.Play.TutorialFocusView.PulseScale(0f), 1e-4f);
            Assert.Greater(MarsRomantik.Game.Play.TutorialFocusView.PulseScale(MarsRomantik.Game.Play.TutorialFocusView.PulseSeconds / 4f), 1.04f,
                "Hedef halkası nabız gibi büyür");
        }

        [Test]
        public void SkippingTheStepsTile_RebuildsTheStep_AndTheDeckNeverRunsOut()
        {
            _tutorial.PressButton();
            PlaceWhere(r => true); // Match: elde mavi karo
            Assert.AreEqual(Tile.Uniform(EdgeType.Circle), _session.Hand);
            Assert.IsTrue(_session.TrySendHandToBottom(), "Skip tile");
            Assert.AreNotEqual(Tile.Uniform(EdgeType.Circle), _session.Hand, "Özel karo gitti");
            _tutorial.OnSent();
            Assert.AreEqual(TutorialStep.Match, _tutorial.Step);
            Assert.AreEqual(Tile.Uniform(EdgeType.Circle), _session.Hand, "Adım yeniden kuruldu");

            // Çok oynayıp ilerlemeyen oyuncu (çevirme adımında karo koyup durur): deste azalınca tamamlanır, oyun bitmez.
            while (_tutorial.Step < TutorialStep.Turn)
            {
                ForceAdvance();
            }
            Assert.AreEqual(TutorialStep.Turn, _tutorial.Step);
            for (int i = 0; i < Tutorial.DeckSize + 10 && !_session.IsOver; i++)
            {
                PlaceWhere(r => true);
            }
            Assert.AreEqual(TutorialStep.Turn, _tutorial.Step, "Karo koymak çevirme adımını geçirmez");
            Assert.IsFalse(_session.IsOver, "Deste bitmez");
            Assert.GreaterOrEqual(_session.TilesLeft, 9);
        }

        [Test]
        public void Confetti_ShootsUpFromTheCorners_ThenFallsDown()
        {
            const int w = 640, h = 360;
            (UnityEngine.Vector2 start, _, _) = MarsRomantik.Game.Play.HudView.ConfettiPiece(0, 0f, w, h);
            Assert.Less(start.x, -w / 2f + 40f, "Sol alt köşeden");
            Assert.Less(start.y, -h / 2f + 40f);
            (UnityEngine.Vector2 right, _, _) = MarsRomantik.Game.Play.HudView.ConfettiPiece(1, 0f, w, h);
            Assert.Greater(right.x, w / 2f - 40f, "Sağ alt köşeden");
            float highest = float.MinValue;
            for (int i = 0; i < MarsRomantik.Game.Play.HudView.ConfettiCount; i++)
            {
                highest = UnityEngine.Mathf.Max(highest, MarsRomantik.Game.Play.HudView.ConfettiPiece(i, 0.9f, w, h).position.y);
            }
            Assert.Greater(highest, 0f, "Ekranın üst yarısına çıkar");
            int fallen = 0;
            for (int i = 0; i < MarsRomantik.Game.Play.HudView.ConfettiCount; i++)
            {
                (UnityEngine.Vector2 mid, _, _) = MarsRomantik.Game.Play.HudView.ConfettiPiece(i, 1.2f, w, h);
                (UnityEngine.Vector2 late, _, _) = MarsRomantik.Game.Play.HudView.ConfettiPiece(i, MarsRomantik.Game.Play.HudView.ConfettiSeconds, w, h);
                fallen += late.y < mid.y ? 1 : 0;
            }
            Assert.Greater(fallen, MarsRomantik.Game.Play.HudView.ConfettiCount * 0.9f, "Sonra yerçekimiyle düşer");
            Assert.IsNotEmpty(MarsRomantik.Game.Play.GameAudio.ClipNames(MarsRomantik.Game.Play.Sound.Celebrate), "Kutlama sesi");
        }

        [Test]
        public void HelpLines_AreShort()
        {
            while (_tutorial.Step != TutorialStep.Done)
            {
                Assert.LessOrEqual(_tutorial.HelpLine.Length, 42, _tutorial.Step + ": " + _tutorial.HelpLine);
                ForceAdvance();
            }
        }

        // Adımı koşulunu sağlayarak ilerletir (görünüm testleri için).
        private void ForceAdvance()
        {
            switch (_tutorial.Step)
            {
                case TutorialStep.Intro: _tutorial.PressButton(); break;
                case TutorialStep.Place: PlaceWhere(r => true); break;
                case TutorialStep.Match: PlaceWhere(r => HasMatch(r, EdgeType.Circle)); break;
                case TutorialStep.Rotate: PlaceWhere(r => HasMatch(r, EdgeType.Triangle)); break;
                case TutorialStep.Turn: _tutorial.OnTurned(1f); break;
                case TutorialStep.Perfect: PlaceWhere(r => r.PerfectCells.Count > 0); break;
                case TutorialStep.Line: PlaceWhere(r => HasMatch(r, EdgeType.Track)); break;
                case TutorialStep.Quest:
                    if (_session.Quests.OpenQuests.Count == 0)
                    {
                        PlaceWhere(r => true);
                    }
                    PlaceWhere(r => r.CompletedQuests.Count > 0);
                    break;
                case TutorialStep.Undo:
                    PlaceWhere(r => true);
                    _session.TryUndo();
                    _tutorial.OnUndone();
                    break;
            }
        }
    }
}
