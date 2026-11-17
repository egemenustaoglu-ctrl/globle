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
