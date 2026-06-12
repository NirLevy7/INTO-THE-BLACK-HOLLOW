using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float damage = 10f;

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Bullet hit: " + other.name); // Logs everything the bullet touches

        if (other.CompareTag("Player"))
        {
            Debug.Log("Bullet hit the PLAYER!");

            PlayerHealth player = other.GetComponent<PlayerHealth>();
            if (player != null)
            {
                Debug.Log("Applying " + damage + " damage to player");
                player.TakeDamage(damage);
            }
            else
            {
                Debug.LogWarning("Player has no PlayerHealth script attached!");
            }
        }

        Destroy(gameObject); // Bullet gets destroyed on any hit
    }
}
