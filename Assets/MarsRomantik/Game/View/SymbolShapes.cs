using System;
using MarsRomantik.Core.Tiles;
using UnityEngine;

namespace MarsRomantik.Game.View
{
    /// <summary>
    /// Kenar tiplerinin sembolleri (Backlog M0-7). Her sembol bir ya da birkaç dışbükey çokgenden
    /// oluşur; noktalar birim ölçektedir (x doğu, y kuzey = ekranın yukarısı) ve hepsi yarıçapı
    /// <see cref="MaxRadius"/> olan çemberin içinde kalır.
    /// <para>
    /// Semboller dünyaya göre diktir: karo dönünce dilim yer değiştirir ama sembol dönmez. Böylece
    /// üçgen hep yukarı bakar, kare elmasa, artı çarpıya dönmez.
    /// </para>
    /// </summary>
    public static class SymbolShapes
    {
        /// <summary>Bütün sembol noktalarının merkeze en büyük uzaklığı.</summary>
        public const float MaxRadius = 0.9f;

        private static readonly Vector2[][] None = new Vector2[0][];

        // Daire içi boş bir halkadır (○): dolu kareyle küçük boyutta karışmasın. Halka dışbükey dilimlerden kurulur.
        private static readonly Vector2[][] CircleShape = Ring(16, 0.42f, 0.74f);

        // Eşkenar üçgen, tepesi yukarıda; ağırlık merkezi orijinde.
        private static readonly Vector2[][] TriangleShape = { RegularPolygon(3, 0.8f, 90f) };

        private static readonly Vector2[][] SquareShape =
        {
            new[] { new Vector2(-0.56f, -0.56f), new Vector2(0.56f, -0.56f), new Vector2(0.56f, 0.56f), new Vector2(-0.56f, 0.56f) },
        };

        // Kalın artı: yatay ve dikey iki çubuk.
        private static readonly Vector2[][] CrossShape =
        {
            new[] { new Vector2(-0.74f, -0.22f), new Vector2(0.74f, -0.22f), new Vector2(0.74f, 0.22f), new Vector2(-0.74f, 0.22f) },
            new[] { new Vector2(-0.22f, -0.74f), new Vector2(0.22f, -0.74f), new Vector2(0.22f, 0.74f), new Vector2(-0.22f, 0.74f) },
        };

        // Şanslı beşgen (2026-11-29): beş köşeli yıldız; ortada beşgen, çevresinde beş üçgen kol (hepsi dışbükey).
        private static readonly Vector2[][] StarShape = Star(0.86f, 0.36f);

        private static Vector2[][] Star(float outer, float inner)
        {
            var parts = new Vector2[6][];
            var hub = new Vector2[5];
            for (int k = 0; k < 5; k++)
            {
                float a = (126f + 72f * k) * Mathf.Deg2Rad; // iç köşe: iki kolun arası
                hub[k] = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * inner;
            }
            parts[0] = hub;
            for (int k = 0; k < 5; k++)
            {
                float tip = (90f + 72f * k) * Mathf.Deg2Rad;
                parts[k + 1] = new[] { hub[(k + 4) % 5], new Vector2(Mathf.Cos(tip), Mathf.Sin(tip)) * outer, hub[k] };
            }
            return parts;
        }

        // Şimşek: sola yatık iki paralelkenar; alttaki sağa kaydırılmış (zikzak).
        private static readonly Vector2[][] BoltShape =
        {
            new[] { new Vector2(-0.08f, 0.82f), new Vector2(0.34f, 0.82f), new Vector2(0.02f, 0.0f), new Vector2(-0.40f, 0.0f) },
            new[] { new Vector2(-0.02f, 0.10f), new Vector2(0.40f, 0.10f), new Vector2(0.08f, -0.82f), new Vector2(-0.34f, -0.82f) },
        };

        /// <summary>
        /// Tipin sembolünü oluşturan dışbükey çokgenler; Nötr ve Hat için boştur. Her çağrı yeni bir kopya
        /// döndürür; çağıran değiştirse de semboller bozulmaz.
        /// </summary>
        public static Vector2[][] Of(EdgeType type)
        {
            Vector2[][] source = Source(type);
            var copy = new Vector2[source.Length][];
            for (int i = 0; i < source.Length; i++)
            {
                copy[i] = (Vector2[])source[i].Clone();
            }
            return copy;
        }

        private static Vector2[][] Source(EdgeType type)
        {
            switch (type)
            {
                case EdgeType.Neutral: return None;
                case EdgeType.Circle: return CircleShape;
                case EdgeType.Triangle: return TriangleShape;
                case EdgeType.Square: return SquareShape;
                case EdgeType.Cross: return CrossShape;
                case EdgeType.Bolt: return BoltShape;
                case EdgeType.Track: return None;
                case EdgeType.Lucky: return StarShape;
                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, "Geçersiz kenar tipi.");
            }
        }

        /// <summary>Tipin sembolü var mı (dört ihtiyaç ve Şimşek).</summary>
        public static bool HasSymbol(EdgeType type)
        {
            return Source(type).Length > 0;
        }

        /// <summary>Nokta sembolün içinde mi (birim ölçekte). Testler ve örtüşme ölçümü için.</summary>
        public static bool Contains(EdgeType type, Vector2 point)
        {
            foreach (Vector2[] polygon in Source(type))
            {
                if (ConvexContains(polygon, point))
                {
                    return true;
                }
            }
            return false;
        }

        private static bool ConvexContains(Vector2[] polygon, Vector2 point)
        {
            float sign = 0f;
            for (int i = 0; i < polygon.Length; i++)
            {
                Vector2 a = polygon[i];
                Vector2 b = polygon[(i + 1) % polygon.Length];
                float cross = (b.x - a.x) * (point.y - a.y) - (b.y - a.y) * (point.x - a.x);
                if (Mathf.Abs(cross) < 1e-9f)
                {
                    continue;
                }
                if (sign == 0f)
                {
                    sign = Mathf.Sign(cross);
                }
                else if (Mathf.Sign(cross) != sign)
                {
                    return false;
                }
            }
            return true;
        }

        private static Vector2[][] Ring(int segments, float inner, float outer)
        {
            var parts = new Vector2[segments][];
            for (int i = 0; i < segments; i++)
            {
                float a0 = 2f * Mathf.PI * i / segments;
                float a1 = 2f * Mathf.PI * (i + 1) / segments;
                var d0 = new Vector2(Mathf.Cos(a0), Mathf.Sin(a0));
                var d1 = new Vector2(Mathf.Cos(a1), Mathf.Sin(a1));
                parts[i] = new[] { d0 * inner, d0 * outer, d1 * outer, d1 * inner };
            }
            return parts;
        }

        private static Vector2[] RegularPolygon(int sides, float radius, float startDegrees)
        {
            var points = new Vector2[sides];
            for (int i = 0; i < sides; i++)
            {
                float angle = (startDegrees + 360f * i / sides) * Mathf.Deg2Rad;
                points[i] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
            }
            return points;
        }
    }
}
