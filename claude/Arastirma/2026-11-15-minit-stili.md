# Araştırma — Minit gibi bir görsel stil

Tarih: 2026-11-15. Ege'nin isteği: oyunun sanat stili Minit gibi olsun. Bu belge Minit'in stilini, benzer oyunları ve bu stilin bizim oyuna nasıl uygulanabileceğini inceler. Karar değildir.

## 1. Minit nedir

- **Oyun:** 2018, Devolver Digital. Her yaşamın 60 saniye sürdüğü, yukarıdan bakışlı küçük bir macera oyunu. GameMaker ile yapıldı; geliştirme yaklaşık bir yıl sürdü.
- **Ekip:** Jan Willem Nijman (tasarım; Vlambeer'in kurucularından), Kitty Calis ve Dominik Johann (sanat), Jukio Kallio (müzik). Fikir, Nijman ve Calis'in 2012'de bir game jam için yaptığı *Adventure Minute*'ten çıktı.
- **Başarı:** Metacritic 74–81 (platforma göre). IGF Seumas McNally büyük ödülü, BAFTA oyun tasarımı, D.I.C.E. ve Golden Joystick adaylıkları. Satış rakamı açıklanmadı; bulduğum tek tahmin kendi içinde çelişkili olduğu için kullanılamaz.
- **Yan ürünler:** peluş oyuncak, plak, *Minit Fun Racer* (2021).

## 2. Minit'in görsel dili

| Özellik | Minit'te |
|---|---|
| **Renk** | Kesin 1-bit: yalnızca siyah ve beyaz; gri ton yok. Siyah zemin üstünde beyaz çizim |
| **Çözünürlük** | Yerel 320 × 240; ekrana tam sayı katıyla büyütülür, pikseller keskin kalır |
| **Bakış** | Yukarıdan, 3/4 açılı (Game Boy dönemi Zelda'ya benzetiliyor) |
| **Karakterler** | Küçük, yuvarlak, Tamagotchi'yi andıran figürler; birkaç piksellik yüz ifadeleri |
| **Ayırt etme** | Renk olmadığı için her şey **siluet ve doluluk** (dolu beyaz, kontur, boşluk) ile ayrılıyor |
| **Ses** | Görüntünün az anlattığını ses tamamlıyor. Sanatçı Kitty Calis'in sivrisinek için söylediği: sivrisinek "temelde tek bir piksel ve ses" |
| **Neden** | Ekip siyah-beyazı, 60 saniyelik süre gibi, geliştirmeyi basit ve keyifli tutmak için **kendine koyduğu bir kısıt** olarak seçti |

**Ekibin gördüğü en büyük zorluk:** yalnızca iki renkle sahnedeki her öğeyi okunur tutmak. Bu bilgi ikinci el bir yazıdan; aslı olan 2018 GamesIndustry.biz röportajına erişemedim.

**Eleştirmenlerin zayıf bulduğu yer:** bazı karakterlerin ne olduğu anlaşılmıyor (bir inceleme "tavşan mı kaplumbağa mı" diye soruyor). Yani siluet tek kanal olduğunda belirsizlik çıkabiliyor.

## 3. Benzer 1-bit oyunlar ve dersleri

- **Return of the Obra Dinn** (Lucas Pope, 2018): 3D bir oyun 1-bit çiziliyor. Bizim için en önemli emsal, çünkü bizim karolar da 3D. Pope'un dersleri:
  - **"Her şeyden önce okunabilirlik."** Geometrinin kenarlarına koyu çizgiler (kontur) çizdi; 3D alanı bunlar okutuyor.
  - **Dithering'i olabildiğince az kullan.** Büyük ekranda gözü yoruyor; çözünürlük ayarı kritik. 640×360 ile başladı, 800×450'de bitirdi.
  - **Gerçek ekran boyutunda test et.** Küçük pencerede iyi görünen, tam ekranda rahatsız edebiliyor.
  - **Yayın ve video sıkıştırması** noktalı desenleri bulanıklaştırıp gri lekelere çeviriyor. YouTube ve Twitch'teki görünümü bozuyor.
- **Downwell:** siyah-beyaz ve tek bir vurgu rengi. Lucas Pope'a göre bu tür "siyah-beyaz + renk sıçraması" melez stiller pazarda daha yaşanabilir.
- **Genel değerlendirme** (Game Developer, "dither-punk" yazısı):
  - Artıları: güçlü kimlik, piksel sanat dolu bir pazarda ayırt edicilik, basit render.
  - Eksileri: yüz ve ayrıntı okumak zor; ekrandaki nesne sayısı az tutulmalı; retro beğenisi daha çok geliştirici nostaljisinden geliyor.

## 4. Bizim oyuna etkisi

### 4.1 Konsey tavsiyesiyle çelişki: renk kanalı

Konsey 7–0 **sembol + renk** önerdi. Gerekçesi: renk uzaktan grubu ve bölgeyi gösterir, sembol yakından tipi. Saf Minit stilinde renk yok. Renk giderse:
- Grupların bir bakışta okunması (Denge Tasarımcısı'nın en önemli bulduğu şey) zorlaşır.
- Yedi tip yalnızca sembolle ayrılmak zorunda kalır: tek kanal.

**Çözüm önerisi: renk yerine desen.** 1-bit dünyada desen, rengin yerini tutar. Calico'daki "renk × desen" fikri buraya oturuyor:
- Dilimin zemini tipe göre bir **dolgu deseni** alır: tam beyaz, tam siyah, yatay çizgili, noktalı, dama gibi. Bu ikinci kanal olur ve grupları uzaktan bölge olarak gösterir.
- Üstünde **sembol** durur: birinci kanal, tipi doğrular.
- Pope'un uyarısı gereği desenler ince dithering değil, **iri ve düzenli** olmalı. Bir desen birimi en uzak zoomda bile birkaç ekran pikseli olmalı ki video sıkıştırmasında ve büyük ekranda bozulmasın.

**Erişilebilirlikte artı:** 1-bit, renk körlüğü sorununu kökten çözer. Sanatkâr'ın ölçtüğü Su–Bant ve Barınma–Gıda çakışmaları ortadan kalkar.

### 4.2 Üç uygulama yolu

| Yol | Ne yapılır | Artı | Eksi |
|---|---|---|---|
| **A. 3D kalır, 1-bit son işlem** (Obra Dinn yolu) | Sahne düşük çözünürlüklü bir hedefe çizilir (ör. 480×270), kenarlara kontur çizilir (shader'da DepthNormals geçişi zaten var), sonuç iki renge çevrilir ve keskin piksellerle büyütülür | Mevcut prizma, kamera, mesh ve önbellek kalır. Karonun kalınlığı ve kabartma semboller hâlâ okunur | Kamera kayarken pikseller titreyebilir (kamerayı piksel ızgarasına oturtmak gerekir); yakınlaştırınca piksel boyutu sabit kalır, karolar küçülür |
| **B. 2D piksel sanat** (Minit'e en yakın) | Karolar yukarıdan, elle ya da kodla çizilmiş piksel karo görselleri olur; 3D prizma kalkar | Minit'e en sadık görünüm; en temiz okunuş | Görünüm katmanı baştan yazılır. Döndürme için her karo 6 yönde çizilmeli (ya da sembol dünyaya göre dik kalır, zemin dilimleri döner). "Dış dosya yok" ilkesi ya bozulur ya her şey kodla piksel piksel üretilir |
| **C. Melez** | A yolu + tek bir vurgu rengi (Downwell gibi): örneğin çarpanın etkin hâli ya da vurgulanan hücre | Pope'un "pazarda daha yaşanabilir" dediği yol; en önemli bilgi renkle öne çıkar | Saf Minit değil |

**Önerim: A, gerekirse C'ye esneyerek.**
- Görünüm katmanının büyük kısmını korur; değişiklik çoğunlukla shader ve son işlemde kalır.
- Obra Dinn 3D'nin 1-bit okunabildiğini kanıtlıyor.
- B, Minit'e en sadık yol ama oyunun 3D prizma kararını (M0-4) ve kamerayı (55°) da geri alır. Bu yüzden ayrı bir karar ister.

### 4.3 Cozy ton

Minit soğuk değil, sevimli. Bunu iki renk değil **çizim karakteri** ve **ses** sağlıyor (yuvarlak figürler, esprili ayrıntılar, müzik). Bizim oyunda figür yok; sevimliliği semboller, yumuşak animasyon ve ses taşımak zorunda. Saf siyah-beyaz yerine **sıcak iki ton** (örneğin koyu mürekkep ve krem kâğıt; Playdate ekranı gibi) aynı 1-bit kuralını korurken daha sıcak durur.

### 4.4 Teknik notlar (A yolu için)

- **Düşük çözünürlüklü çizim:** URP'de kamera bir Render Texture'a (ör. 480×270) çizer, nokta filtrelemeyle ekrana tam sayı katıyla büyütülür.
- **Kontur:** derinlik ve normal farkından kenar bulan bir son işlem geçişi. Mevcut shader'da DepthNormals geçişi var.
- **İki renge çevirme:** eşikleme. Gölgelendirme yerine desen kullanılırsa dithering hiç gerekmeyebilir.
- **Desen:** dilim shader'ı dünya ya da ekran koordinatından iri bir desen üretir. Doku dosyası gerekmez; "dış dosya yok" ilkesi korunur.
- **Piksel titremesi:** kamera kaydırması render texture'ın piksel adımına yuvarlanır.
- **Yakınlaştırma:** ortografik boyut sınırları, en uzak zoomda sembolün en az 12 düşük çözünürlüklü piksel olacağı biçimde yeniden ayarlanır.
- **Gömülü ışık:** köşe rengi ışığı yüzleri gri tonlara boyuyor. 1-bit'te bu ya eşikle siyah/beyaza çevrilir (yan yüzler siyah, üst yüzler beyaz) ya tamamen kalkar.

## 5. Ege'nin vermesi gereken kararlar

1. **Saf 1-bit mi, melez mi?** (Önerim: saf 1-bit ile başla, gerekirse tek vurgu rengi ekle.)
2. **Siyah-beyaz mı, sıcak iki ton mu?** (Önerim: sıcak iki ton; mürekkep ve krem.)
3. **3D prizma ve 55° kamera kalsın mı (A yolu), yoksa tamamen 2D piksel sanata mı geçilsin (B yolu)?** (Önerim: A.)
4. **Renk yerine dolgu deseni** ikinci kanal olsun mu? (Önerim: evet.)
5. **Zamanlama:** Parça 6b hem sembolleri hem 1-bit görünümü kapsasın mı? (Önerim: evet, tek görsel parça; ama iki görsel tur sınırı ve "Ege beğenmeli" kabul kriteriyle.)

## Kaynaklar

- [Minit — Wikipedia](https://en.wikipedia.org/wiki/Minit)
- [Minit — Devolver Digital](https://www.devolverdigital.com/games/minit)
- [Minit — Giant Bomb](https://giantbomb.com/wiki/Games/Minit)
- [Minit — Glitchwave](https://glitchwave.com/game/minit/)
- [Minit — Epic Games Store yazısı (320×240 bilgisi)](https://store.epicgames.com/news/minit-is-the-tightest-time-loop-adventure?lang=en-US)
- [Minit sivrisineğinin hikâyesi — Kitty Calis, ctrl500](https://ctrl500.com/art/a-mini-story-about-the-minit-mosquito/)
- [Minit: 60 Seconds To Redesign A Trope — Medium (ikinci el; erişilemedi, arama özetinden)](https://medium.com/@alboirgames/minit-60-seconds-to-redesign-a-topic-11a3d7c024ed)
- [Minit incelemesi — Kelleher Bros.](https://www.kelleherbros.com/blog/2019/1/29/minit-review)
- [Minit — SteamDB](https://steamdb.info/app/609490)
- [Minit — Deku Deals](https://dekudeals.com/app/609490)
- [Lucas Pope, Obra Dinn'in 1-bit stili — PlayStation Blog](https://blog.playstation.com/archive/2019/10/17/lucas-pope-on-return-of-the-obra-dinns-art-style)
- [Lucas Pope ve 1-bit "dither-punk" — Game Developer](https://www.gamedeveloper.com/design/lucas-pope-and-the-rise-of-the-1-bit-dither-punk-aesthetic)
- [Lucas Pope, 1-bit estetiğin zorlukları — PC Gamer](https://www.pcgamer.com/lucas-pope-on-the-challenge-of-creating-obra-dinns-1-bit-aesthetic)
- [Obra Dinn shader incelemesi — Alan Zucconi](https://www.alanzucconi.com/?p=10365)
