# Araştırma — Mars temasız, sembollü soyut bir oyun

Tarih: 2026-11-14 (v2). Ege'nin fikri: Mars teması kalksın, oyun soyut olsun, kenarlar sembollerle sınıflandırılsın. Bu belge karar değildir; karar için hazırlıktır. Tema Ege'nin kararıdır; konsey yalnızca tavsiye yazabilir (Konsey.md bölüm 3).

**v2 değişikliği:** İlk sürüm "görüntü sadeleşsin, tema kalsın" diyordu. Ege temanın kalkmasını istedi; bu sürüm sembol tabanlı soyut oyunlara ve kuralların temasız karşılığına odaklanır.

## 1. Özet

- **Bu fikrin güçlü bir emsali var: Ingenious** (Reiner Knizia, 2004). Altıgen karolar, altı renkli sembol, ve skor **oyuncunun en düşük rengidir.** Bizim "nüfus = dört ihtiyacın en düşüğü" kuralımızın temasız, sembollü hâli birebir bu. 20 yıldır basılıyor ve ödüllü.
- Sembol ve renk birlikte kullanan soyut karo oyunları masa oyununda çok başarılı: Qwirkle (Spiel des Jahres 2011, satıcılara göre 4–5 milyon), Calico, Tantrix, Tsuro.
- Dijitalde soyut oyunlar satabiliyor (Mini Metro 1 milyon+, shapez serisi yüz binler), ama **Steam'de doğrudan sembollü soyut bir Dorfromantik benzeri bulamadım.** Bu hem boşluk (rakip yok) hem risk (kanıtlanmış pazar yok).
- **En büyük risk mağaza tarafı:** "saf bulmaca" oyunlar Steam'de 15 doların üstünde zor satıyor ve soyut bir oyun "fazla basit" görünebilir. Tema yerine çekici olacak şey sembollerin ve renk paletinin estetiği olmak zorunda.
- **Kural kodu değişmez.** Değişen görünüm, adlar ve belgeler olur. M0'ın görünüm işinin (Parça 5) bir kısmı yeniden yapılır.

**Önerim:** Fikir uygulanabilir ve Ingenious emsali onu güçlendiriyor. Gidilecekse **sembol + renk birlikte** (yalnızca sembol değil) ve **Parça 7'den önce** karar verilmeli; çünkü Parça 7'den itibaren yazılacak her belge ve arayüz metni tema adlarını kullanacak.

## 2. Sektördeki örnekler

### Masa oyunları (en yakın emsaller)

| Oyun | Ne yapıyor | Bize benzeyen yanı | Başarı |
|---|---|---|---|
| **Ingenious** (Knizia, Kosmos 2004) | Çift altıgen karolar; altı renkli sembol (yıldızlar, daire, halka, altıgen). Aynı sembolün çizgileri puan verir | **Skor en düşük renktir**: oyuncu bütün renkleri dengelemek zorunda. Bizim nüfus kuralımızla aynı fikir | Japonya Masa Oyunu Ödülü 2004, Uluslararası Oyuncu Ödülleri adayı; birçok dilde basılıyor |
| **Qwirkle** (MindWare) | 6 şekil × 6 renk = 36 karo. Sıra ya aynı şekil ya aynı renk olmalı | Her karoda iki bağımsız işaret (şekil ve renk); renk körü bir oyuncu da şekilden oynayabilir | Spiel des Jahres 2011, Mensa Select; satıcılara göre 4–5 milyon kopya (bağımsız doğrulama yok) |
| **Calico** (Kevin Russ, 2020) | 6 renk × 6 desen; hedefler renkle *ya da* desenle tutturulur | İki eksenli eşleştirme; bir karo iki ayrı amaca hizmet eder | Çok iyi eleştiriler. Teması (kedi, yorgan) ince bir kaplama; mekanik tamamen soyut |
| **Tantrix** (McManaway, 1988–91) | Altıgen karolarda renkli çizgiler; çizgiler kenarda eşleşir | Altıgen, kenar eşleşmesi, hat (bizim bant hattına çok benziyor) | 30'dan fazla ülkede satıldı; bulmaca ve turnuva sürümleri var |
| **Tsuro** | Karolarda yollar; yazısız, soyut desenler | Yazısız kural, karo yerleştirerek hat kurmak | Uzun süredir basılıyor; Calliope Games'in temel ürünü |

