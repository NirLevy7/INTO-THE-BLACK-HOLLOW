using UnityEngine;
using TMPro;

public class NPCTalkTrigger : MonoBehaviour
{
    public Animator animator;
    public TMP_Text dialogText;
    public GameObject dialogBox;
    public string message = "Take a weapon and prepare for the fight!";
    public AudioSource audioSource;
    public AudioClip talkClip;
    public float animationSpeed = 0.5f;
    public Transform playerWeapons;

    private bool hasPlayed = false;
    private float talkingAnimLength = 2f;

    void Start()
    {
        animator.enabled = false;
        animator.speed = 1f;
        ResetToFirstFrame();

        AnimationClip[] clips = animator.runtimeAnimatorController.animationClips;
        foreach (var clip in clips)
        {
            if (clip.name == "Talking")
            {
                talkingAnimLength = clip.length / animationSpeed;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        bool hasWeapon = GameManager.Instance != null && GameManager.Instance.currentWeapon != WeaponType.None;
        Debug.Log("NPCTalkTrigger: currentWeapon=" + (GameManager.Instance != null ? GameManager.Instance.currentWeapon.ToString() : "NULL") + ", hasWeapon=" + hasWeapon);

        if (other.CompareTag("Player") && !hasPlayed && !hasWeapon)
        {
            Debug.Log("Dialog should play!");
            hasPlayed = true;
            animator.enabled = true;
            animator.speed = animationSpeed;
            animator.Play("Talking", 0, 0f);

            dialogBox.SetActive(true);
            dialogText.text = message;

            if (audioSource && talkClip)
            {
                audioSource.Stop();
                audioSource.clip = talkClip;
                audioSource.Play();
            }

            StartCoroutine(FreezeOnLastFrame());
        }
        else
        {
            Debug.Log("Dialog will NOT play!");
        }
    }

    private System.Collections.IEnumerator FreezeOnLastFrame()
    {
        yield return new WaitForSeconds(talkingAnimLength);

        animator.Play("Talking", 0, 0.9999f);
        animator.Update(0);
        animator.enabled = false;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            StopAllCoroutines();
            animator.enabled = false;
            animator.speed = 1f;
            dialogBox.SetActive(false);
            hasPlayed = false;
            ResetToFirstFrame();
        }
    }

    void ResetToFirstFrame()
    {
        animator.Play("Talking", 0, 0f);
        animator.Update(0);
    }
}
