using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace MarsRomantik.Game.View
{
    /// <summary>
    /// 1-bit görünümün yüzey türleri. Oyun yalnızca iki renkle (mürekkep ve kâğıt) çizilir; gri yerine
    /// desen kullanılır. Desenler shader'da, düşük çözünürlüklü ekranın pikselleri üzerinde üretilir.
    /// Sayısal değerler shader ile ortaktır (OneBit.shader); değiştirilirse ikisi birlikte değişir.
    /// </summary>
    public enum InkSurface : byte
    {
        /// <summary>Düz kâğıt (beyaz).</summary>
        Paper = 0,

        /// <summary>Düz mürekkep (siyah).</summary>
        Ink = 1,

        /// <summary>Kâğıt üstünde seyrek noktalar (Daire).</summary>
        Dots = 2,

        /// <summary>Kâğıt üstünde minik üçgenler (Üçgen sembolünün tekrarı).</summary>
        MicroTriangles = 3,

        /// <summary>Kâğıt üstünde 3×3 minik kareler (Kare sembolünün tekrarı); Daire'nin tek piksellik noktalarından iri.</summary>
        MicroSquares = 4,

        /// <summary>Kâğıt üstünde minik artılar (Artı sembolünün tekrarı).</summary>
        MicroPluses = 5,

        /// <summary>Yarı yarıya dama (1-bit gri); karo yan yüzleri ve konulabilir hücre halkası.</summary>
        Checker = 6,

        /// <summary>Mürekkep üstünde seyrek kâğıt noktalar (koyu gri); Şimşek dilimi. Siyah zeminden ayrılır.</summary>
        InkDots = 7,
    }

    /// <summary>
    /// Düz yüzeyli (her üçgenin kendi köşeleri olan) mesh biriktirici. Işık yoktur: her üçgen bir
    /// <see cref="InkSurface"/> taşır ve bu, köşe renginin kırmızı kanalına sayı olarak yazılır.
    /// </summary>
    public sealed class MeshBuffer
    {
        /// <summary>Yüzey türü sayısı; shader'daki tablo 0..Count−1 değerlerini tanır.</summary>
        public const int SurfaceCount = 8;

        private const float MinCrossSqrMagnitude = 1e-12f;

        private readonly List<Vector3> _vertices = new List<Vector3>();
        private readonly List<Vector3> _normals = new List<Vector3>();
        private readonly List<Color32> _colors = new List<Color32>();

        public IReadOnlyList<Vector3> Vertices => _vertices;
        public IReadOnlyList<Vector3> Normals => _normals;
        public IReadOnlyList<Color32> Colors => _colors;

        /// <summary>Eklenen üçgen sayısı.</summary>
        public int TriangleCount => _vertices.Count / 3;

        /// <summary>Yüzey türünün köşe rengi karşılığı.</summary>
        public static Color32 Encode(InkSurface surface)
        {
            return new Color32((byte)surface, 0, 0, 255);
        }

        /// <summary>Köşe renginden yüzey türünü geri okur.</summary>
        public static InkSurface Decode(Color32 color)
        {
            return (InkSurface)color.r;
        }

        /// <summary>Verilen köşenin yüzey türü.</summary>
        public InkSurface SurfaceAt(int vertexIndex)
        {
            return Decode(_colors[vertexIndex]);
        }

        /// <summary>
        /// Üçgeni, ön yüzü <paramref name="interior"/> noktasından dışarı bakacak biçimde ekler;
        /// köşe sırası önemli değildir. Alanı sıfır olan üçgen eklenmez (false döner).
        /// </summary>
        public bool AddTriangleOutward(Vector3 a, Vector3 b, Vector3 c, InkSurface surface, Vector3 interior)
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
            Color32 encoded = Encode(surface);
            _vertices.Add(a);
            _vertices.Add(b);
            _vertices.Add(c);
            _normals.Add(normal);
            _normals.Add(normal);
            _normals.Add(normal);
            _colors.Add(encoded);
            _colors.Add(encoded);
            _colors.Add(encoded);
            return true;
        }

        /// <summary>Çevre sırasıyla verilen dörtgeni iki üçgen olarak, dışarı bakacak biçimde ekler.</summary>
        public void AddQuadOutward(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, InkSurface surface, Vector3 interior)
        {
            AddTriangleOutward(p0, p1, p2, surface, interior);
            AddTriangleOutward(p0, p2, p3, surface, interior);
        }

        /// <summary>Biriktirilen üçgenlerden yeni bir mesh üretir.</summary>
        public Mesh ToMesh(string name)
        {
            if (name == null)
            {
                throw new ArgumentNullException(nameof(name));
            }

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
