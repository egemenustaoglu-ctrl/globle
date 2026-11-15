using System;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Tiles;
using UnityEngine;

namespace MarsRomantik.Game.View
{
    /// <summary>
    /// Bir karonun mesh'ini üretir (Backlog M0-4, M0-7). Görünüm 1-bit ve soyuttur: kalınlığı olan altıgen
    /// prizma; üst yüzü altı dilim, her dilim kendi kenar tipinin desenini taşır; dilimin üstünde tipin
    /// sembolü durur (kâğıt sembol, mürekkep kontur). Hat kenarları merkezde birleşen mürekkep şeritlerle
    /// çizilir.
    /// <para>
    /// Yalnızca çizer; kural kararı vermez. Aynı karo, aynı paletle her zaman aynı mesh'i verir.
    /// Mesh altıgen boyutu 1 için üretilir; görünüm nesnesi boyuta göre ölçeklenir.
    /// </para>
    /// </summary>
    public static class TileMeshBuilder
    {
        /// <summary>AddBase'in ilk eklediği üçgenler: kenar indeksi sırasıyla altı üst dilim.</summary>
        public const int TopTriangleCount = TileGeometry.SliceCount;

        /// <summary>AddBase'in eklediği toplam üçgen: 6 üst dilim + 6 yan yüz (ikişer üçgen).</summary>
        public const int BaseTriangleCount = TileGeometry.SliceCount * 3;

        /// <summary>
        /// Sembolün dilim iç teğet çemberine oranı (ölçek 1 iken). En büyük ölçekte (1,1), en geniş
        /// konturda ve en büyük boşlukta da sembol dilimin içinde kalacak biçimde seçildi.
        /// </summary>
        public const float SymbolFit = 0.72f;

        private const float BorderLift = 0.004f;
        private const float SymbolLift = 0.004f;
        private const float MarkerOuter = 0.9f;
        private const float MarkerInner = 0.8f;
        private const float MarkerLift = 0.02f;
        private const float BlockedBarHalfWidth = 0.06f;
        private const float PreviewInset = 0.7f;
        private const float PreviewBarHalfLength = 0.2f;
        private const float PreviewBarHalfWidth = 0.05f;
        private const float PreviewBarHalfHeight = 0.015f;
        private const float StartMarkOuter = 0.34f;
        private const float StartMarkInner = 0.2f;

        /// <summary>Karonun mesh'ini üretir. Çağıran mesh'i işi bitince yok etmelidir.</summary>
        public static Mesh BuildMesh(Tile tile, bool isStartTile, TilePalette palette)
        {
            RequirePalette(palette);
            var buffer = new MeshBuffer();
            Build(buffer, tile, isStartTile, palette);
            return buffer.ToMesh(isStartTile ? "Tile " + tile.PackedKey + " (başlangıç)" : "Tile " + tile.PackedKey);
        }

        /// <summary>Karonun tamamını (gövde, semboller, hat) biriktiriciye ekler.</summary>
        public static void Build(MeshBuffer buffer, Tile tile, bool isStartTile, TilePalette palette)
        {
            RequireBuffer(buffer);
            RequirePalette(palette);

            AddBase(buffer, tile, palette);
            if (isStartTile)
            {
                AddStartMark(buffer, palette);
            }
            for (int i = 0; i < TileGeometry.SliceCount; i++)
            {
                AddSymbol(buffer, tile.GetEdge(i), i, palette);
            }
            AddTrack(buffer, tile, palette);
        }

