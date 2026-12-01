using System;
using UnityEngine;

public class PausedPanel : MonoBehaviour
{
    public void StartAgain() => LoadSceneManager.LoadScene(Scenes.MainScene);
    public void TurnToMainMenu() => LoadSceneManager.LoadScene(Scenes.MainMenuScene);
}
