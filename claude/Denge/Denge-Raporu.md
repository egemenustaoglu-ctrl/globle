# Denge laboratuvarı raporu

Tarih: 2026-11-17. Senaryo dosyası: `claude/Denge/Senaryolar.ini`. 53 senaryo, 159000 bot oyunu, 409 sn. Kural sürümü 4.

Ana bot: Planlayıcı (görev ve kusursuzu önceden gören iyi oyuncu); Rastgele alt sınır, Uyumcu orta. Bütün botlar ve senaryolar aynı tohumlarla oynar (eşli karşılaştırma). Denetimlerin eşikleri `BalanceTargets` içinde; tanımlar raporun sonunda.

## Özet

| Senaryo | Değişiklik | Skor (ana) | Δ taban | Rastgele | Beceri × | Şans r² | Uzunluk | Görev başarısı B/H/E/Bay | Darboğaz en az–en çok | Geçti/Uyarı/Kaldı |
|---|---|---|---|---|---|---|---|---|---|---|
| taban | — | 61.5 | — | 30.4 | 2.02 | 0.05 | 74.9 | 59/61/19/92 | %23.8–%27.4 | 12/2/0 |
| eski-taban | bayrak=50, deste=40, desteDengesi=0, gorevOdul=5 | 64.4 | +2.8 | 22.1 | 2.91 | 0.03 | 84.9 | 57/61/25/92 | %22.2–%27.4 | 10/3/1 |
| deste-30 | deste=30 | 38.0 | -23.5 | 19.3 | 1.97 | 0.06 | 48.9 | 62/63/18/93 | %24.2–%25.7 | 10/4/0 |
| deste-50 | deste=50 | 70.2 | +8.6 | 34.2 | 2.05 | 0.04 | 83.7 | 58/61/19/92 | %23.8–%26.6 | 12/2/0 |
| deste-60 | deste=60 | 86.9 | +25.4 | 41.7 | 2.08 | 0.06 | 100.4 | 57/59/21/92 | %24.2–%25.9 | 12/2/0 |
| deste-dengesi-0 | desteDengesi=0 | 57.1 | -4.5 | 25.4 | 2.25 | 0.07 | 76.7 | 59/63/24/93 | %23.1–%27.1 | 11/3/0 |
| deste-dengesi-100 | desteDengesi=100 | 63.4 | +1.9 | 31.8 | 2.00 | 0.05 | 74.6 | 58/62/21/93 | %23.0–%26.7 | 12/2/0 |
| tek-tip-agir | tipSayisiAgirlik=10,65,17,6,2 | 57.6 | -4.0 | 28.0 | 2.05 | 0.05 | 79.3 | 64/57/17/91 | %23.1–%27.3 | 12/2/0 |
| cok-tip-agir | tipSayisiAgirlik=5,35,35,18,7 | 75.3 | +13.7 | 35.2 | 2.14 | 0.04 | 71.9 | 50/71/29/95 | %22.8–%26.4 | 11/3/0 |
| notr-az | tipSayisiAgirlik=4,52,30,11,3 | 70.8 | +9.3 | 33.0 | 2.15 | 0.05 | 77.5 | 59/68/22/93 | %23.4–%26.4 | 12/2/0 |
| simsek-az | tipAgirlik=0,22,22,22,22,6,6 | 60.1 | -1.4 | 31.9 | 1.88 | 0.05 | 74.3 | 59/63/14/93 | %23.8–%27.3 | 12/1/1 |
| simsek-cok | tipAgirlik=0,19,19,19,19,18,6 | 66.9 | +5.3 | 28.0 | 2.39 | 0.05 | 77.1 | 59/62/30/93 | %23.7–%25.7 | 12/2/0 |
| hat-yok | tipAgirlik=0,21,21,21,21,10,0 | 80.3 | +18.7 | 33.1 | 2.43 | 0.03 | 84.1 | 64/—/27/100 | %24.4–%25.3 | 10/2/1 |
| hat-az | tipAgirlik=0,21,21,21,21,10,3 | 66.6 | +5.0 | 31.6 | 2.11 | 0.05 | 76.1 | 60/46/22/94 | %23.8–%26.0 | 12/2/0 |
| hat-cok | tipAgirlik=0,20,20,20,20,10,12 | 57.2 | -4.4 | 28.2 | 2.02 | 0.06 | 75.3 | 56/78/20/91 | %23.4–%26.8 | 11/3/0 |
| hat-kenar-1-2 | hatKenarEnCok=2 | 64.0 | +2.5 | 30.7 | 2.08 | 0.04 | 76.5 | 60/44/21/97 | %23.1–%26.6 | 12/1/1 |
| hat-kenar-2-4 | hatKenarEnAz=2, hatKenarEnCok=4 | 58.6 | -2.9 | 30.2 | 1.94 | 0.07 | 72.4 | 58/82/18/81 | %23.6–%26.8 | 12/2/0 |
| bolunme-0 | bolunme=0 | 63.7 | +2.1 | 30.7 | 2.08 | 0.03 | 76.4 | 60/61/21/94 | %23.4–%27.7 | 12/2/0 |
| bolunme-30 | bolunme=30 | 60.5 | -1.0 | 30.4 | 1.99 | 0.04 | 72.9 | 55/62/20/94 | %23.9–%25.9 | 12/2/0 |
| gorev-10 | gorevOlasilik=10 | 50.4 | -11.1 | 30.2 | 1.67 | 0.08 | 61.8 | 59/62/23/94 | %23.5–%27.6 | 12/2/0 |
| gorev-15 | gorevOlasilik=15 | 55.8 | -5.7 | 30.3 | 1.84 | 0.07 | 68.5 | 60/63/20/93 | %22.4–%27.3 | 12/2/0 |
| gorev-25 | gorevOlasilik=25 | 67.9 | +6.4 | 30.5 | 2.23 | 0.04 | 81.6 | 58/60/19/91 | %23.9–%26.5 | 11/3/0 |
| gorev-30 | gorevOlasilik=30 | 75.0 | +13.5 | 30.5 | 2.46 | 0.03 | 89.0 | 57/60/21/92 | %24.0–%25.8 | 11/3/0 |
| gorev-azalma-70 | gorevAzalma=70 | 57.1 | -4.4 | 30.4 | 1.88 | 0.07 | 69.8 | 60/62/19/93 | %22.4–%27.3 | 12/2/0 |
| gorev-azalma-95 | gorevAzalma=95 | 67.8 | +6.2 | 30.4 | 2.23 | 0.04 | 81.5 | 57/59/20/91 | %23.1–%26.3 | 11/3/0 |
| buyutme-taban-3 | buyutmeTaban=3 | 63.8 | +2.3 | 30.5 | 2.09 | 0.04 | 77.3 | 61/60/19/92 | %23.1–%26.5 | 12/2/0 |
| buyutme-taban-5 | buyutmeTaban=5 | 59.9 | -1.7 | 30.3 | 1.98 | 0.05 | 72.6 | 56/63/19/91 | %23.3–%27.3 | 12/2/0 |
| buyutme-adim-15 | buyutmeAdim=15 | 60.2 | -1.4 | 30.4 | 1.98 | 0.06 | 73.3 | 56/63/20/92 | %23.0–%28.2 | 12/2/0 |
| buyutme-adim-40 | buyutmeAdim=40 | 62.6 | +1.1 | 30.4 | 2.06 | 0.04 | 75.9 | 59/61/20/93 | %24.3–%26.2 | 12/2/0 |
| odul-3 | gorevOdul=3 | 53.3 | -8.2 | 30.3 | 1.76 | 0.09 | 66.4 | 59/63/18/92 | %23.9–%27.7 | 12/2/0 |
| odul-5 | gorevOdul=5 | 71.9 | +10.3 | 30.5 | 2.35 | 0.03 | 85.3 | 58/61/19/93 | %23.4–%26.1 | 10/4/0 |
| odul-6 | gorevOdul=6 | 84.7 | +23.2 | 30.6 | 2.77 | 0.01 | 97.8 | 57/58/20/92 | %24.3–%25.8 | 10/3/1 |
| hat-gorev-1 | hatGorevTaban=1 | 62.8 | +1.2 | 30.5 | 2.06 | 0.05 | 76.1 | 59/81/19/91 | %22.9–%27.3 | 12/2/0 |
| hat-gorev-3 | hatGorevTaban=3 | 61.0 | -0.5 | 30.4 | 2.01 | 0.05 | 74.2 | 59/42/19/93 | %24.0–%27.1 | 12/2/0 |
| hat-gorev-adim-25 | hatGorevAdim=25 | 61.3 | -0.2 | 30.4 | 2.02 | 0.05 | 74.7 | 58/54/19/92 | %23.9–%27.3 | 12/2/0 |
| enerji-gorev-0 | enerjiGorev=0 | 65.7 | +4.2 | 30.5 | 2.16 | 0.04 | 79.5 | 58/59/—/91 | %23.9–%25.7 | 12/1/0 |
| enerji-gorev-40 | enerjiGorev=40 | 59.1 | -2.5 | 30.3 | 1.95 | 0.05 | 71.2 | 59/64/20/90 | %23.2–%26.2 | 12/2/0 |
| bayrak-50 | bayrak=50 | 66.3 | +4.7 | 30.4 | 2.18 | 0.05 | 79.7 | 58/61/21/93 | %23.5–%26.2 | 11/3/0 |
| bayrak-75 | bayrak=75 | 71.4 | +9.9 | 30.4 | 2.35 | 0.03 | 85.3 | 57/61/19/93 | %24.2–%26.1 | 10/4/0 |
| enerji-150 | enerji=150 | 58.1 | -3.5 | 30.3 | 1.92 | 0.05 | 75.2 | 59/63/20/92 | %23.7–%26.3 | 12/2/0 |
| enerji-300 | enerji=300 | 67.7 | +6.2 | 30.6 | 2.22 | 0.03 | 74.9 | 59/61/19/92 | %23.5–%28.0 | 11/3/0 |
| enerji-yumusak | enerjiKosul=1 | 65.6 | +4.1 | 30.4 | 2.16 | 0.03 | 79.3 | 59/60/62/91 | %23.7–%26.8 | 13/1/0 |
| enerji-odul-8 | enerjiOdul=8 | 63.1 | +1.5 | 30.4 | 2.07 | 0.05 | 76.3 | 58/61/19/92 | %23.5–%27.9 | 12/2/0 |
| enerji-yumusak-odul-3 | enerjiKosul=1, enerjiOdul=3 | 64.4 | +2.8 | 30.4 | 2.12 | 0.03 | 78.1 | 59/61/62/91 | %23.4–%26.8 | 13/1/0 |
| bayrak-odul-2 | bayrakOdul=2 | 58.5 | -3.0 | 30.4 | 1.92 | 0.06 | 71.7 | 59/62/18/92 | %23.8–%27.1 | 12/2/0 |
| bayrak-odul-2-olasilik-50 | bayrak=50, bayrakOdul=2 | 59.9 | -1.6 | 30.4 | 1.97 | 0.06 | 73.2 | 59/62/20/93 | %23.8–%25.9 | 12/2/0 |
| bayrak-odul-1-olasilik-50 | bayrak=50, bayrakOdul=1 | 57.3 | -4.3 | 30.4 | 1.88 | 0.07 | 70.4 | 59/62/20/92 | %23.5–%26.9 | 12/2/0 |
| odul-azalma-30 | odulAzalmaAdim=30 | 55.4 | -6.1 | 30.4 | 1.82 | 0.10 | 68.6 | 59/63/18/92 | %24.0–%27.5 | 12/2/0 |
| odul-azalma-20 | odulAzalmaAdim=20 | 52.6 | -8.9 | 30.3 | 1.73 | 0.11 | 65.4 | 59/63/18/93 | %24.2–%26.7 | 12/2/0 |
| odul-5-azalma-25 | gorevOdul=5, odulAzalmaAdim=25 | 60.8 | -0.7 | 30.5 | 2.00 | 0.07 | 74.2 | 59/62/19/92 | %24.1–%26.6 | 12/2/0 |
| kural-paketi-1 | bayrakOdul=2, enerjiKosul=1 | 62.2 | +0.7 | 30.4 | 2.05 | 0.04 | 75.8 | 59/60/63/91 | %23.3–%26.6 | 13/1/0 |
| kural-paketi-2 | bayrak=50, bayrakOdul=2, enerjiKosul=1, enerjiOdul=3 | 61.8 | +0.3 | 30.4 | 2.03 | 0.05 | 75.6 | 58/61/60/92 | %24.0–%26.6 | 13/1/0 |
| kural-paketi-3 | bayrakOdul=2, enerjiKosul=1, gorevOdul=5, odulAzalmaAdim=25 | 61.5 | -0.1 | 30.5 | 2.02 | 0.06 | 75.1 | 59/60/63/91 | %23.7–%26.6 | 13/1/0 |

## taban

Bugünkü ayarlar (kural sürümü 4, Paket G): deste 45, deste dengesi %50, görev %20 (×0,85), büyütme tabanı 4 (+1/25), ödül 4, bayrak %25, hat görevi tabanı 2 (+1/40), enerji %200.

Değişiklik: —. Bot başına 1000 oyun, tohum 1000–1999. Süre 9.2 sn.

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

## eski-taban

Paket G öncesi (kural sürümü 3): deste 40, deste dengesi yok, ödül 5, bayrak %50.

Değişiklik: bayrak=50, deste=40, desteDengesi=0, gorevOdul=5. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.7 sn.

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

