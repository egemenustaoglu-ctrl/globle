using System.Linq;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;
using MarsRomantik.Game.Play;
using NUnit.Framework;

using static MarsRomantik.Tests.EditMode.TestKit;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>M3-2 (Kapatma görevi, bayrak) ve M3-3 (Hat ve Enerji görevleri) testleri.</summary>
    public class QuestKindTests
    {
        private static QuestRules Rules(int growBase = 4, int trackBase = 3, int energy = 0, int flag = 0)
        {
            return new QuestRules(9, chancePercent: 100, decayPercent: 100, growBase: growBase, trackBase: trackBase,
                energyPercent: energy, flagPercent: flag);
        }

        private static Quest HandQuest(PlacementSession session)
        {
            Assert.IsTrue(session.Quests.TryGetHandQuest(out Quest quest), "Elde görev olmalı.");
            return quest;
        }

        // Kahire hücreleri: P = At(4) (başlangıca kenar 3'üyle bakar); R1 = P'nin kenar 1 komşusu (P'ye kenar 2'siyle bakar);
        // R2 = R1'in kenar 1 komşusu (R1'e kenar 2'siyle bakar); Q = P'nin kenar 0 komşusu; S2 = P'nin kenar 4 komşusu
        // (P'ye kenar 3'üyle bakar); Far = At(3) (P'ye komşu değil).
        private static readonly CellCoord P = At(4);
        private static readonly CellCoord R1 = At(4, 1);
        private static readonly CellCoord R2 = At(4, 1, 1);
        private static readonly CellCoord Q = At(4, 0);
        private static readonly CellCoord S2 = At(4, 4);
        private static readonly CellCoord Far = At(3);

        private static void Place(PlacementSession session, CellCoord cell)
        {
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(cell), cell.ToString());
        }

        [Test]
        public void Config_QuestKindNumbers_ComeFromTheGdd()
        {
            GameConfig config = GameConfig.Default;
            Assert.AreEqual(2, config.TrackQuestBase); // M4-2 denge ayarı (GDD 3 idi)
            Assert.AreEqual(80, config.TrackQuestBaseStep); // eğri paketi (GDD: 40)
            Assert.AreEqual(20, config.EnergyQuestPercent);
            Assert.AreEqual(0, config.FlagPercent); // gezegen: bayrak yok (önce Paket G %25, GDD %50)
            var rules = QuestRules.From(config, 1);
            Assert.AreEqual(2, rules.TrackBaseAt(79));
            Assert.AreEqual(3, rules.TrackBaseAt(80), "Hat tabanı her 80 karoda 1 artar.");
        }

        // ---------- M3-3 Hat görevi ----------

        [Test]
        public void TrackQuest_TargetIsOwnLinePlusBase_CompletesAtNTiles()
        {
            // Ege'nin kararı (2026-11-17): hedef görevin kendi hattına göre. Elde göreli (+taban), konunca mutlak.
            var session = new PlacementSession(Source("NHNNN", "NHHNN", "NNHNH", "NNNNN", "NNNNN"), quests: Rules(trackBase: 2));
            Quest a = HandQuest(session);
            Assert.AreEqual(QuestKind.Track, a.Kind);
            Assert.AreEqual(2, a.Target, "Elde göreli hedef: hattı 2 karo uzat.");
            Place(session, P); // 1 karoluk hat, R1 ucu açık
            Quest openA = session.Quests.OpenQuests.Single(q => q.Id == a.Id);
            Assert.AreEqual(1 + 2, openA.Target, "Konunca: kendi hattı 1 + taban 2.");
            Assert.AreEqual(1, QuestBook.Progress(session.Map, openA));

            Quest b = HandQuest(session);
            Assert.AreEqual(2, b.Target, "Başka hatların uzunluğu elde hedefi etkilemez.");
            Place(session, R1); // hat 2 karo
            Assert.AreEqual(2 + 2, session.Quests.OpenQuests.Single(q => q.Id == b.Id).Target, "Kendi hattı 2 + taban 2.");

            MoveReport report = null;
            session.MoveCompleted += r => report = r;
            Place(session, R2); // hat 3 karo: A tamam (3), B sürüyor (4)
            Assert.IsTrue(report.CompletedQuests.Any(q => q.Id == a.Id), "Hat 3 karoya ulaştı: A tamam.");
            Assert.IsFalse(report.CompletedQuests.Any(q => q.Id == b.Id));
            Assert.IsTrue(session.Quests.OpenQuests.Any(q => q.Id == b.Id), "B hedefe ulaşmadı, hat açık: sürer.");
        }

        [Test]
        public void TheTrackIsOneCandidate_AmongTheBlocks_ChosenEvenly()
        {
            int tracks = 0, triangles = 0;
            for (int seed = 0; seed < 2000; seed++)
            {
                var rules = new QuestRules(seed, chancePercent: 100, energyPercent: 0);
                var session = new PlacementSession(Source("THNNN", "NNNNN"), quests: rules);
                if (HandQuest(session).Kind == QuestKind.Track)
                {
                    tracks++;
                }
                else
                {
                    triangles++;
                }
            }
            Assert.AreEqual(0.5, tracks / 2000.0, 0.05, "Bir blok ve bir hat: yarı yarıya.");
            Assert.Greater(triangles, 0);
        }

        // ---------- M3-3 Enerji görevi ----------

        [Test]
        public void EnergyQuest_CompletesWhenTheGroupIsEnergized_ByAnotherTile()
        {
            // P Üçgen (Enerji görevi), R1 Üçgen gruba katılır ve kenar 1'inde Şimşek taşır; R2'deki Şimşek onunla eşleşince R1
            // enerjilenir; grubun tamamı (görevin bloğu dahil) enerjili olur.
            var session = new PlacementSession(Source("NTNNN", "NBTNN", "NNBNN", "NNNNN"), quests: Rules(growBase: 50, energy: 100));
            Quest quest = HandQuest(session);
            Assert.AreEqual(QuestKind.Energy, quest.Kind);
            Assert.AreEqual(EdgeType.Triangle, quest.Type);
            Place(session, P);
            Place(session, R1);
            Assert.IsTrue(session.Quests.OpenQuests.Any(q => q.Id == quest.Id), "Henüz enerjisiz.");
            MoveReport report = null;
            session.MoveCompleted += r => report = r;
            Place(session, R2);
            Assert.IsTrue(report.CompletedQuests.Any(q => q.Id == quest.Id), "Grup enerjilenince tamam.");
            Assert.AreEqual(GameConfig.DefaultQuestReward * report.CompletedQuests.Count, report.QuestTilesGained);
        }

        [Test]
        public void EnergyQuest_JoiningAnAlreadyEnergizedGroup_BecomesAGrowQuest()
        {
            // Ege'nin kararı (2026-11-17): zaten enerjili gruba konan Enerji görevi bedava +5 vermez, Büyütme olur.
            // P Üçgen (kenar 1) + kenar 4'ünde Şimşek; S2 Şimşek onunla eşleşir: Üçgen grubu enerjili, R1 ucu açık.
            var session = new PlacementSession(Source("NTNNB", "NNNBN", "NTTNN", "NNNNN"), quests: Rules(growBase: 3, energy: 100));
            Place(session, P);
            Place(session, S2);
            Quest quest = HandQuest(session);
            Assert.AreEqual(QuestKind.Energy, quest.Kind, "Şimşeksiz karonun ihtiyaç bloğu: Enerji görevi.");
            MoveReport report = null;
            session.MoveCompleted += r => report = r;
            Place(session, R1); // kenar 2 Üçgeni enerjili gruba katılır; kenar 1 ucu açık kalır
            Assert.IsFalse(report.CompletedQuests.Any(q => q.Id == quest.Id), "Bedava +5 yok.");
            Quest open = session.Quests.OpenQuests.Single(q => q.Id == quest.Id);
            Assert.AreEqual(QuestKind.Grow, open.Kind);
            Assert.AreEqual(3 + 3, open.Target, "Grubun şimdiki büyüklüğü 3 + taban 3.");
        }

        [Test]
        public void NeedsPanel_ShowsTheEnergyShare()
        {
            // Gözden geçirme B2: elektriğin payı ihtiyaç satırında görünür.
            var session = new PlacementSession(Source("NTNNB", "NNNBN", "NNNNN"), quests: Rules());
            Place(session, P);
            Place(session, S2); // Şimşek eşleşir: Üçgen grubu enerjili
            string triangle = HudText.NeedsPanel(session, null).Single(r => r.text.StartsWith("Triangle")).text;
            StringAssert.Contains("power)", triangle);
            StringAssert.StartsWith("Triangle 2 (+1 power)", triangle, "1 kenar × %200 = 2, elektriksiz 1.");
        }

        [Test]
        public void GrowQuest_CountsItsOwnBlock_NoFreeRewardWithoutAnOpenGroup()
        {
            // Ege'nin kararı (2026-11-17): o tipte açık grup yokken 4'lü blok hedefi tek başına tutturamaz.
            var session = new PlacementSession(Source("TTTTN", "NNNNN"), quests: Rules(growBase: 2));
            Quest quest = HandQuest(session);
            Assert.AreEqual(QuestKind.Grow, quest.Kind);
            Assert.AreEqual(0 + 4 + 2, quest.Target, "Açık grup 0 + kendi bloğu 4 + taban 2.");
            MoveReport report = null;
            session.MoveCompleted += r => report = r;
            Place(session, P);
            Assert.AreEqual(0, report.CompletedQuests.Count, "Konduğu hamlede bedava tamamlanmaz.");
        }

        [Test]
        public void QuestDice_DoNotChange_WhenUndoingAndPlacingElsewhere()
        {
            // Ege'nin kararı (2026-11-17): zar karonun deste girdisinden türer; geri alıp başka yere koymak sıradaki
            // karonun görevini yeniden attırmaz (olasılık sabit olsun diye azalma kapalı).
            int differs = 0, quests = 0;
            for (int seed = 0; seed < 200; seed++)
            {
                var session = new PlacementSession(Source("CNNNN", "TCNNN", "XTNNN", "NNNNN"),
                    quests: new QuestRules(seed, chancePercent: 50, decayPercent: 100, energyPercent: 50));
                Place(session, P);
                string first = HandDice(session);
                Assert.IsTrue(session.TryUndo());
                Place(session, Far);
                string second = HandDice(session);
                if (first != second) differs++;
                if (first != "-") quests++;
            }
            Assert.AreEqual(0, differs);
            Assert.Greater(quests, 50, "Test boş geçmesin");
        }

        private static string HandDice(PlacementSession session) =>
            session.Quests.TryGetHandQuest(out Quest q) ? q.Kind + ":" + q.Type + ":" + q.Edge : "-";

        [Test]
        public void EnergyQuest_ComesOnlyOnNeedBlocks_OfTilesWithoutABolt()
        {
            var session = new PlacementSession(Source("TNNNN", "NNNNN"), quests: Rules(energy: 100));
            Assert.AreEqual(QuestKind.Energy, HandQuest(session).Kind);
            var bolt = new PlacementSession(Source("BNNNN", "NNNNN"), quests: Rules(energy: 100));
            Assert.AreEqual(QuestKind.Grow, HandQuest(bolt).Kind, "Şimşek bloğuna Enerji görevi gelmez.");
            // Ege'nin kararı (2026-11-16): Şimşek taşıyan karoya hiç Enerji görevi gelmez (kendi kendini enerjilemesin).
            for (int seed = 0; seed < 200; seed++)
            {
                var mixed = new PlacementSession(Source("TNNNB", "NNNNN"),
                    quests: new QuestRules(seed, chancePercent: 100, energyPercent: 100));
                Assert.AreNotEqual(QuestKind.Energy, HandQuest(mixed).Kind, "tohum " + seed);
            }
        }

        [Test]
        public void EnergyQuest_Rate_IsAbout20Percent()
        {
            int energy = 0;
            const int runs = 2000;
            for (int seed = 0; seed < runs; seed++)
            {
                var session = new PlacementSession(Source("TNNNN", "NNNNN"), quests: new QuestRules(seed, chancePercent: 100));
                if (HandQuest(session).Kind == QuestKind.Energy)
                {
                    energy++;
                }
            }
            Assert.AreEqual(0.20, energy / (double)runs, 0.04);
        }

        [Test]
        public void EnergyQuest_DropsWhenTheClosedGroupCanNoLongerBeEnergized_ButNotWhileABoltEdgeIsOpen()
        {
            // Ege'nin kararı (2026-11-16): grup kapandı ve gruptaki karolarda boşa bakan Şimşek kenarı yoksa görev düşer.
            var dead = new PlacementSession(Source("NTNNN", "NNTNN", "NNNNN"), quests: Rules(growBase: 50, energy: 100));
            Quest quest = HandQuest(dead);
            MoveReport report = null;
            dead.MoveCompleted += r => report = r;
            Place(dead, P);
            Place(dead, R1); // 2'lik Üçgen grubu kapandı, hiçbir yerde Şimşek yok
            Assert.IsTrue(report.DroppedQuests.Any(q => q.Id == quest.Id), "Artık enerjilenemez: düşer.");

            var alive = new PlacementSession(Source("NTNNN", "NNTNB", "NNNNN"), quests: Rules(growBase: 50, energy: 100));
            Quest stays = HandQuest(alive);
            Place(alive, P);
            Place(alive, R1); // grup kapandı ama R1'in kenar 4 Şimşeği boşa bakıyor
            Assert.IsTrue(alive.Quests.OpenQuests.Any(q => q.Id == stays.Id), "Hâlâ enerjilenebilir: açık kalır.");
        }
        // ---------- M3-2 Kapatma görevi (bayrak) ----------

        [Test]
        public void Flag_IsBornWhenAGrowQuestCompletes_AndPaysWhenTheGroupCloses()
        {
            var session = new PlacementSession(Source("NTNNN", "NNTNN", "NNNNN", "NNNNN"), quests: Rules(growBase: 0, flag: 100));
            Quest a = HandQuest(session);
            MoveReport report = null;
            session.MoveCompleted += r => report = r;
            Place(session, P); // 1'lik grup ≥ 1: Büyütme tamam, bayrak doğar; grup açık
            Assert.AreEqual(a.Id, report.CompletedQuests.Single().Id);
            Quest flag = session.Quests.OpenQuests.Single();
            Assert.AreEqual(QuestKind.Close, flag.Kind, "Bayrak aynı grup için.");
            Assert.AreEqual(report.CompletedQuests.Single().Anchor, flag.Anchor, "Aynı bloğa bağlı.");
            Assert.AreEqual(1, QuestBook.Progress(session.Map, flag), "Bir açık kenar kaldı.");

            Place(session, R1); // grup kapanır
            Assert.IsTrue(report.CompletedQuests.Any(q => q.Id == flag.Id), "Grup kapanınca bayrak ödenir.");
            Assert.AreEqual(GameConfig.DefaultQuestReward * report.CompletedQuests.Count, report.QuestTilesGained);
            Assert.AreEqual(0, session.Quests.OpenQuests.Count);
        }

        [Test]
        public void SeveralFlags_OnOneGroup_AreEachPaid()
        {
            // İki Büyütme görevi aynı gruba bağlanır ve tamamlanır; iki bayrak doğar, grup kapanınca ikisi de ödenir.
            var session = new PlacementSession(Source("TTNNN", "NNTNN", "NNNNN", "NNNNN"), quests: Rules(growBase: 0, flag: 100));
            Place(session, P);  // kenar 0 ve 1 Üçgen; görev tamam, bayrak 1
            Place(session, R1); // kenar 2 Üçgen P'nin kenar 1'iyle uyumlu; görev tamam, bayrak 2
            Assert.AreEqual(2, session.Quests.OpenQuests.Count(q => q.Kind == QuestKind.Close));
            MoveReport report = null;
            session.MoveCompleted += r => report = r;
            int before = session.QuestTilesGained;
            // Q: kenar 0'ı Nötr, P'nin kenar 0 Üçgen kenarını kapatır (uyumsuz da olsa kenar artık boşa bakmıyor).
            Place(session, Q);
            Assert.AreEqual(2, report.CompletedQuests.Count(q => q.Kind == QuestKind.Close), "İki bayrak ayrı ayrı ödenir.");
            Assert.AreEqual(before + 2 * GameConfig.DefaultQuestReward, session.QuestTilesGained);
        }

        [Test]
        public void Undo_RestoresFlagsAndTheirRandomRolls()
        {
            var session = new PlacementSession(Source("NTNNN", "NNTNN", "NNNNN"), quests: new QuestRules(4, chancePercent: 100,
                decayPercent: 100, growBase: 0, energyPercent: 0, flagPercent: 100));
            Place(session, P);
            Assert.AreEqual(1, session.Quests.OpenQuests.Count(q => q.Kind == QuestKind.Close), "Bayrak doğdu.");
            string after = Describe(session);
            Assert.IsTrue(session.TryUndo());
            Place(session, P);
            Assert.AreEqual(after, Describe(session), "Bayrak zarı geri almada geri sarılır: aynı sonuç.");
        }

        private static string Describe(PlacementSession session)
        {
            return string.Join(",", session.Quests.OpenQuests.Select(q => q.Id + ":" + q.Kind + ":" + q.Anchor))
                + "|" + session.Quests.CompletedCount + "|" + session.QuestTilesGained;
        }

        [Test]
        public void TrackQuest_ShortClosedLine_Drops()
        {
            var session = new PlacementSession(Source("NHNNN", "NNHNN", "NNNNN", "NNNNN"), quests: Rules(trackBase: 2));
            Quest a = HandQuest(session);
            Place(session, P); // hedef 1 + 2 = 3
            MoveReport report = null;
            session.MoveCompleted += r => report = r;
            Place(session, R1); // hat 2 karoda kapanır
            Assert.IsTrue(report.DroppedQuests.Any(q => q.Id == a.Id), "Hat hedefe ulaşmadan kapandı: düşer.");
        }

        [Test]
        public void Flag_BornOnAnAlreadyClosedGroup_IsPaidAtOnce()
        {
            var session = new PlacementSession(Source("NTNNN", "NNTNN", "NNNNN"), quests: Rules(growBase: 1, flag: 100));
            Place(session, P);
            MoveReport report = null;
            session.MoveCompleted += r => report = r;
            Place(session, R1); // grup 2'ye ulaşır ve aynı hamlede kapanır
            Assert.AreEqual(1, report.CompletedQuests.Count(q => q.Kind == QuestKind.Grow));
            Assert.AreEqual(1, report.CompletedQuests.Count(q => q.Kind == QuestKind.Close), "Doğan bayrak hemen ödenir.");
            Assert.AreEqual(2 * GameConfig.DefaultQuestReward, report.QuestTilesGained);
            Assert.AreEqual(0, session.Quests.OpenQuests.Count);
        }

        [Test]
        public void TrackFlags_ArePaidWhenTheLineHasNoOpenEnds()
        {
            var session = new PlacementSession(Source("NHNNN", "NHHNN", "NNHNN", "NNNNN"), quests: Rules(trackBase: 1, flag: 100));
            Place(session, P);
            Place(session, R1); // hat 2 karo, kenar 1 ucu açık: ilk Hat görevi tamam, bayrak doğar
            Quest flag = session.Quests.OpenQuests.Single(q => q.Kind == QuestKind.Close);
            Assert.IsTrue(flag.IsTrack);
            Assert.AreEqual(1, QuestBook.Progress(session.Map, flag), "Bir açık uç kaldı.");
            MoveReport report = null;
            session.MoveCompleted += r => report = r;
            Place(session, R2); // hat kapanır (3 karo): ikinci Hat görevi tamam, iki bayrak da ödenir
            Assert.IsTrue(report.CompletedQuests.Any(q => q.Id == flag.Id));
            Assert.AreEqual(2, report.CompletedQuests.Count(q => q.Kind == QuestKind.Close && q.IsTrack));
        }

        [Test]
        public void Flag_Rate_MatchesTheConfig()
        {
            int flags = 0;
            const int runs = 2000;
            for (int seed = 0; seed < runs; seed++)
            {
                var session = new PlacementSession(Source("NTNNN", "NNNNN"), quests: new QuestRules(seed, chancePercent: 100,
                    growBase: 0, energyPercent: 0, flagPercent: 25));
                Place(session, P); // 1'lik grup ≥ 1: Büyütme tamam
                flags += session.Quests.OpenQuests.Count(q => q.Kind == QuestKind.Close);
            }
            Assert.AreEqual(0.25, flags / (double)runs, 0.05); // gezegende varsayılan 0; kural yine çalışmalı
        }
        [Test]
        public void Panel_NamesEveryQuestKind()
        {
            Assert.AreEqual("Grow Triangle 7+", HudText.QuestLabel(new Quest(1, QuestKind.Grow, EdgeType.Triangle, 7, 0, -1, default, -1)));
            Assert.AreEqual("Extend rail +5", HudText.QuestLabel(new Quest(1, QuestKind.Track, EdgeType.Track, 5, 0, -1, default, -1)), "Elde göreli hedef");
            Assert.AreEqual("Power Square", HudText.QuestLabel(new Quest(1, QuestKind.Energy, EdgeType.Square, 0, 0, -1, default, -1)));
            Assert.AreEqual("Close Plus", HudText.QuestLabel(new Quest(1, QuestKind.Close, EdgeType.Cross, 0, 0, -1, default, -1)));
            foreach (string text in new[] { "Grow Triangle 99/99", "Close Rail (9 open)", "Hand: Power Triangle" })
            {
                foreach (char c in text)
                {
                    Assert.IsTrue(c == ' ' || Game.View.PixelFont.Supports(c), "Çizimi olmayan harf: '" + c + "'");
                }
            }
        }
    }
}
