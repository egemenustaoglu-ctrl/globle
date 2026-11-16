# Konsey oturumu — 2026-11-16 — Parça 15–16 (M2-5 İhtiyaç arayüzü, M3-1 Büyütme görevi) kod incelemesi

**Tür:** kod incelemesi (Ege'nin kararıyla iki parça birlikte).
**Katılanlar:** Mimar, Zanaatkâr, Şüpheci. Başkanlık: oturumu yürüten ana asistan.
**Karar:** üçü de **şartlı geçer**. Durumu bozan bir hata bulunmadı. Üç kural sorusu Ege'ye götürüldü ve karara bağlandı; şartlar kapatıldı.

## Ege'ye götürülen sorular ve kararlar

| Soru | Kim | Karar |
|---|---|---|
| Görevli karo alta gönderilip geri gelince hedef | Şüpheci (alta göndermeyle görev saklama) | Yeniden hesaplanır |
| Görevsiz karo geri gelince yeni zar | Mimar (ikinci görev şansı) | Atılmaz |
| Grubu hedefe ulaşmadan kapanan görev | Şüpheci (olasılığı kalıcı düşürüyordu) | Düşer, ceza yok |

## Kapatılan bulgular

| # | Önem | Kim | Bulgu | Sonuç |
|---|---|---|---|---|
| 1 | Yüksek | Zanaatkâr | Kapalı grubun hedefte sayılmaması, tabanın çekiliş anında artması, bloğun eşit seçilmesi ve zarın %15'e uyması sınanmıyordu | Dört test eklendi (4000 tohumla oran ve eşitlik) |
| 2 | Orta | Mimar, Zanaatkâr, Şüpheci | Önizleme anahtarı her karede bellek ayırıyordu; önizleme her yenilemede yeniden hesaplanıyordu | Alan alan karşılaştırma; önizleme yalnızca eldeki karo başka hücreye geçince ya da dönünce |
| 3 | Orta | Zanaatkâr | Geri alma raporu görev ödülünü saymıyordu | Geri çıkan karolara görev ödülü de dahil |
| 4 | Orta | Zanaatkâr | Görev testleri başka bir test sınıfının iç kaynağına bağlıydı | Test kaynağı ayrı dosyada |
| 5 | Orta | Mimar, Zanaatkâr | HUD büyüyordu; "önizleme" adı sıradaki karolar ile ihtiyaç önizlemesi için iki anlamda kullanılıyordu | Panel metinleri ``HudText``'te; sıradaki karolar ""upcoming"" adını aldı |
| 6 | Düşük | Mimar | "Gönderilen karo sona eklenir" ayrıntısına dayanan arayüz | Gönderim yeni girdiyi açıkça döndürüyor; fazladan alan kaldırıldı |
| 7 | Düşük | Mimar | Ondalıklı olasılık (platform farkı riski) | Milyonda bir, tam sayı |
| 8 | Düşük | Mimar | Görev arayüzü için hücre ve dönmüş kenar gerekecek | Görev haritaya bağlanınca hücreyi ve kenarı da saklıyor |
| 9 | Düşük | Şüpheci | Panel genişliği "+n" ile zıplıyordu | En dar genişlik sabit |
| 10 | Düşük | Zanaatkâr | Tekrarlanan tür adları, sihirli sayılar, bayat belge | Tek kaynak; düzeltildi |

## Sonraya kalanlar

- **Parça 17'nin ilk adımı (Mimar 6):** görev akışı zar → tür seçimi → hedef olarak ayrılır; tamamlanma türe göre; bağlantı genelleşir (hat düğümü, enerji, kapalılık). Bu parçada yalnızca hat taşıyan karoya görev gelmiyor; Parça 17'de gelecek.
- **Parça 18 (Şüpheci 1):** görevin karonun hangi bloğunda olduğu ve haritadaki yeri karo üstünde gösterilecek. Şimdilik yalnızca panelde.
- **Ege bilsin (Şüpheci 4):** sıradaki görev zarı geri almada aynı kalıyor; oyuncu yerleştirip görevi görüp geri alarak hedefi etkileyebilir. Kabul edilebilir bulundu.
- **Mimar 4 / Şüpheci 6:** önizleme ve yerleştirmede başka bir hata olursa deneme çerçevesinin açık kalması teorik bir risk; şimdilik ``CheckPlacement`` bunu engelliyor.