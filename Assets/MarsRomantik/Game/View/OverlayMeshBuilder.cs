using System;
using UnityEngine;

namespace MarsRomantik.Game.View
{
    /// <summary>
    /// Karonun üstüne ya da hücreye çizilen örtülerin mesh'leri (gözden geçirme D7: TileMeshBuilder'dan ayrıldı):
    /// konulabilir hücre halkası, kapalı hücre işareti (⊘), uyum ışıldaması ve görev vurgusu şeridi, enerji zikzağı.
    /// Hepsi hücre boyutu 1 için, hücre şekliyle (düzenli ya da organik) üretilir. Çağıran mesh'i işi bitince yok etmelidir.
    /// </summary>
    public static class OverlayMeshBuilder
    {
        private const float MarkerOuter = 0.9f;
        private const float MarkerInner = 0.84f;
        private const float MarkerLift = 0.02f;
        private const float GlowFrameHalfWidth = 0.075f;
        private const float GlowCoreHalfWidth = 0.035f;
        /// <summary>
        /// Konulabilir hücreyi gösteren düz altıgen halka (zemin düzeyinde, 1-bit gri). Çağıran mesh'i işi
        /// bitince yok etmelidir.
        /// </summary>
        public static Mesh BuildFrontierMarkerMesh(TilePalette palette)
        {
            return BuildFrontierMarkerMesh(palette, CellShape.Regular);
        }

        /// <summary>Konulabilir hücre halkası, hücrenin (organik) şeklinde: oyuncu karonun alacağı biçimi önceden görür.</summary>
        public static Mesh BuildFrontierMarkerMesh(TilePalette palette, CellShape shape)
        {
            RequirePalette(palette);
            var buffer = new MeshBuffer();
            AddHexRing(buffer, shape, palette.CornerRadius, InkSurface.Paper); // düz beyaz ince halka, dither yok (2026-11-18)
            return buffer.ToMesh("Konulabilir hücre");
        }

        /// <summary>
        /// Tutorial hedefi (2026-11-24): hücrenin şeklinde kalın nane halka, dışında ince koyu çerçeve. Görünüm halkayı
        /// nabız gibi büyütüp küçültür.
        /// </summary>
        public static Mesh BuildFocusRingMesh(TilePalette palette, CellShape shape)
        {
            RequirePalette(palette);
            var buffer = new MeshBuffer();
            float radius = palette.CornerRadius;
            Vector3 lift = Up(MarkerLift * 2f);
            for (int i = 0; i < TileGeometry.SliceCount; i++)
            {
                AddEdgeBand(buffer, i, shape.WithRadius(radius * 1.0f), shape.WithRadius(radius * 1.07f), lift, InkSurface.Ink);
                AddEdgeBand(buffer, i, shape.WithRadius(radius * 0.86f), shape.WithRadius(radius * 1.0f), lift + Up(0.001f),
                    InkSurface.PlusColor);
            }
            return buffer.ToMesh("Tutorial hedefi");
        }

        /// <summary>
        /// Eldeki karonun mevcut dönüşüyle konamayan hücre işareti (⊘): koyu (mürekkepte nokta) halka ve içinden
        /// geçen tek bir çapraz dama çizgi. Artı sembolüne (✚) benzememesi için tek çizgidir. Zemin düzeyinde, düzdür.
        /// </summary>
        public static Mesh BuildBlockedMarkerMesh(TilePalette palette)
        {
            return BuildBlockedMarkerMesh(palette, CellShape.Regular);
        }

        /// <summary>Kapalı hücre işaretinin dairesinin yarıçapı (köşe yarıçapına oran).</summary>
        public const float BlockedDiskRadius = 0.34f;

        // Hücrenin düzleminde (XZ) yukarı bakan düz daire.
        private static void AddFlatDisk(MeshBuffer buffer, float radius, Vector3 lift, InkSurface surface)
        {
            const int segments = 32;
            Vector3 below = lift + Vector3.down;
            Vector3 previous = new Vector3(radius, 0f, 0f) + lift;
            for (int i = 1; i <= segments; i++)
            {
                float angle = i * Mathf.PI * 2f / segments;
                Vector3 next = new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius) + lift;
                buffer.AddTriangleOutward(lift, previous, next, surface, below);
                previous = next;
            }
        }

