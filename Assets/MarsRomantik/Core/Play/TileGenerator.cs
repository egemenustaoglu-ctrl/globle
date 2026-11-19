using System;
using System.Collections.Generic;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Tiles;

namespace MarsRomantik.Core.Play
{
    /// <summary>
    /// Tohumlu, prosedürel karo üretimi (GDD bölüm 9, Backlog M1-1). Beş adım:
    /// <list type="number">
    /// <item>Karodaki tip sayısı seçilir (Nötr hariç). "4 ve üzeri" kovasında 4'ten kenar sayısına (5; altı tip beş
    /// kenara sığmaz) kadar her değer eşit olasılıklıdır. Ağırlığı 0 olan tipler seçilemediği için tip sayısı havuzdaki
    /// tip sayısına kırpılır.</item>
    /// <item>Tipler ağırlıkla, tekrarsız seçilir.</item>
    /// <item>Elementlere, karıştırılmış sırayla, bitişik birer kenar yayı verilir (en az 1, kalan yere göre en çok 5).
    /// Her yay ayrı ayrı yapılandırmadaki olasılıkla ikiye bölünür; parçalar arasında en az bir kenar kalır. Yer
    /// yetmezse o yayın parçaları yeniden birleşir, bu yüzden gerçekleşen bölünme oranı yapılandırmadakinden
    /// biraz düşüktür.</item>
    /// <item>Hat seçildiyse aralıktaki sayıda hat kenarı, yaylardan boş kalan kenarlar arasından rastgele seçilir
    /// (bitişik olmak zorunda değil). Her element en az bir kenar alacağı için hat sayısı gerekirse
    /// <c>5 − element sayısı</c>'na kırpılır; bu durumda en az hat sayısının altına inebilir.</item>
    /// <item>Kalan kenarlar Nötr olur.</item>
    /// </list>
    /// Bütün rastgelelik verilen üreteçten gelir; aynı üreteç durumu aynı karoyu verir.
    /// </summary>
    public static class TileGenerator
    {
        private const int Edges = CellEdges.Count;

        /// <summary>"4 ve üzeri" kovasının alt sınırı.</summary>
        private const int ManyTypesMin = GameConfig.TypeCountBuckets - 1;

        private static readonly EdgeType[] Candidates =
        {
            EdgeType.Circle, EdgeType.Triangle, EdgeType.Square, EdgeType.Cross, EdgeType.Bolt, EdgeType.Track,
        };

        /// <summary>Bir karo üretir.</summary>
        public static Tile Generate(SeededRandom random, GameConfig config)
        {
            return Generate(random, config, null);
        }

        /// <summary>
        /// Bir karo üretir. <paramref name="needEdges"/> verilir ve deste dengesi açıksa (<see cref="GameConfig.DeckBalancePercent"/>),
        /// o ana kadar üretilmiş ihtiyaç kenarı sayıları (Daire, Üçgen, Kare, Artı) tip ağırlıklarını dengeler. Dengesi 0
        /// iken sonuç <paramref name="needEdges"/>'ten bağımsızdır (bugünkü deste birebir).
        /// </summary>
        public static Tile Generate(SeededRandom random, GameConfig config, int[] needEdges)
        {
            if (random == null)
            {
                throw new ArgumentNullException(nameof(random));
            }
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }

            // 1. Tip sayısı.
            var bucketWeights = new int[GameConfig.TypeCountBuckets];
            for (int bucket = 0; bucket < bucketWeights.Length; bucket++)
            {
                bucketWeights[bucket] = config.TypeCountWeight(bucket);
            }
            int typeCount = PickWeighted(random, bucketWeights);
            if (typeCount == ManyTypesMin)
            {
                typeCount = ManyTypesMin + random.NextInt(Math.Min(Candidates.Length, Edges) - ManyTypesMin + 1);
            }

            // 2. Tipler.
            List<EdgeType> types = PickTypes(random, config, typeCount, needEdges);
            bool hasTrack = types.Remove(EdgeType.Track);
            List<EdgeType> elements = types;

            int trackEdges = 0;
            if (hasTrack)
            {
                int wanted = config.TrackEdgesMin + random.NextInt(config.TrackEdgesMax - config.TrackEdgesMin + 1);
                trackEdges = Math.Min(wanted, Edges - elements.Count); // en az 1: hatlı karoda element sayısı en çok 4
            }

