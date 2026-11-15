# Genel gözden geçirme ve QA — Parça 1–14

Tarih: 2026-11-15. Ege'nin isteği: şimdiye kadarki tüm parçalar gözden geçirilsin, QA yapılsın, düzeltilebilecek şeyler liste halinde önerilsin. **Bu bir öneri listesidir; hiçbiri uygulanmadı.**

Kaynaklar: konsey (Mimar, Zanaatkâr, Şüpheci) bütün kodu ayrı ayrı inceledi; tüm testler koşuldu (243/243 yeşil, 17 sn); 400 tohumla iki farklı bot oyuncu oynatıldı; dokümanlar kodla karşılaştırıldı.

## QA sonuçları

**Testler:** 243/243 yeşil. En yavaşları tıkanma ölçümleri (7,6 sn ve 3,6 sn).

**400 oyunluk benzetim** (varsayılan ayarlar, 40 karo):

| | En çok uyum arayan bot | İlk geçerli yere koyan bot |
|---|---|---|
| Skor (ort / min / max) | 27,5 / 11 / 59 | 21,7 / 8 / 37 |
| Konan karo (ort) | 44,1 | 40,0 |
| Kusursuz (ort) | 4,1 | 0,0 |
| Enerjili kenar payı | %24 | %0 |
| Kapalı grup payı | %35 | %13 |
| En büyük grup (ort) | 29 | 9 |
| Alta gönderme ihtiyacı | 0 | 0 |
| Tıkanan oyun | 0 | 0 |
| Hat uzunluğu (ort / max) | 1,6 / 7 | 1,0 / 3 |

Darboğaz dört ihtiyaca dengeli dağılıyor (Daire biraz daha sık).

## A. Oyuncunun hemen fark edeceği sorunlar (öneri: şimdi düzelt)

1. **Her yeni oyun aynı oyun** (Şüpheci). "Yeni oyun" ve R hep aynı tohumu kullanıyor; oyuncu her seferinde aynı 40 karoyu aynı sırayla alıyor. Öneri: oyuncunun başlattığı yeni oyunda tohum yenilensin; sabit tohum test ve QA için kalsın.
2. **Oyun sırasında skor görünmüyor** (Şüpheci). Skor ve ihtiyaçlar yalnızca menüde ve oyun sonunda var. Parça 15'te gelecek; o zamana kadar köşeye küçük bir "Skor N" konabilir. Ya da doğrudan Parça 15'e geçilir.
3. **Konamayan hücreye tıklayınca oyuncuya bir şey söylenmiyor** (Şüpheci). "Hat uyuşmuyor, döndür" uyarısı yalnızca konsolda. Öneri: kısa bir ekran bildirimi.
4. **Yeni oyunda kamera eski yerinde kalıyor; kaydırmanın sınırı yok** (Şüpheci). Uzağa kaydırıp yeni oyun açınca harita ekran dışında kalabiliyor. Öneri: yeni oyunda kamera ortalansın; kaydırma haritanın çevresiyle sınırlansın.
5. **Menü açıkken kamera hâlâ oynuyor** (Şüpheci). WASD, tekerlek ve orta tuş menünün arkasındaki haritayı kaydırıyor. Öneri: menüde kamera girdisi dursun.
6. **Alta göndermeyi geri almak önceki "Kusursuz +1" bildirimini de siliyor** (Şüpheci). Küçük ama yanlış. Öneri: bildirim yalnızca ödül geri alınınca kalksın.
7. **Klavyeyle kaydırıp fareyi oynatmadan tıklayınca tıklama yutuluyor** (Şüpheci). Çift yerleştirme koruması yüzünden. Öneri: el başka hücreye geçince tıklama yeniden açılsın.
8. **Pencereye odak veren ilk tıklama karo koyabiliyor** (Şüpheci; elle denenmeli). Öneri: odak kazanılan karede tıklama yok sayılsın.
9. **Pencere 640×360'tan küçükse pikseller bozuluyor** (Şüpheci). Öneri: en küçük pencere boyutu.

## B. Oyun tasarımı soruları (karar senin)

10. **Yerleşim kararları skoru az etkiliyor** (benzetim). Rastgele ilk geçerli yere koyan bot, dikkatli botun skorunun %79'unu alıyor. Sebep: her element kenarı nereye konursa konsun 1 üretiyor (2026-11-13 konsey kararı); gruplar yalnızca enerji ve kusursuzluk üzerinden fark yaratıyor. M4 denge ayarında bakılmalı; istersen şimdiden konsey toplanır.
11. **Alta gönderme ve hat kısıtı pratikte hiç devreye girmiyor** (benzetim). 800 oyunda hiçbir bot alta göndermeye ihtiyaç duymadı, hiç tıkanma olmadı; hatlar ortalama 1,6 karo. Hat ağırlığı (%6) düşük olabilir; M3'teki hat görevleri gelince yeniden bakılmalı.
12. **Tıkanınca tek çıkış gizli menü** (Şüpheci). Elde son karo kaldı, her yer ⊘ ve alta gönderme pasifse oyuncu takılı kalıyor; çıkış Menü → Oyunu bitir ama oyuncu bunu bilmiyor. Benzetimde hiç olmadı, yine de olabilir. Öneri: o durumda yalnızca bir ipucu satırı ("Menüden oyunu bitirebilirsin"). Bu bir gösterim mi sayılır, yoksa "oyun sonuç çıkarmaz" ilkesine aykırı mı, senin kararın.
13. **Görevli karo alta gönderilip geri gelirse görev aynı mı kalır?** (Mimar). GDD'de belirsiz; M3'ten önce karar kaydına yazılmalı.

