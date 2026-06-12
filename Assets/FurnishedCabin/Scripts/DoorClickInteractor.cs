using UnityEngine;

public class DoorClickInteractor : MonoBehaviour
{
    [Tooltip("How far the player can interact with a door.")]
    public float interactDistance = 4f; // Increased for comfort

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2));
            RaycastHit hit;

            // Debug ray (optional, remove in production)
            Debug.DrawRay(ray.origin, ray.direction * interactDistance, Color.red, 1f);

            // Use Raycast for precision
            if (Physics.Raycast(ray, out hit, interactDistance))
            {
                DoorInteraction door = hit.collider.GetComponent<DoorInteraction>();
                if (door != null)
                {
                    door.ToggleDoor();
                }
            }
        }
    }
}
