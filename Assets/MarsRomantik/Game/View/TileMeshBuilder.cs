using System;
using MarsRomantik.Core.Tiles;
using UnityEngine;

namespace MarsRomantik.Game.View
{
    /// <summary>
    /// Bir karonun mesh'ini üretir (Backlog M0-4): kalınlığı olan altıgen prizma, kenar tipine göre
    /// renkli altı dilim ve her dilimin üstünde tipini anlatan ilkel şekil. Bant kenarları merkezde
    /// birleşen yükseltilmiş şeritlerle çizilir.
    /// <para>
    /// Yalnızca çizer; kural kararı vermez. Aynı karo, aynı paletle her zaman aynı mesh'i verir:
    /// rastgelelik yoktur, kaya çeşitlemesi kenar indeksinden türetilir.
    /// </para>
    /// <para>
    /// Mesh altıgen boyutu 1 için üretilir; görünüm nesnesi boyuta göre ölçeklenir.
    /// </para>
    /// </summary>
    public static class TileMeshBuilder
    {
        /// <summary>AddBase'in ilk eklediği üçgenler: kenar indeksi sırasıyla altı üst dilim.</summary>
        public const int TopTriangleCount = TileGeometry.SliceCount;

        /// <summary>AddBase'in eklediği toplam üçgen: 6 üst dilim + 6 yan yüz (ikişer üçgen).</summary>
        public const int BaseTriangleCount = TileGeometry.SliceCount * 3;

        private const float HubExtraHeight = 0.025f;
        private const float MarkerOuter = 0.9f;
        private const float MarkerInner = 0.72f;
        private const float MarkerLift = 0.02f;
        private const float LandingFrameWidth = 0.12f;
        private const float LandingFrameLift = 0.012f;

        private static readonly float[] RockOutline = { 1.0f, 0.8f, 1.1f, 0.85f, 1.05f, 0.9f };
        private static readonly float[] RockScale = { 1.0f, 0.75f, 1.15f, 0.85f, 1.05f, 0.7f };

        /// <summary>Karonun mesh'ini üretir. Çağıran mesh'i işi bitince yok etmelidir.</summary>
        public static Mesh BuildMesh(Tile tile, bool isLandingModule, TilePalette palette)
        {
            RequirePalette(palette);
            var buffer = new MeshBuffer(palette.LightDirection, palette.Ambient);
            Build(buffer, tile, isLandingModule, palette);
            return buffer.ToMesh(isLandingModule ? "Tile " + tile.PackedKey + " (iniş)" : "Tile " + tile.PackedKey);
        }

        /// <summary>Karonun tamamını (gövde, şekiller, bant) biriktiriciye ekler.</summary>
        public static void Build(MeshBuffer buffer, Tile tile, bool isLandingModule, TilePalette palette)
        {
            RequireBuffer(buffer);
            RequirePalette(palette);

            AddBase(buffer, tile, palette);
            if (isLandingModule)
            {
                AddLandingModule(buffer, palette);
            }

            for (int i = 0; i < TileGeometry.SliceCount; i++)
            {
                EdgeType type = tile.GetEdge(i);
                if (isLandingModule && type == EdgeType.Regolith)
                {
                    continue; // İniş modülünde kayaların yerinde çerçeve ve modül durur.
                }
                AddSliceProp(buffer, type, i, palette);
            }

            AddConveyor(buffer, tile, palette);
        }

        /// <summary>
        /// Prizma gövdesi. Önce kenar indeksi sırasıyla altı üst dilim (birer üçgen), sonra altı yan
        /// yüz (ikişer üçgen) eklenir. Alt yüz çizilmez.
        /// </summary>
        public static void AddBase(MeshBuffer buffer, Tile tile, TilePalette palette)
        {
            RequireBuffer(buffer);
            RequirePalette(palette);

            float radius = palette.CornerRadius;
            float thickness = palette.Thickness;
            Vector3 lift = new Vector3(0f, thickness, 0f);
            Vector3 interior = new Vector3(0f, thickness * 0.5f, 0f);

            for (int i = 0; i < TileGeometry.SliceCount; i++)
            {
                Color color = palette.GetEdgeColor(tile.GetEdge(i));
                buffer.AddTriangleOutward(
                    lift,
                    TileGeometry.CornerBefore(i, radius) + lift,
                    TileGeometry.CornerAfter(i, radius) + lift,
                    color, interior);
            }

            for (int i = 0; i < TileGeometry.SliceCount; i++)
            {
                Color color = palette.GetSideColor(tile.GetEdge(i));
                Vector3 a = TileGeometry.CornerBefore(i, radius);
                Vector3 b = TileGeometry.CornerAfter(i, radius);
                buffer.AddQuadOutward(a + lift, b + lift, b, a, color, interior);
            }
        }

