# Teslim notu — Görsel tur 2: okunabilirlik ve organik doku

Tarih: 2026-11-18. Ege'nin isteği: "Görsel olarak her şey tam mı, daha organik gösterecek bir şey var mı, shader yeterince iyi mi, karoların okunabilirliği zoom yapıp uzaklaşınca bozuluyor mu? Gerekliyse sormadan düzelt."

## Analiz

- **Shader:** Desenler dünyaya kilitli ve piksel boyutu sabit (bir motif zoomdan bağımsız hep aynı piksel sayısı). Bu doğru seçim: kayma yok, 640×360 ızgarasıyla tutarlı, en uzak zoomda bile motif ezilmiyor (en uzak zoom zaten okunurluk sınırına göre seçilmişti).
- **Asıl okunabilirlik sorunu:** motif dilim ya da karo sınırına denk gelince yarım kalıyordu (gözden geçirmedeki C6). Uzak zoomda kesik üçgenler "—" çizgilerine, kesik kareler/artılar gürültüye dönüyordu.
- **Organiklik:** Nötr dilimler düz beyaz ve "ölü" görünüyordu; hat düz çift çizgi olduğu için ray değil yol gibi okunuyordu; yan yüz tek tondu.
- Görsel Tasarımcı (Artisan) bağımsız denetimi aynı sırayı önerdi: kırıntı → kıvrımlı dilim sınırları → regolit → arayüz önizleme.

## Ne değişti

- **Desen kırıntısı yok:** Her üst yüz üçgeni hangi kenarlarının gerçek desen sınırı olduğunu shader'a taşıyor (karonun dış kenarı her zaman; merkezden köşeye uzanan çizgi yalnızca komşu dilimin deseni farklıysa). Shader motifi ancak kutusunun tamamı bu sınırların içindeyse çizer. Aynı desenli dilimler arasında motif kesilmez (altısı aynı karoda boş "ışın" yok). Desenler artık karo kenarından ince, temiz bir boşlukla ayrılıyor; tip sınırları kendiliğinden belirginleşiyor.
- **Regolit (Nötr ve hat dilimi):** binde 8 düzensiz tek piksel benek ve 2×2 hücrelerin binde 3'ünde küçük taş; dünyaya kilitli, her oyunda aynı yerde. Mars toprağı gibi okunur; yoğunluğu Daire'nin düzenli noktalarının üçte birinden az, karışmaz.
- **Ray traversleri:** hat ray arasındaki kâğıt şeridi 0,12 aralıkla kesen kısa mürekkep çizgiler; hat merdiven/ray gibi okunuyor (düzenli ve organik hücrede, kıvrımlı kenarda da).
- **Yan yüz iki tonlu:** üstte dama (%50), alt bantta %75 mürekkep; karoya derinlik.
- **Kıvrımlı dilim sınırları (organik karo):** merkezden köşeye uzanan çizginin ortası, köşenin konumundan türeyen bir oranla ±0,07 yana kayar; dilim kendi iç noktasından üçgenlenir. Şimşek dilimleri artık keskin "pasta dilimi" değil. Düzenli altıgen görünümü değişmedi. (İlk denemede sembol odasını da daraltmıştım ve küçük Şimşek sembolleri birkaç piksele indi; okunabilirlik gerilemesi olduğu için geri aldım: hale sınırın üstünü temiz örtüyor.)
- **Yelpaze üçgenleri komşu sınırları da biliyor:** bir motif dilimin iki iç üçgeninin arasına düşünce yarım kalmasın diye her üçgen önceki ve sonraki sınır parçalarını da taşıyor.
- **Sembol açıklığı:** sembolün halesine değen motif çizilmez; sembol temiz bir açıklıkta durur (halenin kestiği "—" kırıntıları da bitti). Açıklık halenin az içinde tutuldu, küçük dilimde desen kalsın diye.
- **QA:** 13-gorevler'de sıradaki karo önizlemesi boş görünüyordu; yalnızca QA betiğinin haritayı yeniden kurduktan sonra arayüzü yenilememesiydi (oyunda olmuyor), düzeltildi.

## Ege nasıl dener

Oyunu aç ve en yakın ve en uzak zoomda haritaya bak: dilim sınırlarında yarım motif ("—" çizgileri) olmamalı; Nötr dilimlerde seyrek benekler; hatlar traversli ray; karoların yan yüzleri altta koyulaşmalı.

## Bilinen sınırlar ve sonraki adımlar

- Çok ince bir motif şeridi, iki farklı desen arasında birkaç pikselden darsa hiç motif almayabilir (sınır kendisi okunur).
- Küçük tek dilimlik bloklarda sembol baskın, desenden birkaç motif kalır (tip sembolle okunur).
- Görsel Tasarımcı'nın sonraki önerileri: sembolü dilimin en geniş iç noktasına yerleştirmek, görev listesinde aynı tipten iki görevi ayırt edecek işaret, HUD'da tip adlarının yanına minik sembol.

## Testler

EditMode 438/438 (son durum). Hatlı karoların mesh parmak izleri traversler yüzünden bilerek yenilendi (CTSXBH, HNHNHN, HHCCCN, BBBBBH); Nötr dilim yüzeyi testi Regolit'e güncellendi; shader'ın her yüzey değerini tanıdığı testi yeni iki yüzeyi (Regolit, yan yüz) kapsıyor.