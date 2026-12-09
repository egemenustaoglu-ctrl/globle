# Küre mi küp mü: kusursuz Kahire beşgeni (2026-12-09)

Ege: "Kahire beşgenleriyle kusursuz kaplanabilen bir gezegen için gezegen yamuk mu olmalı, belli bir boyutta mı, yoksa beşgenleri mi bükelim?"

## Düzeltme

Önceki cevabımda "düz küpte her beşgen bir karenin içinde kalır, hepsi kusursuz olur" dedim. Bu yanlıştı.

Bizim yapımızda, düz bir kare üzerindeki beşgenin iki kenarı aynı doğrunun üstünde kalıyor. Yani beşgen aslında dörtgene benziyor. Gerçek Kahire biçimini alması için kenar noktalarının yana kayması (bükülmesi) gerekiyor. Küpün kenarındaki noktalar kayınca, oradaki beşgenler küpün kenarından katlanıyor.

## Ölçüm

`Tools/SekilLab` her gezegeni üç şekilde kurar, beşgenleri gevşetir ve her hücrenin kusursuz Kahire beşgeninden sapmasını ölçer. Sapma, beş köşenin 10 uzaklığından en büyük göreli farktır; düzlemsellik de buna dahildir. Üç şekil:

- küre,
- yuvarlatılmış küp (|x|⁴ + |y|⁴ + |z|⁴ = 1),
- küp.

