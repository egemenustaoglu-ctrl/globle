# Özellik ve polish turu (2026-12-07)

Ege: "tüm özellikleri ve polish öğelerini tek tek uygulayalım. sırayla gidelim her seferinde 1 maddeyi uygula, aralarda webgl
build alma gerek yok ama qa yapıp kontrol sağla." Sıra: günlük gezegen, paylaşılabilir sonuç, Globle 4 ve sonsuz mod,
başarımlar, kolaylıklar, yıldız karo anı, puan önizlemesi, oyun sonu özeti, mobil dokunma, ses ve müzik.

## 1. Günlük gezegen

- Ana menüde Play'in altında **Daily planet · Dec 3** düğmesi. Globle 1 kaplanana kadar kapalı ("cover all of Globle 1").
- Herkes aynı gün (UTC) aynı desteyle Globle 2'yi oynar; tohum yalnızca günden gelir (`DailyPlanet.SeedFor`).
- Normal rekor tablosuna girmez, kilit açmaz, seçili seviyeyi değiştirmez. Günün en iyisi ve art arda oynanan gün serisi
  ayrı tutulur (`DailyRecord`, PlayerPrefs). Bugün oynandıysa düğme "best 4210", seri 2+ gündeyse "· 3 days" yazar.
- Oyunda sayaç "Daily · 31/96". Oyun sonu başlığı "Daily planet · Dec 3", altında "New daily best!" ya da "Today's best",
  yanında seri. "Daily again" aynı günün gezegenini yeniden açar.
- Kayıt ve devam günlük oyunu da taşır (kayıtta sonda gün; normal kayıtlar eski biçimde kalır). Kayıt varken düğmeye ilk
  basış onay ister.
- Testler: `DailyPlanetTests` (6). QA: `29-gunluk-menu`, `29-gunluk-oyun`, `29-gunluk-sonu`.
## 2. Paylaşılabilir sonuç

- Oyun sonunda **Share result**: skor, gezegenin renklerinden 20 kare (emoji, iki sıra), kaplama, görevler; günlükte seri.
  Basınca düğme "Copied to clipboard!" der.
- Kareler: her dilim tipine göre (daire mavi, üçgen sarı, kare kırmızı, artı yeşil, nötr/Line/yıldız beyaz), boş hücreler
  siyah; paylar en büyük kalan yöntemiyle 20'ye dağıtılır (`ShareCard`). Aynı kareler oyun sonu kutusunda renkli çizilir.
- Tarayıcıda Unity'nin panosu tarayıcıya ulaşmaz: `Plugins/WebGL/GlobleClipboard.jslib` (navigator.clipboard, olmazsa
  execCommand). **WebGL'de denenmedi** (aralarda build yok); editörde Unity panosu.
- Testler: `ShareCardTests` (3). QA: `29-gunluk-sonu` (kareler ve düğme).
## 3. Globle 4 ve gezegen zinciri

Ege: "gezegen zinciri tamam, ama arkaplan rengi falan da farklı olsun, tematik olarak havası değişsin"; Globle 3 ve 4
demoda açılsın.

- **Globle 4 destesi 165** (lab, 100 oyun: Uyumcu %17, Planlayıcı %39; eski 184: %53 / %78). Eğri: Globle 1 %89/%94,
  Globle 2 %36/%59, Globle 3 %28/%51, Globle 4 %17/%39.
- **Demo:** dört gezegenin hepsi oynanır (`LevelProgress.DemoLevels = 4`). "End of demo" artık Globle 4'ü kaplayınca.
- **Gezegen zinciri (ana menü "Planet chain"):** Globle 1'den başlar; gezegen kaplanınca kutu "Planet 1 covered!", zincir
  toplamı, sıradaki gezegen, tema ve taşınan karo. "Next planet" ile 1 → 2 → 3 → 4, sonra hep 384 hücre. Her gezegen
  kendi destesini getirir, kalan karolar üstüne eklenir; skor birikir. Deste bitince "Chain over": toplam, kaplanan gezegen,
  zincir rekoru (ayrı depo). Yeniden başlat yeni zincir açar. Zincir kaydedilmez (Continue yok).
- **Temalar** (`ChainTheme`, 5 tane, sırayla): şeftali şafak, nane, gül akşamı, gökyüzü, kum. Zemin, boş gezegen,
  gezegen çizgileri ve soluk renk değişir; karo renkleri aynı. Arayüz de temaya uyar. Zincirden çıkınca lavanta geri gelir.
- Oyun sonu renk karelerinde boş hücre artık koyu (temalı gezegen rengi yeşil artı karesiyle karışıyordu).
- Testler: `PlanetChainTests` (3), demo testi 4 gezegene göre. QA: `30-zincir-1`, `30-zincir-kaplandi`, `30-zincir-2`,
  `30-zincir-sonu`.
## 4. Başarımlar

- 12 başarım (`Core/Play/Achievements.cs`): ilk oyun, dört gezegenin her birini kaplamak, bir oyunda 8 görev, 15 kusursuz,
  3 yıldız karo, 12 karoluk Line, 5000 skor, günlük gezegende 3 günlük seri, zincirde 3. gezegen.
- Yalnızca gerçek oyunların sonunda denetlenir; kazanılan bir daha gelmez (`AchievementBook`, PlayerPrefs, kural
  sürümünden bağımsız). Oyun sonu kutusunda "Achievement: Quest master" (en çok iki, fazlası "+n more") ve kısa ses.
