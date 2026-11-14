# Konsey oturumu — 2026-11-13 — Açık sorular (ilk oturum)

**Tür:** tam oturum, iki tur.
**Katılanlar:** Stratejist, Oyuncu Savunucusu, Mimar, Zanaatkâr, Şüpheci, Denge Tasarımcısı (altı oy). Başkanlık: oturumu yürüten ana asistan; oy kullanmadı.
**Gündem:** `claude/Proje-Plani.md` bölüm 9'daki beş açık soru.

## Sonuç özeti

| # | Soru | Karar | Oy |
|---|---|---|---|
| S1 | "Tam N" görevleri | İlk sürümde yok; M4 sonrası yeniden değerlendirilir | 6–0 |
| S2 | Joker karo | İlk sürümde yok; M4'te tıkanma oranı ölçülünce karar | 6–0 |
| S3 | Hak bitmişken konamayan karo | Karo hak harcamadan otomatik alta gider; hiçbir karonun yeri yoksa oyun normal biter | 6–0 |
| S4 | Enerjisiz üretim | Her kenar her zaman 1 üretir; enerjili grup ×2 üretir; yuvarlama yok | 6–0 (ikinci turda) |
| S4b | Enerji neye yayılır | Grubun tamamına | 4–2 |
| S5 | Alta gönderme geri alınabilir mi | Evet; hak iade edilir | 6–0 |

## S1 — "Tam N" görevleri

