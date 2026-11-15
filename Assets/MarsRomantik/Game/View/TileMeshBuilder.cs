using System;
using System.Collections.Generic;
using MarsRomantik.Core.Tiles;
using UnityEngine;

namespace MarsRomantik.Game.View
{
    /// <summary>
    /// Bir karonun mesh'ini üretir (Backlog M0-4, M0-7). Görünüm 1-bit ve soyuttur: kalınlığı olan altıgen
    /// prizma; üst yüzü altı dilim, her dilim kendi kenar tipinin desenini taşır. Bitişik aynı tip kenarlar
    /// (blok) için bir sembol çizilir; blok büyüdükçe sembol büyür, tek tipli karoda ortada tek büyük sembol durur.
    /// Sembol açık dilimde siyah (beyaz halelı), koyu dilimde beyazdır (siyah halelı). Hat kenarları merkezde
    /// birleşen mürekkep şeritlerle çizilir.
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
        private const float MarkerInner = 0.84f;
        private const float MarkerLift = 0.02f;
        private const float BlockedBarHalfWidth = 0.06f;
        private const float GlowFrameHalfWidth = 0.075f;
        private const float GlowCoreHalfWidth = 0.035f;
        private const float BlockSymbolSize = 1.5f;
        private const float FullBlockSymbolSize = 2.2f;
        private const float TrackClearance = 0.04f;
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
            AddSymbols(buffer, tile, palette);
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
        /// Karonun bloklarını (bitişik aynı tip kenar koşularını; 5 ile 0 bitişik) bulur ve her blok için bir sembol
        /// çizer. Tek dilimlik blokta sembol dilimin ortasında, iki ve daha uzun blokta blok bölgesinin ortasında ve
        /// daha büyüktür; altısı aynı karoda karonun ortasında en büyük haliyle durur. Karoda hat varsa semboller
        /// merkezdeki göbeğe değmeyecek kadar küçültülür.
        /// </summary>
        public static void AddSymbols(MeshBuffer buffer, Tile tile, TilePalette palette)
        {
            RequireBuffer(buffer);
            RequirePalette(palette);

            foreach ((int start, int length) in Runs(tile))
            {
                EdgeType type = tile.GetEdge(start);
                if (!SymbolShapes.HasSymbol(type))
                {
                    continue;
                }
                PlaceRunSymbol(buffer, tile, type, start, length, palette);
            }
        }

        /// <summary>Tek dilimlik blok sembolü: dilimin iç teğet çemberinin ortasında, temel boyutta.</summary>
        public static void AddSymbol(MeshBuffer buffer, EdgeType type, int edgeIndex, TilePalette palette)
        {
            RequireBuffer(buffer);
            RequirePalette(palette);
            EdgeTypes.Validate(type);
            TileGeometry.EdgeDirection(edgeIndex); // indeksi doğrular
            AddSymbolAt(buffer, type, TileGeometry.SliceAnchor(edgeIndex, palette.CornerRadius), 1f, palette);
        }

        /// <summary>
        /// Karodaki bitişik aynı tip kenar koşuları (başlangıç indeksi, uzunluk), kenar indeksi sırasıyla. Altısı aynı
        /// karo tek koşudur (0, 6).
        /// </summary>
        public static List<(int start, int length)> Runs(Tile tile)
        {
            const int n = TileGeometry.SliceCount;
            var runs = new List<(int, int)>();
            int first = -1;
            for (int i = 0; i < n; i++)
            {
                if (tile.GetEdge(i) != tile.GetEdge((i + n - 1) % n))
                {
                    first = i;
                    break;
                }
            }
            if (first < 0)
            {
                runs.Add((0, n));
                return runs;
            }
            int start = first;
            int length = 1;
            for (int k = 1; k <= n; k++)
            {
                int i = (first + k) % n;
                if (k < n && tile.GetEdge(i) == tile.GetEdge(start))
                {
                    length++;
                }
                else
                {
                    runs.Add((start, length));
                    start = i;
                    length = 1;
                }
            }
            runs.Sort((a, b) => a.Item1.CompareTo(b.Item1));
            return runs;
        }

