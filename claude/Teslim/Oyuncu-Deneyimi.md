# Teslim notu — Oyuncu deneyimi turu (gözden geçirme B)

Tarih: 2026-11-17. Kaynak: [../Gozden-Gecirme-2026-11-17.md](../Gozden-Gecirme-2026-11-17.md) bölüm B.

## Ne değişti

- **İlk hamle ipuçları (B1):** ilk üç hamlede alt ortada tek satır: "Sağ tık: döndür · Sol tık: koy", "Skor: en düşük ihtiyaç", "Esc: menü · Z: geri al". Sonra kaybolur.
- **Darboğaz (B1):** dört ihtiyaç eşitken (oyun başı) darboğaz işaretlenmez; panel tamamen ters renk olmaz.
- **Enerji görünür (B2):** ihtiyaç satırında elektriğin payı: "Üçgen 12 (+4 enerji)".
- **Oyun sonu (B3):** skor büyük; "Darboğaz: Daire ve Üçgen"; "Konan karo 12"; "Kazanılan karo +n (kusursuz a · görev b)". Tekrarlanan bilgi kaldırıldı. Harita panelin arkasında görünmeye devam eder (QA çekimi yalnız arayüzü gösterir).
- **Görevler (B4):** etiketlerde tip ("Büyüt Üçgen 5/7", "Enerji Kare", "Bayrak Daire 3 kaldı"); panelde en çok 3 görev satırı; komşu etiketler üst üste binmez (yukarı kayar), panelin altında kalan etiket gösterilmez. Bayrak ifadesi panelde de "kaldı".
- **Metin netliği (B5):** "Alta gönder (5 hak)" / "Alta gönder (-1 karo)"; bildirim "Görev +5 karo", "Kusursuz +2 karo"; elde hat görevi "Hat uzat +2".

## Ege nasıl dener

Yeni oyun başlat: alt ortada ipucu, ilk hamlelerde değişmeli. Bir Şimşek eşleştir: ihtiyaç satırında "(+n enerji)". Görev al: etikette tip. Oyunu bitir: büyük skor, darboğaz ve kazanılan karo satırı.

## Bilinen sınırlar

- Yalnızca fare ipucu (klavye/dokunmatik yok).
- Panele çok yakın etiket gizlenebilir (1 px pay).
- Oyun sonunda haritayı tam görmek için panel küçültme ya da "haritaya bak" seçeneği sonraya.

## Testler

EditMode 347/347 yeşil (ipucu, oyun sonu satırları, enerji payı, etiket çakışması testleri yeni).