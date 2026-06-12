using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public GameObject crosshair;
    public TextMeshProUGUI coinText;

    public Slider enemyHealthBar;
    private float enemyHealthBarSmoothValue = 0f;
    private CanvasGroup enemyHealthBarCanvasGroup;
    private bool fadingEnemyBar = false;


    private void Awake()
    {
        Instance = this;
        if (crosshair != null)
            crosshair.SetActive(false);
        if (coinText != null)
            coinText.gameObject.SetActive(false);

        if (enemyHealthBar != null)
        {
            enemyHealthBarCanvasGroup = enemyHealthBar.GetComponent<CanvasGroup>();
            if (enemyHealthBarCanvasGroup == null)
                enemyHealthBarCanvasGroup = enemyHealthBar.gameObject.AddComponent<CanvasGroup>();

            enemyHealthBar.gameObject.SetActive(false);
            enemyHealthBar.value = enemyHealthBar.maxValue;
            enemyHealthBarCanvasGroup.alpha = 1f;
        }
    }

    public void ShowCrosshair(bool show)
    {
        if (crosshair != null)
            crosshair.SetActive(show);
    }

    public void UpdateCoinBar(int coins)
    {
        if (coinText != null)
            coinText.text = "Coins: " + coins;
    }

    public void ShowCoinBar(bool show)
    {
        if (coinText != null)
            coinText.gameObject.SetActive(show);
    }

    public void ShowEnemyHealthBar(bool show)
    {
        if (enemyHealthBar == null) return;

        if (show)
        {
            fadingEnemyBar = false;
            enemyHealthBar.gameObject.SetActive(true);
            if (enemyHealthBarCanvasGroup != null)
                enemyHealthBarCanvasGroup.alpha = 1f;
        }
        else
        {
            if (enemyHealthBarCanvasGroup != null)
            {
                fadingEnemyBar = true;
            }
            else
            {
                enemyHealthBar.gameObject.SetActive(false);
            }
        }
    }

    public void SetEnemyHealthBar(float value, float max)
    {
        if (enemyHealthBar != null)
        {
            enemyHealthBar.maxValue = max;
            enemyHealthBarSmoothValue = value;
        }
    }

    void Update()
    {
        // Animate enemy health bar value
        if (enemyHealthBar != null && enemyHealthBar.gameObject.activeSelf)
        {
            enemyHealthBar.value = Mathf.Lerp(enemyHealthBar.value, enemyHealthBarSmoothValue, Time.deltaTime * 8f);

            // Fade out if requested
            if (fadingEnemyBar && enemyHealthBarCanvasGroup != null)
            {
                enemyHealthBarCanvasGroup.alpha -= Time.deltaTime * 1.5f; // Fade speed
                if (enemyHealthBarCanvasGroup.alpha <= 0f)
                {
                    enemyHealthBarCanvasGroup.alpha = 1f;
                    fadingEnemyBar = false;
                    enemyHealthBar.gameObject.SetActive(false);
                }
            }
        }
    }
}