        private static void PlaceRunSymbol(MeshBuffer buffer, Tile tile, EdgeType type, int start, int length,
            TilePalette palette)
        {
            float radius = palette.CornerRadius;
            Vector3 anchor;
            float roomRadius; // bloğun içine sığan en büyük çemberin yarıçapı
            float target;
            if (length >= TileGeometry.SliceCount)
            {
                anchor = Vector3.zero;
                roomRadius = TileGeometry.Apothem(radius);
                target = FullBlockSymbolSize;
            }
            else if (length == 1)
            {
                anchor = TileGeometry.SliceAnchor(start, radius);
                roomRadius = TileGeometry.SliceInradius(radius);
                target = 1f;
            }
            else if (length % 2 == 0)
            {
                // Ortadaki iki dilimin oluşturduğu eşkenar dörtgenin ortası.
                int a = (start + length / 2 - 1) % TileGeometry.SliceCount;
                int b = (a + 1) % TileGeometry.SliceCount;
                anchor = (TileGeometry.SliceAnchor(a, radius) + TileGeometry.SliceAnchor(b, radius)) * 0.5f;
                roomRadius = TileGeometry.Apothem(radius) * 0.5f;
                target = BlockSymbolSize;
            }
            else
            {
                // Ortadaki dilimin yönünde, üç dilimlik yarım altıgenin iç çemberinin ortası.
                int middle = (start + length / 2) % TileGeometry.SliceCount;
                anchor = TileGeometry.EdgeDirection(middle) * (TileGeometry.Apothem(radius) * 0.5f);
                roomRadius = TileGeometry.Apothem(radius) * 0.5f;
                target = BlockSymbolSize;
            }

            float unitReach = SymbolReach(type, 1f, palette); // temel boyutta sembolün merkezden en uzak noktası
            float room = roomRadius;
            if (tile.CountOf(EdgeType.Track) > 0)
            {
                // Göbeğe ve şeritlere değmesin.
                room = Mathf.Min(room, anchor.magnitude - palette.HubRadius * radius - TrackClearance);
            }
            float size = Mathf.Max(1f, Mathf.Min(target, room / unitReach));
            AddSymbolAt(buffer, type, anchor, size, palette);
        }

        /// <summary>Sembolün, verilen boyut çarpanında (kontur dahil) merkezden en uzak noktası.</summary>
        private static float SymbolReach(EdgeType type, float size, TilePalette palette)
        {
            float scale = SymbolScale(palette) * size;
            float border = palette.SymbolBorder / scale;
            float reach = 0f;
            foreach (Vector2[] polygon in SymbolShapes.Of(type))
            {
                foreach (Vector2 point in PrimitiveShapes.Inflate(polygon, border))
                {
                    reach = Mathf.Max(reach, point.magnitude);
                }
            }
            return reach * scale;
        }

        /// <summary>
        /// Sembolü verilen noktaya (karonun üst yüzünde) çizer: genişletilmiş, yükseltilmiş bir hale ve üstünde düz
        /// sembol yüzü. Dilim açıksa yüz mürekkep, hale kâğıt; dilim koyuysa (Şimşek) tersi. Semboller dünyaya göre
        /// diktir.
        /// </summary>
        private static void AddSymbolAt(MeshBuffer buffer, EdgeType type, Vector3 anchorOnTop, float size, TilePalette palette)
        {
            Vector2[][] shape = SymbolShapes.Of(type);
            if (shape.Length == 0)
            {
                return;
            }

            bool darkSlice = IsDark(TilePalette.SliceSurface(type));
            InkSurface face = darkSlice ? InkSurface.Paper : InkSurface.Ink;
            InkSurface halo = darkSlice ? InkSurface.Ink : InkSurface.Paper;

            float scale = SymbolScale(palette) * size;
            Vector3 anchor = anchorOnTop + Up(palette.Thickness);
            float border = palette.SymbolBorder / scale;
            foreach (Vector2[] polygon in shape)
            {
                // Halenin yan yüzü de hale renginde: açık dilimde sembolün altında çizgi gibi görünen siyah kenar olmasın.
                PrimitiveShapes.ConvexPrism(buffer, PrimitiveShapes.Inflate(polygon, border), anchor + Up(BorderLift),
                    scale, palette.SymbolHeight, halo, halo);
            }
            foreach (Vector2[] polygon in shape)
            {
                PrimitiveShapes.ConvexPrism(buffer, polygon, anchor + Up(BorderLift + palette.SymbolHeight + SymbolLift),
                    scale, 0f, face, InkSurface.Ink);
            }
        }

