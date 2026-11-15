# Konsey oturumu — 2026-11-15 — Parça 10 (M1-5 Temel arayüz, M1-6 Geri alma) kod incelemesi

**Tür:** kod incelemesi.
**Katılanlar:** Mimar, Zanaatkâr, Şüpheci. Başkanlık: oturumu yürüten ana asistan.
**Karar:** üçü de **şartlı geçer** (3–0). Gerçek bir hata bulunmadı. Şartlar kapatıldı; alta göndermeyle ilgili olanlar Parça 11'in kabul kriterine yazıldı.

## Kapatılan bulgular

| # | Önem | Kim | Bulgu | Sonuç |
|---|---|---|---|---|
| 1 | Orta | Mimar, Zanaatkâr, Şüpheci | Denetleyici boşalan hücreyi geçici bir abonelikle yakalıyordu; geri alma başka yoldan (ör. ileride bir düğme) çağrılırsa karo ekranda kalırdı | Denetleyici `MoveUndone`'a oturum başında kalıcı abone; görünüm olaydan yenilenir; test: oturum doğrudan geri alınınca da karo kalkıyor |
| 2 | Orta | Mimar | Geri alma kaydı ve olay imzası yalnızca yerleştirmeye göreydi; alta gönderme (Parça 11) sığmazdı | `UndoKind` (şimdilik `Place`) ve `UndoReport` (tür, hücre, geri alınan ödüller, geri çıkan ödül karoları); `TryUndo(out UndoReport)` |
| 3 | Orta | Mimar | Deste geri yüklemesi "liste yalnızca sona eklenir" varsayımına dayanıyordu ama yazılı değildi | Değişmez `TileDeck.RestoreState`'te yazıldı; ileriki bir durum da reddediliyor (test) |
| 4 | Orta | Zanaatkâr | Kusursuz hamlenin geri alınması yalnızca yapay kaynakla sınanıyordu; ödül karosunun aynılığı oturum düzeyinde sınanmıyordu | Gerçek deste ve varsayılan ayarlarla kusursuz hamle aranıyor (her aday koy–geri al ile); geri al → yeniden koy aynı durum ve aynı ödül karosu |
| 5 | Orta | Zanaatkâr | Değişmez denetimi ödül alan hücreleri, destenin tamamını görmüyordu | Anlık görüntüye ödüllü hücreler ve destenin tamamı (sona eklenen ödüller dahil) eklendi |
| 6 | Düşük | Zanaatkâr, Şüpheci | Aynı ödül listesi hem raporda hem geri alma kaydındaydı | Kayıt kendi kopyasını tutuyor |
| 7 | Düşük | Zanaatkâr | Son karo kusursuz olup oyunu sürdürünce geri alma sınanmıyordu | Test: geri alınır, el son karoya döner, ödül karosu çıkar |
| 8 | Düşük | Zanaatkâr, Şüpheci | Arayüzün geri almadan sonra sayacı ve önizlemeyi yenilediği sınanmıyordu | Test eklendi ("Kalan 4", iki önizleme) |
| 9 | Düşük | Mimar, Zanaatkâr | Önizleme değişikliği görünen metne gizli bir anahtarla ekleniyordu | Ayrı alan; `ShownText` yalnızca görünen metin |
| 10 | Düşük | Şüpheci | Yeni oturumda önizleme silinmiş bir mesh'le kalabilirdi | `Attach` her şeyi yeniden çizer |
| 11 | Düşük | Şüpheci | Sınırsız destede boş "Kalan" yazıyordu; geri almada konsol sayacı yenilenmiyordu | Sınırsızda sayaç gizli; geri almada sayaç yazılıyor |
| 12 | Düşük | Mimar | Arayüz haritanın görünümünü denetleyicinin nesnesinden arıyordu | `PlacementController.MapView` |
| 13 | Düşük | Mimar | `HexMap.TryRemove` ortadan karo kaldırırsa harita bağlantısız kalabilir | Belgede: yalnızca son yerleştirmenin geri alınması için |

## Ege'nin denemesi gerekenler

- **Ctrl+Z (Şüpheci):** Editörde Play modundayken Ctrl+Z, oyundaki geri almayla birlikte editörün kendi geri almasını da tetikleyebilir. Oyunda **Z** yeterli; Ctrl+Z bir kez denenmeli.
- **Tuş düzeni (Şüpheci):** Z tuşu fiziksel konuma bakar; Türkçe Q'da doğru, F klavyede başka harfe denk gelir. Tuş atama M3'te; Backlog'a not düşüldü.

## Parça 11'e taşınanlar

- Alta gönderme geri alma kaydına yeni bir tür olarak eklenir (`UndoKind`); ortak kısım (deste, el, dönüş) aynı kalır, kalan hak türe özgü kısma girer (Mimar).
- Alta gönderme deste değişmezine uyar: eli sona ekler; ücretli kullanım karo silmez, sıradakini atlar (Mimar). Test: alta gönder → geri al → durum aynı.
