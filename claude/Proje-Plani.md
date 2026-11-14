# MarsRomantik — Proje Planı ve Unity Hazırlığı (v1.9)

Tarih: 2026-11-13. Durum: **geliştirme**. Her seferinde yalnızca bir parça yapılır; güncel durum `claude/Gelistirme-Parcalari.md`'dedir.

Bu doküman PM, Developer ve QA rollerinin ortak çalışma kılavuzudur. Her rol işe başlamadan önce bunu okur.

**v1.9 değişikliği:** Unity projesi 3D şablonla açıldı (Ege'nin kararı); Parça 1'de sürüm ve ayarlar yazıldı; karo görünümü prizma ve ilkel şekillerle tanımlandı (Ege'nin kararı). Bölüm 3.1, 3.4, 4 ve 10 değişti.

**v1.8 değişikliği:** Son gözden geçirme: hücre vurgusu, tek adımlı geri alma, kayıt sisteminin kapsam dışı olması ve görev tipi seçimi işlendi; iki denge riski eklendi. Bölüm 5, 7, 8 ve 9 değişti.

**v1.7 değişikliği:** Ege'nin kararıyla konabilirlik denetimi ve otomatik alta gönderme kaldırıldı; haklar bitince alta gönderme 1 karo harcar. Bölüm 4, 5, 7, 8 ve 9 değişti.

**v1.6 değişikliği:** İlk konsey oturumunun kararları işlendi. Bölüm 5, 7, 8 ve 9 değişti.

**v1.5 değişikliği:** Konsey kuruldu (`claude/Konsey.md`); tuş ataması kesinleşti; alta gönderme eklendi. Bölüm 1, 2, 4, 5, 7, 8, 9 ve 10 değişti.

**v1.4 değişikliği:** GDD v0.5'e uyarlandı: yürüyen bant eklendi (ray gibi, kısıtlı), Su ve Elektrik element oldu, buz yatakları kalktı. Bölüm 3.3, 3.5, 4, 5, 6, 7, 8 ve 9 değişti.

## 1. Okuma sırası

| Sıra | Doküman | İçerik | Kim günceller |
|---|---|---|---|
| 1 | `claude/Proje-Plani.md` | Süreç, teknik çerçeve, hazırlık (bu dosya) | PM |
| 2 | `claude/GDD.md` | Oyun kuralları ve sayılar. **Kural kaynağı** | PM |
| 3 | `claude/Karar-Kaydi.md` | Ege'nin kararları ve bekleyen varsayımlar | PM |
| 4 | `claude/Backlog.md` | Kilometre taşları, işler, kabul kriterleri, durumlar | PM |
| 4a | `claude/Gelistirme-Parcalari.md` | Geliştirmenin 20 parçası ve çalışma kuralı: her seferinde yalnızca bir parça | PM |
| 5 | `claude/Dorfromantik-Uyarlama.md` | Dorfromantik kurallarının madde madde analizi ve bizdeki karşılıkları; bir kuralın gerekçesi sorulduğunda bakılır | PM |
| 6 | `claude/Konsey.md` | Konseyin üyeleri, yetkisi ve karar usulü | Başkan |
| 7 | `claude/Konsey/<tarih>-<konu>.md` | Konsey oturum tutanakları | Başkan |
| 8 | `claude/Teslim/<iş-no>.md` | Developer teslim notları | Developer |
| 9 | `claude/QA/<iş-no>.md` | QA raporları | QA |

Çelişki olursa öncelik: Ege'nin son mesajı > Karar Kaydı > GDD > Backlog > bu plan.

## 2. Roller ve el değiştirme

| Rol | Sahip olduğu | Yapmadığı |
|---|---|---|
| **PM** | GDD, karar kaydı, backlog, kapsam, öncelik | Kod yazmaz, test koşmaz |
| **Developer** | Unity projesi, C# kodu, EditMode testleri, teslim notu | Kural uydurmaz, denge sayısı seçmez |
| **QA** | Test planı, senaryolar, hata raporu, sürüm görüşü | Kodu düzeltmez, kural koymaz |
| **Konsey** | Kural, sayı, mimari ve doküman kararları; kod incelemesi | Ege'nin kararlarını değiştirmez; kod yazmaz |

**Bir işin yaşam döngüsü**

1. **Bekliyor** — PM işi kabul kriterleriyle backlog'a yazar. Kural ya da kapsam kararı gerekiyorsa önce konsey karar verir.
2. **Devam** — Developer işi alır. Kural belirsizse durur; PM konuyu konseye taşır.
3. **Konsey incelemesi** — Kod, konseyin kod incelemesinden geçer; engelleyici ve yüksek bulgular kapatılır.
4. **QA'de** — Developer teslim notu yazar: ne eklendi, hangi kriterler karşılanıyor, bilinen eksikler, nasıl denenir, derlenip çalıştırıldı mı.
5. **Bitti** ya da **Geri döndü** — QA her kabul kriterini tek tek doğrular ve rapor yazar. Hata varsa iş Developer'a döner.
6. PM backlog durumunu günceller. Bir kilometre taşının tüm işleri Bitti olunca Ege oynar ve bir sonrakine onay verir.

**Bitti tanımı:** tüm kabul kriterleri QA tarafından doğrulandı, EditMode testleri geçiyor, konsolda hata yok, cozy sözleşmesi (bkz. 7) bozulmadı.

## 3. Teknik çerçeve

### 3.1 Ortam

- **Unity:** 6000.3.28f1 (Unity 6). Bu sürüm değiştirilmez.
- **Şablon:** 3D (Ege'nin kararı, 2026-11-14; tercih Universal 3D, yani URP). Oyun yine üstten görünen düz altıgenlerden oluşur: harita XZ düzleminde durur, kamera yukarıdan bakan ortografik kameradır, karolar ışıktan etkilenmeyen (Unlit) malzemeyle çizilir. Render hattı: URP 17.3.0. Active Input Handling: yalnızca Input System. Asset Serialization: Force Text.
- **Paketler:** Input System 1.20.1, Test Framework 1.6.0. Başka paket PM onayı olmadan eklenmez.
- **Hedef:** PC (Windows), fare ve klavye, yatay ekran.
- **Sürüm kontrolü:** Şimdilik yok (Ege'nin kararı, 2026-11-14). `.gitignore` ve `.gitattributes` hazır; git başlatılınca her iş ayrı commit olur, mesajda iş numarası yazar (ör. `M0-2: karo veri modeli`).

### 3.2 Klasör yapısı

```
Assets/MarsRomantik/
  Core/            Saf C# kural çekirdeği (asmdef: MarsRomantik.Core, UnityEngine referansı yok)
  Game/            MonoBehaviour'lar, görünüm, girdi, arayüz (asmdef: MarsRomantik.Game)
  Data/            ScriptableObject varlıkları: GameConfig, renk paleti, görev ayarları
  Scenes/          Main.unity
  Tests/EditMode/  Çekirdek testleri (asmdef: MarsRomantik.Tests.EditMode)
  Tests/PlayMode/  Sahne düzeyi testler
  Editor/          Denge simülasyonu aracı (M4)
```

### 3.3 Mimari ilkeler

- **Çekirdek ve görünüm ayrı.** Tüm kurallar `Core` içinde, Unity'siz çalışır. `Game` katmanı çekirdeği dinler ve çizer.
- **Tek giriş noktası.** Oyuncu hamlesi çekirdeğe tek bir komutla girer (karo, hücre, dönüş). Çekirdek sonucu olaylarla bildirir: karo yerleşti, kusursuz oldu, görev bitti, deste değişti, nüfus değişti, oyun bitti.
- **`Update` içinde kural yok.** Hiçbir oyun durumu zamana bağlı değişmez.
- **Deterministik.** Deste ve görevler tek bir tohumdan türetilir. Aynı tohum ve aynı hamle dizisi aynı sonucu verir.
- **Veri odaklı.** Bölüm 5'teki tüm sayılar `GameConfig` varlığından okunur.
- **Artımlı gruplar.** Grup takibi her hamlede tüm haritayı taramaz.
- **Kenar birimdir, karo değil.** Kurallar kenar düzeyinde çalışır. Karoya tip atayan ya da karo tipine göre dallanan kod yazılmaz.

### 3.4 Altıgen sözleşmesi

Tüm roller aynı tanımı kullanır:

- **Yönelim:** sivri uçlu (pointy-top) altıgen.
- **Koordinat:** eksenel (q, r). r ekranda aşağı doğru artar.
- **Kenar indeksleri**, saat yönünde:

| İndeks | Yön | Komşu (dq, dr) |
|---|---|---|
| 0 | Doğu | (+1, 0) |
| 1 | Güneydoğu | (0, +1) |
| 2 | Güneybatı | (−1, +1) |
| 3 | Batı | (−1, 0) |
| 4 | Kuzeybatı | (0, −1) |
| 5 | Kuzeydoğu | (+1, −1) |

- **Karşı kenar:** (i + 3) % 6.
- **Döndürme:** saat yönünde bir adım, i indeksindeki kenarı (i + 1) % 6 indeksine taşır.
- **Bitişik kenarlar:** i ile (i + 1) % 6. Yani 5 ile 0 bitişiktir.
- **Başlangıç:** iniş modülü (0, 0) hücresindedir.
- **Dünya düzlemi:** harita XZ düzlemindedir, Y yukarıdır. Kamera yukarıdan baktığı için ekranın yukarısı +Z'dir; r arttıkça hücre −Z yönüne (ekranda aşağı) gider. Hücre merkezi: x = boyut · √3 · (q + r/2), z = −boyut · 1,5 · r.

### 3.5 Çekirdek modüller

| Modül | Sorumluluk | Kilometre taşı |
|---|---|---|
| HexCoord, HexDirection | Koordinat, komşuluk, dünya konumu | M0 |
| EdgeType, Tile | Yedi kenar tipi, altı bağımsız kenar, döndürme | M0 |
| HexMap | Sonsuz hücre deposu; boş komşu hücre kontrolü | M0 |
| PlacementRules | Kenar uyumu, bant kısıtı, geçerli hücre ve dönüşler, kusursuzluk | M1 |
| Deck | Tohumlu, kenar bazlı karo üretimi, sayaç | M1 |
| GameSession | Hamle komutu, geri alma, olaylar, oyun sonu | M1 |
| GroupTracker | Beş element için karo içi bitişik bloklar, karolar arası gruplar, grup büyüklüğü, açık kenarlar | M2 |
| ConveyorTracker | Bant hatları, hat uzunluğu (karo sayısı), açık uçlar | M2 |
| Production, Population | Kenar başına üretim, elektrik çarpanı, darboğaz | M2 |
| QuestSystem | Görev üretimi, ilerleme, ödül | M3 |
| Simulation, HighScore | Bot oyunları, skor kaydı | M4 |

## 4. Görsel ve arayüz (modelsiz)

- **Karo:** kalınlığı olan altıgen prizma (kodla üretilen mesh); üst yüz altı üçgen dilim, her dilim kendi kenar tipinin renginde, yan yüzler koyu. Bir karo altı farklı renkte de, tek renkte de olabilir. Karolar arasında ince koyu çizgi.
- **İlkel şekiller (Ege'nin kararı, 2026-11-14):** her dilimin üstünde tipini anlatan, kodla üretilmiş küçük şekiller: Barınma kubbe, Gıda alçak sera kutusu, Oksijen ince kule ya da koni, Su düz havuz, Elektrik eğik güneş paneli, Regolit küçük kaya. Şekiller süstür; tip dilimin renginden okunur.
- **Renkler:** Barınma turuncu, Gıda yeşil, Oksijen camgöbeği, Su mavi, Elektrik sarı, Yürüyen bant mor, Regolit kızıl kahve. Tek paletten okunur.
- **Bant:** bant kenarları karonun merkezinde birleşen mor şeritlerle çizilir; hattın karonun içinden geçtiği görünür.
- **İniş modülü:** gri çerçeveli, altı kenarı Regolit karo.
- **Konulabilir hücre:** soluk çerçeve; eldeki karonun mevcut dönüşüyle geçersiz olan hücreler çarpı işaretiyle gösterilir. **Uyum önizlemesi:** elde tutulan karonun uyumlu olacak kenarları parlak, uyumsuz olacak kenarları soluk gösterilir. **Kusursuz karo:** kısa parlama. **Görev:** karo üstünde sayı etiketi.
- **Arayüz:** kalan karo sayısı, nüfus (skor), dört ihtiyaç değeri ve darboğaz vurgusu, eldeki karo ve sıradaki iki karonun önizlemesi, geri al düğmesi, destenin yanında kalan ücretsiz hakkı (haklar bitince "−1 karo" bedelini) gösteren alta gönder butonu, menüde oyunu bitir seçeneği.
- **Yok:** dış model dosyası, doku, ses, animasyon, menü cilası. Bunlar M4 sonrasıdır.

## 5. Başlangıç sayıları

Hepsi denenmemiş başlangıç değeridir; M4'te simülasyonla ayarlanır.

| Ayar | Değer |
|---|---|
| Başlangıç destesi | 40 karo |
| Kusursuz yerleştirme | +1 karo |
| Görev ödülü | +5 karo |
| Element kenarı başına üretim | 1 birim |
| Enerji çarpanı | Enerjisiz grup ×1, enerjili grup ×2 (yedek ×1,5); enerji grubun tamamına yayılır |
| Karodaki tip sayısı | 0 tip %10, 1 tip %50, 2 tip %27, 3 tip %10, 4 ve üzeri %3 |
| Tip ağırlıkları | Barınma 21, Gıda 21, Oksijen 21, Su 21, Elektrik 10, Yürüyen bant 6 |
| Yay bölme olasılığı | %10 |
| Karo başına bant kenarı | 1 ile 3 arası; altı kenarı bant olan karo üretilmez |
| Görev çıkma olasılığı | Element ya da bant kenarı taşıyan karoda %15; açık görev başına ×0,85 |
| Büyütme hedefi | O tipteki en büyük açık grup + taban; taban 4, her 25 karoda +1 |
| Bant hedefi | En uzun açık hat (karo sayısı) + taban; taban 3, her 40 karoda +1 |
| Bayrak olasılığı | Tamamlanan büyütme ya da bant görevinde %50 |
| Kapatma ödülü | +5 karo |
| Görünen karo sayısı | Eldeki ve sonraki iki |
| Alta gönderme | Oyun başına 5 ücretsiz hak; sonrasında kullanım başına −1 karo |
| Enerji görevi olasılığı | Enerjisiz ihtiyaç bloğuna gelen görevde %20 |
| Geri alma | Tek adım |

## 6. Kilometre taşları

| | Kapsam | Ege'nin oynayıp onaylayacağı şey |
|---|---|---|
| **M0** | Izgara, karo, döndürme, yerleştirme, kamera | Renkli altıgenleri döndürüp sonsuz haritaya dizebiliyorum |
| **M1** | Deste, kenar uyumu, bant kısıtı, kusursuz yerleştirme, geri alma, oyun sonu | Deste bitene kadar oynayıp yeniden başlayabiliyorum |
| **M2** | Bloklar, gruplar, bant hatları, üretim, elektrik, nüfus, arayüz | Nüfusum artıyor, darboğazı görüyorum |
| **M3** | Büyütme, bant, enerji ve kapatma görevleri | Görev bitirip karo kazanıyorum |
| **M4** | Bot simülasyonu, denge ayarı, highscore kaydı | Oyun ne çok kısa ne bitmez; skorum kaydediliyor |

İşlerin tamamı ve kabul kriterleri `claude/Backlog.md` içindedir. Geliştirme 20 parçada, Ege'nin komutuyla birer birer yapılır (`claude/Gelistirme-Parcalari.md`). Sıra atlanmaz: bir kilometre taşı Ege onayı almadan sonrakine geçilmez.

## 7. QA stratejisi

**Cozy sözleşmesi** — her kilometre taşında yeniden doğrulanır:

1. Oyuncu hamle yapmadan oyun durumunda hiçbir şey değişmiyor.
2. Sayaç, tur limiti ya da zamanlı olay yok.
3. Eksik kaynak hiçbir şeyi yok etmiyor.
4. Görevler süresiz; başarısız olma durumu yok.
5. Bant kısıtı dışında hiçbir yerleştirme reddedilmiyor; karo oyundan atılamıyor, yalnızca alta gönderilebiliyor.

**Katmanlar**

- **EditMode testleri:** çekirdek kuralların tamamı. Developer yazar, QA eksik senaryoları listeler.
- **Kenar dizilişi senaryoları:** altısı farklı, altısı aynı, tamamı Regolit ve karışık karolar her kural için ayrı ayrı denenir.
- **Blok senaryoları:** bitişik üçlü (tek 3'lük blok), aralıklı üçlü (üç 1'lik blok), 5 ve 0 kenarlarını saran blok, altılı blok, aynı karonun iki bloğunun dışarıdan birleşmesi; aralıklı Su ve Elektrik kenarlarının da ayrı blok sayılması.
- **Bant senaryoları:** bant–bant yerleşimi, bant kenarına bant olmayan kenarın reddi (iki yönde), boş hücreye bakan açık uç, düz, kavisli ve çatallı karolarda karo içi bağlantı, iki hattın birleşmesi, hat uzunluğunun karo sayısıyla ölçülmesi, altı kenarı bant karonun hiç üretilmemesi.
- **Geri alma senaryoları:** kusursuzluk, görev tamamlama ve bayrak doğuran hamlelerin geri alınması; geri almadan sonra aynı karonun ve aynı sıradaki karoların gelmesi; art arda ikinci geri almanın mümkün olmaması.
- **Alta gönderme senaryoları:** hak sayımı, beşinci kullanımdan sonra ücretli kullanıma geçiş, gönderilen karonun aynı kenar ve görevle geri gelmesi, yeni oyunda hakların sıfırlanması, geri almada hak ya da karo iadesi, haklar bitince kullanım başına destenin 1 azalması, destede yeterli karo yokken butonun pasifleşmesi, konamayan karoda otomatik hiçbir şey olmaması.
- **Tohumlu senaryolar:** QA her hatayı tohum ve hamle dizisiyle raporlar, böylece birebir yeniden üretilir.
- **Elle oynama:** her kilometre taşı sonunda kabul kriterleri üzerinden.
- **Bot simülasyonu (M4):** rastgele ve açgözlü botlarla binlerce oyun. Ölçülenler: oyun uzunluğu, kusursuz oranı, karo başına görev, her elementin darboğaz olma sıklığı, enerjili grup oranı, bant kısıtıyla geçersiz kalan hücre sayısı, hiçbir yere konamayan karo sıklığı, iki bot arasındaki skor farkı.
- **Sürdürülebilirlik ölçüsü:** kusursuz oranı + 5 × karo başına görev. Hedef aralık M4'te belirlenir.

**Hata önem düzeyleri:** engelleyici (oynanamıyor), yüksek (kural yanlış), orta (arayüz yanıltıyor), düşük (kozmetik).

## 8. Riskler

| Risk | Etki | Önlem |
|---|---|---|
| Kenar kendisi ürettiği için Barınma, Gıda ve Oksijen toplamı yerleştirmeden çok çekilen karolara bağlı kalır | Strateji zayıflar, skor şansa döner | Yerleştirmenin etkisi elektrik, kusursuzluk ve görevlerden gelir; M4'te rastgele ve açgözlü bot skor farkı ölçülür, fark küçükse PM grup büyüklüğü bonusu önerir |
| Çok karışık karolar kusursuz yerleştirmeyi zorlaştırır | Deste hızlı erir, oyun kısa kalır | Tip sayısı dağılımı ayarı; M4'te kusursuz oranı ölçülür |
| Bant kısıtı hücreleri kilitler | Kusursuz yerleştirme zorlaşır, delikler kapanamaz | Bant ağırlığı en düşük; bant ana kümeden uzakta kurulabilir; M4'te geçersiz hücre sayısı ölçülür |
| Eldeki karonun hiçbir geçerli yeri kalmaz | Oyun tıkanır | Altı kenarı bant karo üretilmez; oyuncu karoyu alta gönderir (5 ücretsiz hak, sonra kullanım başına 1 karo); oyun konabilirliği denetlemez; son çare menüden oyunu bitirmektir; M4'te sıklığı ölçülür |
| Elektrik baskın strateji olur: tek elektrikli karo dev grupları ikiye katlar | Oyun tek stratejiye iner | Çarpan parametre; M4'te elektriksiz botun skor oranı ve tek karonun üretim payı ölçülür; gerekirse ×1,5 ya da karo bazlı yayılım |
| Bant üretmediği için yük gibi algılanır | Bant karoları sevilmez | Bant görevleri +5 karo verir; M4'te bant görevi tamamlanma oranı ölçülür |
| Bant karoları az olduğu için bant görevi nadiren tamamlanır (40 karoda yaklaşık 3–4 bantlı karo beklenir, ilk hedef 3 karo) | Bant görevi boşa gider | M4'te tamamlanma oranı ölçülür; gerekirse taban 2'ye iner ya da bant ağırlığı artar |
| Deste sürdürülemez: mevcut görev olasılığıyla ayakta kalmak için kusursuz oranının %40–50 olması gerekebilir (tahmin) | Oyun 40–60 karoda biter | M4'te ilk bakılacak sayı; görev olasılığı, ödül ya da başlangıç destesi ayarlanır |
| Altı farklı renkli karolar haritayı karıştırır | Okunamayan harita | Palet tek yerden; uyum önizlemesi; M2'de Ege okunabilirliği değerlendirir |
| Nüfus tek sayıya iner, his zayıf kalır | Ödül duygusu az | Darboğaz göstergesi; M2 sonunda değerlendirme |
| Kapsam büyür | M0 uzar | PM kapsam bekçiliği; yeni fikirler karar kaydına, backlog'un sonuna |

## 9. Açık sorular (konsey gündemi)

İlk oturum 2026-11-13'te yapıldı ve beş soru karara bağlandı (tutanak: `claude/Konsey/2026-11-13-ilk-oturum.md`). Kalanlar:

| # | Soru | Durum | Hangi işi bekletiyor |
|---|---|---|---|
| 1 | Joker karo | Konsey: ilk sürümde yok. M4'te tıkanma oranı ölçülünce yeniden görüşülür | M4-2 |
| 2 | "Tam N" görevleri | Konsey: ilk sürümde yok. M4 sonrası, görevin düşmediği bir biçimde yeniden görüşülür | — |
| 3 | Enerji çarpanı ve yayılımı | Konsey: ×2, grubun tamamına. M4'te elektrik baskın çıkarsa ×1,5 ya da karo bazlı yayılım | M4-2 |
| 4 | Terraform ölçeri | Kapsam dışı | — |

**İlk sürümde olmayanlar (Ege'nin kararı):** oyunu kaydedip devam etme; yalnızca en yüksek skor saklanır.

**Ege'nin kararı (2026-11-13):** konseyin "yeri olmayan karo ücretsiz alta gitsin" tavsiyesi reddedildi; oyun konabilirliği denetlemez ve konamayan karo için de hak harcanır. Konseyin "hak bitince otomatik alta gider" kararı da buna bağlı olarak kaldırıldı.

## 10. Başlamadan önce kontrol listesi

**Ege**

- [x] Unity Hub ve Unity 6 kurulu.
- [x] 3D şablonuyla `MarsRomantik` projesi oluşturuldu (2026-11-14).
- [x] Proje klasörü Claude masaüstü uygulamasına bağlandı (2026-11-14).
- [x] "İlk parçayı yap" denildi (2026-11-14).

**Developer (Parça 1)**

- [x] Unity sürümünü bölüm 3.1'e yaz.
- [x] `.gitignore` ve `.gitattributes` dosyalarını kur. (`git init` ve ilk commit Ege'de; bu ortamda makinede komut çalıştırılamıyor.)
- [x] Bölüm 3.2'deki klasörleri ve asmdef dosyalarını oluştur.
- [x] Input System ve Test Framework paketlerini doğrula.
- [x] Boş bir EditMode testinin koştuğunu göster (4/4 yeşil).
- [ ] Dur; Parça 2 için Ege'nin komutunu bekle.

**QA (ilk oturum)**

- [x] M0 test planını `claude/QA/M0-plan.md` olarak yaz.
- [x] Bölüm 3.4'teki altıgen sözleşmesi için senaryo listesini çıkar.
