# Konsey oturumu — 2026-11-14 — Parça 3 (M0-2 Karo veri modeli) kod incelemesi

Tür: kod incelemesi
Katılanlar: Başkan (oturumu yürüten ana asistan), Mimar, Zanaatkâr, Şüpheci
İncelenen: `Core/Tiles/EdgeType.cs`, `Core/Tiles/Tile.cs`, `Tests/EditMode/TileModelTests.cs` (bağlam: `Core/Hex/HexDirection.cs`). Üyeler dosyaları kendileri tam okudu.

## Bulgular

| # | Önem | Dosya | Bulgu | Kim | Sonuç |
|---|---|---|---|---|---|
| 1 | Yüksek | `Tile.cs` | Tile kimlik değildir: aynı dizilişteki iki karo eşit. Görev, "ödül bir kez" ya da geri alma Tile'a anahtarlanırsa iki karo tek sayılır | Şüpheci (yüksek), Mimar (orta) | **Tasarım kuralı olarak kapatıldı:** belgeye yazıldı; karar kaydına konsey kararı olarak işlendi. Bu durumlar koordinata (HexCoord) ya da destedeki sıraya bağlanır |
| 2 | Yüksek | `Tile.cs` | `default(Tile)` tamamı Regolit, iniş modülüyle aynı; boş hücreyle karışabilir | Şüpheci (yüksek), Mimar (orta) | **Tasarım kuralı olarak kapatıldı:** belgeye ve karar kaydına yazıldı. Haritada boşluk yalnızca TryGetValue ile sorulur; iniş modülü (0, 0) koordinatından tanınır. Parça 4'te "boş komşu eşleşme sayılmaz" testi yazılacak |
| 3 | Orta | `Tile.cs` | `HashCode.Combine` süreç başına rastgele tohumlu; kayıt ya da tohumla karışırsa determinizmi bozar | Şüpheci, Mimar | **Düzeltildi:** 18 bitlik deterministik `PackedKey` (kenar başına 3 bit), `FromPackedKey`; hash artık `PackedKey` |
| 4 | Orta | testler | K2 dizilişlerin konumunu doğrulamıyordu (yalnızca sayım) | Zanaatkâr | **Düzeltildi:** her diziliş girişle birebir karşılaştırılıyor |
| 5 | Düşük | testler | K1'de Regolit için arka plan aynıydı; bağımsızlık ölçülmüyordu | Zanaatkâr | **Düzeltildi:** farklı arka plan, diğer beş kenarın değişmediği kontrolü |
| 6 | Düşük | `Tile.cs` | Geçersiz yönde hata parametre adı yanlıştı | Zanaatkâr | **Düzeltildi:** yön doğrulaması ayrı, testli |
| 7 | Düşük | testler | Geçersiz tip yalnızca ilk kenarda; `CountOf` ve `FromEdges` elemanı denenmiyordu | Şüpheci | **Düzeltildi** |
| 8 | Düşük | `EdgeType.cs` | `IsDefined` enum'un 0'dan boşluksuz olduğunu varsayıyor | Şüpheci, Mimar | **Testle korundu:** değerlerin 0..6 olduğu doğrulanıyor |
| 9 | Düşük | testler | K6 testi asıl güvenceyi (readonly struct) belgelemiyordu | Mimar, Zanaatkâr | **Düzeltildi:** açıklama eklendi |
| 10 | Düşük | `Tile.cs` | Döndürme satırları tekrarlı | Zanaatkâr | **Düzeltildi:** `n` sabiti |

## Karar

Engelleyici bulgu yok. İki yüksek bulgu kodda hata değil, sonraki parçalar için mimari kuraldır; belgeye ve karar kaydına işlendi. Üç üye de "QA'e geçebilir" dedi (3–0).

Ege'ye götürülen: yok.
