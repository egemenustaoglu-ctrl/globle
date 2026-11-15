using System.Collections.Generic;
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
        public static int[] NeedValues(HexMap map, int energyPercent)
        {
            GameConfig.ValidateEnergyPercent(energyPercent, nameof(energyPercent));
            var totals = new long[EdgeTypes.Count];
            foreach (ElementGroup group in map.Groups.GetGroups())
            {
                totals[(int)group.Type] += GroupProductionPercent(group, energyPercent);
            }
            var values = new int[Needs.Count];
            for (int i = 0; i < Needs.Count; i++)
            {
                values[i] = (int)(totals[(int)Needs[i]] / 100); // tek yuvarlama noktası: aşağı
            }
            return values;
        }

        /// <summary>Skor: dört ihtiyacın en düşüğü.</summary>
        public static int Score(HexMap map, int energyPercent)
        {
            return Min(NeedValues(map, energyPercent));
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
