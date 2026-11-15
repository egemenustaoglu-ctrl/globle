# Konsey oturumu — 2026-11-15 — Parça 9 (M1-3 Kusursuz yerleştirme, M1-4 Oyun oturumu ve oyun sonu) kod incelemesi

**Tür:** kod incelemesi.
**Katılanlar:** Mimar, Zanaatkâr, Şüpheci. Başkanlık: oturumu yürüten ana asistan.
**Karar:** üçü de **şartlı geçer** (3–0). Engelleyici bulgu yok. Bu parçaya ait şartlar kapatıldı; geri almayla ilgili olanlar Parça 10'un kabul kriterine yazıldı.

## Kapatılan bulgular

| # | Önem | Kim | Bulgu | Sonuç |
|---|---|---|---|---|
| 1 | Orta | Mimar, Zanaatkâr, Şüpheci | Durum olaylardan sonra kuruluyordu: son hamlenin olayında `IsOver` false; bir abone `EndGame` çağırırsa oyun sonu iki kez bildirilebilirdi | `IsOver` olaylardan önce kurulur; oyun sonu tek bir korumayla bir kez bildirilir; test eklendi |
| 2 | Orta | Mimar, Zanaatkâr | Bildirim hep "Kusursuz +1" yazıyordu | Gerçek kazanç ("+2" vb.); test eklendi |
| 3 | Orta | Zanaatkâr | "O andaki skor" testleri 0 = 0 karşılaştırıyordu | Dört ihtiyacın da bulunduğu karolarla skor 2 ve 1 olarak sınanıyor |
| 4 | Orta | Zanaatkâr | HUD'un yeni oyuna kendiliğinden bağlanması sınanmıyordu; QA görüntüsü elle yazılmış satırları çiziyordu | `Bind()/Unbind()`; yeniden bağlanma testi; QA görüntüsü gerçek oturumun satırlarını (`HudView.Lines`) çiziyor |
| 5 | Orta | Şüpheci | R oyun ortasında onaysız yeni oyun başlatıyordu | R yalnızca oyun bittiğinde ya da menü açıkken; menüde yazıyor |
| 6 | Düşük-Orta | Şüpheci | Skor dört ihtiyacın hepsi gelene kadar 0; oyuncu nedenini bilemiyor | Menü ve oyun sonu ekranında dört ihtiyacın değeri |
| 7 | Düşük | Şüpheci | Oyun sırasında menünün yeri belli değil (konamayan karoda tek çıkış Esc → E) | Köşede kalıcı "Esc menü" ipucu |
| 8 | Düşük | Mimar | `InputEnabled` iki yerden yazılıyordu | Arayüz yalnızca duraklatmayı bildirir; oyun sonunda denetleyici girdiyi kendisi yok sayar |
| 9 | Düşük | Zanaatkâr | Yazı tipi tablosunun bütünlüğü sınanmıyordu; `tr-TR` kültürüne bağımlılık | Glif tablosu testi; i/ı elle eşleniyor; harf kapsamı testi arayüzün gerçek satırlarını tarıyor |
| 10 | Düşük | Şüpheci, Zanaatkâr | Piksel ekran yoksa arayüz sessizce görünmüyordu; sınırsız kaynaklar negatif sayıyı denetlemiyordu; `Needs` dışarıdan değişebiliyordu; bildirim düzeni test edilmiyordu | Uyarı günlüğe yazılıyor; denetim eklendi; salt okunur; `PixelUi.AddToast` |

## Parça 10'a taşınanlar (kabul kriterine yazıldı)

- **Geri alma tam geri yükleme (Mimar, Şüpheci):** ödül alan hücreler, kazanılan karo sayısı, eklenen ödül karoları ve destenin üretecinin durumu da geri yüklenmeli; yoksa "kusursuz → geri al → yeniden koy" ödülü kaybettirir ya da iki kez verir, ödül karosu da değişir ("yeniden zar atma"). Test: kusursuz → geri al → yeniden.
- **Doğal oyun sonu geri alınabilir mi (Mimar) — Ege'ye soru:** son karo konunca oyun biter; o hamle geri alınıp oyun açılabilmeli mi? Menüden bitirme kesin olsun mu?

## Açık kalan

- **Arayüz Play modunda görülmedi (Şüpheci).** Üst kamera (URP camera stack) ve piksel ekran üstünde çizim yalnızca Play'de çalışır. Ege denerken: köşedeki "Esc menü", kusursuz bildirimi, Esc menüsü, E ile bitirme, oyun sonu ekranı, R.
- **Başlangıç karosu da kusursuz sayılabilir (Şüpheci: sömürü değil).** GDD istisna koymuyor; Nötr–Nötr uyumlu.