# Dorfromantik Kural Analizi ve MarsRomantik Uyarlaması (v2)

Tarih: 2026-11-13. Bu doküman Dorfromantik'in kurallarını kaynaklardan madde madde çıkarır ve her kuralın MarsRomantik'teki karşılığını gösterir. Kural kaynağı yine `claude/GDD.md`'dir; bu doküman GDD'deki kuralların **nereden geldiğini** ve Dorfromantik'ten **nerede ayrıldığımızı** kaydeder.

**v2 değişikliği:** Ege'nin kararlarıyla eşleme değişti: ray → yürüyen bant, nehrin karşılığı yok, Su ve Elektrik köy, tarla ve orman gibi davranan elementler. İlgili satırlar güncellendi.

Durum etiketleri: **Aynen** (olduğu gibi alındı), **Uyarlandı** (temaya göre değiştirildi), **Sapma** (bilerek farklı), **Yok** (ilk sürümde alınmadı).

Kaynak güvenilirliği: Dorfromantik'in resmî kural kitabı yok. Aşağıdaki bilgiler topluluk wiki'si, Wikipedia, Steam rehberleri ve geliştirici röportajlarından derlendi. Kaynakların çeliştiği yerler ayrıca belirtildi.

## 1. Arazi eşlemesi

| Dorfromantik | Davranışı | MarsRomantik | 
|---|---|---|
| Çayır (grass) | Nötr, "boş" kenar | **Regolit** |
| Köy (evler) | Alan; serbestçe yerleşir | **Barınma** |
| Tarla | Alan; serbestçe yerleşir | **Gıda** |
| Orman (ağaçlar) | Alan; serbestçe yerleşir | **Oksijen** |
| Nehir ve göl | Hat (nehir) ve esnek su (göl) | Karşılığı yok |
| Tren rayı | Hat | **Yürüyen bant** |
| — | — | **Su** ve **Elektrik**: doğrudan karşılıkları yok; köy, tarla ve orman gibi davranırlar |

Dorfromantik'te altı arazi tipi vardır ve her kenar bir tipe atanır; bir karoda bir ile altı arası tip bulunabilir. MarsRomantik yedi kenar tipi kullanır: beş element, yürüyen bant ve Regolit. Dorfromantik'te iki hat tipi (nehir, ray) varken bizde tek hat tipi vardır.

## 2. Kurulum ve tur yapısı

| # | Dorfromantik kuralı | MarsRomantik | Durum |
|---|---|---|---|
| 2.1 | Oyun, altı kenarı da çayır olan yerleştirilmiş bir karoyla başlar | Başlangıç karosu (iniş modülü) altı kenarı Regolit | Aynen |
| 2.2 | Başlangıç destesi 40 karo (bazı kaynaklar 30 ya da 41 der) | 40 karo | Aynen |
| 2.3 | Yalnızca destenin en üstündeki karo oynanır | Karolar tek tek çekilir | Aynen |
| 2.4 | Oyuncu en üstteki üç karoyu görür (eldeki ve sonraki iki) | Eldeki karo ve sonraki iki karo görünür | Aynen |
| 2.5 | Karo yerleştirilmeden önce döndürülebilir | Sağ tık başına saat yönünde 60°; sol tık yerleştirir | Aynen |
| 2.6 | Karo, en az bir mevcut karoya değen her yere konabilir | Aynı | Aynen |
| 2.7 | Yerleştirilen karo taşınamaz, ama oyuncu hamlesini geri alabilir | Yalnızca son eylem geri alınabilir (tek adım) | Aynen |
| 2.8 | Deste bitince oyun biter | Aynı | Aynen |
| 2.9 | Karo atma, pas geçme, bekletme yoktur | Eldeki karo atılamaz ama destenin altına gönderilebilir: 5 ücretsiz hak, sonra kullanım başına desteden 1 karo | **Sapma** (Ege kararı) |
| 2.10 | Süre sınırı yoktur; geliştiriciler zamanlayıcı gibi baskı unsurlarını bilerek çıkarmıştır | Süre bazlı hiçbir öğe yok | Aynen |