            // 3. Element yayları, dizilim.
            List<Arc> arcs = PickArcs(random, config, elements, Edges - trackEdges);
            var edges = new EdgeType[Edges]; // hepsi Nötr
            List<int> free = LayOut(random, arcs, edges);

            // 4. Hat kenarları boş kalan kenarlardan (bitişik olmak zorunda değil). 5. Kalanlar Nötr.
            Shuffle(random, free);
            for (int i = 0; i < trackEdges; i++)
            {
                edges[free[i]] = EdgeType.Track;
            }

            return Tile.FromEdges(edges);
        }

        /// <summary>Ağırlıklara göre bir indeks seçer. Ağırlıkların toplamı pozitif olmalı.</summary>
        private static int PickWeighted(SeededRandom random, IReadOnlyList<int> weights)
        {
            int total = 0;
            foreach (int weight in weights)
            {
                total += weight;
            }
            int roll = random.NextInt(total);
            for (int i = 0; i < weights.Count; i++)
            {
                roll -= weights[i];
                if (roll < 0)
                {
                    return i;
                }
            }
            throw new InvalidOperationException("Ağırlıklı seçim başarısız."); // toplam pozitifken olmaz
        }

        private static List<EdgeType> PickTypes(SeededRandom random, GameConfig config, int count, int[] needEdges)
        {
            var pool = new List<EdgeType>();
            var weights = new List<int>();
            foreach (EdgeType candidate in Candidates)
            {
                if (config.TypeWeight(candidate) > 0)
                {
                    pool.Add(candidate);
                    weights.Add(BalancedWeight(config, candidate, needEdges));
                }
            }

            var chosen = new List<EdgeType>();
            count = Math.Min(count, pool.Count);
            for (int n = 0; n < count; n++)
            {
                int index = PickWeighted(random, weights);
                chosen.Add(pool[index]);
                pool.RemoveAt(index);
                weights.RemoveAt(index);
            }
            return chosen;
        }

        /// <summary>
        /// Deste dengesiyle tip ağırlığı (tam sayı aritmetiği; platformdan bağımsız). İhtiyaç tipi t için, o ana kadarki
        /// toplam T ve tipin sayısı c ile: ağırlık × (100·D + 4·B·(T − 4c)) / (100·D), D = T + 24, B = denge yüzdesi; yani
        /// %100 dengede ortalamadan (ort. + 6) İhtiyaç olmayan tip ve denge 0 iken ağırlık aynı.
        /// </summary>
        private const long Sensitivity = 4;

        public static int BalancedWeight(GameConfig config, EdgeType type, int[] needEdges)
        {
            int weight = config.TypeWeight(type);
            if (config.DeckBalancePercent == 0 || needEdges == null)
            {
                return weight; // bugünkü deste birebir
            }
            // Denge açıkken bütün ağırlıklar ×100 ölçekte: aşağı yuvarlama yalnızca ihtiyaç tiplerini küçültmesin (konsey).
            int need = NeedIndex(type);
            if (need < 0 || weight == 0)
            {
                return weight * 100;
            }
            long total = 0;
            foreach (int count in needEdges)
            {
                total += count;
            }
            long d = total + 24;
            long numerator = 100L * d + Sensitivity * config.DeckBalancePercent * (total - 4L * needEdges[need]);
            numerator = Math.Max(5L * d, Math.Min(400L * d, numerator));
            return (int)Math.Max(1L, weight * 100L * numerator / (100L * d));
        }

        /// <summary>İhtiyaç tipinin sırası (Daire, Üçgen, Kare, Artı); değilse −1.</summary>
        public static int NeedIndex(EdgeType type)
        {
            switch (type)
            {
                case EdgeType.Circle: return 0;
                case EdgeType.Triangle: return 1;
                case EdgeType.Square: return 2;
                case EdgeType.Cross: return 3;
                default: return -1;
            }
        }

        /// <summary>Karodaki ihtiyaç kenarlarını sayaçlara ekler.</summary>
        public static void CountNeedEdges(Tile tile, int[] needEdges)
        {
            for (int i = 0; i < Edges; i++)
            {
                int need = NeedIndex(tile[(CellEdge)i]);
                if (need >= 0)
                {
                    needEdges[need]++;
                }
            }
        }

