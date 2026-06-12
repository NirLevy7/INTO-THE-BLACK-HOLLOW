using UnityEngine;

public class StorageSceneStart : MonoBehaviour
{
    public DoubleSlidingDoor door;

    void Start()
    {
        if (door != null)
        {
            door.CloseDoorsImmediately(); // Optional: make sure they start closed
            Invoke("OpenDoors", 1.0f);    // Wait 1 second, then open them
        }

        // Show the coin bar UI when entering this scene
        if (UIManager.Instance != null)
            UIManager.Instance.ShowCoinBar(true);
    }

    void OpenDoors()
    {
        door.OpenDoors();
    }
}
