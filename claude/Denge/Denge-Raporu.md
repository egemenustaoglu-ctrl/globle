# Denge laboratuvarı raporu

Tarih: 2026-11-17. Senaryo dosyası: `claude/Denge/Senaryolar.ini`. 49 senaryo, 147000 bot oyunu, 447 sn. Kural sürümü 3.

Ana bot: Planlayıcı (görev ve kusursuzu önceden gören iyi oyuncu); Rastgele alt sınır, Uyumcu orta. Bütün botlar ve senaryolar aynı tohumlarla oynar (eşli karşılaştırma). Denetimlerin eşikleri `BalanceTargets` içinde; tanımlar raporun sonunda.

## Özet

| Senaryo | Değişiklik | Skor (ana) | Δ taban | Rastgele | Beceri × | Şans r² | Uzunluk | Görev başarısı B/H/E/Bay | Darboğaz en az–en çok | Geçti/Uyarı/Kaldı |
|---|---|---|---|---|---|---|---|---|---|---|
| taban | — | 64.4 | — | 22.1 | 2.91 | 0.03 | 84.9 | 57/61/25/92 | %22.2–%27.4 | 10/3/1 |
| deste-30 | deste=30 | 45.0 | -19.4 | 15.4 | 2.92 | 0.03 | 62.9 | 59/62/22/93 | %21.9–%27.7 | 9/3/2 |
| deste-50 | deste=50 | 83.7 | +19.3 | 29.0 | 2.88 | 0.04 | 105.6 | 56/60/24/93 | %22.0–%28.0 | 10/4/0 |
| deste-60 | deste=60 | 102.7 | +38.3 | 35.9 | 2.86 | 0.04 | 125.2 | 55/60/24/94 | %22.2–%26.8 | 10/4/0 |
| deste-dengesi-50 | desteDengesi=50 | 69.4 | +5.1 | 26.7 | 2.60 | 0.02 | 82.7 | 57/60/21/93 | %23.2–%26.5 | 10/3/1 |
| deste-dengesi-100 | desteDengesi=100 | 69.9 | +5.5 | 28.1 | 2.49 | 0.03 | 81.7 | 56/59/20/94 | %24.0–%26.9 | 10/3/1 |
| tek-tip-agir | tipSayisiAgirlik=10,65,17,6,2 | 58.8 | -5.6 | 20.3 | 2.90 | 0.02 | 88.9 | 61/54/17/92 | %23.9–%26.3 | 9/4/1 |
| cok-tip-agir | tipSayisiAgirlik=5,35,35,18,7 | 75.7 | +11.3 | 26.9 | 2.82 | 0.02 | 78.9 | 50/69/27/95 | %22.3–%26.8 | 10/4/0 |
| notr-az | tipSayisiAgirlik=4,52,30,11,3 | 74.2 | +9.8 | 24.4 | 3.04 | 0.03 | 87.8 | 57/62/25/92 | %23.6–%26.1 | 9/4/1 |
| simsek-az | tipAgirlik=0,22,22,22,22,6,6 | 60.4 | -4.0 | 23.5 | 2.57 | 0.02 | 82.0 | 57/58/15/94 | %23.7–%26.7 | 9/5/0 |
| simsek-cok | tipAgirlik=0,19,19,19,19,18,6 | 68.6 | +4.2 | 20.1 | 3.40 | 0.04 | 87.2 | 56/59/33/94 | %23.2–%27.1 | 10/2/2 |
| hat-yok | tipAgirlik=0,21,21,21,21,10,0 | 90.0 | +25.6 | 24.4 | 3.69 | 0.03 | 101.3 | 61/—/26/100 | %23.4–%27.9 | 8/2/3 |
| hat-az | tipAgirlik=0,21,21,21,21,10,3 | 69.8 | +5.4 | 23.2 | 3.01 | 0.04 | 86.5 | 58/43/22/94 | %23.1–%27.2 | 9/4/1 |
| hat-cok | tipAgirlik=0,20,20,20,20,10,12 | 58.4 | -6.0 | 20.2 | 2.89 | 0.05 | 84.5 | 55/77/18/91 | %22.0–%28.5 | 8/5/1 |
| hat-kenar-1-2 | hatKenarEnCok=2 | 66.3 | +1.9 | 22.2 | 2.98 | 0.03 | 86.2 | 58/42/21/98 | %20.0–%29.4 | 9/3/2 |
| hat-kenar-2-4 | hatKenarEnAz=2, hatKenarEnCok=4 | 58.2 | -6.2 | 21.8 | 2.66 | 0.04 | 78.8 | 56/79/21/83 | %23.0–%26.3 | 9/5/0 |
| bolunme-0 | bolunme=0 | 67.4 | +3.1 | 22.2 | 3.03 | 0.04 | 87.1 | 58/60/23/94 | %23.4–%26.8 | 9/4/1 |
| bolunme-30 | bolunme=30 | 59.6 | -4.8 | 22.2 | 2.68 | 0.04 | 79.6 | 53/60/20/94 | %23.6–%26.7 | 10/3/1 |
| gorev-10 | gorevOlasilik=10 | 43.5 | -20.9 | 21.9 | 1.99 | 0.08 | 61.2 | 59/61/23/92 | %21.6–%27.1 | 11/3/0 |
| gorev-15 | gorevOlasilik=15 | 52.7 | -11.7 | 22.0 | 2.40 | 0.05 | 71.7 | 58/62/23/93 | %21.3–%27.6 | 9/5/0 |
| gorev-25 | gorevOlasilik=25 | 77.9 | +13.5 | 22.2 | 3.51 | 0.02 | 98.4 | 56/60/24/92 | %21.2–%27.8 | 9/4/1 |
| gorev-30 | gorevOlasilik=30 | 91.7 | +27.3 | 22.3 | 4.12 | 0.03 | 113.8 | 55/58/25/93 | %23.4–%26.1 | 9/4/1 |
| gorev-azalma-70 | gorevAzalma=70 | 55.4 | -9.0 | 22.1 | 2.51 | 0.05 | 74.9 | 59/65/23/93 | %20.4–%27.7 | 9/5/0 |
| gorev-azalma-95 | gorevAzalma=95 | 77.7 | +13.3 | 22.2 | 3.51 | 0.02 | 98.9 | 55/56/24/93 | %22.0–%27.5 | 9/3/2 |
| buyutme-taban-3 | buyutmeTaban=3 | 68.6 | +4.2 | 22.3 | 3.08 | 0.04 | 89.3 | 59/60/25/93 | %21.8–%26.3 | 9/4/1 |
| buyutme-taban-5 | buyutmeTaban=5 | 61.4 | -3.0 | 22.0 | 2.79 | 0.02 | 81.0 | 55/61/24/93 | %22.9–%27.9 | 9/4/1 |
| buyutme-adim-15 | buyutmeAdim=15 | 61.6 | -2.8 | 22.1 | 2.79 | 0.04 | 81.3 | 55/62/25/93 | %22.4–%27.3 | 10/4/0 |
| buyutme-adim-40 | buyutmeAdim=40 | 66.8 | +2.4 | 22.1 | 3.02 | 0.03 | 87.1 | 59/61/25/93 | %21.6–%27.5 | 9/4/1 |
| odul-3 | gorevOdul=3 | 43.4 | -20.9 | 21.9 | 1.98 | 0.11 | 61.9 | 59/66/23/93 | %21.2–%27.3 | 12/2/0 |
| odul-4 | gorevOdul=4 | 52.6 | -11.8 | 22.0 | 2.39 | 0.05 | 72.1 | 58/63/24/93 | %22.0–%27.2 | 10/4/0 |
| odul-6 | gorevOdul=6 | 80.3 | +15.9 | 22.2 | 3.62 | 0.02 | 101.4 | 56/59/24/93 | %23.9–%27.4 | 9/3/2 |
| hat-gorev-1 | hatGorevTaban=1 | 66.4 | +2.0 | 22.2 | 2.99 | 0.04 | 86.8 | 57/79/25/92 | %22.5–%27.2 | 9/4/1 |
| hat-gorev-3 | hatGorevTaban=3 | 63.4 | -1.0 | 22.1 | 2.87 | 0.03 | 83.3 | 57/41/25/94 | %22.2–%26.9 | 9/4/1 |
| hat-gorev-adim-25 | hatGorevAdim=25 | 64.0 | -0.4 | 22.1 | 2.89 | 0.03 | 84.3 | 57/53/25/93 | %21.9–%27.3 | 10/3/1 |
| enerji-gorev-0 | enerjiGorev=0 | 72.5 | +8.1 | 22.2 | 3.26 | 0.02 | 93.7 | 57/57/—/93 | %22.4–%26.6 | 9/3/1 |
| enerji-gorev-40 | enerjiGorev=40 | 58.1 | -6.3 | 22.0 | 2.64 | 0.05 | 77.3 | 57/66/23/93 | %20.9–%26.7 | 9/5/0 |
| bayrak-25 | bayrak=25 | 58.4 | -6.0 | 22.1 | 2.64 | 0.04 | 77.9 | 59/64/25/93 | %22.4–%27.0 | 10/4/0 |
| bayrak-75 | bayrak=75 | 71.5 | +7.1 | 22.1 | 3.23 | 0.03 | 92.6 | 56/60/23/93 | %22.7–%26.8 | 9/3/2 |
| enerji-150 | enerji=150 | 59.0 | -5.4 | 22.0 | 2.68 | 0.03 | 84.9 | 58/61/25/92 | %22.8–%27.2 | 9/4/1 |
| enerji-300 | enerji=300 | 73.1 | +8.7 | 22.3 | 3.28 | 0.03 | 84.8 | 57/61/25/92 | %22.8–%27.5 | 9/3/2 |
| paket-a | desteDengesi=50, gorevOdul=4 | 57.4 | -7.0 | 26.6 | 2.16 | 0.03 | 70.4 | 58/60/20/93 | %23.6–%26.6 | 10/4/0 |
| paket-b | deste=45, desteDengesi=50, gorevOdul=4 | 66.3 | +1.9 | 30.4 | 2.18 | 0.05 | 79.7 | 58/61/21/93 | %23.5–%26.2 | 11/3/0 |
| paket-c | desteDengesi=50, gorevOdul=4, tipAgirlik=0,20,20,20,20,14,6 | 60.0 | -4.4 | 25.6 | 2.35 | 0.04 | 71.1 | 58/64/23/94 | %24.3–%26.2 | 10/4/0 |
| paket-d | desteDengesi=50, enerjiGorev=10, gorevOdul=4, tipAgirlik=0,20,20,20,20,14,6 | 61.9 | -2.5 | 25.6 | 2.42 | 0.04 | 73.2 | 57/64/25/93 | %24.4–%25.9 | 10/4/0 |
| paket-e | deste=45, desteDengesi=50, enerjiGorev=10, gorevOdul=4, tipAgirlik=0,20,20,20,20,14,6 | 71.5 | +7.1 | 29.2 | 2.45 | 0.05 | 82.8 | 57/62/26/94 | %23.3–%26.9 | 10/4/0 |
| paket-f | desteDengesi=50, gorevAzalma=75 | 62.8 | -1.6 | 26.7 | 2.35 | 0.02 | 75.7 | 58/61/20/93 | %24.0–%26.2 | 10/4/0 |
| paket-g | bayrak=25, deste=45, desteDengesi=50, gorevOdul=4 | 61.5 | -2.8 | 30.4 | 2.02 | 0.05 | 74.9 | 59/61/19/92 | %23.8–%27.4 | 12/2/0 |
| paket-h | bayrak=25, deste=45, desteDengesi=50 | 71.9 | +7.5 | 30.5 | 2.35 | 0.03 | 85.3 | 58/61/19/93 | %23.4–%26.1 | 10/4/0 |
| paket-i | bayrak=25, deste=45, desteDengesi=50, enerjiGorev=10, tipAgirlik=0,20,20,20,20,14,6 | 77.6 | +13.2 | 29.3 | 2.65 | 0.04 | 88.3 | 56/62/27/93 | %23.8–%26.8 | 10/4/0 |

## taban

Bugünkü ayarlar (kural sürümü 3): deste 40, görev %20 (×0,85), büyütme tabanı 4 (+1/25), ödül 5, hat görevi tabanı 2 (+1/40), enerji %200.

Değişiklik: —. Bot başına 1000 oyun, tohum 1000–1999. Süre 11.4 sn.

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

## deste-30

Kısa oyun.

