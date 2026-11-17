# Denge laboratuvarı raporu

Tarih: 2026-11-17. Senaryo dosyası: `claude/Denge/Senaryolar.ini`. 54 senaryo, 162000 bot oyunu, 461 sn. Kural sürümü 6.

Ana bot: Planlayıcı (görev ve kusursuzu önceden gören iyi oyuncu); Rastgele alt sınır, Uyumcu orta. Bütün botlar ve senaryolar aynı tohumlarla oynar (eşli karşılaştırma). Denetimlerin eşikleri `BalanceTargets` içinde; tanımlar raporun sonunda.

## Özet

| Senaryo | Değişiklik | Skor (ana) | Δ taban | Rastgele | Beceri × | Şans r² | Uzunluk | Görev başarısı B/H/E/Bay | Darboğaz en az–en çok | Geçti/Uyarı/Kaldı |
|---|---|---|---|---|---|---|---|---|---|---|
| taban | — | 63.5 | — | 30.4 | 2.09 | 0.04 | 76.9 | 60/68/62/92 | %24.1–%25.9 | 14/1/0 |
| kural-5 | buyutmeAdim=25, hatGorevAdim=40 | 62.2 | -1.3 | 30.4 | 2.05 | 0.04 | 75.8 | 59/60/63/91 | %23.3–%26.6 | 13/1/1 |
| kural-4 | bayrakOdul=-1, buyutmeAdim=25, enerjiKosul=0, hatGorevAdim=40 | 61.5 | -2.0 | 30.4 | 2.02 | 0.05 | 74.9 | 59/61/19/92 | %23.8–%27.4 | 12/3/0 |
| eski-taban | bayrak=50, bayrakOdul=-1, buyutmeAdim=25, deste=40, desteDengesi=0, enerjiKosul=0, gorevOdul=5, hatGorevAdim=40 | 64.4 | +0.8 | 22.1 | 2.91 | 0.03 | 84.9 | 57/61/25/92 | %22.2–%27.4 | 11/3/1 |
| deste-30 | deste=30 | 38.5 | -25.0 | 19.3 | 2.00 | 0.05 | 49.8 | 63/64/58/93 | %24.1–%26.4 | 13/2/0 |
| deste-50 | deste=50 | 72.2 | +8.6 | 34.2 | 2.11 | 0.04 | 86.0 | 59/69/63/91 | %23.2–%25.7 | 14/1/0 |
| deste-60 | deste=60 | 89.9 | +26.3 | 41.7 | 2.15 | 0.05 | 103.7 | 58/67/65/92 | %22.5–%27.5 | 14/1/0 |
| deste-dengesi-0 | desteDengesi=0 | 58.1 | -5.4 | 25.4 | 2.29 | 0.07 | 78.5 | 60/71/62/92 | %22.4–%27.1 | 14/1/0 |
| deste-dengesi-100 | desteDengesi=100 | 65.1 | +1.6 | 31.8 | 2.05 | 0.05 | 76.6 | 59/69/64/91 | %23.8–%26.2 | 14/1/0 |
| tek-tip-agir | tipSayisiAgirlik=10,65,17,6,2 | 58.9 | -4.6 | 28.1 | 2.10 | 0.05 | 80.7 | 65/64/51/92 | %22.3–%27.5 | 13/2/0 |
| cok-tip-agir | tipSayisiAgirlik=5,35,35,18,7 | 76.4 | +12.8 | 35.3 | 2.16 | 0.04 | 73.7 | 52/74/73/94 | %24.4–%26.1 | 13/2/0 |
| notr-az | tipSayisiAgirlik=4,52,30,11,3 | 72.9 | +9.4 | 33.0 | 2.21 | 0.04 | 79.6 | 60/74/67/92 | %23.4–%26.1 | 14/1/0 |
| simsek-az | tipAgirlik=0,22,22,22,22,6,6 | 62.1 | -1.4 | 31.9 | 1.94 | 0.04 | 76.6 | 60/72/51/91 | %23.6–%27.6 | 14/1/0 |
| simsek-cok | tipAgirlik=0,19,19,19,19,18,6 | 67.7 | +4.2 | 28.1 | 2.41 | 0.05 | 78.5 | 60/71/73/92 | %24.5–%25.9 | 14/1/0 |
| hat-yok | tipAgirlik=0,21,21,21,21,10,0 | 82.1 | +18.6 | 33.1 | 2.48 | 0.02 | 86.0 | 64/—/69/100 | %22.3–%26.7 | 12/1/1 |
| hat-az | tipAgirlik=0,21,21,21,21,10,3 | 68.3 | +4.7 | 31.6 | 2.16 | 0.05 | 78.2 | 60/51/64/93 | %22.7–%26.3 | 13/2/0 |
| hat-cok | tipAgirlik=0,20,20,20,20,10,12 | 58.9 | -4.7 | 28.3 | 2.08 | 0.07 | 77.4 | 56/83/60/91 | %24.0–%26.0 | 13/2/0 |
| hat-kenar-1-2 | hatKenarEnCok=2 | 66.1 | +2.5 | 30.8 | 2.15 | 0.05 | 78.9 | 62/50/63/97 | %24.1–%26.0 | 14/0/1 |
| hat-kenar-2-4 | hatKenarEnAz=2, hatKenarEnCok=4 | 60.7 | -2.8 | 30.2 | 2.01 | 0.08 | 75.0 | 58/86/61/82 | %22.5–%27.9 | 13/2/0 |
| bolunme-0 | bolunme=0 | 65.3 | +1.7 | 30.7 | 2.13 | 0.04 | 78.6 | 61/70/64/93 | %24.2–%27.3 | 14/1/0 |
| bolunme-30 | bolunme=30 | 62.2 | -1.4 | 30.4 | 2.04 | 0.05 | 74.7 | 57/67/58/93 | %23.8–%25.8 | 14/1/0 |
| gorev-10 | gorevOlasilik=10 | 50.4 | -13.1 | 30.2 | 1.67 | 0.08 | 62.3 | 61/66/61/94 | %23.9–%25.9 | 14/1/0 |
| gorev-15 | gorevOlasilik=15 | 56.3 | -7.3 | 30.3 | 1.86 | 0.06 | 69.2 | 61/68/59/93 | %23.3–%26.2 | 14/1/0 |
| gorev-25 | gorevOlasilik=25 | 71.2 | +7.7 | 30.5 | 2.34 | 0.02 | 85.1 | 59/67/63/91 | %23.3–%26.1 | 14/1/0 |
| gorev-30 | gorevOlasilik=30 | 79.7 | +16.1 | 30.5 | 2.61 | 0.03 | 94.4 | 59/70/63/92 | %24.2–%25.7 | 13/2/0 |
| gorev-azalma-70 | gorevAzalma=70 | 58.5 | -5.1 | 30.4 | 1.92 | 0.05 | 71.4 | 61/68/61/93 | %23.4–%27.3 | 14/1/0 |
| gorev-azalma-95 | gorevAzalma=95 | 69.8 | +6.3 | 30.5 | 2.29 | 0.02 | 84.0 | 58/68/62/91 | %24.4–%25.7 | 13/2/0 |
| buyutme-taban-3 | buyutmeTaban=3 | 66.3 | +2.7 | 30.6 | 2.17 | 0.03 | 79.7 | 63/68/62/92 | %23.5–%27.2 | 14/1/0 |
| buyutme-taban-5 | buyutmeTaban=5 | 61.4 | -2.2 | 30.3 | 2.03 | 0.03 | 74.6 | 57/66/61/90 | %24.0–%27.1 | 14/1/0 |
| buyutme-adim-15 | buyutmeAdim=15 | 60.7 | -2.9 | 30.4 | 2.00 | 0.03 | 74.3 | 56/67/61/91 | %24.4–%25.5 | 14/1/0 |
| buyutme-adim-30 | buyutmeAdim=30 | 63.0 | -0.5 | 30.4 | 2.07 | 0.04 | 76.6 | 59/68/63/92 | %24.1–%26.4 | 14/1/0 |
| odul-3 | gorevOdul=3 | 55.4 | -8.2 | 30.3 | 1.83 | 0.07 | 68.4 | 61/66/61/91 | %24.3–%27.0 | 14/1/0 |
| odul-5 | gorevOdul=5 | 74.0 | +10.4 | 30.5 | 2.42 | 0.02 | 87.5 | 59/67/63/92 | %22.8–%26.2 | 12/3/0 |
| odul-6 | gorevOdul=6 | 87.5 | +23.9 | 30.6 | 2.86 | 0.01 | 100.7 | 58/66/64/92 | %23.4–%25.9 | 12/2/1 |
| hat-gorev-1 | hatGorevTaban=1 | 65.1 | +1.5 | 30.5 | 2.14 | 0.04 | 78.7 | 60/90/63/91 | %23.5–%26.2 | 13/2/0 |
| hat-gorev-3 | hatGorevTaban=3 | 62.9 | -0.6 | 30.4 | 2.07 | 0.04 | 76.1 | 60/46/62/94 | %24.0–%26.1 | 13/2/0 |
| hat-gorev-adim-25 | hatGorevAdim=25 | 62.9 | -0.6 | 30.4 | 2.07 | 0.04 | 76.3 | 60/52/63/93 | %24.3–%25.9 | 13/1/1 |
| enerji-gorev-0 | enerjiGorev=0 | 63.5 | -0.1 | 30.5 | 2.08 | 0.05 | 77.1 | 60/67/—/92 | %24.6–%25.8 | 13/1/0 |
| enerji-gorev-40 | enerjiGorev=40 | 63.7 | +0.1 | 30.4 | 2.10 | 0.04 | 77.1 | 60/66/61/91 | %24.4–%25.6 | 14/1/0 |
| bayrak-50 | bayrak=50 | 64.5 | +0.9 | 30.4 | 2.12 | 0.05 | 78.0 | 59/67/62/92 | %24.0–%25.8 | 14/1/0 |
| bayrak-75 | bayrak=75 | 66.3 | +2.7 | 30.4 | 2.18 | 0.03 | 80.2 | 59/67/59/92 | %23.7–%25.8 | 14/1/0 |
| enerji-150 | enerji=150 | 59.6 | -3.9 | 30.3 | 1.97 | 0.05 | 77.1 | 60/69/61/92 | %23.5–%26.1 | 14/1/0 |
| enerji-300 | enerji=300 | 70.1 | +6.5 | 30.6 | 2.29 | 0.02 | 76.9 | 60/68/62/92 | %23.6–%26.3 | 13/2/0 |
| enerji-aktif | enerjiKosul=0 | 59.7 | -3.9 | 30.4 | 1.96 | 0.06 | 72.8 | 60/67/19/92 | %23.8–%26.1 | 13/2/0 |
| enerji-odul-3 | enerjiOdul=3 | 62.3 | -1.2 | 30.4 | 2.05 | 0.04 | 75.7 | 60/68/62/92 | %23.2–%26.6 | 14/1/0 |
| bayrak-odul-4 | bayrakOdul=4 | 67.1 | +3.5 | 30.4 | 2.20 | 0.03 | 80.6 | 59/68/62/91 | %24.0–%25.5 | 14/1/0 |
| bayrak-odul-1 | bayrakOdul=1 | 61.7 | -1.9 | 30.4 | 2.03 | 0.04 | 75.1 | 60/67/62/90 | %23.7–%26.7 | 14/1/0 |
| bayrak-odul-2-olasilik-50 | bayrak=50 | 64.5 | +0.9 | 30.4 | 2.12 | 0.05 | 78.0 | 59/67/62/92 | %24.0–%25.8 | 14/1/0 |
| odul-azalma-30 | odulAzalmaAdim=30 | 57.0 | -6.5 | 30.4 | 1.88 | 0.07 | 70.3 | 60/66/62/91 | %24.7–%25.7 | 14/1/0 |
| egri-hat-sabit | hatGorevAdim=100000 | 63.6 | 0.0 | 30.4 | 2.09 | 0.04 | 76.9 | 60/68/62/92 | %24.1–%25.9 | 14/1/0 |
| egri-hat-taban-1 | hatGorevTaban=1 | 65.1 | +1.5 | 30.5 | 2.14 | 0.04 | 78.7 | 60/90/63/91 | %23.5–%26.2 | 13/2/0 |
| egri-buyutme-adim-25 | buyutmeAdim=25 | 62.7 | -0.9 | 30.4 | 2.06 | 0.04 | 76.2 | 59/67/63/90 | %23.6–%26.4 | 14/1/0 |
| egri-buyutme-adim-60 | buyutmeAdim=60 | 64.5 | +0.9 | 30.4 | 2.12 | 0.03 | 77.7 | 61/67/63/92 | %24.0–%25.9 | 14/1/0 |
| egri-buyutme-sabit | buyutmeAdim=100000 | 64.7 | +1.2 | 30.4 | 2.13 | 0.03 | 78.1 | 61/68/63/92 | %24.0–%25.7 | 14/1/0 |

## taban

Bugünkü ayarlar (kural sürümü 6): Paket G (deste 45, deste dengesi %50, ödül 4, bayrak %25) + kural paketi 1 (yumuşak Enerji, bayrak ödülü 2) + eğri paketi (büyütme tabanı 4, +1/40; hat görevi tabanı 2, +1/80); görev %20 (×0,85), enerji %200.

