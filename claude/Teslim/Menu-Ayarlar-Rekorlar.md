# Teslim notu — Ana menü, ayarlar, rekorlar

Tarih: 2026-11-17. Ege'nin isteği: "ux ve ui üzerine çalış, ana menü yap. ayarlar yap. highscore yap."

## Ne değişti

- **Ana menü:** Oyun ana menüyle açılır: "MarsRomantik" başlığı, en yüksek skor ve Oyna / Rekorlar / Ayarlar / Çıkış. Menü açıkken harita, kamera ve kısayollar kapalıdır. "Oyna" arkadaki boş oyunu aynen başlatır (başlamış ya da bitmiş bir oyun varsa yenisini).
- **Duraklatma menüsü (Esc):** Devam et, **Ayarlar**, Oyunu bitir, Yeni oyun, **Ana menü**. Sürmekte olan oyundan ana menüye dönmek onay ister ("Emin misin? Tekrar bas"), çünkü yarım oyun rekora girmez.
- **Oyun sonu:** Yeni oyun, **Rekorlar**, **Ana menü**; ilk 10'a girdiyse "Rekor tablosunda N." satırı.
- **Rekorlar:** İlk 10 skor, büyükten küçüğe; her satırda konan karo ve tarih. "Rekorları sil" onay ister. Rekorlar kural sürümüne bağlı (şu an 6): denge değişince eski kurallarla yapılmış skorlar karışmaz. Eski tek rekor varsa tabloya tarihsiz ilk satır olarak taşınır.
- **Ayarlar** (hemen geçerli, kalıcı):
  - **Tam ekran:** açık/kapalı.
  - **Tekerlek:** "Yakınlaş" ya da "Döndür"; Shift + tekerlek öbür işi yapar.
  - **Animasyonlar:** kapalıyken el dönüşü, karo inişi, kamera yakınlaşması, Home ve bildirim kayması anında olur (hareket hassasiyeti olanlar için).
  - **İpuçları:** ilk hamlelerin öğretici satırları.
  - **Uyum satırı:** elin altındaki "Uyum 2/3". Kusursuz önizlemesi ("Kusursuz! +n karo") her zaman görünür.
- Esc: ayarlar ve rekorlar ekranında geri; ana menüde bir şey yapmaz.

## Ege nasıl dener

1. Play'e bas: ana menü gelmeli. Oyna → oyun başlar.
2. Esc → Ayarlar: her ayarı değiştir, Geri. Animasyonları kapatıp karo döndür (anında olmalı). Tekerleği "Döndür" yap: tekerlek karoyu döndürmeli, Shift + tekerlek yakınlaştırmalı.
3. Bir oyunu bitir: oyun sonunda Rekorlar'a bak; yeni skor tabloda olmalı.
4. Esc → Ana menü: önce onay sormalı; ana menüde Rekorlar'da aynı tablo.
5. Oyunu kapatıp aç: ayarlar ve rekorlar korunmalı.

## Bilinen sınırlar

- Çıkış düğmesi editörde Play'i durdurur, derlenmiş oyunda kapatır; tarayıcı (WebGL) sürümünde gösterilmez.
- Rekor satırlarının sütunları piksel yazı tipi eşit genişlikte olmadığı için tam hizalı değil.
- Ses ayarı yok (oyunda ses yok).

## Konsey (Oyuncu Savunucusu)

İşlenenler: ilk oyunda aynı skor tabloya iki kez yazılıyordu (eski tek rekoru taşıyan kod yeni skoru da taşıyordu; tablo artık en yüksek skor yazılmadan önce okunuyor, regresyon testi eklendi); "Ana menü" onayı menü kapanıp açılınca takılı kalıyordu (bütün onaylar tek yerden temizleniyor); tam ekran ayarı Alt+Enter'dan sonra gerçeği gösteriyor; Çıkış editörde Play'i durduruyor; tekerlek etiketi kısaldı (Shift açıklaması ayrı satırda); silme onayı "Hepsi silinsin mi? Tekrar bas"; başlık "MARSROMANTIK"; Rekorlar ekranında kural sürümü yazıyor. Doğrulananlar: menüdeyken harita, kamera ve kısayol girdisi sızmıyor; Geri doğru yere dönüyor. Önerilen sonraki adımlar: menülerde klavyeyle gezinme (ok tuşları, Enter), yeni rekor satırının tabloda vurgulanması, ana menüde haritanın arkada görünmesi.

## Testler

EditMode 434/434 yeşil. Yeni `MenuTests` (11 test; ilk oyunun tabloya bir kez yazılması ve onayların takılmaması dahil): rekor tablosunun sırası, kapasite ve eşitlik; metin kaydı ve bozuk satırların atlanması; oyun sonunda sıranın kaydı ve Rekorlar ekranı, onaylı silme; ayar varsayılanları, kalıcılık ve bildirim; tekerlek ayarı; ipucu ve uyum satırı ayarları (kusursuz her zaman); ana menünün girdiyi kapatması ve Oyna; ayarların ana menüden ve duraklatmadan açılıp doğru yere dönmesi; yarım oyundan ana menüye onaylı dönüş. QA: 14-ana-menu, 15-ayarlar, 16-rekorlar (örnek tabloyla).

## Menü cilası (2026-11-17)

- **Klavyeyle gezinme:** Bütün menülerde (ana menü, ayarlar, rekorlar, duraklatma, oyun sonu) ↑/↓ ya da Tab/Shift+Tab seçer, Enter ya da Boşluk basar. Seçili düğme fareyle üzerine gelinmiş gibi görünür; fare ve klavye aynı seçimi paylaşır. Ana menüde "Oyna" baştan seçili (açılışta Enter oyunu başlatır); Ayarlar ve Rekorlar'dan dönünce seçim geldiği düğmede kalır.
- **Yeni rekorun vurgusu:** Az önce biten oyun ilk 10'a girdiyse Rekorlar ekranında o satır ters renkte (beyaz şerit, siyah yazı).
- **Ana menü arka planı:** Arkada sabit tohumlu örnek bir koloni (60 karo, uyum arayan basit oyuncuyla kurulur) görünür. Oyna her zaman gerçek, yeni bir oyun başlatır. Menü kutularına dışta 2 piksel siyah kontur eklendi: beyaz çerçeve açık karoların üstünde kaybolmuyor.

Ege nasıl dener: Play → ana menüde haritayı gör, Enter'a bas (oyun başlar); Esc → ↓/↑ ile gez, Enter ile seç; bir oyunu bitir → Rekorlar'da kendi satırın ters renkte.

Testler: 438/438 (klavye seçimi kapalı düğmeyi atlar ve başa sarar; Oyna baştan seçili, Geri geldiği düğmeye döner; vurgulu satır doğru sıra; örnek harita çizilir, Oyna gerçek oyuna geçer). QA: 14-ana-menu artık haritayla.