- Rekorlar ekranında "Achievements 3/12" düğmesi; ekran hepsini "+" (kazanıldı) ve "-" ile listeler, Geri rekorlara döner.
- Testler: `AchievementTests` (3). QA: `31-basarimlar`, `29-gunluk-sonu` (yeni başarım satırı).
## 5. Kolaylıklar

- **Üç adım geri alma** (`PlacementSession.UndoDepth = 3`): geri alma kaydı yığın oldu. Test: 12 tohumda 10 hamle, 3 geri
  alma; sonuç kısaltılmış eylem listesinin baştan oynanmasıyla aynı (harita, skor, deste, el, kusursuz, görevler).
- **El hep görünür:** imleç gezegenden çıkınca (ya da bir düğmenin üstüne gelince) eldeki karo son hücrede park eder.
  Tıklama ve önizleme kapalı kalır (kazara karo konmaz); menü açılınca gizlenir.
- **Kısayollar:** X karoyu atlar (S zaten kamera), M sesi kapatır/eski düzeye açar, F tam ekran.
- **Kontroller kartı:** duraklatma menüsünde "Controls"; bütün tuşlar ve fare tek ekranda.
- Testler: `QualityOfLifeTests` (3); eski "geri alma tek adım" beklentileri kaldırıldı. QA: `32-kontroller`, `10-menu`.
## 6. Yıldız karo anı

- Konan karonun yanındaki yıldız o kenarın rengini aldığında (ya da yıldız dolu komşuların yanına konduğunda) yıldızın
  hücresinden küçük bir halka yayılır (`PlacementController.PlayStarMoment`, ölçek 0,75) ve özgün **star.wav** çalar:
  yumuşak pop ve yukarı çıkan üç ince çan (A6, C#7, E7). Aynı hamlede birden çok yıldız boyanırsa perde biraz yükselir.
- Ses `Tools/BauhausMusic --sfx` ile üretildi (öbür sesler aynı kaldı, bayt bayt). KAYNAKLAR.md güncel.
- Animasyon ve ses sabit QA görüntüsünde görünmez; test (`StarMomentTests`) hangi yıldızların boyandığını ve sesin
  yüklendiğini denetler. Oynanarak denenmedi.
## 7. Puan önizlemesi

- Eldeki karo bir hücrenin üstündeyken ve hamle puan getiriyorsa karonun sağ üstünde küçük koyu etiket: "+191" (sol
  üstteki "Score 208 +191" ile aynı sayı). Kamera dönerken etiket hücreyle birlikte kayar.
- `HudView.TickHover` QA ve testler için önizlemeyi hemen günceller. QA: `33-puan-onizleme`.
## 8. Oyun sonu özeti

- Oyun sonu kutusunda renk karelerinin altında tek satır döküm: "Biggest patch 21 sides · Longest line 6 · Perfect 9"
  (`HudView.SummaryLine`; alan boyu görevlerdeki "sides" birimiyle, yalnızca dört renk tipi).
- Kutu taşmasın diye yeni başarımlar artık tek satır: "Achievement: A", "Achievements: A, B" ya da "4 new achievements".
- QA: `29-gunluk-sonu`, `30-zincir-kaplandi`, `7-oyun-sonu`.
## 9. Mobil dokunma

- `PointerInput`: fare ve dokunmatik ekran tek yerden (tarayıcıda dokunuşlar ayrı cihaz). Bir dokunuş görülünce
  dokunmatik arayüz açılır.
- **Koyma:** ilk dokunuş karoyu hücrenin üstüne getirir (el ve önizleme görünür), aynı hücreye ikinci dokunuş koyar;
  başka hücreye dokunmak eli taşır. **Kamera:** tek parmak sürükleyince gezegen döner, iki parmak yakınlaştırır.
- **Düğmeler:** oyun içinde Undo'nun yanında "Rotate"; dokunmada düğmenin 5 piksel çevresi de basar. İlk ipuçları
  dokunma diliyle ("Tap a spot to try the tile · Tap it again to place").
- WebGL şablonu: tuvalde `touch-action: none` (tarayıcı parmak hareketlerini kaydırma ya da yakınlaştırma sanmasın).
- Arayüz büyütülmedi: 640×360 mantıksal ekranda oyun sonu kutusu sığmazdı; onun yerine dokunma payı.
- **Gerçek telefonda denenmedi** (WebGL build alınmadı). Test: `TouchTests`; QA: `34-dokunmatik`.
## 10. Ses ve müzik

- **Alan kapanınca yükselen ton:** konan karoya değen bir renk alanı artık hiç büyüyemiyorsa (`ElementGroup.IsSealed`)
  özgün **seal.wav** çalar (G5 → D6, yukarı çıkan iki nota); alan büyüdükçe perde yükselir (`SealPitch`, 0,9–1,4).
- **Sakin döngü:** özgün **music_ambient.wav** ("Komposition III", 60 BPM, D lydian, 64 sn; uzun dolgular, seyrek çanlar,
  nabız yok). Gezegen zinciri ve günlük gezegen bununla çalar; normal oyun eski müzikle. Seviyesi oyun müziğiyle aynı
  (tepe %65, rms %25).
- `Tools/BauhausMusic`: `--sfx` artık star.wav ve seal.wav da yazar (öbürleri bayt bayt aynı), `--ambient` yeni parçayı.
  KAYNAKLAR.md güncel (27 ses).
- Test: `SealToneTests`. Sesler dinlenerek denenmedi (yalnızca dosya ve seviye denetimi).