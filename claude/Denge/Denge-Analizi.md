# Denge analizi — 2026-11-17

Kaynak: [Denge-Raporu.md](Denge-Raporu.md) (49 senaryo × 3 bot × 1000 oyun = 147 000 oyun, aynı tohumlar, ~7,5 dk). Araç ve ölçülerin tanımı: [README.md](README.md). Ana bot Planlayıcı (her hamlede bütün seçenekleri koyup geri alır; kusursuz, görev ödülü ve görev ilerlemesini önceden görür). Sayılar Planlayıcı'nındır, aksi yazılmadıkça.

## Araştırma (kısa)

- Masa ve dijital oyunlarda denge, farklı beceri seviyelerindeki yapay oyuncularla çok sayıda oyun oynatıp ölçülerek (Monte Carlo) aranır; insan testleri olası davranışların çok küçük bir kısmını kapsar. Burada üç seviye var: Rastgele (alt sınır), Uyumcu (orta), Planlayıcı (iyi oyuncu).
- Şans/beceri ayrımı için aynı desteyle oynayan zayıf ve güçlü botun skor ilişkisine bakıldı (r²): yüksekse sonucu deste belirler.
- "Torba" usulü dağıtım (karıştırılmış, tekrarsız) uzun vadede aynı oranları verip kıtlık ve seriyi azaltır. Bizim karo üreticisinin karşılığı **deste dengesi**: bir oyunda az gelmiş ihtiyaç tipi sonraki karolarda öne alınır.

## Sağlıklı olanlar (değiştirmeye gerek yok)

