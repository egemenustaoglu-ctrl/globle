# Teslim notu: gezegen

Tarih: 2026-11-19. Ege'nin isteği: küre prototipini beğendi ("beğendim devam et").

Ege'nin kararları:
- **Kural takımı A:** deste ve gezegen birlikte.
- **Gezegen boyu:** Ayarlar'dan seçilir.
- **Delik serbest:** beş komşusu dolu delikte hat kuralı aranmaz.
- **Bonus:** gezegen tamamen kaplanırsa büyük bonus.

Dal: `kahire`. Main'e henüz birleşmedi; Kahire beşgeni işinin üstüne geldi.

## Ne değişti

- **Harita bir gezegen.** Kahire beşgenleri bir küreyi kaplar: 96, 216 ya da 384 hücre. Hücre `CellCoord(gezegen boyu, indeks)`; komşuluk gezegenin tablosundan gelir (`Core/Grid/Planet.cs`).
  - Gezegen, yüzleri N×N kareye bölünmüş bir küpün "gyro" dönüşümüdür.
  - Her hücrenin beş komşusu var. Karşı kenar tablosu düzlemdekiyle aynı (0↔0, 1↔2, 3↔4), bu yüzden kurallar değişmeden taşındı.
  - Başlangıç hücresi küp köşesinden uzakta seçildi. Küp köşelerinde üç hücre buluşur ve biçim en çok orada bozulur.
- **Oyun sonu:** deste biter ya da gezegenin son hücresi dolar.
  - Gezegen dolarsa skor ×1,5 olur.
  - Gezegeni dolduran hamle geri alınamaz.
  - Oyun sonu kutusunda "Planet complete! Score x1.5" yazar; dolmadıysa "Planet 64/96".
- **Delik kuralı:** en az dört komşusu dolu hücrede hat kısıtı aranmaz (kural 9; önce beş). Dolu bir karoya bakan hat ucu kapanmış sayılır, açık uç değildir.
- **Gezegen boyu:** Ayarlar → "Planet: 96 cells" düğmesi 96 → 216 → 384 arasında döner.
  - Bir sonraki yeni oyunda geçerli olur.
  - Her boyun kendi destesi var (96: 52, 216: 118, 384: 215) ve kendi rekor tablosu.
  - Ayarlar ekranı "Planet size applies to the next game" der; ana menünün arkasındaki örnek koloni seçili boyda çizilir.
- **Kural sürümü 9:** rekorlar yeni tabloda. Gezegende bayrak (Kapatma) görevi doğmaz.
- **Kamera** gezegenin çevresinde döner:
  - orta tuşla sürükle ya da WASD / oklar;
  - tekerlek yakınlaştırır;
  - Home bütün gezegeni gösterir;
  - oyun başında başlangıç karosuna karşıdan bakar;
  - açılışta uzaktan, başka bir açıdan süzülür.
- **Seçim:** imleç ışını küreye çarptığı yerdeki hücreyi seçer. Dolu karonun üstündeyse en yakın sınır hücresine yapışır.
- **Görünüm:**
  - Her karo kendi hücresinin düzlemine oturur ve hücresinin şeklindedir; her karonun kendi mesh'i var.
  - Halka, ışıldama, enerji zikzağı ve görev vurgusu da hücrenin düzleminde.
  - Görev etiketleri ekranda karonun üstünde durur; arka yüzdeki görevlerin etiketi gizlenir.
  - Dalga efektinin halkaları komşuluk adımına göre sayılır.
- **Gezegen ızgarası:** boş hücrelerin kenarları ince beyaz çizgidir. Gezegenin küre biçimi ve kalan boş yer görünür.
- **Arayüz:** deste kutusunun üstünde "Planet 31/96" sayacı var.
- **Organik titreme ve kıvrım kalktı.** Gezegende hücreler zaten eşit değil. Paletteki iki ayar ve `OrganicField` silindi.

## Denge

### Gezegen denge paketi (kural sürümü 9)

İlk entegrasyonda (kural 8) iki denetim kalıyordu:
- bayrak görevi %98 başarılıydı (D4.4);
- oyun sonunda karoların %3,2'si hiçbir yere konamıyordu (D6).

