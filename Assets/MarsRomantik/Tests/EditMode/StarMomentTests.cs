using System.Collections.Generic;
using System.Linq;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Tiles;
using MarsRomantik.Game.Play;
using MarsRomantik.Game.View;
using NUnit.Framework;
using UnityEngine;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>Yıldız karo anı (polish, Ege 2026-12-07): renk alan yıldız parlar ve kendi sesini çalar.</summary>
    public class StarMomentTests
    {
        private readonly List<Object> _created = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (Object item in _created)
            {
                Object.DestroyImmediate(item);
            }
            _created.Clear();
        }

        [Test]
        public void StarFlashes_WhenItTakesAColor()
        {
            var palette = ScriptableObject.CreateInstance<TilePalette>();
            _created.Add(palette);
            var host = new GameObject("Yıldız anı testi");
            _created.Add(host);
            host.AddComponent<MapView>().Configure(palette, null, 1f);
            var controller = host.AddComponent<PlacementController>();
            controller.Begin(new ListSource(new[] { EdgeTypes.AdaptiveTile, Tile.Uniform(EdgeType.Circle), Tile.Uniform(EdgeType.Circle) }));
            CellMap map = controller.Session.Map;

            CellCoord star = map.GetFrontierSorted().First();
            Assert.AreEqual(PlacementResult.Ok, controller.Session.TryPlaceHand(star));
            CollectionAssert.AreEqual(new[] { star }, controller.LastStarsColored, "Konan yıldız başlangıç karosunun rengini aldı");

            CellCoord next = map.GetFrontierSorted().First(c => Enumerable.Range(0, CellEdges.Count)
                .Any(e => c.Neighbor((CellEdge)e) == star));
            Assert.AreEqual(PlacementResult.Ok, controller.Session.TryPlaceHand(next));
            CollectionAssert.Contains(controller.LastStarsColored, star, "Yanına konan karo yıldızı boyadı");

            CellCoord far = map.GetFrontierSorted().FirstOrDefault(c => Enumerable.Range(0, CellEdges.Count)
                .All(e => c.Neighbor((CellEdge)e) != star));
            if (controller.Session.HasHand && map.IsFrontier(far))
            {
                Assert.AreEqual(PlacementResult.Ok, controller.Session.TryPlaceHand(far));
                Assert.IsEmpty(controller.LastStarsColored, "Yıldızdan uzakta an yok");
            }
            Assert.AreEqual("star", MarsRomantik.Game.Play.GameAudio.ClipNames(Sound.Star)[0]);
            Assert.IsNotNull(Resources.Load<AudioClip>("Audio/star"), "Ses dosyası var");
            controller.ReleaseResources();
        }
    }
}
