using System.Collections.Generic;

namespace MarsRomantik.Core.Play
{
    /// <summary>Başarımlar (Ege, 2026-12-07): küçük, oyun sonunda denetlenen hedefler.</summary>
    public enum Achievement
    {
        FirstGame = 0,
        CoverGlobleOne = 1,
        CoverGlobleTwo = 2,
        CoverGlobleThree = 3,
        CoverGlobleFour = 4,
        QuestMaster = 5,
        Perfectionist = 6,
        StarGazer = 7,
        LongLine = 8,
        HighFlyer = 9,
        DailyStreak = 10,
        ChainThree = 11,
    }

    /// <summary>Biten bir oyunun başarımlar için gereken özeti.</summary>
    public readonly struct GameStats
    {
        public GameStats(int level, bool full, int score, int quests, int perfects, int stars, int longestLine, int dailyStreak,
            int chainStage)
        {
            Level = level;
            Full = full;
            Score = score;
            Quests = quests;
            Perfects = perfects;
            Stars = stars;
            LongestLine = longestLine;
            DailyStreak = dailyStreak;
            ChainStage = chainStage;
        }

        /// <summary>Gezegenin seviyesi (1..4); seviye değilse 0.</summary>
        public int Level { get; }
        public bool Full { get; }
        public int Score { get; }
        public int Quests { get; }
        public int Perfects { get; }

        /// <summary>Gezegendeki yıldız karo sayısı.</summary>
        public int Stars { get; }
        public int LongestLine { get; }

        /// <summary>Günlük oyunsa serisi; değilse 0.</summary>
        public int DailyStreak { get; }

        /// <summary>Zincirdeyse kaçıncı gezegen; değilse 0.</summary>
        public int ChainStage { get; }
    }

    /// <summary>Başarımların adları, açıklamaları ve koşulları.</summary>
    public static class Achievements
    {
        /// <summary>Başarım sayısı.</summary>
        public const int Count = 12;

        /// <summary>Başarımın adı.</summary>
        public static string Name(Achievement achievement)
        {
            switch (achievement)
            {
                case Achievement.FirstGame: return "First steps";
                case Achievement.CoverGlobleOne: return "Little world";
                case Achievement.CoverGlobleTwo: return "Home planet";
                case Achievement.CoverGlobleThree: return "Big blue";
                case Achievement.CoverGlobleFour: return "Giant";
                case Achievement.QuestMaster: return "Quest master";
                case Achievement.Perfectionist: return "Perfectionist";
                case Achievement.StarGazer: return "Star gazer";
                case Achievement.LongLine: return "Long line";
                case Achievement.HighFlyer: return "High flyer";
                case Achievement.DailyStreak: return "Regular";
                default: return "Chain reaction";
            }
        }

        /// <summary>Başarımın kısa koşulu.</summary>
        public static string Description(Achievement achievement)
        {
            switch (achievement)
            {
                case Achievement.FirstGame: return "Finish a game";
                case Achievement.CoverGlobleOne: return "Cover all of Globle 1";
                case Achievement.CoverGlobleTwo: return "Cover all of Globle 2";
                case Achievement.CoverGlobleThree: return "Cover all of Globle 3";
                case Achievement.CoverGlobleFour: return "Cover all of Globle 4";
                case Achievement.QuestMaster: return "Finish 8 quests in one game";
                case Achievement.Perfectionist: return "Make 15 perfect placements in one game";
                case Achievement.StarGazer: return "Place 3 star tiles in one game";
                case Achievement.LongLine: return "Build a Line 12 tiles long";
                case Achievement.HighFlyer: return "Score 5000 in one game";
                case Achievement.DailyStreak: return "Play the daily planet 3 days in a row";
                default: return "Reach planet 3 in a planet chain";
            }
        }

        /// <summary>Oyun bu başarımı kazandırdı mı.</summary>
        public static bool Earned(Achievement achievement, GameStats stats)
        {
            switch (achievement)
            {
                case Achievement.FirstGame: return true;
                case Achievement.CoverGlobleOne: return stats.Full && stats.Level == 1;
                case Achievement.CoverGlobleTwo: return stats.Full && stats.Level == 2;
                case Achievement.CoverGlobleThree: return stats.Full && stats.Level == 3;
                case Achievement.CoverGlobleFour: return stats.Full && stats.Level == 4;
                case Achievement.QuestMaster: return stats.Quests >= 8;
                case Achievement.Perfectionist: return stats.Perfects >= 15;
                case Achievement.StarGazer: return stats.Stars >= 3;
                case Achievement.LongLine: return stats.LongestLine >= 12;
                case Achievement.HighFlyer: return stats.Score >= 5000;
                case Achievement.DailyStreak: return stats.DailyStreak >= 3;
                default: return stats.ChainStage >= 3;
            }
        }

        /// <summary>Oyunun kazandırdığı bütün başarımlar (sırayla).</summary>
        public static List<Achievement> EarnedBy(GameStats stats)
        {
            var earned = new List<Achievement>();
            for (int i = 0; i < Count; i++)
            {
                if (Earned((Achievement)i, stats))
                {
                    earned.Add((Achievement)i);
                }
            }
            return earned;
        }
    }
}
