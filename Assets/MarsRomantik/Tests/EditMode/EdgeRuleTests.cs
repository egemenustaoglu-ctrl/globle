using System.Collections.Generic;
using MarsRomantik.Core.Hex;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;
using MarsRomantik.Game.Play;
using MarsRomantik.Game.View;
using NUnit.Framework;
using UnityEngine;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>M1-2 testleri: kenar uyumu, hat kısıtı, kapalı hücre vurgusu, tıkanma ölçümü.</summary>
    public class EdgeRuleTests
    {
        private const EdgeType N = EdgeType.Neutral;
        private const EdgeType C = EdgeType.Circle;
        private const EdgeType T = EdgeType.Track;

        private static readonly HexCoord East = new HexCoord(1, 0);

        // Batı kenarı (3) hat; diğerleri Nötr.
        private static readonly Tile TrackWest = new Tile(N, N, N, T, N, N);

        // ---------- Uyum ----------

        [Test]
        public void EdgeFits_OpenMatchMismatch_AreReportedPerEdge()
        {
            var map = new HexMap();
            Assert.AreEqual(PlacementResult.Ok, map.TryPlace(East, Tile.Uniform(C)));

            // (1,-1) hücresi: Güneybatı (2) başlangıca, Güneydoğu (1) Doğu'daki Daire karosuna bakar.
            var cell = new HexCoord(1, -1);
            var tile = new Tile(N, C, N, N, N, N);
            EdgeFit[] fits = map.GetEdgeFits(cell, tile);

            Assert.AreEqual(EdgeFit.Match, fits[1], "Daire–Daire uyumlu.");
            Assert.AreEqual(EdgeFit.Match, fits[2], "Nötr–Nötr uyumlu.");
            foreach (int open in new[] { 0, 3, 4, 5 })
            {
                Assert.AreEqual(EdgeFit.Open, fits[open], "Boş hücreye bakan kenar " + open);
            }

            EdgeFit[] other = map.GetEdgeFits(cell, Tile.Uniform(EdgeType.Square));
            Assert.AreEqual(EdgeFit.Mismatch, other[1]);
            Assert.AreEqual(EdgeFit.Mismatch, other[2]);

            EdgeFit[] track = map.GetEdgeFits(cell, Tile.Uniform(T));
            Assert.AreEqual(EdgeFit.TrackBlocked, track[1], "Hat–Daire: hat kısıtı.");
            Assert.AreEqual(EdgeFit.TrackBlocked, track[2], "Hat–Nötr: hat kısıtı.");

            var into = new EdgeFit[6];
            map.GetEdgeFits(cell, tile, into);
            CollectionAssert.AreEqual(fits, into, "Bellek ayırmayan biçim aynı sonucu vermeli.");
            Assert.Throws<System.ArgumentException>(() => map.GetEdgeFits(cell, tile, new EdgeFit[3]));
        }

        [Test]
        public void TrackFacingTrack_IsAMatch()
        {
            var map = new HexMap();
            Assert.AreEqual(PlacementResult.Ok, map.TryPlace(East, new Tile(T, N, N, N, N, N)));
            EdgeFit[] fits = map.GetEdgeFits(new HexCoord(2, 0), TrackWest);
            Assert.AreEqual(EdgeFit.Match, fits[3]);
        }

        [Test]
        public void ElementMismatch_DoesNotBlockPlacement()
        {
            var map = new HexMap();
            Assert.AreEqual(PlacementResult.Ok, map.TryPlace(East, Tile.Uniform(C)));
            Assert.AreEqual(PlacementResult.Ok, map.TryPlace(new HexCoord(2, 0), Tile.Uniform(EdgeType.Bolt)));
        }

        // ---------- Hat kısıtı ----------

        [Test]
        public void Track_FacingANonTrackEdge_IsRejected_BothWays()
        {
            var map = new HexMap();
            // Doğu hücresinin Batı kenarı başlangıca (Nötr) bakar: hat → Nötr reddedilir.
            Assert.AreEqual(PlacementResult.TrackMismatch, map.TryPlace(East, TrackWest));
            Assert.AreEqual(1, map.Count, "Reddedilen yerleştirme haritayı değiştirmemeli.");

            // Hat dışarı bakarsa kabul edilir (boş hücreye bakan hat serbest).
            Tile trackOut = TrackWest.RotatedClockwise(3); // hat Doğu'ya (0) bakar
            Assert.AreEqual(PlacementResult.Ok, map.TryPlace(East, trackOut));

            // Ters yön: komşunun hattına hat olmayan kenar bakamaz.
            Assert.AreEqual(PlacementResult.TrackMismatch, map.TryPlace(new HexCoord(2, 0), Tile.Uniform(C)));
            // Hat hatta bakarsa kabul edilir.
            Assert.AreEqual(PlacementResult.Ok, map.TryPlace(new HexCoord(2, 0), TrackWest));
        }

        [Test]
        public void Track_ChecksEveryNeighbor_NotJustOne()
        {
            var map = new HexMap();
            Assert.AreEqual(PlacementResult.Ok, map.TryPlace(East, new Tile(T, N, N, N, N, N))); // hat Doğu'ya
            // (2,-1): Güneybatı (2) kenarı (1,0)'ın Kuzeydoğu'suna (Nötr) bakar; (2,0) boş.
            // Hattı yalnızca boşluğa bakan karo kabul edilir; Nötr'e bakan hat reddedilir.
            var cell = new HexCoord(2, -1);
            Assert.AreEqual(PlacementResult.Ok, map.CheckPlacement(cell, new Tile(T, N, N, N, N, N)));
            Assert.AreEqual(PlacementResult.TrackMismatch, map.CheckPlacement(cell, new Tile(N, N, T, N, N, N)));
        }

        [Test]
        public void TrackTile_IsAcceptedNextToStart_OnlyWhenNoTrackFacesIt()
        {
            var tile = new Tile(C, EdgeType.Triangle, EdgeType.Square, EdgeType.Cross, EdgeType.Bolt, T); // hat kenar 5
            for (int rotation = 0; rotation < 6; rotation++)
            {
                for (int side = 0; side < 6; side++)
                {
                    var map = new HexMap();
                    var direction = (HexDirection)side;
                    HexCoord cell = HexCoord.Origin.Neighbor(direction);
                    Tile rotated = tile.RotatedClockwise(rotation);
                    bool facesStartWithTrack = rotated[HexDirections.Opposite(direction)] == T;
                    Assert.AreEqual(facesStartWithTrack ? PlacementResult.TrackMismatch : PlacementResult.Ok,
                        map.TryPlace(cell, rotated), $"dönüş {rotation} kenar {side}");
                }
            }
        }

        [Test]
        public void Session_CheckHand_FollowsTheRotation()
        {
            var session = new PlacementSession(new FixedTileSource(TrackWest));
            Assert.AreEqual(PlacementResult.TrackMismatch, session.CheckHand(East));
            for (int i = 0; i < 3; i++)
            {
                session.RotateHandClockwise();
            }
            Assert.AreEqual(PlacementResult.Ok, session.CheckHand(East), "Hat dışarı dönünce konabilmeli.");
            Assert.IsNotNull(session.GetHandEdgeFits(East));
            Assert.AreEqual(PlacementResult.TrackMismatch, new PlacementSession(new FixedTileSource(TrackWest)).TryPlaceHand(East));
        }

        // ---------- Görünüm ----------

        [Test]
        public void Highlight_MarksTrackBlockedCells_AndRefreshesOnRotate()
        {
            var created = new List<Object>();
            GameObject host = null;
            try
            {
                var palette = ScriptableObject.CreateInstance<TilePalette>();
                created.Add(palette);
                host = new GameObject("Vurgu testi");
                created.Add(host);
                var mapView = host.AddComponent<MapView>();
                mapView.Configure(palette, null, 1f);
                var highlight = host.AddComponent<FrontierHighlightView>();
                var controller = host.AddComponent<PlacementController>();
                controller.Configure(null, highlight, 1);

                controller.Begin(new FixedTileSource(TrackWest));
                // Başlangıçta altı komşunun hepsi başlangıç karosuna bakar; hattın baktığı tek hücre kapalı.
                Assert.AreEqual(6, highlight.MarkerCount);
                Assert.AreEqual(1, highlight.BlockedCount);
                Assert.IsTrue(highlight.IsBlocked(East), "Hat Batı'ya bakarken Doğu hücresi kapalı olmalı.");

                controller.RotateHand();
                Assert.AreEqual(1, highlight.BlockedCount);
                Assert.IsFalse(highlight.IsBlocked(East), "Döndürünce vurgu yenilenmeli.");
                Assert.IsTrue(highlight.IsBlocked(new HexCoord(0, 1)), "Hat Kuzeybatı'ya dönünce Güneydoğu hücresi kapalı olmalı.");

                // Vurgu yalnızca gösterimdir: kapalı hücreye tıklamak hiçbir şeyi değiştirmez.
                controller.HoverAt(mapView.Layout.CellToWorld(new HexCoord(0, 1)));
                Tile handBefore = controller.Session.Hand;
                Assert.IsFalse(controller.PlaceAtHover(), "Kapalı hücreye karo konmamalı.");
                Assert.AreEqual(1, controller.Session.Map.Count);
                Assert.AreEqual(handBefore, controller.Session.Hand);
                Assert.IsTrue(controller.Session.HasHand);
                Assert.Less(controller.HandObject.transform.localScale.x, 1f, "Kapalı hücrede el küçülmeli ki ⊘ görünsün.");
            }
            finally
            {
                if (host != null)
                {
                    host.GetComponent<PlacementController>()?.ReleaseResources();
                    host.GetComponent<FrontierHighlightView>()?.ReleaseResources();
                    host.GetComponent<MapView>()?.ReleaseResources();
                }
                foreach (Object item in created)
                {
                    Object.DestroyImmediate(item);
                }
            }
        }

        [Test]
        public void BlockedMarker_IsFlat_InsideTheHex_AndDiffersFromTheOpenRing()
        {
            var palette = ScriptableObject.CreateInstance<TilePalette>();
            Mesh open = OverlayMeshBuilder.BuildFrontierMarkerMesh(palette);
            Mesh blocked = OverlayMeshBuilder.BuildBlockedMarkerMesh(palette);
            try
            {
                Assert.AreNotEqual(open.vertexCount, blocked.vertexCount);
                foreach (Vector3 normal in blocked.normals)
                {
                    Assert.Less(Vector3.Distance(Vector3.up, normal), 1e-4f);
                }
                foreach (Vector3 vertex in blocked.vertices)
                {
                    Assert.LessOrEqual(new Vector2(vertex.x, vertex.z).magnitude, palette.CornerRadius);
                    Assert.Less(vertex.y, palette.Thickness);
                }
            }
            finally
            {
                Object.DestroyImmediate(open);
                Object.DestroyImmediate(blocked);
                Object.DestroyImmediate(palette);
            }
        }

        [Test]
        public void GlowMesh_LightsOnlyMatchingEdges_OnTheEdgeLine_FacingUp()
        {
            var palette = ScriptableObject.CreateInstance<TilePalette>();
            var one = new EdgeFit[6];
            one[2] = EdgeFit.Match;
            one[0] = EdgeFit.Mismatch;
            one[1] = EdgeFit.Open;
            var three = new EdgeFit[6];
            three[0] = three[3] = three[5] = EdgeFit.Match;
            three[1] = EdgeFit.TrackBlocked;
            Mesh single = OverlayMeshBuilder.BuildEdgeGlowMesh(palette, one, 0.5f);
            Mesh triple = OverlayMeshBuilder.BuildEdgeGlowMesh(palette, three, 0.5f);
            try
            {
                Assert.Greater(single.vertexCount, 0);
                Assert.AreEqual(single.vertexCount * 3, triple.vertexCount, "Her uyumlu kenar aynı miktarda ışık eklemeli.");
                foreach (Vector3 normal in triple.normals)
                {
                    Assert.Less(Vector3.Distance(Vector3.up, normal), 1e-4f, "Işık yukarı bakmalı.");
                }
                // Işık kenar çizgisinde: sembollerin bulunduğu karonun içine girmez, karonun yüksekliğinin üstündedir.
                Vector3 edgeDirection = TileGeometry.CornerBefore(2, 1f) + TileGeometry.CornerAfter(2, 1f);
                edgeDirection.y = 0f;
                edgeDirection.Normalize();
                float apothem = Mathf.Sqrt(3f) / 2f;
                foreach (Vector3 vertex in single.vertices)
                {
                    Assert.GreaterOrEqual(vertex.y, 0.5f - 1e-4f);
                    float along = Vector3.Dot(new Vector3(vertex.x, 0f, vertex.z), edgeDirection);
                    Assert.Greater(along, apothem * 0.85f, "Işık karonun içine, sembollere girmemeli.");
                    Assert.Less(along, apothem * 1.15f);
                }
            }
            finally
            {
                Object.DestroyImmediate(single);
                Object.DestroyImmediate(triple);
                Object.DestroyImmediate(palette);
            }
        }

        [Test]
        public void Glow_FollowsTheHoveredCell_AndHidesOnBlockedCells()
        {
            var created = new List<Object>();
            GameObject host = null;
            try
            {
                var palette = ScriptableObject.CreateInstance<TilePalette>();
                created.Add(palette);
                host = new GameObject("Işıldama testi");
                created.Add(host);
                var mapView = host.AddComponent<MapView>();
                mapView.Configure(palette, null, 1f);
                var highlight = host.AddComponent<FrontierHighlightView>();
                // Bileşen elle eklenmez: eski sahnelerde de ışık yanması için denetleyici kendisi eklemeli.
                var controller = host.AddComponent<PlacementController>();
                controller.Configure(null, highlight, 1);
                controller.Begin(new FixedTileSource(TrackWest));
                var glow = host.GetComponent<EdgeGlowView>();
                Assert.IsNotNull(glow, "Denetleyici ışıldama bileşenini kendisi eklemeli.");

                var fits = new EdgeFit[6];
                int litCells = 0;
                foreach (HexCoord cell in controller.Session.Map.GetFrontierSorted())
                {
                    controller.HoverAt(mapView.Layout.CellToWorld(cell));
                    controller.Session.Map.GetEdgeFits(cell, controller.Session.Hand, fits);
                    int expected = 0;
                    foreach (EdgeFit fit in fits)
                    {
                        expected += fit == EdgeFit.Match ? 1 : 0;
                    }
                    if (highlight.IsBlocked(cell))
                    {
                        Assert.IsFalse(glow.IsShowing, "Kapalı hücrede ışık yanmamalı.");
                        continue;
                    }
                    Assert.AreEqual(expected > 0, glow.IsShowing, cell.ToString());
                    Assert.AreEqual(expected, glow.GlowingEdges, cell.ToString());
                    litCells += glow.IsShowing ? 1 : 0;
                }
                Assert.Greater(litCells, 0, "Başlangıç karosunun yanında en az bir hücrede ışık yanmalı.");

                glow.Show(East, new[] { EdgeFit.Match, EdgeFit.Open, EdgeFit.Open, EdgeFit.Open, EdgeFit.Open, EdgeFit.Open }, 0.3f);
                Assert.IsTrue(glow.IsShowing);
                glow.Show(East, new EdgeFit[6], 0.3f);
                Assert.IsFalse(glow.IsShowing, "Uyumlu kenar yoksa ışık sönmeli.");
            }
            finally
            {
                if (host != null)
                {
                    host.GetComponent<PlacementController>()?.ReleaseResources();
                    host.GetComponent<EdgeGlowView>()?.ReleaseResources();
                    host.GetComponent<FrontierHighlightView>()?.ReleaseResources();
                    host.GetComponent<MapView>()?.ReleaseResources();
                }
                foreach (Object item in created)
                {
                    Object.DestroyImmediate(item);
                }
            }
        }

        // ---------- Tıkanma ölçümü ----------
        // Ölçüm, kural değil (Backlog M1-2; Ege'nin kararı: oyun konabilirliği denetlemez). Ölçüm alta gönderme
        // kullanmaz: her karo, oyuncu modelinin seçtiği geçerli bir yere konur. Elde hiçbir
        // hücreye hiçbir dönüşle konamayan karo kalırsa oyun tıkanmış sayılır. Sonuçlar teslim notuna yazılır.

        [Test]
        public void StallRate_RandomPlayer_StaysNearZero()
        {
            // Rastgele oyuncu (hücre, dönüş) çiftlerinden birini eşit olasılıkla seçer; bu bir alt sınırdır.
            double rate = MeasureStalls(1000, 40, polluter: false, out string report);
            TestContext.WriteLine("Rastgele oyuncu, 40 karo: " + report);
            Debug.Log("[Tıkanma ölçümü] Rastgele oyuncu, 40 karo: " + report);
            Assert.Less(rate, 0.05, "Tıkanma beklenenden yüksek; Ege'ye götürülmeli. " + report);
        }

        [Test]
        public void StallRate_TrackPolluter_IsMeasured()
        {
            // Kötü oyuncu: her hamlede boş hücreye bakan hat kenarı (açık hat ucu) sayısını en çoğa çıkaran yeri
            // seçer; sınırı bilerek kirletir. Uzun oyun için deste üç katı da denenir.
            double shortRate = MeasureStalls(300, 40, polluter: true, out string shortReport);
            double longRate = MeasureStalls(300, 120, polluter: true, out string longReport);
            TestContext.WriteLine("Kirletici oyuncu, 40 karo: " + shortReport);
            TestContext.WriteLine("Kirletici oyuncu, 120 karo: " + longReport);
            Debug.Log("[Tıkanma ölçümü] Kirletici oyuncu, 40 karo: " + shortReport + " | 120 karo: " + longReport);
            Assert.Less(Mathf.Max((float)shortRate, (float)longRate), 0.05f,
                "Kirletici oyuncuyla tıkanma yüksek; Ege'ye götürülmeli.");
        }

        private static double MeasureStalls(int games, int deckSize, bool polluter, out string report)
        {
            var config = new GameConfig(deckSize, new[] { 10, 50, 27, 10, 3 }, new[] { 0, 21, 21, 21, 21, 10, 6 }, 10, 1, 3);
            int stalled = 0;
            int stalledAtMove = 0;
            for (int seed = 1; seed <= games; seed++)
            {
                var session = new PlacementSession(new TileDeck(seed, config));
                var player = new SeededRandom(seed * 7919);
                int moves = 0;
                while (session.HasHand)
                {
                    var options = new List<(HexCoord cell, int turns, int score)>();
                    foreach (HexCoord cell in session.Map.GetFrontierSorted())
                    {
                        for (int turns = 0; turns < 6; turns++)
                        {
                            Tile rotated = session.Hand.RotatedClockwise(turns);
                            if (session.Map.CheckPlacement(cell, rotated) == PlacementResult.Ok)
                            {
                                options.Add((cell, turns, polluter ? OpenTrackEnds(session.Map, cell, rotated) : 0));
                            }
                        }
                    }
                    if (options.Count == 0)
                    {
                        stalled++;
                        stalledAtMove += moves;
                        break;
                    }

                    int best = int.MinValue;
                    foreach (var option in options)
                    {
                        best = System.Math.Max(best, option.score);
                    }
                    options.RemoveAll(option => option.score < best);
                    (HexCoord chosen, int chosenTurns, int _) = options[player.NextInt(options.Count)];
                    for (int t = 0; t < chosenTurns; t++)
                    {
                        session.RotateHandClockwise();
                    }
                    Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(chosen));
                    moves++;
                }
            }
            double rate = (double)stalled / games;
            report = $"{stalled}/{games} oyun tıkandı (%{rate * 100:0.0}); ortalama tıkanma hamlesi: "
                + (stalled > 0 ? (stalledAtMove / (double)stalled).ToString("0.0") : "-");
            return rate;
        }

        /// <summary>Karo hücreye konsaydı boş hücreye bakan hat kenarı sayısı.</summary>
        private static int OpenTrackEnds(HexMap map, HexCoord cell, Tile tile)
        {
            int count = 0;
            for (int i = 0; i < HexDirections.Count; i++)
            {
                if (tile.GetEdge(i) == T && !map.IsOccupied(cell.Neighbor((HexDirection)i)))
                {
                    count++;
                }
            }
            return count;
        }
    }
}
