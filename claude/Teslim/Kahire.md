# Teslim notu — Kahire beşgenine geçiş

Tarih: 2026-11-19. Ege'nin isteği: "beğendim prototipi oyuna entegre et, tüm yenilikleri yap". Kararlar: altıgen tamamen kalksın; biçim kar kare duali (kısa tabanlı); ayna olmasın; organik kıvrım Kahire'ye uyarlansın.

Dal: `kahire` (main'e henüz birleşmedi).

## Ne değişti

- **Izgara:** Altıgen kalktı. Hücre artık `CellCoord(X, Y, K)`: kafes konumu ve dört yönelimden biri (K = 0..3, 90°'lik dönüşler). Her hücrenin beş komşusu var. Kenar 0 kısa taban, 1–4 uzun kenarlar; hücrenin kendi çerçevesinde saat yönünde numaralı. Karşı kenar her yönelimde aynı: 0 ↔ 0, 1 ↔ 2, 3 ↔ 4. Beşgenin alanı eski altıgeninkiyle aynı, karolar aynı boyda görünür.
- **Karo:** Beş kenarlı (paketli anahtar 15 bit). Üretim: "4 ve üzeri" kovası 4 ya da 5 tip; hat kenarı en çok 4; yay bölünmesi 2–3 kenarlık yaylarda olur.
- **Döndürme:** Şekil yerinde kalır, kenar içeriği bir kenar kayar (beş durum). Eldeki karoda semboller 0,16 sn içinde kenarlar boyunca kayarak yeni yerine gider. Karo hücreden hücreye geçerken o hücrenin yönelimini alır.
- **Görünüm:** Beşgen prizma; dilimler eşit değil (taban dilimi küçük), her kenarın sembolü kendi diliminin iç teğet çemberinde. Hat şeritleri kenar ortasından merkezdeki sekizgen göbeğe gider; karşı kenar olmadığından düz hat yok, hatlar kıvrılır.
- **Organik:** Köşe titretme ve kenar kıvrımı beşgende de var. Bir köşeyi 3 ya da 4 hücre paylaşır; köşenin kaydığı yer kanonik bir anahtardan (köşeyi paylaşan en küçük hücre) türer, komşular aynı noktayı bit düzeyinde görür.
- **Seçim:** İmleç hangi beşgenin içindeyse o hücre seçilir; boşluktaysa çokgene en yakın sınır hücresi (altıgendeki "en yakın merkez" beşgende yanlış hücre seçiyordu).
- **Örnek harita ve QA sahneleri** beşgen hücrelerle yeniden kuruldu.
- **Kural sürümü 7:** Rekor tablosu yeni (skor ölçeği değişti).
- **⊘ işareti:** Çapraz çizgi her şekilde iç halkaya göre kırpılıyor (beşgende köşegen yönde yer daha dar; düzeltmeden önce çizgi karodan taşıyordu).
- **Sembol ölçeği** alt sınırı 0,85 → 0,9 (küçük taban diliminde en uzakta 8 piksel kalsın). Varsayılan 1,0 aynı.

## Denge

Ayarlar değişmedi (deste 45). Denge laboratuvarı, Planlayıcı bot, senaryo başına 1000 oyun (`claude/Denge/Denge-Raporu.md`):

| Ölçü | Altıgen (kural 6) | Kahire (kural 7) |
|---|---|---|
| Skor | 63,5 | 58,0 |
| Oyun uzunluğu (hamle) | 76,9 | 80,8 |
| Beceri farkı | ×2,09 | ×2,24 |
| Darboğaz en az–en çok | %24,1–%25,9 | %22,9–%26,8 |
| Denetimler | 14/1/0 | 14/1/0 |

Skor %9 düşük çünkü karo beş kenar üretiyor; kusursuz daha sık geldiği için oyun biraz uzun. Deste 50 skoru 67,0'a ve uzunluğu 91,5'e çıkarıyor; oyun zaten uzadığı için desteyi büyütmedim. Tam rapor: `claude/Denge/Denge-Raporu.md`.

## Ege nasıl dener

1. Kahire dalını aç (GitHub Desktop → Current branch → `kahire`), Unity'de Play.
2. Karo hücreden hücreye giderken yönelim değiştiriyor; okunuyor mu, rahatsız ediyor mu?
3. Sağ tık / Q / E: semboller kenarlar boyunca kayıyor; "döndürme" gibi hissettiriyor mu?
4. Uzak yakınlaştırmada küçük taban dilimindeki sembol okunuyor mu?
5. Hat: düz hat yok; hatlar kıvrılarak ilerliyor. Hat görevleri zor mu?
6. Organik görünüm (paletteki Organic Jitter / Bend) beşgende hoş mu, dikişler düzgün mü?
7. Beğenirsen dalı main'e birleştir (GitHub Desktop → Branch → Merge into current branch, main'deyken `kahire`).

## Bilinen sınırlar

- Altıgen dönemi kayıtları ve tekrar oynatma yok; eski rekorlar kural 6 tablosunda kalır.
- `Editor/CairoMock.cs` prototip turundan kaldı (Ar-Ge görüntüleri için); oyun onu kullanmıyor.
- Organik titreme en büyük değerde (0,2) beşgen köşeleri daralabiliyor; ışıldama bandının köşe ucu dar köşede biraz uzuyor (testte sınırlı).
- Play'de denenmedi; yalnızca EditMode testleri ve QA görüntüleri.

## Testler

EditMode 404/404. Altıgene bağlı testler beşgene yeniden yazıldı. Yeni: Kahire koordinasyon dizisi (1, 6, 17, 33, 54, 81), köşe açıları 120/120/90/120/90, taban/uzun kenar oranı √3 − 1, köşeyi 3 ya da 4 hücrenin paylaşması, organik köşe ve kenar ortasının komşularda bit düzeyinde aynı olması, beşgen içi nokta bulma. Eski iki organik test dosyası tek `OrganicCairoTests` dosyasında birleşti. QA görüntüleri beşgenle yeniden alındı (ışıldama sahnesi yeni komşu hücreye taşındı).
