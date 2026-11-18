# Tüm proje gözden geçirmesi — 2026-11-17 (20 parça sonrası)

Ege'nin isteği: "tüm projeyi en baştan tüm detaylarıyla kontrol et". Yöntem: temiz bir kopyada bütün testler ve QA görüntüleri yeniden alındı; konseyin beş üyesi (Mimar, Şüpheci, Zanaatkâr, Oyuncu Savunucusu, Görsel Tasarımcı) projeyi kendi alanlarında baştan inceledi; önemli bulgular geliştirici tarafından kodda doğrulandı. Önceki gözden geçirme: [Gozden-Gecirme-2026-11-15.md](Gozden-Gecirme-2026-11-15.md).

## Sağlık durumu

- EditMode testleri **339/339** yeşil; derleyici uyarısı yok; 13 QA görüntüsü hatasız.
- Katman sınırı sağlam: Core'da UnityEngine yok (
oEngineReferences`). Kritik mimari hata yok.
- Kurallar büyük ölçüde GDD ile uyumlu (kenar uyumu, hat kısıtı, bloklar, enerji, skor, kusursuz, alta gönderme, geri alma, görev düşme kuralları, rekor).
- Doğrulanmayan bulgu: "sınır halkaları düzenli altıgen kalıyor" (Görsel Tasarımcı) — test halkaların organik olduğunu gösterdi; titreme halkada gözle zor seçiliyor.

İşaretler: **[D]** geliştirici kodda doğruladı · **[E]** Ege'nin kararı gerekir.

## A. Oyun kuralı ve oyun hataları (en önemli)

| # | Bulgu | Kim | Öneri |
|---|---|---|---|
| A1 | **Her yeni oyun aynı tohum, yani aynı deste** (R ve "Yeni oyun" 20261114). Rekor ezber yarışına döner. 11-15'te de #1'di. **[D]** | Şüpheci, Mimar | Oyuncunun başlattığı oyunda yeni tohum; sabit tohum yalnızca test/QA'da |
| A2 | **Büyütme görevi anında tamamlanabiliyor:** hedef "en büyük açık grup + taban" (QuestBook.cs:440); o tipte açık grup yokken elde 4'lü blok gelince karo nereye konursa konsun +5 (ve %50 bayrak). **[D]** **[E]** | Şüpheci | Hedefe karonun kendi bloğu da eklensin, ya da aynı hamlede tamamlanma sayılmasın |
| A3 | **Enerji görevi**, enerjili bir gruba katılınca aynı hamlede tamamlanıyor; Karar 104'ün "bedava +5 olmasın" amacı boşa çıkıyor. **[E]** | Şüpheci | Şart "enerjisizken enerjili oldu" geçişi olsun, ya da konunca zaten enerjiliyse Büyütme'ye dönsün |
| A4 | **Geri alarak görev zarını yeniden denemek:** zar açık görev sayısına ve ortak üretece bağlı; geri alıp başka yere koyunca sonuç değişiyor. Geri alma 3. karoyu da gösteriyor. | Şüpheci | Görev zarı karonun deste girdisinden türesin (tohum ^ girdi); bayrak zarı ayrı üreteç |
| A5 | **`RulesVersion` artırılmadı:** hat hedefi kuralı değişti ama sürüm 2'de kaldı; iki kuralın rekorları karışıyor. **[D]** | Şüpheci | 3'e çıkar; "kural değişince sürüm artar" Teslim listesine |
| A6 | Oyun ortasında "Yeni oyun"/R iyi bir oyunu skor kaydetmeden siliyor; onay da yok. | Şüpheci, Oyuncu S. | İkinci tıklamada onay ("Emin misin?"); isteğe göre skoru kaydet **[E]** |
| A7 | Elde hiçbir yere konamayan karo + alta gönderilemiyor: tek çıkış menüden bitirmek (11-15 #12). | Oyuncu S. | Bu durumda ekranda "Konamıyor: Oyunu bitir" önerisi |
| A8 | Belgede olmayan davranışlar: bekleyen (alta gönderilmiş) görevler olasılığı düşürüyor; kapalı grupta doğan bayrak aynı hamlede ödeniyor; Şimşek bloğuna Büyütme gelebiliyor; ayar geçersizken varsayılanla oynanan oyun rekora giriyor. | Şüpheci | Karar Kaydı'na işle ya da düzelt **[E]** |
| A9 | `GameConfig.asset` görev/enerji alanlarını içermiyor; Inspector'da bir kez kaydedilirse değerler donar, sonraki denge değişiklikleri sessizce etkisiz kalır. | Şüpheci | Varlığı bilinçli olarak yeniden kaydet (değerler açıkça görünsün) |

## B. Oyuncu deneyimi

| # | Bulgu | Öneri |
|---|---|---|
| B1 | **İlk açılışta hiçbir şey anlatılmıyor:** döndürme/koyma, "skor = en düşük ihtiyaç", kısayollar yok. Başlangıçta dört ihtiyaç 0 → dördü de darboğaz, panel tamamen ters renk. | İlk 3 hamlede solan tek satırlık ipuçları; herkes 0 iken darboğaz gösterilmesin |
| B2 | **Enerji arayüzde görünmüyor:** skorun ~%17'si elektrikten ama oyuncu nedenini göremiyor. | Önizlemede "+2 enerji" açıklaması ya da panelde enerji satırı |
| B3 | **Oyun sonunda harita gizleniyor** (Dorfromantik'in en duygusal anı); skor alt satırlarla aynı boyutta; "beceriyle kazanılan karo" görünmüyor. | Kutu küçülsün, harita görünsün; skor büyük; "Kusursuz ve görevle kazanılan karo +n" |
| B4 | Görev etiketi tipi göstermiyor ("Enerji", "Bayrak"); panel 10 satıra uzayıp haritayı örtüyor; aynı tipte iki görev ayırt edilmiyor. | Etikette tip; panel en çok 6 satır; panel satırının üstüne gelince de vurgu |
| B5 | Metin netliği: "Alta gönder 5" (hak mı bedel mi?), "Görev +5" (+5 ne?), "Hat +5" / "Hat 5+" tek karakter farkı. | "Alta gönder (5 hak)", "+5 karo", hat etiketi netleşsin |
| B6 | Simülasyon bulgusu oyuncu hissinde: "nereye koyduğum önemli mi?" sorusunun görünür cevabı yok (beceri skora dolaylı geçiyor). | B3'teki "kazanılan karo" satırı; kural değişikliği Ege'nin kararıyla ertelendi |
| B7 | Piksel yazı 1080p'de küçük; klavyeyle oynanamıyor (sonraya). | 2x arayüz ölçeği seçeneği |

## C. Görsel

| # | Bulgu | Öneri |
|---|---|---|
| C1 | Görev etiketleri ve panel haritayla çakışıyor; etiket, panel ve bildirim üç farklı kutu dili. | Tek stil; harita güvenli alanı panelin sağından |
| C2 | Hat, organik karo dikişiyle aynı ağırlıkta; çatlak gibi okunabiliyor; uçtaki "<" belirsiz. | Hat için ayrı imza (2 px siyah + 1 px beyaz kenar) |
| C3 | ⊘ (hat kısıtı) "yasak" demiyor; sönük hat parçası gibi. | Gerçek ⊘: düz daire + çapraz, dither yok |
| C4 | Uyum ışıldaması karonun yalnızca uyumlu kenarlarında; QA görüntüsünde kaymış katman gibi. | Görsel Tasarımcı tam çevre öneriyor; tasarım gereği yalnızca uyumlu kenar yanar **[E]** |
| C5 | Enerji zikzağı sembolleri eziyor; Şimşek karosu siyah zeminde eriyor ve haritada en baskın öğe. | Sabit diş aralığı + sembol maskesi; 1 px beyaz kontur; daha açık dolgu (Backlog'da) |
| C6 | Çok bölgeli karolarda yarım desen kırıntıları; küçük semboller kalabalıkta kayboluyor. | Motif merkezi bölgedeyse çiz; sembol çevresinde 2 px desensiz hale |
| C7 | Deste kutusu: önizlemede desen çamurlaşıyor, kutuda ölü alan, "Alta gönder" kutudan kopuk. | Önizlemede yalnız sembol + düz dolgu; düğme kutuya bitişik |
| C8 | Oyun sonu/menü: skor küçük, başlık çerçeveye yaslı, arka plan tamamen siyah. | Skor 2x, başlıkta iç boşluk, arkada karartılmış harita |

## D. Mimari ve kod

| # | Bulgu | Öneri |
|---|---|---|
| D1 | Oyun akışı (duraklatma, yeni oyun, kısayollar) HudView ve PlacementController'a dağılmış; kamera duraklatmayı bilmiyor (11-15 #20, #5). | `GameFlow` bileşeni; A1'in doğal yeri |
| D2 | HudView 1109 satır, en az dört sorumluluk (düğmeler, deste, görev etiketleri, kamera yığını). | Görev etiketleri ve saf yerleşim ayrı sınıflara |
| D3 | Yerleştirmenin görünümü olaydan değil elle yenileniyor; el mesh'inin karoya devri yazılı olmayan sözleşme (11-15 #16). | Controller `MoveCompleted`'e abone olsun; devir MapView içinde |
| D4 | Geri alma dört ayrı biçimde; `TryPlaceHand` ortasında hata olursa karo haritada kalır, geri alma kaydı oluşmaz (11-15 #18). | Oturum düzeyinde tek `Checkpoint` |
| D5 | Tek sürüm sayacı yok: HUD metin karşılaştırması ve asal sayılı "harita sürümü" hash'i kullanıyor. | `PlacementSession.Version` |
| D6 | Hücreye özel mesh önbelleği 5 yerde tekrar; "GameObject + MeshFilter + Renderer" kalıbı 6 yerde. | `CellMeshCache`, `ViewObjects.CreateMeshObject` |
| D7 | TileMeshBuilder 638 satır: karo ve örtü mesh'leri birlikte; her metodun düzenli/organik çifti. | Düzenli çiftler kaldırılsın (`CellShape.Regular` var); `OverlayMeshBuilder` |
| D8 | Ekrandaki bloklar (`Runs`) ile skorun blokları (`ComputeBlocks`) ayrı algoritma, birbirine karşı sınanmıyor (11-15 #15). | Biri ötekinden türesin ya da eşdeğerlik testi |
| D9 | Ayarlar oturuma parça parça geçiyor (11-15 #17). | `PlacementSession(ITileSource, GameConfig, seed)` |
| D10 | Proje-Plani kodla uyuşmuyor (modül adları, Mars dönemi renkleri, PlayMode klasörü). | Plan güncellensin |
| D11 | Küçükler: sahipsiz/çift `<summary>` (HudView.cs:13-25, PlacementController.cs:105-107, GameConfig.cs:106); eski "GDD: 15 / 3" yorumları; `ViewObjects` iki kopya; sihirli sayılar; `TryPreviewNeeds` haritayı geçici değiştiriyor (belgelenmeli); kodda "konsey, Parça 18" gibi süreç referansları. | Toplu temizlik |

## E. Test ve araçlar

| # | Bulgu | Öneri |
|---|---|---|
| E1 | **QA menüsü kaydedilmemiş sahneyi sormadan atıyor** (QaCapture.cs:50); Play modu koruması yok; `try/finally` yok. **[D]** | Kaydetme sorusu + Play koruması + `finally` + hata çıkış kodu |
| E2 | Ekran→arayüz dönüşümü, tıklama engeli, PixelDisplay yaşam döngüsü, Update/girdi akışları testsiz (pencere oranı hataları bu boşlukta çıkmıştı). | Dönüşümü saf static'e çıkar (`HudMath`); 4:3/16:9/21:9 testleri; `PointerFrame` + `Tick()` |
| E3 | Test yardımcıları 14 yerde tekrar (Area, Source, T, ilk geçerli hücreye koy, mesh parmak izi); GameSessionTests 1078 satır; yavaş testler ayrılmamış. | `TestKit`, `MeshFingerprint`, `HudFixture`; `[Category("Yavas")]` |
| E4 | QaCapture değerleri oyundan kopya (`0.18f`, `0.006f`, `30f`); SimulationMenu'de ölü parametre, klasör yoksa hata, çıkış kodu yok. | Ortak sabitler; temizlik |
| E5 | `UpdateQuestTags` kamera kayarken her karede mesh/dize üretiyor; çapa hesabı için oyun kamerasının transform'u her kare yazılıp geri alınıyor. | Buffer ve mesh yeniden kullanımı; `PixelDisplay.SnappedCameraPosition()` |

## Önerilen sıra

1. **Hemen (küçük, risksiz):** A1 yeni tohum, A5 kural sürümü 3, A9 ayar varlığını kaydet, E1 QA menüsü koruması, D11 belge temizliği.
2. **Ege'nin kararıyla (oyun kuralı):** A2 Büyütme anında tamamlanma, A3 Enerji görevi, A4 zar yeniden deneme, A6 Yeni oyun onayı, A8 belgelenmemiş davranışlar.
3. **Oyuncu deneyimi turu:** B1 ipuçları, B3 oyun sonu ekranı, B2 enerji görünürlüğü, B4–B5 görev/metin netliği.
4. **Görsel tur:** C1, C3, C5, C2, C7.
5. **Kod sağlığı turu:** D1 GameFlow + D2 HudView bölme, D3–D5, E2–E3.

## Durum

- **2026-11-17, kural kararları uygulandı:** A2 (Büyütme kendi bloğunu sayar), A3 (Enerji → Büyütme), A4 (girdiye bağlı zar), A6 (Yeni oyun onayı, R yalnızca oyun sonunda), A5 (kural sürümü 3). Simülasyonla etkisi: bedava görevler kapandı, uyumcu botta karo başına görev 0,060 → 0,045, skor 52,8 → 44,4; beceri farkı ×2,0 korunuyor. Testler 342/342.
- **2026-11-17, hızlı düzeltmeler uygulandı:** A1 (oyun çalışırken her yeni oyun yeni tohum; editör testleri/QA ve `Configure` ile verilen tohum sabit), A9 (`GameConfig.asset` bütün görev/enerji/alta gönderme alanlarını açıkça taşıyor), E1 (QA menüsü Play modunda çalışmaz, kaydedilmemiş sahneyi sorar, hata olursa bildirir), E4 (simülasyon menüsünde ölü parametre kaldırıldı, ayar hatası ve eksik klasör güvenli, batch hata çıkış kodu), D11 (sahipsiz/çift belge yorumları ve eski "GDD: 15/3" notları düzeltildi). Testler 343/343.
- **2026-11-17, oyuncu deneyimi turu uygulandı:** B1–B5 ([Teslim/Oyuncu-Deneyimi.md](Teslim/Oyuncu-Deneyimi.md)); Oyuncu Savunucusu incelemesi işlendi (etiket çakışması, oyun sonu tekrarları, "kaldı" ifadesi). Testler 347/347.
- **2026-11-17, görsel tur uygulandı:** C3 (⊘), C2 (hat rayı), C5 (zikzak sembollerin altında) — [Teslim/Gorsel-Tur.md](Teslim/Gorsel-Tur.md). Testler 348/348.
- **2026-11-17, kod sağlığı turu (ilk bölüm):** D3, D5, D6, D8, E2 — [Teslim/Kod-Sagligi.md](Teslim/Kod-Sagligi.md). Testler 354/354.
- **2026-11-17, büyük yeniden yazımlar:** D1, D2, D4, D7, D9, E3 — [Teslim/Buyuk-Yeniden-Yazimlar.md](Teslim/Buyuk-Yeniden-Yazimlar.md). Testler 367/367; QA görüntüleri piksel piksel aynı.
- **2026-11-17, kalan görsel işler:** C5 (Şimşek kenarı), C7, C8; C1 gerek görülmedi ([Teslim/Gorsel-Tur.md](Teslim/Gorsel-Tur.md)).
- Açık kalanlar: görsel C6 (desen kırıntıları); kod D10 (Proje-Plani), E5; oyuncu B7 (2x arayüz ölçeği, klavye).
- **2026-11-17, Organik-3 (kıvrımlı kenarlar):** kenar ortaları komşularla paylaşılan kıvrımla bükülüyor, titreme 0,15 — [Teslim/Organik-3.md](Teslim/Organik-3.md). Testler 384/384.
- **2026-11-17, UX turu:** iki yönlü döndürme (Q/E, Shift+tekerlek), el dönüşü ve karo inişi geçişleri, imlece doğru yumuşak yakınlaştırma, Home geçişi, oyunu bitirmeye onay, bildirim kayması, 5 hamlelik ipuçları — [Teslim/UX-Turu.md](Teslim/UX-Turu.md). Testler 391/391.
- **2026-11-17, UX ek tur:** Home bütün haritayı ortalayıp sığdırıyor. Testler 393/393.
- **2026-11-17, UX ek tur:** kusursuz önizlemesi (koymadan önce alt şeritte ters renkli "Kusursuz! +n karo", ipuçlarından sonra "Uyum m/n"). Testler 395/395.
- **2026-11-17, denge laboratuvarı:** senaryo dosyasıyla tekrarlanabilir bot simülasyonu (Tools/DengeLab, Unity menüsü), 49 senaryo; bulgular ve paket önerisi [Denge/Denge-Analizi.md](Denge/Denge-Analizi.md). Ayar değişikliği Ege'nin kararını bekliyor. Testler 421/421.
- **2026-11-17, menü turu:** ana menü, ayarlar (tam ekran, tekerlek, animasyonlar, ipuçları, uyum satırı), rekor tablosu (ilk 10) — [Teslim/Menu-Ayarlar-Rekorlar.md](Teslim/Menu-Ayarlar-Rekorlar.md). Testler 434/434.
- **2026-11-18, görsel tur 2:** C6 desen kırıntıları kapandı (shader motifi sınırı aşıyorsa çizmiyor); regolit benekleri, ray traversleri, iki tonlu yan yüz — [Teslim/Gorsel-Tur-2.md](Teslim/Gorsel-Tur-2.md). Testler 438/438.