Değişiklik: deste=30. Bot başına 1000 oyun, tohum 1000–1999. Süre 6.5 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 15.4 (4.6) | 30.6 (14.2) | 45.0 (25.3) |
| Skor %10 / ortanca / %90 | 10 / 15 / 21 | 16 / 28 / 49 | 20 / 39 / 79 |
| Skor en düşük–en yüksek | 2–34 | 3–117 | 9–164 |
| Uzunluk ort. (%99 / en çok) | 30.5 (35 / 45) | 45.2 (83 / 112) | 62.9 (141 / 178) |
| Kusursuz oranı | %0.0 | %9.8 | %9.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 4.4 / 10.7 | 6.2 / 26.7 |
| 10 karoda doğan görev | 1.41 | 1.53 | 1.65 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %5.5 · %3.0 / %26.6 / %70.4 (3344) · %1.0 · 8.5 | %49.6 · %36.4 / %23.7 / %39.9 (4897) · %0.6 · 8.9 | %59.0 · %48.0 / %23.9 / %28.1 (6958) · %0.6 · 9.7 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %0.4 / %99.6 (250) · %0.0 · 0.0 | %27.9 · %17.5 / %8.3 / %74.2 (360) · %0.0 · 18.4 | %61.9 · %46.1 / %6.9 / %47.0 (519) · %0.0 · 19.0 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %25.1 / %74.9 (654) · %0.0 · 0.0 | %21.1 · %14.3 / %22.2 / %63.5 (803) · %0.0 · 15.0 | %22.2 · %17.6 / %30.3 / %52.1 (1154) · %0.0 · 15.0 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %9.5 · %4.9 / %0.0 / %95.1 (41) · %0.0 · 9.5 | %27.9 · %21.3 / %0.0 / %78.7 (863) · %12.5 · 16.0 | %92.9 · %88.1 / %0.0 / %11.9 (1770) · %10.8 · 5.9 |
| Darboğaz: Daire | %21.9 | %22.7 | %21.9 |
| Darboğaz: Üçgen | %24.7 | %25.8 | %25.9 |
| Darboğaz: Kare | %23.4 | %24.5 | %24.5 |
| Darboğaz: Artı | %30.0 | %27.0 | %27.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %53.0 | %54.3 | %49.6 |
| Skorun elektrikten gelen payı | %0.7 | %15.0 | %13.9 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %10.5 | %11.7 | %12.1 |
| Erken çöküş | %1.3 | %3.2 | %4.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %77.1; deste r² = 0.02; şans r² = 0.03; beceri ×2.92.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %21.9 / Üçgen %25.9 / Kare %24.5 / Artı %27.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.92 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.0 (ham: tamam %48.0, düşen %23.9, sonda açık %28.1; 6958 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %61.9 (ham: tamam %46.1, düşen %6.9, sonda açık %47.0; 519 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %22.2 (ham: tamam %17.6, düşen %30.3, sonda açık %52.1; 1154 görev; ayrıca 173 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.9 (ham: tamam %88.1, düşen %0.0, sonda açık %11.9; 1770 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (20/3781) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %4.0 | ≤ %2.0 | UYARI |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×4.70 (141 karo) | ≤ ×3.00 | KALDI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.56 | ≤ 0.35 | KALDI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.1 | ≤ %15.0 | GEÇTİ |

## deste-50

Değişiklik: deste=50. Bot başına 1000 oyun, tohum 1000–1999. Süre 13.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 29.0 (6.2) | 61.2 (22.2) | 83.7 (33.5) |
| Skor %10 / ortanca / %90 | 21 / 29 / 36 | 37 / 57 / 92 | 46 / 78 / 130 |
| Skor en düşük–en yüksek | 8–46 | 19–168 | 20–228 |
| Uzunluk ort. (%99 / en çok) | 50.9 (60 / 70) | 78.1 (128 / 140) | 105.6 (190 / 217) |
| Kusursuz oranı | %0.0 | %12.9 | %11.6 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.9 | 10.1 / 18.0 | 12.3 / 43.3 |
| 10 karoda doğan görev | 1.27 | 1.37 | 1.52 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.2 · %3.2 / %31.9 / %64.9 (4981) · %1.9 · 13.9 | %45.2 · %38.4 / %28.0 / %33.6 (7560) · %0.6 · 12.4 | %56.1 · %49.7 / %27.6 / %22.7 (10763) · %0.7 · 12.9 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.8 / %99.0 (386) · %0.0 · 33.0 | %26.4 · %21.2 / %10.5 / %68.4 (553) · %0.0 · 28.4 | %60.4 · %51.9 / %10.7 / %37.4 (796) · %0.0 · 25.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.1 · %0.1 / %30.4 / %69.5 (1002) · %0.0 · 15.0 | %19.8 · %16.6 / %28.4 / %54.9 (1143) · %0.0 · 21.7 | %24.2 · %21.3 / %35.4 / %43.4 (1677) · %0.0 · 21.0 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %17.2 · %14.3 / %0.0 / %85.7 (70) · %30.0 · 14.5 | %30.5 · %27.0 / %0.0 / %73.0 (1443) · %9.5 · 25.1 | %93.0 · %90.4 / %0.0 / %9.6 (2815) · %10.3 · 7.6 |
| Darboğaz: Daire | %23.8 | %24.0 | %22.0 |
| Darboğaz: Üçgen | %24.4 | %24.7 | %25.3 |
| Darboğaz: Kare | %24.9 | %26.5 | %24.8 |
| Darboğaz: Artı | %26.9 | %24.9 | %28.0 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %43.9 | %47.9 | %42.8 |
| Skorun elektrikten gelen payı | %0.7 | %19.1 | %17.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.6 | %13.3 | %13.4 |
| Erken çöküş | %0.5 | %0.6 | %1.4 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %59.3; deste r² = 0.03; şans r² = 0.04; beceri ×2.88.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %22.0 / Üçgen %25.3 / Kare %24.8 / Artı %28.0 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.88 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %56.1 (ham: tamam %49.7, düşen %27.6, sonda açık %22.7; 10763 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %60.4 (ham: tamam %51.9, düşen %10.7, sonda açık %37.4; 796 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %24.2 (ham: tamam %21.3, düşen %35.4, sonda açık %43.4; 1677 görev; ayrıca 304 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.0 (ham: tamam %90.4, düşen %0.0, sonda açık %9.6; 2815 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (37/6123) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %1.4 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.80 (190 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.25 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.40 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.4 | ≤ %15.0 | GEÇTİ |

## deste-60

Değişiklik: deste=60. Bot başına 1000 oyun, tohum 1000–1999. Süre 18.3 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 35.9 (7.0) | 77.5 (25.7) | 102.7 (37.0) |
| Skor %10 / ortanca / %90 | 27 / 36 / 44 | 49 / 74 / 112 | 62 / 97 / 152 |
| Skor en düşük–en yüksek | 13–57 | 21–182 | 27–260 |
| Uzunluk ort. (%99 / en çok) | 61.0 (70 / 80) | 94.1 (147 / 178) | 125.2 (215 / 256) |
| Kusursuz oranı | %0.0 | %14.1 | %12.3 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 1.0 | 13.2 / 20.9 | 15.4 / 49.9 |
| 10 karoda doğan görev | 1.21 | 1.30 | 1.47 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %3.1 / %34.1 / %62.9 (5697) · %1.7 · 15.4 | %43.7 · %38.3 / %30.0 / %31.7 (8679) · %0.7 · 13.9 | %54.6 · %49.3 / %28.7 / %22.0 (12372) · %0.7 · 14.1 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %0.7 / %98.9 (445) · %0.0 · 40.5 | %25.4 · %21.7 / %11.8 / %66.6 (646) · %0.0 · 34.7 | %59.6 · %52.1 / %12.7 / %35.2 (935) · %0.0 · 28.5 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.1 · %0.1 / %32.6 / %67.3 (1145) · %0.0 · 15.0 | %20.8 · %18.3 / %31.6 / %50.0 (1267) · %0.0 · 25.2 | %24.4 · %22.2 / %37.4 / %40.4 (1897) · %0.0 · 23.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %22.4 · %19.0 / %0.0 / %81.0 (79) · %26.7 · 19.5 | %32.2 · %29.3 / %0.0 / %70.7 (1668) · %9.0 · 28.1 | %93.7 · %91.3 / %0.0 / %8.7 (3244) · %10.1 · 8.3 |
| Darboğaz: Daire | %23.5 | %23.1 | %22.2 |
| Darboğaz: Üçgen | %25.7 | %25.6 | %24.5 |
| Darboğaz: Kare | %23.5 | %26.2 | %26.5 |
| Darboğaz: Artı | %27.4 | %25.2 | %26.8 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %41.2 | %45.3 | %40.3 |
| Skorun elektrikten gelen payı | %0.7 | %21.1 | %18.9 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.4 | %13.9 | %13.7 |
| Erken çöküş | %0.1 | %0.3 | %0.7 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %54.5; deste r² = 0.03; şans r² = 0.04; beceri ×2.86.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %22.2 / Üçgen %24.5 / Kare %26.5 / Artı %26.8 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.86 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %54.6 (ham: tamam %49.3, düşen %28.7, sonda açık %22.0; 12372 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %59.6 (ham: tamam %52.1, düşen %12.7, sonda açık %35.2; 935 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %24.4 (ham: tamam %22.2, düşen %37.4, sonda açık %40.4; 1897 görev; ayrıca 372 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.7 (ham: tamam %91.3, düşen %0.0, sonda açık %8.7; 3244 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (43/7011) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.7 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.58 (215 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.21 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.36 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.7 | ≤ %15.0 | GEÇTİ |

## deste-dengesi-50

Karo tipleri seçilirken destede az kalan ihtiyaç tipi öne alınır (orta).

Değişiklik: desteDengesi=50. Bot başına 1000 oyun, tohum 1000–1999. Süre 9.3 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 26.7 (4.3) | 50.6 (19.1) | 69.4 (30.2) |
| Skor %10 / ortanca / %90 | 21 / 27 / 32 | 32 / 47 / 75 | 37 / 63 / 110 |
| Skor en düşük–en yüksek | 13–49 | 13–185 | 15–198 |
| Uzunluk ort. (%99 / en çok) | 40.6 (50 / 60) | 60.2 (110 / 173) | 82.7 (171 / 214) |
| Kusursuz oranı | %0.0 | %10.8 | %10.3 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 6.5 / 13.7 | 8.5 / 34.2 |
| 10 karoda doğan görev | 1.34 | 1.44 | 1.58 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.0 · %2.7 / %30.8 / %66.4 (4238) · %0.9 · 11.8 | %45.6 · %36.4 / %27.1 / %36.5 (6110) · %0.4 · 11.2 | %57.3 · %48.8 / %25.2 / %26.0 (8709) · %0.6 · 11.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.3 / %0.6 / %99.1 (320) · %0.0 · 33.0 | %26.3 · %19.0 / %6.8 / %74.1 (441) · %0.0 · 25.3 | %60.4 · %48.3 / %11.0 / %40.7 (673) · %0.0 · 22.2 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.7 · %0.5 / %28.3 / %71.2 (845) · %0.0 · 10.5 | %17.3 · %13.6 / %27.2 / %59.2 (978) · %0.0 · 19.9 | %20.9 · %17.7 / %34.5 / %47.9 (1416) · %0.0 · 21.0 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %17.1 · %11.5 / %0.0 / %88.5 (52) · %50.0 · 11.3 | %30.6 · %25.8 / %0.0 / %74.2 (1155) · %12.8 · 19.6 | %93.2 · %89.4 / %0.0 / %10.6 (2249) · %10.4 · 6.8 |
| Darboğaz: Daire | %24.2 | %23.8 | %23.2 |
| Darboğaz: Üçgen | %24.1 | %24.7 | %24.7 |
| Darboğaz: Kare | %24.7 | %26.7 | %25.6 |
| Darboğaz: Artı | %26.9 | %24.8 | %26.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %29.0 | %39.0 | %34.7 |
| Skorun elektrikten gelen payı | %0.7 | %16.3 | %14.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.9 | %12.8 | %13.0 |
| Erken çöküş | %0.0 | %0.1 | %0.4 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %34.7; deste r² = 0.02; şans r² = 0.02; beceri ×2.60.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.2 / Üçgen %24.7 / Kare %25.6 / Artı %26.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.60 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %57.3 (ham: tamam %48.8, düşen %25.2, sonda açık %26.0; 8709 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %60.4 (ham: tamam %48.3, düşen %11.0, sonda açık %40.7; 673 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %20.9 (ham: tamam %17.7, düşen %34.5, sonda açık %47.9; 1416 görev; ayrıca 223 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.2 (ham: tamam %89.4, düşen %0.0, sonda açık %10.6; 2249 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (24/4824) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.4 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×4.28 (171 karo) | ≤ ×3.00 | KALDI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.31 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.43 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |

## deste-dengesi-100

Deste dengesi tam.

Değişiklik: desteDengesi=100. Bot başına 1000 oyun, tohum 1000–1999. Süre 9.1 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 28.1 (4.1) | 51.0 (17.4) | 69.9 (30.2) |
| Skor %10 / ortanca / %90 | 23 / 28 / 33 | 33 / 47 / 75 | 39 / 63 / 110 |
| Skor en düşük–en yüksek | 13–45 | 17–128 | 17–243 |
| Uzunluk ort. (%99 / en çok) | 40.6 (45 / 60) | 59.7 (105 / 125) | 81.7 (174 / 233) |
| Kusursuz oranı | %0.0 | %10.4 | %10.3 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 6.2 / 13.5 | 8.4 / 33.3 |
| 10 karoda doğan görev | 1.34 | 1.44 | 1.57 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.9 · %2.6 / %31.2 / %66.2 (4238) · %2.7 · 12.4 | %46.0 · %36.8 / %26.3 / %36.9 (6040) · %0.4 · 11.1 | %56.5 · %48.0 / %26.3 / %25.7 (8606) · %0.7 · 11.4 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %1.3 / %98.7 (315) · %0.0 · 0.0 | %23.4 · %16.7 / %8.4 / %74.9 (455) · %0.0 · 23.3 | %59.2 · %48.4 / %13.5 / %38.1 (651) · %0.0 · 22.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.2 / %26.8 / %72.9 (842) · %0.0 · 16.0 | %16.5 · %12.9 / %28.0 / %59.1 (968) · %0.0 · 18.5 | %19.7 · %16.7 / %34.0 / %49.3 (1383) · %0.0 · 19.9 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %19.0 · %14.0 / %0.0 / %86.0 (57) · %50.0 · 9.3 | %28.1 · %23.5 / %0.0 / %76.5 (1147) · %11.5 · 21.4 | %93.7 · %90.0 / %0.0 / %10.0 (2200) · %10.5 · 6.5 |
| Darboğaz: Daire | %23.8 | %23.2 | %24.5 |
| Darboğaz: Üçgen | %23.7 | %25.6 | %26.9 |
| Darboğaz: Kare | %26.1 | %24.5 | %24.0 |
| Darboğaz: Artı | %26.4 | %26.7 | %24.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %22.7 | %36.8 | %32.4 |
| Skorun elektrikten gelen payı | %0.7 | %14.8 | %13.5 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.0 | %12.8 | %13.4 |
| Erken çöküş | %0.0 | %0.1 | %0.4 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %26.0; deste r² = 0.03; şans r² = 0.03; beceri ×2.49.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.5 / Üçgen %26.9 / Kare %24.0 / Artı %24.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.49 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %56.5 (ham: tamam %48.0, düşen %26.3, sonda açık %25.7; 8606 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %59.2 (ham: tamam %48.4, düşen %13.5, sonda açık %38.1; 651 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %19.7 (ham: tamam %16.7, düşen %34.0, sonda açık %49.3; 1383 görev; ayrıca 226 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.7 (ham: tamam %90.0, düşen %0.0, sonda açık %10.0; 2200 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (29/4677) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.4 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×4.35 (174 karo) | ≤ ×3.00 | KALDI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.30 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.43 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.4 | ≤ %15.0 | GEÇTİ |

## tek-tip-agir

Tek tipli karolar daha sık (kolay uyum, az karmaşa).

Değişiklik: tipSayisiAgirlik=10,65,17,6,2. Bot başına 1000 oyun, tohum 1000–1999. Süre 10.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 20.3 (5.6) | 40.5 (16.9) | 58.8 (28.0) |
| Skor %10 / ortanca / %90 | 13 / 21 / 27 | 23 / 37 / 61 | 29 / 53 / 98 |
| Skor en düşük–en yüksek | 4–37 | 7–159 | 15–209 |
| Uzunluk ort. (%99 / en çok) | 40.8 (50 / 55) | 63.3 (113 / 141) | 88.9 (196 / 245) |
| Kusursuz oranı | %0.0 | %13.3 | %12.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.8 | 8.4 / 14.9 | 11.1 / 37.8 |
| 10 karoda doğan görev | 1.34 | 1.42 | 1.56 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %5.4 · %3.6 / %27.1 / %69.3 (4250) · %5.2 · 10.9 | %51.0 · %41.4 / %22.4 / %36.1 (6170) · %0.8 · 11.1 | %61.3 · %52.9 / %22.7 / %24.4 (9043) · %1.0 · 11.9 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %0.0 / %100.0 (321) · %0.0 · 0.0 | %23.6 · %17.6 / %7.4 / %74.9 (471) · %0.0 · 27.7 | %53.5 · %44.4 / %12.4 / %43.2 (723) · %0.0 · 25.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.2 / %28.3 / %71.4 (836) · %0.0 · 4.0 | %13.7 · %10.6 / %24.1 / %65.3 (1064) · %0.0 · 18.9 | %16.7 · %14.4 / %35.4 / %50.2 (1564) · %0.0 · 22.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %17.5 · %13.9 / %0.0 / %86.1 (72) · %20.0 · 13.6 | %21.8 · %18.0 / %0.0 / %82.0 (1287) · %10.8 · 22.4 | %92.2 · %88.8 / %0.0 / %11.2 (2505) · %9.4 · 7.6 |
| Darboğaz: Daire | %24.6 | %25.0 | %23.9 |
| Darboğaz: Üçgen | %25.0 | %25.4 | %24.5 |
| Darboğaz: Kare | %25.6 | %25.6 | %26.3 |
| Darboğaz: Artı | %24.8 | %24.1 | %25.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %49.6 | %52.0 | %46.5 |
| Skorun elektrikten gelen payı | %0.5 | %12.3 | %11.1 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %10.0 | %11.6 | %11.5 |
| Erken çöküş | %2.1 | %1.1 | %2.6 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %70.9; deste r² = 0.01; şans r² = 0.02; beceri ×2.90.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.9 / Üçgen %24.5 / Kare %26.3 / Artı %25.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.90 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %61.3 (ham: tamam %52.9, düşen %22.7, sonda açık %24.4; 9043 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %53.5 (ham: tamam %44.4, düşen %12.4, sonda açık %43.2; 723 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %16.7 (ham: tamam %14.4, düşen %35.4, sonda açık %50.2; 1564 görev; ayrıca 211 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.2 (ham: tamam %88.8, düşen %0.0, sonda açık %11.2; 2505 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.9 (46/5334) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %2.6 | ≤ %2.0 | UYARI |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×4.90 (196 karo) | ≤ ×3.00 | KALDI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.27 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.48 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %11.5 | ≤ %15.0 | GEÇTİ |

## cok-tip-agir

Çok tipli karolar daha sık (zor uyum).

Değişiklik: tipSayisiAgirlik=5,35,35,18,7. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.4 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 26.9 (5.4) | 55.1 (19.9) | 75.7 (33.0) |
| Skor %10 / ortanca / %90 | 20 / 27 / 34 | 34 / 51 / 82 | 41 / 69 / 122 |
| Skor en düşük–en yüksek | 10–43 | 15–167 | 15–279 |
| Uzunluk ort. (%99 / en çok) | 40.7 (50 / 60) | 58.2 (98 / 145) | 78.9 (156 / 231) |
| Kusursuz oranı | %0.0 | %8.7 | %8.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 5.1 / 13.1 | 6.7 / 32.2 |
| 10 karoda doğan görev | 1.40 | 1.52 | 1.66 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.9 · %2.7 / %32.9 / %64.4 (4475) · %0.8 · 10.5 | %38.4 · %31.0 / %34.1 / %35.0 (6410) · %0.7 · 10.3 | %50.1 · %42.7 / %32.1 / %25.2 (8989) · %0.8 · 10.1 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.4 · %0.8 / %0.5 / %98.7 (371) · %0.0 · 9.3 | %29.5 · %21.3 / %10.1 / %68.6 (545) · %0.0 · 22.1 | %69.2 · %57.3 / %11.7 / %31.0 (733) · %0.0 · 17.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %28.8 / %70.9 (787) · %0.0 · 16.0 | %26.1 · %20.2 / %29.3 / %50.5 (828) · %0.0 · 17.8 | %26.7 · %22.6 / %33.7 / %43.7 (1278) · %0.0 · 16.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %13.5 · %11.1 / %0.0 / %88.9 (63) · %57.1 · 4.7 | %40.1 · %33.7 / %0.0 / %66.3 (1031) · %16.4 · 18.6 | %94.8 · %91.6 / %0.0 / %8.4 (2070) · %15.3 · 6.2 |
| Darboğaz: Daire | %26.9 | %26.0 | %26.6 |
| Darboğaz: Üçgen | %22.7 | %22.2 | %24.3 |
| Darboğaz: Kare | %25.4 | %26.3 | %26.8 |
| Darboğaz: Artı | %25.0 | %25.4 | %22.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %42.4 | %45.9 | %41.7 |
| Skorun elektrikten gelen payı | %1.2 | %24.4 | %22.9 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %14.7 | %14.6 | %14.9 |
| Erken çöküş | %0.2 | %0.4 | %0.9 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %56.0; deste r² = 0.02; şans r² = 0.02; beceri ×2.82.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %26.6 / Üçgen %24.3 / Kare %26.8 / Artı %22.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.82 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %50.1 (ham: tamam %42.7, düşen %32.1, sonda açık %25.2; 8989 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %69.2 (ham: tamam %57.3, düşen %11.7, sonda açık %31.0; 733 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %26.7 (ham: tamam %22.6, düşen %33.7, sonda açık %43.7; 1278 görev; ayrıca 261 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %94.8 (ham: tamam %91.6, düşen %0.0, sonda açık %8.4; 2070 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (29/4545) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.9 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.90 (156 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.39 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.44 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %14.9 | ≤ %15.0 | GEÇTİ |

## notr-az

Tamamen Nötr karo azaltıldı.

Değişiklik: tipSayisiAgirlik=4,52,30,11,3. Bot başına 1000 oyun, tohum 1000–1999. Süre 10.1 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 24.4 (5.6) | 51.1 (20.4) | 74.2 (35.6) |
| Skor %10 / ortanca / %90 | 17 / 25 / 31 | 29 / 47 / 77 | 36 / 67 / 122 |
| Skor en düşük–en yüksek | 7–44 | 12–164 | 12–266 |
| Uzunluk ort. (%99 / en çok) | 40.8 (50 / 60) | 62.7 (111 / 122) | 87.8 (183 / 222) |
| Kusursuz oranı | %0.0 | %10.7 | %10.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.8 | 6.7 / 16.0 | 8.8 / 39.0 |
| 10 karoda doğan görev | 1.41 | 1.51 | 1.66 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.9 · %3.4 / %29.2 / %67.4 (4475) · %5.3 · 10.0 | %47.7 · %38.7 / %26.5 / %34.7 (6651) · %0.4 · 10.5 | %56.8 · %49.3 / %26.9 / %23.7 (9682) · %0.8 · 10.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.4 · %0.8 / %0.8 / %98.3 (363) · %0.0 · 23.3 | %25.3 · %19.3 / %9.9 / %70.8 (548) · %0.0 · 25.0 | %62.3 · %51.8 / %12.0 / %36.2 (809) · %0.0 · 22.1 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.2 · %0.1 / %25.8 / %74.1 (846) · %0.0 · 1.0 | %21.7 · %17.3 / %27.0 / %55.7 (953) · %0.0 · 19.1 | %25.2 · %21.5 / %32.8 / %45.7 (1506) · %0.0 · 18.8 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %15.2 · %11.9 / %0.0 / %88.1 (84) · %10.0 · 16.0 | %32.0 · %26.7 / %0.0 / %73.3 (1340) · %9.2 · 21.2 | %92.5 · %88.8 / %0.0 / %11.2 (2564) · %8.5 · 7.7 |
| Darboğaz: Daire | %25.4 | %26.1 | %26.1 |
| Darboğaz: Üçgen | %22.6 | %24.1 | %26.0 |
| Darboğaz: Kare | %24.8 | %24.0 | %24.4 |
| Darboğaz: Artı | %27.3 | %25.9 | %23.6 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %46.5 | %49.7 | %44.7 |
| Skorun elektrikten gelen payı | %0.9 | %18.2 | %17.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.3 | %13.3 | %13.6 |
| Erken çöküş | %0.3 | %0.9 | %2.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %64.1; deste r² = 0.02; şans r² = 0.03; beceri ×3.04.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %26.1 / Üçgen %26.0 / Kare %24.4 / Artı %23.6 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×3.04 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %56.8 (ham: tamam %49.3, düşen %26.9, sonda açık %23.7; 9682 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %62.3 (ham: tamam %51.8, düşen %12.0, sonda açık %36.2; 809 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %25.2 (ham: tamam %21.5, düşen %32.8, sonda açık %45.7; 1506 görev; ayrıca 285 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.5 (ham: tamam %88.8, düşen %0.0, sonda açık %11.2; 2564 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (37/5521) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %2.1 | ≤ %2.0 | UYARI |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×4.58 (183 karo) | ≤ ×3.00 | KALDI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.48 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.6 | ≤ %15.0 | GEÇTİ |

## simsek-az

Değişiklik: tipAgirlik=0,22,22,22,22,6,6. Bot başına 1000 oyun, tohum 1000–1999. Süre 9.3 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 23.5 (5.7) | 43.5 (16.1) | 60.4 (25.6) |
| Skor %10 / ortanca / %90 | 16 / 24 / 31 | 26 / 41 / 64 | 33 / 56 / 95 |
| Skor en düşük–en yüksek | 7–42 | 7–137 | 17–193 |
| Uzunluk ort. (%99 / en çok) | 40.8 (50 / 65) | 60.5 (101 / 144) | 82.0 (157 / 218) |
| Kusursuz oranı | %0.0 | %11.7 | %11.1 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.8 | 7.1 / 13.4 | 9.1 / 32.9 |
| 10 karoda doğan görev | 1.34 | 1.44 | 1.57 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %5.1 · %3.5 / %29.8 / %66.7 (4153) · %2.1 · 10.5 | %47.2 · %37.8 / %25.5 / %36.6 (5954) · %0.8 · 10.5 | %57.3 · %49.1 / %25.4 / %25.5 (8421) · %0.9 · 10.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.3 / %0.9 / %98.8 (323) · %0.0 · 33.0 | %22.9 · %17.6 / %7.7 / %74.7 (454) · %0.0 · 25.2 | %57.9 · %45.4 / %9.3 / %45.4 (657) · %0.0 · 21.5 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %28.5 / %71.5 (931) · %0.0 · 0.0 | %11.2 · %8.7 / %28.7 / %62.5 (1155) · %0.0 · 19.2 | %15.3 · %13.0 / %35.7 / %51.3 (1629) · %0.0 · 20.5 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %18.5 · %14.5 / %0.0 / %85.5 (69) · %40.0 · 11.0 | %26.7 · %22.5 / %0.0 / %77.5 (1122) · %12.7 · 20.2 | %93.5 · %90.1 / %0.0 / %9.9 (2153) · %9.9 · 7.1 |
| Darboğaz: Daire | %22.6 | %23.7 | %23.7 |
| Darboğaz: Üçgen | %24.3 | %26.1 | %26.7 |
| Darboğaz: Kare | %25.4 | %24.0 | %24.6 |
| Darboğaz: Artı | %27.9 | %26.2 | %24.9 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %46.6 | %48.5 | %43.7 |
| Skorun elektrikten gelen payı | %0.3 | %10.9 | %9.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.9 | %12.8 | %13.1 |
| Erken çöküş | %0.8 | %0.8 | %2.2 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %64.5; deste r² = 0.01; şans r² = 0.02; beceri ×2.57.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.7 / Üçgen %26.7 / Kare %24.6 / Artı %24.9 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.57 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %57.3 (ham: tamam %49.1, düşen %25.4, sonda açık %25.5; 8421 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %57.9 (ham: tamam %45.4, düşen %9.3, sonda açık %45.4; 657 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %15.3 (ham: tamam %13.0, düşen %35.7, sonda açık %51.3; 1629 görev; ayrıca 137 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.5 (ham: tamam %90.1, düşen %0.0, sonda açık %9.9; 2153 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.8 (36/4645) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %2.2 | ≤ %2.0 | UYARI |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.93 (157 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.31 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.42 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.1 | ≤ %15.0 | GEÇTİ |

## simsek-cok

Değişiklik: tipAgirlik=0,19,19,19,19,18,6. Bot başına 1000 oyun, tohum 1000–1999. Süre 10.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 20.1 (5.4) | 47.5 (21.6) | 68.6 (35.1) |
| Skor %10 / ortanca / %90 | 13 / 20 / 27 | 24 / 42 / 77 | 32 / 61 / 116 |
| Skor en düşük–en yüksek | 4–39 | 9–141 | 9–236 |
| Uzunluk ort. (%99 / en çok) | 40.8 (50 / 55) | 62.4 (108 / 152) | 87.2 (184 / 237) |
| Kusursuz oranı | %0.0 | %11.2 | %10.6 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.8 | 7.0 / 15.4 | 9.2 / 37.9 |
| 10 karoda doğan görev | 1.34 | 1.45 | 1.60 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.5 · %3.1 / %30.1 / %66.8 (4363) · %2.2 · 11.7 | %47.7 · %38.3 / %25.4 / %36.3 (6578) · %0.6 · 10.9 | %56.3 · %48.7 / %27.2 / %24.1 (9692) · %0.8 · 11.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.3 / %1.0 / %98.7 (313) · %0.0 · 33.0 | %23.4 · %18.3 / %7.3 / %74.4 (454) · %0.0 · 24.2 | %58.8 · %49.8 / %10.5 / %39.7 (683) · %0.0 · 23.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.2 · %0.8 / %27.2 / %72.0 (725) · %0.0 · 14.8 | %26.6 · %21.9 / %23.5 / %54.6 (711) · %0.0 · 17.1 | %32.8 · %28.1 / %28.6 / %43.2 (1096) · %0.0 · 16.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %20.4 · %14.7 / %0.0 / %85.3 (68) · %30.0 · 13.9 | %29.1 · %25.0 / %0.0 / %75.0 (1306) · %11.3 · 21.5 | %93.6 · %89.9 / %0.0 / %10.1 (2470) · %11.6 · 7.0 |
| Darboğaz: Daire | %24.3 | %25.4 | %23.2 |
| Darboğaz: Üçgen | %24.6 | %23.6 | %27.1 |
| Darboğaz: Kare | %25.3 | %23.8 | %23.6 |
| Darboğaz: Artı | %25.9 | %27.2 | %26.1 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %49.3 | %51.0 | %46.3 |
| Skorun elektrikten gelen payı | %1.9 | %26.2 | %25.2 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.6 | %12.7 | %13.0 |
| Erken çöküş | %0.7 | %1.5 | %3.6 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %69.2; deste r² = 0.03; şans r² = 0.04; beceri ×3.40.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.2 / Üçgen %27.1 / Kare %23.6 / Artı %26.1 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×3.40 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %56.3 (ham: tamam %48.7, düşen %27.2, sonda açık %24.1; 9692 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %58.8 (ham: tamam %49.8, düşen %10.5, sonda açık %39.7; 683 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %32.8 (ham: tamam %28.1, düşen %28.6, sonda açık %43.2; 1096 görev; ayrıca 358 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.6 (ham: tamam %89.9, düşen %0.0, sonda açık %10.1; 2470 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (39/5367) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %3.6 | ≤ %2.0 | UYARI |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×4.60 (184 karo) | ≤ ×3.00 | KALDI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.32 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.51 | ≤ 0.35 | KALDI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |

## hat-yok

Değişiklik: tipAgirlik=0,21,21,21,21,10,0. Bot başına 1000 oyun, tohum 1000–1999. Süre 13.6 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 24.4 (5.8) | 58.8 (24.9) | 90.0 (43.8) |
| Skor %10 / ortanca / %90 | 17 / 24 / 32 | 32 / 54 / 92 | 41 / 84 / 149 |
| Skor en düşük–en yüksek | 7–44 | 15–196 | 13–293 |
| Uzunluk ort. (%99 / en çok) | 40.8 (50 / 65) | 67.5 (120 / 163) | 101.3 (228 / 260) |
| Kusursuz oranı | %0.0 | %14.2 | %11.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.8 | 9.6 / 18.0 | 11.9 / 49.5 |
| 10 karoda doğan görev | 1.35 | 1.46 | 1.67 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.5 · %3.1 / %30.4 / %66.5 (4541) · %2.2 · 10.0 | %49.2 · %40.3 / %28.0 / %31.7 (7375) · %0.8 · 11.2 | %60.8 · %53.4 / %28.4 / %18.2 (11924) · %1.0 · 12.2 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.2 · %0.1 / %26.9 / %73.0 (907) · %0.0 · 7.0 | %24.9 · %20.4 / %29.4 / %50.1 (1063) · %0.0 · 20.1 | %26.3 · %22.9 / %37.3 / %39.7 (1826) · %0.0 · 18.6 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %25.0 · %21.3 / %0.0 / %78.7 (61) · %23.1 · 14.5 | %31.9 · %27.6 / %0.0 / %72.4 (1451) · %12.0 · 21.9 | %100.0 · %99.0 / %0.0 / %1.0 (3134) · %9.6 · 4.5 |
| Darboğaz: Daire | %23.1 | %24.5 | %25.2 |
| Darboğaz: Üçgen | %25.1 | %24.2 | %27.9 |
| Darboğaz: Kare | %25.5 | %25.9 | %23.4 |
| Darboğaz: Artı | %26.4 | %25.5 | %23.6 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %46.4 | %49.2 | %43.3 |
| Skorun elektrikten gelen payı | %0.8 | %22.2 | %20.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %0.0 | %0.0 | %0.0 |
| Erken çöküş | %0.3 | %0.9 | %5.3 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %63.9; deste r² = 0.03; şans r² = 0.03; beceri ×3.69.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.2 / Üçgen %27.9 / Kare %23.4 / Artı %23.6 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×3.69 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %60.8 (ham: tamam %53.4, düşen %28.4, sonda açık %18.2; 11924 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D4.3 Enerji görevi başarısı (Planlayici) | %26.3 (ham: tamam %22.9, düşen %37.3, sonda açık %39.7; 1826 görev; ayrıca 404 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %100.0 (ham: tamam %99.0, düşen %0.0, sonda açık %1.0; 3134 görev) | %30.0–%85.0 | KALDI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.9 (63/6791) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %5.3 | ≤ %2.0 | KALDI |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×5.70 (228 karo) | ≤ ×3.00 | KALDI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.36 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.49 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %0.0 | ≤ %15.0 | GEÇTİ |

## hat-az

Değişiklik: tipAgirlik=0,21,21,21,21,10,3. Bot başına 1000 oyun, tohum 1000–1999. Süre 9.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 23.2 (5.6) | 48.6 (19.3) | 69.8 (33.7) |
| Skor %10 / ortanca / %90 | 16 / 23 / 30 | 28 / 45 / 73 | 33 / 63 / 115 |
| Skor en düşük–en yüksek | 5–43 | 11–154 | 16–221 |
| Uzunluk ort. (%99 / en çok) | 40.8 (50 / 60) | 62.3 (109 / 138) | 86.5 (177 / 214) |
| Kusursuz oranı | %0.0 | %12.0 | %10.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.8 | 7.4 / 14.8 | 9.5 / 37.1 |
| 10 karoda doğan görev | 1.34 | 1.45 | 1.60 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.8 · %3.3 / %29.8 / %66.9 (4377) · %3.5 · 10.1 | %47.6 · %38.4 / %26.4 / %35.2 (6488) · %0.4 · 10.5 | %58.5 · %50.2 / %25.7 / %24.2 (9562) · %0.7 · 11.1 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %0.0 / %100.0 (175) · %0.0 · 0.0 | %14.2 · %11.1 / %7.1 / %81.7 (252) · %0.0 · 27.4 | %43.0 · %34.5 / %9.7 / %55.8 (371) · %0.0 · 32.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.2 · %0.1 / %28.6 / %71.3 (868) · %0.0 · 15.0 | %19.3 · %15.4 / %25.5 / %59.1 (1040) · %0.0 · 19.6 | %21.6 · %18.7 / %33.4 / %47.9 (1523) · %0.0 · 19.9 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %17.6 · %14.3 / %0.0 / %85.7 (63) · %22.2 · 14.0 | %27.5 · %23.2 / %0.0 / %76.8 (1220) · %14.8 · 21.7 | %94.1 · %91.1 / %0.0 / %8.9 (2419) · %10.2 · 6.2 |
| Darboğaz: Daire | %25.2 | %23.5 | %23.8 |
| Darboğaz: Üçgen | %23.3 | %23.6 | %23.1 |
| Darboğaz: Kare | %25.7 | %26.6 | %27.2 |
| Darboğaz: Artı | %25.8 | %26.3 | %25.8 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %47.0 | %50.6 | %45.4 |
| Skorun elektrikten gelen payı | %0.8 | %18.1 | %17.1 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %7.2 | %9.3 | %9.5 |
| Erken çöküş | %0.6 | %0.3 | %2.7 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %65.2; deste r² = 0.03; şans r² = 0.04; beceri ×3.01.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.8 / Üçgen %23.1 / Kare %27.2 / Artı %25.8 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×3.01 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.5 (ham: tamam %50.2, düşen %25.7, sonda açık %24.2; 9562 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %43.0 (ham: tamam %34.5, düşen %9.7, sonda açık %55.8; 371 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %21.6 (ham: tamam %18.7, düşen %33.4, sonda açık %47.9; 1523 görev; ayrıca 265 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %94.1 (ham: tamam %91.1, düşen %0.0, sonda açık %8.9; 2419 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (35/5209) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %2.7 | ≤ %2.0 | UYARI |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×4.43 (177 karo) | ≤ ×3.00 | KALDI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.32 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.48 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %9.5 | ≤ %15.0 | GEÇTİ |

## hat-cok

Değişiklik: tipAgirlik=0,20,20,20,20,10,12. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.0 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 20.2 (5.5) | 40.1 (15.5) | 58.4 (27.2) |
| Skor %10 / ortanca / %90 | 13 / 20 / 27 | 23 / 37 / 61 | 29 / 53 / 97 |
| Skor en düşük–en yüksek | 6–39 | 8–116 | 8–174 |
| Uzunluk ort. (%99 / en çok) | 40.6 (50 / 50) | 60.7 (101 / 119) | 84.5 (172 / 213) |
| Kusursuz oranı | %0.0 | %11.4 | %11.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 6.9 / 13.8 | 9.7 / 34.8 |
| 10 karoda doğan görev | 1.33 | 1.43 | 1.57 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.0 · %2.7 / %27.6 / %69.6 (3951) · %2.8 · 10.2 | %45.5 · %36.2 / %26.6 / %37.2 (5743) · %0.4 · 10.9 | %55.2 · %47.1 / %26.7 / %26.1 (8271) · %0.6 · 11.4 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.4 · %0.8 / %0.8 / %98.4 (610) · %0.0 · 16.2 | %42.8 · %32.8 / %9.6 / %57.7 (867) · %0.0 · 21.0 | %76.6 · %63.9 / %10.4 / %25.8 (1284) · %0.0 · 15.2 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.2 · %0.1 / %28.9 / %70.9 (805) · %0.0 · 10.0 | %17.1 · %13.5 / %27.4 / %59.2 (936) · %0.0 · 18.3 | %17.9 · %15.5 / %39.2 / %45.3 (1402) · %0.0 · 18.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %21.1 · %15.7 / %0.0 / %84.3 (51) · %12.5 · 19.5 | %26.5 · %22.4 / %0.0 / %77.6 (1163) · %15.0 · 21.2 | %91.2 · %87.8 / %0.0 / %12.2 (2297) · %11.2 · 7.6 |
| Darboğaz: Daire | %23.7 | %23.2 | %22.0 |
| Darboğaz: Üçgen | %22.9 | %22.6 | %22.5 |
| Darboğaz: Kare | %28.3 | %26.8 | %27.1 |
| Darboğaz: Artı | %25.2 | %27.5 | %28.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %49.6 | %51.9 | %46.0 |
| Skorun elektrikten gelen payı | %0.6 | %15.8 | %14.7 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %17.9 | %16.6 | %16.3 |
| Erken çöküş | %0.4 | %0.9 | %2.8 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %70.1; deste r² = 0.04; şans r² = 0.05; beceri ×2.89.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %22.0 / Üçgen %22.5 / Kare %27.1 / Artı %28.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.89 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %55.2 (ham: tamam %47.1, düşen %26.7, sonda açık %26.1; 8271 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %76.6 (ham: tamam %63.9, düşen %10.4, sonda açık %25.8; 1284 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %17.9 (ham: tamam %15.5, düşen %39.2, sonda açık %45.3; 1402 görev; ayrıca 179 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.2 (ham: tamam %87.8, düşen %0.0, sonda açık %12.2; 2297 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (23/4934) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %2.8 | ≤ %2.0 | UYARI |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×4.30 (172 karo) | ≤ ×3.00 | KALDI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.30 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.47 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %16.3 | ≤ %15.0 | UYARI |

## hat-kenar-1-2

Değişiklik: hatKenarEnCok=2. Bot başına 1000 oyun, tohum 1000–1999. Süre 9.0 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 22.2 (5.4) | 45.9 (18.6) | 66.3 (30.4) |
| Skor %10 / ortanca / %90 | 15 / 22 / 29 | 26 / 42 / 70 | 33 / 60 / 107 |
| Skor en düşük–en yüksek | 7–41 | 13–136 | 13–210 |
| Uzunluk ort. (%99 / en çok) | 40.7 (50 / 60) | 61.7 (110 / 140) | 86.2 (174 / 209) |
| Kusursuz oranı | %0.0 | %12.0 | %11.3 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 7.4 / 14.3 | 9.7 / 36.5 |
| 10 karoda doğan görev | 1.34 | 1.44 | 1.59 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.2 · %2.9 / %29.8 / %67.4 (4237) · %2.5 · 9.9 | %46.8 · %37.6 / %26.1 / %36.3 (6289) · %0.6 · 10.7 | %57.9 · %49.5 / %26.1 / %24.4 (9203) · %0.6 · 11.2 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.3 / %0.9 / %98.8 (325) · %0.0 · 20.0 | %11.9 · %8.9 / %22.2 / %69.0 (474) · %0.0 · 26.0 | %41.5 · %35.0 / %25.5 / %39.6 (715) · %0.0 · 24.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.2 · %0.1 / %27.6 / %72.2 (825) · %0.0 · 15.0 | %18.2 · %14.4 / %26.9 / %58.7 (965) · %0.0 · 18.9 | %21.4 · %18.5 / %35.1 / %46.4 (1449) · %0.0 · 18.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %21.7 · %17.2 / %0.0 / %82.8 (58) · %30.0 · 16.0 | %31.7 · %27.1 / %0.0 / %72.9 (1164) · %12.0 · 20.6 | %97.8 · %94.8 / %0.0 / %5.2 (2347) · %11.6 · 6.2 |
| Darboğaz: Daire | %21.7 | %22.6 | %20.0 |
| Darboğaz: Üçgen | %25.5 | %27.0 | %27.4 |
| Darboğaz: Kare | %24.8 | %23.6 | %23.3 |
| Darboğaz: Artı | %28.1 | %26.9 | %29.4 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %48.0 | %50.9 | %45.5 |
| Skorun elektrikten gelen payı | %0.7 | %17.5 | %16.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %8.9 | %9.9 | %9.7 |
| Erken çöküş | %0.5 | %0.9 | %2.3 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %66.7; deste r² = 0.02; şans r² = 0.03; beceri ×2.98.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %20.0 / Üçgen %27.4 / Kare %23.3 / Artı %29.4 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.98 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %57.9 (ham: tamam %49.5, düşen %26.1, sonda açık %24.4; 9203 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %41.5 (ham: tamam %35.0, düşen %25.5, sonda açık %39.6; 715 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %21.4 (ham: tamam %18.5, düşen %35.1, sonda açık %46.4; 1449 görev; ayrıca 232 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %97.8 (ham: tamam %94.8, düşen %0.0, sonda açık %5.2; 2347 görev) | %30.0–%85.0 | KALDI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (27/5075) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %2.3 | ≤ %2.0 | UYARI |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×4.35 (174 karo) | ≤ ×3.00 | KALDI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.32 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.46 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %9.7 | ≤ %15.0 | GEÇTİ |

## hat-kenar-2-4

Değişiklik: hatKenarEnAz=2, hatKenarEnCok=4. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 21.8 (5.7) | 42.7 (17.3) | 58.2 (27.3) |
| Skor %10 / ortanca / %90 | 15 / 22 / 29 | 25 / 39 / 65 | 30 / 53 / 93 |
| Skor en düşük–en yüksek | 7–44 | 10–125 | 12–208 |
| Uzunluk ort. (%99 / en çok) | 40.7 (50 / 60) | 59.5 (100 / 131) | 78.8 (156 / 221) |
| Kusursuz oranı | %0.0 | %10.5 | %10.2 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 6.2 / 13.3 | 8.1 / 30.7 |
| 10 karoda doğan görev | 1.34 | 1.44 | 1.56 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.0 · %2.7 / %30.9 / %66.4 (4271) · %3.5 · 10.1 | %44.1 · %35.5 / %26.2 / %38.3 (6032) · %0.4 · 10.1 | %55.6 · %47.1 / %25.4 / %27.6 (8250) · %0.9 · 10.7 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %5.2 · %3.2 / %0.0 / %96.8 (316) · %0.0 · 17.1 | %46.3 · %34.3 / %0.2 / %65.5 (426) · %0.0 · 20.4 | %79.2 · %64.6 / %0.3 / %35.0 (588) · %0.0 · 18.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.2 / %27.2 / %72.5 (823) · %0.0 · 19.0 | %17.3 · %13.4 / %27.2 / %59.3 (969) · %0.0 · 16.2 | %21.1 · %17.8 / %33.5 / %48.7 (1334) · %0.0 · 16.9 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %24.4 · %18.6 / %0.0 / %81.4 (59) · %18.2 · 16.5 | %25.5 · %21.6 / %0.0 / %78.4 (1116) · %10.4 · 20.8 | %82.8 · %78.3 / %0.0 / %21.7 (2097) · %11.8 · 6.9 |
| Darboğaz: Daire | %22.9 | %22.5 | %23.0 |
| Darboğaz: Üçgen | %25.0 | %27.2 | %25.9 |
| Darboğaz: Kare | %25.2 | %25.6 | %24.9 |
| Darboğaz: Artı | %27.0 | %24.8 | %26.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %47.9 | %51.5 | %46.5 |
| Skorun elektrikten gelen payı | %0.8 | %16.6 | %15.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %16.7 | %18.1 | %18.7 |
| Erken çöküş | %1.3 | %1.7 | %2.7 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %66.9; deste r² = 0.03; şans r² = 0.04; beceri ×2.66.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.0 / Üçgen %25.9 / Kare %24.9 / Artı %26.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.66 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %55.6 (ham: tamam %47.1, düşen %25.4, sonda açık %27.6; 8250 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %79.2 (ham: tamam %64.6, düşen %0.3, sonda açık %35.0; 588 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %21.1 (ham: tamam %17.8, düşen %33.5, sonda açık %48.7; 1334 görev; ayrıca 220 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %82.8 (ham: tamam %78.3, düşen %0.0, sonda açık %21.7; 2097 görev) | %30.0–%85.0 | GEÇTİ |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (33/4500) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %2.7 | ≤ %2.0 | UYARI |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.90 (156 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.29 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.47 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %18.7 | ≤ %15.0 | UYARI |

## bolunme-0

Değişiklik: bolunme=0. Bot başına 1000 oyun, tohum 1000–1999. Süre 9.9 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 22.2 (5.4) | 47.1 (19.1) | 67.4 (30.1) |
| Skor %10 / ortanca / %90 | 15 / 22 / 29 | 26 / 44 / 72 | 34 / 63 / 107 |
| Skor en düşük–en yüksek | 7–39 | 11–149 | 11–236 |
| Uzunluk ort. (%99 / en çok) | 40.8 (50 / 55) | 62.4 (109 / 130) | 87.1 (172 / 260) |
| Kusursuz oranı | %0.0 | %11.9 | %11.2 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.8 | 7.4 / 15.0 | 9.7 / 37.3 |
| 10 karoda doğan görev | 1.34 | 1.44 | 1.58 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %5.0 · %3.4 / %28.0 / %68.7 (4250) · %2.8 · 11.5 | %48.6 · %39.3 / %24.9 / %35.8 (6333) · %0.5 · 11.0 | %58.5 · %50.3 / %24.3 / %25.4 (9198) · %0.9 · 11.1 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %0.7 / %99.3 (307) · %0.0 · 0.0 | %23.6 · %17.8 / %9.5 / %72.7 (443) · %0.0 · 23.4 | %60.3 · %49.4 / %9.5 / %41.1 (664) · %0.0 · 22.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %26.8 / %73.2 (833) · %0.0 · 0.0 | %20.2 · %16.0 / %24.1 / %59.9 (950) · %0.0 · 17.8 | %23.2 · %20.1 / %33.9 / %46.0 (1461) · %0.0 · 17.5 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %17.0 · %12.1 / %0.0 / %87.9 (66) · %25.0 · 12.5 | %26.8 · %22.2 / %0.0 / %77.8 (1254) · %14.0 · 20.6 | %93.6 · %90.1 / %0.0 / %9.9 (2455) · %11.4 · 7.2 |
| Darboğaz: Daire | %24.5 | %24.3 | %26.0 |
| Darboğaz: Üçgen | %25.1 | %26.6 | %26.8 |
| Darboğaz: Kare | %24.2 | %23.1 | %23.9 |
| Darboğaz: Artı | %26.2 | %26.0 | %23.4 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %48.3 | %50.3 | %44.7 |
| Skorun elektrikten gelen payı | %0.6 | %18.3 | %16.5 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.7 | %12.8 | %13.0 |
| Erken çöküş | %0.3 | %0.9 | %2.6 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %67.6; deste r² = 0.03; şans r² = 0.04; beceri ×3.03.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %26.0 / Üçgen %26.8 / Kare %23.9 / Artı %23.4 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×3.03 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.5 (ham: tamam %50.3, düşen %24.3, sonda açık %25.4; 9198 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %60.3 (ham: tamam %49.4, düşen %9.5, sonda açık %41.1; 664 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %23.2 (ham: tamam %20.1, düşen %33.9, sonda açık %46.0; 1461 görev; ayrıca 272 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.6 (ham: tamam %90.1, düşen %0.0, sonda açık %9.9; 2455 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.8 (41/5252) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %2.6 | ≤ %2.0 | UYARI |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×4.30 (172 karo) | ≤ ×3.00 | KALDI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.30 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.45 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |

## bolunme-30

Değişiklik: bolunme=30. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.6 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 22.2 (5.5) | 42.5 (16.3) | 59.6 (27.4) |
| Skor %10 / ortanca / %90 | 15 / 22 / 29 | 25 / 39 / 63 | 31 / 54 / 96 |
| Skor en düşük–en yüksek | 5–42 | 10–135 | 6–221 |
| Uzunluk ort. (%99 / en çok) | 40.6 (50 / 55) | 58.8 (102 / 129) | 79.6 (169 / 217) |
| Kusursuz oranı | %0.0 | %10.3 | %10.3 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 6.1 / 12.7 | 8.2 / 31.4 |
| 10 karoda doğan görev | 1.35 | 1.45 | 1.59 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.0 · %2.7 / %32.1 / %65.2 (4248) · %0.9 · 11.6 | %41.8 · %33.7 / %30.0 / %36.3 (6033) · %0.3 · 10.8 | %53.3 · %45.4 / %29.1 / %25.5 (8498) · %1.0 · 10.8 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.3 / %0.6 / %99.1 (326) · %0.0 · 34.0 | %26.1 · %18.8 / %8.6 / %72.6 (474) · %0.0 · 23.4 | %60.2 · %48.9 / %12.3 / %38.8 (683) · %0.0 · 21.0 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %31.3 / %68.7 (841) · %0.0 · 0.0 | %20.3 · %16.0 / %31.7 / %52.3 (952) · %0.0 · 17.7 | %19.7 · %16.5 / %38.0 / %45.5 (1397) · %0.0 · 16.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %15.9 · %12.5 / %0.0 / %87.5 (56) · %0.0 · 14.4 | %30.5 · %25.1 / %0.0 / %74.9 (1065) · %10.9 · 20.7 | %93.6 · %89.9 / %0.0 / %10.1 (2070) · %11.2 · 6.9 |
| Darboğaz: Daire | %23.9 | %24.2 | %24.1 |
| Darboğaz: Üçgen | %23.2 | %24.3 | %26.7 |
| Darboğaz: Kare | %25.8 | %27.1 | %23.6 |
| Darboğaz: Artı | %27.1 | %24.4 | %25.6 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %47.3 | %50.6 | %45.4 |
| Skorun elektrikten gelen payı | %0.7 | %16.6 | %15.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.6 | %12.8 | %12.7 |
| Erken çöküş | %0.9 | %0.8 | %1.5 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %66.0; deste r² = 0.03; şans r² = 0.04; beceri ×2.68.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.1 / Üçgen %26.7 / Kare %23.6 / Artı %25.6 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.68 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %53.3 (ham: tamam %45.4, düşen %29.1, sonda açık %25.5; 8498 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %60.2 (ham: tamam %48.9, düşen %12.3, sonda açık %38.8; 683 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %19.7 (ham: tamam %16.5, düşen %38.0, sonda açık %45.5; 1397 görev; ayrıca 208 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.6 (ham: tamam %89.9, düşen %0.0, sonda açık %10.1; 2070 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.9 (40/4422) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %1.5 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×4.23 (169 karo) | ≤ ×3.00 | KALDI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.33 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.46 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.7 | ≤ %15.0 | GEÇTİ |

## gorev-10

Değişiklik: gorevOlasilik=10. Bot başına 1000 oyun, tohum 1000–1999. Süre 5.4 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 21.9 (5.5) | 36.7 (13.3) | 43.5 (17.2) |
| Skor %10 / ortanca / %90 | 15 / 22 / 29 | 23 / 34 / 54 | 25 / 41 / 66 |
| Skor en düşük–en yüksek | 4–42 | 8–109 | 10–142 |
| Uzunluk ort. (%99 / en çok) | 40.4 (45 / 50) | 52.4 (81 / 102) | 61.2 (105 / 120) |
| Kusursuz oranı | %0.0 | %10.5 | %10.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.4 | 5.5 / 6.9 | 6.7 / 14.6 |
| 10 karoda doğan görev | 0.78 | 0.87 | 0.94 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.4 · %2.8 / %28.9 / %68.2 (2427) · %2.9 · 9.9 | %47.7 · %36.2 / %24.5 / %39.4 (3183) · %0.7 · 9.7 | %59.2 · %47.6 / %23.3 / %29.1 (3812) · %1.0 · 8.9 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %1.1 / %98.9 (186) · %0.0 · 0.0 | %23.3 · %15.4 / %11.3 / %73.3 (240) · %0.0 · 19.7 | %61.4 · %45.7 / %7.0 / %47.3 (300) · %0.0 · 17.8 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %28.1 / %71.9 (508) · %0.0 · 0.0 | %19.3 · %14.1 / %22.9 / %63.0 (533) · %0.0 · 17.7 | %23.3 · %17.9 / %30.5 / %51.6 (659) · %0.0 · 13.9 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %5.0 · %3.6 / %0.0 / %96.4 (28) · %100.0 · 0.0 | %25.5 · %19.0 / %0.0 / %81.0 (585) · %13.5 · 17.0 | %91.9 · %87.0 / %0.0 / %13.0 (969) · %10.4 · 6.0 |
| Darboğaz: Daire | %22.9 | %24.2 | %21.6 |
| Darboğaz: Üçgen | %25.2 | %26.2 | %26.1 |
| Darboğaz: Kare | %24.0 | %23.3 | %25.2 |
| Darboğaz: Artı | %27.9 | %26.3 | %27.1 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %48.2 | %52.7 | %49.8 |
| Skorun elektrikten gelen payı | %0.7 | %16.1 | %14.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.6 | %12.1 | %12.4 |
| Erken çöküş | %0.6 | %0.8 | %1.4 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %67.1; deste r² = 0.07; şans r² = 0.08; beceri ×1.99.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %21.6 / Üçgen %26.1 / Kare %25.2 / Artı %27.1 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.99 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.08 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.2 (ham: tamam %47.6, düşen %23.3, sonda açık %29.1; 3812 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %61.4 (ham: tamam %45.7, düşen %7.0, sonda açık %47.3; 300 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %23.3 (ham: tamam %17.9, düşen %30.5, sonda açık %51.6; 659 görev; ayrıca 103 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.9 (ham: tamam %87.0, düşen %0.0, sonda açık %13.0; 969 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.9 (19/2068) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %1.4 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.63 (105 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 0.78 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.39 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.4 | ≤ %15.0 | GEÇTİ |

## gorev-15

Değişiklik: gorevOlasilik=15. Bot başına 1000 oyun, tohum 1000–1999. Süre 6.6 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 22.0 (5.5) | 41.1 (15.9) | 52.7 (23.5) |
| Skor %10 / ortanca / %90 | 15 / 22 / 29 | 24 / 38 / 63 | 28 / 48 / 83 |
| Skor en düşük–en yüksek | 4–42 | 10–126 | 12–159 |
| Uzunluk ort. (%99 / en çok) | 40.5 (45 / 60) | 57.0 (96 / 121) | 71.7 (141 / 190) |
| Kusursuz oranı | %0.0 | %11.0 | %10.8 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.3 / 10.8 | 7.7 / 24.0 |
| 10 karoda doğan görev | 1.08 | 1.19 | 1.29 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.4 · %2.9 / %29.1 / %68.0 (3401) · %2.0 · 10.8 | %47.6 · %37.5 / %25.2 / %37.3 (4751) · %0.7 · 10.1 | %58.0 · %48.3 / %24.8 / %26.8 (6186) · %0.7 · 9.9 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %0.7 / %98.9 (269) · %0.0 · 33.0 | %25.1 · %19.0 / %9.9 / %71.1 (363) · %0.0 · 19.9 | %62.2 · %47.9 / %7.7 / %44.4 (480) · %0.0 · 19.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.2 · %0.1 / %28.0 / %71.8 (685) · %0.0 · 15.0 | %18.7 · %14.4 / %24.6 / %61.0 (744) · %0.0 · 18.4 | %22.5 · %18.5 / %35.8 / %45.7 (1025) · %0.0 · 17.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %16.1 · %12.2 / %0.0 / %87.8 (41) · %60.0 · 3.8 | %26.0 · %20.9 / %0.0 / %79.1 (914) · %11.0 · 19.0 | %93.0 · %89.0 / %0.0 / %11.0 (1567) · %10.8 · 6.5 |
| Darboğaz: Daire | %23.0 | %23.2 | %21.3 |
| Darboğaz: Üçgen | %25.1 | %25.9 | %25.6 |
| Darboğaz: Kare | %23.8 | %24.3 | %25.6 |
| Darboğaz: Artı | %28.1 | %26.6 | %27.6 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %48.2 | %51.4 | %48.2 |
| Skorun elektrikten gelen payı | %0.7 | %16.7 | %15.1 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.7 | %12.4 | %12.6 |
| Erken çöküş | %0.6 | %1.1 | %2.2 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %67.1; deste r² = 0.04; şans r² = 0.05; beceri ×2.40.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %21.3 / Üçgen %25.6 / Kare %25.6 / Artı %27.6 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.40 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.0 (ham: tamam %48.3, düşen %24.8, sonda açık %26.8; 6186 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %62.2 (ham: tamam %47.9, düşen %7.7, sonda açık %44.4; 480 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %22.5 (ham: tamam %18.5, düşen %35.8, sonda açık %45.7; 1025 görev; ayrıca 160 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.0 (ham: tamam %89.0, düşen %0.0, sonda açık %11.0; 1567 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (21/3409) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %2.2 | ≤ %2.0 | UYARI |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.53 (141 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.07 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.45 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.6 | ≤ %15.0 | GEÇTİ |

## gorev-25

Değişiklik: gorevOlasilik=25. Bot başına 1000 oyun, tohum 1000–1999. Süre 11.1 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 22.2 (5.6) | 50.2 (21.8) | 77.9 (38.6) |
| Skor %10 / ortanca / %90 | 15 / 22 / 29 | 27 / 45 / 79 | 37 / 69 / 129 |
| Skor en düşük–en yüksek | 4–42 | 10–141 | 13–300 |
| Uzunluk ort. (%99 / en çok) | 40.8 (50 / 60) | 66.3 (121 / 136) | 98.4 (211 / 300) |
| Kusursuz oranı | %0.0 | %12.0 | %11.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.8 | 7.9 / 18.3 | 10.8 / 47.6 |
| 10 karoda doğan görev | 1.58 | 1.66 | 1.81 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.5 · %3.1 / %30.4 / %66.4 (5003) · %2.5 · 11.1 | %46.7 · %38.6 / %26.8 / %34.6 (7731) · %0.5 · 11.2 | %55.7 · %49.1 / %27.6 / %23.3 (11847) · %0.5 · 12.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.8 / %98.9 (364) · %0.0 · 33.0 | %28.0 · %22.0 / %10.5 / %67.5 (545) · %0.0 · 25.2 | %59.8 · %50.7 / %10.6 / %38.7 (902) · %0.0 · 25.8 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.1 · %0.1 / %27.7 / %72.2 (1006) · %0.0 · 15.0 | %19.9 · %16.5 / %27.0 / %56.4 (1191) · %0.0 · 20.2 | %24.3 · %21.7 / %36.3 / %42.0 (1878) · %0.0 · 19.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %15.1 · %11.0 / %0.0 / %89.0 (73) · %37.5 · 7.8 | %27.6 · %23.7 / %0.0 / %76.3 (1521) · %9.2 · 22.1 | %92.5 · %89.7 / %0.0 / %10.3 (3168) · %9.5 · 7.9 |
| Darboğaz: Daire | %23.0 | %23.2 | %21.2 |
| Darboğaz: Üçgen | %25.5 | %26.1 | %25.1 |
| Darboğaz: Kare | %23.7 | %26.1 | %25.9 |
| Darboğaz: Artı | %27.7 | %24.7 | %27.8 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %48.0 | %49.5 | %43.1 |
| Skorun elektrikten gelen payı | %0.7 | %17.7 | %16.9 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.7 | %12.9 | %13.1 |
| Erken çöküş | %0.6 | %0.7 | %2.9 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %67.1; deste r² = 0.01; şans r² = 0.02; beceri ×3.51.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %21.2 / Üçgen %25.1 / Kare %25.9 / Artı %27.8 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×3.51 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %55.7 (ham: tamam %49.1, düşen %27.6, sonda açık %23.3; 11847 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %59.8 (ham: tamam %50.7, düşen %10.6, sonda açık %38.7; 902 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %24.3 (ham: tamam %21.7, düşen %36.3, sonda açık %42.0; 1878 görev; ayrıca 306 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.5 (ham: tamam %89.7, düşen %0.0, sonda açık %10.3; 3168 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (29/6684) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %2.9 | ≤ %2.0 | UYARI |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×5.28 (211 karo) | ≤ ×3.00 | KALDI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.49 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.50 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.1 | ≤ %15.0 | GEÇTİ |

## gorev-30

Değişiklik: gorevOlasilik=30. Bot başına 1000 oyun, tohum 1000–1999. Süre 14.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 22.3 (5.6) | 54.3 (24.1) | 91.7 (45.7) |
| Skor %10 / ortanca / %90 | 15 / 22 / 29 | 29 / 49 / 87 | 42 / 84 / 153 |
| Skor en düşük–en yüksek | 4–42 | 10–187 | 13–316 |
| Uzunluk ort. (%99 / en çok) | 41.0 (50 / 60) | 70.4 (127 / 149) | 113.8 (245 / 330) |
| Kusursuz oranı | %0.0 | %12.4 | %11.1 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 1.0 | 8.8 / 21.7 | 12.7 / 61.2 |
| 10 karoda doğan görev | 1.79 | 1.83 | 1.99 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.6 · %3.2 / %30.6 / %66.2 (5679) · %2.2 · 11.5 | %46.1 · %38.6 / %27.4 / %34.0 (9041) · %0.5 · 11.5 | %55.0 · %49.5 / %28.4 / %22.1 (15048) · %0.5 · 13.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.2 / %0.7 / %99.1 (422) · %0.0 · 33.0 | %29.5 · %23.2 / %9.5 / %67.3 (652) · %0.0 · 27.6 | %57.5 · %50.2 / %12.6 / %37.2 (1148) · %0.0 · 28.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.1 · %0.1 / %28.0 / %71.9 (1152) · %0.0 · 15.0 | %20.8 · %17.5 / %26.7 / %55.8 (1392) · %0.0 · 20.9 | %25.1 · %22.5 / %37.7 / %39.8 (2393) · %0.0 · 21.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %15.9 · %11.8 / %0.0 / %88.2 (85) · %40.0 · 7.3 | %28.6 · %25.2 / %0.0 / %74.8 (1781) · %9.8 · 23.1 | %93.2 · %90.6 / %0.0 / %9.4 (4049) · %10.2 · 8.4 |
| Darboğaz: Daire | %23.2 | %22.3 | %23.4 |
| Darboğaz: Üçgen | %25.6 | %26.2 | %26.1 |
| Darboğaz: Kare | %23.5 | %26.3 | %24.7 |
| Darboğaz: Artı | %27.7 | %25.2 | %25.9 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %48.0 | %48.9 | %41.9 |
| Skorun elektrikten gelen payı | %0.7 | %18.1 | %17.5 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.7 | %13.1 | %13.4 |
| Erken çöküş | %0.6 | %1.2 | %4.2 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %67.1; deste r² = 0.01; şans r² = 0.03; beceri ×4.12.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.4 / Üçgen %26.1 / Kare %24.7 / Artı %25.9 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×4.12 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %55.0 (ham: tamam %49.5, düşen %28.4, sonda açık %22.1; 15048 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %57.5 (ham: tamam %50.2, düşen %12.6, sonda açık %37.2; 1148 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %25.1 (ham: tamam %22.5, düşen %37.7, sonda açık %39.8; 2393 görev; ayrıca 407 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.2 (ham: tamam %90.6, düşen %0.0, sonda açık %9.4; 4049 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (38/8562) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %4.2 | ≤ %2.0 | UYARI |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×6.13 (245 karo) | ≤ ×3.00 | KALDI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.63 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.50 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.4 | ≤ %15.0 | GEÇTİ |

## gorev-azalma-70

Açık görev başına olasılık daha hızlı düşer (aynı anda az görev).

Değişiklik: gorevAzalma=70. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.1 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 22.1 (5.5) | 41.7 (15.7) | 55.4 (23.3) |
| Skor %10 / ortanca / %90 | 15 / 22 / 29 | 25 / 38 / 63 | 30 / 51 / 86 |
| Skor en düşük–en yüksek | 4–42 | 8–126 | 15–181 |
| Uzunluk ort. (%99 / en çok) | 40.6 (45 / 60) | 57.7 (96 / 121) | 74.9 (138 / 178) |
| Kusursuz oranı | %0.0 | %11.0 | %10.8 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 6.3 / 11.4 | 8.1 / 26.9 |
| 10 karoda doğan görev | 1.08 | 1.17 | 1.33 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.8 · %3.4 / %30.4 / %66.2 (3384) · %2.6 · 10.9 | %48.8 · %39.8 / %26.1 / %34.0 (4713) · %0.5 · 10.4 | %58.8 · %50.3 / %25.1 / %24.6 (6592) · %0.4 · 10.1 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %0.8 / %98.8 (260) · %0.0 · 33.0 | %24.4 · %18.9 / %10.6 / %70.6 (350) · %0.0 · 19.7 | %64.7 · %50.4 / %6.7 / %42.9 (506) · %0.0 · 20.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %30.2 / %69.8 (682) · %0.0 · 0.0 | %20.3 · %16.0 / %25.8 / %58.2 (752) · %0.0 · 18.0 | %23.4 · %20.0 / %34.4 / %45.7 (1082) · %0.0 · 16.8 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %13.2 · %9.8 / %0.0 / %90.2 (51) · %40.0 · 10.4 | %28.1 · %22.7 / %0.0 / %77.3 (938) · %10.3 · 19.2 | %93.5 · %90.0 / %0.0 / %10.0 (1760) · %11.4 · 6.3 |
| Darboğaz: Daire | %23.0 | %23.1 | %20.4 |
| Darboğaz: Üçgen | %25.4 | %26.8 | %26.2 |
| Darboğaz: Kare | %23.6 | %24.1 | %25.8 |
| Darboğaz: Artı | %28.0 | %26.0 | %27.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %48.1 | %51.3 | %47.6 |
| Skorun elektrikten gelen payı | %0.7 | %16.6 | %15.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.7 | %12.4 | %12.7 |
| Erken çöküş | %0.6 | %1.0 | %2.3 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %67.1; deste r² = 0.03; şans r² = 0.05; beceri ×2.51.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %20.4 / Üçgen %26.2 / Kare %25.8 / Artı %27.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.51 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.8 (ham: tamam %50.3, düşen %25.1, sonda açık %24.6; 6592 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %64.7 (ham: tamam %50.4, düşen %6.7, sonda açık %42.9; 506 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %23.4 (ham: tamam %20.0, düşen %34.4, sonda açık %45.7; 1082 görev; ayrıca 175 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.5 (ham: tamam %90.0, düşen %0.0, sonda açık %10.0; 1760 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (14/3786) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %2.3 | ≤ %2.0 | UYARI |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.45 (138 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.09 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.42 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.7 | ≤ %15.0 | GEÇTİ |

## gorev-azalma-95

Değişiklik: gorevAzalma=95. Bot başına 1000 oyun, tohum 1000–1999. Süre 11.6 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 22.2 (5.6) | 51.1 (24.2) | 77.7 (43.5) |
| Skor %10 / ortanca / %90 | 15 / 22 / 29 | 27 / 45 / 85 | 34 / 67 / 137 |
| Skor en düşük–en yüksek | 4–42 | 10–206 | 13–333 |
| Uzunluk ort. (%99 / en çok) | 40.8 (50 / 60) | 67.2 (133 / 178) | 98.9 (244 / 312) |
| Kusursuz oranı | %0.0 | %12.1 | %11.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.8 | 8.2 / 19.1 | 10.9 / 48.1 |
| 10 karoda doğan görev | 1.64 | 1.78 | 1.88 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.2 · %2.7 / %29.1 / %68.2 (5215) · %2.8 · 11.3 | %45.4 · %36.4 / %26.4 / %37.2 (8531) · %0.6 · 11.5 | %54.6 · %47.4 / %27.1 / %25.5 (12508) · %0.5 · 13.2 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.3 / %0.8 / %98.9 (377) · %0.0 · 33.0 | %26.6 · %20.0 / %9.9 / %70.0 (594) · %0.0 · 26.4 | %55.7 · %45.1 / %10.9 / %44.0 (946) · %0.0 · 26.5 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.3 · %0.2 / %26.7 / %73.1 (1044) · %0.0 · 9.0 | %20.0 · %16.3 / %26.7 / %57.0 (1288) · %0.0 · 19.7 | %24.1 · %20.9 / %36.0 / %43.1 (1990) · %0.0 · 19.8 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %13.3 · %9.4 / %0.0 / %90.6 (64) · %33.3 · 10.2 | %28.7 · %24.5 / %0.0 / %75.5 (1559) · %9.4 · 23.6 | %93.0 · %89.8 / %0.0 / %10.2 (3160) · %10.2 · 8.3 |
| Darboğaz: Daire | %23.0 | %22.7 | %22.0 |
| Darboğaz: Üçgen | %25.5 | %26.2 | %25.1 |
| Darboğaz: Kare | %23.7 | %25.8 | %25.4 |
| Darboğaz: Artı | %27.8 | %25.5 | %27.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %48.0 | %49.6 | %43.9 |
| Skorun elektrikten gelen payı | %0.7 | %17.7 | %16.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.7 | %12.9 | %13.4 |
| Erken çöküş | %0.6 | %0.9 | %3.6 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %67.1; deste r² = 0.01; şans r² = 0.02; beceri ×3.51.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %22.0 / Üçgen %25.1 / Kare %25.4 / Artı %27.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×3.51 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %54.6 (ham: tamam %47.4, düşen %27.1, sonda açık %25.5; 12508 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %55.7 (ham: tamam %45.1, düşen %10.9, sonda açık %44.0; 946 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %24.1 (ham: tamam %20.9, düşen %36.0, sonda açık %43.1; 1990 görev; ayrıca 352 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.0 (ham: tamam %89.8, düşen %0.0, sonda açık %10.2; 3160 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (30/6772) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %3.6 | ≤ %2.0 | UYARI |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×6.10 (244 karo) | ≤ ×3.00 | KALDI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.56 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.56 | ≤ 0.35 | KALDI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.4 | ≤ %15.0 | GEÇTİ |

## buyutme-taban-3

Değişiklik: buyutmeTaban=3. Bot başına 1000 oyun, tohum 1000–1999. Süre 9.5 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 22.3 (5.6) | 48.1 (20.7) | 68.6 (33.0) |
| Skor %10 / ortanca / %90 | 15 / 22 / 29 | 27 / 43 / 76 | 33 / 62 / 112 |
| Skor en düşük–en yüksek | 4–42 | 10–177 | 13–240 |
| Uzunluk ort. (%99 / en çok) | 41.0 (50 / 60) | 63.9 (113 / 145) | 89.3 (176 / 272) |
| Kusursuz oranı | %0.0 | %11.7 | %10.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 1.0 | 7.5 / 16.4 | 9.8 / 39.6 |
| 10 karoda doğan görev | 1.35 | 1.45 | 1.60 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %6.0 · %4.2 / %29.7 / %66.1 (4263) · %2.3 · 10.8 | %50.5 · %41.6 / %25.1 / %33.3 (6472) · %0.9 · 10.0 | %59.4 · %51.4 / %25.2 / %23.5 (9497) · %1.2 · 10.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.3 / %0.9 / %98.8 (320) · %0.0 · 33.0 | %28.0 · %20.9 / %10.4 / %68.7 (473) · %0.0 · 24.3 | %59.9 · %49.2 / %9.6 / %41.2 (708) · %0.0 · 24.0 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.2 · %0.1 / %28.2 / %71.7 (852) · %0.0 · 15.0 | %20.3 · %16.4 / %27.0 / %56.6 (1000) · %0.0 · 19.2 | %25.2 · %22.2 / %36.2 / %41.6 (1502) · %0.0 · 19.0 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %20.4 · %13.9 / %0.0 / %86.1 (79) · %18.2 · 15.5 | %29.8 · %25.2 / %0.0 / %74.8 (1328) · %12.8 · 21.3 | %92.8 · %89.9 / %0.0 / %10.1 (2622) · %11.3 · 6.8 |
| Darboğaz: Daire | %23.1 | %22.8 | %21.8 |
| Darboğaz: Üçgen | %25.3 | %26.5 | %26.0 |
| Darboğaz: Kare | %23.6 | %25.5 | %26.1 |
| Darboğaz: Artı | %28.0 | %25.2 | %26.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %48.0 | %49.7 | %45.3 |
| Skorun elektrikten gelen payı | %0.7 | %17.8 | %16.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.7 | %12.7 | %13.0 |
| Erken çöküş | %0.5 | %1.0 | %3.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %67.1; deste r² = 0.02; şans r² = 0.04; beceri ×3.08.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %21.8 / Üçgen %26.0 / Kare %26.1 / Artı %26.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×3.08 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.4 (ham: tamam %51.4, düşen %25.2, sonda açık %23.5; 9497 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %59.9 (ham: tamam %49.2, düşen %9.6, sonda açık %41.2; 708 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %25.2 (ham: tamam %22.2, düşen %36.2, sonda açık %41.6; 1502 görev; ayrıca 266 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.8 (ham: tamam %89.9, düşen %0.0, sonda açık %10.1; 2622 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %1.0 (58/5560) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %3.0 | ≤ %2.0 | UYARI |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×4.40 (176 karo) | ≤ ×3.00 | KALDI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.31 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.48 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |

## buyutme-taban-5

Değişiklik: buyutmeTaban=5. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.1 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 22.0 (5.5) | 43.8 (17.6) | 61.4 (29.6) |
| Skor %10 / ortanca / %90 | 15 / 22 / 29 | 26 / 40 / 68 | 31 / 54 / 102 |
| Skor en düşük–en yüksek | 4–40 | 8–137 | 11–235 |
| Uzunluk ort. (%99 / en çok) | 40.5 (45 / 55) | 59.8 (106 / 118) | 81.0 (163 / 229) |
| Kusursuz oranı | %0.0 | %11.3 | %10.8 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.7 / 13.1 | 8.8 / 32.2 |
| 10 karoda doğan görev | 1.34 | 1.43 | 1.56 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.5 · %2.4 / %29.9 / %67.6 (4224) · %1.0 · 11.8 | %43.9 · %35.2 / %27.3 / %37.5 (6072) · %0.4 · 11.8 | %55.3 · %47.0 / %26.7 / %26.3 (8526) · %0.4 · 12.1 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.3 / %0.9 / %98.7 (318) · %0.0 · 33.0 | %26.3 · %20.0 / %9.8 / %70.3 (441) · %0.0 · 21.7 | %60.9 · %48.1 / %8.7 / %43.2 (621) · %0.0 · 21.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.2 · %0.1 / %27.9 / %72.0 (842) · %0.0 · 15.0 | %19.5 · %15.4 / %26.5 / %58.1 (959) · %0.0 · 18.3 | %23.5 · %20.4 / %35.1 / %44.6 (1378) · %0.0 · 17.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %10.3 · %7.0 / %0.0 / %93.0 (43) · %33.3 · 15.3 | %27.6 · %22.3 / %0.0 / %77.7 (1062) · %14.8 · 19.5 | %92.6 · %88.5 / %0.0 / %11.5 (2092) · %10.7 · 6.7 |
| Darboğaz: Daire | %23.0 | %23.1 | %22.9 |
| Darboğaz: Üçgen | %25.4 | %26.5 | %25.4 |
| Darboğaz: Kare | %24.0 | %25.3 | %23.8 |
| Darboğaz: Artı | %27.6 | %25.0 | %27.9 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %48.2 | %50.8 | %46.4 |
| Skorun elektrikten gelen payı | %0.7 | %17.0 | %15.7 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.7 | %12.6 | %12.8 |
| Erken çöküş | %0.6 | %1.0 | %2.2 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %67.1; deste r² = 0.02; şans r² = 0.02; beceri ×2.79.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %22.9 / Üçgen %25.4 / Kare %23.8 / Artı %27.9 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.79 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %55.3 (ham: tamam %47.0, düşen %26.7, sonda açık %26.3; 8526 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %60.9 (ham: tamam %48.1, düşen %8.7, sonda açık %43.2; 621 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %23.5 (ham: tamam %20.4, düşen %35.1, sonda açık %44.6; 1378 görev; ayrıca 239 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.6 (ham: tamam %88.5, düşen %0.0, sonda açık %11.5; 2092 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.3 (16/4586) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %2.2 | ≤ %2.0 | UYARI |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×4.08 (163 karo) | ≤ ×3.00 | KALDI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.30 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.48 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.8 | ≤ %15.0 | GEÇTİ |

## buyutme-adim-15

Değişiklik: buyutmeAdim=15. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 22.1 (5.5) | 44.6 (18.1) | 61.6 (28.7) |
| Skor %10 / ortanca / %90 | 15 / 22 / 29 | 26 / 40 / 70 | 31 / 55 / 100 |
| Skor en düşük–en yüksek | 4–40 | 8–137 | 11–209 |
| Uzunluk ort. (%99 / en çok) | 40.7 (50 / 55) | 60.6 (106 / 125) | 81.3 (159 / 204) |
| Kusursuz oranı | %0.0 | %11.3 | %10.8 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 6.9 / 13.7 | 8.8 / 32.6 |
| 10 karoda doğan görev | 1.34 | 1.43 | 1.57 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.3 · %3.0 / %29.9 / %67.1 (4236) · %1.6 · 11.4 | %45.0 · %36.2 / %26.6 / %37.2 (6172) · %0.4 · 11.3 | %55.1 · %46.7 / %26.5 / %26.8 (8576) · %0.3 · 11.8 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.3 / %0.9 / %98.7 (318) · %0.0 · 33.0 | %26.9 · %20.4 / %9.9 / %69.7 (445) · %0.0 · 22.3 | %61.8 · %48.3 / %8.2 / %43.5 (635) · %0.0 · 22.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.2 · %0.1 / %28.1 / %71.8 (844) · %0.0 · 15.0 | %20.1 · %16.1 / %26.5 / %57.4 (965) · %0.0 · 18.9 | %25.3 · %21.9 / %35.7 / %42.4 (1391) · %0.0 · 18.5 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %10.8 · %7.4 / %0.0 / %92.6 (54) · %25.0 · 13.0 | %28.7 · %23.7 / %0.0 / %76.3 (1103) · %13.4 · 19.8 | %92.8 · %88.5 / %0.0 / %11.5 (2138) · %10.7 · 6.6 |
| Darboğaz: Daire | %22.9 | %23.3 | %22.4 |
| Darboğaz: Üçgen | %25.4 | %27.0 | %25.9 |
| Darboğaz: Kare | %23.9 | %24.8 | %24.6 |
| Darboğaz: Artı | %27.8 | %24.9 | %27.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %48.1 | %50.6 | %46.4 |
| Skorun elektrikten gelen payı | %0.7 | %17.2 | %15.8 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.7 | %12.6 | %12.8 |
| Erken çöküş | %0.6 | %0.9 | %2.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %67.1; deste r² = 0.03; şans r² = 0.04; beceri ×2.79.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %22.4 / Üçgen %25.9 / Kare %24.6 / Artı %27.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.79 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %55.1 (ham: tamam %46.7, düşen %26.5, sonda açık %26.8; 8576 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %61.8 (ham: tamam %48.3, düşen %8.2, sonda açık %43.5; 635 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %25.3 (ham: tamam %21.9, düşen %35.7, sonda açık %42.4; 1391 görev; ayrıca 230 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.8 (ham: tamam %88.5, düşen %0.0, sonda açık %11.5; 2138 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.3 (14/4619) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %2.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.98 (159 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.30 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.47 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.8 | ≤ %15.0 | GEÇTİ |

## buyutme-adim-40

Değişiklik: buyutmeAdim=40. Bot başına 1000 oyun, tohum 1000–1999. Süre 9.1 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 22.1 (5.5) | 46.4 (19.6) | 66.8 (32.9) |
| Skor %10 / ortanca / %90 | 15 / 22 / 29 | 27 / 42 / 74 | 32 / 59 / 110 |
| Skor en düşük–en yüksek | 4–42 | 10–177 | 13–248 |
| Uzunluk ort. (%99 / en çok) | 40.7 (50 / 60) | 62.3 (112 / 142) | 87.1 (178 / 231) |
| Kusursuz oranı | %0.0 | %11.5 | %10.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 7.2 / 15.1 | 9.5 / 37.6 |
| 10 karoda doğan görev | 1.34 | 1.44 | 1.59 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.5 · %3.1 / %29.9 / %67.0 (4241) · %2.3 · 11.2 | %48.1 · %39.3 / %26.0 / %34.7 (6332) · %0.7 · 10.6 | %58.6 · %50.5 / %25.4 / %24.0 (9224) · %0.8 · 10.9 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.3 / %0.9 / %98.7 (318) · %0.0 · 33.0 | %26.7 · %20.3 / %10.0 / %69.7 (458) · %0.0 · 22.7 | %61.4 · %50.1 / %9.8 / %40.1 (684) · %0.0 · 23.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.2 · %0.1 / %28.0 / %71.8 (845) · %0.0 · 15.0 | %20.2 · %16.2 / %27.0 / %56.9 (983) · %0.0 · 18.8 | %24.7 · %21.4 / %35.1 / %43.6 (1466) · %0.0 · 18.7 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %15.0 · %10.2 / %0.0 / %89.8 (59) · %33.3 · 10.2 | %28.5 · %23.6 / %0.0 / %76.4 (1225) · %12.1 · 21.0 | %92.9 · %89.6 / %0.0 / %10.4 (2460) · %10.0 · 6.8 |
| Darboğaz: Daire | %23.0 | %22.8 | %21.6 |
| Darboğaz: Üçgen | %25.5 | %27.0 | %26.7 |
| Darboğaz: Kare | %23.7 | %25.2 | %24.3 |
| Darboğaz: Artı | %27.8 | %25.0 | %27.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %48.0 | %50.2 | %45.5 |
| Skorun elektrikten gelen payı | %0.7 | %17.4 | %16.2 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.7 | %12.7 | %13.0 |
| Erken çöküş | %0.6 | %1.0 | %2.5 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %67.1; deste r² = 0.01; şans r² = 0.03; beceri ×3.02.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %21.6 / Üçgen %26.7 / Kare %24.3 / Artı %27.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×3.02 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.6 (ham: tamam %50.5, düşen %25.4, sonda açık %24.0; 9224 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %61.4 (ham: tamam %50.1, düşen %9.8, sonda açık %40.1; 684 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %24.7 (ham: tamam %21.4, düşen %35.1, sonda açık %43.6; 1466 görev; ayrıca 246 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.9 (ham: tamam %89.6, düşen %0.0, sonda açık %10.4; 2460 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (38/5318) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %2.5 | ≤ %2.0 | UYARI |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×4.45 (178 karo) | ≤ ×3.00 | KALDI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.31 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.49 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |

## odul-3

Değişiklik: gorevOdul=3. Bot başına 1000 oyun, tohum 1000–1999. Süre 5.4 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 21.9 (5.5) | 37.4 (12.2) | 43.4 (14.1) |
| Skor %10 / ortanca / %90 | 15 / 22 / 29 | 24 / 35 / 53 | 27 / 42 / 62 |
| Skor en düşük–en yüksek | 4–40 | 9–92 | 12–101 |
| Uzunluk ort. (%99 / en çok) | 40.4 (46 / 52) | 53.3 (74 / 88) | 61.9 (97 / 117) |
| Kusursuz oranı | %0.0 | %10.5 | %9.8 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.4 | 5.6 / 7.7 | 6.1 / 15.8 |
| 10 karoda doğan görev | 1.34 | 1.49 | 1.67 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.6 · %3.1 / %29.9 / %67.0 (4213) · %2.3 · 11.2 | %48.7 · %38.1 / %25.2 / %36.7 (5597) · %0.6 · 9.8 | %59.3 · %47.9 / %23.7 / %28.4 (6936) · %0.6 · 9.1 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.3 / %0.9 / %98.7 (317) · %0.0 · 33.0 | %25.8 · %18.5 / %10.2 / %71.2 (410) · %0.0 · 19.3 | %66.0 · %49.1 / %6.2 / %44.7 (503) · %0.0 · 17.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.2 · %0.1 / %28.1 / %71.8 (836) · %0.0 · 15.0 | %20.2 · %15.4 / %25.0 / %59.6 (889) · %0.0 · 17.1 | %22.7 · %17.9 / %29.4 / %52.7 (1145) · %0.0 · 14.9 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %16.7 · %10.2 / %0.0 / %89.8 (59) · %33.3 · 10.2 | %27.7 · %20.6 / %0.0 / %79.4 (1041) · %14.0 · 15.4 | %92.8 · %85.3 / %0.0 / %14.7 (1763) · %11.0 · 5.6 |
| Darboğaz: Daire | %22.6 | %23.4 | %21.2 |
| Darboğaz: Üçgen | %25.4 | %25.9 | %27.3 |
| Darboğaz: Kare | %24.0 | %24.5 | %24.7 |
| Darboğaz: Artı | %27.9 | %26.2 | %26.9 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %48.2 | %52.9 | %49.3 |
| Skorun elektrikten gelen payı | %0.7 | %16.2 | %13.9 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.7 | %12.2 | %12.1 |
| Erken çöküş | %0.6 | %0.5 | %0.5 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %67.1; deste r² = 0.09; şans r² = 0.11; beceri ×1.98.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %21.2 / Üçgen %27.3 / Kare %24.7 / Artı %26.9 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.98 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.11 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.3 (ham: tamam %47.9, düşen %23.7, sonda açık %28.4; 6936 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %66.0 (ham: tamam %49.1, düşen %6.2, sonda açık %44.7; 503 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %22.7 (ham: tamam %17.9, düşen %29.4, sonda açık %52.7; 1145 görev; ayrıca 175 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.8 (ham: tamam %85.3, düşen %0.0, sonda açık %14.7; 1763 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (20/3775) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.5 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.43 (97 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.39 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.33 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.1 | ≤ %15.0 | GEÇTİ |

## odul-4

Değişiklik: gorevOdul=4. Bot başına 1000 oyun, tohum 1000–1999. Süre 6.7 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 22.0 (5.5) | 41.3 (15.1) | 52.6 (20.9) |
| Skor %10 / ortanca / %90 | 15 / 22 / 29 | 25 / 38 / 62 | 29 / 49 / 81 |
| Skor en düşük–en yüksek | 4–42 | 10–117 | 12–147 |
| Uzunluk ort. (%99 / en çok) | 40.6 (48 / 56) | 57.2 (94 / 110) | 72.1 (128 / 159) |
| Kusursuz oranı | %0.0 | %11.0 | %10.3 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 6.3 / 11.0 | 7.4 / 24.7 |
| 10 karoda doğan görev | 1.34 | 1.47 | 1.63 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.6 · %3.1 / %30.0 / %66.9 (4228) · %2.3 · 11.2 | %48.0 · %38.1 / %25.5 / %36.4 (5943) · %0.6 · 10.3 | %58.3 · %49.0 / %24.9 / %26.1 (7840) · %0.6 · 10.2 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.3 / %0.9 / %98.7 (318) · %0.0 · 33.0 | %25.6 · %18.9 / %9.9 / %71.2 (434) · %0.0 · 20.6 | %63.5 · %48.9 / %7.3 / %43.8 (587) · %0.0 · 20.2 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.2 · %0.1 / %28.2 / %71.7 (841) · %0.0 · 15.0 | %20.2 · %15.6 / %25.5 / %59.0 (938) · %0.0 · 17.6 | %24.0 · %20.1 / %31.6 / %48.3 (1287) · %0.0 · 16.6 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %15.8 · %10.2 / %0.0 / %89.8 (59) · %33.3 · 10.2 | %28.8 · %22.7 / %0.0 / %77.3 (1110) · %13.1 · 18.5 | %92.6 · %86.8 / %0.0 / %13.2 (2046) · %10.7 · 6.1 |
| Darboğaz: Daire | %23.0 | %22.4 | %22.0 |
| Darboğaz: Üçgen | %25.5 | %26.0 | %25.4 |
| Darboğaz: Kare | %23.9 | %25.5 | %25.3 |
| Darboğaz: Artı | %27.6 | %26.1 | %27.2 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %48.1 | %51.4 | %47.7 |
| Skorun elektrikten gelen payı | %0.7 | %16.7 | %14.8 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.7 | %12.4 | %12.5 |
| Erken çöküş | %0.6 | %1.0 | %1.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %67.1; deste r² = 0.04; şans r² = 0.05; beceri ×2.39.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %22.0 / Üçgen %25.4 / Kare %25.3 / Artı %27.2 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.39 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.3 (ham: tamam %49.0, düşen %24.9, sonda açık %26.1; 7840 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %63.5 (ham: tamam %48.9, düşen %7.3, sonda açık %43.8; 587 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %24.0 (ham: tamam %20.1, düşen %31.6, sonda açık %48.3; 1287 görev; ayrıca 200 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.6 (ham: tamam %86.8, düşen %0.0, sonda açık %13.2; 2046 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (24/4391) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %1.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.20 (128 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.35 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.40 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.5 | ≤ %15.0 | GEÇTİ |

## odul-6

Değişiklik: gorevOdul=6. Bot başına 1000 oyun, tohum 1000–1999. Süre 11.6 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 22.2 (5.6) | 50.5 (23.1) | 80.3 (43.4) |
| Skor %10 / ortanca / %90 | 15 / 22 / 29 | 28 / 45 / 84 | 34 / 70 / 139 |
| Skor en düşük–en yüksek | 4–44 | 11–175 | 14–264 |
| Uzunluk ort. (%99 / en çok) | 40.9 (52 / 64) | 66.8 (129 / 173) | 101.4 (223 / 273) |
| Kusursuz oranı | %0.0 | %12.0 | %11.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.9 | 8.0 / 18.7 | 11.7 / 49.7 |
| 10 karoda doğan görev | 1.34 | 1.41 | 1.52 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.6 · %3.1 / %29.8 / %67.0 (4257) · %2.2 · 11.6 | %46.2 · %38.1 / %26.8 / %35.1 (6660) · %0.6 · 11.3 | %56.2 · %49.5 / %27.4 / %23.0 (10350) · %0.7 · 12.9 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.3 / %0.9 / %98.7 (319) · %0.0 · 33.0 | %26.3 · %20.2 / %10.0 / %69.8 (490) · %0.0 · 24.3 | %59.3 · %49.5 / %10.8 / %39.7 (771) · %0.0 · 25.6 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.2 · %0.1 / %28.2 / %71.7 (849) · %0.0 · 15.0 | %19.7 · %16.1 / %27.4 / %56.4 (1024) · %0.0 · 19.1 | %24.4 · %21.3 / %35.1 / %43.6 (1624) · %0.0 · 20.8 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.6 · %10.2 / %0.0 / %89.8 (59) · %33.3 · 10.2 | %29.5 · %25.8 / %0.0 / %74.2 (1249) · %10.9 · 23.2 | %92.6 · %90.3 / %0.0 / %9.7 (2696) · %10.0 · 7.5 |
| Darboğaz: Daire | %22.8 | %23.1 | %24.2 |
| Darboğaz: Üçgen | %25.5 | %26.8 | %23.9 |
| Darboğaz: Kare | %23.8 | %25.5 | %24.6 |
| Darboğaz: Artı | %27.9 | %24.7 | %27.4 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %48.1 | %49.7 | %43.8 |
| Skorun elektrikten gelen payı | %0.7 | %17.7 | %17.0 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.7 | %12.9 | %13.3 |
| Erken çöküş | %0.6 | %1.1 | %4.8 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %67.1; deste r² = 0.01; şans r² = 0.02; beceri ×3.62.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.2 / Üçgen %23.9 / Kare %24.6 / Artı %27.4 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×3.62 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %56.2 (ham: tamam %49.5, düşen %27.4, sonda açık %23.0; 10350 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %59.3 (ham: tamam %49.5, düşen %10.8, sonda açık %39.7; 771 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %24.4 (ham: tamam %21.3, düşen %35.1, sonda açık %43.6; 1624 görev; ayrıca 288 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.6 (ham: tamam %90.3, düşen %0.0, sonda açık %9.7; 2696 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (36/5855) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %4.8 | ≤ %2.0 | UYARI |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×5.58 (223 karo) | ≤ ×3.00 | KALDI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.26 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.54 | ≤ 0.35 | KALDI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.3 | ≤ %15.0 | GEÇTİ |

## hat-gorev-1

Değişiklik: hatGorevTaban=1. Bot başına 1000 oyun, tohum 1000–1999. Süre 9.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 22.2 (5.6) | 46.6 (19.3) | 66.4 (32.2) |
| Skor %10 / ortanca / %90 | 15 / 22 / 29 | 27 / 42 / 74 | 32 / 59 / 109 |
| Skor en düşük–en yüksek | 4–42 | 10–137 | 13–250 |
| Uzunluk ort. (%99 / en çok) | 40.8 (50 / 60) | 62.6 (113 / 127) | 86.8 (174 / 267) |
| Kusursuz oranı | %0.0 | %11.5 | %11.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.8 | 7.2 / 15.4 | 9.6 / 37.2 |
| 10 karoda doğan görev | 1.34 | 1.44 | 1.59 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.5 · %3.1 / %29.9 / %67.0 (4244) · %2.3 · 11.2 | %46.9 · %38.1 / %26.3 / %35.7 (6357) · %0.7 · 10.9 | %57.0 · %49.1 / %26.2 / %24.7 (9198) · %0.6 · 11.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %6.6 · %4.1 / %0.6 / %95.3 (318) · %0.0 · 7.5 | %53.8 · %41.9 / %5.0 / %53.1 (456) · %0.0 · 16.5 | %78.7 · %66.0 / %6.3 / %27.7 (683) · %0.0 · 13.1 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.2 · %0.1 / %28.0 / %71.8 (845) · %0.0 · 15.0 | %20.0 · %16.3 / %27.3 / %56.5 (983) · %0.0 · 18.7 | %24.6 · %21.3 / %34.7 / %44.0 (1462) · %0.0 · 19.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.9 · %10.1 / %0.0 / %89.9 (69) · %42.9 · 8.7 | %29.4 · %24.4 / %0.0 / %75.6 (1248) · %14.1 · 20.6 | %92.5 · %89.0 / %0.0 / %11.0 (2432) · %11.2 · 6.9 |
| Darboğaz: Daire | %22.7 | %22.6 | %22.5 |
| Darboğaz: Üçgen | %25.7 | %27.0 | %24.3 |
| Darboğaz: Kare | %23.7 | %25.3 | %26.1 |
| Darboğaz: Artı | %27.8 | %25.1 | %27.2 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %48.0 | %50.2 | %45.4 |
| Skorun elektrikten gelen payı | %0.7 | %17.4 | %16.0 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.7 | %12.7 | %13.1 |
| Erken çöküş | %0.6 | %1.0 | %2.5 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %67.1; deste r² = 0.02; şans r² = 0.04; beceri ×2.99.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %22.5 / Üçgen %24.3 / Kare %26.1 / Artı %27.2 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.99 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %57.0 (ham: tamam %49.1, düşen %26.2, sonda açık %24.7; 9198 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %78.7 (ham: tamam %66.0, düşen %6.3, sonda açık %27.7; 683 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %24.6 (ham: tamam %21.3, düşen %34.7, sonda açık %44.0; 1462 görev; ayrıca 243 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.5 (ham: tamam %89.0, düşen %0.0, sonda açık %11.0; 2432 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (27/5275) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %2.5 | ≤ %2.0 | UYARI |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×4.35 (174 karo) | ≤ ×3.00 | KALDI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.31 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.49 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.1 | ≤ %15.0 | GEÇTİ |

## hat-gorev-3

Değişiklik: hatGorevTaban=3. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.6 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 22.1 (5.5) | 45.3 (18.6) | 63.4 (29.8) |
| Skor %10 / ortanca / %90 | 15 / 22 / 29 | 27 / 41 / 70 | 31 / 57 / 103 |
| Skor en düşük–en yüksek | 4–42 | 10–132 | 13–211 |
| Uzunluk ort. (%99 / en çok) | 40.7 (50 / 60) | 61.2 (110 / 125) | 83.3 (161 / 229) |
| Kusursuz oranı | %0.0 | %11.4 | %10.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 7.0 / 14.2 | 9.1 / 34.3 |
| 10 karoda doğan görev | 1.34 | 1.44 | 1.57 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.5 · %3.1 / %29.9 / %67.0 (4241) · %2.3 · 11.2 | %47.1 · %38.1 / %26.1 / %35.8 (6233) · %0.7 · 10.7 | %57.3 · %49.1 / %26.0 / %24.9 (8828) · %0.7 · 11.2 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %0.9 / %99.1 (318) · %0.0 · 0.0 | %12.0 · %9.2 / %12.1 / %78.7 (447) · %0.0 · 29.6 | %41.2 · %33.1 / %11.5 / %55.4 (652) · %0.0 · 32.5 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.2 · %0.1 / %28.0 / %71.8 (845) · %0.0 · 15.0 | %20.3 · %16.3 / %26.7 / %57.0 (972) · %0.0 · 18.8 | %25.0 · %21.8 / %33.7 / %44.5 (1388) · %0.0 · 18.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %15.0 · %10.3 / %0.0 / %89.7 (58) · %33.3 · 10.2 | %28.7 · %23.5 / %0.0 / %76.5 (1151) · %11.4 · 20.9 | %93.7 · %90.0 / %0.0 / %10.0 (2226) · %10.1 · 6.6 |
| Darboğaz: Daire | %22.9 | %22.4 | %22.2 |
| Darboğaz: Üçgen | %25.5 | %26.9 | %25.4 |
| Darboğaz: Kare | %23.8 | %25.3 | %25.6 |
| Darboğaz: Artı | %27.8 | %25.4 | %26.9 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %48.0 | %50.4 | %45.8 |
| Skorun elektrikten gelen payı | %0.7 | %17.2 | %16.0 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.7 | %12.6 | %12.9 |
| Erken çöküş | %0.6 | %1.2 | %2.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %67.1; deste r² = 0.02; şans r² = 0.03; beceri ×2.87.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %22.2 / Üçgen %25.4 / Kare %25.6 / Artı %26.9 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.87 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %57.3 (ham: tamam %49.1, düşen %26.0, sonda açık %24.9; 8828 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %41.2 (ham: tamam %33.1, düşen %11.5, sonda açık %55.4; 652 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %25.0 (ham: tamam %21.8, düşen %33.7, sonda açık %44.5; 1388 görev; ayrıca 235 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.7 (ham: tamam %90.0, düşen %0.0, sonda açık %10.0; 2226 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (30/4853) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %2.1 | ≤ %2.0 | UYARI |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×4.03 (161 karo) | ≤ ×3.00 | KALDI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.30 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.47 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |

## hat-gorev-adim-25

Değişiklik: hatGorevAdim=25. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.7 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 22.1 (5.5) | 45.5 (18.7) | 64.0 (30.0) |
| Skor %10 / ortanca / %90 | 15 / 22 / 29 | 27 / 41 / 71 | 31 / 57 / 105 |
| Skor en düşük–en yüksek | 4–42 | 10–137 | 13–211 |
| Uzunluk ort. (%99 / en çok) | 40.7 (50 / 60) | 61.5 (112 / 125) | 84.3 (165 / 229) |
| Kusursuz oranı | %0.0 | %11.4 | %10.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 7.0 / 14.5 | 9.2 / 35.1 |
| 10 karoda doğan görev | 1.34 | 1.44 | 1.58 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.5 · %3.1 / %29.9 / %67.0 (4241) · %2.3 · 11.2 | %47.0 · %38.1 / %26.2 / %35.8 (6265) · %0.7 · 10.7 | %57.3 · %49.1 / %26.1 / %24.9 (8927) · %0.7 · 11.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.3 / %0.9 / %98.7 (318) · %0.0 · 33.0 | %23.1 · %17.7 / %10.2 / %72.1 (451) · %0.0 · 22.1 | %52.7 · %42.5 / %9.5 / %48.0 (661) · %0.0 · 25.1 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.2 · %0.1 / %28.0 / %71.8 (845) · %0.0 · 15.0 | %20.3 · %16.3 / %26.9 / %56.8 (975) · %0.0 · 18.8 | %24.6 · %21.5 / %34.3 / %44.3 (1401) · %0.0 · 18.8 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %15.0 · %10.2 / %0.0 / %89.8 (59) · %33.3 · 10.2 | %28.5 · %23.7 / %0.0 / %76.3 (1168) · %12.6 · 20.5 | %93.2 · %89.9 / %0.0 / %10.1 (2286) · %10.5 · 6.7 |
| Darboğaz: Daire | %23.0 | %22.8 | %21.9 |
| Darboğaz: Üçgen | %25.5 | %26.7 | %25.5 |
| Darboğaz: Kare | %23.7 | %25.1 | %25.4 |
| Darboğaz: Artı | %27.8 | %25.4 | %27.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %48.0 | %50.3 | %45.8 |
| Skorun elektrikten gelen payı | %0.7 | %17.2 | %16.0 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.7 | %12.6 | %12.9 |
| Erken çöküş | %0.6 | %1.1 | %2.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %67.1; deste r² = 0.02; şans r² = 0.03; beceri ×2.89.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %21.9 / Üçgen %25.5 / Kare %25.4 / Artı %27.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.89 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %57.3 (ham: tamam %49.1, düşen %26.1, sonda açık %24.9; 8927 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %52.7 (ham: tamam %42.5, düşen %9.5, sonda açık %48.0; 661 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %24.6 (ham: tamam %21.5, düşen %34.3, sonda açık %44.3; 1401 görev; ayrıca 240 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.2 (ham: tamam %89.9, düşen %0.0, sonda açık %10.1; 2286 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (30/4962) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %2.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×4.13 (165 karo) | ≤ ×3.00 | KALDI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.30 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.47 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |

## enerji-gorev-0

Değişiklik: enerjiGorev=0. Bot başına 1000 oyun, tohum 1000–1999. Süre 10.4 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 22.2 (5.6) | 47.5 (19.5) | 72.5 (36.2) |
| Skor %10 / ortanca / %90 | 15 / 22 / 30 | 27 / 44 / 75 | 34 / 65 / 121 |
| Skor en düşük–en yüksek | 4–42 | 10–137 | 13–287 |
| Uzunluk ort. (%99 / en çok) | 40.9 (50 / 60) | 63.8 (115 / 146) | 93.7 (190 / 247) |
| Kusursuz oranı | %0.0 | %11.7 | %10.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.9 | 7.5 / 16.3 | 10.2 / 43.5 |
| 10 karoda doğan görev | 1.35 | 1.47 | 1.62 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.7 · %3.2 / %29.6 / %67.2 (5109) · %2.5 · 11.0 | %46.3 · %37.5 / %26.2 / %36.3 (7505) · %0.7 · 11.0 | %56.6 · %49.3 / %26.4 / %24.3 (11488) · %0.6 · 12.2 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.3 / %0.9 / %98.7 (319) · %0.0 · 33.0 | %27.5 · %21.1 / %10.7 / %68.2 (459) · %0.0 · 23.8 | %57.4 · %48.6 / %11.0 / %40.5 (739) · %0.0 · 25.1 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %15.1 · %10.8 / %0.0 / %89.2 (74) · %37.5 · 8.5 | %28.7 · %24.3 / %0.0 / %75.7 (1406) · %11.7 · 20.8 | %93.3 · %90.1 / %0.0 / %9.9 (2980) · %10.2 · 7.7 |
| Darboğaz: Daire | %23.1 | %22.9 | %22.4 |
| Darboğaz: Üçgen | %25.6 | %26.5 | %24.8 |
| Darboğaz: Kare | %23.8 | %25.2 | %26.6 |
| Darboğaz: Artı | %27.5 | %25.5 | %26.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %48.0 | %50.4 | %44.3 |
| Skorun elektrikten gelen payı | %0.7 | %17.6 | %15.9 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.7 | %12.8 | %13.3 |
| Erken çöküş | %0.6 | %1.0 | %3.6 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %67.1; deste r² = 0.01; şans r² = 0.02; beceri ×3.26.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %22.4 / Üçgen %24.8 / Kare %26.6 / Artı %26.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×3.26 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %56.6 (ham: tamam %49.3, düşen %26.4, sonda açık %24.3; 11488 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %57.4 (ham: tamam %48.6, düşen %11.0, sonda açık %40.5; 739 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.3 (ham: tamam %90.1, düşen %0.0, sonda açık %9.9; 2980 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (36/6018) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %3.6 | ≤ %2.0 | UYARI |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×4.75 (190 karo) | ≤ ×3.00 | KALDI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.30 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.50 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.3 | ≤ %15.0 | GEÇTİ |

## enerji-gorev-40

Değişiklik: enerjiGorev=40. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.7 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 22.0 (5.5) | 43.3 (17.7) | 58.1 (27.1) |
| Skor %10 / ortanca / %90 | 15 / 22 / 29 | 25 / 40 / 68 | 29 / 52 / 95 |
| Skor en düşük–en yüksek | 4–40 | 10–126 | 13–169 |
| Uzunluk ort. (%99 / en çok) | 40.5 (45 / 55) | 59.3 (102 / 122) | 77.3 (153 / 203) |
| Kusursuz oranı | %0.0 | %11.2 | %11.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.6 / 12.7 | 8.5 / 28.8 |
| 10 karoda doğan görev | 1.34 | 1.42 | 1.53 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.2 · %2.9 / %30.4 / %66.7 (3417) · %1.0 · 11.7 | %47.6 · %38.2 / %26.2 / %35.7 (5127) · %0.6 · 10.5 | %57.0 · %48.3 / %26.7 / %24.9 (6888) · %0.6 · 10.7 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.3 / %1.0 / %98.7 (315) · %0.0 · 33.0 | %25.3 · %18.9 / %9.8 / %71.2 (438) · %0.0 · 20.9 | %65.9 · %51.9 / %8.4 / %39.7 (592) · %0.0 · 21.1 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.2 · %0.1 / %28.0 / %71.9 (1642) · %0.0 · 15.5 | %18.1 · %14.2 / %26.9 / %58.9 (1882) · %0.0 · 17.6 | %22.7 · %19.1 / %32.6 / %48.2 (2540) · %0.0 · 17.0 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %10.3 · %6.4 / %0.0 / %93.6 (47) · %33.3 · 13.0 | %28.5 · %23.1 / %0.0 / %76.9 (975) · %14.2 · 19.9 | %92.8 · %88.8 / %0.0 / %11.3 (1840) · %11.0 · 6.5 |
| Darboğaz: Daire | %22.9 | %22.8 | %20.9 |
| Darboğaz: Üçgen | %25.5 | %27.2 | %25.9 |
| Darboğaz: Kare | %24.0 | %24.1 | %26.5 |
| Darboğaz: Artı | %27.6 | %25.9 | %26.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %48.1 | %50.9 | %47.0 |
| Skorun elektrikten gelen payı | %0.7 | %16.7 | %15.9 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.7 | %12.6 | %12.6 |
| Erken çöküş | %0.6 | %1.0 | %2.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %67.1; deste r² = 0.04; şans r² = 0.05; beceri ×2.64.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %20.9 / Üçgen %25.9 / Kare %26.5 / Artı %26.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.64 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %57.0 (ham: tamam %48.3, düşen %26.7, sonda açık %24.9; 6888 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %65.9 (ham: tamam %51.9, düşen %8.4, sonda açık %39.7; 592 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %22.7 (ham: tamam %19.1, düşen %32.6, sonda açık %48.2; 2540 görev; ayrıca 481 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.8 (ham: tamam %88.8, düşen %0.0, sonda açık %11.3; 1840 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (19/4123) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %2.1 | ≤ %2.0 | UYARI |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.83 (153 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.30 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.47 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.6 | ≤ %15.0 | GEÇTİ |

## bayrak-25

Değişiklik: bayrak=25. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.6 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 22.1 (5.6) | 45.1 (17.9) | 58.4 (26.1) |
| Skor %10 / ortanca / %90 | 15 / 22 / 29 | 27 / 41 / 71 | 30 / 52 / 95 |
| Skor en düşük–en yüksek | 4–42 | 10–129 | 13–189 |
| Uzunluk ort. (%99 / en çok) | 40.7 (50 / 55) | 61.0 (106 / 126) | 77.9 (145 / 176) |
| Kusursuz oranı | %0.0 | %11.3 | %11.6 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 6.9 / 14.1 | 9.0 / 28.9 |
| 10 karoda doğan görev | 1.34 | 1.39 | 1.48 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.6 · %3.1 / %29.9 / %67.0 (4246) · %2.3 · 11.3 | %47.0 · %37.8 / %26.0 / %36.2 (6418) · %0.7 · 10.7 | %58.6 · %49.6 / %24.4 / %26.1 (8476) · %0.8 · 10.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.3 / %0.9 / %98.8 (321) · %0.0 · 33.0 | %25.8 · %19.5 / %9.6 / %70.9 (467) · %0.0 · 21.8 | %64.2 · %49.7 / %7.7 / %42.6 (620) · %0.0 · 21.2 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.2 · %0.1 / %28.0 / %71.8 (845) · %0.0 · 15.0 | %20.0 · %16.0 / %26.5 / %57.5 (989) · %0.0 · 18.3 | %24.7 · %21.0 / %31.4 / %47.6 (1349) · %0.0 · 20.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %19.0 · %14.3 / %0.0 / %85.7 (28) · %25.0 · 12.0 | %27.3 · %22.5 / %0.0 / %77.5 (605) · %9.6 · 21.9 | %93.4 · %89.4 / %0.0 / %10.6 (1100) · %10.9 · 7.0 |
| Darboğaz: Daire | %23.0 | %22.7 | %22.4 |
| Darboğaz: Üçgen | %25.5 | %26.9 | %24.4 |
| Darboğaz: Kare | %23.7 | %25.0 | %26.4 |
| Darboğaz: Artı | %27.8 | %25.4 | %27.0 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %48.0 | %50.4 | %47.1 |
| Skorun elektrikten gelen payı | %0.7 | %17.2 | %15.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.7 | %12.6 | %12.6 |
| Erken çöküş | %0.6 | %1.1 | %1.4 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %67.1; deste r² = 0.03; şans r² = 0.04; beceri ×2.64.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %22.4 / Üçgen %24.4 / Kare %26.4 / Artı %27.0 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.64 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.6 (ham: tamam %49.6, düşen %24.4, sonda açık %26.1; 8476 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %64.2 (ham: tamam %49.7, düşen %7.7, sonda açık %42.6; 620 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %24.7 (ham: tamam %21.0, düşen %31.4, sonda açık %47.6; 1349 görev; ayrıca 239 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.4 (ham: tamam %89.4, düşen %0.0, sonda açık %10.6; 1100 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (34/4791) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %1.4 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.63 (145 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.34 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.45 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.6 | ≤ %15.0 | GEÇTİ |

## bayrak-75

Değişiklik: bayrak=75. Bot başına 1000 oyun, tohum 1000–1999. Süre 9.9 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 22.1 (5.6) | 46.2 (19.5) | 71.5 (36.4) |
| Skor %10 / ortanca / %90 | 15 / 22 / 29 | 27 / 42 / 73 | 32 / 64 / 124 |
| Skor en düşük–en yüksek | 4–42 | 8–157 | 13–281 |
| Uzunluk ort. (%99 / en çok) | 40.7 (50 / 60) | 62.2 (113 / 133) | 92.6 (193 / 251) |
| Kusursuz oranı | %0.0 | %11.5 | %10.4 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 7.2 / 15.0 | 9.6 / 43.0 |
| 10 karoda doğan görev | 1.35 | 1.50 | 1.66 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.6 · %3.1 / %29.9 / %67.0 (4233) · %2.3 · 11.2 | %47.0 · %38.2 / %26.3 / %35.5 (6088) · %0.6 · 10.7 | %55.9 · %48.7 / %27.5 / %23.9 (9446) · %0.6 · 12.1 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.3 / %0.9 / %98.7 (316) · %0.0 · 33.0 | %27.0 · %20.7 / %10.1 / %69.2 (445) · %0.0 · 23.5 | %60.1 · %50.1 / %9.6 / %40.3 (712) · %0.0 · 24.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.2 · %0.1 / %28.1 / %71.8 (844) · %0.0 · 15.0 | %20.2 · %16.4 / %27.0 / %56.6 (947) · %0.0 · 18.9 | %22.7 · %19.9 / %36.9 / %43.2 (1536) · %0.0 · 17.7 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %13.9 · %10.5 / %0.0 / %89.5 (95) · %20.0 · 12.9 | %28.0 · %23.5 / %0.0 / %76.5 (1823) · %12.6 · 20.4 | %92.9 · %89.8 / %0.0 / %10.2 (3715) · %10.4 · 7.4 |
| Darboğaz: Daire | %23.1 | %22.8 | %22.7 |
| Darboğaz: Üçgen | %25.5 | %27.0 | %24.2 |
| Darboğaz: Kare | %23.6 | %25.3 | %26.3 |
| Darboğaz: Artı | %27.8 | %24.9 | %26.8 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %48.0 | %50.3 | %44.7 |
| Skorun elektrikten gelen payı | %0.7 | %17.2 | %16.1 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.7 | %12.7 | %13.2 |
| Erken çöküş | %0.6 | %1.1 | %3.6 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %67.1; deste r² = 0.02; şans r² = 0.03; beceri ×3.23.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %22.7 / Üçgen %24.2 / Kare %26.3 / Artı %26.8 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×3.23 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %55.9 (ham: tamam %48.7, düşen %27.5, sonda açık %23.9; 9446 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %60.1 (ham: tamam %50.1, düşen %9.6, sonda açık %40.3; 712 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %22.7 (ham: tamam %19.9, düşen %36.9, sonda açık %43.2; 1536 görev; ayrıca 237 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.9 (ham: tamam %89.8, düşen %0.0, sonda açık %10.2; 3715 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (29/5261) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %3.6 | ≤ %2.0 | UYARI |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×4.83 (193 karo) | ≤ ×3.00 | KALDI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.26 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.51 | ≤ 0.35 | KALDI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.2 | ≤ %15.0 | GEÇTİ |

## enerji-150

Değişiklik: enerji=150. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 22.0 (5.5) | 41.3 (15.1) | 59.0 (26.5) |
| Skor %10 / ortanca / %90 | 15 / 22 / 29 | 25 / 38 / 61 | 30 / 53 / 97 |
| Skor en düşük–en yüksek | 4–42 | 11–112 | 14–183 |
| Uzunluk ort. (%99 / en çok) | 40.7 (50 / 60) | 61.6 (103 / 144) | 84.9 (167 / 211) |
| Kusursuz oranı | %0.0 | %11.4 | %10.8 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 7.0 / 14.6 | 9.2 / 35.7 |
| 10 karoda doğan görev | 1.34 | 1.45 | 1.58 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.5 · %3.1 / %29.9 / %67.0 (4241) · %2.3 · 11.2 | %47.5 · %38.5 / %25.7 / %35.8 (6236) · %0.4 · 10.7 | %57.6 · %49.2 / %25.9 / %24.9 (8990) · %0.6 · 11.4 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.3 / %0.9 / %98.7 (318) · %0.0 · 33.0 | %27.7 · %21.1 / %10.0 / %68.8 (459) · %0.0 · 23.7 | %60.6 · %48.7 / %9.7 / %41.6 (671) · %0.0 · 22.5 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.2 · %0.1 / %28.0 / %71.8 (845) · %0.0 · 15.0 | %20.1 · %16.0 / %26.3 / %57.7 (982) · %0.0 · 18.5 | %24.9 · %21.7 / %34.8 / %43.5 (1429) · %0.0 · 18.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %15.0 · %10.2 / %0.0 / %89.8 (59) · %33.3 · 10.2 | %25.5 · %20.9 / %0.0 / %79.1 (1243) · %13.5 · 19.3 | %92.1 · %89.0 / %0.0 / %11.0 (2341) · %10.3 · 6.9 |
| Darboğaz: Daire | %23.0 | %23.1 | %22.8 |
| Darboğaz: Üçgen | %25.3 | %26.6 | %25.5 |
| Darboğaz: Kare | %23.9 | %24.6 | %24.4 |
| Darboğaz: Artı | %27.8 | %25.7 | %27.2 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %48.0 | %45.4 | %41.5 |
| Skorun elektrikten gelen payı | %0.2 | %10.6 | %9.5 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.7 | %12.6 | %12.8 |
| Erken çöküş | %0.6 | %0.8 | %2.4 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %67.1; deste r² = 0.02; şans r² = 0.03; beceri ×2.68.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %22.8 / Üçgen %25.5 / Kare %24.4 / Artı %27.2 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.68 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %57.6 (ham: tamam %49.2, düşen %25.9, sonda açık %24.9; 8990 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %60.6 (ham: tamam %48.7, düşen %9.7, sonda açık %41.6; 671 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %24.9 (ham: tamam %21.7, düşen %34.8, sonda açık %43.5; 1429 görev; ayrıca 254 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.1 (ham: tamam %89.0, düşen %0.0, sonda açık %11.0; 2341 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (26/5063) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %2.4 | ≤ %2.0 | UYARI |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×4.18 (167 karo) | ≤ ×3.00 | KALDI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.31 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.45 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.8 | ≤ %15.0 | GEÇTİ |

## enerji-300

Değişiklik: enerji=300. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 22.3 (5.6) | 52.5 (25.5) | 73.1 (37.8) |
| Skor %10 / ortanca / %90 | 15 / 22 / 29 | 28 / 46 / 85 | 33 / 64 / 129 |
| Skor en düşük–en yüksek | 4–42 | 11–191 | 13–258 |
| Uzunluk ort. (%99 / en çok) | 40.7 (50 / 60) | 61.6 (110 / 125) | 84.8 (167 / 203) |
| Kusursuz oranı | %0.0 | %11.4 | %10.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 7.0 / 14.5 | 9.2 / 35.6 |
| 10 karoda doğan görev | 1.34 | 1.44 | 1.58 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.5 · %3.1 / %29.9 / %67.0 (4241) · %2.3 · 11.2 | %46.9 · %38.0 / %26.2 / %35.8 (6269) · %0.7 · 10.7 | %57.4 · %49.1 / %25.9 / %25.0 (8978) · %0.7 · 11.4 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.3 / %0.9 / %98.7 (318) · %0.0 · 33.0 | %26.4 · %20.4 / %10.6 / %69.0 (452) · %0.0 · 22.4 | %61.1 · %50.1 / %9.0 / %40.9 (663) · %0.0 · 22.6 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.2 · %0.1 / %28.0 / %71.8 (845) · %0.0 · 15.0 | %20.1 · %16.2 / %27.1 / %56.7 (975) · %0.0 · 18.3 | %24.9 · %21.7 / %34.1 / %44.2 (1415) · %0.0 · 18.5 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %15.0 · %10.2 / %0.0 / %89.8 (59) · %33.3 · 10.2 | %28.7 · %23.7 / %0.0 / %76.3 (1178) · %13.3 · 20.4 | %92.4 · %88.7 / %0.0 / %11.3 (2324) · %10.5 · 6.7 |
| Darboğaz: Daire | %22.9 | %23.9 | %22.8 |
| Darboğaz: Üçgen | %25.4 | %26.1 | %24.7 |
| Darboğaz: Kare | %23.6 | %25.1 | %25.1 |
| Darboğaz: Artı | %28.1 | %24.9 | %27.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %48.2 | %58.1 | %53.5 |
| Skorun elektrikten gelen payı | %1.2 | %24.8 | %23.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.7 | %12.7 | %12.9 |
| Erken çöküş | %0.6 | %1.5 | %3.3 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %67.1; deste r² = 0.01; şans r² = 0.03; beceri ×3.28.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %22.8 / Üçgen %24.7 / Kare %25.1 / Artı %27.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×3.28 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %57.4 (ham: tamam %49.1, düşen %25.9, sonda açık %25.0; 8978 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %61.1 (ham: tamam %50.1, düşen %9.0, sonda açık %40.9; 663 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %24.9 (ham: tamam %21.7, düşen %34.1, sonda açık %44.2; 1415 görev; ayrıca 242 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.4 (ham: tamam %88.7, düşen %0.0, sonda açık %11.3; 2324 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (30/5049) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %3.3 | ≤ %2.0 | UYARI |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×4.18 (167 karo) | ≤ ×3.00 | KALDI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.30 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.52 | ≤ 0.35 | KALDI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |

## paket-a

Ödül 4 + deste dengesi %50: kartopunu ve erken çöküşü birlikte azaltır.

Değişiklik: desteDengesi=50, gorevOdul=4. Bot başına 1000 oyun, tohum 1000–1999. Süre 6.6 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 26.6 (4.2) | 46.4 (14.9) | 57.4 (20.3) |
| Skor %10 / ortanca / %90 | 21 / 27 / 32 | 31 / 44 / 65 | 36 / 53 / 85 |
| Skor en düşük–en yüksek | 13–46 | 13–133 | 15–153 |
| Uzunluk ort. (%99 / en çok) | 40.5 (48 / 56) | 56.0 (89 / 116) | 70.4 (129 / 158) |
| Kusursuz oranı | %0.0 | %10.3 | %9.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 5.8 / 10.3 | 6.8 / 23.5 |
| 10 karoda doğan görev | 1.34 | 1.47 | 1.62 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.0 · %2.7 / %30.9 / %66.4 (4229) · %0.9 · 11.8 | %46.5 · %36.4 / %26.4 / %37.3 (5789) · %0.4 · 10.7 | %58.5 · %48.6 / %24.4 / %27.0 (7628) · %0.6 · 10.4 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.3 / %0.6 / %99.1 (320) · %0.0 · 33.0 | %25.0 · %17.7 / %6.7 / %75.7 (419) · %0.0 · 21.1 | %60.3 · %47.4 / %10.8 / %41.8 (567) · %0.0 · 19.2 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.7 · %0.5 / %28.4 / %71.1 (841) · %0.0 · 10.5 | %17.5 · %13.4 / %26.7 / %59.9 (943) · %0.0 · 19.2 | %19.7 · %15.8 / %32.1 / %52.0 (1270) · %0.0 · 18.9 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %17.6 · %11.5 / %0.0 / %88.5 (52) · %50.0 · 11.3 | %30.7 · %24.2 / %0.0 / %75.8 (1085) · %12.9 · 17.6 | %93.4 · %87.8 / %0.0 / %12.2 (1944) · %11.2 · 6.2 |
| Darboğaz: Daire | %24.2 | %23.3 | %23.6 |
| Darboğaz: Üçgen | %24.0 | %25.9 | %24.9 |
| Darboğaz: Kare | %24.6 | %26.8 | %25.1 |
| Darboğaz: Artı | %27.3 | %24.0 | %26.6 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %29.1 | %39.5 | %35.9 |
| Skorun elektrikten gelen payı | %0.7 | %15.8 | %13.2 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.9 | %12.5 | %12.6 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %34.7; deste r² = 0.03; şans r² = 0.03; beceri ×2.16.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.6 / Üçgen %24.9 / Kare %25.1 / Artı %26.6 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.16 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.5 (ham: tamam %48.6, düşen %24.4, sonda açık %27.0; 7628 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %60.3 (ham: tamam %47.4, düşen %10.8, sonda açık %41.8; 567 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %19.7 (ham: tamam %15.8, düşen %32.1, sonda açık %52.0; 1270 görev; ayrıca 186 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.4 (ham: tamam %87.8, düşen %0.0, sonda açık %12.2; 1944 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (23/4179) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.23 (129 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.35 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.35 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.6 | ≤ %15.0 | GEÇTİ |

## paket-b

Paket A + deste 45: kısalan oyunu biraz geri uzatır.

Değişiklik: deste=45, desteDengesi=50, gorevOdul=4. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.9 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 53.7 (16.7) | 66.3 (21.9) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 36 / 51 / 75 | 42 / 63 / 97 |
| Skor en düşük–en yüksek | 14–49 | 20–152 | 20–156 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 61) | 63.6 (99 / 134) | 79.7 (139 / 165) |
| Kusursuz oranı | %0.0 | %11.0 | %10.1 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 7.0 / 11.6 | 8.0 / 26.7 |
| 10 karoda doğan görev | 1.30 | 1.43 | 1.59 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4626) · %0.8 · 13.2 | %45.5 · %36.8 / %27.3 / %35.9 (6416) · %0.4 · 11.6 | %57.8 · %49.2 / %25.1 / %25.7 (8460) · %0.6 · 11.1 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (348) · %0.0 · 33.0 | %28.2 · %20.6 / %6.9 / %72.6 (467) · %0.0 · 24.8 | %60.7 · %48.8 / %11.0 / %40.2 (645) · %0.0 · 20.6 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (911) · %0.0 · 10.5 | %17.2 · %13.8 / %28.4 / %57.7 (1020) · %0.0 · 20.1 | %20.6 · %17.1 / %33.7 / %49.1 (1402) · %0.0 · 20.8 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %15.4 · %10.5 / %0.0 / %89.5 (57) · %50.0 · 11.3 | %30.9 · %25.3 / %0.0 / %74.7 (1227) · %12.5 · 19.8 | %93.0 · %88.5 / %0.0 / %11.5 (2200) · %10.6 · 6.5 |
| Darboğaz: Daire | %24.6 | %23.9 | %23.5 |
| Darboğaz: Üçgen | %24.0 | %24.7 | %25.0 |
| Darboğaz: Kare | %24.8 | %27.1 | %25.3 |
| Darboğaz: Artı | %26.7 | %24.3 | %26.2 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.9 | %35.0 |
| Skorun elektrikten gelen payı | %0.8 | %16.6 | %13.9 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %12.9 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.05; şans r² = 0.05; beceri ×2.18.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.5 / Üçgen %25.0 / Kare %25.3 / Artı %26.2 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.18 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %57.8 (ham: tamam %49.2, düşen %25.1, sonda açık %25.7; 8460 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %60.7 (ham: tamam %48.8, düşen %11.0, sonda açık %40.2; 645 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %20.6 (ham: tamam %17.1, düşen %33.7, sonda açık %49.1; 1402 görev; ayrıca 212 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.0 (ham: tamam %88.5, düşen %0.0, sonda açık %11.5; 2200 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (25/4717) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.09 (139 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.32 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.33 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |

## paket-c

Paket A + Şimşek ağırlığı 14 (Enerji görevi için daha çok Şimşek).

Değişiklik: desteDengesi=50, gorevOdul=4, tipAgirlik=0,20,20,20,20,14,6. Bot başına 1000 oyun, tohum 1000–1999. Süre 6.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.6 (4.2) | 47.2 (15.7) | 60.0 (22.6) |
| Skor %10 / ortanca / %90 | 20 / 26 / 31 | 30 / 45 / 67 | 35 / 56 / 90 |
| Skor en düşük–en yüksek | 12–41 | 19–144 | 14–151 |
| Uzunluk ort. (%99 / en çok) | 40.5 (48 / 52) | 56.4 (92 / 115) | 71.1 (130 / 150) |
| Kusursuz oranı | %0.0 | %10.0 | %9.6 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 5.7 / 10.7 | 6.8 / 24.3 |
| 10 karoda doğan görev | 1.34 | 1.48 | 1.63 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.5 · %2.4 / %30.7 / %66.8 (4296) · %1.9 · 11.6 | %46.3 · %36.5 / %26.3 / %37.3 (5990) · %0.6 · 10.5 | %57.5 · %48.0 / %25.6 / %26.5 (7936) · %0.7 · 10.1 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.3 / %0.6 / %99.0 (313) · %0.0 · 33.0 | %28.8 · %20.7 / %7.4 / %71.9 (420) · %0.0 · 20.5 | %63.7 · %50.0 / %10.0 / %40.0 (568) · %0.0 · 20.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %28.5 / %71.2 (780) · %0.0 · 11.7 | %21.1 · %15.8 / %23.5 / %60.6 (808) · %0.0 · 17.5 | %23.1 · %18.6 / %30.2 / %51.2 (1117) · %0.0 · 17.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %19.4 · %15.2 / %0.0 / %84.8 (46) · %42.9 · 10.4 | %31.8 · %25.6 / %0.0 / %74.4 (1115) · %14.4 · 17.6 | %93.6 · %88.9 / %0.0 / %11.1 (2004) · %12.6 · 6.1 |
| Darboğaz: Daire | %24.9 | %24.3 | %25.0 |
| Darboğaz: Üçgen | %23.1 | %25.0 | %26.2 |
| Darboğaz: Kare | %24.1 | %24.3 | %24.7 |
| Darboğaz: Artı | %27.9 | %26.5 | %24.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %29.6 | %40.7 | %36.0 |
| Skorun elektrikten gelen payı | %1.2 | %19.9 | %19.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.7 | %12.4 | %12.4 |
| Erken çöküş | %0.0 | %0.0 | %0.2 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %35.4; deste r² = 0.03; şans r² = 0.04; beceri ×2.35.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.0 / Üçgen %26.2 / Kare %24.7 / Artı %24.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.35 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %57.5 (ham: tamam %48.0, düşen %25.6, sonda açık %26.5; 7936 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %63.7 (ham: tamam %50.0, düşen %10.0, sonda açık %40.0; 568 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %23.1 (ham: tamam %18.6, düşen %30.2, sonda açık %51.2; 1117 görev; ayrıca 242 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.6 (ham: tamam %88.9, düşen %0.0, sonda açık %11.1; 2004 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (25/4298) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.2 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.25 (130 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.35 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.38 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.4 | ≤ %15.0 | GEÇTİ |

## paket-d

Paket C + Enerji görevi olasılığı %10 (zor görev daha seyrek).

Değişiklik: desteDengesi=50, enerjiGorev=10, gorevOdul=4, tipAgirlik=0,20,20,20,20,14,6. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.0 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.6 (4.2) | 47.6 (15.7) | 61.9 (23.4) |
| Skor %10 / ortanca / %90 | 20 / 26 / 31 | 31 / 45 / 68 | 36 / 57 / 94 |
| Skor en düşük–en yüksek | 12–41 | 19–144 | 14–162 |
| Uzunluk ort. (%99 / en çok) | 40.5 (48 / 52) | 56.8 (91 / 119) | 73.2 (137 / 162) |
| Kusursuz oranı | %0.0 | %10.1 | %9.6 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 5.7 / 11.1 | 7.1 / 26.2 |
| 10 karoda doğan görev | 1.34 | 1.49 | 1.66 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.5 · %2.4 / %30.5 / %67.1 (4684) · %2.7 · 11.3 | %46.0 · %36.2 / %26.3 / %37.5 (6431) · %0.6 · 10.7 | %57.1 · %47.7 / %25.7 / %26.6 (8764) · %0.7 · 10.4 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.3 / %0.6 / %99.0 (314) · %0.0 · 33.0 | %28.6 · %20.6 / %7.7 / %71.7 (427) · %0.0 · 20.3 | %63.6 · %50.3 / %9.9 / %39.7 (584) · %0.0 · 20.5 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %28.5 / %71.5 (397) · %0.0 · 0.0 | %19.1 · %14.7 / %23.2 / %62.1 (409) · %0.0 · 18.1 | %24.9 · %20.0 / %28.5 / %51.5 (590) · %0.0 · 18.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %18.4 · %14.6 / %0.0 / %85.4 (48) · %42.9 · 10.4 | %30.5 · %24.4 / %0.0 / %75.6 (1188) · %14.5 · 17.6 | %93.5 · %89.0 / %0.0 / %11.0 (2191) · %12.7 · 6.2 |
| Darboğaz: Daire | %24.8 | %24.4 | %24.8 |
| Darboğaz: Üçgen | %23.0 | %24.9 | %24.4 |
| Darboğaz: Kare | %24.1 | %24.1 | %25.9 |
| Darboğaz: Artı | %28.1 | %26.6 | %25.0 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %29.6 | %40.7 | %35.7 |
| Skorun elektrikten gelen payı | %1.2 | %20.0 | %19.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.7 | %12.4 | %12.5 |
| Erken çöküş | %0.0 | %0.0 | %0.3 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %35.4; deste r² = 0.03; şans r² = 0.04; beceri ×2.42.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.8 / Üçgen %24.4 / Kare %25.9 / Artı %25.0 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.42 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %57.1 (ham: tamam %47.7, düşen %25.7, sonda açık %26.6; 8764 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %63.6 (ham: tamam %50.3, düşen %9.9, sonda açık %39.7; 584 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %24.9 (ham: tamam %20.0, düşen %28.5, sonda açık %51.5; 590 görev; ayrıca 124 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.5 (ham: tamam %89.0, düşen %0.0, sonda açık %11.0; 2191 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (28/4593) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.3 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.43 (137 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.36 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.38 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.5 | ≤ %15.0 | GEÇTİ |

## paket-e

Paket D + deste 45.

Değişiklik: deste=45, desteDengesi=50, enerjiGorev=10, gorevOdul=4, tipAgirlik=0,20,20,20,20,14,6. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.5 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 29.2 (4.6) | 55.7 (17.8) | 71.5 (25.0) |
| Skor %10 / ortanca / %90 | 23 / 29 / 35 | 36 / 53 / 78 | 44 / 68 / 105 |
| Skor en düşük–en yüksek | 13–42 | 21–160 | 19–179 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 57) | 64.5 (102 / 132) | 82.8 (150 / 181) |
| Kusursuz oranı | %0.0 | %10.7 | %10.1 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.9 / 12.6 | 8.3 / 29.4 |
| 10 karoda doğan görev | 1.30 | 1.45 | 1.63 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.2 · %2.3 / %31.8 / %65.9 (5106) · %2.5 · 12.5 | %45.0 · %36.7 / %27.4 / %35.9 (7107) · %0.5 · 11.7 | %56.7 · %48.3 / %26.4 / %25.3 (9711) · %0.7 · 11.2 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (340) · %0.0 · 33.0 | %28.1 · %21.7 / %7.9 / %70.4 (469) · %0.0 · 21.9 | %62.4 · %50.9 / %9.6 / %39.5 (645) · %0.0 · 21.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %29.2 / %70.8 (424) · %0.0 · 0.0 | %19.0 · %15.8 / %25.7 / %58.6 (444) · %0.0 · 18.9 | %26.0 · %21.8 / %29.2 / %49.0 (647) · %0.0 · 19.0 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %17.1 · %13.5 / %0.0 / %86.5 (52) · %42.9 · 10.4 | %33.0 · %27.1 / %0.0 / %72.9 (1335) · %12.7 · 20.4 | %93.7 · %89.6 / %0.0 / %10.4 (2458) · %12.6 · 6.5 |
| Darboğaz: Daire | %26.1 | %24.7 | %25.2 |
| Darboğaz: Üçgen | %23.9 | %23.1 | %23.3 |
| Darboğaz: Kare | %24.1 | %25.1 | %26.9 |
| Darboğaz: Artı | %25.8 | %27.2 | %24.6 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.8 | %39.2 | %34.3 |
| Skorun elektrikten gelen payı | %1.4 | %21.6 | %20.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.2 | %12.8 | %12.8 |
| Erken çöküş | %0.0 | %0.1 | %0.4 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.9; deste r² = 0.04; şans r² = 0.05; beceri ×2.45.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.2 / Üçgen %23.3 / Kare %26.9 / Artı %24.6 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.45 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %56.7 (ham: tamam %48.3, düşen %26.4, sonda açık %25.3; 9711 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %62.4 (ham: tamam %50.9, düşen %9.6, sonda açık %39.5; 645 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %26.0 (ham: tamam %21.8, düşen %29.2, sonda açık %49.0; 647 görev; ayrıca 139 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.7 (ham: tamam %89.6, düşen %0.0, sonda açık %10.4; 2458 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (33/5158) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.4 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.33 (150 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.33 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.35 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.8 | ≤ %15.0 | GEÇTİ |

## paket-f

Ödül 5 kalır, görev azalma %75 + deste dengesi %50 (aynı anda daha az görev).

Değişiklik: desteDengesi=50, gorevAzalma=75. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.3 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 26.7 (4.3) | 47.9 (16.8) | 62.8 (25.0) |
| Skor %10 / ortanca / %90 | 21 / 27 / 32 | 31 / 45 / 68 | 36 / 57 / 97 |
| Skor en düşük–en yüksek | 13–49 | 13–150 | 15–168 |
| Uzunluk ort. (%99 / en çok) | 40.6 (50 / 60) | 57.6 (96 / 131) | 75.7 (145 / 171) |
| Kusursuz oranı | %0.0 | %10.5 | %10.2 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 6.0 / 11.5 | 7.7 / 28.0 |
| 10 karoda doğan görev | 1.15 | 1.24 | 1.40 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.1 · %2.9 / %31.0 / %66.1 (3615) · %1.0 · 11.8 | %46.9 · %37.8 / %26.8 / %35.5 (4993) · %0.3 · 10.9 | %58.3 · %49.7 / %25.6 / %24.7 (7048) · %0.5 · 10.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %0.7 / %98.9 (279) · %0.0 · 33.0 | %26.3 · %19.2 / %7.8 / %73.0 (370) · %0.0 · 21.9 | %61.3 · %49.4 / %11.2 / %39.4 (545) · %0.0 · 20.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.5 / %30.1 / %69.3 (737) · %0.0 · 10.5 | %17.8 · %14.0 / %28.0 / %58.0 (808) · %0.0 · 19.8 | %20.0 · %16.8 / %34.8 / %48.4 (1123) · %0.0 · 18.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %17.1 · %11.5 / %0.0 / %88.5 (52) · %50.0 · 11.3 | %29.3 · %24.8 / %0.0 / %75.2 (963) · %13.8 · 19.5 | %92.6 · %88.7 / %0.0 / %11.3 (1854) · %10.7 · 6.4 |
| Darboğaz: Daire | %24.2 | %23.2 | %24.0 |
| Darboğaz: Üçgen | %24.0 | %25.8 | %24.6 |
| Darboğaz: Kare | %24.8 | %26.2 | %25.2 |
| Darboğaz: Artı | %26.9 | %24.8 | %26.2 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %29.0 | %39.3 | %35.9 |
| Skorun elektrikten gelen payı | %0.7 | %16.0 | %14.1 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.9 | %12.6 | %12.8 |
| Erken çöküş | %0.0 | %0.1 | %0.2 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %34.7; deste r² = 0.02; şans r² = 0.02; beceri ×2.35.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.0 / Üçgen %24.6 / Kare %25.2 / Artı %26.2 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.35 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.3 (ham: tamam %49.7, düşen %25.6, sonda açık %24.7; 7048 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %61.3 (ham: tamam %49.4, düşen %11.2, sonda açık %39.4; 545 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %20.0 (ham: tamam %16.8, düşen %34.8, sonda açık %48.4; 1123 görev; ayrıca 184 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.6 (ham: tamam %88.7, düşen %0.0, sonda açık %11.3; 1854 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (19/3958) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.2 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.63 (145 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.15 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.40 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.8 | ≤ %15.0 | GEÇTİ |

## paket-g

Paket B + bayrak %25 (kolay bayrak ödülü daha seyrek).

Değişiklik: bayrak=25, deste=45, desteDengesi=50, gorevOdul=4. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.4 sn.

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

## paket-h

Ödül 5 kalır; deste 45, deste dengesi %50, bayrak %25.

Değişiklik: bayrak=25, deste=45, desteDengesi=50. Bot başına 1000 oyun, tohum 1000–1999. Süre 9.1 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.5 (4.7) | 57.6 (19.9) | 71.9 (26.6) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 54 / 83 | 43 / 67 / 110 |
| Skor en düşük–en yüksek | 14–50 | 20–172 | 20–213 |
| Uzunluk ort. (%99 / en çok) | 45.7 (55 / 60) | 67.3 (110 / 136) | 85.3 (157 / 188) |
| Kusursuz oranı | %0.0 | %11.4 | %11.3 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 7.7 / 14.6 | 9.6 / 30.7 |
| 10 karoda doğan görev | 1.30 | 1.35 | 1.46 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4640) · %0.8 · 13.3 | %44.7 · %36.3 / %27.3 / %36.4 (6904) · %0.4 · 11.8 | %57.8 · %49.5 / %24.9 / %25.5 (9040) · %0.7 · 11.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (351) · %0.0 · 33.0 | %26.8 · %20.1 / %7.4 / %72.5 (502) · %0.0 · 26.0 | %61.0 · %48.9 / %10.4 / %40.7 (700) · %0.0 · 22.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.1 (913) · %0.0 · 10.5 | %17.8 · %14.5 / %28.3 / %57.3 (1086) · %0.0 · 21.7 | %18.9 · %16.2 / %34.1 / %49.6 (1465) · %0.0 · 18.7 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %13.6 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.6 · %26.4 / %0.0 / %73.6 (624) · %13.9 · 20.6 | %92.5 · %88.8 / %0.0 / %11.2 (1208) · %11.3 · 7.0 |
| Darboğaz: Daire | %24.4 | %24.2 | %25.2 |
| Darboğaz: Üçgen | %24.4 | %24.3 | %23.4 |
| Darboğaz: Kare | %24.8 | %26.6 | %25.3 |
| Darboğaz: Artı | %26.4 | %24.9 | %26.1 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.1 | %38.2 | %35.4 |
| Skorun elektrikten gelen payı | %0.7 | %17.1 | %14.5 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %13.1 | %13.2 |
| Erken çöküş | %0.0 | %0.1 | %0.2 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.02; şans r² = 0.03; beceri ×2.35.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.2 / Üçgen %23.4 / Kare %25.3 / Artı %26.1 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.35 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %57.8 (ham: tamam %49.5, düşen %24.9, sonda açık %25.5; 9040 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %61.0 (ham: tamam %48.9, düşen %10.4, sonda açık %40.7; 700 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %18.9 (ham: tamam %16.2, düşen %34.1, sonda açık %49.6; 1465 görev; ayrıca 252 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.5 (ham: tamam %88.8, düşen %0.0, sonda açık %11.2; 1208 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (30/5058) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.2 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.49 (157 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.31 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.37 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.2 | ≤ %15.0 | GEÇTİ |

## paket-i

Paket H + Enerji görevi %10, Şimşek ağırlığı 14.

Değişiklik: bayrak=25, deste=45, desteDengesi=50, enerjiGorev=10, tipAgirlik=0,20,20,20,20,14,6. Bot başına 1000 oyun, tohum 1000–1999. Süre 9.5 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 29.3 (4.7) | 60.2 (20.9) | 77.6 (29.8) |
| Skor %10 / ortanca / %90 | 23 / 29 / 35 | 37 / 57 / 87 | 45 / 72 / 119 |
| Skor en düşük–en yüksek | 13–44 | 22–166 | 19–194 |
| Uzunluk ort. (%99 / en çok) | 45.6 (55 / 55) | 68.8 (113 / 147) | 88.3 (162 / 209) |
| Kusursuz oranı | %0.0 | %11.2 | %11.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 7.7 / 16.1 | 9.7 / 33.5 |
| 10 karoda doğan görev | 1.30 | 1.37 | 1.47 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.3 · %2.4 / %31.7 / %65.9 (5123) · %2.5 · 12.7 | %44.6 · %36.7 / %27.5 / %35.8 (7690) · %0.6 · 12.3 | %56.1 · %48.6 / %25.7 / %25.7 (10295) · %0.6 · 11.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (343) · %0.0 · 33.0 | %27.2 · %21.5 / %9.1 / %69.4 (517) · %0.0 · 23.2 | %61.9 · %52.0 / %8.0 / %39.9 (686) · %0.0 · 23.1 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %29.1 / %70.9 (426) · %0.0 · 0.0 | %18.6 · %15.5 / %26.9 / %57.6 (483) · %0.0 · 18.5 | %27.3 · %23.3 / %31.8 / %44.8 (660) · %0.0 · 19.8 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %16.7 · %13.3 / %0.0 / %86.7 (30) · %25.0 · 10.5 | %34.5 · %29.3 / %0.0 / %70.7 (709) · %13.9 · 21.3 | %92.9 · %89.1 / %0.0 / %10.9 (1328) · %11.3 · 6.9 |
| Darboğaz: Daire | %25.7 | %25.8 | %26.8 |
| Darboğaz: Üçgen | %24.2 | %22.4 | %24.4 |
| Darboğaz: Kare | %24.1 | %25.7 | %25.1 |
| Darboğaz: Artı | %26.0 | %26.2 | %23.8 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.8 | %38.4 | %34.0 |
| Skorun elektrikten gelen payı | %1.4 | %22.1 | %21.1 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.2 | %13.1 | %13.3 |
| Erken çöküş | %0.0 | %0.1 | %0.5 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.9; deste r² = 0.03; şans r² = 0.04; beceri ×2.65.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %26.8 / Üçgen %24.4 / Kare %25.1 / Artı %23.8 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.65 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %56.1 (ham: tamam %48.6, düşen %25.7, sonda açık %25.7; 10295 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %61.9 (ham: tamam %52.0, düşen %8.0, sonda açık %39.9; 686 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %27.3 (ham: tamam %23.3, düşen %31.8, sonda açık %44.8; 660 görev; ayrıca 167 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.9 (ham: tamam %89.1, düşen %0.0, sonda açık %10.9; 1328 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (29/5518) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.5 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.60 (162 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.32 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.38 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.3 | ≤ %15.0 | GEÇTİ |

## Ölçülerin tanımı

- **Skor:** oyun sonunda dört ihtiyacın en düşüğü. **Uzunluk:** konan karo.
- **Beceri ×:** ana bot / Rastgele ortalama skor. Yerleştirme kararının ne kadar önemli olduğu.
- **Şans r²:** aynı tohumla (aynı desteyle) oynayan Rastgele ve ana botun skorları arasındaki korelasyonun karesi. 1'e yakınsa sonucu deste belirliyor, oyuncu değil.
- **Deste r²:** başlangıç destesinde en az bulunan ihtiyacın kenar sayısı ile ana bot skoru arasındaki r².
- **Görev başarısı:** tamamlanan / (tamamlanan + düşen + oyun sonunda en az 20 hamledir açık olan); B Büyütme, H Hat, E Enerji, Bay bayrak. Oyun sonunda yeni doğmuş, süresi yetmemiş görev sayılmaz (konsey). Ham oranlar senaryo ayrıntısında. Enerjili gruba konan Enerji görevi kural gereği Büyütme'ye döner ve Büyütme sayılır; sayısı Enerji denetiminde ayrıca yazılır.
- **Anında:** görevin haritaya çıktığı hamlede tamamlanması (bedava ödül).
- **Erken çöküş:** skoru o botun ortancasının %40'ından düşük oyun. **Kaçak uzama:** %99 dilim oyun uzunluğunun desteye oranı.
- **Sınır:** botlar alta göndermeyi yalnızca karo hiçbir yere konamıyorsa kullanır (pratikte hiç); alta gönderme hakkının etkisi bu yüzden ölçülemez. Planlayıcı bütün seçenekleri koyup geri alarak tek hamle ileri bakar.
