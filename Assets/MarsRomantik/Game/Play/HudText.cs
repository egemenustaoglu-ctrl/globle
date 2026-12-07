using System.Collections.Generic;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;

namespace MarsRomantik.Game.Play
{
    /// <summary>
    /// Arayüzün saf metinleri (görünümden ayrı, test edilebilir): sol üstteki ihtiyaç paneli, sağ üstteki görev paneli (Backlog M2-5,
    /// M3-1) ve tür adları. Çizimi <see cref="HudView"/> yapar.
    /// </summary>
    public static class HudText
    {
        /// <summary>Görev panelinde gösterilen en çok açık görev satırı; fazlası "+n more".</summary>
        public const int MaxQuestRows = 8; // sağ üst panel deste kutusuna kadar uzanabilir

        /// <summary>
        /// Skor paneli (sol üst; Ege, 2026-11-19): ilk satır skor (büyük yazılır), altında dört ihtiyaç gösterge olarak.
        /// <paramref name="preview"/> verilirse (eldeki karo bir hücrenin üstünde) her ihtiyacın yanında konarsa ne kadar
        /// artacağı, <paramref name="pointsPreview"/> &gt; 0 ise skorun yanında kazanılacak puan yazar ("+15"). Kural sürümü
        /// 11'den beri skor ihtiyaçlardan gelmez; darboğaz işareti yoktur.
        /// </summary>
        public static List<(string text, bool bottleneck)> NeedsPanel(PlacementSession session, int[] preview, int pointsPreview = 0)
        {
            var rows = new List<(string, bool)>();
            int[] needs = session.NeedValues();
            rows.Add(("Score " + session.Score + (pointsPreview > 0 ? " +" + pointsPreview : ""), false));
            for (int i = 0; i < needs.Length; i++)
            {
                rows.Add((NeedName(ScoreRules.Needs[i]) + " " + needs[i] + Delta(needs[i], preview == null ? needs[i] : preview[i]),
                    false));
            }
            // Çizgi (Ege, 2026-11-20: ray → Line; enerji kalktı): en uzun çizgi, karo sayısı.
            rows.Add((LineName + " " + ScoreRules.LongestRail(session.Map), false));
            return rows;
        }

        /// <summary>Görev panelinin başlığı (sağ üst, ters renk).</summary>
        public const string QuestsTitle = "Active quests";

        /// <summary>Haritada açık görev yokken görev panelinin tek satırı.</summary>
        public const string NoQuestsLine = "None yet";

        /// <summary>
        /// Sağ üstteki görev paneli (Ege, 2026-11-18: "aktif görevler hep açık ve görünür olsun"): başlık, eldeki
        /// görev ve haritadaki bütün açık görevler ilerlemesiyle. Görev yoksa bile panel görünür ("None yet").
        /// <c>bottleneck</c> alanı burada ters renkli satırı (başlık) işaretler.
        /// </summary>
        public static List<(string text, bool bottleneck)> QuestsPanel(PlacementSession session)
        {
            return QuestsPanel(session, null);
        }

        /// <summary>
        /// Görev paneli; <paramref name="finishing"/> içindeki görevler (eldeki karo imleçteki hücreye konsa tamamlanacaklar)
        /// ters renkte: oyuncu hangi görevi bitireceğini görür.
        /// </summary>
        public static List<(string text, bool bottleneck)> QuestsPanel(PlacementSession session, ICollection<int> finishing)
        {
            var rows = new List<(string, bool)> { (QuestsTitle, true) };
            QuestBook quests = session.Quests;
            if (quests == null)
            {
                rows.Add((NoQuestsLine, false));
                return rows;
            }
            if (session.HasHand && quests.TryGetHandQuest(out Quest hand))
            {
                rows.Add(("Hand: " + QuestLabel(hand), finishing != null && finishing.Contains(hand.Id)));
            }
            int shown = 0;
            foreach (Quest open in quests.OpenQuests)
            {
                if (shown == MaxQuestRows)
                {
                    rows.Add(("+" + (quests.OpenQuests.Count - shown) + " more", false));
                    break;
                }
                rows.Add((QuestRow(session, open), finishing != null && finishing.Contains(open.Id)));
                shown++;
            }
            if (rows.Count == 1)
            {
                rows.Add((NoQuestsLine, false));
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
                    return "Grow " + NeedName(quest.Type) + " " + quest.Target + "+";
                case QuestKind.Track:
                    // Elde göreli hedef (çizgiyi N karo uzat); haritada mutlak hedef ilerlemesiyle QuestRow'da.
                    return quest.IsOnMap ? LineName + " " + quest.Target + "+" : "Extend line +" + quest.Target;
                default:
                    return "Close " + NeedName(quest.Type);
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
                    return "Grow " + NeedName(quest.Type) + " " + progress + "/" + quest.Target;
                case QuestKind.Track:
                    return LineName + " " + progress + "/" + quest.Target;
                default:
                    return "Close " + NeedName(quest.Type) + " (" + progress + " open)";
            }
        }

        /// <summary>
        /// İlk hamlelerde alt ortada gösterilen tek satırlık ipucu (gözden geçirme B1); öğretici değildir, bir şey
        /// istemez. Beş hamleden sonra boştur.
        /// </summary>
        public static string Hint(PlacementSession session)
        {
            if (session == null || session.IsOver)
            {
                return string.Empty;
            }
            bool touch = PointerInput.TouchSeen; // mobil (2026-12-07): dokunma dili
            switch (session.PlacedCount)
            {
                case 0: return touch ? "Tap a spot to try the tile · Tap it again to place" : "Right click: rotate · Left click: place";
                case 1: return "Matching edges score more";
                case 2: return touch ? "Rotate button turns the tile · Undo goes back" : "Esc: menu · Z: undo";
                case 3: return touch ? "Drag: turn planet · Pinch: zoom" : "Q / E: rotate · Drag: turn planet";
                case 4: return "Cover the whole planet: score x1.5";
                default: return string.Empty;
            }
        }

