# Konsey oturumu — 2026-11-16 — Parça 17 (M3-2 Kapatma görevi, M3-3 Hat ve Enerji görevleri) kod incelemesi

**Tür:** kod incelemesi.
**Katılanlar:** Mimar, Zanaatkâr, Şüpheci. Başkanlık: oturumu yürüten ana asistan.
**Karar:** Şüpheci **geçer**, Mimar ve Zanaatkâr **şartlı geçer**. Kodda hata bulunmadı. Üç kural sorusu Ege'ye götürüldü; şartlar kapatıldı.

## Ege'ye götürülen sorular ve kararlar

| Soru | Kim | Karar |
|---|---|---|
| Kapanmış, artık enerjilenemeyen grubun Enerji görevi | Mimar, Şüpheci | Düşer |
| "Blok enerjili değilse" şartının okunuşu (aynı hamlede bedava +5) | Mimar, Şüpheci | Enerji görevi yalnızca Şimşek taşımayan karoya |
| Bayraklar olasılıkta sayılsın mı | Şüpheci | Sayılsın |

## Kapatılan bulgular

| # | Önem | Kim | Bulgu | Sonuç |
|---|---|---|---|---|
| 1 | Yüksek | Zanaatkâr | Enerji tamamlanma testi her zaman erken dönüyordu (tohum Şimşek bloğunu seçiyordu); yol hiç sınanmıyordu | Test baştan yazıldı: başka bir karonun Şimşek eşleşmesiyle grup enerjilenir, görev tamamlanır |
| 2 | Orta | Zanaatkâr | Hat hedefinde kapalı hatların sayılmaması sınanmıyordu | Test eklendi |
| 3 | Orta | Zanaatkâr | Kapalı grupta doğan bayrağın hemen ödenmesi ve hat bayrağı sınanmıyordu | İki test eklendi |
| 4 | Düşük | Zanaatkâr | %20 Enerji ve %50 bayrak oranları yalnız uç değerlerde sınanıyordu | 2000 tohumlu iki oran testi |
| 5 | Düşük | Zanaatkâr | Geri alma testi bayrağın doğduğunu doğrulamıyordu | Bayrak %100 ve doğduğu sınanıyor |
| 6 | Düşük | Şüpheci | Panelin en dar genişliği en uzun satıra göre değildi | "Bayrak Şimşek 99 açık" ile ölçülüyor |
| 7 | Düşük | Zanaatkâr | Backlog başlıkları ve yazım hatası | Güncellendi |

## Sonraya kalanlar

- **M3-4 (Mimar):** görev işaretleri hücre başına yığın; "grubun açık kenarları" ve "hattın açık uçları" çekirdek sorguları (Backlog M3-4'e yazıldı).
- **Mimar 4:** ``TrackNetwork.GetLines`` her çağrıda liste ayırıyor; M4 botunda gerekirse tamponlu biçim.
- **Zanaatkâr 8:** kodda ``QuestKind.Close``, metinde "Bayrak"/"Kapatma"; enum belgesinde eşleme var, şimdilik kabul.
- **Ege bilsin (Şüpheci 4, Mimar 3):** hedefe ulaşıp aynı hamlede kapanan grup %50 olasılıkla +10 verir; birden çok bayrak birikmiş büyük bir grubun kapanışı tek hamlede +15–20 verebilir. M4 bot benzetimi deste büyümesini ölçmeli.