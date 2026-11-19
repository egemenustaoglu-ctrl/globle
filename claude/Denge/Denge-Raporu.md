# Denge laboratuvarı raporu

Tarih: 2026-11-19. Senaryo dosyası: `claude/Denge/Senaryolar.ini`. 12 senaryo, 18000 bot oyunu, 1259 sn. Kural sürümü 8.

Ana bot: Planlayıcı (görev ve kusursuzu önceden gören iyi oyuncu); Rastgele alt sınır, Uyumcu orta. Bütün botlar ve senaryolar aynı tohumlarla oynar (eşli karşılaştırma). Denetimlerin eşikleri `BalanceTargets` içinde; tanımlar raporun sonunda.

## Özet

| Senaryo | Değişiklik | Skor (ana) | Δ taban | Rastgele | Beceri × | Şans r² | Uzunluk | Gezegen kaplandı | Görev başarısı B/H/E/Bay | Darboğaz en az–en çok | Geçti/Uyarı/Kaldı |
|---|---|---|---|---|---|---|---|---|---|---|---|
| taban | — | 77.0 | — | 36.0 | 2.14 | 0.05 | 90.6 | %33.8 | 42/60/45/98 | %23.1–%27.0 | 11/2/2 |
| deste-50 | deste=50 | 63.3 | -13.7 | 29.3 | 2.16 | 0.04 | 82.2 | %13.2 | 44/62/47/97 | %23.3–%26.2 | 11/3/1 |
| deste-70 | deste=70 | 85.5 | +8.5 | 42.5 | 2.01 | 0.05 | 93.4 | %52.6 | 40/58/45/99 | %23.9–%26.5 | 11/2/2 |
| gezegen-bonus-yok | gezegenBonus=100 | 65.4 | -11.6 | 36.0 | 1.82 | 0.16 | 90.6 | %33.8 | 42/60/45/98 | %23.1–%27.0 | 11/2/2 |
| gezegen-bonus-200 | gezegenBonus=200 | 88.7 | +11.7 | 36.0 | 2.47 | 0.02 | 90.6 | %33.8 | 42/60/45/98 | %23.1–%27.0 | 10/3/2 |
| gezegen-216 | deste=140, gezegen=3 | 202.1 | +125.1 | 88.0 | 2.30 | 0.01 | 212.1 | %40.0 | 40/56/55/100 | %24.3–%25.8 | 12/1/2 |
| gezegen-384 | deste=240, gezegen=4 | 381.1 | +304.0 | 154.1 | 2.47 | 0.01 | 378.9 | %34.8 | 38/51/59/100 | %23.4–%27.5 | 12/1/2 |
| hat-yok | tipAgirlik=0,21,21,21,21,10,0 | 108.6 | +31.5 | 38.5 | 2.82 | 0.08 | 93.9 | %84.2 | 46/—/52/100 | %22.5–%27.0 | 13/0/1 |
| gorev-15 | gorevOlasilik=15 | 71.6 | -5.4 | 35.8 | 2.00 | 0.04 | 88.6 | %23.0 | 43/61/49/99 | %23.6–%26.1 | 11/2/2 |
| gorev-25 | gorevOlasilik=25 | 81.2 | +4.2 | 36.0 | 2.25 | 0.04 | 92.1 | %43.8 | 40/59/45/99 | %22.0–%27.5 | 11/2/2 |
| odul-3 | gorevOdul=3 | 71.2 | -5.8 | 35.8 | 1.99 | 0.05 | 88.6 | %21.6 | 43/60/46/98 | %23.9–%27.0 | 11/3/1 |
| odul-5 | gorevOdul=5 | 81.3 | +4.3 | 36.0 | 2.26 | 0.05 | 91.8 | %43.4 | 41/59/45/99 | %23.3–%27.6 | 11/2/2 |

## taban

Bugünkü ayarlar (kural sürümü 8, 96 hücrelik gezegen, deste 60, gezegen bonusu ×1,5, delik kuralı): Paket G (deste dengesi %50, deste dengesi %50, ödül 4, bayrak %25) + kural paketi 1 (yumuşak Enerji, bayrak ödülü 2) + eğri paketi (büyütme tabanı 4, +1/40; hat görevi tabanı 2, +1/80); görev %20 (×0,85), enerji %200.

