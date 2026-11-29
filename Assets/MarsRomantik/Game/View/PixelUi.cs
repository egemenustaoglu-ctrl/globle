using System.Collections.Generic;
using UnityEngine;

namespace MarsRomantik.Game.View
{
    /// <summary>
    /// 1-bit arayüz çizimi: piksel yazı ve kutular, düşük çözünürlüklü ekranın pikselleriyle birebir (1 birim = 1 piksel).
    /// Arayüz kamerası düz baktığı için (XY düzlemi, kamera +Z'ye bakar) yüzler −Z'ye dönüktür. Kenarlar tam sayı
    /// piksellere oturur; gri ton oluşmaz.
    /// </summary>
    /// <summary>Düğmenin görünümü.</summary>
    public enum ButtonState
    {
        Normal = 0,
        Hover = 1,
        Disabled = 2,
    }

    public static class PixelUi
    {
        /// <summary>
        /// Metni, sol alt köşesi <paramref name="origin"/> olan piksel kareleri olarak ekler. <paramref name="scale"/>
        /// tam sayı büyütmedir.
        /// </summary>
        public static void AddText(MeshBuffer buffer, string text, Vector2Int origin, int scale, InkSurface surface)
        {
            // Bauhaus (Ege, 2026-11-20): pürüzsüz geometrik harfler; ölçüler piksel yazıyla aynı (VectorFont).
            VectorFont.AddText(buffer, text, origin, scale, surface);
        }

        /// <summary>Metni eski piksel yazıyla ekler (karşılaştırma ve testler için).</summary>
        public static void AddPixelText(MeshBuffer buffer, string text, Vector2Int origin, int scale, InkSurface surface)
        {
            scale = Mathf.Max(1, scale);
            foreach (Vector2Int pixel in PixelFont.Pixels(text))
            {
                AddRect(buffer, new RectInt(origin.x + pixel.x * scale, origin.y + pixel.y * scale, scale, scale), surface);
            }
        }

        /// <summary>Metni yatayda <paramref name="centerX"/> etrafında ortalar; satırın taban çizgisi <paramref name="baseline"/>.</summary>
        public static void AddCenteredText(MeshBuffer buffer, string text, int centerX, int baseline, int scale, InkSurface surface)
        {
            int width = PixelFont.Measure(text) * Mathf.Max(1, scale);
            AddText(buffer, text, new Vector2Int(centerX - width / 2, baseline), scale, surface);
        }

        /// <summary>Dolu dikdörtgen.</summary>
        public static void AddRect(MeshBuffer buffer, RectInt rect, InkSurface surface)
        {
            if (rect.width <= 0 || rect.height <= 0)
            {
                return;
            }
            var a = new Vector3(rect.xMin, rect.yMin, 0f);
            var b = new Vector3(rect.xMax, rect.yMin, 0f);
            var c = new Vector3(rect.xMax, rect.yMax, 0f);
            var d = new Vector3(rect.xMin, rect.yMax, 0f);
            buffer.AddQuadOutward(a, b, c, d, surface, new Vector3(rect.center.x, rect.center.y, 1f));
        }

        /// <summary>Dışbükey dolu çokgen (arayüz biriminde; köşe sırası önemsiz).</summary>
        public static void AddPolygon(MeshBuffer buffer, IReadOnlyList<Vector2> points, InkSurface surface)
        {
            if (points == null || points.Count < 3)
            {
                return;
            }
            Vector2 center = Vector2.zero;
            foreach (Vector2 p in points)
            {
                center += p;
            }
            center /= points.Count;
            var interior = new Vector3(center.x, center.y, 1f);
            for (int i = 1; i + 1 < points.Count; i++)
            {
                buffer.AddTriangleOutward(points[0], points[i], points[i + 1], surface, interior);
            }
        }

        /// <summary>Dolu daire (arayüz biriminde); kenar sayısı yarıçapla artar, yerel çözünürlükte yuvarlak okunur.</summary>
        public static void AddCircle(MeshBuffer buffer, Vector2 center, float radius, InkSurface surface)
        {
            int segments = Mathf.Clamp(Mathf.CeilToInt(radius * 3f), 16, 64);
            var points = new Vector2[segments];
            for (int i = 0; i < segments; i++)
            {
                float angle = i * Mathf.PI * 2f / segments;
                points[i] = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
            }
            AddPolygon(buffer, points, surface);
        }

