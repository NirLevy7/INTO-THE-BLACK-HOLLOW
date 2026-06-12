using UnityEngine;

public class BossHealthBarTrigger : MonoBehaviour
{
    private bool shown = false;

    // Call this method from your shooting/hit logic!
    public void OnBossHit()
    {
        if (!shown && UIManager.Instance != null)
        {
            UIManager.Instance.ShowEnemyHealthBar(true);
            shown = true;
        }
    }
}
