# Konsey oturumu — 2026-11-14 — Parça 1 (M0-0 Proje kurulumu) kod incelemesi

Tür: kod incelemesi
Katılanlar: Başkan (oturumu yürüten ana asistan), Mimar, Zanaatkâr, Şüpheci
İncelenen: `.gitignore`, `.gitattributes`, `MarsRomantik.Core.asmdef`, `CoreAssembly.cs`, `MarsRomantik.Game.asmdef`, `GameAssembly.cs`, `MarsRomantik.Tests.EditMode.asmdef`, `ProjectSetupTests.cs`, boş klasörlerdeki `.gitkeep` dosyaları

**Süreç notu:** İlk turda dosya paketi üyelere eksik gitti (yer tutucu doldurulmamıştı); üçü de haklı olarak inceleme yapmadan "geçemez" dedi. Paket yeniden gönderildi; aşağıdaki bulgular ikinci gönderime aittir.

## Bulgular

| # | Önem | Dosya | Bulgu | Kim | Sonuç |
|---|---|---|---|---|---|
| 1 | Yüksek | `ProjectSetupTests.cs` | "Core Unity'ye referans vermiyor" testi yanlış pozitif verir: derleyici kullanılmayan referansı yazmaz, `noEngineReferences` kapatılsa da test geçer | Zanaatkâr (yüksek), Şüpheci ve Mimar (orta/düşük) | **Düzeltildi.** Test ikiye ayrıldı: asmdef dosyası okunup `noEngineReferences: true` ve boş `references` doğrulanıyor; `CompilationPipeline` üzerinden Core'un derleme referanslarında UnityEngine/UnityEditor DLL'i ve başka asmdef olmadığı doğrulanıyor |
| 2 | Orta | `.gitignore` | Kurallar depo köküne göre; `git init` yanlış klasörde yapılırsa Library ve Temp depoya girer | Mimar, Zanaatkâr | **Kapatıldı:** Ege'ye verilen adımlarda "Assets'in yanındaki klasörde" açıkça yazıldı; QA ilk commit'i kontrol eder |
| 3 | Orta | süreç | İlk commit Unity projeyi açıp `.meta` dosyalarını üretmeden yapılırsa `.meta`'lar eksik kalır | Mimar, Şüpheci | **Kapatıldı:** adım sırası: Unity'yi aç → derleme bitsin → testler yeşil → `git init` → `git status`'ta `.meta`'ları gör → commit |
| 4 | Orta | `.gitattributes` | `*.asset text` kuralı ikili `.asset` dosyalarını (LightingData vb.) bozabilir | Şüpheci | **Düzeltildi:** satır kaldırıldı, git türü kendisi algılar. Asset Serialization = Force Text doğrulandı |
| 5 | Düşük | `.gitattributes` | tga, exr, ogg, ttf, otf, blend için `binary` yok; UnityYAMLMerge tanımlı değil | Zanaatkâr, Şüpheci, Mimar | **Kısmen:** binary satırları eklendi. UnityYAMLMerge, git ayarı da gerektirdiği için ertelendi (sahne çakışması tek geliştiricide düşük risk) |
| 6 | Düşük | `.gitignore` | `.utmp/`, `.gradle/`, `*.stackdump`, `StreamingAssets/aa*` eksik | Zanaatkâr | **Düzeltildi** |
| 7 | Düşük–orta | `Assets/TutorialInfo`, `Readme.asset` | Şablondan kalan asmdef'siz editor kodu plan dışında, Assembly-CSharp-Editor üretiyor | Zanaatkâr, Şüpheci, Mimar | **Ege'ye bırakıldı:** dosya silme yetkim yok; Ege isterse Unity'den siler. Engel değil |
| 8 | Düşük | `Assets/MarsRomantik/Editor/` | asmdef yok; ilk editor script'iyle `MarsRomantik.Editor.asmdef` (yalnız Editor, Core ve Game'e referanslı) eklenmeli | Mimar, Şüpheci | **Not edildi:** Parça 19 (M4-1) |
| 9 | Düşük | `Tests/PlayMode/` | PlayMode asmdef henüz yok; eklenirken platform boş, referanslar Core, Game, TestRunner | Mimar | **Not edildi:** ilk PlayMode testiyle |
| 10 | Düşük | `ProjectSetupTests.cs` | `Assert.Pass` testi gereksiz | Zanaatkâr | **Tutuldu:** kabul kriteri "boş bir EditMode testi koşuyor" dediği için bilerek duruyor |

## Karar

Engelleyici bulgu yok; tek yüksek bulgu düzeltildi. Üç üye de "QA'e geçebilir" dedi (3–0).

Ege'ye götürülen: yok (yalnızca isteğe bağlı TutorialInfo silme adımı).
Güncellenen dokümanlar: `claude/Teslim/M0-0.md`, `claude/QA/M0-0.md`, `claude/Backlog.md`, `claude/Gelistirme-Parcalari.md`, `claude/Proje-Plani.md`.
