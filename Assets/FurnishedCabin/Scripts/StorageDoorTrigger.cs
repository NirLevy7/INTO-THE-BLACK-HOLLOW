using UnityEngine;

public class StorageDoorTrigger : MonoBehaviour
{
    public DoubleSlidingDoor door;
    public AudioSource doorSound;

    private bool playerInside = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !playerInside)
        {
            playerInside = true;
            door.OpenDoors();

            if (doorSound != null)
                doorSound.Play();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
            door.CloseDoors();
        }
    }

    public void DisableTrigger()
    {
        GetComponent<Collider>().enabled = false;
    }
}