        private static List<Arc> PickArcs(SeededRandom random, GameConfig config, List<EdgeType> elements, int capacity)
        {
            // Uzunluklar karıştırılmış sırayla verilir; ağır (önce seçilen) tip uzun yaya kayırılmaz.
            var order = new List<EdgeType>(elements);
            Shuffle(random, order);

            var arcs = new List<Arc>();
            int used = 0;
            for (int i = 0; i < order.Count; i++)
            {
                int stillNeeded = order.Count - i - 1; // sonraki elementlere en az birer kenar
                int maxLength = Math.Min(Edges, capacity - used - stillNeeded);
                int length = 1 + random.NextInt(maxLength);
                used += length;

                if (length >= 2 && random.NextInt(100) < config.ArcSplitPercent)
                {
                    int first = 1 + random.NextInt(length - 1);
                    arcs.Add(new Arc(order[i], first));
                    arcs.Add(new Arc(order[i], length - first));
                }
                else
                {
                    arcs.Add(new Arc(order[i], length));
                }
            }
            return arcs;
        }

        /// <summary>
        /// Yayları karıştırıp çemberin etrafına dizer ve aralara boş kenar dağıtır. Bir yayın iki parçası arka
        /// arkaya gelirse aralarında en az bir boş kenar ayrılır; bütün bu zorunlu boşluklara yer yetmezse
        /// parçalar tek tek birleştirilir. Boş kalan kenarları döndürür.
        /// </summary>
        private static List<int> LayOut(SeededRandom random, List<Arc> arcs, EdgeType[] edges)
        {
            var free = new List<int>();
            if (arcs.Count == 0)
            {
                for (int i = 0; i < Edges; i++)
                {
                    free.Add(i);
                }
                return free;
            }

            Shuffle(random, arcs);
            int freeCount = Edges;
            foreach (Arc arc in arcs)
            {
                freeCount -= arc.Length;
            }
            while (CountTouchingParts(arcs) > freeCount)
            {
                MergeOneSplit(arcs);
            }

            // Zorunlu boşluklar: aynı tipin iki parçası arka arkaya ise araya 1.
            var gaps = new int[arcs.Count];
            int required = 0;
            for (int i = 0; i < arcs.Count; i++)
            {
                if (TouchesNext(arcs, i))
                {
                    gaps[i] = 1;
                    required++;
                }
            }
            for (int i = required; i < freeCount; i++)
            {
                gaps[random.NextInt(arcs.Count)]++;
            }

            int position = random.NextInt(Edges);
            for (int i = 0; i < arcs.Count; i++)
            {
                for (int k = 0; k < arcs[i].Length; k++)
                {
                    edges[position] = arcs[i].Type;
                    position = (position + 1) % Edges;
                }
                for (int k = 0; k < gaps[i]; k++)
                {
                    free.Add(position);
                    position = (position + 1) % Edges;
                }
            }
            return free;
        }

        /// <summary>i. yayın ardından (çemberde) aynı tipin diğer parçası mı geliyor.</summary>
        private static bool TouchesNext(List<Arc> arcs, int i)
        {
            return arcs.Count > 1 && arcs[i].Type == arcs[(i + 1) % arcs.Count].Type;
        }

        private static int CountTouchingParts(List<Arc> arcs)
        {
            int count = 0;
            for (int i = 0; i < arcs.Count; i++)
            {
                if (TouchesNext(arcs, i))
                {
                    count++;
                }
            }
            return count;
        }

        /// <summary>Aynı tipten iki parçayı (ilk bulunanı) tek yaya birleştirir.</summary>
        private static void MergeOneSplit(List<Arc> arcs)
        {
            for (int i = 0; i < arcs.Count; i++)
            {
                for (int j = i + 1; j < arcs.Count; j++)
                {
                    if (arcs[j].Type == arcs[i].Type)
                    {
                        arcs[i] = new Arc(arcs[i].Type, arcs[i].Length + arcs[j].Length);
                        arcs.RemoveAt(j);
                        return;
                    }
                }
            }
            throw new InvalidOperationException("Birleştirilecek parça yok."); // boşluk sayısı her zaman yeter
        }

        /// <summary>Fisher–Yates karıştırması.</summary>
        private static void Shuffle<T>(SeededRandom random, List<T> items)
        {
            for (int i = items.Count - 1; i > 0; i--)
            {
                int j = random.NextInt(i + 1);
                T swap = items[i];
                items[i] = items[j];
                items[j] = swap;
            }
        }

        private readonly struct Arc
        {
            public readonly EdgeType Type;
            public readonly int Length;

            public Arc(EdgeType type, int length)
            {
                Type = type;
                Length = length;
            }
        }
    }
}
