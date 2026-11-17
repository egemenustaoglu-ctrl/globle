# Denge laboratuvarı raporu

Tarih: 2026-11-17. Senaryo dosyası: `claude/Denge/Senaryolar.ini`. 56 senaryo, 168000 bot oyunu, 487 sn. Kural sürümü 5.

Ana bot: Planlayıcı (görev ve kusursuzu önceden gören iyi oyuncu); Rastgele alt sınır, Uyumcu orta. Bütün botlar ve senaryolar aynı tohumlarla oynar (eşli karşılaştırma). Denetimlerin eşikleri `BalanceTargets` içinde; tanımlar raporun sonunda.

## Özet

| Senaryo | Değişiklik | Skor (ana) | Δ taban | Rastgele | Beceri × | Şans r² | Uzunluk | Görev başarısı B/H/E/Bay | Darboğaz en az–en çok | Geçti/Uyarı/Kaldı |
|---|---|---|---|---|---|---|---|---|---|---|
| taban | — | 62.2 | — | 30.4 | 2.05 | 0.04 | 75.8 | 59/60/63/91 | %23.3–%26.6 | 13/1/1 |
| kural-4 | bayrakOdul=-1, enerjiKosul=0 | 61.5 | -0.7 | 30.4 | 2.02 | 0.05 | 74.9 | 59/61/19/92 | %23.8–%27.4 | 12/3/0 |
| eski-taban | bayrak=50, bayrakOdul=-1, deste=40, desteDengesi=0, enerjiKosul=0, gorevOdul=5 | 64.4 | +2.2 | 22.1 | 2.91 | 0.03 | 84.9 | 57/61/25/92 | %22.2–%27.4 | 11/3/1 |
| deste-30 | deste=30 | 37.9 | -24.3 | 19.3 | 1.97 | 0.05 | 49.2 | 62/60/57/93 | %23.5–%26.3 | 13/2/0 |
| deste-50 | deste=50 | 70.6 | +8.4 | 34.2 | 2.07 | 0.04 | 84.6 | 58/61/63/92 | %22.2–%27.2 | 13/2/0 |
| deste-60 | deste=60 | 88.0 | +25.8 | 41.7 | 2.11 | 0.07 | 102.1 | 57/58/66/92 | %23.8–%26.1 | 13/2/0 |
| deste-dengesi-0 | desteDengesi=0 | 56.6 | -5.6 | 25.4 | 2.23 | 0.08 | 76.9 | 59/64/62/93 | %22.2–%26.5 | 14/1/0 |
| deste-dengesi-100 | desteDengesi=100 | 63.8 | +1.6 | 31.8 | 2.01 | 0.06 | 75.4 | 58/61/64/92 | %23.8–%26.2 | 13/2/0 |
| tek-tip-agir | tipSayisiAgirlik=10,65,17,6,2 | 57.4 | -4.9 | 28.0 | 2.05 | 0.06 | 79.3 | 64/56/50/92 | %23.2–%26.6 | 13/1/1 |
| cok-tip-agir | tipSayisiAgirlik=5,35,35,18,7 | 74.7 | +12.5 | 35.3 | 2.12 | 0.04 | 72.3 | 50/69/73/94 | %24.2–%27.0 | 12/3/0 |
| notr-az | tipSayisiAgirlik=4,52,30,11,3 | 71.1 | +8.8 | 33.0 | 2.15 | 0.04 | 78.1 | 59/66/67/92 | %24.3–%26.0 | 14/1/0 |
| simsek-az | tipAgirlik=0,22,22,22,22,6,6 | 60.8 | -1.4 | 31.9 | 1.90 | 0.05 | 75.2 | 59/63/52/91 | %24.1–%25.9 | 13/1/1 |
| simsek-cok | tipAgirlik=0,19,19,19,19,18,6 | 66.3 | +4.1 | 28.1 | 2.36 | 0.05 | 76.8 | 59/62/73/93 | %24.2–%25.5 | 14/1/0 |
| hat-yok | tipAgirlik=0,21,21,21,21,10,0 | 80.1 | +17.9 | 33.1 | 2.42 | 0.03 | 84.3 | 63/—/69/100 | %24.2–%26.9 | 12/1/1 |
| hat-az | tipAgirlik=0,21,21,21,21,10,3 | 67.0 | +4.8 | 31.6 | 2.12 | 0.06 | 76.9 | 60/44/63/93 | %23.8–%26.4 | 13/1/1 |
| hat-cok | tipAgirlik=0,20,20,20,20,10,12 | 57.3 | -5.0 | 28.3 | 2.03 | 0.08 | 75.7 | 55/79/60/91 | %23.3–%27.1 | 13/2/0 |
| hat-kenar-1-2 | hatKenarEnCok=2 | 64.4 | +2.2 | 30.8 | 2.09 | 0.06 | 77.2 | 60/43/63/97 | %24.0–%26.1 | 13/0/2 |
| hat-kenar-2-4 | hatKenarEnAz=2, hatKenarEnCok=4 | 59.3 | -2.9 | 30.2 | 1.97 | 0.09 | 73.6 | 57/81/61/82 | %23.2–%27.5 | 14/1/0 |
| bolunme-0 | bolunme=0 | 63.6 | +1.3 | 30.7 | 2.07 | 0.04 | 77.1 | 60/61/64/94 | %23.6–%27.8 | 13/1/1 |
| bolunme-30 | bolunme=30 | 60.7 | -1.5 | 30.4 | 2.00 | 0.06 | 73.2 | 56/60/57/93 | %23.0–%27.6 | 13/2/0 |
| gorev-10 | gorevOlasilik=10 | 50.0 | -12.2 | 30.2 | 1.65 | 0.07 | 61.8 | 59/60/63/94 | %24.5–%26.0 | 14/1/0 |
| gorev-15 | gorevOlasilik=15 | 55.8 | -6.5 | 30.3 | 1.84 | 0.06 | 68.7 | 60/63/60/92 | %22.6–%27.6 | 14/1/0 |
| gorev-25 | gorevOlasilik=25 | 69.7 | +7.4 | 30.5 | 2.29 | 0.03 | 83.4 | 59/59/63/91 | %24.2–%25.8 | 12/3/0 |
| gorev-30 | gorevOlasilik=30 | 77.2 | +15.0 | 30.5 | 2.53 | 0.02 | 91.5 | 58/60/63/92 | %24.6–%25.6 | 13/2/0 |
| gorev-azalma-70 | gorevAzalma=70 | 57.4 | -4.8 | 30.4 | 1.89 | 0.06 | 70.5 | 60/62/61/92 | %22.6–%28.1 | 14/1/0 |
| gorev-azalma-95 | gorevAzalma=95 | 68.0 | +5.8 | 30.4 | 2.23 | 0.03 | 82.3 | 57/59/61/92 | %23.6–%26.6 | 12/3/0 |
| buyutme-taban-3 | buyutmeTaban=3 | 64.4 | +2.1 | 30.5 | 2.11 | 0.04 | 77.9 | 61/60/62/92 | %23.0–%27.7 | 13/1/1 |
| buyutme-taban-5 | buyutmeTaban=5 | 60.1 | -2.1 | 30.3 | 1.98 | 0.04 | 73.3 | 55/62/60/91 | %23.1–%26.3 | 13/2/0 |
| buyutme-adim-15 | buyutmeAdim=15 | 60.3 | -1.9 | 30.4 | 1.99 | 0.03 | 74.0 | 56/61/61/91 | %24.4–%25.8 | 13/1/1 |
| buyutme-adim-40 | buyutmeAdim=40 | 63.1 | +0.9 | 30.4 | 2.08 | 0.04 | 76.5 | 60/61/63/92 | %24.3–%26.3 | 13/2/0 |
| odul-3 | gorevOdul=3 | 54.6 | -7.6 | 30.3 | 1.80 | 0.08 | 67.7 | 60/61/61/91 | %23.2–%26.4 | 13/1/1 |
| odul-5 | gorevOdul=5 | 72.0 | +9.7 | 30.5 | 2.36 | 0.02 | 85.8 | 58/59/63/92 | %23.9–%25.4 | 11/4/0 |
| odul-6 | gorevOdul=6 | 84.7 | +22.4 | 30.6 | 2.77 | 0.01 | 98.1 | 57/60/65/91 | %23.6–%26.8 | 12/2/1 |
| hat-gorev-1 | hatGorevTaban=1 | 63.8 | +1.6 | 30.5 | 2.09 | 0.05 | 77.4 | 59/81/62/90 | %24.2–%26.2 | 14/1/0 |
| hat-gorev-3 | hatGorevTaban=3 | 61.9 | -0.4 | 30.4 | 2.03 | 0.05 | 75.3 | 59/41/62/92 | %23.7–%26.4 | 13/1/1 |
| hat-gorev-adim-25 | hatGorevAdim=25 | 62.0 | -0.2 | 30.4 | 2.04 | 0.04 | 75.5 | 59/51/63/91 | %23.5–%26.6 | 13/1/1 |
| enerji-gorev-0 | enerjiGorev=0 | 62.0 | -0.2 | 30.5 | 2.04 | 0.06 | 75.7 | 59/60/—/92 | %24.4–%25.5 | 12/2/0 |
| enerji-gorev-40 | enerjiGorev=40 | 62.8 | +0.6 | 30.4 | 2.07 | 0.03 | 75.8 | 59/59/61/90 | %23.6–%25.7 | 13/1/1 |
| bayrak-50 | bayrak=50 | 63.0 | +0.7 | 30.4 | 2.07 | 0.04 | 76.7 | 58/60/61/92 | %24.0–%25.9 | 13/2/0 |
| bayrak-75 | bayrak=75 | 64.8 | +2.6 | 30.4 | 2.13 | 0.03 | 78.8 | 57/60/60/92 | %24.5–%25.4 | 13/1/1 |
| enerji-150 | enerji=150 | 58.4 | -3.8 | 30.3 | 1.93 | 0.05 | 75.7 | 59/61/61/91 | %24.1–%26.2 | 13/1/1 |
| enerji-300 | enerji=300 | 68.4 | +6.2 | 30.6 | 2.24 | 0.03 | 75.8 | 59/60/62/91 | %23.9–%27.4 | 12/2/1 |
| enerji-aktif | enerjiKosul=0 | 58.5 | -3.7 | 30.4 | 1.92 | 0.06 | 71.7 | 59/62/18/92 | %23.8–%27.1 | 12/3/0 |
| enerji-odul-3 | enerjiOdul=3 | 61.1 | -1.1 | 30.4 | 2.01 | 0.04 | 74.6 | 59/60/62/91 | %23.8–%26.4 | 13/1/1 |
| bayrak-odul-4 | bayrakOdul=4 | 65.6 | +3.4 | 30.4 | 2.16 | 0.03 | 79.3 | 59/60/62/91 | %23.7–%26.8 | 13/2/0 |
| bayrak-odul-1 | bayrakOdul=1 | 60.7 | -1.6 | 30.4 | 1.99 | 0.04 | 74.2 | 59/60/62/90 | %23.8–%27.1 | 13/1/1 |
| bayrak-odul-2-olasilik-50 | bayrak=50 | 63.0 | +0.7 | 30.4 | 2.07 | 0.04 | 76.7 | 58/60/61/92 | %24.0–%25.9 | 13/2/0 |
| odul-azalma-30 | odulAzalmaAdim=30 | 56.3 | -5.9 | 30.4 | 1.85 | 0.08 | 69.7 | 60/60/62/91 | %24.0–%25.8 | 13/1/1 |
| egri-hat-sabit | hatGorevAdim=100000 | 62.7 | +0.5 | 30.4 | 2.06 | 0.04 | 76.2 | 59/67/63/90 | %23.6–%26.4 | 14/1/0 |
| egri-hat-adim-80 | hatGorevAdim=80 | 62.7 | +0.4 | 30.4 | 2.06 | 0.04 | 76.2 | 59/67/63/90 | %23.6–%26.4 | 14/1/0 |
| egri-hat-taban-1-adim-40 | hatGorevTaban=1 | 63.8 | +1.6 | 30.5 | 2.09 | 0.05 | 77.4 | 59/81/62/90 | %24.2–%26.2 | 14/1/0 |
| egri-buyutme-adim-40 | buyutmeAdim=40 | 63.1 | +0.9 | 30.4 | 2.08 | 0.04 | 76.5 | 60/61/63/92 | %24.3–%26.3 | 13/2/0 |
| egri-buyutme-adim-60 | buyutmeAdim=60 | 64.1 | +1.8 | 30.4 | 2.11 | 0.03 | 77.4 | 61/61/63/92 | %24.2–%26.3 | 13/2/0 |
| egri-buyutme-sabit | buyutmeAdim=100000 | 64.4 | +2.1 | 30.4 | 2.12 | 0.03 | 77.7 | 61/61/63/92 | %24.6–%25.7 | 13/2/0 |
| egri-paket-1 | buyutmeAdim=40, hatGorevAdim=100000 | 63.6 | +1.3 | 30.4 | 2.09 | 0.04 | 76.9 | 60/68/62/92 | %24.1–%25.9 | 14/1/0 |
| egri-paket-2 | buyutmeAdim=40, hatGorevAdim=80 | 63.5 | +1.3 | 30.4 | 2.09 | 0.04 | 76.9 | 60/68/62/92 | %24.1–%25.9 | 14/1/0 |

## taban

Bugünkü ayarlar (kural sürümü 5): Paket G (deste 45, deste dengesi %50, ödül 4, bayrak %25) + kural paketi 1 (yumuşak Enerji, bayrak ödülü 2); görev %20 (×0,85), büyütme tabanı 4 (+1/25), hat görevi tabanı 2 (+1/40), enerji %200.

Değişiklik: —. Bot başına 1000 oyun, tohum 1000–1999. Süre 11.6 sn.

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

Değişiklik: bayrakOdul=-1, enerjiKosul=0. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.4 sn.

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

Değişiklik: bayrak=50, bayrakOdul=-1, deste=40, desteDengesi=0, enerjiKosul=0, gorevOdul=5. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.8 sn.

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

