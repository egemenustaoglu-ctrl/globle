namespace MarsRomantik.Core.Play
{
    /// <summary>
    /// Eldeki karo bir hücreye konsaydı: uyan kenar, dolu komşu kenarı, kusursuzluktan kazanılacak karo ve tamamlanacak
    /// görevler (QUEST FINISHER önizlemesi, Ege 2026-11-18).
    /// </summary>
    public readonly struct PlacementPreview
    {
        public PlacementPreview(int matches, int neighbors, int tilesGained, int questsCompleted = 0, int questTilesGained = 0,
            int points = 0, int questsDropped = 0)
        {
            Points = points;
            QuestsDropped = questsDropped;
            Matches = matches;
            Neighbors = neighbors;
            TilesGained = tilesGained;
            QuestsCompleted = questsCompleted;
            QuestTilesGained = questTilesGained;
        }

        /// <summary>Hamlenin kazandıracağı puan (yerleştirme, kenarlar, kusursuz hücreler ve görevler).</summary>
        public int Points { get; }

        /// <summary>Komşusuyla uyan kenar sayısı.</summary>
        public int Matches { get; }

        /// <summary>Komşusu dolu kenar sayısı.</summary>
        public int Neighbors { get; }

        /// <summary>Kusursuz olacak hücrelerin desteye kazandıracağı karo.</summary>
        public int TilesGained { get; }

        /// <summary>Bu hamleyle tamamlanacak görev sayısı.</summary>
        public int QuestsCompleted { get; }

        /// <summary>Tamamlanacak görevlerin desteye kazandıracağı karo.</summary>
        public int QuestTilesGained { get; }

        /// <summary>Hamle en az bir görevi bitiriyor mu.</summary>
        public bool FinishesQuest => QuestsCompleted > 0;

        /// <summary>Bu hamleyle bozulacak (hedefe ulaşmadan kapanıp düşecek) görev sayısı (QUEST BREAKER, Ege 2026-11-20).</summary>
        public int QuestsDropped { get; }

        /// <summary>Hamle en az bir görevi bozuyor mu.</summary>
        public bool BreaksQuest => QuestsDropped > 0;
    }

    /// <summary>
    /// Bir açık görevin hamle önizlemesindeki değişimi (Ege, 2026-11-20): karo konsaydı ilerlemesi ne olurdu, tamamlanır mı,
    /// bozulur mu. Arayüz görevin rozetinde artışı ve bozulmayı gösterir.
    /// </summary>
    public readonly struct QuestChange
    {
        public QuestChange(int questId, int before, int after, bool completes, bool breaks)
        {
            QuestId = questId;
            Before = before;
            After = after;
            Completes = completes;
            Breaks = breaks;
        }

        public int QuestId { get; }

        /// <summary>Hamleden önceki ilerleme.</summary>
        public int Before { get; }

        /// <summary>Hamleden sonraki ilerleme.</summary>
        public int After { get; }

        /// <summary>Hamle görevi tamamlar.</summary>
        public bool Completes { get; }

        /// <summary>Hamle görevi bozar (hedefe ulaşmadan kapanır).</summary>
        public bool Breaks { get; }

        /// <summary>İlerleme artıyor mu (Büyüt ve Hat).</summary>
        public bool Grows => After > Before;
    }
}