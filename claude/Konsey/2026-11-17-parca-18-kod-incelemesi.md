# Konsey — Parça 18 (M3-4) kod incelemesi (2026-11-17)

Katılımcılar: Mimar (Zanaatkâr gözüyle test kalitesi dahil), Şüpheci. Kritik yok.

| Bulgu | Kim | Önem | Ne yapıldı |
|---|---|---|---|
| Uzak görünümde etiketler boş sınır hücrelerini örtüp karo koymayı engelliyor | Şüpheci | Yüksek | Etiketler tıklamayı engellemez (varsayım, Ege'ye soruluyor) |
| Vurgu kamera kayarken her karede baştan kuruluyor | Mimar, Şüpheci | Yüksek | Vurgu yalnızca üzerine gelinen görev ya da harita sürümü değişince kurulur |
| Geri almada vurgu bayat kalıyor (anahtar haritayı içermiyordu) | Mimar, Şüpheci | Yüksek/Orta | Harita sürümü (hamle, dolu hücre, görev sonucu sayısı) |
| int hash anahtarı çakışabilir; el görevi anahtarı eksik | Şüpheci | Düşük | Hash yerine durum listesi karşılaştırması (görev, tür, ilerleme, hedef, çapa) |
| Etiket kayarken 1 px titriyor; bir kare geride | Mimar | Orta | Çapa texel'e oturtulmuş kamerayla, LateUpdate'te |
| Piksel ekran kapalıyken etiket yanlış yerde | Mimar, Şüpheci | Orta | Etiket üretilmez |
| Her karede kutulanmış enumerator | Şüpheci | Orta | for-index |
| Begin sonrası eski görev kimliğiyle vurgu | Şüpheci | Düşük | Attach'ta etiket ve vurgu sıfırlanır |
| Arayüz harita nesnesine AddComponent yapıyor | Mimar | Orta | Vurguyu PlacementController kurar |
| Testte anlamsız filtre; uç aynı hatta mı denetlenmiyor | Mimar | Düşük | Düzeltildi |
| HudView büyüdü; etiket ayrı bileşen olmalı | Mimar | Orta | **Ertelendi** (Backlog) |
| Komşu etiketler çakışıyor, ekran dışı kırpılıyor | Mimar, Şüpheci | Düşük | **Bilinen sınır** |
| HudView testi yok (geri alma, duraklatma, engelleme) | Şüpheci, Mimar | Orta | **Ertelendi:** kamera ve piksel ekran gerektiriyor; QA görüntüsü ve Play denemesiyle |
| GetOpenEdges her çağrıda haritayı sıralıyor | Mimar | Düşük | Vurgu artık nadiren kuruluyor; kabul |