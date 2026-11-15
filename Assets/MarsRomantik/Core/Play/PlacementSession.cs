using System;
using System.Collections.Generic;
using MarsRomantik.Core.Hex;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Tiles;

namespace MarsRomantik.Core.Play
{
    /// <summary>Bir yerleştirmenin sonucu (Backlog M1-4: "sonuç olaylarla bildirilir").</summary>
    public sealed class MoveReport
    {
        public MoveReport(HexCoord cell, Tile placed, IReadOnlyList<HexCoord> perfectCells, int tilesGained, bool endedGame)
        {
            Cell = cell;
            Placed = placed;
            PerfectCells = perfectCells;
            TilesGained = tilesGained;
            EndedGame = endedGame;
        }

        /// <summary>Karonun konduğu hücre.</summary>
        public HexCoord Cell { get; }

        /// <summary>Konan karo (dönüşü uygulanmış haliyle).</summary>
        public Tile Placed { get; }

        /// <summary>Bu hamleyle kusursuz olan hücreler (yeni karo ya da komşuları); her biri bir kez ödül verir.</summary>
        public IReadOnlyList<HexCoord> PerfectCells { get; }

        /// <summary>Bu hamlede desteye eklenen karo sayısı.</summary>
        public int TilesGained { get; }

        /// <summary>Bu hamleyle oyun bitti mi (deste ve el boşaldı).</summary>
        public bool EndedGame { get; }
    }

    /// <summary>
    /// Oyun oturumu (Backlog M1-3, M1-4): harita, deste, eldeki karo ve dönüşü, kusursuz yerleştirme ödülleri ve oyun
    /// sonu. Oyuncunun eylemleri: eldeki karoyu döndürmek, bir hücreye koymak ve oyunu bitirmek. Hamle tek komutla
    /// (<see cref="TryPlaceHand"/>) girer; sonuç <see cref="MoveCompleted"/> ve <see cref="GameEnded"/> olaylarıyla
    /// bildirilir. Kural kararını harita verir. Geri alma ve alta gönderme sonraki parçalarda gelir (Parça 10, 11).
    /// </summary>
    public sealed class PlacementSession
    {
        /// <summary>Kusursuz yerleştirmenin ödülü (GDD 9).</summary>
        public const int PerfectReward = 1;

        private readonly ITileSource _source;
        private readonly HashSet<HexCoord> _rewarded = new HashSet<HexCoord>();
        private readonly EdgeFit[] _scratch = new EdgeFit[HexDirections.Count];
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
            if (!HasHand)
            {
                IsOver = true; // boş desteyle başlayan oyun hemen biter
            }
        }

        /// <summary>Her başarılı yerleştirmeden sonra.</summary>
        public event Action<MoveReport> MoveCompleted;

        /// <summary>
        /// Oyun bittiğinde (deste ve el boşaldı ya da oyuncu bitirdi); skorla birlikte. Bir kez çağrılır. Çağrıldığında
        /// <see cref="IsOver"/> zaten true'dur. Boş desteyle kurulan oturum baştan bitmiştir ve olay çağrılmaz.
        /// </summary>
        public event Action<int> GameEnded;

        /// <summary>Harita; başlangıç karosuyla başlar.</summary>
        public HexMap Map { get; }

        /// <summary>Elde karo var mı. Deste bitince ya da oyun bitince false olur.</summary>
        public bool HasHand { get; private set; }

