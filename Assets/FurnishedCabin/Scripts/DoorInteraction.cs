using UnityEngine;
using System.Collections; // <-- Needed for Coroutine

public class DoorInteraction : MonoBehaviour
{
    public bool isOpen = false;
    public float openAngle = 90f;
    public float openSpeed = 2f;
    public float closeSpeed = 3f;
    public AudioClip openSound;
    public AudioClip closeSound;
    public float delayBeforeMove = 0.4f; // NEW: Delay after click before rotating

    private Quaternion closedRotation;
    private Quaternion openRotation;
    private AudioSource audioSource;
    private bool isMoving = false; // NEW: Track if door should be moving

    void Start()
    {
        closedRotation = transform.rotation;
        openRotation = Quaternion.Euler(transform.eulerAngles + Vector3.up * openAngle);
        audioSource = GetComponent<AudioSource>();

        if (audioSource != null)
        {
            audioSource.playOnAwake = false; // just to be sure
            audioSource.clip = null; // clear any pre-assigned clip
        }
    }

    public void ToggleDoor()
    {
        if (!isMoving) // prevent spamming
        {
            StartCoroutine(DelayedToggle());
        }
    }

    private IEnumerator DelayedToggle()
    {
        isMoving = true; // prevent double activation

        // Play sound immediately
        if (audioSource != null)
        {
            AudioClip clipToPlay = isOpen ? closeSound : openSound; // because we flip isOpen after move
            if (clipToPlay != null)
            {
                audioSource.clip = clipToPlay;
                audioSource.Play();
            }
        }

        // Wait before moving
        yield return new WaitForSeconds(delayBeforeMove);

        // Now flip door state
        isOpen = !isOpen;

        isMoving = false; // allow next toggle after
    }

    void Update()
    {
        if (isMoving)
            return; // Don't move during delay

        Quaternion target = isOpen ? openRotation : closedRotation;
        float currentSpeed = isOpen ? openSpeed : closeSpeed;
        transform.rotation = Quaternion.Slerp(transform.rotation, target, Time.deltaTime * currentSpeed);
    }
}