## 3. Kenar uyumu ve yerleştirme kısıtları

| # | Dorfromantik kuralı | MarsRomantik | Durum |
|---|---|---|---|
| 3.1 | Aynı tipte karşılıklı kenarlar uyumludur (orman–orman, çayır–çayır vb.) | Aynı tipte kenarlar uyumlu; Regolit–Regolit dahil | Aynen |
| 3.2 | Orman, köy, tarla ve çayır kenarları uyuşmayan kenarların yanına konabilir (ör. tarla evin yanına) | Beş element ve Regolit uyuşmayan kenarların yanına konabilir | Aynen |
| 3.3 | **Nehir ve ray kenarlarının yanına uyuşmayan kenar konamaz.** Hat, karo kenarında aniden bitemez | Bant kenarının karşısına yalnızca bant gelebilir (nehir yok) | Aynen |
| 3.4 | Bu kısıt yüzünden bazı boş hücreler kullanılamaz hale gelir (X işareti) | Bant kısıtı yüzünden bazı hücreler geçersiz olur; arayüz gösterir | Aynen |
| 3.5 | Nehir yalnızca nehir, göl ve su istasyonuna bağlanır | Nehir yok | Yok |
| 3.6 | Ray yalnızca ray ve su istasyonuna bağlanır | Bant yalnızca banta bağlanır | Aynen |
| 3.7 | Göl (su) kenarı esnektir: su, nehir ve çayırla uyumlu sayılır; uyuşmayan yerleşime de izin verir | Karşılığı yok; Su bir element olarak zaten serbest yerleşir | Yok |
| 3.8 | Su tren istasyonu jokerdir: her kenarı her tiple yan yana gelebilir; nehir ile rayı birbirine bağlar | Joker karo ilk sürümde yok (konsey kararı 6–0) | Yok |
| 3.9 | Yel değirmeni joker değildir; tarla karosu gibi davranır | Özel görünümlü karo yok | Yok |

## 4. Kusursuz yerleştirme

| # | Dorfromantik kuralı | MarsRomantik | Durum |
|---|---|---|---|
| 4.1 | Altı kenarı da komşularıyla uyumlu olan karo kusursuzdur | Aynı | Aynen |
| 4.2 | Tek kenar uyuşmazsa kusursuzluk gelmez | Aynı | Aynen |
| 4.3 | Ödül: +60 puan ve desteye +1 karo | Desteye +1 karo (puan yok) | Uyarlandı |
| 4.4 | Ödül, karonun son açık kenarı kapandığında verilir; kusursuz olan çoğu zaman yeni konan değil, komşusudur | Aynı | Aynen |
| 4.5 | Tek hamle birden çok karoyu kusursuz yapabilir (ör. bir deliği doldurmak 7 kusursuz verebilir) | Aynı; her biri ayrı +1 | Aynen |
| 4.6 | Uyumlu kenarlar görsel olarak belirtilir (beyaza döner) | Uyum önizlemesi | Aynen |

## 5. Puanlama

| # | Dorfromantik kuralı | MarsRomantik | Durum |
|---|---|---|---|
| 5.1 | Uyumlu kenar başına 10 puan | Puan yok; uyum grupları birleştirir | **Sapma** (Ege: skor = nüfus) |
| 5.2 | Kusursuz bonus 60 puan | Puan yok | Sapma |
| 5.3 | Görev 100 puan, bayrak 50 puan | Puan yok; yalnızca karo ödülü | Sapma |
| 5.4 | Skor toplam puandır | Skor = nüfus = min(Barınma, Oksijen, Gıda, Su) | Sapma |

## 6. Karo yapısı ve gruplar

