using System.Collections.Generic;

using UnityEngine;

namespace MarsRomantik.Game.View
{
    /// <summary>
    /// 1-bit piksel yazı tipi (arayüz için). Her harf 5×7 piksellik bir ızgaradır; Türkçe harflerin noktası ve
    /// şapkası üstteki iki satıra, çengeli alttaki bir satıra taşar. Yalnızca büyük harf vardır; metin Türkçe kurallarla
    /// büyütülür (i → İ, ı → I). Dış font dosyası kullanılmaz; metin piksel kareleriyle mesh olarak çizilir.
    /// </summary>
    public static class PixelFont
    {
        /// <summary>Gövdenin genişliği ve yüksekliği (piksel).</summary>
        public const int GlyphWidth = 5;
        public const int GlyphHeight = 7;

        /// <summary>Gövdenin üstündeki (nokta, şapka) ve altındaki (çengel) satır sayısı.</summary>
        public const int Above = 2;
        public const int Below = 1;

        /// <summary>Harfler arası boşluk (piksel).</summary>
        public const int Spacing = 1;

        /// <summary>Bir satırın toplam yüksekliği (piksel): üst + gövde + alt.</summary>
        public const int LineHeight = Above + GlyphHeight + Below;

        private static readonly Dictionary<char, string[]> Glyphs = BuildGlyphs();

        /// <summary>Çizimi olan bütün karakterler (büyük harf); testler için.</summary>
        public static IEnumerable<char> SupportedCharacters => Glyphs.Keys;

        /// <summary>Karakterin satırları (üst 2 + gövde 7 + alt 1); testler için. Yoksa null.</summary>
        public static string[] RowsOf(char c) => Glyphs.TryGetValue(c, out string[] rows) ? rows : null;

        /// <summary>Karakterin çizimi var mı (büyütülmüş haliyle).</summary>
        public static bool Supports(char c)
        {
            return Glyphs.ContainsKey(UpperChar(c));
        }

        /// <summary>Metni büyük harfe çevirir (İngilizce kuralı: i → I; Türkçe ı ve İ de I olarak çizilir).</summary>
        public static string Upper(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return string.Empty;
            }
            var chars = new char[text.Length];
            for (int i = 0; i < text.Length; i++)
            {
                chars[i] = UpperChar(text[i]);
            }
            return new string(chars);
        }

        // Kültür verisine bağlı kalmamak için (değişmez kültürlü yapılar) Türkçe i/ı elle eşlenir.
        private static char UpperChar(char c)
        {
            switch (c)
            {
                case 'i': return 'I'; // oyun İngilizce: noktalı İ yalnızca metinde İ varsa
                case 'ı': return 'I';
                default: return char.ToUpperInvariant(c);
            }
        }

        /// <summary>Metnin piksel genişliği (son harften sonraki boşluk hariç).</summary>
        public static int Measure(string text)
        {
            string upper = Upper(text);
            int width = 0;
            foreach (char c in upper)
            {
                width += Width(c) + Spacing;
            }
            return Mathf.Max(0, width - Spacing);
        }

        /// <summary>
        /// Metnin yanan piksellerini verir: her biri (x, y), x sağa, y yukarı; (0, 0) ilk harfin gövdesinin sol alt
        /// köşesidir (alt çengel y = −1'e iner). Desteklenmeyen karakter boşluk sayılır.
        /// </summary>
        public static List<Vector2Int> Pixels(string text)
        {
            var pixels = new List<Vector2Int>();
            int x = 0;
            foreach (char c in Upper(text))
            {
                if (Glyphs.TryGetValue(c, out string[] rows))
                {
                    // Satırlar yukarıdan aşağı: önce üst (Above), sonra gövde, sonra alt (Below).
                    for (int row = 0; row < rows.Length; row++)
                    {
                        int y = GlyphHeight - 1 + Above - row;
                        string line = rows[row];
                        for (int col = 0; col < line.Length; col++)
                        {
                            if (line[col] == '#')
                            {
                                pixels.Add(new Vector2Int(x + col, y));
                            }
                        }
                    }
                }
                x += Width(c) + Spacing;
            }
            return pixels;
        }

        /// <summary>Karakterin genişliği (birim; büyük harfe çevrilmiş karakter). Vektörel yazı aynı ölçüyü kullanır.</summary>
        public static int CharWidth(char c) => Width(UpperChar(c));

        private static int Width(char c)
        {
            if (Glyphs.TryGetValue(c, out string[] rows))
            {
                int width = 0;
                foreach (string row in rows)
                {
                    width = Mathf.Max(width, row.Length);
                }
                return width;
            }
            return 3;
        }

