using System.Collections.Generic;
using UnityEngine;

namespace MarsRomantik.Game.Play
{
    /// <summary>Oyundaki sesler (Ege'nin isteği, 2026-11-19). Dosyalar: Resources/Audio (CC0, KAYNAKLAR.md).</summary>
    public enum Sound
    {
        Place,          // karo konur (üç düşme sesinden biri, hafif perde farkıyla)
        Rotate,         // eldeki karo döner
        Perfect,        // kusursuz: desteye karo
        Quest,          // görev tamamlandı
        NewQuest,       // yeni görev geldi
        Blocked,        // karo oraya konamaz (hat)
        Skip,           // karo alta gönderildi
        Undo,           // geri alındı
        Click,          // arayüz düğmesi
        Toggle,         // ayar değişti
        PauseOpen,
        PauseClose,
        GameOver,       // deste bitti
        PlanetComplete, // gezegen tamamen kaplandı
        LevelUnlocked,  // sıradaki seviye açıldı
        IntroLand,      // oyun başında başlangıç karosu iner
        Celebrate,      // tutorial bitti: konfeti (özgün ses, Tools/BauhausMusic --sfx)
        Milestone,      // gezegenin çeyreği kaplandı (özgün)
        NewBest,        // oyun içinde en iyi skor geçildi (özgün)
        Streak,         // temiz yerleştirme serisi; perde seriyle yükselir (özgün)
        Star,           // yıldız karo bir rengi aldı: yukarı çıkan pırıltı (özgün, 2026-12-07)
        Seal,           // bir renk alanı tamamen kapandı; perde alan büyüdükçe yükselir (özgün, 2026-12-07)
    }

    /// <summary>Müzik parçaları.</summary>
    public enum Music
    {
        None,
        Menu,
        Game,

        /// <summary>Sakin döngü: gezegen zinciri ve günlük gezegen (özgün "Komposition III", 2026-12-07).</summary>
        Ambient,
    }

    /// <summary>
    /// Ses çalar: efektler ve müzik. Yalnızca oyun çalışırken ses verir (editör testlerinde hiçbir şey yapmaz). Kendi gizli
    /// nesnesini ilk kullanımda kurar; sahne kurulumu gerektirmez. Ayarlar → Sound ve Music kapatılabilir. Müzik parçaları
    /// arasında yumuşak geçiş yapar ve döngüde çalar.
    /// </summary>
    public sealed class GameAudio : MonoBehaviour
    {
        /// <summary>Efektlerin ve müziğin ses düzeyi (0..1).</summary>
        public const float EffectsVolume = 0.55f;
        public const float MusicVolume = 0.32f;

        /// <summary>Müzik geçişinin süresi (saniye).</summary>
        public const float MusicFadeSeconds = 1.6f;

        private const int EffectVoices = 6;

        private static GameAudio _instance;
        private static readonly Dictionary<string, AudioClip> Clips = new Dictionary<string, AudioClip>();

        private readonly AudioSource[] _voices = new AudioSource[EffectVoices];
        private int _nextVoice;
        private AudioSource _musicA, _musicB;
        private Music _music = Music.None;
        private float _fadeStart = -1f;
        private readonly List<(Sound sound, float at, float pitch)> _delayed = new List<(Sound, float, float)>();
        private readonly Dictionary<Sound, float> _lastPlayed = new Dictionary<Sound, float>();

        /// <summary>Efektin dosya adları (birden çok ise rastgele biri).</summary>
        public static string[] ClipNames(Sound sound)
        {
            switch (sound)
            {
                case Sound.Place: return new[] { "drop_001", "drop_002", "drop_003" };
                case Sound.Rotate: return new[] { "tick_002" };
                case Sound.Perfect: return new[] { "confirmation_001" };
                case Sound.Quest: return new[] { "maximize_006" };
                case Sound.NewQuest: return new[] { "pluck_001" };
                case Sound.Blocked: return new[] { "error_008" };
                case Sound.Skip: return new[] { "minimize_006" };
                case Sound.Undo: return new[] { "back_002" };
                case Sound.Click: return new[] { "click_001" };
                case Sound.Toggle: return new[] { "toggle_002" };
                // Menü açma/kapama (Ege, 2026-11-24: "çok tiz; daha tatlı, blobby"): özgün yumuşak "blop" (Tools/BauhausMusic --sfx).
                case Sound.PauseOpen: return new[] { "menu_open" };
                case Sound.PauseClose: return new[] { "menu_close" };
                case Sound.GameOver: return new[] { "minimize_005" };
                case Sound.PlanetComplete: return new[] { "confirmation_004" };
                case Sound.LevelUnlocked: return new[] { "maximize_009" };
                case Sound.IntroLand: return new[] { "drop_004" };
                case Sound.Celebrate: return new[] { "celebrate" };
                case Sound.Milestone: return new[] { "milestone" };
                case Sound.NewBest: return new[] { "new_best" };
                case Sound.Streak: return new[] { "streak" };
                case Sound.Star: return new[] { "star" };
                case Sound.Seal: return new[] { "seal" };
                default: return new string[0];
            }
        }

        /// <summary>Müzik parçasının dosya adı.</summary>
        public static string MusicName(Music music)
        {
            switch (music)
            {
                case Music.Menu: return "music_menu";
                case Music.Game: return "music_game";
                case Music.Ambient: return "music_ambient";
                default: return null;
            }
        }

        /// <summary>Ses çalabilir mi (oyun çalışıyor).</summary>
        private static bool Active => Application.isPlaying;

        private static GameAudio Instance
        {
            get
            {
                if (_instance == null)
                {
                    var host = new GameObject("Sesler");
                    DontDestroyOnLoad(host);
                    _instance = host.AddComponent<GameAudio>();
                }
                return _instance;
            }
        }

