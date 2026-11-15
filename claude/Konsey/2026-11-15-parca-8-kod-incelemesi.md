# Konsey oturumu — 2026-11-15 — Parça 8 (M1-2 Kenar uyumu ve hat kısıtı) kod incelemesi

**Tür:** kod incelemesi.
**Katılanlar:** Mimar, Zanaatkâr, Şüpheci. Başkanlık: oturumu yürüten ana asistan.
**Karar:** üçü de **şartlı geçer** (3–0). Engelleyici bulgu yok. Şartlar kapatıldı.

## Kapatılan bulgular

| # | Önem | Kim | Bulgu | Sonuç |
|---|---|---|---|---|
| 1 | Yüksek | Şüpheci | Kapalı hücrenin üstüne gelince oyuncu bunu görmüyordu: el ⊘ işaretini örtüyor, tıklama sessizce reddediliyordu; önizlemede hat çakışması zararsız uyumsuzlukla aynı çiziliyordu | El kapalı hücrede %70'e küçülür, ⊘ görünür kalır. `EdgeFit.TrackBlocked` eklendi; önizlemede çapraz çizgiyle ayrı çizilir. Reddedilen tıklama konsola "Buraya konamaz…" yazar |
| 2 | Orta | Mimar | Kural iki yerde (CheckPlacement ve GetEdgeFits) yazılmıştı | Tek tanım: `HexMap.FitAt`; ikisi de onu kullanıyor |
| 3 | Orta | Zanaatkâr, Şüpheci | Tıkanma eşiği (%50) koruma işi görmüyordu; tek ve iyimser oyuncu modeli | Rastgele oyuncu 1000 oyun; "kirletici" oyuncu (açık hat ucunu en çoğa çıkaran) 40 ve 120 karoluk 300'er oyun. Eşik %5. Sonuç: hepsinde 0 tıkanma |
| 4 | Orta | Zanaatkâr | "Vurgu yalnızca gösterim" kriterinin davranış testi yoktu | Kapalı hücreye tıklama: harita, el ve oturum değişmez |
| 5 | Orta | Zanaatkâr, Mimar | `IsBlocked` mesh referansına bakıyordu; her işarette `GetComponent` | Kapalı hücre kümesi ve önbelleğe alınmış MeshFilter'lar |
| 6 | Orta | Mimar | Kusursuzluk (Parça 9) her hamlede 7 dizi ayıracaktı | `GetEdgeFits(cell, tile, into)` bellek ayırmayan biçim; dolu hücrede de çalıştığı belgelendi |
| 7 | Düşük | Mimar | Görünüm yalnızca `TrackMismatch`'e bakıyordu | `!= Ok` |
| 8 | Düşük | Şüpheci, Zanaatkâr | Hover her karede iki dizi ayırıyordu; önizleme anahtarı yüksekliği içermiyordu; ölü alan | Hücre/el/dönüş değişmediyse çizim atlanır; yükseklik anahtarda; ölü alan silindi |
| 9 | Düşük | Şüpheci | Deste bitince bütün sınır açık görünüyordu | Elde karo yokken işaret gösterilmez |
| 10 | Düşük | Zanaatkâr | Halka çizimi iki kez yazılmıştı; testlerde kaynaklar try dışında; hat–hat uyumu ve döndürmeden sonraki kapalı hücre test edilmiyordu | `AddHexRing`, `AddSlash`; kaynaklar try içinde; testler eklendi |
| 11 | Düşük | Şüpheci | Önizleme çubuğu başlangıç karosunun üstüne taşıyordu | Çubuklar kenarın daha içinde (0,82 → 0,7) |

## Reddedilen öneri

- **"Hiçbir dönüşte konamayan hücre" ayrımı ya da "hiçbir yerde yer yok" uyarısı (Şüpheci).** Ege'nin kararı (GDD 3): oyun, karonun hiçbir yere konamadığı sonucunu çıkarmaz. Vurgu yalnızca mevcut dönüşü gösterir. Ölçümde tıkanma görülmediği için gerek de yok.

## Sonuç

Testler 170/170 yeşil. QA görüntüleri: `QA-Captures/5-hat-kisiti.png`, `6-hat-celiskisi.png`.
## Sonradan (Ege'nin kararı, 2026-11-15)

Kenar uyumu önizlemesi tamamen kaldırıldı. Ege: hatalı kenar yoktur, yalnızca puan veren ve vermeyen kenar vardır; önizleme çubukları sembollerin üstüne biniyordu. Bulgu 1, 8 ve 11'in önizlemeyle ilgili kısımları geçersiz. Kapalı hücrede küçülen el ve konsol mesajı kalır.
