# Teslim notu — Organik-1: organik altıgen altyapısı (O1 + O2)

Tarih: 2026-11-16. Plan: [../Organik-Altigen-Arastirma.md](../Organik-Altigen-Arastirma.md) (seçenek B, köşe-titretme).

## Ne değişti

- **Görünürde hiçbir şey.** Bu parça altyapıdır; oyun bugünküyle birebir aynı çizilir (testle kanıtlandı, aşağıda).
- `Core/Hex/OrganicHexField.cs` (yeni): her ızgara köşesinin kanonik anahtarı (`CornerKey`, ayrı dosyada), tamsayı hash'le deterministik kayma (disk içinde düzgün dağılım), titretilmiş köşeler, hücre çokgeni, **fare için `TryLocate`** (görünen hücre = seçilen hücre; kenarın tam üstü en yakın hücreye düşer). Titreme sınırı 0,2 (dışbükeylik ve en kısa kenar ≥ 0,6 garantili).
- `Game/View/CellShape.cs` (yeni): hücrenin görünümdeki çokgeni. Düzenli şekil bugünkü formüllerin aynısı; organik şekil alandan gelir. Karolar arası boşluk organikte kenar normalleri boyunca eşit kalınlıkta açılır. Kenar "kapısı" hattın kenara ulaştığı nokta; iki komşunun kapıları boşluğun iki yanında karşı karşıya.
- `TileMeshBuilder`: karo hücre şekliyle çizilebiliyor (`BuildMesh(tile, palette, shape)`). Organik hücrede hat şeridi kenar doğrusunda biter (taşmaz); çok dilimli blok sembolünün odası kendi dilimlerinin sınırına göre ölçülür; dar organik dilimde sembol sığana dek küçülür.

## Ege nasıl dener

Bu parçada denenecek görsel bir şey yok; oyun aynı görünmeli. Organik görünüm Organik-2'de (hücre başına çizim, el karosu, seçim, halka/parıltı/enerji) açılacak.

## Bilinen sınırlar

- Organik dilimde sembol küçülebilir (tek dilimlik blokta en çok ~%25). Okunurluk Organik-2 QA'sında 0,12 titremeyle Ege'ye gösterilecek.
- Halka, uyum parıltısı ve enerji zikzağı henüz düzenli altıgen (Organik-2).
- Şekil tohumunun oyun tohumundan nasıl türetileceği ve alanın nerede yaşayacağı Organik-2'de.

## Testler

EditMode 304/304 yeşil (`OrganicHexTests` yeni, 30 vaka).