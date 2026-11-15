# Konsey oturumu — 2026-11-15 — Parça 13–14 (M2-2 Hat, M2-3 Şimşek çarpanı, M2-4 Üretim ve skor) kod incelemesi

**Tür:** kod incelemesi (Ege'nin kararıyla iki parça birlikte).
**Katılanlar:** Mimar, Zanaatkâr, Şüpheci. Başkanlık: oturumu yürüten ana asistan.
**Karar:** Mimar **geçer**, Şüpheci **geçer**, Zanaatkâr **şartlı geçer**. Çekirdekte hata bulunmadı; Şüpheci sorulan zor durumların hepsini (aynı hamlede enerji ve birleşme, iki Şimşek eşleşmesi, geri alma) doğruladı. Şartlar kapatıldı.

## Kapatılan bulgular

| # | Önem | Kim | Bulgu | Sonuç |
|---|---|---|---|---|
| 1 | Orta | Zanaatkâr | Oturumun çarpanının ihtiyaç hesabına gerçekten geçtiği sınanmıyordu | Çarpan %150'lik oturumda 3'lük enerjili Üçgen 4 veriyor (×2 olsa 6) |
| 2 | Orta | Zanaatkâr, Şüpheci | Gerçek oyun testinde enerjili hamle olup olmadığı güvencede değildi; "aynı hamlede enerji ve birleşme" elle sınanmıyordu | Enerjili hamle sayılıyor (en az bir); elle test: tek hamlede iki Üçgen grubu birleşip enerjileniyor, geri alınca ikisi de enerjisiz |
| 3 | Orta | Zanaatkâr | Hat özellik testi birleşmeyi garanti etmiyordu | Hat birleşmesi sayılıyor (en az bir) |
| 4 | Düşük | Zanaatkâr, Mimar, Şüpheci | Çarpan denetimi iki yerde ve yanlış iletiliyle; ScoreRules varsayılan çarpanla sessizce ×2 kullanabiliyordu | Tek denetim (``GameConfig.ValidateEnergyPercent``), ScoreRules'ta da; varsayılan kaldırıldı; üst sınır da sınanıyor |
| 5 | Düşük | Mimar | Hatlar güncellenirken hata çıkarsa gruplar değişmiş kalırdı | Hata olursa gruplar geri sarılıyor |
| 6 | Düşük | Mimar, Şüpheci | Enerji görünümünde karesel arama; yeni oyunda eski boyut/paletle kalabilen işaretler | Küme; yeni oyunda işaretler yeniden üretiliyor |
| 7 | Düşük | Zanaatkâr | Totoloji assert, iki test dosyasında ayrı karo yazım ayrıştırıcısı, bayat yorum, adsız sihirli sayılar | Silindi; ortak ``TileText``; düzeltildi |

## Sonraki parçalara taşınanlar

- **M2-5 (Mimar 1–2):** "Konarsa ne olur" önizlemesi haritayı, sınırı ve geri alma kaydını değiştirmeden; grupların ve hatların günlüğüyle bir deneme çerçevesi açılıp geri sarılır. İhtiyaç hesabı denemelerde liste ayırmaz. Backlog M2-5'e yazıldı.
- **Mimar 5:** Hat yapısı hat kısıtına güveniyor; kısıt gevşerse yalnızca artımlı–baştan hesap testi yakalar. Şimdilik yeterli.
- **M3:** Görevler için hamle başına etkilenen grupların önce/sonra özeti aynı deneme çerçevesiyle verilecek.

## Ege'ye notlar (Şüpheci)

- **Skor ölçeği değişti:** enerjisiz haritada skor eskisiyle aynı; enerjili gruplar ×2 ürettiği için skorlar daha yüksek.
- **Enerji güçlü:** büyük bir grubun herhangi bir karosuna tek Şimşek eşleşmesi bütün grubu ikiye katlar. Denge (M4) izlenmeli.
- **Şimşek grupları da işaretleniyor:** skora girmeseler de enerjili oldukları için zikzak alıyorlar. İstenirse yalnızca dört ihtiyacın grupları işaretlenir.