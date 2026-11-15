# Teslim notu — Uyum ışıldaması ve sembol netliği (Parça 9 ardından görsel çalışma)

Tarih: 2026-11-15.

## Ne değişti

- **Uyum ışıldaması:** eldeki karoyu bir hücrenin üstünde tutarken, komşusuyla uyuşan her kenar yanar. Dorfromantik'te uyan kenarlar beyaz parlar; altısı da yanarsa yerleştirme kusursuzdur. Bizde 1-bit karşılığı: iki karonun arasındaki kenar çizgisinde siyah çerçeveli kalın beyaz bir çizgi. Hem açık hem koyu dilimlerde görünür, sembollerin üstüne binmez.
- Uyuşmayan kenar yanmaz; bu hata değil, yalnızca puan vermeyen kenardır. Kapalı (⊘) hücrede ışık yoktur.
- **Daire artık halka (○):** uzak zumda dolu daire, dolu kareyle karışıyordu. Halka hem kareden hem diğer sembollerden ayrı okunuyor.

## Ege nasıl dener

1. **MarsRomantik → Main sahnesini kur**, Play.
2. Karoyu başlangıç karosunun yanına getir: uyuşan kenarlarda beyaz çizgi yanmalı. Döndür (sağ tık): ışık yeni duruma göre değişmeli.
3. Kapalı (⊘) hücrede ışık olmamalı.
4. Uzaklaş (tekerlek): halka, kare, üçgen, artı ve şimşek birbirine karışmamalı.

## Test ve QA

- 190 EditMode testi geçti (2 yeni: ışık yalnızca uyumlu kenarlarda, kenar çizgisinde ve yukarı bakar; ışık hover edilen hücreyi izler, kapalı hücrede söner).
- Görüntü: `QA-Captures/8-isildama.png` (iki uyumlu kenar yanıyor), `3-en-uzak.png` (uzak zumda semboller).

## Bilinen sınırlar

- Işık sabit; Dorfromantik'teki gibi yanıp sönme ya da sesli geri bildirim yok (ses ve canlandırma ileriki parçalarda).
