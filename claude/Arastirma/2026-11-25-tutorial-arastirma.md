# Tutorial araştırması: neden karışık geliyor, ne yapabiliriz (2026-11-25)

Ege: "tutorial insanlara çok karışık geliyor … Dorfromantik'in tutorial sekansını araştır."

## 1. Dorfromantik ne yapıyor

Kaynaklar (oyuncu rehberleri, incelemeler) tutorial'ın adım adım akışını ayrıntılı anlatmıyor; aşağıdakiler kaynaklarda
geçenler ve oyunun bilinen tasarımından çıkarımlar. Kesin sıra için oyunu oynayıp kaydetmek gerekir.

- **Tutorial kısa ve hafif:** ayrı, kurgulu bir sahne yerine oyunun kendisi oynanır; kurallar az ("birkaç kural" deniyor).
  Temel öğretilen: karoyu koy, döndür, kenarları eşleştir (eşleşen kenar daha çok puan ve görevlere katkı).
- **Geri bildirim öğretir:** karo imlecin altındayken her kenar renklenir (beyaz = uyuyor, pembe = uymuyor). Oyuncu
  kuralı yazıdan değil, karoyu gezdirirken görerek öğrenir.
- **Görevler oyunun içinde, haritada:** görev, karo üstünde sayılı bir işaret olarak çıkar; üzerine gelince eksik kalan
  karolar vurgulanır. Görev bitince +5 karo; görevi kaçırmanın cezası yok.
- **İleri kurallar sonradan, oyunun içinde:** özel karolar ve görev türleri (bayrak, kapatma) ilerledikçe ve açılan
  içerikle gelir; tutorial'ın kendisi küçük bir ödülle (özel karo) biter.
- **Zayıf nokta görevler:** bir inceleyen tutorial'ın temelleri iyi anlattığını ama görev sistemini anlamak için geri
  dönmek zorunda kaldığını yazıyor. Erken Erişim incelemesi de görev işaretlerini ve arayüzü en zayıf yer buluyor,
  ipucu kutusu (tooltip) istiyor. Görev türlerinin farkı (tam sayı / en az / kapat) rehberlerin en çok açıkladığı konu.

## 2. Genel bulgular (onboarding araştırmaları)

- **Yeri gelince öğret:** oyuncu bir özelliği ilk kez kullandığı anda çıkan ipucu en iyi kalıcılığı verir (Roblox
  tasarım rehberi). Baştan bir ders listesi değil, olay olunca tek cümle.
- **Bir seferde bir kavram, tekrar ve kademeli zorluk:** aynı anda çok kavram verilince akılda kalmıyor.
- **Yazı az, gösterme çok:** metin ağırlıklı tutorial'lar okunmuyor; oyuncu kurcalayarak öğreniyor (Baba Is You
  karşılaştırması, ThinkyCon 2025: açılır tutorial / mekanik gösterme / kurcalamaya teşvik).
- **Hız iki yönde de bozar:** çok hızlı da çok yavaş da kaybettirir; temel fiil çabuk geçilip oyuncu asıl hedefe
  (bizde: gezegeni kaplamak) hemen bağlanmalı.

## 3. Bizim tutorial'da karışıklık kaynakları (kendi gözden geçirmem)

1. **Çok kavram, kısa sürede:** 9 adımda yerleştir, renk eşle, döndür, gezegeni çevir, kusursuz delik, Line, görev.
   Yaklaşık 3 dakikada 7 kavram. Dorfromantik'in ilk oyunu bunların yarısıyla başlıyor.
2. **Sihirli sahne:** her adımda oyun, oyuncunun yanına kendiliğinden karo koyuyor (mavi karo, sarı karo, beş komşusu
   dolu delik, Line ucu). Oyuncu "bu karolar nereden geldi, ben mi koydum?" diye şaşırıyor; harita kendi eseri gibi
   hissettirmiyor.
