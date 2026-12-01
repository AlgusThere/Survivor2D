using UnityEngine;

public class InputManager : MonoBehaviour
{
    public void PauseTheGame()
    {
        GameManagerEvent.RaiseGamePause();
    }
}