| # | Dorfromantik kuralı | MarsRomantik | Durum |
|---|---|---|---|
| 6.1 | Her kenarın tek ve net bir tipi vardır | Aynı | Aynen |
| 6.2 | Uyumlu kenarlarla birbirine bağlanan aynı tipten alanlar tek grup oluşturur | Aynı | Aynen |
| 6.3 | Görevler grubun içindeki **nesneleri** sayar: tek tek ağaçlar, evler, tarlalar. Sayılan karo değil, karodaki nesnedir | Sayılan birim **kenardır**: her element kenarı 1 | Uyarlandı (model olmadığı için) |
| 6.4 | Su ve ray için sayılan birim bağlı **karo** sayısıdır | Bant hattında sayılan birim bağlı karo sayısıdır | Aynen |
| 6.5 | Bir kenardaki nesne sayısı değişir (ev ve tarlada 1–3; ağaçta en az 4 civarı) | Her kenar tam 1 | Uyarlandı |
| 6.6 | Bir karonun bitişik olmayan aynı tipten kenarları, karonun merkezindeki öğe üzerinden bağlı olabilir | Beş elementin hepsinde yalnızca **bitişik** kenarlar blok oluşturur; aralıklı kenarlar ayrı bloktur | **Sapma** (Ege kararı) |
| 6.7 | Nehir ve ray karonun içinden geçer: karşılıklı ya da aralıklı hat kenarları birbirine bağlıdır | Bant karonun içinden geçer: aynı karodaki tüm bant kenarları bağlıdır | Aynen |
| 6.8 | Karo, komşusu olmasa da grubuna nesne katar | Karo, komşusu olmasa da üretir (3 bitişik Gıda kenarı = 3 gıda) | Aynen |

## 7. Karo üretimi

| # | Dorfromantik kuralı | MarsRomantik | Durum |
|---|---|---|---|
| 7.1 | Karolar prosedürel üretilir; sabit bir deste yoktur | Tohumlu prosedürel üretim | Aynen |
| 7.2 | Yaygın karolar: tamamı çayır ve tek element tipli karolar. İki tipli karolar daha seyrek, üç ve üzeri nadirdir | Tip sayısı dağılımı: 0 tip %10, 1 tip %50, 2 tip %27, 3 tip %10, 4 ve üzeri %3 | Uyarlandı |
| 7.3 | Ray kenarları diğer tiplerden belirgin biçimde daha seyrektir | Bant ağırlığı en düşük | Aynen |
| 7.4 | Tek bir su ya da nehir kenarı olan karo yoktur; su en az iki kenar kaplar | Nehir yok; tek kenarlı Su ya da tek bant kenarlı karo olabilir | Sapma (Ege: her diziliş mümkün) |
| 7.5 | Altı farklı tipli karo yoktur | Altısı farklı karo olabilir (çok nadir) | Sapma (Ege kararı) |
| 7.6 | Altı kenarı nehir ya da altı kenarı ray olan karo yoktur | Altı kenarı bant olan karo üretilmez; altı kenarı aynı element olan karo olabilir | Aynen (bant için) |

## 8. Görevler