        /// <summary>
        /// Prizma gövdesi. Önce kenar indeksi sırasıyla altı üst dilim (birer üçgen, tipin deseniyle),
        /// sonra altı yan yüz (ikişer üçgen, dama) eklenir. Alt yüz çizilmez.
        /// </summary>
        public static void AddBase(MeshBuffer buffer, Tile tile, TilePalette palette)
        {
            RequireBuffer(buffer);
            RequirePalette(palette);

            float radius = palette.CornerRadius;
            Vector3 lift = Up(palette.Thickness);
            Vector3 interior = Up(palette.Thickness * 0.5f);

            for (int i = 0; i < TileGeometry.SliceCount; i++)
            {
                buffer.AddTriangleOutward(
                    lift,
                    TileGeometry.CornerBefore(i, radius) + lift,
                    TileGeometry.CornerAfter(i, radius) + lift,
                    TilePalette.SliceSurface(tile.GetEdge(i)), interior);
            }

            for (int i = 0; i < TileGeometry.SliceCount; i++)
            {
                Vector3 a = TileGeometry.CornerBefore(i, radius);
                Vector3 b = TileGeometry.CornerAfter(i, radius);
                buffer.AddQuadOutward(a + lift, b + lift, b, a, TilePalette.SideSurface, interior);
            }
        }

        /// <summary>
        /// Kenar tipinin sembolünü dilimin üstüne ekler: genişletilmiş mürekkep bir taban (yükseltilmiş;
        /// kontur ve gölge olur), üstünde düz kâğıt sembol. Kâğıt yüz tabanla aynı yükseklikte durduğu için
        /// eğik kamerada kontur dört yandan da görünür. Sembol dilimin iç teğet çemberinin içinde kalır ve
        /// dünyaya göre diktir. Nötr ve Hat için sembol yoktur.
        /// </summary>
        public static void AddSymbol(MeshBuffer buffer, EdgeType type, int edgeIndex, TilePalette palette)
        {
            RequireBuffer(buffer);
            RequirePalette(palette);
            EdgeTypes.Validate(type);

            Vector2[][] shape = SymbolShapes.Of(type);
            if (shape.Length == 0)
            {
                return;
            }

            float scale = SymbolScale(palette);
            Vector3 anchor = TileGeometry.SliceAnchor(edgeIndex, palette.CornerRadius) + Up(palette.Thickness);
            float border = palette.SymbolBorder / scale;

            foreach (Vector2[] polygon in shape)
            {
                PrimitiveShapes.ConvexPrism(buffer, PrimitiveShapes.Inflate(polygon, border), anchor + Up(BorderLift),
                    scale, palette.SymbolHeight, InkSurface.Ink, InkSurface.Ink);
            }
            foreach (Vector2[] polygon in shape)
            {
                PrimitiveShapes.ConvexPrism(buffer, polygon, anchor + Up(BorderLift + palette.SymbolHeight + SymbolLift),
                    scale, 0f, InkSurface.Paper, InkSurface.Ink);
            }
        }

        /// <summary>Birim sembol noktalarını dünya ölçüsüne çeviren çarpan.</summary>
        public static float SymbolScale(TilePalette palette)
        {
            RequirePalette(palette);
            return TileGeometry.SliceInradius(palette.CornerRadius) * SymbolFit * palette.SymbolScale;
        }

        /// <summary>
        /// Hat kenarlarını çizer: her hat kenarının orta noktasından merkeze uzanan mürekkep şerit ve merkezde
        /// altıgen bir göbek. Karoda hat kenarı yoksa hiçbir şey eklemez.
        /// </summary>
        public static void AddTrack(MeshBuffer buffer, Tile tile, TilePalette palette)
        {
            RequireBuffer(buffer);
            RequirePalette(palette);

            if (tile.CountOf(EdgeType.Track) == 0)
            {
                return;
            }

            float radius = palette.CornerRadius;
            float apothem = TileGeometry.Apothem(radius);
            float thickness = palette.Thickness;

            for (int i = 0; i < TileGeometry.SliceCount; i++)
            {
                if (tile.GetEdge(i) != EdgeType.Track)
                {
                    continue;
                }
                Vector3 direction = TileGeometry.EdgeDirection(i);
                Vector3 center = direction * (apothem * 0.5f) + Up(thickness + palette.TrackHeight * 0.5f);
                PrimitiveShapes.Box(buffer, center, TileGeometry.EdgeTangent(i), Vector3.up, direction,
                    new Vector3(palette.TrackHalfWidth * radius, palette.TrackHeight * 0.5f, apothem * 0.5f), InkSurface.Ink);
            }

            PrimitiveShapes.ConvexPrism(buffer, HexPolygon(palette.HubRadius * radius), Up(thickness), 1f,
                palette.TrackHeight + 0.01f, InkSurface.Ink, InkSurface.Ink);
        }

