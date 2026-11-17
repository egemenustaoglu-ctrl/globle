using System;
using System.Collections.Generic;
using MarsRomantik.Core.Hex;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;

namespace MarsRomantik.Core.Sim
{
    /// <summary>Simülasyon botunun karar biçimi (Backlog M4-1).</summary>
    public enum BotKind
    {
        /// <summary>Konabilecek (hücre, dönüş) çiftlerinden rastgele biri.</summary>
        Random,

        /// <summary>Skoru (en düşük ihtiyaç) en çok artıran yerleştirme; eşitlikte ihtiyaçların toplamı.</summary>
        Greedy,

        /// <summary>Açgözlü, ama kararında elektriği yok sayar (enerji çarpanı %100 ile, yani etkisiz değerlendirir).</summary>
        GreedyNoEnergy,

        /// <summary>
        /// Uyumcu: önce en çok uyumlu (Match) kenarı olan yerleştirme (kusursuz ve uyum arayan oyuncu), eşitlikte açgözlü.
        /// </summary>
        Matcher,
    }

    /// <summary>Bir bot oyununun sonucu.</summary>
    public sealed class GameResult
    {
        public int Seed;
        public int Score;
        public int Placed;
        public int Perfect;
        public int QuestsCompleted;
        public int TrackQuestsCompleted;
        public int TrackQuestsDropped;  // hattı kapandığı için düşen
        public int TrackQuestsOpenAtEnd; // oyun sonunda haritada açık kalan
        public int Bottleneck;        // en düşük ihtiyacın sırası (ScoreRules.Needs); eşitlikte ilki
        public int NeedGroups;
        public int EnergizedNeedGroups;
        public long BlockedCellChecks; // hamle başına: hiçbir dönüşte konamayan sınır hücresi sayılarının toplamı
        public int Moves;              // karar verilen hamle (çekilen karo) sayısı
        public int Unplaceable;        // hiçbir yere hiçbir dönüşle konamayan karo
        public long FrontierCellChecks; // hamle başına sınır hücresi sayılarının toplamı
        public double[] BottleneckShare = new double[ScoreRules.Needs.Count]; // eşit en düşükler arasında paylaştırılır
        public int ScoreWithoutEnergy;  // aynı haritanın enerji çarpanı %100 (etkisiz) iken skoru
        public double MaxEnergyShare;   // en büyük enerjili grubun enerji fazlasının toplam üretime oranı (eski ölçü)
    }

    /// <summary>
    /// Bot simülasyonu (Backlog M4-1): sahne açmadan, çekirdek üzerinde tam oyunlar oynar. Her oyun kendi tohumlu
    /// destesi ve görev üreteciyle oynanır; botun rastgeleliği de tohumludur, aynı ayarlar aynı sonucu verir.
    /// <para>
    /// Hamle: bot, eldeki karonun altı dönüşü × bütün sınır hücreleri içinden konabilenleri değerlendirir. Hiçbiri yoksa
    /// karo "konamayan" sayılır ve alta gönderilir; gönderilemiyorsa oyun biter.
    /// </para>
    /// </summary>
    public static class BotSimulation
    {
        /// <summary>Bir oyunu baştan sona oynar.</summary>
        public static GameResult Play(BotKind bot, int seed, GameConfig config)
        {
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }
            var session = new PlacementSession(new TileDeck(seed, config), config.FreeSends, config.EnergyPercent,
                QuestRules.From(config, seed));
            var random = new Random(seed ^ 0x5BD1E995);
            var result = new GameResult { Seed = seed };
            var needs = new int[ScoreRules.Needs.Count];
            var candidates = new List<(HexCoord cell, int rotation)>();

            session.MoveCompleted += report =>
            {
                foreach (Quest quest in report.CompletedQuests)
                {
                    result.QuestsCompleted++;
                    if (quest.Kind == QuestKind.Track)
                    {
                        result.TrackQuestsCompleted++;
                    }
                }
                foreach (Quest quest in report.DroppedQuests)
                {
                    if (quest.Kind == QuestKind.Track)
                    {
                        result.TrackQuestsDropped++;
                    }
                }
            };

