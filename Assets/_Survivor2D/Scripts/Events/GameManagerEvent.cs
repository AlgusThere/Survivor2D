using System;

public static class GameManagerEvent
{
    public static event Action<GameState> GameStateRequestedAction;
    public static void RaiseGameStateAction(GameState GameStateRequested) => GameStateRequestedAction?.Invoke(GameStateRequested);
    //----------------------------------------------------
    public static event Action GamePauseRequestedAction;
    public static void RaiseGamePause() => GamePauseRequestedAction?.Invoke();
    //----------------------------------------------------
    public static event Action<bool> PausePanelRequestedAction;
    public static void RaisePausePanelAction(bool isActive) => PausePanelRequestedAction?.Invoke(isActive);
}