| Konu | Ölçü | Yorum |
|---|---|---|
| Darboğaz adaleti | Her ihtiyaç oyunların %22–27'sinde en düşük | Dört ihtiyaç eşit önemde; bütün senaryolarda böyle. |
| Şans payı | Rastgele ↔ Planlayıcı skor r² = 0,03 | Sonucu deste değil oyuncu belirliyor. |
| Beceri farkı | Planlayıcı / Rastgele = ×2,9 | Kararlar skoru belirgin değiştiriyor. |
| Büyütme görevi | Başarı %57 | İstenen aralıkta. |
| Hat görevi | Başarı %61 | İstenen aralıkta (hat tabanı 2 kararı doğru çıktı). |
| Anında (bedava) görev | %1'in altında | Büyütme hedefinin karonun kendi bloğunu sayması işe yaradı. |
| Konamayan karo | %0 | Hat kısıtı oyunu kilitlemiyor (sınır hücrelerinin %13'ü hat yüzünden kapalı). |

## Sorunlar

### 1. Kartopu: oyun uzunluğu ve skor kontrolden çıkabiliyor

Görev ödülü (5 karo) ve bayraklar oyunu uzatıyor, uzayan oyun daha çok görev doğuruyor. Planlayıcı oyun başına ~30 karoyu görevlerden, ~10'unu kusursuzdan kazanıyor; başlangıç destesi 40. Sonuç:

- %1'lik en uzun oyunlar destenin ×4,2'si (167 karo, en uzun 200'ü aşıyor) → **D8 KALDI**.
- Skor yayılımı çok geniş (σ/ort. 0,47): %10'luk dilim 31, %90'lık dilim 108.
- Oyunların ~%2'si kartopunu yakalayamayıp erken çöküyor.

Tekli senaryolar: ödül 4 (×3,2) ve ödül 3 (×2,4) uzamayı keser ama skoru da düşürür; görev olasılığını düşürmek beceri farkını azaltır.

### 2. Başlangıç destesi tipleri dengesiz

Bir oyunun 40 karosunda dört ihtiyacın kenar sayıları arasındaki fark ortalamanın **%67'si**; oyun sonunda en yüksek ihtiyaç en düşüğün iki katı. Skor en düşük ihtiyaç olduğu için oyuncu "Kare hiç gelmedi" hissini yaşıyor. **Deste dengesi %50** bu farkı %35'e indiriyor, erken çöküşü %2'den %0,1'e düşürüyor, skoru +5 artırıyor; oranlar uzun vadede aynı (darboğaz adaleti bozulmuyor).

### 3. Enerji görevi çok zor (kural sorunu)

Başarı yalnızca **%20–27**; bütün ayar senaryolarında böyle (Şimşek ağırlığını artırmak %33'e çıkarıyor, o da az). Görevlerin üçte biri grup Şimşek'e bağlanamadan kapandığı için düşüyor, yarısı oyun sonunda açık kalıyor. Planlayıcı her hamlede bütün seçenekleri denediği için bu artık bot sınırlamasıyla açıklanamaz. Ayrıca Enerji görevlerinin ~%15'i enerjili gruba konduğu için kural gereği Büyütme'ye dönüyor.

### 4. Bayrak görevi çok kolay (kural sorunu)

Başarı **%92**: grubu ya da hattı kapatmak kolay, ödül yine 5 karo. Bayrak olasılığını düşürmek (%25) kartopunu azaltır ama bayrağın kendisi kolay kalır.

## Paket önerisi

| Paket | Değişiklik | Skor | Δ | Alt %10 | Uzunluk | Beceri × | Uzama | Çöküş | Geçti/Uyarı/Kaldı |
|---|---|---|---|---|---|---|---|---|---|
| taban | — | 64,4 | — | 31 | 84,9 | 2,91 | ×4,18 | %2,0 | 10/3/1 |
| B | deste 45, deste dengesi %50, ödül 4 | 66,3 | +1,9 | 42 | 79,7 | 2,18 | ×3,09 | %0,1 | 11/3/0 |
| **G (önerilen)** | B + bayrak %25 | 61,5 | −2,8 | 40 | 74,9 | 2,02 | ≤ ×3 | %0,1 | **12/2/0** |
| H | deste 45, deste dengesi %50, bayrak %25 (ödül 5) | 71,9 | +7,5 | 43 | 85,3 | 2,35 | ×3,49 | %0,1 | 10/4/0 |

**Önerim Paket G:** kalan iki uyarı (Enerji zor, bayrak kolay) yalnızca kural değişikliğiyle çözülür. Skor biraz düşer ama kötü oyunlar belirgin iyileşir (alt %10 skoru 31 → 40), kontrolsüz uzama ve erken çöküş biter. Beceri farkı ×2,0 ile hâlâ güçlü (hedef ≥ ×1,6). Daha uzun ve yüksek skorlu bir oyun istenirse Paket H.

## Kural önerileri (Ege'nin kararı; simülasyonda denenmek üzere)

1. **Enerji görevi:** (a) kaldırmak (skor +8; çeşitlilik azalır), (b) yalnızca açık kenarı bir Şimşek kenarına komşu olabilecek gruplara vermek, (c) ödülünü artırmak (zorluğuna denk), ya da (d) enerjilenme yerine "gruba Şimşek kenarı değsin" gibi daha yumuşak bir koşul.
2. **Bayrak:** ödülünü düşürmek (ör. 2 karo) ya da bayrağı yalnızca büyük gruplara vermek.
3. **Kartopu için kural:** görev ödülünü oyun ilerledikçe azaltmak (ör. her 25 karoda −1, en az 2).

Bu öneriler kural değiştirdiği için koda alınmadı; kararlaştırılırsa senaryo anahtarı eklenip aynı araçla ölçülür.

## Ölçülemeyenler

- **Alta gönderme hakkı:** botlar karo hiçbir yere konamıyorsa gönderir; bu pratikte hiç olmuyor. Hakkın etkisi Play denemesiyle değerlendirilmeli.
- **İnsan davranışı:** Planlayıcı tek hamle ileri bakar; uzun plan yapan bir oyuncu Enerji görevini biraz daha sık tamamlayabilir.

## Karar (2026-11-17)

Ege Paket G'yi onayladı; oyunun varsayılanlarına ve GameConfig.asset'e işlendi (kural sürümü 4). Senaryo dosyasının tabanı artık Paket G; eski ayarlar [eski-taban] senaryosunda. Enerji ve bayrak görevi için kural önerileri karar bekliyor.

## Kural denemeleri (2026-11-17, Paket G tabanında)

Kural seçenekleri simülasyon için eklendi; oyunda **kapalı** (`GameConfig.QuestVariant.None`). Senaryo anahtarları: `enerjiKosul`, `enerjiOdul`, `bayrakOdul`, `odulAzalmaAdim`, `odulEnAz`.

| Senaryo | Değişiklik | Skor | Δ | Alt %10 | Beceri × | Enerji başarı | Bayrak başarı | σ/ort. | Geçti/Uyarı/Kaldı |
|---|---|---|---|---|---|---|---|---|---|
| taban (Paket G) | — | 61,5 | — | 40 | 2,02 | %19 | %92 | 0,31 | 12/2/0 |
| enerji-yumusak | Enerji: grubun karosunda herhangi bir Şimşek kenarı yeter | 65,6 | +4,1 | 42 | 2,16 | **%62** | %91 | 0,32 | 13/1/0 |
| enerji-odul-8 | Enerji zor kalır, ödülü 8 | 63,1 | +1,5 | — | 2,07 | %19 | %92 | — | 12/2/0 |
| bayrak-odul-2 | Bayrak ödülü 2 | 58,5 | −3,0 | — | 1,92 | %18 | %92 | — | 12/2/0 |
| odul-azalma-30 | Görev ödülü her 30 karoda −1 (en az 2) | 55,4 | −6,1 | — | 1,82 | %18 | %92 | — | 12/2/0 |
| **kural-paketi-1** | yumuşak Enerji + bayrak ödülü 2 | 62,2 | +0,7 | 41 | 2,05 | **%63** | %91 | **0,30** | 13/1/0 |
| kural-paketi-2 | yumuşak Enerji (ödül 3) + bayrak ödülü 2, olasılık %50 | 61,8 | +0,3 | 41 | 2,03 | %60 | %92 | 0,28 | 13/1/0 |

Bulgular:

- **Yumuşak Enerji koşulu sorunu çözüyor:** başarı %19 → %62 (hedef %30–85), düşen görevler %34 → %22, oyun kontrolsüz uzamıyor (×2,9). Bugünkü koşulun zorluğu, iki Şimşek kenarının ayrıca birbirine bağlanması (aktif Şimşek) gerekmesinden geliyor.
- **Enerji ödülünü artırmak işe yaramıyor:** görev yine çoğunlukla tamamlanmıyor; yalnızca iyi oyunlarda skoru artırıyor.
- **Bayrak doğası gereği kolay** (grubu kapatmak): ödülünü 2'ye indirmek başarısını değiştirmez ama ekonomideki payını küçültür; skor yayılımı en düşük (0,30). Bayrak denetimindeki uyarı bu yüzden kalıyor ve kabul edilebilir: bayrak, küçük bir ek ödül olarak tasarlanmış olur.
- **Azalan ödül gereksiz:** Paket G kartopunu zaten çözmüştü; azalan ödül beceri farkını ×1,8'e düşürüyor.

**Önerim kural-paketi-1:** Enerji görevi "grubun bir karosunda Şimşek kenarı olsun" olur (aktif Şimşek gerekmez), bayrak görevinin ödülü 2 karo olur. Skor neredeyse aynı (+0,7), Enerji görevi oynanabilir hale gelir, oyun biraz daha tutarlı olur. Bu bir kural değişikliğidir (kural sürümü 5, GDD bölüm 10); arayüzde Enerji görevinin ilerleme göstergesi de yeni koşula uyarlanmalı.

**Karar (2026-11-17):** Ege kural paketi 1'i onayladı; oyunun varsayılanı oldu (GameConfig.DefaultQuestVariant, GameConfig.asset: flagReward 2, softEnergy açık), kural sürümü 5. Senaryo tabanı artık bu; önceki kurallar [kural-4] ve [eski-taban] senaryolarında.

## Seviye akışı (2026-11-17)

Harita sonsuz ve sabit seviye yok; her oyun tohumlu bir desteyle başlıyor. Bu yüzden "seviye tasarımı" burada **oyunun akışı**: açılıştaki seçenekler, zorluğun evrelere göre artışı, ödül temposu ve tohumların adaleti. Simülasyona evre ölçüleri eklendi (her senaryoda evre tablosu) ve **D12 zorluk eğrisi** denetimi.

Taban (kural sürümü 5), Planlayıcı:

| Evre | Ulaşan oyun | Seçenek / hamle | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|
| Açılış 1–10 | %100 | 63 | 4,9 | 2,0 | 71/82/64/99 |
| Erken 11–25 | %100 | 106 | 8,1 | 4,6 | 66/77/64/96 |
| Orta 26–50 | %100 | 150 | 8,6 | 4,4 | 55/52/63/88 |
| Geç 51–80 | %98 | 193 | 9,1 | 4,3 | 46/**21**/57/87 |
| Uzun 81+ | %34 | 235 | 9,8 | 3,6 | 42/—/65/93 |

- **Açılış sağlıklı:** hamle başına 63 seçenek; hiçbir tohumda açılış kilitlenmiyor. Skor temposu ilk 10 hamlede yarım (az karo, en düşük ihtiyaç yavaş yükselir); doğal.
- **Hat görevi geç oyunda duvara çarpıyor:** başarı %82 → %21. Nedeni hat tabanının her 40 karoda +1 artması; geç oyunda hedef "kendi hattını 3–4 karo uzat" olur ve açık hat ucu azdır.
- **Büyütme kademeli zorlaşıyor** (%71 → %46): hedef en büyük açık gruba göre büyüdüğü için doğal; taban artışını yavaşlatmak eğriyi biraz yumuşatıyor.
- **Enerji ve bayrak evreden bağımsız** (yumuşak Enerji koşulu sonrası).
- **Tohum adaleti:** oyunların %3'ü belirgin zor tohum (skor ortancanın %60'ının altı); zorluğun bir kısmı iki iyi botta ortak (Uyumcu ↔ Planlayıcı r² 0,21). Kabul edilebilir.

Eğri senaryoları (geç oyunda doğan görev başarısı B / H; genel skor):

| Senaryo | Değişiklik | Geç B | Geç H | Açılış H | Skor | Δ |
|---|---|---|---|---|---|---|
| taban | — | %46 | %21 | %82 | 62,2 | — |
| egri-hat-adim-80 | Hat tabanı her 80 karoda +1 | %46 | %52 | %83 | 62,7 | +0,4 |
| egri-hat-taban-1-adim-40 | Hat tabanı 1 | %47 | %57 | **%99** (fazla kolay) | 63,8 | +1,6 |
| egri-buyutme-adim-40 | Büyütme tabanı her 40 karoda +1 | %48 | %27 | %82 | 63,1 | +0,9 |
| **egri-paket-2** | Hat her 80 + Büyütme her 40 karoda +1 | %49 | %52 | %83 | 63,5 | +1,3 |

**Önerim egri-paket-2:** Hat görevi tabanı her 80 karoda, Büyütme tabanı her 40 karoda +1 artsın. Açılış ve erken oyun aynı kalır; geç oyunda Hat görevi duvar olmaktan çıkar (%21 → %52), Büyütme biraz yumuşar. Bu bir ayar değişikliğidir (kural değil); kabul edilirse kural sürümü 6 (rekorlar ayrı).

**Karar (2026-11-17):** Ege eğri paketini onayladı; oyunun varsayılanı oldu (GameConfig, GameConfig.asset), kural sürümü 6. Önceki ayarlar [kural-5] senaryosunda.

## Seviye akışı ve şanslı beşgen (2026-11-29)

Ege: "gameplay ve balance üstüne geliştirme yap"; ardından "lucky pentagon diye bir şey ekle, kesiştiği her beşgene uyumlu
sayılsın". Lab: 400–500 oyun, Uyumcu (ortalama oyuncu) / Planlayıcı (iyi oyuncu); ölçü gezegeni tamamen kaplama (sonraki
seviye yalnızca bununla açılır).

**Bulgu (şanslı beşgen öncesi):** Globle 1'den 2'ye uçurum. Kaplama Globle 1 %77 / %84, Globle 2 %22 / %36, Globle 3
%18 / %32. Büyütme görevlerinin yarısından çoğu alan hedefe varmadan kapandığı için düşüyor (%50–60).

**Şanslı beşgen** (kural sürümü 14): destenin her 12. karosu (ödül karoları dahil) beş kenarı "şanslı" karo; değdiği her
kenarla uyar (Hat dahil), renk alanına katılmaz, görev taşımaz. Gökkuşağı dilimler, ortada yıldız; ilk gelişte ipucu.

| Seviye | Şanslısız | Her 12. karo | Her 8. | Her 16. |
|---|---|---|---|---|
| Globle 1 (deste 20) | %77 / %84 | **%85 / %90** | | |
| Globle 2 (deste 48) | %22 / %36 | **%37 / %52** | %41 / %57 | %29 / %47 |
| Globle 3 (deste 108) | %19 / %33 | %46 / %54 | | |
| Globle 3 (deste 100) | | **≈%29 / %36** (98: %25 / %31; 104: %37 / %46) | | |

Karar: her 12. karo; Globle 3 destesi 100 (`LevelProgress.ThirdPlanetDeck`), yoksa Globle 3 Globle 2'den kolay oluyordu.
Eğri: Globle 1 kolay, Globle 2 eskisinden ~15 puan kolay (uçurum yumuşadı), Globle 3 eski Globle 2 zorluğunda.

Açık noktalar (Ege'ye):
1. Şanslı beşgen bir görev alanının açık kenarına konursa alanı kapatır, görev düşebilir (Uyumcu'da Büyütme başarısı %34 →
   %29). Seçenek: şanslı kenar değdiği alanlara katılsın (alanı büyütür); grup kuralında değişiklik ister.
2. Globle 2 önceki karardan (%22 / %36) kolay. Eski zorluk istenirse deste ~44.
3. Büyütme tabanı 4 → 3: görev düşmesi azalır, kaplama +7 / +11 puan (Globle 2, şanslısız ölçüldü).
### Şanslı beşgen alanlara katılıyor (2026-11-29, Ege: "Yes, join patches")

Şanslı karo konduğu anda değdiği her renk kenarının tipini alır, kalan kenarları en çok değdiği rengi (`ElementGroups.ResolveLucky`).
Görev alanını kapatmak yerine büyütür ve açık tutar. Büyütme başarısı geri geldi (Uyumcu %29 → %35, Planlayıcı %39 → %47) ama
gezegenler kolaylaştı (Globle 2 %50 / %71, Globle 3 deste 100: %42 / %67). Desteler yeniden ayarlandı:

| Seviye | Deste | Kaplama Uyumcu / Planlayıcı | Denenenler |
|---|---|---|---|
| Globle 1 | 20 (aynı) | %86 / %95 | 18: %69 / %83 (ilk gezegen için zor) |
| Globle 2 | **45** (`DeckSharePercent` %47) | **%38 / %62** | 48: %50 / %71; 42: %28 / %51 |
| Globle 3 | **94** (`ThirdPlanetDeck`) | **%30 / %53** | 88: %17 / %38 |

Eğri: Globle 1 kolay, Globle 2 şanslı beşgen öncesinden (%22 / %36) yumuşak (uçurum azaldı), Globle 3 Globle 2'den biraz zor.
### Genel kontrol (2026-11-29, şanslı beşgen rastgele yerde)

Ege: "şanslı beşgenin yeri de mantıklı bir randomize'de olsun; genel denge için baştan bir kontrol daha yap". Şanslı karo artık
her 12 karoluk dilimde bir tane, dilimin orta yarısında (4.–9. karo) tohuma göre rastgele (`TileDeck.IsLuckyIndex`; art arda
gelmez, en çok ~1,5 dilim beklenir, deste üreteci kaymaz). Lab: 3 seviye × 3 bot × 800 oyun, tohum 5000–5799.

| Seviye | Deste | Kaplama Rastgele / Uyumcu / Planlayıcı | Denetim (geçti/uyarı/kaldı) |
|---|---|---|---|
| Globle 1 | 20 → **18** | %19 / %77 / %88 (20'de %26 / %95 / %98) | 11/0/0 |
| Globle 2 | 45 | %0 / %32 / %61 | 11/2/0 |
| Globle 3 | 94 | %0 / %28 / %50 | 13/0/0 |

İlk şanslı karo artık 12. değil 4.–9. karoda geldiği için küçük gezegen (20 karo) çoğu oyunda iki şanslı karo alıyor ve neredeyse
hep kaplanıyordu; deste 18 eski karardaki zorluğu (Uyumcu %78, Planlayıcı %85) geri getirdi.

Sağlıklı: darboğaz adaleti (her ihtiyaç %20–%30), beceri farkı (×2,2–×5,5), şans payı (r² ≤ 0,06), Büyütme görevi başarısı
%47–%49, anında görev %1'in altında, konamayan karo ~%0, Hat kısıtı %11.

Uyarılar (Globle 2):
- **D7 erken çöküş %3,8** (hedef ≤ %2): gezegeni kaplayan oyunlar ×1,5 bonus aldığı için ortanca yükseliyor; kaplayamayan oyunlar
  "çökmüş" sayılıyor. Gerçek bir çöküş değil, bonusun iki tepeli dağılımı.
- **D12 geç oyunda Hat görevi %29** (hedef ≥ %35, 190 örnek): Globle 2'nin sonunda Line'ları uzatmak zor. Globle 3'te %57.
  Seçenek: geç oyunda Hat görevi hedefi daha yavaş artsın (`hatGorevAdim`).
### Line görevleri ve son ayar (2026-11-29)

Ege: geç oyunda Line görevleri kolaylaşsın. Sebep: şanslı karo Line ucuna konunca Line'ı kapatıyordu (renk alanlarında olduğu
gibi). Artık şanslı karo değdiği Line'a da katılır ve boşa bakan kenarlarından sürer (`CellMap.EffectiveTile`, gruplar ve
hatlar aynı çözümü kullanır). Globle 2: geç oyunda Hat görevi %29 → **%42** (D12 geçti), bütün Hat görevleri %40 → %54; hedefin
daha yavaş büyümesi (hatGorevAdim 160 ya da sabit) fark yaratmadı (Globle 2 oyunları 80 karoyu nadiren geçer), değiştirilmedi.

Globle 1 destesi 19: 18 karoda oyunların %5,4'ü çok düşük skorla bitiyordu (D7 kaldı); 19'da Uyumcu %86, Planlayıcı %95, çöküş %1,4.

Son eğri (Uyumcu / Planlayıcı kaplama): Globle 1 (19) %86 / %95 · Globle 2 (45) %35 / %62 · Globle 3 (94) %24 / %47.
## Şanslı beşgen kaldırıldı (2026-12-01, Ege: "joker karoyu kaldır")

Yukarıdaki şanslı beşgen bölümleri artık yalnızca geçmiştir. Kural sürümü 15; kod şanslı beşgenden önceki haline döndü,
tutorial'da ve ipuçlarında izi yok. Desteler jokersiz yeniden ölçüldü (lab, 400 oyun, tohum 5000; Uyumcu / Planlayıcı kaplama).
Hedef, jokerli oyunda kabul edilen eğriydi (%86/%95 · %35/%62 · %24/%47):

| Seviye | Deste | Kaplama | Denenenler |
|---|---|---|---|
| Globle 1 | **21** | %87 / %93 | 20: %76/%87 · 22: %97/%98 |
| Globle 2 | **54** | %35 / %53 | 48: %17/%35 · 52: %27/%47 · 56: %40/%62 |
| Globle 3 | **114** | %27 / %42 | 110: %19/%34 · 118: %34/%52 |

Açık kalan: Globle 2'de D7 (çok düşük skorlu oyun) %7 ile **kaldı** (hedef ≤ %2; 48 ve 52 karoda kalmıyor), D10 uyarı. Ortancanın
gezegeni kaplayan oyunlara (×1,5 bonus) kaymasından olduğu düşünülüyor, ayrıca ölçülmedi.