# Teslim notu — Organik-2: organik altıgen açıldı (O3 + O4 + O5)

Tarih: 2026-11-16. Plan: [../Organik-Altigen-Arastirma.md](../Organik-Altigen-Arastirma.md). Altyapı: [Organik-1.md](Organik-1.md).

## Ne değişti

- **Harita organik:** her karo kendi hücresinin titretilmiş şeklinde çizilir (titreme 0,12; `TilePalette` → "Organik altıgen"). Kurallar değişmedi.
- **Eldeki karo** imlecin altındaki hücrenin şekline girer; konunca aynı şekilde kalır (mesh devredilir). Son 6 biçim önbellekte; fare gidip gelirken yeniden üretilmez.
- **Seçim:** imleç hangi hücrenin görünen çokgenindeyse o hücre. Dolu karonun üstündeyken görünen çokgeni en yakın sınır hücresine yapışılır (kenarı geçerken el sıçramaz).
- **Halkalar, kapalı işareti (⊘), uyum ışıldaması, enerji zikzağı** hücrenin kendi şeklini izler.
- **Şekil tohumu** oyun tohumundan türer: aynı oyun aynı haritayı verir; deste karışımından bağımsız.
- **Sıradaki karolar paneli düzenli altıgen kalır** (henüz bir hücreye ait değiller).
- Titreme 0 iken görünüm Organik öncesiyle birebir aynı (altın testler). Paletteki titreme değişikliği yeni oyunda (R / Yeni oyun) uygulanır.

## Ege nasıl dener

1. Play: harita organik görünmeli. Fareyi hücreler arasında gezdir: el hücrenin şekline girmeli, halka da aynı şekilde olmalı.
2. Bir karoyu kenarın hemen yanında tıklayarak koy: gördüğün hücreye gitmeli.
3. Karo koy, Z ile geri al, yeniden üstüne gel: el doğru görünmeli.
4. Ayar: `Assets/MarsRomantik/Data/TilePalette` → Organik altıgen → titreme. 0 = eski görünüm; 0,08–0,16 önerilen. Değiştirince yeni oyun başlat.
5. QA görüntüleri: `QA-Captures/0-duzenli.png` (titreme 0) ile `2-varsayilan.png` (0,12) aynı harita.

## Bilinen sınırlar

- En uzak yakınlaştırmada kayma ≈ 2,6 piksel; planın 3 piksellik hedefinin az altında. Uzakta daha belirgin istersen titremeyi 0,14'e çek.
- Enerji zikzağı kenar başına sabit 5 diş (kısa kenarda sıklaşır); plandaki "sabit diş aralığı" yapılmadı.
- Kaydırırken piksel titreşimi (shimmer) Play'de denenmeli; batchmode çekim bunu gösteremez.
- Görsel Tasarımcı'nın organikten bağımsız notları (zikzağın sembolle çakışması, sıradaki karolarda desen yoğunluğu) Backlog'a not edildi; bu parçada değiştirilmedi.

## Testler

EditMode 321/321 yeşil (`OrganicViewTests` yeni, 17 vaka).