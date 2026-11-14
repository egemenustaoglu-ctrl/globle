# QA — M0 test planı

Tarih: 2026-11-14. Kapsam: Parça 1–6 (M0-0 … M0-6). Kural kaynağı `claude/GDD.md`, sözleşme `claude/Proje-Plani.md` 3.4.

## Yaklaşım

- Çekirdek (koordinat, karo, harita) EditMode testleriyle; her senaryo en az bir testle karşılanır.
- Görünüm, girdi ve kamera (Parça 5–6) elle oynamayla; Ege M0 sonunda oynar.
- Her hata tohum, hamle dizisi ve beklenen/gerçekleşen sonuçla raporlanır.

## Altıgen sözleşmesi senaryoları (Parça 2)

| # | Senaryo | Beklenen |
|---|---|---|
| H1 | (0,0)'ın altı komşusu, kenar sırasıyla | (1,0), (0,1), (−1,1), (−1,0), (0,−1), (1,−1) |
| H2 | Her i için karşı kenar | (i+3) % 6; iki kez uygulanınca i |
| H3 | i yönündeki komşunun (i+3) yönündeki komşusu | başlangıç hücresi |
| H4 | Bitişik kenarlar | i ile (i+1)%6; 5 ile 0 bitişik, 0 ile 3 değil |
| H5 | Hücre → dünya → hücre gidiş dönüşü | (0,0), negatif koordinatlar, (±1000, ∓1000) gibi büyük değerlerde aynı hücre |
| H6 | Dünya konumu formülü | x = boyut·√3·(q + r/2), z = −boyut·1,5·r; r artınca z azalır (ekranda aşağı) |
| H7 | Hücre sınırına çok yakın dünya noktası | en yakın hücreye yuvarlanır; komşu iki hücre arasında kararlı |
| H8 | Eşitlik ve sözlük anahtarı | aynı (q,r) eşit, farklı olan farklı; hash çakışması eşitliği bozmaz |

## Karo senaryoları (Parça 3)

| # | Senaryo | Beklenen |
|---|---|---|
| K1 | Yedi kenar tipinin her biri her kenara konabilir | model reddetmez |
| K2 | Altısı farklı, altısı aynı, tamamı Regolit, karışık karo | hepsi kurulabilir; karonun kendi tipi yok |
| K3 | Altı kenarı bant olan karo modelde | model kabul eder (engel yalnızca üretimde, Parça 7) |
| K4 | Saat yönünde bir döndürme | i'deki kenar (i+1)%6'ya geçer |
| K5 | Altı döndürme | başlangıç dizilişi |
| K6 | Döndürme orijinal karoyu değiştirmiyor mu (değer semantiği) | tasarıma göre belgelenir ve test edilir |

## Harita senaryoları (Parça 4)

| # | Senaryo | Beklenen |
|---|---|---|
| M1 | Yeni harita | (0,0)'da altı kenarı Regolit iniş modülü |
| M2 | Dolu hücreye yerleştirme | reddedilir, harita değişmez |
| M3 | Dolu komşusu olmayan hücreye yerleştirme | reddedilir |
| M4 | Dolu komşusu olan boş hücre, her dönüş | kabul edilir (bant kısıtı M1'de) |
| M5 | Negatif ve büyük koordinatlar | doğru çalışır |
| M6 | Sınır (konulabilir) hücre listesi | tam olarak dolu komşusu olan boş hücreler |

## Görünüm, girdi, kamera (Parça 5–6, elle)

- Yedi tipin rengi ayırt ediliyor; altısı farklı ve tek renkli karo doğru çiziliyor; bant şeritleri merkezde birleşiyor.
- Sağ tık saat yönünde 60°, sol tık yerleştirir; karo imleci izleyip en yakın boş komşu hücreye oturuyor.
- Konulabilir hücreler vurgulu; yerleştirince yeni karo ele geliyor.
- Kamera kaydırma ve sınırlı yakınlaştırma çalışıyor; kamera hareketi durumu değiştirmiyor.
- Cozy sözleşmesi: hamle yapılmadan hiçbir şey değişmiyor.
