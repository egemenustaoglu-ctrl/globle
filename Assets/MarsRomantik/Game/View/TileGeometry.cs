using System;
using MarsRomantik.Core.Grid;
using UnityEngine;

namespace MarsRomantik.Game.View
{
    /// <summary>
    /// Karo görünümünün düzenli geometrisi: düzlemsel Kahire beşgeni (kar kare duali), yönelim K = 0, boyut 1, karo yerel
    /// uzayında XZ düzleminde, merkezi (köşelerin ortalaması) orijinde. Köşe i kenar i'nin başıdır (yukarıdan bakınca saat
    /// yönünde). Gezegendeki hücrelerin şekli kendi köşelerinden gelir (<see cref="CellShape"/>); düzenli şekil deste
    /// önizlemesi ve hücre dışındaki karo içindir. Diğer yönelimler bu şeklin 90°·K saat yönünün tersine dönmüşüdür
    /// (<see cref="Rotate"/>). Ölçek (<c>scale</c>) karolar arası boşluk için şekli merkeze göre küçültür.
    /// <para>
    /// Kenar i'nin dilimi, merkez ile kenarın iki köşesinin oluşturduğu üçgendir; dilimler eşit değildir (kısa taban dilimi
    /// küçüktür).
    /// </para>
    /// </summary>
    public static class TileGeometry
    {
        /// <summary>Dilim sayısı; kenar sayısına eşittir.</summary>
        public const int SliceCount = CellEdges.Count;

        private static readonly Vector3[] Corners = BuildCorners();

        /// <summary>Düzenli şeklin yönelim sayısı (90°'lik dönüşler; gezegende hücre şekilleri kendi köşelerinden gelir).</summary>
        public const int Orientations = 4;

        // Düzlemsel Kahire beşgeni (kar kare duali): açılar 120, 120, 90, 120, 90; alanı köşe yarıçapı 1 olan altıgeninki.
        // Saat yönünde: taban sağ ucu, taban sol ucu, sol 90° köşe, tepe, sağ 90° köşe; merkez köşelerin ortalaması.
        private static Vector3[] BuildCorners()
        {
            double b = (Math.Sqrt(3.0) - 1.0) / 2.0, c = Math.Sqrt(3.0) / 2.0, h = c + 0.5;
            double[] x = { b, -b, -c, 0.0, c };
            double[] z = { 0.0, 0.0, c, h, c };
            double area = 0.0, cx = 0.0, cz = 0.0;
            for (int i = 0; i < SliceCount; i++)
            {
                int n = (i + 1) % SliceCount;
                area += x[i] * z[n] - x[n] * z[i];
                cx += x[i] / SliceCount;
                cz += z[i] / SliceCount;
            }
            double scale = Math.Sqrt(3.0 * Math.Sqrt(3.0) / 2.0 / (Math.Abs(area) / 2.0));
            var corners = new Vector3[SliceCount];
            for (int i = 0; i < SliceCount; i++)
            {
                corners[i] = new Vector3((float)((x[i] - cx) * scale), 0f, (float)((z[i] - cz) * scale));
            }
            return corners;
        }

        /// <summary>Yerel vektörü K yönelimine çevirir (90°·K saat yönünün tersine, yukarıdan bakınca).</summary>
        public static Vector3 Rotate(Vector3 v, int k)
        {
            switch (k)
            {
                case 0: return v;
                case 1: return new Vector3(-v.z, v.y, v.x);
                case 2: return new Vector3(-v.x, v.y, -v.z);
                case 3: return new Vector3(v.z, v.y, -v.x);
                default: throw new ArgumentOutOfRangeException(nameof(k), k, "Yönelim 0 ile 3 arasında olmalı.");
            }
        }

        /// <summary>Kenar i'nin başındaki köşe (kenar i − 1 ile ortak).</summary>
        public static Vector3 CornerBefore(int edgeIndex, float scale)
        {
            ValidateIndex(edgeIndex);
            return Corners[edgeIndex] * scale;
        }

        /// <summary>Kenar i'nin sonundaki köşe (kenar i + 1 ile ortak).</summary>
        public static Vector3 CornerAfter(int edgeIndex, float scale)
        {
            ValidateIndex(edgeIndex);
            return Corners[(edgeIndex + 1) % SliceCount] * scale;
        }

        /// <summary>Merkezden kenar i'nin orta noktasına bakan birim vektör.</summary>
        public static Vector3 EdgeDirection(int edgeIndex)
        {
            return EdgeMid(edgeIndex, 1f).normalized;
        }

        /// <summary>Kenar i'nin orta noktası.</summary>
        public static Vector3 EdgeMid(int edgeIndex, float scale)
        {
            return (CornerBefore(edgeIndex, scale) + CornerAfter(edgeIndex, scale)) * 0.5f;
        }

        /// <summary>Merkezden kenar i'nin doğrusuna dik uzaklık.</summary>
        public static float Apothem(int edgeIndex, float scale)
        {
            Vector3 a = CornerBefore(edgeIndex, scale);
            Vector3 b = CornerAfter(edgeIndex, scale);
            Vector3 edge = b - a;
            return Mathf.Abs(edge.x * (-a.z) - edge.z * (-a.x)) / edge.magnitude;
        }

        /// <summary>Merkezden en yakın kenara uzaklık (iç teğet çemberinin yarıçapı).</summary>
        public static float MinApothem(float scale)
        {
            float min = float.MaxValue;
            for (int i = 0; i < SliceCount; i++)
            {
                min = Mathf.Min(min, Apothem(i, scale));
            }
            return min;
        }

        /// <summary>Kenarlar ortalaması: düzenli boşluk ve öteleme hesapları bu uzaklıkla yapılır.</summary>
        public static readonly float MeanApothem = ComputeMeanApothem();

        private static float ComputeMeanApothem()
        {
            float sum = 0f;
            for (int i = 0; i < SliceCount; i++)
            {
                sum += Apothem(i, 1f);
            }
            return sum / SliceCount;
        }

        /// <summary>Dilim i'nin (merkez, iki köşe) iç teğet çemberinin merkezi; semboller buraya oturur.</summary>
        public static Vector3 SliceAnchor(int edgeIndex, float scale)
        {
            Vector3 a = CornerBefore(edgeIndex, scale);
            Vector3 b = CornerAfter(edgeIndex, scale);
            float la = b.magnitude, lb = a.magnitude, lo = (b - a).magnitude;
            return (a * la + b * lb) / (la + lb + lo);
        }

        /// <summary>Dilim i'nin iç teğet çemberinin yarıçapı.</summary>
        public static float SliceInradius(int edgeIndex, float scale)
        {
            Vector3 a = CornerBefore(edgeIndex, scale);
            Vector3 b = CornerAfter(edgeIndex, scale);
            float area2 = Mathf.Abs(a.x * b.z - a.z * b.x);
            return area2 / (a.magnitude + b.magnitude + (b - a).magnitude);
        }

        /// <summary>En küçük dilimin iç teğet çemberi: temel sembol boyutu bundan türer (her dilime sığar).</summary>
        public static float SliceInradius(float scale)
        {
            float min = float.MaxValue;
            for (int i = 0; i < SliceCount; i++)
            {
                min = Mathf.Min(min, SliceInradius(i, scale));
            }
            return min;
        }

        private static void ValidateIndex(int edgeIndex)
        {
            if (edgeIndex < 0 || edgeIndex >= SliceCount)
            {
                throw new ArgumentOutOfRangeException(nameof(edgeIndex), edgeIndex, "Kenar indeksi 0 ile 4 arasında olmalı.");
            }
        }
    }
}
