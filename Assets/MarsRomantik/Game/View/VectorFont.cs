using System.Collections.Generic;
using UnityEngine;

namespace MarsRomantik.Game.View
{
    /// <summary>
    /// Bauhaus harf takımı (Ege'nin isteği, 2026-11-20: piksel yazı yerine pürüzsüz, Bauhaus tasarımına uygun yazı).
    /// <para>
    /// ITC Bauhaus ve Bayer'in Universal'ı çizgisinde geometrik büyük harfler: daire ve elips yaylarıyla düz çizgilerden
    /// kurulu, eşit kalınlıkta, yuvarlak uçlu. Ölçüler piksel yazıyla (<see cref="PixelFont"/>) birebir aynıdır: gövde 5×7
    /// birim, harf genişliği ve aralığı aynı; böylece bütün arayüz yerleşimi değişmeden kalır, yalnızca çizim pürüzsüzleşir.
    /// </para>
    /// <para>
    /// Koordinatlar gövdenin sol alt köşesine göredir (x sağa, y yukarı); çizgilerin orta hattı 0,5..4,5 × 0,5..6,5
    /// aralığında durur (piksel yazının piksel merkezleri). Çizimi olmayan karakter piksel yazıyla çizilir.
    /// </para>
    /// </summary>
    public static class VectorFont
    {
        /// <summary>Çizgi kalınlığı (birim); piksel yazının çizgi ağırlığıyla aynı.</summary>
        public const float Stroke = 1.05f;

        private abstract class Part
        {
            public abstract void Add(MeshBuffer buffer, Vector2 origin, float scale, InkSurface surface);
        }

        private sealed class Line : Part
        {
            private readonly Vector2 _a, _b;
            public Line(float x1, float y1, float x2, float y2) { _a = new Vector2(x1, y1); _b = new Vector2(x2, y2); }

            public override void Add(MeshBuffer buffer, Vector2 origin, float scale, InkSurface surface)
            {
                AddSegment(buffer, origin + _a * scale, origin + _b * scale, Stroke * scale, surface, true, true);
            }
        }

        // Elips yayı: merkez, yarıçaplar, başlangıç ve bitiş açısı (derece; bitiş başlangıçtan küçükse saat yönünde).
        private sealed class Arc : Part
        {
            private readonly Vector2 _c, _r;
            private readonly float _from, _to;
            public Arc(float cx, float cy, float rx, float ry, float from, float to)
            {
                _c = new Vector2(cx, cy);
                _r = new Vector2(rx, ry);
                _from = from;
                _to = to;
            }

            public override void Add(MeshBuffer buffer, Vector2 origin, float scale, InkSurface surface)
            {
                float span = _to - _from;
                bool full = Mathf.Abs(span) >= 359.9f;
                int segments = Mathf.Max(6, Mathf.CeilToInt(Mathf.Abs(span) / 10f));
                float half = Stroke * scale * 0.5f;
                Vector2 center = origin + _c * scale;
                Vector2 radius = _r * scale;
                Vector2 previousInner = default, previousOuter = default;
                for (int i = 0; i <= segments; i++)
                {
                    float angle = (_from + span * i / segments) * Mathf.Deg2Rad;
                    var direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                    // Elipsin o noktadaki dış normaline göre kalınlık: çizgi her yerde eşit kalın.
                    var normal = new Vector2(direction.x / Mathf.Max(radius.x, 1e-4f), direction.y / Mathf.Max(radius.y, 1e-4f)).normalized;
                    Vector2 point = center + new Vector2(direction.x * radius.x, direction.y * radius.y);
                    Vector2 inner = point - normal * half;
                    Vector2 outer = point + normal * half;
                    if (i > 0)
                    {
                        Quad(buffer, previousInner, previousOuter, outer, inner, surface);
                    }
                    previousInner = inner;
                    previousOuter = outer;
                }
                if (!full)
                {
                    float a0 = _from * Mathf.Deg2Rad, a1 = _to * Mathf.Deg2Rad;
                    Disk(buffer, center + new Vector2(Mathf.Cos(a0) * radius.x, Mathf.Sin(a0) * radius.y), half, surface);
                    Disk(buffer, center + new Vector2(Mathf.Cos(a1) * radius.x, Mathf.Sin(a1) * radius.y), half, surface);
                }
            }
        }

