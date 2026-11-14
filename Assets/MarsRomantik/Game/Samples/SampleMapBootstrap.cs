using MarsRomantik.Game.View;
using UnityEngine;

namespace MarsRomantik.Game.Samples
{
    /// <summary>
    /// Oyun başlayınca vitrin haritasını çizer (Parça 5'in gösterimi). Yerleştirme ve deste
    /// gelince yerini oyun oturumuna bırakır.
    /// </summary>
    [RequireComponent(typeof(MapView))]
    public sealed class SampleMapBootstrap : MonoBehaviour
    {
        private void Start()
        {
            GetComponent<MapView>().Rebuild(SampleMaps.CreateShowcase());
        }
    }
}
