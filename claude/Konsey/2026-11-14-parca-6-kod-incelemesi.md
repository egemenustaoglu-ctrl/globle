# Konsey tutanağı — Parça 6 kod incelemesi (M0-5 Döndürme ve yerleştirme, M0-6 Kamera)

Tarih: 2026-11-14. Tür: kod incelemesi. Katılan: Mimar, Zanaatkâr, Şüpheci. Başkan: tutanağı yazdı, oy kullanmadı.

## Sonuç

**Şartlı onay, 3–0.** Engelleyici bulgu yok. Şartlar (uzaktan yerleştirme ve çift tıklama) koda işlendi, Unity'de doğrulandı. Testler 130/130. QA sonucu: `claude/QA/M0-5.md`.

## Üyelerin doğruladıkları

- **Mimar:** derleme hatası yok; denetçi kural kararı vermiyor, geçerliliği harita söylüyor; `Update` yalnızca girdi okuyor; determinizm testleri doğru.
- **Zanaatkâr:** derleme hatası yok; testleri elle çalıştırdı, hepsi geçmeli; Parça 5'in şekil testleri yeni kaya ve panelle de geçiyor.
- **Şüpheci:** değişmez ilkeler korunuyor; üreteç platformdan bağımsız; kapsam dışı bir şey sızmamış; her karede sınırı taramanın maliyeti ihmal edilebilir.

## Bulgular ve yapılanlar

| Önem | Bulgu | Kim | Yapılan |
|---|---|---|---|
| Yüksek | Uzaklık sınırı yok: ekranın neresine tıklanırsa tıklansın en yakın hücreye karo konuyor; geri alınamıyor | Şüpheci, Mimar | `FrontierPicker`'a uzaklık eşiği eklendi (1,25 altıgen boyutu); eşik dışında el gizlenir ve tıklama işlemez |
| Yüksek | Çift tıklama görülmemiş karoyu yan hücreye koyabiliyor | Şüpheci | Yerleştirmeden sonra imleç 6 piksel oynamadan yeni yerleştirme kabul edilmiyor; süreye bağlı değil |
| Orta | Orta tuşla kamera sürüklenirken sol tık karo koyuyor | Şüpheci | Orta tuş basılıyken döndürme ve yerleştirme yok |
| Orta | Tekerlek her karede bir çentik sayıyor; aygıta ve kare hızına bağlı | Şüpheci, Mimar, Zanaatkâr | Çentik değeri Unity'de ölçüldü (çentik başına 1); değer doğrudan kullanılıyor, karede en çok 3 çentik |
| Orta | Kaydırmanın sınırı ve geri dönüş yolu yok | Şüpheci | Home tuşu başlangıç görünümüne döndürüyor. Sınır eklenmedi |
| Orta | Ekran → hücre zinciri ve tıklama eşlemesi test edilmiyor | Zanaatkâr | İkisi de sahneden bağımsız fonksiyonlara çıkarıldı ve test edildi (eğik kamera ışını, tuş kuralları) |
| Orta | `snapDistance` 1'in altına inebiliyor; hücrenin köşesinde el kaybolur | Zanaatkâr | Alt sınır 1; köşe testi eklendi |
| Orta | Eldeki karo hedef hücrenin halkasını kapatıyor | Şüpheci | El alçaltıldı (0,3 → 0,18). QA: halka kısmen kapanıyor ama hücre anlaşılıyor |
| Düşük | Aynı karede sağ ve sol tık: görülmeyen yön konuyor | Şüpheci | Yalnızca döndürme işleniyor |
| Düşük | Görünüm, haritadaki karodan değil eldeki kopyadan çiziliyor | Mimar | Yerleşen karo haritadan okunup çiziliyor |
| Düşük | Boyut 0 ya da çentik NaN iken yakınlaştırma NaN verebilir | Zanaatkâr | Korundu; testi eklendi |
| Düşük | Tohum iki yerde yazılı; kamera atanmamışsa sessiz kalıyor; kare takılmasında kamera sıçrıyor | Zanaatkâr, Şüpheci | Tek sabit; uyarı; kare süresi 0,1 sn ile sınırlı |
| Düşük | Eşitlik testi r dalını sınamıyor; köşe testi yanlış yöne bakıyor | Zanaatkâr, Mimar | Testin adı ve köşe yönü düzeltildi; belge "tam eşitlik" diyor |

## Yapılmayanlar (bilerek ertelendi)

- **Mesh önbelleğinin büyümesi (Şüpheci):** her döndürme yeni bir mesh'i kalıcı olarak önbelleğe koyuyor. Işık mesh'e gömülü olduğu için nesneyi döndürmek çözüm değil. Uzun oturumda ölçülmedi; M1'de değerlendirilecek.
- **Her karede sınır taraması ve küçük bellek tahsisi (Mimar):** maliyet düşük; harita büyüyünce önbelleğe alınır.
- **Harita nesnesi döndürülürse imleç düzlemi yanlış olur (Mimar):** harita döndürülmüyor; varsayım belgelendi.
- **Palet değişince halka mesh'i yenilenmiyor (Mimar, Şüpheci).**
- **`Session` dışarıya değiştirilebilir açık; aynı (q, r) sıralaması üç yerde yazılı; `SampleMapBootstrap` ölü kod (Zanaatkâr).**
- **Kaydırma sınırı; reddedilen yerleştirmede görsel geri bildirim; her oyunda yeni tohum (Şüpheci).**

## Sonraki parçalara notlar

1. Parça 7: `ITileSource.Next()` tükenmeyi bildiremiyor; `TryDraw` ve kalan sayı gerekir. Karıştırmada üretecin üst bitleri kullanılmalı (düşük bitler zayıf) ve Fisher–Yates uygulanmalı. Üretecin durumu okunup yazılabilir olmalı (geri alma için).
2. Parça 8: vurgu `CheckPlacement(hücre, eldeki karo)` sonucuna göre renklenmeli ve her döndürmede yenilenmeli. Seçici yalnızca geometri kalmalı.
3. Parça 9: oturum haritayı salt okunur vermeli; `TilePlaced` olayı gelince denetçideki çizim çağrıları kalkar.
4. Parça 10: rastgele kaynak geri sarılamıyor; hamle günlüğü ve "karoyu geri koy" gerekir.
5. Arayüz gelince tıklamaların arayüzün içinden geçmemesi sağlanmalı.

## Usul notu

Üç üye de aynı modelle çalıştı. Zanaatkâr, uzaklık eşiği ve çift tıklama korumasından sonraki sürümü; Mimar ve Şüpheci önceki sürümü inceledi. Tekerlek düzeltmesinin son hâlini ve girdi kurallarının ayrı fonksiyona çıkarılmasını hiçbir üye görmedi.