## C. Kalan parçalardan önce yapılması iyi olan yapı işleri

14. **"Konarsa ne olur" hesabı** (Mimar, Yüksek). Parça 15'in önizlemesi ve M4 botu için haritayı değiştirmeden hamleyi değerlendiren tek bir çekirdek fonksiyonu; ihtiyaç toplamları artımlı tutulsun. Parça 15'in içinde yapılabilir.
15. **Ekrandaki semboller ile puanın blokları iki ayrı algoritmayla hesaplanıyor** (Zanaatkâr, Yüksek). Biri değişirse ekran ile puan tutmaz. Öneri: görünüm çekirdeğin blok hesabını kullansın; 117.649 karoluk testte ikisi de karşılaştırılsın.
16. **Yerleştirme görünümü olaydan yenilenmiyor** (Mimar). Geri alma ve alta gönderme olaydan geliyor, yerleştirme elle. Başka bir yerden yerleştirilirse harita çizilmez.
17. **Oyun ayarları oturuma parça parça geçiyor** (Mimar). Oturum ayarların tamamını alsın; M3'ün görev ayarları üçüncü bir kopya oluşturmasın.
18. **Geri alma kaydı her özellikte elle büyüyor** (Mimar, M3'ten önce). Görev durumu da eklenecek; her alt sistem kendi kaydet/geri yükle'sini sağlasın.
19. **Destede karonun kimliği yok** (Mimar, M3'ten önce). Görev karoya iliştirilecek; deste girdisi karo + görev taşımalı. Gruplar birleşince kimlikleri değiştiği için görev bloğa bağlanmalı.
20. **Büyük dosyalar** (Mimar, Zanaatkâr). HudView ~900, PlacementController çok iş yapıyor. Duraklatma, yeni oyun ve kısayollar ayrı bir oyun akışı bileşenine; HUD'un saf hesapları ayrı bir sınıfa. Parça 15 ve M3 arayüzü bu dosyaları daha da büyütecek.
21. **İsimler** (Mimar, Zanaatkâr). `PlacementSession` artık oyun oturumunun tamamı (`GameSession`); arayüzdeki "önizleme" (sıradaki karolar) Parça 15'in önizlemesiyle karışacak. Ucuzken yeniden adlandırılsın.

## D. Testler ve temizlik

22. **Backlog ölçütleri testlerle uyuşmuyor** (Zanaatkâr). M0-7'de "en az 10 piksel" ve "%80 örtüşme" yazıyor; testler Parça 6b konsey kararıyla 8 piksel ve "≥6 piksel farklı" ölçüyor. Backlog güncellensin.
23. **Kapalı hücre işareti (⊘) Artı sembolüyle karıştırılabilir mi, sınanmıyor** (Zanaatkâr; M1-2 konsey uyarısı).
24. **Test yardımcıları dört-altı dosyada kopya** (Zanaatkâr). Ortak oyun oynatma, ayar ve Unity nesnesi temizleme yardımcıları.
25. **Saf çekirdek testleri ayrı bir test derlemesine** (Zanaatkâr). Çekirdeğin Unity'den bağımsızlığını derleyici de güvenceye alsın.
26. **Yavaş benzetim testleri ayrı kategoride** (Zanaatkâr). Hızlı test koşusu bunları dışarıda bırakabilsin.
27. **GameSessionTests ~1200 satır** (Zanaatkâr). Kusursuz, geri alma, alta gönderme ve arayüz testleri ayrı dosyalara.
28. **Eski yorumlar ve ölü kod** (Mimar, Zanaatkâr). "İleride gelecek" yazan ama gelmiş özellikler; yalnızca testlerin kullandığı sınıflar oyun derlemesinde; SampleMaps'te Mars döneminden kalan harfler (H = Daire, testlerde H = Hat).
29. **Küçük verim işleri** (Mimar, Zanaatkâr). Skor her okunuşta baştan hesaplanıyor; deste kalan sayısı her çağrıda sayılıyor. Bugün sorun değil, M4 botunda önemli.

## E. Dokümanlar

30. **Gelistirme-Parcalari.md'de iki eski satır.** Parça 6 ve 6b hâlâ "Ege'nin onayı bekleniyor" diyor; M0 çoktan onaylandı.

## Önerilen sıra

- **Şimdi, kısa bir düzeltme turu:** 1, 3, 4, 5, 6, 7, 15, 16, 22, 28, 30 (çoğu küçük).
- **Parça 15'in içinde:** 2, 14, 20 (HUD bölünmesi), 21.
- **M3'ten önce:** 13, 17, 18, 19.
- **M4'te:** 10, 11, 29.
- **Fırsat buldukça:** 8, 9, 23–27.
- **Karar bekleyen:** 10, 11, 12, 13.
