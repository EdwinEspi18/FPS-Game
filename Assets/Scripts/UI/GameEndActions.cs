using UnityEngine;

public class GameEndActions : MonoBehaviour
{
    public void RestartScene()
    {
        if (GameController.Instance != null)
        {
            GameController.Instance.RestartCurrentScene();
        }
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
