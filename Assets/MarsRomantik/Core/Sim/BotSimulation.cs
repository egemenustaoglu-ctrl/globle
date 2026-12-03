using System;
using System.Collections.Generic;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;

namespace MarsRomantik.Core.Sim
{
    /// <summary>Simülasyon botunun karar biçimi (Backlog M4-1; denge laboratuvarı).</summary>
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

        /// <summary>
        /// Planlayıcı (denge laboratuvarı): uyumcunun en iyi <see cref="BotSimulation.PlannerLookahead"/> seçeneğini gerçekten
        /// koyup geri alır; desteye en çok karo kazandıranı (kusursuz + görev ödülü), sonra açık görevlerde en çok ilerleyeni,
        /// eşitlikte uyumcunun sırasını seçer. Görevleri kovalayan, kusursuzu önceden gören iyi oyuncunun yakını.
        /// </summary>
        Planner,
    }

    /// <summary>Bir bot oyununun sonucu.</summary>
    public sealed class GameResult
    {
        /// <summary>Görev türü sayısı (QuestKind değerleriyle indekslenir).</summary>
        public const int QuestKinds = 4;

        public int Seed;
        public int Score;
        public bool PlanetFull;        // gezegen tamamen kaplandı (skor bonuslu)
        public int EmptyCells;         // oyun sonunda boş kalan hücre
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
        public int BaseScore;           // gezegen bonusundan önceki skor
        public int ScoreWithoutEnergy;  // aynı haritanın enerji çarpanı %100 (etkisiz) iken skoru
        public double MaxEnergyShare;   // en büyük enerjili grubun enerji fazlasının toplam üretime oranı (eski ölçü)

        // Denge laboratuvarı ölçüleri.
        public int[] QuestSpawned = new int[QuestKinds];   // haritaya çıkan görev (bayraklar dahil)
        public int[] QuestCompleted = new int[QuestKinds];
        public int[] QuestDropped = new int[QuestKinds];
        public int[] QuestOpenAtEnd = new int[QuestKinds];
        public int[] QuestInstant = new int[QuestKinds];   // haritaya çıktığı hamlede tamamlanan
        public long[] QuestTurns = new long[QuestKinds];   // tamamlananların çıkıştan tamamlanmaya hamle toplamı
        public int[] QuestStale = new int[QuestKinds];     // oyun sonunda en az StaleTurns hamledir açık olan
        public int EnergyConverted;    // enerjili gruba konduğu için Büyütme'ye dönen Enerji görevi (Büyütme olarak sayılır)

        // Evre (tempo) ölçüleri: evre, hamleden önce konmuş karo sayısına göre (Phases).
        /// <summary>Evrelerin alt sınırları (konmuş karo): Açılış 0–9, Erken 10–24, Orta 25–49, Geç 50–79, Uzun 80+.</summary>
        public static readonly int[] PhaseStarts = { 0, 10, 25, 50, 80 };
        public const int Phases = 5;
        public const int Outcomes = 4; // 0 tamamlandı, 1 düştü, 2 uzun süre açık kaldı, 3 oyun sonunda açık (2 dahil)
        public int[] PhaseMoves = new int[Phases];
        public long[] PhaseCandidates = new long[Phases];   // konabilecek (hücre, dönüş) seçenekleri toplamı
        public long[] PhaseFrontier = new long[Phases];
        public long[] PhaseBlocked = new long[Phases];
        public long[] PhaseScoreGain = new long[Phases];    // hamlelerin skor artışı toplamı
        public long[] PhaseTilesGained = new long[Phases];  // kusursuz + görevden kazanılan karo
        public int[] QuestByPhase = new int[Phases * QuestKinds * Outcomes]; // doğduğu evreye göre görev sonucu

        public static int PhaseOf(int placedBefore)
        {
            for (int p = Phases - 1; p > 0; p--)
            {
                if (placedBefore >= PhaseStarts[p]) return p;
            }
            return 0;
        }

        public static int QuestIndex(int phase, int kind, int outcome) => (phase * QuestKinds + kind) * Outcomes + outcome;
        public int TilesFromPerfect;   // kusursuzdan desteye eklenen karo
        public int TilesFromQuests;    // görevlerden desteye eklenen karo
        public int Sends;              // alta gönderme (ücretsiz + ücretli)
        public int PaidSends;          // bedelli alta gönderme
        public int[] StartingNeedEdges = new int[ScoreRules.Needs.Count]; // başlangıç destesinde ihtiyaç tipi başına kenar
        public int StartingBoltEdges;
        public int StartingTrackEdges;
        public int StartingNeutralEdges;
        public int MinNeedValue;       // oyun sonunda en düşük ihtiyaç (= skor)
        public int MaxNeedValue;       // oyun sonunda en yüksek ihtiyaç
    }

    /// <summary>
    /// Bot simülasyonu (Backlog M4-1): sahne açmadan, çekirdek üzerinde tam oyunlar oynar. Her oyun kendi tohumlu
    /// destesi ve görev üreteciyle oynanır; botun rastgeleliği de tohumludur, aynı ayarlar aynı sonucu verir. Oyunlar
    /// birbirinden bağımsızdır, paralel oynanabilir (çekirdekte paylaşılan değişken durum yok; ScoreRules tamponları
    /// iş parçacığına özel).
    /// <para>
    /// Hamle: bot, eldeki karonun beş dönüşü × bütün sınır hücreleri içinden konabilenleri değerlendirir. Hiçbiri yoksa
    /// karo "konamayan" sayılır ve alta gönderilir; gönderilemiyorsa oyun biter.
    /// </para>
    /// </summary>
    public static class BotSimulation
    {
        /// <summary>Planlayıcının koyup geri alarak denediği seçenek sayısı.</summary>
        public const int PlannerLookahead = int.MaxValue; // hepsi (konsey: uyum sıralaması görevli hamleleri elemesin)

        /// <summary>Oyun sonunda bu kadar hamledir açık olan görev başarısız sayılır (yeni doğanlar süre yetmediği için sayılmaz).</summary>
        public const int StaleTurns = 20;

        /// <summary>Bir oyunu baştan sona oynar.</summary>
        public static GameResult Play(BotKind bot, int seed, GameConfig config) => Play(bot, seed, config, null);

        /// <summary>
        /// Verilen oturumda oynar (null ise <paramref name="config"/> ve <paramref name="seed"/> ile yeni oturum): testler
        /// oyunun kendi oturumunu bota oynatıp görünümün ve ilerlemenin tepkisini denetler.
        /// </summary>
        public static GameResult Play(BotKind bot, int seed, GameConfig config, PlacementSession existing)
        {
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }
            PlacementSession session = existing ?? PlacementSession.ForGame(config, seed);
            var random = new Random(seed ^ 0x5BD1E995);
            var result = new GameResult { Seed = seed };
            CountStartingDeck(seed, config, result);
            var needs = new int[ScoreRules.Needs.Count];
            var candidates = new List<(CellCoord cell, int rotation)>();
            var ranked = new List<(long key, CellCoord cell, int rotation)>();
            var appeared = new Dictionary<int, int>(); // görev kimliği → haritaya çıktığı hamle
            bool evaluating = false; // planlayıcı koyup geri alırken olaylar sayılmaz

            session.MoveCompleted += report =>
            {
                if (evaluating)
                {
                    return;
                }
                result.TilesFromPerfect += report.TilesGained;
                result.TilesFromQuests += report.QuestTilesGained;
                foreach (Quest quest in report.CompletedQuests)
                {
                    result.QuestsCompleted++;
                    if (quest.Kind == QuestKind.Track)
                    {
                        result.TrackQuestsCompleted++;
                    }
                    int kind = (int)quest.Kind;
                    result.QuestCompleted[kind]++;
                    int start = appeared.TryGetValue(quest.Id, out int at) ? at : result.Placed;
                    result.QuestTurns[kind] += result.Placed - start;
                    if (start == result.Placed)
                    {
                        result.QuestInstant[kind]++;
                    }
                    result.QuestByPhase[GameResult.QuestIndex(GameResult.PhaseOf(start), kind, 0)]++;
                    Count(appeared, quest, result.Placed, result);
                }
                foreach (Quest quest in report.DroppedQuests)
                {
                    if (quest.Kind == QuestKind.Track)
                    {
                        result.TrackQuestsDropped++;
                    }
                    result.QuestDropped[(int)quest.Kind]++;
                    int born = appeared.TryGetValue(quest.Id, out int when) ? when : result.Placed;
                    result.QuestByPhase[GameResult.QuestIndex(GameResult.PhaseOf(born), (int)quest.Kind, 1)]++;
                    Count(appeared, quest, result.Placed, result);
                }
            };

            int guard = 0;
            while (session.HasHand && !session.IsOver && guard++ < 10000)
            {
                result.Moves++;
                candidates.Clear();
                CellCoord[] frontier = session.Map.GetFrontierSorted();
                var fits = new bool[frontier.Length];
                result.FrontierCellChecks += frontier.Length;
                for (int rotation = 0; rotation < CellEdges.Count; rotation++)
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
                int phase = GameResult.PhaseOf(session.PlacedCount);
                result.PhaseMoves[phase]++;
                result.PhaseCandidates[phase] += candidates.Count;
                result.PhaseFrontier[phase] += frontier.Length;
                foreach (bool fit in fits)
                {
                    if (!fit)
                    {
                        result.BlockedCellChecks++;
                        result.PhaseBlocked[phase]++;
                    }
                }

                if (candidates.Count == 0)
                {
                    result.Unplaceable++;
                    bool paid = session.SendCost > 0;
                    if (session.TrySendHandToBottom())
                    {
                        result.Sends++;
                        result.PaidSends += paid ? 1 : 0;
                    }
                    else
                    {
                        session.EndGame();
                    }
                    continue;
                }

                (CellCoord cell, int rotation) choice;
                Quest handQuest = default;
                switch (bot)
                {
                    case BotKind.Random:
                        choice = candidates[random.Next(candidates.Count)];
                        break;
                    case BotKind.Planner:
                        Rank(session, candidates, session.EnergyPercent, needs, random, true, ranked);
                        choice = Plan(session, ranked, ref evaluating);
                        break;
                    default:
                        Rank(session, candidates, bot == BotKind.GreedyNoEnergy ? 100 : session.EnergyPercent, needs, random,
                            bot == BotKind.Matcher, ranked);
                        choice = (ranked[0].cell, ranked[0].rotation);
                        break;
                }
                Turn(session, choice.rotation);
                result.Placed = session.PlacedCount; // olay işleyicisi için: bu hamlenin sırası
                bool hasHandQuest = session.Quests != null && session.Quests.TryGetHandQuest(out handQuest);
                if (hasHandQuest && !appeared.ContainsKey(handQuest.Id))
                {
                    appeared.Add(handQuest.Id, session.PlacedCount);
                }
                int scoreBefore = session.Score;
                int gainedBefore = session.TilesGained + session.QuestTilesGained;
                if (session.TryPlaceHand(choice.cell) != PlacementResult.Ok)
                {
                    throw new InvalidOperationException("Bot geçerli sanılan bir hamleyi yapamadı: " + choice.cell);
                }
                result.PhaseScoreGain[phase] += session.Score - scoreBefore;
                result.PhaseTilesGained[phase] += session.TilesGained + session.QuestTilesGained - gainedBefore;
                if (hasHandQuest && handQuest.Kind == QuestKind.Energy)
                {
                    foreach (Quest open in session.Quests.OpenQuests)
                    {
                        if (open.Id == handQuest.Id && open.Kind == QuestKind.Grow)
                        {
                            result.EnergyConverted++;
                        }
                    }
                }
                // Bu hamlede doğan bayraklar (açık kalanlar) haritaya şimdi çıktı.
                NoteNewOpen(session, appeared, session.PlacedCount - 1);
            }

            Summarize(session, result, appeared);
            return result;
        }

        // Her görev bir kez sayılır: haritaya çıkan (doğan) görev.
        private static void Count(Dictionary<int, int> appeared, Quest quest, int move, GameResult result)
        {
            if (!appeared.ContainsKey(quest.Id))
            {
                appeared.Add(quest.Id, move); // aynı hamlede doğup tamamlanan bayrak
            }
        }

        private static void NoteNewOpen(PlacementSession session, Dictionary<int, int> appeared, int move)
        {
            if (session.Quests == null)
            {
                return;
            }
            foreach (Quest quest in session.Quests.OpenQuests)
            {
                if (!appeared.ContainsKey(quest.Id))
                {
                    appeared.Add(quest.Id, move);
                }
            }
        }

        private static void Turn(PlacementSession session, int rotation)
        {
            while (session.HandRotation != rotation)
            {
                session.RotateHandClockwise();
            }
        }

        // Başlangıç destesinin kenar dağılımı (aynı tohum aynı desteyi verir): şansın ölçüsü.
        private static void CountStartingDeck(int seed, GameConfig config, GameResult result)
        {
            var deck = new TileDeck(seed, config);
            for (int i = 0; deck.TryPeek(i, out Tile tile); i++)
            {
                for (int e = 0; e < CellEdges.Count; e++)
                {
                    EdgeType type = tile[(CellEdge)e];
                    int need = IndexOfNeed(type);
                    if (need >= 0) result.StartingNeedEdges[need]++;
                    else if (type == EdgeType.Bolt) result.StartingBoltEdges++;
                    else if (type == EdgeType.Track) result.StartingTrackEdges++;
                    else result.StartingNeutralEdges++;
                }
            }
        }

        private static int IndexOfNeed(EdgeType type)
        {
            for (int i = 0; i < ScoreRules.Needs.Count; i++)
            {
                if (ScoreRules.Needs[i] == type)
                {
                    return i;
                }
            }
            return -1;
        }

        // Planlayıcı: sıralamanın başındaki seçenekleri koyup geri alır, en çok karo kazandıranı seçer. Deste boşken
        // (koymak oyunu bitirebilir, bitmiş oyun geri alınamaz) denemez.
        private static (CellCoord, int) Plan(PlacementSession session, List<(long key, CellCoord cell, int rotation)> ranked,
            ref bool evaluating)
        {
            (CellCoord, int) best = (ranked[0].cell, ranked[0].rotation);
            if (session.DeckRemaining == 0 || session.Map.EmptyCount <= 1)
            {
                return best; // son karo ya da son hücre: deneme oyunu bitirir, geri alınamaz
            }
            long bestValue = long.MinValue;
            int tries = Math.Min(PlannerLookahead, ranked.Count);
            var progressBefore = new Dictionary<int, int>();
            if (session.Quests != null)
            {
                foreach (Quest quest in session.Quests.OpenQuests)
                {
                    progressBefore[quest.Id] = session.Quests.ProgressNow(session.Map, quest);
                }
            }
            for (int i = 0; i < tries; i++)
            {
                Turn(session, ranked[i].rotation);
                int before = session.TilesGained + session.QuestTilesGained;
                evaluating = true;
                try
                {
                    if (session.TryPlaceHand(ranked[i].cell) != PlacementResult.Ok)
                    {
                        continue;
                    }
                    int gain = session.TilesGained + session.QuestTilesGained - before;
                    long progress = QuestProgress(session, progressBefore);
                    if (!session.TryUndo())
                    {
                        throw new InvalidOperationException("Planlayıcı denemesi geri alınamadı.");
                    }
                    // Önce kazanılan karo, sonra görev ilerlemesi, sonra uyumcunun sırası (önce gelen önde).
                    long value = gain * 1_000_000L + progress * 100L + (tries - i);
                    if (value > bestValue)
                    {
                        bestValue = value;
                        best = (ranked[i].cell, ranked[i].rotation);
                    }
                }
                finally
                {
                    evaluating = false;
                }
            }
            return best;
        }

        // Açık görevlerde (hamleden önce açık olup hâlâ açık olanlar) ilerleme: Büyütme ve Hat hedefe yaklaşan kenar/karo,
        // Enerji enerjilenme (5), Kapatma azalan açık kenar.
        private static long QuestProgress(PlacementSession session, Dictionary<int, int> before)
        {
            long progress = 0;
            if (session.Quests == null)
            {
                return 0;
            }
            foreach (Quest quest in session.Quests.OpenQuests)
            {
                if (!before.TryGetValue(quest.Id, out int was))
                {
                    continue;
                }
                int now = session.Quests.ProgressNow(session.Map, quest);
                switch (quest.Kind)
                {
                    case QuestKind.Grow:
                    case QuestKind.Track:
                        progress += Math.Max(0, Math.Min(now, quest.Target) - Math.Min(was, quest.Target));
                        break;
                    case QuestKind.Energy:
                        progress += now > was ? 5 : 0;
                        break;
                    case QuestKind.Close:
                        progress += Math.Max(0, was - now);
                        break;
                }
            }
            return progress;
        }

        // Seçenekleri anahtarına göre sıralar (büyük önce; eşitlikte tohumlu rastgele sıra).
        private static void Rank(PlacementSession session, List<(CellCoord cell, int rotation)> candidates,
            int energyPercent, int[] needs, Random random, bool matchFirst, List<(long key, CellCoord cell, int rotation)> into)
        {
            into.Clear();
            var fits = new EdgeFit[CellEdges.Count];
            Tile hand = session.Hand;
            int handRotation = session.HandRotation;
            var order = new List<(long key, int tie, CellCoord cell, int rotation)>(candidates.Count);
            foreach ((CellCoord cell, int rotation) in candidates)
            {
                Tile tile = hand.RotatedClockwise((rotation - handRotation + CellEdges.Count) % CellEdges.Count);
                if (!ScoreRules.TryPreviewNeeds(session.Map, cell, tile, energyPercent, needs))
                {
                    continue;
                }
                long sum = 0;
                foreach (int value in needs)
                {
                    sum += value;
                }
                // Kural sürümü 11'den beri skor puandır: açgözlü bot önce hamlenin kenar puanını (karo, uyan ve değen
                // kenarlar) arar, eşitlikte dengeli ihtiyaçları (görevler onları kullanır).
                session.Map.GetEdgeFits(cell, tile, fits);
                int matches = 0;
                int edgePoints = ScoreRules.TilePoints;
                for (int i = 0; i < fits.Length; i++)
                {
                    if (fits[i] == EdgeFit.Match)
                    {
                        matches++;
                        edgePoints += tile[(CellEdge)i] == EdgeType.Neutral ? ScoreRules.TouchPoints : ScoreRules.MatchPoints;
                    }
                    else if (fits[i] != EdgeFit.Open)
                    {
                        edgePoints += ScoreRules.TouchPoints;
                    }
                }
                long key = edgePoints * 1_000_000_000L + (long)ScoreRules.Min(needs) * 1_000L + sum;
                if (matchFirst)
                {
                    key += matches * 1_000_000_000_000L;
                }
                order.Add((key, random.Next(), cell, rotation));
            }
            if (order.Count == 0)
            {
                order.Add((0, 0, candidates[0].cell, candidates[0].rotation));
            }
            order.Sort((a, b) => a.key != b.key ? b.key.CompareTo(a.key) : a.tie.CompareTo(b.tie));
            foreach (var item in order)
            {
                into.Add((item.key, item.cell, item.rotation));
            }
        }

        private static void Summarize(PlacementSession session, GameResult result, Dictionary<int, int> appeared)
        {
            result.Score = session.Score;
            result.Placed = session.PlacedCount;
            result.Perfect = session.PerfectCount;
            result.BaseScore = session.BaseScore;
            result.PlanetFull = session.Map.IsFull;
            result.EmptyCells = session.Map.EmptyCount;
            int[] values = session.NeedValues();
            int min = ScoreRules.Min(values);
            result.MinNeedValue = min;
            foreach (int value in values)
            {
                result.MaxNeedValue = Math.Max(result.MaxNeedValue, value);
            }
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
            // Kural sürümü 11: enerji puana girmez (yalnızca ihtiyaç göstergesine); skor enerjisiz de aynıdır.
            result.ScoreWithoutEnergy = result.Score;
            if (session.Quests != null)
            {
                foreach (Quest quest in session.Quests.OpenQuests)
                {
                    if (quest.Kind == QuestKind.Track)
                    {
                        result.TrackQuestsOpenAtEnd++; // oyun sonunda açık kaldı
                    }
                    result.QuestOpenAtEnd[(int)quest.Kind]++;
                    if (!appeared.ContainsKey(quest.Id))
                    {
                        appeared.Add(quest.Id, result.Placed);
                    }
                    int born = GameResult.PhaseOf(appeared[quest.Id]);
                    result.QuestByPhase[GameResult.QuestIndex(born, (int)quest.Kind, 3)]++;
                    if (result.Placed - appeared[quest.Id] >= StaleTurns)
                    {
                        result.QuestStale[(int)quest.Kind]++;
                        result.QuestByPhase[GameResult.QuestIndex(born, (int)quest.Kind, 2)]++;
                    }
                }
            }
            for (int k = 0; k < GameResult.QuestKinds; k++)
            {
                result.QuestSpawned[k] = result.QuestCompleted[k] + result.QuestDropped[k] + result.QuestOpenAtEnd[k];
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
