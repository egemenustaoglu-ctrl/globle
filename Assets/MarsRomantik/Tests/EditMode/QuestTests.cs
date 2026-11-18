using System;
using System.Collections.Generic;
using System.Linq;
using MarsRomantik.Core.Hex;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;
using MarsRomantik.Game.Play;
using NUnit.Framework;
using UnityEngine;

using static MarsRomantik.Tests.EditMode.TestKit;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>M3-1 (Büyütme görevi) ve M2-5 (ihtiyaç önizlemesi) testleri.</summary>
    public class QuestTests
    {
        // Her karoya görev gelir (olasılık %100, açık görevler düşürmez); taban verilen değer, her 25 karoda +1.
        private static QuestRules Always(int growBase = 3, int decay = 100) // 3 + tek dilimlik blok (1) = eski taban 4
        {
            // Tür seçimini sabitlemek için: Enerji görevi ve bayrak yok (kendi testleri ayrı).
            return new QuestRules(7, chancePercent: 100, decayPercent: decay, growBase: growBase, energyPercent: 0, flagPercent: 0);
        }

        private static Quest HandQuest(PlacementSession session)
        {
            Assert.IsTrue(session.Quests.TryGetHandQuest(out Quest quest), "Elde görev olmalı.");
            return quest;
        }

        // ---------- M3-1 Büyütme görevi ----------

        [Test]
        public void Config_QuestNumbers_ComeFromTheGdd_AndAreValidated()
        {
            GameConfig config = GameConfig.Default;
            Assert.AreEqual(20, config.QuestChancePercent); // M4-2 denge ayarı (GDD 15 idi)
            Assert.AreEqual(85, config.QuestDecayPercent);
            Assert.AreEqual(4, config.GrowBase);
            Assert.AreEqual(40, config.GrowBaseStep); // eğri paketi (GDD: 25)
            Assert.AreEqual(4, config.QuestReward); // denge Paket G (GDD: 5)
            var rules = QuestRules.From(config, 3);
            Assert.AreEqual(4, rules.GrowBaseAt(0));
            Assert.AreEqual(4, rules.GrowBaseAt(39));
            Assert.AreEqual(5, rules.GrowBaseAt(40), "Taban her 40 karoda 1 artar.");
            Assert.AreEqual(6, rules.GrowBaseAt(80));
            Assert.Throws<ArgumentOutOfRangeException>(() => new QuestRules(1, chancePercent: 101));
            Assert.Throws<ArgumentOutOfRangeException>(() => new QuestRules(1, growBaseStep: 0));
        }

        [Test]
        public void Chance_Is20Percent_AndEveryOpenQuestMultipliesItBy085()
        {
            var session = new PlacementSession(Source("TNNNNN", "NTNNNN", "NNTNNN", "NNNNNN"), quests: QuestRules.From(GameConfig.Default, 1));
            Assert.AreEqual(0.20, session.Quests.ChanceNow, 1e-9, "Açık görev yokken %20.");

            var always = new PlacementSession(Source("TNNNNN", "NNNNNT", "NNTNNN", "NNNNNN"), quests: Always(decay: 85));
            Assert.AreEqual(1.0, always.Quests.ChanceNow, 1e-9);
            HandQuest(always);
            Assert.AreEqual(PlacementResult.Ok, always.TryPlaceHand(new HexCoord(1, 0)));
            Assert.AreEqual(1, always.Quests.OpenQuests.Count);
            Assert.AreEqual(0.85, always.Quests.ChanceNow, 1e-9, "Bir açık görev: ×0,85.");
            Assert.AreEqual(PlacementResult.Ok, always.TryPlaceHand(new HexCoord(0, 1)));
            Assert.AreEqual(Math.Pow(0.85, always.Quests.OpenCount), always.Quests.ChanceNow, 1e-9,
                "Sabit üst sınır yok; her açık görev ×0,85.");
        }

        [Test]
        public void OnlyTilesWithElementBlocks_GetAQuest()
        {
            var session = new PlacementSession(Source("NNNNNN", "HNNNNN", "NNNNNN"), quests: Always());
            Assert.IsFalse(session.Quests.TryGetHandQuest(out _), "Yalnızca Nötr taşıyan karoya görev gelmez.");
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(new HexCoord(1, 0)));
            Assert.AreEqual(QuestKind.Track, HandQuest(session).Kind, "Yalnız hat taşıyan karoya Hat görevi gelir.");
        }

        [Test]
        public void Target_IsLargestOpenGroupOfThatTypePlusBase_FixedWhenTheTileComesToHand()
        {
            var session = new PlacementSession(Source("TTTNNN", "NTNNNN", "NNNNNN", "NNNNNN"), quests: Always());
            Quest first = HandQuest(session);
            Assert.AreEqual(EdgeType.Triangle, first.Type);
            Assert.AreEqual(QuestKind.Grow, first.Kind);
            Assert.AreEqual(0 + 3 + 3, first.Target, "Haritada Üçgen grubu yokken hedef: kendi bloğu 3 + taban 3 (Ege'nin kararı, 2026-11-17).");
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(new HexCoord(1, 0)));

            Quest second = HandQuest(session);
            Assert.AreEqual(3 + 4, second.Target, "En büyük açık Üçgen grubu 3 + taban 4.");
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(new HexCoord(0, 1)));
            Assert.AreEqual(6, session.Quests.OpenQuests.First(q => q.Id == first.Id).Target, "Hedef sonradan değişmez.");
            Assert.AreEqual(7, session.Quests.OpenQuests.First(q => q.Id == second.Id).Target);
        }

        [Test]
        public void Preview_ShowsTheQuestFinisher_WithoutChangingTheGame()
        {
            // QUEST FINISHER (Ege, 2026-11-18): koymadan önce bu hamlenin görevi bitirdiği bilinir; önizleme hiçbir şeyi değiştirmez.
            var session = new PlacementSession(Source("TNNNNN", "NNNTNN", "NNNNNN", "NNNNNN"), quests: Always(growBase: 1));
            Quest a = HandQuest(session);
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(new HexCoord(1, 0)));
            string before = Describe(session);
            int version = session.Version;

            var finishing = new List<int>();
            Assert.IsTrue(session.TryPreviewPlacement(new HexCoord(2, 0), out PlacementPreview preview, finishing));
            Assert.IsTrue(preview.FinishesQuest);
            Assert.AreEqual(1, preview.QuestsCompleted);
            Assert.AreEqual(GameConfig.DefaultQuestReward, preview.QuestTilesGained);
            CollectionAssert.AreEqual(new[] { a.Id }, finishing);
            StringAssert.StartsWith("Quest finisher! +" + GameConfig.DefaultQuestReward, HudText.PreviewLine(preview));
            Assert.AreEqual(before, Describe(session), "Önizleme görevleri ve desteyi değiştirmez.");
            Assert.AreEqual(version, session.Version);
            Assert.AreEqual(2, session.Map.Count, "Harita eski hâlinde.");
            Assert.IsTrue(HudText.QuestsPanel(session, finishing).Any(r => r.bottleneck && r.text.StartsWith("Grow ")),
                "Bitecek görev panelde ters renkte.");

            finishing.Clear();
            Assert.IsTrue(session.TryPreviewPlacement(new HexCoord(0, 1), out preview, finishing));
            Assert.IsFalse(preview.FinishesQuest, "Uzak hücre görevi bitirmez.");
            Assert.AreEqual(0, finishing.Count);

            // Önizlemeden sonra gerçek hamle aynı sonucu verir.
            MoveReport report = null;
            session.MoveCompleted += r => report = r;
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(new HexCoord(2, 0)));
            Assert.AreEqual(a.Id, report.CompletedQuests.Single().Id);
        }
        [Test]
        public void ReachingTheTarget_CompletesTheQuest_AndAdds5Tiles_ExceedingIsFine()
        {
            var session = new PlacementSession(Source("TNNNNN", "NNNTNN", "NNNNNN", "NNNNNN"), quests: Always(growBase: 1));
            Quest a = HandQuest(session);
            Assert.AreEqual(2, a.Target);
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(new HexCoord(1, 0)));
            Assert.AreEqual(1, QuestBook.Progress(session.Map, session.Quests.OpenQuests[0]), "Görev bloğa bağlandı.");
            Quest b = HandQuest(session);
            Assert.AreEqual(1 + 2, b.Target);
            int left = session.TilesLeft;

            MoveReport report = null;
            session.MoveCompleted += r => report = r;
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(new HexCoord(2, 0))); // Batı Üçgen, (1,0) ile uyumlu
            Assert.AreEqual(1, report.CompletedQuests.Count);
            Assert.AreEqual(a.Id, report.CompletedQuests[0].Id);
            Assert.AreEqual(GameConfig.DefaultQuestReward, report.QuestTilesGained, "Ödül desteye eklenir.");
            Assert.AreEqual(left - 1 + GameConfig.DefaultQuestReward, session.TilesLeft);
            Assert.AreEqual(GameConfig.DefaultQuestReward, session.QuestTilesGained);
            Assert.AreEqual(1, session.Quests.CompletedCount);
            // B'nin görevi (3+) aynı 2'lik gruba bağlı; grup kapandığı için düştü (hedefe ulaşan önce tamamlanır).
            Assert.AreEqual(b.Id, report.DroppedQuests.Single().Id);
            Assert.AreEqual(0, session.Quests.OpenQuests.Count);
        }

        [Test]
        public void ExistingEdges_CountTheMomentTheyJoinTheQuestGroup()
        {
            // Haritada duran 3'lük Üçgen grubu, görevli karonun bloğuna bağlandığı anda sayılır.
            var session = new PlacementSession(Source("NNNNNN", "TTTNNN", "NNNNNT", "NNNNNN"), quests: Always(growBase: 0));
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(new HexCoord(0, -1))); // Nötr, görevsiz
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(new HexCoord(1, 0)));  // 3'lük Üçgen; kendi görevi 0+1 → tamam
            Quest joiner = HandQuest(session);
            Assert.AreEqual(3 + 1, joiner.Target);
            // (0,1)'in Kuzeydoğu kenarı (1,0)'ın Güneybatı Üçgen kenarına bakar: 3 + 1 = 4 ≥ 4.
            MoveReport report = null;
            session.MoveCompleted += r => report = r;
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(new HexCoord(0, 1)));
            Assert.AreEqual(joiner.Id, report.CompletedQuests.Single().Id, "Var olan kenarlar bağlanınca sayıldı.");
        }

        [Test]
        public void Undo_RestoresQuestsAndTheReward_AndRedoingGivesTheSameResult()
        {
            var session = new PlacementSession(Source("TNNNNN", "NNNTNN", "NNNNNN", "NNNNNN"), quests: Always(growBase: 1));
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(new HexCoord(1, 0)));
            string before = Describe(session);
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(new HexCoord(2, 0)));
            string after = Describe(session);
            Assert.AreNotEqual(before, after);
            Assert.IsTrue(session.TryUndo());
            Assert.AreEqual(before, Describe(session), "Görevler, ödül karoları ve eldeki görev geri döner.");
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(new HexCoord(2, 0)));
            Assert.AreEqual(after, Describe(session), "Yeniden koymak aynı sonucu verir (görev üreteci de geri sarılır).");
        }

        [Test]
        public void SentToBottom_TheTileKeepsItsQuest_AndBringsItBack()
        {
            var session = new PlacementSession(Source("TNNNNN", "NNNNNN", "NNNNNN", "NNNNNN"), quests: Always());
            Quest quest = HandQuest(session);
            Assert.IsTrue(session.TrySendHandToBottom());
            Assert.AreEqual(1, session.Quests.WaitingCount, "Görev karoyla destede bekliyor.");
            Assert.AreEqual(1, session.Quests.OpenCount, "Bekleyen görev açık sayılır.");
            string sent = Describe(session);
            Assert.IsTrue(session.TryUndo());
            Assert.AreEqual(quest.Id, HandQuest(session).Id, "Geri alınca görev ele döner.");
            Assert.IsTrue(session.TrySendHandToBottom());
            Assert.AreEqual(sent, Describe(session));

            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(new HexCoord(1, 0)));
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(new HexCoord(0, 1)));
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(new HexCoord(0, -1)));
            Quest back = HandQuest(session);
            Assert.AreEqual(quest.Id, back.Id, "Aynı karo aynı görevle geri gelir.");
            Assert.AreEqual(0 + 4, back.Target, "Hedef geri gelişte yeniden kuruldu (haritada Üçgen grubu yok, taban 4).");
            Assert.AreEqual(0, session.Quests.WaitingCount);
        }

        [Test]
        public void SentToBottom_AReturningQuestGetsANewTarget_FromTheMapAtThatMoment()
        {
            // Ege'nin kararı (2026-11-16): karo geri gelince hedef o anki haritaya göre yeniden kurulur.
            var session = new PlacementSession(Source("NTNNNN", "TTTNNN", "NNNNNN"), quests: Always());
            Quest first = HandQuest(session);
            Assert.AreEqual(4, first.Target);
            Assert.IsTrue(session.TrySendHandToBottom());
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(new HexCoord(1, 0))); // 3'lük açık Üçgen grubu
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(new HexCoord(0, -1)));
            Quest back = HandQuest(session);
            Assert.AreEqual(first.Id, back.Id, "Aynı görev.");
            Assert.AreEqual(3 + 4, back.Target, "Hedef şimdiki haritaya göre: en büyük açık Üçgen 3 + taban 4.");
        }

        [Test]
        public void SentToBottom_ATileWithoutAQuest_DoesNotGetASecondRoll()
        {
            // Ege'nin kararı (2026-11-16): her karo için zar bir kez atılır. Olasılık %0 iken gelen karo gönderilir, sonra
            // olasılık %100'e çıksa da geri gelince görevsiz kalır. Olasılığı değiştirmek için iki ayrı oturum kurmak
            // yerine: %100 ile, ilk karo görevsiz (yalnız Nötr), gönderilip geri gelince yine görevsiz; bir de element
            // karosunu zarsız işaretleyen yolu doğrudan sınarız.
            var session = new PlacementSession(Source("TNNNNN", "NNNNNN", "NNNNNN"), quests: new QuestRules(3, chancePercent: 0));
            Assert.IsFalse(session.Quests.TryGetHandQuest(out _), "%0: görev yok.");
            Assert.IsTrue(session.TrySendHandToBottom());
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(new HexCoord(1, 0)));
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(new HexCoord(0, -1)));
            Assert.AreEqual(T("TNNNNN"), session.Hand, "Gönderilen karo geri geldi.");
            Assert.IsFalse(session.Quests.TryGetHandQuest(out _));

            // Aynı akış %100 ile: ilk gelişte görev aldı, gönderildi, geri geldi; tek görev, ikinci bir görev doğmadı.
            var always = new PlacementSession(Source("TNNNNN", "NNNNNN", "NNNNNN"), quests: Always());
            int id = HandQuest(always).Id;
            Assert.IsTrue(always.TrySendHandToBottom());
            Assert.AreEqual(PlacementResult.Ok, always.TryPlaceHand(new HexCoord(1, 0)));
            Assert.AreEqual(PlacementResult.Ok, always.TryPlaceHand(new HexCoord(0, -1)));
            Assert.AreEqual(id, HandQuest(always).Id, "Geri gelen karo kendi görevini getirdi; yeni zar atılmadı.");
        }

        [Test]
        public void AQuestWhoseGroupClosesShortOfTheTarget_IsDropped_AndNoLongerLowersTheChance()
        {
            // Ege'nin kararı (2026-11-16): grubu hedefe ulaşmadan kapanan görev ceza olmadan düşer.
            var session = new PlacementSession(Source("TNNNNN", "NNNTNN", "NNNNNN"), quests: Always(decay: 85));
            Quest a = HandQuest(session);
            Assert.AreEqual(4, a.Target);
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(new HexCoord(1, 0)));
            MoveReport report = null;
            session.MoveCompleted += r => report = r;
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(new HexCoord(2, 0))); // 2'lik grup kapandı, hedef 4
            Assert.IsTrue(report.DroppedQuests.Any(q => q.Id == a.Id), "Kapanan grubun görevi düştü.");
            Assert.AreEqual(0, report.CompletedQuests.Count);
            Assert.AreEqual(report.DroppedQuests.Count, session.Quests.DroppedCount);
            Assert.AreEqual(0, session.Quests.OpenQuests.Count, "Düşen görev açık sayılmaz, olasılığı düşürmez.");
            Assert.IsFalse(session.Quests.OpenQuests.Any(q => q.Id == a.Id));
            Assert.IsTrue(session.TryUndo());
            Assert.AreEqual(0, session.Quests.DroppedCount, "Geri alınca görev yeniden açık.");
            Assert.IsTrue(session.Quests.OpenQuests.Any(q => q.Id == a.Id));
        }

        [Test]
        public void Target_IgnoresClosedGroups_AndUsesTheBaseAtDrawTime()
        {
            // (1,0) ve (2,0): 2'lik kapalı Üçgen grubu. (0,1): 1'lik açık Üçgen grubu. Taban her karoda +1.
            var rules = new QuestRules(5, chancePercent: 100, decayPercent: 100, growBase: 9, growBaseStep: 1); // + blok 1
            var session = new PlacementSession(Source("TNNNNN", "NNNTNN", "NTNNNN", "TNNNNN", "NNNNNN"), quests: rules);
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(new HexCoord(1, 0)));
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(new HexCoord(2, 0)));
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(new HexCoord(0, 1)));
            Quest quest = HandQuest(session);
            Assert.AreEqual(1 + (10 + 3), quest.Target,
                "Kapalı 2'lik grup sayılmaz; en büyük açık grup 1; taban çekiliş anındaki konan karo sayısıyla (3) arttı.");
        }

        [Test]
        public void TheQuestBlock_IsChosenEvenly_AmongTheTilesBlocks_AndTheChanceMatches()
        {
            int triangles = 0, circles = 0, quests = 0;
            const int runs = 4000;
            for (int seed = 0; seed < runs; seed++)
            {
                var session = new PlacementSession(Source("TNCNNN", "NNNNNN"), quests: new QuestRules(seed));
                if (session.Quests.TryGetHandQuest(out Quest quest))
                {
                    quests++;
                    if (quest.Type == EdgeType.Triangle)
                    {
                        triangles++;
                    }
                    else
                    {
                        circles++;
                    }
                }
            }
            Assert.AreEqual(0.20, quests / (double)runs, 0.025, "Görev oranı yaklaşık %20.");
            Assert.AreEqual(0.5, triangles / (double)quests, 0.1, "İki blok eşit olasılıkla seçilir.");
            Assert.Greater(circles, 0);
        }

        [Test]
        public void Quests_UseTheirOwnRandomStream_TheDeckIsUnchanged_AndTheSameSeedGivesTheSameQuests()
        {
            var plain = new PlacementSession(new TileDeck(11, GameConfig.Default));
            var withQuests = new PlacementSession(new TileDeck(11, GameConfig.Default), quests: QuestRules.From(GameConfig.Default, 11));
            var again = new PlacementSession(new TileDeck(11, GameConfig.Default), quests: QuestRules.From(GameConfig.Default, 11));
            var seen = new List<string>();
            var seenAgain = new List<string>();
            for (int move = 0; move < 30 && plain.HasHand; move++)
            {
                Assert.AreEqual(plain.Hand, withQuests.Hand, "Görevler destenin dizisini kaydırmaz.");
                HexCoord cell = FirstLegal(plain);
                Assert.AreEqual(PlacementResult.Ok, plain.TryPlaceHand(cell));
                Assert.AreEqual(PlacementResult.Ok, withQuests.TryPlaceHand(cell));
                Assert.AreEqual(PlacementResult.Ok, again.TryPlaceHand(cell));
                seen.Add(Describe(withQuests));
                seenAgain.Add(Describe(again));
            }
            CollectionAssert.AreEqual(seen, seenAgain, "Aynı tohum aynı görevler.");
            Assert.Greater(withQuests.Quests.OpenQuests.Count + withQuests.Quests.CompletedCount, 0, "30 karoda görev gelmeli.");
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

        private static string Describe(PlacementSession session)
        {
            QuestBook quests = session.Quests;
            string hand = quests.TryGetHandQuest(out Quest h) ? h.Id + ":" + h.Type + ":" + h.Target + ":" + h.Edge : "-";
            string open = string.Join(",", quests.OpenQuests.Select(q => q.Id + ":" + q.Kind + ":" + q.Target + ":" + q.Anchor + ":"
                + QuestBook.Progress(session.Map, q)));
            return hand + "|" + open + "|" + quests.WaitingCount + "|" + quests.CompletedCount + "|" + session.QuestTilesGained
                + "|" + session.TilesLeft + "|" + session.Map.Count + "|" + (session.HasHand ? session.Hand.PackedKey : -1);
        }

        // ---------- M2-5 Önizleme ----------

        [Test]
        public void Preview_GivesTheNeedsAfterPlacing_WithoutChangingAnything()
        {
            var session = new PlacementSession(Source("TTTNNN", "NNNTNN", "NNNNNN", "NNNNNN"));
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(new HexCoord(1, 0)));
            var preview = new int[4];
            HexMap map = session.Map;
            int groups = map.Groups.GroupCount, blocks = map.Groups.BlockCount, count = map.Count;
            HexCoord[] frontier = map.GetFrontierSorted();
            bool canUndo = session.CanUndo;

            Assert.IsTrue(session.TryPreviewNeeds(new HexCoord(2, 0), preview));
            Assert.AreEqual(groups, map.Groups.GroupCount, "Önizleme grupları değiştirmez.");
            Assert.AreEqual(blocks, map.Groups.BlockCount);
            Assert.AreEqual(count, map.Count);
            CollectionAssert.AreEqual(frontier, map.GetFrontierSorted(), "Sınır değişmez.");
            Assert.AreEqual(canUndo, session.CanUndo, "Geri alma kaydı değişmez.");
            Assert.IsTrue(session.TryUndo(), "Geri alma hâlâ son gerçek hamleyi alır.");
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(new HexCoord(1, 0)));

            Assert.IsTrue(session.TryPreviewNeeds(new HexCoord(2, 0), preview));
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(new HexCoord(2, 0)));
            CollectionAssert.AreEqual(session.NeedValues(), preview, "Önizleme, koyunca olanla aynı.");
        }

        [Test]
        public void Preview_IsFalse_WhereTheTileCannotGo()
        {
            var session = new PlacementSession(Source("HNNNNN", "NNNNNN"));
            var preview = new int[4];
            Assert.IsFalse(session.TryPreviewNeeds(new HexCoord(5, 5), preview), "Komşusuz hücre.");
            Assert.IsFalse(session.TryPreviewNeeds(HexMap.StartCell, preview), "Dolu hücre.");
            Assert.IsFalse(session.TryPreviewNeeds(new HexCoord(-1, 0), preview), "Hat, başlangıç karosunun Nötr kenarına bakar.");
        }

        [Test]
        public void NeedsPanel_ShowsScoreAndNeeds_MarksTheBottleneck_AndThePreviewGain()
        {
            var session = new PlacementSession(Source("TTCNNN", "NNNNNN", "NNNNNN"), quests: Always());
            List<(string text, bool bottleneck)> rows = HudText.NeedsPanel(session, null);
            Assert.AreEqual("Score 0", rows[0].text);
            Assert.AreEqual(("Circle 0", false), rows[1], "Hepsi eşitken darboğaz gösterilmez (gözden geçirme B1).");
            Assert.IsFalse(rows[2].bottleneck || rows[3].bottleneck || rows[4].bottleneck, "Hepsi 0: darboğaz yok.");
            Assert.AreEqual(5, rows.Count, "Görevler artık sağ üstteki ayrı panelde.");
            Assert.IsTrue(HudText.QuestsPanel(session).Any(r => r.text.StartsWith("Hand: Grow ")), "Eldeki görev görünür.");

            var preview = new int[4];
            Assert.IsTrue(session.TryPreviewNeeds(new HexCoord(1, 0), preview));
            rows = HudText.NeedsPanel(session, preview);
            Assert.AreEqual("Circle 0 +1", rows[1].text, "Konarsa Daire 1 artar.");
            Assert.AreEqual("Triangle 0 +2", rows[2].text);
            Assert.AreEqual("Score 0", rows[0].text, "Skor değişmiyorsa artı yazmaz.");

            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(new HexCoord(1, 0)));
            rows = HudText.NeedsPanel(session, null);
            Assert.IsFalse(rows[1].bottleneck, "Daire 1 artık darboğaz değil.");
            Assert.IsTrue(rows[3].bottleneck, "Kare 0 darboğaz.");
            List<(string text, bool bottleneck)> quests = HudText.QuestsPanel(session);
            Assert.IsTrue(quests.Any(r => r.text.StartsWith("Grow ") && r.text.Contains("/")), "Haritadaki görev ilerlemesiyle görünür.");
            foreach ((string text, bool _) in rows.Concat(quests))
            {
                foreach (char c in text)
                {
                    Assert.IsTrue(c == ' ' || Game.View.PixelFont.Supports(c), "Çizimi olmayan harf: '" + c + "'");
                }
            }
        }

        [Test]
        public void QuestsPanel_IsAlwaysThere_WithTitleHandAndEveryOpenQuest()
        {
            // Görevsiz oyun: panel yine görünür (Ege: "hep açık ve görünür olsun").
            var plain = new PlacementSession(Source("TTCNNN", "NNNNNN"));
            List<(string text, bool bottleneck)> rows = HudText.QuestsPanel(plain);
            Assert.AreEqual((HudText.QuestsTitle, true), rows[0], "Başlık ters renkte.");
            Assert.AreEqual((HudText.NoQuestsLine, false), rows[1]);
            Assert.AreEqual(2, rows.Count);

            var session = new PlacementSession(Source("TTCNNN", "NNNNNN", "NNNNNN", "NNNNNN", "NNNNNN"), quests: Always());
            rows = HudText.QuestsPanel(session);
            Assert.AreEqual(HudText.QuestsTitle, rows[0].text);
            Assert.IsTrue(rows[1].text.StartsWith("Hand: "), "Eldeki görev başlığın hemen altında.");
            Assert.IsFalse(rows.Any(r => r.text == HudText.NoQuestsLine), "Elde görev varken boş satırı yazmaz.");
            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(new HexCoord(1, 0)));
            rows = HudText.QuestsPanel(session);
            Assert.AreEqual(session.Quests.OpenQuests.Count, rows.Count(r => r.text.Contains("/") || r.text.StartsWith("Power ") || r.text.StartsWith("Close ")),
                "Haritadaki her açık görev bir satır.");
        }
    }
}
