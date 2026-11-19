using System.Collections.Generic;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Tiles;

namespace MarsRomantik.Core.Play
{
    /// <summary>
    /// Üretim ve puan (Backlog M2-3, M2-4; GDD bölüm 7–8). Her element kenarı 1 birim üretir; bir grup büyüklüğü kadar,
    /// enerjiliyse büyüklüğünün çarpan katı kadar üretir. Daire, Üçgen, Kare ve Artı değeri o tipteki tüm grupların
    /// üretimleri toplamıdır; Şimşek ve hat sayılmaz. İhtiyaçlar gösterge ve görev hedefidir; skor (kural sürümü 11'den
    /// beri) yerleştirme, kenar, kusursuzluk ve görev puanlarının toplamıdır (<see cref="TilePoints"/> ve ötesi).
    /// <para>
    /// Çarpan yüzde olarak verilir (200 = ×2). Tam sayı çarpanda yuvarlama yoktur; kesirli çarpanda yuvarlama tek
    /// noktada, ihtiyaç toplamında aşağı doğru yapılır. Gruplar artımlı tutulduğu için hesap grup sayısı kadardır.
    /// </para>
    /// </summary>
    public static class ScoreRules
    {
        // ---------- Puan (Ege'nin kararı, 2026-11-19; kural sürümü 11) ----------
        // Skor artık biriken puandır: her karo taban puan, her değen kenar puan (uyan kenar daha çok), kusursuz yerleştirme
        // ve görev ek puan verir. İhtiyaçlar (Daire, Üçgen, Kare, Artı) gösterge olarak kalır; Büyüt görevleri onları kullanır.

        /// <summary>Konan her karonun taban puanı.</summary>
        public const int TilePoints = 10;

        /// <summary>Komşusuyla uyan (aynı tipte) her kenarın puanı.</summary>
        public const int MatchPoints = 5;

        /// <summary>Komşusuna değen ama uymayan her kenarın puanı.</summary>
        public const int TouchPoints = 2;

        /// <summary>Kusursuz olan her hücrenin puanı (yeni karo ya da komşusu; hücre başına bir kez).</summary>
        public const int PerfectPoints = 25;

        /// <summary>Tamamlanan görevin taban puanı.</summary>
        public const int QuestPointsBase = 50;

        /// <summary>Görev hedefinin her birimi için ek puan (büyük hedef, zor görev, çok puan).</summary>
        public const int QuestPointsPerTarget = 5;

        /// <summary>Enerjili gruba bağlanan uyan kenarın puan çarpanı (Ege'nin kararı, 2026-11-19: enerji puanı ikiye katlar).</summary>
        public const int EnergizedMatchMultiplier = 2;

        /// <summary>Hat taşıyan karo konunca, hattın o anki uzunluğunun (karo) her birimi için puan.</summary>
        public const int RailPointsPerTile = 2;

        /// <summary>
        /// Karonun yerleştirme puanı (karo haritaya konduktan sonra çağrılır; <paramref name="fits"/> konmadan önceki kenar
        /// uyumlarıdır):
        /// <list type="bullet">
        /// <item>taban <see cref="TilePoints"/>;</item>
        /// <item>uyan element ya da hat kenarı <see cref="MatchPoints"/>; kenarın grubu enerjiliyse ×<see cref="EnergizedMatchMultiplier"/>;</item>
        /// <item>uyan Nötr–Nötr kenarı ve uymayan değen kenar <see cref="TouchPoints"/>;</item>
        /// <item>karo hat taşıyorsa hattın uzunluğu × <see cref="RailPointsPerTile"/>.</item>
        /// </list>
        /// </summary>
        public static int PlacementPoints(CellMap map, CellCoord cell, Tile tile, EdgeFit[] fits)
        {
            int points = TilePoints;
            for (int i = 0; i < fits.Length; i++)
            {
                EdgeFit fit = fits[i];
                if (fit == EdgeFit.Open)
                {
                    continue;
                }
                EdgeType type = tile[(CellEdge)i];
                if (fit != EdgeFit.Match || type == EdgeType.Neutral)
                {
                    points += TouchPoints;
                    continue;
                }
                bool energized = map.Groups.TryGetGroup(cell, (CellEdge)i, out ElementGroup group) && group.IsEnergized;
                points += energized ? MatchPoints * EnergizedMatchMultiplier : MatchPoints;
            }
            if (map.Tracks.TryGetLine(cell, out TrackLine line))
            {
                points += line.Length * RailPointsPerTile;
            }
            return points;
        }

        /// <summary>Haritadaki en uzun hattın uzunluğu (karo); hat yoksa 0. Sol üst paneldeki "Rail" satırı.</summary>
        public static int LongestRail(CellMap map)
        {
            int longest = 0;
            foreach (TrackLine line in map.Tracks.GetLines())
            {
                longest = System.Math.Max(longest, line.Length);
            }
            return longest;
        }

