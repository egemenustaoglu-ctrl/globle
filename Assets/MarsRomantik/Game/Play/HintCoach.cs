using System.Collections.Generic;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;

namespace MarsRomantik.Game.Play
{
    /// <summary>
    /// Oyun içi ipuçları (Ege, 2026-11-25: "normal oynayan kullanıcıya tutorial'da öğretilenleri arada hatırlat;
    /// istemezse kapatabilsin"). Oyunu izler ve uygun anda tek satırlık bir ipucu seçer; alt şeritte gösterilir.
    /// <list type="bullet">
    /// <item>Aynı anda tek ipucu, <see cref="ShowSeconds"/> saniye.</item>
    /// <item>İki ipucu arası en az <see cref="CooldownSeconds"/> saniye; her ipucu oyunda en çok <see cref="MaxPerGame"/> kez.</item>
    /// <item>İlk <see cref="QuietMoves"/> hamlede susar (oyunun ilk ipuçları ve tutorial anlatır).</item>
    /// </list>
    /// Saf mantık: zamanı, oturumu ve olayları görünüm verir; ayar kapalıysa çağıran hiç sormaz.
    /// </summary>
    public sealed class HintCoach
    {
        public const float ShowSeconds = 7f;
        public const float CooldownSeconds = 45f;
        public const int MaxPerGame = 2;
        public const int QuietMoves = 5;

        /// <summary>Döndürmeden bu kadar karo konarsa döndürme hatırlatılır.</summary>
        public const int RotateAfterPlacements = 6;

        /// <summary>Kalan karo bu kadar ya da azsa nasıl karo kazanılacağı hatırlatılır.</summary>
        public const int FewTiles = 8;

        public enum Tip
        {
            None = 0,
            Rotate,
            PerfectHole,
            QuestBadge,
            Undo,
            Skip,
            FewTiles,

            /// <summary>İlk Line karosu (Globle 2): Line yalnız Line'a bağlanır. Tutorial artık Line öğretmiyor (2026-11-25).</summary>
            Lines,

            /// <summary>İlk bukalemun karo (2026-12-03): her yere uyar, komşusunun rengini alır.</summary>
            Chameleon,
        }

        private readonly Dictionary<Tip, int> _shown = new Dictionary<Tip, int>();
        private Tip _current;
        private float _until = -1f;
        private float _lastShown = -1000f;
        private int _placedWithoutRotating;
        private bool _hoveredBadge;
        private Tip _pending;
        private int _checkedVersion = -1;

        /// <summary>İpucunun metni (≤ 40 harf; alt şerit).</summary>
        public static string Text(Tip tip)
        {
            switch (tip)
            {
                case Tip.Rotate: return "Tip: right click or Q / E rotates a tile";
                case Tip.PerfectHole: return "Tip: this tile fits a hole: Perfect +1";
                case Tip.QuestBadge: return "Tip: hover a quest badge for progress";
                case Tip.Undo: return "Tip: Z or Undo takes back your last tile";
                case Tip.Skip: return "Tip: no match? Skip tile sends it down";
                case Tip.FewTiles: return "Tip: perfect fits and quests give tiles";
                case Tip.Lines: return "New: Lines must connect to Lines";
                case Tip.Chameleon: return "Star tile: fits anywhere, copies colors";
                default: return string.Empty;
            }
        }

        /// <summary>Şu an gösterilen ipucu; yoksa <see cref="Tip.None"/>.</summary>
        public Tip Current(float now) => now < _until ? _current : Tip.None;

        /// <summary>Kaç kez gösterildi (testler için).</summary>
        public int ShownCount(Tip tip) => _shown.TryGetValue(tip, out int count) ? count : 0;

        /// <summary>Yeni oyun: sayaçlar baştan.</summary>
        public void Reset()
        {
            _shown.Clear();
            _current = Tip.None;
            _until = -1f;
            _lastShown = -1000f;
            _placedWithoutRotating = 0;
            _hoveredBadge = false;
            _pending = Tip.None;
            _checkedVersion = -1;
        }

        public void OnRotated()
        {
            _placedWithoutRotating = 0;
            if (_current == Tip.Rotate)
            {
                _until = -1f; // öğrendi: ipucu kalkar
            }
        }

        public void OnBadgeHovered()
        {
            _hoveredBadge = true;
            if (_current == Tip.QuestBadge)
            {
                _until = -1f;
            }
        }

        public void OnUndone()
        {
            if (_current == Tip.Undo)
            {
                _until = -1f;
            }
        }

