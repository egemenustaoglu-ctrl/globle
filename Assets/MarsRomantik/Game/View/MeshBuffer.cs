using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace MarsRomantik.Game.View
{
    /// <summary>
    /// Düz gölgeli (her üçgenin kendi köşeleri olan) mesh biriktirici. Işık köşe renklerine
    /// gömülür: malzeme ışıktan etkilenmez (Unlit), şekillerin hacmi yine de okunur.
    /// Yukarı bakan yüzler rengini tam alır; böylece dilimin üst yüzü palet rengiyle birebir aynıdır.
    /// </summary>
    public sealed class MeshBuffer
    {
        private const float MinCrossSqrMagnitude = 1e-12f;
        private const float MinLightY = 0.1f;

        private readonly List<Vector3> _vertices = new List<Vector3>();
        private readonly List<Vector3> _normals = new List<Vector3>();
        private readonly List<Color32> _colors = new List<Color32>();
        private readonly Vector3 _light;
        private readonly float _ambient;

        /// <param name="lightDirection">Yüzeyden ışığa bakan yön; yukarı bileşeni pozitif olmalı.</param>
        /// <param name="ambient">Işık almayan yüzün parlaklığı (0–1).</param>
        public MeshBuffer(Vector3 lightDirection, float ambient)
        {
            if (!(lightDirection.sqrMagnitude > 0f) || float.IsInfinity(lightDirection.sqrMagnitude))
            {
                throw new ArgumentException("Işık yönü sıfırdan farklı ve sonlu olmalı.", nameof(lightDirection));
            }
            _light = lightDirection.normalized;
            if (_light.y < MinLightY)
            {
                throw new ArgumentException("Işık yukarıdan gelmeli (yön.y pozitif olmalı).", nameof(lightDirection));
            }
            _ambient = Mathf.Clamp01(ambient);
        }

        public IReadOnlyList<Vector3> Vertices => _vertices;
        public IReadOnlyList<Vector3> Normals => _normals;
        public IReadOnlyList<Color32> Colors => _colors;

        /// <summary>Eklenen üçgen sayısı.</summary>
        public int TriangleCount => _vertices.Count / 3;

        /// <summary>Yüz normaline göre gölgelenmiş renk. Yukarı bakan yüzde renk değişmez.</summary>
        public Color32 Shade(Color color, Vector3 normal)
        {
            float lit = Mathf.Max(0f, Vector3.Dot(normal, _light)) / _light.y;
            float k = _ambient + (1f - _ambient) * lit;
            if (k >= 1f)
            {
                return new Color(color.r, color.g, color.b, 1f); // tam ışık: renk birebir korunur
            }
            k = Mathf.Max(0f, k);
            return new Color(color.r * k, color.g * k, color.b * k, 1f);
        }

        /// <summary>
        /// Üçgeni, ön yüzü <paramref name="interior"/> noktasından dışarı bakacak biçimde ekler;
        /// köşe sırası önemli değildir. Alanı sıfır olan üçgen eklenmez (false döner).
        /// </summary>
        public bool AddTriangleOutward(Vector3 a, Vector3 b, Vector3 c, Color color, Vector3 interior)
        {
            // Unity'de ön yüz saat yönünde sarılır; normali cross(b − a, c − a)'dır.
            Vector3 cross = Vector3.Cross(b - a, c - a);
            if (cross.sqrMagnitude < MinCrossSqrMagnitude)
            {
                return false;
            }

            Vector3 centroid = (a + b + c) / 3f;
            if (Vector3.Dot(cross, centroid - interior) < 0f)
            {
                Vector3 swap = b;
                b = c;
                c = swap;
                cross = -cross;
            }

            Vector3 normal = cross.normalized;
            Color32 shaded = Shade(color, normal);
            _vertices.Add(a);
            _vertices.Add(b);
            _vertices.Add(c);
            _normals.Add(normal);
            _normals.Add(normal);
            _normals.Add(normal);
            _colors.Add(shaded);
            _colors.Add(shaded);
            _colors.Add(shaded);
            return true;
        }

        /// <summary>
        /// Çevre sırasıyla verilen dörtgeni iki üçgen olarak, dışarı bakacak biçimde ekler.
        /// </summary>
        public void AddQuadOutward(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Color color, Vector3 interior)
        {
            AddTriangleOutward(p0, p1, p2, color, interior);
            AddTriangleOutward(p0, p2, p3, color, interior);
        }

        /// <summary>Biriktirilen üçgenlerden yeni bir mesh üretir.</summary>
        public Mesh ToMesh(string name)
        {
            var mesh = new Mesh { name = name };
            if (_vertices.Count > 65535)
            {
                mesh.indexFormat = IndexFormat.UInt32;
            }

            var indices = new int[_vertices.Count];
            for (int i = 0; i < indices.Length; i++)
            {
                indices[i] = i;
            }

            mesh.SetVertices(_vertices);
            mesh.SetNormals(_normals);
            mesh.SetColors(_colors);
            mesh.SetTriangles(indices, 0);
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
