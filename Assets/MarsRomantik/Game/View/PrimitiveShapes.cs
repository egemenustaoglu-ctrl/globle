using System;
using UnityEngine;

namespace MarsRomantik.Game.View
{
    /// <summary>Kodla üretilen ilkel şekiller. Hepsi düz yüzeylidir ve alt yüzleri çizilmez.</summary>
    public static class PrimitiveShapes
    {
        /// <summary>Yönlendirilmiş kutu. Eksenler birim ve birbirine dik olmalı.</summary>
        public static void Box(MeshBuffer buffer, Vector3 center, Vector3 axisX, Vector3 axisY, Vector3 axisZ,
            Vector3 halfExtents, InkSurface surface)
        {
            Vector3 x = axisX * halfExtents.x;
            Vector3 y = axisY * halfExtents.y;
            Vector3 z = axisZ * halfExtents.z;

            Face(buffer, center, x, y, z, surface);
            Face(buffer, center, -x, y, z, surface);
            Face(buffer, center, y, x, z, surface);
            Face(buffer, center, z, x, y, surface);
            Face(buffer, center, -z, x, y, surface);
            // Alt yüz (−y) çizilmez: kamera hep yukarıdan baktığı için görünmez.
        }

        private static void Face(MeshBuffer buffer, Vector3 center, Vector3 n, Vector3 u, Vector3 v, InkSurface surface)
        {
            buffer.AddQuadOutward(
                center + n + u + v,
                center + n + u - v,
                center + n - u - v,
                center + n - u + v,
                surface, center);
        }

        /// <summary>
        /// Dışbükey bir çokgeni (XZ düzleminde, birim ölçekte) <paramref name="height"/> kadar yükseltir:
        /// üst yüz <paramref name="top"/>, yan yüzler <paramref name="side"/>. Yükseklik 0 ise yalnızca düz
        /// üst yüz çizilir.
        /// </summary>
        public static void ConvexPrism(MeshBuffer buffer, Vector2[] polygon, Vector3 origin, float scale,
            float height, InkSurface top, InkSurface side)
        {
            RequirePolygon(polygon);
            Vector3 lift = new Vector3(0f, height, 0f);
            Vector3 interior = origin + Centroid(polygon, scale) + lift * 0.5f + Vector3.down * 0.001f;
            Vector3 topCenter = origin + Centroid(polygon, scale) + lift;

            for (int i = 0; i < polygon.Length; i++)
            {
                Vector3 a = origin + ToWorld(polygon[i], scale);
                Vector3 b = origin + ToWorld(polygon[(i + 1) % polygon.Length], scale);
                buffer.AddTriangleOutward(topCenter, a + lift, b + lift, top, topCenter + Vector3.down);
                if (height > 0f)
                {
                    buffer.AddQuadOutward(a, b, b + lift, a + lift, side, interior);
                }
            }
        }

        /// <summary>
        /// Dışbükey çokgeni her kenarından <paramref name="distance"/> kadar dışarı genişletir (kontur için).
        /// Çokgenin köşe sırası önemli değildir.
        /// </summary>
        public static Vector2[] Inflate(Vector2[] polygon, float distance)
        {
            RequirePolygon(polygon);
            float orientation = Mathf.Sign(SignedArea(polygon));
            int n = polygon.Length;
            var result = new Vector2[n];
            for (int i = 0; i < n; i++)
            {
                Vector2 prev = polygon[(i - 1 + n) % n];
                Vector2 current = polygon[i];
                Vector2 next = polygon[(i + 1) % n];
                Vector2 n1 = OutwardNormal(prev, current, orientation);
                Vector2 n2 = OutwardNormal(current, next, orientation);
                float denominator = 1f + Vector2.Dot(n1, n2);
                result[i] = current + (n1 + n2) * (distance / Mathf.Max(denominator, 0.1f));
            }
            return result;
        }

        private static Vector2 OutwardNormal(Vector2 from, Vector2 to, float orientation)
        {
            Vector2 edge = (to - from).normalized;
            // Saat yönünün tersindeki (pozitif alanlı) çokgende dış normal kenarın sağındadır.
            return new Vector2(edge.y, -edge.x) * orientation;
        }

        private static float SignedArea(Vector2[] polygon)
        {
            float area = 0f;
            for (int i = 0; i < polygon.Length; i++)
            {
                Vector2 a = polygon[i];
                Vector2 b = polygon[(i + 1) % polygon.Length];
                area += a.x * b.y - b.x * a.y;
            }
            return area * 0.5f;
        }

        private static Vector3 Centroid(Vector2[] polygon, float scale)
        {
            Vector2 sum = Vector2.zero;
            foreach (Vector2 point in polygon)
            {
                sum += point;
            }
            return ToWorld(sum / polygon.Length, scale);
        }

        /// <summary>Çokgen noktası (x doğu, y kuzey) → harita düzlemi (X, Z).</summary>
        private static Vector3 ToWorld(Vector2 point, float scale)
        {
            return new Vector3(point.x * scale, 0f, point.y * scale);
        }

        private static void RequirePolygon(Vector2[] polygon)
        {
            if (polygon == null)
            {
                throw new ArgumentNullException(nameof(polygon));
            }
            if (polygon.Length < 3)
            {
                throw new ArgumentException("Çokgen en az üç köşe ister.", nameof(polygon));
            }
        }

    }
}
