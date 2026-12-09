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
