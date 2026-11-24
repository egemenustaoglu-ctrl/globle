namespace MarsRomantik.Game.View
{
    /// <summary>
    /// Görsel sadelik anahtarları. 2026-11-24'te beş sade yön denendi (claude/Arastirma/2026-11-24-sade-prototipler);
    /// Ege 5'i ("En sade") seçti ve varsayılanlar o oldu: karoda sembol ve ayırıcı yok (tipi renk söyler), sol üstte
    /// yalnızca skor, görev paneli yok (görevler haritadaki rozetlerde), alt düğmeler Menü ve Geri al, rozette yalnızca
    /// simge. Eski görünüme dönmek ya da yeni bir yön denemek için anahtarlar burada durur.
    /// </summary>
    public static class StylePrototype
    {
        public enum SymbolMode
        {
            /// <summary>Her dilimin kendi sembolü (2026-11-24 öncesi).</summary>
            PerSlice,

            /// <summary>Bitişik aynı tip dilimler tek, büyük bir sembol taşır.</summary>
            PerRun,

            /// <summary>Sembol yok: tipi yalnızca renk söyler (varsayılan).</summary>
            None,
        }

        public static SymbolMode Symbols = SymbolMode.None;

        /// <summary>Dilim tipin rengiyle dolar. Kapalıysa dilimler kırık beyaz, sembol tipin renginde.</summary>
        public static bool ColorFields = true;

        /// <summary>İki renkli dilim arasında ince ayırıcı çizgi.</summary>
        public static bool Dividers;

        /// <summary>Sol üstte yalnızca skor (ihtiyaç satırları yok).</summary>
        public static bool ScoreOnly = true;

        /// <summary>Sağ üstteki görev paneli gizli (görevler yalnızca haritadaki rozetlerde).</summary>
        public static bool HideQuestPanel = true;

        /// <summary>Alt düğmelerden Restart ve Exit kalkar (Menü'de zaten var).</summary>
        public static bool LeanButtons = true;

        /// <summary>Rozette sayı yok, yalnızca simge.</summary>
        public static bool BadgeIconOnly = true;

        /// <summary>Varsayılan (seçilen) görünüme döner.</summary>
        public static void Reset()
        {
            Symbols = SymbolMode.None;
            ColorFields = true;
            Dividers = false;
            ScoreOnly = true;
            HideQuestPanel = true;
            LeanButtons = true;
            BadgeIconOnly = true;
        }

        /// <summary>2026-11-24 öncesi görünüm (testler ve karşılaştırma için).</summary>
        public static void UseClassic()
        {
            Symbols = SymbolMode.PerSlice;
            ColorFields = true;
            Dividers = true;
            ScoreOnly = false;
            HideQuestPanel = false;
            LeanButtons = false;
            BadgeIconOnly = false;
        }
    }
}
