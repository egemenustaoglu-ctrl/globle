# Teslim notu — Görev paneli, kenar başına sembol, temiz siyah-beyaz

Tarih: 2026-11-18. Ege'nin istekleri:
- "aktif görevler ekranın sağ üstünde … hep açık ve görünür olsun"
- "semboller yeterince temiz ve ayrışabilir değiller … yan yana iki üçgen birleşip daha büyük bir üçgen görünümüne ulaşmasın"
- "zemindeki kırçıllı görüntüyü kaldıralım … elektrik sembolü siyah, arka planı beyaz"
- "yan yana iki aynı tür varsa aralarındaki çizgi yok olsun, ama iki + da kalsın"
- "daha temiz siyah beyaz bir yapı … gözü çok yormasın"

## Ne değişti

- **Görev paneli (sağ üst):** "Active quests" başlıklı, oyun boyunca açık kutu. Eldeki karonun görevi ("Hand: …") ve haritadaki bütün açık görevler ilerlemesiyle (8'e kadar, fazlası "+n more"). Görev yokken "None yet". Sol üstte yalnızca skor ve ihtiyaçlar kaldı.
- **Kenar başına sembol:** Her kenarın sembolü kendi diliminde, hep aynı boyutta. Yan yana aynı tip kenarlar artık büyük tek bir sembolde birleşmiyor; altısı aynı karoda altı sembol var.
- **Dilim çizgileri:** Farklı tip iki dilim arasında (en az biri sembollüyse) ince siyah çizgi. Aynı tip komşular arasında çizgi yok. Organik karoda çizgi dilim sınırının kıvrımını izliyor, sembolün beyaz halesinin üstünden kesintisiz geçiyor.
- **Düz zemin:** Bütün dilimlerin üst yüzü düz beyaz. Minik sembol desenleri, regolit benekleri ve Şimşek'in koyu noktalı zemini kalktı. Şimşek de beyaz zeminde siyah sembol.
- **Dither yok:** Karo yanları düz siyah (önceden iki tonlu dama). Konulabilir hücre halkası düz beyaz çizgi (önceden noktalı). Görev kenarı vurgusu düz siyah kalın kenar (önceden gri dama); uyum ışıldaması beyaz çekirdekli kaldığı için ikisi karışmaz.

## Ege nasıl dener

1. Play → Play: sağ üstte "Active quests / None yet". Görevli karo koy: görev panelde belirmeli; eldeki karo görevliyse "Hand: …" satırı.
2. Yan yana iki aynı tip kenarı olan karoya bak: iki ayrı sembol, aralarında çizgi yok. Farklı tipler arasında ince çizgi.
3. En uzak ve en yakın zoom: zemin düz beyaz, kırçıl yok; semboller seçiliyor mu?
4. Şimşek kenarlar: beyaz zeminde siyah şimşek.

## Bilinen sınırlar / sorulacak

- Desenler (sembolden desen, Ege'nin 2026-11-15 kararı) artık çizilmiyor: tipi yalnızca sembol ve çizgiler gösteriyor. Shader'daki desenler yerinde, geri almak tek satır (`TileMeshBuilder.TopSurface`).
- Karo yanları siyah olduğu için karo siyah zeminde düz beyaz bir altıgen gibi görünüyor (kalınlık hissi azaldı). İstenirse yanlara ince beyaz alt çizgi eklenebilir.
- Organik karonun dar dilimlerinde sembol biraz küçülüyor (önceden de böyleydi).

## Testler

EditMode 440/440. Yeni: görev panelinin her zaman açık olması ve içeriği; kenar başına sembol (boyut bloğa göre büyümez, her sembol kendi diliminde); bütün üst yüzlerin düz kâğıt olması, Şimşek dilimi beyaz. Düzenli karo parmak izleri (OrganicHexTests) bilerek yenilendi.