| # | Dorfromantik kuralı | MarsRomantik | Durum |
|---|---|---|---|
| 8.1 | Görevler desteden çekilen karolara rastgele iliştirilir | Aynı | Aynen |
| 8.2 | "N+" görevi: göreve bağlı grupta en az N nesne olmalı | Büyütme görevi: grup en az N kenar. Bant görevi: hat en az N karo | Aynen |
| 8.3 | Haritada zaten bulunan nesneler, gruba bağlandığında sayılır | Aynı | Aynen |
| 8.4 | "Tam N" görevi: grup tam N olmalı; aşılırsa görev kızarır ve düşer. Cezası yoktur, ödül kaçar | Tam sayı görevi yok | **Sapma** (cozy; konsey kararı 6–0) |
| 8.5 | Orman görevleri her zaman "N+" türündedir | Tüm görevler "N+" türünde | Uyarlandı |
| 8.6 | Görev tamamlanınca 100 puan ve 5 karo (wiki "çoğunlukla dört ya da beş" der) | +5 karo | Aynen |
| 8.7 | Tamamlanan görev bazen bayrak görevine dönüşür: grup, o tipten açık kenar kalmayacak şekilde kapatılmalıdır | Kapatma görevi | Aynen |
| 8.8 | Bayrak ödülü 50 puan ve 5 karo (bir kaynak 4 karo der) | +5 karo | Aynen |
| 8.9 | Bayrağın süresi yoktur; ne zaman kapatılacağına oyuncu karar verir | Aynı | Aynen |
| 8.10 | Aynı grupta birden çok bayrak birikebilir; grup kapanınca hepsi birden ödenir | Aynı | Aynen |
| 8.11 | "N+" hedefi = o tipteki en büyük açık grup + bir taban değer; taban oyun ilerledikçe büyür | Hedef = o tipteki en büyük açık grubun büyüklüğü + taban; taban yerleştirilen karo sayısıyla artar | Aynen |
| 8.12 | Açık görev sayısı arttıkça yeni görev gelme olasılığı düşer; sabit bir üst sınır yoktur | Aynı | Aynen |
| 8.13 | Harita büyüdükçe daha çok görev gelir | Görev olasılığı karo başınadır | Uyarlandı |
| 8.14 | Görev işaretinin üzerine gelince grubun açık kenarları vurgulanır | Aynı | Aynen |
| 8.15 | Görevi tamamlamak zorunlu değildir; görev karosu sıradan karo gibi oynanabilir | Aynı | Aynen |
| 8.16 | Taç görevleri: başlangıçtan uzakta, önceden yerleştirilmiş karolar; uzun vadeli hedef verir, yeni karo ve biyom açar | Karşılığı yok | Yok |

## 9. Deste ekonomisi

| # | Dorfromantik kuralı | MarsRomantik | Durum |
|---|---|---|---|
| 9.1 | Deste yalnızca iki yoldan büyür: kusursuz yerleştirme ve görev/bayrak | Aynı | Aynen |
| 9.2 | Kusursuz olmayan karo hiçbir zaman karo geri getirmez | Aynı | Aynen |
| 9.3 | Dış çeper ve delikler desteyi "yer": kenardaki karo henüz kusursuz olamaz. Derli toplu harita daha az karo harcar | Aynı dinamik geçerli | Aynen |
| 9.4 | Ayakta kalmak için ya hep kusursuz oynamak ya da yaklaşık her 5 hamlede bir görev kapatmak gerekir | Sürdürülebilirlik ölçüsü: kusursuz oranı + 5 × karo başına görev | Aynen |

## 10. Modlar ve ilerleme

| # | Dorfromantik | MarsRomantik | Durum |
|---|---|---|---|
| 10.1 | Klasik mod | Tek mod | Aynen |
| 10.2 | Yaratıcı mod (karo sınırı yok), Hızlı mod (75 karo), Zor mod, Aylık mod, Özel mod | Yok | Yok |
| 10.3 | Özel modda ayarlanabilenler: deste yüksekliği, karo sınırı, görev olasılığı, görev zorluğu, bayrak olasılığı, arazi yoğunluğu | Aynı değerler `GameConfig` içinde ayarlanabilir tutulur | Uyarlandı |
| 10.4 | Meydan okumalar yeni karo, görünüm ve biyom açar | Yok | Yok |

## 11. MarsRomantik'e özgü eklemeler

Dorfromantik'te karşılığı olmayan, bizim eklediğimiz kurallar:

- **Nüfus darboğazı:** skor, dört ihtiyacın en düşüğüdür.
- **Beş element:** Dorfromantik'te üç alan tipi varken bizde aynı kuralla çalışan beş element vardır.
- **Elektrik çarpanı:** Elektrik bir ihtiyaç değildir; değdiği grubu enerjilendirir. Enerjili grup iki kat üretir ve enerji grubun tamamına yayılır; Dorfromantik'te karşılığı yok.

