using MarsRomantik.Core.Play;
using UnityEngine;

namespace MarsRomantik.Game.Play
{
    /// <summary>En yüksek skoru yerel olarak (PlayerPrefs) saklar (Backlog M4-3).</summary>
    public sealed class PlayerPrefsHighScoreStore : IHighScoreStore
    {
        // Kural sürümüne bağlı: denge ayarı değişince eski rekorlar yeni kurallarla karşılaştırılmaz (konsey, Parça 20).
        public static readonly string ScoreKey = "MarsRomantik.HighScore.v" + GameConfig.RulesVersion;
        public static readonly string SeedKey = "MarsRomantik.HighScoreSeed.v" + GameConfig.RulesVersion;

        public HighScore Load()
        {
            return PlayerPrefs.HasKey(ScoreKey)
                ? new HighScore(PlayerPrefs.GetInt(ScoreKey), PlayerPrefs.GetInt(SeedKey))
                : default;
        }

        public void Save(HighScore record)
        {
            PlayerPrefs.SetInt(ScoreKey, record.Score);
            PlayerPrefs.SetInt(SeedKey, record.Seed);
            PlayerPrefs.Save();
        }
    }
}