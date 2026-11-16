# Konsey Tutanağı — Organik Altıgen Entegrasyonu (2026-11-16)

Soru: Ege'nin beğendiği "organik altıgen" görünümü oyuna nasıl entegre edilir? Seçenekler: (A) tohum-Voronoi, (B) köşe-titretme. Katılımcılar: Mimar, Görsel Tasarımcı, Şüpheci, Zanaatkâr. Hiçbir dosya değiştirilmedi. Sentez: [../Organik-Altigen-Arastirma.md](../Organik-Altigen-Arastirma.md).

## Oybirliği
- **B.** Dört üye de B'yi seçti; A'da görünen komşuluk kural komşuluğundan ayrışabiliyor (5/7 kenar, sıfır kenar).
- Kurallar (Core/Map, Play) dokunulmaz; şekil bilgisi kurallara sızmaz.
- `organiklik = 0` iken bugünkü çıktı birebir; regresyon testi zorunlu.
- HUD deste önizlemeleri düzenli kalır.
- Hücre boşluğu merkeze ölçekleme değil, kenar normalleri boyunca içe öteleme.

## Üyelerin öne çıkan katkıları
- **Mimar:** Core'da saf C# alan tipi (köşe, merkez, `TryLocate`); Game'de `CellShape`/`CellGeometry`; TileGeometry cephe olarak kalır. Hücre başına mesh, el karosu hover hücresine biçimlenir (LRU). Seçim: aday + 6 komşu üzerinde çokgen testi. En riskli nokta sembol yerleşimi (TileMeshBuilder.cs:176-220) ve parıltının `edgeLine = 1` varsayımı (:362). 5 adımlı artımlı sıra.
- **Görsel Tasarımcı:** R ≈ 40 texel (uzakta ≈ 22). Titreme 0,12R; 2 texel altı "render hatası" gibi okunur. Kavisli kenar ilk sürümde yok. Semboller dilim ağırlık merkezine; hatlar gerçek kenar ortasına (süreklilik kendiliğinden); zigzag her kenara tam sayı diş. Halka = titretilmiş çokgen (sürpriz yok). Sınır: eşit kalınlıkta boşluk. Referans: Unexplored 2'nin mürekkep tavrı; Townscaper'ın gevşetilmiş ızgarası 1-bit'te bulanık okunur.
- **Şüpheci:** Oyun hissi riski yüksek (Dorfromantik'te sınırlar kusursuz). Parça 18'den önce yapılmamalı: 18'in "açık kenar vurgusu" kenar geometrisine bağlı, 13–17 Play denemesi bekliyor. 18b ayrı görsel parça, en fazla iki tur, "Ege beğenmeli" ölçütü. 10 maddelik kabul testi listesi.
- **Zanaatkâr:** Köşe anahtarı `(Owner, Top)` tablosu ve doğrulaması; köşe konumu yalnız anahtardan (çatlak önleme); platformdan bağımsız hash ve altın değer testleri; ~19 test. A'nın köşesi = üç tohumun çevrel merkezi → A ileride aynı altyapıya eklenebilir.

## Ayrışma ve çözüm
- **Seçim:** Zanaatkâr merkezler sabit olduğu için FrontierPicker'a dokunmamayı, Mimar ve Şüpheci çokgen testi önerdi. 0,12R kaymada kenar yakını tıklamalar komşuya düşebilir → **çokgen testi** (ucuz, 7 aday).
- **El karosu:** Zanaatkâr "Regular kalabilir" dedi; Mimar ve Görsel Tasarımcı "biçimlenmeli". Düzenli karo organik boşluğu taşırır/açık bırakır → **biçimlenir**.
- **Açı sıkıştırma (95°–145°):** Görsel Tasarımcı önerdi; j < R/4 analitik dışbükeylik ve 0,12R'de kenar ≥ 0,76R yeterli → yalnızca test olarak, ek düzeltme kodu yok.

## Açık sorular (Ege)
B onaylandı (Ege, 2026-11-16). Açık: zamanlama (18 sonrası 18b önerildi); kavisli kenar kapalı mı.