Deneylerden sonra paket uygulandı:
- **Delik eşiği 4:** en az dört komşusu dolu hücrede hat kısıtı aranmaz. Konamayan karo %3,2 → %0,07; hat yüzünden kapalı sınır hücresi %17 → %13.
- **Gezegende bayrak görevi yok:** gezegen dolarken her grup kendiliğinden kapanıyordu; bayrak bedava karoydu.
- **Desteler yeniden ayarlandı:** delik kuralı gezegeni kolaylaştırdığı için 96: 60 → 52, 216: 140 → 118, 384: 240 → 215.

Tam rapor: 60 senaryo, bot başına 400 oyun (`claude/Denge/Denge-Raporu.md`).

| | Kahire düzlem (kural 7) | Gezegen kural 8 | Gezegen kural 9 |
|---|---|---|---|
| Deste (96 hücre) | 45 | 60 | 52 |
| Skor (Planlayıcı) | 58,0 | 77,0 | 72,9 |
| Oyun uzunluğu | 80,8 | 90,6 | 85,6 |
| Gezegen tamamen kaplandı (Planlayıcı / Uyumcu / Rastgele) | — | %34 / %16 / %0 | %32 / %10 / %0 |
| Beceri farkı | ×2,24 | ×2,14 | ×2,38 |
| Denetimler | 14/1/0 | 11/2/2 | 13/1/0 |

Kalan tek uyarı D12: geç oyunda doğan Büyütme görevi başarısı %34,8 (sınır %35).

Diğer boylar, kendi desteleriyle:

| Gezegen | Deste | Kaplandı (Planlayıcı) | Skor | Denetimler |
|---|---|---|---|---|
| 216 | 118 | %36 | 192,2 | 14/0/0 |
| 384 | 215 | %34 | 375,2 | 14/0/0 |

Seçenekler (96 hücre):

| Senaryo | Skor | Gezegen kaplandı (Planlayıcı) |
|---|---|---|
| Deste 45 | 58,9 | %13 |
| Deste 60 | 88,2 | %63 |
| Delik eşiği 5 (kural 8) | 65,3 | %15 |
| Delik eşiği 3 | 74,6 | %35 |
| Bayrak geri (%25) | 74,5 | %38 (bayrak başarısı yine %100) |
| Bonus yok | 61,7 | %32 |
| Bonus ×2 | 84,2 | %32 |
## Ege nasıl dener

1. `kahire` dalında Unity'de Play (Ayarlar'da gezegen 96).
2. Gezegeni çevirmek (orta tuş / WASD) ve yakınlaştırmak rahat mı? Arka yüze geçmek oyunu bölüyor mu?
3. "Planet 31/96" sayacı ve ince ızgara gezegenin bitebileceğini hissettiriyor mu?
4. Son deliklerde delik kuralı (dört komşusu dolu hücrede hat serbest) anlaşılıyor mu? Karo konamayınca "Skip tile" yeterli mi?
5. Gezegeni bitirmek (×1,5) ulaşılabilir ama zor mu? 52'lik deste uygun mu? Bayrak görevlerinin kalkması eksik hissettiriyor mu?
6. Ayarlar'dan 216 ve 384'ü dene: uzun oyunlar nasıl? Kamera büyük gezegende yeterli mi?
7. Görev etiketleri gezegen dönerken düzgün mü (arka yüzde gizleniyor)?

## Efektler (2026-11-19, ikinci tur)

Ege'nin isteği: her karoyu yerleştirince küçük bir efekt; oyunun ilk açılışında küre dönsün ve başlangıç noktasında dursun, "biraz efektli güzel bir şey".

