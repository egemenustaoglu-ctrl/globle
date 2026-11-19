using System;
using MarsRomantik.Core.Tiles;
using UnityEngine;

namespace MarsRomantik.Game.View
{
    /// <summary>
    /// Karo görünümünün tek ayar kaynağı (Backlog M0-4, M0-7). Görünüm 1-bit'tir: renk yoktur, her kenar
    /// tipi bir dolgu deseni ve bir sembolle ayrılır. Ölçüler hücre boyutu 1 kabul edilerek verilir.
    /// İki rengin kendisi malzemede durur (OneBit shader'ının mürekkep ve kâğıt renkleri).
    /// </summary>
    [CreateAssetMenu(fileName = "TilePalette", menuName = "MarsRomantik/Karo Paleti")]
    public sealed class TilePalette : ScriptableObject
    {
        [Header("Karo gövdesi")]
        [Tooltip("Prizmanın kalınlığı.")]
        [SerializeField, Range(0.05f, 0.6f)] private float thickness = 0.25f;
        [Tooltip("Karolar arasında kalan boşluk (köşe yarıçapından düşülür).")]
        [SerializeField, Range(0f, 0.1f)] private float gap = 0.05f;

        [Header("Organik beşgen")]
        [Tooltip("Izgara köşelerinin en büyük kayması (hücre boyutuna oran). 0 = düzenli altıgen. Önerilen 0,08–0,16.")]
        [SerializeField, Range(0f, 0.2f)] private float organicJitter;
        [Tooltip("Kenar ortalarının en büyük kıvrımı (hücre boyutuna oran); komşular aynı kıvrımı paylaşır. 0 = düz kenar. Önerilen 0,03–0,08.")]
        [SerializeField, Range(0f, 0.1f)] private float organicBend;

        [Header("Semboller")]
        [Tooltip("Sembollerin ölçeği. 1,1'e kadar semboller dilimin içinde kalır.")]
        [SerializeField, Range(0.9f, 1.1f)] private float symbolScale = 1f; // beşgenin küçük taban diliminde 0,85 en uzakta 8 pikselin altına iniyordu
        [Tooltip("Sembolün dilimden yüksekliği (0 = düz baskı).")]
        [SerializeField, Range(0f, 0.06f)] private float symbolHeight = 0.025f;
        [Tooltip("Sembolün çevresindeki mürekkep konturun genişliği.")]
        [SerializeField, Range(0.015f, 0.04f)] private float symbolBorder = 0.035f;

        [Header("Hat")]
        [Tooltip("Hat şeridinin yarı genişliği (hücre boyutu 1 iken).")]
        [SerializeField, Range(0.05f, 0.14f)] private float trackHalfWidth = 0.09f;
        [Tooltip("Hat şeridinin ve göbeğinin yüksekliği.")]
        [SerializeField, Range(0.01f, 0.08f)] private float trackHeight = 0.035f;
        [Tooltip("Merkezdeki göbeğin yarıçapı.")]
        [SerializeField, Range(0.12f, 0.28f)] private float hubRadius = 0.18f;

        public float Thickness => thickness;

        /// <summary>Hücre boyutu 1 iken karonun köşe yarıçapı (boşluk düşülmüş).</summary>
        public float CornerRadius => 1f - gap;

        /// <summary>Karolar arası boşluk (hücre boyutu 1 iken köşe yarıçapından düşülen pay).</summary>
        public float Gap => gap;

        /// <summary>Organik beşgen titremesi (0 = düzenli; Organik-Altigen-Arastirma.md).</summary>
        public float OrganicJitter => organicJitter;

        /// <summary>Titremeyi ayarlar (sahne kurulumu, QA ve testler için).</summary>
        public void SetOrganicJitter(float jitter)
        {
            if (float.IsNaN(jitter) || jitter < 0f || jitter > (float)Core.Grid.OrganicField.MaxJitter)
            {
                throw new ArgumentOutOfRangeException(nameof(jitter), jitter, "Titreme 0 ile 0,2 arasında olmalı.");
            }
            organicJitter = jitter;
        }

        /// <summary>Organik kenar kıvrımı (0 = düz kenar).</summary>
        public float OrganicBend => organicBend;

        /// <summary>Kenar kıvrımını ayarlar (sahne kurulumu, QA ve testler için).</summary>
        public void SetOrganicBend(float bend)
        {
            if (float.IsNaN(bend) || bend < 0f || bend > (float)Core.Grid.OrganicField.MaxBend)
            {
                throw new ArgumentOutOfRangeException(nameof(bend), bend, "Kıvrım 0 ile 0,1 arasında olmalı.");
            }
            organicBend = bend;
        }

        public float SymbolScale => symbolScale;
        public float SymbolHeight => symbolHeight;
        public float SymbolBorder => symbolBorder;
        public float TrackHalfWidth => trackHalfWidth;
        public float TrackHeight => trackHeight;
        public float HubRadius => hubRadius;

        /// <summary>
        /// Kenar tipinin dilim deseni. Dört ihtiyacın deseni kendi sembolünün minik tekrarıdır (Daire seyrek nokta,
        /// Üçgen minik üçgenler, Kare minik kareler, Artı minik artılar; Ege'nin kararı, 2026-11-15). Şimşek noktalı
        /// mürekkep (koyu), Nötr ve Hat düz kâğıttır (Hat şeridiyle ayrılır). Desen, grubu uzaktan bir bölge olarak
        /// gösterir; sembol tipi yakından doğrular.
        /// </summary>
        public static InkSurface SliceSurface(EdgeType type)
        {
            switch (type)
            {
                case EdgeType.Neutral: return InkSurface.Regolith;
                case EdgeType.Circle: return InkSurface.Dots;
                case EdgeType.Triangle: return InkSurface.MicroTriangles;
                case EdgeType.Square: return InkSurface.MicroSquares;
                case EdgeType.Cross: return InkSurface.MicroPluses;
                case EdgeType.Bolt: return InkSurface.InkDots;
                case EdgeType.Track: return InkSurface.Regolith;
                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, "Geçersiz kenar tipi.");
            }
        }

        /// <summary>Karonun yan yüzleri: düz siyah; karo siyah zeminde temiz beyaz bir altıgen olarak okunur.</summary>
        public static InkSurface SideSurface => InkSurface.Ink; // düz siyah (Ege, 2026-11-18: kırçıllı görüntü yok, göz yorulmasın)
    }
}
