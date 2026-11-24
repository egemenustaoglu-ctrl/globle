namespace MarsRomantik.Game.Play
{
    /// <summary>
    /// Gezegeni çevirme hatırlatması (Ege, 2026-11-24): oyuncu bir süre gezegeni kendisi çevirmezse alt şeritte
    /// "Middle mouse or WASD: turn the planet" yazar. Bütün oyunlar boyunca toplam <see cref="MaxShows"/> kez (sayaç
    /// ayarlarda saklanır), sonra bir daha hatırlatılmaz. Saf mantık: zamanı ve sayacı çağıran verir.
    /// </summary>
    public sealed class OrbitReminder
    {
        /// <summary>Toplam kaç kez hatırlatılır.</summary>
        public const int MaxShows = 3;

        /// <summary>Gezegen bu kadar süre (saniye) çevrilmezse hatırlatılır.</summary>
        public const float IdleSeconds = 40f;

        /// <summary>Hatırlatma ne kadar kalır (saniye).</summary>
        public const float ShowSeconds = 6f;

        /// <summary>İlk birkaç hamlede ipuçları zaten anlatır: sayaç bu kadar karodan sonra başlar.</summary>
        public const int MinPlaced = 3;

        public const string Text = "Middle mouse or WASD: turn the planet";

        private float _idleFrom = -1f;
        private float _showUntil = -1f;

        /// <summary>
        /// Her karede çağrılır. <paramref name="lastTurn"/> oyuncunun gezegeni en son çevirdiği an (yoksa −1),
        /// <paramref name="shown"/> bugüne dek kaç kez hatırlatıldığı. Yeni bir hatırlatma başladıysa
        /// <paramref name="started"/> true olur (çağıran sayacı artırır). Hatırlatma görünüyorsa true döner.
        /// </summary>
        public bool Update(float now, float lastTurn, int placed, int shown, out bool started)
        {
            started = false;
            if (_idleFrom < 0f || placed < MinPlaced)
            {
                _idleFrom = now;
            }
            if (lastTurn > _idleFrom)
            {
                _idleFrom = lastTurn;
                _showUntil = -1f; // çevirdi: hatırlatma kalkar
            }
            if (now < _showUntil)
            {
                return true;
            }
            if (shown < MaxShows && placed >= MinPlaced && now - _idleFrom >= IdleSeconds)
            {
                started = true;
                _showUntil = now + ShowSeconds;
                _idleFrom = now; // bir sonraki hatırlatma için yeniden say
                return true;
            }
            return false;
        }

        /// <summary>Oyun dışı (menü, oyun sonu): hatırlatma kalkar, sayım baştan.</summary>
        public void Reset()
        {
            _idleFrom = -1f;
            _showUntil = -1f;
        }
    }
}
