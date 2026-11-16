# Organik Altıgen — Entegrasyon Araştırması (2026-11-16)

Ege'nin isteği: Voronoi denemesinde beğenilen "organik altıgen" görünümünü oyuna nasıl entegre edeceğimizi derinlemesine araştırmak ve ekiple konuşmak. Konsey tutanağı: [Konsey/2026-11-16-organik-altigen.md](Konsey/2026-11-16-organik-altigen.md). **Ege B'yi seçti (2026-11-16).** Zamanlama ve kavisli kenar kararı bekliyor; uygulama Ege aşla demeden başlamaz.

## 1. Özet karar önerisi

- **Kurallar değişmez.** HexCoord, 6 komşu, 6 kenar eşleşmesi, gruplar, hatlar, görevler aynen kalır. Organiklik yalnızca görüntüdür.
- **Kurulum: B — köşe-titretme.** Izgaranın her köşesi (3 hücrenin paylaştığı nokta) deterministik hash ile sınırlı bir disk içinde kaydırılır. Hücre hep 6 kenarlı kalır. Konseyin dört üyesi de B'yi seçti.
- **A (tohum-Voronoi) reddedildi.** Görünen komşuluk ile kural komşuluğu ayrışabiliyor: hücre 5 ya da 7 kenarlı görünebiliyor, kenar sıfıra inebiliyor. Kenar eşleştirmeye dayanan bir oyunda bu okunurluk hatasıdır. (Karşılaştırma çizimindeki "bozuk hücre" sayacı bunu gösteriyor.)
- **Geri dönüş garantisi:** `organiklik = 0` iken çıktı bugünküyle birebir aynı olmalı; mevcut 274 test değişmeden geçmeli.
- **Zamanlama önerisi:** Parça 18'den **sonra**, ayrı bir görsel parça (18b) olarak. Gerekçe aşağıda (§6).

## 2. Neden B

| | A · Tohum-Voronoi | B · Köşe-titretme |
|---|---|---|
| Kenar sayısı hep 6 | Hayır | Evet |
| Görünen komşu = kural komşusu | Garanti yok | Garanti (köşeler paylaşılır) |
| En kısa kenar | Analitik sınır yok, 0'a inebilir | ≥ R − 2j (j = 0,12R → ≥ 0,76R) |
| Dışbükeylik | Bedava | j < R/4 iken garanti |
| Hücre merkezi | Kayar (her şey etkilenir) | Sabit (yerleştirme, kamera, seçim çapası aynı) |
| Hesap | Komşu tohumlara bağlı | Hücre başına 6 hash, tamamen yerel |
| Testler | Olasılıksal eşikler | Analitik sınırlar |

Not: Zanaatkâr, küçük bozulmada A'nın köşesinin de "aynı köşe anahtarındaki üç tohumun çevrel merkezi" olduğunu gösterdi; yani A ileride istenirse aynı altyapıya tek bir fonksiyonla eklenebilir. Kapı kapanmıyor.

## 3. Teknik tasarım

### 3.1 Çekirdek (saf C#, Unity'siz) — `Core/Hex/OrganicHexField.cs`, `CornerKey.cs`
- **Köşe anahtarı:** Sivri uçlu ızgarada her köşe tam bir hücrenin **üst** ya da **alt** köşesidir → `CornerKey(HexCoord Owner, bool Top)`. Kenar sözleşmesine eşleme (c_i = `CornerBefore(i)`, açı 30° − 60°·i):

  | c_i | açı | sahip ofseti | tip |
  |---|---|---|---|
  | 0 | 30° | (+1, −1) | Alt |
  | 1 | −30° | (0, +1) | Üst |
  | 2 | −90° | (0, 0) | Alt |
  | 3 | −150° | (−1, +1) | Üst |
  | 4 | 150° | (0, −1) | Alt |
  | 5 | 90° | (0, 0) | Üst |

- **Hash:** platformdan bağımsız tamsayı karıştırma (`unchecked`, `uint`), `System.HashCode` ve `GetHashCode` **kullanılmaz** (süreç başına tohumlanır). Kaydırma disk içinde düzgün dağılımlı.
- **Pazarlıksız:** köşenin dünya konumu **yalnızca anahtardan** (double) hesaplanır; komşu hücreler aynı köşeyi bit düzeyinde aynı görür, dikişte çatlak olmaz.
- **Tohum:** `shapeSeed`, oyun seed'inden tuzlu hash ile türetilir. Deste ile harita biçimi bağımsız; aynı oyun aynı görünür. Testler ve QA sabit tohum kullanır.
- **Seçim:** `TryLocate(point)`: düzenli yuvarlama bir aday verir, aday + 6 komşusunda çokgen-içi-nokta testi. j sınırlıyken doğru hücre bu 7 aday içindedir (test edilir). FrontierPicker'a bu alanı alan bir aşırı yükleme eklenir: görünen hücre = seçilen hücre.

