using System;
using System.Collections.Generic;
using MarsRomantik.Core.Grid;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Tiles;
using UnityEngine;
using UnityEngine.Rendering;

namespace MarsRomantik.Game.View
{
    /// <summary>
    /// Haritayı sahnede çizer: dolu her hücre için bir karo nesnesi. Yalnızca gösterir; yerleştirme
    /// ya da başka bir kural kararı vermez. Karolar bu nesnenin çocuklarıdır ve yerel konumları
    /// CellLayout'tan gelir (harita XZ düzleminde).
    /// <para>
    /// Organik beşgen (paletin titremesi &gt; 0): her hücrenin görünümdeki şekli <see cref="Field"/>'ten gelir; karo
    /// mesh'i hücreye özeldir ve karo nesnesine aittir. Eldeki karonun hücreye biçimlenmiş mesh'leri küçük bir
    /// önbellekte tutulur (fare hücreler arasında gidip gelirken yeniden üretilmesin); konan karo, önbellekteki
    /// mesh'i devralır. Titreme 0 iken bugünkü paylaşılan mesh'ler kullanılır.
    /// </para>
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MapView : MonoBehaviour
    {
        [SerializeField] private TilePalette palette;
        [SerializeField] private Material tileMaterial;
        [Tooltip("Hücre boyutu: 1'de beşgenin alanı köşe yarıçapı 1 olan altıgeninkine eşittir.")]
        [SerializeField, Min(0.01f)] private float hexSize = 1f;

        /// <summary>Eldeki karonun biçimlenmiş mesh önbelleğinin büyüklüğü.</summary>
        public const int HandCacheCapacity = 6;

        private readonly Dictionary<CellCoord, GameObject> _tileObjects = new Dictionary<CellCoord, GameObject>();
        private readonly CellMeshCache _ownedMeshes = new CellMeshCache(); // organik karolar: hücreye özel mesh
        private readonly Dictionary<CellCoord, CellShape> _shapes = new Dictionary<CellCoord, CellShape>();
        private readonly List<(CellCoord cell, int key, Mesh mesh)> _handCache = new List<(CellCoord, int, Mesh)>();
        private TileMeshLibrary _library;
        private uint _shapeSeed;
        private float _activeJitter; // paletten Configure/ReleaseResources'ta alınır: tek doğruluk kaynağı
        private float _activeBend;   // kenar kıvrımı; titremeyle aynı anda alınır

        /// <summary>Sahnedeki karo nesnesi sayısı.</summary>
        public int TileViewCount => _tileObjects.Count;

        public float HexSize => hexSize;

        public TilePalette Palette => palette;

        public Material TileMaterial => tileMaterial;

        /// <summary>Hücre ↔ konum dönüşümü; görünüm ve girdi aynı düzeni kullanır.</summary>
        public CellLayout Layout => new CellLayout(hexSize);

        /// <summary>
        /// Hücreler organik mi. Titreme paletten <see cref="Configure"/> ve <see cref="ReleaseResources"/> (dolayısıyla
        /// <see cref="Rebuild"/>, yeni oyun) anında alınır; paletteki değişiklik bir sonraki yeniden çizimde geçerli olur.
        /// Böylece seçim, görünen şekiller ve örtüler hep aynı titremeyi kullanır (konsey incelemesi).
        /// </summary>
        public bool IsOrganic => _activeJitter > 0f || _activeBend > 0f;

        /// <summary>Organik beşgen alanı: görünen hücre şekilleri ve fare seçimi bundan gelir.</summary>
        public OrganicField Field =>
            new OrganicField(Layout, _shapeSeed, Math.Min(_activeJitter, OrganicField.MaxJitter), // 0,2f double'da 0,2'yi az aşar
                Math.Min(_activeBend, OrganicField.MaxBend));

        /// <summary>Önbellekteki hücre şekli sayısı (testler için).</summary>
        public int ShapeCacheCount => _shapes.Count;

        /// <summary>Şekil tohumu; değişince hücre şekilleri değişir (karo nesneleri yeniden çizilmelidir).</summary>
        public uint ShapeSeed => _shapeSeed;

        /// <summary>Şekil ayarı her değiştiğinde artar; örtüler hücreye özel mesh'lerini buna göre yeniler.</summary>
        public int ShapeVersion { get; private set; }

        /// <summary>Şekil tohumunu ayarlar (oyun tohumundan türetilir); mevcut karo nesnelerini temizler.</summary>
        public void SetShapeSeed(uint seed)
        {
            if (seed == _shapeSeed)
            {
                return;
            }
            Clear();
            DisposeHandCache();
            _shapes.Clear();
            _shapeSeed = seed;
            ShapeVersion++;
        }

        /// <summary>Hücrenin görünümdeki şekli (boyut 1, boşluksuz); titreme 0 iken hücrenin yönelimindeki düzenli beşgen.</summary>
        public CellShape ShapeOf(CellCoord cell)
        {
            if (!IsOrganic)
            {
                return CellShape.RegularFor(cell.K);
            }
            if (!_shapes.TryGetValue(cell, out CellShape shape))
            {
                shape = CellShape.FromField(Field, cell);
                _shapes.Add(cell, shape);
            }
            return shape;
        }

        /// <summary>Paleti, malzemeyi ve hücre boyutunu ayarlar; mevcut karo nesnelerini temizler.</summary>
        public void Configure(TilePalette newPalette, Material newMaterial, float newHexSize)
        {
            if (newPalette == null)
            {
                throw new ArgumentNullException(nameof(newPalette));
            }
            if (!(newHexSize > 0f) || float.IsInfinity(newHexSize))
            {
                throw new ArgumentOutOfRangeException(nameof(newHexSize), newHexSize, "Hücre boyutu pozitif ve sonlu olmalı.");
            }

            Clear();
            DisposeLibrary();
            DisposeHandCache();
            _shapes.Clear();
            palette = newPalette;
            tileMaterial = newMaterial;
            hexSize = newHexSize;
            _activeJitter = newPalette.OrganicJitter;
            _activeBend = newPalette.OrganicBend;
            ShapeVersion++;
        }

        /// <summary>Hücre merkezinin bu nesneye göre yerel konumu.</summary>
        public Vector3 CellToLocalPosition(CellCoord cell)
        {
            WorldPoint point = Layout.CellToWorld(cell);
            return new Vector3((float)point.X, 0f, (float)point.Z);
        }

        /// <summary>Bütün karo nesnelerini silip haritayı baştan çizer.</summary>
        public void Rebuild(CellMap map)
        {
            if (map == null)
            {
                throw new ArgumentNullException(nameof(map));
            }

            // Mesh'ler de bırakılır: palet değiştiyse yeni renklerle baştan üretilir.
            ReleaseResources();

            // Sözlük sırasına güvenilmez: hücreler sıralanır, hiyerarşi her seferinde aynı olur.
            var cells = new List<CellCoord>(map.OccupiedCells);
            cells.Sort(CompareCells);
            foreach (CellCoord cell in cells)
            {
                if (map.TryGetTile(cell, out Tile tile))
                {
                    SetTile(cell, tile);
                }
            }
        }

        /// <summary>Hücredeki karoyu çizer; hücrede zaten bir karo nesnesi varsa yenisiyle değiştirir.</summary>
        /// <summary>Son <see cref="SetTile"/> eldeki karonun mesh'ini devraldı mı (el o mesh'i artık göstermemeli).</summary>
        public bool LastSetTookHandMesh { get; private set; }

        public void SetTile(CellCoord cell, Tile tile)
        {
            LastSetTookHandMesh = false;
            Mesh mesh = IsOrganic ? TakeOwnedMesh(cell, tile) : Library().Get(tile, cell.K);
            RemoveTile(cell);
            if (IsOrganic)
            {
                _ownedMeshes.Set(cell, mesh);
            }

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
        /// Karonun yönelim 0'daki mesh'ini verir (deste önizlemesi için). Mesh görünüme aittir; çağıran yok etmez.
        /// </summary>
        public Mesh GetTileMesh(Tile tile)
        {
            return Library().Get(tile, 0);
        }

        private TileMeshLibrary Library()
        {
            if (palette == null)
            {
                throw new InvalidOperationException("MapView'a palet atanmamış.");
            }
            if (_library == null)
            {
                _library = new TileMeshLibrary(palette);
            }
            return _library;
        }

        /// <summary>
        /// Karonun hücreye biçimlenmiş mesh'i (eldeki karo için). Düzenli beşgende paylaşılan mesh; organikte küçük
        /// önbellekten. Mesh görünüme aittir; çağıran yok etmez ve saklamaz: önbellekten düştüğünde ya da yeniden
        /// çizimde yok edilir; yalnızca bir sonraki çağrıya kadar geçerli sayılmalıdır.
        /// </summary>
        public Mesh GetTileMesh(Tile tile, CellCoord cell)
        {
            if (!IsOrganic)
            {
                return Library().Get(tile, cell.K);
            }
            int key = tile.PackedKey;
            int index = IndexOfHand(cell, key);
            if (index >= 0)
            {
                var hit = _handCache[index];
                _handCache.RemoveAt(index);
                _handCache.Add(hit); // en son kullanılan sonda
                return hit.mesh;
            }
            if (_handCache.Count >= HandCacheCapacity)
            {
                ViewObjects.Destroy(_handCache[0].mesh);
                _handCache.RemoveAt(0);
            }
            Mesh mesh = TileMeshBuilder.BuildMesh(tile, RequirePalette(), ShapeOf(cell));
            _handCache.Add((cell, key, mesh));
            return mesh;
        }

        /// <summary>Eldeki karo önbelleğindeki mesh sayısı (testler için).</summary>
        public int HandCacheCount => _handCache.Count;

        /// <summary>Hücreye özel (organik) karo mesh'i sayısı.</summary>
        public int OwnedMeshCount => _ownedMeshes.Count;

        // Konan karonun mesh'i: el önbelleğinde aynı hücre ve dizilişte varsa devralınır, yoksa üretilir.
        private Mesh TakeOwnedMesh(CellCoord cell, Tile tile)
        {
            int index = IndexOfHand(cell, tile.PackedKey);
            if (index >= 0)
            {
                Mesh taken = _handCache[index].mesh;
                _handCache.RemoveAt(index);
                LastSetTookHandMesh = true;
                return taken;
            }
            return TileMeshBuilder.BuildMesh(tile, RequirePalette(), ShapeOf(cell));
        }

        private int IndexOfHand(CellCoord cell, int key)
        {
            for (int i = 0; i < _handCache.Count; i++)
            {
                if (_handCache[i].cell == cell && _handCache[i].key == key && _handCache[i].mesh != null)
                {
                    return i;
                }
            }
            return -1;
        }

        private TilePalette RequirePalette()
        {
            if (palette == null)
            {
                throw new InvalidOperationException("MapView'a palet atanmamış.");
            }
            return palette;
        }

        /// <summary>Hücredeki karo nesnesini siler; yoksa false döner.</summary>
        public bool RemoveTile(CellCoord cell)
        {
            if (!_tileObjects.TryGetValue(cell, out GameObject existing))
            {
                return false;
            }
            _tileObjects.Remove(cell);
            ViewObjects.Destroy(existing);
            _ownedMeshes.Release(cell);
            return true;
        }

        /// <summary>Hücrenin karo nesnesini verir; yoksa false döner.</summary>
        public bool TryGetTileObject(CellCoord cell, out GameObject tileObject)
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
            _ownedMeshes.Clear();
        }

        /// <summary>Karo nesnelerini ve üretilen mesh'leri bırakır. Nesne yok edilirken kendiliğinden çağrılır.</summary>
        public void ReleaseResources()
        {
            Clear();
            DisposeLibrary();
            DisposeHandCache();
            _shapes.Clear(); // palet titremesi değişmiş olabilir
            _activeJitter = palette != null ? palette.OrganicJitter : 0f;
            _activeBend = palette != null ? palette.OrganicBend : 0f;
            ShapeVersion++;
        }

        private void DisposeHandCache()
        {
            foreach (var entry in _handCache)
            {
                ViewObjects.Destroy(entry.mesh);
            }
            _handCache.Clear();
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

        private static int CompareCells(CellCoord a, CellCoord b)
        {
            return a.CompareTo(b);
        }
    }
}
