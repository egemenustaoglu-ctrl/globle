# Denge ayarı (Backlog M4-2) — 2026-11-17

Kaynak: [Simulasyon-Raporu.md](Simulasyon-Raporu.md) (8000 oyun) ve aşağıdaki varyant deneyi (her satır 400 oyun, aynı tohumlar). "Uyumcu" bot gerçek oyuncuya en yakın bot (uyumlu kenar ve kusursuz arar); "Rastgele" alt sınır.

| Varyant | Uyumcu skor | Rastgele skor | Uyumcu uzunluk | Uyumcu hat görevi | Görev/karo |
|---|---|---|---|---|---|
| Taban (deste 40, görev %15, hat tabanı 3) | 45,5 | 23,7 | 62,4 | %10,3 | 0,049 |
| Hat tabanı 2 | 46,2 | 23,7 | 63,1 | %24,4 | 0,050 |
| Hat tabanı 1 | 46,8 | 24,0 | 63,8 | %47,2 | 0,052 |
| Görev %25 | 59,2 | 24,6 | 76,2 | %14,2 | 0,069 |
| Görev %25, ×0,8 | 55,6 | 24,4 | 72,4 | %15,0 | 0,065 |
| Büyütme tabanı 3 | 47,1 | 24,2 | 63,9 | %11,0 | 0,052 |
| Enerji %150 | 41,1 | 23,5 | 61,7 | %10,3 | 0,047 |
| Enerji %250 | 48,8 | 23,7 | 62,4 | %9,6 | 0,049 |
| Deste 50 | 61,5 | 30,4 | 78,5 | %12,2 | 0,047 |
| Görev ödülü 4 | 40,7 | 23,2 | 57,5 | %10,6 | 0,049 |

## Kararlar (Ege onayladı, 2026-11-17)

1. **Hat görevi tabanı 3 → 2.** Tabanda hat görevi uyumcu botta bile %10 tamamlanıyor, rastgelede %0; %76'sı oyun sonunda açık kalıyor. 2'de %24 (yeni raporda %30), 1'de rastgele bot bile %29 tutturuyor (fazla kolay). Görevi gerçekten kovalayan oyuncu daha yükseğini yapar.
2. **Görev olasılığı %15 → %20.** Görevler iyi oyunu ödüllendiren ana kaldıraç (ödül karosu → daha uzun oyun → daha yüksek skor): %25'te uyumcu/rastgele farkı ×1,92'den ×2,41'e açılıyor ama oyun ortalama 62'den 76 karoya uzuyor. %20 aradaki değer (yeni raporda uyumcu 53,5, uzunluk 69,8; fark ×2,2).
3. **Değişmeyenler:** deste 40 (oyun uzunluğu zaten kusursuz ve görevlerle uzuyor), enerji %200 (kararın doğrudan tek kaldıracı; %150'de skorun elektrikten gelen payı %16→%10), büyütme tabanı 4, ödül 5, ücretsiz alta gönderme 5 (konamayan karo %0 olduğu için botlar bu hakkı kullanmıyor; ölçülemedi), bayrak %50, enerji görevi %20.

## Açık tasarım sorusu

Elektrik dışında yerleştirme skoru doğrudan etkilemiyor: bir tipin üretimi o tipteki kenarların toplamı. Beceri ancak kusursuz/görev ödülü karolarıyla (daha uzun oyun) skora geçiyor. Grup büyüklüğünün doğrudan ödüllenmesi (örn. büyük gruba üstel üretim) bir kural değişikliği olur; Ege'ye soruldu.

## Sonradan (Ege'nin kararı, 2026-11-17)

Hat görevi hedefi görevin kendi hattına göre (elde +2, konunca hat uzunluğu + 2). Yeni raporda uyumcu bot hat görevini %19,8 tamamlıyor (en uzun hatta göre hedefte %30'du: yeni kural hattı gerçekten uzatmayı istiyor; botlar hat kovalamıyor). Skor kuralı şimdilik aynı; Play denemesinden sonra yeniden bakılacak.

## Paket G (Ege onayladı, 2026-11-17)

Denge laboratuvarının ([Denge/Denge-Analizi.md](Denge/Denge-Analizi.md)) önerisi uygulandı: deste 40 → 45, deste dengesi %50 (yeni), görev ödülü 5 → 4, bayrak olasılığı %50 → %25. Kural sürümü 4. Ayrıntı ve yeni taban raporu: [Denge/Denge-Raporu.md](Denge/Denge-Raporu.md). Açık kalan: Enerji görevi zor, bayrak görevi kolay (kural kararı bekliyor).

## Kural paketi 1 (Ege onayladı, 2026-11-17)

Enerji görevi: grubun karosunda herhangi bir Şimşek kenarı yeter; bayrak ödülü 2. Kural sürümü 5. Gerekçe ve sayılar: [Denge/Denge-Analizi.md](Denge/Denge-Analizi.md).

## Eğri paketi (Ege onayladı, 2026-11-17)

Hat görevi tabanı her 80 karoda, Büyütme tabanı her 40 karoda +1. Kural sürümü 6. Gerekçe: [Denge/Denge-Analizi.md](Denge/Denge-Analizi.md), Seviye akışı bölümü.
