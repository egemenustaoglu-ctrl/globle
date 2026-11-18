# Teslim notu — Oyun İngilizce

Tarih: 2026-11-18. Ege'nin isteği: "oyunu ingilizce yap, terimleri de daha mantıklı kelimelere çevir."

## Ne değişti

Oyundaki bütün yazılar İngilizce (menüler, HUD, görevler, ipuçları, oyun sonu, rekorlar, ayarlar). Kod ve belgeler Türkçe kalır. Piksel yazı tipinde büyük harf artık İngilizce kuralla (`i → I`); `=` glifi eklendi ("Score = your lowest need").

## Terim tablosu

| Eski (TR) | Yeni (EN) | Neden |
|---|---|---|
| Skor | Score | |
| Kalan (karo) | Tiles | Destede kalan karo sayısı |
| Daire / Üçgen / Kare / Artı / Şimşek / Hat / Boş | Circle / Triangle / Square / Plus / Bolt / Rail / Blank | |
| Büyüt X N+ | Grow X N+ | |
| Hat uzat / Hat | Extend rail / Rail | "Track" yerine "Rail": çizgi raya benziyor |
| Enerji X | Power X | |
| Bayrak X (n kaldı) | Close X (n open) | Görev açık kenarları kapatmak; "bayrak" ne yapılacağını söylemiyordu |
| Elde … | Hand: … | |
| Kusursuz! +n karo / Uyum m/n | Perfect! +n tiles / Match m/n | |
| Alta gönder | Skip tile | Karoyu destenin altına yollamak |
| Darboğaz | Bottleneck | |
| Rekorlar / Yeni rekor! | High scores / New high score! | |
| Duraklatıldı | Paused | |
| Oyunu bitir / Yeni oyun / Ana menü / Devam et | End game / New game / Main menu / Resume | |
| Uyum satırı (ayar) | Match line | |
| Tekerlek: Yakınlaş/Döndür | Mouse wheel: Zoom/Rotate | |

## Testler

EditMode 438/438. Metin bekleyen testler İngilizce dizgilere güncellendi. QA: 9-arayuz, 13-gorevler, 14–16 menüler; uzun satırlar ("Rules v6 (new table when the balance changes)", ipucu satırı) sığıyor.
