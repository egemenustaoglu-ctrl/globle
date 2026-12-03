# Bukalemun (yıldız) karo — 2026-12-03

Ege: "konduğu yere kusursuz uyan bir karo olsa, nereye koyarsam koyayım; kendisi konduktan sonra boş kenarları varsa, oralara
konan normal karolara da sonradan adapte olmalı, hiçbir görevi break etmemeli." Ayna karo fikrinin yerine geçti.

## Kurallar

- Her hücreye konur, değdiği her kenarla (Line dahil) uyar. Dilimi komşunun rengini alır.
- Boşa bakan kenar renk bekler; oraya hangi karo gelirse onun tipini alır. Undo rengi geri bırakır.
- Aynı renkteki kenarları bitişik olmasa da karonun içinden birleşir (Line gibi).
- **Görev bozmaz:**
  - Yıldızda boş kenar varken ona değen alan ya da Line "tamamen kapandı" sayılmaz, görev düşmez.
  - Alan yıldızın konması ya da son boş kenarının dolmasıyla kapanırsa görev **tamamlanmış** sayılır (ödülüyle).
  - Aynı hamlede konan görevli karo bundan yararlanmaz (bedava ödül olmasın).
  - Yıldızla ilgisi olmayan kapanışlar eskisi gibi görev düşürür.
  - Kapatma görevinde yıldızın boş kenarları yük sayılmaz.
- Kendisi görev taşımaz. Destede her 20 karoluk dilimde bir tane (önce 12), dilimin orta yarısında tohuma göre rastgele yerde.

## Kod

`EdgeType.Adaptive`, `CellMap.IsAdaptive/AdaptedTile`, `ElementGroups`/`TrackNetwork` (`AdaptiveOpen`, `IsSealed`),
`QuestBook.SealedByAdaptive`, `TileDeck.IsAdaptiveIndex`, `GameConfig.AdaptiveEvery` (lab anahtarı `bukalemun`), görünüm
`TileMeshBuilder.AddAdaptiveStar` ve `SeamLayer`. Testler: `AdaptiveTileTests` (24 rastgele oyunda her hamle baştan sayımla
karşılaştırılır, yıldızın görev düşürmediği denetlenir). QA: `27-yildiz-*.png`. Kural sürümü 17 (16: 12'de bir).

## Bugünkü denge (2026-12-03, Ege: "önerini uygula"; yıldız 20'de bir)

| Seviye | Deste | Kaplama U / P | Oyun |
|---|---|---|---|
| Globle 1 | **20** | %89,0 / %94,3 | 400 |
| Globle 2 | **46** | %35,5 / %59,3 | 400 |
| Globle 3 | **94** | %27,5 / %51,0 | 200 |

D7 artık bonussuz skora bakar (`GameResult.BaseScore`): Globle 1 %0, Globle 2 %0,5, Globle 3 %0; hepsi geçti. Globle 4 (demoda yok)
ölçülmedi, varsayılan destesi 184. Lab notu: `[taban]` ayarları öbür senaryolara geçmez, her senaryoya açıkça yazılmalı.

## İlk denge (yıldız 12'de bir; artık geçerli değil)

| Seviye | Deste (önce) | Kaplama (önce) | Oyun |
|---|---|---|---|
| Globle 1 | **19** (21) | %89 / %94 (%87 / %93) | 400 |
| Globle 2 | **40** (54) | %34 / %60 (%35 / %53) | 400 |
| Globle 3 | **78** (114) | %25 / %52 (%27 / %42) | 200 |

Yıldız iyi oynayana daha çok yarıyor. Açık kalan: çok düşük skorlu oyun ölçüsü D7 Globle 2'de %7'den **%10,5'e** çıktı (hedef
≤ %2, kaldı); Globle 1 (%2,8) ve Globle 3 (%3,5) uyarı.
Globle 4 (demoda yok) ölçülmedi; varsayılan destesi 218 → 161.

## Globle 2'de düşük skorlu oyunlar: neden? (2026-12-03, 400 oyun, tohum 5000)

**D7'nin artışı ölçünün kendisinden.** D7, skoru ortancanın %40'ının altında kalan oyunları sayar. Planlayıcı oyunların yarısından
çoğunu kapladığında ortanca ×1,5 bonuslu gruba geçer, eşik de yükselir (Globle 2: 1618 → 1981). Aynı oyunlarda bonus
çıkarılınca D7: Globle 2 %10,5 → **%0,8**, Globle 1 %2,8 → %0, Globle 3 (200 oyun) %3,0 → %0. Planlayıcı'nın 1500 altı oyunu
artmadı: %2,5 → %1,8.

**Gerçek değişim ortalama oyuncuda (Uyumcu).** Kaplama aynı, ama kötü giden oyunlar daha erken bitiyor. Deste küçülünce oyun
kazanılan karolara daha çok bağlı.

| Globle 2 | Kaplama U / P | U: 1500 altı skor | U: en kısa %5 oyun (hamle) | P: D7 / bonussuz |
|---|---|---|---|---|
| Yıldızsız, deste 54 (eski) | %34,8 / %52,8 | %5,3 | 66 | %7,0 / %0,0 |
| Yıldızsız, deste 40 | %4,0 / %13,8 | %44,0 | 45 | %0,5 / %0,5 |
| 12'de bir, deste 40 (ilk sürüm) | %34,0 / %60,3 | %11,0 | 52 | %10,5 / %0,8 |
| 12'de bir, deste 44 | %50,0 / %72,8 | %4,3 | 62 | %4,3 / %0,3 |
| 16'da bir, deste 44 | %35,0 / %64,3 | %9,0 | 56 | %6,5 / %0,3 |
| **20'de bir, deste 46 (seçildi)** | %35,5 / %59,3 | %6,5 | 59 | %6,3 / %0,5 |
| 20'de bir, deste 48 | %40,5 / %66,8 | %4,5 | 63 | %4,5 / %0,3 |
| 24'te bir, deste 48 | %37,3 / %65,8 | %7,5 | 61 | %3,5 / %0,8 |
| Görev ödülü 4, deste 46 | %38,0 / %59,3 | %2,8 | 63 | %4,5 / %0,3 |
| Görev ödülü 4, deste 50 | %55,0 / %74,8 | %1,0 | 70 | %1,3 / %0,0 |

Adaylar yalnız Globle 2'de ölçüldü; ödül ve yıldız sıklığı öbür Globle'ları da etkiler. Ege öneriyi seçti: 20'de bir, deste 46.
## Karo sınırı

Ege: "karolar arası sınırlar biraz belirginleşebilir." `StylePrototype.TileBorder`: 0 eski, 1 kendi renginin koyusu (A),
2 beyaz çizgi (B), 3 ince koyu çizgi (C). Karşılaştırma: `Builds/karo-siniri-secenekleri.png`. **Ege B'yi seçti (2026-12-03), varsayılan 2:**
renklerde beyaz, beyaz alanlarda lila çizgi. Line köprüsünün ucuna kapak eklendi; sınır, Line'ın iki yarısının arasından sızıyordu.
