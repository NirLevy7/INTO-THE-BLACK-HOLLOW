using UnityEngine;

public class DifficultyEnemyEnabler : MonoBehaviour
{
    public GameObject[] springEnemies;  // Assign all spring enemies in Spring scene ONLY
    public GameObject[] caveBosses;     // Assign all cave bosses in Cave scene ONLY

    void Start()
    {
        var difficulty = DifficultyManager.Instance.SelectedDifficulty;

        // Handle Spring Enemies (same for Easy & Medium: off, Hard: on)
        if (springEnemies != null)
        {
            bool enableSpring = (difficulty == Difficulty.Hard);
            foreach (var enemy in springEnemies)
                if (enemy != null) enemy.SetActive(enableSpring);
        }

        // Handle Cave Bosses
        if (caveBosses != null)
        {
            // Easy: Only first boss active (if exists)
            if (difficulty == Difficulty.Easy)
            {
                for (int i = 0; i < caveBosses.Length; i++)
                {
                    if (caveBosses[i] != null)
                        caveBosses[i].SetActive(i == 0); // Only activate first boss
                }
            }
            // Medium/Hard: Activate first two bosses if they exist
            else if (difficulty == Difficulty.Medium || difficulty == Difficulty.Hard)
            {
                for (int i = 0; i < caveBosses.Length; i++)
                {
                    if (caveBosses[i] != null)
                        caveBosses[i].SetActive(i < 2); // Only activate first two bosses
                }
            }
        }
    }
}