- **Karo koyma:** karo indiği an hücrenin çevresinden ince bir halka genişler. Halka siyah çerçeveli beyaz bir çizgidir, sonunda 1-bit usulü yanıp sönerek kaybolur (0,42 sn). Bir ve iki halka uzaktaki komşu karolar hafifçe zıplar.
- **Açılış:**
  - Gezegen bütünüyle görünürken bir buçuk tur hızla döner.
  - Yavaşlayarak başlangıç noktasında durur; kamera dönüş yavaşlarken yaklaşır (toplam 2,6 sn).
  - Gezegen dururken başlangıç karosu gökten sekerek iner. İlk değdiği an büyük bir halka yayılır, komşular zıplar.
  - Arayüz ardından kayarak gelir.
- **Yıldızlar:** gezegenin çevresinde, geniş bir küreye serpilmiş tek ya da iki piksellik beyaz noktalar. Kamera döndükçe kayarlar; açılıştaki dönüş hissini güçlendirir.
- Ayarlar → Animasyonlar kapalıyken halka, zıplama ve açılış oynamaz. Yıldızlar sabittir, her zaman görünür.

Ege nasıl dener:
1. Yeni oyun: gezegen dönüp başlangıç noktasında güzelce duruyor mu? 2,6 saniye uzun mu?
2. Karo koyunca halka ve zıplama hoş mu, çok mu az ya da çok mu fazla?
3. Yıldızlar göz yoruyor mu? (Önceki "kırçıllı istemiyorum" isteğine dikkat ettim: sayıca seyrek, gezegenin üstüne binmez.)

## Seviyeler, polish ve denge (2026-11-19, üçüncü tur)

Ege'nin isteği:
- genel bir polish turu;
- üç gezegen boyu üç seviye olsun, ilk gezegeni tamamlayan bir sonrakini açsın, seçim Ayarlar'dan çıkıp Play'in altına gelsin;
- deste gezegenin ihtiyacının bir kısmı olsun, görevlerin çoğunu başaran kazandığı karolarla gezegeni tamamlayabilsin.

**Seviyeler**
- Seviye 1 = 96 hücre (baştan açık), seviye 2 = 216, seviye 3 = 384.
- Bir seviyenin gezegeni tamamen kaplanınca sıradaki açılır ve seçilir. Oyun sonu kutusunda "Level 2 unlocked!" yazar.
- Ana menü:
  - Play'in hemen altında "Level 1: 96 cells" düğmesi var; açık seviyeler arasında döner.
  - Kilitliyken düğme soluktur; üstte "Cover all of level 1 to unlock level 2" yazar.
  - Ana menüde en yüksek skor seçili seviyenindir.
- Rekor tablosu seviye başına ayrı ("High scores · Level 1: 96 cells").
- Ayarlar'dan gezegen boyu çıkarıldı.
- İlerleme kural sürümünden bağımsız saklanır; denge değişince açılan seviyeler kapanmaz.

**Denge (kural sürümü 10)**
- Deste, doldurulacak hücrelerin %45'i: 43 / 97 / 172 karo (önce 52 / 118 / 215).
- Görev ödülü 6 karo (önce 4).
- Laboratuvara yeni bir ölçü eklendi: görevlerin çoğunu (≥%50) ve azını (<%30) başaran oyunlarda gezegen kaplama oranı. Planlayıcı bot, 400 oyun:

| | Kural 9 (deste 52, ödül 4) | Kural 10 (deste %45, ödül 6) |
|---|---|---|
| Görevlerin çoğunu başaran oyunlarda gezegen kaplandı | %44 | **%73** |
| Görevlerin azını başaran oyunlarda gezegen kaplandı | %0 | %0 |
| Bütün oyunlarda gezegen kaplandı | %32 | %41 |
| Skor | 72,9 | 73,9 |
| Beceri farkı | ×2,38 | ×2,96 |
| Denetimler | 13/1/0 | 12/2/0 |

- Kalan iki uyarı:
  - D10: skor yayılımı biraz geniş, çünkü gezegen bonusu skoru ikiye ayırıyor;
  - D12: geç oyunda Büyütme görevi başarısı %35'in hemen altında.
- Seviye 2 ve 3'te gezegen kaplama %45 ve %33; görevlerin çoğunu başaranlarda %82 ve %70. Bütün denetimler geçiyor.
- Gezegenin yolu artık görevlerden geçiyor: görevleri başaramayan oyuncu karosuz kalır.

