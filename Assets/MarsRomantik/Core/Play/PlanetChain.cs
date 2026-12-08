namespace MarsRomantik.Core.Play
{
    /// <summary>
    /// Gezegen zinciri (sonsuz mod, Ege 2026-12-07): Globle 1'den başlanır; gezegen tamamen kaplanınca kalan karolarla bir
    /// sonrakine geçilir (1 → 2 → 3 → 4, sonra hep 384 hücre). Her yeni gezegen kendi destesini de getirir; skor birikir.
    /// Deste bitince zincir biter. Her gezegenin teması (zemin ve gezegen rengi) farklıdır.
    /// </summary>
    public static class PlanetChain
    {
        /// <summary>Zincirdeki en büyük seviye; sonrası hep bu boyda yeni gezegen.</summary>
        public const int LastLevel = 4;

        /// <summary>Zincirin n. gezegeninin (1'den) seviyesi.</summary>
        public static int LevelOf(int stage) => stage < 1 ? 1 : stage > LastLevel ? LastLevel : stage;

        /// <summary>Zincirin n. gezegeninin tohumu: zincirin tohumundan, gezegen başına farklı.</summary>
        public static int SeedFor(int chainSeed, int stage)
        {
            unchecked
            {
                int seed = chainSeed * 31 + stage * 7919;
                return seed == 0 ? 1 : seed;
            }
        }

        /// <summary>Tema sayısı; gezegenler sırayla döner.</summary>
        public const int ThemeCount = 5;

        /// <summary>Gezegenin tema sırası (0..ThemeCount-1).</summary>
        public static int ThemeOf(int stage) => ((stage < 1 ? 1 : stage) - 1) % ThemeCount;

        /// <summary>
        /// Seviyenin teması (Ege, 2026-12-08: "her bölümde gezegen rengi ve arkaplan farklı olsun; mor, turuncu, yeşil, mavi,
        /// kırmızı"): Globle 1 mor, 2 turuncu, 3 yeşil, 4 mavi. Zincirin beşinci gezegeni kırmızı.
        /// </summary>
        public static int ThemeOfLevel(int level) => ThemeOf(level);

        /// <summary>Temanın adı (menü ve oyun sonu).</summary>
        public static string ThemeName(int theme)
        {
            switch (theme)
            {
                case 0: return "Lavender";
                case 1: return "Apricot";
                case 2: return "Sage";
                case 3: return "Sky";
                default: return "Rose";
            }
        }
    }
}
