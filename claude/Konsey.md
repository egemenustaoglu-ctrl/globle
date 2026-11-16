# MarsRomantik — Konsey (v1)

Tarih: 2026-11-13. Ege'nin kararıyla kuruldu: bundan sonra tasarım kararları, kod ve tasarım dokümanları bu konseyde tartışılır ve karara bağlanır.

Konsey, her biri farklı bir mercekten bakan bağımsız ajanlardan oluşur. Amaç, tek bir bakış açısının kör noktalarını yakalamak ve kararı gerekçesiyle kayda geçirmektir.

## 1. Üyeler

**Kalıcı üyeler** — her tam oturuma katılır:

| Koltuk | Ajan tipi | Merceği | Bu projede baktığı şey |
|---|---|---|---|
| **Başkan** | `agentic-council:Steward` | Yönetim ve sentez | Gündemi hazırlar, görüşleri özetler, kararı yazar. Eşitlik dışında oy kullanmaz |
| **Stratejist** | `agentic-council:Strategist` | Değer, kapsam, öncelik | Bu karar oyunu kilometre taşına yaklaştırıyor mu? Kapsam şişiyor mu? |
| **Oyuncu Savunucusu** | `agentic-council:Advocate` | Oyuncu deneyimi | Cozy his korunuyor mu? Kural tek bakışta anlaşılıyor mu? Hayal kırıklığı yaratıyor mu? |
| **Mimar** | `agentic-council:Architect` | Sistem tasarımı | Veri modeli, kural çekirdeği, Unity mimarisi; kural kodlanabilir ve tek anlamlı mı? |
| **Zanaatkâr** | `agentic-council:Craftsman` | Kod kalitesi ve test | Test edilebilir mi? Kabul kriteri doğrulanabilir mi? Kod sade mi? |
| **Şüpheci** | `agentic-council:Skeptic` | Risk ve açıklar | Kural nasıl sömürülür? Hangi uç durumda kırılır? Denge nereden bozulur? |
| **Denge Tasarımcısı** | `general-purpose` (aşağıdaki görev tanımıyla) | Oyun ekonomisi | Deste ekonomisi, darboğaz dengesi, görev sıklığı, sayıların birbirine etkisi |

**Çağrılı üyeler** — yalnızca konu gerektirdiğinde:

| Koltuk | Ajan tipi | Ne zaman çağrılır |
|---|---|---|
| **İzci** | `agentic-council:Scout` | Dorfromantik ya da benzer oyunlarda emsal araştırması gerektiğinde |
| **Sanatkâr** | `agentic-council:Artisan` | Renk paleti, okunabilirlik, arayüz düzeni kararlarında |
| **Ayarcı** | `agentic-council:Tuner` | Büyük haritada performans ve grup takibi maliyeti konularında |
| **Vakanüvis** | `agentic-council:Chronicler` | Doküman yapısı ve tutarlılığı incelemelerinde |

**Denge Tasarımcısı görev tanımı:** "MarsRomantik'in oyun ekonomisi uzmanısın. Bir kuralı ya da sayıyı değerlendirirken şunlara bak: deste sürdürülebilirliği (kusursuz oranı + 5 × karo başına görev), dört ihtiyacın darboğaz dağılımı, yerleştirme kararının skora etkisi, baskın strateji oluşup oluşmadığı. Mümkünse küçük bir sayısal örnekle gerekçelendir. Sayıların denenmemiş başlangıç değeri olduğunu unutma."

## 2. Konsey ile roller arasındaki ilişki

| Kim | Ne yapar |
|---|---|
| **Ege** | Son söz. Her konsey kararını değiştirebilir ya da geri alabilir |
| **Konsey** | Tartışır ve karar verir: kurallar, sayılar, mimari, kod incelemesi, doküman içeriği |
| **PM** | Gündem maddesini hazırlar, konsey kararını dokümanlara işler |
| **Developer** | Kararı koda çevirir; mimari önerilerini konseye getirir |
| **QA** | Kararın uygulandığını doğrular; tanımsız kuralları PM üzerinden konseye taşır |

## 3. Yetki sınırı

**Konsey karar verir:**

