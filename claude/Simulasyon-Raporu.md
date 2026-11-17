# Simülasyon raporu (Backlog M4-1)

Tarih: 2026-11-17. Toplam 8000 bot oyunu, 145 sn. Üreten: `MarsRomantik/Simülasyon raporu` (editör menüsü) ya da batchmode `SimulationMenu.RunBatch`.

Ayarlar: deste 40, ücretsiz alta gönderme 5, enerji çarpanı %200, görev olasılığı %15 (açık görev başına ×%85), büyütme tabanı 4 (+1 / 25 karo), görev ödülü 5.

| Ölçü | Rastgele | Açgözlü | Açgözlü (elektriksiz) | Uyumcu |
|---|---|---|---|---|
| Oyun | 2000 | 2000 | 2000 | 2000 |
| Skor ortalama | 23.4 | 32.4 | 23.5 | 46.0 |
| Skor ortanca (en düşük–en yüksek) | 23 (4–45) | 31 (6–115) | 23 (4–45) | 43 (7–149) |
| Oyun uzunluğu (konan karo) | 42.5 | 47.2 | 42.6 | 62.2 |
| Kusursuz oranı | %0.0 | %0.1 | %0.0 | %11.5 |
| Karo başına görev | 0.012 | 0.030 | 0.012 | 0.048 |
| Enerjili ihtiyaç grubu oranı | %1.1 | %17.5 | %1.1 | %24.5 |
| Hat kısıtıyla geçersiz sınır hücresi (hiçbir dönüşte konamayan / sınır) | %11.8 | %12.9 | %11.8 | %12.8 |
| Hiçbir yere konamayan karo | %0.0 | %0.0 | %0.0 | %0.0 |
| Hat görevi tamamlanma / düşen / sonda açık | %0.2 / %0.2 / %99.6 | %0.5 / %1.3 / %98.2 | %0.4 / %0.5 / %99.1 | %14.4 / %9.6 / %76.0 |
| Skorun elektrikten gelen payı ((skor − elektriksiz) / skor) | %0.7 | %15.9 | %0.8 | %17.2 |
| Tek enerjili grubun üretim payı (ort. / en kötü) | %0.5 / %8.6 | %9.5 / %28.3 | %0.5 / %10.0 | %10.8 / %28.3 |
| Darboğaz: Daire | %22.8 | %23.9 | %23.2 | %22.9 |
| Darboğaz: Üçgen | %26.1 | %26.2 | %25.8 | %25.8 |
| Darboğaz: Kare | %24.8 | %25.0 | %24.8 | %24.9 |
| Darboğaz: Artı | %26.3 | %25.0 | %26.3 | %26.3 |

## Karşılaştırmalar

- Açgözlü − rastgele skor farkı: +9.0 (oran ×1.38). Yerleştirme kararının skora etkisi.
- Elektriği yok sayan / kullanan açgözlü skor oranı: 0.73. 1'e yakınsa elektrik kararı skoru az etkiliyor.
- Uyumcu bot: kusursuz %11.5 (açgözlü %0.1), skor 46.0, oyun uzunluğu 62.2.
- Bütün botlar aynı tohumlarla (aynı destelerle) oynar: karşılaştırmalar eşlidir.
- **Tasarım bulgusu (konsey, Şüpheci):** bir tipin üretimi o tipteki kenarların toplamıdır; nereye konduğu skoru doğrudan yalnızca elektrikle, dolaylı olarak da kusursuz ve görev ödülü karolarıyla (daha uzun oyun) etkiler. Elektriksiz açgözlü bot rastgele botla aynı skoru alır; uyum arayan bot ise kusursuzlarla oyunu uzatıp skoru belirgin artırır.
- Tek enerjili grubun payı (eski ölçü): en büyük enerjili grubun enerji fazlasının toplam üretime oranı; skor en düşük ihtiyaç olduğu için "skorun elektrikten gelen payı" daha doğru ölçüdür.