        /// <summary>Kapalı hücre işareti (⊘), hücrenin (organik) şeklinde.</summary>
        public static Mesh BuildBlockedMarkerMesh(TilePalette palette, CellShape shape)
        {
            RequirePalette(palette);
            var buffer = new MeshBuffer();
            float radius = palette.CornerRadius;
            // Bauhaus (Ege, 2026-11-20): hücrenin ortasında küçük kırmızı bir daire ve içinde kısa kırık beyaz çapraz çizgi
            // (yasak işareti). Hücreyi baştan başa kesen beyaz halka ve çizgi yerine sade, sembolik bir işaret.
            float disk = radius * BlockedDiskRadius;
            AddFlatDisk(buffer, disk, Up(MarkerLift), InkSurface.SquareColor);
            AddSlash(buffer, disk * 0.62f, disk * 0.17f, Up(MarkerLift + 0.001f), InkSurface.Paper);
            return buffer.ToMesh("Kapalı hücre");
        }

        /// <summary>
        /// Uyumlu kenar ışıldaması (Dorfromantik'teki "uyan kenar beyaz yanar"ın 1-bit karşılığı): uyumlu her kenarın
        /// çizgisinde, siyah çerçeveli kalın bir beyaz çizgi. <paramref name="height"/> yüksekliğinde, yukarı bakar.
        /// Karonun kenarında kalır; sembollere girmez.
        /// </summary>
        public static Mesh BuildEdgeGlowMesh(TilePalette palette, Core.Map.EdgeFit[] fits, float height)
        {
            return BuildEdgeGlowMesh(palette, fits, height, CellShape.Regular);
        }

        /// <summary>Uyum ışıldaması, hücrenin (organik) ortak kenar çizgisinde.</summary>
        public static Mesh BuildEdgeGlowMesh(TilePalette palette, Core.Map.EdgeFit[] fits, float height, CellShape shape)
        {
            // Pastel (Ege, 2026-11-24): uyum çekirdeği nane yeşili; beyaz karoda beyaz çekirdek kayboluyordu.
            return BuildEdgeGlowMesh(palette, fits, height, shape, InkSurface.PlusColor);
        }

        /// <summary>
        /// Kenar şeridi, çekirdek yüzeyi seçilerek: uyum ışıldaması beyaz (kâğıt) çekirdekli; görevin açık kenar vurgusu
        /// (Backlog M3-4) gri (dama) çekirdekli, ki "uyuyor" ile "buraya büyüt" karışmasın.
        /// </summary>
        public static Mesh BuildEdgeGlowMesh(TilePalette palette, Core.Map.EdgeFit[] fits, float height, CellShape shape,
            InkSurface core)
        {
            RequirePalette(palette);
            if (fits == null || fits.Length != TileGeometry.SliceCount)
            {
                throw new ArgumentException("Beş kenar durumu gerekir.", nameof(fits));
            }

            // 1-bit'te "yanan" kenar kontrastla okunur: kenarın tam üstünde, iki karonun arasında, siyah çerçeveli kalın
            // bir beyaz çizgi. Hem açık dilimde (çerçeve) hem koyu dilimde (beyaz çekirdek) görünür.
            var buffer = new MeshBuffer();
            float radius = palette.CornerRadius;
            float edgeLine = 1f; // iki karonun ortak kenar çizgisi (boşluğun ortası)
            Vector3 frameLift = Up(height);
            Vector3 coreLift = Up(height + 0.003f);
            CellShape frameInner = shape.WithRadius(edgeLine - GlowFrameHalfWidth);
            CellShape frameOuter = shape.WithRadius(edgeLine + GlowFrameHalfWidth);
            CellShape coreInner = shape.WithRadius(edgeLine - GlowCoreHalfWidth);
            CellShape coreOuter = shape.WithRadius(edgeLine + GlowCoreHalfWidth);
            for (int i = 0; i < TileGeometry.SliceCount; i++)
            {
                if (fits[i] != Core.Map.EdgeFit.Match)
                {
                    continue;
                }
                AddEdgeBand(buffer, i, frameInner, frameOuter, frameLift, InkSurface.Ink);
                AddEdgeBand(buffer, i, coreInner, coreOuter, coreLift, core);
            }
            return buffer.ToMesh("Uyum ışıldaması");
        }

