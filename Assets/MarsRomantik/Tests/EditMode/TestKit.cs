using System;
using System.Collections.Generic;
using System.Linq;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;
using UnityEngine;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>
    /// Testlerin ortak yardımcıları (gözden geçirme E3: önceden 14 yerde kopyaydı). Dosyalar
    /// <c>using static MarsRomantik.Tests.EditMode.TestKit;</c> ile kullanır.
    /// </summary>
    internal static class TestKit
    {
        /// <summary>Karoyu kısa yazımdan kurar (<see cref="TileText"/>).</summary>
        public static Tile T(string edges) => TileText.Parse(edges);

        /// <summary>Verilen karoları sırayla veren sınırlı kaynak.</summary>
        public static ListSource Source(params string[] tiles) => new ListSource(tiles.Select(TileText.Parse).ToArray());

        /// <summary>Başlangıç hücresinden en çok <paramref name="radius"/> komşu adımındaki hücreler (genişleyen sırayla).</summary>
        public static IEnumerable<CellCoord> Area(int radius)
        {
            var seen = new HashSet<CellCoord> { CellCoord.Origin };
            var ring = new List<CellCoord> { CellCoord.Origin };
            var all = new List<CellCoord> { CellCoord.Origin };
            for (int step = 0; step < radius; step++)
            {
                var next = new List<CellCoord>();
                foreach (CellCoord cell in ring)
                {
                    foreach (CellCoord neighbor in cell.Neighbors())
                    {
                        if (seen.Add(neighbor))
                        {
                            next.Add(neighbor);
                        }
                    }
                }
                all.AddRange(next);
                ring = next;
            }
            return all;
        }

        /// <summary>Başlangıç hücresinden verilen kenarlardan sırayla geçilerek varılan hücre: <c>At(4, 3)</c>.</summary>
        public static CellCoord At(params int[] edges)
        {
            CellCoord cell = CellCoord.Origin;
            foreach (int edge in edges)
            {
                cell = cell.Neighbor((CellEdge)edge);
            }
            return cell;
        }

        /// <summary>Varsayılan gezegende başlangıç hücresinin tam karşısındaki (en uzak) hücre.</summary>
        public static CellCoord Far
        {
            get
            {
                var layout = new CellLayout(Planet.Get(Planet.DefaultSize), 1.0);
                Vec3 start = layout.Normal(CellCoord.Origin);
                CellCoord best = CellCoord.Origin;
                double bestDot = double.PositiveInfinity;
                for (int i = 0; i < Planet.CellCountFor(Planet.DefaultSize); i++)
                {
                    var cell = new CellCoord(Planet.DefaultSize, i);
                    double dot = Vec3.Dot(layout.Normal(cell), start);
                    if (dot < bestDot)
                    {
                        bestDot = dot;
                        best = cell;
                    }
                }
                return best;
            }
        }

        /// <summary>Komşunun bu kenara bakan kenarı (karşı kenar).</summary>
        public static int Back(int edge) => (int)CellEdges.Opposite((CellEdge)edge);

        /// <summary>Beş harfli karo yazımında yalnızca verilen kenar(lar)ı verilen harf, gerisi N.</summary>
        public static string Only(char letter, params int[] edges)
        {
            var chars = new[] { 'N', 'N', 'N', 'N', 'N' };
            foreach (int edge in edges)
            {
                chars[edge] = letter;
            }
            return new string(chars);
        }

        /// <summary>
        /// Oturumu en çok <paramref name="moves"/> hamle oynar: eldeki karo ilk geçerli sınır hücresine konur, hiçbir yere
        /// konamazsa alta gönderilir (gönderilemezse durur).
        /// </summary>
        public static PlacementSession PlayFirstLegal(PlacementSession session, int moves)
        {
            for (int move = 0; move < moves && session.HasHand && !session.IsOver; move++)
            {
                bool placed = false;
                foreach (CellCoord cell in session.Map.GetFrontierSorted())
                {
                    if (session.TryPlaceHand(cell) == PlacementResult.Ok)
                    {
                        placed = true;
                        break;
                    }
                }
                if (!placed && !session.TrySendHandToBottom())
                {
                    break;
                }
            }
            return session;
        }

        /// <summary>
        /// Mesh'in parmak izi (altın değer testleri için): köşe sayısı, ağırlıklı köşe toplamı ve üçgen sırası hash'i.
        /// Altın değer yenilenecekse aynı fonksiyonla, bilinçli bir görsel değişiklikten sonra yeniden üretilir.
        /// </summary>
        public static (int count, double sum, long triangles) Fingerprint(Mesh mesh)
        {
            Vector3[] v = mesh.vertices;
            double sum = 0;
            for (int k = 0; k < v.Length; k++)
            {
                sum += v[k].x * (k % 7 + 1) + v[k].y * (k % 5 + 1) * 3 + v[k].z * (k % 3 + 1) * 7;
            }
            long hash = 17;
            unchecked
            {
                foreach (int index in mesh.triangles)
                {
                    hash = hash * 31 + index;
                }
            }
            return (v.Length, sum, hash);
        }
    }
}