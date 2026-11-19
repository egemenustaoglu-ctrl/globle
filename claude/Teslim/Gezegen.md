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

## Bilinen sınırlar

- Organik görünüm (titreme, kıvrım) gezegende yok.
- Kamera sol tuşla çevrilmiyor (sol tık karo koyar); orta tuş ya da tuşlar gerekli.
- Play'de denenmedi; EditMode testleri (394/394) ve QA görüntüleri var.

## Testler

EditMode 394/394.
- **Yeni `PlanetTests`:** hücre sayısı, komşuluk ve karşı kenar tablosu, Euler ve köşe dereceleri, başlangıç hücresi, alan, yerel çerçeve, ışınla seçim, delik kuralı, gezegen dolunca oyun sonu ve bonus, ayarlar.
- **Yeni `PlanetViewTests`:** karonun hücre düzlemine oturması, hücreye özel mesh'ler, el, örtüler, kamera, rekor anahtarları, ızgara.
- Kahire düzlemine ve organik titremeye bağlı testler (`CellCoordTests`, `OrganicCairoTests`, `OrganicViewTests`) kaldırıldı; diğerleri gezegene uyarlandı.

QA görüntülerine yeni gezegen genel görünümleri eklendi (`18-gezegen-96`, `18-gezegen-96-yarim`, `18-gezegen-216`).