        private sealed class Dot : Part
        {
            private readonly Vector2 _c;
            private readonly float _r;
            public Dot(float x, float y, float r = 0.68f) { _c = new Vector2(x, y); _r = r; }

            public override void Add(MeshBuffer buffer, Vector2 origin, float scale, InkSurface surface)
            {
                Disk(buffer, origin + _c * scale, _r * scale, surface);
            }
        }

        private static readonly Dictionary<char, Part[]> Glyphs = Build();

        /// <summary>Karakterin vektörel çizimi var mı (büyük harfe çevrilmiş).</summary>
        public static bool Supports(char c) => Glyphs.ContainsKey(PixelFont.Upper(c.ToString())[0]);

        /// <summary>Çizimi olan bütün karakterler (testler için).</summary>
        public static IEnumerable<char> SupportedCharacters => Glyphs.Keys;

        /// <summary>
        /// Metni ekler: <paramref name="origin"/> ilk harfin gövdesinin sol alt köşesi (piksel yazıyla aynı sözleşme),
        /// <paramref name="scale"/> birim büyütmesi. Vektörel çizimi olmayan karakter piksel yazıyla çizilir.
        /// </summary>
        /// <summary>
        /// Kesirli konum ve ölçekle (yumuşak kayan yazılar için, 2026-11-24): yalnızca vektörel çizimi olan harfler.
        /// </summary>
        public static void AddText(MeshBuffer buffer, string text, Vector2 origin, float scale, InkSurface surface)
        {
            string upper = PixelFont.Upper(text);
            float x = 0f;
            foreach (char c in upper)
            {
                if (Glyphs.TryGetValue(c, out Part[] parts))
                {
                    var at = new Vector2(origin.x + x * scale, origin.y);
                    foreach (Part part in parts)
                    {
                        part.Add(buffer, at, scale, surface);
                    }
                }
                x += PixelFont.CharWidth(c) + PixelFont.Spacing;
            }
        }

        public static void AddText(MeshBuffer buffer, string text, Vector2Int origin, int scale, InkSurface surface)
        {
            scale = Mathf.Max(1, scale);
            string upper = PixelFont.Upper(text);
            int x = 0;
            foreach (char c in upper)
            {
                var at = new Vector2(origin.x + x * scale, origin.y);
                if (Glyphs.TryGetValue(c, out Part[] parts))
                {
                    foreach (Part part in parts)
                    {
                        part.Add(buffer, at, scale, surface);
                    }
                }
                else if (c != ' ')
                {
                    foreach (Vector2Int pixel in PixelFont.Pixels(c.ToString()))
                    {
                        PixelUi.AddRect(buffer, new RectInt((int)at.x + pixel.x * scale, (int)at.y + pixel.y * scale, scale, scale), surface);
                    }
                }
                x += PixelFont.CharWidth(c) + PixelFont.Spacing;
            }
        }

        // ---------- Çizim yardımcıları (arayüz düzlemi: XY, ön yüz −Z) ----------

        private static void AddSegment(MeshBuffer buffer, Vector2 a, Vector2 b, float width, InkSurface surface, bool capA, bool capB)
        {
            Vector2 along = b - a;
            float half = width * 0.5f;
            if (along.sqrMagnitude < 1e-8f)
            {
                Disk(buffer, a, half, surface);
                return;
            }
            Vector2 side = new Vector2(-along.y, along.x).normalized * half;
            Quad(buffer, a - side, a + side, b + side, b - side, surface);
            if (capA) Disk(buffer, a, half, surface);
            if (capB) Disk(buffer, b, half, surface);
        }

        private static void Quad(MeshBuffer buffer, Vector2 a, Vector2 b, Vector2 c, Vector2 d, InkSurface surface)
        {
            Vector2 mid = (a + b + c + d) * 0.25f;
            var interior = new Vector3(mid.x, mid.y, 1f);
            buffer.AddTriangleOutward(a, b, c, surface, interior);
            buffer.AddTriangleOutward(a, c, d, surface, interior);
        }

