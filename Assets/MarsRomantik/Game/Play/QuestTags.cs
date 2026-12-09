using System.Collections.Generic;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Play;
using MarsRomantik.Game.View;
using UnityEngine;

namespace MarsRomantik.Game.Play
{
    /// <summary>Haritadaki bir görev etiketi (arayüz pikselinde).</summary>
    public readonly struct QuestTag
    {
        public QuestTag(int questId, RectInt rect, string text, QuestKind kind = QuestKind.Grow)
        {
            QuestId = questId;
            Rect = rect;
            Text = text;
            Kind = kind;
        }

        /// <summary>Görevin türü (rozetin simgesi).</summary>
        public QuestKind Kind { get; }

        /// <summary>Görevin kimliği; eldeki görevin etiketi için <see cref="QuestTags.HandTag"/>.</summary>
        public int QuestId { get; }

        public RectInt Rect { get; }

        public string Text { get; }
    }

    /// <summary>
    /// Görev etiketleri (Backlog M3-4): haritadaki her görev, karosunun üstünde hedef ve ilerlemeyle kısa bir etiket
    /// taşır; aynı hücredeki etiketler üst üste yığılır (konsey, Parça 17). Eldeki karonun görevi, karo bir hücrenin
    /// üstündeyken orada görünür. Saf düzen hesabı; çizimi ve üzerine gelmeyi <see cref="HudView"/> yapar.
    /// </summary>
    public static class QuestTags
    {
        /// <summary>Eldeki görevin etiketinin kimliği (vurgulanacak açık kenarı yoktur).</summary>
        public const int HandTag = int.MinValue;

        /// <summary>Etiketin, karonun izdüşümündeki noktadan yukarı uzaklığı (piksel).</summary>
        public const int Lift = 6;

        /// <summary>Yığındaki etiketler arası boşluk (piksel).</summary>
        public const int Gap = 1;

        // ---------- Rozet (Ege, 2026-11-20: görevler karoları örtmesin; yazı az, sembol çok) ----------
        // Rozet: [tip simgesi][kısa sayı]. Tip simgesi Bauhaus rengindeki biçim (daire, üçgen, kare, artı), hat için ray
        // çubuğu; Enerji görevinde biçimin yanında şimşek. Sayı yalnızca ilerleme: "3/7". Tam ad sağ üstteki panelde durur.

        /// <summary>Rozetin yüksekliği (arayüz birimi).</summary>
        public const int BadgeHeight = 13;

        /// <summary>Rozetin iç boşluğu.</summary>
        public const int BadgePadding = 3;

        /// <summary>Simge kutusunun boyu: ilerleme halkası (2026-11-26: görev sembolü yenilendi) ve içinde biçim.</summary>
        public const int IconSize = 11;

        /// <summary>Halkanın içindeki biçimin boyu.</summary>
        public const int InnerIconSize = 6;

        /// <summary>Ödül çipinin genişliği ("+6": karo ödülü; nane zemin).</summary>
        public static int RewardChipWidth(int reward) => reward > 0 ? IconGap + PixelFont.Measure("+" + reward) + 6 : 0;

        /// <summary>İlerleme oranı 0..1 (halka); hedefi olmayan görevde -1.</summary>
        public static float ProgressFraction(Quest quest, int progress)
        {
            if ((quest.Kind != QuestKind.Grow && quest.Kind != QuestKind.Track) || quest.Target <= 0)
            {
                return -1f;
            }
            return Mathf.Clamp01(progress / (float)quest.Target);
        }

        /// <summary>Eldeki (henüz konmamış) görevin sütundaki yazısı.</summary>
        public const string NewQuestText = "NEW QUEST"; // "NEW" tek başına anlaşılmıyordu (QA, 2026-12-09)

        /// <summary>Simge ile sayı arası.</summary>
        public const int IconGap = 2;

        /// <summary>Haritadaki görevin rozet sayısı: Büyüt ve Hat "5/7", Kapatma kalan açık kenar "3", Enerji boş (şimşek simgesi).</summary>
        public static string Text(PlacementSession session, Quest quest)
        {
            return Text(quest, session.Quests.ProgressNow(session.Map, quest));
        }

        /// <summary>Verilen ilerlemeyle rozet sayısı (önizlemede hamleden sonraki ilerleme).</summary>
        public static string Text(Quest quest, int progress)
        {
            return StylePrototype.BadgeIconOnly ? MapText(quest, progress) : ProgressText(quest, progress);
        }

        /// <summary>
        /// Sade rozetin sayısı (görsel tur, 2026-11-29: haritadaki rozette hedef görünmüyordu, liste ile harita arasında göz
        /// gidip geliyordu): Büyüt ve Hat hedefi ("9"; ne kadar büyüdüğünü halka gösterir), Kapatma kalan açık kenarı,
        /// Enerji boş.
        /// </summary>
        public static string MapText(Quest quest, int progress)
        {
            switch (quest.Kind)
            {
                case QuestKind.Grow:
                case QuestKind.Track:
                    return quest.Target > 0 ? quest.Target.ToString() : string.Empty;
                case QuestKind.Energy:
                    return string.Empty;
                default:
                    return progress.ToString();
            }
        }

