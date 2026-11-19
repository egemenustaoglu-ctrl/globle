# Kahire prototip turu — sonuçlar

Tarih: 2026-11-19. Ege'nin onayı: "Yes, prototype" ([Ar-Ge belgesi](2026-11-18-kahire-besgen.md), bölüm 8). Oyunun kodu değişmedi; yalnızca editöre bir görüntü aracı (`Editor/CairoMock.cs`) eklendi ve QA çekiminin `Capture` yöntemi aynı derlemeye açıldı.

## 1. Bot benzetimi (aynı kurallar, iki ızgara)

[kahire-hesap/Sim.cs](kahire-hesap/Sim.cs). Oyunun kurallarının sade bir kopyası iki ızgarada oynatıldı:
- karo üretimi (TileGenerator kenar sayısına genellendi, deste dengesi %50);
- uyum, hat kısıtı, gruplar, Şimşek enerjisi (×2);
- skor: en zayıf ihtiyaç;
- kusursuz +1 karo, 45 karoluk deste.

Görev ve alta gönderme yok. Her satır 300 oyun.

| | Altıgen | Kahire |
|---|---|---|
| Skor, uyum arayan bot (p10–p90) | 36,4 (29–44) | 31,7 (25–39) |
| Skor, rastgele bot | 30,1 | 25,3 |
| Beceri farkı (akıllı − rastgele) | 6,3 | 6,4 |
| Konulan karo | 48,5 | 49,6 |
| Kusursuz / oyun | 3,5 | 4,6 |
| Uyan / dolu komşu kenarı | %72 | %72 |
| İhtiyaçlar arası fark | %38 | %37 |

Okuma:
- Skor %13 düşük, çünkü karo başına 5 kenar var (6 yerine). Bu bir ayar meselesi. Deste 54 karo olsa kenar sayısı eşitlenir.
- Kusursuz %31 daha sık.
- Beceri farkı, uyum oranı ve ihtiyaç dengesi aynı. Oyunun ölçülebilen iskeleti Kahire'de de ayakta.

## 2. Görsel prototip (bugünkü siyah-beyaz stil)