        // ---------- Bauhaus simgeleri (2026-11-20; arayüz malzemesinde Ink kırık beyaz, Paper kömür çizer) ----------

        /// <summary>Arayüz malzemesinde kırık beyaz çizen yüzey (mürekkep ve kâğıt yer değiştirmiş).</summary>
        public const InkSurface UiCream = InkSurface.Ink;

        /// <summary>Arayüz malzemesinde kömür çizen yüzey.</summary>
        public const InkSurface UiCharcoal = InkSurface.Paper;

        /// <summary>
        /// İhtiyacın Bauhaus biçimi kendi renginde (<paramref name="size"/> birimlik kutuda, sol alt köşesi
        /// <paramref name="origin"/>): mavi daire, sarı üçgen, kırmızı kare, yeşil artı. Zemin aynı renkteyse biçim kömür
        /// (kömür zeminde kırık beyaz) çizilir, kaybolmasın.
        /// </summary>
        /// <summary>İhtiyaç tipinin arayüz rengi (daire mavi, üçgen sarı, kare mercan, artı nane); öbürleri kömür.</summary>
        public static InkSurface NeedColor(Core.Tiles.EdgeType type)
        {
            switch (type)
            {
                case Core.Tiles.EdgeType.Circle: return InkSurface.CircleColor;
                case Core.Tiles.EdgeType.Triangle: return InkSurface.TriangleColor;
                case Core.Tiles.EdgeType.Square: return InkSurface.SquareColor;
                case Core.Tiles.EdgeType.Cross: return InkSurface.PlusColor;
                default: return UiCharcoal;
            }
        }

        public static void AddNeedIcon(MeshBuffer buffer, Core.Tiles.EdgeType type, Vector2 origin, float size, InkSurface background)
        {
            Vector2 c = origin + new Vector2(size, size) * 0.5f;
            InkSurface color = NeedColor(type);
            if (color == background)
            {
                color = background == UiCharcoal ? UiCream : UiCharcoal;
            }
            switch (type)
            {
                case Core.Tiles.EdgeType.Circle:
                    AddCircle(buffer, c, size * 0.5f, color);
                    break;
                case Core.Tiles.EdgeType.Triangle:
                    AddPolygon(buffer, new[] { origin, origin + new Vector2(size, 0f), origin + new Vector2(size * 0.5f, size) }, color);
                    break;
                case Core.Tiles.EdgeType.Cross:
                    AddPolygon(buffer, Box(c, size * 0.5f, size * 0.17f), color);
                    AddPolygon(buffer, Box(c, size * 0.17f, size * 0.5f), color);
                    break;
                default:
                    AddPolygon(buffer, Box(c, size * 0.45f, size * 0.45f), color);
                    break;
            }
        }

        /// <summary>Çizgi (Line) simgesi: ince yatay çizgi ve ortada küçük daire (karodaki çizgi gibi).</summary>
        public static void AddRailIcon(MeshBuffer buffer, Vector2 origin, float size, InkSurface color)
        {
            // Görsel tur (2026-11-29): ortada noktalı çizgi küçükken ok gibi okunuyordu; iki ucu düğümlü kısa bir hat.
            Vector2 c = origin + new Vector2(size, size) * 0.5f;
            AddPolygon(buffer, Box(c, size * 0.42f, size * 0.09f), color);
            AddCircle(buffer, c - new Vector2(size * 0.4f, 0f), size * 0.17f, color);
            AddCircle(buffer, c + new Vector2(size * 0.4f, 0f), size * 0.17f, color);
        }

        /// <summary>Bayrak simgesi (Kapatma görevi): direk ve üçgen flama.</summary>
        public static void AddFlagIcon(MeshBuffer buffer, Vector2 o, float size, InkSurface color)
        {
            float k = size / 9f;
            AddPolygon(buffer, new[] { o + new Vector2(2f, 0.5f) * k, o + new Vector2(3.2f, 0.5f) * k, o + new Vector2(3.2f, 8.5f) * k,
                o + new Vector2(2f, 8.5f) * k }, color);
            AddPolygon(buffer, new[] { o + new Vector2(3.2f, 8.5f) * k, o + new Vector2(8f, 6.5f) * k, o + new Vector2(3.2f, 4.5f) * k }, color);
        }