        /// <summary>Karo kondu: döndürme sayacı ve "hiç eşleşmedi" (Undo ipucu) adayı.</summary>
        public void OnPlaced(PlacementSession session, MoveReport report)
        {
            _placedWithoutRotating++;
            if (session == null || report == null || session.PlacedCount < QuietMoves)
            {
                return;
            }
            EdgeFit[] fits = session.Map.GetEdgeFits(report.Cell, report.Placed);
            int neighbors = 0, matches = 0;
            foreach (EdgeFit fit in fits)
            {
                neighbors += fit == EdgeFit.Open ? 0 : 1;
                matches += fit == EdgeFit.Match ? 1 : 0;
            }
            if (neighbors >= 2 && matches == 0)
            {
                _pending = Tip.Undo; // hiçbir kenarı uymadı: geri alınabileceğini hatırlat
            }
        }

        /// <summary>
        /// Her karede: gösterilecek yeni bir ipucu var mı bakar (bekleme süresi dolduysa). Yeni ipucu başladıysa true.
        /// </summary>
        public bool Update(float now, PlacementSession session)
        {
            // İlk bukalemun karo: hemen ve bir kez (karo eldeyken anlaşılsın).
            if (session != null && !session.IsOver && session.HasHand && CanShow(Tip.Chameleon) && session.Hand.IsAdaptive)
            {
                _current = Tip.Chameleon;
                _until = now + ShowSeconds;
                _lastShown = now;
                _shown[Tip.Chameleon] = 1;
                return true;
            }
            // İlk Line karosu: hemen ve bir kez (sessiz hamleler ve bekleme süresi beklenmez; yeni kural).
            if (session != null && !session.IsOver && session.HasHand && CanShow(Tip.Lines) && session.Hand.CountOf(EdgeType.Track) > 0)
            {
                _current = Tip.Lines;
                _until = now + ShowSeconds;
                _lastShown = now;
                _shown[Tip.Lines] = 1;
                return true;
            }
            if (session == null || session.IsOver || !session.HasHand || session.PlacedCount < QuietMoves)
            {
                return false;
            }
            if (now < _until || now - _lastShown < CooldownSeconds)
            {
                return false;
            }
            Tip tip = _pending;
            _pending = Tip.None;
            if (!CanShow(tip))
            {
                tip = Pick(session);
            }
            if (!CanShow(tip))
            {
                return false;
            }
            _current = tip;
            _until = now + ShowSeconds;
            _lastShown = now;
            _shown[tip] = ShownCount(tip) + 1;
            return true;
        }

        private bool CanShow(Tip tip) => tip != Tip.None && ShownCount(tip) < (tip == Tip.FewTiles || tip == Tip.Lines || tip == Tip.Chameleon ? 1 : MaxPerGame);

        // Durumdan doğan ipuçları; el değişince bir kez hesaplanır (döngü her karede çalışmaz).
        private Tip Pick(PlacementSession session)
        {
            if (session.Version == _checkedVersion)
            {
                return Tip.None;
            }
            _checkedVersion = session.Version;
            if (_placedWithoutRotating >= RotateAfterPlacements && CanShow(Tip.Rotate))
            {
                return Tip.Rotate;
            }
            if (CanShow(Tip.PerfectHole) && HandFitsAHole(session))
            {
                return Tip.PerfectHole;
            }
            if (!_hoveredBadge && session.Quests != null && session.Quests.OpenQuests.Count > 0 && CanShow(Tip.QuestBadge))
            {
                return Tip.QuestBadge;
            }
            if (session.HasFiniteDeck && session.TilesLeft <= FewTiles && CanShow(Tip.FewTiles))
            {
                return Tip.FewTiles;
            }
            if (CanShow(Tip.Skip) && session.CanSendToBottom && !HandMatchesAnywhere(session))
            {
                return Tip.Skip;
            }
            return Tip.None;
        }

        /// <summary>Eldeki karo (bir dönüşüyle) beş komşusu dolu bir hücreye her kenarıyla uyuyor mu.</summary>
        public static bool HandFitsAHole(PlacementSession session) => Core.Play.Tutorial.HandFitsAHole(session, out _);

        /// <summary>Eldeki karo herhangi bir hücreye (bir dönüşüyle) en az bir eşleşen kenarla konabiliyor mu.</summary>
        public static bool HandMatchesAnywhere(PlacementSession session)
        {
            Tile hand = session.Hand;
            foreach (CellCoord cell in session.Map.GetFrontierSorted())
            {
                for (int r = 0; r < CellEdges.Count; r++)
                {
                    Tile turned = hand.RotatedClockwise(r);
                    if (session.Map.CheckPlacement(cell, turned) != PlacementResult.Ok)
                    {
                        continue;
                    }
                    foreach (EdgeFit fit in session.Map.GetEdgeFits(cell, turned))
                    {
                        if (fit == EdgeFit.Match)
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }
    }
}
