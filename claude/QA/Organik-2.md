# QA — Organik-2 (2026-11-16)

| Kontrol | Nasıl | Sonuç |
|---|---|---|
| Düzenli örtüler değişmedi | Halka, ⊘, ışıldama (2), enerji (2) parmak izleri Organik-2 öncesi koddan | Birebir |
| Titreme 0'da harita bugünkü mesh'leri paylaşıyor | MapView testi | Geçti |
| Organik karo gövdede, karo kalkınca mesh bırakılıyor | MapView testi | Geçti |
| El önbelleği sınırlı, konan karo el mesh'ini devralıyor | 6 girdi, devir testi | Geçti |
| Koy/geri al/üstüne gel: yok edilmiş mesh gösterilmiyor, sızıntı yok | 5 tur | Geçti |
| Yeni oyunda önceki el gizleniyor | Konsey bulgusu (Şüpheci), testli | Düzeltildi |
| Seçim: görünen hücre; kenarın hemen dışı o hücreye yapışıyor | 4000 rastgele nokta + kenar dışı noktalar | Geçti |
| Örtüler hücre şeklini izliyor | 3 tohum × 37 hücre, titreme 0,2 | Geçti; enerji zikzağı köşede gövdeyi en çok 0,004 aşar, boşluğun ortasına ≥ 0,02 uzak |
| Paletteki titreme oyun ortasında değişirse | Yalnızca yeniden çizimde uygulanır | Testli |
| Görsel | `QA-Captures`: 0-duzenli / 2-varsayilan karşılaştırması, 1 en yakın, 3 en uzak, 4 tipler, 5 hat kısıtı, 8 ışıldama, 11 enerji, 12 oran 4:3 | Görsel Tasarımcı: organiklik bilinçli okunuyor, "hata" gibi değil; 0,12 kalsın |

Yapılamayan: kaydırmada titreşim (Play'de Ege), dikiş yakın planı (boşluk > 0 olduğundan dikiş yok).