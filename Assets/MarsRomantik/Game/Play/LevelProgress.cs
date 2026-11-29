using System;
using MarsRomantik.Core.Grid;
using UnityEngine;

namespace MarsRomantik.Game.Play
{
    /// <summary>
    /// Seviyeler (Ege'nin kararı, 2026-11-19; 2026-11-25: başa 24 hücrelik küçük gezegen eklendi): dört gezegen boyu dört
    /// seviyedir (24, 96, 216, 384 hücre). Seviye 1 (24 hücre) baştan açıktır; bir
    /// seviyenin gezegeni tamamen kaplanınca sıradaki açılır. Seçili seviye ana menüde Play'in altından değiştirilir ve
    /// saklanır. İlerleme kural sürümünden bağımsızdır (denge değişince açılan seviyeler kapanmaz).
    /// </summary>
    public sealed class LevelProgress
    {
        /// <summary>Seviye sayısı.</summary>
        public const int Count = 4;

        /// <summary>Seviyelerin gezegen boyları (küp yüzünün bölünmesi): 1 → 24, 2 → 96, 3 → 216, 4 → 384 hücre.</summary>
        public static readonly int[] PlanetSizes = { 1, 2, 3, 4 };

        /// <summary>
        /// İlk (küçük) gezegenin destesi: 23 boş hücrenin 20'si. Denge laboratuvarı (2026-11-25, 300 oyun, Line yok):
        /// Planlayıcı %85, Uyumcu %78, Rastgele %11 kaplar.
        /// Şanslı beşgenle (2026-11-29; ilk şanslı karo 4.–9. karoda) 20 karoda %95 / %98 kaplanıyordu. 18 karoda %77 / %88
        /// ama oyunların %5'i çok düşük skorla bitiyordu (karolar erken tükeniyor; ilk gezegende can sıkıcı); 19 karoda Uyumcu
        /// %86, Planlayıcı %95, çöküş %1,4.
        /// </summary>
        public const int FirstPlanetDeck = 19;

        /// <summary>
        /// Üçüncü gezegenin (216 hücre) destesi. Şanslı beşgenle (2026-11-29) varsayılan deste (108) Globle 3'ü Globle 2'den
        /// kolay yapıyordu (Uyumcu %46 / Planlayıcı %54 kaplar; Globle 2 %37 / %52). 100 karoda Globle 2'den biraz zor
        /// (lab: 98 → %25 / %31, 104 → %37 / %46). Şanslı beşgen alanlara katılınca (2026-11-29) 94: Uyumcu %30, Planlayıcı %53
        /// (Globle 2, 45 karo: %38 / %62).
        /// </summary>
        public const int ThirdPlanetDeck = 94;

        /// <summary>Seviyede Line (hat) kenarlı karo var mı (Ege, 2026-11-25: ilk küçük gezegende yok).</summary>
        public static bool HasLines(int level) => level > 1;

        /// <summary>
        /// Seviyenin oyun ayarları: gezegen boyu, destesi (küçük gezegende <see cref="FirstPlanetDeck"/>, ayarların kendi
        /// boyunda ayarlardaki deste, öbürlerinde boyun varsayılanı) ve Line kuralı.
        /// </summary>
        public static Core.Play.GameConfig ConfigFor(Core.Play.GameConfig config, int level)
        {
            int size = PlanetSizeOf(level);
            int deck = size == config.PlanetSize ? config.StartingDeckSize
                : level == 1 ? FirstPlanetDeck
                : level == 3 ? ThirdPlanetDeck
                : 0;
            Core.Play.GameConfig result = config.WithPlanet(size, deck);
            return HasLines(level) ? result : result.WithoutLines();
        }

        /// <summary>
        /// Demo sürümü (Ege'nin kararı, 2026-11-20; 2026-11-25): Globle 1 (küçük) ve Globle 2 (96 hücre) oynanır. Globle 2'yi
        /// tamamlayan "End of demo" tebriğini görür; Globle 3 ve 4 açılmaz.
        /// </summary>
        public const bool IsDemo = true;

        /// <summary>Demoda oynanabilen seviye sayısı.</summary>
        public const int DemoLevels = 2;

