using System.Collections.Generic;
using System.IO;
using MarsRomantik.Core.Hex;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Tiles;
using MarsRomantik.Game.Samples;
using MarsRomantik.Game.View;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>M0-4 karo görünümü testleri: palet, prizma, dilim şekilleri, bant, harita görünümü.</summary>
    public class TileViewTests
    {
        private const float Tolerance = 1e-4f;

        private static readonly EdgeType[] AllTypes =
        {
            EdgeType.Regolith, EdgeType.Habitat, EdgeType.Food, EdgeType.Oxygen,
            EdgeType.Water, EdgeType.Electricity, EdgeType.Conveyor,
        };

        private static readonly Tile SixDifferent = new Tile(
            EdgeType.Habitat, EdgeType.Food, EdgeType.Oxygen, EdgeType.Water, EdgeType.Electricity, EdgeType.Conveyor);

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

        private MeshBuffer NewBuffer()
        {
            return new MeshBuffer(_palette.LightDirection, _palette.Ambient);
        }

        // ---------- Palet ----------

        [Test]
        public void Palette_HasSevenDistinctEdgeColors()
        {
            var seen = new HashSet<Color32>();
            foreach (EdgeType type in AllTypes)
            {
                Assert.IsTrue(seen.Add(_palette.GetEdgeColor(type)), type + " rengi başka bir tiple aynı.");
            }
            Assert.AreEqual(EdgeTypes.Count, seen.Count);
        }

        [Test]
        public void Palette_SideColorIsDarkerThanTopColor()
        {
            foreach (EdgeType type in AllTypes)
            {
                Color top = _palette.GetEdgeColor(type);
                Color side = _palette.GetSideColor(type);
                Assert.Less(side.r + side.g + side.b, top.r + top.g + top.b, type + " yan yüzü koyu değil.");
            }
        }

        [Test]
        public void Palette_InvalidEdgeType_Throws()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(() => _palette.GetEdgeColor((EdgeType)7));
        }

        // ---------- Geometri sözleşmesi ----------

        [Test]
        public void Geometry_EdgeDirection_PointsAtNeighborCell()
        {
            var layout = new HexLayout(1.0);
            for (int i = 0; i < HexDirections.Count; i++)
            {
                WorldPoint neighbor = layout.CellToWorld(HexCoord.Origin.Neighbor((HexDirection)i));
                var expected = new Vector3((float)neighbor.X, 0f, (float)neighbor.Z).normalized;
                Vector3 actual = TileGeometry.EdgeDirection(i);
                Assert.Less(Vector3.Distance(expected, actual), Tolerance, "Kenar " + i + " komşu hücreye bakmıyor.");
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
            Assert.Throws<System.ArgumentOutOfRangeException>(() => TileGeometry.EdgeDirection(6));
            Assert.Throws<System.ArgumentOutOfRangeException>(() => TileGeometry.EdgeDirection(-1));
        }

        // ---------- Prizma gövdesi ----------

        [Test]
        public void Base_TopSlices_UseEdgeColors_InEdgeOrder()
        {
            MeshBuffer buffer = NewBuffer();
            TileMeshBuilder.AddBase(buffer, SixDifferent, _palette);

            Assert.AreEqual(TileMeshBuilder.BaseTriangleCount, buffer.TriangleCount);
            for (int i = 0; i < TileMeshBuilder.TopTriangleCount; i++)
            {
                Color32 expected = _palette.GetEdgeColor(SixDifferent.GetEdge(i));
                Vector3 centroid = Vector3.zero;
                for (int v = 0; v < 3; v++)
                {
                    int index = i * 3 + v;
                    AssertSameRgb(expected, buffer.Colors[index], "Dilim " + i);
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
        public void Base_SideFaces_AreVertical_Darker_AndReachTheGround()
        {
            MeshBuffer buffer = NewBuffer();
            TileMeshBuilder.AddBase(buffer, SixDifferent, _palette);

            bool reachesGround = false;
            for (int index = TileMeshBuilder.TopTriangleCount * 3; index < buffer.Vertices.Count; index++)
            {
                Assert.AreEqual(0f, buffer.Normals[index].y, Tolerance, "Yan yüz dik değil.");
                reachesGround |= Mathf.Abs(buffer.Vertices[index].y) < Tolerance;
            }
            Assert.IsTrue(reachesGround, "Yan yüzler zemine inmiyor; karo kalın görünmez.");

            for (int i = 0; i < TileGeometry.SliceCount; i++)
            {
                Color32 top = _palette.GetEdgeColor(SixDifferent.GetEdge(i));
                int sideVertex = (TileMeshBuilder.TopTriangleCount + i * 2) * 3;
                Color32 side = buffer.Colors[sideVertex];
                Assert.Less(side.r + side.g + side.b, top.r + top.g + top.b, "Yan yüz " + i + " koyu değil.");
            }
        }

        [Test]
        public void Base_UniformTile_HasSingleTopColor()
        {
            foreach (EdgeType type in AllTypes)
            {
                MeshBuffer buffer = NewBuffer();
                TileMeshBuilder.AddBase(buffer, Tile.Uniform(type), _palette);
                Color32 expected = _palette.GetEdgeColor(type);
                for (int index = 0; index < TileMeshBuilder.TopTriangleCount * 3; index++)
                {
                    AssertSameRgb(expected, buffer.Colors[index], type.ToString());
                }
            }
        }

        [Test]
        public void Base_RotatedTile_MovesSliceColorsClockwise()
        {
            var tile = new Tile(EdgeType.Habitat, EdgeType.Habitat, EdgeType.Water, EdgeType.Regolith,
                EdgeType.Conveyor, EdgeType.Food);
            MeshBuffer original = NewBuffer();
            MeshBuffer rotated = NewBuffer();
            TileMeshBuilder.AddBase(original, tile, _palette);
            TileMeshBuilder.AddBase(rotated, tile.RotatedClockwise(), _palette);

            for (int i = 0; i < TileGeometry.SliceCount; i++)
            {
                int moved = (i + 1) % TileGeometry.SliceCount;
                AssertSameRgb(original.Colors[i * 3], rotated.Colors[moved * 3], "Dilim " + i);
            }
        }

        // ---------- Dilim şekilleri ----------

        [Test]
        public void Props_EveryTypeExceptConveyor_HasAShape()
        {
            foreach (EdgeType type in AllTypes)
            {
                MeshBuffer buffer = NewBuffer();
                TileMeshBuilder.AddSliceProp(buffer, type, 0, _palette);
                if (type == EdgeType.Conveyor)
                {
                    Assert.AreEqual(0, buffer.TriangleCount, "Bant şeritle çizilir, dilim şekli olmamalı.");
                }
                else
                {
                    Assert.Greater(buffer.TriangleCount, 0, type + " için şekil yok.");
                }
            }
        }

        [Test]
        public void Props_StayInsideTheirSlice_AndOnTopOfTheTile()
        {
            float radius = _palette.CornerRadius;
            foreach (EdgeType type in AllTypes)
            {
                for (int i = 0; i < TileGeometry.SliceCount; i++)
                {
                    MeshBuffer buffer = NewBuffer();
                    TileMeshBuilder.AddSliceProp(buffer, type, i, _palette);
                    foreach (Vector3 vertex in buffer.Vertices)
                    {
                        Assert.IsTrue(IsInsideSlice(vertex, i, radius),
                            type + " şekli dilim " + i + " dışına taşıyor: " + vertex);
                        Assert.GreaterOrEqual(vertex.y, _palette.Thickness - Tolerance,
                            type + " şekli karonun içine gömülü.");
                    }
                }
            }
        }

        [Test]
        public void Props_StayInsideTheirSlice_AtPaletteExtremes()
        {
            var serialized = new SerializedObject(_palette);
            serialized.FindProperty("propScale").floatValue = 1.2f;
            foreach (float gap in new[] { 0f, 0.15f })
            {
                serialized.FindProperty("gap").floatValue = gap;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                float radius = _palette.CornerRadius;

                foreach (EdgeType type in AllTypes)
                {
                    for (int i = 0; i < TileGeometry.SliceCount; i++)
                    {
                        MeshBuffer buffer = NewBuffer();
                        TileMeshBuilder.AddSliceProp(buffer, type, i, _palette);
                        foreach (Vector3 vertex in buffer.Vertices)
                        {
                            Assert.IsTrue(IsInsideSlice(vertex, i, radius),
                                type + " şekli en büyük ölçekte dilim " + i + " dışına taşıyor (boşluk " + gap + ").");
                        }
                    }
                }
            }
        }

        [Test]
        public void Props_EachType_UsesItsOwnPaletteColor()
        {
            var expected = new Dictionary<EdgeType, Color>
            {
                { EdgeType.Habitat, _palette.HabitatDome },
                { EdgeType.Food, _palette.GreenhouseGlass },
                { EdgeType.Oxygen, _palette.OxygenTower },
                { EdgeType.Water, _palette.WaterSurface },
                { EdgeType.Electricity, _palette.SolarPanel },
                { EdgeType.Regolith, _palette.Rock },
            };

            foreach (KeyValuePair<EdgeType, Color> pair in expected)
            {
                // Tam ışıkta gölge rengi değiştirmez; şeklin kendi rengi görünür.
                var buffer = new MeshBuffer(Vector3.up, 1f);
                TileMeshBuilder.AddSliceProp(buffer, pair.Key, 0, _palette);
                Color32 color = pair.Value;
                bool found = false;
                foreach (Color32 vertexColor in buffer.Colors)
                {
                    found |= vertexColor.r == color.r && vertexColor.g == color.g && vertexColor.b == color.b;
                }
                Assert.IsTrue(found, pair.Key + " şeklinde kendi palet rengi yok.");
            }
        }

        [Test]
        public void Props_DifferentTypes_HaveDifferentShapes()
        {
            var signatures = new HashSet<string>();
            foreach (EdgeType type in AllTypes)
            {
                if (type == EdgeType.Conveyor)
                {
                    continue;
                }
                MeshBuffer buffer = NewBuffer();
                TileMeshBuilder.AddSliceProp(buffer, type, 0, _palette);
                float height = 0f;
                foreach (Vector3 vertex in buffer.Vertices)
                {
                    height = Mathf.Max(height, vertex.y);
                }
                Assert.IsTrue(signatures.Add(buffer.TriangleCount + ":" + height.ToString("0.0000")),
                    type + " şekli başka bir tiple aynı.");
            }
        }

        // ---------- Bant ----------

        [Test]
        public void Conveyor_NoConveyorEdges_AddsNothing()
        {
            MeshBuffer buffer = NewBuffer();
            TileMeshBuilder.AddConveyor(buffer, Tile.Uniform(EdgeType.Food), _palette);
            Assert.AreEqual(0, buffer.TriangleCount);
        }

        [Test]
        public void Conveyor_StripsRunFromEdgeMidpointToCenter_AndAreRaised()
        {
            var tile = new Tile(EdgeType.Conveyor, EdgeType.Regolith, EdgeType.Conveyor,
                EdgeType.Regolith, EdgeType.Regolith, EdgeType.Regolith);
            MeshBuffer buffer = NewBuffer();
            TileMeshBuilder.AddConveyor(buffer, tile, _palette);

            float radius = _palette.CornerRadius;
            float apothem = TileGeometry.Apothem(radius);
            var reach = new float[TileGeometry.SliceCount];
            bool touchesCenter = false;

            foreach (Vector3 vertex in buffer.Vertices)
            {
                Assert.IsTrue(IsInsideHex(vertex, radius), "Bant karonun dışına taşıyor: " + vertex);
                Assert.GreaterOrEqual(vertex.y, _palette.Thickness - Tolerance);
                var flat = new Vector3(vertex.x, 0f, vertex.z);
                touchesCenter |= flat.magnitude < 0.2f;
                for (int i = 0; i < TileGeometry.SliceCount; i++)
                {
                    reach[i] = Mathf.Max(reach[i], Vector3.Dot(flat, TileGeometry.EdgeDirection(i)));
                }
            }

            Assert.IsTrue(touchesCenter, "Şeritler merkezde birleşmiyor.");
            Assert.AreEqual(apothem, reach[0], Tolerance, "Kenar 0'ın şeridi kenara ulaşmıyor.");
            Assert.AreEqual(apothem, reach[2], Tolerance, "Kenar 2'nin şeridi kenara ulaşmıyor.");
            foreach (int plain in new[] { 1, 3, 4, 5 })
            {
                Assert.Less(reach[plain], apothem * 0.75f, "Bant olmayan kenar " + plain + " yönünde şerit var.");
            }

            float top = 0f;
            foreach (Vector3 vertex in buffer.Vertices)
            {
                top = Mathf.Max(top, vertex.y);
            }
            Assert.Greater(top, _palette.Thickness + 0.01f, "Şerit yükseltilmiş değil.");
        }

        // ---------- Bütün mesh ----------

        [Test]
        public void Mesh_IsValid_ForEveryKindOfTile()
        {
            var tiles = new List<Tile> { SixDifferent, SixDifferent.RotatedClockwise(3) };
            foreach (EdgeType type in AllTypes)
            {
                tiles.Add(Tile.Uniform(type));
            }

            foreach (Tile tile in tiles)
            {
                foreach (bool landing in new[] { false, true })
                {
                    MeshBuffer buffer = NewBuffer();
                    TileMeshBuilder.Build(buffer, tile, landing, _palette);

                    Assert.Greater(buffer.TriangleCount, 0);
                    Assert.AreEqual(0, buffer.Vertices.Count % 3);
                    Assert.AreEqual(buffer.Vertices.Count, buffer.Normals.Count);
                    Assert.AreEqual(buffer.Vertices.Count, buffer.Colors.Count);

                    for (int index = 0; index < buffer.Vertices.Count; index++)
                    {
                        Vector3 vertex = buffer.Vertices[index];
                        Assert.IsTrue(IsInsideHex(vertex, _palette.CornerRadius), tile + " karonun dışına taşıyor: " + vertex);
                        Assert.GreaterOrEqual(vertex.y, -Tolerance);
                        Assert.AreEqual(1f, buffer.Normals[index].magnitude, 1e-3f);
                    }
                }
            }
        }

        [Test]
        public void Mesh_SameTile_IsIdenticalEveryTime()
        {
            MeshBuffer first = NewBuffer();
            MeshBuffer second = NewBuffer();
            TileMeshBuilder.Build(first, SixDifferent, false, _palette);
            TileMeshBuilder.Build(second, SixDifferent, false, _palette);

            Assert.AreEqual(first.Vertices.Count, second.Vertices.Count);
            for (int index = 0; index < first.Vertices.Count; index++)
            {
                Assert.AreEqual(first.Vertices[index], second.Vertices[index]);
                Assert.AreEqual(first.Colors[index], second.Colors[index]);
            }
        }

        [Test]
        public void Mesh_LandingModule_LooksDifferentFromPlainRegolith()
        {
            MeshBuffer plain = NewBuffer();
            MeshBuffer landing = NewBuffer();
            TileMeshBuilder.Build(plain, HexMap.LandingTile, false, _palette);
            TileMeshBuilder.Build(landing, HexMap.LandingTile, true, _palette);

            Assert.AreNotEqual(plain.TriangleCount, landing.TriangleCount);

            bool hasFrameColor = false;
            Color32 frame = _palette.LandingFrame;
            foreach (Color32 color in landing.Colors)
            {
                hasFrameColor |= color.r == frame.r && color.g == frame.g && color.b == frame.b;
            }
            Assert.IsTrue(hasFrameColor, "İniş modülünde gri çerçeve yok.");
        }

        [Test]
        public void BuildMesh_ProducesMeshWithColorsAndBounds()
        {
            Mesh mesh = TileMeshBuilder.BuildMesh(SixDifferent, false, _palette);
            _created.Add(mesh);

            Assert.Greater(mesh.vertexCount, 0);
            Assert.AreEqual(mesh.vertexCount, mesh.colors32.Length);
            Assert.AreEqual(mesh.vertexCount, mesh.triangles.Length);
            Assert.Greater(mesh.bounds.size.y, _palette.Thickness);
        }

        [Test]
        public void Builder_NullArguments_Throw()
        {
            Assert.Throws<System.ArgumentNullException>(() => TileMeshBuilder.BuildMesh(SixDifferent, false, null));
            Assert.Throws<System.ArgumentNullException>(() => TileMeshBuilder.AddBase(null, SixDifferent, _palette));
        }

        [Test]
        public void MeshBuffer_RejectsLightFromBelow()
        {
            Assert.Throws<System.ArgumentException>(() => new MeshBuffer(new Vector3(0f, -1f, 0f), 0.5f));
            Assert.Throws<System.ArgumentException>(() => new MeshBuffer(Vector3.zero, 0.5f));
        }

        [Test]
        public void MeshBuffer_AddTriangleOutward_FacesAwayFromInterior_WhateverTheOrder()
        {
            var a = new Vector3(0f, 1f, 0f);
            var b = new Vector3(1f, 1f, 0f);
            var c = new Vector3(0f, 1f, 1f);

            foreach (bool flipped in new[] { false, true })
            {
                MeshBuffer buffer = NewBuffer();
                bool added = flipped
                    ? buffer.AddTriangleOutward(a, c, b, Color.white, Vector3.zero)
                    : buffer.AddTriangleOutward(a, b, c, Color.white, Vector3.zero);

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
            MeshBuffer buffer = NewBuffer();
            Assert.IsFalse(buffer.AddTriangleOutward(Vector3.zero, Vector3.right, Vector3.right * 2f, Color.white, Vector3.down));
            Assert.AreEqual(0, buffer.TriangleCount);
        }

        // ---------- Mesh kütüphanesi ----------

        [Test]
        public void Library_SharesMeshForSameArrangement_AndSeparatesLandingModule()
        {
            using (var library = new TileMeshLibrary(_palette))
            {
                Mesh first = library.Get(SixDifferent, false);
                Mesh again = library.Get(new Tile(EdgeType.Habitat, EdgeType.Food, EdgeType.Oxygen,
                    EdgeType.Water, EdgeType.Electricity, EdgeType.Conveyor), false);
                Mesh rotated = library.Get(SixDifferent.RotatedClockwise(), false);
                Mesh landing = library.Get(HexMap.LandingTile, true);
                Mesh regolith = library.Get(HexMap.LandingTile, false);

                Assert.AreSame(first, again);
                Assert.AreNotSame(first, rotated);
                Assert.AreNotSame(landing, regolith);
                Assert.AreEqual(4, library.Count);
            }
        }

        // ---------- Harita görünümü ----------

        [Test]
        public void MapView_Rebuild_CreatesOneObjectPerTile_AtCellPositions()
        {
            MapView view = NewMapView(2f);
            HexMap map = SampleMaps.CreateShowcase();

            view.Rebuild(map);

            Assert.AreEqual(map.Count, view.TileViewCount);
            Assert.AreEqual(map.Count, view.transform.childCount);

            var layout = new HexLayout(2.0);
            foreach (HexCoord cell in map.OccupiedCells)
            {
                Assert.IsTrue(view.TryGetTileObject(cell, out GameObject tileObject), cell + " için karo nesnesi yok.");
                WorldPoint expected = layout.CellToWorld(cell);
                Vector3 position = tileObject.transform.localPosition;
                Assert.AreEqual((float)expected.X, position.x, Tolerance);
                Assert.AreEqual(0f, position.y, Tolerance);
                Assert.AreEqual((float)expected.Z, position.z, Tolerance);
                Assert.AreEqual(2f, tileObject.transform.localScale.x, Tolerance);
                Assert.IsNotNull(tileObject.GetComponent<MeshFilter>().sharedMesh);
            }
        }

        [Test]
        public void MapView_RebuildTwice_DoesNotDuplicate()
        {
            MapView view = NewMapView(1f);
            HexMap map = SampleMaps.CreateShowcase();

            view.Rebuild(map);
            view.Rebuild(map);

            Assert.AreEqual(map.Count, view.TileViewCount);
            Assert.AreEqual(map.Count, view.transform.childCount);
        }

        [Test]
        public void MapView_SetTile_ReplacesExistingObject_AndRemoveTileDeletesIt()
        {
            MapView view = NewMapView(1f);
            var cell = new HexCoord(3, -1);

            view.SetTile(cell, Tile.Uniform(EdgeType.Food));
            view.SetTile(cell, Tile.Uniform(EdgeType.Water));
            Assert.AreEqual(1, view.TileViewCount);
            Assert.AreEqual(1, view.transform.childCount);

            Assert.IsTrue(view.RemoveTile(cell));
            Assert.IsFalse(view.RemoveTile(cell));
            Assert.AreEqual(0, view.TileViewCount);
            Assert.AreEqual(0, view.transform.childCount);
        }

        [Test]
        public void MapView_LandingCell_UsesLandingMesh()
        {
            MapView view = NewMapView(1f);
            view.SetTile(HexMap.LandingCell, HexMap.LandingTile);
            view.SetTile(new HexCoord(1, 0), HexMap.LandingTile);

            view.TryGetTileObject(HexMap.LandingCell, out GameObject landing);
            view.TryGetTileObject(new HexCoord(1, 0), out GameObject plain);
            Assert.AreNotSame(landing.GetComponent<MeshFilter>().sharedMesh, plain.GetComponent<MeshFilter>().sharedMesh);
        }

        [Test]
        public void MapView_GetTileMesh_ReturnsTheMeshUsedOnTheMap()
        {
            MapView view = NewMapView(1f);
            var cell = new HexCoord(1, 0);
            view.SetTile(cell, SixDifferent);

            view.TryGetTileObject(cell, out GameObject tileObject);
            Assert.AreSame(tileObject.GetComponent<MeshFilter>().sharedMesh, view.GetTileMesh(SixDifferent, false));
        }

        [Test]
        public void Palette_LightDirection_IsAlwaysUsable()
        {
            var serialized = new SerializedObject(_palette);
            foreach (Vector3 raw in new[] { new Vector3(3f, 0.2f, 3f), new Vector3(1f, -1f, 0f), Vector3.zero, Vector3.down })
            {
                serialized.FindProperty("lightDirection").vector3Value = raw;
                serialized.ApplyModifiedPropertiesWithoutUndo();

                Vector3 light = _palette.LightDirection;
                Assert.AreEqual(1f, light.magnitude, 1e-3f, raw.ToString());
                Assert.GreaterOrEqual(light.y, 0.2f - Tolerance, raw.ToString());
                Assert.DoesNotThrow(() => _created.Add(TileMeshBuilder.BuildMesh(SixDifferent, false, _palette)));
            }
        }

        [Test]
        public void MapView_Rebuild_PicksUpPaletteChanges()
        {
            MapView view = NewMapView(1f);
            HexMap map = SampleMaps.CreateShowcase();
            view.Rebuild(map);
            Mesh before = view.GetTileMesh(SixDifferent, false);
            float heightBefore = before.bounds.size.y;

            var serialized = new SerializedObject(_palette);
            serialized.FindProperty("thickness").floatValue = 0.6f;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            view.Rebuild(map);

            Assert.Greater(view.GetTileMesh(SixDifferent, false).bounds.size.y, heightBefore + 0.2f,
                "Yeniden çizimde yeni palet değerleri kullanılmadı.");
        }

        [Test]
        public void MapView_WithoutPalette_Throws()
        {
            var host = new GameObject("MapView test");
            _created.Add(host);
            var view = host.AddComponent<MapView>();
            Assert.Throws<System.InvalidOperationException>(() => view.SetTile(HexCoord.Origin, HexMap.LandingTile));
        }

        // ---------- Örnek harita ----------

        [Test]
        public void SampleMap_ShowsEveryKindOfTile()
        {
            HexMap map = SampleMaps.CreateShowcase();
            Assert.AreEqual(SampleMaps.ShowcaseTileCount, map.Count);

            var uniform = new HashSet<EdgeType>();
            bool hasSixDifferent = false;
            foreach (HexCoord cell in map.OccupiedCells)
            {
                map.TryGetTile(cell, out Tile tile);
                var types = new HashSet<EdgeType>(tile.ToArray());
                if (types.Count == 1)
                {
                    uniform.Add(tile.GetEdge(0));
                }
                hasSixDifferent |= types.Count == 6;
            }

            Assert.IsTrue(hasSixDifferent, "Altısı farklı karo yok.");
            foreach (EdgeType type in AllTypes)
            {
                if (type != EdgeType.Conveyor)
                {
                    Assert.IsTrue(uniform.Contains(type), "Tek tipli " + type + " karosu yok.");
                }
            }
        }

        [Test]
        public void SampleMap_ConveyorEdges_FaceOnlyConveyorOrEmptyCells()
        {
            HexMap map = SampleMaps.CreateShowcase();
            int conveyorEdges = 0;
            foreach (HexCoord cell in map.OccupiedCells)
            {
                map.TryGetTile(cell, out Tile tile);
                for (int i = 0; i < HexDirections.Count; i++)
                {
                    var direction = (HexDirection)i;
                    if (!map.TryGetTile(cell.Neighbor(direction), out Tile neighbor))
                    {
                        continue;
                    }
                    bool mine = tile[direction] == EdgeType.Conveyor;
                    bool theirs = neighbor[HexDirections.Opposite(direction)] == EdgeType.Conveyor;
                    Assert.AreEqual(mine, theirs, cell + " hücresinin " + direction + " kenarında bant, bant olmayan kenara bakıyor.");
                }
                conveyorEdges += tile.CountOf(EdgeType.Conveyor);
            }
            Assert.Greater(conveyorEdges, 0);
        }

        // ---------- Varlıklar ----------

        [Test]
        public void Shader_Exists_AndIsSupported()
        {
            Shader shader = Shader.Find("MarsRomantik/VertexColorUnlit");
            Assert.IsNotNull(shader, "Karo shader'ı bulunamadı.");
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
            Assert.AreEqual("MarsRomantik/VertexColorUnlit", material.shader.name);
        }

        // ---------- Yardımcılar ----------

        private MapView NewMapView(float hexSize)
        {
            var host = new GameObject("MapView test");
            _created.Add(host);
            var view = host.AddComponent<MapView>();
            _views.Add(view);
            view.Configure(_palette, null, hexSize);
            return view;
        }

        private static void AssertSameRgb(Color32 expected, Color32 actual, string message)
        {
            Assert.AreEqual(expected.r, actual.r, message + " (kırmızı)");
            Assert.AreEqual(expected.g, actual.g, message + " (yeşil)");
            Assert.AreEqual(expected.b, actual.b, message + " (mavi)");
        }

        private static bool IsInsideHex(Vector3 point, float cornerRadius)
        {
            float apothem = TileGeometry.Apothem(cornerRadius);
            var flat = new Vector3(point.x, 0f, point.z);
            for (int i = 0; i < TileGeometry.SliceCount; i++)
            {
                if (Vector3.Dot(flat, TileGeometry.EdgeDirection(i)) > apothem + Tolerance)
                {
                    return false;
                }
            }
            return true;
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
