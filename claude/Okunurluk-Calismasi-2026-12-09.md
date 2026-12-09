# Okunurluk ve anlaşılırlık çalışması (2026-12-09)

Ege'nin isteği: "anlaşılırlığı ve okunurluğu arttırma konusunda bir çalışma yap".

Yöntem: bütün QA ekranları (oyun içi, menü, eğitim, oyun sonu, görevler, eğik kamera) bugünkü kodla yeniden
çekildi ve 1080p'de tek tek incelendi. Ölçülebilen yerlerde kontrast hesaplandı. Play modunda ve telefonda
bakılmadı.

## Bu turda yapılanlar

| # | Sorun | Düzeltme | Commit |
|---|---|---|---|
| 1 | Eşleşen kenarlarda ışık perdesi karonun ve hat çizgisinin üstüne pus gibi düşüyordu | Perde yalnızca eşleşmeyen kenarlardan çıkıyor; bakış yataylaştıkça sönüyor; boyu 0.3 | `db05aaf` |
| 2 | Kıvrımlı dilimde sembol zemininden taşacak gibi duruyordu | Sembol çizilen dilimin en geniş yerine kayıyor, sınırdan en az 0.02 uzak | `c4cd876` |
| 3 | Oyun sonu / duraklatma ayrıntı satırları ("PLANET 13/96", "TILES PLACED 12") ve eğitim kartının ikinci satırı açık morla yazılıyordu: beyaz panelde ~2.5:1 kontrast | Yeni `MutedText` rengi: yazı renginin panele doğru az açılmışı, ~4.6:1 (WCAG AA sınırı 4.5:1). Satırlar hâlâ ikincil görünüyor | `98168f8` |
| 4 | Bölge bilgisi etiketi ("SQUARE PATCH · 6 SIDES · 4 OPEN") hücrenin ortasının 18 piksel üstüne konuyordu; anlattığı karonun sembollerini örtüyordu | Etiket hücrenin ekrandaki en yüksek köşesinin hemen üstünde; ekrandan taşmıyor | `ef2a4ea` |
| 5 | Tamamen nötr (beyaz) karolar boş yer gibi okunuyordu; el panelinde boş beşgen gibi duruyordu | Nötr dilime karoyla dönen çok soluk nokta deseni (yeni `NeutralDots` yüzeyi). Uzakta noktalar titremesin diye kâğıda karışır. Ege onayladı | `f6c2457` |

## Karar bekleyenler (Ege)

Bunlar görünümü ya da oyun dilini değiştirdiği için kendiliğimden yapmadım.

### B. Gezegendeki görev etiketleri küçük — öncelik orta

Görev rozetleri ("3", "10", "9" ve ikonları) 1080p'de yaklaşık 20 piksel yazı ve 12–14 piksellik ikonla
çiziliyor. Sağ üstteki görev listesi de dar. "Büyük arayüz" ayarı bunları büyütüyor mu kontrol edilmeli;
büyütmüyorsa rozetler de bu ayara bağlanabilir.

### C. Ekran dışı hedef oku açıklamasız — öncelik orta

Eğik kamera çekiminde ekranın solunda yeşil bir ▽ ok var (43-egik-kamera). Neyi gösterdiği (görev bölgesi mi,
sıradaki boş yer mi) üstünde yazmıyor. Okun yanına kısa bir etiket ya da görev ikonunun eklenmesi önerilir.

### D. Eğik kamerada ufka yakın karolar — öncelik düşük

Ufka yakın karolarda semboller çok basıklaşıyor ve okunmuyor. Bu, eğik perspektifin doğal sonucu. Uzak karolarda
sembolü kameraya doğru biraz dikleştirmek (billboard eğimi) mümkün ama görünümü değiştirir.

## Doğrulanamayanlar

- **MENU düğmesinin üstünde renkli leke**: 23-kucuk-gezegen ve 43-egik-kamera çekimlerinde sol alt köşede (MENU
  yazısının üstünde) ve sağ altta küçük, karo renginde lekeler var. Ekran köşesine düşen nesneleri listeleyen
  geçici bir kayıtla aradım, bir şey bulamadım. Çekime özgü olabilir (toplu modda fare 0,0 noktasında); Play
  modunda bakılmalı.
- Play modu, tarayıcı ve telefon: bu turdaki değişikliklerin hiçbiri oralarda denenmedi.

## Görüntüler

Nötr noktalar dört görünümde (tüm gezegen, eğik kamera, başlangıç karosu, yakın): `Builds\qa\notr-noktalar.png`.

`Builds\qa` ve `Builds\qa\gorunum` (aci-karsilastirma.png, sembol-yakin.png). Oyun içi çekimler de `Builds\qa`'da
(7-oyun-sonu, 39-bolge-bilgisi, 43-egik-kamera, 23-kucuk-gezegen, 13-gorevler, 29-gunluk-oyun).
