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