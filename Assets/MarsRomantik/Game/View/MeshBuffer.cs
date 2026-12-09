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

        /// <summary>
        /// Regolit (görsel tur 2): kâğıt üstünde çok seyrek, düzensiz tek piksel benekler ve ara sıra 2×2 taş; Nötr ve hat
        /// dilimi. Mars toprağı gibi okunur, Daire'nin düzenli noktalarıyla karışmaz (yoğunluğu onun üçte birinden az).
        /// </summary>
        Regolith = 8,

        /// <summary>Karo yan yüzü (görsel tur 2): üstte dama, alt bantta daha koyu (%75) — derinlik.</summary>
        SideShade = 9,

        // ---------- Bauhaus paleti (2026-11-20): düz renkler, BauhausPalette ----------

        /// <summary>Daire dilimi: yumuşak kobalt.</summary>
        CircleColor = 10,

        /// <summary>Üçgen dilimi: hardal.</summary>
        TriangleColor = 11,

        /// <summary>Kare dilimi: yumuşak kırmızı.</summary>
        SquareColor = 12,

        /// <summary>Artı dilimi: adaçayı yeşili.</summary>
        PlusColor = 13,

        /// <summary>Gezegenin gövdesi (boş hücreler): koyu arduvaz.</summary>
        Planet = 14,

        /// <summary>Boş hücrelerin kenar çizgisi.</summary>
        Grid = 15,

        /// <summary>Soluk kum: zemindeki küçük daireler.</summary>
        Muted = 16,

        /// <summary>Vurgu (koyu kırmızı).</summary>
        Accent = 17,

        // ---------- Yumuşak yan yüzler (görsel tur, 2026-11-29): dilimin renginin koyu tonu, kömür yerine ----------

        /// <summary>Daire diliminin yan yüzü.</summary>
        CircleSide = 18,

        /// <summary>Üçgen diliminin yan yüzü.</summary>
        TriangleSide = 19,

        /// <summary>Kare diliminin yan yüzü.</summary>
        SquareSide = 20,

        /// <summary>Artı diliminin yan yüzü.</summary>
        PlusSide = 21,

        /// <summary>Nötr ve hat diliminin yan yüzü.</summary>
        PaperSide = 22,

        /// <summary>Karolar arası ışığın parlak çekirdeği (2026-12-01).</summary>
        Glow = 23,

        /// <summary>Karolar arası ışığın karoya yakın yumuşak yanı.</summary>
        GlowSoft = 24,

        /// <summary>Arayüzde soluk (ayrıntı) yazı: okunur kontrastta, asıl yazıdan bir ton açık (2026-12-09).</summary>
        MutedText = 25,

        /// <summary>Nötr dilimin üstü: kâğıt üstünde çok soluk nokta deseni (2026-12-09: beyaz karo boşluk gibi okunuyordu).</summary>
        NeutralDots = 26,
    }

    /// <summary>
    /// Düz yüzeyli (her üçgenin kendi köşeleri olan) mesh biriktirici. Işık yoktur: her üçgen bir
    /// <see cref="InkSurface"/> taşır ve bu, köşe renginin kırmızı kanalına sayı olarak yazılır.
    /// </summary>
    public sealed class MeshBuffer
    {
        /// <summary>Yüzey türü sayısı; shader'daki tablo 0..Count−1 değerlerini tanır.</summary>
        public const int SurfaceCount = 27;

        private const float MinCrossSqrMagnitude = 1e-12f;

        private readonly List<Vector3> _vertices = new List<Vector3>();
        private readonly List<Vector3> _normals = new List<Vector3>();
        private readonly List<Color32> _colors = new List<Color32>();
        // Desen sınırı (görsel tur 2): her köşede üçgenin üç köşesi (yerel uzay) ve hangi kenarlarının desen sınırı olduğu.
        // Shader, motifi ancak tamamı sınırların içindeyse çizer (dilim ve karo sınırında yarım motif kırıntısı olmaz).
        private readonly List<Vector4> _triangleA = new List<Vector4>();
        private readonly List<Vector4> _triangleB = new List<Vector4>();
        private readonly List<Vector4> _triangleC = new List<Vector4>();
        // Komşu sınır parçaları (organik dilim çokgeni): önceki parça (önceki nokta → b), sonraki parça (c → sonraki nokta).
        private readonly List<Vector4> _neighborPrevious = new List<Vector4>();
        private readonly List<Vector4> _neighborNext = new List<Vector4>();
        private readonly List<Vector4> _clearing = new List<Vector4>();
        private Vector4 _currentClearing;

        /// <summary>
        /// Bundan sonra eklenen üçgenlerin desen açıklığı (yerel merkez xyz, yarıçap w; w = 0 yok): shader bu dairenin
        /// içine değen desen motifini çizmez (sembolün çevresi temiz kalır).
        /// </summary>
        public void SetClearing(Vector4 clearing) => _currentClearing = clearing;
        private bool _hasBoundaries;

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
            return AddTriangleOutward(a, b, c, surface, interior, 0);
        }

        /// <summary>
        /// Üçgeni ekler; <paramref name="boundaryMask"/> hangi kenarlarının desen sınırı olduğunu söyler (bit 0: a→b, bit 1:
        /// b→c, bit 2: c→a). Shader desen motifini sınır kenarlarını aşıyorsa çizmez. 0 ise sınır yok (bugünkü davranış).
        /// </summary>
        public bool AddTriangleOutward(Vector3 a, Vector3 b, Vector3 c, InkSurface surface, Vector3 interior, int boundaryMask)
        {
            return AddTriangleOutward(a, b, c, surface, interior, boundaryMask, Vector3.zero, false, Vector3.zero, false);
        }

        /// <summary>
        /// Çokgen yelpazesinin üçgeni (a = yelpaze merkezi): kendi sınırına ek olarak komşu sınır parçaları da verilir,
        /// <paramref name="previous"/> → b ve c → <paramref name="next"/>. Shader motifi bunları da aşıyorsa çizmez (motif iki
        /// yelpaze üçgeninin arasına düşünce yarım kalmasın).
        /// </summary>
        public bool AddTriangleOutward(Vector3 a, Vector3 b, Vector3 c, InkSurface surface, Vector3 interior, int boundaryMask,
            Vector3 previous, bool previousIsBoundary, Vector3 next, bool nextIsBoundary)
        {
            bool swapped = false;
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
                // Kenarlar yer değiştirdi: a→b eski c→a, b→c eski c→b (aynı kenar), c→a eski a→b.
                boundaryMask = ((boundaryMask >> 2) & 1) | (boundaryMask & 2) | ((boundaryMask & 1) << 2);
                swapped = true;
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
            var triangleA = new Vector4(a.x, a.y, a.z, boundaryMask);
            var triangleB = new Vector4(b.x, b.y, b.z, 0f);
            var triangleC = new Vector4(c.x, c.y, c.z, 0f);
            // Bayraklar: 1 önceki parça sınır, 2 sonraki parça sınır, 4 b ve c yer değiştirdi (parçaların uçları ona göre).
            int flags = (previousIsBoundary ? 1 : 0) | (nextIsBoundary ? 2 : 0) | (swapped ? 4 : 0);
            var neighborPrevious = new Vector4(previous.x, previous.y, previous.z, flags);
            var neighborNext = new Vector4(next.x, next.y, next.z, 0f);
            for (int k = 0; k < 3; k++)
            {
                _triangleA.Add(triangleA);
                _triangleB.Add(triangleB);
                _triangleC.Add(triangleC);
                _neighborPrevious.Add(neighborPrevious);
                _neighborNext.Add(neighborNext);
                _clearing.Add(_currentClearing);
            }
            _hasBoundaries |= boundaryMask != 0;
            return true;
        }

        /// <summary>Verilen köşenin üçgeninin desen sınırı maskesi (testler için).</summary>
        public int BoundaryMaskAt(int vertexIndex) => (int)_triangleA[vertexIndex].w;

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
            if (_hasBoundaries)
            {
                // Desen sınırı yalnızca karo üst yüzlerinde var; diğer mesh'ler UV taşımaz (bugünkü mesh'lerle aynı).
                mesh.SetUVs(2, _triangleA);
                mesh.SetUVs(3, _triangleB);
                mesh.SetUVs(4, _triangleC);
                mesh.SetUVs(5, _neighborPrevious);
                mesh.SetUVs(6, _neighborNext);
                mesh.SetUVs(7, _clearing);
            }
            mesh.SetTriangles(indices, 0);
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
