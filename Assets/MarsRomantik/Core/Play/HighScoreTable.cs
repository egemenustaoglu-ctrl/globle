using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace MarsRomantik.Core.Play
{
    /// <summary>Rekor tablosunun bir satırı: skor, tohum, konan karo ve tarih (yyyy-MM-dd; bilinmiyorsa boş).</summary>
    public readonly struct HighScoreEntry
    {
        public HighScoreEntry(int score, int seed, int placed, string date)
        {
            Score = score;
            Seed = seed;
            Placed = placed;
            Date = date ?? string.Empty;
        }

        public int Score { get; }
        public int Seed { get; }
        public int Placed { get; }
        public string Date { get; }
    }

    /// <summary>
    /// Rekor tablosu (ana menüdeki Rekorlar ekranı): en yüksek <see cref="Capacity"/> skor, büyükten küçüğe; eşitlikte önce
    /// kaydedilen önde. Metin olarak saklanır (PlayerPrefs tek anahtar); bozuk satırlar atlanır.
    /// </summary>
    public static class HighScoreTable
    {
        public const int Capacity = 10;

        /// <summary>Satırı tabloya ekler; tabloya girdiyse sırasını (1'den), girmediyse 0 döner. Liste yerinde değişir.</summary>
        public static int Insert(List<HighScoreEntry> table, HighScoreEntry entry)
        {
            if (table == null)
            {
                throw new ArgumentNullException(nameof(table));
            }
            int index = table.Count;
            for (int i = 0; i < table.Count; i++)
            {
                if (entry.Score > table[i].Score)
                {
                    index = i;
                    break;
                }
            }
            if (index >= Capacity)
            {
                return 0;
            }
            table.Insert(index, entry);
            if (table.Count > Capacity)
            {
                table.RemoveRange(Capacity, table.Count - Capacity);
            }
            return index + 1;
        }

        /// <summary>Tablo metni: satırlar ';' ile, alanlar '|' ile (skor|tohum|karo|tarih).</summary>
        public static string Serialize(IReadOnlyList<HighScoreEntry> table)
        {
            var text = new StringBuilder();
            foreach (HighScoreEntry entry in table)
            {
                if (text.Length > 0) text.Append(';');
                text.Append(entry.Score.ToString(CultureInfo.InvariantCulture)).Append('|')
                    .Append(entry.Seed.ToString(CultureInfo.InvariantCulture)).Append('|')
                    .Append(entry.Placed.ToString(CultureInfo.InvariantCulture)).Append('|')
                    .Append(entry.Date.Replace("|", "").Replace(";", ""));
            }
            return text.ToString();
        }

        /// <summary>Tablo metnini okur; bozuk satırları atlar, sıralar ve kapasiteye kırpar.</summary>
        public static List<HighScoreEntry> Parse(string text)
        {
            var table = new List<HighScoreEntry>();
            if (string.IsNullOrEmpty(text))
            {
                return table;
            }
            foreach (string row in text.Split(';'))
            {
                string[] fields = row.Split('|');
                if (fields.Length != 4
                    || !int.TryParse(fields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int score)
                    || !int.TryParse(fields[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int seed)
                    || !int.TryParse(fields[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int placed)
                    || score < 0 || placed < 0)
                {
                    continue;
                }
                Insert(table, new HighScoreEntry(score, seed, placed, fields[3]));
            }
            return table;
        }
    }
}