Görsel: `Builds/qa/sekil-lab.png`. Satırlar 24 / 96 / 216 / 384 hücre; sütunlar küre / yuvarlatılmış küp / küp. Renkler: nane kusursuz (sapma %2'nin altında), sarı yaklaşık %5, mercan %15.

| Hücre | Küre: kusursuz · ortalama sapma | Yuvarlatılmış küp | Küp |
|---|---|---|---|
| 24 | 0 · %11,7 (hepsi aynı beşgen) | 0 · %7,3 | 0 · %8,5 (dikenli) |
| 96 | 0 · %9,4 | 0 · %4,7 | 24 · %4,5 |
| 216 | 24 · %8,5 | 48 · %4,5 | 96 · %2,7 |
| 384 | 24 · %8,1 | 72 · %4,4 | 216 · %1,9 |

En büyük katlanma (kenar boyuna oranla): küre 0,03–0,06, yuvarlatılmış küp 0,08–0,15, küp 0,22–0,24.

## Sonuç

- **Küre:** Beşgenler hiç katlanmıyor, ama hiçbiri tam Kahire değil. 24 hücrede bütün beşgenler birbirinin aynısı (beşgen yirmi dört yüzlü), yalnızca Kahire'den %12 farklı.
- **Küp:** Yüzlerin ortası kusursuz Kahire oluyor (384 hücrede %56'sı). Kenar ve köşelerde beşgenler katlanıyor ve köşeler dikenli görünüyor. 24 hücrede kusursuz beşgen hiç yok: her beşgen bir küp kenarına değiyor.
- **Yuvarlatılmış küp:** Arada bir yerde. Sapmayı yarıya indiriyor, yüz ortaları nane, köşelerde bozulma toplanıyor.
- **Gezegen büyüdükçe** kusursuz beşgen oranı artıyor. Küçük gezegen (Globle 1) her şekilde en kötü durumda.

Bütün gezegeni kusursuz Kahire beşgeniyle kaplamanın yolu yok: ya köşelerde katlanma ya da her beşgende biraz sapma olacak.

## Karar: her boya kendi şekli (Ege: "her gezegen boyutu için ideal gezegen şeklini uygula")

İkinci tarama (`dotnet run -- tara`) yeni bir ölçü ekledi: **köşe aralığı**. Oyun her karoyu kendi hücresinin düzlemine düz
çizer. Hücre katlandıkça komşu iki karonun ortak köşesi iki ayrı yere düşer ve arada aralık açılır; Ege'nin "beşgenler
cuk otursun" isteğine ters. Şekil köşelendikçe Kahire sapması azalıyor ama köşe aralığı büyüyor:

| Hücre | k = 2 (küre) | k = 2,25 | k = 2,5 | k = 3 |
|---|---|---|---|---|
| 24 | %11,7 · 0,097 | %10,1 · 0,136 | %9,0 · 0,166 | %8,2 · 0,210 |
| 96 | %9,4 · 0,061 | %8,4 · 0,079 | %7,6 · 0,097 | %6,3 · 0,132 |
| 216 | %8,5 · 0,041 | %7,6 · 0,064 | %7,0 · 0,090 | %6,0 · 0,128 |
| 384 | %8,1 · 0,030 | %7,4 · 0,046 | %6,8 · 0,063 | %5,7 · 0,089 |

(ortalama Kahire sapması · köşe aralığı, hücre boyu biriminde)

Kural: köşe aralığı bugünkü Globle 2'nin (96 hücrelik küre, 0,065) üstüne çıkmasın; bu sınırda en köşeli şekil seçilir.

| Seviye | Hücre | Şekil | Kahire sapması (önce → şimdi) |
|---|---|---|---|
| Globle 1 | 18 → **24** | küre (beşgen yirmi dört yüzlü: 24 eş beşgen) | %21,3 → **%11,7** |
| Globle 2 | 96 | küre | %9,4 (aynı) |
| Globle 3 | 216 | k = 2,25 (hafif köşeli) | %8,5 → **%7,6** |
| Globle 4 | 384 | k = 2,5 (biraz daha köşeli) | %8,1 → **%6,8** |

Ege'nin tahmininin tersi çıktı: **küçük gezegen yuvarlak, büyük gezegen köşeli olmalı**. Küçük gezegende her beşgen
gezegenin büyük bir parçasını kaplar, köşelenince çok katlanır. Büyük gezegende beşgenler küçüktür, yüz ortaları
düzleşir.

Boy değişikliği: Globle 1 yine 24 hücre. 18 hücrelik prizma bütün seçeneklerin en bozuğuydu (%21). Destesi 24 karo
(23 boş hücre): her bot gezegeni kaplar.

Daha köşeli şekiller için karoların hücrenin gerçek köşelerine bükülerek çizilmesi gerekir (karo mesh'i düz değil).
Ayrı ve büyük bir iş.

## Hücre sayısı çalışması (Ege: "sapmaları azaltmak için Globle 1, 2, 3 kaçar hücreli olabilir")

Gezegen her zaman bir çok yüzlünün "gyro" dönüşümüdür: her n-gen yüz n beşgen verir. Küp tek seçenek değil.
`dotnet run -- aile 300` 300 hücreye kadar 86 tabanı tarar:
- a×b×c kutular,
- prizmalar ve antiprizmalar,
- yamuk yüzlüler,
- dörtyüzlü, sekizyüzlü, yirmiyüzlü, onikiyüzlü,
- bunların Catmull–Clark ile dörtgenleştirilmiş ve m×m bölünmüş hâlleri.

Hepsi küre üzerinde ölçüldü. `dotnet run -- aday` seçilenleri 12 000 adım gevşetip yeniden ölçer ve çizer:
`Builds/qa/sekil-aday.png`.

Bulgu: her hücre sayısında en az sapmayı en simetrik taban veriyor. Kusursuz Kahire, 4 kenarlı yüzlerden ve 4 yüzün
buluştuğu köşelerden çıkar. Eğriliği taşıyan "kusurlu" köşeler ne kadar eşit dağılırsa o kadar iyi. Bu iki aileyi
öne çıkarıyor:
- küp: 24·n² hücre (24, 96, 216, 384),
- eşkenar dörtgen onikiyüzlü: 48·m² hücre (48, 192).

Uzun kutular (1×1×3 gibi), prizmalar ve antiprizmalar çok daha kötü (%15–45).

| Hücre | En iyi taban | Kahire sapması · köşe aralığı |
|---|---|---|
| 12 | dörtyüzlü (düzgün onikiyüzlü: 12 düzgün beşgen) | %13,1 · 0,012 |
| 18 | üçgen prizma (bugüne kadarki Globle 1) | %19,4 · 0,228 |
| 24 | küp | %11,7 · 0,097 |
| 32 – 40 | kare yamuk yüzlü, 1×1×2 kutu | %14 – 22 |
| **48** | **eşkenar dörtgen onikiyüzlü** | **%10,5 · 0,077** |
| 60 – 88 | onikiyüzlü, kutular | %15 – 20 |
| **96** | **küp 2×2** | **%9,4 · 0,061** |
| 120 – 168 | kutular, prizmalar | %11 – 21 |
| 192 | eşkenar dörtgen onikiyüzlü 2×2 | %8,9 · 0,043 |
| **216** | **küp 3×3** (k = 2,25 ile %7,6 · 0,064) | %8,5 · 0,041 |

Karar:
- **Globle 1: 48 hücre** (eşkenar dörtgen onikiyüzlü). 24 hücrelik küreden hem daha az sapma hem daha küçük köşe aralığı.
  Daha küçük hiçbir seçenek 24'ten iyi değil. 12 hücrelik düzgün onikiyüzlü öğretici için çok küçük.
  Deste 48 karo (47 boş hücre): her bot kaplar. Seviyeler artık 48 → 96 → 216 → 384; her adım yaklaşık iki kat.
- **Globle 2: 96 hücre** kalıyor. 60–130 arasında hiçbir taban %9,4'ün altına inmiyor.
- **Globle 3: 216 hücre** kalıyor (k = 2,25, %7,6). 192 hücrelik eşkenar dörtgen onikiyüzlü %8,9 ile daha kötü.

## Son karar: Globle 1 düzgün onikiyüzlü (Ege, 2026-12-09)

Ege: "ilk gezegeni 12 yüzlüye çevirip öğreticiyi ona göre uyarla, diğerleri iyi".

- **Gezegen:** Globle 1 dörtyüzlünün gyro dönüşümü, yani 12 eş düzgün beşgenden oluşan onikiyüzlü. Beşgenler Kahire'ye
  değil düzgün beşgene doğru gevşetilir. Katlanma ve köşe aralığı sıfır: karolar tam oturur.
- **Seviyeler:** 12 → 96 → 216 → 384 hücre.
- **Deste:** 12 karo; 11 boş hücre olduğu için her oyunda gezegen kaplanır.
- **Öğretici:** Dersler (koy, renk, döndür, çevir, görev) 11 hamleye sığıyor. Görev 4. karoda gelir ve 5 kenarlık kare
  alanla biter. Mevcut öğretici testleri 12 hücrede geçiyor.
- **Bitiş şeridi:** Dersler bitince verilen +5 yedek karo yalnızca deste gezegene yetmiyorsa verilir. Globle 1'de
  yetiyor; şerit "All set! Now fill the whole planet" olur.
