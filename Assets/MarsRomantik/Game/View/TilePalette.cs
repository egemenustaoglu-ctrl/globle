using System;
using MarsRomantik.Core.Tiles;
using UnityEngine;

namespace MarsRomantik.Game.View
{
    /// <summary>
    /// Karo görünümünün tek ayar kaynağı (Backlog M0-4, M0-7). Görünüm düz renkli Bauhaus dilidir (2026-11-20): her kenar
    /// tipi bir dilim rengi ve bir sembolle ayrılır. Ölçüler hücre boyutu 1 kabul edilerek verilir. Renklerin kendisi
    /// malzemede durur (<see cref="BauhausPalette"/>).
    /// </summary>
    [CreateAssetMenu(fileName = "TilePalette", menuName = "MarsRomantik/Karo Paleti")]
    public sealed class TilePalette : ScriptableObject
    {
        [Header("Karo gövdesi")]
        [Tooltip("Prizmanın kalınlığı.")]
        [SerializeField, Range(0.05f, 0.6f)] private float thickness = 0.25f;
        [Tooltip("Karolar arasında kalan boşluk (köşe yarıçapından düşülür).")]
        [SerializeField, Range(0f, 0.1f)] private float gap = 0.05f;

        [Header("Semboller")]
        [Tooltip("Sembollerin ölçeği. 1,1'e kadar semboller dilimin içinde kalır.")]
        [SerializeField, Range(0.9f, 1.1f)] private float symbolScale = 1f; // beşgenin küçük taban diliminde 0,85 en uzakta 8 pikselin altına iniyordu
        [Tooltip("Sembolün dilimden yüksekliği (0 = düz baskı).")]
        [SerializeField, Range(0f, 0.06f)] private float symbolHeight = 0.025f;
        [Tooltip("Sembolün çevresindeki mürekkep konturun genişliği.")]
        [SerializeField, Range(0.015f, 0.04f)] private float symbolBorder = 0.035f;

        [Header("Çizgi (hat)")]
        [Tooltip("Çizginin yarı genişliği (hücre boyutu 1 iken). Ege (2026-11-20): ray yerine minimal ince çizgi.")]
        [SerializeField, Range(0.02f, 0.14f)] private float trackHalfWidth = 0.05f; // görsel tur (2026-11-29): uzakta kayboluyordu
        [Tooltip("Çizginin ve göbeğinin yüksekliği.")]
        [SerializeField, Range(0.01f, 0.08f)] private float trackHeight = 0.02f;
        [Tooltip("Merkezdeki yuvarlak göbeğin yarıçapı.")]
        [SerializeField, Range(0.05f, 0.28f)] private float hubRadius = 0.1f;

        public float Thickness => thickness;

        /// <summary>Hücre boyutu 1 iken karonun köşe yarıçapı (boşluk düşülmüş).</summary>
        public float CornerRadius => 1f - gap;

        /// <summary>Karolar arası boşluk (hücre boyutu 1 iken köşe yarıçapından düşülen pay).</summary>
        public float Gap => gap;

        public float SymbolScale => symbolScale;
        public float SymbolHeight => symbolHeight;
        public float SymbolBorder => symbolBorder;
        public float TrackHalfWidth => trackHalfWidth;
        public float TrackHeight => trackHeight;
        public float HubRadius => hubRadius;

        /// <summary>
        /// Kenar tipinin dilim rengi (Bauhaus paleti, Ege'nin kararı 2026-11-20): Kandinsky eşlemesiyle Daire kobalt, Üçgen
        /// hardal, Kare kırmızı; Artı adaçayı yeşili; Şimşek kömür; Nötr ve Hat kırık beyaz (Hat kömür çubuğuyla ayrılır).
        /// Renk grubu uzaktan bir bölge olarak gösterir; sembol tipi yakından doğrular (renk körlüğünde de).
        /// </summary>
        public static InkSurface SliceSurface(EdgeType type)
        {
            switch (type)
            {
                case EdgeType.Neutral: return InkSurface.Paper;
                case EdgeType.Circle: return InkSurface.CircleColor;
                case EdgeType.Triangle: return InkSurface.TriangleColor;
                case EdgeType.Square: return InkSurface.SquareColor;
                case EdgeType.Cross: return InkSurface.PlusColor;
                case EdgeType.Bolt: return InkSurface.Ink;
                case EdgeType.Track: return InkSurface.Paper;
                case EdgeType.Lucky: return InkSurface.Paper; // dilimleri LuckySlice ile gökkuşağı
                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, "Geçersiz kenar tipi.");
            }
        }

        /// <summary>
        /// Şanslı beşgenin dilimleri (Ege, 2026-11-29): her dilim başka renk, "her şeye uyar" okunsun; ortada yıldız.
        /// </summary>
        public static InkSurface LuckySlice(int index)
        {
            switch (((index % 5) + 5) % 5)
            {
                case 0: return InkSurface.CircleColor;
                case 1: return InkSurface.TriangleColor;
                case 2: return InkSurface.SquareColor;
                case 3: return InkSurface.PlusColor;
                default: return InkSurface.Paper;
            }
        }

        /// <summary>Karonun yan yüzleri: kömür; karo kum zeminde ve koyu gezegende net bir siluetle durur.</summary>
        public static InkSurface SideSurface => InkSurface.Ink;

        /// <summary>
        /// Dilimin yan yüzü (görsel tur, 2026-11-29: kömür yan yüzler gezegenin kenarında siyah bloklar gibi duruyordu):
        /// dilim renginin koyu tonu. Şimşek kömür kalır.
        /// </summary>
        public static InkSurface SideSurfaceFor(EdgeType type)
        {
            switch (type)
            {
                case EdgeType.Circle: return InkSurface.CircleSide;
                case EdgeType.Triangle: return InkSurface.TriangleSide;
                case EdgeType.Square: return InkSurface.SquareSide;
                case EdgeType.Cross: return InkSurface.PlusSide;
                case EdgeType.Bolt: return InkSurface.Ink;
                default: return InkSurface.PaperSide;
            }
        }
    }
}
