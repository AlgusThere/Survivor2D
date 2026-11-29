using UnityEngine;
using UnityEngine.SceneManagement;

public enum Scenes
{
    MainMenuScene,
    MainScene
}

public static class LoadSceneManager
{
    public static void LoadScene(Scenes scene)
    {
        SceneManager.LoadScene(scene.ToString());
    }
}
