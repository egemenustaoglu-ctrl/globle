# Teslim notu — Organik-3: kıvrımlı kenarlar

Tarih: 2026-11-17. Ege'nin isteği: "biraz daha organik ve farklı altıgenler, ama yapıyı bozmadan."

## Ne değişti

- **Kıvrımlı kenarlar:** Her kenarın orta noktası artık hafifçe dışa ya da içe bükülüyor, kenar iki parçadan oluşuyor. Kıvrımı iki komşu birlikte kullanıyor: nokta yalnızca kenarın kanonik sahibinden (kenarı 0–2 yönünde gören hücre) ve tohumdan hesaplanıyor, bu yüzden iki karo aynı noktayı bit düzeyinde aynı görüyor ve dikişte çatlak açılmıyor.
- **Daha fazla titreme:** Köşe kayması 0,12'den 0,15'e çıktı, kenar kıvrımı 0,06 (palet: `organicJitter`, yeni `organicBend`, aralık 0–0,1).
- **Kurallar aynı:** Her hücrenin hâlâ 6 kenarı ve 6 komşusu var. Kapı (hattın kenara ulaştığı nokta) kıvrım noktasında. Komşu kapılar boşluğun iki yanında karşı karşıya duruyor.
- **Çizim:** Gövde, koyu dilim şeridi, halka, ışıldama ve enerji zikzağı kenarı parça parça izliyor. Hat şeridi kapıda kırılıyor (iki dışbükey yarım), sembol odaları kıvrımı hesaba katıyor. ⊘ çizgisi içe kıvrılan halkanın içinde kalacak şekilde kısalıyor.
- **Seçim:** Fare hangi karonun üstündeyse onu seçiyor. Kıvrımlı hücre içbükey olabildiği için içerisi artık ışın kesişimiyle bulunuyor.
- **Kıvrım 0 iken** eski kod yolu birebir çalışıyor; düzenli ve kıvrımsız organik mesh'lerin parmak izleri değişmedi.

## Ege nasıl dener

Yeni oyun aç ve haritaya bak. Karolar artık hafif yamuk ve kenarları yer yer bükük olmalı. Komşu karolar arasındaki siyah dikiş her yerde eşit kalınlıkta olmalı, hatlar kenarda kopmadan devam etmeli. Fazla ya da az gelirse Inspector'da `TilePalette` → Organik altıgen bölümünden `Organic Bend` ile `Organic Jitter` değerlerini değiştir. Değişiklik yeni oyunda geçerli olur.

## Bilinen sınırlar

- En büyük ayarlarda (titreme 0,2 + kıvrım 0,1) dar köşelerde ışıldamanın gönye ucu kenardan biraz uzağa (bant yarı genişliğinin ≈ 1,55 katı) çıkabiliyor; varsayılan değerlerde görünmüyor.
- Kenarlar gerçek eğri değil, tek kırılma noktalı. Daha yumuşak bir eğri için kenar başına daha fazla nokta gerekir (sonraya).

## Konsey (Şüpheci)

Doğrulananlar: dikişte bit eşitliği, kıvrım 0'da eski yol, seçimin komşuluk varsayımı, hat şeridinin iki dışbükey yarımı. İşlenenler: uç ayarlarda (titreme 0,2 + kıvrım 0,1) öteleme bozulursa çökmek yerine kıvrımsız şekle geri düşülüyor (12 tohum × ~1300 hücrede hiç gerekmedi); titreme 0 + kıvrım > 0 haritası testi; mesh testinde üçgen kenar ortaları da gövde içinde mi; eskimiş yorumlar. Kayıt: performans (fare hareketi başına ~170 hash) şimdilik kabul edilebilir.

## Testler

EditMode 384/384 yeşil. Yeni `OrganicBendTests` (16 test) şunları kapsıyor: paylaşılan orta noktanın bit eşitliği, kıvrımın sınırı ve iki yöne dağılması, kıvrımlı hücrede yer bulma ve kenar üstü seçim, sınırın hemen dışından sınır hücresine yapışma, yıldız biçimlilik doğrulaması, düz 12 noktalı şeklin 6 köşeli şekille aynı sonucu vermesi, görünümün kullandığı tüm yarıçaplarda öteleme, her parçanın eşit içe ötelenmesi, komşu kapılar, karo mesh'inin gövde içinde kalması ve örtüler. QA görüntüleri yeniden çekildi (2-varsayılan vb.; 0-duzenli karşılaştırma için kıvrımsız).
