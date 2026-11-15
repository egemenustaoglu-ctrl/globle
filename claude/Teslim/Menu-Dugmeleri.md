# Teslim notu — Menü düğmeleri (Parça 10 ile 11 arası, Ege'nin isteği)

Tarih: 2026-11-15.

## Ne değişti

- Ekrandaki tuş ipuçları ("Esc menü   Z geri al", menüdeki "E oyunu bitir" vb.) kalktı; yerlerine **1-bit düğmeler** geldi.
- **Oyun sürerken (sol alt):** Menü, Geri al. Geri alınacak hamle yokken Geri al kapalıdır (noktalı çerçeve).
- **Menü:** başlık ve skor satırlarının altında alt alta Devam et, Oyunu bitir, Yeni oyun.
- **Oyun sonu:** skorun altında Yeni oyun.
- **Görünüş:** siyah içi, beyaz çerçeve, altta bir piksel kalın kenar (basılabilir görünür). Fare üstüne gelince renkler döner (beyaz içi, siyah yazı). Tüm kenarlar tam piksele oturur; yalnızca iki renk.
- Düğmenin ya da deste kutusunun üstündeyken el gizlenir ve tıklama haritaya karo koymaz.
- Kısayollar ekranda yazılmaz ama çalışmaya devam eder (Esc, Z, E, R).

## Ege nasıl dener

1. Play. Sol altta MENÜ ve noktalı çerçeveli GERİ AL görünmeli.
2. Fareyi düğmelerin üstüne getir: Menü beyaza dönmeli; kapalı Geri al dönmemeli.
3. Bir karo koy: Geri al açılmalı. Tıkla: karo geri kalkmalı, düğme yine kapanmalı. Düğmeye tıklarken arkadaki haritaya karo konmamalı.
4. Menü'ye tıkla: Devam et, Oyunu bitir, Yeni oyun. Her birini dene.
5. Oyun sonunda Yeni oyun ile yeniden başla.

## Testler

`Hud_Buttons_ReplaceTheKeyHints_AndDoTheSameJobs`, `Buttons_AreDrawnInTwoColours_OnWholePixels`; yazı tipi testi düğme etiketlerini de tarar. EditMode 203/203 yeşil. Görüntüler: `QA-Captures/9-arayuz.png`, `10-menu.png`, `7-oyun-sonu.png`.

## Denenmeyenler

Fareyle gerçek tıklama ve üstüne gelme: Ege Play'de denedi ve onayladı (2026-11-15).