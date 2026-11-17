# Teslim notu — UX turu (kontrol kolaylığı, geçişler)

Tarih: 2026-11-17. Ege'nin isteği: "Dorfromantik'in UX avantajlarını, temiz UI geçişleri, kontrol kolaylığı, adaptiflik gibi konularda çalışma yap ve uygula."

## Araştırma (kısa)

Dorfromantik'te oyun döngüsü tek elle döner: imleç karoyu taşır, tek tıkla konur, kamera tekerlekle yaklaşır. Yerleştirme ve dönüş yumuşak hareketlerle hissedilir, arayüz az ve sessizdir. Bizde eksik kalanlar:

- Karo yalnızca tek yönde (sağ tık, saat yönü) dönüyordu. Ters yöne çevirmek için beş kez basmak gerekiyordu.
- Yakınlaştırma ekranın ortasına göreydi, imlecin altındaki karo kayıp gidiyordu. Geçiş de adım adım (sıçrayarak) oluyordu.
- Dönüş, yerleştirme, bildirim ve Home anında oluyordu; değişiklik göze "pat" diye çarpıyordu.
- "Oyunu bitir" (geri alınamaz) tek basışta bitiriyordu, yeni oyun ise onay istiyordu.

## Ne değişti

- **İki yönlü döndürme:** Q saat yönünün tersine, E saat yönüne çeviriyor. Shift + tekerlek de döndürüyor (yukarı saat yönü; bir çentik bir adım). Dokunmatik yüzeyde küçük kaymalar birikiyor, macOS'un yatay kaydırması da okunuyor. Sağ tık eskisi gibi saat yönüne döndürüyor.
- **Yumuşak el dönüşü:** Karo 0,11 sn'de yeni açısına dönüyor. Üst üste basışlar birikiyor, dönüş takılmıyor.
- **Karonun yere inmesi:** Konan karo 0,14 sn'de elin yüksekliğinden yerine iniyor. Geri alınırsa geçiş anında bitiyor.
- **İmlece doğru, yumuşak yakınlaştırma:** Tekerlek bir hedef boyut belirliyor, kamera ona yumuşakça yaklaşıyor. İmlecin altındaki nokta yerinde kalıyor.
- **Home bütün haritayı çerçeveliyor (ek tur):** Konan karolar ve çevrelerindeki sınır hücreleri (iki altıgen boyu pay) ekrana ortalanıp sığdırılıyor. Yakınlık en az başlangıçtaki kadar; harita en uzak görünüme sığmayacak kadar büyükse ortalanıp en uzak görünümde kalıyor. Geçiş 0,3 sn; kaydırma ya da tekerlek geçişi kesiyor.
- **Oyunu bitirmeye onay:** "Oyunu bitir" düğmesine ilk basış "Emin misin? Tekrar bas" diyor; bir onay ötekini iptal ediyor (yeni oyundaki onayın aynısı). **E artık menüde oyunu bitirmiyor:** E oyun sırasında döndürme tuşu. Çift basan bir oyuncu menüyü açınca yanlışlıkla oyunu bitirmesin diye bitirmek yalnızca düğmeyle yapılıyor (konsey).
- **Bildirim geçişi:** "Kusursuz / görev" bildirimi yukarıdan kayarak giriyor, süresi bitince yukarı kayarak çıkıyor (0,15 sn, tam piksel adımları; 1-bit görünüm bozulmuyor).
- **Kusursuz önizlemesi (ek tur):** El bir hücrenin üstündeyken alt şerit, karoyu koymadan önce sonucu gösteriyor. Kusursuzluk desteye karo kazandıracaksa şerit ters renge dönüyor (beyaz zemin, siyah yazı) ve "Kusursuz! +n karo" yazıyor; bu satır ilk hamlelerin ipucundan da önce geliyor. İpuçları bittikten sonra şeritte dolu komşulara uyum görünüyor ("Uyum 3/4"). Önizleme, yeni karoyu ve henüz ödül almamış komşularını sayıyor. Rastgele 30 oyunda her hamleden önce bütün seçenekler önizlendi ve önizleme gerçek kazançla birebir tuttu.
- **İpuçları:** İlk beş hamle boyunca birer satır gösteriliyor. Yeni iki satır: "Q / E ya da Shift+tekerlek: döndür" ve "Home: tüm harita · Tekerlek: yakınlaş".

Tüm geçişler yalnızca görüntüyü yumuşatıyor. Oyun durumu anında değişiyor, editör testleri son durumu hemen görüyor.

## Ege nasıl dener

1. Karoyu Q ve E ile iki yöne çevir, Shift basılıyken tekerleği çevir. Dönüş akıcı olmalı.
2. Karo koy: yukarıdan yerine inmeli.
3. İmleci haritanın bir köşesine götürüp tekerlekle yakınlaş: o köşe ekranda yerinde kalmalı.
4. Haritayı uzağa kaydır, Home'a bas: bütün harita yumuşakça ortaya gelmeli. Büyük haritada da dene.
5. Esc → Oyunu bitir: önce onay sormalı. Menüde E'ye basınca hiçbir şey olmamalı.
6. Bir karoyu, çevresi dolu bir boşluğa uyacak şekilde çevir: koymadan önce alt şerit beyaza dönüp "Kusursuz! +n karo" demeli. Koyunca bildirim yukarıdan kayarak gelmeli.
7. İpuçları bittikten sonra elin altında "Uyum 2/3" gibi bir satır görünmeli. Fazla gelirse söyle, yalnızca kusursuz satırı kalsın.

## Bilinen sınırlar

- Animasyonlar toplu kipteki QA'da görünmüyor; yalnızca Play'de denenebilir.
- El dönerken altındaki uyum ışıldaması dönmüyor, son açıda bekliyor (0,11 sn).

## Konsey (Oyuncu Savunucusu)

İşlenenler: menüde E kısayolu kaldırıldı (çift basışta oyun bitebiliyordu); Shift + tekerlek biriktirilerek çentik başına bir adım ve macOS yatay kaydırması; ipucunun deste kutusuna taşmadığını denetleyen test (en uzun ipucuyla aradaki boşluk ~10 px). Doğrulananlar: hızlı ardışık yerleştirme, iniş sırasında geri alma, dönerken hücre değiştirme sorunsuz. Kayıt (küçük): iniş süresince enerji işaretleri son yerinde, karo 0,14 sn yukarıda; imleç arayüzün üstündeyken de Q/E döndürüyor (Dorfromantik'teki gibi).

Önerilen sonraki adımlar: (1) Home bütün haritayı çerçevelesin — ek turda yapıldı; (2) menüde "tekerlek: döndür / yakınlaş" seçeneği; (3) koymadan önce "kusursuz" önizlemesi — ek turda yapıldı.

## Testler

EditMode 395/395 yeşil (ek turlarla). Yeni `UxTests` (11 test; önizlemenin gerçek kazançla birebir tutması, ipucu genişliği, çerçeve boyutu ve Home'un haritayı ortalaması dahil — bu test Z ekseninde bir hatayı yakaladı, düzeltildi) şunları kapsıyor: döndürme girdisi, oturumun iki yönlü dönmesi, yumuşatma hesapları, imlece doğru yakınlaştırmanın matematiği ve kamera üzerinde denenmesi, bildirim kayması. Oyunu bitirme onayı ile beş hamlelik ipucu testleri güncellendi.