        /// <summary>Oyun bitti mi. Bittikten sonra hiçbir eylem durumu değiştirmez.</summary>
        public bool IsOver { get; private set; }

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
                    throw new InvalidOperationException("Elde karo yok; deste bitti ya da oyun sona erdi.");
                }
                return _drawn.RotatedClockwise(_rotation);
            }
        }

        /// <summary>Oyuncunun yerleştirdiği karo sayısı (başlangıç karosu hariç).</summary>
        public int PlacedCount { get; private set; }

        /// <summary>Şimdiye kadar kusursuz olan karo sayısı.</summary>
        public int PerfectCount => _rewarded.Count;

        /// <summary>Kusursuz yerleştirmelerle kazanılan toplam karo.</summary>
        public int TilesGained { get; private set; }

        /// <summary>Şimdiki skor: dört ihtiyacın en düşüğü (<see cref="ScoreRules"/>).</summary>
        public int Score => ScoreRules.Score(Map);

        /// <summary>Hücre kusursuzluk ödülünü almış mı.</summary>
        public bool IsRewarded(HexCoord cell) => _rewarded.Contains(cell);

        /// <summary>Eldeki karoyu saat yönünde 60° döndürür. Elde karo yoksa bir şey yapmaz.</summary>
        public void RotateHandClockwise()
        {
            if (HasHand)
            {
                _rotation = (_rotation + 1) % HexDirections.Count;
            }
        }

        /// <summary>
        /// Eldeki karoyu (mevcut dönüşüyle) hücreye koymayı dener. Başarılıysa: yeni karo ve komşuları arasında kusursuz
        /// olanlar bir kez ödül verir (desteye +1), sonra desteden yeni karo ele gelir. Aynı hamlede kazanılan karo bu
        /// yüzden oyun sonunu önler. Deste ve el boşalırsa oyun biter. Reddedilirse hiçbir şey değişmez.
        /// </summary>
        public PlacementResult TryPlaceHand(HexCoord cell)
        {
            if (!HasHand || IsOver)
            {
                return PlacementResult.NoHand;
            }
            Tile placed = Hand;
            PlacementResult result = Map.TryPlace(cell, placed);
            if (result != PlacementResult.Ok)
            {
                return result;
            }

            PlacedCount++;
            var perfect = new List<HexCoord>();
            CheckPerfect(cell, perfect);
            for (int i = 0; i < HexDirections.Count; i++)
            {
                CheckPerfect(cell.Neighbor((HexDirection)i), perfect);
            }
            int gained = perfect.Count * PerfectReward;
            if (gained > 0)
            {
                _source.AddTiles(gained);
                TilesGained += gained;
            }

            Draw();
            bool ended = !HasHand;
            if (ended)
            {
                IsOver = true; // durum olaylardan önce kurulur; aboneler tutarlı bir oturum görür
            }
            MoveCompleted?.Invoke(new MoveReport(cell, placed, perfect, gained, ended));
            if (ended)
            {
                RaiseGameEnded();
            }
            return result;
        }

        /// <summary>
        /// Oyunu oyuncunun isteğiyle bitirir (GDD 3: menüden "oyunu bitir"); o andaki skor kaydedilir. Bitmiş oyunda
        /// bir şey yapmaz.
        /// </summary>
        public void EndGame()
        {
            if (IsOver)
            {
                return;
            }
            HasHand = false;
            IsOver = true;
            RaiseGameEnded();
        }

        /// <summary>
        /// Eldeki karonun (mevcut dönüşüyle) hücreye konup konamayacağını haritayı değiştirmeden söyler; vurgu
        /// için. Elde karo yoksa <see cref="PlacementResult.NoHand"/>.
        /// </summary>
        public PlacementResult CheckHand(HexCoord cell)
        {
            return HasHand ? Map.CheckPlacement(cell, Hand) : PlacementResult.NoHand;
        }

        /// <summary>Eldeki karo hücreye konsaydı kenarlarının komşularıyla durumu. Elde karo yoksa null.</summary>
        public EdgeFit[] GetHandEdgeFits(HexCoord cell)
        {
            return HasHand ? Map.GetEdgeFits(cell, Hand) : null;
        }

        private void CheckPerfect(HexCoord cell, List<HexCoord> found)
        {
            // Başlangıç karosu da kusursuz olabilir (GDD bir istisna koymaz); ödül hücreye bağlıdır, bir kez verilir.
            if (!_rewarded.Contains(cell) && Map.IsPerfect(cell, _scratch))
            {
                _rewarded.Add(cell);
                found.Add(cell);
            }
        }

        private bool _endAnnounced;

        private void RaiseGameEnded()
        {
            if (_endAnnounced)
            {
                return; // bir abone EndGame çağırsa da olay bir kez
            }
            _endAnnounced = true;
            GameEnded?.Invoke(Score);
        }

        private void Draw()
        {
            HasHand = _source.TryDraw(out _drawn);
            _rotation = 0;
        }
    }
}
