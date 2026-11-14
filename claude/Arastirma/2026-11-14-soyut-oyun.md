# Araştırma — Oyun tamamen soyut mu olsun?

Tarih: 2026-11-14. Ege'nin sorusu: "Oyunu tamamen soyut yapsak mı?" Bu bir karar değil, karar için hazırlık. Tema ve görsel yön Ege'nin kararıdır (Konsey.md bölüm 3).

## 1. "Soyut" iki ayrı şey olabilir

| Seçenek | Ne değişir | Örnek |
|---|---|---|
| **A. Görsel soyutlama** | Mars teması kalır (adlar, iniş modülü, nüfus). Karo üstündeki kubbe, sera, kule gibi şekiller yerine sade, simge gibi geometrik işaretler gelir. | Mini Metro: görüntü tamamen soyut, ama tema (metro) açık |
| **B. Tema soyutlama** | Mars ve koloni kalkar. Kenarlar renk ya da şekil adıyla anılır; "nüfus" yerine yalnızca skor vardır. | Hexcells, Tetris |
| **C. Bugünkü hâl** | Tema ve temsili küçük şekiller birlikte | Dorfromantik, Islanders |

## 2. Dışarıdan bulgular

- **Soyut görüntü, açık tema iyi satabiliyor.** Mini Metro soyut, şematik bir görselle bir milyonun üstünde sattı ve BAFTA ile GDC'de "en iyi ilk oyun" adayı oldu. Ama oyuncu ne yaptığını hemen anlıyor: metro hattı çiziyor.
- **Temasız saf bulmaca daha dar bir pazarda kalıyor.** GameDiscoverCo'dan Simon Carless'e göre "saf" bulmaca oyunları Steam'de 15 doların üstünde nadiren satıyor. Hexcells serisi düşük fiyatla birkaç yüz bin kopya civarında (tahmin; resmi rakam yok).
- **Tür örnekleri temalı ve sade.** Dorfromantik (tahminler 0,5–2 milyon kopya) ve Islanders (yayıncıya göre 1 milyonun üstü) temsili ama sade bir görselle başardı. İkisinde de oyuncu bir köy ya da ada kurduğunu görüyor.
- **Tema kuralı öğretiyor.** Masa oyunu yazılarında ortak görüş şu: tema, soyut kuralları anlamlandırır ve kurallar karmaşıklaştıkça daha önemli hâle gelir. Gayriresmi bir deneyde de temayla iç içe kurallar daha kolay öğrenildi. Kanıtlar zayıf: blog ve tasarım yazıları; kontrollü bir çalışma yok.
- **Mağazada öne çıkmak.** GameDiscoverCo'nun "beş ölümcül günah" listesinde "fazla basit görünmek" ve "türde öne çıkacak bir şeyin olmaması" var. Kalabalık bir türde özgün bir ortam, öne çıkmanın yollarından biri.
- **Yalnızca renkle bilgi vermek erişilebilirlik sorunu.** Xbox erişilebilirlik yönergeleri ve WCAG 1.4.1, önemli bilgiyi yalnızca renkle vermemeyi ister; ikinci bir kanal (şekil, simge, desen) önerir. Bu kanal renk körü modunun arkasına saklanmamalı, varsayılan olarak açık olmalı.

## 3. Bu projeye etkisi

**Çekirdek kurallar temaya bağlı değil.** `Core`'da tema yalnızca adlarda var (`Habitat`, `Food`, `LandingTile`). Kurallar kenar düzeyinde ve zaten soyut. Hangi seçenek seçilirse seçilsin, Parça 7–18'in kural kodu değişmez. Değişen yalnızca görünüm (`TileMeshBuilder`, `PrimitiveShapes`, `TilePalette`), metinler ve arayüz olur.

**Bugünkü şekiller bir erişilebilirlik işi de görüyor.** Yedi kenar tipinin ayırt edilmesi şu an iki kanala dayanıyor: renk ve dilimin üstündeki şekil. B seçeneğinde şekiller kalkarsa her tipe yine de renkten ayrı bir işaret (desen ya da simge) gerekir. Yani tamamen "düz renk" bir karo, renk körü oyuncular için sorun olur. Yedi tip, birbirine yakın renkler (Oksijen camgöbeği, Su mavi) ve küçük dilimler bu riski büyütüyor.

