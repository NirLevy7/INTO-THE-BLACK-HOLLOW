using UnityEngine;

public class TurretTrigger : MonoBehaviour
{
    public MiniGun miniGun; // ✅ Assign turret1 in Inspector
    private bool hasStarted = false;

    void OnTriggerEnter(Collider other)
    {
        if (!hasStarted && other.CompareTag("Player"))
        {
            miniGun.StartShooting();
            hasStarted = true;
        }
    }

    // Removed OnTriggerExit — turret will keep shooting until boss dies
}
