namespace MarsRomantik.Core.Play
{
    /// <summary>
    /// Eldeki karo bir hücreye konsaydı: uyan kenar, dolu komşu kenarı, kusursuzluktan kazanılacak karo ve tamamlanacak
    /// görevler (QUEST FINISHER önizlemesi, Ege 2026-11-18).
    /// </summary>
    public readonly struct PlacementPreview
    {
        public PlacementPreview(int matches, int neighbors, int tilesGained, int questsCompleted = 0, int questTilesGained = 0,
            int points = 0)
        {
            Points = points;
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
    }
}