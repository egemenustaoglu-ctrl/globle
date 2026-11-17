# Teslim notu — Kod sağlığı turu (gözden geçirme D/E)

Tarih: 2026-11-17. Kaynak: [../Gozden-Gecirme-2026-11-17.md](../Gozden-Gecirme-2026-11-17.md) bölüm D ve E. Oyunda görünür değişiklik yok.

## Ne değişti

- **D5 tek sürüm sayacı:** `PlacementSession.Version` her yerleştirme, geri alma, alta gönderme ve oyun sonunda artar (döndürme saymaz). Görev vurgusu artık asal sayılı "harita sürümü" hash'i yerine bunu kullanıyor.
- **D6 `CellMeshCache`:** hücreye özel mesh'lerin tek sahibi; MapView, EnergyView ve FrontierHighlightView'daki üç kopya kaldırıldı.
- **D3 görünüm olaydan:** PlacementController `MoveCompleted`'e abone; karo ve enerji işaretleri kim yerleştirirse yerleştirsin olaydan çizilir. El mesh'i yalnızca karo onu gerçekten devraldıysa boşaltılır.
- **D8 blok eşdeğerliği:** ekrandaki bloklar ile skorun blokları 7⁶ = 117.649 karonun hepsinde aynı (test 0,2 sn).
- **E2 ekran → arayüz:** saf `HudView.ScreenToUi`; 16:9, 4:3 ve 21:9 pencerede ortası, köşesi ve siyah kenarı test ediliyor.

## Bilinen sınırlar / sonraya

- D1 `GameFlow` (duraklatma, yeni oyun, kısayollar tek yerde), D2 HudView'u bölmek (görev etiketleri ayrı bileşen), D4 tek `Checkpoint` ile geri alma, D7 TileMeshBuilder'ı bölmek, D9 oturuma bütün `GameConfig`, E3 test yardımcılarını toplamak, E5 etiket mesh'ini yeniden kullanmak: daha büyük yeniden yazımlar, ayrı bir tura bırakıldı.
- Oyunun kullandığı `TryScreenToUi` yolu `PixelDisplay.TryScreenToTarget` üzerinden gidiyor; test edilen static ile ortak kısım dönüşümün ikinci adımı (Zanaatkâr notu).
- Yerleştirme olayında bir görünüm hatası olursa oyun sonu olayı yayınlanmayabilir (bugün tetikleyen yol yok; bilinçli risk).

## Testler

EditMode 354/354 yeşil (`CodeHealthTests` yeni). Zanaatkâr incelemesi: geçer; önerilen iki küçük düzeltme yapıldı.