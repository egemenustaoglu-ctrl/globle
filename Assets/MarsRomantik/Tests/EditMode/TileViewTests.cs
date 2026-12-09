using System.Collections.Generic;
using System.IO;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Tiles;
using MarsRomantik.Game.Play;
using MarsRomantik.Game.Samples;
using MarsRomantik.Game.View;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>
    /// M0-4 ve M0-7 karo görünümü testleri: 1-bit yüzeyler, desenler, semboller, hat, piksel ekran,
    /// harita görünümü.
    /// </summary>
    public class TileViewTests
    {
        private const float Tolerance = 1e-4f;

        private static readonly EdgeType[] AllTypes =
        {
            EdgeType.Neutral, EdgeType.Circle, EdgeType.Triangle, EdgeType.Square,
            EdgeType.Cross, EdgeType.Bolt, EdgeType.Track,
        };

        private static readonly EdgeType[] SymbolTypes =
        {
            EdgeType.Circle, EdgeType.Triangle, EdgeType.Square, EdgeType.Cross, EdgeType.Bolt,
        };

        private static readonly Tile FiveDifferent = new Tile(
            EdgeType.Circle, EdgeType.Triangle, EdgeType.Square, EdgeType.Cross, EdgeType.Bolt);

        private TilePalette _palette;
        private readonly List<Object> _created = new List<Object>();
        private readonly List<MapView> _views = new List<MapView>();

        [SetUp]
        public void SetUp()
        {
            _palette = ScriptableObject.CreateInstance<TilePalette>();
            _created.Add(_palette);
        }

        [TearDown]
        public void TearDown()
        {
            StylePrototype.Reset(); // klasik görünümü deneyen testlerden sonra varsayılana dön
            // Editör modunda OnDestroy çağrılmaz; mesh'ler elle bırakılır.
            foreach (MapView view in _views)
            {
                if (view != null)
                {
                    view.ReleaseResources();
                }
            }
            _views.Clear();

            foreach (Object item in _created)
            {
                if (item != null)
                {
                    Object.DestroyImmediate(item);
                }
            }
            _created.Clear();
        }

        // ---------- Bauhaus renkleri (2026-11-20) ----------

        [Test]
        public void Surfaces_FourNeeds_HaveFourDifferentColors_KandinskyMapping()
        {
            // Kandinsky eşlemesi (claude/Arastirma/2026-11-20-bauhaus.md): mavi daire, sarı üçgen, kırmızı kare; Artı yeşil.
            Assert.AreEqual(InkSurface.CircleColor, TilePalette.SliceSurface(EdgeType.Circle));
            Assert.AreEqual(InkSurface.TriangleColor, TilePalette.SliceSurface(EdgeType.Triangle));
            Assert.AreEqual(InkSurface.SquareColor, TilePalette.SliceSurface(EdgeType.Square));
            Assert.AreEqual(InkSurface.PlusColor, TilePalette.SliceSurface(EdgeType.Cross));
            // Sayısal değerler shader'daki dallarla ve OneBit.shader başlık yorumuyla aynı (değiştirilirse ikisi birlikte).
            CollectionAssert.AreEqual(new[] { 0, 1, 10, 11, 12, 13, 14, 15, 16, 17 }, new[]
            {
                (int)InkSurface.Paper, (int)InkSurface.Ink, (int)InkSurface.CircleColor, (int)InkSurface.TriangleColor,
                (int)InkSurface.SquareColor, (int)InkSurface.PlusColor, (int)InkSurface.Planet, (int)InkSurface.Grid,
                (int)InkSurface.Muted, (int)InkSurface.Accent,
            });
            var colors = new HashSet<InkSurface>();
            foreach (EdgeType need in new[] { EdgeType.Circle, EdgeType.Triangle, EdgeType.Square, EdgeType.Cross })
            {
                InkSurface surface = TilePalette.SliceSurface(need);
                Assert.AreNotEqual(InkSurface.Paper, surface, need + " düz kâğıt olmamalı; grubu renk gösterir.");
                Assert.AreNotEqual(InkSurface.Ink, surface);
                Assert.IsTrue(colors.Add(surface), need + " rengi başka bir ihtiyaçla aynı.");
            }
            Assert.AreEqual(InkSurface.Ink, TilePalette.SliceSurface(EdgeType.Bolt), "Şimşek kömür dilim.");
            Assert.AreEqual(InkSurface.NeutralDots, TilePalette.SliceSurface(EdgeType.Neutral), "Nötr soluk noktalı kâğıt.");
            Assert.IsFalse(TileMeshBuilder.IsColored(InkSurface.NeutralDots), "Nötr renkli sayılmaz (ayırıcı çizgi yok).");
            foreach (EdgeType type in new[] { EdgeType.Neutral, EdgeType.Circle, EdgeType.Triangle, EdgeType.Square, EdgeType.Cross })
            {
                Assert.IsFalse(colors.Contains(TilePalette.SideSurfaceFor(type)), "Yan yüz bir ihtiyacın üst rengiyle karışmamalı.");
                Assert.AreNotEqual(TilePalette.SliceSurface(type), TilePalette.SideSurfaceFor(type), "Yan yüz üstten koyu");
            }
        }

        [Test]
        public void VectorFont_DrawsEveryCharacter_InsideItsBox_AndRendersAtLeastFullHd()
        {
            // Bauhaus yazısı (2026-11-20): piksel yazının her karakterinin vektörel çizimi var, gövde kutusundan taşmaz.
            foreach (char c in PixelFont.SupportedCharacters)
            {
                Assert.IsTrue(VectorFont.Supports(c), "Vektörel çizimi yok: " + c);
                var buffer = new MeshBuffer();
                VectorFont.AddText(buffer, c.ToString(), Vector2Int.zero, 1, InkSurface.Ink);
                Assert.Greater(buffer.Vertices.Count, 0, c.ToString());
                float width = PixelFont.CharWidth(c);
                foreach (Vector3 v in buffer.Vertices)
                {
                    Assert.GreaterOrEqual(v.x, -0.3f, c + " solda taşıyor");
                    Assert.LessOrEqual(v.x, width + 0.4f, c + " sağda taşıyor");
                    Assert.GreaterOrEqual(v.y, -PixelFont.Below - 0.4f, c + " aşağıda taşıyor");
                    Assert.LessOrEqual(v.y, PixelFont.GlyphHeight + PixelFont.Above + 0.4f, c + " yukarıda taşıyor");
                }
            }
            // En az Full HD: küçük pencerede hedef 1080 satır, oran korunur; büyük ekranda yerel.
            Assert.AreEqual(new Vector2Int(1920, 1080), PixelDisplay.RenderSize(960f, 540f, 640, 360));
            Assert.AreEqual(new Vector2Int(3840, 2160), PixelDisplay.RenderSize(3840f, 2160f, 640, 360));
        }

        [Test]
        public void TopSurface_IsTheTypeColor_ForEveryType()
        {
            foreach (EdgeType type in AllTypes)
            {
                Assert.AreEqual(TilePalette.SliceSurface(type), TileMeshBuilder.TopSurface(type), type.ToString());
            }
            var buffer = new MeshBuffer();
            TileMeshBuilder.AddBase(buffer, Tile.Uniform(EdgeType.Square), _palette);
            for (int i = 0; i < TileMeshBuilder.TopTriangleCount * 3; i++)
            {
                Assert.AreEqual(InkSurface.SquareColor, buffer.SurfaceAt(i), "Kare dilimi kırmızı.");
            }
        }

        [Test]
        public void Palette_SymbolsReadOnTheirSlice_AndColorsAreSoft()
        {
            // Sembol koyu dilimde kırık beyaz, açık dilimde (hardal, kırık beyaz) kömür: en az 2,5:1 parlaklık kontrastı.
            var colorOf = new Dictionary<InkSurface, Color>
            {
                { InkSurface.Paper, BauhausPalette.Paper }, { InkSurface.NeutralDots, BauhausPalette.Paper },
                { InkSurface.Ink, BauhausPalette.Ink },
                { InkSurface.CircleColor, BauhausPalette.Circle }, { InkSurface.TriangleColor, BauhausPalette.Triangle },
                { InkSurface.SquareColor, BauhausPalette.Square }, { InkSurface.PlusColor, BauhausPalette.Plus },
            };
            foreach (EdgeType type in AllTypes)
            {
                InkSurface slice = TileMeshBuilder.TopSurface(type);
                InkSurface symbol = TileMeshBuilder.IsDark(slice) ? InkSurface.Paper : InkSurface.Ink;
                float a = RelativeLuminance(colorOf[slice]);
                float b = RelativeLuminance(colorOf[symbol]);
                float contrast = (Mathf.Max(a, b) + 0.05f) / (Mathf.Min(a, b) + 0.05f);
                Assert.GreaterOrEqual(contrast, 2.5f, type + ": sembol dilimde okunmuyor (" + contrast + ")");
            }
            // Yumuşak ton: saf siyah ve saf beyaz yok; renkler aşırı doygun değil.
            Assert.Greater(BauhausPalette.Ink.r + BauhausPalette.Ink.g + BauhausPalette.Ink.b, 0.1f);
            Assert.Less(BauhausPalette.Paper.b, 0.99f);
            foreach (Color c in new[] { BauhausPalette.Circle, BauhausPalette.Triangle, BauhausPalette.Square, BauhausPalette.Plus })
            {
                Color.RGBToHSV(c, out _, out float s, out _);
                Assert.Less(s, 0.8f, "Renk aşırı doygun: " + c);
            }
        }

        [Test]
        public void Surfaces_InvalidEdgeType_Throws()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(() => TilePalette.SliceSurface((EdgeType)8));
            Assert.Throws<System.ArgumentOutOfRangeException>(() => SymbolShapes.Of((EdgeType)8));
        }

        [Test]
        public void Surfaces_EncodeAndDecode_RoundTrip()
        {
            foreach (InkSurface surface in System.Enum.GetValues(typeof(InkSurface)))
            {
                Assert.AreEqual(surface, MeshBuffer.Decode(MeshBuffer.Encode(surface)));
            }
        }

        // ---------- Geometri sözleşmesi ----------

        [Test]
        public void Geometry_EdgeMid_IsSharedWithTheNeighborCell()
        {
            // Gezegende kenarın iki köşesi komşuyla ortaktır: kenar i, komşunun karşı kenarıdır (ters yönde).
            var layout = new CellLayout(Planet.Get(Planet.DefaultSize), 1.0);
            foreach (CellCoord cell in new[] { CellCoord.Origin, TestKit.At(0), TestKit.At(1, 2), TestKit.Far })
            {
                for (int i = 0; i < CellEdges.Count; i++)
                {
                    CellCoord neighbor = cell.Neighbor((CellEdge)i);
                    int back = (int)CellEdges.Opposite((CellEdge)i);
                    Assert.Less((layout.Corner(cell, i) - layout.Corner(neighbor, (back + 1) % 5)).Length, 1e-9, cell + " kenar " + i);
                    Assert.Less((layout.Corner(cell, (i + 1) % 5) - layout.Corner(neighbor, back)).Length, 1e-9, cell + " kenar " + i);
                    Assert.Less(Vector3.Distance(TileGeometry.EdgeMid(i, 1f).normalized, TileGeometry.EdgeDirection(i)), Tolerance);
                }
            }
        }

        [Test]
        public void Geometry_ConsecutiveEdgesShareACorner()
        {
            for (int i = 0; i < TileGeometry.SliceCount; i++)
            {
                Vector3 after = TileGeometry.CornerAfter(i, 1f);
                Vector3 before = TileGeometry.CornerBefore((i + 1) % TileGeometry.SliceCount, 1f);
                Assert.Less(Vector3.Distance(after, before), Tolerance);
            }
        }

        [Test]
        public void Geometry_InvalidIndex_Throws()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(() => TileGeometry.EdgeDirection(5));
            Assert.Throws<System.ArgumentOutOfRangeException>(() => TileGeometry.EdgeDirection(-1));
        }

        // ---------- Prizma gövdesi ----------

        [Test]
        public void Base_TopSlices_UseEdgePatterns_InEdgeOrder()
        {
            var buffer = new MeshBuffer();
            TileMeshBuilder.AddBase(buffer, FiveDifferent, _palette);

            Assert.AreEqual(TileMeshBuilder.BaseTriangleCount, buffer.TriangleCount);
            for (int i = 0; i < TileMeshBuilder.TopTriangleCount; i++)
            {
                InkSurface expected = TileMeshBuilder.TopSurface(FiveDifferent.GetEdge(i)); // açık ihtiyaç dilimi düz kâğıt (2026-11-18)
                Vector3 centroid = Vector3.zero;
                for (int v = 0; v < 3; v++)
                {
                    int index = i * 3 + v;
                    Assert.AreEqual(expected, buffer.SurfaceAt(index), "Dilim " + i);
                    Assert.Less(Vector3.Distance(Vector3.up, buffer.Normals[index]), Tolerance, "Üst yüz yukarı bakmıyor.");
                    Assert.AreEqual(_palette.Thickness, buffer.Vertices[index].y, Tolerance);
                    centroid += buffer.Vertices[index] / 3f;
                }

                Vector3 flat = new Vector3(centroid.x, 0f, centroid.z).normalized;
                Assert.Less(Vector3.Distance(TileGeometry.EdgeDirection(i), flat), Tolerance,
                    "Dilim " + i + " kendi kenarının yönünde değil.");
            }
        }

        [Test]
        public void Base_SideFaces_AreVertical_Checkered_AndReachTheGround()
        {
            var buffer = new MeshBuffer();
            TileMeshBuilder.AddBase(buffer, FiveDifferent, _palette);

            bool reachesGround = false;
            for (int index = TileMeshBuilder.TopTriangleCount * 3; index < buffer.Vertices.Count; index++)
            {
                Assert.AreEqual(0f, buffer.Normals[index].y, Tolerance, "Yan yüz dik değil.");
                // Her kenarın yan yüzü (iki üçgen) o dilimin renginin koyu tonu (görsel tur, 2026-11-29).
                int edge = (index / 3 - TileMeshBuilder.TopTriangleCount) / 2;
                Assert.AreEqual(TilePalette.SideSurfaceFor(FiveDifferent.GetEdge(edge)), buffer.SurfaceAt(index));
                reachesGround |= Mathf.Abs(buffer.Vertices[index].y) < Tolerance;
            }
            Assert.IsTrue(reachesGround, "Yan yüzler zemine inmiyor; karo kalın görünmez.");
        }

        [Test]
        public void Base_RotatedTile_MovesSlicePatternsClockwise()
        {
            var tile = new Tile(EdgeType.Circle, EdgeType.Cross, EdgeType.Neutral, EdgeType.Track, EdgeType.Triangle);
            var original = new MeshBuffer();
            var rotated = new MeshBuffer();
            TileMeshBuilder.AddBase(original, tile, _palette);
            TileMeshBuilder.AddBase(rotated, tile.RotatedClockwise(), _palette);

            for (int i = 0; i < TileGeometry.SliceCount; i++)
            {
                int moved = (i + 1) % TileGeometry.SliceCount;
                Assert.AreEqual(original.SurfaceAt(i * 3), rotated.SurfaceAt(moved * 3), "Dilim " + i);
            }
        }

        // ---------- Semboller ----------

        [Test]
        public void Symbols_EveryElementHasOne_NeutralAndTrackHaveNone()
        {
            foreach (EdgeType type in AllTypes)
            {
                var buffer = new MeshBuffer();
                TileMeshBuilder.AddSymbol(buffer, type, 0, _palette);
                bool expected = type != EdgeType.Neutral && type != EdgeType.Track;
                Assert.AreEqual(expected, SymbolShapes.HasSymbol(type), type.ToString());
                Assert.AreEqual(expected, buffer.TriangleCount > 0, type + " sembolü beklenen gibi değil.");
            }
        }

        [Test]
        public void Symbols_UnitShapes_FitInsideMaxRadius()
        {
            foreach (EdgeType type in SymbolTypes)
            {
                foreach (Vector2[] polygon in SymbolShapes.Of(type))
                {
                    foreach (Vector2 point in polygon)
                    {
                        Assert.LessOrEqual(point.magnitude, SymbolShapes.MaxRadius + Tolerance, type + " " + point);
                    }
                }
            }
        }

        [Test]
        public void Symbols_StayInsideTheirSlice_AndOnTopOfTheTile()
        {
            AssertSymbolsInsideSlices();
        }

        [Test]
        public void Symbols_StayInsideTheirSlice_AtPaletteExtremes()
        {
            var serialized = new SerializedObject(_palette);
            serialized.FindProperty("symbolScale").floatValue = 1.1f;
            serialized.FindProperty("symbolBorder").floatValue = 0.04f;
            foreach (float gap in new[] { 0f, 0.1f })
            {
                serialized.FindProperty("gap").floatValue = gap;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                AssertSymbolsInsideSlices();
            }
        }

        [Test]
        public void Symbols_FaceContrastsWithItsSlice_AndIsRaised()
        {
            // Bauhaus (2026-11-20): koyu dilimde sembol yüzü kırık beyaz, açık dilimde kömür; hale dilimin renginde (kontursuz
            // düz biçim). En üstteki yüz sembolün yüzüdür. Klasik kural (varsayılanda 2026-11-24'ten beri yüz hep beyaz,
            // kontur koyu); TearDown varsayılana döner.
            StylePrototype.UseClassic();
            foreach (EdgeType type in SymbolTypes)
            {
                var buffer = new MeshBuffer();
                TileMeshBuilder.AddSymbol(buffer, type, 2, _palette);
                bool dark = TileMeshBuilder.IsDark(TileMeshBuilder.TopSurface(type));
                InkSurface expectedFace = dark ? InkSurface.Paper : InkSurface.Ink;
                InkSurface expectedHalo = TileMeshBuilder.TopSurface(type);

                float top = float.MinValue;
                InkSurface topSurface = InkSurface.Paper;
                for (int index = 0; index < buffer.Vertices.Count; index++)
                {
                    if (Vector3.Distance(Vector3.up, buffer.Normals[index]) < Tolerance && buffer.Vertices[index].y > top + 1e-5f)
                    {
                        top = buffer.Vertices[index].y;
                        topSurface = buffer.SurfaceAt(index);
                    }
                }
                bool hasHalo = false;
                for (int index = 0; index < buffer.Vertices.Count; index++)
                {
                    hasHalo |= Vector3.Distance(Vector3.up, buffer.Normals[index]) < Tolerance
                        && buffer.SurfaceAt(index) == expectedHalo && buffer.Vertices[index].y < top - 1e-5f;
                }
                Assert.AreEqual(expectedFace, topSurface, type + " sembolünün yüzü dilimle zıt değil.");
                Assert.IsTrue(hasHalo, type + " sembolünün halesi yok.");
                Assert.Greater(top, _palette.Thickness + _palette.SymbolHeight, type + " sembolü yükseltilmemiş.");
            }
        }

        [Test]
        public void Runs_FindBlocksAroundTheTile_IncludingTheWrap()
        {
            var tile = new Tile(EdgeType.Circle, EdgeType.Circle, EdgeType.Square, EdgeType.Neutral, EdgeType.Circle);
            var runs = TileMeshBuilder.Runs(tile);
            CollectionAssert.AreEquivalent(new[] { (2, 1), (3, 1), (4, 3) }, runs, "Kenar 4 ile 0 bitişiktir.");
            CollectionAssert.AreEqual(new[] { (0, 5) }, TileMeshBuilder.Runs(Tile.Uniform(EdgeType.Cross)));
        }

        [Test]
        public void Symbols_OnePerEdge_SameSize_NeverMergedIntoABiggerOne()
        {
            // Ege (2026-11-18): yan yana aynı tip kenarlar birleşip büyük tek sembol olmaz; her kenarın kendi sembolü.
            // Klasik görünümün kuralı (2026-11-24'ten beri varsayılanda sembol yok; aşağıda o da denenir).
            // Varsayılan (2026-11-24): aynı tipteki bitişik dilimler tek sembol taşır; beyaz yüz, koyu kontur.
            var oneSlice = new MeshBuffer();
            TileMeshBuilder.AddSymbols(oneSlice, new Tile(EdgeType.Circle, EdgeType.Neutral, EdgeType.Neutral, EdgeType.Neutral, EdgeType.Neutral), _palette);
            var threeSlices = new MeshBuffer();
            TileMeshBuilder.AddSymbols(threeSlices, new Tile(EdgeType.Circle, EdgeType.Circle, EdgeType.Circle, EdgeType.Neutral, EdgeType.Neutral), _palette);
            Assert.AreEqual(oneSlice.Vertices.Count, threeSlices.Vertices.Count, "Üç bitişik Daire tek sembol.");
            bool white = false, outline = false;
            for (int i = 0; i < threeSlices.Vertices.Count; i++)
            {
                white |= threeSlices.SurfaceAt(i) == InkSurface.Paper;
                outline |= threeSlices.SurfaceAt(i) == InkSurface.Ink;
            }
            Assert.IsTrue(white && outline, "Beyaz yüz ve koyu kontur.");
            StylePrototype.UseClassic();
            var cases = new[]
            {
                new Tile(EdgeType.Circle, EdgeType.Neutral, EdgeType.Neutral, EdgeType.Neutral, EdgeType.Neutral),
                new Tile(EdgeType.Circle, EdgeType.Circle, EdgeType.Neutral, EdgeType.Neutral, EdgeType.Neutral),
                new Tile(EdgeType.Circle, EdgeType.Circle, EdgeType.Circle, EdgeType.Neutral, EdgeType.Neutral),
                Tile.Uniform(EdgeType.Circle),
            };
            var widths = new List<float>();
            int singleCount = 0;
            foreach (Tile tile in cases)
            {
                var buffer = new MeshBuffer();
                TileMeshBuilder.AddSymbols(buffer, tile, _palette);
                int circles = tile.CountOf(EdgeType.Circle);
                if (circles == 1)
                {
                    singleCount = buffer.Vertices.Count;
                }
                Assert.AreEqual(singleCount * circles, buffer.Vertices.Count, tile + ": her kenara bir sembol.");
                var perSlice = new int[TileGeometry.SliceCount];
                float minX = float.MaxValue, maxX = float.MinValue;
                foreach (Vector3 vertex in buffer.Vertices)
                {
                    Assert.IsTrue(IsInsideCell(vertex, _palette.CornerRadius), tile + " sembolü karodan taşıyor.");
                    int slice = SliceOf(vertex);
                    Assert.IsTrue(slice < 0 || tile.GetEdge(slice) == EdgeType.Circle,
                        tile + " sembolü başka tipin dilimine taşıyor: " + vertex);
                    if (slice >= 0)
                    {
                        perSlice[slice]++;
                    }
                    if (SliceOf(vertex) == 0)
                    {
                        minX = Mathf.Min(minX, vertex.x);
                        maxX = Mathf.Max(maxX, vertex.x);
                    }
                }
                for (int i = 0; i < TileGeometry.SliceCount; i++)
                {
                    Assert.AreEqual(tile.GetEdge(i) == EdgeType.Circle, perSlice[i] > 0, tile + " dilim " + i);
                }
                widths.Add(maxX - minX);
            }
            for (int k = 1; k < widths.Count; k++)
            {
                Assert.AreEqual(widths[0], widths[k], 1e-3f, "Blok büyüdükçe sembol büyümez (kenar 0'ın sembolü).");
            }

            // Tek dilimlik sembol temel boyuttan (AddSymbol, boyut 1) belirgin büyük: dilime sığan en büyük boyut
            // (Ege'nin kararı, 2026-11-15: küçük semboller okunmuyordu).
            var baseBuffer = new MeshBuffer();
            TileMeshBuilder.AddSymbol(baseBuffer, EdgeType.Circle, 0, _palette);
            float baseMin = float.MaxValue, baseMax = float.MinValue;
            foreach (Vector3 vertex in baseBuffer.Vertices)
            {
                baseMin = Mathf.Min(baseMin, vertex.x);
                baseMax = Mathf.Max(baseMax, vertex.x);
            }
            Assert.Greater(widths[0], (baseMax - baseMin) * 1.15f, "Tek dilimlik sembol büyümeli.");
        }

        [Test]
        public void Symbols_StayInsideTheirBlock_ForGeneratedTiles_AtPaletteExtremes()
        {
            var serialized = new SerializedObject(_palette);
            serialized.FindProperty("symbolScale").floatValue = 1.1f;
            serialized.FindProperty("symbolBorder").floatValue = 0.04f;
            serialized.FindProperty("gap").floatValue = 0.1f;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            var random = new Core.Play.SeededRandom(3);
            for (int n = 0; n < 400; n++)
            {
                Tile tile = Core.Play.TileGenerator.Generate(random, Core.Play.GameConfig.Default);
                foreach ((int start, int length) in TileMeshBuilder.Runs(tile))
                {
                    Tile single = Tile.FromEdges(Mask(tile, start, length));
                    var buffer = new MeshBuffer();
                    TileMeshBuilder.AddSymbols(buffer, single, _palette);
                    foreach (Vector3 vertex in buffer.Vertices)
                    {
                        Assert.IsTrue(IsInsideCell(vertex, _palette.CornerRadius), tile + " sembolü karodan taşıyor.");
                        int slice = SliceOf(vertex);
                        Assert.IsTrue(slice < 0 || InRun(slice, start, length), tile + " bloğunun sembolü bloğun dışına taşıyor: " + vertex);
                    }
                }
            }
        }
        [Test]
        public void Symbols_DoNotRotateWithTheTile()
        {
            // Aynı tip farklı dilimlerde aynı biçimdedir: yalnızca yeri değişir (dünyaya göre dik).
            foreach (EdgeType type in SymbolTypes)
            {
                var first = new MeshBuffer();
                var other = new MeshBuffer();
                TileMeshBuilder.AddSymbol(first, type, 0, _palette);
                TileMeshBuilder.AddSymbol(other, type, 3, _palette);
                Vector3 shift = TileGeometry.SliceAnchor(3, _palette.CornerRadius) - TileGeometry.SliceAnchor(0, _palette.CornerRadius);

                Assert.AreEqual(first.Vertices.Count, other.Vertices.Count);
                for (int index = 0; index < first.Vertices.Count; index++)
                {
                    Assert.Less(Vector3.Distance(first.Vertices[index] + shift, other.Vertices[index]), 1e-3f,
                        type + " sembolü dilimle birlikte dönüyor.");
                }
            }
        }

        [Test]
        public void Symbols_SilhouettesDiffer_AtTheirRealPixelSize()
        {
            // Semboller en uzak yakınlaştırmadaki gerçek boyutlarına yakın, 12×12 piksellik bir ızgarada çizilir.
            // Her çift en az 6 pikselde ayrışmalı. Konseyin önerdiği "örtüşme ≤ %50" ölçütü daire ile kare
            // gibi doğası gereği çok örtüşen siluetlerde sağlanamaz; bu ölçüt okunuşa daha yakındır.
            const int grid = 12;
            for (int a = 0; a < SymbolTypes.Length; a++)
            {
                for (int b = a + 1; b < SymbolTypes.Length; b++)
                {
                    int different = 0;
                    for (int y = 0; y < grid; y++)
                    {
                        for (int x = 0; x < grid; x++)
                        {
                            var point = new Vector2(((x + 0.5f) / grid * 2f - 1f) * SymbolShapes.MaxRadius,
                                ((y + 0.5f) / grid * 2f - 1f) * SymbolShapes.MaxRadius);
                            if (SymbolShapes.Contains(SymbolTypes[a], point) != SymbolShapes.Contains(SymbolTypes[b], point))
                            {
                                different++;
                            }
                        }
                    }
                    Assert.GreaterOrEqual(different, 6, SymbolTypes[a] + " ile " + SymbolTypes[b] + " yalnızca " + different + " pikselde ayrışıyor.");
                }
            }
        }

        [Test]
        public void Symbols_AreLargeEnough_AtTheFarthestZoom()
        {
            // En uzak yakınlaştırmada, 360 piksellik ekranda, 55° eğik bakışla: sembolün (kontur dahil) kısa
            // kenarı en az 8 piksel. Varsayılan palette ve sembol ölçeğinin alt sınırında sınanır.
            float pixelsPerUnit = PixelDisplay.DefaultHeight / (2f * CameraController.DefaultMaxSize);
            float verticalFactor = Mathf.Sin(55f * Mathf.Deg2Rad); // yatay yüzeyin ekrandaki dikey kısalması
            var serialized = new SerializedObject(_palette);
            foreach (float symbolScale in new[] { 1f, 0.9f })
            {
                serialized.FindProperty("symbolScale").floatValue = symbolScale;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                float scale = TileMeshBuilder.SymbolScale(_palette);
                foreach (EdgeType type in SymbolTypes)
                {
                    float minX = float.MaxValue, maxX = float.MinValue, minY = float.MaxValue, maxY = float.MinValue;
                    foreach (Vector2[] polygon in SymbolShapes.Of(type))
                    {
                        foreach (Vector2 point in polygon)
                        {
                            minX = Mathf.Min(minX, point.x);
                            maxX = Mathf.Max(maxX, point.x);
                            minY = Mathf.Min(minY, point.y);
                            maxY = Mathf.Max(maxY, point.y);
                        }
                    }
                    float border = 2f * _palette.SymbolBorder;
                    float width = ((maxX - minX) * scale + border) * pixelsPerUnit;
                    float height = ((maxY - minY) * scale + border) * pixelsPerUnit * verticalFactor;
                    float shortSide = Mathf.Min(width, height);
                    Assert.GreaterOrEqual(shortSide, 8f, type + " (ölçek " + symbolScale + ") en uzakta kısa kenarı "
                        + shortSide.ToString("0.0") + " piksel.");
                }
            }
        }

        [Test]
        public void Shader_KnowsEverySurfaceValue()
        {
            // InkSurface ile shader'daki tablo aynı sözleşmeyi kullanmalı: değerler 0..Count−1 ve her biri için dal.
            var values = (InkSurface[])System.Enum.GetValues(typeof(InkSurface));
            Assert.AreEqual(MeshBuffer.SurfaceCount, values.Length);
            for (int i = 0; i < values.Length; i++)
            {
                Assert.AreEqual(i, (int)values[i], "Yüzey değerleri boşluksuz olmalı.");
            }

            string source = File.ReadAllText("Assets/MarsRomantik/Game/View/Shaders/OneBit.shader");
            for (int i = 0; i < MeshBuffer.SurfaceCount; i++)
            {
                StringAssert.Contains("surface < " + i + ".5", source, "Shader " + (InkSurface)i + " değerini tanımıyor.");
            }
        }
        [Test]
        public void Inflate_GrowsEveryEdgeOutward()
        {
            var square = new[] { new Vector2(-1f, -1f), new Vector2(1f, -1f), new Vector2(1f, 1f), new Vector2(-1f, 1f) };
            Vector2[] grown = PrimitiveShapes.Inflate(square, 0.5f);
            Assert.Less(Vector2.Distance(new Vector2(1.5f, 1.5f), grown[2]), Tolerance);

            System.Array.Reverse(square);
            grown = PrimitiveShapes.Inflate(square, 0.5f);
            Assert.Less(Vector2.Distance(new Vector2(-1.5f, -1.5f), grown[3]), Tolerance, "Köşe sırası ters olunca da dışarı büyümeli.");
        }

        // ---------- Hat ----------

        [Test]
        public void Track_NoTrackEdges_AddsNothing()
        {
            var buffer = new MeshBuffer();
            TileMeshBuilder.AddTrack(buffer, Tile.Uniform(EdgeType.Triangle), _palette);
            Assert.AreEqual(0, buffer.TriangleCount);
        }

        [Test]
        public void Track_StripsRunFromEdgeMidpointToCenter_InInk_AndAreRaised()
        {
            var tile = new Tile(EdgeType.Track, EdgeType.Neutral, EdgeType.Track, EdgeType.Neutral, EdgeType.Neutral);
            var buffer = new MeshBuffer();
            TileMeshBuilder.AddTrack(buffer, tile, _palette);

            float radius = _palette.CornerRadius;
            var reach = new float[TileGeometry.SliceCount];
            bool touchesCenter = false;
            float top = 0f;

            for (int index = 0; index < buffer.Vertices.Count; index++)
            {
                Vector3 vertex = buffer.Vertices[index];
                // Ray (gözden geçirme C2): kenarlar mürekkep, ortadaki dar şerit kâğıt; başka desen yok.
                Assert.IsTrue(buffer.SurfaceAt(index) == InkSurface.Ink || buffer.SurfaceAt(index) == InkSurface.Paper,
                    "Hat mürekkep raylar ve kâğıt aradan oluşmalı.");
                if (buffer.SurfaceAt(index) == InkSurface.Paper)
                {
                    // Şerit merkezden kenar ortasına gider: kâğıt, şeridin eksenine yakın kalır.
                    float side = Mathf.Min(Mathf.Abs(Vector3.Dot(new Vector3(vertex.x, 0f, vertex.z), Across(0))),
                        Mathf.Abs(Vector3.Dot(new Vector3(vertex.x, 0f, vertex.z), Across(2))));
                    Assert.Less(side, _palette.TrackHalfWidth * radius * 0.5f, "Kâğıt şerit rayların arasında kalmalı.");
                }
                Assert.IsTrue(IsInsideCell(vertex, radius), "Hat karonun dışına taşıyor: " + vertex);
                Assert.GreaterOrEqual(vertex.y, _palette.Thickness - Tolerance);
                var flat = new Vector3(vertex.x, 0f, vertex.z);
                touchesCenter |= flat.magnitude < 0.2f;
                top = Mathf.Max(top, vertex.y);
                for (int i = 0; i < TileGeometry.SliceCount; i++)
                {
                    reach[i] = Mathf.Max(reach[i], Vector3.Dot(flat, TileGeometry.EdgeDirection(i)));
                }
            }

            Assert.IsTrue(touchesCenter, "Şeritler merkezde birleşmiyor.");
            foreach (int track in new[] { 0, 2 })
            {
                Assert.GreaterOrEqual(reach[track], TileGeometry.EdgeMid(track, radius).magnitude - 0.01f, "Kenar " + track + " şeridi kenara ulaşmıyor.");
            }
            foreach (int plain in new[] { 1, 3, 4 })
            {
                Assert.Less(reach[plain], TileGeometry.EdgeMid(plain, radius).magnitude * 0.75f, "Hat olmayan kenar " + plain + " yönünde şerit var.");
            }
            Assert.Greater(top, _palette.Thickness + 0.01f, "Şerit yükseltilmiş değil.");
        }

        // ---------- Bütün mesh ----------

        [Test]
        public void Mesh_IsValid_ForEveryKindOfTile()
        {
            var tiles = new List<Tile> { FiveDifferent, FiveDifferent.RotatedClockwise(3) };
            foreach (EdgeType type in AllTypes)
            {
                tiles.Add(Tile.Uniform(type));
            }

            foreach (Tile tile in tiles)
            {
                var buffer = new MeshBuffer();
                TileMeshBuilder.Build(buffer, tile, _palette);

                Assert.Greater(buffer.TriangleCount, 0);
                Assert.AreEqual(0, buffer.Vertices.Count % 3);
                Assert.AreEqual(buffer.Vertices.Count, buffer.Normals.Count);
                Assert.AreEqual(buffer.Vertices.Count, buffer.Colors.Count);

                for (int index = 0; index < buffer.Vertices.Count; index++)
                {
                    Vector3 vertex = buffer.Vertices[index];
                    Assert.IsTrue(IsInsideCell(vertex, _palette.CornerRadius), tile + " karonun dışına taşıyor: " + vertex);
                    Assert.GreaterOrEqual(vertex.y, -Tolerance);
                    Assert.AreEqual(1f, buffer.Normals[index].magnitude, 1e-3f);
                    Assert.IsTrue(System.Enum.IsDefined(typeof(InkSurface), buffer.SurfaceAt(index)));
                }
            }
        }

        [Test]
        public void Mesh_SameTile_IsIdenticalEveryTime()
        {
            var first = new MeshBuffer();
            var second = new MeshBuffer();
            TileMeshBuilder.Build(first, FiveDifferent, _palette);
            TileMeshBuilder.Build(second, FiveDifferent, _palette);

            Assert.AreEqual(first.Vertices.Count, second.Vertices.Count);
            for (int index = 0; index < first.Vertices.Count; index++)
            {
                Assert.AreEqual(first.Vertices[index], second.Vertices[index]);
                Assert.AreEqual(first.Colors[index], second.Colors[index]);
            }
        }

        [Test]
        public void Mesh_StartTile_IsPlain_NoMarkThatLooksLikeACircle()
        {
            // Ege'nin kararı (2026-11-15): başlangıç karosunun halkası Daire'ye benziyordu; artık işaretsiz, her Nötr
            // karo gibi. Üst yüzde mürekkep yok.
            var start = new MeshBuffer();
            TileMeshBuilder.Build(start, CellMap.StartTile, _palette);
            Assert.AreEqual(TileMeshBuilder.BaseTriangleCount, start.TriangleCount, "Yalnızca gövde: işaret yok.");
            for (int index = 0; index < start.Vertices.Count; index++)
            {
                Assert.IsFalse(start.Normals[index].y > 0.5f && start.SurfaceAt(index) == InkSurface.Ink,
                    "Başlangıç karosunun üstünde mürekkep olmamalı.");
            }
        }

        [Test]
        public void BuildMesh_ProducesMeshWithColorsAndBounds()
        {
            Mesh mesh = TileMeshBuilder.BuildMesh(FiveDifferent, _palette);
            _created.Add(mesh);

            Assert.Greater(mesh.vertexCount, 0);
            Assert.AreEqual(mesh.vertexCount, mesh.colors32.Length);
            Assert.AreEqual(mesh.vertexCount, mesh.triangles.Length);
            // Sembol üst yüzün üstüne çıkar (varsayılan: renk bloğu başına beyaz, konturlu sembol).
            Assert.Greater(mesh.bounds.size.y, _palette.Thickness, "Sembol üst yüzün üstüne çıkar.");
            try
            {
                StylePrototype.Symbols = StylePrototype.SymbolMode.None;
                Mesh plain = TileMeshBuilder.BuildMesh(FiveDifferent, _palette);
                _created.Add(plain);
                Assert.AreEqual(_palette.Thickness, plain.bounds.size.y, 1e-4f, "Sembolsüz karo düz prizma.");
            }
            finally
            {
                StylePrototype.Reset();
            }
        }

        [Test]
        public void SlidingMesh_DrawsTheSameSymbolsAsTheResting_Tile()
        {
            // 2026-11-24: döndürme animasyonu durağan karodaki sembol düzenini izler (blok başına tek sembol; sembolsüzde yok).
            var tile = new Tile(EdgeType.Circle, EdgeType.Circle, EdgeType.Circle, EdgeType.Square, EdgeType.Neutral);
            foreach (StylePrototype.SymbolMode mode in new[] { StylePrototype.SymbolMode.PerRun, StylePrototype.SymbolMode.None,
                         StylePrototype.SymbolMode.PerSlice })
            {
                StylePrototype.Symbols = mode;
                StylePrototype.Dividers = false;
                Mesh resting = TileMeshBuilder.BuildMesh(tile, _palette);
                _created.Add(resting);
                foreach (float t in new[] { 0f, 0.5f, 1f })
                {
                    Mesh sliding = TileMeshBuilder.BuildSlidingMesh(tile, _palette, CellShape.Regular, 1, t);
                    _created.Add(sliding);
                    Assert.AreEqual(resting.vertexCount, sliding.vertexCount, mode + " t=" + t + ": aynı sayıda sembol");
                }
            }
        }

        [Test]
        public void Builder_NullArguments_Throw()
        {
            Assert.Throws<System.ArgumentNullException>(() => TileMeshBuilder.BuildMesh(FiveDifferent, null));
            Assert.Throws<System.ArgumentNullException>(() => TileMeshBuilder.AddBase(null, FiveDifferent, _palette));
        }

        [Test]
        public void MeshBuffer_AddTriangleOutward_FacesAwayFromInterior_WhateverTheOrder()
        {
            var a = new Vector3(0f, 1f, 0f);
            var b = new Vector3(1f, 1f, 0f);
            var c = new Vector3(0f, 1f, 1f);

            foreach (bool flipped in new[] { false, true })
            {
                var buffer = new MeshBuffer();
                bool added = flipped
                    ? buffer.AddTriangleOutward(a, c, b, InkSurface.Paper, Vector3.zero)
                    : buffer.AddTriangleOutward(a, b, c, InkSurface.Paper, Vector3.zero);

                Assert.IsTrue(added);
                Assert.Less(Vector3.Distance(Vector3.up, buffer.Normals[0]), Tolerance);
                // Unity'de ön yüz saat yönünde sarılır: cross(v1 − v0, v2 − v0) normalle aynı yöne bakar.
                Vector3 winding = Vector3.Cross(buffer.Vertices[1] - buffer.Vertices[0], buffer.Vertices[2] - buffer.Vertices[0]);
                Assert.Greater(Vector3.Dot(winding, buffer.Normals[0]), 0f);
            }
        }

        [Test]
        public void MeshBuffer_DegenerateTriangle_IsSkipped()
        {
            var buffer = new MeshBuffer();
            Assert.IsFalse(buffer.AddTriangleOutward(Vector3.zero, Vector3.right, Vector3.right * 2f, InkSurface.Ink, Vector3.down));
            Assert.AreEqual(0, buffer.TriangleCount);
        }

        // ---------- Piksel ekran ----------

        [Test]
        public void PixelMath_FitRect_UsesTheLargestWholeScale_Centered()
        {
            Rect full = PixelMath.FitRect(1920f, 1080f, 640, 360);
            Assert.AreEqual(new Rect(0f, 0f, 1920f, 1080f), full);

            Rect wide = PixelMath.FitRect(2560f, 1080f, 640, 360);
            Assert.AreEqual(1920f, wide.width, Tolerance);
            Assert.AreEqual(320f, wide.x, Tolerance);

            Rect odd = PixelMath.FitRect(1340f, 760f, 640, 360);
            Assert.AreEqual(1280f, odd.width, Tolerance, "Tam sayı kat ekranı yeterince dolduruyor: 2.");
            Assert.AreEqual(30f, odd.x, Tolerance);
            Assert.AreEqual(20f, odd.y, Tolerance);
            Assert.AreEqual(0, PixelMath.UpscaleFactor(PixelMath.FitScale(1340f, 760f, 640, 360)), "Ara büyütme yok");

            // itch.io'nun 960x540 penceresi (Ege, 2026-11-19): 1 kat çok boş kalır; 1,5 katla doldurur, önce 2 kata büyütülür.
            Rect itch = PixelMath.FitRect(960f, 540f, 640, 360);
            Assert.AreEqual(new Rect(0f, 0f, 960f, 540f), itch);
            Assert.AreEqual(2, PixelMath.UpscaleFactor(PixelMath.FitScale(960f, 540f, 640, 360)));
            Rect laptop = PixelMath.FitRect(1600f, 900f, 640, 360);
            Assert.AreEqual(1600f, laptop.width, Tolerance, "2,5 kat: tam sayı 2 ekranın %80'i, kesirliye geçer");
            Assert.AreEqual(3, PixelMath.UpscaleFactor(2.5f));
            Assert.AreEqual(0, PixelMath.UpscaleFactor(3f));
            Assert.AreEqual(0, PixelMath.UpscaleFactor(0.5f));

            Rect small = PixelMath.FitRect(320f, 180f, 640, 360);
            Assert.AreEqual(320f, small.width, Tolerance, "Ekran küçükse kesirli ölçekle sığar.");

            Assert.AreEqual(0f, PixelMath.FitRect(0f, 100f, 640, 360).width);
        }

        [Test]
        public void PixelMath_ScreenToTarget_MapsCornersAndRejectsLetterbox()
        {
            var view = new Rect(160f, 90f, 1280f, 720f); // 1600x900 ekranda 2 kat, kenar boşluklu

            Assert.IsTrue(PixelMath.ScreenToTarget(view, 640, 360, new Vector2(160f, 90f), out Vector2 corner));
            Assert.AreEqual(Vector2.zero, corner);
            Assert.IsTrue(PixelMath.ScreenToTarget(view, 640, 360, new Vector2(800f, 450f), out Vector2 middle));
            Assert.AreEqual(320f, middle.x, Tolerance);
            Assert.AreEqual(180f, middle.y, Tolerance);

            Assert.IsFalse(PixelMath.ScreenToTarget(view, 640, 360, new Vector2(100f, 450f), out _), "Kenar boşluğu görüntü değil.");
            Assert.IsFalse(PixelMath.ScreenToTarget(new Rect(0f, 0f, 0f, 0f), 640, 360, Vector2.zero, out _));
        }

        [Test]
        public void PixelMath_SnapToTexel_RoundsOnlyAcrossTheView()
        {
            Quaternion rotation = Quaternion.Euler(55f, 0f, 0f);
            Vector3 right = rotation * Vector3.right;
            Vector3 up = rotation * Vector3.up;
            Vector3 forward = rotation * Vector3.forward;
            const float texel = 0.02f;
            var position = new Vector3(1.2345f, 17.89f, -21.4321f);

            Vector3 snapped = PixelMath.SnapToTexel(position, rotation, texel);

            float x = Vector3.Dot(snapped, right) / texel;
            float y = Vector3.Dot(snapped, up) / texel;
            Assert.AreEqual(Mathf.Round(x), x, 1e-2f);
            Assert.AreEqual(Mathf.Round(y), y, 1e-2f);
            Assert.AreEqual(Vector3.Dot(position, forward), Vector3.Dot(snapped, forward), 1e-3f, "Bakış yönü değişmemeli.");
            Assert.LessOrEqual(Vector3.Distance(position, snapped), texel, "En çok bir piksel kayar.");
            Assert.AreEqual(position, PixelMath.SnapToTexel(position, rotation, 0f));
            Assert.AreEqual(2f * 5f / 360f, PixelMath.TexelWorldSize(5f, 360), Tolerance);
        }

        // ---------- Mesh kütüphanesi ----------

        [Test]
        public void Library_SharesMeshForSameArrangement()
        {
            using (var library = new TileMeshLibrary(_palette))
            {
                Mesh first = library.Get(FiveDifferent);
                Mesh again = library.Get(new Tile(EdgeType.Circle, EdgeType.Triangle, EdgeType.Square,
                    EdgeType.Cross, EdgeType.Bolt));
                Mesh rotated = library.Get(FiveDifferent.RotatedClockwise());
                Mesh neutral = library.Get(CellMap.StartTile);

                Assert.AreSame(first, again);
                Assert.AreNotSame(first, rotated);
                Assert.AreSame(neutral, library.Get(Tile.Uniform(EdgeType.Neutral)), "Başlangıç karosu her Nötr karoyla aynı.");
                Assert.AreEqual(3, library.Count);
            }
        }

        // ---------- Harita görünümü ----------

        [Test]
        public void MapView_Rebuild_CreatesOneObjectPerTile_AtCellPositions()
        {
            MapView view = NewMapView(2f);
            CellMap map = SampleMaps.CreateShowcase();

            view.Rebuild(map);

            Assert.AreEqual(map.Count, view.TileViewCount);
            Assert.AreEqual(map.Count, view.transform.childCount);

            var layout = new CellLayout(map.Planet, 2.0);
            foreach (CellCoord cell in map.OccupiedCells)
            {
                Assert.IsTrue(view.TryGetTileObject(cell, out GameObject tileObject), cell + " için karo nesnesi yok.");
                Vec3 expected = layout.CellToWorld(cell);
                Vector3 position = tileObject.transform.localPosition;
                Assert.AreEqual((float)expected.X, position.x, Tolerance);
                Assert.AreEqual((float)expected.Y, position.y, Tolerance);
                Assert.AreEqual((float)expected.Z, position.z, Tolerance);
                Assert.AreEqual(2f, tileObject.transform.localScale.x, Tolerance);
                Assert.Less(Quaternion.Angle(view.CellRotation(cell), tileObject.transform.localRotation), 0.01f, "Karo hücrenin düzlemine oturur.");
                Assert.IsNotNull(tileObject.GetComponent<MeshFilter>().sharedMesh);
            }
        }

        [Test]
        public void MapView_RebuildTwice_DoesNotDuplicate()
        {
            MapView view = NewMapView(1f);
            CellMap map = SampleMaps.CreateShowcase();

            view.Rebuild(map);
            view.Rebuild(map);

            Assert.AreEqual(map.Count, view.TileViewCount);
            Assert.AreEqual(map.Count, view.transform.childCount);
        }

        [Test]
        public void MapView_SetTile_ReplacesExistingObject_AndRemoveTileDeletesIt()
        {
            MapView view = NewMapView(1f);
            var cell = TestKit.At(1, 2);

            view.SetTile(cell, Tile.Uniform(EdgeType.Triangle));
            view.SetTile(cell, Tile.Uniform(EdgeType.Cross));
            Assert.AreEqual(1, view.TileViewCount);
            Assert.AreEqual(1, view.transform.childCount);

            Assert.IsTrue(view.RemoveTile(cell));
            Assert.IsFalse(view.RemoveTile(cell));
            Assert.AreEqual(0, view.TileViewCount);
            Assert.AreEqual(0, view.transform.childCount);
        }

        [Test]
        public void MapView_EachTileOwnsItsCellShapedMesh()
        {
            MapView view = NewMapView(1f);
            view.SetTile(CellCoord.Origin, CellMap.StartTile);
            view.SetTile(TestKit.At(1), CellMap.StartTile); // aynı karo, başka hücre: başka şekil

            view.TryGetTileObject(CellCoord.Origin, out GameObject start);
            view.TryGetTileObject(TestKit.At(1), out GameObject plain);
            Assert.AreNotSame(start.GetComponent<MeshFilter>().sharedMesh, plain.GetComponent<MeshFilter>().sharedMesh);
            Assert.AreEqual(2, view.OwnedMeshCount);
        }

        [Test]
        public void MapView_GetTileMesh_ReturnsTheMeshUsedOnTheMap()
        {
            MapView view = NewMapView(1f);
            var cell = TestKit.At(1); // eldeki karonun hücreye biçimlenmiş mesh'i konan karoya geçer
            Mesh hand = view.GetTileMesh(FiveDifferent, cell);
            view.SetTile(cell, FiveDifferent);

            view.TryGetTileObject(cell, out GameObject tileObject);
            Assert.AreSame(hand, tileObject.GetComponent<MeshFilter>().sharedMesh);
            Assert.AreNotSame(hand, view.GetTileMesh(FiveDifferent), "Düzenli mesh (deste önizlemesi) ayrıdır");
        }

        [Test]
        public void MapView_Rebuild_PicksUpPaletteChanges()
        {
            MapView view = NewMapView(1f);
            CellMap map = SampleMaps.CreateShowcase();
            view.Rebuild(map);
            float heightBefore = view.GetTileMesh(FiveDifferent).bounds.size.y;

            var serialized = new SerializedObject(_palette);
            serialized.FindProperty("thickness").floatValue = 0.6f;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            view.Rebuild(map);

            Assert.Greater(view.GetTileMesh(FiveDifferent).bounds.size.y, heightBefore + 0.2f,
                "Yeniden çizimde yeni palet değerleri kullanılmadı.");
        }

        [Test]
        public void MapView_WithoutPalette_Throws()
        {
            var host = new GameObject("MapView test");
            _created.Add(host);
            var view = host.AddComponent<MapView>();
            Assert.Throws<System.InvalidOperationException>(() => view.SetTile(CellCoord.Origin, CellMap.StartTile));
        }

        // ---------- Örnek harita ----------

        [Test]
        public void SampleMap_ShowsEveryKindOfTile()
        {
            CellMap map = SampleMaps.CreateShowcase();
            Assert.AreEqual(SampleMaps.ShowcaseTileCount, map.Count);

            var uniform = new HashSet<EdgeType>();
            bool hasFiveDifferent = false;
            foreach (CellCoord cell in map.OccupiedCells)
            {
                map.TryGetTile(cell, out Tile tile);
                var types = new HashSet<EdgeType>(tile.ToArray());
                if (types.Count == 1)
                {
                    uniform.Add(tile.GetEdge(0));
                }
                hasFiveDifferent |= types.Count == 5;
            }

            Assert.IsTrue(hasFiveDifferent, "Beşi farklı karo yok.");
            foreach (EdgeType type in AllTypes)
            {
                if (type == EdgeType.Bolt)
                {
                    Assert.IsFalse(uniform.Contains(type), "Enerji kalktı (2026-11-20): vitrinde Şimşek yok.");
                }
                else if (type != EdgeType.Track)
                {
                    Assert.IsTrue(uniform.Contains(type), "Tek tipli " + type + " karosu yok.");
                }
            }
        }

        [Test]
        public void SampleMap_TrackEdges_FaceOnlyTrackOrEmptyCells()
        {
            CellMap map = SampleMaps.CreateShowcase();
            int trackEdges = 0;
            foreach (CellCoord cell in map.OccupiedCells)
            {
                map.TryGetTile(cell, out Tile tile);
                for (int i = 0; i < CellEdges.Count; i++)
                {
                    var direction = (CellEdge)i;
                    if (!map.TryGetTile(cell.Neighbor(direction), out Tile neighbor))
                    {
                        continue;
                    }
                    bool mine = tile[direction] == EdgeType.Track;
                    bool theirs = neighbor[CellEdges.Opposite(direction)] == EdgeType.Track;
                    Assert.AreEqual(mine, theirs, cell + " hücresinin " + direction + " kenarında hat, hat olmayan kenara bakıyor.");
                }
                trackEdges += tile.CountOf(EdgeType.Track);
            }
            Assert.Greater(trackEdges, 0);
        }

        // ---------- Varlıklar ----------

        [Test]
        public void Shader_Exists_AndIsSupported()
        {
            Shader shader = Shader.Find("MarsRomantik/OneBit");
            Assert.IsNotNull(shader, "1-bit karo shader'ı bulunamadı.");
            Assume.That(SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null,
                "Grafik aygıtı yok (-nographics); shader desteği sınanamaz.");
            Assert.IsTrue(shader.isSupported, "Karo shader'ı bu donanımda desteklenmiyor ya da derlenmedi.");
        }

        [Test]
        [Category("Kurulum")]
        public void MainScene_Palette_AndMaterial_AreInTheProject()
        {
            Assert.IsTrue(File.Exists("Assets/MarsRomantik/Scenes/Main.unity"),
                "Main sahnesi yok; menüden MarsRomantik → Main sahnesini kur çalıştırılmalı.");
            Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<TilePalette>("Assets/MarsRomantik/Data/TilePalette.asset"),
                "Palet varlığı yok.");

            var material = AssetDatabase.LoadAssetAtPath<Material>("Assets/MarsRomantik/Data/TileMaterial.mat");
            Assert.IsNotNull(material, "Karo malzemesi yok.");
            Assert.AreEqual("MarsRomantik/OneBit", material.shader.name);

            // Mürekkep ve kâğıt arasında en az 3:1 parlaklık kontrastı (WCAG göreli parlaklık).
            float ink = RelativeLuminance(material.GetColor("_Ink"));
            float paper = RelativeLuminance(material.GetColor("_Paper"));
            float contrast = (Mathf.Max(ink, paper) + 0.05f) / (Mathf.Min(ink, paper) + 0.05f);
            Assert.GreaterOrEqual(contrast, 3f, "Mürekkep ile kâğıt arasındaki kontrast düşük: " + contrast);
        }

        // ---------- Yardımcılar ----------

        /// <summary>Noktanın üstünde durduğu dilim; merkeze çok yakınsa -1 (her dilime ait sayılır).</summary>
        private static int SliceOf(Vector3 point)
        {
            var flat = new Vector2(point.x, point.z);
            if (flat.magnitude < 0.02f)
            {
                return -1;
            }
            for (int i = 0; i < TileGeometry.SliceCount; i++)
            {
                if (IsInsideSlice(point, i, 2f))
                {
                    return i;
                }
            }
            return -1;
        }

        private static bool InRun(int slice, int start, int length)
        {
            return ((slice - start + TileGeometry.SliceCount) % TileGeometry.SliceCount) < length;
        }

        /// <summary>Yalnızca verilen koşunun kenarlarını bırakıp gerisini Nötr yapar; hat kenarları korunur (göbek payı için).</summary>
        private static EdgeType[] Mask(Tile tile, int start, int length)
        {
            var edges = new EdgeType[TileGeometry.SliceCount];
            for (int i = 0; i < edges.Length; i++)
            {
                EdgeType edge = tile.GetEdge(i);
                edges[i] = InRun(i, start, length) || edge == EdgeType.Track ? edge : EdgeType.Neutral;
            }
            return edges;
        }

        private static float RelativeLuminance(Color srgb)
        {
            Color linear = srgb.linear;
            return 0.2126f * linear.r + 0.7152f * linear.g + 0.0722f * linear.b;
        }

        private void AssertSymbolsInsideSlices()
        {
            float radius = _palette.CornerRadius;
            foreach (EdgeType type in SymbolTypes)
            {
                for (int i = 0; i < TileGeometry.SliceCount; i++)
                {
                    var buffer = new MeshBuffer();
                    TileMeshBuilder.AddSymbol(buffer, type, i, _palette);
                    foreach (Vector3 vertex in buffer.Vertices)
                    {
                        Assert.IsTrue(IsInsideSlice(vertex, i, radius),
                            type + " sembolü dilim " + i + " dışına taşıyor: " + vertex);
                        Assert.GreaterOrEqual(vertex.y, _palette.Thickness - Tolerance, type + " sembolü karonun içine gömülü.");
                    }
                }
            }
        }

        private MapView NewMapView(float hexSize)
        {
            var host = new GameObject("MapView test");
            _created.Add(host);
            var view = host.AddComponent<MapView>();
            _views.Add(view);
            view.Configure(_palette, null, hexSize);
            return view;
        }

        private static bool IsInsideCell(Vector3 point, float cornerRadius)
        {
            var flat = new Vector3(point.x, 0f, point.z);
            for (int i = 0; i < TileGeometry.SliceCount; i++)
            {
                if (Vector3.Dot(flat, Outward(i)) > TileGeometry.Apothem(i, cornerRadius) + Tolerance)
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>Kenar i'nin dışa bakan birim normali (K = 0 beşgeni).</summary>
        private static Vector3 Outward(int i)
        {
            Vector3 a = TileGeometry.CornerBefore(i, 1f), b = TileGeometry.CornerAfter(i, 1f);
            Vector3 n = new Vector3(-(b - a).z, 0f, (b - a).x).normalized;
            return Vector3.Dot(n, a) > 0f ? n : -n;
        }

        /// <summary>Merkezden kenar i'nin ortasına giden doğruya dik birim vektör.</summary>
        private static Vector3 Across(int i)
        {
            Vector3 d = TileGeometry.EdgeDirection(i);
            return new Vector3(-d.z, 0f, d.x);
        }

        private static bool IsInsideSlice(Vector3 point, int edgeIndex, float cornerRadius)
        {
            Vector2 p = new Vector2(point.x, point.z);
            Vector2 a = Vector2.zero;
            Vector2 b = Flat(TileGeometry.CornerBefore(edgeIndex, cornerRadius));
            Vector2 c = Flat(TileGeometry.CornerAfter(edgeIndex, cornerRadius));

            float d1 = SignedDistance(a, b, p);
            float d2 = SignedDistance(b, c, p);
            float d3 = SignedDistance(c, a, p);
            bool allPositive = d1 >= -Tolerance && d2 >= -Tolerance && d3 >= -Tolerance;
            bool allNegative = d1 <= Tolerance && d2 <= Tolerance && d3 <= Tolerance;
            return allPositive || allNegative;
        }

        private static Vector2 Flat(Vector3 v)
        {
            return new Vector2(v.x, v.z);
        }

        private static float SignedDistance(Vector2 from, Vector2 to, Vector2 point)
        {
            Vector2 edge = to - from;
            Vector2 offset = point - from;
            return (edge.x * offset.y - edge.y * offset.x) / edge.magnitude;
        }
    }
}