        /// <summary>Enerji işaretinin zikzak sayısı ve konumu (köşe yarıçapına oran).</summary>
        public const int EnergyZigCount = 5;
        private const float EnergyInner = 0.84f; // gözden geçirme C5: zikzak kenara yakın, sembollerden uzak
        private const float EnergyOuter = 0.92f; // dar organik köşede gövdeyi aşmasın
        private const float EnergyFrameHalfWidth = 0.028f; // Bauhaus (2026-11-20): tek renk ince zikzak; düz renkli dilimde seçilir

        /// <summary>
        /// Enerjili grup işareti (Backlog M2-3): enerjili grubun her kenarının diliminde, kenar boyunca ince kömür bir zikzak
        /// (kıvılcım; Bauhaus 2026-11-20: tek renk). <paramref name="edgeMask"/> bit i = kenar i. Zikzak dilimin
        /// dış kenarına yakın durur; sembole ve kenar çizgisindeki uyum ışıldamasına değmez. Karonun üst yüzünün az üstünde.
        /// </summary>
        public static Mesh BuildEnergyMesh(TilePalette palette, int edgeMask)
        {
            return BuildEnergyMesh(palette, edgeMask, CellShape.Regular);
        }

        /// <summary>Enerji zikzağı, hücrenin (organik) kenarları boyunca.</summary>
        public static Mesh BuildEnergyMesh(TilePalette palette, int edgeMask, CellShape shape)
        {
            RequirePalette(palette);
            if (edgeMask < 0 || edgeMask >= 1 << TileGeometry.SliceCount)
            {
                throw new ArgumentOutOfRangeException(nameof(edgeMask), edgeMask, "Altı bitlik kenar maskesi gerekir.");
            }
            var buffer = new MeshBuffer();
            float radius = palette.CornerRadius;
            // Karo yüzeyinin hemen üstünde, sembollerin altında: sembol ve halesi zikzağın üstünde kalır, zikzak
            // sembolü ezmez (gözden geçirme C5, Görsel Tasarımcı).
            float top = palette.Thickness;
            Vector3 frameLift = Up(top + 0.001f);
            CellShape inner = shape.WithRadius(radius * EnergyInner);
            CellShape outer = shape.WithRadius(radius * EnergyOuter);
            for (int i = 0; i < TileGeometry.SliceCount; i++)
            {
                if ((edgeMask & (1 << i)) == 0)
                {
                    continue;
                }
                Vector3 previous = ZigPoint(inner, outer, i, 0);
                for (int k = 1; k <= EnergyZigCount + 1; k++)
                {
                    Vector3 next = ZigPoint(inner, outer, i, k);
                    // Bauhaus (2026-11-20): kömür tek çizgi; 1-bit dönemin beyaz çekirdeği kalktı (sade, kalabalık değil).
                    AddThickSegment(buffer, previous, next, EnergyFrameHalfWidth * radius, frameLift, InkSurface.Ink);
                    previous = next;
                }
            }
            return buffer.ToMesh("Enerji " + edgeMask);
        }

        // Kenar i boyunca zikzağın k. noktası: köşeler arasında eşit aralıklı, yarıçapı içte ve dışta sırayla.
        private static Vector3 ZigPoint(CellShape inner, CellShape outer, int edge, int k)
        {
            float t = 0.12f + 0.76f * k / (EnergyZigCount + 1);
            CellShape ring = k % 2 == 0 ? inner : outer;
            return ring.PointAlongEdge(edge, t);
        }