**Polish**
- **Sol tuşla sürükleme gezegeni çevirir.** Tıklayıp bırakmak karo koyar; karo artık bırakınca konuyor, basınca değil. Arayüz düğmesinin üstünde başlayan sürükleme gezegeni çevirmez.
- **Oyun sonu:**
  - kamera uzaklaşıp bütün gezegeni gösterir;
  - gezegen tamamlandıysa çöküş yerine kutlama oynar: büyük halka ve bütün gezegenden geçen dalga.
- **Ana menü:** arkadaki gezegen bütünüyle görünür, seçili seviyenin boyundadır ve yavaşça döner. Play'e basınca kamera oyun yakınlığına döner ve açılış oynar.
- **Sayaç:** deste kutusunun üstünde "Level 1 · 31/96".
- **İpuçları:** "Q / E: rotate · Drag: turn planet" ve "Cover the whole planet: score x1.5".

Ege nasıl dener:
1. Ana menü: arkada dönen gezegen, Play'in altındaki seviye düğmesi ve kilit ipucu anlaşılıyor mu?
2. Sol tuşla sürükleyerek çevirmek ve tıklayıp bırakarak koymak rahat mı? Yanlışlıkla koyma oluyor mu?
3. Seviye 1'i görevleri kovalayarak bitirmek ulaşılabilir mi? 43 karoyla başlamak sıkışık mı?
4. Gezegeni bitirince kutlama, kameranın uzaklaşması ve "Level 2 unlocked!" yeterince ödüllendirici mi?

## Ses (2026-11-19, dördüncü tur)

Ege'nin isteği: internetten telif ücreti olmayan kaliteli sesler bulup gerekli yerlere koymak. Bütün dosyalar CC0'dur (kamu malı; ticari kullanım serbest, isim vermek zorunlu değil). İndirmeden önce Ege onayladı. Kaynaklar: `Assets/MarsRomantik/Resources/Audio/KAYNAKLAR.md`.

- **Efektler:** Kenney "Interface Sounds" (GitHub kopyası: Calinou/kenney-interface-sounds). 100 sesten 18'i seçildi.
- **Oyun müziği:** isaiah658, "Ambient Relaxing Loop" (OpenGameArt).
- **Ana menü müziği:** Centurion_of_war, "Space Echo" (OpenGameArt).

| Olay | Ses |
|---|---|
| Karo konur | `drop_001–003`'ten biri, her seferinde hafif farklı perdeyle (tekdüze olmasın) |
| Karo döner | `tick_002` (hafif perde farkı) |
| Kusursuz | `confirmation_001` |
| Görev tamamlandı | `maximize_006` |
| Yeni karo görev getiriyor | `pluck_001` |
| Karo oraya konamaz (hat) | `error_008` |
| Alta gönderme / geri alma | `minimize_006` / `back_002` |
| Arayüz düğmesi / ayar | `click_001` / `toggle_002` |
| Duraklatma açılır / kapanır | `open_001` / `close_001` |
| Deste bitti | `minimize_005` |
| Gezegen tamamlandı, seviye açıldı | `confirmation_004`, ardından `maximize_009` |
| Açılışta başlangıç karosu iner | `drop_004` (karo yere değdiği an) |

- **Müzik:** ana menüde "Space Echo", oyunda "Ambient Relaxing Loop". Döngüde çalar, geçişlerde 1,6 sn'de yumuşakça birbirine karışır.
  - Müzik dosyaları akışla (streaming) yüklenir, bellekte açılmaz.
- **Ses düzeyi (beşinci tur):** Ayarlar'da açma/kapama yerine iki kaydırma çubuğu var: "Sound" (varsayılan 80) ve "Music" (varsayılan 60).
  - Fareyle sürüklenir ya da tıklanan yere atlar; klavyede seçip sol/sağ okla 10'ar değişir. 0 sessizdir.
  - Efekt çubuğu bırakınca yeni düzeyde örnek bir karo sesi çalar; müzik düzeyi sürüklerken anında değişir.
  - Çubuklar Ayarlar'ın açıldığı her yerde: ana menü, duraklatma menüsü ve oyun sonu kutusu (oyun sonuna Settings düğmesi eklendi). Değerler saklanır.