Değişiklik: —. Bot başına 500 oyun, tohum 1000–1499. Süre 52.3 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 36.0 (4.2) | 69.4 (20.9) | 77.0 (22.3) |
| Skor %10 / ortanca / %90 | 31 / 36 / 42 | 50 / 63 / 102 | 54 / 70 / 111 |
| Skor en düşük–en yüksek | 25–49 | 32–142 | 40–145 |
| Uzunluk ort. (%99 / en çok) | 60.7 (68 / 72) | 86.2 (95 / 95) | 90.6 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 34.3 | %16.2 · 8.8 | %33.8 · 4.4 |
| Kusursuz oranı | %0.0 | %16.6 | %14.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 14.4 / 14.6 | 13.5 / 23.8 |
| 10 karoda doğan görev | 1.30 | 1.43 | 1.57 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %2.2 / %56.5 / %41.3 (3055) · %0.0 · 15.3 | %33.3 · %31.3 / %57.9 / %10.8 (4657) · %0.7 · 12.9 | %41.5 · %40.0 / %53.5 / %6.6 (5253) · %0.9 · 10.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.8 · %2.1 / %13.2 / %84.6 (234) · %0.0 · 19.6 | %29.9 · %25.4 / %38.1 / %36.5 (378) · %0.0 · 28.1 | %59.7 · %54.6 / %33.3 / %12.2 (427) · %0.0 · 19.2 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.1 · %1.7 / %55.4 / %42.8 (635) · %0.0 · 13.6 | %17.3 · %16.1 / %65.5 / %18.4 (727) · %0.0 · 20.3 | %44.9 · %43.3 / %50.7 / %6.1 (823) · %0.0 · 12.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %33.3 · %30.0 / %0.0 / %70.0 (20) · %66.7 · 9.0 | %87.7 · %82.9 / %0.0 / %17.1 (387) · %13.1 · 22.6 | %98.1 · %96.6 / %0.0 / %3.4 (594) · %16.0 · 5.9 |
| Darboğaz: Daire | %26.3 | %25.4 | %24.8 |
| Darboğaz: Üçgen | %21.1 | %26.8 | %23.1 |
| Darboğaz: Kare | %26.2 | %21.2 | %25.1 |
| Darboğaz: Artı | %26.4 | %26.6 | %27.0 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %22.7 | %34.3 | %31.9 |
| Skorun elektrikten gelen payı | %0.9 | %21.8 | %25.0 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %1.75 / 1.33 | %3.20 / 2.68 |
| Hiçbir dönüşte konamayan sınır hücresi | %16.4 | %17.3 | %17.4 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %26.0; deste r² = 0.05; şans r² = 0.05; beceri ×2.14.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %0.2, Uyumcu ↔ ana bot aynı tohum r² 0.14):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 46.7 | 10.5 | %6.7 | 4.3 | 2.1 | 63/89/59/100 |
| Erken 11–25 | %100.0 | 71.6 | 17.2 | %12.1 | 6.8 | 4.5 | 53/80/50/100 |
| Orta 26–50 | %100.0 | 83.8 | 20.9 | %15.2 | 7.4 | 4.7 | 47/64/55/98 |
| Geç 51–80 | %100.0 | 72.6 | 19.2 | %19.9 | 8.1 | 4.4 | 32/50/36/96 |
| Uzun 81+ | %92.6 | 21.4 | 7.5 | %38.5 | 14.5 | 2.6 | 6/3/10/100 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.8 / Üçgen %23.1 / Kare %25.1 / Artı %27.0 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.14 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %41.5 (ham: tamam %40.0, düşen %53.5, sonda açık %6.6; 5253 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %59.7 (ham: tamam %54.6, düşen %33.3, sonda açık %12.2; 427 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %44.9 (ham: tamam %43.3, düşen %50.7, sonda açık %6.1; 823 görev; ayrıca 152 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %98.1 (ham: tamam %96.6, düşen %0.0, sonda açık %3.4; 594 görev) | %30.0–%85.0 | KALDI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (19/2688) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %3.20 | ≤ %0.5 | KALDI |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.58 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.44 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %17.4 | ≤ %15.0 | UYARI |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %31.9 (1557), Hat %49.6 (125) | ikisi de ≥ %35.0 | UYARI |

## deste-50

Değişiklik: deste=50. Bot başına 500 oyun, tohum 1000–1499. Süre 46.2 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 29.3 (4.0) | 54.8 (16.4) | 63.3 (20.5) |
| Skor %10 / ortanca / %90 | 24 / 29 / 34 | 38 / 51 / 74 | 42 / 59 / 92 |
| Skor en düşük–en yüksek | 16–43 | 26–133 | 28–145 |
| Uzunluk ort. (%99 / en çok) | 50.6 (58 / 58) | 73.6 (95 / 95) | 82.2 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 44.4 | %3.8 · 21.4 | %13.2 · 12.8 |
| Kusursuz oranı | %0.0 | %16.0 | %14.8 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.6 | 11.8 / 12.4 | 12.2 / 21.9 |
| 10 karoda doğan görev | 1.34 | 1.45 | 1.59 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.8 · %2.2 / %50.6 / %47.2 (2626) · %0.0 · 11.7 | %35.6 · %31.3 / %48.9 / %19.8 (4038) · %0.8 · 11.9 | %44.0 · %40.3 / %47.3 / %12.4 (4824) · %0.8 · 10.2 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %2.0 / %13.6 / %84.4 (199) · %0.0 · 18.0 | %29.1 · %22.7 / %25.2 / %52.1 (313) · %0.0 · 26.5 | %61.8 · %54.6 / %26.5 / %18.8 (388) · %0.0 · 18.6 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.1 · %1.6 / %48.8 / %49.5 (547) · %0.0 · 14.0 | %17.4 · %15.2 / %53.6 / %31.2 (644) · %0.0 · 18.7 | %47.1 · %43.5 / %44.1 / %12.4 (758) · %0.0 · 11.9 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %45.5 · %29.4 / %0.0 / %70.6 (17) · %60.0 · 10.8 | %73.0 · %66.1 / %0.0 / %33.9 (339) · %13.4 · 19.5 | %97.0 · %94.2 / %0.0 / %5.8 (551) · %15.4 · 5.5 |
| Darboğaz: Daire | %23.3 | %25.0 | %25.2 |
| Darboğaz: Üçgen | %23.8 | %25.9 | %23.3 |
| Darboğaz: Kare | %24.7 | %22.5 | %25.3 |
| Darboğaz: Artı | %28.2 | %26.6 | %26.2 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %25.2 | %35.8 | %33.3 |
| Skorun elektrikten gelen payı | %0.7 | %17.6 | %18.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.38 / 0.23 | %1.22 / 0.88 |
| Hiçbir dönüşte konamayan sınır hücresi | %15.0 | %15.8 | %16.3 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %29.0; deste r² = 0.03; şans r² = 0.04; beceri ×2.16.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %2.6, Uyumcu ↔ ana bot aynı tohum r² 0.12):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 46.7 | 10.5 | %6.7 | 4.3 | 2.1 | 63/89/58/100 |
| Erken 11–25 | %100.0 | 71.6 | 17.2 | %12.1 | 6.8 | 4.5 | 52/80/49/100 |
| Orta 26–50 | %100.0 | 83.8 | 20.9 | %15.2 | 7.4 | 4.7 | 46/58/53/97 |
| Geç 51–80 | %100.0 | 74.3 | 19.5 | %19.3 | 8.1 | 4.4 | 32/52/35/94 |
| Uzun 81+ | %57.6 | 25.0 | 8.2 | %35.0 | 13.2 | 2.8 | 6/—/18/100 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.2 / Üçgen %23.3 / Kare %25.3 / Artı %26.2 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.16 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %44.0 (ham: tamam %40.3, düşen %47.3, sonda açık %12.4; 4824 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %61.8 (ham: tamam %54.6, düşen %26.5, sonda açık %18.8; 388 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %47.1 (ham: tamam %43.5, düşen %44.1, sonda açık %12.4; 758 görev; ayrıca 147 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %97.0 (ham: tamam %94.2, düşen %0.0, sonda açık %5.8; 551 görev) | %30.0–%85.0 | KALDI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (15/2484) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %1.22 | ≤ %0.5 | UYARI |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.90 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.45 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.32 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %16.3 | ≤ %15.0 | UYARI |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %31.8 (1192), Hat %51.6 (95) | ikisi de ≥ %35.0 | UYARI |

## deste-70

Değişiklik: deste=70. Bot başına 500 oyun, tohum 1000–1499. Süre 55.1 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 42.5 (4.6) | 83.3 (23.1) | 85.5 (22.3) |
| Skor %10 / ortanca / %90 | 37 / 42 / 48 | 59 / 77 / 117 | 58 / 85 / 115 |
| Skor en düşük–en yüksek | 28–56 | 45–157 | 49–145 |
| Uzunluk ort. (%99 / en çok) | 70.9 (78 / 82) | 92.3 (95 / 95) | 93.4 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 24.1 | %40.8 · 2.7 | %52.6 · 1.6 |
| Kusursuz oranı | %0.1 | %16.8 | %14.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.8 | 15.5 / 15.8 | 13.9 / 24.4 |
| 10 karoda doğan görev | 1.28 | 1.42 | 1.57 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.5 · %2.1 / %63.4 / %34.5 (3502) · %0.0 · 17.6 | %31.9 · %31.0 / %64.2 / %4.8 (4977) · %0.6 · 13.2 | %40.1 · %39.4 / %57.3 / %3.3 (5422) · %0.9 · 10.7 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.7 · %2.9 / %21.2 / %75.9 (274) · %0.0 · 24.4 | %30.3 · %27.8 / %50.7 / %21.5 (414) · %0.0 · 29.5 | %58.1 · %55.1 / %37.8 / %7.1 (450) · %0.0 · 19.5 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.4 · %2.1 / %62.0 / %35.9 (724) · %0.0 · 13.8 | %16.6 · %16.2 / %76.3 / %7.5 (758) · %0.0 · 21.1 | %44.6 · %44.0 / %53.6 / %2.4 (836) · %0.0 · 12.1 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %57.1 · %46.2 / %0.0 / %53.8 (26) · %41.7 · 18.7 | %93.3 · %89.7 / %0.0 / %10.3 (418) · %13.6 · 22.9 | %98.7 · %97.2 / %0.0 / %2.8 (609) · %16.9 · 6.0 |
| Darboğaz: Daire | %25.9 | %26.3 | %24.9 |
| Darboğaz: Üçgen | %24.2 | %26.5 | %24.7 |
| Darboğaz: Kare | %24.6 | %22.4 | %23.9 |
| Darboğaz: Artı | %25.2 | %24.9 | %26.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %21.5 | %32.9 | %31.6 |
| Skorun elektrikten gelen payı | %0.9 | %28.9 | %30.2 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %4.27 / 3.69 | %5.44 / 4.95 |
| Hiçbir dönüşte konamayan sınır hücresi | %17.9 | %18.4 | %18.0 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %23.9; deste r² = 0.05; şans r² = 0.05; beceri ×2.01.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %0.6, Uyumcu ↔ ana bot aynı tohum r² 0.17):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 46.7 | 10.5 | %6.7 | 4.3 | 2.1 | 63/89/59/100 |
| Erken 11–25 | %100.0 | 71.6 | 17.2 | %12.1 | 6.8 | 4.5 | 53/80/50/100 |
| Orta 26–50 | %100.0 | 83.8 | 20.9 | %15.2 | 7.4 | 4.7 | 47/68/55/98 |
| Geç 51–80 | %100.0 | 72.5 | 19.2 | %19.9 | 8.1 | 4.4 | 32/51/37/98 |
| Uzun 81+ | %99.8 | 18.3 | 6.8 | %42.0 | 15.1 | 2.4 | 6/5/12/100 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.9 / Üçgen %24.7 / Kare %23.9 / Artı %26.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.01 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %40.1 (ham: tamam %39.4, düşen %57.3, sonda açık %3.3; 5422 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %58.1 (ham: tamam %55.1, düşen %37.8, sonda açık %7.1; 450 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %44.6 (ham: tamam %44.0, düşen %53.6, sonda açık %2.4; 836 görev; ayrıca 155 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %98.7 (ham: tamam %97.2, düşen %0.0, sonda açık %2.8; 609 görev) | %30.0–%85.0 | KALDI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (19/2752) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %5.44 | ≤ %0.5 | KALDI |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.36 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.44 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.26 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %18.0 | ≤ %15.0 | UYARI |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %31.5 (1643), Hat %51.1 (139) | ikisi de ≥ %35.0 | UYARI |

## gezegen-bonus-yok

Gezegeni kaplamanın bonusu yok (×1).

Değişiklik: gezegenBonus=100. Bot başına 500 oyun, tohum 1000–1499. Süre 53.9 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 36.0 (4.2) | 63.6 (11.3) | 65.4 (10.4) |
| Skor %10 / ortanca / %90 | 31 / 36 / 42 | 50 / 62 / 79 | 53 / 64 / 80 |
| Skor en düşük–en yüksek | 25–49 | 32–106 | 40–97 |
| Uzunluk ort. (%99 / en çok) | 60.7 (68 / 72) | 86.2 (95 / 95) | 90.6 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 34.3 | %16.2 · 8.8 | %33.8 · 4.4 |
| Kusursuz oranı | %0.0 | %16.6 | %14.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 14.4 / 14.6 | 13.5 / 23.8 |
| 10 karoda doğan görev | 1.30 | 1.43 | 1.57 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %2.2 / %56.5 / %41.3 (3055) · %0.0 · 15.3 | %33.3 · %31.3 / %57.9 / %10.8 (4657) · %0.7 · 12.9 | %41.5 · %40.0 / %53.5 / %6.6 (5253) · %0.9 · 10.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.8 · %2.1 / %13.2 / %84.6 (234) · %0.0 · 19.6 | %29.9 · %25.4 / %38.1 / %36.5 (378) · %0.0 · 28.1 | %59.7 · %54.6 / %33.3 / %12.2 (427) · %0.0 · 19.2 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.1 · %1.7 / %55.4 / %42.8 (635) · %0.0 · 13.6 | %17.3 · %16.1 / %65.5 / %18.4 (727) · %0.0 · 20.3 | %44.9 · %43.3 / %50.7 / %6.1 (823) · %0.0 · 12.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %33.3 · %30.0 / %0.0 / %70.0 (20) · %66.7 · 9.0 | %87.7 · %82.9 / %0.0 / %17.1 (387) · %13.1 · 22.6 | %98.1 · %96.6 / %0.0 / %3.4 (594) · %16.0 · 5.9 |
| Darboğaz: Daire | %26.3 | %25.4 | %24.8 |
| Darboğaz: Üçgen | %21.1 | %26.8 | %23.1 |
| Darboğaz: Kare | %26.2 | %21.2 | %25.1 |
| Darboğaz: Artı | %26.4 | %26.6 | %27.0 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %22.7 | %34.3 | %31.9 |
| Skorun elektrikten gelen payı | %0.9 | %17.5 | %15.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %1.75 / 1.33 | %3.20 / 2.68 |
| Hiçbir dönüşte konamayan sınır hücresi | %16.4 | %17.3 | %17.4 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %26.0; deste r² = 0.14; şans r² = 0.16; beceri ×1.82.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %0.0, Uyumcu ↔ ana bot aynı tohum r² 0.30):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 46.7 | 10.5 | %6.7 | 4.3 | 2.1 | 63/89/59/100 |
| Erken 11–25 | %100.0 | 71.6 | 17.2 | %12.1 | 6.8 | 4.5 | 53/80/50/100 |
| Orta 26–50 | %100.0 | 83.8 | 20.9 | %15.2 | 7.4 | 4.7 | 47/64/55/98 |
| Geç 51–80 | %100.0 | 72.6 | 19.2 | %19.9 | 8.1 | 4.4 | 32/50/36/96 |
| Uzun 81+ | %92.6 | 21.4 | 7.5 | %38.5 | 6.1 | 2.6 | 6/3/10/100 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.8 / Üçgen %23.1 / Kare %25.1 / Artı %27.0 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.82 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.16 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %41.5 (ham: tamam %40.0, düşen %53.5, sonda açık %6.6; 5253 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %59.7 (ham: tamam %54.6, düşen %33.3, sonda açık %12.2; 427 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %44.9 (ham: tamam %43.3, düşen %50.7, sonda açık %6.1; 823 görev; ayrıca 152 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %98.1 (ham: tamam %96.6, düşen %0.0, sonda açık %3.4; 594 görev) | %30.0–%85.0 | KALDI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (19/2688) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %3.20 | ≤ %0.5 | KALDI |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.58 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.44 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.16 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %17.4 | ≤ %15.0 | UYARI |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %31.9 (1557), Hat %49.6 (125) | ikisi de ≥ %35.0 | UYARI |

## gezegen-bonus-200

Değişiklik: gezegenBonus=200. Bot başına 500 oyun, tohum 1000–1499. Süre 53.6 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 36.0 (4.2) | 75.4 (33.5) | 88.7 (38.0) |
| Skor %10 / ortanca / %90 | 31 / 36 / 42 | 50 / 63 / 136 | 54 / 70 / 148 |
| Skor en düşük–en yüksek | 25–49 | 32–190 | 40–194 |
| Uzunluk ort. (%99 / en çok) | 60.7 (68 / 72) | 86.2 (95 / 95) | 90.6 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 34.3 | %16.2 · 8.8 | %33.8 · 4.4 |
| Kusursuz oranı | %0.0 | %16.6 | %14.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.7 | 14.4 / 14.6 | 13.5 / 23.8 |
| 10 karoda doğan görev | 1.30 | 1.43 | 1.57 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %2.2 / %56.5 / %41.3 (3055) · %0.0 · 15.3 | %33.3 · %31.3 / %57.9 / %10.8 (4657) · %0.7 · 12.9 | %41.5 · %40.0 / %53.5 / %6.6 (5253) · %0.9 · 10.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.8 · %2.1 / %13.2 / %84.6 (234) · %0.0 · 19.6 | %29.9 · %25.4 / %38.1 / %36.5 (378) · %0.0 · 28.1 | %59.7 · %54.6 / %33.3 / %12.2 (427) · %0.0 · 19.2 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.1 · %1.7 / %55.4 / %42.8 (635) · %0.0 · 13.6 | %17.3 · %16.1 / %65.5 / %18.4 (727) · %0.0 · 20.3 | %44.9 · %43.3 / %50.7 / %6.1 (823) · %0.0 · 12.3 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %33.3 · %30.0 / %0.0 / %70.0 (20) · %66.7 · 9.0 | %87.7 · %82.9 / %0.0 / %17.1 (387) · %13.1 · 22.6 | %98.1 · %96.6 / %0.0 / %3.4 (594) · %16.0 · 5.9 |
| Darboğaz: Daire | %26.3 | %25.4 | %24.8 |
| Darboğaz: Üçgen | %21.1 | %26.8 | %23.1 |
| Darboğaz: Kare | %26.2 | %21.2 | %25.1 |
| Darboğaz: Artı | %26.4 | %26.6 | %27.0 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %22.7 | %34.3 | %31.9 |
| Skorun elektrikten gelen payı | %0.9 | %24.0 | %29.8 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %1.75 / 1.33 | %3.20 / 2.68 |
| Hiçbir dönüşte konamayan sınır hücresi | %16.4 | %17.3 | %17.4 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %26.0; deste r² = 0.02; şans r² = 0.02; beceri ×2.47.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %0.2, Uyumcu ↔ ana bot aynı tohum r² 0.10):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 46.7 | 10.5 | %6.7 | 4.3 | 2.1 | 63/89/59/100 |
| Erken 11–25 | %100.0 | 71.6 | 17.2 | %12.1 | 6.8 | 4.5 | 53/80/50/100 |
| Orta 26–50 | %100.0 | 83.8 | 20.9 | %15.2 | 7.4 | 4.7 | 47/64/55/98 |
| Geç 51–80 | %100.0 | 72.6 | 19.2 | %19.9 | 8.1 | 4.4 | 32/50/36/96 |
| Uzun 81+ | %92.6 | 21.4 | 7.5 | %38.5 | 23.0 | 2.6 | 6/3/10/100 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.8 / Üçgen %23.1 / Kare %25.1 / Artı %27.0 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.47 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.02 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %41.5 (ham: tamam %40.0, düşen %53.5, sonda açık %6.6; 5253 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %59.7 (ham: tamam %54.6, düşen %33.3, sonda açık %12.2; 427 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %44.9 (ham: tamam %43.3, düşen %50.7, sonda açık %6.1; 823 görev; ayrıca 152 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %98.1 (ham: tamam %96.6, düşen %0.0, sonda açık %3.4; 594 görev) | %30.0–%85.0 | KALDI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (19/2688) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %3.20 | ≤ %0.5 | KALDI |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.58 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.44 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.43 | ≤ 0.35 | UYARI |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %17.4 | ≤ %15.0 | UYARI |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %31.9 (1557), Hat %49.6 (125) | ikisi de ≥ %35.0 | UYARI |

## gezegen-216

216 hücrelik gezegen, kendi destesi (140).

Değişiklik: deste=140, gezegen=3. Bot başına 500 oyun, tohum 1000–1499. Süre 203.5 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 88.0 (6.6) | 208.6 (54.6) | 202.1 (49.9) |
| Skor %10 / ortanca / %90 | 79 / 88 / 96 | 151 / 190 / 297 | 147 / 184 / 271 |
| Skor en düşük–en yüksek | 65–107 | 111–360 | 113–340 |
| Uzunluk ort. (%99 / en çok) | 141.1 (148 / 152) | 210.0 (215 / 215) | 212.1 (215 / 215) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 73.9 | %33.0 · 5.0 | %40.0 · 2.9 |
| Kusursuz oranı | %0.1 | %23.8 | %18.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.1 / 1.1 | 49.9 / 32.0 | 39.7 / 51.2 |
| 10 karoda doğan görev | 1.04 | 1.21 | 1.41 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.7 · %1.6 / %66.3 / %32.1 (5769) · %0.0 · 33.5 | %31.7 · %31.2 / %64.6 / %4.2 (9811) · %0.6 · 22.5 | %39.9 · %39.5 / %57.6 / %3.0 (11302) · %0.7 · 16.4 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.9 · %1.8 / %21.7 / %76.5 (456) · %0.0 · 65.9 | %35.5 · %33.9 / %51.1 / %15.0 (753) · %0.0 · 52.1 | %55.7 · %54.1 / %40.5 / %5.3 (898) · %0.0 · 27.7 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.5 · %2.3 / %65.2 / %32.5 (1125) · %0.0 · 39.5 | %22.2 · %21.9 / %72.9 / %5.2 (1255) · %0.0 · 34.6 | %54.9 · %54.5 / %43.6 / %1.9 (1568) · %0.0 · 15.9 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %68.8 · %68.8 / %0.0 / %31.3 (16) · %27.3 · 21.7 | %94.1 · %93.1 / %0.0 / %6.9 (875) · %7.7 · 46.3 | %99.5 · %99.2 / %0.0 / %0.8 (1219) · %16.4 · 8.4 |
| Darboğaz: Daire | %28.2 | %24.7 | %24.6 |
| Darboğaz: Üçgen | %24.9 | %28.7 | %25.3 |
| Darboğaz: Kare | %23.2 | %24.9 | %25.8 |
| Darboğaz: Artı | %23.6 | %21.7 | %24.3 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %15.7 | %25.7 | %25.1 |
| Skorun elektrikten gelen payı | %1.1 | %33.5 | %30.8 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %2.37 / 4.69 | %3.61 / 7.43 |
| Hiçbir dönüşte konamayan sınır hücresi | %19.2 | %18.1 | %17.9 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %16.7; deste r² = 0.01; şans r² = 0.01; beceri ×2.30.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %0.0, Uyumcu ↔ ana bot aynı tohum r² 0.09):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.4 | 10.6 | %6.5 | 4.3 | 2.2 | 69/91/65/100 |
| Erken 11–25 | %100.0 | 81.0 | 19.2 | %11.1 | 6.8 | 4.7 | 60/82/63/100 |
| Orta 26–50 | %100.0 | 107.8 | 26.2 | %13.1 | 7.4 | 5.1 | 53/83/67/99 |
| Geç 51–80 | %100.0 | 126.2 | 31.3 | %14.8 | 8.0 | 4.9 | 50/76/67/99 |
| Uzun 81+ | %100.0 | 103.1 | 27.5 | %20.4 | 10.4 | 3.9 | 29/37/46/100 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.6 / Üçgen %25.3 / Kare %25.8 / Artı %24.3 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.30 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.01 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %39.9 (ham: tamam %39.5, düşen %57.6, sonda açık %3.0; 11302 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %55.7 (ham: tamam %54.1, düşen %40.5, sonda açık %5.3; 898 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %54.9 (ham: tamam %54.5, düşen %43.6, sonda açık %1.9; 1568 görev; ayrıca 420 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %99.5 (ham: tamam %99.2, düşen %0.0, sonda açık %0.8; 1219 görev) | %30.0–%85.0 | KALDI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.5 (31/5799) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %3.61 | ≤ %0.5 | KALDI |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.54 (215 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.30 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.25 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %17.9 | ≤ %15.0 | UYARI |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %50.0 (1611), Hat %76.1 (142) | ikisi de ≥ %35.0 | GEÇTİ |

## gezegen-384

384 hücrelik gezegen, kendi destesi (240).

Değişiklik: deste=240, gezegen=4. Bot başına 500 oyun, tohum 1000–1499. Süre 517.8 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 154.1 (8.7) | 412.6 (96.9) | 381.1 (87.6) |
| Skor %10 / ortanca / %90 | 143 / 154 / 165 | 313 / 373 / 559 | 293 / 343 / 513 |
| Skor en düşük–en yüksek | 129–183 | 268–636 | 238–603 |
| Uzunluk ort. (%99 / en çok) | 241.7 (250 / 253) | 378.2 (383 / 383) | 378.9 (383 / 383) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 141.3 | %35.8 · 4.8 | %34.8 · 4.1 |
| Kusursuz oranı | %0.1 | %29.0 | %20.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.1 / 1.5 | 109.7 / 45.9 | 78.4 / 79.8 |
| 10 karoda doğan görev | 0.87 | 1.02 | 1.26 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %1.6 · %1.5 / %71.6 / %26.9 (8300) · %1.6 · 49.3 | %29.2 · %28.9 / %68.0 / %3.0 (15141) · %0.4 · 33.7 | %38.3 · %38.1 / %59.6 / %2.3 (18095) · %0.5 · 23.8 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.3 · %3.1 / %27.2 / %69.6 (635) · %0.0 · 119.7 | %30.6 · %30.1 / %59.8 / %10.1 (1168) · %0.0 · 80.8 | %51.4 · %50.6 / %45.2 / %4.2 (1404) · %0.0 · 40.3 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.5 · %2.4 / %68.3 / %29.3 (1568) · %0.0 · 38.0 | %24.2 · %24.0 / %72.6 / %3.4 (1828) · %0.0 · 50.4 | %59.4 · %59.0 / %39.5 / %1.5 (2408) · %0.0 · 18.4 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %75.0 · %72.7 / %0.0 / %27.3 (33) · %33.3 · 38.2 | %96.3 · %95.7 / %0.0 / %4.3 (1171) · %7.6 · 72.6 | %99.9 · %99.9 / %0.0 / %0.1 (1908) · %15.6 · 10.2 |
| Darboğaz: Daire | %22.5 | %28.3 | %23.4 |
| Darboğaz: Üçgen | %26.1 | %24.1 | %24.7 |
| Darboğaz: Kare | %24.1 | %25.0 | %24.4 |
| Darboğaz: Artı | %27.3 | %22.6 | %27.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %12.1 | %20.1 | %19.5 |
| Skorun elektrikten gelen payı | %1.3 | %38.5 | %33.5 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %1.89 / 6.83 | %2.06 / 7.47 |
| Hiçbir dönüşte konamayan sınır hücresi | %20.7 | %17.5 | %17.3 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %12.9; deste r² = 0.00; şans r² = 0.01; beceri ×2.47.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %0.0, Uyumcu ↔ ana bot aynı tohum r² 0.07):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 47.3 | 10.6 | %6.6 | 4.2 | 2.1 | 66/89/66/100 |
| Erken 11–25 | %100.0 | 82.3 | 19.4 | %11.0 | 6.8 | 4.6 | 62/83/67/100 |
| Orta 26–50 | %100.0 | 115.6 | 27.9 | %12.8 | 7.5 | 5.2 | 56/88/70/100 |
| Geç 51–80 | %100.0 | 144.8 | 35.5 | %13.8 | 8.0 | 5.1 | 54/83/76/100 |
| Uzun 81+ | %100.0 | 157.7 | 40.8 | %18.1 | 10.6 | 3.9 | 32/39/55/100 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %23.4 / Üçgen %24.7 / Kare %24.4 / Artı %27.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.47 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.01 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %38.3 (ham: tamam %38.1, düşen %59.6, sonda açık %2.3; 18095 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %51.4 (ham: tamam %50.6, düşen %45.2, sonda açık %4.2; 1404 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %59.4 (ham: tamam %59.0, düşen %39.5, sonda açık %1.5; 2408 görev; ayrıca 787 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %99.9 (ham: tamam %99.9, düşen %0.0, sonda açık %0.1; 1908 görev) | %30.0–%85.0 | KALDI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.4 (36/9020) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %2.06 | ≤ %0.5 | KALDI |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.60 (383 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.16 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.23 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %17.3 | ≤ %15.0 | UYARI |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %53.6 (1600), Hat %82.7 (139) | ikisi de ≥ %35.0 | GEÇTİ |

## hat-yok

Değişiklik: tipAgirlik=0,21,21,21,21,10,0. Bot başına 500 oyun, tohum 1000–1499. Süre 61.9 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 38.5 (4.4) | 99.4 (30.8) | 108.6 (23.0) |
| Skor %10 / ortanca / %90 | 33 / 39 / 44 | 61 / 99 / 139 | 79 / 109 / 136 |
| Skor en düşük–en yüksek | 25–53 | 43–192 | 46–168 |
| Uzunluk ort. (%99 / en çok) | 60.6 (66 / 74) | 90.2 (95 / 95) | 93.9 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 34.4 | %54.0 · 4.8 | %84.2 · 1.1 |
| Kusursuz oranı | %0.0 | %19.4 | %16.2 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 17.5 / 18.0 | 15.2 / 28.9 |
| 10 karoda doğan görev | 1.31 | 1.47 | 1.66 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.2 · %1.8 / %57.0 / %41.1 (3284) · %3.3 · 18.1 | %35.7 · %34.3 / %60.1 / %5.7 (5415) · %1.0 · 12.5 | %45.8 · %45.2 / %53.3 / %1.4 (6138) · %1.3 · 9.9 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | — | — | — |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %0.5 · %0.4 / %53.6 / %45.9 (677) · %0.0 · 20.3 | %24.3 · %23.2 / %66.7 / %10.1 (759) · %0.0 · 16.1 | %51.5 · %51.3 / %48.1 / %0.6 (908) · %0.0 · 11.9 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %53.8 · %50.0 / %0.0 / %50.0 (14) · %14.3 · 19.1 | %95.3 · %94.3 / %0.0 / %5.7 (473) · %8.5 · 23.7 | %100.0 · %100.0 / %0.0 / %0.0 (731) · %20.2 · 2.6 |
| Darboğaz: Daire | %22.2 | %26.2 | %22.5 |
| Darboğaz: Üçgen | %25.7 | %23.7 | %24.1 |
| Darboğaz: Kare | %25.7 | %26.0 | %27.0 |
| Darboğaz: Artı | %26.4 | %24.1 | %26.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %23.0 | %32.6 | %30.6 |
| Skorun elektrikten gelen payı | %1.2 | %36.9 | %41.9 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.00 / 0.00 | %0.00 / 0.00 |
| Hiçbir dönüşte konamayan sınır hücresi | %0.0 | %0.0 | %0.0 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %26.2; deste r² = 0.09; şans r² = 0.08; beceri ×2.82.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %5.6, Uyumcu ↔ ana bot aynı tohum r² 0.12):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 52.0 | 10.4 | %0.0 | 4.8 | 2.5 | 71/—/61/100 |
| Erken 11–25 | %100.0 | 82.5 | 16.5 | %0.0 | 7.7 | 5.4 | 62/—/61/100 |
| Orta 26–50 | %100.0 | 97.8 | 19.6 | %0.0 | 8.3 | 5.4 | 52/—/61/100 |
| Geç 51–80 | %100.0 | 87.7 | 17.5 | %0.0 | 8.8 | 4.9 | 39/—/46/100 |
| Uzun 81+ | %97.8 | 37.8 | 7.6 | %0.0 | 32.3 | 3.7 | 11/—/20/100 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %22.5 / Üçgen %24.1 / Kare %27.0 / Artı %26.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.82 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.08 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %45.8 (ham: tamam %45.2, düşen %53.3, sonda açık %1.4; 6138 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı | 0 sonuçlanan görev | en az 30 örnek | — |
| D4.3 Enerji görevi başarısı (Planlayici) | %51.5 (ham: tamam %51.3, düşen %48.1, sonda açık %0.6; 908 görev; ayrıca 211 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %100.0 (ham: tamam %100.0, düşen %0.0, sonda açık %0.0; 731 görev) | %30.0–%85.0 | KALDI |
| D5 Anında tamamlanan görev (bayrak hariç) | %1.1 (35/3242) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %0.00 | ≤ %0.5 | GEÇTİ |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.58 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.50 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.21 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %0.0 | ≤ %15.0 | GEÇTİ |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %38.5 (1894), Hat %0.0 (0) | ikisi de ≥ %35.0 | GEÇTİ |

## gorev-15

Değişiklik: gorevOlasilik=15. Bot başına 500 oyun, tohum 1000–1499. Süre 53.0 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 35.8 (4.1) | 65.5 (18.7) | 71.6 (21.0) |
| Skor %10 / ortanca / %90 | 31 / 36 / 41 | 48 / 61 / 92 | 51 / 65 / 105 |
| Skor en düşük–en yüksek | 25–49 | 32–142 | 34–147 |
| Uzunluk ort. (%99 / en çok) | 60.5 (66 / 68) | 83.7 (95 / 95) | 88.6 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 34.5 | %10.2 · 11.3 | %23.0 · 6.4 |
| Kusursuz oranı | %0.0 | %16.6 | %15.2 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 13.9 / 11.3 | 13.5 / 19.1 |
| 10 karoda doğan görev | 1.05 | 1.15 | 1.25 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.4 · %2.0 / %55.5 / %42.5 (2461) · %0.0 · 16.5 | %34.0 · %31.2 / %54.8 / %14.0 (3640) · %0.7 · 12.4 | %43.3 · %40.9 / %50.4 / %8.6 (4060) · %1.0 · 10.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.0 · %1.6 / %11.7 / %86.7 (188) · %0.0 · 18.3 | %32.0 · %27.2 / %36.0 / %36.7 (283) · %0.0 · 28.1 | %61.3 · %54.1 / %28.9 / %17.0 (342) · %0.0 · 18.2 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.1 · %1.7 / %53.6 / %44.7 (524) · %0.0 · 12.9 | %16.7 · %15.3 / %62.2 / %22.5 (577) · %0.0 · 21.3 | %48.9 · %46.4 / %45.5 / %8.0 (659) · %0.0 · 13.8 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %41.7 · %31.3 / %0.0 / %68.8 (16) · %80.0 · 2.4 | %82.7 · %75.8 / %0.0 / %24.2 (302) · %11.4 · 22.2 | %98.7 · %97.3 / %0.0 / %2.7 (476) · %18.1 · 5.5 |
| Darboğaz: Daire | %26.3 | %25.7 | %25.2 |
| Darboğaz: Üçgen | %21.1 | %28.5 | %25.1 |
| Darboğaz: Kare | %26.0 | %20.5 | %23.6 |
| Darboğaz: Artı | %26.6 | %25.3 | %26.1 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %22.7 | %34.4 | %31.9 |
| Skorun elektrikten gelen payı | %0.9 | %20.1 | %21.5 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %1.12 / 0.81 | %2.28 / 1.79 |
| Hiçbir dönüşte konamayan sınır hücresi | %16.4 | %16.9 | %17.2 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %26.0; deste r² = 0.03; şans r² = 0.04; beceri ×2.00.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %0.2, Uyumcu ↔ ana bot aynı tohum r² 0.19):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 46.7 | 10.5 | %6.7 | 4.3 | 1.8 | 63/86/66/100 |
| Erken 11–25 | %100.0 | 71.6 | 17.2 | %12.2 | 6.9 | 3.8 | 54/82/53/100 |
| Orta 26–50 | %100.0 | 83.8 | 20.9 | %15.3 | 7.3 | 4.2 | 48/63/57/98 |
| Geç 51–80 | %100.0 | 72.2 | 19.1 | %19.9 | 8.1 | 4.0 | 34/56/38/98 |
| Uzun 81+ | %86.4 | 22.8 | 7.9 | %38.0 | 13.2 | 2.3 | 6/3/5/100 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %25.2 / Üçgen %25.1 / Kare %23.6 / Artı %26.1 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.00 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %43.3 (ham: tamam %40.9, düşen %50.4, sonda açık %8.6; 4060 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %61.3 (ham: tamam %54.1, düşen %28.9, sonda açık %17.0; 342 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %48.9 (ham: tamam %46.4, düşen %45.5, sonda açık %8.0; 659 görev; ayrıca 124 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %98.7 (ham: tamam %97.3, düşen %0.0, sonda açık %2.7; 476 görev) | %30.0–%85.0 | KALDI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (16/2153) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %2.28 | ≤ %0.5 | KALDI |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.58 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.14 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %17.2 | ≤ %15.0 | UYARI |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %33.6 (1189), Hat %55.7 (88) | ikisi de ≥ %35.0 | UYARI |

## gorev-25

Değişiklik: gorevOlasilik=25. Bot başına 500 oyun, tohum 1000–1499. Süre 54.4 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 36.0 (4.3) | 74.1 (22.6) | 81.2 (23.0) |
| Skor %10 / ortanca / %90 | 31 / 36 / 42 | 52 / 67 / 111 | 56 / 77 / 114 |
| Skor en düşük–en yüksek | 25–49 | 32–142 | 39–153 |
| Uzunluk ort. (%99 / en çok) | 60.8 (68 / 72) | 88.2 (95 / 95) | 92.1 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 34.2 | %24.8 · 6.8 | %43.8 · 2.9 |
| Kusursuz oranı | %0.0 | %16.8 | %14.7 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.8 | 14.8 / 18.0 | 13.5 / 28.6 |
| 10 karoda doğan görev | 1.52 | 1.68 | 1.87 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.5 · %2.0 / %56.9 / %41.1 (3610) · %0.0 · 15.5 | %33.4 · %31.7 / %59.5 / %8.8 (5598) · %0.7 · 13.0 | %40.1 · %39.2 / %56.1 / %4.7 (6393) · %0.8 · 10.6 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %3.2 · %2.5 / %13.1 / %84.5 (283) · %0.0 · 19.9 | %31.8 · %28.1 / %42.2 / %29.7 (462) · %0.0 · 28.3 | %58.8 · %55.3 / %35.7 / %8.9 (526) · %0.0 · 19.1 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.5 · %2.1 / %55.7 / %42.2 (723) · %0.0 · 11.5 | %17.1 · %16.2 / %69.3 / %14.5 (846) · %0.0 · 21.0 | %44.9 · %43.9 / %52.0 / %4.1 (972) · %0.0 · 12.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %41.2 · %38.9 / %0.0 / %61.1 (18) · %42.9 · 11.9 | %89.7 · %84.4 / %0.0 / %15.6 (495) · %11.2 · 23.4 | %98.9 · %97.0 / %0.0 / %3.0 (732) · %19.2 · 5.5 |
| Darboğaz: Daire | %26.9 | %25.2 | %24.5 |
| Darboğaz: Üçgen | %20.9 | %25.9 | %22.0 |
| Darboğaz: Kare | %25.9 | %22.2 | %26.0 |
| Darboğaz: Artı | %26.3 | %26.7 | %27.5 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %22.7 | %33.6 | %31.9 |
| Skorun elektrikten gelen payı | %0.9 | %24.4 | %27.4 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %2.61 / 2.07 | %3.95 / 3.43 |
| Hiçbir dönüşte konamayan sınır hücresi | %16.4 | %17.6 | %17.4 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %26.0; deste r² = 0.04; şans r² = 0.04; beceri ×2.25.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %0.8, Uyumcu ↔ ana bot aynı tohum r² 0.13):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 46.8 | 10.5 | %6.8 | 4.3 | 2.4 | 63/88/59/100 |
| Erken 11–25 | %100.0 | 71.6 | 17.1 | %12.1 | 6.8 | 5.2 | 54/77/56/100 |
| Orta 26–50 | %100.0 | 84.5 | 21.0 | %14.9 | 7.4 | 5.3 | 46/72/50/100 |
| Geç 51–80 | %100.0 | 73.2 | 19.3 | %19.7 | 8.0 | 4.9 | 31/46/36/97 |
| Uzun 81+ | %97.0 | 20.5 | 7.2 | %39.1 | 15.2 | 2.6 | 6/10/9/100 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.5 / Üçgen %22.0 / Kare %26.0 / Artı %27.5 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.25 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.04 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %40.1 (ham: tamam %39.2, düşen %56.1, sonda açık %4.7; 6393 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %58.8 (ham: tamam %55.3, düşen %35.7, sonda açık %8.9; 526 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %44.9 (ham: tamam %43.9, düşen %52.0, sonda açık %4.1; 972 görev; ayrıca 175 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %98.9 (ham: tamam %97.0, düşen %0.0, sonda açık %3.0; 732 görev) | %30.0–%85.0 | KALDI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.6 (19/3221) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %3.95 | ≤ %0.5 | KALDI |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.58 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.71 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.28 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %17.4 | ≤ %15.0 | UYARI |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %30.5 (1929), Hat %45.7 (151) | ikisi de ≥ %35.0 | UYARI |

## odul-3

Değişiklik: gorevOdul=3. Bot başına 500 oyun, tohum 1000–1499. Süre 53.1 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 35.8 (4.1) | 64.9 (18.3) | 71.2 (20.9) |
| Skor %10 / ortanca / %90 | 31 / 36 / 41 | 49 / 60 / 88 | 51 / 65 / 103 |
| Skor en düşük–en yüksek | 25–49 | 32–142 | 40–145 |
| Uzunluk ort. (%99 / en çok) | 60.6 (66 / 66) | 83.6 (95 / 95) | 88.6 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 34.5 | %9.2 · 11.4 | %21.6 · 6.4 |
| Kusursuz oranı | %0.0 | %16.5 | %14.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.5 | 13.8 / 10.9 | 13.2 / 18.2 |
| 10 karoda doğan görev | 1.30 | 1.43 | 1.57 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %2.2 / %56.2 / %41.6 (3052) · %0.0 · 15.3 | %34.2 · %31.4 / %54.8 / %13.7 (4528) · %0.7 · 12.8 | %42.6 · %40.4 / %51.0 / %8.6 (5151) · %0.9 · 10.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.2 · %1.7 / %13.4 / %84.9 (232) · %0.0 · 18.0 | %30.2 · %25.1 / %33.3 / %41.6 (363) · %0.0 · 27.1 | %60.4 · %55.2 / %30.8 / %14.0 (415) · %0.0 · 19.1 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.1 · %1.7 / %55.4 / %42.9 (634) · %0.0 · 13.6 | %17.9 · %16.3 / %61.1 / %22.6 (712) · %0.0 · 20.3 | %45.8 · %43.6 / %48.3 / %8.1 (805) · %0.0 · 12.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %33.3 · %30.0 / %0.0 / %70.0 (20) · %66.7 · 9.0 | %79.8 · %74.5 / %0.0 / %25.5 (381) · %14.8 · 20.5 | %97.6 · %95.6 / %0.0 / %4.4 (589) · %15.6 · 5.8 |
| Darboğaz: Daire | %26.3 | %25.6 | %24.0 |
| Darboğaz: Üçgen | %20.8 | %27.6 | %23.9 |
| Darboğaz: Kare | %26.5 | %21.2 | %25.1 |
| Darboğaz: Artı | %26.4 | %25.7 | %27.0 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %22.8 | %34.5 | %32.4 |
| Skorun elektrikten gelen payı | %0.9 | %19.7 | %21.3 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %0.82 / 0.58 | %1.79 / 1.38 |
| Hiçbir dönüşte konamayan sınır hücresi | %16.4 | %16.9 | %17.0 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %26.0; deste r² = 0.05; şans r² = 0.05; beceri ×1.99.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %0.0, Uyumcu ↔ ana bot aynı tohum r² 0.10):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 46.7 | 10.5 | %6.7 | 4.3 | 1.7 | 63/89/58/100 |
| Erken 11–25 | %100.0 | 71.6 | 17.2 | %12.1 | 6.8 | 3.8 | 53/80/50/100 |
| Orta 26–50 | %100.0 | 83.8 | 20.9 | %15.2 | 7.4 | 4.0 | 47/64/55/98 |
| Geç 51–80 | %100.0 | 72.8 | 19.3 | %19.8 | 8.1 | 3.8 | 32/48/37/95 |
| Uzun 81+ | %86.0 | 24.3 | 8.1 | %35.7 | 13.5 | 2.5 | 7/4/10/100 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.0 / Üçgen %23.9 / Kare %25.1 / Artı %27.0 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×1.99 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %42.6 (ham: tamam %40.4, düşen %51.0, sonda açık %8.6; 5151 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %60.4 (ham: tamam %55.2, düşen %30.8, sonda açık %14.0; 415 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %45.8 (ham: tamam %43.6, düşen %48.3, sonda açık %8.1; 805 görev; ayrıca 151 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %97.6 (ham: tamam %95.6, düşen %0.0, sonda açık %4.4; 589 görev) | %30.0–%85.0 | KALDI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (19/2660) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %1.79 | ≤ %0.5 | UYARI |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.58 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.44 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.29 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %17.0 | ≤ %15.0 | UYARI |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %32.1 (1506), Hat %48.4 (122) | ikisi de ≥ %35.0 | UYARI |

## odul-5

Değişiklik: gorevOdul=5. Bot başına 500 oyun, tohum 1000–1499. Süre 54.3 sn.

| Ölçü | Rastgele | Uyumcu | Planlayici |
|---|---|---|---|
| Skor ort. (σ) | 36.0 (4.3) | 73.6 (22.3) | 81.3 (23.1) |
| Skor %10 / ortanca / %90 | 31 / 36 / 42 | 53 / 66 / 109 | 56 / 75 / 115 |
| Skor en düşük–en yüksek | 25–49 | 32–142 | 41–145 |
| Uzunluk ort. (%99 / en çok) | 60.9 (70 / 75) | 88.1 (95 / 95) | 91.8 (95 / 95) |
| Gezegen kaplandı (oyun) · sonda boş hücre | %0.0 · 34.1 | %23.4 · 6.9 | %43.4 · 3.2 |
| Kusursuz oranı | %0.0 | %16.7 | %14.9 |
| Oyun başına kazanılan karo: kusursuz / görev | 0.0 / 0.9 | 14.7 / 18.4 | 13.7 / 29.5 |
| 10 karoda doğan görev | 1.30 | 1.43 | 1.57 |
| Büyütme: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.7 · %2.2 / %56.7 / %41.0 (3063) · %0.0 · 15.3 | %32.8 · %31.1 / %60.0 / %8.8 (4759) · %0.7 · 13.1 | %40.8 · %39.7 / %55.1 / %5.2 (5325) · %0.9 · 10.5 |
| Hat: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.8 · %2.1 / %13.2 / %84.7 (235) · %0.0 · 19.6 | %29.9 · %26.0 / %41.3 / %32.7 (392) · %0.0 · 28.9 | %59.0 · %54.9 / %34.9 / %10.1 (435) · %0.0 · 19.2 |
| Enerji: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %2.1 · %1.7 / %56.0 / %42.3 (636) · %0.0 · 13.6 | %17.0 · %16.1 / %68.7 / %15.2 (737) · %0.0 · 21.0 | %44.9 · %43.6 / %51.6 / %4.8 (831) · %0.0 · 12.2 |
| Bayrak: başarı · tamam / düşen / sonda açık (adet) · anında · ort. hamle | %33.3 · %30.0 / %0.0 / %70.0 (20) · %66.7 · 9.0 | %91.0 · %87.1 / %0.0 / %12.9 (396) · %12.5 · 23.0 | %98.6 · %97.5 / %0.0 / %2.5 (597) · %16.0 · 6.1 |
| Darboğaz: Daire | %26.3 | %24.8 | %24.7 |
| Darboğaz: Üçgen | %21.0 | %26.2 | %24.4 |
| Darboğaz: Kare | %26.2 | %23.0 | %23.3 |
| Darboğaz: Artı | %26.5 | %26.0 | %27.6 |
| İhtiyaç farkı (en yüksek − en düşük) / en yüksek | %22.8 | %33.8 | %31.7 |
| Skorun elektrikten gelen payı | %0.9 | %24.1 | %27.6 |
| Konamayan karo / alta gönderme (oyun başına) | %0.00 / 0.00 | %2.68 / 2.14 | %4.35 / 3.83 |
| Hiçbir dönüşte konamayan sınır hücresi | %16.4 | %17.6 | %17.7 |
| Erken çöküş | %0.0 | %0.0 | %0.0 |

Başlangıç destesi: ihtiyaç kenarları farkı (en çok − en az) / ortalama = %26.0; deste r² = 0.04; şans r² = 0.05; beceri ×2.26.

Evreler (Planlayici; görev başarısı görevin doğduğu evreye göre, B/H/E/Bay; tohum zorluğu: skoru ortancanın %60'ından düşük oyun %0.6, Uyumcu ↔ ana bot aynı tohum r² 0.14):

| Evre | Ulaşan oyun | Seçenek / hamle | Sınır hücresi | Kapalı sınır | Skor / 10 hamle | Kazanılan karo / 10 hamle | Görev başarısı B/H/E/Bay |
|---|---|---|---|---|---|---|---|
| Açılış 1–10 | %100.0 | 46.7 | 10.5 | %6.7 | 4.3 | 2.5 | 63/89/59/100 |
| Erken 11–25 | %100.0 | 71.6 | 17.2 | %12.1 | 6.8 | 5.2 | 53/80/50/100 |
| Orta 26–50 | %100.0 | 83.8 | 20.9 | %15.2 | 7.4 | 5.4 | 47/65/55/98 |
| Geç 51–80 | %100.0 | 72.6 | 19.2 | %19.9 | 8.1 | 5.0 | 32/50/36/97 |
| Uzun 81+ | %97.0 | 19.6 | 7.1 | %40.4 | 15.0 | 2.7 | 6/5/11/100 |

| Denetim | Ölçülen | Hedef | Sonuç |
|---|---|---|---|
| D1 Darboğaz adaleti (Planlayici) | Daire %24.7 / Üçgen %24.4 / Kare %23.3 / Artı %27.6 | her ihtiyaç %17.0–%33.0 | GEÇTİ |
| D2 Beceri farkı (Planlayici / Rastgele skor) | ×2.26 | ≥ ×1.60 | GEÇTİ |
| D3 Deste şansı (aynı destede Rastgele ↔ Planlayici skor r²) | 0.05 | ≤ 0.40 | GEÇTİ |
| D4.1 Büyütme görevi başarısı (Planlayici) | %40.8 (ham: tamam %39.7, düşen %55.1, sonda açık %5.2; 5325 görev) | %30.0–%85.0 | GEÇTİ |
| D4.2 Hat görevi başarısı (Planlayici) | %59.0 (ham: tamam %54.9, düşen %34.9, sonda açık %10.1; 435 görev) | %30.0–%85.0 | GEÇTİ |
| D4.3 Enerji görevi başarısı (Planlayici) | %44.9 (ham: tamam %43.6, düşen %51.6, sonda açık %4.8; 831 görev; ayrıca 152 Enerji görevi enerjili gruba konup Büyütme'ye döndü) | %30.0–%85.0 | GEÇTİ |
| D4.4 Bayrak görevi başarısı (Planlayici) | %98.6 (ham: tamam %97.5, düşen %0.0, sonda açık %2.5; 597 görev) | %30.0–%85.0 | KALDI |
| D5 Anında tamamlanan görev (bayrak hariç) | %0.7 (19/2713) | ≤ %10.0 | GEÇTİ |
| D6 Hiçbir yere konamayan karo | %4.35 | ≤ %0.5 | KALDI |
| D7 Erken çöküş (skor < ortancanın %40'ı) | %0.0 | ≤ %2.0 | GEÇTİ |
| D8 Kaçak uzama (oyun uzunluğu %99 dilim / deste) | ×1.58 (95 karo) | ≤ ×3.00 | GEÇTİ |
| D9 Görev sıklığı (10 karoda doğan görev, bayrak hariç) | 1.44 | 0.50–2.00 | GEÇTİ |
| D10 Skor tutarlılığı (değişim katsayısı σ/ort.) | 0.28 | ≤ 0.35 | GEÇTİ |
| D11 Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | %17.7 | ≤ %15.0 | UYARI |
| D12 Zorluk eğrisi (geç oyunda doğan Büyütme/Hat görevi başarısı) | Büyütme %31.6 (1597), Hat %50.4 (131) | ikisi de ≥ %35.0 | UYARI |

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
