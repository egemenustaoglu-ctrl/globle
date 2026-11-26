# Globle — Genel tarama ve QoL önerileri (2026-11-26)

Ege: "oyunu genel olarak tamamen tara: görsel, işitsel, kullanıcı deneyimi, quality of life; özellikle QoL'de geliştirmeler sun".

Taranan: tarayıcıda (WebGL) tutorial baştan oynandı, QA ekran görüntüleri (60+), kısayollar, ses listesi, menüler, kod.

## Bu turda düzeltilenler

- **Tutorial:** deste kutusu hiç gelmeyecek karoyu gösteriyordu (dersler eli dost karoyla değiştiriyordu): düzeldi.
  Kutuya "NEXT" başlığı; eşleşme ve görev derslerine hedef halkası; görev satırları somut (hangi şekil, kaça, şimdi kaç).
  Ayrıntı: `Tutorial-Tasarimi.md` §14.

## Görsel ve ses (sorun yok)

- Shader hatası yok; ekranlar 16:9 ve 4:3'te sığıyor; alt şerit çerçevesi önceki turda düzeldi.
- 20 efekt + menü/oyun müziği, iki ses çubuğu; sekme arkadayken oyun duruyor. Eksik ses bulunmadı.

## QoL önerileri (öncelik sırasıyla)

| # | Öneri | Neden | İş |
|---|---|---|---|
| 1 | **Oyunu kaydet, "Continue"** | Sayfa yenilenince ya da sekme kapanınca oyun kayboluyor; Globle 2-3 uzun oyunlar. Ana menüde "Continue (Globle 2 · 31/96)". | Büyük (oturum durumunu yazıp okuma) |
| 2 | **Eldeki karo hep görünsün** | Eldeki karo yalnızca imleç gezegendeyken görünüyor; kutudaki büyük karo "eldeki" sanılıyor (artık NEXT yazıyor ama el yine görünmüyor). Kutuya küçük bir "In hand" yuvası ya da imleç gezegenden çıkınca karonun son hücrede soluk kalması. | Orta |
| 3 | **Kısayollar + kontroller kartı** | Skip tile'ın tuşu yok; ses kapatma (M) ve tam ekran (F) tuşu yok; Home (kamerayı ortala) hiçbir yerde yazmıyor. Duraklat menüsüne "Controls" kartı (tek ekran, tuş listesi). | Küçük |
| 4 | **Çok adımlı geri alma** | Şimdi yalnızca son hamle. 3 adıma kadar geri alma hata korkusunu azaltır. Tasarım kararı: tek adım bilinçliyse kalsın. | Orta |

Önerilen sıra: 3 (hızlı kazanç), 2, 1.
