# Küre prototipi: Kahire beşgenleriyle kaplı gezegen

Tarih: 2026-11-19. Ege'nin isteği: "bir küre düşün, bu beşgenler aslında o kürenin dışını kaplıyorlar. Yani toplam konabilecek beşgen sayısının bir sınırı var, küreyi tamamen kaplayana kadar olabildiğince görev yapıp skor kazanmaya çalışacağız. Önce bir prototip deneyelim."

Oyunun kodu değişmedi. Bu turda üç şey yapıldı:
- küre ızgarası hesabı;
- bot benzetimi;
- tarayıcıda oynanabilir bir gezegen.

## 1. Geometri: küre üzerinde Kahire

Düzlemdeki Kahire döşemesi kare ızgaranın "gyro" dönüşümüdür. Her kare dört beşgene ayrılır; bizim `CellCoord(X, Y, K)` içindeki dört yönelim de bunlardır. Aynı dönüşüm, yüzleri N×N kareye bölünmüş bir küpe uygulanınca küreyi kaplar.

Hesap: [kure-hesap/Sphere.cs](kure-hesap/Sphere.cs).
- **Hücre sayısı** 24·N²: N=1 → 24 (beşgen ikositetrahedron), N=2 → 96, N=3 → 216, N=4 → 384.
- **Bütün hücreler beşgen.** Her birinin beş komşusu var, kenarsız ya da sınır hücre yok.
- **Karşı kenar tablosu** oyundakiyle aynı (0↔0, 1↔2, 3↔4), istisnasız. Uyum, kusursuz ve döndürme kuralları değişmeden taşınır.
- **Köşeler:** 4 hücrenin buluştuğu köşeler oyundaki gibi. Küpün 8 köşesinde 4 yerine 3 hücre buluşuyor; kürenin eğriliği bu 8 noktada toplanıyor.
- **Biçim:** konumlar küpten küreye bükülüp gevşetildi.

| | 96 | 216 | 384 |
|---|---|---|---|
| Açı sapması, ortalama / en kötü | 8,0° / 28,5° | 6,5° / 29,4° | 5,9° / 29,7° |
| Taban/uzun kenar oranı (düzlemde 0,732) | 0,748 | 0,740 | 0,737 |
| En küçük / en büyük hücre alanı | 0,85 | 0,78 | 0,74 |

En kötü açılar küpün köşelerindeki üç hücrede. Gözle fark edilmiyor.

## 2. Bot benzetimi

Hesap: [kure-hesap/SphereSim.cs](kure-hesap/SphereSim.cs), tam çıktı: [kure-hesap-cikti.txt](kure-hesap-cikti.txt). Satır başına 500 oyun.

Kurallar Kahire prototipindeki sade kopya: oyunun karo üretimi, uyum, hat kısıtı, gruplar, Şimşek ×2, skor en zayıf ihtiyaç, kusursuz +1 karo. Bunlara sade bir büyüme görevi eklendi:
- konan karoda %20 olasılıkla görev gelir: "bu grup bugünkü boyunun 5 fazlasına ulaşsın";
- ödül desteli kipte +4 karo, destesiz kipte +4 puan.

Oyun deste bitince ya da gezegen dolunca biter.

Bu tablodaki bütün kipler "delik serbest" kuralıyla: beş komşusu dolu delikte hat kuralı aranmaz.

| Gezegen | Kip | Skor | Konan karo | Gezegen doldu | Kalan boş hücre | Görev biten |
|---|---|---|---|---|---|---|
| 96 | deste 45 | 46,0 | 68,9 | %3 | 26,1 | 4,3 |
| 96 | deste 65 | 61,8 | 90,3 | %31 | 4,7 | 5,5 |
| 96 | deste 75 | 63,9 | 93,3 | %53 | 1,7 | 5,6 |
| 96 | destesiz | 87,4 | 94,5 | %84 | 0,5 | 5,7 |
| 216 | deste 45 (bugünkü ayar; delik kuralı yok, gezegen dolmadığı için fark etmez) | 50,1 | 73,6 | %0 | 141 | 5,2 |
| 216 | deste 140 | 160,7 | 212,3 | %51 | 2,7 | 15,0 |
| 216 | destesiz | 222,4 | 214,4 | %82 | 0,6 | 15,1 |

