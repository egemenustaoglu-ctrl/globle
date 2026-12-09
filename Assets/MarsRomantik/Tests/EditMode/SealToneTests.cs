using System.Collections.Generic;
using System.Linq;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;
using MarsRomantik.Game.Play;
using MarsRomantik.Game.View;
using NUnit.Framework;
using UnityEngine;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>Ses turu (Ege, 2026-12-07): alan kapanınca yükselen ton; zincir ve günlük gezegende sakin döngü.</summary>
    public class SealToneTests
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
        public void ClosingAPatch_FindsItsSize_AndBiggerPatchesSoundHigher()
        {
            Assert.Less(PlacementController.SealPitch(3), PlacementController.SealPitch(12));
            Assert.AreEqual(PlacementController.SealPitch(25), PlacementController.SealPitch(80), "Üst sınır");

            // Her dilimi daire olan karolar: gezegen dolunca tek büyük alan kapanır; yolda kapanan alan yok.
            var palette = ScriptableObject.CreateInstance<TilePalette>();
            _created.Add(palette);
            var host = new GameObject("Kapanma testi");
            _created.Add(host);
            host.AddComponent<MapView>().Configure(palette, null, 1f);
            var controller = host.AddComponent<PlacementController>();
            controller.Begin(new FixedTileSource(Tile.Uniform(EdgeType.Circle)), planet: Planet.Get(1));
            int sealedBefore = 0;
            while (controller.Session.HasHand)
            {
                CellCoord cell = controller.Session.Map.GetFrontierSorted().First();
                Assert.AreEqual(PlacementResult.Ok, controller.Session.TryPlaceHand(cell));
                if (controller.Session.HasHand)
                {
                    sealedBefore = Mathf.Max(sealedBefore, controller.LastSealedSize);
                }
            }
            Assert.AreEqual(0, sealedBefore, "Gezegen dolmadan daire alanı kapanmaz");
            Assert.Greater(controller.LastSealedSize, 70, "Son karo bütün daireleri kapattı"); // 18 hücre (2026-12-09)
            Assert.AreEqual("seal", GameAudio.ClipNames(Sound.Seal)[0]);
            Assert.IsNotNull(Resources.Load<AudioClip>("Audio/seal"));
            Assert.IsNotNull(Resources.Load<AudioClip>("Audio/" + GameAudio.MusicName(Music.Ambient)), "Ambiyans dosyası");
            controller.ReleaseResources();
        }
    }
}