        // İki nokta arasında yatay, kalın düz parça (yukarı bakan dörtgen).
        private static void AddThickSegment(MeshBuffer buffer, Vector3 a, Vector3 b, float halfWidth, Vector3 lift, InkSurface surface)
        {
            Vector3 along = (b - a).normalized;
            Vector3 side = new Vector3(-along.z, 0f, along.x) * halfWidth;
            Vector3 extend = along * halfWidth; // köşelerde boşluk kalmasın
            buffer.AddQuadOutward(a - extend + side + lift, b + extend + side + lift, b + extend - side + lift, a - extend - side + lift,
                surface, lift + Vector3.down);
        }

        /// <summary>
        /// Kenar i boyunca, iç ve dış şekil (aynı hücrenin farklı yarıçaplı ötelemeleri) arasında kalan düz şerit
        /// (halkanın bir kenarı).
        /// </summary>
        private static void AddEdgeBand(MeshBuffer buffer, int edge, CellShape inner, CellShape outer, Vector3 lift,
            InkSurface surface)
        {
            for (int s = 0; s + 1 < outer.EdgePointCount; s++)
            {
                buffer.AddQuadOutward(
                    outer.EdgePoint(edge, s) + lift,
                    outer.EdgePoint(edge, s + 1) + lift,
                    inner.EdgePoint(edge, s + 1) + lift,
                    inner.EdgePoint(edge, s) + lift,
                    surface, lift + Vector3.down);
            }
        }

        /// <summary>Zemin düzeyinde, hücrenin şeklinde düz halka.</summary>
        private static void AddHexRing(MeshBuffer buffer, CellShape shape, float radius, InkSurface surface)
        {
            Vector3 lift = Up(MarkerLift);
            CellShape outer = shape.WithRadius(radius * MarkerOuter);
            CellShape inner = shape.WithRadius(radius * MarkerInner);
            for (int i = 0; i < TileGeometry.SliceCount; i++)
            {
                AddEdgeBand(buffer, i, inner, outer, lift, surface);
            }
        }

        /// <summary>Merkezi verilen noktada, yukarı bakan düz bir çapraz çizgi (ekranda sol alttan sağ üste).</summary>
        private static readonly Vector3 SlashDirection = new Vector3(1f, 0f, 1f).normalized;

        // Merkezden verilen yönde şeklin sınırına uzaklık (şekil merkezden bakınca yıldız biçimli).
        private static float RayToOutline(CellShape shape, Vector3 direction)
        {
            float best = float.MaxValue;
            for (int i = 0; i < TileGeometry.SliceCount; i++)
            {
                for (int s = 0; s + 1 < shape.EdgePointCount; s++)
                {
                    Vector3 a = shape.EdgePoint(i, s);
                    Vector3 e = shape.EdgePoint(i, s + 1) - a;
                    float denominator = direction.x * e.z - direction.z * e.x;
                    if (Mathf.Abs(denominator) < 1e-6f)
                    {
                        continue;
                    }
                    float t = (a.x * e.z - a.z * e.x) / denominator;        // ışın boyunca
                    float u = (a.x * direction.z - a.z * direction.x) / denominator; // parça boyunca
                    if (t > 0f && u >= -1e-5f && u <= 1f + 1e-5f)
                    {
                        best = Mathf.Min(best, t);
                    }
                }
            }
            return best;
        }

        private static void AddSlash(MeshBuffer buffer, float halfLength, float halfWidth, Vector3 center, InkSurface surface)
        {
            Vector3 a = SlashDirection;
            Vector3 across = Vector3.Cross(Vector3.up, a).normalized;
            buffer.AddQuadOutward(
                center - a * halfLength - across * halfWidth,
                center + a * halfLength - across * halfWidth,
                center + a * halfLength + across * halfWidth,
                center - a * halfLength + across * halfWidth,
                surface, center + Vector3.down);
        }

        private static Vector3 Up(float height)
        {
            return new Vector3(0f, height, 0f);
        }

        private static void RequirePalette(TilePalette palette)
        {
            if (palette == null)
            {
                throw new ArgumentNullException(nameof(palette));
            }
        }
    }
}