### Dijital oyunlar

| Oyun | Ne yapıyor | Not |
|---|---|---|
| **Mini Metro** | Şematik, soyut metro haritası | 1 milyon+ satış, BAFTA ve GDC "en iyi ilk oyun" adayı. Görüntü soyut ama "metro" fikri hemen anlaşılıyor |
| **shapez / shapez 2** | Geometrik şekil ve renk işleyen fabrika | shapez 2 erken erişimde 650–700 bin satış (yayıncı ve basın); ilk oyun 850 bin civarı. Mekanik soyut şekil ve renk, ortam "uzay" |
| **Hexcells** | Saf soyut altıgen mantık bulmacası | Serinin her oyunu yüz binler civarı (tahmin); fiyatı düşük |
| **∞ Loop** | Döndürülen karolardaki çizgileri birleştirmek | Mobilde "rahatlatıcı bulmaca" olarak tanınıyor; tamamen soyut |
| **Hexa Sort** (mobil) | Renkli altıgen yığınları sıralamak | Bir tahmine göre 36 milyon indirme. Ücretsiz mobil pazarı; bizim pazarımız değil ama soyut altıgenin geniş kitleye ulaşabildiğini gösteriyor |
| **Monument Valley** | Soyut, minimal mimari | Yapımcıya göre kalabalık mağazada "çekim noktası" görselin kendisiydi: her kare sanat eseri gibi görünsün diye tasarlandı |
| **Tile Town, Teku** | Dorfromantik benzeri, temalı küçük oyunlar | Tile Town bir tahmine göre birkaç bin kopya. Türün kalabalık olduğunu ve öne çıkmanın zorlaştığını gösteriyor |

**Boşluk:** Steam'de sembollü, soyut, Dorfromantik benzeri (altıgen, kenar eşleştirmeli, sonsuz harita) bir oyun bulamadım. En yakınları ya temalı (Dorfromantik, Tile Town), ya da kısa bulmaca seviyeli (Hexcells, ∞ Loop).

## 3. Pazar ve mağaza

- **Fiyat tavanı.** GameDiscoverCo'dan Simon Carless'e göre "saf" bulmaca oyunları Steam'de 15 doların üstünde nadiren satıyor. Soyut bir karo oyunu bu kategoriye yakın görünür.
- **"Fazla basit görünmek"** GameDiscoverCo'nun beş ölümcül günahından biri. Soyut bir oyunda ekran görüntüsü tek başına çekici olmalı. Mini Metro ve Monument Valley bunu sanat yönetimiyle çözdü.
- **Öne çıkma.** Temalı rakipler arasında soyut bir oyun kendiliğinden farklı görünür; bu bir avantaj olabilir. Ama oyuncunun ne yaptığını tek bakışta anlaması gerekir.
- **Uyarı:** Satış rakamlarının çoğu tahmin ya da yayıncı açıklaması; kesin veri değil.

## 4. Tasarım: semboller nasıl olmalı

- **Sembol + renk birlikte.** Ingenious, Qwirkle ve Calico'nun hepsi iki kanal kullanıyor. Xbox erişilebilirlik yönergeleri de önemli bilginin en az iki kanalla verilmesini istiyor. Yalnızca sembol de, yalnızca renk de tek kanaldır; ikisi birlikte renk körü oyuncuyu ve küçük ekranı korur.
- **Sayı değil ayırt edilebilirlik önemli.** Görsel arama araştırmalarında belirli bir "kaç şekil ayırt edilir" sınırı yok; hızı belirleyen, şekillerin birbirinden ne kadar farklı olduğu. Birbirine benzeyen şekiller (ör. iki farklı yıldız) yavaş, tek tek aramaya zorlar.
- **Bizim yedi tipimiz için:** dört ihtiyaç sembolü birbirinden en uzak siluetlerle seçilmeli (ör. daire, üçgen, kare, artı). Çarpan ve hat farklı bir sınıfa ait olduğu için farklı görünmeli. Nötr kenar boş kalabilir.
- **Küçük boyutta test.** Uzaklaştırılmış kamerada bir dilim birkaç düzine piksel. Semboller bu boyutta ve renk körlüğü simülatöründe (Chrome DevTools) denenmeli.

