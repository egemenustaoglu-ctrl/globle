using System.Collections.Generic;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;

namespace MarsRomantik.Game.Play
{
    /// <summary>
    /// Arayüzün saf metinleri (görünümden ayrı, test edilebilir): sol üstteki ihtiyaç ve görev paneli (Backlog M2-5,
    /// M3-1) ve tür adları. Çizimi <see cref="HudView"/> yapar.
    /// </summary>
    public static class HudText
    {
        /// <summary>Panelde gösterilen en çok açık görev satırı; fazlası "+n görev daha".</summary>
        public const int MaxQuestRows = 4;

        /// <summary>
        /// İhtiyaç paneli: skor, dört ihtiyaç (en düşük olanlar darboğaz olarak işaretli) ve görevler (eldeki görev,
        /// haritadaki açık görevler ilerlemesiyle). <paramref name="preview"/> verilirse (eldeki karo bir hücrenin
        /// üstünde) her değerin yanında konarsa ne kadar artacağı yazar ("+3").
        /// </summary>
        public static List<(string text, bool bottleneck)> NeedsPanel(PlacementSession session, int[] preview)
        {
            var rows = new List<(string, bool)>();
            int[] needs = session.NeedValues();
            int score = ScoreRules.Min(needs);
            rows.Add(("Skor " + score + Delta(score, preview == null ? score : ScoreRules.Min(preview)), false));
            for (int i = 0; i < needs.Length; i++)
            {
                rows.Add((NeedName(ScoreRules.Needs[i]) + " " + needs[i] + Delta(needs[i], preview == null ? needs[i] : preview[i]),
                    needs[i] == score));
            }
            QuestBook quests = session.Quests;
            if (quests != null)
            {
                if (session.HasHand && quests.TryGetHandQuest(out Quest hand))
                {
                    rows.Add(("Elde görev " + NeedName(hand.Type) + " " + hand.Target + "+", false));
                }
                int shown = 0;
                foreach (Quest open in quests.OpenQuests)
                {
                    if (shown == MaxQuestRows)
                    {
                        rows.Add(("+" + (quests.OpenQuests.Count - shown) + " görev daha", false));
                        break;
                    }
                    rows.Add(("Görev " + NeedName(open.Type) + " " + QuestBook.Progress(session.Map, open) + "/" + open.Target, false));
                    shown++;
                }
            }
            return rows;
        }

        /// <summary>Panelin en dar genişliği (piksel): "+n" gelip gidince panel ve tıklanmayan alan zıplamasın.</summary>
        public static int MinPanelTextWidth => Game.View.PixelFont.Measure("Elde görev Şimşek 99+");

        /// <summary>Kenar türünün Türkçe adı.</summary>
        public static string NeedName(EdgeType type)
        {
            switch (type)
            {
                case EdgeType.Circle: return "Daire";
                case EdgeType.Triangle: return "Üçgen";
                case EdgeType.Square: return "Kare";
                case EdgeType.Cross: return "Artı";
                case EdgeType.Bolt: return "Şimşek";
                case EdgeType.Track: return "Hat";
                default: return "Nötr";
            }
        }

        private static string Delta(int now, int then)
        {
            return then > now ? " +" + (then - now) : "";
        }
    }
}