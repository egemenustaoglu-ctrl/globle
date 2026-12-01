using UnityEngine;

namespace MarsRomantik.Game.View
{
    /// <summary>
    /// Oyunun renkleri. 2026-11-24: Pastel (Ege seçti, claude/Arastirma/2026-11-24-sanat-stilleri: lavanta zemin, şeker renkleri). Önceki: 2026-11-20 yumuşak Bauhaus paleti; araştırma ve gerekçe
    /// claude/Arastirma/2026-11-20-bauhaus.md). Kandinsky eşlemesi: mavi daire, sarı üçgen, kırmızı kare; dördüncü
    /// ihtiyaç (Artı) yeşil. Pastelde (2026-11-24): mavi, sarı, mercan, nane; lavanta zemin ve küre, mor-gri çizgi.
    /// <para>
    /// Renkler shader'ın (MarsRomantik/OneBit) malzeme özelliklerine yazılır; yüzey kimliği (<see cref="InkSurface"/>)
    /// rengi seçer. Arayüz aynı shader'ı mürekkep ve kâğıdı yer değiştirmiş bir malzemeyle kullanır
    /// (<see cref="ApplyUi"/>): paneller beyaz, yazı mor-gri.
    /// </para>
    /// </summary>
    public static class BauhausPalette
    {
        /// <summary>Ekranın zemini: lavanta beyazı.</summary>
        public static Color Background = Hex(0xF4F0F7);

        /// <summary>Kâğıt: neredeyse beyaz (Nötr dilim, arayüz paneli).</summary>
        public static Color Paper = Hex(0xFFFEFB);

        /// <summary>Mürekkep: koyu mor-gri (yan yüz, çizgi, yazı).</summary>
        public static Color Ink = Hex(0x4A4560);

        /// <summary>Daire: pastel mavi.</summary>
        public static Color Circle = Hex(0x8FB8E8);

        /// <summary>Üçgen: pastel sarı.</summary>
        public static Color Triangle = Hex(0xF6D78B);

        /// <summary>Kare: pastel mercan.</summary>
        public static Color Square = Hex(0xF2A7A0);

        /// <summary>Artı: pastel nane.</summary>
        public static Color Plus = Hex(0xA8D8B9);

        /// <summary>Gezegenin gövdesi (boş hücreler): yumuşak lavanta.</summary>
        public static Color Planet = Hex(0xBDB6DA);

        /// <summary>Boş hücrelerin kenar çizgisi.</summary>
        public static Color Grid = Hex(0xA59DCB);

        /// <summary>Soluk: zemindeki küçük daireler.</summary>
        public static Color Muted = Hex(0xE2DCEB);

        /// <summary>Vurgu: mercanın bir ton koyusu (seçim, uyarı).</summary>
        public static Color Accent = Hex(0xE58A82);

        /// <summary>Karolar arası ışık (2026-12-01): sıcak krem.</summary>
        public static readonly Color Glow = Hex(0xFFF0CB);

        // Renkler değiştirilebilir: sanat stili denemeleri (ArtStyleCapture, 2026-11-24) geçici olarak başka bir palet
        // kurar; Restore varsayılana döner. Oyun kodu bu alanları yalnızca okur.
        private static readonly Color[] Defaults =
            { Background, Paper, Ink, Circle, Triangle, Square, Plus, Planet, Grid, Muted, Accent };

        /// <summary>Varsayılan (Bauhaus) renklere döner.</summary>
        public static void Restore()
        {
            Background = Defaults[0]; Paper = Defaults[1]; Ink = Defaults[2]; Circle = Defaults[3]; Triangle = Defaults[4];
            Square = Defaults[5]; Plus = Defaults[6]; Planet = Defaults[7]; Grid = Defaults[8]; Muted = Defaults[9];
            Accent = Defaults[10];
        }

        /// <summary>Renkleri dünya malzemesine yazar (karolar, gezegen, efektler).</summary>
        public static void Apply(Material material)
        {
            if (material == null)
            {
                return;
            }
            SetIfPresent(material, "_Paper", Paper);
            SetIfPresent(material, "_Ink", Ink);
            SetAccents(material);
        }

        /// <summary>Renkleri arayüz malzemesine yazar: mürekkep (panel zemini) kâğıt rengi, kâğıt (yazı) mürekkep rengi.</summary>
        public static void ApplyUi(Material material)
        {
            if (material == null)
            {
                return;
            }
            SetIfPresent(material, "_Paper", Ink);
            SetIfPresent(material, "_Ink", Paper);
            SetAccents(material);
        }

        private static void SetAccents(Material material)
        {
            SetIfPresent(material, "_Circle", Circle);
            SetIfPresent(material, "_Triangle", Triangle);
            SetIfPresent(material, "_Square", Square);
            SetIfPresent(material, "_Plus", Plus);
            SetIfPresent(material, "_Planet", Planet);
            SetIfPresent(material, "_Grid", Grid);
            SetIfPresent(material, "_Muted", Muted);
            SetIfPresent(material, "_Accent", Accent);
            SetIfPresent(material, "_Glow", Glow);
        }

        private static void SetIfPresent(Material material, string property, Color color)
        {
            if (material.HasProperty(property))
            {
                material.SetColor(property, color);
            }
        }

        /// <summary>0xRRGGBB → renk (sRGB; Unity malzemeye yazarken çalışma renk uzayına çevirir).</summary>
        public static Color Hex(int rgb)
        {
            return new Color(((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f, 1f);
        }
    }
}
