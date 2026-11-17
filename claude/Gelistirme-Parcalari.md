# MarsRomantik — Geliştirme Parçaları (v1)

Tarih: 2026-11-14. Geliştirme 20 parçaya bölündü. Her parça bir ya da iki backlog işinden oluşur (`claude/Backlog.md`, toplam 26 iş). Kabul kriterleri backlog'dadır; bu doküman yalnızca sırayı ve parça sınırlarını belirler.

## Çalışma kuralı (Ege'nin kararı)

- Geliştirme tek seferde yapılmaz. Her seferinde yalnızca bir parça yapılır.
- Ege "ilk parçayı yap" deyince Parça 1 başlar. Ege "sonraki parçaya geç" deyince bir sonraki parça başlar. Ege söylemeden yeni parçaya geçilmez.
- Bir parçanın içinde: Developer kodu ve testleri yazar → konsey kodu inceler → QA kabul kriterlerini doğrular → teslim notu ve QA raporu yazılır → Ege'ye nasıl deneyeceği söylenir.
- Parça bitince durulur; sonraki parçanın işine el atılmaz.
- Kilometre taşını kapatan parçalar (6, 11, 15, 18, 20) bittiğinde Ege oyunu oynar; "sonraki parçaya geç" demesi o kilometre taşının onayı sayılır.
- Ege'nin kararıyla (2026-11-15) Parça 13 ve 14 birlikte yapılır; tek konsey incelemesi, tek teslim. Aynı biçimde (2026-11-16) Parça 15 ve 16 birlikte.
- Bir parçada kural belirsizliği çıkarsa Developer durur, konu konseye gider; konsey Ege'nin kararlarını değiştiremez.

## Ön koşul (Parça 1'den önce)

- Unity 6 LTS'te 3D şablonuyla `MarsRomantik` projesi oluşturulmuş olmalı (yapıldı, 2026-11-14; tercih Universal 3D).
- Proje klasörü Claude masaüstü uygulamasına bağlanmış olmalı.

## Parçalar