3. **Kamera kendi kendine dönüyor:** her adımda odağa uçuş + halka + ok + kart animasyonu; oyuncunun dikkati bölünüyor.
4. **İki ayrı gezegen:** tutorial 96 hücrelik gezegende, sonra oyun 24 hücrelikte başlıyor. Öğrendiği yer kayboluyor.
5. **Yazı yükü:** her kartta iki satır İngilizce, ilerleme noktaları, Skip, büyük düğmeler; okumayan oyuncu kayboluyor.
6. **Görev en zor kavram ve en sonda:** görev sembolü zaten anlaşılmıyor (Ege'nin notu); tutorial onu en yorgun anda
   anlatıyor.
7. **Line'ı erken öğretiyor:** Globle 1'de Line yok; tutorial'da öğrenilip ilk oyunda hiç görülmüyor.

## 4. Öneri: "tutorial = ilk oyun" (Dorfromantik yaklaşımı)

Ayrı bir kurgulu tutorial yerine, Globle 1'in (24 hücre, Line yok) ilk oyunu tutorial olur. Sahne kurulmaz, kamera
oyuncuya bırakılır; dersler olay olunca çıkar ve her biri tek kısa satır + fare/tuş çizimi.

| Ne zaman | Ders (tek satır) | Nasıl gösterilir |
|---|---|---|
| Oyun başı | "Click to place your tile" | Fare çizimi, sol tık; ışıldayan yerler |
| İlk karo konunca | "Same colors touching score more" | Karoyu gezdirirken kenarlarda ✓ / ✗ işareti (yeni) |
| İlk uymayan konumda | "Right click or Q / E to rotate" | Fare çizimi, sağ tık |
| 3–4. karoda, karo gezegenin arkasına taşınca | "Drag or W A S D to turn the planet" | Fare çizimi, sürükleme |
| Kusursuz olabilecek bir delik ilk çıkınca | "Fill a hole on all 5 sides: +1 tile" | Delikte halka |
| İlk görevli karo gelince | Görev rozeti + "Grow this patch to 5" | Rozet büyür, ilerleme halkası (görev sembolü yenilenince) |
| İlk kusursuz / ilk görev bitince | "+1 tile!" / "+6 tiles!" | Mevcut kutlamalar |
| Desteden 8 karo kalınca | "Perfect fits and quests give tiles" | Mevcut ipucu |
| Globle 2'de ilk Line karosu gelince | "Lines must connect to Lines" | Line ucunda halka |

- Desteyi hafifçe kurgula: ilk 5–6 karo kolay ve öğretici (tek renk, iki renk, döndürünce uyan), ilk görev ~6. karoda.
  Bu, haritaya sihirli karo koymadan aynı dersleri doğal olarak çıkarır.
- Her ders bir kez; oyuncu zaten yaptıysa hiç çıkmaz (ör. kendi döndürdüyse döndürme dersi atlanır). Mevcut
  `HintCoach` altyapısı bunun temeli; tutorial onunla birleşir.
- Büyük "Start" ve ilerleme noktaları kalkar; yalnızca küçük, alt ortada tek satır. "Skip tutorial" yerine ayarlarda
  "Tips: On/Off".
- Görev sembolünün yenilenmesi (Ege'nin notu) bu işle birlikte yapılmalı: görev en çok karışan kavram.

**Kazanç:** kavramlar oyuncunun kendi haritasında, ihtiyaç anında; ilk oyunda yalnız 4–5 kavram; Line ikinci gezegene
kalır; tutorial ile oyun arasında geçiş yok. **Risk:** kurgu azaldığı için bazı dersler geç ya da hiç çıkmayabilir
(ör. kusursuz delik oluşmazsa); deste kurgusu ve "X hamle olduysa göster" yedekleriyle çözülür.

## 5. Daha küçük alternatif (mevcut tutorial'ı sadeleştir)

Mevcut yapı kalır ama: Line adımı çıkar (Globle 2'de ilk Line'da tek ipucu), tutorial Globle 1'de oynanır, sahne
karoları kalkar (deste kurgusu kullanılır), kamera otomatik uçuşu kalkar (yalnız ok), kart tek satır. Daha az iş, ama
"ayrı ders" hissi kalır.

## 6. Doğrulama

Kim test ederse: 3–5 kişi, ilk kez oynayan, hiç açıklama yapmadan izle; nerede durduklarını ve ne sorduklarını not et.
Ölçüt: ilk 2 dakikada karo koyup döndürebiliyor mu, ilk görevi kendisi bitirebiliyor mu, Globle 1'i bitiren oranı.

## Kaynaklar

- [progameguides: Dorfromantik Tips & Tricks for Beginners](https://progameguides.com/dorfromantik/dorfromantik-tips-tricks-for-beginners/)
- [GameGrin: Dorfromantik Preview](https://gamegrin.com/previews/dorfromantik-preview)
- [Turn Based Lovers: Dorfromantik early review](https://turnbasedlovers.com/review/dorfromantik-early-review-now-relax/)
- [Steam guide: Beginners Guide: Quests, Rewards, Tile Placement](https://steamcommunity.com/sharedfiles/filedetails/?id=2440566562)
- [GamePretty: Dorfromantik Beginners Guide](https://gamepretty.com/dorfromantik-beginners-guide-quests-rewards-tile-placement/)
- [itemlevel: Dorfromantik all about quests](https://itemlevel.net/dorfromantik-all-about-quests-guide/)
- [PC Gamer: Relax, mostly, with this lovely and peaceful landscape strategy game](https://www.pcgamer.com/relax-mostly-with-this-lovely-and-peaceful-landscape-strategy-game)
- [ThinkyCon 2025: Playful puzzle mechanics (Baba Is You onboarding)](https://thinkygames.com/events/thinkycon/2025/talks/playful-puzzle-mechanics/)
- [Roblox: Onboarding techniques](https://create.roblox.com/docs/production/game-design/onboarding-techniques)
- [Game Developer: How onboarding should be applied to tutorials](https://gamedeveloper.com/design/how-onboarding-should-be-applied-to-tutorials)
- [Mighty Bear Games: Learning to Teach](https://medium.com/mighty-bear-games/learning-to-teach-a-step-by-step-guide-to-making-an-in-game-tutorial-d58b0c98288a)