### 3.2 Görünüm — `Game/View/CellShape.cs`
- `readonly struct CellShape`: 6 köşe (birim boyut, merkez orijin), `CornerBefore/After(i)`, `EdgeMidpoint(i)`, `SliceAnchor(i)` (dilim üçgeninin gerçek iç teğet merkezi), `SliceInradius(i)`, `MinInradius`, `Inset(gap)`.
- `CellShape.Regular` bugünkü formülleri verir; `TileGeometry` cephe olarak kalır, mevcut testler bozulmaz.
- **Boşluk (gap):** bugün merkeze doğru ölçekleme (`CornerRadius = 1 − gap`). Organik hücrede eşit olmayan boşluk yaratır → **kenar normalleri boyunca içe öteleme** (1 texel/kenar).

### 3.3 Mesh stratejisi
- Harita karoları: **hücre başına mesh** (MapView zaten hücre başına GameObject tutuyor). `TileMeshLibrary` önbelleği yalnızca `Regular` için kalır (deste önizlemeleri, j = 0). Birleşik mesh / chunk ancak profil gerektirirse.
- Mesh `RemoveTile`'da yok edilir (sızıntı testi).
- **Elde tutulan karo imleçteki hücreye biçimlenir.** Mesh yalnızca hover hücresi ya da dönüş değişince üretilir; son birkaç mesh küçük bir LRU'da tutulur (fare hareketinde GC yok). Dönüş içeriği kaydırır, biçim hücreye aittir.
- **HUD deste önizlemeleri düzenli kalır** — henüz bir hücreye ait değiller.
- Örtüler hücreye bağlanır: FrontierHighlight (halka = boş hücrenin titretilmiş çokgeni, noktalı), EdgeGlow (anahtar + hücre), Energy (anahtar = hücre + maske).

### 3.4 Dilim içi öğeler
- **Merkez kaymaz.** Hatlar ve göbek orada buluşur.
- **Hatlar** kayan kenarın **gerçek orta noktasından** merkeze. Komşular kenarı paylaştığı için orta nokta iki tarafta aynı → hat sürekliliği kendiliğinden. (İçe ötelemede orta nokta normal boyunca ötelenmeli ki iki taraf karşı karşıya kalsın.)
- **Semboller** dilim üçgeninin ağırlık merkezine, %10 merkeze çekilmiş; döndürülmez, ölçeklenmez, texel'e hizalı. Sığma ölçüsü dilime özel iç teğet yarıçap.
- **Enerji zigzag** gerçek kenarı sabit texel içeriden izler; diş periyodu sabit, her kenara tam sayı diş (köşede yarım diş yok).
- **Parıltı** gerçek kenar boyunca (bugünkü `edgeLine = 1` varsayımı kalkar).

