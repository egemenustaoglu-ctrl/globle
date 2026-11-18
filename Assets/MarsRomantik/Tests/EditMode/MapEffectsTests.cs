using MarsRomantik.Core.Hex;
using MarsRomantik.Game.Play;
using NUnit.Framework;
using UnityEngine;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>Haritanın toplu hareketleri (Ege, 2026-11-18): görev dalgası, açılış inişi, oyun sonu çöküşü.</summary>
    public class MapEffectsTests
    {
        [Test]
        public void Wave_GoesUpThenDips_AndSettles()
        {
            Assert.AreEqual(0f, MapEffects.WaveOffset(0f));
            Assert.AreEqual(0f, MapEffects.WaveOffset(1f));
            Assert.Greater(MapEffects.WaveOffset(0.2f), 0.05f, "Önce yukarı kıpraşır.");
            Assert.Less(MapEffects.WaveOffset(0.7f), 0f, "Sonra az aşağı iner.");
            Assert.Less(Mathf.Abs(MapEffects.WaveOffset(0.7f)), MapEffects.WaveOffset(0.2f), "Sönerek.");
            for (float u = 0f; u <= 1f; u += 0.01f)
            {
                Assert.LessOrEqual(Mathf.Abs(MapEffects.WaveOffset(u)), MapEffects.WaveHeight * 1.4f);
            }
        }

        [Test]
        public void Collapse_SinksAndComesBack()
        {
            Assert.AreEqual(0f, MapEffects.CollapseOffset(0f));
            Assert.AreEqual(0f, MapEffects.CollapseOffset(1f));
            Assert.Less(MapEffects.CollapseOffset(0.4f), -0.1f);
        }

        [Test]
        public void IntroDrop_StartsHigh_BouncesAndLands()
        {
            Assert.AreEqual(MapEffects.IntroDropHeight, MapEffects.DropOffset(0f), 1e-4f);
            Assert.AreEqual(0f, MapEffects.DropOffset(1f));
            Assert.AreEqual(1f, MapEffects.EaseOutBounce(1f), 1e-4f);
            Assert.Less(MapEffects.DropOffset(0.4f), MapEffects.DropOffset(0.6f), "Yere değip yeniden seker.");
        }

        [Test]
        public void Distance_CountsHexSteps()
        {
            Assert.AreEqual(0, MapEffects.Distance(HexCoord.Origin, HexCoord.Origin));
            Assert.AreEqual(1, MapEffects.Distance(HexCoord.Origin, new HexCoord(1, 0)));
            Assert.AreEqual(1, MapEffects.Distance(HexCoord.Origin, new HexCoord(1, -1)));
            Assert.AreEqual(2, MapEffects.Distance(HexCoord.Origin, new HexCoord(1, 1)));
            Assert.AreEqual(3, MapEffects.Distance(new HexCoord(-1, 2), new HexCoord(2, -1)));
        }

        [Test]
        public void InEditorTests_EffectsDoNothing_AndTakeNoTime()
        {
            // Animasyonlar yalnızca oyun çalışırken oynar: testler ve Animasyonlar kapalıyken karolar yerinde kalır.
            var host = new GameObject("Etki testi");
            try
            {
                var effects = host.AddComponent<MapEffects>();
                Assert.AreEqual(0f, effects.PlayWave(HexCoord.Origin, 0f));
                Assert.AreEqual(0f, effects.PlayCollapse(HexCoord.Origin, 0f));
                Assert.AreEqual(0f, effects.PlayDrop(HexCoord.Origin, 0f));
                Assert.IsFalse(effects.IsPlaying);
            }
            finally
            {
                Object.DestroyImmediate(host);
            }
        }
    }
}