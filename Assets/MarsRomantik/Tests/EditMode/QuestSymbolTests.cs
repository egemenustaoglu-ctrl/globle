using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;
using MarsRomantik.Game.Play;
using NUnit.Framework;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>
    /// Görev sembolleri (Ege, 2026-11-26: "questler anlaşılmadı"): ilerleme halkası, sütunda "3/9" ve "+6" karo ödülü,
    /// eldeki görev "NEW". Eldeki karo konmadan önce küçük ve süzülür.
    /// </summary>
    public sealed class QuestSymbolTests
    {
        private static PlacementSession QuestSession()
        {
            var list = new Tile[20];
            for (int i = 0; i < list.Length; i++)
            {
                list[i] = Tile.Uniform(EdgeType.Square);
            }
            var session = new PlacementSession(new ListSource(list), quests: new QuestRules(1, chancePercent: 0, flagPercent: 0),
                planet: Planet.Get(1));
            session.Quests.ScriptNext(3);
            session.ReplaceHand(new Tile(EdgeType.Square, EdgeType.Square, EdgeType.Neutral, EdgeType.Neutral, EdgeType.Neutral));
            return session;
        }

        [Test]
        public void HandQuest_ShowsNew_AndItsReward()
        {
            PlacementSession session = QuestSession();
            var strip = HudView.QuestStrip(session, null);
            Assert.AreEqual(1, strip.Count);
            Assert.IsTrue(strip[0].Hand);
            Assert.AreEqual(QuestTags.NewQuestText, strip[0].Text, "Henüz konmamış görev: NEW");
            Assert.AreEqual(0, strip[0].Reward, "Görevde ödül yazmaz (Ege, 2026-11-26: her görev 5 karo)");
            Assert.AreEqual(-1f, strip[0].Progress);
        }

        [Test]
        public void OpenQuest_ShowsProgressRing_Numbers_AndReward()
        {
            PlacementSession session = QuestSession();
            foreach (CellCoord cell in session.Map.GetFrontierSorted())
            {
                if (session.TryPlaceHand(cell) == PlacementResult.Ok)
                {
                    break;
                }
            }
            var strip = HudView.QuestStrip(session, null);
            Assert.AreEqual(1, strip.Count);
            Assert.IsFalse(strip[0].Hand);
            Quest quest = strip[0].Quest;
            int progress = session.Quests.ProgressNow(session.Map, quest);
            Assert.AreEqual(progress + "/" + quest.Target, strip[0].Text);
            Assert.AreEqual(progress / (float)quest.Target, strip[0].Progress, 1e-4f, "Halka yamanın büyüklüğü kadar dolu");
            Assert.Greater(strip[0].Progress, 0f);
            Assert.Less(strip[0].Progress, 1f);
            Assert.AreEqual(0, strip[0].Reward, "Görevde ödül yazmaz");
            Assert.Greater(QuestTags.RewardChipWidth(5), 0);
            Assert.AreEqual(0, QuestTags.RewardChipWidth(0));
        }

        [Test]
        public void EveryQuest_GivesFiveTiles()
        {
            PlacementSession session = QuestSession();
            Assert.IsTrue(session.Quests.TryGetHandQuest(out Quest quest));
            Assert.AreEqual(5, GameConfig.DefaultQuestReward);
            Assert.AreEqual(5, GameConfig.Default.QuestVariant.RewardFor(QuestKind.Grow, GameConfig.DefaultQuestReward, 0));
            Assert.AreEqual(5, GameConfig.Default.QuestVariant.RewardFor(QuestKind.Track, GameConfig.DefaultQuestReward, 40));
            Assert.AreEqual(5, GameConfig.Default.QuestVariant.RewardFor(QuestKind.Close, GameConfig.DefaultQuestReward, 80), "Bayrak da 5");
        }

        [Test]
        public void QuestComplete_TilesFlyOneByOne_IntoThePile()
        {
            var from = new UnityEngine.Vector2(0f, 0f);
            var to = new UnityEngine.Vector2(250f, -150f);
            Assert.IsFalse(HudView.FlyingTile(0, 0.1f, from, to, out _, out _), "Önce yazı: karolar henüz kalkmadı");
            Assert.IsTrue(HudView.FlyingTile(0, HudView.QuestFlyStart + 0.05f, from, to, out var early, out _));
            Assert.Less(UnityEngine.Vector2.Distance(early, from), UnityEngine.Vector2.Distance(early, to), "Görevin yerinden kalkar");
            Assert.IsTrue(HudView.FlyingTile(0, HudView.QuestFlyStart + HudView.QuestFlySeconds * 0.95f, from, to, out var late, out _));
            Assert.Less(UnityEngine.Vector2.Distance(late, to), 15f, "Desteye iner");
            Assert.IsFalse(HudView.FlyingTile(4, HudView.QuestFlyStart + 0.05f, from, to, out _, out _), "Beşinci karo sonra kalkar");
            Assert.IsTrue(HudView.FlyingTile(4, HudView.QuestFlyStart + 4 * HudView.QuestFlyStagger + 0.1f, from, to, out _, out _));
            Assert.GreaterOrEqual(HudView.QuestFxSeconds(5), HudView.QuestFlyStart + 4 * HudView.QuestFlyStagger + HudView.QuestFlySeconds);
            foreach (char c in HudView.QuestCompleteText)
            {
                Assert.IsTrue(c == ' ' || MarsRomantik.Game.View.PixelFont.Supports(c));
            }
        }

        [Test]
        public void ProgressFraction_ClampsAndSkipsQuestsWithoutTarget()
        {
            PlacementSession session = QuestSession();
            Assert.IsTrue(session.Quests.TryGetHandQuest(out Quest grow));
            Assert.AreEqual(0f, QuestTags.ProgressFraction(grow, 0));
            Assert.AreEqual(1f, QuestTags.ProgressFraction(grow, grow.Target + 5), "Taşsa da tam halka");
        }

        [Test]
        public void HandTile_IsSmallerWhileFloating_AndStillInEditMode()
        {
            Assert.Less(PlacementController.FloatingHandScale, 1f, "Konmadığı belli olsun: biraz küçük");
            Assert.Greater(PlacementController.FloatingHandScale, 0.7f, "Kapalı hücre boyundan büyük");
            Assert.AreEqual(0f, PlacementController.FloatOffset(12.3f), "Testlerde ve animasyonsuzken süzülme yok");
        }
    }
}
