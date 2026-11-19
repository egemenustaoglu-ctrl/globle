# Denge laboratuvarı raporu

Tarih: 2026-11-19. Senaryo dosyası: `claude/Denge/Senaryolar.ini`. 60 senaryo, 72000 bot oyunu, 5897 sn. Kural sürümü 9.

Ana bot: Planlayıcı (görev ve kusursuzu önceden gören iyi oyuncu); Rastgele alt sınır, Uyumcu orta. Bütün botlar ve senaryolar aynı tohumlarla oynar (eşli karşılaştırma). Denetimlerin eşikleri `BalanceTargets` içinde; tanımlar raporun sonunda.

## Özet

| Senaryo | Değişiklik | Skor (ana) | Δ taban | Rastgele | Beceri × | Şans r² | Uzunluk | Gezegen kaplandı | Görev başarısı B/H/E/Bay | Darboğaz en az–en çok | Geçti/Uyarı/Kaldı |
|---|---|---|---|---|---|---|---|---|---|---|---|
| taban | — | 72.9 | — | 30.7 | 2.38 | 0.02 | 85.6 | %32.3 | 45/51/49/— | %23.9–%26.1 | 13/1/0 |
| kural-5 | buyutmeAdim=25, hatGorevAdim=40 | 69.9 | -3.0 | 30.7 | 2.28 | 0.02 | 84.5 | %25.8 | 44/46/49/— | %24.5–%25.5 | 13/0/1 |
| kural-4 | bayrakOdul=-1, buyutmeAdim=25, enerjiKosul=0, hatGorevAdim=40 | 65.0 | -7.9 | 30.6 | 2.12 | 0.02 | 81.9 | %18.8 | 45/46/19/— | %24.5–%25.8 | 12/1/1 |
| eski-taban | bayrak=50, bayrakOdul=-1, buyutmeAdim=25, deste=40, desteDengesi=0, enerjiKosul=0, gorevOdul=5, hatGorevAdim=40 | 56.7 | -16.2 | 19.1 | 2.98 | 0.07 | 77.1 | %28.0 | 43/48/20/99 | %22.9–%27.8 | 11/2/2 |
| deste-45 | deste=45 | 58.9 | -14.0 | 26.0 | 2.26 | 0.02 | 76.2 | %12.8 | 48/54/51/— | %23.4–%26.3 | 12/2/0 |
| deste-60 | deste=60 | 88.2 | +15.4 | 35.9 | 2.46 | 0.05 | 91.9 | %62.5 | 43/47/49/— | %23.4–%26.3 | 13/1/0 |
| delik-5 | delikKomsu=5 | 65.3 | -7.6 | 30.7 | 2.13 | 0.03 | 84.1 | %14.8 | 45/61/50/— | %22.4–%27.8 | 11/3/0 |
| delik-3 | delikKomsu=3 | 74.6 | +1.7 | 30.7 | 2.43 | 0.03 | 86.0 | %35.0 | 47/43/55/— | %22.5–%28.4 | 13/1/0 |
| bayrak-25 | bayrak=25 | 74.5 | +1.7 | 30.7 | 2.43 | 0.02 | 85.8 | %37.5 | 43/53/50/100 | %23.3–%26.0 | 13/1/1 |
| gezegen-bonus-yok | gezegenBonus=100 | 61.7 | -11.2 | 30.7 | 2.01 | 0.05 | 85.6 | %32.3 | 45/51/49/— | %23.9–%26.1 | 13/1/0 |
| gezegen-bonus-200 | gezegenBonus=200 | 84.2 | +11.3 | 30.7 | 2.75 | 0.01 | 85.6 | %32.3 | 45/51/49/— | %23.9–%26.1 | 12/2/0 |
| gezegen-216 | deste=118, gezegen=3 | 192.2 | +119.3 | 73.6 | 2.61 | 0.03 | 202.7 | %35.5 | 44/54/57/— | %24.3–%25.5 | 14/0/0 |
| gezegen-384 | deste=215, gezegen=4 | 375.2 | +302.4 | 136.9 | 2.74 | 0.00 | 368.2 | %33.8 | 42/50/61/— | %24.1–%26.9 | 14/0/0 |
| deste-dengesi-0 | desteDengesi=0 | 64.0 | -8.9 | 26.0 | 2.46 | 0.10 | 85.5 | %29.0 | 45/54/46/— | %24.3–%26.0 | 12/2/0 |
| deste-dengesi-100 | desteDengesi=100 | 72.6 | -0.2 | 31.6 | 2.30 | 0.04 | 85.3 | %29.3 | 47/49/48/— | %23.0–%26.8 | 14/0/0 |
| tek-tip-agir | tipSayisiAgirlik=10,65,17,6,2 | 68.1 | -4.8 | 28.4 | 2.40 | 0.03 | 87.7 | %42.8 | 50/47/39/— | %21.6–%26.6 | 14/0/0 |
| cok-tip-agir | tipSayisiAgirlik=5,35,35,18,7 | 83.7 | +10.8 | 35.0 | 2.39 | 0.02 | 83.1 | %23.8 | 39/59/56/— | %21.5–%29.4 | 12/2/0 |
| notr-az | tipSayisiAgirlik=4,52,30,11,3 | 78.9 | +6.0 | 33.1 | 2.39 | 0.03 | 85.8 | %34.3 | 45/59/50/— | %17.0–%30.1 | 12/2/0 |
| simsek-az | tipAgirlik=0,22,22,22,22,6,6 | 69.0 | -3.9 | 32.1 | 2.15 | 0.02 | 84.9 | %30.8 | 45/53/37/— | %24.5–%25.5 | 13/1/0 |
| simsek-cok | tipAgirlik=0,19,19,19,19,18,6 | 72.9 | 0.0 | 28.2 | 2.58 | 0.03 | 85.1 | %28.5 | 45/54/57/— | %23.0–%27.0 | 12/2/0 |
| hat-yok | tipAgirlik=0,21,21,21,21,10,0 | 89.6 | +16.7 | 32.9 | 2.72 | 0.03 | 88.9 | %45.0 | 49/—/52/— | %24.0–%25.8 | 13/0/0 |
| hat-az | tipAgirlik=0,21,21,21,21,10,3 | 78.0 | +5.1 | 31.6 | 2.47 | 0.01 | 86.2 | %37.5 | 48/36/52/— | %22.3–%26.9 | 13/0/1 |
| hat-cok | tipAgirlik=0,20,20,20,20,10,12 | 65.0 | -7.9 | 28.2 | 2.30 | 0.02 | 84.8 | %32.5 | 42/69/46/— | %23.9–%26.5 | 12/2/0 |
| hat-kenar-1-2 | hatKenarEnCok=2 | 72.6 | -0.3 | 30.9 | 2.35 | 0.01 | 85.5 | %30.5 | 46/41/50/— | %22.9–%27.5 | 13/0/1 |
| hat-kenar-2-4 | hatKenarEnAz=2, hatKenarEnCok=4 | 69.0 | -3.9 | 30.4 | 2.27 | 0.05 | 84.2 | %27.5 | 44/74/47/— | %21.8–%27.8 | 12/2/0 |
| bolunme-0 | bolunme=0 | 72.5 | -0.4 | 30.5 | 2.38 | 0.06 | 85.2 | %32.3 | 45/51/47/— | %22.5–%29.1 | 12/2/0 |
| bolunme-30 | bolunme=30 | 67.3 | -5.5 | 30.1 | 2.24 | 0.10 | 83.5 | %25.0 | 43/52/45/— | %23.0–%27.3 | 12/2/0 |
| gorev-10 | gorevOlasilik=10 | 53.9 | -18.9 | 30.4 | 1.77 | 0.07 | 74.0 | %4.0 | 47/53/49/— | %24.8–%25.1 | 13/1/0 |
| gorev-15 | gorevOlasilik=15 | 62.7 | -10.2 | 30.5 | 2.05 | 0.06 | 80.3 | %13.5 | 46/56/52/— | %23.8–%25.6 | 14/0/0 |
| gorev-25 | gorevOlasilik=25 | 79.3 | +6.5 | 30.7 | 2.59 | 0.01 | 88.6 | %45.8 | 44/50/49/— | %21.8–%28.4 | 13/1/0 |
| gorev-30 | gorevOlasilik=30 | 85.9 | +13.1 | 30.7 | 2.80 | 0.04 | 90.7 | %60.8 | 43/52/46/— | %21.6–%28.8 | 12/2/0 |
| gorev-azalma-70 | gorevAzalma=70 | 66.7 | -6.2 | 30.6 | 2.18 | 0.03 | 82.6 | %21.0 | 46/57/51/— | %22.4–%27.9 | 14/0/0 |
| gorev-azalma-95 | gorevAzalma=95 | 78.0 | +5.1 | 30.7 | 2.54 | 0.05 | 88.0 | %43.0 | 45/53/48/— | %22.5–%26.1 | 14/0/0 |
| buyutme-taban-3 | buyutmeTaban=3 | 76.3 | +3.4 | 30.8 | 2.48 | 0.03 | 87.1 | %38.5 | 49/52/49/— | %21.4–%27.0 | 13/1/0 |
| buyutme-taban-5 | buyutmeTaban=5 | 70.0 | -2.9 | 30.6 | 2.29 | 0.03 | 84.3 | %26.3 | 43/55/50/— | %22.2–%26.5 | 12/2/0 |
| buyutme-adim-15 | buyutmeAdim=15 | 68.6 | -4.2 | 30.6 | 2.24 | 0.03 | 83.8 | %24.3 | 42/52/50/— | %23.0–%27.5 | 12/2/0 |
| buyutme-adim-30 | buyutmeAdim=30 | 71.5 | -1.4 | 30.7 | 2.33 | 0.03 | 85.1 | %29.8 | 44/52/49/— | %24.0–%25.9 | 13/1/0 |
| odul-3 | gorevOdul=3 | 61.2 | -11.7 | 30.5 | 2.00 | 0.03 | 80.2 | %10.5 | 48/55/50/— | %23.8–%26.0 | 13/1/0 |
| odul-5 | gorevOdul=5 | 83.0 | +10.1 | 30.8 | 2.70 | 0.02 | 89.0 | %53.5 | 44/48/49/— | %23.9–%26.9 | 14/0/0 |
| odul-6 | gorevOdul=6 | 89.1 | +16.3 | 30.9 | 2.89 | 0.03 | 91.0 | %67.0 | 43/47/48/— | %23.9–%26.9 | 13/1/0 |
| hat-gorev-1 | hatGorevTaban=1 | 73.9 | +1.0 | 30.7 | 2.41 | 0.03 | 86.0 | %34.3 | 44/73/50/— | %23.6–%26.9 | 13/1/0 |
| hat-gorev-3 | hatGorevTaban=3 | 72.4 | -0.4 | 30.7 | 2.36 | 0.02 | 85.2 | %30.5 | 46/37/50/— | %24.0–%25.6 | 13/0/1 |
| hat-gorev-adim-25 | hatGorevAdim=25 | 71.6 | -1.3 | 30.7 | 2.34 | 0.02 | 85.2 | %29.0 | 46/38/49/— | %24.1–%25.9 | 13/0/1 |
| enerji-gorev-0 | enerjiGorev=0 | 72.2 | -0.7 | 30.7 | 2.35 | 0.04 | 85.6 | %32.0 | 46/50/—/— | %23.6–%27.3 | 12/1/0 |
| enerji-gorev-40 | enerjiGorev=40 | 72.0 | -0.9 | 30.6 | 2.35 | 0.01 | 84.9 | %30.8 | 45/49/47/— | %22.4–%27.6 | 13/1/0 |
| bayrak-50 | bayrak=50 | 76.2 | +3.3 | 30.7 | 2.48 | 0.02 | 86.7 | %40.8 | 43/52/50/100 | %23.1–%28.1 | 13/1/1 |
| bayrak-75 | bayrak=75 | 77.1 | +4.2 | 30.7 | 2.51 | 0.03 | 87.5 | %42.5 | 41/51/46/99 | %22.5–%28.1 | 13/1/1 |
| enerji-150 | enerji=150 | 66.4 | -6.5 | 30.5 | 2.18 | 0.01 | 85.2 | %29.8 | 45/52/49/— | %23.8–%26.8 | 13/1/0 |
| enerji-300 | enerji=300 | 81.2 | +8.3 | 30.8 | 2.63 | 0.03 | 85.6 | %31.8 | 45/51/49/— | %22.6–%27.1 | 12/2/0 |
| enerji-aktif | enerjiKosul=0 | 67.8 | -5.0 | 30.6 | 2.21 | 0.03 | 83.3 | %23.5 | 46/53/20/— | %23.8–%26.3 | 12/2/0 |
| enerji-odul-3 | enerjiOdul=3 | 70.8 | -2.1 | 30.6 | 2.31 | 0.02 | 85.0 | %28.0 | 46/52/49/— | %23.3–%26.6 | 13/1/0 |
| bayrak-odul-4 | bayrakOdul=4 | 72.9 | 0.0 | 30.7 | 2.38 | 0.02 | 85.6 | %32.3 | 45/51/49/— | %23.9–%26.1 | 13/1/0 |
| bayrak-odul-1 | bayrakOdul=1 | 72.9 | 0.0 | 30.7 | 2.38 | 0.02 | 85.6 | %32.3 | 45/51/49/— | %23.9–%26.1 | 13/1/0 |
| bayrak-odul-2-olasilik-50 | bayrak=50 | 76.2 | +3.3 | 30.7 | 2.48 | 0.02 | 86.7 | %40.8 | 43/52/50/100 | %23.1–%28.1 | 13/1/1 |
| odul-azalma-30 | odulAzalmaAdim=30 | 61.7 | -11.2 | 30.6 | 2.01 | 0.03 | 80.9 | %10.5 | 48/56/50/— | %23.4–%27.0 | 14/0/0 |
| egri-hat-sabit | hatGorevAdim=100000 | 72.9 | 0.0 | 30.7 | 2.38 | 0.02 | 85.6 | %32.3 | 45/52/49/— | %23.9–%26.1 | 13/1/0 |
| egri-hat-taban-1 | hatGorevTaban=1 | 73.9 | +1.0 | 30.7 | 2.41 | 0.03 | 86.0 | %34.3 | 44/73/50/— | %23.6–%26.9 | 13/1/0 |
| egri-buyutme-adim-25 | buyutmeAdim=25 | 70.5 | -2.4 | 30.7 | 2.30 | 0.02 | 84.7 | %26.8 | 44/53/49/— | %23.8–%26.1 | 13/1/0 |
| egri-buyutme-adim-60 | buyutmeAdim=60 | 73.4 | +0.5 | 30.7 | 2.39 | 0.03 | 85.9 | %32.8 | 46/51/49/— | %24.0–%25.5 | 14/0/0 |
| egri-buyutme-sabit | buyutmeAdim=100000 | 74.6 | +1.7 | 30.7 | 2.43 | 0.02 | 86.2 | %35.0 | 47/52/49/— | %24.4–%25.8 | 14/0/0 |

## taban

Bugünkü ayarlar (kural sürümü 9, 96 hücrelik gezegen, deste 52, gezegen bonusu ×1,5, delik eşiği 4, bayrak yok): Paket G (deste dengesi %50, deste dengesi %50, ödül 4, bayrak %25) + kural paketi 1 (yumuşak Enerji, bayrak ödülü 2) + eğri paketi (büyütme tabanı 4, +1/40; hat görevi tabanı 2, +1/80); görev %20 (×0,85), enerji %200.

Değişiklik: —. Bot başına 400 oyun, tohum 1000–1399. Süre 97.5 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.7 (4.1) | 59.0 (20.3) | 72.9 (25.0) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 41 / 54 / 85 | 48 / 64 / 108 |
| Skor en düşük–en yüksek | 18–45 | 31–159 | 31–159 |
| Uzunluk ort. (%99 / en çok) | 52.7 (60 / 64) | 76.7 (95 / 95) | 85.6 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.3 | %9.5 · 18.3 | %32.3 · 9.4 |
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

## kural-5

Kural sürümü 5 (eğri paketi öncesi): büyütme tabanı +1/25, hat görevi tabanı +1/40.

