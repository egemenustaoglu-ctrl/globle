# Simülasyon raporu (Backlog M4-1)

Tarih: 2026-11-17. Toplam 8000 bot oyunu, 137 sn. Üreten: `MarsRomantik/Simülasyon raporu` (editör menüsü) ya da batchmode `SimulationMenu.RunBatch`.

Ayarlar: deste 40, ücretsiz alta gönderme 5, enerji çarpanı %200, görev olasılığı %20 (açık görev başına ×%85), büyütme tabanı 4 (+1 / 25 karo), görev ödülü 5.

| Ölçü | Rastgele | Açgözlü | Açgözlü (elektriksiz) | Uyumcu |
|---|---|---|---|---|
| Oyun | 2000 | 2000 | 2000 | 2000 |
| Skor ortalama | 22.2 | 29.9 | 22.2 | 44.4 |
| Skor ortanca (en düşük–en yüksek) | 22 (4–42) | 28 (4–89) | 22 (4–43) | 41 (7–146) |
| Oyun uzunluğu (konan karo) | 40.7 | 44.3 | 40.7 | 60.4 |
| Kusursuz oranı | %0.0 | %0.1 | %0.0 | %11.3 |
| Karo başına görev | 0.003 | 0.019 | 0.004 | 0.045 |
| Enerjili ihtiyaç grubu oranı | %1.1 | %17.3 | %1.1 | %24.6 |
| Hat kısıtıyla geçersiz sınır hücresi (hiçbir dönüşte konamayan / sınır) | %11.6 | %12.5 | %11.6 | %12.6 |
| Hiçbir yere konamayan karo | %0.0 | %0.0 | %0.0 | %0.0 |
| Hat görevi tamamlanma / düşen / sonda açık | %0.3 / %0.5 / %99.2 | %0.7 / %0.3 / %99.0 | %0.3 / %0.3 / %99.4 | %15.7 / %8.3 / %76.0 |
| Skorun elektrikten gelen payı ((skor − elektriksiz) / skor) | %0.7 | %15.7 | %0.7 | %17.2 |
| Tek enerjili grubun üretim payı (ort. / en kötü) | %0.5 / %9.1 | %9.5 / %27.7 | %0.5 / %11.2 | %11.0 / %29.8 |
| Darboğaz: Daire | %23.1 | %23.9 | %23.2 | %22.7 |
| Darboğaz: Üçgen | %26.6 | %25.7 | %26.4 | %26.7 |
| Darboğaz: Kare | %24.2 | %24.5 | %24.6 | %24.6 |
| Darboğaz: Artı | %26.2 | %25.9 | %25.8 | %26.1 |

## Karşılaştırmalar

- Açgözlü − rastgele skor farkı: +7.7 (oran ×1.35). Yerleştirme kararının skora etkisi.
- Elektriği yok sayan / kullanan açgözlü skor oranı: 0.74. 1'e yakınsa elektrik kararı skoru az etkiliyor.
- Uyumcu bot: kusursuz %11.3 (açgözlü %0.1), skor 44.4, oyun uzunluğu 60.4.
- Bütün botlar aynı tohumlarla (aynı destelerle) oynar: karşılaştırmalar eşlidir.
- **Tasarım bulgusu (konsey, Şüpheci):** bir tipin üretimi o tipteki kenarların toplamıdır; nereye konduğu skoru doğrudan yalnızca elektrikle, dolaylı olarak da kusursuz ve görev ödülü karolarıyla (daha uzun oyun) etkiler. Elektriksiz açgözlü bot rastgele botla aynı skoru alır; uyum arayan bot ise kusursuzlarla oyunu uzatıp skoru belirgin artırır.
- Tek enerjili grubun payı (eski ölçü): en büyük enerjili grubun enerji fazlasının toplam üretime oranı; skor en düşük ihtiyaç olduğu için "skorun elektrikten gelen payı" daha doğru ölçüdür.
