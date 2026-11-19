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
- **Delik kuralı:** beş komşusu dolu hücrede hat kısıtı aranmaz. Dolu bir karoya bakan hat ucu kapanmış sayılır, açık uç değildir.
- **Gezegen boyu:** Ayarlar → "Planet: 96 cells" düğmesi 96 → 216 → 384 arasında döner.
  - Bir sonraki yeni oyunda geçerli olur.
  - Her boyun kendi destesi var (96: 60, 216: 140, 384: 240) ve kendi rekor tablosu.
- **Kural sürümü 8:** rekorlar yeni tabloda.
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

Denge laboratuvarı, senaryo başına 500 oyun, 12 senaryo (`claude/Denge/Denge-Raporu.md`). Tam liste 50 senaryoda yaklaşık 90 dakika sürüyor, bu yüzden yalnızca gezegen, deste ve görev senaryoları koşturuldu.

| | Kahire düzlem (kural 7) | Gezegen 96 (kural 8) |
|---|---|---|
| Deste | 45 | 60 |
| Skor (Planlayıcı) | 58,0 | 77,0 |
| Oyun uzunluğu | 80,8 | 90,6 |
| Gezegen tamamen kaplandı | — | Planlayıcı %34, Uyumcu %16, Rastgele %0 |
| Beceri farkı | ×2,24 | ×2,14 |
| Denetimler | 14/1/0 | 11/2/2 |

Deste seçimi: güçlü oyuncunun (Planlayıcı) oyunlarının yaklaşık üçte birinde gezegen dolsun. Böylece "bitirebilecek miyim?" sorusu oyun boyunca açık kalır.

| Gezegen | Deste | Kaplandı (Planlayıcı) |
|---|---|---|
| 96 | 50 | %13 |
| 96 | **60** | **%34** |
| 96 | 70 | %53 |
| 216 | **140** | **%40** |
| 384 | **240** | **%35** |

Bonus olmasa skor 65,4 olurdu. Bonus ×2 olursa skor 88,7 olur.

**Kalan iki denetim** (sonlu gezegenin oyun sonundan geliyor):
- **D4.4 Bayrak görevi %98 başarılı.** Gezegen dolarken her grup bir gün kapanıyor. Bayrak ödülü küçük (2), ama görev kolay kaldı.
- **D6 Hiçbir yere konamayan karo %3,2** (sınır %0,5). Son boş hücreler azaldıkça hatlı karo konacak yer bulamıyor; oyuncu alta gönderiyor.

Uyarılar:
- **D11:** hat yüzünden kapalı sınır hücresi %17.
- **D12:** geç oyunda Büyütme görevi başarısı %32.

Bunlar ileride bakılacak denge işleri. Seçenekler:
- delik kuralını "dört komşusu dolu" hücreye genişletmek;
- oyun sonuna doğru hat ağırlığını azaltmak;
- bayrağın gezegende daha seyrek gelmesi.

## Ege nasıl dener

1. `kahire` dalında Unity'de Play (Ayarlar'da gezegen 96).
2. Gezegeni çevirmek (orta tuş / WASD) ve yakınlaştırmak rahat mı? Arka yüze geçmek oyunu bölüyor mu?
3. "Planet 31/96" sayacı ve ince ızgara gezegenin bitebileceğini hissettiriyor mu?
4. Son deliklerde delik kuralı (hat serbest) anlaşılıyor mu? Karo konamayınca "Skip tile" yeterli mi?
5. Gezegeni bitirmek (×1,5) ulaşılabilir ama zor mu? 60'lık deste uygun mu?
6. Ayarlar'dan 216 ve 384'ü dene: uzun oyunlar nasıl? Kamera büyük gezegende yeterli mi?
7. Görev etiketleri gezegen dönerken düzgün mü (arka yüzde gizleniyor)?

## Bilinen sınırlar

- Organik görünüm (titreme, kıvrım) gezegende yok.
- Kamera sol tuşla çevrilmiyor (sol tık karo koyar); orta tuş ya da tuşlar gerekli.
- Ana menünün arkasındaki örnek koloni her zaman 96 hücrelik gezegende.
- Ayarlar ekranındaki "Changes apply immediately" yazısı gezegen boyu için doğru değil; boy yeni oyunda geçerli olur.
- Play'de denenmedi; EditMode testleri (390/390) ve QA görüntüleri var.

## Testler

EditMode 390/390.
- **Yeni `PlanetTests`:** hücre sayısı, komşuluk ve karşı kenar tablosu, Euler ve köşe dereceleri, başlangıç hücresi, alan, yerel çerçeve, ışınla seçim, delik kuralı, gezegen dolunca oyun sonu ve bonus, ayarlar.
- **Yeni `PlanetViewTests`:** karonun hücre düzlemine oturması, hücreye özel mesh'ler, el, örtüler, kamera, rekor anahtarları, ızgara.
- Kahire düzlemine ve organik titremeye bağlı testler (`CellCoordTests`, `OrganicCairoTests`, `OrganicViewTests`) kaldırıldı; diğerleri gezegene uyarlandı.

QA görüntülerine yeni gezegen genel görünümleri eklendi (`18-gezegen-96`, `18-gezegen-96-yarim`, `18-gezegen-216`).
