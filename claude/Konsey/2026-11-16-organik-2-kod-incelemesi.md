# Konsey — Organik-2 incelemesi (2026-11-16)

Katılımcılar: Mimar, Şüpheci, Zanaatkâr, Görsel Tasarımcı. Kritik bulgu yok.

| Bulgu | Kim | Önem | Ne yapıldı |
|---|---|---|---|
| Titremenin iki doğruluk kaynağı (palet canlı, önbellekler anlık): oyun ortasında değişirse seçim ile görünen ayrışır, komşular köşe paylaşmaz | Mimar, Şüpheci, Zanaatkâr | Yüksek | MapView titremeyi Configure/ReleaseResources'ta dondurur; değişiklik yeni oyunda; testli |
| `Begin` önceki eli gizlemiyordu (yeni satır yüzünden) | Şüpheci | Orta | Begin RefreshHand'i gizlemeye zorlar; testli |
| Yapışma yolu düzenli merkeze göre: kenarı geçerken el sıçrar; test totolojikti | Şüpheci | Orta | Görünen çokgene uzaklıkla yapışma; kenarın hemen dışı testi |
| QaCapture paleti try/finally'siz 0'a çekiyor | Mimar | Orta | finally ile geri yüklenir |
| Konan karoya devredilen el mesh'ine el hâlâ bakıyor | Mimar | Orta | Devirde el filtresi boşaltılır; koy/geri al/üstüne gel testi |
| Hover'da ayırım testi yok (Organik-1'den ertelenen) | Zanaatkâr | Orta | 50 gidip gelme testi: aynı mesh, önbellek ≤ 2, şekil bir kez |
| Halka budaması sezgisel, O(n²), açık↔kapalı hücre iki önbellekte | Mimar, Zanaatkâr | Düşük | HashSet ile her önbellek kendi gösterilen kümesine göre budanır; testli |
| `GetTileMesh(tile, cell)` sahiplik sözleşmesi belirsiz; arama döngüsü tekrarı | Zanaatkâr, Mimar | Düşük | Belge: "bir sonraki çağrıya kadar geçerli, saklama"; `IndexOfHand` |
| Işıldama düzenli moda dönünce eski mesh | Mimar | Düşük | Sürüm her durumda anahtara girer |
| `WithRadius` oyunda istisna atabilir | Şüpheci | Düşük | 3 tohum × 127 hücre, uç yarıçaplar testi |
| Enerji toleransı yalnız 3 hücrede | Şüpheci | Düşük | 111 hücre; ayrıca boşluğun ortasına ≥ 0,02 uzaklık |
| Hücreye özel mesh önbelleği 3 sınıfta tekrar | Zanaatkâr | Orta | **Ertelendi:** bir sonraki örtüden önce `CellMeshCache` (Backlog) |
| Işıldama mesh'i her hücre değişiminde üretiliyor | Zanaatkâr | Düşük | **Bırakıldı:** küçük mesh, hücre başına bir kez; önbellek gerekmez |
| Şekil tohumu verilen kaynağın tohumundan değil, alandan | Mimar | Orta | **Belgelendi:** `Begin(ITileSource)` sahnedeki tohumu kullanır |
| Görsel: boşlukta yan yüz dama bandı kalınlığı değişiyor | Görsel Tasarımcı | — | Eğik kamerada prizma yan yüzü; organik kenar yönüyle değişir. Ege'ye soruldu |
| Görsel: zikzak sembolü eziyor, enerji karosu silueti, önizleme dokusu, küçük semboller | Görsel Tasarımcı | — | Organik öncesi de böyle (0-duzenli ile aynı); Backlog'a |
| En uzakta 2,6 piksel < 3 hedef; diş aralığı sabit değil | Şüpheci | — | Ege'nin ayarına bırakıldı / Teslim'de sınır olarak |