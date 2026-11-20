# MarsRomantik — Oyun Tasarım Dokümanı (v1.5)

Tarih: 2026-11-13. Sayıların tamamı **başlangıç değeridir**, M4 denge ayarında değişir.

**v1.5 değişikliği (Ege'nin kararı, 2026-11-20):** Görsel dil 1-bit siyah-beyazdan **yumuşak Bauhaus** paletine geçti:
- kum zemin, kırık beyaz ve kömür;
- Kandinsky eşlemesiyle mavi Daire, sarı Üçgen, kırmızı Kare; Artı adaçayı yeşili; Şimşek kömür;
- düz renkler, desen yok; gezegen koyu arduvaz bir gövde;
- yerel çözünürlükte ve kenar yumuşatmalı çizim (piksel görünüm kalktı).

Kurallar değişmedi. Araştırma ve kararlar: `claude/Arastirma/2026-11-20-bauhaus.md`. Bölüm 1'deki 1-bit tarifi bu sürümle geçersizdir.

Aynı gün (kural sürümü 12):
- **Enerji kalktı:** Şimşek kenarı, Enerji görevi ve enerji puanı yok. Bu belgedeki Şimşek/Enerji/elektrik anlatımları tarihseldir.
- **Hattın adı "Line":** İnce bir çizgidir.
- **Görev etiketleri:** Simgeli küçük rozetler. Önizleme artışı, tamamlanmayı ve bozulmayı (QUEST BREAKER) gösterir.
- **Seviyeler:** Adları Globle 1/2/3. Demoda yalnızca Globle 1; onu tamamen kaplayan "End of demo" görür.

**v1.4 değişikliği (Ege'nin kararı, 2026-11-19):** Oyunun görünen adı **Globle**. Skor artık biriken puandır: karo, uyan ve değen kenarlar, kusursuzluk ve görevler puan verir (bölüm 8). İhtiyaçlar gösterge olarak kalır. Kural sürümü 11. Ana menüdeki kilit ipucu, fare seviye düğmesinin üstüne gelince açılır kutuda görünür.

**v1.3 değişikliği (Ege'nin kararı, 2026-11-19):** Üç gezegen üç **seviyedir**: seviye 1 (96 hücre) baştan açıktır; bir seviyenin gezegeni tamamen kaplanınca sıradaki açılır (216, sonra 384). Seviye ana menüde Play'in altından seçilir; Ayarlar'da gezegen boyu yoktur. Başlangıç destesi gezegenin doldurulacak hücrelerinin %45'idir (43 / 97 / 172), görev ödülü 6 karodur: görevlerin çoğunu başaran oyuncu kazandığı karolarla gezegeni tamamlayabilir. Kural sürümü 10. Oyunun sesleri var: CC0 efektler (Kenney) ve iki CC0 müzik (ana menü, oyun); Ayarlar'dan kapatılabilir.

**v1.2 değişikliği (Ege'nin kararı, 2026-11-19):** Harita artık sonsuz değil: Kahire beşgenleri bir **gezegeni** (küreyi) kaplar. Hücre sayısı sınırlıdır: 96, 216 ya da 384 (Ayarlar'dan seçilir; varsayılan 96). Kural takımı "deste ve gezegen birlikte": deste ekonomisi aynen sürer, gezegen tamamen kaplanırsa oyun biter ve skor ×1,5 olur. Delik kuralı: en az dört komşusu dolu bir hücrede hat kısıtı aranmaz. Gezegende bayrak (Kapatma) görevi doğmaz. Deste gezegenin boyuna göredir (96: 52, 216: 118, 384: 215). Kural sürümü 9. Organik titreme kalktı (gezegende hücreler zaten eşit değil). Kamera gezegenin çevresinde döner; oyun başında gezegen bir buçuk tur dönüp başlangıç noktasında durur, her karo konunca hücreden halka yayılır, arka planda seyrek yıldızlar vardır. Ar-Ge: `claude/Arastirma/2026-11-19-kure-prototip.md`; teslim notu: `claude/Teslim/Gezegen.md`.

**v1.1 değişikliği (Ege'nin kararı, 2026-11-19):** Altıgen ızgara tamamen kalktı; oyun **Kahire beşgen döşemesinde** oynanır (kar kare duali, kısa tabanlı biçim; ayna yok; organik kıvrım beşgene uyarlandı). Karo beş kenarlıdır, her hücrenin beş komşusu vardır. Kurallar aynıdır; yalnızca kenar sayısına bağlı sayılar değişti (bölüm 4, 5, 6, 9). Ar-Ge: `claude/Arastirma/2026-11-18-kahire-besgen.md` ve `2026-11-19-kahire-prototip.md`; teslim notu: `claude/Teslim/Kahire.md`. Aşağıdaki eski sürüm notları altıgen dönemine aittir.

**v1.0 değişikliği (Ege'nin kararı, 2026-11-15):** Mars teması kaldırıldı; oyun soyut ve minimalisttir. Kenar tipleri sembolleriyle anılır: Barınma → Daire, Gıda → Üçgen, Oksijen → Kare, Su → Artı, Elektrik → Şimşek, Yürüyen bant → Hat, Regolit → Nötr, iniş modülü → başlangıç karosu, nüfus → skor. Görsel stil Minit gibi 1-bit siyah-beyazdır (bölüm 1). Kurallar ve sayılar değişmedi. Konsey tavsiyesi: `claude/Konsey/2026-11-14-soyut-tema.md`. Aşağıdaki eski sürüm notları kendi dönemlerinin adlarını kullanır.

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

- Dorfromantik benzeri, tek oyunculu, beşgen (Kahire döşemesi) karo yerleştirme oyunu. Tema yok: oyun soyut ve minimalisttir; kenarlar sembollerle ayrılır.
- Platform: PC. Motor: Unity.
- Harita bir gezegendir: Kahire beşgenleriyle kaplı sınırlı bir küre (96, 216 ya da 384 hücre). Amaç highscore; gezegeni tamamen kaplamak skoru ×1,5 yapar.
- Ton: cozy, rahatlatıcı ama strateji gerektiren.
- Görsel: Minit gibi 1-bit; yalnızca iki renk (siyah ve beyaz), gri ton yok. Kamera düşük çözünürlükte (640×360) çizer, görüntü keskin piksellerle büyütülür. Karolar kalınlığı olan beşgen prizmalardır. Renk yerine piksel deseni kullanılır: her kenar dilimi tipinin desenini taşır (grubu uzaktan bir bölge olarak gösterir) ve üstünde tipinin sembolü durur (tipi yakından doğrular). Semboller karoyla dönmez. Hat, merkezde birleşen siyah şerittir. Dış model ve doku dosyası yok; her şey kodla üretilir.

**Dorfromantik eşlemesi:** Çayır → Nötr. Köy, Tarla, Orman → beş element (Daire, Üçgen, Kare, Artı, Şimşek) bu üçü gibi davranır. Ray → Hat. Nehir → karşılığı yok.

## 2. Değişmez ilkeler

1. Süre bazlı hiçbir öğe yok: sayaç, tur limiti, zamanlı olay, rastgele felaket olmaz.
2. Oyun durumu yalnızca oyuncu bir eylem yaptığında değişir: karo yerleştirme, alta gönderme ya da geri alma.
3. Eksik kaynak hiçbir şeyi yok etmez; yalnızca skoru sınırlar.
4. Görevler süresizdir ve başarısız olmaz.
5. Eldeki karo atılamaz. Oyuncu eldeki karoyu destenin en altına gönderebilir; karo kaybolmaz, yalnızca sırası ertelenir. İlk 5 kullanım ücretsizdir, sonraki her kullanım desteden 1 karo eksiltir.

## 3. Kurulum ve çekirdek döngü

**Kurulum**

- Harita, gezegenin başlangıç hücresinde beş kenarı da Nötr olan başlangıç karosuyla başlar.
- Deste gezegenin doldurulacak hücrelerinin %45'idir: 96 hücrede 43, 216 hücrede 97, 384 hücrede 172 karo (v1.3; görev ödülü 6 ile görevlerin çoğunu başaran güçlü oyuncu gezegeni oyunların yaklaşık dörtte üçünde tamamlar, azını başaran hiç tamamlayamaz). Önce: 52 / 118 / 215 (v1.2; denge laboratuvarında güçlü oyuncu gezegeni oyunların üçte birinde tamamen kaplar). Karo tipleri deste dengesiyle seçilir: bir oyunda az gelmiş ihtiyaç tipi sonraki karolarda öne alınır (%50).

**Tur**

1. Destenin en üstündeki karo ele gelir. Oyuncu eldeki karoyu ve sıradaki iki karoyu görür.
2. Oyuncu karoyu döndürür: her sağ tık kenar içeriğini saat yönünde bir kenar kaydırır (beş durum). Beşgenin dönme simetrisi olmadığından şekil yerinde kalır, semboller kenarlar boyunca kayar.
3. Oyuncu karoyu sol tıkla, bölüm 5'teki kurala uyan boş bir hücreye yerleştirir. İsterse yerleştirmek yerine karoyu alta gönderir.
4. Kenar uyumları, gruplar, üretim, skor ve görevler yeniden hesaplanır.
5. Deste 0 olduğunda ve elde karo kalmadığında oyun biter; skor gösterilir. Gezegenin son hücresi dolduğunda da oyun biter (destede kalan karolar oynanmaz) ve skor ×1,5 olur (v1.2).

**Geri alma:** Oyuncu son eylemini (yerleştirme ya da alta gönderme) geri alabilir. Geri alma oyun durumunu eylemden önceki haline tam olarak döndürür: harita, deste sırası ve sayısı, kazanılan karolar, görevler, kalan alta gönderme hakkı. Sıradaki karolar değişmez. Geri alma tek adımdır: geri aldıktan sonra yeni bir eylem yapılmadan tekrar geri alınamaz.

**Alta gönderme**

- Destenin yanında küçük bir buton vardır; üzerinde kalan ücretsiz hak sayısı görünür. Oyun başına 5 ücretsiz hak verilir.
- Butona basınca eldeki karo destenin en altına gider ve sıradaki karo ele gelir. Deste sayısı değişmez; karo, önündeki karolar oynandıktan sonra aynı haliyle geri gelir.
- **Haklar bitince** buton çalışmaya devam eder, ama her kullanım desteden 1 karo eksiltir: destede en alttaki, daha önce alta gönderilmemiş karo oyundan çıkar (gönderilen karo değil) ve deste sayısı 1 azalır. Alta saklanan karolar bedel olmaz; ödül karoları sıradan deste karosudur. Bedel olabilecek karo kalmazsa buton pasiftir. Buton bu durumda bedeli gösterir ("−1 karo"). (Ege'nin kararı, 2026-11-15.)
- Ücretsiz kullanımda destede eldeki karodan başka en az 1 karo, ücretli kullanımda en az 2 karo olmalıdır; yoksa buton pasiftir.
- Alta gönderme, hat kısıtı yüzünden konamayan karolar için çıkış yoludur; oyuncu onu istediği karoda da kullanabilir.
- Alta gönderme geri alınabilir; geri alınınca hak ya da harcanan karo iade edilir.

**Konamayan karo**

- Hücre vurgusu (bölüm 5) yalnızca gösterimdir. Oyun, karonun hiçbir yere konamadığı sonucunu çıkarmaz ve buna bağlı bir kural işletmez: otomatik alta gönderme ve otomatik oyun sonu yoktur.
- Karo hiçbir yere konamıyorsa oyuncu alta gönderme butonunu kullanır; bu da bir hak (haklar bittiyse bir karo) harcar.
- Oyuncu oyunu istediği an menüden bitirebilir; o andaki skor kaydedilir.

## 4. Kenar modeli

Bir karo beş kenardan oluşur ve **her kenar diğerlerinden bağımsız bir tip taşır**. Karonun kendi tipi yoktur; karoyu tanımlayan şey beş kenarının dizilişidir. Yedi kenar tipi vardır:

| Kenar tipi | Sınıf | Sembol | Dilim deseni | İşlev | Dorfromantik'te benzediği |
|---|---|---|---|---|---|
| Daire | Element | ○ (halka) | Seyrek nokta | İhtiyaç | Köy |
| Üçgen | Element | ▲ | Minik üçgenler | İhtiyaç | Tarla |
| Kare | Element | ■ | Minik kareler | İhtiyaç | Orman |
| Artı | Element | ✚ | Minik artılar | İhtiyaç | Köy, tarla, orman gibi davranır |
| Şimşek | Element | Şimşek (zikzak) | Siyah üstünde beyaz nokta | Çarpan: değdiği grupları enerjilendirir; enerjili grup 2 katını üretir | Köy, tarla, orman gibi davranır |
| Hat | Hat | Siyah şerit | Düz beyaz | Üretmez; görev ve kusursuzlukla karo kazandırır | Ray |
| Nötr | Nötr | Yok | Düz beyaz | İşlevi yok; boşluk | Çayır |

**Bir karoda olabilecek dizilişler**

- Beş kenarın hepsi farklı tipte olabilir.
- Beş kenarın hepsi aynı element ya da Nötr olabilir.
- Herhangi bir karışım olabilir.
- Tek istisna: **beş kenarı da hat olan karo üretilmez** (bkz. bölüm 9).

**Gezegen (v1.2):** Hücreler, yüzleri N×N kareye bölünmüş bir küpün "gyro" dönüşümüyle küreye döşenir (snub küp ailesinin duali; 24·N² hücre). Her hücrenin beş komşusu vardır, kenarı olmayan hücre yoktur; karşı kenar tablosu düzlemdekiyle aynıdır. Hücrelerin biçimi küre üzerinde gevşetilir: tümü Kahire beşgenine yakındır, küpün 8 köşesinde üç hücre buluşur. Her karo kendi hücresinin düzlemine oturur.

**Izgara (v1.1):** Kahire beşgeni dört yönelimde döşenir (90°'lik dönüşler); karo hücreden hücreye geçerken yönelimi değişir. Kenar 0 kısa tabandır, diğer dördü uzundur; kenarlar hücrenin kendi çerçevesinde saat yönünde numaralanır. Karşılıklı kenarlar her yönelimde aynıdır: taban tabana (0 ↔ 0), sol alt sol üste (1 ↔ 2), sağ üst sağ alta (3 ↔ 4). Karşı kenar olmadığından düz hat yoktur; hatlar kıvrılarak ilerler.

## 5. Yerleştirme ve uyum

**Yerleştirme kuralı**

- Karo, en az bir dolu komşusu olan boş bir hücreye konur.
- **Hat kısıtı:** bir hat kenarının karşısına yalnızca hat kenarı gelebilir. Yani yeni karonun hat kenarı, dolu bir komşunun hat olmayan kenarına bakamaz; yeni karonun hat olmayan kenarı da komşunun hat kenarına bakamaz. Boş hücreye bakan hat kenarı serbesttir (açık uç).
- **Delik kuralı (v1.2):** en az dört komşusu dolu bir hücrede (delik) hat kısıtı aranmaz (önce beş; beşte oyun sonunda karoların %3,2'si hiçbir yere konamıyordu, dörtte %0,07); hat ile hat olmayan kenar karşılaşırsa uyumsuzdur ama karo konabilir, dolu karoya bakan hat ucu kapanmış sayılır. Bu kural olmadan son delikler çoğu zaman hiç dolmuyordu (küre prototipi: tam kaplama %21 → %84).
- Beş element ve Nötr için kısıt yoktur; uyuşmayan kenarların yanına konabilirler.
- Hat kısıtı yüzünden bazı hücreler belirli bir karo ya da dönüş için geçersiz olur. Arayüz, eldeki karonun mevcut dönüşüyle konabileceği tüm sınır hücrelerini vurgular ve hat yüzünden kapalı olanları çarpıyla işaretler; karo her döndürüldüğünde vurgu yenilenir.

**Uyum**

- Karşılıklı iki kenar aynı tipteyse **uyumlu**, farklı tipteyse **uyumsuz** sayılır.
- Uyumlu iki element kenarı, ait oldukları blokları tek grupta birleştirir. Uyumlu iki hat kenarı hattı uzatır.
- Uyumsuz kenar ceza vermez; yalnızca grupları birleştirmez ve o karonun kusursuz olmasını engeller.
- Nötr–Nötr uyumludur ama grup oluşturmaz.
- Boş hücreye bakan kenar henüz ne uyumlu ne uyumsuzdur.

**Kusursuz yerleştirme**

- Beş komşusu da dolu ve beş kenarı da uyumlu olan karo kusursuzdur. Tek kenar uyuşmazsa kusursuzluk gelmez.
- Ödül, karonun son açık kenarı kapandığı anda verilir. Kusursuz olan çoğu zaman yeni konan karo değil, onun komşusudur.
- Tek hamle birden çok karoyu kusursuz yapabilir; her biri ayrı ödül verir.
- Bir karo en fazla bir kez ödül verir. Ödül: desteye +1 karo.

## 6. Bloklar, gruplar ve hatlar

**Element blokları** (Daire, Üçgen, Kare, Artı, Şimşek) — beşi de aynı kuralla çalışır:

- Bir karoda yalnızca **bitişik** duran aynı tipten kenarlar blok oluşturur. Kenar 4 ile kenar 0 bitişiktir.
- Üç bitişik Üçgen kenarı tek bir 3'lük bloktur.
- Bitişik olmayan aynı tipten kenarlar ayrı bloklardır (ör. 0, 2 ve 4 numaralı Artı kenarları üç ayrı 1'lik blok).
- Beş kenarı aynı tipte olan karo tek bir 5'lik bloktur.

**Element grubu** — uyumlu kenarlar üzerinden birbirine bağlanan blokların tamamı. Tek başına duran bir blok da bir gruptur.

- **Grup büyüklüğü:** gruptaki kenar sayısı.
- **Açık kenar:** grubun boş hücreye bakan kenarı. Açık kenarı kalmayan grup **kapalıdır**.

**Hat** (ray gibi):

- Hat karonun içinden geçer: aynı karodaki **tüm** hat kenarları, bitişik olsun olmasın, birbirine bağlıdır.
- Uyumlu hat kenarlarıyla birbirine bağlanan karolar tek bir **hat** oluşturur.
- **Hat uzunluğu:** hattaki karo sayısı (kenar değil).
- **Açık uç:** hattın boş hücreye bakan hat kenarı. Açık ucu kalmayan hat kapalıdır.

## 7. Üretim

- **Her element kenarı 1 birim üretir.** Bir grup, büyüklüğü kadar üretir. Karo, komşusu olmasa bile üretir: 3 bitişik Üçgen kenarlı tek bir karo 3 gıda verir.
- **Daire, Üçgen, Kare, Artı:** o tipteki tüm grupların üretimleri toplanır. Artı için kaynak şartı yoktur.
- **Şimşek:** ihtiyaç değildir. Bir Şimşek kenarı başka bir Şimşek kenarıyla uyumlu hale geldiğinde **aktif** olur. Aktif Şimşek kenarı taşıyan bir karoda kenarı bulunan her grup **enerjilidir**; enerji grubun tamamına yayılır.
- **Enerji çarpanı:** enerjisiz grup büyüklüğü kadar üretir; enerjili grup büyüklüğünün 2 katını üretir. Yuvarlama yoktur. Çarpan yapılandırmada durur; ×1,5 gibi kesirli bir değere çekilirse yuvarlama tek noktada, ihtiyaç toplamında aşağı doğru yapılır.
- **Hat:** üretmez ve verimi etkilemez.

**Örnek:** Enerjisiz 1'lik bir Üçgen grubu 1, 3'lük grup 3, 7'lik grup 7 üretir. Aynı gruplar enerjili olunca 2, 6 ve 14 üretir.

## 8. Skor

**v1.4 (Ege'nin kararı, 2026-11-19; kural sürümü 11): skor biriken puandır.**

| Kaynak | Puan |
|---|---|
| Konan her karo | 10 |
| Komşusuyla uyan her element ya da hat kenarı | 5; kenarın grubu enerjiliyse 10 |
| Nötr–Nötr uyumu ve komşusuna değen ama uymayan her kenar | 2 |
| Hat taşıyan karo konunca | hattın o anki uzunluğu (karo) × 2 |
| Kusursuz olan her hücre (yeni karo ya da komşusu, bir kez) | 25 (ayrıca desteye +1 karo, bölüm 9) |
| Tamamlanan görev | 50 + hedefin her birimi için 5 (ayrıca karo ödülü, bölüm 10) |
| Gezegen tamamen kaplanırsa | toplam ×1,5 |

- Kenar puanı yalnızca yeni konan karonun kenarlarına verilir; komşunun aynı kenarı ikinci kez sayılmaz.
- Geri alma, hamlenin puanını da geri alır.
- Dört ihtiyaç (Daire, Üçgen, Kare, Artı) gösterge olarak kalır: sol üst panelde skorun altında küçük yazılır; Büyüt ve Enerji görevleri onları kullanır. Altında "Rail" (en uzun hat, karo) ve "Power" (enerjili grup sayısı) satırları vardır.
- Enerji: enerjili gruba bağlanan uyan kenar iki kat puan verir; ihtiyaç göstergesini de ×2 büyütür.
- Arayüz: skor sol üstte büyük yazılır; eldeki karo bir hücrenin üstündeyken skorun yanında kazanılacak puan görünür ("+17").
- Highscore tablosu oyun sonundaki skoru kaydeder; kural sürümü 11'in tablosu eskilerden ayrıdır.
- Eski kural (kural sürümü 10'a kadar): skor = min(Daire, Üçgen, Kare, Artı).

## 9. Deste ekonomisi

| Olay | Karo |
|---|---|
| Başlangıç destesi | 45 |
| Karo yerleştirme | −1 |
| Kusursuz yerleştirme | +1 |
| Büyütme, Hat ya da Enerji görevi | +5 |
| Kapatma görevi (bayrak) | +4 |
| Alta gönderme, ilk 5 kullanım | 0 |
| Alta gönderme, sonraki kullanımlar | −1 |

Deste yalnızca kusursuz yerleştirme ve görevlerle büyür.

**Karo üretimi** (tohumlu, prosedürel):

1. Karodaki tip sayısı seçilir (Nötr hariç): 0 tip %10, 1 tip %50, 2 tip %27, 3 tip %10, 4 ve üzeri %3.
2. Tipler ağırlıkla seçilir: Daire 21, Üçgen 21, Kare 21, Artı 21, Şimşek 10, Hat 6.
3. Her element tipine 1 ile 5 arasında bitişik bir kenar yayı verilir. %10 olasılıkla bir yay ikiye bölünür (aynı tipten aralıklı kenarlar oluşur).
4. Hat seçildiyse karoya 1 ile 3 arasında hat kenarı verilir; konumları rastgeledir ve bitişik olmak zorunda değildir (düz, kavisli ve çatallı hatlar).
5. Kalan kenarlar Nötr olur.

**Uygulamadaki yorumlar (Parça 7; Ege onayladı, 2026-11-15):** "4 ve üzeri" 4 ya da 5 tiptir (eşit olasılık; v1.1: altı tip beş kenara sığmaz). Yay bölünmesi her element yayı için ayrı ayrı denenir ve parçalar arasında en az bir kenar kalır; yer yoksa parçalar birleşir, bu yüzden gerçekleşen bölünme oranı %10'dan biraz düşüktür (4–5 kenarlık yay bölünemez). Yay uzunlukları elementlere rastgele sırayla verilir. Hat kenarları yaylardan boş kalan kenarlardan seçilir; dört element ve hat birlikte gelirse hat 1 kenara kırpılır. Hat kenarı en çok 4'tür.

**Kısıt:** bir karoda en az bir kenar hat dışı olmalıdır; beş kenarı hat olan karo üretilmez. Bu, hat kısıtına rağmen karonun oynanabilmesi içindir.

## 10. Görevler

**Geliş**

- Görev, desteden çekilen bir karoya rastgele iliştirilir ve o karodaki bir element bloğuna ya da hatna bağlanır.
- Karo başına görev olasılığı %20'dir (M4-2 denge ayarı; ilk değer %15). Açık her görev bu olasılığı düşürür (açık görev başına ×0,85); sabit bir üst sınır yoktur.
- Görev gelen karoda bloklardan ya da hattan biri rastgele seçilir. Hat seçilirse Hat görevi gelir. Element bloğu seçilirse Büyütme görevi gelir; blok bir ihtiyaç elementine aitse ve karo Şimşek kenarı taşımıyorsa %20 olasılıkla onun yerine Enerji görevi gelir (Ege'nin kararı, 2026-11-16: karo kendi kendini enerjileyip bedava ödül almasın). Yalnızca Nötr taşıyan karoya görev gelmez. Görev zarı karonun deste sırasından türer; geri alıp karoyu başka yere koymak sıradaki karonun zarını yeniden attırmaz (Ege'nin kararı, 2026-11-17). Enerji görevinin bloğu konduğu anda zaten enerjili bir gruba katılırsa görev Büyütme görevine döner: hedef grubun o anki büyüklüğü + taban (Ege'nin kararı, 2026-11-17).
- Görevin hedefi karo ele geldiği anda hesaplanır ve elde değişmez. Görevli karo alta gönderilip geri gelirse hedef o anki haritaya göre yeniden hesaplanır; görevsiz karo geri gelince yeniden görev zarı atılmaz (Ege'nin kararı, 2026-11-16).
- Görevi tamamlamak zorunlu değildir; görev karosu sıradan karo gibi oynanabilir.

**Türler**

| Tür | Koşul | Ödül |
|---|---|---|
| **Büyütme** ("N+") | Göreve bağlı element grubu en az N kenara ulaşır | +6 karo (v1.3; önce 4) |
| **Hat** ("N+") | Göreve bağlı hat en az N karoya ulaşır | +6 karo (v1.3; önce 4) |
| **Enerji** | Göreve bağlı grubun kenarı bulunan karolardan birinde Şimşek kenarı olur (aktif olması gerekmez; kural paketi 1, 2026-11-17: önceden grubun enerjilenmesi gerekiyordu, başarı %19 idi) | +6 karo (v1.3; önce 4) |
| **Kapatma** (bayrak) | Göreve bağlı grubun açık kenarı ya da hattın açık ucu kalmaz | +2 karo (kural paketi 1: kolay görev, küçük ek ödül) |

**Kurallar**

- Haritada zaten bulunan kenarlar ve hat karoları, gruba ya da hatta bağlandıkları anda sayılır.
- **Büyütme hedefi:** N = o tipteki en büyük açık grubun büyüklüğü + görevli bloğun kenar sayısı + taban (Ege'nin kararı, 2026-11-17: görev her zaman en az taban kadar büyütme ister). Taban 4'ten başlar ve yerleştirilen her 40 karoda 1 artar (eğri paketi, 2026-11-17; önceden 25).
- **Hat hedefi:** görevin kendi hattı taban kadar uzatılır: elde "Hat +taban", karo konunca N = o anki hattın uzunluğu + taban (Ege'nin kararı, 2026-11-17; önceden en uzun açık hatta göreydi). Taban 2'den başlar (M4-2 denge ayarı; ilk değer 3) ve yerleştirilen her 80 karoda 1 artar (eğri paketi, 2026-11-17; önceden 40: geç oyunda Hat görevi %21 tamamlanıyordu).
- Hedefi aşmak görevi bozmaz. "Tam N" görevi ilk sürümde yoktur (konsey kararı).
- Grubu hedefe ulaşmadan kapanan Büyütme görevi ceza olmadan düşer ve yeni görev olasılığını düşürmeye devam etmez (Ege'nin kararı, 2026-11-16). Aynısı hattı hedefe ulaşmadan kapanan Hat görevine ve grubu kapanmış, gruptaki karolarda boşa bakan Şimşek kenarı kalmamış (artık enerjilenemeyen) Enerji görevine uygulanır.
- Bayraklar da açık görev sayılır; yeni görev olasılığını düşürür (Ege'nin kararı, 2026-11-16).
- Büyütme ya da Hat görevi tamamlanınca %25 olasılıkla (Paket G; önceden %50) aynı grup ya da hat için bir Kapatma görevi (bayrak) doğar. **Gezegende (v1.2) bayrak doğmaz (%0):** gezegen dolarken her grup kendiliğinden kapanır; bayrak %98 başarıyla bedava karoya dönmüştü.
- Aynı grupta birden çok bayrak birikebilir; grup kapandığında hepsi birden ödenir.
- Bayrağın süresi yoktur; ne zaman kapatılacağına oyuncu karar verir.
- Görev işaretinin üzerine gelindiğinde grubun açık kenarları ya da hattın açık uçları vurgulanır.

## 11. Kontroller (PC)

- Sol tık: karoyu yerleştirir.
- Sağ tık: karonun kenar içeriğini saat yönünde bir kenar kaydırır (beş durum).
- Alta gönder butonu: eldeki karoyu destenin altına gönderir (5 ücretsiz hak, sonra kullanım başına 1 karo).
- Sol altta **Menü** ve **Geri al** düğmeleri. Geri al son eylemi geri alır (tek adım); geri alınacak bir şey yoksa düğme kapalıdır (noktalı çerçeve). Oyun bitince geri alma yoktur.
- Menüde **Devam et**, **Oyunu bitir**, **Yeni oyun** düğmeleri; oyun sonunda **Yeni oyun**.
- Kısayollar ekranda yazılmaz ama çalışır: Esc menü, Z geri al, E oyunu bitir (menüde), R yeni oyun (yalnızca oyun sonunda).
- Oyun sürerken menüdeki **Yeni oyun** onay ister ("Emin misin? Tekrar bas"); yarım bırakılan oyun en yüksek skora girmez. **Oyunu bitir** skoru kaydeder (Ege'nin kararı, 2026-11-17).
- Kamera kaydırma ve yakınlaştırma tuşlarını Developer önerir.

## 12. Açık sorular

Güncel liste ve önerilerle birlikte `claude/Proje-Plani.md` bölüm 9'dadır.

**İlk sürümde olmayanlar:** oyunu kaydedip sonra devam etme (yalnızca en yüksek skor saklanır), "tam N" görevleri, joker karo, ek modlar, öğretici, ses ve sanat.
