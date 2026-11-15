# Konsey oturumu — 2026-11-14 — Mars teması kalksın mı, kenarlar sembolle mi ayrılsın?

**Tür:** tam oturum, tek tur. Görüşler ayrışmadığı için ikinci tur yapılmadı.
**Katılanlar:** Stratejist, Oyuncu Savunucusu, Mimar, Zanaatkâr, Şüpheci, Denge Tasarımcısı (kalıcı üyeler), Sanatkâr (çağrılı üye). Başkanlık: oturumu yürüten ana asistan; oy kullanmadı.
**Gündem metni:** `claude/Arastirma/2026-11-14-soyut-oyun.md` (v2), GDD bölüm 1, 2, 4, 6–8.
**Yetki:** Tema değişikliği ve M0-4'teki dilim şekilleri Ege'nin kararıdır (Konsey.md bölüm 3). Bu yüzden çıktı **karar değil tavsiyedir**.

## Soru ve seçenekler

Ege, Mars temasını kaldırıp oyunu soyut yapmayı ve kenar tiplerini sembollerle ayırmayı düşünüyor. Konsey ne tavsiye eder?

- A) Tema ve görünüm olduğu gibi kalır.
- B) Mars teması kalır; görsel sadeleşme kararı M2 sonuna ertelenir.
- C) Tema kalkar; kenarlar sembol + renkle ayrılır; Parça 7'den önce araya "Parça 6b — Sembol görünümü" girer.
- D) Tema kalkar ama değişiklik M2 sonuna bırakılır.

## Sonuç

**Tavsiye: C (7–0).** Ege temayı kaldırmak istiyorsa bunu Parça 7'den önce, Parça 6b olarak yapmak. Tema kalacaksa A (Zanaatkâr, Mimar, Denge Tasarımcısı). **D'yi hiçbir üye önermedi;** en riskli seçenek bulundu. Engelleyici risk yok.

| Üye | Seçenek | Güven |
|---|---|---|
| Stratejist | C | orta (zamanlama: yüksek; pazar: düşük) |
| Oyuncu Savunucusu | C (şartlı: okunabilirlik ve renk körlüğü testi) | orta |
| Mimar | C (tema kalırsa A) | yüksek (kod etkisi); orta (semboller) |
| Zanaatkâr | C (tema kalırsa A) | yüksek |
| Şüpheci | C (şartlı; Ege emin değilse D değil B) | orta |
| Denge Tasarımcısı | C (A da dengeyi bozmaz) | orta |
| Sanatkâr | C | orta (palet ölçümleri: yüksek) |

## Ortak gerekçeler

1. **En ucuz an şimdi.** Eski adlar 12 dosyada yaklaşık 115 yerde geçiyor; bunların 82'si testlerde. Parça 7 `GameConfig`, tip ağırlıkları ve tohum testleri getirecek. Unity alanları adıyla serileştirdiği için sonradan ad değiştirmek varlık göçü ister (Mimar, Zanaatkâr).
2. **D iki dil bırakır.** Sekiz parça boyunca GDD, Backlog, kod ve ajan becerileri (`mars-colony-*`, 17 tema geçişi) tema dilini üretmeye devam eder. Ajanlarla çalışılan projede iki ayrı dil en hızlı yayılan hatadır (Şüpheci, Zanaatkâr).
3. **Değişiklik dar.** Core'a dokunulmaz. Değişen yalnızca `TileMeshBuilder.AddSliceProp`, `AddLandingModule` ve `TilePalette`'in şekil alanlarıdır. Prizma, dilim rengi, bant şeridi, `MeshBuffer`, shader ve mesh önbelleği kalır (Mimar).
4. **Bugünkü şekiller uzakta okunmuyor.** En uzak zoomda (1080p) dilimin iç çemberi yaklaşık 25 piksel, kubbe 17, kule 9 piksel. Eğik kamerada kubbe, kule, havuz ve kaya yuvarlak lekelere dönüşüyor. Kenar tiplerini bugün fiilen yalnızca renk ayırıyor (Oyuncu Savunucusu, Sanatkâr).
5. **Tek görsel dil.** Karodaki sembol ileride arayüzde (ihtiyaç çubukları, görev ikonları) de kullanılabilir (Sanatkâr, Oyuncu Savunucusu).
6. **Ekonomi değişmez.** Bir ihtiyacın değeri haritadaki o sembolün sayısıdır (×2 hariç); sembol bunu kubbeden daha doğrudan gösterir (Denge Tasarımcısı).