- **Karar:** İlk sürümde yok.
- **Gerekçe:** "Aşılırsa görev düşer" kuralı "görevler başarısız olmaz" ilkesiyle çelişiyor (üç üye Dorfromantik'teki halini engelleyici buldu). İki grup tek hamlede birleşip N'yi istemeden aşabilir. "Tam N" büyümeyi cezalandırırken skor ve "en az N" görevleri büyümeyi ödüllendiriyor.
- **Not:** İleride eklenecekse görev düşmek yerine yeni bir hedefe dönüşmeli. Denge Tasarımcısı, onsuz tek dev grup stratejisinin baskınlaşabileceğini ve bunun M4'te ölçülmesi gerektiğini belirtti.

## S2 — Joker karo

- **Karar:** İlk sürümde yok.
- **Gerekçe:** Jokerin kuralı tanımsız (gruba katılır mı, elektriği aktifler mi, kusursuz sayılır mı, bant hattını sürdürür mü). Çözdüğü tek sorun tıkanma ve onu S3 kuralı içerik eklemeden çözüyor. Joker ayrıca garantili kusursuz yerleştirme demek, dengeyi iki koldan etkiler.
- **M4'te ölçülecek:** bant yüzünden konamayan ya da istenmeyen yere konan karo oranı.

## S3 — Hak bitmişken konamayan karo

- **Karar:** Karo hak harcamadan otomatik alta gider ve oyuncuya kısa bir bildirim gösterilir.
- **Sonlanma kuralı (engelleyici risk kapatıldı):** elde ve destede kalan hiçbir karonun geçerli yeri yoksa oyun normal "deste bitti" bitişiyle sonlanır. Destede başka karo kalmadıysa da aynı kural geçerlidir. Bu kural olmadan deste sonsuz dönerdi.
- **Geri alma:** otomatik gönderme, onu tetikleyen hamlenin parçası sayılır ve onunla birlikte geri alınır.
- **Reddedilenler:** oyunun bitmesi (cozy tona aykırı, oyuncunun hatası olmayan ani bitiş); bant kısıtının o karo için kalkması (Ege'nin bant kararını deler, oyuncu bilerek tıkanıp serbest yerleştirme kazanabilir).
- **Geçerlilik hesabı:** tüm sınır hücreleri × altı dönüş üzerinden, saf bir fonksiyonla.

## S4 — Enerjisiz üretim

- **Birinci tur:** üçe bölündü. Grup bazlı yarım (Mimar, Denge Tasarımcısı), toplam üzerinden yarım (Zanaatkâr, Şüpheci), taban tam ve enerji ikiye katlar (Stratejist, Oyuncu Savunucusu). Yukarı yuvarlama oybirliğiyle engelleyici bulundu: iki tekli grup birleşince üretim düşer, parçalamak ödüllenir.
- **İkinci tur:** altı üye de "taban tam, enerji ikiye katlar" seçeneğinde birleşti.
- **Karar:** Her element kenarı her zaman 1 üretir. Enerjili grup ×2 üretir. Çarpan yapılandırmada durur; yedek değer ×1,5.
- **Gerekçe:** Diğer iki seçenekte enerjisiz 3'lük gıda bloğu 1 üretiyordu; bu Ege'nin "3 bitişik gıda kenarı 3 gıda verir" kararıyla örtüşmüyordu. Seçilen kuralda oran aynı kalır (1:2), yuvarlama tamamen kalkar, tekli grup 0 üretmez, açılışta nüfus 0'da takılmaz, elektrik ceza değil ödül olarak okunur.
- **Şartlar:** Çarpan ×1,5'e çekilirse yuvarlama tek noktada, ihtiyaç toplamında aşağı doğru yapılır. M4'te "elektriği yok sayan botun skoru, elektrik kullanan botun skoruna oranı" ölçülür.

## S4b — Enerji neye yayılır

- **Karar (4–2):** Grubun dokunduğu herhangi bir karoda aktif elektrik kenarı varsa grubun tamamı enerjilidir.
- **Çoğunluk (Stratejist, Oyuncu Savunucusu, Mimar, Denge Tasarımcısı):** Seçilen üretim kuralında gruplaşmayı skora bağlayan tek mekanizma bu; karo bazlı yayılımda grup kavramı skora hiç girmez. Oyuncu "elektrik değdi, bütün grup parladı" diye tek bakışta okur.
- **Karşı görüş (Zanaatkâr, Şüpheci):** Dört dev gruba dokunan tek bir elektrikli karo bütün skoru ikiye katlar. Karo bazlı yayılım yereldir, daha kolay test edilir ve Ege'nin "o karodaki gruplar" ifadesine daha yakındır.
- **Güvence:** M4'te tek bir elektrikli karonun toplam üretimdeki payı ölçülür. Elektrik baskın çıkarsa önce çarpan ×1,5'e iner, yetmezse karo bazlı yayılıma dönülür.

## S5 — Alta gönderme geri alınabilir mi

- **Karar:** Evet; hak iade edilir.
- **Gerekçe:** "Geri alma, önceki durumun tam geri yüklenmesidir" değişmezi bütün eylemlerde aynı kalır. Destenin yanındaki butona yanlış tıklama beş haktan birini yakmamalı. Hak iade edilmeyen seçenek durumu kısmen geri yüklediği için çelişkili bulundu.
- **Kabul edilen risk:** gönder, bak, geri al sırasıyla bir karo fazladan görülebilir. Sızıntı tek karoyla sınırlıdır ve yerleştirmeyi geri almada zaten vardır.

## Ege'ye götürülenler

1. **Tavsiye (üç üye: Stratejist, Mimar, Şüpheci):** Eldeki karonun hiçbir geçerli yeri yoksa, hak kalmış olsa bile karo hak harcamadan otomatik alta gitsin. Böylece oyuncu şanssızlık yüzünden hak ödemez ve tek kural olur. Bu, Ege'nin "alta gönderme 5 hak" kararının kapsamını daralttığı için karara bağlanmadı.
2. **Bilgi:** S4 ve S4b, Ege'nin onayladığı elektrik kuralının ("o karodaki grupları tam verime çıkarır") ayrıntısını belirliyor: enerjisiz üretim yarım değil tam, enerjili üretim iki kat, enerji grubun tamamına yayılıyor. Ege isterse geri alır.

## Konseyin ek tespitleri

- Geri alma, kusursuzluk ödülünü, görev ödülünü ve yeni çekilen görevi de geri sarmalı; yoksa geri al ve tekrar oyna ile karo ya da görev seçimi sömürülür (Şüpheci). GDD'de zaten böyle; kabul kriteri olarak test edilecek.
- Deste notu (Denge Tasarımcısı, tahmin): mevcut görev olasılığıyla karo başına tamamlanan görev 0,10–0,12 civarında kalır; sürdürülebilirlik için kusursuz oranının %40–50 olması gerekir. M4'te ilk bakılacak sayı bu.

## Güncellenen dokümanlar

GDD (v0.7), Karar Kaydı, Backlog (v8), Proje Planı (v1.6), Dorfromantik-Uyarlama, Konsey.

## Oturum sonrası: Ege'nin kararı (2026-11-13)

- **Tavsiye reddedildi.** Yeri olmayan karo ücretsiz alta gitmez; konamayan karo için de hak harcanır. Gerekçe: oyun, karonun konabilir olup olmadığını sürekli denetleyemez.
- **S3 kararı kaldırıldı.** "Hak bitmişken otomatik alta gider" ve "hiçbir karonun yeri yoksa oyun biter" kuralları konabilirlik denetimi gerektirdiği için düştü.
- **Yerine gelen kural:** beş ücretsiz hak bitince alta gönderme çalışmaya devam eder ve her kullanım desteden 1 karo eksiltir.
- S1, S2, S4, S4b ve S5 kararları yürürlükte.
