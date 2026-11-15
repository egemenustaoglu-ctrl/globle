using System;
using MarsRomantik.Core.Hex;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Tiles;

namespace MarsRomantik.Core.Play
{
    /// <summary>
    /// M0 yerleştirme oturumu: harita, eldeki karo ve dönüşü. Oyuncunun iki eylemi vardır: eldeki
    /// karoyu döndürmek ve bir hücreye koymak. Kural kararını harita verir; oturum yalnızca eli
    /// yönetir. Deste, oyun sonu, geri alma ve olaylar sonraki parçalarda gelir (Parça 7, 9, 10).
    /// </summary>
    public sealed class PlacementSession
    {
        private readonly ITileSource _source;
        private Tile _drawn;
        private int _rotation;

        public PlacementSession(ITileSource source)
        {
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source));
            }
            _source = source;
            Map = new HexMap();
            Draw();
        }

        /// <summary>Harita; başlangıç karosuyla başlar.</summary>
        public HexMap Map { get; }

        /// <summary>Eldeki karonun saat yönünde kaç adım döndürüldüğü (0–5).</summary>
        public int HandRotation => _rotation;

        /// <summary>Eldeki karo, dönüşü uygulanmış haliyle.</summary>
        public Tile Hand => _drawn.RotatedClockwise(_rotation);

        /// <summary>Oyuncunun yerleştirdiği karo sayısı (başlangıç karosu hariç).</summary>
        public int PlacedCount { get; private set; }

        /// <summary>Eldeki karoyu saat yönünde 60° döndürür.</summary>
        public void RotateHandClockwise()
        {
            _rotation = (_rotation + 1) % HexDirections.Count;
        }

        /// <summary>
        /// Eldeki karoyu (mevcut dönüşüyle) hücreye koymayı dener. Başarılıysa yeni karo ele gelir
        /// ve dönüş sıfırlanır; reddedilirse el ve harita değişmez.
        /// </summary>
        public PlacementResult TryPlaceHand(HexCoord cell)
        {
            PlacementResult result = Map.TryPlace(cell, Hand);
            if (result == PlacementResult.Ok)
            {
                PlacedCount++;
                Draw();
            }
            return result;
        }

        private void Draw()
        {
            _drawn = _source.Next();
            _rotation = 0;
        }
    }
}
