using UnityEngine;

public class PlayerWeaponManager : MonoBehaviour
{
    void Start()
    {
        string currentWeapon = "";
        if (GameManager.Instance != null)
            currentWeapon = GameManager.Instance.currentWeapon.ToString();

        Debug.Log("PlayerWeaponManager - Current weapon: " + currentWeapon);

        foreach (Transform weapon in transform)
        {
            if (weapon.name == currentWeapon)
            {
                weapon.gameObject.SetActive(true);
                Debug.Log("ENABLED hand weapon: " + weapon.name);
            }
            else
            {
                weapon.gameObject.SetActive(false);
                Debug.Log("DISABLED hand weapon: " + weapon.name);
            }
        }
    }
}