**B seçeneği bazı kuralları zorlaştırır.**
- "Nüfus = dört ihtiyacın en düşüğü" temayla kendiliğinden anlaşılıyor: koloni, en az olan kaynak kadar büyür. Temasız hâli "skor = dört rengin en düşüğü" olur ve ayrıca öğretilmesi gerekir.
- Elektriğin "değdiği grubu iki katına çıkarması" ve bandın "ray gibi hat olması" da temayla akılda kalıyor.

**Maliyet.** Şekiller Parça 5'te yazıldı ve çalışıyor. Onları kaldırmak kod kazandırmaz; A ya da B, görünüm katmanında yeniden çalışma demek. Bu iş en erken M2'den sonra (arayüz parçaları) ya da ayrı bir görsel parçada yapılabilir.

**Acele yok.** Görsel karar Parça 7–14'ü engellemiyor. Oyun M1–M2'de oynanabilir hâle geldiğinde, gerçek oyun ekranına bakarak karar vermek daha sağlıklı olur.

## 4. Öneri

**B'yi (tema soyutlama) önermiyorum. A'ya doğru bir sadeleşmeyi öneriyorum, ama şimdi değil.**

1. **Mars teması kalsın.** Kuralları öğretiyor, nüfus mantığını kendiliğinden açıklıyor ve mağazada türün içinde ayırt edici bir ortam sağlıyor.
2. **Görsel sadeleşme sonraya kalsın.** İstenirse şekiller daha simge gibi, düz ve sade hâle getirilebilir (Mini Metro yolu). Ama her tipin renkten bağımsız, ayırt edilebilir bir işareti olmalı.
3. **Kararın zamanı:** M2 sonu (Parça 15), oyun ekranı dolmuşken. O zamana kadar şekiller olduğu gibi kalır.
4. **Her durumda yapılacak:** Parça 15 civarında renk körlüğü simülatörüyle (ör. Chrome DevTools) karo okunabilirliği denetlensin.

Konsey isterse bu soruyu "doküman incelemesi" ya da "tam oturum" olarak tartışabilir. Ancak tema değişikliği Ege'nin yetkisinde olduğu için konsey yalnızca tavsiye yazar.

## Kaynaklar

- [Mini Metro bir milyonu geçti — Game Developer](https://www.gamedeveloper.com/console/-i-mini-metro-i-surpasses-1-million-sold)
- [Mini Metro'nun hikâyesi — MCV/DEVELOP](https://www.mcvuk.com/business-news/going-underground-the-story-of-dinosaur-polo-clubs-mini-metro/)
- [Mini Metro basın kiti](https://dinopoloclub.com/press/index.php)
- [The Five Deadly Sins Of Game Attractiveness — GameDiscoverCo](https://newsletter.gamediscover.co/p/the-five-deadly-sins-of-game-attractiveness)
- [Strange Horticulture'ın Steam başarısı — GameDiscoverCo](https://newsletter.gamediscover.co/p/deep-dive-inside-strange-horticultures)
- [Hexcells Infinite satış tahmini](https://gamerevenuedata.pages.dev/games/hexcells-infinite)
- [SteamSpy — Matthew Brown](https://steamspy.com/dev/Matthew+Brown)
- [Dorfromantik satış tahmini — raijin.gg](https://raijin.gg/app/1455840/Dorfromantik)
- [Dorfromantik satış tahmini — Steam Page Analyzer](https://www.steampageanalyzer.com/games/1455840)
- [Islanders: Console Edition — Coatsink](https://coatsink.com/games/islanders-console-edition)
- [Theme vs Mechanics: The False Dichotomy — League of Gamemakers](https://www.leagueofgamemakers.com/theme-vs-mechanics-the-false-dichotomy/)
- [The Incan Gold Experiment Part 2 — GameTek](https://gametek.substack.com/p/the-incan-gold-experiment-part-2)
- [Meaningful Play 2014 bildirisi](https://meaningfulplay.msu.edu/proceedings2014/mp2014_submission_20.pdf)
- [Xbox Accessibility Guideline 103](https://devdocs.xbox.com/gaming/accessibility/xbox-accessibility-guidelines/103)
- [Color Alone Information](https://designsystemproblems.pages.dev/accessibility-compliance/color-alone-information)
- [Colorblind friendly game design — Bugnet](https://bugnet.io/blog/colorblind-friendly-game-design)
