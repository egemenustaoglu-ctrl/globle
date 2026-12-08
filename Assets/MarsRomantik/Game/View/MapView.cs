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
    /// Haritayı sahnede çizer: dolu her hücre için bir karo nesnesi. Yalnızca gösterir; yerleştirme ya da başka bir kural
    /// kararı vermez. Karolar bu nesnenin çocuklarıdır; gezegenin merkezi bu nesnenin orijinidir.
    /// <para>
    /// Gezegen (Ege'nin kararı, 2026-11-19): her hücrenin kendi düzlemi vardır (<see cref="CellRotation"/>; yerel +Y dışa
    /// bakar) ve şekli kendi köşelerinden gelir (<see cref="ShapeOf"/>). Bu yüzden karo mesh'i hücreye özeldir ve karo
    /// nesnesine aittir. Eldeki karonun hücreye biçimlenmiş mesh'leri küçük bir önbellekte tutulur (fare hücreler arasında
    /// gidip gelirken yeniden üretilmesin); konan karo, önbellekteki mesh'i devralır.
    /// </para>
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MapView : MonoBehaviour
    {
        [SerializeField] private TilePalette palette;
        [SerializeField] private Material tileMaterial;
        [Tooltip("Hücre boyutu: 1'de hücrelerin ortalama alanı köşe yarıçapı 1 olan altıgeninkine eşittir.")]
        [SerializeField, Min(0.01f)] private float hexSize = 1f;

        /// <summary>Eldeki karonun biçimlenmiş mesh önbelleğinin büyüklüğü.</summary>
        public const int HandCacheCapacity = 6;

        private readonly Dictionary<CellCoord, GameObject> _tileObjects = new Dictionary<CellCoord, GameObject>();
        private readonly CellMeshCache _ownedMeshes = new CellMeshCache(); // hücreye özel mesh
        private readonly Dictionary<CellCoord, CellShape> _shapes = new Dictionary<CellCoord, CellShape>();
        private readonly List<(CellCoord cell, int key, Mesh mesh)> _handCache = new List<(CellCoord, int, Mesh)>();
        private TileMeshLibrary _library;
        private int _planetSize = Planet.DefaultSize;

        /// <summary>Sahnedeki karo nesnesi sayısı.</summary>
        public int TileViewCount => _tileObjects.Count;

        public float HexSize => hexSize;

        public TilePalette Palette => palette;

        public Material TileMaterial => tileMaterial;

        /// <summary>Çizilen gezegen (son <see cref="Rebuild"/> ya da <see cref="SetPlanet"/>).</summary>
        public Planet Planet => Planet.Get(_planetSize);

        /// <summary>Hücre ↔ konum dönüşümü; görünüm ve girdi aynı düzeni kullanır.</summary>
        public CellLayout Layout => new CellLayout(Planet, hexSize);

        /// <summary>Gezegenin bu nesneye göre yarıçapı.</summary>
        public float PlanetRadius => (float)Layout.Radius;

        /// <summary>Önbellekteki hücre şekli sayısı (testler için).</summary>
        public int ShapeCacheCount => _shapes.Count;

        /// <summary>Şekil ayarı her değiştiğinde artar; örtüler hücreye özel mesh'lerini buna göre yeniler.</summary>
        public int ShapeVersion { get; private set; }

        /// <summary>Gezegeni değiştirir (boy farklıysa karo nesneleri ve şekiller temizlenir).</summary>
        public void SetPlanet(Planet planet)
        {
            if (planet == null)
            {
                throw new ArgumentNullException(nameof(planet));
            }
            if (planet.Size == _planetSize)
            {
                return;
            }
            Clear();
            DisposeHandCache();
            _shapes.Clear();
            _planetSize = planet.Size;
            ShapeVersion++;
        }

        /// <summary>Hücrenin görünümdeki şekli (boyut 1, boşluksuz): hücrenin kendi düzlemindeki köşeleri.</summary>
        public CellShape ShapeOf(CellCoord cell)
        {
            if (!_shapes.TryGetValue(cell, out CellShape shape))
            {
                switch (StylePrototype.CellShapeStyle)
                {
                    case 1:
                        shape = CellShape.FromCellRegular(Layout, cell, CellShape.RegularScaleFor(Layout));
                        break;
                    case 2:
                        shape = CellShape.FromCellRegular(Layout, cell);
                        break;
                    default:
                        shape = CellShape.FromCell(Layout, cell);
                        break;
                }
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
            ShapeVersion++;
        }

        /// <summary>Hücre merkezinin bu nesneye göre yerel konumu (gezegenin yüzeyinde).</summary>
        public Vector3 CellToLocalPosition(CellCoord cell)
        {
            return ToVector(Layout.CellToWorld(cell));
        }

        /// <summary>Hücrenin dışa bakan birim normali (bu nesneye göre).</summary>
        public Vector3 CellNormal(CellCoord cell)
        {
            return ToVector(Layout.Normal(cell));
        }

        /// <summary>Hücrenin düzleminin dönüşü: yerel +Y dışa, yerel +Z tabandan tepeye.</summary>
        public Quaternion CellRotation(CellCoord cell)
        {
            CellLayout layout = Layout;
            return Quaternion.LookRotation(ToVector(layout.Forward(cell)), ToVector(layout.Normal(cell)));
        }

        /// <summary>Hücrenin üstünde, normal boyunca <paramref name="lift"/> yükseklikteki yerel konum.</summary>
        public Vector3 CellPoint(CellCoord cell, float lift)
        {
            return CellToLocalPosition(cell) + CellNormal(cell) * lift;
        }

        /// <summary>Nesneyi hücrenin düzlemine oturtur (bu nesnenin çocuğu olmalı): konum, dönüş ve ölçek.</summary>
        public void PlaceOnCell(Transform target, CellCoord cell, float lift, float scale)
        {
            target.localPosition = CellPoint(cell, lift);
            target.localRotation = CellRotation(cell);
            target.localScale = new Vector3(scale, scale, scale);
        }

        /// <summary>Hücrenin yerel uzayındaki noktanın (karo yerel uzayı, boyut 1) bu nesneye göre konumu.</summary>
        public Vector3 CellLocalToMap(CellCoord cell, Vector3 local)
        {
            return CellToLocalPosition(cell) + CellRotation(cell) * (local * hexSize);
        }

        private static Vector3 ToVector(Vec3 v) => new Vector3((float)v.X, (float)v.Y, (float)v.Z);

        /// <summary>Bütün karo nesnelerini silip haritayı baştan çizer (haritanın gezegenine geçer).</summary>
        public void Rebuild(CellMap map)
        {
            if (map == null)
            {
                throw new ArgumentNullException(nameof(map));
            }

            // Mesh'ler de bırakılır: palet değiştiyse yeni renklerle baştan üretilir.
            ReleaseResources();
            SetPlanet(map.Planet);

            // Sözlük sırasına güvenilmez: hücreler sıralanır, hiyerarşi her seferinde aynı olur.
            var cells = new List<CellCoord>(map.OccupiedCells);
            cells.Sort((a, b) => a.CompareTo(b));
            foreach (CellCoord cell in cells)
            {
                if (map.TryGetTile(cell, out Tile tile))
                {
                    SetTile(cell, tile);
                }
            }
            RefreshSeams(map);
        }

        private readonly SeamLayer _seams = new SeamLayer();

        /// <summary>Eşleşen kenarlardaki köprüler (dikişsiz renk alanları).</summary>
        public SeamLayer Seams => _seams;

        /// <summary>
        /// Eşleşen kenarların köprülerini haritayla eşitler (hamle ve geri almadan sonra; <see cref="Rebuild"/> ve
        /// <see cref="SyncTiles"/> kendisi çağırır).
        /// </summary>
        public void RefreshSeams(CellMap map)
        {
            if (map == null)
            {
                throw new ArgumentNullException(nameof(map));
            }
            _seams.Refresh(this, map);
        }

        /// <summary>Son <see cref="SetTile"/> eldeki karonun mesh'ini devraldı mı (el o mesh'i artık göstermemeli).</summary>
        public bool LastSetTookHandMesh { get; private set; }

        /// <summary>Hücredeki karoyu çizer; hücrede zaten bir karo nesnesi varsa yenisiyle değiştirir.</summary>
        public void SetTile(CellCoord cell, Tile tile)
        {
            LastSetTookHandMesh = false;
            Mesh mesh = TakeOwnedMesh(cell, tile);
            RemoveTile(cell);
            _ownedMeshes.Set(cell, mesh);

            var tileObject = new GameObject("Karo " + cell);
            Transform tileTransform = tileObject.transform;
            tileTransform.SetParent(transform, false);
            PlaceOnCell(tileTransform, cell, 0f, hexSize);

            tileObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            var meshRenderer = tileObject.AddComponent<MeshRenderer>();
            meshRenderer.sharedMaterial = tileMaterial;
            meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
            meshRenderer.receiveShadows = false;

            _tileObjects[cell] = tileObject;
        }

        /// <summary>
        /// Karonun düzenli (düzlemsel) mesh'ini verir (deste önizlemesi için). Mesh görünüme aittir; çağıran yok etmez.
        /// </summary>
        public Mesh GetTileMesh(Tile tile)
        {
            return Library().Get(tile, 0);
        }

        private TileMeshLibrary Library()
        {
            if (_library == null)
            {
                _library = new TileMeshLibrary(RequirePalette());
            }
            return _library;
        }

        /// <summary>
        /// Karonun hücreye biçimlenmiş mesh'i (eldeki karo için), küçük önbellekten. Mesh görünüme aittir; çağıran yok
        /// etmez ve saklamaz: önbellekten düştüğünde ya da yeniden çizimde yok edilir; yalnızca bir sonraki çağrıya kadar
        /// geçerli sayılmalıdır.
        /// </summary>
        public Mesh GetTileMesh(Tile tile, CellCoord cell)
        {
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

        /// <summary>Hücreye özel karo mesh'i sayısı.</summary>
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

        /// <summary>
        /// Görünümü haritayla eşitler (tutorial sahnesi, 2026-11-24): haritada olup görünümde olmayan karolar çizilir,
        /// görünümde olup haritada olmayanlar silinir. Var olan karo nesnelerine dokunulmaz (iniş animasyonu bozulmaz).
        /// </summary>
        public void SyncTiles(CellMap map)
        {
            var stale = new List<CellCoord>();
            foreach (CellCoord cell in _tileObjects.Keys)
            {
                if (!map.IsOccupied(cell))
                {
                    stale.Add(cell);
                }
            }
            foreach (CellCoord cell in stale)
            {
                RemoveTile(cell);
            }
            foreach (CellCoord cell in map.OccupiedCells)
            {
                if (!_tileObjects.ContainsKey(cell) && map.TryGetTile(cell, out Tile tile))
                {
                    SetTile(cell, tile);
                }
            }
            RefreshSeams(map);
        }

        /// <summary>Karonun mesh'ini, verilen kenarların yan yüzleri olmadan yeniler (<see cref="SeamLayer"/>: birleşen kenarlar).</summary>
        internal void SetOpenWalls(CellCoord cell, Tile tile, int openWalls)
        {
            if (TryGetTileObject(cell, out GameObject tileObject))
            {
                Mesh mesh = TileMeshBuilder.BuildMesh(tile, RequirePalette(), ShapeOf(cell), openWalls);
                tileObject.GetComponent<MeshFilter>().sharedMesh = mesh;
                _ownedMeshes.Set(cell, mesh);
            }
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
            _seams.Clear();
        }

        /// <summary>Karo nesnelerini ve üretilen mesh'leri bırakır. Nesne yok edilirken kendiliğinden çağrılır.</summary>
        public void ReleaseResources()
        {
            Clear();
            DisposeLibrary();
            DisposeHandCache();
            _shapes.Clear();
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
    }
}
