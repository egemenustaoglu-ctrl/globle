# Teslim notu — Görev efektleri, açılış, oyun sonu, QUEST FINISHER

Tarih: 2026-11-18. Ege'nin isteği: görev tamamlanınca dalga ve karo sayacının "bloblanması"; oyuna başlarken ve kaybederken animasyon; görevi bitirecek hamlede, tıklamadan önce "QUEST FINISHER!" yazısı ve efekti.

## Ne değişti

- **QUEST FINISHER (tıklamadan önce):** Eldeki karo bir hücrenin üstündeyken, o hücreye o dönüşle konursa bir görev tamamlanacaksa:
  - karonun altında büyük, ters renkli (beyaz kutu, siyah yazı), çift çerçeveli "QUEST FINISHER!" etiketi hafifçe zıplar;
  - sağ üstteki görev panelinde bitecek görevin satırı ters renge döner (hangi görev olduğu görünür);
  - alt şerit "Quest finisher! +n tiles" yazar (kusursuz ödülü de dahil).
  Hesap gerçek hamleyle aynı: karo denenip görevler değerlendirilir, sonra her şey geri sarılır (harita, görevler, deste değişmez).
- **Görev tamamlanınca:** Karo indikten sonra o karodan başlayıp halka halka bütün karolardan bir dalga geçer: her karo önce yukarı kıpraşır, sonra az aşağı iner ve söner. Dalga bitmeye yakın deste kutusundaki sayı şişer, ters renge döner, zıplar; üstünde "+n" yükselip kaybolur.
- **Oyun başı (Play / New game):** Kamera uzaktan ve kuzeyden başlangıç görünümüne süzülür (1,1 sn), başlangıç karosu gökten sekerek iner. Ardından kutular yerine kayar: üsttekiler yukarıdan, alttakiler aşağıdan.
- **Oyun sonu:** Son konan karodan yayılan yavaş bir çöküş dalgası karoları aşağı çöktürüp geri getirir. Ardından "Game over" kutusu yukarıdan sekerek iner.
- Ayarlar → Animations kapalıyken bunların hiçbiri oynamaz. QUEST FINISHER etiketi ve panel vurgusu yine görünür, yalnızca zıplamaz.

## Ege nasıl dener

1. Play: kamera süzülüyor, karo iniyor, kutular kayarak geliyor mu?
2. Görevli bir karoyu hedefe bir karo kala bırak. Sonraki karoyu görevi bitirecek yere götür: "QUEST FINISHER!" çıkmalı, paneldeki satır ters renge dönmeli. Döndürünce (bitirmiyorsa) kaybolmalı.
3. Koy: dalga bütün haritadan geçmeli, sayaç zıplayıp "+n" göstermeli.
4. Oyunu bitir (son karo ya da Menu → End game): çöküş dalgası, sonra kutu iniyor mu?
5. Settings → Animations: Off. Hepsi anında olmalı.

## Bilinen sınırlar

- Dalga sırasında enerji zikzağı ve görev vurgusu gibi karo üstü işaretler karoyla birlikte oynamaz (yarım saniyelik bir kayma).
- Oyun sonu kutusu inerken düğmelere tıklanırsa tıklama kutunun son yerine göre değerlendirilir (0,7 sn).
- Görevli karolar artık her tıklamadan önce bir kez denenip geri sarılıyor. Büyük haritada imleç her hücre değiştirdiğinde bir hamle maliyeti var. Ölçülmedi.

## Testler

EditMode 446/446. Yeni: görev önizlemesi (doğru görevi bulur, ödülü verir, oyunu değiştirmez, ardından gerçek hamle aynı sonucu verir; uzak hücre bitirmez); dalga, çöküş ve iniş eğrileri; altıgen uzaklığı; testlerde ve Animasyonlar kapalıyken etkiler oynamaz. QA: yeni 17-quest-finisher.
