using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        // For debug:
        Debug.Log("Starting game with difficulty: " +
            (DifficultyManager.Instance != null ? DifficultyManager.Instance.SelectedDifficulty.ToString() : "null"));

        SceneManager.LoadScene("Spring"); // Loads your Spring scene or any other scene
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void OpenDifficultyPanel()
    {
        if (DifficultyManager.Instance != null)
            DifficultyManager.Instance.ShowDifficultyPanel();
    }
}