        /// <summary>Başlangıç karosu: kenarı boyunca mürekkep çerçeve ve merkezde hedef biçimli işaret.</summary>
        public static void AddStartMark(MeshBuffer buffer, TilePalette palette)
        {
            RequireBuffer(buffer);
            RequirePalette(palette);

            float radius = palette.CornerRadius;
            float inner = radius - palette.StartFrameWidth;
            Vector3 lift = Up(palette.Thickness + BorderLift);

            for (int i = 0; i < TileGeometry.SliceCount; i++)
            {
                buffer.AddQuadOutward(
                    TileGeometry.CornerBefore(i, radius) + lift,
                    TileGeometry.CornerAfter(i, radius) + lift,
                    TileGeometry.CornerAfter(i, inner) + lift,
                    TileGeometry.CornerBefore(i, inner) + lift,
                    InkSurface.Ink, lift + Vector3.down);
            }

            PrimitiveShapes.ConvexPrism(buffer, HexPolygon(StartMarkOuter * radius), lift, 1f, 0f,
                InkSurface.Ink, InkSurface.Ink);
            PrimitiveShapes.ConvexPrism(buffer, HexPolygon(StartMarkInner * radius), Up(palette.Thickness + SymbolLift), 1f,
                palette.SymbolHeight, InkSurface.Paper, InkSurface.Ink);
        }

        /// <summary>
        /// Konulabilir hücreyi gösteren düz altıgen halka (zemin düzeyinde, 1-bit gri). Çağıran mesh'i işi
        /// bitince yok etmelidir.
        /// </summary>
        public static Mesh BuildFrontierMarkerMesh(TilePalette palette)
        {
            RequirePalette(palette);
            var buffer = new MeshBuffer();
            AddHexRing(buffer, palette.CornerRadius, InkSurface.Checker);
            return buffer.ToMesh("Konulabilir hücre");
        }

        /// <summary>
        /// Eldeki karonun mevcut dönüşüyle konamayan hücre işareti (⊘): koyu (mürekkepte nokta) halka ve içinden
        /// geçen tek bir çapraz dama çizgi. Artı sembolüne (✚) benzememesi için tek çizgidir. Zemin düzeyinde, düzdür.
        /// </summary>
        public static Mesh BuildBlockedMarkerMesh(TilePalette palette)
        {
            RequirePalette(palette);
            var buffer = new MeshBuffer();
            float radius = palette.CornerRadius;
            AddHexRing(buffer, radius, InkSurface.InkDots);
            AddSlash(buffer, radius * MarkerInner * 0.8f, radius * BlockedBarHalfWidth, Up(MarkerLift + 0.001f),
                InkSurface.Checker);
            return buffer.ToMesh("Kapalı hücre");
        }

