# Denge laboratuvarı raporu

Tarih: 2026-11-19. Senaryo dosyası: `claude/Denge/Senaryolar.ini`. 54 senaryo, 162000 bot oyunu, 871 sn. Kural sürümü 7.

Ana bot: Planlayıcı (görev ve kusursuzu önceden gören iyi oyuncu); Rastgele alt sınır, Uyumcu orta. Bütün botlar ve senaryolar aynı tohumlarla oynar (eşli karşılaştırma). Denetimlerin eşikleri `BalanceTargets` içinde; tanımlar raporun sonunda.

## Özet

| Senaryo | Değişiklik | Skor (ana) | Δ taban | Rastgele | Beceri × | Şans r² | Uzunluk | Görev başarısı B/H/E/Bay | Darboğaz en az–en çok | Geçti/Uyarı/Kaldı |
|---|---|---|---|---|---|---|---|---|---|---|
| taban | — | 58.0 | — | 25.9 | 2.24 | 0.02 | 80.8 | 53/73/58/94 | %22.9–%26.8 | 14/1/0 |
| kural-5 | buyutmeAdim=25, hatGorevAdim=40 | 56.9 | -1.0 | 25.9 | 2.20 | 0.02 | 79.6 | 52/67/58/94 | %22.9–%27.4 | 14/1/0 |
| kural-4 | bayrakOdul=-1, buyutmeAdim=25, enerjiKosul=0, hatGorevAdim=40 | 56.9 | -1.0 | 25.9 | 2.20 | 0.02 | 79.0 | 52/67/20/93 | %23.1–%28.0 | 13/2/0 |
| eski-taban | bayrak=50, bayrakOdul=-1, buyutmeAdim=25, deste=40, desteDengesi=0, enerjiKosul=0, gorevOdul=5, hatGorevAdim=40 | 57.9 | -0.1 | 19.1 | 3.02 | 0.02 | 87.4 | 51/62/18/93 | %23.2–%26.3 | 10/4/1 |
| deste-30 | deste=30 | 34.7 | -23.3 | 16.5 | 2.10 | 0.04 | 51.5 | 56/65/54/94 | %22.9–%26.9 | 11/4/0 |
| deste-50 | deste=50 | 66.2 | +8.2 | 29.2 | 2.27 | 0.02 | 90.6 | 52/74/60/94 | %23.6–%27.0 | 14/1/0 |
| deste-60 | deste=60 | 82.5 | +24.6 | 35.7 | 2.31 | 0.03 | 110.2 | 52/74/62/93 | %23.7–%26.7 | 14/1/0 |
| deste-dengesi-0 | desteDengesi=0 | 52.6 | -5.3 | 21.9 | 2.40 | 0.09 | 81.7 | 53/71/61/94 | %23.8–%26.6 | 14/1/0 |
| deste-dengesi-100 | desteDengesi=100 | 58.5 | +0.6 | 27.1 | 2.16 | 0.02 | 80.2 | 52/72/60/93 | %24.6–%25.5 | 14/1/0 |
| tek-tip-agir | tipSayisiAgirlik=10,65,17,6,2 | 53.2 | -4.8 | 23.8 | 2.23 | 0.06 | 84.6 | 58/62/50/92 | %23.8–%25.6 | 13/2/0 |
| cok-tip-agir | tipSayisiAgirlik=5,35,35,18,7 | 69.2 | +11.3 | 30.0 | 2.30 | 0.02 | 78.0 | 46/76/68/94 | %23.5–%26.2 | 13/2/0 |
| notr-az | tipSayisiAgirlik=4,52,30,11,3 | 64.8 | +6.8 | 28.1 | 2.31 | 0.02 | 82.9 | 53/72/59/93 | %22.1–%27.4 | 14/1/0 |
| simsek-az | tipAgirlik=0,22,22,22,22,6,6 | 55.7 | -2.3 | 27.1 | 2.05 | 0.03 | 80.5 | 54/71/45/94 | %24.0–%26.1 | 14/1/0 |
| simsek-cok | tipAgirlik=0,19,19,19,19,18,6 | 60.0 | +2.0 | 23.7 | 2.53 | 0.03 | 81.5 | 52/71/69/92 | %22.8–%26.4 | 14/1/0 |
| hat-yok | tipAgirlik=0,21,21,21,21,10,0 | 74.6 | +16.7 | 28.1 | 2.66 | 0.02 | 91.1 | 59/—/68/100 | %24.2–%25.5 | 12/1/1 |
| hat-az | tipAgirlik=0,21,21,21,21,10,3 | 62.4 | +4.4 | 26.9 | 2.32 | 0.01 | 82.5 | 55/55/62/95 | %22.8–%26.5 | 14/1/0 |
| hat-cok | tipAgirlik=0,20,20,20,20,10,12 | 52.5 | -5.4 | 23.9 | 2.19 | 0.03 | 81.1 | 49/83/55/90 | %24.1–%25.6 | 13/2/0 |
| hat-kenar-1-2 | hatKenarEnCok=2 | 59.8 | +1.8 | 26.1 | 2.29 | 0.03 | 82.6 | 54/55/61/98 | %22.5–%26.9 | 14/0/1 |
| hat-kenar-2-4 | hatKenarEnAz=2, hatKenarEnCok=4 | 54.6 | -3.4 | 25.7 | 2.12 | 0.04 | 77.9 | 50/86/58/83 | %24.2–%27.0 | 13/2/0 |
| bolunme-0 | bolunme=0 | 58.5 | +0.6 | 26.0 | 2.25 | 0.03 | 82.0 | 54/69/61/93 | %23.7–%27.8 | 14/1/0 |
| bolunme-30 | bolunme=30 | 54.4 | -3.6 | 25.7 | 2.12 | 0.04 | 77.7 | 50/67/56/93 | %22.4–%27.4 | 14/1/0 |
| gorev-10 | gorevOlasilik=10 | 46.5 | -11.4 | 25.7 | 1.81 | 0.05 | 65.9 | 53/69/59/93 | %23.3–%27.2 | 14/1/0 |
| gorev-15 | gorevOlasilik=15 | 51.8 | -6.2 | 25.8 | 2.00 | 0.03 | 72.9 | 53/70/58/93 | %23.7–%27.4 | 14/1/0 |
| gorev-25 | gorevOlasilik=25 | 65.4 | +7.5 | 26.0 | 2.52 | 0.02 | 89.9 | 53/72/60/93 | %22.2–%28.2 | 13/2/0 |
| gorev-30 | gorevOlasilik=30 | 71.9 | +13.9 | 26.0 | 2.76 | 0.01 | 98.6 | 52/71/61/93 | %23.8–%26.6 | 13/2/0 |
| gorev-azalma-70 | gorevAzalma=70 | 53.7 | -4.3 | 25.9 | 2.07 | 0.03 | 75.2 | 55/73/59/94 | %22.7–%28.3 | 14/1/0 |
| gorev-azalma-95 | gorevAzalma=95 | 64.4 | +6.4 | 26.0 | 2.48 | 0.02 | 88.9 | 52/71/59/92 | %23.6–%28.2 | 13/2/0 |
| buyutme-taban-3 | buyutmeTaban=3 | 60.9 | +2.9 | 26.0 | 2.34 | 0.02 | 84.5 | 57/72/59/93 | %23.3–%26.2 | 14/1/0 |
| buyutme-taban-5 | buyutmeTaban=5 | 56.1 | -1.9 | 25.8 | 2.17 | 0.02 | 78.4 | 49/73/58/91 | %22.3–%27.1 | 14/1/0 |
| buyutme-adim-15 | buyutmeAdim=15 | 55.3 | -2.6 | 25.9 | 2.14 | 0.02 | 77.4 | 49/72/57/92 | %22.9–%27.5 | 13/2/0 |
| buyutme-adim-30 | buyutmeAdim=30 | 57.5 | -0.5 | 25.9 | 2.22 | 0.02 | 80.2 | 52/73/57/93 | %23.2–%26.7 | 14/1/0 |
| odul-3 | gorevOdul=3 | 50.7 | -7.2 | 25.8 | 1.96 | 0.03 | 71.9 | 54/73/57/94 | %21.9–%27.1 | 14/1/0 |
| odul-5 | gorevOdul=5 | 67.8 | +9.8 | 26.0 | 2.61 | 0.01 | 92.4 | 53/73/60/94 | %23.5–%26.5 | 12/3/0 |
| odul-6 | gorevOdul=6 | 79.8 | +21.8 | 26.0 | 3.06 | 0.01 | 106.6 | 52/73/61/94 | %23.3–%26.0 | 12/2/1 |
| hat-gorev-1 | hatGorevTaban=1 | 59.2 | +1.2 | 26.0 | 2.27 | 0.02 | 82.4 | 52/92/58/92 | %22.5–%28.2 | 13/2/0 |
| hat-gorev-3 | hatGorevTaban=3 | 57.2 | -0.7 | 25.9 | 2.21 | 0.02 | 79.7 | 53/51/59/95 | %22.1–%27.3 | 14/0/1 |
| hat-gorev-adim-25 | hatGorevAdim=25 | 57.4 | -0.5 | 25.9 | 2.22 | 0.02 | 80.0 | 53/58/58/95 | %22.5–%27.0 | 13/1/1 |
| enerji-gorev-0 | enerjiGorev=0 | 57.6 | -0.4 | 25.9 | 2.22 | 0.02 | 80.6 | 53/73/—/94 | %21.6–%27.5 | 13/1/0 |
| enerji-gorev-40 | enerjiGorev=40 | 58.5 | +0.6 | 25.9 | 2.26 | 0.03 | 81.3 | 53/73/58/92 | %23.5–%27.3 | 14/1/0 |
| bayrak-50 | bayrak=50 | 59.0 | +1.0 | 25.9 | 2.28 | 0.01 | 82.5 | 52/76/57/93 | %23.7–%28.3 | 13/2/0 |
| bayrak-75 | bayrak=75 | 58.8 | +0.9 | 25.9 | 2.27 | 0.01 | 83.0 | 51/72/56/92 | %22.8–%28.8 | 13/2/0 |
| enerji-150 | enerji=150 | 53.6 | -4.3 | 25.8 | 2.08 | 0.03 | 80.6 | 53/74/58/93 | %23.3–%26.5 | 14/1/0 |
| enerji-300 | enerji=300 | 64.8 | +6.8 | 26.1 | 2.49 | 0.02 | 80.7 | 53/73/58/94 | %22.0–%27.4 | 13/2/0 |
| enerji-aktif | enerjiKosul=0 | 55.4 | -2.6 | 25.9 | 2.14 | 0.02 | 77.0 | 53/73/21/94 | %22.6–%27.9 | 13/2/0 |
| enerji-odul-3 | enerjiOdul=3 | 56.9 | -1.1 | 25.9 | 2.20 | 0.03 | 79.5 | 53/74/58/94 | %23.0–%27.1 | 14/1/0 |
| bayrak-odul-4 | bayrakOdul=4 | 61.6 | +3.6 | 25.9 | 2.38 | 0.02 | 84.9 | 52/72/59/94 | %22.5–%26.5 | 13/2/0 |
| bayrak-odul-1 | bayrakOdul=1 | 56.3 | -1.6 | 25.9 | 2.17 | 0.02 | 78.8 | 53/73/58/93 | %21.6–%27.9 | 14/1/0 |
| bayrak-odul-2-olasilik-50 | bayrak=50 | 59.0 | +1.0 | 25.9 | 2.28 | 0.01 | 82.5 | 52/76/57/93 | %23.7–%28.3 | 13/2/0 |
| odul-azalma-30 | odulAzalmaAdim=30 | 51.9 | -6.0 | 25.9 | 2.01 | 0.04 | 73.5 | 53/74/57/94 | %21.6–%27.8 | 14/1/0 |
| egri-hat-sabit | hatGorevAdim=100000 | 58.0 | 0.0 | 25.9 | 2.24 | 0.02 | 80.8 | 53/74/58/94 | %22.9–%26.7 | 14/1/0 |
| egri-hat-taban-1 | hatGorevTaban=1 | 59.2 | +1.2 | 26.0 | 2.27 | 0.02 | 82.4 | 52/92/58/92 | %22.5–%28.2 | 13/2/0 |
| egri-buyutme-adim-25 | buyutmeAdim=25 | 57.1 | -0.9 | 25.9 | 2.20 | 0.02 | 79.8 | 51/73/58/93 | %23.2–%27.5 | 14/1/0 |
| egri-buyutme-adim-60 | buyutmeAdim=60 | 59.0 | +1.0 | 25.9 | 2.28 | 0.02 | 82.0 | 54/73/58/94 | %22.8–%27.3 | 14/1/0 |
| egri-buyutme-sabit | buyutmeAdim=100000 | 59.7 | +1.7 | 25.9 | 2.30 | 0.02 | 82.6 | 55/73/58/94 | %22.3–%27.6 | 14/1/0 |

## taban

Bugünkü ayarlar (kural sürümü 7, Kahire beşgeni): Paket G (deste 45, deste dengesi %50, ödül 4, bayrak %25) + kural paketi 1 (yumuşak Enerji, bayrak ödülü 2) + eğri paketi (büyütme tabanı 4, +1/40; hat görevi tabanı 2, +1/80); görev %20 (×0,85), enerji %200.

