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
- Kendisi görev taşımaz. Destede her 12 karoluk dilimde bir tane, dilimin orta yarısında tohuma göre rastgele yerde.

## Kod

`EdgeType.Adaptive`, `CellMap.IsAdaptive/AdaptedTile`, `ElementGroups`/`TrackNetwork` (`AdaptiveOpen`, `IsSealed`),
`QuestBook.SealedByAdaptive`, `TileDeck.IsAdaptiveIndex`, `GameConfig.AdaptiveEvery` (lab anahtarı `bukalemun`), görünüm
`TileMeshBuilder.AddAdaptiveStar` ve `SeamLayer`. Testler: `AdaptiveTileTests` (24 rastgele oyunda her hamle baştan sayımla
karşılaştırılır, yıldızın görev düşürmediği denetlenir). QA: `27-yildiz-*.png`. Kural sürümü 16.

## Denge (lab, tohum 5000; Uyumcu / Planlayıcı kaplama)

| Seviye | Deste (önce) | Kaplama (önce) | Oyun |
|---|---|---|---|
| Globle 1 | **19** (21) | %89 / %94 (%87 / %93) | 400 |
| Globle 2 | **40** (54) | %34 / %60 (%35 / %53) | 400 |
| Globle 3 | **78** (114) | %25 / %52 (%27 / %42) | 200 |

Yıldız iyi oynayana daha çok yarıyor. Açık kalan: çok düşük skorlu oyun ölçüsü D7 Globle 2'de %7'den **%10,5'e** çıktı (hedef
≤ %2, kaldı); Globle 1 (%2,8) ve Globle 3 (%3,5) uyarı.
Globle 4 (demoda yok) ölçülmedi; varsayılan destesi 218 → 161.

## Karo sınırı

Ege: "karolar arası sınırlar biraz belirginleşebilir." `StylePrototype.TileBorder`: 0 eski, 1 kendi renginin koyusu (A),
2 beyaz çizgi (B), 3 ince koyu çizgi (C). Karşılaştırma: `Builds/karo-siniri-secenekleri.png`. **Ege B'yi seçti (2026-12-03), varsayılan 2:**
renklerde beyaz, beyaz alanlarda lila çizgi. Line köprüsünün ucuna kapak eklendi; sınır, Line'ın iki yarısının arasından sızıyordu.