## 5. Kuralların temasız karşılığı

Kural kodu temaya bağlı değil; değişen yalnızca adlar ve görünüm. Örnek bir eşleme (adlar ve semboller öneridir):

| Şimdiki | Temasız karşılığı (öneri) | Sembol örneği |
|---|---|---|
| Barınma, Gıda, Oksijen, Su (dört ihtiyaç) | Dört **sembol** | ● ▲ ■ ✚ |
| Elektrik (çarpan) | **Işıltı**: başka bir ışıltı kenarıyla eşleşince etkinleşir; etkin kenarı taşıyan karoya değen her grubun tamamı ×2 üretir | ✦ (konsey: ✚ ile karışır; zikzak önerildi) |
| Yürüyen bant (hat) | **Hat**: ray gibi; karşısına yalnızca hat gelir | dolu şerit |
| Regolit (nötr) | **Boş** kenar | sembolsüz |
| İniş modülü | **Merkez karo** | altı boş kenar + çerçeve |
| Nüfus = en düşük ihtiyaç | **Skor = en düşük sembol** (Ingenious kuralı) | — |

**Etkileri:**
- **Öğretmek zorlaşır.** "Koloni en az olan kaynak kadar büyür" temayla kendiliğinden anlaşılıyordu. Temasız hâlde "skorun en zayıf sembolün" olduğunu arayüz göstermeli: dört çubuk ve en kısası vurgulu. Ingenious'un skor tahtası tam olarak bunu yapıyor.
- **Görevler değişmez:** büyütme, kapatma (bayrak), hat ve çarpan görevleri zaten soyut.
- **Cozy tonu korumak:** tema yerine ton; renk paleti, yumuşak animasyon ve ses taşır (Mini Metro, Islanders).

## 6. Projeye maliyeti

| Ne | Etki |
|---|---|
| `Core` kural kodu | Değişmez. İsterse `EdgeType` adları değişir (`Habitat` → `Circle` gibi); testler yeniden adlandırılır. Mantık aynı |
| Görünüm (`TileMeshBuilder`, `PrimitiveShapes`, `TilePalette`) | Kubbe, sera, kule, havuz, panel ve kaya yerine sembol çizimi. Parça 5'in görünüm işinin büyük kısmı yeniden yapılır. Prizma, dilim, bant şeridi ve köşe rengi shader'ı aynen kalır |
| Belgeler | GDD (özet, kenar tablosu, nüfus), Backlog M0-4, Karar-Kaydı ve proje adı güncellenir. Kayıtta "Ege'nin kararı" olan şekiller satırı Ege'nin yeni kararıyla değişir |
| Proje adı | "MarsRomantik" temaya bağlı. Unity proje ve klasör adı kalabilir; oyunun görünen adı ayrı bir karar |
| Zamanlama | En ucuz zaman şimdi, Parça 7'den önce. Parça 7–10'un belgeleri, testleri ve arayüz metinleri tema adlarını kullanmaya başlayacak |

**Önerilen yol:** Ege karar verirse, araya küçük bir **"Parça 6b — Sembol görünümü"** girer: GDD ve Backlog güncellenir, dilim şekilleri sembollerle değiştirilir, konsey incelemesi ve QA yapılır, sonra Parça 7'ye geçilir.

## 7. Ege'nin vermesi gereken kararlar

1. **Tema kalkıyor mu?** Evet ise oyunun görünen adı ne olacak?
2. **Sembol + renk mi, yalnızca sembol mü?** Önerim: ikisi birlikte.
3. **Semboller nasıl çizilsin?** Dilim üstünde düz (basılı gibi) mi, hafif kabartma mı?
4. **Kod adları da değişsin mi?** (`Habitat` → `Circle` gibi.) Önerim: evet. Kodla oyun arasında iki ayrı dil olmasın.
5. **Ne zaman?** Önerim: Parça 7'den önce, Parça 6b olarak.

## Kaynaklar

