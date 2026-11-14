using UnityEngine;

namespace MarsRomantik.Game.View
{
    /// <summary>Kodla üretilen ilkel şekiller. Hepsi düz gölgelidir ve alt yüzleri çizilmez.</summary>
    internal static class PrimitiveShapes
    {
        /// <summary>Yönlendirilmiş kutu. Eksenler birim ve birbirine dik olmalı.</summary>
        public static void Box(MeshBuffer buffer, Vector3 center, Vector3 axisX, Vector3 axisY, Vector3 axisZ,
            Vector3 halfExtents, Color color)
        {
            Vector3 x = axisX * halfExtents.x;
            Vector3 y = axisY * halfExtents.y;
            Vector3 z = axisZ * halfExtents.z;

            Face(buffer, center, x, y, z, color);
            Face(buffer, center, -x, y, z, color);
            Face(buffer, center, y, x, z, color);
            Face(buffer, center, z, x, y, color);
            Face(buffer, center, -z, x, y, color);
            // Alt yüz (−y) çizilmez: kamera hep yukarıdan baktığı için görünmez.
        }

        private static void Face(MeshBuffer buffer, Vector3 center, Vector3 n, Vector3 u, Vector3 v, Color color)
        {
            buffer.AddQuadOutward(
                center + n + u + v,
                center + n + u - v,
                center + n - u - v,
                center + n - u + v,
                color, center);
        }

        /// <summary>
        /// Dikey kesik koni. Üst yarıçap 0 ise koni olur. Alt tabanı çizilmez.
        /// </summary>
        public static void Frustum(MeshBuffer buffer, Vector3 baseCenter, float bottomRadius, float topRadius,
            float height, int segments, Color sideColor, Color topColor, bool capTop)
        {
            Vector3 interior = baseCenter + new Vector3(0f, height * 0.5f, 0f);
            Vector3 topCenter = baseCenter + new Vector3(0f, height, 0f);

            for (int j = 0; j < segments; j++)
            {
                Vector3 r0 = Radial(j, segments);
                Vector3 r1 = Radial(j + 1, segments);

                Vector3 b0 = baseCenter + r0 * bottomRadius;
                Vector3 b1 = baseCenter + r1 * bottomRadius;
                Vector3 t0 = topCenter + r0 * topRadius;
                Vector3 t1 = topCenter + r1 * topRadius;

                buffer.AddQuadOutward(b0, b1, t1, t0, sideColor, interior);
                if (capTop && topRadius > 0f)
                {
                    buffer.AddTriangleOutward(topCenter, t0, t1, topColor, interior);
                }
            }
        }

        /// <summary>
        /// Yarım küre (kubbe). <paramref name="heightScale"/> 1'den küçükse basık olur.
        /// <paramref name="radialMultipliers"/> verilirse çevre düzensizleşir (kaya).
        /// </summary>
        public static void Dome(MeshBuffer buffer, Vector3 baseCenter, float radius, float heightScale,
            int segments, int rings, Color color, float[] radialMultipliers = null, int multiplierOffset = 0)
        {
            for (int k = 0; k < rings; k++)
            {
                for (int j = 0; j < segments; j++)
                {
                    Vector3 p00 = DomePoint(baseCenter, radius, heightScale, segments, rings, j, k, radialMultipliers, multiplierOffset);
                    Vector3 p10 = DomePoint(baseCenter, radius, heightScale, segments, rings, j + 1, k, radialMultipliers, multiplierOffset);
                    Vector3 p11 = DomePoint(baseCenter, radius, heightScale, segments, rings, j + 1, k + 1, radialMultipliers, multiplierOffset);
                    Vector3 p01 = DomePoint(baseCenter, radius, heightScale, segments, rings, j, k + 1, radialMultipliers, multiplierOffset);
                    buffer.AddQuadOutward(p00, p10, p11, p01, color, baseCenter);
                }
            }
        }

        private static Vector3 DomePoint(Vector3 baseCenter, float radius, float heightScale, int segments, int rings,
            int j, int k, float[] radialMultipliers, int multiplierOffset)
        {
            float elevation = Mathf.PI * 0.5f * k / rings;
            float ringRadius = Mathf.Cos(elevation) * radius;
            if (radialMultipliers != null && radialMultipliers.Length > 0)
            {
                int index = ((j % segments) + multiplierOffset) % radialMultipliers.Length;
                ringRadius *= radialMultipliers[index];
            }
            return baseCenter
                + Radial(j, segments) * ringRadius
                + new Vector3(0f, Mathf.Sin(elevation) * radius * heightScale, 0f);
        }

        /// <summary>Beşik çatı: sırt <paramref name="ridgeAxis"/> boyunca uzanır.</summary>
        public static void GableRoof(MeshBuffer buffer, Vector3 baseCenter, Vector3 ridgeAxis, Vector3 widthAxis,
            float halfLength, float halfWidth, float height, Color color)
        {
            Vector3 interior = baseCenter + new Vector3(0f, height * 0.3f, 0f);
            Vector3 l = ridgeAxis * halfLength;
            Vector3 w = widthAxis * halfWidth;
            Vector3 up = new Vector3(0f, height, 0f);

            Vector3 ridgeA = baseCenter + l + up;
            Vector3 ridgeB = baseCenter - l + up;

            buffer.AddQuadOutward(baseCenter + l + w, baseCenter - l + w, ridgeB, ridgeA, color, interior);
            buffer.AddQuadOutward(baseCenter + l - w, baseCenter - l - w, ridgeB, ridgeA, color, interior);
            buffer.AddTriangleOutward(baseCenter + l + w, baseCenter + l - w, ridgeA, color, interior);
            buffer.AddTriangleOutward(baseCenter - l + w, baseCenter - l - w, ridgeB, color, interior);
        }

        private static Vector3 Radial(int j, int segments)
        {
            float angle = Mathf.PI * 2f * (j % segments) / segments;
            return new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
        }
    }
}
