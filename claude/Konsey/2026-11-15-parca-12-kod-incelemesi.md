# Konsey oturumu — 2026-11-15 — Parça 12 (M2-1 Bloklar ve gruplar) kod incelemesi

**Tür:** kod incelemesi.
**Katılanlar:** Mimar, Zanaatkâr, Şüpheci. Başkanlık: oturumu yürüten ana asistan.
**Karar:** Mimar **geçer**, Şüpheci **geçer**, Zanaatkâr **şartlı geçer**. Hata bulunmadı. Şartlar kapatıldı.

## Kapatılan bulgular

| # | Önem | Kim | Bulgu | Sonuç |
|---|---|---|---|---|
| 1 | Orta | Zanaatkâr | Testteki baştan hesap, blokları uygulamanın kendi fonksiyonuyla buluyordu; blok hatası iki tarafta da aynı çıkıp gizlenebilirdi | Bağımsız blok hesabı (altı kenar üzerinde küçük birleşim) yazıldı; 7⁶ = 117.649 olası karonun hepsi karşılaştırılıyor; baştan hesap bunu kullanıyor |
| 2 | Orta | Zanaatkâr, Şüpheci | Geri almadan sonra artık blok kalması ve ``GetGroups`` sınanmıyordu | Her karşılaştırmada ``GetGroups`` haritadaki gruplarla birebir; geri almadan sonra blok sayısı da eski değerinde |
| 3 | Orta | Mimar | "Son konan karo hangisi" kuralı grupların içindeydi; M2-2'de hatlar da kendi kaydını tutunca iki yerde olurdu | Konuş sırasını harita tutuyor; gruplar yalnızca bildirim alıyor ve tutarlılığı denetliyor |
| 4 | Düşük | Mimar | Gruplar haritayı parametre olarak alıyordu (döngüsel bağımlılık) | Gruplar dolu hücreleri ve tipleri kendi kaydından okuyor |
| 5 | Düşük | Şüpheci | Gruplar güncellenirken hata çıkarsa karo haritada yarım kalırdı | Önce gruplar, sonra harita |
| 6 | Düşük | Zanaatkâr | Geri sarmada bilinmeyen alan sessizce yanlış yere yazılırdı | Alanlar açıkça; bilinmeyen alan hata verir |
| 7 | Düşük | Zanaatkâr | Gerçek oyun testi tek hamlede çoklu birleşmeyi garanti etmiyordu | Sayılıyor; en az bir kez olması şart |
| 8 | Düşük | Zanaatkâr, Şüpheci | Bayat yorum (ScoreRules); günlüğün kırpılmadığı yazılı değildi | Güncellendi |

## Sonraki parçalara taşınanlar (Mimar)

- **M2-5:** Yerleştirmeden önce değişimi haritayı değiştirmeden önizleme. ``OnPlaced`` ile aynı komşu döngüsünü kullanan, günlüğe yazmayan bir sorgu.
- **M3:** Bir hamlenin hangi grupları oluşturduğunu, birleştirdiğini, kapattığını bildiren kayıt (görevler kalıcı grup kimliği yerine bunu tüketir; grup kimliği birleşmede değişir).
- **M2-3/M2-4:** Toplamlar her hamlede gerekirse kökte artımlı tutulur (günlükle geri sarılır); Şimşek için "karodaki gruplar" sorgusu.
- **Şüpheci 4:** ``Find`` yol sıkıştırmasız; görünüm her karede çok sorarsa ölçülür.