# Konsey tutanağı — Parça 5 kod incelemesi (M0-4 Karo görünümü)

Tarih: 2026-11-14. Tür: kod incelemesi. Katılan: Mimar, Zanaatkâr, Şüpheci. Başkan: tutanağı yazdı, oy kullanmadı.

## Sonuç

**Şartlı onay, 3–0.** Engelleyici bulgu yalnızca shader derleme hatasıydı; düzeltildi. Şartların tamamı koda işlendi. İnceleme sırasında Windows, Unity'nin derleme aracını (`Bee.TinyProfiler2.dll`, hata 0x800711C7) engelliyordu; Ege engeli kaldırdıktan sonra kod derlendi, shader (derinlik geçişleri dahil) hatasız yüklendi ve testler 88/88 geçti. QA sonucu: `claude/QA/M0-4.md`.

## İncelenen

`Game/View` (TileGeometry, MeshBuffer, PrimitiveShapes, TilePalette, TileMeshBuilder, TileMeshLibrary, MapView, VertexColorUnlit.shader), `Game/Samples` (SampleMaps, SampleMapBootstrap), `Editor` (asmdef, MainSceneSetup), `Tests/EditMode` (asmdef, TileViewTests).

## Üyelerin doğruladıkları

- **Mimar:** kenar yönleri HexLayout ile altı yönde örtüşüyor; sarım Unity'nin ön yüzüyle uyumlu; görünüm kural kararı vermiyor; asmdef bağımlılık yönü doğru (Editor → Game → Core).
- **Zanaatkâr:** derlemeyi engelleyecek C# hatası bulmadı; testleri elle çalıştırdı, geometri testleri varsayılan palette doğru; şekiller en büyük ölçekte de dilimin içinde kalıyor; örnek haritada bant kenarları tutarlı.
- **Şüpheci:** ters ya da eksik görünen yüz yok; çerçeve, havuz ve çatıda z-fighting yok; rastgelelik, süre, `Update` ve kural kararı yok.

## Bulgular ve yapılanlar

| Önem | Bulgu | Kim | Yapılan |
|---|---|---|---|
| Engelleyici | Shader'da `SRGBToLinear` tanımsız (URP 17.3'te `Core.hlsl` onu içermiyor) | Mimar | Dönüşüm shader'ın içinde tanımlandı. Unity konsolunda hata kayboldu |
| Yüksek | Shader'da derinlik geçişi yok; Depth Priming ya da SSAO açıksa karolar kaybolabilir ya da lekelenir | Şüpheci, Mimar | `DepthOnly` ve `DepthNormals` geçişleri eklendi; shader derlendi. Depth Priming ya da SSAO açıkken etkisi ayrıca sınanmadı |
| Yüksek | `MainScene_Palette_AndMaterial_AreInTheProject` testi menü elle çalıştırılmadan kırmızı | Zanaatkâr, Mimar, Şüpheci | Test `Kurulum` kategorisine alındı; QA adımına "önce menüyü çalıştır" yazılacak. Sahnenin içeriğini (kamera, bileşenler) sınayan test eklenmedi |
| Orta | Palet değişince önbellekteki mesh'ler eski kalıyor | Mimar, Şüpheci | `Rebuild` mesh'leri de bırakıyor; testi eklendi. Canlı güncelleme (palet olayı) yok |
| Orta | Palette geçerli görünen ışık yönü `MeshBuffer`'da hata fırlatabiliyor | Mimar, Zanaatkâr | Palet her zaman geçerli, birim bir ışık yönü veriyor; testi eklendi |
| Orta | Eldeki karo önizlemesi için mesh'e erişim yok | Mimar | `MapView.GetTileMesh` eklendi |
| Orta | Menü ikinci çalıştırmada Main sahnesinin üstüne sormadan yazıyor | Şüpheci | Sahne varsa onay soruluyor |
| Orta | "1,2 ölçeğe kadar taşmaz" iddiası test altında değil | Şüpheci, Zanaatkâr | Ölçek 1,2 ve boşluk 0 ile 0,15 için test eklendi |
| Orta | `-nographics` koşusunda shader testi yanlış yere kırılabilir | Zanaatkâr | Grafik aygıtı yoksa test atlanıyor |
| Orta | Mesh'lerde `HideFlags.DontSave` Play'den çıkışta birikme riski taşıyor | Şüpheci | Bayrak kaldırıldı. Birikme olup olmadığına QA'de bakılmadı |
| Düşük | `sideShade` 1 olabiliyor; yan yüz üst yüzle aynı renge gelebilir | Zanaatkâr, Şüpheci | Üst sınır 0,9 |
| Düşük | Üst yüz renginin palet rengiyle birebir eşleşmesi float yuvarlamasına bağlı | Zanaatkâr | Tam ışıkta renk olduğu gibi döndürülüyor |
| Düşük | Güneş paneli direğin üstünde boşlukla duruyor | Şüpheci | Direk panelin altına kadar uzatıldı |
| Düşük | Bant şeridinin köşeleri merkezde komşu dilime taşıyor | Şüpheci | Göbek yarıçapı 0,17'den 0,22'ye çıktı |
| Düşük | Menü klasör yoksa hata verir; Build Settings sırasını her seferinde değiştiriyor | Mimar, Şüpheci | Klasörler oluşturuluyor; sahne listedeyse sırasına dokunulmuyor |
| Düşük | Her tipin şekli gerçekten o tipe mi ait, test yok | Zanaatkâr | Tip başına palet rengi testi eklendi |
| Düşük | Eskimiş yorumlar (`Frustum`, `Box`) | Zanaatkâr | Düzeltildi |