**Masa oyunları**
- [Ingenious — Wikipedia](https://www.wikipedia.org/wiki/Einfach_Genial)
- [Ingenious incelemesi — The Fandomentals](https://thefandomentals.com/ingenious-board-game-review)
- [Qwirkle — Wikipedia](https://en.wikipedia.com/wiki/Qwirkle)
- [Qwirkle — Flying Pig Toys (satış iddiası)](https://flyingpigtoys.com/products/qwirkle)
- [Calico — Wikipedia](https://en.wikipedia.org/wiki/Calico_(board_game))
- [Calico incelemesi — Meeple Mountain](https://www.meeplemountain.com/reviews/calico-review-this-kitty-really-purrs/)
- [Tantrix — Wikipedia](https://en.wikipedia.org/wiki/Tantrix)
- [Tantrix tarihi](https://tantrix.com/english/TantrixHistory.html)
- [Tantrix'in mucidi — Christchurch City Libraries](https://christchurchcitylibraries.com/Entertainment/People/M/McManawayMike/)
- [Tsuro — Wikipedia](https://www.wikipedia.org/wiki/Tsuro)

**Dijital oyunlar ve pazar**
- [Mini Metro bir milyonu geçti — Game Developer](https://www.gamedeveloper.com/console/-i-mini-metro-i-surpasses-1-million-sold)
- [Mini Metro'nun hikâyesi — MCV/DEVELOP](https://www.mcvuk.com/business-news/going-underground-the-story-of-dinosaur-polo-clubs-mini-metro/)
- [Mini Metro basın kiti](https://dinopoloclub.com/press/index.php)
- [shapez 2 ilk hafta sonu 150 bin — Game Developer](https://gamedeveloper.com/press-release/-shapez-2-sells-150-000-copies-during-launch-weekend)
- [shapez 2 bir ayda 250 bin — GameDiscoverCo](https://newsletter.gamediscover.co/p/how-shapez-2-surged-to-250k-copies)
- [shapez 2 1.0 ve 700 bin erken erişim satışı — CogConnected](https://cogconnected.com/?p=384976)
- [Hexcells Infinite satış tahmini](https://gamerevenuedata.pages.dev/games/hexcells-infinite)
- [SteamSpy — Matthew Brown](https://steamspy.com/dev/Matthew+Brown)
- [∞ Loop — MobyGames](https://www.mobygames.com/game/79924/infinity-loop/)
- [Hexa Sort indirme tahmini — AppGoblin](https://appgoblin.info/apps/com.gamebrain.hexasort)
- [Monument Valley 10 yaşında — The Ringer](https://www.theringer.com/video-games/2024/4/3/24119719/monument-valley-10-year-anniversary-ustwo-mobile-gaming-apple-ios)
- [Monument Valley 10 yaşında — Wallpaper](https://www.wallpaper.com/tech/monument-valley-at-10-the-story-of-the-most-meticulous-puzzle-game-ever-created)
- [Tile Town — Steam](https://store.steampowered.com/app/2164780/Tile_Town)
- [Tile Town satış tahmini — SteamData.AI](https://steamdata.ai/game/2164780)
- [Teku — Steam](https://store.steampowered.com/app/2660750/Teku/)
- [Dorfromantik satış tahmini — raijin.gg](https://raijin.gg/app/1455840/Dorfromantik)
- [Islanders: Console Edition — Coatsink](https://coatsink.com/games/islanders-console-edition)
- [The Five Deadly Sins Of Game Attractiveness — GameDiscoverCo](https://newsletter.gamediscover.co/p/the-five-deadly-sins-of-game-attractiveness)

**Tasarım ve erişilebilirlik**
- [Theme vs Mechanics: The False Dichotomy — League of Gamemakers](https://www.leagueofgamemakers.com/theme-vs-mechanics-the-false-dichotomy/)
- [The Incan Gold Experiment Part 2 — GameTek](https://gametek.substack.com/p/the-incan-gold-experiment-part-2)
- [Xbox Accessibility Guideline 103](https://devdocs.xbox.com/gaming/accessibility/xbox-accessibility-guidelines/103)
- [Colorblind friendly game design — Bugnet](https://bugnet.io/blog/colorblind-friendly-game-design)
- [Görsel aramada ayırt edilebilirlik — Scientific Reports 2021](https://link.springer.com/10.1038/s41598-021-85605-8)
- [Şekil benzerliği ve arama hızı — PMC 2020](https://pmc.ncbi.nlm.nih.gov/articles/PMC7405702)
- [Treisman ve Souther 1985](https://moodle2.units.it/pluginfile.php/379169/mod_resource/content/0/TreismanSouther1985.pdf)
