using System;
using MarsRomantik.Core.Grid;
using UnityEngine;

namespace MarsRomantik.Game.Play
{
    /// <summary>
    /// Seviyeler (Ege'nin kararı, 2026-11-19): üç gezegen boyu üç seviyedir. Seviye 1 (96 hücre) baştan açıktır; bir
    /// seviyenin gezegeni tamamen kaplanınca sıradaki açılır. Seçili seviye ana menüde Play'in altından değiştirilir ve
    /// saklanır. İlerleme kural sürümünden bağımsızdır (denge değişince açılan seviyeler kapanmaz).
    /// </summary>
    public sealed class LevelProgress
    {
        /// <summary>Seviye sayısı.</summary>
        public const int Count = 3;

        private const string UnlockedKey = "MarsRomantik.Progress.Unlocked";
        private const string SelectedKey = "MarsRomantik.Progress.Selected";

        private static LevelProgress _current;
        private readonly ISettingsStore _store;

        public LevelProgress(ISettingsStore store)
        {
            _store = store ?? throw new ArgumentNullException(nameof(store));
            Unlocked = _store.TryGet(UnlockedKey, out int unlocked) ? Mathf.Clamp(unlocked, 1, Count) : 1;
            Selected = _store.TryGet(SelectedKey, out int selected) ? Mathf.Clamp(selected, 1, Unlocked) : 1;
        }

        /// <summary>Oyunun ilerlemesi (oyunda PlayerPrefs; editör testlerinde bellek).</summary>
        public static LevelProgress Current
        {
            get => _current ?? (_current = new LevelProgress(Application.isPlaying
                ? (ISettingsStore)new PlayerPrefsSettingsStore()
                : new MemorySettingsStore()));
            set => _current = value; // testler bellek deposuyla değiştirir
        }

        /// <summary>Açık en yüksek seviye (1..3).</summary>
        public int Unlocked { get; private set; }

        /// <summary>Seçili seviye (1..Unlocked); yeni oyun bu seviyede başlar.</summary>
        public int Selected { get; private set; }

        /// <summary>Seviyenin gezegen boyu: 1 → 2 (96 hücre), 2 → 3 (216), 3 → 4 (384).</summary>
        public static int PlanetSizeOf(int level)
        {
            if (level < 1 || level > Count)
            {
                throw new ArgumentOutOfRangeException(nameof(level), level, "Seviye 1 ile 3 arasında olmalı.");
            }
            return Planet.Sizes[level - 1];
        }

        /// <summary>Gezegen boyunun seviyesi; seviye değilse 0.</summary>
        public static int LevelOf(int planetSize)
        {
            for (int i = 0; i < Count; i++)
            {
                if (Planet.Sizes[i] == planetSize)
                {
                    return i + 1;
                }
            }
            return 0;
        }

        /// <summary>Seçili seviyenin gezegen boyu.</summary>
        public int SelectedPlanetSize => PlanetSizeOf(Selected);

        /// <summary>Seviye açık mı.</summary>
        public bool IsUnlocked(int level) => level >= 1 && level <= Unlocked;

        /// <summary>Seçimi sıradaki açık seviyeye geçirir (son açıktan sonra başa döner).</summary>
        public void CycleSelected()
        {
            Selected = Selected >= Unlocked ? 1 : Selected + 1;
            _store.Set(SelectedKey, Selected);
        }

        /// <summary>Seviyeyi seçer (açık değilse bir şey yapmaz); seçildiyse true.</summary>
        public bool Select(int level)
        {
            if (!IsUnlocked(level))
            {
                return false;
            }
            Selected = level;
            _store.Set(SelectedKey, Selected);
            return true;
        }

        /// <summary>
        /// Seviyenin gezegeni tamamen kaplandı: sıradaki seviye açılır ve seçilir. Yeni bir seviye açıldıysa onu, açılmadıysa
        /// 0 döndürür.
        /// </summary>
        public int Complete(int level)
        {
            if (level < 1 || level >= Count || level + 1 <= Unlocked)
            {
                return 0;
            }
            Unlocked = level + 1;
            _store.Set(UnlockedKey, Unlocked);
            Select(Unlocked);
            return Unlocked;
        }

        /// <summary>Menüdeki seviye düğmesinin yazısı: "Level 1: 96 cells".</summary>
        public static string Label(int level) => "Level " + level + ": " + Planet.CellCountFor(PlanetSizeOf(level)) + " cells";

        /// <summary>Kilit ipucu: sıradaki kilitli seviye için "Cover the whole planet to unlock Level 2"; hepsi açıksa boş.</summary>
        public string UnlockHint => Unlocked < Count ? "Cover all of level " + Unlocked + " to unlock level " + (Unlocked + 1) : string.Empty;
    }
}
