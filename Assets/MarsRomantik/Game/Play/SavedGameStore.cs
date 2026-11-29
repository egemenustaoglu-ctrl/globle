using UnityEngine;

namespace MarsRomantik.Game.Play
{
    /// <summary>Yarım kalan oyunun kaydının saklandığı yer (tek kayıt; Ege, 2026-11-29).</summary>
    public interface ISavedGameStore
    {
        /// <summary>Kayıt; yoksa boş metin.</summary>
        string Load();

        void Save(string text);

        void Clear();
    }

    /// <summary>Bellekte kayıt (testler).</summary>
    public sealed class MemorySavedGameStore : ISavedGameStore
    {
        private string _text = string.Empty;

        public string Load() => _text;

        public void Save(string text) => _text = text ?? string.Empty;

        public void Clear() => _text = string.Empty;
    }

    /// <summary>
    /// PlayerPrefs'te kayıt. WebGL'de PlayerPrefs tarayıcının IndexedDB'sine yazılır; her kayıtta hemen diske alınır
    /// (sekme kapanınca kaybolmasın).
    /// </summary>
    public sealed class PlayerPrefsSavedGameStore : ISavedGameStore
    {
        public const string Key = "MarsRomantik.SavedGame";

        public string Load() => PlayerPrefs.GetString(Key, string.Empty);

        public void Save(string text)
        {
            PlayerPrefs.SetString(Key, text ?? string.Empty);
            PlayerPrefs.Save();
        }

        public void Clear()
        {
            PlayerPrefs.DeleteKey(Key);
            PlayerPrefs.Save();
        }
    }
}