        /// <summary>Oynanabilen en yüksek seviye (demoda <see cref="DemoLevels"/>).</summary>
        public static int PlayableLevels => IsDemo ? DemoLevels : Count;

        private const string UnlockedKey = "MarsRomantik.Progress.Unlocked";
        private const string SelectedKey = "MarsRomantik.Progress.Selected";
        private const string DemoCompletedKey = "MarsRomantik.Progress.DemoCompleted";
        private const string VersionKey = "MarsRomantik.Progress.Version";

        /// <summary>İlerleme kaydının sürümü: 2 küçük gezegenli seviye sırası (eski kayıtta seviye 1 = 96 hücreydi).</summary>
        public const int ProgressVersion = 2;

        private static LevelProgress _current;
        private readonly ISettingsStore _store;

        public LevelProgress(ISettingsStore store)
        {
            _store = store ?? throw new ArgumentNullException(nameof(store));
            bool hasUnlocked = _store.TryGet(UnlockedKey, out int unlocked);
            bool hasSelected = _store.TryGet(SelectedKey, out int selected);
            if (!_store.TryGet(VersionKey, out int version) || version < ProgressVersion)
            {
                // Eski kayıt (küçük gezegenden önce): eski seviye n bugünkü n + 1. Oyuncu açtığı gezegenleri kaybetmez,
                // küçük gezegen de baştan açık. Hiç kaydı olmayan yeni oyuncu seviye 1'de başlar.
                if (hasUnlocked)
                {
                    unlocked++;
                }
                if (hasSelected)
                {
                    selected++;
                }
                _store.Set(VersionKey, ProgressVersion);
                if (hasUnlocked)
                {
                    _store.Set(UnlockedKey, unlocked);
                }
                if (hasSelected)
                {
                    _store.Set(SelectedKey, selected);
                }
            }
            Unlocked = hasUnlocked ? Mathf.Clamp(unlocked, 1, PlayableLevels) : 1;
            Selected = hasSelected ? Mathf.Clamp(selected, 1, Unlocked) : 1;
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

        /// <summary>Açık en yüksek seviye (1..4).</summary>
        public int Unlocked { get; private set; }

        /// <summary>Seçili seviye (1..Unlocked); yeni oyun bu seviyede başlar.</summary>
        public int Selected { get; private set; }

        /// <summary>Seviyenin gezegen boyu: 1 → 1 (24 hücre), 2 → 2 (96), 3 → 3 (216), 4 → 4 (384).</summary>
        public static int PlanetSizeOf(int level)
        {
            if (level < 1 || level > Count)
            {
                throw new ArgumentOutOfRangeException(nameof(level), level, "Seviye 1 ile 4 arasında olmalı.");
            }
            return PlanetSizes[level - 1];
        }

        /// <summary>Gezegen boyunun seviyesi; seviye değilse 0.</summary>
        public static int LevelOf(int planetSize)
        {
            for (int i = 0; i < Count; i++)
            {
                if (PlanetSizes[i] == planetSize)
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
                if (IsDemo && Unlocked >= DemoLevels)
                {
                    return DemoCompleted ? "Demo complete! Thanks for playing" : "Cover all of " + Name(DemoLevels) + " to finish the demo";
                }
                return Unlocked < Count ? "Cover all of " + Name(Unlocked) + " to unlock " + Name(Unlocked + 1) : string.Empty;
            }
        }

        /// <summary>
        /// Seviye düğmesine basılınca seçim değişemiyorsa gösterilen uyarı: sıradaki seviye henüz kapalıysa nasıl açılacağı,
        /// demoda her şey açıksa "not available in demo version"; seçim değişebiliyorsa boş.
        /// </summary>
        public string LockedNotice => Unlocked > 1 ? string.Empty : Unlocked < PlayableLevels ? UnlockHint : DemoLockedText;

        /// <summary>Demoda kilitli seviyeye geçilmeye çalışılınca gösterilen uyarı.</summary>
        public static string DemoLockedText => Name(DemoLevels + 1) + ": not available in demo version";
    }
}
