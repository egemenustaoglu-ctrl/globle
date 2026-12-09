namespace MarsRomantik.Game.View
{
    /// <summary>
    /// Görsel sadelik anahtarları. 2026-11-24'te beş sade yön denendi (claude/Arastirma/2026-11-24-sade-prototipler);
    /// Ege 5'i ("En sade") seçti ve varsayılanlar o oldu: ayırıcı yok; aynı gün sembol geri geldi: renk bloğu başına tek beyaz sembol, ince koyu konturlu, sol üstte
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

        public static SymbolMode Symbols = SymbolMode.PerRun;

        public enum SymbolInk
        {
            /// <summary>Dilimle en çok kontrast yapan (kâğıt ya da mürekkep).</summary>
            Auto,

            /// <summary>Hep kâğıt rengi (beyaz).</summary>
            Paper,

            /// <summary>Hep mürekkep rengi (koyu).</summary>
            Ink,
        }

        /// <summary>Renk alanlı dilimde sembolün rengi.</summary>
        public static SymbolInk SymbolColor = SymbolInk.Paper;

        /// <summary>Sembolün çevresinde ince koyu kontur (Ege, 2026-11-24: beyaz sembol, siyah ince outline).</summary>
        public static bool SymbolOutline = true;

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

        /// <summary>
        /// Görev getiren eldeki karonun işareti (prototip, Ege 2026-11-26: "görev oluşturan karoları nasıl ayırt edebiliriz"):
        /// 0 eski rozet, 1 bayrak, 2 hale, 3 konuşma balonu, 4 parıltı, 5 kurdele, 6–10 balon çeşitleri, 11–15 iki satırlı balon.
        /// </summary>
        public static int QuestTileStyle = DefaultQuestTileStyle;

        /// <summary>Seçilen işaret (Ege, 2026-11-26): D5, başlık şeritli iki satırlı "NEW QUEST" balonu ("GROW TO 5").</summary>
        public const int DefaultQuestTileStyle = 14;

        /// <summary>
        /// Birleşen karolar arasındaki sınır (prototip, Ege 2026-12-03: "karolar arası sınırlar biraz belirginleşebilir"):
        /// 0 eski (yalnız beyazda soluk çizgi), 1 kendi renginin koyusu, 2 beyaz çizgi (Ege seçti, 2026-12-03), 3 ince mürekkep.
        /// </summary>
        public static int TileBorder = DefaultTileBorder;

        /// <summary>Seçilen karo sınırı: renklerde beyaz, beyaz alanlarda lila çizgi.</summary>
        public const int DefaultTileBorder = 2;

        /// <summary>
        /// Karo şekli (Ege, 2026-12-08: "Kahire beşgenine dönelim, asimetrik beşgenler olmayacak"): 0 hücrenin kendi
        /// köşeleri (eğri büğrü, boşluksuz), 1 düzenli Kahire beşgeni, hepsi aynı boy (binmeyecek en büyük ortak ölçek),
        /// 2 düzenli Kahire beşgeni, her hücrede sığan en büyük boy.
        /// </summary>
        public static int CellShapeStyle = DefaultCellShapeStyle;

        /// <summary>
        /// Seçilen karo şekli. 2026-12-09 (Ege: "beşgenler hep cuk otursun, gezegeni tam kaplasın; organik ya da eşit,
        /// hangisi mantıklıysa"): hücrenin kendi köşeleri. Küçük gezegenlerde hücreler eşit değil; düzenli beşgen
        /// hücreyi dolduramıyor, aradaki boşluk görünüyordu.
        /// </summary>
        public const int DefaultCellShapeStyle = 0;

        /// <summary>Varsayılan (seçilen) görünüme döner.</summary>
        public static void Reset()
        {
            CellShapeStyle = DefaultCellShapeStyle;
            TileBorder = DefaultTileBorder;
            QuestTileStyle = DefaultQuestTileStyle;
            Symbols = SymbolMode.PerRun;
            SymbolColor = SymbolInk.Paper;
            SymbolOutline = true;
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
            SymbolColor = SymbolInk.Auto;
            SymbolOutline = false;
            ColorFields = true;
            Dividers = true;
            ScoreOnly = false;
            HideQuestPanel = false;
            LeanButtons = false;
            BadgeIconOnly = false;
        }
    }
}