## Riskler ve şartlar

- **Kuralın "nedeni" kaybolur.** "Koloni en kıt kaynak kadar büyür" temayla anlaşılıyordu. Oyuncu dev bir bölge kurar, skor kıpırdamaz ve nedenini bilmez (Oyuncu Savunucusu).
  - Önlem: Parça 15'in kabul kriteri olarak dört çubuk, en kısası vurgulu, bir sonrakiyle arası yazılı; üzerine gelince ihtiyaçtaki değil **skordaki** değişim ("Su +7 → skor +3"); enerjili gruplar haritada işaretli (Denge Tasarımcısı).
- **En zor anlatılan kural çarpan.** Etkinleşme şartı ve etkisinin karonun ötesine uzanması temasız zor anlatılıyor (Şüpheci). Araştırma raporundaki tablo bu kuralı eksik yazmıştı; düzeltildi.
- **Şans daha görünür olur.** Skor büyük ölçüde çekilen karolara bağlı (Proje Planı'ndaki kayıtlı risk). Sembol sayan oyuncu bunu daha çabuk fark eder. M4'te açgözlü bot ile rastgele bot arasındaki fark ölçülmeli (Denge Tasarımcısı).
- **Prototip gibi görünmek.** Unlit köşe rengi ve düz sembol sanat yönetimi olmadan hata ayıklama görünümüne benzer (Sanatkâr).
- **6b'nin bitmeyen bir sanat işine dönmesi** ve M1'i geciktirmesi (Stratejist, Mimar). Önlem: 6b en çok iki görsel tur; kapsam dışı: oyunun adı, logo, animasyon.
- **Kanıt zayıf.** Satış rakamları tahmin; "boşluk" bulgusu tek aramaya dayanıyor. Karar pazar gerekçesiyle değil Ege'nin zevkiyle verilmeli (Şüpheci).
- **Yeşil test sahte güven verebilir.** Okunabilirlik birim testiyle kanıtlanamaz; Unity'de görsel QA şart (Zanaatkâr).

## Alt sorulara tavsiyeler

**1. Sembol + renk (7–0).** Renk uzaktan grubu ve bölgeyi gösterir, sembol tipi doğrular. Sembol gri tonlamada da tek başına okunmalı.

**2. Kod adları değişsin (7–0).** Ayrıntılar:
- Enum sayısal değerleri ve sırası korunur (nötr = 0). `PackedKey` ve tohumlar buna bağlı (oybirliği).
- `TilePalette` alanları değişirse `[FormerlySerializedAs]` şart; yoksa ayarlı renkler sessizce sıfırlanır (Zanaatkâr, Şüpheci).
- `MarsRomantik` namespace ve asmdef adları kalır (Mimar, Zanaatkâr).
- Ad değişikliği ayrı bir commit; test mantığı değişmeden 130 test yeşil kalmalı.
- **Ayrışma (karar Ege'nin):**
  - Şekil adları: `Circle, Triangle, Square, Cross, Spark, Track` (Stratejist, Mimar).
  - İşlev adları: `NeedA–D, Multiplier, Line, Neutral` (Şüpheci). Gerekçe: şekil adı kodu yine görsele bağlar.
  - Nötr kenara `Blank` denmesin, GDD'deki "boş hücre" ile çakışır (Mimar).
  - `LandingCell/LandingTile` → `StartCell/StartTile`.
- **Zamanlama ayrışması:** Mimar ad değişikliğini 6b'nin ilk adımı yapıyor; Zanaatkâr semboller Unity'de onaylandıktan sonra son adım (ad iki kez değişmesin diye).

**3. Hafif kabartma (6–1).** Yükseklik yaklaşık 0,015–0,03. Gömülü ışık yan yüzü koyulaştırır ve renkten bağımsız bir kontur verir; düz baskıda z-çakışması riski var. Stratejist düz baskı önerdi (en ucuz). Zanaatkâr: kabartma yüksekliği palette parametre olsun (0 = düz), Ege Unity'de kaydırıcıyla karar versin.
- **Oybirliği:** semboller dilimle birlikte dönmez, dünyaya göre dik durur (yoksa kare elmasa, artı çarpıya döner).
- Mimar: doku ya da atlas değil kodla mesh; içbükey şekiller dışbükey parçalardan kurulur.

**4. Semboller.**
- Dört ihtiyaç: **● ▲ ■ ✚** (6 üye). Şüpheci ✚'ye karşı: Parça 8'deki "bant yüzünden kapalı" çarpı işaretiyle karışır. Mimar da çarpının ✚'den ayrışmasını şart koştu.
- Çarpan: **✦ önerilmedi** (5 üye: küçük boyutta ✚ ile karışır). Öneriler: zikzak ya da şimşek (Stratejist, Mimar, Sanatkâr), ★ dolgun yıldız (Oyuncu Savunucusu).
- Hat: mevcut şerit ve göbek kalır (oybirliği).
- Nötr: sembolsüz, soluk ya da krem renk.
- Merkez karo: çerçeve kalır; iniş modülü kalkar.
- Ölçü (Sanatkâr): sembol boyu dilim iç teğet çemberinin yaklaşık %70'i, kol kalınlığı boyun en az %25'i.

**5. Palet (Sanatkâr ölçümü, Machado 2009 simülasyonu, ΔE76).**
- En riskli çift **Su–Bant**: parlaklıkları eşit (L* 49,6 / 49,5), protanopide ΔE 5,7.
- **Barınma–Gıda**: L* 67,4 / 67,9, protanopide ΔE 7,9.
- Yön: nötr zemin açık ve düşük doygunlukta (%60), dört ihtiyaç doygun (%30), çarpan sarı vurgu (%10); bant grafit gövde ve açık şerit; arka plan koyu gri-lacivert (kızıl zemin turuncuyla çakışıyor).

## 6b kabul kriteri önerisi (Zanaatkâr, Oyuncu Savunucusu, Sanatkâr)

- Core'da mantık değişmez; enum değerleri aynı.
- Dört ihtiyacın ve çarpanın sembolü var; nötrde sembol yok; hat şeridi kalır.
- Semboller uç palet değerlerinde dilimin içinde kalır.
- Yeni otomatik testler (eşikler başlangıç değeri):
  - 16×16 üstten izdüşümde her sembol çiftinin örtüşmesi (IoU) ≤ 0,5.
  - Sembol–dilim parlaklık kontrastı ≥ 3:1.
  - En uzak zoomda sembol ≥ 12 piksel.
- Kullanılmayan şekil kodu ve palet alanları silinir. Şüpheci'nin "eski şekiller paletten seçilebilir kalsın" şartı git deposu kurulduğu için gerekmiyor: eski hâl `31aa410` commit'inde duruyor.
- Unity QA: en yakın ve en uzak zoomda, gri tonlamada, döteranopi simülasyonunda ve göz kısma testinde ekran görüntüsü; yedi tip açıklamasız adlandırılabilmeli; Ege beğenmeli.
- Tarihsel kayıtlar (Teslim, QA, tutanaklar) yeniden yazılmaz.

## Oturumdan sonra gelen bilgi

Tutanak yazılırken Ege, görsel stilin **Minit** gibi olmasını istediğini söyledi (siyah-beyaz, 1-bit piksel sanat). Bu, "sembol + renk" tavsiyesini doğrudan etkiler: Minit'te renk yoktur. Etkisi `claude/Arastirma/2026-11-15-minit-stili.md`'de değerlendirildi. Konsey bu bilgiyle oy vermedi.

## Ege'ye götürülen

- Tema kalkıyor mu? (Konsey: kalkacaksa şimdi, Parça 6b olarak.)
- Kod adları: şekil adları mı, işlev adları mı?
- Çarpan sembolü: zikzak mı, yıldız mı?
- ✚ kalsın mı (Parça 8'deki çarpı işaretiyle karışma riski)?
- Minit stiliyle renk kanalının yerini ne alacak (bkz. Minit raporu)?

**Güncellenen belgeler:** `claude/Konsey.md` (oturum listesi), `claude/Arastirma/2026-11-14-soyut-oyun.md` (çarpan kuralının yazımı düzeltildi). Karar-Kaydı ve GDD, Ege karar verince güncellenecek.