- `claude/Proje-Plani.md` bölüm 9'daki açık sorular ve `claude/Karar-Kaydi.md`'deki varsayımlar.
- Denge sayıları ve `GameConfig` değerleri.
- Mimari, kod yapısı ve kod incelemesi sonuçları.
- GDD, backlog ve plan dokümanlarının içeriği ve kabul kriterleri.
- Kuralların tanımsız kalan uç durumları.

**Konsey karar veremez, Ege'ye götürür:**

- Karar kaydında "Ege'nin kararı" ya da "Ege'nin onayı" olarak geçen bir satırı değiştirmek.
- GDD'deki değişmez ilkelere (bölüm 2) aykırı bir öneri.
- Kapsamı büyüten eklemeler: yeni kenar tipi, yeni mod, yeni meta sistem, sanat ve ses.
- Hedef platform, motor ya da oyunun türünü değiştiren kararlar.

Bu durumlarda konsey karar yerine **tavsiye** yazar: seçenekler, önerilen seçenek, gerekçe, karşı görüş.

## 4. Oturum türleri

| Tür | Katılan | Ne zaman |
|---|---|---|
| **Tam oturum** | Yedi kalıcı üye, gerekirse çağrılı üye | Kural, sayı ya da mimaride gerçek bir yol ayrımı |
| **Kod incelemesi** | Başkan, Mimar, Zanaatkâr, Şüpheci | Developer bir işi bitirdiğinde, QA'den önce |
| **Doküman incelemesi** | Başkan, Stratejist, Oyuncu Savunucusu, Şüpheci | GDD ya da backlog'da önemli bir değişiklikten sonra |
| **Hızlı görüş** | Mimar, Oyuncu Savunucusu, Şüpheci | Küçük, geri alınması kolay kararlar |

Her oturum birden çok ajan çalıştırır. Bu yüzden tam oturum yalnızca gerçekten ayrışmaya açık kararlar için toplanır; tek doğru cevabı olan konular hızlı görüşle ya da doğrudan PM tarafından çözülür.

## 5. Karar usulü

1. **Gündem.** PM (ya da Başkan) tek bir karar sorusu yazar: soru, seçenekler, ilgili doküman bölümlerinin metni, varsa Ege'nin ilgili kararları. Üyeler proje dokümanlarına doğrudan erişemeyebileceği için gereken metin gündeme eklenir.
2. **Birinci tur: bağımsız görüş.** Her üye diğerlerini görmeden kendi merceğinden yanıt verir: önerdiği seçenek, en çok üç gerekçe, gördüğü en büyük risk, güven düzeyi (düşük, orta, yüksek).
3. **İkinci tur: itiraz.** Yalnızca görüşler ayrıştıysa yapılır. Başkan ayrışma noktalarını özetler; üyeler karşı görüşe yanıt verir ve oyunu korur ya da değiştirir.
4. **Karar.** Oy çokluğu. Eşitlikte Başkan oy kullanır. Şüpheci'nin "engelleyici" olarak işaretlediği bir risk (oyunun tıkanması, kuralın çelişmesi, sömürü) çözülmeden karar kesinleşmez.
5. **Kayıt.** Başkan tutanağı `claude/Konsey/<tarih>-<konu>.md` olarak yazar. PM kararı `claude/Karar-Kaydi.md`'ye "Konsey kararı" gerekçesiyle, oy dağılımı ve karşı görüşle birlikte işler; GDD, backlog ve plan güncellenir.
6. **Bildirim.** Ege'ye kısa özet verilir: ne karar verildi, neden, kim karşı çıktı. Ege itiraz ederse karar geri alınır.

**Kod incelemesinde** karar yerine bulgu listesi çıkar: her bulgu için önem (engelleyici, yüksek, orta, düşük), dosya ve satır, önerilen düzeltme. Engelleyici ve yüksek bulgular kapanmadan iş QA'e geçmez. İncelemeye giden metin, dosyaların tam içeriğini taşımalıdır; içerik eksik giderse üyeler inceleme yapmadan "geçemez" der.

## 6. Tutanak biçimi

