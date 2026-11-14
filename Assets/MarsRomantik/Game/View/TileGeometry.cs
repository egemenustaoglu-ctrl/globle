using System;
using MarsRomantik.Core.Hex;
using UnityEngine;

namespace MarsRomantik.Game.View
{
    /// <summary>
    /// Karo görünümünün geometri sözleşmesi (Proje Planı 3.4 ile aynı). Karo yerel uzayda, XZ
    /// düzleminde, merkezi orijinde durur. Kenar i'nin yönü, HexLayout'un o yöndeki komşu hücre
    /// merkezine baktığı yöndür: açı = −60° · i (yukarıdan bakınca saat yönünde).
    /// <para>
    /// Kenar i'nin dilimi, merkez ile kenarın iki köşesinin oluşturduğu eşkenar üçgendir.
    /// </para>
    /// </summary>
    public static class TileGeometry
    {
        private const float Sqrt3 = 1.7320508f;

        /// <summary>Dilim sayısı; kenar sayısına eşittir.</summary>
        public const int SliceCount = HexDirections.Count;

        /// <summary>Kenar i'nin yön açısı (radyan); (cos, 0, sin) ile yöne çevrilir.</summary>
        public static float EdgeAngle(int edgeIndex)
        {
            ValidateIndex(edgeIndex);
            return -Mathf.PI / 3f * edgeIndex;
        }

        /// <summary>Merkezden kenar i'nin orta noktasına bakan birim vektör.</summary>
        public static Vector3 EdgeDirection(int edgeIndex)
        {
            float a = EdgeAngle(edgeIndex);
            return new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
        }

        /// <summary>Kenar i boyunca uzanan birim vektör (yöne dik, yatay).</summary>
        public static Vector3 EdgeTangent(int edgeIndex)
        {
            float a = EdgeAngle(edgeIndex);
            return new Vector3(-Mathf.Sin(a), 0f, Mathf.Cos(a));
        }

        /// <summary>Kenar i'nin, bir önceki kenarla (i − 1) paylaştığı köşe.</summary>
        public static Vector3 CornerBefore(int edgeIndex, float cornerRadius)
        {
            return CornerAt(EdgeAngle(edgeIndex) + Mathf.PI / 6f, cornerRadius);
        }

        /// <summary>Kenar i'nin, bir sonraki kenarla (i + 1) paylaştığı köşe.</summary>
        public static Vector3 CornerAfter(int edgeIndex, float cornerRadius)
        {
            return CornerAt(EdgeAngle(edgeIndex) - Mathf.PI / 6f, cornerRadius);
        }

        /// <summary>Merkezden kenar orta noktasına uzaklık.</summary>
        public static float Apothem(float cornerRadius)
        {
            return cornerRadius * Sqrt3 / 2f;
        }

        /// <summary>Dilim üçgeninin iç teğet çemberinin merkezi; dilim şekilleri buraya oturur.</summary>
        public static Vector3 SliceAnchor(int edgeIndex, float cornerRadius)
        {
            return EdgeDirection(edgeIndex) * (cornerRadius / Sqrt3);
        }

        /// <summary>Dilim üçgeninin iç teğet çemberinin yarıçapı; şekiller bundan taşmamalı.</summary>
        public static float SliceInradius(float cornerRadius)
        {
            return cornerRadius / (2f * Sqrt3);
        }

        private static Vector3 CornerAt(float angle, float cornerRadius)
        {
            return new Vector3(Mathf.Cos(angle) * cornerRadius, 0f, Mathf.Sin(angle) * cornerRadius);
        }

        private static void ValidateIndex(int edgeIndex)
        {
            if (edgeIndex < 0 || edgeIndex >= SliceCount)
            {
                throw new ArgumentOutOfRangeException(nameof(edgeIndex), edgeIndex, "Kenar indeksi 0 ile 5 arasında olmalı.");
            }
        }
    }
}
