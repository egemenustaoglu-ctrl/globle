using System;
using UnityEngine;

namespace MarsRomantik.Game.Play
{
    /// <summary>Ayarların saklandığı yer (oyunda PlayerPrefs, testlerde bellek).</summary>
    public interface ISettingsStore
    {
        bool TryGet(string key, out int value);
        void Set(string key, int value);
    }

    /// <summary>Bellekte saklama (testler).</summary>
    public sealed class MemorySettingsStore : ISettingsStore
    {
        private readonly System.Collections.Generic.Dictionary<string, int> _values = new System.Collections.Generic.Dictionary<string, int>();
        public bool TryGet(string key, out int value) => _values.TryGetValue(key, out value);
        public void Set(string key, int value) => _values[key] = value;
    }

    /// <summary>PlayerPrefs'te saklama (oyun).</summary>
    public sealed class PlayerPrefsSettingsStore : ISettingsStore
    {
        public bool TryGet(string key, out int value)
        {
            value = PlayerPrefs.GetInt(key, 0);
            return PlayerPrefs.HasKey(key);
        }

        public void Set(string key, int value)
        {
            PlayerPrefs.SetInt(key, value);
            PlayerPrefs.Save();
        }
    }

    /// <summary>Ayar.</summary>
    public enum GameSetting
    {
        /// <summary>Tam ekran.</summary>
        Fullscreen = 0,

        /// <summary>Tekerlek karoyu döndürür (Shift ile yakınlaştırır); kapalıyken tersi.</summary>
        WheelRotates = 1,

        /// <summary>Geçişler (el dönüşü, karo inişi, kamera, bildirim kayması). Kapalıyken her şey anında.</summary>
        Animations = 2,

        /// <summary>İlk hamlelerin öğretici ipuçları.</summary>
        Hints = 3,

        /// <summary>Elin altında "Uyum m/n" satırı (kusursuz önizlemesi her zaman gösterilir).</summary>
        FitLine = 4,
    }

    /// <summary>
    /// Oyuncu ayarları (ana menü ve duraklatma menüsündeki Ayarlar ekranı). Her ayar açık/kapalıdır; değişiklik hemen
    /// saklanır ve <see cref="Changed"/> ile bildirilir. Oyun <see cref="Current"/>'i kullanır (PlayerPrefs); testler
    /// kendi örneğini kurar.
    /// </summary>
    public sealed class GameSettings
    {
        public const int Count = 5;
        private const string Prefix = "MarsRomantik.Settings.";

        private static GameSettings _current;
        private readonly ISettingsStore _store;
        private readonly bool[] _values = new bool[Count];

        public GameSettings(ISettingsStore store)
        {
            _store = store ?? throw new ArgumentNullException(nameof(store));
            for (int i = 0; i < Count; i++)
            {
                var setting = (GameSetting)i;
                _values[i] = _store.TryGet(Prefix + setting, out int value) ? value != 0 : Default(setting);
            }
        }

        /// <summary>Oyunun ayarları (ilk kullanımda PlayerPrefs'ten okunur).</summary>
        public static GameSettings Current
        {
            // Oyun çalışmıyorken (editör testleri) varsayılan ayarlar, bellekte: oyuncunun kayıtlı ayarları testi etkilemesin.
            get => _current ?? (_current = new GameSettings(Application.isPlaying
                ? (ISettingsStore)new PlayerPrefsSettingsStore()
                : new MemorySettingsStore()));
            set => _current = value; // testler bellek deposuyla değiştirir
        }

        /// <summary>Bir ayar değişti.</summary>
        public event Action<GameSetting> Changed;

        public static bool Default(GameSetting setting)
        {
            switch (setting)
            {
                case GameSetting.Fullscreen: return true;
                case GameSetting.WheelRotates: return false;
                default: return true; // animasyon, ipuçları, uyum satırı açık
            }
        }

        public bool Get(GameSetting setting) => _values[Index(setting)];

        public void Set(GameSetting setting, bool value)
        {
            int index = Index(setting);
            if (_values[index] == value)
            {
                return;
            }
            _values[index] = value;
            _store.Set(Prefix + setting, value ? 1 : 0);
            Changed?.Invoke(setting);
        }

        public void Toggle(GameSetting setting) => Set(setting, !Get(setting));

        public bool Animations => Get(GameSetting.Animations);
        public bool WheelRotates => Get(GameSetting.WheelRotates);
        public bool Hints => Get(GameSetting.Hints);
        public bool FitLine => Get(GameSetting.FitLine);
        public bool Fullscreen => Get(GameSetting.Fullscreen);

        private const string PlanetKey = Prefix + "PlanetSize";
        private int _planetSize = -1;

        /// <summary>
        /// Gezegen boyu (Ege'nin kararı, 2026-11-19: Ayarlar'dan seçilir): 2 → 96, 3 → 216, 4 → 384 hücre. Değişiklik bir
        /// sonraki yeni oyunda geçerlidir.
        /// </summary>
        public int PlanetSize
        {
            get
            {
                if (_planetSize < 0)
                {
                    _planetSize = _store.TryGet(PlanetKey, out int value) && IsPlanetSize(value) ? value : Core.Grid.Planet.DefaultSize;
                }
                return _planetSize;
            }
        }

        private static bool IsPlanetSize(int size)
        {
            foreach (int known in Core.Grid.Planet.Sizes)
            {
                if (known == size)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>Gezegen boyunu sıradakine geçirir (96 → 216 → 384 → 96) ve saklar.</summary>
        public void CyclePlanetSize()
        {
            var sizes = Core.Grid.Planet.Sizes;
            int index = 0;
            for (int i = 0; i < sizes.Count; i++)
            {
                if (sizes[i] == PlanetSize)
                {
                    index = i;
                }
            }
            _planetSize = sizes[(index + 1) % sizes.Count];
            _store.Set(PlanetKey, _planetSize);
        }

        /// <summary>Ayarlar ekranındaki etiket: "Planet: 96 cells".</summary>
        public string PlanetLabel => "Planet: " + Core.Grid.Planet.CellCountFor(PlanetSize) + " cells";

        /// <summary>Ayarlar ekranındaki etiket: "Tam ekran: Açık".</summary>
        public string Label(GameSetting setting)
        {
            bool on = Get(setting);
            switch (setting)
            {
                case GameSetting.Fullscreen: return "Fullscreen: " + (on ? "On" : "Off");
                case GameSetting.WheelRotates: return "Mouse wheel: " + (on ? "Rotate" : "Zoom");
                case GameSetting.Animations: return "Animations: " + (on ? "On" : "Off");
                case GameSetting.Hints: return "Hints: " + (on ? "On" : "Off");
                case GameSetting.FitLine: return "Match line: " + (on ? "On" : "Off");
                default: throw new ArgumentOutOfRangeException(nameof(setting));
            }
        }

        private static int Index(GameSetting setting)
        {
            int index = (int)setting;
            if (index < 0 || index >= Count)
            {
                throw new ArgumentOutOfRangeException(nameof(setting));
            }
            return index;
        }
    }
}