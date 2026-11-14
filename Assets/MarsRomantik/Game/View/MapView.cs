using System;
using System.Collections.Generic;
using MarsRomantik.Core.Hex;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Tiles;
using UnityEngine;
using UnityEngine.Rendering;

namespace MarsRomantik.Game.View
{
    /// <summary>
    /// Haritayı sahnede çizer: dolu her hücre için bir karo nesnesi. Yalnızca gösterir; yerleştirme
    /// ya da başka bir kural kararı vermez. Karolar bu nesnenin çocuklarıdır ve yerel konumları
    /// HexLayout'tan gelir (harita XZ düzleminde).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MapView : MonoBehaviour
    {
        [SerializeField] private TilePalette palette;
        [SerializeField] private Material tileMaterial;
        [Tooltip("Altıgenin merkezden köşeye uzaklığı.")]
        [SerializeField, Min(0.01f)] private float hexSize = 1f;

        private readonly Dictionary<HexCoord, GameObject> _tileObjects = new Dictionary<HexCoord, GameObject>();
        private TileMeshLibrary _library;

        /// <summary>Sahnedeki karo nesnesi sayısı.</summary>
        public int TileViewCount => _tileObjects.Count;

        public float HexSize => hexSize;

        public TilePalette Palette => palette;

        public Material TileMaterial => tileMaterial;

        /// <summary>Hücre ↔ konum dönüşümü; görünüm ve girdi aynı düzeni kullanır.</summary>
        public HexLayout Layout => new HexLayout(hexSize);

        /// <summary>Paleti, malzemeyi ve altıgen boyutunu ayarlar; mevcut karo nesnelerini temizler.</summary>
        public void Configure(TilePalette newPalette, Material newMaterial, float newHexSize)
        {
            if (newPalette == null)
            {
                throw new ArgumentNullException(nameof(newPalette));
            }
            if (!(newHexSize > 0f) || float.IsInfinity(newHexSize))
            {
                throw new ArgumentOutOfRangeException(nameof(newHexSize), newHexSize, "Altıgen boyutu pozitif ve sonlu olmalı.");
            }

            Clear();
            DisposeLibrary();
            palette = newPalette;
            tileMaterial = newMaterial;
            hexSize = newHexSize;
        }

        /// <summary>Hücre merkezinin bu nesneye göre yerel konumu.</summary>
        public Vector3 CellToLocalPosition(HexCoord cell)
        {
            WorldPoint point = Layout.CellToWorld(cell);
            return new Vector3((float)point.X, 0f, (float)point.Z);
        }

        /// <summary>Bütün karo nesnelerini silip haritayı baştan çizer.</summary>
        public void Rebuild(HexMap map)
        {
            if (map == null)
            {
                throw new ArgumentNullException(nameof(map));
            }

            // Mesh'ler de bırakılır: palet değiştiyse yeni renklerle baştan üretilir.
            ReleaseResources();

            // Sözlük sırasına güvenilmez: hücreler sıralanır, hiyerarşi her seferinde aynı olur.
            var cells = new List<HexCoord>(map.OccupiedCells);
            cells.Sort(CompareCells);
            foreach (HexCoord cell in cells)
            {
                if (map.TryGetTile(cell, out Tile tile))
                {
                    SetTile(cell, tile);
                }
            }
        }

        /// <summary>Hücredeki karoyu çizer; hücrede zaten bir karo nesnesi varsa yenisiyle değiştirir.</summary>
        public void SetTile(HexCoord cell, Tile tile)
        {
            Mesh mesh = GetTileMesh(tile, HexMap.IsLandingCell(cell));
            RemoveTile(cell);

            var tileObject = new GameObject("Karo " + cell);
            Transform tileTransform = tileObject.transform;
            tileTransform.SetParent(transform, false);
            tileTransform.localPosition = CellToLocalPosition(cell);
            tileTransform.localScale = new Vector3(hexSize, hexSize, hexSize);

            tileObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            var meshRenderer = tileObject.AddComponent<MeshRenderer>();
            meshRenderer.sharedMaterial = tileMaterial;
            meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
            meshRenderer.receiveShadows = false;

            _tileObjects[cell] = tileObject;
        }

        /// <summary>
        /// Karonun mesh'ini verir (eldeki karo önizlemesi için). Mesh görünüme aittir; çağıran yok etmez.
        /// </summary>
        public Mesh GetTileMesh(Tile tile, bool isLandingModule)
        {
            if (palette == null)
            {
                throw new InvalidOperationException("MapView'a palet atanmamış.");
            }
            if (_library == null)
            {
                _library = new TileMeshLibrary(palette);
            }
            return _library.Get(tile, isLandingModule);
        }

        /// <summary>Hücredeki karo nesnesini siler; yoksa false döner.</summary>
        public bool RemoveTile(HexCoord cell)
        {
            if (!_tileObjects.TryGetValue(cell, out GameObject existing))
            {
                return false;
            }
            _tileObjects.Remove(cell);
            ViewObjects.Destroy(existing);
            return true;
        }

        /// <summary>Hücrenin karo nesnesini verir; yoksa false döner.</summary>
        public bool TryGetTileObject(HexCoord cell, out GameObject tileObject)
        {
            return _tileObjects.TryGetValue(cell, out tileObject) && tileObject != null;
        }

        /// <summary>Bütün karo nesnelerini siler.</summary>
        public void Clear()
        {
            foreach (GameObject tileObject in _tileObjects.Values)
            {
                ViewObjects.Destroy(tileObject);
            }
            _tileObjects.Clear();
        }

        /// <summary>Karo nesnelerini ve üretilen mesh'leri bırakır. Nesne yok edilirken kendiliğinden çağrılır.</summary>
        public void ReleaseResources()
        {
            Clear();
            DisposeLibrary();
        }

        private void OnDestroy()
        {
            ReleaseResources();
        }

        private void DisposeLibrary()
        {
            if (_library != null)
            {
                _library.Dispose();
                _library = null;
            }
        }

        private static int CompareCells(HexCoord a, HexCoord b)
        {
            int byQ = a.Q.CompareTo(b.Q);
            return byQ != 0 ? byQ : a.R.CompareTo(b.R);
        }
    }
}
