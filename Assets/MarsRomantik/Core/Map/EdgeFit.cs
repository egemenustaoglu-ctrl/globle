namespace MarsRomantik.Core.Map
{
    /// <summary>Bir kenarın, karşısındaki kenarla durumu (GDD bölüm 5 "Uyum").</summary>
    public enum EdgeFit
    {
        /// <summary>Kenar boş hücreye bakıyor: henüz ne uyumlu ne uyumsuz.</summary>
        Open = 0,

        /// <summary>Karşılıklı iki kenar aynı tipte (Nötr–Nötr ve hat–hat dahil).</summary>
        Match = 1,

        /// <summary>Karşılıklı iki kenar farklı element ya da Nötr: hata değildir, ceza yoktur; yalnızca puan vermez (birleşmez, kusursuzluğa sayılmaz).</summary>
        Mismatch = 2,

        /// <summary>Uyumsuzluğun bir yanı hat: hat kısıtı bozulur, yerleştirme reddedilir.</summary>
        TrackBlocked = 3,
    }
}
