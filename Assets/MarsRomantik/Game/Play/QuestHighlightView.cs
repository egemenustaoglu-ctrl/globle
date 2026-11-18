using System;
using System.Collections.Generic;
using MarsRomantik.Core.Hex;
using MarsRomantik.Core.Map;
using MarsRomantik.Core.Play;
using MarsRomantik.Game.View;
using UnityEngine;
using UnityEngine.Rendering;

namespace MarsRomantik.Game.Play
{
    /// <summary>
    /// Görevin açık kenarlarını vurgular (Backlog M3-4): görev işaretinin üzerine gelince, görevin grubunun boş hücreye
    /// bakan her kenarı (hat görevinde hattın açık uçları) siyah çerçeveli gri bir şeritle yanar. Kenarları çekirdek
    /// hesaplar (<see cref="QuestBook.GetOpenEdges"/>); bu görünüm yalnızca çizer.
    /// </summary>
    [RequireComponent(typeof(MapView))]
    [DisallowMultipleComponent]
    public sealed class QuestHighlightView : MonoBehaviour
    {
        // Karonun üst yüzünün az üstünde (semboller ve enerji zikzağı bunun altında kalmasın diye en üstte).
        private const float Clearance = 0.02f;

        private readonly List<(HexCoord cell, HexDirection edge)> _edges = new List<(HexCoord, HexDirection)>();
        private readonly Dictionary<HexCoord, int> _masks = new Dictionary<HexCoord, int>();
        private readonly List<GameObject> _objects = new List<GameObject>();
        private readonly List<Mesh> _meshes = new List<Mesh>();
        private readonly EdgeFit[] _fits = new EdgeFit[HexDirections.Count];

        /// <summary>Vurgulanan kenar sayısı.</summary>
        public int HighlightedEdges { get; private set; }

        /// <summary>Vurgulanan görevin kimliği; yoksa −1.</summary>
        public int QuestId { get; private set; } = -1;

        /// <summary>Görevin açık kenarlarını vurgular (öncekini siler).</summary>
        public void Show(HexMap map, Quest quest)
        {
            if (map == null)
            {
                throw new ArgumentNullException(nameof(map));
            }
            Hide();
            _edges.Clear();
            QuestBook.GetOpenEdges(map, quest, _edges);
            QuestId = quest.Id;
            HighlightedEdges = _edges.Count;
            if (_edges.Count == 0)
            {
                return;
            }

            _masks.Clear();
            foreach ((HexCoord cell, HexDirection edge) in _edges)
            {
                _masks.TryGetValue(cell, out int mask);
                _masks[cell] = mask | (1 << (int)edge);
            }
            var mapView = GetComponent<MapView>();
            float size = mapView.HexSize;
            float top = mapView.Palette.Thickness + Mathf.Max(mapView.Palette.SymbolHeight, mapView.Palette.TrackHeight) + Clearance;
            foreach (KeyValuePair<HexCoord, int> pair in _masks)
            {
                for (int i = 0; i < _fits.Length; i++)
                {
                    _fits[i] = (pair.Value & (1 << i)) != 0 ? EdgeFit.Match : EdgeFit.Open;
                }
                Mesh mesh = OverlayMeshBuilder.BuildEdgeGlowMesh(mapView.Palette, _fits, top, mapView.ShapeOf(pair.Key),
                    InkSurface.Ink); // düz siyah kalın kenar: beyaz çekirdekli uyum ışıldamasından ayrı, dither yok (2026-11-18)
                _meshes.Add(mesh);
                var marker = new GameObject("Görev kenarı " + pair.Key);
                marker.transform.SetParent(transform, false);
                marker.transform.localPosition = mapView.CellToLocalPosition(pair.Key);
                marker.transform.localScale = new Vector3(size, size, size);
                marker.AddComponent<MeshFilter>().sharedMesh = mesh;
                var meshRenderer = marker.AddComponent<MeshRenderer>();
                meshRenderer.sharedMaterial = mapView.TileMaterial;
                meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
                meshRenderer.receiveShadows = false;
                _objects.Add(marker);
            }
        }

        /// <summary>Vurguyu kaldırır.</summary>
        public void Hide()
        {
            foreach (GameObject marker in _objects)
            {
                ViewObjects.Destroy(marker);
            }
            foreach (Mesh mesh in _meshes)
            {
                ViewObjects.Destroy(mesh);
            }
            _objects.Clear();
            _meshes.Clear();
            HighlightedEdges = 0;
            QuestId = -1;
        }

        private void OnDestroy()
        {
            Hide();
        }
    }
}