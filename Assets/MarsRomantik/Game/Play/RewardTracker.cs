using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Play;

namespace MarsRomantik.Game.Play
{
    /// <summary>Bir hamlenin küçük ödülleri: puan, eşleşen kenar, temiz seri, gezegen eşiği, yeni rekor.</summary>
    public readonly struct RewardEvent
    {
        public RewardEvent(CellCoord cell, int points, int matches, int streak, bool perfect, int milestonePercent, bool newBest)
        {
            Cell = cell;
            Points = points;
            Matches = matches;
            Streak = streak;
            Perfect = perfect;
            MilestonePercent = milestonePercent;
            NewBest = newBest;
        }

        public CellCoord Cell { get; }

        /// <summary>Hamlenin kazandırdığı puan.</summary>
        public int Points { get; }

        /// <summary>Komşusuyla aynı tipte olan kenar sayısı (0–5).</summary>
        public int Matches { get; }

        /// <summary>Art arda temiz yerleştirme sayısı (bu hamle temiz değilse 0).</summary>
        public int Streak { get; }

        /// <summary>Hamle kusursuz bir karo çıkardı (desteye karo).</summary>
        public bool Perfect { get; }

        /// <summary>Bu hamleyle geçilen gezegen eşiği (25, 50, 75); yoksa 0.</summary>
        public int MilestonePercent { get; }

        /// <summary>Bu hamleyle oyun içinde önceki en yüksek skor geçildi (oyunda bir kez).</summary>
        public bool NewBest { get; }

        /// <summary>Seri sesi çalınacak kadar uzun mu.</summary>
        public bool ShowsStreak => Streak >= RewardTracker.StreakFrom;
    }

    /// <summary>
    /// Oyun cilası (Ege, 2026-11-25: "efekt, ses, ödül"): hamleleri izler ve küçük ödül anlarını bulur. Puan ve kuralları
    /// değiştirmez; yalnızca görünüm ve ses bunlarla kutlar.
    /// <list type="bullet">
    /// <item>Temiz yerleştirme: en az iki kenar eşleşir, hiçbiri uymaz değil. Art arda temizler seri yapar.</item>
    /// <item>Gezegen eşikleri: kaplanan hücre %25, %50, %75'i geçince bir kez.</item>
    /// <item>Yeni rekor: skor oyunun başındaki en yüksek skoru geçince bir kez (önceki rekor yoksa hiç).</item>
    /// </list>
    /// </summary>
    public sealed class RewardTracker
    {
        /// <summary>Seri bu uzunluktan başlayarak kutlanır.</summary>
        public const int StreakFrom = 3;

        /// <summary>Temiz sayılmak için gereken en az eşleşen kenar.</summary>
        public const int CleanMatches = 2;

        public static readonly int[] MilestonePercents = { 25, 50, 75 };

        private readonly EdgeFit[] _fits = new EdgeFit[CellEdges.Count];
        private int _streak;
        private int _milestonesPassed;
        private bool _bestBeaten;

        public int Streak => _streak;

        /// <summary>Yeni oyun: her şey sıfırlanır.</summary>
        public void Reset()
        {
            _streak = 0;
            _milestonesPassed = 0;
            _bestBeaten = false;
        }

        /// <summary>Geri alındı: seri biter (geçilen eşik ve rekor yeniden kutlanmaz).</summary>
        public void OnUndone() => _streak = 0;

        /// <summary>Hücredeki karonun eşleşen ve uymayan kenar sayısı (boş komşu sayılmaz).</summary>
        public (int matches, int mismatches) Fit(CellMap map, CellCoord cell)
        {
            int matches = 0, mismatches = 0;
            if (!map.TryGetTile(cell, out var tile))
            {
                return (0, 0);
            }
            map.GetEdgeFits(cell, tile, _fits);
            foreach (EdgeFit fit in _fits)
            {
                if (fit == EdgeFit.Match)
                {
                    matches++;
                }
                else if (fit != EdgeFit.Open)
                {
                    mismatches++;
                }
            }
            return (matches, mismatches);
        }

        /// <summary>
        /// Hamle bitti. <paramref name="celebrate"/> false ise (tutorial, test oyunu) eşik ve rekor kutlanmaz;
        /// <paramref name="bestBefore"/> oyunun başındaki en yüksek skor, yoksa negatif.
        /// </summary>
        public RewardEvent OnPlaced(PlacementSession session, MoveReport report, bool celebrate, int bestBefore)
        {
            (int matches, int mismatches) = Fit(session.Map, report.Cell);
            bool clean = matches >= CleanMatches && mismatches == 0;
            _streak = clean ? _streak + 1 : 0;

            int milestone = 0;
            int total = session.Map.Planet != null ? session.Map.Planet.CellCount : 0;
            while (total > 0 && _milestonesPassed < MilestonePercents.Length
                && session.Map.Count * 100 >= MilestonePercents[_milestonesPassed] * total)
            {
                milestone = MilestonePercents[_milestonesPassed++]; // aynı hamlede iki eşik geçilirse büyüğü
            }
            if (!celebrate || report.EndedGame)
            {
                milestone = 0; // oyun sonu kendi kutlamasını yapar
            }

            bool newBest = false;
            if (celebrate && !_bestBeaten && bestBefore > 0 && session.Score > bestBefore && !report.EndedGame)
            {
                _bestBeaten = true;
                newBest = true;
            }
            return new RewardEvent(report.Cell, report.PointsGained, matches, _streak, report.TilesGained > 0, milestone, newBest);
        }

        /// <summary>Karo iniş sesinin perdesi: eşleşen kenar arttıkça biraz yükselir (0 eşleşme 0.92, 5 eşleşme 1.12).</summary>
        public static float PlacePitch(int matches) => 0.92f + 0.04f * UnityEngine.Mathf.Clamp(matches, 0, CellEdges.Count);

        /// <summary>Seri sesinin perdesi: seri uzadıkça yükselir, en çok 1.5.</summary>
        public static float StreakPitch(int streak) => UnityEngine.Mathf.Min(1.5f, 1f + 0.07f * (streak - StreakFrom));

        /// <summary>Eşiğin ekrandaki yazısı.</summary>
        public static string MilestoneText(int percent)
        {
            switch (percent)
            {
                case 25: return "A quarter of the planet!";
                case 50: return "Half the planet!";
                case 75: return "Three quarters covered!";
                default: return percent + " percent covered!";
            }
        }

        public const string NewBestText = "New best score!";
    }
}