        /// <summary>
        /// Konamayan karonun uyarısı, sebebiyle (Ege, 2026-11-24). Boşsa hat kısıtı yok.
        /// </summary>
        public static string BlockedLine(Core.Map.LineBlock reason)
        {
            switch (reason)
            {
                case Core.Map.LineBlock.CutsOffLine: return "Blocked: this tile would cut off a Line";
                case Core.Map.LineBlock.LineHitsEdge: return "Blocked: your Line must meet a Line";
                default: return string.Empty;
            }
        }

        /// <summary>
        /// Eldeki karonun önizleme satırı (UX turu): kusursuzluk karo kazandıracaksa "Kusursuz! +n karo", değilse dolu
        /// komşulara uyum "Uyum 3/4"; komşusuz hücrede boş.
        /// </summary>
        public static string PreviewLine(PlacementPreview preview)
        {
            if (preview.BreaksQuest)
            {
                // QUEST BREAKER (Ege, 2026-11-20): hamle bir görevi hedefe ulaşmadan kapatıp bozacak.
                return preview.QuestsDropped == 1 ? "Quest breaker! A quest will fail" : "Quest breaker! " + preview.QuestsDropped + " quests will fail";
            }
            if (preview.FinishesQuest)
            {
                // QUEST FINISHER (Ege, 2026-11-18): koymadan önce bu hamlenin görevi bitirdiği görünsün.
                int total = preview.QuestTilesGained + preview.TilesGained;
                return "Quest finisher! +" + total + (total == 1 ? " tile" : " tiles");
            }
            if (preview.TilesGained > 0)
            {
                return "Perfect! +" + preview.TilesGained + (preview.TilesGained == 1 ? " tile" : " tiles");
            }
            return preview.Neighbors > 0 ? "Match " + preview.Matches + "/" + preview.Neighbors : string.Empty;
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
        /// Görevin düz cümlesi (görsel tur, 2026-11-29; rozetin ya da listedeki satırın üzerine gelince alt şeritte). Büyütme
        /// kenar sayar ("sides"): "Grow this square patch to 9 sides (now 3)"; Hat karo sayar; Kapatma kalan açık kenarı.
        /// </summary>
        public static string QuestSentence(Quest quest, int progress)
        {
            string name = Tutorial.ShapeName(quest.Type);
            string patch = name.Length > 0 ? "this " + name + " patch" : "this patch";
            switch (quest.Kind)
            {
                case QuestKind.Grow:
                    return "Grow " + patch + " to " + quest.Target + " sides (now " + progress + ")";
                case QuestKind.Track:
                    return "Extend this line to " + quest.Target + " tiles (now " + progress + ")";
                case QuestKind.Close:
                    return quest.IsTrack
                        ? "Close this line: " + progress + (progress == 1 ? " open end left" : " open ends left")
                        : "Close " + patch + ": " + progress + (progress == 1 ? " open side left" : " open sides left");
                default:
                    return "Energize " + patch;
            }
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
            if (preview.HasValue && (preview.Value.TilesGained > 0 || preview.Value.FinishesQuest || preview.Value.BreaksQuest))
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
            return "Bottleneck: " + JoinWithAnd(names); // sayı skorda (konsey: tekrar olmasın)
        }

        /// <summary>Oyun sonu: becerinin kazandırdığı karolar (gözden geçirme B3, B6).</summary>
        public static string EarnedLine(PlacementSession session)
        {
            int earned = session.TilesGained + session.QuestTilesGained;
            return session.Quests == null
                ? "Tiles earned +" + earned + " (perfect)"
                : "Tiles earned +" + earned + " (perfect " + session.TilesGained + " · quests " + session.QuestTilesGained + ")";
        }

        private static string JoinWithAnd(List<string> names)
        {
            if (names.Count <= 1)
            {
                return names.Count == 1 ? names[0] : string.Empty;
            }
            return string.Join(", ", names.GetRange(0, names.Count - 1)) + " and " + names[names.Count - 1];
        }

        /// <summary>Panelin en dar genişliği (piksel): "+n" gelip gidince panel ve tıklanmayan alan zıplamasın.</summary>
        public static int MinPanelTextWidth => Game.View.PixelFont.Measure("Close Triangle (99 open)");

        /// <summary>İhtiyaç panelinin en dar metin genişliği (önizleme "+n" gelince kutu zıplamasın).</summary>
        public static int MinNeedsTextWidth => Game.View.PixelFont.Measure("Triangle 999 +99");

        /// <summary>Hattın görünen adı (Ege, 2026-11-20: "Rail" yerine "Line"; minimalist çizgi).</summary>
        public const string LineName = "Line";

        /// <summary>Kenar türünün Türkçe adı.</summary>
        public static string NeedName(EdgeType type)
        {
            switch (type)
            {
                case EdgeType.Circle: return "Circle";
                case EdgeType.Triangle: return "Triangle";
                case EdgeType.Square: return "Square";
                case EdgeType.Cross: return "Plus";
                case EdgeType.Bolt: return "Bolt";
                case EdgeType.Track: return LineName;
                default: return "Blank";
            }
        }

        private static string Delta(int now, int then)
        {
            return then > now ? " +" + (then - now) : "";
        }
    }
}