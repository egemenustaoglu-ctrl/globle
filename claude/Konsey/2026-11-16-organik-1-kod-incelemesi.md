# Konsey — Organik-1 kod incelemesi (2026-11-16)

Katılımcılar: Mimar, Şüpheci, Zanaatkâr. Kritik bulgu yok. Hepsi işlendi; işlenmeyenler gerekçeli.

| Bulgu | Kim | Önem | Ne yapıldı |
|---|---|---|---|
| j = 0 eşdeğerlik testi kendini kendisiyle karşılaştırıyordu (hiç kırılamaz) | Şüpheci | Yüksek | Değişiklik öncesi koddan alınmış parmak izleriyle altın mesh testi |
| Taşma testi boşluksuz hücreye bakıyordu; çok dilimli sembol odası dilim sınırını, hat ucu eğik kenarı hesaba katmıyordu | Şüpheci, Mimar, Zanaatkâr | Yüksek | Test gövdeye ve bloğun kendi dilimlerine karşı, 3 tohum; oda bölge sınırına uzaklıkla; hat şeridi kenar doğrusunda biten dörtgen. Test ilk koşuda dar dilimde sembol taşmasını yakaladı → organikte alt boyut sınırı kaldırıldı, kontur hesaba katılarak sığdırma |
| Tohum Q ile aynı XOR'a giriyordu (komşu tohumlar aynı deseni verir) | Şüpheci, Mimar | Orta | Tohum ayrı karıştırılıyor; altın değerler bağımsız yeniden hesaplandı |
| `TryLocate` kenar üstünde sessizce yanlış hücre | Şüpheci | Orta | Hiçbiri içermezse kenarına en yakın aday; ortak kenar üstü testi |
| UnitOffset ve dünya konumu için altın değer yok | Zanaatkâr | Önemli | Reddetme yolu dahil 4 altın kayma + dünya konumu testi |
| Boşluk üç kez hesaplanıyor, iki kez uygulanma tuzağı | Zanaatkâr, Mimar | Orta | `Build` gövdeyi bir kez hesaplar, iç yardımcılara verir |
| Plandaki eksik testler (12° sapma, doğrulama, 1e-9) | Zanaatkâr, Mimar | Orta | Eklendi |
| `Inset` sonucu doğrulanmıyor | Mimar, Şüpheci | Düşük | Bozulursa InvalidOperationException; testli |
| CornerKey ayrı dosya, `Seed` özellik, `Unit` sabiti, kullanılmayan `RegularWithRadius`, `CopyCorners` | Zanaatkâr, Mimar | Küçük | Yapıldı |
| `FromCorners` gereksiz kopya, GC | Zanaatkâr | Orta | **Ertelendi:** asıl maliyet mesh üretimi; Organik-2'de hover LRU'su ve "FromField yalnızca hücre değişince" kuralı testle sabitlenecek |
| Dikiş float'ta ulp düzeyinde | Şüpheci | Düşük | Boşluk > 0 olduğu sürece görünmez; not edildi |
| `Hash`/`UnitOffset` genel API | Mimar | Düşük | **Bırakıldı:** projede InternalsVisibleTo yok; testler genel API'yi kullanıyor |
| Alanın nerede yaşayacağı, şekil tohumu | Mimar | — | Organik-2'nin ilk işi |