        /// <summary>Şimşek simgesi: iki dışbükey üçgen (üst ve alt yarım).</summary>
        public static void AddBoltIcon(MeshBuffer buffer, Vector2 o, float size, InkSurface color)
        {
            float k = size / 9f;
            AddPolygon(buffer, new[] { o + new Vector2(6.5f, 9f) * k, o + new Vector2(1f, 3.6f) * k, o + new Vector2(5.4f, 3.6f) * k }, color);
            AddPolygon(buffer, new[] { o + new Vector2(3.6f, 5.4f) * k, o + new Vector2(8f, 5.4f) * k, o + new Vector2(2.5f, 0f) * k }, color);
        }

        /// <summary>
        /// Bauhaus üçlü şeridi: kutunun üst kenarı boyunca mavi, sarı, kırmızı üç eşit blok (menü kutularının imzası).
        /// </summary>
        public static void AddTricolorBar(MeshBuffer buffer, RectInt bar)
        {
            int third = bar.width / 3;
            AddRect(buffer, new RectInt(bar.x, bar.y, third, bar.height), InkSurface.CircleColor);
            AddRect(buffer, new RectInt(bar.x + third, bar.y, third, bar.height), InkSurface.TriangleColor);
            AddRect(buffer, new RectInt(bar.x + 2 * third, bar.y, bar.width - 2 * third, bar.height), InkSurface.SquareColor);
        }

        private static Vector2[] Box(Vector2 c, float halfWidth, float halfHeight)
        {
            return new[]
            {
                c + new Vector2(-halfWidth, -halfHeight), c + new Vector2(halfWidth, -halfHeight),
                c + new Vector2(halfWidth, halfHeight), c + new Vector2(-halfWidth, halfHeight),
            };
        }

        /// <summary>
        /// Bauhaus imzası (2026-11-20): yan yana mavi daire, sarı üçgen, kırmızı kare (Kandinsky eşlemesi); ortası
        /// <paramref name="center"/>, her biçim <paramref name="size"/> birim. Ana menünün başlığının üstünde durur.
        /// </summary>
        public static void AddBauhausMark(MeshBuffer buffer, Vector2 center, float size)
        {
            float gap = size * 0.5f;
            float step = size + gap;
            float half = size * 0.5f;
            AddCircle(buffer, center + new Vector2(-step, 0f), half, InkSurface.CircleColor);
            Vector2 t = center;
            AddPolygon(buffer, new[]
            {
                t + new Vector2(-half, -half),
                t + new Vector2(half, -half),
                t + new Vector2(0f, half),
            }, InkSurface.TriangleColor);
            Vector2 s = center + new Vector2(step, 0f);
            AddPolygon(buffer, new[]
            {
                s + new Vector2(-half, -half),
                s + new Vector2(half, -half),
                s + new Vector2(half, half),
                s + new Vector2(-half, half),
            }, InkSurface.SquareColor);
        }

        /// <summary>Kenarlıklı kutu: içi <paramref name="fill"/>, çerçevesi <paramref name="border"/>.</summary>
        public static void AddPanel(MeshBuffer buffer, RectInt rect, int borderWidth, InkSurface fill, InkSurface border)
        {
            AddRect(buffer, rect, border);
            AddRect(buffer, new RectInt(rect.x + borderWidth, rect.y + borderWidth,
                rect.width - 2 * borderWidth, rect.height - 2 * borderWidth), fill);
        }

        /// <summary>Düğmenin metinle kenarı arasındaki boşluk (piksel).</summary>
        public const int ButtonPadding = 4;

        /// <summary>Düğme yüksekliği: bir satır, üstte ve altta boşluk, altta bir piksellik gölge.</summary>
        public static int ButtonHeight(int scale)
        {
            return PixelFont.LineHeight * Mathf.Max(1, scale) + 2 * ButtonPadding + 1;
        }

        /// <summary>Etiketi sığdıran en dar düğme genişliği.</summary>
        public static int ButtonWidth(string label, int scale)
        {
            return PixelFont.Measure(label) * Mathf.Max(1, scale) + 2 * (ButtonPadding + 3);
        }

