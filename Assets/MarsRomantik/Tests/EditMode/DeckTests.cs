using System;
using System.Collections.Generic;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;
using MarsRomantik.Game.Play;
using NUnit.Framework;
using UnityEngine;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>M1-1 tohumlu deste testleri: yapılandırma, karo üretimi (GDD bölüm 9), deste, oturum.</summary>
    public class DeckTests
    {
        private const int Sample = 20000;

        private static List<Tile> Generate(int seed, int count, GameConfig config = null)
        {
            var random = new SeededRandom(seed);
            var tiles = new List<Tile>(count);
            for (int i = 0; i < count; i++)
            {
                tiles.Add(TileGenerator.Generate(random, config ?? GameConfig.Default));
            }
            return tiles;
        }

        private static HashSet<EdgeType> TypesOf(Tile tile)
        {
            var types = new HashSet<EdgeType>(tile.ToArray());
            types.Remove(EdgeType.Neutral);
            return types;
        }

        // ---------- Yapılandırma ----------

        [Test]
        public void Config_Default_MatchesTheGdd()
        {
            GameConfig config = GameConfig.Default;
            Assert.AreEqual(50, config.StartingDeckSize); // 96 hücrelik gezegenin %53'ü (2026-12-09); önce %48 (2026-12-03); önce %57 (2026-12-01); önce %50 (2026-11-26; önce %45 = 43)
            Assert.AreEqual(Core.Grid.Planet.DefaultSize, config.PlanetSize);
            Assert.AreEqual(50, config.DeckBalancePercent); // Paket G
            CollectionAssert.AreEqual(new[] { 10, 50, 27, 10, 3 },
                new[] { config.TypeCountWeight(0), config.TypeCountWeight(1), config.TypeCountWeight(2), config.TypeCountWeight(3), config.TypeCountWeight(4) });
            foreach (EdgeType need in new[] { EdgeType.Circle, EdgeType.Triangle, EdgeType.Square, EdgeType.Cross })
            {
                Assert.AreEqual(23, config.TypeWeight(need)); // enerji kalktı: Şimşek'in payı ihtiyaçlara (2026-11-20)
            }
            Assert.AreEqual(0, config.TypeWeight(EdgeType.Bolt), "Enerji kalktı: Şimşek üretilmez");
            Assert.AreEqual(6, config.TypeWeight(EdgeType.Track));
            Assert.AreEqual(0, config.TypeWeight(EdgeType.Neutral));
            Assert.AreEqual(10, config.ArcSplitPercent);
            Assert.AreEqual(1, config.TrackEdgesMin);
            Assert.AreEqual(3, config.TrackEdgesMax);
        }

        [Test]
        public void Config_RejectsInvalidValues()
        {
            int[] counts = { 10, 50, 27, 10, 3 };
            int[] types = { 0, 21, 21, 21, 21, 10, 6 };
            Assert.Throws<ArgumentOutOfRangeException>(() => new GameConfig(0, counts, types, 10, 1, 3));
            Assert.Throws<ArgumentException>(() => new GameConfig(40, new[] { 1, 2, 3 }, types, 10, 1, 3));
            Assert.Throws<ArgumentException>(() => new GameConfig(40, new[] { 0, 0, 0, 0, 0 }, types, 10, 1, 3));
            Assert.Throws<ArgumentException>(() => new GameConfig(40, new[] { 10, -1, 27, 10, 3 }, types, 10, 1, 3));
            Assert.Throws<ArgumentException>(() => new GameConfig(40, new[] { 10, GameConfig.MaxWeight + 1, 27, 10, 3 }, types, 10, 1, 3), "Taşmayı önleyen üst sınır.");
            Assert.Throws<ArgumentException>(() => new GameConfig(40, counts, new[] { 5, 21, 21, 21, 21, 10, 6 }, 10, 1, 3), "Nötr seçilemez.");
            Assert.Throws<ArgumentNullException>(() => new GameConfig(40, counts, null, 10, 1, 3));
            Assert.Throws<ArgumentOutOfRangeException>(() => new GameConfig(40, counts, types, 101, 1, 3));
            Assert.Throws<ArgumentOutOfRangeException>(() => new GameConfig(40, counts, types, 10, 0, 3));
            Assert.Throws<ArgumentOutOfRangeException>(() => new GameConfig(40, counts, types, 10, 1, 5), "Beş hat kenarı olamaz.");
            Assert.Throws<ArgumentOutOfRangeException>(() => new GameConfig(40, counts, types, 10, 3, 2));
        }

        [Test]
        public void Config_CopiesItsArrays()
        {
            int[] counts = { 10, 50, 27, 10, 3 };
            var config = new GameConfig(40, counts, new[] { 0, 21, 21, 21, 21, 10, 6 }, 10, 1, 3);
            counts[1] = 0;
            Assert.AreEqual(50, config.TypeCountWeight(1), "Dışarıdaki dizi değişince yapılandırma değişmemeli.");
        }

        [Test]
        public void ConfigAsset_DefaultsMatchTheCoreDefaults()
        {
            var asset = ScriptableObject.CreateInstance<GameConfigAsset>();
            try
            {
                GameConfig fromAsset = asset.ToConfig();
                GameConfig core = GameConfig.Default;
                Assert.AreEqual(core.StartingDeckSize, fromAsset.StartingDeckSize);
                Assert.AreEqual(core.FreeSends, fromAsset.FreeSends, "Alta gönderme hakkı varlıktan geçmeli.");
                Assert.AreEqual(core.EnergyPercent, fromAsset.EnergyPercent, "Enerji çarpanı varlıktan geçmeli.");
                Assert.AreEqual(core.QuestChancePercent, fromAsset.QuestChancePercent, "Görev ayarları varlıktan geçmeli.");
                Assert.AreEqual(core.QuestDecayPercent, fromAsset.QuestDecayPercent);
                Assert.AreEqual(core.GrowBase, fromAsset.GrowBase);
                Assert.AreEqual(core.GrowBaseStep, fromAsset.GrowBaseStep);
                Assert.AreEqual(core.QuestReward, fromAsset.QuestReward);
                Assert.AreEqual(core.TrackQuestBase, fromAsset.TrackQuestBase);
                Assert.AreEqual(core.TrackQuestBaseStep, fromAsset.TrackQuestBaseStep);
                Assert.AreEqual(core.EnergyQuestPercent, fromAsset.EnergyQuestPercent);
                Assert.AreEqual(core.FlagPercent, fromAsset.FlagPercent);
                for (int bucket = 0; bucket < GameConfig.TypeCountBuckets; bucket++)
                {
                    Assert.AreEqual(core.TypeCountWeight(bucket), fromAsset.TypeCountWeight(bucket));
                }
                for (int i = 0; i < EdgeTypes.Count; i++)
                {
                    Assert.AreEqual(core.TypeWeight((EdgeType)i), fromAsset.TypeWeight((EdgeType)i), ((EdgeType)i).ToString());
                }
                Assert.AreEqual(core.ArcSplitPercent, fromAsset.ArcSplitPercent);
                Assert.AreEqual(core.TrackEdgesMin, fromAsset.TrackEdgesMin);
                Assert.AreEqual(core.TrackEdgesMax, fromAsset.TrackEdgesMax);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(asset);
            }
        }

        // ---------- Karo üretimi ----------

        [Test]
        public void Generator_SameSeed_SameTiles_DifferentSeed_DifferentTiles()
        {
            CollectionAssert.AreEqual(Generate(7, 200), Generate(7, 200));
            CollectionAssert.AreNotEqual(Generate(7, 200), Generate(8, 200));
        }

        [Test]
        public void Generator_NeverMakesAnAllTrackTile_AndRespectsTrackRange()
        {
            foreach (Tile tile in Generate(11, Sample))
            {
                int track = tile.CountOf(EdgeType.Track);
                Assert.Less(track, CellEdges.Count, "Bütün kenarları hat olan karo üretildi: " + tile);
                Assert.LessOrEqual(track, GameConfig.Default.TrackEdgesMax, tile.ToString());
            }
        }

        [Test]
        public void Generator_ProducesEveryKindOfTile()
        {
            bool allNeutral = false, singleType = false, mixed = false, sixSameElement = false, sixDifferent = false;
            bool splitArc = false, separatedTrack = false;
            foreach (Tile tile in Generate(12, Sample))
            {
                HashSet<EdgeType> types = TypesOf(tile);
                allNeutral |= types.Count == 0;
                singleType |= types.Count == 1;
                mixed |= types.Count >= 2;
                sixDifferent |= types.Count == CellEdges.Count;
                for (int t = (int)EdgeType.Circle; t <= (int)EdgeType.Bolt; t++)
                {
                    sixSameElement |= tile.CountOf((EdgeType)t) == CellEdges.Count;
                    splitArc |= tile.CountOf((EdgeType)t) >= 2 && RunCount(tile, (EdgeType)t) >= 2;
                }
                separatedTrack |= tile.CountOf(EdgeType.Track) >= 2 && RunCount(tile, EdgeType.Track) >= 2;
            }

            Assert.IsTrue(allNeutral, "Tamamı Nötr karo yok.");
            Assert.IsTrue(singleType, "Tek tipli karo yok.");
            Assert.IsTrue(mixed, "Karışık karo yok.");
            Assert.IsTrue(sixSameElement, "Beşi aynı element karo yok.");
            Assert.IsTrue(sixDifferent, "Beşi farklı karo yok.");
            Assert.IsTrue(splitArc, "İkiye bölünmüş yay (aralıklı aynı tip) yok.");
            Assert.IsTrue(separatedTrack, "Bitişik olmayan hat kenarları (çatallı/kavisli hat) yok.");
        }

        [Test]
        public void Generator_TypeCountDistribution_FollowsTheWeights()
        {
            // 0 tip %10, 1 tip %50, 2 tip %27, 3 tip %10, 4+ %3 (±2 puan).
            var counts = new int[7];
            foreach (Tile tile in Generate(13, Sample))
            {
                counts[TypesOf(tile).Count]++;
            }
            AssertShare(counts[0], 0.10, "0 tip");
            AssertShare(counts[1], 0.50, "1 tip");
            AssertShare(counts[2], 0.27, "2 tip");
            AssertShare(counts[3], 0.10, "3 tip");
            AssertShare(counts[4] + counts[5] + counts[6], 0.03, "4 ve üzeri");
        }

        [Test]
        public void Generator_TypeWeights_ShowInSingleTypeTiles()
        {
            // Tek tipli karolarda tip payı ağırlıklarla orantılı: dört ihtiyaç 23/98, Hat 6/98 (Şimşek 0, enerji kalktı).
            var counts = new Dictionary<EdgeType, int>();
            int single = 0;
            foreach (Tile tile in Generate(14, Sample))
            {
                HashSet<EdgeType> types = TypesOf(tile);
                if (types.Count != 1)
                {
                    continue;
                }
                single++;
                foreach (EdgeType type in types)
                {
                    counts[type] = counts.TryGetValue(type, out int n) ? n + 1 : 1;
                }
            }
            foreach (EdgeType need in new[] { EdgeType.Circle, EdgeType.Triangle, EdgeType.Square, EdgeType.Cross })
            {
                Assert.AreEqual(23.0 / 98.0, (double)counts[need] / single, 0.025, need.ToString());
            }
            Assert.IsFalse(counts.ContainsKey(EdgeType.Bolt), "Enerji kalktı: Şimşek yok");
            Assert.AreEqual(0.06, (double)counts[EdgeType.Track] / single, 0.02, "Hat");
        }

        [Test]
        public void Generator_ManyTypes_NoElementIsLost()
        {
            // Yalnızca "4 ve üzeri" ve hat yok: her karoda en az 4 farklı element; 4 ve 5 eşit sıklıkta (beş kenar).
            GameConfig config = ConfigWith(new[] { 0, 0, 0, 0, 1 }, new[] { 0, 1, 1, 1, 1, 1, 0 });
            var byCount = new int[7];
            foreach (Tile tile in Generate(15, 6000, config))
            {
                int types = TypesOf(tile).Count;
                Assert.GreaterOrEqual(types, 4, "Bir element kayboldu: " + tile);
                byCount[types]++;
            }
            Assert.AreEqual(0, byCount[6], "Beş kenarda en çok 5 tip olabilir.");
            Assert.AreEqual(0.5, byCount[5] / 6000.0, 0.03, "4 ve 5 eşit seçilir.");
        }

        [Test]
        public void Generator_TrackOnly_UsesTheConfiguredRange_AndNeverAllTrack()
        {
            GameConfig four = ConfigWith(new[] { 0, 1, 0, 0, 0 }, new[] { 0, 0, 0, 0, 0, 0, 1 }, trackMin: 4, trackMax: 4);
            foreach (Tile tile in Generate(17, 2000, four))
            {
                Assert.AreEqual(4, tile.CountOf(EdgeType.Track), tile.ToString());
                Assert.AreEqual(1, tile.CountOf(EdgeType.Neutral), "Bütün kenarları hat olan karo olmamalı.");
            }

            GameConfig two = ConfigWith(new[] { 0, 1, 0, 0, 0 }, new[] { 0, 0, 0, 0, 0, 0, 1 }, trackMin: 2, trackMax: 2);
            foreach (Tile tile in Generate(18, 2000, two))
            {
                Assert.AreEqual(2, tile.CountOf(EdgeType.Track), "En az ve en çok hat sayısı uygulanmadı: " + tile);
            }
        }

        [Test]
        public void Generator_TrackIsClipped_SoEveryElementKeepsAnEdge()
        {
            // Dört element ve hat birlikte seçilirse hat 4 istese de 1'e kırpılır.
            GameConfig config = ConfigWith(new[] { 0, 0, 0, 0, 1 }, new[] { 0, 1, 1, 1, 1, 1, 1 }, trackMin: 4, trackMax: 4);
            bool sawClipped = false;
            foreach (Tile tile in Generate(19, 4000, config))
            {
                HashSet<EdgeType> types = TypesOf(tile);
                types.Remove(EdgeType.Track);
                int track = tile.CountOf(EdgeType.Track);
                Assert.LessOrEqual(track, CellEdges.Count - types.Count, tile.ToString());
                sawClipped |= types.Count == 4 && track == 1;
            }
            Assert.IsTrue(sawClipped, "Dört element + hat karosu hiç gelmedi.");
        }

        [Test]
        public void Generator_SplitAlways_SplitsEveryArcThatHasRoom()
        {
            // Tek element, bölme %100: 2–3 kenarlık yay her zaman iki ayrı parça olur (iki yanda boşluk gerekir);
            // 4 ve 5 kenarlık yaya beş kenarlı karoda yer olmadığı için birleşir.
            GameConfig config = ConfigWith(new[] { 0, 1, 0, 0, 0 }, new[] { 0, 1, 0, 0, 0, 0, 0 }, split: 100);
            bool sawSplit = false;
            foreach (Tile tile in Generate(20, 3000, config))
            {
                int count = tile.CountOf(EdgeType.Circle);
                int expectedRuns = count >= 2 && count <= 3 ? 2 : 1;
                Assert.AreEqual(expectedRuns, RunCount(tile, EdgeType.Circle), tile.ToString());
                sawSplit |= expectedRuns == 2;
            }
            Assert.IsTrue(sawSplit);
        }

        [Test]
        public void Generator_DefaultConfig_RealizedSplitRate_IsBelowTheConfiguredRate()
        {
            // Bölünme yalnızca yer varsa kalır; gerçekleşen oran %10'dan düşüktür (GDD'de not edildi).
            int arcs = 0;
            int split = 0;
            foreach (Tile tile in Generate(21, Sample))
            {
                for (int t = (int)EdgeType.Circle; t <= (int)EdgeType.Bolt; t++)
                {
                    if (tile.CountOf((EdgeType)t) >= 2)
                    {
                        arcs++;
                        split += RunCount(tile, (EdgeType)t) >= 2 ? 1 : 0;
                    }
                }
            }
            double rate = (double)split / arcs;
            Assert.That(rate, Is.InRange(0.02, 0.10), "Gerçekleşen bölünme oranı: " + rate.ToString("0.000"));
        }

        [Test]
        public void Deck_GoldenValues_DoNotChangeByAccident()
        {
            // Üreteç ya da üretim sırası değişirse kayıtlar ve tekrar oynatma bozulur; bu test kasıtsız değişikliği yakalar.
            // Kasıtlı bir değişiklikte değerler güncellenir ve karar kaydına yazılır.
            var deck = new TileDeck(PlacementController.DefaultSeed, GameConfig.Default);
            var keys = new int[5];
            for (int i = 0; i < keys.Length; i++)
            {
                Assert.IsTrue(deck.TryDraw(out Tile tile));
                keys[i] = tile.PackedKey;
            }
            CollectionAssert.AreEqual(new[] { 195, 72, 0, 1760, 12571 }, keys, "Altın değerler: " + string.Join(", ", keys));
        }
        [Test]
        public void Generator_NullArguments_Throw()
        {
            Assert.Throws<ArgumentNullException>(() => TileGenerator.Generate(null, GameConfig.Default));
            Assert.Throws<ArgumentNullException>(() => TileGenerator.Generate(new SeededRandom(1), null));
        }

        // ---------- Deste ----------

        [Test]
        public void Deck_StartsWithConfiguredCount_AndEachDrawTakesOne()
        {
            var deck = new TileDeck(5, GameConfig.Default);
            Assert.AreEqual(GameConfig.Default.StartingDeckSize, deck.Remaining);
            for (int i = GameConfig.Default.StartingDeckSize - 1; i >= 0; i--)
            {
                Assert.IsTrue(deck.TryDraw(out _));
                Assert.AreEqual(i, deck.Remaining);
            }
            Assert.IsFalse(deck.TryDraw(out Tile none));
            Assert.AreEqual(default(Tile), none);
            Assert.AreEqual(0, deck.Remaining);
        }

        [Test]
        public void Deck_SameSeed_SameOrder_AndPeekMatchesDraw()
        {
            var a = new TileDeck(99, GameConfig.Default);
            var b = new TileDeck(99, GameConfig.Default);
            Tile peeked = a.Peek(1);
            Assert.IsTrue(a.TryDraw(out Tile firstA));
            Assert.IsTrue(b.TryDraw(out Tile firstB));
            Assert.AreEqual(firstA, firstB);
            Assert.IsTrue(a.TryDraw(out Tile secondA));
            Assert.AreEqual(peeked, secondA);
            Assert.Throws<ArgumentOutOfRangeException>(() => a.Peek(a.Remaining));
            Assert.Throws<ArgumentNullException>(() => new TileDeck(1, null));
        }

        [Test]
        public void Deck_UsesTheConfiguredSize()
        {
            Assert.AreEqual(3, new TileDeck(1, ConfigWith(deckSize: 3)).Remaining);
        }

        // ---------- Oturum ----------

        [Test]
        public void Session_WithDeck_EachPlacementTakesOneTile_UntilTheHandIsEmpty()
        {
            var session = new PlacementSession(new TileDeck(4, ConfigWith(deckSize: 3)));
            Assert.IsTrue(session.HasHand);
            Assert.AreEqual(2, session.DeckRemaining, "İlk karo ele geldi.");
            Assert.AreEqual(3, session.TilesLeft, "Kalan karo eldeki karoyu da sayar.");

            for (int expected = 1; expected >= 0; expected--)
            {
                Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(session.Map.GetFrontierSorted()[0]));
                Assert.AreEqual(expected, session.DeckRemaining);
                Assert.IsTrue(session.HasHand);
            }

            Assert.AreEqual(PlacementResult.Ok, session.TryPlaceHand(session.Map.GetFrontierSorted()[0]));
            Assert.IsFalse(session.HasHand, "Son karo konunca el boşalmalı.");
            Assert.AreEqual(0, session.TilesLeft);
            Assert.AreEqual(3, session.PlacedCount);
            Assert.AreEqual(PlacementResult.NoHand, session.TryPlaceHand(session.Map.GetFrontierSorted()[0]));
            Assert.Throws<InvalidOperationException>(() => { Tile _ = session.Hand; });
            Assert.DoesNotThrow(() => session.RotateHandClockwise());
            Assert.AreEqual(4, session.Map.Count);
        }

        [Test]
        public void Session_SameSeed_SameTilesInHand()
        {
            var a = new PlacementSession(new TileDeck(2026, GameConfig.Default));
            var b = new PlacementSession(new TileDeck(2026, GameConfig.Default));
            for (int i = 0; i < 10; i++)
            {
                Assert.AreEqual(a.Hand, b.Hand);
                CellCoord cell = a.Map.GetFrontierSorted()[i % 3];
                a.TryPlaceHand(cell);
                b.TryPlaceHand(cell);
            }
        }

        // ---------- Üreteç durumu ----------

        [Test]
        public void SeededRandom_StateCanBeSavedAndRestored()
        {
            var random = new SeededRandom(321);
            random.NextUInt();
            uint saved = random.State;
            uint next = random.NextUInt();

            SeededRandom restored = SeededRandom.FromState(saved);
            Assert.AreEqual(next, restored.NextUInt());
            Assert.Throws<ArgumentOutOfRangeException>(() => SeededRandom.FromState(0u));
        }

        [Test]
        public void SeededRandom_NextInt_IsRoughlyUniform()
        {
            var random = new SeededRandom(77);
            var counts = new int[6];
            for (int i = 0; i < 60000; i++)
            {
                counts[random.NextInt(6)]++;
            }
            foreach (int count in counts)
            {
                Assert.AreEqual(10000, count, 400);
            }
        }

        // ---------- Yardımcılar ----------

        private static GameConfig ConfigWith(int[] typeCounts = null, int[] typeWeights = null, int split = 10,
            int trackMin = 1, int trackMax = 3, int deckSize = 40)
        {
            return new GameConfig(deckSize, typeCounts ?? new[] { 10, 50, 27, 10, 3 },
                typeWeights ?? new[] { 0, 21, 21, 21, 21, 10, 6 }, split, trackMin, trackMax);
        }

        private static void AssertShare(int count, double expected, string label)
        {
            Assert.AreEqual(expected, (double)count / Sample, 0.02, label);
        }

        /// <summary>Tipin karoda kaç ayrı bitişik koşu oluşturduğu (5 ile 0 bitişik).</summary>
        private static int RunCount(Tile tile, EdgeType type)
        {
            int runs = 0;
            for (int i = 0; i < CellEdges.Count; i++)
            {
                bool here = tile.GetEdge(i) == type;
                bool before = tile.GetEdge((i + CellEdges.Count - 1) % CellEdges.Count) == type;
                if (here && !before)
                {
                    runs++;
                }
            }
            return runs == 0 && tile.CountOf(type) == CellEdges.Count ? 1 : runs;
        }
    }
}