        /// <summary>
        /// Kenar tipini anlatan şekli dilimin üstüne ekler. Şekil dilim üçgeninin iç teğet çemberinin
        /// içinde kalır. Bant için şekil yoktur; bant <see cref="AddConveyor"/> ile çizilir.
        /// </summary>
        public static void AddSliceProp(MeshBuffer buffer, EdgeType type, int edgeIndex, TilePalette palette)
        {
            RequireBuffer(buffer);
            RequirePalette(palette);
            EdgeTypes.Validate(type);

            float radius = palette.CornerRadius;
            float u = radius * palette.PropScale;
            Vector3 direction = TileGeometry.EdgeDirection(edgeIndex);
            Vector3 tangent = TileGeometry.EdgeTangent(edgeIndex);
            Vector3 anchor = TileGeometry.SliceAnchor(edgeIndex, radius) + new Vector3(0f, palette.Thickness, 0f);

            switch (type)
            {
                case EdgeType.Habitat:
                    PrimitiveShapes.Dome(buffer, anchor, 0.2f * u * palette.DomeSize, 0.85f, 10, 3, palette.HabitatDome);
                    break;

                case EdgeType.Food:
                    AddGreenhouse(buffer, anchor, tangent, direction, u * palette.GreenhouseSize, palette);
                    break;

                case EdgeType.Oxygen:
                {
                    float t = u * palette.TowerSize;
                    PrimitiveShapes.Frustum(buffer, anchor, 0.1f * t, 0.065f * t, 0.3f * t, 8,
                        palette.OxygenTower, palette.OxygenTower, false);
                    PrimitiveShapes.Frustum(buffer, anchor + Up(0.3f * t), 0.1f * t, 0f, 0.12f * t, 8,
                        palette.OxygenCap, palette.OxygenCap, false);
                    break;
                }

                case EdgeType.Water:
                {
                    float w = u * palette.PoolSize;
                    PrimitiveShapes.Frustum(buffer, anchor, 0.23f * w, 0.23f * w, 0.035f * w, 12,
                        palette.PoolRim, palette.PoolRim, true);
                    PrimitiveShapes.Frustum(buffer, anchor + Up(0.035f * w), 0.185f * w, 0.185f * w, 0.008f * w, 12,
                        palette.WaterSurface, palette.WaterSurface, true);
                    break;
                }

                case EdgeType.Electricity:
                    AddSolarPanel(buffer, anchor, u * palette.PanelSize, palette);
                    break;

                case EdgeType.Regolith:
                    AddRock(buffer, anchor, direction, tangent, edgeIndex, u * palette.RockSize, palette);
                    break;

                case EdgeType.Conveyor:
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, "Geçersiz kenar tipi.");
            }
        }

        /// <summary>
        /// Bant kenarlarını çizer: her bant kenarının orta noktasından merkeze uzanan yükseltilmiş
        /// şerit ve merkezde bir göbek. Karoda bant kenarı yoksa hiçbir şey eklemez.
        /// </summary>
        public static void AddConveyor(MeshBuffer buffer, Tile tile, TilePalette palette)
        {
            RequireBuffer(buffer);
            RequirePalette(palette);

            if (tile.CountOf(EdgeType.Conveyor) == 0)
            {
                return;
            }

            float radius = palette.CornerRadius;
            float apothem = TileGeometry.Apothem(radius);
            float thickness = palette.Thickness;

            for (int i = 0; i < TileGeometry.SliceCount; i++)
            {
                if (tile.GetEdge(i) != EdgeType.Conveyor)
                {
                    continue;
                }
                Vector3 direction = TileGeometry.EdgeDirection(i);
                Vector3 center = direction * (apothem * 0.5f) + Up(thickness + palette.BeltHeight * 0.5f);
                PrimitiveShapes.Box(buffer, center, TileGeometry.EdgeTangent(i), Vector3.up, direction,
                    new Vector3(palette.BeltHalfWidth * radius, palette.BeltHeight * 0.5f, apothem * 0.5f), palette.ConveyorBelt);
            }

            PrimitiveShapes.Frustum(buffer, Up(thickness), palette.HubRadius * radius, palette.HubRadius * radius,
                palette.BeltHeight + HubExtraHeight, 6, palette.ConveyorHub, palette.ConveyorHub, true);
        }