## Açık kalanlar

- **"Şekil ayarları paletten okunur" kriteri kısmen karşılanıyor (Zanaatkâr):** paletten renkler, kalınlık, boşluk, ölçek ve ışık okunuyor; şekillerin tek tek ölçüleri kodda sabit. Konsey bunu oylamadı. QA kapanışında karar verilecek: kriter "renkler ve şekil ölçeği" diye daraltılır ya da ölçüler palete taşınır.
- **Kaya çeşitlemesi kenar indeksine bağlı (Mimar, Zanaatkâr):** karo döndürülünce kayalar karoyla dönmez, yer ve boy değiştirir. Deterministik; Parça 6'da döndürme gelince gözle değerlendirilecek.
- **Işık almayan yan yüzler çok koyu olabilir (Şüpheci):** koyulaştırma sRGB'de yapılıyor. QA gözle baktı: yan yüzler koyu ama siyah değil, kalınlık okunuyor.
- **Kamera 55° eğik:** mimari sorun yok. Ege'nin "yukarıdan bakan ortografik kamera" kaydından sapma olduğu için Ege'nin onayı bekleniyor.
- **Harita yalnızca Play modunda çiziliyor;** editörde sahne boş görünür. Kabul edildi, QA notuna yazılacak.

## Sonraki parçalara notlar

1. Parça 6: ekran → hücre dönüşümü ışın–düzlem kesişimiyle yapılır; düzlem karonun üst yüzüdür (y = kalınlık · boyut), yoksa eğik kamerada yaklaşık 0,18 birim kayar.
2. Parça 6 ve 8: önizleme ve vurgu için shader'a renk tonu özelliği gerekir; `UnityPerMaterial` içinde tanımlanmalı.
3. Parça 8: bant kısıtı açık uçlara izin vermeli; yoksa örnek harita kurulurken hata verir.
4. Parça 9: `TilePlaced` olayı `MapView.SetTile`'a bağlanır; `SampleMapBootstrap` sahneden kaldırılır.
5. Parça 10: Play modunda `Destroy` kare sonuna ertelenir; çocuk sayısına değil `TileViewCount`'a bakılır.
6. Birkaç yüz karodan sonra parça birleştirme ya da instancing değerlendirilir.

## Usul notu

Zanaatkâr ve Şüpheci'nin ilk çalıştırması model kullanım sınırına takıldı; ikisi başka bir modelle yeniden çalıştırıldı. Zanaatkâr ve Şüpheci shader düzeltmesinden sonraki, Mimar önceki sürümü inceledi. Konsey incelemesinden sonra yapılan değişiklikleri (derinlik geçişleri dahil) hiçbir üye görmedi.
