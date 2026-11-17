namespace MarsRomantik.Core.Play
{
    /// <summary>En yüksek skor kaydı (Backlog M4-3): skor ve o oyunun tohumu. Kayıt yoksa <see cref="HasScore"/> false.</summary>
    public readonly struct HighScore
    {
        public HighScore(int score, int seed)
        {
            Score = score;
            Seed = seed;
            HasScore = true;
        }

        public int Score { get; }
        public int Seed { get; }
        public bool HasScore { get; }

        /// <summary>Skor bu kaydı geçer mi (eşitlik geçmez: ilk ulaşan kalır).</summary>
        public bool IsBeatenBy(int score) => !HasScore || score > Score;
    }

    /// <summary>En yüksek skorun saklandığı yer (Unity tarafı PlayerPrefs; testler bellek).</summary>
    public interface IHighScoreStore
    {
        HighScore Load();
        void Save(HighScore record);
    }

    /// <summary>Bellekte saklama (testler ve simülasyon için).</summary>
    public sealed class MemoryHighScoreStore : IHighScoreStore
    {
        private HighScore _record;
        public HighScore Load() => _record;
        public void Save(HighScore record) => _record = record;
    }

    /// <summary>Oyun sonu sonucu: önceki rekor ve bu oyunun yeni rekor olup olmadığı.</summary>
    public readonly struct HighScoreResult
    {
        public HighScoreResult(HighScore previous, HighScore best, bool isNewBest)
        {
            Previous = previous;
            Best = best;
            IsNewBest = isNewBest;
        }

        public HighScore Previous { get; }
        public HighScore Best { get; }
        public bool IsNewBest { get; }

        /// <summary>Biten oyunu kayda işler; rekor kırıldıysa saklar. Oyunu kaydedip devam etme yoktur (GDD, M4-3).</summary>
        public static HighScoreResult Submit(IHighScoreStore store, int score, int seed)
        {
            if (store == null)
            {
                throw new System.ArgumentNullException(nameof(store));
            }
            HighScore previous = store.Load();
            if (!previous.IsBeatenBy(score))
            {
                return new HighScoreResult(previous, previous, false);
            }
            var best = new HighScore(score, seed);
            store.Save(best);
            return new HighScoreResult(previous, best, true);
        }
    }
}