        // Her harf: üst 2 satır + gövde 7 satır + alt 1 satır = 10 satır. Boş satırlar "".
        private static Dictionary<char, string[]> BuildGlyphs()
        {
            var g = new Dictionary<char, string[]>();
            void Add(char c, string[] body, string above0 = "", string above1 = "", string below = "")
            {
                var rows = new string[LineHeight];
                rows[0] = above0;
                rows[1] = above1;
                for (int i = 0; i < GlyphHeight; i++)
                {
                    rows[Above + i] = body[i];
                }
                rows[LineHeight - 1] = below;
                g[c] = rows;
            }

            Add('A', new[] { ".###.", "#...#", "#...#", "#####", "#...#", "#...#", "#...#" });
            Add('B', new[] { "####.", "#...#", "#...#", "####.", "#...#", "#...#", "####." });
            Add('C', new[] { ".####", "#....", "#....", "#....", "#....", "#....", ".####" });
            Add('Ç', new[] { ".####", "#....", "#....", "#....", "#....", "#....", ".####" }, below: "..#..");
            Add('D', new[] { "####.", "#...#", "#...#", "#...#", "#...#", "#...#", "####." });
            Add('E', new[] { "#####", "#....", "#....", "####.", "#....", "#....", "#####" });
            Add('F', new[] { "#####", "#....", "#....", "####.", "#....", "#....", "#...." });
            Add('G', new[] { ".####", "#....", "#....", "#.###", "#...#", "#...#", ".###." });
            Add('Ğ', new[] { ".####", "#....", "#....", "#.###", "#...#", "#...#", ".###." }, "#...#", ".###.");
            Add('H', new[] { "#...#", "#...#", "#...#", "#####", "#...#", "#...#", "#...#" });
            Add('I', new[] { "#####", "..#..", "..#..", "..#..", "..#..", "..#..", "#####" });
            Add('İ', new[] { "#####", "..#..", "..#..", "..#..", "..#..", "..#..", "#####" }, "", "..#..");
            Add('J', new[] { "..###", "...#.", "...#.", "...#.", "...#.", "#..#.", ".##.." });
            Add('K', new[] { "#...#", "#..#.", "#.#..", "##...", "#.#..", "#..#.", "#...#" });
            Add('L', new[] { "#....", "#....", "#....", "#....", "#....", "#....", "#####" });
            Add('M', new[] { "#...#", "##.##", "#.#.#", "#.#.#", "#...#", "#...#", "#...#" });
            Add('N', new[] { "#...#", "##..#", "#.#.#", "#..##", "#...#", "#...#", "#...#" });
            Add('O', new[] { ".###.", "#...#", "#...#", "#...#", "#...#", "#...#", ".###." });
            Add('Ö', new[] { ".###.", "#...#", "#...#", "#...#", "#...#", "#...#", ".###." }, "", ".#.#.");
            Add('P', new[] { "####.", "#...#", "#...#", "####.", "#....", "#....", "#...." });
            Add('Q', new[] { ".###.", "#...#", "#...#", "#...#", "#.#.#", "#..#.", ".##.#" });
            Add('R', new[] { "####.", "#...#", "#...#", "####.", "#.#..", "#..#.", "#...#" });
            Add('S', new[] { ".####", "#....", "#....", ".###.", "....#", "....#", "####." });
            Add('Ş', new[] { ".####", "#....", "#....", ".###.", "....#", "....#", "####." }, below: "..#..");
            Add('T', new[] { "#####", "..#..", "..#..", "..#..", "..#..", "..#..", "..#.." });
            Add('U', new[] { "#...#", "#...#", "#...#", "#...#", "#...#", "#...#", ".###." });
            Add('Ü', new[] { "#...#", "#...#", "#...#", "#...#", "#...#", "#...#", ".###." }, "", ".#.#.");
            Add('V', new[] { "#...#", "#...#", "#...#", "#...#", "#...#", ".#.#.", "..#.." });
            Add('W', new[] { "#...#", "#...#", "#...#", "#.#.#", "#.#.#", "##.##", "#...#" });
            Add('X', new[] { "#...#", "#...#", ".#.#.", "..#..", ".#.#.", "#...#", "#...#" });
            Add('Y', new[] { "#...#", "#...#", ".#.#.", "..#..", "..#..", "..#..", "..#.." });
            Add('Z', new[] { "#####", "....#", "...#.", "..#..", ".#...", "#....", "#####" });

            Add('0', new[] { ".###.", "#...#", "#..##", "#.#.#", "##..#", "#...#", ".###." });
            Add('1', new[] { "..#..", ".##..", "..#..", "..#..", "..#..", "..#..", ".###." });
            Add('2', new[] { ".###.", "#...#", "....#", "...#.", "..#..", ".#...", "#####" });
            Add('3', new[] { "####.", "....#", "....#", ".###.", "....#", "....#", "####." });
            Add('4', new[] { "...#.", "..##.", ".#.#.", "#..#.", "#####", "...#.", "...#." });
            Add('5', new[] { "#####", "#....", "####.", "....#", "....#", "#...#", ".###." });
            Add('6', new[] { ".###.", "#....", "#....", "####.", "#...#", "#...#", ".###." });
            Add('7', new[] { "#####", "....#", "...#.", "..#..", ".#...", ".#...", ".#..." });
            Add('8', new[] { ".###.", "#...#", "#...#", ".###.", "#...#", "#...#", ".###." });
            Add('9', new[] { ".###.", "#...#", "#...#", ".####", "....#", "....#", ".###." });

            Add('.', new[] { "...", "...", "...", "...", "...", "...", ".#." });
            Add(',', new[] { "...", "...", "...", "...", "...", "...", ".#." }, below: "#..");
            Add(':', new[] { "...", "...", ".#.", "...", "...", ".#.", "..." });
            Add('-', new[] { "....", "....", "....", "####", "....", "....", "...." });
            Add('+', new[] { ".....", "..#..", "..#..", "#####", "..#..", "..#..", "....." });
            Add('!', new[] { ".#.", ".#.", ".#.", ".#.", ".#.", "...", ".#." });
            Add('?', new[] { ".###.", "#...#", "....#", "...#.", "..#..", ".....", "..#.." });
            Add('/', new[] { "....#", "...#.", "...#.", "..#..", ".#...", ".#...", "#...." });
            Add('(', new[] { "..#", ".#.", "#..", "#..", "#..", ".#.", "..#" });
            Add(')', new[] { "#..", ".#.", "..#", "..#", "..#", ".#.", "#.." });
            Add('·', new[] { "...", "...", "...", ".#.", "...", "...", "..." });
            Add('=', new[] { "....", "....", "####", "....", "####", "....", "...." });
            Add('>', new[] { "...", "#..", ".#.", "..#", ".#.", "#..", "..." }); // seviye düğmesindeki ok (2026-11-20: eksikti)
            return g;
        }
    }
}
