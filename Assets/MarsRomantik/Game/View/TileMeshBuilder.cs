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
        private const float SingleSymbolSize = 1.4f;
        private const float BlockSymbolSize = 1.5f;
        private const float FullBlockSymbolSize = 2.2f;
        private const float TrackClearance = 0.04f;
        private const float RailGap = 0.38f;   // ray arası kâğıt şeridin hat genişliğine oranı
        private const float RailLift = 0.002f; // kâğıt şerit mürekkebin az üstünde

        /// <summary>Karonun mesh'ini üretir. Çağıran mesh'i işi bitince yok etmelidir.</summary>
        public static Mesh BuildMesh(Tile tile, TilePalette palette)
        {
            return BuildMesh(tile, palette, CellShape.Regular);
        }

        /// <summary>
        /// Karonun verilen hücre şeklindeki mesh'i (organik altıgen; şekil boyut 1 için, boşluksuz). Düzenli şekil
        /// <see cref="BuildMesh(Tile, TilePalette)"/> ile aynı mesh'i verir. Çağıran mesh'i işi bitince yok etmelidir.
        /// </summary>
        public static Mesh BuildMesh(Tile tile, TilePalette palette, CellShape shape)
        {
            RequirePalette(palette);
            var buffer = new MeshBuffer();
            Build(buffer, tile, palette, shape);
            return buffer.ToMesh("Tile " + tile.PackedKey);
        }

        /// <summary>
        /// Karonun tamamını (gövde, semboller, hat) biriktiriciye ekler. Başlangıç karosu işaretsizdir; her Nötr karo
        /// gibi çizilir (Ege'nin kararı, 2026-11-15: halkası Daire'ye benziyordu).
        /// </summary>
        public static void Build(MeshBuffer buffer, Tile tile, TilePalette palette)
        {
            Build(buffer, tile, palette, CellShape.Regular);
        }

        /// <summary>Karonun tamamını verilen hücre şekliyle (boyut 1, boşluksuz) biriktiriciye ekler.</summary>
        public static void Build(MeshBuffer buffer, Tile tile, TilePalette palette, CellShape shape)
        {
            RequireBuffer(buffer);
            RequirePalette(palette);

            CellShape body = shape.Inset(palette.Gap); // boşluk bir kez açılır
            AddBaseBody(buffer, tile, palette, body);
            AddSymbolsBody(buffer, tile, palette, body);
            AddTrackBody(buffer, tile, palette, body);
        }

        /// <summary>
        /// Prizma gövdesi. Önce kenar indeksi sırasıyla altı üst dilim (birer üçgen, tipin deseniyle),
        /// sonra altı yan yüz (ikişer üçgen, dama) eklenir. Alt yüz çizilmez.
        /// </summary>
        public static void AddBase(MeshBuffer buffer, Tile tile, TilePalette palette)
        {
            AddBase(buffer, tile, palette, CellShape.Regular);
        }

        /// <summary>Prizma gövdesi, verilen hücre şekliyle (boyut 1, boşluksuz; boşluk paletten açılır).</summary>
        public static void AddBase(MeshBuffer buffer, Tile tile, TilePalette palette, CellShape shape)
        {
            RequireBuffer(buffer);
            RequirePalette(palette);
            AddBaseBody(buffer, tile, palette, shape.Inset(palette.Gap));
        }

        // Gövde: boşluğu açılmış şekil.
        private static void AddBaseBody(MeshBuffer buffer, Tile tile, TilePalette palette, CellShape body)
        {
            Vector3 lift = Up(palette.Thickness);
            Vector3 interior = Up(palette.Thickness * 0.5f);

            for (int i = 0; i < TileGeometry.SliceCount; i++)
            {
                buffer.AddTriangleOutward(
                    lift,
                    body.CornerBefore(i) + lift,
                    body.CornerAfter(i) + lift,
                    TilePalette.SliceSurface(tile.GetEdge(i)), interior);
            }

            for (int i = 0; i < TileGeometry.SliceCount; i++)
            {
                Vector3 a = body.CornerBefore(i);
                Vector3 b = body.CornerAfter(i);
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
            AddSymbols(buffer, tile, palette, CellShape.Regular);
        }

        /// <summary>Blok sembolleri, verilen hücre şeklinin dilimlerine yerleşmiş (boyut 1, boşluksuz).</summary>
        public static void AddSymbols(MeshBuffer buffer, Tile tile, TilePalette palette, CellShape shape)
        {
            RequireBuffer(buffer);
            RequirePalette(palette);
            AddSymbolsBody(buffer, tile, palette, shape.Inset(palette.Gap));
        }

        private static void AddSymbolsBody(MeshBuffer buffer, Tile tile, TilePalette palette, CellShape body)
        {
            foreach ((int start, int length) in Runs(tile))
            {
                EdgeType type = tile.GetEdge(start);
                if (!SymbolShapes.HasSymbol(type))
                {
                    continue;
                }
                PlaceRunSymbol(buffer, tile, type, start, length, palette, body);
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
            TilePalette palette, CellShape body)
        {
            float radius = palette.CornerRadius;
            Vector3 anchor;
            float roomRadius; // bloğun içine sığan en büyük çemberin yarıçapı
            float target;
            if (length >= TileGeometry.SliceCount)
            {
                anchor = Vector3.zero;
                roomRadius = body.MinApothem;
                target = FullBlockSymbolSize;
            }
            else if (length == 1)
            {
                anchor = body.SliceAnchor(start);
                roomRadius = body.SliceInradius(start);
                // Tek dilimlik blokta sembol dilime sığan en büyük boyutta (her şekil kendi sınırına kadar büyür):
                // küçük semboller okunur kalsın (Ege'nin kararı, 2026-11-15).
                target = SingleSymbolSize;
            }
            else if (length % 2 == 0)
            {
                // Ortadaki iki dilimin oluşturduğu eşkenar dörtgenin ortası.
                int a = (start + length / 2 - 1) % TileGeometry.SliceCount;
                int b = (a + 1) % TileGeometry.SliceCount;
                anchor = (body.SliceAnchor(a) + body.SliceAnchor(b)) * 0.5f;
                roomRadius = Mathf.Min(body.EdgeApothem(a), body.EdgeApothem(b)) * 0.5f;
                target = BlockSymbolSize;
            }
            else
            {
                // Ortadaki dilimin yönünde, üç dilimlik yarım altıgenin iç çemberinin ortası.
                int middle = (start + length / 2) % TileGeometry.SliceCount;
                int before = (middle + TileGeometry.SliceCount - 1) % TileGeometry.SliceCount;
                int after = (middle + 1) % TileGeometry.SliceCount;
                anchor = body.PortDirection(middle) * (body.EdgeApothem(middle) * 0.5f);
                roomRadius = Mathf.Min(body.EdgeApothem(middle),
                    Mathf.Min(body.EdgeApothem(before), body.EdgeApothem(after))) * 0.5f;
                target = BlockSymbolSize;
            }

            if (!body.IsRegular && length > 1 && length < TileGeometry.SliceCount)
            {
                // Organik dilimler simetrik değil: oda, çapanın bloğun orta dilimlerinden oluşan bölgenin sınırına
                // (kenarlar ve merkezden köşelere uzanan dilim çizgileri) uzaklığıdır (konsey incelemesi).
                int first = length % 2 == 0
                    ? (start + length / 2 - 1) % TileGeometry.SliceCount
                    : (start + length / 2 + TileGeometry.SliceCount - 1) % TileGeometry.SliceCount;
                roomRadius = RegionRoom(body, anchor, first, length % 2 == 0 ? 2 : 3);
            }

            float unitReach = SymbolReach(type, 1f, palette); // temel boyutta sembolün merkezden en uzak noktası
            float room = roomRadius;
            if (tile.CountOf(EdgeType.Track) > 0)
            {
                // Göbeğe ve şeritlere değmesin.
                room = Mathf.Min(room, anchor.magnitude - palette.HubRadius * radius - TrackClearance);
            }
            float fit = Mathf.Min(target, room / unitReach);
            // Düzenli dilimde temel boyut her zaman sığar (alt sınır 1 bugünkü görünüm). Organik dilim daralabilir:
            // sembol taşmasın diye alt sınır yoktur (konsey incelemesi; okunurluk QA'da Ege'yle ayarlanır).
            float size = body.IsRegular ? Mathf.Max(1f, fit) : ShrinkToFit(type, fit, room, palette);
            AddSymbolAt(buffer, type, anchor, size, palette);
        }

        /// <summary>
        /// Noktanın, merkez ile <paramref name="first"/>'ten başlayan <paramref name="count"/> dilimin oluşturduğu bölgenin
        /// sınırına uzaklığı (sınır parçalarına en kısa uzaklık).
        /// </summary>
        private static float RegionRoom(CellShape body, Vector3 point, int first, int count)
        {
            float room = float.MaxValue;
            Vector3 previous = Vector3.zero;
            for (int k = 0; k <= count; k++)
            {
                Vector3 corner = body.CornerBefore((first + k) % TileGeometry.SliceCount);
                room = Mathf.Min(room, SegmentDistance(point, previous, corner));
                previous = corner;
            }
            return Mathf.Min(room, SegmentDistance(point, previous, Vector3.zero));
        }

        private static float SegmentDistance(Vector3 p, Vector3 a, Vector3 b)
        {
            Vector3 ab = b - a;
            float t = Mathf.Clamp01(Vector3.Dot(p - a, ab) / Vector3.Dot(ab, ab));
            return (p - (a + ab * t)).magnitude;
        }

        /// <summary>
        /// Boyutu, sembol (kontur dahil) odaya sığana dek küçültür. Kontur boyutla ölçeklenmediğinden erişim boyutla
        /// doğrusal değildir (erişim ≈ a·boyut + kontur); doğrusal tahmin sonra adım adım doğrulanır.
        /// </summary>
        private static float ShrinkToFit(EdgeType type, float size, float room, TilePalette palette)
        {
            if (SymbolReach(type, size, palette) <= room)
            {
                return size;
            }
            float full = SymbolReach(type, 1f, palette);
            float half = SymbolReach(type, 0.5f, palette);
            float slope = (full - half) * 2f;
            float fitted = Mathf.Min(size, (room - (full - slope)) / slope);
            for (int k = 0; k < 20 && fitted > 0.05f && SymbolReach(type, fitted, palette) > room; k++)
            {
                fitted *= 0.97f;
            }
            return Mathf.Max(0.05f, fitted);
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
            AddTrack(buffer, tile, palette, CellShape.Regular);
        }

        /// <summary>
        /// Hat şeritleri, verilen hücre şeklinin kenar kapılarına uzanır (boyut 1, boşluksuz). Komşu karolar kenarı
        /// paylaştığından kapılar boşluğun iki yanında karşı karşıya düşer.
        /// </summary>
        public static void AddTrack(MeshBuffer buffer, Tile tile, TilePalette palette, CellShape shape)
        {
            RequireBuffer(buffer);
            RequirePalette(palette);
            AddTrackBody(buffer, tile, palette, shape.Inset(palette.Gap));
        }

        private static void AddTrackBody(MeshBuffer buffer, Tile tile, TilePalette palette, CellShape body)
        {
            if (tile.CountOf(EdgeType.Track) == 0)
            {
                return;
            }

            float radius = palette.CornerRadius;
            float thickness = palette.Thickness;
            float halfWidth = palette.TrackHalfWidth * radius;

            for (int i = 0; i < TileGeometry.SliceCount; i++)
            {
                if (tile.GetEdge(i) != EdgeType.Track)
                {
                    continue;
                }
                if (body.IsRegular)
                {
                    // Düzenli şekil bugünkü kutuyu birebir korur (kenar yöne dik olduğu için uç kenara paralel).
                    Vector3 direction = TileGeometry.EdgeDirection(i);
                    float apothem = body.PortDistance(i);
                    Vector3 center = direction * (apothem * 0.5f) + Up(thickness + palette.TrackHeight * 0.5f);
                    PrimitiveShapes.Box(buffer, center, TileGeometry.EdgeTangent(i), Vector3.up, direction,
                        new Vector3(halfWidth, palette.TrackHeight * 0.5f, apothem * 0.5f), InkSurface.Ink);
                    // Ray: ortada kâğıt şerit; hat iki mürekkep çizgi olarak okunur, karolar arası siyah dikişle
                    // karışmaz (gözden geçirme C2). Göbek ortadaki şeridin ucunu örter.
                    PrimitiveShapes.Box(buffer, center + Up(RailLift), TileGeometry.EdgeTangent(i), Vector3.up, direction,
                        new Vector3(halfWidth * RailGap, palette.TrackHeight * 0.5f, apothem * 0.5f), InkSurface.Paper);
                }
                else
                {
                    AddOrganicTrackStrip(buffer, body, i, halfWidth, thickness, palette.TrackHeight, InkSurface.Ink);
                    AddOrganicTrackStrip(buffer, body, i, halfWidth * RailGap, thickness + RailLift, palette.TrackHeight,
                        InkSurface.Paper);
                }
            }

            PrimitiveShapes.ConvexPrism(buffer, HexPolygon(palette.HubRadius * radius), Up(thickness), 1f,
                palette.TrackHeight + 0.01f, InkSurface.Ink, InkSurface.Ink);
        }

        /// <summary>
        /// Organik hücrede hat şeridi: merkezden kapıya uzanır, ucu kutu gibi kapıya dik değil, kenar doğrusunda biter
        /// (yoksa eğik kenarda bir köşesi boşluğa taşar; konsey incelemesi). Komşunun şeridi aynı kenarın öbür yanında
        /// biter.
        /// </summary>
        private static void AddOrganicTrackStrip(MeshBuffer buffer, CellShape body, int edge, float halfWidth,
            float thickness, float height, InkSurface surface)
        {
            Vector3 direction = body.PortDirection(edge);
            Vector3 side = new Vector3(-direction.z, 0f, direction.x) * halfWidth;
            Vector3 a = body.CornerBefore(edge);
            Vector3 along = body.CornerAfter(edge) - a;
            float denominator = Cross2(direction, along);
            Vector3 endLeft = side + direction * (Cross2(a - side, along) / denominator);
            Vector3 endRight = -side + direction * (Cross2(a + side, along) / denominator);
            var polygon = new[]
            {
                new Vector2(side.x, side.z),
                new Vector2(endLeft.x, endLeft.z),
                new Vector2(endRight.x, endRight.z),
                new Vector2(-side.x, -side.z),
            };
            PrimitiveShapes.ConvexPrism(buffer, polygon, Up(thickness), 1f, height, surface, surface);
        }

        private static float Cross2(Vector3 a, Vector3 b) => a.x * b.z - a.z * b.x;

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
            AddHexRing(buffer, shape, palette.CornerRadius, InkSurface.Checker);
            return buffer.ToMesh("Konulabilir hücre");
        }

        /// <summary>
        /// Eldeki karonun mevcut dönüşüyle konamayan hücre işareti (⊘): koyu (mürekkepte nokta) halka ve içinden
        /// geçen tek bir çapraz dama çizgi. Artı sembolüne (✚) benzememesi için tek çizgidir. Zemin düzeyinde, düzdür.
        /// </summary>
        public static Mesh BuildBlockedMarkerMesh(TilePalette palette)
        {
            return BuildBlockedMarkerMesh(palette, CellShape.Regular);
        }

        /// <summary>Kapalı hücre işareti (⊘), hücrenin (organik) şeklinde.</summary>
        public static Mesh BuildBlockedMarkerMesh(TilePalette palette, CellShape shape)
        {
            RequirePalette(palette);
            var buffer = new MeshBuffer();
            float radius = palette.CornerRadius;
            // Gerçek ⊘: düz beyaz halka ve çapraz çizgi, dither yok (gözden geçirme C3: dama desenli hali "yasak"
            // demiyordu, sönük bir hat parçası gibi okunuyordu).
            AddHexRing(buffer, shape, radius, InkSurface.Paper);
            AddSlash(buffer, radius * MarkerInner * 0.8f, radius * BlockedBarHalfWidth, Up(MarkerLift + 0.001f),
                InkSurface.Paper);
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
            return BuildEdgeGlowMesh(palette, fits, height, shape, InkSurface.Paper);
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
                throw new ArgumentException("Altı kenar durumu gerekir.", nameof(fits));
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
        private const float EnergyFrameHalfWidth = 0.05f; // desenli dilimde de seçilsin (konsey, desen incelemesi)
        private const float EnergyCoreHalfWidth = 0.015f;

        /// <summary>
        /// Enerjili grup işareti (Backlog M2-3; 1-bit: renk değil desen): enerjili grubun her kenarının diliminde, kenar
        /// boyunca siyah çerçeveli beyaz bir zikzak (kıvılcım). <paramref name="edgeMask"/> bit i = kenar i. Zikzak dilimin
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
            Vector3 coreLift = Up(top + 0.002f);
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
                    AddThickSegment(buffer, previous, next, EnergyFrameHalfWidth * radius, frameLift, InkSurface.Ink);
                    AddThickSegment(buffer, previous, next, EnergyCoreHalfWidth * radius, coreLift, InkSurface.Paper);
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
            return Vector3.Lerp(ring.CornerBefore(edge), ring.CornerAfter(edge), t);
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
            buffer.AddQuadOutward(
                outer.CornerBefore(edge) + lift,
                outer.CornerAfter(edge) + lift,
                inner.CornerAfter(edge) + lift,
                inner.CornerBefore(edge) + lift,
                surface, lift + Vector3.down);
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