Değişiklik: —. Bot başına 1000 oyun, tohum 1000–1999. Süre 18.7 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.9 (3.9) | 48.2 (13.9) | 58.0 (17.3) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 33 / 46 / 66 | 38 / 55 / 83 |
| Skor en düşük–en yüksek | 12–42 | 20–118 | 23–135 |
| Uzunluk ort. (%99 / en çok) | 45.5 (51 / 57) | 66.3 (102 / 131) | 80.8 (125 / 155) |
| Kusursuz oranı | %0.0 | %16.1 | %16.2 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 10.7 / 10.6 | 13.1 / 22.7 |
| 10 karoda doğan görev | 1.34 | 1.38 | 1.51 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %2.0 / %40.3 / %57.7 (4804) · %2.1 · 11.3 | %39.7 · %32.4 / %31.6 / %36.0 (7013) · %0.4 · 12.5 | %52.6 · %45.1 / %30.6 / %24.3 (9063) · %0.5 · 11.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.5 / %1.3 / %98.1 (372) · %0.0 · 5.5 | %31.2 · %24.5 / %5.9 / %69.7 (511) · %0.0 · 23.5 | %73.3 · %61.0 / %7.1 / %31.8 (672) · %0.0 · 19.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.7 / %40.1 / %58.2 (916) · %0.0 · 18.1 | %19.0 · %15.5 / %33.0 / %51.4 (1023) · %0.0 · 17.1 | %58.0 · %51.1 / %25.9 / %23.0 (1324) · %0.0 · 13.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %47.4 · %37.5 / %0.0 / %62.5 (24) · %11.1 · 19.4 | %36.9 · %30.8 / %0.0 / %69.2 (597) · %14.1 · 18.6 | %93.6 · %90.7 / %0.0 / %9.3 (1129) · %13.5 · 5.7 |
| Darboğaz: Daire | %26.4 | %26.3 | %26.8 |
| Darboğaz: Üçgen | %23.6 | %24.3 | %22.9 |
| Darboğaz: Kare | %25.4 | %24.5 | %26.0 |
| Darboğaz: Artı | %24.6 | %24.9 | %24.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.1 | %36.6 | %34.1 |
| Skorun elektrikten gelen payı | %0.8 | %16.9 | %14.9 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.3 | %13.0 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.1; deste r² = 0.02; şans r² = 0.02; beceri ×2.24.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.0, Uyumcu ↔ ana bot aynı tohum r² 0.20):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.7 | %7.0 | 4.2 | 2.0 | 65/88/64/97 |
| Erken 11–25 | %100.0 | 81.7 | 19.4 | %11.6 | 6.9 | 4.6 | 59/80/57/98 |
| Orta 26–50 | %100.0 | 117.2 | 28.5 | %13.1 | 7.4 | 4.9 | 52/72/57/91 |
| Geç 51–80 | %99.1 | 152.9 | 37.5 | %13.9 | 8.0 | 4.8 | 41/63/54/91 |
| Uzun 81+ | %46.0 | 187.1 | 45.7 | %13.7 | 8.4 | 4.3 | 29/—/54/97 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %26.8 / Üçgen %22.9 / Kare %26.0 / Artı %24.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.24 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %52.6 (ham: tamam %45.1, düşen %30.6, sonda açık %24.3; 9063 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %73.3 (ham: tamam %61.0, düşen %7.1, sonda açık %31.8; 672 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %58.0 (ham: tamam %51.1, düşen %25.9, sonda açık %23.0; 1324 görev; ayrıca 320 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.6 (ham: tamam %90.7, düşen %0.0, sonda açık %9.3; 1129 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (21/5174) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.78 (125 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %41.1 (1699), Hat %63.1 (103) | ikisi de ≥ %35.0 | GEÇTİ |

## kural-5

Kural sürümü 5 (eğri paketi öncesi): büyütme tabanı +1/25, hat görevi tabanı +1/40.

Değişiklik: buyutmeAdim=25, hatGorevAdim=40. Bot başına 1000 oyun, tohum 1000–1999. Süre 17.1 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.9 (3.9) | 47.7 (13.5) | 56.9 (16.5) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 33 / 45 / 66 | 37 / 55 / 81 |
| Skor en düşük–en yüksek | 12–42 | 20–109 | 23–122 |
| Uzunluk ort. (%99 / en çok) | 45.5 (51 / 57) | 65.6 (99 / 131) | 79.6 (129 / 146) |
| Kusursuz oranı | %0.0 | %16.0 | %16.2 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 10.5 / 10.1 | 12.9 / 21.7 |
| 10 karoda doğan görev | 1.34 | 1.37 | 1.50 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %1.9 / %40.3 / %57.8 (4802) · %2.2 · 11.5 | %38.5 · %31.3 / %31.8 / %36.9 (6940) · %0.4 · 12.9 | %51.6 · %44.1 / %30.7 / %25.3 (8873) · %0.4 · 11.8 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.5 / %1.3 / %98.1 (372) · %0.0 · 5.5 | %29.6 · %23.1 / %6.1 / %70.8 (506) · %0.0 · 23.7 | %66.7 · %54.9 / %8.0 / %37.1 (652) · %0.0 · 21.2 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.7 / %40.1 / %58.2 (916) · %0.0 · 18.1 | %18.9 · %15.5 / %33.1 / %51.4 (1010) · %0.0 · 16.8 | %57.6 · %51.2 / %26.2 / %22.6 (1304) · %0.0 · 13.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %47.4 · %37.5 / %0.0 / %62.5 (24) · %11.1 · 19.4 | %37.2 · %31.3 / %0.0 / %68.7 (565) · %13.6 · 19.1 | %93.6 · %90.2 / %0.0 / %9.8 (1078) · %13.4 · 5.5 |
| Darboğaz: Daire | %26.3 | %26.3 | %27.4 |
| Darboğaz: Üçgen | %23.6 | %24.2 | %22.9 |
| Darboğaz: Kare | %25.5 | %24.5 | %25.8 |
| Darboğaz: Artı | %24.6 | %24.9 | %23.9 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.1 | %36.7 | %34.2 |
| Skorun elektrikten gelen payı | %0.8 | %16.9 | %14.9 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.3 | %13.0 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.1; deste r² = 0.01; şans r² = 0.02; beceri ×2.20.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.9, Uyumcu ↔ ana bot aynı tohum r² 0.20):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.7 | %7.0 | 4.2 | 2.0 | 65/88/64/96 |
| Erken 11–25 | %100.0 | 81.7 | 19.4 | %11.6 | 6.9 | 4.6 | 59/80/56/98 |
| Orta 26–50 | %100.0 | 117.2 | 28.5 | %13.1 | 7.4 | 4.8 | 50/64/58/91 |
| Geç 51–80 | %99.1 | 152.8 | 37.5 | %13.9 | 8.1 | 4.7 | 39/35/54/92 |
| Uzun 81+ | %41.9 | 188.0 | 45.8 | %13.4 | 8.2 | 4.2 | 27/—/46/94 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %27.4 / Üçgen %22.9 / Kare %25.8 / Artı %23.9 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.20 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %51.6 (ham: tamam %44.1, düşen %30.7, sonda açık %25.3; 8873 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %66.7 (ham: tamam %54.9, düşen %8.0, sonda açık %37.1; 652 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %57.6 (ham: tamam %51.2, düşen %26.2, sonda açık %22.6; 1304 görev; ayrıca 313 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.6 (ham: tamam %90.2, düşen %0.0, sonda açık %9.8; 1078 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.3 (15/4938) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.87 (129 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.36 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %38.7 (1567), Hat %35.2 (88) | ikisi de ≥ %35.0 | GEÇTİ |

## kural-4

Kural sürümü 4 (Paket G, kural paketi 1 öncesi): aktif Şimşek gerekir, bayrak ödülü genel ödül.

Değişiklik: bayrakOdul=-1, buyutmeAdim=25, enerjiKosul=0, hatGorevAdim=40. Bot başına 1000 oyun, tohum 1000–1999. Süre 13.6 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.9 (3.9) | 47.8 (13.7) | 56.9 (17.8) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 33 / 46 / 67 | 36 / 54 / 81 |
| Skor en düşük–en yüksek | 12–45 | 20–124 | 23–132 |
| Uzunluk ort. (%99 / en çok) | 45.4 (50 / 61) | 65.8 (103 / 131) | 79.0 (133 / 166) |
| Kusursuz oranı | %0.0 | %16.0 | %16.2 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.4 | 10.5 / 10.3 | 12.8 / 21.2 |
| 10 karoda doğan görev | 1.34 | 1.37 | 1.47 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.6 · %1.9 / %40.3 / %57.8 (4791) · %2.2 · 11.4 | %38.3 · %31.2 / %32.1 / %36.8 (6886) · %0.4 · 12.9 | %51.5 · %44.0 / %31.3 / %24.6 (8591) · %0.3 · 11.8 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.5 / %1.3 / %98.1 (372) · %0.0 · 5.5 | %29.4 · %23.4 / %6.4 / %70.3 (501) · %0.0 · 23.8 | %67.0 · %55.3 / %8.3 / %36.4 (640) · %0.0 · 21.0 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.1 · %0.1 / %40.4 / %59.5 (920) · %0.0 · 10.0 | %15.9 · %12.9 / %32.6 / %54.5 (1055) · %0.0 · 20.7 | %19.6 · %16.6 / %33.9 / %49.5 (1351) · %0.0 · 18.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %47.4 · %37.5 / %0.0 / %62.5 (24) · %11.1 · 19.4 | %37.4 · %31.5 / %0.0 / %68.5 (556) · %13.7 · 19.0 | %93.2 · %90.2 / %0.0 / %9.8 (1041) · %12.4 · 5.4 |
| Darboğaz: Daire | %26.3 | %26.4 | %28.0 |
| Darboğaz: Üçgen | %23.4 | %24.3 | %23.1 |
| Darboğaz: Kare | %25.6 | %24.6 | %25.0 |
| Darboğaz: Artı | %24.7 | %24.6 | %24.0 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %36.6 | %34.0 |
| Skorun elektrikten gelen payı | %0.8 | %17.0 | %15.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.3 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.1; deste r² = 0.01; şans r² = 0.02; beceri ×2.20.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.5, Uyumcu ↔ ana bot aynı tohum r² 0.20):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.7 | %7.0 | 4.2 | 2.0 | 65/88/27/96 |
| Erken 11–25 | %100.0 | 81.7 | 19.4 | %11.6 | 6.9 | 4.6 | 58/79/21/98 |
| Orta 26–50 | %100.0 | 117.1 | 28.4 | %13.1 | 7.4 | 4.7 | 49/61/17/91 |
| Geç 51–80 | %98.7 | 152.5 | 37.3 | %13.8 | 8.1 | 4.7 | 39/46/13/92 |
| Uzun 81+ | %39.9 | 189.1 | 46.0 | %13.2 | 8.5 | 4.2 | 28/—/17/90 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %28.0 / Üçgen %23.1 / Kare %25.0 / Artı %24.0 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.20 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %51.5 (ham: tamam %44.0, düşen %31.3, sonda açık %24.6; 8591 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %67.0 (ham: tamam %55.3, düşen %8.3, sonda açık %36.4; 640 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %19.6 (ham: tamam %16.6, düşen %33.9, sonda açık %49.5; 1351 görev; ayrıca 243 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.2 (ham: tamam %90.2, düşen %0.0, sonda açık %9.8; 1041 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.3 (12/4362) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.96 (133 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.34 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.31 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %38.9 (1468), Hat %46.3 (82) | ikisi de ≥ %35.0 | GEÇTİ |

## eski-taban

Paket G öncesi (kural sürümü 3): deste 40, deste dengesi yok, ödül 5, bayrak %50, aktif Şimşek, bayrak ödülü genel.

Değişiklik: bayrak=50, bayrakOdul=-1, buyutmeAdim=25, deste=40, desteDengesi=0, enerjiKosul=0, gorevOdul=5, hatGorevAdim=40. Bot başına 1000 oyun, tohum 1000–1999. Süre 15.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 19.1 (4.7) | 41.7 (18.4) | 57.9 (27.6) |
| Skor %10 / ortanca / %90 | 13 / 19 / 25 | 24 / 38 / 65 | 29 / 53 / 93 |
| Skor en düşük–en yüksek | 5–41 | 8–184 | 9–237 |
| Uzunluk ort. (%99 / en çok) | 40.6 (50 / 60) | 64.5 (123 / 165) | 87.4 (184 / 313) |
| Kusursuz oranı | %0.0 | %17.0 | %16.3 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 11.0 / 13.6 | 14.3 / 33.1 |
| 10 karoda doğan görev | 1.39 | 1.41 | 1.55 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.1 · %2.2 / %38.5 / %59.3 (4389) · %2.1 · 9.8 | %39.1 · %31.8 / %31.6 / %36.6 (6542) · %0.1 · 12.7 | %50.9 · %43.9 / %32.3 / %23.8 (9202) · %0.4 · 12.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.1 · %0.6 / %1.2 / %98.2 (336) · %0.0 · 5.5 | %31.0 · %24.5 / %7.4 / %68.1 (486) · %0.0 · 25.7 | %62.2 · %51.4 / %9.3 / %39.3 (700) · %0.0 · 24.1 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.3 · %0.2 / %39.0 / %60.7 (861) · %0.0 · 9.5 | %19.6 · %16.0 / %29.6 / %54.3 (1012) · %0.0 · 18.4 | %18.5 · %15.8 / %39.2 / %45.0 (1496) · %0.0 · 16.8 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %35.0 · %29.8 / %0.0 / %70.2 (47) · %7.1 · 17.4 | %38.0 · %32.9 / %0.0 / %67.1 (1067) · %11.4 · 22.8 | %93.5 · %90.9 / %0.0 / %9.1 (2188) · %13.0 · 5.9 |
| Darboğaz: Daire | %26.6 | %24.3 | %26.3 |
| Darboğaz: Üçgen | %23.8 | %25.4 | %25.6 |
| Darboğaz: Kare | %25.1 | %25.3 | %23.2 |
| Darboğaz: Artı | %24.6 | %24.9 | %25.0 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %46.6 | %48.5 | %43.3 |
| Skorun elektrikten gelen payı | %0.7 | %18.0 | %16.7 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.9 | %12.8 | %13.1 |
| Erken çöküş | %0.9 | %1.2 | %2.2 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %64.8; deste r² = 0.02; şans r² = 0.02; beceri ×3.02.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %14.1, Uyumcu ↔ ana bot aynı tohum r² 0.13):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.6 | %6.9 | 3.0 | 2.7 | 63/89/24/99 |
| Erken 11–25 | %100.0 | 81.9 | 19.4 | %11.4 | 5.8 | 6.2 | 60/75/12/97 |
| Orta 26–50 | %100.0 | 117.2 | 28.4 | %13.0 | 6.8 | 5.9 | 50/66/20/92 |
| Geç 51–80 | %94.0 | 153.1 | 37.5 | %13.9 | 7.5 | 5.6 | 42/44/15/91 |
| Uzun 81+ | %51.5 | 202.5 | 49.5 | %13.8 | 8.3 | 5.4 | 32/10/21/92 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %26.3 / Üçgen %25.6 / Kare %23.2 / Artı %25.0 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×3.02 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %50.9 (ham: tamam %43.9, düşen %32.3, sonda açık %23.8; 9202 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %62.2 (ham: tamam %51.4, düşen %9.3, sonda açık %39.3; 700 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %18.5 (ham: tamam %15.8, düşen %39.2, sonda açık %45.0; 1496 görev; ayrıca 215 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.5 (ham: tamam %90.9, düşen %0.0, sonda açık %9.1; 2188 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.3 (16/4640) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %2.2 | ≤ %2.0 | UYARI |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×4.60 (184 karo) | ≤ ×3.00 | KALDI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.30 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.48 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.1 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %41.5 (1623), Hat %44.1 (111) | ikisi de ≥ %35.0 | GEÇTİ |

## deste-30

Kısa oyun.

Değişiklik: deste=30. Bot başına 1000 oyun, tohum 1000–1999. Süre 7.0 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 16.5 (3.2) | 28.1 (9.5) | 34.7 (12.7) |
| Skor %10 / ortanca / %90 | 12 / 17 / 20 | 18 / 27 / 40 | 21 / 32 / 51 |
| Skor en düşük–en yüksek | 6–32 | 8–85 | 10–110 |
| Uzunluk ort. (%99 / en çok) | 30.3 (34 / 42) | 42.0 (70 / 98) | 51.5 (91 / 120) |
| Kusursuz oranı | %0.0 | %12.5 | %13.8 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.3 | 5.2 / 6.8 | 7.1 / 14.4 |
| 10 karoda doğan görev | 1.45 | 1.50 | 1.59 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.8 · %2.2 / %35.3 / %62.5 (3449) · %1.3 · 8.4 | %43.2 · %31.1 / %27.8 / %41.1 (4801) · %0.3 · 9.6 | %55.7 · %43.8 / %28.0 / %28.2 (6071) · %0.5 · 9.1 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.0 · %0.4 / %1.1 / %98.5 (266) · %0.0 · 2.0 | %26.9 · %16.7 / %2.7 / %80.6 (366) · %0.0 · 16.9 | %65.3 · %47.5 / %6.1 / %46.4 (459) · %0.0 · 16.0 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.8 · %1.1 / %34.8 / %64.2 (664) · %0.0 · 13.7 | %18.0 · %12.2 / %26.8 / %61.0 (739) · %0.0 · 11.1 | %53.8 · %42.2 / %25.1 / %32.7 (920) · %0.0 · 10.7 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %33.3 · %22.2 / %0.0 / %77.8 (18) · %0.0 · 8.0 | %35.9 · %25.3 / %0.0 / %74.7 (387) · %18.4 · 14.1 | %94.0 · %87.4 / %0.0 / %12.6 (736) · %14.0 · 4.5 |
| Darboğaz: Daire | %26.4 | %25.5 | %26.5 |
| Darboğaz: Üçgen | %25.4 | %22.0 | %23.7 |
| Darboğaz: Kare | %23.6 | %27.1 | %22.9 |
| Darboğaz: Artı | %24.7 | %25.4 | %26.9 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %32.7 | %41.1 | %37.8 |
| Skorun elektrikten gelen payı | %0.8 | %13.9 | %12.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %11.8 | %12.2 | %12.1 |
| Erken çöküş | %0.1 | %0.5 | %0.4 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %40.6; deste r² = 0.04; şans r² = 0.04; beceri ×2.10.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %6.2, Uyumcu ↔ ana bot aynı tohum r² 0.28):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.7 | %7.0 | 4.2 | 2.0 | 65/76/60/96 |
| Erken 11–25 | %100.0 | 81.7 | 19.4 | %11.6 | 6.9 | 4.6 | 57/59/51/95 |
| Orta 26–50 | %100.0 | 115.0 | 27.8 | %12.8 | 7.4 | 4.9 | 50/61/53/92 |
| Geç 51–80 | %45.2 | 147.9 | 35.9 | %13.5 | 8.3 | 4.3 | 33/—/41/96 |
| Uzun 81+ | %3.5 | 187.7 | 44.5 | %11.1 | 9.6 | 3.9 | —/—/—/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %26.5 / Üçgen %23.7 / Kare %22.9 / Artı %26.9 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.10 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %55.7 (ham: tamam %43.8, düşen %28.0, sonda açık %28.2; 6071 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %65.3 (ham: tamam %47.5, düşen %6.1, sonda açık %46.4; 459 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %53.8 (ham: tamam %42.2, düşen %25.1, sonda açık %32.7; 920 görev; ayrıca 183 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %94.0 (ham: tamam %87.4, düşen %0.0, sonda açık %12.6; 736 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (13/3267) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.4 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.03 (91 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.45 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.37 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.1 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %32.7 (266), Hat %83.3 (12) | ikisi de ≥ %35.0 | UYARI |

## deste-50

Değişiklik: deste=50. Bot başına 1000 oyun, tohum 1000–1999. Süre 18.7 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 29.2 (4.1) | 55.4 (15.0) | 66.2 (18.5) |
| Skor %10 / ortanca / %90 | 24 / 29 / 34 | 39 / 53 / 76 | 44 / 63 / 92 |
| Skor en düşük–en yüksek | 16–45 | 24–124 | 30–147 |
| Uzunluk ort. (%99 / en çok) | 50.5 (56 / 62) | 74.8 (112 / 142) | 90.6 (140 / 180) |
| Kusursuz oranı | %0.0 | %17.2 | %16.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 12.9 / 11.9 | 15.2 / 25.5 |
| 10 karoda doğan görev | 1.31 | 1.34 | 1.48 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.4 · %1.9 / %42.0 / %56.1 (5174) · %2.1 · 11.5 | %39.4 · %33.1 / %32.4 / %34.6 (7687) · %0.4 · 13.4 | %52.5 · %45.6 / %30.8 / %23.6 (9992) · %0.5 · 12.0 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.1 · %0.7 / %1.2 / %98.0 (401) · %0.0 · 11.3 | %32.4 · %26.0 / %6.9 / %67.1 (566) · %0.0 · 25.6 | %74.1 · %62.2 / %8.0 / %29.9 (753) · %0.0 · 20.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.1 · %1.6 / %40.3 / %58.1 (1009) · %0.0 · 18.1 | %19.6 · %16.1 / %32.6 / %51.2 (1121) · %0.0 · 18.8 | %59.7 · %53.6 / %25.8 / %20.6 (1447) · %0.0 · 14.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %42.9 · %36.0 / %0.0 / %64.0 (25) · %11.1 · 19.4 | %38.7 · %33.6 / %0.0 / %66.4 (670) · %13.8 · 21.7 | %94.0 · %91.1 / %0.0 / %8.9 (1245) · %13.7 · 6.0 |
| Darboğaz: Daire | %25.0 | %28.1 | %24.8 |
| Darboğaz: Üçgen | %23.7 | %23.6 | %24.6 |
| Darboğaz: Kare | %25.3 | %24.0 | %27.0 |
| Darboğaz: Artı | %26.0 | %24.2 | %23.6 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %25.4 | %35.8 | %32.7 |
| Skorun elektrikten gelen payı | %0.8 | %17.7 | %15.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %14.0 | %13.6 | %13.3 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %29.7; deste r² = 0.01; şans r² = 0.02; beceri ×2.27.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.6, Uyumcu ↔ ana bot aynı tohum r² 0.18):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.7 | %7.0 | 4.2 | 2.0 | 65/90/64/97 |
| Erken 11–25 | %100.0 | 81.7 | 19.4 | %11.6 | 6.9 | 4.6 | 59/84/59/98 |
| Orta 26–50 | %100.0 | 117.2 | 28.5 | %13.1 | 7.4 | 4.9 | 53/78/61/92 |
| Geç 51–80 | %100.0 | 154.0 | 37.8 | %14.1 | 8.0 | 4.9 | 43/63/57/91 |
| Uzun 81+ | %68.5 | 189.5 | 46.5 | %14.0 | 8.5 | 4.4 | 33/11/54/97 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.8 / Üçgen %24.6 / Kare %27.0 / Artı %23.6 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.27 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %52.5 (ham: tamam %45.6, düşen %30.8, sonda açık %23.6; 9992 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %74.1 (ham: tamam %62.2, düşen %8.0, sonda açık %29.9; 753 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %59.7 (ham: tamam %53.6, düşen %25.8, sonda açık %20.6; 1447 görev; ayrıca 359 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %94.0 (ham: tamam %91.1, düşen %0.0, sonda açık %8.9; 1245 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (25/5796) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.80 (140 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.35 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.28 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.3 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %43.3 (2226), Hat %63.0 (146) | ikisi de ≥ %35.0 | GEÇTİ |

## deste-60

Değişiklik: deste=60. Bot başına 1000 oyun, tohum 1000–1999. Süre 28.7 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 35.7 (4.3) | 70.7 (18.0) | 82.5 (21.1) |
| Skor %10 / ortanca / %90 | 31 / 36 / 41 | 50 / 68 / 95 | 57 / 79 / 112 |
| Skor en düşük–en yüksek | 22–52 | 33–158 | 38–188 |
| Uzunluk ort. (%99 / en çok) | 60.6 (68 / 72) | 92.1 (134 / 162) | 110.2 (161 / 222) |
| Kusursuz oranı | %0.0 | %19.0 | %17.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 17.5 / 14.6 | 19.5 / 30.7 |
| 10 karoda doğan görev | 1.26 | 1.28 | 1.44 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.2 · %1.8 / %44.9 / %53.3 (5971) · %1.9 · 13.6 | %38.8 · %34.0 / %34.5 / %31.5 (9013) · %0.4 · 15.2 | %52.0 · %46.3 / %31.7 / %21.9 (11824) · %0.6 · 13.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.4 · %1.1 / %1.1 / %97.8 (445) · %0.0 · 16.6 | %35.9 · %29.9 / %8.4 / %61.7 (678) · %0.0 · 32.6 | %73.9 · %62.9 / %9.0 / %28.2 (905) · %0.0 · 22.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.8 / %42.1 / %56.0 (1158) · %0.0 · 18.6 | %21.0 · %18.4 / %33.9 / %47.7 (1266) · %0.0 · 22.6 | %62.1 · %56.6 / %26.6 / %16.7 (1679) · %0.0 · 15.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %37.5 · %33.3 / %0.0 / %66.7 (27) · %11.1 · 19.4 | %39.0 · %34.9 / %0.0 / %65.1 (826) · %12.8 · 25.7 | %93.1 · %90.3 / %0.0 / %9.7 (1505) · %12.9 · 6.6 |
| Darboğaz: Daire | %26.0 | %28.0 | %25.2 |
| Darboğaz: Üçgen | %24.2 | %23.0 | %24.4 |
| Darboğaz: Kare | %24.2 | %24.9 | %26.7 |
| Darboğaz: Artı | %25.6 | %24.3 | %23.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %22.8 | %34.1 | %30.8 |
| Skorun elektrikten gelen payı | %0.8 | %20.0 | %17.2 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %14.9 | %14.0 | %13.6 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %26.0; deste r² = 0.03; şans r² = 0.03; beceri ×2.31.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %1.8, Uyumcu ↔ ana bot aynı tohum r² 0.16):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.7 | %7.0 | 4.2 | 2.0 | 65/90/65/97 |
| Erken 11–25 | %100.0 | 81.7 | 19.4 | %11.6 | 6.9 | 4.6 | 59/90/60/98 |
| Orta 26–50 | %100.0 | 117.2 | 28.5 | %13.1 | 7.4 | 4.9 | 55/86/65/94 |
| Geç 51–80 | %100.0 | 154.9 | 38.1 | %14.2 | 8.0 | 5.0 | 47/69/63/91 |
| Uzun 81+ | %95.6 | 195.9 | 48.3 | %14.3 | 8.5 | 4.6 | 37/27/55/89 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.2 / Üçgen %24.4 / Kare %26.7 / Artı %23.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.31 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %52.0 (ham: tamam %46.3, düşen %31.7, sonda açık %21.9; 11824 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %73.9 (ham: tamam %62.9, düşen %9.0, sonda açık %28.2; 905 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %62.1 (ham: tamam %56.6, düşen %26.6, sonda açık %16.7; 1679 görev; ayrıca 465 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.1 (ham: tamam %90.3, düşen %0.0, sonda açık %9.7; 1505 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (31/6996) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.68 (161 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.31 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.26 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.6 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %47.2 (2877), Hat %68.6 (204) | ikisi de ≥ %35.0 | GEÇTİ |

## deste-dengesi-0

Deste dengesi kapalı (tipler yalnızca ağırlıkla).

Değişiklik: desteDengesi=0. Bot başına 1000 oyun, tohum 1000–1999. Süre 16.3 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 21.9 (4.9) | 44.2 (15.3) | 52.6 (17.4) |
| Skor %10 / ortanca / %90 | 16 / 22 / 28 | 27 / 42 / 63 | 33 / 50 / 76 |
| Skor en düşük–en yüksek | 5–41 | 13–151 | 12–134 |
| Uzunluk ort. (%99 / en çok) | 45.5 (51 / 57) | 68.0 (105 / 139) | 81.7 (135 / 158) |
| Kusursuz oranı | %0.0 | %17.3 | %16.6 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 11.8 / 11.2 | 13.6 / 23.2 |
| 10 karoda doğan görev | 1.35 | 1.37 | 1.52 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.9 · %2.1 / %40.1 / %57.8 (4822) · %2.0 · 10.7 | %40.0 · %33.1 / %32.2 / %34.6 (7138) · %0.3 · 12.3 | %52.6 · %45.0 / %30.4 / %24.7 (9244) · %0.4 · 11.1 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.6 / %1.4 / %98.1 (363) · %0.0 · 5.5 | %33.2 · %26.8 / %7.9 / %65.3 (518) · %0.0 · 25.8 | %71.2 · %59.0 / %7.5 / %33.5 (678) · %0.0 · 20.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %2.0 / %39.7 / %58.3 (928) · %0.0 · 16.6 | %23.1 · %19.2 / %29.9 / %50.9 (1057) · %0.0 · 17.1 | %60.9 · %54.6 / %24.7 / %20.7 (1335) · %0.0 · 13.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %33.3 · %29.2 / %0.0 / %70.8 (24) · %0.0 · 19.9 | %37.6 · %31.7 / %0.0 / %68.3 (597) · %13.2 · 20.7 | %93.8 · %89.8 / %0.0 / %10.2 (1132) · %15.0 · 5.5 |
| Darboğaz: Daire | %26.6 | %24.9 | %23.8 |
| Darboğaz: Üçgen | %24.2 | %24.8 | %26.6 |
| Darboğaz: Kare | %25.0 | %26.1 | %25.1 |
| Darboğaz: Artı | %24.3 | %24.2 | %24.6 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %44.7 | %48.0 | %44.3 |
| Skorun elektrikten gelen payı | %0.8 | %18.5 | %15.8 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.3 | %13.0 | %13.0 |
| Erken çöküş | %0.8 | %0.5 | %0.6 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %60.9; deste r² = 0.08; şans r² = 0.09; beceri ×2.40.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %5.8, Uyumcu ↔ ana bot aynı tohum r² 0.21):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.6 | %6.9 | 3.0 | 2.2 | 63/86/62/99 |
| Erken 11–25 | %100.0 | 82.0 | 19.4 | %11.3 | 5.8 | 4.7 | 60/78/60/97 |
| Orta 26–50 | %100.0 | 117.4 | 28.5 | %13.1 | 6.7 | 5.0 | 52/72/61/91 |
| Geç 51–80 | %99.5 | 153.0 | 37.5 | %13.9 | 7.5 | 4.8 | 41/59/59/92 |
| Uzun 81+ | %47.4 | 189.1 | 46.3 | %13.6 | 8.1 | 4.5 | 34/10/64/96 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.8 / Üçgen %26.6 / Kare %25.1 / Artı %24.6 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.40 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.09 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %52.6 (ham: tamam %45.0, düşen %30.4, sonda açık %24.7; 9244 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %71.2 (ham: tamam %59.0, düşen %7.5, sonda açık %33.5; 678 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %60.9 (ham: tamam %54.6, düşen %24.7, sonda açık %20.7; 1335 görev; ayrıca 353 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.8 (ham: tamam %89.8, düşen %0.0, sonda açık %10.2; 1132 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.3 (17/5286) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.6 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.00 (135 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.33 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %40.5 (1750), Hat %58.7 (109) | ikisi de ≥ %35.0 | GEÇTİ |

## deste-dengesi-100

Deste dengesi tam.

Değişiklik: desteDengesi=100. Bot başına 1000 oyun, tohum 1000–1999. Süre 15.7 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 27.1 (3.6) | 48.8 (13.4) | 58.5 (16.6) |
| Skor %10 / ortanca / %90 | 23 / 27 / 32 | 34 / 47 / 67 | 40 / 56 / 81 |
| Skor en düşük–en yüksek | 13–42 | 22–126 | 25–139 |
| Uzunluk ort. (%99 / en çok) | 45.5 (51 / 57) | 66.0 (100 / 112) | 80.2 (132 / 154) |
| Kusursuz oranı | %0.0 | %15.9 | %15.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 10.5 / 10.5 | 12.8 / 22.4 |
| 10 karoda doğan görev | 1.34 | 1.38 | 1.52 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %1.9 / %40.1 / %57.9 (4802) · %2.2 · 12.7 | %39.2 · %31.9 / %32.3 / %35.8 (6975) · %0.6 · 12.9 | %52.0 · %44.3 / %31.0 / %24.7 (9045) · %0.7 · 11.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.5 / %0.8 / %98.6 (366) · %0.0 · 14.0 | %32.4 · %26.1 / %8.1 / %65.8 (506) · %0.0 · 23.0 | %71.9 · %59.8 / %9.7 / %30.5 (662) · %0.0 · 19.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.6 · %2.0 / %38.4 / %59.6 (916) · %0.0 · 14.6 | %20.9 · %17.0 / %31.3 / %51.7 (1006) · %0.0 · 16.4 | %59.6 · %52.0 / %25.5 / %22.5 (1342) · %0.0 · 13.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %22.2 · %18.2 / %0.0 / %81.8 (22) · %0.0 · 15.5 | %35.3 · %30.2 / %0.0 / %69.8 (596) · %14.4 · 19.1 | %93.1 · %89.2 / %0.0 / %10.8 (1106) · %14.9 · 6.2 |
| Darboğaz: Daire | %25.9 | %27.0 | %24.6 |
| Darboğaz: Üçgen | %22.9 | %23.2 | %24.7 |
| Darboğaz: Kare | %24.8 | %26.2 | %25.5 |
| Darboğaz: Artı | %26.4 | %23.7 | %25.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %20.9 | %34.8 | %31.3 |
| Skorun elektrikten gelen payı | %0.7 | %16.1 | %14.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.8 | %13.4 | %13.2 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %23.5; deste r² = 0.02; şans r² = 0.02; beceri ×2.16.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.4, Uyumcu ↔ ana bot aynı tohum r² 0.14):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.7 | %7.0 | 4.8 | 1.9 | 65/86/62/99 |
| Erken 11–25 | %100.0 | 81.5 | 19.5 | %11.8 | 7.0 | 4.5 | 58/77/57/96 |
| Orta 26–50 | %100.0 | 116.5 | 28.5 | %13.6 | 7.5 | 4.9 | 50/67/59/89 |
| Geç 51–80 | %99.1 | 152.6 | 37.5 | %14.1 | 8.1 | 4.8 | 40/63/62/94 |
| Uzun 81+ | %43.1 | 187.8 | 45.9 | %13.5 | 8.3 | 4.5 | 31/—/54/98 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.6 / Üçgen %24.7 / Kare %25.5 / Artı %25.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.16 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %52.0 (ham: tamam %44.3, düşen %31.0, sonda açık %24.7; 9045 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %71.9 (ham: tamam %59.8, düşen %9.7, sonda açık %30.5; 662 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %59.6 (ham: tamam %52.0, düşen %25.5, sonda açık %22.5; 1342 görev; ayrıca 330 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.1 (ham: tamam %89.2, düşen %0.0, sonda açık %10.8; 1106 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (28/5099) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.93 (132 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.28 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.2 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %40.4 (1648), Hat %63.4 (101) | ikisi de ≥ %35.0 | GEÇTİ |

## tek-tip-agir

Tek tipli karolar daha sık (kolay uyum, az karmaşa).

Değişiklik: tipSayisiAgirlik=10,65,17,6,2. Bot başına 1000 oyun, tohum 1000–1999. Süre 18.0 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 23.8 (3.7) | 44.7 (13.7) | 53.2 (15.7) |
| Skor %10 / ortanca / %90 | 19 / 24 / 28 | 30 / 43 / 62 | 35 / 50 / 75 |
| Skor en düşük–en yüksek | 12–35 | 19–130 | 21–115 |
| Uzunluk ort. (%99 / en çok) | 45.4 (50 / 55) | 70.5 (115 / 136) | 84.6 (137 / 174) |
| Kusursuz oranı | %0.0 | %18.7 | %18.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.4 | 13.2 / 12.3 | 15.2 / 24.4 |
| 10 karoda doğan görev | 1.32 | 1.35 | 1.48 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.6 · %1.9 / %38.4 / %59.8 (4716) · %1.1 · 12.6 | %46.5 · %38.6 / %26.3 / %35.1 (7149) · %0.7 · 12.7 | %58.4 · %50.0 / %24.7 / %25.3 (9136) · %0.6 · 11.9 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.3 / %0.3 / %99.4 (336) · %0.0 · 43.0 | %27.2 · %20.9 / %9.5 / %69.6 (497) · %0.0 · 27.1 | %61.9 · %50.2 / %10.6 / %39.1 (677) · %0.0 · 22.0 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.2 · %0.9 / %38.9 / %60.3 (924) · %0.0 · 11.6 | %15.4 · %12.5 / %28.4 / %59.1 (1146) · %0.0 · 21.5 | %50.3 · %43.5 / %25.4 / %31.0 (1472) · %0.0 · 17.0 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %17.6 · %12.5 / %0.0 / %87.5 (24) · %0.0 · 26.0 | %25.4 · %21.4 / %0.0 / %78.6 (695) · %10.1 · 23.0 | %91.8 · %87.9 / %0.0 / %12.1 (1238) · %10.5 · 6.0 |
| Darboğaz: Daire | %23.7 | %26.7 | %25.3 |
| Darboğaz: Üçgen | %24.3 | %25.9 | %25.3 |
| Darboğaz: Kare | %25.4 | %22.5 | %23.8 |
| Darboğaz: Artı | %26.6 | %25.0 | %25.6 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %29.1 | %39.9 | %35.7 |
| Skorun elektrikten gelen payı | %0.4 | %11.7 | %10.1 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %12.0 | %12.0 | %11.8 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %34.8; deste r² = 0.05; şans r² = 0.06; beceri ×2.23.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.6, Uyumcu ↔ ana bot aynı tohum r² 0.21):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.7 | 10.6 | %6.1 | 3.6 | 2.0 | 70/85/56/96 |
| Erken 11–25 | %100.0 | 83.0 | 19.3 | %10.2 | 6.1 | 4.8 | 65/74/49/95 |
| Orta 26–50 | %100.0 | 119.1 | 28.3 | %12.0 | 6.5 | 5.1 | 57/56/50/90 |
| Geç 51–80 | %99.7 | 155.5 | 37.2 | %12.7 | 6.8 | 5.2 | 50/53/46/91 |
| Uzun 81+ | %54.4 | 193.8 | 46.2 | %12.3 | 7.2 | 4.7 | 38/21/49/90 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.3 / Üçgen %25.3 / Kare %23.8 / Artı %25.6 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.23 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.06 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.4 (ham: tamam %50.0, düşen %24.7, sonda açık %25.3; 9136 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %61.9 (ham: tamam %50.2, düşen %10.6, sonda açık %39.1; 677 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %50.3 (ham: tamam %43.5, düşen %25.4, sonda açık %31.0; 1472 görev; ayrıca 282 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.8 (ham: tamam %87.9, düşen %0.0, sonda açık %12.1; 1238 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (27/5549) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.04 (137 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.33 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %11.8 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %49.8 (1737), Hat %52.7 (112) | ikisi de ≥ %35.0 | GEÇTİ |

## cok-tip-agir

Çok tipli karolar daha sık (zor uyum).

Değişiklik: tipSayisiAgirlik=5,35,35,18,7. Bot başına 1000 oyun, tohum 1000–1999. Süre 12.6 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 30.0 (3.5) | 56.8 (14.4) | 69.2 (18.7) |
| Skor %10 / ortanca / %90 | 25 / 30 / 35 | 41 / 54 / 76 | 47 / 67 / 95 |
| Skor en düşük–en yüksek | 20–40 | 28–113 | 31–170 |
| Uzunluk ort. (%99 / en çok) | 45.4 (49 / 53) | 62.7 (94 / 120) | 78.0 (121 / 154) |
| Kusursuz oranı | %0.0 | %13.4 | %14.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.3 | 8.4 / 9.3 | 10.9 / 22.0 |
| 10 karoda doğan görev | 1.40 | 1.47 | 1.62 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.7 · %1.3 / %40.9 / %57.8 (5038) · %0.0 · 13.6 | %32.1 · %26.2 / %39.8 / %34.0 (7216) · %0.3 · 12.4 | %45.9 · %39.7 / %37.3 / %23.0 (9552) · %0.8 · 10.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.2 · %0.8 / %0.8 / %98.5 (399) · %0.0 · 18.0 | %32.5 · %24.4 / %11.0 / %64.6 (562) · %0.0 · 23.9 | %76.0 · %63.9 / %11.4 / %24.7 (757) · %0.0 · 15.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.9 · %2.1 / %40.3 / %57.5 (890) · %0.0 · 8.9 | %24.8 · %20.6 / %35.1 / %44.3 (923) · %0.0 · 14.9 | %67.7 · %60.8 / %24.7 / %14.5 (1258) · %0.0 · 9.6 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %18.8 · %15.0 / %0.0 / %85.0 (20) · %0.0 · 13.3 | %45.6 · %39.4 / %0.0 / %60.6 (505) · %18.1 · 16.3 | %94.1 · %90.2 / %0.0 / %9.8 (1036) · %19.1 · 4.5 |
| Darboğaz: Daire | %27.3 | %25.1 | %26.2 |
| Darboğaz: Üçgen | %25.8 | %21.6 | %23.5 |
| Darboğaz: Kare | %21.3 | %25.3 | %24.3 |
| Darboğaz: Artı | %25.7 | %28.0 | %26.1 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %24.4 | %33.1 | %30.2 |
| Skorun elektrikten gelen payı | %1.2 | %24.3 | %21.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %16.8 | %15.0 | %15.1 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %28.0; deste r² = 0.02; şans r² = 0.02; beceri ×2.30.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.9, Uyumcu ↔ ana bot aynı tohum r² 0.18):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 46.0 | 10.7 | %8.4 | 5.5 | 1.9 | 58/88/69/100 |
| Erken 11–25 | %100.0 | 79.5 | 19.7 | %13.2 | 8.3 | 4.5 | 51/81/68/94 |
| Orta 26–50 | %100.0 | 112.9 | 28.8 | %15.4 | 9.2 | 4.8 | 44/71/69/94 |
| Geç 51–80 | %99.1 | 146.2 | 37.7 | %16.2 | 9.9 | 4.5 | 35/73/66/92 |
| Uzun 81+ | %38.0 | 180.2 | 46.2 | %15.8 | 10.5 | 4.0 | 25/—/50/97 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %26.2 / Üçgen %23.5 / Kare %24.3 / Artı %26.1 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.30 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %45.9 (ham: tamam %39.7, düşen %37.3, sonda açık %23.0; 9552 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %76.0 (ham: tamam %63.9, düşen %11.4, sonda açık %24.7; 757 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %67.7 (ham: tamam %60.8, düşen %24.7, sonda açık %14.5; 1258 görev; ayrıca 354 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %94.1 (ham: tamam %90.2, düşen %0.0, sonda açık %9.8; 1036 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (31/5042) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.69 (121 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.48 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.27 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %15.1 | ≤ %15.0 | UYARI |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %35.4 (1699), Hat %73.0 (137) | ikisi de ≥ %35.0 | GEÇTİ |

## notr-az

Tamamen Nötr karo azaltıldı.

Değişiklik: tipSayisiAgirlik=4,52,30,11,3. Bot başına 1000 oyun, tohum 1000–1999. Süre 16.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 28.1 (3.7) | 52.8 (14.9) | 64.8 (18.1) |
| Skor %10 / ortanca / %90 | 24 / 28 / 33 | 37 / 50 / 72 | 44 / 63 / 89 |
| Skor en düşük–en yüksek | 17–44 | 25–137 | 27–142 |
| Uzunluk ort. (%99 / en çok) | 45.5 (51 / 59) | 66.9 (104 / 121) | 82.9 (133 / 154) |
| Kusursuz oranı | %0.0 | %15.6 | %15.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 10.5 / 11.5 | 12.9 / 25.0 |
| 10 karoda doğan görev | 1.40 | 1.44 | 1.59 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.0 · %2.2 / %39.7 / %58.1 (4916) · %0.9 · 11.7 | %39.9 · %32.9 / %32.8 / %34.2 (7367) · %0.6 · 12.2 | %53.2 · %45.7 / %30.8 / %23.5 (9789) · %0.7 · 10.8 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.2 · %1.9 / %1.6 / %96.5 (432) · %0.0 · 20.4 | %34.8 · %27.5 / %9.4 / %63.1 (585) · %0.0 · 24.5 | %72.2 · %61.8 / %9.9 / %28.3 (775) · %0.0 · 18.2 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.4 · %1.0 / %39.4 / %59.5 (981) · %0.0 · 11.4 | %20.1 · %16.9 / %32.0 / %51.0 (1062) · %0.0 · 16.5 | %59.2 · %52.9 / %27.3 / %19.8 (1444) · %0.0 · 13.0 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %36.0 · %25.7 / %0.0 / %74.3 (35) · %33.3 · 8.6 | %38.1 · %31.1 / %0.0 / %68.9 (647) · %17.4 · 20.2 | %92.7 · %89.6 / %0.0 / %10.4 (1198) · %13.5 · 6.0 |
| Darboğaz: Daire | %27.4 | %27.0 | %27.4 |
| Darboğaz: Üçgen | %22.1 | %22.0 | %22.1 |
| Darboğaz: Kare | %25.5 | %27.1 | %26.4 |
| Darboğaz: Artı | %25.1 | %23.9 | %24.2 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %26.2 | %36.5 | %32.9 |
| Skorun elektrikten gelen payı | %0.7 | %17.7 | %16.1 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %14.5 | %13.6 | %13.6 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %30.7; deste r² = 0.01; şans r² = 0.02; beceri ×2.31.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.9, Uyumcu ↔ ana bot aynı tohum r² 0.17):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 46.8 | 10.7 | %7.5 | 4.7 | 2.1 | 66/90/58/100 |
| Erken 11–25 | %100.0 | 81.3 | 19.5 | %12.0 | 7.4 | 4.8 | 59/83/62/97 |
| Orta 26–50 | %100.0 | 115.7 | 28.5 | %13.8 | 8.0 | 5.1 | 52/69/60/91 |
| Geç 51–80 | %99.8 | 151.7 | 37.6 | %14.5 | 8.7 | 4.9 | 45/61/59/88 |
| Uzun 81+ | %50.7 | 186.9 | 46.3 | %14.3 | 8.9 | 4.5 | 32/—/47/96 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %27.4 / Üçgen %22.1 / Kare %26.4 / Artı %24.2 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.31 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %53.2 (ham: tamam %45.7, düşen %30.8, sonda açık %23.5; 9789 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %72.2 (ham: tamam %61.8, düşen %9.9, sonda açık %28.3; 775 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %59.2 (ham: tamam %52.9, düşen %27.3, sonda açık %19.8; 1444 görev; ayrıca 373 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.7 (ham: tamam %89.6, düşen %0.0, sonda açık %10.4; 1198 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (33/5716) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.96 (133 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.45 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.28 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.6 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %44.8 (1886), Hat %61.1 (144) | ikisi de ≥ %35.0 | GEÇTİ |

## simsek-az

Değişiklik: tipAgirlik=0,22,22,22,22,6,6. Bot başına 1000 oyun, tohum 1000–1999. Süre 17.4 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 27.1 (3.8) | 46.3 (12.0) | 55.7 (14.8) |
| Skor %10 / ortanca / %90 | 22 / 27 / 32 | 33 / 45 / 61 | 39 / 54 / 76 |
| Skor en düşük–en yüksek | 14–42 | 20–107 | 27–113 |
| Uzunluk ort. (%99 / en çok) | 45.5 (51 / 53) | 66.5 (102 / 129) | 80.5 (126 / 149) |
| Kusursuz oranı | %0.0 | %16.8 | %16.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 11.2 / 10.3 | 13.4 / 22.1 |
| 10 karoda doğan görev | 1.35 | 1.37 | 1.50 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.0 · %2.1 / %39.9 / %57.9 (4711) · %2.0 · 13.3 | %39.8 · %32.5 / %30.8 / %36.7 (6744) · %0.7 · 12.8 | %53.7 · %45.8 / %29.4 / %24.8 (8692) · %0.7 · 11.0 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.2 · %0.8 / %1.6 / %97.6 (374) · %0.0 · 14.3 | %32.8 · %25.6 / %6.8 / %67.6 (544) · %0.0 · 24.1 | %71.3 · %59.9 / %9.2 / %30.9 (705) · %0.0 · 19.6 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.7 · %1.3 / %40.1 / %58.6 (1009) · %0.0 · 16.2 | %13.7 · %11.0 / %31.5 / %57.4 (1231) · %0.0 · 16.2 | %45.4 · %39.2 / %30.9 / %29.8 (1572) · %0.0 · 15.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %34.8 · %27.6 / %0.0 / %72.4 (29) · %12.5 · 6.6 | %40.8 · %33.8 / %0.0 / %66.2 (594) · %17.4 · 18.4 | %93.5 · %89.3 / %0.0 / %10.7 (1128) · %13.8 · 5.6 |
| Darboğaz: Daire | %25.8 | %23.6 | %25.3 |
| Darboğaz: Üçgen | %22.7 | %25.0 | %24.0 |
| Darboğaz: Kare | %27.0 | %25.9 | %24.7 |
| Darboğaz: Artı | %24.5 | %25.5 | %26.1 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %26.6 | %35.1 | %31.4 |
| Skorun elektrikten gelen payı | %0.2 | %10.1 | %8.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.7 | %13.1 | %13.2 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %31.5; deste r² = 0.02; şans r² = 0.03; beceri ×2.05.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.4, Uyumcu ↔ ana bot aynı tohum r² 0.22):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.0 | 10.7 | %7.2 | 4.4 | 2.0 | 64/86/50/99 |
| Erken 11–25 | %100.0 | 81.4 | 19.4 | %11.7 | 6.8 | 4.6 | 60/77/47/99 |
| Orta 26–50 | %100.0 | 116.5 | 28.4 | %13.4 | 7.2 | 4.9 | 53/71/45/92 |
| Geç 51–80 | %99.8 | 152.3 | 37.4 | %14.1 | 7.6 | 4.8 | 42/63/39/89 |
| Uzun 81+ | %43.4 | 185.8 | 45.5 | %13.4 | 7.7 | 4.4 | 34/19/47/99 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.3 / Üçgen %24.0 / Kare %24.7 / Artı %26.1 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.05 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %53.7 (ham: tamam %45.8, düşen %29.4, sonda açık %24.8; 8692 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %71.3 (ham: tamam %59.9, düşen %9.2, sonda açık %30.9; 705 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %45.4 (ham: tamam %39.2, düşen %30.9, sonda açık %29.8; 1572 görev; ayrıca 219 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.5 (ham: tamam %89.3, düşen %0.0, sonda açık %10.7; 1128 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (27/5022) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.80 (126 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.36 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.27 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.2 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %42.4 (1553), Hat %62.8 (113) | ikisi de ≥ %35.0 | GEÇTİ |

## simsek-cok

Değişiklik: tipAgirlik=0,19,19,19,19,18,6. Bot başına 1000 oyun, tohum 1000–1999. Süre 16.1 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 23.7 (3.8) | 49.6 (15.0) | 60.0 (18.8) |
| Skor %10 / ortanca / %90 | 19 / 24 / 29 | 33 / 47 / 68 | 40 / 57 / 86 |
| Skor en düşük–en yüksek | 12–36 | 20–123 | 20–159 |
| Uzunluk ort. (%99 / en çok) | 45.4 (51 / 53) | 65.8 (103 / 129) | 81.5 (135 / 174) |
| Kusursuz oranı | %0.0 | %15.5 | %16.2 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.4 | 10.2 / 10.6 | 13.2 / 23.3 |
| 10 karoda doğan görev | 1.34 | 1.39 | 1.52 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.7 / %40.5 / %57.8 (4931) · %2.4 · 13.6 | %38.6 · %31.4 / %33.1 / %35.5 (7271) · %0.4 · 12.6 | %52.5 · %44.8 / %30.9 / %24.3 (9567) · %0.5 · 11.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.5 / %1.1 / %98.4 (367) · %0.0 · 5.5 | %27.9 · %22.2 / %6.1 / %71.7 (509) · %0.0 · 22.9 | %71.2 · %59.3 / %9.9 / %30.9 (680) · %0.0 · 20.0 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.2 · %1.7 / %39.2 / %59.2 (786) · %0.0 · 15.6 | %26.5 · %21.8 / %29.7 / %48.5 (751) · %0.0 · 17.7 | %69.3 · %61.8 / %21.9 / %16.3 (1009) · %0.0 · 11.7 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %36.4 · %25.0 / %0.0 / %75.0 (16) · %0.0 · 10.5 | %39.4 · %32.7 / %0.0 / %67.3 (612) · %12.5 · 22.1 | %92.0 · %88.4 / %0.0 / %11.6 (1159) · %14.8 · 5.7 |
| Darboğaz: Daire | %26.4 | %24.0 | %26.1 |
| Darboğaz: Üçgen | %21.2 | %24.3 | %22.8 |
| Darboğaz: Kare | %26.3 | %25.4 | %26.4 |
| Darboğaz: Artı | %26.1 | %26.3 | %24.8 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %28.6 | %35.7 | %34.0 |
| Skorun elektrikten gelen payı | %2.0 | %27.2 | %24.8 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.4 | %13.2 | %13.1 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %33.5; deste r² = 0.03; şans r² = 0.03; beceri ×2.53.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.8, Uyumcu ↔ ana bot aynı tohum r² 0.16):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.3 | 10.7 | %6.9 | 4.0 | 2.0 | 62/88/70/99 |
| Erken 11–25 | %100.0 | 82.1 | 19.4 | %11.3 | 6.8 | 4.6 | 57/77/71/96 |
| Orta 26–50 | %100.0 | 117.4 | 28.5 | %13.2 | 7.6 | 5.0 | 52/70/72/90 |
| Geç 51–80 | %99.4 | 152.6 | 37.4 | %14.0 | 8.3 | 4.9 | 43/60/64/89 |
| Uzun 81+ | %45.7 | 189.3 | 46.3 | %13.9 | 9.0 | 4.6 | 36/22/52/94 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %26.1 / Üçgen %22.8 / Kare %26.4 / Artı %24.8 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.53 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %52.5 (ham: tamam %44.8, düşen %30.9, sonda açık %24.3; 9567 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %71.2 (ham: tamam %59.3, düşen %9.9, sonda açık %30.9; 680 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %69.3 (ham: tamam %61.8, düşen %21.9, sonda açık %16.3; 1009 görev; ayrıca 420 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.0 (ham: tamam %88.4, düşen %0.0, sonda açık %11.6; 1159 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (20/5311) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.00 (135 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.31 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.1 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %42.6 (1799), Hat %59.8 (107) | ikisi de ≥ %35.0 | GEÇTİ |

## hat-yok

Değişiklik: tipAgirlik=0,21,21,21,21,10,0. Bot başına 1000 oyun, tohum 1000–1999. Süre 22.4 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 28.1 (3.9) | 61.7 (19.8) | 74.6 (21.9) |
| Skor %10 / ortanca / %90 | 23 / 28 / 33 | 41 / 58 / 88 | 49 / 72 / 104 |
| Skor en düşük–en yüksek | 16–42 | 25–201 | 31–168 |
| Uzunluk ort. (%99 / en çok) | 45.5 (51 / 53) | 72.6 (119 / 158) | 91.1 (149 / 165) |
| Kusursuz oranı | %0.0 | %20.0 | %17.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 14.5 / 13.0 | 16.2 / 30.0 |
| 10 karoda doğan görev | 1.34 | 1.39 | 1.58 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %2.0 / %41.6 / %56.4 (5134) · %1.9 · 11.4 | %42.5 · %35.1 / %32.6 / %32.3 (8320) · %0.7 · 13.0 | %58.6 · %51.2 / %30.1 / %18.7 (11386) · %0.8 · 11.9 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.4 · %1.8 / %40.0 / %58.2 (954) · %0.0 · 12.9 | %24.6 · %21.0 / %33.3 / %45.7 (1063) · %0.0 · 20.4 | %67.6 · %60.9 / %24.6 / %14.5 (1556) · %0.0 · 13.0 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %36.4 · %30.8 / %0.0 / %69.2 (26) · %0.0 · 15.3 | %38.4 · %33.2 / %0.0 / %66.8 (707) · %14.5 · 20.7 | %100.0 · %99.2 / %0.0 / %0.8 (1454) · %12.1 · 3.6 |
| Darboğaz: Daire | %24.0 | %25.1 | %25.2 |
| Darboğaz: Üçgen | %24.6 | %23.9 | %25.5 |
| Darboğaz: Kare | %25.0 | %25.4 | %25.0 |
| Darboğaz: Artı | %26.5 | %25.6 | %24.2 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %26.5 | %35.3 | %31.7 |
| Skorun elektrikten gelen payı | %0.9 | %22.1 | %19.1 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %0.0 | %0.0 | %0.0 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %31.2; deste r² = 0.02; şans r² = 0.02; beceri ×2.66.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %4.7, Uyumcu ↔ ana bot aynı tohum r² 0.15):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 52.8 | 10.6 | %0.0 | 4.8 | 2.4 | 73/—/72/100 |
| Erken 11–25 | %100.0 | 93.7 | 18.7 | %0.0 | 7.5 | 5.4 | 65/—/68/100 |
| Orta 26–50 | %100.0 | 134.8 | 27.0 | %0.0 | 8.3 | 5.6 | 60/—/72/100 |
| Geç 51–80 | %100.0 | 177.7 | 35.5 | %0.0 | 8.9 | 5.5 | 50/—/61/100 |
| Uzun 81+ | %68.0 | 222.5 | 44.5 | %0.0 | 9.8 | 4.8 | 38/—/58/100 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.2 / Üçgen %25.5 / Kare %25.0 / Artı %24.2 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.66 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %58.6 (ham: tamam %51.2, düşen %30.1, sonda açık %18.7; 11386 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D4.3 Enerji görevi başarısı (Planlayici) | %67.6 (ham: tamam %60.9, düşen %24.6, sonda açık %14.5; 1556 görev; ayrıca 492 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %100.0 (ham: tamam %99.2, düşen %0.0, sonda açık %0.8; 1454 görev) | %30.0–%85.0 | KALDI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (45/6773) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.31 (149 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.42 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %0.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %49.8 (2604), Hat %0.0 (0) | ikisi de ≥ %35.0 | GEÇTİ |

## hat-az

Değişiklik: tipAgirlik=0,21,21,21,21,10,3. Bot başına 1000 oyun, tohum 1000–1999. Süre 18.7 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 26.9 (3.9) | 52.7 (15.6) | 62.4 (18.4) |
| Skor %10 / ortanca / %90 | 22 / 27 / 32 | 35 / 50 / 73 | 41 / 60 / 86 |
| Skor en düşük–en yüksek | 13–42 | 23–121 | 26–169 |
| Uzunluk ort. (%99 / en çok) | 45.5 (51 / 55) | 68.1 (102 / 117) | 82.5 (131 / 152) |
| Kusursuz oranı | %0.0 | %17.2 | %16.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 11.7 / 11.4 | 13.6 / 23.9 |
| 10 karoda doğan görev | 1.34 | 1.38 | 1.52 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.9 · %2.1 / %39.8 / %58.1 (4924) · %2.9 · 13.2 | %41.4 · %34.0 / %31.8 / %34.2 (7423) · %0.6 · 12.6 | %54.8 · %46.9 / %29.8 / %23.3 (9682) · %0.4 · 11.1 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %1.0 / %99.0 (205) · %0.0 · 0.0 | %13.2 · %10.1 / %4.9 / %85.0 (286) · %0.0 · 29.6 | %54.6 · %44.9 / %7.0 / %48.1 (372) · %0.0 · 27.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.4 · %1.0 / %39.2 / %59.9 (922) · %0.0 · 11.4 | %22.8 · %18.6 / %31.0 / %50.4 (1033) · %0.0 · 17.5 | %61.7 · %54.8 / %26.9 / %18.2 (1362) · %0.0 · 13.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %41.2 · %35.0 / %0.0 / %65.0 (20) · %28.6 · 11.3 | %37.6 · %32.2 / %0.0 / %67.8 (646) · %17.3 · 19.0 | %94.9 · %92.4 / %0.0 / %7.6 (1139) · %14.2 · 4.6 |
| Darboğaz: Daire | %26.3 | %25.0 | %26.1 |
| Darboğaz: Üçgen | %23.4 | %25.1 | %22.8 |
| Darboğaz: Kare | %24.8 | %25.3 | %24.7 |
| Darboğaz: Artı | %25.6 | %24.6 | %26.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %26.8 | %36.3 | %33.7 |
| Skorun elektrikten gelen payı | %1.0 | %18.9 | %16.2 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %8.1 | %9.3 | %9.3 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %31.6; deste r² = 0.01; şans r² = 0.01; beceri ×2.32.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.0, Uyumcu ↔ ana bot aynı tohum r² 0.13):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 49.6 | 10.6 | %4.2 | 4.5 | 2.1 | 66/86/67/96 |
| Erken 11–25 | %100.0 | 86.2 | 19.2 | %7.8 | 7.2 | 4.8 | 61/63/61/96 |
| Orta 26–50 | %100.0 | 124.0 | 28.1 | %9.4 | 7.8 | 5.1 | 54/46/61/94 |
| Geç 51–80 | %99.2 | 162.3 | 37.0 | %10.1 | 8.3 | 4.9 | 46/37/58/94 |
| Uzun 81+ | %50.0 | 198.5 | 45.3 | %10.0 | 9.1 | 4.4 | 31/—/71/95 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %26.1 / Üçgen %22.8 / Kare %24.7 / Artı %26.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.32 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.01 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %54.8 (ham: tamam %46.9, düşen %29.8, sonda açık %23.3; 9682 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %54.6 (ham: tamam %44.9, düşen %7.0, sonda açık %48.1; 372 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %61.7 (ham: tamam %54.8, düşen %26.9, sonda açık %18.2; 1362 görev; ayrıca 375 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %94.9 (ham: tamam %92.4, düşen %0.0, sonda açık %7.6; 1139 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.3 (17/5455) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.91 (131 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %9.3 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %45.5 (1862), Hat %37.1 (62) | ikisi de ≥ %35.0 | GEÇTİ |

## hat-cok

Değişiklik: tipAgirlik=0,20,20,20,20,10,12. Bot başına 1000 oyun, tohum 1000–1999. Süre 14.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 23.9 (3.6) | 43.3 (11.8) | 52.5 (14.6) |
| Skor %10 / ortanca / %90 | 19 / 24 / 29 | 30 / 41 / 59 | 35 / 51 / 71 |
| Skor en düşük–en yüksek | 13–37 | 20–93 | 24–138 |
| Uzunluk ort. (%99 / en çok) | 45.5 (50 / 53) | 66.2 (100 / 116) | 81.1 (127 / 157) |
| Kusursuz oranı | %0.0 | %16.0 | %16.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.4 | 10.6 / 10.6 | 13.4 / 22.7 |
| 10 karoda doğan görev | 1.33 | 1.37 | 1.52 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.7 / %40.2 / %58.1 (4428) · %0.0 · 12.9 | %38.1 · %31.1 / %32.8 / %36.1 (6404) · %0.4 · 12.8 | %49.5 · %42.1 / %32.9 / %25.0 (8469) · %0.6 · 11.9 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.6 · %2.9 / %0.9 / %96.2 (755) · %0.0 · 14.8 | %48.2 · %37.6 / %10.9 / %51.5 (1072) · %0.0 · 19.1 | %82.7 · %72.3 / %10.8 / %16.9 (1394) · %0.0 · 12.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.0 · %1.5 / %38.2 / %60.4 (823) · %0.0 · 10.9 | %20.2 · %16.8 / %34.3 / %48.9 (991) · %0.0 · 17.7 | %54.8 · %47.5 / %28.2 / %24.3 (1300) · %0.0 · 13.8 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %17.6 · %15.0 / %0.0 / %85.0 (20) · %33.3 · 8.7 | %35.5 · %29.3 / %0.0 / %70.7 (587) · %14.5 · 20.9 | %89.9 · %84.7 / %0.0 / %15.3 (1132) · %13.7 · 6.7 |
| Darboğaz: Daire | %26.9 | %26.7 | %25.6 |
| Darboğaz: Üçgen | %23.8 | %24.1 | %24.1 |
| Darboğaz: Kare | %25.4 | %25.3 | %25.1 |
| Darboğaz: Artı | %23.9 | %23.9 | %25.2 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.5 | %37.9 | %33.9 |
| Skorun elektrikten gelen payı | %0.7 | %15.4 | %13.5 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %21.0 | %17.0 | %16.8 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.5; deste r² = 0.02; şans r² = 0.03; beceri ×2.19.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.9, Uyumcu ↔ ana bot aynı tohum r² 0.16):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 43.5 | 10.7 | %10.3 | 3.7 | 1.9 | 62/93/61/97 |
| Erken 11–25 | %100.0 | 75.3 | 19.7 | %15.0 | 6.1 | 4.5 | 57/89/54/93 |
| Orta 26–50 | %100.0 | 107.2 | 28.7 | %16.8 | 6.8 | 5.1 | 49/82/52/90 |
| Geç 51–80 | %99.4 | 139.3 | 37.7 | %17.8 | 7.2 | 4.9 | 38/78/52/87 |
| Uzun 81+ | %45.8 | 170.4 | 46.1 | %17.7 | 7.5 | 4.4 | 26/45/62/86 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.6 / Üçgen %24.1 / Kare %25.1 / Artı %25.2 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.19 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %49.5 (ham: tamam %42.1, düşen %32.9, sonda açık %25.0; 8469 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %82.7 (ham: tamam %72.3, düşen %10.8, sonda açık %16.9; 1394 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %54.8 (ham: tamam %47.5, düşen %28.2, sonda açık %24.3; 1300 görev; ayrıca 232 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %89.9 (ham: tamam %84.7, düşen %0.0, sonda açık %15.3; 1132 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (20/5194) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.82 (127 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.28 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %16.8 | ≤ %15.0 | UYARI |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %37.5 (1614), Hat %77.7 (274) | ikisi de ≥ %35.0 | GEÇTİ |

## hat-kenar-1-2

Değişiklik: hatKenarEnCok=2. Bot başına 1000 oyun, tohum 1000–1999. Süre 17.1 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 26.1 (3.8) | 49.2 (14.5) | 59.8 (16.5) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 34 / 47 / 67 | 40 / 58 / 81 |
| Skor en düşük–en yüksek | 16–42 | 23–140 | 23–123 |
| Uzunluk ort. (%99 / en çok) | 45.4 (50 / 57) | 66.8 (103 / 137) | 82.6 (127 / 148) |
| Kusursuz oranı | %0.0 | %16.8 | %16.8 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.4 | 11.2 / 10.6 | 13.9 / 23.7 |
| 10 karoda doğan görev | 1.34 | 1.37 | 1.52 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.4 · %1.7 / %40.2 / %58.0 (4762) · %0.0 · 10.9 | %40.5 · %33.0 / %31.4 / %35.6 (7016) · %0.3 · 12.7 | %54.1 · %46.2 / %30.2 / %23.7 (9338) · %0.6 · 11.2 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.5 / %2.7 / %96.8 (370) · %0.0 · 25.5 | %13.2 · %10.6 / %19.2 / %70.2 (526) · %0.0 · 25.3 | %54.8 · %47.2 / %20.6 / %32.2 (699) · %0.0 · 21.6 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.8 · %1.3 / %37.7 / %61.0 (912) · %0.0 · 14.2 | %20.1 · %16.6 / %31.6 / %51.8 (1025) · %0.0 · 17.7 | %60.5 · %53.7 / %26.0 / %20.2 (1379) · %0.0 · 14.0 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %33.3 · %28.0 / %0.0 / %72.0 (25) · %0.0 · 17.0 | %38.2 · %32.6 / %0.0 / %67.4 (616) · %13.4 · 20.7 | %97.9 · %94.0 / %0.0 / %6.0 (1133) · %15.2 · 5.3 |
| Darboğaz: Daire | %25.6 | %26.2 | %25.9 |
| Darboğaz: Üçgen | %23.1 | %23.2 | %22.5 |
| Darboğaz: Kare | %24.7 | %25.2 | %26.9 |
| Darboğaz: Artı | %26.6 | %25.4 | %24.8 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.0 | %36.8 | %33.5 |
| Skorun elektrikten gelen payı | %0.8 | %17.3 | %14.8 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %10.3 | %10.0 | %9.6 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %31.9; deste r² = 0.02; şans r² = 0.03; beceri ×2.29.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.7, Uyumcu ↔ ana bot aynı tohum r² 0.19):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 48.3 | 10.6 | %5.0 | 4.3 | 2.1 | 67/75/65/100 |
| Erken 11–25 | %100.0 | 84.4 | 19.3 | %8.3 | 6.9 | 4.7 | 61/61/64/100 |
| Orta 26–50 | %100.0 | 120.6 | 28.1 | %9.8 | 7.5 | 5.1 | 51/50/59/98 |
| Geç 51–80 | %99.7 | 158.2 | 37.0 | %10.3 | 7.9 | 4.9 | 46/51/58/96 |
| Uzun 81+ | %49.7 | 193.8 | 45.4 | %10.1 | 8.6 | 4.7 | 33/4/37/97 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.9 / Üçgen %22.5 / Kare %26.9 / Artı %24.8 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.29 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %54.1 (ham: tamam %46.2, düşen %30.2, sonda açık %23.7; 9338 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %54.8 (ham: tamam %47.2, düşen %20.6, sonda açık %32.2; 699 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %60.5 (ham: tamam %53.7, düşen %26.0, sonda açık %20.2; 1379 görev; ayrıca 331 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %97.9 (ham: tamam %94.0, düşen %0.0, sonda açık %6.0; 1133 görev) | %30.0–%85.0 | KALDI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (25/5381) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.82 (127 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.28 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %9.6 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %45.8 (1826), Hat %51.2 (123) | ikisi de ≥ %35.0 | GEÇTİ |

## hat-kenar-2-4

Değişiklik: hatKenarEnAz=2, hatKenarEnCok=4. Bot başına 1000 oyun, tohum 1000–1999. Süre 16.0 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.7 (3.9) | 46.8 (13.2) | 54.6 (15.2) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 32 / 45 / 64 | 37 / 53 / 76 |
| Skor en düşük–en yüksek | 11–40 | 20–107 | 22–120 |
| Uzunluk ort. (%99 / en çok) | 45.5 (49 / 55) | 65.6 (101 / 117) | 77.9 (120 / 149) |
| Kusursuz oranı | %0.0 | %15.1 | %15.4 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 9.9 / 10.7 | 12.0 / 20.9 |
| 10 karoda doğan görev | 1.33 | 1.38 | 1.49 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.7 / %40.2 / %58.1 (4753) · %1.2 · 10.5 | %39.2 · %31.9 / %31.6 / %36.5 (6916) · %0.7 · 12.3 | %50.5 · %43.0 / %30.3 / %26.7 (8599) · %0.6 · 11.0 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %7.7 · %5.0 / %0.0 / %95.0 (383) · %0.0 · 19.4 | %53.5 · %40.4 / %0.2 / %59.4 (549) · %0.0 · 21.1 | %86.2 · %70.1 / %0.1 / %29.7 (683) · %0.0 · 18.8 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.5 · %1.1 / %35.6 / %63.3 (907) · %0.0 · 11.3 | %20.9 · %17.1 / %30.5 / %52.4 (1016) · %0.0 · 17.9 | %57.7 · %51.4 / %25.5 / %23.1 (1279) · %0.0 · 13.0 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %22.7 · %21.7 / %0.0 / %78.3 (23) · %20.0 · 9.6 | %32.1 · %26.7 / %0.0 / %73.3 (596) · %13.8 · 20.9 | %82.9 · %77.8 / %0.0 / %22.2 (1038) · %11.8 · 5.9 |
| Darboğaz: Daire | %27.5 | %25.7 | %27.0 |
| Darboğaz: Üçgen | %25.2 | %24.9 | %24.3 |
| Darboğaz: Kare | %25.0 | %24.6 | %24.2 |
| Darboğaz: Artı | %22.4 | %24.8 | %24.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.1 | %37.1 | %34.4 |
| Skorun elektrikten gelen payı | %0.8 | %16.4 | %14.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %18.7 | %18.3 | %18.5 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.3; deste r² = 0.03; şans r² = 0.04; beceri ×2.12.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.4, Uyumcu ↔ ana bot aynı tohum r² 0.21):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 45.1 | 10.7 | %10.4 | 4.1 | 1.9 | 60/97/61/96 |
| Erken 11–25 | %100.0 | 77.9 | 19.8 | %16.6 | 6.8 | 4.3 | 54/92/62/89 |
| Orta 26–50 | %100.0 | 111.7 | 29.2 | %18.7 | 7.3 | 4.8 | 50/86/57/81 |
| Geç 51–80 | %98.8 | 144.7 | 38.2 | %19.7 | 7.8 | 4.6 | 40/71/51/75 |
| Uzun 81+ | %39.1 | 176.8 | 46.5 | %19.2 | 8.1 | 4.2 | 23/—/46/86 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %27.0 / Üçgen %24.3 / Kare %24.2 / Artı %24.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.12 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %50.5 (ham: tamam %43.0, düşen %30.3, sonda açık %26.7; 8599 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %86.2 (ham: tamam %70.1, düşen %0.1, sonda açık %29.7; 683 görev) | %30.0–%85.0 | UYARI |
| D4.3 Enerji görevi başarısı (Planlayici) | %57.7 (ham: tamam %51.4, düşen %25.5, sonda açık %23.1; 1279 görev; ayrıca 300 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %82.9 (ham: tamam %77.8, düşen %0.0, sonda açık %22.2; 1038 görev) | %30.0–%85.0 | GEÇTİ |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (24/4831) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.67 (120 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.36 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.28 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %18.5 | ≤ %15.0 | UYARI |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %39.9 (1465), Hat %70.5 (95) | ikisi de ≥ %35.0 | GEÇTİ |

## bolunme-0

Değişiklik: bolunme=0. Bot başına 1000 oyun, tohum 1000–1999. Süre 17.6 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 26.0 (3.9) | 48.6 (13.6) | 58.5 (17.1) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 33 / 46 / 67 | 39 / 56 / 81 |
| Skor en düşük–en yüksek | 13–40 | 20–107 | 24–125 |
| Uzunluk ort. (%99 / en çok) | 45.5 (51 / 57) | 66.4 (100 / 149) | 82.0 (133 / 163) |
| Kusursuz oranı | %0.0 | %16.1 | %16.2 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 10.7 / 10.7 | 13.3 / 23.7 |
| 10 karoda doğan görev | 1.33 | 1.38 | 1.52 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.0 · %2.2 / %38.8 / %59.1 (4748) · %1.9 · 12.8 | %40.7 · %32.9 / %30.7 / %36.4 (6956) · %0.4 · 12.4 | %54.2 · %46.3 / %29.2 / %24.5 (9182) · %0.5 · 11.4 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.5 / %0.5 / %99.0 (384) · %0.0 · 12.5 | %29.9 · %23.2 / %8.4 / %68.4 (547) · %0.0 · 24.1 | %69.4 · %57.3 / %8.8 / %33.9 (705) · %0.0 · 19.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.0 · %2.2 / %36.1 / %61.7 (919) · %0.0 · 12.1 | %19.6 · %15.9 / %28.7 / %55.4 (1058) · %0.0 · 18.4 | %61.0 · %52.5 / %23.5 / %24.0 (1420) · %0.0 · 14.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %13.3 · %10.5 / %0.0 / %89.5 (19) · %0.0 · 5.0 | %35.1 · %30.4 / %0.0 / %69.6 (578) · %14.2 · 20.9 | %93.3 · %89.8 / %0.0 / %10.2 (1170) · %12.6 · 5.6 |
| Darboğaz: Daire | %26.3 | %25.6 | %27.8 |
| Darboğaz: Üçgen | %25.5 | %25.1 | %24.2 |
| Darboğaz: Kare | %21.9 | %24.0 | %24.3 |
| Darboğaz: Artı | %26.3 | %25.5 | %23.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %26.9 | %37.7 | %33.7 |
| Skorun elektrikten gelen payı | %0.7 | %17.7 | %15.0 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.8 | %13.4 | %13.2 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %31.7; deste r² = 0.03; şans r² = 0.03; beceri ×2.25.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.1, Uyumcu ↔ ana bot aynı tohum r² 0.22):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.6 | %6.9 | 4.2 | 2.0 | 65/84/62/95 |
| Erken 11–25 | %100.0 | 81.6 | 19.5 | %11.7 | 6.9 | 4.6 | 60/80/62/96 |
| Orta 26–50 | %100.0 | 117.3 | 28.6 | %13.3 | 7.4 | 5.1 | 53/65/63/91 |
| Geç 51–80 | %99.6 | 153.2 | 37.5 | %14.0 | 7.9 | 4.9 | 45/58/58/93 |
| Uzun 81+ | %48.0 | 187.6 | 46.2 | %14.1 | 8.3 | 4.4 | 33/—/52/98 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %27.8 / Üçgen %24.2 / Kare %24.3 / Artı %23.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.25 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %54.2 (ham: tamam %46.3, düşen %29.2, sonda açık %24.5; 9182 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %69.4 (ham: tamam %57.3, düşen %8.8, sonda açık %33.9; 705 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %61.0 (ham: tamam %52.5, düşen %23.5, sonda açık %24.0; 1420 görev; ayrıca 305 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.3 (ham: tamam %89.8, düşen %0.0, sonda açık %10.2; 1170 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (23/5401) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.96 (133 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.2 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %44.6 (1734), Hat %57.9 (107) | ikisi de ≥ %35.0 | GEÇTİ |

## bolunme-30

Değişiklik: bolunme=30. Bot başına 1000 oyun, tohum 1000–1999. Süre 16.1 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.7 (3.7) | 46.0 (12.6) | 54.4 (15.6) |
| Skor %10 / ortanca / %90 | 21 / 26 / 30 | 32 / 44 / 63 | 37 / 52 / 76 |
| Skor en düşük–en yüksek | 14–38 | 22–121 | 24–135 |
| Uzunluk ort. (%99 / en çok) | 45.5 (50 / 57) | 64.5 (96 / 121) | 77.7 (124 / 141) |
| Kusursuz oranı | %0.0 | %15.4 | %15.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.4 | 9.9 / 9.6 | 12.2 / 20.5 |
| 10 karoda doğan görev | 1.35 | 1.39 | 1.51 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.6 · %1.9 / %42.3 / %55.7 (4819) · %3.2 · 12.2 | %36.7 · %29.8 / %34.3 / %35.9 (6909) · %0.3 · 12.7 | %49.8 · %42.4 / %32.3 / %25.2 (8735) · %0.8 · 11.4 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.7 · %1.1 / %1.3 / %97.6 (372) · %0.0 · 5.3 | %25.9 · %19.9 / %7.3 / %72.8 (518) · %0.0 · 25.9 | %67.1 · %54.0 / %10.2 / %35.8 (668) · %0.0 · 20.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.8 · %1.3 / %39.4 / %59.3 (908) · %0.0 · 15.1 | %18.7 · %15.2 / %36.0 / %48.8 (1013) · %0.0 · 15.0 | %55.6 · %47.9 / %28.6 / %23.5 (1322) · %0.0 · 12.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %13.3 · %9.1 / %0.0 / %90.9 (22) · %0.0 · 11.0 | %35.4 · %29.9 / %0.0 / %70.1 (529) · %19.0 · 17.9 | %92.7 · %88.6 / %0.0 / %11.4 (988) · %15.1 · 5.3 |
| Darboğaz: Daire | %27.2 | %26.5 | %27.4 |
| Darboğaz: Üçgen | %24.1 | %22.5 | %22.4 |
| Darboğaz: Kare | %24.3 | %25.3 | %27.1 |
| Darboğaz: Artı | %24.4 | %25.7 | %23.2 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %26.8 | %36.9 | %34.6 |
| Skorun elektrikten gelen payı | %0.8 | %16.1 | %13.7 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.6 | %13.3 | %13.2 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %31.8; deste r² = 0.04; şans r² = 0.04; beceri ×2.12.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.9, Uyumcu ↔ ana bot aynı tohum r² 0.22):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.3 | 10.7 | %7.0 | 4.2 | 1.8 | 63/83/59/99 |
| Erken 11–25 | %100.0 | 81.8 | 19.5 | %11.7 | 6.7 | 4.4 | 55/74/60/97 |
| Orta 26–50 | %100.0 | 116.9 | 28.5 | %13.4 | 7.4 | 4.8 | 49/63/53/92 |
| Geç 51–80 | %99.2 | 152.2 | 37.4 | %14.1 | 7.7 | 4.5 | 37/55/52/89 |
| Uzun 81+ | %38.2 | 186.5 | 45.7 | %13.8 | 8.3 | 4.3 | 29/—/48/92 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %27.4 / Üçgen %22.4 / Kare %27.1 / Artı %23.2 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.12 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %49.8 (ham: tamam %42.4, düşen %32.3, sonda açık %25.2; 8735 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %67.1 (ham: tamam %54.0, düşen %10.2, sonda açık %35.8; 668 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %55.6 (ham: tamam %47.9, düşen %28.6, sonda açık %23.5; 1322 görev; ayrıca 260 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.7 (ham: tamam %88.6, düşen %0.0, sonda açık %11.4; 988 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (29/4699) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.76 (124 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.2 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %37.0 (1464), Hat %54.8 (104) | ikisi de ≥ %35.0 | GEÇTİ |

## gorev-10

Değişiklik: gorevOlasilik=10. Bot başına 1000 oyun, tohum 1000–1999. Süre 11.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.7 (3.8) | 42.0 (10.8) | 46.5 (11.9) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 30 / 40 / 55 | 34 / 45 / 62 |
| Skor en düşük–en yüksek | 12–40 | 20–102 | 20–103 |
| Uzunluk ort. (%99 / en çok) | 45.2 (49 / 53) | 59.1 (86 / 95) | 65.9 (100 / 131) |
| Kusursuz oranı | %0.0 | %15.1 | %15.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.2 | 8.9 / 5.2 | 10.4 / 10.4 |
| 10 karoda doğan görev | 0.77 | 0.81 | 0.88 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.6 / %39.8 / %58.6 (2725) · %4.5 · 10.5 | %39.4 · %30.9 / %30.0 / %39.1 (3631) · %0.4 · 11.6 | %53.4 · %43.8 / %29.3 / %26.9 (4268) · %0.9 · 10.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.7 · %0.5 / %1.4 / %98.2 (221) · %0.0 · 2.0 | %27.6 · %21.1 / %5.3 / %73.6 (265) · %0.0 · 21.1 | %68.5 · %56.9 / %6.9 / %36.3 (306) · %0.0 · 17.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.7 / %39.8 / %58.5 (540) · %0.0 · 17.4 | %19.0 · %14.7 / %32.5 / %52.8 (591) · %0.0 · 15.7 | %59.1 · %50.1 / %24.2 / %25.7 (669) · %0.0 · 12.5 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %50.0 · %38.5 / %0.0 / %61.5 (13) · %20.0 · 12.8 | %37.8 · %31.1 / %0.0 / %68.9 (293) · %14.3 · 20.1 | %93.4 · %89.4 / %0.0 / %10.6 (526) · %12.8 · 4.5 |
| Darboğaz: Daire | %26.0 | %26.5 | %27.2 |
| Darboğaz: Üçgen | %23.5 | %23.6 | %25.1 |
| Darboğaz: Kare | %25.9 | %25.0 | %24.5 |
| Darboğaz: Artı | %24.6 | %25.0 | %23.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %37.8 | %35.6 |
| Skorun elektrikten gelen payı | %0.8 | %16.1 | %14.9 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.0 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.1; deste r² = 0.04; şans r² = 0.05; beceri ×1.81.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %0.8, Uyumcu ↔ ana bot aynı tohum r² 0.25):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.6 | %7.1 | 4.2 | 1.3 | 63/98/67/97 |
| Erken 11–25 | %100.0 | 81.4 | 19.4 | %11.8 | 6.9 | 3.1 | 58/76/59/97 |
| Orta 26–50 | %100.0 | 116.1 | 28.3 | %13.4 | 7.5 | 3.7 | 50/53/54/91 |
| Geç 51–80 | %97.3 | 147.1 | 36.1 | %13.9 | 8.2 | 3.6 | 37/54/61/94 |
| Uzun 81+ | %9.0 | 180.3 | 44.0 | %13.5 | 9.0 | 3.9 | —/—/—/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %27.2 / Üçgen %25.1 / Kare %24.5 / Artı %23.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.81 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %53.4 (ham: tamam %43.8, düşen %29.3, sonda açık %26.9; 4268 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %68.5 (ham: tamam %56.9, düşen %6.9, sonda açık %36.3; 306 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %59.1 (ham: tamam %50.1, düşen %24.2, sonda açık %25.7; 669 görev; ayrıca 162 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.4 (ham: tamam %89.4, düşen %0.0, sonda açık %10.6; 526 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (16/2377) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.22 (100 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 0.80 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.26 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %37.0 (416), Hat %54.2 (24) | ikisi de ≥ %35.0 | GEÇTİ |

## gorev-15

Değişiklik: gorevOlasilik=15. Bot başına 1000 oyun, tohum 1000–1999. Süre 13.6 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.8 (3.9) | 45.2 (12.3) | 51.8 (14.6) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 32 / 43 / 60 | 36 / 49 / 73 |
| Skor en düşük–en yüksek | 12–42 | 20–104 | 25–109 |
| Uzunluk ort. (%99 / en çok) | 45.4 (50 / 57) | 62.7 (92 / 113) | 72.9 (114 / 140) |
| Kusursuz oranı | %0.0 | %15.6 | %16.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.4 | 9.8 / 7.9 | 11.6 / 16.2 |
| 10 karoda doğan görev | 1.08 | 1.11 | 1.22 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.8 · %2.0 / %40.1 / %57.9 (3819) · %2.6 · 10.8 | %39.7 · %31.6 / %30.8 / %37.6 (5331) · %0.6 · 12.1 | %53.1 · %44.4 / %30.1 / %25.5 (6581) · %0.6 · 10.7 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.3 / %1.3 / %98.3 (301) · %0.0 · 2.0 | %28.9 · %23.2 / %6.1 / %70.8 (380) · %0.0 · 22.7 | %70.2 · %57.4 / %7.8 / %34.8 (488) · %0.0 · 18.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.2 · %1.6 / %39.9 / %58.5 (752) · %0.0 · 17.2 | %18.9 · %15.2 / %33.4 / %51.4 (805) · %0.0 · 16.8 | %57.6 · %50.1 / %24.3 / %25.6 (988) · %0.0 · 12.9 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %47.4 · %42.9 / %0.0 / %57.1 (21) · %11.1 · 19.4 | %38.7 · %32.2 / %0.0 / %67.8 (463) · %15.4 · 18.5 | %92.6 · %88.4 / %0.0 / %11.6 (822) · %14.0 · 5.0 |
| Darboğaz: Daire | %26.3 | %27.1 | %27.4 |
| Darboğaz: Üçgen | %23.5 | %23.2 | %24.5 |
| Darboğaz: Kare | %25.8 | %25.0 | %24.5 |
| Darboğaz: Artı | %24.5 | %24.7 | %23.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.1 | %37.0 | %35.1 |
| Skorun elektrikten gelen payı | %0.8 | %16.7 | %14.8 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.1 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.1; deste r² = 0.02; şans r² = 0.03; beceri ×2.00.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.4, Uyumcu ↔ ana bot aynı tohum r² 0.25):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.6 | %7.1 | 4.2 | 1.6 | 63/93/65/96 |
| Erken 11–25 | %100.0 | 81.6 | 19.4 | %11.7 | 6.9 | 3.9 | 59/74/56/98 |
| Orta 26–50 | %100.0 | 116.7 | 28.4 | %13.3 | 7.4 | 4.3 | 50/63/55/90 |
| Geç 51–80 | %98.6 | 150.3 | 36.8 | %13.9 | 8.1 | 4.2 | 42/60/57/90 |
| Uzun 81+ | %25.7 | 184.1 | 44.6 | %12.8 | 8.5 | 4.0 | 32/—/—/100 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %27.4 / Üçgen %24.5 / Kare %24.5 / Artı %23.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.00 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %53.1 (ham: tamam %44.4, düşen %30.1, sonda açık %25.5; 6581 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %70.2 (ham: tamam %57.4, düşen %7.8, sonda açık %34.8; 488 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %57.6 (ham: tamam %50.1, düşen %24.3, sonda açık %25.6; 988 görev; ayrıca 234 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.6 (ham: tamam %88.4, düşen %0.0, sonda açık %11.6; 822 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (18/3697) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.53 (114 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.11 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.28 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %42.1 (914), Hat %59.6 (52) | ikisi de ≥ %35.0 | GEÇTİ |

## gorev-25

Değişiklik: gorevOlasilik=25. Bot başına 1000 oyun, tohum 1000–1999. Süre 21.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 26.0 (3.9) | 50.9 (14.9) | 65.4 (20.4) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 34 / 48 / 71 | 42 / 62 / 94 |
| Skor en düşük–en yüksek | 12–42 | 20–118 | 23–146 |
| Uzunluk ort. (%99 / en çok) | 45.6 (53 / 57) | 69.3 (106 / 135) | 89.9 (144 / 186) |
| Kusursuz oranı | %0.0 | %16.5 | %16.4 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 11.5 / 12.9 | 14.8 / 30.1 |
| 10 karoda doğan görev | 1.58 | 1.59 | 1.77 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.6 · %1.9 / %40.7 / %57.4 (5648) · %1.9 · 11.1 | %39.4 · %32.5 / %32.4 / %35.1 (8420) · %0.4 · 12.9 | %52.9 · %45.9 / %30.7 / %23.4 (11726) · %0.5 · 12.0 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.0 · %0.7 / %1.5 / %97.8 (457) · %0.0 · 11.3 | %32.9 · %26.0 / %6.7 / %67.2 (638) · %0.0 · 24.3 | %72.2 · %60.4 / %8.4 / %31.2 (910) · %0.0 · 20.1 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.6 · %2.0 / %40.3 / %57.7 (1065) · %0.0 · 16.7 | %19.5 · %16.1 / %32.8 / %51.2 (1233) · %0.0 · 18.2 | %59.9 · %53.2 / %26.4 / %20.4 (1734) · %0.0 · 14.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %40.0 · %32.0 / %0.0 / %68.0 (25) · %12.5 · 16.9 | %37.0 · %32.0 / %0.0 / %68.0 (732) · %14.5 · 20.3 | %92.6 · %89.5 / %0.0 / %10.5 (1520) · %12.8 · 6.0 |
| Darboğaz: Daire | %26.2 | %27.5 | %28.2 |
| Darboğaz: Üçgen | %23.8 | %23.9 | %22.2 |
| Darboğaz: Kare | %25.2 | %23.7 | %25.7 |
| Darboğaz: Artı | %24.7 | %24.9 | %23.9 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.1 | %36.3 | %32.8 |
| Skorun elektrikten gelen payı | %0.8 | %17.3 | %15.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.4 | %13.2 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.1; deste r² = 0.02; şans r² = 0.02; beceri ×2.52.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %5.0, Uyumcu ↔ ana bot aynı tohum r² 0.14):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.2 | 10.7 | %7.0 | 4.2 | 2.3 | 65/90/66/98 |
| Erken 11–25 | %100.0 | 81.9 | 19.5 | %11.5 | 6.9 | 5.3 | 59/81/62/98 |
| Orta 26–50 | %100.0 | 117.3 | 28.5 | %13.1 | 7.3 | 5.6 | 53/77/60/92 |
| Geç 51–80 | %99.2 | 154.3 | 37.8 | %13.9 | 7.9 | 5.4 | 45/59/52/89 |
| Uzun 81+ | %64.0 | 193.3 | 47.3 | %13.9 | 8.6 | 4.9 | 34/17/63/93 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %28.2 / Üçgen %22.2 / Kare %25.7 / Artı %23.9 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.52 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %52.9 (ham: tamam %45.9, düşen %30.7, sonda açık %23.4; 11726 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %72.2 (ham: tamam %60.4, düşen %8.4, sonda açık %31.2; 910 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %59.9 (ham: tamam %53.2, düşen %26.4, sonda açık %20.4; 1734 görev; ayrıca 418 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.6 (ham: tamam %89.5, düşen %0.0, sonda açık %10.5; 1520 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (29/6854) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.20 (144 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.60 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.31 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.2 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %44.8 (2476), Hat %59.0 (166) | ikisi de ≥ %35.0 | GEÇTİ |

## gorev-30

Değişiklik: gorevOlasilik=30. Bot başına 1000 oyun, tohum 1000–1999. Süre 24.5 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 26.0 (4.0) | 53.6 (16.4) | 71.9 (23.2) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 35 / 51 / 75 | 46 / 68 / 103 |
| Skor en düşük–en yüksek | 12–42 | 20–130 | 23–171 |
| Uzunluk ort. (%99 / en çok) | 45.6 (53 / 57) | 72.5 (112 / 156) | 98.6 (170 / 238) |
| Kusursuz oranı | %0.0 | %16.9 | %16.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 12.3 / 15.3 | 16.4 / 37.1 |
| 10 karoda doğan görev | 1.79 | 1.77 | 1.97 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %2.0 / %41.1 / %56.9 (6401) · %1.6 · 11.3 | %39.2 · %32.9 / %33.1 / %34.1 (9833) · %0.4 · 13.4 | %52.2 · %46.1 / %30.9 / %23.0 (14394) · %0.5 · 12.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.9 · %0.6 / %1.4 / %98.1 (513) · %0.0 · 11.3 | %33.2 · %26.5 / %7.2 / %66.4 (755) · %0.0 · 26.2 | %71.1 · %60.7 / %9.4 / %29.9 (1117) · %0.0 · 21.9 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.5 · %1.9 / %40.4 / %57.7 (1218) · %0.0 · 17.2 | %20.9 · %17.5 / %32.9 / %49.5 (1433) · %0.0 · 18.8 | %60.9 · %54.8 / %26.5 / %18.7 (2110) · %0.0 · 14.7 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %32.0 · %29.6 / %0.0 / %70.4 (27) · %25.0 · 16.4 | %35.6 · %30.8 / %0.0 / %69.2 (850) · %14.9 · 22.0 | %92.5 · %89.8 / %0.0 / %10.2 (1821) · %13.6 · 6.4 |
| Darboğaz: Daire | %26.4 | %27.4 | %26.6 |
| Darboğaz: Üçgen | %23.8 | %23.8 | %23.8 |
| Darboğaz: Kare | %25.1 | %24.7 | %25.2 |
| Darboğaz: Artı | %24.7 | %24.2 | %24.4 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.0 | %36.1 | %32.2 |
| Skorun elektrikten gelen payı | %0.8 | %17.7 | %15.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.5 | %13.1 |
| Erken çöküş | %0.0 | %0.1 | %0.2 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.1; deste r² = 0.01; şans r² = 0.01; beceri ×2.76.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %4.8, Uyumcu ↔ ana bot aynı tohum r² 0.15):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.2 | 10.7 | %7.0 | 4.2 | 2.6 | 66/90/64/96 |
| Erken 11–25 | %100.0 | 81.9 | 19.5 | %11.5 | 6.8 | 6.0 | 59/82/62/98 |
| Orta 26–50 | %100.0 | 117.5 | 28.5 | %13.0 | 7.3 | 6.1 | 54/74/63/93 |
| Geç 51–80 | %99.6 | 155.0 | 38.0 | %13.9 | 7.9 | 5.7 | 45/61/57/90 |
| Uzun 81+ | %74.7 | 200.3 | 48.9 | %13.5 | 8.3 | 5.3 | 35/34/58/88 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %26.6 / Üçgen %23.8 / Kare %25.2 / Artı %24.4 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.76 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.01 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %52.2 (ham: tamam %46.1, düşen %30.9, sonda açık %23.0; 14394 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %71.1 (ham: tamam %60.7, düşen %9.4, sonda açık %29.9; 1117 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %60.9 (ham: tamam %54.8, düşen %26.5, sonda açık %18.7; 2110 görev; ayrıca 531 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.5 (ham: tamam %89.8, düşen %0.0, sonda açık %10.2; 1821 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (35/8465) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.2 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.78 (170 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.79 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.32 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.1 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %45.1 (3139), Hat %61.4 (215) | ikisi de ≥ %35.0 | GEÇTİ |

## gorev-azalma-70

Açık görev başına olasılık daha hızlı düşer (aynı anda az görev).

Değişiklik: gorevAzalma=70. Bot başına 1000 oyun, tohum 1000–1999. Süre 14.0 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.9 (3.9) | 45.7 (12.3) | 53.7 (14.9) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 32 / 44 / 61 | 36 / 51 / 75 |
| Skor en düşük–en yüksek | 12–42 | 20–115 | 27–120 |
| Uzunluk ort. (%99 / en çok) | 45.4 (51 / 57) | 63.3 (93 / 118) | 75.2 (117 / 136) |
| Kusursuz oranı | %0.0 | %15.7 | %16.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.4 | 9.9 / 8.4 | 12.0 / 18.2 |
| 10 karoda doğan görev | 1.08 | 1.11 | 1.27 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.9 · %2.2 / %42.1 / %55.7 (3844) · %2.3 · 11.2 | %40.6 · %33.5 / %31.6 / %34.9 (5360) · %0.4 · 12.1 | %54.6 · %46.4 / %29.5 / %24.1 (7078) · %0.5 · 10.8 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.0 · %0.7 / %1.0 / %98.3 (303) · %0.0 · 5.5 | %30.1 · %25.5 / %6.0 / %68.5 (384) · %0.0 · 22.5 | %73.0 · %60.3 / %7.4 / %32.3 (524) · %0.0 · 19.1 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.2 · %1.7 / %42.1 / %56.1 (757) · %0.0 · 18.1 | %19.5 · %16.1 / %35.5 / %48.3 (805) · %0.0 · 17.0 | %58.9 · %51.6 / %25.0 / %23.4 (1052) · %0.0 · 13.0 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %47.4 · %42.9 / %0.0 / %57.1 (21) · %11.1 · 19.4 | %38.9 · %32.0 / %0.0 / %68.0 (466) · %14.8 · 19.6 | %93.8 · %89.1 / %0.0 / %10.9 (901) · %11.8 · 5.1 |
| Darboğaz: Daire | %26.3 | %25.9 | %28.3 |
| Darboğaz: Üçgen | %23.5 | %23.8 | %22.7 |
| Darboğaz: Kare | %25.6 | %24.4 | %25.0 |
| Darboğaz: Artı | %24.6 | %25.8 | %24.0 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %36.9 | %34.3 |
| Skorun elektrikten gelen payı | %0.8 | %16.8 | %15.0 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.2 | %13.0 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.1; deste r² = 0.02; şans r² = 0.03; beceri ×2.07.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.0, Uyumcu ↔ ana bot aynı tohum r² 0.18):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.7 | %7.1 | 4.2 | 2.0 | 65/89/66/97 |
| Erken 11–25 | %100.0 | 81.6 | 19.4 | %11.6 | 6.9 | 4.3 | 60/76/57/100 |
| Orta 26–50 | %100.0 | 117.0 | 28.4 | %13.1 | 7.4 | 4.5 | 52/68/56/90 |
| Geç 51–80 | %99.1 | 150.8 | 37.0 | %14.1 | 8.2 | 4.2 | 44/62/56/91 |
| Uzun 81+ | %30.8 | 181.3 | 44.5 | %13.7 | 8.4 | 3.9 | 26/—/—/100 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %28.3 / Üçgen %22.7 / Kare %25.0 / Artı %24.0 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.07 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %54.6 (ham: tamam %46.4, düşen %29.5, sonda açık %24.1; 7078 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %73.0 (ham: tamam %60.3, düşen %7.4, sonda açık %32.3; 524 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %58.9 (ham: tamam %51.6, düşen %25.0, sonda açık %23.4; 1052 görev; ayrıca 244 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.8 (ham: tamam %89.1, düşen %0.0, sonda açık %10.9; 901 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (17/4144) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.60 (117 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.15 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.28 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %44.1 (1070), Hat %62.1 (58) | ikisi de ≥ %35.0 | GEÇTİ |

## gorev-azalma-95

Değişiklik: gorevAzalma=95. Bot başına 1000 oyun, tohum 1000–1999. Süre 20.9 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 26.0 (4.0) | 51.3 (16.0) | 64.4 (21.9) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 34 / 49 / 73 | 40 / 60 / 95 |
| Skor en düşük–en yüksek | 12–42 | 20–163 | 23–175 |
| Uzunluk ort. (%99 / en çok) | 45.6 (53 / 57) | 69.7 (114 / 179) | 88.9 (159 / 209) |
| Kusursuz oranı | %0.0 | %16.6 | %16.3 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 11.6 / 13.1 | 14.5 / 29.4 |
| 10 karoda doğan görev | 1.64 | 1.68 | 1.78 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.6 · %1.8 / %39.1 / %59.1 (5865) · %1.9 · 11.0 | %38.7 · %31.3 / %31.7 / %37.1 (8998) · %0.5 · 12.9 | %52.1 · %44.8 / %31.3 / %23.9 (11783) · %0.6 · 12.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.0 · %0.6 / %1.1 / %98.3 (463) · %0.0 · 9.0 | %29.7 · %22.6 / %7.1 / %70.3 (673) · %0.0 · 24.6 | %71.3 · %59.8 / %7.9 / %32.2 (884) · %0.0 · 21.2 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %1.9 / %38.1 / %60.0 (1102) · %0.0 · 15.7 | %19.5 · %15.7 / %31.8 / %52.5 (1294) · %0.0 · 18.6 | %59.5 · %52.3 / %26.5 / %21.2 (1696) · %0.0 · 14.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %42.9 · %36.0 / %0.0 / %64.0 (25) · %11.1 · 19.4 | %37.1 · %32.0 / %0.0 / %68.0 (723) · %12.6 · 21.6 | %92.4 · %90.1 / %0.0 / %9.9 (1461) · %12.3 · 6.1 |
| Darboğaz: Daire | %26.3 | %27.0 | %28.2 |
| Darboğaz: Üçgen | %23.7 | %24.2 | %23.6 |
| Darboğaz: Kare | %25.4 | %24.5 | %24.5 |
| Darboğaz: Artı | %24.6 | %24.3 | %23.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.0 | %36.2 | %33.1 |
| Skorun elektrikten gelen payı | %0.8 | %17.4 | %15.0 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.5 | %13.1 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.1; deste r² = 0.01; şans r² = 0.02; beceri ×2.48.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %5.3, Uyumcu ↔ ana bot aynı tohum r² 0.17):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.7 | %7.0 | 4.2 | 2.1 | 64/88/64/98 |
| Erken 11–25 | %100.0 | 81.7 | 19.4 | %11.6 | 6.9 | 4.9 | 59/82/60/99 |
| Orta 26–50 | %100.0 | 117.2 | 28.5 | %13.1 | 7.3 | 5.5 | 53/76/59/90 |
| Geç 51–80 | %99.1 | 154.4 | 37.8 | %13.9 | 7.9 | 5.5 | 44/61/56/90 |
| Uzun 81+ | %59.3 | 196.9 | 48.1 | %13.7 | 8.4 | 5.1 | 36/25/60/92 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %28.2 / Üçgen %23.6 / Kare %24.5 / Artı %23.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.48 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %52.1 (ham: tamam %44.8, düşen %31.3, sonda açık %23.9; 11783 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %71.3 (ham: tamam %59.8, düşen %7.9, sonda açık %32.2; 884 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %59.5 (ham: tamam %52.3, düşen %26.5, sonda açık %21.2; 1696 görev; ayrıca 431 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.4 (ham: tamam %90.1, düşen %0.0, sonda açık %9.9; 1461 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (34/6700) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.53 (159 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.61 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.34 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.1 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %43.6 (2541), Hat %60.8 (166) | ikisi de ≥ %35.0 | GEÇTİ |

## buyutme-taban-3

Değişiklik: buyutmeTaban=3. Bot başına 1000 oyun, tohum 1000–1999. Süre 17.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 26.0 (3.9) | 49.8 (14.5) | 60.9 (18.0) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 34 / 47 / 70 | 40 / 58 / 84 |
| Skor en düşük–en yüksek | 12–42 | 21–118 | 23–142 |
| Uzunluk ort. (%99 / en çok) | 45.7 (53 / 57) | 68.2 (106 / 136) | 84.5 (134 / 160) |
| Kusursuz oranı | %0.0 | %16.4 | %16.3 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 11.2 / 12.0 | 13.7 / 25.8 |
| 10 karoda doğan görev | 1.35 | 1.39 | 1.54 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %4.2 · %3.1 / %40.0 / %56.9 (4832) · %2.0 · 11.4 | %43.4 · %35.9 / %30.3 / %33.8 (7213) · %0.9 · 11.1 | %56.8 · %48.9 / %28.2 / %22.9 (9611) · %0.9 · 10.2 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.5 / %1.3 / %98.1 (375) · %0.0 · 5.5 | %30.6 · %24.3 / %6.0 / %69.8 (536) · %0.0 · 23.9 | %72.2 · %61.3 / %8.6 / %30.2 (713) · %0.0 · 20.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.7 / %39.9 / %58.3 (919) · %0.0 · 18.1 | %19.2 · %15.5 / %32.5 / %52.0 (1056) · %0.0 · 17.3 | %58.7 · %52.2 / %26.9 / %20.9 (1395) · %0.0 · 13.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %40.7 · %30.6 / %0.0 / %69.4 (36) · %9.1 · 18.3 | %37.8 · %32.3 / %0.0 / %67.7 (682) · %12.3 · 19.9 | %92.6 · %89.5 / %0.0 / %10.5 (1314) · %13.8 · 5.5 |
| Darboğaz: Daire | %26.6 | %27.9 | %26.2 |
| Darboğaz: Üçgen | %23.8 | %23.7 | %23.3 |
| Darboğaz: Kare | %25.2 | %23.0 | %26.0 |
| Darboğaz: Artı | %24.5 | %25.4 | %24.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.1 | %36.5 | %33.6 |
| Skorun elektrikten gelen payı | %0.8 | %17.1 | %15.1 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.4 | %13.3 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.1; deste r² = 0.01; şans r² = 0.02; beceri ×2.34.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.9, Uyumcu ↔ ana bot aynı tohum r² 0.17):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.7 | %7.0 | 4.2 | 2.5 | 70/89/62/98 |
| Erken 11–25 | %100.0 | 81.8 | 19.4 | %11.6 | 6.9 | 4.8 | 64/78/60/97 |
| Orta 26–50 | %100.0 | 117.3 | 28.5 | %13.2 | 7.4 | 5.2 | 57/74/60/91 |
| Geç 51–80 | %99.3 | 153.3 | 37.7 | %14.2 | 8.0 | 5.0 | 46/58/53/91 |
| Uzun 81+ | %52.5 | 189.9 | 46.5 | %14.0 | 8.4 | 4.6 | 37/26/52/89 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %26.2 / Üçgen %23.3 / Kare %26.0 / Artı %24.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.34 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %56.8 (ham: tamam %48.9, düşen %28.2, sonda açık %22.9; 9611 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %72.2 (ham: tamam %61.3, düşen %8.6, sonda açık %30.2; 713 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %58.7 (ham: tamam %52.2, düşen %26.9, sonda açık %20.9; 1395 görev; ayrıca 348 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.6 (ham: tamam %89.5, düşen %0.0, sonda açık %10.5; 1314 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.8 (44/5862) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.98 (134 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.39 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.3 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %46.0 (1871), Hat %57.7 (123) | ikisi de ≥ %35.0 | GEÇTİ |

## buyutme-taban-5

Değişiklik: buyutmeTaban=5. Bot başına 1000 oyun, tohum 1000–1999. Süre 15.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.8 (3.8) | 46.8 (13.1) | 56.1 (15.9) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 32 / 45 / 64 | 37 / 54 / 78 |
| Skor en düşük–en yüksek | 12–42 | 20–107 | 23–115 |
| Uzunluk ort. (%99 / en çok) | 45.3 (49 / 57) | 64.5 (96 / 116) | 78.4 (126 / 147) |
| Kusursuz oranı | %0.0 | %15.8 | %16.3 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.3 | 10.2 / 9.3 | 12.8 / 20.7 |
| 10 karoda doğan görev | 1.34 | 1.37 | 1.49 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.4 · %1.0 / %40.5 / %58.4 (4772) · %4.0 · 11.5 | %35.8 · %28.8 / %32.7 / %38.4 (6792) · %0.2 · 14.2 | %49.5 · %41.9 / %32.1 / %26.0 (8749) · %0.3 · 12.7 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.5 / %1.3 / %98.1 (372) · %0.0 · 5.5 | %30.8 · %24.1 / %5.8 / %70.1 (498) · %0.0 · 23.4 | %73.1 · %61.7 / %8.1 / %30.2 (642) · %0.0 · 19.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.8 / %39.8 / %58.4 (912) · %0.0 · 18.1 | %18.9 · %15.5 / %33.5 / %51.0 (985) · %0.0 · 16.8 | %57.7 · %50.4 / %25.9 / %23.7 (1289) · %0.0 · 13.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %37.5 · %30.0 / %0.0 / %70.0 (10) · %0.0 · 23.7 | %36.7 · %31.2 / %0.0 / %68.8 (526) · %15.2 · 18.4 | %91.4 · %88.0 / %0.0 / %12.0 (1029) · %13.8 · 5.6 |
| Darboğaz: Daire | %25.9 | %26.0 | %27.1 |
| Darboğaz: Üçgen | %23.5 | %24.6 | %22.3 |
| Darboğaz: Kare | %25.8 | %24.3 | %25.6 |
| Darboğaz: Artı | %24.8 | %25.1 | %25.0 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.1 | %36.8 | %34.5 |
| Skorun elektrikten gelen payı | %0.8 | %16.9 | %15.1 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.2 | %13.0 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.1; deste r² = 0.02; şans r² = 0.02; beceri ×2.17.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.9, Uyumcu ↔ ana bot aynı tohum r² 0.17):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.7 | %7.1 | 4.2 | 1.6 | 59/88/63/94 |
| Erken 11–25 | %100.0 | 81.6 | 19.4 | %11.7 | 6.9 | 4.3 | 55/78/53/98 |
| Orta 26–50 | %100.0 | 116.7 | 28.4 | %13.2 | 7.5 | 4.8 | 49/73/57/89 |
| Geç 51–80 | %99.0 | 152.2 | 37.3 | %13.9 | 8.0 | 4.8 | 39/62/57/89 |
| Uzun 81+ | %40.6 | 185.7 | 45.5 | %13.9 | 8.3 | 4.4 | 26/—/52/93 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %27.1 / Üçgen %22.3 / Kare %25.6 / Artı %25.0 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.17 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %49.5 (ham: tamam %41.9, düşen %32.1, sonda açık %26.0; 8749 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %73.1 (ham: tamam %61.7, düşen %8.1, sonda açık %30.2; 642 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %57.7 (ham: tamam %50.4, düşen %25.9, sonda açık %23.7; 1289 görev; ayrıca 313 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.4 (ham: tamam %88.0, düşen %0.0, sonda açık %12.0; 1029 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.2 (10/4713) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.80 (126 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.36 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.28 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %38.8 (1498), Hat %62.1 (95) | ikisi de ≥ %35.0 | GEÇTİ |

## buyutme-adim-15

Değişiklik: buyutmeAdim=15. Bot başına 1000 oyun, tohum 1000–1999. Süre 15.4 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.9 (3.9) | 46.9 (12.9) | 55.3 (15.8) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 33 / 45 / 64 | 37 / 53 / 78 |
| Skor en düşük–en yüksek | 12–42 | 20–106 | 23–114 |
| Uzunluk ort. (%99 / en çok) | 45.5 (51 / 57) | 64.6 (97 / 121) | 77.4 (118 / 142) |
| Kusursuz oranı | %0.0 | %15.9 | %16.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.4 | 10.3 / 9.4 | 12.4 / 20.0 |
| 10 karoda doğan görev | 1.34 | 1.37 | 1.49 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.5 · %1.8 / %40.3 / %57.8 (4799) · %1.1 · 11.7 | %36.3 · %29.2 / %32.2 / %38.5 (6810) · %0.2 · 13.5 | %49.0 · %41.1 / %31.2 / %27.7 (8627) · %0.2 · 12.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.5 / %1.3 / %98.1 (372) · %0.0 · 5.5 | %30.9 · %24.2 / %5.8 / %70.0 (500) · %0.0 · 23.3 | %71.8 · %60.9 / %8.1 / %31.0 (626) · %0.0 · 19.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.7 / %40.1 / %58.2 (916) · %0.0 · 18.1 | %18.8 · %15.4 / %33.3 / %51.3 (997) · %0.0 · 16.8 | %56.8 · %50.4 / %27.2 / %22.4 (1265) · %0.0 · 13.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %47.4 · %40.9 / %0.0 / %59.1 (22) · %11.1 · 19.4 | %37.0 · %31.8 / %0.0 / %68.2 (528) · %14.3 · 19.3 | %92.1 · %88.4 / %0.0 / %11.6 (987) · %12.9 · 5.5 |
| Darboğaz: Daire | %26.2 | %26.1 | %27.5 |
| Darboğaz: Üçgen | %23.5 | %24.9 | %22.9 |
| Darboğaz: Kare | %25.6 | %24.1 | %26.1 |
| Darboğaz: Artı | %24.7 | %24.9 | %23.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.1 | %36.6 | %34.3 |
| Skorun elektrikten gelen payı | %0.8 | %17.0 | %15.0 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.2 | %13.0 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.1; deste r² = 0.01; şans r² = 0.02; beceri ×2.14.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.6, Uyumcu ↔ ana bot aynı tohum r² 0.19):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.7 | %7.0 | 4.2 | 2.0 | 65/88/63/96 |
| Erken 11–25 | %100.0 | 81.7 | 19.4 | %11.6 | 6.9 | 4.5 | 57/77/57/98 |
| Orta 26–50 | %100.0 | 117.1 | 28.4 | %13.1 | 7.4 | 4.6 | 46/69/54/89 |
| Geç 51–80 | %99.1 | 152.2 | 37.3 | %14.0 | 8.0 | 4.5 | 32/59/55/91 |
| Uzun 81+ | %37.1 | 185.7 | 45.5 | %13.6 | 8.6 | 4.1 | 19/—/—/83 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %27.5 / Üçgen %22.9 / Kare %26.1 / Artı %23.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.14 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %49.0 (ham: tamam %41.1, düşen %31.2, sonda açık %27.7; 8627 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %71.8 (ham: tamam %60.9, düşen %8.1, sonda açık %31.0; 626 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %56.8 (ham: tamam %50.4, düşen %27.2, sonda açık %22.4; 1265 görev; ayrıca 287 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.1 (ham: tamam %88.4, düşen %0.0, sonda açık %11.6; 987 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.2 (8/4562) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.62 (118 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.36 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %31.7 (1371), Hat %58.6 (87) | ikisi de ≥ %35.0 | UYARI |

## buyutme-adim-30

Değişiklik: buyutmeAdim=30. Bot başına 1000 oyun, tohum 1000–1999. Süre 16.7 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.9 (3.9) | 48.0 (13.7) | 57.5 (16.9) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 33 / 46 / 66 | 37 / 55 / 81 |
| Skor en düşük–en yüksek | 12–42 | 20–118 | 23–126 |
| Uzunluk ort. (%99 / en çok) | 45.5 (51 / 57) | 65.9 (102 / 131) | 80.2 (129 / 136) |
| Kusursuz oranı | %0.0 | %16.1 | %16.2 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 10.6 / 10.4 | 13.0 / 22.2 |
| 10 karoda doğan görev | 1.34 | 1.38 | 1.51 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %2.0 / %40.3 / %57.8 (4803) · %2.1 · 11.4 | %39.1 · %31.8 / %31.7 / %36.5 (6976) · %0.4 · 12.8 | %51.9 · %44.2 / %30.7 / %25.1 (8990) · %0.4 · 11.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.5 / %1.3 / %98.1 (372) · %0.0 · 5.5 | %31.3 · %24.6 / %5.9 / %69.5 (509) · %0.0 · 23.5 | %73.0 · %61.0 / %7.4 / %31.7 (666) · %0.0 · 19.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.7 / %40.1 / %58.2 (916) · %0.0 · 18.1 | %19.0 · %15.5 / %33.2 / %51.2 (1017) · %0.0 · 16.8 | %57.4 · %51.1 / %26.1 / %22.8 (1311) · %0.0 · 13.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %47.4 · %37.5 / %0.0 / %62.5 (24) · %11.1 · 19.4 | %36.8 · %31.0 / %0.0 / %69.0 (581) · %13.9 · 18.8 | %93.4 · %90.3 / %0.0 / %9.7 (1104) · %13.6 · 5.6 |
| Darboğaz: Daire | %26.4 | %26.2 | %26.7 |
| Darboğaz: Üçgen | %23.6 | %24.2 | %23.2 |
| Darboğaz: Kare | %25.4 | %24.5 | %26.2 |
| Darboğaz: Artı | %24.6 | %25.0 | %24.0 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.1 | %36.6 | %34.1 |
| Skorun elektrikten gelen payı | %0.8 | %16.9 | %15.0 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.3 | %13.0 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.1; deste r² = 0.01; şans r² = 0.02; beceri ×2.22.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.0, Uyumcu ↔ ana bot aynı tohum r² 0.19):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.7 | %7.0 | 4.2 | 2.0 | 65/88/64/96 |
| Erken 11–25 | %100.0 | 81.7 | 19.4 | %11.6 | 6.9 | 4.6 | 59/80/57/98 |
| Orta 26–50 | %100.0 | 117.2 | 28.5 | %13.1 | 7.4 | 4.9 | 50/71/58/91 |
| Geç 51–80 | %99.1 | 152.9 | 37.5 | %14.0 | 8.0 | 4.8 | 40/61/52/92 |
| Uzun 81+ | %44.3 | 187.8 | 46.0 | %13.8 | 8.5 | 4.2 | 27/—/45/94 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %26.7 / Üçgen %23.2 / Kare %26.2 / Artı %24.0 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.22 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %51.9 (ham: tamam %44.2, düşen %30.7, sonda açık %25.1; 8990 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %73.0 (ham: tamam %61.0, düşen %7.4, sonda açık %31.7; 666 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %57.4 (ham: tamam %51.1, düşen %26.1, sonda açık %22.8; 1311 görev; ayrıca 322 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.4 (ham: tamam %90.3, düşen %0.0, sonda açık %9.7; 1104 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.3 (16/5053) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.87 (129 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %39.5 (1636), Hat %61.2 (103) | ikisi de ≥ %35.0 | GEÇTİ |

## odul-3

Değişiklik: gorevOdul=3. Bot başına 1000 oyun, tohum 1000–1999. Süre 13.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.8 (3.8) | 44.9 (11.4) | 50.7 (12.9) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 32 / 43 / 60 | 36 / 49 / 68 |
| Skor en düşük–en yüksek | 12–41 | 20–99 | 23–114 |
| Uzunluk ort. (%99 / en çok) | 45.4 (50 / 55) | 62.3 (88 / 112) | 71.9 (104 / 119) |
| Kusursuz oranı | %0.0 | %15.5 | %15.5 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.4 | 9.7 / 7.6 | 11.1 / 15.7 |
| 10 karoda doğan görev | 1.35 | 1.40 | 1.54 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %2.0 / %40.3 / %57.7 (4796) · %2.1 · 11.3 | %40.0 · %32.3 / %31.4 / %36.4 (6676) · %0.5 · 12.0 | %53.5 · %45.0 / %29.9 / %25.2 (8206) · %0.5 · 10.7 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.5 / %1.3 / %98.1 (372) · %0.0 · 5.5 | %29.8 · %23.6 / %5.8 / %70.7 (484) · %0.0 · 22.5 | %72.6 · %59.8 / %6.5 / %33.7 (599) · %0.0 · 18.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.8 / %40.0 / %58.3 (911) · %0.0 · 18.1 | %19.0 · %15.3 / %33.1 / %51.5 (984) · %0.0 · 16.3 | %56.7 · %48.5 / %25.3 / %26.2 (1236) · %0.0 · 12.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %44.4 · %33.3 / %0.0 / %66.7 (24) · %12.5 · 16.6 | %36.7 · %29.9 / %0.0 / %70.1 (569) · %14.1 · 18.2 | %93.6 · %88.8 / %0.0 / %11.2 (1018) · %13.4 · 5.2 |
| Darboğaz: Daire | %26.2 | %26.9 | %27.1 |
| Darboğaz: Üçgen | %23.6 | %25.0 | %21.9 |
| Darboğaz: Kare | %25.5 | %24.2 | %24.6 |
| Darboğaz: Artı | %24.7 | %24.0 | %26.4 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %37.1 | %34.6 |
| Skorun elektrikten gelen payı | %0.8 | %16.8 | %14.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.2 | %12.8 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.1; deste r² = 0.03; şans r² = 0.03; beceri ×1.96.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %1.4, Uyumcu ↔ ana bot aynı tohum r² 0.23):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.7 | %7.0 | 4.2 | 1.7 | 65/88/63/96 |
| Erken 11–25 | %100.0 | 81.7 | 19.4 | %11.6 | 6.9 | 3.9 | 59/76/56/98 |
| Orta 26–50 | %100.0 | 117.2 | 28.5 | %13.1 | 7.4 | 4.2 | 50/67/55/90 |
| Geç 51–80 | %98.9 | 151.1 | 37.0 | %13.8 | 8.1 | 4.1 | 40/59/52/94 |
| Uzun 81+ | %23.2 | 181.1 | 44.0 | %12.8 | 8.7 | 3.6 | 17/—/—/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %27.1 / Üçgen %21.9 / Kare %24.6 / Artı %26.4 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.96 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %53.5 (ham: tamam %45.0, düşen %29.9, sonda açık %25.2; 8206 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %72.6 (ham: tamam %59.8, düşen %6.5, sonda açık %33.7; 599 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %56.7 (ham: tamam %48.5, düşen %25.3, sonda açık %26.2; 1236 görev; ayrıca 282 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.6 (ham: tamam %88.8, düşen %0.0, sonda açık %11.2; 1018 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (17/4646) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.31 (104 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.40 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.25 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.8 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %40.3 (1118), Hat %58.6 (58) | ikisi de ≥ %35.0 | GEÇTİ |

## odul-5

Değişiklik: gorevOdul=5. Bot başına 1000 oyun, tohum 1000–1999. Süre 20.9 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 26.0 (4.0) | 52.1 (16.6) | 67.8 (24.0) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 34 / 49 / 75 | 41 / 64 / 102 |
| Skor en düşük–en yüksek | 12–45 | 20–139 | 23–236 |
| Uzunluk ort. (%99 / en çok) | 45.6 (52 / 60) | 70.8 (116 / 158) | 92.4 (161 / 253) |
| Kusursuz oranı | %0.0 | %16.8 | %16.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 11.9 / 13.9 | 15.6 / 31.8 |
| 10 karoda doğan görev | 1.34 | 1.36 | 1.48 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %2.0 / %40.3 / %57.7 (4814) · %2.1 · 11.3 | %39.2 · %32.5 / %32.3 / %35.2 (7347) · %0.4 · 12.9 | %52.7 · %45.7 / %30.5 / %23.8 (10185) · %0.5 · 12.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.5 / %1.3 / %98.1 (373) · %0.0 · 5.5 | %31.6 · %25.0 / %6.8 / %68.1 (543) · %0.0 · 24.8 | %72.5 · %61.0 / %8.2 / %30.8 (757) · %0.0 · 20.8 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.7 / %40.2 / %58.1 (916) · %0.0 · 18.1 | %19.5 · %15.8 / %32.8 / %51.4 (1073) · %0.0 · 18.0 | %59.6 · %53.6 / %26.1 / %20.3 (1454) · %0.0 · 14.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %47.4 · %37.5 / %0.0 / %62.5 (24) · %11.1 · 19.4 | %38.4 · %33.3 / %0.0 / %66.7 (630) · %13.8 · 21.4 | %93.6 · %91.1 / %0.0 / %8.9 (1276) · %13.3 · 6.2 |
| Darboğaz: Daire | %26.4 | %26.9 | %24.7 |
| Darboğaz: Üçgen | %23.6 | %24.4 | %23.5 |
| Darboğaz: Kare | %25.1 | %23.2 | %26.5 |
| Darboğaz: Artı | %24.9 | %25.6 | %25.4 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.1 | %35.9 | %32.9 |
| Skorun elektrikten gelen payı | %0.8 | %17.3 | %15.7 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.5 | %13.3 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.1; deste r² = 0.01; şans r² = 0.01; beceri ×2.61.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %7.7, Uyumcu ↔ ana bot aynı tohum r² 0.16):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.7 | %7.0 | 4.2 | 2.4 | 65/89/64/97 |
| Erken 11–25 | %100.0 | 81.7 | 19.4 | %11.6 | 6.9 | 5.3 | 59/84/58/98 |
| Orta 26–50 | %100.0 | 117.2 | 28.5 | %13.1 | 7.4 | 5.7 | 53/77/59/93 |
| Geç 51–80 | %99.1 | 153.8 | 37.7 | %14.0 | 8.0 | 5.6 | 45/63/59/91 |
| Uzun 81+ | %64.8 | 195.7 | 48.0 | %14.0 | 8.5 | 5.0 | 36/20/55/92 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.7 / Üçgen %23.5 / Kare %26.5 / Artı %25.4 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.61 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.01 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %52.7 (ham: tamam %45.7, düşen %30.5, sonda açık %23.8; 10185 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %72.5 (ham: tamam %61.0, düşen %8.2, sonda açık %30.8; 757 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %59.6 (ham: tamam %53.6, düşen %26.1, sonda açık %20.3; 1454 görev; ayrıca 377 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.6 (ham: tamam %91.1, düşen %0.0, sonda açık %8.9; 1276 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (24/5895) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.58 (161 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.34 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.35 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.3 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %45.1 (2143), Hat %63.3 (139) | ikisi de ≥ %35.0 | GEÇTİ |

## odul-6

Değişiklik: gorevOdul=6. Bot başına 1000 oyun, tohum 1000–1999. Süre 24.6 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 26.0 (4.1) | 56.8 (21.0) | 79.8 (32.6) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 35 / 53 / 83 | 43 / 73 / 123 |
| Skor en düşük–en yüksek | 12–45 | 20–178 | 23–321 |
| Uzunluk ort. (%99 / en çok) | 45.7 (53 / 63) | 76.0 (140 / 185) | 106.6 (204 / 330) |
| Kusursuz oranı | %0.0 | %17.5 | %17.6 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 13.3 / 17.7 | 18.7 / 42.9 |
| 10 karoda doğan görev | 1.34 | 1.33 | 1.45 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %2.0 / %40.3 / %57.7 (4821) · %2.1 · 11.3 | %38.9 · %32.8 / %32.8 / %34.4 (7736) · %0.5 · 13.6 | %51.8 · %45.8 / %31.2 / %23.0 (11481) · %0.6 · 13.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.5 / %1.3 / %98.1 (373) · %0.0 · 5.5 | %33.0 · %26.5 / %7.4 / %66.1 (578) · %0.0 · 28.1 | %73.5 · %61.8 / %8.7 / %29.5 (878) · %0.0 · 22.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.7 / %40.4 / %57.9 (919) · %0.0 · 18.1 | %19.8 · %16.4 / %32.8 / %50.8 (1131) · %0.0 · 19.8 | %60.8 · %55.1 / %26.6 / %18.3 (1639) · %0.0 · 14.9 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %47.4 · %37.5 / %0.0 / %62.5 (24) · %11.1 · 19.4 | %38.8 · %34.8 / %0.0 / %65.2 (678) · %13.6 · 23.4 | %93.7 · %92.2 / %0.0 / %7.8 (1449) · %12.6 · 7.1 |
| Darboğaz: Daire | %26.7 | %27.8 | %26.0 |
| Darboğaz: Üçgen | %23.7 | %23.6 | %23.3 |
| Darboğaz: Kare | %25.0 | %23.7 | %26.0 |
| Darboğaz: Artı | %24.7 | %24.9 | %24.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.1 | %35.5 | %31.6 |
| Skorun elektrikten gelen payı | %0.8 | %17.7 | %16.5 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.7 | %13.5 |
| Erken çöküş | %0.0 | %0.1 | %0.6 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.1; deste r² = 0.00; şans r² = 0.01; beceri ×3.06.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %10.6, Uyumcu ↔ ana bot aynı tohum r² 0.13):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.7 | %7.0 | 4.2 | 2.8 | 65/90/64/97 |
| Erken 11–25 | %100.0 | 81.7 | 19.4 | %11.6 | 6.9 | 6.1 | 59/85/59/98 |
| Orta 26–50 | %100.0 | 117.2 | 28.5 | %13.1 | 7.4 | 6.4 | 54/81/63/94 |
| Geç 51–80 | %99.1 | 154.2 | 37.8 | %14.0 | 8.0 | 6.3 | 47/72/63/93 |
| Uzun 81+ | %75.2 | 205.9 | 50.7 | %14.2 | 8.5 | 5.7 | 38/40/54/90 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %26.0 / Üçgen %23.3 / Kare %26.0 / Artı %24.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×3.06 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.01 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %51.8 (ham: tamam %45.8, düşen %31.2, sonda açık %23.0; 11481 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %73.5 (ham: tamam %61.8, düşen %8.7, sonda açık %29.5; 878 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %60.8 (ham: tamam %55.1, düşen %26.6, sonda açık %18.3; 1639 görev; ayrıca 448 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.7 (ham: tamam %92.2, düşen %0.0, sonda açık %7.8; 1449 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (29/6706) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.6 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×4.53 (204 karo) | ≤ ×3.00 | KALDI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.31 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.41 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.5 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %47.4 (2388), Hat %71.6 (162) | ikisi de ≥ %35.0 | GEÇTİ |

## hat-gorev-1

Değişiklik: hatGorevTaban=1. Bot başına 1000 oyun, tohum 1000–1999. Süre 17.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 26.0 (3.9) | 49.0 (14.0) | 59.2 (17.7) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 34 / 46 / 68 | 39 / 57 / 84 |
| Skor en düşük–en yüksek | 12–42 | 20–115 | 23–135 |
| Uzunluk ort. (%99 / en çok) | 45.7 (52 / 57) | 67.4 (104 / 131) | 82.4 (127 / 148) |
| Kusursuz oranı | %0.0 | %16.3 | %16.4 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 10.9 / 11.4 | 13.5 / 23.9 |
| 10 karoda doğan görev | 1.35 | 1.39 | 1.52 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %2.0 / %40.3 / %57.8 (4827) · %2.1 · 11.3 | %39.6 · %32.5 / %31.5 / %36.1 (7148) · %0.4 · 12.5 | %52.1 · %44.8 / %30.8 / %24.3 (9313) · %0.5 · 11.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %18.2 · %12.0 / %0.5 / %87.5 (375) · %0.0 · 9.3 | %64.4 · %53.1 / %2.9 / %44.1 (522) · %0.0 · 16.2 | %92.3 · %80.4 / %3.1 / %16.4 (700) · %0.0 · 9.6 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.7 / %40.0 / %58.3 (920) · %0.0 · 18.1 | %19.0 · %15.5 / %33.2 / %51.3 (1042) · %0.0 · 17.1 | %58.3 · %51.8 / %26.2 / %21.9 (1358) · %0.0 · 13.0 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %42.3 · %33.3 / %0.0 / %66.7 (33) · %27.3 · 15.9 | %36.0 · %29.7 / %0.0 / %70.3 (650) · %15.5 · 18.3 | %92.2 · %89.5 / %0.0 / %10.5 (1183) · %13.6 · 5.8 |
| Darboğaz: Daire | %27.1 | %26.5 | %28.2 |
| Darboğaz: Üçgen | %23.0 | %24.3 | %22.5 |
| Darboğaz: Kare | %25.1 | %23.9 | %25.8 |
| Darboğaz: Artı | %24.8 | %25.2 | %23.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.1 | %36.7 | %33.9 |
| Skorun elektrikten gelen payı | %0.8 | %16.9 | %14.9 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.4 | %13.2 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.1; deste r² = 0.01; şans r² = 0.02; beceri ×2.27.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %4.5, Uyumcu ↔ ana bot aynı tohum r² 0.19):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.2 | 10.7 | %7.0 | 4.2 | 2.2 | 65/98/64/98 |
| Erken 11–25 | %100.0 | 81.7 | 19.4 | %11.6 | 6.9 | 4.7 | 59/97/56/96 |
| Orta 26–50 | %100.0 | 117.1 | 28.5 | %13.2 | 7.4 | 5.1 | 52/93/58/90 |
| Geç 51–80 | %99.3 | 152.8 | 37.6 | %14.2 | 7.9 | 4.9 | 41/89/57/90 |
| Uzun 81+ | %49.7 | 187.9 | 46.0 | %13.7 | 8.7 | 4.3 | 29/50/54/95 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %28.2 / Üçgen %22.5 / Kare %25.8 / Artı %23.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.27 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %52.1 (ham: tamam %44.8, düşen %30.8, sonda açık %24.3; 9313 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %92.3 (ham: tamam %80.4, düşen %3.1, sonda açık %16.4; 700 görev) | %30.0–%85.0 | UYARI |
| D4.3 Enerji görevi başarısı (Planlayici) | %58.3 (ham: tamam %51.8, düşen %26.2, sonda açık %21.9; 1358 görev; ayrıca 319 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.2 (ham: tamam %89.5, düşen %0.0, sonda açık %10.5; 1183 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (20/5441) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.82 (127 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.2 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %40.8 (1792), Hat %89.3 (131) | ikisi de ≥ %35.0 | GEÇTİ |

## hat-gorev-3

Değişiklik: hatGorevTaban=3. Bot başına 1000 oyun, tohum 1000–1999. Süre 15.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.9 (3.9) | 47.7 (13.6) | 57.2 (17.2) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 33 / 45 / 65 | 37 / 55 / 80 |
| Skor en düşük–en yüksek | 12–42 | 20–115 | 23–128 |
| Uzunluk ort. (%99 / en çok) | 45.5 (51 / 57) | 65.7 (102 / 131) | 79.7 (125 / 147) |
| Kusursuz oranı | %0.0 | %16.0 | %16.1 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 10.5 / 10.2 | 12.9 / 21.9 |
| 10 karoda doğan görev | 1.34 | 1.38 | 1.50 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %2.0 / %40.3 / %57.7 (4800) · %2.1 · 11.3 | %39.7 · %32.4 / %31.6 / %36.1 (6952) · %0.4 · 12.4 | %52.7 · %45.2 / %30.3 / %24.5 (8920) · %0.5 · 11.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.0 · %0.0 / %1.3 / %98.7 (371) · %0.0 · 0.0 | %14.0 · %10.9 / %7.7 / %81.4 (506) · %0.0 · 30.1 | %50.6 · %41.5 / %11.0 / %47.6 (656) · %0.0 · 28.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.7 / %40.1 / %58.2 (916) · %0.0 · 18.1 | %19.1 · %15.5 / %32.7 / %51.8 (1020) · %0.0 · 17.1 | %58.6 · %51.5 / %25.5 / %23.0 (1308) · %0.0 · 13.5 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %47.4 · %37.5 / %0.0 / %62.5 (24) · %11.1 · 19.4 | %37.8 · %31.3 / %0.0 / %68.7 (578) · %14.4 · 18.6 | %95.2 · %91.8 / %0.0 / %8.2 (1072) · %12.4 · 5.5 |
| Darboğaz: Daire | %26.4 | %26.0 | %27.3 |
| Darboğaz: Üçgen | %23.6 | %24.4 | %22.1 |
| Darboğaz: Kare | %25.4 | %24.6 | %25.8 |
| Darboğaz: Artı | %24.5 | %25.1 | %24.8 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.1 | %36.7 | %34.0 |
| Skorun elektrikten gelen payı | %0.8 | %16.8 | %14.9 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.3 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.1; deste r² = 0.02; şans r² = 0.02; beceri ×2.21.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.3, Uyumcu ↔ ana bot aynı tohum r² 0.21):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.7 | %7.0 | 4.2 | 2.0 | 65/67/64/99 |
| Erken 11–25 | %100.0 | 81.7 | 19.4 | %11.6 | 6.9 | 4.5 | 59/56/57/99 |
| Orta 26–50 | %100.0 | 117.2 | 28.4 | %13.0 | 7.4 | 4.8 | 51/47/58/95 |
| Geç 51–80 | %99.1 | 153.0 | 37.5 | %13.8 | 8.0 | 4.8 | 41/40/57/91 |
| Uzun 81+ | %42.8 | 188.2 | 45.7 | %13.1 | 8.7 | 4.3 | 32/—/52/100 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %27.3 / Üçgen %22.1 / Kare %25.8 / Artı %24.8 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.21 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %52.7 (ham: tamam %45.2, düşen %30.3, sonda açık %24.5; 8920 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %50.6 (ham: tamam %41.5, düşen %11.0, sonda açık %47.6; 656 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %58.6 (ham: tamam %51.5, düşen %25.5, sonda açık %23.0; 1308 görev; ayrıca 316 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %95.2 (ham: tamam %91.8, düşen %0.0, sonda açık %8.2; 1072 görev) | %30.0–%85.0 | KALDI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (19/4974) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.78 (125 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %41.4 (1620), Hat %39.6 (91) | ikisi de ≥ %35.0 | GEÇTİ |

## hat-gorev-adim-25

Değişiklik: hatGorevAdim=25. Bot başına 1000 oyun, tohum 1000–1999. Süre 16.1 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.9 (3.9) | 48.1 (13.8) | 57.4 (17.0) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 33 / 46 / 66 | 37 / 55 / 81 |
| Skor en düşük–en yüksek | 12–42 | 20–118 | 23–128 |
| Uzunluk ort. (%99 / en çok) | 45.5 (51 / 57) | 66.1 (102 / 131) | 80.0 (125 / 147) |
| Kusursuz oranı | %0.0 | %16.1 | %16.1 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 10.6 / 10.5 | 12.9 / 22.1 |
| 10 karoda doğan görev | 1.34 | 1.38 | 1.50 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %2.0 / %40.3 / %57.7 (4800) · %2.1 · 11.3 | %39.8 · %32.5 / %31.5 / %36.0 (7001) · %0.4 · 12.5 | %52.7 · %45.2 / %30.4 / %24.4 (8948) · %0.5 · 11.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.4 · %0.3 / %1.3 / %98.4 (372) · %0.0 · 2.0 | %26.3 · %20.4 / %6.5 / %73.1 (510) · %0.0 · 24.9 | %57.6 · %46.0 / %8.1 / %46.0 (668) · %0.0 · 24.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.7 / %40.1 / %58.2 (916) · %0.0 · 18.1 | %19.0 · %15.5 / %33.1 / %51.4 (1021) · %0.0 · 17.1 | %58.3 · %51.4 / %25.8 / %22.8 (1308) · %0.0 · 13.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %47.4 · %37.5 / %0.0 / %62.5 (24) · %11.1 · 19.4 | %36.8 · %30.8 / %0.0 / %69.2 (591) · %13.7 · 18.8 | %94.7 · %91.7 / %0.0 / %8.3 (1098) · %12.9 · 5.6 |
| Darboğaz: Daire | %26.4 | %26.3 | %27.0 |
| Darboğaz: Üçgen | %23.6 | %24.3 | %22.5 |
| Darboğaz: Kare | %25.5 | %24.5 | %25.5 |
| Darboğaz: Artı | %24.5 | %25.0 | %25.0 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.1 | %36.7 | %34.0 |
| Skorun elektrikten gelen payı | %0.8 | %16.8 | %14.9 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.3 | %13.0 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.1; deste r² = 0.02; şans r² = 0.02; beceri ×2.22.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.2, Uyumcu ↔ ana bot aynı tohum r² 0.20):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.7 | %7.0 | 4.2 | 2.0 | 65/88/64/97 |
| Erken 11–25 | %100.0 | 81.7 | 19.4 | %11.6 | 6.9 | 4.6 | 59/80/57/98 |
| Orta 26–50 | %100.0 | 117.2 | 28.5 | %13.1 | 7.4 | 4.9 | 52/48/57/93 |
| Geç 51–80 | %99.1 | 152.8 | 37.5 | %13.9 | 8.0 | 4.7 | 41/15/54/92 |
| Uzun 81+ | %43.7 | 187.2 | 45.7 | %13.5 | 8.6 | 4.2 | 31/—/59/98 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %27.0 / Üçgen %22.5 / Kare %25.5 / Artı %25.0 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.22 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %52.7 (ham: tamam %45.2, düşen %30.4, sonda açık %24.4; 8948 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %57.6 (ham: tamam %46.0, düşen %8.1, sonda açık %46.0; 668 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %58.3 (ham: tamam %51.4, düşen %25.8, sonda açık %22.8; 1308 görev; ayrıca 315 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %94.7 (ham: tamam %91.7, düşen %0.0, sonda açık %8.3; 1098 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (20/5022) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.78 (125 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %40.7 (1647), Hat %15.3 (85) | ikisi de ≥ %35.0 | KALDI |

## enerji-gorev-0

Değişiklik: enerjiGorev=0. Bot başına 1000 oyun, tohum 1000–1999. Süre 13.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.9 (3.9) | 49.2 (14.1) | 57.6 (16.7) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 33 / 47 / 68 | 38 / 55 / 79 |
| Skor en düşük–en yüksek | 12–42 | 20–123 | 27–135 |
| Uzunluk ort. (%99 / en çok) | 45.5 (52 / 57) | 67.5 (105 / 146) | 80.6 (130 / 155) |
| Kusursuz oranı | %0.0 | %16.2 | %15.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 11.0 / 11.5 | 12.8 / 22.8 |
| 10 karoda doğan görev | 1.35 | 1.39 | 1.53 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.6 · %1.9 / %40.3 / %57.8 (5720) · %1.8 · 12.0 | %39.3 · %32.3 / %31.8 / %35.9 (8180) · %0.5 · 12.7 | %53.1 · %45.1 / %30.1 / %24.8 (10425) · %0.6 · 11.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.5 / %1.3 / %98.1 (372) · %0.0 · 5.5 | %30.2 · %24.0 / %6.0 / %70.0 (517) · %0.0 · 24.1 | %73.1 · %62.0 / %7.2 / %30.8 (676) · %0.0 · 19.6 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %40.9 · %29.0 / %0.0 / %71.0 (31) · %11.1 · 19.4 | %37.5 · %31.9 / %0.0 / %68.1 (673) · %12.1 · 19.8 | %93.7 · %89.9 / %0.0 / %10.1 (1263) · %12.7 · 5.6 |
| Darboğaz: Daire | %26.4 | %25.9 | %27.5 |
| Darboğaz: Üçgen | %23.5 | %24.1 | %21.6 |
| Darboğaz: Kare | %25.7 | %25.2 | %26.9 |
| Darboğaz: Artı | %24.4 | %24.8 | %24.1 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %36.5 | %33.9 |
| Skorun elektrikten gelen payı | %0.8 | %17.2 | %14.5 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.4 | %13.0 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.1; deste r² = 0.02; şans r² = 0.02; beceri ×2.22.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.7, Uyumcu ↔ ana bot aynı tohum r² 0.21):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.7 | %7.0 | 4.2 | 2.1 | 65/88/—/99 |
| Erken 11–25 | %100.0 | 81.6 | 19.4 | %11.7 | 6.9 | 4.7 | 59/81/—/98 |
| Orta 26–50 | %100.0 | 117.0 | 28.4 | %13.2 | 7.4 | 4.9 | 52/72/—/92 |
| Geç 51–80 | %99.2 | 153.0 | 37.5 | %13.9 | 8.0 | 4.8 | 41/61/—/92 |
| Uzun 81+ | %46.2 | 187.4 | 45.8 | %13.6 | 8.3 | 4.2 | 29/—/—/89 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %27.5 / Üçgen %21.6 / Kare %26.9 / Artı %24.1 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.22 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %53.1 (ham: tamam %45.1, düşen %30.1, sonda açık %24.8; 10425 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %73.1 (ham: tamam %62.0, düşen %7.2, sonda açık %30.8; 676 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.7 (ham: tamam %89.9, düşen %0.0, sonda açık %10.1; 1263 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (28/5122) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.89 (130 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %41.2 (1864), Hat %61.4 (114) | ikisi de ≥ %35.0 | GEÇTİ |

## enerji-gorev-40

Değişiklik: enerjiGorev=40. Bot başına 1000 oyun, tohum 1000–1999. Süre 19.3 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.9 (3.9) | 47.5 (13.8) | 58.5 (18.2) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 33 / 45 / 65 | 38 / 55 / 84 |
| Skor en düşük–en yüksek | 12–41 | 20–115 | 23–137 |
| Uzunluk ort. (%99 / en çok) | 45.4 (51 / 57) | 65.3 (102 / 124) | 81.3 (133 / 163) |
| Kusursuz oranı | %0.0 | %15.9 | %16.4 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.4 | 10.4 / 9.9 | 13.3 / 22.9 |
| 10 karoda doğan görev | 1.34 | 1.37 | 1.50 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.6 · %1.9 / %40.5 / %57.7 (3908) · %2.7 · 11.2 | %40.3 · %32.8 / %31.8 / %35.4 (5916) · %0.5 · 12.3 | %52.9 · %45.2 / %30.8 / %24.0 (7828) · %0.5 · 11.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.3 · %0.8 / %1.3 / %97.8 (372) · %0.0 · 11.3 | %31.2 · %24.5 / %5.9 / %69.6 (507) · %0.0 · 23.3 | %72.6 · %61.8 / %7.6 / %30.6 (686) · %0.0 · 19.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.0 · %1.5 / %39.7 / %58.8 (1799) · %0.0 · 15.3 | %19.6 · %15.9 / %32.8 / %51.3 (1972) · %0.0 · 16.5 | %57.7 · %50.2 / %25.8 / %24.0 (2650) · %0.0 · 13.6 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %46.2 · %31.6 / %0.0 / %68.4 (19) · %16.7 · 17.7 | %39.2 · %33.0 / %0.0 / %67.0 (525) · %14.5 · 18.3 | %91.8 · %88.1 / %0.0 / %11.9 (1007) · %13.2 · 5.6 |
| Darboğaz: Daire | %26.4 | %25.9 | %27.3 |
| Darboğaz: Üçgen | %23.5 | %24.8 | %23.5 |
| Darboğaz: Kare | %25.4 | %24.6 | %24.1 |
| Darboğaz: Artı | %24.7 | %24.7 | %25.1 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.1 | %36.7 | %33.8 |
| Skorun elektrikten gelen payı | %0.8 | %16.8 | %15.1 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.3 | %13.0 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.1; deste r² = 0.02; şans r² = 0.03; beceri ×2.26.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.7, Uyumcu ↔ ana bot aynı tohum r² 0.19):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.7 | %7.1 | 4.2 | 1.9 | 64/87/61/97 |
| Erken 11–25 | %100.0 | 81.6 | 19.4 | %11.6 | 6.9 | 4.4 | 58/77/60/98 |
| Orta 26–50 | %100.0 | 116.8 | 28.3 | %13.0 | 7.4 | 4.9 | 51/73/56/89 |
| Geç 51–80 | %99.3 | 152.1 | 37.3 | %13.9 | 8.0 | 5.0 | 45/63/55/89 |
| Uzun 81+ | %45.6 | 188.4 | 46.1 | %13.8 | 8.5 | 4.7 | 36/33/57/91 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %27.3 / Üçgen %23.5 / Kare %24.1 / Artı %25.1 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.26 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %52.9 (ham: tamam %45.2, düşen %30.8, sonda açık %24.0; 7828 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %72.6 (ham: tamam %61.8, düşen %7.6, sonda açık %30.6; 686 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %57.7 (ham: tamam %50.2, düşen %25.8, sonda açık %24.0; 2650 görev; ayrıca 655 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %91.8 (ham: tamam %88.1, düşen %0.0, sonda açık %11.9; 1007 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.3 (16/5290) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.96 (133 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.31 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %45.1 (1473), Hat %62.5 (112) | ikisi de ≥ %35.0 | GEÇTİ |

## bayrak-50

Değişiklik: bayrak=50. Bot başına 1000 oyun, tohum 1000–1999. Süre 18.9 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.9 (3.9) | 48.4 (14.0) | 59.0 (18.2) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 33 / 46 / 66 | 38 / 56 / 84 |
| Skor en düşük–en yüksek | 12–42 | 20–118 | 23–140 |
| Uzunluk ort. (%99 / en çok) | 45.5 (51 / 57) | 66.5 (103 / 140) | 82.5 (136 / 157) |
| Kusursuz oranı | %0.0 | %16.1 | %15.4 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 10.7 / 10.7 | 12.7 / 24.8 |
| 10 karoda doğan görev | 1.35 | 1.43 | 1.63 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %2.0 / %40.3 / %57.7 (4799) · %2.1 · 11.3 | %39.8 · %32.6 / %31.7 / %35.7 (6806) · %0.5 · 12.5 | %52.2 · %44.7 / %31.3 / %24.0 (9135) · %0.6 · 11.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.5 / %1.3 / %98.1 (373) · %0.0 · 5.5 | %31.4 · %25.1 / %5.7 / %69.3 (495) · %0.0 · 23.8 | %75.5 · %61.2 / %6.6 / %32.2 (686) · %0.0 · 20.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.7 / %40.2 / %58.0 (915) · %0.0 · 18.1 | %19.3 · %15.7 / %33.3 / %51.0 (1004) · %0.0 · 17.2 | %57.0 · %50.1 / %28.4 / %21.5 (1360) · %0.0 · 13.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %41.7 · %34.9 / %0.0 / %65.1 (43) · %6.7 · 19.9 | %38.2 · %32.0 / %0.0 / %68.0 (1165) · %12.6 · 20.2 | %93.3 · %89.5 / %0.0 / %10.5 (2273) · %14.1 · 5.6 |
| Darboğaz: Daire | %26.4 | %26.6 | %28.3 |
| Darboğaz: Üçgen | %23.6 | %24.0 | %23.7 |
| Darboğaz: Kare | %25.3 | %24.4 | %24.0 |
| Darboğaz: Artı | %24.7 | %24.9 | %24.0 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.1 | %36.5 | %32.8 |
| Skorun elektrikten gelen payı | %0.8 | %17.0 | %14.5 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.3 | %13.1 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.1; deste r² = 0.01; şans r² = 0.01; beceri ×2.28.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.7, Uyumcu ↔ ana bot aynı tohum r² 0.19):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.7 | %7.0 | 4.2 | 2.1 | 64/91/63/98 |
| Erken 11–25 | %100.0 | 81.7 | 19.4 | %11.6 | 6.9 | 4.8 | 57/79/53/97 |
| Orta 26–50 | %100.0 | 117.1 | 28.4 | %13.1 | 7.4 | 5.1 | 51/76/57/92 |
| Geç 51–80 | %99.1 | 152.9 | 37.5 | %14.0 | 7.9 | 4.9 | 43/65/57/91 |
| Uzun 81+ | %48.8 | 189.1 | 46.3 | %13.6 | 8.4 | 4.6 | 32/—/48/94 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %28.3 / Üçgen %23.7 / Kare %24.0 / Artı %24.0 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.28 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.01 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %52.2 (ham: tamam %44.7, düşen %31.3, sonda açık %24.0; 9135 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %75.5 (ham: tamam %61.2, düşen %6.6, sonda açık %32.2; 686 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %57.0 (ham: tamam %50.1, düşen %28.4, sonda açık %21.5; 1360 görev; ayrıca 290 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.3 (ham: tamam %89.5, düşen %0.0, sonda açık %10.5; 2273 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (26/5183) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.02 (136 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.36 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.31 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.1 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %43.2 (1688), Hat %65.3 (101) | ikisi de ≥ %35.0 | GEÇTİ |

## bayrak-75

Değişiklik: bayrak=75. Bot başına 1000 oyun, tohum 1000–1999. Süre 20.9 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.9 (3.9) | 48.7 (14.1) | 58.8 (17.1) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 33 / 46 / 67 | 39 / 57 / 82 |
| Skor en düşük–en yüksek | 12–42 | 20–118 | 23–136 |
| Uzunluk ort. (%99 / en çok) | 45.5 (51 / 57) | 66.8 (105 / 135) | 83.0 (137 / 196) |
| Kusursuz oranı | %0.0 | %16.2 | %14.6 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 10.8 / 11.0 | 12.1 / 25.8 |
| 10 karoda doğan görev | 1.35 | 1.47 | 1.73 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %2.0 / %40.3 / %57.7 (4791) · %2.1 · 11.3 | %39.9 · %32.8 / %31.9 / %35.3 (6630) · %0.5 · 12.4 | %50.6 · %43.3 / %32.3 / %24.4 (9040) · %0.7 · 11.4 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.5 / %1.3 / %98.1 (373) · %0.0 · 5.5 | %32.0 · %26.0 / %5.7 / %68.3 (473) · %0.0 · 24.2 | %72.2 · %60.3 / %7.0 / %32.7 (672) · %0.0 · 20.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.8 / %40.3 / %58.0 (914) · %0.0 · 18.1 | %19.0 · %15.7 / %33.7 / %50.6 (980) · %0.0 · 17.7 | %55.9 · %49.3 / %29.8 / %20.9 (1384) · %0.0 · 13.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %38.3 · %31.1 / %0.0 / %68.9 (74) · %13.0 · 16.6 | %38.4 · %32.5 / %0.0 / %67.5 (1762) · %14.0 · 20.0 | %92.1 · %89.0 / %0.0 / %11.0 (3277) · %12.9 · 5.5 |
| Darboğaz: Daire | %26.2 | %26.8 | %28.8 |
| Darboğaz: Üçgen | %23.6 | %24.5 | %24.1 |
| Darboğaz: Kare | %25.4 | %23.5 | %22.8 |
| Darboğaz: Artı | %24.7 | %25.2 | %24.2 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.1 | %36.3 | %32.4 |
| Skorun elektrikten gelen payı | %0.8 | %17.2 | %14.2 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.3 | %13.2 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.1; deste r² = 0.01; şans r² = 0.01; beceri ×2.27.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.5, Uyumcu ↔ ana bot aynı tohum r² 0.18):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.7 | %7.0 | 4.2 | 2.2 | 64/91/62/98 |
| Erken 11–25 | %100.0 | 81.7 | 19.4 | %11.6 | 6.8 | 4.9 | 55/81/55/96 |
| Orta 26–50 | %100.0 | 116.8 | 28.4 | %13.3 | 7.4 | 5.1 | 49/72/55/90 |
| Geç 51–80 | %99.1 | 152.8 | 37.5 | %14.1 | 7.8 | 4.9 | 41/55/55/90 |
| Uzun 81+ | %49.6 | 189.0 | 46.2 | %13.6 | 8.2 | 4.4 | 31/19/45/91 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %28.8 / Üçgen %24.1 / Kare %22.8 / Artı %24.2 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.27 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.01 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %50.6 (ham: tamam %43.3, düşen %32.3, sonda açık %24.4; 9040 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %72.2 (ham: tamam %60.3, düşen %7.0, sonda açık %32.7; 672 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %55.9 (ham: tamam %49.3, düşen %29.8, sonda açık %20.9; 1384 görev; ayrıca 254 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.1 (ham: tamam %89.0, düşen %0.0, sonda açık %11.0; 3277 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (26/5001) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.04 (137 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.34 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.2 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %41.1 (1677), Hat %54.5 (110) | ikisi de ≥ %35.0 | GEÇTİ |

## enerji-150

Değişiklik: enerji=150. Bot başına 1000 oyun, tohum 1000–1999. Süre 19.0 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.8 (3.9) | 44.5 (11.4) | 53.6 (14.1) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 31 / 43 / 59 | 36 / 52 / 74 |
| Skor en düşük–en yüksek | 12–42 | 19–113 | 23–107 |
| Uzunluk ort. (%99 / en çok) | 45.5 (51 / 57) | 66.5 (101 / 141) | 80.6 (126 / 150) |
| Kusursuz oranı | %0.0 | %16.1 | %16.3 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 10.7 / 10.8 | 13.1 / 22.5 |
| 10 karoda doğan görev | 1.34 | 1.37 | 1.50 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %2.0 / %40.3 / %57.7 (4804) · %2.1 · 11.3 | %40.0 · %32.5 / %31.2 / %36.3 (7012) · %0.4 · 12.6 | %52.5 · %44.7 / %30.2 / %25.1 (9014) · %0.5 · 11.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.5 / %1.3 / %98.1 (372) · %0.0 · 5.5 | %32.8 · %25.0 / %5.2 / %69.8 (524) · %0.0 · 24.5 | %73.6 · %61.7 / %7.3 / %31.0 (661) · %0.0 · 19.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.7 / %40.1 / %58.2 (916) · %0.0 · 18.1 | %22.8 · %18.6 / %32.1 / %49.3 (996) · %0.0 · 16.7 | %57.9 · %51.6 / %26.7 / %21.7 (1341) · %0.0 · 13.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %47.4 · %37.5 / %0.0 / %62.5 (24) · %11.1 · 19.4 | %37.5 · %31.6 / %0.0 / %68.4 (595) · %17.6 · 18.6 | %93.4 · %90.5 / %0.0 / %9.5 (1094) · %13.8 · 5.6 |
| Darboğaz: Daire | %26.2 | %26.7 | %26.5 |
| Darboğaz: Üçgen | %24.2 | %25.2 | %24.0 |
| Darboğaz: Kare | %25.1 | %23.4 | %23.3 |
| Darboğaz: Artı | %24.5 | %24.7 | %26.1 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.0 | %29.0 | %26.5 |
| Skorun elektrikten gelen payı | %0.3 | %10.9 | %9.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.2 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.1; deste r² = 0.02; şans r² = 0.03; beceri ×2.08.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.7, Uyumcu ↔ ana bot aynı tohum r² 0.21):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.2 | 10.7 | %7.0 | 4.0 | 2.0 | 66/89/63/97 |
| Erken 11–25 | %100.0 | 81.8 | 19.4 | %11.5 | 6.5 | 4.6 | 59/75/58/98 |
| Orta 26–50 | %100.0 | 117.3 | 28.4 | %13.0 | 6.9 | 5.0 | 51/73/58/91 |
| Geç 51–80 | %99.2 | 153.0 | 37.4 | %13.8 | 7.3 | 4.8 | 41/67/54/92 |
| Uzun 81+ | %44.6 | 186.5 | 45.5 | %13.7 | 7.5 | 4.3 | 26/—/54/93 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %26.5 / Üçgen %24.0 / Kare %23.3 / Artı %26.1 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.08 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %52.5 (ham: tamam %44.7, düşen %30.2, sonda açık %25.1; 9014 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %73.6 (ham: tamam %61.7, düşen %7.3, sonda açık %31.0; 661 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %57.9 (ham: tamam %51.6, düşen %26.7, sonda açık %21.7; 1341 görev; ayrıca 308 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.4 (ham: tamam %90.5, düşen %0.0, sonda açık %9.5; 1094 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (19/5130) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.80 (126 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.26 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %41.2 (1625), Hat %67.0 (100) | ikisi de ≥ %35.0 | GEÇTİ |

## enerji-300

Değişiklik: enerji=300. Bot başına 1000 oyun, tohum 1000–1999. Süre 17.0 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 26.1 (4.0) | 54.7 (20.1) | 64.8 (23.6) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 35 / 50 / 82 | 39 / 60 / 98 |
| Skor en düşük–en yüksek | 12–42 | 23–163 | 23–167 |
| Uzunluk ort. (%99 / en çok) | 45.5 (51 / 57) | 66.3 (102 / 131) | 80.7 (125 / 155) |
| Kusursuz oranı | %0.0 | %16.1 | %16.2 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 10.7 / 10.6 | 13.0 / 22.7 |
| 10 karoda doğan görev | 1.34 | 1.38 | 1.51 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %2.0 / %40.3 / %57.7 (4804) · %2.1 · 11.3 | %39.8 · %32.6 / %31.5 / %35.9 (7019) · %0.4 · 12.6 | %52.6 · %45.0 / %30.5 / %24.5 (9049) · %0.6 · 11.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.5 / %1.3 / %98.1 (372) · %0.0 · 5.5 | %30.9 · %24.1 / %6.1 / %69.8 (510) · %0.0 · 24.7 | %73.4 · %61.0 / %7.2 / %31.8 (670) · %0.0 · 19.6 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.7 / %40.1 / %58.2 (916) · %0.0 · 18.1 | %19.1 · %15.5 / %33.2 / %51.3 (1031) · %0.0 · 17.3 | %58.2 · %51.3 / %25.8 / %22.9 (1314) · %0.0 · 13.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %47.4 · %37.5 / %0.0 / %62.5 (24) · %11.1 · 19.4 | %37.2 · %30.7 / %0.0 / %69.3 (605) · %15.1 · 18.3 | %93.6 · %90.5 / %0.0 / %9.5 (1130) · %13.6 · 5.7 |
| Darboğaz: Daire | %26.1 | %26.0 | %27.4 |
| Darboğaz: Üçgen | %23.3 | %24.3 | %22.0 |
| Darboğaz: Kare | %25.6 | %24.5 | %27.0 |
| Darboğaz: Artı | %25.0 | %25.2 | %23.8 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.7 | %47.7 | %44.9 |
| Skorun elektrikten gelen payı | %1.3 | %24.0 | %21.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.3 | %13.0 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.1; deste r² = 0.01; şans r² = 0.02; beceri ×2.49.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %4.9, Uyumcu ↔ ana bot aynı tohum r² 0.20):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.7 | %7.0 | 4.4 | 2.0 | 65/88/64/97 |
| Erken 11–25 | %100.0 | 81.7 | 19.4 | %11.6 | 7.3 | 4.6 | 59/80/58/98 |
| Orta 26–50 | %100.0 | 117.2 | 28.5 | %13.1 | 8.1 | 4.9 | 52/72/57/91 |
| Geç 51–80 | %99.1 | 152.8 | 37.5 | %13.9 | 9.2 | 4.8 | 41/63/55/92 |
| Uzun 81+ | %45.7 | 187.2 | 45.8 | %13.7 | 10.2 | 4.3 | 28/—/53/95 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %27.4 / Üçgen %22.0 / Kare %27.0 / Artı %23.8 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.49 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %52.6 (ham: tamam %45.0, düşen %30.5, sonda açık %24.5; 9049 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %73.4 (ham: tamam %61.0, düşen %7.2, sonda açık %31.8; 670 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %58.2 (ham: tamam %51.3, düşen %25.8, sonda açık %22.9; 1314 görev; ayrıca 325 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.6 (ham: tamam %90.5, düşen %0.0, sonda açık %9.5; 1130 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (23/5158) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.78 (125 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.36 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %41.3 (1685), Hat %63.1 (103) | ikisi de ≥ %35.0 | GEÇTİ |

## enerji-aktif

Enerji görevi için yeniden aktif Şimşek gerekir (kural sürümü 4).

Değişiklik: enerjiKosul=0. Bot başına 1000 oyun, tohum 1000–1999. Süre 14.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.9 (3.9) | 48.0 (13.7) | 55.4 (16.7) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 33 / 46 / 66 | 36 / 53 / 77 |
| Skor en düşük–en yüksek | 12–42 | 20–118 | 23–138 |
| Uzunluk ort. (%99 / en çok) | 45.4 (51 / 57) | 66.0 (102 / 128) | 77.0 (120 / 134) |
| Kusursuz oranı | %0.0 | %16.1 | %16.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.4 | 10.6 / 10.4 | 12.3 / 19.7 |
| 10 karoda doğan görev | 1.35 | 1.38 | 1.50 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %2.0 / %40.3 / %57.8 (4793) · %2.1 · 11.2 | %39.7 · %32.4 / %31.6 / %35.9 (6932) · %0.4 · 12.4 | %52.5 · %45.0 / %31.3 / %23.7 (8503) · %0.5 · 11.0 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.5 / %1.3 / %98.1 (372) · %0.0 · 5.5 | %30.0 · %23.8 / %6.0 / %70.2 (504) · %0.0 · 23.1 | %72.6 · %60.8 / %7.1 / %32.1 (632) · %0.0 · 19.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.1 · %0.1 / %40.3 / %59.6 (920) · %0.0 · 10.0 | %16.0 · %12.9 / %32.7 / %54.4 (1059) · %0.0 · 20.8 | %20.6 · %17.3 / %34.8 / %47.9 (1335) · %0.0 · 18.0 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %47.4 · %37.5 / %0.0 / %62.5 (24) · %11.1 · 19.4 | %36.9 · %30.8 / %0.0 / %69.2 (587) · %14.4 · 18.2 | %93.7 · %90.2 / %0.0 / %9.8 (1052) · %13.2 · 5.5 |
| Darboğaz: Daire | %26.5 | %26.0 | %27.9 |
| Darboğaz: Üçgen | %23.4 | %24.7 | %22.6 |
| Darboğaz: Kare | %25.6 | %24.7 | %25.8 |
| Darboğaz: Artı | %24.6 | %24.6 | %23.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %36.6 | %34.2 |
| Skorun elektrikten gelen payı | %0.8 | %16.9 | %15.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.3 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.1; deste r² = 0.02; şans r² = 0.02; beceri ×2.14.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.7, Uyumcu ↔ ana bot aynı tohum r² 0.21):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.7 | %7.0 | 4.2 | 1.9 | 65/88/27/97 |
| Erken 11–25 | %100.0 | 81.7 | 19.4 | %11.6 | 6.9 | 4.4 | 58/79/21/98 |
| Orta 26–50 | %100.0 | 117.0 | 28.4 | %13.1 | 7.4 | 4.6 | 51/69/18/91 |
| Geç 51–80 | %98.7 | 152.0 | 37.2 | %13.7 | 8.1 | 4.5 | 41/62/16/92 |
| Uzun 81+ | %37.1 | 184.2 | 45.0 | %13.5 | 8.7 | 4.1 | 26/—/—/95 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %27.9 / Üçgen %22.6 / Kare %25.8 / Artı %23.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.14 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %52.5 (ham: tamam %45.0, düşen %31.3, sonda açık %23.7; 8503 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %72.6 (ham: tamam %60.8, düşen %7.1, sonda açık %32.1; 632 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %20.6 (ham: tamam %17.3, düşen %34.8, sonda açık %47.9; 1335 görev; ayrıca 236 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | UYARI |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.7 (ham: tamam %90.2, düşen %0.0, sonda açık %9.8; 1052 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (21/4438) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.67 (120 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.36 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %40.7 (1449), Hat %62.2 (82) | ikisi de ≥ %35.0 | GEÇTİ |

## enerji-odul-3

Yumuşak Enerji kolaylaştığı için ödülü 3.

Değişiklik: enerjiOdul=3. Bot başına 1000 oyun, tohum 1000–1999. Süre 18.0 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.9 (3.9) | 48.0 (13.7) | 56.9 (16.6) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 33 / 46 / 66 | 37 / 55 / 79 |
| Skor en düşük–en yüksek | 12–42 | 20–118 | 23–135 |
| Uzunluk ort. (%99 / en çok) | 45.5 (51 / 57) | 66.0 (102 / 130) | 79.5 (121 / 155) |
| Kusursuz oranı | %0.0 | %16.1 | %16.1 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 10.6 / 10.4 | 12.8 / 21.7 |
| 10 karoda doğan görev | 1.34 | 1.38 | 1.51 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %2.0 / %40.3 / %57.7 (4803) · %2.1 · 11.3 | %39.7 · %32.4 / %31.6 / %36.0 (6991) · %0.4 · 12.5 | %52.8 · %45.0 / %30.4 / %24.6 (8942) · %0.5 · 11.2 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.5 / %1.3 / %98.1 (372) · %0.0 · 5.5 | %31.3 · %24.5 / %5.9 / %69.6 (510) · %0.0 · 23.5 | %73.7 · %61.9 / %7.1 / %31.0 (658) · %0.0 · 19.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.7 / %40.1 / %58.1 (915) · %0.0 · 18.1 | %19.1 · %15.6 / %32.9 / %51.6 (1022) · %0.0 · 17.1 | %57.5 · %50.5 / %25.9 / %23.7 (1315) · %0.0 · 13.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %47.4 · %37.5 / %0.0 / %62.5 (24) · %11.1 · 19.4 | %36.5 · %30.5 / %0.0 / %69.5 (597) · %14.3 · 18.3 | %93.7 · %90.3 / %0.0 / %9.7 (1111) · %13.7 · 5.7 |
| Darboğaz: Daire | %26.4 | %26.2 | %27.1 |
| Darboğaz: Üçgen | %23.6 | %24.3 | %23.0 |
| Darboğaz: Kare | %25.5 | %24.4 | %25.6 |
| Darboğaz: Artı | %24.5 | %25.1 | %24.2 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.1 | %36.6 | %34.1 |
| Skorun elektrikten gelen payı | %0.8 | %17.0 | %14.9 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.3 | %13.0 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.1; deste r² = 0.02; şans r² = 0.03; beceri ×2.20.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.0, Uyumcu ↔ ana bot aynı tohum r² 0.20):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.7 | %7.0 | 4.2 | 2.0 | 65/88/64/97 |
| Erken 11–25 | %100.0 | 81.7 | 19.4 | %11.6 | 6.9 | 4.5 | 59/80/57/98 |
| Orta 26–50 | %100.0 | 117.2 | 28.5 | %13.1 | 7.4 | 4.9 | 52/72/57/91 |
| Geç 51–80 | %99.1 | 152.7 | 37.4 | %13.9 | 8.0 | 4.7 | 41/63/52/92 |
| Uzun 81+ | %43.0 | 185.9 | 45.4 | %13.6 | 8.3 | 4.1 | 26/—/53/98 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %27.1 / Üçgen %23.0 / Kare %25.6 / Artı %24.2 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.20 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.03 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %52.8 (ham: tamam %45.0, düşen %30.4, sonda açık %24.6; 8942 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %73.7 (ham: tamam %61.9, düşen %7.1, sonda açık %31.0; 658 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %57.5 (ham: tamam %50.5, düşen %25.9, sonda açık %23.7; 1315 görev; ayrıca 313 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.7 (ham: tamam %90.3, düşen %0.0, sonda açık %9.7; 1111 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (20/5097) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.69 (121 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %41.1 (1621), Hat %63.0 (100) | ikisi de ≥ %35.0 | GEÇTİ |

## bayrak-odul-4

Bayrak ödülü yeniden genel ödül (4).

Değişiklik: bayrakOdul=4. Bot başına 1000 oyun, tohum 1000–1999. Süre 17.6 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.9 (3.9) | 48.7 (14.3) | 61.6 (19.7) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 33 / 46 / 67 | 39 / 59 / 90 |
| Skor en düşük–en yüksek | 12–45 | 20–124 | 23–144 |
| Uzunluk ort. (%99 / en çok) | 45.5 (53 / 61) | 66.9 (106 / 140) | 84.9 (143 / 170) |
| Kusursuz oranı | %0.0 | %16.2 | %16.4 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 10.8 / 11.1 | 13.9 / 25.9 |
| 10 karoda doğan görev | 1.34 | 1.37 | 1.50 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %2.0 / %40.3 / %57.7 (4804) · %2.1 · 11.3 | %39.7 · %32.5 / %31.7 / %35.8 (7050) · %0.4 · 12.5 | %52.3 · %45.0 / %30.6 / %24.4 (9466) · %0.5 · 11.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.5 / %1.3 / %98.1 (372) · %0.0 · 5.5 | %31.8 · %25.0 / %6.0 / %69.0 (513) · %0.0 · 23.9 | %72.4 · %61.5 / %7.9 / %30.6 (699) · %0.0 · 20.1 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.7 / %40.2 / %58.1 (916) · %0.0 · 18.1 | %19.1 · %15.6 / %33.0 / %51.4 (1030) · %0.0 · 17.3 | %59.4 · %52.5 / %26.0 / %21.5 (1380) · %0.0 · 13.7 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %47.4 · %37.5 / %0.0 / %62.5 (24) · %11.1 · 19.4 | %36.8 · %30.9 / %0.0 / %69.1 (599) · %14.1 · 19.0 | %93.6 · %91.3 / %0.0 / %8.7 (1163) · %13.5 · 5.8 |
| Darboğaz: Daire | %26.3 | %26.3 | %26.3 |
| Darboğaz: Üçgen | %23.7 | %24.2 | %22.5 |
| Darboğaz: Kare | %25.3 | %24.5 | %26.5 |
| Darboğaz: Artı | %24.7 | %25.0 | %24.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.1 | %36.5 | %33.5 |
| Skorun elektrikten gelen payı | %0.8 | %16.9 | %15.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.3 | %13.1 |
| Erken çöküş | %0.0 | %0.0 | %0.1 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.1; deste r² = 0.01; şans r² = 0.02; beceri ×2.38.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %5.9, Uyumcu ↔ ana bot aynı tohum r² 0.17):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.7 | %7.0 | 4.2 | 2.1 | 65/88/64/97 |
| Erken 11–25 | %100.0 | 81.7 | 19.4 | %11.6 | 6.9 | 4.9 | 59/81/57/98 |
| Orta 26–50 | %100.0 | 117.2 | 28.5 | %13.1 | 7.4 | 5.2 | 52/74/59/91 |
| Geç 51–80 | %99.1 | 153.2 | 37.6 | %13.9 | 8.0 | 5.1 | 42/63/57/91 |
| Uzun 81+ | %53.6 | 190.2 | 46.6 | %13.8 | 8.6 | 4.6 | 31/13/62/97 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %26.3 / Üçgen %22.5 / Kare %26.5 / Artı %24.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.38 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %52.3 (ham: tamam %45.0, düşen %30.6, sonda açık %24.4; 9466 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %72.4 (ham: tamam %61.5, düşen %7.9, sonda açık %30.6; 699 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %59.4 (ham: tamam %52.5, düşen %26.0, sonda açık %21.5; 1380 görev; ayrıca 334 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.6 (ham: tamam %91.3, düşen %0.0, sonda açık %8.7; 1163 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (22/5414) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.1 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.18 (143 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.36 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.32 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.1 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %42.3 (1873), Hat %63.3 (120) | ikisi de ≥ %35.0 | GEÇTİ |

## bayrak-odul-1

Değişiklik: bayrakOdul=1. Bot başına 1000 oyun, tohum 1000–1999. Süre 12.5 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.9 (3.9) | 48.0 (13.7) | 56.3 (16.2) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 33 / 46 / 66 | 37 / 54 / 79 |
| Skor en düşük–en yüksek | 12–41 | 20–118 | 23–129 |
| Uzunluk ort. (%99 / en çok) | 45.5 (50 / 57) | 66.0 (102 / 129) | 78.8 (119 / 147) |
| Kusursuz oranı | %0.0 | %16.1 | %16.0 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 10.6 / 10.4 | 12.6 / 21.2 |
| 10 karoda doğan görev | 1.34 | 1.38 | 1.51 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %2.0 / %40.3 / %57.7 (4803) · %2.1 · 11.3 | %39.8 · %32.5 / %31.6 / %35.9 (6996) · %0.4 · 12.5 | %52.7 · %45.1 / %30.4 / %24.5 (8850) · %0.5 · 11.2 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.5 / %1.3 / %98.1 (372) · %0.0 · 5.5 | %31.2 · %24.6 / %5.9 / %69.5 (508) · %0.0 · 23.5 | %73.5 · %61.5 / %7.2 / %31.3 (654) · %0.0 · 19.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.7 / %40.1 / %58.2 (916) · %0.0 · 18.1 | %19.0 · %15.5 / %33.0 / %51.4 (1017) · %0.0 · 16.8 | %58.2 · %50.8 / %25.3 / %23.9 (1305) · %0.0 · 13.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %47.4 · %37.5 / %0.0 / %62.5 (24) · %11.1 · 19.4 | %36.7 · %30.7 / %0.0 / %69.3 (597) · %14.2 · 18.5 | %92.6 · %89.1 / %0.0 / %10.9 (1099) · %13.6 · 5.7 |
| Darboğaz: Daire | %26.2 | %26.2 | %27.9 |
| Darboğaz: Üçgen | %23.6 | %24.3 | %21.6 |
| Darboğaz: Kare | %25.4 | %24.5 | %26.3 |
| Darboğaz: Artı | %24.7 | %25.0 | %24.2 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.1 | %36.6 | %34.2 |
| Skorun elektrikten gelen payı | %0.8 | %16.9 | %14.8 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.3 | %13.0 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.1; deste r² = 0.02; şans r² = 0.02; beceri ×2.17.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.2, Uyumcu ↔ ana bot aynı tohum r² 0.18):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.7 | %7.0 | 4.2 | 2.0 | 65/88/64/97 |
| Erken 11–25 | %100.0 | 81.7 | 19.4 | %11.6 | 6.9 | 4.5 | 59/80/57/98 |
| Orta 26–50 | %100.0 | 117.2 | 28.5 | %13.1 | 7.4 | 4.8 | 51/72/58/89 |
| Geç 51–80 | %99.1 | 152.6 | 37.4 | %13.9 | 8.1 | 4.7 | 41/61/53/91 |
| Uzun 81+ | %41.7 | 185.7 | 45.5 | %13.7 | 8.2 | 4.1 | 28/—/67/98 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %27.9 / Üçgen %21.6 / Kare %26.3 / Artı %24.2 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.17 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %52.7 (ham: tamam %45.1, düşen %30.4, sonda açık %24.5; 8850 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %73.5 (ham: tamam %61.5, düşen %7.2, sonda açık %31.3; 654 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %58.2 (ham: tamam %50.8, düşen %25.3, sonda açık %23.9; 1305 görev; ayrıca 311 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.6 (ham: tamam %89.1, düşen %0.0, sonda açık %10.9; 1099 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (21/5055) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.64 (119 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %41.0 (1584), Hat %60.8 (97) | ikisi de ≥ %35.0 | GEÇTİ |

## bayrak-odul-2-olasilik-50

Bayrak daha sık ama ucuz.

Değişiklik: bayrak=50. Bot başına 1000 oyun, tohum 1000–1999. Süre 11.0 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.9 (3.9) | 48.4 (14.0) | 59.0 (18.2) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 33 / 46 / 66 | 38 / 56 / 84 |
| Skor en düşük–en yüksek | 12–42 | 20–118 | 23–140 |
| Uzunluk ort. (%99 / en çok) | 45.5 (51 / 57) | 66.5 (103 / 140) | 82.5 (136 / 157) |
| Kusursuz oranı | %0.0 | %16.1 | %15.4 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 10.7 / 10.7 | 12.7 / 24.8 |
| 10 karoda doğan görev | 1.35 | 1.43 | 1.63 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %2.0 / %40.3 / %57.7 (4799) · %2.1 · 11.3 | %39.8 · %32.6 / %31.7 / %35.7 (6806) · %0.5 · 12.5 | %52.2 · %44.7 / %31.3 / %24.0 (9135) · %0.6 · 11.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.5 / %1.3 / %98.1 (373) · %0.0 · 5.5 | %31.4 · %25.1 / %5.7 / %69.3 (495) · %0.0 · 23.8 | %75.5 · %61.2 / %6.6 / %32.2 (686) · %0.0 · 20.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.7 / %40.2 / %58.0 (915) · %0.0 · 18.1 | %19.3 · %15.7 / %33.3 / %51.0 (1004) · %0.0 · 17.2 | %57.0 · %50.1 / %28.4 / %21.5 (1360) · %0.0 · 13.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %41.7 · %34.9 / %0.0 / %65.1 (43) · %6.7 · 19.9 | %38.2 · %32.0 / %0.0 / %68.0 (1165) · %12.6 · 20.2 | %93.3 · %89.5 / %0.0 / %10.5 (2273) · %14.1 · 5.6 |
| Darboğaz: Daire | %26.4 | %26.6 | %28.3 |
| Darboğaz: Üçgen | %23.6 | %24.0 | %23.7 |
| Darboğaz: Kare | %25.3 | %24.4 | %24.0 |
| Darboğaz: Artı | %24.7 | %24.9 | %24.0 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.1 | %36.5 | %32.8 |
| Skorun elektrikten gelen payı | %0.8 | %17.0 | %14.5 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.3 | %13.1 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.1; deste r² = 0.01; şans r² = 0.01; beceri ×2.28.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.7, Uyumcu ↔ ana bot aynı tohum r² 0.19):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.7 | %7.0 | 4.2 | 2.1 | 64/91/63/98 |
| Erken 11–25 | %100.0 | 81.7 | 19.4 | %11.6 | 6.9 | 4.8 | 57/79/53/97 |
| Orta 26–50 | %100.0 | 117.1 | 28.4 | %13.1 | 7.4 | 5.1 | 51/76/57/92 |
| Geç 51–80 | %99.1 | 152.9 | 37.5 | %14.0 | 7.9 | 4.9 | 43/65/57/91 |
| Uzun 81+ | %48.8 | 189.1 | 46.3 | %13.6 | 8.4 | 4.6 | 32/—/48/94 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %28.3 / Üçgen %23.7 / Kare %24.0 / Artı %24.0 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.28 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.01 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %52.2 (ham: tamam %44.7, düşen %31.3, sonda açık %24.0; 9135 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %75.5 (ham: tamam %61.2, düşen %6.6, sonda açık %32.2; 686 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %57.0 (ham: tamam %50.1, düşen %28.4, sonda açık %21.5; 1360 görev; ayrıca 290 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.3 (ham: tamam %89.5, düşen %0.0, sonda açık %10.5; 2273 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (26/5183) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×3.02 (136 karo) | ≤ ×3.00 | UYARI |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.36 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.31 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.1 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %43.2 (1688), Hat %65.3 (101) | ikisi de ≥ %35.0 | GEÇTİ |

## odul-azalma-30

Görev ödülü her 30 konan karoda 1 azalır (en az 2).

Değişiklik: odulAzalmaAdim=30. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.4 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.9 (3.9) | 46.0 (11.8) | 51.9 (12.9) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 32 / 44 / 61 | 36 / 51 / 68 |
| Skor en düşük–en yüksek | 12–41 | 20–99 | 23–114 |
| Uzunluk ort. (%99 / en çok) | 45.4 (51 / 57) | 63.6 (89 / 108) | 73.5 (103 / 114) |
| Kusursuz oranı | %0.0 | %15.6 | %15.6 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.4 | 10.0 / 8.7 | 11.5 / 17.0 |
| 10 karoda doğan görev | 1.34 | 1.39 | 1.53 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %2.0 / %40.3 / %57.7 (4801) · %2.1 · 11.3 | %39.8 · %32.4 / %31.6 / %36.0 (6788) · %0.5 · 12.1 | %53.5 · %45.2 / %30.0 / %24.8 (8351) · %0.5 · 10.8 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.5 / %1.3 / %98.1 (372) · %0.0 · 5.5 | %29.7 · %23.7 / %5.9 / %70.4 (490) · %0.0 · 22.2 | %73.9 · %61.4 / %6.2 / %32.3 (609) · %0.0 · 18.8 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.8 / %40.0 / %58.2 (914) · %0.0 · 18.1 | %19.0 · %15.5 / %33.2 / %51.3 (994) · %0.0 · 16.5 | %56.5 · %49.1 / %25.6 / %25.3 (1253) · %0.0 · 12.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %50.0 · %37.5 / %0.0 / %62.5 (24) · %11.1 · 19.4 | %36.6 · %29.5 / %0.0 / %70.5 (584) · %14.0 · 18.1 | %94.1 · %88.5 / %0.0 / %11.5 (1043) · %13.8 · 5.3 |
| Darboğaz: Daire | %26.4 | %27.4 | %27.8 |
| Darboğaz: Üçgen | %23.6 | %24.4 | %21.6 |
| Darboğaz: Kare | %25.6 | %24.2 | %24.6 |
| Darboğaz: Artı | %24.4 | %24.0 | %26.0 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.2 | %37.0 | %34.4 |
| Skorun elektrikten gelen payı | %0.8 | %16.8 | %14.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.2 | %12.9 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.1; deste r² = 0.03; şans r² = 0.04; beceri ×2.01.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %1.7, Uyumcu ↔ ana bot aynı tohum r² 0.27):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.7 | %7.0 | 4.2 | 2.0 | 65/88/64/97 |
| Erken 11–25 | %100.0 | 81.7 | 19.4 | %11.6 | 6.9 | 4.6 | 59/77/56/98 |
| Orta 26–50 | %100.0 | 117.2 | 28.5 | %13.1 | 7.4 | 4.3 | 51/69/55/90 |
| Geç 51–80 | %99.1 | 151.7 | 37.2 | %13.9 | 8.1 | 3.8 | 41/63/52/95 |
| Uzun 81+ | %27.1 | 180.3 | 44.1 | %13.3 | 8.5 | 3.1 | 14/—/—/— |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %27.8 / Üçgen %21.6 / Kare %24.6 / Artı %26.0 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.01 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %53.5 (ham: tamam %45.2, düşen %30.0, sonda açık %24.8; 8351 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %73.9 (ham: tamam %61.4, düşen %6.2, sonda açık %32.3; 609 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %56.5 (ham: tamam %49.1, düşen %25.6, sonda açık %25.3; 1253 görev; ayrıca 287 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %94.1 (ham: tamam %88.5, düşen %0.0, sonda açık %11.5; 1043 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (17/4765) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.29 (103 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.39 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.25 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %12.9 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %40.6 (1261), Hat %63.2 (68) | ikisi de ≥ %35.0 | GEÇTİ |

## egri-hat-sabit

Hat görevi tabanı oyun boyunca 2 kalır.

Değişiklik: hatGorevAdim=100000. Bot başına 1000 oyun, tohum 1000–1999. Süre 9.5 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.9 (3.9) | 48.2 (13.9) | 58.0 (17.3) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 33 / 46 / 66 | 38 / 55 / 83 |
| Skor en düşük–en yüksek | 12–42 | 20–118 | 23–135 |
| Uzunluk ort. (%99 / en çok) | 45.5 (51 / 57) | 66.3 (102 / 131) | 80.8 (125 / 156) |
| Kusursuz oranı | %0.0 | %16.1 | %16.2 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 10.7 / 10.6 | 13.1 / 22.8 |
| 10 karoda doğan görev | 1.34 | 1.38 | 1.51 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %2.0 / %40.3 / %57.7 (4804) · %2.1 · 11.3 | %39.7 · %32.4 / %31.6 / %36.0 (7013) · %0.4 · 12.5 | %52.6 · %45.1 / %30.6 / %24.3 (9066) · %0.5 · 11.3 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.5 / %1.3 / %98.1 (372) · %0.0 · 5.5 | %31.2 · %24.5 / %5.9 / %69.7 (511) · %0.0 · 23.5 | %74.0 · %62.0 / %7.2 / %30.8 (671) · %0.0 · 19.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.7 / %40.1 / %58.2 (916) · %0.0 · 18.1 | %19.0 · %15.5 / %33.0 / %51.4 (1023) · %0.0 · 17.1 | %57.9 · %51.0 / %25.9 / %23.1 (1325) · %0.0 · 13.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %47.4 · %37.5 / %0.0 / %62.5 (24) · %11.1 · 19.4 | %36.9 · %30.8 / %0.0 / %69.2 (597) · %14.1 · 18.6 | %93.6 · %90.5 / %0.0 / %9.5 (1132) · %13.5 · 5.7 |
| Darboğaz: Daire | %26.4 | %26.3 | %26.7 |
| Darboğaz: Üçgen | %23.6 | %24.3 | %22.9 |
| Darboğaz: Kare | %25.4 | %24.5 | %26.1 |
| Darboğaz: Artı | %24.6 | %24.9 | %24.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.1 | %36.6 | %34.1 |
| Skorun elektrikten gelen payı | %0.8 | %16.9 | %14.9 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.3 | %13.0 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.1; deste r² = 0.02; şans r² = 0.02; beceri ×2.24.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.0, Uyumcu ↔ ana bot aynı tohum r² 0.20):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.7 | %7.0 | 4.2 | 2.0 | 65/88/64/97 |
| Erken 11–25 | %100.0 | 81.7 | 19.4 | %11.6 | 6.9 | 4.6 | 59/80/57/98 |
| Orta 26–50 | %100.0 | 117.2 | 28.5 | %13.1 | 7.4 | 4.9 | 52/72/57/91 |
| Geç 51–80 | %99.1 | 152.9 | 37.5 | %13.9 | 8.0 | 4.8 | 41/63/54/91 |
| Uzun 81+ | %46.0 | 187.2 | 45.8 | %13.7 | 8.4 | 4.3 | 29/—/51/97 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %26.7 / Üçgen %22.9 / Kare %26.1 / Artı %24.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.24 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %52.6 (ham: tamam %45.1, düşen %30.6, sonda açık %24.3; 9066 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %74.0 (ham: tamam %62.0, düşen %7.2, sonda açık %30.8; 671 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %57.9 (ham: tamam %51.0, düşen %25.9, sonda açık %23.1; 1325 görev; ayrıca 321 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.6 (ham: tamam %90.5, düşen %0.0, sonda açık %9.5; 1132 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (21/5179) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.78 (125 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %41.1 (1699), Hat %63.1 (103) | ikisi de ≥ %35.0 | GEÇTİ |

## egri-hat-taban-1

Hat görevi tabanı 1 (açılışta fazla kolay olduğu görülmüştü).

Değişiklik: hatGorevTaban=1. Bot başına 1000 oyun, tohum 1000–1999. Süre 9.5 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 26.0 (3.9) | 49.0 (14.0) | 59.2 (17.7) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 34 / 46 / 68 | 39 / 57 / 84 |
| Skor en düşük–en yüksek | 12–42 | 20–115 | 23–135 |
| Uzunluk ort. (%99 / en çok) | 45.7 (52 / 57) | 67.4 (104 / 131) | 82.4 (127 / 148) |
| Kusursuz oranı | %0.0 | %16.3 | %16.4 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 10.9 / 11.4 | 13.5 / 23.9 |
| 10 karoda doğan görev | 1.35 | 1.39 | 1.52 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %2.0 / %40.3 / %57.8 (4827) · %2.1 · 11.3 | %39.6 · %32.5 / %31.5 / %36.1 (7148) · %0.4 · 12.5 | %52.1 · %44.8 / %30.8 / %24.3 (9313) · %0.5 · 11.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %18.2 · %12.0 / %0.5 / %87.5 (375) · %0.0 · 9.3 | %64.4 · %53.1 / %2.9 / %44.1 (522) · %0.0 · 16.2 | %92.3 · %80.4 / %3.1 / %16.4 (700) · %0.0 · 9.6 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.7 / %40.0 / %58.3 (920) · %0.0 · 18.1 | %19.0 · %15.5 / %33.2 / %51.3 (1042) · %0.0 · 17.1 | %58.3 · %51.8 / %26.2 / %21.9 (1358) · %0.0 · 13.0 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %42.3 · %33.3 / %0.0 / %66.7 (33) · %27.3 · 15.9 | %36.0 · %29.7 / %0.0 / %70.3 (650) · %15.5 · 18.3 | %92.2 · %89.5 / %0.0 / %10.5 (1183) · %13.6 · 5.8 |
| Darboğaz: Daire | %27.1 | %26.5 | %28.2 |
| Darboğaz: Üçgen | %23.0 | %24.3 | %22.5 |
| Darboğaz: Kare | %25.1 | %23.9 | %25.8 |
| Darboğaz: Artı | %24.8 | %25.2 | %23.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.1 | %36.7 | %33.9 |
| Skorun elektrikten gelen payı | %0.8 | %16.9 | %14.9 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.4 | %13.2 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.1; deste r² = 0.01; şans r² = 0.02; beceri ×2.27.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %4.5, Uyumcu ↔ ana bot aynı tohum r² 0.19):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.2 | 10.7 | %7.0 | 4.2 | 2.2 | 65/98/64/98 |
| Erken 11–25 | %100.0 | 81.7 | 19.4 | %11.6 | 6.9 | 4.7 | 59/97/56/96 |
| Orta 26–50 | %100.0 | 117.1 | 28.5 | %13.2 | 7.4 | 5.1 | 52/93/58/90 |
| Geç 51–80 | %99.3 | 152.8 | 37.6 | %14.2 | 7.9 | 4.9 | 41/89/57/90 |
| Uzun 81+ | %49.7 | 187.9 | 46.0 | %13.7 | 8.7 | 4.3 | 29/50/54/95 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %28.2 / Üçgen %22.5 / Kare %25.8 / Artı %23.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.27 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %52.1 (ham: tamam %44.8, düşen %30.8, sonda açık %24.3; 9313 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %92.3 (ham: tamam %80.4, düşen %3.1, sonda açık %16.4; 700 görev) | %30.0–%85.0 | UYARI |
| D4.3 Enerji görevi başarısı (Planlayici) | %58.3 (ham: tamam %51.8, düşen %26.2, sonda açık %21.9; 1358 görev; ayrıca 319 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.2 (ham: tamam %89.5, düşen %0.0, sonda açık %10.5; 1183 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (20/5441) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.82 (127 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.2 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %40.8 (1792), Hat %89.3 (131) | ikisi de ≥ %35.0 | GEÇTİ |

## egri-buyutme-adim-25

Büyütme tabanı her 25 karoda +1 (kural sürümü 5).

Değişiklik: buyutmeAdim=25. Bot başına 1000 oyun, tohum 1000–1999. Süre 8.9 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.9 (3.9) | 47.7 (13.5) | 57.1 (16.5) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 33 / 45 / 66 | 37 / 55 / 80 |
| Skor en düşük–en yüksek | 12–42 | 20–109 | 23–122 |
| Uzunluk ort. (%99 / en çok) | 45.5 (51 / 57) | 65.7 (99 / 131) | 79.8 (129 / 146) |
| Kusursuz oranı | %0.0 | %16.0 | %16.2 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 10.5 / 10.2 | 12.9 / 21.9 |
| 10 karoda doğan görev | 1.34 | 1.37 | 1.50 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %1.9 / %40.3 / %57.8 (4802) · %2.2 · 11.5 | %38.5 · %31.3 / %31.8 / %36.9 (6943) · %0.4 · 12.9 | %51.5 · %43.9 / %30.7 / %25.5 (8921) · %0.4 · 11.7 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.5 / %1.3 / %98.1 (372) · %0.0 · 5.5 | %31.2 · %24.5 / %5.9 / %69.6 (507) · %0.0 · 23.2 | %73.1 · %61.5 / %7.5 / %31.0 (655) · %0.0 · 19.4 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.7 / %40.1 / %58.2 (916) · %0.0 · 18.1 | %19.0 · %15.6 / %33.0 / %51.4 (1012) · %0.0 · 16.8 | %57.6 · %51.1 / %26.1 / %22.7 (1308) · %0.0 · 13.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %47.4 · %37.5 / %0.0 / %62.5 (24) · %11.1 · 19.4 | %37.0 · %31.3 / %0.0 / %68.7 (566) · %13.6 · 19.1 | %92.8 · %89.5 / %0.0 / %10.5 (1087) · %13.6 · 5.5 |
| Darboğaz: Daire | %26.3 | %26.4 | %27.5 |
| Darboğaz: Üçgen | %23.6 | %24.2 | %23.2 |
| Darboğaz: Kare | %25.5 | %24.6 | %25.6 |
| Darboğaz: Artı | %24.6 | %24.9 | %23.7 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.1 | %36.7 | %34.2 |
| Skorun elektrikten gelen payı | %0.8 | %16.9 | %15.0 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.3 | %13.0 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.1; deste r² = 0.01; şans r² = 0.02; beceri ×2.20.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %3.0, Uyumcu ↔ ana bot aynı tohum r² 0.19):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.7 | %7.0 | 4.2 | 2.0 | 65/88/64/96 |
| Erken 11–25 | %100.0 | 81.7 | 19.4 | %11.6 | 6.9 | 4.6 | 59/80/56/98 |
| Orta 26–50 | %100.0 | 117.2 | 28.5 | %13.1 | 7.4 | 4.8 | 50/72/58/91 |
| Geç 51–80 | %99.1 | 152.8 | 37.5 | %14.0 | 8.1 | 4.8 | 38/61/54/91 |
| Uzun 81+ | %43.0 | 187.3 | 45.9 | %13.7 | 8.2 | 4.2 | 25/—/46/89 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %27.5 / Üçgen %23.2 / Kare %25.6 / Artı %23.7 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.20 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %51.5 (ham: tamam %43.9, düşen %30.7, sonda açık %25.5; 8921 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %73.1 (ham: tamam %61.5, düşen %7.5, sonda açık %31.0; 655 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %57.6 (ham: tamam %51.1, düşen %26.1, sonda açık %22.7; 1308 görev; ayrıca 316 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %92.8 (ham: tamam %89.5, düşen %0.0, sonda açık %10.5; 1087 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.3 (16/4987) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.87 (129 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.36 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %38.5 (1582), Hat %60.8 (97) | ikisi de ≥ %35.0 | GEÇTİ |

## egri-buyutme-adim-60

Değişiklik: buyutmeAdim=60. Bot başına 1000 oyun, tohum 1000–1999. Süre 9.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.9 (3.9) | 48.5 (14.1) | 59.0 (17.9) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 33 / 46 / 67 | 39 / 56 / 84 |
| Skor en düşük–en yüksek | 12–42 | 20–118 | 23–129 |
| Uzunluk ort. (%99 / en çok) | 45.5 (51 / 57) | 66.6 (105 / 131) | 82.0 (131 / 149) |
| Kusursuz oranı | %0.0 | %16.1 | %16.2 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 10.8 / 10.8 | 13.3 / 23.7 |
| 10 karoda doğan görev | 1.34 | 1.38 | 1.52 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %2.0 / %40.3 / %57.7 (4804) · %2.1 · 11.3 | %40.3 · %33.1 / %31.5 / %35.4 (7037) · %0.6 · 12.3 | %54.1 · %46.5 / %29.9 / %23.6 (9209) · %0.7 · 11.1 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.5 / %1.3 / %98.1 (372) · %0.0 · 5.5 | %31.3 · %24.6 / %5.8 / %69.6 (513) · %0.0 · 23.7 | %73.5 · %61.2 / %7.8 / %31.0 (683) · %0.0 · 19.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.7 / %40.1 / %58.2 (916) · %0.0 · 18.1 | %19.1 · %15.6 / %33.0 / %51.4 (1025) · %0.0 · 17.0 | %57.6 · %50.8 / %26.4 / %22.8 (1365) · %0.0 · 13.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %47.4 · %37.5 / %0.0 / %62.5 (24) · %11.1 · 19.4 | %36.8 · %30.7 / %0.0 / %69.3 (615) · %13.8 · 18.6 | %94.0 · %90.7 / %0.0 / %9.3 (1188) · %13.7 · 5.6 |
| Darboğaz: Daire | %26.4 | %26.6 | %27.3 |
| Darboğaz: Üçgen | %23.6 | %24.2 | %22.8 |
| Darboğaz: Kare | %25.4 | %24.2 | %25.7 |
| Darboğaz: Artı | %24.6 | %25.0 | %24.2 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.1 | %36.6 | %33.8 |
| Skorun elektrikten gelen payı | %0.8 | %17.0 | %15.0 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.3 | %13.1 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.1; deste r² = 0.01; şans r² = 0.02; beceri ×2.28.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %4.0, Uyumcu ↔ ana bot aynı tohum r² 0.18):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.7 | %7.0 | 4.2 | 2.0 | 65/88/64/97 |
| Erken 11–25 | %100.0 | 81.7 | 19.4 | %11.6 | 6.9 | 4.6 | 59/81/57/98 |
| Orta 26–50 | %100.0 | 117.2 | 28.5 | %13.1 | 7.4 | 5.0 | 54/73/57/91 |
| Geç 51–80 | %99.2 | 152.9 | 37.5 | %14.0 | 8.0 | 5.0 | 45/61/53/92 |
| Uzun 81+ | %47.7 | 188.3 | 46.1 | %13.9 | 8.4 | 4.5 | 36/—/53/100 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %27.3 / Üçgen %22.8 / Kare %25.7 / Artı %24.2 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.28 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %54.1 (ham: tamam %46.5, düşen %29.9, sonda açık %23.6; 9209 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %73.5 (ham: tamam %61.2, düşen %7.8, sonda açık %31.0; 683 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %57.6 (ham: tamam %50.8, düşen %26.4, sonda açık %22.8; 1365 görev; ayrıca 314 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %94.0 (ham: tamam %90.7, düşen %0.0, sonda açık %9.3; 1188 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (30/5393) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.91 (131 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.37 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.30 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.1 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %44.8 (1757), Hat %60.9 (110) | ikisi de ≥ %35.0 | GEÇTİ |

## egri-buyutme-sabit

Büyütme tabanı oyun boyunca 4 kalır.

Değişiklik: buyutmeAdim=100000. Bot başına 1000 oyun, tohum 1000–1999. Süre 9.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 25.9 (3.9) | 48.7 (14.3) | 59.7 (19.0) |
| Skor %10 / ortanca / %90 | 21 / 26 / 31 | 33 / 46 / 67 | 39 / 57 / 86 |
| Skor en düşük–en yüksek | 12–42 | 20–118 | 23–148 |
| Uzunluk ort. (%99 / en çok) | 45.5 (51 / 57) | 66.8 (106 / 140) | 82.6 (131 / 184) |
| Kusursuz oranı | %0.0 | %16.2 | %16.2 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 10.8 / 11.0 | 13.4 / 24.2 |
| 10 karoda doğan görev | 1.34 | 1.38 | 1.52 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %2.0 / %40.3 / %57.7 (4804) · %2.1 · 11.3 | %40.7 · %33.5 / %31.5 / %35.0 (7053) · %0.6 · 12.3 | %54.6 · %47.0 / %29.9 / %23.1 (9318) · %0.9 · 10.8 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.8 · %0.5 / %1.3 / %98.1 (372) · %0.0 · 5.5 | %31.3 · %24.5 / %5.8 / %69.6 (514) · %0.0 · 23.7 | %73.1 · %60.6 / %8.1 / %31.3 (690) · %0.0 · 19.8 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.3 · %1.7 / %40.1 / %58.2 (916) · %0.0 · 18.1 | %19.1 · %15.5 / %32.8 / %51.7 (1030) · %0.0 · 17.0 | %57.9 · %50.9 / %26.3 / %22.8 (1376) · %0.0 · 13.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %47.4 · %37.5 / %0.0 / %62.5 (24) · %11.1 · 19.4 | %36.5 · %30.4 / %0.0 / %69.6 (626) · %13.7 · 18.5 | %93.8 · %90.3 / %0.0 / %9.7 (1212) · %14.2 · 5.6 |
| Darboğaz: Daire | %26.4 | %26.8 | %27.6 |
| Darboğaz: Üçgen | %23.6 | %24.4 | %22.3 |
| Darboğaz: Kare | %25.4 | %24.0 | %26.1 |
| Darboğaz: Artı | %24.6 | %24.8 | %24.0 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %27.1 | %36.5 | %33.7 |
| Skorun elektrikten gelen payı | %0.8 | %17.0 | %15.2 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %13.5 | %13.3 | %13.1 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %32.1; deste r² = 0.01; şans r² = 0.02; beceri ×2.30.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %4.8, Uyumcu ↔ ana bot aynı tohum r² 0.18):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.1 | 10.7 | %7.0 | 4.2 | 2.0 | 65/88/64/97 |
| Erken 11–25 | %100.0 | 81.7 | 19.4 | %11.6 | 6.9 | 4.6 | 59/81/57/98 |
| Orta 26–50 | %100.0 | 117.2 | 28.5 | %13.1 | 7.4 | 5.0 | 54/73/57/91 |
| Geç 51–80 | %99.2 | 153.0 | 37.5 | %14.0 | 8.0 | 5.0 | 47/59/53/92 |
| Uzun 81+ | %48.9 | 189.1 | 46.3 | %13.9 | 8.7 | 4.7 | 40/—/59/99 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %27.6 / Üçgen %22.3 / Kare %26.1 / Artı %24.0 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.30 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %54.6 (ham: tamam %47.0, düşen %29.9, sonda açık %23.1; 9318 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %73.1 (ham: tamam %60.6, düşen %8.1, sonda açık %31.3; 690 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %57.9 (ham: tamam %50.9, düşen %26.3, sonda açık %22.8; 1376 görev; ayrıca 325 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %93.8 (ham: tamam %90.3, düşen %0.0, sonda açık %9.7; 1212 görev) | %30.0–%85.0 | UYARI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (39/5502) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×2.91 (131 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.38 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.32 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %13.1 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %47.0 (1796), Hat %59.3 (113) | ikisi de ≥ %35.0 | GEÇTİ |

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
