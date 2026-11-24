# Globle — Tutorial tasarımı

Tarih: 2026-11-24 · Durum: **yalnızca tasarım, uygulanmadı** (Ege: "şuan implement etmicez").

Hedef oyuncu: Globle'ı da Dorfromantik'i de hiç oynamamış, karo yerleştirme oyunlarını bilmeyen sıradan biri. Tarayıcıda (itch.io) fare ile oynuyor, sabırsız; uzun metin okumaz.

---

## 1. İlkeler

1. **Yaparak öğren.** Her adım tek bir eylem ister; oyuncu eylemi yapınca sonraki adım gelir. "Next" düğmesiyle geçilen metin yok (yalnızca açılış ve kapanışta).
2. **Adım başına tek kavram.** Bir adımda yeni tek bir şey: yerleştir, döndür, gezegeni çevir, eşleştir…
3. **Kısa yazı, çok sembol.** Her ipucu en çok bir satır (≤ 40 harf) ve yanında oyunun kendi simgesi (fare, tuş, daire/üçgen/kare/artı, Line, rozet).
4. **Gösterilen yer parlar.** Yapılacak hücre, düğme ya da rozet nane rengi nabızla işaretlenir; geri kalan hafifçe soluklaşır.
5. **Kaybetmek yok.** Tutorial gezegeni küçük ve deste sabittir: oyuncu hata yapsa da ilerler; Undo serbest.
6. **Atlanabilir, tekrar açılabilir.** Her an "Skip tutorial"; Ayarlar'dan "Replay tutorial".
7. **Oyunun gerçek kuralları.** Tutorial ayrı bir kural seti değildir: aynı puanlama, aynı Line kısıtı; yalnızca deste ve görevler senaryolu.

---

## 2. Ne zaman başlar

- **İlk açılışta** Play'e basınca: kısa kart "First time? · Tutorial (3 min) / Skip". Varsayılan seçili düğme Tutorial.
- Tutorial bitince ya da atlanınca bir daha sormaz (ayar: `TutorialDone`).
- Ayarlar ekranında: **Replay tutorial**.

---

## 3. Arayüz

- **İpucu kartı:** ekranın alt ortasında (bugünkü ipucu şeridinin yerinde), beyaz kutu + koyu çerçeve, solda büyük simge, sağda tek satır. Adım değişince kart yukarı kayarak yenisi gelir (blop sesi).
- **İlerleme noktaları:** kartın üstünde küçük noktalar (●●●○○○…), kaçıncı adımda olduğunu gösterir.
- **Skip tutorial:** kartın sağ üst köşesinde küçük "Skip".
- **Odak:** hedef hücre/düğme nane nabzıyla parlar; hedef ekran dışındaysa kenarda küçük ok.
- **Başarı:** adım tamamlanınca kart yeşile döner, "✓" ve kısa blop sesi; 0,6 sn sonra sonraki adım.
- Sol üst skor, sağ üst görev sütunu ve deste kutusu, ilgili adıma kadar **gizli**: ekranda yalnızca o an gereken şey olur.

---

## 4. Adımlar

Tutorial gezegeni: oyundaki en küçük gezegen (96 hücre), ama yalnızca kameraya bakan yüzün ortası kullanılır. Deste senaryoludur (aşağıda her adımın karosu).