Okuma:
1. **Bugünkü deste (45) gezegeni hiç bitirmiyor.** Bir oyunda 68–74 karo konuyor. 96'lık gezegenin yaklaşık %70'i kaplanıyor. 216 ve 384'te gezegen sınırı oyuna hiç dokunmuyor, çünkü oyun gezegenin üçte birinde bitiyor. "Gezegeni bitirmek" bir hedef olacaksa ya gezegen küçük olmalı ya da deste büyük.
2. **Hat kuralı son delikleri kilitliyor.** Destesiz kipte, delik kuralı yokken 96'lık gezegen yalnızca oyunların %21'inde tamamen doluyor. Kalan deliklerin çevresindeki hatlara uyan karo neredeyse hiç gelmiyor. Hatsız oyunda bu oran %100. "Delik serbest" kuralıyla %84 oluyor; kalan %16'da yan yana iki boş hücre kalıyor. Gezegeni bitirmek hedef olursa son deliklere bir kural gerekiyor (bu, ya da benzeri).
3. **Gerilim noktası: 96 hücre, 65–75 karoluk deste.** Gezegen oyunların üçte biri ile yarısında bitiyor. "Bitirebilecek miyim?" sorusu oyun boyunca açık kalıyor.
4. **Destesiz kipte gezegen saat görevi görüyor.** Her oyunda aşağı yukarı her hücre doluyor; skor ne kadar iyi koyduğuna bağlı. Beceri farkı biraz daralıyor:

   | | Akıllı bot | Rastgele bot | Oran |
   |---|---|---|---|
   | Destesiz | 87 | 60 | ×1,47 |
   | Deste 45 | 46 | 26 | ×1,75 |

   Kusursuz ödülü ve görev ödülü destesiz kipte karo vermiyor. Ekonominin yarısı kayboluyor, puana çevrilmesi gerekiyor.
5. **Sona doğru uyum zorlaşıyor.** Son %20'de 96'lık gezegende komşu kenarlarının uyma oranı %50'ye iniyor (genelde %65–72). Son delikler bulmaca gibi oluyor. Bu hoş bir son bölüm de olabilir, sinir bozucu da; bunu ancak oynayarak anlarız.

## 3. Oynanabilir gezegen

[Kahire Gezegeni](https://claude.ai/artifact/3jkqKq14wxaiZ8ni6b6j4r). Kopyası: [kure-deneme.html](kure-deneme.html); kaynağı [kure-deneme.src.html](kure-deneme.src.html) ve ızgara verisi ayrı tutuluyor.

**Kontroller**
- Gezegeni sürükleyerek çevir.
- Tekerlek yakınlaştırır.
- Sağ tık, Q/E ya da R karoyu döndürür. Kenarlar kayar, sembol animasyonu Kahire denemesindeki gibi.
- Sol tık karoyu koyar. Boşluk karoyu atar.

**Ekranda görünenler**
- Sol üst: ihtiyaçlar ve skor.
- Sağ üst: aktif görevler.
- Sol alt: kaplama ve deste.
- Sağ alt: eldeki karo.
- Görevli karonun ortasında hedef sayı yazar.

**Seçenekler**
- Gezegen: 96, 216 ya da 384 hücre.
- Deste: 45, 65 ya da destesiz.
- "Delik serbest" açılıp kapatılabilir.

**Denendi:** tarayıcıda çiziliyor; koyma, döndürme, görev, kusursuz ve oyun sonu çalışıyor. Destesiz kipte otomatik tıklamalarla 96'lık gezegen 92 hücreye kadar dolduruldu. 384 hücreyle 120 karo konduktan sonra akış 60 fps'nin üstünde, konsolda hata yok.

## 4. Ege'ye sorular

1. **Kural takımı:**
   - A: deste ve gezegen birlikte. Bugünkü ekonomi sürer, gezegeni bitirmek bonus bir hedef olur (96 hücre, deste 65–75).
   - B: destesiz. Gezegen saat görevi görür; görev ve kusursuz ödülleri puana döner.
2. **Gezegeni tamamen kaplamanın ödülü:** büyük bir bonus mu (ör. skor ×1,5), yoksa yalnızca "bitirdim" hissi mi?
3. **Son delikler:** "delik serbest" kuralı mı? Bunun yerine son deliğe uyan karo üretmek ya da joker karo da düşünülebilir.
4. **Boy:** 96 tek oturuma yakışıyor gibi. 216 ve 384 ancak destesiz kipte anlamlı.
5. **Kamera:** arka yüzü görmek için gezegeni çevirmek oyunu böler mi? Seçenekler: imlecin olduğu hücreyi öne getiren yumuşak dönüş, ya da sınır hücrelerine bir sayaç veya ok.

## 5. Unity tarafı için not (henüz karar değil)

- Kurallar zaten "hücre, beş kenar, karşı kenar tablosu" üzerine kurulu. Küreye taşımak için `CellCoord(X, Y, K)` yerine küre hücre indeksi ve bir komşu tablosu gerekir.
- Çizim düz zeminden küre üzerindeki yerel düzlemlere geçer. Her hücrenin kendi düzlemi var; bu turdaki prototip bunu yapıyor.
- Kamera yeniden yazılır: yörünge kamerası.
- Organik titreme ve kıvrım küreye henüz uyarlanmadı.
- Denge laboratuvarı ızgaraya bağlı kısımlarda genelleşmeli. Rekor tablosu yeni kural sürümü ister.
- Önerim: Ege prototipte A ve B'yi denesin. Karar ondan sonra verilsin.

## 6. Sonuç (2026-11-19)

Ege prototipi beğendi ve kararlarını verdi: kural takımı A (deste ve gezegen birlikte), boy Ayarlar'dan, delik serbest, gezegeni kaplama bonusu ×1,5. Oyuna entegre edildi: `claude/Teslim/Gezegen.md`.
