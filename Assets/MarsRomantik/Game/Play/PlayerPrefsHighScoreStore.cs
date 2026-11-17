using System.Collections.Generic;
using MarsRomantik.Core.Play;
using UnityEngine;

namespace MarsRomantik.Game.Play
{
    /// <summary>
    /// En yüksek skoru ve rekor tablosunu yerel olarak (PlayerPrefs) saklar (Backlog M4-3; ana menü Rekorlar ekranı). Kural
    /// sürümüne bağlıdır: denge değişince eski rekorlar yeni kurallarla karşılaştırılmaz (konsey, Parça 20).
    /// </summary>
    public sealed class PlayerPrefsHighScoreStore : IHighScoreStore, IHighScoreTableStore
    {
        public static readonly string ScoreKey = "MarsRomantik.HighScore.v" + GameConfig.RulesVersion;
        public static readonly string SeedKey = "MarsRomantik.HighScoreSeed.v" + GameConfig.RulesVersion;
        public static readonly string TableKey = "MarsRomantik.HighScores.v" + GameConfig.RulesVersion;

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

        /// <summary>
        /// Rekor tablosu. Tablo yoksa ama eski tek rekor varsa, o rekor tarihsiz ilk satır olur (taşıma).
        /// </summary>
        public List<HighScoreEntry> LoadTable()
        {
            List<HighScoreEntry> table = HighScoreTable.Parse(PlayerPrefs.GetString(TableKey, string.Empty));
            if (table.Count == 0 && PlayerPrefs.HasKey(ScoreKey))
            {
                table.Add(new HighScoreEntry(PlayerPrefs.GetInt(ScoreKey), PlayerPrefs.GetInt(SeedKey), 0, string.Empty));
            }
            return table;
        }

        public void SaveTable(IReadOnlyList<HighScoreEntry> table)
        {
            PlayerPrefs.SetString(TableKey, HighScoreTable.Serialize(table));
            PlayerPrefs.Save();
        }

        /// <summary>Bu kural sürümünün rekorlarını siler (tablo ve en yüksek skor).</summary>
        public void Clear()
        {
            PlayerPrefs.DeleteKey(TableKey);
            PlayerPrefs.DeleteKey(ScoreKey);
            PlayerPrefs.DeleteKey(SeedKey);
            PlayerPrefs.Save();
        }
    }
}