Değişiklik: buyutmeAdim=25, hatGorevAdim=40. Bot başına 400 oyun, tohum 1000–1399. Süre 94.4 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.7 (4.0) | 57.8 (19.2) | 69.9 (24.1) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 40 / 54 / 83 | 47 / 62 / 106 |
| Skor en düşük–en yüksek | 18–43 | 29–159 | 31–147 |
| Uzunluk ort. (%99 / en çok) | 52.6 (60 / 60) | 75.8 (95 / 95) | 84.5 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.4 | %8.3 · 19.2 | %25.8 · 10.5 |
| Kusursuz oranı | %0.0 | %16.4 | %15.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 12.4 / 11.9 | 13.4 / 20.6 |
| 10 karoda doğan görev | 1.34 | 1.40 | 1.47 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.2 · %2.6 / %53.7 / %43.7 (2187) · %3.6 · 12.3 | %34.6 · %30.4 / %52.2 / %17.3 (3432) · %0.5 · 13.3 | %44.0 · %40.8 / %49.5 / %9.7 (4039) · %0.4 · 11.0 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.6 / %22.6 / %76.7 (159) · %0.0 · 21.0 | %22.4 · %18.7 / %44.7 / %36.6 (273) · %0.0 · 23.7 | %46.4 · %39.8 / %39.8 / %20.4 (324) · %0.0 · 20.2 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.4 · %1.1 / %51.8 / %47.1 (473) · %0.0 · 10.6 | %18.6 · %16.5 / %55.9 / %27.6 (544) · %0.0 · 17.0 | %49.1 · %46.6 / %45.1 / %8.3 (616) · %0.0 · 13.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %25.9 | %28.7 | %24.5 |
| Darboğaz: Üçgen | %22.9 | %21.8 | %25.3 |
| Darboğaz: Kare | %23.5 | %20.7 | %24.8 |
| Darboğaz: Artı | %27.7 | %28.8 | %25.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.7 | %36.2 | %33.1 |
| Skorun elektrikten gelen payı | %0.7 | %18.7 | %22.7 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.02 / 0.01 | %0.03 / 0.02 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.0 | %13.0 | %12.7 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.00; şans r² = 0.02; beceri ×2.28.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %1.5, Uyumcu ↔ ana bot aynı tohum r² 0.17):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 2.0 | 67/71/64/— |
| Erken 11–25 | %100.0 | 72.4 | 17.1 | %10.9 | 6.9 | 4.5 | 56/70/55/— |
| Orta 26–50 | %100.0 | 83.8 | 20.2 | %12.7 | 7.4 | 4.7 | 46/56/54/— |
| Geç 51–80 | %100.0 | 75.3 | 18.6 | %14.6 | 8.0 | 4.2 | 31/17/37/— |
| Uzun 81+ | %65.0 | 33.8 | 8.5 | %16.9 | 21.5 | 2.8 | 3/—/0/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.5 / Üçgen %25.3 / Kare %24.8 / Artı %25.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.28 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %44.0 (ham: tamam %40.8, düşen %49.5, sonda açık %9.7; 4039 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %46.4 (ham: tamam %39.8, düşen %39.8, sonda açık %20.4; 324 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %49.1 (ham: tamam %46.6, düşen %45.1, sonda açık %8.3; 616 görev; ayrıca 138 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.3 (7/2063) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.03 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.47 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.34 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.7 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %30.8 (1059), Hat %17.1 (82) | ikisi de ≥ %35.0 | KALDI |

## kural-4

Kural sürümü 4 (Paket G, kural paketi 1 öncesi): aktif Şimşek gerekir, bayrak ödülü genel ödül.

Değişiklik: bayrakOdul=-1, buyutmeAdim=25, enerjiKosul=0, hatGorevAdim=40. Bot başına 400 oyun, tohum 1000–1399. Süre 88.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.6 (4.0) | 57.2 (19.1) | 65.0 (21.4) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 40 / 53 / 81 | 45 / 59 / 100 |
| Skor en düşük–en yüksek | 18–43 | 29–159 | 31–147 |
| Uzunluk ort. (%99 / en çok) | 52.6 (60 / 60) | 75.4 (95 / 95) | 81.9 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.4 | %7.8 · 19.6 | %18.8 · 13.1 |
| Kusursuz oranı | %0.0 | %16.4 | %16.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 12.3 / 11.5 | 13.1 / 17.9 |
| 10 karoda doğan görev | 1.34 | 1.40 | 1.45 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.2 · %2.5 / %53.8 / %43.6 (2177) · %3.6 · 12.5 | %34.7 · %30.5 / %51.9 / %17.6 (3384) · %0.5 · 13.3 | %44.7 · %41.1 / %48.4 / %10.5 (3789) · %0.5 · 10.9 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.6 / %22.6 / %76.7 (159) · %0.0 · 21.0 | %21.9 · %18.2 / %44.2 / %37.5 (269) · %0.0 · 24.2 | %45.5 · %39.9 / %39.5 / %20.6 (306) · %0.0 · 18.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %51.2 / %48.8 (477) · %0.0 · 0.0 | %12.8 · %11.3 / %58.3 / %30.4 (556) · %0.0 · 19.0 | %19.4 · %17.5 / %60.2 / %22.3 (646) · %0.0 · 17.0 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %25.9 | %27.9 | %25.8 |
| Darboğaz: Üçgen | %22.9 | %22.6 | %25.3 |
| Darboğaz: Kare | %23.5 | %21.0 | %24.5 |
| Darboğaz: Artı | %27.7 | %28.5 | %24.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.7 | %36.4 | %33.8 |
| Skorun elektrikten gelen payı | %0.7 | %18.4 | %20.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.03 / 0.02 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.0 | %12.9 | %12.7 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.00; şans r² = 0.02; beceri ×2.12.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %0.3, Uyumcu ↔ ana bot aynı tohum r² 0.17):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 1.9 | 66/68/26/— |
| Erken 11–25 | %100.0 | 72.3 | 17.0 | %10.9 | 6.9 | 4.3 | 56/65/25/— |
| Orta 26–50 | %100.0 | 83.6 | 20.2 | %12.7 | 7.4 | 4.3 | 45/54/20/— |
| Geç 51–80 | %100.0 | 75.5 | 18.6 | %14.5 | 8.0 | 3.9 | 30/19/10/— |
| Uzun 81+ | %53.3 | 34.5 | 8.7 | %16.8 | 20.0 | 3.0 | 4/—/5/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.8 / Üçgen %25.3 / Kare %24.5 / Artı %24.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.12 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %44.7 (ham: tamam %41.1, düşen %48.4, sonda açık %10.5; 3789 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %45.5 (ham: tamam %39.9, düşen %39.5, sonda açık %20.6; 306 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %19.4 (ham: tamam %17.5, düşen %60.2, sonda açık %22.3; 646 görev; ayrıca 86 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (8/1794) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.03 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.45 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.33 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.7 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %30.1 (950), Hat %18.8 (80) | ikisi de ≥ %35.0 | KALDI |

## eski-taban

Paket G öncesi (kural sürümü 3): deste 40, deste dengesi yok, ödül 5, bayrak %50, aktif Şimşek, bayrak ödülü genel.

Değişiklik: bayrak=50, bayrakOdul=-1, buyutmeAdim=25, deste=40, desteDengesi=0, enerjiKosul=0, gorevOdul=5, hatGorevAdim=40. Bot başına 400 oyun, tohum 1000–1399. Süre 80.6 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 19.1 (4.8) | 46.7 (25.5) | 56.7 (25.9) |
| Skor %10 / ortanca / %90 | 13 / 19 / 25 | 24 / 40 / 85 | 28 / 50 / 94 |
| Skor en düşük–en yüksek | 5–32 | 9–156 | 14–150 |
| Uzunluk ort. (%99 / en çok) | 40.6 (50 / 55) | 66.1 (95 / 95) | 77.1 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 54.4 | %12.3 · 28.9 | %28.0 · 17.9 |
| Kusursuz oranı | %0.0 | %16.6 | %14.8 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 11.0 / 16.7 | 11.4 / 29.4 |
| 10 karoda doğan görev | 1.42 | 1.52 | 1.68 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.4 · %2.4 / %46.0 / %51.6 (1780) · %4.7 · 9.6 | %36.2 · %31.4 / %49.0 / %19.6 (2878) · %0.3 · 11.3 | %42.5 · %39.2 / %50.2 / %10.6 (3572) · %0.6 · 9.9 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.4 · %0.8 / %13.6 / %85.6 (125) · %0.0 · 21.0 | %21.0 · %16.4 / %40.4 / %43.2 (213) · %0.0 · 21.5 | %47.7 · %39.9 / %38.9 / %21.2 (283) · %0.0 · 19.5 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %43.6 / %56.4 (383) · %0.0 · 0.0 | %17.9 · %15.3 / %51.0 / %33.7 (457) · %0.0 · 18.1 | %19.7 · %18.1 / %61.5 / %20.4 (603) · %0.0 · 18.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %26.3 · %20.8 / %0.0 / %79.2 (24) · %0.0 · 9.6 | %76.7 · %70.2 / %0.0 / %29.8 (463) · %6.2 · 22.6 | %99.5 · %98.2 / %0.0 / %1.8 (741) · %18.4 · 4.4 |
| Darboğaz: Daire | %24.3 | %23.4 | %22.9 |
| Darboğaz: Üçgen | %24.5 | %26.0 | %25.3 |
| Darboğaz: Kare | %27.0 | %24.3 | %24.1 |
| Darboğaz: Artı | %24.2 | %26.4 | %27.8 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %47.5 | %48.6 | %45.3 |
| Skorun elektrikten gelen payı | %0.9 | %21.1 | %23.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.02 / 0.01 | %0.08 / 0.06 |
| Hiçbir dönüşte konamayan sınır hücresi | %10.4 | %12.6 | %12.5 |
| Erken çöküş | %1.5 | %1.0 | %1.3 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %66.3; deste r² = 0.05; şans r² = 0.07; beceri ×2.98.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %11.8, Uyumcu ↔ ana bot aynı tohum r² 0.18):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 46.7 | 10.4 | %6.3 | 3.0 | 3.0 | 66/81/25/100 |
| Erken 11–25 | %100.0 | 71.9 | 16.9 | %10.7 | 5.9 | 6.4 | 53/62/24/100 |
| Orta 26–50 | %100.0 | 84.1 | 20.3 | %13.0 | 6.6 | 5.8 | 41/59/21/99 |
| Geç 51–80 | %95.5 | 76.6 | 18.9 | %14.2 | 7.3 | 5.3 | 28/16/13/99 |
| Uzun 81+ | %46.3 | 32.0 | 8.0 | %16.5 | 22.3 | 4.0 | 6/—/0/100 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %22.9 / Üçgen %25.3 / Kare %24.1 / Artı %27.8 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.98 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.07 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %42.5 (ham: tamam %39.2, düşen %50.2, sonda açık %10.6; 3572 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %47.7 (ham: tamam %39.9, düşen %38.9, sonda açık %21.2; 283 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %19.7 (ham: tamam %18.1, düşen %61.5, sonda açık %20.4; 603 görev; ayrıca 85 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %99.5 (ham: tamam %98.2, düşen %0.0, sonda açık %1.8; 741 görev) | %30.0–%85.0 | KALDI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (9/1621) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.08 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %1.3 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.38 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.44 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.46 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.5 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %28.5 (752), Hat %15.8 (57) | ikisi de ≥ %35.0 | KALDI |

## deste-45

Değişiklik: deste=45. Bot başına 400 oyun, tohum 1000–1399. Süre 83.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 26.0 (3.8) | 48.1 (15.0) | 58.9 (22.3) |
| Skor %10 / ortanca / %90 | 22 / 26 / 31 | 33 / 45 / 63 | 38 / 54 / 97 |
| Skor en düşük–en yüksek | 12–40 | 23–133 | 25–148 |
| Uzunluk ort. (%99 / en çok) | 45.6 (53 / 57) | 66.1 (95 / 95) | 76.2 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 49.4 | %2.8 · 28.9 | %12.8 · 18.8 |
| Kusursuz oranı | %0.0 | %15.8 | %15.8 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 10.4 / 10.9 | 12.1 / 19.7 |
| 10 karoda doğan görev | 1.37 | 1.42 | 1.48 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.7 · %2.8 / %49.3 / %47.9 (1943) · %3.7 · 11.0 | %37.4 · %31.9 / %46.4 / %21.7 (3032) · %0.8 · 11.8 | %47.9 · %43.0 / %43.7 / %13.3 (3648) · %0.8 · 10.2 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.0 · %0.7 / %18.9 / %80.4 (143) · %0.0 · 21.0 | %23.9 · %18.5 / %35.7 / %45.8 (238) · %0.0 · 20.2 | %54.1 · %45.4 / %32.3 / %22.3 (291) · %0.0 · 17.8 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.3 · %1.0 / %50.2 / %48.8 (414) · %0.0 · 12.3 | %18.2 · %15.4 / %48.7 / %35.9 (487) · %0.0 · 15.8 | %50.7 · %46.3 / %39.6 / %14.0 (570) · %0.0 · 12.9 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %27.1 | %29.3 | %25.5 |
| Darboğaz: Üçgen | %22.3 | %21.7 | %23.4 |
| Darboğaz: Kare | %23.3 | %22.5 | %24.9 |
| Darboğaz: Artı | %27.3 | %26.5 | %26.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.0 | %37.4 | %34.2 |
| Skorun elektrikten gelen payı | %0.6 | %16.6 | %18.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.01 / 0.01 |
| Hiçbir dönüşte konamayan sınır hücresi | %10.8 | %12.5 | %12.4 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %31.1; deste r² = 0.01; şans r² = 0.02; beceri ×2.26.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.5, Uyumcu ↔ ana bot aynı tohum r² 0.17):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 2.0 | 66/71/64/— |
| Erken 11–25 | %100.0 | 72.4 | 17.1 | %10.9 | 6.9 | 4.5 | 55/72/53/— |
| Orta 26–50 | %100.0 | 83.9 | 20.2 | %12.7 | 7.4 | 4.8 | 47/54/55/— |
| Geç 51–80 | %100.0 | 77.1 | 19.0 | %14.2 | 8.0 | 4.4 | 34/35/33/— |
| Uzun 81+ | %38.3 | 34.6 | 8.8 | %16.9 | 20.6 | 3.0 | 5/—/—/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.5 / Üçgen %23.4 / Kare %24.9 / Artı %26.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.26 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %47.9 (ham: tamam %43.0, düşen %43.7, sonda açık %13.3; 3648 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %54.1 (ham: tamam %45.4, düşen %32.3, sonda açık %22.3; 291 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %50.7 (ham: tamam %46.3, düşen %39.6, sonda açık %14.0; 570 görev; ayrıca 132 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (12/1965) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.01 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.11 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.48 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.38 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.4 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %34.0 (755), Hat %35.0 (60) | ikisi de ≥ %35.0 | UYARI |

## deste-60

Değişiklik: deste=60. Bot başına 400 oyun, tohum 1000–1399. Süre 101.5 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 35.9 (4.3) | 74.4 (24.3) | 88.2 (24.0) |
| Skor %10 / ortanca / %90 | 30 / 36 / 41 | 50 / 67 / 109 | 57 / 91 / 118 |
| Skor en düşük–en yüksek | 25–49 | 35–159 | 39–159 |
| Uzunluk ort. (%99 / en çok) | 60.7 (68 / 72) | 86.7 (95 / 95) | 91.9 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 34.3 | %29.0 · 8.3 | %62.5 · 3.1 |
| Kusursuz oranı | %0.0 | %16.9 | %16.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 14.7 / 14.1 | 14.7 / 23.3 |
| 10 karoda doğan görev | 1.31 | 1.39 | 1.48 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.1 · %2.6 / %57.2 / %40.2 (2468) · %3.2 · 13.0 | %33.9 · %31.8 / %58.8 / %9.4 (3906) · %0.9 · 13.2 | %43.1 · %41.9 / %54.7 / %3.4 (4412) · %0.8 · 10.7 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.7 · %0.5 / %28.9 / %70.5 (190) · %0.0 · 21.0 | %21.6 · %19.7 / %60.3 / %20.0 (320) · %0.0 · 24.0 | %46.9 · %45.4 / %49.0 / %5.6 (355) · %0.0 · 18.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.6 · %1.3 / %55.0 / %43.6 (527) · %0.0 · 13.1 | %19.5 · %18.2 / %65.2 / %16.7 (606) · %0.0 · 18.6 | %48.7 · %47.4 / %49.2 / %3.4 (667) · %0.0 · 13.8 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %25.5 | %30.1 | %24.3 |
| Darboğaz: Üçgen | %22.2 | %21.7 | %26.1 |
| Darboğaz: Kare | %25.3 | %23.8 | %23.4 |
| Darboğaz: Artı | %27.0 | %24.5 | %26.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %22.9 | %34.0 | %32.5 |
| Skorun elektrikten gelen payı | %0.9 | %25.4 | %33.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.03 / 0.03 | %0.10 / 0.08 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.3 | %13.4 | %13.0 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %25.9; deste r² = 0.04; şans r² = 0.05; beceri ×2.46.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %7.8, Uyumcu ↔ ana bot aynı tohum r² 0.18):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 2.0 | 67/71/65/— |
| Erken 11–25 | %100.0 | 72.4 | 17.1 | %10.9 | 6.9 | 4.5 | 56/72/56/— |
| Orta 26–50 | %100.0 | 83.9 | 20.2 | %12.7 | 7.4 | 4.8 | 50/63/58/— |
| Geç 51–80 | %100.0 | 74.4 | 18.4 | %14.7 | 8.0 | 4.5 | 34/35/37/— |
| Uzun 81+ | %96.0 | 31.4 | 8.0 | %17.5 | 25.5 | 3.1 | 7/0/10/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.3 / Üçgen %26.1 / Kare %23.4 / Artı %26.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.46 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %43.1 (ham: tamam %41.9, düşen %54.7, sonda açık %3.4; 4412 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %46.9 (ham: tamam %45.4, düşen %49.0, sonda açık %5.6; 355 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %48.7 (ham: tamam %47.4, düşen %49.2, sonda açık %3.4; 667 görev; ayrıca 152 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (15/2326) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.10 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.58 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.48 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.27 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %34.4 (1338), Hat %35.4 (113) | ikisi de ≥ %35.0 | UYARI |

## delik-5

Delik eşiği 5 (kural sürümü 8): yalnızca tamamen çevrili hücrede hat serbest.

Değişiklik: delikKomsu=5. Bot başına 400 oyun, tohum 1000–1399. Süre 94.3 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.7 (4.0) | 56.3 (15.9) | 65.3 (19.8) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 40 / 53 / 74 | 46 / 60 / 94 |
| Skor en düşük–en yüksek | 18–43 | 29–133 | 30–153 |
| Uzunluk ort. (%99 / en çok) | 52.6 (60 / 60) | 75.8 (95 / 95) | 84.1 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.4 | %4.0 · 19.2 | %14.8 · 10.9 |
| Kusursuz oranı | %0.0 | %16.2 | %15.8 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 12.3 / 12.1 | 13.3 / 20.9 |
| 10 karoda doğan görev | 1.33 | 1.39 | 1.46 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.9 · %2.4 / %51.8 / %45.9 (2170) · %0.0 · 12.2 | %35.6 · %31.4 / %50.0 / %18.6 (3382) · %0.8 · 12.3 | %44.6 · %41.1 / %47.6 / %11.4 (3963) · %0.9 · 10.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.1 · %2.5 / %16.4 / %81.1 (159) · %0.0 · 18.0 | %28.2 · %22.4 / %28.0 / %49.6 (268) · %0.0 · 25.6 | %60.9 · %52.5 / %26.4 / %21.2 (326) · %0.0 · 18.8 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.9 · %1.5 / %48.6 / %49.9 (475) · %0.0 · 15.1 | %17.9 · %16.1 / %54.3 / %29.6 (554) · %0.0 · 18.3 | %50.4 · %47.2 / %42.1 / %10.8 (623) · %0.0 · 11.9 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %27.0 | %26.4 | %22.5 |
| Darboğaz: Üçgen | %21.9 | %26.5 | %22.4 |
| Darboğaz: Kare | %24.6 | %20.9 | %27.8 |
| Darboğaz: Artı | %26.5 | %26.3 | %27.4 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.4 | %35.4 | %33.8 |
| Skorun elektrikten gelen payı | %0.7 | %17.6 | %19.2 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.37 / 0.25 | %1.31 / 0.95 |
| Hiçbir dönüşte konamayan sınır hücresi | %15.1 | %15.8 | %16.2 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.02; şans r² = 0.03; beceri ×2.13.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %1.8, Uyumcu ↔ ana bot aynı tohum r² 0.15):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.3 | 4.3 | 2.0 | 64/88/61/— |
| Erken 11–25 | %100.0 | 72.2 | 17.2 | %11.8 | 6.9 | 4.4 | 54/74/56/— |
| Orta 26–50 | %100.0 | 84.4 | 20.9 | %14.8 | 7.5 | 4.7 | 47/66/52/— |
| Geç 51–80 | %100.0 | 73.5 | 19.3 | %19.4 | 8.0 | 4.4 | 33/47/42/— |
| Uzun 81+ | %65.0 | 25.3 | 8.3 | %34.4 | 13.2 | 2.4 | 7/—/9/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %22.5 / Üçgen %22.4 / Kare %27.8 / Artı %27.4 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.13 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %44.6 (ham: tamam %41.1, düşen %47.6, sonda açık %11.4; 3963 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %60.9 (ham: tamam %52.5, düşen %26.4, sonda açık %21.2; 326 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %50.4 (ham: tamam %47.2, düşen %42.1, sonda açık %10.8; 623 görev; ayrıca 125 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (14/2093) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %1.31 | ≤ %0.5 | UYARI |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.46 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %16.2 | ≤ %15.0 | UYARI |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %32.8 (1020), Hat %46.5 (86) | ikisi de ≥ %35.0 | UYARI |

## delik-3

Değişiklik: delikKomsu=3. Bot başına 400 oyun, tohum 1000–1399. Süre 100.5 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.7 (4.0) | 61.5 (24.3) | 74.6 (26.0) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 40 / 55 / 102 | 48 / 67 / 112 |
| Skor en düşük–en yüksek | 18–43 | 26–177 | 32–172 |
| Uzunluk ort. (%99 / en çok) | 52.6 (60 / 60) | 77.1 (95 / 95) | 86.0 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.4 | %12.5 · 17.9 | %35.0 · 9.0 |
| Kusursuz oranı | %0.0 | %16.6 | %15.8 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 12.8 / 13.0 | 13.6 / 23.0 |
| 10 karoda doğan görev | 1.36 | 1.40 | 1.49 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.0 · %2.4 / %56.5 / %41.1 (2219) · %5.7 · 14.5 | %36.6 · %32.8 / %51.4 / %15.8 (3514) · %1.0 · 12.3 | %47.0 · %44.2 / %48.5 / %7.2 (4131) · %0.5 · 10.4 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %42.4 / %57.6 (165) · %0.0 · 0.0 | %18.3 · %15.7 / %60.1 / %24.2 (281) · %0.0 · 22.8 | %42.8 · %39.5 / %52.6 / %7.9 (329) · %0.0 · 15.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.3 · %1.0 / %50.2 / %48.8 (480) · %0.0 · 20.4 | %21.4 · %18.9 / %56.3 / %24.8 (529) · %0.0 · 17.6 | %54.9 · %51.7 / %40.1 / %8.2 (661) · %0.0 · 14.0 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %26.4 | %27.4 | %28.4 |
| Darboğaz: Üçgen | %23.8 | %21.3 | %22.5 |
| Darboğaz: Kare | %23.0 | %27.4 | %25.8 |
| Darboğaz: Artı | %26.8 | %24.0 | %23.4 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.7 | %35.9 | %33.3 |
| Skorun elektrikten gelen payı | %0.8 | %20.3 | %25.7 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %6.3 | %7.3 | %6.9 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.02; şans r² = 0.03; beceri ×2.43.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.8, Uyumcu ↔ ana bot aynı tohum r² 0.18):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.5 | 10.5 | %5.3 | 4.3 | 2.1 | 67/74/66/— |
| Erken 11–25 | %100.0 | 74.0 | 16.7 | %7.4 | 6.8 | 4.8 | 60/52/64/— |
| Orta 26–50 | %100.0 | 87.8 | 19.7 | %7.2 | 7.5 | 4.9 | 50/48/64/— |
| Geç 51–80 | %100.0 | 80.5 | 18.0 | %6.9 | 8.1 | 4.4 | 36/33/41/— |
| Uzun 81+ | %71.3 | 38.0 | 8.2 | %5.1 | 23.4 | 3.4 | 11/0/13/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %28.4 / Üçgen %22.5 / Kare %25.8 / Artı %23.4 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.43 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %47.0 (ham: tamam %44.2, düşen %48.5, sonda açık %7.2; 4131 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %42.8 (ham: tamam %39.5, düşen %52.6, sonda açık %7.9; 329 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %54.9 (ham: tamam %51.7, düşen %40.1, sonda açık %8.2; 661 görev; ayrıca 130 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (10/2299) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.49 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.35 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %6.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %35.9 (1123), Hat %33.3 (93) | ikisi de ≥ %35.0 | UYARI |

## bayrak-25

Bayrak görevi geri (kural sürümü 8: %25).

Değişiklik: bayrak=25. Bot başına 400 oyun, tohum 1000–1399. Süre 95.0 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.7 (4.1) | 59.8 (20.8) | 74.5 (25.9) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 41 / 55 / 88 | 47 / 66 / 114 |
| Skor en düşük–en yüksek | 18–45 | 31–159 | 31–150 |
| Uzunluk ort. (%99 / en çok) | 52.7 (62 / 64) | 77.4 (95 / 95) | 85.8 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.3 | %10.3 · 17.6 | %37.5 · 9.2 |
| Kusursuz oranı | %0.0 | %16.5 | %15.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 12.7 / 13.5 | 12.9 / 23.8 |
| 10 karoda doğan görev | 1.35 | 1.46 | 1.61 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.3 · %2.6 / %53.7 / %43.7 (2192) · %3.4 · 12.2 | %36.1 · %32.2 / %51.9 / %16.0 (3423) · %0.8 · 12.5 | %43.5 · %41.1 / %51.8 / %7.1 (4098) · %1.2 · 10.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.6 / %22.6 / %76.7 (159) · %0.0 · 21.0 | %22.9 · %19.0 / %48.0 / %33.0 (279) · %0.0 · 24.1 | %52.7 · %48.2 / %39.9 / %11.9 (328) · %0.0 · 18.1 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.4 · %1.1 / %51.6 / %47.4 (473) · %0.0 · 10.6 | %19.0 · %16.9 / %56.9 / %26.2 (543) · %0.0 · 18.0 | %50.0 · %47.2 / %45.3 / %7.6 (632) · %0.0 · 13.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %57.1 · %50.0 / %0.0 / %50.0 (16) · %37.5 · 12.4 | %82.9 · %76.9 / %0.0 / %23.1 (277) · %7.5 · 24.4 | %99.6 · %99.2 / %0.0 / %0.8 (483) · %19.8 · 4.8 |
| Darboğaz: Daire | %25.9 | %28.8 | %25.1 |
| Darboğaz: Üçgen | %22.6 | %21.8 | %25.6 |
| Darboğaz: Kare | %23.5 | %21.0 | %26.0 |
| Darboğaz: Artı | %28.0 | %28.5 | %23.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.6 | %35.9 | %33.2 |
| Skorun elektrikten gelen payı | %0.7 | %19.2 | %25.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.03 / 0.02 | %0.02 / 0.01 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.0 | %13.0 | %12.8 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.01; şans r² = 0.02; beceri ×2.43.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.5, Uyumcu ↔ ana bot aynı tohum r² 0.13):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 2.1 | 65/68/63/100 |
| Erken 11–25 | %100.0 | 72.2 | 17.0 | %10.9 | 6.8 | 4.8 | 53/69/52/100 |
| Orta 26–50 | %100.0 | 84.0 | 20.2 | %12.6 | 7.4 | 4.9 | 49/65/53/100 |
| Geç 51–80 | %100.0 | 74.9 | 18.5 | %14.7 | 8.0 | 4.5 | 32/42/44/99 |
| Uzun 81+ | %67.8 | 32.5 | 8.2 | %16.7 | 24.3 | 3.2 | 6/3/10/100 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.1 / Üçgen %25.6 / Kare %26.0 / Artı %23.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.43 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %43.5 (ham: tamam %41.1, düşen %51.8, sonda açık %7.1; 4098 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %52.7 (ham: tamam %48.2, düşen %39.9, sonda açık %11.9; 328 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %50.0 (ham: tamam %47.2, düşen %45.3, sonda açık %7.6; 632 görev; ayrıca 132 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %99.6 (ham: tamam %99.2, düşen %0.0, sonda açık %0.8; 483 görev) | %30.0–%85.0 | KALDI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.9 (20/2140) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.02 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.47 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.35 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.8 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %32.0 (1129), Hat %41.8 (91) | ikisi de ≥ %35.0 | UYARI |

## gezegen-bonus-yok

Gezegeni kaplamanın bonusu yok (×1).

Değişiklik: gezegenBonus=100. Bot başına 400 oyun, tohum 1000–1399. Süre 118.5 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.7 (4.1) | 55.6 (12.8) | 61.7 (11.9) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 41 / 54 / 72 | 48 / 61 / 77 |
| Skor en düşük–en yüksek | 18–45 | 31–106 | 31–106 |
| Uzunluk ort. (%99 / en çok) | 52.7 (60 / 64) | 76.7 (95 / 95) | 85.6 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.3 | %9.5 · 18.3 | %32.3 · 9.4 |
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
| Skorun elektrikten gelen payı | %0.7 | %16.4 | %15.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.02 / 0.01 | %0.06 / 0.05 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.0 | %13.0 | %12.8 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.03; şans r² = 0.05; beceri ×2.01.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %0.8, Uyumcu ↔ ana bot aynı tohum r² 0.23):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 2.0 | 67/71/65/— |
| Erken 11–25 | %100.0 | 72.4 | 17.1 | %10.9 | 6.9 | 4.5 | 56/72/55/— |
| Orta 26–50 | %100.0 | 83.9 | 20.2 | %12.7 | 7.4 | 4.8 | 49/60/56/— |
| Geç 51–80 | %100.0 | 75.3 | 18.6 | %14.6 | 8.0 | 4.5 | 35/39/35/— |
| Uzun 81+ | %68.8 | 32.8 | 8.4 | %17.5 | 7.9 | 3.0 | 5/0/4/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.6 / Üçgen %25.4 / Kare %23.9 / Artı %26.1 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.01 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %45.4 (ham: tamam %42.7, düşen %49.6, sonda açık %7.8; 4110 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %51.4 (ham: tamam %46.1, düşen %39.7, sonda açık %14.2; 330 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %49.3 (ham: tamam %46.9, düşen %45.6, sonda açık %7.5; 625 görev; ayrıca 144 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (13/2199) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.06 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.48 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.19 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.8 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %34.8 (1136), Hat %38.6 (88) | ikisi de ≥ %35.0 | UYARI |

## gezegen-bonus-200

Değişiklik: gezegenBonus=200. Bot başına 400 oyun, tohum 1000–1399. Süre 139.5 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.7 (4.1) | 62.5 (29.9) | 84.2 (40.9) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 41 / 54 / 89 | 48 / 64 / 144 |
| Skor en düşük–en yüksek | 18–45 | 31–212 | 31–212 |
| Uzunluk ort. (%99 / en çok) | 52.7 (60 / 64) | 76.7 (95 / 95) | 85.6 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.3 | %9.5 · 18.3 | %32.3 · 9.4 |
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
| Skorun elektrikten gelen payı | %0.7 | %20.2 | %29.1 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.02 / 0.01 | %0.06 / 0.05 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.0 | %13.0 | %12.8 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.00; şans r² = 0.01; beceri ×2.75.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %1.8, Uyumcu ↔ ana bot aynı tohum r² 0.10):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 2.0 | 67/71/65/— |
| Erken 11–25 | %100.0 | 72.4 | 17.1 | %10.9 | 6.9 | 4.5 | 56/72/55/— |
| Orta 26–50 | %100.0 | 83.9 | 20.2 | %12.7 | 7.4 | 4.8 | 49/60/56/— |
| Geç 51–80 | %100.0 | 75.3 | 18.6 | %14.6 | 8.0 | 4.5 | 35/39/35/— |
| Uzun 81+ | %68.8 | 32.8 | 8.4 | %17.5 | 37.6 | 3.0 | 5/0/4/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.6 / Üçgen %25.4 / Kare %23.9 / Artı %26.1 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.75 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.01 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %45.4 (ham: tamam %42.7, düşen %49.6, sonda açık %7.8; 4110 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %51.4 (ham: tamam %46.1, düşen %39.7, sonda açık %14.2; 330 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %49.3 (ham: tamam %46.9, düşen %45.6, sonda açık %7.5; 625 görev; ayrıca 144 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (13/2199) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.06 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.48 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.49 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.8 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %34.8 (1136), Hat %38.6 (88) | ikisi de ≥ %35.0 | UYARI |

## gezegen-216

216 hücrelik gezegen, kendi destesi (118).

Değişiklik: deste=118, gezegen=3. Bot başına 400 oyun, tohum 1000–1399. Süre 269.0 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 73.6 (6.0) | 168.7 (44.8) | 192.2 (55.5) |
| Skor %10 / ortanca / %90 | 66 / 73 / 81 | 124 / 161 / 232 | 132 / 171 / 274 |
| Skor en düşük–en yüksek | 55–92 | 86–324 | 114–367 |
| Uzunluk ort. (%99 / en çok) | 119.0 (126 / 130) | 189.1 (215 / 215) | 202.7 (215 / 215) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 96.0 | %10.8 · 25.9 | %35.5 · 12.3 |
| Kusursuz oranı | %0.0 | %23.7 | %19.4 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 1.0 | 44.8 / 27.1 | 39.4 / 48.8 |
| 10 karoda doğan görev | 1.10 | 1.20 | 1.34 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.1 · %1.9 / %64.9 / %33.2 (4076) · %0.0 · 33.3 | %32.9 · %31.2 / %58.3 / %10.5 (7493) · %0.7 · 20.6 | %43.9 · %42.8 / %52.5 / %4.7 (8948) · %0.7 · 16.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %2.1 / %36.7 / %61.1 (332) · %0.0 · 54.1 | %27.7 · %25.7 / %51.9 / %22.5 (565) · %0.0 · 48.7 | %53.6 · %51.3 / %41.8 / %6.9 (682) · %0.0 · 25.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.0 · %1.8 / %63.6 / %34.6 (818) · %0.0 · 27.7 | %23.8 · %22.7 / %62.9 / %14.4 (984) · %0.0 · 33.9 | %57.2 · %55.9 / %40.6 / %3.5 (1258) · %0.0 · 15.9 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %28.5 | %27.0 | %25.5 |
| Darboğaz: Üçgen | %25.3 | %24.0 | %24.8 |
| Darboğaz: Kare | %22.1 | %25.5 | %24.3 |
| Darboğaz: Artı | %24.2 | %23.5 | %25.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %16.5 | %26.9 | %26.6 |
| Skorun elektrikten gelen payı | %1.1 | %27.3 | %30.1 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.03 / 0.04 | %0.07 / 0.13 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.9 | %13.8 | %13.4 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %17.9; deste r² = 0.03; şans r² = 0.03; beceri ×2.61.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %0.0, Uyumcu ↔ ana bot aynı tohum r² 0.04):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.7 | 10.6 | %6.1 | 4.3 | 2.1 | 69/85/64/— |
| Erken 11–25 | %100.0 | 81.5 | 19.0 | %9.9 | 6.8 | 4.6 | 63/84/74/— |
| Orta 26–50 | %100.0 | 108.3 | 25.8 | %11.6 | 7.4 | 5.1 | 59/79/67/— |
| Geç 51–80 | %100.0 | 125.3 | 30.2 | %12.6 | 8.0 | 5.0 | 52/72/64/— |
| Uzun 81+ | %100.0 | 115.2 | 28.4 | %14.4 | 11.0 | 4.2 | 33/33/48/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.5 / Üçgen %24.8 / Kare %24.3 / Artı %25.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.61 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %43.9 (ham: tamam %42.8, düşen %52.5, sonda açık %4.7; 8948 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %53.6 (ham: tamam %51.3, düşen %41.8, sonda açık %6.9; 682 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %57.2 (ham: tamam %55.9, düşen %40.6, sonda açık %3.5; 1258 görev; ayrıca 377 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (25/4882) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.07 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.82 (215 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.34 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.4 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %52.3 (1342), Hat %72.3 (119) | ikisi de ≥ %35.0 | GEÇTİ |

## gezegen-384

384 hücrelik gezegen, kendi destesi (215).

Değişiklik: deste=215, gezegen=4. Bot başına 400 oyun, tohum 1000–1399. Süre 770.4 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 136.9 (8.3) | 375.0 (96.6) | 375.2 (96.7) |
| Skor %10 / ortanca / %90 | 127 / 136 / 148 | 285 / 341 / 550 | 277 / 334 / 526 |
| Skor en düşük–en yüksek | 114–160 | 224–639 | 230–622 |
| Uzunluk ort. (%99 / en çok) | 216.3 (223 / 224) | 360.6 (383 / 383) | 368.2 (383 / 383) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 166.7 | %23.5 · 22.4 | %33.8 · 14.9 |
| Kusursuz oranı | %0.1 | %29.1 | %21.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.1 / 1.2 | 105.1 / 43.4 | 79.3 / 77.9 |
| 10 karoda doğan görev | 0.94 | 1.04 | 1.20 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.4 · %1.4 / %71.3 / %27.3 (6428) · %1.1 · 45.1 | %30.7 · %29.9 / %64.1 / %6.0 (12529) · %0.5 · 32.0 | %42.3 · %41.6 / %54.7 / %3.6 (14653) · %0.5 · 24.7 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.5 · %1.4 / %47.3 / %51.3 (497) · %0.0 · 98.3 | %23.2 · %22.6 / %66.7 / %10.7 (935) · %0.0 · 63.8 | %49.9 · %48.8 / %44.9 / %6.3 (1098) · %0.0 · 37.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.2 · %2.1 / %69.5 / %28.3 (1228) · %0.0 · 36.0 | %25.3 · %24.7 / %68.0 / %7.3 (1533) · %0.0 · 45.2 | %60.9 · %60.3 / %37.9 / %1.8 (1916) · %0.0 · 17.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %25.1 | %29.8 | %24.4 |
| Darboğaz: Üçgen | %23.6 | %24.1 | %24.1 |
| Darboğaz: Kare | %24.3 | %24.4 | %26.9 |
| Darboğaz: Artı | %27.0 | %21.8 | %24.6 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %13.1 | %20.7 | %20.6 |
| Skorun elektrikten gelen payı | %1.1 | %35.6 | %34.0 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.01 / 0.04 | %0.01 / 0.05 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.1 | %13.9 | %13.6 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %13.9; deste r² = 0.00; şans r² = 0.00; beceri ×2.74.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %0.0, Uyumcu ↔ ana bot aynı tohum r² 0.04):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.7 | 10.7 | %6.2 | 4.3 | 2.0 | 66/91/63/— |
| Erken 11–25 | %100.0 | 82.7 | 19.3 | %10.0 | 6.9 | 4.6 | 64/76/69/— |
| Orta 26–50 | %100.0 | 115.6 | 27.5 | %11.4 | 7.5 | 5.2 | 61/83/63/— |
| Geç 51–80 | %100.0 | 144.9 | 34.8 | %12.1 | 7.9 | 5.0 | 55/71/69/— |
| Uzun 81+ | %100.0 | 166.6 | 40.9 | %14.1 | 11.0 | 4.2 | 36/39/59/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.4 / Üçgen %24.1 / Kare %26.9 / Artı %24.6 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.74 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.00 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %42.3 (ham: tamam %41.6, düşen %54.7, sonda açık %3.6; 14653 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %49.9 (ham: tamam %48.8, düşen %44.9, sonda açık %6.3; 1098 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %60.9 (ham: tamam %60.3, düşen %37.9, sonda açık %1.8; 1916 görev; ayrıca 661 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (31/7793) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.01 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.78 (383 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.20 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.26 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.6 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %54.8 (1288), Hat %70.7 (116) | ikisi de ≥ %35.0 | GEÇTİ |

## deste-dengesi-0

Deste dengesi kapalı (tipler yalnızca ağırlıkla).

Değişiklik: desteDengesi=0. Bot başına 400 oyun, tohum 1000–1399. Süre 82.3 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 26.0 (5.4) | 56.7 (22.4) | 64.0 (23.7) |
| Skor %10 / ortanca / %90 | 19 / 26 / 33 | 35 / 51 / 90 | 39 / 57 / 99 |
| Skor en düşük–en yüksek | 8–42 | 15–156 | 16–147 |
| Uzunluk ort. (%99 / en çok) | 52.6 (60 / 61) | 78.3 (95 / 95) | 85.5 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.4 | %14.0 · 16.7 | %29.0 · 9.5 |
| Kusursuz oranı | %0.0 | %17.4 | %16.2 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 13.6 / 13.5 | 13.9 / 21.6 |
| 10 karoda doğan görev | 1.35 | 1.40 | 1.49 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.0 · %2.4 / %53.4 / %44.2 (2207) · %3.8 · 12.1 | %36.7 · %33.0 / %51.7 / %15.3 (3599) · %0.8 · 11.6 | %44.5 · %41.7 / %50.2 / %8.1 (4139) · %1.3 · 9.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.7 / %20.0 / %79.3 (150) · %0.0 · 21.0 | %24.2 · %20.5 / %44.7 / %34.8 (264) · %0.0 · 22.8 | %53.7 · %48.3 / %38.8 / %12.9 (317) · %0.0 · 17.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.9 · %1.5 / %50.9 / %47.6 (475) · %0.0 · 13.3 | %22.5 · %20.0 / %56.9 / %23.1 (536) · %0.0 · 17.1 | %46.2 · %43.1 / %47.1 / %9.8 (645) · %0.0 · 12.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %24.2 | %23.7 | %25.1 |
| Darboğaz: Üçgen | %25.1 | %25.7 | %24.6 |
| Darboğaz: Kare | %26.5 | %25.5 | %26.0 |
| Darboğaz: Artı | %24.3 | %25.1 | %24.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %42.8 | %46.2 | %44.6 |
| Skorun elektrikten gelen payı | %0.8 | %23.4 | %24.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.04 / 0.03 | %0.11 / 0.09 |
| Hiçbir dönüşte konamayan sınır hücresi | %10.9 | %13.1 | %13.0 |
| Erken çöküş | %0.5 | %0.3 | %0.5 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %57.1; deste r² = 0.10; şans r² = 0.10; beceri ×2.46.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %6.0, Uyumcu ↔ ana bot aynı tohum r² 0.22):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 46.7 | 10.4 | %6.3 | 3.0 | 2.4 | 66/81/54/— |
| Erken 11–25 | %100.0 | 72.2 | 16.9 | %10.6 | 5.8 | 4.7 | 56/63/54/— |
| Orta 26–50 | %100.0 | 83.3 | 20.2 | %13.2 | 6.6 | 4.7 | 45/64/51/— |
| Geç 51–80 | %100.0 | 74.7 | 18.5 | %14.7 | 7.4 | 4.2 | 34/41/36/— |
| Uzun 81+ | %69.0 | 32.8 | 8.4 | %17.9 | 19.7 | 3.3 | 9/0/11/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.1 / Üçgen %24.6 / Kare %26.0 / Artı %24.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.46 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.10 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %44.5 (ham: tamam %41.7, düşen %50.2, sonda açık %8.1; 4139 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %53.7 (ham: tamam %48.3, düşen %38.8, sonda açık %12.9; 317 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %46.2 (ham: tamam %43.1, düşen %47.1, sonda açık %9.8; 645 görev; ayrıca 137 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %1.1 (23/2157) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.11 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.5 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.49 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.37 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %34.5 (1129), Hat %41.4 (87) | ikisi de ≥ %35.0 | UYARI |

## deste-dengesi-100

Deste dengesi tam.

Değişiklik: desteDengesi=100. Bot başına 400 oyun, tohum 1000–1399. Süre 80.6 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 31.6 (3.8) | 59.1 (18.3) | 72.6 (24.9) |
| Skor %10 / ortanca / %90 | 27 / 31 / 36 | 41 / 55 / 80 | 47 / 64 / 108 |
| Skor en düşük–en yüksek | 22–52 | 28–145 | 33–151 |
| Uzunluk ort. (%99 / en çok) | 52.6 (56 / 68) | 76.3 (95 / 95) | 85.3 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.4 | %7.0 · 18.7 | %29.3 · 9.7 |
| Kusursuz oranı | %0.0 | %16.0 | %15.4 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 12.2 / 12.4 | 13.2 / 22.2 |
| 10 karoda doğan görev | 1.34 | 1.39 | 1.48 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.6 · %2.1 / %53.9 / %44.0 (2195) · %0.0 · 16.5 | %35.3 · %31.3 / %50.7 / %18.0 (3465) · %0.3 · 12.9 | %46.6 · %43.7 / %48.3 / %8.0 (4085) · %1.0 · 10.4 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.6 · %1.3 / %23.4 / %75.3 (154) · %0.0 · 25.5 | %28.4 · %23.3 / %41.2 / %35.4 (257) · %0.0 · 21.7 | %49.3 · %44.8 / %42.9 / %12.3 (326) · %0.0 · 15.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.9 · %1.5 / %51.8 / %46.8 (477) · %0.0 · 20.1 | %20.5 · %18.7 / %57.9 / %23.4 (534) · %0.0 · 18.3 | %47.7 · %45.1 / %46.5 / %8.3 (636) · %0.0 · 12.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %25.3 | %25.7 | %26.3 |
| Darboğaz: Üçgen | %24.6 | %25.9 | %23.0 |
| Darboğaz: Kare | %24.7 | %23.3 | %23.8 |
| Darboğaz: Artı | %25.4 | %25.1 | %26.8 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %20.1 | %32.9 | %31.6 |
| Skorun elektrikten gelen payı | %0.8 | %18.2 | %22.9 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.02 / 0.01 | %0.13 / 0.10 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.3 | %13.0 | %12.8 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %21.9; deste r² = 0.04; şans r² = 0.04; beceri ×2.30.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %1.3, Uyumcu ↔ ana bot aynı tohum r² 0.14):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.0 | 10.5 | %6.3 | 4.9 | 1.9 | 65/71/63/— |
| Erken 11–25 | %100.0 | 72.4 | 17.2 | %11.0 | 7.0 | 4.6 | 59/57/59/— |
| Orta 26–50 | %100.0 | 83.9 | 20.3 | %13.1 | 7.4 | 4.8 | 51/59/44/— |
| Geç 51–80 | %100.0 | 75.9 | 18.7 | %14.2 | 8.0 | 4.4 | 35/40/39/— |
| Uzun 81+ | %66.8 | 32.9 | 8.4 | %17.2 | 21.6 | 2.9 | 7/0/14/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %26.3 / Üçgen %23.0 / Kare %23.8 / Artı %26.8 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.30 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %46.6 (ham: tamam %43.7, düşen %48.3, sonda açık %8.0; 4085 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %49.3 (ham: tamam %44.8, düşen %42.9, sonda açık %12.3; 326 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %47.7 (ham: tamam %45.1, düşen %46.5, sonda açık %8.3; 636 görev; ayrıca 141 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.8 (17/2217) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.13 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.48 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.34 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.8 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %35.2 (1097), Hat %39.6 (96) | ikisi de ≥ %35.0 | GEÇTİ |

## tek-tip-agir

Tek tipli karolar daha sık (kolay uyum, az karmaşa).

Değişiklik: tipSayisiAgirlik=10,65,17,6,2. Bot başına 400 oyun, tohum 1000–1399. Süre 81.9 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 28.4 (4.0) | 58.6 (22.9) | 68.1 (23.0) |
| Skor %10 / ortanca / %90 | 23 / 28 / 34 | 36 / 52 / 93 | 42 / 61 / 100 |
| Skor en düşük–en yüksek | 18–41 | 27–144 | 29–132 |
| Uzunluk ort. (%99 / en çok) | 52.7 (60 / 60) | 80.8 (95 / 95) | 87.7 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.3 | %20.3 · 14.2 | %42.8 · 7.3 |
| Kusursuz oranı | %0.1 | %18.4 | %17.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 14.8 / 15.4 | 15.3 / 23.7 |
| 10 karoda doğan görev | 1.33 | 1.37 | 1.46 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.4 · %2.7 / %50.5 / %46.8 (2169) · %0.0 · 13.4 | %43.0 · %38.9 / %46.5 / %14.5 (3552) · %1.0 · 12.2 | %50.4 · %47.8 / %45.0 / %7.3 (4109) · %1.0 · 10.2 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.7 / %19.6 / %79.7 (153) · %0.0 · 27.0 | %28.6 · %25.8 / %50.9 / %23.2 (271) · %0.0 · 20.8 | %47.2 · %44.3 / %46.3 / %9.4 (307) · %0.0 · 17.8 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.1 · %1.7 / %47.0 / %51.4 (479) · %0.0 · 18.8 | %15.3 · %13.9 / %62.4 / %23.8 (606) · %0.0 · 22.9 | %39.0 · %37.6 / %53.8 / %8.6 (710) · %0.0 · 15.8 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %22.0 | %23.1 | %21.6 |
| Darboğaz: Üçgen | %24.6 | %26.8 | %25.4 |
| Darboğaz: Kare | %24.5 | %23.5 | %26.6 |
| Darboğaz: Artı | %29.0 | %26.6 | %26.4 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %26.5 | %37.3 | %35.7 |
| Skorun elektrikten gelen payı | %0.4 | %18.2 | %22.8 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.03 / 0.02 | %0.01 / 0.01 |
| Hiçbir dönüşte konamayan sınır hücresi | %10.1 | %11.7 | %12.0 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %30.9; deste r² = 0.02; şans r² = 0.03; beceri ×2.40.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.8, Uyumcu ↔ ana bot aynı tohum r² 0.18):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.3 | 10.4 | %5.8 | 3.6 | 2.0 | 69/58/53/— |
| Erken 11–25 | %100.0 | 72.7 | 16.8 | %9.9 | 6.1 | 4.7 | 67/73/43/— |
| Orta 26–50 | %100.0 | 84.2 | 20.0 | %12.2 | 6.5 | 5.2 | 55/48/45/— |
| Geç 51–80 | %100.0 | 76.0 | 18.3 | %13.5 | 6.9 | 4.8 | 41/42/29/— |
| Uzun 81+ | %76.5 | 32.8 | 8.1 | %15.4 | 21.3 | 3.6 | 10/4/13/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %21.6 / Üçgen %25.4 / Kare %26.6 / Artı %26.4 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.40 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %50.4 (ham: tamam %47.8, düşen %45.0, sonda açık %7.3; 4109 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %47.2 (ham: tamam %44.3, düşen %46.3, sonda açık %9.4; 307 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %39.0 (ham: tamam %37.6, düşen %53.8, sonda açık %8.6; 710 görev; ayrıca 130 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.8 (19/2366) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.01 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.46 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.34 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %40.6 (1139), Hat %41.6 (89) | ikisi de ≥ %35.0 | GEÇTİ |

## cok-tip-agir

Çok tipli karolar daha sık (zor uyum).

Değişiklik: tipSayisiAgirlik=5,35,35,18,7. Bot başına 400 oyun, tohum 1000–1399. Süre 74.7 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 35.0 (3.9) | 67.3 (17.8) | 83.7 (28.1) |
| Skor %10 / ortanca / %90 | 30 / 35 / 40 | 49 / 65 / 86 | 55 / 76 / 130 |
| Skor en düşük–en yüksek | 21–47 | 33–153 | 39–169 |
| Uzunluk ort. (%99 / en çok) | 52.5 (60 / 60) | 72.9 (95 / 95) | 83.1 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.5 | %2.8 · 22.1 | %23.8 · 11.9 |
| Kusursuz oranı | %0.0 | %13.8 | %13.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 10.1 / 10.9 | 11.2 / 20.9 |
| 10 karoda doğan görev | 1.42 | 1.50 | 1.61 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.2 · %1.8 / %56.7 / %41.5 (2351) · %2.4 · 17.3 | %28.7 · %25.5 / %57.4 / %17.1 (3624) · %1.1 · 11.8 | %38.6 · %36.3 / %55.9 / %7.8 (4436) · %0.7 · 9.4 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.2 · %1.7 / %31.6 / %66.7 (177) · %0.0 · 29.0 | %28.6 · %24.7 / %42.2 / %33.1 (263) · %0.0 · 21.4 | %59.4 · %54.0 / %33.0 / %13.0 (315) · %0.0 · 14.5 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.7 · %1.3 / %53.2 / %45.5 (451) · %0.0 · 10.0 | %24.0 · %20.6 / %56.1 / %23.2 (499) · %0.0 · 14.4 | %55.7 · %53.2 / %40.8 / %6.0 (588) · %0.0 · 8.8 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %27.8 | %29.9 | %29.4 |
| Darboğaz: Üçgen | %24.7 | %21.5 | %21.5 |
| Darboğaz: Kare | %24.4 | %23.6 | %24.4 |
| Darboğaz: Artı | %23.1 | %25.0 | %24.8 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %23.6 | %31.8 | %29.9 |
| Skorun elektrikten gelen payı | %1.4 | %24.7 | %27.8 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.04 / 0.03 |
| Hiçbir dönüşte konamayan sınır hücresi | %14.0 | %15.1 | %15.4 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %26.6; deste r² = 0.02; şans r² = 0.02; beceri ×2.39.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %1.8, Uyumcu ↔ ana bot aynı tohum r² 0.11):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 45.1 | 10.6 | %8.5 | 5.6 | 1.9 | 57/80/64/— |
| Erken 11–25 | %100.0 | 69.2 | 17.2 | %13.3 | 8.4 | 4.4 | 51/80/57/— |
| Orta 26–50 | %100.0 | 80.6 | 20.5 | %15.5 | 9.2 | 4.5 | 40/60/60/— |
| Geç 51–80 | %100.0 | 72.1 | 18.9 | %17.4 | 9.8 | 4.0 | 27/46/52/— |
| Uzun 81+ | %61.5 | 32.1 | 8.6 | %19.5 | 26.2 | 2.8 | 6/0/8/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %29.4 / Üçgen %21.5 / Kare %24.4 / Artı %24.8 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.39 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %38.6 (ham: tamam %36.3, düşen %55.9, sonda açık %7.8; 4436 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %59.4 (ham: tamam %54.0, düşen %33.0, sonda açık %13.0; 315 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %55.7 (ham: tamam %53.2, düşen %40.8, sonda açık %6.0; 588 görev; ayrıca 169 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (12/2093) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.04 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.61 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.34 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %15.4 | ≤ %15.0 | UYARI |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %27.2 (1224), Hat %46.5 (71) | ikisi de ≥ %35.0 | UYARI |

## notr-az

Tamamen Nötr karo azaltıldı.

Değişiklik: tipSayisiAgirlik=4,52,30,11,3. Bot başına 400 oyun, tohum 1000–1399. Süre 79.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 33.1 (4.0) | 66.2 (22.4) | 78.9 (26.4) |
| Skor %10 / ortanca / %90 | 28 / 33 / 38 | 45 / 60 / 99 | 49 / 71 / 117 |
| Skor en düşük–en yüksek | 20–49 | 33–160 | 42–165 |
| Uzunluk ort. (%99 / en çok) | 52.6 (56 / 60) | 77.7 (95 / 95) | 85.8 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.4 | %11.8 · 17.3 | %34.3 · 9.2 |
| Kusursuz oranı | %0.0 | %15.6 | %14.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 12.2 / 14.3 | 12.8 / 23.4 |
| 10 karoda doğan görev | 1.40 | 1.48 | 1.56 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.1 · %2.5 / %53.2 / %44.4 (2276) · %1.8 · 16.4 | %37.2 · %33.4 / %52.1 / %14.5 (3724) · %1.2 · 12.4 | %44.5 · %42.3 / %51.1 / %6.6 (4354) · %0.8 · 10.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.6 / %21.4 / %76.9 (182) · %0.0 · 14.3 | %30.1 · %25.8 / %41.9 / %32.2 (298) · %0.0 · 24.0 | %59.2 · %54.4 / %35.8 / %9.9 (344) · %0.0 · 16.8 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.3 · %1.0 / %54.2 / %44.8 (493) · %0.0 · 7.2 | %20.5 · %18.4 / %57.9 / %23.6 (592) · %0.0 · 16.2 | %49.8 · %47.6 / %45.4 / %7.0 (657) · %0.0 · 11.7 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %27.0 | %26.1 | %30.1 |
| Darboğaz: Üçgen | %24.8 | %23.4 | %17.0 |
| Darboğaz: Kare | %23.7 | %25.1 | %26.0 |
| Darboğaz: Artı | %24.5 | %25.4 | %27.0 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.3 | %34.8 | %33.5 |
| Skorun elektrikten gelen payı | %1.3 | %21.1 | %25.2 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.08 / 0.06 | %0.09 / 0.07 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.7 | %13.9 | %13.4 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.4; deste r² = 0.03; şans r² = 0.03; beceri ×2.39.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %0.8, Uyumcu ↔ ana bot aynı tohum r² 0.10):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 46.5 | 10.5 | %6.9 | 4.7 | 2.1 | 67/90/56/— |
| Erken 11–25 | %100.0 | 71.3 | 17.1 | %11.7 | 7.2 | 4.6 | 55/73/55/— |
| Orta 26–50 | %100.0 | 82.9 | 20.4 | %13.6 | 8.2 | 4.8 | 47/67/52/— |
| Geç 51–80 | %100.0 | 74.6 | 18.6 | %15.0 | 8.5 | 4.5 | 34/45/47/— |
| Uzun 81+ | %70.5 | 32.4 | 8.2 | %17.2 | 24.1 | 3.3 | 9/4/16/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %30.1 / Üçgen %17.0 / Kare %26.0 / Artı %27.0 | her ihtiyaç %17.0–%33.0 | UYARI |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.39 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %44.5 (ham: tamam %42.3, düşen %51.1, sonda açık %6.6; 4354 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %59.2 (ham: tamam %54.4, düşen %35.8, sonda açık %9.9; 344 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %49.8 (ham: tamam %47.6, düşen %45.4, sonda açık %7.0; 657 görev; ayrıca 159 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (14/2343) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.09 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.56 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.34 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.4 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %33.7 (1230), Hat %44.6 (92) | ikisi de ≥ %35.0 | UYARI |

## simsek-az

Değişiklik: tipAgirlik=0,22,22,22,22,6,6. Bot başına 400 oyun, tohum 1000–1399. Süre 82.7 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 32.1 (4.1) | 56.8 (18.4) | 69.0 (23.1) |
| Skor %10 / ortanca / %90 | 28 / 32 / 37 | 40 / 53 / 77 | 45 / 60 / 103 |
| Skor en düşük–en yüksek | 21–44 | 30–160 | 28–133 |
| Uzunluk ort. (%99 / en çok) | 52.6 (57 / 60) | 76.6 (95 / 95) | 84.9 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.4 | %8.8 · 18.4 | %30.8 · 10.2 |
| Kusursuz oranı | %0.0 | %17.0 | %16.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 13.0 / 12.0 | 14.0 / 20.7 |
| 10 karoda doğan görev | 1.34 | 1.38 | 1.47 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.9 · %2.3 / %53.4 / %44.3 (2143) · %0.0 · 14.9 | %35.3 · %31.4 / %51.6 / %17.0 (3327) · %1.3 · 12.0 | %45.2 · %42.3 / %49.1 / %8.6 (3936) · %1.1 · 10.0 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.6 / %22.6 / %76.7 (159) · %0.0 · 21.0 | %26.2 · %21.5 / %41.5 / %37.1 (275) · %0.0 · 22.7 | %53.1 · %46.7 / %35.2 / %18.1 (315) · %0.0 · 18.1 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.7 · %1.4 / %51.0 / %47.7 (516) · %0.0 · 21.0 | %17.5 · %15.8 / %59.0 / %25.2 (634) · %0.0 · 18.1 | %37.5 · %35.2 / %54.4 / %10.3 (744) · %0.0 · 13.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %25.0 | %23.9 | %25.3 |
| Darboğaz: Üçgen | %23.0 | %26.1 | %24.5 |
| Darboğaz: Kare | %26.1 | %26.0 | %25.5 |
| Darboğaz: Artı | %25.9 | %24.0 | %24.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.1 | %32.8 | %30.8 |
| Skorun elektrikten gelen payı | %0.3 | %12.7 | %17.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.01 / 0.01 | %0.09 / 0.07 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.1 | %12.7 | %13.1 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %27.8; deste r² = 0.01; şans r² = 0.02; beceri ×2.15.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.3, Uyumcu ↔ ana bot aynı tohum r² 0.16):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 46.9 | 10.5 | %6.4 | 4.4 | 2.0 | 66/77/43/— |
| Erken 11–25 | %100.0 | 72.1 | 17.1 | %11.2 | 6.7 | 4.5 | 58/65/41/— |
| Orta 26–50 | %100.0 | 83.8 | 20.4 | %13.3 | 7.3 | 4.6 | 47/60/43/— |
| Geç 51–80 | %100.0 | 74.5 | 18.5 | %14.7 | 7.5 | 4.3 | 34/40/30/— |
| Uzun 81+ | %67.3 | 33.2 | 8.4 | %16.7 | 21.5 | 3.4 | 10/0/11/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.3 / Üçgen %24.5 / Kare %25.5 / Artı %24.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.15 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %45.2 (ham: tamam %42.3, düşen %49.1, sonda açık %8.6; 3936 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %53.1 (ham: tamam %46.7, düşen %35.2, sonda açık %18.1; 315 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %37.5 (ham: tamam %35.2, düşen %54.4, sonda açık %10.3; 744 görev; ayrıca 92 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.9 (19/2073) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.09 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.47 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.33 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.1 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %33.9 (1063), Hat %40.0 (80) | ikisi de ≥ %35.0 | UYARI |

## simsek-cok

Değişiklik: tipAgirlik=0,19,19,19,19,18,6. Bot başına 400 oyun, tohum 1000–1399. Süre 82.9 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 28.2 (4.3) | 63.2 (23.1) | 72.9 (25.7) |
| Skor %10 / ortanca / %90 | 23 / 28 / 33 | 41 / 57 / 96 | 46 / 65 / 112 |
| Skor en düşük–en yüksek | 16–44 | 25–142 | 33–163 |
| Uzunluk ort. (%99 / en çok) | 52.7 (60 / 60) | 77.2 (95 / 95) | 85.1 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.4 | %10.8 · 17.8 | %28.5 · 9.9 |
| Kusursuz oranı | %0.0 | %16.1 | %15.3 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 12.4 / 13.4 | 13.0 / 22.1 |
| 10 karoda doğan görev | 1.35 | 1.41 | 1.49 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.0 · %2.4 / %54.1 / %43.5 (2271) · %1.9 · 12.0 | %36.1 · %32.4 / %51.9 / %15.8 (3687) · %0.5 · 11.9 | %45.0 · %42.2 / %50.1 / %7.7 (4268) · %0.5 · 10.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.6 · %1.3 / %21.0 / %77.7 (157) · %0.0 · 25.5 | %21.4 · %17.6 / %44.1 / %38.2 (272) · %0.0 · 25.2 | %53.7 · %47.0 / %36.3 / %16.8 (328) · %0.0 · 17.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.2 · %1.7 / %50.6 / %47.7 (409) · %0.0 · 15.1 | %25.7 · %23.9 / %57.4 / %18.6 (397) · %0.0 · 14.9 | %56.6 · %53.2 / %38.4 / %8.5 (485) · %0.0 · 11.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %26.5 | %26.3 | %27.0 |
| Darboğaz: Üçgen | %22.3 | %25.1 | %26.3 |
| Darboğaz: Kare | %27.6 | %23.5 | %23.8 |
| Darboğaz: Artı | %23.7 | %25.1 | %23.0 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %26.5 | %33.5 | %34.0 |
| Skorun elektrikten gelen payı | %2.2 | %30.4 | %32.1 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.03 / 0.02 | %0.05 / 0.04 |
| Hiçbir dönüşte konamayan sınır hücresi | %10.9 | %13.4 | %12.7 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %29.7; deste r² = 0.02; şans r² = 0.03; beceri ×2.58.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.0, Uyumcu ↔ ana bot aynı tohum r² 0.19):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.0 | 10.5 | %6.2 | 4.0 | 2.1 | 65/78/66/— |
| Erken 11–25 | %100.0 | 72.2 | 17.0 | %10.6 | 7.0 | 4.5 | 57/59/67/— |
| Orta 26–50 | %100.0 | 84.7 | 20.4 | %12.7 | 7.8 | 4.7 | 48/68/60/— |
| Geç 51–80 | %100.0 | 75.0 | 18.5 | %14.6 | 8.3 | 4.4 | 34/40/45/— |
| Uzun 81+ | %69.5 | 33.5 | 8.4 | %16.6 | 21.7 | 3.2 | 9/0/9/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %27.0 / Üçgen %26.3 / Kare %23.8 / Artı %23.0 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.58 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %45.0 (ham: tamam %42.2, düşen %50.1, sonda açık %7.7; 4268 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %53.7 (ham: tamam %47.0, düşen %36.3, sonda açık %16.8; 328 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %56.6 (ham: tamam %53.2, düşen %38.4, sonda açık %8.5; 485 görev; ayrıca 176 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (9/2214) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.05 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.49 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.35 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.7 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %33.6 (1191), Hat %40.0 (85) | ikisi de ≥ %35.0 | UYARI |

## hat-yok

Değişiklik: tipAgirlik=0,21,21,21,21,10,0. Bot başına 400 oyun, tohum 1000–1399. Süre 93.6 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 32.9 (4.1) | 78.3 (29.3) | 89.6 (28.4) |
| Skor %10 / ortanca / %90 | 28 / 33 / 38 | 48 / 70 / 126 | 56 / 84 / 130 |
| Skor en düşük–en yüksek | 19–50 | 35–183 | 35–168 |
| Uzunluk ort. (%99 / en çok) | 52.5 (56 / 64) | 81.4 (95 / 95) | 88.9 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.5 | %22.0 · 13.6 | %45.0 · 6.1 |
| Kusursuz oranı | %0.0 | %18.7 | %17.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 15.2 / 15.4 | 15.2 / 25.5 |
| 10 karoda doğan görev | 1.35 | 1.42 | 1.52 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.5 · %2.0 / %51.7 / %46.4 (2342) · %2.2 · 16.5 | %38.2 · %34.9 / %52.8 / %12.2 (4045) · %1.0 · 12.2 | %48.9 · %46.7 / %47.8 / %5.5 (4713) · %1.3 · 9.8 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.6 / %49.2 / %50.2 (500) · %0.0 · 20.3 | %25.0 · %22.8 / %57.5 / %19.7 (569) · %0.0 · 16.1 | %52.3 · %50.2 / %44.3 / %5.5 (687) · %0.0 · 11.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %24.3 | %26.6 | %25.0 |
| Darboğaz: Üçgen | %24.6 | %23.0 | %24.0 |
| Darboğaz: Kare | %26.7 | %24.6 | %25.8 |
| Darboğaz: Artı | %24.4 | %25.8 | %25.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %25.0 | %34.0 | %32.4 |
| Skorun elektrikten gelen payı | %1.1 | %28.4 | %31.1 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %0.0 | %0.0 | %0.0 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.7; deste r² = 0.03; şans r² = 0.03; beceri ×2.72.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.8, Uyumcu ↔ ana bot aynı tohum r² 0.11):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 52.1 | 10.4 | %0.0 | 4.7 | 2.4 | 71/—/62/— |
| Erken 11–25 | %100.0 | 82.6 | 16.5 | %0.0 | 7.7 | 5.2 | 64/—/63/— |
| Orta 26–50 | %100.0 | 97.8 | 19.6 | %0.0 | 8.5 | 5.4 | 54/—/62/— |
| Geç 51–80 | %100.0 | 87.8 | 17.6 | %0.0 | 8.7 | 4.7 | 38/—/41/— |
| Uzun 81+ | %84.3 | 40.5 | 8.1 | %0.0 | 27.2 | 3.3 | 9/—/15/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.0 / Üçgen %24.0 / Kare %25.8 / Artı %25.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.72 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %48.9 (ham: tamam %46.7, düşen %47.8, sonda açık %5.5; 4713 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D4.3 Enerji görevi başarısı (Planlayici) | %52.3 (ham: tamam %50.2, düşen %44.3, sonda açık %5.5; 687 görev; ayrıca 189 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %1.1 (29/2548) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.52 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.32 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %0.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %38.5 (1382), Hat %0.0 (0) | ikisi de ≥ %35.0 | GEÇTİ |

## hat-az

Değişiklik: tipAgirlik=0,21,21,21,21,10,3. Bot başına 400 oyun, tohum 1000–1399. Süre 87.4 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 31.6 (4.2) | 65.7 (24.2) | 78.0 (26.4) |
| Skor %10 / ortanca / %90 | 26 / 31 / 37 | 43 / 61 / 103 | 48 / 70 / 115 |
| Skor en düşük–en yüksek | 20–46 | 32–154 | 32–153 |
| Uzunluk ort. (%99 / en çok) | 52.6 (60 / 61) | 77.5 (95 / 95) | 86.2 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.4 | %13.8 · 17.5 | %37.5 · 8.8 |
| Kusursuz oranı | %0.0 | %17.3 | %16.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 13.4 / 12.8 | 13.8 / 23.3 |
| 10 karoda doğan görev | 1.35 | 1.40 | 1.49 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.8 · %2.2 / %53.1 / %44.7 (2267) · %2.0 · 15.7 | %35.3 · %31.5 / %52.5 / %15.9 (3677) · %0.9 · 11.8 | %47.6 · %45.1 / %47.6 / %7.2 (4328) · %0.9 · 9.9 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %29.3 / %70.7 (92) · %0.0 · 0.0 | %13.6 · %10.7 / %42.9 / %46.4 (140) · %0.0 · 22.2 | %36.4 · %34.0 / %51.2 / %14.8 (162) · %0.0 · 22.6 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.1 · %0.8 / %49.1 / %50.1 (483) · %0.0 · 9.3 | %21.9 · %19.6 / %55.9 / %24.6 (537) · %0.0 · 21.3 | %51.8 · %49.1 / %43.7 / %7.1 (647) · %0.0 · 12.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %24.7 | %29.1 | %26.9 |
| Darboğaz: Üçgen | %25.0 | %24.0 | %22.3 |
| Darboğaz: Kare | %24.7 | %22.6 | %25.6 |
| Darboğaz: Artı | %25.7 | %24.3 | %25.2 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %25.0 | %34.9 | %33.7 |
| Skorun elektrikten gelen payı | %0.7 | %22.7 | %26.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.02 / 0.01 | %0.04 / 0.03 |
| Hiçbir dönüşte konamayan sınır hücresi | %6.6 | %9.2 | %9.2 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.6; deste r² = 0.01; şans r² = 0.01; beceri ×2.47.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.0, Uyumcu ↔ ana bot aynı tohum r² 0.15):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 49.2 | 10.5 | %3.7 | 4.5 | 2.2 | 66/68/62/— |
| Erken 11–25 | %100.0 | 76.2 | 16.9 | %7.5 | 7.2 | 4.8 | 60/33/60/— |
| Orta 26–50 | %100.0 | 88.9 | 20.2 | %9.5 | 7.7 | 4.8 | 53/45/54/— |
| Geç 51–80 | %100.0 | 80.8 | 18.5 | %10.5 | 8.2 | 4.6 | 36/20/42/— |
| Uzun 81+ | %72.0 | 35.2 | 8.2 | %12.6 | 24.4 | 3.5 | 13/—/30/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %26.9 / Üçgen %22.3 / Kare %25.6 / Artı %25.2 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.47 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.01 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %47.6 (ham: tamam %45.1, düşen %47.6, sonda açık %7.2; 4328 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %36.4 (ham: tamam %34.0, düşen %51.2, sonda açık %14.8; 162 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %51.8 (ham: tamam %49.1, düşen %43.7, sonda açık %7.1; 647 görev; ayrıca 152 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.8 (18/2327) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.04 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.49 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.34 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %9.2 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %36.1 (1230), Hat %19.5 (41) | ikisi de ≥ %35.0 | KALDI |

## hat-cok

Değişiklik: tipAgirlik=0,20,20,20,20,10,12. Bot başına 400 oyun, tohum 1000–1399. Süre 71.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 28.2 (3.7) | 53.0 (17.0) | 65.0 (22.5) |
| Skor %10 / ortanca / %90 | 24 / 28 / 33 | 36 / 50 / 71 | 42 / 57 / 97 |
| Skor en düşük–en yüksek | 17–40 | 27–142 | 28–139 |
| Uzunluk ort. (%99 / en çok) | 52.7 (57 / 64) | 76.3 (95 / 95) | 84.8 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.3 | %8.3 · 18.7 | %32.5 · 10.2 |
| Kusursuz oranı | %0.1 | %16.1 | %15.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 12.3 / 12.4 | 13.5 / 21.4 |
| 10 karoda doğan görev | 1.35 | 1.40 | 1.47 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.5 · %2.0 / %56.3 / %41.6 (2068) · %0.0 · 11.5 | %33.2 · %29.5 / %53.2 / %17.3 (3220) · %0.8 · 12.5 | %41.9 · %39.4 / %52.3 / %8.3 (3765) · %0.7 · 10.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %5.1 · %3.7 / %24.4 / %71.9 (356) · %0.0 · 27.1 | %44.1 · %38.3 / %36.8 / %24.9 (538) · %0.0 · 18.0 | %69.4 · %65.0 / %27.6 / %7.4 (605) · %0.0 · 11.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.0 · %2.4 / %56.1 / %41.5 (412) · %0.0 · 14.0 | %17.7 · %15.9 / %57.1 / %27.0 (508) · %0.0 · 17.3 | %45.8 · %43.1 / %48.2 / %8.7 (606) · %0.0 · 12.8 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %28.3 | %24.5 | %23.9 |
| Darboğaz: Üçgen | %21.8 | %22.8 | %26.5 |
| Darboğaz: Kare | %24.8 | %23.6 | %24.9 |
| Darboğaz: Artı | %25.1 | %29.1 | %24.8 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %25.9 | %35.9 | %34.1 |
| Skorun elektrikten gelen payı | %0.7 | %17.5 | %22.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.01 / 0.01 | %0.12 / 0.09 |
| Hiçbir dönüşte konamayan sınır hücresi | %17.5 | %17.0 | %16.8 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %30.2; deste r² = 0.02; şans r² = 0.02; beceri ×2.30.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.5, Uyumcu ↔ ana bot aynı tohum r² 0.13):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 43.4 | 10.5 | %9.5 | 3.8 | 2.0 | 64/90/57/— |
| Erken 11–25 | %100.0 | 66.5 | 17.3 | %14.6 | 6.0 | 4.4 | 53/77/50/— |
| Orta 26–50 | %100.0 | 76.2 | 20.5 | %16.9 | 6.8 | 4.8 | 41/77/49/— |
| Geç 51–80 | %100.0 | 68.0 | 18.7 | %18.9 | 7.2 | 4.3 | 33/59/40/— |
| Uzun 81+ | %66.0 | 29.8 | 8.2 | %20.3 | 20.6 | 3.3 | 7/6/10/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.9 / Üçgen %26.5 / Kare %24.9 / Artı %24.8 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.30 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %41.9 (ham: tamam %39.4, düşen %52.3, sonda açık %8.3; 3765 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %69.4 (ham: tamam %65.0, düşen %27.6, sonda açık %7.4; 605 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %45.8 (ham: tamam %43.1, düşen %48.2, sonda açık %8.7; 606 görev; ayrıca 102 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (11/2138) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.12 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.47 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.35 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %16.8 | ≤ %15.0 | UYARI |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %33.0 (1040), Hat %58.8 (160) | ikisi de ≥ %35.0 | UYARI |

## hat-kenar-1-2

Değişiklik: hatKenarEnCok=2. Bot başına 400 oyun, tohum 1000–1399. Süre 79.7 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.9 (4.0) | 60.2 (20.8) | 72.6 (24.6) |
| Skor %10 / ortanca / %90 | 26 / 31 / 36 | 42 / 55 / 87 | 47 / 64 / 108 |
| Skor en düşük–en yüksek | 20–42 | 29–153 | 33–163 |
| Uzunluk ort. (%99 / en çok) | 52.7 (60 / 60) | 77.0 (95 / 95) | 85.5 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.3 | %9.0 · 18.0 | %30.5 · 9.5 |
| Kusursuz oranı | %0.0 | %17.1 | %16.1 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 13.1 / 12.3 | 13.8 / 22.0 |
| 10 karoda doğan görev | 1.35 | 1.40 | 1.49 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.1 · %2.4 / %54.0 / %43.5 (2207) · %1.9 · 15.0 | %35.6 · %31.4 / %51.8 / %16.8 (3503) · %0.5 · 12.1 | %45.7 · %43.0 / %48.8 / %8.2 (4117) · %1.0 · 10.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.8 / %28.7 / %69.5 (164) · %0.0 · 22.0 | %14.1 · %12.1 / %57.0 / %30.9 (272) · %0.0 · 23.0 | %40.5 · %37.3 / %49.4 / %13.4 (322) · %0.0 · 19.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.8 · %1.5 / %49.3 / %49.3 (473) · %0.0 · 11.4 | %19.3 · %17.3 / %55.9 / %26.8 (544) · %0.0 · 16.5 | %49.8 · %47.4 / %45.1 / %7.5 (652) · %0.0 · 13.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %25.0 | %28.5 | %24.8 |
| Darboğaz: Üçgen | %25.9 | %23.8 | %22.9 |
| Darboğaz: Kare | %21.6 | %21.5 | %27.5 |
| Darboğaz: Artı | %27.5 | %26.3 | %24.9 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.6 | %35.2 | %33.1 |
| Skorun elektrikten gelen payı | %0.9 | %19.7 | %24.1 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %8.2 | %9.9 | %9.5 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.5; deste r² = 0.01; şans r² = 0.01; beceri ×2.35.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %1.5, Uyumcu ↔ ana bot aynı tohum r² 0.13):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 48.0 | 10.5 | %4.7 | 4.3 | 2.1 | 66/68/64/— |
| Erken 11–25 | %100.0 | 74.0 | 16.9 | %8.3 | 6.9 | 4.6 | 56/55/61/— |
| Orta 26–50 | %100.0 | 86.8 | 20.1 | %9.5 | 7.5 | 4.7 | 49/49/52/— |
| Geç 51–80 | %100.0 | 78.0 | 18.4 | %10.7 | 8.0 | 4.5 | 34/23/37/— |
| Uzun 81+ | %69.0 | 34.5 | 8.3 | %12.9 | 22.2 | 3.3 | 12/0/17/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.8 / Üçgen %22.9 / Kare %27.5 / Artı %24.9 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.35 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.01 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %45.7 (ham: tamam %43.0, düşen %48.8, sonda açık %8.2; 4117 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %40.5 (ham: tamam %37.3, düşen %49.4, sonda açık %13.4; 322 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %49.8 (ham: tamam %47.4, düşen %45.1, sonda açık %7.5; 652 görev; ayrıca 131 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.8 (18/2198) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.49 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.34 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %9.5 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %34.1 (1147), Hat %23.4 (94) | ikisi de ≥ %35.0 | KALDI |

## hat-kenar-2-4

Değişiklik: hatKenarEnAz=2, hatKenarEnCok=4. Bot başına 400 oyun, tohum 1000–1399. Süre 75.3 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.1) | 59.5 (21.7) | 69.0 (24.0) |
| Skor %10 / ortanca / %90 | 25 / 30 / 36 | 40 / 54 / 84 | 45 / 61 / 103 |
| Skor en düşük–en yüksek | 19–45 | 28–169 | 32–153 |
| Uzunluk ort. (%99 / en çok) | 52.6 (60 / 64) | 76.6 (95 / 95) | 84.2 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.4 | %10.0 · 18.4 | %27.5 · 10.8 |
| Kusursuz oranı | %0.0 | %15.8 | %15.1 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 12.1 / 13.1 | 12.7 / 21.4 |
| 10 karoda doğan görev | 1.35 | 1.39 | 1.48 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.9 / %56.0 / %42.2 (2204) · %2.4 · 11.9 | %35.8 · %32.3 / %51.8 / %15.9 (3435) · %0.9 · 12.1 | %44.4 · %41.3 / %49.3 / %9.4 (4028) · %1.0 · 10.1 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %7.6 · %6.1 / %16.6 / %77.3 (163) · %0.0 · 19.1 | %48.9 · %39.8 / %21.9 / %38.4 (279) · %0.0 · 20.3 | %73.5 · %61.9 / %17.9 / %20.1 (318) · %0.0 · 16.8 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.3 · %1.1 / %54.0 / %45.0 (476) · %0.0 · 14.8 | %18.5 · %16.7 / %57.6 / %25.7 (545) · %0.0 · 19.3 | %46.5 · %43.3 / %46.9 / %9.8 (646) · %0.0 · 12.8 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %27.6 | %24.6 | %21.8 |
| Darboğaz: Üçgen | %25.6 | %24.6 | %24.6 |
| Darboğaz: Kare | %23.3 | %27.3 | %27.8 |
| Darboğaz: Artı | %23.6 | %23.5 | %25.9 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.7 | %35.0 | %33.4 |
| Skorun elektrikten gelen payı | %0.7 | %19.9 | %22.8 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.07 / 0.05 | %0.08 / 0.06 |
| Hiçbir dönüşte konamayan sınır hücresi | %15.7 | %17.7 | %17.8 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.5; deste r² = 0.03; şans r² = 0.05; beceri ×2.27.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.8, Uyumcu ↔ ana bot aynı tohum r² 0.16):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 45.0 | 10.6 | %9.5 | 4.2 | 1.9 | 63/88/53/— |
| Erken 11–25 | %100.0 | 68.3 | 17.2 | %15.7 | 6.7 | 4.4 | 56/91/53/— |
| Orta 26–50 | %100.0 | 79.2 | 20.5 | %18.1 | 7.5 | 4.7 | 47/78/50/— |
| Geç 51–80 | %100.0 | 71.2 | 18.8 | %19.9 | 7.7 | 4.3 | 33/66/39/— |
| Uzun 81+ | %65.0 | 31.4 | 8.4 | %21.8 | 21.3 | 3.2 | 6/—/18/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %21.8 / Üçgen %24.6 / Kare %27.8 / Artı %25.9 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.27 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %44.4 (ham: tamam %41.3, düşen %49.3, sonda açık %9.4; 4028 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %73.5 (ham: tamam %61.9, düşen %17.9, sonda açık %20.1; 318 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %46.5 (ham: tamam %43.3, düşen %46.9, sonda açık %9.8; 646 görev; ayrıca 122 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.8 (17/2141) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.08 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.48 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.35 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %17.8 | ≤ %15.0 | UYARI |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %33.1 (1065), Hat %66.2 (68) | ikisi de ≥ %35.0 | UYARI |

## bolunme-0

Değişiklik: bolunme=0. Bot başına 400 oyun, tohum 1000–1399. Süre 78.9 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.5 (4.2) | 60.8 (21.7) | 72.5 (26.1) |
| Skor %10 / ortanca / %90 | 25 / 31 / 36 | 41 / 55 / 91 | 44 / 63 / 111 |
| Skor en düşük–en yüksek | 20–43 | 29–160 | 34–157 |
| Uzunluk ort. (%99 / en çok) | 52.7 (60 / 61) | 77.4 (95 / 95) | 85.2 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.3 | %11.3 · 17.6 | %32.3 · 9.8 |
| Kusursuz oranı | %0.1 | %16.9 | %16.1 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 13.1 / 13.1 | 13.7 / 21.8 |
| 10 karoda doğan görev | 1.34 | 1.40 | 1.49 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.4 · %2.7 / %52.8 / %44.5 (2169) · %1.7 · 14.4 | %36.6 · %32.6 / %50.8 / %16.6 (3498) · %0.7 · 12.1 | %45.0 · %42.0 / %49.0 / %8.9 (4129) · %1.1 · 10.1 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.9 · %2.2 / %22.4 / %75.4 (183) · %0.0 · 23.8 | %31.1 · %27.1 / %41.0 / %31.9 (273) · %0.0 · 24.0 | %51.0 · %46.7 / %41.5 / %11.8 (323) · %0.0 · 15.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.1 · %1.7 / %48.9 / %49.5 (483) · %0.0 · 15.0 | %19.2 · %17.2 / %59.9 / %22.9 (551) · %0.0 · 18.0 | %47.2 · %45.5 / %47.6 / %6.9 (638) · %0.0 · 13.0 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %25.5 | %24.4 | %22.5 |
| Darboğaz: Üçgen | %26.9 | %23.8 | %25.3 |
| Darboğaz: Kare | %21.2 | %26.9 | %29.1 |
| Darboğaz: Artı | %26.4 | %25.0 | %23.1 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %25.8 | %35.7 | %33.0 |
| Skorun elektrikten gelen payı | %0.8 | %20.3 | %24.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.10 / 0.07 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.6 | %13.0 | %13.3 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %29.7; deste r² = 0.05; şans r² = 0.06; beceri ×2.38.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.8, Uyumcu ↔ ana bot aynı tohum r² 0.15):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 46.8 | 10.5 | %6.3 | 4.2 | 2.0 | 68/70/60/— |
| Erken 11–25 | %100.0 | 71.4 | 17.0 | %11.4 | 6.9 | 4.6 | 53/68/60/— |
| Orta 26–50 | %100.0 | 83.5 | 20.3 | %13.3 | 7.5 | 4.9 | 51/57/50/— |
| Geç 51–80 | %100.0 | 75.0 | 18.6 | %15.0 | 7.9 | 4.3 | 32/34/37/— |
| Uzun 81+ | %67.3 | 32.7 | 8.3 | %17.6 | 22.8 | 3.2 | 8/8/5/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %22.5 / Üçgen %25.3 / Kare %29.1 / Artı %23.1 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.38 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.06 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %45.0 (ham: tamam %42.0, düşen %49.0, sonda açık %8.9; 4129 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %51.0 (ham: tamam %46.7, düşen %41.5, sonda açık %11.8; 323 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %47.2 (ham: tamam %45.5, düşen %47.6, sonda açık %6.9; 638 görev; ayrıca 147 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.9 (19/2177) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.10 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.49 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.36 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.3 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %32.2 (1106), Hat %33.8 (74) | ikisi de ≥ %35.0 | UYARI |

## bolunme-30

Değişiklik: bolunme=30. Bot başına 400 oyun, tohum 1000–1399. Süre 81.0 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.1 (3.8) | 56.8 (19.1) | 67.3 (24.0) |
| Skor %10 / ortanca / %90 | 25 / 30 / 35 | 39 / 52 / 79 | 44 / 59 / 105 |
| Skor en düşük–en yüksek | 20–44 | 27–144 | 32–141 |
| Uzunluk ort. (%99 / en çok) | 52.4 (56 / 60) | 74.7 (95 / 95) | 83.5 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.6 | %8.0 · 20.3 | %25.0 · 11.5 |
| Kusursuz oranı | %0.0 | %15.7 | %15.4 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.4 | 11.7 / 11.5 | 12.9 / 20.4 |
| 10 karoda doğan görev | 1.36 | 1.39 | 1.49 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.1 · %1.7 / %55.7 / %42.7 (2208) · %0.0 · 12.9 | %33.8 · %29.6 / %52.7 / %17.6 (3366) · %0.8 · 12.1 | %43.4 · %40.4 / %50.3 / %9.3 (4022) · %0.5 · 10.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.6 · %1.1 / %16.7 / %82.2 (174) · %0.0 · 24.0 | %27.8 · %24.1 / %41.2 / %34.6 (257) · %0.0 · 24.8 | %52.3 · %47.5 / %38.9 / %13.7 (314) · %0.0 · 18.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.6 / %51.0 / %48.4 (471) · %0.0 · 14.7 | %18.6 · %16.5 / %58.7 / %24.8 (545) · %0.0 · 21.5 | %45.4 · %42.5 / %48.3 / %9.2 (633) · %0.0 · 12.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %27.7 | %25.0 | %27.3 |
| Darboğaz: Üçgen | %24.2 | %23.5 | %24.3 |
| Darboğaz: Kare | %24.6 | %22.5 | %23.0 |
| Darboğaz: Artı | %23.5 | %29.0 | %25.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %25.6 | %35.4 | %33.7 |
| Skorun elektrikten gelen payı | %0.8 | %18.8 | %21.1 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.03 / 0.02 | %0.03 / 0.02 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.2 | %13.4 | %12.8 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %29.4; deste r² = 0.09; şans r² = 0.10; beceri ×2.24.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %1.5, Uyumcu ↔ ana bot aynı tohum r² 0.15):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.6 | %6.5 | 4.3 | 1.9 | 62/71/55/— |
| Erken 11–25 | %100.0 | 72.9 | 17.3 | %11.3 | 6.6 | 4.3 | 53/63/55/— |
| Orta 26–50 | %100.0 | 84.5 | 20.4 | %12.8 | 7.4 | 4.6 | 47/62/48/— |
| Geç 51–80 | %100.0 | 75.8 | 18.7 | %14.4 | 7.7 | 4.2 | 32/39/37/— |
| Uzun 81+ | %62.5 | 33.7 | 8.5 | %16.2 | 21.4 | 3.2 | 8/4/8/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %27.3 / Üçgen %24.3 / Kare %23.0 / Artı %25.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.24 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.10 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %43.4 (ham: tamam %40.4, düşen %50.3, sonda açık %9.3; 4022 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %52.3 (ham: tamam %47.5, düşen %38.9, sonda açık %13.7; 314 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %45.4 (ham: tamam %42.5, düşen %48.3, sonda açık %9.2; 633 görev; ayrıca 117 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (8/2041) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.03 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.49 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.36 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.8 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %31.8 (1080), Hat %39.0 (77) | ikisi de ≥ %35.0 | UYARI |

## gorev-10

Değişiklik: gorevOlasilik=10. Bot başına 400 oyun, tohum 1000–1399. Süre 74.6 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.4 (4.0) | 50.0 (13.1) | 53.9 (15.2) |
| Skor %10 / ortanca / %90 | 25 / 30 / 36 | 36 / 48 / 63 | 38 / 51 / 71 |
| Skor en düşük–en yüksek | 18–43 | 28–133 | 28–130 |
| Uzunluk ort. (%99 / en çok) | 52.4 (56 / 60) | 69.2 (95 / 95) | 74.0 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.6 | %1.8 · 25.8 | %4.0 · 21.0 |
| Kusursuz oranı | %0.0 | %16.0 | %16.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.4 | 11.1 / 6.1 | 11.8 / 10.3 |
| 10 karoda doğan görev | 0.78 | 0.79 | 0.82 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.3 · %2.6 / %51.9 / %45.5 (1240) · %6.3 · 10.9 | %36.6 · %31.4 / %48.7 / %19.9 (1748) · %0.5 · 11.9 | %47.3 · %41.6 / %43.3 / %15.1 (1951) · %1.4 · 9.4 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.3 · %1.0 / %20.8 / %78.2 (101) · %0.0 · 21.0 | %16.7 · %13.3 / %42.0 / %44.8 (143) · %0.0 · 20.0 | %53.3 · %46.2 / %32.9 / %20.9 (158) · %0.0 · 16.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.0 · %0.7 / %46.7 / %52.6 (285) · %0.0 · 4.0 | %17.7 · %14.9 / %52.2 / %32.9 (295) · %0.0 · 19.3 | %49.3 · %45.3 / %42.8 / %11.9 (320) · %0.0 · 12.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %25.8 | %28.0 | %24.8 |
| Darboğaz: Üçgen | %22.8 | %23.3 | %25.1 |
| Darboğaz: Kare | %23.4 | %22.0 | %25.1 |
| Darboğaz: Artı | %28.1 | %26.8 | %25.0 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.9 | %37.1 | %34.8 |
| Skorun elektrikten gelen payı | %0.7 | %16.4 | %15.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.0 | %12.7 | %12.6 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.05; şans r² = 0.07; beceri ×1.77.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %0.8, Uyumcu ↔ ana bot aynı tohum r² 0.26):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 1.3 | 65/70/60/— |
| Erken 11–25 | %100.0 | 72.2 | 17.0 | %10.9 | 6.9 | 3.1 | 53/74/50/— |
| Orta 26–50 | %100.0 | 83.3 | 20.2 | %13.2 | 7.4 | 3.5 | 46/55/48/— |
| Geç 51–80 | %100.0 | 76.7 | 18.9 | %14.5 | 8.0 | 3.2 | 35/31/40/— |
| Uzun 81+ | %24.5 | 38.2 | 9.5 | %15.4 | 16.3 | 2.3 | 5/—/—/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.8 / Üçgen %25.1 / Kare %25.1 / Artı %25.0 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.77 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.07 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %47.3 (ham: tamam %41.6, düşen %43.3, sonda açık %15.1; 1951 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %53.3 (ham: tamam %46.2, düşen %32.9, sonda açık %20.9; 158 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %49.3 (ham: tamam %45.3, düşen %42.8, sonda açık %11.9; 320 görev; ayrıca 60 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %1.1 (11/1030) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 0.82 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.28 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.6 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %34.5 (394), Hat %31.3 (32) | ikisi de ≥ %35.0 | UYARI |

## gorev-15

Değişiklik: gorevOlasilik=15. Bot başına 400 oyun, tohum 1000–1399. Süre 79.3 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.5 (4.0) | 54.1 (16.7) | 62.7 (21.9) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 38 / 51 / 71 | 42 / 56 / 100 |
| Skor en düşük–en yüksek | 18–43 | 29–159 | 30–147 |
| Uzunluk ort. (%99 / en çok) | 52.5 (56 / 60) | 73.0 (95 / 95) | 80.3 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.5 | %4.3 · 22.0 | %13.5 · 14.7 |
| Kusursuz oranı | %0.0 | %16.3 | %15.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 11.9 / 9.4 | 12.7 / 16.3 |
| 10 karoda doğan görev | 1.07 | 1.11 | 1.17 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.1 · %2.4 / %52.8 / %44.7 (1730) · %4.8 · 11.8 | %37.0 · %32.3 / %49.2 / %18.5 (2597) · %0.8 · 12.0 | %46.3 · %42.3 / %46.7 / %11.0 (2995) · %0.9 · 9.9 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.9 · %0.7 / %19.4 / %79.9 (134) · %0.0 · 21.0 | %19.4 · %16.3 / %42.9 / %40.9 (203) · %0.0 · 22.9 | %56.5 · %49.6 / %33.7 / %16.7 (246) · %0.0 · 18.6 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.3 · %1.0 / %48.7 / %50.3 (388) · %0.0 · 11.3 | %18.2 · %15.7 / %52.2 / %32.1 (433) · %0.0 · 17.5 | %51.8 · %47.5 / %40.8 / %11.7 (503) · %0.0 · 12.8 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %25.6 | %29.0 | %25.5 |
| Darboğaz: Üçgen | %23.0 | %22.1 | %23.8 |
| Darboğaz: Kare | %23.4 | %20.3 | %25.1 |
| Darboğaz: Artı | %28.0 | %28.6 | %25.6 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.8 | %36.6 | %34.0 |
| Skorun elektrikten gelen payı | %0.7 | %17.4 | %19.0 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.02 / 0.01 | %0.03 / 0.02 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.0 | %12.9 | %12.7 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.04; şans r² = 0.06; beceri ×2.05.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %0.8, Uyumcu ↔ ana bot aynı tohum r² 0.12):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 1.7 | 65/78/60/— |
| Erken 11–25 | %100.0 | 72.3 | 17.1 | %10.9 | 6.9 | 3.8 | 54/75/59/— |
| Orta 26–50 | %100.0 | 83.8 | 20.3 | %13.0 | 7.5 | 4.1 | 46/61/58/— |
| Geç 51–80 | %100.0 | 75.8 | 18.7 | %14.5 | 8.0 | 3.9 | 36/40/34/— |
| Uzun 81+ | %48.3 | 34.7 | 8.8 | %16.5 | 19.2 | 2.7 | 9/—/—/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.5 / Üçgen %23.8 / Kare %25.1 / Artı %25.6 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.05 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.06 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %46.3 (ham: tamam %42.3, düşen %46.7, sonda açık %11.0; 2995 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %56.5 (ham: tamam %49.6, düşen %33.7, sonda açık %16.7; 246 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %51.8 (ham: tamam %47.5, düşen %40.8, sonda açık %11.7; 503 görev; ayrıca 98 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (11/1628) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.03 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.17 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.35 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.7 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %35.9 (754), Hat %40.4 (57) | ikisi de ≥ %35.0 | GEÇTİ |

## gorev-25

Değişiklik: gorevOlasilik=25. Bot başına 400 oyun, tohum 1000–1399. Süre 81.9 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.7 (4.1) | 64.0 (23.5) | 79.3 (25.8) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 42 / 57 / 100 | 50 / 75 / 112 |
| Skor en düşük–en yüksek | 18–45 | 31–159 | 30–159 |
| Uzunluk ort. (%99 / en çok) | 52.7 (60 / 64) | 79.7 (95 / 95) | 88.6 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.3 | %16.3 · 15.3 | %45.8 · 6.4 |
| Kusursuz oranı | %0.0 | %16.6 | %15.6 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 13.2 / 15.6 | 13.8 / 26.9 |
| 10 karoda doğan görev | 1.58 | 1.65 | 1.75 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.9 · %2.3 / %54.6 / %43.1 (2599) · %3.3 · 12.8 | %35.4 · %32.0 / %53.7 / %14.3 (4265) · %0.8 · 12.7 | %44.3 · %42.4 / %51.9 / %5.8 (5031) · %0.8 · 10.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.3 · %1.0 / %20.9 / %78.1 (196) · %0.0 · 13.5 | %25.6 · %22.2 / %48.8 / %28.9 (342) · %0.0 · 24.4 | %50.1 · %47.3 / %43.9 / %8.8 (408) · %0.0 · 18.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.6 · %1.3 / %53.0 / %45.7 (545) · %0.0 · 11.6 | %19.3 · %17.4 / %59.4 / %23.2 (660) · %0.0 · 18.7 | %48.9 · %47.5 / %48.2 / %4.3 (770) · %0.0 · 13.5 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %26.0 | %29.6 | %26.3 |
| Darboğaz: Üçgen | %22.8 | %21.5 | %23.6 |
| Darboğaz: Kare | %23.9 | %22.5 | %21.8 |
| Darboğaz: Artı | %27.3 | %26.5 | %28.4 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.7 | %35.3 | %33.0 |
| Skorun elektrikten gelen payı | %0.7 | %21.2 | %28.0 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.03 / 0.02 | %0.14 / 0.11 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.0 | %13.1 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.00; şans r² = 0.01; beceri ×2.59.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.8, Uyumcu ↔ ana bot aynı tohum r² 0.14):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 2.3 | 68/73/61/— |
| Erken 11–25 | %100.0 | 72.3 | 17.0 | %10.9 | 6.8 | 5.2 | 58/67/57/— |
| Orta 26–50 | %100.0 | 84.0 | 20.3 | %12.7 | 7.4 | 5.2 | 48/63/57/— |
| Geç 51–80 | %100.0 | 74.7 | 18.5 | %14.8 | 7.9 | 4.9 | 33/37/38/— |
| Uzun 81+ | %81.8 | 32.1 | 8.1 | %17.0 | 23.9 | 3.4 | 9/0/9/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %26.3 / Üçgen %23.6 / Kare %21.8 / Artı %28.4 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.59 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.01 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %44.3 (ham: tamam %42.4, düşen %51.9, sonda açık %5.8; 5031 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %50.1 (ham: tamam %47.3, düşen %43.9, sonda açık %8.8; 408 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %48.9 (ham: tamam %47.5, düşen %48.2, sonda açık %4.3; 770 görev; ayrıca 175 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (18/2690) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.14 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.75 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.33 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %33.1 (1439), Hat %36.7 (120) | ikisi de ≥ %35.0 | UYARI |

## gorev-30

Değişiklik: gorevOlasilik=30. Bot başına 400 oyun, tohum 1000–1399. Süre 80.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.7 (4.1) | 69.4 (26.3) | 85.9 (25.2) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 45 / 60 / 108 | 53 / 90 / 118 |
| Skor en düşük–en yüksek | 18–45 | 31–159 | 34–159 |
| Uzunluk ort. (%99 / en çok) | 52.8 (60 / 64) | 82.3 (95 / 95) | 90.7 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.2 | %24.8 · 12.7 | %60.8 · 4.3 |
| Kusursuz oranı | %0.0 | %16.7 | %15.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.8 | 13.8 / 18.4 | 14.1 / 31.4 |
| 10 karoda doğan görev | 1.79 | 1.88 | 2.02 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.9 · %2.4 / %54.5 / %43.2 (2938) · %2.9 · 12.9 | %34.9 · %32.1 / %56.1 / %11.8 (5007) · %1.1 · 12.6 | %43.4 · %42.2 / %53.9 / %4.0 (5919) · %0.8 · 10.4 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.1 · %0.9 / %23.8 / %75.3 (227) · %0.0 · 13.5 | %25.5 · %23.3 / %52.9 / %23.8 (408) · %0.0 · 24.0 | %51.7 · %49.2 / %44.5 / %6.3 (492) · %0.0 · 19.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.6 · %1.3 / %53.1 / %45.6 (616) · %0.0 · 10.3 | %19.7 · %18.1 / %62.2 / %19.8 (764) · %0.0 · 18.6 | %45.7 · %44.6 / %51.6 / %3.8 (897) · %0.0 · 13.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %25.9 | %30.4 | %28.8 |
| Darboğaz: Üçgen | %22.6 | %21.0 | %24.2 |
| Darboğaz: Kare | %24.0 | %22.3 | %21.6 |
| Darboğaz: Artı | %27.5 | %26.3 | %25.4 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.7 | %34.7 | %32.7 |
| Skorun elektrikten gelen payı | %0.7 | %23.9 | %32.2 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.03 / 0.02 | %0.13 / 0.10 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.0 | %13.2 | %12.8 |
| Erken çöküş | %0.0 | %0.0 | %0.3 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.02; şans r² = 0.04; beceri ×2.80.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %11.3, Uyumcu ↔ ana bot aynı tohum r² 0.12):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 2.5 | 67/74/58/— |
| Erken 11–25 | %100.0 | 72.2 | 17.0 | %10.9 | 6.8 | 5.9 | 56/69/59/— |
| Orta 26–50 | %100.0 | 84.3 | 20.3 | %12.6 | 7.4 | 5.7 | 48/62/53/— |
| Geç 51–80 | %100.0 | 74.9 | 18.5 | %14.5 | 8.0 | 5.2 | 35/42/36/— |
| Uzun 81+ | %87.5 | 31.2 | 7.9 | %17.0 | 25.8 | 3.8 | 9/4/6/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %28.8 / Üçgen %24.2 / Kare %21.6 / Artı %25.4 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.80 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %43.4 (ham: tamam %42.2, düşen %53.9, sonda açık %4.0; 5919 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %51.7 (ham: tamam %49.2, düşen %44.5, sonda açık %6.3; 492 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %45.7 (ham: tamam %44.6, düşen %51.6, sonda açık %3.8; 897 görev; ayrıca 212 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (19/3138) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.13 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.3 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 2.02 | 0.50–2.00 | UYARI |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.8 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %35.0 (1709), Hat %41.5 (142) | ikisi de ≥ %35.0 | UYARI |

## gorev-azalma-70

Açık görev başına olasılık daha hızlı düşer (aynı anda az görev).

Değişiklik: gorevAzalma=70. Bot başına 400 oyun, tohum 1000–1399. Süre 76.5 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.6 (4.1) | 54.6 (16.7) | 66.7 (22.9) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 38 / 52 / 71 | 45 / 59 / 105 |
| Skor en düşük–en yüksek | 18–45 | 31–159 | 31–145 |
| Uzunluk ort. (%99 / en çok) | 52.6 (60 / 64) | 73.6 (95 / 95) | 82.6 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.4 | %4.5 · 21.4 | %21.0 · 12.4 |
| Kusursuz oranı | %0.0 | %16.3 | %16.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 12.0 / 9.9 | 13.2 / 18.5 |
| 10 karoda doğan görev | 1.08 | 1.15 | 1.27 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.5 · %2.9 / %55.1 / %42.0 (1744) · %4.0 · 12.6 | %36.7 · %32.4 / %50.3 / %17.3 (2716) · %0.6 · 12.3 | %46.2 · %42.9 / %48.0 / %9.1 (3390) · %0.8 · 9.9 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.9 · %0.7 / %21.2 / %78.1 (137) · %0.0 · 21.0 | %20.1 · %17.1 / %44.6 / %38.3 (222) · %0.0 · 22.3 | %56.9 · %51.3 / %35.5 / %13.2 (273) · %0.0 · 18.2 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.3 · %1.0 / %49.7 / %49.2 (384) · %0.0 · 11.3 | %18.0 · %15.8 / %55.6 / %28.6 (448) · %0.0 · 17.5 | %51.1 · %47.9 / %43.0 / %9.1 (526) · %0.0 · 13.6 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %25.9 | %27.7 | %25.3 |
| Darboğaz: Üçgen | %23.3 | %23.2 | %27.9 |
| Darboğaz: Kare | %23.5 | %20.1 | %22.4 |
| Darboğaz: Artı | %27.3 | %29.0 | %24.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.8 | %36.5 | %33.9 |
| Skorun elektrikten gelen payı | %0.6 | %17.5 | %21.2 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.08 / 0.06 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.0 | %12.9 | %12.7 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.02; şans r² = 0.03; beceri ×2.18.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %1.3, Uyumcu ↔ ana bot aynı tohum r² 0.09):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 1.9 | 65/70/64/— |
| Erken 11–25 | %100.0 | 72.4 | 17.1 | %11.0 | 6.9 | 4.2 | 54/69/57/— |
| Orta 26–50 | %100.0 | 83.8 | 20.2 | %12.8 | 7.5 | 4.4 | 49/63/59/— |
| Geç 51–80 | %100.0 | 75.1 | 18.5 | %14.4 | 8.0 | 3.9 | 35/44/31/— |
| Uzun 81+ | %57.5 | 33.9 | 8.6 | %16.6 | 21.2 | 3.1 | 6/—/10/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.3 / Üçgen %27.9 / Kare %22.4 / Artı %24.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.18 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %46.2 (ham: tamam %42.9, düşen %48.0, sonda açık %9.1; 3390 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %56.9 (ham: tamam %51.3, düşen %35.5, sonda açık %13.2; 273 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %51.1 (ham: tamam %47.9, düşen %43.0, sonda açık %9.1; 526 görev; ayrıca 116 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (11/1845) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.08 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.27 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.34 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.7 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %35.0 (877), Hat %44.4 (63) | ikisi de ≥ %35.0 | GEÇTİ |

## gorev-azalma-95

Değişiklik: gorevAzalma=95. Bot başına 400 oyun, tohum 1000–1399. Süre 81.6 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.7 (4.1) | 63.1 (22.2) | 78.0 (25.2) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 42 / 57 / 97 | 50 / 72 / 111 |
| Skor en düşük–en yüksek | 18–45 | 31–159 | 31–159 |
| Uzunluk ort. (%99 / en çok) | 52.7 (60 / 64) | 79.3 (95 / 95) | 88.0 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.3 | %15.0 · 15.7 | %43.0 · 7.0 |
| Kusursuz oranı | %0.0 | %16.6 | %15.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 13.2 / 15.2 | 14.0 / 25.8 |
| 10 karoda doğan görev | 1.64 | 1.66 | 1.69 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.8 · %2.2 / %52.9 / %44.9 (2691) · %3.3 · 12.8 | %34.9 · %31.4 / %53.7 / %14.9 (4270) · %0.9 · 12.7 | %44.7 · %42.6 / %51.4 / %6.0 (4854) · %0.6 · 10.4 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.6 · %0.5 / %23.5 / %76.0 (204) · %0.0 · 21.0 | %24.8 · %21.4 / %48.1 / %30.5 (341) · %0.0 · 23.6 | %52.8 · %49.0 / %41.5 / %9.5 (388) · %0.0 · 19.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.6 · %1.3 / %51.3 / %47.5 (558) · %0.0 · 8.0 | %19.0 · %17.2 / %59.2 / %23.6 (645) · %0.0 · 18.3 | %48.2 · %46.2 / %48.3 / %5.5 (706) · %0.0 · 13.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %26.0 | %28.4 | %22.5 |
| Darboğaz: Üçgen | %22.8 | %23.0 | %25.9 |
| Darboğaz: Kare | %23.7 | %21.5 | %25.5 |
| Darboğaz: Artı | %27.6 | %27.1 | %26.1 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.7 | %35.5 | %32.8 |
| Skorun elektrikten gelen payı | %0.7 | %20.9 | %27.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.03 / 0.02 | %0.09 / 0.07 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.0 | %13.1 | %12.8 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.02; şans r² = 0.05; beceri ×2.54.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.8, Uyumcu ↔ ana bot aynı tohum r² 0.13):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 2.1 | 67/74/59/— |
| Erken 11–25 | %100.0 | 72.4 | 17.1 | %10.8 | 6.9 | 4.9 | 56/77/55/— |
| Orta 26–50 | %100.0 | 84.0 | 20.2 | %12.7 | 7.4 | 5.2 | 48/69/56/— |
| Geç 51–80 | %100.0 | 74.8 | 18.5 | %14.6 | 8.0 | 4.9 | 36/35/35/— |
| Uzun 81+ | %78.5 | 32.7 | 8.2 | %16.6 | 23.7 | 3.4 | 8/0/16/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %22.5 / Üçgen %25.9 / Kare %25.5 / Artı %26.1 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.54 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %44.7 (ham: tamam %42.6, düşen %51.4, sonda açık %6.0; 4854 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %52.8 (ham: tamam %49.0, düşen %41.5, sonda açık %9.5; 388 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %48.2 (ham: tamam %46.2, düşen %48.3, sonda açık %5.5; 706 görev; ayrıca 185 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (13/2584) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.09 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.69 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.32 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.8 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %35.8 (1421), Hat %35.5 (110) | ikisi de ≥ %35.0 | GEÇTİ |

## buyutme-taban-3

Değişiklik: buyutmeTaban=3. Bot başına 400 oyun, tohum 1000–1399. Süre 81.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.8 (4.1) | 61.5 (21.6) | 76.3 (26.8) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 41 / 56 / 91 | 48 / 67 / 114 |
| Skor en düşük–en yüksek | 18–45 | 31–159 | 29–159 |
| Uzunluk ort. (%99 / en çok) | 52.9 (60 / 64) | 78.6 (95 / 95) | 87.1 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.1 | %12.3 · 16.4 | %38.5 · 7.9 |
| Kusursuz oranı | %0.0 | %16.6 | %16.2 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.9 | 13.0 / 14.5 | 14.1 / 24.2 |
| 10 karoda doğan görev | 1.34 | 1.42 | 1.50 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.5 · %3.6 / %53.2 / %43.2 (2203) · %3.8 · 11.9 | %39.7 · %35.9 / %50.0 / %14.1 (3603) · %1.4 · 11.1 | %48.8 · %46.2 / %47.3 / %6.5 (4266) · %1.9 · 8.9 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.6 / %23.3 / %76.1 (159) · %0.0 · 21.0 | %23.6 · %19.9 / %49.1 / %31.0 (287) · %0.0 · 23.6 | %51.8 · %46.2 / %40.5 / %13.3 (338) · %0.0 · 18.0 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.3 · %1.1 / %51.7 / %47.3 (474) · %0.0 · 10.6 | %18.4 · %16.5 / %58.7 / %24.8 (569) · %0.0 · 17.7 | %48.6 · %46.4 / %47.4 / %6.2 (625) · %0.0 · 12.9 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %26.1 | %27.7 | %21.4 |
| Darboğaz: Üçgen | %22.8 | %20.8 | %26.5 |
| Darboğaz: Kare | %23.8 | %21.6 | %27.0 |
| Darboğaz: Artı | %27.3 | %29.8 | %25.1 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.7 | %35.7 | %33.6 |
| Skorun elektrikten gelen payı | %0.7 | %19.8 | %26.0 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.03 / 0.02 | %0.08 / 0.07 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.0 | %13.0 | %12.8 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.01; şans r² = 0.03; beceri ×2.48.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %1.3, Uyumcu ↔ ana bot aynı tohum r² 0.13):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 2.5 | 72/71/61/— |
| Erken 11–25 | %100.0 | 72.3 | 17.0 | %10.8 | 6.9 | 4.9 | 59/70/58/— |
| Orta 26–50 | %100.0 | 83.6 | 20.2 | %12.8 | 7.4 | 5.0 | 53/61/55/— |
| Geç 51–80 | %100.0 | 74.9 | 18.5 | %14.5 | 8.0 | 4.6 | 38/40/33/— |
| Uzun 81+ | %76.0 | 32.5 | 8.2 | %17.3 | 23.6 | 3.3 | 12/0/14/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %21.4 / Üçgen %26.5 / Kare %27.0 / Artı %25.1 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.48 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %48.8 (ham: tamam %46.2, düşen %47.3, sonda açık %6.5; 4266 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %51.8 (ham: tamam %46.2, düşen %40.5, sonda açık %13.3; 338 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %48.6 (ham: tamam %46.4, düşen %47.4, sonda açık %6.2; 625 görev; ayrıca 154 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %1.6 (38/2417) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.08 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.50 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.35 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.8 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %38.4 (1199), Hat %40.4 (89) | ikisi de ≥ %35.0 | GEÇTİ |

## buyutme-taban-5

Değişiklik: buyutmeTaban=5. Bot başına 400 oyun, tohum 1000–1399. Süre 83.3 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.6 (4.1) | 56.7 (18.6) | 70.0 (24.9) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 40 / 53 / 78 | 46 / 61 / 108 |
| Skor en düşük–en yüksek | 18–43 | 29–159 | 34–148 |
| Uzunluk ort. (%99 / en çok) | 52.4 (60 / 60) | 74.8 (95 / 95) | 84.3 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.6 | %7.3 · 20.2 | %26.3 · 10.7 |
| Kusursuz oranı | %0.0 | %16.3 | %15.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.4 | 12.2 / 11.1 | 13.4 / 20.4 |
| 10 karoda doğan görev | 1.34 | 1.39 | 1.46 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.0 · %1.6 / %54.5 / %43.9 (2171) · %2.9 · 12.6 | %33.1 · %28.8 / %52.5 / %18.7 (3366) · %0.4 · 14.7 | %43.0 · %40.0 / %50.9 / %9.1 (3994) · %0.4 · 11.8 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.6 / %22.6 / %76.7 (159) · %0.0 · 21.0 | %24.1 · %19.7 / %42.4 / %37.9 (269) · %0.0 · 22.5 | %54.9 · %49.7 / %37.3 / %13.1 (314) · %0.0 · 17.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.4 · %1.1 / %51.7 / %47.2 (472) · %0.0 · 10.6 | %18.8 · %16.7 / %54.8 / %28.5 (533) · %0.0 · 16.9 | %49.8 · %47.1 / %45.3 / %7.6 (605) · %0.0 · 13.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %25.9 | %30.0 | %25.8 |
| Darboğaz: Üçgen | %22.6 | %21.6 | %25.5 |
| Darboğaz: Kare | %23.2 | %21.2 | %22.2 |
| Darboğaz: Artı | %28.3 | %27.3 | %26.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.6 | %36.2 | %33.8 |
| Skorun elektrikten gelen payı | %0.7 | %18.3 | %22.7 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.02 / 0.01 | %0.07 / 0.06 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.0 | %12.9 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.01; şans r² = 0.03; beceri ×2.29.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %0.5, Uyumcu ↔ ana bot aynı tohum r² 0.15):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 1.5 | 61/74/63/— |
| Erken 11–25 | %100.0 | 72.3 | 17.1 | %10.9 | 6.9 | 4.4 | 54/66/58/— |
| Orta 26–50 | %100.0 | 83.4 | 20.2 | %13.1 | 7.4 | 4.7 | 47/68/52/— |
| Geç 51–80 | %100.0 | 75.4 | 18.7 | %14.8 | 8.0 | 4.3 | 31/39/37/— |
| Uzun 81+ | %62.8 | 33.3 | 8.4 | %16.9 | 21.6 | 2.9 | 3/0/5/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.8 / Üçgen %25.5 / Kare %22.2 / Artı %26.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.29 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %43.0 (ham: tamam %40.0, düşen %50.9, sonda açık %9.1; 3994 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %54.9 (ham: tamam %49.7, düşen %37.3, sonda açık %13.1; 314 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %49.8 (ham: tamam %47.1, düşen %45.3, sonda açık %7.6; 605 görev; ayrıca 137 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.3 (6/2040) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.07 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.46 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.36 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %31.2 (1062), Hat %38.8 (85) | ikisi de ≥ %35.0 | UYARI |

## buyutme-adim-15

Değişiklik: buyutmeAdim=15. Bot başına 400 oyun, tohum 1000–1399. Süre 82.5 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.6 (4.0) | 56.1 (17.8) | 68.6 (24.3) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 40 / 53 / 76 | 46 / 60 / 105 |
| Skor en düşük–en yüksek | 18–43 | 29–159 | 31–148 |
| Uzunluk ort. (%99 / en çok) | 52.6 (60 / 60) | 74.6 (95 / 95) | 83.8 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.4 | %6.5 · 20.4 | %24.3 · 11.2 |
| Kusursuz oranı | %0.0 | %16.3 | %15.8 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 12.2 / 10.8 | 13.3 / 19.7 |
| 10 karoda doğan görev | 1.34 | 1.39 | 1.46 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.0 · %2.4 / %53.8 / %43.8 (2184) · %3.8 · 12.3 | %32.3 · %28.0 / %52.4 / %19.6 (3357) · %0.3 · 14.1 | %41.9 · %38.6 / %51.1 / %10.4 (3974) · %0.3 · 12.0 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.6 / %22.6 / %76.7 (159) · %0.0 · 21.0 | %23.9 · %19.5 / %42.9 / %37.6 (266) · %0.0 · 21.6 | %52.1 · %46.9 / %39.3 / %13.8 (318) · %0.0 · 17.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.4 · %1.1 / %51.9 / %47.0 (472) · %0.0 · 10.6 | %18.7 · %16.7 / %55.4 / %27.9 (534) · %0.0 · 16.8 | %50.3 · %48.1 / %44.8 / %7.1 (603) · %0.0 · 13.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %26.1 | %29.5 | %25.4 |
| Darboğaz: Üçgen | %22.4 | %22.3 | %24.1 |
| Darboğaz: Kare | %23.5 | %20.3 | %23.0 |
| Darboğaz: Artı | %28.0 | %27.9 | %27.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.7 | %36.4 | %34.0 |
| Skorun elektrikten gelen payı | %0.7 | %18.0 | %21.8 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.02 / 0.01 | %0.04 / 0.03 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.0 | %12.9 | %12.8 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.01; şans r² = 0.03; beceri ×2.24.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %0.5, Uyumcu ↔ ana bot aynı tohum r² 0.13):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 2.0 | 66/71/63/— |
| Erken 11–25 | %100.0 | 72.4 | 17.1 | %10.8 | 6.9 | 4.4 | 54/70/56/— |
| Orta 26–50 | %100.0 | 83.6 | 20.2 | %12.9 | 7.4 | 4.5 | 44/58/55/— |
| Geç 51–80 | %100.0 | 75.1 | 18.6 | %14.7 | 7.9 | 4.1 | 26/38/39/— |
| Uzun 81+ | %61.0 | 33.8 | 8.5 | %16.5 | 21.3 | 2.7 | 2/—/8/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.4 / Üçgen %24.1 / Kare %23.0 / Artı %27.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.24 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %41.9 (ham: tamam %38.6, düşen %51.1, sonda açık %10.4; 3974 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %52.1 (ham: tamam %46.9, düşen %39.3, sonda açık %13.8; 318 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %50.3 (ham: tamam %48.1, düşen %44.8, sonda açık %7.1; 603 görev; ayrıca 139 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.2 (4/1971) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.04 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.46 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.35 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.8 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %26.1 (1001), Hat %37.9 (87) | ikisi de ≥ %35.0 | UYARI |

## buyutme-adim-30

Değişiklik: buyutmeAdim=30. Bot başına 400 oyun, tohum 1000–1399. Süre 80.9 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.7 (4.0) | 58.3 (19.5) | 71.5 (24.9) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 41 / 54 / 83 | 47 / 62 / 109 |
| Skor en düşük–en yüksek | 18–43 | 31–159 | 31–147 |
| Uzunluk ort. (%99 / en çok) | 52.6 (60 / 60) | 76.2 (95 / 95) | 85.1 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.4 | %8.5 · 18.8 | %29.8 · 9.9 |
| Kusursuz oranı | %0.0 | %16.5 | %16.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 12.6 / 12.2 | 13.6 / 21.3 |
| 10 karoda doğan görev | 1.34 | 1.41 | 1.48 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.2 · %2.6 / %53.7 / %43.7 (2187) · %3.6 · 12.3 | %35.2 · %31.1 / %51.8 / %17.1 (3461) · %0.7 · 12.9 | %44.4 · %41.5 / %50.0 / %8.5 (4070) · %0.6 · 10.8 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.6 / %22.6 / %76.7 (159) · %0.0 · 21.0 | %24.1 · %20.1 / %45.9 / %34.1 (279) · %0.0 · 23.6 | %52.0 · %46.8 / %39.1 / %14.1 (327) · %0.0 · 18.0 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.4 · %1.1 / %51.8 / %47.1 (473) · %0.0 · 10.6 | %18.6 · %16.5 / %56.0 / %27.5 (546) · %0.0 · 17.0 | %48.6 · %46.1 / %45.7 / %8.2 (634) · %0.0 · 13.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %25.9 | %28.7 | %24.9 |
| Darboğaz: Üçgen | %22.9 | %21.6 | %25.9 |
| Darboğaz: Kare | %23.5 | %21.2 | %24.0 |
| Darboğaz: Artı | %27.7 | %28.6 | %25.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.7 | %36.1 | %33.4 |
| Skorun elektrikten gelen payı | %0.7 | %18.8 | %23.5 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.02 / 0.01 | %0.03 / 0.02 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.0 | %13.0 | %12.7 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.01; şans r² = 0.03; beceri ×2.33.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %1.3, Uyumcu ↔ ana bot aynı tohum r² 0.16):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 2.0 | 67/71/64/— |
| Erken 11–25 | %100.0 | 72.4 | 17.1 | %10.9 | 6.9 | 4.5 | 56/70/55/— |
| Orta 26–50 | %100.0 | 83.8 | 20.2 | %12.7 | 7.4 | 4.7 | 46/62/55/— |
| Geç 51–80 | %100.0 | 75.4 | 18.6 | %14.5 | 8.0 | 4.4 | 32/39/35/— |
| Uzun 81+ | %67.3 | 33.5 | 8.4 | %16.8 | 22.4 | 2.9 | 6/0/3/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.9 / Üçgen %25.9 / Kare %24.0 / Artı %25.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.33 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %44.4 (ham: tamam %41.5, düşen %50.0, sonda açık %8.5; 4070 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %52.0 (ham: tamam %46.8, düşen %39.1, sonda açık %14.1; 327 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %48.6 (ham: tamam %46.1, düşen %45.7, sonda açık %8.2; 634 görev; ayrıca 134 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (10/2134) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.03 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.48 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.35 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.7 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %32.3 (1106), Hat %38.6 (88) | ikisi de ≥ %35.0 | UYARI |

## odul-3

Değişiklik: gorevOdul=3. Bot başına 400 oyun, tohum 1000–1399. Süre 75.9 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.5 (4.0) | 53.5 (14.6) | 61.2 (19.8) |
| Skor %10 / ortanca / %90 | 26 / 30 / 35 | 39 / 51 / 69 | 44 / 56 / 91 |
| Skor en düşük–en yüksek | 18–45 | 29–133 | 31–148 |
| Uzunluk ort. (%99 / en çok) | 52.5 (58 / 61) | 72.8 (95 / 95) | 80.2 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.5 | %3.0 · 22.2 | %10.5 · 14.8 |
| Kusursuz oranı | %0.0 | %16.3 | %15.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 11.8 / 9.1 | 12.8 / 15.7 |
| 10 karoda doğan görev | 1.34 | 1.42 | 1.48 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.3 · %2.7 / %53.8 / %43.6 (2186) · %3.4 · 12.2 | %37.0 · %32.2 / %48.8 / %19.0 (3330) · %0.8 · 12.3 | %47.8 · %43.4 / %44.5 / %12.1 (3841) · %0.7 · 10.4 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.6 / %22.2 / %77.2 (158) · %0.0 · 21.0 | %23.6 · %19.0 / %39.5 / %41.4 (263) · %0.0 · 21.9 | %54.8 · %47.4 / %34.2 / %18.4 (304) · %0.0 · 18.5 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.4 · %1.1 / %51.9 / %47.0 (472) · %0.0 · 10.6 | %18.9 · %16.3 / %51.6 / %32.1 (527) · %0.0 · 16.9 | %50.4 · %46.7 / %40.7 / %12.6 (595) · %0.0 · 12.9 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %25.7 | %27.3 | %25.6 |
| Darboğaz: Üçgen | %23.2 | %22.9 | %24.6 |
| Darboğaz: Kare | %23.0 | %21.8 | %23.8 |
| Darboğaz: Artı | %28.0 | %28.0 | %26.0 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.8 | %36.7 | %33.9 |
| Skorun elektrikten gelen payı | %0.7 | %17.1 | %18.1 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.01 / 0.01 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.0 | %12.8 | %12.6 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.01; şans r² = 0.03; beceri ×2.00.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %0.3, Uyumcu ↔ ana bot aynı tohum r² 0.14):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 1.7 | 67/71/64/— |
| Erken 11–25 | %100.0 | 72.4 | 17.1 | %10.9 | 6.9 | 3.8 | 56/72/54/— |
| Orta 26–50 | %100.0 | 83.9 | 20.2 | %12.7 | 7.4 | 4.1 | 48/60/55/— |
| Geç 51–80 | %100.0 | 76.1 | 18.8 | %14.4 | 8.0 | 3.8 | 35/35/34/— |
| Uzun 81+ | %44.8 | 35.9 | 9.1 | %17.3 | 17.8 | 2.6 | 6/—/—/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.6 / Üçgen %24.6 / Kare %23.8 / Artı %26.0 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.00 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %47.8 (ham: tamam %43.4, düşen %44.5, sonda açık %12.1; 3841 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %54.8 (ham: tamam %47.4, düşen %34.2, sonda açık %18.4; 304 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %50.4 (ham: tamam %46.7, düşen %40.7, sonda açık %12.6; 595 görev; ayrıca 134 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (12/2089) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.01 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.48 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.32 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.6 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %34.6 (938), Hat %34.7 (75) | ikisi de ≥ %35.0 | UYARI |

## odul-5

Değişiklik: gorevOdul=5. Bot başına 400 oyun, tohum 1000–1399. Süre 79.3 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.8 (4.1) | 65.6 (25.0) | 83.0 (26.6) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 42 / 58 / 106 | 51 / 85 / 117 |
| Skor en düşük–en yüksek | 18–45 | 31–159 | 32–159 |
| Uzunluk ort. (%99 / en çok) | 52.8 (62 / 67) | 80.2 (95 / 95) | 89.0 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.2 | %20.3 · 14.8 | %53.5 · 6.0 |
| Kusursuz oranı | %0.0 | %16.6 | %16.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.8 | 13.3 / 16.4 | 14.2 / 28.3 |
| 10 karoda doğan görev | 1.34 | 1.41 | 1.48 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.3 · %2.6 / %53.8 / %43.6 (2194) · %3.4 · 12.2 | %35.1 · %31.8 / %55.0 / %13.2 (3645) · %0.8 · 12.9 | %44.1 · %42.2 / %52.4 / %5.4 (4281) · %0.8 · 10.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.6 / %22.5 / %76.9 (160) · %0.0 · 21.0 | %22.9 · %19.7 / %53.5 / %26.8 (299) · %0.0 · 23.4 | %48.3 · %46.2 / %45.9 / %7.9 (340) · %0.0 · 18.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.3 · %1.1 / %51.7 / %47.3 (474) · %0.0 · 10.6 | %18.7 · %17.0 / %61.2 / %21.8 (569) · %0.0 · 17.2 | %49.0 · %46.9 / %47.2 / %5.9 (646) · %0.0 · 13.5 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %26.6 | %27.8 | %23.9 |
| Darboğaz: Üçgen | %22.0 | %21.5 | %25.1 |
| Darboğaz: Kare | %23.4 | %21.1 | %24.1 |
| Darboğaz: Artı | %28.0 | %29.6 | %26.9 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.5 | %35.5 | %32.8 |
| Skorun elektrikten gelen payı | %0.7 | %22.1 | %30.7 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.03 / 0.03 | %0.10 / 0.08 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.0 | %13.1 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %0.3 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.01; şans r² = 0.02; beceri ×2.70.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %9.8, Uyumcu ↔ ana bot aynı tohum r² 0.18):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 2.4 | 67/71/65/— |
| Erken 11–25 | %100.0 | 72.4 | 17.1 | %10.9 | 6.9 | 5.3 | 56/72/55/— |
| Orta 26–50 | %100.0 | 83.9 | 20.2 | %12.7 | 7.4 | 5.5 | 49/60/57/— |
| Geç 51–80 | %100.0 | 74.8 | 18.5 | %14.6 | 8.0 | 5.1 | 35/38/36/— |
| Uzun 81+ | %82.3 | 31.5 | 8.0 | %17.5 | 26.2 | 3.5 | 6/0/8/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.9 / Üçgen %25.1 / Kare %24.1 / Artı %26.9 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.70 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %44.1 (ham: tamam %42.2, düşen %52.4, sonda açık %5.4; 4281 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %48.3 (ham: tamam %46.2, düşen %45.9, sonda açık %7.9; 340 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %49.0 (ham: tamam %46.9, düşen %47.2, sonda açık %5.9; 646 görev; ayrıca 147 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (15/2267) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.10 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.3 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.48 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.32 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %35.2 (1226), Hat %37.5 (104) | ikisi de ≥ %35.0 | GEÇTİ |

## odul-6

Değişiklik: gorevOdul=6. Bot başına 400 oyun, tohum 1000–1399. Süre 82.1 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.9 (4.2) | 71.3 (26.8) | 89.1 (25.1) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 43 / 63 / 111 | 54 / 94 / 118 |
| Skor en düşük–en yüksek | 18–46 | 31–159 | 32–159 |
| Uzunluk ort. (%99 / en çok) | 53.0 (64 / 70) | 83.0 (95 / 95) | 91.0 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.0 | %29.8 · 12.0 | %67.0 · 4.0 |
| Kusursuz oranı | %0.0 | %16.7 | %15.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 1.0 | 13.9 / 20.3 | 14.5 / 34.6 |
| 10 karoda doğan görev | 1.34 | 1.40 | 1.48 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.3 · %2.6 / %53.8 / %43.5 (2198) · %3.4 · 12.2 | %34.1 · %31.7 / %57.5 / %10.8 (3758) · %0.8 · 13.0 | %43.0 · %42.0 / %55.0 / %3.1 (4373) · %0.8 · 10.7 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.6 / %22.4 / %77.0 (161) · %0.0 · 21.0 | %22.9 · %20.1 / %57.1 / %22.7 (308) · %0.0 · 23.8 | %47.2 · %45.6 / %49.0 / %5.4 (349) · %0.0 · 18.5 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.3 · %1.0 / %51.6 / %47.4 (477) · %0.0 · 10.6 | %19.2 · %17.5 / %62.2 / %20.3 (587) · %0.0 · 17.6 | %48.3 · %47.0 / %49.6 / %3.3 (661) · %0.0 · 13.9 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %26.5 | %29.6 | %24.8 |
| Darboğaz: Üçgen | %22.1 | %20.3 | %24.5 |
| Darboğaz: Kare | %23.4 | %22.4 | %23.9 |
| Darboğaz: Artı | %28.0 | %27.8 | %26.9 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.5 | %34.9 | %32.5 |
| Skorun elektrikten gelen payı | %0.7 | %25.0 | %34.5 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.04 / 0.03 | %0.13 / 0.11 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.0 | %13.2 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %0.5 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.02; şans r² = 0.03; beceri ×2.89.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %13.3, Uyumcu ↔ ana bot aynı tohum r² 0.18):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 2.8 | 67/71/65/— |
| Erken 11–25 | %100.0 | 72.4 | 17.1 | %10.9 | 6.9 | 6.0 | 56/72/56/— |
| Orta 26–50 | %100.0 | 83.9 | 20.2 | %12.7 | 7.4 | 6.3 | 49/61/58/— |
| Geç 51–80 | %100.0 | 74.6 | 18.4 | %14.7 | 8.0 | 5.8 | 34/36/36/— |
| Uzun 81+ | %88.0 | 30.7 | 7.8 | %17.5 | 27.5 | 3.9 | 7/0/8/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.8 / Üçgen %24.5 / Kare %23.9 / Artı %26.9 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.89 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %43.0 (ham: tamam %42.0, düşen %55.0, sonda açık %3.1; 4373 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %47.2 (ham: tamam %45.6, düşen %49.0, sonda açık %5.4; 349 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %48.3 (ham: tamam %47.0, düşen %49.6, sonda açık %3.3; 661 görev; ayrıca 151 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (15/2305) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.13 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.5 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.48 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.28 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %34.5 (1302), Hat %36.4 (110) | ikisi de ≥ %35.0 | UYARI |

## hat-gorev-1

Değişiklik: hatGorevTaban=1. Bot başına 400 oyun, tohum 1000–1399. Süre 86.3 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.7 (4.0) | 60.1 (20.5) | 73.9 (25.1) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 41 / 55 / 89 | 48 / 66 / 111 |
| Skor en düşük–en yüksek | 18–45 | 31–159 | 34–153 |
| Uzunluk ort. (%99 / en çok) | 52.8 (60 / 64) | 77.8 (95 / 95) | 86.0 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.2 | %10.3 · 17.3 | %34.3 · 9.0 |
| Kusursuz oranı | %0.0 | %16.5 | %15.8 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 12.8 / 13.7 | 13.6 / 22.7 |
| 10 karoda doğan görev | 1.34 | 1.41 | 1.49 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.3 · %2.6 / %53.8 / %43.6 (2199) · %3.4 · 12.2 | %35.9 · %32.1 / %52.3 / %15.6 (3543) · %0.9 · 12.6 | %44.3 · %42.0 / %50.9 / %7.1 (4165) · %0.9 · 10.7 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %8.5 · %6.9 / %21.4 / %71.7 (159) · %0.0 · 11.9 | %53.8 · %47.2 / %31.6 / %21.2 (288) · %0.0 · 13.0 | %72.8 · %68.2 / %24.6 / %7.2 (333) · %0.0 · 8.2 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.3 · %1.1 / %51.8 / %47.1 (473) · %0.0 · 10.6 | %18.9 · %16.7 / %57.4 / %25.9 (556) · %0.0 · 17.9 | %50.1 · %47.5 / %45.4 / %7.1 (630) · %0.0 · 13.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %25.5 | %28.7 | %25.9 |
| Darboğaz: Üçgen | %23.1 | %21.4 | %23.6 |
| Darboğaz: Kare | %23.7 | %21.5 | %23.6 |
| Darboğaz: Artı | %27.7 | %28.3 | %26.9 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.7 | %36.0 | %33.4 |
| Skorun elektrikten gelen payı | %0.7 | %19.2 | %25.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.04 / 0.03 | %0.06 / 0.05 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.0 | %13.0 | %12.8 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.02; şans r² = 0.03; beceri ×2.41.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.0, Uyumcu ↔ ana bot aynı tohum r² 0.18):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 2.1 | 66/91/64/— |
| Erken 11–25 | %100.0 | 72.4 | 17.1 | %10.9 | 6.9 | 4.7 | 56/94/56/— |
| Orta 26–50 | %100.0 | 84.0 | 20.3 | %12.7 | 7.4 | 4.9 | 48/80/57/— |
| Geç 51–80 | %100.0 | 74.9 | 18.5 | %14.7 | 7.9 | 4.5 | 33/66/37/— |
| Uzun 81+ | %70.3 | 32.7 | 8.3 | %17.6 | 23.3 | 2.9 | 6/13/6/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.9 / Üçgen %23.6 / Kare %23.6 / Artı %26.9 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.41 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %44.3 (ham: tamam %42.0, düşen %50.9, sonda açık %7.1; 4165 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %72.8 (ham: tamam %68.2, düşen %24.6, sonda açık %7.2; 333 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %50.1 (ham: tamam %47.5, düşen %45.4, sonda açık %7.1; 630 görev; ayrıca 140 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (15/2274) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.06 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.49 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.34 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.8 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %32.7 (1170), Hat %66.0 (97) | ikisi de ≥ %35.0 | UYARI |

## hat-gorev-3

Değişiklik: hatGorevTaban=3. Bot başına 400 oyun, tohum 1000–1399. Süre 82.3 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.7 (4.1) | 58.7 (20.1) | 72.4 (25.1) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 40 / 54 / 85 | 48 / 63 / 109 |
| Skor en düşük–en yüksek | 18–45 | 31–159 | 31–159 |
| Uzunluk ort. (%99 / en çok) | 52.7 (60 / 64) | 76.4 (95 / 95) | 85.2 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.4 | %9.5 · 18.6 | %30.5 · 9.8 |
| Kusursuz oranı | %0.0 | %16.5 | %16.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 12.6 / 12.4 | 13.6 / 21.6 |
| 10 karoda doğan görev | 1.34 | 1.40 | 1.47 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.3 · %2.6 / %53.7 / %43.7 (2191) · %3.4 · 12.2 | %36.3 · %32.3 / %51.6 / %16.1 (3454) · %0.8 · 12.6 | %46.0 · %43.2 / %48.7 / %8.1 (4060) · %0.8 · 10.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %22.6 / %77.4 (159) · %0.0 · 0.0 | %13.1 · %11.0 / %50.5 / %38.4 (281) · %0.0 · 30.1 | %36.7 · %32.3 / %47.9 / %19.8 (328) · %0.0 · 26.8 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.4 · %1.1 / %51.7 / %47.2 (472) · %0.0 · 10.6 | %18.8 · %16.7 / %56.6 / %26.7 (544) · %0.0 · 17.2 | %50.3 · %47.4 / %43.6 / %8.9 (626) · %0.0 · 13.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %25.9 | %29.3 | %25.0 |
| Darboğaz: Üçgen | %22.9 | %21.7 | %25.6 |
| Darboğaz: Kare | %23.5 | %20.4 | %24.0 |
| Darboğaz: Artı | %27.7 | %28.6 | %25.4 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.7 | %36.2 | %33.1 |
| Skorun elektrikten gelen payı | %0.7 | %19.0 | %24.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.02 / 0.01 | %0.05 / 0.04 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.0 | %13.0 | %12.6 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.01; şans r² = 0.02; beceri ×2.36.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %1.0, Uyumcu ↔ ana bot aynı tohum r² 0.14):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 2.0 | 66/59/65/— |
| Erken 11–25 | %100.0 | 72.4 | 17.1 | %10.9 | 6.9 | 4.5 | 56/63/55/— |
| Orta 26–50 | %100.0 | 84.0 | 20.3 | %12.7 | 7.4 | 4.7 | 50/43/57/— |
| Geç 51–80 | %100.0 | 75.6 | 18.6 | %14.2 | 8.1 | 4.5 | 34/15/37/— |
| Uzun 81+ | %66.8 | 33.2 | 8.4 | %16.8 | 22.7 | 2.9 | 5/4/3/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.0 / Üçgen %25.6 / Kare %24.0 / Artı %25.4 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.36 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %46.0 (ham: tamam %43.2, düşen %48.7, sonda açık %8.1; 4060 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %36.7 (ham: tamam %32.3, düşen %47.9, sonda açık %19.8; 328 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %50.3 (ham: tamam %47.4, düşen %43.6, sonda açık %8.9; 626 görev; ayrıca 140 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (14/2155) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.05 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.47 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.35 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.6 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %34.4 (1115), Hat %15.1 (86) | ikisi de ≥ %35.0 | KALDI |

## hat-gorev-adim-25

Değişiklik: hatGorevAdim=25. Bot başına 400 oyun, tohum 1000–1399. Süre 80.9 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.7 (4.1) | 58.9 (20.4) | 71.6 (24.6) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 40 / 54 / 87 | 48 / 63 / 106 |
| Skor en düşük–en yüksek | 18–45 | 31–159 | 31–159 |
| Uzunluk ort. (%99 / en çok) | 52.7 (60 / 64) | 76.6 (95 / 95) | 85.2 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.3 | %9.8 · 18.4 | %29.0 · 9.8 |
| Kusursuz oranı | %0.0 | %16.5 | %16.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 12.6 / 12.5 | 13.6 / 21.4 |
| 10 karoda doğan görev | 1.34 | 1.40 | 1.48 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.3 · %2.6 / %53.7 / %43.6 (2191) · %3.4 · 12.2 | %36.2 · %32.2 / %52.0 / %15.8 (3472) · %0.8 · 12.5 | %45.8 · %42.7 / %48.7 / %8.6 (4085) · %0.7 · 10.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.6 / %22.6 / %76.7 (159) · %0.0 · 21.0 | %17.9 · %15.0 / %48.2 / %36.8 (280) · %0.0 · 26.8 | %37.6 · %33.0 / %46.2 / %20.8 (327) · %0.0 · 23.0 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.3 · %1.1 / %51.8 / %47.1 (473) · %0.0 · 10.6 | %18.8 · %16.6 / %56.9 / %26.5 (547) · %0.0 · 17.2 | %49.3 · %46.8 / %44.7 / %8.5 (622) · %0.0 · 13.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %25.9 | %29.8 | %24.1 |
| Darboğaz: Üçgen | %22.9 | %21.8 | %25.3 |
| Darboğaz: Kare | %23.5 | %20.3 | %24.8 |
| Darboğaz: Artı | %27.7 | %28.1 | %25.9 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.7 | %36.2 | %33.1 |
| Skorun elektrikten gelen payı | %0.7 | %19.0 | %23.7 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.02 / 0.01 | %0.05 / 0.04 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.0 | %13.0 | %12.7 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.01; şans r² = 0.02; beceri ×2.34.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %1.0, Uyumcu ↔ ana bot aynı tohum r² 0.15):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 2.0 | 67/71/65/— |
| Erken 11–25 | %100.0 | 72.4 | 17.1 | %10.9 | 6.9 | 4.5 | 56/72/55/— |
| Orta 26–50 | %100.0 | 83.9 | 20.2 | %12.7 | 7.5 | 4.7 | 49/43/55/— |
| Geç 51–80 | %100.0 | 75.3 | 18.6 | %14.5 | 8.0 | 4.4 | 35/7/35/— |
| Uzun 81+ | %67.5 | 33.3 | 8.4 | %17.2 | 22.0 | 2.9 | 4/0/4/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.1 / Üçgen %25.3 / Kare %24.8 / Artı %25.9 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.34 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %45.8 (ham: tamam %42.7, düşen %48.7, sonda açık %8.6; 4085 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %37.6 (ham: tamam %33.0, düşen %46.2, sonda açık %20.8; 327 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %49.3 (ham: tamam %46.8, düşen %44.7, sonda açık %8.5; 622 görev; ayrıca 146 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (13/2142) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.05 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.48 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.34 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.7 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %34.8 (1111), Hat %7.1 (85) | ikisi de ≥ %35.0 | KALDI |

## enerji-gorev-0

Değişiklik: enerjiGorev=0. Bot başına 400 oyun, tohum 1000–1399. Süre 79.3 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.7 (4.0) | 60.7 (20.8) | 72.2 (23.7) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 42 / 55 / 91 | 47 / 65 / 105 |
| Skor en düşük–en yüksek | 18–43 | 31–159 | 29–153 |
| Uzunluk ort. (%99 / en çok) | 52.7 (60 / 60) | 77.8 (95 / 95) | 85.6 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.3 | %12.0 · 17.2 | %32.0 · 9.4 |
| Kusursuz oranı | %0.0 | %16.6 | %16.1 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 12.9 / 13.7 | 13.8 / 22.1 |
| 10 karoda doğan görev | 1.34 | 1.42 | 1.49 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.0 · %2.4 / %53.3 / %44.3 (2664) · %3.1 · 12.0 | %35.6 · %31.8 / %52.0 / %16.2 (4118) · %0.9 · 12.9 | %45.9 · %43.2 / %49.2 / %7.6 (4766) · %1.0 · 10.7 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.6 / %22.6 / %76.7 (159) · %0.0 · 21.0 | %23.0 · %19.5 / %48.4 / %32.1 (287) · %0.0 · 24.1 | %50.3 · %45.8 / %42.1 / %12.1 (330) · %0.0 · 17.6 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %26.3 | %27.7 | %24.5 |
| Darboğaz: Üçgen | %22.5 | %21.7 | %23.6 |
| Darboğaz: Kare | %23.5 | %21.7 | %24.6 |
| Darboğaz: Artı | %27.7 | %29.0 | %27.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.6 | %35.8 | %33.6 |
| Skorun elektrikten gelen payı | %0.7 | %19.8 | %24.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.02 / 0.01 | %0.04 / 0.03 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.0 | %13.0 | %12.7 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.03; şans r² = 0.04; beceri ×2.35.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %1.5, Uyumcu ↔ ana bot aynı tohum r² 0.11):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.2 | 10.5 | %6.2 | 4.3 | 2.2 | 68/72/—/— |
| Erken 11–25 | %100.0 | 72.5 | 17.1 | %10.7 | 6.9 | 4.7 | 58/68/—/— |
| Orta 26–50 | %100.0 | 84.1 | 20.3 | %12.7 | 7.4 | 4.8 | 49/57/—/— |
| Geç 51–80 | %100.0 | 75.5 | 18.7 | %14.6 | 7.9 | 4.4 | 34/40/—/— |
| Uzun 81+ | %68.0 | 33.2 | 8.3 | %16.6 | 21.8 | 3.1 | 7/0/—/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.5 / Üçgen %23.6 / Kare %24.6 / Artı %27.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.35 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %45.9 (ham: tamam %43.2, düşen %49.2, sonda açık %7.6; 4766 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %50.3 (ham: tamam %45.8, düşen %42.1, sonda açık %12.1; 330 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.9 (21/2211) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.04 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.49 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.33 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.7 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %33.6 (1291), Hat %39.6 (91) | ikisi de ≥ %35.0 | UYARI |

## enerji-gorev-40

Değişiklik: enerjiGorev=40. Bot başına 400 oyun, tohum 1000–1399. Süre 79.9 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.6 (4.0) | 57.9 (20.0) | 72.0 (25.1) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 40 / 54 / 81 | 46 / 63 / 109 |
| Skor en düşük–en yüksek | 18–45 | 31–159 | 34–145 |
| Uzunluk ort. (%99 / en çok) | 52.6 (60 / 64) | 75.9 (95 / 95) | 84.9 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.4 | %8.0 · 19.1 | %30.8 · 10.1 |
| Kusursuz oranı | %0.0 | %16.4 | %15.8 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 12.5 / 12.0 | 13.4 / 21.4 |
| 10 karoda doğan görev | 1.34 | 1.39 | 1.48 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.1 · %2.5 / %54.0 / %43.6 (1781) · %2.3 · 11.1 | %36.6 · %32.5 / %51.7 / %15.8 (2928) · %0.8 · 12.4 | %44.5 · %41.8 / %50.1 / %8.2 (3470) · %0.9 · 9.9 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.6 / %22.0 / %77.4 (159) · %0.0 · 21.0 | %23.6 · %19.6 / %46.3 / %34.1 (270) · %0.0 · 22.8 | %49.5 · %45.5 / %41.8 / %12.6 (325) · %0.0 · 17.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.5 · %1.1 / %53.2 / %45.7 (873) · %0.0 · 9.3 | %21.2 · %18.5 / %54.5 / %27.0 (1032) · %0.0 · 17.3 | %47.0 · %44.5 / %46.8 / %8.7 (1225) · %0.0 · 12.9 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %26.3 | %28.7 | %22.4 |
| Darboğaz: Üçgen | %22.9 | %20.8 | %23.6 |
| Darboğaz: Kare | %23.0 | %22.3 | %27.6 |
| Darboğaz: Artı | %27.8 | %28.2 | %26.4 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.7 | %36.2 | %33.1 |
| Skorun elektrikten gelen payı | %0.7 | %18.5 | %24.1 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.02 / 0.01 | %0.04 / 0.03 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.0 | %12.9 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.00; şans r² = 0.01; beceri ×2.35.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %1.8, Uyumcu ↔ ana bot aynı tohum r² 0.14):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 1.9 | 65/74/57/— |
| Erken 11–25 | %100.0 | 72.2 | 17.1 | %11.0 | 6.9 | 4.4 | 54/71/56/— |
| Orta 26–50 | %100.0 | 83.7 | 20.2 | %12.9 | 7.4 | 4.8 | 48/56/54/— |
| Geç 51–80 | %100.0 | 75.3 | 18.6 | %14.6 | 8.0 | 4.4 | 33/37/36/— |
| Uzun 81+ | %67.0 | 33.1 | 8.5 | %17.8 | 22.9 | 3.0 | 6/0/4/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %22.4 / Üçgen %23.6 / Kare %27.6 / Artı %26.4 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.35 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.01 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %44.5 (ham: tamam %41.8, düşen %50.1, sonda açık %8.2; 3470 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %49.5 (ham: tamam %45.5, düşen %41.8, sonda açık %12.6; 325 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %47.0 (ham: tamam %44.5, düşen %46.8, sonda açık %8.7; 1225 görev; ayrıca 269 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (13/2142) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.04 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.48 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.35 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %32.9 (968), Hat %37.1 (89) | ikisi de ≥ %35.0 | UYARI |

## bayrak-50

Değişiklik: bayrak=50. Bot başına 400 oyun, tohum 1000–1399. Süre 77.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.7 (4.1) | 61.7 (22.6) | 76.2 (25.8) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 41 / 55 / 97 | 47 / 69 / 112 |
| Skor en düşük–en yüksek | 18–45 | 31–159 | 31–153 |
| Uzunluk ort. (%99 / en çok) | 52.7 (62 / 64) | 78.2 (95 / 95) | 86.7 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.3 | %13.5 · 16.8 | %40.8 · 8.3 |
| Kusursuz oranı | %0.0 | %16.5 | %14.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 12.9 / 14.4 | 12.6 / 25.9 |
| 10 karoda doğan görev | 1.35 | 1.51 | 1.73 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.3 · %2.6 / %53.7 / %43.7 (2192) · %3.4 · 12.2 | %36.2 · %32.5 / %52.5 / %15.0 (3357) · %0.6 · 12.7 | %42.7 · %40.5 / %52.7 / %6.8 (4120) · %0.7 · 10.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.6 / %22.6 / %76.7 (159) · %0.0 · 21.0 | %22.2 · %18.5 / %50.9 / %30.5 (275) · %0.0 · 24.0 | %51.6 · %48.6 / %42.9 / %8.5 (331) · %0.0 · 17.1 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.4 · %1.1 / %51.6 / %47.3 (471) · %0.0 · 10.6 | %19.1 · %17.0 / %57.4 / %25.6 (535) · %0.0 · 17.9 | %49.8 · %47.1 / %45.8 / %7.1 (649) · %0.0 · 13.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %54.2 · %48.1 / %0.0 / %51.9 (27) · %23.1 · 18.7 | %81.7 · %75.8 / %0.0 / %24.2 (549) · %9.4 · 22.5 | %99.6 · %98.9 / %0.0 / %1.1 (914) · %21.1 · 4.4 |
| Darboğaz: Daire | %26.1 | %28.6 | %28.1 |
| Darboğaz: Üçgen | %22.4 | %21.3 | %23.5 |
| Darboğaz: Kare | %23.5 | %21.8 | %25.3 |
| Darboğaz: Artı | %28.0 | %28.4 | %23.1 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.6 | %35.7 | %31.9 |
| Skorun elektrikten gelen payı | %0.7 | %20.1 | %26.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.03 / 0.02 | %0.04 / 0.03 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.0 | %13.0 | %12.7 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.01; şans r² = 0.02; beceri ×2.48.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %4.0, Uyumcu ↔ ana bot aynı tohum r² 0.15):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 2.2 | 63/68/60/100 |
| Erken 11–25 | %100.0 | 72.2 | 17.0 | %10.9 | 6.8 | 4.9 | 54/63/48/100 |
| Orta 26–50 | %100.0 | 84.2 | 20.3 | %12.7 | 7.4 | 5.0 | 47/66/57/99 |
| Geç 51–80 | %100.0 | 75.5 | 18.6 | %14.4 | 7.9 | 4.6 | 32/44/43/99 |
| Uzun 81+ | %73.5 | 32.6 | 8.2 | %16.4 | 24.1 | 3.9 | 7/6/17/100 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %28.1 / Üçgen %23.5 / Kare %25.3 / Artı %23.1 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.48 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %42.7 (ham: tamam %40.5, düşen %52.7, sonda açık %6.8; 4120 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %51.6 (ham: tamam %48.6, düşen %42.9, sonda açık %8.5; 331 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %49.8 (ham: tamam %47.1, düşen %45.8, sonda açık %7.1; 649 görev; ayrıca 121 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %99.6 (ham: tamam %98.9, düşen %0.0, sonda açık %1.1; 914 görev) | %30.0–%85.0 | KALDI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (12/2135) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.04 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.47 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.34 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.7 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %32.1 (1140), Hat %43.9 (98) | ikisi de ≥ %35.0 | UYARI |

## bayrak-75

Değişiklik: bayrak=75. Bot başına 400 oyun, tohum 1000–1399. Süre 78.0 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.7 (4.1) | 63.2 (23.7) | 77.1 (25.9) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 42 / 56 / 102 | 47 / 69 / 112 |
| Skor en düşük–en yüksek | 18–45 | 31–159 | 34–139 |
| Uzunluk ort. (%99 / en çok) | 52.8 (62 / 64) | 79.1 (95 / 95) | 87.5 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.2 | %15.8 · 15.9 | %42.5 · 7.5 |
| Kusursuz oranı | %0.0 | %16.6 | %13.8 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 13.1 / 15.4 | 12.1 / 27.5 |
| 10 karoda doğan görev | 1.36 | 1.56 | 1.86 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.3 · %2.6 / %53.7 / %43.6 (2190) · %3.4 · 12.2 | %36.0 · %32.5 / %53.4 / %14.2 (3296) · %0.7 · 12.7 | %41.4 · %39.2 / %54.1 / %6.7 (4161) · %0.7 · 10.2 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.6 / %22.6 / %76.7 (159) · %0.0 · 21.0 | %22.5 · %19.2 / %51.7 / %29.2 (271) · %0.0 · 23.2 | %50.7 · %47.4 / %41.9 / %10.7 (327) · %0.0 · 17.1 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.4 · %1.1 / %51.9 / %47.0 (470) · %0.0 · 10.6 | %19.5 · %17.5 / %57.6 / %24.9 (531) · %0.0 · 18.0 | %45.5 · %43.7 / %49.8 / %6.5 (661) · %0.0 · 13.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %51.3 · %45.5 / %0.0 / %54.5 (44) · %15.0 · 18.0 | %82.8 · %76.7 / %0.0 / %23.3 (847) · %9.1 · 22.5 | %99.4 · %98.9 / %0.0 / %1.1 (1363) · %19.6 · 4.3 |
| Darboğaz: Daire | %26.4 | %28.3 | %28.1 |
| Darboğaz: Üçgen | %22.4 | %21.8 | %22.5 |
| Darboğaz: Kare | %23.3 | %21.9 | %23.5 |
| Darboğaz: Artı | %28.0 | %28.1 | %25.9 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.6 | %35.7 | %31.0 |
| Skorun elektrikten gelen payı | %0.7 | %20.8 | %26.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.03 / 0.02 | %0.06 / 0.04 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.0 | %13.1 | %12.7 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.02; şans r² = 0.03; beceri ×2.51.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.8, Uyumcu ↔ ana bot aynı tohum r² 0.15):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 2.2 | 62/71/58/100 |
| Erken 11–25 | %100.0 | 72.1 | 17.0 | %10.9 | 6.8 | 5.0 | 51/59/52/100 |
| Orta 26–50 | %100.0 | 84.2 | 20.3 | %12.6 | 7.4 | 5.1 | 45/68/50/99 |
| Geç 51–80 | %100.0 | 75.2 | 18.5 | %14.3 | 7.8 | 4.8 | 32/39/36/99 |
| Uzun 81+ | %77.8 | 32.6 | 8.2 | %16.5 | 24.0 | 3.8 | 7/3/10/100 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %28.1 / Üçgen %22.5 / Kare %23.5 / Artı %25.9 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.51 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %41.4 (ham: tamam %39.2, düşen %54.1, sonda açık %6.7; 4161 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %50.7 (ham: tamam %47.4, düşen %41.9, sonda açık %10.7; 327 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %45.5 (ham: tamam %43.7, düşen %49.8, sonda açık %6.5; 661 görev; ayrıca 116 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %99.4 (ham: tamam %98.9, düşen %0.0, sonda açık %1.1; 1363 görev) | %30.0–%85.0 | KALDI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (11/2075) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.06 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.47 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.34 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.7 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %32.2 (1177), Hat %39.4 (99) | ikisi de ≥ %35.0 | UYARI |

## enerji-150

Değişiklik: enerji=150. Bot başına 400 oyun, tohum 1000–1399. Süre 78.0 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.5 (4.0) | 55.3 (17.7) | 66.4 (21.4) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 39 / 51 / 81 | 45 / 58 / 99 |
| Skor en düşük–en yüksek | 18–45 | 27–124 | 31–124 |
| Uzunluk ort. (%99 / en çok) | 52.7 (60 / 64) | 77.0 (95 / 95) | 85.2 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.3 | %10.3 · 18.0 | %29.8 · 9.8 |
| Kusursuz oranı | %0.0 | %16.5 | %15.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 12.7 / 13.0 | 13.5 / 21.7 |
| 10 karoda doğan görev | 1.34 | 1.39 | 1.48 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.3 · %2.6 / %53.7 / %43.6 (2191) · %3.4 · 12.2 | %37.1 · %33.1 / %50.4 / %16.5 (3479) · %0.9 · 12.6 | %45.3 · %42.4 / %48.9 / %8.7 (4058) · %0.7 · 10.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.6 / %22.6 / %76.7 (159) · %0.0 · 21.0 | %26.6 · %22.1 / %43.8 / %34.2 (281) · %0.0 · 21.2 | %52.1 · %46.3 / %39.0 / %14.7 (326) · %0.0 · 18.5 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.3 · %1.1 / %51.8 / %47.1 (473) · %0.0 · 10.6 | %18.4 · %16.4 / %57.9 / %25.7 (525) · %0.0 · 17.3 | %49.2 · %46.4 / %45.3 / %8.3 (647) · %0.0 · 13.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %26.3 | %27.1 | %24.3 |
| Darboğaz: Üçgen | %22.5 | %22.8 | %26.8 |
| Darboğaz: Kare | %23.8 | %25.6 | %25.1 |
| Darboğaz: Artı | %27.5 | %24.5 | %23.8 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.2 | %27.1 | %26.1 |
| Skorun elektrikten gelen payı | %0.2 | %14.2 | %18.5 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.01 / 0.01 | %0.09 / 0.07 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.0 | %12.8 | %13.0 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.01; şans r² = 0.01; beceri ×2.18.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %0.8, Uyumcu ↔ ana bot aynı tohum r² 0.19):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.2 | 10.5 | %6.2 | 4.1 | 2.0 | 66/74/64/— |
| Erken 11–25 | %100.0 | 72.4 | 17.1 | %10.8 | 6.6 | 4.5 | 56/69/57/— |
| Orta 26–50 | %100.0 | 83.8 | 20.3 | %12.9 | 6.9 | 4.7 | 48/58/55/— |
| Geç 51–80 | %100.0 | 74.9 | 18.6 | %15.0 | 7.3 | 4.4 | 34/40/36/— |
| Uzun 81+ | %67.8 | 32.9 | 8.4 | %17.4 | 20.2 | 3.0 | 5/4/9/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.3 / Üçgen %26.8 / Kare %25.1 / Artı %23.8 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.18 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.01 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %45.3 (ham: tamam %42.4, düşen %48.9, sonda açık %8.7; 4058 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %52.1 (ham: tamam %46.3, düşen %39.0, sonda açık %14.7; 326 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %49.2 (ham: tamam %46.4, düşen %45.3, sonda açık %8.3; 647 görev; ayrıca 128 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (12/2172) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.09 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.48 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.32 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %34.1 (1117), Hat %40.5 (84) | ikisi de ≥ %35.0 | UYARI |

## enerji-300

Değişiklik: enerji=300. Bot başına 400 oyun, tohum 1000–1399. Süre 78.3 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.8 (4.1) | 66.7 (26.8) | 81.2 (31.4) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 43 / 60 / 100 | 50 / 72 / 122 |
| Skor en düşük–en yüksek | 18–45 | 31–190 | 31–196 |
| Uzunluk ort. (%99 / en çok) | 52.7 (60 / 64) | 76.7 (95 / 95) | 85.6 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.3 | %9.5 · 18.3 | %31.8 · 9.4 |
| Kusursuz oranı | %0.0 | %16.5 | %16.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 12.7 / 12.6 | 13.7 / 21.9 |
| 10 karoda doğan görev | 1.34 | 1.41 | 1.48 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.3 · %2.6 / %53.7 / %43.6 (2191) · %3.4 · 12.2 | %36.0 · %32.0 / %51.7 / %16.3 (3487) · %0.6 · 12.5 | %45.4 · %42.6 / %49.6 / %7.8 (4106) · %0.7 · 10.4 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.6 / %22.6 / %76.7 (159) · %0.0 · 21.0 | %23.6 · %19.8 / %45.9 / %34.3 (283) · %0.0 · 23.9 | %50.8 · %45.8 / %40.3 / %13.9 (330) · %0.0 · 18.2 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.3 · %1.1 / %51.8 / %47.1 (473) · %0.0 · 10.6 | %19.0 · %16.9 / %57.2 / %25.9 (544) · %0.0 · 17.1 | %48.8 · %46.4 / %46.1 / %7.5 (625) · %0.0 · 13.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %25.8 | %29.5 | %24.8 |
| Darboğaz: Üçgen | %22.6 | %20.3 | %27.1 |
| Darboğaz: Kare | %23.9 | %22.0 | %22.6 |
| Darboğaz: Artı | %27.7 | %28.3 | %25.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %25.7 | %47.5 | %44.8 |
| Skorun elektrikten gelen payı | %1.1 | %26.1 | %30.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.04 / 0.02 | %0.09 / 0.07 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.0 | %12.9 | %12.8 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.01; şans r² = 0.03; beceri ×2.63.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.5, Uyumcu ↔ ana bot aynı tohum r² 0.17):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.5 | 2.0 | 67/71/65/— |
| Erken 11–25 | %100.0 | 72.4 | 17.1 | %10.9 | 7.4 | 4.5 | 56/72/55/— |
| Orta 26–50 | %100.0 | 83.9 | 20.3 | %12.7 | 8.2 | 4.8 | 49/60/55/— |
| Geç 51–80 | %100.0 | 75.2 | 18.6 | %14.6 | 9.2 | 4.5 | 35/37/34/— |
| Uzun 81+ | %69.0 | 32.8 | 8.4 | %17.8 | 25.4 | 2.9 | 6/0/4/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.8 / Üçgen %27.1 / Kare %22.6 / Artı %25.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.63 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %45.4 (ham: tamam %42.6, düşen %49.6, sonda açık %7.8; 4106 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %50.8 (ham: tamam %45.8, düşen %40.3, sonda açık %13.9; 330 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %48.8 (ham: tamam %46.4, düşen %46.1, sonda açık %7.5; 625 görev; ayrıca 143 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (13/2192) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.09 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.48 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.39 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.8 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %34.9 (1135), Hat %37.1 (89) | ikisi de ≥ %35.0 | UYARI |

## enerji-aktif

Enerji görevi için yeniden aktif Şimşek gerekir (kural sürümü 4).

Değişiklik: enerjiKosul=0. Bot başına 400 oyun, tohum 1000–1399. Süre 79.1 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.6 (4.1) | 58.4 (20.2) | 67.8 (23.0) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 40 / 54 / 84 | 46 / 60 / 103 |
| Skor en düşük–en yüksek | 18–43 | 31–159 | 31–145 |
| Uzunluk ort. (%99 / en çok) | 52.6 (60 / 60) | 76.3 (95 / 95) | 83.3 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.4 | %9.3 · 18.7 | %23.5 · 11.7 |
| Kusursuz oranı | %0.0 | %16.5 | %16.1 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 12.5 / 12.3 | 13.4 / 19.4 |
| 10 karoda doğan görev | 1.34 | 1.40 | 1.46 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.3 · %2.6 / %53.8 / %43.6 (2179) · %3.5 · 12.4 | %36.3 · %32.2 / %51.5 / %16.3 (3435) · %0.8 · 12.6 | %46.2 · %43.0 / %48.0 / %9.0 (3885) · %0.9 · 10.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.6 / %22.6 / %76.7 (159) · %0.0 · 21.0 | %23.8 · %19.8 / %45.7 / %34.5 (278) · %0.0 · 24.1 | %52.7 · %47.3 / %36.8 / %15.9 (315) · %0.0 · 17.5 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %51.3 / %48.7 (478) · %0.0 · 0.0 | %12.9 · %11.4 / %59.5 / %29.1 (560) · %0.0 · 19.5 | %20.5 · %18.5 / %62.6 / %18.9 (665) · %0.0 · 16.0 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %25.9 | %28.2 | %26.3 |
| Darboğaz: Üçgen | %22.9 | %22.7 | %23.8 |
| Darboğaz: Kare | %23.5 | %21.2 | %25.1 |
| Darboğaz: Artı | %27.7 | %28.0 | %24.9 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.6 | %36.3 | %33.9 |
| Skorun elektrikten gelen payı | %0.7 | %18.7 | %22.0 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.03 / 0.03 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.0 | %13.0 | %12.7 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.01; şans r² = 0.03; beceri ×2.21.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %0.3, Uyumcu ↔ ana bot aynı tohum r² 0.15):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 1.9 | 66/68/25/— |
| Erken 11–25 | %100.0 | 72.3 | 17.0 | %10.9 | 6.9 | 4.3 | 56/65/24/— |
| Orta 26–50 | %100.0 | 83.7 | 20.2 | %12.7 | 7.5 | 4.4 | 49/60/23/— |
| Geç 51–80 | %100.0 | 75.1 | 18.6 | %14.7 | 7.9 | 4.2 | 34/44/12/— |
| Uzun 81+ | %58.5 | 33.3 | 8.4 | %17.1 | 20.8 | 3.0 | 7/0/12/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %26.3 / Üçgen %23.8 / Kare %25.1 / Artı %24.9 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.21 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %46.2 (ham: tamam %43.0, düşen %48.0, sonda açık %9.0; 3885 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %52.7 (ham: tamam %47.3, düşen %36.8, sonda açık %15.9; 315 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %20.5 (ham: tamam %18.5, düşen %62.6, sonda açık %18.9; 665 görev; ayrıca 90 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.8 (15/1943) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.03 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.46 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.34 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.7 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %34.2 (1025), Hat %43.5 (85) | ikisi de ≥ %35.0 | UYARI |

## enerji-odul-3

Yumuşak Enerji kolaylaştığı için ödülü 3.

Değişiklik: enerjiOdul=3. Bot başına 400 oyun, tohum 1000–1399. Süre 81.9 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.6 (4.1) | 58.7 (20.1) | 70.8 (24.1) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 41 / 54 / 84 | 47 / 62 / 105 |
| Skor en düşük–en yüksek | 18–45 | 31–159 | 31–148 |
| Uzunluk ort. (%99 / en çok) | 52.6 (60 / 63) | 76.5 (95 / 95) | 85.0 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.4 | %9.0 · 18.5 | %28.0 · 10.0 |
| Kusursuz oranı | %0.0 | %16.5 | %16.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 12.6 / 12.4 | 13.6 / 21.1 |
| 10 karoda doğan görev | 1.34 | 1.41 | 1.48 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.3 · %2.6 / %53.7 / %43.6 (2190) · %3.4 · 12.2 | %36.2 · %32.1 / %51.6 / %16.2 (3475) · %0.8 · 12.5 | %45.6 · %42.6 / %48.9 / %8.5 (4089) · %0.7 · 10.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.6 / %22.6 / %76.7 (159) · %0.0 · 21.0 | %24.2 · %20.1 / %45.9 / %33.9 (283) · %0.0 · 23.6 | %52.2 · %46.6 / %39.0 / %14.3 (328) · %0.0 · 18.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.4 · %1.1 / %51.8 / %47.1 (473) · %0.0 · 10.6 | %18.6 · %16.5 / %56.9 / %26.7 (547) · %0.0 · 17.3 | %49.5 · %46.8 / %45.0 / %8.2 (620) · %0.0 · 13.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %25.9 | %28.3 | %25.0 |
| Darboğaz: Üçgen | %22.9 | %22.6 | %25.1 |
| Darboğaz: Kare | %23.5 | %20.8 | %23.3 |
| Darboğaz: Artı | %27.7 | %28.3 | %26.6 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.7 | %36.1 | %33.3 |
| Skorun elektrikten gelen payı | %0.7 | %18.8 | %23.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.02 / 0.01 | %0.05 / 0.04 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.0 | %13.0 | %12.8 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.01; şans r² = 0.02; beceri ×2.31.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %1.0, Uyumcu ↔ ana bot aynı tohum r² 0.15):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 2.0 | 67/71/64/— |
| Erken 11–25 | %100.0 | 72.4 | 17.1 | %10.9 | 6.9 | 4.4 | 56/72/55/— |
| Orta 26–50 | %100.0 | 83.9 | 20.2 | %12.7 | 7.4 | 4.7 | 49/61/55/— |
| Geç 51–80 | %100.0 | 75.4 | 18.6 | %14.5 | 8.0 | 4.4 | 35/39/35/— |
| Uzun 81+ | %65.5 | 33.2 | 8.4 | %17.2 | 21.5 | 2.9 | 5/0/5/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.0 / Üçgen %25.1 / Kare %23.3 / Artı %26.6 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.31 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %45.6 (ham: tamam %42.6, düşen %48.9, sonda açık %8.5; 4089 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %52.2 (ham: tamam %46.6, düşen %39.0, sonda açık %14.3; 328 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %49.5 (ham: tamam %46.8, düşen %45.0, sonda açık %8.2; 620 görev; ayrıca 145 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (13/2184) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.05 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.48 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.34 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.8 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %34.5 (1115), Hat %38.6 (88) | ikisi de ≥ %35.0 | UYARI |

## bayrak-odul-4

Bayrak ödülü yeniden genel ödül (4).

Değişiklik: bayrakOdul=4. Bot başına 400 oyun, tohum 1000–1399. Süre 80.4 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.7 (4.1) | 59.0 (20.3) | 72.9 (25.0) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 41 / 54 / 85 | 48 / 64 / 108 |
| Skor en düşük–en yüksek | 18–45 | 31–159 | 31–159 |
| Uzunluk ort. (%99 / en çok) | 52.7 (60 / 64) | 76.7 (95 / 95) | 85.6 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.3 | %9.5 · 18.3 | %32.3 · 9.4 |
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

## bayrak-odul-1

Değişiklik: bayrakOdul=1. Bot başına 400 oyun, tohum 1000–1399. Süre 79.1 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.7 (4.1) | 59.0 (20.3) | 72.9 (25.0) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 41 / 54 / 85 | 48 / 64 / 108 |
| Skor en düşük–en yüksek | 18–45 | 31–159 | 31–159 |
| Uzunluk ort. (%99 / en çok) | 52.7 (60 / 64) | 76.7 (95 / 95) | 85.6 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.3 | %9.5 · 18.3 | %32.3 · 9.4 |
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

## bayrak-odul-2-olasilik-50

Bayrak daha sık ama ucuz.

Değişiklik: bayrak=50. Bot başına 400 oyun, tohum 1000–1399. Süre 79.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.7 (4.1) | 61.7 (22.6) | 76.2 (25.8) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 41 / 55 / 97 | 47 / 69 / 112 |
| Skor en düşük–en yüksek | 18–45 | 31–159 | 31–153 |
| Uzunluk ort. (%99 / en çok) | 52.7 (62 / 64) | 78.2 (95 / 95) | 86.7 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.3 | %13.5 · 16.8 | %40.8 · 8.3 |
| Kusursuz oranı | %0.0 | %16.5 | %14.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 12.9 / 14.4 | 12.6 / 25.9 |
| 10 karoda doğan görev | 1.35 | 1.51 | 1.73 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.3 · %2.6 / %53.7 / %43.7 (2192) · %3.4 · 12.2 | %36.2 · %32.5 / %52.5 / %15.0 (3357) · %0.6 · 12.7 | %42.7 · %40.5 / %52.7 / %6.8 (4120) · %0.7 · 10.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.6 / %22.6 / %76.7 (159) · %0.0 · 21.0 | %22.2 · %18.5 / %50.9 / %30.5 (275) · %0.0 · 24.0 | %51.6 · %48.6 / %42.9 / %8.5 (331) · %0.0 · 17.1 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.4 · %1.1 / %51.6 / %47.3 (471) · %0.0 · 10.6 | %19.1 · %17.0 / %57.4 / %25.6 (535) · %0.0 · 17.9 | %49.8 · %47.1 / %45.8 / %7.1 (649) · %0.0 · 13.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %54.2 · %48.1 / %0.0 / %51.9 (27) · %23.1 · 18.7 | %81.7 · %75.8 / %0.0 / %24.2 (549) · %9.4 · 22.5 | %99.6 · %98.9 / %0.0 / %1.1 (914) · %21.1 · 4.4 |
| Darboğaz: Daire | %26.1 | %28.6 | %28.1 |
| Darboğaz: Üçgen | %22.4 | %21.3 | %23.5 |
| Darboğaz: Kare | %23.5 | %21.8 | %25.3 |
| Darboğaz: Artı | %28.0 | %28.4 | %23.1 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.6 | %35.7 | %31.9 |
| Skorun elektrikten gelen payı | %0.7 | %20.1 | %26.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.03 / 0.02 | %0.04 / 0.03 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.0 | %13.0 | %12.7 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.01; şans r² = 0.02; beceri ×2.48.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %4.0, Uyumcu ↔ ana bot aynı tohum r² 0.15):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 2.2 | 63/68/60/100 |
| Erken 11–25 | %100.0 | 72.2 | 17.0 | %10.9 | 6.8 | 4.9 | 54/63/48/100 |
| Orta 26–50 | %100.0 | 84.2 | 20.3 | %12.7 | 7.4 | 5.0 | 47/66/57/99 |
| Geç 51–80 | %100.0 | 75.5 | 18.6 | %14.4 | 7.9 | 4.6 | 32/44/43/99 |
| Uzun 81+ | %73.5 | 32.6 | 8.2 | %16.4 | 24.1 | 3.9 | 7/6/17/100 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %28.1 / Üçgen %23.5 / Kare %25.3 / Artı %23.1 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.48 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %42.7 (ham: tamam %40.5, düşen %52.7, sonda açık %6.8; 4120 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %51.6 (ham: tamam %48.6, düşen %42.9, sonda açık %8.5; 331 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %49.8 (ham: tamam %47.1, düşen %45.8, sonda açık %7.1; 649 görev; ayrıca 121 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %99.6 (ham: tamam %98.9, düşen %0.0, sonda açık %1.1; 914 görev) | %30.0–%85.0 | KALDI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (12/2135) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.04 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.47 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.34 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.7 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %32.1 (1140), Hat %43.9 (98) | ikisi de ≥ %35.0 | UYARI |

## odul-azalma-30

Görev ödülü her 30 konan karoda 1 azalır (en az 2).

Değişiklik: odulAzalmaAdim=30. Bot başına 400 oyun, tohum 1000–1399. Süre 76.3 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.6 (4.0) | 53.9 (15.0) | 61.7 (19.2) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 40 / 51 / 68 | 45 / 57 / 91 |
| Skor en düşük–en yüksek | 18–45 | 29–159 | 31–145 |
| Uzunluk ort. (%99 / en çok) | 52.6 (59 / 62) | 73.5 (95 / 95) | 80.9 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.4 | %2.5 · 21.5 | %10.5 · 14.1 |
| Kusursuz oranı | %0.0 | %16.3 | %16.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 12.0 / 9.6 | 12.9 / 16.3 |
| 10 karoda doğan görev | 1.34 | 1.41 | 1.47 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.3 · %2.7 / %53.8 / %43.6 (2187) · %3.4 · 12.2 | %37.0 · %32.2 / %48.9 / %19.0 (3353) · %0.8 · 12.4 | %47.7 · %43.7 / %45.1 / %11.2 (3862) · %0.7 · 10.4 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.6 / %22.8 / %76.6 (158) · %0.0 · 21.0 | %23.6 · %19.5 / %40.8 / %39.7 (262) · %0.0 · 22.6 | %55.7 · %47.9 / %33.2 / %18.9 (307) · %0.0 · 18.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.3 · %1.1 / %51.9 / %47.0 (472) · %0.0 · 10.6 | %18.7 · %16.2 / %52.2 / %31.6 (531) · %0.0 · 16.9 | %50.2 · %46.3 / %41.5 / %12.1 (602) · %0.0 · 12.9 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %25.8 | %28.3 | %25.8 |
| Darboğaz: Üçgen | %23.0 | %22.8 | %23.9 |
| Darboğaz: Kare | %23.4 | %20.5 | %23.4 |
| Darboğaz: Artı | %27.8 | %28.5 | %27.0 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.7 | %36.6 | %33.6 |
| Skorun elektrikten gelen payı | %0.7 | %16.9 | %18.1 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.02 / 0.01 | %0.01 / 0.01 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.0 | %12.9 | %12.6 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.01; şans r² = 0.03; beceri ×2.01.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %0.8, Uyumcu ↔ ana bot aynı tohum r² 0.18):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 2.0 | 67/71/64/— |
| Erken 11–25 | %100.0 | 72.4 | 17.1 | %10.9 | 6.9 | 4.5 | 56/72/54/— |
| Orta 26–50 | %100.0 | 83.9 | 20.2 | %12.7 | 7.4 | 4.2 | 49/60/55/— |
| Geç 51–80 | %100.0 | 75.9 | 18.7 | %14.5 | 8.0 | 3.4 | 35/38/34/— |
| Uzun 81+ | %48.0 | 35.8 | 9.1 | %17.5 | 17.3 | 2.3 | 5/—/—/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.8 / Üçgen %23.9 / Kare %23.4 / Artı %27.0 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.01 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %47.7 (ham: tamam %43.7, düşen %45.1, sonda açık %11.2; 3862 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %55.7 (ham: tamam %47.9, düşen %33.2, sonda açık %18.9; 307 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %50.2 (ham: tamam %46.3, düşen %41.5, sonda açık %12.1; 602 görev; ayrıca 135 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (12/2112) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.01 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.47 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.31 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.6 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %35.2 (972), Hat %38.2 (76) | ikisi de ≥ %35.0 | GEÇTİ |

## egri-hat-sabit

Hat görevi tabanı oyun boyunca 2 kalır.

Değişiklik: hatGorevAdim=100000. Bot başına 400 oyun, tohum 1000–1399. Süre 78.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.7 (4.1) | 59.0 (20.3) | 72.9 (25.0) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 41 / 54 / 85 | 48 / 64 / 108 |
| Skor en düşük–en yüksek | 18–45 | 31–159 | 31–159 |
| Uzunluk ort. (%99 / en çok) | 52.7 (60 / 64) | 76.7 (95 / 95) | 85.6 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.3 | %9.5 · 18.3 | %32.3 · 9.4 |
| Kusursuz oranı | %0.0 | %16.5 | %16.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 12.7 / 12.7 | 13.7 / 22.0 |
| 10 karoda doğan görev | 1.34 | 1.41 | 1.48 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.3 · %2.6 / %53.7 / %43.6 (2191) · %3.4 · 12.2 | %36.2 · %32.1 / %51.8 / %16.1 (3488) · %0.8 · 12.6 | %45.4 · %42.7 / %49.6 / %7.8 (4110) · %0.7 · 10.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.6 / %22.6 / %76.7 (159) · %0.0 · 21.0 | %23.9 · %20.1 / %46.1 / %33.8 (284) · %0.0 · 23.6 | %52.4 · %47.0 / %38.8 / %14.2 (330) · %0.0 · 18.1 |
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
| Uzun 81+ | %68.8 | 32.8 | 8.4 | %17.5 | 22.7 | 3.0 | 5/11/4/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.6 / Üçgen %25.4 / Kare %23.9 / Artı %26.1 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.38 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %45.4 (ham: tamam %42.7, düşen %49.6, sonda açık %7.8; 4110 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %52.4 (ham: tamam %47.0, düşen %38.8, sonda açık %14.2; 330 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %49.3 (ham: tamam %46.9, düşen %45.6, sonda açık %7.5; 625 görev; ayrıca 144 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (13/2202) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.06 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.48 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.34 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.8 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %34.8 (1136), Hat %38.6 (88) | ikisi de ≥ %35.0 | UYARI |

## egri-hat-taban-1

Hat görevi tabanı 1 (açılışta fazla kolay olduğu görülmüştü).

Değişiklik: hatGorevTaban=1. Bot başına 400 oyun, tohum 1000–1399. Süre 80.4 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.7 (4.0) | 60.1 (20.5) | 73.9 (25.1) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 41 / 55 / 89 | 48 / 66 / 111 |
| Skor en düşük–en yüksek | 18–45 | 31–159 | 34–153 |
| Uzunluk ort. (%99 / en çok) | 52.8 (60 / 64) | 77.8 (95 / 95) | 86.0 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.2 | %10.3 · 17.3 | %34.3 · 9.0 |
| Kusursuz oranı | %0.0 | %16.5 | %15.8 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 12.8 / 13.7 | 13.6 / 22.7 |
| 10 karoda doğan görev | 1.34 | 1.41 | 1.49 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.3 · %2.6 / %53.8 / %43.6 (2199) · %3.4 · 12.2 | %35.9 · %32.1 / %52.3 / %15.6 (3543) · %0.9 · 12.6 | %44.3 · %42.0 / %50.9 / %7.1 (4165) · %0.9 · 10.7 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %8.5 · %6.9 / %21.4 / %71.7 (159) · %0.0 · 11.9 | %53.8 · %47.2 / %31.6 / %21.2 (288) · %0.0 · 13.0 | %72.8 · %68.2 / %24.6 / %7.2 (333) · %0.0 · 8.2 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.3 · %1.1 / %51.8 / %47.1 (473) · %0.0 · 10.6 | %18.9 · %16.7 / %57.4 / %25.9 (556) · %0.0 · 17.9 | %50.1 · %47.5 / %45.4 / %7.1 (630) · %0.0 · 13.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %25.5 | %28.7 | %25.9 |
| Darboğaz: Üçgen | %23.1 | %21.4 | %23.6 |
| Darboğaz: Kare | %23.7 | %21.5 | %23.6 |
| Darboğaz: Artı | %27.7 | %28.3 | %26.9 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.7 | %36.0 | %33.4 |
| Skorun elektrikten gelen payı | %0.7 | %19.2 | %25.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.04 / 0.03 | %0.06 / 0.05 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.0 | %13.0 | %12.8 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.02; şans r² = 0.03; beceri ×2.41.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.0, Uyumcu ↔ ana bot aynı tohum r² 0.18):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 2.1 | 66/91/64/— |
| Erken 11–25 | %100.0 | 72.4 | 17.1 | %10.9 | 6.9 | 4.7 | 56/94/56/— |
| Orta 26–50 | %100.0 | 84.0 | 20.3 | %12.7 | 7.4 | 4.9 | 48/80/57/— |
| Geç 51–80 | %100.0 | 74.9 | 18.5 | %14.7 | 7.9 | 4.5 | 33/66/37/— |
| Uzun 81+ | %70.3 | 32.7 | 8.3 | %17.6 | 23.3 | 2.9 | 6/13/6/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.9 / Üçgen %23.6 / Kare %23.6 / Artı %26.9 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.41 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %44.3 (ham: tamam %42.0, düşen %50.9, sonda açık %7.1; 4165 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %72.8 (ham: tamam %68.2, düşen %24.6, sonda açık %7.2; 333 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %50.1 (ham: tamam %47.5, düşen %45.4, sonda açık %7.1; 630 görev; ayrıca 140 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (15/2274) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.06 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.49 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.34 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.8 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %32.7 (1170), Hat %66.0 (97) | ikisi de ≥ %35.0 | UYARI |

## egri-buyutme-adim-25

Büyütme tabanı her 25 karoda +1 (kural sürümü 5).

Değişiklik: buyutmeAdim=25. Bot başına 400 oyun, tohum 1000–1399. Süre 78.3 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.7 (4.0) | 57.8 (19.2) | 70.5 (24.5) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 40 / 54 / 83 | 47 / 62 / 108 |
| Skor en düşük–en yüksek | 18–43 | 29–159 | 31–147 |
| Uzunluk ort. (%99 / en çok) | 52.6 (60 / 60) | 75.9 (95 / 95) | 84.7 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.4 | %8.3 · 19.1 | %26.8 · 10.3 |
| Kusursuz oranı | %0.0 | %16.4 | %15.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 12.5 / 11.9 | 13.5 / 20.9 |
| 10 karoda doğan görev | 1.34 | 1.40 | 1.47 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.2 · %2.6 / %53.7 / %43.7 (2187) · %3.6 · 12.3 | %34.6 · %30.4 / %52.2 / %17.4 (3435) · %0.5 · 13.3 | %43.8 · %40.7 / %49.9 / %9.4 (4047) · %0.4 · 11.0 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.6 / %22.6 / %76.7 (159) · %0.0 · 21.0 | %24.1 · %20.0 / %44.4 / %35.6 (275) · %0.0 · 22.9 | %53.0 · %47.2 / %37.3 / %15.5 (322) · %0.0 · 18.1 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.4 · %1.1 / %51.8 / %47.1 (473) · %0.0 · 10.6 | %18.6 · %16.5 / %55.9 / %27.6 (544) · %0.0 · 17.0 | %49.0 · %46.6 / %45.6 / %7.8 (618) · %0.0 · 13.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %25.9 | %28.4 | %24.6 |
| Darboğaz: Üçgen | %22.9 | %21.8 | %25.5 |
| Darboğaz: Kare | %23.5 | %20.9 | %23.8 |
| Darboğaz: Artı | %27.7 | %28.8 | %26.1 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.7 | %36.2 | %33.2 |
| Skorun elektrikten gelen payı | %0.7 | %18.7 | %23.0 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.02 / 0.01 | %0.03 / 0.02 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.0 | %13.0 | %12.7 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.00; şans r² = 0.02; beceri ×2.30.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %1.5, Uyumcu ↔ ana bot aynı tohum r² 0.16):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 2.0 | 67/71/64/— |
| Erken 11–25 | %100.0 | 72.4 | 17.1 | %10.9 | 6.9 | 4.5 | 56/70/55/— |
| Orta 26–50 | %100.0 | 83.8 | 20.2 | %12.7 | 7.4 | 4.7 | 46/62/54/— |
| Geç 51–80 | %100.0 | 75.3 | 18.6 | %14.6 | 8.0 | 4.3 | 31/37/36/— |
| Uzun 81+ | %65.3 | 33.7 | 8.5 | %16.8 | 21.7 | 2.8 | 4/—/0/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.6 / Üçgen %25.5 / Kare %23.8 / Artı %26.1 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.30 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %43.8 (ham: tamam %40.7, düşen %49.9, sonda açık %9.4; 4047 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %53.0 (ham: tamam %47.2, düşen %37.3, sonda açık %15.5; 322 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %49.0 (ham: tamam %46.6, düşen %45.6, sonda açık %7.8; 618 görev; ayrıca 136 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.3 (7/2087) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.03 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.47 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.35 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.7 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %30.5 (1068), Hat %36.8 (87) | ikisi de ≥ %35.0 | UYARI |

## egri-buyutme-adim-60

Değişiklik: buyutmeAdim=60. Bot başına 400 oyun, tohum 1000–1399. Süre 79.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.7 (4.1) | 59.5 (20.8) | 73.4 (25.4) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 41 / 55 / 88 | 48 / 63 / 109 |
| Skor en düşük–en yüksek | 18–45 | 31–159 | 31–159 |
| Uzunluk ort. (%99 / en çok) | 52.7 (60 / 64) | 77.1 (95 / 95) | 85.9 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.3 | %10.3 · 17.9 | %32.8 · 9.1 |
| Kusursuz oranı | %0.0 | %16.5 | %16.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 12.7 / 13.1 | 13.8 / 22.5 |
| 10 karoda doğan görev | 1.34 | 1.41 | 1.48 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.3 · %2.6 / %53.7 / %43.6 (2191) · %3.4 · 12.2 | %37.1 · %33.1 / %51.4 / %15.5 (3512) · %1.0 · 12.3 | %46.4 · %43.7 / %48.7 / %7.6 (4134) · %1.1 · 10.2 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.6 / %22.6 / %76.7 (159) · %0.0 · 21.0 | %23.8 · %20.0 / %47.0 / %33.0 (285) · %0.0 · 23.6 | %51.5 · %46.4 / %40.7 / %12.9 (334) · %0.0 · 18.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.3 · %1.1 / %51.8 / %47.1 (473) · %0.0 · 10.6 | %18.7 · %16.7 / %57.3 / %26.0 (550) · %0.0 · 17.1 | %49.1 · %46.5 / %45.7 / %7.8 (626) · %0.0 · 13.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %25.9 | %28.9 | %24.0 |
| Darboğaz: Üçgen | %22.9 | %21.7 | %25.5 |
| Darboğaz: Kare | %23.5 | %20.8 | %25.3 |
| Darboğaz: Artı | %27.7 | %28.6 | %25.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.7 | %36.1 | %33.1 |
| Skorun elektrikten gelen payı | %0.7 | %19.1 | %24.5 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.03 / 0.02 | %0.08 / 0.06 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.0 | %13.0 | %12.8 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.01; şans r² = 0.03; beceri ×2.39.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %1.0, Uyumcu ↔ ana bot aynı tohum r² 0.12):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 2.0 | 67/71/65/— |
| Erken 11–25 | %100.0 | 72.4 | 17.1 | %10.9 | 6.9 | 4.5 | 56/70/55/— |
| Orta 26–50 | %100.0 | 83.9 | 20.2 | %12.7 | 7.4 | 4.8 | 50/61/55/— |
| Geç 51–80 | %100.0 | 75.1 | 18.5 | %14.5 | 8.0 | 4.5 | 37/41/34/— |
| Uzun 81+ | %71.0 | 32.9 | 8.3 | %17.3 | 22.6 | 3.3 | 9/0/8/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.0 / Üçgen %25.5 / Kare %25.3 / Artı %25.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.39 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %46.4 (ham: tamam %43.7, düşen %48.7, sonda açık %7.6; 4134 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %51.5 (ham: tamam %46.4, düşen %40.7, sonda açık %12.9; 334 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %49.1 (ham: tamam %46.5, düşen %45.7, sonda açık %7.8; 626 görev; ayrıca 146 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.9 (20/2251) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.08 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.48 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.35 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.8 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %36.7 (1159), Hat %41.1 (90) | ikisi de ≥ %35.0 | GEÇTİ |

## egri-buyutme-sabit

Büyütme tabanı oyun boyunca 4 kalır.

Değişiklik: buyutmeAdim=100000. Bot başına 400 oyun, tohum 1000–1399. Süre 79.0 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.7 (4.1) | 59.9 (21.2) | 74.6 (25.6) |
| Skor %10 / ortanca / %90 | 26 / 30 / 36 | 41 / 55 / 90 | 48 / 66 / 111 |
| Skor en düşük–en yüksek | 18–45 | 31–159 | 31–159 |
| Uzunluk ort. (%99 / en çok) | 52.7 (60 / 64) | 77.4 (95 / 95) | 86.2 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 42.3 | %10.8 · 17.6 | %35.0 · 8.8 |
| Kusursuz oranı | %0.0 | %16.5 | %16.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 12.8 / 13.4 | 13.8 / 23.0 |
| 10 karoda doğan görev | 1.34 | 1.41 | 1.49 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.3 · %2.6 / %53.7 / %43.6 (2191) · %3.4 · 12.2 | %37.6 · %33.8 / %51.3 / %14.9 (3528) · %1.1 · 12.1 | %47.2 · %44.5 / %48.2 / %7.3 (4162) · %1.2 · 9.8 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.6 / %22.6 / %76.7 (159) · %0.0 · 21.0 | %23.8 · %19.9 / %47.2 / %32.9 (286) · %0.0 · 23.6 | %52.0 · %46.5 / %40.2 / %13.2 (333) · %0.0 · 18.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.3 · %1.1 / %51.8 / %47.1 (473) · %0.0 · 10.6 | %18.8 · %16.8 / %57.4 / %25.7 (552) · %0.0 · 17.5 | %48.8 · %46.1 / %45.9 / %8.0 (636) · %0.0 · 13.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Darboğaz: Daire | %25.9 | %28.2 | %24.4 |
| Darboğaz: Üçgen | %22.9 | %21.5 | %25.8 |
| Darboğaz: Kare | %23.5 | %21.2 | %25.4 |
| Darboğaz: Artı | %27.7 | %29.2 | %24.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.7 | %36.1 | %32.9 |
| Skorun elektrikten gelen payı | %0.7 | %19.2 | %25.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.03 / 0.02 | %0.07 / 0.05 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.0 | %13.0 | %12.8 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.01; şans r² = 0.02; beceri ×2.43.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.3, Uyumcu ↔ ana bot aynı tohum r² 0.11):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.5 | %6.2 | 4.3 | 2.0 | 67/71/65/— |
| Erken 11–25 | %100.0 | 72.4 | 17.1 | %10.9 | 6.9 | 4.5 | 56/70/55/— |
| Orta 26–50 | %100.0 | 83.9 | 20.2 | %12.7 | 7.4 | 4.8 | 50/61/55/— |
| Geç 51–80 | %100.0 | 75.1 | 18.5 | %14.5 | 8.0 | 4.7 | 39/42/33/— |
| Uzun 81+ | %72.8 | 32.8 | 8.3 | %17.3 | 23.4 | 3.4 | 14/0/13/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.4 / Üçgen %25.8 / Kare %25.4 / Artı %24.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.43 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %47.2 (ham: tamam %44.5, düşen %48.2, sonda açık %7.3; 4162 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %52.0 (ham: tamam %46.5, düşen %40.2, sonda açık %13.2; 333 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %48.8 (ham: tamam %46.1, düşen %45.9, sonda açık %8.0; 636 görev; ayrıca 143 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D5 Anında tamamlanan görev (bayrak hariç) | %1.0 (23/2302) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.07 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.83 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.49 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.34 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.8 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %38.9 (1176), Hat %41.6 (89) | ikisi de ≥ %35.0 | GEÇTİ |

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
