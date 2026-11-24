using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Tiles;
using MarsRomantik.Game.Play;
using NUnit.Framework;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>
    /// Ege'nin 2026-11-24 istekleri: hat kısıtında sebepli uyarı, gezegeni çevirme hatırlatması (toplam üç kez) ve
    /// kazanılan karo yazısının yavaş, yumuşak yükselmesi.
    /// </summary>
    public sealed class HelpAndFeedbackTests
    {
        [Test]
        public void LineBlockReason_TellsWhetherTheTileCutsALine_OrItsLineHitsAnEdge()
        {
            var map = new CellMap();
            CellCoord a = map.StartCell.Neighbor(CellEdge.UpperRight);
            CellEdge towardStart = DirectionTo(a, map.StartCell);

            // Kendi hattı başlangıç karosunun düz kenarına bakan karo: "LineHitsEdge".
            Tile ownLineIntoStart = WithTrack(towardStart);
            Assert.AreEqual(PlacementResult.TrackMismatch, map.CheckPlacement(a, ownLineIntoStart));
            Assert.AreEqual(LineBlock.LineHitsEdge, map.LineBlockReason(a, ownLineIntoStart));
            Assert.AreEqual(LineBlock.None, map.LineBlockReason(a, Tile.Uniform(EdgeType.Circle)), "Hatsız karo engellenmez");
            Assert.AreEqual(LineBlock.None, map.LineBlockReason(map.StartCell, ownLineIntoStart), "Dolu hücre: sebep yok");

            // Hattı boş bir hücreye bakan karo konur; o hücreye düz kenarlı karo koymak hattı keser: "CutsOffLine".
            CellEdge outward = towardStart;
            for (int i = 0; i < 5; i++)
            {
                CellCoord n = a.Neighbor((CellEdge)i);
                if (n != map.StartCell && !map.IsOccupied(n))
                {
                    outward = (CellEdge)i;
                    break;
                }
            }
            Assert.AreNotEqual(towardStart, outward);
            Assert.AreEqual(PlacementResult.Ok, map.TryPlace(a, WithTrack(outward)));
            CellCoord x = a.Neighbor(outward);
            Assert.AreEqual(PlacementResult.TrackMismatch, map.CheckPlacement(x, Tile.Uniform(EdgeType.Circle)));
            Assert.AreEqual(LineBlock.CutsOffLine, map.LineBlockReason(x, Tile.Uniform(EdgeType.Circle)));

            StringAssert.Contains("cut off a Line", HudText.BlockedLine(LineBlock.CutsOffLine));
            StringAssert.Contains("Line", HudText.BlockedLine(LineBlock.LineHitsEdge));
            Assert.AreEqual(string.Empty, HudText.BlockedLine(LineBlock.None));
        }

        private static CellEdge DirectionTo(CellCoord from, CellCoord to)
        {
            for (int i = 0; i < 5; i++)
            {
                if (from.Neighbor((CellEdge)i) == to)
                {
                    return (CellEdge)i;
                }
            }
            throw new System.InvalidOperationException("Komşu değil");
        }

        private static Tile WithTrack(CellEdge direction)
        {
            var edges = new EdgeType[5];
            for (int i = 0; i < 5; i++)
            {
                edges[i] = (CellEdge)i == direction ? EdgeType.Track : EdgeType.Neutral;
            }
            return new Tile(edges[0], edges[1], edges[2], edges[3], edges[4]);
        }

        [Test]
        public void OrbitReminder_ShowsAfterIdle_HidesWhenTurned_AndStopsAfterThreeShows()
        {
            var reminder = new OrbitReminder();
            int shown = 0;
            float t = 0f;
            Assert.IsFalse(reminder.Update(t, -1f, 0, shown, out _), "İlk hamlelerde hatırlatma yok");
            t += 100f;
            Assert.IsFalse(reminder.Update(t, -1f, 1, shown, out _), "Az karoyla sayaç başlamaz");
            Assert.IsFalse(reminder.Update(t, -1f, OrbitReminder.MinPlaced, shown, out _));
            t += OrbitReminder.IdleSeconds - 1f;
            Assert.IsFalse(reminder.Update(t, -1f, 5, shown, out _), "Süre dolmadı");
            t += 2f;
            Assert.IsTrue(reminder.Update(t, -1f, 5, shown, out bool started));
            Assert.IsTrue(started);
            shown++;
            Assert.IsTrue(reminder.Update(t + 1f, -1f, 5, shown, out started), "Bir süre görünür");
            Assert.IsFalse(started);
            Assert.IsFalse(reminder.Update(t + 2f, t + 1.5f, 5, shown, out _), "Gezegeni çevirince kalkar");
            // Çevirmeye devam etmeyen oyuncuya iki kez daha, sonra hiç.
            t += 2f;
            for (int i = 0; i < 5; i++)
            {
                t += OrbitReminder.IdleSeconds + OrbitReminder.ShowSeconds + 1f;
                reminder.Update(t, -1f, 10, shown, out started);
                if (started)
                {
                    shown++;
                }
            }
            Assert.AreEqual(OrbitReminder.MaxShows, shown, "Toplam üç kez");
        }

        [Test]
        public void OrbitHintCount_IsSavedAcrossGames()
        {
            var store = new MemorySettingsStore();
            var settings = new GameSettings(store);
            Assert.AreEqual(0, settings.OrbitHintsShown);
            settings.CountOrbitHint();
            settings.CountOrbitHint();
            Assert.AreEqual(2, new GameSettings(store).OrbitHintsShown, "Yeni oturumda da sayılır");
        }

        [Test]
        public void TilesRise_IsSlow_Eased_PopsIn_AndShrinksAway()
        {
            Assert.GreaterOrEqual(HudView.TilesRiseSeconds, 2f, "Oyuncu iyice görsün");
            (float startRise, float startScale) = HudView.TilesRise(0f);
            Assert.AreEqual(0f, startRise, 1e-4f);
            Assert.AreEqual(0f, startScale, 1e-4f);
            (float midRise, float midScale) = HudView.TilesRise(0.5f);
            Assert.AreEqual(3f, midScale, 1e-4f, "Ortada tam boy");
            Assert.Greater(midRise, HudView.TilesRiseDistance * 0.5f, "Yavaşlayarak: yolun yarısından fazlası ilk yarıda");
            (float endRise, float endScale) = HudView.TilesRise(1f);
            Assert.AreEqual(HudView.TilesRiseDistance, endRise, 1e-3f);
            Assert.AreEqual(0f, endScale, 1e-4f, "Sonda küçülerek kaybolur");
            float previous = -1f;
            for (float u = 0f; u <= 1f; u += 0.05f)
            {
                float rise = HudView.TilesRise(u).rise;
                Assert.GreaterOrEqual(rise, previous, "Hep yükselir");
                previous = rise;
            }
        }
    }
}
