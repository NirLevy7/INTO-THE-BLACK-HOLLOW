using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    private float currentHealth;

    public Image healthBarFill;         // Assign the green fill
    public GameObject healthBarUI;      // Assign the whole PlayerHealthBar GameObject

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();
        healthBarUI.SetActive(false); // Hide health bar initially
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (!healthBarUI.activeSelf)
            healthBarUI.SetActive(true); // Show when taking first damage

        UpdateHealthBar();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateHealthBar()
    {
        healthBarFill.fillAmount = currentHealth / maxHealth;
    }

    void Die()
    {
        Debug.Log("Player died!");
        // Add death behavior here
    }
}
