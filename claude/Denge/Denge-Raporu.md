# Denge laboratuvarı raporu

Tarih: 2026-11-19. Senaryo dosyası: `claude/Denge/Senaryolar.ini`. 11 senaryo, 13200 bot oyunu, 898 sn. Kural sürümü 10.

Ana bot: Planlayıcı (görev ve kusursuzu önceden gören iyi oyuncu); Rastgele alt sınır, Uyumcu orta. Bütün botlar ve senaryolar aynı tohumlarla oynar (eşli karşılaştırma). Denetimlerin eşikleri `BalanceTargets` içinde; tanımlar raporun sonunda.

## Özet

| Senaryo | Değişiklik | Skor (ana) | Δ taban | Rastgele | Beceri × | Şans r² | Uzunluk | Gezegen kaplandı | Görev başarısı B/H/E/Bay | Darboğaz en az–en çok | Geçti/Uyarı/Kaldı |
|---|---|---|---|---|---|---|---|---|---|---|---|
| taban | — | 73.9 | — | 25.0 | 2.96 | 0.01 | 83.3 | %40.8 | 45/50/50/— | %22.6–%27.1 | 12/2/0 |
| deste-40 | deste=38 | 64.5 | -9.5 | 21.9 | 2.95 | 0.03 | 76.5 | %28.0 | 46/52/49/— | %22.3–%26.5 | 12/2/0 |
| deste-50 | deste=48 | 83.4 | +9.4 | 28.2 | 2.96 | 0.02 | 88.5 | %55.8 | 44/48/49/— | %23.1–%26.9 | 14/0/0 |
| odul-4-deste-52 | deste=52, gorevOdul=4 | 72.9 | -1.0 | 30.7 | 2.38 | 0.02 | 85.6 | %32.3 | 45/51/49/— | %23.9–%26.1 | 13/1/0 |
| delik-5 | delikKomsu=5 | 66.2 | -7.8 | 24.9 | 2.65 | 0.01 | 81.9 | %21.8 | 44/59/50/— | %21.3–%29.1 | 10/3/1 |
| gezegen-bonus-yok | gezegenBonus=100 | 59.8 | -14.1 | 25.0 | 2.39 | 0.03 | 83.3 | %40.8 | 45/50/50/— | %22.6–%27.1 | 13/1/0 |
| gezegen-216 | deste=97, gezegen=3 | 198.2 | +124.3 | 59.9 | 3.31 | 0.02 | 200.4 | %45.0 | 44/54/57/— | %24.1–%26.3 | 14/0/0 |
| gezegen-384 | deste=172, gezegen=4 | 363.0 | +289.1 | 109.1 | 3.33 | 0.00 | 357.4 | %33.0 | 43/50/61/— | %23.1–%26.4 | 14/0/0 |
| hat-yok | tipAgirlik=0,21,21,21,21,10,0 | 93.6 | +19.7 | 26.9 | 3.48 | 0.04 | 88.2 | %57.0 | 48/—/53/— | %23.5–%26.7 | 13/0/0 |
| gorev-15 | gorevOlasilik=15 | 61.2 | -12.7 | 24.9 | 2.46 | 0.02 | 75.8 | %20.3 | 46/57/51/— | %22.1–%28.9 | 12/2/0 |
| gorev-25 | gorevOlasilik=25 | 82.6 | +8.7 | 25.0 | 3.30 | 0.02 | 87.6 | %57.8 | 44/51/48/— | %22.3–%28.4 | 12/2/0 |

## taban