            int guard = 0;
            while (session.HasHand && !session.IsOver && guard++ < 10000)
            {
                result.Moves++;
                candidates.Clear();
                HexCoord[] frontier = session.Map.GetFrontierSorted();
                var fits = new bool[frontier.Length];
                result.FrontierCellChecks += frontier.Length;
                for (int rotation = 0; rotation < HexDirections.Count; rotation++)
                {
                    for (int i = 0; i < frontier.Length; i++)
                    {
                        if (session.CheckHand(frontier[i]) == PlacementResult.Ok)
                        {
                            candidates.Add((frontier[i], session.HandRotation));
                            fits[i] = true;
                        }
                    }
                    session.RotateHandClockwise();
                }
                foreach (bool fit in fits)
                {
                    if (!fit)
                    {
                        result.BlockedCellChecks++;
                    }
                }

                if (candidates.Count == 0)
                {
                    result.Unplaceable++;
                    if (!session.TrySendHandToBottom())
                    {
                        session.EndGame();
                    }
                    continue;
                }

                (HexCoord cell, int rotation) choice = bot == BotKind.Random
                    ? candidates[random.Next(candidates.Count)]
                    : Best(session, candidates, bot == BotKind.GreedyNoEnergy ? 100 : session.EnergyPercent, needs, random,
                        bot == BotKind.Matcher);
                while (session.HandRotation != choice.rotation)
                {
                    session.RotateHandClockwise();
                }
                if (session.TryPlaceHand(choice.cell) != PlacementResult.Ok)
                {
                    throw new InvalidOperationException("Bot geçerli sanılan bir hamleyi yapamadı: " + choice.cell);
                }
            }

            Summarize(session, result);
            return result;
        }

        private static (HexCoord, int) Best(PlacementSession session, List<(HexCoord cell, int rotation)> candidates,
            int energyPercent, int[] needs, Random random, bool matchFirst)
        {
            var fits = new EdgeFit[HexDirections.Count];
            (HexCoord, int) best = candidates[0];
            long bestKey = long.MinValue;
            int ties = 0;
            Tile hand = session.Hand;
            int handRotation = session.HandRotation;
            foreach ((HexCoord cell, int rotation) in candidates)
            {
                Tile tile = hand.RotatedClockwise((rotation - handRotation + HexDirections.Count) % HexDirections.Count);
                if (!ScoreRules.TryPreviewNeeds(session.Map, cell, tile, energyPercent, needs))
                {
                    continue;
                }
                long sum = 0;
                foreach (int value in needs)
                {
                    sum += value;
                }
                long key = (long)ScoreRules.Min(needs) * 1_000_000L + sum;
                if (matchFirst)
                {
                    session.Map.GetEdgeFits(cell, tile, fits);
                    int matches = 0;
                    foreach (EdgeFit fit in fits)
                    {
                        matches += fit == EdgeFit.Match ? 1 : 0;
                    }
                    key += matches * 1_000_000_000_000L;
                }
                if (key > bestKey)
                {
                    bestKey = key;
                    best = (cell, rotation);
                    ties = 1;
                }
                else if (key == bestKey && random.Next(++ties) == 0)
                {
                    best = (cell, rotation); // eşitlikte tohumlu rastgele (rezervuar örneklemesi)
                }
            }
            return best;
        }

        private static void Summarize(PlacementSession session, GameResult result)
        {
            result.Score = session.Score;
            result.Placed = session.PlacedCount;
            result.Perfect = session.PerfectCount;
            int[] values = session.NeedValues();
            int min = ScoreRules.Min(values);
            result.Bottleneck = Array.IndexOf(values, min);
            int tied = 0;
            foreach (int value in values)
            {
                tied += value == min ? 1 : 0;
            }
            for (int i = 0; i < values.Length; i++)
            {
                result.BottleneckShare[i] = values[i] == min ? 1.0 / tied : 0.0;
            }
            result.ScoreWithoutEnergy = ScoreRules.Score(session.Map, 100);
            if (session.Quests != null)
            {
                foreach (Quest quest in session.Quests.OpenQuests)
                {
                    if (quest.Kind == QuestKind.Track)
                    {
                        result.TrackQuestsOpenAtEnd++; // oyun sonunda açık kaldı
                    }
                }
            }

            long total = 0;
            long largestBonus = 0;
            foreach (ElementGroup group in session.Map.Groups.GetGroups())
            {
                if (!EdgeTypes.IsNeed(group.Type))
                {
                    continue;
                }
                result.NeedGroups++;
                long production = ScoreRules.GroupProductionPercent(group, session.EnergyPercent);
                total += production;
                if (group.IsEnergized)
                {
                    result.EnergizedNeedGroups++;
                    largestBonus = Math.Max(largestBonus, production - ScoreRules.GroupProductionPercent(group, 100));
                }
            }
            result.MaxEnergyShare = total > 0 ? (double)largestBonus / total : 0.0;
        }
    }
}
