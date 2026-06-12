using UnityEngine;

public enum WeaponType
{
    None,
    M4_8,
    Bennelli_M4,
    RGD_5,
    M1911
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public WeaponType currentWeapon = WeaponType.None;

    // === NEW COIN AND BOSS SYSTEM ===
    public int coins = 0;
    public int totalCoins = 10; // Set to your actual total coins in the level
    public bool bossIsDead = false;
    public bool cameFromCave = false; // <--- NEW FLAG
    public bool gaveCoinsToBoss2 = false;

    // Check if all coins collected
    public bool allCoinsCollected
    {
        get { return coins >= totalCoins; }
    }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // AddCoin for pickups
    public void AddCoin(int amount)
    {
        coins += amount;
        if (UIManager.Instance != null)
            UIManager.Instance.UpdateCoinBar(coins);
    }
}
