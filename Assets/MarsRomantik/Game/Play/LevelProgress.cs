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

        /// <summary>
        /// Demo sürümü (Ege'nin kararı, 2026-11-20): yalnızca Globle 1 oynanır. Globle 1'i tamamlayan "End of demo"
        /// tebriğini görür; Globle 2 ve 3 açılmaz, seçilmeye çalışılınca "not available in demo version" yazar.
        /// </summary>
        public const bool IsDemo = true;

        /// <summary>Demoda oynanabilen seviye sayısı.</summary>
        public const int DemoLevels = 1;

        /// <summary>Oynanabilen en yüksek seviye (demoda <see cref="DemoLevels"/>).</summary>
        public static int PlayableLevels => IsDemo ? DemoLevels : Count;

        private const string UnlockedKey = "MarsRomantik.Progress.Unlocked";
        private const string SelectedKey = "MarsRomantik.Progress.Selected";
        private const string DemoCompletedKey = "MarsRomantik.Progress.DemoCompleted";

        private static LevelProgress _current;
        private readonly ISettingsStore _store;

        public LevelProgress(ISettingsStore store)
        {
            _store = store ?? throw new ArgumentNullException(nameof(store));
            Unlocked = _store.TryGet(UnlockedKey, out int unlocked) ? Mathf.Clamp(unlocked, 1, PlayableLevels) : 1;
            Selected = _store.TryGet(SelectedKey, out int selected) ? Mathf.Clamp(selected, 1, Unlocked) : 1;
            DemoCompleted = _store.TryGet(DemoCompletedKey, out int done) && done != 0;
        }

        /// <summary>Demonun son seviyesi bir kez tamamen kaplandı mı.</summary>
        public bool DemoCompleted { get; private set; }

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
            if (level >= PlayableLevels && level >= 1)
            {
                // Demonun son seviyesi (ya da tam sürümün son seviyesi): açılacak seviye yok; demoda "End of demo".
                if (IsDemo)
                {
                    DemoCompleted = true;
                    _store.Set(DemoCompletedKey, 1);
                }
                return 0;
            }
            if (level < 1 || level >= Count || level + 1 <= Unlocked)
            {
                return 0;
            }
            Unlocked = level + 1;
            _store.Set(UnlockedKey, Unlocked);
            Select(Unlocked);
            return Unlocked;
        }

        /// <summary>Seviyenin adı (Ege, 2026-11-20): "Globle 1".</summary>
        public static string Name(int level) => HudView.GameTitleWord + " " + level;

        /// <summary>Menüdeki seviye düğmesinin yazısı: "Globle 1: 96 cells".</summary>
        public static string Label(int level) => Name(level) + ": " + Planet.CellCountFor(PlanetSizeOf(level)) + " cells";

        /// <summary>
        /// Seviye düğmesinin açılır kutusu: demoda "Cover all of Globle 1 to finish the demo" (bitirdiyse "Demo complete!"),
        /// tam sürümde "Cover all of Globle 1 to unlock Globle 2"; hepsi açıksa boş.
        /// </summary>
        public string UnlockHint
        {
            get
            {
                if (IsDemo)
                {
                    return DemoCompleted ? "Demo complete! Thanks for playing" : "Cover all of " + Name(DemoLevels) + " to finish the demo";
                }
                return Unlocked < Count ? "Cover all of " + Name(Unlocked) + " to unlock " + Name(Unlocked + 1) : string.Empty;
            }
        }

        /// <summary>Demoda kilitli seviyeye geçilmeye çalışılınca gösterilen uyarı.</summary>
        public static string DemoLockedText => Name(DemoLevels + 1) + ": not available in demo version";
    }
}
