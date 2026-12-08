# Globle — Tutorial tasarımı

Tarih: 2026-11-24 (ilk yazım), aynı gün koda karşı gözden geçirildi · Durum: **uygulandı** (2026-11-24; ayrıntı ve farklar §11).

Hedef oyuncu: Globle'ı da Dorfromantik'i de hiç oynamamış, karo yerleştirme oyunlarını bilmeyen sıradan biri. Tarayıcıda (itch.io) fare ve klavyeyle oynuyor (oyun dokunmatik değil), sabırsız; uzun metin okumaz.

Oyuncunun sonunda bilmesi gereken her şey (oyunun bugünkü kurallarıyla, kural sürümü 12):

- Gezegen beşgen hücrelerden oluşur; her karonun 5 kenarı vardır.
- Karo, dolu bir hücrenin komşusuna konur.
- Dört renk/şekil: mavi daire, sarı üçgen, mercan kare, nane artı. Beyaz bölge boş topraktır, beyazla eşleşir.
- Aynı renk kenarlar yan yana gelince daha çok puan; karo döndürülebilir.
- Beş kenarı da dolu ve hepsi eşleşen hücre **kusursuz**dur: her kusursuz hücre +1 karo kazandırır (bir hamle komşu hücreleri de kusursuz yapabilir).
- Line'lar yalnızca Line'a ya da boş hücreye bakabilir; Line'ı kesecek karo konamaz.
- Görevler (renk alanını büyüt, Line'ı uzat) puan ve karo kazandırır.
- Karolar biterse oyun biter; gezegen tamamen kaplanırsa skor ×1,5.

---

## 1. İlkeler

1. **Yaparak öğren.** Her adım tek bir eylem ister; oyuncu eylemi yapınca sonraki adım gelir. "Next" düğmesiyle geçilen metin yok (yalnızca açılış ve kapanışta).
2. **Adım başına tek kavram.** Bir adımda yeni tek bir şey: yerleştir, döndür, gezegeni çevir, eşleştir…
3. **Kısa yazı, çok sembol.** Her ipucu en çok bir satır (≤ 40 harf) ve yanında oyunun kendi simgesi (fare, tuş, daire/üçgen/kare/artı, Line, rozet).
4. **Gösterilen yer parlar.** Yapılacak hücre, düğme ya da rozet nane rengi nabızla işaretlenir; geri kalan hafifçe soluklaşır.
5. **Kaybetmek yok.** Tutorial ayrı, kısa bir oyundur; deste senaryolu ve yeterlidir; oyuncu hata yapsa da ilerler.
6. **Atlanabilir, tekrar açılabilir.** Her an "Skip tutorial"; Ayarlar'dan "Replay tutorial".
7. **Oyunun gerçek kuralları.** Tutorial ayrı bir kural seti değildir: aynı puanlama, aynı Line kısıtı, aynı uyarılar; yalnızca deste, başlangıç haritası ve görevler senaryolu.

---

## 2. Ne zaman başlar

- **İlk açılışta** Play'e basınca: kısa kart "First time? · Tutorial (3 min) / Skip". Varsayılan seçili düğme Tutorial.
- Tutorial bitince ya da atlanınca bir daha sormaz (ayar: `TutorialDone`).
- Ayarlar ekranında: **Replay tutorial**.

---

## 3. Arayüz

- **İpucu kartı:** ekranın alt ortasında, bugünkü ipucu şeridinin yerinde; beyaz kutu + koyu çerçeve, solda büyük simge, sağda tek satır. Adım değişince kart yukarı kayarak yenisi gelir (menüdeki blop sesi).
- **İlerleme noktaları:** kartın üstünde küçük noktalar (●●●○○○…), kaçıncı adımda olduğunu gösterir.
- **Skip tutorial:** kartın sağ üst köşesinde küçük "Skip".
- **Odak:** hedef hücre/düğme nane nabzıyla parlar; hedef ekran dışında ya da gezegenin arkasındaysa kenarda küçük ok.
- **Başarı:** adım tamamlanınca kart yeşile döner, "✓" ve kısa blop sesi; 0,6 sn sonra sonraki adım.
- Sol üst skor, sağ üst görev sütunu ve deste kutusu ilgili adıma kadar **gizli**: ekranda yalnızca o an gereken şey olur.
- **Alt şeritle ilişki:** tutorial boyunca kart alt şeridin yerini alır. Oyunun kendi uyarıları (Line uyarısı, QUEST BREAKER, Perfect önizlemesi) kartın ikinci satırında mercan/nane renkte görünür; kartı silmez. Oyun içi ipuçları ve gezegeni çevirme hatırlatması tutorial'da gösterilmez.

---

## 4. Adımlar

Tutorial gezegeni: oyundaki en küçük gezegen (96 hücre); yalnızca kameraya bakan yüzün ortası kullanılır. Deste ve başlangıç haritası senaryoludur (aşağıda her adımın hazırlığı).

| # | Kavram | Oyuncuya görünen (EN) | Oyuncunun yapacağı | Geçme koşulu | Hazırlık / not |
|---|---|---|---|---|---|
| 0 | Amaç | **Cover the little planet with tiles.** (kart, "Start") | Start'a basar | Start | Ortada tek başlangıç karosu. Tek "Next" benzeri adım budur. |
| 1 | Yerleştirme | 🖱 **Click a glowing spot to place your tile** | Parlayan hücrelerden birine tıklar | Karo kondu | El karosu tamamen beyaz (Line yok): başlangıç karosunun her komşusu kabul. |
| 2 | Renkler ve eşleşme | 🔵 **Same colors touching score more** | Mavi kenarı mavi kenara getirip koyar | Mavi–mavi eşleşmeyle koyma | Haritada mavi kenarlı bir karo hazır; elde mavi kenarlı karo, doğru yöne bakıyor (döndürmek gerekmez). İmleç hücreye gelince eşleşen kenar nane yanar ve skor önizlemesi "+n" görünür; skor kutusu bu adımda belirir. İkinci satır: "White is empty land: it matches white". |
| 3 | Döndürme | 🖱 Right click or **Q · E: rotate the tile** | Karoyu döndürüp sarıyı sarıya getirir | En az bir döndürme + sarı–sarı eşleşmeyle koyma | Hedef hücrenin yanında sarı kenar; eldeki karonun sarı kenarı yanlış tarafta: döndürmeden eşleşmez. (Shift + tekerlek de döndürür; kartta yazmaz.) |
| 4 | Gezegeni çevirme ve yakınlaştırma | 🖱 Middle mouse or **WASD: turn the planet** | Gezegeni çevirir (yakınlaştırma isteğe bağlı) | Gezegeni yeterince çevirdi (bkz. §9: açı ölçümü eklenmeli) | Gezegenin arka tarafında parlayan bir hücre ve ekran kenarında ok. Oklar ve sol tuşla sürükleme de çevirir; kart en akılda kalan ikisini yazar. İkinci satır: "Wheel: zoom in and out" (zoom ayrı adım değil; Ege'nin kararı). Bu, gezegeni çevirme hatırlatmasının 1.'si sayılır (§5). |
| 5 | Kusursuz yerleşim | ✨ **Match all 5 sides: Perfect! +1 tile** | Beş kenarı da eşleşen hücreye koyar | Kusursuz yerleşim | Beş komşusu da dolu bir "delik" hücre ve ona her kenarıyla uyan karo (gerekirse döndürülerek). Deste kutusu bu adımda belirir; "+1" sayacın üstünden yavaşça yükselir. İkinci satır: "Tiles left: when it hits 0, the game ends". |
| 6 | Line | ━ **Lines must connect to Lines** | Elindeki Line karosunu haritadaki Line'ın ucuna bağlar | Line uzadı | Haritada bir Line ucu; elde Line karosu. Önce Line'ın ucuna düz kenarlı bir yere denerse oyunun gerçek uyarısı çıkar ("Blocked: this tile would cut off a Line" ya da "Blocked: your Line must meet a Line") ve hücrede küçük mercan yasak işareti; bu bir hata değil, öğrenme anı. |
| 7 | Görevler | 🏷 **Quests: grow a color patch** | Görev rozetinin üstüne gelir, sonra görevi tamamlar | Görev tamamlandı | Haritada bir "Grow Square" görevi (hedef 3). Rozet yalnızca simgedir; üstüne gelince "1/3" yazar ve büyütülecek açık kenarlar vurgulanır. Sağ üst görev sütunu bu adımda belirir (sütunda her görev ilerlemesiyle yazar). Görevi bitirecek hamlenin önizlemesinde "QUEST FINISHER!"; tamamlanınca puan ve karo. İkinci satır: "Some quests ask you to extend a Line". |
| 8 | Yeni görev ve düzeltme | ↶ **Z or Undo: take back your last tile** | Bir kez Undo'ya basar | Undo kullanıldı | Bu adımda eldeki karo yeni bir görev getirir: sağ üstte mercan çerçeveli rozet ("this tile brings a new quest"). Undo yalnızca son hamleyi geri alır. İkinci satır: "Skip tile: send a tile to the bottom (5 free)". Tutorial'da Skip, gerçek oyunun hakkını harcamaz (ayrı oyun). |
| 9 | Kapanış | **Cover the whole planet: score ×1.5. Have fun!** | "Play" | — | Tutorial biter; oyuncu normal oyuna geçer (yeni gezegen, gerçek deste, 5 Skip hakkı). `TutorialDone = 1`. Esc ile menü de kartta bir kez anılır: "Esc: menu". |

Toplam 9 eylem, tahmini 2–3 dakika.

### Senaryolu deste ve harita

Her adımın el karosu ve haritadaki hazır karolar elle tasarlanır (bir `ScriptedTileSource` ve başlangıç haritası). Adım sırası sabit; oyuncu Undo yaparsa aynı karo geri gelir. Hazır karolar adımın gerektirdiği durumu kurar: mavi kenar (2), yanlış yöne bakan sarı (3), arkada hedef hücre (4), beş komşusu dolu delik (5), Line ucu (6), görev (7), görev getiren karo (8). Deste, tutorial sırasında oyunun bitmesine yetmeyecek kadar uzun tutulur (karolar bitmez).

---

## 5. Gezegeni çevirme hatırlatması (uygulandı, 77b7065)

- Tutorial'ın 4. adımı bunu öğretir.
- Oyun içinde: oyuncu 3 karo koyduktan sonra 40 sn gezegeni kendisi çevirmezse (WASD/oklar, orta tuş ya da sol sürükleme) alt şeritte **"Middle mouse or WASD: turn the planet"** 6 sn görünür; çevirince hemen kalkar.
- Bütün oyunlar boyunca **toplam 3 kez**, sonra hiç (sayaç ayarlarda saklanır, `OrbitHintsShown`).
- Tutorial uygulanınca: 4. adım tamamlanınca sayaç 1 artırılır (`GameSettings.CountOrbitHint`); böylece toplam yine 3 olur (tutorial + en çok 2 hatırlatma). Bugünkü kodda tutorial olmadığından 3 hatırlatmanın hepsi oyunda gösterilebilir.

---

## 6. Takılınca yardım

- Bir adımda 15 sn eylem yoksa: hedef daha belirgin parlar ve kart bir kez hafifçe zıplar.
- 30 sn yoksa: kartın altında küçük ikinci satır (ör. 3. adımda "Try Q or E until yellow meets yellow").
- Oyuncu yanlış eylemi tekrarlıyorsa (ör. 3 kez döndürmeden koymaya çalışırsa) aynı ikinci satır hemen gelir.
- Kart hiçbir zaman oyunu durdurmaz; oyuncu kendi bildiği gibi oynamaya devam edebilir, koşul sağlanınca adım geçer.

---

## 7. Kenar durumları

| Durum | Davranış |
|---|---|
| Oyuncu adımın istediğini önceden yaptı (ör. 2. adımda döndürdü) | Kavram öğrenilmiş sayılır; o adım geldiğinde hemen ✓ ile geçilir. |
| Adımın istemediği bir hamle (ör. 2. adımda maviyi eşleştirmeden başka yere koydu) | Hamle geçerli kalır; adım sürer. Senaryo karosu tükenmesin diye hazırlık o adım için yeniden kurulur (aynı karo yine gelir). |
| Undo | Serbest (yalnızca son hamle); adım ilerlemesi geri alınmaz. |
| Esc / menü | Tutorial duraklar; "Resume" ile kaldığı adımdan sürer. "Main menu" tutorial'ı bırakır (bitmiş saymaz; sonraki Play'de yine sorar). |
| Skip | Onay yok; `TutorialDone = 1`, normal oyun başlar. |
| Pencere küçük / 4:3 | Kart ve oklar arayüz biriminde konumlanır (640×360 mantıksal), sığar. |
| Ayarlar'da Hints kapalı | Tutorial yine çalışır (açıkça istendi); oyun içi ipuçları kapalı kalır. |
| Tarayıcı sekmesi arkada | Oyun arka planda tamamen durur (runInBackground kapalı); zamanlayıcılar da durur. |
| Rekorlar | Tutorial oyunu rekor tablosuna girmez. |

---

## 8. Ölçme (isteğe bağlı)

Yerelde sayılır (gönderilmez): adım başına süre, Skip oranı, hangi adımda takılındığı, tutorial sonrası ilk oyunda gezegeni çevirme ve kusursuz sayısı. Yayın öncesi birkaç kişiyle elle test: "Hiç oynamamış biri yardımsız 3 dakikada bitirebiliyor mu?"

---

## 9. Uygulama notları (ileride)

- `TutorialController`: adım durum makinesi; her adım {kart metni, ikinci satır, simge, odak hedefi, geçme koşulu, hazırlık}.
- Geçme koşulları:
  - **Bugün var:** `PlacementController` hamle raporu (`MoveReport`: kondu, kusursuz hücreler, tamamlanan görevler), eşleşme bilgisi (`CellMap.GetEdgeFits`), döndürme (`PlacementSession.HandRotation`), Undo, `CameraController.LastUserTurnTime` (çevirdi mi), `CellMap.LineBlockReason` (Line uyarısı).
  - **Eklenmeli:** gezegenin ne kadar çevrildiği (başlangıç yönüne göre açı) (CameraController'da küçük bir sayaç); zoom ayrı adım olmadığından zoom olayı gerekmez.
- Senaryo: `ScriptedTileSource` + elle kurulmuş başlangıç haritası; görev kuralları senaryolu (adım 7'de tek Grow görevi hedef 3, adım 8'de görev getiren karo).
- Arayüz: HudView'daki alt şerit kart olarak genişletilir; odak parlaması `FrontierHighlightView` ve rozet vurgusuyla; skor/görev/deste kutularını adım adım açan bir görünürlük maskesi.
- Ayarlar: `TutorialDone`, "Replay tutorial" düğmesi.
- Testler: her adımın geçme koşulu, önceden yapılmış adım, Skip/Resume, Undo, tekrar oynatma, hatırlatma sayacının 1 artması, tutorial'ın rekora girmemesi.

---

## 10. Açık sorular (Ege'ye)

1. ~~Tutorial ilk açılışta zorunlu mu, sorulsun mu?~~ **Karar (Ege, 2026-11-24): sorulsun, varsayılan seçili düğme Tutorial** (§2).
2. ~~Zoom ayrı adım mı?~~ **Karar (Ege, 2026-11-24): birleştirildi**, 4. adımın ikinci satırı.
3. ~~Tutorial sonrası aynı gezegen mi, yeni mi?~~ **Karar (Ege, 2026-11-24): yeni gezegen**, temiz başlangıç (gerçek deste, 5 Skip hakkı, rekora girer).

---

## 11. Uygulama (2026-11-24)

- **Kod:** `Core/Play/Tutorial.cs` (adım mantığı, sahne kurulumu, `ScriptedTileSource`), `PlacementSession.PlaceScenery/RemoveScenery/ReplaceHand`, `QuestBook.ScriptNext`, `PlacementController.BeginTutorial/RefreshScene/FocusOn`, `MapView.SyncTiles`, HudView (soru ekranı, kart, düğmeler, görünürlük), `GameSettings.TutorialDone`.
- **Sahne her adımın başında kurulur:** oyuncunun karolarının kenarındaki boş hücrelere, başlangıca en yakından (mavi karo, sarı karo, beş komşusu dolu delik, Line ucu). El o adımın karosu olur; kamera odağa yumuşakça döner. Oyuncu karoyu başka yere koyarsa adım takılmaz: sahne yeniden kurulur (görev adımında ele kare karo verilir).
- **Geçme koşulları:** gezegeni çevirme = toplam 0,8 sn çevirme girdisi (açı ölçmek yerine); döndürme önceden yapıldıysa döndürme adımı atlanır (çevirme, kusursuz, Line, görev de aynı).
- **Testler:** `TutorialTests` (bütün adımlar gerçek gezegende baştan sona oynanır; öğrenilmiş adım atlanır; ıskalanan hamle sahneyi yeniden kurar; kart satırları ≤ 40/42 harf), `MenuTests` (ilk Play sorusu, Skip bir daha sormaz, kart, kutuların gizlenmesi, Replay). QA: `20-tutorial-*.png`.
- **Sonradan eklendi (aynı gün):** hedef hücrede nabız gibi atan nane halka (`TutorialFocusView`; dolu hücrede karonun üstünde), hedef ekranda değil ya da gezegenin arkasındaysa ekran kenarında nane ok; takılınca yardım (15 sn eylem yoksa kart sekerek dürtülür, 30 sn ya da iki ıskalamada ikinci satır yardım satırına döner); adım geçilince kart 0,6 sn yeşil "✓" ile kapanır, yeni kart aşağıdan kayarak gelir (Animasyonlar kapalıyken anında). Testler: `TutorialTests` (dürtme/yardım, kart animasyonu, halka nabzı). QA: `20-tutorial-5b-ok.png`.
- **2026-11-25 (Ege):** ilk kartta "Start", son kartta "Start game" ekranın ortasında kocaman; basılmadan karo konmaz (girdi kapalı), son kartta Skip yok. Tutorial bitince iki köşeden konfeti ve özgün kutlama sesi (`celebrate.wav`, Tools/BauhausMusic --sfx; dış kaynak yok). Kırılma korumaları: tutorial destesi azalınca tamamlanır (oyun bitmez); Skip tile adımın özel karosunu atarsa adım yeniden kurulur; sahnesi kurulamayan adım atlanır; tutorial'dayken menüden yeni oyun/ana menü/oyunu bitir tutorial'ı temiz bırakır.
- **2026-11-25 (Ege): Geri alma (Undo) adımı kaldırıldı.** Tutorial 9 adım: görev tamamlanınca doğrudan son kart ("Start game"). Geri almayı oyun içi ipucu (HintCoach, "Undo" ipucu) hatırlatır. Kontrol adımlarında fare/tuş çizimi kartta (Place sol tık, Rotate/Line sağ tık + Q E, Turn orta tuş + W A S D).

## 12. Oyun içi ipuçları (2026-11-25)

Tutorial'da öğretilenler normal oyunda arada hatırlatılır (`Game/Play/HintCoach.cs`). Alt şeritte tek satır, 7 sn; iki ipucu arası en az 45 sn; her ipucu oyunda en çok 2 kez (az karo uyarısı 1 kez); ilk 5 hamlede ve tutorial'da susar.

| İpucu | Ne zaman |
|---|---|
| Tip: right click or Q / E rotates a tile | 6 karo hiç döndürülmeden kondu |
| Tip: this tile fits a hole: Perfect +1 | Eldeki karo bir dönüşüyle beş komşusu dolu bir deliğe her kenarıyla uyuyor |
| Tip: hover a quest badge for progress | Açık görev var, oyuncu hiç rozetin üstüne gelmedi |
| Tip: Z or Undo takes back your last tile | Son karo en az iki komşuya değdi ama hiçbir kenarı uymadı |
| Tip: no match? Skip tile sends it down | Eldeki karo hiçbir yere eşleşen kenarla konamıyor |
| Tip: perfect fits and quests give tiles | 8 ya da daha az karo kaldı |

Gezegeni çevirme hatırlatması (en çok 3 kez) da bu ayara bağlı. **Kapatma:** Ayarlar'da "Hints (H): On/Off" ya da oyunda **H** tuşu (şeritte kısa onay: "Hints off · H: show").
## 13. Yeniden tasarım: tutorial = ilk oyun (2026-11-25)

Ege: "tutorial insanlara çok karışık geliyor". Araştırma: `claude/Arastirma/2026-11-25-tutorial-arastirma.md`
(Dorfromantik ayrı bir ders yerine oyunun kendisinde, yeri gelince öğretir). Ege "Tutorial = first game" seçti.
Bu bölüm 1–12'deki kurgulu tutorial'ın yerini alır.

- **Ayrı tutorial yok:** soru ekranı ("First time?"), ortadaki büyük Start / Start game, ilerleme noktaları, Skip, 96
  hücrelik ayrı tutorial gezegeni, haritaya kendiliğinden konan sahne karoları ve kendi kendine dönen kamera kalktı.
- **İlk oyun = tutorial:** dersler bitmediyse Globle 1'in gerçek oyununda (rekora girer). Her ders yeri gelince tek
  satır (+ soluk ikinci satır) ve kontrol derslerinde fare/tuş çizimi; yapılınca yeşil ✓, sonraki aşağıdan kayar.
- **Dersler (`Core/Play/Tutorial.cs`):** Place (oyun başında) → Match (renkler eşleşene dek) → Rotate (elde renk
  varken, döndürene dek) → Turn (3 karodan sonra, 0,8 sn çevirene dek); Quest (ilk görev gelince öne geçer; görev
  eldeyken "This tile brings a quest: place it", haritadayken "Quest: grow this patch to the number"; ilk görev
  bitince öğrenilir); Perfect (isteğe bağlı: elde bir deliğe tam uyan karo varken, delikte halka). Önceden yapılan şey
  öğretilmez. Temel beş ders bitince "Well done! Now cover the planet" şeridi, biraz konfeti ve kutlama sesi.
- **Dost eller:** ilk altı el kolay karolar (daire, daire+üçgen, üçgen+daire; sonra kare); dördüncü ele kesin bir
  Büyütme görevi (hedef blok + 3). Haritaya hiçbir şey kendiliğinden konmaz.
- **Kalıcılık:** öğrenilen dersler `GameSettings.TutorialLessons` (bit maskesi); ilk oyun yarıda biterse sonraki
  Globle 1 oyunu kalanlarla sürer. Bitince `TutorialDone`. İpuçları kapalıysa (H) dersler de gizli. Ayarlar →
  "Replay tutorial" dersleri sıfırlar ve Globle 1'de yeni oyun açar.
- **Line:** tutorial'da yok; Globle 2'de ilk Line karosu gelince alt şeritte "New: Lines must connect to Lines"
  (`HintCoach.Tip.Lines`, oyunda bir kez, beklemeden).
- **Testler:** `TutorialTests` (ders sırası, dost eller, görev, kalıcılık, kusursuz deliği), `MenuTests` (soru ekranı
  yok, kart, H gizler, yalnız gerçek ilk oyunda, bitiş şeridi, Replay), `HintCoachTests` (Line ipucu). QA: `20-tutorial-*`.
## 14. Anlaşılırlık turu (2026-11-26)

Ege: "tutorial'ı daha da anlaşılır kıl". Tarayıcıda baştan oynandı; bulunanlar ve yapılanlar:

- **Hata:** deste kutusu desteden gelecek karoyu gösteriyordu, ama dersler eli dost karoyla değiştiriyordu; kutudaki karo
  hiç gelmiyordu. Kutu artık gerçekten gelecek karoyu gösterir (`Tutorial.TryPeekUpcoming`, `HudView.PeekUpcoming`).
- **Kutu başlığı:** tepside küçük "NEXT" (kutudaki karo eldeki sanılıyordu; eldeki karo yalnızca imleçle görünür).
- **Place ikinci satırı:** "Point at a spot to preview your tile" (eldeki karo ekranda yok, imleçle görünür).
- **Match:** eldeki karonun bir rengi aynı renge değecek hücrede nane halka (önce döndürmeden; `FindColorMatch`).
- **Quest:** görev haritadayken halka görevin karosunda; satırlar somut: "Quest: grow this square patch to 9",
  "Now 3/9. Done quests give tiles"; görev eldeyken "Your tile brings a quest: place it" / "Then grow its square patch to 4".
- Halka ders değişmeden yer değiştirince `Tutorial.FocusChanged`.
- **Testler:** `TutorialTests` (eşleşme halkası, kutudaki karo gerçekten gelir, görev satırları ve halka, satırlar karta sığar).

## 15. Net başlangıç (2026-12-08)

Ege: "oyun biraz karışık oldu gibi, tutorial'ı daha iyi anlatıp başlangıcı da daha net ve kolaylaştırmamız lazım."
Bulunanlar: amaç ancak en sonda söyleniyordu; ilk saniyeden Skip, NEXT, görev şeridi görünüyordu; karo ekonomisi
anlatılmıyordu; ilk oyunda yıldız karo çıkabiliyordu; eğitim oyunu da kaybedilebiliyordu. Ege bütün paketi seçti.

- **Amaç ilk kartta:** Place dersi artık "Cover the whole planet" / "Tiles run out · click a glowing spot"; kart
  görünürken karo sayacı 2,4 sn'de bir zıplar. (Oyunu durduran ayrı kart yok: 2026-11-25 kararı korunur.)
- **Karo ekonomisi:** Match "Match colors" / "All 5 sides matching gives +1 tile"; Quest "Grow this patch to the number"
  / "Finished quests give extra tiles"; Perfect "A perfect fit gives +1 tile". Rotate ve Turn kısa, tuşlar ikinci satırda.
- **Büyük kartlar:** ilk satır sığdığı sürece iki kat büyük (`HudView.CardTitleScale`). Dokunmatikte ikinci satırlar
  dokunma diliyle (`TouchSubText`).
- **Sade arayüz (`GuideKeepsHudSimple`):** dersler sürerken Skip ve sıradaki karolar yok (deste kutusu yalnızca
  sayaç); görev şeridi görev dersi gelince.
- **Yıldız yok:** dersler bitene dek yıldız karo dost karoya döner (`Tutorial.PrepareHand`, alta gönderince de).
- **Yedek karo:** dersler bitince +5 karo (`Tutorial.FinishBonusTiles`, `PlacementSession.GrantTiles`; geri alınamaz),
  şerit "Well done! +5 tiles. Cover the planet!".
- Testler: `TutorialTests` (yıldız yok, yedek karo, metinler), `MenuTests` (sade arayüz, bitişte yedek karo ve Skip).
  QA: `20-tutorial-*`.