        /// <summary>
        /// İlerleme sayısı, görünümden bağımsız: "5/7" (Büyüt, Hat), kalan açık kenar (Kapatma). En sade görünümde rozet
        /// yalnızca simgedir; üzerine gelinen rozet bunu gösterir (Ege, 2026-11-24).
        /// </summary>
        public static string ProgressText(Quest quest, int progress)
        {
            switch (quest.Kind)
            {
                case QuestKind.Grow:
                case QuestKind.Track:
                    return progress + "/" + quest.Target;
                case QuestKind.Energy:
                    return string.Empty;
                default:
                    return progress.ToString();
            }
        }

        /// <summary>Eldeki görevin rozet sayısı: Büyüt "7+", Hat "+2" (hattı uzat), Enerji ve Kapatma boş.</summary>
        public static string HandText(Quest quest)
        {
            if (StylePrototype.BadgeIconOnly)
            {
                return string.Empty; // en sade görünüm: yalnızca simge (kırmızı çerçeve yeni görevi ayırır)
            }
            return HandProgressText(quest);
        }

        /// <summary>Eldeki görevin sayısı, görünümden bağımsız (sağ üstteki görev sütunu için).</summary>
        public static string HandProgressText(Quest quest)
        {
            switch (quest.Kind)
            {
                case QuestKind.Grow:
                    return quest.Target + "+";
                case QuestKind.Track:
                    return quest.IsOnMap ? quest.Target + "+" : "+" + quest.Target;
                default:
                    return string.Empty;
            }
        }

        /// <summary>Rozetin genişliği: kenar boşlukları, simge (Enerjide iki simge) ve sayı.</summary>
        public static int BadgeWidth(QuestKind kind, string text)
        {
            int width = 2 * BadgePadding + IconSize;
            if (kind == QuestKind.Energy || kind == QuestKind.Close)
            {
                width += IconGap + IconSize; // biçim + şimşek ya da bayrak
            }
            if (!string.IsNullOrEmpty(text))
            {
                width += IconGap + PixelFont.Measure(text);
            }
            return width;
        }

        /// <summary>
        /// Etiketleri yerleştirir: her biri çapasının (karonun ekrandaki yeri) üstünde ortalanır; aynı hücredekiler
        /// verilen sırayla yukarı doğru yığılır.
        /// </summary>
        public static void Layout(IReadOnlyList<(int questId, CellCoord cell, Vector2Int anchor, string text)> sources,
            List<QuestTag> into)
        {
            Layout(sources, into, null);
        }

        /// <summary>
        /// Etiketleri yerleştirir; önceki bir etiketle çakışan etiket yukarı kaydırılır (komşu hücrelerin etiketleri üst
        /// üste binmesin), <paramref name="avoid"/> alanlarından biriyle (sol üstteki panel gibi) çakışan etiket gösterilmez
        /// (gözden geçirme, oyuncu deneyimi turu).
        /// </summary>
        public static void Layout(IReadOnlyList<(int questId, CellCoord cell, Vector2Int anchor, string text)> sources,
            List<QuestTag> into, IReadOnlyList<RectInt> avoid)
        {
            var withKind = new List<(int, CellCoord, Vector2Int, string, QuestKind)>(sources.Count);
            foreach ((int questId, CellCoord cell, Vector2Int anchor, string text) in sources)
            {
                withKind.Add((questId, cell, anchor, text, QuestKind.Grow));
            }
            Layout(withKind, into, avoid);
        }

        /// <summary>Rozetleri yerleştirir (türüyle: Enerji rozeti iki simgelidir).</summary>
        public static void Layout(IReadOnlyList<(int questId, CellCoord cell, Vector2Int anchor, string text, QuestKind kind)> sources,
            List<QuestTag> into, IReadOnlyList<RectInt> avoid)
        {
            into.Clear();
            var stacked = new Dictionary<CellCoord, int>();
            int height = BadgeHeight;
            foreach ((int questId, CellCoord cell, Vector2Int anchor, string text, QuestKind kind) in sources)
            {
                stacked.TryGetValue(cell, out int level);
                stacked[cell] = level + 1;
                int width = BadgeWidth(kind, text);
                var rect = new RectInt(anchor.x - width / 2, anchor.y + Lift + level * (height + Gap), width, height);
                for (int guard = 0; guard < 8 && OverlapsAny(rect, into); guard++)
                {
                    rect.y += height + Gap;
                }
                if (avoid != null && OverlapsAny(rect, avoid))
                {
                    continue;
                }
                into.Add(new QuestTag(questId, rect, text, kind));
            }
        }

        private static bool OverlapsAny(RectInt rect, List<QuestTag> tags)
        {
            foreach (QuestTag tag in tags)
            {
                if (Grow(tag.Rect).Overlaps(rect))
                {
                    return true;
                }
            }
            return false;
        }

        private static bool OverlapsAny(RectInt rect, IReadOnlyList<RectInt> areas)
        {
            for (int i = 0; i < areas.Count; i++)
            {
                if (Grow(areas[i]).Overlaps(rect))
                {
                    return true;
                }
            }
            return false;
        }

        // Etiketin 1 piksellik dış çizgisi de sayılsın.
        private static RectInt Grow(RectInt rect) => new RectInt(rect.x - 1, rect.y - 1, rect.width + 2, rect.height + 2);

        /// <summary>Noktadaki en üstteki etiketin görevi; yoksa false.</summary>
        public static bool TryHit(IReadOnlyList<QuestTag> tags, Vector2Int pixel, out int questId)
        {
            for (int i = tags.Count - 1; i >= 0; i--)
            {
                if (tags[i].Rect.Contains(pixel))
                {
                    questId = tags[i].QuestId;
                    return true;
                }
            }
            questId = -1;
            return false;
        }
    }
}