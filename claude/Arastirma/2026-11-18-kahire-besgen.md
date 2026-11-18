# Ar-Ge — Altıgen yerine Kahire beşgen döşemesi

Tarih: 2026-11-18. Ege'nin isteği: "altıgenler yerine kahire beşgenleri kullansak nasıl olur? araştırma yap ama daha uygulamaya geçme."

Bu belge yalnızca araştırmadır. Oyunda hiçbir şey değişmedi. Sayılar aşağıdaki kaynaklardan ve kendi hesap betiğimden (Ek) gelir.

## 1. Özet

- **Yapılabilir, ama küçük bir değişiklik değil.** Izgara oyunun her katmanına işlemiş durumda: çekirdek kurallar, gruplar, hatlar, görevler, mesh'ler, organik kenarlar, denge laboratuvarı ve 446 testin çoğu. Kabaca projenin yarısı yeniden yazılır, denge sıfırdan ayarlanır.
- **En büyük kazanç kimlik.** Kahire döşemesi sepet örgüsü gibi görünür. Bildiğim hiçbir karo yerleştirme video oyunu bunu kullanmıyor; tek örnek bir masa oyunu (Cairo Corridor). Ek bir tema bağı da var: geleneksel anlatıya göre Kahire (el-Kāhire) adını şehir kurulurken doğan Mars'tan, "el-Necm el-Kāhir"den alır. Bu bir rivayet, belgelenmiş bir bilgi değil.
- **En büyük risk döndürme.** Beşgenin dönme simetrisi yok. "Döndür" tuşu karoyu görsel olarak çeviremez; yalnızca kenarların içeriğini sırayla bir kenar kaydırır. Oyunun çekirdek hareketi (sağ tık, döndür, uydur) bugünkü kadar sezgisel olmayabilir.
- **İkinci risk hatlar.** Beşgende karşılıklı kenar yok. Düz ray olamaz; her ray karo içinde kırılır.
- **Önerim:** Doğrudan geçiş yerine önce ucuz bir prototip turu (bölüm 8). DengeLab'de Kahire benzetimi, 1-bit stilde durağan bir görsel ve bir döndürme deneyi. Karar ondan sonra.

## 2. Kahire döşemesi nedir

- Eş (birbirinin aynı) dışbükey beşgenlerle düzlemi boşluksuz kaplar. Düzgün beşgen düzlemi kaplayamaz; Kahire beşgeni düzgün değildir.
- En düzgün biçimi kar kare döşemesinin (snub square, 3.3.4.3.4) dualidir. Kenarlar: 4 uzun (1) ve 1 kısa (√3−1 ≈ 0,732). Açılar: 120°, 120°, 90°, 120°, 90°. Bu biçim, eşit alanlı beşgen döşemeleri arasında çevresi en kısa olanıdır.
- Bir de eşkenar biçimi var: beş kenar eşit, açılar eşit değil. Kısa kenar sorunu kalmaz (bölüm 5.1).
- Kenarların birleşimi, birbirine dik iki altıgen döşemenin üst üste konmuş hâlidir. Yani her beşgen çifti bir altıgen oluşturur; altıgen bilgimizin bir kısmı taşınabilir.
- Köşeler iki türlü: 3 karonun buluştuğu köşeler ve 4 karonun (dört 90° açının) buluştuğu köşeler. Altıgende hepsi 3'lüdür.
- Kenardan kenara oturur; her kenar tam bir komşuyla paylaşılır. Her karonun **5 komşusu** var (altıgende 6).
- Karolar **4 yönelimde** durur (0°, 90°, 180°, 270°). Ayna görüntüsü gerekmez.

## 3. Kendi hesaplarım (doğrulanmış)

Betik kar kare duali biçimini kurup 4374 karoluk bir döşeme üretti. Sonuç Wikipedia'daki koordinasyon dizisiyle birebir tuttu, kurgu doğru.

| | Kahire | Altıgen |
|---|---|---|
| Komşu sayısı | 5 | 6 |
| Merkezden 1, 2, 3, 4… adımdaki karo | 5, 11, 16, 21, 27, 32, 37, 43 | 6, 12, 18, 24, 30, 36, 42, 48 |
| Köşe türleri | 3'lü ve 4'lü (yaklaşık yarı yarıya) | hepsi 3'lü |
| Karo yönelimi | 4 | 1 |

**Karşı kenar kuralı (önemli ve iyi haber).** Kenarları 0 (kısa taban), 1, 2, 3, 4 diye numaralarsak, komşunun bize bakan kenarı yönelimden bağımsız sabit bir tablodur:

