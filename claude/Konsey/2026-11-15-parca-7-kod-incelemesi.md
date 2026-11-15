# Konsey oturumu — 2026-11-15 — Parça 7 (M1-1 Tohumlu deste) kod incelemesi

**Tür:** kod incelemesi.
**Katılanlar:** Mimar, Zanaatkâr, Şüpheci. Başkanlık: oturumu yürüten ana asistan.
**Karar:** üçü de **şartlı geçer** (3–0). Engelleyici bulgu yok. Şartlar kapatıldı ya da sonraki parçaların kabul kriterine yazıldı.

## Kapatılan bulgular

| # | Önem | Kim | Bulgu | Sonuç |
|---|---|---|---|---|
| 1 | Yüksek | Mimar, Zanaatkâr | Destenin üreteci (`TileDeck.Random`) dışarı açıktı; başka bir sistem çekerse deste dizisi kayar | Gizlendi. Görevler gibi sistemler ayrı bir üreteç akışı kullanacak (not koda yazıldı) |
| 2 | Yüksek | Zanaatkâr | "Altı hat yok" testi varsayılan ayarla hiç başarısız olamıyordu | Hat 5–5 ve yalnız hat seçilen ayarla test: her karoda 5 hat + 1 Nötr. Ayrıca 2–2 aralığı ve beş element + hat kırpması test edildi |
| 3 | Yüksek | Zanaatkâr | "Her element en az bir kenar alır" testi totolojikti | Yerine "4 ve üzeri, hat yok → en az 4 element; 4/5/6 eşit" testi |
| 4 | Orta | Mimar, Şüpheci | Yay uzunlukları tiplerin seçiliş sırasıyla verildiği için ağır tipler uzun, Şimşek kısa yay alıyordu | Uzunluklar karıştırılmış sırayla veriliyor; tip ile uzunluk arasındaki bağ koptu |
| 5 | Orta | Şüpheci, Zanaatkâr | Yer yetmezse bütün bölünmeler birleşiyordu; özyineleme okunmuyordu | Yalnızca çakışan parça birleşiyor; özyineleme kalktı. Gerçekleşen bölünme oranı ölçülüyor (%2–10 aralığı; 5–6 kenarlık yay bölünemez). GDD'ye not edildi |
| 6 | Orta | Mimar | `DeckRemaining` eldeki karoyu saymıyor; oyun başında 39 görünüyordu | `TilesLeft` eklendi (deste + el = başta 40); arayüz bunu gösterecek |
| 7 | Orta | Şüpheci, Zanaatkâr | Inspector'da geçersiz ayar oyunu başlatmıyordu | `OnValidate` düzeltir ve uyarır; `Begin` hatayı günlüğe yazıp varsayılanlara düşer |
| 8 | Orta | Zanaatkâr | Ağırlıklı seçim iki kez yazılmıştı | Tek yardımcı (`PickWeighted`) |
| 9 | Orta | Mimar, Zanaatkâr | Altın değer testi yoktu | Varsayılan tohumla ilk beş karonun anahtarı sabitlendi |
| 10 | Düşük | Şüpheci | Ağırlık toplamı taşabilirdi | Ağırlık başına üst sınır 10000 |
| 11 | Düşük | Zanaatkâr | Hata mesajında yanlış parametre adı; "4 ve üzeri" için sihirli sayı | Düzeltildi; sınırlar sabitlerden türetiliyor |
| 12 | Düşük | Şüpheci | Deste bitince yeniden başlama yolu yok | R tuşu aynı tohumla yeniden başlatır (oyun sonu Parça 9'da) |

## Sonraki parçalara taşınanlar

- **Tıkanma (Şüpheci, Parça 8'e).** Hat kısıtı gelince elde hiçbir yere konamayan karo kalabilir; alta gönderme Parça 11'de geliyor. Parça 8 ile 11 arasında oyun yumuşak kilitlenebilir. Backlog M1-2'ye kabul kriteri eklendi: çok tohumlu benzetimle kilitlenme oranı ölçülür ve Parça 11'e kadar geçici bir çıkış (R ile yeniden başlama yeterli değilse) konseye getirilir.
- **Peek arayüzde değil (Mimar, Parça 10'a).** "Sıradaki iki karo" için `ITileSource`'a ya da oturuma bakış yolu eklenecek.
- **`NoHand` haritanın sonuç türünde (Mimar, Zanaatkâr, Parça 9–10'a).** Oturum eylemleri için ayrı bir sonuç türüne taşınacak.
- **Üreteç sürümü (Şüpheci).** `NextInt` bu parçada üst bitlerden alınacak biçimde değişti; eski tohumlar başka karolar verir. Kayıt yok, zarar yok. Bundan sonra üreteç değişikliği altın değer testini bozar ve karar kaydına yazılır.
- **"4 ve üzeri" aralığı yapılandırmada değil (Mimar).** Şimdilik sabitlerden türetiliyor; M4 denge ayarında gerekirse GameConfig'e taşınır.

## Geliştiricinin GDD yorumları (Ege'nin onayına sunuldu)

1. "4 ve üzeri" tip: 4, 5 ya da 6 eşit olasılık.
2. "%10 olasılıkla bir yay ikiye bölünür": her element yayı ayrı ayrı %10; parçalar arasında en az bir kenar kalır, yer yoksa birleşir (gerçekleşen oran daha düşük).
3. Hat kenarları yaylar dizildikten sonra boş kenarlardan seçilir; beş element ve hat birlikte gelirse hat 1'e kırpılır.

## Sonuç

Testler 158/158 yeşil. Parça, Ege'nin Play modunda denemesine hazır.
