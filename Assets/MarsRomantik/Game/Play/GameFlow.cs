namespace MarsRomantik.Game.Play
{
    /// <summary>Kısayolun yapacağı iş.</summary>
    public enum FlowAction
    {
        None,
        TogglePause,
        EndGame,
        NewGame,
        Undo,
    }

    /// <summary>
    /// Oyun akışının kısayol kuralları tek yerde (gözden geçirme D1): Esc menüyü açar/kapatır (oyun bitince değil), E
    /// menüdeyken oyunu bitirir (arayüz bağlıyken kullanılmaz: UX turunda E döndürme tuşu oldu, oyunu bitirmek yalnızca
    /// menü düğmesiyle ve onayla), R yalnızca oyun bitince yeni oyun başlatır (Ege'nin kararı, 2026-11-17), Z oyun
    /// sürerken ve menü kapalıyken son hamleyi geri alır. Arayüz varken kısayolları HudView, yoksa PlacementController
    /// işler; ikisi de bu kuralları kullanır.
    /// </summary>
    public static class GameFlow
    {
        public static FlowAction Decide(bool escape, bool endKey, bool newGameKey, bool undoKey, bool paused, bool over)
        {
            if (escape && !over)
            {
                return FlowAction.TogglePause;
            }
            if (endKey && paused && !over)
            {
                return FlowAction.EndGame;
            }
            if (newGameKey && over)
            {
                return FlowAction.NewGame;
            }
            if (undoKey && !paused && !over)
            {
                return FlowAction.Undo;
            }
            return FlowAction.None;
        }
    }
}