        /// <summary>İniş modülü: karonun kenarı boyunca gri çerçeve ve merkezde modül.</summary>
        public static void AddLandingModule(MeshBuffer buffer, TilePalette palette)
        {
            RequireBuffer(buffer);
            RequirePalette(palette);

            float radius = palette.CornerRadius;
            float inner = radius - LandingFrameWidth;
            Vector3 lift = Up(palette.Thickness + LandingFrameLift);

            for (int i = 0; i < TileGeometry.SliceCount; i++)
            {
                buffer.AddQuadOutward(
                    TileGeometry.CornerBefore(i, radius) + lift,
                    TileGeometry.CornerAfter(i, radius) + lift,
                    TileGeometry.CornerAfter(i, inner) + lift,
                    TileGeometry.CornerBefore(i, inner) + lift,
                    palette.LandingFrame, Vector3.zero);
            }

            Vector3 top = Up(palette.Thickness);
            PrimitiveShapes.Frustum(buffer, top, 0.26f * radius, 0.2f * radius, 0.12f, 8,
                palette.LanderBody, palette.LanderBody, true);
            PrimitiveShapes.Dome(buffer, top + Up(0.12f), 0.14f * radius, 0.8f, 8, 3, palette.LanderDome);
        }

        private static void AddGreenhouse(MeshBuffer buffer, Vector3 anchor, Vector3 tangent, Vector3 direction,
            float u, TilePalette palette)
        {
            float halfLength = 0.19f * u;
            float halfWidth = 0.11f * u;
            float wallHeight = 0.09f * u;
            float roofHeight = 0.07f * u;

            PrimitiveShapes.Box(buffer, anchor + Up(wallHeight * 0.5f), tangent, Vector3.up, direction,
                new Vector3(halfLength, wallHeight * 0.5f, halfWidth), palette.GreenhouseFrame);
            PrimitiveShapes.GableRoof(buffer, anchor + Up(wallHeight), tangent, direction,
                halfLength, halfWidth, roofHeight, palette.GreenhouseGlass);
        }

        private static void AddSolarPanel(MeshBuffer buffer, Vector3 anchor, float u, TilePalette palette)
        {
            // Direk, eğik panelin alt yüzüne kadar çıkar; arada boşluk kalmaz.
            PrimitiveShapes.Box(buffer, anchor + Up(0.07f * u), Vector3.right, Vector3.up, Vector3.forward,
                new Vector3(0.02f * u, 0.07f * u, 0.02f * u), palette.PropMetal);

            // Paneller hangi dilimde olursa olsun aynı yöne (batıya, ışığa doğru) 35° yatıktır;
            // güneyden bakan kamerada bir kenarı yüksek, bir kenarı alçak göründüğü için eğim okunur.
            const float tilt = 35f * Mathf.Deg2Rad;
            Vector3 normal = new Vector3(-Mathf.Sin(tilt), Mathf.Cos(tilt), 0f);
            Vector3 across = new Vector3(Mathf.Cos(tilt), Mathf.Sin(tilt), 0f);
            PrimitiveShapes.Box(buffer, anchor + Up(0.16f * u), across, normal, Vector3.forward,
                new Vector3(0.17f * u, 0.012f * u, 0.11f * u), palette.SolarPanel);
        }

        private static void AddRock(MeshBuffer buffer, Vector3 anchor, Vector3 direction, Vector3 tangent,
            int edgeIndex, float u, TilePalette palette)
        {
            // Çeşitleme rastgele değil, kenar indeksinden gelir: aynı karo hep aynı görünür.
            float along = 0.03f * u * ((edgeIndex % 3) - 1);
            float across = 0.03f * u * ((edgeIndex % 2) * 2 - 1);
            float rockRadius = 0.14f * u * RockScale[edgeIndex];
            PrimitiveShapes.Dome(buffer, anchor + direction * along + tangent * across, rockRadius, 0.9f, 6, 2,
                palette.Rock, RockOutline, edgeIndex);
        }

        /// <summary>
        /// Konulabilir hücreyi gösteren düz altıgen halka (zemin düzeyinde). Çağıran mesh'i işi
        /// bitince yok etmelidir.
        /// </summary>
        public static Mesh BuildFrontierMarkerMesh(TilePalette palette)
        {
            RequirePalette(palette);
            var buffer = new MeshBuffer(palette.LightDirection, palette.Ambient);
            float radius = palette.CornerRadius;
            Vector3 lift = Up(MarkerLift);
            Vector3 below = Up(-1f);

            for (int i = 0; i < TileGeometry.SliceCount; i++)
            {
                buffer.AddQuadOutward(
                    TileGeometry.CornerBefore(i, radius * MarkerOuter) + lift,
                    TileGeometry.CornerAfter(i, radius * MarkerOuter) + lift,
                    TileGeometry.CornerAfter(i, radius * MarkerInner) + lift,
                    TileGeometry.CornerBefore(i, radius * MarkerInner) + lift,
                    palette.FrontierMarker, below);
            }
            return buffer.ToMesh("Konulabilir hücre");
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
