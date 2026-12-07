using System;
using System.Collections.Generic;
using MarsRomantik.Core.Play;
using UnityEngine;

namespace MarsRomantik.Game.Play
{
    /// <summary>Kazanılan başarımların kaydı (Ege, 2026-12-07); kural sürümünden bağımsızdır, hiç silinmez.</summary>
    public sealed class AchievementBook
    {
        private const string Prefix = "MarsRomantik.Achievement.";
        private static AchievementBook _current;
        private readonly ISettingsStore _store;

        public AchievementBook(ISettingsStore store)
        {
            _store = store ?? throw new ArgumentNullException(nameof(store));
        }

        /// <summary>Oyunun kaydı (oyunda PlayerPrefs; editör testlerinde bellek).</summary>
        public static AchievementBook Current
        {
            get => _current ?? (_current = new AchievementBook(Application.isPlaying
                ? (ISettingsStore)new PlayerPrefsSettingsStore()
                : new MemorySettingsStore()));
            set => _current = value;
        }

        /// <summary>Başarım kazanıldı mı.</summary>
        public bool Has(Achievement achievement) => _store.TryGet(Prefix + achievement, out int value) && value != 0;

        /// <summary>Kazanılan başarım sayısı.</summary>
        public int UnlockedCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < Achievements.Count; i++)
                {
                    count += Has((Achievement)i) ? 1 : 0;
                }
                return count;
            }
        }

        /// <summary>Oyunun kazandırdıklarını yazar; yeni kazanılanları döndürür.</summary>
        public List<Achievement> Unlock(GameStats stats)
        {
            var fresh = new List<Achievement>();
            foreach (Achievement achievement in Achievements.EarnedBy(stats))
            {
                if (!Has(achievement))
                {
                    _store.Set(Prefix + achievement, 1);
                    fresh.Add(achievement);
                }
            }
            return fresh;
        }
    }
}
