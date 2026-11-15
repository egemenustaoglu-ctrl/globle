using System;
using MarsRomantik.Core.Hex;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Tiles;

namespace MarsRomantik.Core.Play
{
    /// <summary>
    /// Yerleştirme oturumu: harita, karo kaynağı (deste), eldeki karo ve dönüşü. Oyuncunun iki eylemi vardır:
    /// eldeki karoyu döndürmek ve bir hücreye koymak. Kural kararını harita verir; oturum eli ve desteyi yönetir.
    /// Kaynak bitince el boşalır ve yerleştirme <see cref="PlacementResult.NoHand"/> döner. Oyun sonu, geri alma
    /// ve olaylar sonraki parçalarda gelir (Parça 9, 10).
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

        /// <summary>Elde karo var mı. Deste bitince false olur.</summary>
        public bool HasHand { get; private set; }

        /// <summary>Destede kalan karo sayısı (eldeki karo hariç); sınırsız kaynakta <see cref="TileSources.Unlimited"/>.</summary>
        public int DeckRemaining => _source.Remaining;

        /// <summary>
        /// Oyuncunun koyabileceği karo sayısı: destede kalanlar ve eldeki karo. Oyun başında başlangıç destesine
        /// eşittir (GDD: 40); arayüzdeki "kalan karo" bu sayıdır. Sınırsız kaynakta <see cref="TileSources.Unlimited"/>.
        /// </summary>
        public int TilesLeft => DeckRemaining == TileSources.Unlimited
            ? TileSources.Unlimited
            : DeckRemaining + (HasHand ? 1 : 0);

        /// <summary>Eldeki karonun saat yönünde kaç adım döndürüldüğü (0–5).</summary>
        public int HandRotation => _rotation;

        /// <summary>Eldeki karo, dönüşü uygulanmış haliyle. Elde karo yoksa InvalidOperationException fırlatır.</summary>
        public Tile Hand
        {
            get
            {
                if (!HasHand)
                {
                    throw new InvalidOperationException("Elde karo yok; deste bitti.");
                }
                return _drawn.RotatedClockwise(_rotation);
            }
        }

        /// <summary>Oyuncunun yerleştirdiği karo sayısı (başlangıç karosu hariç).</summary>
        public int PlacedCount { get; private set; }

        /// <summary>Eldeki karoyu saat yönünde 60° döndürür. Elde karo yoksa bir şey yapmaz.</summary>
        public void RotateHandClockwise()
        {
            if (HasHand)
            {
                _rotation = (_rotation + 1) % HexDirections.Count;
            }
        }

        /// <summary>
        /// Eldeki karoyu (mevcut dönüşüyle) hücreye koymayı dener. Başarılıysa desteden yeni karo ele gelir
        /// ve dönüş sıfırlanır; reddedilirse el ve harita değişmez.
        /// </summary>
        public PlacementResult TryPlaceHand(HexCoord cell)
        {
            if (!HasHand)
            {
                return PlacementResult.NoHand;
            }
            PlacementResult result = Map.TryPlace(cell, Hand);
            if (result == PlacementResult.Ok)
            {
                PlacedCount++;
                Draw();
            }
            return result;
        }

        /// <summary>
        /// Eldeki karonun (mevcut dönüşüyle) hücreye konup konamayacağını haritayı değiştirmeden söyler; vurgu
        /// için. Elde karo yoksa <see cref="PlacementResult.NoHand"/>.
        /// </summary>
        public PlacementResult CheckHand(HexCoord cell)
        {
            return HasHand ? Map.CheckPlacement(cell, Hand) : PlacementResult.NoHand;
        }

        /// <summary>Eldeki karo hücreye konsaydı kenarlarının komşularıyla durumu; önizleme için. Elde karo yoksa null.</summary>
        public EdgeFit[] GetHandEdgeFits(HexCoord cell)
        {
            return HasHand ? Map.GetEdgeFits(cell, Hand) : null;
        }

        private void Draw()
        {
            HasHand = _source.TryDraw(out _drawn);
            _rotation = 0;
        }
    }
}
