# Konsey oturumu — 2026-11-14 — Parça 4 (M0-3 Sonsuz harita) kod incelemesi

Tür: kod incelemesi
Katılanlar: Başkan (oturumu yürüten ana asistan), Mimar, Zanaatkâr, Şüpheci
İncelenen: `Core/Map/HexMap.cs`, `Tests/EditMode/HexMapTests.cs`, `Core/Hex/HexCoord.cs` (hash deterministik yapıldı), `Tests/EditMode/HexCoordinateTests.cs`. Üyeler dosyaları kendileri tam okudu.

## Bulgular

| # | Önem | Dosya | Bulgu | Kim | Sonuç |
|---|---|---|---|---|---|
| 1 | Yüksek | `HexMap.cs` | `CheckPlacement(hücre)` karoyu almıyor; Parça 8'de bant kısıtı ve dönüşe göre vurgu için imza kırılırdı | Mimar | **Düzeltildi:** `CheckPlacement(hücre, karo)`; M0'da karo sonucu etkilemez |
| 2 | Orta | `HexMap.cs` | Sınır kümesi (HashSet) dışarı canlı açılıyordu; türe dönüştürülüp değiştirilebilir, dolaşırken yerleştirme hata verir | Üçü | **Düzeltildi:** salt okunur görünüm; `GetFrontierSorted()` sıralı kopya, `IsFrontier()`; belgeye "dolaşırken yerleştirme yapılmaz" yazıldı |
| 3 | Orta | `HexCoord.cs` | Hash yorumu "sıra her çalıştırmada aynı" diye fazla söz veriyordu | Üçü | **Düzeltildi:** çekirdek dolaşma sırasına güvenmez; sıra önemliyse sıralı kopya |
| 4 | Orta | `HexMap.cs` | Geri alma için silme yolu yok | Mimar, Şüpheci | **Parça 10'a not:** silinen hücre sınıra döner, başka dolu komşusu kalmayan boş komşular sınırdan çıkar, iniş hücresi silinmez; kaba kuvvet karşılaştırmalı test |
| 5 | Düşük | `HexMap.cs` | `Placed` adı kontrolde yanıltıcı | Mimar | **Düzeltildi:** `Ok`; Parça 8'de `ConveyorMismatch` eklenecek |
| 6 | Düşük | testler | M2'de sınır kümesi değişmezliği, sayaç testinde dönüş değerleri, çok büyük koordinat, sabit hash değeri denenmiyordu | Zanaatkâr, Şüpheci, Mimar | **Düzeltildi** |
| 7 | Düşük | `HexMap.cs` | Kullanılmayan `using System` | Mimar, Zanaatkâr | **Düzeltildi** |
| 8 | Düşük | mimari | Olay bildirimi haritada değil, oyun oturumunda (Parça 9) olmalı | Mimar | **Not edildi** |
| 9 | Düşük | `HexCoord.cs` | int sınırında komşu hesabı taşar | Zanaatkâr, Şüpheci | **Belgelendi:** oyunda ulaşılamaz |

Not: Zanaatkâr ve Şüpheci, Tile'ın sınıf olabileceği ihtimaline karşı null/paylaşılan nesne riskini koşullu yazdı. Tile değer tipi (readonly struct) olduğu için bu risk yok.

## Karar

Engelleyici bulgu yok; tek yüksek bulgu düzeltildi. Üç üye de "QA'e geçebilir" dedi (3–0).

Ege'ye götürülen: yok.
