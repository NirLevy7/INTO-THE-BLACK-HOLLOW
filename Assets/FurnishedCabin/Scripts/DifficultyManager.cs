using UnityEngine;
using UnityEngine.SceneManagement;

public enum Difficulty
{
    Easy,
    Medium,
    Hard
}

public class DifficultyManager : MonoBehaviour
{
    public static DifficultyManager Instance;
    public Difficulty SelectedDifficulty = Difficulty.Easy; // Default

    public GameObject mainMenuPanel;
    public GameObject difficultyPanel;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Persist between scenes
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetEasy()
    {
        SelectedDifficulty = Difficulty.Easy;
        StartGame();
    }
    public void SetMedium()
    {
        SelectedDifficulty = Difficulty.Medium;
        StartGame();
    }
    public void SetHard()
    {
        SelectedDifficulty = Difficulty.Hard;
        StartGame();
    }

    private void StartGame()
    {
        Debug.Log("Starting game with difficulty: " + SelectedDifficulty);
        SceneManager.LoadScene("Spring"); // Replace "Spring" with your actual gameplay scene name if needed
    }

    public void ShowDifficultyPanel()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (difficultyPanel != null) difficultyPanel.SetActive(true);
    }

    public void ShowMainMenu()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        if (difficultyPanel != null) difficultyPanel.SetActive(false);
    }
}
