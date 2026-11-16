# QA — Organik-1 (2026-11-16)

Görünür değişiklik yok; QA testle yapıldı.

| Kontrol | Nasıl | Sonuç |
|---|---|---|
| Bugünkü karo mesh'i değişmedi | 8 karonun köşe/üçgen parmak izi, değişiklikten **önceki** koddan (e3ca772) alındı, yeni kodla karşılaştırıldı | Birebir |
| Komşular köşeyi aynı görür | 61 hücre × 6 kenar, bit düzeyinde eşitlik | Geçti |
| Hash ve kayma platformdan bağımsız | Altın değerler PowerShell'de BigInteger ile bağımsız hesaplandı (reddetme yolu dahil) | Geçti |
| Dışbükeylik, en kısa kenar | Titreme 0,1 ve 0,2, 3 tohum, 91 hücre | Geçti |
| Kapı yönü kural yönünden sapması | 0,12'de ≤ 12°, 0,2'de ≤ 13,5° | Geçti |
| Fare seçimi | 3 titreme × 37 hücre × 10 rastgele iç nokta; ortak kenar üstündeki noktalar | Geçti |
| Taşma | Titreme 0,2, 3 tohum × 37 hücre × 7 karo: her köşe gövdede; tek bloklu 5 uzunluk × 6 başlangıç: sembol kendi dilimlerinde | İlk koşuda **2 gerçek hata** yakalandı (dar dilimde sembol taşması, kontur doğrusal ölçeklenmiyor), düzeltildi |

Görsel QA (QaCapture, 16:9 dışı oran, kaydırmada titreşim) Organik-2'de titreme açılınca yapılacak.