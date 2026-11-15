# Konsey oturumu — 2026-11-15 — Parça 11 (M1-7 Alta gönderme) kod incelemesi

**Tür:** kod incelemesi.
**Katılanlar:** Mimar, Zanaatkâr, Şüpheci. Başkanlık: oturumu yürüten ana asistan.
**Karar:** üçü de **şartlı geçer** (3–0). Çekirdek mantıkta hata bulunmadı. Bir oynanış sorusu Ege'ye götürüldü ve karara bağlandı; diğer şartlar kapatıldı.

## Ege'ye götürülen soru

Üç üye de aynı şeyi gördü (Mimar 1, Şüpheci 1–2): GDD'deki "gönderilen karodan önceki son karo" harfiyen uygulanınca art arda iki ücretli gönderimde ikincinin bedeli az önce saklanan karo oluyordu; yeni kazanılan ödül karosu da en altta olduğu için hemen gidebiliyordu.

**Ege'nin kararı:** bedel, destede en alttaki, daha önce alta gönderilmemiş karodur. Saklanan karolar kaybolmaz; ödül karoları sıradan deste karosudur; bedel olabilecek karo kalmazsa düğme kapalıdır. GDD, Backlog ve Karar Kaydı güncellendi.

## Kapatılan bulgular

| # | Önem | Kim | Bulgu | Sonuç |
|---|---|---|---|---|
| 1 | Yüksek | Zanaatkâr | Çekilişin işaretli (çıkan) karoyu atlaması hiçbir testte çalışmıyordu | Deste sonuna kadar çekilip bakışla karşılaştırılıyor; oturum düzeyinde ücretli gönderimden sonra gönderilen karonun çıkan karonun ötesinden geri geldiği sınanıyor |
| 2 | Orta | Zanaatkâr | Ayar varlığının hak sayısını çekirdeğe geçirdiği sınanmıyordu | ``ConfigAsset_DefaultsMatchTheCoreDefaults`` hak sayısını da karşılaştırıyor |
| 3 | Orta | Zanaatkâr | "İşaretliyi atla" mantığı üç yerde tekrarlanıyordu | Tek yardımcı (``NextLive``); sayma, bakma ve çekme onu kullanıyor |
| 4 | Orta | Mimar | Kaynak sözleşmesi dışarıdan herhangi bir karo değeri alıyordu; M3'te karoya bağlı görev kopyada kaybolabilirdi | ``TrySendDrawnToBottom(paid, out removed)``: deste son çektiği girdiyi kendisi sona ekler |
| 5 | Düşük | Mimar | ``UndoReport.Cell`` alta göndermede anlamsızdı | ``HasCell``; denetleyici ona bakıyor |
| 6 | Düşük | Mimar | Rapor çıkan karoyu söylemiyordu | ``SendReport.Removed`` (test) |
| 7 | Düşük | Mimar | Gönderimden sonra el bir kare eski hücrede çizilebilirdi | ``OnHandSent`` hover'ı sıfırlıyor |
| 8 | Düşük | Şüpheci | Düğmeyle deste kutusu arasındaki boşluğa tıklama haritaya geçiyordu | Boşluk da arayüz sayılıyor |
| 9 | Düşük | Şüpheci | Riskli durumların testi yoktu | Testler: işaretli yer sıradayken gönderim ve geri alma; ödül gönderilen karonun arkasına gelir, adım adım geri alma; art arda ücretli gönderim (geri al–yeniden gönder döngüsü) |
| 10 | Düşük | Zanaatkâr | Düğme konumu sabit sayılarla, kapalı durumu sınanmıyordu; tek test beş kuralı topluyordu | Konum deste kutusuna göre; kapalı düğme sınanıyor; "haklar bitince ücretli" ve "yalnızca saklanan karo kaldı" ayrı testler |
| 11 | Düşük | Zanaatkâr | Bayat "Parça 11'e kadar" yorumu, sınırsız deste denetiminin iki yerde olması, satır ortasında kırılmış belge | Yorum güncellendi; ``HasFiniteDeck``; belge düzeltildi |

## Ertelenenler

- **Mimar 6:** ``Remaining`` her çağrıda işaretleri tarıyor. 40 karoluk destede ölçülebilir bir maliyet yok; bot benzetiminde (M4-1) gerekirse sayaç tutulur.
- **Şüpheci 4:** Bir olay işleyicisi istisna atarsa sonraki aboneler (arayüz) o olayı kaçırır. Bu kalıp ``MoveCompleted``'da da var, yeni değil. Arayüzün durumu her karede karşılaştırması M2'deki ihtiyaç arayüzüyle birlikte düşünülecek.