        /// <summary>Yüzey çoğunlukla mürekkep mi (sembol üstünde kâğıt olmalı).</summary>
        public static bool IsDark(InkSurface surface)
        {
            return surface == InkSurface.Ink || surface == InkSurface.InkDots;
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
        /// Uyumlu kenar ışıldaması (Dorfromantik'teki "uyan kenar beyaz yanar"ın 1-bit karşılığı): uyumlu her kenarın
        /// çizgisinde, siyah çerçeveli kalın bir beyaz çizgi. <paramref name="height"/> yüksekliğinde, yukarı bakar.
        /// Karonun kenarında kalır; sembollere girmez.
        /// </summary>
        public static Mesh BuildEdgeGlowMesh(TilePalette palette, Core.Map.EdgeFit[] fits, float height)
        {
            RequirePalette(palette);
            if (fits == null || fits.Length != TileGeometry.SliceCount)
            {
                throw new ArgumentException("Altı kenar durumu gerekir.", nameof(fits));
            }

            // 1-bit'te "yanan" kenar kontrastla okunur: kenarın tam üstünde, iki karonun arasında, siyah çerçeveli kalın
            // bir beyaz çizgi. Hem açık dilimde (çerçeve) hem koyu dilimde (beyaz çekirdek) görünür.
            var buffer = new MeshBuffer();
            float radius = palette.CornerRadius;
            float edgeLine = 1f; // iki karonun ortak kenar çizgisi (boşluğun ortası)
            Vector3 frameLift = Up(height);
            Vector3 coreLift = Up(height + 0.003f);
            for (int i = 0; i < TileGeometry.SliceCount; i++)
            {
                if (fits[i] != Core.Map.EdgeFit.Match)
                {
                    continue;
                }
                AddEdgeBand(buffer, i, edgeLine - GlowFrameHalfWidth, edgeLine + GlowFrameHalfWidth, frameLift, InkSurface.Ink);
                AddEdgeBand(buffer, i, edgeLine - GlowCoreHalfWidth, edgeLine + GlowCoreHalfWidth, coreLift, InkSurface.Paper);
            }            return buffer.ToMesh("Uyum ışıldaması");
        }

        /// <summary>Enerji işaretinin zikzak sayısı ve konumu (köşe yarıçapına oran).</summary>
        public const int EnergyZigCount = 5;
        private const float EnergyInner = 0.8f;
        private const float EnergyOuter = 0.92f;
        private const float EnergyFrameHalfWidth = 0.035f;
        private const float EnergyCoreHalfWidth = 0.015f;

        /// <summary>
        /// Enerjili grup işareti (Backlog M2-3; 1-bit: renk değil desen): enerjili grubun her kenarının diliminde, kenar
        /// boyunca siyah çerçeveli beyaz bir zikzak (kıvılcım). <paramref name="edgeMask"/> bit i = kenar i. Zikzak dilimin
        /// dış kenarına yakın durur; sembole ve kenar çizgisindeki uyum ışıldamasına değmez. Karonun üst yüzünün az üstünde.
        /// </summary>
        public static Mesh BuildEnergyMesh(TilePalette palette, int edgeMask)
        {
            RequirePalette(palette);
            if (edgeMask < 0 || edgeMask >= 1 << TileGeometry.SliceCount)
            {
                throw new ArgumentOutOfRangeException(nameof(edgeMask), edgeMask, "Altı bitlik kenar maskesi gerekir.");
            }
            var buffer = new MeshBuffer();
            float radius = palette.CornerRadius;
            float top = palette.Thickness + Mathf.Max(palette.SymbolHeight, palette.TrackHeight);
            Vector3 frameLift = Up(top + 0.006f);
            Vector3 coreLift = Up(top + 0.009f);
            for (int i = 0; i < TileGeometry.SliceCount; i++)
            {
                if ((edgeMask & (1 << i)) == 0)
                {
                    continue;
                }
                Vector3 previous = ZigPoint(i, 0, radius);
                for (int k = 1; k <= EnergyZigCount + 1; k++)
                {
                    Vector3 next = ZigPoint(i, k, radius);
                    AddThickSegment(buffer, previous, next, EnergyFrameHalfWidth * radius, frameLift, InkSurface.Ink);
                    AddThickSegment(buffer, previous, next, EnergyCoreHalfWidth * radius, coreLift, InkSurface.Paper);
                    previous = next;
                }
            }
            return buffer.ToMesh("Enerji " + edgeMask);
        }

        // Kenar i boyunca zikzağın k. noktası: köşeler arasında eşit aralıklı, yarıçapı içte ve dışta sırayla.
        private static Vector3 ZigPoint(int edge, int k, float radius)
        {
            float t = 0.12f + 0.76f * k / (EnergyZigCount + 1);
            float r = radius * (k % 2 == 0 ? EnergyInner : EnergyOuter);
            return Vector3.Lerp(TileGeometry.CornerBefore(edge, r), TileGeometry.CornerAfter(edge, r), t);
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
        /// Kenar i boyunca, merkezden <paramref name="inner"/> ile <paramref name="outer"/> köşe yarıçapları arasında
        /// kalan düz şerit (altıgen halkanın bir kenarı).
        /// </summary>
        private static void AddEdgeBand(MeshBuffer buffer, int edge, float inner, float outer, Vector3 lift, InkSurface surface)
        {
            buffer.AddQuadOutward(
                TileGeometry.CornerBefore(edge, outer) + lift,
                TileGeometry.CornerAfter(edge, outer) + lift,
                TileGeometry.CornerAfter(edge, inner) + lift,
                TileGeometry.CornerBefore(edge, inner) + lift,
                surface, lift + Vector3.down);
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

        /// <summary>Merkezi verilen noktada, yukarı bakan düz bir çapraz çizgi (ekranda sol alttan sağ üste).</summary>
        private static void AddSlash(MeshBuffer buffer, float halfLength, float halfWidth, Vector3 center, InkSurface surface)
        {
            Vector3 a = new Vector3(1f, 0f, 1f).normalized;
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
