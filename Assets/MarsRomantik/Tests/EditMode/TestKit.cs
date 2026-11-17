using System;
using System.Collections.Generic;
using System.Linq;
using MarsRomantik.Core.Hex;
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

        /// <summary>Merkezden <paramref name="radius"/> adımlık altıgen alandaki hücreler.</summary>
        public static IEnumerable<HexCoord> Area(int radius)
        {
            for (int q = -radius; q <= radius; q++)
            {
                for (int r = Math.Max(-radius, -q - radius); r <= Math.Min(radius, -q + radius); r++)
                {
                    yield return new HexCoord(q, r);
                }
            }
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
                foreach (HexCoord cell in session.Map.GetFrontierSorted())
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