`MarsRomantik → Prototip → Kahire görüntüleri` (komut satırı: `-executeMethod MarsRomantik.EditorTools.CairoMock.RunAfterSetup`). Aynı kamera, aynı 1-bit çizim. Karolar düz beyaz, karolar arası siyah boşluk var. Semboller kenar başına; farklı tipler arasında çizgi var. İçerik rastgele (kenarların %65'i komşusuna uyar).

- [Kar kare biçimi, varsayılan zoom](kahire-gorsel/kahire-a-karkare-2-varsayilan.png)
- [Kar kare, en yakın](kahire-gorsel/kahire-a-karkare-1-en-yakin.png)
- [Eşkenar biçim, varsayılan zoom](kahire-gorsel/kahire-b-eskenar-2-varsayilan.png)

Gözlemler:
- Okunuyor. Sepet örgüsü belirgin ve oyuna özgü bir görünüş veriyor.
- Kenar başına semboller dilimlere sığıyor.
- **Kar kare biçiminde göz, kısa kenarı paylaşan iki beşgeni tek bir altıgen gibi okuyor.** Eşkenar biçimde bu daha az. Kahire'ye geçilecekse eşkenar biçim daha güvenli.
- Kamera eğik olduğundan 4 yönelim fark edilmiyor; karolar "dönmüş" görünmüyor, yalnızca örgü görünüyor.

## 3. Döndürme deneyi (oynanabilir sayfa)

[Kahire Döndürme Deneyi](https://claude.ai/artifact/KAaxr9VEgzXPd4eDuhFgaz) (kopyası: [kahire-deneme.html](kahire-deneme.html)).

- Elde karo var. Sağ tık, R ya da tekerlek içeriği bir kenar kaydırır; semboller kenar boyunca kayarak geçer. Shift+R ya da Q ters yöne kaydırır, F aynalar.
- İmleç başka yönelimli hücreye geçince karo o hücrenin biçimini alır.
- Sol tık koyar; uyum ve kusursuz yazılır.
- İki biçim arasında geçiş yapılabilir, kayma animasyonu açılıp kapanabilir.

Tarayıcıda denendi: çiziliyor, koyma ve döndürme çalışıyor, konsolda hata yok. Asıl soruya yalnızca Ege'nin eli cevap verebilir: bu döndürmek gibi hissettiriyor mu?

## 4. Konsey (Mimar, Oyuncu Savunucusu, Şüpheci)

- **Mimar:** Şartlı evet, ama yalnızca soyutlama ve oyun testi için, geçiş için değil. Soyutlama koordinatları değil topolojiyi soyutlamalı:
  - hücre opak bir değer olmalı;
  - `ITopology`: kenar sayısı, komşu, karşı kenar, döndürme durumu sayısı;
  - geometri ayrı `IGridLayout` içinde, çekirdek geometriyi hiç bilmemeli;
  - DengeLab topolojiye göre genel olmalı.

  En büyük risk: arayüzü bugünkü HexCoord API'sinden çıkarmak. O zaman Kahire altıgen varsayımlarına zorlanır.
- **Oyuncu Savunucusu:** His testine evet, yeniden yazıma şimdilik hayır. En büyük risk döndürme: "elimdeki parça bu" zihinsel modeli bozuluyor ve oyuncu her hücrede karoyu yeniden okumak zorunda. Önerdiği test:
  - Ege ve 2–3 dış oyuncu, açıklama yapılmadan;
  - ölç: karar süresi, karo başına döndürme sayısı, kusursuzu deneme yanılmasız görebilmek;
  - geçme ölçütü: karar süresi altıgenin %20 yakınında ve kimse "hangi yöne bakıyor?" demiyor.

  Şartlar: ayna varsayılan kapalı (5 durum); eşkenar biçim; önizleme hücrede kaymayı canlı göstermeli.
- **Şüpheci:** Şimdi tam geçişe hayır; yalnızca kısa, süresi baştan belli bir deneye evet. Ona göre her şeyi saran bir IGrid aşırı mühendislik: iki ızgarayı birlikte tutmak test ve denge yükünü ikiye katlar, yarım kalma riski yüksek. Önerisi:
  - atılabilir ayrı bir Kahire oynanabiliri;
  - 3–5 kişiye 15'er dakika;
  - bırakma ölçütü baştan yazılsın;
  - kazanırsa ayrı dalda tek yönlü geçiş; o sırada altıgen gelişmeye devam eder.

**Ortak nokta:** Sayılar engel değil (skor farkı bir ayar meselesi). Asıl soru döndürmenin hissi ve bunu yalnızca insan testi cevaplar. Yeniden yazıma o testten önce girilmemeli.

**Ayrılık:** Test geçerse Mimar iki ızgarayı birlikte taşıyacak bir soyutlama istiyor, Şüpheci tek yönlü geçiş.

## 5. Önerilen sonraki adım

1. Ege [döndürme deneyini](https://claude.ai/artifact/KAaxr9VEgzXPd4eDuhFgaz) 10–15 dakika oynasın. Her iki biçimi, ayna kapalı.
2. Bırakma ölçütü (önerim): Ege "döndürmek gibi hissettirmiyor" ya da "hangi yöne baktığını okuyamıyorum" derse Kahire rafa kalkar. Altıgen sürer; bu Ar-Ge belgesi kayıt olarak kalır.
3. His iyiyse sonraki küçük adım: eşkenar biçimle, önizlemede kaymayı hücrede gösteren ve skor/kusursuz sayan biraz daha zengin bir web deneyi. 2–3 dış oyuncu da dener. Ancak ondan sonra Unity tarafına (topoloji soyutlaması ya da ayrı dalda geçiş) karar verilir.
