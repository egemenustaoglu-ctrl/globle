using System;
using System.Collections.Generic;
using MarsRomantik.Core.Play;
using UnityEngine;

namespace MarsRomantik.Game.Play
{
    /// <summary>
    /// Oyuncunun toplam istatistikleri (QoL, Ege 2026-12-08): rekor tablosu yalnızca en iyi skorları gösteriyordu; uzun
    /// oynayan ilerlemesini görsün. Yalnızca gerçek oyunlar sayılır (başarımlar gibi); kural sürümünden bağımsızdır.
    /// </summary>
    public sealed class PlayerStats
    {
        private const string Prefix = "MarsRomantik.Stats.";
        private static PlayerStats _current;
        private readonly ISettingsStore _store;

        public PlayerStats(ISettingsStore store)
        {
            _store = store ?? throw new ArgumentNullException(nameof(store));
        }

        /// <summary>Oyunun kaydı (oyunda PlayerPrefs; editör testlerinde bellek).</summary>
        public static PlayerStats Current
        {
            get => _current ?? (_current = new PlayerStats(Application.isPlaying
                ? (ISettingsStore)new PlayerPrefsSettingsStore()
                : new MemorySettingsStore()));
            set => _current = value;
        }

        private int Get(string key) => _store.TryGet(Prefix + key, out int value) ? value : 0;

        private void Add(string key, int amount) => _store.Set(Prefix + key, Get(key) + Math.Max(0, amount));

        private void Max(string key, int value)
        {
            if (value > Get(key))
            {
                _store.Set(Prefix + key, value);
            }
        }

        public int GamesPlayed => Get("Games");
        public int PlanetsCovered => Get("Covered");
        public int TilesPlaced => Get("Tiles");
        public int QuestsDone => Get("Quests");
        public int PerfectFits => Get("Perfects");
        public int BiggestPatch => Get("BiggestPatch");
        public int LongestLine => Get("LongestLine");
        public int BestDailyStreak => Get("DailyStreak");

        /// <summary>Biten bir oyunu ekler.</summary>
        public void Record(GameStats game, int tilesPlaced, int biggestPatch)
        {
            Add("Games", 1);
            Add("Covered", game.Full ? 1 : 0);
            Add("Tiles", tilesPlaced);
            Add("Quests", game.Quests);
            Add("Perfects", game.Perfects);
            Max("BiggestPatch", biggestPatch);
            Max("LongestLine", game.LongestLine);
            Max("DailyStreak", game.DailyStreak);
        }

        /// <summary>İstatistik ekranının satırları (başlıksız).</summary>
        public List<string> Lines()
        {
            if (GamesPlayed == 0)
            {
                return new List<string> { "No games yet: play one and come back!" };
            }
            return new List<string>
            {
                "Games played " + GamesPlayed + "   Planets covered " + PlanetsCovered,
                "Tiles placed " + TilesPlaced,
                "Quests done " + QuestsDone + "   Perfect fits " + PerfectFits,
                "Biggest patch " + BiggestPatch + " sides",
                "Longest line " + LongestLine,
                "Best daily streak " + BestDailyStreak + (BestDailyStreak == 1 ? " day" : " days"),
            };
        }
    }
}
