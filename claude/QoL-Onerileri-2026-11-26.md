# Globle — Genel tarama ve QoL önerileri (2026-11-26)

Ege: "oyunu genel olarak tamamen tara: görsel, işitsel, kullanıcı deneyimi, quality of life; özellikle QoL'de geliştirmeler sun".

Taranan: tarayıcıda (WebGL) tutorial baştan oynandı, QA ekran görüntüleri (60+), kısayollar, ses listesi, menüler, kod.

## Bu turda düzeltilenler

- **Tutorial:** deste kutusu hiç gelmeyecek karoyu gösteriyordu (dersler eli dost karoyla değiştiriyordu): düzeldi.
  Kutuya "NEXT" başlığı; eşleşme ve görev derslerine hedef halkası; görev satırları somut (hangi şekil, kaça, şimdi kaç).
  Ayrıntı: `Tutorial-Tasarimi.md` §14.

## Görsel ve ses (sorun yok)

- Shader hatası yok; ekranlar 16:9 ve 4:3'te sığıyor; alt şerit çerçevesi önceki turda düzeldi.
- 20 efekt + menü/oyun müziği, iki ses çubuğu; sekme arkadayken oyun duruyor. Eksik ses bulunmadı.

## QoL önerileri (öncelik sırasıyla)

| # | Öneri | Neden | İş |
|---|---|---|---|
| 1 | **Oyunu kaydet, "Continue"** | Sayfa yenilenince ya da sekme kapanınca oyun kayboluyor; Globle 2-3 uzun oyunlar. Ana menüde "Continue (Globle 2 · 31/96)". | Büyük (oturum durumunu yazıp okuma) |
| 2 | **Eldeki karo hep görünsün** | Eldeki karo yalnızca imleç gezegendeyken görünüyor; kutudaki büyük karo "eldeki" sanılıyor (artık NEXT yazıyor ama el yine görünmüyor). Kutuya küçük bir "In hand" yuvası ya da imleç gezegenden çıkınca karonun son hücrede soluk kalması. | Orta |
| 3 | **Kısayollar + kontroller kartı** | Skip tile'ın tuşu yok; ses kapatma (M) ve tam ekran (F) tuşu yok; Home (kamerayı ortala) hiçbir yerde yazmıyor. Duraklat menüsüne "Controls" kartı (tek ekran, tuş listesi). | Küçük |
| 4 | **Çok adımlı geri alma** | Şimdi yalnızca son hamle. 3 adıma kadar geri alma hata korkusunu azaltır. Tasarım kararı: tek adım bilinçliyse kalsın. | Orta |

Önerilen sıra: 3 (hızlı kazanç), 2, 1.

## Uygulandı: Kaydet ve Continue (2026-11-29)

- Gerçek oyun her eylemden sonra kaydedilir: seviye, tohum ve eylem listesi (`Core/Play/SavedGame.cs`,
  `PlacementSession.Actions/Replay`; geri alınan eylem listeden çıkar). Oyun bitince kayıt silinir.
- Ana menüde en üstte "Continue · Globle 2 31/96" (Enter onu seçer); Play "New game" olur. Kayıt varken New game ilk
  basışta "Lose your save? Press again" der, ikinci basışta kaydı siler.
- Continue eylemleri sessizce yeniden oynar, kamera son karoya bakar; devam eden oyun rekora girer, dersler başlamaz.
- Kaydedilmez: tutorial oyunu (dost karo eli değiştirir). Kural sürümü değişen, kilitli seviyeli ya da oynanamayan
  kayıt sessizce silinir. WebGL'de PlayerPrefs (IndexedDB), her kayıtta `PlayerPrefs.Save()`.
- Testler: `SavedGameTests`. WebGL'de sayfa yenileyerek deneme henüz yapılmadı.
## Uygulandı: küçük UI düzeltmeleri (2026-11-29)

- Puan yazısındaki seri "x4" çarpan sanılıyordu (seri puanı çarpmaz, yalnızca ses ve kutlama): artık "+45  4 in a row".
- Skip tile, ücretsiz haklar bitince "Skip tile (costs 1 tile)" (önce "-1 tile").
- Kalan karo 5 ya da azsa sayacın zemini mercan (`HudView.LowOnTiles`). QA: `26-az-karo.png`.- Görev listesinden göreve git: sağ üstteki satırın üstüne gelince satır vurgulanır ve haritada görevin açık kenarları
  yanar (rozetin üstüne gelmek gibi); tıklayınca kamera görevin karosuna yumuşakça döner (Reduce motion: anında).
  Eldeki görev tıklanmaz. Testler: `QuestUiTests` (satırlar, tıklayınca kamera göreve bakar).
## Görsel tur (2026-11-29): grafik, semboller, görevler

Uygulandı:
- **Dikişsiz renk alanları** (`Game/View/SeamLayer.cs`, MapView'a ait): aynı tipte birleşen kenarlarda boşluk o rengin
  köprüsüyle kapanır; köprü yarısı karonun çocuğudur (zıplarken onunla gider), kürede üst yüzler ayrıldığı için ortak
  çizginin biraz ötesine uzanır (`Overreach`). Hat köprüde de sürer.
- **Yumuşak yan yüzler**: kömür yerine dilim renginin koyu tonu (yüzeyler 18–22, shader'da `lerp(renk, mürekkep)`).
- **Hat** biraz kalın (`trackHalfWidth` 0.05, göbek 0.1).
- **Görev rozeti** haritada hedefi yazar ("9"; ilerlemeyi halka gösterir). Kapatma görevinde bayrak; Hat simgesi iki ucu
  düğümlü kısa çizgi.
- **Rozetin ya da listedeki satırın üzerine gelince** alt şeritte düz cümle: "Grow this square patch to 9 sides (now 3)".
- Birim: büyütme kenar sayar; tutorial satırları "sides" der.
- **Kaybedilen görev** şeridi: "Quest lost: patch closed at 6/9".

Ertelendi (neden):
- Kare/elmas tutarlılığı: semboller her hücrenin kendi "yukarı"sına göre dik; kürede hücreler farklı açıda durduğu için
  kare yer yer elmas görünüyor. Düzeltmek hücre başına kuzeye göre açı hesabı ister.
- Alan başına tek sembol, kenarlarda derinlik/gölge, eşleşme parıltısı, ilk renk tanıtımı: sonraki tur.
- Görev alanı çerçevesi: dikişsiz alanlar alanı zaten tek parça gösteriyor; üzerine gelince açık kenarlar yanıyor.
## Karolar arası boşluklar (2026-12-01)

Ege: "küçük boşluklar kalıyor, ışık hüzmesi gibi efektle düzelt; glitchy bir yer görmek istemiyorum." `SeamLayer` baştan yazıldı:
köşe başına tek ortak nokta (`WeldPoint` / `SharedPoint`), eşleşen kenar tek parça, eşleşmeyen kenarda ışık şeridi (yüzeyler
23–24, shader'da gezinen parıltı; Reduce motion'da durağan). Birleşen kenarın altındaki yan duvar çizilmez. Testler:
`VisualPassTests` (dört gezegende ortak köşe ve gövde çakışması, yarı dolu haritalar).