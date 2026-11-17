# Konsey — Parça 19 (M4-1) simülasyon incelemesi (2026-11-17)

Katılımcı: Şüpheci.

| Bulgu | Önem | Ne yapıldı |
|---|---|---|
| Skor yerleştirmeden bağımsız (elektrik hariç); elektriksiz açgözlü fiilen rastgele | Kritik (tasarım) | Rapora bulgu olarak yazıldı, testle kilitlendi; **Ege'ye soruluyor**. Uyumcu bot eklendi: uyum yoluyla (kusursuz → ek karo) yerleştirme skoru ×1,96 etkiliyor |
| Kusursuz %0 gerçek ama alt sınır (hiçbir bot uyum aramıyordu) | Yüksek | Uyumcu bot: %11,5 |
| Hat görevi hedefi en uzun hatta göre; açık kalan/düşen ayrımı yok; kullanılmayan değişken | Yüksek | Ayrı sütunlar; değişken silindi. Hedef kuralı **Ege'ye soruluyor**, taban Parça 20'de ayarlandı |
| Hat kısıtı ölçüsü mutlak sayı | Orta | Sınır hücresine oran |
| Enerji payı yanlış paydaya bakıyor | Orta | Karşı-olgusal ölçü eklendi: (skor − elektriksiz skor) / skor |
| Eşli olmayan karşılaştırma; darboğaz eşitlikte Daire'ye yanlı | Düşük | Bütün botlar aynı tohumlar; eşitlik paylaştırılır |
| Eksik testler | — | Elektriksiz = rastgele, rapor belirlenimci, darboğaz payları |
| `System.Random` Mono/.NET farkı riski | Düşük | **Bırakıldı:** yalnızca simülasyonda; aynı makinede belirlenimci |