        private static void Disk(MeshBuffer buffer, Vector2 center, float radius, InkSurface surface)
        {
            const int segments = 12;
            var interior = new Vector3(center.x, center.y, 1f);
            Vector2 previous = center + new Vector2(radius, 0f);
            for (int i = 1; i <= segments; i++)
            {
                float angle = i * Mathf.PI * 2f / segments;
                Vector2 next = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
                buffer.AddTriangleOutward(center, previous, next, surface, interior);
                previous = next;
            }
        }

        // ---------- Harfler ----------

        private static Part L(float x1, float y1, float x2, float y2) => new Line(x1, y1, x2, y2);
        private static Part A(float cx, float cy, float rx, float ry, float from, float to) => new Arc(cx, cy, rx, ry, from, to);
        private static Part D(float x, float y, float r = 0.68f) => new Dot(x, y, r);

        private static Dictionary<char, Part[]> Build()
        {
            var g = new Dictionary<char, Part[]>();
            // Ortak biçimler: tam elips (O), sol yarım (C), üst ve alt kâse (B, P, R, S, 3, 8).
            Part[] O(float rx = 2f) => new[] { A(2.5f, 3.5f, rx, 3f, 0f, 360f) };

            g['A'] = new[] { L(0.5f, 0.5f, 2.5f, 6.5f), L(2.5f, 6.5f, 4.5f, 0.5f), L(1.25f, 2.7f, 3.75f, 2.7f) };
            g['B'] = new[]
            {
                L(0.5f, 0.5f, 0.5f, 6.5f), L(0.5f, 6.5f, 2.8f, 6.5f), A(2.8f, 5f, 1.5f, 1.5f, 90f, -90f), L(0.5f, 3.5f, 2.9f, 3.5f),
                A(2.9f, 2f, 1.6f, 1.5f, 90f, -90f), L(2.9f, 0.5f, 0.5f, 0.5f),
            };
            g['C'] = new[] { A(2.6f, 3.5f, 2.1f, 3f, 48f, 312f) };
            g['D'] = new[] { L(0.5f, 0.5f, 0.5f, 6.5f), L(0.5f, 6.5f, 1.5f, 6.5f), A(1.5f, 3.5f, 3f, 3f, 90f, -90f), L(1.5f, 0.5f, 0.5f, 0.5f) };
            g['E'] = new[] { L(0.5f, 0.5f, 0.5f, 6.5f), L(0.5f, 6.5f, 4.5f, 6.5f), L(0.5f, 3.5f, 3.8f, 3.5f), L(0.5f, 0.5f, 4.5f, 0.5f) };
            g['F'] = new[] { L(0.5f, 0.5f, 0.5f, 6.5f), L(0.5f, 6.5f, 4.5f, 6.5f), L(0.5f, 3.5f, 3.8f, 3.5f) };
            g['G'] = new[] { A(2.5f, 3.5f, 2f, 3f, 48f, 360f), L(4.5f, 3.5f, 2.7f, 3.5f) };
            g['H'] = new[] { L(0.5f, 0.5f, 0.5f, 6.5f), L(4.5f, 0.5f, 4.5f, 6.5f), L(0.5f, 3.5f, 4.5f, 3.5f) };
            g['I'] = new[] { L(2.5f, 0.5f, 2.5f, 6.5f), L(1.2f, 6.5f, 3.8f, 6.5f), L(1.2f, 0.5f, 3.8f, 0.5f) };
            g['J'] = new[] { L(1.8f, 6.5f, 4f, 6.5f), L(4f, 6.5f, 4f, 2.2f), A(2.3f, 2.2f, 1.7f, 1.7f, 0f, -180f) };
            g['K'] = new[] { L(0.5f, 0.5f, 0.5f, 6.5f), L(0.5f, 2.7f, 4.5f, 6.5f), L(1.9f, 4f, 4.5f, 0.5f) };
            g['L'] = new[] { L(0.5f, 6.5f, 0.5f, 0.5f), L(0.5f, 0.5f, 4.5f, 0.5f) };
            g['M'] = new[] { L(0.5f, 0.5f, 0.5f, 6.5f), L(0.5f, 6.5f, 2.5f, 2.6f), L(2.5f, 2.6f, 4.5f, 6.5f), L(4.5f, 6.5f, 4.5f, 0.5f) };
            g['N'] = new[] { L(0.5f, 0.5f, 0.5f, 6.5f), L(0.5f, 6.5f, 4.5f, 0.5f), L(4.5f, 0.5f, 4.5f, 6.5f) };
            g['O'] = O();
            g['P'] = new[] { L(0.5f, 0.5f, 0.5f, 6.5f), L(0.5f, 6.5f, 2.8f, 6.5f), A(2.8f, 5f, 1.7f, 1.5f, 90f, -90f), L(2.8f, 3.5f, 0.5f, 3.5f) };
            g['Q'] = new[] { A(2.5f, 3.5f, 2f, 3f, 0f, 360f), L(3f, 1.7f, 4.6f, 0.2f) };
            g['R'] = new[]
            {
                L(0.5f, 0.5f, 0.5f, 6.5f), L(0.5f, 6.5f, 2.8f, 6.5f), A(2.8f, 5f, 1.7f, 1.5f, 90f, -90f), L(2.8f, 3.5f, 0.5f, 3.5f),
                L(2.5f, 3.5f, 4.5f, 0.5f),
            };
            g['S'] = new[] { A(2.5f, 5f, 1.9f, 1.5f, 25f, 270f), A(2.5f, 2f, 2f, 1.5f, 90f, -155f) };
            g['T'] = new[] { L(0.5f, 6.5f, 4.5f, 6.5f), L(2.5f, 6.5f, 2.5f, 0.5f) };
            g['U'] = new[] { L(0.5f, 6.5f, 0.5f, 2.5f), A(2.5f, 2.5f, 2f, 2f, 180f, 360f), L(4.5f, 2.5f, 4.5f, 6.5f) };
            g['V'] = new[] { L(0.5f, 6.5f, 2.5f, 0.5f), L(2.5f, 0.5f, 4.5f, 6.5f) };
            g['W'] = new[] { L(0.5f, 6.5f, 1.4f, 0.5f), L(1.4f, 0.5f, 2.5f, 4.4f), L(2.5f, 4.4f, 3.6f, 0.5f), L(3.6f, 0.5f, 4.5f, 6.5f) };
            g['X'] = new[] { L(0.5f, 6.5f, 4.5f, 0.5f), L(0.5f, 0.5f, 4.5f, 6.5f) };
            g['Y'] = new[] { L(0.5f, 6.5f, 2.5f, 3.4f), L(4.5f, 6.5f, 2.5f, 3.4f), L(2.5f, 3.4f, 2.5f, 0.5f) };
            g['Z'] = new[] { L(0.5f, 6.5f, 4.5f, 6.5f), L(4.5f, 6.5f, 0.5f, 0.5f), L(0.5f, 0.5f, 4.5f, 0.5f) };

            g['0'] = O(1.75f);
            g['1'] = new[] { L(2.9f, 0.5f, 2.9f, 6.5f), L(2.9f, 6.5f, 1.2f, 4.9f) };
            g['2'] = new[] { A(2.5f, 4.7f, 1.95f, 1.8f, 160f, -35f), L(4.1f, 3.67f, 0.5f, 0.5f), L(0.5f, 0.5f, 4.5f, 0.5f) };
            g['3'] = new[] { A(2.5f, 5f, 1.85f, 1.5f, 150f, -90f), A(2.5f, 2f, 2f, 1.5f, 90f, -150f) };
            g['4'] = new[] { L(3.6f, 0.5f, 3.6f, 6.5f), L(3.6f, 6.5f, 0.5f, 2.2f), L(0.5f, 2.2f, 4.5f, 2.2f) };
            g['5'] = new[] { L(4.3f, 6.5f, 0.8f, 6.5f), L(0.8f, 6.5f, 0.6f, 3.9f), L(0.6f, 3.9f, 1.22f, 3.68f), A(2.4f, 2.25f, 2.05f, 1.75f, 125f, -155f) };
            g['6'] = new[] { A(2.5f, 2.2f, 2f, 1.7f, 0f, 360f), L(0.5f, 2.2f, 0.5f, 3.5f), A(2.5f, 3.5f, 2f, 3f, 180f, 55f) };
            g['7'] = new[] { L(0.5f, 6.5f, 4.5f, 6.5f), L(4.5f, 6.5f, 1.8f, 0.5f) };
            g['8'] = new[] { A(2.5f, 5.05f, 1.7f, 1.45f, 0f, 360f), A(2.5f, 2f, 2f, 1.5f, 0f, 360f) };
            g['9'] = new[] { A(2.5f, 4.8f, 2f, 1.7f, 0f, 360f), L(4.5f, 4.8f, 4.5f, 3.5f), A(2.5f, 3.5f, 2f, 3f, 0f, -125f) };

            g['.'] = new[] { D(1.5f, 0.6f) };
            g[','] = new[] { D(1.5f, 0.6f), L(1.5f, 0.6f, 0.8f, -0.6f) };
            g[':'] = new[] { D(1.5f, 1.5f), D(1.5f, 4.5f) };
            g['·'] = new[] { D(1.5f, 3.5f) };
            g['-'] = new[] { L(0.5f, 3.5f, 3.5f, 3.5f) };
            g['+'] = new[] { L(0.5f, 3.5f, 4.5f, 3.5f), L(2.5f, 1.5f, 2.5f, 5.5f) };
            g['='] = new[] { L(0.5f, 2.5f, 3.5f, 2.5f), L(0.5f, 4.5f, 3.5f, 4.5f) };
            g['!'] = new[] { L(1.5f, 6.5f, 1.5f, 2.6f), D(1.5f, 0.6f) };
            g['?'] = new[] { A(2.5f, 5f, 1.9f, 1.5f, 160f, -40f), L(3.95f, 4.04f, 2.5f, 2.6f), D(2.5f, 0.6f) };
            g['/'] = new[] { L(0.5f, 0.5f, 4.5f, 6.5f) };
            g['('] = new[] { A(2.9f, 3.5f, 2.1f, 3.2f, 112f, 248f) };
            g[')'] = new[] { A(0.1f, 3.5f, 2.1f, 3.2f, 68f, -68f) };
            g['>'] = new[] { L(0.5f, 5.5f, 2.5f, 3.5f), L(2.5f, 3.5f, 0.5f, 1.5f) };

            // Türkçe harfler (oyun İngilizce; adlar için): işaretler gövdenin üstünde ve altında.
            g['Ç'] = new[] { A(2.6f, 3.5f, 2.1f, 3f, 48f, 312f), L(2.5f, 0.5f, 2.5f, -0.6f) };
            g['Ş'] = new[] { A(2.5f, 5f, 1.9f, 1.5f, 25f, 270f), A(2.5f, 2f, 2f, 1.5f, 90f, -155f), L(2.5f, 0.5f, 2.5f, -0.6f) };
            g['Ö'] = new[] { A(2.5f, 3.5f, 2f, 3f, 0f, 360f), D(1.5f, 8.3f, 0.55f), D(3.5f, 8.3f, 0.55f) };
            g['Ü'] = new[] { L(0.5f, 6.5f, 0.5f, 2.5f), A(2.5f, 2.5f, 2f, 2f, 180f, 360f), L(4.5f, 2.5f, 4.5f, 6.5f), D(1.5f, 8.3f, 0.55f), D(3.5f, 8.3f, 0.55f) };
            g['İ'] = new[] { L(2.5f, 0.5f, 2.5f, 6.5f), L(1.2f, 6.5f, 3.8f, 6.5f), L(1.2f, 0.5f, 3.8f, 0.5f), D(2.5f, 8.3f, 0.55f) };
            g['Ğ'] = new[] { A(2.5f, 3.5f, 2f, 3f, 48f, 360f), L(4.5f, 3.5f, 2.7f, 3.5f), A(2.5f, 8.6f, 1.3f, 0.8f, 200f, 340f) };
            return g;
        }
    }
}
