using System.Collections.Generic;
using MarsRomantik.Core.Hex;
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

        /// <summary>Haritadaki görevin kısa etiketi: "Büyüt 5/7", "Hat 2/5", "Enerji", "Bayrak 3".</summary>
        public static string Text(PlacementSession session, Quest quest)
        {
            int progress = QuestBook.Progress(session.Map, quest);
            switch (quest.Kind)
            {
                case QuestKind.Grow:
                    return "Büyüt " + progress + "/" + quest.Target;
                case QuestKind.Track:
                    return "Hat " + progress + "/" + quest.Target;
                case QuestKind.Energy:
                    return "Enerji";
                default:
                    return "Bayrak " + progress;
            }
        }

        /// <summary>Eldeki görevin etiketi: "Elde Büyüt Üçgen 7+".</summary>
        public static string HandText(Quest quest) => "Elde " + HudText.QuestLabel(quest);

        /// <summary>
        /// Etiketleri yerleştirir: her biri çapasının (karonun ekrandaki yeri) üstünde ortalanır; aynı hücredekiler
        /// verilen sırayla yukarı doğru yığılır.
        /// </summary>
        public static void Layout(IReadOnlyList<(int questId, HexCoord cell, Vector2Int anchor, string text)> sources,
            List<QuestTag> into)
        {
            into.Clear();
            var stacked = new Dictionary<HexCoord, int>();
            int height = PixelUi.ButtonHeight(1);
            foreach ((int questId, HexCoord cell, Vector2Int anchor, string text) in sources)
            {
                stacked.TryGetValue(cell, out int level);
                stacked[cell] = level + 1;
                int width = PixelUi.ButtonWidth(text, 1);
                var rect = new RectInt(anchor.x - width / 2, anchor.y + Lift + level * (height + Gap), width, height);
                into.Add(new QuestTag(questId, rect, text));
            }
        }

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