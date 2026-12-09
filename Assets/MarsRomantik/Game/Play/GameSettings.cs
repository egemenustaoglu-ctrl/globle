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

        /// <summary>
        /// Hareketi azalt (Ege, 2026-11-26: hareket hastalığı): açılış uçuşu, menüde dönme, bırakınca süzülme, kamera
        /// geçişleri, harita dalgaları ve sallanan işaretler kapanır; kısa geri bildirimler (karo inişi, ödül) kalır.
        /// Varsayılan kapalı.
        /// </summary>
        ReduceMotion = 5,

        /// <summary>Oyun içi arayüz büyük (QoL, Ege 2026-12-08: telefonda ve küçük pencerede okunsun). Varsayılan kapalı.</summary>
        LargeUi = 6,

        /// <summary>
        /// Kamera tepeden bakar (eski görünüm). Kapalıyken (varsayılan) perspektif kamera yüzeye eğik bakar (Ege, 2026-12-08:
        /// "isometrik bir 3d yapı deneyelim").
        /// </summary>
        TopDownCamera = 7,
    }

    /// <summary>
    /// Oyuncu ayarları (ana menü ve duraklatma menüsündeki Ayarlar ekranı). Her ayar açık/kapalıdır; değişiklik hemen
    /// saklanır ve <see cref="Changed"/> ile bildirilir. Oyun <see cref="Current"/>'i kullanır (PlayerPrefs); testler
    /// kendi örneğini kurar.
    /// </summary>
    public sealed class GameSettings
    {
        public const int Count = 8;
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
                // Ayarlardan kaldırılanlar (Ege, 2026-12-09) saklı değeri yok sayar: herkes varsayılanı görür.
                _values[i] = !IsRetired(setting) && _store.TryGet(Prefix + setting, out int value) ? value != 0 : Default(setting);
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

        /// <summary>
        /// Ayarlar ekranından kaldırılan ayarlar (Ege, 2026-12-09: "animasyonu azalt gibi birkaç öğe vardı, onları kaldır"):
        /// hareket düzeyi, uyum satırı, arayüz boyu, kamera. Oyun hep varsayılanla açılır; kod içinden (testler, QA) hâlâ
        /// değiştirilebilir.
        /// </summary>
        public static bool IsRetired(GameSetting setting) => setting == GameSetting.Animations || setting == GameSetting.ReduceMotion
            || setting == GameSetting.FitLine || setting == GameSetting.LargeUi || setting == GameSetting.TopDownCamera;

        public static bool Default(GameSetting setting)
        {
            switch (setting)
            {
                case GameSetting.Fullscreen: return true;
                case GameSetting.WheelRotates: return false;
                case GameSetting.ReduceMotion: return false;
                case GameSetting.LargeUi: return false;
                case GameSetting.TopDownCamera: return false;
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
        public bool ReduceMotion => Get(GameSetting.ReduceMotion);

        /// <summary>
        /// Süren ya da kendiliğinden olan hareketler (kamera uçuşu, boşta dönme, süzülme, dalga, sallanma) oynasın mı:
        /// animasyonlar açık ve "Reduce motion" kapalı.
        /// </summary>
        public bool AmbientMotion => Animations && !ReduceMotion;

        /// <summary>
        /// Hareket düzeyi (UX turu, Ege 2026-12-08: "Animations" ve "Reduce motion" yan yana kafa karıştırıyordu): tek ayar,
        /// iki saklı değerden. 0 Full (animasyon açık), 1 Reduced (animasyon açık, hareket azaltılmış), 2 Off.
        /// </summary>
        public int MotionLevel => !Animations ? 2 : ReduceMotion ? 1 : 0;

        /// <summary>Hareket ayarının düğme yazısı: "Motion: Full / Reduced / Off".</summary>
        public string MotionLabel => "Motion: " + (MotionLevel == 0 ? "Full" : MotionLevel == 1 ? "Reduced" : "Off");

        /// <summary>Hareket düzeyini sıradakine geçirir: Full → Reduced → Off → Full.</summary>
        public void CycleMotion()
        {
            switch (MotionLevel)
            {
                case 0:
                    Set(GameSetting.ReduceMotion, true);
                    break;
                case 1:
                    Set(GameSetting.Animations, false);
                    break;
                default:
                    Set(GameSetting.Animations, true);
                    Set(GameSetting.ReduceMotion, false);
                    break;
            }
        }

        /// <summary>Ses düzeylerinin başlangıç değerleri (Ege'nin isteği, 2026-11-19: kaydırma çubuğuyla ayarlanır).</summary>
        public const int DefaultSoundVolume = 80;
        public const int DefaultMusicVolume = 60;

        /// <summary>Kaydırma çubuğunun adımı (klavyede sol/sağ ok; fareyle bu adıma oturur).</summary>
        public const int VolumeStep = 5;

        private int _soundVolume = -1, _musicVolume = -1;

        /// <summary>Efektlerin ses düzeyi, 0–100 (0 sessiz).</summary>
        public int SoundVolume => _soundVolume >= 0 ? _soundVolume : (_soundVolume = ReadVolume("SoundVolume", DefaultSoundVolume));

        /// <summary>Müziğin ses düzeyi, 0–100 (0 sessiz).</summary>
        public int MusicVolume => _musicVolume >= 0 ? _musicVolume : (_musicVolume = ReadVolume("MusicVolume", DefaultMusicVolume));

        /// <summary>Bir ses düzeyi değişti.</summary>
        public event Action VolumeChanged;

        private int ReadVolume(string key, int fallback)
        {
            return _store.TryGet(Prefix + key, out int value) ? Mathf.Clamp(value, 0, 100) : fallback;
        }

        /// <summary>Efektlerin ses düzeyini ayarlar (0–100 arasına sınırlanır) ve saklar.</summary>
        public void SetSoundVolume(int value)
        {
            value = Mathf.Clamp(value, 0, 100);
            if (value == SoundVolume)
            {
                return;
            }
            _soundVolume = value;
            _store.Set(Prefix + "SoundVolume", value);
            VolumeChanged?.Invoke();
        }

        /// <summary>Müziğin ses düzeyini ayarlar (0–100 arasına sınırlanır) ve saklar.</summary>
        public void SetMusicVolume(int value)
        {
            value = Mathf.Clamp(value, 0, 100);
            if (value == MusicVolume)
            {
                return;
            }
            _musicVolume = value;
            _store.Set(Prefix + "MusicVolume", value);
            VolumeChanged?.Invoke();
        }

        /// <summary>Gezegeni çevirme hatırlatması kaç kez gösterildi (bütün oyunlar boyunca; <see cref="OrbitReminder"/>).</summary>
        public int OrbitHintsShown => _store.TryGet(Prefix + "OrbitHintsShown", out int value) ? value : 0;

        /// <summary>Tutorial bitti ya da atlandı (Ege, 2026-11-24: ilk Play'de sorulur; bir daha sorulmaz).</summary>
        public bool TutorialDone
        {
            get => _store.TryGet(Prefix + "TutorialDone", out int value) && value != 0;
            set => _store.Set(Prefix + "TutorialDone", value ? 1 : 0);
        }

        /// <summary>
        /// Line kuralı öğrenildi: ilk Line'lı karo kondu (QA, 2026-12-09). O zamana kadar Line'lı karo eldeyken alt şeritte ders
        /// durur; ipucu ayarından bağımsızdır (kural, ipucu değil).
        /// </summary>
        public bool LinesLearned
        {
            get => _store.TryGet(Prefix + "LinesLearned", out int value) && value != 0;
            set => _store.Set(Prefix + "LinesLearned", value ? 1 : 0);
        }

        /// <summary>İlk oyunun öğrenilen dersleri, bit maskesi (Ege, 2026-11-25: tutorial = ilk oyun; dersler oyunlar arasında sürer).</summary>
        public int TutorialLessons
        {
            get => _store.TryGet(Prefix + "TutorialLessons", out int value) ? value : 0;
            set => _store.Set(Prefix + "TutorialLessons", value);
        }

        /// <summary>Hatırlatma bir kez daha gösterildi.</summary>
        public void CountOrbitHint() => _store.Set(Prefix + "OrbitHintsShown", OrbitHintsShown + 1);

        /// <summary>Kaydırma çubuğunun yazısı: "Sound 80", sıfırsa "Sound off" (piksel yazıda yüzde işareti yok).</summary>
        public static string VolumeLabel(string name, int value) => name + (value <= 0 ? " off" : " " + value);

        /// <summary>Ayarlar ekranındaki etiket: "Tam ekran: Açık".</summary>
        public string Label(GameSetting setting)
        {
            bool on = Get(setting);
            switch (setting)
            {
                case GameSetting.Fullscreen: return "Fullscreen: " + (on ? "On" : "Off");
                case GameSetting.WheelRotates: return on ? "Mouse wheel: Rotate" : "Mouse wheel: Zoom"; // Shift tersi: Controls kartında (2026-12-09)
                case GameSetting.Animations: return "Animations: " + (on ? "On" : "Off");
                case GameSetting.Hints: return "Hints (H): " + (on ? "On" : "Off"); // oyunda H tuşu da açıp kapar
                case GameSetting.FitLine: return "Match count: " + (on ? "On" : "Off");
                case GameSetting.ReduceMotion: return "Reduce motion: " + (on ? "On" : "Off");
                case GameSetting.LargeUi: return "Game UI size: " + (on ? "Large" : "Normal");
                case GameSetting.TopDownCamera: return "Camera: " + (on ? "Top-down" : "Tilted");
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