using UnityEngine;

namespace MarsRomantik.Game.View
{
    /// <summary>
    /// Oyunun renkleri (Ege'nin kararı, 2026-11-20: 1-bit yerine yumuşak Bauhaus paleti; araştırma ve gerekçe
    /// claude/Arastirma/2026-11-20-bauhaus.md). Kandinsky eşlemesi: mavi daire, sarı üçgen, kırmızı kare; dördüncü
    /// ihtiyaç (Artı) adaçayı yeşili. Saf siyah ve beyaz yok: kömür ve kırık beyaz. Geniş alanlar kum zemin.
    /// <para>
    /// Renkler shader'ın (MarsRomantik/OneBit) malzeme özelliklerine yazılır; yüzey kimliği (<see cref="InkSurface"/>)
    /// rengi seçer. Arayüz aynı shader'ı mürekkep ve kâğıdı yer değiştirmiş bir malzemeyle kullanır
    /// (<see cref="ApplyUi"/>): paneller kırık beyaz, yazı kömür.
    /// </para>
    /// </summary>
    public static class BauhausPalette
    {
        /// <summary>Ekranın zemini: kum.</summary>
        public static readonly Color Background = Hex(0xEAE2D1);

        /// <summary>Kâğıt: kırık beyaz (Nötr dilim, arayüz paneli, koyu dilimde sembol).</summary>
        public static readonly Color Paper = Hex(0xF8F4EA);

        /// <summary>Mürekkep: sıcak kömür (yan yüz, ray, yazı, Şimşek dilimi).</summary>
        public static readonly Color Ink = Hex(0x2B2926);

        /// <summary>Daire: yumuşak kobalt.</summary>
        public static readonly Color Circle = Hex(0x3F6FA0);

        /// <summary>Üçgen: hardal.</summary>
        public static readonly Color Triangle = Hex(0xE2B23F);

        /// <summary>Kare: yumuşak kırmızı.</summary>
        public static readonly Color Square = Hex(0xCF5A3F);

        /// <summary>Artı: adaçayı yeşili.</summary>
        public static readonly Color Plus = Hex(0x5D9479);

        /// <summary>Gezegenin gövdesi (boş hücreler): koyu arduvaz.</summary>
        public static readonly Color Planet = Hex(0x36404C);

        /// <summary>Boş hücrelerin kenar çizgisi.</summary>
        public static readonly Color Grid = Hex(0x56616E);

        /// <summary>Soluk: zemindeki küçük daireler.</summary>
        public static readonly Color Muted = Hex(0xCFC4AE);

        /// <summary>Vurgu: kırmızının bir ton koyusu (seçim, uyarı).</summary>
        public static readonly Color Accent = Hex(0xB8462E);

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

        /// <summary>Renkleri arayüz malzemesine yazar: mürekkep (panel zemini) kırık beyaz, kâğıt (yazı) kömür.</summary>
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
