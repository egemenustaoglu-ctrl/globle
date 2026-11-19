using System.Collections.Generic;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Tiles;

namespace MarsRomantik.Core.Play
{
    /// <summary>
    /// Üretim ve skor (Backlog M2-3, M2-4; GDD bölüm 7–8). Her element kenarı 1 birim üretir; bir grup büyüklüğü kadar,
    /// enerjiliyse büyüklüğünün çarpan katı kadar üretir. Daire, Üçgen, Kare ve Artı değeri o tipteki tüm grupların
    /// üretimleri toplamıdır; Şimşek ve hat skora girmez. Skor dört ihtiyacın en düşüğüdür.
    /// <para>
    /// Çarpan yüzde olarak verilir (200 = ×2). Tam sayı çarpanda yuvarlama yoktur; kesirli çarpanda yuvarlama tek
    /// noktada, ihtiyaç toplamında aşağı doğru yapılır. Gruplar artımlı tutulduğu için hesap grup sayısı kadardır.
    /// </para>
    /// </summary>
    public static class ScoreRules
    {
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

        /// <summary>Skor: dört ihtiyacın en düşüğü.</summary>
        public static int Score(CellMap map, int energyPercent)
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
