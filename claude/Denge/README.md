# Denge laboratuvarı

Oyunun dengesini (görevler, gelen karolar, ödüller, enerji…) botlara binlerce oyun oynatarak ölçen araç. Her senaryo bugünkü ayarların üstüne birkaç değişiklik yazar; bütün senaryolar ve botlar **aynı tohumlarla** (aynı destelerle) oynar, karşılaştırmalar eşlidir. Aynı dosya her zaman aynı raporu verir (süre hariç).

## Çalıştırma

En hızlı yol, Unity açmadan, komut satırı (dotnet SDK gerekir):

```bash
dotnet run --project Tools/DengeLab -c Release
```

Seçenekler:

| Seçenek | Anlamı |
|---|---|
| `--senaryolar dosya` | Senaryo dosyası (varsayılan `claude/Denge/Senaryolar.ini`) |
| `--yalniz ad1,ad2` | Yalnızca bu senaryolar (taban karşılaştırma için hep eklenir) |
| `--oyun N` | Bot başına oyun sayısını ezer (hızlı deneme: `--oyun 100`) |
| `--rapor dosya.md` | Rapor yolu (varsayılan `claude/Denge/Denge-Raporu.md`) |
| `--csv dosya.csv` | Oyun başına satır (varsayılan `DengeCiktilari/Denge-Oyunlari.csv`, git'e girmez) |
| `--taban ad` | Δ sütununun karşılaştırıldığı senaryo (varsayılan `taban`) |
| `--is N` | İş parçacığı sayısı (varsayılan çekirdek sayısı) |
| `--siki` | Uyarı da başarısızlık sayılır |

Çıkış kodu: 0 hiçbir denetim kalmadı; 1 en az bir denetim kaldı; 2 dosya ya da ayar hatası. 42 senaryo × 3 bot × 1000 oyun ≈ 3 dakika (16 çekirdek).

Unity'den: **MarsRomantik → Denge laboratuvarı** (bütün senaryolar ya da hızlı: 100 oyun). Unity sürümü temel ayarları `GameConfig.asset`'ten okur; komut satırı `GameConfig.Default`'tan. İkisinin aynı olduğunu bir test denetler (`ProjectConfigAsset_EqualsCoreDefaults`).

## Senaryo dosyası

```ini
[genel]                 # bütün senaryoların varsayılanı
oyun = 1000             # bot başına oyun
tohum = 1000            # ilk tohum (oyunlar tohum, tohum+1, …)
botlar = Rastgele, Uyumcu, Planlayici

[taban]                 # bugünkü ayarlar (değişiklik yok)
aciklama = …

[gorev-25]              # yalnızca farkı yaz
gorevOlasilik = 25
```

Ayar anahtarları: `deste`, `tipSayisiAgirlik` (0,1,2,3,4+ tipli karo; 5 sayı), `tipAgirlik` (Nötr,Daire,Üçgen,Kare,Artı,Şimşek,Hat; 7 sayı, Nötr 0), `bolunme`, `hatKenarEnAz`, `hatKenarEnCok`, `altaGonderme`, `enerji`, `gorevOlasilik`, `gorevAzalma`, `buyutmeTaban`, `buyutmeAdim`, `gorevOdul`, `hatGorevTaban`, `hatGorevAdim`, `enerjiGorev`, `bayrak`, `desteDengesi`. Yazım hatası, bilinmeyen anahtar, geçersiz değer ya da tekrar eden bölüm satır numarasıyla reddedilir; yanlış ayarla sessizce rapor üretilmez.

## Botlar

- **Rastgele:** konabilecek yerlerden rastgele biri. Alt sınır.
- **Uyumcu:** en çok uyan kenarı arar, eşitlikte skoru en çok artıranı.
- **Planlayıcı (ana bot):** Uyumcu'nun en iyi 12 seçeneğini gerçekten koyup geri alır; desteye en çok karo kazandıranı (kusursuz + görev), sonra açık görevlerde en çok ilerleyeni seçer. Görevleri kovalayan iyi oyuncunun yakını.
- (Eski raporla uyum için Açgözlü ve Açgözlü-elektriksiz de seçilebilir.)

Sınırlar: botlar alta göndermeyi yalnızca karo hiçbir yere konamıyorsa kullanır (insan kötü karoyu da gönderir); Planlayıcı tek hamle ileri bakar.

## Denetimler

Her senaryo için ana bot üzerinden; GEÇTİ / UYARI / KALDI. Eşikler `Assets/MarsRomantik/Core/Sim/BalanceLab.cs` → `BalanceTargets`.

| No | Denetim | Geçti |
|---|---|---|
| D1 | Darboğaz adaleti: her ihtiyaç oyunların bu kadarında en düşük | %17–%33 |
| D2 | Beceri farkı: Planlayıcı / Rastgele skor | ≥ ×1,6 |
| D3 | Deste şansı: aynı destede Rastgele ↔ Planlayıcı skor r² | ≤ 0,40 |
| D4.1–4 | Büyütme, Hat, Enerji, Bayrak görevi tamamlanma | %30–%85 |
| D5 | Anında (bedava) tamamlanan görev, bayrak hariç | ≤ %10 |
| D6 | Hiçbir yere konamayan karo | ≤ %0,5 |
| D7 | Erken çöküş (skor < ortancanın %40'ı) | ≤ %2 |
| D8 | Kaçak uzama (%99 dilim oyun uzunluğu / deste) | ≤ ×3 |
| D9 | Görev sıklığı (10 karoda doğan görev) | 0,5–2,0 |
| D10 | Skor tutarlılığı (σ / ortalama) | ≤ 0,35 |
| D11 | Hat kısıtı (hiçbir dönüşte konamayan sınır hücresi) | ≤ %15 |
| D12 | Zorluk eğrisi: geç oyunda (51–80. karo) doğan Büyütme ve Hat görevi başarısı | ikisi de ≥ %35 |

Her senaryoda ayrıca bir **evre tablosu** var (Açılış 1–10, Erken 11–25, Orta 26–50, Geç 51–80, Uzun 81+): ulaşan oyun oranı, hamle başına seçenek, kapalı sınır, 10 hamlede skor ve kazanılan karo, görevin doğduğu evreye göre görev başarısı; ve tohum zorluğu (skoru ortancanın %60'ından düşük oyun).

## Yeni senaryo eklemek

1. `Senaryolar.ini`'ye bir bölüm ekle (yalnızca farklı ayarlar).
2. `dotnet run --project Tools/DengeLab -c Release -- --yalniz yeni-ad --oyun 300` ile hızlı bak.
3. Beğenirsen bütün dosyayla tam koşu; rapor `claude/Denge/Denge-Raporu.md`.

Bulguların yorumu ve öneriler: [Denge-Analizi.md](Denge-Analizi.md).