| # | Parça | Backlog | Kilometre taşı | Ege'nin deneyeceği |
|---|---|---|---|---|
| 1 | Proje kurulumu | M0-0 | M0 | Klasörler ve asmdef'ler yerinde; Test Runner'da boş test yeşil |
| 2 | Altıgen koordinat sistemi | M0-1 | M0 | Koordinat testleri yeşil |
| 3 | Karo veri modeli | M0-2 | M0 | Karo ve döndürme testleri yeşil |
| 4 | Sonsuz harita | M0-3 | M0 | Harita testleri yeşil |
| 5 | Karo görünümü (prizma ve ilkel şekiller) | M0-4 | M0 | Sahnede kalın, renkli altıgenler ve üstlerinde tipini anlatan küçük şekiller görünüyor |
| 6 | Döndürme, yerleştirme ve kamera | M0-5, M0-6 | **M0 sonu** | Karoyu sağ tıkla döndürüp sol tıkla haritaya koyuyorum; kamerayı kaydırıp yakınlaştırıyorum |
| 6b | Soyut 1-bit görünüm (Ege'nin kararıyla araya girdi) | M0-7 | **M0 sonu** | Oyun siyah-beyaz ve piksel piksel; kenarları desen ve sembolden tanıyorum; döndürme, yerleştirme ve kamera hâlâ çalışıyor |
| 7 | Tohumlu deste | M1-1 | M1 | Aynı tohum aynı karoları veriyor; deste sayısı azalıyor |
| 8 | Kenar uyumu ve bant kısıtı | M1-2 | M1 | Geçerli hücreler vurgulu, bant yüzünden kapalılar çarpılı; döndürünce yenileniyor |
| 9 | Kusursuz yerleştirme ve oyun sonu | M1-3, M1-4 | M1 | Kusursuz karo +1 veriyor; deste bitince oyun bitiyor; menüden bitirebiliyorum |
| 10 | Temel arayüz ve geri alma | M1-5, M1-6 | M1 | Kalan karo ve sıradaki iki karo görünüyor; son eylemi bir kez geri alabiliyorum |
| 11 | Alta gönderme | M1-7 | **M1 sonu** | 5 ücretsiz hak, sonra "−1 karo" bedeli; geri alınca iade |
| 12 | Bloklar ve gruplar | M2-1 | M2 | Grup testleri yeşil (bitişik, aralıklı, 5–0 sarma, birleşme) |
| 13 | Yürüyen bant hattı | M2-2 | M2 | Hat uzunluğu karo sayısıyla doğru; açık uçlar biliniyor |
| 14 | Elektrik, üretim ve nüfus | M2-3, M2-4 | M2 | Enerjili grup 2 kat üretiyor; nüfus = dört ihtiyacın en düşüğü |
| 15 | İhtiyaç arayüzü | M2-5 | **M2 sonu** | Dört ihtiyaç, nüfus ve darboğaz görünüyor; yerleştirmeden önce değişim önizleniyor |
| 16 | Büyütme görevi | M3-1 | M3 | Görevli karo geliyor; hedefe ulaşınca +5 karo |
| 17 | Kapatma, bant ve enerji görevleri | M3-2, M3-3 | M3 | Bayrak, bant ve enerji görevleri tamamlanıp +5 veriyor |
| 18 | Görev arayüzü | M3-4 | **M3 sonu** | Görev etiketi ve ilerleme görünüyor; üzerine gelince açık kenarlar vurgulanıyor |
| 19 | Bot simülasyonu | M4-1 | M4 | Binlerce bot oyununun raporu çıkıyor |
| 20 | Denge ayarı ve highscore | M4-2, M4-3 | **M4 sonu** | Ayarlanmış sayılarla oyun; en yüksek skor kaydediliyor |

## Durum

| # | Durum |
|---|---|
| 1 | **Bitti** (2026-11-14): konsey 3–0, testler 4/4 yeşil; git Ege'nin kararıyla ertelendi |
| 2 | **Bitti** (2026-11-14): konsey 3–0, testler 26/26 yeşil |
| 3 | **Bitti** (2026-11-14): konsey 3–0, testler 39/39 yeşil |
| 4 | **Bitti** (2026-11-14): konsey 3–0, testler 50/50 yeşil |
| 5 | **Bitti** (2026-11-14): konsey 3–0 şartlı onay, bulgular işlendi; testler 88/88 yeşil; Main sahnesi Play'de doğrulandı. Ege kamera açısını (55°) onayladı; şekil ölçüleri Parça 6 sırasında palete taşındı |
| 6 | **Bitti** (2026-11-14): konsey 3–0 şartlı onay, bulgular işlendi; testler 130/130 yeşil; döndürme, yerleştirme, yakınlaştırma ve kaydırma Play'de denendi. **M0 tamam: Ege'nin oynayıp onaylaması bekleniyor** |
| 6b | **Bitti** (2026-11-15): konsey 3–0 şartlı onay, bulgular işlendi; testler 135/135 yeşil; Mars teması kalktı, Minit gibi 1-bit görünüm. Ege Play modunda denedi ve beğendi. **M0 tamam: Ege'nin "sonraki parçaya geç" demesi bekleniyor** |
| 7 | **Bitti** (2026-11-15): konsey 3–0 şartlı onay, bulgular işlendi; testler 158/158 yeşil; oyun 40 karoluk tohumlu desteyle oynanıyor. Ege denedi ve onayladı; üç GDD yorumu onaylandı |
| 8 | **Bitti** (2026-11-15): konsey 3–0 şartlı onay, bulgular işlendi; testler 170/170 yeşil; hat kısıtı ve kapalı hücre işareti (uyum önizlemesi Ege'nin kararıyla kaldırıldı); tıkanma ölçümü 0. Ege denedi ve onayladı |
| 9 | **Bitti** (2026-11-15): konsey 3–0 şartlı onay, bulgular işlendi; testler 188/188 yeşil; kusursuz yerleştirme, ödül karoları, oyun sonu, 1-bit arayüz (piksel yazı tipi). Ege denedi ve onayladı; ardından uyum ışıldaması ve halka Daire eklendi |
| 10 | **Bitti** (2026-11-15): konsey 3–0 şartlı onay, bulgular işlendi; testler 199/199 yeşil; deste kutusu (kalan karo, sıradaki iki karo), Z ile tek adım geri alma; doğal oyun sonu kesin. Ege denedi ve onayladı |
| 11 | **Bitti** (2026-11-15): konsey 3–0 şartlı onay, bulgular işlendi; testler 216/216 yeşil; alta gönder düğmesi (5 ücretsiz hak, sonra −1 karo), geri alınabilir; bedel kuralı Ege'nin kararıyla netleşti. **M1 tamam: Ege oynadı ve onayladı ("sonraki parçaya geç")** |
| 12 | **Bitti** (2026-11-15): konsey 2 geçer + 1 şartlı geçer, bulgular işlendi; testler 226/226 yeşil; bloklar ve gruplar artımlı, geri almada birebir geri sarılıyor. Oyunda görünen bir değişiklik yok. Ege onayladı |
| 13 | **Bitti** (2026-11-15, Parça 14 ile birlikte; Ege'nin kararı): konsey 2 geçer + 1 şartlı geçer, bulgular işlendi; testler 242/242 yeşil; hatlar (uzunluk = karo sayısı, açık uçlar) |
| 14 | **Bitti** (2026-11-15, Parça 13 ile birlikte): Şimşek enerjisi (grubun tamamına yayılır, ×2, yapılandırmada), gruplardan üretim ve skor; enerjili gruplar kıvılcım zikzağıyla işaretli. Ege'nin denemesi bekleniyor |
| 15 | **Bitti** (2026-11-16, Parça 16 ile birlikte; Ege'nin kararı): konsey 3 şartlı geçer, bulgular işlendi; testler 259/259 yeşil; sol üstte skor ve dört ihtiyaç, darboğaz ters renkte, karo bir hücrenin üstündeyken değişim önizlemesi (haritaya dokunmadan). Ege'nin denemesi bekleniyor |
| 16 | **Bitti** (2026-11-16, Parça 15 ile birlikte): Büyütme görevi (%15, açık görev başına ×0,85, hedef en büyük açık grup + taban, +5 karo); görevler panelde. Hat ve Enerji görevleri Parça 17'de, karo üstündeki görev işareti Parça 18'de. Ege'nin denemesi bekleniyor |
| 17 | **Bitti** (2026-11-16): konsey 1 geçer + 2 şartlı geçer, bulgular ve Ege'nin üç kararı işlendi; testler 274/274 yeşil; Hat, Enerji ve Kapatma (bayrak) görevleri. Ege'nin denemesi bekleniyor |
| Organik-1 | **Bitti** (2026-11-16, Ege'nin isteğiyle Parça 18'den önce): organik altıgen altyapısı (köşe-titretme alanı, hücre şekli, şekle göre karo mesh'i); görünür değişiklik yok, bugünkü mesh altın testle korunuyor. Konsey 3 üye, kritik yok, bulgular işlendi; testler 304/304 yeşil |
| Organik-2 | **Bitti** (2026-11-16): organik altıgen açıldı (titreme 0,12): hücreye özel karo mesh'i, el hücreye biçimlenir, görünen hücre seçilir, halka/⊘/ışıldama/enerji hücre şeklinde. Konsey 4 üye, kritik yok, bulgular işlendi; testler 321/321 yeşil. Ege denedi ve onayladı (2026-11-16) |
| 18 | **Bitti** (2026-11-17): görev etiketleri karoların üstünde (hedef ve ilerleme, hücre başına yığın), etikete gelince açık kenarlar gri şeritle vurgulanır. Konsey 2 üye, kritik yok, bulgular işlendi; testler 333/333 yeşil. Ege'nin denemesi bekleniyor |
| 19 | **Bitti** (2026-11-17): dört botla (rastgele, açgözlü, elektriksiz açgözlü, uyumcu) 8000 oyunluk simülasyon raporu (claude/Simulasyon-Raporu.md). Konsey (Şüpheci) bulguları işlendi; bir tasarım bulgusu Ege'ye soruluyor; testler 339/339 yeşil |
| 20 | **Bitti** (2026-11-17): denge ayarı (hat görevi tabanı 2, görev olasılığı %20; varsayım) ve yerel en yüksek skor (tohumla, kural sürümüne bağlı). Konsey (Şüpheci) bulguları işlendi; testler 339/339 yeşil. Ege denge değerlerini onayladı; hat görevi hedefi kendi hattına göre yapıldı. Ege'nin denemesi bekleniyor |

Her parça bitince PM bu tabloyu ve backlog durumlarını günceller.

## Bekleyen öneri

Yok. Kamera açısı ve şekil ölçülerinin palete taşınması Ege tarafından onaylandı (2026-11-14).