Değişiklik: deste=30. Bot başına 1000 oyun, tohum 1000–1999. Süre 4.5 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 19.3 (3.7) | 31.6 (10.5) | 37.9 (13.6) |
| Skor %10 / ortanca / %90 | 15 / 19 / 24 | 20 / 30 / 45 | 24 / 36 / 55 |
| Skor en düşük–en yüksek | 8–37 | 11–91 | 12–114 |
| Uzunluk ort. (%99 / en çok) | 30.4 (34 / 38) | 40.7 (68 / 87) | 49.2 (89 / 113) |
| Kusursuz oranı | %0.0 | %8.5 | %9.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.4 | 3.4 / 7.3 | 4.4 / 14.7 |
| 10 karoda doğan görev | 1.40 | 1.49 | 1.61 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %5.0 · %2.8 / %27.4 / %69.8 (3340) · %0.0 · 9.3 | %49.3 · %34.7 / %23.6 / %41.6 (4623) · %0.4 · 9.0 | %62.0 · %47.5 / %21.7 / %30.8 (5810) · %0.7 · 8.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %0.0 / %100.0 (254) · %0.0 · 0.0 | %28.0 · %17.1 / %6.7 / %76.1 (327) · %0.0 · 17.4 | %60.1 · %42.3 / %8.0 / %49.7 (435) · %0.0 · 15.1 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.3 / %25.1 / %74.6 (649) · %0.0 · 5.5 | %24.0 · %16.4 / %22.9 / %60.7 (721) · %0.0 · 11.4 | %57.3 · %45.9 / %20.7 / %33.3 (912) · %0.0 · 10.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %7.7 · %5.0 / %0.0 / %95.0 (20) · %0.0 · 4.0 | %27.2 · %19.8 / %0.0 / %80.3 (400) · %19.0 · 12.4 | %93.1 · %84.6 / %0.0 / %15.4 (751) · %12.3 · 5.1 |
| Darboğaz: Daire | %25.5 | %27.1 | %23.5 |
| Darboğaz: Üçgen | %24.5 | %26.2 | %26.0 |
| Darboğaz: Kare | %22.9 | %23.5 | %24.2 |
| Darboğaz: Artı | %27.1 | %23.3 | %26.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %33.1 | %42.3 | %39.4 |
| Skorun elektrikten gelen payı | %0.7 | %13.3 | %10.9 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %10.7 | %11.4 | %11.7 |
| Erken çöküş | %0.0 | %0.2 | %0.4 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %40.6; deste r² = 0.05; şans r² = 0.05; beceri ×1.97.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %6.1, Uyumcu ↔ ana bot aynı tohum r² 0.25):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.0 | 71/72/59/98 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 4.6 | 65/62/55/92 |
| Orta 26–50 | %100.0 | 146.5 | 29.7 | %12.9 | 8.5 | 4.3 | 52/53/59/92 |
| Geç 51–80 | %39.9 | 187.4 | 38.0 | %12.7 | 9.5 | 4.1 | 44/—/48/98 |
| Uzun 81+ | %2.6 | 226.3 | 46.0 | %12.7 | 9.5 | 3.0 | —/—/—/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.5 / Üçgen %26.0 / Kare %24.2 / Artı %26.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.97 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %62.0 (ham: tamam %47.5, düşen %21.7, sonda açık %30.8; 5810 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %60.1 (ham: tamam %42.3, düşen %8.0, sonda açık %49.7; 435 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %57.3 (ham: tamam %45.9, düşen %20.7, sonda açık %33.3; 912 görev; ayrıca 193 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.1 (ham: tamam %84.6, düşen %0.0, sonda açık %15.4; 751 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (18/3362) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.4 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.97 (89 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.46 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.36 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %11.7 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %44.3 (176), Hat %0.0 (12) | ikisi de ≥ %35.0 | GEÇTİ |

## deste-50

Değişiklik: deste=50. Bot başına 1000 oyun, tohum 1000–1999. Süre 11.0 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 34.2 (4.7) | 60.7 (17.3) | 70.6 (20.0) |
| Skor %10 / ortanca / %90 | 28 / 34 / 40 | 42 / 58 / 83 | 48 / 68 / 97 |
| Skor en düşük–en yüksek | 18–50 | 26–156 | 26–179 |
| Uzunluk ort. (%99 / en çok) | 50.6 (58 / 60) | 70.5 (104 / 114) | 84.6 (131 / 152) |
| Kusursuz oranı | %0.0 | %11.6 | %11.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 8.2 / 12.3 | 9.3 / 25.3 |
| 10 karoda doğan görev | 1.27 | 1.35 | 1.50 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.6 · %2.7 / %32.9 / %64.5 (5002) · %0.7 · 14.3 | %44.4 · %36.7 / %27.8 / %35.6 (7254) · %0.4 · 12.2 | %58.3 · %49.8 / %24.0 / %26.2 (9327) · %0.7 · 11.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.5 / %99.2 (388) · %0.0 · 33.0 | %27.4 · %21.1 / %7.6 / %71.2 (525) · %0.0 · 26.3 | %60.8 · %48.5 / %9.5 / %42.0 (697) · %0.0 · 21.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.0 · %0.7 / %30.7 / %68.6 (981) · %0.0 · 18.3 | %24.3 · %20.6 / %28.1 / %51.3 (1074) · %0.0 · 17.7 | %63.3 · %56.5 / %22.9 / %20.5 (1390) · %0.0 · 13.8 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %16.0 · %12.9 / %0.0 / %87.1 (31) · %25.0 · 20.0 | %31.0 · %26.4 / %0.0 / %73.6 (658) · %14.9 · 20.6 | %91.6 · %87.5 / %0.0 / %12.5 (1275) · %11.2 · 6.8 |
| Darboğaz: Daire | %24.3 | %23.2 | %24.1 |
| Darboğaz: Üçgen | %25.5 | %25.4 | %27.2 |
| Darboğaz: Kare | %24.0 | %27.2 | %22.2 |
| Darboğaz: Artı | %26.2 | %24.3 | %26.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %26.0 | %37.9 | %35.7 |
| Skorun elektrikten gelen payı | %0.7 | %17.3 | %13.9 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.8 | %13.2 | %13.2 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %30.2; deste r² = 0.03; şans r² = 0.04; beceri ×2.07.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.7, Uyumcu ↔ ana bot aynı tohum r² 0.20):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.0 | 71/84/64/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 4.6 | 67/81/65/97 |
| Orta 26–50 | %100.0 | 149.8 | 30.5 | %13.3 | 8.5 | 4.4 | 56/56/67/89 |
| Geç 51–80 | %100.0 | 195.0 | 40.1 | %14.2 | 9.1 | 4.4 | 47/29/59/87 |
| Uzun 81+ | %56.5 | 237.2 | 48.7 | %14.0 | 9.8 | 3.8 | 38/—/53/95 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.1 / Üçgen %27.2 / Kare %22.2 / Artı %26.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.07 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.3 (ham: tamam %49.8, düşen %24.0, sonda açık %26.2; 9327 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %60.8 (ham: tamam %48.5, düşen %9.5, sonda açık %42.0; 697 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %63.3 (ham: tamam %56.5, düşen %22.9, sonda açık %20.5; 1390 görev; ayrıca 337 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.6 (ham: tamam %87.5, düşen %0.0, sonda açık %12.5; 1275 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (32/5770) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.62 (131 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.35 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.28 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.2 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %47.1 (1825), Hat %29.4 (109) | ikisi de ≥ %35.0 | UYARI |

## deste-60

Değişiklik: deste=60. Bot başına 1000 oyun, tohum 1000–1999. Süre 16.3 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 41.7 (5.2) | 76.0 (19.4) | 88.0 (22.3) |
| Skor %10 / ortanca / %90 | 35 / 42 / 48 | 54 / 73 / 101 | 62 / 85 / 117 |
| Skor en düşük–en yüksek | 22–59 | 35–177 | 39–185 |
| Uzunluk ort. (%99 / en çok) | 60.6 (68 / 72) | 85.5 (120 / 133) | 102.1 (150 / 167) |
| Kusursuz oranı | %0.0 | %12.7 | %11.8 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 10.9 / 14.6 | 12.0 / 30.1 |
| 10 karoda doğan görev | 1.21 | 1.30 | 1.46 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.1 · %2.5 / %35.0 / %62.5 (5741) · %0.7 · 15.5 | %43.4 · %37.2 / %28.9 / %33.9 (8481) · %0.3 · 13.7 | %57.1 · %50.2 / %24.9 / %24.9 (10973) · %0.7 · 12.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.3 · %0.2 / %0.5 / %99.3 (442) · %0.0 · 33.0 | %26.3 · %22.1 / %10.0 / %67.9 (619) · %0.0 · 30.9 | %58.0 · %49.2 / %11.1 / %39.7 (826) · %0.0 · 24.5 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.0 · %0.8 / %34.1 / %65.1 (1120) · %0.0 · 24.4 | %24.3 · %21.1 / %30.6 / %48.3 (1218) · %0.0 · 20.8 | %65.7 · %60.1 / %23.2 / %16.7 (1592) · %0.0 · 14.9 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %16.7 · %14.3 / %0.0 / %85.7 (35) · %20.0 · 21.6 | %32.0 · %27.6 / %0.0 / %72.4 (790) · %12.4 · 24.2 | %91.7 · %89.0 / %0.0 / %11.0 (1486) · %10.7 · 7.4 |
| Darboğaz: Daire | %23.5 | %23.5 | %26.1 |
| Darboğaz: Üçgen | %24.0 | %26.9 | %25.3 |
| Darboğaz: Kare | %25.1 | %26.2 | %23.8 |
| Darboğaz: Artı | %27.4 | %23.5 | %24.9 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %23.9 | %36.0 | %33.9 |
| Skorun elektrikten gelen payı | %0.7 | %18.7 | %15.7 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.8 | %13.6 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %27.3; deste r² = 0.06; şans r² = 0.07; beceri ×2.11.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %1.4, Uyumcu ↔ ana bot aynı tohum r² 0.18):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.0 | 71/88/66/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 4.6 | 67/83/67/97 |
| Orta 26–50 | %100.0 | 149.8 | 30.5 | %13.3 | 8.5 | 4.4 | 59/65/70/92 |
| Geç 51–80 | %100.0 | 196.9 | 40.6 | %14.5 | 9.2 | 4.4 | 49/34/65/87 |
| Uzun 81+ | %89.6 | 243.8 | 50.3 | %14.5 | 10.0 | 4.0 | 38/16/56/91 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %26.1 / Üçgen %25.3 / Kare %23.8 / Artı %24.9 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.11 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.07 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %57.1 (ham: tamam %50.2, düşen %24.9, sonda açık %24.9; 10973 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %58.0 (ham: tamam %49.2, düşen %11.1, sonda açık %39.7; 826 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %65.7 (ham: tamam %60.1, düşen %23.2, sonda açık %16.7; 1592 görev; ayrıca 425 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.7 (ham: tamam %89.0, düşen %0.0, sonda açık %11.0; 1486 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (38/6867) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.50 (150 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.31 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.25 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.6 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %49.1 (2676), Hat %33.7 (196) | ikisi de ≥ %35.0 | UYARI |

## deste-dengesi-0

Deste dengesi kapalı (tipler yalnızca ağırlıkla).

Değişiklik: desteDengesi=0. Bot başına 1000 oyun, tohum 1000–1999. Süre 9.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.4 (5.8) | 48.0 (15.7) | 56.6 (18.5) |
| Skor %10 / ortanca / %90 | 18 / 26 / 33 | 31 / 45 / 70 | 35 / 54 / 81 |
| Skor en düşük–en yüksek | 5–44 | 14–120 | 18–140 |
| Uzunluk ort. (%99 / en çok) | 45.7 (53 / 57) | 64.3 (96 / 113) | 76.9 (121 / 159) |
| Kusursuz oranı | %0.0 | %11.6 | %11.4 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 7.4 / 11.9 | 8.7 / 23.1 |
| 10 karoda doğan görev | 1.30 | 1.39 | 1.53 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.4 · %3.2 / %31.0 / %65.8 (4634) · %2.0 · 12.3 | %46.6 · %38.0 / %26.4 / %35.6 (6834) · %0.6 · 11.0 | %58.8 · %49.2 / %23.8 / %27.0 (8697) · %0.7 · 10.4 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.9 / %98.9 (351) · %0.0 · 33.0 | %26.1 · %20.1 / %9.7 / %70.2 (493) · %0.0 · 23.1 | %63.9 · %50.7 / %7.6 / %41.7 (621) · %0.0 · 20.8 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.9 · %1.3 / %29.4 / %69.3 (902) · %0.0 · 9.8 | %24.6 · %20.0 / %26.8 / %53.2 (970) · %0.0 · 14.6 | %61.7 · %53.8 / %23.0 / %23.3 (1289) · %0.0 · 12.9 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %16.0 · %12.1 / %0.0 / %87.9 (33) · %25.0 · 12.0 | %28.8 · %23.6 / %0.0 / %76.4 (649) · %9.2 · 23.0 | %92.8 · %87.6 / %0.0 / %12.4 (1131) · %10.2 · 6.6 |
| Darboğaz: Daire | %24.2 | %22.9 | %22.2 |
| Darboğaz: Üçgen | %23.4 | %26.2 | %25.3 |
| Darboğaz: Kare | %25.2 | %25.6 | %26.0 |
| Darboğaz: Artı | %27.2 | %25.4 | %26.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %46.0 | %49.9 | %47.3 |
| Skorun elektrikten gelen payı | %0.8 | %17.6 | %15.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.1 | %12.8 | %12.6 |
| Erken çöküş | %0.9 | %0.2 | %0.6 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %62.9; deste r² = 0.06; şans r² = 0.08; beceri ×2.23.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %7.0, Uyumcu ↔ ana bot aynı tohum r² 0.27):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 62.8 | 11.7 | %6.3 | 3.3 | 2.3 | 72/88/64/97 |
| Erken 11–25 | %100.0 | 105.8 | 20.9 | %10.8 | 6.7 | 4.6 | 67/80/65/96 |
| Orta 26–50 | %100.0 | 150.3 | 30.4 | %12.9 | 7.8 | 4.6 | 55/54/60/89 |
| Geç 51–80 | %99.2 | 193.5 | 39.5 | %13.7 | 8.8 | 4.3 | 45/36/60/93 |
| Uzun 81+ | %37.1 | 234.1 | 47.8 | %13.5 | 9.4 | 3.7 | 42/—/—/95 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %22.2 / Üçgen %25.3 / Kare %26.0 / Artı %26.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.23 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.08 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.8 (ham: tamam %49.2, düşen %23.8, sonda açık %27.0; 8697 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %63.9 (ham: tamam %50.7, düşen %7.6, sonda açık %41.7; 621 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %61.7 (ham: tamam %53.8, düşen %23.0, sonda açık %23.3; 1289 görev; ayrıca 332 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.8 (ham: tamam %87.6, düşen %0.0, sonda açık %12.4; 1131 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (28/5289) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.6 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.69 (121 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.33 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.6 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %45.5 (1370), Hat %36.0 (75) | ikisi de ≥ %35.0 | GEÇTİ |

## deste-dengesi-100

Deste dengesi tam.

Değişiklik: desteDengesi=100. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.7 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 31.8 (4.3) | 53.5 (14.3) | 63.8 (18.3) |
| Skor %10 / ortanca / %90 | 26 / 32 / 37 | 38 / 51 / 73 | 43 / 61 / 88 |
| Skor en düşük–en yüksek | 16–48 | 25–118 | 25–156 |
| Uzunluk ort. (%99 / en çok) | 45.5 (49 / 55) | 62.6 (91 / 117) | 75.4 (115 / 128) |
| Kusursuz oranı | %0.0 | %10.6 | %10.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.7 / 11.0 | 7.9 / 22.5 |
| 10 karoda doğan görev | 1.30 | 1.39 | 1.52 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.6 · %2.6 / %32.2 / %65.1 (4636) · %2.5 · 13.3 | %45.5 · %36.5 / %26.4 / %37.1 (6592) · %0.4 · 11.4 | %58.0 · %48.9 / %24.0 / %27.1 (8469) · %0.4 · 10.7 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %1.1 / %98.9 (350) · %0.0 · 0.0 | %22.5 · %16.7 / %9.2 / %74.1 (491) · %0.0 · 23.6 | %61.1 · %47.8 / %10.2 / %42.0 (628) · %0.0 · 20.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.6 · %1.1 / %28.4 / %70.5 (899) · %0.0 · 13.6 | %23.3 · %18.7 / %27.0 / %54.4 (1008) · %0.0 · 17.3 | %64.1 · %55.8 / %21.5 / %22.7 (1236) · %0.0 · 13.0 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %17.4 · %12.5 / %0.0 / %87.5 (32) · %50.0 · 9.3 | %27.0 · %22.7 / %0.0 / %77.3 (600) · %8.1 · 21.4 | %91.5 · %87.9 / %0.0 / %12.1 (1117) · %10.4 · 6.2 |
| Darboğaz: Daire | %25.0 | %22.7 | %23.8 |
| Darboğaz: Üçgen | %24.8 | %23.5 | %23.9 |
| Darboğaz: Kare | %25.2 | %25.5 | %26.2 |
| Darboğaz: Artı | %25.0 | %28.4 | %26.1 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %21.4 | %36.8 | %33.8 |
| Skorun elektrikten gelen payı | %0.7 | %15.0 | %13.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.5 | %13.0 | %13.1 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %24.0; deste r² = 0.06; şans r² = 0.06; beceri ×2.01.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.8, Uyumcu ↔ ana bot aynı tohum r² 0.26):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 5.6 | 2.0 | 72/83/65/98 |
| Erken 11–25 | %100.0 | 105.8 | 21.0 | %11.1 | 8.3 | 4.5 | 65/77/65/96 |
| Orta 26–50 | %100.0 | 149.5 | 30.5 | %13.4 | 8.7 | 4.4 | 55/52/63/88 |
| Geç 51–80 | %98.6 | 192.1 | 39.6 | %14.3 | 9.4 | 4.2 | 44/33/61/89 |
| Uzun 81+ | %33.9 | 234.4 | 48.2 | %14.0 | 10.1 | 3.8 | 29/—/70/89 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.8 / Üçgen %23.9 / Kare %26.2 / Artı %26.1 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.01 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.06 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.0 (ham: tamam %48.9, düşen %24.0, sonda açık %27.1; 8469 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %61.1 (ham: tamam %47.8, düşen %10.2, sonda açık %42.0; 628 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %64.1 (ham: tamam %55.8, düşen %21.5, sonda açık %22.7; 1236 görev; ayrıca 351 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.5 (ham: tamam %87.9, düşen %0.0, sonda açık %12.1; 1117 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.3 (16/5129) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.56 (115 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.1 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %44.3 (1273), Hat %32.9 (73) | ikisi de ≥ %35.0 | UYARI |

## tek-tip-agir

Tek tipli karolar daha sık (kolay uyum, az karmaşa).

Değişiklik: tipSayisiAgirlik=10,65,17,6,2. Bot başına 1000 oyun, tohum 1000–1999. Süre 10.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 28.0 (4.6) | 47.7 (13.5) | 57.4 (16.8) |
| Skor %10 / ortanca / %90 | 22 / 28 / 34 | 33 / 46 / 64 | 39 / 54 / 80 |
| Skor en düşük–en yüksek | 12–42 | 18–121 | 23–139 |
| Uzunluk ort. (%99 / en çok) | 45.6 (53 / 57) | 65.8 (99 / 117) | 79.3 (132 / 163) |
| Kusursuz oranı | %0.0 | %12.8 | %12.6 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 8.4 / 12.4 | 10.0 / 24.3 |
| 10 karoda doğan görev | 1.29 | 1.37 | 1.50 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.1 · %2.9 / %29.7 / %67.4 (4603) · %3.8 · 12.1 | %50.6 · %41.2 / %22.8 / %36.0 (6723) · %0.4 · 11.6 | %63.8 · %53.8 / %20.4 / %25.8 (8632) · %0.8 · 11.2 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %0.0 / %100.0 (341) · %0.0 · 0.0 | %24.4 · %18.4 / %8.0 / %73.6 (527) · %0.0 · 23.1 | %56.5 · %43.4 / %10.2 / %46.3 (693) · %0.0 · 22.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.9 · %0.7 / %30.4 / %68.9 (901) · %0.0 · 5.8 | %18.4 · %15.0 / %26.0 / %59.0 (1070) · %0.0 · 18.4 | %50.2 · %43.3 / %24.5 / %32.2 (1397) · %0.0 · 16.7 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %9.1 / %0.0 / %90.9 (33) · %0.0 · 7.0 | %20.7 · %17.3 / %0.0 / %82.7 (710) · %10.6 · 21.5 | %91.5 · %88.3 / %0.0 / %11.8 (1200) · %8.3 · 7.1 |
| Darboğaz: Daire | %24.4 | %23.6 | %23.2 |
| Darboğaz: Üçgen | %24.5 | %25.8 | %24.8 |
| Darboğaz: Kare | %25.1 | %25.0 | %26.6 |
| Darboğaz: Artı | %26.1 | %25.7 | %25.4 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %29.0 | %40.7 | %36.5 |
| Skorun elektrikten gelen payı | %0.4 | %10.5 | %8.7 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %10.6 | %11.5 | %11.3 |
| Erken çöküş | %0.0 | %0.1 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %34.7; deste r² = 0.05; şans r² = 0.06; beceri ×2.05.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.9, Uyumcu ↔ ana bot aynı tohum r² 0.19):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.7 | 11.7 | %5.7 | 4.2 | 1.9 | 77/85/61/100 |
| Erken 11–25 | %100.0 | 108.0 | 20.8 | %9.5 | 7.0 | 4.8 | 73/74/52/95 |
| Orta 26–50 | %100.0 | 152.8 | 30.1 | %11.3 | 7.6 | 4.8 | 61/52/44/91 |
| Geç 51–80 | %99.5 | 196.5 | 39.1 | %12.3 | 8.0 | 4.5 | 49/19/46/87 |
| Uzun 81+ | %40.3 | 241.3 | 47.8 | %12.0 | 8.3 | 4.3 | 45/—/51/92 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.2 / Üçgen %24.8 / Kare %26.6 / Artı %25.4 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.05 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.06 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %63.8 (ham: tamam %53.8, düşen %20.4, sonda açık %25.8; 8632 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %56.5 (ham: tamam %43.4, düşen %10.2, sonda açık %46.3; 693 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %50.2 (ham: tamam %43.3, düşen %24.5, sonda açık %32.2; 1397 görev; ayrıca 280 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.5 (ham: tamam %88.3, düşen %0.0, sonda açık %11.8; 1200 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (36/5548) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.93 (132 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.35 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %11.3 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %49.0 (1404), Hat %18.9 (106) | ikisi de ≥ %35.0 | KALDI |

## cok-tip-agir

Çok tipli karolar daha sık (zor uyum).

Değişiklik: tipSayisiAgirlik=5,35,35,18,7. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.7 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 35.3 (4.3) | 63.2 (15.8) | 74.7 (19.5) |
| Skor %10 / ortanca / %90 | 30 / 35 / 41 | 45 / 60 / 84 | 52 / 73 / 100 |
| Skor en düşük–en yüksek | 22–52 | 29–142 | 34–154 |
| Uzunluk ort. (%99 / en çok) | 45.5 (51 / 57) | 60.0 (89 / 99) | 72.3 (111 / 131) |
| Kusursuz oranı | %0.0 | %8.2 | %8.3 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 4.9 / 10.0 | 6.0 / 21.3 |
| 10 karoda doğan görev | 1.35 | 1.47 | 1.61 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.0 · %2.2 / %34.2 / %63.7 (4903) · %0.9 · 12.6 | %37.6 · %30.2 / %34.0 / %35.8 (6900) · %0.3 · 11.2 | %50.4 · %42.5 / %31.2 / %26.3 (8813) · %0.5 · 9.7 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.1 · %0.7 / %1.5 / %97.8 (405) · %0.0 · 9.3 | %31.9 · %24.1 / %10.1 / %65.8 (555) · %0.0 · 21.9 | %69.4 · %56.0 / %11.3 / %32.7 (700) · %0.0 · 14.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.1 · %3.0 / %29.8 / %67.1 (828) · %0.0 · 9.4 | %30.0 · %24.6 / %29.1 / %46.3 (833) · %0.0 · 12.7 | %72.9 · %66.7 / %20.1 / %13.1 (1058) · %0.0 · 8.8 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %18.8 · %12.5 / %0.0 / %87.5 (24) · %33.3 · 13.7 | %41.2 · %33.4 / %0.0 / %66.6 (539) · %17.2 · 16.3 | %94.3 · %90.8 / %0.0 / %9.2 (1050) · %15.4 · 5.6 |
| Darboğaz: Daire | %27.6 | %26.2 | %24.3 |
| Darboğaz: Üçgen | %22.4 | %26.0 | %27.0 |
| Darboğaz: Kare | %24.9 | %21.8 | %24.5 |
| Darboğaz: Artı | %25.1 | %26.0 | %24.2 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.8 | %34.8 | %32.1 |
| Skorun elektrikten gelen payı | %1.4 | %23.9 | %21.7 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %15.5 | %14.9 | %15.2 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.5; deste r² = 0.04; şans r² = 0.04; beceri ×2.12.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %1.7, Uyumcu ↔ ana bot aynı tohum r² 0.19):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 61.4 | 12.0 | %7.9 | 6.5 | 2.2 | 63/87/78/97 |
| Erken 11–25 | %100.0 | 102.2 | 21.3 | %13.4 | 9.9 | 4.3 | 56/80/70/96 |
| Orta 26–50 | %100.0 | 144.0 | 30.9 | %15.4 | 10.8 | 4.1 | 47/66/71/92 |
| Geç 51–80 | %97.8 | 184.7 | 40.1 | %16.6 | 11.8 | 3.8 | 35/32/73/94 |
| Uzun 81+ | %24.4 | 225.5 | 48.9 | %16.6 | 12.1 | 3.4 | 30/—/—/96 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.3 / Üçgen %27.0 / Kare %24.5 / Artı %24.2 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.12 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %50.4 (ham: tamam %42.5, düşen %31.2, sonda açık %26.3; 8813 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %69.4 (ham: tamam %56.0, düşen %11.3, sonda açık %32.7; 700 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %72.9 (ham: tamam %66.7, düşen %20.1, sonda açık %13.1; 1058 görev; ayrıca 362 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %94.3 (ham: tamam %90.8, düşen %0.0, sonda açık %9.2; 1050 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (17/4845) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.47 (111 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.46 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.26 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %15.2 | ≤ %15.0 | UYARI |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %35.3 (1224), Hat %31.6 (76) | ikisi de ≥ %35.0 | UYARI |

## notr-az

Tamamen Nötr karo azaltıldı.

Değişiklik: tipSayisiAgirlik=4,52,30,11,3. Bot başına 1000 oyun, tohum 1000–1999. Süre 9.5 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 33.0 (4.4) | 58.6 (16.4) | 71.1 (20.7) |
| Skor %10 / ortanca / %90 | 27 / 33 / 39 | 41 / 55 / 80 | 48 / 68 / 97 |
| Skor en düşük–en yüksek | 20–49 | 25–157 | 30–197 |
| Uzunluk ort. (%99 / en çok) | 45.6 (53 / 53) | 63.7 (97 / 117) | 78.1 (126 / 154) |
| Kusursuz oranı | %0.0 | %10.1 | %10.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 6.4 / 12.3 | 7.8 / 25.3 |
| 10 karoda doğan görev | 1.36 | 1.46 | 1.61 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.7 · %2.7 / %30.4 / %66.9 (4874) · %1.5 · 11.5 | %46.7 · %38.0 / %27.4 / %34.6 (7057) · %0.3 · 11.1 | %58.8 · %49.8 / %24.4 / %25.9 (9264) · %0.7 · 10.2 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.2 · %0.8 / %0.8 / %98.5 (391) · %0.0 · 22.3 | %28.2 · %21.6 / %7.6 / %70.8 (551) · %0.0 · 24.7 | %66.5 · %54.6 / %7.7 / %37.6 (723) · %0.0 · 19.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.6 / %28.1 / %70.3 (916) · %0.0 · 13.1 | %23.8 · %19.2 / %26.7 / %54.1 (994) · %0.0 · 16.5 | %67.2 · %58.7 / %20.6 / %20.7 (1317) · %0.0 · 13.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %18.5 · %13.9 / %0.0 / %86.1 (36) · %20.0 · 16.0 | %27.6 · %22.8 / %0.0 / %77.2 (690) · %12.1 · 21.3 | %91.7 · %86.9 / %0.0 / %13.1 (1257) · %10.7 · 6.8 |
| Darboğaz: Daire | %23.9 | %24.7 | %24.3 |
| Darboğaz: Üçgen | %23.3 | %25.8 | %25.0 |
| Darboğaz: Kare | %25.1 | %26.6 | %26.0 |
| Darboğaz: Artı | %27.8 | %22.9 | %24.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %26.2 | %38.6 | %35.3 |
| Skorun elektrikten gelen payı | %0.9 | %17.3 | %15.8 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.0 | %13.5 | %13.5 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %30.4; deste r² = 0.03; şans r² = 0.04; beceri ×2.15.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.0, Uyumcu ↔ ana bot aynı tohum r² 0.19):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 62.8 | 11.8 | %6.7 | 5.4 | 2.2 | 71/87/68/98 |
| Erken 11–25 | %100.0 | 105.1 | 21.0 | %11.6 | 8.7 | 4.7 | 67/80/69/95 |
| Orta 26–50 | %100.0 | 148.9 | 30.6 | %13.6 | 9.5 | 4.8 | 55/63/68/90 |
| Geç 51–80 | %98.5 | 191.9 | 39.9 | %14.7 | 10.2 | 4.3 | 47/41/63/87 |
| Uzun 81+ | %39.0 | 234.1 | 48.7 | %14.6 | 10.9 | 3.8 | 37/—/63/98 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.3 / Üçgen %25.0 / Kare %26.0 / Artı %24.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.15 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.8 (ham: tamam %49.8, düşen %24.4, sonda açık %25.9; 9264 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %66.5 (ham: tamam %54.6, düşen %7.7, sonda açık %37.6; 723 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %67.2 (ham: tamam %58.7, düşen %20.6, sonda açık %20.7; 1317 görev; ayrıca 396 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.7 (ham: tamam %86.9, düşen %0.0, sonda açık %13.1; 1257 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (34/5778) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.80 (126 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.45 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.5 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %46.7 (1526), Hat %41.3 (104) | ikisi de ≥ %35.0 | GEÇTİ |

## simsek-az

Değişiklik: tipAgirlik=0,22,22,22,22,6,6. Bot başına 1000 oyun, tohum 1000–1999. Süre 9.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 31.9 (4.6) | 51.6 (13.6) | 60.8 (16.1) |
| Skor %10 / ortanca / %90 | 26 / 32 / 38 | 37 / 49 / 70 | 42 / 60 / 81 |
| Skor en düşük–en yüksek | 16–48 | 22–122 | 22–136 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 57) | 63.1 (97 / 115) | 75.2 (114 / 132) |
| Kusursuz oranı | %0.0 | %11.3 | %11.1 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 7.1 / 10.9 | 8.3 / 21.9 |
| 10 karoda doğan görev | 1.30 | 1.38 | 1.51 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.9 · %2.8 / %31.5 / %65.7 (4539) · %1.6 · 12.5 | %46.4 · %37.3 / %25.8 / %36.9 (6453) · %0.6 · 11.4 | %58.9 · %49.3 / %23.9 / %26.8 (8164) · %0.6 · 10.2 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.2 (355) · %0.0 · 33.0 | %26.7 · %19.9 / %7.0 / %73.1 (483) · %0.0 · 23.5 | %63.5 · %48.6 / %8.3 / %43.1 (626) · %0.0 · 20.5 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.7 / %69.9 (988) · %0.0 · 11.3 | %18.3 · %14.3 / %25.9 / %59.8 (1160) · %0.0 · 15.9 | %51.6 · %44.9 / %25.7 / %29.3 (1507) · %0.0 · 15.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %16.7 · %12.1 / %0.0 / %87.9 (33) · %25.0 · 10.8 | %26.4 · %21.7 / %0.0 / %78.3 (630) · %8.8 · 18.6 | %91.3 · %86.0 / %0.0 / %14.0 (1091) · %11.9 · 6.6 |
| Darboğaz: Daire | %24.3 | %23.6 | %24.1 |
| Darboğaz: Üçgen | %24.7 | %25.0 | %24.4 |
| Darboğaz: Kare | %24.8 | %26.4 | %25.9 |
| Darboğaz: Artı | %26.2 | %25.1 | %25.6 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %26.5 | %36.3 | %33.0 |
| Skorun elektrikten gelen payı | %0.3 | %9.8 | %7.9 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.6 | %12.9 | %13.1 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %31.3; deste r² = 0.04; şans r² = 0.05; beceri ×1.90.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.3, Uyumcu ↔ ana bot aynı tohum r² 0.25):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 62.8 | 11.8 | %6.5 | 5.1 | 2.0 | 72/85/53/98 |
| Erken 11–25 | %100.0 | 105.4 | 20.9 | %11.0 | 8.0 | 4.5 | 67/82/57/96 |
| Orta 26–50 | %100.0 | 149.5 | 30.4 | %13.3 | 8.5 | 4.5 | 54/59/49/90 |
| Geç 51–80 | %98.6 | 192.1 | 39.6 | %14.3 | 8.8 | 4.2 | 45/16/46/84 |
| Uzun 81+ | %31.9 | 231.1 | 47.7 | %14.3 | 9.9 | 3.5 | 31/—/—/100 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.1 / Üçgen %24.4 / Kare %25.9 / Artı %25.6 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.90 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.9 (ham: tamam %49.3, düşen %23.9, sonda açık %26.8; 8164 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %63.5 (ham: tamam %48.6, düşen %8.3, sonda açık %43.1; 626 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %51.6 (ham: tamam %44.9, düşen %25.7, sonda açık %29.3; 1507 görev; ayrıca 225 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.3 (ham: tamam %86.0, düşen %0.0, sonda açık %14.0; 1091 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (24/5008) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.53 (114 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.26 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.1 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %45.0 (1213), Hat %15.7 (70) | ikisi de ≥ %35.0 | KALDI |

## simsek-cok

Değişiklik: tipAgirlik=0,19,19,19,19,18,6. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.6 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 28.1 (4.4) | 55.4 (16.4) | 66.3 (19.6) |
| Skor %10 / ortanca / %90 | 23 / 28 / 34 | 37 / 53 / 77 | 44 / 63 / 93 |
| Skor en düşük–en yüksek | 13–42 | 20–139 | 19–154 |
| Uzunluk ort. (%99 / en çok) | 45.5 (49 / 53) | 63.4 (97 / 127) | 76.8 (118 / 149) |
| Kusursuz oranı | %0.0 | %10.5 | %10.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.7 / 11.7 | 8.1 / 23.7 |
| 10 karoda doğan görev | 1.30 | 1.39 | 1.53 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.3 · %2.3 / %31.9 / %65.7 (4771) · %0.0 · 12.9 | %45.7 · %36.9 / %26.5 / %36.6 (7012) · %0.5 · 11.2 | %58.7 · %49.5 / %24.3 / %26.2 (9056) · %0.6 · 10.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (347) · %0.0 · 33.0 | %24.9 · %18.3 / %7.3 / %74.4 (481) · %0.0 · 23.5 | %61.6 · %49.4 / %10.4 / %40.2 (625) · %0.0 · 20.0 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.8 · %2.0 / %27.8 / %70.2 (762) · %0.0 · 12.1 | %30.8 · %25.5 / %25.9 / %48.6 (695) · %0.0 · 18.0 | %73.2 · %66.4 / %17.5 / %16.1 (932) · %0.0 · 11.6 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %13.6 · %10.7 / %0.0 / %89.3 (28) · %33.3 · 10.7 | %29.4 · %24.0 / %0.0 / %76.0 (628) · %11.9 · 19.3 | %92.8 · %88.7 / %0.0 / %11.3 (1170) · %11.4 · 6.4 |
| Darboğaz: Daire | %24.7 | %24.9 | %25.3 |
| Darboğaz: Üçgen | %24.0 | %24.6 | %25.5 |
| Darboğaz: Kare | %25.4 | %25.1 | %25.0 |
| Darboğaz: Artı | %26.0 | %25.5 | %24.2 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %28.2 | %37.7 | %34.9 |
| Skorun elektrikten gelen payı | %1.9 | %26.3 | %24.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.2 | %13.0 | %13.0 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %33.3; deste r² = 0.04; şans r² = 0.05; beceri ×2.36.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.7, Uyumcu ↔ ana bot aynı tohum r² 0.23):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.3 | 11.8 | %6.3 | 4.5 | 2.1 | 71/82/78/99 |
| Erken 11–25 | %100.0 | 106.1 | 21.0 | %11.0 | 8.1 | 4.7 | 67/77/76/98 |
| Orta 26–50 | %100.0 | 150.0 | 30.5 | %13.3 | 9.1 | 4.6 | 56/53/72/89 |
| Geç 51–80 | %98.5 | 193.0 | 39.6 | %14.0 | 9.8 | 4.2 | 43/36/67/90 |
| Uzun 81+ | %36.5 | 235.0 | 48.1 | %14.2 | 11.0 | 3.7 | 38/—/—/94 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.3 / Üçgen %25.5 / Kare %25.0 / Artı %24.2 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.36 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.7 (ham: tamam %49.5, düşen %24.3, sonda açık %26.2; 9056 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %61.6 (ham: tamam %49.4, düşen %10.4, sonda açık %40.2; 625 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %73.2 (ham: tamam %66.4, düşen %17.5, sonda açık %16.1; 932 görev; ayrıca 409 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.8 (ham: tamam %88.7, düşen %0.0, sonda açık %11.3; 1170 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (25/5407) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.62 (118 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %43.1 (1454), Hat %36.1 (83) | ikisi de ≥ %35.0 | GEÇTİ |

## hat-yok

Değişiklik: tipAgirlik=0,21,21,21,21,10,0. Bot başına 1000 oyun, tohum 1000–1999. Süre 13.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 33.1 (4.7) | 66.3 (20.4) | 80.1 (23.9) |
| Skor %10 / ortanca / %90 | 27 / 33 / 39 | 44 / 63 / 94 | 53 / 76 / 113 |
| Skor en düşük–en yüksek | 19–49 | 29–161 | 31–188 |
| Uzunluk ort. (%99 / en çok) | 45.6 (51 / 55) | 67.9 (106 / 120) | 84.3 (137 / 164) |
| Kusursuz oranı | %0.0 | %13.6 | %11.8 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 9.2 / 13.6 | 9.9 / 29.4 |
| 10 karoda doğan görev | 1.31 | 1.41 | 1.61 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.6 · %2.6 / %32.4 / %65.0 (4970) · %1.6 · 12.3 | %47.9 · %39.1 / %27.6 / %33.3 (7818) · %0.7 · 11.6 | %63.0 · %53.9 / %25.5 / %20.6 (10639) · %0.8 · 10.8 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %2.0 / %31.1 / %66.9 (973) · %0.0 · 11.9 | %28.6 · %23.9 / %28.6 / %47.4 (1037) · %0.0 · 17.1 | %69.0 · %61.5 / %22.8 / %15.7 (1482) · %0.0 · 12.0 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %28.6 · %25.8 / %0.0 / %74.2 (31) · %25.0 · 15.6 | %31.4 · %26.8 / %0.0 / %73.2 (734) · %9.6 · 22.2 | %100.0 · %98.6 / %0.0 / %1.4 (1431) · %7.6 · 4.3 |
| Darboğaz: Daire | %24.2 | %25.4 | %26.9 |
| Darboğaz: Üçgen | %24.3 | %23.2 | %24.2 |
| Darboğaz: Kare | %25.6 | %26.4 | %24.3 |
| Darboğaz: Artı | %25.8 | %25.1 | %24.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %26.5 | %37.6 | %33.9 |
| Skorun elektrikten gelen payı | %0.9 | %20.9 | %18.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %0.0 | %0.0 | %0.0 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %31.1; deste r² = 0.03; şans r² = 0.03; beceri ×2.42.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.9, Uyumcu ↔ ana bot aynı tohum r² 0.21):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 70.0 | 11.7 | %0.0 | 5.6 | 2.4 | 77/—/73/100 |
| Erken 11–25 | %100.0 | 120.2 | 20.0 | %0.0 | 8.8 | 5.4 | 73/—/73/100 |
| Orta 26–50 | %100.0 | 170.9 | 28.5 | %0.0 | 9.8 | 5.1 | 62/—/67/100 |
| Geç 51–80 | %99.5 | 222.3 | 37.1 | %0.0 | 10.6 | 4.8 | 50/—/67/100 |
| Uzun 81+ | %52.6 | 275.1 | 45.9 | %0.0 | 11.2 | 4.4 | 43/—/58/100 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %26.9 / Üçgen %24.2 / Kare %24.3 / Artı %24.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.42 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %63.0 (ham: tamam %53.9, düşen %25.5, sonda açık %20.6; 10639 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D4.3 Enerji görevi başarısı (Planlayici) | %69.0 (ham: tamam %61.5, düşen %22.8, sonda açık %15.7; 1482 görev; ayrıca 461 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %100.0 (ham: tamam %98.6, düşen %0.0, sonda açık %1.4; 1431 görev) | %30.0–%85.0 | KALDI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (46/6645) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.04 (137 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.44 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %0.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %50.4 (2110), Hat %0.0 (0) | ikisi de ≥ %35.0 | GEÇTİ |

## hat-az

Değişiklik: tipAgirlik=0,21,21,21,21,10,3. Bot başına 1000 oyun, tohum 1000–1999. Süre 10.1 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 31.6 (4.7) | 57.4 (16.6) | 67.0 (19.4) |
| Skor %10 / ortanca / %90 | 26 / 32 / 38 | 39 / 55 / 79 | 44 / 65 / 93 |
| Skor en düşük–en yüksek | 15–46 | 25–131 | 26–147 |
| Uzunluk ort. (%99 / en çok) | 45.6 (53 / 55) | 64.1 (94 / 111) | 76.9 (122 / 138) |
| Kusursuz oranı | %0.0 | %11.6 | %10.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 7.4 / 11.7 | 8.4 / 23.5 |
| 10 karoda doğan görev | 1.30 | 1.40 | 1.54 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.7 · %2.6 / %32.3 / %65.0 (4801) · %3.1 · 12.6 | %46.0 · %37.2 / %27.5 / %35.3 (7035) · %0.5 · 11.4 | %59.7 · %50.2 / %24.1 / %25.7 (9026) · %0.8 · 10.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %0.0 / %100.0 (188) · %0.0 · 0.0 | %14.7 · %11.2 / %6.1 / %82.7 (278) · %0.0 · 25.4 | %44.2 · %33.4 / %6.5 / %60.1 (356) · %0.0 · 26.0 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.4 · %1.0 / %31.5 / %67.5 (912) · %0.0 · 13.0 | %24.3 · %19.9 / %27.9 / %52.2 (1005) · %0.0 · 18.2 | %63.1 · %56.0 / %22.1 / %21.9 (1279) · %0.0 · 13.5 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %17.4 · %14.3 / %0.0 / %85.7 (28) · %25.0 · 26.0 | %29.9 · %25.0 / %0.0 / %75.0 (664) · %10.8 · 21.5 | %93.3 · %89.3 / %0.0 / %10.7 (1157) · %11.4 · 5.9 |
| Darboğaz: Daire | %26.2 | %24.6 | %23.8 |
| Darboğaz: Üçgen | %23.9 | %23.8 | %24.2 |
| Darboğaz: Kare | %26.1 | %25.3 | %26.4 |
| Darboğaz: Artı | %23.8 | %26.3 | %25.6 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.0 | %38.6 | %35.6 |
| Skorun elektrikten gelen payı | %0.8 | %18.0 | %15.2 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %7.7 | %9.3 | %9.7 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %31.8; deste r² = 0.05; şans r² = 0.06; beceri ×2.12.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %4.3, Uyumcu ↔ ana bot aynı tohum r² 0.23):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 66.0 | 11.8 | %3.8 | 5.3 | 2.1 | 72/68/69/99 |
| Erken 11–25 | %100.0 | 111.3 | 20.7 | %7.7 | 8.3 | 4.7 | 67/65/69/96 |
| Orta 26–50 | %100.0 | 157.0 | 29.9 | %9.8 | 9.1 | 4.6 | 57/34/60/91 |
| Geç 51–80 | %98.6 | 202.4 | 39.0 | %10.7 | 9.7 | 4.3 | 47/6/54/91 |
| Uzun 81+ | %36.3 | 243.2 | 47.1 | %11.2 | 10.7 | 3.7 | 41/—/58/93 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.8 / Üçgen %24.2 / Kare %26.4 / Artı %25.6 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.12 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.06 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.7 (ham: tamam %50.2, düşen %24.1, sonda açık %25.7; 9026 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %44.2 (ham: tamam %33.4, düşen %6.5, sonda açık %60.1; 356 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %63.1 (ham: tamam %56.0, düşen %22.1, sonda açık %21.9; 1279 görev; ayrıca 368 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.3 (ham: tamam %89.3, düşen %0.0, sonda açık %10.7; 1157 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (36/5365) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.71 (122 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.39 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %9.7 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %46.7 (1464), Hat %6.3 (48) | ikisi de ≥ %35.0 | KALDI |

## hat-cok

Değişiklik: tipAgirlik=0,20,20,20,20,10,12. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 28.3 (4.3) | 47.7 (13.4) | 57.3 (16.2) |
| Skor %10 / ortanca / %90 | 23 / 28 / 34 | 33 / 46 / 63 | 39 / 55 / 79 |
| Skor en düşük–en yüksek | 15–42 | 21–127 | 21–132 |
| Uzunluk ort. (%99 / en çok) | 45.5 (51 / 53) | 62.4 (93 / 108) | 75.7 (118 / 135) |
| Kusursuz oranı | %0.0 | %10.7 | %11.3 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.7 / 10.7 | 8.5 / 22.2 |
| 10 karoda doğan görev | 1.28 | 1.37 | 1.51 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.1 · %2.3 / %29.3 / %68.5 (4272) · %1.0 · 13.5 | %43.8 · %34.9 / %27.0 / %38.1 (6118) · %0.5 · 11.7 | %55.1 · %46.1 / %26.3 / %27.6 (7921) · %0.7 · 11.0 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.9 · %1.2 / %1.0 / %97.8 (669) · %0.0 · 18.3 | %44.1 · %33.6 / %9.7 / %56.7 (944) · %0.0 · 19.3 | %78.7 · %64.0 / %9.3 / %26.7 (1204) · %0.0 · 13.8 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.1 · %1.5 / %30.8 / %67.6 (856) · %0.0 · 7.9 | %20.5 · %16.7 / %27.9 / %55.4 (934) · %0.0 · 17.2 | %60.0 · %52.5 / %22.0 / %25.5 (1234) · %0.0 · 13.9 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %23.1 · %18.2 / %0.0 / %81.8 (33) · %33.3 · 13.8 | %27.5 · %22.8 / %0.0 / %77.2 (583) · %9.8 · 21.9 | %91.4 · %86.6 / %0.0 / %13.4 (1087) · %11.9 · 7.2 |
| Darboğaz: Daire | %26.1 | %24.0 | %24.8 |
| Darboğaz: Üçgen | %24.3 | %23.4 | %23.3 |
| Darboğaz: Kare | %24.1 | %26.5 | %27.1 |
| Darboğaz: Artı | %25.5 | %26.1 | %24.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.6 | %39.4 | %36.1 |
| Skorun elektrikten gelen payı | %0.7 | %14.6 | %12.8 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %18.8 | %16.5 | %16.2 |
| Erken çöküş | %0.0 | %0.0 | %0.2 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %33.0; deste r² = 0.06; şans r² = 0.08; beceri ×2.03.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.8, Uyumcu ↔ ana bot aynı tohum r² 0.20):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 59.0 | 11.9 | %8.9 | 4.5 | 1.8 | 70/91/68/97 |
| Erken 11–25 | %100.0 | 97.9 | 21.3 | %14.4 | 7.4 | 4.6 | 63/89/61/95 |
| Orta 26–50 | %100.0 | 138.3 | 30.8 | %16.5 | 7.9 | 4.6 | 51/77/62/88 |
| Geç 51–80 | %98.4 | 177.8 | 40.1 | %17.3 | 8.4 | 4.2 | 40/58/47/90 |
| Uzun 81+ | %34.7 | 213.0 | 48.6 | %17.9 | 9.6 | 3.5 | 28/—/—/96 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.8 / Üçgen %23.3 / Kare %27.1 / Artı %24.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.03 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.08 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %55.1 (ham: tamam %46.1, düşen %26.3, sonda açık %27.6; 7921 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %78.7 (ham: tamam %64.0, düşen %9.3, sonda açık %26.7; 1204 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %60.0 (ham: tamam %52.5, düşen %22.0, sonda açık %25.5; 1234 görev; ayrıca 255 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.4 (ham: tamam %86.6, düşen %0.0, sonda açık %13.4; 1087 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (24/5069) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.2 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.62 (118 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.28 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %16.2 | ≤ %15.0 | UYARI |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %39.8 (1224), Hat %57.9 (159) | ikisi de ≥ %35.0 | GEÇTİ |

## hat-kenar-1-2

Değişiklik: hatKenarEnCok=2. Bot başına 1000 oyun, tohum 1000–1999. Süre 9.0 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.8 (4.4) | 53.6 (15.1) | 64.4 (18.7) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 51 / 72 | 43 / 61 / 90 |
| Skor en düşük–en yüksek | 14–49 | 21–163 | 27–152 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 57) | 63.5 (93 / 111) | 77.2 (119 / 142) |
| Kusursuz oranı | %0.0 | %11.5 | %11.2 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 7.3 / 11.2 | 8.6 / 23.6 |
| 10 karoda doğan görev | 1.29 | 1.38 | 1.53 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.6 · %2.6 / %31.4 / %66.0 (4626) · %3.3 · 11.6 | %45.9 · %37.1 / %27.0 / %35.9 (6696) · %0.6 · 11.7 | %60.3 · %50.7 / %24.2 / %25.2 (8715) · %0.8 · 10.7 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.2 (358) · %0.0 · 20.0 | %15.7 · %11.9 / %17.2 / %70.9 (506) · %0.0 · 25.8 | %42.7 · %34.5 / %21.9 / %43.5 (689) · %0.0 · 20.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.4 · %1.0 / %30.1 / %68.8 (876) · %0.0 · 8.8 | %24.3 · %19.7 / %26.8 / %53.4 (947) · %0.0 · 16.1 | %62.9 · %56.3 / %22.8 / %20.9 (1236) · %0.0 · 13.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %20.0 · %16.1 / %0.0 / %83.9 (31) · %20.0 · 14.0 | %29.1 · %23.6 / %0.0 / %76.4 (597) · %13.5 · 21.4 | %96.7 · %92.6 / %0.0 / %7.4 (1178) · %14.0 · 5.9 |
| Darboğaz: Daire | %23.1 | %25.1 | %24.6 |
| Darboğaz: Üçgen | %25.4 | %25.7 | %24.0 |
| Darboğaz: Kare | %24.3 | %23.0 | %26.1 |
| Darboğaz: Artı | %27.1 | %26.3 | %25.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %26.9 | %39.6 | %36.4 |
| Skorun elektrikten gelen payı | %0.8 | %16.2 | %13.7 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %9.5 | %9.9 | %9.7 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %31.8; deste r² = 0.05; şans r² = 0.06; beceri ×2.09.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.5, Uyumcu ↔ ana bot aynı tohum r² 0.24):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 64.5 | 11.8 | %4.8 | 4.9 | 2.0 | 73/71/67/99 |
| Erken 11–25 | %100.0 | 109.0 | 20.7 | %8.2 | 8.1 | 4.7 | 69/66/63/99 |
| Orta 26–50 | %100.0 | 154.7 | 30.0 | %9.8 | 8.6 | 4.6 | 57/33/65/96 |
| Geç 51–80 | %98.5 | 199.4 | 39.0 | %10.5 | 9.3 | 4.4 | 47/15/57/95 |
| Uzun 81+ | %36.5 | 240.3 | 47.2 | %10.6 | 10.1 | 3.8 | 37/—/48/100 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.6 / Üçgen %24.0 / Kare %26.1 / Artı %25.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.09 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.06 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %60.3 (ham: tamam %50.7, düşen %24.2, sonda açık %25.2; 8715 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %42.7 (ham: tamam %34.5, düşen %21.9, sonda açık %43.5; 689 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %62.9 (ham: tamam %56.3, düşen %22.8, sonda açık %20.9; 1236 görev; ayrıca 326 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %96.7 (ham: tamam %92.6, düşen %0.0, sonda açık %7.4; 1178 görev) | %30.0–%85.0 | KALDI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (35/5349) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.64 (119 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %9.7 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %47.5 (1420), Hat %15.4 (117) | ikisi de ≥ %35.0 | KALDI |

## hat-kenar-2-4

Değişiklik: hatKenarEnAz=2, hatKenarEnCok=4. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.5 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.2 (4.5) | 50.9 (14.6) | 59.3 (16.5) |
| Skor %10 / ortanca / %90 | 24 / 30 / 36 | 35 / 48 / 70 | 40 / 57 / 81 |
| Skor en düşük–en yüksek | 17–48 | 22–114 | 25–162 |
| Uzunluk ort. (%99 / en çok) | 45.5 (51 / 55) | 61.8 (94 / 111) | 73.6 (114 / 127) |
| Kusursuz oranı | %0.0 | %9.8 | %9.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.1 / 10.7 | 7.3 / 21.3 |
| 10 karoda doğan görev | 1.29 | 1.38 | 1.49 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.1 · %2.3 / %32.0 / %65.8 (4632) · %1.0 · 10.8 | %43.4 · %35.0 / %27.6 / %37.4 (6486) · %0.6 · 11.1 | %57.3 · %48.1 / %23.4 / %28.5 (8133) · %0.7 · 10.4 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %5.2 · %3.5 / %0.0 / %96.5 (339) · %0.0 · 17.1 | %47.0 · %34.6 / %0.0 / %65.4 (468) · %0.0 · 19.2 | %80.7 · %63.9 / %0.3 / %35.7 (596) · %0.0 · 17.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.4 · %1.0 / %28.5 / %70.5 (884) · %0.0 · 12.6 | %22.4 · %18.1 / %27.3 / %54.6 (974) · %0.0 · 15.1 | %60.5 · %52.8 / %22.7 / %24.6 (1200) · %0.0 · 12.5 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %23.1 · %19.4 / %0.0 / %80.6 (31) · %16.7 · 15.3 | %27.8 · %22.3 / %0.0 / %77.7 (596) · %11.3 · 20.6 | %81.6 · %76.5 / %0.0 / %23.5 (1051) · %10.8 · 6.8 |
| Darboğaz: Daire | %25.7 | %25.8 | %23.2 |
| Darboğaz: Üçgen | %22.5 | %23.4 | %24.2 |
| Darboğaz: Kare | %26.9 | %25.4 | %27.5 |
| Darboğaz: Artı | %24.9 | %25.4 | %25.2 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.0 | %39.1 | %36.0 |
| Skorun elektrikten gelen payı | %0.9 | %15.8 | %13.5 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %17.6 | %18.2 | %18.9 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.2; deste r² = 0.07; şans r² = 0.09; beceri ×1.97.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.3, Uyumcu ↔ ana bot aynı tohum r² 0.28):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 60.6 | 11.9 | %9.9 | 4.8 | 1.9 | 69/92/64/93 |
| Erken 11–25 | %100.0 | 100.5 | 21.4 | %16.4 | 7.9 | 4.4 | 64/92/63/85 |
| Orta 26–50 | %100.0 | 142.1 | 31.3 | %19.3 | 8.6 | 4.3 | 53/78/58/77 |
| Geç 51–80 | %98.0 | 182.7 | 40.9 | %20.4 | 8.9 | 4.1 | 44/53/58/80 |
| Uzun 81+ | %29.8 | 222.0 | 49.6 | %20.8 | 9.7 | 3.1 | 30/—/—/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.2 / Üçgen %24.2 / Kare %27.5 / Artı %25.2 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.97 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.09 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %57.3 (ham: tamam %48.1, düşen %23.4, sonda açık %28.5; 8133 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %80.7 (ham: tamam %63.9, düşen %0.3, sonda açık %35.7; 596 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %60.5 (ham: tamam %52.8, düşen %22.7, sonda açık %24.6; 1200 görev; ayrıca 336 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %81.6 (ham: tamam %76.5, düşen %0.0, sonda açık %23.5; 1051 görev) | %30.0–%85.0 | GEÇTİ |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (28/4925) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.53 (114 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.35 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.28 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %18.9 | ≤ %15.0 | UYARI |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %43.7 (1105), Hat %53.3 (75) | ikisi de ≥ %35.0 | GEÇTİ |

## bolunme-0

Değişiklik: bolunme=0. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.7 (4.3) | 54.0 (15.5) | 63.6 (17.9) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 51 / 75 | 43 / 62 / 88 |
| Skor en düşük–en yüksek | 18–44 | 23–124 | 27–129 |
| Uzunluk ort. (%99 / en çok) | 45.7 (53 / 55) | 63.7 (97 / 112) | 77.1 (119 / 137) |
| Kusursuz oranı | %0.0 | %11.3 | %11.2 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 7.2 / 11.5 | 8.6 / 23.5 |
| 10 karoda doğan görev | 1.29 | 1.39 | 1.52 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.4 · %3.1 / %29.1 / %67.7 (4629) · %1.4 · 12.5 | %46.6 · %37.3 / %25.5 / %37.2 (6741) · %0.6 · 11.3 | %59.6 · %50.1 / %23.4 / %26.5 (8676) · %0.7 · 10.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.9 · %0.6 / %0.6 / %98.9 (348) · %0.0 · 7.0 | %25.0 · %18.8 / %9.1 / %72.2 (496) · %0.0 · 23.8 | %61.4 · %48.3 / %7.3 / %44.4 (646) · %0.0 · 19.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %1.9 / %29.7 / %68.4 (883) · %0.0 · 14.8 | %23.7 · %19.3 / %25.8 / %54.9 (946) · %0.0 · 16.7 | %64.2 · %56.5 / %21.6 / %21.9 (1255) · %0.0 · 12.9 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %19.4 · %17.1 / %0.0 / %82.9 (35) · %16.7 · 13.3 | %28.4 · %23.7 / %0.0 / %76.3 (636) · %16.6 · 18.3 | %93.7 · %88.8 / %0.0 / %11.2 (1156) · %12.4 · 5.9 |
| Darboğaz: Daire | %27.3 | %25.8 | %27.8 |
| Darboğaz: Üçgen | %24.7 | %23.6 | %24.1 |
| Darboğaz: Kare | %24.0 | %23.6 | %23.6 |
| Darboğaz: Artı | %24.1 | %27.0 | %24.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.0 | %39.3 | %36.7 |
| Skorun elektrikten gelen payı | %0.7 | %16.2 | %13.7 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.3 | %13.0 | %13.0 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %31.7; deste r² = 0.03; şans r² = 0.04; beceri ×2.07.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.3, Uyumcu ↔ ana bot aynı tohum r² 0.21):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.0 | 11.8 | %6.4 | 4.9 | 2.2 | 72/89/69/98 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.2 | 4.6 | 66/81/63/97 |
| Orta 26–50 | %100.0 | 149.7 | 30.4 | %13.1 | 8.7 | 4.7 | 57/53/61/92 |
| Geç 51–80 | %98.5 | 192.8 | 39.6 | %14.0 | 9.1 | 4.2 | 47/23/64/91 |
| Uzun 81+ | %36.0 | 232.6 | 48.3 | %15.0 | 9.4 | 4.0 | 37/—/72/96 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %27.8 / Üçgen %24.1 / Kare %23.6 / Artı %24.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.07 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.6 (ham: tamam %50.1, düşen %23.4, sonda açık %26.5; 8676 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %61.4 (ham: tamam %48.3, düşen %7.3, sonda açık %44.4; 646 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %64.2 (ham: tamam %56.5, düşen %21.6, sonda açık %21.9; 1255 görev; ayrıca 359 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.7 (ham: tamam %88.8, düşen %0.0, sonda açık %11.2; 1156 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (31/5367) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.64 (119 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.28 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %47.4 (1353), Hat %22.9 (83) | ikisi de ≥ %35.0 | KALDI |

## bolunme-30

Değişiklik: bolunme=30. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.5 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.5) | 50.0 (12.9) | 60.7 (17.0) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 35 / 48 / 67 | 41 / 58 / 84 |
| Skor en düşük–en yüksek | 14–45 | 20–104 | 18–138 |
| Uzunluk ort. (%99 / en çok) | 45.5 (51 / 53) | 60.9 (87 / 99) | 73.2 (114 / 136) |
| Kusursuz oranı | %0.0 | %9.8 | %10.3 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 5.9 / 9.9 | 7.5 / 20.7 |
| 10 karoda doğan görev | 1.30 | 1.40 | 1.52 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.9 · %2.1 / %34.3 / %63.6 (4643) · %0.0 · 13.0 | %41.3 · %33.4 / %31.1 / %35.5 (6467) · %0.6 · 11.5 | %55.5 · %46.6 / %26.6 / %26.9 (8162) · %0.8 · 10.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.2 (360) · %0.0 · 8.0 | %25.6 · %18.1 / %7.3 / %74.6 (508) · %0.0 · 23.6 | %60.4 · %47.2 / %10.8 / %42.0 (665) · %0.0 · 18.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.2 · %1.6 / %31.7 / %66.7 (880) · %0.0 · 10.7 | %20.3 · %16.0 / %32.3 / %51.7 (954) · %0.0 · 15.1 | %57.2 · %49.1 / %28.0 / %22.9 (1238) · %0.0 · 11.7 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %19.0 · %18.2 / %0.0 / %81.8 (22) · %0.0 · 24.3 | %32.5 · %26.3 / %0.0 / %73.7 (563) · %14.9 · 17.8 | %92.5 · %87.3 / %0.0 / %12.7 (1035) · %13.1 · 6.1 |
| Darboğaz: Daire | %26.2 | %23.6 | %23.0 |
| Darboğaz: Üçgen | %23.4 | %25.1 | %24.7 |
| Darboğaz: Kare | %24.7 | %25.7 | %27.6 |
| Darboğaz: Artı | %25.7 | %25.5 | %24.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %26.7 | %39.4 | %35.3 |
| Skorun elektrikten gelen payı | %0.7 | %15.2 | %14.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.3 | %13.0 | %13.0 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %31.3; deste r² = 0.05; şans r² = 0.06; beceri ×2.00.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.0, Uyumcu ↔ ana bot aynı tohum r² 0.24):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.1 | 11.8 | %6.5 | 4.9 | 1.9 | 67/82/56/99 |
| Erken 11–25 | %100.0 | 105.8 | 21.0 | %11.2 | 8.0 | 4.3 | 61/80/59/95 |
| Orta 26–50 | %100.0 | 149.6 | 30.5 | %13.2 | 8.7 | 4.3 | 51/52/57/90 |
| Geç 51–80 | %98.1 | 192.2 | 39.5 | %14.1 | 9.4 | 4.1 | 44/28/57/90 |
| Uzun 81+ | %26.5 | 232.1 | 48.0 | %14.2 | 10.3 | 3.5 | 38/—/—/95 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.0 / Üçgen %24.7 / Kare %27.6 / Artı %24.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.00 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.06 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %55.5 (ham: tamam %46.6, düşen %26.6, sonda açık %26.9; 8162 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %60.4 (ham: tamam %47.2, düşen %10.8, sonda açık %42.0; 665 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %57.2 (ham: tamam %49.1, düşen %28.0, sonda açık %22.9; 1238 görev; ayrıca 302 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.5 (ham: tamam %87.3, düşen %0.0, sonda açık %12.7; 1035 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (30/4722) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.53 (114 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.28 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %43.7 (1120), Hat %27.8 (79) | ikisi de ≥ %35.0 | UYARI |

## gorev-10

Değişiklik: gorevOlasilik=10. Bot başına 1000 oyun, tohum 1000–1999. Süre 5.3 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.2 (4.5) | 46.4 (11.7) | 50.0 (12.0) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 34 / 44 / 62 | 36 / 48 / 65 |
| Skor en düşük–en yüksek | 14–49 | 20–109 | 20–112 |
| Uzunluk ort. (%99 / en çok) | 45.2 (49 / 53) | 56.4 (78 / 90) | 61.8 (89 / 110) |
| Kusursuz oranı | %0.0 | %10.2 | %10.6 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.2 | 5.8 / 5.7 | 6.5 / 10.3 |
| 10 karoda doğan görev | 0.76 | 0.82 | 0.87 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.2 · %2.2 / %30.7 / %67.1 (2684) · %1.7 · 13.6 | %45.5 · %35.2 / %25.9 / %39.0 (3493) · %0.5 · 10.8 | %59.4 · %47.6 / %23.4 / %29.0 (3983) · %0.6 · 9.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %1.0 / %99.0 (202) · %0.0 · 0.0 | %25.3 · %17.6 / %8.6 / %73.8 (256) · %0.0 · 20.8 | %60.5 · %44.8 / %10.1 / %45.1 (297) · %0.0 · 17.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %30.5 / %69.5 (544) · %0.0 · 0.0 | %25.1 · %19.4 / %28.1 / %52.5 (551) · %0.0 · 17.4 | %62.5 · %51.4 / %21.7 / %26.8 (622) · %0.0 · 12.0 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %12.5 · %6.3 / %0.0 / %93.8 (16) · %100.0 · 0.0 | %28.7 · %23.1 / %0.0 / %76.9 (316) · %16.4 · 16.0 | %94.3 · %88.3 / %0.0 / %11.7 (503) · %12.4 · 5.7 |
| Darboğaz: Daire | %24.8 | %23.4 | %24.5 |
| Darboğaz: Üçgen | %23.9 | %25.8 | %24.5 |
| Darboğaz: Kare | %24.8 | %25.8 | %25.1 |
| Darboğaz: Artı | %26.6 | %25.2 | %26.0 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %40.0 | %38.2 |
| Skorun elektrikten gelen payı | %0.8 | %15.8 | %13.9 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.3 | %12.5 | %12.6 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.07; şans r² = 0.07; beceri ×1.65.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %0.6, Uyumcu ↔ ana bot aynı tohum r² 0.32):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.1 | 11.8 | %6.4 | 4.9 | 1.2 | 70/85/69/98 |
| Erken 11–25 | %100.0 | 105.4 | 20.9 | %11.1 | 8.2 | 2.9 | 65/63/62/95 |
| Orta 26–50 | %100.0 | 148.7 | 30.3 | %13.5 | 8.8 | 3.1 | 54/48/59/92 |
| Geç 51–80 | %92.2 | 185.0 | 37.9 | %13.9 | 9.2 | 2.9 | 39/—/59/97 |
| Uzun 81+ | %3.9 | 223.6 | 46.8 | %15.2 | 9.5 | 2.9 | —/—/—/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.5 / Üçgen %24.5 / Kare %25.1 / Artı %26.0 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.65 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.07 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.4 (ham: tamam %47.6, düşen %23.4, sonda açık %29.0; 3983 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %60.5 (ham: tamam %44.8, düşen %10.1, sonda açık %45.1; 297 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %62.5 (ham: tamam %51.4, düşen %21.7, sonda açık %26.8; 622 görev; ayrıca 156 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %94.3 (ham: tamam %88.3, düşen %0.0, sonda açık %11.7; 503 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (11/2348) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.98 (89 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 0.79 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.24 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.6 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %38.9 (262), Hat %35.7 (14) | ikisi de ≥ %35.0 | GEÇTİ |

## gorev-15

Değişiklik: gorevOlasilik=15. Bot başına 1000 oyun, tohum 1000–1999. Süre 6.5 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.3 (4.5) | 49.9 (13.9) | 55.8 (15.4) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 35 / 48 / 68 | 39 / 53 / 76 |
| Skor en düşük–en yüksek | 14–49 | 20–132 | 20–148 |
| Uzunluk ort. (%99 / en çok) | 45.4 (49 / 55) | 59.9 (88 / 103) | 68.7 (108 / 140) |
| Kusursuz oranı | %0.0 | %10.6 | %10.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.4 | 6.4 / 8.6 | 7.2 / 16.5 |
| 10 karoda doğan görev | 1.05 | 1.12 | 1.22 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.7 · %2.6 / %30.9 / %66.5 (3712) · %1.0 · 12.7 | %45.9 · %36.5 / %26.4 / %37.1 (5100) · %0.3 · 11.3 | %60.0 · %49.6 / %23.6 / %26.8 (6172) · %0.6 · 9.9 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.3 / %0.7 / %99.0 (291) · %0.0 · 33.0 | %25.6 · %18.5 / %7.3 / %74.2 (383) · %0.0 · 21.1 | %62.8 · %49.0 / %10.1 / %40.9 (465) · %0.0 · 18.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %29.9 / %69.9 (730) · %0.0 · 5.5 | %25.3 · %19.9 / %28.6 / %51.5 (767) · %0.0 · 17.0 | %60.3 · %51.3 / %23.3 / %25.4 (934) · %0.0 · 12.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %9.1 / %0.0 / %90.9 (22) · %50.0 · 2.0 | %27.2 · %22.6 / %0.0 / %77.4 (477) · %15.7 · 18.0 | %92.5 · %87.1 / %0.0 / %12.9 (835) · %12.4 · 5.8 |
| Darboğaz: Daire | %24.8 | %23.4 | %22.6 |
| Darboğaz: Üçgen | %24.0 | %25.2 | %24.9 |
| Darboğaz: Kare | %24.7 | %26.9 | %24.9 |
| Darboğaz: Artı | %26.5 | %24.5 | %27.6 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %39.3 | %37.6 |
| Skorun elektrikten gelen payı | %0.8 | %16.3 | %13.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.3 | %12.7 | %12.8 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.05; şans r² = 0.06; beceri ×1.84.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %1.4, Uyumcu ↔ ana bot aynı tohum r² 0.26):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.1 | 11.8 | %6.3 | 4.9 | 1.6 | 71/81/62/100 |
| Erken 11–25 | %100.0 | 105.6 | 20.9 | %11.0 | 8.1 | 3.7 | 67/76/62/96 |
| Orta 26–50 | %100.0 | 149.4 | 30.4 | %13.4 | 8.7 | 3.9 | 55/51/59/91 |
| Geç 51–80 | %96.5 | 189.9 | 39.0 | %14.0 | 9.0 | 3.6 | 46/37/54/88 |
| Uzun 81+ | %16.5 | 233.2 | 47.9 | %14.2 | 9.9 | 3.6 | 40/—/—/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %22.6 / Üçgen %24.9 / Kare %24.9 / Artı %27.6 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.84 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.06 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %60.0 (ham: tamam %49.6, düşen %23.6, sonda açık %26.8; 6172 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %62.8 (ham: tamam %49.0, düşen %10.1, sonda açık %40.9; 465 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %60.3 (ham: tamam %51.3, düşen %23.3, sonda açık %25.4; 934 görev; ayrıca 238 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.5 (ham: tamam %87.1, düşen %0.0, sonda açık %12.9; 835 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (18/3769) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.40 (108 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.10 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.28 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.8 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %45.9 (708), Hat %37.2 (43) | ikisi de ≥ %35.0 | GEÇTİ |

## gorev-25

Değişiklik: gorevOlasilik=25. Bot başına 1000 oyun, tohum 1000–1999. Süre 10.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.5 (4.6) | 56.1 (17.3) | 69.7 (22.0) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 38 / 53 / 77 | 45 / 66 / 99 |
| Skor en düşük–en yüksek | 14–49 | 20–152 | 20–174 |
| Uzunluk ort. (%99 / en çok) | 45.6 (53 / 57) | 66.1 (106 / 114) | 83.4 (138 / 162) |
| Kusursuz oranı | %0.0 | %11.3 | %10.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 7.5 / 13.6 | 8.9 / 29.5 |
| 10 karoda doğan görev | 1.53 | 1.61 | 1.77 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.7 · %2.6 / %32.0 / %65.4 (5441) · %0.7 · 13.8 | %44.5 · %36.4 / %27.6 / %36.0 (8059) · %0.4 · 11.8 | %58.5 · %50.0 / %24.2 / %25.7 (10838) · %0.7 · 11.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.2 / %0.5 / %99.3 (407) · %0.0 · 33.0 | %28.4 · %21.6 / %7.8 / %70.6 (589) · %0.0 · 25.2 | %59.5 · %47.5 / %10.0 / %42.6 (834) · %0.0 · 21.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.9 · %0.7 / %28.9 / %70.4 (1072) · %0.0 · 12.9 | %24.6 · %20.6 / %28.8 / %50.7 (1192) · %0.0 · 17.0 | %62.8 · %56.2 / %23.0 / %20.8 (1609) · %0.0 · 13.6 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %10.0 · %6.7 / %0.0 / %93.3 (45) · %33.3 · 12.3 | %30.6 · %25.6 / %0.0 / %74.4 (763) · %14.9 · 18.5 | %91.5 · %87.6 / %0.0 / %12.4 (1470) · %11.6 · 6.4 |
| Darboğaz: Daire | %24.4 | %23.7 | %25.8 |
| Darboğaz: Üçgen | %24.2 | %25.5 | %24.2 |
| Darboğaz: Kare | %24.8 | %27.2 | %25.1 |
| Darboğaz: Artı | %26.6 | %23.6 | %25.0 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.5 | %34.7 |
| Skorun elektrikten gelen payı | %0.7 | %16.6 | %13.8 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %13.0 | %13.1 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.02; şans r² = 0.03; beceri ×2.29.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.9, Uyumcu ↔ ana bot aynı tohum r² 0.20):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.4 | 71/85/62/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %11.0 | 8.0 | 5.4 | 66/77/64/95 |
| Orta 26–50 | %100.0 | 150.4 | 30.6 | %13.3 | 8.6 | 4.9 | 57/55/65/89 |
| Geç 51–80 | %99.2 | 195.6 | 40.2 | %14.0 | 9.1 | 4.8 | 47/30/59/89 |
| Uzun 81+ | %50.3 | 238.9 | 49.3 | %14.2 | 10.1 | 4.4 | 41/17/59/92 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.8 / Üçgen %24.2 / Kare %25.1 / Artı %25.0 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.29 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.5 (ham: tamam %50.0, düşen %24.2, sonda açık %25.7; 10838 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %59.5 (ham: tamam %47.5, düşen %10.0, sonda açık %42.6; 834 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %62.8 (ham: tamam %56.2, düşen %23.0, sonda açık %20.8; 1609 görev; ayrıca 422 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.5 (ham: tamam %87.6, düşen %0.0, sonda açık %12.4; 1470 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (36/6722) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.07 (138 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.59 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.32 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.1 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %47.1 (2039), Hat %30.0 (130) | ikisi de ≥ %35.0 | UYARI |

## gorev-30

Değişiklik: gorevOlasilik=30. Bot başına 1000 oyun, tohum 1000–1999. Süre 12.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.5 (4.7) | 59.3 (19.0) | 77.2 (23.9) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 39 / 56 / 82 | 49 / 74 / 110 |
| Skor en düşük–en yüksek | 14–49 | 20–152 | 20–175 |
| Uzunluk ort. (%99 / en çok) | 45.7 (53 / 57) | 69.1 (109 / 131) | 91.5 (152 / 178) |
| Kusursuz oranı | %0.0 | %11.6 | %10.8 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 8.0 / 16.1 | 9.9 / 36.6 |
| 10 karoda doğan görev | 1.72 | 1.80 | 1.99 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.7 · %2.7 / %32.4 / %64.9 (6148) · %0.6 · 14.0 | %44.1 · %36.6 / %28.4 / %35.1 (9434) · %0.3 · 12.1 | %57.8 · %50.4 / %24.9 / %24.7 (13353) · %0.7 · 11.9 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.3 · %0.2 / %0.4 / %99.4 (470) · %0.0 · 33.0 | %29.0 · %22.6 / %8.7 / %68.7 (702) · %0.0 · 27.0 | %59.5 · %49.3 / %10.1 / %40.6 (1032) · %0.0 · 23.0 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.1 · %0.8 / %29.2 / %70.0 (1214) · %0.0 · 11.5 | %24.5 · %20.7 / %28.4 / %50.9 (1384) · %0.0 · 17.7 | %62.7 · %56.5 / %23.6 / %19.9 (1949) · %0.0 · 14.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %18.8 · %12.5 / %0.0 / %87.5 (48) · %33.3 · 12.5 | %31.7 · %27.1 / %0.0 / %72.9 (883) · %12.1 · 21.0 | %92.2 · %87.9 / %0.0 / %12.1 (1831) · %10.6 · 7.2 |
| Darboğaz: Daire | %24.2 | %23.9 | %24.7 |
| Darboğaz: Üçgen | %24.3 | %25.0 | %25.1 |
| Darboğaz: Kare | %24.8 | %26.9 | %25.6 |
| Darboğaz: Artı | %26.8 | %24.1 | %24.6 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.1 | %37.7 | %34.0 |
| Skorun elektrikten gelen payı | %0.7 | %17.2 | %14.5 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %13.2 | %13.4 |
| Erken çöküş | %0.0 | %0.1 | %0.3 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.02; şans r² = 0.02; beceri ×2.53.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %5.5, Uyumcu ↔ ana bot aynı tohum r² 0.17):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.7 | 71/87/62/99 |
| Erken 11–25 | %100.0 | 105.8 | 20.9 | %10.9 | 8.0 | 6.0 | 65/82/66/97 |
| Orta 26–50 | %100.0 | 150.9 | 30.7 | %13.2 | 8.5 | 5.6 | 59/56/65/91 |
| Geç 51–80 | %99.6 | 197.3 | 40.5 | %14.1 | 9.2 | 5.2 | 48/37/60/89 |
| Uzun 81+ | %65.9 | 243.1 | 50.5 | %14.7 | 9.8 | 4.7 | 36/15/53/90 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.7 / Üçgen %25.1 / Kare %25.6 / Artı %24.6 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.53 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %57.8 (ham: tamam %50.4, düşen %24.9, sonda açık %24.7; 13353 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %59.5 (ham: tamam %49.3, düşen %10.1, sonda açık %40.6; 1032 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %62.7 (ham: tamam %56.5, düşen %23.6, sonda açık %19.9; 1949 görev; ayrıca 507 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.2 (ham: tamam %87.9, düşen %0.0, sonda açık %12.1; 1831 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (46/8340) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.3 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.38 (152 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.79 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.31 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.4 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %48.2 (2789), Hat %36.8 (190) | ikisi de ≥ %35.0 | GEÇTİ |

## gorev-azalma-70

Açık görev başına olasılık daha hızlı düşer (aynı anda az görev).

Değişiklik: gorevAzalma=70. Bot başına 1000 oyun, tohum 1000–1999. Süre 6.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.5) | 50.3 (13.6) | 57.4 (15.1) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 36 / 48 / 68 | 40 / 56 / 77 |
| Skor en düşük–en yüksek | 14–49 | 20–132 | 20–140 |
| Uzunluk ort. (%99 / en çok) | 45.5 (51 / 55) | 60.4 (85 / 103) | 70.5 (105 / 140) |
| Kusursuz oranı | %0.0 | %10.6 | %10.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.4 / 9.0 | 7.4 / 18.1 |
| 10 karoda doğan görev | 1.03 | 1.12 | 1.28 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.0 · %3.0 / %32.5 / %64.6 (3651) · %0.9 · 12.6 | %46.3 · %37.9 / %27.1 / %34.9 (5098) · %0.3 · 11.2 | %60.1 · %50.6 / %23.5 / %25.9 (6616) · %0.5 · 9.9 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.4 / %0.7 / %98.9 (278) · %0.0 · 33.0 | %27.9 · %21.3 / %8.5 / %70.2 (376) · %0.0 · 22.0 | %62.2 · %50.6 / %9.4 / %40.0 (490) · %0.0 · 18.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %31.8 / %67.8 (721) · %0.0 · 14.0 | %26.1 · %21.3 / %29.0 / %49.7 (769) · %0.0 · 16.7 | %61.2 · %52.8 / %23.8 / %23.4 (988) · %0.0 · 12.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %13.0 · %10.3 / %0.0 / %89.7 (29) · %33.3 · 12.3 | %30.3 · %24.8 / %0.0 / %75.2 (500) · %20.2 · 17.2 | %91.8 · %86.5 / %0.0 / %13.5 (923) · %11.8 · 6.2 |
| Darboğaz: Daire | %24.6 | %23.3 | %22.6 |
| Darboğaz: Üçgen | %24.1 | %24.8 | %24.5 |
| Darboğaz: Kare | %24.8 | %27.3 | %24.8 |
| Darboğaz: Artı | %26.5 | %24.6 | %28.1 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %39.3 | %37.1 |
| Skorun elektrikten gelen payı | %0.8 | %16.4 | %13.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.7 | %12.8 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.06; şans r² = 0.06; beceri ×1.89.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.0, Uyumcu ↔ ana bot aynı tohum r² 0.23):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 1.9 | 71/87/62/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 4.2 | 66/70/62/95 |
| Orta 26–50 | %100.0 | 149.4 | 30.4 | %13.3 | 8.7 | 3.9 | 55/48/62/89 |
| Geç 51–80 | %98.1 | 190.6 | 39.1 | %13.9 | 9.2 | 3.7 | 46/39/53/88 |
| Uzun 81+ | %19.9 | 228.3 | 47.1 | %14.7 | 9.1 | 3.3 | 43/—/—/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %22.6 / Üçgen %24.5 / Kare %24.8 / Artı %28.1 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.89 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.06 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %60.1 (ham: tamam %50.6, düşen %23.5, sonda açık %25.9; 6616 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %62.2 (ham: tamam %50.6, düşen %9.4, sonda açık %40.0; 490 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %61.2 (ham: tamam %52.8, düşen %23.8, sonda açık %23.4; 988 görev; ayrıca 246 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.8 (ham: tamam %86.5, düşen %0.0, sonda açık %13.5; 923 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (17/4116) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.33 (105 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.15 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.26 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.8 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %46.1 (770), Hat %39.1 (46) | ikisi de ≥ %35.0 | GEÇTİ |

## gorev-azalma-95

Değişiklik: gorevAzalma=95. Bot başına 1000 oyun, tohum 1000–1999. Süre 10.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 56.6 (18.7) | 68.0 (21.6) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 38 / 53 / 79 | 44 / 64 / 100 |
| Skor en düşük–en yüksek | 14–49 | 20–159 | 20–164 |
| Uzunluk ort. (%99 / en çok) | 45.6 (53 / 55) | 66.4 (110 / 128) | 82.3 (142 / 155) |
| Kusursuz oranı | %0.0 | %11.3 | %10.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 7.5 / 13.9 | 8.8 / 28.4 |
| 10 karoda doğan görev | 1.61 | 1.69 | 1.80 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.4 · %2.4 / %30.7 / %67.0 (5757) · %0.7 · 13.4 | %43.7 · %34.8 / %27.1 / %38.1 (8599) · %0.4 · 11.9 | %57.3 · %48.1 / %23.8 / %28.1 (10934) · %0.6 · 11.4 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.2 / %0.5 / %99.3 (427) · %0.0 · 33.0 | %27.2 · %20.0 / %8.1 / %71.9 (615) · %0.0 · 25.8 | %59.5 · %45.2 / %10.1 / %44.7 (812) · %0.0 · 22.0 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.1 · %0.7 / %26.9 / %72.4 (1120) · %0.0 · 10.4 | %25.5 · %20.7 / %27.1 / %52.2 (1244) · %0.0 · 18.1 | %61.3 · %54.1 / %22.5 / %23.4 (1609) · %0.0 · 13.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %12.5 · %8.3 / %0.0 / %91.7 (36) · %33.3 · 12.3 | %28.8 · %23.6 / %0.0 / %76.4 (784) · %15.1 · 19.5 | %91.8 · %86.0 / %0.0 / %14.0 (1425) · %10.9 · 6.8 |
| Darboğaz: Daire | %24.4 | %23.7 | %23.6 |
| Darboğaz: Üçgen | %24.1 | %25.1 | %26.6 |
| Darboğaz: Kare | %24.9 | %27.3 | %24.5 |
| Darboğaz: Artı | %26.6 | %24.0 | %25.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.3 | %38.3 | %35.7 |
| Skorun elektrikten gelen payı | %0.8 | %16.8 | %13.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %13.0 | %13.1 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.02; şans r² = 0.03; beceri ×2.23.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %4.6, Uyumcu ↔ ana bot aynı tohum r² 0.23):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.1 | 71/84/62/99 |
| Erken 11–25 | %100.0 | 105.8 | 20.9 | %10.9 | 8.0 | 5.0 | 66/78/65/96 |
| Orta 26–50 | %100.0 | 150.2 | 30.6 | %13.4 | 8.5 | 4.9 | 56/53/61/90 |
| Geç 51–80 | %98.7 | 195.9 | 40.2 | %14.0 | 9.1 | 4.9 | 46/29/57/89 |
| Uzun 81+ | %47.0 | 243.4 | 50.1 | %14.0 | 9.6 | 4.4 | 39/33/59/90 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.6 / Üçgen %26.6 / Kare %24.5 / Artı %25.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.23 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %57.3 (ham: tamam %48.1, düşen %23.8, sonda açık %28.1; 10934 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %59.5 (ham: tamam %45.2, düşen %10.1, sonda açık %44.7; 812 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %61.3 (ham: tamam %54.1, düşen %22.5, sonda açık %23.4; 1609 görev; ayrıca 426 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.8 (ham: tamam %86.0, düşen %0.0, sonda açık %14.0; 1425 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (32/6498) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.16 (142 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.62 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.32 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.1 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %45.8 (2073), Hat %29.3 (116) | ikisi de ≥ %35.0 | UYARI |

## buyutme-taban-3

Değişiklik: buyutmeTaban=3. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.6 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.5 (4.6) | 54.5 (16.1) | 64.4 (18.8) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 52 / 74 | 43 / 62 / 91 |
| Skor en düşük–en yüksek | 14–49 | 20–142 | 20–132 |
| Uzunluk ort. (%99 / en çok) | 45.7 (53 / 59) | 64.6 (98 / 108) | 77.9 (119 / 139) |
| Kusursuz oranı | %0.0 | %11.1 | %10.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 7.2 / 12.4 | 8.4 / 24.6 |
| 10 karoda doğan görev | 1.30 | 1.39 | 1.54 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.9 · %3.6 / %31.4 / %65.0 (4663) · %1.2 · 12.7 | %49.1 · %39.8 / %25.5 / %34.7 (6831) · %0.8 · 10.2 | %61.3 · %52.3 / %22.7 / %25.1 (8776) · %1.1 · 9.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %27.6 · %20.3 / %7.7 / %72.0 (492) · %0.0 · 24.6 | %59.6 · %47.3 / %10.3 / %42.4 (651) · %0.0 · 20.1 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.4 / %70.2 (905) · %0.0 · 11.3 | %24.7 · %20.3 / %27.9 / %51.8 (1017) · %0.0 · 17.5 | %61.9 · %53.9 / %22.3 / %23.9 (1312) · %0.0 · 13.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %16.7 · %11.4 / %0.0 / %88.6 (35) · %25.0 · 13.0 | %31.1 · %26.5 / %0.0 / %73.5 (669) · %16.9 · 18.3 | %91.7 · %86.8 / %0.0 / %13.2 (1238) · %10.1 · 6.8 |
| Darboğaz: Daire | %24.7 | %23.6 | %23.9 |
| Darboğaz: Üçgen | %24.2 | %25.0 | %25.5 |
| Darboğaz: Kare | %24.7 | %27.6 | %23.0 |
| Darboğaz: Artı | %26.5 | %23.9 | %27.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.1 | %38.7 | %36.0 |
| Skorun elektrikten gelen payı | %0.8 | %16.5 | %13.7 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %13.1 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.03; şans r² = 0.04; beceri ×2.11.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.9, Uyumcu ↔ ana bot aynı tohum r² 0.22):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.1 | 11.8 | %6.3 | 4.9 | 2.4 | 76/81/65/99 |
| Erken 11–25 | %100.0 | 105.9 | 21.0 | %10.9 | 8.1 | 4.8 | 69/77/65/96 |
| Orta 26–50 | %100.0 | 149.6 | 30.5 | %13.5 | 8.6 | 4.6 | 57/55/62/89 |
| Geç 51–80 | %98.3 | 193.1 | 39.7 | %14.1 | 9.1 | 4.4 | 49/24/56/87 |
| Uzun 81+ | %39.7 | 231.4 | 47.7 | %14.3 | 9.9 | 3.7 | 39/—/58/91 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.9 / Üçgen %25.5 / Kare %23.0 / Artı %27.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.11 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %61.3 (ham: tamam %52.3, düşen %22.7, sonda açık %25.1; 8776 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %59.6 (ham: tamam %47.3, düşen %10.3, sonda açık %42.4; 651 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %61.9 (ham: tamam %53.9, düşen %22.3, sonda açık %23.9; 1312 görev; ayrıca 325 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.7 (ham: tamam %86.8, düşen %0.0, sonda açık %13.2; 1238 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.9 (52/5604) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.64 (119 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.1 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %49.1 (1514), Hat %24.5 (94) | ikisi de ≥ %35.0 | KALDI |

## buyutme-taban-5

Değişiklik: buyutmeTaban=5. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.7 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.3 (4.5) | 51.7 (14.7) | 60.1 (17.3) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 36 / 49 / 70 | 40 / 57 / 84 |
| Skor en düşük–en yüksek | 14–49 | 20–139 | 20–138 |
| Uzunluk ort. (%99 / en çok) | 45.4 (53 / 53) | 61.7 (93 / 108) | 73.3 (112 / 135) |
| Kusursuz oranı | %0.0 | %10.8 | %10.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.4 | 6.6 / 10.1 | 7.7 / 20.7 |
| 10 karoda doğan görev | 1.30 | 1.37 | 1.51 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.8 · %2.0 / %31.7 / %66.2 (4628) · %0.0 · 14.0 | %42.0 · %33.4 / %28.1 / %38.5 (6476) · %0.3 · 12.5 | %55.5 · %46.3 / %24.8 / %28.9 (8153) · %0.5 · 11.7 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (348) · %0.0 · 33.0 | %27.4 · %20.0 / %7.2 / %72.8 (471) · %0.0 · 23.6 | %62.4 · %49.1 / %8.2 / %42.7 (595) · %0.0 · 19.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.7 / %69.9 (897) · %0.0 · 11.3 | %25.1 · %20.1 / %27.7 / %52.1 (978) · %0.0 · 16.2 | %60.1 · %52.4 / %23.4 / %24.3 (1228) · %0.0 · 12.5 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %12.5 · %8.3 / %0.0 / %91.7 (24) · %50.0 · 16.5 | %28.2 · %22.9 / %0.0 / %77.1 (536) · %13.8 · 19.3 | %91.3 · %85.3 / %0.0 / %14.7 (1066) · %11.7 · 6.5 |
| Darboğaz: Daire | %24.5 | %23.7 | %24.8 |
| Darboğaz: Üçgen | %24.1 | %25.0 | %25.8 |
| Darboğaz: Kare | %24.7 | %27.4 | %23.1 |
| Darboğaz: Artı | %26.7 | %23.9 | %26.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.3 | %39.0 | %36.3 |
| Skorun elektrikten gelen payı | %0.8 | %16.4 | %13.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.8 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.03; şans r² = 0.04; beceri ×1.98.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.1, Uyumcu ↔ ana bot aynı tohum r² 0.23):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 1.6 | 68/85/64/98 |
| Erken 11–25 | %100.0 | 105.8 | 20.9 | %10.9 | 8.1 | 4.4 | 64/76/62/94 |
| Orta 26–50 | %100.0 | 149.6 | 30.5 | %13.4 | 8.6 | 4.3 | 51/54/58/90 |
| Geç 51–80 | %97.4 | 192.7 | 39.5 | %13.9 | 9.1 | 4.1 | 40/27/59/89 |
| Uzun 81+ | %29.7 | 231.8 | 47.9 | %14.4 | 10.0 | 3.4 | 31/—/—/95 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.8 / Üçgen %25.8 / Kare %23.1 / Artı %26.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.98 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %55.5 (ham: tamam %46.3, düşen %24.8, sonda açık %28.9; 8153 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %62.4 (ham: tamam %49.1, düşen %8.2, sonda açık %42.7; 595 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %60.1 (ham: tamam %52.4, düşen %23.4, sonda açık %24.3; 1228 görev; ayrıca 299 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.3 (ham: tamam %85.3, düşen %0.0, sonda açık %14.7; 1066 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (20/4709) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.49 (112 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.36 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %40.2 (1140), Hat %26.7 (60) | ikisi de ≥ %35.0 | UYARI |

## buyutme-adim-15

Değişiklik: buyutmeAdim=15. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.7 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.5) | 52.2 (15.0) | 60.3 (16.8) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 36 / 50 / 71 | 40 / 58 / 84 |
| Skor en düşük–en yüksek | 14–49 | 20–142 | 20–130 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 53) | 62.2 (94 / 108) | 74.0 (110 / 122) |
| Kusursuz oranı | %0.0 | %10.8 | %10.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.7 / 10.4 | 7.8 / 21.2 |
| 10 karoda doğan görev | 1.30 | 1.38 | 1.52 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.6 · %2.6 / %31.6 / %65.8 (4643) · %0.0 · 13.6 | %43.3 · %34.5 / %27.2 / %38.3 (6533) · %0.3 · 12.0 | %56.3 · %46.9 / %24.3 / %28.8 (8276) · %0.5 · 11.2 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (349) · %0.0 · 33.0 | %27.2 · %19.9 / %7.2 / %72.9 (472) · %0.0 · 23.6 | %61.0 · %48.3 / %10.0 / %41.7 (609) · %0.0 · 19.8 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (901) · %0.0 · 11.3 | %25.0 · %20.0 / %27.5 / %52.4 (988) · %0.0 · 16.3 | %61.3 · %53.2 / %22.8 / %24.0 (1238) · %0.0 · 13.0 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %15.0 · %10.3 / %0.0 / %89.7 (29) · %33.3 · 12.3 | %29.5 · %24.5 / %0.0 / %75.5 (563) · %17.4 · 18.7 | %91.3 · %86.0 / %0.0 / %14.0 (1090) · %11.2 · 6.4 |
| Darboğaz: Daire | %24.4 | %23.7 | %24.6 |
| Darboğaz: Üçgen | %24.0 | %24.7 | %25.8 |
| Darboğaz: Kare | %24.9 | %27.4 | %24.4 |
| Darboğaz: Artı | %26.7 | %24.1 | %25.2 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %39.0 | %36.8 |
| Skorun elektrikten gelen payı | %0.8 | %16.4 | %13.1 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.8 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.03; şans r² = 0.03; beceri ×1.99.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.5, Uyumcu ↔ ana bot aynı tohum r² 0.22):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.0 | 71/83/63/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 4.4 | 64/78/64/96 |
| Orta 26–50 | %100.0 | 149.8 | 30.5 | %13.4 | 8.6 | 4.3 | 51/53/60/89 |
| Geç 51–80 | %97.7 | 193.1 | 39.6 | %14.0 | 9.0 | 4.1 | 42/23/59/88 |
| Uzun 81+ | %30.4 | 231.1 | 47.7 | %14.2 | 9.7 | 3.4 | 20/—/—/88 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.6 / Üçgen %25.8 / Kare %24.4 / Artı %25.2 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.99 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %56.3 (ham: tamam %46.9, düşen %24.3, sonda açık %28.8; 8276 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %61.0 (ham: tamam %48.3, düşen %10.0, sonda açık %41.7; 609 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %61.3 (ham: tamam %53.2, düşen %22.8, sonda açık %24.0; 1238 görev; ayrıca 309 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.3 (ham: tamam %86.0, düşen %0.0, sonda açık %14.0; 1090 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (21/4836) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.44 (110 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.28 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %41.8 (1152), Hat %22.9 (70) | ikisi de ≥ %35.0 | KALDI |

## buyutme-adim-40

Değişiklik: buyutmeAdim=40. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 53.6 (15.8) | 63.1 (18.8) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 51 / 73 | 42 / 60 / 89 |
| Skor en düşük–en yüksek | 14–49 | 20–142 | 20–138 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 55) | 63.6 (97 / 108) | 76.5 (118 / 134) |
| Kusursuz oranı | %0.0 | %11.0 | %10.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 7.0 / 11.7 | 8.0 / 23.5 |
| 10 karoda doğan görev | 1.30 | 1.39 | 1.53 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4645) · %0.8 · 13.3 | %46.8 · %37.8 / %26.7 / %35.5 (6705) · %0.5 · 11.1 | %59.8 · %50.6 / %23.6 / %25.8 (8589) · %0.9 · 10.2 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %27.1 · %19.8 / %7.0 / %73.3 (486) · %0.0 · 23.8 | %60.6 · %47.4 / %9.8 / %42.8 (635) · %0.0 · 19.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (901) · %0.0 · 11.3 | %24.9 · %20.2 / %27.7 / %52.1 (1009) · %0.0 · 16.9 | %62.5 · %55.0 / %22.4 / %22.7 (1297) · %0.0 · 13.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.5 · %25.4 / %0.0 / %74.6 (629) · %16.9 · 18.3 | %91.9 · %86.3 / %0.0 / %13.7 (1199) · %10.5 · 6.5 |
| Darboğaz: Daire | %24.5 | %23.2 | %25.0 |
| Darboğaz: Üçgen | %24.0 | %24.7 | %24.3 |
| Darboğaz: Kare | %24.8 | %28.0 | %24.4 |
| Darboğaz: Artı | %26.7 | %24.2 | %26.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.8 | %36.3 |
| Skorun elektrikten gelen payı | %0.8 | %16.5 | %13.5 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %13.0 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.04; şans r² = 0.04; beceri ×2.08.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.0, Uyumcu ↔ ana bot aynı tohum r² 0.22):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.0 | 71/82/63/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 4.6 | 66/78/64/96 |
| Orta 26–50 | %100.0 | 149.8 | 30.5 | %13.3 | 8.5 | 4.6 | 57/53/63/89 |
| Geç 51–80 | %98.2 | 193.7 | 39.7 | %14.0 | 9.2 | 4.4 | 48/27/59/89 |
| Uzun 81+ | %36.4 | 234.6 | 48.3 | %14.0 | 10.0 | 3.6 | 40/—/67/100 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.0 / Üçgen %24.3 / Kare %24.4 / Artı %26.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.08 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.8 (ham: tamam %50.6, düşen %23.6, sonda açık %25.8; 8589 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %60.6 (ham: tamam %47.4, düşen %9.8, sonda açık %42.8; 635 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %62.5 (ham: tamam %55.0, düşen %22.4, sonda açık %22.7; 1297 görev; ayrıca 304 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.9 (ham: tamam %86.3, düşen %0.0, sonda açık %13.7; 1199 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (37/5360) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.62 (118 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %48.2 (1394), Hat %26.7 (75) | ikisi de ≥ %35.0 | UYARI |

## odul-3

Değişiklik: gorevOdul=3. Bot başına 1000 oyun, tohum 1000–1999. Süre 6.7 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.3 (4.5) | 49.3 (12.6) | 54.6 (13.7) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 36 / 47 / 66 | 39 / 53 / 73 |
| Skor en düşük–en yüksek | 14–49 | 20–109 | 20–123 |
| Uzunluk ort. (%99 / en çok) | 45.4 (51 / 53) | 59.2 (83 / 92) | 67.7 (99 / 112) |
| Kusursuz oranı | %0.0 | %10.5 | %10.1 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.4 | 6.2 / 8.0 | 6.9 / 15.9 |
| 10 karoda doğan görev | 1.30 | 1.40 | 1.55 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4631) · %0.8 · 13.3 | %45.8 · %36.2 / %26.6 / %37.2 (6310) · %0.4 · 11.0 | %59.8 · %49.5 / %23.1 / %27.4 (7715) · %0.7 · 9.9 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %26.7 · %19.2 / %7.0 / %73.9 (459) · %0.0 · 22.5 | %61.0 · %46.9 / %9.1 / %44.1 (572) · %0.0 · 18.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (897) · %0.0 · 11.3 | %25.4 · %20.0 / %27.4 / %52.6 (967) · %0.0 · 16.2 | %61.1 · %52.2 / %21.9 / %26.0 (1183) · %0.0 · 12.6 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %28.8 · %22.7 / %0.0 / %77.3 (573) · %18.5 · 14.8 | %91.4 · %83.9 / %0.0 / %16.1 (1048) · %11.6 · 5.9 |
| Darboğaz: Daire | %24.7 | %24.4 | %23.2 |
| Darboğaz: Üçgen | %24.0 | %25.1 | %25.4 |
| Darboğaz: Kare | %24.9 | %25.6 | %25.0 |
| Darboğaz: Artı | %26.4 | %25.0 | %26.4 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.3 | %39.2 | %37.2 |
| Skorun elektrikten gelen payı | %0.8 | %16.2 | %12.7 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.3 | %12.7 | %12.7 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.07; şans r² = 0.08; beceri ×1.80.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %1.9, Uyumcu ↔ ana bot aynı tohum r² 0.23):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 1.6 | 71/81/63/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 3.8 | 66/74/64/96 |
| Orta 26–50 | %100.0 | 149.7 | 30.5 | %13.3 | 8.6 | 3.7 | 54/51/60/87 |
| Geç 51–80 | %97.7 | 190.6 | 39.0 | %13.8 | 9.2 | 3.6 | 47/17/55/89 |
| Uzun 81+ | %12.0 | 229.8 | 46.8 | %13.2 | 9.0 | 3.0 | —/—/—/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.2 / Üçgen %25.4 / Kare %25.0 / Artı %26.4 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.80 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.08 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.8 (ham: tamam %49.5, düşen %23.1, sonda açık %27.4; 7715 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %61.0 (ham: tamam %46.9, düşen %9.1, sonda açık %44.1; 572 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %61.1 (ham: tamam %52.2, düşen %21.9, sonda açık %26.0; 1183 görev; ayrıca 273 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.4 (ham: tamam %83.9, düşen %0.0, sonda açık %16.1; 1048 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (27/4704) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.20 (99 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.40 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.25 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.7 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %47.3 (771), Hat %17.1 (41) | ikisi de ≥ %35.0 | KALDI |

## odul-5

Değişiklik: gorevOdul=5. Bot başına 1000 oyun, tohum 1000–1999. Süre 10.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.5 (4.7) | 57.5 (19.3) | 72.0 (25.3) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 38 / 54 / 82 | 44 / 67 / 106 |
| Skor en düşük–en yüksek | 14–50 | 20–172 | 20–186 |
| Uzunluk ort. (%99 / en çok) | 45.7 (55 / 57) | 67.2 (109 / 124) | 85.8 (150 / 176) |
| Kusursuz oranı | %0.0 | %11.4 | %11.1 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 7.6 / 14.6 | 9.5 / 31.4 |
| 10 karoda doğan görev | 1.30 | 1.36 | 1.49 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4654) · %0.8 · 13.3 | %44.7 · %36.3 / %27.3 / %36.5 (6982) · %0.4 · 11.8 | %58.1 · %49.8 / %24.1 / %26.1 (9400) · %0.7 · 11.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (351) · %0.0 · 33.0 | %27.0 · %20.1 / %7.2 / %72.7 (502) · %0.0 · 25.0 | %59.0 · %48.4 / %9.9 / %41.7 (708) · %0.0 · 22.2 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.1 (903) · %0.0 · 11.3 | %24.9 · %20.5 / %27.7 / %51.8 (1037) · %0.0 · 17.4 | %63.3 · %56.9 / %23.1 / %20.0 (1391) · %0.0 · 13.8 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %13.6 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.1 · %26.5 / %0.0 / %73.5 (626) · %15.1 · 19.7 | %91.5 · %88.2 / %0.0 / %11.8 (1284) · %11.1 · 7.0 |
| Darboğaz: Daire | %24.4 | %23.9 | %25.3 |
| Darboğaz: Üçgen | %24.5 | %24.4 | %25.4 |
| Darboğaz: Kare | %24.8 | %27.2 | %23.9 |
| Darboğaz: Artı | %26.3 | %24.4 | %25.4 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.1 | %38.3 | %35.8 |
| Skorun elektrikten gelen payı | %0.7 | %17.1 | %14.0 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %13.1 | %13.2 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.02; şans r² = 0.02; beceri ×2.36.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %6.6, Uyumcu ↔ ana bot aynı tohum r² 0.18):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.4 | 71/83/64/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 5.4 | 67/81/65/97 |
| Orta 26–50 | %100.0 | 149.8 | 30.5 | %13.3 | 8.6 | 5.2 | 56/58/65/89 |
| Geç 51–80 | %98.7 | 194.7 | 40.0 | %14.2 | 9.1 | 5.0 | 48/31/60/87 |
| Uzun 81+ | %54.4 | 244.2 | 50.2 | %14.1 | 9.9 | 4.4 | 38/17/58/92 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.3 / Üçgen %25.4 / Kare %23.9 / Artı %25.4 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.36 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.1 (ham: tamam %49.8, düşen %24.1, sonda açık %26.1; 9400 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %59.0 (ham: tamam %48.4, düşen %9.9, sonda açık %41.7; 708 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %63.3 (ham: tamam %56.9, düşen %23.1, sonda açık %20.0; 1391 görev; ayrıca 341 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.5 (ham: tamam %88.2, düşen %0.0, sonda açık %11.8; 1284 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (31/5817) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.33 (150 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.34 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.35 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.2 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %48.5 (1753), Hat %31.0 (116) | ikisi de ≥ %35.0 | UYARI |

## odul-6

Değişiklik: gorevOdul=6. Bot başına 1000 oyun, tohum 1000–1999. Süre 12.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.6 (4.7) | 62.9 (23.5) | 84.7 (34.2) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 39 / 59 / 93 | 47 / 77 / 128 |
| Skor en düşük–en yüksek | 14–50 | 20–192 | 20–238 |
| Uzunluk ort. (%99 / en çok) | 45.8 (57 / 59) | 72.3 (128 / 143) | 98.1 (185 / 242) |
| Kusursuz oranı | %0.0 | %12.0 | %11.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.8 | 8.7 / 18.7 | 11.5 / 41.6 |
| 10 karoda doğan görev | 1.30 | 1.34 | 1.45 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4664) · %0.8 · 13.3 | %44.5 · %36.8 / %27.7 / %35.5 (7386) · %0.4 · 12.6 | %56.9 · %49.6 / %24.9 / %25.6 (10512) · %0.7 · 12.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (352) · %0.0 · 33.0 | %27.1 · %20.9 / %8.0 / %71.0 (535) · %0.0 · 27.6 | %60.1 · %49.4 / %10.5 / %40.0 (797) · %0.0 · 24.8 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (904) · %0.0 · 11.3 | %24.7 · %20.7 / %28.0 / %51.3 (1079) · %0.0 · 18.5 | %64.8 · %59.0 / %23.6 / %17.4 (1533) · %0.0 · 14.7 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %13.0 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.4 · %27.3 / %0.0 / %72.7 (671) · %13.7 · 21.8 | %91.4 · %88.9 / %0.0 / %11.1 (1414) · %10.3 · 7.7 |
| Darboğaz: Daire | %24.8 | %24.8 | %25.1 |
| Darboğaz: Üçgen | %24.4 | %24.9 | %24.6 |
| Darboğaz: Kare | %24.6 | %26.4 | %23.6 |
| Darboğaz: Artı | %26.3 | %24.0 | %26.8 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %37.5 | %34.2 |
| Skorun elektrikten gelen payı | %0.7 | %17.7 | %15.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %13.3 | %13.5 |
| Erken çöküş | %0.0 | %0.3 | %0.5 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.01; şans r² = 0.01; beceri ×2.77.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %9.5, Uyumcu ↔ ana bot aynı tohum r² 0.17):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.8 | 71/83/65/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 6.3 | 67/82/65/97 |
| Orta 26–50 | %100.0 | 149.8 | 30.5 | %13.3 | 8.6 | 5.9 | 57/64/68/91 |
| Geç 51–80 | %98.7 | 195.4 | 40.2 | %14.3 | 9.2 | 5.7 | 50/39/64/89 |
| Uzun 81+ | %67.2 | 254.5 | 52.6 | %14.4 | 10.2 | 5.0 | 39/26/57/87 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.1 / Üçgen %24.6 / Kare %23.6 / Artı %26.8 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.77 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.01 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %56.9 (ham: tamam %49.6, düşen %24.9, sonda açık %25.6; 10512 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %60.1 (ham: tamam %49.4, düşen %10.5, sonda açık %40.0; 797 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %64.8 (ham: tamam %59.0, düşen %23.6, sonda açık %17.4; 1533 görev; ayrıca 410 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.4 (ham: tamam %88.9, düşen %0.0, sonda açık %11.1; 1414 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (36/6512) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.5 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×4.11 (185 karo) | ≤ ×3.00 | KALDI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.31 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.40 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.5 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %49.9 (2100), Hat %39.0 (146) | ikisi de ≥ %35.0 | GEÇTİ |

## hat-gorev-1

Değişiklik: hatGorevTaban=1. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.4 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.5 (4.6) | 53.8 (15.8) | 63.8 (19.4) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 51 / 74 | 42 / 61 / 89 |
| Skor en düşük–en yüksek | 14–49 | 20–142 | 20–175 |
| Uzunluk ort. (%99 / en çok) | 45.6 (53 / 55) | 63.8 (97 / 108) | 77.4 (124 / 142) |
| Kusursuz oranı | %0.0 | %11.0 | %10.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 7.0 / 11.8 | 8.3 / 24.1 |
| 10 karoda doğan görev | 1.30 | 1.39 | 1.54 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4655) · %0.8 · 13.3 | %45.3 · %36.4 / %27.0 / %36.6 (6737) · %0.4 · 11.6 | %59.3 · %49.9 / %23.7 / %26.5 (8739) · %0.7 · 10.8 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %6.5 · %4.3 / %0.6 / %95.1 (350) · %0.0 · 10.7 | %58.7 · %43.3 / %3.1 / %53.6 (485) · %0.0 · 15.8 | %80.7 · %65.4 / %6.4 / %28.3 (644) · %0.0 · 11.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.1 (902) · %0.0 · 11.3 | %24.8 · %20.2 / %27.7 / %52.1 (1008) · %0.0 · 16.6 | %62.4 · %55.4 / %22.8 / %21.8 (1294) · %0.0 · 13.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %13.0 · %9.1 / %0.0 / %90.9 (33) · %33.3 · 12.3 | %30.7 · %25.0 / %0.0 / %75.0 (645) · %16.8 · 19.1 | %90.3 · %86.4 / %0.0 / %13.6 (1219) · %11.5 · 6.6 |
| Darboğaz: Daire | %24.6 | %23.5 | %24.5 |
| Darboğaz: Üçgen | %24.1 | %24.6 | %24.2 |
| Darboğaz: Kare | %24.9 | %27.3 | %25.1 |
| Darboğaz: Artı | %26.4 | %24.5 | %26.2 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.8 | %36.6 |
| Skorun elektrikten gelen payı | %0.8 | %16.5 | %13.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %13.2 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.04; şans r² = 0.05; beceri ×2.09.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.4, Uyumcu ↔ ana bot aynı tohum r² 0.22):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.1 | 71/99/63/95 |
| Erken 11–25 | %100.0 | 105.6 | 20.9 | %11.0 | 8.1 | 4.7 | 67/92/64/94 |
| Orta 26–50 | %100.0 | 149.6 | 30.5 | %13.5 | 8.6 | 4.5 | 56/78/64/87 |
| Geç 51–80 | %98.5 | 193.0 | 39.8 | %14.3 | 9.2 | 4.4 | 47/57/57/90 |
| Uzun 81+ | %39.0 | 235.2 | 48.5 | %14.2 | 9.8 | 3.8 | 42/—/65/89 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.5 / Üçgen %24.2 / Kare %25.1 / Artı %26.2 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.09 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.3 (ham: tamam %49.9, düşen %23.7, sonda açık %26.5; 8739 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %80.7 (ham: tamam %65.4, düşen %6.4, sonda açık %28.3; 644 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %62.4 (ham: tamam %55.4, düşen %22.8, sonda açık %21.8; 1294 görev; ayrıca 313 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %90.3 (ham: tamam %86.4, düşen %0.0, sonda açık %13.6; 1219 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (31/5495) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.76 (124 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.2 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %46.9 (1418), Hat %57.0 (86) | ikisi de ≥ %35.0 | GEÇTİ |

## hat-gorev-3

Değişiklik: hatGorevTaban=3. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.0 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 52.7 (15.4) | 61.9 (18.4) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 50 / 72 | 41 / 59 / 87 |
| Skor en düşük–en yüksek | 14–49 | 20–142 | 20–156 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 55) | 62.7 (96 / 104) | 75.3 (119 / 142) |
| Kusursuz oranı | %0.0 | %10.9 | %10.6 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.8 / 10.9 | 8.0 / 22.3 |
| 10 karoda doğan görev | 1.30 | 1.38 | 1.52 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4644) · %0.8 · 13.3 | %45.5 · %36.5 / %26.9 / %36.6 (6606) · %0.4 · 11.4 | %59.3 · %49.9 / %23.7 / %26.4 (8443) · %0.7 · 10.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %0.6 / %99.4 (350) · %0.0 · 0.0 | %12.1 · %8.6 / %8.2 / %83.2 (477) · %0.0 · 26.8 | %40.7 · %31.9 / %10.8 / %57.3 (620) · %0.0 · 28.0 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (901) · %0.0 · 11.3 | %25.3 · %20.4 / %27.5 / %52.1 (995) · %0.0 · 16.6 | %62.2 · %54.7 / %21.9 / %23.5 (1253) · %0.0 · 13.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.0 · %25.0 / %0.0 / %75.0 (584) · %16.4 · 17.8 | %92.2 · %87.7 / %0.0 / %12.3 (1126) · %11.0 · 6.3 |
| Darboğaz: Daire | %24.5 | %23.2 | %23.7 |
| Darboğaz: Üçgen | %24.0 | %24.9 | %24.2 |
| Darboğaz: Kare | %24.8 | %27.7 | %25.7 |
| Darboğaz: Artı | %26.7 | %24.2 | %26.4 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.9 | %36.4 |
| Skorun elektrikten gelen payı | %0.8 | %16.4 | %13.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.8 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.04; şans r² = 0.05; beceri ×2.03.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.3, Uyumcu ↔ ana bot aynı tohum r² 0.21):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.0 | 71/68/64/100 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %11.0 | 8.1 | 4.5 | 66/56/63/97 |
| Orta 26–50 | %100.0 | 149.7 | 30.4 | %13.3 | 8.6 | 4.3 | 55/29/63/90 |
| Geç 51–80 | %98.1 | 193.0 | 39.6 | %13.9 | 9.2 | 4.3 | 47/9/57/88 |
| Uzun 81+ | %32.7 | 234.2 | 48.2 | %13.9 | 9.7 | 3.8 | 44/—/71/89 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.7 / Üçgen %24.2 / Kare %25.7 / Artı %26.4 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.03 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.3 (ham: tamam %49.9, düşen %23.7, sonda açık %26.4; 8443 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %40.7 (ham: tamam %31.9, düşen %10.8, sonda açık %57.3; 620 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %62.2 (ham: tamam %54.7, düşen %21.9, sonda açık %23.5; 1253 görev; ayrıca 305 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.2 (ham: tamam %87.7, düşen %0.0, sonda açık %12.3; 1126 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (28/5092) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.64 (119 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %46.7 (1269), Hat %9.0 (67) | ikisi de ≥ %35.0 | KALDI |

## hat-gorev-adim-25

Değişiklik: hatGorevAdim=25. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.9 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 53.0 (15.5) | 62.0 (18.4) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 50 / 72 | 41 / 59 / 87 |
| Skor en düşük–en yüksek | 14–49 | 20–142 | 20–156 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 55) | 63.0 (96 / 108) | 75.5 (120 / 142) |
| Kusursuz oranı | %0.0 | %10.9 | %10.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.9 / 11.1 | 8.0 / 22.6 |
| 10 karoda doğan görev | 1.30 | 1.38 | 1.52 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4645) · %0.8 · 13.3 | %45.3 · %36.4 / %26.9 / %36.6 (6640) · %0.4 · 11.4 | %59.0 · %49.6 / %23.7 / %26.8 (8467) · %0.6 · 10.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %25.3 · %18.2 / %7.1 / %74.7 (479) · %0.0 · 24.5 | %51.0 · %40.0 / %9.9 / %50.1 (627) · %0.0 · 21.5 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (901) · %0.0 · 11.3 | %25.1 · %20.3 / %27.7 / %52.0 (1001) · %0.0 · 16.6 | %62.8 · %55.2 / %22.1 / %22.7 (1262) · %0.0 · 13.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.1 · %25.1 / %0.0 / %74.9 (597) · %16.7 · 17.9 | %91.3 · %86.9 / %0.0 / %13.1 (1140) · %11.0 · 6.3 |
| Darboğaz: Daire | %24.5 | %23.3 | %23.5 |
| Darboğaz: Üçgen | %24.0 | %24.7 | %24.6 |
| Darboğaz: Kare | %24.8 | %27.7 | %25.2 |
| Darboğaz: Artı | %26.7 | %24.3 | %26.6 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.9 | %36.4 |
| Skorun elektrikten gelen payı | %0.8 | %16.4 | %13.2 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.04; şans r² = 0.04; beceri ×2.04.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.3, Uyumcu ↔ ana bot aynı tohum r² 0.22):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.0 | 71/82/64/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 4.6 | 66/77/64/96 |
| Orta 26–50 | %100.0 | 149.8 | 30.5 | %13.3 | 8.6 | 4.4 | 55/35/64/89 |
| Geç 51–80 | %98.2 | 193.3 | 39.6 | %14.0 | 9.1 | 4.3 | 46/10/57/87 |
| Uzun 81+ | %33.2 | 233.9 | 48.1 | %13.8 | 9.8 | 3.7 | 42/—/—/91 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.5 / Üçgen %24.6 / Kare %25.2 / Artı %26.6 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.04 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.0 (ham: tamam %49.6, düşen %23.7, sonda açık %26.8; 8467 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %51.0 (ham: tamam %40.0, düşen %9.9, sonda açık %50.1; 627 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %62.8 (ham: tamam %55.2, düşen %22.1, sonda açık %22.7; 1262 görev; ayrıca 305 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.3 (ham: tamam %86.9, düşen %0.0, sonda açık %13.1; 1140 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (27/5146) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.67 (120 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %46.2 (1274), Hat %10.0 (70) | ikisi de ≥ %35.0 | KALDI |

## enerji-gorev-0

Değişiklik: enerjiGorev=0. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.5 (4.6) | 53.8 (15.5) | 62.0 (17.5) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 51 / 73 | 42 / 60 / 86 |
| Skor en düşük–en yüksek | 14–49 | 20–132 | 20–156 |
| Uzunluk ort. (%99 / en çok) | 45.6 (53 / 55) | 64.0 (100 / 108) | 75.7 (114 / 142) |
| Kusursuz oranı | %0.0 | %11.1 | %10.4 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 7.1 / 11.9 | 7.9 / 22.9 |
| 10 karoda doğan görev | 1.30 | 1.40 | 1.55 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.7 · %2.7 / %31.3 / %66.1 (5554) · %2.0 · 12.9 | %44.5 · %36.1 / %27.3 / %36.6 (7752) · %0.4 · 11.7 | %58.6 · %49.6 / %24.1 / %26.3 (9778) · %0.8 · 10.7 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (351) · %0.0 · 33.0 | %27.0 · %19.4 / %7.2 / %73.4 (500) · %0.0 · 23.9 | %60.4 · %47.4 / %9.8 / %42.9 (644) · %0.0 · 19.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %10.7 · %7.9 / %0.0 / %92.1 (38) · %33.3 · 12.3 | %30.0 · %25.0 / %0.0 / %75.0 (700) · %17.1 · 18.8 | %91.7 · %86.3 / %0.0 / %13.7 (1310) · %10.7 · 6.3 |
| Darboğaz: Daire | %24.2 | %23.7 | %25.0 |
| Darboğaz: Üçgen | %23.9 | %25.3 | %25.1 |
| Darboğaz: Kare | %25.2 | %27.1 | %25.5 |
| Darboğaz: Artı | %26.7 | %23.8 | %24.4 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.9 | %36.2 |
| Skorun elektrikten gelen payı | %0.8 | %16.6 | %13.2 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %13.1 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.05; şans r² = 0.06; beceri ×2.04.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.2, Uyumcu ↔ ana bot aynı tohum r² 0.22):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.2 | 72/79/—/99 |
| Erken 11–25 | %100.0 | 105.8 | 21.0 | %11.0 | 8.1 | 4.7 | 66/76/—/96 |
| Orta 26–50 | %100.0 | 149.7 | 30.5 | %13.5 | 8.6 | 4.4 | 56/54/—/89 |
| Geç 51–80 | %98.6 | 194.0 | 39.9 | %14.1 | 9.0 | 4.1 | 44/30/—/89 |
| Uzun 81+ | %34.9 | 235.8 | 48.6 | %14.2 | 9.6 | 3.6 | 30/—/—/93 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.0 / Üçgen %25.1 / Kare %25.5 / Artı %24.4 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.04 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.06 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.6 (ham: tamam %49.6, düşen %24.1, sonda açık %26.3; 9778 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %60.4 (ham: tamam %47.4, düşen %9.8, sonda açık %42.9; 644 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.7 (ham: tamam %86.3, düşen %0.0, sonda açık %13.7; 1310 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.8 (41/5151) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.53 (114 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.28 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.1 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %43.7 (1505), Hat %30.5 (82) | ikisi de ≥ %35.0 | UYARI |

## enerji-gorev-40

Değişiklik: enerjiGorev=40. Bot başına 1000 oyun, tohum 1000–1999. Süre 9.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 52.2 (15.5) | 62.8 (19.2) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 36 / 49 / 71 | 42 / 60 / 88 |
| Skor en düşük–en yüksek | 14–49 | 20–147 | 20–145 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 53) | 62.1 (94 / 108) | 75.8 (122 / 143) |
| Kusursuz oranı | %0.0 | %10.8 | %10.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.7 / 10.4 | 8.2 / 22.6 |
| 10 karoda doğan görev | 1.30 | 1.37 | 1.50 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.6 · %2.6 / %31.9 / %65.5 (3783) · %0.0 · 14.3 | %46.0 · %36.7 / %27.1 / %36.3 (5585) · %0.3 · 11.3 | %59.5 · %49.6 / %23.8 / %26.6 (7288) · %0.4 · 10.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (351) · %0.0 · 33.0 | %26.7 · %19.6 / %7.6 / %72.8 (474) · %0.0 · 23.3 | %59.3 · %47.3 / %11.7 / %41.1 (626) · %0.0 · 20.1 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.2 · %0.9 / %30.0 / %69.1 (1750) · %0.0 · 13.1 | %24.4 · %19.9 / %27.2 / %52.9 (1906) · %0.0 · 16.2 | %60.8 · %52.2 / %22.7 / %25.1 (2502) · %0.0 · 13.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %23.1 · %15.0 / %0.0 / %85.0 (20) · %33.3 · 12.3 | %32.8 · %27.4 / %0.0 / %72.6 (519) · %17.6 · 17.6 | %89.9 · %85.7 / %0.0 / %14.3 (984) · %11.5 · 6.5 |
| Darboğaz: Daire | %24.5 | %23.7 | %25.3 |
| Darboğaz: Üçgen | %23.9 | %25.4 | %23.6 |
| Darboğaz: Kare | %25.0 | %26.3 | %25.3 |
| Darboğaz: Artı | %26.6 | %24.7 | %25.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %39.0 | %36.2 |
| Skorun elektrikten gelen payı | %0.8 | %16.4 | %13.9 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.3 | %12.8 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.03; şans r² = 0.03; beceri ×2.07.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.0, Uyumcu ↔ ana bot aynı tohum r² 0.22):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.1 | 11.8 | %6.3 | 4.9 | 1.9 | 70/84/64/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 4.4 | 66/77/61/96 |
| Orta 26–50 | %100.0 | 149.8 | 30.5 | %13.3 | 8.6 | 4.5 | 57/50/60/86 |
| Geç 51–80 | %98.3 | 193.1 | 39.6 | %14.0 | 9.2 | 4.3 | 48/23/59/87 |
| Uzun 81+ | %34.6 | 234.7 | 48.2 | %14.0 | 10.4 | 3.9 | 38/—/51/89 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.3 / Üçgen %23.6 / Kare %25.3 / Artı %25.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.07 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.5 (ham: tamam %49.6, düşen %23.8, sonda açık %26.6; 7288 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %59.3 (ham: tamam %47.3, düşen %11.7, sonda açık %41.1; 626 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %60.8 (ham: tamam %52.2, düşen %22.7, sonda açık %25.1; 2502 görev; ayrıca 623 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %89.9 (ham: tamam %85.7, düşen %0.0, sonda açık %14.3; 984 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.3 (14/5216) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.71 (122 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.31 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %47.6 (1127), Hat %23.4 (77) | ikisi de ≥ %35.0 | KALDI |

## bayrak-50

Değişiklik: bayrak=50. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.3 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 53.3 (15.7) | 63.0 (18.2) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 51 / 74 | 42 / 60 / 89 |
| Skor en düşük–en yüksek | 14–49 | 20–132 | 20–140 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 57) | 63.3 (96 / 111) | 76.7 (122 / 137) |
| Kusursuz oranı | %0.0 | %11.0 | %9.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.9 / 11.3 | 7.4 / 24.3 |
| 10 karoda doğan görev | 1.31 | 1.44 | 1.64 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4639) · %0.8 · 13.2 | %45.5 · %36.9 / %27.2 / %35.8 (6457) · %0.4 · 11.5 | %57.8 · %48.9 / %24.7 / %26.4 (8472) · %0.6 · 10.8 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (348) · %0.0 · 33.0 | %27.6 · %20.3 / %7.1 / %72.6 (464) · %0.0 · 23.7 | %60.5 · %49.3 / %10.6 / %40.1 (621) · %0.0 · 19.8 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (901) · %0.0 · 11.3 | %25.1 · %20.6 / %28.0 / %51.5 (973) · %0.0 · 16.7 | %60.8 · %53.2 / %24.2 / %22.6 (1294) · %0.0 · 13.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %15.4 · %10.5 / %0.0 / %89.5 (57) · %50.0 · 11.3 | %30.7 · %25.3 / %0.0 / %74.7 (1231) · %12.9 · 19.3 | %91.6 · %87.0 / %0.0 / %13.0 (2181) · %10.3 · 6.4 |
| Darboğaz: Daire | %24.5 | %23.7 | %24.7 |
| Darboğaz: Üçgen | %24.1 | %25.1 | %25.9 |
| Darboğaz: Kare | %24.8 | %27.3 | %25.5 |
| Darboğaz: Artı | %26.7 | %23.9 | %24.0 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.8 | %35.3 |
| Skorun elektrikten gelen payı | %0.8 | %16.6 | %13.0 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %12.9 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.04; şans r² = 0.04; beceri ×2.07.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.9, Uyumcu ↔ ana bot aynı tohum r² 0.22):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.1 | 11.8 | %6.3 | 4.9 | 2.1 | 70/83/65/98 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %11.0 | 8.0 | 4.8 | 66/77/62/96 |
| Orta 26–50 | %100.0 | 149.9 | 30.5 | %13.2 | 8.5 | 4.6 | 54/54/59/87 |
| Geç 51–80 | %98.2 | 194.0 | 39.8 | %14.0 | 9.1 | 4.2 | 44/28/59/91 |
| Uzun 81+ | %36.3 | 237.6 | 48.5 | %13.7 | 9.9 | 3.8 | 33/—/54/96 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.7 / Üçgen %25.9 / Kare %25.5 / Artı %24.0 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.07 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %57.8 (ham: tamam %48.9, düşen %24.7, sonda açık %26.4; 8472 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %60.5 (ham: tamam %49.3, düşen %10.6, sonda açık %40.1; 621 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %60.8 (ham: tamam %53.2, düşen %24.2, sonda açık %22.6; 1294 görev; ayrıca 294 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.6 (ham: tamam %87.0, düşen %0.0, sonda açık %13.0; 2181 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (24/5134) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.71 (122 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.35 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %44.1 (1320), Hat %28.0 (82) | ikisi de ≥ %35.0 | UYARI |

## bayrak-75

Değişiklik: bayrak=75. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.4 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 53.3 (15.6) | 64.8 (19.3) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 51 / 74 | 42 / 62 / 91 |
| Skor en düşük–en yüksek | 14–49 | 20–133 | 20–140 |
| Uzunluk ort. (%99 / en çok) | 45.6 (53 / 57) | 63.4 (96 / 115) | 78.8 (125 / 150) |
| Kusursuz oranı | %0.0 | %11.0 | %9.2 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 7.0 / 11.4 | 7.2 / 26.5 |
| 10 karoda doğan görev | 1.31 | 1.49 | 1.76 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.6 (4630) · %0.8 · 13.2 | %45.8 · %37.3 / %27.3 / %35.4 (6254) · %0.4 · 11.5 | %57.4 · %48.7 / %26.3 / %25.0 (8544) · %0.8 · 11.1 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (348) · %0.0 · 33.0 | %27.7 · %20.8 / %7.3 / %72.0 (453) · %0.0 · 23.7 | %60.4 · %48.3 / %11.2 / %40.5 (635) · %0.0 · 20.6 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.4 / %70.1 (900) · %0.0 · 11.3 | %25.3 · %20.8 / %28.9 / %50.3 (937) · %0.0 · 16.9 | %59.6 · %52.5 / %26.1 / %21.4 (1310) · %0.0 · 13.0 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %17.6 · %13.0 / %0.0 / %87.0 (92) · %25.0 · 15.0 | %30.9 · %25.3 / %0.0 / %74.7 (1823) · %13.0 · 19.6 | %92.5 · %88.0 / %0.0 / %12.0 (3357) · %11.6 · 6.8 |
| Darboğaz: Daire | %24.5 | %24.3 | %24.5 |
| Darboğaz: Üçgen | %24.0 | %24.4 | %25.1 |
| Darboğaz: Kare | %24.7 | %27.4 | %25.4 |
| Darboğaz: Artı | %26.8 | %23.9 | %25.0 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %39.0 | %34.6 |
| Skorun elektrikten gelen payı | %0.8 | %16.5 | %13.1 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %12.9 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.03; şans r² = 0.03; beceri ×2.13.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.9, Uyumcu ↔ ana bot aynı tohum r² 0.18):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.1 | 11.8 | %6.3 | 4.9 | 2.1 | 70/86/61/98 |
| Erken 11–25 | %100.0 | 105.5 | 20.9 | %11.0 | 8.0 | 4.9 | 65/75/61/95 |
| Orta 26–50 | %100.0 | 150.0 | 30.5 | %13.2 | 8.5 | 4.7 | 55/56/59/90 |
| Geç 51–80 | %98.3 | 194.0 | 39.7 | %13.9 | 9.0 | 4.4 | 44/25/57/92 |
| Uzun 81+ | %40.9 | 236.4 | 48.6 | %14.0 | 10.0 | 4.1 | 31/—/62/93 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.5 / Üçgen %25.1 / Kare %25.4 / Artı %25.0 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.13 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %57.4 (ham: tamam %48.7, düşen %26.3, sonda açık %25.0; 8544 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %60.4 (ham: tamam %48.3, düşen %11.2, sonda açık %40.5; 635 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %59.6 (ham: tamam %52.5, düşen %26.1, sonda açık %21.4; 1310 görev; ayrıca 277 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.5 (ham: tamam %88.0, düşen %0.0, sonda açık %12.0; 3357 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (32/5156) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.78 (125 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.33 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %44.4 (1429), Hat %24.7 (85) | ikisi de ≥ %35.0 | KALDI |

## enerji-150

Değişiklik: enerji=150. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.0 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.3 (4.5) | 49.1 (12.8) | 58.4 (15.5) |
| Skor %10 / ortanca / %90 | 24 / 30 / 36 | 35 / 47 / 66 | 40 / 56 / 79 |
| Skor en düşük–en yüksek | 13–46 | 20–107 | 24–139 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 55) | 63.0 (96 / 106) | 75.7 (119 / 161) |
| Kusursuz oranı | %0.0 | %10.9 | %10.6 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.9 / 11.1 | 8.0 / 22.7 |
| 10 karoda doğan görev | 1.30 | 1.38 | 1.53 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4645) · %0.8 · 13.3 | %45.3 · %36.5 / %27.1 / %36.4 (6621) · %0.7 · 11.5 | %58.9 · %49.4 / %23.7 / %26.9 (8512) · %0.7 · 10.7 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %27.7 · %20.0 / %8.5 / %71.5 (480) · %0.0 · 24.5 | %60.8 · %48.4 / %9.7 / %41.9 (630) · %0.0 · 20.5 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (901) · %0.0 · 11.3 | %24.1 · %19.7 / %29.3 / %51.0 (984) · %0.0 · 16.0 | %60.5 · %53.1 / %23.2 / %23.6 (1274) · %0.0 · 13.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %27.1 · %22.6 / %0.0 / %77.4 (615) · %15.1 · 19.3 | %90.9 · %86.2 / %0.0 / %13.8 (1141) · %12.6 · 6.3 |
| Darboğaz: Daire | %24.5 | %24.5 | %25.3 |
| Darboğaz: Üçgen | %23.9 | %25.0 | %24.1 |
| Darboğaz: Kare | %24.7 | %27.2 | %24.4 |
| Darboğaz: Artı | %26.9 | %23.3 | %26.2 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.1 | %30.3 | %28.2 |
| Skorun elektrikten gelen payı | %0.3 | %10.9 | %8.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.8 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.04; şans r² = 0.05; beceri ×1.93.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.4, Uyumcu ↔ ana bot aynı tohum r² 0.26):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.7 | 2.0 | 71/84/63/99 |
| Erken 11–25 | %100.0 | 105.9 | 21.0 | %11.0 | 7.7 | 4.6 | 67/79/63/96 |
| Orta 26–50 | %100.0 | 150.0 | 30.5 | %13.3 | 8.1 | 4.5 | 55/55/63/88 |
| Geç 51–80 | %98.7 | 193.5 | 39.7 | %13.9 | 8.5 | 4.3 | 44/20/51/86 |
| Uzun 81+ | %34.2 | 234.5 | 48.3 | %14.0 | 8.9 | 3.3 | 34/—/33/96 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.3 / Üçgen %24.1 / Kare %24.4 / Artı %26.2 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.93 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.9 (ham: tamam %49.4, düşen %23.7, sonda açık %26.9; 8512 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %60.8 (ham: tamam %48.4, düşen %9.7, sonda açık %41.9; 630 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %60.5 (ham: tamam %53.1, düşen %23.2, sonda açık %23.6; 1274 görev; ayrıca 309 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %90.9 (ham: tamam %86.2, düşen %0.0, sonda açık %13.8; 1141 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (30/5189) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.64 (119 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.27 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %44.4 (1305), Hat %20.3 (74) | ikisi de ≥ %35.0 | KALDI |

## enerji-300

Değişiklik: enerji=300. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.6 (4.6) | 60.0 (22.7) | 68.4 (24.4) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 38 / 54 / 89 | 43 / 64 / 101 |
| Skor en düşük–en yüksek | 15–50 | 20–200 | 20–194 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 55) | 63.1 (96 / 108) | 75.8 (121 / 142) |
| Kusursuz oranı | %0.0 | %11.0 | %10.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.9 / 11.2 | 8.0 / 22.8 |
| 10 karoda doğan görev | 1.30 | 1.38 | 1.52 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4645) · %0.8 · 13.3 | %45.4 · %36.5 / %27.0 / %36.5 (6641) · %0.4 · 11.4 | %59.0 · %49.6 / %23.6 / %26.8 (8496) · %0.6 · 10.7 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %27.7 · %20.1 / %6.9 / %73.0 (478) · %0.0 · 23.9 | %59.6 · %46.8 / %9.6 / %43.6 (626) · %0.0 · 19.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (901) · %0.0 · 11.3 | %25.3 · %20.4 / %27.5 / %52.1 (1000) · %0.0 · 16.6 | %62.4 · %55.0 / %22.4 / %22.6 (1266) · %0.0 · 13.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.6 · %25.5 / %0.0 / %74.5 (607) · %16.1 · 18.4 | %90.8 · %85.9 / %0.0 / %14.1 (1153) · %11.0 · 6.3 |
| Darboğaz: Daire | %24.5 | %23.2 | %23.9 |
| Darboğaz: Üçgen | %24.1 | %24.5 | %24.8 |
| Darboğaz: Kare | %24.4 | %27.5 | %24.0 |
| Darboğaz: Artı | %27.0 | %24.9 | %27.4 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.8 | %49.9 | %47.9 |
| Skorun elektrikten gelen payı | %1.2 | %23.4 | %19.1 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %12.9 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.02; şans r² = 0.03; beceri ×2.24.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %4.7, Uyumcu ↔ ana bot aynı tohum r² 0.19):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 5.1 | 2.0 | 71/82/64/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.5 | 4.6 | 67/76/64/96 |
| Orta 26–50 | %100.0 | 149.8 | 30.5 | %13.3 | 9.3 | 4.4 | 55/53/63/88 |
| Geç 51–80 | %98.2 | 193.4 | 39.7 | %14.0 | 10.4 | 4.3 | 46/21/56/87 |
| Uzun 81+ | %33.8 | 235.1 | 48.4 | %14.0 | 11.7 | 3.6 | 43/—/60/94 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.9 / Üçgen %24.8 / Kare %24.0 / Artı %27.4 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.24 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.0 (ham: tamam %49.6, düşen %23.6, sonda açık %26.8; 8496 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %59.6 (ham: tamam %46.8, düşen %9.6, sonda açık %43.6; 626 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %62.4 (ham: tamam %55.0, düşen %22.4, sonda açık %22.6; 1266 görev; ayrıca 309 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %90.8 (ham: tamam %85.9, düşen %0.0, sonda açık %14.1; 1153 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (26/5204) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.69 (121 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.36 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %45.9 (1296), Hat %20.8 (72) | ikisi de ≥ %35.0 | KALDI |

## enerji-aktif

Enerji görevi için yeniden aktif Şimşek gerekir (kural sürümü 4).

Değişiklik: enerjiKosul=0. Bot başına 1000 oyun, tohum 1000–1999. Süre 6.1 sn.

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

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.2, Uyumcu ↔ ana bot aynı tohum r² 0.24):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 1.9 | 71/83/22/99 |
| Erken 11–25 | %100.0 | 105.8 | 20.9 | %10.9 | 8.1 | 4.3 | 66/77/21/95 |
| Orta 26–50 | %100.0 | 149.7 | 30.4 | %13.3 | 8.6 | 4.1 | 54/53/16/89 |
| Geç 51–80 | %97.6 | 191.5 | 39.3 | %14.0 | 9.1 | 3.9 | 44/25/15/90 |
| Uzun 81+ | %24.0 | 232.4 | 47.7 | %13.6 | 9.7 | 3.3 | 38/—/—/— |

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
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %44.1 (1019), Hat %25.0 (56) | ikisi de ≥ %35.0 | UYARI |

## enerji-odul-3

Yumuşak Enerji kolaylaştığı için ödülü 3.

Değişiklik: enerjiOdul=3. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.9 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 52.8 (15.3) | 61.1 (17.7) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 50 / 72 | 41 / 58 / 86 |
| Skor en düşük–en yüksek | 14–49 | 20–132 | 20–156 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 55) | 62.8 (94 / 108) | 74.6 (117 / 142) |
| Kusursuz oranı | %0.0 | %10.9 | %10.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.9 / 11.0 | 7.8 / 21.8 |
| 10 karoda doğan görev | 1.30 | 1.38 | 1.53 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4645) · %0.8 · 13.3 | %45.5 · %36.6 / %26.9 / %36.5 (6616) · %0.4 · 11.4 | %59.1 · %49.7 / %23.5 / %26.8 (8359) · %0.6 · 10.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %27.7 · %20.0 / %7.1 / %72.9 (479) · %0.0 · 23.8 | %60.0 · %46.9 / %9.3 / %43.8 (621) · %0.0 · 19.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (901) · %0.0 · 11.3 | %25.1 · %20.3 / %27.7 / %52.0 (1001) · %0.0 · 16.6 | %61.8 · %54.0 / %22.3 / %23.7 (1262) · %0.0 · 13.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.1 · %25.1 / %0.0 / %74.9 (601) · %15.9 · 18.6 | %90.9 · %86.0 / %0.0 / %14.0 (1135) · %11.0 · 6.3 |
| Darboğaz: Daire | %24.5 | %23.5 | %24.5 |
| Darboğaz: Üçgen | %24.0 | %24.5 | %25.4 |
| Darboğaz: Kare | %24.8 | %27.9 | %23.8 |
| Darboğaz: Artı | %26.7 | %24.1 | %26.4 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.9 | %36.5 |
| Skorun elektrikten gelen payı | %0.8 | %16.5 | %13.2 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.8 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.04; şans r² = 0.04; beceri ×2.01.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.3, Uyumcu ↔ ana bot aynı tohum r² 0.23):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.0 | 71/82/63/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 4.5 | 66/77/64/96 |
| Orta 26–50 | %100.0 | 149.8 | 30.5 | %13.3 | 8.5 | 4.3 | 55/52/63/88 |
| Geç 51–80 | %98.1 | 193.1 | 39.6 | %14.0 | 9.1 | 4.2 | 46/21/55/87 |
| Uzun 81+ | %30.3 | 234.8 | 48.1 | %13.8 | 10.0 | 3.5 | 39/—/—/96 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.5 / Üçgen %25.4 / Kare %23.8 / Artı %26.4 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.01 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.1 (ham: tamam %49.7, düşen %23.5, sonda açık %26.8; 8359 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %60.0 (ham: tamam %46.9, düşen %9.3, sonda açık %43.8; 621 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %61.8 (ham: tamam %54.0, düşen %22.3, sonda açık %23.7; 1262 görev; ayrıca 305 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %90.9 (ham: tamam %86.0, düşen %0.0, sonda açık %14.0; 1135 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (27/5127) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.60 (117 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %45.7 (1219), Hat %21.2 (66) | ikisi de ≥ %35.0 | KALDI |

## bayrak-odul-4

Bayrak ödülü yeniden genel ödül (4).

Değişiklik: bayrakOdul=4. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.8 sn.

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

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %4.3, Uyumcu ↔ ana bot aynı tohum r² 0.20):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.1 | 71/82/64/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 4.9 | 66/79/64/96 |
| Orta 26–50 | %100.0 | 149.8 | 30.5 | %13.3 | 8.6 | 4.7 | 56/54/64/88 |
| Geç 51–80 | %98.2 | 193.9 | 39.8 | %14.1 | 9.1 | 4.6 | 46/27/57/88 |
| Uzun 81+ | %42.0 | 238.3 | 49.0 | %14.0 | 9.8 | 4.0 | 38/—/55/93 |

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
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %46.2 (1456), Hat %27.3 (88) | ikisi de ≥ %35.0 | UYARI |

## bayrak-odul-1

Değişiklik: bayrakOdul=1. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 52.8 (15.3) | 60.7 (17.5) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 50 / 72 | 41 / 58 / 84 |
| Skor en düşük–en yüksek | 14–49 | 20–142 | 20–149 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 54) | 62.9 (96 / 105) | 74.2 (118 / 148) |
| Kusursuz oranı | %0.0 | %10.9 | %10.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.9 / 11.0 | 7.8 / 21.4 |
| 10 karoda doğan görev | 1.30 | 1.38 | 1.53 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4645) · %0.8 · 13.3 | %45.4 · %36.4 / %26.9 / %36.7 (6624) · %0.4 · 11.4 | %59.0 · %49.6 / %23.5 / %26.8 (8335) · %0.7 · 10.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %27.7 · %20.0 / %7.1 / %72.9 (479) · %0.0 · 23.8 | %60.2 · %46.8 / %9.5 / %43.7 (620) · %0.0 · 19.6 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (901) · %0.0 · 11.3 | %25.2 · %20.3 / %27.5 / %52.2 (1001) · %0.0 · 16.6 | %62.0 · %54.3 / %22.6 / %23.1 (1255) · %0.0 · 13.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %29.9 · %25.1 / %0.0 / %74.9 (598) · %16.7 · 18.0 | %89.8 · %84.5 / %0.0 / %15.5 (1130) · %11.2 · 6.3 |
| Darboğaz: Daire | %24.5 | %23.5 | %23.8 |
| Darboğaz: Üçgen | %24.0 | %24.8 | %25.3 |
| Darboğaz: Kare | %24.8 | %27.7 | %23.8 |
| Darboğaz: Artı | %26.7 | %24.0 | %27.1 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.9 | %36.7 |
| Skorun elektrikten gelen payı | %0.8 | %16.4 | %13.0 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.8 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.04; şans r² = 0.04; beceri ×1.99.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.5, Uyumcu ↔ ana bot aynı tohum r² 0.21):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.0 | 71/82/63/98 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 4.5 | 66/76/64/95 |
| Orta 26–50 | %100.0 | 149.7 | 30.5 | %13.3 | 8.6 | 4.3 | 55/52/63/87 |
| Geç 51–80 | %98.2 | 193.0 | 39.6 | %14.0 | 9.1 | 4.1 | 46/22/54/85 |
| Uzun 81+ | %29.3 | 234.4 | 48.0 | %13.8 | 9.9 | 3.6 | 39/—/65/100 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.8 / Üçgen %25.3 / Kare %23.8 / Artı %27.1 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.99 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.0 (ham: tamam %49.6, düşen %23.5, sonda açık %26.8; 8335 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %60.2 (ham: tamam %46.8, düşen %9.5, sonda açık %43.7; 620 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %62.0 (ham: tamam %54.3, düşen %22.6, sonda açık %23.1; 1255 görev; ayrıca 304 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %89.8 (ham: tamam %84.5, düşen %0.0, sonda açık %15.5; 1130 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (29/5107) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.62 (118 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %46.1 (1205), Hat %21.9 (64) | ikisi de ≥ %35.0 | KALDI |

## bayrak-odul-2-olasilik-50

Bayrak daha sık ama ucuz.

Değişiklik: bayrak=50. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 53.3 (15.7) | 63.0 (18.2) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 51 / 74 | 42 / 60 / 89 |
| Skor en düşük–en yüksek | 14–49 | 20–132 | 20–140 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 57) | 63.3 (96 / 111) | 76.7 (122 / 137) |
| Kusursuz oranı | %0.0 | %11.0 | %9.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.9 / 11.3 | 7.4 / 24.3 |
| 10 karoda doğan görev | 1.31 | 1.44 | 1.64 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4639) · %0.8 · 13.2 | %45.5 · %36.9 / %27.2 / %35.8 (6457) · %0.4 · 11.5 | %57.8 · %48.9 / %24.7 / %26.4 (8472) · %0.6 · 10.8 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (348) · %0.0 · 33.0 | %27.6 · %20.3 / %7.1 / %72.6 (464) · %0.0 · 23.7 | %60.5 · %49.3 / %10.6 / %40.1 (621) · %0.0 · 19.8 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (901) · %0.0 · 11.3 | %25.1 · %20.6 / %28.0 / %51.5 (973) · %0.0 · 16.7 | %60.8 · %53.2 / %24.2 / %22.6 (1294) · %0.0 · 13.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %15.4 · %10.5 / %0.0 / %89.5 (57) · %50.0 · 11.3 | %30.7 · %25.3 / %0.0 / %74.7 (1231) · %12.9 · 19.3 | %91.6 · %87.0 / %0.0 / %13.0 (2181) · %10.3 · 6.4 |
| Darboğaz: Daire | %24.5 | %23.7 | %24.7 |
| Darboğaz: Üçgen | %24.1 | %25.1 | %25.9 |
| Darboğaz: Kare | %24.8 | %27.3 | %25.5 |
| Darboğaz: Artı | %26.7 | %23.9 | %24.0 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.8 | %35.3 |
| Skorun elektrikten gelen payı | %0.8 | %16.6 | %13.0 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %12.9 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.04; şans r² = 0.04; beceri ×2.07.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.9, Uyumcu ↔ ana bot aynı tohum r² 0.22):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.1 | 11.8 | %6.3 | 4.9 | 2.1 | 70/83/65/98 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %11.0 | 8.0 | 4.8 | 66/77/62/96 |
| Orta 26–50 | %100.0 | 149.9 | 30.5 | %13.2 | 8.5 | 4.6 | 54/54/59/87 |
| Geç 51–80 | %98.2 | 194.0 | 39.8 | %14.0 | 9.1 | 4.2 | 44/28/59/91 |
| Uzun 81+ | %36.3 | 237.6 | 48.5 | %13.7 | 9.9 | 3.8 | 33/—/54/96 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.7 / Üçgen %25.9 / Kare %25.5 / Artı %24.0 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.07 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %57.8 (ham: tamam %48.9, düşen %24.7, sonda açık %26.4; 8472 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %60.5 (ham: tamam %49.3, düşen %10.6, sonda açık %40.1; 621 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %60.8 (ham: tamam %53.2, düşen %24.2, sonda açık %22.6; 1294 görev; ayrıca 294 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.6 (ham: tamam %87.0, düşen %0.0, sonda açık %13.0; 2181 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (24/5134) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.71 (122 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.35 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %44.1 (1320), Hat %28.0 (82) | ikisi de ≥ %35.0 | UYARI |

## odul-azalma-30

Görev ödülü her 30 konan karoda 1 azalır (en az 2).

Değişiklik: odulAzalmaAdim=30. Bot başına 1000 oyun, tohum 1000–1999. Süre 6.9 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.5) | 50.9 (13.5) | 56.3 (13.9) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 36 / 49 / 69 | 40 / 55 / 75 |
| Skor en düşük–en yüksek | 14–49 | 20–122 | 20–123 |
| Uzunluk ort. (%99 / en çok) | 45.5 (52 / 53) | 60.8 (86 / 93) | 69.7 (98 / 107) |
| Kusursuz oranı | %0.0 | %10.6 | %10.2 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.5 / 9.3 | 7.1 / 17.6 |
| 10 karoda doğan görev | 1.30 | 1.39 | 1.54 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4642) · %0.8 · 13.3 | %45.7 · %36.6 / %26.8 / %36.5 (6422) · %0.4 · 11.2 | %59.7 · %49.6 / %23.1 / %27.2 (7902) · %0.7 · 10.1 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %27.2 · %19.7 / %7.1 / %73.3 (468) · %0.0 · 22.7 | %60.3 · %47.5 / %9.1 / %43.4 (581) · %0.0 · 18.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.6 / %70.0 (900) · %0.0 · 11.3 | %25.3 · %20.0 / %27.3 / %52.7 (983) · %0.0 · 16.4 | %61.8 · %53.2 / %22.0 / %24.8 (1203) · %0.0 · 12.9 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %29.6 · %23.4 / %0.0 / %76.6 (589) · %18.1 · 15.8 | %91.4 · %83.1 / %0.0 / %16.9 (1072) · %11.7 · 6.0 |
| Darboğaz: Daire | %24.5 | %23.9 | %24.0 |
| Darboğaz: Üçgen | %23.9 | %23.9 | %25.8 |
| Darboğaz: Kare | %24.9 | %27.0 | %24.5 |
| Darboğaz: Artı | %26.7 | %25.2 | %25.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %39.2 | %37.1 |
| Skorun elektrikten gelen payı | %0.8 | %16.4 | %12.7 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.8 | %12.7 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.07; şans r² = 0.08; beceri ×1.85.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %1.7, Uyumcu ↔ ana bot aynı tohum r² 0.26):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.0 | 71/82/63/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 4.6 | 66/74/64/96 |
| Orta 26–50 | %100.0 | 149.7 | 30.5 | %13.3 | 8.6 | 3.8 | 54/49/61/88 |
| Geç 51–80 | %98.0 | 191.5 | 39.3 | %13.9 | 9.1 | 3.2 | 46/20/57/88 |
| Uzun 81+ | %16.1 | 228.4 | 46.4 | %13.5 | 9.2 | 2.4 | —/—/—/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.0 / Üçgen %25.8 / Kare %24.5 / Artı %25.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.85 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.08 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.7 (ham: tamam %49.6, düşen %23.1, sonda açık %27.2; 7902 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %60.3 (ham: tamam %47.5, düşen %9.1, sonda açık %43.4; 581 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %61.8 (ham: tamam %53.2, düşen %22.0, sonda açık %24.8; 1203 görev; ayrıca 285 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.4 (ham: tamam %83.1, düşen %0.0, sonda açık %16.9; 1072 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (27/4838) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.18 (98 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.39 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.25 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.7 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %46.1 (906), Hat %20.4 (49) | ikisi de ≥ %35.0 | KALDI |

## egri-hat-sabit

Hat görevi tabanı oyun boyunca 2 kalır (artmaz).

Değişiklik: hatGorevAdim=100000. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.1 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 53.2 (15.6) | 62.7 (18.8) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 50 / 73 | 41 / 60 / 88 |
| Skor en düşük–en yüksek | 14–49 | 20–142 | 20–156 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 55) | 63.1 (96 / 108) | 76.2 (122 / 142) |
| Kusursuz oranı | %0.0 | %10.9 | %10.6 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 6.9 / 11.2 | 8.0 / 23.2 |
| 10 karoda doğan görev | 1.30 | 1.38 | 1.52 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4645) · %0.8 · 13.3 | %45.4 · %36.5 / %26.9 / %36.6 (6649) · %0.4 · 11.5 | %59.1 · %49.7 / %23.6 / %26.6 (8546) · %0.6 · 10.8 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %28.6 · %20.8 / %7.1 / %72.1 (480) · %0.0 · 23.4 | %67.1 · %54.7 / %9.6 / %35.7 (633) · %0.0 · 18.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (901) · %0.0 · 11.3 | %25.1 · %20.3 / %27.6 / %52.1 (1002) · %0.0 · 16.6 | %62.6 · %55.1 / %22.4 / %22.5 (1271) · %0.0 · 13.5 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.4 · %25.3 / %0.0 / %74.7 (604) · %16.3 · 18.5 | %90.4 · %85.9 / %0.0 / %14.1 (1174) · %11.2 · 6.4 |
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
| Uzun 81+ | %35.5 | 235.4 | 48.4 | %13.9 | 9.8 | 3.8 | 39/—/62/90 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.6 / Üçgen %25.2 / Kare %24.8 / Artı %26.4 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.06 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.1 (ham: tamam %49.7, düşen %23.6, sonda açık %26.6; 8546 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %67.1 (ham: tamam %54.7, düşen %9.6, sonda açık %35.7; 633 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %62.6 (ham: tamam %55.1, düşen %22.4, sonda açık %22.5; 1271 görev; ayrıca 311 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %90.4 (ham: tamam %85.9, düşen %0.0, sonda açık %14.1; 1174 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (27/5296) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.71 (122 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %46.4 (1330), Hat %51.8 (83) | ikisi de ≥ %35.0 | GEÇTİ |

## egri-hat-adim-80

Hat görevi tabanı her 80 karoda +1.

Değişiklik: hatGorevAdim=80. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.1 sn.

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

## egri-hat-taban-1-adim-40

Hat görevi tabanı 1'den başlar, her 40 karoda +1.

Değişiklik: hatGorevTaban=1. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.1 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.5 (4.6) | 53.8 (15.8) | 63.8 (19.4) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 51 / 74 | 42 / 61 / 89 |
| Skor en düşük–en yüksek | 14–49 | 20–142 | 20–175 |
| Uzunluk ort. (%99 / en çok) | 45.6 (53 / 55) | 63.8 (97 / 108) | 77.4 (124 / 142) |
| Kusursuz oranı | %0.0 | %11.0 | %10.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 7.0 / 11.8 | 8.3 / 24.1 |
| 10 karoda doğan görev | 1.30 | 1.39 | 1.54 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4655) · %0.8 · 13.3 | %45.3 · %36.4 / %27.0 / %36.6 (6737) · %0.4 · 11.6 | %59.3 · %49.9 / %23.7 / %26.5 (8739) · %0.7 · 10.8 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %6.5 · %4.3 / %0.6 / %95.1 (350) · %0.0 · 10.7 | %58.7 · %43.3 / %3.1 / %53.6 (485) · %0.0 · 15.8 | %80.7 · %65.4 / %6.4 / %28.3 (644) · %0.0 · 11.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.1 (902) · %0.0 · 11.3 | %24.8 · %20.2 / %27.7 / %52.1 (1008) · %0.0 · 16.6 | %62.4 · %55.4 / %22.8 / %21.8 (1294) · %0.0 · 13.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %13.0 · %9.1 / %0.0 / %90.9 (33) · %33.3 · 12.3 | %30.7 · %25.0 / %0.0 / %75.0 (645) · %16.8 · 19.1 | %90.3 · %86.4 / %0.0 / %13.6 (1219) · %11.5 · 6.6 |
| Darboğaz: Daire | %24.6 | %23.5 | %24.5 |
| Darboğaz: Üçgen | %24.1 | %24.6 | %24.2 |
| Darboğaz: Kare | %24.9 | %27.3 | %25.1 |
| Darboğaz: Artı | %26.4 | %24.5 | %26.2 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.8 | %36.6 |
| Skorun elektrikten gelen payı | %0.8 | %16.5 | %13.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %13.2 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.04; şans r² = 0.05; beceri ×2.09.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.4, Uyumcu ↔ ana bot aynı tohum r² 0.22):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.1 | 71/99/63/95 |
| Erken 11–25 | %100.0 | 105.6 | 20.9 | %11.0 | 8.1 | 4.7 | 67/92/64/94 |
| Orta 26–50 | %100.0 | 149.6 | 30.5 | %13.5 | 8.6 | 4.5 | 56/78/64/87 |
| Geç 51–80 | %98.5 | 193.0 | 39.8 | %14.3 | 9.2 | 4.4 | 47/57/57/90 |
| Uzun 81+ | %39.0 | 235.2 | 48.5 | %14.2 | 9.8 | 3.8 | 42/—/65/89 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.5 / Üçgen %24.2 / Kare %25.1 / Artı %26.2 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.09 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.3 (ham: tamam %49.9, düşen %23.7, sonda açık %26.5; 8739 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %80.7 (ham: tamam %65.4, düşen %6.4, sonda açık %28.3; 644 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %62.4 (ham: tamam %55.4, düşen %22.8, sonda açık %21.8; 1294 görev; ayrıca 313 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %90.3 (ham: tamam %86.4, düşen %0.0, sonda açık %13.6; 1219 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (31/5495) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.76 (124 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.2 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %46.9 (1418), Hat %57.0 (86) | ikisi de ≥ %35.0 | GEÇTİ |

## egri-buyutme-adim-40

Değişiklik: buyutmeAdim=40. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.1 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 53.6 (15.8) | 63.1 (18.8) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 51 / 73 | 42 / 60 / 89 |
| Skor en düşük–en yüksek | 14–49 | 20–142 | 20–138 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 55) | 63.6 (97 / 108) | 76.5 (118 / 134) |
| Kusursuz oranı | %0.0 | %11.0 | %10.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 7.0 / 11.7 | 8.0 / 23.5 |
| 10 karoda doğan görev | 1.30 | 1.39 | 1.53 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4645) · %0.8 · 13.3 | %46.8 · %37.8 / %26.7 / %35.5 (6705) · %0.5 · 11.1 | %59.8 · %50.6 / %23.6 / %25.8 (8589) · %0.9 · 10.2 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %27.1 · %19.8 / %7.0 / %73.3 (486) · %0.0 · 23.8 | %60.6 · %47.4 / %9.8 / %42.8 (635) · %0.0 · 19.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (901) · %0.0 · 11.3 | %24.9 · %20.2 / %27.7 / %52.1 (1009) · %0.0 · 16.9 | %62.5 · %55.0 / %22.4 / %22.7 (1297) · %0.0 · 13.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.5 · %25.4 / %0.0 / %74.6 (629) · %16.9 · 18.3 | %91.9 · %86.3 / %0.0 / %13.7 (1199) · %10.5 · 6.5 |
| Darboğaz: Daire | %24.5 | %23.2 | %25.0 |
| Darboğaz: Üçgen | %24.0 | %24.7 | %24.3 |
| Darboğaz: Kare | %24.8 | %28.0 | %24.4 |
| Darboğaz: Artı | %26.7 | %24.2 | %26.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.8 | %36.3 |
| Skorun elektrikten gelen payı | %0.8 | %16.5 | %13.5 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %13.0 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.04; şans r² = 0.04; beceri ×2.08.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.0, Uyumcu ↔ ana bot aynı tohum r² 0.22):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.0 | 71/82/63/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 4.6 | 66/78/64/96 |
| Orta 26–50 | %100.0 | 149.8 | 30.5 | %13.3 | 8.5 | 4.6 | 57/53/63/89 |
| Geç 51–80 | %98.2 | 193.7 | 39.7 | %14.0 | 9.2 | 4.4 | 48/27/59/89 |
| Uzun 81+ | %36.4 | 234.6 | 48.3 | %14.0 | 10.0 | 3.6 | 40/—/67/100 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.0 / Üçgen %24.3 / Kare %24.4 / Artı %26.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.08 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %59.8 (ham: tamam %50.6, düşen %23.6, sonda açık %25.8; 8589 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %60.6 (ham: tamam %47.4, düşen %9.8, sonda açık %42.8; 635 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %62.5 (ham: tamam %55.0, düşen %22.4, sonda açık %22.7; 1297 görev; ayrıca 304 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.9 (ham: tamam %86.3, düşen %0.0, sonda açık %13.7; 1199 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (37/5360) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.62 (118 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %48.2 (1394), Hat %26.7 (75) | ikisi de ≥ %35.0 | UYARI |

## egri-buyutme-adim-60

Değişiklik: buyutmeAdim=60. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.9 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 53.9 (16.0) | 64.1 (19.7) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 51 / 74 | 42 / 61 / 91 |
| Skor en düşük–en yüksek | 14–49 | 20–148 | 20–139 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 55) | 63.9 (98 / 108) | 77.4 (124 / 143) |
| Kusursuz oranı | %0.0 | %11.0 | %10.6 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 7.0 / 11.9 | 8.2 / 24.2 |
| 10 karoda doğan görev | 1.30 | 1.39 | 1.53 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4645) · %0.8 · 13.3 | %47.4 · %38.4 / %26.6 / %35.0 (6735) · %0.7 · 11.0 | %60.7 · %51.6 / %23.5 / %24.9 (8682) · %1.0 · 10.1 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %27.2 · %19.9 / %7.0 / %73.2 (488) · %0.0 · 24.1 | %60.6 · %48.0 / %9.9 / %42.1 (636) · %0.0 · 20.1 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (901) · %0.0 · 11.3 | %24.9 · %20.3 / %27.6 / %52.1 (1010) · %0.0 · 17.1 | %63.4 · %55.4 / %21.8 / %22.8 (1314) · %0.0 · 13.5 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %30.0 · %25.0 / %0.0 / %75.0 (644) · %16.8 · 18.4 | %91.8 · %86.6 / %0.0 / %13.4 (1234) · %10.8 · 6.5 |
| Darboğaz: Daire | %24.5 | %23.4 | %25.1 |
| Darboğaz: Üçgen | %24.0 | %25.0 | %24.2 |
| Darboğaz: Kare | %24.8 | %27.7 | %24.4 |
| Darboğaz: Artı | %26.7 | %24.0 | %26.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.8 | %36.1 |
| Skorun elektrikten gelen payı | %0.8 | %16.5 | %13.7 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %13.0 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.03; şans r² = 0.03; beceri ×2.11.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.6, Uyumcu ↔ ana bot aynı tohum r² 0.22):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.0 | 71/82/63/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 4.6 | 66/78/64/97 |
| Orta 26–50 | %100.0 | 149.8 | 30.5 | %13.3 | 8.5 | 4.6 | 58/52/64/89 |
| Geç 51–80 | %98.2 | 193.7 | 39.7 | %14.0 | 9.2 | 4.5 | 52/31/60/88 |
| Uzun 81+ | %38.7 | 234.5 | 48.3 | %14.0 | 10.3 | 3.8 | 42/—/75/95 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.1 / Üçgen %24.2 / Kare %24.4 / Artı %26.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.11 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %60.7 (ham: tamam %51.6, düşen %23.5, sonda açık %24.9; 8682 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %60.6 (ham: tamam %48.0, düşen %9.9, sonda açık %42.1; 636 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %63.4 (ham: tamam %55.4, düşen %21.8, sonda açık %22.8; 1314 görev; ayrıca 310 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.8 (ham: tamam %86.6, düşen %0.0, sonda açık %13.4; 1234 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.8 (44/5516) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.76 (124 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.31 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %51.6 (1459), Hat %31.3 (80) | ikisi de ≥ %35.0 | UYARI |

## egri-buyutme-sabit

Büyütme tabanı oyun boyunca 4 kalır.

Değişiklik: buyutmeAdim=100000. Bot başına 1000 oyun, tohum 1000–1999. Süre 9.0 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.6) | 54.0 (16.1) | 64.4 (20.0) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 37 / 51 / 74 | 42 / 61 / 92 |
| Skor en düşük–en yüksek | 14–49 | 20–148 | 20–172 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 55) | 64.0 (98 / 108) | 77.7 (124 / 142) |
| Kusursuz oranı | %0.0 | %11.0 | %10.6 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 7.1 / 12.0 | 8.2 / 24.5 |
| 10 karoda doğan görev | 1.30 | 1.39 | 1.53 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.7 / %31.6 / %65.7 (4645) · %0.8 · 13.3 | %47.5 · %38.6 / %26.6 / %34.8 (6744) · %0.7 · 10.9 | %61.1 · %52.3 / %23.5 / %24.3 (8718) · %1.2 · 9.9 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %0.6 / %99.1 (350) · %0.0 · 33.0 | %27.2 · %19.9 / %7.0 / %73.2 (488) · %0.0 · 24.1 | %61.1 · %48.3 / %9.6 / %42.1 (634) · %0.0 · 20.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.4 / %29.5 / %70.0 (901) · %0.0 · 11.3 | %24.9 · %20.3 / %27.6 / %52.1 (1010) · %0.0 · 17.1 | %62.8 · %54.7 / %22.1 / %23.1 (1323) · %0.0 · 13.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %14.3 · %10.0 / %0.0 / %90.0 (30) · %33.3 · 12.3 | %29.9 · %25.0 / %0.0 / %75.0 (645) · %16.8 · 18.4 | %92.0 · %86.7 / %0.0 / %13.3 (1245) · %10.7 · 6.5 |
| Darboğaz: Daire | %24.5 | %23.3 | %25.0 |
| Darboğaz: Üçgen | %24.0 | %24.9 | %24.6 |
| Darboğaz: Kare | %24.8 | %27.9 | %24.7 |
| Darboğaz: Artı | %26.7 | %24.0 | %25.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %38.7 | %36.1 |
| Skorun elektrikten gelen payı | %0.8 | %16.5 | %13.7 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.4 | %12.9 | %13.0 |
| Erken çöküş | %0.0 | %0.1 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.0; deste r² = 0.03; şans r² = 0.03; beceri ×2.12.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.6, Uyumcu ↔ ana bot aynı tohum r² 0.22):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 63.2 | 11.8 | %6.3 | 4.9 | 2.0 | 71/82/63/99 |
| Erken 11–25 | %100.0 | 105.7 | 20.9 | %10.9 | 8.1 | 4.6 | 66/78/64/97 |
| Orta 26–50 | %100.0 | 149.8 | 30.5 | %13.3 | 8.5 | 4.6 | 58/53/64/90 |
| Geç 51–80 | %98.2 | 193.7 | 39.8 | %14.0 | 9.2 | 4.6 | 53/30/59/89 |
| Uzun 81+ | %39.5 | 235.1 | 48.3 | %14.0 | 10.3 | 3.9 | 51/—/58/95 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.0 / Üçgen %24.6 / Kare %24.7 / Artı %25.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.12 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %61.1 (ham: tamam %52.3, düşen %23.5, sonda açık %24.3; 8718 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %61.1 (ham: tamam %48.3, düşen %9.6, sonda açık %42.1; 634 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %62.8 (ham: tamam %54.7, düşen %22.1, sonda açık %23.1; 1323 görev; ayrıca 309 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.0 (ham: tamam %86.7, düşen %0.0, sonda açık %13.3; 1245 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %1.0 (56/5588) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.76 (124 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.31 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %52.8 (1502), Hat %30.4 (79) | ikisi de ≥ %35.0 | UYARI |

## egri-paket-1

Hat tabanı sabit 2 + büyütme tabanı her 40 karoda +1.

Değişiklik: buyutmeAdim=40, hatGorevAdim=100000. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.1 sn.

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

## egri-paket-2

Hat tabanı her 80 karoda +1 + büyütme tabanı her 40 karoda +1.

Değişiklik: buyutmeAdim=40, hatGorevAdim=80. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.2 sn.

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
