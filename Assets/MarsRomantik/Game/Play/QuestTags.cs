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
        public QuestTag(int questId, RectInt rect, string text)
        {
            QuestId = questId;
            Rect = rect;
            Text = text;
        }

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

        /// <summary>Haritadaki görevin etiketi: "Büyüt Üçgen 5/7", "Hat 2/5", "Enerji Kare", "Bayrak Daire 3 kaldı".</summary>
        public static string Text(PlacementSession session, Quest quest)
        {
            int progress = session.Quests.ProgressNow(session.Map, quest);
            switch (quest.Kind)
            {
                // Tip de yazılır: aynı karoda birden çok blok olabilir (gözden geçirme B4).
                case QuestKind.Grow:
                    return "Grow " + HudText.NeedName(quest.Type) + " " + progress + "/" + quest.Target;
                case QuestKind.Track:
                    return "Rail " + progress + "/" + quest.Target;
                case QuestKind.Energy:
                    return "Power " + HudText.NeedName(quest.Type);
                default:
                    return "Close " + HudText.NeedName(quest.Type) + " (" + progress + " open)";
            }
        }

        /// <summary>Eldeki görevin etiketi: "Elde Büyüt Üçgen 7+".</summary>
        public static string HandText(Quest quest) => "Hand: " + HudText.QuestLabel(quest);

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
            into.Clear();
            var stacked = new Dictionary<CellCoord, int>();
            int height = PixelUi.ButtonHeight(1);
            foreach ((int questId, CellCoord cell, Vector2Int anchor, string text) in sources)
            {
                stacked.TryGetValue(cell, out int level);
                stacked[cell] = level + 1;
                int width = PixelUi.ButtonWidth(text, 1);
                var rect = new RectInt(anchor.x - width / 2, anchor.y + Lift + level * (height + Gap), width, height);
                for (int guard = 0; guard < 8 && OverlapsAny(rect, into); guard++)
                {
                    rect.y += height + Gap;
                }
                if (avoid != null && OverlapsAny(rect, avoid))
                {
                    continue;
                }
                into.Add(new QuestTag(questId, rect, text));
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