Değişiklik: —. Bot başına 1000 oyun, tohum 1000–1999. Süre 10.7 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 53.6 (15.9) | 63.5 (19.2) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 51 / 73 | 42 / 61 / 89 |
| Skor en düşük–en yüksek | 14–49 | 20–142 | 20–138 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 55) | 63.7 (97 / 108) | 76.9 (120 / 143) |
| Kusursuz oranı | %0.0 | %11.0 | %10.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 7.0 / 11.7 | 8.1 / 23.8 |
| 10 karoda doğan görev | 1.30 | 1.39 | 1.53 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4645) · %0.8 · 13.3 | %46.8 · %37.8 / %26.7 / %35.5 (6709) · %0.5 · 11.1 | %59.9 · %50.7 / %23.5 / %25.8 (8633) · %0.8 · 10.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %28.1 · %20.6 / %7.0 / %72.4 (486) · %0.0 · 23.4 | %67.5 · %54.2 / %9.7 / %36.1 (640) · %0.0 · 18.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (901) · %0.0 · 11.3 | %24.9 · %20.2 / %27.7 / %52.1 (1009) · %0.0 · 16.9 | %62.4 · %54.6 / %22.5 / %22.9 (1306) · %0.0 · 13.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.4 · %25.4 / %0.0 / %74.6 (630) · %16.9 · 18.3 | %91.6 · %86.2 / %0.0 / %13.8 (1213) · %10.7 · 6.6 |
| Darboğaz: Daire | %24.5 | %23.1 | %25.5 |
| Darboğaz: Üçgen | %24.0 | %24.8 | %24.1 |
| Darboğaz: Kare | %24.8 | %28.0 | %24.5 |
| Darboğaz: Artı | %26.7 | %24.2 | %25.9 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.8 | %36.3 |
| Skorun elektrikten gelen payı | %0.8 | %16.5 | %13.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %13.0 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.04; şans r² = 0.04; beceri ×2.09.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.8, Uyumcu ↔ ana bot aynı tohum r² 0.21):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.0 | 71/83/63/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 4.6 | 66/78/64/96 |
| Orta 26–50 | %100.0 | 149.8 | 30.5 | %13.3 | 8.5 | 4.6 | 57/61/63/89 |
| Geç 51–80 | %98.2 | 193.8 | 39.8 | %14.0 | 9.2 | 4.4 | 49/52/58/88 |
| Uzun 81+ | %37.2 | 235.1 | 48.4 | %14.0 | 10.0 | 3.7 | 41/—/64/97 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.5 / Üçgen %24.1 / Kare %24.5 / Artı %25.9 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.09 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.9 (ham: tamam %50.7, düşen %23.5, sonda açık %25.8; 8633 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %67.5 (ham: tamam %54.2, düşen %9.7, sonda açık %36.1; 640 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %62.4 (ham: tamam %54.6, düşen %22.5, sonda açık %22.9; 1306 görev; ayrıca 310 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.6 (ham: tamam %86.2, düşen %0.0, sonda açık %13.8; 1213 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (37/5435) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.67 (120 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %48.6 (1418), Hat %52.4 (84) | ikisi de ≥ %35.0 | GEÇTİ |

## kural-5

Kural sürümü 5 (eğri paketi öncesi): büyütme tabanı +1/25, hat görevi tabanı +1/40.

Değişiklik: buyutmeAdim=25, hatGorevAdim=40. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 53.1 (15.5) | 62.2 (18.4) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 50 / 72 | 41 / 59 / 87 |
| Skor en düşük–en yüksek | 14–49 | 20–142 | 20–156 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 55) | 63.1 (96 / 108) | 75.8 (121 / 142) |
| Kusursuz oranı | %0.0 | %10.9 | %10.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.9 / 11.2 | 8.0 / 22.8 |
| 10 karoda doğan görev | 1.30 | 1.38 | 1.52 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4645) · %0.8 · 13.3 | %45.4 · %36.5 / %26.9 / %36.6 (6646) · %0.4 · 11.5 | %59.0 · %49.6 / %23.6 / %26.7 (8498) · %0.6 · 10.7 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %27.6 · %20.0 / %7.1 / %72.9 (480) · %0.0 · 23.8 | %59.5 · %46.8 / %9.6 / %43.6 (628) · %0.0 · 19.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (901) · %0.0 · 11.3 | %25.1 · %20.3 / %27.6 / %52.1 (1002) · %0.0 · 16.6 | %62.6 · %55.2 / %22.3 / %22.5 (1267) · %0.0 · 13.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.4 · %25.4 / %0.0 / %74.6 (602) · %16.3 · 18.5 | %90.7 · %85.8 / %0.0 / %14.2 (1155) · %11.0 · 6.3 |
| Darboğaz: Daire | %24.5 | %23.3 | %23.3 |
| Darboğaz: Üçgen | %24.0 | %24.7 | %25.3 |
| Darboğaz: Kare | %24.8 | %27.6 | %24.8 |
| Darboğaz: Artı | %26.7 | %24.3 | %26.6 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.9 | %36.5 |
| Skorun elektrikten gelen payı | %0.8 | %16.5 | %13.2 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.04; şans r² = 0.04; beceri ×2.05.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.1, Uyumcu ↔ ana bot aynı tohum r² 0.21):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.0 | 71/82/64/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 4.6 | 66/77/64/96 |
| Orta 26–50 | %100.0 | 149.8 | 30.5 | %13.3 | 8.6 | 4.4 | 55/52/63/88 |
| Geç 51–80 | %98.2 | 193.4 | 39.7 | %14.0 | 9.1 | 4.3 | 46/21/57/87 |
| Uzun 81+ | %34.3 | 234.8 | 48.3 | %13.9 | 9.8 | 3.6 | 42/—/65/93 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.3 / Üçgen %25.3 / Kare %24.8 / Artı %26.6 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.05 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.0 (ham: tamam %49.6, düşen %23.6, sonda açık %26.7; 8498 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %59.5 (ham: tamam %46.8, düşen %9.6, sonda açık %43.6; 628 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %62.6 (ham: tamam %55.2, düşen %22.3, sonda açık %22.5; 1267 görev; ayrıca 308 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %90.7 (ham: tamam %85.8, düşen %0.0, sonda açık %14.2; 1155 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (27/5210) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.69 (121 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %45.7 (1299), Hat %20.8 (72) | ikisi de ≥ %35.0 | KALDI |

## kural-4

Kural sürümü 4 (Paket G, kural paketi 1 öncesi): aktif Şimşek gerekir, bayrak ödülü genel ödül.

Değişiklik: bayrakOdul=-1, buyutmeAdim=25, enerjiKosul=0, hatGorevAdim=40. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.3 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 53.0 (15.8) | 61.5 (19.1) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 36 / 50 / 72 | 40 / 58 / 87 |
| Skor en düşük–en yüksek | 14–49 | 20–142 | 20–184 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 57) | 63.0 (96 / 116) | 74.9 (124 / 158) |
| Kusursuz oranı | %0.0 | %10.9 | %10.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.9 / 11.1 | 8.0 / 21.9 |
| 10 karoda doğan görev | 1.30 | 1.38 | 1.49 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4631) · %0.8 · 13.3 | %45.3 · %36.5 / %27.0 / %36.5 (6543) · %0.4 · 11.4 | %58.5 · %49.3 / %24.0 / %26.7 (8128) · %0.6 · 10.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %27.3 · %19.8 / %6.9 / %73.4 (481) · %0.0 · 24.0 | %61.3 · %47.2 / %9.3 / %43.5 (627) · %0.0 · 20.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (911) · %0.0 · 10.5 | %17.1 · %13.5 / %28.1 / %58.4 (1048) · %0.0 · 20.1 | %19.0 · %15.8 / %32.4 / %51.8 (1342) · %0.0 · 17.9 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.4 · %25.3 / %0.0 / %74.7 (597) · %15.2 · 19.1 | %91.5 · %87.3 / %0.0 / %12.7 (1101) · %10.8 · 6.2 |
| Darboğaz: Daire | %24.6 | %23.7 | %23.8 |
| Darboğaz: Üçgen | %23.9 | %24.7 | %24.1 |
| Darboğaz: Kare | %24.8 | %27.1 | %24.7 |
| Darboğaz: Artı | %26.7 | %24.5 | %27.4 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.9 | %36.7 |
| Skorun elektrikten gelen payı | %0.8 | %16.5 | %13.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.05; şans r² = 0.05; beceri ×2.02.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.7, Uyumcu ↔ ana bot aynı tohum r² 0.21):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.0 | 71/83/22/99 |
| Erken 11–25 | %100.0 | 105.8 | 20.9 | %10.9 | 8.1 | 4.6 | 66/78/21/95 |
| Orta 26–50 | %100.0 | 149.7 | 30.4 | %13.3 | 8.6 | 4.3 | 54/53/17/89 |
| Geç 51–80 | %97.6 | 192.3 | 39.5 | %14.1 | 9.1 | 4.2 | 45/28/16/89 |
| Uzun 81+ | %32.4 | 235.8 | 48.4 | %13.8 | 9.6 | 3.7 | 38/—/11/94 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.8 / Üçgen %24.1 / Kare %24.7 / Artı %27.4 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.02 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.5 (ham: tamam %49.3, düşen %24.0, sonda açık %26.7; 8128 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %61.3 (ham: tamam %47.2, düşen %9.3, sonda açık %43.5; 627 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %19.0 (ham: tamam %15.8, düşen %32.4, sonda açık %51.8; 1342 görev; ayrıca 216 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.5 (ham: tamam %87.3, düşen %0.0, sonda açık %12.7; 1101 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (26/4514) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.76 (124 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.35 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.31 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %44.7 (1175), Hat %28.2 (71) | ikisi de ≥ %35.0 | UYARI |

## eski-taban

Paket G öncesi (kural sürümü 3): deste 40, deste dengesi yok, ödül 5, bayrak %50, aktif Şimşek, bayrak ödülü genel.

Değişiklik: bayrak=50, bayrakOdul=-1, buyutmeAdim=25, deste=40, desteDengesi=0, enerjiKosul=0, gorevOdul=5, hatGorevAdim=40. Bot başına 1000 oyun, tohum 1000–1999. Süre 9.0 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 22.1 (5.5) | 45.7 (18.8) | 64.4 (30.4) |
| Skor %10 / ortanca / %90 | 15 / 22 / 29 | 27 / 41 / 72 | 31 / 57 / 108 |
| Skor en düşük–en yüksek | 4–42 | 10–137 | 13–218 |
| Uzunluk ort. (%99 / en çok) | 40.7 (50 / 60) | 61.6 (112 / 125) | 84.9 (167 / 203) |
| Kusursuz oranı | %0.0 | %11.4 | %10.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 7.1 / 14.6 | 9.2 / 35.6 |
| 10 karoda doğan görev | 1.34 | 1.44 | 1.58 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.5 · %3.1 / %29.9 / %67.0 (4241) · %2.3 · 11.2 | %47.0 · %38.0 / %26.2 / %35.8 (6272) · %0.7 · 10.8 | %57.5 · %49.2 / %25.9 / %24.9 (8984) · %0.7 · 11.4 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.3 / %0.9 / %98.7 (318) · %0.0 · 33.0 | %26.3 · %20.2 / %10.2 / %69.6 (451) · %0.0 · 22.3 | %61.1 · %50.0 / %9.3 / %40.7 (664) · %0.0 · 22.6 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.2 · %0.1 / %28.0 / %71.8 (845) · %0.0 · 15.0 | %20.3 · %16.3 / %27.0 / %56.7 (975) · %0.0 · 18.8 | %25.1 · %22.0 / %34.0 / %44.0 (1416) · %0.0 · 19.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %15.0 · %10.2 / %0.0 / %89.8 (59) · %33.3 · 10.2 | %28.7 · %23.9 / %0.0 / %76.1 (1173) · %12.5 · 20.8 | %92.4 · %88.8 / %0.0 / %11.2 (2328) · %10.4 · 6.7 |
| Darboğaz: Daire | %23.0 | %22.9 | %22.2 |
| Darboğaz: Üçgen | %25.5 | %26.7 | %24.8 |
| Darboğaz: Kare | %23.7 | %25.2 | %25.7 |
| Darboğaz: Artı | %27.8 | %25.2 | %27.4 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %48.0 | %50.3 | %45.9 |
| Skorun elektrikten gelen payı | %0.7 | %17.3 | %15.9 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.7 | %12.6 | %12.9 |
| Erken çöküş | %0.6 | %1.1 | %2.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %67.1; deste r² = 0.02; şans r² = 0.03; beceri ×2.91.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %14.0, Uyumcu ↔ ana bot aynı tohum r² 0.18):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 62.8 | 11.7 | %6.3 | 3.3 | 2.8 | 71/88/34/98 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.8 | 6.7 | 6.2 | 65/80/26/96 |
| Orta 26–50 | %100.0 | 149.9 | 30.3 | %13.0 | 7.9 | 5.8 | 54/61/22/90 |
| Geç 51–80 | %92.7 | 194.6 | 39.8 | %13.7 | 8.7 | 5.4 | 50/36/22/90 |
| Uzun 81+ | %46.8 | 250.3 | 51.3 | %13.8 | 9.5 | 5.0 | 40/22/20/92 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %22.2 / Üçgen %24.8 / Kare %25.7 / Artı %27.4 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.91 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %57.5 (ham: tamam %49.2, düşen %25.9, sonda açık %24.9; 8984 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %61.1 (ham: tamam %50.0, düşen %9.3, sonda açık %40.7; 664 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %25.1 (ham: tamam %22.0, düşen %34.0, sonda açık %44.0; 1416 görev; ayrıca 241 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.4 (ham: tamam %88.8, düşen %0.0, sonda açık %11.2; 2328 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (30/5061) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %2.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×4.18 (167 karo) | ≤ ×3.00 | KALDI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.30 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.47 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %49.6 (1528), Hat %36.3 (102) | ikisi de ≥ %35.0 | GEÇTİ |

## deste-30

Kısa oyun.

Değişiklik: deste=30. Bot başına 1000 oyun, tohum 1000–1999. Süre 4.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 19.3 (3.7) | 31.9 (10.9) | 38.5 (13.9) |
| Skor %10 / ortanca / %90 | 15 / 19 / 24 | 20 / 30 / 46 | 24 / 36 / 57 |
| Skor en düşük–en yüksek | 8–37 | 11–96 | 12–109 |
| Uzunluk ort. (%99 / en çok) | 30.4 (34 / 38) | 41.0 (69 / 87) | 49.8 (89 / 102) |
| Kusursuz oranı | %0.0 | %8.5 | %9.1 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.4 | 3.5 / 7.5 | 4.5 / 15.3 |
| 10 karoda doğan görev | 1.40 | 1.49 | 1.62 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %5.0 · %2.8 / %27.4 / %69.8 (3340) · %0.0 · 9.3 | %50.2 · %35.9 / %23.6 / %40.6 (4648) · %0.5 · 8.8 | %62.8 · %48.7 / %21.8 / %29.6 (5901) · %0.8 · 8.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %0.0 / %100.0 (254) · %0.0 · 0.0 | %28.7 · %17.5 / %6.6 / %75.8 (331) · %0.0 · 17.5 | %63.8 · %45.9 / %8.0 / %46.1 (438) · %0.0 · 15.1 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.3 / %25.1 / %74.6 (649) · %0.0 · 5.5 | %23.7 · %16.2 / %22.8 / %60.9 (727) · %0.0 · 11.4 | %58.0 · %46.0 / %20.1 / %33.9 (929) · %0.0 · 10.6 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %7.7 · %5.0 / %0.0 / %95.0 (20) · %0.0 · 4.0 | %27.8 · %19.9 / %0.0 / %80.1 (417) · %19.3 · 12.1 | %92.7 · %83.5 / %0.0 / %16.5 (793) · %12.4 · 5.1 |
| Darboğaz: Daire | %25.5 | %26.8 | %24.1 |
| Darboğaz: Üçgen | %24.5 | %26.5 | %25.4 |
| Darboğaz: Kare | %22.9 | %23.7 | %24.1 |
| Darboğaz: Artı | %27.1 | %23.1 | %26.4 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %33.1 | %42.2 | %39.4 |
| Skorun elektrikten gelen payı | %0.7 | %13.4 | %11.0 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %10.7 | %11.5 | %11.8 |
| Erken çöküş | %0.0 | %0.2 | %0.4 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %40.6; deste r² = 0.04; şans r² = 0.05; beceri ×2.00.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %5.8, Uyumcu ↔ ana bot aynı tohum r² 0.24):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.0 | 71/72/59/98 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 4.6 | 65/61/56/92 |
| Orta 26–50 | %100.0 | 146.8 | 29.7 | %12.9 | 8.5 | 4.5 | 55/62/60/91 |
| Geç 51–80 | %42.2 | 188.7 | 38.3 | %13.0 | 9.3 | 4.2 | 44/—/56/96 |
| Uzun 81+ | %2.8 | 229.3 | 46.6 | %13.1 | 9.8 | 2.7 | —/—/—/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.1 / Üçgen %25.4 / Kare %24.1 / Artı %26.4 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.00 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %62.8 (ham: tamam %48.7, düşen %21.8, sonda açık %29.6; 5901 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %63.8 (ham: tamam %45.9, düşen %8.0, sonda açık %46.1; 438 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %58.0 (ham: tamam %46.0, düşen %20.1, sonda açık %33.9; 929 görev; ayrıca 196 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.7 (ham: tamam %83.5, düşen %0.0, sonda açık %16.5; 793 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (23/3501) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.4 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.97 (89 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.46 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.36 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %11.8 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %44.4 (205), Hat %41.2 (17) | ikisi de ≥ %35.0 | GEÇTİ |

## deste-50

Değişiklik: deste=50. Bot başına 1000 oyun, tohum 1000–1999. Süre 10.7 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 34.2 (4.7) | 61.5 (17.8) | 72.2 (20.5) |
| Skor %10 / ortanca / %90 | 28 / 34 / 40 | 42 / 58 / 84 | 49 / 69 / 101 |
| Skor en düşük–en yüksek | 18–50 | 26–156 | 26–148 |
| Uzunluk ort. (%99 / en çok) | 50.6 (58 / 60) | 71.2 (105 / 114) | 86.0 (131 / 154) |
| Kusursuz oranı | %0.0 | %11.7 | %11.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 8.3 / 12.9 | 9.4 / 26.5 |
| 10 karoda doğan görev | 1.27 | 1.35 | 1.51 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.6 · %2.7 / %32.9 / %64.5 (5002) · %0.7 · 14.3 | %45.7 · %38.1 / %27.5 / %34.4 (7334) · %0.5 · 11.8 | %59.3 · %51.1 / %23.9 / %25.0 (9512) · %0.9 · 10.9 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.5 / %99.2 (388) · %0.0 · 33.0 | %28.8 · %22.4 / %7.9 / %69.7 (531) · %0.0 · 25.9 | %68.5 · %55.2 / %9.7 / %35.1 (718) · %0.0 · 19.6 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.0 · %0.7 / %30.7 / %68.6 (981) · %0.0 · 18.3 | %24.6 · %20.9 / %28.2 / %50.9 (1081) · %0.0 · 18.2 | %63.4 · %55.8 / %22.9 / %21.3 (1422) · %0.0 · 13.8 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %16.0 · %12.9 / %0.0 / %87.1 (31) · %25.0 · 20.0 | %31.2 · %26.4 / %0.0 / %73.6 (696) · %15.2 · 20.4 | %91.4 · %86.7 / %0.0 / %13.3 (1343) · %10.9 · 6.9 |
| Darboğaz: Daire | %24.3 | %23.2 | %25.7 |
| Darboğaz: Üçgen | %25.5 | %25.3 | %25.5 |
| Darboğaz: Kare | %24.0 | %27.6 | %23.2 |
| Darboğaz: Artı | %26.2 | %24.0 | %25.6 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %26.0 | %37.7 | %35.3 |
| Skorun elektrikten gelen payı | %0.7 | %17.4 | %14.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.8 | %13.3 | %13.2 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %30.2; deste r² = 0.03; şans r² = 0.04; beceri ×2.11.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.9, Uyumcu ↔ ana bot aynı tohum r² 0.20):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.0 | 71/85/63/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 4.6 | 67/81/65/97 |
| Orta 26–50 | %100.0 | 149.8 | 30.5 | %13.3 | 8.5 | 4.6 | 58/65/66/90 |
| Geç 51–80 | %100.0 | 195.3 | 40.2 | %14.2 | 9.2 | 4.5 | 51/54/60/87 |
| Uzun 81+ | %59.1 | 237.9 | 48.9 | %14.0 | 9.9 | 3.9 | 40/38/52/92 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.7 / Üçgen %25.5 / Kare %23.2 / Artı %25.6 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.11 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.3 (ham: tamam %51.1, düşen %23.9, sonda açık %25.0; 9512 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %68.5 (ham: tamam %55.2, düşen %9.7, sonda açık %35.1; 718 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %63.4 (ham: tamam %55.8, düşen %22.9, sonda açık %21.3; 1422 görev; ayrıca 341 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.4 (ham: tamam %86.7, düşen %0.0, sonda açık %13.3; 1343 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (42/6054) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.62 (131 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.36 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.28 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.2 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %50.5 (1963), Hat %53.9 (128) | ikisi de ≥ %35.0 | GEÇTİ |

## deste-60

Değişiklik: deste=60. Bot başına 1000 oyun, tohum 1000–1999. Süre 14.7 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 41.7 (5.2) | 77.0 (19.7) | 89.9 (23.0) |
| Skor %10 / ortanca / %90 | 35 / 42 / 48 | 54 / 74 / 102 | 63 / 87 / 120 |
| Skor en düşük–en yüksek | 22–59 | 35–177 | 39–190 |
| Uzunluk ort. (%99 / en çok) | 60.6 (68 / 72) | 86.5 (122 / 133) | 103.7 (147 / 177) |
| Kusursuz oranı | %0.0 | %12.8 | %11.8 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 11.1 / 15.4 | 12.2 / 31.5 |
| 10 karoda doğan görev | 1.21 | 1.30 | 1.47 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.1 · %2.5 / %35.0 / %62.5 (5741) · %0.7 · 15.5 | %44.8 · %38.7 / %28.7 / %32.7 (8584) · %0.5 · 13.1 | %58.3 · %51.3 / %24.6 / %24.0 (11181) · %0.8 · 12.1 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.3 · %0.2 / %0.5 / %99.3 (442) · %0.0 · 33.0 | %29.2 · %24.4 / %10.3 / %65.2 (630) · %0.0 · 30.2 | %66.9 · %57.5 / %10.7 / %31.8 (845) · %0.0 · 21.8 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.0 · %0.8 / %34.1 / %65.1 (1120) · %0.0 · 24.4 | %24.3 · %21.2 / %30.9 / %47.9 (1223) · %0.0 · 20.9 | %64.7 · %59.0 / %23.2 / %17.8 (1628) · %0.0 · 14.6 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %16.7 · %14.3 / %0.0 / %85.7 (35) · %20.0 · 21.6 | %32.1 · %27.4 / %0.0 / %72.6 (843) · %12.6 · 24.5 | %91.8 · %88.0 / %0.0 / %12.0 (1556) · %11.0 · 7.8 |
| Darboğaz: Daire | %23.5 | %23.8 | %26.0 |
| Darboğaz: Üçgen | %24.0 | %26.9 | %27.5 |
| Darboğaz: Kare | %25.1 | %25.6 | %22.5 |
| Darboğaz: Artı | %27.4 | %23.7 | %24.0 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %23.9 | %36.1 | %33.5 |
| Skorun elektrikten gelen payı | %0.7 | %18.6 | %16.0 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.8 | %13.7 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %27.3; deste r² = 0.05; şans r² = 0.05; beceri ×2.15.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.1, Uyumcu ↔ ana bot aynı tohum r² 0.18):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.0 | 71/89/65/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 4.6 | 67/82/67/97 |
| Orta 26–50 | %100.0 | 149.8 | 30.5 | %13.3 | 8.5 | 4.6 | 60/72/69/93 |
| Geç 51–80 | %100.0 | 197.0 | 40.6 | %14.4 | 9.2 | 4.6 | 53/57/62/87 |
| Uzun 81+ | %90.7 | 244.0 | 50.4 | %14.5 | 10.1 | 4.1 | 39/28/58/88 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %26.0 / Üçgen %27.5 / Kare %22.5 / Artı %24.0 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.15 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.3 (ham: tamam %51.3, düşen %24.6, sonda açık %24.0; 11181 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %66.9 (ham: tamam %57.5, düşen %10.7, sonda açık %31.8; 845 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %64.7 (ham: tamam %59.0, düşen %23.2, sonda açık %17.8; 1628 görev; ayrıca 414 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.8 (ham: tamam %88.0, düşen %0.0, sonda açık %12.0; 1556 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (48/7185) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.45 (147 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.32 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.26 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.7 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %52.7 (2733), Hat %57.1 (210) | ikisi de ≥ %35.0 | GEÇTİ |

## deste-dengesi-0

Deste dengesi kapalı (tipler yalnızca ağırlıkla).

Değişiklik: desteDengesi=0. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.4 (5.8) | 48.6 (16.0) | 58.1 (19.2) |
| Skor %10 / ortanca / %90 | 18 / 26 / 33 | 31 / 46 / 71 | 36 / 55 / 85 |
| Skor en düşük–en yüksek | 5–44 | 14–120 | 18–167 |
| Uzunluk ort. (%99 / en çok) | 45.7 (53 / 57) | 64.8 (96 / 113) | 78.5 (129 / 161) |
| Kusursuz oranı | %0.0 | %11.6 | %11.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 7.5 / 12.3 | 9.0 / 24.5 |
| 10 karoda doğan görev | 1.30 | 1.40 | 1.53 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.4 · %3.2 / %31.0 / %65.8 (4634) · %2.0 · 12.4 | %47.8 · %39.1 / %26.2 / %34.7 (6886) · %0.6 · 10.8 | %59.8 · %51.0 / %23.7 / %25.3 (8863) · %0.8 · 10.0 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.9 / %98.9 (351) · %0.0 · 33.0 | %26.4 · %20.2 / %9.6 / %70.1 (499) · %0.0 · 23.0 | %70.5 · %58.0 / %7.0 / %35.0 (640) · %0.0 · 19.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.9 · %1.3 / %29.5 / %69.2 (903) · %0.0 · 9.8 | %24.7 · %20.1 / %26.8 / %53.1 (977) · %0.0 · 14.7 | %62.1 · %54.7 / %23.3 / %22.0 (1307) · %0.0 · 13.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %16.0 · %11.8 / %0.0 / %88.2 (34) · %25.0 · 12.0 | %28.6 · %23.2 / %0.0 / %76.8 (681) · %9.5 · 22.5 | %92.2 · %87.3 / %0.0 / %12.8 (1200) · %10.9 · 6.4 |
| Darboğaz: Daire | %24.2 | %22.5 | %22.4 |
| Darboğaz: Üçgen | %23.4 | %26.5 | %25.7 |
| Darboğaz: Kare | %25.2 | %25.9 | %24.9 |
| Darboğaz: Artı | %27.2 | %25.1 | %27.1 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %46.0 | %49.7 | %47.0 |
| Skorun elektrikten gelen payı | %0.8 | %17.8 | %15.5 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.1 | %12.8 | %12.7 |
| Erken çöküş | %0.9 | %0.4 | %0.5 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %62.9; deste r² = 0.05; şans r² = 0.07; beceri ×2.29.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %6.1, Uyumcu ↔ ana bot aynı tohum r² 0.25):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 62.8 | 11.7 | %6.3 | 3.3 | 2.3 | 72/88/63/97 |
| Erken 11–25 | %100.0 | 105.8 | 20.9 | %10.8 | 6.7 | 4.6 | 67/80/66/96 |
| Orta 26–50 | %100.0 | 150.3 | 30.4 | %12.9 | 7.8 | 4.7 | 57/64/60/90 |
| Geç 51–80 | %99.1 | 193.8 | 39.6 | %13.7 | 8.8 | 4.5 | 48/58/60/91 |
| Uzun 81+ | %40.9 | 235.0 | 48.0 | %13.5 | 9.3 | 4.0 | 42/—/62/89 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %22.4 / Üçgen %25.7 / Kare %24.9 / Artı %27.1 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.29 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.07 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.8 (ham: tamam %51.0, düşen %23.7, sonda açık %25.3; 8863 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %70.5 (ham: tamam %58.0, düşen %7.0, sonda açık %35.0; 640 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %62.1 (ham: tamam %54.7, düşen %23.3, sonda açık %22.0; 1307 görev; ayrıca 336 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.2 (ham: tamam %87.3, düşen %0.0, sonda açık %12.8; 1200 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (35/5605) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.5 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.87 (129 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.33 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.7 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %48.2 (1534), Hat %58.2 (98) | ikisi de ≥ %35.0 | GEÇTİ |

## deste-dengesi-100

Deste dengesi tam.

Değişiklik: desteDengesi=100. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.4 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 31.8 (4.3) | 54.0 (14.6) | 65.1 (19.1) |
| Skor %10 / ortanca / %90 | 26 / 32 / 37 | 38 / 51 / 73 | 44 / 62 / 91 |
| Skor en düşük–en yüksek | 16–48 | 25–118 | 25–145 |
| Uzunluk ort. (%99 / en çok) | 45.5 (49 / 55) | 63.1 (92 / 117) | 76.6 (122 / 139) |
| Kusursuz oranı | %0.0 | %10.7 | %10.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.7 / 11.4 | 8.0 / 23.5 |
| 10 karoda doğan görev | 1.30 | 1.39 | 1.53 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.7 · %2.7 / %32.2 / %65.1 (4637) · %3.3 · 13.1 | %46.6 · %37.5 / %26.1 / %36.3 (6646) · %0.4 · 11.1 | %59.4 · %50.1 / %23.6 / %26.3 (8645) · %0.7 · 10.2 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %1.1 / %98.9 (350) · %0.0 · 0.0 | %23.2 · %17.4 / %9.3 / %73.3 (494) · %0.0 · 23.9 | %69.3 · %55.8 / %10.1 / %34.1 (636) · %0.0 · 19.2 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.6 · %1.1 / %28.4 / %70.5 (899) · %0.0 · 13.6 | %23.1 · %18.6 / %27.0 / %54.4 (1015) · %0.0 · 17.3 | %64.0 · %55.7 / %21.3 / %23.0 (1243) · %0.0 · 13.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %17.4 · %12.5 / %0.0 / %87.5 (32) · %50.0 · 9.3 | %26.8 · %22.4 / %0.0 / %77.6 (620) · %7.2 · 21.3 | %91.1 · %86.6 / %0.0 / %13.4 (1173) · %9.7 · 6.4 |
| Darboğaz: Daire | %25.0 | %22.8 | %24.3 |
| Darboğaz: Üçgen | %24.7 | %23.8 | %23.8 |
| Darboğaz: Kare | %25.3 | %24.9 | %25.7 |
| Darboğaz: Artı | %25.0 | %28.5 | %26.2 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %21.4 | %36.8 | %33.5 |
| Skorun elektrikten gelen payı | %0.7 | %15.0 | %13.8 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.5 | %13.0 | %13.2 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %24.0; deste r² = 0.05; şans r² = 0.05; beceri ×2.05.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.1, Uyumcu ↔ ana bot aynı tohum r² 0.25):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 5.6 | 2.0 | 72/83/66/98 |
| Erken 11–25 | %100.0 | 105.8 | 21.0 | %11.1 | 8.3 | 4.5 | 64/75/65/96 |
| Orta 26–50 | %100.0 | 149.4 | 30.5 | %13.4 | 8.7 | 4.6 | 56/65/63/88 |
| Geç 51–80 | %98.7 | 191.5 | 39.5 | %14.4 | 9.4 | 4.3 | 49/60/61/88 |
| Uzun 81+ | %36.4 | 233.9 | 48.3 | %14.3 | 10.3 | 3.9 | 39/—/69/94 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.3 / Üçgen %23.8 / Kare %25.7 / Artı %26.2 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.05 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.4 (ham: tamam %50.1, düşen %23.6, sonda açık %26.3; 8645 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %69.3 (ham: tamam %55.8, düşen %10.1, sonda açık %34.1; 636 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %64.0 (ham: tamam %55.7, düşen %21.3, sonda açık %23.0; 1243 görev; ayrıca 364 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.1 (ham: tamam %86.6, düşen %0.0, sonda açık %13.4; 1173 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (30/5377) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.71 (122 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.2 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %49.3 (1380), Hat %60.0 (90) | ikisi de ≥ %35.0 | GEÇTİ |

## tek-tip-agir

Tek tipli karolar daha sık (kolay uyum, az karmaşa).

Değişiklik: tipSayisiAgirlik=10,65,17,6,2. Bot başına 1000 oyun, tohum 1000–1999. Süre 9.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 28.1 (4.6) | 48.1 (13.9) | 58.9 (18.4) |
| Skor %10 / ortanca / %90 | 22 / 28 / 34 | 33 / 46 / 66 | 39 / 56 / 82 |
| Skor en düşük–en yüksek | 12–42 | 18–121 | 23–169 |
| Uzunluk ort. (%99 / en çok) | 45.6 (53 / 57) | 66.3 (101 / 117) | 80.7 (137 / 165) |
| Kusursuz oranı | %0.0 | %12.8 | %12.6 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 8.5 / 12.8 | 10.2 / 25.6 |
| 10 karoda doğan görev | 1.29 | 1.37 | 1.52 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.3 · %3.1 / %29.7 / %67.2 (4606) · %4.9 · 11.7 | %51.6 · %42.2 / %22.7 / %35.1 (6763) · %0.6 · 11.3 | %64.7 · %54.9 / %19.9 / %25.2 (8830) · %1.0 · 10.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %0.0 / %100.0 (342) · %0.0 · 0.0 | %26.2 · %20.0 / %7.7 / %72.3 (530) · %0.0 · 23.1 | %64.5 · %50.3 / %8.4 / %41.3 (717) · %0.0 · 21.2 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.9 · %0.7 / %30.3 / %69.0 (903) · %0.0 · 5.8 | %18.5 · %15.2 / %26.2 / %58.6 (1075) · %0.0 · 18.6 | %51.0 · %44.0 / %24.5 / %31.6 (1423) · %0.0 · 17.0 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %8.8 / %0.0 / %91.2 (34) · %0.0 · 7.0 | %20.8 · %17.4 / %0.0 / %82.6 (735) · %13.3 · 21.1 | %92.0 · %87.8 / %0.0 / %12.2 (1264) · %7.8 · 7.1 |
| Darboğaz: Daire | %24.3 | %23.5 | %22.3 |
| Darboğaz: Üçgen | %24.6 | %26.1 | %25.0 |
| Darboğaz: Kare | %25.0 | %24.8 | %27.5 |
| Darboğaz: Artı | %26.2 | %25.7 | %25.2 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %29.0 | %40.7 | %36.1 |
| Skorun elektrikten gelen payı | %0.4 | %10.6 | %9.0 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %10.6 | %11.5 | %11.3 |
| Erken çöküş | %0.0 | %0.1 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %34.7; deste r² = 0.04; şans r² = 0.05; beceri ×2.10.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.0, Uyumcu ↔ ana bot aynı tohum r² 0.20):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.7 | 11.7 | %5.7 | 4.2 | 1.9 | 77/85/62/100 |
| Erken 11–25 | %100.0 | 108.0 | 20.8 | %9.5 | 7.0 | 4.8 | 73/74/52/95 |
| Orta 26–50 | %100.0 | 152.8 | 30.0 | %11.3 | 7.6 | 4.9 | 62/64/46/91 |
| Geç 51–80 | %99.5 | 196.4 | 39.1 | %12.3 | 8.0 | 4.7 | 54/44/47/88 |
| Uzun 81+ | %43.2 | 241.1 | 47.9 | %12.1 | 8.8 | 4.5 | 49/—/44/95 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %22.3 / Üçgen %25.0 / Kare %27.5 / Artı %25.2 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.10 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %64.7 (ham: tamam %54.9, düşen %19.9, sonda açık %25.2; 8830 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %64.5 (ham: tamam %50.3, düşen %8.4, sonda açık %41.3; 717 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %51.0 (ham: tamam %44.0, düşen %24.5, sonda açık %31.6; 1423 görev; ayrıca 284 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.0 (ham: tamam %87.8, düşen %0.0, sonda açık %12.2; 1264 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.8 (48/5835) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.04 (137 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.36 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.31 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %11.3 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %54.1 (1513), Hat %44.2 (120) | ikisi de ≥ %35.0 | GEÇTİ |

## cok-tip-agir

Çok tipli karolar daha sık (zor uyum).

Değişiklik: tipSayisiAgirlik=5,35,35,18,7. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.5 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 35.3 (4.3) | 63.8 (16.1) | 76.4 (20.0) |
| Skor %10 / ortanca / %90 | 30 / 35 / 41 | 46 / 61 / 85 | 52 / 75 / 104 |
| Skor en düşük–en yüksek | 22–52 | 29–142 | 34–166 |
| Uzunluk ort. (%99 / en çok) | 45.6 (51 / 57) | 60.4 (89 / 99) | 73.7 (115 / 124) |
| Kusursuz oranı | %0.0 | %8.3 | %8.4 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 5.0 / 10.4 | 6.2 / 22.5 |
| 10 karoda doğan görev | 1.35 | 1.47 | 1.62 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.0 · %2.2 / %34.2 / %63.6 (4904) · %0.9 · 12.6 | %38.7 · %31.2 / %33.9 / %34.9 (6957) · %0.5 · 10.9 | %51.6 · %43.9 / %30.8 / %25.2 (9019) · %0.5 · 9.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.1 · %0.7 / %1.5 / %97.8 (405) · %0.0 · 9.3 | %33.1 · %25.3 / %10.0 / %64.7 (561) · %0.0 · 21.4 | %74.4 · %61.8 / %11.8 / %26.4 (719) · %0.0 · 13.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.1 · %3.0 / %29.8 / %67.2 (829) · %0.0 · 9.4 | %29.6 · %24.5 / %29.5 / %46.0 (837) · %0.0 · 12.9 | %72.8 · %67.2 / %20.2 / %12.7 (1066) · %0.0 · 9.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %18.8 · %12.0 / %0.0 / %88.0 (25) · %33.3 · 13.7 | %40.8 · %32.8 / %0.0 / %67.2 (561) · %17.4 · 16.3 | %93.8 · %90.4 / %0.0 / %9.6 (1099) · %15.9 · 5.6 |
| Darboğaz: Daire | %27.6 | %26.5 | %24.4 |
| Darboğaz: Üçgen | %22.4 | %25.9 | %26.1 |
| Darboğaz: Kare | %24.9 | %21.7 | %24.8 |
| Darboğaz: Artı | %25.1 | %26.0 | %24.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.8 | %34.7 | %31.9 |
| Skorun elektrikten gelen payı | %1.4 | %24.0 | %21.9 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %15.5 | %14.9 | %15.2 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.5; deste r² = 0.04; şans r² = 0.04; beceri ×2.16.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %1.7, Uyumcu ↔ ana bot aynı tohum r² 0.19):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 61.4 | 12.0 | %7.9 | 6.5 | 2.2 | 63/87/79/97 |
| Erken 11–25 | %100.0 | 102.2 | 21.3 | %13.4 | 9.9 | 4.3 | 56/80/70/96 |
| Orta 26–50 | %100.0 | 144.0 | 30.9 | %15.4 | 10.8 | 4.3 | 49/73/72/92 |
| Geç 51–80 | %98.1 | 184.9 | 40.1 | %16.5 | 11.8 | 4.0 | 39/55/73/93 |
| Uzun 81+ | %27.5 | 225.4 | 48.8 | %16.4 | 12.5 | 3.4 | 34/—/58/97 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.4 / Üçgen %26.1 / Kare %24.8 / Artı %24.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.16 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %51.6 (ham: tamam %43.9, düşen %30.8, sonda açık %25.2; 9019 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %74.4 (ham: tamam %61.8, düşen %11.8, sonda açık %26.4; 719 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %72.8 (ham: tamam %67.2, düşen %20.2, sonda açık %12.7; 1066 görev; ayrıca 386 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.8 (ham: tamam %90.4, düşen %0.0, sonda açık %9.6; 1099 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (21/5123) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.56 (115 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.47 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.26 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %15.2 | ≤ %15.0 | UYARI |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %39.2 (1393), Hat %54.8 (104) | ikisi de ≥ %35.0 | GEÇTİ |

## notr-az

Tamamen Nötr karo azaltıldı.

Değişiklik: tipSayisiAgirlik=4,52,30,11,3. Bot başına 1000 oyun, tohum 1000–1999. Süre 9.3 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 33.0 (4.4) | 59.2 (16.6) | 72.9 (21.5) |
| Skor %10 / ortanca / %90 | 27 / 33 / 39 | 41 / 56 / 81 | 49 / 69 / 102 |
| Skor en düşük–en yüksek | 20–49 | 25–157 | 30–183 |
| Uzunluk ort. (%99 / en çok) | 45.6 (53 / 53) | 64.3 (97 / 118) | 79.6 (129 / 154) |
| Kusursuz oranı | %0.0 | %10.2 | %9.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 6.5 / 12.8 | 7.9 / 26.7 |
| 10 karoda doğan görev | 1.36 | 1.46 | 1.61 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %30.4 / %66.9 (4874) · %2.3 · 11.4 | %47.9 · %39.2 / %27.2 / %33.6 (7125) · %0.5 · 10.9 | %60.0 · %51.3 / %23.9 / %24.8 (9435) · %1.2 · 9.8 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.2 · %0.8 / %0.8 / %98.5 (391) · %0.0 · 22.3 | %28.9 · %22.6 / %7.8 / %69.6 (553) · %0.0 · 24.4 | %74.2 · %62.4 / %8.0 / %29.5 (735) · %0.0 · 17.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.6 / %28.1 / %70.3 (916) · %0.0 · 13.1 | %23.9 · %19.3 / %26.6 / %54.1 (1000) · %0.0 · 16.7 | %67.2 · %58.5 / %20.7 / %20.7 (1351) · %0.0 · 13.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %18.5 · %13.5 / %0.0 / %86.5 (37) · %20.0 · 16.0 | %27.3 · %22.4 / %0.0 / %77.6 (714) · %13.1 · 21.1 | %91.6 · %86.2 / %0.0 / %13.8 (1330) · %10.5 · 7.0 |
| Darboğaz: Daire | %23.9 | %25.1 | %24.9 |
| Darboğaz: Üçgen | %23.3 | %25.9 | %26.1 |
| Darboğaz: Kare | %25.1 | %26.6 | %25.7 |
| Darboğaz: Artı | %27.8 | %22.4 | %23.4 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %26.2 | %38.6 | %34.9 |
| Skorun elektrikten gelen payı | %0.9 | %17.4 | %16.1 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.0 | %13.5 | %13.5 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %30.4; deste r² = 0.03; şans r² = 0.04; beceri ×2.21.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.9, Uyumcu ↔ ana bot aynı tohum r² 0.20):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 62.8 | 11.8 | %6.7 | 5.4 | 2.2 | 71/88/67/98 |
| Erken 11–25 | %100.0 | 105.1 | 21.0 | %11.6 | 8.7 | 4.7 | 67/80/70/95 |
| Orta 26–50 | %100.0 | 148.9 | 30.5 | %13.6 | 9.5 | 4.9 | 57/75/70/90 |
| Geç 51–80 | %98.7 | 192.0 | 39.9 | %14.7 | 10.3 | 4.5 | 50/61/60/89 |
| Uzun 81+ | %41.8 | 235.2 | 48.9 | %14.6 | 10.8 | 4.1 | 43/—/60/92 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.9 / Üçgen %26.1 / Kare %25.7 / Artı %23.4 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.21 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %60.0 (ham: tamam %51.3, düşen %23.9, sonda açık %24.8; 9435 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %74.2 (ham: tamam %62.4, düşen %8.0, sonda açık %29.5; 735 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %67.2 (ham: tamam %58.5, düşen %20.7, sonda açık %20.7; 1351 görev; ayrıca 409 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.6 (ham: tamam %86.2, düşen %0.0, sonda açık %13.8; 1330 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.9 (56/6094) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.87 (129 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.45 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.5 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %50.4 (1674), Hat %61.0 (123) | ikisi de ≥ %35.0 | GEÇTİ |

## simsek-az

Değişiklik: tipAgirlik=0,22,22,22,22,6,6. Bot başına 1000 oyun, tohum 1000–1999. Süre 9.3 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 31.9 (4.6) | 51.9 (13.7) | 62.1 (16.7) |
| Skor %10 / ortanca / %90 | 26 / 32 / 38 | 37 / 49 / 70 | 42 / 61 / 84 |
| Skor en düşük–en yüksek | 16–48 | 22–122 | 22–135 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 57) | 63.5 (97 / 115) | 76.6 (119 / 137) |
| Kusursuz oranı | %0.0 | %11.4 | %11.1 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 7.2 / 11.3 | 8.5 / 23.1 |
| 10 karoda doğan görev | 1.30 | 1.38 | 1.52 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.9 · %2.8 / %31.5 / %65.7 (4539) · %1.6 · 12.5 | %47.3 · %38.2 / %25.7 / %36.1 (6487) · %0.8 · 10.9 | %60.0 · %50.7 / %23.4 / %25.9 (8337) · %0.8 · 9.9 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.2 (355) · %0.0 · 33.0 | %28.1 · %21.3 / %7.2 / %71.5 (488) · %0.0 · 22.8 | %72.1 · %57.5 / %8.5 / %34.1 (649) · %0.0 · 19.2 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.7 / %69.9 (988) · %0.0 · 11.3 | %18.3 · %14.4 / %25.8 / %59.7 (1165) · %0.0 · 16.0 | %51.5 · %45.0 / %25.8 / %29.2 (1530) · %0.0 · 15.0 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %16.7 · %12.1 / %0.0 / %87.9 (33) · %25.0 · 10.8 | %25.9 · %21.3 / %0.0 / %78.7 (649) · %7.2 · 18.9 | %91.1 · %86.0 / %0.0 / %14.0 (1141) · %12.1 · 6.7 |
| Darboğaz: Daire | %24.3 | %23.6 | %23.6 |
| Darboğaz: Üçgen | %24.7 | %25.0 | %24.3 |
| Darboğaz: Kare | %24.8 | %26.1 | %24.5 |
| Darboğaz: Artı | %26.2 | %25.4 | %27.6 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %26.5 | %36.3 | %33.0 |
| Skorun elektrikten gelen payı | %0.3 | %9.8 | %8.1 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.6 | %13.0 | %13.0 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %31.3; deste r² = 0.04; şans r² = 0.04; beceri ×1.94.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.5, Uyumcu ↔ ana bot aynı tohum r² 0.23):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 62.8 | 11.8 | %6.5 | 5.1 | 2.0 | 72/86/54/98 |
| Erken 11–25 | %100.0 | 105.4 | 20.9 | %11.0 | 8.0 | 4.5 | 67/83/57/96 |
| Orta 26–50 | %100.0 | 149.4 | 30.4 | %13.3 | 8.5 | 4.6 | 57/68/49/89 |
| Geç 51–80 | %98.6 | 192.7 | 39.7 | %14.2 | 8.8 | 4.4 | 47/57/48/87 |
| Uzun 81+ | %36.1 | 233.1 | 47.9 | %13.9 | 9.8 | 3.6 | 44/—/27/97 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.6 / Üçgen %24.3 / Kare %24.5 / Artı %27.6 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.94 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %60.0 (ham: tamam %50.7, düşen %23.4, sonda açık %25.9; 8337 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %72.1 (ham: tamam %57.5, düşen %8.5, sonda açık %34.1; 649 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %51.5 (ham: tamam %45.0, düşen %25.8, sonda açık %29.2; 1530 görev; ayrıca 236 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.1 (ham: tamam %86.0, düşen %0.0, sonda açık %14.0; 1141 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (33/5286) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.64 (119 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.27 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %47.2 (1351), Hat %57.5 (87) | ikisi de ≥ %35.0 | GEÇTİ |

## simsek-cok

Değişiklik: tipAgirlik=0,19,19,19,19,18,6. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.5 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 28.1 (4.4) | 56.1 (16.6) | 67.7 (20.2) |
| Skor %10 / ortanca / %90 | 23 / 28 / 34 | 37 / 53 / 78 | 45 / 65 / 94 |
| Skor en düşük–en yüksek | 13–42 | 20–141 | 19–159 |
| Uzunluk ort. (%99 / en çok) | 45.5 (49 / 53) | 64.1 (99 / 124) | 78.5 (126 / 178) |
| Kusursuz oranı | %0.0 | %10.6 | %10.6 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.8 / 12.3 | 8.3 / 25.2 |
| 10 karoda doğan görev | 1.30 | 1.39 | 1.55 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.3 · %2.4 / %31.9 / %65.7 (4773) · %1.8 · 12.6 | %47.0 · %38.3 / %26.3 / %35.4 (7084) · %0.6 · 10.9 | %60.0 · %51.0 / %24.1 / %25.0 (9314) · %1.0 · 10.2 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (347) · %0.0 · 33.0 | %25.7 · %18.9 / %7.2 / %73.9 (486) · %0.0 · 23.3 | %70.5 · %58.9 / %8.8 / %32.2 (633) · %0.0 · 18.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.8 · %2.0 / %27.8 / %70.2 (762) · %0.0 · 12.1 | %31.0 · %25.5 / %26.1 / %48.4 (702) · %0.0 · 18.2 | %73.1 · %66.5 / %18.1 / %15.4 (934) · %0.0 · 11.7 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %13.6 · %10.7 / %0.0 / %89.3 (28) · %33.3 · 10.7 | %29.6 · %24.3 / %0.0 / %75.7 (653) · %13.8 · 18.7 | %91.8 · %87.5 / %0.0 / %12.5 (1267) · %12.1 · 6.3 |
| Darboğaz: Daire | %24.7 | %25.1 | %25.9 |
| Darboğaz: Üçgen | %24.1 | %24.6 | %25.1 |
| Darboğaz: Kare | %25.3 | %25.0 | %24.5 |
| Darboğaz: Artı | %26.0 | %25.4 | %24.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %28.2 | %37.6 | %34.7 |
| Skorun elektrikten gelen payı | %1.9 | %26.3 | %24.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.2 | %13.1 | %13.0 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %33.3; deste r² = 0.04; şans r² = 0.05; beceri ×2.41.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %4.0, Uyumcu ↔ ana bot aynı tohum r² 0.23):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.3 | 11.8 | %6.3 | 4.5 | 2.1 | 71/82/78/99 |
| Erken 11–25 | %100.0 | 106.1 | 21.0 | %11.0 | 8.1 | 4.7 | 67/79/76/98 |
| Orta 26–50 | %100.0 | 150.1 | 30.5 | %13.3 | 9.1 | 4.7 | 58/63/71/89 |
| Geç 51–80 | %98.8 | 193.3 | 39.6 | %14.0 | 9.8 | 4.5 | 49/68/68/88 |
| Uzun 81+ | %40.2 | 236.5 | 48.3 | %14.0 | 10.6 | 3.9 | 45/—/—/90 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.9 / Üçgen %25.1 / Kare %24.5 / Artı %24.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.41 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %60.0 (ham: tamam %51.0, düşen %24.1, sonda açık %25.0; 9314 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %70.5 (ham: tamam %58.9, düşen %8.8, sonda açık %32.2; 633 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %73.1 (ham: tamam %66.5, düşen %18.1, sonda açık %15.4; 934 görev; ayrıca 429 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.8 (ham: tamam %87.5, düşen %0.0, sonda açık %12.5; 1267 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.8 (47/5740) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.80 (126 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.39 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %48.7 (1621), Hat %68.3 (101) | ikisi de ≥ %35.0 | GEÇTİ |

## hat-yok

Değişiklik: tipAgirlik=0,21,21,21,21,10,0. Bot başına 1000 oyun, tohum 1000–1999. Süre 11.4 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 33.1 (4.7) | 67.2 (21.0) | 82.1 (24.9) |
| Skor %10 / ortanca / %90 | 27 / 33 / 39 | 45 / 63 / 95 | 54 / 78 / 117 |
| Skor en düşük–en yüksek | 19–49 | 29–161 | 31–190 |
| Uzunluk ort. (%99 / en çok) | 45.6 (51 / 55) | 68.6 (106 / 132) | 86.0 (142 / 172) |
| Kusursuz oranı | %0.0 | %13.7 | %11.8 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 9.4 / 14.2 | 10.2 / 30.9 |
| 10 karoda doğan görev | 1.31 | 1.42 | 1.61 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.6 · %2.6 / %32.4 / %65.0 (4970) · %1.6 · 12.2 | %49.0 · %40.4 / %27.5 / %32.1 (7907) · %0.8 · 11.3 | %64.4 · %55.6 / %24.8 / %19.6 (10867) · %1.0 · 10.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %2.0 / %31.1 / %66.9 (973) · %0.0 · 11.9 | %28.7 · %24.0 / %28.4 / %47.5 (1044) · %0.0 · 17.0 | %68.8 · %61.5 / %22.7 / %15.7 (1518) · %0.0 · 11.9 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %28.6 · %25.8 / %0.0 / %74.2 (31) · %25.0 · 15.6 | %30.9 · %26.6 / %0.0 / %73.4 (763) · %8.4 · 22.8 | %99.9 · %98.5 / %0.0 / %1.5 (1499) · %7.9 · 4.3 |
| Darboğaz: Daire | %24.2 | %24.8 | %25.6 |
| Darboğaz: Üçgen | %24.3 | %23.6 | %25.5 |
| Darboğaz: Kare | %25.6 | %26.3 | %22.3 |
| Darboğaz: Artı | %25.8 | %25.4 | %26.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %26.5 | %37.5 | %33.8 |
| Skorun elektrikten gelen payı | %0.9 | %21.1 | %18.7 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %0.0 | %0.0 | %0.0 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %31.1; deste r² = 0.02; şans r² = 0.02; beceri ×2.48.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.1, Uyumcu ↔ ana bot aynı tohum r² 0.22):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 70.0 | 11.7 | %0.0 | 5.6 | 2.4 | 77/—/73/100 |
| Erken 11–25 | %100.0 | 120.2 | 20.0 | %0.0 | 8.8 | 5.4 | 73/—/72/100 |
| Orta 26–50 | %100.0 | 170.9 | 28.5 | %0.0 | 9.8 | 5.2 | 64/—/67/100 |
| Geç 51–80 | %99.5 | 222.7 | 37.1 | %0.0 | 10.6 | 5.0 | 55/—/67/100 |
| Uzun 81+ | %56.8 | 275.1 | 45.9 | %0.0 | 11.4 | 4.4 | 45/—/62/99 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.6 / Üçgen %25.5 / Kare %22.3 / Artı %26.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.48 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %64.4 (ham: tamam %55.6, düşen %24.8, sonda açık %19.6; 10867 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D4.3 Enerji görevi başarısı (Planlayici) | %68.8 (ham: tamam %61.5, düşen %22.7, sonda açık %15.7; 1518 görev; ayrıca 482 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %99.9 (ham: tamam %98.5, düşen %0.0, sonda açık %1.5; 1499 görev) | %30.0–%85.0 | KALDI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.9 (62/6975) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.16 (142 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.44 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %0.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %54.6 (2282), Hat %0.0 (0) | ikisi de ≥ %35.0 | GEÇTİ |

## hat-az

Değişiklik: tipAgirlik=0,21,21,21,21,10,3. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.9 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 31.6 (4.7) | 58.2 (17.2) | 68.3 (19.9) |
| Skor %10 / ortanca / %90 | 26 / 32 / 38 | 39 / 56 / 80 | 45 / 66 / 94 |
| Skor en düşük–en yüksek | 15–46 | 25–131 | 26–173 |
| Uzunluk ort. (%99 / en çok) | 45.6 (53 / 55) | 64.7 (98 / 113) | 78.2 (123 / 160) |
| Kusursuz oranı | %0.0 | %11.6 | %10.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 7.5 / 12.2 | 8.5 / 24.7 |
| 10 karoda doğan görev | 1.30 | 1.41 | 1.55 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.7 · %2.7 / %32.3 / %65.0 (4802) · %3.1 · 12.6 | %47.2 · %38.4 / %27.3 / %34.3 (7112) · %0.6 · 11.1 | %60.4 · %51.4 / %24.3 / %24.3 (9212) · %1.0 · 10.1 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %0.0 / %100.0 (188) · %0.0 · 0.0 | %14.8 · %11.4 / %6.0 / %82.6 (281) · %0.0 · 24.9 | %51.1 · %39.3 / %6.9 / %53.7 (361) · %0.0 · 25.5 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.4 · %1.0 / %31.5 / %67.5 (912) · %0.0 · 13.0 | %24.3 · %20.0 / %28.0 / %52.0 (1015) · %0.0 · 18.2 | %64.4 · %56.8 / %21.4 / %21.7 (1302) · %0.0 · 13.5 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %17.4 · %13.8 / %0.0 / %86.2 (29) · %25.0 · 26.0 | %30.5 · %25.0 / %0.0 / %75.0 (700) · %9.7 · 21.6 | %93.2 · %89.5 / %0.0 / %10.5 (1224) · %11.3 · 6.1 |
| Darboğaz: Daire | %26.2 | %24.2 | %22.7 |
| Darboğaz: Üçgen | %23.9 | %24.1 | %25.0 |
| Darboğaz: Kare | %26.1 | %25.4 | %26.0 |
| Darboğaz: Artı | %23.8 | %26.3 | %26.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.0 | %38.4 | %35.6 |
| Skorun elektrikten gelen payı | %0.8 | %18.1 | %15.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %7.7 | %9.3 | %9.7 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %31.8; deste r² = 0.04; şans r² = 0.05; beceri ×2.16.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %4.0, Uyumcu ↔ ana bot aynı tohum r² 0.23):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 66.0 | 11.8 | %3.8 | 5.3 | 2.1 | 72/70/69/99 |
| Erken 11–25 | %100.0 | 111.3 | 20.7 | %7.7 | 8.3 | 4.7 | 67/63/69/97 |
| Orta 26–50 | %100.0 | 156.9 | 29.9 | %9.8 | 9.1 | 4.7 | 59/44/60/91 |
| Geç 51–80 | %98.7 | 203.1 | 39.1 | %10.7 | 9.7 | 4.5 | 50/31/59/91 |
| Uzun 81+ | %40.2 | 246.9 | 47.9 | %11.3 | 10.4 | 3.8 | 41/—/68/91 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %22.7 / Üçgen %25.0 / Kare %26.0 / Artı %26.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.16 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %60.4 (ham: tamam %51.4, düşen %24.3, sonda açık %24.3; 9212 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %51.1 (ham: tamam %39.3, düşen %6.9, sonda açık %53.7; 361 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %64.4 (ham: tamam %56.8, düşen %21.4, sonda açık %21.7; 1302 görev; ayrıca 358 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.2 (ham: tamam %89.5, düşen %0.0, sonda açık %10.5; 1224 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.8 (46/5620) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.73 (123 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.39 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %9.7 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %49.6 (1632), Hat %30.8 (52) | ikisi de ≥ %35.0 | UYARI |

## hat-cok

Değişiklik: tipAgirlik=0,20,20,20,20,10,12. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.6 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 28.3 (4.3) | 48.2 (14.0) | 58.9 (17.6) |
| Skor %10 / ortanca / %90 | 23 / 28 / 34 | 33 / 46 / 65 | 40 / 56 / 82 |
| Skor en düşük–en yüksek | 15–42 | 21–162 | 21–146 |
| Uzunluk ort. (%99 / en çok) | 45.5 (51 / 53) | 62.9 (94 / 123) | 77.4 (122 / 151) |
| Kusursuz oranı | %0.0 | %10.8 | %11.3 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.8 / 11.1 | 8.8 / 23.6 |
| 10 karoda doğan görev | 1.28 | 1.38 | 1.52 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.2 · %2.3 / %29.3 / %68.4 (4272) · %1.0 · 13.4 | %44.8 · %36.0 / %26.9 / %37.1 (6159) · %0.8 · 11.4 | %56.3 · %47.7 / %26.1 / %26.3 (8090) · %0.7 · 10.7 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.9 · %1.2 / %1.0 / %97.8 (670) · %0.0 · 18.3 | %45.8 · %35.1 / %9.6 / %55.4 (952) · %0.0 · 19.0 | %83.1 · %71.2 / %9.6 / %19.3 (1241) · %0.0 · 12.6 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.1 · %1.5 / %30.8 / %67.6 (856) · %0.0 · 7.9 | %20.4 · %16.6 / %27.8 / %55.6 (941) · %0.0 · 17.2 | %59.7 · %52.5 / %22.9 / %24.6 (1263) · %0.0 · 14.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %23.1 · %18.2 / %0.0 / %81.8 (33) · %33.3 · 13.8 | %27.2 · %22.2 / %0.0 / %77.8 (607) · %11.1 · 21.9 | %91.5 · %85.8 / %0.0 / %14.2 (1173) · %12.2 · 7.4 |
| Darboğaz: Daire | %26.2 | %23.9 | %25.1 |
| Darboğaz: Üçgen | %24.3 | %23.7 | %24.0 |
| Darboğaz: Kare | %24.0 | %26.1 | %26.0 |
| Darboğaz: Artı | %25.5 | %26.3 | %24.9 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.6 | %39.4 | %35.5 |
| Skorun elektrikten gelen payı | %0.7 | %14.7 | %13.0 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %18.8 | %16.5 | %16.2 |
| Erken çöküş | %0.0 | %0.0 | %0.2 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %33.0; deste r² = 0.05; şans r² = 0.07; beceri ×2.08.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.8, Uyumcu ↔ ana bot aynı tohum r² 0.18):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 59.0 | 11.9 | %8.9 | 4.5 | 1.8 | 70/91/68/97 |
| Erken 11–25 | %100.0 | 97.9 | 21.3 | %14.4 | 7.4 | 4.6 | 63/89/60/95 |
| Orta 26–50 | %100.0 | 138.4 | 30.8 | %16.4 | 7.9 | 4.7 | 53/84/62/90 |
| Geç 51–80 | %98.6 | 178.0 | 40.1 | %17.3 | 8.4 | 4.4 | 45/74/46/88 |
| Uzun 81+ | %37.8 | 215.9 | 48.9 | %17.6 | 9.7 | 4.0 | 34/46/54/100 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.1 / Üçgen %24.0 / Kare %26.0 / Artı %24.9 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.08 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.07 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %56.3 (ham: tamam %47.7, düşen %26.1, sonda açık %26.3; 8090 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %83.1 (ham: tamam %71.2, düşen %9.6, sonda açık %19.3; 1241 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %59.7 (ham: tamam %52.5, düşen %22.9, sonda açık %24.6; 1263 görev; ayrıca 260 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.5 (ham: tamam %85.8, düşen %0.0, sonda açık %14.2; 1173 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (26/5402) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.2 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.71 (122 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %16.2 | ≤ %15.0 | UYARI |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %44.9 (1348), Hat %73.6 (220) | ikisi de ≥ %35.0 | GEÇTİ |

## hat-kenar-1-2

Değişiklik: hatKenarEnCok=2. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.4 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.8 (4.4) | 54.1 (15.5) | 66.1 (20.2) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 52 / 74 | 43 / 63 / 95 |
| Skor en düşük–en yüksek | 14–49 | 21–163 | 27–155 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 57) | 64.0 (94 / 111) | 78.9 (127 / 142) |
| Kusursuz oranı | %0.0 | %11.6 | %11.3 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 7.4 / 11.6 | 8.9 / 25.0 |
| 10 karoda doğan görev | 1.29 | 1.38 | 1.54 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.7 · %2.7 / %31.4 / %66.0 (4626) · %3.3 · 11.5 | %46.9 · %38.1 / %26.8 / %35.1 (6770) · %0.7 · 11.4 | %61.7 · %52.1 / %23.3 / %24.6 (8917) · %0.9 · 10.4 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.2 (358) · %0.0 · 20.0 | %16.2 · %12.3 / %16.6 / %71.1 (512) · %0.0 · 25.0 | %50.3 · %41.1 / %20.9 / %38.1 (704) · %0.0 · 20.0 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.4 · %1.0 / %30.1 / %68.8 (876) · %0.0 · 8.8 | %24.1 · %19.6 / %27.0 / %53.4 (952) · %0.0 · 16.1 | %63.3 · %56.1 / %23.1 / %20.8 (1280) · %0.0 · 13.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %20.0 · %16.1 / %0.0 / %83.9 (31) · %20.0 · 14.0 | %29.2 · %23.5 / %0.0 / %76.5 (625) · %12.9 · 21.5 | %97.0 · %92.5 / %0.0 / %7.5 (1274) · %14.6 · 5.9 |
| Darboğaz: Daire | %23.1 | %24.6 | %26.0 |
| Darboğaz: Üçgen | %25.4 | %25.9 | %24.7 |
| Darboğaz: Kare | %24.3 | %23.3 | %24.1 |
| Darboğaz: Artı | %27.2 | %26.3 | %25.2 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %26.9 | %39.6 | %36.0 |
| Skorun elektrikten gelen payı | %0.9 | %16.2 | %13.9 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %9.5 | %9.9 | %9.7 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %31.8; deste r² = 0.04; şans r² = 0.05; beceri ×2.15.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.5, Uyumcu ↔ ana bot aynı tohum r² 0.23):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 64.5 | 11.8 | %4.8 | 4.9 | 2.0 | 73/71/66/99 |
| Erken 11–25 | %100.0 | 109.0 | 20.7 | %8.2 | 8.1 | 4.7 | 69/66/63/99 |
| Orta 26–50 | %100.0 | 154.7 | 30.0 | %9.8 | 8.6 | 4.8 | 59/40/65/96 |
| Geç 51–80 | %98.6 | 199.8 | 39.1 | %10.4 | 9.3 | 4.5 | 52/41/60/95 |
| Uzun 81+ | %38.9 | 243.8 | 47.8 | %10.5 | 10.1 | 4.3 | 43/—/49/100 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %26.0 / Üçgen %24.7 / Kare %24.1 / Artı %25.2 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.15 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %61.7 (ham: tamam %52.1, düşen %23.3, sonda açık %24.6; 8917 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %50.3 (ham: tamam %41.1, düşen %20.9, sonda açık %38.1; 704 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %63.3 (ham: tamam %56.1, düşen %23.1, sonda açık %20.8; 1280 görev; ayrıca 330 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %97.0 (ham: tamam %92.5, düşen %0.0, sonda açık %7.5; 1274 görev) | %30.0–%85.0 | KALDI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.8 (44/5654) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.82 (127 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.31 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %9.7 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %51.8 (1541), Hat %41.3 (126) | ikisi de ≥ %35.0 | GEÇTİ |

## hat-kenar-2-4

Değişiklik: hatKenarEnAz=2, hatKenarEnCok=4. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.3 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.2 (4.5) | 51.4 (14.9) | 60.7 (17.1) |
| Skor %10 / ortanca / %90 | 24 / 30 / 36 | 35 / 49 / 71 | 40 / 59 / 83 |
| Skor en düşük–en yüksek | 17–48 | 22–114 | 25–156 |
| Uzunluk ort. (%99 / en çok) | 45.5 (51 / 55) | 62.3 (94 / 111) | 75.0 (118 / 133) |
| Kusursuz oranı | %0.0 | %9.9 | %10.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.2 / 11.1 | 7.5 / 22.5 |
| 10 karoda doğan görev | 1.29 | 1.38 | 1.50 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.2 · %2.3 / %32.0 / %65.7 (4632) · %1.9 · 10.6 | %44.5 · %36.2 / %27.3 / %36.4 (6534) · %0.7 · 10.9 | %58.5 · %49.6 / %23.4 / %27.0 (8305) · %0.9 · 10.2 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %5.2 · %3.5 / %0.0 / %96.5 (339) · %0.0 · 17.1 | %48.4 · %35.7 / %0.0 / %64.3 (476) · %0.0 · 19.1 | %85.8 · %70.9 / %0.2 / %28.9 (615) · %0.0 · 15.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.4 · %1.0 / %28.5 / %70.5 (884) · %0.0 · 12.6 | %22.4 · %18.1 / %27.3 / %54.6 (984) · %0.0 · 15.2 | %61.2 · %53.3 / %22.7 / %24.0 (1229) · %0.0 · 12.8 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %23.1 · %18.8 / %0.0 / %81.3 (32) · %16.7 · 15.3 | %28.3 · %22.9 / %0.0 / %77.1 (621) · %12.7 · 20.2 | %81.8 · %76.7 / %0.0 / %23.3 (1113) · %11.4 · 6.8 |
| Darboğaz: Daire | %25.7 | %26.0 | %22.5 |
| Darboğaz: Üçgen | %22.5 | %23.3 | %24.2 |
| Darboğaz: Kare | %26.9 | %25.2 | %27.9 |
| Darboğaz: Artı | %24.9 | %25.5 | %25.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.0 | %38.9 | %35.9 |
| Skorun elektrikten gelen payı | %0.9 | %15.9 | %13.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %17.6 | %18.2 | %18.9 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.2; deste r² = 0.07; şans r² = 0.08; beceri ×2.01.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.6, Uyumcu ↔ ana bot aynı tohum r² 0.28):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 60.6 | 11.9 | %9.9 | 4.8 | 1.9 | 69/92/64/93 |
| Erken 11–25 | %100.0 | 100.5 | 21.4 | %16.4 | 7.9 | 4.4 | 64/92/63/86 |
| Orta 26–50 | %100.0 | 142.1 | 31.3 | %19.3 | 8.6 | 4.4 | 55/84/60/77 |
| Geç 51–80 | %98.1 | 183.4 | 41.0 | %20.3 | 9.0 | 4.3 | 48/79/58/80 |
| Uzun 81+ | %33.4 | 225.4 | 50.1 | %20.2 | 9.3 | 3.6 | 39/—/—/94 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %22.5 / Üçgen %24.2 / Kare %27.9 / Artı %25.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.01 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.08 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.5 (ham: tamam %49.6, düşen %23.4, sonda açık %27.0; 8305 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %85.8 (ham: tamam %70.9, düşen %0.2, sonda açık %28.9; 615 görev) | %30.0–%85.0 | UYARI |
| D4.3 Enerji görevi başarısı (Planlayici) | %61.2 (ham: tamam %53.3, düşen %22.7, sonda açık %24.0; 1229 görev; ayrıca 344 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %81.8 (ham: tamam %76.7, düşen %0.0, sonda açık %23.3; 1113 görev) | %30.0–%85.0 | GEÇTİ |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (37/5209) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.62 (118 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.35 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.28 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %18.9 | ≤ %15.0 | UYARI |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %48.3 (1243), Hat %79.4 (97) | ikisi de ≥ %35.0 | GEÇTİ |

## bolunme-0

Değişiklik: bolunme=0. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.7 (4.3) | 54.6 (15.8) | 65.3 (19.1) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 51 / 75 | 44 / 63 / 92 |
| Skor en düşük–en yüksek | 18–44 | 23–124 | 27–175 |
| Uzunluk ort. (%99 / en çok) | 45.7 (53 / 55) | 64.3 (101 / 112) | 78.6 (126 / 156) |
| Kusursuz oranı | %0.0 | %11.4 | %11.2 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 7.3 / 12.0 | 8.8 / 24.8 |
| 10 karoda doğan görev | 1.29 | 1.39 | 1.53 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.5 · %3.2 / %29.1 / %67.7 (4629) · %1.4 · 12.4 | %47.8 · %38.7 / %25.3 / %36.1 (6806) · %0.8 · 11.0 | %60.8 · %51.5 / %23.3 / %25.2 (8878) · %0.8 · 10.2 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.9 · %0.6 / %0.6 / %98.9 (349) · %0.0 · 7.0 | %25.8 · %19.4 / %9.2 / %71.4 (500) · %0.0 · 23.2 | %70.1 · %56.9 / %7.4 / %35.7 (659) · %0.0 · 18.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %1.9 / %29.6 / %68.4 (884) · %0.0 · 14.8 | %23.7 · %19.4 / %26.0 / %54.6 (958) · %0.0 · 16.7 | %64.0 · %56.0 / %21.7 / %22.3 (1286) · %0.0 · 12.8 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %19.4 · %16.7 / %0.0 / %83.3 (36) · %16.7 · 13.3 | %28.8 · %23.7 / %0.0 / %76.3 (670) · %15.7 · 18.5 | %93.4 · %88.4 / %0.0 / %11.6 (1217) · %12.3 · 6.2 |
| Darboğaz: Daire | %27.3 | %25.1 | %27.3 |
| Darboğaz: Üçgen | %24.7 | %23.9 | %24.3 |
| Darboğaz: Kare | %24.0 | %23.8 | %24.3 |
| Darboğaz: Artı | %24.1 | %27.2 | %24.2 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.0 | %39.2 | %36.3 |
| Skorun elektrikten gelen payı | %0.7 | %16.3 | %14.0 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.3 | %13.0 | %13.0 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %31.7; deste r² = 0.03; şans r² = 0.04; beceri ×2.13.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.5, Uyumcu ↔ ana bot aynı tohum r² 0.21):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.0 | 11.8 | %6.4 | 4.9 | 2.2 | 72/88/69/98 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.2 | 4.6 | 66/83/64/97 |
| Orta 26–50 | %100.0 | 149.7 | 30.4 | %13.1 | 8.7 | 4.8 | 59/67/60/92 |
| Geç 51–80 | %98.8 | 193.5 | 39.7 | %13.9 | 9.1 | 4.4 | 51/45/66/91 |
| Uzun 81+ | %39.1 | 233.8 | 48.6 | %14.9 | 9.8 | 4.1 | 44/—/59/93 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %27.3 / Üçgen %24.3 / Kare %24.3 / Artı %24.2 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.13 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %60.8 (ham: tamam %51.5, düşen %23.3, sonda açık %25.2; 8878 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %70.1 (ham: tamam %56.9, düşen %7.4, sonda açık %35.7; 659 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %64.0 (ham: tamam %56.0, düşen %21.7, sonda açık %22.3; 1286 görev; ayrıca 362 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.4 (ham: tamam %88.4, düşen %0.0, sonda açık %11.6; 1217 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (37/5665) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.80 (126 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %50.6 (1512), Hat %44.9 (98) | ikisi de ≥ %35.0 | GEÇTİ |

## bolunme-30

Değişiklik: bolunme=30. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.6 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.5) | 50.5 (13.2) | 62.2 (17.6) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 36 / 48 / 68 | 41 / 59 / 87 |
| Skor en düşük–en yüksek | 14–45 | 20–109 | 18–139 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 53) | 61.3 (89 / 103) | 74.7 (115 / 131) |
| Kusursuz oranı | %0.0 | %9.8 | %10.3 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.0 / 10.3 | 7.7 / 22.0 |
| 10 karoda doğan görev | 1.30 | 1.40 | 1.53 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.0 · %2.2 / %34.3 / %63.5 (4643) · %0.0 · 12.8 | %42.3 · %34.5 / %31.0 / %34.5 (6514) · %0.7 · 11.3 | %56.7 · %47.9 / %26.6 / %25.5 (8352) · %1.0 · 10.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.2 (360) · %0.0 · 8.0 | %26.7 · %19.0 / %7.3 / %73.7 (510) · %0.0 · 23.3 | %67.0 · %54.1 / %11.7 / %34.2 (690) · %0.0 · 17.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.2 · %1.6 / %31.7 / %66.7 (880) · %0.0 · 10.7 | %20.5 · %16.3 / %32.2 / %51.5 (963) · %0.0 · 15.4 | %58.3 · %49.8 / %27.7 / %22.5 (1297) · %0.0 · 12.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %19.0 · %18.2 / %0.0 / %81.8 (22) · %0.0 · 24.3 | %32.5 · %26.0 / %0.0 / %74.0 (584) · %15.8 · 17.6 | %92.5 · %87.3 / %0.0 / %12.7 (1109) · %13.3 · 6.2 |
| Darboğaz: Daire | %26.2 | %23.5 | %23.8 |
| Darboğaz: Üçgen | %23.4 | %25.5 | %25.8 |
| Darboğaz: Kare | %24.7 | %25.3 | %25.6 |
| Darboğaz: Artı | %25.7 | %25.7 | %24.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %26.6 | %39.3 | %35.3 |
| Skorun elektrikten gelen payı | %0.7 | %15.3 | %14.7 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.3 | %13.0 | %13.0 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %31.3; deste r² = 0.04; şans r² = 0.05; beceri ×2.04.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.5, Uyumcu ↔ ana bot aynı tohum r² 0.24):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.1 | 11.8 | %6.5 | 4.9 | 1.9 | 67/83/58/99 |
| Erken 11–25 | %100.0 | 105.8 | 21.0 | %11.2 | 8.0 | 4.3 | 61/80/60/96 |
| Orta 26–50 | %100.0 | 149.6 | 30.5 | %13.2 | 8.8 | 4.4 | 55/63/58/90 |
| Geç 51–80 | %98.3 | 192.7 | 39.7 | %14.2 | 9.3 | 4.4 | 46/49/56/91 |
| Uzun 81+ | %30.9 | 231.8 | 48.0 | %14.3 | 10.3 | 3.6 | 29/—/71/97 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.8 / Üçgen %25.8 / Kare %25.6 / Artı %24.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.04 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %56.7 (ham: tamam %47.9, düşen %26.6, sonda açık %25.5; 8352 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %67.0 (ham: tamam %54.1, düşen %11.7, sonda açık %34.2; 690 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %58.3 (ham: tamam %49.8, düşen %27.7, sonda açık %22.5; 1297 görev; ayrıca 291 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.5 (ham: tamam %87.3, düşen %0.0, sonda açık %12.7; 1109 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.8 (40/5023) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.56 (115 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.28 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %46.2 (1261), Hat %49.1 (106) | ikisi de ≥ %35.0 | GEÇTİ |

## gorev-10

Değişiklik: gorevOlasilik=10. Bot başına 1000 oyun, tohum 1000–1999. Süre 5.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.2 (4.5) | 46.7 (12.1) | 50.4 (12.2) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 34 / 45 / 62 | 36 / 49 / 66 |
| Skor en düşük–en yüksek | 14–49 | 20–113 | 20–123 |
| Uzunluk ort. (%99 / en çok) | 45.2 (49 / 53) | 56.7 (80 / 90) | 62.3 (91 / 111) |
| Kusursuz oranı | %0.0 | %10.2 | %10.6 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.2 | 5.8 / 5.9 | 6.6 / 10.7 |
| 10 karoda doğan görev | 0.76 | 0.82 | 0.88 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.2 · %2.2 / %30.7 / %67.1 (2684) · %1.7 · 13.6 | %47.0 · %36.6 / %25.5 / %37.9 (3516) · %0.5 · 10.5 | %61.0 · %49.2 / %22.6 / %28.2 (4011) · %0.7 · 9.2 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %1.0 / %99.0 (202) · %0.0 · 0.0 | %26.1 · %18.1 / %8.5 / %73.5 (260) · %0.0 · 20.7 | %65.7 · %50.7 / %9.7 / %39.6 (298) · %0.0 · 16.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %30.5 / %69.5 (544) · %0.0 · 0.0 | %25.0 · %19.3 / %28.0 / %52.7 (554) · %0.0 · 17.4 | %61.5 · %51.0 / %21.9 / %27.0 (625) · %0.0 · 11.8 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %12.5 · %6.3 / %0.0 / %93.8 (16) · %100.0 · 0.0 | %29.7 · %23.6 / %0.0 / %76.4 (331) · %14.1 · 17.0 | %94.1 · %87.5 / %0.0 / %12.5 (529) · %12.5 · 5.7 |
| Darboğaz: Daire | %24.8 | %23.4 | %24.7 |
| Darboğaz: Üçgen | %23.9 | %26.0 | %23.9 |
| Darboğaz: Kare | %24.8 | %25.9 | %25.6 |
| Darboğaz: Artı | %26.6 | %24.8 | %25.9 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %39.9 | %38.2 |
| Skorun elektrikten gelen payı | %0.8 | %15.9 | %13.8 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.3 | %12.5 | %12.7 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.08; şans r² = 0.08; beceri ×1.67.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %1.1, Uyumcu ↔ ana bot aynı tohum r² 0.32):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.1 | 11.8 | %6.4 | 4.9 | 1.2 | 70/85/68/98 |
| Erken 11–25 | %100.0 | 105.4 | 20.9 | %11.1 | 8.2 | 2.9 | 65/64/61/95 |
| Orta 26–50 | %100.0 | 148.7 | 30.3 | %13.5 | 8.8 | 3.2 | 57/58/58/92 |
| Geç 51–80 | %92.4 | 185.3 | 38.0 | %14.0 | 9.2 | 3.0 | 47/55/58/95 |
| Uzun 81+ | %4.1 | 223.6 | 46.9 | %15.5 | 8.6 | 3.4 | —/—/—/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.7 / Üçgen %23.9 / Kare %25.6 / Artı %25.9 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.67 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.08 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %61.0 (ham: tamam %49.2, düşen %22.6, sonda açık %28.2; 4011 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %65.7 (ham: tamam %50.7, düşen %9.7, sonda açık %39.6; 298 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %61.5 (ham: tamam %51.0, düşen %21.9, sonda açık %27.0; 625 görev; ayrıca 154 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %94.1 (ham: tamam %87.5, düşen %0.0, sonda açık %12.5; 529 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (14/2443) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.02 (91 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 0.79 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.24 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.7 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %46.7 (300), Hat %55.0 (20) | ikisi de ≥ %35.0 | GEÇTİ |

## gorev-15

Değişiklik: gorevOlasilik=15. Bot başına 1000 oyun, tohum 1000–1999. Süre 6.4 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.3 (4.5) | 50.3 (14.2) | 56.3 (14.9) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 35 / 48 / 69 | 39 / 54 / 77 |
| Skor en düşük–en yüksek | 14–49 | 20–132 | 20–114 |
| Uzunluk ort. (%99 / en çok) | 45.4 (49 / 55) | 60.3 (89 / 103) | 69.2 (107 / 123) |
| Kusursuz oranı | %0.0 | %10.6 | %10.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.4 | 6.4 / 8.9 | 7.2 / 17.0 |
| 10 karoda doğan görev | 1.05 | 1.13 | 1.23 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.7 · %2.6 / %30.9 / %66.5 (3712) · %1.0 · 12.7 | %47.2 · %37.8 / %26.1 / %36.1 (5141) · %0.4 · 10.9 | %60.9 · %50.5 / %23.2 / %26.3 (6230) · %0.8 · 9.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.3 / %0.7 / %99.0 (291) · %0.0 · 33.0 | %25.8 · %18.7 / %7.3 / %74.1 (386) · %0.0 · 20.9 | %67.9 · %54.4 / %10.2 / %35.4 (463) · %0.0 · 17.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %29.9 / %69.9 (730) · %0.0 · 5.5 | %25.0 · %19.8 / %28.2 / %51.9 (772) · %0.0 · 17.0 | %59.1 · %50.6 / %24.3 / %25.1 (946) · %0.0 · 12.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %9.1 / %0.0 / %90.9 (22) · %50.0 · 2.0 | %27.7 · %23.1 / %0.0 / %76.9 (493) · %15.8 · 18.3 | %92.6 · %87.1 / %0.0 / %12.9 (858) · %12.7 · 5.8 |
| Darboğaz: Daire | %24.8 | %23.0 | %23.3 |
| Darboğaz: Üçgen | %24.0 | %25.2 | %24.8 |
| Darboğaz: Kare | %24.7 | %27.4 | %25.7 |
| Darboğaz: Artı | %26.5 | %24.5 | %26.2 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %39.2 | %37.6 |
| Skorun elektrikten gelen payı | %0.8 | %16.3 | %13.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.3 | %12.7 | %12.8 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.05; şans r² = 0.06; beceri ×1.86.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %1.4, Uyumcu ↔ ana bot aynı tohum r² 0.27):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.1 | 11.8 | %6.3 | 4.9 | 1.6 | 71/81/62/100 |
| Erken 11–25 | %100.0 | 105.6 | 20.9 | %11.0 | 8.1 | 3.7 | 67/77/62/96 |
| Orta 26–50 | %100.0 | 149.5 | 30.4 | %13.4 | 8.7 | 4.0 | 56/59/59/91 |
| Geç 51–80 | %96.7 | 190.1 | 39.0 | %14.0 | 9.0 | 3.7 | 49/56/51/88 |
| Uzun 81+ | %18.2 | 234.1 | 48.0 | %14.1 | 9.7 | 3.4 | 28/—/—/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.3 / Üçgen %24.8 / Kare %25.7 / Artı %26.2 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.86 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.06 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %60.9 (ham: tamam %50.5, düşen %23.2, sonda açık %26.3; 6230 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %67.9 (ham: tamam %54.4, düşen %10.2, sonda açık %35.4; 463 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %59.1 (ham: tamam %50.6, düşen %24.3, sonda açık %25.1; 946 görev; ayrıca 232 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.6 (ham: tamam %87.1, düşen %0.0, sonda açık %12.9; 858 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (26/3877) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.38 (107 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.10 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.26 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.8 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %49.0 (769), Hat %55.6 (45) | ikisi de ≥ %35.0 | GEÇTİ |

## gorev-25

Değişiklik: gorevOlasilik=25. Bot başına 1000 oyun, tohum 1000–1999. Süre 10.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.5 (4.6) | 56.9 (18.0) | 71.2 (22.3) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 38 / 54 / 79 | 46 / 68 / 101 |
| Skor en düşük–en yüksek | 14–49 | 20–152 | 20–160 |
| Uzunluk ort. (%99 / en çok) | 45.6 (53 / 57) | 66.8 (108 / 124) | 85.1 (133 / 152) |
| Kusursuz oranı | %0.0 | %11.4 | %10.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 7.6 / 14.2 | 9.1 / 31.0 |
| 10 karoda doğan görev | 1.53 | 1.61 | 1.78 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.7 · %2.6 / %32.0 / %65.4 (5441) · %0.7 · 13.8 | %45.9 · %37.7 / %27.4 / %35.0 (8161) · %0.5 · 11.5 | %59.3 · %51.0 / %24.4 / %24.6 (11120) · %0.9 · 10.8 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.2 / %0.5 / %99.3 (407) · %0.0 · 33.0 | %28.9 · %22.4 / %7.9 / %69.7 (595) · %0.0 · 24.9 | %67.5 · %55.2 / %9.5 / %35.2 (860) · %0.0 · 20.2 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.9 · %0.7 / %28.9 / %70.4 (1072) · %0.0 · 12.9 | %24.6 · %20.8 / %28.8 / %50.4 (1204) · %0.0 · 17.0 | %62.9 · %56.1 / %22.8 / %21.1 (1647) · %0.0 · 13.7 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %10.0 · %6.7 / %0.0 / %93.3 (45) · %33.3 · 12.3 | %30.6 · %25.6 / %0.0 / %74.4 (793) · %12.8 · 19.6 | %91.3 · %87.2 / %0.0 / %12.8 (1549) · %11.3 · 6.7 |
| Darboğaz: Daire | %24.4 | %23.5 | %26.1 |
| Darboğaz: Üçgen | %24.2 | %25.4 | %25.0 |
| Darboğaz: Kare | %24.8 | %27.1 | %23.3 |
| Darboğaz: Artı | %26.6 | %24.0 | %25.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.4 | %34.8 |
| Skorun elektrikten gelen payı | %0.7 | %16.7 | %13.9 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %13.1 | %13.2 |
| Erken çöküş | %0.0 | %0.1 | %0.2 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.02; şans r² = 0.02; beceri ×2.34.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %4.8, Uyumcu ↔ ana bot aynı tohum r² 0.21):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.4 | 71/86/63/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %11.0 | 8.0 | 5.4 | 66/77/64/95 |
| Orta 26–50 | %100.0 | 150.4 | 30.6 | %13.3 | 8.6 | 5.1 | 57/67/64/90 |
| Geç 51–80 | %99.2 | 195.8 | 40.2 | %14.0 | 9.1 | 5.0 | 51/52/61/89 |
| Uzun 81+ | %53.4 | 239.5 | 49.4 | %14.3 | 9.9 | 4.5 | 40/36/59/89 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %26.1 / Üçgen %25.0 / Kare %23.3 / Artı %25.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.34 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.3 (ham: tamam %51.0, düşen %24.4, sonda açık %24.6; 11120 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %67.5 (ham: tamam %55.2, düşen %9.5, sonda açık %35.2; 860 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %62.9 (ham: tamam %56.1, düşen %22.8, sonda açık %21.1; 1647 görev; ayrıca 421 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.3 (ham: tamam %87.2, düşen %0.0, sonda açık %12.8; 1549 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (49/7071) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.2 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.96 (133 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.60 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.31 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.2 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %51.3 (2195), Hat %51.6 (153) | ikisi de ≥ %35.0 | GEÇTİ |

## gorev-30

Değişiklik: gorevOlasilik=30. Bot başına 1000 oyun, tohum 1000–1999. Süre 12.6 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.5 (4.7) | 60.4 (19.8) | 79.7 (25.4) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 39 / 56 / 83 | 50 / 76 / 114 |
| Skor en düşük–en yüksek | 14–49 | 20–159 | 20–168 |
| Uzunluk ort. (%99 / en çok) | 45.7 (53 / 57) | 70.1 (110 / 134) | 94.4 (159 / 186) |
| Kusursuz oranı | %0.0 | %11.7 | %10.8 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 8.2 / 16.9 | 10.2 / 39.2 |
| 10 karoda doğan görev | 1.72 | 1.80 | 2.00 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.7 · %2.7 / %32.4 / %64.9 (6150) · %0.6 · 13.9 | %45.4 · %37.8 / %28.1 / %34.1 (9572) · %0.4 · 11.8 | %58.7 · %51.6 / %24.6 / %23.8 (13875) · %0.9 · 11.4 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.3 · %0.2 / %0.4 / %99.4 (470) · %0.0 · 33.0 | %30.2 · %24.0 / %9.0 / %67.0 (709) · %0.0 · 27.1 | %70.5 · %58.2 / %10.3 / %31.6 (1092) · %0.0 · 21.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.1 · %0.8 / %29.2 / %70.0 (1214) · %0.0 · 11.5 | %25.0 · %21.2 / %28.7 / %50.1 (1406) · %0.0 · 18.1 | %62.9 · %56.6 / %23.8 / %19.6 (2003) · %0.0 · 14.6 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %18.8 · %12.5 / %0.0 / %87.5 (48) · %33.3 · 12.5 | %31.7 · %27.2 / %0.0 / %72.8 (931) · %12.3 · 20.9 | %92.0 · %88.8 / %0.0 / %11.2 (1956) · %10.5 · 7.5 |
| Darboğaz: Daire | %24.1 | %23.8 | %25.4 |
| Darboğaz: Üçgen | %24.5 | %25.5 | %25.7 |
| Darboğaz: Kare | %24.8 | %26.4 | %24.8 |
| Darboğaz: Artı | %26.7 | %24.2 | %24.2 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.1 | %37.5 | %34.4 |
| Skorun elektrikten gelen payı | %0.7 | %17.3 | %14.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %13.2 | %13.4 |
| Erken çöküş | %0.0 | %0.1 | %0.3 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.02; şans r² = 0.03; beceri ×2.61.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %5.5, Uyumcu ↔ ana bot aynı tohum r² 0.18):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.7 | 71/88/63/99 |
| Erken 11–25 | %100.0 | 105.8 | 20.9 | %10.9 | 8.0 | 6.0 | 65/82/67/97 |
| Orta 26–50 | %100.0 | 150.8 | 30.6 | %13.2 | 8.5 | 5.8 | 60/71/64/92 |
| Geç 51–80 | %99.6 | 197.8 | 40.6 | %14.0 | 9.2 | 5.5 | 51/63/58/89 |
| Uzun 81+ | %70.0 | 246.3 | 51.0 | %14.5 | 9.6 | 4.9 | 41/34/61/88 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.4 / Üçgen %25.7 / Kare %24.8 / Artı %24.2 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.61 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.7 (ham: tamam %51.6, düşen %24.6, sonda açık %23.8; 13875 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %70.5 (ham: tamam %58.2, düşen %10.3, sonda açık %31.6; 1092 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %62.9 (ham: tamam %56.6, düşen %23.8, sonda açık %19.6; 2003 görev; ayrıca 550 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.0 (ham: tamam %88.8, düşen %0.0, sonda açık %11.2; 1956 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (66/8926) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.3 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.53 (159 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.80 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.32 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.4 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %50.9 (3008), Hat %62.9 (210) | ikisi de ≥ %35.0 | GEÇTİ |

## gorev-azalma-70

Açık görev başına olasılık daha hızlı düşer (aynı anda az görev).

Değişiklik: gorevAzalma=70. Bot başına 1000 oyun, tohum 1000–1999. Süre 6.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.5) | 50.8 (13.9) | 58.5 (15.4) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 36 / 48 / 69 | 40 / 57 / 79 |
| Skor en düşük–en yüksek | 14–49 | 20–132 | 20–118 |
| Uzunluk ort. (%99 / en çok) | 45.5 (51 / 55) | 60.9 (87 / 103) | 71.4 (106 / 129) |
| Kusursuz oranı | %0.0 | %10.7 | %10.6 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.5 / 9.4 | 7.5 / 18.8 |
| 10 karoda doğan görev | 1.03 | 1.12 | 1.29 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.0 · %3.0 / %32.5 / %64.6 (3651) · %0.9 · 12.6 | %47.9 · %39.5 / %26.8 / %33.7 (5149) · %0.3 · 10.8 | %61.1 · %51.5 / %23.0 / %25.5 (6733) · %0.8 · 9.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.4 / %0.7 / %98.9 (278) · %0.0 · 33.0 | %27.6 · %21.0 / %8.4 / %70.6 (381) · %0.0 · 21.6 | %68.0 · %56.1 / %9.4 / %34.5 (501) · %0.0 · 17.5 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %31.8 / %67.8 (721) · %0.0 · 14.0 | %25.9 · %21.3 / %28.9 / %49.9 (776) · %0.0 · 16.7 | %61.4 · %53.3 / %23.4 / %23.2 (1007) · %0.0 · 12.0 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %13.0 · %10.3 / %0.0 / %89.7 (29) · %33.3 · 12.3 | %30.8 · %25.0 / %0.0 / %75.0 (525) · %18.3 · 17.3 | %92.6 · %87.0 / %0.0 / %13.0 (966) · %11.4 · 6.1 |
| Darboğaz: Daire | %24.6 | %22.7 | %23.4 |
| Darboğaz: Üçgen | %24.1 | %25.1 | %24.2 |
| Darboğaz: Kare | %24.8 | %27.5 | %25.1 |
| Darboğaz: Artı | %26.5 | %24.7 | %27.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %39.2 | %36.7 |
| Skorun elektrikten gelen payı | %0.8 | %16.4 | %13.5 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.8 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.05; şans r² = 0.05; beceri ×1.92.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.8, Uyumcu ↔ ana bot aynı tohum r² 0.22):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 1.9 | 71/87/62/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 4.2 | 66/71/62/95 |
| Orta 26–50 | %100.0 | 149.5 | 30.4 | %13.3 | 8.7 | 4.0 | 57/58/63/90 |
| Geç 51–80 | %98.2 | 191.1 | 39.2 | %14.0 | 9.2 | 3.8 | 49/58/56/91 |
| Uzun 81+ | %22.5 | 229.5 | 47.3 | %14.4 | 9.6 | 3.2 | 45/—/—/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.4 / Üçgen %24.2 / Kare %25.1 / Artı %27.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.92 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %61.1 (ham: tamam %51.5, düşen %23.0, sonda açık %25.5; 6733 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %68.0 (ham: tamam %56.1, düşen %9.4, sonda açık %34.5; 501 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %61.4 (ham: tamam %53.3, düşen %23.4, sonda açık %23.2; 1007 görev; ayrıca 243 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.6 (ham: tamam %87.0, düşen %0.0, sonda açık %13.0; 966 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (27/4287) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.36 (106 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.15 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.26 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %49.2 (866), Hat %58.5 (53) | ikisi de ≥ %35.0 | GEÇTİ |

## gorev-azalma-95

Değişiklik: gorevAzalma=95. Bot başına 1000 oyun, tohum 1000–1999. Süre 10.5 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.5 (4.6) | 57.6 (19.4) | 69.8 (22.5) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 38 / 53 / 81 | 44 / 66 / 100 |
| Skor en düşük–en yüksek | 14–49 | 20–174 | 20–173 |
| Uzunluk ort. (%99 / en çok) | 45.6 (53 / 55) | 67.3 (110 / 128) | 84.0 (139 / 188) |
| Kusursuz oranı | %0.0 | %11.4 | %10.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 7.7 / 14.6 | 9.0 / 30.0 |
| 10 karoda doğan görev | 1.61 | 1.70 | 1.81 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.5 · %2.4 / %30.7 / %66.9 (5760) · %0.7 · 13.3 | %45.3 · %36.4 / %26.8 / %36.8 (8707) · %0.5 · 11.5 | %58.0 · %49.2 / %24.0 / %26.8 (11168) · %0.8 · 10.8 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.2 / %0.5 / %99.3 (427) · %0.0 · 33.0 | %27.6 · %20.8 / %7.9 / %71.3 (621) · %0.0 · 25.8 | %67.8 · %53.7 / %9.5 / %36.8 (843) · %0.0 · 20.5 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.1 · %0.7 / %26.9 / %72.4 (1120) · %0.0 · 10.4 | %25.4 · %20.8 / %27.5 / %51.7 (1262) · %0.0 · 18.2 | %62.2 · %54.9 / %23.1 / %22.0 (1660) · %0.0 · 13.7 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %12.5 · %8.3 / %0.0 / %91.7 (36) · %33.3 · 12.3 | %28.8 · %23.6 / %0.0 / %76.4 (832) · %16.3 · 19.3 | %91.1 · %85.3 / %0.0 / %14.7 (1528) · %10.8 · 7.0 |
| Darboğaz: Daire | %24.3 | %23.8 | %25.2 |
| Darboğaz: Üçgen | %24.3 | %24.8 | %25.7 |
| Darboğaz: Kare | %24.9 | %27.3 | %24.4 |
| Darboğaz: Artı | %26.5 | %24.2 | %24.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.2 | %35.7 |
| Skorun elektrikten gelen payı | %0.8 | %17.0 | %13.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %13.1 | %13.1 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.02; şans r² = 0.02; beceri ×2.29.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %5.3, Uyumcu ↔ ana bot aynı tohum r² 0.23):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.1 | 71/85/62/99 |
| Erken 11–25 | %100.0 | 105.8 | 20.9 | %10.9 | 8.0 | 5.0 | 66/78/65/95 |
| Orta 26–50 | %100.0 | 150.2 | 30.6 | %13.4 | 8.6 | 5.1 | 57/64/64/90 |
| Geç 51–80 | %98.7 | 196.5 | 40.3 | %13.9 | 9.1 | 5.1 | 49/58/58/88 |
| Uzun 81+ | %50.8 | 243.2 | 50.1 | %14.1 | 9.6 | 4.6 | 39/39/61/90 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.2 / Üçgen %25.7 / Kare %24.4 / Artı %24.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.29 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.0 (ham: tamam %49.2, düşen %24.0, sonda açık %26.8; 11168 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %67.8 (ham: tamam %53.7, düşen %9.5, sonda açık %36.8; 843 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %62.2 (ham: tamam %54.9, düşen %23.1, sonda açık %22.0; 1660 görev; ayrıca 411 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.1 (ham: tamam %85.3, düşen %0.0, sonda açık %14.7; 1528 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (46/6858) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.09 (139 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.63 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.32 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.1 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %49.2 (2241), Hat %58.0 (150) | ikisi de ≥ %35.0 | GEÇTİ |

## buyutme-taban-3

Değişiklik: buyutmeTaban=3. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.5 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.6 (4.6) | 55.1 (16.4) | 66.3 (20.6) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 38 / 52 / 75 | 44 / 63 / 94 |
| Skor en düşük–en yüksek | 14–49 | 20–148 | 20–156 |
| Uzunluk ort. (%99 / en çok) | 45.7 (53 / 59) | 65.1 (100 / 108) | 79.7 (124 / 165) |
| Kusursuz oranı | %0.0 | %11.1 | %10.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 7.2 / 12.8 | 8.6 / 26.1 |
| 10 karoda doğan görev | 1.30 | 1.40 | 1.55 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %5.0 · %3.6 / %31.4 / %65.0 (4664) · %1.2 · 12.6 | %50.0 · %40.7 / %25.3 / %34.0 (6894) · %1.1 · 9.9 | %62.9 · %54.0 / %22.0 / %24.1 (9000) · %1.4 · 9.2 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %28.2 · %20.9 / %7.8 / %71.3 (498) · %0.0 · 24.2 | %67.5 · %55.2 / %10.5 / %34.3 (659) · %0.0 · 19.1 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.4 / %70.2 (905) · %0.0 · 11.3 | %24.7 · %20.4 / %27.9 / %51.7 (1021) · %0.0 · 17.4 | %61.7 · %54.0 / %22.7 / %23.3 (1354) · %0.0 · 13.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %16.7 · %11.4 / %0.0 / %88.6 (35) · %25.0 · 13.0 | %30.9 · %26.4 / %0.0 / %73.6 (689) · %14.8 · 18.3 | %91.6 · %86.4 / %0.0 / %13.6 (1333) · %10.2 · 6.5 |
| Darboğaz: Daire | %24.7 | %23.7 | %23.5 |
| Darboğaz: Üçgen | %24.2 | %25.1 | %25.4 |
| Darboğaz: Kare | %24.7 | %27.6 | %24.1 |
| Darboğaz: Artı | %26.5 | %23.6 | %27.2 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.1 | %38.5 | %35.7 |
| Skorun elektrikten gelen payı | %0.8 | %16.6 | %14.0 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %13.0 | %13.2 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.02; şans r² = 0.03; beceri ×2.17.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.6, Uyumcu ↔ ana bot aynı tohum r² 0.24):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.1 | 11.8 | %6.3 | 4.9 | 2.4 | 76/81/65/98 |
| Erken 11–25 | %100.0 | 105.9 | 21.0 | %10.9 | 8.1 | 4.8 | 69/78/65/97 |
| Orta 26–50 | %100.0 | 149.7 | 30.5 | %13.4 | 8.6 | 4.7 | 60/66/61/89 |
| Geç 51–80 | %98.4 | 193.5 | 39.8 | %14.1 | 9.1 | 4.6 | 53/49/55/88 |
| Uzun 81+ | %43.7 | 234.4 | 48.4 | %14.5 | 10.1 | 3.9 | 48/—/64/90 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.5 / Üçgen %25.4 / Kare %24.1 / Artı %27.2 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.17 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %62.9 (ham: tamam %54.0, düşen %22.0, sonda açık %24.1; 9000 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %67.5 (ham: tamam %55.2, düşen %10.5, sonda açık %34.3; 659 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %61.7 (ham: tamam %54.0, düşen %22.7, sonda açık %23.3; 1354 görev; ayrıca 327 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.6 (ham: tamam %86.4, düşen %0.0, sonda açık %13.6; 1333 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %1.2 (69/5952) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.76 (124 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.31 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.2 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %53.0 (1646), Hat %49.1 (108) | ikisi de ≥ %35.0 | GEÇTİ |

## buyutme-taban-5

Değişiklik: buyutmeTaban=5. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.7 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.3 (4.5) | 52.3 (15.2) | 61.4 (18.0) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 36 / 50 / 72 | 41 / 59 / 85 |
| Skor en düşük–en yüksek | 14–49 | 20–139 | 20–156 |
| Uzunluk ort. (%99 / en çok) | 45.4 (53 / 55) | 62.2 (97 / 108) | 74.6 (115 / 142) |
| Kusursuz oranı | %0.0 | %10.9 | %10.4 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.4 | 6.8 / 10.5 | 7.8 / 21.8 |
| 10 karoda doğan görev | 1.30 | 1.38 | 1.52 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.9 · %2.1 / %31.7 / %66.2 (4630) · %1.0 · 13.9 | %43.3 · %34.6 / %27.9 / %37.5 (6538) · %0.3 · 12.3 | %57.1 · %47.9 / %24.7 / %27.5 (8330) · %0.7 · 11.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (348) · %0.0 · 33.0 | %28.2 · %20.6 / %7.4 / %72.0 (472) · %0.0 · 23.2 | %66.0 · %54.8 / %9.0 / %36.2 (602) · %0.0 · 18.6 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.7 / %69.9 (897) · %0.0 · 11.3 | %25.3 · %20.3 / %27.6 / %52.2 (987) · %0.0 · 16.5 | %60.5 · %52.4 / %22.7 / %24.9 (1264) · %0.0 · 12.6 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %12.5 · %8.3 / %0.0 / %91.7 (24) · %50.0 · 16.5 | %27.6 · %22.8 / %0.0 / %77.2 (562) · %13.3 · 19.4 | %89.7 · %84.1 / %0.0 / %15.9 (1110) · %11.4 · 6.4 |
| Darboğaz: Daire | %24.5 | %23.5 | %24.1 |
| Darboğaz: Üçgen | %24.1 | %25.1 | %24.8 |
| Darboğaz: Kare | %24.7 | %27.4 | %24.0 |
| Darboğaz: Artı | %26.7 | %24.0 | %27.1 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.3 | %38.9 | %36.0 |
| Skorun elektrikten gelen payı | %0.8 | %16.5 | %13.8 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.8 | %13.0 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.03; şans r² = 0.03; beceri ×2.03.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.6, Uyumcu ↔ ana bot aynı tohum r² 0.20):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 1.6 | 68/84/63/98 |
| Erken 11–25 | %100.0 | 105.8 | 20.9 | %10.9 | 8.1 | 4.4 | 64/76/63/94 |
| Orta 26–50 | %100.0 | 149.6 | 30.5 | %13.4 | 8.6 | 4.5 | 53/59/59/89 |
| Geç 51–80 | %97.8 | 192.7 | 39.6 | %14.0 | 9.2 | 4.3 | 47/49/57/84 |
| Uzun 81+ | %32.6 | 232.6 | 48.0 | %14.5 | 10.1 | 3.4 | 37/—/55/97 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.1 / Üçgen %24.8 / Kare %24.0 / Artı %27.1 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.03 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %57.1 (ham: tamam %47.9, düşen %24.7, sonda açık %27.5; 8330 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %66.0 (ham: tamam %54.8, düşen %9.0, sonda açık %36.2; 602 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %60.5 (ham: tamam %52.4, düşen %22.7, sonda açık %24.9; 1264 görev; ayrıca 301 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %89.7 (ham: tamam %84.1, düşen %0.0, sonda açık %15.9; 1110 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (27/4980) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.56 (115 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %47.2 (1252), Hat %48.7 (78) | ikisi de ≥ %35.0 | GEÇTİ |

## buyutme-adim-15

Değişiklik: buyutmeAdim=15. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.7 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.5) | 52.3 (15.1) | 60.7 (17.1) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 36 / 50 / 71 | 40 / 58 / 84 |
| Skor en düşük–en yüksek | 14–49 | 20–142 | 20–132 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 53) | 62.2 (94 / 108) | 74.3 (113 / 127) |
| Kusursuz oranı | %0.0 | %10.8 | %10.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.7 / 10.5 | 7.8 / 21.5 |
| 10 karoda doğan görev | 1.30 | 1.38 | 1.52 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.6 · %2.6 / %31.6 / %65.8 (4643) · %0.0 · 13.6 | %43.3 · %34.5 / %27.2 / %38.3 (6536) · %0.3 · 12.0 | %56.3 · %47.0 / %24.3 / %28.6 (8310) · %0.5 · 11.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (349) · %0.0 · 33.0 | %28.0 · %20.6 / %7.2 / %72.2 (472) · %0.0 · 23.2 | %66.7 · %54.2 / %10.1 / %35.7 (613) · %0.0 · 18.5 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (901) · %0.0 · 11.3 | %25.0 · %20.0 / %27.5 / %52.4 (988) · %0.0 · 16.3 | %61.4 · %53.1 / %22.6 / %24.3 (1245) · %0.0 · 13.0 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %15.0 · %10.3 / %0.0 / %89.7 (29) · %33.3 · 12.3 | %29.5 · %24.5 / %0.0 / %75.5 (564) · %17.4 · 18.7 | %91.2 · %85.6 / %0.0 / %14.4 (1108) · %11.4 · 6.5 |
| Darboğaz: Daire | %24.4 | %23.7 | %24.8 |
| Darboğaz: Üçgen | %24.0 | %24.8 | %25.3 |
| Darboğaz: Kare | %24.9 | %27.4 | %24.4 |
| Darboğaz: Artı | %26.7 | %24.0 | %25.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %39.0 | %36.8 |
| Skorun elektrikten gelen payı | %0.8 | %16.5 | %13.2 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.8 | %13.0 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.03; şans r² = 0.03; beceri ×2.00.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.5, Uyumcu ↔ ana bot aynı tohum r² 0.21):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.0 | 71/83/63/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 4.4 | 64/78/64/96 |
| Orta 26–50 | %100.0 | 149.8 | 30.5 | %13.4 | 8.6 | 4.3 | 51/59/61/89 |
| Geç 51–80 | %97.7 | 193.2 | 39.7 | %14.0 | 9.1 | 4.2 | 42/53/59/88 |
| Uzun 81+ | %31.5 | 231.8 | 47.9 | %14.3 | 9.7 | 3.6 | 22/—/—/81 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.8 / Üçgen %25.3 / Kare %24.4 / Artı %25.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.00 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %56.3 (ham: tamam %47.0, düşen %24.3, sonda açık %28.6; 8310 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %66.7 (ham: tamam %54.2, düşen %10.1, sonda açık %35.7; 613 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %61.4 (ham: tamam %53.1, düşen %22.6, sonda açık %24.3; 1245 görev; ayrıca 308 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.2 (ham: tamam %85.6, düşen %0.0, sonda açık %14.4; 1108 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (21/4900) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.51 (113 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.28 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %42.0 (1187), Hat %52.6 (78) | ikisi de ≥ %35.0 | GEÇTİ |

## buyutme-adim-30

Değişiklik: buyutmeAdim=30. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 53.4 (15.7) | 63.0 (19.0) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 51 / 73 | 42 / 60 / 89 |
| Skor en düşük–en yüksek | 14–49 | 20–142 | 20–178 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 55) | 63.4 (97 / 108) | 76.6 (122 / 151) |
| Kusursuz oranı | %0.0 | %11.0 | %10.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.9 / 11.4 | 8.0 / 23.5 |
| 10 karoda doğan görev | 1.30 | 1.39 | 1.53 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4645) · %0.8 · 13.3 | %46.0 · %37.1 / %26.8 / %36.1 (6676) · %0.4 · 11.4 | %59.4 · %50.1 / %23.5 / %26.3 (8585) · %0.6 · 10.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %28.3 · %20.8 / %7.1 / %72.1 (481) · %0.0 · 23.4 | %68.1 · %54.7 / %9.2 / %36.1 (640) · %0.0 · 18.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (901) · %0.0 · 11.3 | %25.0 · %20.2 / %27.7 / %52.1 (1005) · %0.0 · 16.6 | %62.5 · %54.9 / %22.5 / %22.7 (1287) · %0.0 · 13.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.4 · %25.3 / %0.0 / %74.7 (616) · %16.7 · 18.6 | %91.6 · %86.4 / %0.0 / %13.6 (1195) · %10.9 · 6.4 |
| Darboğaz: Daire | %24.5 | %23.0 | %25.2 |
| Darboğaz: Üçgen | %24.0 | %25.0 | %24.1 |
| Darboğaz: Kare | %24.8 | %27.6 | %24.3 |
| Darboğaz: Artı | %26.7 | %24.5 | %26.4 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.8 | %36.3 |
| Skorun elektrikten gelen payı | %0.8 | %16.5 | %13.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %13.0 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.03; şans r² = 0.04; beceri ×2.07.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.1, Uyumcu ↔ ana bot aynı tohum r² 0.19):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.0 | 71/83/63/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 4.6 | 66/77/64/96 |
| Orta 26–50 | %100.0 | 149.8 | 30.5 | %13.3 | 8.5 | 4.5 | 56/62/63/89 |
| Geç 51–80 | %98.2 | 193.8 | 39.8 | %14.0 | 9.2 | 4.4 | 47/55/57/89 |
| Uzun 81+ | %36.6 | 235.3 | 48.5 | %14.0 | 9.8 | 3.8 | 40/—/65/91 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.2 / Üçgen %24.1 / Kare %24.3 / Artı %26.4 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.07 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.4 (ham: tamam %50.1, düşen %23.5, sonda açık %26.3; 8585 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %68.1 (ham: tamam %54.7, düşen %9.2, sonda açık %36.1; 640 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %62.5 (ham: tamam %54.9, düşen %22.5, sonda açık %22.7; 1287 görev; ayrıca 309 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.6 (ham: tamam %86.4, düşen %0.0, sonda açık %13.6; 1195 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (27/5360) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.71 (122 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %47.5 (1367), Hat %54.9 (82) | ikisi de ≥ %35.0 | GEÇTİ |

## odul-3

Değişiklik: gorevOdul=3. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.3 (4.5) | 49.8 (13.0) | 55.4 (14.0) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 36 / 48 / 67 | 39 / 53 / 74 |
| Skor en düşük–en yüksek | 14–49 | 20–124 | 20–110 |
| Uzunluk ort. (%99 / en çok) | 45.4 (51 / 53) | 59.6 (84 / 92) | 68.4 (98 / 104) |
| Kusursuz oranı | %0.0 | %10.5 | %10.1 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.4 | 6.3 / 8.3 | 6.9 / 16.5 |
| 10 karoda doğan görev | 1.30 | 1.41 | 1.56 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4631) · %0.8 · 13.3 | %47.3 · %37.7 / %26.3 / %36.0 (6365) · %0.5 · 10.7 | %60.5 · %50.5 / %23.1 / %26.4 (7818) · %0.8 · 9.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %26.9 · %19.4 / %6.9 / %73.7 (464) · %0.0 · 22.3 | %65.9 · %52.4 / %9.4 / %38.2 (576) · %0.0 · 17.6 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (897) · %0.0 · 11.3 | %25.3 · %20.0 / %27.4 / %52.6 (968) · %0.0 · 16.2 | %61.1 · %52.3 / %21.7 / %26.0 (1191) · %0.0 · 12.7 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %29.3 · %23.1 / %0.0 / %76.9 (601) · %18.7 · 14.8 | %91.4 · %84.0 / %0.0 / %16.0 (1097) · %11.3 · 6.0 |
| Darboğaz: Daire | %24.7 | %24.5 | %24.3 |
| Darboğaz: Üçgen | %24.0 | %24.9 | %24.4 |
| Darboğaz: Kare | %24.9 | %25.8 | %24.5 |
| Darboğaz: Artı | %26.4 | %24.9 | %27.0 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.3 | %39.1 | %36.9 |
| Skorun elektrikten gelen payı | %0.8 | %16.3 | %12.9 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.3 | %12.7 | %12.7 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.07; şans r² = 0.07; beceri ×1.83.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %1.8, Uyumcu ↔ ana bot aynı tohum r² 0.22):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 1.6 | 71/81/63/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 3.8 | 66/75/64/96 |
| Orta 26–50 | %100.0 | 149.8 | 30.5 | %13.3 | 8.5 | 3.8 | 56/57/60/88 |
| Geç 51–80 | %97.9 | 191.3 | 39.1 | %13.8 | 9.2 | 3.7 | 48/47/56/89 |
| Uzun 81+ | %14.2 | 230.7 | 46.9 | %13.3 | 9.3 | 2.7 | —/—/—/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.3 / Üçgen %24.4 / Kare %24.5 / Artı %27.0 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.83 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.07 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %60.5 (ham: tamam %50.5, düşen %23.1, sonda açık %26.4; 7818 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %65.9 (ham: tamam %52.4, düşen %9.4, sonda açık %38.2; 576 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %61.1 (ham: tamam %52.3, düşen %21.7, sonda açık %26.0; 1191 görev; ayrıca 276 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.4 (ham: tamam %84.0, düşen %0.0, sonda açık %16.0; 1097 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (33/4870) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.18 (98 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.40 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.25 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.7 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %48.2 (877), Hat %47.2 (53) | ikisi de ≥ %35.0 | GEÇTİ |

## odul-5

Değişiklik: gorevOdul=5. Bot başına 1000 oyun, tohum 1000–1999. Süre 10.4 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.5 (4.7) | 58.4 (19.9) | 74.0 (26.4) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 38 / 55 / 83 | 44 / 70 / 109 |
| Skor en düşük–en yüksek | 14–50 | 20–174 | 20–193 |
| Uzunluk ort. (%99 / en çok) | 45.7 (55 / 57) | 68.1 (111 / 124) | 87.5 (147 / 193) |
| Kusursuz oranı | %0.0 | %11.4 | %11.1 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 7.8 / 15.3 | 9.7 / 32.9 |
| 10 karoda doğan görev | 1.30 | 1.37 | 1.50 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4654) · %0.8 · 13.3 | %46.0 · %37.6 / %27.0 / %35.4 (7084) · %0.5 · 11.4 | %59.1 · %50.8 / %23.9 / %25.3 (9634) · %0.9 · 11.0 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (351) · %0.0 · 33.0 | %28.4 · %21.6 / %7.6 / %70.8 (510) · %0.0 · 24.8 | %66.9 · %54.5 / %9.7 / %35.8 (732) · %0.0 · 19.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.1 (903) · %0.0 · 11.3 | %24.9 · %20.7 / %27.6 / %51.7 (1046) · %0.0 · 17.8 | %63.1 · %55.9 / %22.9 / %21.3 (1439) · %0.0 · 13.8 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %13.6 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.5 · %26.5 / %0.0 / %73.5 (661) · %15.4 · 19.5 | %91.8 · %88.5 / %0.0 / %11.5 (1334) · %10.8 · 7.5 |
| Darboğaz: Daire | %24.4 | %24.2 | %26.2 |
| Darboğaz: Üçgen | %24.5 | %23.8 | %25.2 |
| Darboğaz: Kare | %24.8 | %27.8 | %22.8 |
| Darboğaz: Artı | %26.3 | %24.2 | %25.8 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.1 | %38.1 | %35.0 |
| Skorun elektrikten gelen payı | %0.7 | %17.2 | %14.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %13.2 | %13.3 |
| Erken çöküş | %0.0 | %0.1 | %0.2 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.02; şans r² = 0.02; beceri ×2.42.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %7.7, Uyumcu ↔ ana bot aynı tohum r² 0.19):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.4 | 71/84/63/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 5.4 | 67/80/65/97 |
| Orta 26–50 | %100.0 | 149.8 | 30.5 | %13.3 | 8.5 | 5.3 | 58/64/65/91 |
| Geç 51–80 | %98.7 | 195.1 | 40.1 | %14.1 | 9.2 | 5.2 | 52/55/60/87 |
| Uzun 81+ | %57.3 | 243.8 | 50.3 | %14.3 | 10.1 | 4.5 | 38/38/57/91 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %26.2 / Üçgen %25.2 / Kare %22.8 / Artı %25.8 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.42 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.1 (ham: tamam %50.8, düşen %23.9, sonda açık %25.3; 9634 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %66.9 (ham: tamam %54.5, düşen %9.7, sonda açık %35.8; 732 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %63.1 (ham: tamam %55.9, düşen %22.9, sonda açık %21.3; 1439 görev; ayrıca 347 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.8 (ham: tamam %88.5, düşen %0.0, sonda açık %11.5; 1334 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (42/6098) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.2 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.27 (147 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.35 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.36 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.3 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %52.1 (1878), Hat %54.6 (130) | ikisi de ≥ %35.0 | GEÇTİ |

## odul-6

Değişiklik: gorevOdul=6. Bot başına 1000 oyun, tohum 1000–1999. Süre 13.3 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.6 (4.7) | 64.1 (24.5) | 87.5 (35.7) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 39 / 59 / 95 | 47 / 80 / 136 |
| Skor en düşük–en yüksek | 14–50 | 20–192 | 20–250 |
| Uzunluk ort. (%99 / en çok) | 45.8 (57 / 59) | 73.5 (132 / 157) | 100.7 (189 / 250) |
| Kusursuz oranı | %0.0 | %12.1 | %11.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.8 | 8.9 / 19.7 | 11.8 / 43.8 |
| 10 karoda doğan görev | 1.30 | 1.34 | 1.47 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4664) · %0.8 · 13.3 | %45.8 · %38.1 / %27.4 / %34.5 (7517) · %0.5 · 12.3 | %57.7 · %50.5 / %24.7 / %24.8 (10858) · %0.8 · 12.0 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (352) · %0.0 · 33.0 | %29.0 · %22.8 / %8.6 / %68.6 (545) · %0.0 · 27.7 | %65.7 · %55.4 / %10.2 / %34.4 (822) · %0.0 · 21.5 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (904) · %0.0 · 11.3 | %24.8 · %20.9 / %28.3 / %50.8 (1092) · %0.0 · 18.9 | %64.1 · %58.3 / %23.3 / %18.5 (1581) · %0.0 · 14.6 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %13.0 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.7 · %27.4 / %0.0 / %72.6 (712) · %14.4 · 21.8 | %91.5 · %88.9 / %0.0 / %11.1 (1490) · %10.7 · 8.0 |
| Darboğaz: Daire | %24.8 | %24.8 | %25.5 |
| Darboğaz: Üçgen | %24.4 | %25.0 | %25.9 |
| Darboğaz: Kare | %24.6 | %26.1 | %23.4 |
| Darboğaz: Artı | %26.3 | %24.1 | %25.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %37.4 | %33.7 |
| Skorun elektrikten gelen payı | %0.7 | %17.7 | %15.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %13.4 | %13.6 |
| Erken çöküş | %0.0 | %0.3 | %0.6 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.01; şans r² = 0.01; beceri ×2.86.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %10.2, Uyumcu ↔ ana bot aynı tohum r² 0.16):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.8 | 71/85/64/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 6.3 | 67/81/66/97 |
| Orta 26–50 | %100.0 | 149.8 | 30.5 | %13.3 | 8.5 | 6.1 | 59/70/67/92 |
| Geç 51–80 | %98.7 | 195.8 | 40.3 | %14.2 | 9.2 | 5.9 | 53/56/63/89 |
| Uzun 81+ | %69.9 | 254.6 | 52.7 | %14.6 | 10.2 | 5.1 | 39/34/58/87 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.5 / Üçgen %25.9 / Kare %23.4 / Artı %25.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.86 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.01 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %57.7 (ham: tamam %50.5, düşen %24.7, sonda açık %24.8; 10858 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %65.7 (ham: tamam %55.4, düşen %10.2, sonda açık %34.4; 822 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %64.1 (ham: tamam %58.3, düşen %23.3, sonda açık %18.5; 1581 görev; ayrıca 403 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.5 (ham: tamam %88.9, düşen %0.0, sonda açık %11.1; 1490 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (46/6863) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.6 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×4.20 (189 karo) | ≤ ×3.00 | KALDI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.32 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.41 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.6 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %53.3 (2221), Hat %56.2 (162) | ikisi de ≥ %35.0 | GEÇTİ |

## hat-gorev-1

Değişiklik: hatGorevTaban=1. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.3 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.5 (4.6) | 54.5 (16.3) | 65.1 (19.5) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 52 / 75 | 43 / 62 / 93 |
| Skor en düşük–en yüksek | 14–49 | 20–142 | 20–148 |
| Uzunluk ort. (%99 / en çok) | 45.6 (53 / 55) | 64.5 (98 / 111) | 78.7 (123 / 156) |
| Kusursuz oranı | %0.0 | %11.1 | %10.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 7.1 / 12.4 | 8.4 / 25.3 |
| 10 karoda doğan görev | 1.30 | 1.40 | 1.55 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4657) · %0.8 · 13.3 | %46.7 · %37.7 / %26.7 / %35.5 (6816) · %0.5 · 11.2 | %60.0 · %50.7 / %23.5 / %25.7 (8908) · %1.0 · 10.4 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %6.9 · %4.6 / %0.6 / %94.9 (350) · %0.0 · 10.4 | %61.1 · %46.7 / %2.9 / %50.4 (490) · %0.0 · 15.7 | %90.4 · %78.4 / %5.3 / %16.3 (661) · %0.0 · 9.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.1 (902) · %0.0 · 11.3 | %24.6 · %20.2 / %27.8 / %52.1 (1016) · %0.0 · 16.8 | %62.6 · %55.3 / %23.4 / %21.3 (1336) · %0.0 · 13.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %13.0 · %9.1 / %0.0 / %90.9 (33) · %33.3 · 12.3 | %30.4 · %24.8 / %0.0 / %75.2 (678) · %17.3 · 18.8 | %90.7 · %85.6 / %0.0 / %14.4 (1289) · %11.4 · 6.9 |
| Darboğaz: Daire | %24.6 | %23.3 | %26.2 |
| Darboğaz: Üçgen | %24.1 | %24.8 | %23.5 |
| Darboğaz: Kare | %24.9 | %27.4 | %24.6 |
| Darboğaz: Artı | %26.4 | %24.6 | %25.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.7 | %36.5 |
| Skorun elektrikten gelen payı | %0.8 | %16.5 | %13.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %13.0 | %13.2 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.04; şans r² = 0.04; beceri ×2.14.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %4.5, Uyumcu ↔ ana bot aynı tohum r² 0.22):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.1 | 71/99/62/95 |
| Erken 11–25 | %100.0 | 105.6 | 20.9 | %11.0 | 8.1 | 4.7 | 67/92/64/95 |
| Orta 26–50 | %100.0 | 149.6 | 30.5 | %13.5 | 8.5 | 4.7 | 58/90/65/89 |
| Geç 51–80 | %98.5 | 193.6 | 39.9 | %14.3 | 9.2 | 4.6 | 49/87/59/88 |
| Uzun 81+ | %41.6 | 236.2 | 48.7 | %14.1 | 9.7 | 3.8 | 41/—/58/90 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %26.2 / Üçgen %23.5 / Kare %24.6 / Artı %25.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.14 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %60.0 (ham: tamam %50.7, düşen %23.5, sonda açık %25.7; 8908 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %90.4 (ham: tamam %78.4, düşen %5.3, sonda açık %16.3; 661 görev) | %30.0–%85.0 | UYARI |
| D4.3 Enerji görevi başarısı (Planlayici) | %62.6 (ham: tamam %55.3, düşen %23.4, sonda açık %21.3; 1336 görev; ayrıca 312 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %90.7 (ham: tamam %85.6, düşen %0.0, sonda açık %14.4; 1289 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (43/5775) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.73 (123 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.2 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %49.4 (1548), Hat %87.2 (125) | ikisi de ≥ %35.0 | GEÇTİ |

## hat-gorev-3

Değişiklik: hatGorevTaban=3. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.0 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 53.2 (15.7) | 62.9 (19.0) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 50 / 72 | 41 / 60 / 90 |
| Skor en düşük–en yüksek | 14–49 | 20–142 | 20–146 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 55) | 63.3 (97 / 104) | 76.1 (119 / 141) |
| Kusursuz oranı | %0.0 | %10.9 | %10.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.9 / 11.4 | 8.0 / 23.1 |
| 10 karoda doğan görev | 1.30 | 1.38 | 1.53 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4644) · %0.8 · 13.3 | %46.9 · %37.8 / %26.7 / %35.5 (6665) · %0.5 · 11.1 | %59.9 · %50.7 / %23.9 / %25.4 (8547) · %0.9 · 10.1 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %0.6 / %99.4 (350) · %0.0 · 0.0 | %12.9 · %9.3 / %8.1 / %82.6 (482) · %0.0 · 28.0 | %46.1 · %36.1 / %11.4 / %52.5 (632) · %0.0 · 26.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (901) · %0.0 · 11.3 | %25.1 · %20.3 / %27.5 / %52.1 (1003) · %0.0 · 16.9 | %62.1 · %54.5 / %22.4 / %23.1 (1282) · %0.0 · 13.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.1 · %25.0 / %0.0 / %75.0 (612) · %17.0 · 17.6 | %93.6 · %88.0 / %0.0 / %12.0 (1175) · %10.4 · 6.4 |
| Darboğaz: Daire | %24.5 | %23.0 | %24.9 |
| Darboğaz: Üçgen | %24.0 | %25.0 | %24.0 |
| Darboğaz: Kare | %24.8 | %27.9 | %25.0 |
| Darboğaz: Artı | %26.7 | %24.2 | %26.1 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.9 | %36.0 |
| Skorun elektrikten gelen payı | %0.8 | %16.4 | %13.7 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.04; şans r² = 0.04; beceri ×2.07.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.2, Uyumcu ↔ ana bot aynı tohum r² 0.22):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.0 | 71/67/63/100 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %11.0 | 8.1 | 4.5 | 66/55/63/97 |
| Orta 26–50 | %100.0 | 149.7 | 30.4 | %13.3 | 8.6 | 4.5 | 57/37/63/91 |
| Geç 51–80 | %98.1 | 193.5 | 39.6 | %13.9 | 9.2 | 4.4 | 49/29/57/90 |
| Uzun 81+ | %34.8 | 234.4 | 48.3 | %13.9 | 10.0 | 3.8 | 41/—/70/98 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.9 / Üçgen %24.0 / Kare %25.0 / Artı %26.1 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.07 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.9 (ham: tamam %50.7, düşen %23.9, sonda açık %25.4; 8547 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %46.1 (ham: tamam %36.1, düşen %11.4, sonda açık %52.5; 632 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %62.1 (ham: tamam %54.5, düşen %22.4, sonda açık %23.1; 1282 görev; ayrıca 303 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.6 (ham: tamam %88.0, düşen %0.0, sonda açık %12.0; 1175 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (38/5261) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.64 (119 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %49.0 (1383), Hat %28.8 (73) | ikisi de ≥ %35.0 | UYARI |

## hat-gorev-adim-25

Değişiklik: hatGorevAdim=25. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.0 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 53.5 (15.7) | 62.9 (18.9) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 51 / 73 | 41 / 60 / 89 |
| Skor en düşük–en yüksek | 14–49 | 20–142 | 20–144 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 55) | 63.6 (97 / 108) | 76.3 (119 / 138) |
| Kusursuz oranı | %0.0 | %11.0 | %10.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 7.0 / 11.6 | 8.0 / 23.3 |
| 10 karoda doğan görev | 1.30 | 1.39 | 1.53 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4645) · %0.8 · 13.3 | %46.8 · %37.8 / %26.7 / %35.5 (6698) · %0.5 · 11.1 | %59.7 · %50.6 / %23.7 / %25.7 (8563) · %0.8 · 10.2 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %24.8 · %17.9 / %7.0 / %75.1 (485) · %0.0 · 24.5 | %52.2 · %40.5 / %9.8 / %49.8 (635) · %0.0 · 21.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (901) · %0.0 · 11.3 | %24.9 · %20.2 / %27.7 / %52.1 (1008) · %0.0 · 16.9 | %62.9 · %55.2 / %22.1 / %22.7 (1294) · %0.0 · 13.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.2 · %25.2 / %0.0 / %74.8 (624) · %17.2 · 17.7 | %92.6 · %87.7 / %0.0 / %12.3 (1180) · %10.4 · 6.5 |
| Darboğaz: Daire | %24.5 | %23.2 | %24.8 |
| Darboğaz: Üçgen | %24.0 | %24.8 | %24.3 |
| Darboğaz: Kare | %24.8 | %28.0 | %24.9 |
| Darboğaz: Artı | %26.7 | %24.2 | %25.9 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.9 | %36.2 |
| Skorun elektrikten gelen payı | %0.8 | %16.4 | %13.5 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %12.9 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.04; şans r² = 0.04; beceri ×2.07.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.2, Uyumcu ↔ ana bot aynı tohum r² 0.22):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.0 | 71/82/63/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 4.6 | 66/78/64/96 |
| Orta 26–50 | %100.0 | 149.8 | 30.5 | %13.3 | 8.6 | 4.5 | 56/38/64/90 |
| Geç 51–80 | %98.2 | 193.7 | 39.7 | %13.9 | 9.2 | 4.3 | 48/8/59/89 |
| Uzun 81+ | %35.6 | 234.2 | 48.2 | %13.9 | 10.0 | 3.7 | 42/—/68/100 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.8 / Üçgen %24.3 / Kare %24.9 / Artı %25.9 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.07 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.7 (ham: tamam %50.6, düşen %23.7, sonda açık %25.7; 8563 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %52.2 (ham: tamam %40.5, düşen %9.8, sonda açık %49.8; 635 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %62.9 (ham: tamam %55.2, düşen %22.1, sonda açık %22.7; 1294 görev; ayrıca 301 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.6 (ham: tamam %87.7, düşen %0.0, sonda açık %12.3; 1180 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (36/5304) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.64 (119 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %48.5 (1382), Hat %8.3 (72) | ikisi de ≥ %35.0 | KALDI |

## enerji-gorev-0

Değişiklik: enerjiGorev=0. Bot başına 1000 oyun, tohum 1000–1999. Süre 6.7 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.5 (4.6) | 54.6 (15.9) | 63.5 (18.8) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 38 / 51 / 75 | 42 / 61 / 88 |
| Skor en düşük–en yüksek | 14–49 | 20–139 | 20–140 |
| Uzunluk ort. (%99 / en çok) | 45.6 (53 / 55) | 64.7 (100 / 108) | 77.1 (122 / 143) |
| Kusursuz oranı | %0.0 | %11.1 | %10.4 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 7.2 / 12.5 | 8.0 / 24.1 |
| 10 karoda doğan görev | 1.30 | 1.40 | 1.56 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.7 · %2.7 / %31.3 / %66.1 (5554) · %2.0 · 12.9 | %46.0 · %37.4 / %27.0 / %35.6 (7843) · %0.5 · 11.4 | %59.7 · %50.7 / %23.7 / %25.6 (10014) · %1.2 · 10.4 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (351) · %0.0 · 33.0 | %27.9 · %20.2 / %7.1 / %72.7 (505) · %0.0 · 23.3 | %67.3 · %53.2 / %9.9 / %36.9 (658) · %0.0 · 17.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %10.7 · %7.9 / %0.0 / %92.1 (38) · %33.3 · 12.3 | %30.0 · %25.0 / %0.0 / %75.0 (735) · %18.5 · 18.6 | %91.8 · %86.9 / %0.0 / %13.1 (1386) · %10.5 · 6.6 |
| Darboğaz: Daire | %24.2 | %23.5 | %24.7 |
| Darboğaz: Üçgen | %23.9 | %25.4 | %24.6 |
| Darboğaz: Kare | %25.2 | %27.1 | %25.8 |
| Darboğaz: Artı | %26.7 | %24.1 | %25.0 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.7 | %36.0 |
| Skorun elektrikten gelen payı | %0.8 | %16.6 | %13.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %13.1 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.05; şans r² = 0.05; beceri ×2.08.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %4.0, Uyumcu ↔ ana bot aynı tohum r² 0.21):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.2 | 72/79/—/99 |
| Erken 11–25 | %100.0 | 105.8 | 21.0 | %11.0 | 8.1 | 4.7 | 66/76/—/96 |
| Orta 26–50 | %100.0 | 149.7 | 30.5 | %13.4 | 8.6 | 4.6 | 57/59/—/90 |
| Geç 51–80 | %98.6 | 194.4 | 39.9 | %14.1 | 9.1 | 4.4 | 48/62/—/90 |
| Uzun 81+ | %37.9 | 238.2 | 48.9 | %14.2 | 9.6 | 3.7 | 34/—/—/81 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.7 / Üçgen %24.6 / Kare %25.8 / Artı %25.0 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.08 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.7 (ham: tamam %50.7, düşen %23.7, sonda açık %25.6; 10014 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %67.3 (ham: tamam %53.2, düşen %9.9, sonda açık %36.9; 658 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.8 (ham: tamam %86.9, düşen %0.0, sonda açık %13.1; 1386 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %1.1 (60/5423) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.71 (122 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.1 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %48.0 (1652), Hat %62.2 (90) | ikisi de ≥ %35.0 | GEÇTİ |

## enerji-gorev-40

Değişiklik: enerjiGorev=40. Bot başına 1000 oyun, tohum 1000–1999. Süre 9.4 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 52.7 (15.8) | 63.7 (19.4) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 36 / 50 / 72 | 42 / 61 / 92 |
| Skor en düşük–en yüksek | 14–49 | 20–152 | 20–157 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 53) | 62.6 (95 / 110) | 77.1 (126 / 135) |
| Kusursuz oranı | %0.0 | %10.9 | %10.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.8 / 10.8 | 8.4 / 23.7 |
| 10 karoda doğan görev | 1.30 | 1.37 | 1.51 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.6 · %2.6 / %31.9 / %65.5 (3783) · %0.0 · 14.3 | %47.5 · %38.2 / %26.8 / %35.0 (5635) · %0.5 · 10.9 | %60.5 · %50.9 / %23.4 / %25.7 (7420) · %0.7 · 10.1 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (351) · %0.0 · 33.0 | %27.0 · %20.1 / %7.5 / %72.3 (477) · %0.0 · 22.8 | %66.4 · %53.8 / %10.9 / %35.3 (643) · %0.0 · 18.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.2 · %0.9 / %30.0 / %69.1 (1750) · %0.0 · 13.1 | %24.3 · %19.8 / %27.3 / %52.9 (1916) · %0.0 · 16.2 | %61.5 · %52.6 / %22.2 / %25.2 (2555) · %0.0 · 13.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %23.1 · %15.0 / %0.0 / %85.0 (20) · %33.3 · 12.3 | %32.9 · %27.1 / %0.0 / %72.9 (546) · %16.9 · 17.8 | %90.8 · %85.9 / %0.0 / %14.1 (1040) · %11.3 · 6.6 |
| Darboğaz: Daire | %24.5 | %23.6 | %25.6 |
| Darboğaz: Üçgen | %23.9 | %25.7 | %24.5 |
| Darboğaz: Kare | %25.0 | %26.4 | %24.4 |
| Darboğaz: Artı | %26.6 | %24.4 | %25.6 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.8 | %36.4 |
| Skorun elektrikten gelen payı | %0.8 | %16.5 | %13.7 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.3 | %12.9 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.03; şans r² = 0.04; beceri ×2.10.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.8, Uyumcu ↔ ana bot aynı tohum r² 0.23):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.1 | 11.8 | %6.3 | 4.9 | 1.9 | 70/84/64/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 4.4 | 67/77/62/96 |
| Orta 26–50 | %100.0 | 149.8 | 30.5 | %13.3 | 8.6 | 4.6 | 58/59/60/87 |
| Geç 51–80 | %98.3 | 193.3 | 39.6 | %13.9 | 9.2 | 4.6 | 51/52/60/89 |
| Uzun 81+ | %37.7 | 235.2 | 48.4 | %14.1 | 9.6 | 3.9 | 39/—/63/97 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.6 / Üçgen %24.5 / Kare %24.4 / Artı %25.6 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.10 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %60.5 (ham: tamam %50.9, düşen %23.4, sonda açık %25.7; 7420 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %66.4 (ham: tamam %53.8, düşen %10.9, sonda açık %35.3; 643 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %61.5 (ham: tamam %52.6, düşen %22.2, sonda açık %25.2; 2555 görev; ayrıca 636 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %90.8 (ham: tamam %85.9, düşen %0.0, sonda açık %14.1; 1040 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (25/5468) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.80 (126 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %50.9 (1244), Hat %51.6 (91) | ikisi de ≥ %35.0 | GEÇTİ |

## bayrak-50

Değişiklik: bayrak=50. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.1 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 53.9 (16.0) | 64.5 (19.1) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 51 / 74 | 42 / 62 / 91 |
| Skor en düşük–en yüksek | 14–49 | 20–134 | 20–141 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 57) | 63.8 (96 / 111) | 78.0 (122 / 139) |
| Kusursuz oranı | %0.0 | %11.0 | %9.6 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 7.0 / 11.8 | 7.5 / 25.5 |
| 10 karoda doğan görev | 1.31 | 1.45 | 1.65 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4639) · %0.8 · 13.2 | %46.9 · %38.3 / %27.0 / %34.8 (6512) · %0.5 · 11.1 | %59.0 · %50.0 / %24.4 / %25.6 (8647) · %0.7 · 10.4 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (348) · %0.0 · 33.0 | %28.1 · %20.9 / %7.0 / %72.1 (469) · %0.0 · 23.3 | %67.4 · %54.8 / %10.3 / %34.9 (641) · %0.0 · 18.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (901) · %0.0 · 11.3 | %25.0 · %20.6 / %27.9 / %51.5 (981) · %0.0 · 17.0 | %61.7 · %54.0 / %24.4 / %21.6 (1311) · %0.0 · 13.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %15.4 · %10.5 / %0.0 / %89.5 (57) · %50.0 · 11.3 | %30.6 · %25.1 / %0.0 / %74.9 (1298) · %13.2 · 19.3 | %91.6 · %87.2 / %0.0 / %12.8 (2297) · %9.9 · 6.5 |
| Darboğaz: Daire | %24.5 | %23.2 | %25.3 |
| Darboğaz: Üçgen | %24.1 | %25.2 | %25.8 |
| Darboğaz: Kare | %24.8 | %27.7 | %24.9 |
| Darboğaz: Artı | %26.7 | %23.9 | %24.0 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.8 | %34.9 |
| Skorun elektrikten gelen payı | %0.8 | %16.6 | %13.5 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %12.9 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.04; şans r² = 0.05; beceri ×2.12.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %4.6, Uyumcu ↔ ana bot aynı tohum r² 0.22):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.1 | 11.8 | %6.3 | 4.9 | 2.1 | 70/85/65/98 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %11.0 | 8.0 | 4.8 | 66/77/62/96 |
| Orta 26–50 | %100.0 | 149.9 | 30.5 | %13.2 | 8.5 | 4.7 | 56/63/61/88 |
| Geç 51–80 | %98.2 | 194.2 | 39.8 | %13.9 | 9.2 | 4.4 | 47/50/61/90 |
| Uzun 81+ | %39.4 | 237.0 | 48.5 | %13.8 | 10.0 | 3.9 | 38/—/49/94 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.3 / Üçgen %25.8 / Kare %24.9 / Artı %24.0 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.12 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.0 (ham: tamam %50.0, düşen %24.4, sonda açık %25.6; 8647 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %67.4 (ham: tamam %54.8, düşen %10.3, sonda açık %34.9; 641 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %61.7 (ham: tamam %54.0, düşen %24.4, sonda açık %21.6; 1311 görev; ayrıca 305 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.6 (ham: tamam %87.2, düşen %0.0, sonda açık %12.8; 2297 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (29/5380) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.71 (122 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.36 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %47.5 (1464), Hat %50.0 (94) | ikisi de ≥ %35.0 | GEÇTİ |

## bayrak-75

Değişiklik: bayrak=75. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.3 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 53.8 (15.9) | 66.3 (20.2) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 51 / 74 | 43 / 63 / 93 |
| Skor en düşük–en yüksek | 14–49 | 20–133 | 20–160 |
| Uzunluk ort. (%99 / en çok) | 45.6 (53 / 57) | 63.9 (96 / 115) | 80.2 (130 / 157) |
| Kusursuz oranı | %0.0 | %11.0 | %9.2 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 7.0 / 11.9 | 7.3 / 27.9 |
| 10 karoda doğan görev | 1.31 | 1.50 | 1.78 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.6 (4630) · %0.8 · 13.2 | %47.1 · %38.6 / %27.1 / %34.3 (6305) · %0.5 · 11.2 | %58.7 · %50.0 / %25.9 / %24.2 (8731) · %0.8 · 10.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (348) · %0.0 · 33.0 | %28.5 · %21.7 / %7.2 / %71.1 (457) · %0.0 · 23.1 | %66.7 · %54.3 / %10.4 / %35.3 (652) · %0.0 · 19.2 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.4 / %70.1 (900) · %0.0 · 11.3 | %25.2 · %20.8 / %28.9 / %50.3 (941) · %0.0 · 17.2 | %58.8 · %51.7 / %27.3 / %21.0 (1320) · %0.0 · 13.0 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %17.6 · %13.0 / %0.0 / %87.0 (92) · %25.0 · 15.0 | %30.8 · %25.2 / %0.0 / %74.8 (1902) · %12.9 · 19.6 | %92.2 · %88.0 / %0.0 / %12.0 (3553) · %11.7 · 6.8 |
| Darboğaz: Daire | %24.5 | %23.5 | %25.4 |
| Darboğaz: Üçgen | %24.0 | %24.5 | %25.8 |
| Darboğaz: Kare | %24.7 | %28.0 | %25.1 |
| Darboğaz: Artı | %26.8 | %24.1 | %23.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.9 | %34.0 |
| Skorun elektrikten gelen payı | %0.8 | %16.6 | %13.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %13.0 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.03; şans r² = 0.03; beceri ×2.18.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.8, Uyumcu ↔ ana bot aynı tohum r² 0.19):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.1 | 11.8 | %6.3 | 4.9 | 2.1 | 70/87/62/98 |
| Erken 11–25 | %100.0 | 105.5 | 20.9 | %11.0 | 8.0 | 4.9 | 65/75/60/95 |
| Orta 26–50 | %100.0 | 149.9 | 30.5 | %13.2 | 8.5 | 4.9 | 57/62/58/90 |
| Geç 51–80 | %98.3 | 194.1 | 39.7 | %13.9 | 9.0 | 4.6 | 48/48/55/91 |
| Uzun 81+ | %44.5 | 236.0 | 48.7 | %14.1 | 10.1 | 4.1 | 36/45/59/93 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.4 / Üçgen %25.8 / Kare %25.1 / Artı %23.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.18 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.7 (ham: tamam %50.0, düşen %25.9, sonda açık %24.2; 8731 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %66.7 (ham: tamam %54.3, düşen %10.4, sonda açık %35.3; 652 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %58.8 (ham: tamam %51.7, düşen %27.3, sonda açık %21.0; 1320 görev; ayrıca 291 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.2 (ham: tamam %88.0, düşen %0.0, sonda açık %12.0; 3553 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (37/5401) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.89 (130 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.33 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.31 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %48.3 (1544), Hat %48.5 (97) | ikisi de ≥ %35.0 | GEÇTİ |

## enerji-150

Değişiklik: enerji=150. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.0 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.3 (4.5) | 49.6 (13.1) | 59.6 (16.2) |
| Skor %10 / ortanca / %90 | 24 / 30 / 36 | 35 / 48 / 67 | 41 / 57 / 81 |
| Skor en düşük–en yüksek | 13–46 | 20–107 | 24–127 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 55) | 63.6 (98 / 107) | 77.1 (122 / 148) |
| Kusursuz oranı | %0.0 | %11.0 | %10.6 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 7.0 / 11.6 | 8.2 / 23.9 |
| 10 karoda doğan görev | 1.30 | 1.39 | 1.54 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4645) · %0.8 · 13.3 | %46.6 · %37.7 / %26.9 / %35.4 (6702) · %0.7 · 11.2 | %60.0 · %50.7 / %23.5 / %25.8 (8675) · %0.8 · 10.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %28.8 · %20.9 / %8.6 / %70.5 (488) · %0.0 · 24.0 | %69.0 · %55.1 / %8.6 / %36.3 (651) · %0.0 · 19.1 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (901) · %0.0 · 11.3 | %24.2 · %19.8 / %29.5 / %50.7 (988) · %0.0 · 16.4 | %60.8 · %53.3 / %23.2 / %23.5 (1310) · %0.0 · 13.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %27.1 · %22.4 / %0.0 / %77.6 (643) · %16.0 · 19.2 | %91.6 · %86.6 / %0.0 / %13.4 (1213) · %12.2 · 6.5 |
| Darboğaz: Daire | %24.5 | %24.3 | %25.9 |
| Darboğaz: Üçgen | %23.9 | %24.9 | %23.5 |
| Darboğaz: Kare | %24.7 | %27.6 | %24.5 |
| Darboğaz: Artı | %26.9 | %23.2 | %26.1 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.1 | %30.3 | %28.2 |
| Skorun elektrikten gelen payı | %0.3 | %10.9 | %8.7 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.04; şans r² = 0.05; beceri ×1.97.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.6, Uyumcu ↔ ana bot aynı tohum r² 0.25):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.7 | 2.0 | 71/84/63/99 |
| Erken 11–25 | %100.0 | 105.9 | 21.0 | %11.0 | 7.7 | 4.6 | 67/79/62/96 |
| Orta 26–50 | %100.0 | 150.0 | 30.5 | %13.3 | 8.1 | 4.6 | 57/65/63/89 |
| Geç 51–80 | %98.7 | 194.0 | 39.7 | %13.9 | 8.5 | 4.5 | 48/50/54/88 |
| Uzun 81+ | %37.0 | 235.6 | 48.6 | %14.0 | 8.9 | 3.6 | 40/—/46/95 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.9 / Üçgen %23.5 / Kare %24.5 / Artı %26.1 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.97 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %60.0 (ham: tamam %50.7, düşen %23.5, sonda açık %25.8; 8675 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %69.0 (ham: tamam %55.1, düşen %8.6, sonda açık %36.3; 651 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %60.8 (ham: tamam %53.3, düşen %23.2, sonda açık %23.5; 1310 görev; ayrıca 318 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.6 (ham: tamam %86.6, düşen %0.0, sonda açık %13.4; 1213 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (35/5456) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.71 (122 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.27 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %48.0 (1441), Hat %50.0 (84) | ikisi de ≥ %35.0 | GEÇTİ |

## enerji-300

Değişiklik: enerji=300. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.1 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.6 (4.6) | 60.7 (23.2) | 70.1 (25.6) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 38 / 55 / 90 | 43 / 65 / 105 |
| Skor en düşük–en yüksek | 15–50 | 20–200 | 20–200 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 55) | 63.7 (98 / 108) | 76.9 (121 / 143) |
| Kusursuz oranı | %0.0 | %11.0 | %10.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 7.0 / 11.7 | 8.1 / 23.8 |
| 10 karoda doğan görev | 1.30 | 1.39 | 1.53 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4645) · %0.8 · 13.3 | %46.7 · %37.8 / %26.8 / %35.4 (6704) · %0.5 · 11.1 | %60.0 · %50.8 / %23.4 / %25.8 (8628) · %0.8 · 10.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %28.5 · %20.9 / %6.8 / %72.3 (484) · %0.0 · 23.5 | %67.6 · %54.3 / %9.7 / %36.0 (639) · %0.0 · 18.6 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (901) · %0.0 · 11.3 | %25.2 · %20.3 / %27.6 / %52.1 (1008) · %0.0 · 16.8 | %62.3 · %54.5 / %22.6 / %23.0 (1307) · %0.0 · 13.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.6 · %25.4 / %0.0 / %74.6 (634) · %16.1 · 18.3 | %91.7 · %86.4 / %0.0 / %13.6 (1211) · %10.7 · 6.6 |
| Darboğaz: Daire | %24.5 | %22.9 | %25.7 |
| Darboğaz: Üçgen | %24.1 | %24.8 | %24.5 |
| Darboğaz: Kare | %24.4 | %27.8 | %23.6 |
| Darboğaz: Artı | %27.0 | %24.6 | %26.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.8 | %49.8 | %47.5 |
| Skorun elektrikten gelen payı | %1.2 | %23.5 | %19.5 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %12.9 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.02; şans r² = 0.02; beceri ×2.29.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %4.6, Uyumcu ↔ ana bot aynı tohum r² 0.18):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 5.1 | 2.0 | 71/83/63/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.5 | 4.6 | 67/77/64/96 |
| Orta 26–50 | %100.0 | 149.8 | 30.5 | %13.3 | 9.3 | 4.6 | 57/62/63/90 |
| Geç 51–80 | %98.2 | 193.8 | 39.8 | %14.0 | 10.5 | 4.4 | 49/52/57/88 |
| Uzun 81+ | %36.8 | 235.5 | 48.4 | %14.0 | 12.1 | 3.7 | 42/—/61/97 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.7 / Üçgen %24.5 / Kare %23.6 / Artı %26.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.29 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %60.0 (ham: tamam %50.8, düşen %23.4, sonda açık %25.8; 8628 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %67.6 (ham: tamam %54.3, düşen %9.7, sonda açık %36.0; 639 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %62.3 (ham: tamam %54.5, düşen %22.6, sonda açık %23.0; 1307 görev; ayrıca 313 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.7 (ham: tamam %86.4, düşen %0.0, sonda açık %13.6; 1211 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (35/5439) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.69 (121 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.36 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %49.0 (1415), Hat %52.4 (84) | ikisi de ≥ %35.0 | GEÇTİ |

## enerji-aktif

Enerji görevi için yeniden aktif Şimşek gerekir (kural sürümü 4).

Değişiklik: enerjiKosul=0. Bot başına 1000 oyun, tohum 1000–1999. Süre 6.1 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 53.1 (15.8) | 59.7 (17.6) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 50 / 72 | 40 / 57 / 83 |
| Skor en düşük–en yüksek | 14–49 | 20–142 | 20–143 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 55) | 63.1 (95 / 108) | 72.8 (116 / 143) |
| Kusursuz oranı | %0.0 | %10.9 | %10.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.9 / 11.2 | 7.6 / 20.2 |
| 10 karoda doğan görev | 1.30 | 1.38 | 1.51 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4631) · %0.8 · 13.3 | %46.9 · %37.9 / %26.7 / %35.4 (6573) · %0.5 · 11.1 | %59.8 · %50.5 / %23.8 / %25.7 (7972) · %0.9 · 10.0 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %28.0 · %20.5 / %7.1 / %72.4 (482) · %0.0 · 23.5 | %67.3 · %53.6 / %9.2 / %37.2 (599) · %0.0 · 18.2 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (911) · %0.0 · 10.5 | %17.1 · %13.5 / %28.2 / %58.3 (1050) · %0.0 · 20.1 | %19.1 · %15.7 / %31.2 / %53.2 (1322) · %0.0 · 18.5 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.5 · %25.2 / %0.0 / %74.8 (623) · %15.9 · 18.7 | %92.2 · %87.0 / %0.0 / %13.0 (1115) · %10.7 · 6.3 |
| Darboğaz: Daire | %24.6 | %23.3 | %26.0 |
| Darboğaz: Üçgen | %23.9 | %24.7 | %24.1 |
| Darboğaz: Kare | %24.8 | %27.5 | %23.8 |
| Darboğaz: Artı | %26.7 | %24.5 | %26.1 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.9 | %36.8 |
| Skorun elektrikten gelen payı | %0.8 | %16.5 | %13.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %12.8 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.05; şans r² = 0.06; beceri ×1.96.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.8, Uyumcu ↔ ana bot aynı tohum r² 0.22):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 1.9 | 71/83/22/99 |
| Erken 11–25 | %100.0 | 105.8 | 20.9 | %10.9 | 8.1 | 4.3 | 66/77/22/95 |
| Orta 26–50 | %100.0 | 149.8 | 30.4 | %13.2 | 8.6 | 4.2 | 56/61/16/90 |
| Geç 51–80 | %97.6 | 192.3 | 39.4 | %13.9 | 9.1 | 4.1 | 47/49/17/89 |
| Uzun 81+ | %27.3 | 234.0 | 48.0 | %13.8 | 9.9 | 3.3 | 45/—/—/95 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %26.0 / Üçgen %24.1 / Kare %23.8 / Artı %26.1 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.96 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.06 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.8 (ham: tamam %50.5, düşen %23.8, sonda açık %25.7; 7972 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %67.3 (ham: tamam %53.6, düşen %9.2, sonda açık %37.2; 599 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %19.1 (ham: tamam %15.7, düşen %31.2, sonda açık %53.2; 1322 görev; ayrıca 208 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.2 (ham: tamam %87.0, düşen %0.0, sonda açık %13.0; 1115 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.8 (36/4556) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.58 (116 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.36 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.8 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %47.2 (1145), Hat %48.6 (70) | ikisi de ≥ %35.0 | GEÇTİ |

## enerji-odul-3

Yumuşak Enerji kolaylaştığı için ödülü 3.

Değişiklik: enerjiOdul=3. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 53.4 (15.7) | 62.3 (18.4) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 50 / 72 | 41 / 59 / 88 |
| Skor en düşük–en yüksek | 14–49 | 20–139 | 20–131 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 55) | 63.4 (96 / 108) | 75.7 (116 / 143) |
| Kusursuz oranı | %0.0 | %11.0 | %10.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.9 / 11.5 | 7.9 / 22.8 |
| 10 karoda doğan görev | 1.30 | 1.39 | 1.54 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4645) · %0.8 · 13.3 | %47.0 · %37.9 / %26.7 / %35.4 (6681) · %0.5 · 11.1 | %60.0 · %50.7 / %23.5 / %25.8 (8508) · %0.8 · 10.2 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %28.2 · %20.7 / %7.0 / %72.3 (484) · %0.0 · 23.4 | %67.9 · %54.3 / %9.5 / %36.2 (633) · %0.0 · 18.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (901) · %0.0 · 11.3 | %24.9 · %20.2 / %27.7 / %52.1 (1008) · %0.0 · 16.9 | %61.5 · %53.8 / %22.3 / %23.9 (1293) · %0.0 · 13.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.3 · %25.3 / %0.0 / %74.7 (629) · %16.4 · 18.4 | %91.8 · %85.9 / %0.0 / %14.1 (1195) · %10.8 · 6.5 |
| Darboğaz: Daire | %24.5 | %23.1 | %25.7 |
| Darboğaz: Üçgen | %24.0 | %24.6 | %24.6 |
| Darboğaz: Kare | %24.8 | %28.2 | %23.2 |
| Darboğaz: Artı | %26.7 | %24.3 | %26.6 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.8 | %36.3 |
| Skorun elektrikten gelen payı | %0.8 | %16.6 | %13.5 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.04; şans r² = 0.04; beceri ×2.05.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.1, Uyumcu ↔ ana bot aynı tohum r² 0.23):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.0 | 71/83/63/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 4.5 | 66/78/64/96 |
| Orta 26–50 | %100.0 | 149.8 | 30.5 | %13.3 | 8.5 | 4.5 | 57/61/63/89 |
| Geç 51–80 | %98.1 | 193.6 | 39.7 | %13.9 | 9.2 | 4.3 | 48/53/55/88 |
| Uzun 81+ | %33.6 | 234.2 | 48.1 | %13.9 | 10.1 | 3.6 | 40/—/60/100 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.7 / Üçgen %24.6 / Kare %23.2 / Artı %26.6 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.05 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %60.0 (ham: tamam %50.7, düşen %23.5, sonda açık %25.8; 8508 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %67.9 (ham: tamam %54.3, düşen %9.5, sonda açık %36.2; 633 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %61.5 (ham: tamam %53.8, düşen %22.3, sonda açık %23.9; 1293 görev; ayrıca 302 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.8 (ham: tamam %85.9, düşen %0.0, sonda açık %14.1; 1195 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (36/5353) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.58 (116 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %48.3 (1354), Hat %53.2 (79) | ikisi de ≥ %35.0 | GEÇTİ |

## bayrak-odul-4

Bayrak ödülü yeniden genel ödül (4).

Değişiklik: bayrakOdul=4. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 54.1 (16.4) | 67.1 (21.6) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 51 / 75 | 42 / 63 / 97 |
| Skor en düşük–en yüksek | 14–49 | 20–146 | 20–148 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 57) | 64.1 (98 / 116) | 80.6 (132 / 147) |
| Kusursuz oranı | %0.0 | %11.0 | %10.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 7.1 / 12.1 | 8.6 / 27.0 |
| 10 karoda doğan görev | 1.30 | 1.38 | 1.53 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4645) · %0.8 · 13.3 | %46.7 · %37.8 / %26.7 / %35.5 (6739) · %0.5 · 11.1 | %59.5 · %50.6 / %23.7 / %25.7 (8986) · %0.9 · 10.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %27.8 · %20.4 / %6.9 / %72.7 (491) · %0.0 · 23.4 | %67.5 · %54.0 / %10.0 / %36.0 (681) · %0.0 · 19.5 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (901) · %0.0 · 11.3 | %24.8 · %20.1 / %27.5 / %52.5 (1016) · %0.0 · 16.9 | %62.2 · %54.1 / %22.9 / %23.0 (1367) · %0.0 · 13.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.6 · %25.7 / %0.0 / %74.3 (631) · %16.7 · 18.6 | %91.4 · %86.2 / %0.0 / %13.8 (1262) · %10.6 · 6.6 |
| Darboğaz: Daire | %24.5 | %22.9 | %25.1 |
| Darboğaz: Üçgen | %24.0 | %25.3 | %25.4 |
| Darboğaz: Kare | %24.8 | %27.7 | %24.0 |
| Darboğaz: Artı | %26.7 | %24.2 | %25.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.7 | %35.9 |
| Skorun elektrikten gelen payı | %0.8 | %16.6 | %13.8 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %13.1 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.03; şans r² = 0.03; beceri ×2.20.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %4.2, Uyumcu ↔ ana bot aynı tohum r² 0.19):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.1 | 71/84/63/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 4.9 | 66/79/64/96 |
| Orta 26–50 | %100.0 | 149.8 | 30.5 | %13.3 | 8.5 | 4.9 | 58/63/64/90 |
| Geç 51–80 | %98.2 | 194.2 | 39.9 | %14.0 | 9.2 | 4.8 | 49/54/57/87 |
| Uzun 81+ | %45.4 | 238.1 | 49.1 | %14.1 | 9.9 | 4.0 | 40/—/52/95 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.1 / Üçgen %25.4 / Kare %24.0 / Artı %25.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.20 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.5 (ham: tamam %50.6, düşen %23.7, sonda açık %25.7; 8986 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %67.5 (ham: tamam %54.0, düşen %10.0, sonda açık %36.0; 681 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %62.2 (ham: tamam %54.1, düşen %22.9, sonda açık %23.0; 1367 görev; ayrıca 321 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.4 (ham: tamam %86.2, düşen %0.0, sonda açık %13.8; 1262 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (40/5659) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.93 (132 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.32 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.1 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %49.1 (1598), Hat %53.8 (104) | ikisi de ≥ %35.0 | GEÇTİ |

## bayrak-odul-1

Değişiklik: bayrakOdul=1. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.7 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 53.4 (15.7) | 61.7 (17.9) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 51 / 73 | 41 / 59 / 86 |
| Skor en düşük–en yüksek | 14–49 | 20–142 | 20–131 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 54) | 63.4 (96 / 105) | 75.1 (114 / 143) |
| Kusursuz oranı | %0.0 | %11.0 | %10.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 7.0 / 11.5 | 7.9 / 22.2 |
| 10 karoda doğan görev | 1.30 | 1.39 | 1.54 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4645) · %0.8 · 13.3 | %46.8 · %37.8 / %26.6 / %35.6 (6688) · %0.5 · 11.1 | %59.9 · %50.6 / %23.3 / %26.2 (8462) · %0.9 · 10.1 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %28.2 · %20.6 / %7.0 / %72.4 (485) · %0.0 · 23.4 | %66.7 · %54.0 / %9.4 / %36.6 (626) · %0.0 · 18.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (901) · %0.0 · 11.3 | %25.1 · %20.2 / %27.5 / %52.3 (1008) · %0.0 · 16.9 | %61.8 · %53.8 / %22.6 / %23.7 (1285) · %0.0 · 13.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.2 · %25.2 / %0.0 / %74.8 (627) · %17.1 · 17.9 | %90.4 · %84.7 / %0.0 / %15.3 (1185) · %11.0 · 6.4 |
| Darboğaz: Daire | %24.5 | %23.1 | %25.0 |
| Darboğaz: Üçgen | %24.0 | %25.0 | %24.5 |
| Darboğaz: Kare | %24.8 | %28.0 | %23.7 |
| Darboğaz: Artı | %26.7 | %24.0 | %26.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.8 | %36.6 |
| Skorun elektrikten gelen payı | %0.8 | %16.5 | %13.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %12.9 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.04; şans r² = 0.04; beceri ×2.03.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.3, Uyumcu ↔ ana bot aynı tohum r² 0.22):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.0 | 71/82/63/98 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 4.5 | 66/77/64/95 |
| Orta 26–50 | %100.0 | 149.8 | 30.5 | %13.3 | 8.6 | 4.4 | 56/61/63/87 |
| Geç 51–80 | %98.2 | 193.4 | 39.7 | %14.0 | 9.2 | 4.3 | 48/49/55/87 |
| Uzun 81+ | %31.9 | 232.7 | 47.8 | %13.9 | 9.9 | 3.5 | 41/—/—/96 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.0 / Üçgen %24.5 / Kare %23.7 / Artı %26.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.03 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.9 (ham: tamam %50.6, düşen %23.3, sonda açık %26.2; 8462 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %66.7 (ham: tamam %54.0, düşen %9.4, sonda açık %36.6; 626 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %61.8 (ham: tamam %53.8, düşen %22.6, sonda açık %23.7; 1285 görev; ayrıca 305 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %90.4 (ham: tamam %84.7, düşen %0.0, sonda açık %15.3; 1185 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (39/5310) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.53 (114 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %48.4 (1324), Hat %49.4 (79) | ikisi de ≥ %35.0 | GEÇTİ |

## bayrak-odul-2-olasilik-50

Bayrak daha sık ama ucuz.

Değişiklik: bayrak=50. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.1 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 53.9 (16.0) | 64.5 (19.1) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 51 / 74 | 42 / 62 / 91 |
| Skor en düşük–en yüksek | 14–49 | 20–134 | 20–141 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 57) | 63.8 (96 / 111) | 78.0 (122 / 139) |
| Kusursuz oranı | %0.0 | %11.0 | %9.6 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 7.0 / 11.8 | 7.5 / 25.5 |
| 10 karoda doğan görev | 1.31 | 1.45 | 1.65 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4639) · %0.8 · 13.2 | %46.9 · %38.3 / %27.0 / %34.8 (6512) · %0.5 · 11.1 | %59.0 · %50.0 / %24.4 / %25.6 (8647) · %0.7 · 10.4 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (348) · %0.0 · 33.0 | %28.1 · %20.9 / %7.0 / %72.1 (469) · %0.0 · 23.3 | %67.4 · %54.8 / %10.3 / %34.9 (641) · %0.0 · 18.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (901) · %0.0 · 11.3 | %25.0 · %20.6 / %27.9 / %51.5 (981) · %0.0 · 17.0 | %61.7 · %54.0 / %24.4 / %21.6 (1311) · %0.0 · 13.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %15.4 · %10.5 / %0.0 / %89.5 (57) · %50.0 · 11.3 | %30.6 · %25.1 / %0.0 / %74.9 (1298) · %13.2 · 19.3 | %91.6 · %87.2 / %0.0 / %12.8 (2297) · %9.9 · 6.5 |
| Darboğaz: Daire | %24.5 | %23.2 | %25.3 |
| Darboğaz: Üçgen | %24.1 | %25.2 | %25.8 |
| Darboğaz: Kare | %24.8 | %27.7 | %24.9 |
| Darboğaz: Artı | %26.7 | %23.9 | %24.0 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.8 | %34.9 |
| Skorun elektrikten gelen payı | %0.8 | %16.6 | %13.5 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %12.9 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.04; şans r² = 0.05; beceri ×2.12.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %4.6, Uyumcu ↔ ana bot aynı tohum r² 0.22):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.1 | 11.8 | %6.3 | 4.9 | 2.1 | 70/85/65/98 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %11.0 | 8.0 | 4.8 | 66/77/62/96 |
| Orta 26–50 | %100.0 | 149.9 | 30.5 | %13.2 | 8.5 | 4.7 | 56/63/61/88 |
| Geç 51–80 | %98.2 | 194.2 | 39.8 | %13.9 | 9.2 | 4.4 | 47/50/61/90 |
| Uzun 81+ | %39.4 | 237.0 | 48.5 | %13.8 | 10.0 | 3.9 | 38/—/49/94 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.3 / Üçgen %25.8 / Kare %24.9 / Artı %24.0 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.12 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.0 (ham: tamam %50.0, düşen %24.4, sonda açık %25.6; 8647 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %67.4 (ham: tamam %54.8, düşen %10.3, sonda açık %34.9; 641 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %61.7 (ham: tamam %54.0, düşen %24.4, sonda açık %21.6; 1311 görev; ayrıca 305 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.6 (ham: tamam %87.2, düşen %0.0, sonda açık %12.8; 2297 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (29/5380) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.71 (122 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.36 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %47.5 (1464), Hat %50.0 (94) | ikisi de ≥ %35.0 | GEÇTİ |

## odul-azalma-30

Görev ödülü her 30 konan karoda 1 azalır (en az 2).

Değişiklik: odulAzalmaAdim=30. Bot başına 1000 oyun, tohum 1000–1999. Süre 6.9 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.5) | 51.3 (13.7) | 57.0 (14.4) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 36 / 49 / 70 | 40 / 55 / 76 |
| Skor en düşük–en yüksek | 14–49 | 20–131 | 20–112 |
| Uzunluk ort. (%99 / en çok) | 45.5 (52 / 53) | 61.2 (86 / 94) | 70.3 (98 / 104) |
| Kusursuz oranı | %0.0 | %10.7 | %10.2 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.5 / 9.7 | 7.2 / 18.1 |
| 10 karoda doğan görev | 1.30 | 1.40 | 1.56 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4642) · %0.8 · 13.3 | %47.4 · %38.2 / %26.5 / %35.3 (6472) · %0.5 · 11.0 | %60.3 · %50.7 / %23.2 / %26.1 (8011) · %0.8 · 9.7 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %27.9 · %20.1 / %7.0 / %72.9 (472) · %0.0 · 22.4 | %65.5 · %53.4 / %9.1 / %37.5 (584) · %0.0 · 17.8 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.6 / %70.0 (900) · %0.0 · 11.3 | %25.3 · %20.2 / %27.2 / %52.7 (987) · %0.0 · 16.6 | %61.7 · %53.8 / %21.9 / %24.2 (1213) · %0.0 · 12.9 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.2 · %23.8 / %0.0 / %76.2 (618) · %18.4 · 15.9 | %91.1 · %83.1 / %0.0 / %16.9 (1126) · %11.3 · 6.0 |
| Darboğaz: Daire | %24.5 | %24.2 | %24.7 |
| Darboğaz: Üçgen | %23.9 | %23.8 | %24.7 |
| Darboğaz: Kare | %24.9 | %27.2 | %24.9 |
| Darboğaz: Artı | %26.7 | %24.7 | %25.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %39.0 | %36.9 |
| Skorun elektrikten gelen payı | %0.8 | %16.5 | %12.9 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.8 | %12.7 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.07; şans r² = 0.07; beceri ×1.88.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %1.7, Uyumcu ↔ ana bot aynı tohum r² 0.26):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.0 | 71/82/63/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 4.6 | 66/76/64/96 |
| Orta 26–50 | %100.0 | 149.8 | 30.5 | %13.3 | 8.5 | 3.9 | 56/56/61/88 |
| Geç 51–80 | %98.0 | 192.1 | 39.4 | %13.9 | 9.2 | 3.3 | 48/48/57/87 |
| Uzun 81+ | %18.4 | 229.4 | 46.6 | %13.5 | 9.6 | 2.2 | 19/—/—/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.7 / Üçgen %24.7 / Kare %24.9 / Artı %25.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.88 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.07 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %60.3 (ham: tamam %50.7, düşen %23.2, sonda açık %26.1; 8011 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %65.5 (ham: tamam %53.4, düşen %9.1, sonda açık %37.5; 584 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %61.7 (ham: tamam %53.8, düşen %21.9, sonda açık %24.2; 1213 görev; ayrıca 287 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.1 (ham: tamam %83.1, düşen %0.0, sonda açık %16.9; 1126 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (34/5023) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.18 (98 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.39 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.25 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.7 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %47.9 (1039), Hat %48.3 (60) | ikisi de ≥ %35.0 | GEÇTİ |

## egri-hat-sabit

Hat görevi tabanı oyun boyunca 2 kalır.

Değişiklik: hatGorevAdim=100000. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.0 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 53.6 (15.9) | 63.6 (19.2) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 51 / 73 | 42 / 61 / 89 |
| Skor en düşük–en yüksek | 14–49 | 20–142 | 20–138 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 55) | 63.7 (97 / 108) | 76.9 (121 / 141) |
| Kusursuz oranı | %0.0 | %11.0 | %10.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 7.0 / 11.7 | 8.1 / 23.9 |
| 10 karoda doğan görev | 1.30 | 1.39 | 1.53 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4645) · %0.8 · 13.3 | %46.8 · %37.8 / %26.7 / %35.5 (6709) · %0.5 · 11.1 | %59.9 · %50.7 / %23.5 / %25.8 (8632) · %0.8 · 10.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %28.1 · %20.6 / %7.0 / %72.4 (486) · %0.0 · 23.4 | %67.8 · %54.8 / %9.7 / %35.6 (641) · %0.0 · 18.6 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (901) · %0.0 · 11.3 | %24.9 · %20.2 / %27.7 / %52.1 (1009) · %0.0 · 16.9 | %62.4 · %54.6 / %22.5 / %22.9 (1306) · %0.0 · 13.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.4 · %25.4 / %0.0 / %74.6 (630) · %16.9 · 18.3 | %91.6 · %86.1 / %0.0 / %13.9 (1216) · %10.8 · 6.5 |
| Darboğaz: Daire | %24.5 | %23.1 | %25.5 |
| Darboğaz: Üçgen | %24.0 | %24.8 | %24.1 |
| Darboğaz: Kare | %24.8 | %28.0 | %24.5 |
| Darboğaz: Artı | %26.7 | %24.2 | %25.9 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.8 | %36.3 |
| Skorun elektrikten gelen payı | %0.8 | %16.5 | %13.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %13.0 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.04; şans r² = 0.04; beceri ×2.09.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.8, Uyumcu ↔ ana bot aynı tohum r² 0.21):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.0 | 71/83/63/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 4.6 | 66/78/64/96 |
| Orta 26–50 | %100.0 | 149.8 | 30.5 | %13.3 | 8.5 | 4.6 | 57/61/63/89 |
| Geç 51–80 | %98.2 | 193.8 | 39.8 | %14.0 | 9.2 | 4.4 | 49/52/58/88 |
| Uzun 81+ | %37.2 | 235.0 | 48.4 | %14.0 | 10.0 | 3.7 | 40/—/64/97 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.5 / Üçgen %24.1 / Kare %24.5 / Artı %25.9 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.09 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.9 (ham: tamam %50.7, düşen %23.5, sonda açık %25.8; 8632 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %67.8 (ham: tamam %54.8, düşen %9.7, sonda açık %35.6; 641 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %62.4 (ham: tamam %54.6, düşen %22.5, sonda açık %22.9; 1306 görev; ayrıca 310 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.6 (ham: tamam %86.1, düşen %0.0, sonda açık %13.9; 1216 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (37/5439) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.69 (121 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %48.6 (1418), Hat %52.4 (84) | ikisi de ≥ %35.0 | GEÇTİ |

## egri-hat-taban-1

Hat görevi tabanı 1 (açılışta fazla kolay olduğu görülmüştü).

Değişiklik: hatGorevTaban=1. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.1 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.5 (4.6) | 54.5 (16.3) | 65.1 (19.5) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 52 / 75 | 43 / 62 / 93 |
| Skor en düşük–en yüksek | 14–49 | 20–142 | 20–148 |
| Uzunluk ort. (%99 / en çok) | 45.6 (53 / 55) | 64.5 (98 / 111) | 78.7 (123 / 156) |
| Kusursuz oranı | %0.0 | %11.1 | %10.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 7.1 / 12.4 | 8.4 / 25.3 |
| 10 karoda doğan görev | 1.30 | 1.40 | 1.55 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4657) · %0.8 · 13.3 | %46.7 · %37.7 / %26.7 / %35.5 (6816) · %0.5 · 11.2 | %60.0 · %50.7 / %23.5 / %25.7 (8908) · %1.0 · 10.4 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %6.9 · %4.6 / %0.6 / %94.9 (350) · %0.0 · 10.4 | %61.1 · %46.7 / %2.9 / %50.4 (490) · %0.0 · 15.7 | %90.4 · %78.4 / %5.3 / %16.3 (661) · %0.0 · 9.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.1 (902) · %0.0 · 11.3 | %24.6 · %20.2 / %27.8 / %52.1 (1016) · %0.0 · 16.8 | %62.6 · %55.3 / %23.4 / %21.3 (1336) · %0.0 · 13.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %13.0 · %9.1 / %0.0 / %90.9 (33) · %33.3 · 12.3 | %30.4 · %24.8 / %0.0 / %75.2 (678) · %17.3 · 18.8 | %90.7 · %85.6 / %0.0 / %14.4 (1289) · %11.4 · 6.9 |
| Darboğaz: Daire | %24.6 | %23.3 | %26.2 |
| Darboğaz: Üçgen | %24.1 | %24.8 | %23.5 |
| Darboğaz: Kare | %24.9 | %27.4 | %24.6 |
| Darboğaz: Artı | %26.4 | %24.6 | %25.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.7 | %36.5 |
| Skorun elektrikten gelen payı | %0.8 | %16.5 | %13.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %13.0 | %13.2 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.04; şans r² = 0.04; beceri ×2.14.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %4.5, Uyumcu ↔ ana bot aynı tohum r² 0.22):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.1 | 71/99/62/95 |
| Erken 11–25 | %100.0 | 105.6 | 20.9 | %11.0 | 8.1 | 4.7 | 67/92/64/95 |
| Orta 26–50 | %100.0 | 149.6 | 30.5 | %13.5 | 8.5 | 4.7 | 58/90/65/89 |
| Geç 51–80 | %98.5 | 193.6 | 39.9 | %14.3 | 9.2 | 4.6 | 49/87/59/88 |
| Uzun 81+ | %41.6 | 236.2 | 48.7 | %14.1 | 9.7 | 3.8 | 41/—/58/90 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %26.2 / Üçgen %23.5 / Kare %24.6 / Artı %25.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.14 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %60.0 (ham: tamam %50.7, düşen %23.5, sonda açık %25.7; 8908 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %90.4 (ham: tamam %78.4, düşen %5.3, sonda açık %16.3; 661 görev) | %30.0–%85.0 | UYARI |
| D4.3 Enerji görevi başarısı (Planlayici) | %62.6 (ham: tamam %55.3, düşen %23.4, sonda açık %21.3; 1336 görev; ayrıca 312 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %90.7 (ham: tamam %85.6, düşen %0.0, sonda açık %14.4; 1289 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (43/5775) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.73 (123 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.2 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %49.4 (1548), Hat %87.2 (125) | ikisi de ≥ %35.0 | GEÇTİ |

## egri-buyutme-adim-25

Büyütme tabanı her 25 karoda +1 (kural sürümü 5).

Değişiklik: buyutmeAdim=25. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 53.2 (15.6) | 62.7 (18.7) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 50 / 73 | 41 / 60 / 88 |
| Skor en düşük–en yüksek | 14–49 | 20–142 | 20–156 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 55) | 63.1 (96 / 108) | 76.2 (122 / 142) |
| Kusursuz oranı | %0.0 | %10.9 | %10.6 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.9 / 11.2 | 8.0 / 23.2 |
| 10 karoda doğan görev | 1.30 | 1.38 | 1.52 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4645) · %0.8 · 13.3 | %45.4 · %36.5 / %26.9 / %36.6 (6649) · %0.4 · 11.5 | %59.1 · %49.7 / %23.6 / %26.6 (8546) · %0.6 · 10.8 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %28.6 · %20.8 / %7.1 / %72.1 (480) · %0.0 · 23.4 | %66.8 · %54.3 / %9.5 / %36.2 (633) · %0.0 · 18.8 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (901) · %0.0 · 11.3 | %25.1 · %20.3 / %27.6 / %52.1 (1002) · %0.0 · 16.6 | %62.6 · %55.1 / %22.4 / %22.5 (1271) · %0.0 · 13.5 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.4 · %25.3 / %0.0 / %74.7 (604) · %16.3 · 18.5 | %90.4 · %85.8 / %0.0 / %14.2 (1173) · %11.1 · 6.4 |
| Darboğaz: Daire | %24.5 | %23.2 | %23.6 |
| Darboğaz: Üçgen | %24.0 | %24.8 | %25.2 |
| Darboğaz: Kare | %24.8 | %27.6 | %24.8 |
| Darboğaz: Artı | %26.7 | %24.3 | %26.4 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.8 | %36.4 |
| Skorun elektrikten gelen payı | %0.8 | %16.5 | %13.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.04; şans r² = 0.04; beceri ×2.06.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.1, Uyumcu ↔ ana bot aynı tohum r² 0.21):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.0 | 71/83/64/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 4.6 | 67/77/64/96 |
| Orta 26–50 | %100.0 | 149.8 | 30.5 | %13.3 | 8.6 | 4.4 | 55/60/64/88 |
| Geç 51–80 | %98.2 | 193.6 | 39.7 | %14.0 | 9.2 | 4.4 | 46/52/57/86 |
| Uzun 81+ | %35.5 | 235.5 | 48.4 | %13.9 | 9.8 | 3.8 | 39/—/62/89 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.6 / Üçgen %25.2 / Kare %24.8 / Artı %26.4 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.06 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.1 (ham: tamam %49.7, düşen %23.6, sonda açık %26.6; 8546 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %66.8 (ham: tamam %54.3, düşen %9.5, sonda açık %36.2; 633 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %62.6 (ham: tamam %55.1, düşen %22.4, sonda açık %22.5; 1271 görev; ayrıca 311 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %90.4 (ham: tamam %85.8, düşen %0.0, sonda açık %14.2; 1173 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (27/5294) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.71 (122 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %46.4 (1330), Hat %51.8 (83) | ikisi de ≥ %35.0 | GEÇTİ |

## egri-buyutme-adim-60

Değişiklik: buyutmeAdim=60. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 54.0 (16.1) | 64.5 (20.0) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 51 / 74 | 43 / 62 / 91 |
| Skor en düşük–en yüksek | 14–49 | 20–148 | 20–145 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 55) | 64.0 (98 / 108) | 77.7 (124 / 143) |
| Kusursuz oranı | %0.0 | %11.0 | %10.6 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 7.0 / 11.9 | 8.2 / 24.5 |
| 10 karoda doğan görev | 1.30 | 1.39 | 1.54 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4645) · %0.8 · 13.3 | %47.4 · %38.4 / %26.6 / %35.0 (6739) · %0.7 · 11.0 | %60.8 · %51.7 / %23.5 / %24.9 (8719) · %1.0 · 10.1 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %28.2 · %20.7 / %7.0 / %72.3 (488) · %0.0 · 23.7 | %67.0 · %54.2 / %9.8 / %35.9 (640) · %0.0 · 19.0 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (901) · %0.0 · 11.3 | %24.9 · %20.3 / %27.6 / %52.1 (1010) · %0.0 · 17.1 | %63.4 · %55.3 / %21.8 / %23.0 (1328) · %0.0 · 13.5 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.0 · %25.0 / %0.0 / %75.0 (645) · %16.8 · 18.4 | %91.6 · %86.3 / %0.0 / %13.7 (1249) · %10.9 · 6.6 |
| Darboğaz: Daire | %24.5 | %23.3 | %25.5 |
| Darboğaz: Üçgen | %24.0 | %25.1 | %24.0 |
| Darboğaz: Kare | %24.8 | %27.7 | %24.6 |
| Darboğaz: Artı | %26.7 | %24.0 | %25.9 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.7 | %36.0 |
| Skorun elektrikten gelen payı | %0.8 | %16.5 | %13.8 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %13.0 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.03; şans r² = 0.03; beceri ×2.12.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %4.5, Uyumcu ↔ ana bot aynı tohum r² 0.22):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.0 | 71/83/63/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 4.6 | 66/78/64/97 |
| Orta 26–50 | %100.0 | 149.8 | 30.5 | %13.3 | 8.5 | 4.6 | 58/60/64/90 |
| Geç 51–80 | %98.2 | 193.8 | 39.8 | %14.0 | 9.2 | 4.6 | 52/53/60/87 |
| Uzun 81+ | %39.6 | 234.4 | 48.3 | %14.1 | 10.3 | 3.8 | 40/—/74/95 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.5 / Üçgen %24.0 / Kare %24.6 / Artı %25.9 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.12 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %60.8 (ham: tamam %51.7, düşen %23.5, sonda açık %24.9; 8719 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %67.0 (ham: tamam %54.2, düşen %9.8, sonda açık %35.9; 640 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %63.4 (ham: tamam %55.3, düşen %21.8, sonda açık %23.0; 1328 görev; ayrıca 312 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.6 (ham: tamam %86.3, düşen %0.0, sonda açık %13.7; 1249 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.8 (45/5586) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.76 (124 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.31 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %51.9 (1483), Hat %52.8 (89) | ikisi de ≥ %35.0 | GEÇTİ |

## egri-buyutme-sabit

Büyütme tabanı oyun boyunca 4 kalır.

Değişiklik: buyutmeAdim=100000. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 54.1 (16.2) | 64.7 (20.1) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 51 / 74 | 43 / 62 / 92 |
| Skor en düşük–en yüksek | 14–49 | 20–148 | 20–154 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 55) | 64.0 (98 / 108) | 78.1 (124 / 151) |
| Kusursuz oranı | %0.0 | %11.0 | %10.6 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 7.1 / 12.0 | 8.3 / 24.8 |
| 10 karoda doğan görev | 1.30 | 1.39 | 1.54 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4645) · %0.8 · 13.3 | %47.5 · %38.6 / %26.6 / %34.8 (6748) · %0.7 · 10.9 | %61.1 · %52.3 / %23.5 / %24.2 (8761) · %1.2 · 9.9 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %28.2 · %20.7 / %7.0 / %72.3 (488) · %0.0 · 23.7 | %67.6 · %54.5 / %9.7 / %35.8 (642) · %0.0 · 19.0 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (901) · %0.0 · 11.3 | %24.9 · %20.3 / %27.6 / %52.1 (1010) · %0.0 · 17.1 | %62.9 · %54.8 / %22.2 / %23.1 (1336) · %0.0 · 13.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %29.9 · %24.9 / %0.0 / %75.1 (646) · %16.8 · 18.4 | %91.8 · %86.6 / %0.0 / %13.4 (1261) · %10.9 · 6.6 |
| Darboğaz: Daire | %24.5 | %23.2 | %25.6 |
| Darboğaz: Üçgen | %24.0 | %25.0 | %24.0 |
| Darboğaz: Kare | %24.8 | %27.9 | %24.7 |
| Darboğaz: Artı | %26.7 | %24.0 | %25.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.7 | %36.1 |
| Skorun elektrikten gelen payı | %0.8 | %16.5 | %13.8 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %13.0 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.03; şans r² = 0.03; beceri ×2.13.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %4.5, Uyumcu ↔ ana bot aynı tohum r² 0.22):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.0 | 71/83/63/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 4.6 | 66/78/64/97 |
| Orta 26–50 | %100.0 | 149.8 | 30.5 | %13.3 | 8.5 | 4.6 | 58/61/64/90 |
| Geç 51–80 | %98.2 | 193.8 | 39.8 | %14.0 | 9.2 | 4.6 | 53/54/59/88 |
| Uzun 81+ | %40.4 | 235.0 | 48.4 | %14.2 | 10.1 | 3.9 | 50/—/62/95 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.6 / Üçgen %24.0 / Kare %24.7 / Artı %25.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.13 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %61.1 (ham: tamam %52.3, düşen %23.5, sonda açık %24.2; 8761 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %67.6 (ham: tamam %54.5, düşen %9.7, sonda açık %35.8; 642 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %62.9 (ham: tamam %54.8, düşen %22.2, sonda açık %23.1; 1336 görev; ayrıca 312 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.8 (ham: tamam %86.6, düşen %0.0, sonda açık %13.4; 1261 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %1.0 (57/5664) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.76 (124 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.31 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %52.8 (1530), Hat %53.8 (91) | ikisi de ≥ %35.0 | GEÇTİ |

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