### 3.5 Başlangıç parametreleri (Görsel tasarımcı)
| Parametre | Değer |
|---|---|
| Titreme yarıçapı | 0,12R (ayar aralığı 0,08–0,16; kod sınırı 0,2 — analitik dışbükeylik sınırı 0,25'e pay) |
| Dağılım | disk içinde düzgün |
| Kavisli kenar | 0 (yalnız deney bayrağı, sagitta 0,04R) |
| Hücre boşluğu | kenar başına 1 texel |
| Sembol merkeze çekme | 0,10 |
| Hover biçim geçişi | 90 ms ease-out (v2 cilası; hareket azaltmada 0) |

Ölçek notu: varsayılan yakınlıkta R ≈ 40 texel, en uzakta ≈ 22. 0,12R → 5 / 2,6 texel. **2 texel'in altındaki kayma "bozuk düz çizgi / render hatası" gibi okunur**; uzak görünümde en az ~3 texel hedeflenir.

## 4. Riskler (Şüpheci)
1. **Oyun hissi (yüksek):** 1-bit düşük çözünürlükte düzensiz kenar hata gibi okunabilir. Dorfromantik'te sınırlar kusursuzdur, organiklik içeriktedir. → Kabul ölçütü "Ege beğenmeli", en fazla iki görsel tur, beğenilmezse j = 0 ile kapanır.
2. **Sembol yerleşimi (en riskli kod noktası):** çok dilimli blok çapası ve `roomRadius` eşkenar altıgen varsayıyor; eğik dilimde sembol kenara/şeride değebilir. → Aşırı titremede (0,25) çok tohumlu özellik testi.
3. **Fare kenar yakınında yanlış hücre** → çokgen-içi seçim.
4. **Mesh/GC** → hücre başına mesh yaşam döngüsü + hover LRU + bellek testi.
5. **Piksel titreşimi (shimmer)** kamera kayarken → QA'da kaydırma kontrolü.
6. **QA görüntülerinin tamamı yenilenir**; 16:9 dışı pencere oranı da çekilmeli.

## 5. Test planı (~19 test, ~30 vaka)
- **HexCornerTests (çekirdek):** c_i'nin üç hücrede aynı anahtarı vermesi (halka yarıçapı 4); anahtar konumu = düzenli köşe (1e-9); 2·N tekil anahtar; **altın hash değerleri** (platform/sürüm kayması yakalanır); ±10⁶ koordinatta NaN/taşma yok; kayma ∈ [−j, j], j = 0'da tam 0; dağılım makul; `TryLocate` aday kümesi doğru.
- **CellShapeTests (görünüm, j ∈ {0; 0,1; 0,2}):** `Regular` = TileGeometry (bit düzeyinde); **j = 0'da mesh = bugünkü `BuildMesh` (regresyon kalkanı)**; komşu kenar köşeleri ters sırada çakışır (1e-5); dışbükeylik; en kısa kenar ≥ R − 2j; j ≥ 0,25 reddedilir; sembol ve hat vertex'leri kendi hücre çokgeni içinde; kenar ortasından merkeze yön `EdgeDirection(i)`'den ≤ 12° sapar; 200 rastgele iç nokta seçicide o hücreye düşer; hover döngüsünde bellek ayrımı sınır içinde.
- **Görsel QA:** j = 0 ve j = 0,12, yakın/varsayılan/uzak, 16:9 ve 4:3 pencere, sabit tohum, dikiş yakın planı.

## 6. Zamanlama ve parça planı

Şüpheci'nin gerekçesi: Parça 18'in kabul ölçütü "üzerine gelince açık kenarlar vurgulanıyor" kenar geometrisine bağlı; iki değişiklik aynı anda yapılırsa birbirini kırar. Ayrıca 13–17 için Play denemesi bekliyor; görsel değişiklik araya girerse geri bildirimin kurala mı görüntüye mi ait olduğu karışır.

Önerilen sıra (her adım kendi başına çalışır, titreme son adıma kadar 0):

| Adım | İçerik | Görselde değişiklik |
|---|---|---|
| O1 | Core `HexCorners` (anahtar, hash, kayma, `TryLocate`) + HexCornerTests | Yok |
| O2 | `CellShape` (Regular + FromField), TileGeometry cephesi, TileMeshBuilder aşırı yükleri, içe öteleme boşluğu | Yok (j = 0 eşdeğerlik testi) |
| O3 | MapView hücre başına mesh, el karosu biçimlenmesi + LRU, organik seçim | Yok (j = 0) |
| O4 | Örtüler: halka, parıltı, enerji zigzag, sembol yerleşimi dilime özel | Yok (j = 0) |
| O5 | Titreme açılır (0,12R), GameConfig ayarı, QA görüntüleri, Ege ayarlar | **Evet** |

Bunlar iki "parça" halinde paketlenebilir: **18b-1 = O1+O2** (altyapı, görünmez), **18b-2 = O3+O4+O5** (açılış ve ayar).

## 6b. Uygulama durumu

- **Organik-1 (O1 + O2) bitti** (2026-11-16): [Teslim/Organik-1.md](Teslim/Organik-1.md). Adlar plandan farklı: `HexCorners` yerine `OrganicHexField` + `CornerKey`, testler tek dosyada (`OrganicHexTests`), `EdgeMidpoint` yerine `Port`, `MinInradius` yerine `MinApothem`. Ege şimdi başlanmasını istedi (Parça 18'den önce).
- **Organik-2 (O3 + O4 + O5) bitti** (2026-11-16): [Teslim/Organik-2.md](Teslim/Organik-2.md). Titreme `TilePalette`'te (GameConfig değil: görünüm ayarı). Yapılmayan: enerji zikzağında sabit diş aralığı.

## 7. Ege'nin kararı gereken noktalar
1. ~~B (köşe-titretme) onayı.~~ Onaylandı.
2. Zamanlama: Parça 18'den sonra 18b mi, şimdi mi, 20 parça bitince mi?
3. Kavisli kenar şimdilik kapalı kalsın mı?