        /// <summary>
        /// 1-bit düğme. Normal: siyah içi, beyaz çerçeve, altta kalın kenar (basılabilir görünür). Üstüne gelince renkler
        /// döner (beyaz içi, siyah yazı). Kapalı: çerçeve noktalıdır, altta kalın kenar yoktur.
        /// </summary>
        public static void AddButton(MeshBuffer buffer, RectInt rect, string label, int scale, ButtonState state)
        {
            scale = Mathf.Max(1, scale);
            InkSurface text = InkSurface.Paper;
            switch (state)
            {
                case ButtonState.Hover:
                    AddRect(buffer, rect, InkSurface.Paper);
                    text = InkSurface.Ink;
                    break;
                case ButtonState.Disabled:
                    AddRect(buffer, rect, InkSurface.Ink);
                    AddDottedFrame(buffer, new RectInt(rect.x, rect.y + 1, rect.width, rect.height - 1));
                    break;
                default:
                    AddRect(buffer, rect, InkSurface.Paper);
                    AddRect(buffer, new RectInt(rect.x + 1, rect.y + 2, rect.width - 2, rect.height - 3), InkSurface.Ink);
                    break;
            }
            int baseline = rect.y + 1 + ButtonPadding + PixelFont.Below * scale;
            AddCenteredText(buffer, label, rect.x + rect.width / 2, baseline, scale, text);
        }

        // Bir atlayarak çizilen çerçeve: köşeler dahil her ikinci piksel.
        private static void AddDottedFrame(MeshBuffer buffer, RectInt rect)
        {
            for (int x = rect.xMin; x < rect.xMax; x += 2)
            {
                AddRect(buffer, new RectInt(x, rect.yMin, 1, 1), InkSurface.Paper);
                AddRect(buffer, new RectInt(x, rect.yMax - 1, 1, 1), InkSurface.Paper);
            }
            for (int y = rect.yMin + 2; y < rect.yMax - 1; y += 2)
            {
                AddRect(buffer, new RectInt(rect.xMin, y, 1, 1), InkSurface.Paper);
                AddRect(buffer, new RectInt(rect.xMax - 1, y, 1, 1), InkSurface.Paper);
            }
        }

        /// <summary>Üstte ortalanmış kısa bildirim şeridi; <paramref name="top"/> şeridin üst kenarı.</summary>
        public static RectInt AddToast(MeshBuffer buffer, string text, int top, int scale)
        {
            const int padding = 5;
            int width = PixelFont.Measure(text) * scale + 2 * padding + 4;
            int height = PixelFont.LineHeight * scale + 2 * padding;
            var rect = new RectInt(-width / 2, top - height, width, height);
            AddPanel(buffer, rect, 2, InkSurface.Ink, InkSurface.Paper);
            AddCenteredText(buffer, text, 0, rect.y + padding + PixelFont.Below * scale, scale, InkSurface.Paper);
            return rect;
        }

        /// <summary>Satırları ortalanmış bir panel olarak ekler; ilk satır büyük (başlık) yazılır.</summary>
        public static RectInt AddMessagePanel(MeshBuffer buffer, IReadOnlyList<string> lines, int titleScale, int bodyScale)
        {
            const int padding = 10;
            const int gap = 6;
            int width = 0;
            int height = 0;
            for (int i = 0; i < lines.Count; i++)
            {
                int scale = i == 0 ? titleScale : bodyScale;
                width = Mathf.Max(width, PixelFont.Measure(lines[i]) * scale);
                height += PixelFont.LineHeight * scale + (i > 0 ? gap : 0);
            }
            var rect = new RectInt(-(width / 2) - padding, -(height / 2) - padding, width + 2 * padding, height + 2 * padding);
            AddPanel(buffer, rect, 2, InkSurface.Ink, InkSurface.Paper);

            int top = rect.yMax - padding;
            for (int i = 0; i < lines.Count; i++)
            {
                int scale = i == 0 ? titleScale : bodyScale;
                top -= PixelFont.LineHeight * scale + (i > 0 ? gap : 0);
                // Satırın tabanı: alt çengel satırı kadar yukarı.
                AddCenteredText(buffer, lines[i], 0, top + PixelFont.Below * scale, scale, InkSurface.Paper);
            }
            return rect;
        }
    }
}
