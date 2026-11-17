# MarsRomantik — Backlog (v11)

Kural kaynağı: `claude/GDD.md` (v1.0). Süreç ve teknik çerçeve: `claude/Proje-Plani.md`.
Durumlar: Bekliyor, Devam, Konsey incelemesi, QA'de, Bitti, Geri döndü. **Geliştirme parça parça sürüyor; güncel durum `claude/Gelistirme-Parcalari.md`'de.**

**v11 değişikliği (Ege'nin kararı, 2026-11-15):** Mars teması kalktı; oyun soyut, minimalist ve 1-bit siyah-beyaz (Minit gibi). M1 ve sonrası yeni adlarla yazıldı (Daire, Üçgen, Kare, Artı, Şimşek, Hat, Nötr; nüfus yerine skor). M0-7 eklendi (Parça 6b). M0 bölümleri tarihsel kayıttır; eski adları korur. Toplam 27 iş.

**v10 değişikliği:** Son gözden geçirme. M1-2'deki hücre vurgusu çelişkisi giderildi (tüm sınır hücreleri); geri alma tek adım; görev tipi seçimi tanımlandı; kayıt sistemi ilk sürümde yok. M1-2, M1-6, M1-7, M3-1, M3-3, M4-2 ve M4-3 güncellendi.

**v9 değişikliği:** Ege'nin kararıyla konabilirlik denetimi, otomatik alta gönderme ve otomatik oyun sonu kaldırıldı; haklar bitince alta gönderme desteden 1 karo harcar. M1-2, M1-4 ve M1-7 güncellendi.

**v8 değişikliği:** İlk konsey oturumunun kararları işlendi (tutanak: `claude/Konsey/2026-11-13-ilk-oturum.md`). M1-2, M1-6, M1-7, M2-3, M2-4 ve M4-1 güncellendi. Toplam 26 iş.

**v7 değişikliği:** Tuş ataması kesinleşti (M0-5; M0'ın engeli kalmadı). Alta gönderme eklendi (M1-7). M1-2 ve M1-4 güncellendi. Kod artık QA'den önce konsey incelemesinden geçer. Toplam 26 iş.

## M0 — Izgara ve yerleştirme

### M0-0 Proje kurulumu — Bitti (2026-11-14; git deposu aynı gün sonradan kuruldu)
- Klasör yapısı ve asmdef dosyaları Proje Planı 3.2'ye uygun.
- `MarsRomantik.Core` UnityEngine'e referans vermiyor.
- Boş bir EditMode testi koşuyor.
- Git deposu ve `.gitignore` hazır. (2026-11-14: depo kuruldu, GitHub'a bağlı; belgeler `claude/` altında depoda.)

### M0-1 Altıgen koordinat sistemi — Bitti (2026-11-14)
- Eksenel (q, r) koordinat ve altı yön, Proje Planı 3.4'teki tabloyla birebir.
- Karşı kenar (i + 3) % 6.
- Hücre ↔ dünya konumu dönüşümü iki yönde tutarlı (gidiş dönüş aynı hücreyi verir).
- Saf C#; EditMode testleri geçiyor.
- **Bağımlılık:** M0-0

### M0-2 Karo veri modeli — Bitti (2026-11-14)
- Karonun altı kenarı bağımsızdır; her kenar yedi tipten biridir: Barınma, Gıda, Oksijen, Su, Elektrik, Yürüyen bant, Regolit.
- Model her dizilişi kabul eder: altısı farklı, altısı aynı, karışık, tamamı Regolit. (Altı kenarı bant karo yalnızca üretimde engellenir, bkz. M1-1.)
- Karonun kendine ait bir tipi yoktur.
- Saat yönünde bir döndürme, i indeksindeki kenarı (i + 1) % 6'ya taşır; altı döndürme başlangıca döner.
- **Bağımlılık:** M0-1

### M0-3 Sonsuz harita — Bitti (2026-11-14)
- Hücreler koordinat → karo sözlüğünde; sabit boyut yok.
- Harita, (0, 0) hücresinde altı kenarı Regolit olan başlangıç karosuyla başlar.
- Dolu hücreye yerleştirme reddedilir.
- İlk karo dışında yerleştirme en az bir dolu komşu ister.
- M0'da bu iki koşul dışında yerleştirme reddedilmez; bant kısıtı M1-2'de eklenir.
- Negatif ve büyük koordinatlarda doğru çalışır.
- **Bağımlılık:** M0-2

### M0-4 Karo görünümü — Bitti (2026-11-14; kamera 55° eğik, Ege onayladı)
- Karo, kalınlığı olan bir altıgen prizmadır; üst yüzü altı üçgen dilime bölünür ve her dilim kendi kenar tipinin rengindedir. Yan yüzler daha koyu.
- Yedi kenar tipinin yedi ayrı rengi vardır.
- Her dilimin üstünde tipini anlatan, kodla üretilmiş küçük ilkel şekiller durur (Ege'nin kararı, 2026-11-14): Barınma kubbe, Gıda alçak sera kutusu, Oksijen ince kule ya da koni, Su düz havuz, Elektrik eğik güneş paneli, Regolit küçük kaya. Bant, merkezde birleşen yükseltilmiş mor şeritle çizilir. Dış model dosyası kullanılmaz.
- Şekiller süstür: kenar tipi dilimin renginden okunabilir kalır; şekiller dilimin sınırından taşmaz.
- Aynı karo her zaman aynı görünür (şekillerin yerleşimi deterministiktir).
- Altısı farklı bir karo da, tek tipli bir karo da doğru çizilir.
- Renkler ve şekil ayarları (kalınlık, boşluk, şekil ölçeği, şekillerin tek tek boyutu, bant ölçüleri, ışık) tek bir palet varlığından okunur. Şekillerin iç oranları kodda sabittir.
- Görünüm katmanı kural kararı vermez.
- Sahnede (`Main` sahnesi) yukarıdan, 55° eğik bakan ortografik kamerayla harita görünür.
- **Bağımlılık:** M0-2

### M0-5 Döndürme ve yerleştirme girdisi — Bitti (2026-11-14)
- Eldeki karo imleci izler, en yakın boş komşu hücreye oturur.
- Sağ tık karoyu saat yönünde 60° çevirir; sol tık karoyu yerleştirir.
- Konulabilir hücreler (dolu komşusu olan boş hücreler) vurgulanır.
- Yerleştirme sonrası yeni karo ele gelir (M0'da rastgele).
- **Bağımlılık:** M0-3, M0-4

### M0-6 Kamera — Bitti (2026-11-14)
- Kaydırma ve yakınlaştırma çalışır; yakınlaştırma sınırlı.
- Kamera hareketi oyun durumunu değiştirmez.

### M0-7 Soyut 1-bit görünüm (Parça 6b) — Bitti (2026-11-15; Ege denedi ve beğendi)
Ege'nin kararı (2026-11-15): Mars teması kalkar; oyun soyut, minimalist ve Minit gibi siyah-beyaz olur. M0-4'ün renk ve şekil kriterlerinin yerini alır.
- Kenar tipleri kodda ve belgelerde yeni adlarıyla anılır; `EdgeType` sayısal değerleri değişmez (Nötr = 0).
- Ekrana yalnızca iki renk çıkar: siyah ve beyaz. Gri yerine piksel deseni kullanılır.
- Kamera düşük çözünürlüklü bir hedefe (640×360) çizer; görüntü ekrana keskin piksellerle, sığan en büyük tam sayı katıyla büyütülür. Kamera kayarken piksel adımına oturur.
- Dört ihtiyacın her birinin dilim deseni farklıdır; Şimşek koyu (siyah üstünde nokta) ama siyah zeminden ayrılır; Nötr ve Hat düz beyazdır. Yan yüzler dama desenidir.
- Dört ihtiyacın ve Şimşek'in sembolü vardır (● ▲ ■ ✚ ve zikzak). Açık dilimde siyah sembol (beyaz hale), koyu dilimde beyaz. Her blok (bitişik aynı tip kenarlar) için tek sembol; blok büyüdükçe sembol büyür (2026-11-15 iyileştirmesi). Nötr ve Hat'ın sembolü yoktur; Hat siyah şerittir.
- Semboller karoyla dönmez; dilimin içinde kalır (palet uç değerlerinde de); en uzak yakınlaştırmada boyu en az 10 düşük çözünürlüklü pikseldir.
- Sembol siluetleri birbirinden ayrılır (hiçbir çiftin örtüşmesi %80'e ulaşmaz).
- İmleç ekran pikselinden kamera pikseline doğru çevrilir; görüntünün dışındaki boşluğa tıklamak karo koymaz.
- Görsel QA, menüdeki "QA ekran görüntüleri" aracıyla en yakın, varsayılan ve en uzak yakınlaştırmada yapılır.
- **Bağımlılık:** M0-4, M0-5, M0-6

## M1 — Deste ve oyun döngüsü

### M1-1 Tohumlu deste — Bitti (2026-11-15; Ege denedi ve onayladı)
- Karo üretimi GDD bölüm 9'daki beş adımı izler: tip sayısı seçimi, ağırlıklı tip seçimi, element yayları ve yay bölme, hat kenarı ataması, kalanların Nötr olması.
- Tip sayısı dağılımı, tip ağırlıkları, yay bölme olasılığı ve karo başına hat kenarı aralığı `GameConfig` içinden okunur.
- Yeterince büyük bir örneklemde tamamı Nötr, tek tipli, karışık, altısı aynı element ve altısı farklı karoların hepsi üretilebilir.
- Altı kenarı hat olan karo hiçbir zaman üretilmez; her karoda en az bir hat dışı kenar vardır.
- Hat kenarları bitişik olmak zorunda değildir (düz, kavisli, çatallı).
- Aynı tohum aynı karo dizisini verir.
- Başlangıç sayısı yapılandırmadan okunur; her yerleştirme desteyi 1 azaltır.
- **Bağımlılık:** M0-2

### M1-2 Kenar uyumu ve hat kısıtı — Bitti (2026-11-15; Ege denedi ve onayladı)
- Karşılıklı iki kenar aynı tipteyse uyumlu, farklıysa uyumsuz.
- Nötr–Nötr uyumludur.
- Boş hücreye bakan kenar ne uyumlu ne uyumsuzdur.
- Beş element ve Nötr için uyumsuzluk yerleştirmeyi engellemez.
- Hat kısıtı: bir hat kenarı ile hat olmayan bir kenar karşı karşıya gelecekse yerleştirme reddedilir (iki yönde de). Boş hücreye bakan hat kenarı serbesttir.
- Eldeki karonun mevcut dönüşüyle konabileceği tüm sınır hücreleri vurgulanır; hat yüzünden kapalı olanlar ayrı bir işaretle gösterilir; karo döndürülünce vurgu yenilenir. Kapalı işareti Artı sembolüne (✚) benzememeli (konsey uyarısı, 2026-11-14).
- ~~Elde tutulan karo için kenar uyumu önizlenir.~~ Ege'nin kararıyla kaldırıldı (2026-11-15): Dorfromantik'teki gibi oyuncu uyumu desenlerden görür. Uyuşmayan kenar hata değildir, yalnızca puan vermez. Tek yasak hat kısıtıdır; o da hücredeki ⊘ ile gösterilir.
- Vurgu yalnızca gösterimdir: oyun, karonun hiçbir yere konamadığı sonucunu çıkarmaz ve buna bağlı bir kural işletmez.
- Tıkanma ölçülür (konsey, Parça 7 incelemesi): alta gönderme Parça 11'de geldiği için Parça 8–11 arasında elde konamayan karo kalabilir. Çok tohumlu bir benzetimle (ör. 1000 tohum × 40 karo) kaç oyunun tıkandığı ölçülür ve teslim notuna yazılır. Bu bir ölçümdür, oyun kuralı değildir; oran yüksekse çıkış yolu Ege'ye götürülür.
- **Bağımlılık:** M0-3

### M1-3 Kusursuz yerleştirme — Bitti (2026-11-15; Ege denedi, onayladı)
- Altı komşusu dolu ve altı kenarı uyumlu karo kusursuzdur.
- Yerleştirme anında ya da sonradan komşu eklenince tetiklenir.
- Tek hamle birden fazla karoyu kusursuz yapabilir; her biri ayrı ödül verir.
- Bir karo en fazla bir kez ödül verir.
- Ödül: desteye +1.
- **Bağımlılık:** M1-1, M1-2

### M1-4 Oyun oturumu ve oyun sonu — Bitti (2026-11-15; Ege denedi, onayladı)
- Hamle çekirdeğe tek komutla girer; sonuç olaylarla bildirilir.
- Karo oyundan atılamaz; tek erteleme yolu alta göndermedir (M1-7).
- Deste 0 olduğunda ve elde karo kalmadığında oyun biter.
- Aynı hamlede kazanılan karo oyun sonunu önler.
- Oyuncu oyunu istediği an menüden bitirebilir; o andaki skor kaydedilir.
- Oyun sonu ekranı skoru gösterir; yeni oyun başlatılabilir.
- **Bağımlılık:** M1-3

### M1-5 Temel arayüz — Bitti (2026-11-15; Ege denedi ve onayladı)
- Kalan karo sayısı, eldeki karo ve sıradaki iki karo görünür.
- Kusursuz yerleştirme kısa bir görsel geri bildirim verir.
- **Bağımlılık:** M1-4

### M1-6 Geri alma — Bitti (2026-11-15; Ege denedi ve onayladı)
- Oyuncu son eylemini (yerleştirme ya da alta gönderme) geri alabilir.
- Geri alma tek adımdır: geri aldıktan sonra yeni bir eylem yapılmadan tekrar geri alınamaz.
- Değişmez: geri al(uygula(durum, eylem)) = durum. Harita, deste sırası ve sayısı, kusursuzluk ödülleri, görev durumları, yeni çekilen görevler ve kalan alta gönderme hakkı eylemden önceki haline döner.
- Alta gönderme geri alınınca hak (ücretli kullanımda çıkarılan karo) iade edilir.
- Geri alınan karo tekrar ele gelir; sıradaki karolar değişmez (yeniden zar atılmaz).
- Oyun sonu ekranından sonra geri alma yapılamaz.
- Konsey (Parça 9 incelemesi): geri alma, kusursuz ödülünü alan hücreleri, kazanılan karo sayısını, desteye eklenen ödül karolarını ve destenin üreteç durumunu da geri yükler; "kusursuz → geri al → yeniden koy" ödülü iki kez vermez, kaybettirmez ve ödül karosu aynı kalır. Doğal oyun sonu kesindir (Ege'nin kararı, 2026-11-15): son karoyu koyup oyun bitince geri alınamaz.
- **Bağımlılık:** M1-4

### M1-7 Alta gönderme — Bitti (2026-11-15; Ege oynadı ve onayladı, M1 tamam)
- Destenin yanında, kalan hak sayısını gösteren küçük bir buton vardır.
- Oyun başına hak sayısı yapılandırmadan okunur (başlangıç değeri 5).
- Butona basınca eldeki karo destenin en altına gider, sıradaki karo ele gelir; deste sayısı değişmez.
- Alta gönderilen karo, önündeki tüm karolar oynandıktan sonra aynı kenarlarla ve varsa aynı görevle geri gelir.
- Ücretsiz haklar bitince buton çalışmaya devam eder: her kullanım, destede en alttaki, daha önce alta gönderilmemiş karoyu oyundan çıkarır (gönderilen karoyu değil) ve deste sayısını 1 azaltır. Buton bu durumda bedeli gösterir. (Ege'nin kararı, 2026-11-15: saklanan karolar bedel olmaz; uygun karo yoksa buton pasif.)
- Ücretsiz kullanımda destede eldeki karodan başka en az 1 karo, ücretli kullanımda en az 2 karo yoksa buton pasiftir.
- Konamayan karo için özel bir kural yoktur: otomatik gönderme, otomatik oyun sonu ya da konabilirlik denetimi yapılmaz.
- Ücretli kullanım geri alınınca çıkarılan karo desteye aynı yerine döner.
- Konsey (Parça 10): alta gönderme geri alma kaydına yeni bir tür olarak eklenir (`UndoKind`). Deste değişmezine uyar: el destenin sonuna eklenir, ücretli kullanım karo silmez (bedel bir işarettir; "sıradakini atlar" önerisi GDD ile çeliştiği için uygulanmadı). Test: alta gönder → geri al → durum aynı.
- Yeni oyunda hak sayısı sıfırlanır.
- **Bağımlılık:** M1-4, M1-5, M1-6

## M2 — Elementler ve skor

### M2-1 Bloklar ve gruplar — Bitti (2026-11-15; Ege onayladı)
- Beş elementin (Daire, Üçgen, Kare, Artı, Şimşek) hepsinde, bir karoda bitişik duran aynı tipten kenarlar tek bloktur; 5 ve 0 numaralı kenarlar bitişiktir.
- Bitişik olmayan aynı tipten kenarlar ayrı bloklardır (ör. 0, 2, 4 numaralı Artı kenarları üç ayrı blok).
- Altı kenarı aynı tipte olan karo tek bir 6'lık bloktur.
- Uyumlu iki kenarın blokları aynı gruptadır; tek başına duran blok da bir gruptur.
- Grup büyüklüğü, gruptaki kenar sayısıdır.
- Her grubun açık kenar sayısı bilinir; açık kenarı kalmayan grup kapalıdır.
- Tek hamlede birden çok grubun birleşmesi doğru işlenir (aynı karonun iki ayrı bloğunun dışarıdan birleşmesi dahil).
- Nötr blok ya da grup oluşturmaz; hatlar M2-2'de izlenir.
- Güncelleme artımlıdır; tüm harita taranmaz.
- **Bağımlılık:** M1-2

### M2-2 Hat — Bitti (2026-11-15; Ege'nin denemesi bekleniyor)
- Aynı karodaki tüm hat kenarları, bitişik olmasa da birbirine bağlıdır (hat karonun içinden geçer).
- Uyumlu hat kenarlarıyla bağlanan karolar tek hat oluşturur; iki hattın tek hamlede birleşmesi doğru işlenir.
- Hat uzunluğu, hattaki karo sayısıdır (kenar sayısı değil).
- Her hattın açık uç sayısı bilinir; açık ucu kalmayan hat kapalıdır.
- Hat üretime ve verime katkı yapmaz.
- **Bağımlılık:** M1-2

### M2-3 Şimşek çarpanı — Bitti (2026-11-15; Ege'nin denemesi bekleniyor)
- Bir Şimşek kenarı başka bir Şimşek kenarıyla uyumlu hale gelince aktif olur.
- Aktif Şimşek kenarı taşıyan karoda kenarı bulunan her grup enerjilidir; enerji grubun tamamına yayılır.
- Enerjisiz grup büyüklüğü kadar, enerjili grup büyüklüğünün çarpan katı kadar üretir. Çarpan yapılandırmadan okunur (başlangıç ×2).
- Çarpan tam sayıyken yuvarlama yoktur; kesirli çarpanda yuvarlama tek noktada, ihtiyaç toplamında aşağı doğru yapılır.
- Hiçbir yerleştirme herhangi bir ihtiyaç değerini düşürmez (özellik testi).
- Enerjili gruplar görsel olarak ayırt edilir (1-bit: renk değil desen ya da çerçeve).
- **Bağımlılık:** M2-1

### M2-4 Üretim ve skor — Bitti (2026-11-15; Ege'nin denemesi bekleniyor)
- Her element kenarı 1 birim üretir; grup, büyüklüğü kadar üretir.
- 3 bitişik Üçgen kenarlı tek bir karo, komşusu olmadan 3'lük bir grup oluşturur (enerjisizse 3, enerjiliyse 6 üretir).
- Daire, Üçgen, Kare ve Artı değeri, o tipteki tüm grupların üretimlerinin toplamıdır. Artı için kaynak şartı yoktur.
- Şimşek ve hat skor hesabına girmez.
- Skor = min(Daire, Üçgen, Kare, Artı).
- Her hamleden sonra yeniden hesaplanır; hamle dışında değişmez.
- **Bağımlılık:** M2-1, M2-3

### M2-5 İhtiyaç arayüzü — Bitti (2026-11-16; Ege'nin denemesi bekleniyor)
- Dört ihtiyaç değeri ve skor görünür.
- Darboğaz olan ihtiyaç vurgulanır.
- Karo elde tutulurken, konacağı hücre için değerlerdeki değişim önizlenir.
- Konsey (Parça 13–14): önizleme haritayı, sınırı ve geri alma kaydını değiştirmeden yapılır (grupların ve hatların günlüğüyle bir deneme çerçevesi açılıp geri sarılır); ihtiyaç hesabı her denemede liste ayırmaz.
- **Bağımlılık:** M2-4

## M3 — Görevler

### M3-1 Büyütme görevi — Bitti (2026-11-16; Ege'nin denemesi bekleniyor. Hat seçimi ve Enerji istisnası Parça 17'de yapıldı; görev işareti karoda Parça 18'de)
- Element ya da hat kenarı taşıyan karo, yapılandırmadaki olasılıkla görev taşır; karodaki bloklardan ya da hattan biri rastgele seçilir. Yalnızca Nötr taşıyan karoya görev gelmez.
- Element bloğu seçilirse Büyütme görevi gelir (Enerji görevi istisnası için bkz. M3-3); hat seçilirse Hat görevi gelir.
- Görevin hedefi karo ele geldiği anda hesaplanır ve sonradan değişmez.
- Açık her görev, yeni görev olasılığını yapılandırmadaki çarpanla düşürür; sabit üst sınır yoktur.
- Hedef: o tipteki en büyük açık grubun büyüklüğü + taban. Taban yapılandırmadaki değerden başlar ve yerleştirilen karo sayısıyla artar.
- Haritada zaten bulunan kenarlar, gruba bağlandıkları anda sayılır.
- Görev karosu görev tamamlanmadan da sıradan karo gibi oynanabilir.
- Hedefe ulaşılınca görev tamamlanır; desteye +5.
- Hedefi aşmak görevi bozmaz. Görev süresizdir.
- Ege'nin kararları (2026-11-16): her karo için zar bir kez atılır (görevsiz karo alta gönderilip geri gelince yeniden atılmaz); görevli karo geri gelince hedef o anki haritaya göre yeniden kurulur; grubu hedefe ulaşmadan kapanan görev ceza olmadan düşer ve olasılığı düşürmez.
- Konsey (Parça 15–16), Parça 17'nin ilk adımı: görev akışı zar → tür seçimi → hedef olarak ayrılır, tamamlanma türe göre değerlendirilir; görev bağlantısı genelleşir (hat düğümü, enerji, kapalılık).
- **Bağımlılık:** M2-1

### M3-2 Kapatma görevi — Bitti (2026-11-16; Ege'nin denemesi bekleniyor)
- Büyütme görevi tamamlanınca yapılandırmadaki olasılıkla aynı grup için bir kapatma görevi (bayrak) doğar.
- Grubun açık kenarı (hatta açık ucu) kalmayınca tamamlanır; ödül desteye +5.
- Aynı grupta birden çok bayrak birikebilir; grup kapanınca hepsi ayrı ayrı ödenir.
- Bayrağın süresi yoktur.
- **Bağımlılık:** M3-1

### M3-3 Hat ve enerji görevleri — Bitti (2026-11-16; Ege'nin denemesi bekleniyor)
- Hat görevi: göreve bağlı hat en az N karoya ulaşınca tamamlanır. N = en uzun açık hattın uzunluğu + taban; taban yapılandırmadan okunur ve yerleştirilen karo sayısıyla artar.
- Enerji görevi: görev için seçilen blok bir ihtiyaç elementine aitse ve enerjili değilse, yapılandırmadaki olasılıkla (başlangıç %20) Büyütme yerine Enerji görevi gelir. Göreve bağlı grup enerjili olunca tamamlanır.
- İkisinin de ödülü desteye +5; ikisi de süresizdir.
- Hat görevi tamamlanınca yapılandırmadaki olasılıkla hat için kapatma görevi doğar.
- Ege'nin kararları (2026-11-16): Enerji görevi yalnızca Şimşek kenarı taşımayan karonun ihtiyaç bloğuna gelir ("blok enerjili değilse" böyle okunur); grubu kapanmış ve artık hiç enerjilenemeyen Enerji görevi düşer; bayraklar açık görev sayılır (olasılığı düşürür). Hattı hedefe ulaşmadan kapanan Hat görevi de Büyütme gibi düşer (yorum).
- M3-4 için konsey (Parça 17): görev işaretleri hücre başına yığın olarak çizilir (bayrak ana görevinin hücresini taşır); açık kenar ve uçların vurgusu için çekirdeğe "grubun açık kenarları" ve "hattın açık uçları" sorguları eklenir, görünüm kural hesaplamaz.
- **Bağımlılık:** M2-2, M2-3, M3-1

### M3-4 Görev arayüzü — Bitti (2026-11-17)
- Görev, karo üstünde hedef ve ilerlemeyle görünür.
- Görev işaretinin üzerine gelince grubun açık kenarları vurgulanır.
- Tek hamlede birden çok görev tamamlanabilir; ödüller toplanır.
- **Bağımlılık:** M3-1

## M4 — Denge ve kayıt

### M4-1 Bot simülasyonu — Bitti (2026-11-17)
- Rastgele ve açgözlü bot, sahne açmadan çekirdek üzerinde oyun oynar.
- Çıktı: oyun uzunluğu, kusursuz oranı, karo başına görev, darboğaz dağılımı, enerjili grup oranı, hat kısıtıyla geçersiz kalan hücre sayısı, hiçbir yere konamayan karo sıklığı, hat görevi tamamlanma oranı.
- Rastgele bot ile açgözlü botun skor farkı raporlanır (yerleştirme kararının skora etkisi).
- Elektriği yok sayan botun skorunun elektrik kullanan botun skoruna oranı ve tek bir elektrikli karonun toplam üretimdeki en yüksek payı raporlanır.
- **Bağımlılık:** M3

### M4-2 Denge ayarı — Bitti (2026-11-17; varsayım, Ege onayı bekleniyor)
- PM, simülasyon verisiyle `GameConfig` değerlerini günceller ve gerekçesini karar kaydına yazar.
- Ayarlanabilir değerler: deste yüksekliği, görev olasılığı, görev zorluğu (taban ve artışı), bayrak olasılığı, enerji görevi olasılığı, enerji çarpanı, alta gönderme hakkı, tip sayısı dağılımı, tip ağırlıkları.
- **Bağımlılık:** M4-1

### M4-3 Highscore kaydı — Bitti (2026-11-17)
- En yüksek skor yerel olarak kaydedilir ve oyun sonunda gösterilir.
- Oyunun tohumu skorla birlikte saklanır.
- Oyunu kaydedip devam etme ilk sürümde yoktur; yalnızca en yüksek skor saklanır.
- **Bağımlılık:** M2-4

## Organik altıgen sonrası notlar (2026-11-16)

- `CellMeshCache`: hücreye özel mesh önbelleği MapView, EnergyView ve FrontierHighlightView'da tekrar ediyor; bir sonraki örtüden önce ortak sınıfa (Zanaatkâr).
- Enerji zikzağı: sabit diş aralığı, kenar başına tam sayı diş; zikzak sembolleri ezmesin (Görsel Tasarımcı).
- Sıradaki karolar panelinde desen yoğunluğu küçük önizlemede çamurlaşıyor (Görsel Tasarımcı).
- Enerji (Şimşek) karosunun koyu silueti siyah zeminde eriyor: 1 px beyaz kontur denenebilir (Görsel Tasarımcı).
- HudView'deki görev etiketi kısmı ayrı `QuestTagView` bileşenine çıkarılmalı; HudView için geri alma/duraklatma testleri (Mimar, Şüpheci, Parça 18).
- Görev etiketleri: komşu hücre etiketleri çakışıyor, ekran kenarında kırpılıyor (Parça 18 bilinen sınır).
