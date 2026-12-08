using System;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;

namespace MarsRomantik.Game.Play
{
    /// <summary>
    /// Takılınca nazik ipucu (QoL, Ege 2026-12-08): oyuncu karo elindeyken uzun süre bir şey yapmazsa ekranda görünen
    /// uygun bir yerin üstünde kısa süre küçük bir ok belirir. Her el için en çok bir kez; Hints ayarı kapalıysa hiç.
    /// Saf mantık: zamanı ve görünürlüğü görünüm verir.
    /// </summary>
    public static class IdleHint
    {
        /// <summary>Hareketsiz bu kadar saniye geçince ipucu gelir.</summary>
        public const float IdleSeconds = 20f;

        /// <summary>Ok bu kadar saniye görünür.</summary>
        public const float ShowSeconds = 3.5f;

        /// <summary>İpucunun zamanı geldi mi: ipuçları açık, bu el için henüz gösterilmedi ve yeterince beklendi.</summary>
        public static bool IsDue(bool hintsOn, bool shownForThisHand, float idleSince, float now)
        {
            return hintsOn && !shownForThisHand && now - idleSince >= IdleSeconds;
        }

        /// <summary>
        /// Görünen boş yerler arasında eldeki karonun (bir dönüşüyle) en çok kenarının eşleştiği yeri seçer. Hiçbir
        /// kenarı eşleşmiyorsa ya da görünen yer yoksa false.
        /// </summary>
        public static bool TryBestSpot(PlacementSession session, Func<CellCoord, bool> visible, out CellCoord best, out int bestMatches)
        {
            best = default;
            bestMatches = 0;
            if (session == null || session.IsOver || !session.HasHand)
            {
                return false;
            }
            Tile hand = session.Hand;
            foreach (CellCoord cell in session.Map.GetFrontierSorted())
            {
                if (visible != null && !visible(cell))
                {
                    continue;
                }
                for (int r = 0; r < CellEdges.Count; r++)
                {
                    Tile turned = hand.RotatedClockwise(r);
                    if (session.Map.CheckPlacement(cell, turned) != PlacementResult.Ok)
                    {
                        continue;
                    }
                    int matches = 0;
                    foreach (EdgeFit fit in session.Map.GetEdgeFits(cell, turned))
                    {
                        matches += fit == EdgeFit.Match ? 1 : 0;
                    }
                    if (matches > bestMatches)
                    {
                        bestMatches = matches;
                        best = cell;
                    }
                }
            }
            return bestMatches > 0;
        }
    }
}
