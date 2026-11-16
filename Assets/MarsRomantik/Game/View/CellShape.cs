using System;
using MarsRomantik.Core.Hex;
using UnityEngine;

namespace MarsRomantik.Game.View
{
    /// <summary>
    /// Bir hücrenin görünümdeki çokgeni (Organik-Altigen-Arastirma.md §3.2). Karo yerel uzayında, altıgen boyutu 1 için,
    /// merkez orijinde; köşe i kenar i ile kenar i − 1'in ortak köşesidir (<see cref="TileGeometry.CornerBefore"/>
    /// sözleşmesi). Düzenli şekil <see cref="TileGeometry"/>'nin formüllerini birebir verir; organik şekil
    /// <see cref="OrganicHexField"/>'ten gelir.
    /// <para>
    /// Kenar kapısı (port) kenarın hat ve komşulukla buluştuğu noktadır: kenarın orta noktası. Karolar arası boşluk
    /// <see cref="Inset"/> ile açılır: düzenli şekilde merkeze ölçekleme (bugünkü görünüm), organik şekilde kenar
    /// normalleri boyunca eşit içe öteleme. Kapı da normal boyunca içe kayar; böylece iki komşunun kapıları boşluğun
    /// iki yanında karşı karşıya kalır ve hat kesintisiz okunur.
    /// </para>
    /// </summary>
    public readonly struct CellShape
    {
        private const int N = TileGeometry.SliceCount;
        private static readonly float Sqrt3 = Mathf.Sqrt(3f);

        private readonly Vector3[] _corners; // null: düzenli şekil
        private readonly Vector3[] _ports;
        private readonly float _radius;      // düzenli şeklin köşe yarıçapı

        private CellShape(float radius)
        {
            _corners = null;
            _ports = null;
            _radius = radius;
        }

        private CellShape(Vector3[] corners, Vector3[] ports)
        {
            _corners = corners;
            _ports = ports;
            _radius = 0f;
        }

        /// <summary>Düzenli birim altıgen (köşe yarıçapı 1). <c>default(CellShape)</c> da bilerek bununla aynıdır.</summary>
        public static CellShape Regular => new CellShape(1f);


        /// <summary>
        /// Organik alandaki hücrenin şekli, karo yerel uzayında ve boyut 1'e ölçekli. Titreme 0 ise düzenli şekil döner.
        /// </summary>
        public static CellShape FromField(OrganicHexField field, HexCoord cell)
        {
            if (field.Jitter == 0.0)
            {
                return Regular;
            }
            WorldPoint center = field.Layout.CellToWorld(cell);
            double inverse = 1.0 / field.Layout.Size;
            var corners = new Vector3[N];
            for (int i = 0; i < N; i++)
            {
                WorldPoint corner = field.Corner(cell, i);
                corners[i] = new Vector3((float)((corner.X - center.X) * inverse), 0f, (float)((corner.Z - center.Z) * inverse));
            }
            return FromCorners(corners);
        }

        /// <summary>
        /// Altı köşeden (saat yönünde, köşe i = kenar i'nin önceki köşesi) şekil. Çokgen dışbükey olmalı ve merkezi
        /// içermeli; değilse ArgumentException.
        /// </summary>
        public static CellShape FromCorners(Vector3[] corners)
        {
            if (corners == null || corners.Length != N)
            {
                throw new ArgumentException("Altı köşe gerekir.", nameof(corners));
            }
            var copy = new Vector3[N];
            var ports = new Vector3[N];
            for (int i = 0; i < N; i++)
            {
                copy[i] = new Vector3(corners[i].x, 0f, corners[i].z);
            }
            for (int i = 0; i < N; i++)
            {
                Vector3 a = copy[i];
                Vector3 b = copy[(i + 1) % N];
                Vector3 c = copy[(i + 2) % N];
                if (Cross(b - a, c - b) >= 0f)
                {
                    throw new ArgumentException("Şekil dışbükey ve saat yönünde olmalı (köşe " + (i + 1) % N + ").", nameof(corners));
                }
                if (Cross(b - a, -a) >= 0f)
                {
                    throw new ArgumentException("Merkez şeklin içinde olmalı (kenar " + i + ").", nameof(corners));
                }
                ports[i] = (a + b) * 0.5f;
            }
            return new CellShape(copy, ports);
        }

        /// <summary>Altı köşeyi verilen diziye yazar (köşe i = kenar i'nin önceki köşesi).</summary>
        public void CopyCorners(Vector3[] into)
        {
            if (into == null || into.Length < N)
            {
                throw new ArgumentException("En az altı elemanlı dizi gerekir.", nameof(into));
            }
            for (int i = 0; i < N; i++)
            {
                into[i] = CornerBefore(i);
            }
        }

        /// <summary>Şekil düzenli altıgen mi (bugünkü görünümün formülleri).</summary>
        public bool IsRegular => _corners == null;

        /// <summary>Kenar i'nin, bir önceki kenarla paylaştığı köşe.</summary>
        public Vector3 CornerBefore(int edgeIndex)
        {
            ValidateIndex(edgeIndex);
            return IsRegular ? TileGeometry.CornerBefore(edgeIndex, RadiusOrDefault) : _corners[edgeIndex];
        }

        /// <summary>Kenar i'nin, bir sonraki kenarla paylaştığı köşe.</summary>
        public Vector3 CornerAfter(int edgeIndex)
        {
            ValidateIndex(edgeIndex);
            return IsRegular ? TileGeometry.CornerAfter(edgeIndex, RadiusOrDefault) : _corners[(edgeIndex + 1) % N];
        }

        /// <summary>Kenar i'nin kapısı: hattın kenara ulaştığı nokta.</summary>
        public Vector3 Port(int edgeIndex)
        {
            ValidateIndex(edgeIndex);
            return IsRegular
                ? TileGeometry.EdgeDirection(edgeIndex) * TileGeometry.Apothem(RadiusOrDefault)
                : _ports[edgeIndex];
        }

        /// <summary>Merkezden kenar i'nin kapısına birim yön.</summary>
        public Vector3 PortDirection(int edgeIndex)
        {
            return IsRegular ? TileGeometry.EdgeDirection(edgeIndex) : Port(edgeIndex).normalized;
        }

        /// <summary>Merkezden kenar i'nin kapısına uzaklık.</summary>
        public float PortDistance(int edgeIndex)
        {
            return IsRegular ? TileGeometry.Apothem(RadiusOrDefault) : Port(edgeIndex).magnitude;
        }

        /// <summary>Merkezden kenar i'nin doğrusuna (dik) uzaklık.</summary>
        public float EdgeApothem(int edgeIndex)
        {
            if (IsRegular)
            {
                ValidateIndex(edgeIndex);
                return TileGeometry.Apothem(RadiusOrDefault);
            }
            Vector3 a = CornerBefore(edgeIndex);
            Vector3 b = CornerAfter(edgeIndex);
            Vector3 edge = b - a;
            return Mathf.Abs(Cross(edge, -a)) / edge.magnitude;
        }

        /// <summary>Şeklin iç teğet çemberinin (merkezli) yarıçapı: en kısa kenar uzaklığı.</summary>
        public float MinApothem
        {
            get
            {
                float min = float.MaxValue;
                for (int i = 0; i < N; i++)
                {
                    min = Mathf.Min(min, EdgeApothem(i));
                }
                return min;
            }
        }

        /// <summary>Dilim i'nin (merkez, köşe önce, köşe sonra üçgeni) iç teğet çemberinin merkezi.</summary>
        public Vector3 SliceAnchor(int edgeIndex)
        {
            if (IsRegular)
            {
                return TileGeometry.SliceAnchor(edgeIndex, RadiusOrDefault);
            }
            Vector3 a = CornerBefore(edgeIndex);
            Vector3 b = CornerAfter(edgeIndex);
            float la = (b - Vector3.zero).magnitude; // a'nın karşısındaki kenar (merkez–b)
            float lb = a.magnitude;                  // b'nin karşısındaki kenar (merkez–a)
            float lo = (b - a).magnitude;            // merkezin karşısındaki kenar
            return (a * la + b * lb) / (la + lb + lo);
        }

        /// <summary>Dilim i'nin iç teğet çemberinin yarıçapı.</summary>
        public float SliceInradius(int edgeIndex)
        {
            if (IsRegular)
            {
                ValidateIndex(edgeIndex);
                return TileGeometry.SliceInradius(RadiusOrDefault);
            }
            Vector3 a = CornerBefore(edgeIndex);
            Vector3 b = CornerAfter(edgeIndex);
            float area2 = Mathf.Abs(Cross(a, b));
            float perimeter = a.magnitude + b.magnitude + (b - a).magnitude;
            return area2 / perimeter;
        }

        /// <summary>
        /// Karolar arası boşluk açılmış şekil: <c>WithRadius(1 − boşluk)</c>. Düzenli şekil merkeze (1 − boşluk) ile
        /// ölçeklenir (bugünkü görünüm); organik şekilde her kenar, düzenli şekildeki karşılığıyla aynı uzaklıkta
        /// (boşluk · √3/2) normali boyunca içe ötelenir, köşeler ötelenmiş kenarların kesişimidir. Boşluksuz (boyut 1)
        /// şekle bir kez uygulanır; art arda çağrı düzenli ve organik şekilde farklı sonuç verir. Sonuç dışbükey
        /// kalmazsa InvalidOperationException.
        /// </summary>
        public CellShape Inset(float gap)
        {
            if (float.IsNaN(gap) || gap < 0f || gap >= 0.5f)
            {
                throw new ArgumentOutOfRangeException(nameof(gap), gap, "Boşluk 0 ile 0,5 arasında olmalı.");
            }
            return WithRadius(1f - gap);
        }

        /// <summary>
        /// Düzenli altıgende "köşe yarıçapı r" ölçeklemesinin karşılığı: düzenli şekil r ile ölçeklenir; organik şekilde
        /// her kenar (1 − r) · √3/2 kadar normali boyunca ötelenir (r &lt; 1 içe, r &gt; 1 dışa). Halka, ışıldama ve enerji
        /// zikzağı bununla organik hücreye uyar. r, 0,5 ile 1,5 arasında olmalı.
        /// </summary>
        public CellShape WithRadius(float radius)
        {
            if (float.IsNaN(radius) || radius <= 0.5f || radius >= 1.5f)
            {
                throw new ArgumentOutOfRangeException(nameof(radius), radius, "Yarıçap 0,5 ile 1,5 arasında olmalı.");
            }
            if (IsRegular)
            {
                return new CellShape(RadiusOrDefault * radius);
            }
            if (radius == 1f)
            {
                return this;
            }

            float distance = (1f - radius) * Sqrt3 / 2f; // pozitif: içe
            var normals = new Vector3[N];
            for (int i = 0; i < N; i++)
            {
                Vector3 edge = (_corners[(i + 1) % N] - _corners[i]).normalized;
                normals[i] = new Vector3(-edge.z, 0f, edge.x); // saat yönünde çokgende dışa bakan normal
            }
            var corners = new Vector3[N];
            var ports = new Vector3[N];
            for (int i = 0; i < N; i++)
            {
                int previous = (i + N - 1) % N;
                // Köşe i, kenar i − 1 ile kenar i'nin ortak köşesi; iki ötelenmiş doğrunun kesişimi:
                // c + t, nᵢ₋₁·t = −d ve nᵢ·t = −d.
                Vector3 n1 = normals[previous];
                Vector3 n2 = normals[i];
                float det = n1.x * n2.z - n1.z * n2.x;
                float tx = (-distance * n2.z + distance * n1.z) / det;
                float tz = (-n1.x * distance + n2.x * distance) / det;
                corners[i] = _corners[i] + new Vector3(tx, 0f, tz);
                ports[i] = _ports[i] - normals[i] * distance;
            }
            for (int i = 0; i < N; i++)
            {
                Vector3 a = corners[i];
                Vector3 b = corners[(i + 1) % N];
                if (Cross(b - a, corners[(i + 2) % N] - b) >= 0f || Cross(b - a, -a) >= 0f
                    || Vector3.Dot(b - a, _corners[(i + 1) % N] - _corners[i]) <= 0f)
                {
                    throw new InvalidOperationException("Öteleme şekle göre çok büyük: ötelenen şekil bozuldu.");
                }
            }
            return new CellShape(corners, ports);
        }
        private float RadiusOrDefault => _radius > 0f ? _radius : 1f;

        private static float Cross(Vector3 a, Vector3 b) => a.x * b.z - a.z * b.x;

        private static void ValidateIndex(int edgeIndex)
        {
            if (edgeIndex < 0 || edgeIndex >= N)
            {
                throw new ArgumentOutOfRangeException(nameof(edgeIndex), edgeIndex, "Kenar indeksi 0 ile 5 arasında olmalı.");
            }
        }
    }
}