Bugünkü ayarlar (kural sürümü 10, seviye 1: 96 hücre, deste hücrelerin %45'i = 43, görev ödülü 6, gezegen bonusu ×1,5, delik eşiği 4, bayrak yok): Paket G (deste dengesi %50, deste dengesi %50, ödül 4, bayrak %25) + kural paketi 1 (yumuşak Enerji, bayrak ödülü 2) + eğri paketi (büyütme tabanı 4, +1/40; hat görevi tabanı 2, +1/80); görev %20 (×0,85), enerji %200.

Değişiklik: —. Bot başına 400 oyun, tohum 1000–1399. Süre 40.1 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.0 (4.1) | 54.2 (23.4) | 73.9 (28.8) |
| Skor %10 / ortanca / %90 | 20 / 25 / 30 | 33 / 48 / 88 | 40 / 66 / 114 |
| Skor en düşük–en yüksek | 12–45 | 23–159 | 25–159 |
| Uzunluk ort. (%99 / en çok) | 43.9 (55 / 61) | 70.1 (95 / 95) | 83.3 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 51.1 | %10.8 · 24.9 | %40.8 · 11.7 |
| Görevlerin çoğunu başaran oyun (≥%50): payı · gezegen kaplandı | %0.0 · %0.0 | %9.0 · %63.9 | %31.0 · %72.6 |
| Görevlerin azını başaran oyun (<%30): payı · gezegen kaplandı | %98.8 · %0.0 | %59.8 · %0.0 | %21.8 · %0.0 |
| Kusursuz oranı | %0.0 | %16.0 | %15.8 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.9 | 11.2 / 17.1 | 13.2 / 31.9 |
| 10 karoda doğan görev | 1.38 | 1.42 | 1.48 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.9 / %48.1 / %49.0 (1878) · %3.7 · 11.0 | %36.2 · %31.6 / %49.8 / %18.6 (3212) · %0.9 · 11.9 | %44.9 · %42.2 / %49.8 / %8.0 (3994) · %0.8 · 10.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.2 · %0.7 / %15.8 / %83.5 (139) · %0.0 · 21.0 | %22.0 · %17.7 / %43.7 / %38.6 (254) · %0.0 · 20.5 | %50.3 · %46.6 / %41.6 / %11.9 (320) · %0.0 · 18.2 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.3 · %1.0 / %47.2 / %51.9 (405) · %0.0 · 12.3 | %18.1 · %15.4 / %52.4 / %32.2 (506) · %0.0 · 15.9 | %49.8 · %47.9 / %45.7 / %6.4 (610) · %0.0 · 13.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %26.8 | %28.5 | %22.6 |
| Darboğaz: Üçgen | %21.4 | %23.7 | %25.0 |
| Darboğaz: Kare | %23.7 | %22.5 | %25.3 |
| Darboğaz: Artı | %28.1 | %25.4 | %27.1 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.3 | %36.7 | %33.7 |
| Skorun elektrikten gelen payı | %0.6 | %18.8 | %26.7 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.03 / 0.02 | %0.08 / 0.06 |
| Hiçbir dönüşte konamayan sınır hücresi | %10.7 | %12.7 | %12.7 |
| Erken çöküş | %0.0 | %0.0 | %0.5 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %31.7; deste r² = 0.01; şans r² = 0.01; beceri ×2.96.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %9.8, Uyumcu ↔ ana bot aynı tohum r² 0.16):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 2.8 | 66/71/64/— |
| Erken 11–25 | %100.0 | 72.4 | 17.1 | %10.9 | 6.9 | 6.0 | 55/72/55/— |
| Orta 26–50 | %100.0 | 83.9 | 20.2 | %12.7 | 7.5 | 6.3 | 48/58/57/— |
| Geç 51–80 | %99.0 | 75.7 | 18.7 | %14.4 | 8.0 | 5.7 | 34/40/36/— |
| Uzun 81+ | %64.0 | 31.6 | 8.0 | %17.2 | 25.9 | 3.8 | 6/0/9/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %22.6 / Üçgen %25.0 / Kare %25.3 / Artı %27.1 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.96 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.01 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %44.9 (ham: tamam %42.2, düşen %49.8, sonda açık %8.0; 3994 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %50.3 (ham: tamam %46.6, düşen %41.6, sonda açık %11.9; 320 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %49.8 (ham: tamam %47.9, düşen %45.7, sonda açık %6.4; 610 görev; ayrıca 141 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (13/2127) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.08 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.5 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.21 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.48 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.39 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.7 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %34.3 (1031), Hat %40.0 (85) | ikisi de ≥ %35.0 | UYARI |

## deste-40

Deste hücrelerin %40'ı.

Değişiklik: deste=38. Bot başına 400 oyun, tohum 1000–1399. Süre 37.5 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 21.9 (3.7) | 47.0 (22.2) | 64.5 (29.0) |
| Skor %10 / ortanca / %90 | 17 / 22 / 26 | 28 / 42 / 70 | 35 / 55 / 106 |
| Skor en düşük–en yüksek | 11–40 | 16–159 | 21–159 |
| Uzunluk ort. (%99 / en çok) | 38.8 (50 / 56) | 62.3 (95 / 95) | 76.5 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 56.2 | %7.5 · 32.7 | %28.0 · 18.5 |
| Görevlerin çoğunu başaran oyun (≥%50): payı · gezegen kaplandı | %0.3 · %0.0 | %9.8 · %51.3 | %31.0 · %62.9 |
| Görevlerin azını başaran oyun (<%30): payı · gezegen kaplandı | %99.3 · %0.0 | %60.5 · %0.0 | %23.8 · %0.0 |
| Kusursuz oranı | %0.0 | %15.5 | %15.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.8 | 9.6 / 15.3 | 12.0 / 29.3 |
| 10 karoda doğan görev | 1.42 | 1.43 | 1.48 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.1 · %2.9 / %45.3 / %51.8 (1709) · %4.1 · 10.0 | %37.2 · %31.7 / %46.9 / %21.4 (2872) · %1.0 · 11.4 | %46.4 · %42.6 / %46.6 / %10.7 (3664) · %0.8 · 10.1 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.4 · %0.8 / %14.0 / %85.3 (129) · %0.0 · 21.0 | %23.2 · %18.1 / %37.2 / %44.7 (226) · %0.0 · 20.3 | %52.1 · %45.8 / %37.3 / %16.9 (295) · %0.0 · 17.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.6 · %1.1 / %44.0 / %54.9 (368) · %0.0 · 12.3 | %18.4 · %15.1 / %47.4 / %37.5 (464) · %0.0 · 15.7 | %49.0 · %44.9 / %42.3 / %12.7 (574) · %0.0 · 13.0 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %24.8 | %27.8 | %24.9 |
| Darboğaz: Üçgen | %24.2 | %22.6 | %22.3 |
| Darboğaz: Kare | %26.8 | %23.9 | %26.4 |
| Darboğaz: Artı | %24.2 | %25.7 | %26.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %28.9 | %37.7 | %34.1 |
| Skorun elektrikten gelen payı | %0.8 | %17.8 | %23.0 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.02 / 0.01 | %0.05 / 0.04 |
| Hiçbir dönüşte konamayan sınır hücresi | %10.4 | %12.4 | %12.5 |
| Erken çöküş | %0.0 | %0.3 | %0.3 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %35.1; deste r² = 0.02; şans r² = 0.03; beceri ×2.95.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %6.3, Uyumcu ↔ ana bot aynı tohum r² 0.18):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 2.8 | 66/71/64/— |
| Erken 11–25 | %100.0 | 72.4 | 17.1 | %10.9 | 6.9 | 6.0 | 55/72/54/— |
| Orta 26–50 | %100.0 | 83.8 | 20.2 | %12.7 | 7.5 | 6.2 | 47/56/53/— |
| Geç 51–80 | %93.3 | 76.4 | 18.8 | %14.3 | 8.1 | 5.6 | 34/37/33/— |
| Uzun 81+ | %45.0 | 31.5 | 8.0 | %17.4 | 25.3 | 3.8 | 4/—/4/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.9 / Üçgen %22.3 / Kare %26.4 / Artı %26.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.95 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %46.4 (ham: tamam %42.6, düşen %46.6, sonda açık %10.7; 3664 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %52.1 (ham: tamam %45.8, düşen %37.3, sonda açık %16.9; 295 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %49.0 (ham: tamam %44.9, düşen %42.3, sonda açık %12.7; 574 görev; ayrıca 133 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (12/1955) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.05 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.3 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.50 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.48 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.45 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.5 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %34.2 (793), Hat %36.6 (71) | ikisi de ≥ %35.0 | UYARI |

## deste-50

Deste hücrelerin %50'si.

Değişiklik: deste=48. Bot başına 400 oyun, tohum 1000–1399. Süre 43.4 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 28.2 (4.1) | 63.6 (26.1) | 83.4 (27.1) |
| Skor %10 / ortanca / %90 | 23 / 28 / 33 | 38 / 55 / 106 | 49 / 87 / 117 |
| Skor en düşük–en yüksek | 15–45 | 27–159 | 30–159 |
| Uzunluk ort. (%99 / en çok) | 48.9 (60 / 66) | 77.6 (95 / 95) | 88.5 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 46.1 | %20.5 · 17.4 | %55.8 · 6.5 |
| Görevlerin çoğunu başaran oyun (≥%50): payı · gezegen kaplandı | %0.0 · %0.0 | %9.5 · %78.9 | %31.0 · %85.5 |
| Görevlerin azını başaran oyun (<%30): payı · gezegen kaplandı | %99.3 · %0.0 | %58.3 · %0.9 | %18.5 · %4.1 |
| Kusursuz oranı | %0.0 | %16.5 | %15.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.9 | 12.8 / 18.9 | 14.1 / 33.9 |
| 10 karoda doğan görev | 1.35 | 1.41 | 1.48 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.5 · %2.7 / %51.6 / %45.7 (2053) · %3.6 · 11.2 | %35.0 · %31.6 / %54.3 / %14.2 (3528) · %0.8 · 12.6 | %44.0 · %42.3 / %52.7 / %5.0 (4258) · %0.8 · 10.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.9 · %0.7 / %21.2 / %78.1 (151) · %0.0 · 21.0 | %22.4 · %19.2 / %50.9 / %30.0 (287) · %0.0 · 24.0 | %48.5 · %46.7 / %45.5 / %7.7 (336) · %0.0 · 18.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.5 · %1.1 / %50.7 / %48.2 (442) · %0.0 · 10.6 | %17.9 · %16.2 / %60.2 / %23.6 (555) · %0.0 · 16.6 | %49.2 · %47.0 / %46.9 / %6.1 (642) · %0.0 · 13.5 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %26.6 | %28.1 | %23.1 |
| Darboğaz: Üçgen | %24.8 | %22.4 | %26.3 |
| Darboğaz: Kare | %23.6 | %20.9 | %23.8 |
| Darboğaz: Artı | %25.0 | %28.6 | %26.9 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %26.1 | %36.0 | %32.7 |
| Skorun elektrikten gelen payı | %0.6 | %21.8 | %31.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.04 / 0.03 | %0.12 / 0.10 |
| Hiçbir dönüşte konamayan sınır hücresi | %10.9 | %13.0 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %1.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %29.7; deste r² = 0.01; şans r² = 0.02; beceri ×2.96.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %14.5, Uyumcu ↔ ana bot aynı tohum r² 0.18):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 2.8 | 67/71/65/— |
| Erken 11–25 | %100.0 | 72.4 | 17.1 | %10.9 | 6.9 | 6.0 | 56/72/55/— |
| Orta 26–50 | %100.0 | 83.9 | 20.2 | %12.7 | 7.4 | 6.3 | 49/60/57/— |
| Geç 51–80 | %100.0 | 75.0 | 18.5 | %14.6 | 8.0 | 5.8 | 35/38/36/— |
| Uzun 81+ | %80.3 | 31.2 | 7.9 | %17.5 | 26.7 | 3.9 | 6/0/8/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.1 / Üçgen %26.3 / Kare %23.8 / Artı %26.9 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.96 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %44.0 (ham: tamam %42.3, düşen %52.7, sonda açık %5.0; 4258 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %48.5 (ham: tamam %46.7, düşen %45.5, sonda açık %7.7; 336 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %49.2 (ham: tamam %47.0, düşen %46.9, sonda açık %6.1; 642 görev; ayrıca 147 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (15/2259) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.12 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %1.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.98 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.48 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.32 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %35.2 (1215), Hat %37.5 (104) | ikisi de ≥ %35.0 | GEÇTİ |

## odul-4-deste-52

Kural sürümü 9: görev ödülü 4, deste 52.

Değişiklik: deste=52, gorevOdul=4. Bot başına 400 oyun, tohum 1000–1399. Süre 43.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.7 (4.1) | 59.0 (20.3) | 72.9 (25.0) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 41 / 54 / 85 | 48 / 64 / 108 |
| Skor en düşük–en yüksek | 18–45 | 31–159 | 31–159 |
| Uzunluk ort. (%99 / en çok) | 52.7 (60 / 64) | 76.7 (95 / 95) | 85.6 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.3 | %9.5 · 18.3 | %32.3 · 9.4 |
| Görevlerin çoğunu başaran oyun (≥%50): payı · gezegen kaplandı | %0.0 · %0.0 | %9.3 · %56.8 | %32.3 · %65.1 |
| Görevlerin azını başaran oyun (<%30): payı · gezegen kaplandı | %99.5 · %0.0 | %55.3 · %0.0 | %18.5 · %0.0 |
| Kusursuz oranı | %0.0 | %16.5 | %16.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 12.7 / 12.7 | 13.7 / 22.0 |
| 10 karoda doğan görev | 1.34 | 1.41 | 1.48 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.3 · %2.6 / %53.7 / %43.6 (2191) · %3.4 · 12.2 | %36.2 · %32.1 / %51.8 / %16.1 (3488) · %0.8 · 12.6 | %45.4 · %42.7 / %49.6 / %7.8 (4110) · %0.7 · 10.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.6 / %22.6 / %76.7 (159) · %0.0 · 21.0 | %23.9 · %20.1 / %46.1 / %33.8 (284) · %0.0 · 23.6 | %51.4 · %46.1 / %39.7 / %14.2 (330) · %0.0 · 18.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.3 · %1.1 / %51.8 / %47.1 (473) · %0.0 · 10.6 | %18.7 · %16.6 / %57.0 / %26.3 (547) · %0.0 · 17.2 | %49.3 · %46.9 / %45.6 / %7.5 (625) · %0.0 · 13.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %25.9 | %28.9 | %24.6 |
| Darboğaz: Üçgen | %22.9 | %22.0 | %25.4 |
| Darboğaz: Kare | %23.5 | %20.8 | %23.9 |
| Darboğaz: Artı | %27.7 | %28.3 | %26.1 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.7 | %36.1 | %33.3 |
| Skorun elektrikten gelen payı | %0.7 | %18.9 | %24.5 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.02 / 0.01 | %0.06 / 0.05 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.0 | %13.0 | %12.8 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.01; şans r² = 0.02; beceri ×2.38.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %1.8, Uyumcu ↔ ana bot aynı tohum r² 0.14):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 2.0 | 67/71/65/— |
| Erken 11–25 | %100.0 | 72.4 | 17.1 | %10.9 | 6.9 | 4.5 | 56/72/55/— |
| Orta 26–50 | %100.0 | 83.9 | 20.2 | %12.7 | 7.4 | 4.8 | 49/60/56/— |
| Geç 51–80 | %100.0 | 75.3 | 18.6 | %14.6 | 8.0 | 4.5 | 35/39/35/— |
| Uzun 81+ | %68.8 | 32.8 | 8.4 | %17.5 | 22.7 | 3.0 | 5/0/4/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.6 / Üçgen %25.4 / Kare %23.9 / Artı %26.1 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.38 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %45.4 (ham: tamam %42.7, düşen %49.6, sonda açık %7.8; 4110 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %51.4 (ham: tamam %46.1, düşen %39.7, sonda açık %14.2; 330 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %49.3 (ham: tamam %46.9, düşen %45.6, sonda açık %7.5; 625 görev; ayrıca 144 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (13/2199) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.06 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.48 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.34 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.8 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %34.8 (1136), Hat %38.6 (88) | ikisi de ≥ %35.0 | UYARI |

## delik-5

Delik eşiği 5 (kural sürümü 8): yalnızca tamamen çevrili hücrede hat serbest.

Değişiklik: delikKomsu=5. Bot başına 400 oyun, tohum 1000–1399. Süre 40.0 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 24.9 (3.9) | 51.7 (19.3) | 66.2 (24.6) |
| Skor %10 / ortanca / %90 | 20 / 25 / 30 | 33 / 48 / 75 | 40 / 60 / 102 |
| Skor en düşük–en yüksek | 12–40 | 23–133 | 24–153 |
| Uzunluk ort. (%99 / en çok) | 43.9 (55 / 55) | 69.1 (95 / 95) | 81.9 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 51.1 | %5.8 · 25.9 | %21.8 · 13.2 |
| Görevlerin çoğunu başaran oyun (≥%50): payı · gezegen kaplandı | %0.0 · %0.0 | %10.8 · %37.2 | %33.0 · %47.0 |
| Görevlerin azını başaran oyun (<%30): payı · gezegen kaplandı | %99.8 · %0.0 | %59.5 · %0.0 | %23.0 · %0.0 |
| Kusursuz oranı | %0.0 | %15.7 | %15.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.9 | 10.8 / 16.4 | 12.9 / 30.4 |
| 10 karoda doğan görev | 1.37 | 1.40 | 1.46 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.4 · %2.6 / %47.5 / %50.0 (1867) · %0.0 · 11.0 | %35.9 · %31.0 / %48.0 / %21.0 (3118) · %0.8 · 11.9 | %44.1 · %40.9 / %48.7 / %10.4 (3852) · %0.8 · 10.2 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.6 · %2.8 / %10.6 / %86.5 (141) · %0.0 · 18.0 | %25.3 · %19.4 / %25.0 / %55.6 (248) · %0.0 · 23.9 | %58.9 · %52.0 / %28.2 / %19.7 (319) · %0.0 · 18.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.7 · %1.2 / %45.5 / %53.2 (404) · %0.0 · 15.2 | %18.5 · %16.0 / %51.5 / %32.6 (513) · %0.0 · 18.2 | %50.1 · %46.6 / %42.0 / %11.3 (609) · %0.0 · 12.0 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %28.3 | %25.9 | %22.2 |
| Darboğaz: Üçgen | %22.0 | %26.3 | %21.3 |
| Darboğaz: Kare | %22.9 | %22.6 | %27.3 |
| Darboğaz: Artı | %26.8 | %25.3 | %29.1 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.4 | %36.1 | %33.6 |
| Skorun elektrikten gelen payı | %0.6 | %17.9 | %21.0 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.65 / 0.40 | %2.14 / 1.61 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.9 | %15.3 | %16.1 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %31.7; deste r² = 0.01; şans r² = 0.01; beceri ×2.65.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %6.3, Uyumcu ↔ ana bot aynı tohum r² 0.12):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.3 | 4.3 | 2.8 | 64/88/61/— |
| Erken 11–25 | %100.0 | 72.2 | 17.2 | %11.8 | 6.9 | 5.9 | 54/74/56/— |
| Orta 26–50 | %100.0 | 84.3 | 20.9 | %14.8 | 7.5 | 6.1 | 46/64/52/— |
| Geç 51–80 | %98.3 | 73.9 | 19.4 | %19.2 | 8.0 | 5.7 | 33/45/41/— |
| Uzun 81+ | %60.5 | 22.3 | 7.6 | %37.1 | 14.9 | 2.7 | 6/—/8/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %22.2 / Üçgen %21.3 / Kare %27.3 / Artı %29.1 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.65 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.01 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %44.1 (ham: tamam %40.9, düşen %48.7, sonda açık %10.4; 3852 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %58.9 (ham: tamam %52.0, düşen %28.2, sonda açık %19.7; 319 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %50.1 (ham: tamam %46.6, düşen %42.0, sonda açık %11.3; 609 görev; ayrıca 124 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (13/2027) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %2.14 | ≤ %0.5 | KALDI |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.21 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.46 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.37 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %16.1 | ≤ %15.0 | UYARI |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %32.6 (933), Hat %44.7 (85) | ikisi de ≥ %35.0 | UYARI |

## gezegen-bonus-yok

Gezegeni kaplamanın bonusu yok (×1).

Değişiklik: gezegenBonus=100. Bot başına 400 oyun, tohum 1000–1399. Süre 39.1 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.0 (4.1) | 50.3 (15.0) | 59.8 (14.3) |
| Skor %10 / ortanca / %90 | 20 / 25 / 30 | 33 / 48 / 71 | 40 / 60 / 78 |
| Skor en düşük–en yüksek | 12–45 | 23–106 | 25–106 |
| Uzunluk ort. (%99 / en çok) | 43.9 (55 / 61) | 70.1 (95 / 95) | 83.3 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 51.1 | %10.8 · 24.9 | %40.8 · 11.7 |
| Görevlerin çoğunu başaran oyun (≥%50): payı · gezegen kaplandı | %0.0 · %0.0 | %9.0 · %63.9 | %31.0 · %72.6 |
| Görevlerin azını başaran oyun (<%30): payı · gezegen kaplandı | %98.8 · %0.0 | %59.8 · %0.0 | %21.8 · %0.0 |
| Kusursuz oranı | %0.0 | %16.0 | %15.8 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.9 | 11.2 / 17.1 | 13.2 / 31.9 |
| 10 karoda doğan görev | 1.38 | 1.42 | 1.48 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.9 / %48.1 / %49.0 (1878) · %3.7 · 11.0 | %36.2 · %31.6 / %49.8 / %18.6 (3212) · %0.9 · 11.9 | %44.9 · %42.2 / %49.8 / %8.0 (3994) · %0.8 · 10.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.2 · %0.7 / %15.8 / %83.5 (139) · %0.0 · 21.0 | %22.0 · %17.7 / %43.7 / %38.6 (254) · %0.0 · 20.5 | %50.3 · %46.6 / %41.6 / %11.9 (320) · %0.0 · 18.2 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.3 · %1.0 / %47.2 / %51.9 (405) · %0.0 · 12.3 | %18.1 · %15.4 / %52.4 / %32.2 (506) · %0.0 · 15.9 | %49.8 · %47.9 / %45.7 / %6.4 (610) · %0.0 · 13.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %26.8 | %28.5 | %22.6 |
| Darboğaz: Üçgen | %21.4 | %23.7 | %25.0 |
| Darboğaz: Kare | %23.7 | %22.5 | %25.3 |
| Darboğaz: Artı | %28.1 | %25.4 | %27.1 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.3 | %36.7 | %33.7 |
| Skorun elektrikten gelen payı | %0.6 | %16.0 | %15.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.03 / 0.02 | %0.08 / 0.06 |
| Hiçbir dönüşte konamayan sınır hücresi | %10.7 | %12.7 | %12.7 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %31.7; deste r² = 0.02; şans r² = 0.03; beceri ×2.39.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %5.5, Uyumcu ↔ ana bot aynı tohum r² 0.22):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 2.8 | 66/71/64/— |
| Erken 11–25 | %100.0 | 72.4 | 17.1 | %10.9 | 6.9 | 6.0 | 55/72/55/— |
| Orta 26–50 | %100.0 | 83.9 | 20.2 | %12.7 | 7.5 | 6.3 | 48/58/57/— |
| Geç 51–80 | %99.0 | 75.7 | 18.7 | %14.4 | 8.0 | 5.7 | 34/40/36/— |
| Uzun 81+ | %64.0 | 31.6 | 8.0 | %17.2 | 7.9 | 3.8 | 6/0/9/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %22.6 / Üçgen %25.0 / Kare %25.3 / Artı %27.1 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.39 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %44.9 (ham: tamam %42.2, düşen %49.8, sonda açık %8.0; 3994 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %50.3 (ham: tamam %46.6, düşen %41.6, sonda açık %11.9; 320 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %49.8 (ham: tamam %47.9, düşen %45.7, sonda açık %6.4; 610 görev; ayrıca 141 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (13/2127) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.08 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.21 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.48 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.24 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.7 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %34.3 (1031), Hat %40.0 (85) | ikisi de ≥ %35.0 | UYARI |

## gezegen-216

Seviye 2: 216 hücrelik gezegen, deste %45 (97).

Değişiklik: deste=97, gezegen=3. Bot başına 400 oyun, tohum 1000–1399. Süre 150.0 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 59.9 (5.4) | 154.7 (50.3) | 198.2 (61.6) |
| Skor %10 / ortanca / %90 | 54 / 59 / 67 | 104 / 144 / 232 | 124 / 183 / 282 |
| Skor en düşük–en yüksek | 43–80 | 66–324 | 90–367 |
| Uzunluk ort. (%99 / en çok) | 98.3 (109 / 115) | 174.9 (215 / 215) | 200.4 (215 / 215) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 116.8 | %10.5 · 40.1 | %45.0 · 14.6 |
| Görevlerin çoğunu başaran oyun (≥%50): payı · gezegen kaplandı | %0.0 · %0.0 | %1.8 · %57.1 | %29.3 · %87.2 |
| Görevlerin azını başaran oyun (<%30): payı · gezegen kaplandı | %100.0 · %0.0 | %52.3 · %0.5 | %7.0 · %0.0 |
| Kusursuz oranı | %0.0 | %23.3 | %19.4 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 1.2 | 40.7 / 38.1 | 38.9 / 72.3 |
| 10 karoda doğan görev | 1.15 | 1.20 | 1.35 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.1 · %1.9 / %59.9 / %38.2 (3526) · %0.0 · 24.1 | %33.5 · %31.6 / %56.0 / %12.4 (6969) · %0.8 · 20.0 | %43.8 · %42.7 / %52.8 / %4.6 (8878) · %0.7 · 16.4 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.2 · %1.0 / %33.2 / %65.7 (289) · %0.0 · 31.0 | %27.0 · %25.2 / %47.5 / %27.3 (528) · %0.0 · 46.1 | %53.5 · %51.6 / %42.2 / %6.2 (673) · %0.0 · 25.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.8 · %1.7 / %60.0 / %38.3 (707) · %0.0 · 20.1 | %23.2 · %21.9 / %60.7 / %17.5 (928) · %0.0 · 32.5 | %56.6 · %55.1 / %40.2 / %4.7 (1247) · %0.0 · 15.8 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %24.3 | %23.9 | %26.3 |
| Darboğaz: Üçgen | %28.7 | %24.1 | %24.4 |
| Darboğaz: Kare | %20.5 | %24.0 | %25.3 |
| Darboğaz: Artı | %26.5 | %28.0 | %24.1 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %18.3 | %28.0 | %26.9 |
| Skorun elektrikten gelen payı | %1.0 | %26.5 | %32.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.04 / 0.06 | %0.09 / 0.18 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.7 | %13.6 | %13.3 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %20.3; deste r² = 0.01; şans r² = 0.02; beceri ×3.31.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.0, Uyumcu ↔ ana bot aynı tohum r² 0.05):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.7 | 10.6 | %6.1 | 4.3 | 2.9 | 69/85/64/— |
| Erken 11–25 | %100.0 | 81.5 | 19.0 | %9.9 | 6.8 | 6.2 | 63/84/74/— |
| Orta 26–50 | %100.0 | 108.3 | 25.8 | %11.6 | 7.4 | 6.7 | 59/79/67/— |
| Geç 51–80 | %100.0 | 125.3 | 30.2 | %12.6 | 8.0 | 6.4 | 52/72/64/— |
| Uzun 81+ | %100.0 | 114.8 | 28.3 | %14.4 | 11.7 | 5.2 | 32/32/47/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %26.3 / Üçgen %24.4 / Kare %25.3 / Artı %24.1 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×3.31 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %43.8 (ham: tamam %42.7, düşen %52.8, sonda açık %4.6; 8878 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %53.5 (ham: tamam %51.6, düşen %42.2, sonda açık %6.2; 673 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %56.6 (ham: tamam %55.1, düşen %40.2, sonda açık %4.7; 1247 görev; ayrıca 373 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (26/4823) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.09 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.22 (215 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.35 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.31 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.3 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %52.3 (1342), Hat %72.3 (119) | ikisi de ≥ %35.0 | GEÇTİ |

## gezegen-384

Seviye 3: 384 hücrelik gezegen, deste %45 (172).

Değişiklik: deste=172, gezegen=4. Bot başına 400 oyun, tohum 1000–1399. Süre 382.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 109.1 (7.6) | 313.3 (82.2) | 363.0 (104.5) |
| Skor %10 / ortanca / %90 | 99 / 109 / 119 | 237 / 297 / 380 | 255 / 322 / 523 |
| Skor en düşük–en yüksek | 89–131 | 174–639 | 196–622 |
| Uzunluk ort. (%99 / en çok) | 173.7 (184 / 185) | 325.2 (383 / 383) | 357.4 (383 / 383) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 209.3 | %8.8 · 57.9 | %33.0 · 25.6 |
| Görevlerin çoğunu başaran oyun (≥%50): payı · gezegen kaplandı | %0.0 · %0.0 | %0.5 · %50.0 | %21.0 · %75.0 |
| Görevlerin azını başaran oyun (<%30): payı · gezegen kaplandı | %100.0 · %0.0 | %53.5 · %0.5 | %3.5 · %0.0 |
| Kusursuz oranı | %0.0 | %28.9 | %21.6 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.1 / 1.6 | 93.8 / 60.5 | 77.0 / 114.1 |
| 10 karoda doğan görev | 0.99 | 1.04 | 1.20 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.5 · %1.5 / %66.7 / %31.8 (5443) · %1.3 · 36.6 | %31.9 · %30.8 / %59.3 / %9.9 (11360) · %0.5 · 30.6 | %42.7 · %41.8 / %53.6 / %4.6 (14248) · %0.5 · 24.4 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.3 · %1.2 / %40.4 / %58.3 (408) · %0.0 · 73.4 | %24.6 · %23.7 / %58.2 / %18.1 (845) · %0.0 · 60.7 | %50.4 · %49.1 / %43.2 / %7.7 (1067) · %0.0 · 36.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.2 · %2.1 / %64.5 / %33.4 (1049) · %0.0 · 36.8 | %24.7 · %24.1 / %64.9 / %11.0 (1380) · %0.0 · 45.0 | %61.2 · %60.6 / %37.5 / %2.0 (1866) · %0.0 · 17.5 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %27.5 | %26.1 | %24.5 |
| Darboğaz: Üçgen | %22.3 | %24.1 | %23.1 |
| Darboğaz: Kare | %25.3 | %25.1 | %26.0 |
| Darboğaz: Artı | %25.0 | %24.6 | %26.4 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %13.9 | %21.7 | %21.1 |
| Skorun elektrikten gelen payı | %1.1 | %31.8 | %33.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.02 / 0.05 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.9 | %13.7 | %13.6 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %15.0; deste r² = 0.00; şans r² = 0.00; beceri ×3.33.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %0.0, Uyumcu ↔ ana bot aynı tohum r² 0.09):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.7 | 10.7 | %6.2 | 4.3 | 2.7 | 66/91/63/— |
| Erken 11–25 | %100.0 | 82.7 | 19.3 | %10.0 | 6.9 | 6.1 | 64/76/69/— |
| Orta 26–50 | %100.0 | 115.6 | 27.5 | %11.4 | 7.5 | 6.8 | 61/83/63/— |
| Geç 51–80 | %100.0 | 144.9 | 34.8 | %12.1 | 7.9 | 6.4 | 55/71/69/— |
| Uzun 81+ | %100.0 | 168.6 | 41.4 | %14.0 | 11.0 | 5.2 | 36/40/59/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.5 / Üçgen %23.1 / Kare %26.0 / Artı %26.4 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×3.33 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.00 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %42.7 (ham: tamam %41.8, düşen %53.6, sonda açık %4.6; 14248 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %50.4 (ham: tamam %49.1, düşen %43.2, sonda açık %7.7; 1067 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %61.2 (ham: tamam %60.6, düşen %37.5, sonda açık %2.0; 1866 görev; ayrıca 642 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (31/7609) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.02 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.23 (383 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.20 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.6 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %54.8 (1288), Hat %70.7 (116) | ikisi de ≥ %35.0 | GEÇTİ |

## hat-yok

Değişiklik: tipAgirlik=0,21,21,21,21,10,0. Bot başına 400 oyun, tohum 1000–1399. Süre 45.1 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 26.9 (3.7) | 74.1 (33.7) | 93.6 (31.2) |
| Skor %10 / ortanca / %90 | 22 / 27 / 32 | 40 / 65 / 126 | 52 / 99 / 135 |
| Skor en düşük–en yüksek | 13–38 | 26–192 | 30–168 |
| Uzunluk ort. (%99 / en çok) | 43.6 (49 / 49) | 76.1 (95 / 95) | 88.2 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 51.4 | %24.0 · 18.9 | %57.0 · 6.8 |
| Görevlerin çoğunu başaran oyun (≥%50): payı · gezegen kaplandı | %0.0 · %0.0 | %11.0 · %79.5 | %40.8 · %82.8 |
| Görevlerin azını başaran oyun (<%30): payı · gezegen kaplandı | %100.0 · %0.0 | %46.5 · %0.0 | %12.3 · %0.0 |
| Kusursuz oranı | %0.0 | %18.3 | %17.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 13.9 / 21.5 | 15.0 / 38.0 |
| 10 karoda doğan görev | 1.41 | 1.43 | 1.52 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.6 · %1.9 / %47.2 / %50.9 (2030) · %2.6 · 14.2 | %38.3 · %34.4 / %51.1 / %14.6 (3807) · %1.0 · 11.9 | %48.3 · %46.6 / %48.9 / %4.5 (4689) · %1.3 · 9.8 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.3 · %0.2 / %42.9 / %56.8 (424) · %0.0 · 7.0 | %25.2 · %22.7 / %58.2 / %19.0 (546) · %0.0 · 15.3 | %52.6 · %50.7 / %44.1 / %5.1 (682) · %0.0 · 11.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %24.0 | %27.1 | %24.6 |
| Darboğaz: Üçgen | %25.6 | %21.4 | %23.5 |
| Darboğaz: Kare | %26.7 | %24.6 | %26.7 |
| Darboğaz: Artı | %23.8 | %26.9 | %25.2 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.3 | %34.8 | %32.7 |
| Skorun elektrikten gelen payı | %0.9 | %28.1 | %34.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %0.0 | %0.0 | %0.0 |
| Erken çöküş | %0.0 | %0.0 | %1.8 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.2; deste r² = 0.04; şans r² = 0.04; beceri ×3.48.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %18.3, Uyumcu ↔ ana bot aynı tohum r² 0.12):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 52.1 | 10.4 | %0.0 | 4.7 | 3.3 | 71/—/62/— |
| Erken 11–25 | %100.0 | 82.6 | 16.5 | %0.0 | 7.7 | 7.0 | 64/—/63/— |
| Orta 26–50 | %100.0 | 97.8 | 19.6 | %0.0 | 8.5 | 7.1 | 54/—/62/— |
| Geç 51–80 | %99.5 | 88.0 | 17.6 | %0.0 | 8.6 | 6.1 | 38/—/42/— |
| Uzun 81+ | %79.0 | 39.0 | 7.8 | %0.0 | 31.0 | 4.3 | 10/—/15/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.6 / Üçgen %23.5 / Kare %26.7 / Artı %25.2 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×3.48 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %48.3 (ham: tamam %46.6, düşen %48.9, sonda açık %4.5; 4689 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D4.3 Enerji görevi başarısı (Planlayici) | %52.6 (ham: tamam %50.7, düşen %44.1, sonda açık %5.1; 682 görev; ayrıca 188 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %1.1 (29/2531) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %1.8 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.21 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.52 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.33 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %0.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %38.0 (1346), Hat %0.0 (0) | ikisi de ≥ %35.0 | GEÇTİ |

## gorev-15

Değişiklik: gorevOlasilik=15. Bot başına 400 oyun, tohum 1000–1399. Süre 36.4 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 24.9 (3.9) | 48.5 (19.4) | 61.2 (26.8) |
| Skor %10 / ortanca / %90 | 20 / 25 / 30 | 31 / 44 / 69 | 34 / 54 / 105 |
| Skor en düşük–en yüksek | 12–40 | 22–159 | 25–147 |
| Uzunluk ort. (%99 / en çok) | 43.6 (49 / 55) | 65.2 (95 / 95) | 75.8 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 51.4 | %5.5 · 29.8 | %20.3 · 19.2 |
| Görevlerin çoğunu başaran oyun (≥%50): payı · gezegen kaplandı | %0.3 · %0.0 | %12.5 · %30.0 | %39.3 · %41.4 |
| Görevlerin azını başaran oyun (<%30): payı · gezegen kaplandı | %98.8 · %0.0 | %57.5 · %0.0 | %29.0 · %0.0 |
| Kusursuz oranı | %0.0 | %15.7 | %15.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 10.2 / 12.5 | 11.9 / 22.7 |
| 10 karoda doğan görev | 1.09 | 1.11 | 1.16 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.5 · %2.6 / %47.5 / %49.9 (1464) · %5.3 · 10.1 | %37.7 · %32.1 / %46.3 / %21.6 (2322) · %0.9 · 11.4 | %46.1 · %41.8 / %46.3 / %11.9 (2817) · %0.8 · 9.7 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.5 · %0.9 / %13.7 / %85.5 (117) · %0.0 · 21.0 | %19.0 · %15.1 / %38.5 / %46.4 (179) · %0.0 · 20.6 | %56.5 · %48.5 / %32.2 / %19.3 (233) · %0.0 · 18.6 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.3 · %0.9 / %45.1 / %54.0 (328) · %0.0 · 13.7 | %17.7 · %14.6 / %47.2 / %38.2 (398) · %0.0 · 15.8 | %51.2 · %46.0 / %39.8 / %14.2 (480) · %0.0 · 12.5 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %26.9 | %27.3 | %23.1 |
| Darboğaz: Üçgen | %22.3 | %23.3 | %22.1 |
| Darboğaz: Kare | %23.1 | %22.5 | %26.0 |
| Darboğaz: Artı | %27.8 | %26.9 | %28.9 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %37.5 | %34.6 |
| Skorun elektrikten gelen payı | %0.6 | %17.3 | %20.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.02 / 0.01 | %0.05 / 0.04 |
| Hiçbir dönüşte konamayan sınır hücresi | %10.7 | %12.5 | %12.5 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %31.7; deste r² = 0.02; şans r² = 0.02; beceri ×2.46.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %6.3, Uyumcu ↔ ana bot aynı tohum r² 0.18):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 2.2 | 65/78/60/— |
| Erken 11–25 | %100.0 | 72.3 | 17.1 | %10.9 | 6.9 | 5.0 | 54/73/57/— |
| Orta 26–50 | %100.0 | 83.9 | 20.3 | %13.0 | 7.5 | 5.3 | 46/60/58/— |
| Geç 51–80 | %97.0 | 76.5 | 18.8 | %14.2 | 8.0 | 4.8 | 35/42/32/— |
| Uzun 81+ | %40.5 | 32.6 | 8.2 | %16.2 | 23.7 | 3.2 | 9/—/—/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.1 / Üçgen %22.1 / Kare %26.0 / Artı %28.9 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.46 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %46.1 (ham: tamam %41.8, düşen %46.3, sonda açık %11.9; 2817 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %56.5 (ham: tamam %48.5, düşen %32.2, sonda açık %19.3; 233 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %51.2 (ham: tamam %46.0, düşen %39.8, sonda açık %14.2; 480 görev; ayrıca 93 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (10/1511) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.05 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.21 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.16 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.44 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.5 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %34.7 (597), Hat %41.7 (48) | ikisi de ≥ %35.0 | UYARI |

## gorev-25

Değişiklik: gorevOlasilik=25. Bot başına 400 oyun, tohum 1000–1399. Süre 40.6 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.0 (4.1) | 60.8 (26.8) | 82.6 (28.5) |
| Skor %10 / ortanca / %90 | 20 / 25 / 30 | 34 / 54 / 103 | 46 / 88 / 118 |
| Skor en düşük–en yüksek | 12–45 | 27–159 | 24–159 |
| Uzunluk ort. (%99 / en çok) | 43.9 (55 / 61) | 74.9 (95 / 95) | 87.6 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 51.1 | %18.0 · 20.2 | %57.8 · 7.4 |
| Görevlerin çoğunu başaran oyun (≥%50): payı · gezegen kaplandı | %0.0 · %0.0 | %7.3 · %89.7 | %30.5 · %92.6 |
| Görevlerin azını başaran oyun (<%30): payı · gezegen kaplandı | %100.0 · %0.0 | %61.0 · %1.2 | %17.8 · %1.4 |
| Kusursuz oranı | %0.0 | %16.3 | %15.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.9 | 12.2 / 21.8 | 13.6 / 39.8 |
| 10 karoda doğan görev | 1.64 | 1.66 | 1.76 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.3 · %2.5 / %48.8 / %48.7 (2234) · %3.6 · 11.4 | %35.4 · %31.8 / %52.8 / %15.5 (4025) · %0.9 · 12.1 | %43.8 · %42.0 / %52.6 / %5.4 (4982) · %0.9 · 10.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.9 · %1.1 / %14.4 / %84.5 (174) · %0.0 · 13.5 | %25.4 · %21.4 / %46.4 / %32.2 (323) · %0.0 · 23.2 | %50.9 · %48.6 / %44.1 / %7.2 (401) · %0.0 · 18.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.4 · %1.1 / %48.8 / %50.1 (473) · %0.0 · 10.2 | %19.1 · %17.2 / %57.7 / %25.1 (629) · %0.0 · 18.0 | %48.4 · %47.3 / %49.0 / %3.8 (772) · %0.0 · 13.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %26.5 | %29.5 | %25.9 |
| Darboğaz: Üçgen | %21.5 | %22.3 | %23.5 |
| Darboğaz: Kare | %23.8 | %23.1 | %22.3 |
| Darboğaz: Artı | %28.1 | %25.1 | %28.4 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %35.9 | %33.4 |
| Skorun elektrikten gelen payı | %0.6 | %21.3 | %31.1 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.04 / 0.03 | %0.17 / 0.14 |
| Hiçbir dönüşte konamayan sınır hücresi | %10.7 | %12.9 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %2.8 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %31.7; deste r² = 0.01; şans r² = 0.02; beceri ×3.30.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %18.3, Uyumcu ↔ ana bot aynı tohum r² 0.15):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 3.2 | 67/73/61/— |
| Erken 11–25 | %100.0 | 72.3 | 17.0 | %10.9 | 6.8 | 7.0 | 57/67/56/— |
| Orta 26–50 | %100.0 | 84.0 | 20.3 | %12.7 | 7.4 | 7.0 | 48/62/57/— |
| Geç 51–80 | %99.8 | 75.0 | 18.6 | %14.8 | 7.9 | 6.4 | 33/42/39/— |
| Uzun 81+ | %76.0 | 30.9 | 7.8 | %17.0 | 27.1 | 4.4 | 9/0/8/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.9 / Üçgen %23.5 / Kare %22.3 / Artı %28.4 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×3.30 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %43.8 (ham: tamam %42.0, düşen %52.6, sonda açık %5.4; 4982 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %50.9 (ham: tamam %48.6, düşen %44.1, sonda açık %7.2; 401 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %48.4 (ham: tamam %47.3, düşen %49.0, sonda açık %3.8; 772 görev; ayrıca 170 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (18/2653) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.17 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %2.8 | ≤ %2.0 | UYARI |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.21 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.76 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.35 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %32.8 (1379), Hat %42.1 (114) | ikisi de ≥ %35.0 | UYARI |

## Ölçülerin tanımı

- **Skor:** oyun sonunda dört ihtiyacın en düşüğü. **Uzunluk:** konan karo.
- **Beceri ×:** ana bot / Rastgele ortalama skor. Yerleştirme kararının ne kadar önemli olduğu.
- **Şans r²:** aynı tohumla (aynı desteyle) oynayan Rastgele ve ana botun skorları arasındaki korelasyonun karesi. 1'e yakınsa sonucu deste belirliyor, oyuncu değil.
- **Deste r²:** başlangıç destesinde en az bulunan ihtiyacın kenar sayısı ile ana bot skoru arasındaki r².
- **Görev başarısı:** tamamlanan / (tamamlanan + düşen + oyun sonunda en az 20 hamledir açık olan); B Büyütme, H Hat, E Enerji, Bay bayrak. Oyun sonunda yeni doğmuş, süresi yetmemiş görev sayılmaz (konsey). Ham oranlar senaryo ayrıntısında. Enerjili gruba konan Enerji görevi kural gereği Büyütme'ye döner ve Büyütme sayılır; sayısı Enerji denetiminde ayrıca yazılır.
- **Anında:** görevin haritaya çıktığı hamlede tamamlanması (bedava ödül).
- **Erken çöküş:** skoru o botun ortancasının %40'ından düşük oyun. **Kaçak uzama:** %99 dilim oyun uzunluğunun desteye oranı.
- **Evreler:** Açılış 1–10, Erken 11–25, Orta 26–50, Geç 51–80, Uzun 81+ (konmuş karo). Görev başarısı görevin doğduğu evreye göre; **zorluk eğrisi (D12)** geç oyunda doğan Büyütme ve Hat görevlerinin başarısıdır.
- **Sınır:** botlar alta göndermeyi yalnızca karo hiçbir yere konamıyorsa kullanır (pratikte hiç); alta gönderme hakkının etkisi bu yüzden ölçülemez. Planlayıcı bütün seçenekleri koyup geri alarak tek hamle ileri bakar.