```
# Konsey oturumu — <tarih> — <konu>
Tür: tam oturum | kod incelemesi | doküman incelemesi | hızlı görüş
Katılanlar: ...
Soru: ...
Seçenekler: A) ... B) ...
Görüşler: <üye> — <seçenek> — <gerekçe> — <risk> — <güven>
Ayrışma ve yanıtlar: ...
Karar: ... (oy: x–y)
Karşı görüş: ...
Ege'ye götürülen: var/yok
Güncellenen dokümanlar: ...
```

## 7. Oturumlar

| Tarih | Konu | Tür | Tutanak |
|---|---|---|---|
| 2026-11-13 | Beş açık soru: tam N görevleri, joker karo, konamayan karo, enerjisiz üretim, alta göndermenin geri alınması | Tam oturum, iki tur | `claude/Konsey/2026-11-13-ilk-oturum.md` |
| 2026-11-14 | Parça 1 (M0-0 Proje kurulumu) | Kod incelemesi | `claude/Konsey/2026-11-14-parca-1-kod-incelemesi.md` |
| 2026-11-14 | Parça 2 (M0-1 Altıgen koordinat sistemi) | Kod incelemesi | `claude/Konsey/2026-11-14-parca-2-kod-incelemesi.md` |
| 2026-11-14 | Parça 3 (M0-2 Karo veri modeli) | Kod incelemesi | `claude/Konsey/2026-11-14-parca-3-kod-incelemesi.md` |
| 2026-11-14 | Parça 4 (M0-3 Sonsuz harita) | Kod incelemesi | `claude/Konsey/2026-11-14-parca-4-kod-incelemesi.md` |
| 2026-11-14 | Parça 5 (M0-4 Karo görünümü) | Kod incelemesi | `claude/Konsey/2026-11-14-parca-5-kod-incelemesi.md` |
| 2026-11-14 | Parça 6 (M0-5 Döndürme ve yerleştirme, M0-6 Kamera) | Kod incelemesi | `claude/Konsey/2026-11-14-parca-6-kod-incelemesi.md` |
| 2026-11-14 | Mars teması kalksın mı, kenarlar sembolle mi ayrılsın (tavsiye, 7–0 C) | Tam oturum + Sanatkâr, tek tur | `claude/Konsey/2026-11-14-soyut-tema.md` |
| 2026-11-15 | Parça 6b (M0-7 Soyut 1-bit görünüm) | Kod incelemesi | `claude/Konsey/2026-11-15-parca-6b-kod-incelemesi.md` |
| 2026-11-15 | Parça 7 (M1-1 Tohumlu deste) | Kod incelemesi | `claude/Konsey/2026-11-15-parca-7-kod-incelemesi.md` |
| 2026-11-15 | Parça 8 (M1-2 Kenar uyumu ve hat kısıtı) | Kod incelemesi | `claude/Konsey/2026-11-15-parca-8-kod-incelemesi.md` |
| 2026-11-15 | Parça 9 (M1-3, M1-4) | Kod incelemesi | `claude/Konsey/2026-11-15-parca-9-kod-incelemesi.md` |
| 2026-11-15 | Parça 10 (M1-5, M1-6) | Kod incelemesi | `claude/Konsey/2026-11-15-parca-10-kod-incelemesi.md` |
| 2026-11-15 | Parça 11 (M1-7 Alta gönderme) | Kod incelemesi | `claude/Konsey/2026-11-15-parca-11-kod-incelemesi.md` |
| 2026-11-15 | Parça 12 (M2-1 Bloklar ve gruplar) | Kod incelemesi | `claude/Konsey/2026-11-15-parca-12-kod-incelemesi.md` |
| 2026-11-15 | Parça 13–14 (M2-2, M2-3, M2-4) | Kod incelemesi | `claude/Konsey/2026-11-15-parca-13-14-kod-incelemesi.md` |
| 2026-11-16 | Parça 15–16 (M2-5, M3-1) | Kod incelemesi | `claude/Konsey/2026-11-16-parca-15-16-kod-incelemesi.md` |
| 2026-11-16 | Parça 17 (M3-2, M3-3) | Kod incelemesi | `claude/Konsey/2026-11-16-parca-17-kod-incelemesi.md` |

**Uygulama notu:** Oturumlarda Başkanlığı oturumu yürüten ana asistan yapıyor; oy sahibi üyeler ayrı ajanlar olarak bağımsız görüş veriyor.
