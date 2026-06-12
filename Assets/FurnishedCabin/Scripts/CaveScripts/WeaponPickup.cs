using UnityEngine;

public class WeaponPickup : MonoBehaviour
{
    public string weaponName;
    public GameObject tableWeaponModel;
    public AudioClip pickupSound;
    public AudioSource playerAudioSource;

    public AlarmLampController alarmController; // <--- assign in Inspector

    void Start()
    {
        Debug.Log($"WeaponPickup ({weaponName}): Start called. Current Weapon: {GameManager.Instance?.currentWeapon}");
        if (GameManager.Instance != null &&
            weaponName == GameManager.Instance.currentWeapon.ToString())
        {
            if (tableWeaponModel != null)
                tableWeaponModel.SetActive(false);
            if (TryGetComponent<Collider>(out var coll))
                coll.enabled = false;
        }
        else
        {
            if (tableWeaponModel != null)
                tableWeaponModel.SetActive(true);
            if (TryGetComponent<Collider>(out var coll))
                coll.enabled = true;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log($"WeaponPickup ({weaponName}): Player pressed E to pick up weapon.");

            // ALWAYS get PlayerWeapons by name in the scene for reliability!
            Transform playerWeapons = GameObject.Find("PlayerWeapons")?.transform;
            if (playerWeapons == null)
            {
                Debug.LogError("PlayerWeapons not found!");
                return;
            }

            // Save the previous weapon before changing it
            string previousWeapon = "";
            if (GameManager.Instance != null)
                previousWeapon = GameManager.Instance.currentWeapon.ToString();

            // --- THE CRITICAL PART ---
            // Deactivate ALL hand weapons except the one just picked up!
            foreach (Transform weapon in playerWeapons)
            {
                if (weapon.name == weaponName)
                {
                    weapon.gameObject.SetActive(true);
                    Debug.Log("Enabled in hand: " + weapon.name);
                }
                else
                {
                    weapon.gameObject.SetActive(false);
                    Debug.Log("Disabled in hand: " + weapon.name);
                }
            }

            if (UIManager.Instance != null)
                UIManager.Instance.ShowCrosshair(true);

            // Hide this pickup's wall model and collider
            if (tableWeaponModel != null)
                tableWeaponModel.SetActive(false);
            if (TryGetComponent<Collider>(out var mycoll))
                mycoll.enabled = false;

            if (pickupSound != null && playerAudioSource != null)
            {
                Debug.Log("WeaponPickup: Playing pickup sound.");
                playerAudioSource.PlayOneShot(pickupSound);
            }

            // Update GameManager with the new weapon
            if (GameManager.Instance != null)
            {
                WeaponType type = WeaponType.None;
                System.Enum.TryParse(weaponName, out type);
                GameManager.Instance.currentWeapon = type;
                Debug.Log("WeaponPickup: Updated GameManager currentWeapon to " + type);
            }

            // Return the previous weapon's pickup model to the wall
            if (!string.IsNullOrEmpty(previousWeapon) && previousWeapon != weaponName)
            {
                Transform weaponWall = GameObject.Find("WeaponWall")?.transform;
                if (weaponWall != null)
                {
                    foreach (Transform wallPickup in weaponWall)
                    {
                        var pickupScript = wallPickup.GetComponent<WeaponPickup>();
                        if (pickupScript != null && pickupScript.weaponName == previousWeapon)
                        {
                            if (pickupScript.tableWeaponModel != null)
                                pickupScript.tableWeaponModel.SetActive(true);
                            if (pickupScript.TryGetComponent<Collider>(out var wallcoll))
                                wallcoll.enabled = true;
                        }
                    }
                }
            }

            // --- NEW: Trigger alarm after 2 seconds using the always-active AlarmLampController! ---
            Debug.Log("WeaponPickup: Attempting to start alarm after 2 seconds.");
            if (alarmController != null)
            {
                alarmController.StartAlarmWithDelay(2f);
            }
            else
            {
                Debug.LogWarning("WeaponPickup: alarmController is NOT ASSIGNED!");
            }
        }
    }

    // Utility: Deep search in hierarchy (used for wall/pickup only)
    private Transform FindDeepChild(Transform parent, string name)
    {
        foreach (Transform child in parent)
        {
            if (child.name == name)
                return child;
            var result = FindDeepChild(child, name);
            if (result != null)
                return result;
        }
        return null;
    }
}
