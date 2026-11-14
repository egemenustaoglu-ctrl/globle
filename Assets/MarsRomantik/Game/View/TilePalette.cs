using System;
using MarsRomantik.Core.Tiles;
using UnityEngine;

namespace MarsRomantik.Game.View
{
    /// <summary>
    /// Karo görünümünün tek ayar kaynağı: yedi kenar tipinin renkleri, dilim şekillerinin renkleri
    /// ve şekil ölçüleri (Backlog M0-4). Ölçüler altıgen boyutu 1 kabul edilerek verilir.
    /// </summary>
    [CreateAssetMenu(fileName = "TilePalette", menuName = "MarsRomantik/Karo Paleti")]
    public sealed class TilePalette : ScriptableObject
    {
        [Header("Kenar tipi renkleri (dilimin üst yüzü)")]
        [SerializeField] private Color regolith = new Color(0.62f, 0.33f, 0.22f);
        [SerializeField] private Color habitat = new Color(0.93f, 0.55f, 0.20f);
        [SerializeField] private Color food = new Color(0.42f, 0.72f, 0.30f);
        [SerializeField] private Color oxygen = new Color(0.30f, 0.78f, 0.80f);
        [SerializeField] private Color water = new Color(0.22f, 0.45f, 0.85f);
        [SerializeField] private Color electricity = new Color(0.96f, 0.82f, 0.22f);
        [SerializeField] private Color conveyor = new Color(0.58f, 0.36f, 0.78f);

        [Header("Karo gövdesi")]
        [Tooltip("Prizmanın kalınlığı.")]
        [SerializeField, Range(0.05f, 0.6f)] private float thickness = 0.25f;
        [Tooltip("Karolar arasında kalan boşluk (köşe yarıçapından düşülür).")]
        [SerializeField, Range(0f, 0.15f)] private float gap = 0.04f;
        [Tooltip("Yan yüzlerin üst yüze göre koyuluğu (küçük değer daha koyu).")]
        [SerializeField, Range(0.2f, 0.9f)] private float sideShade = 0.6f;

        [Header("Dilim şekilleri")]
        [Tooltip("Şekillerin ölçeği. 1,2'ye kadar şekiller dilimin içinde kalır.")]
        [SerializeField, Range(0.5f, 1.2f)] private float propScale = 1f;
        [Tooltip("Şekillerin tek tek boyutu (1 = en büyük; dilimden taşmaz).")]
        [SerializeField, Range(0.5f, 1f)] private float domeSize = 1f;
        [SerializeField, Range(0.5f, 1f)] private float greenhouseSize = 1f;
        [SerializeField, Range(0.5f, 1f)] private float towerSize = 1f;
        [SerializeField, Range(0.5f, 1f)] private float poolSize = 1f;
        [SerializeField, Range(0.5f, 1f)] private float panelSize = 1f;
        [SerializeField, Range(0.5f, 1f)] private float rockSize = 1f;
        [SerializeField] private Color habitatDome = new Color(0.97f, 0.93f, 0.88f);
        [SerializeField] private Color greenhouseFrame = new Color(0.92f, 0.95f, 0.90f);
        [SerializeField] private Color greenhouseGlass = new Color(0.72f, 0.92f, 0.70f);
        [SerializeField] private Color oxygenTower = new Color(0.88f, 0.96f, 0.97f);
        [SerializeField] private Color oxygenCap = new Color(0.10f, 0.55f, 0.60f);
        [SerializeField] private Color poolRim = new Color(0.80f, 0.86f, 0.95f);
        [SerializeField] private Color waterSurface = new Color(0.10f, 0.28f, 0.70f);
        [SerializeField] private Color solarPanel = new Color(0.12f, 0.18f, 0.42f);
        [SerializeField] private Color propMetal = new Color(0.55f, 0.55f, 0.58f);
        [SerializeField] private Color rock = new Color(0.36f, 0.17f, 0.12f);

        [Header("Yürüyen bant")]
        [Tooltip("Şeridin yarı genişliği (altıgen boyutu 1 iken).")]
        [SerializeField, Range(0.06f, 0.16f)] private float beltHalfWidth = 0.11f;
        [Tooltip("Şeridin ve göbeğin yüksekliği.")]
        [SerializeField, Range(0.02f, 0.12f)] private float beltHeight = 0.05f;
        [Tooltip("Merkezdeki göbeğin yarıçapı.")]
        [SerializeField, Range(0.15f, 0.3f)] private float hubRadius = 0.22f;
        [SerializeField] private Color conveyorBelt = new Color(0.36f, 0.20f, 0.55f);
        [SerializeField] private Color conveyorHub = new Color(0.78f, 0.66f, 0.92f);

