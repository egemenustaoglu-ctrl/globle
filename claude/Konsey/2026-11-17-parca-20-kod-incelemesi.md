# Konsey — Parça 20 (M4-2, M4-3) incelemesi (2026-11-17)

Katılımcı: Şüpheci. Engelleyici yok.

| Bulgu | Önem | Ne yapıldı |
|---|---|---|
| Özel kaynaklı (Begin(ITileSource)) oyun yanlış tohumla rekora girebilir | Orta | Yalnızca parametresiz Begin() (tohumlu gerçek oyun) rekora girer |
| Rekorlar sürümlenmiyor; denge değişince eski/yeni karışıyor | Orta | Anahtar `GameConfig.RulesVersion`'a bağlı (şimdi 2) |
| Menüden bitirme rekor sayılıyor; "Yeni oyun" sayılmıyor | Düşük | Bilinçli; Teslim ve Karar-Kaydi V20-3'te yazılı |
| İlk oyun her zaman "Yeni rekor!" | Düşük | İlk oyunda "İlk skor kaydedildi" |
| Asset'te alan yok, kod varsayılanı geçerli; Inspector'da kaydedilince donar | Düşük | **Not edildi** (Teslim) |
| Gerekçe yalnızca bot verisi; insan testi yok | — | Ege'nin deneme listesine eklendi |