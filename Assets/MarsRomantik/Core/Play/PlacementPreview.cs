namespace MarsRomantik.Core.Play
{
    /// <summary>Eldeki karo bir hücreye konsaydı: uyan kenar, dolu komşu kenarı ve kusursuzluktan kazanılacak karo.</summary>
    public readonly struct PlacementPreview
    {
        public PlacementPreview(int matches, int neighbors, int tilesGained)
        {
            Matches = matches;
            Neighbors = neighbors;
            TilesGained = tilesGained;
        }

        /// <summary>Komşusuyla uyan kenar sayısı.</summary>
        public int Matches { get; }

        /// <summary>Komşusu dolu kenar sayısı.</summary>
        public int Neighbors { get; }

        /// <summary>Kusursuz olacak hücrelerin desteye kazandıracağı karo.</summary>
        public int TilesGained { get; }
    }
}