| Bizim kenar | 0 | 1 | 2 | 3 | 4 |
|---|---|---|---|---|---|
| Komşunun kenarı | 0 | 2 | 1 | 4 | 3 |

Altıgendeki `Opposite(d) = d+3` yerine bu tablo geçer. Komşunun hangi hücre ve hangi yönelimde olduğu ise yönelime göre değişir (4×5'lik sabit tablo).

**Dilim ve sembol odası** (eşit alanlı düzgün altıgene göre; sembol odası = merkezden kenara uzanan üçgenin iç teğet çemberi):

| Dilim | Kenar | Alan payı | Sembol odası |
|---|---|---|---|
| 0 | kısa taban | %15 | altıgenin %95'i |
| 1 ve 4 | uzun | %21 | %109 |
| 2 ve 3 | uzun (90° köşeli) | %21,5 | %111 |

Altıgende her dilim %16,7'dir. Beşgende dilimler biraz daha büyük, ama biri (kısa kenar) ötekilerden küçük. Kenar başına sembol sistemi çalışır; kısa kenarın sembolü biraz küçük kalır.

**Büyüme benzetimi** (her biri 40 tekrar; "kompakt" = her hamlede en çok dolu komşulu sınır hücresi, iyi oyuncuya benzer):

| | Kahire | Altıgen |
|---|---|---|
| Kompakt, 90 karo: konulan hücrede ortalama dolu komşu | 2,21 | 2,65 |
| Kompakt, 90 karo: 3 dolu komşulu hamle oranı | %23 | %66 |
| Rastgele, 150 karo: ortalama dolu komşu | 1,92 | 2,20 |
| Rastgele, 150 karo: tamamen çevrili hücreye konuş | %4 | %3 |
| Sınır (konulabilir hücre) sayısı, 150 karo | 48–85 | 46–102 |

Anlamı: Kahire'de her hamle daha az komşuya dokunur. Uydurma daha kolay ama hamleler daha az "kenetlenmiş" hissettirir. "Match 3/3" gibi anlar azalır, "Match 2/2" çoğalır.

**Kusursuz olasılığı.** Kusursuz, hücrenin bütün komşuları dolu ve hepsi uyuyorsa olur. Kenar başına uyma olasılığı q ise olasılık q^5'tir (altıgende q^6). q = 0,5 iken %3,1'e karşı %1,6, yani yaklaşık iki kat daha sık. Kusursuz ödülü ve deste uzunluğu yeniden ayarlanmalı.

## 4. Oynanışa etkisi

1. **Döndürme (en büyük UX sorusu).** Altıgende karo 60° döner ve aynı şekle oturur. Beşgende böyle bir dönüş yok. Seçenekler:
   - (a) **Kenar kaydırma:** içerik beş kenar etrafında bir adım kayar, şekil yerinde kalır. Semboller kenar boyunca kayarak canlandırılabilir. 5 durum. Kısa kenar yüzünden kar kare biçiminde garip durur; eşkenar biçimde daha doğal.
   - (b) **90° döndürme:** karo gerçekten döner ama yalnızca 4 yönelim var. Karo hücrenin yönelimine uymak zorunda olduğundan döndürmenin bir anlamı kalmaz: hücre yönelimi zaten belirler. Elle döndürme yerine (a) gerekir.
   - (c) **Ayna da serbest:** 10 durum (kaydırma × ayna). Daha çok seçenek ama oyuncu için karmaşık.

   Öneri (a). Ama mutlaka bir kâğıt ya da prototip testi gerekiyor.
2. **Elin hücreye göre biçim değiştirmesi.** İmleç bir hücreden ötekine geçerken hücrenin yönelimi 90° değişebilir. Eldeki karo da o yönelime "oturmalı". Bu imleç altında karonun zıplaması demek; kısa bir dönüş animasyonuyla yumuşatılabilir.
3. **Hatlar.** Karşılıklı kenar olmadığından düz ray yok; her ray göbekte kırılır. Uzun hatlar zikzak çizer. Görsel olarak ilginç olabilir (örgü), ama "hat uzat" görevlerinin okunması zorlaşır.
4. **Gruplar ve bloklar.** Bloklar (bir karoda bitişik aynı tip kenarlar) 5'li çember üzerinde aynı mantıkla çalışır. Bir karonun taşıyabileceği tip sayısı azalır: 4 ihtiyaç + Şimşek + Hat + Nötr yedi tür, beş kenara sığar mı? Destedeki karışım yeniden kurulmalı.
5. **Görevler.** Grow, Close, Power, Rail tanımları ızgaradan bağımsız; kurallar kalır, sayılar (taban, eğri, ödül) yeniden ayarlanır.
6. **Kusursuz ve deste.** Kusursuz yaklaşık iki kat sık. Ödül ya da deste boyu yeniden ayarlanmalı, yoksa oyunlar uzar.
7. **Okunabilirlik.** 4 yönelim, her karonun "üstü" farklı yöne bakıyor demek. Semboller dünyaya göre dik kaldığı için okunur; ama karonun sınırları ve dilimleri her hücrede farklı açıda. Uzaktan "örgü" deseni baskın olabilir. Bunu ancak görsel prototip söyler.

## 5. Görsel ve teknik etki

1. **Hangi beşgen?** İki aday:
   - **Kar kare duali:** en düzgün ve en güzel biçim; kısa kenarı var. Kenar başına sembol sistemi kısa kenarda küçük kalır.
   - **Eşkenar Kahire:** beş kenar eşit, kaydırma döndürmesi daha doğal görünür; açılar düzensiz.

   Prototipte ikisi de denenmeli.
2. **Organik kenarlar** (Organik-1/2/3) altıgen köşe alanına göre kurulu (`OrganicHexField`, `CellShape`). Kahire'de ya yeniden yazılır ya da bırakılır. Kahire zaten düzensiz göründüğü için organik bükümden vazgeçmek mantıklı olabilir.
3. **Hücre seçimi.** Altıgende fare noktası eksenel koordinata yuvarlanır. Kahire'de önce altta yatan kare kafes hücresi bulunur, sonra içindeki 4 beşgenden hangisinde olduğu (nokta-çokgen testi) seçilir. Ucuz, ama yeni kod.
4. **Koordinat.** Önerilen adres: (x, y, k). (x, y) kare kafes hücresi, k ∈ {0,1,2,3} o hücredeki 4 beşgenden biri (aynı zamanda yönelimi). Komşuluk sabit bir 4×5 tablo: (Δx, Δy, k', karşı kenar). Literatürde de bu tür bir adresleme var (Kardos ve ark., "Distance on the Cairo pattern", 2021). Unity için hazır kütüphane de var (Sylves `CairoGrid`), ama projeyi bir pakete bağlamaya gerek yok; tablo küçük.
5. **Mesh ve görünüm.** `TileMeshBuilder` (6 dilim, `SliceCount`), `OverlayMeshBuilder` (halka, ışıldama, enerji zikzağı), kenar başına sembol, dilim ayırıcıları ve hat çizimi 5 kenara ve 4 yönelime göre yeniden yazılır. Shader değişmez.

## 6. Koddaki altıgen bağı (ölçüldü)

| İz | Geçiş | Dosya |
|---|---|---|
| `HexCoord` | 631 | 50 |
| `HexDirection` | 136 | 26 |
| `HexDirections.Count` | 75 | 19 |
| `CellShape` (organik) | 130 | 9 |
| `SliceCount` | 49 | 5 |
| `HexLayout` | 38 | 11 |
| `Opposite(` | 15 | 10 |
| "6" sabiti (çoğu kenar sayısı) | 267 | 44 |

Etkilenen alanlar (satır sayısı):

| Alan | Satır |
|---|---|
| Core/Hex | 589 |
| Core/Tiles | 236 |
| Core/Map (gruplar, hat ağı, harita) | 1.092 |
| Core/Play (oturum, görevler, deste, skor) | 2.596 |
| Core/Sim (DengeLab) | 1.621 |
| Game/View | 3.149 |
| Game/Play | 4.634 |
| Testler | 9.338 |

`Tile` 6 kenarı 18 bite paketliyor; `TileText` "TTTNNN" gibi 6 harfli dizgiler kullanıyor ve testlerin büyük çoğunluğu bunlarla yazılı.

Kabaca iş: çekirdeğin yarıdan fazlası, görünümün çoğu ve testlerin çoğu elden geçer. Bugünkü parça hızımızla 4–6 parça, artı tam bir denge turu (DengeLab'de bütün senaryolar, Paket G'den bugüne kadar olanların yeniden ayarı).

## 7. Yol seçenekleri

| Yol | Ne | Artı | Eksi |
|---|---|---|---|
| A. Tam geçiş | Altıgen kalkar, her şey Kahire | Tek kod yolu | En riskli; geri dönüş zor |
| B. Izgara soyutlaması | `IGrid` arayüzü (hücre, kenar sayısı, komşu, karşı kenar, düzen); altıgen ve Kahire iki uygulama | İkisi yan yana denenir, denge kıyaslanır, geri dönüş kolay | Önce soyutlama işi (yaklaşık 1–2 parça) |
| C. Önce prototip (önerilen) | Oyuna dokunmadan: DengeLab'e Kahire grafiği, 1-bit stilde durağan görsel, döndürme deneyi | Ucuz (yaklaşık 1 parça), karar veriye dayanır | Henüz oynanabilir değil |

Önerim: önce **C**. Sonuç iyiyse **B** ile geçiş; A'ya hiç gitmeden, altıgen bir süre seçenek olarak kalır.

## 8. Önerilen prototip turu (onay gelirse)

1. **DengeLab Kahire modu.** Bot oyuncuyu 5 komşulu grafikte oynat (bu belgedeki hesap betiği bunun çekirdeği). Ölç: skor, oyun uzunluğu, kusursuz sıklığı, görev tamamlanma, darboğaz dağılımı. Altıgenle aynı senaryolar.
2. **Görsel mock.** Editörde, oyuna bağlanmadan, Kahire karolarını bugünkü siyah-beyaz stille (kenar başına sembol, dilim ayırıcıları, siyah yan yüz) çizen bir QA görüntüsü. En yakın, varsayılan ve en uzak zoom. Kar kare ve eşkenar biçim yan yana.
3. **Döndürme deneyi.** Tek bir karonun kenar kaydırmalı döndürmesini (semboller kenar boyunca kayarak) gösteren küçük bir canlandırma ya da kâğıt testi. Ege "bu döndürme gibi hissettiriyor mu?" sorusuna cevap verir.
4. **Karar toplantısı.** Konsey (Mimar, Oyuncu Savunucusu, Şüpheci) üç sonucu birlikte değerlendirir.

## 9. Ege'nin vermesi gereken kararlar

1. Prototip turuna (bölüm 8) geçelim mi?
2. Döndürme için kenar kaydırma (a) kabul edilebilir mi, yoksa görsel dönüş şart mı? Şartsa Kahire uygun değil.
3. Düz ray olmaması (hatların zikzak çizmesi) kabul mü?
4. Organik bükümden vazgeçmek kabul mü?
5. Biçim tercihi: kar kare duali (en güzel, kısa kenarlı) mi, eşkenar (döndürmesi doğal) mi? Prototip görüntüsünden sonra.

## Kaynaklar

- [Cairo pentagonal tiling — Wikipedia](https://en.wikipedia.org/wiki/Cairo_pentagonal_tiling): açılar, kenar oranı, kar kare duali, iki altıgen döşemenin üst üste binmesi, koordinasyon dizisi, eşkenar biçim.
- [Perimeter-minimizing tilings by convex and non-convex pentagons (arXiv 1305.3587)](https://arxiv.org/pdf/1305.3587): köşe dereceleri, kenardan kenara oturma.
- [Isoperimetric pentagonal tilings (arXiv 1111.6161)](https://arxiv.org/pdf/1111.6161): en kısa çevre özelliği.
- [Distance on the Cairo pattern (Pattern Recognition Letters, 2021)](https://ui.adsabs.harvard.edu/abs/2021PaReL.145..141K): Kahire hücreleri için koordinat sistemi, 4 yönelim.
- [Sylves CairoGrid](https://boristhebrave.com/docs/sylves/1/api/Sylves.CairoGrid.html): Unity için hazır Kahire ızgarası (kullanmamız gerekmiyor).
- [Cairo Corridor — Board Game Arena](https://en.boardgamearena.com/gamepanel?game=cairocorridor), [kural kitabı](https://rulespal.com/cairo-corridor/rulebook): Kahire döşemesinde oynanan masa oyunu (72 beşgen, yol kurma).
- [Game of Life on Cairo tiling](https://matejker.github.io/game-of-life/): köşe komşuları da sayılınca 7 komşu.
- [Cairo — New World Encyclopedia](https://www.newworldencyclopedia.org/entry/Cairo), [Cairo In Lines — Kahire valiliği](https://cairo.gov.eg/en/about-governorate/cairo-in-lines/): adın Mars ("el-Necm el-Kāhir") rivayeti; valilik birden çok anlatı olduğunu söylüyor.

## Ek: hesap betiği

[claude/Arastirma/kahire-hesap/Program.cs](kahire-hesap/Program.cs) — çalıştırmak için: `dotnet run --project claude/Arastirma/kahire-hesap -c Release`. Unity derlemez (Assets dışında). Kar kare duali beşgeni kurar; izometrilerle 4374 karoluk döşeme üretir; koordinasyon dizisini, yönelimleri, karşı kenar tablosunu, köşe derecelerini, dilim ölçülerini ve büyüme benzetimini hesaplar. Prototip turunda DengeLab'e taşınabilir.
