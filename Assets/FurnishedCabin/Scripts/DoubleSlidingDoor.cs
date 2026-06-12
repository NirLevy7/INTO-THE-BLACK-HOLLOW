using UnityEngine;

public class DoubleSlidingDoor : MonoBehaviour
{
    public Transform doorLeft;
    public Transform doorRight;
    public float openDistance = 1.8f;
    public float speed = 2f;

    private Vector3 leftClosedPos, rightClosedPos;
    private Vector3 leftOpenPos, rightOpenPos;
    private bool shouldOpen = false;

    void Start()
    {
        leftClosedPos = doorLeft.position;
        rightClosedPos = doorRight.position;

        // Use local direction instead of global
        leftOpenPos = leftClosedPos + doorLeft.right * openDistance;
        rightOpenPos = rightClosedPos - doorRight.right * openDistance;
    }

    public void OpenDoors() => shouldOpen = true;
    public void CloseDoors() => shouldOpen = false;

    void Update()
    {
        if (shouldOpen)
        {
            doorLeft.position = Vector3.Lerp(doorLeft.position, leftOpenPos, Time.deltaTime * speed);
            doorRight.position = Vector3.Lerp(doorRight.position, rightOpenPos, Time.deltaTime * speed);
        }
        else
        {
            doorLeft.position = Vector3.Lerp(doorLeft.position, leftClosedPos, Time.deltaTime * speed);
            doorRight.position = Vector3.Lerp(doorRight.position, rightClosedPos, Time.deltaTime * speed);
        }
    }

    public void CloseDoorsImmediately()
    {
        shouldOpen = false;
        doorLeft.position = leftClosedPos;
        doorRight.position = rightClosedPos;
    }
}