## 12. Sonuçlanan ve bekleyen farklar

**Ege'nin karara bağladıkları (2026-11-13)**

- Nehir ve ray yerine tek hat tipi: yürüyen bant. Ray gibi davranır ve ray gibi kısıtlıdır.
- Su ve Elektrik hat değil, element: Barınma, Gıda ve Oksijen gibi çalışır.
- Buz yatağı şartı kaldırıldı.
- Elektrik çarpan olarak kaldı; bant yalnızca görev verir.

**Hâlâ açık olanlar**

1. **Tam sayı görevleri (8.4).** Dorfromantik'te var; bizde cozy ton için yok.
2. **Joker karo (3.8).** Dorfromantik'te hat kısıtını yumuşatan araç. Bant kısıtı olduğu için bizde de anlamlı; ilk sürümde yok.
3. **Konamayan karo.** Dorfromantik'te karo atma yoktur ve altı kenarı ray olan karo üretilmez. Bizde de aynı; çıkış yolu alta göndermedir (5 ücretsiz hak, sonra kullanım başına 1 karo). Oyun konabilirliği denetlemez (Ege'nin kararı).

## Kaynaklar

- Wikipedia — Dorfromantik: https://en.wikipedia.org/wiki/Dorfromantik
- Dorfromantik Wiki — How to play guide: https://dorfromantik.fandom.com/wiki/How_to_play_guide_for_Dorfromantik
- Dorfromantik Wiki — Quests: https://dorfromantik.fandom.com/wiki/Quests
- Dorfromantik Wiki — Rivers: https://dorfromantik.fandom.com/wiki/Rivers
- Dorfromantik Wiki — Train tracks: https://dorfromantik.fandom.com/wiki/Train_tracks
- Steam rehberi — Guide to the "Infinite" Strategy: https://steamcommunity.com/sharedfiles/filedetails/?id=3264929352
- Steam rehberi — The Perfect Tile: https://steamcommunity.com/sharedfiles/filedetails/?id=2439889141
- Steam tartışması — Tile confusion: https://steamcommunity.com/app/1455840/discussions/0/3710433479216927852/
- Steam tartışması — Does this tile exist?: https://steamcommunity.com/app/1455840/discussions/0/3046105389672342334/
- Steam tartışması — windmill is wildcard? (geliştirici yanıtı içerir): https://steamcommunity.com/app/1455840/discussions/0/4658391921151496484/
- Steam tartışması — Self-Sufficiency reward (geliştirici yanıtı içerir): https://steamcommunity.com/app/1455840/discussions/0/3053990075119511494/
- Steam tartışması — Quest size: https://steamcommunity.com/app/1455840/discussions/0/4840897142196780305/
- Steam tartışması — Tiles and quests: https://steamcommunity.com/app/1455840/discussions/0/764058062403270918/
- Steam tartışması — How many points: https://steamcommunity.com/app/1455840/discussions/0/3073117690260857552/
- GamePretty — Beginners Guide: https://gamepretty.com/dorfromantik-beginners-guide-quests-rewards-tile-placement/
- ItemLevel — All About Quests: https://itemlevel.net/dorfromantik-all-about-quests-guide/
- Gameplay.tips — Highscore Strategy Guide: https://gameplay.tips/guides/11149-dorfromantik.html
- Game Developer — geliştirici röportajı: https://www.gamedeveloper.com/business/sparking-joy-through-tile-placement-in-idyllic-village-builder-i-dorfromantik-i-
- Digital Trends — geliştirici röportajı: https://www.digitaltrends.com/gaming/dorfromantik-interview/
- GOG Database — sürüm notları (modlar): https://www.gogdb.org/product/1721001406/releasenotes
- Steam mağaza sayfası: https://store.steampowered.com/app/1455840/Dorfromantik/
