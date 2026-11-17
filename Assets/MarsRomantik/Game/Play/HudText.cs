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
        public const int MaxQuestRows = 3; // panel haritayı örtmesin (gözden geçirme B4)

        /// <summary>
        /// İhtiyaç paneli: skor, dört ihtiyaç (en düşük olanlar darboğaz olarak işaretli) ve görevler (eldeki görev,
        /// haritadaki açık görevler ilerlemesiyle). <paramref name="preview"/> verilirse (eldeki karo bir hücrenin
        /// üstünde) her değerin yanında konarsa ne kadar artacağı yazar ("+3").
        /// </summary>
        public static List<(string text, bool bottleneck)> NeedsPanel(PlacementSession session, int[] preview)
        {
            var rows = new List<(string, bool)>();
            int[] needs = session.NeedValues();
            int[] withoutEnergy = ScoreRules.NeedValues(session.Map, 100); // %100 = elektrik etkisiz
            int score = ScoreRules.Min(needs);
            // Hepsi eşitken (oyun başı) darboğaz yoktur; panelin tamamı ters renk olmasın (gözden geçirme B1).
            bool allEqual = needs[0] == needs[1] && needs[1] == needs[2] && needs[2] == needs[3];
            rows.Add(("Skor " + score + Delta(score, preview == null ? score : ScoreRules.Min(preview)), false));
            for (int i = 0; i < needs.Length; i++)
            {
                // Elektriğin payı görünür olsun (gözden geçirme B2): "Üçgen 12 (+4 enerji)".
                string energy = needs[i] > withoutEnergy[i] ? " (+" + (needs[i] - withoutEnergy[i]) + " enerji)" : "";
                rows.Add((NeedName(ScoreRules.Needs[i]) + " " + needs[i] + energy + Delta(needs[i], preview == null ? needs[i] : preview[i]),
                    !allEqual && needs[i] == score));
            }
            QuestBook quests = session.Quests;
            if (quests != null)
            {
                if (session.HasHand && quests.TryGetHandQuest(out Quest hand))
                {
                    rows.Add(("Elde " + QuestLabel(hand), false));
                }
                int shown = 0;
                foreach (Quest open in quests.OpenQuests)
                {
                    if (shown == MaxQuestRows)
                    {
                        rows.Add(("+" + (quests.OpenQuests.Count - shown) + " görev daha", false));
                        break;
                    }
                    rows.Add((QuestRow(session, open), false));
                    shown++;
                }
            }
            return rows;
        }

        /// <summary>
        /// Görevin kısa adı: "Büyüt Üçgen 7+", "Hat 5+", "Enerji Üçgen", "Bayrak Üçgen" (Kapatma), "Bayrak Hat".
        /// </summary>
        public static string QuestLabel(Quest quest)
        {
            switch (quest.Kind)
            {
                case QuestKind.Grow:
                    return "Büyüt " + NeedName(quest.Type) + " " + quest.Target + "+";
                case QuestKind.Track:
                    // Elde göreli hedef (hattı N karo uzat); haritada mutlak hedef ilerlemesiyle QuestRow'da.
                    return quest.IsOnMap ? "Hat " + quest.Target + "+" : "Hat uzat +" + quest.Target;
                case QuestKind.Energy:
                    return "Enerji " + NeedName(quest.Type);
                default:
                    return "Bayrak " + NeedName(quest.Type);
            }
        }

        /// <summary>
        /// Haritadaki görevin satırı, ilerlemesiyle: "Büyüt Üçgen 5/7", "Hat 2/5", "Enerji Üçgen", "Bayrak Üçgen 3 açık".
        /// </summary>
        public static string QuestRow(PlacementSession session, Quest quest)
        {
            int progress = session.Quests.ProgressNow(session.Map, quest);
            switch (quest.Kind)
            {
                case QuestKind.Grow:
                    return "Büyüt " + NeedName(quest.Type) + " " + progress + "/" + quest.Target;
                case QuestKind.Track:
                    return "Hat " + progress + "/" + quest.Target;
                case QuestKind.Energy:
                    return "Enerji " + NeedName(quest.Type);
                default:
                    return "Bayrak " + NeedName(quest.Type) + " " + progress + " kaldı";
            }
        }

        /// <summary>
        /// İlk hamlelerde alt ortada gösterilen tek satırlık ipucu (gözden geçirme B1); öğretici değildir, bir şey
        /// istemez. Üç hamleden sonra boştur.
        /// </summary>
        public static string Hint(PlacementSession session)
        {
            if (session == null || session.IsOver)
            {
                return string.Empty;
            }
            switch (session.PlacedCount)
            {
                case 0: return "Sağ tık: döndür · Sol tık: koy";
                case 1: return "Skor: en düşük ihtiyaç";
                case 2: return "Esc: menü · Z: geri al";
                case 3: return "Q / E ya da Shift+tekerlek: döndür";
                case 4: return "Home: tüm harita · Tekerlek: yakınlaş";
                default: return string.Empty;
            }
        }

        /// <summary>
        /// Eldeki karonun önizleme satırı (UX turu): kusursuzluk karo kazandıracaksa "Kusursuz! +n karo", değilse dolu
        /// komşulara uyum "Uyum 3/4"; komşusuz hücrede boş.
        /// </summary>
        public static string PreviewLine(PlacementPreview preview)
        {
            if (preview.TilesGained > 0)
            {
                return "Kusursuz! +" + preview.TilesGained + " karo";
            }
            return preview.Neighbors > 0 ? "Uyum " + preview.Matches + "/" + preview.Neighbors : string.Empty;
        }

        /// <summary>
        /// Alt şeritteki satır: kusursuz önizlemesi her şeyden önce gelir; sonra ilk hamlelerin ipucu; ipucu bitince
        /// eldeki karonun uyumu. <paramref name="preview"/> null ise el bir hücrenin üstünde değil.
        /// </summary>
        public static string Hint(PlacementSession session, PlacementPreview? preview)
        {
            return Hint(session, preview, true, true);
        }

        /// <summary>
        /// Alt şerit, ayarlarla: <paramref name="hints"/> kapalıysa öğretici ipuçları, <paramref name="fitLine"/> kapalıysa
        /// "Uyum m/n" satırı gösterilmez. Kusursuz önizlemesi her zaman gösterilir.
        /// </summary>
        public static string Hint(PlacementSession session, PlacementPreview? preview, bool hints, bool fitLine)
        {
            if (session == null || session.IsOver)
            {
                return string.Empty;
            }
            if (preview.HasValue && preview.Value.TilesGained > 0)
            {
                return PreviewLine(preview.Value);
            }
            string hint = hints ? Hint(session) : string.Empty;
            if (hint.Length > 0 || !preview.HasValue || !fitLine)
            {
                return hint;
            }
            return PreviewLine(preview.Value);
        }

        /// <summary>Oyun sonu: darboğaz ihtiyaç(lar) ve değeri, "Darboğaz: Daire 5".</summary>
        public static string BottleneckLine(PlacementSession session)
        {
            int[] needs = session.NeedValues();
            int score = ScoreRules.Min(needs);
            var names = new List<string>();
            for (int i = 0; i < needs.Length; i++)
            {
                if (needs[i] == score)
                {
                    names.Add(NeedName(ScoreRules.Needs[i]));
                }
            }
            return "Darboğaz: " + JoinWithAnd(names); // sayı skorda (konsey: tekrar olmasın)
        }

        /// <summary>Oyun sonu: becerinin kazandırdığı karolar (gözden geçirme B3, B6).</summary>
        public static string EarnedLine(PlacementSession session)
        {
            int earned = session.TilesGained + session.QuestTilesGained;
            return session.Quests == null
                ? "Kazanılan karo +" + earned + " (kusursuz)"
                : "Kazanılan karo +" + earned + " (kusursuz " + session.TilesGained + " · görev " + session.QuestTilesGained + ")";
        }

        private static string JoinWithAnd(List<string> names)
        {
            if (names.Count <= 1)
            {
                return names.Count == 1 ? names[0] : string.Empty;
            }
            return string.Join(", ", names.GetRange(0, names.Count - 1)) + " ve " + names[names.Count - 1];
        }

        /// <summary>Panelin en dar genişliği (piksel): "+n" gelip gidince panel ve tıklanmayan alan zıplamasın.</summary>
        public static int MinPanelTextWidth => Game.View.PixelFont.Measure("Bayrak Şimşek 99 kaldı");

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