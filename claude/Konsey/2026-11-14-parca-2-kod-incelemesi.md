# Konsey oturumu — 2026-11-14 — Parça 2 (M0-1 Altıgen koordinat sistemi) kod incelemesi

Tür: kod incelemesi
Katılanlar: Başkan (oturumu yürüten ana asistan), Mimar, Zanaatkâr, Şüpheci
İncelenen: `Core/Hex/HexDirection.cs`, `Core/Hex/HexCoord.cs`, `Core/Hex/HexLayout.cs`, `Tests/EditMode/HexCoordinateTests.cs`. Üyeler dosyaları kendileri tam okudu.

## Bulgular

| # | Önem | Dosya | Bulgu | Kim | Sonuç |
|---|---|---|---|---|---|
| 1 | Yüksek | `HexLayout.cs` | NaN ya da sonsuz dünya noktası (ör. düzleme paralel fare ışını) sessizce yanlış hücre döndürür; `(int)NaN` platforma göre farklıdır | Şüpheci (yüksek), Mimar ve Zanaatkâr (orta/düşük) | **Düzeltildi:** `TryWorldToCell` eklendi; sonlu olmayan ya da 10⁹'u aşan koordinatta false döner. `WorldToCell` bu durumda ArgumentException fırlatır |
| 2 | Yüksek | `HexLayout.cs` | `default(HexLayout)` kurucuyu atlar, boyut 0 olur, sıfıra bölme | Şüpheci (yüksek), Mimar ve Zanaatkâr (orta) | **Düzeltildi:** iki dönüşüm de boyut geçersizse InvalidOperationException fırlatır |
| 3 | Orta | `HexLayout.cs` | `AwayFromZero` tam sınırdaki noktayı işarete göre farklı yöne yuvarlar | Zanaatkâr, Mimar | **Düzeltildi:** `Floor(x + 0.5)` |
| 4 | Orta | testler | Köşe bölgesi, uzak hücrede merkez dışı nokta, tam kenar/köşe kararlılığı, NaN ve default denenmiyor | Şüpheci, Zanaatkâr | **Düzeltildi:** beş yeni test |
| 5 | Orta | `HexDirection.cs` | Karo döndürme için yön döndürme yardımcısı yok | Mimar | **Eklendi:** `RotateClockwise(yön, adım)`, negatif adım destekli, testli |
| 6 | Düşük | `HexCoord.cs` | `(Q*397)^R` hash'i kolay çakışıyor | Mimar, Şüpheci | **Düzeltildi:** `HashCode.Combine` |
| 7 | Düşük | `HexLayout.cs` | `ToString` kültüre duyarlı | Mimar | **Düzeltildi:** InvariantCulture |
| 8 | Düşük | `HexCoord.cs` | `Neighbors()` her çağrıda dizi ayırıyor | Üçü | **Not edildi:** sıcak yollarda `Neighbor(yön)` döngüsü kullanılacak (Parça 12–13) |
| 9 | Düşük | `HexCoord.cs` | Küp mesafesi (`Distance`) yok | Mimar | **Ertelendi:** ihtiyaç doğunca |
| 10 | Düşük | entegrasyon | Unity tarafında float hassasiyeti orijinden çok uzakta düşer | Şüpheci | **Not edildi:** Parça 6 (kamera) ve sonrası; gerekirse kayan orijin |
| 11 | Düşük | `HexCoord.cs` | `readonly` alanlar Unity'de serileştirilmez | Zanaatkâr | **Not edildi:** kayıt ilk sürümde yok; gerekirse DTO |

## Karar

Engelleyici bulgu yok; iki yüksek bulgu düzeltildi. Üç üye de "QA'e geçebilir" dedi (3–0).

Ege'ye götürülen: yok.
