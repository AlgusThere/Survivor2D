using UnityEngine;

public enum GameState
{
    Playing,
    Paused,
    GameOver,
    Victory
}

public class GameManager : MonoBehaviour
{
    public GameState CurrentState {get; private set;}
    float _CurrentTimeScale = 1f;

    void Awake()
    {
        CurrentState = GameState.Playing;
        Time.timeScale = _CurrentTimeScale;
    }

    void OnEnable()
    {
        GameManagerEvent.GameStateRequestedAction += ChangeGameState;
        GameManagerEvent.GamePauseRequestedAction += TogglePause;
    }
    void OnDisable()
    {
        GameManagerEvent.GameStateRequestedAction -= ChangeGameState;
        GameManagerEvent.GamePauseRequestedAction -= TogglePause;
        
    }

    private void ChangeGameState(GameState newState)
    {
        if(CurrentState == newState) return;
        CurrentState = newState;
        Time.timeScale = CurrentState == GameState.Playing ? 1f : 0f;
        GameManagerEvent.RaisePausePanelAction(CurrentState == GameState.Paused);
    }
    private void TogglePause()
    {
        if(CurrentState != GameState.Playing && CurrentState != GameState.Paused) return;
        
        GameState newState = CurrentState == GameState.Paused ? GameState.Playing : GameState.Paused;
        ChangeGameState(newState);
    }
}
