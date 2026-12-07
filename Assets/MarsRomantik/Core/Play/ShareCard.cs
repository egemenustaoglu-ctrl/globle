using System.Text;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Tiles;

namespace MarsRomantik.Core.Play
{
    /// <summary>
    /// Paylaşılabilir sonuç (Ege, 2026-12-07; Wordle gibi): gezegenin renk dağılımı 20 kare olarak (iki sıra), skor, kaplama
    /// ve görevler. Kareler harfle tutulur (C daire, T üçgen, S kare, P artı, W beyaz, E boş hücre); metin emoji kareleriyle
    /// kopyalanır, oyun sonu kutusu aynı kareleri renkli çizer.
    /// </summary>
    public static class ShareCard
    {
        /// <summary>Kare sayısı.</summary>
        public const int Squares = 20;

        /// <summary>Bir sıradaki kare.</summary>
        public const int RowLength = 10;

        /// <summary>Kare harflerinin sırası: daire, üçgen, kare, artı, beyaz, boş.</summary>
        public const string Order = "CTSPWE";

        private static readonly string[] Emoji = { "🟦", "🟨", "🟥", "🟩", "⬜", "⬛" };

        /// <summary>Kenarın kare harfi: dört ihtiyaç tipi kendi rengi, gerisi (nötr, Line, yıldız) beyaz.</summary>
        public static char LetterOf(EdgeType type)
        {
            switch (type)
            {
                case EdgeType.Circle: return 'C';
                case EdgeType.Triangle: return 'T';
                case EdgeType.Square: return 'S';
                case EdgeType.Cross: return 'P';
                default: return 'W';
            }
        }

        /// <summary>
        /// Gezegenin 20 karesi: her hücrenin beş dilimi tipine, boş hücreninkiler "boş"a sayılır; paylar en büyük kalan
        /// yöntemiyle 20'ye dağıtılır ve <see cref="Order"/> sırasıyla dizilir.
        /// </summary>
        public static string Swatch(CellMap map)
        {
            var counts = new int[Order.Length];
            foreach (CellCoord cell in map.OccupiedCells)
            {
                if (!map.TryGetTile(cell, out Tile tile))
                {
                    continue;
                }
                for (int i = 0; i < CellEdges.Count; i++)
                {
                    counts[Order.IndexOf(LetterOf(tile.GetEdge(i)))]++;
                }
            }
            counts[Order.Length - 1] += (map.Planet.CellCount - map.Count) * CellEdges.Count;
            int total = 0;
            foreach (int count in counts)
            {
                total += count;
            }
            var shares = new int[counts.Length];
            var remainders = new long[counts.Length];
            int given = 0;
            for (int i = 0; i < counts.Length; i++)
            {
                long scaled = (long)counts[i] * Squares;
                shares[i] = total > 0 ? (int)(scaled / total) : 0;
                remainders[i] = total > 0 ? scaled % total : 0;
                given += shares[i];
            }
            if (total == 0)
            {
                shares[Order.Length - 1] = Squares;
                given = Squares;
            }
            while (given < Squares)
            {
                int best = 0;
                for (int i = 1; i < remainders.Length; i++)
                {
                    if (remainders[i] > remainders[best])
                    {
                        best = i;
                    }
                }
                shares[best]++;
                remainders[best] = -1;
                given++;
            }
            var swatch = new StringBuilder(Squares);
            for (int i = 0; i < shares.Length; i++)
            {
                swatch.Append(Order[i], shares[i]);
            }
            return swatch.ToString();
        }

        /// <summary>Kareler emoji olarak, iki sıra.</summary>
        public static string EmojiRows(string swatch)
        {
            var text = new StringBuilder();
            for (int i = 0; i < swatch.Length; i++)
            {
                if (i > 0 && i % RowLength == 0)
                {
                    text.Append('\n');
                }
                int index = Order.IndexOf(swatch[i]);
                text.Append(Emoji[index < 0 ? Emoji.Length - 1 : index]);
            }
            return text.ToString();
        }

        /// <summary>
        /// Kopyalanan metin: başlık ve skor, kareler, kaplama ve görevler; <paramref name="extra"/> verilirse son satır
        /// (günlükte seri).
        /// </summary>
        public static string Text(string title, PlacementSession session, string extra = null, int score = -1)
        {
            var text = new StringBuilder();
            text.Append(title).Append(" · ").Append(score >= 0 ? score : session.Score).Append('\n');
            text.Append(EmojiRows(Swatch(session.Map))).Append('\n');
            text.Append("Planet ").Append(session.Map.Count).Append('/').Append(session.Map.Planet.CellCount);
            if (session.Map.IsFull)
            {
                text.Append(" ✓");
            }
            if (session.Quests != null)
            {
                text.Append(" · Quests ").Append(session.Quests.CompletedCount);
            }
            if (!string.IsNullOrEmpty(extra))
            {
                text.Append('\n').Append(extra);
            }
            return text.ToString();
        }
    }
}
