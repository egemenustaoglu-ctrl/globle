using System.Collections.Generic;
using System.Linq;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Play;
using NUnit.Framework;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>
    /// Görev önizlemesi (Ege, 2026-11-20): karo konmadan önce her açık görevin ilerlemesi ne olur, tamamlanır mı, bozulur mu
    /// (QUEST BREAKER). Önizleme gerçek hamleyle birebir aynı olmalı ve oturumu değiştirmemeli.
    /// </summary>
    public class QuestPreviewTests
    {
        [Test]
        public void Preview_MatchesTheRealMove_ForEveryQuest()
        {
            int grows = 0, completes = 0, breaks = 0;
            for (int seed = 1; seed <= 25; seed++)
            {
                PlacementSession session = PlacementSession.ForGame(GameConfig.Default, seed);
                for (int move = 0; move < 70 && session.HasHand; move++)
                {
                    // Önce bozan bir hamle ara (testin bozmayı da görmesi için), yoksa ilk konabilir hücre.
                    CellCoord chosen = default;
                    bool found = false;
                    foreach (CellCoord cell in session.Map.GetFrontierSorted())
                    {
                        if (session.CheckHand(cell) != PlacementResult.Ok)
                        {
                            continue;
                        }
                        if (!found)
                        {
                            chosen = cell;
                            found = true;
                        }
                        var probe = new List<QuestChange>();
                        Assert.IsTrue(session.TryPreviewPlacement(cell, out PlacementPreview p, null, probe));
                        if (p.BreaksQuest && breaks < 3)
                        {
                            chosen = cell;
                            break;
                        }
                    }
                    if (!found)
                    {
                        break;
                    }
                    var changes = new List<QuestChange>();
                    int version = session.Version;
                    Assert.IsTrue(session.TryPreviewPlacement(chosen, out PlacementPreview preview, null, changes));
                    Assert.AreEqual(version, session.Version, "Önizleme oturumu değiştirmez");

                    MoveReport report = null;
                    void Capture(MoveReport r) => report = r;
                    session.MoveCompleted += Capture;
                    Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(chosen));
                    session.MoveCompleted -= Capture;

                    var completedIds = new HashSet<int>(report.CompletedQuests.Select(q => q.Id));
                    var droppedIds = new HashSet<int>(report.DroppedQuests.Select(q => q.Id));
                    foreach (QuestChange change in changes)
                    {
                        Assert.AreEqual(change.Completes, completedIds.Contains(change.QuestId), "tamamlanma, tohum " + seed);
                        Assert.AreEqual(change.Breaks, droppedIds.Contains(change.QuestId), "bozulma, tohum " + seed);
                        if (!change.Completes && !change.Breaks)
                        {
                            Quest open = session.Quests.OpenQuests.First(q => q.Id == change.QuestId);
                            Assert.AreEqual(change.After, session.Quests.ProgressNow(session.Map, open), "ilerleme, tohum " + seed);
                        }
                        grows += change.Grows && !change.Completes ? 1 : 0;
                        completes += change.Completes ? 1 : 0;
                        breaks += change.Breaks ? 1 : 0;
                    }
                    Assert.AreEqual(changes.Count(c => c.Breaks), preview.QuestsDropped, "QUEST BREAKER sayısı");
                }
            }
            Assert.Greater(grows, 0, "İlerleme artışı görülmedi");
            Assert.Greater(completes, 0, "Tamamlanma görülmedi");
            Assert.Greater(breaks, 0, "Bozulma görülmedi");
        }
    }
}
