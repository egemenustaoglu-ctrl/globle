using System.Collections.Generic;
using System.Linq;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Tiles;
using MarsRomantik.Game.Play;
using MarsRomantik.Game.View;
using NUnit.Framework;
using UnityEngine;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>Mobil dokunma (Ege, 2026-12-07): Rotate düğmesi, düğme çevresinden basma.</summary>
    public class TouchTests
    {
        private readonly List<Object> _created = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            PointerInput.TouchSeen = false;
            foreach (Object item in _created)
            {
                Object.DestroyImmediate(item);
            }
            _created.Clear();
            GameSettings.Current = new GameSettings(new MemorySettingsStore());
        }

        [Test]
        public void TouchShowsARotateButton_AndButtonsAcceptNearbyTaps()
        {
            GameSettings.Current = new GameSettings(new MemorySettingsStore());
            GameSettings.Current.TutorialDone = true;
            var palette = ScriptableObject.CreateInstance<TilePalette>();
            _created.Add(palette);
            var host = new GameObject("Dokunma testi");
            _created.Add(host);
            host.AddComponent<MapView>().Configure(palette, null, 1f);
            var controller = host.AddComponent<PlacementController>();
            var hud = host.AddComponent<HudView>();
            hud.Configure(controller, null, null);
            controller.Begin(new ListSource(new[] { new Tile(EdgeType.Circle, EdgeType.Neutral, EdgeType.Neutral,
                EdgeType.Neutral, EdgeType.Neutral), Tile.Uniform(EdgeType.Neutral) }));
            hud.Bind();
            hud.TickHover();
            Assert.IsFalse(hud.TryGetButton(HudButton.RotateTile, out _), "Farede Rotate düğmesi yok");

            PointerInput.TouchSeen = true;
            hud.TickHover();
            Assert.IsTrue(hud.TryGetButton(HudButton.RotateTile, out HudButtonSlot rotate), "Dokunmatikte Rotate");
            int before = controller.Session.HandRotation;
            Assert.IsTrue(hud.Press(HudButton.RotateTile));
            Assert.AreNotEqual(before, controller.Session.HandRotation, "Karo döndü");

            // Düğmenin hemen dışına dokunmak da basar; uzağa dokunmak basmaz.
            var outside = new Vector2Int(rotate.Rect.x + rotate.Rect.width / 2, rotate.Rect.yMax + 2); // hemen üstü (yanında "?" var)
            Assert.AreEqual(HudButton.None, hud.ButtonAt(outside));
            Assert.AreEqual(HudButton.RotateTile, hud.ButtonNear(outside, HudView.TouchSlop));
            Assert.AreEqual(HudButton.None, hud.ButtonNear(new Vector2Int(0, 0), HudView.TouchSlop), "Ekranın ortası boş");
            hud.Unbind();
            hud.ReleaseResources();
            controller.ReleaseResources();
        }
    }
}
