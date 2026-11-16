using System.Collections.Generic;
using MarsRomantik.Core.Play;
using MarsRomantik.Core.Tiles;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>
    /// Testlerde kullanılan sonlu kaynak: verilen karoları sırayla verir, ödül olarak Nötr karo ekler. Yalnızca ücretsiz
    /// alta gönderme yapar; ücretli gönderim gerçek destede (TileDeck) sınanır. Sayı eşiği ücretli için de doğru
    /// söylenir (CanSendToBottom testleri), ama gönderim yapılmaz.
    /// </summary>
    internal sealed class ListSource : ITileSource
    {
        private static readonly Tile Blank = Tile.Uniform(EdgeType.Neutral);
        private readonly List<Tile> _tiles;
        private int _next;

        public ListSource(params Tile[] tiles)
        {
            _tiles = new List<Tile>(tiles);
        }

        public int Added { get; private set; }

        public int Remaining => _tiles.Count - _next;

        public int DrawnIndex => _next - 1;

        public bool TryDraw(out Tile tile)
        {
            if (!TryPeek(0, out tile))
            {
                return false;
            }
            _next++;
            return true;
        }

        public void AddTiles(int count)
        {
            Added += count;
            for (int i = 0; i < count; i++)
            {
                _tiles.Add(Blank);
            }
        }

        public bool TryPeek(int offset, out Tile tile)
        {
            if (offset < 0 || offset >= Remaining)
            {
                tile = default;
                return false;
            }
            tile = _tiles[_next + offset];
            return true;
        }

        public TileSourceState SaveState() => new TileSourceState(_next, _tiles.Count, 1u);

        public void RestoreState(TileSourceState state)
        {
            _tiles.RemoveRange(state.Count, _tiles.Count - state.Count);
            _next = state.Next;
        }

        public bool CanSendToBottom(bool paid) => _next > 0 && Remaining >= (paid ? 2 : 1);

        public bool TrySendDrawnToBottom(bool paid, out Tile removed, out int newEntry)
        {
            removed = default;
            newEntry = -1;
            if (paid || !CanSendToBottom(false))
            {
                return false;
            }
            newEntry = _tiles.Count;
            _tiles.Add(_tiles[_next - 1]);
            return true;
        }
    }
}