        [Header("İniş modülü")]
        [SerializeField] private Color landingFrame = new Color(0.62f, 0.63f, 0.66f);
        [SerializeField] private Color landerBody = new Color(0.82f, 0.83f, 0.86f);
        [SerializeField] private Color landerDome = new Color(0.95f, 0.96f, 0.98f);

        [Header("Yerleştirme")]
        [Tooltip("Konulabilir hücreleri gösteren halkanın rengi.")]
        [SerializeField] private Color frontierMarker = new Color(0.95f, 0.84f, 0.68f);

        [Header("Gömülü ışık")]
        [Tooltip("Yüzeyden ışığa bakan yön. Y pozitif olmalı.")]
        [SerializeField] private Vector3 lightDirection = new Vector3(-0.35f, 0.8f, -0.45f);
        [Tooltip("Işık almayan yüzün parlaklığı.")]
        [SerializeField, Range(0f, 1f)] private float ambient = 0.45f;

        public float Thickness => thickness;

        /// <summary>Altıgen boyutu 1 iken karonun köşe yarıçapı (boşluk düşülmüş).</summary>
        public float CornerRadius => 1f - gap;

        public float SideShade => sideShade;
        public float PropScale => propScale;
        /// <summary>Birim ışık yönü. Yukarı bileşeni en az 0,2 olacak biçimde düzeltilir; her zaman geçerlidir.</summary>
        public Vector3 LightDirection => SafeLightDirection(lightDirection);
        public float Ambient => ambient;

        public float DomeSize => domeSize;
        public float GreenhouseSize => greenhouseSize;
        public float TowerSize => towerSize;
        public float PoolSize => poolSize;
        public float PanelSize => panelSize;
        public float RockSize => rockSize;
        public float BeltHalfWidth => beltHalfWidth;
        public float BeltHeight => beltHeight;
        public float HubRadius => hubRadius;
        public Color FrontierMarker => frontierMarker;

        public Color HabitatDome => habitatDome;
        public Color GreenhouseFrame => greenhouseFrame;
        public Color GreenhouseGlass => greenhouseGlass;
        public Color OxygenTower => oxygenTower;
        public Color OxygenCap => oxygenCap;
        public Color PoolRim => poolRim;
        public Color WaterSurface => waterSurface;
        public Color SolarPanel => solarPanel;
        public Color PropMetal => propMetal;
        public Color Rock => rock;
        public Color ConveyorBelt => conveyorBelt;
        public Color ConveyorHub => conveyorHub;
        public Color LandingFrame => landingFrame;
        public Color LanderBody => landerBody;
        public Color LanderDome => landerDome;

        /// <summary>Kenar tipinin rengi (dilimin üst yüzü).</summary>
        public Color GetEdgeColor(EdgeType type)
        {
            switch (type)
            {
                case EdgeType.Regolith: return regolith;
                case EdgeType.Habitat: return habitat;
                case EdgeType.Food: return food;
                case EdgeType.Oxygen: return oxygen;
                case EdgeType.Water: return water;
                case EdgeType.Electricity: return electricity;
                case EdgeType.Conveyor: return conveyor;
                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, "Geçersiz kenar tipi.");
            }
        }

        /// <summary>Kenar tipinin yan yüz rengi: üst yüz renginin koyusu.</summary>
        public Color GetSideColor(EdgeType type)
        {
            Color c = GetEdgeColor(type);
            return new Color(c.r * sideShade, c.g * sideShade, c.b * sideShade, 1f);
        }

        private const float MinLightY = 0.2f;

        private static Vector3 SafeLightDirection(Vector3 raw)
        {
            if (!(raw.sqrMagnitude > 1e-8f) || float.IsInfinity(raw.sqrMagnitude))
            {
                return Vector3.up;
            }

            Vector3 unit = raw.normalized;
            if (unit.y >= MinLightY)
            {
                return unit;
            }

            // Işık fazla yatay ya da aşağıdan: yatay yönü koru, yukarı bileşeni alt sınıra çek.
            var horizontal = new Vector3(unit.x, 0f, unit.z);
            if (horizontal.sqrMagnitude < 1e-8f)
            {
                return Vector3.up;
            }
            return horizontal.normalized * Mathf.Sqrt(1f - MinLightY * MinLightY) + new Vector3(0f, MinLightY, 0f);
        }
    }
}