- **Temel ses düzeyleri:** efektler 0,55, müzik 0,32 (çubuk bunlarla çarpılır). Aynı ses 40 ms içinde üst üste çalmaz.
- **Ses kontrolü (testle):** ana menüde menü müziği, oyuna geçince oyun müziği; düğme, döndürme, koyma, geri alma, duraklatma, kusursuz ve oyun sonu sesleri doğru olayda isteniyor (`AudioTests`).
- Editör testlerinde ses çalınmaz. Test: her sesin ve müziğin dosyası yükleniyor mu.

Ege nasıl dener:
1. Ses düzeyleri dengeli mi? Müzik efektleri bastırıyor mu?
2. Karo koyma ve döndürme sesleri sık tekrarda yorucu mu?
3. Gezegen tamamlanınca ses yeterince "kutlama" mı?
4. Beğenmediğin sesi söyle: başka bir Kenney sesiyle değiştirmek tek satır (`GameAudio.ClipNames`).

## Menü gezegeni ve WebGL (2026-11-19, altıncı tur)

- **Hata:** Oyun ilk açıldığında ana menüdeki gezegen dönmüyordu (menüye sonradan dönünce dönüyordu).
  - Neden: `HudView.Start` menüyü ve dönen örnek gezegeni kuruyordu. Ardından `PlacementController.Start` gerçek oyunu başlatıp kamerayı başlangıç karosuna çeviriyor ve dönmeyi sıfırlıyordu. İki Start'ın sırası Unity'de tanımsız.
  - Düzeltme: açılışta menü gösterilecekse oturum menüden önce ve sessizce kurulur (`Begin(false)`: oyun müziği ve açılış gösterisi yok). Denetleyicinin Start'ı artık yeniden başlatmaz.
  - "Main menu" düğmesi de arkadaki yeni oyunu sessiz kurar. Önceden menünün arkasında açılış iniş sesi ve efekti oynuyordu.
  - Test: `MenuTests.StartInMenu_BeginsQuietly_AndThePlanetSpins`.
- **WebGL çıktısı:** menü MarsRomantik → **WebGL çıktısı al** (`Editor/WebGLBuild.cs`). Çıktı proje kökünde `Builds/WebGL` klasörüne gider, git'e girmez.
  - Gzip sıkıştırma ve "decompression fallback" açık. Bu sayede itch.io, GitHub Pages ya da basit bir yerel sunucuda ek ayar gerekmez.
  - `index.html` çift tıklayarak (file://) açılmaz, bir sunucudan açılmalı. Örneğin klasörde `python -m http.server 8000`, sonra http://localhost:8000.
  - Tarayıcıda Quit düğmesi yok. Açılışta tam ekran istenmez, çünkü tarayıcı tam ekranı yalnızca tıklamayla açar. Settings → Fullscreen ile açılır.

## Bilinen sınırlar

- Organik görünüm (titreme, kıvrım) gezegende yok.
- Play'de denenmedi; EditMode testleri (401/401) ve QA görüntüleri var.

## Testler

EditMode 401/401.
- **Yeni `PlanetTests`:** hücre sayısı, komşuluk ve karşı kenar tablosu, Euler ve köşe dereceleri, başlangıç hücresi, alan, yerel çerçeve, ışınla seçim, delik kuralı, gezegen dolunca oyun sonu ve bonus, ayarlar.
- **Yeni `PlanetViewTests`:** karonun hücre düzlemine oturması, hücreye özel mesh'ler, el, örtüler, kamera, rekor anahtarları, ızgara.
- Kahire düzlemine ve organik titremeye bağlı testler (`CellCoordTests`, `OrganicCairoTests`, `OrganicViewTests`) kaldırıldı; diğerleri gezegene uyarlandı.

QA görüntülerine yeni gezegen genel görünümleri eklendi (`18-gezegen-96`, `18-gezegen-96-yarim`, `18-gezegen-216`).