        /// <summary>
        /// Her efekt isteğinde (çalınsa da çalınmasa da) çağrılır: testler hangi olayın hangi sesi istediğini buradan
        /// doğrular (editör testlerinde ses çalınmaz).
        /// </summary>
        public static event System.Action<Sound> Requested;

        /// <summary>Her müzik isteğinde çağrılır (testler için).</summary>
        public static event System.Action<Music> MusicRequested;

        /// <summary>Efektlerin şimdiki ses düzeyi çarpanı (Ayarlar'daki kaydırma çubuğu, 0..1).</summary>
        public static float SoundLevel => GameSettings.Current.SoundVolume / 100f;

        /// <summary>Müziğin şimdiki ses düzeyi çarpanı (0..1).</summary>
        public static float MusicLevel => GameSettings.Current.MusicVolume / 100f;

        /// <summary>Efekti çalar (Ayarlar'da efekt sesi 0 ise ya da editör testinde çalmaz).</summary>
        public static void Play(Sound sound, float volume = 1f, float pitch = 0f)
        {
            Requested?.Invoke(sound);
            if (!Active || SoundLevel <= 0f)
            {
                return;
            }
            Instance.PlayNow(sound, volume, pitch);
        }

        /// <summary>Efekti <paramref name="delay"/> saniye sonra çalar (<paramref name="pitch"/> 0 ise olağan perde).</summary>
        public static void PlayDelayed(Sound sound, float delay, float pitch = 0f)
        {
            if (delay <= 0f)
            {
                Play(sound, 1f, pitch);
                return;
            }
            Requested?.Invoke(sound);
            if (!Active || SoundLevel <= 0f)
            {
                return;
            }
            Instance._delayed.Add((sound, Time.unscaledTime + delay, pitch));
        }

        /// <summary>Müziği değiştirir (aynıysa bir şey yapmaz). Ses düzeyi Ayarlar'daki müzik çubuğundan gelir.</summary>
        public static void PlayMusic(Music music)
        {
            MusicRequested?.Invoke(music);
            if (!Active)
            {
                return;
            }
            Instance.SwitchMusic(music);
        }

        private void Awake()
        {
            for (int i = 0; i < _voices.Length; i++)
            {
                _voices[i] = gameObject.AddComponent<AudioSource>();
                _voices[i].playOnAwake = false;
            }
            _musicA = gameObject.AddComponent<AudioSource>();
            _musicB = gameObject.AddComponent<AudioSource>();
            foreach (AudioSource music in new[] { _musicA, _musicB })
            {
                music.playOnAwake = false;
                music.loop = true;
                music.volume = 0f;
            }
        }

        private void PlayNow(Sound sound, float volume, float pitch)
        {
            // Aynı ses aynı anda üst üste binmesin (ör. görev ve kusursuz aynı hamlede): 40 ms içinde tekrar çalmaz.
            float now = Time.unscaledTime;
            if (_lastPlayed.TryGetValue(sound, out float last) && now - last < 0.04f)
            {
                return;
            }
            string[] names = ClipNames(sound);
            if (names.Length == 0)
            {
                return;
            }
            AudioClip clip = Load(names[Random.Range(0, names.Length)]);
            if (clip == null)
            {
                return;
            }
            _lastPlayed[sound] = now;
            AudioSource voice = _voices[_nextVoice];
            _nextVoice = (_nextVoice + 1) % _voices.Length;
            voice.pitch = pitch > 0f ? pitch : sound == Sound.Place || sound == Sound.Rotate ? Random.Range(0.94f, 1.06f) : 1f;
            voice.volume = EffectsVolume * SoundLevel * Mathf.Clamp01(volume);
            voice.clip = clip;
            voice.Play();
        }

        private void SwitchMusic(Music music)
        {
            if (music == _music)
            {
                return;
            }
            _music = music;
            // Eski parça B'ye geçer ve söner; yenisi A'da başlar ve yükselir.
            (_musicA, _musicB) = (_musicB, _musicA);
            string name = MusicName(music);
            AudioClip clip = name != null ? Load(name) : null;
            if (clip != null)
            {
                _musicA.clip = clip;
                _musicA.volume = 0f;
                _musicA.Play();
            }
            else
            {
                _musicA.Stop();
                _musicA.clip = null;
            }
            _fadeStart = Time.unscaledTime;
        }

        private void Update()
        {
            float now = Time.unscaledTime;
            for (int i = _delayed.Count - 1; i >= 0; i--)
            {
                if (now >= _delayed[i].at)
                {
                    Sound sound = _delayed[i].sound;
                    float pitch = _delayed[i].pitch;
                    _delayed.RemoveAt(i);
                    if (SoundLevel > 0f)
                    {
                        PlayNow(sound, 1f, pitch);
                    }
                }
            }
            // Müzik: geçiş sürerken eski parça söner, yenisi yükselir; ses düzeyi her karede çubuktan okunur (sürüklerken anında).
            float level = MusicVolume * MusicLevel;
            float u = _fadeStart >= 0f ? Mathf.Clamp01((now - _fadeStart) / MusicFadeSeconds) : 1f;
            _musicA.volume = _musicA.clip != null ? level * u : 0f;
            _musicB.volume = _musicB.isPlaying ? level * (1f - u) : 0f;
            if (_fadeStart >= 0f && u >= 1f)
            {
                _musicB.Stop();
                _fadeStart = -1f;
            }
        }

        private static AudioClip Load(string name)
        {
            if (!Clips.TryGetValue(name, out AudioClip clip) || clip == null)
            {
                clip = Resources.Load<AudioClip>("Audio/" + name);
                Clips[name] = clip;
            }
            return clip;
        }
    }
}
