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
    /// Yalnızca çizer; kural kararı vermez. Örtüler (halka, ⊘, ışıldama, enerji) <see cref="OverlayMeshBuilder"/>'da. Aynı karo, aynı paletle her zaman aynı mesh'i verir.
    /// Mesh hücre boyutu 1 için üretilir; görünüm nesnesi boyuta göre ölçeklenir.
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

        private const float SingleSymbolSize = 1.4f;
        private const float BlockSymbolSize = 1.5f;
        private const float FullBlockSymbolSize = 2.2f;
        private const float TrackClearance = 0.04f;

        /// <summary>Karonun mesh'ini üretir. Çağıran mesh'i işi bitince yok etmelidir.</summary>
        public static Mesh BuildMesh(Tile tile, TilePalette palette)
        {
            return BuildMesh(tile, palette, CellShape.Regular);
        }

        /// <summary>
        /// Karonun verilen hücre şeklindeki mesh'i (organik beşgen; şekil boyut 1 için, boşluksuz). Düzenli şekil
        /// <see cref="BuildMesh(Tile, TilePalette)"/> ile aynı mesh'i verir. Çağıran mesh'i işi bitince yok etmelidir.
        /// </summary>
        /// <param name="openWalls">Yan yüzü çizilmeyecek kenarlar (bit i): köprüyle komşuya birleşen kenar
        /// (<see cref="SeamLayer"/>); altta kalan duvar dikişte piksel piksel sızmasın.</param>
        public static Mesh BuildMesh(Tile tile, TilePalette palette, CellShape shape, int openWalls = 0)
        {
            RequirePalette(palette);
            var buffer = new MeshBuffer();
            Build(buffer, tile, palette, shape, openWalls);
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

        /// <summary>
        /// Eldeki karonun döndürme anı (Kahire: beşgenin dönme simetrisi yoktur, döndürme içeriği kenar boyunca kaydırır):
        /// her sembol, <paramref name="steps"/> adım önceki diliminden yeni dilimine doğru <paramref name="t"/> (0..1)
        /// kadar ilerlemiş çizilir. Dilim çizgileri kayma bitince görünür. Çağıran mesh'i işi bitince yok etmelidir.
        /// </summary>
        public static Mesh BuildSlidingMesh(Tile tile, TilePalette palette, CellShape shape, int steps, float t)
        {
            RequirePalette(palette);
            var buffer = new MeshBuffer();
            CellShape body = shape.Inset(palette.Gap);
            AddBaseBody(buffer, tile, palette, body);
            const int n = TileGeometry.SliceCount;
            // Kayan semboller durağan karodakiyle aynı düzende (2026-11-24): blok başına tek sembol ya da hiç sembol; yoksa
            // döndürürken dilim başına semboller görünüp sonra tek sembole çöküyordu.
            if (StylePrototype.Symbols != StylePrototype.SymbolMode.None)
            {
                bool perRun = StylePrototype.Symbols == StylePrototype.SymbolMode.PerRun;
                List<(int start, int length)> blocks = perRun ? Runs(tile) : null;
                int count = perRun ? blocks.Count : n;
                for (int k = 0; k < count; k++)
                {
                    int i = perRun ? blocks[k].start : k;
                    int length = perRun ? blocks[k].length : 1;
                    EdgeType type = tile.GetEdge(i);
                    if (!SymbolShapes.HasSymbol(type))
                    {
                        continue;
                    }
                    int from = ((i - steps) % n + n) % n;
                    PlaceRunSymbol(null, tile, type, i, length, palette, body, out Vector3 target, out float size);
                    PlaceRunSymbol(null, tile, type, from, length, palette, body, out Vector3 start, out float startSize);
                    AddSymbolAt(buffer, type, Vector3.Lerp(start, target, t), Mathf.Lerp(startSize, size, t), palette);
                }
            }
            AddTrackBody(buffer, tile, palette, body);
            return buffer.ToMesh("Kayan karo");
        }

        /// <summary>Karonun tamamını verilen hücre şekliyle (boyut 1, boşluksuz) biriktiriciye ekler.</summary>
        public static void Build(MeshBuffer buffer, Tile tile, TilePalette palette, CellShape shape, int openWalls = 0)
        {
            RequireBuffer(buffer);
            RequirePalette(palette);

            CellShape body = shape.Inset(palette.Gap); // boşluk bir kez açılır
            AddBaseBody(buffer, tile, palette, body, openWalls);
            // 1-bit döneminin koyu dilim şeridi (siyah zeminde siluet için) Bauhaus'ta yok: zemin açık, yan yüz kömür.
            if (StylePrototype.Dividers)
            {
                AddSliceDividers(buffer, tile, palette, body);
            }
            AddSymbolsBody(buffer, tile, palette, body);
            AddTrackBody(buffer, tile, palette, body);
            if (tile.CountOf(EdgeType.Adaptive) > 0)
            {
                AddAdaptiveStar(buffer, palette, tile.IsAdaptive ? 2f : 1f);
            }
        }

        /// <summary>
        /// Bukalemun karonun ortasındaki yıldız. Bütün kenarları renk aldıktan sonra da durur (o zaman
        /// <see cref="SeamLayer"/> çizer): renkler karonun içinden birleşir, oyuncu bunu yıldızdan tanır.
        /// </summary>
        public static void AddAdaptiveStar(MeshBuffer buffer, TilePalette palette, float size = 1f)
        {
            float height = palette.TrackHeight + 0.014f; // Hat göbeğinin üstünde
            foreach (Vector2[] part in SymbolShapes.Star(0.22f * size, 0.1f * size))
            {
                PrimitiveShapes.ConvexPrism(buffer, part, Up(palette.Thickness), palette.CornerRadius, height, InkSurface.Ink, InkSurface.Ink);
            }
            foreach (Vector2[] part in SymbolShapes.Star(0.145f * size, 0.065f * size))
            {
                PrimitiveShapes.ConvexPrism(buffer, part, Up(palette.Thickness + height), palette.CornerRadius, 0.004f, InkSurface.TriangleColor, InkSurface.Ink);
            }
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

        /// <summary>Dilim ayırıcısının yarı genişliği (dünya birimi).</summary>
        private const float DividerHalfWidth = 0.02f; // en uzakta da kesiksiz düz çizgi

        /// <summary>Dilim ayırıcısının köşeye yaklaştığı en uzak oran: kalınlığıyla köşeden taşmasın.</summary>
        private const float DividerEnd = 0.93f;

        /// <summary>Dilim ayırıcısının merkezde bıraktığı boşluk (karo yarıçapına oran): altı çizgi ortada leke olmasın.</summary>
        private const float DividerHubGap = 0.14f;

        /// <summary>
        /// Farklı tip dilimlerin arasında ince çizgi (en az biri sembollüyse; Ege, 2026-11-18): tip sınırı düz kâğıt zeminde
        /// okunur. Aynı tip komşular arasında çizgi yoktur; her kenarın sembolü yine ayrıdır. Açık dilimler arasında mürekkep, iki koyu (Şimşek) dilim arasında
        /// kâğıt; açık ile koyu arası zaten zıt olduğundan çizilmez. Organik karoda çizgi dilim sınırının kıvrımını izler.
        /// </summary>
        private static void AddSliceDividers(MeshBuffer buffer, Tile tile, TilePalette palette, CellShape body)
        {
            const int n = TileGeometry.SliceCount;
            // Sembol halesinin üstünde, sembol yüzünün altında: hale çizgiyi kesmez, çizgi kesintisiz okunur.
            Vector3 lift = Up(DividerHeight(palette));
            for (int k = 0; k < n; k++)
            {
                EdgeType before = tile.GetEdge((k + n - 1) % n);
                EdgeType after = tile.GetEdge(k);
                if (before == after || (!SymbolShapes.HasSymbol(before) && !SymbolShapes.HasSymbol(after)))
                {
                    continue; // aynı tip komşular arasında çizgi yok (Ege, 2026-11-18): semboller yine ayrı
                }
                // Bauhaus (2026-11-20): iki renkli dilim arasında ince kırık beyaz çizgi; bir yanı kırık beyazsa renk farkı
                // yeterli, çizgi yok.
                if (!IsColored(TopSurface(before)) || !IsColored(TopSurface(after)))
                {
                    continue;
                }
                InkSurface color = InkSurface.Paper;
                Vector3 corner = body.CornerBefore(k);
                Vector3 start = corner * DividerHubGap;
                Vector3 end = corner * DividerEnd; // köşede gövdenin dışına taşmasın
                if (body.IsRegular)
                {
                    AddStrip(buffer, start, end, lift, color);
                }
                else
                {
                    Vector3 mid = SpokeMid(corner);
                    AddStrip(buffer, start, mid, lift, color);
                    AddStrip(buffer, mid, end, lift, color);
                }
            }
        }

        /// <summary>Dilim ayırıcısının yüksekliği: sembol halesinin üstü ile sembol yüzü arası.</summary>
        public static float DividerHeight(TilePalette palette)
        {
            return palette.Thickness + BorderLift + palette.SymbolHeight + SymbolLift * 0.5f;
        }

        private static void AddStrip(MeshBuffer buffer, Vector3 a, Vector3 b, Vector3 lift, InkSurface color)
        {
            Vector3 along = b - a;
            Vector3 side = new Vector3(-along.z, 0f, along.x).normalized * DividerHalfWidth;
            Vector3 cap = along.normalized * DividerHalfWidth; // uçlar birbirine biner, kıvrımda boşluk kalmaz
            buffer.AddQuadOutward(a - cap - side + lift, a - cap + side + lift, b + cap + side + lift, b + cap - side + lift,
                color, lift + Vector3.down);
        }

        /// <summary>
        /// Dilimin üst yüzünün rengi (<see cref="TilePalette.SliceSurface"/>). 1-bit döneminde her dilim düz kâğıttı; Bauhaus
        /// paletinde (2026-11-20) tipin rengidir.
        /// </summary>
        public static InkSurface TopSurface(EdgeType type)
        {
            // Bauhaus paleti (2026-11-20): dilim tipinin düz rengiyle dolar.
            return StylePrototype.ColorFields ? TilePalette.SliceSurface(type) : InkSurface.Paper;
        }

        // Gövde: boşluğu açılmış şekil.
        private static void AddBaseBody(MeshBuffer buffer, Tile tile, TilePalette palette, CellShape body, int openWalls = 0)
        {
            // Sembol açıklıkları (görsel tur 2): sembolün halesine değen desen motifi çizilmez; sembol temiz bir açıklıkta durur.
            var clearings = new Vector4[TileGeometry.SliceCount];
            foreach (var plan in PlanSymbols(tile, palette, body))
            {
                float radius = SymbolReach(plan.type, plan.size, palette) + ClearingMargin;
                for (int k = 0; k < plan.length; k++)
                {
                    Vector3 c = plan.anchor + Up(palette.Thickness);
                    clearings[(plan.start + k) % TileGeometry.SliceCount] = new Vector4(c.x, c.y, c.z, radius);
                }
            }
            Vector3 lift = Up(palette.Thickness);
            Vector3 interior = Up(palette.Thickness * 0.5f);

            // Kıvrımlı kenarda dilim iki üçgen, yan yüz iki dörtgendir (köşe → orta → köşe).
            int points = body.EdgePointCount;
            if (!body.IsRegular)
            {
                AddOrganicSlices(buffer, tile, body, lift, interior, clearings); // dilim sınırları da kıvrımlı (görsel tur 2)
            }
            for (int i = 0; i < TileGeometry.SliceCount && body.IsRegular; i++)
            {
                buffer.SetClearing(clearings[i]);
                InkSurface surface = TopSurface(tile.GetEdge(i));
                InkSurface before = TopSurface(tile.GetEdge((i + TileGeometry.SliceCount - 1) % TileGeometry.SliceCount));
                InkSurface after = TopSurface(tile.GetEdge((i + 1) % TileGeometry.SliceCount));
                bool symbol = SymbolShapes.HasSymbol(tile.GetEdge(i)); // sembollü dilimde desen her dilim sınırında kesilir
                for (int s = 0; s + 1 < points; s++)
                {
                    // Desen sınırları (görsel tur 2): dış kenar her zaman; merkezden köşeye uzanan çizgi yalnızca komşu
                    // dilimin deseni farklıysa. Aynı desenli dilimler arası çizgide motif kesilmez.
                    int mask = 2; // p_s → p_s+1: dış kenar
                    if (s == 0 && (before != surface || symbol)) mask |= 1;          // merkez → önceki köşe
                    if (s + 2 == points && (after != surface || symbol)) mask |= 4;  // sonraki köşe → merkez
                    buffer.AddTriangleOutward(
                        lift,
                        body.EdgePoint(i, s) + lift,
                        body.EdgePoint(i, s + 1) + lift,
                        surface, interior, mask);
                }
            }

            buffer.SetClearing(Vector4.zero);
            for (int i = 0; i < TileGeometry.SliceCount; i++)
            {
                for (int s = 0; s + 1 < points && (openWalls & (1 << i)) == 0; s++)
                {
                    Vector3 a = body.EdgePoint(i, s);
                    Vector3 b = body.EdgePoint(i, s + 1);
                    buffer.AddQuadOutward(a + lift, b + lift, b, a, TilePalette.SideSurfaceFor(tile.GetEdge(i)), interior);
                }
            }
        }

        /// <summary>Merkezden köşeye uzanan dilim sınırının ortasının en büyük yana kayması (organik karo).</summary>
        public const float SpokeBend = 0.07f; // sembol odası bunun için küçültülmez: hale sınırın üstünü temiz örter, sembol okunur kalır

        /// <summary>
        /// Organik karoda dilim sınırının (merkez → köşe k) kıvrım noktası: çizginin ortası, köşenin konumundan türeyen
        /// deterministik bir oranla dik yönde ±<see cref="SpokeBend"/> kaydırılır. Aynı hücre aynı kıvrımı verir.
        /// </summary>
        public static Vector3 SpokeMid(Vector3 corner)
        {
            unchecked
            {
                uint h = (uint)Mathf.RoundToInt(corner.x * 4096f) * 0x8DA6B343u ^ (uint)Mathf.RoundToInt(corner.z * 4096f) * 0xD8163841u;
                h ^= h >> 13;
                h *= 0x5BD1E995u;
                h ^= h >> 15;
                float u = (h & 0xFFFF) / 32767.5f - 1f; // −1..1
                Vector3 perpendicular = new Vector3(-corner.z, 0f, corner.x).normalized;
                return corner * 0.5f + perpendicular * (SpokeBend * u);
            }
        }

        // Organik karonun üst yüzü: her dilim, kıvrımlı sınırlarıyla (merkez → kıvrım → köşe → [kenar ortası] → köşe →
        // kıvrım → merkez) bir çokgendir; dilimin iç noktasından üçgenlenir. Desen sınırı maskesi çokgen kenarlarında.
        private static void AddOrganicSlices(MeshBuffer buffer, Tile tile, CellShape body, Vector3 lift, Vector3 interior,
            Vector4[] clearings)
        {
            const int n = TileGeometry.SliceCount;
            var mids = new Vector3[n];
            for (int k = 0; k < n; k++)
            {
                mids[k] = SpokeMid(body.CornerBefore(k));
            }
            var polygon = new List<Vector3>(8);
            var boundary = new List<bool>(8);
            for (int i = 0; i < n; i++)
            {
                InkSurface surface = TopSurface(tile.GetEdge(i));
                bool symbol = SymbolShapes.HasSymbol(tile.GetEdge(i)); // sembollü dilimde desen her dilim sınırında kesilir
                bool before = symbol || TopSurface(tile.GetEdge((i + n - 1) % n)) != surface;
                bool after = symbol || TopSurface(tile.GetEdge((i + 1) % n)) != surface;
                polygon.Clear();
                boundary.Clear();
                polygon.Add(Vector3.zero); boundary.Add(before);   // merkez → kıvrım
                polygon.Add(mids[i]); boundary.Add(before);        // kıvrım → köşe
                for (int s = 0; s + 1 < body.EdgePointCount; s++)
                {
                    polygon.Add(body.EdgePoint(i, s)); boundary.Add(true); // dış kenar parçaları
                }
                polygon.Add(body.CornerAfter(i)); boundary.Add(after);    // köşe → kıvrım
                polygon.Add(mids[(i + 1) % n]); boundary.Add(after);      // kıvrım → merkez
                Vector3 anchor = body.SliceAnchor(i);
                int count = polygon.Count;
                buffer.SetClearing(clearings[i]);
                for (int k = 0; k < count; k++)
                {
                    int previous = (k + count - 1) % count;
                    int next = (k + 1) % count;
                    buffer.AddTriangleOutward(anchor + lift, polygon[k] + lift, polygon[next] + lift,
                        surface, interior, boundary[k] ? 2 : 0,
                        polygon[previous] + lift, boundary[previous], polygon[(k + 2) % count] + lift, boundary[next]);
                }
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

        // Her kenarın kendi sembolü, kendi diliminde (Ege, 2026-11-18): yan yana aynı tip kenarlar birleşip büyük tek bir
        // sembol olmaz; her dilim ayrı okunur.
        private static void AddSymbolsBody(MeshBuffer buffer, Tile tile, TilePalette palette, CellShape body)
        {
            if (StylePrototype.Symbols == StylePrototype.SymbolMode.None)
            {
                return;
            }
            if (StylePrototype.Symbols == StylePrototype.SymbolMode.PerRun)
            {
                foreach ((int start, int length) in Runs(tile))
                {
                    EdgeType runType = tile.GetEdge(start);
                    if (SymbolShapes.HasSymbol(runType))
                    {
                        PlaceRunSymbol(buffer, tile, runType, start, length, palette, body);
                    }
                }
                return;
            }
            for (int i = 0; i < TileGeometry.SliceCount; i++)
            {
                EdgeType type = tile.GetEdge(i);
                if (!SymbolShapes.HasSymbol(type))
                {
                    continue;
                }
                PlaceRunSymbol(buffer, tile, type, i, 1, palette, body);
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
            PlaceRunSymbol(buffer, tile, type, start, length, palette, body, out _, out _);
        }

        // Bloğun sembolünü yerleştirir; buffer null ise yalnızca hesaplar.
        private static void PlaceRunSymbol(MeshBuffer buffer, Tile tile, EdgeType type, int start, int length,
            TilePalette palette, CellShape body, out Vector3 plannedAnchor, out float plannedSize)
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
                if (!body.IsRegular)
                {
                    // Organik dilimin sınırı kıvrımlı (SpokeMid): oda düz üçgenin iç çemberi değil, çizilen çokgenin içinde
                    // en geniş yer. Sembol oraya kayar ve oraya sığar; zemininden taşmaz (Ege, 2026-12-09).
                    anchor = RoomiestPoint(OrganicSlice(body, start), anchor, out roomRadius);
                    roomRadius -= SliceRoomMargin;
                }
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
            if (buffer != null)
            {
                AddSymbolAt(buffer, type, anchor, size, palette);
            }
            plannedAnchor = anchor;
            plannedSize = size;
        }

        // Karonun sembolleri (çizmeden): her blok için çapa ve boyut. Desen açıklığı için üst yüzden önce hesaplanır.
        private static List<(int start, int length, EdgeType type, Vector3 anchor, float size)> PlanSymbols(Tile tile,
            TilePalette palette, CellShape body)
        {
            var plans = new List<(int, int, EdgeType, Vector3, float)>();
            for (int i = 0; i < TileGeometry.SliceCount; i++)
            {
                EdgeType type = tile.GetEdge(i);
                if (!SymbolShapes.HasSymbol(type))
                {
                    continue;
                }
                PlaceRunSymbol(null, tile, type, i, 1, palette, body, out Vector3 anchor, out float size);
                plans.Add((i, 1, type, anchor, size));
            }
            return plans;
        }

        /// <summary>Sembol konturunun kalınlığı (dünya birimi; karo yarıçapı 1).</summary>
        public const float SymbolOutlineWidth = 0.016f;

        /// <summary>Sembolün çevresinde desensiz açıklık payı (halenin dışında).</summary>
        private const float ClearingMargin = 0.02f; // halenin az dışı: sembol desenden ayrı, temiz bir açıklıkta durur (Ege, 2026-11-18)

        /// <summary>
        /// Noktanın, merkez ile <paramref name="first"/>'ten başlayan <paramref name="count"/> dilimin oluşturduğu bölgenin
        /// sınırına uzaklığı (sınır parçalarına en kısa uzaklık).
        /// </summary>
        private static float RegionRoom(CellShape body, Vector3 point, int first, int count)
        {
            float room = float.MaxValue;
            Vector3 previous = Vector3.zero;
            for (int k = 0; k < count; k++)
            {
                int edge = (first + k) % TileGeometry.SliceCount;
                for (int s = 0; s < body.EdgePointCount; s++)
                {
                    if (k > 0 && s == 0)
                    {
                        continue; // önceki kenarın son noktası
                    }
                    Vector3 next = body.EdgePoint(edge, s);
                    room = Mathf.Min(room, SegmentDistance(point, previous, next));
                    previous = next;
                }
            }
            return Mathf.Min(room, SegmentDistance(point, previous, Vector3.zero));
        }

        /// <summary>Tek dilimlik sembolün yeri ve merkezden en uzak noktası (kontur dahil); çizmez. Testler için.</summary>
        public static void PlanSliceSymbol(Tile tile, int slice, TilePalette palette, CellShape body, out Vector3 anchor,
            out float reach)
        {
            RequirePalette(palette);
            EdgeType type = tile.GetEdge(slice);
            PlaceRunSymbol(null, tile, type, slice, 1, palette, body, out anchor, out float size);
            reach = SymbolReach(type, size, palette);
        }

        /// <summary>Sembolün, organik dilimin kıvrımlı sınırından en az uzaklığı (ayırıcı çizginin yarı genişliği).</summary>
        public const float SliceRoomMargin = DividerHalfWidth;

        /// <summary>
        /// Organik dilimin çizilen çokgeni (<see cref="AddOrganicSlices"/> ile aynı): merkez → kıvrım → dış kenar → kıvrım.
        /// </summary>
        public static List<Vector3> OrganicSlice(CellShape body, int slice)
        {
            const int n = TileGeometry.SliceCount;
            var polygon = new List<Vector3>(8) { Vector3.zero, SpokeMid(body.CornerBefore(slice)) };
            for (int s = 0; s < body.EdgePointCount; s++)
            {
                polygon.Add(body.EdgePoint(slice, s));
            }
            polygon.Add(SpokeMid(body.CornerBefore((slice + 1) % n)));
            return polygon;
        }

        /// <summary>Noktanın çokgen sınırına en kısa uzaklığı; nokta dışarıdaysa eksi.</summary>
        public static float PolygonRoom(List<Vector3> polygon, Vector3 point)
        {
            float room = float.MaxValue;
            bool inside = false;
            for (int k = 0, j = polygon.Count - 1; k < polygon.Count; j = k++)
            {
                Vector3 a = polygon[j], b = polygon[k];
                room = Mathf.Min(room, SegmentDistance(point, a, b));
                if ((a.z > point.z) != (b.z > point.z) && point.x < a.x + (point.z - a.z) * (b.x - a.x) / (b.z - a.z))
                {
                    inside = !inside;
                }
            }
            return inside ? room : -room;
        }

        // Çokgenin içinde, sınıra en uzak noktayı başlangıçtan tepe tırmanarak bulur (belirlenimci).
        private static Vector3 RoomiestPoint(List<Vector3> polygon, Vector3 start, out float room)
        {
            Vector3 best = start;
            room = PolygonRoom(polygon, best);
            for (float step = 0.04f; step > 0.002f; step *= 0.5f)
            {
                bool moved = true;
                for (int guard = 0; moved && guard < 40; guard++)
                {
                    moved = false;
                    for (int d = 0; d < 8; d++)
                    {
                        float angle = d * Mathf.PI * 0.25f;
                        Vector3 candidate = best + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * step;
                        float candidateRoom = PolygonRoom(polygon, candidate);
                        if (candidateRoom > room + 1e-5f)
                        {
                            best = candidate;
                            room = candidateRoom;
                            moved = true;
                        }
                    }
                }
            }
            return best;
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

            // Bauhaus (2026-11-20): sembol dilimin ortasında düz, kontursuz bir biçimdir. Hale dilimin renginde (görünmez),
            // yüz koyu dilimde kırık beyaz, açık dilimde (hardal, kırık beyaz) kömür.
            InkSurface slice = TopSurface(type);
            InkSurface face = IsDark(slice) ? InkSurface.Paper : InkSurface.Ink;
            InkSurface halo = slice;
            if (!StylePrototype.ColorFields)
            {
                face = TilePalette.SliceSurface(type); // kırık beyaz dilimde renkli sembol
            }
            else if (StylePrototype.SymbolColor == StylePrototype.SymbolInk.Paper)
            {
                face = InkSurface.Paper;
            }
            else if (StylePrototype.SymbolColor == StylePrototype.SymbolInk.Ink)
            {
                face = InkSurface.Ink;
            }

            float scale = SymbolScale(palette) * size;
            Vector3 anchor = anchorOnTop + Up(palette.Thickness);
            float border = palette.SymbolBorder / scale;
            if (StylePrototype.SymbolOutline)
            {
                // İnce koyu kontur (Ege, 2026-11-24): hale mürekkep renginde ve dar; yüzün çevresinde çizgi gibi okunur.
                halo = InkSurface.Ink;
                border = SymbolOutlineWidth / scale;
            }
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

        /// <summary>
        /// Yüzey koyu mu: üstündeki sembol kâğıt rengi olmalı. Paletin gerçek renginden karar verilir (2026-11-24, pastel
        /// palet): sembol, kâğıt ve mürekkepten hangisi yüzeyle daha çok kontrast yapıyorsa o olur.
        /// </summary>
        public static bool IsDark(InkSurface surface)
        {
            Color color;
            switch (surface)
            {
                case InkSurface.Ink:
                case InkSurface.InkDots: color = BauhausPalette.Ink; break;
                case InkSurface.CircleColor: color = BauhausPalette.Circle; break;
                case InkSurface.TriangleColor: color = BauhausPalette.Triangle; break;
                case InkSurface.SquareColor: color = BauhausPalette.Square; break;
                case InkSurface.PlusColor: color = BauhausPalette.Plus; break;
                case InkSurface.Planet: color = BauhausPalette.Planet; break;
                default: return false;
            }
            float surfaceLum = Luminance(color);
            float paper = Contrast(surfaceLum, Luminance(BauhausPalette.Paper));
            float ink = Contrast(surfaceLum, Luminance(BauhausPalette.Ink));
            return paper > ink;
        }

        private static float Luminance(Color c)
        {
            float Channel(float v) => v <= 0.03928f ? v / 12.92f : Mathf.Pow((v + 0.055f) / 1.055f, 2.4f);
            return 0.2126f * Channel(c.r) + 0.7152f * Channel(c.g) + 0.0722f * Channel(c.b);
        }

        private static float Contrast(float a, float b)
        {
            return (Mathf.Max(a, b) + 0.05f) / (Mathf.Min(a, b) + 0.05f);
        }

        /// <summary>Yüzey renkli ya da koyu mu (kırık beyaz değil): iki böyle dilim arasına ayırıcı çizgi gelir.</summary>
        public static bool IsColored(InkSurface surface)
        {
            return surface != InkSurface.Paper && surface != InkSurface.NeutralDots;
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
                // Beşgende kenar, merkezden kenar ortasına bakan yöne dik değildir: şerit her zaman ucu kenar doğrusunda biten
                // genel yoldan çizilir. Bauhaus (2026-11-20): tek kalın kömür çubuk; 1-bit dönemin iç kâğıt şeridi ve
                // traversleri kalktı (sadelik; çubuk ve göbek ray olarak okunur).
                AddOrganicTrackStrip(buffer, body, i, halfWidth, thickness, palette.TrackHeight, InkSurface.Ink);
            }

            PrimitiveShapes.ConvexPrism(buffer, HubPolygon(palette.HubRadius * radius), Up(thickness), 1f,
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
            if (body.IsBent)
            {
                AddBentTrackStrip(buffer, body, edge, direction, side, thickness, height, surface);
                return;
            }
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

        // Kıvrımlı kenarda şerit kapıda (orta noktada) kırılır: sol yarısı köşe → orta parçasında, sağ yarısı orta → köşe
        // parçasında biter. Uç içe kıvrılınca da boşluğa taşmasın diye iki dışbükey yarım olarak çizilir.
        private static void AddBentTrackStrip(MeshBuffer buffer, CellShape body, int edge, Vector3 direction, Vector3 side,
            float thickness, float height, InkSurface surface)
        {
            Vector3 port = body.Port(edge);
            Vector3 endLeft = StripEnd(side, direction, body.EdgePoint(edge, 0), port);
            Vector3 endRight = StripEnd(-side, direction, port, body.EdgePoint(edge, 2));
            var left = new[]
            {
                new Vector2(side.x, side.z),
                new Vector2(endLeft.x, endLeft.z),
                new Vector2(port.x, port.z),
                Vector2.zero,
            };
            var right = new[]
            {
                Vector2.zero,
                new Vector2(port.x, port.z),
                new Vector2(endRight.x, endRight.z),
                new Vector2(-side.x, -side.z),
            };
            PrimitiveShapes.ConvexPrism(buffer, left, Up(thickness), 1f, height, surface, surface);
            PrimitiveShapes.ConvexPrism(buffer, right, Up(thickness), 1f, height, surface, surface);
        }

        // Kenar çizgisi (start + direction·s) ile a–b doğrusunun kesişimi.
        private static Vector3 StripEnd(Vector3 start, Vector3 direction, Vector3 a, Vector3 b)
        {
            Vector3 along = b - a;
            return start + direction * (Cross2(a - start, along) / Cross2(direction, along));
        }

        private static float Cross2(Vector3 a, Vector3 b) => a.x * b.z - a.z * b.x;

        /// <summary>
        /// Çizgi göbeği: yuvarlak (Bauhaus, 2026-11-20: ince çizginin ucunda küçük bir daire; yerel çözünürlükte 24 kenar
        /// yuvarlak okunur), yönelimden bağımsız; x doğu, y kuzey.
        /// </summary>
        private static Vector2[] HubPolygon(float radius)
        {
            const int sides = 24;
            var points = new Vector2[sides];
            for (int i = 0; i < sides; i++)
            {
                float angle = -2f * Mathf.PI * (i + 0.5f) / sides; // saat yönünde
                points[i] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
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