Değişiklik: deste=30. Bot başına 1000 oyun, tohum 1000–1999. Süre 4.0 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 19.3 (3.7) | 31.5 (10.8) | 38.0 (15.0) |
| Skor %10 / ortanca / %90 | 15 / 19 / 24 | 20 / 30 / 45 | 23 / 35 / 56 |
| Skor en düşük–en yüksek | 8–37 | 11–99 | 11–149 |
| Uzunluk ort. (%99 / en çok) | 30.4 (34 / 38) | 40.6 (68 / 91) | 48.9 (93 / 132) |
| Kusursuz oranı | %0.0 | %8.4 | %9.1 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.4 | 3.4 / 7.2 | 4.4 / 14.4 |
| 10 karoda doğan görev | 1.40 | 1.49 | 1.58 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %5.0 · %2.7 / %27.5 / %69.8 (3332) · %0.0 · 9.2 | %49.1 · %34.7 / %23.7 / %41.6 (4571) · %0.4 · 8.9 | %62.1 · %47.8 / %21.9 / %30.3 (5602) · %0.7 · 8.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %0.0 / %100.0 (254) · %0.0 · 0.0 | %28.1 · %17.0 / %6.8 / %76.2 (324) · %0.0 · 17.6 | %62.6 · %44.6 / %8.2 / %47.2 (413) · %0.0 · 15.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.5 / %25.0 / %74.6 (657) · %0.0 · 9.0 | %15.5 · %10.3 / %22.6 / %67.1 (748) · %0.0 · 14.2 | %18.0 · %13.2 / %27.5 / %59.4 (965) · %0.0 · 13.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %7.7 · %5.0 / %0.0 / %95.0 (20) · %0.0 · 4.0 | %26.8 · %19.4 / %0.0 / %80.6 (396) · %18.2 · 12.6 | %93.4 · %85.3 / %0.0 / %14.7 (726) · %12.6 · 5.0 |
| Darboğaz: Daire | %25.6 | %27.2 | %24.6 |
| Darboğaz: Üçgen | %24.5 | %26.6 | %25.6 |
| Darboğaz: Kare | %22.8 | %23.7 | %24.2 |
| Darboğaz: Artı | %27.1 | %22.6 | %25.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %33.1 | %42.2 | %39.4 |
| Skorun elektrikten gelen payı | %0.7 | %13.3 | %11.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %10.7 | %11.4 | %11.7 |
| Erken çöküş | %0.0 | %0.2 | %0.4 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %40.6; deste r² = 0.05; şans r² = 0.06; beceri ×1.97.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.6 / Üçgen %25.6 / Kare %24.2 / Artı %25.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.97 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.06 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %62.1 (ham: tamam %47.8, düşen %21.9, sonda açık %30.3; 5602 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %62.6 (ham: tamam %44.6, düşen %8.2, sonda açık %47.2; 413 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %18.0 (ham: tamam %13.2, düşen %27.5, sonda açık %59.4; 965 görev; ayrıca 129 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.4 (ham: tamam %85.3, düşen %0.0, sonda açık %14.7; 726 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (18/2987) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.4 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.10 (93 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.43 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.39 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %11.7 | ≤ %15.0 | GEÇTİ |

## deste-50

Değişiklik: deste=50. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 34.2 (4.7) | 60.6 (17.6) | 70.2 (20.6) |
| Skor %10 / ortanca / %90 | 28 / 34 / 40 | 42 / 57 / 84 | 47 / 67 / 98 |
| Skor en düşük–en yüksek | 18–50 | 26–156 | 26–185 |
| Uzunluk ort. (%99 / en çok) | 50.6 (58 / 62) | 70.4 (104 / 123) | 83.7 (132 / 163) |
| Kusursuz oranı | %0.0 | %11.6 | %11.2 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 8.2 / 12.3 | 9.3 / 24.3 |
| 10 karoda doğan görev | 1.27 | 1.34 | 1.47 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.6 · %2.7 / %32.9 / %64.5 (4988) · %0.8 · 14.3 | %44.3 · %36.6 / %27.8 / %35.6 (7162) · %0.4 · 12.2 | %58.1 · %49.8 / %24.7 / %25.5 (8921) · %0.7 · 11.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.5 / %99.2 (388) · %0.0 · 33.0 | %27.5 · %21.1 / %7.6 / %71.2 (525) · %0.0 · 27.2 | %60.6 · %48.7 / %10.3 / %41.0 (688) · %0.0 · 21.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.7 · %0.5 / %30.7 / %68.8 (992) · %0.0 · 9.6 | %17.5 · %14.7 / %28.6 / %56.7 (1123) · %0.0 · 22.1 | %19.4 · %16.6 / %33.5 / %49.9 (1458) · %0.0 · 19.0 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %16.0 · %12.9 / %0.0 / %87.1 (31) · %25.0 · 20.0 | %31.3 · %26.5 / %0.0 / %73.5 (653) · %13.9 · 21.1 | %91.9 · %88.0 / %0.0 / %12.0 (1204) · %10.9 · 6.7 |
| Darboğaz: Daire | %24.4 | %22.9 | %23.8 |
| Darboğaz: Üçgen | %25.5 | %25.1 | %24.7 |
| Darboğaz: Kare | %24.0 | %27.1 | %24.9 |
| Darboğaz: Artı | %26.1 | %24.9 | %26.6 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %26.1 | %37.8 | %35.6 |
| Skorun elektrikten gelen payı | %0.7 | %17.3 | %14.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.8 | %13.2 | %13.1 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %30.2; deste r² = 0.03; şans r² = 0.04; beceri ×2.05.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.8 / Üçgen %24.7 / Kare %24.9 / Artı %26.6 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.05 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.1 (ham: tamam %49.8, düşen %24.7, sonda açık %25.5; 8921 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %60.6 (ham: tamam %48.7, düşen %10.3, sonda açık %41.0; 688 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %19.4 (ham: tamam %16.6, düşen %33.5, sonda açık %49.9; 1458 görev; ayrıca 241 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.9 (ham: tamam %88.0, düşen %0.0, sonda açık %12.0; 1204 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (30/5020) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.64 (132 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.32 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.1 | ≤ %15.0 | GEÇTİ |

## deste-60

Değişiklik: deste=60. Bot başına 1000 oyun, tohum 1000–1999. Süre 11.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 41.7 (5.2) | 76.1 (19.9) | 86.9 (22.8) |
| Skor %10 / ortanca / %90 | 35 / 42 / 48 | 54 / 73 / 102 | 61 / 83 / 118 |
| Skor en düşük–en yüksek | 22–59 | 35–177 | 40–201 |
| Uzunluk ort. (%99 / en çok) | 60.6 (68 / 72) | 85.6 (121 / 138) | 100.4 (148 / 175) |
| Kusursuz oranı | %0.0 | %12.7 | %11.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 10.9 / 14.7 | 11.9 / 28.5 |
| 10 karoda doğan görev | 1.21 | 1.29 | 1.42 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.1 · %2.5 / %35.1 / %62.5 (5720) · %0.7 · 15.5 | %43.3 · %37.1 / %29.0 / %33.8 (8374) · %0.4 · 13.7 | %56.5 · %49.5 / %25.6 / %24.9 (10438) · %0.7 · 12.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.3 · %0.2 / %0.5 / %99.3 (442) · %0.0 · 33.0 | %26.0 · %21.9 / %10.0 / %68.1 (617) · %0.0 · 30.9 | %59.1 · %50.4 / %10.6 / %38.9 (791) · %0.0 · 24.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.4 / %34.0 / %65.6 (1136) · %0.0 · 9.6 | %18.6 · %16.1 / %31.2 / %52.7 (1272) · %0.0 · 25.6 | %20.9 · %18.5 / %34.5 / %47.0 (1651) · %0.0 · 20.8 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %16.7 · %14.3 / %0.0 / %85.7 (35) · %20.0 · 21.6 | %31.5 · %27.4 / %0.0 / %72.6 (780) · %11.7 · 24.7 | %92.2 · %89.1 / %0.0 / %10.9 (1395) · %10.9 · 7.4 |
| Darboğaz: Daire | %23.6 | %23.9 | %24.2 |
| Darboğaz: Üçgen | %24.0 | %26.9 | %24.9 |
| Darboğaz: Kare | %25.1 | %25.8 | %25.1 |
| Darboğaz: Artı | %27.4 | %23.5 | %25.9 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %23.9 | %35.9 | %33.6 |
| Skorun elektrikten gelen payı | %0.7 | %18.6 | %16.1 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.8 | %13.5 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %27.3; deste r² = 0.06; şans r² = 0.06; beceri ×2.08.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.2 / Üçgen %24.9 / Kare %25.1 / Artı %25.9 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.08 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.06 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %56.5 (ham: tamam %49.5, düşen %25.6, sonda açık %24.9; 10438 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %59.1 (ham: tamam %50.4, düşen %10.6, sonda açık %38.9; 791 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %20.9 (ham: tamam %18.5, düşen %34.5, sonda açık %47.0; 1651 görev; ayrıca 303 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.2 (ham: tamam %89.1, düşen %0.0, sonda açık %10.9; 1395 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (34/5871) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.47 (148 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.28 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.26 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.5 | ≤ %15.0 | GEÇTİ |

## deste-dengesi-0

Deste dengesi kapalı (tipler yalnızca ağırlıkla).

Değişiklik: desteDengesi=0. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.3 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.4 (5.8) | 47.9 (15.8) | 57.1 (20.6) |
| Skor %10 / ortanca / %90 | 18 / 26 / 32 | 31 / 46 / 70 | 34 / 53 / 84 |
| Skor en düşük–en yüksek | 5–44 | 14–114 | 18–152 |
| Uzunluk ort. (%99 / en çok) | 45.6 (53 / 57) | 64.3 (100 / 116) | 76.7 (125 / 146) |
| Kusursuz oranı | %0.0 | %11.6 | %11.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 7.4 / 11.8 | 8.8 / 22.9 |
| 10 karoda doğan görev | 1.30 | 1.39 | 1.49 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.4 · %3.1 / %31.0 / %65.9 (4619) · %2.1 · 12.4 | %46.5 · %37.8 / %26.4 / %35.8 (6742) · %0.6 · 11.0 | %58.9 · %49.8 / %24.3 / %25.9 (8391) · %0.8 · 10.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.9 / %98.9 (351) · %0.0 · 33.0 | %25.6 · %19.6 / %9.7 / %70.6 (494) · %0.0 · 22.9 | %63.2 · %49.4 / %7.9 / %42.6 (619) · %0.0 · 20.6 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.2 · %0.1 / %29.3 / %70.6 (908) · %0.0 · 15.0 | %19.4 · %15.8 / %26.5 / %57.7 (1033) · %0.0 · 18.7 | %23.6 · %19.7 / %31.2 / %49.1 (1351) · %0.0 · 17.9 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %17.4 · %12.9 / %0.0 / %87.1 (31) · %25.0 · 12.0 | %28.4 · %23.2 / %0.0 / %76.8 (633) · %9.5 · 22.5 | %93.4 · %88.0 / %0.0 / %12.0 (1096) · %11.1 · 6.7 |
| Darboğaz: Daire | %24.4 | %22.9 | %23.1 |
| Darboğaz: Üçgen | %23.2 | %26.3 | %25.0 |
| Darboğaz: Kare | %25.4 | %25.7 | %24.8 |
| Darboğaz: Artı | %27.2 | %25.2 | %27.1 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %46.0 | %49.9 | %47.0 |
| Skorun elektrikten gelen payı | %0.8 | %17.6 | %15.7 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.1 | %12.8 | %12.6 |
| Erken çöküş | %0.9 | %0.5 | %0.8 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %62.9; deste r² = 0.06; şans r² = 0.07; beceri ×2.25.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.1 / Üçgen %25.0 / Kare %24.8 / Artı %27.1 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.25 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.07 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.9 (ham: tamam %49.8, düşen %24.3, sonda açık %25.9; 8391 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %63.2 (ham: tamam %49.4, düşen %7.9, sonda açık %42.6; 619 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %23.6 (ham: tamam %19.7, düşen %31.2, sonda açık %49.1; 1351 görev; ayrıca 237 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.4 (ham: tamam %88.0, düşen %0.0, sonda açık %12.0; 1096 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (32/4753) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.8 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.78 (125 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.35 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.36 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.6 | ≤ %15.0 | GEÇTİ |

## deste-dengesi-100

Deste dengesi tam.

Değişiklik: desteDengesi=100. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.1 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 31.8 (4.3) | 53.6 (14.7) | 63.4 (19.9) |
| Skor %10 / ortanca / %90 | 26 / 32 / 37 | 37 / 51 / 74 | 42 / 59 / 90 |
| Skor en düşük–en yüksek | 16–48 | 25–118 | 25–169 |
| Uzunluk ort. (%99 / en çok) | 45.5 (49 / 57) | 62.6 (93 / 117) | 74.6 (124 / 135) |
| Kusursuz oranı | %0.0 | %10.7 | %10.6 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.7 / 10.9 | 7.9 / 21.7 |
| 10 karoda doğan görev | 1.30 | 1.38 | 1.48 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.6 · %2.6 / %32.3 / %65.1 (4619) · %2.5 · 13.3 | %45.7 · %36.5 / %26.5 / %37.0 (6524) · %0.4 · 11.4 | %58.1 · %48.8 / %24.2 / %27.0 (8098) · %0.5 · 10.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %1.1 / %98.9 (350) · %0.0 · 0.0 | %22.6 · %16.9 / %9.2 / %73.9 (490) · %0.0 · 23.5 | %61.8 · %48.9 / %10.1 / %41.0 (612) · %0.0 · 20.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.3 · %0.2 / %28.2 / %71.5 (910) · %0.0 · 16.0 | %16.5 · %13.1 / %27.6 / %59.3 (1043) · %0.0 · 19.0 | %21.5 · %18.0 / %30.2 / %51.8 (1285) · %0.0 · 18.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %17.4 · %12.5 / %0.0 / %87.5 (32) · %50.0 · 9.3 | %26.7 · %22.4 / %0.0 / %77.6 (594) · %8.3 · 21.3 | %92.5 · %88.3 / %0.0 / %11.7 (1069) · %10.9 · 6.2 |
| Darboğaz: Daire | %25.0 | %22.8 | %24.7 |
| Darboğaz: Üçgen | %25.0 | %23.4 | %23.0 |
| Darboğaz: Kare | %25.1 | %25.6 | %25.6 |
| Darboğaz: Artı | %25.0 | %28.2 | %26.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %21.4 | %36.7 | %34.1 |
| Skorun elektrikten gelen payı | %0.7 | %15.0 | %13.7 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.5 | %13.0 | %13.1 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %24.0; deste r² = 0.05; şans r² = 0.05; beceri ×2.00.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.7 / Üçgen %23.0 / Kare %25.6 / Artı %26.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.00 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.1 (ham: tamam %48.8, düşen %24.2, sonda açık %27.0; 8098 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %61.8 (ham: tamam %48.9, düşen %10.1, sonda açık %41.0; 612 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %21.5 (ham: tamam %18.0, düşen %30.2, sonda açık %51.8; 1285 görev; ayrıca 248 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.5 (ham: tamam %88.3, düşen %0.0, sonda açık %11.7; 1069 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (21/4481) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.76 (124 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.34 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.31 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.1 | ≤ %15.0 | GEÇTİ |

## tek-tip-agir

Tek tipli karolar daha sık (kolay uyum, az karmaşa).

Değişiklik: tipSayisiAgirlik=10,65,17,6,2. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.9 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 28.0 (4.6) | 47.5 (13.8) | 57.6 (17.3) |
| Skor %10 / ortanca / %90 | 22 / 28 / 34 | 33 / 45 / 65 | 38 / 55 / 81 |
| Skor en düşük–en yüksek | 12–42 | 18–122 | 18–147 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 57) | 65.5 (100 / 117) | 79.3 (134 / 167) |
| Kusursuz oranı | %0.0 | %12.7 | %12.6 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 8.3 / 12.2 | 10.0 / 24.3 |
| 10 karoda doğan görev | 1.29 | 1.37 | 1.47 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.0 · %2.8 / %29.7 / %67.5 (4589) · %3.8 · 12.0 | %50.4 · %41.1 / %22.9 / %36.0 (6621) · %0.4 · 11.5 | %64.0 · %54.1 / %20.5 / %25.4 (8372) · %0.7 · 11.0 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %0.0 / %100.0 (341) · %0.0 · 0.0 | %24.4 · %18.3 / %7.6 / %74.0 (524) · %0.0 · 23.3 | %56.8 · %43.6 / %8.8 / %47.6 (681) · %0.0 · 22.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.2 · %0.1 / %30.3 / %69.6 (908) · %0.0 · 1.0 | %11.9 · %9.5 / %25.9 / %64.6 (1116) · %0.0 · 20.3 | %17.0 · %14.4 / %31.2 / %54.4 (1455) · %0.0 · 20.8 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %9.1 / %0.0 / %90.9 (33) · %0.0 · 7.0 | %21.2 · %17.6 / %0.0 / %82.4 (698) · %10.6 · 21.5 | %91.2 · %87.2 / %0.0 / %12.8 (1183) · %8.7 · 7.0 |
| Darboğaz: Daire | %24.3 | %23.8 | %23.1 |
| Darboğaz: Üçgen | %24.5 | %25.4 | %25.1 |
| Darboğaz: Kare | %25.1 | %24.6 | %27.3 |
| Darboğaz: Artı | %26.2 | %26.2 | %24.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %29.0 | %40.5 | %37.1 |
| Skorun elektrikten gelen payı | %0.4 | %10.5 | %9.2 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %10.6 | %11.5 | %11.2 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %34.7; deste r² = 0.04; şans r² = 0.05; beceri ×2.05.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.1 / Üçgen %25.1 / Kare %27.3 / Artı %24.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.05 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %64.0 (ham: tamam %54.1, düşen %20.5, sonda açık %25.4; 8372 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %56.8 (ham: tamam %43.6, düşen %8.8, sonda açık %47.6; 681 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %17.0 (ham: tamam %14.4, düşen %31.2, sonda açık %54.4; 1455 görev; ayrıca 196 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.2 (ham: tamam %87.2, düşen %0.0, sonda açık %12.8; 1183 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (32/5033) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.98 (134 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.33 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %11.2 | ≤ %15.0 | GEÇTİ |

## cok-tip-agir

Çok tipli karolar daha sık (zor uyum).

Değişiklik: tipSayisiAgirlik=5,35,35,18,7. Bot başına 1000 oyun, tohum 1000–1999. Süre 6.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 35.2 (4.3) | 63.5 (16.3) | 75.3 (21.7) |
| Skor %10 / ortanca / %90 | 30 / 35 / 41 | 45 / 61 / 85 | 51 / 72 / 102 |
| Skor en düşük–en yüksek | 22–50 | 29–144 | 34–189 |
| Uzunluk ort. (%99 / en çok) | 45.4 (49 / 57) | 60.2 (93 / 102) | 71.9 (111 / 134) |
| Kusursuz oranı | %0.0 | %8.3 | %8.4 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.4 | 5.0 / 10.2 | 6.0 / 20.9 |
| 10 karoda doğan görev | 1.35 | 1.46 | 1.58 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.9 · %2.1 / %34.1 / %63.8 (4879) · %1.0 · 12.7 | %37.5 · %30.1 / %34.0 / %35.8 (6826) · %0.3 · 11.2 | %50.2 · %42.6 / %32.1 / %25.3 (8492) · %0.5 · 9.7 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.1 · %0.7 / %1.5 / %97.8 (405) · %0.0 · 9.3 | %32.0 · %24.2 / %10.2 / %65.6 (550) · %0.0 · 21.9 | %70.6 · %56.7 / %10.9 / %32.5 (690) · %0.0 · 14.8 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.3 · %0.2 / %30.0 / %69.8 (840) · %0.0 · 11.5 | %25.5 · %20.7 / %29.1 / %50.2 (893) · %0.0 · 17.0 | %29.2 · %24.5 / %31.3 / %44.3 (1141) · %0.0 · 14.5 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %18.8 · %13.0 / %0.0 / %87.0 (23) · %33.3 · 13.7 | %41.2 · %33.7 / %0.0 / %66.3 (531) · %17.3 · 16.0 | %94.6 · %91.5 / %0.0 / %8.5 (1020) · %15.0 · 5.8 |
| Darboğaz: Daire | %27.6 | %26.0 | %24.4 |
| Darboğaz: Üçgen | %22.7 | %25.8 | %26.4 |
| Darboğaz: Kare | %24.9 | %22.6 | %26.4 |
| Darboğaz: Artı | %24.9 | %25.7 | %22.8 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.8 | %34.6 | %32.3 |
| Skorun elektrikten gelen payı | %1.4 | %23.9 | %22.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %15.5 | %14.9 | %15.1 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.5; deste r² = 0.04; şans r² = 0.04; beceri ×2.14.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.4 / Üçgen %26.4 / Kare %26.4 / Artı %22.8 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.14 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %50.2 (ham: tamam %42.6, düşen %32.1, sonda açık %25.3; 8492 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %70.6 (ham: tamam %56.7, düşen %10.9, sonda açık %32.5; 690 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %29.2 (ham: tamam %24.5, düşen %31.3, sonda açık %44.3; 1141 görev; ayrıca 264 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %94.6 (ham: tamam %91.5, düşen %0.0, sonda açık %8.5; 1020 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (19/4290) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.47 (111 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.44 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %15.1 | ≤ %15.0 | UYARI |

## notr-az

Tamamen Nötr karo azaltıldı.

Değişiklik: tipSayisiAgirlik=4,52,30,11,3. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.7 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 33.0 (4.4) | 58.7 (16.9) | 70.8 (22.1) |
| Skor %10 / ortanca / %90 | 27 / 33 / 39 | 41 / 55 / 81 | 48 / 67 / 100 |
| Skor en düşük–en yüksek | 20–49 | 25–157 | 27–201 |
| Uzunluk ort. (%99 / en çok) | 45.6 (53 / 53) | 63.7 (98 / 117) | 77.5 (127 / 159) |
| Kusursuz oranı | %0.0 | %10.1 | %10.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 6.4 / 12.3 | 7.8 / 24.7 |
| 10 karoda doğan görev | 1.36 | 1.46 | 1.57 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.7 · %2.7 / %30.5 / %66.9 (4851) · %1.6 · 11.5 | %46.7 · %37.8 / %27.5 / %34.7 (6991) · %0.3 · 11.2 | %59.2 · %50.5 / %24.2 / %25.3 (8866) · %0.7 · 10.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.2 · %0.8 / %0.8 / %98.5 (391) · %0.0 · 22.3 | %27.7 · %21.0 / %7.8 / %71.2 (553) · %0.0 · 24.7 | %67.9 · %55.4 / %7.0 / %37.6 (710) · %0.0 · 19.8 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.2 · %0.1 / %27.8 / %72.1 (931) · %0.0 · 7.0 | %18.5 · %14.9 / %26.8 / %58.3 (1047) · %0.0 · 18.2 | %21.6 · %18.1 / %29.9 / %52.0 (1386) · %0.0 · 15.7 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %18.5 · %14.3 / %0.0 / %85.7 (35) · %20.0 · 16.0 | %27.0 · %22.2 / %0.0 / %77.8 (681) · %12.6 · 21.2 | %92.5 · %87.5 / %0.0 / %12.5 (1206) · %11.2 · 6.6 |
| Darboğaz: Daire | %23.7 | %23.7 | %23.4 |
| Darboğaz: Üçgen | %23.6 | %25.9 | %26.4 |
| Darboğaz: Kare | %25.1 | %27.1 | %26.1 |
| Darboğaz: Artı | %27.7 | %23.3 | %24.1 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %26.3 | %38.4 | %35.6 |
| Skorun elektrikten gelen payı | %0.9 | %17.3 | %15.9 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.9 | %13.5 | %13.4 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %30.4; deste r² = 0.04; şans r² = 0.05; beceri ×2.15.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.4 / Üçgen %26.4 / Kare %26.1 / Artı %24.1 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.15 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.2 (ham: tamam %50.5, düşen %24.2, sonda açık %25.3; 8866 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %67.9 (ham: tamam %55.4, düşen %7.0, sonda açık %37.6; 710 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %21.6 (ham: tamam %18.1, düşen %29.9, sonda açık %52.0; 1386 görev; ayrıca 289 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.5 (ham: tamam %87.5, düşen %0.0, sonda açık %12.5; 1206 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (32/5125) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.82 (127 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.41 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.31 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.4 | ≤ %15.0 | GEÇTİ |

## simsek-az

Değişiklik: tipAgirlik=0,22,22,22,22,6,6. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 31.9 (4.6) | 51.5 (14.2) | 60.1 (16.9) |
| Skor %10 / ortanca / %90 | 26 / 32 / 38 | 37 / 49 / 70 | 41 / 58 / 80 |
| Skor en düşük–en yüksek | 16–48 | 22–137 | 22–142 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 57) | 63.0 (97 / 119) | 74.3 (117 / 144) |
| Kusursuz oranı | %0.0 | %11.3 | %11.1 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 7.1 / 10.9 | 8.2 / 21.0 |
| 10 karoda doğan görev | 1.30 | 1.38 | 1.48 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.8 / %31.5 / %65.8 (4532) · %1.6 · 12.5 | %46.4 · %37.2 / %25.9 / %36.9 (6366) · %0.6 · 11.5 | %59.0 · %49.5 / %24.2 / %26.3 (7809) · %0.6 · 10.2 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.2 (355) · %0.0 · 33.0 | %26.9 · %20.0 / %6.6 / %73.4 (485) · %0.0 · 23.8 | %63.1 · %50.2 / %9.8 / %40.0 (605) · %0.0 · 20.2 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %29.6 / %70.1 (993) · %0.0 · 11.7 | %11.9 · %9.2 / %25.9 / %64.9 (1218) · %0.0 · 21.2 | %14.3 · %11.9 / %32.9 / %55.2 (1543) · %0.0 · 19.8 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %16.7 · %12.1 / %0.0 / %87.9 (33) · %25.0 · 10.8 | %26.6 · %21.8 / %0.0 / %78.2 (618) · %6.7 · 19.7 | %92.5 · %87.8 / %0.0 / %12.2 (1032) · %12.8 · 6.5 |
| Darboğaz: Daire | %24.4 | %24.0 | %23.8 |
| Darboğaz: Üçgen | %24.6 | %24.8 | %24.6 |
| Darboğaz: Kare | %24.8 | %26.3 | %24.4 |
| Darboğaz: Artı | %26.2 | %24.9 | %27.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %26.5 | %36.2 | %33.8 |
| Skorun elektrikten gelen payı | %0.3 | %9.8 | %8.2 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.6 | %13.0 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %31.3; deste r² = 0.04; şans r² = 0.05; beceri ×1.88.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.8 / Üçgen %24.6 / Kare %24.4 / Artı %27.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.88 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.0 (ham: tamam %49.5, düşen %24.2, sonda açık %26.3; 7809 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %63.1 (ham: tamam %50.2, düşen %9.8, sonda açık %40.0; 605 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %14.3 (ham: tamam %11.9, düşen %32.9, sonda açık %55.2; 1543 görev; ayrıca 143 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | KALDI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.5 (ham: tamam %87.8, düşen %0.0, sonda açık %12.2; 1032 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (25/4353) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.60 (117 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.34 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.28 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |

## simsek-cok

Değişiklik: tipAgirlik=0,19,19,19,19,18,6. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.5 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 28.0 (4.4) | 55.8 (16.8) | 66.9 (21.3) |
| Skor %10 / ortanca / %90 | 23 / 28 / 34 | 37 / 53 / 78 | 43 / 63 / 96 |
| Skor en düşük–en yüksek | 13–41 | 20–139 | 19–176 |
| Uzunluk ort. (%99 / en çok) | 45.5 (49 / 53) | 63.7 (98 / 131) | 77.1 (124 / 150) |
| Kusursuz oranı | %0.0 | %10.6 | %10.6 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.7 / 12.0 | 8.2 / 23.9 |
| 10 karoda doğan görev | 1.30 | 1.39 | 1.51 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.2 · %2.3 / %32.0 / %65.7 (4751) · %0.0 · 12.8 | %45.7 · %37.0 / %26.7 / %36.3 (6982) · %0.5 · 11.3 | %58.5 · %49.5 / %25.0 / %25.5 (8842) · %0.5 · 10.7 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (347) · %0.0 · 33.0 | %25.1 · %18.3 / %7.5 / %74.2 (481) · %0.0 · 23.5 | %62.3 · %49.3 / %10.7 / %40.0 (625) · %0.0 · 20.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.5 · %1.0 / %27.7 / %71.2 (775) · %0.0 · 9.1 | %27.8 · %23.0 / %25.7 / %51.3 (735) · %0.0 · 19.1 | %29.7 · %25.7 / %25.8 / %48.5 (993) · %0.0 · 16.6 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %13.6 · %10.7 / %0.0 / %89.3 (28) · %33.3 · 10.7 | %29.0 · %24.0 / %0.0 / %76.0 (625) · %12.0 · 19.6 | %92.9 · %88.3 / %0.0 / %11.7 (1183) · %11.0 · 6.1 |
| Darboğaz: Daire | %24.7 | %25.0 | %25.3 |
| Darboğaz: Üçgen | %23.9 | %24.9 | %25.7 |
| Darboğaz: Kare | %25.5 | %24.7 | %25.3 |
| Darboğaz: Artı | %25.9 | %25.4 | %23.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %28.3 | %37.5 | %34.9 |
| Skorun elektrikten gelen payı | %1.9 | %26.3 | %24.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.2 | %13.1 | %13.1 |
| Erken çöküş | %0.0 | %0.1 | %0.2 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %33.3; deste r² = 0.03; şans r² = 0.05; beceri ×2.39.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.3 / Üçgen %25.7 / Kare %25.3 / Artı %23.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.39 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.5 (ham: tamam %49.5, düşen %25.0, sonda açık %25.5; 8842 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %62.3 (ham: tamam %49.3, düşen %10.7, sonda açık %40.0; 625 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %29.7 (ham: tamam %25.7, düşen %25.8, sonda açık %48.5; 993 görev; ayrıca 319 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.9 (ham: tamam %88.3, düşen %0.0, sonda açık %11.7; 1183 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (22/4941) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.2 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.76 (124 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.36 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.32 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.1 | ≤ %15.0 | GEÇTİ |

## hat-yok

Değişiklik: tipAgirlik=0,21,21,21,21,10,0. Bot başına 1000 oyun, tohum 1000–1999. Süre 9.6 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 33.1 (4.7) | 66.3 (20.7) | 80.3 (26.3) |
| Skor %10 / ortanca / %90 | 27 / 33 / 39 | 44 / 62 / 94 | 51 / 75 / 115 |
| Skor en düşük–en yüksek | 19–49 | 29–161 | 31–218 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 57) | 68.0 (105 / 126) | 84.1 (148 / 202) |
| Kusursuz oranı | %0.0 | %13.6 | %12.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 9.3 / 13.7 | 10.0 / 29.0 |
| 10 karoda doğan görev | 1.31 | 1.41 | 1.56 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.6 · %2.6 / %32.5 / %64.9 (4947) · %1.6 · 12.3 | %47.8 · %39.1 / %27.7 / %33.2 (7715) · %0.7 · 11.7 | %63.8 · %54.5 / %24.9 / %20.6 (10150) · %0.9 · 10.8 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %31.3 / %68.7 (986) · %0.0 · 0.0 | %23.7 · %19.6 / %28.3 / %52.1 (1120) · %0.0 · 18.9 | %26.5 · %22.8 / %33.6 / %43.7 (1567) · %0.0 · 18.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %28.6 · %25.8 / %0.0 / %74.2 (31) · %25.0 · 15.6 | %32.5 · %27.7 / %0.0 / %72.3 (718) · %9.5 · 22.8 | %100.0 · %99.1 / %0.0 / %0.9 (1378) · %8.6 · 4.2 |
| Darboğaz: Daire | %24.4 | %25.2 | %25.2 |
| Darboğaz: Üçgen | %24.2 | %23.3 | %25.3 |
| Darboğaz: Kare | %25.7 | %25.8 | %25.2 |
| Darboğaz: Artı | %25.7 | %25.8 | %24.4 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %26.6 | %37.6 | %34.4 |
| Skorun elektrikten gelen payı | %0.9 | %20.9 | %18.8 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %0.0 | %0.0 | %0.0 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %31.1; deste r² = 0.02; şans r² = 0.03; beceri ×2.43.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.2 / Üçgen %25.3 / Kare %25.2 / Artı %24.4 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.43 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %63.8 (ham: tamam %54.5, düşen %24.9, sonda açık %20.6; 10150 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D4.3 Enerji görevi başarısı (Planlayici) | %26.5 (ham: tamam %22.8, düşen %33.6, sonda açık %43.7; 1567 görev; ayrıca 335 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %100.0 (ham: tamam %99.1, düşen %0.0, sonda açık %0.9; 1378 görev) | %30.0–%85.0 | KALDI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.9 (51/5887) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.29 (148 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.39 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.33 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %0.0 | ≤ %15.0 | GEÇTİ |

## hat-az

Değişiklik: tipAgirlik=0,21,21,21,21,10,3. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 31.6 (4.7) | 57.4 (17.3) | 66.6 (20.9) |
| Skor %10 / ortanca / %90 | 26 / 32 / 37 | 38 / 54 / 80 | 43 / 63 / 93 |
| Skor en düşük–en yüksek | 15–46 | 25–141 | 26–169 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 57) | 64.2 (96 / 118) | 76.1 (120 / 138) |
| Kusursuz oranı | %0.0 | %11.5 | %10.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 7.4 / 11.8 | 8.3 / 22.9 |
| 10 karoda doğan görev | 1.30 | 1.40 | 1.51 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.6 · %2.6 / %32.4 / %65.0 (4782) · %3.2 · 12.6 | %45.8 · %37.1 / %27.6 / %35.3 (6968) · %0.5 · 11.4 | %59.6 · %50.1 / %24.3 / %25.6 (8660) · %0.7 · 10.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %0.0 / %100.0 (188) · %0.0 · 0.0 | %14.6 · %11.2 / %6.1 / %82.7 (278) · %0.0 · 25.4 | %46.2 · %35.5 / %7.3 / %57.2 (341) · %0.0 · 25.6 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %31.4 / %68.3 (927) · %0.0 · 18.0 | %18.6 · %15.0 / %27.8 / %57.2 (1058) · %0.0 · 20.7 | %22.2 · %18.6 / %32.4 / %49.0 (1337) · %0.0 · 19.5 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %18.2 · %14.8 / %0.0 / %85.2 (27) · %25.0 · 26.0 | %29.8 · %24.8 / %0.0 / %75.2 (657) · %11.0 · 21.5 | %93.8 · %89.7 / %0.0 / %10.3 (1121) · %11.4 · 6.0 |
| Darboğaz: Daire | %26.4 | %24.5 | %23.8 |
| Darboğaz: Üçgen | %23.7 | %24.1 | %26.0 |
| Darboğaz: Kare | %26.0 | %25.1 | %25.6 |
| Darboğaz: Artı | %23.9 | %26.3 | %24.6 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.0 | %38.7 | %36.2 |
| Skorun elektrikten gelen payı | %0.8 | %17.8 | %15.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %7.7 | %9.3 | %9.6 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %31.8; deste r² = 0.05; şans r² = 0.05; beceri ×2.11.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.8 / Üçgen %26.0 / Kare %25.6 / Artı %24.6 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.11 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.6 (ham: tamam %50.1, düşen %24.3, sonda açık %25.6; 8660 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %46.2 (ham: tamam %35.5, düşen %7.3, sonda açık %57.2; 341 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %22.2 (ham: tamam %18.6, düşen %32.4, sonda açık %49.0; 1337 görev; ayrıca 269 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.8 (ham: tamam %89.7, düşen %0.0, sonda açık %10.3; 1121 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (29/4712) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.67 (120 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.36 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.31 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %9.6 | ≤ %15.0 | GEÇTİ |

## hat-cok

Değişiklik: tipAgirlik=0,20,20,20,20,10,12. Bot başına 1000 oyun, tohum 1000–1999. Süre 6.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 28.2 (4.3) | 47.7 (13.8) | 57.2 (17.2) |
| Skor %10 / ortanca / %90 | 23 / 28 / 34 | 33 / 46 / 64 | 38 / 55 / 79 |
| Skor en düşük–en yüksek | 15–43 | 21–127 | 21–142 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 53) | 62.4 (95 / 114) | 75.3 (123 / 170) |
| Kusursuz oranı | %0.0 | %10.8 | %11.2 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.4 | 6.7 / 10.7 | 8.5 / 21.9 |
| 10 karoda doğan görev | 1.28 | 1.37 | 1.48 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.1 · %2.3 / %29.3 / %68.4 (4259) · %1.0 · 13.5 | %43.5 · %34.8 / %27.4 / %37.9 (6021) · %0.5 · 11.7 | %55.8 · %46.8 / %26.1 / %27.1 (7618) · %0.6 · 11.1 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.9 · %1.2 / %1.0 / %97.8 (669) · %0.0 · 18.3 | %44.4 · %33.8 / %9.5 / %56.8 (948) · %0.0 · 19.4 | %77.9 · %64.0 / %9.4 / %26.6 (1188) · %0.0 · 13.5 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.2 · %0.1 / %30.9 / %69.0 (861) · %0.0 · 10.0 | %15.3 · %12.4 / %27.4 / %60.2 (986) · %0.0 · 18.8 | %19.7 · %16.5 / %31.3 / %52.2 (1293) · %0.0 · 18.5 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %23.1 · %18.2 / %0.0 / %81.8 (33) · %33.3 · 13.8 | %27.9 · %23.2 / %0.0 / %76.8 (570) · %9.1 · 22.2 | %91.0 · %86.7 / %0.0 / %13.3 (1064) · %11.1 · 7.0 |
| Darboğaz: Daire | %26.0 | %23.7 | %25.5 |
| Darboğaz: Üçgen | %24.2 | %23.4 | %23.4 |
| Darboğaz: Kare | %24.3 | %27.0 | %26.8 |
| Darboğaz: Artı | %25.4 | %25.9 | %24.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.6 | %39.3 | %36.5 |
| Skorun elektrikten gelen payı | %0.7 | %14.7 | %13.2 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %18.8 | %16.5 | %16.2 |
| Erken çöküş | %0.0 | %0.0 | %0.2 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %33.0; deste r² = 0.04; şans r² = 0.06; beceri ×2.02.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.5 / Üçgen %23.4 / Kare %26.8 / Artı %24.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.02 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.06 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %55.8 (ham: tamam %46.8, düşen %26.1, sonda açık %27.1; 7618 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %77.9 (ham: tamam %64.0, düşen %9.4, sonda açık %26.6; 1188 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %19.7 (ham: tamam %16.5, düşen %31.3, sonda açık %52.2; 1293 görev; ayrıca 176 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.0 (ham: tamam %86.7, düşen %0.0, sonda açık %13.3; 1064 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (20/4541) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.2 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.73 (123 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.34 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %16.2 | ≤ %15.0 | UYARI |

## hat-kenar-1-2

Değişiklik: hatKenarEnCok=2. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.7 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.7 (4.4) | 53.6 (15.4) | 64.0 (19.9) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 51 / 73 | 42 / 61 / 91 |
| Skor en düşük–en yüksek | 14–49 | 21–165 | 27–161 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 57) | 63.4 (94 / 113) | 76.5 (128 / 145) |
| Kusursuz oranı | %0.0 | %11.5 | %11.2 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 7.3 / 11.1 | 8.6 / 22.9 |
| 10 karoda doğan görev | 1.29 | 1.37 | 1.50 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.6 · %2.6 / %31.4 / %66.0 (4609) · %3.4 · 11.7 | %45.8 · %37.0 / %27.0 / %36.0 (6600) · %0.6 · 11.7 | %60.0 · %50.3 / %24.4 / %25.4 (8375) · %0.7 · 10.8 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.2 (358) · %0.0 · 20.0 | %15.7 · %11.9 / %17.3 / %70.8 (504) · %0.0 · 25.8 | %44.3 · %35.3 / %20.0 / %44.7 (665) · %0.0 · 20.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.3 / %30.0 / %69.7 (887) · %0.0 · 6.7 | %17.5 · %14.2 / %26.9 / %58.9 (1000) · %0.0 · 19.4 | %21.0 · %17.6 / %31.7 / %50.7 (1317) · %0.0 · 18.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %20.8 · %16.7 / %0.0 / %83.3 (30) · %20.0 · 14.0 | %29.1 · %23.4 / %0.0 / %76.6 (589) · %13.8 · 21.5 | %97.2 · %93.2 / %0.0 / %6.8 (1118) · %14.4 · 5.8 |
| Darboğaz: Daire | %23.1 | %26.2 | %26.6 |
| Darboğaz: Üçgen | %25.4 | %25.3 | %23.1 |
| Darboğaz: Kare | %24.2 | %22.3 | %26.0 |
| Darboğaz: Artı | %27.2 | %26.2 | %24.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %26.9 | %39.4 | %36.7 |
| Skorun elektrikten gelen payı | %0.8 | %16.2 | %14.1 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %9.5 | %9.9 | %9.7 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %31.8; deste r² = 0.03; şans r² = 0.04; beceri ×2.08.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %26.6 / Üçgen %23.1 / Kare %26.0 / Artı %24.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.08 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %60.0 (ham: tamam %50.3, düşen %24.4, sonda açık %25.4; 8375 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %44.3 (ham: tamam %35.3, düşen %20.0, sonda açık %44.7; 665 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %21.0 (ham: tamam %17.6, düşen %31.7, sonda açık %50.7; 1317 görev; ayrıca 225 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %97.2 (ham: tamam %93.2, düşen %0.0, sonda açık %6.8; 1118 görev) | %30.0–%85.0 | KALDI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (28/4677) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.84 (128 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.35 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.31 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %9.7 | ≤ %15.0 | GEÇTİ |

## hat-kenar-2-4

Değişiklik: hatKenarEnAz=2, hatKenarEnCok=4. Bot başına 1000 oyun, tohum 1000–1999. Süre 6.6 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.2 (4.5) | 50.9 (14.9) | 58.6 (16.8) |
| Skor %10 / ortanca / %90 | 24 / 30 / 36 | 35 / 48 / 70 | 39 / 56 / 81 |
| Skor en düşük–en yüksek | 17–48 | 22–114 | 25–131 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 57) | 61.8 (95 / 114) | 72.4 (114 / 144) |
| Kusursuz oranı | %0.0 | %9.8 | %9.8 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.1 / 10.7 | 7.1 / 20.3 |
| 10 karoda doğan görev | 1.29 | 1.38 | 1.47 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.2 · %2.3 / %32.0 / %65.7 (4616) · %1.0 · 10.8 | %43.3 · %34.8 / %27.8 / %37.4 (6415) · %0.6 · 11.2 | %57.6 · %48.3 / %23.1 / %28.6 (7757) · %0.7 · 10.4 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %5.2 · %3.5 / %0.0 / %96.5 (339) · %0.0 · 17.1 | %47.2 · %34.5 / %0.0 / %65.5 (470) · %0.0 · 19.1 | %81.9 · %63.2 / %0.5 / %36.2 (585) · %0.0 · 17.0 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %28.2 / %71.3 (897) · %0.0 · 16.0 | %18.6 · %14.9 / %27.2 / %57.9 (1027) · %0.0 · 18.7 | %18.1 · %15.0 / %31.5 / %53.5 (1264) · %0.0 · 16.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %23.1 · %19.4 / %0.0 / %80.6 (31) · %16.7 · 15.3 | %28.4 · %22.7 / %0.0 / %77.3 (587) · %11.3 · 21.1 | %81.4 · %76.1 / %0.0 / %23.9 (1017) · %10.9 · 6.3 |
| Darboğaz: Daire | %25.6 | %25.4 | %24.1 |
| Darboğaz: Üçgen | %22.4 | %23.2 | %23.6 |
| Darboğaz: Kare | %26.9 | %25.7 | %26.8 |
| Darboğaz: Artı | %25.1 | %25.7 | %25.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %26.9 | %39.1 | %36.1 |
| Skorun elektrikten gelen payı | %0.9 | %15.6 | %13.9 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %17.6 | %18.2 | %18.8 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.2; deste r² = 0.06; şans r² = 0.07; beceri ×1.94.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.1 / Üçgen %23.6 / Kare %26.8 / Artı %25.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.94 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.07 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %57.6 (ham: tamam %48.3, düşen %23.1, sonda açık %28.6; 7757 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %81.9 (ham: tamam %63.2, düşen %0.5, sonda açık %36.2; 585 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %18.1 (ham: tamam %15.0, düşen %31.5, sonda açık %53.5; 1264 görev; ayrıca 238 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %81.4 (ham: tamam %76.1, düşen %0.0, sonda açık %23.9; 1017 görev) | %30.0–%85.0 | GEÇTİ |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (28/4304) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.53 (114 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.33 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %18.8 | ≤ %15.0 | UYARI |

## bolunme-0

Değişiklik: bolunme=0. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.6 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.7 (4.3) | 54.0 (15.7) | 63.7 (19.7) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 36 / 51 / 75 | 42 / 61 / 90 |
| Skor en düşük–en yüksek | 18–44 | 23–124 | 27–155 |
| Uzunluk ort. (%99 / en çok) | 45.6 (53 / 57) | 63.7 (99 / 117) | 76.4 (126 / 160) |
| Kusursuz oranı | %0.0 | %11.3 | %11.2 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 7.2 / 11.5 | 8.5 / 22.9 |
| 10 karoda doğan görev | 1.29 | 1.38 | 1.49 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.4 · %3.1 / %29.2 / %67.7 (4612) · %1.4 · 12.5 | %46.6 · %37.3 / %25.4 / %37.4 (6672) · %0.6 · 11.3 | %59.6 · %50.3 / %23.5 / %26.2 (8327) · %0.7 · 10.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.9 · %0.6 / %0.6 / %98.9 (348) · %0.0 · 7.0 | %25.1 · %18.6 / %9.1 / %72.3 (494) · %0.0 · 24.0 | %61.3 · %48.6 / %7.9 / %43.5 (630) · %0.0 · 21.0 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.2 · %0.1 / %29.8 / %70.1 (892) · %0.0 · 19.0 | %18.2 · %14.7 / %25.8 / %59.4 (991) · %0.0 · 19.8 | %21.4 · %17.6 / %29.4 / %53.0 (1326) · %0.0 · 17.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %19.4 · %17.1 / %0.0 / %82.9 (35) · %16.7 · 13.3 | %28.7 · %23.8 / %0.0 / %76.2 (634) · %15.9 · 18.4 | %93.7 · %89.3 / %0.0 / %10.7 (1108) · %12.2 · 6.3 |
| Darboğaz: Daire | %27.2 | %26.0 | %27.7 |
| Darboğaz: Üçgen | %24.7 | %23.9 | %23.4 |
| Darboğaz: Kare | %24.0 | %23.5 | %25.4 |
| Darboğaz: Artı | %24.2 | %26.6 | %23.4 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.0 | %39.2 | %36.3 |
| Skorun elektrikten gelen payı | %0.7 | %16.3 | %14.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.3 | %13.0 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %31.7; deste r² = 0.02; şans r² = 0.03; beceri ×2.08.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %27.7 / Üçgen %23.4 / Kare %25.4 / Artı %23.4 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.08 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.6 (ham: tamam %50.3, düşen %23.5, sonda açık %26.2; 8327 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %61.3 (ham: tamam %48.6, düşen %7.9, sonda açık %43.5; 630 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %21.4 (ham: tamam %17.6, düşen %29.4, sonda açık %53.0; 1326 görev; ayrıca 255 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.7 (ham: tamam %89.3, düşen %0.0, sonda açık %10.7; 1108 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (30/4727) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.80 (126 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.35 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.31 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |

## bolunme-30

Değişiklik: bolunme=30. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.0 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.4) | 50.3 (13.3) | 60.5 (18.0) |
| Skor %10 / ortanca / %90 | 25 / 30 / 36 | 35 / 48 / 68 | 40 / 57 / 85 |
| Skor en düşük–en yüksek | 14–45 | 20–104 | 18–141 |
| Uzunluk ort. (%99 / en çok) | 45.4 (49 / 53) | 61.0 (89 / 103) | 72.9 (120 / 130) |
| Kusursuz oranı | %0.0 | %9.8 | %10.3 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.4 | 6.0 / 10.1 | 7.5 / 20.4 |
| 10 karoda doğan görev | 1.30 | 1.39 | 1.49 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.9 · %2.1 / %34.3 / %63.6 (4629) · %0.0 · 13.0 | %41.3 · %33.5 / %31.3 / %35.2 (6397) · %0.6 · 11.6 | %55.2 · %46.5 / %27.4 / %26.1 (7903) · %0.7 · 10.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.2 (360) · %0.0 · 8.0 | %24.8 · %17.7 / %7.5 / %74.8 (508) · %0.0 · 23.0 | %61.6 · %48.3 / %11.6 / %40.1 (658) · %0.0 · 19.1 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.3 · %0.2 / %31.4 / %68.4 (891) · %0.0 · 21.0 | %17.5 · %13.7 / %31.6 / %54.6 (1012) · %0.0 · 18.8 | %20.1 · %16.6 / %35.1 / %48.3 (1295) · %0.0 · 17.9 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %19.0 · %18.2 / %0.0 / %81.8 (22) · %0.0 · 24.3 | %32.0 · %25.9 / %0.0 / %74.1 (564) · %15.1 · 17.8 | %93.9 · %89.2 / %0.0 / %10.8 (986) · %13.3 · 6.2 |
| Darboğaz: Daire | %26.4 | %23.4 | %25.6 |
| Darboğaz: Üçgen | %23.0 | %25.8 | %23.9 |
| Darboğaz: Kare | %24.9 | %24.7 | %25.9 |
| Darboğaz: Artı | %25.7 | %26.1 | %24.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %26.7 | %39.0 | %35.7 |
| Skorun elektrikten gelen payı | %0.7 | %15.3 | %14.9 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.3 | %13.0 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %31.3; deste r² = 0.04; şans r² = 0.04; beceri ×1.99.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.6 / Üçgen %23.9 / Kare %25.9 / Artı %24.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.99 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %55.2 (ham: tamam %46.5, düşen %27.4, sonda açık %26.1; 7903 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %61.6 (ham: tamam %48.3, düşen %11.6, sonda açık %40.1; 658 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %20.1 (ham: tamam %16.6, düşen %35.1, sonda açık %48.3; 1295 görev; ayrıca 217 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.9 (ham: tamam %89.2, düşen %0.0, sonda açık %10.8; 986 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (25/4210) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.67 (120 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.35 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |

## gorev-10

Değişiklik: gorevOlasilik=10. Bot başına 1000 oyun, tohum 1000–1999. Süre 5.4 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.2 (4.5) | 46.3 (11.8) | 50.4 (13.1) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 34 / 44 / 62 | 36 / 48 / 67 |
| Skor en düşük–en yüksek | 14–49 | 20–109 | 20–114 |
| Uzunluk ort. (%99 / en çok) | 45.2 (49 / 53) | 56.3 (79 / 94) | 61.8 (93 / 118) |
| Kusursuz oranı | %0.0 | %10.2 | %10.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.2 | 5.7 / 5.6 | 6.6 / 10.2 |
| 10 karoda doğan görev | 0.76 | 0.82 | 0.86 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.1 · %2.2 / %30.8 / %67.1 (2676) · %1.7 · 13.6 | %45.4 · %35.1 / %25.8 / %39.1 (3437) · %0.5 · 10.8 | %59.5 · %47.9 / %23.7 / %28.4 (3871) · %0.5 · 9.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %1.0 / %99.0 (202) · %0.0 · 0.0 | %25.3 · %17.5 / %8.6 / %73.9 (257) · %0.0 · 20.8 | %61.8 · %45.1 / %9.4 / %45.5 (297) · %0.0 · 18.1 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.4 / %30.4 / %69.2 (552) · %0.0 · 4.0 | %16.4 · %12.4 / %27.7 / %59.9 (588) · %0.0 · 19.8 | %23.2 · %18.1 / %27.5 / %54.5 (659) · %0.0 · 17.0 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %12.5 · %6.3 / %0.0 / %93.8 (16) · %100.0 · 0.0 | %28.4 · %22.7 / %0.0 / %77.3 (313) · %16.9 · 16.2 | %93.8 · %88.3 / %0.0 / %11.7 (495) · %12.1 · 5.6 |
| Darboğaz: Daire | %24.8 | %23.5 | %23.5 |
| Darboğaz: Üçgen | %23.9 | %25.4 | %24.3 |
| Darboğaz: Kare | %24.8 | %25.9 | %24.6 |
| Darboğaz: Artı | %26.6 | %25.2 | %27.6 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %40.0 | %38.0 |
| Skorun elektrikten gelen payı | %0.8 | %15.9 | %14.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.3 | %12.5 | %12.6 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.07; şans r² = 0.08; beceri ×1.67.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.5 / Üçgen %24.3 / Kare %24.6 / Artı %27.6 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.67 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.08 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.5 (ham: tamam %47.9, düşen %23.7, sonda açık %28.4; 3871 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %61.8 (ham: tamam %45.1, düşen %9.4, sonda açık %45.5; 297 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %23.2 (ham: tamam %18.1, düşen %27.5, sonda açık %54.5; 659 görev; ayrıca 106 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.8 (ham: tamam %88.3, düşen %0.0, sonda açık %11.7; 495 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (9/2107) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.07 (93 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 0.78 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.26 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.6 | ≤ %15.0 | GEÇTİ |

## gorev-15

Değişiklik: gorevOlasilik=15. Bot başına 1000 oyun, tohum 1000–1999. Süre 6.3 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.3 (4.5) | 49.8 (14.1) | 55.8 (16.1) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 35 / 48 / 68 | 38 / 53 / 77 |
| Skor en düşük–en yüksek | 14–49 | 20–132 | 20–149 |
| Uzunluk ort. (%99 / en çok) | 45.4 (49 / 57) | 59.8 (89 / 110) | 68.5 (109 / 150) |
| Kusursuz oranı | %0.0 | %10.6 | %10.6 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.4 | 6.3 / 8.4 | 7.3 / 16.2 |
| 10 karoda doğan görev | 1.05 | 1.12 | 1.20 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.6 · %2.6 / %30.9 / %66.5 (3701) · %1.1 · 12.7 | %45.9 · %36.4 / %26.4 / %37.2 (5018) · %0.3 · 11.2 | %60.1 · %49.6 / %23.6 / %26.8 (5953) · %0.6 · 9.9 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.3 / %0.7 / %99.0 (291) · %0.0 · 33.0 | %25.8 · %18.4 / %7.3 / %74.3 (385) · %0.0 · 21.1 | %62.7 · %49.1 / %9.9 / %41.0 (466) · %0.0 · 18.6 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.8 / %69.8 (739) · %0.0 · 7.7 | %16.2 · %12.5 / %28.6 / %59.0 (809) · %0.0 · 19.2 | %20.2 · %16.3 / %30.9 / %52.8 (990) · %0.0 · 16.8 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %9.1 / %0.0 / %90.9 (22) · %50.0 · 2.0 | %27.9 · %23.1 / %0.0 / %76.9 (472) · %15.6 · 18.1 | %92.6 · %88.1 / %0.0 / %11.9 (807) · %11.5 · 6.0 |
| Darboğaz: Daire | %24.8 | %24.0 | %22.4 |
| Darboğaz: Üçgen | %24.0 | %25.0 | %24.4 |
| Darboğaz: Kare | %24.7 | %26.8 | %26.0 |
| Darboğaz: Artı | %26.5 | %24.2 | %27.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %39.3 | %37.8 |
| Skorun elektrikten gelen payı | %0.8 | %16.3 | %13.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.3 | %12.7 | %12.7 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.06; şans r² = 0.07; beceri ×1.84.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %22.4 / Üçgen %24.4 / Kare %26.0 / Artı %27.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.84 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.07 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %60.1 (ham: tamam %49.6, düşen %23.6, sonda açık %26.8; 5953 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %62.7 (ham: tamam %49.1, düşen %9.9, sonda açık %41.0; 466 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %20.2 (ham: tamam %16.3, düşen %30.9, sonda açık %52.8; 990 görev; ayrıca 156 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.6 (ham: tamam %88.1, düşen %0.0, sonda açık %11.9; 807 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (17/3343) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.42 (109 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.08 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.7 | ≤ %15.0 | GEÇTİ |

## gorev-25

Değişiklik: gorevOlasilik=25. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.5 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.5 (4.6) | 56.0 (17.7) | 67.9 (22.4) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 53 / 78 | 43 / 64 / 99 |
| Skor en düşük–en yüksek | 14–49 | 20–152 | 20–159 |
| Uzunluk ort. (%99 / en çok) | 45.6 (53 / 57) | 66.0 (108 / 117) | 81.6 (138 / 170) |
| Kusursuz oranı | %0.0 | %11.3 | %10.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 7.4 / 13.6 | 8.8 / 27.8 |
| 10 karoda doğan görev | 1.53 | 1.60 | 1.73 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.6 · %2.6 / %32.0 / %65.4 (5423) · %0.7 · 13.8 | %44.5 · %36.3 / %27.8 / %35.9 (7954) · %0.4 · 11.8 | %57.9 · %49.9 / %24.7 / %25.4 (10205) · %0.6 · 11.2 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.2 / %0.5 / %99.3 (407) · %0.0 · 33.0 | %29.0 · %21.8 / %7.7 / %70.5 (586) · %0.0 · 25.6 | %59.7 · %48.2 / %10.4 / %41.4 (792) · %0.0 · 21.6 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.4 / %29.0 / %70.6 (1085) · %0.0 · 10.5 | %18.0 · %14.8 / %28.7 / %56.5 (1252) · %0.0 · 20.5 | %19.0 · %16.1 / %32.9 / %51.0 (1698) · %0.0 · 17.5 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %10.0 · %6.7 / %0.0 / %93.3 (45) · %33.3 · 12.3 | %30.7 · %25.7 / %0.0 / %74.3 (754) · %14.4 · 18.5 | %90.6 · %87.0 / %0.0 / %13.0 (1397) · %11.7 · 6.4 |
| Darboğaz: Daire | %24.5 | %23.9 | %26.5 |
| Darboğaz: Üçgen | %24.2 | %25.3 | %24.2 |
| Darboğaz: Kare | %24.7 | %26.8 | %23.9 |
| Darboğaz: Artı | %26.6 | %24.0 | %25.4 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.5 | %35.4 |
| Skorun elektrikten gelen payı | %0.7 | %16.6 | %13.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %13.0 | %13.0 |
| Erken çöküş | %0.0 | %0.1 | %0.2 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.03; şans r² = 0.04; beceri ×2.23.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %26.5 / Üçgen %24.2 / Kare %23.9 / Artı %25.4 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.23 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %57.9 (ham: tamam %49.9, düşen %24.7, sonda açık %25.4; 10205 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %59.7 (ham: tamam %48.2, düşen %10.4, sonda açık %41.4; 792 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %19.0 (ham: tamam %16.1, düşen %32.9, sonda açık %51.0; 1698 görev; ayrıca 267 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %90.6 (ham: tamam %87.0, düşen %0.0, sonda açık %13.0; 1397 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (31/5744) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.2 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.07 (138 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.56 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.33 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |

## gorev-30

Değişiklik: gorevOlasilik=30. Bot başına 1000 oyun, tohum 1000–1999. Süre 9.9 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.5 (4.7) | 59.2 (19.6) | 75.0 (25.4) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 39 / 55 / 82 | 47 / 70 / 111 |
| Skor en düşük–en yüksek | 14–49 | 20–160 | 20–206 |
| Uzunluk ort. (%99 / en çok) | 45.7 (53 / 57) | 69.0 (111 / 139) | 89.0 (152 / 176) |
| Kusursuz oranı | %0.0 | %11.5 | %10.8 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 8.0 / 16.0 | 9.6 / 34.3 |
| 10 karoda doğan görev | 1.72 | 1.79 | 1.93 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.6 · %2.6 / %32.4 / %65.0 (6130) · %0.6 · 14.1 | %43.9 · %36.4 / %28.4 / %35.2 (9306) · %0.4 · 12.0 | %57.3 · %50.0 / %25.3 / %24.7 (12490) · %0.6 · 11.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.3 · %0.2 / %0.4 / %99.4 (470) · %0.0 · 33.0 | %29.0 · %22.7 / %8.8 / %68.5 (691) · %0.0 · 27.6 | %59.5 · %49.4 / %10.7 / %39.9 (985) · %0.0 · 23.2 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.3 / %70.3 (1227) · %0.0 · 9.0 | %18.4 · %15.3 / %28.4 / %56.3 (1452) · %0.0 · 21.2 | %20.5 · %17.8 / %33.1 / %49.2 (2044) · %0.0 · 18.7 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %18.8 · %12.5 / %0.0 / %87.5 (48) · %33.3 · 12.5 | %32.1 · %27.3 / %0.0 / %72.7 (873) · %11.8 · 20.8 | %92.1 · %88.5 / %0.0 / %11.5 (1689) · %10.6 · 7.1 |
| Darboğaz: Daire | %24.4 | %23.5 | %25.8 |
| Darboğaz: Üçgen | %24.2 | %25.5 | %25.2 |
| Darboğaz: Kare | %24.8 | %27.0 | %24.0 |
| Darboğaz: Artı | %26.6 | %24.0 | %25.1 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %37.8 | %34.8 |
| Skorun elektrikten gelen payı | %0.7 | %17.0 | %14.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %13.2 | %13.2 |
| Erken çöküş | %0.0 | %0.1 | %0.2 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.03; şans r² = 0.03; beceri ×2.46.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.8 / Üçgen %25.2 / Kare %24.0 / Artı %25.1 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.46 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %57.3 (ham: tamam %50.0, düşen %25.3, sonda açık %24.7; 12490 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %59.5 (ham: tamam %49.4, düşen %10.7, sonda açık %39.9; 985 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %20.5 (ham: tamam %17.8, düşen %33.1, sonda açık %49.2; 2044 görev; ayrıca 335 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.1 (ham: tamam %88.5, düşen %0.0, sonda açık %11.5; 1689 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (39/7092) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.2 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.38 (152 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.74 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.34 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.2 | ≤ %15.0 | GEÇTİ |

## gorev-azalma-70

Açık görev başına olasılık daha hızlı düşer (aynı anda az görev).

Değişiklik: gorevAzalma=70. Bot başına 1000 oyun, tohum 1000–1999. Süre 6.6 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.5) | 50.1 (13.8) | 57.1 (16.3) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 35 / 48 / 69 | 39 / 54 / 78 |
| Skor en düşük–en yüksek | 14–49 | 20–132 | 20–149 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 57) | 60.2 (87 / 110) | 69.8 (110 / 148) |
| Kusursuz oranı | %0.0 | %10.6 | %10.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.4 / 8.8 | 7.5 / 17.3 |
| 10 karoda doğan görev | 1.03 | 1.11 | 1.24 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.9 · %2.9 / %32.5 / %64.6 (3639) · %0.9 · 12.5 | %46.4 · %38.0 / %27.2 / %34.8 (5003) · %0.3 · 11.1 | %60.3 · %50.8 / %23.9 / %25.3 (6258) · %0.6 · 10.0 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.4 / %0.7 / %98.9 (279) · %0.0 · 33.0 | %27.6 · %21.2 / %8.6 / %70.2 (373) · %0.0 · 22.1 | %62.0 · %48.8 / %9.2 / %42.0 (488) · %0.0 · 18.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %31.8 / %67.8 (730) · %0.0 · 9.0 | %16.8 · %13.4 / %29.5 / %57.1 (811) · %0.0 · 20.0 | %19.1 · %15.7 / %32.8 / %51.6 (1035) · %0.0 · 16.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %13.0 · %10.3 / %0.0 / %89.7 (29) · %33.3 · 12.3 | %30.5 · %24.8 / %0.0 / %75.2 (495) · %19.5 · 17.3 | %93.1 · %88.7 / %0.0 / %11.3 (853) · %11.6 · 6.3 |
| Darboğaz: Daire | %24.7 | %23.9 | %22.4 |
| Darboğaz: Üçgen | %24.0 | %24.6 | %24.6 |
| Darboğaz: Kare | %24.8 | %26.8 | %25.7 |
| Darboğaz: Artı | %26.5 | %24.7 | %27.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %39.4 | %37.3 |
| Skorun elektrikten gelen payı | %0.8 | %16.4 | %13.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.7 | %12.7 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.06; şans r² = 0.07; beceri ×1.88.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %22.4 / Üçgen %24.6 / Kare %25.7 / Artı %27.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.88 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.07 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %60.3 (ham: tamam %50.8, düşen %23.9, sonda açık %25.3; 6258 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %62.0 (ham: tamam %48.8, düşen %9.2, sonda açık %42.0; 488 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %19.1 (ham: tamam %15.7, düşen %32.8, sonda açık %51.6; 1035 görev; ayrıca 171 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.1 (ham: tamam %88.7, düşen %0.0, sonda açık %11.3; 853 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (19/3580) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.44 (110 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.11 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.7 | ≤ %15.0 | GEÇTİ |

## gorev-azalma-95

Değişiklik: gorevAzalma=95. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.6 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 56.6 (19.2) | 67.8 (23.5) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 52 / 80 | 42 / 63 / 101 |
| Skor en düşük–en yüksek | 14–49 | 20–159 | 20–196 |
| Uzunluk ort. (%99 / en çok) | 45.6 (53 / 57) | 66.4 (110 / 134) | 81.5 (144 / 172) |
| Kusursuz oranı | %0.0 | %11.3 | %10.8 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 7.5 / 13.9 | 8.8 / 27.7 |
| 10 karoda doğan görev | 1.61 | 1.69 | 1.78 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.4 · %2.3 / %30.7 / %67.0 (5736) · %0.7 · 13.4 | %43.7 · %34.9 / %27.2 / %37.9 (8513) · %0.4 · 11.9 | %56.9 · %48.0 / %24.4 / %27.6 (10551) · %0.5 · 11.4 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.2 / %0.5 / %99.3 (427) · %0.0 · 33.0 | %27.2 · %19.9 / %7.8 / %72.2 (612) · %0.0 · 25.9 | %59.5 · %46.2 / %9.9 / %43.9 (801) · %0.0 · 22.0 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.7 · %0.4 / %27.0 / %72.5 (1136) · %0.0 · 9.0 | %18.1 · %14.5 / %27.3 / %58.3 (1306) · %0.0 · 21.5 | %19.8 · %16.5 / %31.7 / %51.8 (1725) · %0.0 · 18.9 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %12.5 · %8.3 / %0.0 / %91.7 (36) · %33.3 · 12.3 | %29.1 · %23.8 / %0.0 / %76.2 (781) · %14.5 · 20.0 | %91.3 · %86.1 / %0.0 / %13.9 (1390) · %11.6 · 6.8 |
| Darboğaz: Daire | %24.5 | %24.2 | %25.0 |
| Darboğaz: Üçgen | %23.9 | %24.7 | %25.7 |
| Darboğaz: Kare | %25.0 | %27.1 | %23.1 |
| Darboğaz: Artı | %26.6 | %24.1 | %26.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.3 | %38.4 | %36.1 |
| Skorun elektrikten gelen payı | %0.8 | %16.8 | %13.5 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %13.0 | %13.1 |
| Erken çöküş | %0.0 | %0.1 | %0.2 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.04; şans r² = 0.04; beceri ×2.23.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.0 / Üçgen %25.7 / Kare %23.1 / Artı %26.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.23 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %56.9 (ham: tamam %48.0, düşen %24.4, sonda açık %27.6; 10551 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %59.5 (ham: tamam %46.2, düşen %9.9, sonda açık %43.9; 801 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %19.8 (ham: tamam %16.5, düşen %31.7, sonda açık %51.8; 1725 görev; ayrıca 295 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.3 (ham: tamam %86.1, düşen %0.0, sonda açık %13.9; 1390 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (27/5722) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.2 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.20 (144 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.61 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.35 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.1 | ≤ %15.0 | GEÇTİ |

## buyutme-taban-3

Değişiklik: buyutmeTaban=3. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.5 (4.6) | 54.5 (16.6) | 63.8 (19.9) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 51 / 75 | 42 / 60 / 91 |
| Skor en düşük–en yüksek | 14–49 | 20–146 | 20–160 |
| Uzunluk ort. (%99 / en çok) | 45.7 (53 / 61) | 64.5 (100 / 116) | 77.3 (124 / 146) |
| Kusursuz oranı | %0.0 | %11.1 | %10.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 7.1 / 12.4 | 8.4 / 23.9 |
| 10 karoda doğan görev | 1.30 | 1.39 | 1.50 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.9 · %3.5 / %31.4 / %65.0 (4650) · %1.2 · 12.7 | %49.0 · %39.8 / %25.7 / %34.5 (6727) · %0.9 · 10.2 | %61.5 · %52.4 / %23.2 / %24.4 (8412) · %1.1 · 9.7 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %27.4 · %20.1 / %7.5 / %72.4 (493) · %0.0 · 24.8 | %59.6 · %46.7 / %10.2 / %43.1 (645) · %0.0 · 20.0 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.4 / %70.2 (915) · %0.0 · 10.5 | %16.8 · %13.5 / %28.2 / %58.3 (1066) · %0.0 · 20.6 | %19.4 · %16.0 / %31.9 / %52.1 (1387) · %0.0 · 19.6 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %16.7 · %11.4 / %0.0 / %88.6 (35) · %25.0 · 13.0 | %31.0 · %26.3 / %0.0 / %73.7 (665) · %16.6 · 18.6 | %92.5 · %87.3 / %0.0 / %12.7 (1185) · %10.7 · 6.3 |
| Darboğaz: Daire | %24.7 | %23.9 | %24.1 |
| Darboğaz: Üçgen | %24.1 | %25.1 | %26.4 |
| Darboğaz: Kare | %24.8 | %27.0 | %23.1 |
| Darboğaz: Artı | %26.5 | %24.0 | %26.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.6 | %36.3 |
| Skorun elektrikten gelen payı | %0.8 | %16.5 | %13.7 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %13.0 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.04; şans r² = 0.04; beceri ×2.09.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.1 / Üçgen %26.4 / Kare %23.1 / Artı %26.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.09 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %61.5 (ham: tamam %52.4, düşen %23.2, sonda açık %24.4; 8412 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %59.6 (ham: tamam %46.7, düşen %10.2, sonda açık %43.1; 645 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %19.4 (ham: tamam %16.0, düşen %31.9, sonda açık %52.1; 1387 görev; ayrıca 218 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.5 (ham: tamam %87.3, düşen %0.0, sonda açık %12.7; 1185 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %1.0 (47/4934) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.76 (124 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.35 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.31 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |

## buyutme-taban-5

Değişiklik: buyutmeTaban=5. Bot başına 1000 oyun, tohum 1000–1999. Süre 6.9 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.3 (4.5) | 51.5 (14.8) | 59.9 (18.1) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 36 / 49 / 70 | 39 / 57 / 85 |
| Skor en düşük–en yüksek | 14–49 | 20–139 | 20–148 |
| Uzunluk ort. (%99 / en çok) | 45.4 (53 / 53) | 61.5 (95 / 116) | 72.6 (116 / 131) |
| Kusursuz oranı | %0.0 | %10.7 | %10.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.4 | 6.6 / 9.9 | 7.6 / 20.0 |
| 10 karoda doğan görev | 1.30 | 1.36 | 1.48 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.8 · %2.0 / %31.8 / %66.2 (4614) · %0.0 · 14.0 | %42.0 · %33.4 / %28.2 / %38.4 (6372) · %0.3 · 12.5 | %55.6 · %46.4 / %25.1 / %28.5 (7816) · %0.6 · 11.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (348) · %0.0 · 33.0 | %27.1 · %19.6 / %7.0 / %73.3 (469) · %0.0 · 23.7 | %63.3 · %49.7 / %9.2 / %41.1 (584) · %0.0 · 20.6 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.7 / %69.9 (907) · %0.0 · 10.5 | %17.0 · %13.4 / %28.2 / %58.5 (1023) · %0.0 · 19.6 | %18.7 · %15.5 / %32.2 / %52.3 (1305) · %0.0 · 18.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %12.5 · %8.3 / %0.0 / %91.7 (24) · %50.0 · 16.5 | %28.4 · %23.3 / %0.0 / %76.7 (529) · %13.0 · 19.8 | %91.1 · %85.7 / %0.0 / %14.3 (1022) · %11.1 · 6.3 |
| Darboğaz: Daire | %24.6 | %23.5 | %24.6 |
| Darboğaz: Üçgen | %24.0 | %24.8 | %24.8 |
| Darboğaz: Kare | %24.8 | %27.3 | %23.3 |
| Darboğaz: Artı | %26.7 | %24.4 | %27.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.3 | %39.1 | %36.3 |
| Skorun elektrikten gelen payı | %0.8 | %16.4 | %14.0 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.3 | %12.8 | %12.8 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.04; şans r² = 0.05; beceri ×1.98.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.6 / Üçgen %24.8 / Kare %23.3 / Artı %27.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.98 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %55.6 (ham: tamam %46.4, düşen %25.1, sonda açık %28.5; 7816 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %63.3 (ham: tamam %49.7, düşen %9.2, sonda açık %41.1; 584 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %18.7 (ham: tamam %15.5, düşen %32.2, sonda açık %52.3; 1305 görev; ayrıca 199 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.1 (ham: tamam %85.7, düşen %0.0, sonda açık %14.3; 1022 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (21/4121) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.58 (116 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.34 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.8 | ≤ %15.0 | GEÇTİ |

## buyutme-adim-15

Değişiklik: buyutmeAdim=15. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.1 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.5) | 52.0 (15.1) | 60.2 (18.0) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 36 / 49 / 71 | 40 / 57 / 84 |
| Skor en düşük–en yüksek | 14–49 | 20–142 | 20–166 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 53) | 62.0 (95 / 116) | 73.3 (115 / 144) |
| Kusursuz oranı | %0.0 | %10.8 | %10.6 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.7 / 10.3 | 7.8 / 20.5 |
| 10 karoda doğan görev | 1.30 | 1.37 | 1.48 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.6 · %2.6 / %31.6 / %65.8 (4629) · %0.0 · 13.6 | %43.3 · %34.5 / %27.4 / %38.1 (6434) · %0.3 · 12.0 | %56.4 · %46.8 / %24.1 / %29.1 (7931) · %0.4 · 11.1 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (349) · %0.0 · 33.0 | %26.8 · %19.5 / %7.0 / %73.5 (471) · %0.0 · 23.7 | %63.0 · %49.5 / %9.2 / %41.3 (588) · %0.0 · 20.0 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (911) · %0.0 · 10.5 | %17.0 · %13.4 / %28.0 / %58.7 (1033) · %0.0 · 19.7 | %19.8 · %16.4 / %32.0 / %51.6 (1306) · %0.0 · 18.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %15.0 · %10.3 / %0.0 / %89.7 (29) · %33.3 · 12.3 | %29.5 · %24.4 / %0.0 / %75.6 (557) · %16.2 · 19.2 | %92.2 · %87.0 / %0.0 / %13.0 (1039) · %10.6 · 6.4 |
| Darboğaz: Daire | %24.5 | %23.5 | %24.0 |
| Darboğaz: Üçgen | %23.9 | %25.0 | %23.0 |
| Darboğaz: Kare | %24.9 | %27.0 | %24.7 |
| Darboğaz: Artı | %26.7 | %24.5 | %28.2 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.3 | %39.0 | %36.6 |
| Skorun elektrikten gelen payı | %0.8 | %16.5 | %13.7 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.8 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.05; şans r² = 0.06; beceri ×1.98.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.0 / Üçgen %23.0 / Kare %24.7 / Artı %28.2 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.98 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.06 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %56.4 (ham: tamam %46.8, düşen %24.1, sonda açık %29.1; 7931 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %63.0 (ham: tamam %49.5, düşen %9.2, sonda açık %41.3; 588 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %19.8 (ham: tamam %16.4, düşen %32.0, sonda açık %51.6; 1306 görev; ayrıca 208 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.2 (ham: tamam %87.0, düşen %0.0, sonda açık %13.0; 1039 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (16/4218) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.56 (115 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.34 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |

## buyutme-adim-40

Değişiklik: buyutmeAdim=40. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.5 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 53.5 (16.2) | 62.6 (19.9) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 50 / 73 | 41 / 59 / 89 |
| Skor en düşük–en yüksek | 14–49 | 20–146 | 20–172 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 57) | 63.5 (97 / 116) | 75.9 (124 / 166) |
| Kusursuz oranı | %0.0 | %11.0 | %10.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 7.0 / 11.6 | 8.1 / 22.8 |
| 10 karoda doğan görev | 1.30 | 1.38 | 1.50 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4631) · %0.8 · 13.3 | %46.8 · %37.9 / %26.8 / %35.4 (6600) · %0.5 · 11.1 | %59.4 · %50.5 / %24.2 / %25.3 (8238) · %0.9 · 10.2 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %26.8 · %19.5 / %6.8 / %73.7 (486) · %0.0 · 24.0 | %61.1 · %46.6 / %9.7 / %43.7 (638) · %0.0 · 20.1 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (911) · %0.0 · 10.5 | %16.9 · %13.4 / %28.0 / %58.5 (1056) · %0.0 · 20.1 | %19.6 · %16.2 / %31.7 / %52.1 (1370) · %0.0 · 18.7 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.6 · %25.4 / %0.0 / %74.6 (623) · %15.8 · 18.8 | %92.7 · %87.9 / %0.0 / %12.1 (1148) · %10.3 · 6.5 |
| Darboğaz: Daire | %24.6 | %23.4 | %24.8 |
| Darboğaz: Üçgen | %23.9 | %24.8 | %24.7 |
| Darboğaz: Kare | %24.8 | %27.3 | %24.3 |
| Darboğaz: Artı | %26.7 | %24.5 | %26.2 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.8 | %36.4 |
| Skorun elektrikten gelen payı | %0.8 | %16.5 | %13.7 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.04; şans r² = 0.04; beceri ×2.06.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.8 / Üçgen %24.7 / Kare %24.3 / Artı %26.2 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.06 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.4 (ham: tamam %50.5, düşen %24.2, sonda açık %25.3; 8238 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %61.1 (ham: tamam %46.6, düşen %9.7, sonda açık %43.7; 638 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %19.6 (ham: tamam %16.2, düşen %31.7, sonda açık %52.1; 1370 görev; ayrıca 213 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.7 (ham: tamam %87.9, düşen %0.0, sonda açık %12.1; 1148 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.8 (38/4681) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.76 (124 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.35 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.32 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |

## odul-3

Değişiklik: gorevOdul=3. Bot başına 1000 oyun, tohum 1000–1999. Süre 6.1 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.3 (4.5) | 49.0 (12.6) | 53.3 (13.6) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 35 / 47 / 66 | 39 / 51 / 71 |
| Skor en düşük–en yüksek | 14–49 | 20–109 | 20–140 |
| Uzunluk ort. (%99 / en çok) | 45.4 (51 / 54) | 59.0 (83 / 95) | 66.4 (97 / 125) |
| Kusursuz oranı | %0.0 | %10.5 | %10.2 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.4 | 6.2 / 7.8 | 6.7 / 14.7 |
| 10 karoda doğan görev | 1.30 | 1.40 | 1.53 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4617) · %0.8 · 13.3 | %45.7 · %36.3 / %26.7 / %37.0 (6203) · %0.4 · 11.0 | %59.0 · %49.0 / %23.8 / %27.1 (7357) · %0.7 · 9.8 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %26.8 · %19.0 / %7.0 / %74.0 (457) · %0.0 · 22.6 | %63.2 · %47.0 / %8.8 / %44.2 (559) · %0.0 · 18.6 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (907) · %0.0 · 10.5 | %17.3 · %13.3 / %27.7 / %59.1 (1009) · %0.0 · 19.0 | %18.1 · %14.6 / %31.0 / %54.4 (1229) · %0.0 · 16.5 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %28.9 · %22.7 / %0.0 / %77.3 (569) · %17.8 · 15.1 | %91.9 · %84.8 / %0.0 / %15.2 (987) · %11.6 · 5.9 |
| Darboğaz: Daire | %24.7 | %24.6 | %23.9 |
| Darboğaz: Üçgen | %23.9 | %25.5 | %24.4 |
| Darboğaz: Kare | %25.0 | %25.2 | %24.1 |
| Darboğaz: Artı | %26.4 | %24.8 | %27.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.3 | %39.4 | %37.7 |
| Skorun elektrikten gelen payı | %0.8 | %16.2 | %12.8 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.3 | %12.7 | %12.6 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.08; şans r² = 0.09; beceri ×1.76.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.9 / Üçgen %24.4 / Kare %24.1 / Artı %27.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.76 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.09 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.0 (ham: tamam %49.0, düşen %23.8, sonda açık %27.1; 7357 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %63.2 (ham: tamam %47.0, düşen %8.8, sonda açık %44.2; 559 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %18.1 (ham: tamam %14.6, düşen %31.0, sonda açık %54.4; 1229 görev; ayrıca 186 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.9 (ham: tamam %84.8, düşen %0.0, sonda açık %15.2; 987 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (26/4048) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.16 (97 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.25 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.6 | ≤ %15.0 | GEÇTİ |

## odul-5

Değişiklik: gorevOdul=5. Bot başına 1000 oyun, tohum 1000–1999. Süre 9.0 sn.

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

## odul-6

Değişiklik: gorevOdul=6. Bot başına 1000 oyun, tohum 1000–1999. Süre 11.5 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.6 (4.7) | 63.1 (24.6) | 84.7 (36.9) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 38 / 57 / 94 | 45 / 77 / 136 |
| Skor en düşük–en yüksek | 14–50 | 20–207 | 20–250 |
| Uzunluk ort. (%99 / en çok) | 45.8 (57 / 63) | 72.5 (131 / 182) | 97.8 (200 / 248) |
| Kusursuz oranı | %0.0 | %12.0 | %11.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.8 | 8.7 / 18.8 | 11.6 / 41.2 |
| 10 karoda doğan görev | 1.30 | 1.33 | 1.41 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4653) · %0.8 · 13.3 | %44.4 · %36.6 / %27.8 / %35.6 (7302) · %0.4 · 12.6 | %56.6 · %49.4 / %25.7 / %25.0 (10124) · %0.7 · 12.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (352) · %0.0 · 33.0 | %27.1 · %21.0 / %7.9 / %71.2 (534) · %0.0 · 28.8 | %57.7 · %49.8 / %12.3 / %37.9 (773) · %0.0 · 24.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (914) · %0.0 · 10.5 | %17.6 · %14.7 / %28.7 / %56.6 (1130) · %0.0 · 22.6 | %19.8 · %17.3 / %34.0 / %48.7 (1605) · %0.0 · 20.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %13.0 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.3 · %27.1 / %0.0 / %72.9 (671) · %12.6 · 22.3 | %92.1 · %89.9 / %0.0 / %10.1 (1341) · %11.4 · 7.8 |
| Darboğaz: Daire | %24.7 | %24.3 | %25.8 |
| Darboğaz: Üçgen | %24.3 | %24.3 | %24.5 |
| Darboğaz: Kare | %24.7 | %25.8 | %24.3 |
| Darboğaz: Artı | %26.4 | %25.7 | %25.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %37.4 | %34.3 |
| Skorun elektrikten gelen payı | %0.7 | %17.6 | %15.5 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %13.4 | %13.5 |
| Erken çöküş | %0.0 | %0.1 | %0.5 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.01; şans r² = 0.01; beceri ×2.77.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.8 / Üçgen %24.5 / Kare %24.3 / Artı %25.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.77 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.01 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %56.6 (ham: tamam %49.4, düşen %25.7, sonda açık %25.0; 10124 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %57.7 (ham: tamam %49.8, düşen %12.3, sonda açık %37.9; 773 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %19.8 (ham: tamam %17.3, düşen %34.0, sonda açık %48.7; 1605 görev; ayrıca 298 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.1 (ham: tamam %89.9, düşen %0.0, sonda açık %10.1; 1341 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (34/5663) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.5 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×4.44 (200 karo) | ≤ ×3.00 | KALDI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.28 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.44 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.5 | ≤ %15.0 | GEÇTİ |

## hat-gorev-1

Değişiklik: hatGorevTaban=1. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.5 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.5 (4.6) | 53.8 (16.1) | 62.8 (20.0) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 51 / 74 | 41 / 59 / 90 |
| Skor en düşük–en yüksek | 14–49 | 20–142 | 20–199 |
| Uzunluk ort. (%99 / en çok) | 45.6 (53 / 57) | 63.7 (96 / 116) | 76.1 (126 / 158) |
| Kusursuz oranı | %0.0 | %11.0 | %10.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 7.0 / 11.7 | 8.3 / 22.9 |
| 10 karoda doğan görev | 1.30 | 1.38 | 1.50 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4641) · %0.8 · 13.3 | %45.2 · %36.4 / %27.1 / %36.5 (6642) · %0.4 · 11.5 | %58.5 · %49.4 / %24.1 / %26.5 (8289) · %0.7 · 10.7 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %6.5 · %4.3 / %0.6 / %95.1 (350) · %0.0 · 10.7 | %58.2 · %43.2 / %3.1 / %53.7 (486) · %0.0 · 16.1 | %81.1 · %64.0 / %5.3 / %30.7 (636) · %0.0 · 11.1 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.1 (912) · %0.0 · 10.5 | %17.1 · %13.7 / %28.0 / %58.3 (1053) · %0.0 · 20.4 | %18.9 · %16.0 / %33.1 / %51.0 (1360) · %0.0 · 17.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %13.0 · %9.1 / %0.0 / %90.9 (33) · %33.3 · 12.3 | %30.6 · %24.8 / %0.0 / %75.2 (642) · %15.7 · 19.7 | %91.0 · %87.5 / %0.0 / %12.5 (1140) · %11.3 · 6.4 |
| Darboğaz: Daire | %24.6 | %23.7 | %24.3 |
| Darboğaz: Üçgen | %24.0 | %24.5 | %22.9 |
| Darboğaz: Kare | %25.0 | %27.1 | %25.5 |
| Darboğaz: Artı | %26.4 | %24.8 | %27.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.7 | %36.6 |
| Skorun elektrikten gelen payı | %0.8 | %16.5 | %13.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %13.2 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.04; şans r² = 0.05; beceri ×2.06.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.3 / Üçgen %22.9 / Kare %25.5 / Artı %27.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.06 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.5 (ham: tamam %49.4, düşen %24.1, sonda açık %26.5; 8289 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %81.1 (ham: tamam %64.0, düşen %5.3, sonda açık %30.7; 636 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %18.9 (ham: tamam %16.0, düşen %33.1, sonda açık %51.0; 1360 görev; ayrıca 217 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.0 (ham: tamam %87.5, düşen %0.0, sonda açık %12.5; 1140 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (28/4717) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.80 (126 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.35 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.32 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.2 | ≤ %15.0 | GEÇTİ |

## hat-gorev-3

Değişiklik: hatGorevTaban=3. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.3 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 52.6 (15.7) | 61.0 (19.2) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 36 / 49 / 71 | 40 / 58 / 87 |
| Skor en düşük–en yüksek | 14–49 | 20–142 | 20–184 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 57) | 62.6 (96 / 109) | 74.2 (121 / 158) |
| Kusursuz oranı | %0.0 | %10.9 | %10.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.8 / 10.8 | 7.9 / 21.3 |
| 10 karoda doğan görev | 1.30 | 1.37 | 1.49 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4630) · %0.8 · 13.3 | %45.5 · %36.6 / %27.0 / %36.4 (6506) · %0.4 · 11.4 | %58.6 · %49.3 / %24.2 / %26.5 (8038) · %0.6 · 10.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %0.6 / %99.4 (350) · %0.0 · 0.0 | %11.8 · %8.4 / %8.0 / %83.6 (477) · %0.0 · 27.1 | %42.4 · %32.1 / %10.1 / %57.7 (613) · %0.0 · 27.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (911) · %0.0 · 10.5 | %17.2 · %13.6 / %28.0 / %58.4 (1041) · %0.0 · 20.1 | %18.8 · %15.7 / %32.3 / %52.0 (1323) · %0.0 · 17.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.4 · %25.2 / %0.0 / %74.8 (580) · %15.1 · 18.5 | %93.0 · %89.4 / %0.0 / %10.6 (1063) · %11.2 · 6.1 |
| Darboğaz: Daire | %24.6 | %23.3 | %24.0 |
| Darboğaz: Üçgen | %23.9 | %25.0 | %24.2 |
| Darboğaz: Kare | %24.8 | %27.3 | %24.7 |
| Darboğaz: Artı | %26.7 | %24.4 | %27.1 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.9 | %36.8 |
| Skorun elektrikten gelen payı | %0.8 | %16.4 | %13.5 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.8 | %12.8 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.05; şans r² = 0.05; beceri ×2.01.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.0 / Üçgen %24.2 / Kare %24.7 / Artı %27.1 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.01 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.6 (ham: tamam %49.3, düşen %24.2, sonda açık %26.5; 8038 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %42.4 (ham: tamam %32.1, düşen %10.1, sonda açık %57.7; 613 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %18.8 (ham: tamam %15.7, düşen %32.3, sonda açık %52.0; 1323 görev; ayrıca 209 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.0 (ham: tamam %89.4, düşen %0.0, sonda açık %10.6; 1063 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (25/4365) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.69 (121 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.34 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.31 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.8 | ≤ %15.0 | GEÇTİ |

## hat-gorev-adim-25

Değişiklik: hatGorevAdim=25. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.3 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 52.9 (15.8) | 61.3 (19.0) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 36 / 50 / 72 | 40 / 58 / 87 |
| Skor en düşük–en yüksek | 14–49 | 20–142 | 20–184 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 57) | 62.9 (96 / 116) | 74.7 (122 / 158) |
| Kusursuz oranı | %0.0 | %10.9 | %10.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.9 / 11.1 | 8.0 / 21.7 |
| 10 karoda doğan görev | 1.30 | 1.38 | 1.49 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4631) · %0.8 · 13.3 | %45.3 · %36.5 / %27.0 / %36.5 (6539) · %0.4 · 11.4 | %58.5 · %49.2 / %24.2 / %26.6 (8104) · %0.7 · 10.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %25.0 · %17.9 / %6.9 / %75.2 (480) · %0.0 · 24.7 | %53.7 · %41.0 / %9.3 / %49.7 (622) · %0.0 · 21.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (911) · %0.0 · 10.5 | %17.1 · %13.6 / %28.1 / %58.4 (1047) · %0.0 · 20.1 | %19.2 · %16.0 / %32.2 / %51.8 (1331) · %0.0 · 17.9 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.3 · %25.1 / %0.0 / %74.9 (593) · %15.4 · 18.4 | %92.1 · %88.3 / %0.0 / %11.7 (1087) · %11.0 · 6.1 |
| Darboğaz: Daire | %24.6 | %23.7 | %23.9 |
| Darboğaz: Üçgen | %23.9 | %24.5 | %24.2 |
| Darboğaz: Kare | %24.8 | %27.2 | %24.6 |
| Darboğaz: Artı | %26.7 | %24.5 | %27.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.9 | %36.7 |
| Skorun elektrikten gelen payı | %0.8 | %16.5 | %13.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.05; şans r² = 0.05; beceri ×2.02.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.9 / Üçgen %24.2 / Kare %24.6 / Artı %27.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.02 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.5 (ham: tamam %49.2, düşen %24.2, sonda açık %26.6; 8104 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %53.7 (ham: tamam %41.0, düşen %9.3, sonda açık %49.7; 622 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %19.2 (ham: tamam %16.0, düşen %32.2, sonda açık %51.8; 1331 görev; ayrıca 215 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.1 (ham: tamam %88.3, düşen %0.0, sonda açık %11.7; 1087 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (26/4459) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.71 (122 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.35 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.31 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |

## enerji-gorev-0

Değişiklik: enerjiGorev=0. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.9 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.5 (4.6) | 54.4 (15.9) | 65.7 (20.4) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 51 / 75 | 42 / 62 / 94 |
| Skor en düşük–en yüksek | 14–49 | 20–139 | 20–184 |
| Uzunluk ort. (%99 / en çok) | 45.6 (53 / 57) | 64.5 (101 / 116) | 79.5 (129 / 158) |
| Kusursuz oranı | %0.0 | %11.1 | %10.6 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 7.2 / 12.3 | 8.4 / 26.1 |
| 10 karoda doğan görev | 1.30 | 1.40 | 1.54 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.7 · %2.7 / %31.3 / %66.1 (5554) · %2.0 · 12.9 | %44.4 · %36.1 / %27.3 / %36.6 (7797) · %0.4 · 11.7 | %58.0 · %49.2 / %24.4 / %26.3 (10189) · %0.9 · 11.0 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (351) · %0.0 · 33.0 | %26.6 · %19.3 / %7.2 / %73.6 (503) · %0.0 · 23.9 | %59.0 · %46.4 / %10.2 / %43.3 (683) · %0.0 · 19.8 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %10.7 · %7.9 / %0.0 / %92.1 (38) · %33.3 · 12.3 | %30.5 · %25.5 / %0.0 / %74.5 (702) · %16.8 · 19.2 | %91.4 · %87.1 / %0.0 / %12.9 (1361) · %10.6 · 6.4 |
| Darboğaz: Daire | %24.2 | %24.2 | %25.0 |
| Darboğaz: Üçgen | %23.9 | %25.5 | %25.4 |
| Darboğaz: Kare | %25.2 | %26.6 | %23.9 |
| Darboğaz: Artı | %26.7 | %23.8 | %25.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.8 | %36.0 |
| Skorun elektrikten gelen payı | %0.8 | %16.6 | %13.7 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %13.2 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.04; şans r² = 0.04; beceri ×2.16.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.0 / Üçgen %25.4 / Kare %23.9 / Artı %25.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.16 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.0 (ham: tamam %49.2, düşen %24.4, sonda açık %26.3; 10189 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %59.0 (ham: tamam %46.4, düşen %10.2, sonda açık %43.3; 683 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.4 (ham: tamam %87.1, düşen %0.0, sonda açık %12.9; 1361 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.8 (44/5335) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.87 (129 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.31 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.2 | ≤ %15.0 | GEÇTİ |

## enerji-gorev-40

Değişiklik: enerjiGorev=40. Bot başına 1000 oyun, tohum 1000–1999. Süre 6.7 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.3 (4.5) | 51.6 (15.6) | 59.1 (18.8) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 36 / 49 / 71 | 39 / 55 / 85 |
| Skor en düşük–en yüksek | 14–49 | 20–147 | 20–150 |
| Uzunluk ort. (%99 / en çok) | 45.4 (53 / 53) | 61.6 (93 / 116) | 71.2 (113 / 134) |
| Kusursuz oranı | %0.0 | %10.8 | %10.8 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.4 | 6.6 / 9.9 | 7.7 / 18.5 |
| 10 karoda doğan görev | 1.30 | 1.35 | 1.45 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.6 · %2.6 / %32.0 / %65.5 (3752) · %0.0 · 14.4 | %45.9 · %36.6 / %27.3 / %36.1 (5371) · %0.4 · 11.3 | %59.0 · %49.6 / %24.9 / %25.5 (6468) · %0.4 · 10.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %26.5 · %19.2 / %7.4 / %73.5 (475) · %0.0 · 23.1 | %63.9 · %48.6 / %9.7 / %41.6 (586) · %0.0 · 20.1 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.3 · %0.2 / %29.8 / %70.0 (1771) · %0.0 · 10.5 | %18.3 · %14.5 / %27.3 / %58.2 (1995) · %0.0 · 19.0 | %20.0 · %16.6 / %31.4 / %52.1 (2439) · %0.0 · 18.0 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %23.1 · %15.0 / %0.0 / %85.0 (20) · %33.3 · 12.3 | %32.6 · %27.4 / %0.0 / %72.6 (504) · %16.7 · 17.8 | %90.3 · %85.0 / %0.0 / %15.0 (859) · %11.9 · 5.9 |
| Darboğaz: Daire | %24.5 | %24.2 | %23.2 |
| Darboğaz: Üçgen | %23.9 | %25.3 | %24.8 |
| Darboğaz: Kare | %25.0 | %26.3 | %26.2 |
| Darboğaz: Artı | %26.6 | %24.2 | %25.8 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.9 | %37.2 |
| Skorun elektrikten gelen payı | %0.8 | %16.4 | %14.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.3 | %12.8 | %12.7 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.04; şans r² = 0.05; beceri ×1.95.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.2 / Üçgen %24.8 / Kare %26.2 / Artı %25.8 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.95 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.0 (ham: tamam %49.6, düşen %24.9, sonda açık %25.5; 6468 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %63.9 (ham: tamam %48.6, düşen %9.7, sonda açık %41.6; 586 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %20.0 (ham: tamam %16.6, düşen %31.4, sonda açık %52.1; 2439 görev; ayrıca 424 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %90.3 (ham: tamam %85.0, düşen %0.0, sonda açık %15.0; 859 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.3 (13/3896) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.51 (113 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.33 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.32 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.7 | ≤ %15.0 | GEÇTİ |

## bayrak-50

Değişiklik: bayrak=50. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.7 sn.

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

## bayrak-75

Değişiklik: bayrak=75. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.5 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 54.2 (17.1) | 71.4 (25.4) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 51 / 76 | 43 / 67 / 106 |
| Skor en düşük–en yüksek | 14–49 | 20–152 | 20–184 |
| Uzunluk ort. (%99 / en çok) | 45.6 (53 / 61) | 64.2 (105 / 134) | 85.3 (151 / 170) |
| Kusursuz oranı | %0.0 | %11.1 | %9.6 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 7.1 / 12.1 | 8.2 / 32.1 |
| 10 karoda doğan görev | 1.31 | 1.48 | 1.70 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.6 (4617) · %0.8 · 13.2 | %45.6 · %37.0 / %27.4 / %35.6 (6261) · %0.4 · 11.6 | %56.7 · %48.8 / %27.0 / %24.2 (8862) · %0.8 · 11.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (348) · %0.0 · 33.0 | %28.1 · %21.1 / %7.2 / %71.7 (459) · %0.0 · 25.4 | %60.7 · %49.6 / %11.9 / %38.5 (680) · %0.0 · 22.0 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.1 (910) · %0.0 · 10.5 | %16.7 · %13.7 / %29.5 / %56.9 (988) · %0.0 · 20.4 | %19.0 · %16.4 / %37.7 / %45.9 (1443) · %0.0 · 20.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %17.9 · %13.2 / %0.0 / %86.8 (91) · %25.0 · 15.0 | %31.0 · %25.6 / %0.0 / %74.4 (1815) · %12.7 · 20.1 | %93.5 · %89.2 / %0.0 / %10.8 (3511) · %11.6 · 6.9 |
| Darboğaz: Daire | %24.6 | %24.4 | %24.2 |
| Darboğaz: Üçgen | %23.9 | %24.5 | %26.1 |
| Darboğaz: Kare | %24.7 | %27.1 | %25.0 |
| Darboğaz: Artı | %26.8 | %24.0 | %24.8 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.8 | %34.0 |
| Skorun elektrikten gelen payı | %0.8 | %16.7 | %14.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %13.0 | %13.0 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.03; şans r² = 0.03; beceri ×2.35.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.2 / Üçgen %26.1 / Kare %25.0 / Artı %24.8 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.35 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %56.7 (ham: tamam %48.8, düşen %27.0, sonda açık %24.2; 8862 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %60.7 (ham: tamam %49.6, düşen %11.9, sonda açık %38.5; 680 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %19.0 (ham: tamam %16.4, düşen %37.7, sonda açık %45.9; 1443 görev; ayrıca 216 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.5 (ham: tamam %89.2, düşen %0.0, sonda açık %10.8; 3511 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (35/4896) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.36 (151 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.29 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.36 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |

## enerji-150

Değişiklik: enerji=150. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.3 (4.5) | 49.1 (13.1) | 58.1 (16.7) |
| Skor %10 / ortanca / %90 | 24 / 30 / 36 | 35 / 47 / 66 | 39 / 56 / 81 |
| Skor en düşük–en yüksek | 13–46 | 20–109 | 23–158 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 57) | 63.0 (99 / 106) | 75.2 (123 / 159) |
| Kusursuz oranı | %0.0 | %11.0 | %10.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.9 / 11.1 | 8.0 / 22.2 |
| 10 karoda doğan görev | 1.30 | 1.38 | 1.49 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4631) · %0.8 · 13.3 | %45.5 · %36.7 / %27.0 / %36.3 (6539) · %0.7 · 11.6 | %58.7 · %49.5 / %24.2 / %26.3 (8152) · %0.7 · 10.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %27.5 · %19.6 / %8.3 / %72.1 (480) · %0.0 · 24.6 | %63.3 · %48.9 / %8.3 / %42.8 (624) · %0.0 · 20.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (911) · %0.0 · 10.5 | %17.5 · %14.1 / %29.5 / %56.4 (1032) · %0.0 · 20.5 | %20.4 · %17.1 / %32.6 / %50.3 (1349) · %0.0 · 18.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %26.6 · %21.9 / %0.0 / %78.1 (616) · %14.8 · 19.6 | %91.9 · %87.5 / %0.0 / %12.5 (1106) · %11.7 · 6.4 |
| Darboğaz: Daire | %24.6 | %24.0 | %23.7 |
| Darboğaz: Üçgen | %23.8 | %25.0 | %24.8 |
| Darboğaz: Kare | %24.8 | %27.0 | %25.1 |
| Darboğaz: Artı | %26.9 | %24.0 | %26.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.1 | %30.3 | %28.5 |
| Skorun elektrikten gelen payı | %0.3 | %11.0 | %8.8 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.8 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.05; şans r² = 0.05; beceri ×1.92.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.7 / Üçgen %24.8 / Kare %25.1 / Artı %26.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.92 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.7 (ham: tamam %49.5, düşen %24.2, sonda açık %26.3; 8152 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %63.3 (ham: tamam %48.9, düşen %8.3, sonda açık %42.8; 624 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %20.4 (ham: tamam %17.1, düşen %32.6, sonda açık %50.3; 1349 görev; ayrıca 216 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.9 (ham: tamam %87.5, düşen %0.0, sonda açık %12.5; 1106 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (30/4573) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.73 (123 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.35 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |

## enerji-300

Değişiklik: enerji=300. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.4 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.6 (4.6) | 59.9 (23.2) | 67.7 (24.9) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 38 / 54 / 89 | 42 / 62 / 102 |
| Skor en düşük–en yüksek | 15–50 | 20–201 | 20–236 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 57) | 63.0 (95 / 116) | 74.9 (124 / 158) |
| Kusursuz oranı | %0.0 | %10.9 | %10.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.9 / 11.1 | 8.0 / 21.9 |
| 10 karoda doğan görev | 1.30 | 1.38 | 1.49 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4631) · %0.8 · 13.3 | %45.3 · %36.5 / %27.1 / %36.4 (6540) · %0.4 · 11.4 | %58.5 · %49.3 / %24.1 / %26.6 (8124) · %0.6 · 10.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %27.5 · %19.8 / %6.7 / %73.5 (479) · %0.0 · 24.1 | %61.2 · %47.1 / %9.3 / %43.6 (626) · %0.0 · 20.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (911) · %0.0 · 10.5 | %17.3 · %13.7 / %27.9 / %58.4 (1045) · %0.0 · 20.2 | %18.9 · %15.8 / %32.5 / %51.7 (1345) · %0.0 · 18.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.4 · %25.1 / %0.0 / %74.9 (602) · %15.2 · 18.9 | %91.5 · %87.2 / %0.0 / %12.8 (1100) · %10.8 · 6.2 |
| Darboğaz: Daire | %24.6 | %23.8 | %24.1 |
| Darboğaz: Üçgen | %24.0 | %24.3 | %23.5 |
| Darboğaz: Kare | %24.5 | %27.1 | %24.4 |
| Darboğaz: Artı | %27.0 | %24.9 | %28.0 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.8 | %49.9 | %48.0 |
| Skorun elektrikten gelen payı | %1.2 | %23.4 | %19.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %12.9 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.03; şans r² = 0.03; beceri ×2.22.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.1 / Üçgen %23.5 / Kare %24.4 / Artı %28.0 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.22 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.5 (ham: tamam %49.3, düşen %24.1, sonda açık %26.6; 8124 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %61.2 (ham: tamam %47.1, düşen %9.3, sonda açık %43.6; 626 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %18.9 (ham: tamam %15.8, düşen %32.5, sonda açık %51.7; 1345 görev; ayrıca 216 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.5 (ham: tamam %87.2, düşen %0.0, sonda açık %12.8; 1100 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (25/4509) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.76 (124 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.35 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.37 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |

## enerji-yumusak

Enerji görevi: grubun bir karosunda herhangi bir Şimşek kenarı yeter (aktif olması gerekmez).

Değişiklik: enerjiKosul=1. Bot başına 1000 oyun, tohum 1000–1999. Süre 9.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 53.6 (16.0) | 65.6 (21.1) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 51 / 73 | 42 / 62 / 94 |
| Skor en düşük–en yüksek | 14–49 | 20–142 | 20–184 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 57) | 63.5 (98 / 116) | 79.3 (132 / 158) |
| Kusursuz oranı | %0.0 | %11.0 | %10.8 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 7.0 / 11.6 | 8.5 / 25.8 |
| 10 karoda doğan görev | 1.30 | 1.38 | 1.51 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4645) · %0.8 · 13.3 | %45.4 · %36.5 / %26.9 / %36.5 (6677) · %0.4 · 11.5 | %58.6 · %49.5 / %23.7 / %26.8 (8819) · %0.7 · 11.0 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %27.3 · %19.8 / %7.0 / %73.3 (486) · %0.0 · 23.8 | %60.0 · %47.6 / %9.7 / %42.7 (660) · %0.0 · 20.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (901) · %0.0 · 11.3 | %25.1 · %20.2 / %27.5 / %52.3 (1008) · %0.0 · 16.9 | %62.2 · %55.2 / %22.8 / %22.0 (1327) · %0.0 · 13.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.6 · %25.7 / %0.0 / %74.3 (604) · %16.1 · 18.9 | %90.9 · %86.3 / %0.0 / %13.7 (1206) · %11.0 · 6.4 |
| Darboğaz: Daire | %24.5 | %23.3 | %23.9 |
| Darboğaz: Üçgen | %24.0 | %25.0 | %25.5 |
| Darboğaz: Kare | %24.8 | %27.4 | %23.7 |
| Darboğaz: Artı | %26.7 | %24.3 | %26.8 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.8 | %36.2 |
| Skorun elektrikten gelen payı | %0.8 | %16.5 | %13.5 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %13.0 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.02; şans r² = 0.03; beceri ×2.16.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.9 / Üçgen %25.5 / Kare %23.7 / Artı %26.8 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.16 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.6 (ham: tamam %49.5, düşen %23.7, sonda açık %26.8; 8819 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %60.0 (ham: tamam %47.6, düşen %9.7, sonda açık %42.7; 660 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %62.2 (ham: tamam %55.2, düşen %22.8, sonda açık %22.0; 1327 görev; ayrıca 319 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %90.9 (ham: tamam %86.3, düşen %0.0, sonda açık %13.7; 1206 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (30/5410) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.93 (132 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.36 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.32 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |

## enerji-odul-8

Enerji görevi zor kalır ama ödülü 8 karo.

Değişiklik: enerjiOdul=8. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.4 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 53.8 (16.8) | 63.1 (20.7) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 36 / 51 / 75 | 40 / 59 / 91 |
| Skor en düşük–en yüksek | 14–49 | 20–158 | 20–184 |
| Uzunluk ort. (%99 / en çok) | 45.6 (53 / 57) | 63.8 (99 / 116) | 76.3 (127 / 158) |
| Kusursuz oranı | %0.0 | %11.0 | %10.8 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 7.0 / 11.8 | 8.2 / 23.1 |
| 10 karoda doğan görev | 1.30 | 1.37 | 1.49 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4631) · %0.8 · 13.3 | %45.3 · %36.5 / %27.0 / %36.5 (6607) · %0.4 · 11.5 | %58.4 · %49.3 / %24.2 / %26.5 (8254) · %0.7 · 10.7 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %27.1 · %19.8 / %7.0 / %73.1 (484) · %0.0 · 24.3 | %61.1 · %47.3 / %9.4 / %43.4 (641) · %0.0 · 20.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (911) · %0.0 · 10.5 | %17.0 · %13.5 / %28.0 / %58.5 (1059) · %0.0 · 20.1 | %18.8 · %15.9 / %32.7 / %51.5 (1356) · %0.0 · 18.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.4 · %25.4 / %0.0 / %74.6 (602) · %15.0 · 19.2 | %91.5 · %87.3 / %0.0 / %12.7 (1116) · %11.0 · 6.3 |
| Darboğaz: Daire | %24.6 | %23.6 | %23.5 |
| Darboğaz: Üçgen | %23.9 | %24.8 | %23.5 |
| Darboğaz: Kare | %24.8 | %27.1 | %25.1 |
| Darboğaz: Artı | %26.7 | %24.5 | %27.9 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.8 | %36.4 |
| Skorun elektrikten gelen payı | %0.8 | %16.5 | %13.5 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %13.0 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.04; şans r² = 0.05; beceri ×2.07.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.5 / Üçgen %23.5 / Kare %25.1 / Artı %27.9 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.07 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.4 (ham: tamam %49.3, düşen %24.2, sonda açık %26.5; 8254 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %61.1 (ham: tamam %47.3, düşen %9.4, sonda açık %43.4; 641 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %18.8 (ham: tamam %15.9, düşen %32.7, sonda açık %51.5; 1356 görev; ayrıca 220 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.5 (ham: tamam %87.3, düşen %0.0, sonda açık %12.7; 1116 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (27/4584) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.82 (127 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.34 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.33 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |

## enerji-yumusak-odul-3

Yumuşak Enerji koşulu, ödülü 3 (kolaylaştığı için).

Değişiklik: enerjiKosul=1, enerjiOdul=3. Bot başına 1000 oyun, tohum 1000–1999. Süre 9.4 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 53.3 (15.8) | 64.4 (20.4) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 50 / 73 | 42 / 61 / 93 |
| Skor en düşük–en yüksek | 14–49 | 20–139 | 20–184 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 57) | 63.3 (96 / 116) | 78.1 (130 / 158) |
| Kusursuz oranı | %0.0 | %10.9 | %10.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.9 / 11.3 | 8.4 / 24.7 |
| 10 karoda doğan görev | 1.30 | 1.38 | 1.52 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4645) · %0.8 · 13.3 | %45.5 · %36.6 / %26.9 / %36.5 (6646) · %0.4 · 11.5 | %58.7 · %49.6 / %23.7 / %26.8 (8691) · %0.7 · 10.9 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %27.4 · %19.8 / %7.0 / %73.1 (484) · %0.0 · 23.8 | %61.3 · %47.9 / %9.5 / %42.7 (654) · %0.0 · 20.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (901) · %0.0 · 11.3 | %25.1 · %20.2 / %27.5 / %52.3 (1008) · %0.0 · 16.9 | %61.7 · %54.7 / %22.9 / %22.4 (1310) · %0.0 · 13.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.4 · %25.4 / %0.0 / %74.6 (603) · %15.7 · 18.9 | %91.1 · %86.0 / %0.0 / %14.0 (1195) · %10.9 · 6.3 |
| Darboğaz: Daire | %24.5 | %23.7 | %24.0 |
| Darboğaz: Üçgen | %24.0 | %24.7 | %25.9 |
| Darboğaz: Kare | %24.8 | %27.4 | %23.4 |
| Darboğaz: Artı | %26.7 | %24.2 | %26.8 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.8 | %36.2 |
| Skorun elektrikten gelen payı | %0.8 | %16.6 | %13.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %13.0 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.03; şans r² = 0.03; beceri ×2.12.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.0 / Üçgen %25.9 / Kare %23.4 / Artı %26.8 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.12 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.7 (ham: tamam %49.6, düşen %23.7, sonda açık %26.8; 8691 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %61.3 (ham: tamam %47.9, düşen %9.5, sonda açık %42.7; 654 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %61.7 (ham: tamam %54.7, düşen %22.9, sonda açık %22.4; 1310 görev; ayrıca 322 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.1 (ham: tamam %86.0, düşen %0.0, sonda açık %14.0; 1195 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (29/5338) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.89 (130 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.36 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.32 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |

## bayrak-odul-2

Bayrak ödülü 2 karo (kolay görev az öder).

Değişiklik: bayrakOdul=2. Bot başına 1000 oyun, tohum 1000–1999. Süre 6.9 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 52.5 (15.4) | 58.5 (16.6) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 36 / 50 / 71 | 40 / 56 / 81 |
| Skor en düşük–en yüksek | 14–49 | 20–142 | 20–156 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 55) | 62.6 (94 / 108) | 71.7 (111 / 142) |
| Kusursuz oranı | %0.0 | %10.9 | %10.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.8 / 10.7 | 7.5 / 19.3 |
| 10 karoda doğan görev | 1.30 | 1.38 | 1.51 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4631) · %0.8 · 13.3 | %45.4 · %36.5 / %27.0 / %36.6 (6511) · %0.4 · 11.4 | %58.8 · %49.4 / %24.0 / %26.6 (7847) · %0.6 · 10.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %27.6 · %20.0 / %6.9 / %73.1 (475) · %0.0 · 24.0 | %61.9 · %47.6 / %9.1 / %43.3 (594) · %0.0 · 19.8 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (911) · %0.0 · 10.5 | %17.1 · %13.5 / %28.2 / %58.3 (1043) · %0.0 · 19.8 | %18.3 · %14.9 / %31.9 / %53.2 (1299) · %0.0 · 17.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.4 · %25.2 / %0.0 / %74.8 (595) · %15.3 · 19.0 | %91.7 · %86.9 / %0.0 / %13.1 (1062) · %10.8 · 6.2 |
| Darboğaz: Daire | %24.6 | %23.6 | %24.4 |
| Darboğaz: Üçgen | %23.9 | %24.7 | %24.7 |
| Darboğaz: Kare | %24.8 | %27.2 | %23.8 |
| Darboğaz: Artı | %26.7 | %24.5 | %27.1 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.9 | %36.9 |
| Skorun elektrikten gelen payı | %0.8 | %16.5 | %13.1 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.8 | %12.8 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.06; şans r² = 0.06; beceri ×1.92.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.4 / Üçgen %24.7 / Kare %23.8 / Artı %27.1 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.92 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.06 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.8 (ham: tamam %49.4, düşen %24.0, sonda açık %26.6; 7847 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %61.9 (ham: tamam %47.6, düşen %9.1, sonda açık %43.3; 594 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %18.3 (ham: tamam %14.9, düşen %31.9, sonda açık %53.2; 1299 görev; ayrıca 206 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.7 (ham: tamam %86.9, düşen %0.0, sonda açık %13.1; 1062 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (25/4351) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.47 (111 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.36 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.28 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.8 | ≤ %15.0 | GEÇTİ |

## bayrak-odul-2-olasilik-50

Bayrak ödülü 2, olasılığı yeniden %50 (daha sık ama ucuz).

Değişiklik: bayrak=50, bayrakOdul=2. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.0 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 52.7 (15.5) | 59.9 (17.1) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 36 / 50 / 72 | 40 / 57 / 82 |
| Skor en düşük–en yüksek | 14–49 | 20–132 | 20–138 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 57) | 62.8 (94 / 111) | 73.2 (117 / 138) |
| Kusursuz oranı | %0.0 | %10.9 | %9.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.9 / 10.9 | 7.1 / 21.1 |
| 10 karoda doğan görev | 1.30 | 1.44 | 1.61 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4625) · %0.8 · 13.2 | %45.6 · %36.9 / %27.3 / %35.8 (6336) · %0.4 · 11.5 | %58.5 · %49.2 / %24.5 / %26.3 (7888) · %0.6 · 10.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (348) · %0.0 · 33.0 | %27.8 · %20.3 / %7.0 / %72.7 (458) · %0.0 · 23.9 | %61.7 · %48.4 / %10.5 / %41.1 (593) · %0.0 · 19.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (911) · %0.0 · 10.5 | %17.1 · %13.7 / %28.5 / %57.7 (1013) · %0.0 · 19.6 | %19.9 · %16.2 / %33.6 / %50.2 (1307) · %0.0 · 19.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %15.4 · %10.5 / %0.0 / %89.5 (57) · %50.0 · 11.3 | %30.8 · %25.2 / %0.0 / %74.8 (1211) · %12.5 · 19.5 | %92.8 · %87.6 / %0.0 / %12.4 (2031) · %10.8 · 6.2 |
| Darboğaz: Daire | %24.6 | %23.8 | %23.8 |
| Darboğaz: Üçgen | %24.0 | %25.0 | %25.6 |
| Darboğaz: Kare | %24.8 | %27.0 | %24.8 |
| Darboğaz: Artı | %26.7 | %24.2 | %25.9 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %39.0 | %35.8 |
| Skorun elektrikten gelen payı | %0.8 | %16.6 | %13.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.8 | %12.7 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.06; şans r² = 0.06; beceri ×1.97.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.8 / Üçgen %25.6 / Kare %24.8 / Artı %25.9 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.97 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.06 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.5 (ham: tamam %49.2, düşen %24.5, sonda açık %26.3; 7888 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %61.7 (ham: tamam %48.4, düşen %10.5, sonda açık %41.1; 593 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %19.9 (ham: tamam %16.2, düşen %33.6, sonda açık %50.2; 1307 görev; ayrıca 196 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.8 (ham: tamam %87.6, düşen %0.0, sonda açık %12.4; 2031 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (25/4379) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.60 (117 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.34 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.7 | ≤ %15.0 | GEÇTİ |

## bayrak-odul-1-olasilik-50

Değişiklik: bayrak=50, bayrakOdul=1. Bot başına 1000 oyun, tohum 1000–1999. Süre 6.7 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 52.2 (14.8) | 57.3 (15.3) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 36 / 49 / 71 | 40 / 55 / 77 |
| Skor en düşük–en yüksek | 14–49 | 20–132 | 20–130 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 55) | 62.3 (92 / 107) | 70.4 (104 / 122) |
| Kusursuz oranı | %0.0 | %10.9 | %9.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.8 / 10.5 | 6.8 / 18.6 |
| 10 karoda doğan görev | 1.30 | 1.44 | 1.62 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4625) · %0.8 · 13.2 | %45.5 · %36.8 / %27.2 / %36.0 (6302) · %0.4 · 11.4 | %58.7 · %49.1 / %24.3 / %26.6 (7622) · %0.6 · 10.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (348) · %0.0 · 33.0 | %28.2 · %20.4 / %6.8 / %72.8 (456) · %0.0 · 23.9 | %61.7 · %47.7 / %9.9 / %42.4 (576) · %0.0 · 18.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (911) · %0.0 · 10.5 | %17.4 · %13.8 / %28.2 / %58.0 (1010) · %0.0 · 19.6 | %19.7 · %15.9 / %32.6 / %51.6 (1268) · %0.0 · 18.5 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %15.4 · %10.5 / %0.0 / %89.5 (57) · %50.0 · 11.3 | %30.6 · %25.0 / %0.0 / %75.0 (1198) · %12.7 · 19.2 | %92.0 · %86.7 / %0.0 / %13.3 (1957) · %11.0 · 6.2 |
| Darboğaz: Daire | %24.6 | %23.9 | %23.5 |
| Darboğaz: Üçgen | %24.0 | %24.7 | %24.6 |
| Darboğaz: Kare | %24.8 | %27.1 | %25.1 |
| Darboğaz: Artı | %26.7 | %24.3 | %26.9 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %39.1 | %35.9 |
| Skorun elektrikten gelen payı | %0.8 | %16.5 | %13.1 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.8 | %12.6 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.07; şans r² = 0.07; beceri ×1.88.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.5 / Üçgen %24.6 / Kare %25.1 / Artı %26.9 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.88 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.07 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.7 (ham: tamam %49.1, düşen %24.3, sonda açık %26.6; 7622 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %61.7 (ham: tamam %47.7, düşen %9.9, sonda açık %42.4; 576 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %19.7 (ham: tamam %15.9, düşen %32.6, sonda açık %51.6; 1268 görev; ayrıca 183 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.0 (ham: tamam %86.7, düşen %0.0, sonda açık %13.3; 1957 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (23/4220) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.31 (104 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.34 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.27 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.6 | ≤ %15.0 | GEÇTİ |

## odul-azalma-30

Görev ödülü her 30 konan karoda 1 azalır (en az 2).

Değişiklik: odulAzalmaAdim=30. Bot başına 1000 oyun, tohum 1000–1999. Süre 6.3 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.5) | 50.6 (13.6) | 55.4 (14.1) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 36 / 48 / 69 | 39 / 54 / 75 |
| Skor en düşük–en yüksek | 14–49 | 20–122 | 20–117 |
| Uzunluk ort. (%99 / en çok) | 45.5 (52 / 54) | 60.6 (86 / 92) | 68.6 (99 / 104) |
| Kusursuz oranı | %0.0 | %10.6 | %10.3 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.4 / 9.1 | 7.1 / 16.5 |
| 10 karoda doğan görev | 1.30 | 1.39 | 1.52 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4628) · %0.8 · 13.3 | %45.8 · %36.6 / %26.8 / %36.5 (6322) · %0.4 · 11.1 | %59.1 · %49.3 / %23.9 / %26.8 (7553) · %0.7 · 10.1 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %26.9 · %19.6 / %7.1 / %73.3 (465) · %0.0 · 23.4 | %62.8 · %48.2 / %9.2 / %42.6 (566) · %0.0 · 19.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.6 / %70.0 (910) · %0.0 · 10.5 | %17.0 · %13.3 / %27.8 / %58.9 (1023) · %0.0 · 19.0 | %18.4 · %14.9 / %31.2 / %53.9 (1261) · %0.0 · 16.6 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %29.4 · %23.4 / %0.0 / %76.6 (582) · %16.9 · 16.3 | %92.0 · %83.9 / %0.0 / %16.1 (1028) · %11.4 · 5.9 |
| Darboğaz: Daire | %24.5 | %23.4 | %24.3 |
| Darboğaz: Üçgen | %23.8 | %25.1 | %24.2 |
| Darboğaz: Kare | %25.0 | %26.4 | %24.0 |
| Darboğaz: Artı | %26.7 | %25.0 | %27.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %39.1 | %37.3 |
| Skorun elektrikten gelen payı | %0.8 | %16.3 | %13.0 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.7 | %12.7 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.09; şans r² = 0.10; beceri ×1.82.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.3 / Üçgen %24.2 / Kare %24.0 / Artı %27.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.82 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.10 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.1 (ham: tamam %49.3, düşen %23.9, sonda açık %26.8; 7553 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %62.8 (ham: tamam %48.2, düşen %9.2, sonda açık %42.6; 566 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %18.4 (ham: tamam %14.9, düşen %31.2, sonda açık %53.9; 1261 görev; ayrıca 195 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.0 (ham: tamam %83.9, düşen %0.0, sonda açık %16.1; 1028 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (26/4187) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.20 (99 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.25 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.7 | ≤ %15.0 | GEÇTİ |

## odul-azalma-20

Değişiklik: odulAzalmaAdim=20. Bot başına 1000 oyun, tohum 1000–1999. Süre 5.9 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.3 (4.5) | 48.8 (12.3) | 52.6 (12.7) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 35 / 47 / 65 | 38 / 51 / 70 |
| Skor en düşük–en yüksek | 14–49 | 20–109 | 20–106 |
| Uzunluk ort. (%99 / en çok) | 45.5 (51 / 54) | 58.8 (80 / 86) | 65.4 (90 / 101) |
| Kusursuz oranı | %0.0 | %10.4 | %10.1 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.4 | 6.1 / 7.7 | 6.6 / 13.8 |
| 10 karoda doğan görev | 1.30 | 1.39 | 1.53 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4622) · %0.8 · 13.3 | %45.7 · %36.4 / %26.9 / %36.7 (6167) · %0.4 · 11.0 | %59.5 · %49.2 / %23.8 / %27.0 (7250) · %0.7 · 9.8 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %27.3 · %19.5 / %7.0 / %73.5 (456) · %0.0 · 22.6 | %63.0 · %47.2 / %9.0 / %43.8 (544) · %0.0 · 18.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (907) · %0.0 · 10.5 | %17.5 · %13.4 / %27.6 / %58.9 (1006) · %0.0 · 19.0 | %18.3 · %14.7 / %31.0 / %54.3 (1212) · %0.0 · 16.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %29.4 · %22.8 / %0.0 / %77.2 (567) · %17.8 · 15.4 | %93.1 · %83.9 / %0.0 / %16.1 (974) · %11.8 · 5.8 |
| Darboğaz: Daire | %24.6 | %23.6 | %24.3 |
| Darboğaz: Üçgen | %23.8 | %25.8 | %24.9 |
| Darboğaz: Kare | %25.0 | %25.2 | %24.2 |
| Darboğaz: Artı | %26.6 | %25.5 | %26.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.3 | %39.4 | %37.5 |
| Skorun elektrikten gelen payı | %0.8 | %16.2 | %12.8 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.7 | %12.6 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.10; şans r² = 0.11; beceri ×1.73.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.3 / Üçgen %24.9 / Kare %24.2 / Artı %26.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.73 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.11 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.5 (ham: tamam %49.2, düşen %23.8, sonda açık %27.0; 7250 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %63.0 (ham: tamam %47.2, düşen %9.0, sonda açık %43.8; 544 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %18.3 (ham: tamam %14.7, düşen %31.0, sonda açık %54.3; 1212 görev; ayrıca 185 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.1 (ham: tamam %83.9, düşen %0.0, sonda açık %16.1; 974 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (25/4002) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.00 (90 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.24 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.6 | ≤ %15.0 | GEÇTİ |

## odul-5-azalma-25

Ödül 5'ten başlar, her 25 karoda 1 azalır (erken oyunda cömert, kartopu sınırlı).

Değişiklik: gorevOdul=5, odulAzalmaAdim=25. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.1 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.5 (4.6) | 53.5 (15.8) | 60.8 (16.9) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 51 / 73 | 41 / 59 / 84 |
| Skor en düşük–en yüksek | 14–50 | 20–139 | 20–140 |
| Uzunluk ort. (%99 / en çok) | 45.6 (54 / 57) | 63.5 (95 / 109) | 74.2 (110 / 125) |
| Kusursuz oranı | %0.0 | %11.0 | %10.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 7.0 / 11.5 | 7.9 / 21.3 |
| 10 karoda doğan görev | 1.30 | 1.37 | 1.49 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4636) · %0.8 · 13.3 | %45.2 · %36.4 / %27.2 / %36.4 (6596) · %0.4 · 11.5 | %58.6 · %49.5 / %24.1 / %26.3 (8029) · %0.7 · 10.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %27.0 · %20.0 / %7.1 / %73.0 (481) · %0.0 · 24.3 | %61.6 · %47.7 / %9.3 / %43.0 (612) · %0.0 · 19.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.1 (912) · %0.0 · 10.5 | %17.1 · %13.7 / %28.1 / %58.2 (1049) · %0.0 · 20.1 | %18.8 · %15.6 / %32.2 / %52.2 (1339) · %0.0 · 17.6 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %31.4 · %25.5 / %0.0 / %74.5 (601) · %15.0 · 19.5 | %91.7 · %85.9 / %0.0 / %14.1 (1091) · %11.1 · 6.2 |
| Darboğaz: Daire | %24.6 | %24.1 | %24.8 |
| Darboğaz: Üçgen | %24.2 | %24.3 | %24.1 |
| Darboğaz: Kare | %24.7 | %27.1 | %24.5 |
| Darboğaz: Artı | %26.6 | %24.5 | %26.6 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.8 | %36.8 |
| Skorun elektrikten gelen payı | %0.7 | %16.5 | %13.5 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %12.9 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.06; şans r² = 0.07; beceri ×2.00.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.8 / Üçgen %24.1 / Kare %24.5 / Artı %26.6 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.00 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.07 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.6 (ham: tamam %49.5, düşen %24.1, sonda açık %26.3; 8029 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %61.6 (ham: tamam %47.7, düşen %9.3, sonda açık %43.0; 612 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %18.8 (ham: tamam %15.6, düşen %32.2, sonda açık %52.2; 1339 görev; ayrıca 210 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.7 (ham: tamam %85.9, düşen %0.0, sonda açık %14.1; 1091 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (26/4479) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.44 (110 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.35 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.28 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |

## kural-paketi-1

Yumuşak Enerji + bayrak ödülü 2.

Değişiklik: bayrakOdul=2, enerjiKosul=1. Bot başına 1000 oyun, tohum 1000–1999. Süre 9.0 sn.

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

## kural-paketi-2

Yumuşak Enerji (ödül 3) + bayrak ödülü 2, olasılığı %50.

Değişiklik: bayrak=50, bayrakOdul=2, enerjiKosul=1, enerjiOdul=3. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 53.1 (15.6) | 61.8 (17.5) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 50 / 73 | 41 / 59 / 86 |
| Skor en düşük–en yüksek | 14–49 | 20–132 | 20–135 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 57) | 63.0 (95 / 111) | 75.6 (117 / 130) |
| Kusursuz oranı | %0.0 | %11.0 | %9.6 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.9 / 11.1 | 7.3 / 23.4 |
| 10 karoda doğan görev | 1.31 | 1.44 | 1.64 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4639) · %0.8 · 13.2 | %45.7 · %37.0 / %27.2 / %35.8 (6432) · %0.4 · 11.5 | %57.9 · %49.0 / %24.7 / %26.3 (8358) · %0.6 · 10.7 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (348) · %0.0 · 33.0 | %27.6 · %20.3 / %7.1 / %72.6 (463) · %0.0 · 23.7 | %60.6 · %49.3 / %10.2 / %40.5 (617) · %0.0 · 19.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (901) · %0.0 · 11.3 | %25.1 · %20.6 / %28.0 / %51.5 (973) · %0.0 · 16.7 | %60.1 · %52.6 / %24.3 / %23.2 (1282) · %0.0 · 13.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %15.4 · %10.5 / %0.0 / %89.5 (57) · %50.0 · 11.3 | %30.8 · %25.1 / %0.0 / %74.9 (1229) · %12.3 · 19.5 | %91.7 · %86.9 / %0.0 / %13.1 (2153) · %10.4 · 6.3 |
| Darboğaz: Daire | %24.5 | %23.9 | %24.5 |
| Darboğaz: Üçgen | %24.1 | %24.9 | %26.6 |
| Darboğaz: Kare | %24.8 | %27.3 | %25.0 |
| Darboğaz: Artı | %26.7 | %23.9 | %24.0 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.9 | %35.4 |
| Skorun elektrikten gelen payı | %0.8 | %16.6 | %13.0 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.8 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.05; şans r² = 0.05; beceri ×2.03.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.5 / Üçgen %26.6 / Kare %25.0 / Artı %24.0 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.03 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %57.9 (ham: tamam %49.0, düşen %24.7, sonda açık %26.3; 8358 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %60.6 (ham: tamam %49.3, düşen %10.2, sonda açık %40.5; 617 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %60.1 (ham: tamam %52.6, düşen %24.3, sonda açık %23.2; 1282 görev; ayrıca 290 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.7 (ham: tamam %86.9, düşen %0.0, sonda açık %13.1; 2153 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (23/5073) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.60 (117 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.36 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.28 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |

## kural-paketi-3

Yumuşak Enerji + bayrak ödülü 2 + ödül 5'ten başlayıp her 25 karoda azalır.

Değişiklik: bayrakOdul=2, enerjiKosul=1, gorevOdul=5, odulAzalmaAdim=25. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.7 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.5 (4.6) | 53.7 (15.5) | 61.5 (16.6) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 51 / 74 | 41 / 59 / 83 |
| Skor en düşük–en yüksek | 14–50 | 20–136 | 20–140 |
| Uzunluk ort. (%99 / en çok) | 45.6 (53 / 55) | 63.7 (95 / 105) | 75.1 (107 / 124) |
| Kusursuz oranı | %0.0 | %11.0 | %10.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 7.0 / 11.7 | 7.9 / 22.2 |
| 10 karoda doğan görev | 1.30 | 1.38 | 1.53 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4650) · %0.8 · 13.3 | %45.2 · %36.3 / %27.0 / %36.8 (6708) · %0.4 · 11.5 | %58.9 · %49.8 / %23.7 / %26.5 (8416) · %0.6 · 10.7 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %27.0 · %20.1 / %7.3 / %72.6 (482) · %0.0 · 24.2 | %60.2 · %47.7 / %9.7 / %42.6 (619) · %0.0 · 19.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.1 (902) · %0.0 · 11.3 | %24.6 · %20.2 / %27.7 / %52.1 (1002) · %0.0 · 16.8 | %62.7 · %55.1 / %22.4 / %22.5 (1266) · %0.0 · 13.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %31.5 · %25.9 / %0.0 / %74.1 (603) · %16.0 · 19.1 | %90.7 · %84.7 / %0.0 / %15.3 (1155) · %11.2 · 6.2 |
| Darboğaz: Daire | %24.6 | %23.5 | %24.2 |
| Darboğaz: Üçgen | %24.3 | %24.5 | %25.5 |
| Darboğaz: Kare | %24.6 | %27.8 | %23.7 |
| Darboğaz: Artı | %26.5 | %24.2 | %26.6 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.8 | %36.5 |
| Skorun elektrikten gelen payı | %0.7 | %16.5 | %13.2 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %12.9 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.06; şans r² = 0.06; beceri ×2.02.

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.2 / Üçgen %25.5 / Kare %23.7 / Artı %26.6 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.02 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.06 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.9 (ham: tamam %49.8, düşen %23.7, sonda açık %26.5; 8416 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %60.2 (ham: tamam %47.7, düşen %9.7, sonda açık %42.6; 619 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %62.7 (ham: tamam %55.1, düşen %22.4, sonda açık %22.5; 1266 görev; ayrıca 304 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %90.7 (ham: tamam %84.7, düşen %0.0, sonda açık %15.3; 1155 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (27/5182) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.38 (107 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.27 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |

## Ölçülerin tanımı

- **Skor:** oyun sonunda dört ihtiyacın en düşüğü. **Uzunluk:** konan karo.
- **Beceri ×:** ana bot / Rastgele ortalama skor. Yerleştirme kararının ne kadar önemli olduğu.
- **Şans r²:** aynı tohumla (aynı desteyle) oynayan Rastgele ve ana botun skorları arasındaki korelasyonun karesi. 1'e yakınsa sonucu deste belirliyor, oyuncu değil.
- **Deste r²:** başlangıç destesinde en az bulunan ihtiyacın kenar sayısı ile ana bot skoru arasındaki r².
- **Görev başarısı:** tamamlanan / (tamamlanan + düşen + oyun sonunda en az 20 hamledir açık olan); B Büyütme, H Hat, E Enerji, Bay bayrak. Oyun sonunda yeni doğmuş, süresi yetmemiş görev sayılmaz (konsey). Ham oranlar senaryo ayrıntısında. Enerjili gruba konan Enerji görevi kural gereği Büyütme'ye döner ve Büyütme sayılır; sayısı Enerji denetiminde ayrıca yazılır.
- **Anında:** görevin haritaya çıktığı hamlede tamamlanması (bedava ödül).
- **Erken çöküş:** skoru o botun ortancasının %40'ından düşük oyun. **Kaçak uzama:** %99 dilim oyun uzunluğunun desteye oranı.
- **Sınır:** botlar alta göndermeyi yalnızca karo hiçbir yere konamıyorsa kullanır (pratikte hiç); alta gönderme hakkının etkisi bu yüzden ölçülemez. Planlayıcı bütün seçenekleri koyup geri alarak tek hamle ileri bakar.
