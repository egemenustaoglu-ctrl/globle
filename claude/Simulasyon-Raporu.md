# Simülasyon raporu (Backlog M4-1)

Tarih: 2026-11-17. Toplam 8000 bot oyunu, 164 sn. Üreten: `MarsRomantik/Simülasyon raporu` (editör menüsü) ya da batchmode `SimulationMenu.RunBatch`.

Ayarlar: deste 40, ücretsiz alta gönderme 5, enerji çarpanı %200, görev olasılığı %20 (açık görev başına ×%85), büyütme tabanı 4 (+1 / 25 karo), görev ödülü 5.

| Ölçü | Rastgele | Açgözlü | Açgözlü (elektriksiz) | Uyumcu |
|---|---|---|---|---|
| Oyun | 2000 | 2000 | 2000 | 2000 |
| Skor ortalama | 24.0 | 34.7 | 24.0 | 53.5 |
| Skor ortanca (en düşük–en yüksek) | 24 (4–52) | 32 (6–119) | 24 (4–50) | 49 (9–172) |
| Oyun uzunluğu (konan karo) | 43.3 | 49.7 | 43.3 | 69.8 |
| Kusursuz oranı | %0.0 | %0.1 | %0.0 | %12.2 |
| Karo başına görev | 0.015 | 0.039 | 0.015 | 0.061 |
| Enerjili ihtiyaç grubu oranı | %1.1 | %17.8 | %1.1 | %25.1 |
| Hat kısıtıyla geçersiz sınır hücresi (hiçbir dönüşte konamayan / sınır) | %11.9 | %13.1 | %11.8 | %13.2 |
| Hiçbir yere konamayan karo | %0.0 | %0.0 | %0.0 | %0.0 |
| Hat görevi tamamlanma / düşen / sonda açık | %4.4 / %0.3 / %95.3 | %4.9 / %0.6 / %94.5 | %3.5 / %0.3 / %96.2 | %30.4 / %7.1 / %62.5 |
| Skorun elektrikten gelen payı ((skor − elektriksiz) / skor) | %0.7 | %16.2 | %0.8 | %18.3 |
| Tek enerjili grubun üretim payı (ort. / en kötü) | %0.5 / %9.9 | %9.4 / %28.3 | %0.5 / %10.0 | %10.7 / %28.3 |
| Darboğaz: Daire | %23.2 | %23.7 | %22.6 | %22.2 |
| Darboğaz: Üçgen | %26.4 | %26.1 | %26.6 | %26.4 |
| Darboğaz: Kare | %24.5 | %25.2 | %25.1 | %25.4 |
| Darboğaz: Artı | %25.8 | %25.1 | %25.7 | %26.0 |

## Karşılaştırmalar

- Açgözlü − rastgele skor farkı: +10.7 (oran ×1.45). Yerleştirme kararının skora etkisi.
- Elektriği yok sayan / kullanan açgözlü skor oranı: 0.69. 1'e yakınsa elektrik kararı skoru az etkiliyor.
- Uyumcu bot: kusursuz %12.2 (açgözlü %0.1), skor 53.5, oyun uzunluğu 69.8.
- Bütün botlar aynı tohumlarla (aynı destelerle) oynar: karşılaştırmalar eşlidir.
- **Tasarım bulgusu (konsey, Şüpheci):** bir tipin üretimi o tipteki kenarların toplamıdır; nereye konduğu skoru doğrudan yalnızca elektrikle, dolaylı olarak da kusursuz ve görev ödülü karolarıyla (daha uzun oyun) etkiler. Elektriksiz açgözlü bot rastgele botla aynı skoru alır; uyum arayan bot ise kusursuzlarla oyunu uzatıp skoru belirgin artırır.
- Tek enerjili grubun payı (eski ölçü): en büyük enerjili grubun enerji fazlasının toplam üretime oranı; skor en düşük ihtiyaç olduğu için "skorun elektrikten gelen payı" daha doğru ölçüdür.
