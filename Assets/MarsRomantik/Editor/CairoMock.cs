using System.Collections.Generic;
using System.IO;
using MarsRomantik.Core.Tiles;
using MarsRomantik.Game.View;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MarsRomantik.EditorTools
{
    /// <summary>
    /// Kahire beşgen prototipi (Ar-Ge, 2026-11-19; claude/Arastirma/2026-11-18-kahire-besgen.md): oyuna bağlanmadan,
    /// bugünkü siyah-beyaz stille (düz beyaz üst yüz, siyah yan yüz, kenar başına sembol, farklı tipler arasında çizgi)
    /// Kahire karolarından bir harita çizer ve QA kamerasıyla görüntü alır. İki beşgen biçimi: kar kare duali (kısa
    /// kenarlı) ve eşkenar. Yalnızca editör aracıdır; oyunun hiçbir kodu bunu kullanmaz.
    /// Komut satırı: <c>-executeMethod MarsRomantik.EditorTools.CairoMock.RunAfterSetup -quit</c>
    /// </summary>
    public static class CairoMock
    {
        private const string Folder = "Prototip";

        public static void RunAfterSetup()
        {
            if (!MainSceneSetup.Build() || !Run())
            {
                EditorApplication.Exit(1);
            }
        }

        [MenuItem("MarsRomantik/Prototip/Kahire görüntüleri")]
        public static void RunFromMenu()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                Run();
            }
        }

        public static bool Run()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var palette = AssetDatabase.LoadAssetAtPath<TilePalette>(MainSceneSetup.PalettePath);
            var material = AssetDatabase.LoadAssetAtPath<Material>(MainSceneSetup.MaterialPath);
            if (palette == null || material == null)
            {
                Debug.LogError("Kahire prototipi: palet ya da malzeme yok.");
                return false;
            }
            Directory.CreateDirectory(Path.Combine(QaCapture.OutputFolder, Folder));

            var cameraObject = new GameObject("Kahire kamerası");
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 100f;
            camera.allowHDR = false;
            camera.allowMSAA = false;
            cameraObject.transform.rotation = Quaternion.Euler(MainSceneSetup.CameraPitch, 0f, 0f);
            cameraObject.transform.position = -cameraObject.transform.forward * 30f;

            foreach ((string name, Vector2[] pentagon) in new[] { ("a-karkare", SnubDual()), ("b-eskenar", Equilateral()) })
            {
                var tiles = BuildTiling(pentagon, 7, out List<int[]> adjacency);
                EdgeType[][] edges = Paint(tiles.Count, adjacency, 11);
                var mesh = BuildMesh(pentagon, tiles, edges, palette);
                var mapObject = new GameObject("Kahire " + name, typeof(MeshFilter), typeof(MeshRenderer));
                mapObject.GetComponent<MeshFilter>().sharedMesh = mesh;
                mapObject.GetComponent<MeshRenderer>().sharedMaterial = material;
                QaCapture.Capture(camera, Game.Play.CameraController.DefaultMinSize, Folder + "/kahire-" + name + "-1-en-yakin");
                QaCapture.Capture(camera, MainSceneSetup.CameraOrthographicSize, Folder + "/kahire-" + name + "-2-varsayilan");
                QaCapture.Capture(camera, Game.Play.CameraController.DefaultMaxSize, Folder + "/kahire-" + name + "-3-en-uzak");
                Object.DestroyImmediate(mapObject);
                Object.DestroyImmediate(mesh);
            }
            Debug.Log("Kahire prototip görüntüleri: " + Path.GetFullPath(Path.Combine(QaCapture.OutputFolder, Folder)));
            return true;
        }

        // ---- Geometri: beşgen (taban ortası orijinde, kuzey +y), eşit alanlı düzgün altıgene ölçeklenir ----

        /// <summary>Kar kare duali: açılar 120, 120, 90, 120, 90; 4 uzun kenar ve kısa taban (√3−1).</summary>
        public static Vector2[] SnubDual()
        {
            float b = (Mathf.Sqrt(3f) - 1f) / 2f, c = Mathf.Sqrt(3f) / 2f, h = c + 0.5f;
            return Normalize(new[] { new Vector2(-b, 0), new Vector2(b, 0), new Vector2(c, c), new Vector2(0, h), new Vector2(-c, c) });
        }

        /// <summary>Eşkenar Kahire beşgeni: beş kenar eşit; açılar ≈114,3, 114,3, 90, 131,4, 90.</summary>
        public static Vector2[] Equilateral()
        {
            float c = (1f + Mathf.Sqrt(7f)) / 4f, h = 2f * c - 0.5f;
            return Normalize(new[] { new Vector2(-0.5f, 0), new Vector2(0.5f, 0), new Vector2(c, c), new Vector2(0, h), new Vector2(-c, c) });
        }

        // Alanı, köşe yarıçapı 1 olan düzgün altıgenin alanına eşitler (oyundaki karo boyutu).
        private static Vector2[] Normalize(Vector2[] p)
        {
            float area = 0f;
            for (int i = 0; i < p.Length; i++)
            {
                area += p[i].x * p[(i + 1) % p.Length].y - p[(i + 1) % p.Length].x * p[i].y;
            }
            area = Mathf.Abs(area) / 2f;
            float scale = Mathf.Sqrt(3f * Mathf.Sqrt(3f) / 2f / area);
            for (int i = 0; i < p.Length; i++)
            {
                p[i] *= scale;
            }
            return p;
        }

        private readonly struct Iso
        {
            public readonly float Angle; // radyan
            public readonly Vector2 T;

            public Iso(float angle, Vector2 t)
            {
                Angle = angle;
                T = t;
            }

            public Vector2 Apply(Vector2 p)
            {
                float cos = Mathf.Cos(Angle), sin = Mathf.Sin(Angle);
                return new Vector2(cos * p.x - sin * p.y, sin * p.x + cos * p.y) + T;
            }

            public Iso Then(Iso after) => new Iso(after.Angle + Angle, after.Apply(T));

            public static Iso RotateAbout(Vector2 center, float angle)
            {
                var r = new Iso(angle, Vector2.zero);
                return new Iso(angle, center - r.Apply(center));
            }
        }

        /// <summary>Döşemeyi kurar (taban ortasına göre 180°, 90° köşeler çevresinde ±90° komşuluk); adım sınırına kadar.</summary>
        private static List<Vector2[]> BuildTiling(Vector2[] pentagon, int steps, out List<int[]> adjacency)
        {
            Vector2 center = Centroid(pentagon);
            var neighbor = new Iso[5];
            for (int i = 0; i < 5; i++)
            {
                Vector2 a = pentagon[i], n = pentagon[(i + 1) % 5];
                var candidates = new List<Iso>();
                if (i == 0)
                {
                    candidates.Add(Iso.RotateAbout((a + n) * 0.5f, Mathf.PI));
                }
                else
                {
                    Vector2 right = IsRight(pentagon, a) ? a : n;
                    candidates.Add(Iso.RotateAbout(right, Mathf.PI / 2f));
                    candidates.Add(Iso.RotateAbout(right, -Mathf.PI / 2f));
                }
                foreach (Iso g in candidates)
                {
                    Vector2 c = g.Apply(center);
                    if (Side(a, n, center) * Side(a, n, c) < 0f && Contains(pentagon, g, a) && Contains(pentagon, g, n))
                    {
                        neighbor[i] = g;
                        break;
                    }
                }
            }
            var isos = new List<Iso> { new Iso(0f, Vector2.zero) };
            var depth = new List<int> { 0 };
            var index = new Dictionary<Vector2Int, int> { [Key(center)] = 0 };
            adjacency = new List<int[]>();
            var queue = new Queue<int>();
            queue.Enqueue(0);
            while (queue.Count > 0)
            {
                int t = queue.Dequeue();
                while (adjacency.Count <= t) adjacency.Add(new[] { -1, -1, -1, -1, -1 });
                for (int i = 0; i < 5; i++)
                {
                    Iso g = neighbor[i].Then(isos[t]);
                    Vector2Int k = Key(g.Apply(center));
                    if (!index.TryGetValue(k, out int j))
                    {
                        if (depth[t] >= steps)
                        {
                            continue;
                        }
                        j = isos.Count;
                        isos.Add(g);
                        depth.Add(depth[t] + 1);
                        index[k] = j;
                        queue.Enqueue(j);
                    }
                    adjacency[t][i] = j;
                }
            }
            while (adjacency.Count < isos.Count) adjacency.Add(new[] { -1, -1, -1, -1, -1 });
            // Haritayı ortala: başlangıç karosunun merkezi orijine.
            var tiles = new List<Vector2[]>();
            foreach (Iso g in isos)
            {
                var poly = new Vector2[5];
                for (int i = 0; i < 5; i++)
                {
                    poly[i] = g.Apply(pentagon[i]) - center;
                }
                tiles.Add(poly);
            }
            return tiles;
        }

        // Oyun benzeri içerik: her kenar, dolu komşusunun kenarına %65 olasılıkla uyar; yoksa ağırlıklı rastgele tip.
        private static EdgeType[][] Paint(int count, List<int[]> adjacency, int seed)
        {
            var random = new System.Random(seed);
            EdgeType[] pool = { EdgeType.Neutral, EdgeType.Neutral, EdgeType.Circle, EdgeType.Triangle, EdgeType.Square,
                EdgeType.Cross, EdgeType.Circle, EdgeType.Triangle, EdgeType.Square, EdgeType.Cross, EdgeType.Bolt };
            var edges = new EdgeType[count][];
            for (int t = 0; t < count; t++)
            {
                edges[t] = new EdgeType[5];
                // Bitişik aynı tip yaylar: oyunun karolarına benzesin.
                int i = 0;
                while (i < 5)
                {
                    EdgeType type = pool[random.Next(pool.Length)];
                    int length = 1 + random.Next(3);
                    for (int k = 0; k < length && i < 5; k++, i++)
                    {
                        edges[t][i] = type;
                    }
                }
                for (int e = 0; e < 5; e++)
                {
                    int n = adjacency[t][e];
                    if (n >= 0 && n < t && random.Next(100) < 65)
                    {
                        int back = System.Array.IndexOf(adjacency[n], t);
                        if (back >= 0)
                        {
                            edges[t][e] = edges[n][back];
                        }
                    }
                }
            }
            edges[0] = new EdgeType[5]; // başlangıç karosu Nötr
            return edges;
        }

        // ---- Mesh: oyundaki stil ----
        private static Mesh BuildMesh(Vector2[] pentagon, List<Vector2[]> tiles, EdgeType[][] edges, TilePalette palette)
        {
            var buffer = new MeshBuffer();
            float top = palette.Thickness;
            Vector3 lift = new Vector3(0f, top, 0f);
            for (int t = 0; t < tiles.Count; t++)
            {
                Vector2[] poly = tiles[t];
                Vector2 center = Centroid(poly);
                var body = new Vector3[5];
                for (int i = 0; i < 5; i++)
                {
                    Vector2 inset = InsetCorner(poly, i, 0.07f); // karolar arası siyah boşluk (altıgendeki kadar)
                    body[i] = new Vector3(inset.x, 0f, inset.y);
                }
                Vector3 c3 = new Vector3(center.x, 0f, center.y);
                for (int i = 0; i < 5; i++)
                {
                    Vector3 a = body[i], b = body[(i + 1) % 5];
                    buffer.AddTriangleOutward(c3 + lift, a + lift, b + lift, InkSurface.Paper, c3 + lift * 0.5f);
                    buffer.AddQuadOutward(a + lift, b + lift, b, a, InkSurface.Ink, c3 + lift * 0.5f);
                }
                // Farklı tipler arasında çizgi (en az biri sembollü).
                float dividerHeight = top + 0.004f + palette.SymbolHeight + 0.002f;
                for (int k = 0; k < 5; k++)
                {
                    EdgeType before = edges[t][(k + 4) % 5], after = edges[t][k];
                    if (before == after || (!SymbolShapes.HasSymbol(before) && !SymbolShapes.HasSymbol(after)))
                    {
                        continue;
                    }
                    Vector3 corner = body[k];
                    AddStrip(buffer, c3 + (corner - c3) * 0.14f, c3 + (corner - c3) * 0.93f, dividerHeight);
                }
                // Kenar başına sembol: dilim üçgeninin iç teğet çemberinin merkezinde, sığan en büyük boyutta.
                for (int i = 0; i < 5; i++)
                {
                    EdgeType type = edges[t][i];
                    if (!SymbolShapes.HasSymbol(type))
                    {
                        continue;
                    }
                    Vector3 a = body[i], b = body[(i + 1) % 5];
                    float la = (b - c3).magnitude, lb = (a - c3).magnitude, lc = (b - a).magnitude;
                    Vector3 incenter = (c3 * lc + a * la + b * lb) / (la + lb + lc);
                    float room = 2f * Area(c3, a, b) / (la + lb + lc) - 0.02f;
                    float border = palette.SymbolBorder;
                    float scale = Mathf.Min(TileMeshBuilder.SymbolScale(palette) * 1.4f, (room - border) / SymbolShapes.MaxRadius);
                    Vector3 anchor = incenter + lift;
                    foreach (Vector2[] polygon in SymbolShapes.Of(type))
                    {
                        PrimitiveShapes.ConvexPrism(buffer, PrimitiveShapes.Inflate(polygon, border / scale), anchor + Vector3.up * 0.004f,
                            scale, palette.SymbolHeight, InkSurface.Paper, InkSurface.Paper);
                    }
                    foreach (Vector2[] polygon in SymbolShapes.Of(type))
                    {
                        PrimitiveShapes.ConvexPrism(buffer, polygon, anchor + Vector3.up * (0.004f + palette.SymbolHeight + 0.004f),
                            scale, 0f, InkSurface.Ink, InkSurface.Ink);
                    }
                }
            }
            return buffer.ToMesh("Kahire prototipi");
        }

        // Köşeyi iki komşu kenarı d kadar içe kaydırarak taşır (eşit kalınlıkta boşluk).
        private static Vector2 InsetCorner(Vector2[] p, int i, float d)
        {
            Vector2 prev = p[(i + 4) % 5], at = p[i], next = p[(i + 1) % 5];
            Vector2 c = Centroid(p);
            Vector2 n1 = InwardNormal(prev, at, c), n2 = InwardNormal(at, next, c);
            // İki içe kaymış doğrunun kesişimi.
            Vector2 a1 = prev + n1 * d, d1 = at - prev, a2 = at + n2 * d, d2 = next - at;
            float cross = d1.x * d2.y - d1.y * d2.x;
            float s = ((a2.x - a1.x) * d2.y - (a2.y - a1.y) * d2.x) / cross;
            return a1 + d1 * s;
        }

        private static Vector2 InwardNormal(Vector2 a, Vector2 b, Vector2 inside)
        {
            Vector2 e = (b - a).normalized;
            Vector2 n = new Vector2(-e.y, e.x);
            return Vector2.Dot(n, inside - a) > 0f ? n : -n;
        }

        private static void AddStrip(MeshBuffer buffer, Vector3 a, Vector3 b, float height)
        {
            const float half = 0.02f;
            Vector3 along = b - a;
            Vector3 side = new Vector3(-along.z, 0f, along.x).normalized * half;
            Vector3 lift = new Vector3(0f, height, 0f);
            buffer.AddQuadOutward(a - side + lift, a + side + lift, b + side + lift, b - side + lift, InkSurface.Ink, lift + Vector3.down);
        }

        private static float Area(Vector3 a, Vector3 b, Vector3 c) => Mathf.Abs((b.x - a.x) * (c.z - a.z) - (c.x - a.x) * (b.z - a.z)) / 2f;
        private static Vector2 Centroid(Vector2[] p) { Vector2 s = Vector2.zero; foreach (Vector2 v in p) s += v; return s / p.Length; }
        private static float Side(Vector2 a, Vector2 b, Vector2 p) => Mathf.Sign((b.x - a.x) * (p.y - a.y) - (b.y - a.y) * (p.x - a.x));
        private static Vector2Int Key(Vector2 p) => new Vector2Int(Mathf.RoundToInt(p.x * 500f), Mathf.RoundToInt(p.y * 500f));

        private static bool Contains(Vector2[] pentagon, Iso g, Vector2 point)
        {
            foreach (Vector2 v in pentagon)
            {
                if ((g.Apply(v) - point).sqrMagnitude < 1e-6f)
                {
                    return true;
                }
            }
            return false;
        }

        private static bool IsRight(Vector2[] p, Vector2 corner)
        {
            for (int i = 0; i < p.Length; i++)
            {
                if ((p[i] - corner).sqrMagnitude < 1e-8f)
                {
                    Vector2 u = p[(i + p.Length - 1) % p.Length] - corner, v = p[(i + 1) % p.Length] - corner;
                    return Mathf.Abs(Vector2.Dot(u.normalized, v.normalized)) < 1e-3f;
                }
            }
            return false;
        }
    }
}
