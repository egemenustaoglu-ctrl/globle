# Karo hissi: gezdirme, koyma, döndürme (2026-12-09)

Ege: "Karoları havada gezdirme, mouse ile yerleştirme ve döndürme eylemleri biraz daha smooth olmalı, ux tarafında ve kullanıcı deneyimi açısından iyileştirmeler için araştırma yap ve uygula."

## Bulgular

- Dorfromantik geliştiricileri: oyuncunun en sık yaptığı eylem en tatmin edici olmalı. Küçük animasyonlar ve sesler eyleme ağırlık katar. (Game Developer, "Sparking joy through tile placement in Dorfromantik".)
- Incelemeler konmayı "tok bir pop" ve masa oyunu hissiyle anlatıyor: düşüş + oturma + ses tek bir an.
- Izgaraya yapışan sürüklemede en sık şikayet, sınırda nesnenin iki konum arasında titremesi. Çözüm: eşik (histerezis); hedef ancak sınır belirgin aşılınca değişir.
- Bizde durum: el karosu hücreden hücreye ışınlanıyordu; sınırda gidip gelebiliyordu; konma doğrusal ve 0,14 sn; yeni karo birden beliriyordu. Park eden elin dönüşü de sıfırlanıyordu (küçük hata).

## Yapılanlar

1. **Yapışkan hücre.** İmleç şu anki hücrenin kenarını karo boyunun %15'inden az aşarsa el yerinde kalır (`FrontierPicker.TryNearestSticky`, `HoverStickiness`).
2. **Yüzey boyunca kayma.** El yeni hücreye 0,035 sn yarı ömürle kayar; gezegenin içinden değil, yüzeyi boyunca (küresel ara değer). 60°'den uzak sıçramada (klavyeyle Tab, öbür yüz) kaymaz, yerinde belirir. Boy değişimi (kapalı hücrede küçülme) de yumuşak.
3. **Hafif eğilme.** Taşınırken karo hareket yönüne en çok 7° eğilir, durunca düzelir. Reduce motion (Ambient motion kapalı) açıksa eğilmez.
4. **Belirme.** Ele gelen yeni karo 0,2 sn'de küçükten büyüyerek, hafifçe taşarak belirir.
5. **Döndürme nefesi.** Sembollerin kayışına ek olarak karo hafifçe küçülüp geri gelir: dönüş elle hissedilir.
6. **Konma.** Düşüş yerçekimi gibi ivmelenir (aynı 0,14 sn, sesler aynı anda), oturunca karo 0,16 sn hafifçe basılıp (yassılaşıp) toparlanır.
7. Park eden el kendi hücresinin dönüşüyle durur (eskiden dönüşü sıfırlanıyordu).

"Animations" kapalıysa hepsi anında olur; testler de anında görür.

## Test

560/560. Yeni testler: kayma ışınlanmaz ve yüzeyde kalır; uzak sıçrama yerinde belirir; eğilme sınırlı ve durunca düzelir, reduce motion'da yok; düşüş ivmelenir ve basılma söner; yapışkan seçim sınırın az ötesinde eski hücrede kalır.

**Açık:** Hareket durağan QA çekimlerinde görünmüyor; Play modunda hız (yarı ömür 0,035 sn), eğilme miktarı ve yapışkanlık (%15) denenmeli.
