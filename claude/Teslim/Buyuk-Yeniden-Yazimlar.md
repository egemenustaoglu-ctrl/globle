# Teslim notu — Büyük yeniden yazımlar (gözden geçirme D/E, ikinci bölüm)

Tarih: 2026-11-17. Oyunda görünür değişiklik yok: 13 QA görüntüsü değişiklik öncesiyle piksel piksel aynı.

## Ne değişti (her biri ayrı commit)

| İş | Ne | Commit |
|---|---|---|
| D7 | Örtü mesh'leri (halka, ⊘, ışıldama, görev şeridi, enerji) `OverlayMeshBuilder`'a ayrıldı; `TileMeshBuilder` yalnız karo (638 → 457 satır) | a115000 |
| D9 | `PlacementSession.ForGame(config, seed)`: ayarlar oturuma tek parça (bot simülasyonu kullanıyor) | 5b0bfc3 |
| D2 | Görev etiketleri ve vurgu `QuestTagLayer`'a ayrıldı (HudView 1109 → 967 satır) | 4acafab |
| E3 | Ortak test yardımcıları `TestKit` (T, Source, Area, PlayFirstLegal, Fingerprint); 7 dosyadaki kopyalar kalktı | fab083b |
| D4 | Geri alma tek `Checkpoint` (deste, görevler, el, dönüş, sayaçlar); hamle ya da alta gönderme ortasında hata olursa oturum tamamen eski haline döner (testli) | 4541126 |
| D1 | Kısayol kuralları `GameFlow`'da tek yerde (testli); arayüz varken bütün kısayolları HudView işler, arayüzsüz sahnede denetleyici; menü açıkken kamera oynamaz | 879a7fb |

Mimar incelemesi: geçer. Önerdiği üç tek satırlık güvenlik eki yapıldı (geri sarmanın harita hatasında da çalışması, alta gönderme çağrısının hata korumasına alınması, yeni oyunda eski görev etiketinin gizlenmesi).

## Bilinen sınırlar

- Bir `MoveCompleted` abonesi hata atarsa oyun sonu bildirimi yayınlanmayabilir (eskiden beri; tetikleyen yol yok).
- Arayüz bağlı ama oturum gelmemişken kısayollar işlenmez (geçici durum).
- Oyun durumunun (duraklatma) tek bir bileşene taşınması ve sahne kurulumunun değişmesi yapılmadı; kurallar tek yerde, durum HudView'da.
- Proje-Plani'nin kodla uyumu (D10) hâlâ açık.

## Testler

EditMode 367/367 yeşil (GameFlow 11 vaka, ForGame, yarım hamlede geri sarma testleri yeni).