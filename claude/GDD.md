# MarsRomantik — Oyun Tasarım Dokümanı (v0.9)

Tarih: 2026-11-13. Sayıların tamamı **başlangıç değeridir**, M4 denge ayarında değişir.

**v0.9 değişikliği (son gözden geçirme):** Hücre vurgusu tüm sınır hücrelerini kapsar; geri alma tek adımdır; kayıt sistemi ilk sürümde yoktur (Ege'nin kararları). Görev tipinin nasıl seçildiği ve hedefin ne zaman hesaplandığı tanımlandı. Eskimiş ifadeler düzeltildi.

**v0.8 değişikliği (Ege'nin kararı):** Oyun, karonun konabilir olup olmadığını denetlemez. Konamayan karo için de hak harcanır. Beş ücretsiz hak bitince alta gönderme çalışmaya devam eder ama her kullanım desteden 1 karo eksiltir. Konseyin "otomatik alta gider" ve "hiçbir karonun yeri yoksa oyun biter" kararları kaldırıldı.

**v0.7 değişikliği (konsey kararları, tutanak: `claude/Konsey/2026-11-13-ilk-oturum.md`):** Her kenar her zaman 1 üretir, enerjili grup ×2 üretir ve enerji grubun tamamına yayılır (yarı verim ve yuvarlama kalktı). Alta gönderme geri alınabilir.

**v0.6 değişikliği (Ege'nin kararları):** Alta gönderme butonu (oyun başına 5 hak) ve tuş ataması (sol tık yerleştirir, sağ tık döndürür) eklendi. Kararlar artık `claude/Konsey.md`'deki konseyden geçer.

**v0.5 değişikliği (Ege'nin kararları):**
- Dorfromantik'teki nehir ve rayın yerini tek bir hat tipi aldı: **yürüyen bant**. Ray gibi davranır ve ray gibi yerleştirme kısıtı vardır.
- **Su ve Elektrik** artık Barınma, Gıda ve Oksijen gibi çalışır (bitişik kenarlar blok oluşturur, serbestçe yerleşir).
- Buz yatağı şartı kalktı; Su da diğer elementler gibi doğrudan üretir.
- Elektrik çarpan olarak kaldı. Bant üretmez; yalnızca görev ve kusursuzlukla karo kazandırır.

## 1. Özet

- Dorfromantik benzeri, tek oyunculu, altıgen karo yerleştirme oyunu. Tema: Mars'ta koloni kurmak.
- Platform: PC. Motor: Unity.
- Harita sonsuz. Amaç highscore.
- Ton: cozy, rahatlatıcı ama strateji gerektiren.
- Görsel: dış model dosyası yok. Karolar kalınlığı olan altıgen prizmalardır; kenar dilimleri tipe göre renklidir ve üstlerinde tipini anlatan, kodla üretilmiş küçük ilkel şekiller durur (kubbe, sera, kule, havuz, güneş paneli, kaya; bant mor şerit).

**Dorfromantik eşlemesi:** Çayır → Regolit. Köy, Tarla, Orman → beş element (Barınma, Gıda, Oksijen, Su, Elektrik) bu üçü gibi davranır. Ray → Yürüyen bant. Nehir → karşılığı yok.

## 2. Değişmez ilkeler

1. Süre bazlı hiçbir öğe yok: sayaç, tur limiti, zamanlı olay, rastgele felaket olmaz.
2. Oyun durumu yalnızca oyuncu bir eylem yaptığında değişir: karo yerleştirme, alta gönderme ya da geri alma.
3. Eksik kaynak hiçbir şeyi yok etmez; yalnızca nüfusu sınırlar.
4. Görevler süresizdir ve başarısız olmaz.
5. Eldeki karo atılamaz. Oyuncu eldeki karoyu destenin en altına gönderebilir; karo kaybolmaz, yalnızca sırası ertelenir. İlk 5 kullanım ücretsizdir, sonraki her kullanım desteden 1 karo eksiltir.

## 3. Kurulum ve çekirdek döngü

**Kurulum**

- Harita, (0, 0) hücresinde altı kenarı da Regolit olan başlangıç karosuyla (iniş modülü) başlar.
- Deste 40 karodur.

**Tur**

1. Destenin en üstündeki karo ele gelir. Oyuncu eldeki karoyu ve sıradaki iki karoyu görür.
2. Oyuncu karoyu döndürür: her sağ tık saat yönünde 60°.
3. Oyuncu karoyu sol tıkla, bölüm 5'teki kurala uyan boş bir hücreye yerleştirir. İsterse yerleştirmek yerine karoyu alta gönderir.
4. Kenar uyumları, gruplar, üretim, nüfus ve görevler yeniden hesaplanır.
5. Deste 0 olduğunda ve elde karo kalmadığında oyun biter; skor gösterilir.

**Geri alma:** Oyuncu son eylemini (yerleştirme ya da alta gönderme) geri alabilir. Geri alma oyun durumunu eylemden önceki haline tam olarak döndürür: harita, deste sırası ve sayısı, kazanılan karolar, görevler, kalan alta gönderme hakkı. Sıradaki karolar değişmez. Geri alma tek adımdır: geri aldıktan sonra yeni bir eylem yapılmadan tekrar geri alınamaz.

**Alta gönderme**

- Destenin yanında küçük bir buton vardır; üzerinde kalan ücretsiz hak sayısı görünür. Oyun başına 5 ücretsiz hak verilir.
- Butona basınca eldeki karo destenin en altına gider ve sıradaki karo ele gelir. Deste sayısı değişmez; karo, önündeki karolar oynandıktan sonra aynı haliyle geri gelir.
- **Haklar bitince** buton çalışmaya devam eder, ama her kullanım desteden 1 karo eksiltir: gönderilen karodan önceki son karo oyundan çıkar (gönderilen karo değil) ve deste sayısı 1 azalır. Buton bu durumda bedeli gösterir ("−1 karo").
- Ücretsiz kullanımda destede eldeki karodan başka en az 1 karo, ücretli kullanımda en az 2 karo olmalıdır; yoksa buton pasiftir.
- Alta gönderme, bant kısıtı yüzünden konamayan karolar için çıkış yoludur; oyuncu onu istediği karoda da kullanabilir.
- Alta gönderme geri alınabilir; geri alınınca hak ya da harcanan karo iade edilir.

**Konamayan karo**

- Hücre vurgusu (bölüm 5) yalnızca gösterimdir. Oyun, karonun hiçbir yere konamadığı sonucunu çıkarmaz ve buna bağlı bir kural işletmez: otomatik alta gönderme ve otomatik oyun sonu yoktur.
- Karo hiçbir yere konamıyorsa oyuncu alta gönderme butonunu kullanır; bu da bir hak (haklar bittiyse bir karo) harcar.
- Oyuncu oyunu istediği an menüden bitirebilir; o andaki nüfus skor olarak kaydedilir.

## 4. Kenar modeli

Bir karo altı kenardan oluşur ve **her kenar diğerlerinden bağımsız bir tip taşır**. Karonun kendi tipi yoktur; karoyu tanımlayan şey altı kenarının dizilişidir. Yedi kenar tipi vardır:

| Kenar tipi | Sınıf | Renk | İşlev | Dorfromantik'te benzediği |
|---|---|---|---|---|
| Barınma | Element | Turuncu | Nüfus ihtiyacı | Köy |
| Gıda | Element | Yeşil | Nüfus ihtiyacı | Tarla |
| Oksijen | Element | Camgöbeği | Nüfus ihtiyacı | Orman |
| Su | Element | Mavi | Nüfus ihtiyacı | Köy, tarla, orman gibi davranır |
| Elektrik | Element | Sarı | Çarpan: değdiği grupları enerjilendirir; enerjili grup 2 katını üretir | Köy, tarla, orman gibi davranır |
| Yürüyen bant | Hat | Mor | Üretmez; görev ve kusursuzlukla karo kazandırır | Ray |
| Regolit | Nötr | Kızıl kahve | İşlevi yok; boşluk | Çayır |

**Bir karoda olabilecek dizilişler**

- Altı kenarın hepsi farklı tipte olabilir.
- Altı kenarın hepsi aynı element ya da Regolit olabilir.
- Herhangi bir karışım olabilir.
- Tek istisna: **altı kenarı da bant olan karo üretilmez** (bkz. bölüm 9).

## 5. Yerleştirme ve uyum

**Yerleştirme kuralı**

- Karo, en az bir dolu komşusu olan boş bir hücreye konur.
- **Bant kısıtı:** bir bant kenarının karşısına yalnızca bant kenarı gelebilir. Yani yeni karonun bant kenarı, dolu bir komşunun bant olmayan kenarına bakamaz; yeni karonun bant olmayan kenarı da komşunun bant kenarına bakamaz. Boş hücreye bakan bant kenarı serbesttir (açık uç).
- Beş element ve Regolit için kısıt yoktur; uyuşmayan kenarların yanına konabilirler.
- Bant kısıtı yüzünden bazı hücreler belirli bir karo ya da dönüş için geçersiz olur. Arayüz, eldeki karonun mevcut dönüşüyle konabileceği tüm sınır hücrelerini vurgular ve bant yüzünden kapalı olanları çarpıyla işaretler; karo her döndürüldüğünde vurgu yenilenir.

**Uyum**

- Karşılıklı iki kenar aynı tipteyse **uyumlu**, farklı tipteyse **uyumsuz** sayılır.
- Uyumlu iki element kenarı, ait oldukları blokları tek grupta birleştirir. Uyumlu iki bant kenarı hattı uzatır.
- Uyumsuz kenar ceza vermez; yalnızca grupları birleştirmez ve o karonun kusursuz olmasını engeller.
- Regolit–Regolit uyumludur ama grup oluşturmaz.
- Boş hücreye bakan kenar henüz ne uyumlu ne uyumsuzdur.

**Kusursuz yerleştirme**

- Altı komşusu da dolu ve altı kenarı da uyumlu olan karo kusursuzdur. Tek kenar uyuşmazsa kusursuzluk gelmez.
- Ödül, karonun son açık kenarı kapandığı anda verilir. Kusursuz olan çoğu zaman yeni konan karo değil, onun komşusudur.
- Tek hamle birden çok karoyu kusursuz yapabilir; her biri ayrı ödül verir.
- Bir karo en fazla bir kez ödül verir. Ödül: desteye +1 karo.

## 6. Bloklar, gruplar ve bant hatları

**Element blokları** (Barınma, Gıda, Oksijen, Su, Elektrik) — beşi de aynı kuralla çalışır:

- Bir karoda yalnızca **bitişik** duran aynı tipten kenarlar blok oluşturur. Kenar 5 ile kenar 0 bitişiktir.
- Üç bitişik Gıda kenarı tek bir 3'lük bloktur.
- Bitişik olmayan aynı tipten kenarlar ayrı bloklardır (ör. 0, 2 ve 4 numaralı Su kenarları üç ayrı 1'lik blok).
- Altı kenarı aynı tipte olan karo tek bir 6'lık bloktur.

**Element grubu** — uyumlu kenarlar üzerinden birbirine bağlanan blokların tamamı. Tek başına duran bir blok da bir gruptur.

- **Grup büyüklüğü:** gruptaki kenar sayısı.
- **Açık kenar:** grubun boş hücreye bakan kenarı. Açık kenarı kalmayan grup **kapalıdır**.

**Bant hattı** (ray gibi):

- Bant karonun içinden geçer: aynı karodaki **tüm** bant kenarları, bitişik olsun olmasın, birbirine bağlıdır.
- Uyumlu bant kenarlarıyla birbirine bağlanan karolar tek bir **hat** oluşturur.
- **Hat uzunluğu:** hattaki karo sayısı (kenar değil).
- **Açık uç:** hattın boş hücreye bakan bant kenarı. Açık ucu kalmayan hat kapalıdır.

## 7. Üretim

- **Her element kenarı 1 birim üretir.** Bir grup, büyüklüğü kadar üretir. Karo, komşusu olmasa bile üretir: 3 bitişik Gıda kenarlı tek bir karo 3 gıda verir.
- **Barınma, Gıda, Oksijen, Su:** o tipteki tüm grupların üretimleri toplanır. Su için kaynak şartı yoktur.
- **Elektrik:** nüfus ihtiyacı değildir. Bir elektrik kenarı başka bir elektrik kenarıyla uyumlu hale geldiğinde **aktif** olur. Aktif elektrik kenarı taşıyan bir karoda kenarı bulunan her grup **enerjilidir**; enerji grubun tamamına yayılır.
- **Enerji çarpanı:** enerjisiz grup büyüklüğü kadar üretir; enerjili grup büyüklüğünün 2 katını üretir. Yuvarlama yoktur. Çarpan yapılandırmada durur; ×1,5 gibi kesirli bir değere çekilirse yuvarlama tek noktada, ihtiyaç toplamında aşağı doğru yapılır.
- **Yürüyen bant:** üretmez ve verimi etkilemez.

**Örnek:** Enerjisiz 1'lik bir Gıda grubu 1, 3'lük grup 3, 7'lik grup 7 üretir. Aynı gruplar enerjili olunca 2, 6 ve 14 üretir.

## 8. Nüfus ve skor

- **Nüfus = min(Barınma, Oksijen, Gıda, Su).**
- Nüfus sanaldır: yalnızca sayı olarak gösterilir, haritada görselleştirilmez.
- Dört ihtiyaç karşılandıkça nüfus kendiliğinden artar; oyuncunun ayrıca bir işlem yapması gerekmez.
- **Skor = nüfus.** Highscore tablosu oyun sonundaki nüfusu kaydeder.
- Arayüz dört ihtiyaç değerini ve hangisinin darboğaz olduğunu gösterir.
- Dorfromantik'teki kenar, kusursuzluk ve görev puanları yoktur.

## 9. Deste ekonomisi

| Olay | Karo |
|---|---|
| Başlangıç destesi | 40 |
| Karo yerleştirme | −1 |
| Kusursuz yerleştirme | +1 |
| Büyütme, Bant ya da Enerji görevi | +5 |
| Kapatma görevi (bayrak) | +5 |
| Alta gönderme, ilk 5 kullanım | 0 |
| Alta gönderme, sonraki kullanımlar | −1 |

Deste yalnızca kusursuz yerleştirme ve görevlerle büyür.

**Karo üretimi** (tohumlu, prosedürel):

1. Karodaki tip sayısı seçilir (Regolit hariç): 0 tip %10, 1 tip %50, 2 tip %27, 3 tip %10, 4 ve üzeri %3.
2. Tipler ağırlıkla seçilir: Barınma 21, Gıda 21, Oksijen 21, Su 21, Elektrik 10, Yürüyen bant 6.
3. Her element tipine 1 ile 6 arasında bitişik bir kenar yayı verilir. %10 olasılıkla bir yay ikiye bölünür (aynı tipten aralıklı kenarlar oluşur).
4. Bant seçildiyse karoya 1 ile 3 arasında bant kenarı verilir; konumları rastgeledir ve bitişik olmak zorunda değildir (düz, kavisli ve çatallı hatlar).
5. Kalan kenarlar Regolit olur.

**Kısıt:** bir karoda en az bir kenar bant dışı olmalıdır; altı kenarı bant olan karo üretilmez. Bu, bant kısıtına rağmen karonun oynanabilmesi içindir.

## 10. Görevler

**Geliş**

- Görev, desteden çekilen bir karoya rastgele iliştirilir ve o karodaki bir element bloğuna ya da bant hattına bağlanır.
- Karo başına görev olasılığı %15'tir. Açık her görev bu olasılığı düşürür (açık görev başına ×0,85); sabit bir üst sınır yoktur.
- Görev gelen karoda bloklardan ya da bant hattından biri rastgele seçilir. Bant seçilirse Bant görevi gelir. Element bloğu seçilirse Büyütme görevi gelir; blok bir ihtiyaç elementine aitse ve enerjili değilse %20 olasılıkla onun yerine Enerji görevi gelir. Yalnızca Regolit taşıyan karoya görev gelmez.
- Görevin hedefi karo ele geldiği anda hesaplanır ve sonradan değişmez.
- Görevi tamamlamak zorunlu değildir; görev karosu sıradan karo gibi oynanabilir.

**Türler**

| Tür | Koşul | Ödül |
|---|---|---|
| **Büyütme** ("N+") | Göreve bağlı element grubu en az N kenara ulaşır | +5 karo |
| **Bant** ("N+") | Göreve bağlı bant hattı en az N karoya ulaşır | +5 karo |
| **Enerji** | Göreve bağlı grup enerjili olur | +5 karo |
| **Kapatma** (bayrak) | Göreve bağlı grubun açık kenarı ya da hattın açık ucu kalmaz | +5 karo |

**Kurallar**

- Haritada zaten bulunan kenarlar ve bant karoları, gruba ya da hatta bağlandıkları anda sayılır.
- **Büyütme hedefi:** N = o tipteki en büyük açık grubun büyüklüğü + taban. Taban 4'ten başlar ve yerleştirilen her 25 karoda 1 artar.
- **Bant hedefi:** N = en uzun açık hattın uzunluğu + taban. Taban 3'ten başlar ve yerleştirilen her 40 karoda 1 artar.
- Hedefi aşmak görevi bozmaz. "Tam N" görevi ilk sürümde yoktur (konsey kararı).
- Büyütme ya da Bant görevi tamamlanınca %50 olasılıkla aynı grup ya da hat için bir Kapatma görevi (bayrak) doğar.
- Aynı grupta birden çok bayrak birikebilir; grup kapandığında hepsi birden ödenir.
- Bayrağın süresi yoktur; ne zaman kapatılacağına oyuncu karar verir.
- Görev işaretinin üzerine gelindiğinde grubun açık kenarları ya da hattın açık uçları vurgulanır.

## 11. Kontroller (PC)

- Sol tık: karoyu yerleştirir.
- Sağ tık: karoyu saat yönünde 60° döndürür.
- Alta gönder butonu: eldeki karoyu destenin altına gönderir (5 ücretsiz hak, sonra kullanım başına 1 karo).
- Geri al: son eylemi geri alır (tek adım).
- Kamera kaydırma ve yakınlaştırma tuşlarını Developer önerir.

## 12. Açık sorular

Güncel liste ve önerilerle birlikte `claude/Proje-Plani.md` bölüm 9'dadır.

**İlk sürümde olmayanlar:** oyunu kaydedip sonra devam etme (yalnızca en yüksek skor saklanır), "tam N" görevleri, joker karo, ek modlar, öğretici, ses ve sanat.
