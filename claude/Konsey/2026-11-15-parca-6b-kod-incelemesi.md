# Konsey oturumu — 2026-11-15 — Parça 6b (M0-7 Soyut 1-bit görünüm) kod incelemesi

**Tür:** kod incelemesi.
**Katılanlar:** Mimar, Zanaatkâr, Şüpheci. Başkanlık: oturumu yürüten ana asistan.
**Karar:** üçü de **şartlı geçer** (3–0). Şartlar kapatıldı; aşağıda her bulgunun sonucu var. Engelleyici bulgu yok.

## Kapatılan bulgular

| # | Önem | Kim | Bulgu | Sonuç |
|---|---|---|---|---|
| 1 | Yüksek | Mimar, Şüpheci | Desen ekran pikseline bağlıydı; kamera kayınca karolar desenin altından "yüzüyordu" | Düzeltildi: desen artık dünyaya kilitli. Shader her noktanın kameranın sağ/yukarı eksenlerindeki konumunu piksel boyuna bölüyor; kamera piksel adımına oturduğu için desen karoyla birlikte hareket ediyor. D3D/GL y yönü sorunu da böylece ortadan kalktı |
| 2 | Yüksek | Şüpheci, Mimar | Kaynak kamera yoksa ya da piksel ekran çalışmıyorsa girdi sessizce ölüyor / yanlış eşleniyordu | Düzeltildi: `PixelDisplay.IsActive`; denetleyiciler yalnızca ekran çalışırken eşleme kullanıyor; kamera yoksa hata günlüğe yazılıyor; `Release` görüntü alanını sıfırlıyor |
| 3 | Yüksek | Zanaatkâr | Boyut testi eğik bakışı hesaba katmıyordu; palet alt sınırı sınanmıyordu | Düzeltildi: kısa kenar, 55° eğiklikle (sin 55°) ölçülüyor; varsayılan ve alt sınır (0,85) sınanıyor. Eşik 8 piksel; en uzak yakınlaştırma 5'ten 4,5'e çekildi |
| 4 | Yüksek | Zanaatkâr | Örtüşme testi (%80) neredeyse hiçbir şey sınamıyordu | Değiştirildi: semboller gerçek boyutlarına yakın 12×12 ızgarada çiziliyor, her çift en az 6 pikselde ayrışmalı. Konseyin "örtüşme ≤ %50" önerisi daire ile karede sağlanamaz; yeni ölçüt okunuşa daha yakın |
| 5 | Yüksek | Zanaatkâr | Kontrast (≥ 3:1) testi yoktu | Eklendi: malzemenin mürekkep ve kâğıt renkleri WCAG göreli parlaklığıyla sınanıyor |
| 6 | Orta | Zanaatkâr | Testlerde eski adlar ve bozuk bir yeniden adlandırma ("Nötrh") | Düzeltildi |
| 7 | Orta | Mimar, Zanaatkâr | Shader ile `InkSurface` sözleşmesi testsizdi; tanımsız değer sessizce bir desene düşüyordu | Düzeltildi: `MeshBuffer.SurfaceCount`; test enum değerlerini ve shader'daki dalları eşleştiriyor; tanımsız değer belirgin bir hata deseniyle çiziliyor |
| 8 | Orta | Şüpheci | `HideFlags.DontSave` Play'den çıkışta nesne sızdırabilirdi | Kaldırıldı |
| 9 | Orta | Zanaatkâr | Kullanılmayan `Frustum` | Silindi |
| 10 | Orta | Zanaatkâr | Palet varlığında eski alanlar | Varlık yeni alanlarla yeniden yazıldı |
| 11 | Düşük | Mimar | Shader'da ikinci kez sRGB → doğrusal dönüşüm | Kaldırıldı |
| 12 | Düşük | Şüpheci | Çizim arada kesilirse kamera yuvarlanmış konumda kalabilir | Her karenin başında geri alınıyor |
| 13 | Düşük | Zanaatkâr | `SymbolShapes.Of` iç dizileri dışarı veriyordu; QA aracında çift bırakma ve çıkış kodu | Kopya döndürüyor; QA aracı başarısızlıkta 1 ile çıkıyor |

## Açık kalanlar (kabul edilen risk ya da sonraki iş)

- **Play modunda elle deneme şart (Şüpheci).** QA görüntüleri `camera.Render()` ile alındı; ekran tuvali, ekran kamerası ve tam sayı ölçek yolu yalnızca Play modunda çalışır. Ege denerken: 1920×1080, küçük Game view, pencere boyutu değişimi, kenardaki karoya tıklama.
- **Ege'nin açık Unity Editor'ü (Şüpheci).** Bellekteki eski sahne kaydedilirse yeni `Main.unity` ezilir. Ege sahneyi diskten yeniden açmalı ya da menüden "Main sahnesini kur"u çalıştırmalı.
- **Video ve yayın sıkıştırması (Şüpheci).** 2 piksel periyotlu dama ve 3 piksel periyotlu desenler 720p'ye küçültmede ve H.264'te griye kayabilir. M4'te (ya da tanıtım videosu öncesi) ölçülecek; gerekirse desen periyotları 4'e çıkar.
- **Şimşek sembolü en uzakta küçük (Şüpheci).** QA görüntüsünde okunuyor ama sınırda. Ege'nin denemesine göre kalınlaştırılabilir.
- **PixelDisplay'li girdi eşlemesi otomatik testte yok (Zanaatkâr).** Piksel ekran yalnızca Play modunda kurulduğu için EditMode testi yazılamıyor; eşleme hesabı `PixelMath` testlerinde sınanıyor. PlayMode testi M4'e kalır.
- **QA aracı oyundaki ekran yolunu kullanmıyor (Zanaatkâr).** Kamera kurulumu ortak yardımcıya taşınabilir; düşük öncelik.
- **Kamera konumunun transform ile yuvarlanması (Mimar).** `worldToCameraMatrix` ile yapmak daha temiz; davranış farkı yok, sonraya kaldı.

## Sonuç

Testler 135/135 yeşil (projenin kopyasında batchmode). QA ekran görüntüleri en yakın, varsayılan ve en uzak yakınlaştırmada okunur. Parça, Ege'nin Play modunda denemesine hazır.