        /// <summary>Enerjili element grubu sayısı. Sol üst paneldeki "Power" satırı.</summary>
        public static int EnergizedGroups(CellMap map)
        {
            List<ElementGroup> groups = _groupBuffer ?? (_groupBuffer = new List<ElementGroup>());
            groups.Clear();
            map.Groups.GetGroups(groups);
            int count = 0;
            foreach (ElementGroup group in groups)
            {
                if (group.IsEnergized)
                {
                    count++;
                }
            }
            return count;
        }

        /// <summary>Tamamlanan görevin puanı: taban ve hedefin her birimi için ek puan.</summary>
        public static int QuestPoints(Quest quest)
        {
            return QuestPointsBase + QuestPointsPerTarget * System.Math.Max(0, quest.Target);
        }

        /// <summary>Dört ihtiyaç, sırasıyla Daire, Üçgen, Kare, Artı.</summary>
        public static readonly IReadOnlyList<EdgeType> Needs =
            new[] { EdgeType.Circle, EdgeType.Triangle, EdgeType.Square, EdgeType.Cross };

        /// <summary>Bir grubun üretimi, yüzde birim olarak (yuvarlanmadan): büyüklük × 100, enerjiliyse × çarpan.</summary>
        public static long GroupProductionPercent(ElementGroup group, int energyPercent)
        {
            return (long)group.Size * (group.IsEnergized ? energyPercent : 100);
        }

        /// <summary>Her ihtiyacın değeri (o tipteki grupların üretimleri toplamı), <see cref="Needs"/> sırasıyla.</summary>
        public static int[] NeedValues(CellMap map, int energyPercent)
        {
            var values = new int[Needs.Count];
            NeedValues(map, energyPercent, values);
            return values;
        }

        // Ana iş parçacığında tekrar kullanılan tamponlar: önizleme her hücre ve dönüş için çağrılabilir.
        [System.ThreadStatic] private static List<ElementGroup> _groupBuffer;
        [System.ThreadStatic] private static long[] _totalBuffer;

        /// <summary><see cref="NeedValues(CellMap, int)"/>'in bellek ayırmayan biçimi: sonuç 4 elemanlı diziye yazılır.</summary>
        public static void NeedValues(CellMap map, int energyPercent, int[] into)
        {
            GameConfig.ValidateEnergyPercent(energyPercent, nameof(energyPercent));
            if (into == null || into.Length != Needs.Count)
            {
                throw new System.ArgumentException("Dört elemanlı dizi gerekir.", nameof(into));
            }
            List<ElementGroup> groups = _groupBuffer ?? (_groupBuffer = new List<ElementGroup>());
            long[] totals = _totalBuffer ?? (_totalBuffer = new long[EdgeTypes.Count]);
            groups.Clear();
            System.Array.Clear(totals, 0, totals.Length);
            map.Groups.GetGroups(groups);
            foreach (ElementGroup group in groups)
            {
                totals[(int)group.Type] += GroupProductionPercent(group, energyPercent);
            }
            for (int i = 0; i < Needs.Count; i++)
            {
                into[i] = (int)(totals[(int)Needs[i]] / 100); // tek yuvarlama noktası: aşağı
            }
        }

        /// <summary>
        /// Önizleme (Backlog M2-5): karo (dönüşü uygulanmış haliyle) hücreye konsaydı ihtiyaçlar ne olurdu. Harita, sınır
        /// ve geri alma kaydı değişmez: yalnızca grupların günlüğünde bir deneme çerçevesi açılır ve hemen geri sarılır.
        /// Karo oraya konamıyorsa false.
        /// </summary>
        public static bool TryPreviewNeeds(CellMap map, CellCoord cell, Tile tile, int energyPercent, int[] into)
        {
            if (map.CheckPlacement(cell, tile) != PlacementResult.Ok)
            {
                return false;
            }
            map.Groups.OnPlaced(cell, tile);
            try
            {
                NeedValues(map, energyPercent, into);
            }
            finally
            {
                map.Groups.OnRemoved(cell);
            }
            return true;
        }

        /// <summary>Dört ihtiyacın en düşüğü (kural sürümü 10'a kadar skor buydu; şimdi denge ölçüsü).</summary>
        public static int MinNeed(CellMap map, int energyPercent)
        {
            return Min(NeedValues(map, energyPercent));
        }

        /// <summary>
        /// Gezegen bonusu (Ege'nin kararı, 2026-11-19): gezegen tamamen kaplandıysa skor yüzde
        /// <paramref name="bonusPercent"/> ile çarpılır, aşağı yuvarlanır; değilse aynen döner.
        /// </summary>
        public static int WithPlanetBonus(int score, CellMap map, int bonusPercent)
        {
            return map.IsFull ? (int)((long)score * bonusPercent / 100) : score;
        }

        /// <summary>Dizinin en küçüğü.</summary>
        public static int Min(int[] values)
        {
            int min = values[0];
            for (int i = 1; i < values.Length; i++)
            {
                if (values[i] < min)
                {
                    min = values[i];
                }
            }
            return min;
        }
    }
}