| # | Kavram | Oyuncuya görünen (EN) | Oyuncunun yapacağı | Geçme koşulu | Senaryo / not |
|---|---|---|---|---|---|
| 0 | Amaç | **Cover the little planet with tiles.** (kart, "Start") | Start'a basar | Start | Gezegen yavaşça döner, ortada tek başlangıç karosu. Tek "Next" benzeri adım budur. |
| 1 | Yerleştirme | 🖱 **Click a glowing spot to place your tile** | Parlayan hücreye tıklar | Karo kondu | El karosu tamamen Nötr (beyaz). Yanlış hücre diye bir şey yok: herhangi bir komşu hücre kabul. |
| 2 | Renkler ve eşleşme | 🔵 **Same colors touching score more** | Mavi kenarı mavi kenara gelecek şekilde koyar | Eşleşen en az 1 kenar | Haritada bir mavi kenar hazır; elde mavi kenarlı karo. İmleç gezince eşleşen kenar nane yanar ve skor önizlemesi "+n" görünür: skor kutusu bu adımda belirir. |
| 3 | Döndürme | 🖱 Right click / **Q · E: rotate the tile** | Karoyu döndürüp sarıyı sarıya getirir | Döndürme + eşleşen kenarla koyma | Hedef hücrede sarı kenar, elde sarı kenarı yanlış tarafta olan karo: döndürmeden eşleşmez. |
| 4 | Gezegeni çevirme | 🖱 Middle mouse or **WASD: turn the planet** | Gezegeni çevirir | ≥ 60° çevirme | Gezegenin arkasında parlayan bir hücre ve ok. (Bu, 3 hatırlatmanın 1.'si sayılır; aşağıya bkz.) |
| 5 | Yakınlaştırma | 🖱 **Wheel: zoom in and out** | Tekerlekle yakınlaştırıp uzaklaştırır | İki yönde zoom | Kısa adım; isteğe bağlı otomatik geçiş 8 sn. |
| 6 | Kusursuz yerleşim | ✨ **Match every side: Perfect! +tiles** | Bütün kenarları eşleşen hücreye koyar | Kusursuz yerleşim | Dört yanı dolu bir "delik" hücre ve ona tam uyan karo. Deste kutusu bu adımda belirir: "+1" sayacın üstünden yükselir; kart "Tiles left: when it hits 0, the game ends". |
| 7 | Line | ━ **Lines must connect to Lines** | Line'ı Line'a bağlar | Line uzadı | Haritada Line ucu; elde Line karosu. Önce yanlış (düz kenar) bir hücreye denerse oyundaki gerçek uyarı çıkar ("Blocked: this tile would cut off a Line"); bu bir hata değil, öğrenme anı. |
| 8 | Görevler | 🏷 **Quests: grow a color patch** | Görev rozetinin üstüne gelir, sonra görevi tamamlar | Görev tamamlandı | Haritada "Grow Square" görevi (hedef küçük: 3). Rozetin üstüne gelince "1/3" ve açık kenarlar vurgulanır. Sağ üst görev sütunu bu adımda belirir. Tamamlanınca QUEST FINISHER + karo kazanımı. |
| 9 | Hata düzeltme | ↶ **Undo · Skip tile** | Bir kez Undo'ya basar | Undo kullanıldı | Kart: "Undo takes back your last tile. Skip sends a tile you don't like to the bottom (5 free)". |
| 10 | Kapanış | **Cover the whole planet: score ×1.5. Have fun!** | "Play" | — | Tutorial deste karoları biter; oyuncu normal oyuna geçer (yeni gezegen, gerçek deste). `TutorialDone = 1`. |

Toplam ~10 eylem, tahmini 2–3 dakika.

### Senaryolu deste

Her adımın el karosu ve haritadaki hazır karolar elle tasarlanır (bir `ScriptedTileSource` ve başlangıç haritası). Adım sırası sabit; oyuncu Undo yaparsa aynı karo geri gelir. Hazır karolar adımın gerektirdiği durumu kurar (mavi kenar, sarı kenar, delik hücre, Line ucu, görev).

---

## 5. Gezegeni çevirme hatırlatması (uygulandı, 77b7065)

- Tutorial'ın 4. adımı bunu öğretir.
- Oyun içinde: oyuncu 40 sn gezegeni kendisi çevirmezse alt şeritte **"Middle mouse or WASD: turn the planet"** 6 sn görünür.
- Bütün oyunlar boyunca **toplam 3 kez**, sonra hiç (sayaç ayarlarda saklanır). Tutorial uygulandığında 4. adım bu sayacın 1'i sayılacak (tutorial + en çok 2 hatırlatma = 3).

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
| Undo | Serbest; adım ilerlemesi geri alınmaz. |
| Esc / menü | Tutorial duraklar; "Resume" ile kaldığı adımdan sürer. "Main menu" tutorial'ı bırakır (bitmiş saymaz; sonraki Play'de yine sorar). |
| Skip | Onay yok; `TutorialDone = 1`, normal oyun başlar. |
| Pencere küçük / 4:3 | Kart ve oklar arayüz birimiyle konumlanır (640×360 mantıksal), sığar. |
| Ayarlar'da Hints kapalı | Tutorial yine çalışır (açıkça istendi); oyun içi ipuçları kapalı kalır. |
| Tarayıcı sekmesi arkada | Zamanlayıcılar (15/30 sn) gerçek oyun süresiyle sayar, arkada saymaz. |

---

## 8. Ölçme (isteğe bağlı)

Yerelde sayılır (gönderilmez): adım başına süre, Skip oranı, hangi adımda takılındığı, tutorial sonrası ilk oyunda gezegeni çevirme ve kusursuz sayısı. Yayın öncesi birkaç kişiyle elle test: "Hiç oynamamış biri yardımsız 3 dakikada bitirebiliyor mu?"

---

## 9. Uygulama notları (ileride)

- `TutorialController`: adım durum makinesi; her adım {kart metni, simge, odak hedefi, geçme koşulu, hazırlık}.
- Geçme koşulları mevcut olaylardan: `PlacementController` hamle raporu (kondu, eşleşme, kusursuz, görev), `CameraController.LastUserTurnTime` (çevirme), zoom değişimi, Undo.
- Senaryo: `ScriptedTileSource` + elle kurulmuş başlangıç haritası; görev kuralları senaryolu (tek Grow görevi, hedef 3).
- Arayüz: HudView'daki ipucu şeridi kart olarak genişletilir; odak parlaması `FrontierHighlightView` ve rozet vurgusuyla.
- Ayarlar: `TutorialDone`, "Replay tutorial" düğmesi.
- Testler: her adımın geçme koşulu, Skip/Resume, Undo, tekrar oynatma.

---

## 10. Açık sorular (Ege'ye)

1. Tutorial ilk açılışta zorunlu mu, sorulsun mu? (Öneri: sorulsun, varsayılan Tutorial.)
2. 5. adım (zoom) ayrı adım mı, yoksa 4. adımın ikinci satırı mı? (Öneri: birleştir, daha kısa.)
3. Tutorial bitince normal oyun aynı gezegende mi devam etsin, yeni gezegen mi? (Öneri: yeni gezegen, temiz başlangıç.)
