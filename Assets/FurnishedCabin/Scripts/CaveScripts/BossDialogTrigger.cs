using UnityEngine;
using UnityEngine.UI;

public class BossDialogTrigger : MonoBehaviour
{
    public GameObject dialogPanel;   // Assign the panel with your text and buttons
    public Button giveCoinsButton;   // Assign "OK, take it"
    public Button neverButton;       // Assign "Never!!"
    public GameObject boss;          // The boss GameObject
    public MonoBehaviour bossAI;     // Reference to EnemyChase or similar
    public Collider barrier;         // Collider that blocks way to Spring scene

    private void Start()
    {
        dialogPanel.SetActive(false);
        if (bossAI != null)
            bossAI.enabled = false; // Boss doesn't attack yet

        giveCoinsButton.onClick.AddListener(OnGiveCoins);
        neverButton.onClick.AddListener(OnNever);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            dialogPanel.SetActive(true);
            // Optionally, pause player movement here
        }
    }

    void OnGiveCoins()
    {
        // Set coins to 0 and update the UI, and mark that coins were given to boss 2
        if (GameManager.Instance != null)
        {
            GameManager.Instance.coins = 0;
            GameManager.Instance.gaveCoinsToBoss2 = true; // <--- NEW FLAG
            if (UIManager.Instance != null)
                UIManager.Instance.UpdateCoinBar(0);
        }

        // Fade out boss and remove barrier
        StartCoroutine(FadeOutBoss());
        if (barrier != null)
            barrier.enabled = false; // Remove barrier
        dialogPanel.SetActive(false);
    }

    void OnNever()
    {
        if (bossAI != null)
            bossAI.enabled = true; // Boss starts attacking
        dialogPanel.SetActive(false);
    }

    System.Collections.IEnumerator FadeOutBoss()
    {
        Renderer[] renderers = boss.GetComponentsInChildren<Renderer>();
        float fadeTime = 1.0f;
        float elapsed = 0f;

        while (elapsed < fadeTime)
        {
            foreach (var rend in renderers)
            {
                foreach (var mat in rend.materials)
                {
                    Color c = mat.color;
                    c.a = Mathf.Lerp(1f, 0f, elapsed / fadeTime);
                    mat.color = c;
                }
            }
            elapsed += Time.deltaTime;
            yield return null;
        }
        boss.SetActive(false);
    }
}