        /// <summary>
        /// Eldeki karonun kenar uyumu önizlemesi (Backlog M1-2). Dorfromantik'teki gibi "hatalı" kenar yoktur: uyuşan
        /// kenar puan verir (grup birleşir, kusursuzluğa sayılır), uyuşmayan kenar yalnızca puan vermez. Bu yüzden
        /// yalnızca uyuşan kenarlar kâğıt çubukla (mürekkep konturlu) işaretlenir; uyuşmayan ve boş hücreye bakan
        /// kenarda işaret yoktur. Tek istisna hat kısıtıdır (Ege'nin kararı): hat çakışması, karo oraya konamadığı
        /// için çapraz dama çizgiyle (⊘'daki gibi) gösterilir. İşaretler <paramref name="height"/> yüksekliğinde,
        /// karonun kenarının içinde durur. Çağıran mesh'i işi bitince yok etmelidir.
        /// </summary>
        public static Mesh BuildEdgePreviewMesh(TilePalette palette, EdgeFit[] fits, float height)
        {
            RequirePalette(palette);
            if (fits == null || fits.Length != TileGeometry.SliceCount)
            {
                throw new ArgumentException("Altı kenar durumu gerekir.", nameof(fits));
            }

            var buffer = new MeshBuffer();
            float radius = palette.CornerRadius;
            float apothem = TileGeometry.Apothem(radius);
            for (int i = 0; i < TileGeometry.SliceCount; i++)
            {
                Vector3 direction = TileGeometry.EdgeDirection(i);
                Vector3 tangent = TileGeometry.EdgeTangent(i);
                Vector3 center = direction * (apothem * PreviewInset) + Up(height);
                Vector3 half = new Vector3(radius * PreviewBarHalfLength, PreviewBarHalfHeight, radius * PreviewBarHalfWidth);
                switch (fits[i])
                {
                    case EdgeFit.Open:
                    case EdgeFit.Mismatch: // puan vermez ama hata değildir; işaretlenmez
                        break;
                    case EdgeFit.Match:
                        PrimitiveShapes.Box(buffer, center, tangent, Vector3.up, direction,
                            half + new Vector3(palette.SymbolBorder, 0f, palette.SymbolBorder), InkSurface.Ink);
                        PrimitiveShapes.Box(buffer, center + Up(PreviewBarHalfHeight * 2f + 0.002f), tangent, Vector3.up, direction,
                            new Vector3(half.x, 0.001f, half.z), InkSurface.Paper);
                        break;

                    default: // TrackBlocked
                        AddSlash(buffer, radius * PreviewBarHalfLength, radius * PreviewBarHalfWidth, center, InkSurface.Checker,
                            (tangent + direction).normalized);
                        break;
                }
            }
            return buffer.ToMesh("Kenar önizlemesi");
        }

        /// <summary>Zemin düzeyinde düz altıgen halka.</summary>
        private static void AddHexRing(MeshBuffer buffer, float radius, InkSurface surface)
        {
            Vector3 lift = Up(MarkerLift);
            for (int i = 0; i < TileGeometry.SliceCount; i++)
            {
                buffer.AddQuadOutward(
                    TileGeometry.CornerBefore(i, radius * MarkerOuter) + lift,
                    TileGeometry.CornerAfter(i, radius * MarkerOuter) + lift,
                    TileGeometry.CornerAfter(i, radius * MarkerInner) + lift,
                    TileGeometry.CornerBefore(i, radius * MarkerInner) + lift,
                    surface, lift + Vector3.down);
            }
        }

        /// <summary>Merkezi verilen noktada, yukarı bakan düz bir çapraz çizgi (varsayılan yön: ekranda sol alttan sağ üste).</summary>
        private static void AddSlash(MeshBuffer buffer, float halfLength, float halfWidth, Vector3 center, InkSurface surface,
            Vector3? along = null)
        {
            Vector3 a = along ?? new Vector3(1f, 0f, 1f).normalized;
            Vector3 across = Vector3.Cross(Vector3.up, a).normalized;
            buffer.AddQuadOutward(
                center - a * halfLength - across * halfWidth,
                center + a * halfLength - across * halfWidth,
                center + a * halfLength + across * halfWidth,
                center - a * halfLength + across * halfWidth,
                surface, center + Vector3.down);
        }
        /// <summary>Karonun köşeleriyle aynı yönde duran (sivri uçlu) altıgen; x doğu, y kuzey.</summary>
        private static Vector2[] HexPolygon(float cornerRadius)
        {
            var points = new Vector2[TileGeometry.SliceCount];
            for (int i = 0; i < TileGeometry.SliceCount; i++)
            {
                Vector3 corner = TileGeometry.CornerBefore(i, cornerRadius);
                points[i] = new Vector2(corner.x, corner.z);
            }
            return points;
        }

        private static Vector3 Up(float height)
        {
            return new Vector3(0f, height, 0f);
        }

        private static void RequireBuffer(MeshBuffer buffer)
        {
            if (buffer == null)
            {
                throw new ArgumentNullException(nameof(buffer));
            }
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
